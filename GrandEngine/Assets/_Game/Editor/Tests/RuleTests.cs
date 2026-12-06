using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Edit-mode checks of the game's rules: fast, no scene, no Play mode.
    // Run: unity command test run --mode editor --filter GrandEngine.Tests
    public class RuleTests
    {
        // ---------------- the shift grade (engine shift and strike call share it) ----------------
        const float C = 0.85f; // a window centre inside the Draft 1 zone 0.77-0.93
        static float H => Tune.WinHalf; // a knob now (win_half, Rev Bench)
        static float P => H * 0.23f;           // Draft 1 perfect share

        [TestCase(0.70f, 0, TestName = "Grade: well before the window is short")]
        [TestCase(0.80f, 0, TestName = "Grade: just before the window is short")]
        [TestCase(0.81f, 1, TestName = "Grade: early in the window is clean")]
        [TestCase(0.85f, 2, TestName = "Grade: the window centre is perfect")]
        [TestCase(0.86f, 2, TestName = "Grade: just off centre is still perfect")]
        [TestCase(0.89f, 1, TestName = "Grade: late in the window is clean")]
        [TestCase(0.90f, 3, TestName = "Grade: past the window is over-rev")]
        [TestCase(1.00f, 3, TestName = "Grade: hitting the limiter is over-rev")]
        public void Grade(float rev, int expected) => Assert.AreEqual(expected, Tune.Grade(rev, C, H, P));

        [Test]
        public void Grade_WiderPerfectZoneOnlyTurnsCleanIntoPerfect()
        {
            // Wide throat (engine tree) widens perfect; it must never change short or over-rev.
            for (float r = 0.6f; r <= 1.0f; r += 0.005f)
            {
                int narrow = Tune.Grade(r, C, H, H * 0.23f), wide = Tune.Grade(r, C, H, H * 0.345f);
                if (narrow == 0 || narrow == 3) Assert.AreEqual(narrow, wide, $"rev {r}");
                else Assert.GreaterOrEqual(wide, narrow, $"rev {r}");
            }
        }

        [Test]
        public void Draft1Zone_FitsUnderTheLimiter()
        {
            Assert.Less(Tune.WinCenterHi + Tune.WinHalf, 1f, "the latest window must close before the rev limiter");
            Assert.Greater(Tune.WinCenterLo - Tune.WinHalf, 0f);
        }

        // ---------------- economy rules ----------------
        [Test]
        public void PushCost_NeverDropsAsYouPush()
        {
            for (int p = 0; p < 20; p++) Assert.LessOrEqual(Tune.PushCost(p), Tune.PushCost(p + 1));
            Assert.AreEqual(1, Tune.PushCost(0));
        }

        [Test]
        public void ChargeMult_GrowsButLessForEachMore()
        {
            Assert.AreEqual(1f, Tune.ChargeMult(0), 1e-4f);
            float last = 1f, lastGain = float.MaxValue;
            for (int n = 1; n <= 6; n++)
            {
                float m = Tune.ChargeMult(n), gain = m - last;
                Assert.Greater(gain, 0f, $"charge {n} adds nothing");
                Assert.Less(gain, lastGain + 1e-5f, $"charge {n} adds more than the one before");
                last = m; lastGain = gain;
            }
        }

        [Test]
        public void Odds_AreShownHonestly()
        {
            Assert.AreEqual("1 in 300", Surges.OneIn(1f / 300f));
            Assert.AreEqual("never", Surges.OneIn(0f));
        }

        // ---------------- data from the sheet ----------------
        [Test]
        public void Csv_ReadsQuotedCommasAndEscapes()
        {
            var rows = Pacing.Csv("a,b\n1,\"two, \"\"quoted\"\"\"\n");
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual("two, \"quoted\"", rows[1][1]);
        }

        [Test]
        public void TiersCsv_IsInOrderAndTargetsRise()
        {
            var ta = Resources.Load<TextAsset>("Data/tiers");
            Assert.IsNotNull(ta, "Resources/Data/tiers.csv is missing");
            var rows = Pacing.Csv(ta.text);
            float last = -1f;
            for (int i = 1; i < rows.Count; i++)
            {
                Assert.AreEqual((i - 1).ToString(), rows[i][0].Trim(), "tier indexes must run 0, 1, 2...");
                float t = float.Parse(rows[i][2], System.Globalization.CultureInfo.InvariantCulture);
                Assert.Greater(t, last, $"tier {i - 1} target must come after the one before");
                last = t;
            }
        }

        [Test]
        public void Tiers_AreALadder()
        {
            // The bug fixed on 2026-12-01: opening sides "reached" tiers 2 and 3 before tier 1 Automation.
            var open = (bool[])Fight.Open.Clone(); var done = new HashSet<string>(Tech.Done);
            try
            {
                Tech.Done.Clear(); // before Begin: Begin checks the tiers at once, and a bot run that researched automation leaves it in the statics
                Pacing.Begin();
                for (int i = 0; i < 4; i++) Fight.Open[i] = i < 3; // 3 sides open, Automation not researched
                Pacing.Tick(1f);
                foreach (var t in Pacing.Tiers) if (t.index >= 1) Assert.Less(t.reachedAt, 0f, $"tier {t.index} reached before tier 1");
                Tech.Done.Add("automation");
                Pacing.Tick(1f);
                foreach (var t in Pacing.Tiers) if (t.index >= 1 && t.index <= 3) Assert.GreaterOrEqual(t.reachedAt, 0f, $"tier {t.index} should follow tier 1");
            }
            finally
            {
                for (int i = 0; i < 4; i++) Fight.Open[i] = open[i];
                Tech.Done.Clear(); foreach (var d in done) Tech.Done.Add(d);
            }
        }

        // ---------------- Build A: raids and tier gates ----------------
        [Test]
        public void TierOne_IsTheColumns0To2ResearchSet()
        {
            int n = 0; foreach (var t in Tech.Nodes) if (t.col <= Fight.Tier1Cols) n++;
            Assert.AreEqual(14, n, "Smelter phase 2: tier 1 complete = the 14 techs in columns 0-2 (keys note Q4 cuts)");
            var done = new HashSet<string>(Tech.Done);
            try
            {
                Tech.Done.Clear();
                Assert.AreEqual(14, Fight.Tier1Left());
                foreach (var t in Tech.Nodes) if (t.col <= Fight.Tier1Cols) Tech.Done.Add(t.id);
                Assert.AreEqual(0, Fight.Tier1Left());
            }
            finally { Tech.Done.Clear(); foreach (var d in done) Tech.Done.Add(d); }
        }

        [Test]
        public void Breach_NeedsTierOneEvenWithACharge()
        {
            int c = Fight.Charges; bool t1 = Fight.Tier1Done;
            try
            {
                Fight.Charges = 1; Fight.Tier1Done = false;
                Assert.IsFalse(Fight.CanBreach, "a leftover charge must not open a breach before tier 1 is complete");
                Fight.Tier1Done = true;
                Assert.AreEqual(!Fight.Breaching && Fight.BreachCool <= 0, Fight.CanBreach);
            }
            finally { Fight.Charges = c; Fight.Tier1Done = t1; }
        }

        [TestCase(12, 0, 0, true, TestName = "Raid held: nobody got away")]
        [TestCase(12, 3, 0, true, TestName = "Raid held: a quarter got away")]
        [TestCase(12, 4, 0, true, TestName = "Raid held: a third got away")]
        [TestCase(12, 5, 0, false, TestName = "Raid lost: more than a third got away")]
        [TestCase(12, 0, 1, false, TestName = "Raid lost: you went down")]
        public void RaidHeld(int size, int escaped, int downs, bool held) => Assert.AreEqual(held, Fight.RaidHeld(size, escaped, downs));

        // ---------------- Build A items 2, 4, 7: the tension director, the stroke charge, the nest ----------------
        [Test]
        public void Noise_ComesFromShipsAgainstYourOwnAverage()
        {
            Director.Reset(); Fight.Attention = 0;
            for (int i = 0; i < 5; i++) Director.OnShip(10);
            float per = Knobs.Get("noise_per_ship", 10f);
            Assert.AreEqual(5 * per, Fight.Attention, 0.01f, "five average ships");
            float before = Fight.Attention;
            Assert.AreEqual(3f, Director.OnShip(30), 0.01f, "a ship 3x your average");
            Assert.AreEqual(Mathf.Min(Knobs.Get("noise_ship_cap", 30f), 3f * per), Fight.Attention - before, 0.01f, "capped");
            Assert.AreEqual(0f, Director.OnShip(0), "a flameout ships nothing");
            Director.Reset(); Fight.Attention = 0;
        }

        [Test]
        public void RaidPoints_GrowWithARootOfHaul()
        {
            Director.Reset();
            int p0 = Director.PointsNow; Director.Haul = 100; int p1 = Director.PointsNow; Director.Haul = 400; int p2 = Director.PointsNow;
            Assert.Less(p0, p1); Assert.Less(p1, p2);
            Assert.Less(p2 - p1, 2 * (p1 - p0) + 2, "a root: 4x the haul is not 4x the raid");
            Director.Reset();
        }

        [Test]
        public void Stroke_LockedUntilTheNestThenOnePerTenShipsHoldTwo()
        {
            StrikeCall.Reset();
            for (int i = 0; i < 20; i++) StrikeCall.OnShip(2, 1, 1f);
            Assert.AreEqual(0, StrikeCall.Stored.Count, "locked before the first nest");
            StrikeCall.Unlock();
            Assert.AreEqual(1, StrikeCall.Stored.Count, "the first stroke comes with the unlock");
            int ships = Knobs.GetI("stroke_ships", 10);
            for (int i = 0; i < ships - 1; i++) StrikeCall.OnShip(2, 1, 1f);
            Assert.AreEqual(1, StrikeCall.Stored.Count);
            StrikeCall.OnShip(2, 1, 1f);
            Assert.AreEqual(2, StrikeCall.Stored.Count, "one stroke per stroke_ships average ships");
            for (int i = 0; i < 30; i++) StrikeCall.OnShip(2, 1, 1f);
            Assert.AreEqual(StrikeCall.Cap, StrikeCall.Stored.Count, "held at stroke_hold");
            StrikeCall.Reset();
        }

        [Test]
        public void Nest_GunsDoAFifthStrokesDoFull()
        {
            var go = new GameObject("NestTest");
            try
            {
                var n = go.AddComponent<Nest>(); n.hp = 45f;
                n.Hit(1f, true);
                Assert.AreEqual(45f - Knobs.Get("nest_gun_mult", 0.2f), n.hp, 0.001f);
                n.Hit(10f, false);
                Assert.AreEqual(35f - Knobs.Get("nest_gun_mult", 0.2f), n.hp, 0.001f);
                Assert.IsTrue(StrikeCall.Unlocked, "hitting a nest counts as spotting it");
            }
            finally { Object.DestroyImmediate(go); Nest.ResetAll(); StrikeCall.Reset(); }
        }

        // ---------------- the bot's walk round the engine ----------------
        [Test]
        public void BotRoute_GoesRoundTheEngine()
        {
            float h = EngineCore.Half; var south = new Vector3(1.5f, 0, -h - 0.7f); var north = new Vector3(2f, 0, h + 3f); // any engine size (layout test bed)
            var route = BotPlayer.RouteAroundEngine(south, north);
            Assert.AreEqual(2, route.Count, "south to north needs two corners");
            foreach (var c in route) Assert.Greater(Mathf.Max(Mathf.Abs(c.x), Mathf.Abs(c.z)), EngineCore.Half + 1f);
            Assert.AreEqual(0, BotPlayer.RouteAroundEngine(south, new Vector3(10f, 0, -h - 14f)).Count, "a clear line needs no detour");
        }

        // ---------------- engine words only (hide-casino-words rule) ----------------
        static readonly Regex Literal = new Regex("\"(?:[^\"\\\\]|\\\\.)*\"");
        static readonly Regex Casino = new Regex(@"\b(jackpots?|payouts?|pays|spins?|bets?|gamble|casino|odds|cards?|in your hand)\b", RegexOptions.IgnoreCase);

        [Test, Ignore("Known leaks waiting on board card code-casino-words; un-ignore once the words are replaced")]
        public void PlayerText_HasNoCasinoWords()
        {
            var hits = new List<string>();
            foreach (var f in Directory.GetFiles(Path.Combine(Application.dataPath, "_Game/Scripts"), "*.cs"))
            {
                var lines = File.ReadAllLines(f);
                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (line.TrimStart().StartsWith("//") || line.Contains("Telemetry.Log")) continue;
                    foreach (Match m in Literal.Matches(line))
                        if (Casino.IsMatch(m.Value)) hits.Add($"{Path.GetFileName(f)}:{i + 1} {m.Value}");
                }
            }
            Assert.IsEmpty(hits, "Casino words in player text:\n" + string.Join("\n", hits));
        }
        // Item 7 (director 2026-12-02, option a): the power level (burn, surge, ship) no longer swells the heat edge, and the edge is a
        // sum of sources that later upgrades add to.
        [Test]
        public void HeatEdge_IgnoresPowerLevel_AndSumsItsSources()
        {
            float s0 = Power.Lift, m0 = Power.SurgeMult;
            try
            {
                Power.Lift = 0f; float flat = Power.HeatR, rad = Power.Radius;
                Power.Lift = 1f; Power.SurgeMult = 3f; // the level a big burn or a ship's lift gives (heat carry-over step 2: Lift replaces the 40 s Surge)
                Assert.Greater(Power.Level, 2f, "the surge should lift the power level");
                Assert.AreEqual(flat, Power.HeatR, 1e-4f, "the heat edge must not swell with the power level");
                Assert.AreEqual(rad, Power.Radius, 1e-4f, "the field radius must not swell with the power level");
                Power.HeatSources.Add(() => 7f);
                try { Assert.AreEqual(flat + 7f, Power.HeatR, 1e-4f, "an added source adds its metres"); }
                finally { Power.HeatSources.RemoveAt(Power.HeatSources.Count - 1); }
            }
            finally { Power.Lift = s0; Power.SurgeMult = m0; }
        }
        // Locked coder-integrity-0 (option c): integrity 0 = the engine goes dark. Machines and belts stop (Power.At = 0, the
        // factor Grid ticks every building with); walls, chests and the engine keep going. Mended above 0, they run again.
        [Test]
        public void IntegrityZero_StopsDrillAndBelt_MendRunsThemAgain()
        {
            float was = GameState.Integrity;
            int smelterWas = EngineCore.SmelterOnForTest; EngineCore.SmelterOnForTest = 1; // M1 v2 C1-1: the old Engine power rule (engine_smelter_on 1)
            var objs = new List<GameObject>();
            T Make<T>(string n) where T : Building, new() => new T(); // plain-data base: buildings are plain objects (no GameObject)
            try
            {
                var drill = Make<Drill>("test drill"); var belt = Make<BeltTile>("test belt");
                var wall = Make<Wall>("test wall"); var chest = Make<Chest>("test chest");
                GameState.Integrity = 0f;
                Assert.IsTrue(Power.Dark, "integrity 0 is dark");
                Assert.AreEqual(0f, Power.At(drill), "a drill stops while dark");
                Assert.AreEqual(0f, Power.At(belt), "a belt stops while dark");
                Assert.AreEqual(1f, Power.At(wall), "walls are unaffected");
                Assert.AreEqual(1f, Power.At(chest), "chests are unaffected");
                GameState.Integrity = 5f; // a ship with parts mended it
                Assert.IsFalse(Power.Dark, "mended above 0 is not dark");
                Assert.AreEqual(1f, Power.At(belt), "the belt runs again");
                Assert.AreEqual(Power.Covers(drill.Centre) ? Power.Level : 0f, Power.At(drill), "the drill is back on the normal power rule");
            }
            finally { GameState.Integrity = was; EngineCore.SmelterOnForTest = smelterWas; foreach (var g in objs) Object.DestroyImmediate(g); }
        }
        // Locked fight-knocker-charge-tell: three knocks, spread evenly over the 0.6 s tell, the first at once, all before the charge.
        [Test]
        public void KnockerTell_ThreeKnocksSpreadOverTheTell()
        {
            Assert.AreEqual(0.6f, Knobs.Get("fight_knocker_charge_tell_s", -1f), 1e-4f, "the tell knob is 0.6 s");
            Assert.AreEqual(3, Gleaner.TellKnocks);
            float tell = 0.6f, last = -1f;
            for (int i = 0; i < Gleaner.TellKnocks; i++)
            {
                float k = Gleaner.KnockAt(i, tell);
                Assert.Greater(k, last, "knocks come in order"); Assert.Less(k, tell, "every knock is before the charge");
                if (i > 0) Assert.AreEqual(tell / 3f, k - last, 1e-4f, "evenly spread"); last = k;
            }
            Assert.AreEqual(0f, Gleaner.KnockAt(0, tell), "the first knock is at once");
        }
    }
}
