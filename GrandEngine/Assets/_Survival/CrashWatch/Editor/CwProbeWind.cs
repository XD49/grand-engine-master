using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Weather;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WEATHER-WORLD-1: a turn of the wind at a fed fire behind a wind break. -cwWind [-cwZoneOff: 6 m/s, else the starting zone's 2] [-cwWindSteady: the same run without turns, the control]
    //   needs the switch world.weather (-mySwitches a file with world.weather,1).
    //   FORCED: he and the fire are put on open ground; the wall is a bare collider; the clock is set to the start of the night; no dusk calm, no quiet first minutes; health held.
    //   JUDGES: the fire still burns at the end; the turn came; the wall's shelter was lost while turned. MEASURES: wood burned a minute before, in and after the turn.
    public static partial class CwProbe
    {
        static bool CwWind => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWind") >= 0;
        static IEnumerator RunWind()
        {
            var args = System.Environment.GetCommandLineArgs(); bool steady = System.Array.IndexOf(args, "-cwWindSteady") >= 0; CrashWatchRig.ProbeZoneWindOff = System.Array.IndexOf(args, "-cwZoneOff") >= 0; CrashWatchRestart.ProbeFocus = true; var L = CrashWatchRestart.Lifts;
            { double w0 = EditorApplication.timeSinceStartup; while (L.Count < 1 && EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            var N = Object.FindAnyObjectByType<NightScene>(); var wf = Object.FindAnyObjectByType<WoodFireRig>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var w = WorldWeather.I; var r = CrashWatchRig.I;
            if (L.Count < 1 || T == null || !T.Player || N == null || wf == null || w == null || r == null) { Say($"RESULT cwWind: 1 FAILED ({(w == null ? "world.weather is off" : "the world did not come up")})"); Done(1); yield break; }
            CrashWatchPatrol.ProbeOff = true; var sn = O.Snow; Say($"=== WEATHER-WORLD-1 the wind turns at a fire, seed {T.Seed}, {(steady ? "CONTROL, no turns" : "with turns")} ===");
            // an open spot: no shelter from either side, near level
            var home3 = new Vector3(sn.HomeToward.x, 0f, sn.HomeToward.y); var spot = Vector3.zero; float bestS = 9f;
            for (int k = 0; k < 240; k++)
            {
                float a = k * 2.39996f, m = 12f + k * 0.12f; var q = r.HullFireAt + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * m; q.y = T.Gen.Height(q.x, q.z); if (T.Gen.WaterLevel(q.x, q.z) > q.y - 0.05f) continue;
                float s = sn.FireShelterHomeAt(q) + Mathf.Abs(T.Gen.Height(q.x + 1.5f, q.z) - T.Gen.Height(q.x - 1.5f, q.z)) + Mathf.Abs(T.Gen.Height(q.x, q.z + 1.5f) - T.Gen.Height(q.x, q.z - 1.5f)); if (Physics.CheckSphere(q + Vector3.up * 1.2f, 0.9f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (s < bestS) { bestS = s; spot = q; }
            }
            var ds = O.Clock.S; N.Settings.duskCalmMin = 0f; N.Settings.windRiseS = 5f; WorldWeather.Wind.turnNotFirstMin = 0f; if (steady) WorldWeather.Wind.turnsNight = 0f; // in memory only
            var body = spot + Vector3.Cross(Vector3.up, home3) * 2.6f; body.y = T.Gen.Height(body.x, body.z); O.Move.Place(body, Mathf.Atan2(spot.x - body.x, spot.z - body.z) * Mathf.Rad2Deg); yield return Seconds(3f);
            var wall = new GameObject("probe wind break").AddComponent<BoxCollider>(); wall.size = new Vector3(2.8f, 1.6f, 0.12f); wall.transform.SetPositionAndRotation(new Vector3(spot.x, sn.Host.Ground.SurfaceHeight(spot.x, spot.z) + 0.6f, spot.z) - home3 * 1.3f, Quaternion.LookRotation(home3)); sn.ExtraWalls.Add(wall);
            var mine = new List<WoodPiece>(); for (int i = 0; i < 6; i++) { var at = spot; at.y = wf.RestY(at, at, 0f, null); var p = wf.W.Make("log", 0.1f, at, at + Vector3.forward * 0.5f); wf.W.Pieces.Add(p); wf.PlaceAt(p, at + Vector3.up * (0.15f + 0.16f * (i / 2)) + Quaternion.Euler(0f, i / 2 % 2 * 90f, 0f) * Vector3.right * (i % 2 == 0 ? 0.12f : -0.12f), Quaternion.Euler(0f, i / 2 % 2 * 90f, 0f) * Vector3.forward); mine.Add(p); }
            foreach (var p in mine) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; }
            yield return Seconds(25f); // it settles
            O.Clock.Set(DayClock.DayS(ds) + 1f); yield return Seconds(8f); float nightS = DayClock.NightS(ds); var e = LivingWind.TurnOf(new LivingWindSettings { turnNotFirstMin = 0f }, w.Seed, Mathf.Max(0, w.Night), 0, nightS);
            Say($"  the fire at ({spot.x:0.0}, {spot.z:0.0}), home shelter there without the wall {bestS:0.00}, with it {sn.FireShelterHomeAt(spot):0.00}; night {w.Night}, the first turn: lull {e.LullFrom:0}, turns {e.From:0}, back by {e.To:0} s into the night");
            float Mass() { float k = 0f; foreach (var p in mine) k += p.Kg; return k; } float Kw() { float k = 0f; foreach (var g in wf.W.Groups) if (Flat(g.At - spot).magnitude < 2f) k += g.Kw; return k; }
            string[] names = { "before", "lull", "turned", "after" }; var kg = new float[4]; var sec = new float[4]; var kwS = new float[4]; var she = new float[4]; var wind = new float[4]; float minKw = 999f, last = Mass(), lineT = -9f, maxOff = 0f, outS = 0f;
            while (w.IntoS < e.To + 45f && w.IntoS < nightS - 5f)
            {
                yield return null; if (cb) { cb.Health = 100f; cb.Warmth = 100f; } if (Flat(T.Player.transform.position - body).magnitude > 0.4f) O.Move.Place(body, 0f);
                int ph = w.IntoS < e.LullFrom ? 0 : w.IntoS < e.From ? 1 : w.IntoS < e.To ? 2 : 3; float dt = Time.deltaTime, m = Mass(), kw = Kw(), sh = sn.FireShelterAt(spot), off = Mathf.DeltaAngle(sn.WindDeg, Mathf.Atan2(sn.WindTowardAt(spot).x, sn.WindTowardAt(spot).y) * Mathf.Rad2Deg);
                kg[ph] += last - m; last = m; sec[ph] += dt; kwS[ph] += kw * dt; she[ph] += sh * dt; wind[ph] += sn.Weather.WindMs * dt; minKw = Mathf.Min(minKw, kw); maxOff = Mathf.Max(maxOff, Mathf.Abs(off)); if (kw < 0.5f) outS += dt;
                if (w.IntoS - lineT >= 5f) { lineT = w.IntoS; Say($"  WIND into {w.IntoS:0} {names[ph]}: off home {off:0} deg, open {sn.Weather.WindMs:0.0} m/s (x {sn.LiveShare:0.00}), shelter at the fire {sh:0.00}, {kw:0.0} kW, {m:0.00} kg left, storm {w.StrengthNow:0.00}, {sn.Weather.Kind}; him: air {sn.Now.AirC:0.0}, felt {sn.Now.FeltC:0.0}"); }
            }
            string sum = ""; for (int i = 0; i < 4; i++) if (sec[i] > 0.5f) sum += $" | {names[i]} ({sec[i]:0} s): {kg[i] / sec[i] * 60000f:0} g/min, {kwS[i] / sec[i]:0.0} kW, wind {wind[i] / sec[i]:0.0} m/s, shelter {she[i] / sec[i]:0.00}";
            bool alive = Kw() > 0.5f && outS <= 0f, turned = steady || maxOff > 120f, lost = steady || (sec[2] > 0f && sec[0] > 0f && she[2] / sec[2] < she[0] / sec[0]); int fails = (alive ? 0 : 1) + (turned ? 0 : 1) + (lost ? 0 : 1);
            Say($"RESULT cwWind seed {T.Seed} {(steady ? "steady" : "turning")} {(CrashWatchRig.ProbeZoneWindOff ? "open" : "zone")}: {(fails == 0 ? "PASS" : $"{fails} FAILED")}; never out {alive} (lowest {minKw:0.0} kW, {outS:0.0} s under 0.5 kW), the turn came {turned} ({maxOff:0} deg), the wall's shelter lost {lost}{sum}");
            sn.ExtraWalls.Remove(wall); Object.Destroy(wall.gameObject); CrashWatchRestart.ProbeFocus = false; Done(fails == 0 ? 0 : 1);
        }

        // The night walk between the wreck's fires (LOCKED about -19): what he would feel every 4 m on the straight lines from the hull fire to each other fire within 90 m, read once a second
        // through two minutes of full night. -cwWalkCold; run it with world.weather off and on: the two may differ by half a degree. A measure, not a judge
        static bool CwWalkCold => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWalkCold") >= 0;
        static IEnumerator RunWalkCold()
        {
            CrashWatchRestart.ProbeFocus = true; var L = CrashWatchRestart.Lifts; { double w0 = EditorApplication.timeSinceStartup; while (L.Count < 1 && EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            var N = Object.FindAnyObjectByType<NightScene>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var r = CrashWatchRig.I; if (L.Count < 1 || T == null || !T.Player || N == null || r == null) { Say("RESULT cwWalkCold: 1 FAILED (the world did not come up)"); Done(1); yield break; }
            CrashWatchPatrol.ProbeOff = true; var sn = O.Snow; var w = WorldWeather.I; var pts = new List<Vector3>(); foreach (var f in r.FirePoints) { float d = Flat(f - r.HullFireAt).magnitude; if (d < 12f || d > 90f) continue; for (float m = 6f; m < d - 6f; m += 4f) { var q = Vector3.Lerp(r.HullFireAt, f, m / d); q.y = T.Gen.Height(q.x, q.z); pts.Add(q); } }
            O.Clock.Set(DayClock.DayS(O.Clock.S) + 1f); float dusk = N.Settings.duskCalmMin * 60f + N.Settings.windRiseS + 10f, t0 = Time.time; while (Time.time - t0 < dusk) { if (cb) { cb.Health = 100f; cb.Warmth = 100f; } yield return null; }
            var all = new List<float>(); double air = 0, open = 0; int n = 0; float t1 = Time.time; while (Time.time - t1 < 120f) { if (cb) { cb.Health = 100f; cb.Warmth = 100f; } foreach (var q in pts) all.Add(sn.ReadingAt(q + Vector3.up * 0.02f).FeltC); air += sn.AirC; open += sn.Weather.WindMs; n++; yield return Seconds(1f); }
            all.Sort(); double sum = 0; foreach (float f in all) sum += f; Say($"RESULT cwWalkCold seed {T.Seed}, world.weather {(w ? "ON" : "off")}: {pts.Count} places, he feels {sum / Mathf.Max(1, all.Count):0.00} C on average, middle {(all.Count > 0 ? all[all.Count / 2] : 0f):0.00}, coldest tenth {(all.Count > 0 ? all[all.Count / 10] : 0f):0.00}; open wind {open / n:0.00} m/s, air {air / n:0.00} C, {N.Phase}{(w ? $", storm {w.StrengthNow:0.00}" : "")}");
            CrashWatchRestart.ProbeFocus = false; Done(0);
        }
    }

    // The storms alone, no scene: 300 worlds of 10 hours of play each. -executeMethod GE.Survival.CrashWatch.EditorTools.CwStorms.RunAndQuit
    public static class CwStorms
    {
        public static void RunAndQuit()
        {
            var S = new StormSettings(); int n = 300, H = 36000, same = 0, noBliz = 0, bliz = 0; double storm = 0, calm = 0, blizS = 0; float first = 9e9f, longest = 0f, step = 0f; 
            for (int seed = 1; seed <= n; seed++)
            {
                var a = new StormLine(S, seed); float was = 0f, run = 0f; bool any = false; double sum = 0;
                for (int t = 0; t < H; t++) { float k = a.At(t, out bool snow); sum += k; step = Mathf.Max(step, Mathf.Abs(k - was)); was = k; if (k > 0.05f) { storm++; first = Mathf.Min(first, t); } else calm++; if (snow && k >= S.blizzardFrom) { blizS++; run++; if (!any) { any = true; } if (run == 1f) bliz++; longest = Mathf.Max(longest, run); } else run = 0f; }
                if (!any) noBliz++; var b = new StormLine(S, seed); double s2 = 0; b.At(H - 1, out _); for (int t = 0; t < H; t++) s2 += b.At(t, out _); if (s2 == sum) same++; // asked far ahead first: the same list
            }
            bool ok = same == n && step < 0.02f; Debug.Log($"STORMS RESULT {(ok ? "PASS" : "FAILED")}: {n} worlds x {H / 3600} h: the same when asked ahead {same} of {n}; a front is felt {100.0 * storm / (storm + calm):0} % of the time; blizzards {bliz} ({(double)bliz * 3600 / ((double)n * H):0.00} an hour), {100.0 * blizS / (storm + calm):0.0} % of the time, longest {longest / 60f:0.0} min; worlds without one {noBliz}; the earliest front {first / 60f:0.0} min in; the biggest change in a second {step:0.000}");
            EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
