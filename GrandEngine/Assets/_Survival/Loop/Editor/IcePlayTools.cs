using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.IcePlay;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // ENV-1: Survival_IcePlay = the one world's rigs on the ice pad (IceHost). IceGate (WINDOWED) checks for bugs only; IceFireGate the fire at its
    // real speed; IceTwo two Plays in one editor session.
    public static partial class LoopTools
    {
        public const string IceScenePath = Root + "/Loop/IcePlay/Scenes/Survival_IcePlay.unity";
        const string IceDir = Root + "/Loop/IcePlay/Settings";
        static T IceAsset<T>(string name, System.Func<T> make) where T : ScriptableObject
        {
            Directory.CreateDirectory(Path.GetFullPath(IceDir)); var p = IceDir + "/" + name + ".asset"; var a = AssetDatabase.LoadAssetAtPath<T>(p);
            if (!a) { a = make(); a.name = name; AssetDatabase.CreateAsset(a, p); AssetDatabase.SaveAssets(); } return a;
        }
        [MenuItem("Survival/Loop/Make Survival_IcePlay")]
        public static void MakeIcePlay()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(IceScenePath)));
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            var ice = IceAsset("IceSettings", ScriptableObject.CreateInstance<IceSettings>);
            // the night scene's own numbers, on a copy: no trees on the pad, no snow falling, calm; the cold as it is in the game
            var ns = IceAsset("IceNight", () => { var n = Object.Instantiate(Night()); n.standTrees = 0; n.snagM = new float[0]; n.startKit = new List<string> { "axe", "matches" }; n.freeDay = false; n.hardWeather = false; n.mild.fallCmH = 0f; n.mild.windMs = 1f; n.freshLooseM = 0f; n.startMinAfterDawn = 8f; return n; });
            var day = NightSceneTools.Day(); var ls = Settings();
            if (!v || !m || !s || !d || !fs || !day || !ns || !ls || !anim) { Debug.LogError("ICE scene: missing settings"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Ice pad").AddComponent<IceHost>(); root.EditorSet(v, ice);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root); dig.ShowHelp = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(root, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls;
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls;
            var sfx = System.Type.GetType("GE.Survival.Camp.LoopSfx, GE.Survival.Camp"); if (sfx != null) fire.gameObject.AddComponent(sfx);
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim);
            var sw = new GameObject("SwarmRig").AddComponent<SwarmRig>(); var life = sw.gameObject.AddComponent<SwarmLife>();
            one.InputOn = false; dig.UseInput = false; dig.Stowed = true;
            var gun = fire.gameObject.AddComponent<LoopGun>(); gun.makeRange = false;
            var grid = fire.gameObject.AddComponent<GridBuild>();
            var field = new GameObject("Ice").AddComponent<IceField>(); var panel = field.gameObject.AddComponent<IcePanel>();
            foreach (var o in new Object[] { root, move, snow, dig, one, fire, nsc, cb, loop, inv, craft, mq, sw, life, gun, grid, field, panel }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, IceScenePath);
            Debug.Log("ICE scene written: " + IceScenePath);
        }
        static void IceGo(IEnumerator job)
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); Application.logMessageReceived += OnLog;
            MakeIcePlay(); EditorSceneManager.OpenScene(IceScenePath); jobs.Clear(); jobs.Push(job); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void IceGate() => IceGo(IceRun());
        public static void IceStills() => IceGo(IceStillsRun());
        public static void IceFireGate() => IceGo(IceFireRun());

        static IceField F; static IcePanel P; static IceHost Pad;
        static IEnumerator IceUp()
        {
            float t = Time.time; while ((!(P = Object.FindAnyObjectByType<IcePanel>()) || !P.Started || !SwarmRig.I || SwarmRig.I.Host == null || !C) && Time.time - t < 60f) yield return null;
            F = Object.FindAnyObjectByType<IceField>(); Pad = Object.FindAnyObjectByType<IceHost>(); Check(P && P.Started, $"0: the scene came up after {Time.time - t:0} s"); yield return Seconds(1.5f); Time.captureFramerate = 30; GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return Seconds(0.5f);
        }
        static Vector3 On(float x, float z) => new Vector3(x, Pad.Ground.SurfaceHeight(x, z), z);
        static IEnumerator Put(float x, float z, float yaw) { O.Move.Place(On(x, z), yaw); O.Valley.Camera.ResetView(yaw); C.Warmth = 100f; yield return Seconds(0.4f); }
        // a flat sheet of this thickness over the whole pond and river (the mouth still open)
        static void Flat(float cm) { F.S.edgeCm = F.S.middleCm = F.S.riverCm = cm; F.NewIce(); }
        static void Normal() { JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Pad.ice), F.S); F.NewIce(); }
        static float Real => Time.realtimeSinceStartup;

        static IEnumerator IceRun()
        {
            yield return IceUp(); if (fails.Count > 0) { Done(); yield break; }
            var pl = O.Valley.Player; var g = Pad.Ground; var rig = SwarmRig.I; var cam = O.Valley.Camera;
            // ===== 0. the pad =====
            float Cm(float x, float z) { g.Nearest(x, z, out int i, out int j); return g.IceAt(i, j) * 100f; }
            float mid = 0f, thinnest = 99f; for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++) { float x = g.Origin.x + i * 0.5f, z = g.Origin.y + j * 0.5f, c = g.IceAt(i, j) * 100f; if (IceHost.PondIn(x, z) > 0f && c > 0f) { mid = Mathf.Max(mid, c); thinnest = Mathf.Min(thinnest, c); } }
            Check(Mathf.Abs(mid - 30f) < 1.5f && thinnest < 6.5f && Mathf.Abs(Cm(-30f, -26f) - 15f) < 0.1f && Cm(20f, -26f) == 0f, $"0: pond {thinnest:0.0} to {mid:0.0} cm, river west {Cm(-30f, -26f):0.0} cm, east {Cm(20f, -26f):0.0} (open)");
            float camp = FlatD(N.Camp, new Vector3(IceHost.Mouth.x, 0f, IceHost.Mouth.y)); Check(camp > 34f && camp < 46f, $"0: the camp fire is {camp:0} m from the mouth, {W.W.Groups.Sum(q => q.Kw):0.0} kW");

            bool only4 = System.Environment.GetEnvironmentVariable("ICE_ONLY") == "4"; // a quick run of part 4 alone, 32 crossings (the slow-frame hunt)
            if (!only4 && System.Environment.GetEnvironmentVariable("ICE_ONLY") != "6")
            {
            // ===== 1. each weight on each thickness (hand-made table: s silent, c creaks, b breaks) =====
            var who = new[] { ("he, no pack", 80f), ("he, full pack", 180f), ("a small machine", 60f), ("the sled", 120f), ("a breaker", 2000f), ("the crawler", 4000f) };
            var cms = new[] { 5f, 6f, 15f, 30f }; var want = new[] { "csss", "bbss", "ssss", "bcss", "bbbs", "bbbb" };
            for (int c = 0; c < 4; c++)
                for (int k = 0; k < who.Length; k++)
                {
                    Flat(cms[c]); F.ClearBlocks(); rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject);
                    F.S.packFill = 0f; yield return Put(20f, 8f, 0f); int cr = F.Creaks, ck = F.Cracks, br = F.Breaks; var at = On(-26f, 16f); if (Cm(at.x, at.z) < cms[c] - 0.6f) Check(false, $"1: the test spot is {Cm(at.x, at.z):0.0} cm, not {cms[c]:0}");
                    float crackT = -1f, breakT = -1f, t = Time.time;
                    if (k < 2) { F.S.packFill = k == 1 ? 500f : 0f; O.Move.Place(at, 0f); }
                    else if (k == 2) { rig.Frozen = true; rig.Spawn(at, 0f); }
                    else if (k == 4) { var b = SwarmBreaker.Make(at, Vector3.forward); b.settings.walkMs = 0.01f; b.settings.chargeFromM = 0f; }
                    else F.AddBlock(k == 3 ? IceField.Body.Sled : IceField.Body.Crawler, at, Vector3.forward, 0f);
                    while (Time.time - t < 2.6f) { if (crackT < 0f && F.Cracks > ck) crackT = Time.time; if (breakT < 0f && F.Breaks > br) breakT = Time.time; yield return null; }
                    string got = F.Breaks > br ? "b" : F.Creaks > cr ? "c" : "s"; float gap = breakT - crackT;
                    Check(got == want[k].Substring(c, 1) && (got != "b" || Mathf.Abs(gap - 1.2f) < 0.1f), $"1: {who[k].Item1} ({who[k].Item2:0} kg) on {cms[c]:0} cm (holds {3.5f * cms[c] * cms[c]:0}): {(got == "b" ? $"cracked, broke {gap:0.00} s later" : got == "c" ? "creaked, held" : "silent")}");
                    rig.Frozen = false;
                }
            F.ClearBlocks(); rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject); F.S.packFill = 0f;

            // ===== 2. he steps back in time; a landing =====
            Flat(6f); F.S.packFill = 500f; yield return Put(20f, 8f, 0f); { int ck = F.Cracks, br = F.Breaks; yield return Put(-26f, 16f, 0f); float t = Time.time; while (F.Cracks == ck && Time.time - t < 2f) yield return null; yield return Seconds(0.5f); O.Move.Place(On(20f, 8f), 0f); yield return Seconds(2f); Check(F.Cracks > ck && F.Breaks == br, $"2: it cracked, he was off it 0.5 s later: no hole ({F.Breaks - br})"); }
            F.S.packFill = 0f; Flat(6f); yield return Put(-26f, 16f, 0f); yield return Seconds(1.5f); pl.Wet = 0f; { int br = F.Breaks, la = F.Landings, cr = F.Creaks; float dry = pl.Wet, hp = C.Health; yield return GateInput.Tap(Key.Space); yield return Seconds(3f); Check(F.Landings == la + 1 && F.Breaks == br + 1, $"2: he stands silent on 6 cm, jumps once: landings {F.Landings - la}, holes {F.Breaks - br} ({F.Why})"); Check(pl.Wet > dry + 0.2f && C.Health > hp - 3f && !C.Dying, $"2: he is in the water: wet {dry:0.00} -> {pl.Wet:0.00}, health {hp:0} -> {C.Health:0}, feet {pl.transform.position.y:0.00} m"); }
            Flat(15f); yield return Put(-26f, 16f, 0f); yield return Seconds(1f); { int br = F.Breaks, cr = F.Creaks; yield return GateInput.Tap(Key.Space); yield return Seconds(2.5f); Check(F.Breaks == br && F.Creaks == cr, "2: a jump on 15 cm: silent, holds"); }

            // ===== 3. climbing out: 8 holes in the pond and the river, eight ways, the real keys =====
            Normal(); int stuck = 0; string outs = "";
            for (int k = 0; k < 48; k++)
            {
                bool river = k % 2 == 1; var at = river ? On(-46f + k * 0.65f, -26f + (k % 5 - 2) * 0.8f) : On(-26f + k * 0.25f, 16f); F.NewIce(); yield return Put(at.x, at.z, k * 7.5f);
                F.Hole(new List<Vector3> { new Vector3(at.x, 1.3f, at.z) }, "the gate"); yield return Seconds(1f); float low = pl.transform.position.y; float yaw = k * 7.5f; int co = F.ClimbedOut; cam.ResetView(yaw);
                float t = Time.time; while (Time.time - t < 12f && (pl.transform.position.y < IceHost.Level - 0.1f || !pl.Grounded)) { GateInput.Hold(Key.W, true); yield return null; }
                GateInput.Hold(Key.W, false); bool ok = pl.transform.position.y > IceHost.Level - 0.1f; if (!ok || low > IceHost.Level - 0.3f) stuck++; outs += $" {(river ? "river" : "pond")} {yaw:0} deg: from {low:0.00} m {(ok ? $"{Time.time - t:0.0} s" : $"STUCK at {pl.transform.position}, the hole at {at}, grounded {pl.Grounded}, climbs {F.ClimbedOut - co}, {F.OutNote}")};"; yield return Seconds(0.5f);
            }
            Check(stuck == 0, $"3: 48 holes, one every 7.5 degrees, out by holding W only, {stuck} stuck:{outs}"); C.Health = 100f;
            if (stuck > 0) Shot("ice_stuck", null, null, "ENV-1: where he could not get out");

            // ===== 3b. every creak is seen: he stands still on ice that creaks, by night: the lines flash each time =====
            Flat(6f); F.S.packFill = 180f; yield return Put(-26f, 16f, 0f); yield return Seconds(0.5f); { int c0 = F.Creaks, l0 = F.Look.Lines, f0 = F.Look.Flashes; yield return Seconds(6f); Check(F.Creaks - c0 >= 3 && F.Look.Flashes - f0 >= F.Creaks - c0 - 1, $"3b: 6 s still on creaking ice: {F.Creaks - c0} creaks, {F.Look.Flashes - f0} flashes of the lines there"); } F.S.packFill = 0f;
            }

            if (System.Environment.GetEnvironmentVariable("ICE_ONLY") == "6") goto six;
            // ===== 4. twenty machines over the river's ice: he waits on the north bank; or he walks over it in front of them =====
            int walked = 0, bed = 0; var ms = new List<float>(); var iceMs = new List<float>(); float swMs = 0f; int fell = 0; int nr = only4 ? 16 : 4; F.WorstMs = 0f; int gc0 = System.GC.CollectionCount(0), since = 999, slow = 0; float hitch = 0f;
            var rec = new[] { "PlayerLoop", "EditorLoop", "GC.Collect", "Shader.CreateGPUProgram", "Gfx.WaitForPresentOnGfxThread", "Physics.Simulate", "Camera.Render" }.Select(q => (q, r: Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, q))).ToArray(); var rec2 = new[] { ("GC.Collect", Unity.Profiling.ProfilerCategory.Memory), ("Shader.CreateGPUProgram", Unity.Profiling.ProfilerCategory.Render), ("Gfx.WaitForPresentOnGfxThread", Unity.Profiling.ProfilerCategory.Render), ("Physics.Simulate", Unity.Profiling.ProfilerCategory.Physics), ("Inl_UniversalRenderPipeline.RenderSingleCameraInternal", Unity.Profiling.ProfilerCategory.Render) }.Select(q => (q: q.Item1, r: Unity.Profiling.ProfilerRecorder.StartNew(q.Item2, q.Item1))).ToArray();
            foreach (float patch in new[] { 8f }) for (int way = 0; way < 2; way++)
                {
                    int runs = 0; string runsS = "";
                    for (int r = 0; r < nr; r++)
                    {
                        Normal(); F.S.patchM = patch; rig.Clear(); float x = -44f + r % 4 * 8f; since = 999; yield return Put(x, way == 0 ? -14f : -33f, 0f); int d0 = F.Drowned, h0 = F.Holes, ck0 = F.Cracks;
                        if (way == 0) P.Send20(); else rig.SpawnGroup(new Vector3(x, 0f, -43f), Vector3.forward, 20, SwarmRig.Shape.Clump); yield return Seconds(0.2f); int n0 = rig.Alive, most = 0; float t = Time.time, last = Real, peak = 0f; bool shot = false, wetHim = false; pl.Wet = 0f;
                        while (Time.time - t < 24f)
                        {
                            C.Health = 100f; C.Warmth = 100f; GateInput.Hold(Key.W, way == 1 && pl.transform.position.z < -15f); wetHim |= pl.WaterHere > 0.1f; int onIce = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var p = rig.Pos[k]; if (F.Open(p)) walked++; else if (g.HasWater(Ix(g, p.x), Iz(g, p.z))) { onIce++; if (p.y < IceHost.Level - 0.15f) bed++; } }
                            most = Mathf.Max(most, onIce); foreach (var q in F.Patches) peak = Mathf.Max(peak, q.Share); float now = Real; ms.Add((now - last) * 1000f); last = now; iceMs.Add(F.Ms); since++;
                            if (ms[ms.Count - 1] > 50f) { slow++; hitch = Mathf.Max(hitch, ms[ms.Count - 1]); Debug.Log($"LOOPC measure slow frame {ms[ms.Count - 1]:0} ms, {since} frames after a still, {Time.time - t:0.0} s in: the ice {F.Ms:0.0}, the swarm {rig.UpdateMs:0.0}, holes so far {F.Holes - h0}, GC +{System.GC.CollectionCount(0) - gc0} (last frame: {string.Join(", ", rec.Concat(rec2).Where(q => q.r.Valid && q.r.LastValue > 1000000).Select(q => $"{q.q} {q.r.LastValue / 1e6:0.0}"))})"); }
                            gc0 = System.GC.CollectionCount(0); swMs = Mathf.Max(swMs, rig.UpdateMs);
                            if (!shot && F.Cracks > ck0 && r < 2) { shot = true; Shot($"ice_machines_crack_{way}", new Vector3(x + 7f, 4.5f, -15f), new Vector3(x, -0.1f, -25f), $"ENV-1: twenty machines on the river ice, cracking (adds up over {patch:0} m)"); last = Real; since = 0; }
                            yield return null;
                        }
                        GateInput.Hold(Key.W, false); if (F.Holes > h0) { runs++; if (r < 2) Shot($"ice_machines_hole_{way}", new Vector3(x + 7f, 4.5f, -15f), new Vector3(x, -0.1f, -25f), "ENV-1: the hole after them"); } fell += F.Drowned - d0; runsS += $" most on the ice {most}, peak {peak * 100f:0}%, {F.Drowned - d0} of {n0} fell in{(wetHim ? ", he too" : "")};";
                    }
                    Debug.Log($"LOOPC measure 4: adds up over {patch:0} m, {(way == 0 ? "he waits on the bank" : "he walks over it in front of them")}: broke {runs} of {nr}:{runsS}");
                }
            Check(walked == 0 && bed == 0, $"4: small machines seen alive in open water: {walked}, on the bed: {bed} (every machine, every frame, {nr * 2} x 24 s)"); Check(fell > 0, $"4: {fell} fell in over the {nr * 2} runs");
            ms.Sort(); iceMs.Sort(); Check(iceMs[iceMs.Count * 99 / 100] < 1.5f, $"4: the ice's own work: middle {iceMs[iceMs.Count / 2]:0.00}, 99 of 100 under {iceMs[iceMs.Count * 99 / 100]:0.00}, worst {iceMs[iceMs.Count - 1]:0.00} ms; the swarm's worst {swMs:0.00}; whole frame in the editor: middle {ms[ms.Count / 2]:0.0}, 95 of 100 under {ms[ms.Count * 95 / 100]:0.0}, worst {ms[ms.Count - 1]:0} ms");
            foreach (var q in rec.Concat(rec2)) q.r.Dispose(); Debug.Log($"LOOPC measure the ice's slowest frame: {F.WorstNote}; whole frames over 50 ms: {slow} of {ms.Count}, worst {hitch:0}"); { var sw = System.Diagnostics.Stopwatch.StartNew(); F.NewIce(); double a = sw.Elapsed.TotalMilliseconds; yield return null; Debug.Log($"LOOPC measure new ice over the whole pad: {a:0.0} ms, then {F.Look.UploadMs:0.0} ms to the card"); }
            if (only4) { Done(); yield break; }
            // the river's open half: they must go round, never through
            Normal(); rig.Clear(); yield return Put(20f, -14f, 180f); { int d0 = F.Drowned, w0 = 0; rig.SpawnGroup(new Vector3(20f, 0f, -42f), Vector3.forward, 20, SwarmRig.Shape.Clump); float t = Time.time, near = 99f; while (Time.time - t < 30f) { C.Health = 100f; C.Warmth = 100f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { if (F.Open(rig.Pos[k])) w0++; near = Mathf.Min(near, FlatD(rig.Pos[k], pl.transform.position)); } yield return null; } Check(w0 == 0, $"4: across the open river from 20 machines, 30 s: {w0} in the water, {F.Drowned - d0} fell in through thin ice further along, the nearest came to {near:0.0} m, {rig.Alive} alive"); }
            rig.Clear();

            // ===== 5. a breaker goes through the river ice and wades out =====
            Normal(); yield return Put(-34f, -13f, 180f); { var b = P.SendBreaker(); float t = Time.time; int br = F.Breaks, ck = F.Cracks; while (Time.time - t < 12f) { C.Health = 100f; C.Warmth = 100f; yield return null; } Debug.Log($"LOOPC measure 5: a breaker that charges over the river (12 m at {b.settings.chargeMs:0} m/s): cracks {F.Cracks - ck}, breaks {F.Breaks - br}, now {b.Now} at {b.transform.position}"); Object.Destroy(b.gameObject); yield return null; }
            Normal(); yield return Put(-34f, -9.5f, 180f); { var b = SwarmBreaker.Make(On(-34f, -34f), Vector3.forward); float t = Time.time, low = 9f; bool outAgain = false; int br = F.Breaks; while (Time.time - t < 45f && !outAgain) { C.Health = 100f; C.Warmth = 100f; float y = b.transform.position.y; low = Mathf.Min(low, y); if (low < IceHost.Level - 0.3f && y > IceHost.Level - 0.05f && b.transform.position.z > -21f) outAgain = true; yield return null; } Check(F.Breaks > br && low < IceHost.Level - 0.3f && outAgain && b.Now != SwarmBreaker.State.Dead, $"5: the breaker broke through ({F.Breaks - br} breaks), stood at {low:0.00} m, {(outAgain ? $"was out on the north bank after {Time.time - t:0} s" : $"NOT out: at {b.transform.position}, {b.Now}")}"); if (b) Object.Destroy(b.gameObject); yield return null; }

            // ===== 6. blasts and the axe =====
            six: Normal(); { yield return Put(-26f, 22f, 0f); int bh = F.BlastHoles; var gun = Object.FindAnyObjectByType<LoopGun>(); var blow = typeof(LoopGun).GetMethod("Blow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); blow.Invoke(gun, new object[] { On(-24f, 12f), 3f, 30f, false, 1f, null, -1 }); yield return null; Check(F.BlastHoles == bh + 1 && F.Open(On(-24f, 12f)), $"6: the launcher's blast (its own code called, not shot by hand) opens 30 cm: {F.Why}"); }
            { var gun = Object.FindAnyObjectByType<LoopGun>(); Normal(); yield return Put(-26f, 16f, 0f); int ah = F.AxeHoles; int tries = 0; while (gun.FrameNow != GunFrame.Axe && tries++ < 4) yield return GateInput.Tap(Key.Digit3); bool axe = gun.FrameNow == GunFrame.Axe; yield return GateInput.LookAt(cam, On(-26f, 17.3f)); for (int k = 0; k < 4 && F.AxeHoles == ah; k++) { yield return GateInput.Click(); yield return Seconds(1.6f); } Check(axe && F.AxeHoles == ah + 1, $"6: his axe (the gun's axe frame: {axe}) on the ice in front of him: {F.AxeHoles - ah} hole ({F.Why})"); }
            // the shovel (SYS-ENV-1 line 60). The loop gives him none yet, so the gate puts the dig rig's own shovel in his hands and holds its button
            {
                Normal(); F.NewIce(); yield return Put(-20f, 16f, 0f); var dig = O.Dig; var craft = Object.FindAnyObjectByType<LoopCraft>(); craft.enabled = false; var kit = Object.FindAnyObjectByType<NightScene>().settings.startKit; kit.Add("shovel"); bool ui = dig.UseInput, st = dig.Stowed; dig.UseInput = false; dig.Stowed = false; dig.SelectTool(Dig2Tool.Shovel); yield return GateInput.LookAt(cam, On(-20f, 17.3f)); int sw0 = dig.Swings; int h0 = F.Holes, s0 = F.ShovelHoles; float ts = Time.time;
                dig.Hold = true; while (F.ShovelHoles == s0 && Time.time - ts < 5f) yield return null; dig.Hold = false; yield return Seconds(1f); Check(F.ShovelHoles == s0 + 1 && F.Holes == h0 + 1, $"6: the shovel on bare ice in front of him: {F.ShovelHoles - s0} hole ({F.Why}); swings {dig.Swings - sw0}, aim {dig.HasAim} in reach {dig.AimInReach} at {dig.AimPoint}, hit {dig.LastImpact}, tool {dig.Tool}");
                kit.Remove("shovel"); dig.SelectTool(Dig2Tool.Axe); dig.UseInput = ui; dig.Stowed = st; craft.enabled = true;
            }
            Check(errors == 0, $"errors so far {errors} {firstError}");
            Done();
        }
        static int Ix(GroundData g, float x) => Mathf.Clamp(Mathf.RoundToInt((x - g.Origin.x) / g.Cell), 0, g.Nx - 1); static int Iz(GroundData g, float z) => Mathf.Clamp(Mathf.RoundToInt((z - g.Origin.y) / g.Cell), 0, g.Nz - 1);

        // the warning from his own camera: silent, creak, crack, hole; by day and at night with a fire near
        static IEnumerator IceStillsRun()
        {
            yield return IceUp(); if (fails.Count > 0) { Done(); yield break; }
            var cam = O.Valley.Camera; Shot("ice_0_pad", new Vector3(20f, 52f, -62f), new Vector3(-6f, 0f, 0f), "ENV-1: the pad from above");
            for (int n = 0; n < 2; n++)
            {
                P.SetNight(n == 1); string w = n == 1 ? "night, a camp fire 5 m off" : "day"; Normal(); Flat(6f); F.S.packFill = 0f; yield return Put(-26f, 16f, 40f); cam.Pitch = 22f; if (n == 1) P.LayFire(new Vector3(-22f, 0f, 19f), true); F.S.fireThins = false; yield return Seconds(n == 1 ? 25f : 3f); C.Warmth = 100f; cam.Pitch = 22f; yield return null;
                Shot($"ice_{n}1_silent", null, null, $"ENV-1 {w}: silent ({F.UnderShare * 100f:0}%)");
                F.S.packFill = 180f; yield return Seconds(1.6f); Shot($"ice_{n}2_creak", null, null, $"ENV-1 {w}: creak ({F.UnderShare * 100f:0}%)");
                int ck = F.Cracks; F.S.packFill = 500f; while (F.Cracks == ck) yield return null; yield return Seconds(0.2f); Shot($"ice_{n}3_crack_early", null, null, $"ENV-1 {w}: 0.2 s into the crack"); yield return Seconds(0.6f); Shot($"ice_{n}4_crack", null, null, $"ENV-1 {w}: 0.8 s into the crack ({F.UnderShare * 100f:0}%)");
                yield return Seconds(1.6f); Shot($"ice_{n}5_hole", null, null, $"ENV-1 {w}: in the hole"); O.Move.Place(On(-29f, 12f), 40f); cam.ResetView(40f); cam.Pitch = 20f; yield return Seconds(1f); Shot($"ice_{n}6_hole_edge", null, null, $"ENV-1 {w}: the hole from its edge");
            }
            // he falls in at the river mouth, the deepest water of the pad
            P.SetNight(false); Normal(); F.NewIce(); F.S.packFill = 0f; yield return Put(IceHost.Mouth.x, IceHost.Mouth.y + 6.5f, 180f); cam.Pitch = 20f; yield return Seconds(1f); GateInput.Hold(Key.W, true); float tm = Time.time; while (O.Valley.Player.transform.position.y > IceHost.Level - 0.6f && Time.time - tm < 6f) yield return null; GateInput.Hold(Key.W, false); yield return Seconds(0.4f);
            Shot("ice_07_mouth", null, null, $"ENV-1 day: he walked into the river mouth, feet {IceHost.Level - O.Valley.Player.transform.position.y:0.0} m under the ice's top"); Check(O.Valley.Player.transform.position.y < IceHost.Level - 0.5f, "the river mouth: he is in deep water");
            Done();
        }

        // a camp fire on 15 cm of river ice at its real speed
        static IEnumerator IceFireRun()
        {
            yield return IceUp(); if (fails.Count > 0) { Done(); yield break; }
            Normal(); var at = new Vector3(-26f, 0f, IceHost.RiverZ); P.SetNight(false); yield return Put(-26f, -29f, 0f); C.Hold = true; P.LayFire(at, true); float t = Time.time; int st = -1, fed = 0; var when = new float[4]; float feed = 90f;
            while (Time.time - t < 1300f && st < 3)
            {
                var m = F.Melts.Count > 0 ? F.Melts[F.Melts.Count - 1] : null; if (Time.time - t > feed) { feed += 90f; var p0 = On(at.x, at.z) + new Vector3(0.1f, 0.3f, 0f); var p = W.W.Make("log", 0.02f, p0 - Vector3.right * 0.22f, p0 + Vector3.right * 0.22f); W.W.Pieces.Add(p); W.PlaceAt(p, p0, Vector3.right); fed++; Debug.Log($"LOOPC measure fire on ice {Time.time - t:0} s: {(m != null ? $"{m.Cm0 - m.Gone:0.0} cm, {m.Kw:0.0} kW, stage {m.Stage}" : "no melt")}"); }
                if (m != null && m.Stage != st) { st = m.Stage; when[st] = Time.time - t; yield return Seconds(4f); Shot($"ice_fire_{st}", null, null, $"ENV-1: a fire on 15 cm of ice, stage {st} at {when[st] / 60f:0.0} min"); }
                yield return null;
            }
            Check(st == 3 && when[1] > 0f && when[2] > when[1] && F.Open(at), $"7: the fire (a log every 90 s, {fed} logs): dark pool {when[1] / 60f:0.0} min, steam {when[2] / 60f:0.0} min, through {when[3] / 60f:0.0} min (the page says 5, 10, 15)");
            yield return Seconds(5f); float kw = W.W.Groups.Where(q => FlatD(q.At, at) < 2f).Sum(q => q.Kw); Check(kw < 0.5f, $"7: and it is out: {kw:0.0} kW there"); Done();
        }

        // two Plays in one editor session: the second must start like the first
        static int iceRunN, iceSaved; static string iceFirst;
        public static void IceTwo()
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); iceRunN = 0; Application.logMessageReceived += OnLog; MakeIcePlay(); EditorSceneManager.OpenScene(IceScenePath); jobs.Clear(); jobs.Push(IceTwoRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.playModeStateChanged += IceTwoState; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void IceTwoState(PlayModeStateChange s) { if (s == PlayModeStateChange.EnteredEditMode && iceRunN == 1) { jobs.Clear(); jobs.Push(IceTwoRun()); EditorApplication.delayCall += () => EditorApplication.isPlaying = true; } }
        static IEnumerator IceTwoRun()
        {
            yield return IceUp(); string start = $"creaks {F.Creaks}, cracks {F.Cracks}, breaks {F.Breaks}, holes {F.Holes}, drowned {F.Drowned}, patches {F.Patches.Count}, blocks {F.Blocks.Count}, machines {SwarmRig.I.Alive}, breakers {SwarmBreaker.All.Count}";
            if (iceRunN == 1) { int ln = F.LoadHoles(); Check(ln == iceSaved && ln > 20 && F.Open(new Vector3(-30f, 0f, IceHost.RiverZ)), $"8: Play 2 loads the holes that Play 1 saved: {ln} of {iceSaved} points, the hole is {(F.Open(new Vector3(-30f, 0f, IceHost.RiverZ)) ? "open" : "SHUT")}"); System.IO.File.Delete(IceField.SavePath); }
            Flat(6f); F.S.packFill = 500f; yield return Put(-26f, 16f, 0f); yield return Seconds(3f); Check(F.Breaks == 1, $"8: Play {iceRunN + 1}: he breaks 6 cm with a full pack once ({F.Breaks})");
            LoopGun.TellBlast(On(-20f, 16f), 3f); yield return null; Check(F.BlastHoles == 1, $"8: Play {iceRunN + 1}: one blast, one hole ({F.BlastHoles}: more = a listener left from the last Play)");
            if (iceRunN == 0) { Normal(); OpenAt(-30f, IceHost.RiverZ, 1.6f); iceSaved = F.SaveHoles(); }
            if (iceRunN == 0) { iceFirst = start; iceRunN = 1; GateInput.End(); Time.captureFramerate = 0; EditorApplication.isPlaying = false; yield break; }
            Check(start == iceFirst, $"8: Play 2 starts like Play 1: [{start}] / [{iceFirst}]"); EditorApplication.playModeStateChanged -= IceTwoState; Done();
        }
    }
}
