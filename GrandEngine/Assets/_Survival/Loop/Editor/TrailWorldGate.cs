using System.Collections;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // FOOT-PRINTS-1 (Coder 5): in the crash world he walks the same 30 m line four times by real keys. Red if no print is pressed, if the loose
    // snow on the line does not fall from pass to pass until none is left, or if pass 3 is not faster than pass 1. Then the ground leaves and
    // comes back, and a save is loaded: the prints and the packed path must read the same. One still after pass 1 and one after pass 4, same camera.
    // Windowed:  -executeMethod GE.Survival.Loop.EditorTools.LoopTools.TrailWorldGate
    public static partial class LoopTools
    {
        public static void TrailWorldGate() => GateGo(TrailWorldRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });

        const float TrailM = 30f;
        // a line to walk: nothing in the way for its whole length, no step steeper than 1 in 4, snow to press on every metre
        static bool TrailLine(WorldPlayer wp, MoveBody body, Vector3 a, Vector3 d, out float least)
        {
            least = 99f; var g = wp.T.Ground; a.y = g.SurfaceHeight(a.x, a.z);
            for (float m = -1f; m <= TrailM + 1f; m += 1f)
            {
                var p = a + d * m; var q = p + d; float y = g.SurfaceHeight(p.x, p.z), y1 = g.SurfaceHeight(q.x, q.z);
                if (Mathf.Abs(y1 - y) > 0.25f) return false;
                if (Physics.CheckSphere(new Vector3(p.x, y + 1.3f, p.z), 0.7f, ~0, QueryTriggerInteraction.Ignore)) return false;
                least = Mathf.Min(least, body.Pack.LooseDepth(p.x, p.z));
            }
            return least > 0.12f;
        }

        static IEnumerator TrailWorldRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || !wp.Rig.Mix) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var mix = rig.Mix; var pl = rig.Player.transform; var cam = rig.Cam; var one = Object.FindAnyObjectByType<OneRig>();
            KeepAlive();
            yield return BlackLifts();
            if (!lifted) yield break;
            Time.captureFramerate = 30; yield return Seconds(6f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var body = rig.Player.GetComponent<MoveBody>(); var feet = WorldFeet.I;
            Check(feet && body && body.Pack != null && body.Prints && body.Prints.Data != null, $"0: the feet, the mover's packing and its fine snow layer are there (feet {(bool)feet}, body {(bool)body}, pack {body && body.Pack != null}, layer {body && body.Prints})");
            if (!feet || !body || body.Pack == null || !body.Prints) { GateInput.End(); SleeperStart.Set(false); Done(); yield break; }
            var pr = body.Prints; var ps = body.Settings.pack;
            Debug.Log($"LOOPC FOOT-PRINTS-1 in the crash world. The scene asks the feet for the track: {body.FootPrintsOnly}. Packing as the old body had it (MoveSettings.pack, unchanged): one pass presses {ps.passShare * 100f:0}% of the loose snow that is left, to {ps.density * 100f:0}% of its thickness; the same walker presses a point again only {ps.passGap:0} s later. The walk reads the snow under his feet: {body.Settings.ground.footprintRead}");

            // the line: from where he woke, the nearest start and way that are open, level and snowy for 30 m
            Vector3 home = pl.position, A = home, dir = Vector3.forward; bool got = false; float snow0 = 0f;
            for (int ring = 0; ring <= 8 && !got; ring++) for (int k = 0; k < (ring == 0 ? 1 : 12) && !got; k++)
            {
                var c = home + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (ring * 12f);
                for (int i = 0; i < 16 && !got; i++) { var d = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward; if (TrailLine(wp, body, c, d, out snow0)) { A = c; dir = d; got = true; } }
            }
            Check(got, $"0: a 30 m line to walk was found near the crash (open, no step over 25 cm a metre, at least 12 cm of loose snow on every metre; the least on it {snow0 * 100f:0} cm)");
            if (!got) { GateInput.End(); SleeperStart.Set(false); Done(); yield break; }
            var B = A + dir * TrailM; float yawAB = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; var right = Vector3.Cross(Vector3.up, dir);
            one.Move.Place(new Vector3(A.x, wp.T.Ground.SurfaceHeight(A.x, A.z), A.z), yawAB); cam.ResetView(yawAB); yield return Seconds(1.5f);
            // TRAIL-PACK owed points: the line's slope said, and a run with the feet taken out (TRAIL_NO_FEET=1), which must go red
            float hA = wp.T.Ground.SurfaceHeight(A.x, A.z), hB = wp.T.Ground.SurfaceHeight(B.x, B.z), hMin = float.MaxValue, hMax = float.MinValue;
            for (float m = 0f; m <= TrailM; m += 1f) { var q = A + dir * m; float h = wp.T.Ground.SurfaceHeight(q.x, q.z); hMin = Mathf.Min(hMin, h); hMax = Mathf.Max(hMax, h); }
            Debug.Log($"LOOPC   the line's slope: its far end is {Mathf.Abs(hB - hA) * 100f:0} cm {(hB >= hA ? "higher" : "lower")} than its start ({Mathf.Atan2(hB - hA, TrailM) * Mathf.Rad2Deg:0.0} deg; passes 1 and 3 go toward the far end, 2 and 4 come back); highest to lowest metre on it {(hMax - hMin) * 100f:0} cm");
            bool noFeet = System.Environment.GetEnvironmentVariable("TRAIL_NO_FEET") == "1";
            if (noFeet) { feet.enabled = false; Debug.Log("LOOPC   TRAIL_NO_FEET=1: the feet are switched off for this run. It must end red (no print pressed, his trail not easier)."); }
            Debug.Log($"LOOPC   the line: from ({A.x:0}, {A.z:0}) {TrailM:0} m toward {yawAB:0} deg, {Vector3.Distance(home, A):0} m from where he woke; rifle in his hands {wp.RifleOut}");

            // what is read after each pass, at fixed places on the line (every metre from 3 m to 27 m)
            float Loose() { float s = 0f; int n = 0; for (float m = 3f; m <= 27f; m += 1f) { var p = A + dir * m; s += body.Pack.LooseDepth(p.x, p.z); n++; } return s / n; }
            float Drop() { float s = 0f; int n = 0; for (float m = 3f; m <= 27f; m += 1f) { var p = A + dir * m; s += pr.UntouchedTop(p.x, p.z) - pr.Data.SurfaceHeight(p.x, p.z); n++; } return s / n; }
            // the trodden width: across the line at 5 places, the fine points pressed deeper than 1 cm
            float Width(out float deepest) { float s = 0f; deepest = 0f; int st = 0; for (float m = 5f; m <= 25f; m += 5f) { int c = 0; for (float u = -1.5f; u <= 1.5f; u += pr.Fine) { var p = A + dir * m + right * u; float dp = pr.PressDepth(p.x, p.z); if (dp > 0.01f) c++; deepest = Mathf.Max(deepest, dp); } s += c * pr.Fine; st++; } return s / st; }
            // a print as it is kept (SnowPrints.PressAt), and how many of the places read are a track's soft edge (kept, but not read as trail)
            float Raw(Vector3 p) => pr.PressAt(Mathf.RoundToInt((p.x - pr.Data.Origin.x) / pr.Fine), Mathf.RoundToInt((p.z - pr.Data.Origin.y) / pr.Fine));
            int Edges() { int c = 0; for (float m = 4f; m <= 26f; m += 2f) for (float u = -0.6f; u <= 0.6f; u += pr.Fine) { var p = A + dir * m + right * u; if (Raw(p) > 0.0005f && pr.PressDepth(p.x, p.z) <= 0f) c++; } return c; }
            string Marks() { var sb = new System.Text.StringBuilder(); for (float m = 4f; m <= 26f; m += 2f) for (float u = -0.6f; u <= 0.6f; u += pr.Fine) { var p = A + dir * m + right * u; sb.Append(Mathf.RoundToInt(Raw(p) * 1000f)).Append(','); } for (float m = 3f; m <= 27f; m += 1f) { var p = A + dir * m; sb.Append(Mathf.RoundToInt(body.Pack.PackedDepth(p.x, p.z) * 1000f)).Append(';'); } return sb.ToString(); }

            float loose0 = Loose(); float[] loose = new float[5], speed = new float[5], sunk = new float[5]; loose[0] = loose0;
            Debug.Log($"LOOPC   before the first pass: loose snow on the line {loose0 * 100f:0.0} cm (mean of 25 places), no print: trodden width {Width(out _) * 100f:0} cm");
            Vector3 camAt = A + dir * 11f + right * 3.5f + Vector3.up * 2.4f, lookAt = A + dir * 17f + Vector3.up * 0.1f;
            for (int pass = 1; pass <= 4; pass++)
            {
                var to = pass % 2 == 1 ? B : A; var from = pass % 2 == 1 ? A : B; int p0 = feet.Prints, l0 = feet.Lands, tr0 = feet.TracePresses;
                float tIn = -1f, tOut = -1f, sS = 0f, sL = 0f; int n = 0; float until = Time.time + 90f, aim = 0f; GateInput.Hold(Key.W, true);
                while (Time.time < until)
                {
                    var d = to - pl.position; d.y = 0f; float left = d.magnitude; if (left < 0.8f) break;
                    if (Time.time >= aim) { aim = Time.time + 0.25f; cam.ResetView(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }
                    float along = TrailM - left; // metres done on this pass
                    if (along >= 5f && tIn < 0f) tIn = Time.time; if (along >= 25f && tOut < 0f) tOut = Time.time;
                    if (along >= 5f && along < 25f) { sS += pr.UntouchedTop(pl.position.x, pl.position.z) - pl.position.y; sL += body.Loose; n++; }
                    yield return null;
                }
                GateInput.Hold(Key.W, false); bool done = Vector3.Distance(new Vector3(pl.position.x, 0f, pl.position.z), new Vector3(to.x, 0f, to.z)) < 1.5f && tOut > 0f;
                yield return Seconds(1.0f);
                speed[pass] = done ? 20f / (tOut - tIn) : 0f; loose[pass] = Loose(); sunk[pass] = n > 0 ? sS / n : 0f; float wd = Width(out float deep);
                Debug.Log($"LOOPC   pass {pass}: {(done ? "walked" : "DID NOT finish")} the line, the middle 20 m in {tOut - tIn:0.0} s = {speed[pass]:0.00} m/s; feet landed {feet.Lands - l0}, prints pressed {feet.Prints - p0}, trace pieces {feet.TracePresses - tr0}; loose snow on the line after it {loose[pass] * 100f:0.0} cm (the snow he walked through, as the walk read it: {(n > 0 ? sL / n * 100f : 0f):0.0} cm); his feet stood {sunk[pass] * 100f:0.0} cm under the untouched snow top; the snow top itself fell {Drop() * 100f:0.0} cm; trodden width {wd * 100f:0} cm, deepest print {deep * 100f:0.0} cm{(feet.Prints == p0 ? "; why no print: " + feet.LastWhy : "")}");
                Check(done, $"1: pass {pass}: he walked the whole line");
                bool floorNow = loose[pass - 1] < 0.01f; // under 1 cm of loose snow no print is pressed: that is the rule, not a fault (the Checker's note on 4d639d942)
                Check(feet.Prints - p0 > 0 || floorNow, $"1: pass {pass}: his feet pressed prints ({feet.Prints - p0} of {feet.Lands - l0} landings{(floorNow ? "; under 1 cm of loose snow was left before this pass, so none is asked" : "")})");
                if (pass == 1 || pass == 4)
                {
                    yield return Seconds(0.5f);
                    Shot("trail_world_after_pass_" + pass, camAt, lookAt, $"FOOT-PRINTS-1, the crash world: the same 30 m line after pass {pass} (same camera both times; after pass 1 he is the figure at the far end, after pass 4 he is behind the camera)"); yield return null;
                    cam.enabled = true;
                }
            }
            for (int pass = 1; pass <= 4; pass++)
            {
                bool floor = loose[pass - 1] < 0.01f;
                Check(floor || loose[pass] < loose[pass - 1] - 0.003f, $"2: pass {pass} packed the line further: loose snow {loose[pass - 1] * 100f:0.0} cm to {loose[pass] * 100f:0.0} cm{(floor ? " (the floor: none left to press)" : "")}");
            }
            Check(speed[3] > speed[1] + 0.02f, $"3: his own trail is easier: pass 3 at {speed[3]:0.00} m/s against pass 1 at {speed[1]:0.00} m/s (pass 2 {speed[2]:0.00}, pass 4 {speed[4]:0.00})");

            // the ground leaves and comes back
            // on Coder 3's tip a death starts the world again. Put far away he drops before the ground is there (a 52 m drop in two runs),
            // which killed him and ended the gate. The trail's lines are read by now, so the fall's hurt is taken out for the far trips only.
            MonoBehaviour fh = null; foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "FallHurt") fh = mb; /* by name: the Camp code is not in this assembly */ bool fhWas = fh; if (fh) Object.DestroyImmediate(fh);
            Debug.Log($"LOOPC   for the far trips the fall's hurt is switched off (it was there: {fhWas}); falls so far {body.Falls}");
            string m0 = Marks(); int e0 = Edges(); var back = pl.position; float yaw0 = rig.Player.Yaw;
            var away = back + dir * 900f; one.Move.Place(new Vector3(away.x, wp.T.Ground.SurfaceHeight(away.x, away.z), away.z), yaw0); yield return Seconds(4f);
            float gone = Vector3.Distance(pl.position, back); one.Move.Place(back, yaw0); yield return Seconds(4f);
            string m1 = Marks(); int diff = Differ(m0, m1); int e1 = Edges();
            Check(gone > 500f, $"4: he was put {gone:0} m away and back");
            Check(diff == 0, $"4: the ground left and came back: the prints and the packed path read the same ({diff} of {m0.Split(',', ';').Length - 1} readings differ{differWhat})");
            // LOAD-1 (Coder 2): red since the soft-edge mark is kept with its page. A soft edge is drawn but is not trail; one that comes back without its mark reads as trail
            Check(e0 > 0 && e1 == e0, $"4: a track's soft edge is still a soft edge when the ground comes back: {e0} of the 156 places read across the line before, {e1} after");
            // a save and a load (the world's own, OneRig F5 / F9), with the ground gone in between
            string path = System.IO.Path.Combine(Application.temporaryCachePath, "trail_world_gate.save"); string said = one.SaveDebug(path);
            one.Move.Place(new Vector3(away.x, wp.T.Ground.SurfaceHeight(away.x, away.z), away.z), yaw0); yield return Seconds(4f);
            string loaded = one.LoadDebug(path); yield return Seconds(4f);
            string m2 = Marks(); diff = Differ(m0, m2); int e2 = Edges();
            Check(e0 > 0 && e2 == e0, $"5: after the save and the load the soft edges are the same: {e0} before, {e2} after");
            Debug.Log($"LOOPC   \"{said}\", then \"{loaded}\": he stands {Vector3.Distance(pl.position, back):0.0} m from where he was saved, {Vector3.Distance(pl.position, home):0.0} m from where he woke (not a check: where a load puts him is the crash world's own rule)");
            Check(diff == 0, $"5: after the save and the load the prints and the packed path read the same ({diff} readings differ{differWhat})");
            Debug.Log($"LOOPC   falls counted in the whole run {body.Falls}, the last drop {body.LastDropM:0.0} m (not a check: the far trips drop him before the ground is there)");
            GateInput.End(); SleeperStart.Set(false); Done();
        }
        static string differWhat = "";
        static int Differ(string a, string b) { var x = a.Split(',', ';'); var y = b.Split(',', ';'); int n = Mathf.Abs(x.Length - y.Length); differWhat = ""; for (int i = 0; i < Mathf.Min(x.Length, y.Length); i++) if (x[i] != y[i]) { n++; if (n <= 6) differWhat += $" [{(i >= x.Length - 26 ? "packed" : "print")} {x[i]} -> {y[i]} mm]"; } return n; }
    }
}
