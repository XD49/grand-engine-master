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

    // Shifts: ship the quota before the timer ends. Meet it and the relic rewards you; miss it and it goes dormant.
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

        public class Reward { public string name; public System.Action apply; }

        static readonly Reward[] RewardPool =
        {
            new Reward { name = "Engine capacity +6", apply = () => GameState.BonusCapacity += 6 },
            new Reward { name = "2 charges", apply = () => GameState.Catalysts += 2 },
            new Reward { name = "20 belts", apply = () => GameState.Stock[(int)BKind.Belt] += 20 },
            new Reward { name = "A free drill", apply = () => GameState.Stock[(int)BKind.Drill] += 1 },
            new Reward { name = "A free smelter", apply = () => GameState.Stock[(int)BKind.Smelter] += 1 },
            new Reward { name = "Fire streak cap +1", apply = () => GameState.StreakCapBonus += 1f },
            new Reward { name = "Engine tolerance +1", apply = () => GameState.BonusTolerance += 1 },
            new Reward { name = "Carry stack +4", apply = () => GameState.BonusCarry += 4 },
        };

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
            timeLeft = Tune.ShiftLength;
            quota = (long)(Tune.FirstQuota * Mathf.Pow(Tune.QuotaGrowth, i));
            shipped = 0;
            Omens.Clear();
            Telemetry.Log("shift_start", "index", i + 1, "quota", quota);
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
            if (over)
            {
                if (In.Down(K.Confirm)) Restart();
                return;
            }
            if (Modal) return;
            var eng = EngineCore.I;
            // the shift doesn't end mid-burn: you get to finish the run
            timeLeft -= Time.deltaTime;
            if (timeLeft > 0 || (eng && eng.Running)) return;
            timeLeft = 0;
            Telemetry.Log("shift_end", "index", index + 1, "shipped", shipped, "quota", quota, "met", shipped >= quota, "researched", Tech.Done.Count, "charges", GameState.Catalysts);
            if (shipped >= quota)
            {
                long bonus = (long)((shipped - quota) * Tune.OvershootBonus);
                GameState.Credits += bonus;
                if (bonus > 0) Flash?.Invoke($"OVERSHOOT  +{bonus:N0}", new Color(1f, 0.85f, 0.3f));
                var pool = new List<Reward>(RewardPool);
                picks = new List<Reward>();
                for (int k = 0; k < 3; k++) { int r = Random.Range(0, pool.Count); picks.Add(pool[r]); pool.RemoveAt(r); }
                Time.timeScale = 0;
            }
            else
            {
                over = true;
                Time.timeScale = 0;
            }
        }

        public static void Restart()
        {
            Telemetry.Log("restart");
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
