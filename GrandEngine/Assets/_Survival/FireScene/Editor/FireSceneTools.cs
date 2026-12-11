using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // S0-FIRE stage 2: the scene Survival_Fire (Survival_One + the fire rules wired to the world).
    //   -executeMethod GE.Survival.FireScene.EditorTools.FireSceneTools.MakeAssets   settings + scene (add -quit)
    //   -executeMethod GE.Survival.FireScene.EditorTools.FireSceneTools.Check        the start, damp wood, the match, the axe, revive,
    //       feels like (near, lee, windward), drying beside, wind + a snow wall, the melt pit (no base / stones), thrown snow, oil and
    //       the plate, spread, the flame hurts, start over; stills and video frames. Every line logged starts FIRE.
    public static class FireSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Fire.unity";
        const string Dir = Root + "/FireScene/Settings", SetPath = Dir + "/FireSceneSettings.asset";
        const string OneDir = Root + "/One/Settings";
        const string Stills = "../reports/playtest/2026-12-11_s0fire/";
        const string VideoFrames = "Logs/fire_video_frames/";

        [MenuItem("Survival/Make S0-FIRE scene Survival_Fire")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/FireScene", "Settings");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(SetPath);
            if (!fs) { fs = ScriptableObject.CreateInstance<FireSceneSettings>(); AssetDatabase.CreateAsset(fs, SetPath); }
            var ss = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(OneDir + "/OneSnowSettings.asset");
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(OneDir + "/OneValleySettings.asset");
            var day = AssetDatabase.LoadAssetAtPath<OneDaySettings>(OneDir + "/OneDaySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var ds = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            if (!ss || !vs || !day || !ms || !ds) { Debug.LogError("FIRE: Survival_One's settings missing"); return; }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSet(ms, valley); move.OneScene = true;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSet(ds, valley); dig.OneGrid = true; dig.ShowHelp = false;
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSet(ss, valley); snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSet(valley, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("FireRig").AddComponent<FireRig>(); fire.EditorSet(one, fs);
            foreach (var o in new Object[] { valley, move, dig, snow, one, fire }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("FIRE assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear();
            liveSet = LiveSettings(); if (liveSet) { liveWas = liveSet.liveStart; liveSet.liveStart = false; } // TRUNK8: the check walks the dusk ember start; the live start is step 16
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(VideoFrames);
            foreach (var f in System.IO.Directory.GetFiles(VideoFrames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static FireSceneSettings liveSet; static bool liveWas = true;
        static FireSceneSettings LiveSettings() { var g = AssetDatabase.FindAssets("t:FireSceneSettings"); return g.Length > 0 ? AssetDatabase.LoadAssetAtPath<FireSceneSettings>(AssetDatabase.GUIDToAssetPath(g[0])) : null; }
        static void Done(int code)
        {
            if (liveSet) liveSet.liveStart = liveWas;
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            foreach (var r in results) Debug.Log("FIRE result " + r);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"FIRE errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "FIRE CHECK PASSED" : "FIRE CHECK FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Fail(string why) { Debug.Log("FIRE FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("FIRE " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static FireRig R => Object.FindAnyObjectByType<FireRig>();
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(float seconds) { float until = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < until) yield return null; }
        // game time for the fire without frames: the fire rules only (the drift does not run)
        static void Game(FireRig r, float seconds, float step = 2f) { for (float t = 0f; t < seconds; t += step) r.Step(Mathf.Min(step, seconds - t)); }

        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var v = R.One.Valley; var cam = v.Camera.Cam; v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var hide = v.Player.GetComponentsInChildren<Renderer>(); foreach (var h in hide) h.enabled = false; // the body is not in the still
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            foreach (var h in hide) h.enabled = true;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true; Debug.Log("FIRE still " + name);
        }
        static int videoN; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static void Grab(string caption)
        {
            var cam = R.One.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes($"{VideoFrames}f{videoN:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
            if (caption != lastCaption) { captions.Add(videoN + "\t" + caption); lastCaption = caption; }
            videoN++;
        }

        static void Stand(FireRig r, Vector3 at, Vector3 face)
        {
            var g = r.One.Valley.Ground; var d = face - at; d.y = 0f;
            r.One.Move.Place(new Vector3(at.x, g.SurfaceHeight(at.x, at.z), at.z), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }
        static Vector3 Ahead(FireRig r, Vector3 from, Vector3 to, float d) { var v = to - from; v.y = 0f; return to - v.normalized * d; }
        static FireRig.Lying Nearest(FireRig r, Vector3 at, System.Func<FireRig.Lying, bool> ok)
        {
            FireRig.Lying best = null; float bd = 1e9f;
            foreach (var l in r.Wood) { if (!ok(l)) continue; float d = Vector3.Distance(l.T.position, at); if (d < bd) { bd = d; best = l; } }
            return best;
        }
        static bool Carry(FireRig r, FireRig.Lying l) { Stand(r, l.T.position + Vector3.right * 0.6f, l.T.position); return r.PickUp(); }
        static string Info(FireRig.WorldFire f, BurnSettings b) =>
            $"{f.B.Size} {f.B.Kw:0.0} kW, losing to {f.B.Fading}, wood {f.B.WoodKg:0.00} kg ({f.B.LitCount}/{f.B.Pieces.Count} lit), coals {f.B.CoalsKg:0.000} kg, pool {f.B.PoolKg:0.0} kg, sunk {f.B.SinkM * 100f:0} cm, wind at fire {f.B.WindAtFire:0.0} m/s";

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while ((R == null || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (r == null || !r.Ready) { Fail("the scene never got ready"); yield break; }
            var one = r.One; var snow = one.Snow; var g = one.Valley.Ground; var b = r.B; var set = r.Settings;
            snow.TimeScale = 1f; yield return Frames(5);

            // 1. THE START: dusk, a fire in embers, damp wood round it, the dead tree 40 m off, four matches
            var main = r.Fires[0]; var fireAt = r.FirePos(main);
            var ds = one.DaySettings.clock; float day = DayClock.DayS(ds), turn = DayClock.TurnS(ds);
            float tree = Vector2.Distance(new Vector2(r.TreeAt.x, r.TreeAt.z), main.B.At);
            int damp = 0, dryPile = 0; foreach (var l in r.Wood) if (l.P.Wet > b.burnWet) damp++; else dryPile++;
            Expect(r.Fires.Count == 1 && main.B.Size == FireSize.Ember && main.B.CoalsKg > 0.1f, "the start: one fire, in embers: " + Info(main, b));
            Expect(r.Matches == b.startMatches && damp >= 6 && dryPile == set.dryPileTwigs + set.dryPileLogs + set.dryPileRounds, $"{r.Matches} matches; {damp} damp pieces round it, {dryPile} dry in the pile beside it");
            Expect(tree > 30f && tree < 46f, $"the dead tree {tree:0} m off");
            Expect(Mathf.Abs(one.Clock.T - (day - turn - set.startBeforeDuskS)) < 30f, $"dusk: {one.Clock.Face}");
            Expect(!snow.FireLit, "the snow test's own fire is off (the fire rules own the heat)");
            Shot("01_start_embers_at_dusk", fireAt + new Vector3(2.2f, 1.6f, -2.2f), fireAt + Vector3.up * 0.2f);

            // 2. A DAMP BRANCH ON THE EMBERS: it does not catch; it steams
            var br = Nearest(r, fireAt, l => l.Kind == "branch"); Carry(r, br);
            Stand(r, Ahead(r, r.One.Valley.Player.transform.position, fireAt, 1.4f), fireAt);
            Expect(r.IntoFire(), "a damp branch put on the embers");
            Game(r, 120f / b.Clock); // burn clock: the embers drying a piece in the fire is part of the burn; two burn-minutes
            var look = main.B.Looks(b);
            Expect(main.B.LitCount == 0 && look.Steam > 0.05f, $"after 2 min it has not caught and it steams (steam {look.Steam:0.00}): " + Info(main, b));
            yield return Settle(2.5f);
            Shot("02_damp_branch_steams", fireAt + new Vector3(1.6f, 1.2f, -1.6f), fireAt + Vector3.up * 0.4f);

            // 3. A MATCH WITH NOTHING DRY: used up, nothing caught
            var res = r.StrikeMatch();
            Expect(res == Burn.LightResult.NoDryTinder && r.Matches == b.startMatches - 1, $"a match with nothing dry: {res}, {r.Matches} left");

            // 4. THE AXE: the dead tree falls into dry wood
            Stand(r, Ahead(r, fireAt, r.TreeAt, 1.6f), r.TreeAt);
            for (int k = 0; k < set.chopsToFell; k++) r.Chop();
            int dry = 0; foreach (var l in r.Wood) if (l.P.Wet <= b.burnWet) dry++;
            var tr = r.TrunkNow; bool trunk = tr && tr.Has; // TRUNK-1 step 4: the stem lies as one trunk; its logs come off with the axe (below)
            Expect(r.TreeDown && dry >= set.treeGives.x + set.treeGives.y + (trunk ? 0 : set.treeGives.z), $"the dead tree is down after {r.Chops} blows: {dry} dry pieces" + (trunk ? $", a {tr.T.Length:0.0} m trunk of {tr.T.Kg:0} kg" : ""));
            yield return Frames(3);
            Shot("03_dead_tree_down", r.TreeAt + new Vector3(4f, 3f, -4f), r.TreeAt);

            // 5. REVIVE: dry twigs and branches on the embers catch from the coals, no match; a log makes it steady
            foreach (var kind in new[] { "twig", "twig", "branch", "branch" })
            {
                var l = Nearest(r, r.TreeAt, x => x.Kind == kind && x.P.Wet <= b.burnWet); if (l != null) Carry(r, l);
            }
            Stand(r, Ahead(r, r.TreeAt, fireAt, 1.4f), fireAt);
            int put = 0; while (r.Hands.Count > 0 && r.IntoFire()) put++;
            Game(r, 60f / b.Clock); // burn clock (director 12-11): one burn-minute
            Expect(main.B.Size >= FireSize.Small, $"embers revived by {put} dry pieces, no match: " + Info(main, b));
            if (trunk) // TRUNK-1 step 4 (director 12-11): a cut drops one round; the axe splits it into logs
            {
                var e = tr.T.Head; var across = Vector3.Cross(Vector3.up, (tr.T.Tail - e).normalized); Stand(r, e + across * 1f, e);
                int rounds = 0; for (int k = 0; k < tr.Rules.blowsPerCut; k++) rounds += r.CutTrunk();
                var rd = Nearest(r, e, x => x.Kind == "round"); Expect(rounds == 1 && rd != null, $"one round off the trunk: {(rd != null ? rd.P.Kg : 0f):0.0} kg dry, {(rd != null ? rd.P.Cm : 0f):0} cm across; the trunk {tr.T.Length:0.00} m, {tr.T.Kg:0} kg");
                int logs = 0; if (rd != null) { var at = rd.T.position; Stand(r, at + across * 0.8f, at); for (int k = 0; k < set.splitBlows; k++) logs += r.SplitRound(); }
                Expect(logs > 0, $"the round split into {logs} logs");
            }
            var log = Nearest(r, r.TreeAt, x => x.Kind == "log"); Carry(r, log); Stand(r, Ahead(r, r.TreeAt, fireAt, 1.4f), fireAt); r.IntoFire();
            var log2 = Nearest(r, r.TreeAt, x => x.Kind == "log"); Carry(r, log2); Stand(r, Ahead(r, r.TreeAt, fireAt, 1.4f), fireAt); r.IntoFire();
            Game(r, 600f / b.Clock); // burn clock: ten burn-minutes
            Expect(main.B.Size >= FireSize.Steady, $"with two dry logs, 10 burn-min ({600f / b.Clock:0} game s at x{b.Clock:0}) on: " + Info(main, b));

            // 6. FEELS LIKE: near the fire, away from it; the lee side and the windward side
            r.SceneS = set.windRiseS; yield return Frames(4);
            float wind = snow.Weather.WindMs;
            Expect(wind >= set.windRiseToMs, $"the wind has risen to {wind:0.0} m/s");
            var toward = snow.WindToward; var tw = new Vector3(toward.x, 0f, toward.y);
            Stand(r, fireAt - tw * 1.5f, fireAt); yield return Frames(6); float upwind = snow.Now.HeatC, feltUp = snow.Now.FeltC;
            Stand(r, fireAt + tw * 1.5f, fireAt); yield return Frames(6); float lee = snow.Now.HeatC, feltLee = snow.Now.FeltC;
            Stand(r, fireAt + tw * 20f, fireAt); yield return Frames(6); float far = snow.Now.HeatC, feltFar = snow.Now.FeltC;
            Expect(lee > 8f && lee > upwind * 1.2f && far < 0.5f && lee <= set.feltFireMaxC + 0.01f,
                $"feels like (cap +{set.feltFireMaxC:0}): lee side {feltLee:0} C (fire +{lee:0}), windward {feltUp:0} C (+{upwind:0}), 20 m off {feltFar:0} C (+{far:0})");

            // 7. DRYING BESIDE: a damp branch laid 1 m from the fire dries; one left out does not
            var wet = Nearest(r, fireAt, l => l.Kind == "branch" && l.P.Wet > b.burnWet); Carry(r, wet);
            Stand(r, fireAt - tw * 1.8f, fireAt); r.LayDown();
            var laid = r.Wood[r.Wood.Count - 1]; float wet0 = laid.P.Wet;
            // a damp branch dropped 15 m upwind, well out of the fire's reach: it must stay as wet
            var outside = r.Drop(fireAt - tw * 15f, FuelPiece.Wood(set.branch.x, set.branch.y, set.dampWet), "branch");
            float out0 = outside != null ? outside.P.Wet : 0f;
            float fed = 0f; for (int k = 0; k < 240; k++) { Game(r, 5f); if (main.B.WoodKg < 4f) { main.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); fed += set.log.x; } } // drying is on game seconds: 20 game min, the fire kept fed (a log whenever under 4 kg: two logs, as a player keeps it)
            Log($"20 game min of drying took {fed:0} kg of logs to keep the fire going (x{b.Clock:0})");
            Expect(laid.P.Wet < wet0 - 0.08f && (outside == null || outside.P.Wet >= out0 - 0.01f),
                $"20 min beside the fire: {wet0:0.00} -> {laid.P.Wet:0.00}; left out {out0:0.00} -> {(outside != null ? outside.P.Wet : 0f):0.00}");

            // 8. WIND: a match blows out at an open fire place; a snow wall upwind (the one grid) shelters it
            var openSpot = fireAt + Vector3.Cross(Vector3.up, tw) * 14f; openSpot = new Vector3(openSpot.x, 0f, openSpot.z);
            Stand(r, openSpot - tw * 1.8f, openSpot);
            var place = r.NewFirePlace(false); var pAt = r.FirePos(place);
            place.B.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet)); place.B.Add(FuelPiece.Wood(set.branch.x, set.branch.y, set.deadWet));
            yield return Settle(0.4f); r.Step(0.02f);
            float sh0 = place.Shelter; var blown = r.StrikeMatch();
            Expect(blown == Burn.LightResult.Lit, $"in the open (shelter {sh0:0.00}, {wind:0.0} m/s) the match still lights the lay (FIRE-PLAY-3: wind never eats a match): {blown}");
            var side = Vector3.Cross(Vector3.up, tw);
            for (int k = -3; k <= 3; k++) { var q = pAt - tw * 1.1f + side * (k * 0.45f); snow.Field.Pile(q.x, q.z, 0.7f, 1.3f); }
            snow.Field.WriteAll(); yield return Settle(0.4f); r.Step(0.02f);
            float sh1 = place.Shelter; bool keptOpen = place.B.LitCount > 0; var lit = keptOpen ? Burn.LightResult.Lit : r.StrikeMatch(); // FIRE-PLAY-3: the open-air match lit it; struck again behind the wall only if the wind put the lay out
            Log($"the lay lit in the open {(keptOpen ? "kept burning" : "went out in the wind")} while the wall went up");
            Expect(sh1 > sh0 + 0.3f && lit == Burn.LightResult.Lit, $"behind a snow wall (shelter {sh1:0.00}, wind at the fire {place.B.WindAt(b, new FireWeather(wind, sh1)):0.0} m/s): {lit}, {r.Matches} matches left");
            for (float t = 0f; t < 120f / b.Clock && place.B.Size < FireSize.Small; t += 0.1f) r.Step(0.1f); float smallKw = place.B.Kw; // burn clock: up to two burn-minutes, until it is a small fire (the snow step below needs one)
            yield return Settle(1.5f);
            Shot("04_snow_wall_shelters_a_small_fire", pAt + tw * 2.5f + side * 1.5f + Vector3.up * 1.3f, pAt + Vector3.up * 0.2f);

            // 9. THROWN SNOW: three shovels on the small fire
            Stand(r, pAt + tw * 1.4f, pAt); float before = place.B.Kw; float kg = 0f; for (int k = 0; k < 3; k++) kg += r.ThrowSnow();
            Game(r, 30f);
            Expect(place.B.Kw < before * 0.5f || place.B.Size <= FireSize.Ember, $"{kg:0.0} kg of snow thrown: {before:0.0} -> {place.B.Kw:0.0} kW, {place.B.Size}");

            // 10. DEEP SNOW: a fire with no base melts a pit in the one grid and drowns; one on stones keeps going
            // a calm spell and a fresh box of matches: this step is about the pit, not the lighting (step 8 did that)
            r.SceneS = 0f; r.Matches += 2; yield return Frames(4);
            Vector3 deep = fireAt; float dd = 0f;
            for (float z = g.Origin.y + 20f; z < g.Origin.y + g.SizeZ - 20f; z += 2f)
                for (float x = g.Origin.x + 20f; x < g.Origin.x + g.SizeX - 20f; x += 2f) { float d = snow.Field.DepthAt(x, z), d2 = snow.Field.DepthAt(x + side.x * 3f, z + side.z * 3f); if (d > dd && d < 1.2f && d2 > 0.4f && d2 < 1.2f) { dd = d; deep = new Vector3(x, 0f, z); } }
            var fires = new FireRig.WorldFire[2]; float[] depth0 = new float[2], surf0 = new float[2];
            for (int k = 0; k < 2; k++)
            {
                var at = deep + side * (k * 3f); Stand(r, at - tw * 1.8f, at);
                var f = r.NewFirePlace(k == 1); fires[k] = f; // kindling first below: one twig will not take a branch
                foreach (var p in new[] { set.twig, set.twig, set.twig, set.branch, set.branch, set.log }) f.B.Add(FuelPiece.Wood(p.x, p.y, set.deadWet));
                f.B.Strike(b, ref r.Matches, new FireWeather(0f));
                depth0[k] = snow.Field.DepthAt(f.B.At.x, f.B.At.y); surf0[k] = g.SurfaceHeight(f.B.At.x, f.B.At.y);
            }
            for (int m = 0; m < 45 * 12; m++) { r.SceneS = 0f; Game(r, 5f); foreach (var f in fires) if (f.B.WoodKg < 1.5f && f.B.Alive) f.B.Add(FuelPiece.Wood(set.branch.x, set.branch.y, set.deadWet)); } // melt is on game seconds: 45 game min, fed every 5 s (was every minute) so the burn clock does not starve it
            snow.Field.WriteAll(); yield return Settle(1.5f);
            float melt0 = depth0[0] - snow.Field.DepthAt(fires[0].B.At.x, fires[0].B.At.y), drop0 = surf0[0] - g.SurfaceHeight(fires[0].B.At.x, fires[0].B.At.y);
            g.Nearest(fires[0].B.At.x, fires[0].B.At.y, out int ii, out int jj);
            Expect(melt0 > 0.05f && Mathf.Abs(g.SnowAt(ii, jj) - snow.Field.DepthAt(fires[0].B.At.x, fires[0].B.At.y)) < 1e-5f && drop0 > 0.05f,
                $"45 min on {depth0[0] * 100f:0} cm of snow, no base: a pit {melt0 * 100f:0} cm deep in the one grid (the surface the walker stands on is {drop0 * 100f:0} cm lower): " + Info(fires[0], b));
            Expect(fires[1].B.Kw > fires[0].B.Kw && fires[0].B.PoolKg > fires[1].B.PoolKg,
                $"on stones beside it: " + Info(fires[1], b));
            var pit = r.FirePos(fires[0]);
            Shot("05_melt_pit_no_base_vs_stones", pit - tw * 2.5f - side * 1.2f + Vector3.up * 2.2f, pit + side * 1.5f);

            // 11. OIL AND THE PLATE: 2 litres under the plate; shots until one strikes a spark; dry wood near it catches
            var plate = r.PlateAt; var spill = r.PourOilAt(plate, 2f);
            var logAt = plate + side * (spill.S.Radius + 0.6f); var near = r.Drop(logAt, FuelPiece.Wood(set.branch.x, set.branch.y, set.deadWet), "branch");
            Stand(r, plate - tw * 6f, plate); yield return Frames(2);
            int shots = 0; bool caught = false; var cam = one.Valley.Camera.Cam.transform;
            while (!caught && shots < 20)
            {
                shots++; var from = cam.position; var aim = plate + Vector3.up * 1.55f;
                caught = r.Shoot(new Ray(from, (aim - from).normalized), out var what); if (shots == 1) Log($"first shot struck: {what}");
            }
            Expect(caught && spill.S.Lit, $"oil lit by a spark off the plate after {shots} shots");
            int fires0 = r.Fires.Count;
            for (int k = 0; k < 6; k++) { r.Step(1f); yield return Settle(0.55f); }
            Expect(spill.S.Kw > 100f && !r.Wood.Contains(near), $"burning oil {spill.S.Kw:0} kW, {spill.S.Litres:0.00} l left; the dry branch beside it caught (fires {fires0} -> {r.Fires.Count})");
            Shot("06_oil_fire_soot", plate - tw * 5f + side * 2f + Vector3.up * 2f, plate + Vector3.up * 0.8f);

            // 12. THE FLAME HURTS
            // burn clock: the main fire was left alone through 45 game min of the pit step (36 burn-hours at x48) and is out; build it up again first
            if (main.B.Size < FireSize.Steady)
            {
                foreach (var p in new[] { set.twig, set.twig, set.twig, set.branch, set.branch, set.log, set.log }) main.B.Add(FuelPiece.Wood(p.x, p.y, set.deadWet));
                int mm = 1; main.B.Strike(b, ref mm, new FireWeather(0f));
                for (float t = 0f; t < 600f / b.Clock && main.B.Size < FireSize.Steady; t += 0.1f) r.Step(0.1f);
                Log("the main fire went out while left alone; built up again: " + Info(main, b));
            }
            Stand(r, fireAt, fireAt + tw); r.Step(0.5f);
            Expect(r.HurtNow > 0f, $"standing in the main fire hurts: {r.HurtNow:0.0} a second ({Info(main, b)})");

            // 13. NIGHT AT THE FIRE (still + video): put a damp branch on, then a shovel of snow
            one.Clock.Set(day + 4f * 60f); Stand(r, fireAt - tw * 2.2f, fireAt); yield return Settle(2f);
            Shot("07_night_steady_fire", fireAt - tw * 3.2f + side * 1.2f + Vector3.up * 1.7f, fireAt + Vector3.up * 0.4f);
            float oldCap = Time.captureDeltaTime; Time.captureDeltaTime = 1f / 30f; videoN = 0; captions.Clear(); lastCaption = "";
            for (int k = 0; k < 150; k++) { yield return null; Grab($"{one.Clock.Face}  night, a steady fire   feels like {snow.ShownFeltC:0} C"); }
            var wetB = Nearest(r, fireAt, l => l.P.Wet > b.burnWet && l.Kind != "log");
            if (wetB != null) { Carry(r, wetB); Stand(r, fireAt - tw * 1.4f, fireAt); r.IntoFire(); }
            for (int k = 0; k < 180; k++) { yield return null; Grab($"{one.Clock.Face}  a damp branch on: it steams and smokes"); }
            r.ThrowSnow(); r.ThrowSnow();
            for (int k = 0; k < 210; k++) { yield return null; Grab($"{one.Clock.Face}  two shovels of snow: hiss, steam"); }
            Time.captureDeltaTime = oldCap;
            System.IO.File.WriteAllLines(VideoFrames + "captions.txt", captions);
            Log($"video frames: {videoN} in {VideoFrames}; after the snow: " + Info(main, b));

            // 14. START OVER (R): one fire in embers again
            one.StartOver(); give = Time.realtimeSinceStartup + 60f;
            yield return Frames(3); while (!r.Ready && Time.realtimeSinceStartup < give) yield return null; yield return Frames(3);
            Expect(r.Fires.Count == 1 && r.Fires[0].B.Size == FireSize.Ember && r.Matches == b.startMatches && !r.TreeDown, "start over: one fire in embers, four matches, the tree standing");

            // 15. FIRELIGHT AT NIGHT: ember, small, steady, big; the light grows with the fire and is red at ember
            var f0 = r.Fires[0]; fireAt = r.FirePos(f0); one.Clock.Set(day + 4f * 60f); Stand(r, fireAt - tw * 2.2f, fireAt);
            r.SceneS = 0f; snow.Weather.WindAdd = set.windStartMs;
            var camAt = fireAt - tw * 4.5f + side * 2f + Vector3.up * 1.8f; var lookAt = fireAt + Vector3.up * 0.3f;
            var lights = new List<string>(); float lastI = -1f; bool grows = true; Color emberCol = Color.white;
            foreach (var (name, add, mins, want) in new (string, string[], float, FireSize)[] {
                ("09_night_ember", new string[0], 0f, FireSize.Ember),
                ("10_night_small", new[] { "twig", "twig", "twig", "branch" }, 1f, FireSize.Small),
                ("11_night_steady", new[] { "branch", "branch", "branch" }, 3f, FireSize.Steady),
                ("12_night_big", new[] { "log", "log", "log" }, 10f, FireSize.Big) })
            {
                foreach (var k in add) { var sz = k == "twig" ? set.twig : k == "branch" ? set.branch : set.log; f0.B.Add(FuelPiece.Wood(sz.x, sz.y, set.deadWet)); }
                Game(r, mins * 60f / b.Clock); one.Clock.Set(day + 4f * 60f); yield return Settle(1.5f); // burn clock: burn-minutes
                var lamp = f0.V.Lamp; float li = lamp.enabled ? lamp.intensity : 0f;
                if (want == FireSize.Ember) emberCol = lamp.color;
                if (li <= lastI) grows = false; lastI = li;
                lights.Add($"{name.Substring(9)} {f0.B.Size} {f0.B.Kw:0.0} kW: light {li:0.00} range {lamp.range:0.0} m");
                Expect(name == "11_night_steady" ? f0.B.Size >= want : f0.B.Size == want, $"{name}: {Info(f0, b)}"); // FIRE-PLAY-3: three branches now catch at once on a small fire: Steady or Big
                Shot(name, camAt, lookAt);
            }
            Expect(grows && emberCol.r > emberCol.g * 2.5f, "firelight follows the fire (" + string.Join("; ", lights) + $"), ember light red ({emberCol.r:0.00},{emberCol.g:0.00},{emberCol.b:0.00})");

            // 16. TRUNK8 LIVE START (the scene's own start): morning, a live fire safe to leave for one trip, the dry pile with a round
            set.liveStart = true; one.StartOver(); give = Time.realtimeSinceStartup + 60f;
            yield return Frames(3); while (!r.Ready && Time.realtimeSinceStartup < give) yield return null; yield return Frames(3);
            var lf = r.Fires[0]; int dryL = 0, pileRounds = 0; foreach (var l in r.Wood) if (l.P.Wet <= b.burnWet) { dryL++; if (l.Kind == "round") pileRounds++; }
            Expect(r.Fires.Count == 1 && lf.B.Kw >= b.steadyKw && Mathf.Abs(one.Clock.HourNow - set.liveStartHour) < 0.25f && pileRounds == set.dryPileRounds && dryL == set.dryPileTwigs + set.dryPileLogs + set.dryPileRounds,
                $"live start {one.Clock.Face}: {Info(lf, b)}; dry pile {dryL} with {pileRounds} round");
            var curve = new List<string>(); float at4 = 0f; bool alive8 = false;
            for (int m = 1; m <= 8; m++) { Game(r, 60f, 1f); curve.Add($"{m}m {lf.B.Kw:0}"); if (m == 4) at4 = lf.B.Kw; if (m == 8) alive8 = lf.B.Alive && lf.B.Kw > 0f; }
            Expect(at4 >= 7f && alive8, "left alone (the scene's wind rising): " + string.Join(", ", curve) + " kW");
            Done(0);
        }
    }
}
