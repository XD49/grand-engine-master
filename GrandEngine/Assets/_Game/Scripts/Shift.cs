using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // This shift's omen: the relic's mood. Some are offers you may refuse.
    public static class Omens
    {
        public static float CeilingShift, AuriteMult = 1, CopperMult = 1, BeltMult = 1, RampMult = 1, PayMult = 1, BlastMult = 1;
        public static string Name = "Calm", Text = "The engine sleeps lightly.";

        public class Omen
        {
            public string name, text;
            public bool offer;
            public System.Action apply;
        }

        public static void Clear()
        {
            CeilingShift = 0; AuriteMult = CopperMult = BeltMult = RampMult = PayMult = BlastMult = 1;
            Name = "Calm"; Text = "The engine sleeps lightly.";
        }

        public static readonly Omen[] Pool =
        {
            new Omen { name = "Calm", text = "No omen this shift.", apply = () => { } },
            new Omen { name = "Cold Heart", text = "The red zone starts 15 heat lower.", apply = () => CeilingShift = -15 },
            new Omen { name = "Warm Heart", text = "The relic is patient: the red zone starts 10 heat higher.", apply = () => CeilingShift = 10 },
            new Omen { name = "Copper Drought", text = "Copper drills run at 30%.", apply = () => CopperMult = 0.3f },
            new Omen { name = "Aurite Surge", text = "Aurite drills run three times as fast.", apply = () => AuriteMult = 3f },
            new Omen { name = "Sluggish Belts", text = "Belts crawl at 60% speed.", apply = () => BeltMult = 0.6f },
            new Omen { name = "Restless Core", text = "Heat jumps 25% bigger, pays 20% more.", apply = () => { RampMult = 1.25f; PayMult = 1.2f; } },
            new Omen { name = "Blood Moon", text = "Offer: payouts x2, but every blast x2.", offer = true, apply = () => { PayMult = 2f; BlastMult = 2f; } },
            new Omen { name = "Pact of Ash", text = "Offer: take 3 charges now, quota +30%.", offer = true, apply = () => { GameState.Catalysts += 3; Shift.I.quota = (long)(Shift.I.quota * 1.3f); } },
        };
    }

    // v6.6 engine stages (no clock): ship the stage's hunger in total and the relic wakes a stage further and gives a gift.
    // The run ends only when the engine's integrity breaks (meltdowns crack it).
    public class Shift : MonoBehaviour
    {
        public static Shift I;
        public int index;
        public float timeLeft;
        public long quota, shipped;
        public bool over;
        [System.NonSerialized] public Omens.Omen pendingOffer;
        [System.NonSerialized] public List<Reward> picks;
        public System.Action<string, Color> Flash;

        public class Reward { public string name; public System.Action apply; public Reward big; }

        // Heat carry-over step 4: each reward has a bigger pack. A hot stage turns some offers into their bigger pack (luck, below).
        static readonly Reward[] RewardPool =
        {
            new Reward { name = "Engine capacity +6", apply = () => GameState.BonusCapacity += 6, big = new Reward { name = "Engine capacity +12", apply = () => GameState.BonusCapacity += 12 } },
            new Reward { name = "2 charges", apply = () => GameState.Catalysts += 2, big = new Reward { name = "4 charges", apply = () => GameState.Catalysts += 4 } },
            new Reward { name = "20 belts", apply = () => GameState.Stock[(int)BKind.Belt] += 20, big = new Reward { name = "40 belts", apply = () => GameState.Stock[(int)BKind.Belt] += 40 } },
            new Reward { name = "A free drill", apply = () => GameState.Stock[(int)BKind.Drill] += 1, big = new Reward { name = "2 free drills", apply = () => GameState.Stock[(int)BKind.Drill] += 2 } },
            new Reward { name = "4 inserters", apply = () => GameState.Stock[(int)BKind.Inserter] += 4, big = new Reward { name = "8 inserters", apply = () => GameState.Stock[(int)BKind.Inserter] += 8 } },
            new Reward { name = "Mend the engine +30%", apply = () => GameState.Integrity = Mathf.Min(EngineTree.IntegrityCap, GameState.Integrity + 30f), big = new Reward { name = "Mend the engine +50%", apply = () => GameState.Integrity = Mathf.Min(EngineTree.IntegrityCap, GameState.Integrity + 50f) } },
            new Reward { name = "Engine tolerance +1", apply = () => GameState.BonusTolerance += 1, big = new Reward { name = "Engine tolerance +2", apply = () => GameState.BonusTolerance += 2 } },
            new Reward { name = "4 chests", apply = () => GameState.Stock[(int)BKind.Chest] += 4, big = new Reward { name = "8 chests", apply = () => GameState.Stock[(int)BKind.Chest] += 8 } },
        };

        // Heat carry-over step 4 (Systems list): luck banked at each ship, luck_per_heat x (heat at the ship - heat_base). At the stage
        // end each whole 1.0 turns one offer into its bigger pack. Telemetry only: no number, odds or % on screen. luck_per_heat 0 = off.
        public float Luck { get; private set; }
        public void AddLuck(float hShip)
        {
            float add = Mathf.Max(0f, Knobs.Get("luck_per_heat", 0.01f) * (hShip - EngineCore.HeatBase));
            Luck += add;
            if (add > 0f) Telemetry.Log("luck_bank", "add", add, "luck", Luck, "h_ship", hShip, "stage", index + 1);
        }

        public bool Modal => pendingOffer != null || picks != null || over;
        public float Progress => quota <= 0 ? 1 : Mathf.Clamp01(shipped / (float)quota);

        public static Shift Make()
        {
            var s = new GameObject("Shift").AddComponent<Shift>();
            I = s;
            Omens.Clear();
            s.Begin(0);
            return s;
        }

        void Begin(int i)
        {
            index = i;
            timeLeft = 0;
            quota = (long)(Tune.FirstQuota * Pacing.Quota * Mathf.Pow(Tune.QuotaGrowth, i));
            shipped = 0; Luck = 0f; // step 4: luck resets each stage
            Omens.Clear();
            Telemetry.Log("stage_start", "index", i + 1, "quota", quota);
            if (i == 0) return; // first shift: calm, learn the loop
            var o = Omens.Pool[Random.Range(1, Omens.Pool.Length)];
            if (o.offer) { pendingOffer = o; Time.timeScale = 0; }
            else { Telemetry.Log("omen", "name", o.name); o.apply(); Omens.Name = o.name; Omens.Text = o.text; Flash?.Invoke("OMEN: " + o.name.ToUpper(), new Color(0.75f, 0.4f, 1f)); }
        }

        public void AnswerOffer(bool accept)
        {
            if (pendingOffer == null) return;
            Telemetry.Log("omen_offer", "name", pendingOffer.name, "accepted", accept);
            if (accept) { pendingOffer.apply(); Omens.Name = pendingOffer.name; Omens.Text = pendingOffer.text; }
            pendingOffer = null;
            Time.timeScale = 1;
        }

        public void Shipped(long p) => shipped += p;

        public void Pick(int k)
        {
            if (picks == null || k < 0 || k >= picks.Count) return;
            Telemetry.Log("reward_pick", "name", picks[k].name, "options", picks[0].name + " | " + picks[1].name + " | " + picks[2].name);
            picks[k].apply();
            Flash?.Invoke(picks[k].name.ToUpper(), new Color(0.4f, 1f, 0.6f));
            picks = null;
            Time.timeScale = 1;
            Begin(index + 1);
        }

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
            var pool = new List<Reward>(RewardPool);
            picks = new List<Reward>();
            for (int k = 0; k < 3; k++) { int r = Random.Range(0, pool.Count); picks.Add(pool[r]); pool.RemoveAt(r); }
            int better = Mathf.Min(picks.Count, Mathf.FloorToInt(Luck + 1e-4f)); // step 4: each 1.0 of banked luck = one bigger pack
            for (int k = 0; k < better; k++) if (picks[k].big != null) picks[k] = picks[k].big;
            Telemetry.Log("stage_luck", "luck", Luck, "better", better);
            Time.timeScale = 0;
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
            Omens.Clear();
            Grid.Clear();
            Deposit.All.Clear();
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects()) Destroy(go);
            Bootstrap.Build();
        }
    }
}
