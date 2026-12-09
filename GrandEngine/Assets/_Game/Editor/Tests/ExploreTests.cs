using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using GrandEngine.Explore;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Tests
{
    // EXP-1: the seeded exploration world, its ridge pass, the levelling tool and the radar.
    public class ExploreTests
    {
        static ExploreWorld one;
        static ExploreWorld One => one ??= Make(1);
        [SetUp] public void Up() => Knobs.Reload();
        [TearDown] public void Down() => Knobs.Reload();

        [Test]
        public void SameSeed_SameWorld_OtherSeed_Differs()
        {
            ExploreWorld b = Make(1), c = Make(2); int diff = 0;
            for (int z = 0; z < b.N; z += 7) for (int x = 0; x < b.N; x += 7) { Assert.AreEqual(One.H[z, x], b.H[z, x]); if (b.H[z, x] != c.H[z, x]) diff++; }
            Assert.Greater(diff, 1000, "another seed makes other ground");
            Assert.AreEqual(One.Trees.Count, b.Trees.Count); Assert.AreEqual(One.Spots.Count, b.Spots.Count);
            for (int i = 0; i < b.Trees.Count; i++) Assert.AreEqual(One.Trees[i].p, b.Trees[i].p);
            for (int i = 0; i < b.Spots.Count; i++) Assert.AreEqual(One.Spots[i].p, b.Spots[i].p);
            Assert.AreNotEqual(b.Trees[0].p, c.Trees[0].p); Assert.AreNotEqual(b.Spots[0].p, c.Spots[0].p);
            Assert.AreEqual((int)K("tree_count"), b.Trees.Count, "all the giant trees found room");
            foreach (var t in b.Trees) { Assert.That(t.h, Is.InRange(K("tree_h_min"), K("tree_h_max"))); Assert.That(t.w, Is.InRange(K("trunk_min_m"), K("trunk_max_m"))); }
            Assert.AreEqual(2 + (int)K("metal_count") + (int)K("warm_count"), b.Spots.Count, "every thing to find found room");
            foreach (var s in b.Spots) foreach (var u in b.Spots)
                    if (!s.Equals(u)) Assert.GreaterOrEqual(Vector2.Distance(new Vector2(s.p.x, s.p.z), new Vector2(u.p.x, u.p.z)), K("find_gap_m"));
        }

        [Test]
        public void Lake_IsDeadFlat_AndLow()
        {
            var w = One; int n = 0;
            for (int z = 0; z < w.N; z++) for (int x = 0; x < w.N; x++)
                    if ((new Vector2(x, z) * w.Cell - w.Lake).magnitude < w.LakeR) { Assert.AreEqual(w.LakeY, w.H[z, x]); n++; }
            Assert.Greater(n * w.Cell * w.Cell, 0.9f * Mathf.PI * w.LakeR * w.LakeR, "the lake is wide");
        }

        [Test]
        public void Ridge_HasAWalkablePass_ButIsAWallWithoutOne()
        {
            var w = One; float x = w.Size * 0.5f;
            Vector2 s = new(x, Mathf.Max(2f, w.RidgeZ(x) - w.Half - 60f)), n = new(x, Mathf.Min(w.Size - 2f, w.RidgeZ(x) + w.Half + 60f));
            Assert.IsTrue(w.Walkable(s, n), "a pass crosses the ridge");
            var st = w.Spots.Find(p => p.kind == ExploreWorld.Start).p;
            foreach (var p in w.Spots) Assert.IsTrue(w.Walkable(new Vector2(st.x, st.z), new Vector2(p.p.x, p.p.z)), "every thing can be walked to from the start");
            Knobs.Set("explore_pass_max", 0f);
            var closed = Make(1);
            Assert.AreEqual(0, closed.PassX.Count);
            Assert.IsFalse(closed.Walkable(s, n), "without a pass the ridge is too steep to walk over");
        }

        [Test]
        public void Hills_ThirtyFiveMetresOfRelief_AndAPathFromTheStartToTheHillTopAndTheBowl()
        {
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var w = seed == 1 ? One : Make(seed); var st = w.Spots.Find(p => p.kind == ExploreWorld.Start).p; var s = new Vector2(st.x, st.z);
                float top = w.Sample(w.HillTop.x, w.HillTop.y), view = w.Sample(w.View.x, w.View.y), low = w.Sample(w.Valley.x, w.Valley.y), lo = float.MaxValue, hi = float.MinValue;
                for (int z = 0; z < w.N; z += 3) for (int x = 0; x < w.N; x += 3) { if (w.RidgeDist(x * w.Cell, z * w.Cell) < w.Half + 5f) continue; lo = Mathf.Min(lo, w.H[z, x]); hi = Mathf.Max(hi, w.H[z, x]); }
                Assert.GreaterOrEqual(hi - lo, 30f, $"seed {seed}: about 35 m of relief off the ridge");
                Assert.GreaterOrEqual(top - w.LakeY, 0.8f * K("hill_m"), $"seed {seed}: the hill top stands over the lake");
                Assert.GreaterOrEqual(view - w.LakeY, 0.5f * K("hill_m"), $"seed {seed}: the view point is well up the hill");
                Assert.LessOrEqual((w.View - w.Lake).magnitude - w.LakeR, 70f, $"seed {seed}: the ice edge is inside the fog from the view point");
                Assert.IsTrue(w.Walkable(s, w.HillTop), $"seed {seed}: a path from the start to the hill top");
                Assert.IsTrue(w.Walkable(s, w.View), $"seed {seed}: a path to the view point");
                Assert.IsTrue(w.Walkable(s, w.Valley), $"seed {seed}: a path into the bowl");
                Assert.LessOrEqual(low, w.Sample(w.Valley.x + 60f, w.Valley.y) - 0.6f * K("valley_m"), $"seed {seed}: the bowl is deep");
                float max = Mathf.Tan(30f * Mathf.Deg2Rad); int steep = 0, all = 0; // the hill itself is climbable: almost none of it is over 30 degrees
                for (int z = 0; z < w.N; z++) for (int x = 0; x < w.N; x++) { if ((new Vector2(x, z) * w.Cell - w.HillTop).magnitude > w.Bumps[0].r) continue; all++; if (w.Grade(x, z) > max) steep++; }
                Assert.Less(steep, all * 0.05f, $"seed {seed}: the hill's slopes stay under 30 degrees");
            }
        }

        [Test]
        public void Level_NeverMovesGroundMoreThanTheMax()
        {
            const int N = 40; float cell = 1f, max = K("level_max_m"); var h0 = new float[N, N];
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) h0[z, x] = x * 0.8f; // a 39 deg slope
            var h = (float[,])h0.Clone(); var c = new Vector2(20f, 20f);
            for (int i = 0; i < 10; i++) Level(h, h0, cell, c, K("level_r_m"), -100f, 1f, max);
            for (int i = 0; i < 10; i++) Level(h, h0, cell, c, K("level_r_m"), 100f, 0.5f, max);
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) Assert.LessOrEqual(Mathf.Abs(h[z, x] - h0[z, x]), max + 1e-4f);
            Assert.AreEqual(h0[20, 20] + max, h[20, 20], 1e-4f, "pulled as far as allowed");
            Assert.AreEqual(h0[20, 0], h[20, 0], "outside the circle the ground is untouched");
            h = (float[,])h0.Clone(); float target = Snap(h0[20, 20] + 0.2f, K("level_step_m"));
            Level(h, h0, cell, c, K("level_r_m"), target, 1f, max);
            Assert.AreEqual(16f, target); Assert.AreEqual(target, h[20, 24], 1e-4f, "within reach the pad comes out flat at the snapped height");
        }

        [Test]
        public void Radar_ListsWhatIsInRange_AndStillThingsAreNotMoving()
        {
            var things = new List<RadarThing>
            {
                new() { pos = new Vector3(10f, 0f, 0f), kind = Metal }, new() { pos = new Vector3(0f, 0f, 79f), kind = Warm },
                new() { pos = new Vector3(-81f, 0f, 0f), kind = Metal }, new() { pos = new Vector3(0f, 0f, -30f), kind = Metal },
            };
            var blips = new List<Blip>(); float range = K("radar_range_m");
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(3, blips.Count, "the three in range, not the one at 81 m");
            Assert.AreEqual(new[] { Metal, Warm, Metal }, blips.ConvertAll(b => b.kind).ToArray(), "nothing moves on the first sweep");
            things[3].pos += new Vector3(2f, 0f, 0f); things[2].pos += new Vector3(-5f, 0f, 0f); things[0].pos += new Vector3(0f, 3f, 0f); // up is not moving
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(new[] { Metal, Warm, Moving }, blips.ConvertAll(b => b.kind).ToArray());
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(new[] { Metal, Warm, Metal }, blips.ConvertAll(b => b.kind).ToArray(), "it stopped, so it is not moving any more");
        }

        // EXP-1b: the hop. The walker is glued to the height map, so on a 200 m run that starts straight down the seed's steepest
        // walkable slope its feet are never more than 2 cm from the ground, and it never ends a step on ground over the walk limit.
        [Test]
        public void Walker_200mDownhill_StaysOnTheGround_AndSteepGroundRefusesTheStep()
        {
            var w = One; float deg = K("walk_slope_deg"), max = Mathf.Tan(deg * Mathf.Deg2Rad), r = K("walker_r_m"), dt = 1f / 30f, run = 0f, off = 0f;
            var p = ExploreBenchTools.Steepest(w); var dir = ExploreBenchTools.Down(w, p).normalized;
            Assert.Greater(w.Slope(p.x, p.z), Mathf.Tan(15f * Mathf.Deg2Rad), "the start is a real slope");
            for (int i = 0; i < 6000 && run < 200f; i++)
            {
                var q = w.Walk(p, dir * K("run_v") * dt, deg, r); run += (q - p).magnitude; p = q;
                off = Mathf.Max(off, Mathf.Abs(p.y - w.Sample(p.x, p.z)));
                Assert.LessOrEqual(w.Slope(p.x, p.z), max + 1e-4f, "never standing on ground over the walk limit");
            }
            Assert.GreaterOrEqual(run, 200f, "the run covered 200 m"); Assert.LessOrEqual(off, 0.02f, "feet within 2 cm of the ground");
            // straight at the ridge's face (far from a pass): the walker stops at the foot instead of climbing or sliding up
            float x = 0f; for (float c = 60f; c < w.Size - 60f; c += 20f) { bool far = true; foreach (float px in w.PassX) far &= Mathf.Abs(c - px) > 120f; if (far) { x = c; break; } }
            p = new Vector3(x, 0f, w.RidgeZ(x) - w.Half - 30f); float crest = w.Sample(x, w.RidgeZ(x));
            for (int i = 0; i < 900; i++) p = w.Walk(p, Vector3.forward * K("run_v") * dt, deg, r);
            Assert.Less(p.y, crest - 0.5f * K("height_m"), "the steep face was not climbed");
            Assert.AreEqual(w.Sample(p.x, p.z), p.y, 0.02f);
        }

        // EXP-4: the hill pays off: the fog thins with the camera's height
        [Test]
        public void Fog_ThinsWithHeight()
        {
            Assert.AreEqual(1f, FogMult(-5f)); Assert.AreEqual(1f, FogMult(1.8f), "ground level sees as far as before");
            var w = One; float top = w.Sample(w.HillTop.x, w.HillTop.y) + 1.8f;
            Assert.AreEqual(K("fog_high_mult"), FogMult(top), 0.001f, "on the big hill the fog is at its thinnest");
            float last = 1f; for (float y = 0f; y < 40f; y += 0.5f) { float m = FogMult(y); Assert.GreaterOrEqual(m, last); last = m; }
            Assert.Greater(K("fog_high_mult"), 2f);
        }

        // EXP-4: far things worth walking to, placed by the world's dice
        [Test]
        public void FarThings_SameSeedSamePlaces_ARouteOfWarmLightsFromTheFire()
        {
            ExploreWorld a = One, b = Make(1), c = Make(2);
            Assert.AreEqual((int)K("land_count"), a.Lands.Count); Assert.GreaterOrEqual(a.Lands.Count, 4);
            for (int i = 0; i < a.Lands.Count; i++) { Assert.AreEqual(a.Lands[i].p, b.Lands[i].p); Assert.AreEqual(a.Lands[i].kind, b.Lands[i].kind); }
            Assert.AreNotEqual(a.Lands[0].p, c.Lands[0].p);
            var coalAt = new HashSet<int>();
            for (int seed = 1; seed <= 5; seed++) // EXP-5: every seed gets the whole route: no far thing hides, no leg is impossible
            {
                var w = seed == 1 ? a : Make(seed); var kinds = new HashSet<int>(); Assert.AreEqual((int)K("land_count"), w.Lands.Count, "seed " + seed);
                Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z); Vector2 fire = XZ(w.Fire), prev = fire; int cold = 0, longs = 0, shorts = 0, li = 0; float far = 0f;
                foreach (var l in w.Lands)
                {
                    kinds.Add(l.kind); var q = XZ(l.p); Assert.IsTrue(w.Open(q, 0f), "not in the lake, not on the ridge");
                    foreach (var m in w.Lands) if (!l.Equals(m)) Assert.GreaterOrEqual((q - XZ(m.p)).magnitude, Mathf.Min(l.warm && m.warm ? K("land_gap_m") : 1e9f, Mathf.Min(K("leg_short_m"), K("leg_m") * K("liar_leg")) * 0.8f));
                    if (!l.warm) { cold++; Assert.AreEqual(LMast, l.kind, "the light that lies is a mast"); Assert.AreEqual(0, l.seam); Assert.AreEqual(0f, ExploreCold.RefillAt(w, l.p), "and it is cold"); Assert.AreEqual(0f, ExploreCold.RefillAt(w, l.fireAt)); Assert.AreEqual(-1, ExploreCold.BrazierAt(w, l.fireAt), "its bowl never takes");
                        // EXP-6: never the brightest or the nearest light from the start: it is not findable from the fire at all, and it stands further out than the first light
                        Assert.Less(w.LightSeen(w.Fire + Vector3.up * 1.7f, l.light), K("glow_seen"), "seed " + seed + ": the lie does not show from the start"); Assert.Greater((q - fire).magnitude, (XZ(w.Lands[0].p) - fire).magnitude);
                        continue; }
                    float leg = (q - prev).magnitude; Assert.LessOrEqual(leg, K("leg_long_m") + 0.5f, "seed " + seed + ": no leg longer than the dial"); Assert.GreaterOrEqual(leg, K("leg_short_m") * 0.65f);
                    if (leg > K("leg_m") + 10f) { longs++; Assert.Greater(li, 0, "the long leg is never the first"); } if (leg < K("leg_m") * 0.8f) shorts++; li++; // EXP-6: the legs differ
                    Assert.IsTrue(w.Straight(prev, q), "a straight line you can walk"); Assert.Greater(ExploreCold.RefillAt(w, l.fireAt + new Vector3(3f, 0f, 3f)), 0f, "its brazier's pilot is a little heat"); { bool reach = false; float rr = K("brazier_reach_m") - 1f; for (int k8 = 0; k8 < 8; k8++) reach |= w.Free(l.fireAt.x + Mathf.Cos(k8 * 0.785f) * rr, l.fireAt.z + Mathf.Sin(k8 * 0.785f) * rr, 0.5f); Assert.IsTrue(reach, "seed " + seed + ": you can stand in reach of the bowl"); }
                    if (l.seam != 0) { Assert.LessOrEqual(ExploreCold.Flat(l.seamAt, l.fireAt), K("spot_warm_m"), "the seam is inside the warm circle"); Assert.IsTrue(w.Free(l.seamAt.x, l.seamAt.z, 1f)); }
                    if (w.RouteTier < 3) { Assert.Greater((q - fire).magnitude, far, "each link is further out"); far = (q - fire).magnitude; }
                    prev = q;
                }
                var chain = w.Lands.FindAll(l => l.warm);
                Assert.AreEqual(3, kinds.Count, "a mast, a ring and a wreck"); Assert.AreEqual(1, cold, "one light that lies per world");
                Assert.AreEqual(2, chain[chain.Count - 1].seam, "ore at the furthest"); Assert.AreEqual(1, chain.FindAll(l => l.seam == 1).Count, "one coal seam"); coalAt.Add(chain.FindIndex(l => l.seam == 1));
                if (w.RouteTier < 2) { Assert.AreEqual(1, longs, "seed " + seed + ": one long leg"); Assert.AreEqual(1, shorts, "seed " + seed + ": one short leg"); }
                // from the ground at the start, a true light is findable in a look round (fog, ground and trees all counted)
                Assert.GreaterOrEqual(w.LightSeen(w.Fire + Vector3.up * 1.7f, chain[0].light), K("glow_seen"), "seed " + seed + ": the first light shows from the start");
            }
            Assert.Greater(coalAt.Count, 1, "the coal is not always at the same stop");
        }

        // EXP-5: the cold. Away from heat the meter runs down, the fire and the warm lights fill it, empty it kills;
        // down: the pockets stay where you fell and you wake at the start fire
        [Test]
        public void Cold_Drains_Refills_Kills_AndYouWakeAtTheFireWithoutYourSack()
        {
            var w = One; var c = new ExploreCold(); var chain = w.Lands.FindAll(l => l.warm); float max = ExploreCold.Max, mult = K("cold_mult"), dt = 0.05f;
            var mid = Vector3.Lerp(w.Fire, chain[0].p, 0.5f); var pos = mid; Assert.AreEqual(0f, ExploreCold.RefillAt(w, mid), "half way down a leg there is no heat");
            for (float t = 0f; t < 10f - 1e-3f; t += dt) c.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max - 10f * mult, c.Warm, 0.2f, "ring1_warm_s runs down explore_cold_mult times as fast"); Assert.IsTrue(c.Losing); Assert.AreEqual(ExploreCold.MaxHp, c.Hp);
            c.Coal = 2; c.Ore = 1; float until = 0f; bool up = true;
            for (; until < 400f && c.Deaths == 0; until += dt) up = c.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max / mult + Knobs.Get("ring1_cold_dead_s", 20f), until + 10f, 0.5f, "empty meter, then ring1_cold_dead_s of health");
            Assert.IsFalse(up); Assert.IsTrue(c.HasDrop); Assert.AreEqual(0, c.Load, "the pockets stay where you fell"); Assert.AreEqual(mid, c.DropAt);
            for (float t = 0f; t < Knobs.Get("ring1_wake_s", 5f) + 0.1f; t += dt) c.Tick(w, ref pos, dt, false);
            Assert.Less(ExploreCold.Flat(pos, w.Fire), K("fire_warm_m"), "you wake at the start fire"); Assert.AreEqual(max, c.Warm, 0.5f); Assert.AreEqual(ExploreCold.MaxHp, c.Hp, 0.5f); Assert.IsTrue(c.HasDrop);
            int given = (int)K("start_coal"); Assert.AreEqual(given, c.Coal, "the fire sets you out again with its coal");
            pos = mid; c.Tick(w, ref pos, dt, false); Assert.IsFalse(c.HasDrop, "walk back to it: it is yours again"); Assert.AreEqual(2 + given, c.Coal); Assert.AreEqual(1, c.Ore);
            // heat: the fire fills an empty meter in ring1_warm_refill_s, a far warm light in explore_spot_refill_s
            var f = new ExploreCold { Warm = 0f }; pos = w.Fire + new Vector3(1f, 0f, 0f); for (float t = 0f; t < Knobs.Get("ring1_warm_refill_s", 10f) + 0.2f; t += dt) f.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max, f.Warm, 0.5f);
            var s = new ExploreCold { Warm = 0f }; pos = chain[0].fireAt + new Vector3(3f, 0f, 3f); for (float t = 0f; t < K("spot_refill_s") * 0.25f - 1e-3f; t += dt) s.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max * 0.25f, s.Warm, 1.5f, "slowly"); Assert.Greater(K("spot_refill_s"), Knobs.Get("ring1_warm_refill_s", 10f) * 2f);
            Assert.AreEqual(ExploreCold.MaxHp, s.Hp, 1.5f, "one empty tick at most");
            Knobs.Set("explore_cold_on", 0f); var off = new ExploreCold(); pos = mid; for (float t = 0f; t < 200f; t += 0.5f) off.Tick(w, ref pos, 0.5f, false);
            Assert.AreEqual(max, off.Warm, "knob off: no cold at all"); Assert.AreEqual(0, off.Deaths);
        }

        // EXP-5: a reason to go. Hold right mouse at a seam: one lump per ring1_mine_s, into the ring1_sack_cap sack
        [Test]
        public void Seams_AreMinedByHolding_UpToTheSack()
        {
            var w = One; var chain = w.Lands.FindAll(l => l.warm); var ore = chain[chain.Count - 1]; var coal = chain.Find(l => l.seam == 1); float dt = 0.05f, one = Knobs.Get("ring1_mine_s", 3f);
            var c = new ExploreCold { Coal = 0 }; var pos = coal.seamAt + new Vector3(1f, 0f, 0f);
            for (float t = 0f; t < one * 2f + 0.2f; t += dt) c.Tick(w, ref pos, dt, true);
            Assert.AreEqual(2, c.Coal); Assert.AreEqual(0, c.Ore);
            for (float t = 0f; t < one + 0.2f; t += dt) c.Tick(w, ref pos, dt, false);
            Assert.AreEqual(2, c.Coal, "not holding: nothing");
            pos = ore.seamAt + new Vector3(0f, 0f, 1f); c.Warm = ExploreCold.Max;
            for (float t = 0f; t < one * (ExploreCold.Cap + 3); t += dt) { c.Tick(w, ref pos, dt, true); c.Warm = ExploreCold.Max; }
            Assert.AreEqual(ExploreCold.Cap, c.Load, "the sack is full"); Assert.AreEqual(ExploreCold.Cap - 2, c.Ore);
            pos = ore.seamAt + new Vector3(K("seam_reach_m") + 2f, 0f, 0f); Assert.AreEqual(0, ExploreCold.SeamAt(w, pos), "out of reach");
        }

        // EXP-6: coal is the route's currency. An unfed brazier's pilot warms slowly and only part of the way; hold E with coal: one
        // coal, it burns explore_brazier_burn_s, warms fast and to the full, in a wider pool; then it is a pilot again
        [Test]
        public void Brazier_FedWithACoal_WarmsFastAndWide_ThenDropsBackToItsPilot()
        {
            var w = One; var chain = w.Lands.FindAll(l => l.warm); var l = chain[0]; int li = w.Lands.FindIndex(x => x.p == l.p); float max = ExploreCold.Max, dt = 0.05f, cap = K("pilot_cap");
            Assert.AreEqual((int)K("start_coal"), new ExploreCold().Coal, "the start fire gives you coal to set out with"); Assert.Greater(K("start_coal"), 0f);
            var c = new ExploreCold { Warm = 0f, Hp = 1e6f }; var pos = l.fireAt + new Vector3(1f, 0f, 0f); int had = c.Coal;
            for (float t = 0f; t < K("spot_refill_s") * 2f; t += dt) c.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max * cap, c.Warm, 0.5f, "unfed: the pilot only takes you part of the way"); Assert.IsFalse(c.Burning(li)); Assert.Less(cap, 0.9f);
            var wide = l.fireAt + new Vector3(K("spot_warm_m") + 3f, 0f, 0f); Assert.Less(K("spot_warm_m") + 3f, K("brazier_fed_m")); Assert.AreEqual(0f, c.Heat(w, wide, out _), "outside the pilot's small pool: no heat");
            for (float t = 0f; t < K("feed_s") + 0.11f; t += dt) c.Tick(w, ref pos, dt, false, true);
            Assert.AreEqual(had - 1, c.Coal, "hold E: one coal"); Assert.IsTrue(c.Burning(li)); Assert.AreEqual(1, c.Feeds);
            for (float t = 0f; t < 2f; t += dt) c.Tick(w, ref pos, dt, false, true); Assert.AreEqual(had - 1, c.Coal, "a burning bowl takes no more");
            Assert.Greater(c.Heat(w, wide, out float full), 0f, "fed: the pool is wider"); Assert.AreEqual(1f, full);
            c.Warm = 0f; for (float t = 0f; t < K("brazier_refill_s") + 0.2f; t += dt) c.Tick(w, ref pos, dt, false);
            Assert.AreEqual(max, c.Warm, 0.5f, "and it fills you fast, to the full"); Assert.Less(K("brazier_refill_s"), K("spot_refill_s") * 0.5f);
            for (float t = 0f; t < K("brazier_burn_s"); t += dt) c.Tick(w, ref pos, dt, false);
            Assert.IsFalse(c.Burning(li), "it burns explore_brazier_burn_s, then it is a pilot again"); Assert.AreEqual(0f, c.Heat(w, wide, out _));
            var none = new ExploreCold { Coal = 0 }; for (float t = 0f; t < 3f; t += dt) none.Tick(w, ref pos, dt, false, true); Assert.IsFalse(none.Burning(li), "no coal: nothing to feed");
            var lie = w.Lands.Find(x => !x.warm); var lp = lie.fireAt; var fool = new ExploreCold(); for (float t = 0f; t < 3f; t += dt) fool.Tick(w, ref lp, dt, false, true);
            Assert.AreEqual((int)K("start_coal"), fool.Coal, "the light that lies takes no coal and gives no heat"); Assert.AreEqual(0, fool.Feeds); Assert.IsTrue(fool.Losing);
            Knobs.Set("explore_brazier_on", 0f); Assert.AreEqual(0, new ExploreCold().Coal); Assert.Greater(new ExploreCold().Heat(w, l.p + new Vector3(3f, 0f, 3f), out float old), 0f, "knob off: the EXP-5 free heaters"); Assert.AreEqual(1f, old);
        }

        // EXP-6: the whole trip on seed 1 by the stand-in. Feeding every stop it comes home alive with the sack less the coal it
        // carried for the way back; never feeding, or feeding only the coal it set out with, or walking straight, it dies.
        // And on every seed the plain plan (feed every stop) gets ore home with its health untouched.
        [Test]
        public void Trip_FeedingEveryStopBringsOreHome_NoCoalOrNoStopsKills()
        {
            var log = new List<ExploreTrip.Stop>(); var c = ExploreTrip.Run(One, true, log);
            Assert.AreEqual(0, c.Deaths, ExploreTrip.Why); Assert.That(c.HomeOre, Is.InRange(5, 8), "ore home: the sack less the coal for the way back");
            Assert.AreEqual(ExploreCold.MaxHp, c.Hp, 0.5f, "health untouched"); Assert.That(c.MinShare, Is.InRange(0.02f, 0.3f), "a thin margin at the worst point");
            Assert.GreaterOrEqual(c.Feeds, 5, "coal spent on the road"); Assert.That(c.Clock, Is.InRange(240f, 600f), "a trip of some minutes");
            Assert.GreaterOrEqual(ExploreTrip.Run(One, true, null, 1500f, 0).Deaths, 1, "never feeding: the pilots do not carry you");
            var first = ExploreTrip.Run(One, true, null, 1500f, -1, true); Assert.GreaterOrEqual(first.Deaths, 1, "a first trip (the coal you set out with, then only ore) fails"); Assert.AreEqual(0, first.HomeOre);
            Assert.GreaterOrEqual(ExploreTrip.Run(One, false, null).Deaths, 1, "no stops: the cold kills");
            for (int seed = 2; seed <= 5; seed++)
            {
                var o = ExploreTrip.Run(Make(seed), true, null);
                Assert.AreEqual(0, o.Deaths, "seed " + seed + ": " + ExploreTrip.Why); Assert.That(o.HomeOre, Is.InRange(5, 8), "seed " + seed); Assert.AreEqual(ExploreCold.MaxHp, o.Hp, 0.5f, "seed " + seed);
            }
        }

        // EXP-4: the far fog opens now and then, and is shut most of the time
        [Test]
        public void FarFog_ThinsNowAndThen()
        {
            float every = K("colossus_every_s"), show = K("colossus_show_s"); int open = 0, n = 0;
            Assert.AreEqual(1f, Thin(show * 0.5f), 0.001f); Assert.AreEqual(0f, Thin(show + 0.1f)); Assert.AreEqual(1f, Thin(every + show * 0.5f), 0.001f);
            for (float t = 0f; t < every; t += 0.25f) { n++; if (Thin(t) > 0.05f) open++; }
            Assert.Less(open, n / 2, "shut more than it is open");
        }

        // EXP-4: the colossus is huge, far, and never comes close, however hard you run at it
        [Test]
        public void Colossus_IsHuge_AndNeverComesClose()
        {
            var root = new GameObject("t"); var mat = new Material(Shader.Find("GrandEngine/ExploreTall") ?? Shader.Find("Hidden/InternalErrorShader"));
            try
            {
                var w = One; var p = new Vector3(w.HillTop.x, 0f, w.HillTop.y);
                var c = ExploreColossus.Make(root.transform, w, mat, p + Vector3.forward * K("colossus_far_m"), 90f);
                Assert.GreaterOrEqual(c.H, 60f); Assert.GreaterOrEqual(K("colossus_far_m"), 300f); Assert.GreaterOrEqual(K("colossus_min_m"), 300f);
                float min = float.MaxValue, moved = 0f; var start = c.Pos;
                for (int i = 0; i < 2400; i++)
                {
                    var d = c.Pos - p; d.y = 0f; p += d.normalized * 7f * 0.05f; // a walker running straight at it for two minutes
                    c.Tick(0.05f, p); d = c.Pos - p; d.y = 0f; min = Mathf.Min(min, d.magnitude);
                }
                moved = (c.Pos - start).magnitude;
                Assert.GreaterOrEqual(min, K("colossus_min_m"), "it keeps its distance");
                Assert.Greater(moved, 50f, "and it walks");
            }
            finally { Object.DestroyImmediate(root); Object.DestroyImmediate(mat); }
        }
    }
}
