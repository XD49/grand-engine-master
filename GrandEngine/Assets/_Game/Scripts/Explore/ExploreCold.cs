using UnityEngine;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-5: the cold on the explore bench, as plain data the bench and the tests both step. It is the ring 1 warmth meter's rule on
    // the ring 1 knobs (ring1_warm_s, ring1_warm_refill_s, ring1_cold_dead_s, ring1_wake_s, ring1_mine_s, ring1_sack_cap,
    // ring1_sack_pick_m, the frost from FeelCore), but its own small copy: WarmthMeter.Tick takes a PlayerState and finds the
    // Engineer and the shared Heat field through Cmds and Heat, and none of those exist in the bench scene.
    //   Away from heat the meter runs down explore_cold_mult seconds a second (the bench is a blizzard: the storm's x2). The start
    //   fire refills it in ring1_warm_refill_s; a far thing's warm light, slowly, in explore_spot_refill_s. Empty: health goes in
    //   ring1_cold_dead_s. Down: the pockets stay where you fell, you wake at the start fire after ring1_wake_s.
    public class ExploreCold
    {
        public float Warm, Hp, Down, Frost, MineT, Clock, MinShare = 1f, FullAt = -1f;
        public int Coal, Ore, Deaths, DropCoal, DropOre; public bool Losing, HasDrop, Woke; public Vector3 DropAt, DiedAt;
        public static bool On => K("cold_on") > 0.5f;
        public static float Max => Mathf.Max(1f, Knobs.Get("ring1_warm_s", 90f));
        public static float MaxHp => Fight.DiverHp;
        public static int Cap => Mathf.Max(1, Knobs.GetI("ring1_sack_cap", 10));
        public int Load => Coal + Ore;
        public float Share => Warm / Max;
        public ExploreCold() { Warm = Max; Hp = MaxHp; }

        // seconds this place takes to fill an empty meter; 0 = no heat here
        public static float RefillAt(ExploreWorld w, Vector3 p)
        {
            if (Flat(p, w.Fire) <= K("fire_warm_m")) return Mathf.Max(0.1f, Knobs.Get("ring1_warm_refill_s", 10f));
            foreach (var l in w.Lands) if (l.warm && Flat(p, l.p) <= K("spot_warm_m")) return Mathf.Max(0.1f, K("spot_refill_s"));
            return 0f;
        }
        public static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        // the seam in reach of this place: 0 none, 1 coal, 2 ore
        public static int SeamAt(ExploreWorld w, Vector3 p)
        {
            foreach (var l in w.Lands) if (l.seam != 0 && Flat(p, l.seamAt) <= K("seam_reach_m")) return l.seam;
            return 0;
        }

        // one step. pos is the walker's place (moved to the fire on waking). Returns false while you are down (no walking).
        public bool Tick(ExploreWorld w, ref Vector3 pos, float dt, bool mine)
        {
            Clock += dt; Woke = false;
            if (!On) { Warm = Max; Hp = MaxHp; Frost = 0f; Losing = false; return true; }
            if (Down > 0f)
            {
                Down -= dt; Frost = 1f;
                if (Down <= 0f) { pos = w.Fire + new Vector3(1.5f, 0f, 0f); pos.y = w.Sample(pos.x, pos.z); Warm = Max; Hp = MaxHp; Frost = 0f; Woke = true; }
                return false;
            }
            float refill = RefillAt(w, pos);
            Losing = refill <= 0f;
            if (Losing) Warm = Mathf.Max(0f, Warm - dt * Mathf.Max(0f, K("cold_mult")));
            else { Warm = Mathf.Min(Max, Warm + Max / refill * dt); if (Flat(pos, w.Fire) <= K("fire_warm_m")) Hp = Mathf.Min(MaxHp, Hp + Knobs.Get("ring1_bunk_heal_hps", 0.2f) * dt); }
            MinShare = Mathf.Min(MinShare, Share);
            Frost = GrandEngine.Feel.FeelCore.Frost(Frost, Share, Losing, dt);
            if (Warm <= 0f)
            {
                Hp -= MaxHp / Mathf.Max(0.1f, Knobs.Get("ring1_cold_dead_s", 20f)) * dt;
                if (Hp <= 0f) // down: the pockets stay here
                {
                    Deaths++; DiedAt = pos; Down = Mathf.Max(0.1f, Knobs.Get("ring1_wake_s", 5f)); MineT = 0f;
                    if (Load > 0) { HasDrop = true; DropAt = pos; DropCoal += Coal; DropOre += Ore; Coal = Ore = 0; } // a second fall before you fetch it: the old sack is lost with it (one place only)
                    return false;
                }
            }
            int seam = mine ? SeamAt(w, pos) : 0;
            if (seam != 0 && Load < Cap) { MineT += dt; if (MineT >= Mathf.Max(0.05f, Knobs.Get("ring1_mine_s", 3f))) { MineT = 0f; if (seam == 1) Coal++; else Ore++; } }
            else MineT = 0f;
            if (HasDrop && Flat(pos, DropAt) <= Knobs.Get("ring1_sack_pick_m", 1.5f))
            {
                int c = Mathf.Min(DropCoal, Cap - Load); Coal += c; DropCoal -= c; int o = Mathf.Min(DropOre, Cap - Load); Ore += o; DropOre -= o;
                HasDrop = DropCoal + DropOre > 0;
            }
            if (FullAt < 0f && Load >= Cap && Flat(pos, w.Fire) <= K("fire_warm_m")) FullAt = Clock; // the goal: a full sack back at the fire. Nothing on screen says so.
            return true;
        }
    }

    // EXP-5: the whole trip by a stand-in player, headless (the batch tool and the tests both run it): out along the lights to the
    // coal and the ore, a full sack, and home. rest = it warms up at every warm light and at the fire before it goes on; without
    // rest it walks straight to the ore and straight back and never stops to warm.
    public static class ExploreTrip
    {
        // the stand-in's way round things: the shortest path over a 2 m grid of free ground, from a to within `within` of b
        static void Path(ExploreWorld w, Vector3 a, Vector3 b, float within, System.Collections.Generic.List<Vector3> outp)
        {
            outp.Clear(); const float cell = 2f, pad = 90f;
            float x0 = Mathf.Max(1f, Mathf.Min(a.x, b.x) - pad), z0 = Mathf.Max(1f, Mathf.Min(a.z, b.z) - pad), x1 = Mathf.Min(w.Size - 1f, Mathf.Max(a.x, b.x) + pad), z1 = Mathf.Min(w.Size - 1f, Mathf.Max(a.z, b.z) + pad);
            int nx = Mathf.Max(2, Mathf.CeilToInt((x1 - x0) / cell) + 1), nz = Mathf.Max(2, Mathf.CeilToInt((z1 - z0) / cell) + 1);
            var cost = new float[nx * nz]; var from = new int[nx * nz]; var free = new sbyte[nx * nz]; for (int i = 0; i < cost.Length; i++) { cost[i] = float.MaxValue; from[i] = -1; }
            Vector3 P(int i) => new Vector3(x0 + (i % nx) * cell, 0f, z0 + (i / nx) * cell);
            bool Ok(int i) { if (free[i] == 0) { var p = P(i); free[i] = (sbyte)(w.Free(p.x, p.z, 0.9f) ? 1 : -1); } return free[i] > 0; }
            int s = Mathf.Clamp(Mathf.RoundToInt((a.z - z0) / cell), 0, nz - 1) * nx + Mathf.Clamp(Mathf.RoundToInt((a.x - x0) / cell), 0, nx - 1), end = -1;
            var open = new System.Collections.Generic.SortedSet<(float f, int i)>(); cost[s] = 0f; open.Add((ExploreCold.Flat(P(s), b), s));
            while (open.Count > 0)
            {
                var cur = open.Min; open.Remove(cur); int c = cur.i; if (ExploreCold.Flat(P(c), b) <= Mathf.Max(within - 0.3f, 0.1f) + (within < 2f ? 1.2f : 0f)) { end = c; break; }
                int cx = c % nx, cz = c / nx;
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                {
                    if ((dx == 0 && dz == 0) || cx + dx < 0 || cz + dz < 0 || cx + dx >= nx || cz + dz >= nz) continue; int n = (cz + dz) * nx + cx + dx; if (!Ok(n)) continue;
                    float g = cost[c] + (dx != 0 && dz != 0 ? 1.4142f : 1f) * cell; if (g >= cost[n]) continue;
                    if (cost[n] < float.MaxValue) open.Remove((cost[n] + ExploreCold.Flat(P(n), b), n));
                    cost[n] = g; from[n] = c; open.Add((g + ExploreCold.Flat(P(n), b), n));
                }
            }
            for (int c = end; c >= 0 && c != s; c = from[c]) outp.Add(P(c));
            outp.Reverse(); outp.Add(b);
        }
        public static string Why = "";
        public struct Stop { public string name; public float t, share, leftShare, walked; }
        public static ExploreCold Run(ExploreWorld w, bool rest, System.Collections.Generic.List<Stop> log, float maxS = 1500f)
        {
            var c = new ExploreCold(); var pos = w.Fire + new Vector3(1.5f, 0f, 0f); pos.y = w.Sample(pos.x, pos.z); float v = K("run_v"), dt = 0.05f, walked = 0f, side = 0f, turn = 1f;
            var chain = w.Lands.FindAll(l => l.warm);
            var way = new System.Collections.Generic.List<Vector3>(); int wi = 0;
            bool Clear(Vector3 a, Vector3 b) { int n = Mathf.Max(1, Mathf.CeilToInt(ExploreCold.Flat(a, b))); for (int i = 1; i <= n; i++) { var q = Vector3.Lerp(a, b, i / (float)n); if (!w.Free(q.x, q.z, 0.7f)) return false; } return true; }
            bool Go(Vector3 to, float within)
            {
                Path(w, pos, to, within, way); wi = 0;
                for (int guard = 0; guard < 40000 && c.Clock < maxS; guard++)
                {
                    if (c.Deaths > 0) return false;
                    if (ExploreCold.Flat(pos, to) <= within) return true;
                    while (wi < way.Count - 1 && ExploreCold.Flat(pos, way[wi]) < 2.5f) wi++;
                    for (int look = Mathf.Min(way.Count - 1, wi + 14); look > wi; look--) if (Clear(pos, way[look])) { wi = look; break; } // cut the corners: the furthest point of the path in a clear line
                    var d = (way.Count > 0 ? way[wi] : to) - pos; d.y = 0f; d.Normalize();
                    if (side > 0f) { d = (d * 0.25f + new Vector3(d.z, 0f, -d.x) * turn).normalized; side -= dt; } // round a trunk, a rock or the wreck: sideways a while
                    var was = pos; if (c.Tick(w, ref pos, dt, false)) { pos = w.Walk(pos, d * v * dt, K("walk_slope_deg"), K("walker_r_m")); float m = ExploreCold.Flat(pos, was); walked += m; if (m < v * dt * 0.3f && side <= 0f) side = 1.5f; }
                }
                Why = $"at {pos}, going to {to} ({ExploreCold.Flat(pos, to):0.0} m off, wanted {within:0.0}), slope {Mathf.Atan(w.Slope(pos.x, pos.z)) * Mathf.Rad2Deg:0} deg, path {way.Count} points";
                return false;
            }
            void Wait(System.Func<bool> done, bool mine) { for (int g = 0; g < 40000 && c.Clock < maxS && c.Deaths == 0 && !done(); g++) c.Tick(w, ref pos, dt, mine); }
            void Note(string name, float arrive) => log?.Add(new Stop { name = name, t = c.Clock, share = arrive, leftShare = c.Share, walked = walked });
            bool Visit(ExploreWorld.Land l, string name)
            {
                if (!Go(l.p, K("spot_warm_m") * 0.85f)) return false; float arrive = c.Share;
                if (l.seam != 0) { if (!Go(l.seamAt, K("seam_reach_m") * 0.7f)) return false; int want = l.seam == 1 ? ExploreCold.Cap / 2 : ExploreCold.Cap; Wait(() => c.Load >= want, true); }
                if (rest) Wait(() => c.Warm >= ExploreCold.Max - 0.01f, false);
                Note(name, arrive); return c.Deaths == 0;
            }
            bool ok = true;
            if (rest)
            {
                for (int i = 0; ok && i < chain.Count; i++) ok = Visit(chain[i], "out " + (i + 1) + (chain[i].seam == 1 ? " coal" : chain[i].seam == 2 ? " ore" : ""));
                for (int i = chain.Count - 2; ok && i >= 0; i--) ok = Visit(new ExploreWorld.Land { p = chain[i].p, warm = true }, "back " + (i + 1));
            }
            else if (chain.Count > 0)
            {
                var ore = chain[chain.Count - 1];
                ok = Go(ore.seamAt, K("seam_reach_m") * 0.7f); if (ok) { Note("ore, no rest", c.Share); Wait(() => c.Load >= ExploreCold.Cap, true); ok = c.Deaths == 0; }
            }
            if (ok) { float before = c.Share; ok = Go(w.Fire, K("fire_warm_m") * 0.5f); if (ok) Note("home", before); }
            if (!ok) Note(c.Deaths > 0 ? "DIED" : "stuck", c.Share);
            return c;
        }
    }
}
