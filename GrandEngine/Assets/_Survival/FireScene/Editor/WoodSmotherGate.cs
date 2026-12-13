using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Snow;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // SNOW-SMOTHER gate, leg 18 (director 12-13, by real keys and the real crosshair where a player would act):
    // 18a NO SHARP SNOW: a patch of 0.5 m powder trodden by real walking (three passes), then 6 shovel loads thrown onto it; the same
    //     6 loads onto an untrodden patch (the plain mound). Both under the OLD rules (heap laid on top, print walls) and the NEW
    //     (soft landing, soft print rims, loads fill prints). Measured on the drawn snow top: the steepest step between 0.1 m
    //     neighbours, the peak over the untouched top; the grid's snow volume before / after the loads.
    // 18b FIRE BURIED BY SNOW: a campfire buried by real loads; once every hot segment is under, it is held 3 s (18b_3s: must live)
    //     or 15 s (18b_15s: dead, wet, a match fails); the dig-out is the gate's (snow over the wood cleared at once: a fast dig-out).
    //     A second campfire 6 m off is the control. Stills of the quench at 0 / 5 / 10 s in the 15 s case.
    // FAIL lines go to the error count (exit 1); a leg that does not get there is STUCK (not reached).
    public static partial class WoodFireGate
    {
        static bool smotherOnly;
        public static void RunSmother() { snowOnly = true; smotherOnly = true; Run(); }
        public static void RunSmotherAndQuit() { snowOnly = true; smotherOnly = true; RunAndQuit(); }
        // 18c (Lead 12-13, a log only, no check): bury 15 s, dig out, relight with a fresh dry stick by match, then log the hiss
        // and what drives it for 300 s (is the 2-3 min on/off the snow cover coming back over the hot wood?)
        static bool relightLog;
        public static void RunRelightLogAndQuit() { relightLog = true; RunSmotherAndQuit(); }
        // SIZZLE (4) stills: wet unburnt beside wet charred pieces (stick, branch, log), by day and at night; the State line of each logged
        static bool charStills;
        public static void RunCharStillsAndQuit() { charStills = true; RunSmotherAndQuit(); }

        static void SmotherCheck(bool ok, string what) { if (ok) Log("PASS " + what); else { Log("FAIL " + what); Debug.LogError("WOODGATE FAIL " + what); } }

        static IEnumerator SmotherLeg(WoodFireRig r)
        {
            Wind(0f); O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(5); yield return CalibratePitch();
            if (charStills) { yield return CharStills(r); yield break; }
            if (relightLog)
            {
                var ds = O.Snow.Settings.drift; var ws = O.Snow.Settings.weather;
                Log($"18c snow rules: wind threshold {ds.thresholdMs:0.0} m/s, repose {ds.reposeDeg:0} deg, fall holds under {ds.fallHoldDeg:0} deg, drift steps {ds.stepsPerSecond:0.##}/s; " +
                    $"presets calm {ws.calm.windMs:0.#} m/s {ws.calm.fallCmPerHour:0.#} cm/h, snowfall {ws.snowfall.windMs:0.#} m/s {ws.snowfall.fallCmPerHour:0.#} cm/h; the wood scene starts calm + {r.windStartMs:0.#} m/s; fire melt radius {r.W.Set.meltRadiusM:0.0} m, every {r.W.Set.snowEveryS:0.0} s");
                yield return RelightLeg(r, "calm");
                O.Snow.SetWeatherNow(WeatherKind.Snowfall); yield return Ticks(5);
                yield return RelightLeg(r, "snowfall");
                yield break;
            }
            yield return MoundLeg(r);
            yield return QuenchLeg(r, 3f);
            yield return QuenchLeg(r, 15f);
            // last: it walks the body and digs a hole (the mound leg measures from where the body stands)
            O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); r.Setup(); yield return Ticks(5);
            yield return CoverLeg(r);
            O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); r.Setup(); yield return Ticks(5);
        }

        // ---------------- 18c: COVER-AXIS (Lead 12-13): cover of wood resting ON snow ----------------
        // twig / stick / branch / log put down on untouched snow, on trodden snow (footprints), in a dug hole and on the hole's rim; the
        // live cover the fire reads (over the axis now) next to the old rule's (snow over the bottom / the diameter)
        static IEnumerator CoverLeg(WoodFireRig r)
        {
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd); var origin = Body.position; var set = r.W.Set;
            var plain = OnSnow(origin + side * 6f + fwd * 3f); var trod = OnSnow(origin - side * 6f + fwd * 3f); var hole = OnSnow(origin + fwd * 7f);
            for (int k = -1; k <= 1; k++) { yield return Walk(OnSnow(trod - fwd * 1.5f + side * 0.25f * k), 0.25f, 15f); yield return Walk(OnSnow(trod + fwd * 1.5f + side * 0.25f * k), 0.25f, 15f); }
            yield return Walk(OnSnow(origin - fwd * 2f), 0.4f, 30f);
            O.Snow.Field.Melt(hole.x, hole.z, 0.9f, 2f); yield return Ticks(3);
            var spots = new (string name, Vector3 at)[] { ("untouched", plain), ("trodden", trod), ("dug hole", OnSnow(hole)), ("hole rim", OnSnow(hole + side * 0.85f)) };
            var kinds = new (string kind, float cm, float len)[] { ("twig", 1f, 0.5f), ("stick", 2f, 0.7f), ("branch", 4f, 1f), ("log", 11f, 0.45f) };
            int smothered = 0, onSnow = 0;
            foreach (var sp in spots)
            {
                var laid = new List<WoodPiece>(); int k = 0;
                foreach (var kd in kinds) { var at = sp.at + fwd * (0.35f * k - 0.5f); var p = r.W.MakeOf(kd.kind, kd.cm, kd.len, 0f, at - side * kd.len * 0.5f, at + side * kd.len * 0.5f); r.W.Pieces.Add(p); r.PlaceAt(p, at, side); laid.Add(p); k++; }
                yield return Ticks(60);
                string row = "";
                foreach (var p in laid)
                {
                    int m = p.S.Length / 2; var g = p.S[m]; float rs = WoodFire.SegR(p, m), surf = r.W.Snow.SurfaceAt(new Vector2(g.At.x, g.At.z));
                    float gapMm = (g.At.y - rs - surf) * 1000f, oldCover = Mathf.Clamp01((surf - (g.At.y - rs)) / (2f * rs));
                    row += $" {p.Kind} {p.Cm:0} cm: bottom {gapMm:+0;-0} mm vs the surface, cover old {oldCover:0.00} new {g.Cover:0.00}{(g.Buried ? " BURIED" : "")} |";
                    if (sp.name != "dug hole") { onSnow++; if (g.Cover >= set.coverOutShare || g.Buried) smothered++; }
                }
                Log($"18c cover on {sp.name}:{row}");
                foreach (var p in laid) r.W.Pieces.Remove(p);
            }
            SmotherCheck(smothered == 0, $"18c wood put down on snow (untouched, trodden, a hole's rim) is not smothered: {smothered} of {onSnow} at cover >= {set.coverOutShare:0.0} or buried");
        }

        static IEnumerator CharStills(WoodFireRig r)
        {
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
            var mid = Body.position + fwd * 2.4f; var made = new List<WoodPiece>();
            string[] kinds = { "stick", "branch", "log" };
            for (int k = 0; k < kinds.Length; k++)
                for (int c = 0; c < 2; c++)
                {
                    float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == kinds[k]) len = x.len;
                    var at = mid + side * ((k - 1) * 1.25f - 0.4f) + fwd * (c == 0 ? -0.3f : 0.3f); at.y = Surf(at);
                    var p = r.W.Make(kinds[k], 0.4f, at, at + side * len); r.W.Pieces.Add(p); r.PlaceAt(p, at, side);
                    if (c == 1) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.Charred = true; s.Heat = 0f; s.S = SegState.Cold; p.S[i] = s; }
                    made.Add(p);
                }
            foreach (var p in made) Log($"char still: {p.Kind} wet {p.Wet:P0}: \"{p.Kind}, {WoodFireRig.State(p)}\"");
            var ds = O.DaySettings.clock;
            foreach (var (tag, t) in new[] { ("day", DayClock.DayS(ds) * 0.3f), ("night", DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f) })
            {
                for (int f = 0; f < 20; f++) { O.Clock.Set(t); yield return Ticks(1); }
                yield return AimPiece(made[3], 1f); O.Clock.Set(t); string aimed = r.Aimed != null ? r.Aimed.Kind + ", " + WoodFireRig.State(r.Aimed) : "nothing";
                // the body hidden (it stood in front of them); the camera move below is overridden by the follow camera, so the still is the player's own view
                var fc = O.Valley.Camera; var cam = fc.Cam.transform; fc.enabled = false;
                var hid = new List<Renderer>(); foreach (var x in Body.GetComponentsInChildren<Renderer>()) if (x.enabled) { x.enabled = false; hid.Add(x); }
                var look = mid + side * 0.1f; cam.position = look - fwd * 1.3f + Vector3.up * 2.3f; cam.rotation = Quaternion.LookRotation(look - cam.position, Vector3.up);
                yield return Ticks(3); O.Clock.Set(t);
                yield return Shot($"18d_charred_{tag}", $"near row wet unburnt, far row wet charred (left to right stick, branch, log); aimed earlier: {aimed}");
                foreach (var x in hid) x.enabled = true; fc.enabled = true; yield return Ticks(2);
            }
        }

        static IEnumerator RelightLeg(WoodFireRig r, string wx)
        {
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var at = Body.position + fwd * 2.2f;
            yield return QuenchLeg(r, 15f);
            if (wx != "calm") O.Snow.SetWeatherNow(WeatherKind.Snowfall);
            Log($"18c [{wx}] weather now: wind {O.Snow.Weather.WindMs:0.0} m/s, snowfall {O.Snow.Weather.FallCmPerHour:0.0} cm/h, air {O.Snow.Weather.AirC:0} C");
            at.y = Surf(at);
            var mine = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (!p.Held && Vector2.Distance(Xz(p.Mid), Xz(at)) < 1.3f) mine.Add(p);
            float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == "stick") len = x.len;
            var st = r.W.Make("stick", 0.1f, at, at + Vector3.forward * len); r.W.Pieces.Add(st); r.PlaceAt(st, at, Quaternion.Euler(0f, 60f, 0f) * Vector3.forward); mine.Add(st);
            // a match lights only tinder: a dry twig under the stick, lit by the match (the stick catches from it)
            float tl = 0.3f; foreach (var x in WoodFire.Kinds) if (x.kind == "twig") tl = x.len;
            var tw = r.W.Make("twig", 0.1f, at, at + Vector3.forward * tl); r.W.Pieces.Add(tw); r.PlaceAt(tw, at, Quaternion.Euler(0f, 30f, 0f) * Vector3.forward); mine.Add(tw);
            var lit = r.W.Light(tw, tw.Mid, true);
            Log($"18c relight: {lit}; {mine.Count} pieces | {Segs(mine)} | wet {WaterShare(mine):P0} | {SnowOn(r, mine, at)}");
            float t0 = r.SceneS, next = 0f; bool was = false; float onAt = 0f; int bursts = 0; Time.captureDeltaTime = 1f / 30f;
            // where the pit's snow (within 1.6 m) comes and goes, m3: the fire's melt (WoodFire.MeltedKg / its snow density), the
            // drift steps (falling snow + wind carry + slope slides past repose, all in the drift step) and anything else
            float vol = PitVol(at, 1.6f), melted = r.W.MeltedKg, inMelt = 0f, inDrift = 0f, inOther = 0f, mark = 0f; int steps = O.Snow.StepsDone;
            float sMelt = 0f, sDrift = 0f, sOther = 0f;
            while (r.SceneS < t0 + 300f)
            {
                yield return Ticks(1); float t = r.SceneS - t0; var q = r.Quench; float hs = q ? q.Strength : 0f; bool on = hs > 0.01f;
                float v = PitVol(at, 1.6f), dv = v - vol, m = (r.W.MeltedKg - melted) / r.W.Set.snowRho; vol = v; melted = r.W.MeltedKg;
                inMelt -= m; float rest = dv + m;
                if (O.Snow.StepsDone != steps) { inDrift += rest; steps = O.Snow.StepsDone; } else inOther += rest;
                if (on != was) { if (on) { bursts++; onAt = t; Log($"18c [{wx}] +{t:0.0} s HISS ON (burst {bursts}) | {Detail(r, mine)} | {Pit(at)}"); } else Log($"18c [{wx}] +{t:0.0} s hiss off after {t - onAt:0.0} s | {Detail(r, mine)} | {Pit(at)}"); was = on; }
                if (t >= next)
                {
                    float span = Mathf.Max(0.1f, t - mark);
                    Log($"18c [{wx}] +{t:0} s hiss {hs:0.00}/{(q ? q.Spots : 0)} | {Detail(r, mine)} | {Pit(at)} | pit snow l/s: melt {(inMelt - sMelt) * 1000f / span:+0.0;-0.0}, drift step {(inDrift - sDrift) * 1000f / span:+0.0;-0.0}, other {(inOther - sOther) * 1000f / span:+0.0;-0.0}");
                    sMelt = inMelt; sDrift = inDrift; sOther = inOther; mark = t; next += 5f;
                }
            }
            Log($"18c [{wx}] done: {bursts} hiss bursts in 300 s after the relight; pit snow in 300 s: melt {inMelt * 1000f:0} l, drift steps {inDrift * 1000f:+0;-0} l, other {inOther * 1000f:+0;-0} l");
        }
        static float PitVol(Vector3 at, float rad)
        {
            var d = O.Snow.Field.Data; d.Nearest(at.x - rad, at.z - rad, out int i0, out int j0); d.Nearest(at.x + rad, at.z + rad, out int i1, out int j1); float v = 0f;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { var q = d.PointAt(i, j); if (Vector2.Distance(Xz(q), Xz(at)) <= rad) v += d.SnowAt(i, j); }
            return v * d.Cell * d.Cell;
        }
        // the pit: snow depth at the middle, the mean depth on rings 0.5 / 1.0 / 1.5 m out, and its radius (where the depth first
        // reaches half of the 1.5 m ring's)
        static string Pit(Vector3 at)
        {
            var g = O.Snow.Field.Data;
            float At(float x, float z) { g.Nearest(x, z, out int i, out int j); return g.SnowAt(i, j); }
            float D(float rad) { if (rad < 0.01f) return At(at.x, at.z); float s = 0f; for (int k = 0; k < 16; k++) { float a = k * Mathf.PI / 8f; s += At(at.x + Mathf.Cos(a) * rad, at.z + Mathf.Sin(a) * rad); } return s / 16f; }
            float rim = D(1.5f), radius = 1.5f; for (float x = 0f; x <= 1.5f; x += 0.1f) if (D(x) >= rim * 0.5f) { radius = x; break; }
            return $"pit snow mid {D(0f) * 100f:0} / 0.5 m {D(0.5f) * 100f:0} / 1 m {D(1f) * 100f:0} / 1.5 m {rim * 100f:0} cm, radius {radius:0.0} m";
        }
        // the hot or quenched segments: burning/ember counts, cover (max, mean), quench max, wet mean, kW, how far under the snow top
        // the wood's middle lies (mean), and the snow at the middle
        static string Detail(WoodFireRig r, List<WoodPiece> ps)
        {
            int b = 0, e = 0, n = 0, qn = 0; float cMax = 0f, cSum = 0f, qMax = 0f, wet = 0f, kw = 0f, under = 0f;
            foreach (var p in ps)
            {
                if (!r.W.Pieces.Contains(p)) continue;
                foreach (var s in p.S)
                {
                    if (s.S == SegState.Ash) continue; kw += s.Kw; if (s.Quench > 0f) qn++;
                    if (s.S != SegState.Burning && s.S != SegState.Ember && s.Quench <= 0f) continue;
                    if (s.S == SegState.Burning) b++; else if (s.S == SegState.Ember) e++;
                    n++; cMax = Mathf.Max(cMax, s.Cover); cSum += s.Cover; qMax = Mathf.Max(qMax, s.Quench); wet += s.Wet;
                    under += O.Snow.Field.Data.SurfaceHeight(s.At.x, s.At.z) - s.At.y;
                }
            }
            return n == 0 ? $"no hot wood, {kw:0.0} kW" : $"burn {b} ember {e} | cover max {cMax:0.00} mean {cSum / n:0.00} | quench max {qMax:0.00} on {qn} | wet {wet / n:P0} | {kw:0.0} kW | snow top - wood {under / n * 100f:0} cm";
        }

        // ---------------- 18a: the mound ----------------
        struct Mound { public float Steep, Peak, PrintSteep, VolIn, Moved; }
        static IEnumerator MoundLeg(WoodFireRig r)
        {
            var sh = O.Dig.Settings.shovel; var prints = O.Move ? O.Move.Prints : null;
            if (!prints) { Log("STUCK 18a: no footprint layer in the scene"); yield break; }
            bool soft0 = sh.softLanding; float fill0 = sh.fillPrints, rim0 = prints.RimSlope;
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
            var origin = Body.position; var res = new Dictionary<string, Mound>(); int n = 0;
            foreach (bool newRules in new[] { false, true })
                foreach (bool trod in new[] { true, false })
                {
                    sh.softLanding = newRules; sh.fillPrints = newRules ? fill0 : 0f; prints.RimSlope = newRules ? (rim0 > 0f ? rim0 : 1.2f) : 0f;
                    string tag = $"{(newRules ? "new" : "old")}_{(trod ? "trodden" : "plain")}";
                    var T = OnSnow(origin + side * (n == 1 ? -9f : 9f + 8f * Mathf.Max(0, n - 1)) + fwd * 1.5f); n++; // +9, -9, +17, +25 m
                    Mound m = default; yield return OneMound(r, T, fwd, side, trod, tag, x => m = x); res[tag] = m;
                }
            sh.softLanding = soft0; sh.fillPrints = fill0; prints.RimSlope = rim0;
            if (res.Count < 4) yield break;
            var ot = res["old_trodden"]; var op = res["old_plain"]; var nt = res["new_trodden"]; var np = res["new_plain"];
            Log($"18a old: prints alone steepest {ot.PrintSteep:0.00}; 6 loads trodden steepest {ot.Steep:0.00} peak {ot.Peak:0.00} m | plain steepest {op.Steep:0.00} peak {op.Peak:0.00} m");
            Log($"18a new: prints alone steepest {nt.PrintSteep:0.00}; 6 loads trodden steepest {nt.Steep:0.00} peak {nt.Peak:0.00} m | plain steepest {np.Steep:0.00} peak {np.Peak:0.00} m");
            SmotherCheck(nt.PrintSteep < ot.PrintSteep, $"18a footprint edges softer: steepest {ot.PrintSteep:0.00} -> {nt.PrintSteep:0.00}");
            SmotherCheck(nt.Steep <= np.Steep * 1.25f + 0.1f, $"18a 6 loads on trodden snow no steeper than the plain mound: {nt.Steep:0.00} vs {np.Steep:0.00} (+25% +0.1)");
            SmotherCheck(nt.Peak <= np.Peak + 0.03f, $"18a 6 loads on trodden snow no taller than the plain mound: {nt.Peak:0.00} vs {np.Peak:0.00} m (+3 cm)");
            SmotherCheck(nt.Steep < ot.Steep, $"18a trodden mound softer than the old rules: steepest {ot.Steep:0.00} -> {nt.Steep:0.00}");
            // Lead 12-13: a mound, not a slump: about 1.2-1.5 m tall, steepest about 2.0-2.5 (no knife edges)
            SmotherCheck(nt.Peak >= 1.1f && nt.Peak <= 1.6f, $"18a 6 loads on trodden snow make a mound ~1.2-1.5 m tall: {nt.Peak:0.00} m (old {ot.Peak:0.00})");
            SmotherCheck(nt.Steep >= 1.5f && nt.Steep <= 2.6f, $"18a its steepest step ~2.0-2.5 (no slump, no knife edge): {nt.Steep:0.00} (old {ot.Steep:0.00})");
            foreach (var kv in res) SmotherCheck(Mathf.Abs(kv.Value.VolIn) <= 0.002f + 0.005f * kv.Value.Moved, $"18a {kv.Key}: snow volume kept: {kv.Value.VolIn * 1000f:+0.0;-0.0} l change over {kv.Value.Moved:0.000} m3 moved");
        }

        static IEnumerator OneMound(WoodFireRig r, Vector3 T, Vector3 fwd, Vector3 side, bool trod, string tag, System.Action<Mound> done)
        {
            var dig = O.Dig; var prints = O.Move.Prints; var m = new Mound();
            ResetSnow(O.Snow.Field, T, 7f, 0.5f); yield return Ticks(3);
            var stand = OnSnow(T - fwd * 2.4f); yield return Walk(stand + fwd * 0f, 0.3f, 30f);
            float baseTop = prints.TopHeight(T.x, T.z);
            if (trod)
            {
                // three passes across the patch along the throw line, the middle one twice
                foreach (float o in new[] { -0.35f, 0f, 0.35f, 0f })
                {
                    yield return Walk(OnSnow(T - fwd * 1.3f + side * o), 0.25f, 15f);
                    yield return Walk(OnSnow(T + fwd * 1.3f + side * o), 0.25f, 15f);
                }
                yield return Walk(stand, 0.3f, 30f);
            }
            m.PrintSteep = Measure(prints, T, baseTop, out _);
            float vol0 = Volume(T, 7f), moved0 = dig.SnowMoved;
            yield return Tap(Key.Digit1); if (dig.Tool.ToString() != "Shovel") Log($"STUCK 18a key 1: tool {dig.Tool}");
            for (int k = 0; k < 6; k++)
            {
                var from = stand - fwd * (1.0f + (k / 3) * 1.3f) + side * (((k % 3) - 1) * 1.3f); // six fresh spots 1.3 m apart (a big scoop is 1.2 m wide)
                float load = 0f; string how = ""; yield return Load(from, T, (l, h) => { load = l; how = h; });
                if (load <= 0.005f) Log($"STUCK 18a {tag} load {k + 1}: nothing on the blade ({how})");
                var lp = dig.LastPlan != null ? dig.LastPlan.PileAt - Xz(T) : Vector2.zero; Log($"18a {tag} load {k + 1}: {load:0.00} m3 landed {Vector2.Dot(lp, Xz(fwd)):+0.00;-0.00} m fwd {Vector2.Dot(lp, Xz(side)):+0.00;-0.00} m side of the target");
            }
            yield return Ticks(10);
            m.Moved = dig.SnowMoved - moved0; m.VolIn = Volume(T, 7f) - vol0;
            m.Steep = Measure(prints, T, baseTop, out m.Peak);
            Log($"18a {tag}: prints alone steepest {m.PrintSteep:0.00}; after 6 loads ({m.Moved:0.000} m3) steepest {m.Steep:0.00}, peak {m.Peak:0.00} m over the untouched top; prints filled {dig.PrintsFilled}");
            AimStep(T + Vector3.up * 0.2f, 6f); yield return Ticks(6);
            if (tag.EndsWith("trodden")) yield return Shot($"18_mound_{tag}", $"6 loads on trodden snow, {(tag.StartsWith("new") ? "NEW soft rules" : "OLD rules")}");
            done(m);
        }
        // the drawn snow top within 1.3 m of T on a 0.1 m lattice: the steepest step between neighbours (rise over run), and the peak
        static float Measure(SnowPrints p, Vector3 T, float baseTop, out float peak)
        {
            const float h = 0.1f; const int N = 13; float steep = 0f; peak = -9f; var top = new float[2 * N + 1, 2 * N + 1];
            for (int a = -N; a <= N; a++) for (int b = -N; b <= N; b++) { top[a + N, b + N] = p.TopHeight(T.x + a * h, T.z + b * h); peak = Mathf.Max(peak, top[a + N, b + N] - baseTop); }
            Vector2 wa = default, wb = default;
            for (int a = 0; a < 2 * N; a++) for (int b = 0; b < 2 * N; b++)
            {
                float s1 = Mathf.Abs(top[a + 1, b] - top[a, b]) / h, s2 = Mathf.Abs(top[a, b + 1] - top[a, b]) / h;
                if (s1 > steep) { steep = s1; wa = new Vector2(a - N, b - N) * h; wb = new Vector2(a + 1 - N, b - N) * h; }
                if (s2 > steep) { steep = s2; wa = new Vector2(a - N, b - N) * h; wb = new Vector2(a - N, b + 1 - N) * h; }
            }
            string Pt(Vector2 o) { float x = T.x + o.x, z = T.z + o.y; var d = p.Data; d.Nearest(x, z, out int i, out int j); return $"({o.x:+0.0;-0.0},{o.y:+0.0;-0.0}) top {p.TopHeight(x, z) - baseTop:0.00} surf {d.SurfaceHeight(x, z) - baseTop:0.00} untouched {p.UntouchedTop(x, z) - baseTop:0.00} press {p.PressDepth(x, z):0.00} hidden {p.IsHidden(i, j)} packed {d.PressedAt(i, j):0.00}"; }
            Log($"18a steepest at {Pt(wa)} | {Pt(wb)}");
            return steep;
        }
        static float Volume(Vector3 at, float rad)
        {
            var d = O.Snow.Field.Data; d.Nearest(at.x - rad, at.z - rad, out int i0, out int j0); d.Nearest(at.x + rad, at.z + rad, out int i1, out int j1); double v = 0;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { var q = d.PointAt(i, j); if (Vector2.Distance(Xz(q), Xz(at)) <= rad) v += d.SnowAt(i, j); }
            return (float)(v * d.Cell * d.Cell);
        }

        // ---------------- 18b: the quench ----------------
        static float KwOf(List<WoodPiece> ps, WoodFireRig r) { float k = 0f; foreach (var p in ps) if (r.W.Pieces.Contains(p)) foreach (var s in p.S) k += s.Kw; return k; }
        static bool AllUnder(List<WoodPiece> ps, out float qMin, out float qMax)
        {
            qMin = 1f; qMax = 0f; bool any = false;
            foreach (var p in ps) foreach (var s in p.S) { if (s.S != SegState.Burning && s.S != SegState.Ember && s.Quench <= 0f) continue; any = true; qMin = Mathf.Min(qMin, s.Quench); qMax = Mathf.Max(qMax, s.Quench); }
            return any && qMin > 0f;
        }
        static string Segs(List<WoodPiece> ps) { int b = 0, e = 0, c = 0; float q = 0f; int n = 0; foreach (var p in ps) foreach (var s in p.S) { if (s.S == SegState.Burning) b++; else if (s.S == SegState.Ember) e++; else if (s.S == SegState.Cold) c++; q += s.Quench; n++; } return $"{b} burning, {e} ember, {c} cold, quench mean {(n > 0 ? q / n : 0f):0.00}"; }
        static float Seen(WoodFireRig r, Vector3 at) { float v = 1f, best = 9f; foreach (var g in r.W.Groups) { if (g.Held) continue; float d = Vector2.Distance(Xz(g.At), Xz(at)); if (d < 1.2f && d < best) { best = d; v = WoodFlames.Visible(r.W, g); } } return best < 9f ? v : 0f; }

        static IEnumerator QuenchLeg(WoodFireRig r, float holdS)
        {
            string tag = $"18b_{holdS:0}s"; var dig = O.Dig;
            r.Setup(); yield return Ticks(10); Wind(0f);
            r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
            var at = Body.position + fwd * 2.2f; var ctrlAt = at + side * 6f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); ResetSnow(O.Snow.Field, ctrlAt, 2f, 0.3f); yield return Ticks(3);
            at.y = Surf(at); ctrlAt.y = Surf(ctrlAt); var mine = BuildFire(r, at, "campfire"); var ctrl = BuildFire(r, ctrlAt, "campfire");
            Time.captureDeltaTime = 0.2f; float till = r.SceneS + 40f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
            Log($"{tag} before: mine {KwOf(mine, r):0.0} kW, control {KwOf(ctrl, r):0.0} kW | {Segs(mine)} | {SnowOn(r, mine, at)}");
            yield return Tap(Key.Digit1); if (dig.Tool.ToString() != "Shovel") Log($"STUCK {tag} key 1: tool {dig.Tool}");
            int loads = 0; float qMin = 0f, qMax = 0f, t0 = -1f;
            for (int k = 0; k < 16 && t0 < 0f; k++)
            {
                var sc = at - fwd * 1.6f + side * (((k % 5) - 2) * 0.55f) - fwd * ((k / 5) * 0.5f) + side * 1.6f * ((k / 5) % 2 == 0 ? 1f : -1f);
                float load = 0f; string how = ""; yield return Load(sc, at, (l, h) => { load = l; how = h; }); loads++;
                if (AllUnder(mine, out qMin, out qMax)) t0 = r.SceneS;
                Log($"{tag} load {loads}: {load:0.00} m3 ({how}); {SnowOn(r, mine, at)} | {Segs(mine)}");
            }
            if (t0 < 0f) { Log($"STUCK {tag}: the fire was not buried in {loads} loads"); yield break; }
            float seen0 = Seen(r, at);
            Log($"{tag}: all hot wood under the snow after {loads} loads; quench already {qMin:0.00}..{qMax:0.00} (loads land over ~3 s each); glow seen {seen0:P0}, flames {Flames(mine)}");
            SmotherCheck(Flames(mine) == 0 && seen0 <= 0.15f, $"{tag} buried: no flame, the glow at most 15% (only what is not fully buried shows, by its share): flames {Flames(mine)}, glow seen {seen0:P0}");
            // hold the buried fire holdS seconds, looking at it; 15 s case: stills and readings at 0 / 5 / 10 s
            if (holdS > 10f) Plan("18_quench", "quench under the snow", t0, 0f, 5f, 10f);
            var marks = new List<float> { 0f, 5f, 10f }; Time.captureDeltaTime = 1f / 30f;
            while (r.SceneS < t0 + holdS || armed != null || still != null)
            {
                AimStep(OnSnow(at) + Vector3.up * 0.3f, 2f); yield return Ticks(1);
                if (marks.Count > 0 && r.SceneS >= t0 + marks[0])
                {
                    var q = r.Quench; Log($"{tag} +{marks[0]:0} s: steam/hiss {(q ? q.Strength : 0f):0.00} at {(q ? q.Spots : 0)} spots | {Segs(mine)} | glow seen {Seen(r, at):P0}"); marks.RemoveAt(0);
                }
            }
            AllUnder(mine, out qMin, out qMax);
            DigOut(mine, at); yield return Ticks(3);
            Log($"{tag}: dug out at {r.SceneS - t0:0.0} s buried: {SnowOn(r, mine, at)} | {Segs(mine)} | wet {WaterShare(mine):P0}");
            float kw30 = 0f, ck30 = 0f; Time.captureDeltaTime = 0.2f; till = r.SceneS + 60f;
            float kw10 = 0f, ck10 = 0f; while (r.SceneS < till) { yield return Ticks(1); if (kw10 == 0f && r.SceneS >= till - 50f) { kw10 = KwOf(mine, r); ck10 = KwOf(ctrl, r); } if (kw30 == 0f && r.SceneS >= till - 30f) { kw30 = KwOf(mine, r); ck30 = KwOf(ctrl, r); } }
            Time.captureDeltaTime = 1f / 30f;
            Log($"{tag} +10 s: mine {kw10:0.0} kW, control {ck10:0.0} kW; +30 s: mine {kw30:0.0} kW, control {ck30:0.0} kW; +60 s: mine {KwOf(mine, r):0.0} kW, control {KwOf(ctrl, r):0.0} kW | {Segs(mine)} | flames {Flames(mine)} | wet {WaterShare(mine):P0} vs control {WaterShare(ctrl):P0}");
            if (holdS < 10f)
            {
                SmotherCheck(HotOf(mine, r), $"{tag}: dug out after {holdS:0} s it lives ({(Flames(mine) > 0 ? "burning again" : "glowing")})");
                SmotherCheck(kw10 < ck10, $"{tag}: weaker than the control 10 s after ({kw10:0.0} vs {ck10:0.0} kW; it dries and grows back)");
            }
            else
            {
                SmotherCheck(!HotOf(mine, r), $"{tag}: dug out after {holdS:0} s it stays out");
                SmotherCheck(WaterShare(mine) >= 0.35f, $"{tag}: the wood is wet ({WaterShare(mine):P0}, a match fails from 35%)");
            }
        }
        // the gate's fast dig-out: every grid point within 1.1 m is cleared to the bare ground (as if shovelled off; the wood settles)
        static void DigOut(List<WoodPiece> ps, Vector3 at)
        {
            var d = O.Snow.Field.Data; const float rad = 1.1f; d.Nearest(at.x - rad, at.z - rad, out int i0, out int j0); d.Nearest(at.x + rad, at.z + rad, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var q = d.PointAt(i, j); if (Vector2.Distance(Xz(q), Xz(at)) > rad) continue;
                if (d.SnowAt(i, j) > 0f) d.SetSnow(i, j, 0f, 0f);
            }
            d.MarkSnowChanged(i0, j0, i1, j1);
        }
    }
}
