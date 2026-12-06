using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // v6.6 engine stages (no clock): ship the stage's hunger in total and the relic wakes a stage further (no gift since 12-04).
    // The run ends only when the engine's integrity breaks (meltdowns crack it).
    public class Shift : MonoBehaviour
    {
        public static Shift I;
        public int index;
        public float timeLeft;
        public long quota, shipped;
        public bool over;
        public System.Action<string, Color> Flash;

        // M1-11: the stage clock for the bot run's pass marks (game seconds, Time.time: the bot's 4x counts as play time)
        float runT0 = -1f, stageT0;

        public bool Modal => over;
        public float Progress => quota <= 0 ? 1 : Mathf.Clamp01(shipped / (float)quota);

        public static Shift Make()
        {
            var s = new GameObject("Shift").AddComponent<Shift>();
            I = s;
            s.Begin(0);
            return s;
        }

        void Begin(int i)
        {
            index = i;
            timeLeft = 0;
            quota = (long)(Tune.FirstQuota * Pacing.Quota * Mathf.Pow(Tune.QuotaGrowth, i));
            shipped = 0;
            if (runT0 < 0f) runT0 = Time.time;
            stageT0 = Time.time;
            Telemetry.Log("stage_start", "index", i + 1, "quota", quota, "run_s", Time.time - runT0);
        }

        public void Shipped(long p) => shipped += p;

        void Update()
        {
            Pacing.Tick(Time.deltaTime);
            if (darkLogged && !Power.Dark) { darkLogged = false; Telemetry.Log("engine_dark_mended", "integrity", GameState.Integrity); } // a ship mended it: everything runs again
            if (over)
            {
                if (In.Down(K.Confirm)) Restart();
                return;
            }
            if (Modal) return;
            CheckStageEnd();
        }

        // Lead call 12-06 (45 min bot: 21,330 shipped, never left stage 1): a stage ends on the ship that crosses the quota, the
        // Engine running or not (with heat carry-over a hot Engine never stops). No modal, play goes on; the overflow is dropped.
        public float LastRunS = -1f; // run_s of the last stage_end (tests)
        public bool CheckStageEnd()
        {
            if (over || shipped < quota) return false;
            SimCues.Fire(Cue.Stage);
            LastRunS = Time.time - runT0;
            Telemetry.Log("stage_end", "index", index + 1, "run_s", LastRunS, "stage_s", Time.time - stageT0, "shipped", shipped, "quota", quota, "researched", Tech.Done.Count, "charges", GameState.Catalysts, "integrity", GameState.Integrity, "running", EngineCore.I && EngineCore.I.Running ? 1 : 0);
            Flash?.Invoke($"THE ENGINE WAKES  -  STAGE {index + 2}", new Color(0.4f, 1f, 0.6f)); // gift cut 12-04: no modal, play goes on
            Begin(index + 1);
            return true;
        }

        // Integrity hit 0: the engine goes dark (Locked coder-integrity-0, option c). Not the end of the run: Power.Dark stops every
        // building until a ship mends integrity above 0. No jump start yet (Systems designs it later). The objective line says what to do.
        public void EngineDark()
        {
            if (!EngineCore.SmelterOn) return; // M1 v2 C1-1: no dark (Power.Dark), no flash, with the loop off
            EngineCore.I?.HeatOut(); // heat carry-over: integrity 0 puts the heat out
            if (darkLogged) return;
            darkLogged = true;
            Telemetry.Log("engine_dark", "stage", index + 1, "runs", GameState.Runs, "meltdowns", GameState.Meltdowns, "researched", Tech.Done.Count);
            EngineCore.I?.Flash?.Invoke("THE ENGINE GOES DARK", new Color(1f, 0.35f, 0.25f));
        }
        bool darkLogged;

        public static void Restart()
        {
            Telemetry.Log("restart");
            EngineTree.GiveCores();
            Time.timeScale = 1;
            GameState.Reset();
            Grid.Clear();
            Deposit.All.Clear();
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects()) Destroy(go);
            Bootstrap.Build();
        }
    }
}
