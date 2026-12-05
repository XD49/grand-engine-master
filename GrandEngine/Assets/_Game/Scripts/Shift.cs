using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // Omens were cut (locked 12-04: no omens, no gifts, nothing in their place). These neutral values stay only because the
    // engine core's pay/blast/heat lines (EngineCore, GameState.CeilingMean) still read them; drop them when the core is recoded.
    public static class Omens
    {
        public const float CeilingShift = 0f, RampMult = 1f, PayMult = 1f, BlastMult = 1f;
    }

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

        // Heat carry-over step 4 (Systems list): luck banked at each ship, luck_per_heat x (heat at the ship - heat_base). It used to
        // turn stage gifts into bigger packs; since the gift cut (12-04) it is telemetry only. EngineCore's ship still calls AddLuck.
        public float Luck { get; private set; }
        public void AddLuck(float hShip)
        {
            float add = Mathf.Max(0f, Knobs.Get("luck_per_heat", 0.01f) * (hShip - EngineCore.HeatBase));
            Luck += add;
            if (add > 0f) Telemetry.Log("luck_bank", "add", add, "luck", Luck, "h_ship", hShip, "stage", index + 1);
        }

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
            shipped = 0; Luck = 0f; // step 4: luck resets each stage
            Telemetry.Log("stage_start", "index", i + 1, "quota", quota);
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
            var eng = EngineCore.I;
            if (shipped < quota || (eng && eng.Running)) return;
            Sfx.Stage();
            Telemetry.Log("stage_end", "index", index + 1, "shipped", shipped, "quota", quota, "researched", Tech.Done.Count, "charges", GameState.Catalysts, "integrity", GameState.Integrity);
            Telemetry.Log("stage_luck", "luck", Luck);
            Flash?.Invoke($"THE ENGINE WAKES  -  STAGE {index + 2}", new Color(0.4f, 1f, 0.6f)); // gift cut 12-04: no modal, play goes on
            Begin(index + 1);
        }

        // Integrity hit 0: the engine goes dark (Locked coder-integrity-0, option c). Not the end of the run: Power.Dark stops every
        // building until a ship mends integrity above 0. No jump start yet (Systems designs it later). The objective line says what to do.
        public void EngineDark()
        {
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
