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
            var byMat = r.List("by_material"); // the row says it plainly: these words of its cost mean the material, not the one thing of that name
            if (kg > 0f) l.Add(new Part { Id = pay, Kg = kg, Tag = Named(byMat, pay) }); else l.Add(new Part { Id = pay, Count = r.Whole("cost") });
            foreach (var kv in r.Pairs("also_kg")) if (kv.Value > 0f) l.Add(new Part { Id = kv.Key, Kg = kv.Value, Tag = Named(byMat, kv.Key) });
            return l;
        }
        static bool Named(IReadOnlyList<string> words, string w) { foreach (var x in words) if (x == w) return true; return false; }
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
        static List<string> ThingsOf(string material)
        {
            tagIds.Clear(); var t = TableReader.Get("things");
            if (t != null) foreach (var r in t.Rows) if (r.Has("material") && r.Text("material") == material) tagIds.Add(r.Id); // the column is empty for most things
            tagIds.Sort((a, b) => KgOfOne(a).CompareTo(KgOfOne(b))); // the smallest pieces pay first
            return tagIds;
        }
        public float KgOwnOf(string material) { float k = 0f; if (inv && inv.Inv != null) foreach (var id in ThingsOf(material)) k += inv.Inv.CountOf(id) * KgOfOne(id); return k; }
        public float KgNearOf(string material) => FrameOn ? HaulStock.KgNear(material, Me, HammerSettings.Live.nearM) + SledgeKgOf(material) : 0f;
        // THE SLEDGE ALWAYS COUNTS (Lead 31 Dec, home agreed): HaulStock counts a sledge's load only with hauling by weight on (haul.by_weight),
        // which is off in the play world. So with that rule off the load of a sledge near him is counted and taken here, each piece at what
        // it weighs as a thing (ArmfulSettings.KgOf). With the rule on HaulStock does it and this is nothing. Only behind grid.frame.
        LoopHaul haulS;
        LoopHaul.Sledge SledgeNear()
        {
            if (!FrameOn) return null; if (!haulS) haulS = FindAnyObjectByType<LoopHaul>();
            if (!haulS || haulS.On) return null; var sl = haulS.TheSledge; if (sl == null || !sl.Root) return null;
            var d = sl.At - Me; float r = HammerSettings.Live.nearM; return d.x * d.x + d.z * d.z <= r * r ? sl : null;
        }
        public float SledgeKgOf(string material)
        {
            var sl = SledgeNear(); if (sl == null) return 0f; float k = 0f;
            foreach (var p in sl.Load) if (HaulStock.Material(p) == material) k += GE.Survival.FireScene.ArmfulSettings.KgOf(p);
            return k;
        }
        /// <summary>Whole pieces off the sledge until kg is reached, the lightest first. Returns the weight taken</summary>
        float SledgeTakeKg(string material, float kg)
        {
            var sl = SledgeNear(); float got = 0f;
            while (sl != null && got + 1e-3f < kg)
            {
                int at = -1; float w = float.MaxValue;
                for (int i = 0; i < sl.Load.Count; i++) { if (HaulStock.Material(sl.Load[i]) != material) continue; float wi = GE.Survival.FireScene.ArmfulSettings.KgOf(sl.Load[i]); if (wi < w) { w = wi; at = i; } }
                if (at < 0) break;
                sl.Load.RemoveAt(at); if (at < sl.Shown.Count) { if (sl.Shown[at]) Destroy(sl.Shown[at].gameObject); sl.Shown.RemoveAt(at); }
                got += w;
            }
            return got;
        }
        /// <summary>The last pay by material: what a too big piece gave back: loose weight at his feet (RestLooseKg), or with no hauling in the scene the smallest thing of the material into the pack (RestBack) and what was less than one such thing (RestLostKg)</summary>
        public float RestLooseKg { get; private set; }
        public int RestBack { get; private set; }
        public float RestLostKg { get; private set; }
        /// <summary>Whole things of this material until kg is reached, the smallest first: the pack, then what lies near and on the sledge (HaulStock).
        /// A piece bigger than what is still owed is not eaten whole: its rest is laid at his feet as loose weight of the material. Returns the weight paid</summary>
        public float TakeKgOf(string material, float kg, List<object> took = null)
        {
            float got = 0f; RestBack = 0; RestLooseKg = RestLostKg = 0f;
            var ids = new List<string>(ThingsOf(material));
            foreach (var id in ids)
            {
                float one1 = KgOfOne(id);
                // a thing of the pack may have no object of its own (a cobble): the count says it left
                while (got + 1e-3f < kg && one1 > 0f && inv.Inv.CountOf(id) > 0) { int c0 = inv.Inv.CountOf(id); var o = inv.TakeOne(id); if (inv.Inv.CountOf(id) >= c0) break; got += one1; if (o != null) took?.Add(o); }
            }
            if (got + 1e-3f < kg) got += SledgeTakeKg(material, kg - got); // the sledge beside him first (only where HaulStock does not count it)
            if (got + 1e-3f < kg) got += HaulStock.TakeKg(material, kg - got, Me, HammerSettings.Live.nearM); // whole pieces, the nearest first: a lump may be more than is owed
            if (got > kg + 0.05f)
            {
                // the rest of the too big piece: loose weight of the same material at his feet (HaulStock counts it near and takes it again)
                float rest = got - kg; var at = Me + new Vector3(0.6f, 0f, 0.3f); float gy = G(at.x, at.z); at.y = (float.IsNaN(gy) ? Me.y : gy) + 0.15f; float n0 = HaulStock.KgNear(material, at, 2f);
                float ry = rig.RestY(at - Vector3.right * 0.3f, at + Vector3.right * 0.3f, 0.1f, null); // where the rig reads no height (the far pad) nothing can be laid
                if (!float.IsNaN(ry) && !float.IsInfinity(ry))
                {
                    // HaulStock.Make sizes the piece by the fire's weight; with haul.one_weight on WoodFire.MakeOf then gives wood its drawn weight,
                    // so a rest of log came out wood-size-squared times too heavy (found 31 Dec, seed 1: 12.2 kg owed back, 48.8 kg laid).
                    // What was laid is weighed, and if it is not the rest it is laid again at the size that weighs the rest. Right too once home mends Make.
                    var ps = rig.W.Pieces; int c0 = ps.Count; HaulStock.Put(material, rest, at);
                    if (ps.Count == c0 + 1) { var np = ps[c0]; float w1 = GE.Survival.FireScene.ArmfulSettings.KgOf(np); if (w1 > 0.01f && Mathf.Abs(w1 - rest) > 0.05f) { ps.Remove(np); HaulStock.Put(material, rest * rest / w1, at); } }
                }
                if (HaulStock.KgNear(material, at, 2f) - n0 > rest - 0.05f) { RestLooseKg = rest; got = kg; }
                else if (ids.Count > 0)
                {
                    // no hauling in this scene: back as the smallest thing of the material, into the pack; less than one such thing is gone
                    string small = ids[0]; float sk = KgOfOne(small); int n = sk > 0f ? Mathf.FloorToInt(rest / sk + 1e-3f) : 0;
                    for (int i = 0; i < n; i++) { if (inv.Inv.Add(small, null) < 0) break; RestBack++; got -= sk; }
                    RestLostKg = Mathf.Max(0f, got - kg);
                }
            }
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
            while (got + 1e-3f < kg && one1 > 0f && inv.Inv.CountOf(id) > 0) { int c0 = inv.Inv.CountOf(id); var o = inv.TakeOne(id); if (inv.Inv.CountOf(id) >= c0) break; got += o is GE.Survival.Fire.WoodPiece wp ? Mathf.Max(wp.Kg, 0.01f) : one1; if (o != null) took?.Add(o); } // a pack thing may have no object of its own: the count says it left
            if (got + 1e-3f < kg) foreach (var t in new List<NearThing>(NearList(id, true)))
            {
                if (got + 1e-3f >= kg) break; var l = new List<object>(); TakeThing(id, t, l); if (l.Count == 0) continue;
                got += t.Kg; took?.AddRange(l);
            }
            nearOf.Clear(); return got;
        }
    }
}
