using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-1: Survival_Swarm = the standard playground (BUILD-PLAY-1's rig list: move, snow, dig, one, the wood fire rig with the night
    // scene, the cold body, the loop, the pack, the craft, the placeholder sounds, the mannequin) on the swarm's wide field, + the SwarmRig.
    // The measure gate (WINDOWED): Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmTools.MeasureGate -logFile <log>
    public static class SwarmTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Swarm/Scenes/Survival_Swarm.unity";

        [MenuItem("Survival/Swarm/Make Survival_Swarm (SWARM-1)")]
        public static void Make()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ScenePath)));
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            var day = NightSceneTools.Day(); var ns = LoopTools.Night(); var ls = LoopTools.Settings();
            if (!v || !m || !s || !d || !fs || !day || !ns || !ls || !anim) { Debug.LogError("SWARM scene: missing settings"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Swarm field").AddComponent<SwarmHost>(); root.EditorSet(v);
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
            var sw = new GameObject("SwarmRig").AddComponent<SwarmRig>(); var life = sw.gameObject.AddComponent<SwarmLife>(); var play = sw.gameObject.AddComponent<SwarmPlay>();
            // SWARM-1b: the rifle in hand (as GUN-PLAY-1's pad: the mouse fires, the dig tool stowed), without its dummy range
            one.InputOn = false; dig.UseInput = false; dig.Stowed = true;
            var gun = fire.gameObject.AddComponent<GE.Survival.Loop.GunPlay.LoopGun>(); gun.makeRange = false;
            // SWARM-1c: the sleeper west of the start, its face (and the fire spot) to the east; the escape line 150 m east of it
            var slp = new GameObject("Sleeper").AddComponent<SwarmSleeper>(); slp.transform.SetPositionAndRotation(new Vector3(-15f, 0f, 5f), Quaternion.Euler(0f, 90f, 0f));
            foreach (var o in new Object[] { root, move, snow, dig, one, fire, nsc, cb, loop, inv, craft, mq, sw, life, play, gun, slp }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("SWARM scene written: " + ScenePath);
        }
        [MenuItem("Survival/Swarm/Open Survival_Swarm")]
        public static void Open() { Make(); EditorSceneManager.OpenScene(ScenePath); }

        // ---------------- the measure gate ----------------
        static double t0; static SwarmMeasure meas; static bool started;
        public static void MeasureGate()
        {
            Make(); EditorSceneManager.OpenScene(ScenePath); t0 = EditorApplication.timeSinceStartup; meas = null; started = false;
            EditorApplication.update += Tick;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static int excs; static bool listening;
        static void Tick()
        {
            if (!listening) { listening = true; excs = 0; Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Exception) excs++; }; }
            if (EditorApplication.timeSinceStartup - t0 > 900) { Debug.Log("SWARM measure TIMEOUT"); Finish(); return; }
            if (!EditorApplication.isPlaying) return;
            var rig = Object.FindAnyObjectByType<SwarmRig>(); var cb = Object.FindAnyObjectByType<ColdBody>();
            if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            if (!started && rig != null && rig.Host != null && rig.Host.Ready && Time.time > 3f) { started = true; meas = SwarmMeasure.Run(rig); }
            if (meas != null && meas.Done) { foreach (var l in meas.Lines) Debug.Log(l); Finish(); }
        }
        static void Finish()
        {
            EditorApplication.update -= Tick; Debug.Log($"SWARM measure {(excs == 0 ? "ok" : "NOT")}: no exception while it played: {excs}");
            EditorApplication.isPlaying = false; EditorApplication.delayCall += () => EditorApplication.Exit(excs == 0 ? 0 : 1);
        }
    }
}
