using System.Collections;
using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LAND-12K-1, the forest mockup (Lead 12-30): -l12kEyes beside -l12kOn -l12kForest. After the start: the wood he can use near his wake place is counted, a walk with his own body from the hull into the forest,
    // then six stills from the game's own camera (wake, 30 m, 60 m, forest edge, in the lane, by the river), once in the white day with its fog and once on a clear day. Every place is found by a rule, on any seed
    public static partial class Land12kStart
    {
        static readonly bool eyes = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kEyes") >= 0; static IEnumerator eyesRun; static GE.Survival.FireScene.NightScene eyesNight;
        static void EyesStep(TerrainOne t)
        {
            if (eyesRun == null) eyesRun = Eyes(t);
            if (!cold) cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); if (cold) cold.Warmth = cold.Health = 100f;
            if (!eyesRun.MoveNext()) { step = 5; dieWanted = false; liftAt = -1000f; }
        }
        // a way over the land that a walker can take: 2 m steps, none steeper than 40 degrees, dry. A straight line may end at a cliff (seed 1 after crash-wood-near: 2.9 m, then 12.7 m)
        // a drop he would see and keep away from: within reach m that way the land falls faster than 45 degrees
        static bool DropAhead(TerrainOne t, Vector2 me, Vector2 d, float reach)
        {
            float y = t.Gen.Height(me.x, me.y); for (float m = 0.5f; m <= reach; m += 0.5f) { var q = me + d * m; float b = t.Gen.Height(q.x, q.y); if (y - b > 0.5f) return true; y = b; } return false;
        }
        static List<Vector2> WayOver(TerrainOne t, Vector2 from, Vector2 to, List<Vector2> hit = null)
        {
            const float C = 2f; float far = (to - from).magnitude; int half = Mathf.CeilToInt((far * 0.5f + 120f) / C), W = half * 2 + 1; var mid = (from + to) * 0.5f; Vector2 At(int n) => mid + new Vector2(n % W - half, n / W - half) * C; int Of(Vector2 q) => Mathf.Clamp(Mathf.RoundToInt((q.y - mid.y) / C) + half, 0, W - 1) * W + Mathf.Clamp(Mathf.RoundToInt((q.x - mid.x) / C) + half, 0, W - 1);
            var h = new Dictionary<int, float>(); float H(int n) { if (!h.TryGetValue(n, out float y)) { var q = At(n); h[n] = y = WetAt(t, q) ? float.NaN : t.Gen.Height(q.x, q.y); } return y; }
            var cost = new Dictionary<int, float>(); var back = new Dictionary<int, int>(); var open = new SortedSet<(float f, int n)>(); int a = Of(from), z = Of(to); cost[a] = 0f; open.Add((far, a));
            while (open.Count > 0)
            {
                var top = open.Min; open.Remove(top); int n = top.n; if (n == z) { var way = new List<Vector2> { to }; while (back.TryGetValue(n, out int b)) { n = b; way.Add(At(n)); } way.Reverse(); return way; }
                int x = n % W, y = n / W; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0 || x + dx < 0 || y + dy < 0 || x + dx >= W || y + dy >= W) continue; int m = (y + dy) * W + x + dx; float run = C * Mathf.Sqrt(dx * dx + dy * dy), rise = Mathf.Abs(H(m) - H(n)); if (!(rise <= run * 0.84f)) continue;
                    float g = cost[n] + run + rise * 1.5f; for (int k = 0; k < 4; k++) { int ex = x + dx + (k == 0 ? 1 : k == 1 ? -1 : 0), ey = y + dy + (k == 2 ? 1 : k == 3 ? -1 : 0); if (ex < 0 || ey < 0 || ex >= W || ey >= W) continue; if (H(m) - H(ey * W + ex) > C) g += 15f; } /* beside an edge: only if there is no other way */ if (hit != null) { var q = At(m); foreach (var b in hit) if ((q - b).sqrMagnitude < 4f) g += 40f; } /* what stopped him before: the land knows no hull */ if (cost.TryGetValue(m, out float was) && was <= g) continue; if (cost.ContainsKey(m)) open.Remove((was + (At(m) - to).magnitude, m)); cost[m] = g; back[m] = n; open.Add((g + (At(m) - to).magnitude, m));
                }
            }
            return null;
        }
        static bool WetAt(TerrainOne t, Vector2 q) => t.Gen.WaterLevel(q.x, q.y) > t.Gen.Height(q.x, q.y);
        // the gentlest dry spot within 35 degrees either side of the way
        static Vector2 SpotAt(TerrainOne t, Vector2 from, Vector2 dir, float m)
        {
            float best = 1e9f; var at = from + dir * m; for (int a = -7; a <= 7; a++) { var v = Quaternion.Euler(0f, a * 5f, 0f) * new Vector3(dir.x, 0f, dir.y); var q = from + new Vector2(v.x, v.z) * m; float c = t.Gen.SlopeDeg(q.x, q.y) + Mathf.Abs(a) + (WetAt(t, q) ? 1000f : 0f); if (c < best) { best = c; at = q; } }
            return OffTrunk(t, at);
        }
        static Vector2 OffTrunk(TerrainOne t, Vector2 q) { foreach (var tr in t.Gen.Valley.Forest.Near(q.x, q.y, 3f)) { var d = q - tr.Pos; if (d.magnitude < 1.2f) q = tr.Pos + (d.sqrMagnitude > 0.001f ? d.normalized : Vector2.right) * 1.5f; } return q; }
        static void WoodNear(TerrainOne t, Vector2 wake)
        {
            var rig = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); var ax = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>(); var f = t.Gen.Valley.Forest;
            foreach (float r in new[] { 30f, 60f, 90f })
            {
                int free = 0, fire = 0; float freeKg = 0f, fireKg = 0f; var kinds = new SortedDictionary<string, int>(); if (rig && rig.W != null) foreach (var p in rig.W.Pieces)
                {
                    if (p.Stone || (new Vector2(p.A.x + p.B.x, p.A.z + p.B.z) * 0.5f - wake).magnitude > r) continue; bool hot = false; foreach (var s in p.S) if (s.S == GE.Survival.Fire.SegState.Burning) hot = true;
                    if (hot) { fire++; fireKg += p.Kg; } else { free++; freeKg += p.Kg; kinds.TryGetValue(p.Kind, out int n); kinds[p.Kind] = n + 1; }
                }
                int items = 0; float itemKg = 0f; var ids = new SortedDictionary<string, int>(); foreach (var i in Object.FindObjectsByType<GE.Survival.Items.ItemThing>()) { if ((new Vector2(i.transform.position.x, i.transform.position.z) - wake).magnitude > r) continue; ids.TryGetValue(i.Id, out int n); ids[i.Id] = n + 1; if (i.Id.Contains("stick") || i.Id.Contains("wood") || i.Id.Contains("log") || i.Id.Contains("branch") || i.Id.Contains("kindling")) { items++; itemKg += i.MassKg; } }
                int trees = 0; if (ax) foreach (var s in ax.Trees) if (s != null && s.Go && (new Vector2(s.At.x, s.At.z) - wake).magnitude <= r) trees++; int live = 0, burnt = 0; foreach (var tr in f.Near(wake.x, wake.y, r)) if (tr.Burnt) burnt++; else live++;
                string k = ""; foreach (var q in kinds) k += $" {q.Key} {q.Value}"; string d = ""; foreach (var q in ids) d += $" {q.Key} {q.Value}";
                Say($"WOOD within {r:0} m of where he wakes: not burning {free} pieces {freeKg:0} kg ({k.Trim()}); burning {fire} pieces {fireKg:0} kg; trees he can fell {trees}; the forest's own there: {live} live, {burnt} burnt without wood; wooden finds on the snow {items}, {itemKg:0} kg; all finds:{d}");
            }
        }
        static IEnumerator Eyes(TerrainOne t)
        {
            IEnumerator Wait(float s) { float a = Time.time; while (Time.time - a < s) yield return null; }
            var pl = t.Player; var f = t.Gen.Valley.Forest; var o = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); var sn = o.Snow; var wakeAt = pl.transform.position; float wakeYaw = t.Camera.Yaw; var wake = new Vector2(wakeAt.x, wakeAt.z); var dir = (f.Centre - wake).normalized;
            fw = GE.Survival.Camp.ForestWood.I; WoodNear(t, wake); ClockTo(false); eyesNight = Object.FindAnyObjectByType<GE.Survival.FireScene.NightScene>(); if (eyesNight) eyesNight.enabled = false; Say("  FORCED through all of this: warmth and health full, the night scene off, the weather held");
            // the walk: his own body pushed at 2.5 m/s, no key: hulls, trunks and banks stop him. By a way over the land (WayOver) to the live forest and 60 m into it
            sn.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); var from = wake; for (var it = WayOut(t, wakeAt, wakeYaw); it.MoveNext();) yield return null; if (isOut) { var p0 = pl.transform.position; from = new Vector2(p0.x, p0.z); }
            {
                float edge = 0f; for (float m = 10f; m < 400f; m += 1f) { var q = wake + dir * m; if (f.Alive(q.x, q.y) > 0.5f) { edge = m; break; } } Check(edge > 0f, $"the live forest begins {edge:0} m from where he wakes, toward its middle");
                var goal = wake + dir * (edge + 60f); var last = from; float t0w = Time.time, stuckT = Time.time, turn = 0f, turnT = 0f, gone = 0f, fell = 0f, y0 = pl.transform.position.y; int stuck = 0, leg = 0, edges = 0; var hit = new List<Vector2>(); var way = WayOver(t, from, goal); { float l = 0f; if (way != null) for (int i = 1; i < way.Count; i++) l += (way[i] - way[i - 1]).magnitude; Check(way != null, $"there is a dry way no steeper than 40 degrees from his wake place into the live forest: {l:0} m, {(goal - wake).magnitude:0} m straight"); if (way == null) way = new List<Vector2> { goal }; } bool there = false, reachedEdge = false; Vector2 mark = from;
                Vector2 Next(Vector2 me) { int near = leg; for (int i = leg; i < Mathf.Min(way.Count, leg + 12); i++) if ((way[i] - me).sqrMagnitude < (way[near] - me).sqrMagnitude) near = i; leg = near; return (way[Mathf.Min(way.Count - 1, leg + 2)] - me).normalized; }
                while (Time.time - t0w < 300f)
                {
                    if (!pl) { Check(false, $"he died on the walk after {gone:0} m, at {last.x:0}, {last.y:0}: the scene started again"); yield break; }
                    var p = pl.transform.position; var me = new Vector2(p.x, p.z); gone += (me - last).magnitude; last = me; if ((goal - me).magnitude < 3f) { there = true; break; } if (!reachedEdge && f.Alive(me.x, me.y) > 0.5f) { reachedEdge = true; Say($"  he is among live trees after {Time.time - t0w:0} s, {(me - wake).magnitude:0} m from his wake place"); }
                    var d = Next(me); var d0 = d; if (Time.time < turnT) { var v = Quaternion.Euler(0f, turn, 0f) * new Vector3(d.x, 0f, d.y); d = new Vector2(v.x, v.z); }
                    if (Time.time - stuckT > 1.5f) { if ((me - mark).magnitude < 1.2f) { stuck++; hit.Add(me + d0 * 1.2f); var w2 = WayOver(t, me, goal, hit); if (w2 != null) { way = w2; leg = 0; } turn = (stuck % 2 == 0 ? 1f : -1f) * (60f + 25f * (stuck % 4)); turnT = Time.time + 1.2f; } mark = me; stuckT = Time.time; }
                    if (WetAt(t, me + d * 3f)) { turn = turn == 0f ? 75f : turn; turnT = Time.time + 2f; }
                    if (DropAhead(t, me, d, 2f)) { edges++; d = d0; if (DropAhead(t, me, d, 2f)) { d = (way[Mathf.Min(way.Count - 1, leg + 1)] - me).normalized; if (DropAhead(t, me, d, 1.5f)) { bool ok = false; for (int k = 1; k <= 8 && !ok; k++) { float a = (k % 2 == 0 ? 1f : -1f) * 22.5f * ((k + 1) / 2); var v = Quaternion.Euler(0f, a, 0f) * new Vector3(d0.x, 0f, d0.y); var e2 = new Vector2(v.x, v.z); if (!DropAhead(t, me, e2, 2f)) { d = e2; ok = true; } } if (!ok) d = -d0; } } }
                    /* down as much as along: a level push down a slope left him off the ground all the way, and the fall rule read the whole slope as one drop (seed 7: 23 m, dead) */ pl.Controller.Move(new Vector3(d.x, -1f, d.y) * (2.5f * Mathf.Min(0.1f, Time.deltaTime))); float yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; t.Camera.ResetView(yaw); float y = pl.transform.position.y; fell = Mathf.Max(fell, y0 - y); y0 = y; yield return null;
                }
                var e = pl.transform.position; Check(there && reachedEdge, $"the walk from his wake place to 60 m inside the live forest (his own body pushed, no key): {gone:0} m in {Time.time - t0w:0} s, stopped by things {stuck} times, turned from an edge in {edges} frames, the most he dropped in one frame {fell:0.00} m; ended {(goal - new Vector2(e.x, e.z)).magnitude:0} m from the goal");
                Check(Mathf.Abs(e.y - t.Ground.SurfaceHeight(e.x, e.z)) < 2f, "he still stands on the ground"); Ends(t, "where the walk ends"); BigRocks(t);
            }
            // the six places
            var spots = new List<(string name, Vector2 at, float yaw)>(); float Yaw(Vector2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg; spots.Add(("1_wake", wake, wakeYaw));
            foreach (float m in new[] { 30f, 60f }) { var q = SpotAt(t, wake, dir, m); spots.Add(($"{(m < 40f ? 2 : 3)}_{m:0}m", q, Yaw(q - wake))); }
            { var q = wake; for (float m = 20f; m < 400f; m += 1f) { q = wake + dir * m; if (f.Alive(q.x, q.y) > 0.5f) { q = SpotAt(t, wake, dir, m - 10f); break; } } spots.Add(("4_forest_edge", q, Yaw(dir))); }
            var kf = f.KeepFree; if (kf != null)
            {   // the lane: the bare ground the crash keeps free that runs the longest one way, off the hull itself
                float best = 0f; var at = wake; float yaw = 0f; for (float z = -170f; z <= 170f; z += 5f) for (float x = -170f; x <= 170f; x += 5f) { var q = wake + new Vector2(x, z); float off = (q - wake).magnitude; if (off < 25f || !kf(q.x, q.y) || WetAt(t, q)) continue; for (int a = 0; a < 24; a++) { var v = Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward; float run = 0f; while (run < 90f && kf(q.x + v.x * run, q.y + v.z * run)) run += 3f; if (run > best) { best = run; at = q; yaw = a * 15f; } } }
                Check(best > 20f, $"the crash's lane: free ground {best:0} m long, seen from {(at - wake).magnitude:0} m from where he wakes"); if (best > 20f) spots.Add(("5_in_the_lane", at, yaw));
            }
            else Check(false, "the crash gave the forest its lane");
            {   // the river: the nearest running water inside the forest, seen from the dry bank
                float best = 1e9f; var wet = wake; bool river = true; for (int turn2 = 0; turn2 < 2 && best > 1e8f; turn2++) for (float z = -RiverLookM; z <= RiverLookM; z += 4f) for (float x = -RiverLookM; x <= RiverLookM; x += 4f) { var q = wake + new Vector2(x, z); float m = (q - wake).magnitude; if (m >= best || f.Share(q.x, q.y) < 0.5f || !((river = turn2 == 0) ? t.Gen.Valley.RunningAt(q.x, q.y) : WetAt(t, q))) continue; best = m; wet = q; }
                if (best > 1e8f) Say($"  NO water inside the forest within {RiverLookM:0} m: no still by the river on this seed");
                else { float bc = 1e9f; var at = wet; for (int a = 0; a < 36; a++) for (float m = 5f; m <= 14f; m += 1f) { var v = Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward; var q = wet + new Vector2(v.x, v.z) * m; if (WetAt(t, q)) continue; float c = t.Gen.SlopeDeg(q.x, q.y) + m; if (c < bc) { bc = c; at = q; } } at = OffTrunk(t, at); Say($"  the river: {(river ? "nearest running water in the forest" : "NONE in the forest on this seed; the nearest standing water")} {best:0} m from where he wakes"); spots.Add((river ? "6_by_the_river" : "6_by_the_pond", at, Yaw(wet - at) + 35f)); }
            }
            {   // RIGHT-START-1: toward the mountain's peak (the land's highest ground), from open ground 30 m on his way to it: is it seen from the start?
                float top = -1e9f; var peak = wake; for (float z = -6000f; z <= 6000f; z += 40f) for (float x = -6000f; x <= 6000f; x += 40f) { float h = t.Gen.Height(x, z); if (h > top) { top = h; peak = new Vector2(x, z); } }
                var to = (peak - wake).normalized; var q = OffTrunk(t, SpotAt(t, wake, to, 30f)); spots.Add(("7_mountain", q, Yaw(peak - q))); Say($"  the mountain: peak {peak.x:0}, {peak.y:0}, {(peak - wake).magnitude:0} m from where he wakes, {top - wakeAt.y:0} m over him");
            }
            int fog0 = t.FogStepNow; foreach (bool clear in new[] { false, true })
            {
                var kind = clear ? GE.Survival.Snow.WeatherKind.Clear : GE.Survival.Snow.WeatherKind.Snowfall; if (clear) t.SetFogStep(4); sn.SetWeatherNow(kind); Say($"  FORCED for these stills: midday, the weather {kind}{(clear ? ", the game's fog step 'the weather's own'" : ", the day's own snowfall and its fog")}");
                foreach (var s in spots)
                {
                    pl.Teleport(s.name == "1_wake" ? wakeAt : new Vector3(s.at.x, t.Gen.Height(s.at.x, s.at.y) + 1f, s.at.y), s.yaw); t.Camera.ResetView(s.yaw); ClockQuiet(); for (var it = Wait(clear ? 7f : 12f); it.MoveNext();) { if (sn.Weather.Kind != kind) sn.SetWeatherNow(kind); yield return null; }
                    var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; Still(cam, $"seed{t.Seed}_{(clear ? "clear" : "fog")}_{s.name}"); var p = pl.transform.position; Say($"  still {(clear ? "clear" : "fog")} {s.name}: he stands at {p.x:0}, {p.z:0}, {(new Vector2(p.x, p.z) - wake).magnitude:0} m from where he wakes; fog {RenderSettings.fogStartDistance:0} to {RenderSettings.fogEndDistance:0} m; trees within 30 m {f.Near(p.x, p.z, 30f).Count}, fallen ones {f.Near(p.x, p.z, 30f).FindAll(q => q.Kind == ForestTreeKind.Fallen).Count}, of them {fw.LyingNear} his own wood; sticks and twigs under the forest's trees {fw.Litter?.Lying}, swept {fw.Litter?.Swept}"); if (!clear && s.name[0] > '1') Ends(t, $"at {s.name}");
                }
            }
            t.SetFogStep(fog0); for (var it = Summit(t, wakeAt); it.MoveNext();) yield return null; if (eyesNight) eyesNight.enabled = true;
        }
        const float RiverLookM = 420f;
        static void ClockQuiet() { var o = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (o && o.Clock != null) o.Clock.Set(0.4f * GE.Survival.One.DayClock.DayS(o.Clock.S)); }
    }
}
