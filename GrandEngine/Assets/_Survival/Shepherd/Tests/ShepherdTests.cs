using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Shepherd.Tests
{
    // PATROL-MAKE-1. All of it runs without a scene and without Unity running: the real csv rows are read from the project's folder.
    // round: the 14 the stats are made for. The rifle's row in the trunk is still 10 (TheRifleRowIsStillTen says when that changes).
    public class ShepherdTests
    {
        const float Round = 14f; const float Dt = 0.05f;
        static string Assets() { for (var d = new DirectoryInfo(Directory.GetCurrentDirectory()); d != null; d = d.Parent) foreach (var s in new[] { "Assets/StreamingAssets", "GrandEngine/Assets/StreamingAssets" }) if (Directory.Exists(Path.Combine(d.FullName, s))) return Path.Combine(d.FullName, s); throw new DirectoryNotFoundException(); }
        static Table Read(string name) { var t = TableReader.Parse(EnemyTables.Specs().First(s => s.Name == name), File.ReadAllText(Path.Combine(Assets(), "Tables", name + ".csv")), name); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); return t; }
        /// <summary>It plants on sight, forgets after 5 s and never comes after anybody: what most tests need. The waiting and the three bands have tests of their own</summary>
        static ShepherdNumbers Nums() => new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f };
        static EnemyKind Kind(string id) => EnemyKind.From(Read("enemies"), Read("enemy_parts"), id, new ShepherdNumbers { plateMagazines = SheetRow("shepherd.plate_magazines"), rifleRounds = SheetRow("rifle.magazine") }.PlateHealth);
        static ShepherdTier Tier(int t = 1) { var r = ShepherdTier.From(Read("shepherd_tiers"), t); r.WakeS *= 0.5f; return r; } // the tests run at the clips' own speed
        static float SheetRow(string name) { foreach (var l in File.ReadAllLines(Path.Combine(Assets(), "Balance", "numbers.csv"))) if (l.StartsWith(name + ",")) return float.Parse(l.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture); return float.NaN; }
        static PatrolSquad Squad(ShepherdNumbers n, int seed = 1, int id = 3, int tier = 1, RiseGround f = null) => new PatrolSquad(id, seed, Vector3.zero, Tier(tier), Kind("shepherd"), Kind("roller"), f ?? new RiseGround(seed, n), n);
        static List<Seen> See(params (int id, float x, float z, bool seen)[] p) => p.Select(q => new Seen { Player = q.id, At = new Vector3(q.x, 0f, q.z), There = q.seen, RangeM = 200f, TallM = 1.8f }).ToList();
        static int HitsToKill(EnemyLife l, string part) { int c = 0; while (!l.Dead) { l.Hit(0, part, Round); if (++c > 1000) Assert.Fail("never dies"); } return c; }
        static int HitsToBreak(EnemyLife l, string part) { int c = 0; while (!l.Lost(part)) { l.Hit(0, part, Round); if (++c > 1000) Assert.Fail("never breaks"); } return c; }
        // wall rollers go to their goal at 2.5 m/s; the free ones stay where they are
        static void Run(PatrolSquad s, float seconds, List<Seen> players, Action<PatrolSquad> each = null, bool move = true)
        {
            for (int k = Mathf.RoundToInt(seconds / Dt); k > 0; k--)
            {
                s.Step(Dt, players); each?.Invoke(s); if (s.State == ShepherdState.Walks) s.At = Vector3.MoveTowards(s.At, s.Path.To, s.WalkSpeed * Dt);
                if (move) foreach (var r in s.Rollers) if (r.State == RollerState.ToWall || r.State == RollerState.InWall) r.At = Vector3.MoveTowards(r.At, r.Goal, 2.5f * Dt);
            }
        }

        // ---------------- 1 stats ----------------
        [Test] public void ARollerTakesEightInTheBodyAndFourInTheCore()
        {
            var two = new EnemyLife(Kind("roller"), 1, 1); Assert.AreEqual(56f, two.Most("roller_core")); for (int i = 0; i < 7; i++) Assert.IsFalse(two.Hit(0, "roller_body", Round).Died); for (int i = 0; i < 3; i++) Assert.IsFalse(two.Hit(0, "roller_core", Round).Died, "the pools do not mix"); Assert.AreEqual(14f, two.Health, 0.001f); Assert.AreEqual(14f, two.Left("roller_core"), 0.001f); Assert.IsTrue(two.Hit(0, "roller_body", Round).Died); Assert.IsFalse(two.Lost("roller_core"), "the body at zero: the core is whole");
            Assert.AreEqual(8, HitsToKill(new EnemyLife(Kind("roller"), 1, 1), "roller_body")); Assert.AreEqual(4, HitsToKill(new EnemyLife(Kind("roller"), 1, 1), "roller_core"));
        }
        [Test] public void AModuleShowsAliveDamagedDead()
        {
            var l = new EnemyLife(Kind("shepherd"), 1, 1); const string m = "shepherd_walk_drive"; Assert.AreEqual(Vital.Alive, VitalRule.Of(l, m, 0.5f)); HitsToBreak(l, "shepherd_hip"); Assert.AreEqual(Vital.Alive, VitalRule.Of(l, m, 0.5f));
            bool hurt = false; for (int i = 0; i < 400 && !l.Lost(m); i++) { l.Hit(0, m, 1f); hurt |= VitalRule.Of(l, m, 0.5f) == Vital.Damaged; } Assert.IsTrue(hurt); Assert.AreEqual(Vital.Dead, VitalRule.Of(l, m, 0.5f)); Assert.AreNotEqual(Vital.Dead, VitalRule.Of(l, "shepherd_arm_drive", 0.5f));
        }
        [Test] public void TheHeartBeatsOnceInOneAndAHalfSecondsAndTwiceAsFastHurt()
        {
            int Beats(bool hurt) { int b = 0; bool up = false; for (float t = 0f; t < 30f; t += 0.01f) { bool now = VitalRule.Heart(t, hurt) > (hurt ? 0.62f : 0.7f); if (now && !up) b++; up = now; } return b; }
            Assert.AreEqual(20, Beats(false)); Assert.AreEqual(40, Beats(true)); Assert.Less(VitalRule.Heart(1.2f, false), 0.05f);
        }
        [Test] public void TwoPoolsTheBodyAndHalfOfItInTheCoreAndNothingMultiplies()
        {
            var k = Kind("shepherd"); Assert.AreEqual(2800f, k.Health); Assert.AreEqual(k.Health, Tier().Health); var l = new EnemyLife(k, 1, 1); Assert.AreEqual(1400f, l.Most("shepherd_core")); Assert.AreEqual(200, HitsToKill(new EnemyLife(k, 1, 1), "shepherd_body"));
            foreach (var p in k.Parts) { if (p.Kind == EnemyPart.Core || p.Kind == EnemyPart.Component) Assert.AreEqual(1f, p.PartX, p.Id); Assert.LessOrEqual(p.BodyX, 1f, p.Id); if (p.Kind == EnemyPart.Plate) Assert.AreEqual(0f, p.BodyX, p.Id); }
        }
        [Test] public void TheCoreGrowsBrighterAsItsHealthGoesAndFlickersUnderAQuarter()
        {
            float L(float t, float left) => VitalRule.CoreLight(t, left, 0.25f, 3f); Assert.AreEqual(1f, L(3f, 1f)); float was = 0f; for (float h = 1f; h >= 0.25f; h -= 0.05f) { float a = L(0f, h); Assert.Greater(a, was); was = a; for (float t = 0f; t < 5f; t += 0.03f) Assert.AreEqual(a, L(t, h), "steady"); }
            int outs = 0, all = 0; for (float t = 0f; t < 20f; t += 1f / 15f) { all++; if (L(t, 0.2f) < 1.5f) outs++; } Assert.Greater(outs, all / 5); Assert.Less(outs, all / 2);
        }
        [Test] public void ARoundInAModuleTakesFromTheBodyAndCountsTowardItsBreak()
        {
            foreach (var (guard, m, job, keeps) in new[] { ("shepherd_shoulder", "shepherd_arm_drive", "blows", "walk"), ("shepherd_hip", "shepherd_walk_drive", "walk", "blows") })
            {
                var l = new EnemyLife(Kind("shepherd"), 1, 1); HitsToBreak(l, guard); Assert.AreEqual(2800f, l.Health, "its guard takes nothing from the body"); int c = HitsToBreak(l, m); Assert.AreEqual(20, c); Assert.AreEqual(2800f - c * Round, l.Health, 1e-3f); Assert.AreEqual(0, l.Works(job)); Assert.AreEqual(1, l.Works(keeps)); Assert.AreEqual(1400f, l.Left("shepherd_core"), "the core is another pool");
                float was = l.Health; var a = l.Hit(0, m, Round); Assert.IsFalse(a.Blocked); Assert.IsNull(a.Broke, "it breaks once"); Assert.AreEqual(was - Round, l.Health, 1e-3f, "broken: the round meets the frame");
            }
        }
        [Test] public void NothingPassesAPlateUntilItIsOff()
        {
            foreach (var plate in Kind("shepherd").Parts.Where(x => x.Kind == EnemyPart.Plate))
            {
                var l = new EnemyLife(Kind("shepherd"), 1, 1); HitsToBreak(l, plate.Id); Assert.AreEqual(2800f, l.Health, plate.Id);
                foreach (var c in plate.Covers) Assert.IsTrue(l.Open(c), c);
            }
            var m = new EnemyLife(Kind("shepherd"), 1, 1);
            foreach (var c in Kind("shepherd").Parts.Where(x => x.Kind == EnemyPart.Component || x.Kind == EnemyPart.Core)) { Assert.IsTrue(m.Hit(0, c.Id, 500f).Blocked, c.Id); Assert.IsFalse(m.Lost(c.Id)); }
            Assert.AreEqual(2800f, m.Health);
        }
        [Test] public void OneCoreTwoModulesEightPlates()
        {
            var k = Kind("shepherd"); int N(string kind) => k.Parts.Count(p => p.Kind == kind); Assert.AreEqual(1, N(EnemyPart.Core)); Assert.AreEqual(2, N(EnemyPart.Component)); Assert.AreEqual(8, N(EnemyPart.Plate)); foreach (var p in k.Parts) if (p.Kind == EnemyPart.Plate && p.Id != "shepherd_hood" && p.Id != "shepherd_hip_right") Assert.IsNotEmpty(p.Covers, p.Id);
            foreach (var job in new[] { "blows", "rail", "wall", "walk", "life" }) Assert.AreEqual(1, new EnemyLife(k, 1, 1).Works(job), job); // a word misspelt in the table would be a Shepherd that never does it
        }
        [Test] public void RoundsToEachEndAsOnSystemsSheet()
        {
            EnemyLife New() => new EnemyLife(Kind("shepherd"), 1, 1);
            foreach (var (p, all) in new[] { ("shepherd_front", 168), ("shepherd_left", 168), ("shepherd_right", 168), ("shepherd_back", 168) }) { var l = New(); Assert.AreEqual(all, HitsToBreak(l, p) + HitsToKill(l, "shepherd_core"), p); }
            var h = New(); Assert.AreEqual(88, HitsToBreak(h, "shepherd_shoulder") + HitsToBreak(h, "shepherd_arm_drive")); Assert.AreEqual(0, h.Works("blows")); Assert.AreEqual(1, h.Works("walk"));
            foreach (var p in new[] { "shepherd_hip" }) { var l = New(); Assert.AreEqual(88, HitsToBreak(l, p) + HitsToBreak(l, "shepherd_walk_drive"), p); Assert.AreEqual(0, l.Works("walk")); Assert.AreEqual(1, l.Works("blows")); }
            Assert.AreEqual(200, HitsToKill(New(), "shepherd_body"));
        }
        [Test] public void APlateOffOpensItsOwnSideOnly()
        {
            foreach (var (plate, side) in new[] { ("shepherd_front", "front"), ("shepherd_back", "back"), ("shepherd_left", "left"), ("shepherd_right", "right") })
            {
                var l = new EnemyLife(Kind("shepherd"), 1, 1); HitsToBreak(l, plate);
                foreach (var (p2, s2) in new[] { ("shepherd_front", "front"), ("shepherd_back", "back"), ("shepherd_left", "left"), ("shepherd_right", "right") })
                {
                    bool open = s2 == side; Assert.AreEqual(open, l.Open("shepherd_core", s2)); Assert.AreEqual(open ? "shepherd_core" : p2, HitSide.Part(l, "shepherd_core", s2)); Assert.AreEqual(open ? "shepherd_body" : p2, HitSide.Part(l, "shepherd_body", s2));
                    float was = l.Left("shepherd_core"); l.Hit(0, "shepherd_core", 1f, s2); Assert.AreEqual(open ? was - 1f : was, l.Left("shepherd_core")); Assert.AreEqual(2800f, l.Health);
                }
                Assert.IsNull(HitSide.Part(l, "shepherd_core", "top")); Assert.AreEqual(side == "front" ? "shepherd_body" : "shepherd_back", HitSide.Part(l, "shepherd_back", side == "front" ? "front" : "back"));
            }
        }
        [Test] public void AModuleIsBehindItsGuardAndTheRightHipHasNone()
        {
            var l = new EnemyLife(Kind("shepherd"), 1, 1); Assert.AreEqual("shepherd_shoulder", HitSide.Part(l, "shepherd_arm_drive", "back")); HitsToBreak(l, "shepherd_shoulder"); Assert.AreEqual("shepherd_arm_drive", HitSide.Part(l, "shepherd_arm_drive", "back")); Assert.AreEqual("shepherd_hip", HitSide.Part(l, "shepherd_walk_drive", "right")); Assert.IsNull(HitSide.Part(l, "shepherd_iron", "front"));
        }
        [Test] public void TheSideIsTheFaceTheLineComesInBy()
        {
            var mid = new Vector3(0f, 0.68f, 0.52f); var half = new Vector3(0.5f, 0.74f, 0.7f); string At(float x, float y, float z) { var from = new Vector3(x, y, z); return HitSide.Of(from, mid - from, mid, half); }
            Assert.AreEqual("front", At(0f, 0f, 9f)); Assert.AreEqual("back", At(0f, 0f, -9f)); Assert.AreEqual("right", At(9f, 0f, 0f)); Assert.AreEqual("left", At(-9f, 0f, 0f)); Assert.AreEqual("top", At(0f, 9f, 0.5f)); Assert.AreEqual("under", At(0f, -9f, 0.5f));
            Assert.AreEqual("front", HitSide.Of(mid, Vector3.back, mid, half), "from inside"); Assert.AreEqual("left", HitSide.Of(new Vector3(-9f, 5f, 0f), Vector3.right, mid, half), "past it");
        }
        [Test] public void SolidIronTakesNothing() { var l = new EnemyLife(Kind("shepherd"), 1, 1); for (int i = 0; i < 500; i++) { var a = l.Hit(0, "shepherd_iron", Round); Assert.IsTrue(a.Blocked); Assert.IsNull(a.Broke); } Assert.AreEqual(2800f, l.Health); }
        [Test] public void AKillThroughTheBodySparesEveryPartThroughTheCoreAboutHalf()
        {
            var l = new EnemyLife(Kind("shepherd"), 1, 1); HitsToKill(l, "shepherd_body"); CollectionAssert.AreEquivalent(new[] { "shepherd_core", "shepherd_arm_drive", "shepherd_walk_drive" }, l.Whole());
            int whole = 0; for (int id = 0; id < 1000; id++) { var c = new EnemyLife(Kind("shepherd"), id, 5); HitsToBreak(c, "shepherd_front"); HitsToKill(c, "shepherd_core"); Assert.IsFalse(c.Whole().Contains("shepherd_core")); whole += c.Whole().Count; var again = new EnemyLife(Kind("shepherd"), id, 5); HitsToBreak(again, "shepherd_front"); HitsToKill(again, "shepherd_core"); CollectionAssert.AreEqual(c.Whole(), again.Whole()); }
            Assert.AreEqual(0.5f, whole / 1000f / 2f, 0.05f);
        }
        [Test] public void TheCoreHasItsOwnHealthAndOnlyItsLossLosesIt()
        {
            EnemyLife Open(float health = 0f) { var o = new EnemyLife(Kind("shepherd"), 1, 1, health); HitsToBreak(o, "shepherd_front"); return o; }
            var l = Open(); Assert.AreEqual(1400f, l.Most("shepherd_core")); Assert.AreEqual(300f, Open(600f).Most("shepherd_core"), "a stronger tier, a stronger core");
            for (int i = 0; i < 99; i++) { var a = l.Hit(0, "shepherd_core", Round); Assert.IsFalse(a.Blocked || a.Died); } Assert.AreEqual(2800f, l.Health); Assert.AreEqual(14f, l.Left("shepherd_core"), 1e-3f); Assert.AreEqual(Vital.Damaged, VitalRule.Of(l, "shepherd_core", 0.5f));
            int body = HitsToKill(l, "shepherd_body"); Assert.AreEqual(200, body, "a hurt core does not hasten the slow way"); CollectionAssert.Contains(l.Whole(), "shepherd_core"); Assert.AreEqual(Vital.Kept, VitalRule.Of(l, "shepherd_core", 0.5f));
            var q = Open(); Assert.AreEqual(100, HitsToKill(q, "shepherd_core")); CollectionAssert.DoesNotContain(q.Whole(), "shepherd_core"); Assert.AreEqual(0f, q.Health); Assert.AreEqual(Vital.Dead, VitalRule.Of(q, "shepherd_core", 0.5f));
            var s = Open(); s.Hit(0, "shepherd_core", 700f); s.CoreIs(0.25f); Assert.AreEqual(700f, s.Most("shepherd_core"), 0.01f); Assert.AreEqual(350f, s.Left("shepherd_core"), 0.01f);
        }
        [Test] public void TheKillerIsNamedAndADeadOneTakesNoMore() { var l = new EnemyLife(Kind("roller"), 1, 1); l.Hit(4, "roller_body", 50f); l.Hit(9, "roller_body", 500f); Assert.AreEqual(9, l.KilledBy); Assert.IsTrue(l.Hit(4, "roller_body", 50f).Blocked); Assert.AreEqual(9, l.KilledBy); }
        [Test] public void TheRifleRowIsStillTen() { Assert.AreEqual(10f, SheetRow("rifle.damage"), "the rifle's row changed: with 14 the roller's 8 and 4 hold in the game; mend this test"); }

        // ---------------- 2 the patrol ----------------
        [Test] public void ItWalksWithFiveToSevenAwakeAndAllCountsCome()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var c = new HashSet<int>(); for (int id = 0; id < 60; id++) { var s = Squad(n, 7, id); c.Add(s.Rollers.Count); Assert.IsTrue(s.Rollers.All(r => r.Drops)); }
            CollectionAssert.AreEquivalent(new[] { 5, 6, 7 }, c);
        }
        [Test] public void UnseenItNeverStrikes() { var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); int was = s.Rollers.Count; Run(s, 120f, See((0, 30f, 0f, false)), q => Assert.IsEmpty(q.Events)); Assert.AreEqual(was, s.Rollers.Count); Assert.Greater(s.Path.Leg, 2); }
        [Test] public void OneBlowEachTwoSecondsWakesOneUpToTwentyAndNoFurther()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, wakesABlow = 1, clipSpeed = 1f, walkMs = 1.2f }); int start = s.Rollers.Count; float t = 0f; var blows = new List<float>(); int woke = 0;
            Run(s, 90f, See((0, 25f, 0f, true)), q => { t += Dt; foreach (var e in q.Events) { if (e.Kind == PatrolEventKind.Blow) blows.Add(t - e.Late); if (e.Kind == PatrolEventKind.Woke) woke++; } Assert.LessOrEqual(q.Rollers.Count, 20); });
            Assert.AreEqual(3.8f, blows[0], 0.11f); for (int i = 1; i < blows.Count; i++) Assert.AreEqual(2f, blows[i] - blows[i - 1], 0.01f);
            Assert.AreEqual(20, s.Rollers.Count); Assert.AreEqual(20 - start, woke); Assert.IsTrue(s.Rollers.Where(r => r.Woken).All(r => !r.Drops)); Assert.Greater(blows.Count, woke);
        }
        [Test] public void AtHalfItsSpeedTheBlowsComeHalfAsOftenAndOneBlowMayWakeTwo()
        {
            foreach (int two in new[] { 1, 2 })
            {
                var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, wakesABlow = two }); s.Tier.WakeS = ShepherdTier.From(Read("shepherd_tiers"), 1).WakeS; float t = 0f; var blows = new List<float>(); int woke = 0; Run(s, 24f, See((0, 25f, 0f, true)), q => { t += Dt; foreach (var e in q.Events) { if (e.Kind == PatrolEventKind.Blow) blows.Add(t - e.Late); if (e.Kind == PatrolEventKind.Woke) woke++; } });
                Assert.AreEqual(7.6f, blows[0], 0.11f); for (int i = 1; i < blows.Count; i++) Assert.AreEqual(4f, blows[i] - blows[i - 1], 0.01f); Assert.AreEqual(blows.Count * two, woke);
            }
        }
        // ---- its three ground strikes (the director 2 Jan: "So no swinging anymore"): a ring round the hammer
        static PatrolSquad Near(ShepherdNumbers n, List<Seen> p, Func<Vector3, Vector3, bool> clear = null) { var s = new PatrolSquad(3, 1, Vector3.zero, Tier(1), Kind("shepherd"), Kind("roller"), new RiseGround(1, n), n, clear); s.BodyFace = Vector3.forward; s.Eyes.ConeDeg = 360f; return s; }
        static List<(float t, PatrolEvent e)> Struck(PatrolSquad s, List<Seen> p, float secs, Action<PatrolSquad> each = null, float dt = Dt) { var l = new List<(float, PatrolEvent)>(); for (int i = 1; i <= Mathf.RoundToInt(secs / dt); i++) { s.Step(dt, p); foreach (var e in s.Events) l.Add((i * dt - e.Late, e)); each?.Invoke(s); } return l; }
        static readonly Vector3 Ham = new Vector3(1.56f, 0f, 1.8f); // the hammer of one that stands at 0 and looks along z
        static List<Seen> From(float m, float deg = 0f, int id = 0) { var at = Ham + Flat2(deg) * m; return See((id, at.x, at.z, true)); } static Vector3 Flat2(float deg) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0f, Mathf.Cos(deg * Mathf.Deg2Rad));
        static ShepherdNumbers Calm() => new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, chargeNearM = 0f }; // no charged one
        static bool Kinds(PatrolEvent e, PatrolEventKind kind, StrikeKind k) => e.Kind == kind && e.Strike == k;
        static List<(float t, PatrolEvent e)> Of(List<(float t, PatrolEvent e)> l, PatrolEventKind kind, StrikeKind k) => l.Where(x => Kinds(x.e, kind, k)).ToList();

        [Test] public void TheCallComesWithThePlantingAndHurtsWithinThreeMetresOfTheHammerNotOfTheBody()
        {
            foreach (var (m, deg, hit) in new[] { (2.9f, 0f, true), (2.9f, 90f, true), (2.9f, 180f, true), (3.1f, 0f, false), (3.1f, 180f, false) })
            {
                var p = From(m, deg); var l = Struck(Near(Calm(), p), p, 6f); var land = Of(l, PatrolEventKind.Strikes, StrikeKind.Call); Assert.AreEqual(1, land.Count); Assert.AreEqual(l.First(x => x.e.Kind == PatrolEventKind.Planted).t, land[0].t, 1e-3f); Assert.Less(Vector3.Distance(Ham, land[0].e.At), 0.01f);
                var h = Of(l, PatrolEventKind.StrikeHits, StrikeKind.Call); Assert.AreEqual(hit ? 1 : 0, h.Count, $"{m} m, {deg} deg"); if (hit) { Assert.AreEqual(20f, h[0].e.Harm); Assert.AreEqual(1.5f, h[0].e.M, "and it pushes him off"); Assert.AreEqual(0f, h[0].e.DownS); }
            }
        }
        [Test] public void ThePulseBeatsEachTwoSecondsWhileRollersAreOutAndPushesAwayFromTheHammer()
        {
            var p = From(3.9f, 200f); var l = Struck(Near(Calm(), p), p, 30f); var k = Of(l, PatrolEventKind.Strikes, StrikeKind.Pulse); var h = Of(l, PatrolEventKind.StrikeHits, StrikeKind.Pulse); Assert.Greater(k.Count, 8); Assert.AreEqual(k.Count, h.Count); Assert.AreEqual(l.First(x => x.e.Kind == PatrolEventKind.Blow).t, k[0].t, 1e-3f, "the first goes with the first blow");
            for (int i = 1; i < k.Count; i++) Assert.AreEqual(2f, k[i].t - k[i - 1].t, 1e-3f); foreach (var x in h) { Assert.AreEqual(5f, x.e.Harm); Assert.AreEqual(1.5f, x.e.M); Assert.AreEqual(0f, x.e.DownS, "he stays on his feet"); Assert.Greater(Vector3.Dot(x.e.Way, Flat2(200f)), 0.999f); }
            p = From(4.1f); Assert.AreEqual(0, Of(Struck(Near(Calm(), p), p, 12f), PatrolEventKind.StrikeHits, StrikeKind.Pulse).Count);
        }
        [Test] public void EachDropIsOnePulseAlsoWhenItWakesNobody()
        {
            var n = Calm(); n.wakesABlow = 0; var p = From(3f); var s = Near(n, p); s.Rollers.Clear(); var l = Struck(s, p, 20f); int blows = l.Count(x => x.e.Kind == PatrolEventKind.Blow); Assert.Greater(blows, 2); Assert.AreEqual(blows, Of(l, PatrolEventKind.Strikes, StrikeKind.Pulse).Count);
        }
        [Test] public void WhoStaysNearMakesItChargeAndTheBigOneThrowsHimAway()
        {
            var n = Nums(); var p = From(5f, 90f); var s = Near(n, p); var l = Struck(s, p, 60f); var b = l.Where(x => x.e.Kind == PatrolEventKind.ChargeBegins).ToList(); var k = Of(l, PatrolEventKind.Strikes, StrikeKind.Charged); var h = Of(l, PatrolEventKind.StrikeHits, StrikeKind.Charged); Assert.GreaterOrEqual(k.Count, 4); Assert.AreEqual(k.Count, h.Count);
            Assert.AreEqual(l.First(x => x.e.Kind == PatrolEventKind.Planted).t + n.chargeHoldS, b[0].t, 0.11f); var lengths = new List<float>(); for (int i = 0; i < k.Count; i++) { float c = k[i].t - b[i].t; lengths.Add(c); Assert.GreaterOrEqual(c, 3.94f); Assert.LessOrEqual(c, 5.06f); Assert.AreEqual(40f, h[i].e.Harm); Assert.AreEqual(3.5f, h[i].e.M); Assert.AreEqual(1.2f, h[i].e.DownS); Assert.Greater(Vector3.Dot(h[i].e.Way, Vector3.right), 0.999f); }
            Assert.Greater(lengths.Max() - lengths.Min(), 0.15f, "no rhythm"); for (int i = 1; i < k.Count; i++) Assert.AreEqual(n.chargeRestS + n.chargeHoldS, b[i].t - k[i - 1].t, 0.11f);
            foreach (var (bt, kt) in b.Zip(k, (x, y) => (x.t, y.t))) Assert.IsFalse(l.Any(x => x.t > bt + 1e-3f && x.t < kt - 1e-3f && (x.e.Kind == PatrolEventKind.Blow || Kinds(x.e, PatrolEventKind.Strikes, StrikeKind.Pulse))), "while it charges it wakes nobody and does not pulse");
            Assert.AreEqual(b[0].t, Struck(Near(n, p), p, 20f).First(x => x.e.Kind == PatrolEventKind.ChargeBegins).t, 1e-4f, "the same on every machine");
        }
        [Test] public void TheBigOneReachesFivePointSevenAndHeWhoLeavesInTimeIsSafeButItComes()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, chargeNearM = 9f }; foreach (var (m, hit) in new[] { (0.5f, true), (5.6f, true), (5.8f, false) }) { var p = From(m); Assert.AreEqual(hit, Of(Struck(Near(n, p), p, 14f), PatrolEventKind.StrikeHits, StrikeKind.Charged).Count > 0, m + " m"); }
            var q = From(5f); var s = Near(Nums(), q); for (float t = 0f; t < 12f && s.State != ShepherdState.Charges; t += Dt) s.Step(Dt, q); Assert.AreEqual(ShepherdState.Charges, s.State); var away = From(9f); var l = Struck(s, away, 6f); Assert.AreEqual(1, Of(l, PatrolEventKind.Strikes, StrikeKind.Charged).Count); Assert.AreEqual(0, Of(l, PatrolEventKind.StrikeHits, StrikeKind.Charged).Count);
        }
        [Test] public void TwoSecondsNearAndAwayAgainNeverMakesItCharge()
        {
            var near = From(5f); var off = From(7f); var s = Near(Nums(), near); for (int i = 0; i < 1200; i++) { s.Step(Dt, i / 40 % 2 == 0 ? near : off); Assert.AreNotEqual(ShepherdState.Charges, s.State); }
        }
        // he stands in the ring and presses his roll so long before the blow (he is not moved: the window alone is the test)
        static (int hits, int dodged) Pressed(StrikeKind k, float before, float dt)
        {
            var n = k == StrikeKind.Charged ? Nums() : Calm(); var p = From(2f); float meets = Of(Struck(Near(n, p), p, 14f, null, dt), PatrolEventKind.Strikes, k)[0].t; p = From(2f); var s = Near(n, p); int hits = 0, dodged = 0;
            for (int i = 1; i <= Mathf.CeilToInt((meets + 0.5f) / dt); i++) { float t = i * dt; var q = p[0]; q.RolledS = t >= meets - before ? t - (meets - before) : Dodge.Never; p[0] = q; s.Step(dt, p); foreach (var e in s.Events) { if (Kinds(e, PatrolEventKind.StrikeHits, k) && Mathf.Abs(t - e.Late - meets) < 0.05f) hits++; if (Kinds(e, PatrolEventKind.StrikeDodged, k) && Mathf.Abs(t - e.Late - meets) < 0.05f) dodged++; } } return (hits, dodged);
        }
        [Test] public void ARollOnTheMomentSavesFromAllThreeEarlyOrLateDoesNot()
        {
            foreach (StrikeKind k in new[] { StrikeKind.Call, StrikeKind.Pulse, StrikeKind.Charged }) foreach (float dt in new[] { 1f / 120f, 1f / 30f, 0.1f }) { Assert.AreEqual((0, 1), Pressed(k, 0.15f, dt), $"{k} on it, {dt}"); Assert.AreEqual((1, 0), Pressed(k, 0.32f, dt), $"{k} early, {dt}"); Assert.AreEqual((0, 1), Pressed(k, 0.05f, dt), $"{k} just before it, {dt}"); /* since 3 Jan he is safe from the press on */ Assert.AreEqual((1, 0), Pressed(k, -0.1f, dt), $"{k} after, {dt}"); }
        }
        [Test] public void AJumpDoesNotSaveAHighWallDoes()
        {
            foreach (var (up, hit) in new[] { (1.3f, true), (3.2f, false) }) foreach (StrikeKind k in new[] { StrikeKind.Call, StrikeKind.Pulse, StrikeKind.Charged }) { var p = From(2f); var q = p[0]; q.At.y = up; p[0] = q; Assert.AreEqual(hit, Of(Struck(Near(k == StrikeKind.Charged ? Nums() : Calm(), p), p, 14f), PatrolEventKind.StrikeHits, k).Count > 0, $"{k} {up} m up"); }
        }
        [Test] public void AWallStopsAStrikeOnlyWithItsRow()
        {
            foreach (float row in new[] { 0f, 1f }) { var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, strikeWallsStop = row }; var p = From(2f); var l = Struck(Near(n, p, (a, b) => a.y > 1f || b.y > 1f), p, 14f); Assert.AreEqual(row < 0.5f, l.Any(x => x.e.Kind == PatrolEventKind.StrikeHits)); Assert.AreEqual(row > 0.5f, l.Any(x => x.e.Kind == PatrolEventKind.StrikeWalled)); }
        }
        [Test] public void EveryPlayerInTheRingIsTestedOnTheirOwn()
        {
            var at = new List<Seen>(); at.AddRange(From(2f, 0f, 0)); at.AddRange(From(5f, 120f, 7)); at.AddRange(From(2f, 90f, 9)); at.AddRange(From(8f, 0f, 11)); var q = at[2]; q.RolledS = 0.1f; at[2] = q; var l = Struck(Near(Nums(), at), at, 14f);
            CollectionAssert.AreEquivalent(new[] { 0, 7 }, Of(l, PatrolEventKind.StrikeHits, StrikeKind.Charged).Select(x => x.e.Player)); CollectionAssert.AreEquivalent(new[] { 9 }, Of(l, PatrolEventKind.StrikeDodged, StrikeKind.Charged).Select(x => x.e.Player)); CollectionAssert.AreEquivalent(new[] { 0 }, Of(l, PatrolEventKind.StrikeHits, StrikeKind.Call).Select(x => x.e.Player));
        }
        [Test] public void TheBigOneThrowsRollersOutOfTheRingAndOutOfTheWallAndHurtsNone()
        {
            var n = Nums(); var p = From(5f, 0f); var s = Near(n, p); for (float t = 0f; t < 12f && s.State != ShepherdState.Charges; t += Dt) s.Step(Dt, p); int k = 0; foreach (var r in s.Rollers) if (!r.Under) r.At = Ham + Flat2(k * 60f) * (k++ % 2 == 0 ? 2f : 8f); var inside = s.Rollers.Where(r => !r.Under && Vector3.Distance(r.At, Ham) < 5.7f).ToList(); Assert.Greater(inside.Count, 1); inside[0].State = RollerState.ToWall; var health = inside.Select(r => r.Life.Health).ToList();
            List<PatrolEvent> ev = null; for (float t = 0f; t < 6f && ev == null; t += Dt) { s.Step(Dt, p); if (s.Events.Any(e => Kinds(e, PatrolEventKind.Strikes, StrikeKind.Charged))) ev = s.Events.ToList(); } CollectionAssert.AreEquivalent(inside.Select(r => r.Id), ev.Where(e => e.Kind == PatrolEventKind.Scattered).Select(e => e.Roller));
            CollectionAssert.AreEqual(health, inside.Select(r => r.Life.Health)); foreach (var r in inside) { Assert.AreEqual(RollerState.Free, r.State); Assert.AreEqual(3.5f, r.FlungM); Assert.Greater(Vector3.Dot(r.FlungWay, (r.At - Ham).normalized), 0.99f); }
            for (float t = 0f; t < 2.8f; t += Dt) { s.Step(Dt, p); foreach (var r in inside) { Assert.AreEqual(-1, r.Prey); Assert.AreEqual(RollerState.Free, r.State); } } for (float t = 0f; t < 0.5f; t += Dt) s.Step(Dt, p); Assert.IsTrue(inside.All(r => r.Prey == 0 || r.State != RollerState.Free), "then they come at him again");
            n.scatterHarm = 999f; int was = s.Rollers.Count; var l = Struck(s, p, 20f); Assert.IsTrue(l.Any(x => x.e.Kind == PatrolEventKind.Crushed), "only the row makes it hurt them");
        }
        [Test] public void WithItsArmDriveBrokenItStrikesNoMoreNotEvenTheChargedOneItBegan()
        {
            foreach (bool first in new[] { true, false })
            {
                var p = From(2f); var s = Near(Nums(), p); if (!first) for (float t = 0f; t < 12f && s.State != ShepherdState.Charges; t += Dt) s.Step(Dt, p); Smash(s, "shepherd_shoulder", "shepherd_arm_drive"); var l = Struck(s, p, 30f);
                Assert.AreEqual(0, l.Count(x => x.e.Kind == PatrolEventKind.Strikes || x.e.Kind == PatrolEventKind.Blow || x.e.Kind == PatrolEventKind.Woke)); Assert.AreEqual(first ? ShepherdState.Looks : ShepherdState.Stands, s.State); Assert.IsFalse(s.NextStrike(out _)); if (!first) Assert.AreEqual(1, l.Count(x => x.e.Kind == PatrolEventKind.ChargeStops)); Assert.IsTrue(s.Rollers.Any(r => r.Prey == 0), "its rollers fight on");
            }
        }
        [Test] public void EachStrikeIsToldBeforeItLandsAndTheWeightIsUpThen()
        {
            var p = From(5f); var s = Near(Nums(), p); var warned = new Dictionary<StrikeKind, float>(); StrikeMark last = default; bool had = false; int checks = 0;
            Struck(s, p, 40f, q => { foreach (var e in q.Events) if (e.Kind == PatrolEventKind.Strikes) { Assert.IsTrue(had, e.Strike + " came unseen"); Assert.AreEqual(e.Strike, last.Kind); Assert.Less(last.LeftS, Dt + 0.01f); Assert.AreEqual(e.M, last.RadiusM); checks++; if (e.Strike == StrikeKind.Charged) Assert.AreEqual(0f, q.WeightShare, 0.05f); } had = q.NextStrike(out last); if (had) { warned.TryGetValue(last.Kind, out float w); warned[last.Kind] = Mathf.Max(w, last.LeftS); if (last.LeftS < 0.06f && last.Kind != StrikeKind.Call) Assert.Greater(q.WeightShare, 0.9f, last.Kind.ToString()); } });
            Assert.Greater(checks, 6); Assert.Greater(warned[StrikeKind.Call], 2.2f); Assert.Greater(warned[StrikeKind.Pulse], 1.8f); Assert.Greater(warned[StrikeKind.Charged], 3.9f);
        }
        [Test] public void TheStrikesAreTheSameWhateverTheFrameTime() { int N(float dt, StrikeKind k) { var p = From(5f); return Of(Struck(Near(Nums(), p), p, 60f, null, dt), PatrolEventKind.Strikes, k).Count; } foreach (StrikeKind k in new[] { StrikeKind.Call, StrikeKind.Pulse, StrikeKind.Charged }) Assert.AreEqual(N(0.02f, k), N(0.1f, k), 1, k.ToString()); }
        [Test] public void ItsLampCanBeShotOutAndThenItsOwnEyeSeesHalfAsFarAtNightOnly()
        {
            var k = Kind("shepherd"); Assert.AreEqual(140f, k["shepherd_lamp"].Health); var l = new EnemyLife(k, 1, 1); Assert.AreEqual("shepherd_lamp", HitSide.Part(l, "shepherd_lamp", "left")); HitsToBreak(l, "shepherd_lamp"); Assert.AreEqual(l.Full, l.Health, "it costs the body nothing"); Assert.IsNull(HitSide.Part(l, "shepherd_lamp", "left")); Assert.IsFalse(l.Whole().Contains("shepherd_lamp"));
            foreach (var (row, night, lost, m, sees) in new[] { (1f, true, false, 17f, true), (1f, true, true, 17f, false), (1f, true, true, 8.5f, true), (1f, false, true, 17f, true), (0f, true, true, 17f, true) }) { var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, lampOn = row }; var p = See((0, 0f, m, true)); var q = p[0]; q.RangeM = 18f; q.Night = night; p[0] = q; var s = Near(n, p); s.Rollers.Clear(); if (lost) HitsToBreak(s.Life, "shepherd_lamp"); s.Step(Dt, p); Assert.AreEqual(sees, s.Fights, $"row {row}, night {night}, lost {lost}, {m} m"); }
            { var n = Nums(); var p = See((0, 0f, 17f, true)); var q = p[0]; q.RangeM = 18f; q.Night = true; p[0] = q; var s = Near(n, p); HitsToBreak(s.Life, "shepherd_lamp"); s.Rollers[0].At = new Vector3(0f, 0f, 4f); s.Rollers[0].Face = Vector3.forward; s.Step(Dt, p); Assert.IsTrue(s.Fights, "its rollers need no lamp: what one of them sees it knows"); }
        }
        [Test] public void TheBodyAndTheCoreEachSayHowHurtTheyAre()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, walkMs = 1f }; var s = new PatrolSquad(3, 1, Vector3.zero, Tier(1), Kind("shepherd"), Kind("roller"), new RiseGround(1, n), n, (a, b) => true); var l = s.Life; Assert.AreEqual(0, s.Hurt); Assert.AreEqual(0, VitalRule.CoreHurt(l, n));
            s.HitShepherd(0, Vector3.forward * 9f, "shepherd_front", 99999f); l.Hit(0, "shepherd_core", l.Most("shepherd_core") * 0.3f); Assert.AreEqual(1, VitalRule.CoreHurt(l, n)); l.Hit(0, "shepherd_core", l.Most("shepherd_core") * 0.25f); Assert.AreEqual(2, VitalRule.CoreHurt(l, n)); l.Hit(0, "shepherd_core", l.Most("shepherd_core") * 0.25f); Assert.AreEqual(3, VitalRule.CoreHurt(l, n)); Assert.AreEqual(0, s.Hurt, "rounds in the core leave the body as it is");
            foreach (int want in new[] { 1, 2, 3 }) { l.Hit(0, "shepherd_body", l.Health - l.Full * (n.HurtShare(want - 1) - 0.01f)); Assert.AreEqual(want, s.Hurt); Assert.AreEqual(3, VitalRule.CoreHurt(l, n)); }
        }
        [Test] public void ARestIsLongerTheWorseItsBodyIs() { float Rest(float share) { var p = From(5f); var s = Near(Nums(), p); if (share > 0f) { s.Life.Hit(0, "shepherd_front", 99999f); s.Life.Hit(0, "shepherd_body", s.Life.Full * share); } var l = Struck(s, p, 30f); return l.Where(x => x.e.Kind == PatrolEventKind.ChargeBegins).ElementAt(1).t - Of(l, PatrolEventKind.Strikes, StrikeKind.Charged)[0].t; } float whole = Rest(0f); Assert.AreEqual(whole + 0.5f, Rest(0.3f), 0.11f); Assert.AreEqual(whole + 1.5f, Rest(0.8f), 0.11f); }
        [Test] public void ItHasEightPlatesAndTheRightHipHidesNothing() { var k = Kind("shepherd"); Assert.AreEqual(8, k.Parts.Count(p => p.Kind == EnemyPart.Plate)); Assert.AreEqual(0, k["shepherd_hip_right"].Covers.Length); foreach (var p in k.Parts) if (p.Kind == EnemyPart.Plate) Assert.AreEqual(1.5f * 45f * 14f * 0.35f, p.Health, 0.01f, p.Id); }
        [Test] public void TheShakeFadesWithTheDistance() { Assert.AreEqual(1f, ShakeRule.At(1f, 0f, 45f)); Assert.AreEqual(0.5f, ShakeRule.At(1f, 22.5f, 45f), 1e-4f); Assert.AreEqual(0f, ShakeRule.At(1f, 46f, 45f)); }
        [Test] public void OthersReadWhereItStandsItsHitsTheHammerAndTheArm()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); IShepherdFacts f = s; var hits = new List<ShepherdHit>(); f.WasHit += hits.Add; Assert.IsFalse(f.Hammering); Run(s, 6f, See((0, 25f, 0f, true)), q => { }); Assert.IsTrue(f.Hammering); Assert.AreEqual(s.At, f.Place);
            s.HitShepherd(3, new Vector3(0f, 0f, 20f), "shepherd_front", 10f); Assert.AreEqual(1, hits.Count); Assert.AreEqual(3, hits[0].Player); Assert.AreEqual(10f, hits[0].Strength); Assert.AreEqual(20f, hits[0].From.z);
            for (int i = 0; i < 400 && !f.ArmDriveBroken; i++) { s.HitShepherd(0, Vector3.forward * 20f, "shepherd_shoulder", 10f); s.HitShepherd(0, Vector3.forward * 20f, "shepherd_arm_drive", 10f); } Assert.IsTrue(f.ArmDriveBroken); Assert.IsFalse(f.Hammering); Assert.IsFalse(f.Dead);
        }
        [Test] public void TheSameWhateverTheFrameTime()
        {
            int Woke(float dt) { var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); int w = 0; var p = See((0, 25f, 0f, true)); for (int i = 0; i < Mathf.RoundToInt(25f / dt); i++) { s.Step(dt, p); w += s.Events.Count(e => e.Kind == PatrolEventKind.Blow); } return w; }
            Assert.AreEqual(Woke(0.01f), Woke(0.1f)); Assert.AreEqual(Woke(0.01f), Woke(1f));
        }
        [Test] public void AWokenOneComesUpWithinTenMetresAndNeverByAPlayer()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; int c = 0;
            for (int seed = 0; seed < 30; seed++) { var s = Squad(n, seed); var p = See((0, 9f, 0f, true), (1, 0f, -9f, false)); Run(s, 30f, p, q => { foreach (var e in q.Events) if (e.Kind == PatrolEventKind.Woke) { c++; Assert.That((e.At - q.At).magnitude, Is.InRange(3f, 10.001f)); foreach (var w in p) Assert.GreaterOrEqual((e.At - w.At).magnitude, 6f); } }); }
            Assert.Greater(c, 300);
        }
        [Test] public void TheSupplyNeverEnds()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, wakesABlow = 1, clipSpeed = 1f, walkMs = 1.2f }); int w = 0; Run(s, 300f, See((0, 40f, 0f, true)), q => { w += q.Events.Count(e => e.Kind == PatrolEventKind.Woke); foreach (var r in q.Rollers.Where(r => r.Woken && r.State == RollerState.Free).ToList()) q.HitRoller(0, r.Id, "roller_core", 999f, out _, out _); });
            Assert.That(w, Is.InRange(146, 149));
        }
        [Test] public void ARisingOneIsSoftEveryHitIsACoreHit()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); Until(s, p, () => !s.Rollers.Any(r => r.State == RollerState.Rising));
            int id = s.Rollers.First(r => r.State == RollerState.Rising).Id, c = 0; HitAnswer a; do { a = s.HitRoller(0, id, "roller_body", Round, out _, out _); c++; } while (!a.Died); Assert.AreEqual(4, c);
        }
        static void Until(PatrolSquad s, List<Seen> p, Func<bool> notYet) { for (int i = 0; notYet(); i++) { if (i > 2000) Assert.Fail("never came"); s.Step(Dt, p); } }
        static void Smash(PatrolSquad s, params string[] parts) { foreach (var q in parts) while (!s.Life.Lost(q)) s.HitShepherd(0, East, q, Round); }
        [Test] public void ArmDriveBrokenInTheFightNoMoreWakingTheStaffStaysUp()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, guardHoldS = 0f }); var p = See((0, 25f, 0f, true)); Run(s, 8f, p); Smash(s, "shepherd_shoulder", "shepherd_arm_drive"); Assert.AreEqual(0f, s.WakeEvery); Run(s, 60f, p, q => Assert.IsFalse(q.Events.Any(e => e.Kind == PatrolEventKind.Blow || e.Kind == PatrolEventKind.Winch))); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.IsFalse(s.Life.Dead);
        }
        [Test] public void ArmDriveBrokenBeforeTheStaffStandsItIsNotPlantedAndItsRollersFightOn()
        {
            foreach (float at in new[] { 0f, 1.5f })
            {
                var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); if (at > 0f) { Run(s, at, p); Assert.AreEqual(ShepherdState.Plants, s.State); } Smash(s, "shepherd_shoulder", "shepherd_arm_drive"); var was = s.At;
                Run(s, 30f, p, q => { Assert.AreEqual(ShepherdState.Looks, q.State); Assert.IsEmpty(q.Events); }); Assert.AreEqual(was, s.At); Assert.IsTrue(s.Fights); Assert.IsTrue(s.Rollers.All(r => r.Prey == 0));
                float calm = -1f, t = 0f, walks = -1f; Run(s, 30f, See((0, 25f, 0f, false)), q => { t += Dt; if (calm < 0f && !q.Fights) calm = t; if (walks < 0f && q.State == ShepherdState.Walks) walks = t; }); Assert.AreEqual(8f, walks - calm, 0.2f);
            }
        }
        [Test] public void TheWalkDriveBrokenItStrikesOnButNeverWalks()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); Smash(s, "shepherd_hip", "shepherd_walk_drive"); Run(s, 200f, See((0, 25f, 0f, false)), q => Assert.AreEqual(0f, q.WalkSpeed)); Assert.AreEqual(ShepherdState.Looks, s.State); int c = 0; Run(s, 20f, See((0, 25f, 0f, true)), q => c += q.Events.Count(e => e.Kind == PatrolEventKind.Blow)); Assert.Greater(c, 6);
        }
        [Test] public void OutOfSightItStopsAfterFiveSecondsAndTheSwingCostsItsTimeAgain()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); Run(s, 10f, See((0, 25f, 0f, true))); float t = 0f, last = 0f; Run(s, 20f, See((0, 25f, 0f, false)), q => { t += Dt; if (q.Events.Any(e => e.Kind == PatrolEventKind.Blow)) last = t; });
            Assert.LessOrEqual(last, 5.01f); Assert.Greater(last, 2.9f); Assert.IsTrue(s.State == ShepherdState.Walks || s.State == ShepherdState.Looks); t = 0f; float first = -1f; Run(s, 8f, See((0, 25f, 0f, true)), q => { t += Dt; if (first < 0f && q.Events.Any(e => e.Kind == PatrolEventKind.Blow)) first = t; }); Assert.AreEqual(3.8f, first, 0.11f);
        }
        [Test] public void SeenFromAfarItPlantsWhereItStandsAndNeverComes()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); Run(s, 1f, See((0, 70f, 0f, true))); var at = s.At; Run(s, 60f, See((0, 70f, 0f, true)), q => Assert.AreEqual(0f, q.WalkSpeed)); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.AreEqual(at, s.At);
        }
        [Test] public void WhenItDiesThoseUnderTheSnowFallBackTheRestStandLost()
        {
            foreach (var st in new[] { RollerState.Bulging, RollerState.Rising })
            {
                var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); Until(s, p, () => !s.Rollers.Any(r => r.State == st)); int all = s.Rollers.Count, under = s.Rollers.Count(r => r.Under);
                while (!s.Life.Dead) s.HitShepherd(0, p[0].At, "shepherd_body", Round); Assert.AreEqual(all - under, s.Rollers.Count); Assert.AreEqual(under, s.Events.Count(e => e.Kind == PatrolEventKind.FellBack)); Assert.AreEqual(3f, s.LostLeft); Run(s, 3.1f, p, q => Assert.IsEmpty(q.Events)); Assert.AreEqual(0f, s.LostLeft); Assert.AreEqual(all - under, s.Rollers.Count);
            }
        }
        // ---- they come up out of plain snow ----
        static List<Vector3> Places(ShepherdNumbers n, int seed, RiseGround g, List<Seen> p, float s = 30f, Func<Vector3, Vector3, bool> way = null, int id = 3)
        { var q = new PatrolSquad(id, seed, Vector3.zero, Tier(), Kind("shepherd"), Kind("roller"), g, n, null, way); var l = new List<Vector3>(); Run(q, s, p, x => l.AddRange(x.Events.Where(e => e.Kind == PatrolEventKind.Woke || e.Kind == PatrolEventKind.Moved).Select(e => e.At))); return l; }
        [Test] public void FirstTheSnowSwellsThenItBurstsThenItStands()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); float t = 0f; var at = new Dictionary<PatrolEventKind, float>(); int id = 0; var place = Vector3.zero;
            Run(s, 8f, p, q => { t += Dt; foreach (var e in q.Events) { Assert.That(e.Late, Is.InRange(-1e-4f, Dt + 1e-4f), e.Kind.ToString()); if (e.Kind == PatrolEventKind.Woke && id == 0) { id = e.Roller; place = e.At; } if (e.Roller == 0 || e.Roller == id) if (!at.ContainsKey(e.Kind)) at[e.Kind] = t - e.Late; if (id != 0 && e.Roller == id) Assert.AreEqual(place, e.At); } });
            Assert.AreEqual(1.5f, at[PatrolEventKind.Swing] - at[PatrolEventKind.WindUp], 0.01f); Assert.AreEqual(1.2f, at[PatrolEventKind.Planted] - at[PatrolEventKind.Swing], 0.01f); Assert.AreEqual(at[PatrolEventKind.Planted], at[PatrolEventKind.Winch], 0.01f); Assert.AreEqual(at[PatrolEventKind.Blow], at[PatrolEventKind.Woke], 0.01f);
            Assert.AreEqual(1f, at[PatrolEventKind.Burst] - at[PatrolEventKind.Woke], 0.01f); Assert.AreEqual(0.5f, at[PatrolEventKind.Stood] - at[PatrolEventKind.Burst], 0.01f);
        }
        [Test] public void UnderTheBulgeNothingHitsItAndItSeesNobody()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); Until(s, p, () => !s.Rollers.Any(r => r.State == RollerState.Bulging)); var b = s.Rollers.First(r => r.State == RollerState.Bulging);
            Assert.IsTrue(s.HitRoller(0, b.Id, "roller_core", 999f, out _, out _).Blocked); Assert.IsTrue(s.Rollers.Contains(b)); Assert.AreEqual(-1, b.Prey);
            var e = new SquadEyes(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); b.Face = Vector3.right; e.Step(1f, Vector3.zero, Vector3.right, false, new List<Roller> { b }, See((0, b.At.x + 3f, b.At.z, true))); Assert.IsEmpty(e.Players);
        }
        [Test] public void NeverOnGroundTheGameRefuses()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; bool Out(Vector3 v) => v.x < 1f || v.z < 1f; int c = 0; // a house fills the corner x > 1, z > 1
            for (int seed = 0; seed < 20; seed++) foreach (var at in Places(n, seed, new RiseGround(seed, n, Out), See((0, -25f, 0f, true)))) { c++; Assert.IsTrue(Out(at)); } Assert.Greater(c, 200);
            Assert.IsEmpty(Places(n, 1, new RiseGround(1, n, _ => false), See((0, 25f, 0f, true))));
        }
        [Test] public void NeverBehindAWall()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var wall = Walls((5f, -50f, 50f, 9f)); int c = 0; for (int seed = 0; seed < 20; seed++) foreach (var at in Places(n, seed, new RiseGround(seed, n), See((0, 25f, 0f, true)), 30f, wall)) { c++; Assert.Less(at.x, 5f); } Assert.Greater(c, 200);
        }
        [Test] public void StepOnTheBulgeAndItSwellsElsewhereOrFallsBack()
        {
            foreach (bool room in new[] { true, false })
            {
                var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, wakesABlow = 1, clipSpeed = 1f, walkMs = 1.2f }; bool open = true; var s = Squad(n, f: new RiseGround(1, n, _ => open)); var p = See((0, 25f, 0f, true), (1, 30f, 0f, false)); Until(s, p, () => !s.Rollers.Any(r => r.State == RollerState.Bulging));
                var b = s.Rollers.First(r => r.State == RollerState.Bulging); var was = b.At; var q = p[1]; q.At = was; p[1] = q; open = room; bool moved = false, fell = false; // the second player, whom nobody sees, stands on it
                for (int i = 0; i < 24; i++) { s.Step(Dt, p); moved |= s.Events.Any(e => e.Kind == PatrolEventKind.Moved && e.Roller == b.Id); fell |= s.Events.Any(e => e.Kind == PatrolEventKind.FellBack && e.Roller == b.Id); Assert.IsFalse(s.Events.Any(e => e.Kind == PatrolEventKind.Burst)); }
                Assert.AreEqual(room, moved); Assert.AreEqual(!room, fell); if (room) Assert.GreaterOrEqual((b.At - was).magnitude, 6f); else Assert.IsFalse(s.Rollers.Contains(b));
            }
        }
        [Test] public void NoTwoOnOnePlaceAndTheSamePlacesOnEveryMachine()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var p = See((0, 40f, 0f, true)); var a = Places(n, 5, new RiseGround(5, n), p); CollectionAssert.AreEqual(a, Places(n, 5, new RiseGround(5, n), p)); CollectionAssert.AreNotEqual(a, Places(n, 6, new RiseGround(6, n), p)); var g = new RiseGround(5, n); var none = new List<Roller>(); g.Pick(3, 1, Vector3.zero, null, none, null, null, out var u); g.Pick(4, 1, Vector3.zero, null, none, null, null, out var v); Assert.Greater(Vector3.Angle(u, v), 1f);
            for (int i = 0; i < a.Count; i++) for (int k = 0; k < i; k++) Assert.GreaterOrEqual((a[i] - a[k]).magnitude, 1.2f);
        }
        [Test] public void ItStandsOnTheGroundsHeight() { var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; foreach (var at in Places(n, 1, new RiseGround(1, n, null, v => v.x * 0.5f), See((0, 25f, 0f, true)))) Assert.AreEqual(at.x * 0.5f, at.y, 1e-4f); }
        [Test] public void TwoPlayersItGoesForTheNearestItSeesAndHoldsWhileEitherIsSeen()
        {
            var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); s.Step(Dt, See((7, 30f, 0f, true), (9, 0f, 20f, true))); Assert.AreEqual(9, s.Target); Run(s, 8f, See((7, 30f, 0f, true), (9, 0f, 20f, false))); Assert.AreEqual(7, s.Target); Assert.AreEqual(ShepherdState.Stands, s.State);
        }
        [Test] public void ASharedCapCountsTheOthers() { var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 25f, 0f, true)); for (int i = 0; i < 1200; i++) s.Step(Dt, p, 8); Assert.AreEqual(12, s.Rollers.Count); }
        [Test] public void EveryTierCanBeMade() { for (int t = 1; t <= 8; t++) { var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, tier: t); Run(s, 60f, See((0, 25f, 0f, true))); Assert.AreEqual(Tier(t).Cap, s.Rollers.Count, "tier " + t); } }

        // ---------------- 2b its eyes and its wander ----------------
        // a wall along z at x = wx, from z0 to z1, topM high. The line check a game would do with colliders, by hand
        static Func<Vector3, Vector3, bool> Walls(params (float x, float z0, float z1, float top)[] w) => (a, b) =>
        {
            foreach (var q in w) { if ((a.x - q.x) * (b.x - q.x) >= 0f) continue; float t = (q.x - a.x) / (b.x - a.x), z = Mathf.Lerp(a.z, b.z, t), y = Mathf.Lerp(a.y, b.y, t); if (z >= q.z0 && z <= q.z1 && y <= q.top) return false; }
            return true;
        };
        static PatrolSquad Eyed(ShepherdNumbers n, Func<Vector3, Vector3, bool> clear, Func<Vector3, Vector3, bool> way = null, int seed = 1, int id = 3) => new PatrolSquad(id, seed, Vector3.zero, Tier(), Kind("shepherd"), Kind("roller"), new RiseGround(seed, n), n, clear, way);
        // everybody looks one way, and stays
        static void Stare(PatrolSquad s, Vector3 way) { foreach (var r in s.Rollers) { r.Face = way; } }
        static List<Seen> One(float x, float z, float range = 35f, float tall = 1.8f, int id = 0) => new List<Seen> { new Seen { Player = id, At = new Vector3(x, 0f, z), There = true, RangeM = range, TallM = tall } };

        [Test] public void AWalledManIsNotSeenAndWhenHeStepsOutHeIs()
        {
            var wall = Walls((10f, -20f, 20f, 3f)); var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, wall); Run(s, 20f, One(14f, 0f), q => { foreach (var r in q.Rollers) { Assert.AreEqual(-1, r.Prey); Assert.Less(r.At.x, 10f); } Assert.IsFalse(q.Fights); q.At = Vector3.zero; });
            Stare(s, Vector3.right); Run(s, 0.3f, One(9f, 0f)); Assert.IsTrue(s.Fights); Assert.AreEqual(ShepherdState.Plants, s.State);
        }
        [Test] public void TheEyesAreTheHoodAndTheIrisesNotTheRail()
        {
            // he stands right behind a wall: his head 1.66 m, his chest 1.12 m up. By height of the wall: who sees him from 12 m
            foreach (var (top, roller, hood) in new[] { (1.0f, true, true), (1.5f, true, true), (1.6f, false, true), (1.8f, false, false), (2.4f, false, false), (5f, false, false) })
            {
                var w = Walls((11f, -50f, 50f, top)); var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, searchHit = 0.005f, searchTurnDegS = 999f, searchHoldS = 99f }; var at = new Vector3(12f, 0f, 0f); bool See1(float eye) => w(Vector3.up * eye, at + Vector3.up * 1.8f * n.sightHeadShare) || w(Vector3.up * eye, at + Vector3.up * 1.8f * n.sightChestShare);
                Assert.AreEqual(roller, See1(n.sightRollerM), $"roller over {top}"); Assert.AreEqual(hood, See1(n.sightHoodM), $"hood over {top}");
                var s = Eyed(n, w); Stare(s, Vector3.left); foreach (var r in s.Rollers) r.At = Vector3.zero; s.HitShepherd(5, Vector3.right * 99f, "shepherd_body", 0.01f); Run(s, 3f, One(12f, 0f), q => q.At = Vector3.zero); Assert.AreEqual(hood, s.Fights, $"the squad over {top}"); if (hood) Assert.AreEqual(0, s.Eyes.Players[0].By);
            }
        }
        [Test] public void CrouchedBehindALowWallHeIsHidden() { var w = Walls((11f, -50f, 50f, 1.5f)); foreach (var (tall, seen) in new[] { (1.8f, true), (1.1f, false) }) { var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, w); Stare(s, Vector3.right); Run(s, 1f, One(12f, 0f, 35f, tall), q => q.At = Vector3.zero); Assert.AreEqual(seen, s.Fights, "tall " + tall); } }
        [Test] public void OnlyInRangeAndInTheFrontConeUntilItFightsHim()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, searchHit = 0.005f, searchTurnDegS = 999f, searchHoldS = 99f }; foreach (var (x, z, seen) in new[] { (20f, 0f, true), (44f, 0f, false), (0f, 20f, false), (-20f, 0f, false), (20f, 20f, true) })
            { var s = Eyed(n, null); Stare(s, Vector3.right); s.HitShepherd(5, Vector3.right * 99f, "shepherd_body", 0.01f); for (int i = 0; i < 60; i++) { var f = s.Face; s.Step(0.01f, i < 50 ? new List<Seen>() : One(x, z)); } for (int i = 0; i < 30; i++) s.Step(0.01f, One(x, z)); Assert.AreEqual(seen, s.Fights, $"{x} {z}"); }
            var t = Eyed(n, null); Stare(t, Vector3.right); Run(t, 1f, One(20f, 0f)); Assert.IsTrue(t.Fights); Stare(t, Vector3.right); Run(t, 20f, One(-20f, 0f)); Assert.IsTrue(t.Fights, "beside the cone is not lost"); Run(t, 6f, One(-95f, 0f), NoRollers); Assert.IsFalse(t.Fights, "past what it keeps is");
        }
        // 15 rounds of 14 = 210 harm, on three plates, and none of them breaks
        static readonly string[] Spread = Enumerable.Repeat("shepherd_shoulder", 6).Concat(Enumerable.Repeat("shepherd_front", 5)).Concat(Enumerable.Repeat("shepherd_left", 4)).ToArray();
        static PatrolSquad Alone() => Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, searchTurnDegS = 30f }, (a, b) => false);
        [Test] public void AnOpenSideIsToldWithItsWayAndTurnsWithTheBody()
        {
            var s = Alone(); s.BodyFace = Vector3.right; IShepherdFacts f = s; var told = new List<PlateLoss>(); f.PlateLost += told.Add; Assert.IsEmpty(f.OpenSides); void Off(string id) { for (int i = 0; i < 99 && !s.Life.Lost(id); i++) s.HitShepherd(4, East, id, 30f); }
            Off("shepherd_left"); Off("shepherd_shoulder"); Assert.AreEqual(2, told.Count); Assert.AreEqual("left", told[0].Side); Assert.AreEqual(4, told[0].Player); Assert.Less(Vector3.Distance(Vector3.forward, told[0].Way), 1e-4f); Assert.AreEqual("", told[1].Side); Assert.AreEqual(Vector3.zero, told[1].Way);
            Assert.AreEqual(1, f.OpenSides.Count); s.BodyFace = Vector3.back; Assert.Less(Vector3.Distance(Vector3.right, f.OpenSides[0].Way), 1e-4f); Off("shepherd_back"); Assert.AreEqual(2, f.OpenSides.Count);
        }
        static GuardWall Shot(Vector3 from, params Vector3[] holes) { var w = new GuardWall(Nums()); w.ShotAtShepherd(0, from * 30f, 5f, true); Assert.IsTrue(w.Up); w.Step(Dt, Vector3.zero, true, 6, new List<Roller>(), new List<Seen>(), holes.Select(h => new OpenSide { Side = "", Way = h }).ToList()); return w; }
        [Test] public void TheWallStandsBeforeTheHoleNotBeforeAWholeSide()
        {
            foreach (var (shots, aside) in new[] { (Vector3.right, 0f), (new Vector3(1f, 0f, 0.5f), 26.6f), (Vector3.forward, 45f), (new Vector3(-1f, 0f, 0.1f), 45f) }) Assert.AreEqual(aside, Vector3.Angle(Shot(shots, Vector3.right).Foot, Vector3.right), 0.5f);
            Assert.AreEqual(0f, Vector3.Angle(Shot(Vector3.forward, Vector3.right, Vector3.forward).Foot, Vector3.forward), 0.5f, "of two holes the one the shots come to"); Assert.AreEqual(0f, Vector3.Angle(Shot(Vector3.back).Foot, Vector3.back), 0.5f, "no hole: towards the shots, as before");
        }
        [Test] public void ALittleHarmItDoesNotHeedButItsWallAnswers()
        {
            var s = Alone(); for (int i = 0; i < 14; i++) s.HitShepherd(0, East, Spread[i], 14f); Assert.IsFalse(s.Search.On); Assert.IsFalse(s.Events.Any(e => e.Kind == PatrolEventKind.Heeds)); Run(s, 0.2f, One(30f, 0f)); Assert.IsTrue(s.Wall.Up, "the wall goes up at any hit");
            var t = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, (a, b) => false); for (int i = 0; i < 15; i++) { t.HitShepherd(0, East, Spread[i], 14f); Run(t, 1f, One(30f, 0f)); Assert.IsFalse(t.Search.On, "a round a second never adds up"); }
        }
        [Test] public void TheHarmOfAllPlayersTogetherMakesItLookToTheLastShot()
        {
            var s = Alone(); var west = Vector3.left * 30f; for (int i = 0; i < 15; i++) { Assert.IsFalse(s.Search.On); s.HitShepherd(i % 2, i % 2 == 0 ? West() : East, Spread[i], 14f); } Vector3 West() => west;
            Assert.IsTrue(s.Search.On); Assert.IsTrue(((IShepherdFacts)s).Searching); Assert.AreEqual(1, s.Events.Count(e => e.Kind == PatrolEventKind.Heeds)); Assert.AreEqual(west, s.Search.Source); s.HitShepherd(1, East, "shepherd_right", 1f); Assert.AreEqual(East, s.Search.Source);
        }
        [Test] public void ALostPlateMakesItLookAtOnce() { var s = Alone(); s.Life.Hit(0, "shepherd_hip", 840f); s.HitShepherd(0, East, "shepherd_hip", 100f); Assert.IsFalse(s.Search.On); s.HitShepherd(0, East, "shepherd_hip", 6f); Assert.IsTrue(s.Search.On); }
        [Test] public void ItsHoodTurnsSlowlyFirstThenItWalksThereAndSwingsAtNobodyAndGivesUp()
        {
            var s = Alone(); float turn = Vector3.Angle(s.Face, Vector3.right), t = 0f, goes = -1f, there = -1f, end = -1f; var from = Vector3.right * 24f; s.Life.Hit(0, "shepherd_hip", 940f); s.HitShepherd(0, from, "shepherd_hip", 150f);
            Run(s, 200f, One(24f, 0f), q => { if (end >= 0f) return; t += Dt; Assert.IsFalse(q.Fights); Assert.AreNotEqual(ShepherdState.Plants, q.State); if (q.HoodOnly) Assert.AreEqual(ShepherdState.Looks, q.State); if (goes < 0f && q.Search.Phase == SearchPhase.Goes) goes = t; if (there < 0f && q.Search.Phase == SearchPhase.Looks) { there = t; Assert.Less(Vector3.Distance(q.At, from), 2.1f); } if (q.Events.Any(e => e.Kind == PatrolEventKind.GaveUp)) end = t; });
            Assert.AreEqual((turn - 8f) / 30f + 1.5f, goes, 0.3f); Assert.AreEqual(goes + 22f / 1.2f, there, 0.6f); Assert.AreEqual(there + 60f, end, 0.3f); Assert.IsFalse(s.Search.On); Assert.Greater(s.Path.Leg, 0, "and it wanders again");
        }
        [Test] public void WhileItLooksItFightsWhomItSees()
        {
            var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, searchTurnDegS = 30f }, null); foreach (var r in s.Rollers) r.At = new Vector3(0f, 0f, 500f); s.Life.Hit(0, "shepherd_hip", 940f); s.HitShepherd(0, Vector3.right * 50f, "shepherd_hip", 150f); Assert.IsTrue(s.Search.On);
            Run(s, 60f, One(50f, 0f), q => { foreach (var r in q.Rollers) r.At = new Vector3(0f, 0f, 500f); if (!q.Fights) Assert.AreNotEqual(ShepherdState.Plants, q.State); }); Assert.IsTrue(s.Fights); Assert.IsFalse(s.Search.On); Assert.Less(Vector3.Distance(s.At, Vector3.right * 50f), 35.1f); Assert.AreEqual(ShepherdState.Stands, s.State);
            s.HitShepherd(1, Vector3.left * 40f, "shepherd_shoulder", 200f); Assert.IsFalse(s.Search.On, "it fights the one it sees"); Assert.AreEqual(0, s.Target);
        }
        [Test] public void GoneBehindAWallTheyRunToWhereHeWasSeenThenBackAndItWandersOn()
        {
            var w = Walls((20f, -50f, 50f, 3f)); var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, w); Run(s, 6f, One(18f, 0f)); Assert.AreEqual(ShepherdState.Stands, s.State); var stood = s.At; float t = 0f, calm = -1f, walks = -1f;
            Run(s, 60f, One(25f, 30f), q => { t += Dt; foreach (var r in q.Rollers) if (r.Prey >= 0) Assert.AreEqual(new Vector3(18f, 0f, 0f), r.Goal); if (!q.Fights && calm < 0f) calm = t; if (q.State == ShepherdState.Walks && walks < 0f) walks = t; if (calm >= 0f) Assert.IsTrue(q.Rollers.All(r => r.Prey < 0)); if (walks < 0f) Assert.AreEqual(stood, q.At); });
            Assert.AreEqual(5f, calm, 0.3f); Assert.AreEqual(8f + 2f, walks - calm, 0.2f, "it draws its staff out, then it stands a while");
        }
        [Test] public void TwoPlayersEachRollerTakesTheNearestItKnowsAndEachIsForgottenAlone()
        {
            var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, Walls((100f, 0f, 1f, 1f))); var p = One(20f, 0f, 35f, 1.8f, 7); p.AddRange(One(-20f, 0f, 35f, 1.8f, 9)); Run(s, 2f, p); Assert.AreEqual(2, s.Eyes.Players.Count); s.Rollers[0].At = new Vector3(15f, 0f, 0f); s.Rollers[1].At = new Vector3(-15f, 0f, 0f); s.Step(Dt, p); Assert.AreEqual(7, s.Rollers[0].Prey); Assert.AreEqual(9, s.Rollers[1].Prey);
            Run(s, 6f, One(20f, 0f, 35f, 1.8f, 7)); CollectionAssert.AreEqual(new[] { 7 }, s.Eyes.Players.Keys); Assert.AreEqual(7, s.Target); Assert.AreEqual(7, s.Rollers[1].Prey);
        }
        [Test] public void AfterItsDeathTheRollersSeeForThemselves()
        {
            var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); Run(s, 2f, One(20f, 0f)); while (!s.Life.Dead) s.HitShepherd(0, East, "shepherd_body", Round); Run(s, 2.9f, One(20f, 0f), q => Assert.IsTrue(q.Rollers.All(r => r.Prey < 0))); Stare(s, Vector3.right); Run(s, 1f, One(20f, 0f)); Assert.IsTrue(s.Rollers.All(r => r.Prey == 0));
            var h = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); while (!h.Life.Dead) h.HitShepherd(0, East, "shepherd_body", Round); Run(h, 30f, One(90f, 0f), q => Assert.IsTrue(q.Rollers.All(r => r.Prey < 0)));
        }
        [Test] public void ItWandersSlowlyByTheSeedStaysOnItsGroundAndStopsToLook()
        {
            var ends = new List<Vector3>(); foreach (int id in new[] { 3, 3, 4 })
            {
                var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null, null, 1, id); float far = 0f, walked = 0f, fast = 0f, still = 0f; var was = s.At; Run(s, 3600f, new List<Seen>(), q => { float d = (q.At - was).magnitude; was = q.At; walked += d; fast = Mathf.Max(fast, d / Dt); if (d < 1e-6f) still += Dt; far = Mathf.Max(far, q.At.magnitude); });
                ends.Add(s.At); Assert.Less(far, 120f); Assert.LessOrEqual(fast, 1.21f); Assert.Greater(s.Path.Leg, 60); Assert.That(still / 3600f, Is.InRange(0.1f, 0.5f)); Console.WriteLine($"an hour: {s.Path.Leg} stops, {walked:0} m walked, {far:0} m from home at most, still {still / 36f:0} % of it");
            }
            Assert.AreEqual(ends[0], ends[1]); Assert.AreNotEqual(ends[0], ends[2]);
        }
        [Test] public void NeitherHeNorHisShotsNorHisWallsChangeItsWayWhileHeIsUnseen()
        {
            List<Vector3> Way(List<Seen> p, bool shots) { var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, (a, b) => false); var l = new List<Vector3>(); int k = 0; Run(s, 600f, p, q => { if (shots && k++ % 40 == 0) q.HitShepherd(0, East, "shepherd_body", 0.001f); l.Add(q.At); }); return l; }
            var alone = Way(new List<Seen>(), false); CollectionAssert.AreEqual(alone, Way(One(12f, 5f), false)); CollectionAssert.AreEqual(alone, Way(One(12f, 5f), true));
        }
        [Test] public void ItNeverWalksWhereTheLandSaysNo()
        {
            bool Free(Vector3 a, Vector3 b) => b.x < 10f; var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null, Free); Run(s, 1800f, new List<Seen>(), q => Assert.Less(q.At.x, 10f)); Assert.Greater(s.Path.Leg, 20);
            var shut = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null, (a, b) => false); Run(shut, 300f, new List<Seen>()); Assert.AreEqual(Vector3.zero, shut.At); Assert.AreEqual(ShepherdState.Looks, shut.State);
            var held = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); for (int i = 0; i < 12000; i++) held.Step(Dt, new List<Seen>()); Assert.That(held.Path.Leg, Is.InRange(6, 20), "held up it takes another way");
        }
        [Test] public void CalmRollersKeepBesideTheWalkingShepherd() { var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); Run(s, 120f, new List<Seen>(), q => { foreach (var r in q.Rollers) { Assert.AreEqual(4f, (r.Goal - q.At).magnitude, 0.1f); Assert.IsTrue(r.Drops); } }); }
        [Test] public void TheIrisesLookFromTheirOwnHeight()
        {
            foreach (var (top, seen) in new[] { (1.5f, true), (1.6f, false) }) { var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, turnDegS = 0f }, Walls((11f, -50f, 50f, top))); while (!s.Life.Dead) s.HitShepherd(0, East, "shepherd_body", Round); s.Step(3f, new List<Seen>()); Stare(s, Vector3.right); foreach (var r in s.Rollers) r.At = Vector3.zero; Run(s, 1f, One(12f, 0f)); Assert.AreEqual(seen, s.Rollers.All(r => r.Prey == 0), "over " + top); }
        }
        [Test] public void HeIsNotLostByStandingBesideTheConeAndNotRememberedPastItsDeath()
        {
            var t = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, turnDegS = 0f }, null); Stare(t, Vector3.right); Run(t, 1f, One(20f, 0f)); Assert.IsTrue(t.Fights); Stare(t, t.Face); var back = -t.Face * 20f; Run(t, 20f, One(back.x, back.z)); Assert.IsTrue(t.Fights);
            var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, null); Run(s, 1f, One(20f, 0f)); Assert.IsTrue(s.Fights); while (!s.Life.Dead) s.HitShepherd(0, East, "shepherd_body", Round); Run(s, 4f, One(90f, 0f), q => Assert.IsTrue(q.Rollers.All(r => r.Prey < 0)));
        }
        [Test] public void TheSightAsksFewLines() { var s = Eyed(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, (a, b) => false); Stare(s, Vector3.right); Run(s, 10f, One(20f, 0f)); int most = 2 * (s.Rollers.Count + 1) * 51; Assert.Greater(s.Eyes.Lines, most / 4); Assert.LessOrEqual(s.Eyes.Lines, most); Console.WriteLine($"{s.Eyes.Lines / 10f:0} lines a second for one player in range and {s.Rollers.Count} rollers"); }

        // ---------------- 3 the pile ----------------
        [Test] public void HeightComesFromTheNumber()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; foreach (var (c, h) in new[] { (1, 0.9f), (3, 1.7f), (6, 2.5f), (10, 3.2f), (15, 4.0f), (20, 4.0f), (21, 4.8f), (28, 5.6f), (36, 6.4f) }) { Assert.AreEqual(h, Pile.HeightOf(c, n), 0.05f, c + " rollers"); var p = new Pile(); for (int i = 0; i < c; i++) Assert.IsTrue(p.Join(i)); Assert.AreEqual(Pile.HeightOf(c, n), p.Height(n), 1e-4f, c + " joined"); }
            Assert.AreEqual(15, Pile.UnitsFor(4f, n)); Assert.AreEqual(21, Pile.UnitsFor(4.1f, n)); Assert.AreEqual(0f, new Pile().Height(n));
        }
        static void Stands(Pile p, ShepherdNumbers n, IEnumerable<int> units)
        {
            var at = new List<Vector2>(); foreach (var u in units) if (p.PlaceOf(u, n, out float a, out float up)) at.Add(new Vector2(a, up));
            for (int i = 0; i < at.Count; i++) { for (int k = i + 1; k < at.Count; k++) Assert.Greater((at[i] - at[k]).magnitude, 0.89f, "two in one place"); if (at[i].y < 0.5f) continue; foreach (float side in new[] { -0.45f, 0.45f }) Assert.IsTrue(at.Any(b => (b - at[i] - new Vector2(side, -0.78f)).magnitude < 0.01f), "nothing under it"); }
        }
        [Test] public void EveryCountStandsOnTwoAndStaysRoundItsMiddle() { var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var p = new Pile(); for (int i = 0; i < 45; i++) { p.Join(i); Stands(p, n, Enumerable.Range(0, i + 1)); p.PlaceOf(i, n, out float a, out _); Assert.LessOrEqual(Mathf.Abs(a), 5f); } }
        [Test] public void KillALowOneAndThoseAboveDropTopOnlyItself()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var r = new System.Random(4); var most = 0;
            for (int trial = 0; trial < 300; trial++)
            {
                int c = r.Next(1, 30), k = r.Next(c); var p = new Pile(); for (int i = 0; i < c; i++) p.Join(i); p.PlaceOf(k, n, out _, out float up); var fell = new List<int>(); p.Remove(k, fell); most = Mathf.Max(most, fell.Count);
                Assert.AreEqual(c - 1 - fell.Count, p.Count); Assert.IsFalse(p.Has(k)); Stands(p, n, Enumerable.Range(0, c)); foreach (var f in fell) Assert.IsTrue(p.Join(f)); for (int i = 0; i < 40; i++) { p.Step(n.pileJoinS, new List<int>(), n.pileJoinS, new List<int>()); Stands(p, n, Enumerable.Range(0, c)); } Assert.AreEqual(c - 1, p.Count); Assert.AreEqual(Pile.HeightOf(c - 1, n), p.Height(n), 1e-4f, "the gap is filled");
            }
            Assert.Greater(most, 6); var q = new Pile(); for (int i = 0; i < 6; i++) q.Join(i); var none = new List<int>(); q.Remove(5, none); Assert.IsEmpty(none); Assert.AreEqual(Pile.HeightOf(5, n), q.Height(n), 1e-4f);
        }
        [Test] public void OneJoinsEachSecondAndAHalfAndANarrowLedgeKeepsItLow()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var p = new Pile(); var wait = Enumerable.Range(0, 20).ToList(); var got = new List<int>(); for (float t = 0f; t < 22.55f; t += Dt) p.Step(Dt, wait, n.pileJoinS, got); Assert.AreEqual(15, p.Count); Assert.AreEqual(4.0f, p.Height(n), 0.05f); // 4 m in 22 s
            Assert.AreEqual(2, Pile.FootFor(2f, n)); var q = new Pile(Pile.FootFor(2f, n)); int c = 0; while (q.Join(c)) c++; Assert.AreEqual(3, c); Assert.AreEqual(1.68f, q.Height(n), 1e-3f);
        }
        [Test] public void OneKillEachJoinHoldsAPileDown()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var p = new Pile(); var wait = Enumerable.Range(0, 20).ToList(); var got = new List<int>(); int next = 20; float top = 0f;
            for (float t = 0f; t < 60f; t += n.pileJoinS) { p.Step(n.pileJoinS, wait, n.pileJoinS, got); top = Mathf.Max(top, p.Height(n)); int low = got.FirstOrDefault(p.Has); var fell = new List<int>(); p.Remove(low, fell); wait.AddRange(fell); wait.Add(next++); } Assert.LessOrEqual(top, 1.7f);
        }

        // ---------------- 4 the guard wall ----------------
        static readonly Vector3 East = Vector3.right * 30f, North = Vector3.forward * 30f;
        static void Shoot(PatrolSquad s, Vector3 from, int player = 0, float dmg = 0.01f) => s.HitShepherd(player, from, "shepherd_body", dmg);
        // tier 1, as many awake as the cap: enough for a whole wall. No blows, so the count stays
        static PatrolSquad Many(ShepherdNumbers n) { var s = Squad(n); Run(s, 40f, See((0, 30f, 0f, true))); Assert.AreEqual(20, s.Rollers.Count); return s; }

        [Test] public void Rule1And2SixOneAtATimeOnTheSideOfTheShots()
        {
            var n = new ShepherdNumbers { rollerBall = 0f, plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var s = Many(n); var p = See((0, 30f, 0f, true)); var at = new List<float>(); float t = 0f; int was = 0;
            Run(s, 16f, p, q => { t += Dt; Shoot(q, East); if (q.Wall.Count > was) { Assert.AreEqual(was + 1, q.Wall.Count); was++; at.Add(t); } }); Assert.AreEqual(6, s.Wall.Count); Assert.AreEqual(2.5f, s.Wall.Height, 0.05f); for (int i = 1; i < 6; i++) Assert.GreaterOrEqual(at[i] - at[i - 1], 1.49f);
            Assert.Greater(at[0], 1.49f); Assert.AreEqual(3f, s.Wall.Foot.x, 1e-3f); Assert.AreEqual(0f, s.Wall.Foot.z, 1e-3f); Console.WriteLine("joined at " + string.Join(" ", at.Select(x => x.ToString("0.0"))));
        }
        [Test] public void TheWallStandsLongBeforeAPerfectBurstIsDone()
        {
            // perfect fire at the core: 168 rounds, 10 a second. The pools are deep enough for the guard wall to matter
            var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 30f, 0f, true)); int c = 0, most = 0; while (!s.Life.Dead) { s.HitShepherd(0, East, s.Life.Lost("shepherd_front") ? "shepherd_core" : "shepherd_front", Round); c++; if (!s.Life.Dead) Run(s, 0.1f, p); most = Mathf.Max(most, s.Wall.Count); } Assert.AreEqual(168, c); Assert.GreaterOrEqual(most, 4);
        }
        [Test] public void Rule3EyesOutAndAKilledLowOneDropsThoseAbove()
        {
            var s = Many(new ShepherdNumbers { rollerBall = 0f, plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, guardHoldS = 99f }); var p = See((0, 30f, 0f, true)); Shoot(s, East); Run(s, 16f, p); Assert.AreEqual(6, s.Wall.Count); Assert.AreEqual(1f, s.Wall.Eye.x, 1e-4f);
            var low = s.Rollers.Where(r => r.State == RollerState.InWall).OrderBy(r => r.Goal.y).ThenBy(r => Mathf.Abs(r.Goal.z)).First(); int fell = 0; HitAnswer a; do a = s.HitRoller(0, low.Id, "roller_core", Round, out _, out fell); while (!a.Died); Assert.GreaterOrEqual(fell, 2); Assert.AreEqual(5 - fell, s.Wall.Count); Run(s, 16f, p); Assert.AreEqual(6, s.Wall.Count, "it mends itself");
        }
        [Test] public void Rule4TheRestKeepAttackingEvenWithFew()
        {
            for (int id = 0; id < 12; id++) { var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, 7, id, f: new RiseGround(7, new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }, _ => false)); /* no open ground: nobody new */ int all = s.Rollers.Count; Run(s, 20f, See((0, 30f, 0f, true)), q => { Shoot(q, East); Assert.GreaterOrEqual(q.Rollers.Count(r => r.State == RollerState.Free), 2); }); Assert.AreEqual(all - 2, s.Wall.Count); }
        }
        [Test] public void Rule5TheFireIsSeenAboveIt() { for (int t = 1; t <= 8; t++) Assert.Less(Pile.HeightOf(Tier(t).Wall, new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }), 5.3f, "tier " + t); /* Art: the cage fire is 5.3 m up when planted */ }
        [Test] public void Rule6ItHammersOnBehindIt() { int c = 0; var u = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var w = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); int d = 0; var p = See((0, 30f, 0f, true)); Run(u, 24f, p, q => c += q.Events.Count(e => e.Kind == PatrolEventKind.Blow)); Run(w, 24f, p, q => { d += q.Events.Count(e => e.Kind == PatrolEventKind.Blow); Shoot(q, East); }); Assert.AreEqual(c, d); Assert.Greater(w.Wall.Count, 0); }
        [Test] public void Rule7OnlyThoseNearItAndNoneNearAPlayer()
        {
            var n = new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }; var s = Many(n); var far = new HashSet<int>(); var by = new HashSet<int>(); int i = 0; foreach (var r in s.Rollers) { if (i < 6) { r.At = new Vector3(-20f - i, 0f, 0f); far.Add(r.Id); } else if (i < 12) { r.At = new Vector3(8f, 0f, i - 9f); by.Add(r.Id); } else r.At = new Vector3(-5f, 0f, i - 16f); i++; }
            // the player stands 14 m off: the six by him are 8 m from the Shepherd AND within 10 m of him: he wins
            Run(s, 20f, See((0, 14f, 0f, true)), q => { Shoot(q, new Vector3(14f, 0f, 0f)); foreach (var r in q.Rollers) if (far.Contains(r.Id) || by.Contains(r.Id)) Assert.AreEqual(RollerState.Free, r.State); }); Assert.AreEqual(6, s.Wall.Count);
        }
        [Test] public void Rule7WithThreeNearTheWallIsThreeAndNobodyIsCalledFromAfar()
        {
            var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); int i = 0; foreach (var r in s.Rollers) r.At = i++ < 3 ? new Vector3(0f, 0f, 4f + i) : new Vector3(-13f - i, 0f, 0f);
            Run(s, 20f, See((0, 30f, 0f, true)), q => Shoot(q, East)); Assert.AreEqual(3, s.Wall.Count); Assert.AreEqual(1.7f, s.Wall.Height, 0.05f);
        }
        [Test] public void ALeapingOneIsNotCalled() { var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); foreach (var r in s.Rollers) r.Busy = true; Run(s, 5f, See((0, 30f, 0f, true)), q => Shoot(q, East)); Assert.AreEqual(0, s.Wall.Count); Assert.IsTrue(s.Wall.Up); }
        [Test] public void FlankedItGoesOverOneByOne()
        {
            var s = Many(new ShepherdNumbers { rollerBall = 0f, plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); Run(s, 14f, See((0, 30f, 0f, true)), q => Shoot(q, East)); Assert.AreEqual(6, s.Wall.Count); float t = 0f, whole = -1f;
            Run(s, 20f, See((0, 0f, 30f, true)), q => { t += Dt; Shoot(q, North); Assert.LessOrEqual(q.Wall.Count + q.Wall.OldCount, 6); if (whole < 0f && t > 1f && q.Wall.Count == 6) whole = t; }); Assert.AreEqual(1f, s.Wall.Eye.z, 1e-3f); Assert.That(whole, Is.InRange(9f, 18f)); Console.WriteLine("went over in " + whole.ToString("0.0") + " s"); Assert.IsFalse(s.Wall.Turning);
        }
        [Test] public void AStepAsideUnderTheRowDoesNotTurnIt() { var s = Many(new ShepherdNumbers { rollerBall = 0f, plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); Run(s, 12f, See((0, 30f, 0f, true)), q => Shoot(q, East)); var f = s.Wall.Foot; Run(s, 6f, See((0, 30f, 20f, true)), q => Shoot(q, new Vector3(30f, 0f, 20f))); Assert.AreEqual(f, s.Wall.Foot); }
        [Test] public void TwoPlayersItFacesTheOneWhoHarmsItMost()
        {
            var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((1, 30f, 0f, true), (2, 0f, 30f, true)); Run(s, 12f, p, q => { Shoot(q, East, 1, 0.02f); Shoot(q, North, 2, 0.01f); }); Assert.Greater(s.Wall.Eye.x, 0.99f); Assert.IsFalse(s.Wall.Turning); Run(s, 5f, p, q => { Shoot(q, East, 1, 0.01f); Shoot(q, North, 2, 0.05f); }); Assert.Greater(s.Wall.Eye.z, 0.99f);
        }
        [Test] public void UnshotItComesApartFromTheTopAndRestsBeforeTheNext()
        {
            var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f }); var p = See((0, 30f, 0f, true)); Run(s, 14f, p, q => Shoot(q, East)); Assert.AreEqual(6, s.Wall.Count); int was = 6; Run(s, 5.9f, p); Assert.AreEqual(6, s.Wall.Count); Run(s, 9.2f, p, q => { Assert.LessOrEqual(q.Wall.Count, was); Assert.LessOrEqual(was - q.Wall.Count, 1); was = q.Wall.Count; }); Assert.AreEqual(0, s.Wall.Count); Assert.IsFalse(s.Wall.Up); Assert.IsTrue(s.Rollers.All(r => r.State == RollerState.Free));
            Shoot(s, East); Assert.IsFalse(s.Wall.Up); Run(s, 10.1f, p); Shoot(s, East); Assert.IsTrue(s.Wall.Up);
        }
        [Test] public void TheArmDriveOrItsDeathTakesItApartAtOnce()
        {
            foreach (bool arm in new[] { true, false })
            {
                var s = Many(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, guardHoldS = 99f }); var p = See((0, 30f, 0f, true)); Shoot(s, East); Run(s, 14f, p); Assert.AreEqual(6, s.Wall.Count); foreach (var q in arm ? new[] { "shepherd_shoulder", "shepherd_arm_drive" } : new[] { "shepherd_body" }) while (!s.Life.Dead && !s.Life.Lost(q)) s.HitShepherd(0, East, q, Round);
                Run(s, Dt, p); Assert.AreEqual(0, s.Wall.Count); Assert.IsTrue(s.Rollers.All(r => r.State != RollerState.InWall && r.State != RollerState.ToWall)); Assert.AreEqual(!arm, s.Life.Dead); Run(s, 20f, p, q => { if (arm) Shoot(q, East); }); Assert.AreEqual(0, s.Wall.Count, "no new wall");
            }
        }
        [Test] public void NobodyIsEverInTwoStatesWhateverHappens()
        {
            // 40 wild fights: two players run, shoot everything; the books must always agree
            for (int k = 0; k < 40; k++)
            {
                var g = new System.Random(k); var s = Squad(new ShepherdNumbers { plantWaitS = 0f, loseS = 5f, keepM = 99f, clipSpeed = 1f, walkMs = 1.2f, guardJoinS = 0.3f }, k, k, 1 + k % 8); float a = 0f, b = 2f;
                for (int i = 0; i < 1200 && !s.Life.Dead; i++)
                {
                    a += (float)g.NextDouble() * 0.1f; b -= (float)g.NextDouble() * 0.1f; var p = See((1, Mathf.Sin(a) * 25f, Mathf.Cos(a) * 25f, g.Next(9) > 0), (2, Mathf.Sin(b) * 15f, Mathf.Cos(b) * 15f, g.Next(5) > 0)); s.Step(Dt, p);
                    int w = g.Next(2); if (g.Next(3) == 0) s.HitShepherd(p[w].Player, p[w].At, Kind0.Parts[g.Next(Kind0.Parts.Length)].Id, 3f); if (g.Next(3) == 0 && s.Rollers.Count > 0) s.HitRoller(p[w].Player, s.Rollers[g.Next(s.Rollers.Count)].Id, "roller_body", 40f, out _, out _);
                    Assert.AreEqual(s.Rollers.Count(r => r.State == RollerState.InWall), s.Wall.Count + s.Wall.OldCount, $"fight {k} step {i}"); Assert.LessOrEqual(s.Rollers.Count, s.Tier.Cap); Assert.LessOrEqual(s.Rollers.Count(r => r.State == RollerState.InWall || r.State == RollerState.ToWall), s.Tier.Wall); Assert.AreEqual(s.Rollers.Count, s.Rollers.Select(r => r.Id).Distinct().Count());
                    foreach (var r in s.Rollers) if (r.State == RollerState.ToWall || r.State == RollerState.InWall) r.At = Vector3.MoveTowards(r.At, r.Goal, 0.2f); else if (r.State == RollerState.Free) r.At = Vector3.MoveTowards(r.At, p[r.Id % 2].At, 0.12f);
                }
            }
        }
        static EnemyKind kind0; static EnemyKind Kind0 => kind0 ?? (kind0 = Kind("shepherd"));

        // ---------------- the rows ----------------
        [Test] public void TheRollsWindowIsShortAndEachPlayerHasHisOwn()
        {
            var d = new Dodge.Numbers(); Assert.AreEqual(0f, d.safeFromS); Assert.AreEqual(0.2f, d.safeS); foreach (var (s, yes) in new[] { (0f, true), (0.04f, true), (0.15f, true), (0.19f, true), (0.2f, false), (0.25f, false), (0.6f, false), (Dodge.Never, false) }) Assert.AreEqual(yes, Dodge.Covers(s, d), s + " s");
            Assert.IsFalse(Dodge.Covers(0.1f, new Dodge.Numbers { safeS = 0f })); Dodge.Rolled(41, 10f); Assert.AreEqual(0.1f, Dodge.Since(41, 10.1f), 1e-4f); Assert.AreEqual(Dodge.Never, Dodge.Since(42, 10.1f)); Assert.AreEqual(Dodge.Numbers.Now.safeS, SheetRow("roll.safe_s")); Assert.AreEqual(Dodge.Numbers.Now.safeFromS, SheetRow("roll.safe_from_s"));
        }
        // ---- Space in Fight mode (the director 3 Jan)
        [Test] public void TheLeapLandsLyingAndOnlyASecondPressJustBeforeTheGroundRolls()
        {
            foreach (float dt in new[] { 1f / 30f, 1f / 60f, 1f / 144f }) foreach (var (at, rolls) in new[] { (-1f, false), (0.1f, false), (0.3f, true), (0.4f, true) })
            {
                var n = new LeapNumbers(); var l = new LeapRule(n); Assert.IsTrue(l.Begin()); Assert.IsFalse(l.Begin()); float t = 0f; bool pressed = false; while (l.Now == LeapRule.Phase.Leap && t < 3f) { bool now = at >= 0f && !pressed && t >= at; pressed |= now; l.Step(dt, now, false, t < 0.1f || t >= n.airS - dt); t += dt; }
                Assert.AreEqual(rolls ? LeapRule.Phase.Roll : LeapRule.Phase.Lie, l.Now, $"pressed again at {at} s"); Assert.AreEqual(n.airS, t, 0.06f, "it is in the air as long as its row says"); if (at == 0.1f) Assert.Greater(l.EarlyBy, n.rollWindowS);
                if (!rolls) { for (int i = 0; i < 500; i++) l.Step(dt, true, false, true); Assert.AreEqual(LeapRule.Phase.Lie, l.Now, "he lies until a move key"); l.Step(dt, false, true, true); Assert.AreEqual(LeapRule.Phase.Stand, l.Now); }
                float s = 0f; while (l.On && s < 3f) { l.Step(dt, false, true, true); s += dt; } Assert.AreEqual(rolls ? n.rollS : n.standS, s, 0.05f);
            }
        }
        [Test] public void TheLeapGoesWhereTheKeysPointOrBackFromHisAim()
        {
            void Same(Vector3 a, Vector3 b) => Assert.Less(Vector3.Distance(a, b), 1e-3f); Same(Vector3.forward, LeapRule.Way(new Vector2(0f, 1f), 0f)); Same(Vector3.back, LeapRule.Way(Vector2.zero, 0f)); Same(Vector3.left, LeapRule.Way(Vector2.zero, 90f)); Same(Vector3.right, LeapRule.Way(new Vector2(1f, 0f), 0f));
            var n = new LeapNumbers { speedKept = 0.7f }; var l = new LeapRule(n); l.Begin(); Assert.AreEqual(8f, l.Speed(8f)); float t = 0f, d = 0f; while (l.Now == LeapRule.Phase.Leap) { d += l.Speed(n.farM / n.airS) * 0.01f; t += 0.01f; l.Step(0.01f, t > 0.35f, false, t >= n.airS); } Assert.AreEqual(n.farM, d, 0.1f); while (l.T < n.rollS - 0.02f) l.Step(0.01f, false, true, true); Assert.AreEqual(8f * 0.7f, l.Speed(8f), 0.15f);
            foreach (var (row, v) in new[] { ("far_m", LeapNumbers.Now.farM), ("air_s", LeapNumbers.Now.airS), ("up_m", LeapNumbers.Now.upM), ("roll_window_s", LeapNumbers.Now.rollWindowS), ("roll_s", LeapNumbers.Now.rollS), ("speed_kept", LeapNumbers.Now.speedKept), ("stand_s", LeapNumbers.Now.standS), ("lie_least_s", LeapNumbers.Now.lieLeastS), ("snow_least", LeapNumbers.Now.snowLeast) }) Assert.AreEqual(v, SheetRow("leap." + row), row);
        }
        // ---- its two forms, the long anger, its signs and its two deaths (the director 2 Jan)
        /// <summary>Its own eyes alone: its rollers are far off</summary>
        static void NoRollers(PatrolSquad q) { foreach (var r in q.Rollers) r.At = Vector3.back * 500f; }
        static ShepherdNumbers Real(float wait = 3f) => new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f, plantWaitS = wait, chargeNearM = 0f };
        static float When(PatrolSquad s, float secs, List<Seen> p, Func<PatrolSquad, bool> what) { float t = 0f, at = -1f; Run(s, secs, p, q => { t += Dt; if (at < 0f && what(q)) at = t; }); return at; }
        [Test] public void NearItPlantsAtOnceFartherOffItFacesHimFirstAndAShotEndsTheWait()
        {
            bool Plants(PatrolSquad q) => q.State == ShepherdState.Plants; var far = One(25f, 0f); Assert.Less(When(Eyed(Real(), null), 2f, One(5f, 0f), Plants), 0.2f); var s = Eyed(Real(), null); Assert.AreEqual(3f, When(s, 6f, far, Plants), 0.2f);
            s = Eyed(Real(99f), null); Run(s, 20f, far); Assert.IsTrue(s.Fights); Assert.AreEqual(ShepherdForm.Walking, s.Form); Assert.AreEqual(ShepherdState.Looks, s.State); s.HitShepherd(0, Vector3.right * 25f, "shepherd_front", 1f); Assert.Less(When(s, 1f, far, Plants), 0.2f);
        }
        [Test] public void OnePlantingAFightThenOnlyDropsAndWhenItLostHimItDrawsOutAndWalks()
        {
            var s = Eyed(Real(0f), null); int plants = 0, outs = 0; void Count(PatrolSquad q) { plants += q.Events.Count(e => e.Kind == PatrolEventKind.Planted); outs += q.Events.Count(e => e.Kind == PatrolEventKind.PullsOut); }
            foreach (float x in new[] { 5f, 24f, 26.5f, 5f, 24f }) { Run(s, 12f, One(x, 0f), Count); Assert.AreEqual(ShepherdForm.Waking, s.Form, $"{x}"); } Assert.AreEqual(1, plants); Assert.AreEqual(0, outs);
            var gone = One(95f, 0f); Assert.AreEqual(8f, When(s, 8.5f, gone, q => { Count(q); NoRollers(q); return !q.Fights; }), 0.2f); Assert.AreEqual(1, outs); Assert.AreEqual(ShepherdState.Pulls, s.State); Run(s, 11f, gone, q => { Count(q); NoRollers(q); }); Assert.AreEqual(ShepherdForm.Walking, s.Form); Assert.AreEqual(ShepherdState.Walks, s.State);
            Run(s, 1f, One(s.At.x + s.Face.x * 6f, s.At.z + s.Face.z * 6f)); Run(s, 6f, One(s.At.x + 6f, s.At.z), Count); Assert.AreEqual(2, plants, "found again: a new planting");
        }
        // the game's part for the bands: it walks where its way leads
        static void Walked(PatrolSquad q, float dt) { float v = q.WalkSpeed * dt; if (v <= 0f) return; var to = (q.Path.To - q.At).normalized; q.Heading = to; q.At = Vector3.MoveTowards(q.At, q.Path.To, v); }
        static ShepherdNumbers Bands() => new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f, plantWaitS = 0f, chargeNearM = 0f, walkMaxS = 0f, lastWakes = 0 };
        [Test] public void BeyondItsReachForFiveSecondsItDrawsOutComesAndPlantsAgainAtTwelveMetres()
        {
            var s = Eyed(Bands(), null); var log = new List<string>(); int wokeWalking = 0; void Each(PatrolSquad q) { NoRollers(q); Walked(q, Dt); foreach (var e in q.Events) { if (e.Kind == PatrolEventKind.Planted || e.Kind == PatrolEventKind.PullsOut) log.Add(e.Kind.ToString()); if (e.Kind == PatrolEventKind.Woke && q.Form == ShepherdForm.Walking) wokeWalking++; } }
            Run(s, 8f, One(20f, 0f), Each); Assert.AreEqual(ShepherdState.Stands, s.State); float outs = When(s, 12f, One(50f, 0f), q => { Each(q); return q.State == ShepherdState.Pulls; }); Assert.GreaterOrEqual(outs, 5f); Assert.Less(outs, 5f + s.WakeEvery, "a drop that is seen coming comes first"); Assert.IsTrue(s.Follows);
            float dist = -1f; When(s, 60f, One(50f, 0f), q => { Each(q); if (dist < 0f && q.State == ShepherdState.Plants) dist = Vector3.Distance(q.At, Vector3.right * 50f); return false; }); Assert.AreEqual(12f, dist, 0.3f); Assert.AreEqual("Planted PullsOut Planted", string.Join(" ", log)); Assert.AreEqual(0, wokeWalking); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.IsFalse(s.Follows);
        }
        [Test] public void AtTheEdgeOfABandItDoesNotFlutter()
        {
            var s = Eyed(Bands(), null); int outs = 0; void Each(PatrolSquad q) { NoRollers(q); Walked(q, Dt); outs += q.Events.Count(e => e.Kind == PatrolEventKind.PullsOut); } Run(s, 8f, One(20f, 0f), Each);
            for (int i = 0; i < 30; i++) { Run(s, 3f, One(28f, 0f), Each); Run(s, 1f, One(24.9f, 0f), Each); } Assert.AreEqual(0, outs, "back inside: its five seconds begin again"); Run(s, 60f, One(26.9f, 0f), Each); Assert.AreEqual(0, outs, "within the margin it stays");
            Run(s, 4f, One(28f, 0f), Each); Run(s, 20f, One(26f, 0f), Each); Assert.AreEqual(0, outs, "in the margin the time stands still"); Run(s, 6f, One(28f, 0f), Each); Assert.AreEqual(1, outs);
            var t = Eyed(Bands(), null); outs = 0; int plants = 0; for (int i = 0; i < 600; i++) Run(t, 0.5f, One(t.At.x + (i % 2 == 0 ? 24.9f : 27.5f), t.At.z), q => { Each(q); plants += q.Events.Count(e => e.Kind == PatrolEventKind.Planted); }); Assert.AreEqual(0, outs, "to and fro over the edge for five minutes"); Assert.AreEqual(1, plants);
        }
        [Test] public void TheNearestPlayerItSeesDecidesAndOnlyNobodySeenEndsIt()
        {
            List<Seen> Two(float a, float b, bool seesA, bool seesB) { var l = See((0, a, 0f, true), (7, b, 0f, true)); if (!seesA) { var p = l[0]; p.RangeM = 0.01f; p.At = new Vector3(-400f, 0f, 0f); l[0] = p; } if (!seesB) { var p = l[1]; p.RangeM = 0.01f; p.At = new Vector3(-400f, 0f, 0f); l[1] = p; } return l; }
            var s = Eyed(Bands(), null); int outs = 0; void Each(PatrolSquad q) { NoRollers(q); Walked(q, Dt); outs += q.Events.Count(e => e.Kind == PatrolEventKind.PullsOut); } Run(s, 8f, Two(20f, 60f, true, true), Each); Run(s, 30f, Two(60f, 20f, true, true), Each); Assert.AreEqual(0, outs, "one is near: it stays"); Assert.IsTrue(s.Fights);
            Run(s, 30f, Two(20f, 60f, true, false), Each); Assert.AreEqual(0, outs); Assert.IsTrue(s.Fights); Run(s, 9.5f, Two(20f, 60f, false, true), Each); Assert.AreEqual(1, outs, "the near one is out of sight: the far one it sees decides"); Assert.IsTrue(s.Fights); Run(s, 30f, Two(0f, 0f, false, false), Each); Assert.IsFalse(s.Fights); Assert.AreEqual(ShepherdForm.Walking, s.Form);
        }
        [Test] public void AShotFromSomebodyItDoesNotSeeChangesNoBandButAfterwardsItSearches()
        {
            var s = Eyed(Bands(), null); Run(s, 8f, One(20f, 0f), NoRollers); var nobody = new List<Seen>(); var from = Vector3.right * 200f; float t = 0f, calm = -1f, looks = -1f;
            Run(s, 20f, nobody, q => { NoRollers(q); t += Dt; if (Mathf.RoundToInt(t / Dt) % 10 == 0) q.HitShepherd(4, from, "shepherd_front", 20f); if (calm < 0f && !q.Fights) calm = t; if (looks < 0f && q.Search.On) looks = t; Assert.AreNotEqual(4, q.Target); });
            Assert.AreEqual(8f, calm, 0.2f); Assert.GreaterOrEqual(looks, calm); Assert.Less(looks, calm + 6f); Assert.AreEqual(from, s.Search.Source); Assert.AreEqual(ShepherdForm.Walking, s.Form);
        }
        [Test] public void WithNoWayToHimOrABrokenLegItStaysPlantedAndGoesOnWaking()
        {
            foreach (bool leg in new[] { false, true })
            {
                var n = Bands(); var s = new PatrolSquad(3, 1, Vector3.zero, Tier(), Kind("shepherd"), Kind("roller"), new RiseGround(1, n), n, null, null, (a, b) => leg); if (leg) { s.HitShepherd(0, East, "shepherd_hip", 99999f); s.HitShepherd(0, East, "shepherd_walk_drive", 281f); } int outs = 0, drops = 0; Run(s, 8f, One(20f, 0f), NoRollers);
                Run(s, 60f, One(50f, 0f), q => { NoRollers(q); outs += q.Events.Count(e => e.Kind == PatrolEventKind.PullsOut); drops += q.Events.Count(e => e.Kind == PatrolEventKind.Blow); }); Assert.AreEqual(0, outs); Assert.Greater(drops, 12); Assert.AreEqual(ShepherdState.Stands, s.State);
            }
        }
        [Test] public void WithItsLampShotOutItLosesHimSoonerAtNight()
        {
            foreach (bool lamp in new[] { true, false }) { var s = Eyed(Bands(), null); Run(s, 6f, One(15f, 0f), NoRollers); if (!lamp) s.HitShepherd(0, East, "shepherd_lamp", 99999f); var p = One(s.At.x + 40f, s.At.z); var q0 = p[0]; q0.Night = true; p[0] = q0; Run(s, 9f, p, NoRollers); Assert.AreEqual(lamp, s.Fights); }
        }
        // it walks 10 s, plants wherever it is, stays 8 s, comes on; and once he is within its reach the old rule holds
        [Test] public void AfterTenSecondsOfWalkingItPlantsStaysAndComesOn()
        {
            var n = Bands(); n.walkMaxS = 10f; n.followX = 0.5f; var s = Eyed(n, null); float t = 0f, walked = 0f, stood = -1f; var legs = new List<float>(); var stands = new List<float>(); int woke = 0;
            void Each(PatrolSquad q) { t += Dt; NoRollers(q); Walked(q, Dt); if (q.State == ShepherdState.Walks) walked += Dt; foreach (var e in q.Events) { if (e.Kind == PatrolEventKind.WindUp) { legs.Add(walked); walked = 0f; } if (e.Kind == PatrolEventKind.Planted) stood = t; if (e.Kind == PatrolEventKind.PullsOut) stands.Add(t - stood); if (e.Kind == PatrolEventKind.Woke && stands.Count > 0) woke++; } }
            Run(s, 8f, One(20f, 0f), Each); Run(s, 75f, One(60f, 0f), Each); Assert.GreaterOrEqual(legs.Count, 4); for (int i = 1; i < legs.Count; i++) Assert.AreEqual(10f, legs[i], 0.2f); for (int i = 1; i < stands.Count; i++) { Assert.GreaterOrEqual(stands[i], 7.9f); Assert.Less(stands[i], 8f + s.WakeEvery); } Assert.Greater(woke, 0, "its drops wake between two walks"); Assert.Greater(s.At.x, 12f);
            int outs; for (int i = 0; i < 600 && !(s.PlantedEarly && s.State == ShepherdState.Stands); i++) Run(s, 0.1f, One(s.At.x + 40f, 0f), Each); Assert.IsTrue(s.PlantedEarly); outs = stands.Count; Run(s, 40f, One(s.At.x + 20f, 0f), Each); Assert.AreEqual(outs, stands.Count, "within its reach it stays"); Assert.IsFalse(s.PlantedEarly);
        }
        // a round throws the lamp away from the shot, it comes back and is still at the row's second; the same facts give the same swing on another machine, also to one that comes late
        [Test] public void ARoundKicksTheLampAndEveryMachineSeesTheSame()
        {
            var n = Nums(); var a = Squad(n); var b = Squad(n); var nobody = new List<Seen>(); var told = new List<LampKick>(); ((IShepherdLamp)a).LampKicked += k => { told.Add(k); b.Told(k); b.Told(k); }; Run(a, 2f, nobody); Run(b, 2f, nobody);
            a.KickLamp(4, new Vector3(0f, 1f, 20f), new Vector3(0f, 3f, 0f), false); Assert.AreEqual(1, told.Count); Assert.AreEqual(a.Id, told[0].Shepherd); Assert.AreEqual(4, told[0].Player); Assert.AreEqual(-1f, told[0].Way.z, 1e-4f); Assert.AreEqual(1, b.Kicks.Count, "told twice, it counts once");
            float far = 0f, back = 0f; for (float t = 0f; t < 1.45f; t += Dt) { Run(a, Dt, nobody); Run(b, Dt, nobody); var o = LampSwing.Of(a.Kicks, a.Clock, n); Assert.AreEqual(0f, (o - LampSwing.Of(b.Kicks, b.Clock, n)).magnitude, 1e-4f); Assert.AreEqual(0f, o.x, 1e-3f); far = Mathf.Min(far, o.y); back = Mathf.Max(back, o.y); }
            Assert.AreEqual(-n.lampKickDeg, far, 1.5f, "away from the shot"); Assert.Greater(back, 3f, "and back past the middle"); Assert.Less(back, -far); Run(a, 0.2f, nobody); Assert.AreEqual(0, a.Kicks.Count); Assert.AreEqual(0f, LampSwing.Of(a.Kicks, a.Clock, n).magnitude);
            a.KickLamp(0, Vector3.zero, Vector3.right, false); a.KickLamp(1, Vector3.zero, Vector3.right, false); Assert.AreEqual(3, a.Kicks[1].Nr); int had = b.Kicks.Count; b.Told(new LampKick { Shepherd = 99, Nr = 50 }); Assert.AreEqual(had, b.Kicks.Count, "another's lamp is not its own");
            float H(float clip, float kick) => LampSwing.Hinge(clip, kick, -n.lampHingeBackDeg, n.lampHingeAheadDeg, 0.5f); Assert.AreEqual(12f, H(2f, 10f), 1e-4f, "free"); Assert.AreEqual(-5f, H(-15f, -23f), 1e-3f, "back off the stop"); for (float c = -16f; c <= 52f; c += 4f) for (float k = -400f; k <= 400f; k += 20f) { float t = H(c, k); Assert.LessOrEqual(t, 52f); Assert.GreaterOrEqual(t, -16f); } Assert.AreEqual(90f, H(80f, 10f), 1e-4f);
        }
        [Test] public void TheLampBreaksAtZeroAndItsHeadHangsAndStillSwings()
        {
            var n = Nums(); var s = Squad(n); var nobody = new List<Seen>(); int hits = 0; float body = s.Life.Health; while (!s.LampBroken) { var h = s.HitShepherd(0, East, "shepherd_lamp", Round); s.KickLamp(0, East, Vector3.zero, h.Broke != null); hits++; } Assert.AreEqual(10, hits); Assert.AreEqual(body, s.Life.Health); Assert.AreEqual(n.lampKickDeg * n.lampBreakKickX, s.Kicks[9].Deg, 1e-3f);
            Assert.Less(LampSwing.Droop(s.LampBrokenS, n), 3f, "it does not jump"); Run(s, 4f, nobody); Assert.AreEqual(n.lampDeadDeg, LampSwing.Droop(s.LampBrokenS, n), 0.5f); Assert.AreEqual(0, s.Kicks.Count); s.KickLamp(0, East, Vector3.zero, false); Run(s, 0.2f, nobody); Assert.Greater(LampSwing.Of(s.Kicks, s.Clock, n).magnitude, 10f); Assert.AreEqual(n.lampNightSightX, s.Eyes.HoodNightX);
        }
        // planted: the lamp is the head of a neck that is never locked; the eye leads, the neck comes after, inside its stops and clear of its iron
        static LampHead Neck(ShepherdNumbers n, Vector3 to, float s, LampHead h = null, bool works = true, Action<LampHead> each = null, List<LampKick> kicks = null) { h = h ?? new LampHead(); for (float t = 0f; t < s; t += 0.02f) { h.Step(0.02f, true, works, Vector3.zero, Vector3.forward, true, to, kicks, clock0 += 0.02f, n); each?.Invoke(h); } return h; } static float clock0;
        static float Off(LampHead h, Vector3 to) => Vector3.Angle(h.Looks, to + Vector3.up * 1.2f - h.Joint(LampHead.Joints));
        static Vector3 Ring(float deg, float m) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0f, Mathf.Cos(deg * Mathf.Deg2Rad)) * m;
        [Test] public void PlantedItsLampRisesAndTheEyeStaysOnItsPlayer()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; var p = See((7, 0f, 15f, true)); var s = Near(n, p); var ls = (IShepherdLamp)s; Assert.AreEqual(0f, ls.LampUp); Assert.AreEqual(-1, ls.LampOn); Run(s, 8f, p, NoRollers); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.AreEqual(1f, ls.LampUp); Assert.AreEqual(7, ls.LampOn); Assert.Less(ls.LampAim.y, -5f, "down at them");
            foreach (float m in new[] { 3f, 5f, 8f, 12f, 20f, 40f }) for (int a = 0; a < 360; a += 30) { var to = Ring(a, m); var h = Neck(n, to, 5f); Assert.Less(Off(h, to), 3f, $"{a} degrees, {m} m"); Assert.Greater(h.Clear, 0f, $"clear of its iron at {a} degrees, {m} m"); Assert.Greater(h.Joint(4).y, n.lampLowM - 0.5f); }
        }
        [Test] public void CloseByItComesDownToHimAndFromAfarItStandsHigh()
        {
            var n = Nums(); float close = Neck(n, Ring(0f, 4f), 5f).Joint(4).y, far = Neck(n, Ring(0f, 30f), 5f).Joint(4).y; Assert.Less(close, 5f); Assert.Greater(far, 6.3f); foreach (float m in new[] { 3f, 4f, 5f, 6f, 8f }) { var h = Neck(n, Ring(0f, m), 5f).Joint(4); float over = Mathf.Atan2(h.y - 1.6f, m + n.lampViewBackM - new Vector2(h.x, h.z).magnitude) * Mathf.Rad2Deg; Assert.Less(over, n.lampViewDeg + 14f /* the edge of his screen is at 35 */, $"{m} m: {over:0} degrees over his line of sight, it is at {h}"); }
        }
        [Test] public void TheEyeLeadsAndTheNeckComesAfter()
        {
            var n = Nums(); n.lampSwayDeg = 0f; var h = Neck(n, Ring(0f, 12f), 5f); var b = Ring(-150f, 12f); var from = new Vector3[4]; for (int i = 0; i < 4; i++) from[i] = h.Way[i]; var end = new Vector3[4]; var twin = Neck(n, Ring(0f, 12f), 5f); Neck(n, b, 6f, twin); for (int i = 0; i < 4; i++) end[i] = twin.Way[i]; float t = 0f, there = 0f; var aim = h.Aim; var look0 = h.Looks; float[] went = new float[5];
            Neck(n, b, 6f, h, true, q => { t += 0.02f; if (t < 0.41f) { for (int i = 0; i < 4; i++) went[i] = Vector3.Angle(from[i], q.Way[i]); went[4] = Vector3.Angle(look0, q.Looks); } if (there == 0f && Off(q, b) < 6f) there = t; Assert.Less(Mathf.Abs(Mathf.DeltaAngle(aim.x, q.Aim.x)), 12f, "no jump"); aim = q.Aim; });
            Console.WriteLine($"NECKE after 0.4 s the eye went {went[4]:0} degrees, the joints from the head back {went[3]:0} {went[2]:0} {went[1]:0} {went[0]:0}; the eye is on them after {there:0.0} s"); Assert.Greater(went[4], went[3] + 5f, "the eye leads"); Assert.Greater(went[3], went[0], "the joint on its back is the last"); Assert.Greater(there, 0f); Assert.Less(there, 2.5f); for (int i = 0; i < 4; i++) Assert.Less(Vector3.Angle(h.Way[i], end[i]), 12f);
        }
        [Test] public void GoingRoundItItNeverFoldsNorTouches()
        {
            var n = Nums(); foreach (float m in new[] { 3.5f, 6f, 11f }) foreach (float side in new[] { 1f, -1f }) { float a = 0f, worst = 0f, least = 9f, bend = 0f, head = 0f, fast = 0f, way = side * Mathf.Min(50f, 7f / m * Mathf.Rad2Deg); /* nobody runs faster than 7 m/s */ var h = Neck(n, Ring(0f, m), 4f); var at = h.Joint(4); for (float t = 0f; t < 15f; t += 0.02f) { a += way * 0.02f; var to = Ring(a, m); h.Step(0.02f, true, true, Vector3.zero, Vector3.forward, true, to, null, clock0 += 0.02f, n); fast = Mathf.Max(fast, (h.Joint(4) - at).magnitude / 0.02f); at = h.Joint(4); worst = Mathf.Max(worst, Off(h, to)); least = Mathf.Min(least, h.Clear); for (int i = 1; i < 4; i++) bend = Mathf.Max(bend, Vector3.Angle(h.Way[i - 1], h.Way[i])); head = Mathf.Max(head, Vector3.Angle(h.Way[3], h.Looks)); }
                Console.WriteLine($"NECK round it at {m} m: {worst:0} degrees off at most, {least * 100f:0} cm clear, bends {bend:0}, head {head:0}, {h.Picks} poses"); Console.WriteLine($"NECKV {m} m: the head moves {fast:0.0} m/s at most"); Assert.Less(fast, 8f, "it swings over, it does not jump"); Assert.Greater(least, -0.06f, $"{m} m"); Assert.Less(bend, n.lampJointDeg + 0.5f); Assert.Less(worst, 38f, "a run round from its right over its back: the neck comes over the arm after him, for about 1.5 s the eye is behind him"); }
        }
        [Test] public void ItLooksForAPoseWithAFreeLineToHim()
        {
            var n = Nums(); n.lampSwayDeg = 0f; foreach (float m in new[] { 5f, 11f }) { string t = ""; int shut = 0; for (int a = 0; a < 360; a += 15) { var to = Ring(a, m); var h = Neck(n, to, 5f); if (h.Sight(h.Joint(4), to + Vector3.up * 1.2f) < 0f) { shut++; t += " " + a; } } Console.WriteLine($"NECKS {m} m: shut at{t}"); Assert.LessOrEqual(shut, 3, $"{m} m: its own iron between them at{t}"); }
            foreach (float m in new[] { 5f, 11f }) foreach (float side in new[] { 1f, -1f }) { var h = Neck(n, Ring(0f, m), 4f); float worst = 0f, at = 0f; int shut = 0, all = 0; for (float a = 0f; a < 360f; a += 0.6f) { var to = Ring(a * side, m); h.Step(0.02f, true, true, Vector3.zero, Vector3.forward, true, to, null, clock0 += 0.02f, n); if (Off(h, to) > worst) { worst = Off(h, to); at = a * side; } all++; if (h.Sight(h.Joint(4), to + Vector3.up * 1.2f) < 0f) shut++; } Console.WriteLine($"NECKS walking round at {m} m, side {side}: {worst:0} off at {at:0}, shut {100f * shut / all:0} percent"); Assert.Less(worst, 25f); }
        }
        [Test] public void ARoundThrowsTheWholeNeckAndItComesBack()
        {
            var n = Nums(); n.lampSwayDeg = 0f; var to = Ring(0f, 12f); var h = Neck(n, to, 5f); var q = Neck(n, to, 5f); float c = clock0; var k = new List<LampKick> { new LampKick { Shepherd = 1, Nr = 1, T = c, Hard = 1f, Way = Vector3.back } }; float head = 0f, root = 0f, eye = 0f; var was = h.Joint(4); var w0 = h.Way[0]; for (float t = 0.02f; t < 1.2f; t += 0.02f) { h.Step(0.02f, true, true, Vector3.zero, Vector3.forward, true, to, k, c + t, n); head = Mathf.Max(head, (h.Joint(4) - was).magnitude); root = Mathf.Max(root, Vector3.Angle(w0, h.Way[0])); eye = Mathf.Max(eye, Off(h, to)); }
            Assert.Greater(head, 0.3f); Assert.Greater(root, 1f); Assert.Less(root, n.lampRecoilDeg * 0.5f); Assert.Greater(eye, n.lampFlinchDeg * 0.6f); Assert.Less((h.Joint(4) - was).magnitude, 0.03f); Assert.Less(Off(h, to), 2f); float up = 0f; for (float t = 0f; t < 1f; t += 0.01f) up = Mathf.Max(up, LampHead.Flinch(k, c + t, Vector3.forward, n).y); Assert.AreEqual(n.lampFlinchDeg, up, 0.5f, "shot from the front its face goes up");
        }
        [Test] public void BrokenItsNeckHangsLimp()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; for (int a = 0; a < 360; a += 45) { var h = Neck(n, Ring(a, 9f), 4f); float high = h.Joint(4).y; Neck(n, Ring(a, 9f), 8f, h, false); Assert.Less(h.Joint(4).y, high - 1.3f, $"from {a}"); Assert.Less(h.Joint(4).y, 3.8f); Assert.Less(h.Looks.y, -0.5f); Assert.Less(h.Way[3].y, -0.8f); Assert.Greater(h.Clear, -0.05f); var was = h.Joint(4); Neck(n, Ring(a + 120f, 9f), 3f, h, false); Assert.Less((h.Joint(4) - was).magnitude, 0.15f, "it follows nobody"); }
            var p = See((0, 0f, 15f, true)); var s = Near(n, p); Run(s, 8f, p, NoRollers); s.HitShepherd(0, East, "shepherd_lamp", 99999f); s.KickLamp(0, East, Vector3.zero, true); Assert.AreEqual(-1, s.LampOn); Run(s, 4f, p, NoRollers); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.Less(s.LampHead.Way[3].y, -0.8f);
        }
        [Test] public void WithTwoPlayersItStaysOnOneAndDoesNotFlip()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; var p = See((7, 0f, 12f, true), (2, 15f, 0f, true)); var s = Near(n, p); Run(s, 8f, p, NoRollers); Assert.AreEqual(7, s.LampOn, "the nearer"); int flips = 0, on = s.LampOn; for (int i = 0; i < 300; i++) { float d = i / 5 % 2 == 0 ? 11f : 13f; p = See((7, 0f, 12f, true), (2, d, 0f, true)); s.Step(0.1f, p); if (s.LampOn != on) { flips++; on = s.LampOn; } } Assert.AreEqual(0, flips, "nearer and farther each half second");
            p = See((7, 0f, 12f, true), (2, 9f, 0f, true)); Run(s, n.lampHoldS - 0.4f, p, NoRollers); Assert.AreEqual(7, s.LampOn); Run(s, 0.8f, p, NoRollers); Assert.AreEqual(2, s.LampOn); p = See((7, 0f, 12f, true)); Run(s, n.loseS + 1f, p, NoRollers); Assert.AreEqual(7, s.LampOn, "the other is gone");
        }
        // its lamp beside the glass (shepherd.lamp_off_port): a 2 minute fight, the cowl off, he goes to and fro before it and shoots it now and then; the share of the time the lamp's head is between his eyes and the glass
        static (float all, float[] by, float longest, float quick, int sides) Covered(float on, float m, float cone = 5f, float strength = 1f)
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; n.lampOffPort = on; n.lampOffConeDeg = cone; n.lampOffStrength = strength; var at = new Vector3(0f, 0f, m); List<Seen> P() => See((7, at.x, at.z, true)); var s = Near(n, P()); Run(s, 8f, P(), NoRollers); s.HitShepherd(7, at, "shepherd_hood", 99999f); float[] hid = new float[4], tot = new float[4]; float run = 0f, longest = 0f, quick = 0f; int sides = 0, had = 0; var h = s.LampHead; var was = h.Joint(4);
            for (int i = 0; i < 2400; i++)
            {
                float t = i * 0.05f; at = Ring(35f * Mathf.Sin(t * 0.25f), m + 2f * Mathf.Sin(t * 0.4f)); var p = P(); s.Step(0.05f, p); NoRollers(s); if (i % 300 == 100) s.HitShepherd(7, at, "shepherd_head", Round); if (s.LampUp < 1f) { was = h.Joint(4); continue; }
                var f = s.BodyFace; var r = new Vector3(f.z, 0f, -f.x); var w = at - s.At; var q = new Vector3(Vector3.Dot(w, r), 1.2f + w.y, Vector3.Dot(w, f)); var eyes = q + new Vector3(q.x, 0f, q.z).normalized * n.lampViewBackM + Vector3.up * 0.5f; bool c = LampHead.Apart(h.Joint(4), h.Joint(4), eyes, h.Port, out _) < 0.55f; int k = (int)s.Mood.Kind; tot[k] += 0.05f; if (c) { hid[k] += 0.05f; run += 0.05f; longest = Mathf.Max(longest, run); } else run = 0f; quick = Mathf.Max(quick, (h.Joint(4) - was).magnitude / 0.05f); was = h.Joint(4); if (h.Side != had) { sides++; had = h.Side; }
            }
            var by = new float[4]; float a = 0f, b = 0f; for (int k = 0; k < 4; k++) { a += hid[k]; b += tot[k]; by[k] = tot[k] > 0f ? hid[k] / tot[k] : -1f; } return (a / b, by, longest, quick, sides);
        }
        [Test] public void WithItsCowlOffTheLampSettlesBesideTheGlass()
        {
            foreach (float m in new[] { 5f, 8f, 12f, 18f }) { var o = Covered(0f, m); var w = Covered(1f, m); string T((float all, float[] by, float longest, float quick, int sides) c) => $"{c.all * 100f:0} % (watch {c.by[0] * 100f:0}, searching {c.by[1] * 100f:0}, curious {c.by[2] * 100f:0}, angry {c.by[3] * 100f:0}), longest {c.longest:0.0} s, head at most {c.quick:0.0} m/s, sides taken {c.sides}"; Console.WriteLine($"MOOD lamp on the glass, 2 minutes at {m:0} m: before {T(o)}; after {T(w)}"); Assert.LessOrEqual(w.all, 0.08f, m + " m: seldom before it"); Assert.LessOrEqual(w.longest, 1.5f, m + " m: it does not stay there"); Assert.Less(w.quick, Mathf.Max(4f, o.quick * 1.35f), m + " m: no snap"); Assert.LessOrEqual(w.sides, 3); }
            foreach (float k in new[] { 2f, 5f, 9f }) Console.WriteLine($"MOOD cone {k:0} degrees at 8 m: {Covered(1f, 8f, k).all * 100f:0} %, strength half {Covered(1f, 8f, k, 0.5f).all * 100f:0} %");
        }
        [Test] public void WithTheCowlOnTheLampIsAsHeApprovedIt()
        {
            var at = Vector3.zero; LampHead H(float on) { var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; n.lampOffPort = on; var p = See((7, 0f, 10f, true)); var s = Near(n, p); Run(s, 20f, p, NoRollers); return s.LampHead; } var a = H(0f); var b = H(1f); for (int i = 0; i < 4; i++) Assert.AreEqual(0f, (a.Way[i] - b.Way[i]).magnitude, 1e-6f); Assert.AreEqual(0, b.Side);
        }
        // the moods of its neck
        static Vector3 Head4(PatrolSquad s) => s.LampHead.Joint(4);
        [Test] public void HurtItRearsThenComesLowAtThemAndCalmsDown()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; n.lampCuriousS = 0f; var p = See((7, 0f, 12f, true), (2, 9f, 9f, true)); var s = Near(n, p); Run(s, 10f, p, NoRollers); Assert.AreEqual(LampMood.Watch, s.Mood.Kind); var was = Head4(s); int on = s.LampOn, other = on == 7 ? 2 : 7; s.HitShepherd(other, p.Find(q => q.Player == other).At, "shepherd_hood", Round); Assert.AreEqual(LampMood.Watch, s.Mood.Kind); Run(s, 0.1f, p, NoRollers); Assert.AreEqual(LampMood.Angry, s.Mood.Kind, "at once"); Assert.AreEqual(other, s.Mood.Who); Run(s, 0.1f, p, NoRollers); Assert.AreEqual(other, s.LampOn, "its lamp goes to who hurt it");
            float high = 0f; Run(s, n.lampAngryRearS, p, q => { NoRollers(q); high = Mathf.Max(high, Head4(s).y); }); Run(s, 2f, p, NoRollers); var low = Head4(s); var at = p.Find(q => q.Player == other).At; Console.WriteLine($"MOOD angry: {was.y:0.0} m high before, {high:0.0} reared, {low.y:0.0} as it stares, {Off(s.LampHead, at):0} degrees off them"); Assert.Greater(high, was.y + 0.3f); Assert.Less(low.y, high - 1.5f); Assert.Less(Off(s.LampHead, at), 5f); Run(s, n.lampAngryS, p, NoRollers); Assert.AreEqual(LampMood.Watch, s.Mood.Kind, "and back");
        }
        [Test] public void ALittleHarmFromSomebodyUnseenDoesNotGiveThemAway()
        {
            var n = Nums(); var s = Squad(n); var nobody = new List<Seen>(); Run(s, 2f, nobody); s.HitShepherd(3, East, "shepherd_hood", 1f); Run(s, 0.2f, nobody); Assert.AreEqual(LampMood.Searching, s.Mood.Kind); for (int i = 0; i < 40 && !s.Searching; i++) s.HitShepherd(3, East, "shepherd_hood", Round); Assert.IsTrue(s.Searching); s.HitShepherd(3, East, "shepherd_hood", Round); Run(s, 0.2f, nobody); Assert.AreEqual(LampMood.Angry, s.Mood.Kind); Assert.AreEqual(3, s.Mood.Who); Assert.AreEqual(-1, s.LampOn, "it has a place, no player");
        }
        [Test] public void ItFindsSomebodyAndItsHeadTiltsOneWayThenTheOther()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; var p = See((7, 0f, 12f, true)); var s = Near(n, p); float left = 0f, right = 0f, curious = 0f; int first = 0; Run(s, 14f, p, q => { NoRollers(q); if (s.Mood.Kind != LampMood.Curious) return; curious += Dt; left = Mathf.Min(left, s.LampHead.Tilt); right = Mathf.Max(right, s.LampHead.Tilt); if (first == 0 && Mathf.Abs(s.LampHead.Tilt) > 5f) first = s.LampHead.Tilt > 0f ? 1 : -1; });
            Console.WriteLine($"MOOD curious: {curious:0.0} s, tilts {left:0} to {right:0}"); Assert.AreEqual(1, first); Assert.Greater(right, n.lampCuriousTiltDeg * 0.8f); Assert.Less(left, -n.lampCuriousTiltDeg * 0.6f); Assert.AreEqual(LampMood.Watch, s.Mood.Kind); Assert.Less(Mathf.Abs(s.LampHead.Tilt), 1f); Assert.Less(Off(s.LampHead, new Vector3(0f, 0f, 12f)), 3f);
        }
        [Test] public void WithNobodyItLooksFromSpotToSpotAndStaresAtEach()
        {
            var n = Nums(); var h = new LampHead(); var a = new NeckMood(n, 5, 3); var b = new NeckMood(n, 5, 3); float still = 0f, longest = 0f, lo = 0f, hi = 0f, t = 0f, fast = 0f; int holds = 0; var was = Vector3.forward; var spots = new HashSet<int>(); for (; t < 60f; t += 0.02f)
            {
                a.Step(0.02f, t > 1f, true, -1, Vector3.zero, false, Vector3.zero, Vector3.zero, Vector3.forward, Vector3.zero, _ => null); b.Step(0.02f, t > 1f, true, -1, Vector3.zero, false, Vector3.zero, Vector3.zero, Vector3.forward, Vector3.zero, _ => null); Assert.AreEqual(a.At, b.At, "every machine the same"); var pose = a.Pose(t); h.Step(0.02f, true, true, Vector3.zero, Vector3.forward, true, pose.To, null, t, n, pose); if (t < 3f) { was = h.Looks; continue; }
                float v = Vector3.Angle(was, h.Looks) / 0.02f; was = h.Looks; fast = Mathf.Max(fast, v); if (v < 3f) still += 0.02f; else { if (still > 0.6f) { holds++; longest = Mathf.Max(longest, still); } still = 0f; } lo = Mathf.Min(lo, h.Aim.x); hi = Mathf.Max(hi, h.Aim.x);
            }
            Console.WriteLine($"MOOD searching: {a.Spots} spots and {holds} holds in a minute, the longest {longest:0.0} s, from {lo:0} to {hi:0} degrees, {fast:0} degrees/s at most"); Assert.Greater(holds, 8); Assert.Less(lo, -35f); Assert.Greater(hi, 35f); Assert.Less(fast, n.lampSearchDegS * 2f);
        }
        [Test] public void OneMoodAtATimeAndNoFlicker()
        {
            var n = Nums(); var m = new NeckMood(n, 1, 1); float t = 0f; for (; t < 60f; t += 0.05f) { bool sees = (int)(t / 0.3f) % 2 == 0; m.Step(0.05f, true, true, sees ? 4 : -1, Vector3.forward * 9f, false, Vector3.zero, Vector3.zero, Vector3.forward, Vector3.forward * 9f, _ => null); } Console.WriteLine($"MOOD seen and lost each 0.3 s: {m.Changes} changes in a minute"); Assert.Less(m.Changes, 4);
            m.Hurt(4, Vector3.forward, true); m.Step(0.05f, true, true, -1, Vector3.zero, false, Vector3.zero, Vector3.zero, Vector3.forward, Vector3.zero, _ => null); Assert.AreEqual(LampMood.Angry, m.Kind); m.Hurt(5, Vector3.right, true); Assert.AreEqual(4, m.Who, "the second shooter waits"); m.Step(n.lampHoldS + 0.1f, true, true, -1, Vector3.zero, false, Vector3.zero, Vector3.zero, Vector3.forward, Vector3.zero, _ => null); m.Hurt(5, Vector3.right, true); Assert.AreEqual(5, m.Who);
        }
        [Test] public void WhileItWatchesItMovesExactlyAsTheDirectorApprovedIt()
        {
            var n = Nums(); foreach (float m in new[] { 3.5f, 6f, 11f, 20f }) foreach (float side in new[] { 1f, -1f }) { var h = new LampHead(); var q = new LampHeadApproved(); var k = new List<LampKick>(); float a = 0f, worst = 0f; for (int i = 0; i < 1500; i++) { float c = i * 0.02f; if (i % 400 > 150) a += side * Mathf.Min(50f, 7f / m * Mathf.Rad2Deg) * 0.02f; if (i == 500 || i == 520) k.Add(new LampKick { Shepherd = 1, Nr = i, T = c, Hard = 1f, Way = Vector3.back }); bool up = i < 1400, works = i < 1200, on = i < 900 || i > 1000; var to = Ring(a, m); h.Step(0.02f, up, works, Vector3.zero, Vector3.forward, on, to, k, c, n, new NeckPose { On = true, To = to }); q.Step(0.02f, up, works, Vector3.zero, Vector3.forward, on, to, k, c, n); for (int j = 0; j < 4; j++) worst = Mathf.Max(worst, (h.Way[j] - q.Way[j]).magnitude); worst = Mathf.Max(worst, (h.Looks - q.Looks).magnitude); } Assert.AreEqual(0f, worst, $"{m} m"); }
        }
        [Test] public void WithTheMoodsOffTheWholeFightHasTheApprovedNeck()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; n.lampMoods = 0f; var s = Near(n, See((7, 0f, 12f, true))); var q = new LampHeadApproved(); float worst = 0f, t = 0f; bool up = false; for (int i = 0; i < 600; i++) { t += 0.05f; var at = Ring(t * 12f, 12f); var p = See((7, at.x, at.z, true)); s.Step(0.05f, p); NoRollers(s); if (i % 7 == 0 && s.LampUp >= 1f) s.HitShepherd(7, at, "shepherd_hood", 1f); up = s.LampUp > 0f; q.Step(0.05f, s.State == ShepherdState.Plants || s.State == ShepherdState.Stands || s.State == ShepherdState.Charges, true, s.At, s.BodyFace.sqrMagnitude > 0.01f ? s.BodyFace : s.Face, s.LampOn >= 0, at, s.Kicks, s.Clock, n); for (int j = 0; j < 4; j++) worst = Mathf.Max(worst, (s.LampHead.Way[j] - q.Way[j]).magnitude); worst = Mathf.Max(worst, (s.LampHead.Looks - q.Looks).magnitude); Assert.AreEqual(LampMood.Watch, ((IShepherdLamp)s).LampMood); if (i == 300) Assert.IsTrue(up); } Console.WriteLine($"MOOD off: {worst} from the approved neck in 30 s under fire"); Assert.AreEqual(0, s.Mood.Changes); Assert.Less(worst, 1e-4f);
        }
        [Test] public void UnderFireItIsAngryOnceThenWatchesAgain()
        {
            var n = Nums(); n.plantWaitS = 0f; n.keepM = 99f; n.lampCuriousS = 0f; var p = See((7, 0f, 12f, true)); var s = Near(n, p); Run(s, 10f, p, NoRollers); float angry = 0f, watch = 0f; for (float t = 0f; t < 32f; t += 0.1f) { s.HitShepherd(7, p[0].At, "shepherd_body", 0.1f); Run(s, 0.1f, p, NoRollers); if (s.Mood.Kind == LampMood.Angry) angry += 0.1f; if (s.Mood.Kind == LampMood.Watch) watch += 0.1f; } Console.WriteLine($"MOOD under fire for 32 s: {angry:0} s angry, {watch:0} s it watches"); Assert.Greater(watch, angry); Assert.Greater(angry, 8f);
            s.HitShepherd(7, p[0].At, "shepherd_hood", 9999f); Run(s, 0.2f, p, NoRollers); Assert.AreEqual(LampMood.Angry, s.Mood.Kind, "a plate came off: at once");
        }
        [Test] public void WalkingItsLampHangs()
        {
            var n = Nums(); var s = Squad(n); var nobody = new List<Seen>(); Run(s, 20f, nobody); Assert.AreEqual(0f, s.LampUp); Assert.AreEqual(Vector2.zero, s.LampAim); Assert.AreEqual(-1, s.LampOn);
            var h = Neck(n, Vector3.right * 9f, 3f); Assert.IsTrue(h.Raised); Assert.AreEqual(n.lampNeckM, h.LongM, 1e-3f); Assert.Greater(h.Aim.x, 60f); for (int i = 0; i < 100; i++) h.Step(0.02f, false, true, Vector3.zero, Vector3.forward, true, Vector3.right * 9f, null, 0f, n); Assert.AreEqual(0f, h.Up); Assert.AreEqual(Vector2.zero, h.Aim); Assert.AreEqual(h.HangM, h.LongM, 1e-3f);
        }
        [Test] public void TheIronStopsTheLamp()
        {
            Assert.AreEqual(1f, LampSwing.Room(x => 0.5f)); Assert.AreEqual(0.4f, LampSwing.Room(x => 0.4f - x), 0.01f); Assert.AreEqual(1f, LampSwing.Room(x => -0.1f + x)); Assert.AreEqual(0f, LampSwing.Room(x => -0.1f - x), 0.02f, "where the clip has it in the iron it goes no deeper"); Assert.AreEqual(0.3f, LampSwing.Room(x => Mathf.Abs(x - 0.5f) - 0.2f), 0.01f, "it does not jump through a bar");
            Vector3 a = Vector3.zero, b = Vector3.right * 2f, c = Vector3.forward * 2f; Assert.AreEqual(1f, LampSwing.Apart2(new Vector3(0.5f, 1f, 0.5f), a, b, c), 1e-4f); Assert.AreEqual(4f, LampSwing.Apart2(new Vector3(4f, 0f, 0f), a, b, c), 1e-4f); Assert.AreEqual(1f, LampSwing.Apart2(new Vector3(1f, 0f, -1f), a, b, c), 1e-4f); Assert.AreEqual(2f, LampSwing.Apart2(new Vector3(2f, 0f, 2f), a, b, c), 1e-4f);
        }
        // a round counts only if it met the canister and its line goes on through the ball
        [Test] public void TheWeakBallIsHitOnlyOnALineThroughIt()
        {
            var c = new Vector3(0f, 3.82f, 1.92f); float across = new ShepherdNumbers().headWeakM; bool Hit(float turn, float m, float aside, float up, float met = -0.1f) { float r = turn * Mathf.Deg2Rad; var d = -new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); var to = c + new Vector3(d.z, 0f, -d.x) * aside + Vector3.up * up; return HeadPort.Meets(to - d * m, to + d * met, c, across); }
            foreach (float m in new[] { 3f, 10f, 30f }) foreach (float turn in new[] { 0f, 45f, 90f }) { Assert.IsTrue(Hit(turn, m, 0f, 0f), $"{m} m"); Assert.IsTrue(Hit(turn, m, 0.11f, 0f)); Assert.IsFalse(Hit(turn, m, 0.14f, 0f)); Assert.IsTrue(Hit(turn, m, 0f, -0.11f)); Assert.IsFalse(Hit(turn, m, 0f, 0.14f)); Assert.IsFalse(Hit(turn, m, 0f, 0f, 0.2f), "it met the bar behind the glass: past the ball"); }
            Assert.IsFalse(HeadPort.Meets(c + Vector3.forward * 5f, c, c, 0f), "the row at 0: no weak place");
        }
        // the short cowl covers only the canister: on or off, the bare head is body. Off, a round into the canister's ball: the body loses 1.5 times the round, the core nothing, and it is told each time. No other part has a multiplier
        [Test] public void TheBareHeadTakesHalfAsMuchAgainAndOnlyOnceTheCowlIsOff()
        {
            var n = new ShepherdNumbers(); var s = Squad(n); int told = 0; ((IShepherdSigns)s).Shows += x => { if (x.Kind == ShepherdSignKind.CriticalHit) { told++; Assert.AreEqual("shepherd_head", x.Part); } }; var l = s.Life; float full = l.Health, core = l.Left("shepherd_core");
            foreach (var side in new[] { "front", "back", "left", "right", "top", "under" }) Assert.AreEqual("shepherd_head", HitSide.Part(l, "shepherd_head", side)); Assert.AreEqual(14f, s.HitShepherd(0, East, "shepherd_head", 14f).Body, 1e-3f); var shut = s.HitShepherd(0, East, "shepherd_head", 14f, null, true); Assert.IsFalse(shut.Critical, "under the cowl the weak place is shut"); Assert.AreEqual(14f, shut.Body, 1e-3f); Assert.AreEqual(full - 28f, l.Health, 1e-3f); full = l.Health; Assert.AreEqual(0, told);
            s.HitShepherd(0, East, "shepherd_hood", 99999f); Assert.AreEqual(full, l.Health); foreach (var side in new[] { "front", "back", "left", "right", "top", "under" }) Assert.AreEqual("shepherd_head", HitSide.Part(l, "shepherd_head", side));
            var plain = s.HitShepherd(1, East, "shepherd_head", 14f); Assert.IsFalse(plain.Critical, "the rest of the bare head is body"); Assert.AreEqual(14f, plain.Body, 1e-3f); Assert.AreEqual(0, told); full = l.Health; Assert.IsFalse(s.HitShepherd(1, East, "shepherd_arm_drive", 1f, "right", true).Critical, "only the head has one"); full = l.Health; var a = s.HitShepherd(1, East, "shepherd_head", 14f, null, true); Assert.IsTrue(a.Critical); Assert.IsFalse(a.Blocked); Assert.AreEqual(21f, a.Body, 1e-3f); Assert.AreEqual(full - 21f, l.Health, 1e-3f); Assert.AreEqual(core, l.Left("shepherd_core")); Assert.AreEqual(1, told); Assert.AreEqual(0f, l.Left("shepherd_hip_right") - l.Most("shepherd_hip_right"));
            s.HitShepherd(0, East, "shepherd_front", 99999f); float h = l.Health; Assert.AreEqual(14f, s.HitShepherd(0, East, "shepherd_body", 14f, "front").Body, 1e-3f); var c = s.HitShepherd(0, East, "shepherd_core", 14f, "front"); Assert.IsFalse(c.Critical); Assert.AreEqual(core - 14f, l.Left("shepherd_core"), 1e-3f); Assert.AreEqual(h - 14f, l.Health, 1e-3f); Assert.AreEqual(1, told);
            var end = s.HitShepherd(0, East, "shepherd_head", 99999f); Assert.IsTrue(end.Died); Assert.IsFalse(end.ThroughCore); Assert.AreEqual(DeathWay.Body, s.Death, "by the head it dies of its body: the core is kept");
        }
        // Art's clips on the rules' clock: whatever the rules' seconds are, the frame in which the clip strikes is the one shown as the blow lands, and nothing runs backward before it
        [Test] public void EveryBlowIsShownAsItLands()
        {
            string head = File.ReadAllText(Path.Combine(Assets(), "..", "_Survival", "Shepherd", "Play", "Resources", "Shepherd", "crane.json")).Substring(0, 2000); int F(string key) => int.Parse(System.Text.RegularExpressions.Regex.Match(head, "\"" + key + "\":(\\d+)").Groups[1].Value);
            var clips = System.Text.RegularExpressions.Regex.Matches(head, "\"name\":\"(\\w+)\",\"first\":(\\d+),\"last\":(\\d+)").Cast<System.Text.RegularExpressions.Match>().Select(m => new CraneClip { name = m.Groups[1].Value, first = int.Parse(m.Groups[2].Value), last = int.Parse(m.Groups[3].Value) }).ToArray(); Assert.AreEqual(10, clips.Length);
            var h = new CraneHits { plantStrike = F("plantStrike"), plantHit = F("plantHit"), haulFrom = F("haulFrom"), haulTo = F("haulTo"), letGo = F("letGo"), dropHit = F("dropHit"), chargeHit = F("chargeHit"), pullFree = F("pullFree") };
            foreach (float speed in new[] { 0.5f, 1f }) foreach (bool near in new[] { false, true })
            {
                const float D = 1f / 60f; var n = Nums(); n.clipSpeed = speed; var c = new CraneClips(clips, h, 24f); var p = near ? From(4f) : From(20f); var s = Near(n, p); s.Rollers.Clear(); float was = 0f; var seen = new Dictionary<StrikeKind, int>();
                for (float t = 0f; t < 40f; t += D)
                {
                    var before = s.State; s.Step(D, p); c.Step(s, n, D, 0f, true); foreach (var e in s.Events.Where(e => e.Kind == PatrolEventKind.Strikes)) { int hit = e.Strike == StrikeKind.Call ? h.plantHit : e.Strike == StrikeKind.Pulse ? h.dropHit : h.chargeHit; Assert.Less(Mathf.Min(Mathf.Abs(was - hit), Mathf.Abs(c.Frame - hit)), 2.5f, $"{e.Strike} at speed {speed}: frame {was:0.0} then {c.Frame:0.0}, its blow is {hit}"); seen.TryGetValue(e.Strike, out int k); seen[e.Strike] = k + 1; }
                    if (s.State == ShepherdState.Plants || s.State == ShepherdState.Charges && before == s.State) Assert.GreaterOrEqual(c.Frame, was - 1e-3f - (s.State == ShepherdState.Charges && c.Frame >= 905f && c.Frame < 936f ? 31f : 0f)); was = c.Frame; if (s.State == ShepherdState.Stands || s.State == ShepherdState.Charges) Assert.IsTrue(c.Planted);
                }
                Assert.AreEqual(1, seen[StrikeKind.Call]); if (near) Assert.Greater(seen[StrikeKind.Charged], 1); else Assert.Greater(seen[StrikeKind.Pulse], 4);
            }
        }
        // rounds of the plain rifle, each doing its average harm
        [Test] public void RoundsToKillIt()
        {
            int Kill(string plate, string part, string side) { var n = new ShepherdNumbers(); var s = Squad(n); foreach (var p in s.Life.Kind.Parts) if (p.Kind == EnemyPart.Plate) Assert.Greater(p.Health, 0f); int k = 0; while (!s.Life.Dead && k < 2000) { s.HitShepherd(0, East, s.Life.Lost(plate) ? part : plate, n.RoundHarm, side, part == "shepherd_head" /* every round in the port */); k++; } return k; }
            int core = Kill("shepherd_front", "shepherd_core", "front"), head = Kill("shepherd_hood", "shepherd_head", null), body = Kill("shepherd_front", "shepherd_body", "front"); Console.WriteLine($"ROUNDS core {core} head {head} body {body}"); Assert.Less(core, head, "the core is the fastest way"); Assert.Less(head, body); // at x1.5 (decided by the director 2 Jan)
        }
        // before it comes out after him the charged drop lands once more and wakes six at once, to the cap and never over it
        [Test] public void TheLastHitWakesManyAndNeverMoreThanTheCap()
        {
            foreach (int room in new[] { 99, 3, 0 })
            {
                var n = Bands(); n.lastWakes = 6; n.wakesABlow = 0; var s = Eyed(n, null); Run(s, 8f, One(20f, 0f), q => Rolled(q)); int cap = s.Tier.Cap; while (room < 99 && s.Rollers.Count < cap - room) s.Rollers.Add(new Roller { Id = 90000 + s.Rollers.Count, State = RollerState.Free, At = Vector3.right * 20f, Life = new EnemyLife(Kind("roller"), 1, 1) });
                int woke = 0, big = 0; bool charged = false; float t = 0f, at = -1f; Run(s, 16f, One(60f, 0f), q => { t += Dt; Walked(q, Dt); Rolled(q); charged |= q.LastHit; woke += q.Events.Count(e => e.Kind == PatrolEventKind.Woke); big += q.Events.Count(e => e.Kind == PatrolEventKind.Strikes && e.Strike == StrikeKind.Charged); if (at < 0f && q.State == ShepherdState.Pulls) at = t; });
                Assert.IsTrue(charged); Assert.AreEqual(1, big, "the blow comes also when nobody more can be woken"); Assert.AreEqual(Mathf.Min(6, room), woke); Assert.LessOrEqual(s.Rollers.Count, cap); Assert.Greater(at, 5f + n.chargeS - n.chargeSpreadS - 0.1f); Assert.AreEqual(Mathf.CeilToInt(s.Rollers.Count(r => !r.Under) * 0.5f), s.Guard.Count, "half of all, the new ones too");
            }
        }
        [Test] public void IfHeComesBackDuringTheLastHitItStays()
        {
            var n = Bands(); n.lastWakes = 6; var s = Eyed(n, null); Run(s, 8f, One(20f, 0f), NoRollers); for (int i = 0; i < 200 && !s.LastHit; i++) Run(s, 0.1f, One(60f, 0f), NoRollers); Assert.IsTrue(s.LastHit); int outs = 0; Run(s, 20f, One(15f, 0f), q => { NoRollers(q); outs += q.Events.Count(e => e.Kind == PatrolEventKind.PullsOut); }); Assert.AreEqual(0, outs); Assert.AreEqual(ShepherdState.Stands, s.State); Assert.IsFalse(s.Follows);
        }
        // the game's part for the rollers: straight to their goal
        static void Rolled(PatrolSquad q) { foreach (var r in q.Rollers) if (!r.Under) r.At = Vector3.MoveTowards(r.At, r.Goal, 4f * Dt); }
        static PatrolSquad Walking(ShepherdNumbers n, List<Seen> p, int rollers = 8)
        {
            var s = Eyed(n, null); void Each(PatrolSquad q) { Walked(q, Dt); Rolled(q); } Run(s, 8f, One(20f, 0f), Each); for (int i = 0; i < 300 && s.State != ShepherdState.Pulls; i++) Run(s, 0.1f, p, Each); Assert.AreEqual(ShepherdState.Pulls, s.State);
            s.Rollers.RemoveAll(r => r.Under); while (s.Rollers.Count > rollers) s.Rollers.RemoveAt(0); Assert.AreEqual(rollers, s.Rollers.Count); return s;
        }
        [Test] public void WhileItWalksHalfItsRollersGuardItOnHisSideAndTheRestChase()
        {
            var n = Bands(); n.walkMaxS = 10f; n.followX = 1f; var far = One(70f, 0f); var s = Walking(n, far); Run(s, 7f, far, q => { Walked(q, Dt); Rolled(q); }); Assert.AreEqual(ShepherdState.Walks, s.State); var g = s.Rollers.Where(r => r.Guards).ToList(); Assert.AreEqual(4, g.Count); Assert.AreEqual(4, s.Rollers.Count(r => !r.Guards && r.Prey == 0));
            foreach (var r in g) { Assert.AreEqual(-1, r.Prey); Assert.AreEqual(4f, Vector3.Distance(r.At, s.At), 0.2f); Assert.Less(Vector3.Angle(r.At - s.At, Vector3.right), 90f); foreach (var o in g) if (o != r) Assert.Greater(Vector3.Distance(r.At, o.At), 1f); }
            for (int i = 0; i < 200 && s.State != ShepherdState.Plants; i++) Run(s, 0.1f, far, q => { Walked(q, Dt); Rolled(q); }); Assert.AreEqual(4, s.Guard.Count, "until the staff stands"); for (int i = 0; i < 100 && s.State != ShepherdState.Stands; i++) Run(s, 0.1f, far, q => { Walked(q, Dt); Rolled(q); }); Run(s, 0.1f, far); Assert.AreEqual(0, s.Rollers.Count(r => r.Guards)); Assert.IsTrue(s.Rollers.Where(r => !r.Under).All(r => r.Prey == 0));
        }
        [Test] public void TheWalkingGuardAttacksWhoComesNearAndIsFilledUpAndItsSwitchTakesItAway()
        {
            var n = Bands(); n.plantRangeM = 1f; n.followX = 1f; var far = One(70f, 0f); var s = Walking(n, far); void Each(PatrolSquad q) { Walked(q, Dt); Rolled(q); } Run(s, 5f, far, Each); Assert.AreEqual(4, s.Guard.Count);
            var near = One(s.At.x + 7f, 0f); Run(s, 0.5f, near); Assert.IsTrue(s.Rollers.Where(r => r.Guards).All(r => r.Prey == 0)); var edge = One(s.At.x + 9f, 0f); Run(s, 0.5f, edge); Assert.IsTrue(s.Rollers.Where(r => r.Guards).All(r => r.Prey == 0), "a little farther they still have him"); Run(s, 0.5f, One(s.At.x + 12f, 0f)); Assert.IsTrue(s.Rollers.Where(r => r.Guards).All(r => r.Prey == -1));
            int dead = s.Rollers.First(r => r.Guards).Id; s.HitRoller(0, dead, "roller_core", 99999f, out _, out _); Run(s, 0.1f, far); Assert.AreEqual(7, s.Rollers.Count); Assert.AreEqual(4, s.Guard.Count, "another takes the place"); s.Rollers.RemoveRange(3, 4); Run(s, 0.1f, far); Assert.AreEqual(2, s.Guard.Count, "two at least"); s.Rollers.RemoveRange(1, 2); Run(s, 0.1f, far); Assert.AreEqual(1, s.Guard.Count);
            n.guardWalkOn = 0f; Run(s, 0.1f, far); Assert.AreEqual(0, s.Guard.Count); Assert.AreEqual(0, s.Rollers[0].Prey);
        }
        [Test] public void WithTwoPlayersSeenTheGuardStandsBeforeBoth()
        {
            var n = Bands(); n.followX = 1f; List<Seen> Two(float a) { var l = One(70f, 0f, 200f); l.AddRange(One(Mathf.Cos(a * Mathf.Deg2Rad) * 80f, Mathf.Sin(a * Mathf.Deg2Rad) * 80f, 200f, 1.8f, 1)); return l; }
            foreach (float a in new[] { 180f, 10f })
            {
                var s = Walking(n, One(70f, 0f)); s.Eyes.ConeDeg = 360f; Run(s, 5f, Two(a), q => { Walked(q, Dt); Rolled(q); }); var g = s.Rollers.Where(r => r.Guards).ToList(); Assert.AreEqual(4, g.Count); var to = Two(a)[1].At;
                if (a > 90f) { Assert.AreEqual(2, g.Count(r => Vector3.Angle(r.At - s.At, Vector3.right) < 50f)); Assert.AreEqual(2, g.Count(r => Vector3.Angle(r.At - s.At, to - s.At) < 50f)); } foreach (var r in g) foreach (var o in g) if (o != r) Assert.Greater(Vector3.Distance(r.At, o.At), 1f);
            }
        }
        // he stands 40 m off at night, a roller beside him, the lamp shot out: by its rollers' eyes it holds him, by its own it loses him
        [Test] public void ByItsOwnEyeAloneTheLampCountsThoughARollerIsBesideHim()
        {
            foreach (bool by in new[] { true, false })
            {
                var n = Bands(); n.guardWalkOn = 0f; n.sightByRollers = by ? 1f : 0f; var s = Eyed(n, null); s.Eyes.ConeDeg = 360f; Run(s, 6f, One(15f, 0f), NoRollers); Assert.IsTrue(s.Fights); s.HitShepherd(0, East, "shepherd_lamp", 99999f); var p = One(s.At.x + 40f, s.At.z); var q0 = p[0]; q0.Night = true; p[0] = q0; var him = p[0].At;
                Run(s, 9f, p, q => { NoRollers(q); q.Rollers[0].At = him + Vector3.left * 2f; q.Rollers[0].Face = Vector3.right; }); Assert.AreEqual(by, s.Fights); Assert.AreEqual(0, s.Rollers[0].Prey, "the rollers go for him either way");
            }
        }
        [Test] public void ByItsOwnEyeAloneWhatARollerFindsIsNotToldToIt()
        {
            foreach (bool by in new[] { true, false })
            {
                var n = Bands(); n.guardWalkOn = 0f; n.sightByRollers = by ? 1f : 0f; var s = Eyed(n, null); var p = One(200f, 0f); int i = 0; Run(s, 3f, p, q => { NoRollers(q); q.Rollers[0].At = new Vector3(195f, 0f, 0f); q.Rollers[0].Face = Vector3.right; i++; });
                Assert.AreEqual(by, s.Fights); Assert.AreEqual(0, s.Rollers[0].Prey); Assert.AreEqual(by ? 0 : -1, s.Target);
            }
        }
        [Test] public void AtNightAndInFogItKeepsHimLessFar()
        {
            foreach (var (night, fog, m, keeps) in new[] { (false, false, 85f, true), (true, false, 45f, true), (true, false, 55f, false), (false, true, 55f, false), (false, true, 45f, true) })
            { var s = Eyed(Real(0f), null); Run(s, 6f, One(15f, 0f)); Assert.IsTrue(s.Fights); var p = One(m, 0f); var q = p[0]; q.Night = night; q.Fog = fog; p[0] = q; NoRollers(s); Run(s, 20f, p, NoRollers); Assert.AreEqual(keeps, s.Fights, $"{night} {fog} {m}"); }
        }
        [Test] public void EachStageAndEachDeathIsToldOnceAndInOrder()
        {
            PatrolSquad New(List<ShepherdSign> to) { var s = Eyed(new ShepherdNumbers { clipSpeed = 1f }, (a, b) => false); ((IShepherdSigns)s).Shows += to.Add; return s; } string Say(List<ShepherdSign> l) => string.Join(" ", l.Select(x => $"{x.Kind}{(x.Stage > 0 ? x.Stage.ToString() : "")}"));
            var a = new List<ShepherdSign>(); var c = New(a); while (!c.Life.Lost("shepherd_front")) c.HitShepherd(0, East, "shepherd_front", Round); float was = c.CoreBright; Assert.AreEqual(1f, was);
            while (!c.Life.Dead) { c.HitShepherd(0, East, "shepherd_core", Round); if (c.Life.Dead) break; Assert.GreaterOrEqual(c.CoreBright, was); was = c.CoreBright; } Assert.Greater(was, 2.9f); Assert.AreEqual(DeathWay.Core, c.Death); Assert.AreEqual(1.2f, c.BurstLeft, 1e-4f); Assert.AreEqual(5f, c.WreckIn, 1e-4f);
            Assert.AreEqual(1.2f, When(c, 2f, new List<Seen>(), q => q.BurstLeft <= 0f), 0.06f); Assert.AreEqual(3f, When(c, 9f, new List<Seen>(), q => q.Wrecked), 0.06f); Assert.AreEqual("CoreStage1 CoreStage2 CoreStage3 DiesByCore CoreBursts Wreck", Say(a)); Assert.IsTrue(a.All(x => x.Shepherd == c.Id));
            var b = new List<ShepherdSign>(); var d = New(b); while (!d.Life.Lost("shepherd_shoulder")) d.HitShepherd(0, East, "shepherd_shoulder", Round); d.HitShepherd(0, East, "shepherd_arm_drive", 280f); while (!d.Life.Dead) d.HitShepherd(0, East, "shepherd_body", Round);
            Run(d, 5.9f, new List<Seen>()); Assert.IsFalse(d.Wrecked); Run(d, 0.3f, new List<Seen>()); Assert.IsTrue(d.Wrecked); Assert.AreEqual("ModuleBroken BodyStage1 BodyStage2 BodyStage3 DiesByBody Wreck", Say(b)); Assert.AreEqual("shepherd_arm_drive", b[0].Part); Assert.AreEqual(DeathWay.Body, d.Death); Assert.AreEqual(0f, d.BurstLeft); Assert.AreEqual(1f, d.CoreBright, "a kept core glows calm");
        }
        [Test] public void TheSheetSaysWhatTheCodeSaysAndTheSwitchIsOff()
        {
            Assert.IsFalse(PatrolMake.On); var n = new ShepherdNumbers(); int c = 0;
            foreach (var h in SheetRows.homes) if (h.On == typeof(ShepherdNumbers)) { Assert.AreEqual(h.Get(n), SheetRow(h.Name), 1e-5f, h.Name); var m = new ShepherdNumbers(); h.Set(m, 42f); Assert.AreEqual(42f, h.Get(m)); c++; }
            Assert.AreEqual(typeof(ShepherdNumbers).GetFields().Count(f => !f.IsStatic && f.Name != "rifleRounds"), c); Assert.IsTrue(SheetRows.Switches.Contains("patrol.make"));
        }
    }
}
