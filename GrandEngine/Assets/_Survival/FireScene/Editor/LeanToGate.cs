using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene.Build;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // LEAN-TO 1 gate (Coder 4, the Lead 12-13). Survival_Fire2 in Play, no keys (the build's own calls, the same ones F makes), stills +
    // results.txt. Checkpoint 1: the ghost placed; the order rule (the ridge before the posts refused); a short post and a thin post
    // refused (the slot stays open, the piece stays in the hands); two posts in (one trimmed: its off-cut on the ground); the ridge in
    // (trimmed); 3 s on: the three pieces have not moved; a post taken out: the ridge comes down at rest (no launch).
    //   Unity -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.LeanToGate.RunAndQuit -logFile Logs/leanto.log
    public static class LeanToGate
    {
        const string Dir = "../reports/playtest/2026-12-13_leanto/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, quit; static double t0; static int errors, fails;
        static readonly List<string> results = new List<string>(); static string still; static string firstError = "";
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        static WoodFireRig rig; static BuildRig build; static float day; static Vector3 camAt, camLook; static bool camOn;

        [MenuItem("Survival/LEAN-TO 1 gate")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LEANTO: stop Play first"); return; }
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.File.WriteAllText(Dir + "results.txt", $"LEAN-TO 1 gate {System.DateTime.Now:yyyy-MM-dd HH:mm}\n");
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "LeanTo 1280x720");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GE.Survival.Snow.GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { quit = true; Run(); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0]; } }
        static void Log(string s) { results.Add(s); Debug.Log("LEANTO " + s); try { System.IO.File.AppendAllText(Dir + "results.txt", s + "\n"); } catch (System.Exception) { } }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "NOT REACHED ") + what); if (!ok) fails++; }
        static void Done(string why)
        {
            SideCam(false); running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GE.Survival.Snow.GateRun.End();
            bool ok = errors == 0 && fails == 0 && why == "done";
            Log($"done ({why}), errors {errors}{(errors > 0 ? " (first: " + firstError + ")" : "")}, not reached {fails}");
            Debug.Log(ok ? "LEANTO PASSED" : "LEANTO FAILED");
            EditorApplication.isPlaying = false;
            if (quit) { quit = false; EditorApplication.delayCall += () => EditorApplication.Exit(ok ? 0 : 1); }
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static void Keep() { var o = O; if (o && o.Clock != null) o.Clock.Set(day); }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) { Keep(); yield return null; } }
        static IEnumerator Seconds(float s) { float till = rig.SceneS + s; Time.captureDeltaTime = 1f / 50f; while (rig.SceneS < till) { Keep(); yield return null; } }

        static void SideCam(bool on)
        {
            if (on == camOn) return; camOn = on;
            if (on) UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += AimCam; else UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= AimCam;
        }
        static void AimCam(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam) { if (cam == Camera.main) cam.transform.SetPositionAndRotation(camAt, Quaternion.LookRotation(camLook - camAt, Vector3.up)); }
        static IEnumerator Shot(string name) { still = name; while (still != null) { Keep(); yield return null; } }
        sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop()
            {
                var w = new WaitForEndOfFrame();
                while (true)
                {
                    yield return w; if (still == null) continue;
                    var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) continue;
                    System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.Destroy(shot); still = null;
                }
            }
        }

        // a piece into the hands (as if cut and hauled): thickness cm, length m
        static WoodPiece Give(float cm, float len)
        {
            var at = O.Valley.Player.transform.position + Vector3.up; var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, len, 0.12f, at, at + Vector3.forward * len);
            rig.W.Pieces.Add(p); p.Held = true; rig.Hands.Add(p); return p;
        }
        // the last piece in the hands put down out of the way
        static void Drop()
        {
            var p = rig.Hands[rig.Hands.Count - 1]; rig.Hands.RemoveAt(rig.Hands.Count - 1);
            var me = O.Valley.Player.transform; rig.PlaceAt(p, me.position - me.right * 1.5f + me.forward * 0.5f * rig.Hands.Count, me.forward);
        }
        // the wind behind the lean-to's back wall as the drifting snow sees it: the drift grid's shelter at three points across, 1 m
        // downwind of the wall's line (the wind that carries snow there = open wind x (1 - shelter)); and the body's felt shelter
        // (the cold's rays) at the middle one
        // the Lead 12-13: the felt shelter at 1 m and 2 m downwind, and 1 m upwind of the wall (the side the wind meets) for contrast;
        // wallCell: the wall's own drift cell is blocked
        struct LeeRead { public float shelter, windMs, felt, felt2, feltUp; public int cells; public bool wallCell; public override string ToString() => $"snow shelter {shelter:0.00}, snow wind {windMs:0.0} m/s, felt 1 m {felt:0.00}, 2 m {felt2:0.00}, upwind {feltUp:0.00}"; }
        static LeeRead Lee(LeanTo lt)
        {
            var snow = O.Snow; var f = snow.Field; var d = f.Drift; var g = f.Data; float sum = 0f; int n = 0;
            var tw = snow.WindToward; var down = new Vector3(tw.x, 0f, tw.y).normalized;
            foreach (float x in new[] { -0.8f, 0f, 0.8f })
            {
                var p = lt.WallCentre + lt.Across * x + down * 1.0f;
                int lx = Mathf.FloorToInt(((p.x - g.Origin.x) / g.Cell + 0.5f) / f.K), lz = Mathf.FloorToInt(((p.z - g.Origin.y) / g.Cell + 0.5f) / f.K);
                if (!f.InWindow(lx, lz)) continue; int k = d.Index(lx - f.WinX0, lz - f.WinZ0); if (d.Blocked[k]) continue; sum += d.Shelter[k]; n++;
            }
            float sh = n > 0 ? sum / n : 0f;
            float Felt(float m) { var q = lt.WallCentre + down * m; q.y = O.Valley.Ground.SurfaceHeight(q.x, q.z); return snow.ShelterAt(q, 1f); }
            var wc = lt.WallCentre; int wx = Mathf.FloorToInt(((wc.x - g.Origin.x) / g.Cell + 0.5f) / f.K), wz = Mathf.FloorToInt(((wc.z - g.Origin.y) / g.Cell + 0.5f) / f.K);
            bool wb = f.InWindow(wx, wz) && d.Blocked[d.Index(wx - f.WinX0, wz - f.WinZ0)];
            return new LeeRead { shelter = sh, windMs = snow.Weather.WindMs * (1f - sh), felt = Felt(1f), felt2 = Felt(2f), feltUp = Felt(-1f), cells = n, wallCell = wb };
        }
        static Slot SlotOf(LeanTo lt, SlotRole r, int n) { foreach (var s in lt.Slots) if (s.Role == r && n-- == 0) return s; return null; }
        static WoodPiece PieceIn(Slot s) => (build.Hands as WoodFireHands).Piece(s.Piece);

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); fails++; yield break; }
            rig.gameObject.AddComponent<Grabber>();
            day = DayClock.DayS(o.DaySettings.clock) * 0.3f;
            rig.Setup(); yield return Frames(5);
            build = rig.GetComponent<BuildRig>(); give = Time.realtimeSinceStartup + 10f;
            while ((!build || build.Hands == null || !build.Hands.Ready) && Time.realtimeSinceStartup < give) yield return null;
            if (!build || build.Hands == null) { Log("no BuildRig on the wood fire rig"); fails++; yield break; }
            rig.InputOn = false; yield return Frames(3);

            // the ghost: behind the player (away from the camp), its back away from the player
            var me = o.Valley.Player.transform; var fwd = me.forward; fwd.y = 0f; fwd.Normalize();
            // its back to the wind (as one builds it), so the back wall stands across the wind
            var tw0 = o.Snow.WindToward; var at = me.position - fwd * 3.2f; float yaw = Mathf.Atan2(-tw0.x, -tw0.y) * Mathf.Rad2Deg;
            build.PlaceGhost(at, yaw); yield return Frames(3);
            Log($"wind on the ghost while placing: {build.WindShown} streak rods (3 streaks, each with a two-rod head)");
            Expect(build.WindShown == 9, "while placing, the wind shows on the ground under the ghost");
            yield return Shot("00_placing_wind");
            build.PlaceGhost(at, yaw); var lt = build.PlacePreview(); yield return Frames(3);
            Expect(build.WindShown == 0, "placed: the wind streaks go");
            var side = Vector3.Cross(Vector3.up, lt.Back);
            camLook = lt.Origin + Vector3.up * 0.9f + lt.Back * 0.5f; camAt = lt.Origin - lt.Back * 3.6f + side * 2.2f + Vector3.up * 1.7f; SideCam(true);
            int rods0 = build.RodsShown;
            Log($"ghost placed at {lt.Origin}, back toward {yaw:0} deg: {lt.Slots.Count} slots (posts {lt.Count(SlotRole.Post)}, ridge {lt.Count(SlotRole.Ridge)}, poles {lt.Count(SlotRole.Pole)}, cover {lt.Count(SlotRole.Cover)}), rods shown {rods0}");
            Expect(lt.Slots.Count == 21 && rods0 == 21, "the ghost shows all 21 slots");
            yield return Shot("01_ghost_placed");
            // the Lead 12-13: the ghost at night and in a blizzard (it may vanish), one still each, then back to the day as it was
            {
                var ds = o.DaySettings.clock; float keepDay = day; var kind0 = o.Snow.Weather.Kind;
                day = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f; yield return Frames(20); yield return Shot("01b_ghost_night");
                day = keepDay; o.Snow.SetWeatherNow(WeatherKind.Blizzard); yield return Frames(40); yield return Shot("01c_ghost_blizzard");
                o.Snow.SetWeatherNow(kind0); yield return Frames(10);
            }

            Slot post0 = SlotOf(lt, SlotRole.Post, 0), post1 = SlotOf(lt, SlotRole.Post, 1), ridge = SlotOf(lt, SlotRole.Ridge, 0);
            // the order rule: the ridge before the posts
            Give(7f, 2.6f); bool rIn = build.TryFill(lt, ridge); var why0 = build.LastWhy; Drop();
            // a short post, a thin post
            Give(9f, 1.2f); bool sIn = build.TryFill(lt, post0); var why1 = build.LastWhy; bool stillHeld = rig.Hands.Count == 1; yield return Frames(2);
            yield return Shot("02_short_post_refused"); Drop();
            Give(5f, 1.6f); bool tIn = build.TryFill(lt, post0); var why2 = build.LastWhy; Drop();
            Log($"refused: the ridge before the posts {(!rIn ? why0.ToString() : "TAKEN")}; a 1.2 m post {(!sIn ? why1.ToString() : "TAKEN")} (still in the hands {stillHeld}); a 5 cm post {(!tIn ? why2.ToString() : "TAKEN")}; refusals {build.Refusals}");
            Expect(!rIn && why0 == LeanTo.Why.NotYet && !sIn && why1 == LeanTo.Why.TooShort && stillHeld && !tIn && why2 == LeanTo.Why.TooThin && post0.Open && ridge.Open,
                "the ridge waits for the posts; too short and too thin are refused, the slot stays open, the piece stays in the hands");

            // two posts: a 1.6 m one (trimmed to 1.4, a 0.2 m off-cut drops) and a 1.43 m one (in as it is)
            int n0 = rig.W.Pieces.Count; Give(9f, 1.6f); bool p0 = build.TryFill(lt, post0); var off = (build.Hands as WoodFireHands).LastOffCut;
            Give(10f, 1.43f); bool p1 = build.TryFill(lt, post1); var off1 = (build.Hands as WoodFireHands).LastOffCut;
            var a = PieceIn(post0); var b = PieceIn(post1);
            Log($"posts: in {p0} / {p1}; lengths {(a != null ? a.Len : -1):0.00} / {(b != null ? b.Len : -1):0.00} m; off-cut {(off != null ? $"{off.Len:0.00} m {off.Cm:0} cm on the ground (held {off.Held}, fixed {off.Fixed})" : "none")}, second {(off1 != null ? "made" : "none")}; fixed {a?.Fixed} / {b?.Fixed}; post tops {a?.B.y:0.00} / {b?.B.y:0.00}");
            Expect(p0 && p1 && a != null && Mathf.Abs(a.Len - 1.4f) < 0.005f && off != null && Mathf.Abs(off.Len - 0.2f) < 0.005f && !off.Held && !off.Fixed && off1 == null && a.Fixed && b.Fixed,
                "two posts in: the long one trimmed to 1.4 m, its 0.2 m off-cut on the ground as wood; the near-length one in as it is");
            yield return Frames(3); yield return Shot("03_two_posts");

            // the ridge: 2.6 m, trimmed to 2.4
            Give(7f, 2.6f); bool rr = build.TryFill(lt, ridge); var rp = PieceIn(ridge); var roff = (build.Hands as WoodFireHands).LastOffCut;
            yield return Frames(2);
            Log($"ridge: in {rr}, {(rp != null ? rp.Len : -1):0.00} m, off-cut {(roff != null ? roff.Len : -1):0.00} m; poles now offered {lt.Allowed(SlotOf(lt, SlotRole.Pole, 0))}; rods shown {build.RodsShown}");
            Expect(rr && rp != null && Mathf.Abs(rp.Len - 2.4f) < 0.005f && roff != null && Mathf.Abs(roff.Len - 0.2f) < 0.005f && lt.Allowed(SlotOf(lt, SlotRole.Pole, 0)) && build.RodsShown == 18,
                "the ridge in (trimmed to 2.4 m); the poles are offered next; 18 rods left");
            yield return Frames(3); yield return Shot("04_posts_and_ridge");
            camAt = lt.Origin - lt.Back * 2.6f - side * 2.6f + Vector3.up * 1.2f; yield return Frames(2); yield return Shot("05_posts_and_ridge_other_side");

            // 3 s on: the structure's pieces have not moved (held by rule), F would not take them (the crosshair skips them)
            var s0 = new[] { a.A, a.B, b.A, b.B, rp.A, rp.B }; yield return Seconds(3f);
            var s1 = new[] { a.A, a.B, b.A, b.B, rp.A, rp.B }; float moved = 0f; for (int k = 0; k < 6; k++) moved = Mathf.Max(moved, Vector3.Distance(s0[k], s1[k]));
            Log($"held by rule: the most any end moved in 3 s {moved * 1000f:0.0} mm; awake bodies {rig.Bodies.AwakeN}");
            Expect(moved < 0.001f, "the posts and the ridge stay where they were put");

            // the wind behind the back wall before the poles (2 s of drift steps first)
            yield return Seconds(2f); var lee0 = Lee(lt);
            // the poles: a 3 cm one refused (too thin); six 2.4 m x 5 cm in, trimmed to 2.2, each lying from the ground behind over the
            // ridge; the cover offered from the third, the wall from the fourth
            Give(3f, 2.4f); bool thinPole = build.TryFill(lt, SlotOf(lt, SlotRole.Pole, 0)); var whyThin = build.LastWhy; Drop();
            bool coverAt2 = false, coverAt3 = false, wallAt3 = false, wallAt4 = false; int polesIn = 0; float poleOff = 0f;
            for (int k = 0; k < LeanTo.PoleN; k++)
            {
                var ps = SlotOf(lt, SlotRole.Pole, k); Give(5f, 2.4f); if (build.TryFill(lt, ps)) polesIn++;
                var pp = PieceIn(ps); if (pp != null) poleOff = Mathf.Max(poleOff, Mathf.Max(Vector3.Distance(pp.A, ps.A), Vector3.Distance(pp.B, ps.B)));
                if (k == 1) coverAt2 = lt.Allowed(SlotOf(lt, SlotRole.Cover, 0));
                if (k == 2) { coverAt3 = lt.Allowed(SlotOf(lt, SlotRole.Cover, 0)); wallAt3 = lt.WallOn; }
                if (k == 3) wallAt4 = lt.WallOn;
            }
            yield return Frames(2);
            var p0s = SlotOf(lt, SlotRole.Pole, 0); float slopeDeg = Mathf.Atan2(p0s.B.y - p0s.A.y, Vector3.ProjectOnPlane(p0s.B - p0s.A, Vector3.up).magnitude) * Mathf.Rad2Deg;
            Log($"poles: a 3 cm one {whyThin} (in {thinPole}); in {polesIn} of {LeanTo.PoleN}, each at its slot within {poleOff * 1000f:0} mm, slope {slopeDeg:0} deg; cover offered at 2 poles {coverAt2}, at 3 {coverAt3}; wall at 3 {wallAt3}, at 4 {wallAt4}; rods shown {build.RodsShown}");
            Expect(!thinPole && whyThin == LeanTo.Why.TooThin && polesIn == LeanTo.PoleN && poleOff < 0.002f && !coverAt2 && coverAt3 && !wallAt3 && wallAt4 && build.RodsShown == 12,
                "six poles in, leaning from the ground over the ridge; the cover offered from the third, the wall on from the fourth");
            yield return Frames(2); yield return Shot("07_poles");

            // the cover: twelve 1.2 m x 3 cm branches, trimmed to 1.0
            int coverIn = 0; for (int k = 0; k < LeanTo.CoverRows * LeanTo.CoverPerRow; k++) { Give(3f, 1.2f); if (build.TryFill(lt, SlotOf(lt, SlotRole.Cover, k))) coverIn++; }
            yield return Frames(2);
            Log($"cover: in {coverIn} of {LeanTo.CoverRows * LeanTo.CoverPerRow}; done {lt.Done}; rods shown {build.RodsShown}; fills {build.Fills}, refusals {build.Refusals}; wood pieces in the world {rig.W.Pieces.Count}");
            Expect(coverIn == 12 && lt.Done && build.RodsShown == 0, "the cover in: the lean-to is whole, no rods left");
            var tw = o.Snow.WindToward; float windVsBack = Vector3.Angle(new Vector3(tw.x, 0f, tw.y), -lt.Back);
            var front = camAt; var back = lt.Origin + lt.Back * 4.2f + side * 1.8f + Vector3.up * 1.6f;

            // the snow wall (the director 12-13): shovel loads thrown at the frame's back (the Dig2 shovel's own pile: its scoop
            // volume, its pile radius, landing where the crosshair would be, on the ground under the sloped back), the wind measured
            // behind at 0, 25, 50, 75 and 100 % fill; stills front and back at each
            var dig = o.Dig; float load = dig ? dig.ScoopVolume : 0.05f, pileR = dig ? dig.PileRadius : 0.55f;
            var aim = lt.Origin + lt.Back * (lt.FootBack * 0.8f); int loads = 0; var lees = new List<(float share, int loads, LeeRead lee, int drift, string why)>();
            Log($"snow wall: a shovel load {load * 1000f:0} litres (pile radius {pileR:0.00} m); a panel holds {lt.PanelCapM3 * 1000f:0} litres ({LeanTo.SnowThickM * 100f:0} cm on {lt.PanelArea:0.00} m2), {LeanTo.SnowCols * LeanTo.SnowRows} panels, {lt.PanelCapM3 * LeanTo.SnowCols * LeanTo.SnowRows / load:0.0} loads to fill if none is lost; open wind {o.Snow.Weather.WindMs:0.0} m/s, {windVsBack:0} deg off back-to-front");
            foreach (float target in new[] { 0f, 0.25f, 0.5f, 0.75f, 1f })
            {
                int tries = 0;
                while (lt.SnowShare < target - 0.005f && tries++ < 60)
                {
                    // the player works along the frame: middle, left, right, ends
                    var tossAt = aim + lt.Across * LeanTo.ColX(new[] { 2, 1, 3, 0, 4 }[loads % 5]) * 0.8f;
                    float before = lt.SnowM3, raw0 = build.CaughtRawM3; o.Snow.Field.Pile(tossAt.x, tossAt.z, pileR, load); loads++; yield return Frames(6);
                Log($"   load {loads}: {(build.CaughtRawM3 - raw0) * 1000f:0} litres landed under the frame, {(lt.SnowM3 - before) * 1000f:0} stuck; fill {lt.SnowShare * 100f:0}%");
                    if (lt.SnowM3 <= before + 1e-6f) Log($"   load {loads}: not caught (the frame took {(lt.SnowM3 - before) * 1000f:0} litres)");
                }
                yield return Seconds(3f); var lr = Lee(lt);
                lees.Add((lt.SnowShare, loads, lr, build.DriftColumns(lt), ""));
                Log($"   {lt.SnowShare * 100f:0}% fill after {loads} loads: {lr}; drift columns {build.DriftColumns(lt)} of {LeanTo.SnowCols}, felt panels {build.FeltPanels(lt)}; fills {string.Join(" ", System.Array.ConvertAll(lt.SnowFill, f => (f * 100f).ToString("0")))}");
                string tag = ((int)(target * 100f)).ToString("000");
                camAt = front; yield return Frames(2); yield return Shot($"08_snow_{tag}_front");
                camAt = back; yield return Frames(2); yield return Shot($"09_snow_{tag}_back");
            }
            camAt = front;
            Log($"snow wall: full after {loads} loads; {build.CaughtRawM3 * 1000f:0} litres landed under the frame, {build.CaughtM3 * 1000f:0} stuck ({build.stickShare * 100f:0}% sticks), frames with a catch {build.LoadsCaught}");
            bool rising = true; for (int k = 1; k < lees.Count; k++) if (lees[k].lee.felt < lees[k - 1].lee.felt + 0.02f || lees[k].lee.shelter < lees[k - 1].lee.shelter - 0.005f) rising = false;
            var l0 = lees[0].lee; var l2 = lees[2].lee; var l4 = lees[4].lee;
            Expect(lt.SnowShare > 0.99f && loads >= 12 && loads <= 22, "the frame takes shovel loads and fills in 12-22 loads");
            Log($"   the bank drawn: {build.SnowBanks} mesh");
            Expect(build.SnowBanks == 1, "the snow on the frame is drawn as one bank");
            Expect(rising && l4.felt >= 0.9f && l4.felt > l0.felt + 0.2f && l2.felt > l0.felt + 0.05f && l2.felt < l4.felt - 0.05f && l4.shelter > l0.shelter + 0.3f && l4.feltUp < l4.felt,
                "the shelter grows with each load: bare lattice small, half clearly leaks, full the most (felt and drift)");
            // blizzard stills, full
            { var kind0 = o.Snow.Weather.Kind; o.Snow.SetWeatherNow(WeatherKind.Blizzard); yield return Frames(40); camAt = front; yield return Frames(2); yield return Shot("10_snow_full_blizzard_front"); camAt = back; yield return Frames(2); yield return Shot("10b_snow_full_blizzard_back"); o.Snow.SetWeatherNow(kind0); camAt = front; yield return Frames(10); }

            // heat: a small fire (four 8 cm x 0.6 m logs, lit) on the ground 0.7 m out behind one end column; the fire model fast-
            // forwarded 5 min. The felt warmth at each panel, the end column's snow against the far one, and how far the melt reaches
            {
                var fireAt = lt.Origin + lt.Back * (lt.FootBack + 0.7f) + lt.Across * LeanTo.ColX(0); fireAt.y = o.Valley.Ground.SurfaceHeight(fireAt.x, fireAt.z);
                var logs = new List<WoodPiece>();
                for (int k = 0; k < 4; k++)
                {
                    var lg = Give(8f, 0.6f); rig.Hands.Remove(lg); lg.Held = false; var dir = Quaternion.Euler(0f, 45f * k, 0f) * Vector3.forward;
                    rig.PlaceAt(lg, fireAt + Vector3.up * (0.05f + 0.08f * k), dir);
                    for (int i = 0; i < lg.S.Length; i++) { var sg = lg.S[i]; sg.S = SegState.Burning; sg.Heat = 1f; sg.Charred = true; sg.Water = 0f; sg.SnowKg = 0f; lg.S[i] = sg; }
                    logs.Add(lg);
                }
                float c0 = lt.ColFill(0), c4 = lt.ColFill(4), melted0 = build.MeltedM3, dropped0 = build.DroppedM3, t = 0f; string feltLine = "";
                while (t < 1200f)
                {
                    for (int k = 0; k < 20; k++) { rig.W.Step(WoodFireRig.StepS, rig.WindToward, rig.WindMs, rig.FallCmH); rig.Bodies.AfterModelStep(); t += WoodFireRig.StepS; }
                    // the melt runs per frame on real dt: give it the fast-forwarded time too
                    for (int c = 0; c < LeanTo.SnowCols; c++) for (int r = 0; r < LeanTo.SnowRows; r++) build.MeltedM3 += lt.MeltBy(c, r, GE.Survival.Fire.FirePits.NetKwM2(rig.W, lt.PanelCentre(c, r)), 20f * WoodFireRig.StepS);
                    yield return Frames(1);
                    if (Mathf.Repeat(t, 300f) < 2f) Log($"   fire {t:0} s: {rig.W.FeltC(fireAt + Vector3.up * 0.5f):0} C felt over it; column 0 fill {lt.ColFill(0) * 100f:0}%, column 4 {lt.ColFill(4) * 100f:0}%");
                }
                float kw = 0f; foreach (var lg in logs) foreach (var sg in lg.S) kw += sg.Kw;
                foreach (float d in new[] { 0.5f, 0.75f, 1f, 1.5f, 2f, 3f }) feltLine += $" {d:0.00} m {rig.W.FeltC(fireAt + lt.Back * 0f - lt.Back * d + Vector3.up * 0.6f):0} C,";
                float from = Vector3.Distance(lt.PanelCentre(0, 0), fireAt);
                Log($"   a small fire ({kw:0.0} kW now) {from:0.00} m from column 0's lower panel, 20 min: column 0 {c0 * 100f:0.00}% -> {lt.ColFill(0) * 100f:0.00}%, column 4 {c4 * 100f:0.00}% -> {lt.ColFill(4) * 100f:0.00}%; melted {(build.MeltedM3 - melted0) * 1000f:0} litres, dropped by flames {(build.DroppedM3 - dropped0) * 1000f:0} litres; felt warmth from the fire (toward the frame):{feltLine.TrimEnd(',')}; melting from {LeanTo.MeltFromC:0} C");
                // MELT-REACH 12-13: the panels melt by the fire pit's rule now (radiant heat over the cold's loss, x the speed-up), bar set from its run
                // measured 12-13: an 18 kW fire dying to 0.8 kW in 20 min, 1.07 m off column 0: column 0 -29%, column 4 -3%
                Expect(c0 - lt.ColFill(0) > 0.15f && (c4 - lt.ColFill(4)) * 4f < c0 - lt.ColFill(0) && build.DroppedM3 <= dropped0, "a fire close to the frame eats the wall next to it (over 15% in 20 min); the far end loses under a quarter of that");
                camAt = lt.Origin + lt.Back * 3.4f - side * 2.6f + Vector3.up * 1.6f; yield return Frames(2); yield return Shot("11_snow_melt_by_fire_back"); camAt = front;
                // the fire out: its logs taken away (out of this test)
                foreach (var lg in logs) { rig.W.Pieces.Remove(lg); }
                yield return Frames(2);
            }

            // fire: one middle pole lit along its length (as a big fire's flames would), the game's own fire rules on from there. When
            // it burns through it leaves its slot and is laid down (still burning); five poles still carry the cover and the wall
            var burnSlot = SlotOf(lt, SlotRole.Pole, 2); var bp = PieceIn(burnSlot);
            for (int i = 0; i < bp.S.Length; i++) { var sg = bp.S[i]; sg.S = SegState.Burning; sg.Heat = 1f; sg.Charred = true; sg.Water = 0f; bp.S[i] = sg; }
            var others0 = new HashSet<int>(); foreach (var q in rig.W.Pieces) if (q.AnyHot) others0.Add(q.Id);
            int collapsed0 = build.Collapsed; float kg0 = bp.Kg, fire = 0f, through = -1f; yield return Seconds(1f); yield return Shot("12_pole_burning");
            // the fire model fast-forwarded (its own 0.1 s steps, 20 extra a frame): up to 20 game minutes
            while (fire < 1200f)
            {
                for (int k = 0; k < 20; k++) { rig.W.Step(WoodFireRig.StepS, rig.WindToward, rig.WindMs, rig.FallCmH); rig.Bodies.AfterModelStep(); fire += WoodFireRig.StepS; }
                yield return Frames(1); if (burnSlot.Open) { through = fire; break; }
                if (Mathf.Repeat(fire, 120f) < 2f) Log($"   fire {fire:0} s: the pole {bp.Kg / Mathf.Max(1e-6f, kg0) * 100f:0}% of its wood left, ash segments {System.Array.FindAll(bp.S, x => x.S == SegState.Ash).Length} of {bp.S.Length}");
            }
            yield return Seconds(1f);
            int caughtFixed = 0, caughtLoose = 0; foreach (var q in rig.W.Pieces) if (q.AnyHot && !others0.Contains(q.Id) && q != bp) { if (q.Fixed) caughtFixed++; else caughtLoose++; }
            Log($"a pole on fire ({kg0:0.0} kg): burnt through after {through:0} s of fire, {bp.Kg / Mathf.Max(1e-6f, kg0) * 100f:0}% of it left, slot open {burnSlot.Open}, burnt out {build.BurntOut}; it lies at {bp.Mid.y - o.Valley.Ground.SurfaceHeight(bp.Mid.x, bp.Mid.z):0.00} m, hot {bp.AnyHot}, ash {bp.AllAsh}; collapsed by it {build.Collapsed - collapsed0}; poles {lt.Filled(SlotRole.Pole)}, cover {lt.Filled(SlotRole.Cover)}, wall on {lt.WallOn}; caught from it: {caughtFixed} in the lean-to, {caughtLoose} loose");
            // the rule, whatever else the fire took: every burnt-through piece out of its slot and down; nothing held by rule
            // that is not in a slot; nothing left standing that has lost what holds it
            int fixedOut = 0; var inSlots = new HashSet<int>(); foreach (var s2 in lt.Slots) if (!s2.Open) inSlots.Add(s2.Piece);
            foreach (var q in rig.W.Pieces) if (q.Fixed && !inSlots.Contains(q.Id)) fixedOut++;
            float bpUp = bp.Mid.y - o.Valley.Ground.SurfaceHeight(bp.Mid.x, bp.Mid.z);
            Log($"   after the fire: burnt out {build.BurntOut}, held by rule outside a slot {fixedOut}, unsupported left {lt.Unsupported().Count}; the lit pole {(rig.W.Pieces.Contains(bp) ? $"down at {bpUp:0.00} m" : "gone (ash)")}");
            Expect(through > 0f && burnSlot.Open && !bp.Fixed && (!rig.W.Pieces.Contains(bp) || bpUp < 0.4f) && fixedOut == 0 && lt.Unsupported().Count == 0,
                "a pole burns through: its slot opens and it comes down; whatever else burnt through came down too; nothing left hanging");
            yield return Shot("13_pole_burnt_through");
            yield return Seconds(2f); var leeB = Lee(lt);
            int burnCol = Mathf.Clamp(Mathf.FloorToInt((Vector3.Dot((burnSlot.A + burnSlot.B) * 0.5f - lt.Origin, lt.Across) + LeanTo.WallLen * 0.5f) / (LeanTo.WallLen / LeanTo.SnowCols)), 0, LeanTo.SnowCols - 1);
            Log($"   after the burn ({lt.Filled(SlotRole.Pole)} poles, {lt.Filled(SlotRole.Cover)} cover): {leeB}; the lit pole's column {burnCol} fill {lt.ColFill(burnCol) * 100f:0}%, snow left on the frame {lt.SnowShare * 100f:0}%, dropped by flames {build.DroppedM3 * 1000f:0} litres; drift columns {build.DriftColumns(lt)}, walls set {build.WallsSet}, taken away {build.WallsRemoved}, left standing alone {build.WallsLeft}");
            Expect(build.WallsLeft == 0 && lt.ColFill(burnCol) < 0.01f && build.DroppedM3 > 0f && build.DriftColumns(lt) <= LeanTo.SnowCols, "a burning frame drops its snow (it lies on the ground as a bank)");
            Log($"   the full wall felt {l4.felt:0.00} against its fallen bank {leeB.felt:0.00}");
            Expect(l4.felt >= leeB.felt - 0.02f, "the full wall shelters at least as well as the bank it falls into");
            // (whatever else burns from here on is the fire's business; the post-out leg below takes the rest down)

            // a post out (as if burnt): everything it held comes down as loose wood at rest, no launch
            var watch = new List<WoodPiece>(rig.W.Pieces); var last = new Dictionary<WoodPiece, Vector3>(); foreach (var p in watch) last[p] = p.Mid;
            // (the loosened ridge is put down at rest where it is: that one move is not counted, only what moves after it)
            build.Remove(lt, post0); float fast = 0f; string who = "-"; yield return Frames(2); foreach (var p in watch) last[p] = p.Mid;
            for (int f = 0; f < 150; f++)
            {
                yield return null; Keep(); float dt = Mathf.Max(1e-4f, Time.deltaTime);
                foreach (var p in watch) { if (!last.ContainsKey(p)) continue; float v = Vector3.Distance(p.Mid, last[p]) / dt; if (v > fast) { fast = v; who = $"{p.Kind} {p.Len:0.0} m, frame {f}, from {last[p]} to {p.Mid}"; } last[p] = p.Mid; }
            }
            float high = 0f; int stillFixed = 0;
            foreach (var p in rig.W.Pieces) { if (p.Held) continue; if (p.Fixed) { stillFixed++; continue; } high = Mathf.Max(high, Mathf.Max(p.A.y, p.B.y) - o.Valley.Ground.SurfaceHeight(p.Mid.x, p.Mid.z)); }
            Log($"a post out: ridge slot open {ridge.Open}, ridge fixed {rp.Fixed}, ridge at y {rp.Mid.y:0.00} (ground {o.Valley.Ground.SurfaceHeight(rp.Mid.x, rp.Mid.z):0.00}); collapsed in all {build.Collapsed}; still held by rule {stillFixed} (the other post); highest loose wood end {high:0.00} m up; fastest piece over 3 s {fast:0.00} m/s ({who})");
            Expect(ridge.Open && !rp.Fixed && stillFixed == 1 && high < 0.6f && fast < 2f, "a post out: the ridge, the poles and the cover come down as loose wood on the ground, nothing launched");
            yield return Shot("06_post_out_ridge_down");
            yield return Seconds(2f); var leeX = Lee(lt);
            Log($"   a post out, the wall taken away: {leeX}; wall cell blocked {leeX.wallCell}; walls set {build.WallsSet}, taken away {build.WallsRemoved}, left standing alone {build.WallsLeft}; the felt wall boxes {o.Snow.ExtraWalls.Count}");
            Expect(!lt.WallOn && lt.SnowM3 <= 0f && build.DriftColumns(lt) == 0 && build.FeltPanels(lt) == 0 && !leeX.wallCell && build.WallsLeft == 0 && o.Snow.ExtraWalls.Count == 0,
                "the lean-to down: its wall is gone from the snow and the felt cold (the snow it dropped stays as a bank on the ground)");
        }
    }
}
