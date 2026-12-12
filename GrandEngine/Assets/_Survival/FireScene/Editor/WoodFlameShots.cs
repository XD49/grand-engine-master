using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FIRE-VIEW-W checkpoint stills (Coder 4, 12-12; the Lead's list): Survival_Fire2 set up by hand (no keys), side-on at eye
    // height (1.6 m, 3 m off, the body to one side, never in front), HUD off. Each case burns at 1/5 s frames, then four stills:
    // day calm, day 8 m/s, dusk 8 m/s, dusk calm (10 s between). Numbers per still: kW, look.FlameM, the tallest flame drawn.
    //   1 the lay just lit   2 a campfire at 12-15 kW   3 a 20-piece pile   4 embers only (set by hand: the flames out)
    //   5 a torch in the hand, walking past at 1.2 m/s
    // Then a short clip (frames to Logs/woodflame_frames): the campfire 4 s calm, the wind rising to 8 m/s, 4 s at 8.
    public static class WoodFlameShots
    {
        const string Dir = "../reports/playtest/2026-12-12_woodflame/";
        static readonly List<string> lines = new List<string>(); static int errors; static bool running;

        [MenuItem("Survival/FIRE-VIEW-W wood flame stills")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("WOODFLAME: stop Play first"); return; }
            running = true; errors = 0; lines.Clear();
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(WoodFireSceneTools.ScenePath);
            EditorApplication.playModeStateChanged += Entered;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // batch: run and quit when done
        public static void RunAndQuit() { quit = true; Run(); }
        static bool quit;
        static void OnLog(string msg, string stack, LogType type) { if (running && (type == LogType.Error || type == LogType.Exception)) { errors++; if (errors < 4) lines.Add("error: " + msg); } }
        static void Log(string s) { lines.Add(s); Debug.Log("WOODFLAME " + s); }
        static void Entered(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredPlayMode) return; EditorApplication.playModeStateChanged -= Entered;
            var d = new GameObject("WoodFlameShots").AddComponent<WoodFlameDriver>(); d.StartCoroutine(Shots(d));
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            Debug.Log($"WOODFLAME done ({why}), errors {errors}\n" + string.Join("\n", lines));
            System.IO.File.WriteAllText(Dir + "numbers.txt", string.Join("\n", lines));
            EditorApplication.isPlaying = false;
            if (quit) EditorApplication.delayCall += () => EditorApplication.Exit(errors == 0 ? 0 : 1);
        }

        static IEnumerator Shots(WoodFlameDriver d)
        {
            float give = Time.realtimeSinceStartup + 120f;
            OneRig o = null; WoodFireRig r = null;
            while (Time.realtimeSinceStartup < give) { o = Object.FindAnyObjectByType<OneRig>(); r = Object.FindAnyObjectByType<WoodFireRig>(); if (o && o.Ready && r && r.Ready) break; yield return null; }
            if (!r || !r.Ready) { Log("Survival_Fire2 not ready"); Done("not ready"); yield break; }
            r.InputOn = false; foreach (var cv in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)) cv.enabled = false;
            d.Cam = o.Valley.Camera.Cam;

            yield return Case(d, o, r, "1_lay_lit", Lay, 4f, null);
            yield return Case(d, o, r, "2_campfire", Campfire, 150f, g => g.Kw >= 12f && g.Kw <= 15f);
            yield return Case(d, o, r, "3_pile20", Pile20, 120f, null);
            yield return Case(d, o, r, "4_embers", Embers, 3f, null);
            yield return Case(d, o, r, "5_torch_walking", Torch, 6f, null);
            yield return Clip(d, o, r);
            Done("done");
        }

        delegate void Build(WoodFireRig r, Vector3 at, Vector3 fwd);
        static Vector3 viewSide; static bool walking; static float walkS;
        static IEnumerator Case(WoodFlameDriver d, OneRig o, WoodFireRig r, string name, Build build, float burnS, System.Func<WoodGroup, bool> want)
        {
            r.Setup(); Time.captureDeltaTime = 1f / 30f; yield return Frames(5); Wind(o, 0f); Day(o, false);
            var body = o.Valley.Player.transform; var fwd = body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
            var at = r.CampAt; viewSide = side;
            if (build != Lay && build != Campfire) r.W.Pieces.RemoveAll(p => Vector3.Distance(p.Mid, at) < 0.4f);
            walking = build == Torch;
            // the body to the side of the view (1.1 m along the view's left), facing the fire; the view from the side away from the store
            o.Move.Place(at + fwd * 1.5f, Mathf.Atan2(-fwd.x, -fwd.z) * Mathf.Rad2Deg);
            build(r, at, fwd);
            // the lay just lit: one match on one twig; the others: everything thin in it lit at once (to get there sooner)
            if (build == Lay) { foreach (var p in r.W.Pieces) if (p.Kind == "twig" && Vector3.Distance(p.Mid, at) < 0.3f) { r.W.Light(p, p.Mid, true); break; } }
            else if (build != Embers) foreach (var p in r.W.Pieces) if (!p.Held && Vector3.Distance(p.Mid, at) < 0.6f && p.Cm <= 2f) r.W.Light(p, p.Mid, false);
            Time.captureDeltaTime = 1f / 5f; float t0 = Time.time;
            while (Time.time - t0 < burnS) { yield return null; var gg = Biggest(r, walking); if (want != null && gg != null) { if (want(gg)) break; Time.captureDeltaTime = gg.Kw > 9f ? 1f / 30f : 1f / 5f; } }
            if (walking) { walkS = 0f; Time.captureDeltaTime = 1f / 30f; for (int k = 0; k < 45; k++) { Walk(o, at, fwd, 1f / 30f); yield return null; } }
            Time.captureDeltaTime = 1f / 30f;
            float deg0 = o.Snow.WindDeg, cross = Mathf.Atan2(-fwd.x, -fwd.z) * Mathf.Rad2Deg;   // across the frame, left to right (the view looks along side)
            bool crossToo = build == Campfire || build == Pile20;
            foreach (var (tag, dusk, wind0) in new[] { ("day_calm", false, 0f), ("day_wind8", false, 8f), ("dusk_wind8", true, 8f), ("dusk_calm", true, 0f), ("day_cross8", false, -8f), ("dusk_cross8", true, -8f) })
            {
                if (wind0 < 0f && !crossToo) continue;
                o.Snow.WindDeg = wind0 < 0f ? cross : deg0; float wind = Mathf.Abs(wind0);
                Wind(o, wind); Day(o, dusk);
                for (int k = 0; k < (wind > 0f || tag == "dusk_calm" ? 60 : 8); k++) { if (walking) Walk(o, at, fwd, 1f / 30f); Look(d, o, at, side); yield return null; }
                var g = Biggest(r, walking); float card = 0f; bool coals = false;
                foreach (var fv in Object.FindObjectsByType<FireView>(FindObjectsInactive.Exclude)) foreach (Transform c in fv.transform)
                { if (c.name == "Tongue" && c.gameObject.activeSelf) card = Mathf.Max(card, c.localScale.y / 1.4f); if (c.name == "Coals" && c.gameObject.activeSelf) coals = true; }
                Log(g == null ? $"{name}_{tag}: no fire" :
                    $"{name}_{tag}: wind {r.WindMs:0.0} m/s, {g.Kw:0.0} kW ({g.EmberKw:0.0} embers), look.FlameM {g.FlameM:0.00} m, tallest flame drawn {card:0.00} m, burning {g.Burning}/{g.Segs} segments, {g.Pieces} pieces, wood {g.WoodKg:0.0} kg, coal disc {(coals ? "SHOWN" : "gone")}, daylight {FireView.WoodDay():0.00}, wind toward {o.Snow.WindToward} (view right {-new Vector2(fwd.x, fwd.z)})");
                yield return d.Grab(Dir + name + "_" + tag + ".png");
            }
            o.Snow.WindDeg = deg0;
            if (build == Campfire)
            {   // as the director sees it: the player's own third-person camera, standing 2 m from the fire facing it, day, calm
                d.Pose = null; Wind(o, 0f); Day(o, false); o.Move.Place(at - fwd * 2f, Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg - 28f);   // turned a little so the fire sits right of the body
                yield return Frames(45); Log($"{name}_thirdperson_day_calm: the player's camera at {Vector3.Distance(d.Cam.transform.position, at):0.0} m from the fire, {Vector3.Angle(d.Cam.transform.forward, Vector3.down):0} deg from straight down, daylight {FireView.WoodDay():0.00}");
                yield return d.Grab(Dir + name + "_thirdperson_day_calm.png");
                // the orange smear hunt: every fire view in the scene, then the still again with one part hidden at a time (Logs only)
                foreach (var fv in Object.FindObjectsByType<FireView>(FindObjectsInactive.Exclude)) Log($"  fireview {fv.name} at {fv.transform.position} ({Vector3.Distance(fv.transform.position, at):0.0} m), wood {fv.OnWood}");
                foreach (var part in new[] { "Smoke", "Steam", "Glow", "Sparks" })
                {
                    var hid = new System.Collections.Generic.List<GameObject>();
                    foreach (var fv in Object.FindObjectsByType<FireView>(FindObjectsInactive.Exclude)) foreach (Transform c in fv.transform) if (c.name == part && c.gameObject.activeSelf) { c.gameObject.SetActive(false); hid.Add(c.gameObject); }
                    yield return Frames(2); yield return d.Grab("Logs/wf_dbg_no" + part + ".png");
                    foreach (var h in hid) h.SetActive(true);
                }
            }
            d.Pose = null; walking = false; r.Hands.Clear();
        }
        // side-on at eye height: 3 m off along -side (away from the store), looking at 0.5 m over the fire (the torch: follow it)
        static void Look(WoodFlameDriver d, OneRig o, Vector3 at, Vector3 side)
        {
            var c = walking ? o.Valley.Player.transform.position : at; c.y = at.y;
            d.Pose = (c - side * 3f + Vector3.up * 1.6f, c + Vector3.up * (walking ? 1.1f : 0.5f));
        }
        // the torch: walking across the view at 1.2 m/s (placed each frame: the hold places the torch from the body)
        static void Walk(OneRig o, Vector3 at, Vector3 fwd, float dt)
        {
            walkS += dt; float u = Mathf.PingPong(walkS * 1.2f, 3f); bool back = Mathf.Repeat(walkS * 1.2f, 6f) >= 3f;
            var dir = back ? -fwd : fwd; o.Move.Place(at + fwd * (-1.5f + u), Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        }
        static void Wind(OneRig o, float ms) => o.Snow.Weather.WindAdd = ms > 1f ? ms - 1f : 0f;   // the calm preset blows 1 m/s
        static void Day(OneRig o, bool dusk) { float ds = DayClock.DayS(o.DaySettings.clock); o.Clock.Set(ds * (dusk ? 0.985f : 0.25f)); }

        static IEnumerator Clip(WoodFlameDriver d, OneRig o, WoodFireRig r)
        {
            r.Setup(); Time.captureDeltaTime = 1f / 30f; yield return Frames(5); Wind(o, 0f); Day(o, false);
            var body = o.Valley.Player.transform; var fwd = body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd); var at = r.CampAt;
            o.Move.Place(at + fwd * 1.5f, Mathf.Atan2(-fwd.x, -fwd.z) * Mathf.Rad2Deg);
            Campfire(r, at, fwd); foreach (var p in r.W.Pieces) if (Vector3.Distance(p.Mid, at) < 0.6f && p.Cm <= 2f) r.W.Light(p, p.Mid, false);
            Time.captureDeltaTime = 1f / 5f; float t0 = Time.time; while (Time.time - t0 < 150f) { yield return null; var g = Biggest(r, false); if (g != null && g.Kw >= 12f) break; }
            Time.captureDeltaTime = 1f / 30f; const string F = "Logs/woodflame_frames/"; if (System.IO.Directory.Exists(F)) System.IO.Directory.Delete(F, true); System.IO.Directory.CreateDirectory(F);
            for (int k = 0; k < 360; k++)
            {
                float ws = k < 120 ? 0f : k < 240 ? 8f * (k - 120) / 120f : 8f; Wind(o, ws); Look(d, o, at, side); yield return null;
                yield return d.Grab($"{F}f{k:00000}.png");
            }
            Log("clip: 360 frames at 30 fps (4 s calm, 4 s wind rising, 4 s at 8 m/s) in GrandEngine/" + F);
            d.Pose = null; Wind(o, 0f);
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static WoodGroup Biggest(WoodFireRig r, bool held) { WoodGroup b = null; foreach (var g in r.W.Groups) if (g.Held == held && (b == null || g.Kw > b.Kw)) b = g; return b; }
        static void Put(WoodFireRig r, string kind, Vector3 at, Vector3 dir)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var p = r.W.Make(kind, r.startWet, at - dir * len * 0.5f, at + dir * len * 0.5f); r.W.Pieces.Add(p); r.PlaceAt(p, at, dir);
        }
        static Vector3 Dir2(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
        // the start lay is already there: two branches and two logs crossed over it
        static void Campfire(WoodFireRig r, Vector3 at, Vector3 fwd)
        {
            Put(r, "branch", at, Dir2(40f)); Put(r, "branch", at, Dir2(-50f)); Put(r, "log", at + Dir2(0f) * 0.08f, Dir2(85f)); Put(r, "log", at - Dir2(0f) * 0.08f, Dir2(95f));
        }
        static void Lay(WoodFireRig r, Vector3 at, Vector3 fwd) { }
        // embers only: the campfire's wood, every segment glowing (set by hand: the model takes many minutes to get there)
        static void Embers(WoodFireRig r, Vector3 at, Vector3 fwd)
        {
            Campfire(r, at, fwd);
            foreach (var p in r.W.Pieces) { if (Vector3.Distance(p.Mid, at) > 0.6f) continue; for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.S = SegState.Ember; g.Heat = 0.9f; g.Kg = 0.12f * g.Kg0; g.Water = 0f; g.Charred = true; p.S[i] = g; } }
        }
        // a torch: a stick lit at one end in the hand
        static void Torch(WoodFireRig r, Vector3 at, Vector3 fwd)
        {
            var p = r.W.Make("stick", r.startWet, at, at + fwd * 0.7f); r.W.Pieces.Add(p); p.Held = true; r.Hands.Add(p);
            var g = p.S[p.S.Length - 1]; g.S = SegState.Burning; g.Heat = 1f; g.Charred = true; p.S[p.S.Length - 1] = g;
        }
        static void Pile20(WoodFireRig r, Vector3 at, Vector3 fwd)
        {
            var rng = new System.Random(3);
            Vector3 J() => new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * 0.3f;
            for (int k = 0; k < 3; k++) Put(r, "twig", at + J() * 0.3f, Dir2(k * 60f));
            for (int k = 0; k < 4; k++) Put(r, "stick", at + J() * 0.5f, Dir2(k * 45f + 10f));
            for (int k = 0; k < 6; k++) Put(r, "branch", at + J(), Dir2(k * 30f + 5f));
            for (int k = 0; k < 7; k++) Put(r, "log", at + J(), Dir2(k * 26f + 15f));
        }
    }

    [DefaultExecutionOrder(32000)]
    public sealed class WoodFlameDriver : MonoBehaviour
    {
        public Camera Cam; public (Vector3 eye, Vector3 at)? Pose; string grabTo;
        // after the game's camera: the view stays where the stills want it (the flames face it the next frame: Eye is this camera)
        void LateUpdate() { if (Cam && Pose.HasValue) Cam.transform.SetPositionAndRotation(Pose.Value.eye, Quaternion.LookRotation(Pose.Value.at - Pose.Value.eye, Vector3.up)); }
        public IEnumerator Grab(string path) { grabTo = path; StartCoroutine(End()); while (grabTo != null) yield return null; }
        IEnumerator End()
        {
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (shot) { System.IO.File.WriteAllBytes(grabTo, shot.EncodeToPNG()); Object.DestroyImmediate(shot); }
            grabTo = null;
        }
    }
}
