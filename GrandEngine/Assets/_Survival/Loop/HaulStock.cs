using System;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1, the contract with crafting (Coder 5, 29 Dec): crafting asks here and never reads a piece itself.
    // Do not change a signature without telling Coder 5.
    //   Bulk material, in kg: "log" (every wood piece bigger than a stick), "plank", "rock", "ore", "metal", "plate", "glow_scrap".
    //   Counted item, no kg: "stick", "kindling", and every thing that lies about by its pack name ("cloth", ...).
    //   Counted: what lies on the ground, in piles and (weight rule on) on the sledge, by the flat distance to its middle; the
    //   sledge's load by the distance to the sledge. Not: what he holds or drags, his pack, wood built in, burning or hot wood, ash.
    public static class HaulStock
    {
        static readonly List<WoodPiece> found = new List<WoodPiece>();
        static readonly List<WoodPiece> chosen = new List<WoodPiece>();
        static Vector3 from;
        static readonly Comparison<WoodPiece> nearer = (a, b) => Apart(a).CompareTo(Apart(b));
        static LoopHaul haul;
        static LoopWood bundles;
        static ItemsRig items;

        /// <summary>The bulk material a piece is; null: it is a counted item</summary>
        public static string Material(WoodPiece p)
        {
            if (p.Stone || p.Kind == "plank") return p.Kind;
            return p.Kind == "log" || p.Kind == "trunk" || p.Kind == "round" ? "log" : null;
        }
        static string Counted(WoodPiece p) => p.Kind == "twig" ? "kindling" : p.Kind == "stick" || p.Kind == "branch" ? "stick" : null;
        static int Number(WoodPiece p) => bundles ? Mathf.Max(1, bundles.BundleOf(p)) : 1;

        static bool Ready()
        {
            if (!haul)
            {
                haul = UnityEngine.Object.FindAnyObjectByType<LoopHaul>();
                if (haul) haul.TryGetComponent(out bundles);
            }
            if (!items) items = UnityEngine.Object.FindAnyObjectByType<ItemsRig>();
            return haul && haul.Fire && haul.Fire.W != null;
        }
        static bool OnLoad(WoodPiece p) => haul.On && haul.TheSledge != null && haul.TheSledge.Load.Contains(p);
        static float Apart(WoodPiece p)
        {
            var d = (OnLoad(p) ? haul.TheSledge.At : p.Mid) - from;
            d.y = 0f;
            return d.sqrMagnitude;
        }
        // the pieces of a material (or a counted wood item) within reach, in no order, into `found`
        static void Find(string material, string counted, Vector3 at, float r)
        {
            found.Clear();
            from = at;
            if (!Ready()) return;
            haul.WakeNear(at, r);
            foreach (var p in haul.Fire.W.Pieces)
            {
                if ((material != null ? Material(p) != material : Counted(p) != counted) || p.Held || p.Carried || p.Fixed || p.AnyHot || p.AllAsh) continue;
                var d = p.Mid - at;
                if (d.x * d.x + d.z * d.z <= r * r) found.Add(p);
            }
            var s = haul.TheSledge;
            if (!haul.On || s == null || !s.Root) return;
            var o = s.At - at;
            if (o.x * o.x + o.z * o.z > r * r) return;
            foreach (var p in s.Load)
                if (material != null ? Material(p) == material : Counted(p) == counted) found.Add(p);
        }

        // THE ROCK RULE (Lead, 29 Dec): two sizes. The hand rock lies about the forest and goes in the pack: "cobble", counted in a recipe
        // that asks for a number, and rock by its kg where a recipe asks for kilos. The river's big rock is a piece: the arms or the sledge
        const string HandRock = "cobble";
        static CarrySettings weights;
        /// <summary>One hand rock, kg: the pack's own table</summary>
        public static float HandRockKg
        {
            get
            {
                if (!weights) weights = Resources.Load<CarrySettings>("CarrySettings");
                return weights ? weights.KgOf(HandRock) : 1f;
            }
        }
        static int HandRocks(string material, Vector3 at, float r) => material == "rock" && items ? items.CountNear(new Vector2(at.x, at.z), HandRock, r) : 0;

        /// <summary>Kg of a bulk material lying within r metres of the point</summary>
        public static float KgNear(string material, Vector3 at, float r)
        {
            Find(material, null, at, r);
            float kg = 0f;
            foreach (var p in found) kg += ArmfulSettings.KgOf(p);
            return kg + HandRocks(material, at, r) * HandRockKg;
        }
        /// <summary>How many pieces that is</summary>
        public static int PiecesNear(string material, Vector3 at, float r)
        {
            Find(material, null, at, r);
            return found.Count + HandRocks(material, at, r);
        }
        /// <summary>How many of a counted item lie within r metres of the point</summary>
        public static int CountNear(string item, Vector3 at, float r)
        {
            Find(null, item, at, r);
            int n = 0;
            foreach (var p in found) n += Number(p);
            return items ? n + items.CountNear(new Vector2(at.x, at.z), item, r) : n;
        }
        /// <summary>Whole pieces taken away until it is at least kg: the nearest first, none bigger than what is still missing while a
        /// smaller one will do. Too little there: nothing is taken and 0 comes back. Returns the kg taken</summary>
        public static float TakeKg(string material, float kg, Vector3 at, float r)
        {
            if (kg <= 0f || KgNear(material, at, r) < kg - 0.001f) return 0f;
            found.Sort(nearer);
            chosen.Clear();
            float got = 0f;
            WoodPiece last = null;
            for (int i = 0; i < found.Count && got < kg - 0.001f; i++)
            {
                var p = found[i];
                float w = ArmfulSettings.KgOf(p);
                if (w > kg - got + 0.001f)
                {
                    if (last == null || w < ArmfulSettings.KgOf(last)) last = p;
                    continue;
                }
                got += w;
                chosen.Add(p);
            }
            // a rest of rock is made up with hand rocks, where enough of them lie there
            if (got < kg - 0.001f)
            {
                int need = Mathf.CeilToInt((kg - got) / HandRockKg - 0.001f);
                if (HandRocks(material, at, r) >= need) got += items.TakeNear(new Vector2(at.x, at.z), HandRock, r, need) * HandRockKg;
            }
            // what is still missing is less than any piece left: the lightest of them; what it makes needless stays, the farthest first
            if (got < kg - 0.001f && last != null)
            {
                got += ArmfulSettings.KgOf(last);
                for (int i = chosen.Count - 1; i >= 0; i--)
                {
                    float w = ArmfulSettings.KgOf(chosen[i]);
                    if (got - w < kg - 0.001f) continue;
                    got -= w;
                    chosen.RemoveAt(i);
                }
                chosen.Add(last);
            }
            foreach (var p in chosen) Remove(p);
            haul.LoadTaken();
            return got;
        }
        /// <summary>N of a counted item taken away, all or nothing, the nearest first; what is left of a bundle stays lying. Returns the number taken</summary>
        public static int TakeCount(string item, int n, Vector3 at, float r)
        {
            if (n <= 0 || CountNear(item, at, r) < n) return 0;
            found.Sort(nearer);
            int left = n;
            for (int i = 0; i < found.Count && left > 0; i++)
            {
                var p = found[i];
                int has = Number(p);
                if (has <= left)
                {
                    left -= has;
                    Remove(p);
                    continue;
                }
                bundles.BundleN[p.Id] = has - left;
                float keep = (has - left) / (float)has;
                for (int k = 0; k < p.S.Length; k++)
                {
                    p.S[k].Kg *= keep;
                    p.S[k].Kg0 *= keep;
                    p.S[k].Water *= keep;
                }
                left = 0;
            }
            if (left > 0) items.TakeNear(new Vector2(at.x, at.z), item, r, left);
            haul.LoadTaken();
            return n;
        }
        static void Remove(WoodPiece p)
        {
            if (OnLoad(p)) haul.TheSledge.Load.Remove(p);
            else haul.Fire.W.Pieces.Remove(p);
            if (bundles) bundles.BundleN.Remove(p.Id);
        }

        static int laid;
        /// <summary>N counted things lying at the point, picked up like any loot: "clothes", "ammo_box" (more ids: a row in ItemsRig.Loot),
        /// "stick", "kindling"</summary>
        public static void PutItem(string item, int n, Vector3 at)
        {
            if (n <= 0 || !Ready()) return;
            string wood = item == "kindling" ? "twig" : item == "stick" ? "stick" : null;
            for (int i = 0; i < n; i++)
            {
                // side by side round the point, never in each other
                var p = at;
                if (i > 0) p += Quaternion.Euler(0f, i * 137.5f, 0f) * Vector3.forward * (0.35f * Mathf.Sqrt(i));
                p.y = haul.GroundAt(p, at.y);
                if (wood == null)
                {
                    if (!items || !items.SetByHand(item, p, i * 40f, 700000 + laid++)) return;
                    continue;
                }
                foreach (var kd in WoodFire.Kinds)
                {
                    if (kd.kind != wood) continue;
                    var half = Vector3.right * (kd.len * 0.5f);
                    var made = haul.Fire.W.MakeOf(wood, kd.cm, kd.len, 0.1f, p - half, p + half);
                    haul.Fire.W.Pieces.Add(made);
                    haul.Fire.PlaceAt(made, p + Vector3.up * 0.05f, Vector3.right);
                }
            }
        }
        /// <summary>One bulk piece of the material and the weight, lying at the point: hauled like any other</summary>
        public static void Put(string material, float kg, Vector3 at)
        {
            if (kg <= 0f || !Ready()) return;
            Make(haul.Fire, material, kg, at);
        }
        // how thick a wood piece of this kind must be made for WoodFire.MakeOf to give it this weight (MakeOf: the plain size's weight x FireKOf squared)
        static float WoodCm(WoodFireRig rig, string kind, float kg, float len)
        {
            float cm = Mathf.Sqrt(kg * 4f / (Mathf.PI * len * rig.W.DensityOf(kind))) * 100f;
            float k = WoodFire.FireKOf(new WoodPiece { Kind = kind, Cm = cm, Len = len });
            return k > 0f ? cm / k : cm;
        }
        /// <summary>The same, and the piece itself (for hauling's own use and its gate)</summary>
        public static WoodPiece Make(WoodFireRig rig, string material, float kg, Vector3 at)
        {
            float rho = rig.W.DensityOf(material);
            float cm;
            float len;
            if (WoodPiece.IsStone(material))
            {
                // a lump a little longer than thick
                float d = Mathf.Pow(kg * 4f / (Mathf.PI * 1.2f * rho), 1f / 3f);
                cm = d * 100f;
                len = d * 1.2f;
            }
            else
            {
                len = material == "plank" ? 1.2f : 1f;
                cm = Mathf.Sqrt(kg * 4f / (Mathf.PI * len * rho)) * 100f;
            }
            string kind = material == "log" && cm >= 16f ? "trunk" : material;
            // HAUL-PUT-WEIGHT (office, home's yes 31 Dec): with haul.one_weight on WoodFire.MakeOf gives wood its drawn weight (the drawn
            // factor squared), so a log sized by the plain weight came out that much too heavy (12 kg asked, 48 kg laid at wood size 2).
            // The log is sized so that what MakeOf makes weighs what was asked, by the factor of the kind it ends up as. Off: as before.
            var half = Vector3.right * (len * 0.5f);
            if (material == "log" && WoodFire.OneWeightOn)
            {
                float thin = WoodCm(rig, "log", kg, len);
                kind = thin >= 16f ? "trunk" : "log";
                cm = kind == "trunk" ? WoodCm(rig, "trunk", kg, len) : thin;
            }
            // HAUL-PUT-WEIGHT 2 (office, the Lead 31 Dec): every other wood piece too weighs what was asked, by the one scale the arms, the sledge and
            // the builder read (ArmfulSettings.KgOf). With haul.one_weight on that scale counts a plank as drawn (wood size squared) while MakeOf makes it
            // plain, so 6 kg asked lay there as 24 kg at wood size 2, and the rest of a too big plank came back four times too heavy. One piece is made
            // to be weighed, then the thickness is set by it. Off, and for stone: nothing here runs.
            else if (WoodFire.OneWeightOn && !WoodPiece.IsStone(material))
            {
                float got = ArmfulSettings.KgOf(rig.W.MakeOf(kind, cm, len, 0f, at - half, at + half));
                if (got > 1e-6f && Mathf.Abs(got - kg) > 1e-4f * kg) cm *= Mathf.Sqrt(kg / got);
            }
            var p = rig.W.MakeOf(kind, cm, len, 0f, at - half, at + half);
            rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, Vector3.right);
            return p;
        }
    }
}
