using UnityEngine;

namespace GrandEngine
{
    // Test maps plan phase 1: the Gym. Station G1 Rev Bench = the engine (the same EngineCore, EngineVoice, lever box and
    // F camera as the game) with the Master at the south lever, and nothing else: no raids (the Fight director is
    // switched off), no factory, no ore, no tutorial. The bench keeps the engine fed (RevBench) and logs every rev.
    public static class GymScene
    {
        public static bool On => TestMapsMenu.Current == TestMap.Gym && EngineCore.I != null;

        public static void Build()
        {
            Knobs.Reload();
            Layout.BeginWorld();
            EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f);
            GameState.Reset();
            Layers.Setup();
            Random.InitState(System.Environment.TickCount);
            GameState.SessionStart = Time.time;
            Time.timeScale = 1;

            var world = new GameObject("World").transform;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.SetParent(world, false);
            ground.transform.localScale = new Vector3(12f, 1f, 12f); // 120 m: the engine (47 m) and a margin
            var gm = new Material(Prim.Lit); gm.SetColor("_BaseColor", new Color(0.22f, 0.23f, 0.24f)); gm.SetFloat("_Smoothness", 0.1f);
            ground.GetComponent<Renderer>().sharedMaterial = gm;
            Power.UseFrostGround(ground.GetComponent<Renderer>());

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.1f; sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);

            Grid.Clear();
            Deposit.All.Clear();
            Fight.Make();                        // the engine reads which sides are open from it
            if (Fight.I) Fight.I.enabled = false; // no raids: the director never ticks
            Sim.Reset(); new GameObject("Factory").AddComponent<Factory>(); // +3: the engine's burn runs on the sim step
            EngineCore.Make();

            var eng = Engineer.Make(Layout.LeverSouth + new Vector3(0f, 0.2f, -0.6f));
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            Tutorial.Off(); Tutorial.Line = ""; Tutorial.HintNow = ""; // no objective line or hints on the bench (the game's restart turns it back on)
            Telemetry.Begin();
            Power.Reset();
            var cam = IsoCamera.Make(eng.transform);
            Bootstrap.PostFx(cam.GetComponent<Camera>());
            { var al = cam.GetComponent<AudioListener>(); if (al && !al.GetComponent<MasterLimiter>()) al.gameObject.AddComponent<MasterLimiter>(); }
            { var hud = new GameObject("HUD"); hud.AddComponent<Hud>(); hud.AddComponent<RevGauge>(); hud.AddComponent<RevScreen>(); }
            var bench = new GameObject("G1_RevBench");
            bench.AddComponent<RevBench>();
            bench.AddComponent<TuningPanel>();
            Telemetry.Log("gym", "station", "G1 Rev Bench");
        }
    }
}
