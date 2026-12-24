using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Beat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // BEAT-PLACE-1: the placeholder things over the crash world (the Level Designer's places, Art's 20 markers).
    // At the start line, by real keys:
    //   1. the set is on by default; only the things near him stand (piece by piece, as the trees);
    //   2. the frame cost: none, the near ones, all of them;
    //   3. a walk of 600 m: how many seconds at least one thing was within 100 m in front of him;
    //   4. seeds 1 to 3: every place has its thing standing on the ground, none in water, none in the hull;
    //   5. the switch takes the whole set away.
    // Set by the gate, not by the player: the clock (day for the walk, night for the lights), his warmth and health, the seed.
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.BeatPlaceGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void BeatPlaceGate() => GateGo(BeatPlaceRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });

        static IEnumerator BeatPlaceRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.T == null || wp.T.Gen == null) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || wp.T == null) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var pl = rig.Player.transform; var cam = rig.Cam; var o = O; var T = wp.T; var view = Camera.main;
            Time.captureFramerate = 30;
            yield return Seconds(6f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            void Keep() { var c = C; if (c) { c.Warmth = 100f; c.Health = 100f; } }
            float dayT = GE.Survival.One.DayClock.DayS(o.Clock.S) * 0.4f, nightT = GE.Survival.One.DayClock.DayS(o.Clock.S) + GE.Survival.One.DayClock.NightS(o.Clock.S) * 0.5f;
            o.Clock.Paused = true; o.Clock.Set(dayT);

            // ===== 1. on by default at the start line; only the near ones stand =====
            var b = BeatRig.I; float tb = Time.time; while ((b == null || !b.Laid) && Time.time - tb < 20f) { b = BeatRig.I; yield return null; }
            Check(b != null && b.Laid, $"1: the start line switches the set on with nothing else asked (BeatRig.PlayOn {BeatRig.PlayOn}); {(b != null ? b.Note : "no BeatRig")}");
            if (b == null) { SleeperStart.Set(false); Done(); yield break; }
            yield return Seconds(3f);
            int noModel = b.Kinds.Values.Count(k => !k.Model);
            Check(b.Kinds.Count == 20 && noModel == 0, $"1: Art's 20 kinds are read ({b.Kinds.Count}), each with its file ({20 - noModel} of 20{(noModel > 0 ? "; the rest stand as plain boxes: " + string.Join(" ", b.Kinds.Values.Where(k => !k.Model).Select(k => k.Id)) : "")})");
            float Far(BeatRig.Thing x) => Flat(x.At - pl.position).magnitude; float farM = (b.reachM + 2f * b.cellM) * 1.42f; /* the pieces are kept in a square round him: its corner */
            int near = b.Things.Count(x => Far(x) <= b.reachM - b.cellM), nearUp = b.Things.Count(x => Far(x) <= b.reachM - b.cellM && x.Go), farUp = b.Things.Count(x => Far(x) > farM && x.Go);
            Check(b.Things.Count > 0 && nearUp == near && farUp == 0 && b.Standing < b.Things.Count, $"1: seed {T.Seed}: {b.Things.Count} places; {b.Standing} things stand now; of the {near} within {b.reachM - b.cellM:0} m of him {nearUp} stand; of those more than {farM:0} m away {farUp} stand");

            // ===== 2. the frame cost: none, the near ones, all =====
            IEnumerator Cost(string what, System.Action<float, float> into)
            {
                yield return Seconds(1.5f); var ms = new List<float>(); float last = Time.realtimeSinceStartup;
                for (int i = 0; i < 300; i++) { yield return null; float now = Time.realtimeSinceStartup; ms.Add((now - last) * 1000f); last = now; Keep(); }
                ms.Sort(); into(ms[ms.Count / 2], ms[(int)(ms.Count * 0.95f)]);
            }
            float m0 = 0, p0 = 0, m1 = 0, p1 = 0, m2 = 0, p2 = 0; int nearN = b.Standing;
            yield return Cost("near", (a, c) => { m1 = a; p1 = c; });
            b.All = true; yield return null; yield return null; int allN = b.Standing;
            yield return Cost("all", (a, c) => { m2 = a; p2 = c; });
            b.All = false; BeatRig.Off = true; yield return null; yield return null; int offN = b.Standing;
            yield return Cost("none", (a, c) => { m0 = a; p0 = c; });
            Check(offN == 0, $"5: the switch off (BeatRig.Off): {offN} things stand");
            BeatRig.Off = false; yield return Seconds(2f);
            Check(b.Standing == nearN, $"5: the switch on again: {b.Standing} things stand (before: {nearN})");
            Debug.Log($"LOOPC BEAT frame cost, middle ms of 300 frames (95th): none {m0:0.00} ({p0:0.0}); the {nearN} near him {m1:0.00} ({p1:0.0}); all {allN} {m2:0.00} ({p2:0.0}). The editor window, the day, looking one way from the crash");
            Check(m2 - m0 < 2f, $"2: all {allN} things standing cost {m2 - m0:+0.00;-0.00} ms a frame against none; the near ones {m1 - m0:+0.00;-0.00} ms (the editor's own frames move by more than this from run to run)");

            // ===== 3. the walk: 600 m from the crash, the day =====
            float H(Vector3 p) => T.Gen.Height(p.x, p.z);
            bool Dry(Vector3 p) => T.Gen.Valley == null || !T.Gen.Valley.WaterWithin(p.x, p.z, 4f);
            var home = pl.position; float homeYaw = pl.eulerAngles.y; List<Vector3> way = null; float bestLen = 0f; float wayDeg = 0f;
            for (int h = 0; h < 12; h++)
            {
                var main = Quaternion.Euler(0f, h * 30f, 0f) * Vector3.forward; var w = new List<Vector3>(); var at = home; at.y = H(at); w.Add(at); float len = 0f; var last = main; int guard = 0;
                while (len < 600f && guard++ < 400)
                {
                    Vector3 best = Vector3.zero; float bs = -1e9f;
                    for (int k = -8; k <= 8; k++)
                    {
                        var d = Quaternion.Euler(0f, k * 10f, 0f) * main; bool ok = true;
                        for (int m = 1; m <= 4 && ok; m++) { float rise = H(at + d * m) - H(at + d * (m - 1)); if (Mathf.Abs(Mathf.Atan(rise) * Mathf.Rad2Deg) > 22f || !Dry(at + d * m)) ok = false; }
                        if (!ok) continue; float sc = Vector3.Dot(d, main) * 3f + Vector3.Dot(d, last) * 0.5f;
                        if (sc > bs) { bs = sc; best = d; }
                    }
                    if (best == Vector3.zero) break; at += best * 4f; at.y = H(at); len += 4f; last = best; w.Add(at);
                }
                if (len > bestLen) { bestLen = len; way = w; wayDeg = h * 30f; if (len >= 600f) break; }
            }
            Check(bestLen >= 600f, $"3: a way of 600 m from the crash, no steeper than 22 deg and dry: {bestLen:0} m, heading {wayDeg:0} deg, ends {Flat(way[way.Count - 1] - home).magnitude:0} m from the crash");
            {
                float t0 = Time.time, walked = 0f, front = 0f, screen = 0f, round = 0f, all = 0f, gap = 0f, worstGap = 0f, ms = 0f; int frames = 0, maxUp = 0, lifts = 0; var prev = pl.position; bool stuck = false; float lifted = 0f;
                var kindsSeen = new Dictionary<string, int>(); var seenThing = new HashSet<int>(); float lastReal = Time.realtimeSinceStartup;
                void Read()
                {
                    Keep(); float dt = Time.deltaTime; all += dt; frames++; float now = Time.realtimeSinceStartup; ms += (now - lastReal) * 1000f; lastReal = now; maxUp = Mathf.Max(maxUp, b.Standing);
                    var eye = view.transform.position; var fwd = Flat(view.transform.forward).normalized; bool f = false, s = false, r = false;
                    foreach (var x in b.Things)
                    {
                        if (!x.Go) continue; var to = Flat(x.At - eye); if (to.magnitude > 100f) continue; r = true;
                        if (Vector3.Dot(to.normalized, fwd) > 0f) { f = true; if (seenThing.Add(x.P.place)) { kindsSeen.TryGetValue(x.K.Id, out int n); kindsSeen[x.K.Id] = n + 1; } }
                        var vp = view.WorldToViewportPoint(x.At + Vector3.up * x.K.HeightM * 0.5f); if (vp.z > 0f && vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f) s = true;
                    }
                    if (f) { front += dt; gap = 0f; } else { gap += dt; worstGap = Mathf.Max(worstGap, gap); }
                    if (s) screen += dt; if (r) round += dt;
                }
                for (int i = 1; i < way.Count && !stuck; i += 3)
                {
                    var to = way[Mathf.Min(i + 2, way.Count - 1)];
                    for (int tries = 0; tries < 8 && Flat(pl.position - to).magnitude > 3f && !stuck; tries++)
                    {
                        var w = GateInput.WalkTo(cam, pl, to, 1.5f, 30f); float tp = Time.time; var pp = pl.position;
                        while (w.MoveNext())
                        {
                            Read(); walked += Flat(pl.position - prev).magnitude; prev = pl.position; yield return null;
                            if (Time.time - tp > 2f) { if (Flat(pl.position - pp).magnitude < 0.4f) break; tp = Time.time; pp = pl.position; }   // no way on for 2 s: blocked
                        }
                        if (Flat(pl.position - to).magnitude <= 3f) break;
                        // a tree, a rock or the hull in his way (the way is planned on the bare land): the gate sets him 4 m on and says so
                        GateInput.Hold(Key.W, false); var on = Flat(to - pl.position); float step = Mathf.Min(4f, on.magnitude); var at = pl.position + on.normalized * step; at.y = H(at) + 0.3f;
                        lifts++; lifted += step; rig.Player.Teleport(at, pl.eulerAngles.y); yield return Seconds(0.3f); prev = pl.position;
                        if (lifts > 80) { stuck = true; Debug.Log($"LOOPC BEAT walk: set past a block {lifts} times; the walk ends here after {walked:0} m"); }
                    }
                }
                GateInput.Hold(Key.W, false); yield return Seconds(0.5f);
                Check(walked + lifted >= 590f && walked >= 450f, $"3: he walked {walked:0} m by real keys in {all:0} s ({walked / Mathf.Max(1f, all):0.0} m/s); the gate set him past a tree, a rock or the hull {lifts} times, 4 m each ({lifted:0} m in all; the way is planned on the bare land){(stuck ? ", then stuck" : "")}");
                Debug.Log($"LOOPC BEAT walk, seed {T.Seed}, {walked:0} m, {all:0} s: at least one thing within 100 m in FRONT of him (the front half of the camera) for {front:0} s = {front / Mathf.Max(1f, all) * 100f:0}%; within 100 m and inside the screen's frame {screen:0} s = {screen / Mathf.Max(1f, all) * 100f:0}%; within 100 m all round {round:0} s = {round / Mathf.Max(1f, all) * 100f:0}%. The longest stretch with nothing in front: {worstGap:0} s. Not tested: whether land or fog hides it");
                Debug.Log($"LOOPC BEAT walk: {seenThing.Count} different things came within 100 m in front, of {kindsSeen.Count} kinds; kinds met more than once: {(kindsSeen.Any(k => k.Value > 1) ? string.Join(", ", kindsSeen.Where(k => k.Value > 1).Select(k => $"{k.Key} x{k.Value}")) : "none")}");
                Debug.Log($"LOOPC BEAT walk: at most {maxUp} of {b.Things.Count} things stood at once; mean frame {ms / Mathf.Max(1, frames):0.0} ms (the gate's own 30-a-second clock, editor window)");
                Check(front > 0f, $"3: something was in front of him within 100 m for {front:0} of {all:0} s (the Level Designer's count for the front half is in LD-BEAT-PLACE-2)");
                {   // the same count by sum, no walking: 12 straight lines of 600 m from the crash, every 2 m, facing along the line
                    var parts = new List<string>(); float sumF = 0f;
                    for (int hd = 0; hd < 12; hd++)
                    {
                        var d = Quaternion.Euler(0f, hd * 30f, 0f) * Vector3.forward; int nF = 0, nAll = 0;
                        for (float m = 0f; m <= 600f; m += 2f) { var at = home + d * m; bool f = false; foreach (var x in b.Things) { var to = Flat(x.At - at); if (to.magnitude <= 100f && Vector3.Dot(to, d) > 0f) { f = true; break; } } nAll++; if (f) nF++; }
                        parts.Add($"{hd * 30} deg {nF * 100f / nAll:0}%"); sumF += nF * 100f / nAll;
                    }
                    Debug.Log($"LOOPC BEAT by sum, seed {T.Seed}: share of a straight 600 m from the crash with at least one thing within 100 m in front: {string.Join(", ", parts)}; mean {sumF / 12f:0}% (the walk went toward {wayDeg:0} deg)");
                }
                var nearest = b.Things.Where(x => x.Go).OrderBy(Far).FirstOrDefault();
                if (nearest != null) Shot("beat_1_day_nearest", nearest.At + (Flat(pl.position - nearest.At).normalized * (nearest.K.HeightM * 2f + 8f)) + Vector3.up * 2.2f, nearest.At + Vector3.up * nearest.K.HeightM * 0.5f, $"BEAT-PLACE-1: {nearest.K.Id} {nearest.K.Shape} by day");
                var tall = b.Things.Where(x => x.K.Glows).OrderBy(Far).FirstOrDefault();
                if (tall != null)
                {
                    bool was = b.All; b.All = true; o.Clock.Set(nightT); yield return Seconds(1.5f);
                    Check(tall.Lamp && tall.Lamp.enabled, $"3: night: the tall {tall.K.Id} {tall.K.Shape} has its light on ({(tall.Lamp ? $"range {tall.Lamp.range:0} m, intensity {tall.Lamp.intensity:0.0}" : "no light")}); small kinds carry none ({b.Things.Count(x => !x.K.Glows && x.Lamp)} lights on them)");
                    var from = tall.At + Flat(home - tall.At).normalized * 45f; from.y = H(from) + 1.8f;
                    Shot("beat_2_night_tall_light", from, tall.At + Vector3.up * tall.K.HeightM * 0.5f, $"BEAT-PLACE-1: {tall.K.Id} {tall.K.Shape} at night from 45 m");
                    o.Clock.Set(dayT); yield return Seconds(1f); Check(!tall.Lamp.enabled, "3: day again: the light is off");
                    Shot("beat_3_day_tall", from, tall.At + Vector3.up * tall.K.HeightM * 0.5f, $"BEAT-PLACE-1: {tall.K.Id} {tall.K.Shape} by day from 45 m");
                    b.All = was;
                }
            }
            rig.Player.Teleport(home, homeYaw); yield return Seconds(1.5f);

            // ===== 4. seeds 1 to 3: every place has its thing, on the ground, dry, not in the hull =====
            var cwT = System.Type.GetType("GE.Survival.CrashWatch.CrashWatchRig, GE.Survival.CrashWatch");
            var slT = System.Type.GetType("GE.Survival.Swarm.SwarmSleeper, GE.Survival.Swarm");
            foreach (int seed in new[] { 1, 2, 3 })
            {
                if (T.Seed != seed) { T.NewSeed(seed); yield return Seconds(10f); }
                float ts = Time.time; while ((b.SeedLaid != seed || !b.Laid) && Time.time - ts < 20f) yield return null;
                b.All = true; yield return null; yield return null; yield return null; Physics.SyncTransforms(); Keep();
                int n = b.Things.Count, up = 0, hang = 0, sunk = 0, wrongH = 0, wet = 0, noCol = 0, inHull = 0, in80 = 0; float nearWater = 1e9f, nearHull = 1e9f, worstHang = 0f, mostSunk = 0f; int nSunk = 0; var gen = T.Gen; string firstBad = "";
                var hull = new List<Bounds>(); Vector3 crashAt = T.StartSite;
                var cw = cwT != null ? Object.FindAnyObjectByType(cwT) : null;
                if (cw != null) { var root = cwT.GetProperty("CrashRoot")?.GetValue(cw) as Transform; if (root) foreach (var r in root.GetComponentsInChildren<Renderer>()) hull.Add(r.bounds); }
                foreach (var x in b.Things)
                {
                    if (!x.Go) continue; up++; var rs = x.Go.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) { wrongH++; continue; }
                    var bd = rs[0].bounds; foreach (var r in rs) bd.Encapsulate(r.bounds);
                    // on the ground: under the whole foot the land is not lower than the shape's underside (it does not hang), and its top is its height above the place
                    float lowest = H(x.At), rad = x.K.WidthM * BeatRig.FootShare; for (int i = 0; i < 16; i++) { float a = i * Mathf.PI / 8f; lowest = Mathf.Min(lowest, H(x.At + new Vector3(Mathf.Cos(a) * rad, 0f, Mathf.Sin(a) * rad))); }
                    if (Mathf.Abs(bd.min.y - (x.At.y - x.K.BelowM)) > 0.1f) { wrongH++; if (firstBad == "") firstBad = $"{x.K.Id} place {x.P.place}: its underside is {x.At.y - bd.min.y:0.00} m under its foot, Art says {x.K.BelowM:0.00}"; }
                    mostSunk = Mathf.Max(mostSunk, x.SunkM); if (x.SunkM > 0.3f) nSunk++;
                    float air = bd.min.y - lowest; if (air > 0.05f) { hang++; if (air > worstHang) { worstHang = air; firstBad = $"{x.K.Id} place {x.P.place}: {air:0.00} m of air under it"; } }
                    float top = bd.max.y - x.At.y; if (Mathf.Abs(top - x.K.HeightM) > Mathf.Max(0.15f, x.K.HeightM * 0.1f)) { wrongH++; if (firstBad == "") firstBad = $"{x.K.Id} place {x.P.place}: stands {top:0.00} m tall, Art says {x.K.HeightM:0.00}"; }
                    if (bd.max.y - H(x.At) < x.K.HeightM * 0.5f) sunk++;
                    { bool hitIt = false; foreach (var hh in Physics.RaycastAll(new Vector3(bd.center.x, bd.max.y + 2f, bd.center.z), Vector3.down, bd.size.y + 4f)) if (hh.collider.transform.IsChildOf(x.Go.transform)) hitIt = true; if (!hitIt) noCol++; }
                    if (gen.Valley != null) { if (gen.Valley.WaterWithin(x.At.x, x.At.z, 0.5f + x.K.WidthM * 0.5f)) wet++; for (float r = 2f; r <= 40f; r += 2f) if (gen.Valley.WaterWithin(x.At.x, x.At.z, r)) { nearWater = Mathf.Min(nearWater, r); break; } }
                    foreach (var hb in hull) { float d = Mathf.Sqrt(hb.SqrDistance(new Vector3(x.At.x, Mathf.Clamp(x.At.y, hb.min.y, hb.max.y), x.At.z))); nearHull = Mathf.Min(nearHull, d); }
                    if (Flat(x.At - crashAt).magnitude < 80f) in80++;
                }
                foreach (var x in b.Things) { bool inside = false; foreach (var hb in hull) if (hb.SqrDistance(new Vector3(x.At.x, Mathf.Clamp(x.At.y, hb.min.y, hb.max.y), x.At.z)) < 4f) inside = true; if (inside) inHull++; }
                Check(n > 0 && up == n, $"4 seed {seed}: every place has its thing: {up} of {n} stand");
                Check(hang == 0 && wrongH == 0 && sunk == 0, $"4 seed {seed}: on the ground: {hang} have air under a side of the foot, {wrongH} are not Art's size, {sunk} show less than half their height; {nSunk} are lowered more than 0.3 m for a slope (most {mostSunk:0.0} m){(firstBad != "" ? " (" + firstBad + ")" : "")}");
                Check(noCol == 0, $"4 seed {seed}: solid: {n - noCol} of {n} are hit by a ray from above (a body to walk into)");
                Check(wet == 0, $"4 seed {seed}: none in water or on ice ({wet}); the nearest water is {(nearWater > 1e8f ? "more than 40" : $"within {nearWater:0}")} m of a thing (the Level Designer kept 6 m)");
                Check(hull.Count > 0 && inHull == 0, $"4 seed {seed}: none in the hull ({inHull}; the crash has {hull.Count} parts; the nearest thing is {nearHull:0} m from a part; {in80} things within the 80 m the Level Designer kept clear round the crash at ({crashAt.x:0}, {crashAt.z:0}))");
                int sleepers = 0; if (slT != null) { var allL = slT.GetField("All")?.GetValue(null) as System.Collections.ICollection; sleepers = allL != null ? allL.Count : 0; }
                Debug.Log($"LOOPC BEAT seed {seed}: the raid ground: {(sleepers > 0 ? $"{sleepers} sleeper places in this world (not measured by this gate yet)" : "NOT CHECKED: this branch has no sleeper places in the crash world (they are on survival/sleeper-1). The Level Designer kept 70 m round each on paper")}");
                var count = b.Things.GroupBy(x => x.K.Id).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}");
                Debug.Log($"LOOPC BEAT seed {seed}: {n} things: {string.Join(", ", count)}");
                b.All = false; yield return null;
            }
            if (T.Seed != 1) { T.NewSeed(1); yield return Seconds(6f); }
            o.Clock.Paused = false;
            SleeperStart.Set(false);
            Done();
        }
    }
}
