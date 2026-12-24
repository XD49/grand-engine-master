using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // WIND-HEIGHT-1 (SYS-COLD-GATE-1 v2): the wind grows with height above the crash; made clothes and the flight suit keep out a wind.
    // In the crash world (the sleeper start line), by real keys: he walks one way up a slope four times, in no clothes, the coat,
    // made clothes and the flight suit. Read on the way: his height above the cold floor, the wind at him, the wind chill, what the
    // clothes keep out, what he feels.
    // Set by the gate, not by the player: the clothes (no made clothes and no flight suit are in the game yet), the clock (held), his
    // warmth and health (the walk is about the reading, not about living through it), where he starts each walk.
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.WindHeightGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void WindHeightGate() => GateGo(WindHeightRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });

        static IEnumerator WindHeightRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.T == null || wp.T.Gen == null) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || wp.T == null) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var pl = rig.Player.transform; var cam = rig.Cam; var o = O; var sn = o.Snow; var fs = sn.Settings.felt; var gen = wp.T.Gen;
            Time.captureFramerate = 30;
            yield return Seconds(6f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            void Keep() { var c = C; if (c) { c.Warmth = 100f; c.Health = 100f; } }
            if (o.Clock != null) o.Clock.Paused = true;

            // ===== 0. the settings, the cold floor =====
            float floor = sn.ColdFloorY; var home = pl.position; float homeYaw = pl.eulerAngles.y;
            Debug.Log($"LOOPC WIND-HEIGHT settings: from {fs.windUpFromM} m, +{fs.windUpPerM} m/s per m, up to +{fs.windUpMaxMs} m/s; made clothes keep out {fs.keepMadeMs} m/s, the suit {fs.keepSuitMs}, whole {fs.keepOverMs} m/s above; the old growth {fs.windPer10m * 100f:0.0}% per 10 m (cap x{fs.windMaxGain})");
            Check(!float.IsNaN(floor), $"0: the world gives the cold floor: {floor:0.0} m; he stands at the crash at {home.y:0.0} m, that is {home.y - floor:+0.0;-0.0} m from the floor (the heights below are counted from the floor)");
            if (float.IsNaN(floor)) { SleeperStart.Set(false); Done(); yield break; }
            var cwT = System.Type.GetType("GE.Survival.CrashWatch.CrashWatchRig, GE.Survival.CrashWatch"); var cw = cwT != null ? Object.FindAnyObjectByType(cwT) : null;
            if (cw != null) { var hm = (Vector3)cwT.GetProperty("HullMid").GetValue(cw); Debug.Log($"LOOPC WIND-HEIGHT the hull's middle is at ({hm.x:0}, {hm.z:0}), ground there {gen.Height(hm.x, hm.z):0.0} m = {gen.Height(hm.x, hm.z) - floor:+0.0;-0.0} m from the cold floor"); }

            // ===== the way up: the nearest ground 56 m above the floor, then steps of 4 m toward it, each no steeper than 27 deg =====
            float H(Vector3 p) => gen.Height(p.x, p.z);
            Vector3 top = home; bool found = false;
            for (float r = 40f; r <= 1500f && !found; r += 20f) for (int i = 0; i < 48 && !found; i++) { var d = Quaternion.Euler(0f, i * 7.5f, 0f) * Vector3.forward; var p = home + d * r; if (H(p) - floor >= 56f) { top = p; found = true; } }
            Check(found, $"0: ground 56 m above the cold floor found {Flat(top - home).magnitude:0} m from the crash");
            if (!found) { SleeperStart.Set(false); Done(); yield break; }
            var way = new List<Vector3>(); var at = home; at.y = H(at); way.Add(at); float len = 0f; int guard = 0; Vector3 last = Flat(top - home).normalized;
            while (H(at) - floor < 54f && guard++ < 900)
            {
                var want = Flat(top - at); if (want.magnitude < 6f) break; want.Normalize(); Vector3 best = Vector3.zero; float bestScore = -1e9f;
                for (int k = -9; k <= 9; k++)
                {
                    var d = Quaternion.Euler(0f, k * 10f, 0f) * want; bool ok = true;
                    for (int m = 1; m <= 4 && ok; m++) { float rise = H(at + d * m) - H(at + d * (m - 1)); if (Mathf.Abs(Mathf.Atan(rise) * Mathf.Rad2Deg) > 27f) ok = false; }
                    if (!ok) continue; float score = Vector3.Dot(d, want) * 2f + (H(at + d * 4f) - H(at)) * 0.5f + Vector3.Dot(d, last) * 0.5f;
                    if (score > bestScore) { bestScore = score; best = d; }
                }
                if (best == Vector3.zero) break;
                at += best * 4f; at.y = H(at); len += 4f; last = best; way.Add(at);
            }
            float topH = H(way[way.Count - 1]) - floor;
            Check(topH >= 40f, $"0: a way up no steeper than 27 deg (past 40 m; the last metres to the high ground are steeper): {len:0} m long in {way.Count - 1} steps, from {H(way[0]) - floor:+0.0;-0.0} m to {topH:0.0} m above the cold floor");
            if (topH < 25f) { SleeperStart.Set(false); Done(); yield break; }

            // ===== the four walks =====
            var sets = new (string name, SnowRig.Clothes worn, float plusC, float keep)[] { ("no clothes", SnowRig.Clothes.None, 0f, 0f), ("the coat (+3)", SnowRig.Clothes.Coat, 3f, 0f), ("made clothes (+6)", SnowRig.Clothes.Made, 6f, fs.keepMadeMs), ("the flight suit (+9)", SnowRig.Clothes.Suit, 9f, fs.keepSuitMs) };
            float[] bands = { 0f, 10f, 20f, 25f, 30f, 35f, 40f, 45f, 50f, 55f };
            var rows = new List<string>(); float clothes0 = SnowRig.ClothesC; var worn0 = SnowRig.Worn;
            float openBase = sn.Weather.WindMs;
            foreach (var (name, worn, plusC, keep) in sets)
            {
                SnowRig.Worn = worn; SnowRig.ClothesC = plusC;
                rig.Player.Teleport(way[0] + Vector3.up * 0.05f, Mathf.Atan2(way[1].x - way[0].x, way[1].z - way[0].z) * Mathf.Rad2Deg); yield return Seconds(1.5f);
                float t0 = Time.time; int n = 0, bad = 0, badKeep = 0; float worstWind = 0f, worstKeep = 0f, maxH = -99f, maxWind = 0f, maxKept = 0f, maxClothes = 0f, minFelt = 99f; string worstAt = "";
                var seen = new SortedDictionary<int, string>(); float walked = 0f; Vector3 prev = pl.position; bool stuck = false; int lifts = 0, negWind = 0; float quietTo = Time.time + 1f;
                void Read()
                {
                    Keep(); var e = rig.Player.Env; if (!e.Fed) return; var r = sn.Now; float h = pl.position.y - floor;
                    // the wind in the open at his height, by the rule: the weather's wind x the old growth + the new extra
                    float open = sn.Weather.WindMs, wantOpen = open * Felt.Gain(fs, pl.position.y, floor) + Felt.Up(fs, pl.position.y, floor), wantHere = Mathf.Max(0f, wantOpen * (1f - fs.shelterCut * r.Shelter));
                    float dw = Mathf.Abs(r.OpenWindMs - wantOpen) + Mathf.Abs(r.WindMs - wantHere); n++;
                    if (open < 0f) { negWind++; dw = 0f; } /* the weather itself gave a wind under zero: named, not this rule */ if (Time.time < quietTo) dw = 0f; /* the reading is a frame behind a body the gate has just set down */ if (dw > 0.1f /* 2 m of height: the reading is a frame behind a body that steps up */) { if (bad == 0) Debug.Log($"LOOPC WIND-HEIGHT {name}: first frame off: weather wind {open}, y {pl.position.y}, floor {floor}, gain {Felt.Gain(fs, pl.position.y, floor)}, up {Felt.Up(fs, pl.position.y, floor)}, shelter {r.Shelter}, reading open {r.OpenWindMs} here {r.WindMs}, air {r.AirC}"); bad++; if (dw > worstWind) { worstWind = dw; worstAt = $"{h:0.0} m: open {r.OpenWindMs:0.00} against {wantOpen:0.00}, at him {r.WindMs:0.00} against {wantHere:0.00}"; } }
                    // the clothes: the chill of this air and wind, the share that gets through
                    float whole = r.AirC - Felt.WindChill(r.AirC, r.WindMs), through = Felt.Through(fs, keep, r.WindMs), wantKept = worn == SnowRig.Clothes.None ? 0f : whole * (1f - through);
                    float dk = Mathf.Abs(r.KeptC - wantKept) + Mathf.Abs(r.ChillC + r.KeptC - whole) + Mathf.Abs(r.FeltC - (Felt.WindChill(r.AirC, r.WindMs) + r.HeatC + wantKept + r.ClothesC - r.WetC)); maxClothes = Mathf.Max(maxClothes, r.ClothesC);
                    if (dk > 0.05f) { badKeep++; worstKeep = Mathf.Max(worstKeep, dk); }
                    maxH = Mathf.Max(maxH, h); maxWind = Mathf.Max(maxWind, r.WindMs); maxKept = Mathf.Max(maxKept, r.KeptC); minFelt = Mathf.Min(minFelt, r.FeltC);
                    foreach (float b in bands) { int key = Mathf.RoundToInt(b); if (!seen.ContainsKey(key) && Mathf.Abs(h - b) < 0.6f) seen[key] = $"{b,3:0} m: extra wind +{Felt.Up(fs, pl.position.y, floor):0.00}, open {r.OpenWindMs:0.0}, at him {r.WindMs:0.0} m/s (shelter {r.Shelter:0.00}); air {r.AirC:0.0}; wind chill -{r.ChillC:0.0}; kept out +{r.KeptC:0.0}; feels like {r.FeltC:0.0}"; }
                }
                for (int i = 1; i < way.Count && !stuck; i += 3)
                {
                    var to = way[Mathf.Min(i + 2, way.Count - 1)];
                    for (int tries = 0; tries < 8 && Flat(pl.position - to).magnitude > 3f; tries++)
                    {
                        var w = GateInput.WalkTo(cam, pl, to, 1.5f, 45f); float tp = Time.time; var pp = pl.position;
                        while (w.MoveNext())
                        {
                            Read(); walked += Flat(pl.position - prev).magnitude; prev = pl.position; yield return null;
                            if (Time.time - tp > 2f) { if (Flat(pl.position - pp).magnitude < 0.4f) break; tp = Time.time; pp = pl.position; }   // no way on for 2 s: blocked
                        }
                        if (Flat(pl.position - to).magnitude <= 3f) break;
                        // a tree or a rock in his way (the way is planned on the bare land): the gate sets him 4 m on and says so
                        GateInput.Hold(Key.W, false); var on = Flat(to - pl.position); float st = Mathf.Min(4f, on.magnitude); var past = pl.position + on.normalized * st; past.y = H(past) + 0.3f;
                        lifts++; quietTo = Time.time + 1.5f; rig.Player.Teleport(past, pl.eulerAngles.y); yield return Seconds(0.3f); prev = pl.position;
                    }
                    if (Flat(pl.position - to).magnitude > 6f) { stuck = true; Debug.Log($"LOOPC WIND-HEIGHT {name}: he did not get to step {i + 2} of the way ({Flat(pl.position - to).magnitude:0.0} m short, {pl.position.y - floor:0.0} m up); the walk ends here"); }
                }
                GateInput.Hold(Key.W, false); yield return Seconds(1f); Read(); float walkedTo = maxH;
                {   // the flat part of the rule, past 50 m: the gate sets him on the high ground it found and reads there (he did not walk this part)
                    Vector3 highAt = top; float hBest = -99f; bool got = false;
                    for (float rr = 40f; rr <= 600f && !got; rr += 10f) for (int a = 0; a < 36 && !got; a++)
                    {
                        var q = home + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * rr; float hq = H(q) - floor; q.y = H(q);
                        if (hq >= 52f && gen.SlopeDeg(q.x, q.z) < 15f) { highAt = q; got = true; } else if (!got && hq > hBest && gen.SlopeDeg(q.x, q.z) < 15f) { hBest = hq; highAt = q; }
                    }
                    for (int k = 0; k < 45; k++) { rig.Player.Teleport(highAt + Vector3.up * 0.05f, pl.eulerAngles.y); quietTo = k < 15 ? Time.time + 1f : 0f; yield return null; Read(); }   // held there: on steep ground he would slide off before the reading
                    Debug.Log($"LOOPC WIND-HEIGHT {name}: set on the high ground at {pl.position.y - floor:0.0} m: extra wind +{Felt.Up(fs, pl.position.y, floor):0.00}, open {sn.Now.OpenWindMs:0.0}, at him {sn.Now.WindMs:0.0} m/s; kept out +{sn.Now.KeptC:0.0}; clothes +{sn.Now.ClothesC:0.0}; feels like {sn.Now.FeltC:0.0}");
                }
                if (negWind > 0) Debug.Log($"LOOPC WIND-HEIGHT {name}: NAMED, not this rule: on {negWind} frames the weather gave a wind under zero (about -14 m/s for some seconds); his reading stayed above zero; those frames are left out of the check"); Debug.Log($"LOOPC WIND-HEIGHT {name}: walked {walked:0} m in {Time.time - t0:0} s (set past a block by the gate {lifts} times, 4 m each), up to {maxH:0.0} m above the cold floor; weather wind {sn.Weather.WindMs:0.0} m/s; strongest wind at him {maxWind:0.0} m/s; most kept out +{maxKept:0.0}; coldest feels-like {minFelt:0.0}");
                foreach (var kv in seen) Debug.Log($"LOOPC WIND-HEIGHT {name} | {kv.Value}");
                Check(walkedTo >= 38f && maxH >= 50f, $"{name}: he walked up to {walkedTo:0.0} m above the cold floor by real keys (through the growing part, 20 to 50 m), and was set by the gate on ground at {maxH:0.0} m for the flat part{(stuck ? "; the walk stuck" : "")}; clothes warmth in his reading +{maxClothes:0.0} (set by the frozen-dead rule, not by this gate)");
                Check(n > 200 && bad == 0, $"{name}: on every one of {n} frames the wind at him is the rule's (as today to {fs.windUpFromM:0} m, +{fs.windUpPerM} per m, flat at +{fs.windUpMaxMs}; off on {bad} frames{(bad > 0 ? ", worst at " + worstAt : "")})");
                Check(badKeep == 0, $"{name}: on every frame the wind chill, what the clothes keep out and feels-like add up (off on {badKeep} frames, worst {worstKeep:0.00} deg)");
                if (worn == SnowRig.Clothes.None || worn == SnowRig.Clothes.Coat) Check(maxKept == 0f, $"{name}: nothing of the wind is kept out ({maxKept:0.0})");
                else Check(maxKept > 0.5f, $"{name}: the clothes kept wind chill out on the way (up to +{maxKept:0.0} deg)");
                rows.Add($"{name,-22} | top {maxH,5:0.0} m | strongest wind {maxWind,4:0.0} m/s | kept out up to +{maxKept,4:0.0} | coldest feels-like {minFelt,6:0.0}");
                if (worn == SnowRig.Clothes.Made) Shot("windheight_made_clothes_top", null, null, "WIND-HEIGHT-1: at the top of the walk in made clothes");
                if (worn == SnowRig.Clothes.Suit) Shot("windheight_suit_top", null, null, "WIND-HEIGHT-1: at the top of the walk in the flight suit");
            }
            foreach (var r in rows) Debug.Log("LOOPC WIND-HEIGHT table | " + r);
            SnowRig.Worn = worn0; SnowRig.ClothesC = clothes0;
            rig.Player.Teleport(home, homeYaw); yield return Seconds(0.5f);
            SleeperStart.Set(false);
            Done();
        }
    }
}
