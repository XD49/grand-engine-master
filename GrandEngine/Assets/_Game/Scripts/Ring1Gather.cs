using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // GATHER-1 (director 12-09), behind ring1_gather_on (0). Things lie in the snow round the base, never inside the warm circle:
    //   a seeded scatter ring1_gather_min_m (15) to ring1_gather_max_m (60) from the base. Hold E by one (ring1_gather_reach_m)
    //   while a ring fills and it goes into the sack. No respawn: what is taken stays taken (it is in the save).
    //     scrap chunk  hold ring1_gather_hold_s (0.6)        1 scrap          ring1_gather_scrap_n
    //     coal lump    hold ring1_gather_hold_s              1 coal           ring1_gather_coal_n
    //     snag         hold ring1_gather_snag_s (3)          ring1_gather_snag_wood (2) wood, leaves a stump   ring1_gather_snag_n
    //     crate        hold ring1_gather_crate_s (2)         2-4 mixed (scrap, coal, wood), a ration at ring1_gather_ration_p
    //                  rare: ring1_gather_crate_min..max (6-8) in the world
    //   A crate whose things do not all fit keeps the rest. Wood burns in a coal stove at ring1_wood_fuel_k (0.4) of a coal.
    //   The tinned ration: hold E by a lit fire (any stove: home, burner, campfire) with one in the sack; for ring1_ration_s (180)
    //   the warmth drains at ring1_ration_drain_k (0.5); a small tin icon shows while it lasts. No hunger meter.
    public static class Gather
    {
        public enum Kind : byte { Scrap, Coal, Snag, Crate, Logs } // START-1: Logs (appended), a hand pile of a little wood
        public class Spot { public Kind kind; public Vector3 pos; public int hits; /* START-1: axe swings into a tree */ public readonly List<OreType> left = new List<OreType>(); public bool Taken => left.Count == 0; }
        public static readonly List<Spot> Spots = new List<Spot>();
        public static int Version; // the view rebuilds what it shows when this moves
        public static float RationLeft; // seconds of half drain left (player 0; co-op: per player later)

        public static bool On => Ring1.On && (Knobs.GetI("ring1_gather_on", 0) == 1 || Start1.On); // START-1 implies it
        public static float WoodK => Mathf.Clamp(Knobs.Get("ring1_wood_fuel_k", 0.4f), 0.05f, 1f);
        public static float ReachM => Mathf.Max(0.5f, Knobs.Get("ring1_gather_reach_m", 2.2f));
        public static float RationS => Mathf.Max(1f, Knobs.Get("ring1_ration_s", 180f));
        public static float DrainK => RationLeft > 0f ? Mathf.Clamp01(Knobs.Get("ring1_ration_drain_k", 0.5f)) : 1f;
        public static float EatS => Mathf.Max(0.1f, Knobs.Get("ring1_ration_eat_s", 1f));
        public static float HoldS(Kind k) => Start1.On && k == Kind.Snag ? Start1.SwingS : Mathf.Max(0.1f, k == Kind.Snag ? Knobs.Get("ring1_gather_snag_s", 3f) : k == Kind.Crate ? Knobs.Get("ring1_gather_crate_s", 2f) : Knobs.Get("ring1_gather_hold_s", 0.6f));

        public static void Reset()
        {
            Spots.Clear(); RationLeft = 0f; Version++;
            if (On) Seed(OrePatches.Seed);
        }

        // the same seed gives the same scatter, so a save only keeps what is left in each spot
        public static void Seed(int seed)
        {
            Spots.Clear(); Version++;
            var rng = new System.Random(seed * 31 + 7);
            float min = Mathf.Max(1f, Knobs.Get("ring1_gather_min_m", 15f)), max = Mathf.Max(min + 1f, Knobs.Get("ring1_gather_max_m", 60f));
            int crates = Mathf.Max(0, Knobs.GetI("ring1_gather_crate_min", 6)) + rng.Next(Mathf.Max(0, Knobs.GetI("ring1_gather_crate_max", 8) - Knobs.GetI("ring1_gather_crate_min", 6)) + 1);
            Add(rng, Kind.Scrap, Knobs.GetI("ring1_gather_scrap_n", 14), min, max);
            Add(rng, Kind.Coal, Knobs.GetI("ring1_gather_coal_n", 10), min, max);
            Add(rng, Kind.Snag, Knobs.GetI("ring1_gather_snag_n", 12), min, max);
            Add(rng, Kind.Crate, crates, min, max);
            if (!Start1.On) return;
            // START-1: what the first minutes need, near the dying fire (its own seeded draw after the usual scatter, so that stays as it was)
            var at = Start1.FirePos;
            float nMin = Mathf.Max(1f, Knobs.Get("ring1_zero_near_min_m", 6f)), nMax = Mathf.Max(nMin + 1f, Knobs.Get("ring1_zero_near_max_m", 18f));
            float fMin = Mathf.Max(1f, Knobs.Get("ring1_zero_far_min_m", 12f)), fMax = Mathf.Max(fMin + 1f, Knobs.Get("ring1_zero_far_max_m", 28f));
            Add(rng, Kind.Logs, Knobs.GetI("ring1_zero_logs_n", 9), nMin, nMax, at);
            Add(rng, Kind.Scrap, Knobs.GetI("ring1_zero_scrap_n", 10), nMin, nMax, at);
            Add(rng, Kind.Snag, Knobs.GetI("ring1_zero_tree_n", 4), fMin, fMax, at);
            Add(rng, Kind.Coal, Knobs.GetI("ring1_zero_coal_n", 6), fMin, fMax, at);
            // IMPORT-1 (director's play 12-09): dead axe trees scattered loosely round the start, so the ore cannot be seen from the
            // fire. ring1_zero_wood_n trees between ring1_zero_wood_min_m and _max_m; a share ring1_zero_wood_ore_k of them crowd the
            // side that faces the nearest ore patch (within ring1_zero_wood_ore_deg each way). Own seeded draw after the rest.
            int wn = Mathf.Max(0, Knobs.GetI("ring1_zero_wood_n", 0));
            if (wn == 0) return;
            float wMin = Mathf.Max(1f, Knobs.Get("ring1_zero_wood_min_m", 9f)), wMax = Mathf.Max(wMin + 1f, Knobs.Get("ring1_zero_wood_max_m", 26f));
            int toOre = OrePatches.All.Count > 0 ? Mathf.RoundToInt(wn * Mathf.Clamp01(Knobs.Get("ring1_zero_wood_ore_k", 0.6f))) : 0;
            if (toOre > 0)
            {
                OrePatch near = null; float nd = float.MaxValue;
                foreach (var p in OrePatches.All) { var v = new Vector3(p.x0 + p.w * 0.5f, 0f, p.y0 + p.h * 0.5f) - at; v.y = 0f; if (v.magnitude < nd) { nd = v.magnitude; near = p; } }
                var d = new Vector3(near.x0 + near.w * 0.5f, 0f, near.y0 + near.h * 0.5f) - at;
                float a0 = Mathf.Atan2(d.z, d.x), half = Mathf.Max(1f, Knobs.Get("ring1_zero_wood_ore_deg", 35f)) * Mathf.Deg2Rad;
                Add(rng, Kind.Snag, toOre, wMin, Mathf.Min(wMax, Mathf.Max(wMin + 1f, nd - 4f)), at, a0 - half, a0 + half);
            }
            Add(rng, Kind.Snag, wn - toOre, wMin, wMax, at);
        }

        // START-1b (Lead 12-09: "the player must be able to walk between trees"): under the zero start a standing tree has a trunk
        // collider, so it keeps ring1_zero_tree_gap_m (2.2) between its centre and every other spot (trees, logs, scrap, coal): two
        // trunks never close a lane, and no pile sits behind a trunk. Spots placed before it are not moved.
        public static float TreeGapM => Mathf.Max(0f, Knobs.Get("ring1_zero_tree_gap_m", 2.2f));
        static bool Crowded(Kind k, Vector3 p)
        {
            if (k != Kind.Snag || !Start1.On) return false;
            float g2 = TreeGapM * TreeGapM;
            foreach (var s in Spots) { var v = s.pos - p; v.y = 0f; if (v.sqrMagnitude < g2) return true; }
            return false;
        }

        static void Add(System.Random rng, Kind k, int n, float min, float max, Vector3? from = null, float a0 = 0f, float a1 = Mathf.PI * 2f)
        {
            var c = from ?? Ring1.Base;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = c;
                for (int tries = 0; tries < 12; tries++)
                {
                    float a = a0 == 0f && a1 == Mathf.PI * 2f ? (float)rng.NextDouble() * Mathf.PI * 2f : Mathf.Lerp(a0, a1, (float)rng.NextDouble()), r = Mathf.Sqrt(Mathf.Lerp(min * min, max * max, (float)rng.NextDouble()));
                    p = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                    var t = Grid.ToTile(p);
                    if (Grid.At(t) == null && !OrePatches.HasOre(t) && !Heat.WarmAt(p) && !Crowded(k, p)) break; // never inside the warm circle, never on ore or a building; START-1b: a start tree keeps a walking gap
                }
                var s = new Spot { kind = k, pos = p };
                switch (k)
                {
                    case Kind.Scrap: s.left.Add(OreType.Scrap); break;
                    case Kind.Coal: s.left.Add(OreType.Coal); break;
                    case Kind.Snag: for (int w = 0; w < Mathf.Max(1, Start1.On ? Knobs.GetI("ring1_zero_tree_wood", 6) : Knobs.GetI("ring1_gather_snag_wood", 2)); w++) s.left.Add(OreType.Wood); break; // START-1: a standing tree, much more wood
                    case Kind.Logs: for (int w = 0; w < Mathf.Max(1, Knobs.GetI("ring1_zero_log_wood", 1)); w++) s.left.Add(OreType.Wood); break;
                    case Kind.Crate:
                        int m = 2 + rng.Next(3); var mix = new[] { OreType.Scrap, OreType.Coal, OreType.Wood };
                        for (int j = 0; j < m; j++) s.left.Add(mix[rng.Next(mix.Length)]);
                        if (rng.NextDouble() < Knobs.Get("ring1_gather_ration_p", 0.5f)) s.left.Add(OreType.Ration);
                        break;
                }
                Spots.Add(s);
            }
        }

        // the nearest spot with something left, in reach
        public static int Near(Vector3 p, float slack = 0f)
        {
            if (!On) return -1;
            int best = -1; float bd = (ReachM + slack) * (ReachM + slack);
            for (int i = 0; i < Spots.Count; i++)
            {
                var s = Spots[i]; if (s.Taken) continue;
                var v = s.pos - p; v.y = 0f; if (v.sqrMagnitude <= bd) { bd = v.sqrMagnitude; best = i; }
            }
            return best;
        }

        public static string Name(Kind k) => k == Kind.Scrap ? "scrap" : k == Kind.Coal ? "coal" : k == Kind.Snag ? (Start1.On ? "tree" : "snag") : k == Kind.Logs ? "logs" : "crate";
        public static bool Fits(Spot s, Engineer en) { if (Start1.ToolWhy(s.kind, en) != null) return false; foreach (var t in s.left) if (Pack.Room(t, en, 0, null) > 0) return true; return false; }
        public static string Hint(int i, Engineer en)
        {
            var s = Spots[i];
            if (Start1.ToolWhy(s.kind, en) is string tool) return tool; // START-1: the missing tool
            if (Start1.On && s.kind == Kind.Snag && Fits(s, en)) return $"Hold E: chop the tree ({s.hits}/{Start1.TreeSwings})";
            if (!Fits(s, en)) return Inv1.On ? Inv1.Full : Pack.FullSlots;
            return s.kind == Kind.Snag ? "Hold E: break the snag" : s.kind == Kind.Crate ? "Hold E: open the crate" : $"Hold E: take {Name(s.kind)}";
        }

        // the ration: one in the sack, standing by a lit fire
        public static Stove LitFire(Vector3 p) { var s = Stove.NearestStove(p); return s != null && s.Lit ? s : null; }
        public static bool CanEat(Engineer en) => On && en && !en.Dead && en.CountOf(OreType.Ration) > 0 && LitFire(en.transform.position) != null;

        // WarmthMeter.Tick: the ration's clock runs with the sim (player 0)
        public static void Tick(PlayerState p, float dt) { if (p.id == 0 && RationLeft > 0f) RationLeft = Mathf.Max(0f, RationLeft - dt); }
    }

    public static partial class Cmds
    {
        // GATHER-1: id = the spot. Takes what fits; a crate keeps the rest
        static CmdResult ApplyGather(Cmd c)
        {
            if (!Gather.On) return No("off");
            var en = Who(c.player);
            if (!en || en.Dead) return No("nobody");
            if (c.id < 0 || c.id >= Gather.Spots.Count) return No("no such spot");
            var s = Gather.Spots[c.id];
            if (s.Taken) return No("nothing left");
            var v = s.pos - en.transform.position; v.y = 0f; float m = Gather.ReachM + 0.8f;
            if (v.sqrMagnitude > m * m) return No(Tune.TooFar);
            if (Start1.ToolWhy(s.kind, en) is string tool) return No(tool); // START-1: an axe for a tree, a pick for coal
            if (Start1.On && s.kind == Gather.Kind.Snag && s.hits + 1 < Start1.TreeSwings && Gather.Fits(s, en))
            { s.hits++; Gather.Version++; Telemetry.Log("tree_swing", "hits", s.hits); return new CmdResult { code = 1, n = 0 }; } // a swing; the last one fells it
            int n = 0;
            for (int i = s.left.Count - 1; i >= 0; i--)
            {
                var t = s.left[i];
                if (Pack.Room(t, en, 0, null) <= 0) continue;
                en.Add(t); s.left.RemoveAt(i); n++;
            }
            if (n == 0) return No(Inv1.On ? Inv1.Full : Pack.FullSlots);
            Gather.Version++;
            Telemetry.Log("gather", "kind", Gather.Name(s.kind), "n", n, "left", s.left.Count);
            if (s.kind == Gather.Kind.Snag) s.hits = Start1.TreeSwings; // felled (what did not fit stays in the fallen tree)
            Sack.RaisePicked(n, s.pos, s.kind == Gather.Kind.Coal ? OreType.Coal : s.kind == Gather.Kind.Snag || s.kind == Gather.Kind.Logs ? OreType.Wood : OreType.Scrap);
            return new CmdResult { code = 1, n = n };
        }

        // GATHER-1: eat a tinned ration by a lit fire
        static CmdResult ApplyEat(Cmd c)
        {
            var en = Who(c.player);
            if (!Gather.CanEat(en)) return No("Eat it by a lit fire");
            en.RemoveAt(en.carry.LastIndexOf(OreType.Ration));
            Gather.RationLeft = Gather.RationS;
            Telemetry.Log("ration_eaten", "s", Gather.RationS);
            return Done();
        }
    }

    // the view: grey boxes for each spot (a snag that is taken leaves its stump), and the small tin icon while a ration lasts
    public class GatherView : MonoBehaviour
    {
        readonly List<GameObject> shown = new List<GameObject>(), stumps = new List<GameObject>();
        int seen = -1, count = -1;
        public static GatherView Make(Transform parent)
        {
            var g = new GameObject("Gather"); g.transform.SetParent(parent, false);
            return g.AddComponent<GatherView>();
        }

        void Rebuild()
        {
            foreach (var g in shown) if (g) Destroy(g);
            foreach (var g in stumps) if (g) Destroy(g);
            shown.Clear(); stumps.Clear();
            foreach (var s in Gather.Spots)
            {
                var root = new GameObject("Spot_" + s.kind).transform; root.SetParent(transform, false); root.position = s.pos;
                GameObject stump = null;
                if (s.kind == Gather.Kind.Snag && Start1.On) // IMPORT-1 (Lead 12-09): a standing start tree has an unseen trunk you cannot walk through (gone once felled)
                {
                    float cr = Mathf.Max(0.05f, Knobs.Get("ring1_zero_tree_col_r", 0.35f)), ch = Mathf.Max(0.5f, Knobs.Get("ring1_zero_tree_col_h", 2.6f));
                    BaseArt.Blocker("TrunkCol", root, PrimitiveType.Capsule, new Vector3(cr * 2f, ch * 0.5f, cr * 2f), new Vector3(0f, ch * 0.5f, 0f));
                }
                if (PropArt.Use(PropArt.Gather)) // IMPORT-1: Art's props, one variant per spot from its index (stable), turned by its spot
                {
                    int v = shown.Count; string name = s.kind == Gather.Kind.Scrap ? (v % 3 == 0 ? "ScrapChunkA" : v % 3 == 1 ? "ScrapChunkB" : "ScrapChunkC")
                        : s.kind == Gather.Kind.Coal ? "CoalHeapA" : s.kind == Gather.Kind.Snag ? (v % 2 == 0 ? "DeadTreeA" : "DeadTreeB")
                        : s.kind == Gather.Kind.Logs ? "LogPileA" : "SupplyCrateA";
                    var art = PropArt.Make(PropArt.Gather, name, root);
                    if (art)
                    {
                        art.transform.RotateAround(root.position, Vector3.up, (s.pos.x * 37f + s.pos.z * 53f) % 360f);
                        if (s.kind == Gather.Kind.Snag) stump = Prim.Shape(PrimitiveType.Cylinder, "Stump", root, new Vector3(0.4f, 0.2f, 0.4f), new Vector3(0f, 0.2f, 0f), new Color(0.22f, 0.18f, 0.15f), false);
                        shown.Add(root.gameObject); stumps.Add(stump); continue;
                    }
                }
                switch (s.kind)
                {
                    case Gather.Kind.Scrap:
                        var a = Prim.Box("Chunk", root, new Vector3(0.6f, 0.12f, 0.4f), new Vector3(0f, 0.08f, 0f), new Color(0.42f, 0.25f, 0.15f), false);
                        a.transform.rotation = Quaternion.Euler(8f, s.pos.x * 37f % 360f, 14f);
                        break;
                    case Gather.Kind.Coal:
                        Prim.Shape(PrimitiveType.Sphere, "Lump", root, new Vector3(0.45f, 0.3f, 0.4f), new Vector3(0f, 0.12f, 0f), new Color(0.07f, 0.07f, 0.08f), false);
                        break;
                    case Gather.Kind.Snag:
                        var bark = new Color(0.22f, 0.18f, 0.15f);
                        var tr = Prim.Shape(PrimitiveType.Cylinder, "Trunk", root, new Vector3(0.22f, 1.1f, 0.22f), new Vector3(0f, 1.1f, 0f), bark, false);
                        tr.transform.rotation = Quaternion.Euler(6f, 0f, 4f);
                        var br = Prim.Box("Branch", root, new Vector3(0.6f, 0.06f, 0.06f), new Vector3(0.3f, 1.6f, 0f), bark, false); br.transform.rotation = Quaternion.Euler(0f, 30f, 35f);
                        stump = Prim.Shape(PrimitiveType.Cylinder, "Stump", root, new Vector3(0.26f, 0.15f, 0.26f), new Vector3(0f, 0.15f, 0f), bark, false);
                        break;
                    case Gather.Kind.Logs: // START-1: three short logs
                        for (int j = 0; j < 3; j++) { var lg = Prim.Box("Log", root, new Vector3(0.7f, 0.12f, 0.12f), new Vector3(0f, 0.07f + 0.11f * (j / 2), (j % 2 - 0.5f) * 0.14f + (j / 2) * 0.07f), new Color(0.25f, 0.17f, 0.1f), false); lg.transform.rotation = Quaternion.Euler(0f, s.pos.z * 23f % 360f, 0f); }
                        break;
                    case Gather.Kind.Crate:
                        Prim.Box("Crate", root, new Vector3(0.8f, 0.55f, 0.6f), new Vector3(0f, 0.28f, 0f), new Color(0.3f, 0.32f, 0.28f), false);
                        Prim.Box("Band", root, new Vector3(0.82f, 0.06f, 0.62f), new Vector3(0f, 0.45f, 0f), new Color(0.5f, 0.4f, 0.2f), false);
                        break;
                }
                shown.Add(root.gameObject); stumps.Add(stump);
            }
            count = Gather.Spots.Count;
        }

        void Update()
        {
            if (!Gather.On) { if (count > 0) { foreach (var g in shown) if (g) Destroy(g); shown.Clear(); stumps.Clear(); count = 0; } return; }
            if (count != Gather.Spots.Count) { Rebuild(); seen = -1; }
            if (seen == Gather.Version) return;
            seen = Gather.Version;
            for (int i = 0; i < shown.Count && i < Gather.Spots.Count; i++)
            {
                var s = Gather.Spots[i]; var root = shown[i]; if (!root) continue;
                if (s.kind == Gather.Kind.Snag)
                {
                    root.SetActive(true);
                    foreach (Transform ch in root.transform) ch.gameObject.SetActive(s.Taken ? ch.gameObject == stumps[i] : ch.gameObject != stumps[i]);
                }
                else root.SetActive(!s.Taken);
            }
        }

        void OnGUI()
        {
            if (!Gather.On || Gather.RationLeft <= 0f) return;
            float sc = 1f, x = 24f * Screen.height / 1080f + 464f, y = 895f * Screen.height / 1080f; // right of the health bar (Sack.cs: the bars at 900/1080, 220 + 12 + 220 px)
            var c = GUI.color;
            GUI.color = new Color(0.62f, 0.64f, 0.66f, 0.95f); GUI.DrawTexture(new Rect(x, y, 14f * sc, 16f * sc), Texture2D.whiteTexture); // the tin
            GUI.color = new Color(0.75f, 0.45f, 0.2f, 0.95f); GUI.DrawTexture(new Rect(x, y + 5f * sc, 14f * sc, 5f * sc), Texture2D.whiteTexture); // its label band
            GUI.color = new Color(0.9f, 0.85f, 0.7f, 0.9f); GUI.DrawTexture(new Rect(x, y + 18f * sc, 14f * sc * Gather.RationLeft / Gather.RationS, 2f * sc), Texture2D.whiteTexture); // what is left
            GUI.color = c;
        }
    }
}
