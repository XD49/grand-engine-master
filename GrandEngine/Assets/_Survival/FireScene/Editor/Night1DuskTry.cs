using System.Collections;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-BLEND-1: the clock walked through dusk (17:30 -> 19:30) and dawn (05:30 -> 07:30) in half-game-minute steps by the camp;
    // the largest one-step change of every night-look number, a still every 10 game minutes at dusk.
    //   Unity -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1DuskAndQuit -logFile Logs/dusk.log   (windowed: the stills)
    public static partial class Fire2PlayGate
    {
        public static void RunNight1DuskAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_dusk/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = UnityEngine.InputSystem.InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightDusk()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static float SceneStreakRate()
        {
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (ps.name.StartsWith("Wind streaks (snow ladder)")) return ps.emission.rateOverTime.constant;
            return -100f;
        }
        // where 1% of the far land shows through the fog, whatever its kind
        static float Sight1()
        {
            if (RenderSettings.fogMode == FogMode.Linear) return Mathf.Lerp(RenderSettings.fogStartDistance, RenderSettings.fogEndDistance, 0.99f);
            float d = Mathf.Max(1e-4f, RenderSettings.fogDensity);
            return RenderSettings.fogMode == FogMode.ExponentialSquared ? Mathf.Sqrt(-Mathf.Log(0.01f)) / d : -Mathf.Log(0.01f) / d;
        }
        static float Lum(Color c) => c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f;

        static IEnumerator NightDusk()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; if (!r.GetComponent<WoodGateGrabber>()) r.gameObject.AddComponent<WoodGateGrabber>().OnEnd = EndOfFrame; var cb = r.GetComponent<ColdBody>(); cb.Hold = true; var cam = O.Valley.Camera;
            var ds = O.Clock.S; float day = DayClock.DayS(ds), cyc = DayClock.CycleS(ds), gm = day / 720f;
            O.Clock.Paused = true;
            var stand = ns.Camp - ns.Upwind * 4f; O.Move.Place(stand, 0f); var to = ns.Camp - stand; cam.Yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; cam.Pitch = 12f;
            yield return Ticks(20);
            bool allSmooth = true;
            foreach (var (name, from, still) in new[] { ("dusk", day - 90f * gm, true), ("dawn", cyc - 110f * (DayClock.NightS(ds) / 720f), false) })
            {
                string[] what = { "night share", "fire lamp range m", "fire lamp intensity", "ambient lum", "fog lum", "far clip m", "sun intensity", "halo on", "fog sight m (1% left)", "scene streak rate/100" };
                var lastMode = RenderSettings.fogMode; var last = new float[what.Length]; var worst = new float[what.Length]; var worstAt = new string[what.Length]; bool first = true;
                for (int k = 0; k <= 240; k++)
                {
                    float t = from + k * 0.5f * (name == "dawn" ? DayClock.NightS(ds) / 720f : gm); O.Clock.Set(t); yield return Ticks(2);
                    float tm = t - from; bool fine = still && tm >= 56f * gm && tm <= 68f * gm && k % 2 == 0;
                    var lt = LookTest.I; Light lamp = null; float lr = 0f, li = 0f; int halos = 0;
                    if (lt) foreach (var l in lt.FireLamps) if (l && l.enabled && l.intensity > li) { lamp = l; lr = l.range; li = l.intensity; }
                    if (lt) halos = lt.On ? 1 : 0;
                    var sun = RenderSettings.sun;
                    var v = new[] { lt ? lt.Weight : -1f, lr, li, Lum(RenderSettings.ambientLight), Lum(RenderSettings.fogColor), cam.Cam.farClipPlane, sun ? sun.intensity : 0f, halos, Sight1(), SceneStreakRate() / 100f };
                    string face = O.Clock.Face;
                    bool kindFlip = !first && (RenderSettings.fogMode != lastMode); if (kindFlip) Log($"dusk try {name} {face}: the fog turns {lastMode} -> {RenderSettings.fogMode}: 1% sight {last[8]:0.0} -> {v[8]:0.0} m (at full night, ambient {v[3]:0.000})"); lastMode = RenderSettings.fogMode;
                    if (!first) for (int i = 0; i < v.Length; i++) { float d = Mathf.Abs(v[i] - last[i]); if (i == 8 && kindFlip) continue; if (d > worst[i]) { worst[i] = d; worstAt[i] = face; } }
                    first = false; System.Array.Copy(v, last, v.Length);
                    if (k % 20 == 0 || fine) Log($"dusk try {name} {face}: share {v[0]:0.00}, lamp {lr:0.0} m x{li:0.00}, ambient {v[3]:0.000}, fog {v[4]:0.000}, far {v[5]:0}, fog {RenderSettings.fogMode} sight {v[8]:0.0} m, scene streaks {v[9] * 100f:0}, sun {v[6]:0.00}, daylight {O.Clock.Light:0.00}");
                    if (still && (k % 20 == 0 || fine)) yield return Shot($"dusk_{face.Replace(":", "")}", $"{name} {face}, night share {v[0]:0.00}");
                }
                var sb = new System.Text.StringBuilder($"dusk try {name}: largest change in one half-minute step:");
                for (int i = 0; i < what.Length; i++) sb.Append($" {what[i]} {worst[i]:0.000} at {worstAt[i]};");
                Log(sb.ToString());
                if (worst[8] > 1.5f || worst[0] > 0.05f || worst[3] > 0.02f || worst[4] > 0.02f) allSmooth = false;
            }
            Check("dusk and dawn: no one-step jump in the night share, ambient, fog colour or fog sight (1.5 m)", allSmooth);
        }
    }
}
