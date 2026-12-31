using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 step 3: THE ONE PLACE where what a piece costs is counted and taken, for the builder's own pieces and for the owners
    // of the pieces of other files (bench, box, hearth, the sawing place): nobody writes a second one.
    //   - The cost is a row of pieces.csv: `pay` + `cost` (so many of a thing), or `pay` + `kg` (so much of it by weight, kg > 0),
    //     and `also_kg` (more kinds by weight: metal:20). CostOf(row id) reads it; an owner may also hand over parts of its own.
    //   - What he has: his pack (and for sticks the hand), then what lies within grid.near_m of him and is free: not held, carried,
    //     dragged, fixed in a build, burning or ash. By weight a wood piece counts with its own drawn weight, a thing with its kg
    //     in things.csv. Whole things only: the last thing taken may weigh more than was still owed, and that is gone with it.
    //   - Take is all or nothing: if one part is short, nothing is taken and why says what is short.
    // Behind grid.frame: with the switch off, or with no builder in the scene, Can is false and nothing is taken.
    public static class BuildPay
    {
        public struct Part
        {
            public string Id; public float Kg; public int Count; // Kg > 0: by weight; else Count things
            /// <summary>Id is a material (materials.csv), not one thing: anything of that material pays, by weight, from the pack, from near him and from the sledge</summary>
            public bool Tag;
            public override string ToString() => Kg > 0f ? $"{Kg:0.#} kg {(Tag ? "of " : "")}{Id}" : $"{Count} {Id}{(Count == 1 ? "" : "s")}";
        }
        static GridBuild B => GridBuild.FrameOn ? GridBuild.Live : null;

        /// <summary>What the row of pieces.csv costs; empty if there is no such row</summary>
        public static List<Part> CostOf(string pieceId)
        {
            var l = new List<Part>(); var r = GridBuild.PieceRow(pieceId); if (r == null) return l;
            float kg = r.Number("kg"); string pay = r.Text("pay");
            if (kg > 0f) l.Add(new Part { Id = pay, Kg = kg, Tag = IsTag(pay) }); else l.Add(new Part { Id = pay, Count = r.Whole("cost") });
            foreach (var kv in r.Pairs("also_kg")) if (kv.Value > 0f) l.Add(new Part { Id = kv.Key, Kg = kv.Value, Tag = IsTag(kv.Key) });
            return l;
        }
        /// <summary>A word of a cost that names a material and no thing (rock, plank): then everything of that material pays. A word that is a thing (cobble, metal, stick) stays that one thing</summary>
        public static bool IsTag(string word)
        {
            var things = TableReader.Get("things"); var mats = TableReader.Get("materials");
            return word != null && mats != null && mats.Has(word) && (things == null || !things.Has(word));
        }
        /// <summary>How much of a part he has: in the pack, and lying near (kg for a part by weight, things else)</summary>
        public static void Have(Part p, out float own, out float near)
        {
            own = near = 0f; var b = B; if (!b) return;
            if (p.Tag) { own = b.KgOwnOf(p.Id); near = b.KgNearOf(p.Id); } else if (p.Kg > 0f) { own = b.KgOwn(p.Id); near = b.KgNear(p.Id); } else { own = b.OwnCount(p.Id); near = b.NearCount(p.Id); }
        }
        /// <summary>He has all of it; else why names the first part that is short</summary>
        public static bool Can(IList<Part> cost, out string why)
        {
            why = ""; var b = B; if (!b) { why = "the build is not on"; return false; }
            if (cost == null || cost.Count == 0) return true;
            foreach (var p in cost)
            {
                Have(p, out float own, out float near); float need = p.Kg > 0f ? p.Kg : p.Count;
                if (own + near + 1e-3f < need) { why = p.Kg > 0f ? $"needs {p}: you have {own:0.#} kg, {near:0.#} kg lie within {HammerSettings.Live.nearM:0} m" : $"needs {p}: you have {own:0}, {near:0} lie within {HammerSettings.Live.nearM:0} m"; return false; }
            }
            return true;
        }
        public static bool Can(string pieceId, out string why) => Can(CostOf(pieceId), out why);
        /// <summary>Takes all of it (the pack first, then the nearest on the ground), or nothing. took: the things taken, if the caller wants them</summary>
        public static bool Take(IList<Part> cost, out string why, List<object> took = null)
        {
            if (!Can(cost, out why)) return false; var b = B; if (cost == null) return true;
            foreach (var p in cost) { if (p.Tag) b.TakeKgOf(p.Id, p.Kg, took); else if (p.Kg > 0f) b.TakeKg(p.Id, p.Kg, took); else { var t = b.TakeCount(p.Id, p.Count); if (took != null && t != null) took.AddRange(t); } }
            return true;
        }
        public static bool Take(string pieceId, out string why, List<object> took = null) => Take(CostOf(pieceId), out why, took);
        /// <summary>The cost as one line with what he has, for a piece's Cost text</summary>
        public static string Line(IList<Part> cost)
        {
            if (cost == null || cost.Count == 0) return "nothing"; string s = "";
            foreach (var p in cost) { Have(p, out float own, out float near); s += (s == "" ? "" : ", ") + (p.Kg > 0f ? $"{p} (you have {own:0.#}, {near:0.#} near)" : $"{p} (you have {own:0}, {near:0} near)"); }
            return s;
        }
        public static string Line(string pieceId) => Line(CostOf(pieceId));
    }

    public sealed partial class GridBuild
    {
        /// <summary>The builder of this scene (BuildPay asks it); null when there is none</summary>
        public static GridBuild Live { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetLive() { Live = null; }
        void LiveOn() { Live = this; }
        void LiveOff() { if (Live == this) Live = null; }

        // ---- by material (BuildPay.Part.Tag): the pack's things of that material, then Loop/HaulStock.cs for what lies near and on the sledge ----
        static readonly List<string> tagIds = new List<string>();
        static List<string> ThingsOf(string material) { tagIds.Clear(); var t = TableReader.Get("things"); if (t != null) foreach (var r in t.Rows) if (r.Has("material") && r.Text("material") == material) tagIds.Add(r.Id); /* the column is empty for most things */ return tagIds; }
        public float KgOwnOf(string material) { float k = 0f; if (inv && inv.Inv != null) foreach (var id in ThingsOf(material)) k += inv.Inv.CountOf(id) * KgOfOne(id); return k; }
        public float KgNearOf(string material) => FrameOn ? HaulStock.KgNear(material, Me, HammerSettings.Live.nearM) : 0f;
        /// <summary>Whole things of this material until kg is reached: the pack first, then what lies near and on the sledge (HaulStock). Returns the weight taken</summary>
        public float TakeKgOf(string material, float kg, List<object> took = null)
        {
            float got = 0f;
            foreach (var id in new List<string>(ThingsOf(material))) { float one1 = KgOfOne(id); while (got + 1e-3f < kg && one1 > 0f && inv.Inv.CountOf(id) > 0) { int c0 = inv.Inv.CountOf(id); var o = inv.TakeOne(id); if (inv.Inv.CountOf(id) >= c0) break; got += one1; if (o != null) took?.Add(o); } } /* a thing of the pack may have no object of its own (a cobble): the count says it left */
            if (got + 1e-3f < kg) got += HaulStock.TakeKg(material, kg - got, Me, HammerSettings.Live.nearM);
            nearOf.Clear(); return got;
        }

        /// <summary>The weight of one thing of this kind (things.csv kg); 0 if it has no row</summary>
        public static float KgOfOne(string id) { var t = TableReader.Get("things"); var r = t != null && id != null ? t[id] : null; return r != null ? r.Number("kg") : 0f; }
        public int OwnCount(string id) => inv && inv.Inv != null ? Own(id) : 0;
        public float KgOwn(string id) => inv && inv.Inv != null ? inv.Inv.CountOf(id) * KgOfOne(id) : 0f;
        /// <summary>The weight of this kind lying free within grid.near_m of him (0 with the switch off)</summary>
        public float KgNear(string id) { float k = 0f; if (FrameOn) foreach (var t in NearList(id, true)) k += t.Kg; return k; }
        /// <summary>So many of a thing, as a set piece pays them: the pack and hand first, then from the ground near him; null if he has too few</summary>
        public List<object> TakeCount(string id, int n) => Have(id) < n ? null : Pay(id, n);
        /// <summary>Takes whole things of this kind until kg is reached: the pack first, then the nearest. Returns the weight taken</summary>
        public float TakeKg(string id, float kg, List<object> took = null)
        {
            float got = 0f, one1 = KgOfOne(id);
            while (got + 1e-3f < kg && one1 > 0f && inv.Inv.CountOf(id) > 0) { var o = inv.TakeOne(id); if (o == null) break; got += o is GE.Survival.Fire.WoodPiece wp ? Mathf.Max(wp.Kg, 0.01f) : one1; took?.Add(o); }
            if (got + 1e-3f < kg) foreach (var t in new List<NearThing>(NearList(id, true)))
            {
                if (got + 1e-3f >= kg) break; var l = new List<object>(); TakeThing(id, t, l); if (l.Count == 0) continue;
                got += t.Kg; took?.AddRange(l);
            }
            nearOf.Clear(); return got;
        }
    }
}
