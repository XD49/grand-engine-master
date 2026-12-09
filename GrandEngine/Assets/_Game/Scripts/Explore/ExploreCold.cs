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
    // EXP-6: coal is the route's currency. A far light is a cold brazier with a pilot glow: unfed it warms slowly and only up to
    // explore_pilot_cap of the meter (a last resort, not a dead end). Hold E beside it with coal in the sack: 1 coal, it flares for
    // explore_brazier_burn_s, warms fast (explore_brazier_refill_s) and to the full, and its pool is wider (explore_brazier_fed_m).
    // The start fire gives explore_start_coal to set out with. The sack is shared: every coal carried is one ore less.
    // EXP-7: the hunter, a bench creature (plain data here; the bench hangs a Raider4Body on it). It sleeps at its lair by the far
    // ore, wakes when explore_wake_after_lumps have been mined there, and follows you a little slower than you run. Contact: a
    // strike for explore_hunter_hit, then it stands explore_hunter_gap_s. No gun on the bench: FIRE is the defence. It will not
    // step into the pool of a FED brazier and waits at the edge of the light (a pilot does not stop it). It gives up at the start fire.
    public class ExploreHunter
    {
        public Vector3 At; public int State, Strikes; public float StrikeT, SideT, Turn = 1f, Yaw, Speed, Nearest = 9999f; public bool AtEdge, Placed; public int Wakes;
        public float RecoilT, StandT, LoseT, HoldT, RoundT, RoundSign = 1f; public bool WasLit, Held; public bool LampArmed = true; public int Recoils, Lost; // EXP-8: the lamp flinch, the stand after a strike, losing you // State: 0 asleep, 1 hunting, 2 going home
        public static bool On => K("hunter_on") > 0.5f && ExploreCold.BrazierOn;
        public bool Hunting => State == 1;
        // EXP-8: faster than you run (explore_hunter_speed_mult), and faster still on the lake ice (explore_hunter_ice_mult)
        public static float HunterV(ExploreWorld w, Vector3 at) => K("run_v") * K("hunter_speed_mult") * (K("ice_on") > 0.5f && w.OnIce(at) ? Mathf.Max(1f, K("hunter_ice_mult")) : 1f);
        public void Step(ExploreWorld w, ExploreCold c, Vector3 player, bool playerUp, float dt)
        {
            if (!Placed) { At = w.Lair; Placed = true; }
            Speed = 0f; AtEdge = false; if (!On) { State = 0; return; }
            bool home = ExploreCold.Flat(player, w.Fire) <= K("fire_warm_m");
            if (State == 0) { if (c.RichMined >= Mathf.Max(1, (int)K("wake_after_lumps")) && playerUp && !home) { State = 1; Wakes++; } else return; }
            if (State == 1 && (home || !playerUp)) State = 2;
            if (StrikeT > 0f) StrikeT -= dt; // (the gap between two strikes)
            var goal = State == 1 ? player : w.Lair; var d = goal - At; d.y = 0f; float dist = d.magnitude;
            if (State == 2 && dist < 2f) { State = 0; c.RichMined = 0; LampArmed = true; return; }
            if (State == 1)
            {
                Nearest = Mathf.Min(Nearest, dist);
                // EXP-8: it loses you: further than explore_hunter_lose_m (out of its sight in the fog) for explore_hunter_lose_s, and it goes home to sleep
                LoseT = dist > K("hunter_lose_m") ? LoseT + dt : 0f;
                if (LoseT >= K("hunter_lose_s")) { State = 2; LoseT = 0f; Lost++; return; }
            }
            if (StandT > 0f) { StandT -= dt; return; } // it stands a moment after a strike
            bool lit = State == 1 && c.FedPool(w, player, 0f) >= 0; // you stand in a fed light
            // EXP-8: a fed light that held it off dazzles it: when you step out of the light it stands explore_hunter_hold_s more
            // before it comes. That head start is what a fed brazier buys you on the next leg.
            if (State == 1) { if (WasLit && !lit && Held) { HoldT = Mathf.Max(0f, K("hunter_hold_s")); Held = false; } WasLit = lit; if (!lit && HoldT <= 0f) Held = false; }
            if (HoldT > 0f) { HoldT -= dt; if (State == 1 && !lit) return; }
            if (State == 1 && dist <= K("hunter_reach_m"))
            {
                if (!lit) { if (StrikeT <= 0f) { c.Hp -= K("hunter_hit"); StrikeT = Mathf.Max(0.1f, K("hunter_gap_s")); StandT = Mathf.Max(0f, K("hunter_stand_s")); Strikes++; LampArmed = true; } return; }
                if (c.FedPool(w, At, K("hunter_edge_m")) < 0) return; // you stand just inside a fed light and it just outside: it waits (in the light itself it backs out, below)
            }
            // EXP-8: the hand lamp: coming within explore_hunter_lamp_m it flinches once (explore_hunter_recoil_s), then comes on; it flinches
            // again only after it has struck, or after a fed light has held it off
            if (State == 1 && LampArmed && !lit && dist <= K("hunter_lamp_m") && dist > K("hunter_reach_m")) { RecoilT = Mathf.Max(0f, K("hunter_recoil_s")); LampArmed = false; Recoils++; }
            if (RecoilT > 0f) RecoilT -= dt;
            d /= Mathf.Max(dist, 1e-4f);
            if (SideT > 0f) { d = (d * 0.25f + new Vector3(d.z, 0f, -d.x) * Turn).normalized; SideT -= dt; }
            float v = HunterV(w, At) * w.SpeedOn(At, d) * (RecoilT > 0f && State == 1 ? Mathf.Clamp(K("hunter_recoil_v"), 0f, 1f) : 1f), edge = K("hunter_edge_m");
            var np = w.Walk(At, d * v * dt, K("walk_slope_deg"), K("hunter_r_m")); int pool = c.FedPool(w, np, edge);
            if (pool >= 0) // the light: round its edge toward you, or stand and wait
            {
                AtEdge = true; LampArmed = true; if (State == 1 && c.FedPool(w, player, 0f) == pool) Held = true; var bowl = w.Lands[pool].fireAt; var rad = At - bowl; rad.y = 0f; float R = K("brazier_fed_m") + edge + 0.05f;
                if (rad.sqrMagnitude < 1e-4f) rad = Vector3.forward; rad.Normalize(); var tan = new Vector3(-rad.z, 0f, rad.x); bool litHere = State == 1 && c.FedPool(w, player, 0f) == pool;
                bool inside = ExploreCold.Flat(At, bowl) < R - 0.2f; // the bowl was fed with it standing here: it backs out
                // EXP-8: round the edge by the shorter way to the side of the light its prey is on (you, or its lair when it goes home).
                // While you stand in the light it prowls fast (explore_hunter_prowl), so it is on your side when you step out; it stands
                // only when it is there. Round the edge it steps over whatever lies there (the far thing itself, a rock, a bank).
                var toG = goal - bowl; toG.y = 0f; float ang = toG.sqrMagnitude < 4f ? 0f : Vector3.Angle(rad, toG), cross = rad.z * toG.x - rad.x * toG.z;
                if (RoundT <= 0f) { RoundSign = ang > 170f ? (Turn < 0f ? -1f : 1f) : cross > 0f ? -1f : 1f; RoundT = 0.5f; }
                RoundT -= dt;
                if (!inside && litHere && ang < 4f) np = At;
                else
                {
                    float pv = v * (litHere ? Mathf.Max(1f, K("hunter_prowl")) : 1f), arc = Mathf.Min(pv * dt, litHere ? ang * Mathf.Deg2Rad * R : 1e9f);
                    var q = inside ? At + rad * v * dt : At + tan * RoundSign * arc; var r2 = q - bowl; r2.y = 0f; if (!inside && r2.magnitude < R) q = bowl + r2.normalized * R;
                    np = new Vector3(Mathf.Clamp(q.x, 1f, w.Size - 1f), 0f, Mathf.Clamp(q.z, 1f, w.Size - 1f)); np.y = w.Sample(np.x, np.z); if (!inside && c.FedPool(w, np, edge) >= 0) np = At;
                }
            }
            else if (ExploreCold.Flat(np, At) < v * dt * 0.3f && SideT <= 0f) { SideT = 1.2f; Turn = -Turn; }
            Speed = ExploreCold.Flat(np, At) / Mathf.Max(dt, 1e-4f); if (Speed > 0.2f) Yaw = Mathf.Atan2(np.x - At.x, np.z - At.z) * Mathf.Rad2Deg;
            At = np;
        }
    }

    public class ExploreCold
    {
        // EXP-7: the lumps left in the far rich seam and the near poor one, the rich lumps mined since the hunter last slept, the hunter
        public int RichLeft, PoorLeft, RichMined; public readonly ExploreHunter Hunter = new();
        // the fed brazier whose pool (plus pad) this place is in, -1 = none
        public int FedPool(ExploreWorld w, Vector3 p, float pad)
        {
            for (int i = 0; i < w.Lands.Count && i < Burn.Length; i++) if (Burn[i] > 0f && w.Lands[i].warm && Flat(p, w.Lands[i].fireAt) <= K("brazier_fed_m") + pad) return i;
            return -1;
        }
        public float Warm, Hp, Down, Frost, MineT, FeedT, Clock, MinShare = 1f, FullAt = -1f, HomeAt = -1f;
        public int Coal, Ore, Deaths, DropCoal, DropOre, Feeds, HomeOre; public bool Losing, HasDrop, Woke; public Vector3 DropAt, DiedAt;
        public float[] Burn = new float[0]; // per far thing: how long its fed brazier still burns (s)
        public static bool On => K("cold_on") > 0.5f;
        public static bool BrazierOn => K("brazier_on") > 0.5f;
        public static float Max => Mathf.Max(1f, Knobs.Get("ring1_warm_s", 90f));
        public static float MaxHp => Fight.DiverHp;
        public static int Cap => Mathf.Max(1, Knobs.GetI("ring1_sack_cap", 10));
        public int Load => Coal + Ore;
        public float Share => Warm / Max;
        public ExploreCold() { Warm = Max; Hp = MaxHp; if (BrazierOn) Coal = Mathf.Clamp((int)K("start_coal"), 0, Cap); RichLeft = Mathf.Max(1, (int)K("rich_lumps")); PoorLeft = Mathf.Max(0, (int)K("poor_lumps")); }
        public bool Burning(int i) => i >= 0 && i < Burn.Length && Burn[i] > 0f;

        // the heat at this place: seconds it takes to fill an empty meter (0 = no heat here), and how full it can make you (0..1)
        public float Heat(ExploreWorld w, Vector3 p, out float cap)
        {
            cap = 1f;
            if (Flat(p, w.Fire) <= K("fire_warm_m")) return Mathf.Max(0.1f, Knobs.Get("ring1_warm_refill_s", 10f));
            bool pilot = false;
            for (int i = 0; i < w.Lands.Count; i++)
            {
                var l = w.Lands[i]; if (!l.warm) continue;
                if (!BrazierOn) { if (Flat(p, l.p) <= K("spot_warm_m")) return Mathf.Max(0.1f, K("spot_refill_s")); continue; } // EXP-5: a free heater
                float d = Flat(p, l.fireAt);
                if (Burning(i) && d <= K("brazier_fed_m")) return Mathf.Max(0.1f, K("brazier_refill_s"));
                pilot |= d <= K("spot_warm_m");
            }
            if (!pilot) return 0f;
            cap = Mathf.Clamp01(K("pilot_cap")); return Mathf.Max(0.1f, K("spot_refill_s"));
        }
        public static float RefillAt(ExploreWorld w, Vector3 p) => new ExploreCold().Heat(w, p, out _); // with nothing fed
        public static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        // the seam in reach of this place: 0 none, 1 coal, 2 the far rich ore, 3 the near poor ore
        public static int SeamAt(ExploreWorld w, Vector3 p)
        {
            if (w.HasPoor && Flat(p, w.PoorAt) <= K("seam_reach_m")) return 3;
            foreach (var l in w.Lands) if (l.seam != 0 && Flat(p, l.seamAt) <= K("seam_reach_m")) return l.seam;
            return 0;
        }
        // the brazier in reach of this place (its index in w.Lands), -1 = none. The light that lies has a bowl too, and it never takes.
        public static int BrazierAt(ExploreWorld w, Vector3 p, bool dead = false)
        {
            for (int i = 0; i < w.Lands.Count; i++) if ((w.Lands[i].warm || dead) && Flat(p, w.Lands[i].fireAt) <= K("brazier_reach_m")) return i;
            return -1;
        }

        // one step. pos is the walker's place (moved to the fire on waking). Returns false while you are down (no walking).
        public bool Tick(ExploreWorld w, ref Vector3 pos, float dt, bool mine, bool feed = false)
        {
            Clock += dt; Woke = false;
            if (Burn.Length != w.Lands.Count) Burn = new float[w.Lands.Count];
            for (int i = 0; i < Burn.Length; i++) if (Burn[i] > 0f) Burn[i] -= dt;
            if (!On) { Warm = Max; Hp = MaxHp; Frost = 0f; Losing = false; return true; }
            if (Down > 0f)
            {
                Down -= dt; Frost = 1f; Hunter.Step(w, this, pos, false, dt);
                if (Down <= 0f) { pos = w.Fire + new Vector3(1.5f, 0f, 0f); pos.y = w.Sample(pos.x, pos.z); Warm = Max; Hp = MaxHp; Frost = 0f; Woke = true; if (BrazierOn) Coal = Mathf.Max(Coal, Mathf.Clamp((int)K("start_coal"), 0, Cap)); } // the fire sets you out again
                return false;
            }
            float refill = Heat(w, pos, out float cap); bool atFire = Flat(pos, w.Fire) <= K("fire_warm_m");
            Losing = refill <= 0f;
            if (Losing) Warm = Mathf.Max(0f, Warm - dt * Mathf.Max(0f, K("cold_mult")) * (K("ice_on") > 0.5f && w.OnIce(pos) ? Mathf.Max(1f, K("ice_cold_mult")) : 1f)); // EXP-7: the lake ice is colder
            else { if (Warm < cap * Max) Warm = Mathf.Min(cap * Max, Warm + Max / refill * dt); if (atFire) Hp = Mathf.Min(MaxHp, Hp + Knobs.Get("ring1_bunk_heal_hps", 0.2f) * dt); } // a pilot only holds you at its cap
            MinShare = Mathf.Min(MinShare, Share);
            Frost = GrandEngine.Feel.FeelCore.Frost(Frost, Share, Losing, dt);
            if (Warm <= 0f) Hp -= MaxHp / Mathf.Max(0.1f, Knobs.Get("ring1_cold_dead_s", 20f)) * dt;
            Hunter.Step(w, this, pos, true, dt); // EXP-7: it may strike
            if (Hp <= 0f) // down (the cold, or the hunter): the pockets stay here
            {
                Deaths++; DiedAt = pos; Down = Mathf.Max(0.1f, Knobs.Get("ring1_wake_s", 5f)); MineT = FeedT = 0f;
                if (Load > 0) { HasDrop = true; DropAt = pos; DropCoal += Coal; DropOre += Ore; Coal = Ore = 0; } // a second fall before you fetch it: the old sack is lost with it (one place only)
                return false;
            }
            int seam = mine ? SeamAt(w, pos) : 0; if ((seam == 2 && RichLeft <= 0) || (seam == 3 && PoorLeft <= 0)) seam = 0; // a seam runs out
            if (seam != 0 && Load < Cap) { MineT += dt; if (MineT >= Mathf.Max(0.05f, Knobs.Get("ring1_mine_s", 3f))) { MineT = 0f; if (seam == 1) Coal++; else { Ore++; if (seam == 2) { RichLeft--; RichMined++; } else PoorLeft--; } } }
            else MineT = 0f;
            int bz = feed && BrazierOn && Coal > 0 ? BrazierAt(w, pos) : -1; // hold E: one coal into the bowl
            if (bz >= 0 && !Burning(bz)) { FeedT += dt; if (FeedT >= Mathf.Max(0.05f, K("feed_s"))) { FeedT = 0f; Coal--; Feeds++; Burn[bz] = Mathf.Max(1f, K("brazier_burn_s")); } }
            else FeedT = 0f;
            if (HasDrop && Flat(pos, DropAt) <= Knobs.Get("ring1_sack_pick_m", 1.5f))
            {
                int c = Mathf.Min(DropCoal, Cap - Load); Coal += c; DropCoal -= c; int o = Mathf.Min(DropOre, Cap - Load); Ore += o; DropOre -= o;
                HasDrop = DropCoal + DropOre > 0;
            }
            if (atFire && Ore > HomeOre) { HomeOre = Ore; HomeAt = Clock; } // ore brought home
            if (FullAt < 0f && Load >= Cap && atFire) FullAt = Clock; // the goal: a full sack back at the fire. Nothing on screen says so.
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
        public struct Stop { public string name; public float t, share, leftShare, walked; public bool fed; public int coal, ore; }
        static readonly System.Collections.Generic.Dictionary<(int, int, int, int, int), System.Collections.Generic.List<Vector3>> paths = new();
        static ExploreWorld pathsOf;
        // The trip. rest = it stops at every light on the way out and back; without rest it walks straight to the ore and straight back.
        // EXP-6: mask = which of those stops it feeds a coal to (bit 0 = the first light out ... then the lights on the way back;
        // -1 = every one it has coal for). It mines only the coal its plan still needs, feeds before it mines, and fills the rest of
        // the sack with ore. noCoal = it never mines coal (a first-timer's trip: the two it set out with, then ore).
        public static ExploreCold Run(ExploreWorld w, bool rest, System.Collections.Generic.List<Stop> log, float maxS = 1500f, int mask = -1, bool noCoal = false, bool safe = false, int plan = 0)
        {
            if (pathsOf != w) { paths.Clear(); pathsOf = w; }
            var c = new ExploreCold(); var pos = w.Fire + new Vector3(1.5f, 0f, 0f); pos.y = w.Sample(pos.x, pos.z); float v = K("run_v"), dt = 0.05f, walked = 0f, side = 0f, turn = 1f;
            var chain = w.Lands.FindAll(l => l.warm); bool bz = ExploreCold.BrazierOn;
            System.Collections.Generic.List<Vector3> way = null; int wi = 0;
            bool Clear(Vector3 a, Vector3 b) { int n = Mathf.Max(1, Mathf.CeilToInt(ExploreCold.Flat(a, b))); for (int i = 1; i <= n; i++) { var q = Vector3.Lerp(a, b, i / (float)n); if (!w.Free(q.x, q.z, 0.7f)) return false; } return true; }
            bool Go(Vector3 to, float within)
            {
                var key = (Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.z), Mathf.RoundToInt(to.x * 2f), Mathf.RoundToInt(to.z * 2f), Mathf.RoundToInt(within * 10f));
                if (!paths.TryGetValue(key, out way)) { way = new System.Collections.Generic.List<Vector3>(); Path(w, pos, to, within, way); paths[key] = way; }
                wi = 0;
                for (int guard = 0; guard < 40000 && c.Clock < maxS; guard++)
                {
                    if (c.Deaths > 0 || (safe && c.Hp < ExploreCold.MaxHp - 0.5f)) return false; // safe: a plan that eats health is no plan
                    if (ExploreCold.Flat(pos, to) <= within) return true;
                    while (wi < way.Count - 1 && ExploreCold.Flat(pos, way[wi]) < 2.5f) wi++;
                    for (int look = Mathf.Min(way.Count - 1, wi + 14); look > wi; look--) if (Clear(pos, way[look])) { wi = look; break; } // cut the corners: the furthest point of the path in a clear line
                    var d = (way.Count > 0 ? way[wi] : to) - pos; d.y = 0f; d.Normalize();
                    if (side > 0f) { d = (d * 0.25f + new Vector3(d.z, 0f, -d.x) * turn).normalized; side -= dt; } // round a trunk, a rock or the wreck: sideways a while
                    var was = pos; if (c.Tick(w, ref pos, dt, false)) { pos = w.Walk(pos, d * v * w.SpeedOn(pos, d) * dt, K("walk_slope_deg"), K("walker_r_m")); float m = ExploreCold.Flat(pos, was); walked += m; if (m < v * dt * 0.3f && side <= 0f) side = 1.5f; }
                }
                Why = $"at {pos}, going to {to} ({ExploreCold.Flat(pos, to):0.0} m off, wanted {within:0.0}), slope {Mathf.Atan(w.Slope(pos.x, pos.z)) * Mathf.Rad2Deg:0} deg, path {way.Count} points";
                return false;
            }
            // it stands (to warm, to mine) only while the hunter is not on it: outside a fed light it runs when the hunter is close
            bool Flee() => c.Hunter.Hunting && c.FedPool(w, pos, 0f) < 0 && ExploreCold.Flat(c.Hunter.At, pos) < K("hunter_flee_m");
            void Wait(System.Func<bool> done, bool mine, bool feed = false) { for (int g = 0; g < 40000 && c.Clock < maxS && c.Deaths == 0 && !done() && (feed || !Flee()); g++) c.Tick(w, ref pos, dt, mine, feed); }
            void Note(string name, float arrive, bool fed = false) => log?.Add(new Stop { name = name, t = c.Clock, share = arrive, leftShare = c.Share, walked = walked, fed = fed, coal = c.Coal, ore = c.Ore });
            var stops = Visits(w, plan, out int outN); int visits = stops.Count, vi = 0;
            int Later(int from) { int n = 0; for (int i = from; i < visits; i++) if (mask < 0 || (mask & (1 << i)) != 0) n++; return n; } // feeds the plan still wants from this stop on
            bool Visit(ExploreWorld.Land l, string name, bool seamToo, bool poor)
            {
                int li = w.Lands.FindIndex(x => x.p == l.p); bool fed = false; float arrive;
                if (bz)
                {
                    if (!Go(l.fireAt, K("brazier_reach_m") * 0.6f)) return false; arrive = c.Share;
                    bool want = mask < 0 || (mask & (1 << vi)) != 0;
                    if (want && c.Coal > 0 && !c.Burning(li)) { Wait(() => c.Burning(li), false, true); fed = c.Burning(li); }
                }
                else { if (!Go(l.p, K("spot_warm_m") * 0.85f)) return false; arrive = c.Share; }
                if (seamToo && l.seam == 1)
                {
                    if (!Go(l.seamAt, K("seam_reach_m") * 0.7f)) return false;
                    bool owe = bz && !noCoal && !fed && !c.Burning(li) && (mask < 0 || (mask & (1 << vi)) != 0); // came with no coal: mine one, then feed
                    int want = !bz ? ExploreCold.Cap / 2 : noCoal ? 0 : Mathf.Min(ExploreCold.Cap, Later(vi + 1) + (owe ? 1 : 0)); Wait(() => c.Coal >= want || c.Load >= ExploreCold.Cap, true);
                    if (owe && c.Coal > 0) { if (!Go(l.fireAt, K("brazier_reach_m") * 0.6f)) return false; Wait(() => c.Burning(li), false, true); fed = c.Burning(li); }
                }
                if (seamToo && l.seam == 2) { if (!Go(l.seamAt, K("seam_reach_m") * 0.7f)) return false; Wait(() => c.Load >= ExploreCold.Cap || c.RichLeft <= 0, true); }
                if (poor && w.HasPoor) { if (!Go(w.PoorAt, K("seam_reach_m") * 0.7f)) return false; Wait(() => c.Load >= ExploreCold.Cap || c.PoorLeft <= 0, true); }
                if (rest) { if (ExploreCold.Flat(pos, l.fireAt) > K("spot_warm_m") * 0.8f && !Go(l.fireAt, K("brazier_reach_m") * 0.6f)) return false; Wait(() => c.Warm >= ExploreCold.Max * (bz && !c.Burning(li) ? Mathf.Clamp01(K("pilot_cap")) : 1f) - 0.01f, false); }
                Note(name, arrive, fed); vi++; return c.Deaths == 0;
            }
            bool ok = true;
            if (rest) foreach (var s in stops) { ok = Visit(s.l, s.name, s.seam, s.poor); if (!ok) break; }
            else if (chain.Count > 0)
            {
                var ore = chain[chain.Count - 1];
                ok = Go(ore.seamAt, K("seam_reach_m") * 0.7f); if (ok) { Note("ore, no rest", c.Share); Wait(() => c.Load >= ExploreCold.Cap || c.RichLeft <= 0, true); ok = c.Deaths == 0; }
            }
            if (ok) { float before = c.Share; ok = Go(w.Fire, K("fire_warm_m") * 0.5f); if (ok) { c.Tick(w, ref pos, dt, false); Note("home", before); } }
            if (!ok) Note(c.Deaths > 0 ? "DIED" : "stuck", c.Share);
            return c;
        }
        // EXP-7: the plans. 0 = the far rich ore by every light; 1 = the near poor ore (two lights out, no hunter); 2 = the far ore,
        // home across the lake ice; 3 = the far ore, the ice both ways; 4 = the far ore, the ice on the way out only.
        // The ice crossing skips the light between its two ends (and its coal, if the coal is there).
        public static readonly string[] PlanName = { "FAR ORE, every light", "NEAR POOR ORE", "FAR ORE, ice on the way home", "FAR ORE, ice both ways", "FAR ORE, ice on the way out" };
        public static System.Collections.Generic.List<(ExploreWorld.Land l, string name, bool seam, bool poor)> Visits(ExploreWorld w, int plan, out int outN)
        {
            var chain = w.Lands.FindAll(l => l.warm); var v = new System.Collections.Generic.List<(ExploreWorld.Land, string, bool, bool)>(); outN = 0;
            bool iceOut = (plan == 3 || plan == 4) && w.IceA >= 0, iceBack = (plan == 2 || plan == 3) && w.IceA >= 0; int skip = w.IceA + 1, far = plan == 1 ? Mathf.Min(2, chain.Count) : chain.Count;
            if (plan >= 2 && w.IceA < 0) return v; // no ice crossing in this world
            for (int i = 0; i < far; i++) { if (iceOut && i == skip) continue; bool mineHere = plan != 1 || chain[i].seam == 1; v.Add((chain[i], "out " + (i + 1) + (chain[i].seam == 1 ? " coal" : chain[i].seam == 2 ? " ore" : "") + (plan == 1 && i == 1 ? " poor ore" : ""), mineHere, plan == 1 && i == 1)); }
            outN = v.Count;
            for (int i = far - 2; i >= 0; i--) { if (iceBack && i == skip) continue; v.Add((chain[i], "back " + (i + 1), false, false)); }
            return v;
        }
        // EXP-6: the best plan the stand-in finds: which stops to feed, kept if it gets home alive with ore (safe: and with its health
        // untouched: the meter never empty, never struck). The ore that gets home is the sack less the coal carried for the stops on
        // the way back, so: the fewest feeds on the way back first, and for each of those the fewest on the way out; it stops at the
        // first one that gets home. EXP-7: per plan.
        public static ExploreCold Best(ExploreWorld w, bool safe, out int mask, System.Collections.Generic.List<Stop> log, out int tried, int plan = 0)
        {
            int visits = Visits(w, plan, out int outN).Count; ExploreCold best = null; mask = 0; tried = 0; if (visits == 0) return null;
            int backN = visits - outN; int Bits(int x) { int n = 0; while (x != 0) { n += x & 1; x >>= 1; } return n; }
            // EXP-7: every feed plan is tried; the best is the most ore home, then the fewest coals (with the hunter about, the fewest
            // coals is no longer the most ore: an unfed far seam gets you chased off it)
            for (int nb = 0; nb <= backN; nb++)
                for (int no = 0; no <= outN; no++)
                    for (int b = 0; b < 1 << backN; b++) for (int o = 0; Bits(b) == nb && o < 1 << outN; o++)
                    {
                        if (Bits(o) != no) continue; int m = o | (b << outN);
                        var c = Run(w, true, null, 1500f, m, false, safe, plan); tried++;
                        if (c.Deaths > 0 || c.HomeOre <= 0 || (safe && c.Hp < ExploreCold.MaxHp - 0.5f)) continue;
                        if (best != null && c.HomeOre <= best.HomeOre) continue;
                        best = c; mask = m;
                    }
            if (best != null && log != null) best = Run(w, true, log, 1500f, mask, false, false, plan);
            return best;
        }
    }
}
