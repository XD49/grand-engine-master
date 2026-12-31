using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Frame.Tests
{
    // BUILD-1: the support count (FrameCount) held against the page's script, rules_brace.py (reports/office/build-system-1).
    // frame_builds.txt holds that script's builds with what the SCRIPT says holds and stands, piece by piece. It is written by
    // reports/office/build-1/dump_fixture.py; a build is six lines: name | both-ends walls-as-braces | ground | pieces | hold | standing.
    public class FrameCountTests
    {
        sealed class Build
        {
            public string Name; public bool Bonus, WallBrace; public Dictionary<long, int> G = new Dictionary<long, int>();
            public List<FramePiece> Pieces = new List<FramePiece>(); public string Hold, Stand;
            public int Ground(int x, int y) => G.TryGetValue(((long)x << 32) ^ (uint)y, out int h) ? h : FrameCount.NoGround;
            public FrameNumbers N => Wood(Bonus);
        }
        // wood's numbers as decided (the sheet's row; FrameSheetTests holds the sheet to these)
        static FrameNumbers Wood(bool bothEnds = true) => new FrameNumbers { FlatSquares = 1, BeamM = 4, StackM = 8, WallSquares = 1, BracedMost = 3, KneeLine = 2, BothEnds = bothEnds ? 1 : 0, WallCostHalves = 3 };
        static readonly char[] Space = { ' ' };
        static List<Build> all;
        static List<Build> Builds()
        {
            if (all != null) return all;
            var L = File.ReadAllLines(Path.Combine(Application.dataPath, "_Survival", "Frame", "Tests", "frame_builds.txt")); var list = new List<Build>();
            for (int i = 0; i + 5 < L.Length; i += 6)
            {
                var b = new Build { Name = L[i], Bonus = L[i + 1][0] == '1', WallBrace = L[i + 1][2] == '1', Hold = L[i + 4], Stand = L[i + 5] };
                foreach (var s in L[i + 2].Split(Space, StringSplitOptions.RemoveEmptyEntries)) { var v = s.Split(',').Select(int.Parse).ToArray(); b.G[((long)v[0] << 32) ^ (uint)v[1]] = v[2]; }
                foreach (var s in L[i + 3].Split(Space, StringSplitOptions.RemoveEmptyEntries)) { var v = s.Split(',').Select(int.Parse).ToArray(); b.Pieces.Add(new FramePiece((FrameKind)v[0], v[1], v[2], v[3], v[4], v[5])); }
                list.Add(b);
            }
            return all = list;
        }
        static Build B(string name) { var b = Builds().FirstOrDefault(x => x.Name == name); Assert.That(b, Is.Not.Null, "no build named " + name); return b; }
        static string Bits(Build b, HashSet<FramePiece> set) => string.Concat(b.Pieces.Select(p => set.Contains(p) ? '1' : '0'));
        static int Falls(Build b) => b.Pieces.Count - FrameCount.Standing(b.Pieces, b.Ground, b.N, b.WallBrace).Count;

        [Test]
        public void EveryBuildOfTheScriptHoldsPieceByPiece()
        {
            var builds = Builds(); Assert.That(builds.Count, Is.EqualTo(120), "the script's builds"); var wrong = new List<string>(); int pieces = 0;
            foreach (var b in builds)
            {
                pieces += b.Pieces.Count;
                string hold = Bits(b, FrameCount.Hold(b.Pieces, b.Ground, b.N, b.WallBrace)), stand = Bits(b, FrameCount.Standing(b.Pieces, b.Ground, b.N, b.WallBrace));
                if (hold != b.Hold || stand != b.Stand)
                {
                    int at = Enumerable.Range(0, hold.Length).First(j => hold[j] != b.Hold[j] || stand[j] != b.Stand[j]);
                    wrong.Add($"{b.Name}: first at {b.Pieces[at]} (hold {hold[at]} want {b.Hold[at]}, stands {stand[at]} want {b.Stand[at]})");
                }
            }
            Assert.That(wrong, Is.Empty, string.Join("\n", wrong));
            UnityEngine.Debug.Log($"FRAME-COUNT: {builds.Count} builds of rules_brace.py, {pieces} pieces: what holds and what stands is the script's, piece by piece");
        }

        // what falls when one piece goes (the page's gnaw table): pieces that fall, of the pieces left after the bite
        [TestCase("8 m truss gnawed: first bay's brace", 11, 39)]
        [TestCase("8 m truss gnawed: brace of bay 5", 5, 39)]
        [TestCase("8 m truss gnawed: column under the support", 10, 34)]
        [TestCase("8 m truss gnawed: base's lowest brace", 10, 39)]
        [TestCase("8 m bridge deep 0, one end column gnawed", 5, 13)]
        [TestCase("8 m bridge deep 1, one end column gnawed", 13, 32)]
        [TestCase("16 m pair gnawed: lowest brace", 4, 79)]
        [TestCase("16 m pair gnawed: brace half way", 4, 79)]
        [TestCase("16 m pair gnawed: one foot", 55, 79)]
        [TestCase("two-floor hut, column 0 0 gnawed", 5, 291)]
        [TestCase("two-floor hut, column 4 0 gnawed", 5, 295)]
        [TestCase("two-floor hut, column 0 2 gnawed", 3, 291)]
        [TestCase("hut 5 floors", 0, 638)]
        [TestCase("hut 6 floors", 12, 752)]
        [TestCase("hut 3 floors, walls not counted", 9, 410)]
        [TestCase("hut 4 floors, walls not counted", 64, 524)]
        [TestCase("room 4: roof alone", 0, 64)]
        [TestCase("room 5: roof alone", 1, 89)]
        [TestCase("room 10: 3 beam lines, a column under each", 0, 286)]
        public void WhatFallsWhenOnePieceGoes(string name, int falls, int of)
        {
            var b = B(name); Assert.That(b.Pieces.Count, Is.EqualTo(of), "pieces"); Assert.That(Falls(b), Is.EqualTo(falls), "pieces that fall");
        }

        // any order of placing: each piece is placed only when it would hold (the ghost's question); every order ends in the whole build
        [TestCase("order: truss 1 m deep")]
        [TestCase("order: bare bridge 8 m")]
        [TestCase("order: trussed bridge")]
        [TestCase("order: braced pair 16 m")]
        [TestCase("order: two-floor hut")]
        [TestCase("order: wall rows")]
        public void AnyOrderOfPlacingEndsInTheSameBuild(string name)
        {
            var b = B(name); var rnd = new System.Random(1);
            for (int t = 0; t < 12; t++)
            {
                var todo = b.Pieces.OrderBy(_ => rnd.Next()).ToList(); var placed = new HashSet<FramePiece>(); bool moved = true;
                while (moved && todo.Count > 0)
                {
                    moved = false;
                    for (int j = 0; j < todo.Count; j++)
                        if (FrameCount.WouldHold(placed, todo[j], b.Ground, b.N, b.WallBrace)) { placed.Add(todo[j]); todo.RemoveAt(j); j--; moved = true; }
                }
                Assert.That(todo, Is.Empty, $"order {t}: {todo.Count} pieces could never be placed, first {(todo.Count > 0 ? todo[0].ToString() : "")}");
            }
        }

        // ---- the rule's own numbers, on builds made here (not from the file): wood, flat ground at 0
        static int Flat(int x, int y) => 0;
        static List<FramePiece> Column(int x, int y, int steps, FrameKind kind = FrameKind.Column) => Enumerable.Range(0, steps).Select(k => new FramePiece(kind, x, y, k)).ToList();
        static IEnumerable<FramePiece> Row(int x0, int x1, int k) => Enumerable.Range(x0, x1 - x0 + 1).Select(x => new FramePiece(FrameKind.Beam, x, 0, k, 0));
        static int Reach(IEnumerable<FramePiece> pieces, int k, FrameNumbers n)
        {
            var s = FrameCount.Standing(pieces, Flat, n); int r = 0; while (s.Contains(new FramePiece(FrameKind.Beam, r, 0, k, 0))) r++; return r;
        }

        [Test] public void ABareBeamReachesFourMetres() => Assert.That(Reach(Column(0, 0, 4).Concat(Row(0, 12, 4)), 4, Wood()), Is.EqualTo(4));
        [Test]
        public void TheBeamsReachIsTheSheetsNumber()
        {
            var n = Wood(); n.BeamM = 6; Assert.That(Reach(Column(0, 0, 4).Concat(Row(0, 12, 4)), 4, n), Is.EqualTo(6), "reach_beam 6: 6 m");
            n = Wood(); n.StackM = 5; Assert.That(FrameCount.Standing(Column(0, 0, 14), Flat, n).Count, Is.EqualTo(10), "stack_max 5: 5 m of column");
        }
        [Test] public void AKneeBraceGivesOneMetreMore() => Assert.That(Reach(Column(0, 0, 4).Concat(Row(0, 12, 4)).Append(new FramePiece(FrameKind.Brace, 0, 0, 2, 0, 1)), 4, Wood()), Is.EqualTo(5));
        [Test]
        public void ALoneColumnStandsEightMetres()
        {
            Assert.That(FrameCount.Standing(Column(0, 0, 16), Flat, Wood()).Count, Is.EqualTo(16), "8 m stands");
            Assert.That(FrameCount.Standing(Column(0, 0, 18), Flat, Wood()).Count, Is.EqualTo(16), "of 9 m the top metre falls");
        }
        [Test]
        public void BothEndsABareBridgeIsEightMetres()
        {
            Func<int, List<FramePiece>> bridge = d => Column(0, 0, 4).Concat(Column(d, 0, 4)).Concat(Row(0, d, 4)).ToList();
            Assert.That(FrameCount.Standing(bridge(8), Flat, Wood()).Count, Is.EqualTo(bridge(8).Count), "8 m from column to column stands");
            Assert.That(FrameCount.Standing(bridge(9), Flat, Wood()).Count, Is.LessThan(bridge(9).Count), "9 m does not");
            Assert.That(FrameCount.Standing(bridge(8), Flat, Wood(bothEnds: false)).Count, Is.LessThan(bridge(8).Count), "without the both-ends square 8 m does not");
        }
        [Test]
        public void HeightComesOffTheReach()
        {
            // a 2 m wall with a roof beam on it stands on the second square of a bare beam, not on the third
            Func<int, List<FramePiece>> tip = sq => Column(0, 0, 4).Concat(Row(0, sq - 1, 4)).Concat(Enumerable.Range(4, 4).Select(k => new FramePiece(FrameKind.Wall, sq - 1, 0, k))).Append(new FramePiece(FrameKind.Beam, sq - 1, 0, 8, 1)).ToList();
            Assert.That(FrameCount.Standing(tip(2), Flat, Wood()).Count, Is.EqualTo(tip(2).Count)); Assert.That(FrameCount.Standing(tip(3), Flat, Wood()).Count, Is.LessThan(tip(3).Count));
        }
        [Test]
        public void FloorsAndSidewaysWalls()
        {
            var floors = Column(0, 0, 3).Concat(Row(0, 3, 3)).Append(new FramePiece(FrameKind.Floor, 4, 0, 3)).Append(new FramePiece(FrameKind.Floor, 5, 0, 3)).Append(new FramePiece(FrameKind.Floor, 4, 1, 3)).ToList();
            var s = FrameCount.Standing(floors, Flat, Wood());
            Assert.That(s.Contains(new FramePiece(FrameKind.Floor, 4, 0, 3)), Is.True, "a floor 1 past the beam's end holds"); Assert.That(s.Contains(new FramePiece(FrameKind.Floor, 4, 1, 3)), Is.True, "corners too");
            Assert.That(s.Contains(new FramePiece(FrameKind.Floor, 5, 0, 3)), Is.False, "2 past falls");
            var walls = Column(0, 0, 4, FrameKind.Wall).Concat(new[] { new FramePiece(FrameKind.Wall, 1, 0, 2), new FramePiece(FrameKind.Wall, 1, 0, 3), new FramePiece(FrameKind.Wall, 2, 0, 2), new FramePiece(FrameKind.Wall, 2, 0, 3) }).ToList();
            s = FrameCount.Standing(walls, Flat, Wood());
            Assert.That(s.Contains(new FramePiece(FrameKind.Wall, 1, 0, 2)), Is.True, "a wall hangs 1 square sideways"); Assert.That(s.Contains(new FramePiece(FrameKind.Wall, 2, 0, 2)), Is.False, "not 2");
            var onFloor = Column(0, 0, 4).Append(new FramePiece(FrameKind.Floor, 0, 0, 4)).Append(new FramePiece(FrameKind.Floor, 1, 0, 4)).Append(new FramePiece(FrameKind.Wall, 1, 0, 4)).ToList();
            Assert.That(FrameCount.Standing(onFloor, Flat, Wood()).Contains(new FramePiece(FrameKind.Wall, 1, 0, 4)), Is.False, "a wall on a plain floor falls");
        }
        [Test]
        public void NothingHoldsWithoutGround()
        {
            var b = Column(0, 0, 4).Concat(Row(0, 3, 4)).ToList();
            Assert.That(FrameCount.Standing(b, (x, y) => FrameCount.NoGround, Wood()), Is.Empty);
            Assert.That(FrameCount.Standing(new List<FramePiece>(), Flat, Wood()), Is.Empty);
        }

        // ---- speed: one count of the whole build, and one ghost question, at 100, 500 and 2,000 pieces (braced trusses with floors and walls, side by side)
        static List<FramePiece> Field(int want)
        {
            var ps = new List<FramePiece>(); int row = 0;
            while (ps.Count < want)
            {
                int y = row * 3; row++;
                for (int c = 0; c < 2; c++) for (int k = 0; k < 6; k++) ps.Add(new FramePiece(FrameKind.Column, -c, y, k));
                for (int k = 0; k < 6; k += 2) ps.Add(new FramePiece(FrameKind.Brace, -1, y, k, 0, 1));
                for (int x = -1; x <= 7; x++) { ps.Add(new FramePiece(FrameKind.Beam, x, y, 4, 0)); ps.Add(new FramePiece(FrameKind.Beam, x, y, 6, 0)); ps.Add(new FramePiece(FrameKind.Floor, x, y, 6)); ps.Add(new FramePiece(FrameKind.Floor, x, y + 1, 6)); }
                for (int x = 0; x < 7; x++) ps.Add(new FramePiece(FrameKind.Brace, x, y, 4, 0, x % 2 == 0 ? 1 : -1));
                for (int x = 0; x < 4; x++) { ps.Add(new FramePiece(FrameKind.Wall, x, y, 6)); ps.Add(new FramePiece(FrameKind.Wall, x, y, 7)); }
            }
            return ps.Take(want).ToList();
        }
        [Test]
        public void SpeedAtAHundredFiveHundredAndTwoThousandPieces()
        {
            var n = Wood(); var say = new List<string>();
            foreach (int want in new[] { 100, 500, 2000 })
            {
                var ps = Field(want); FrameCount.Hold(ps, Flat, n); const int reps = 10;
                var sw = Stopwatch.StartNew(); int held = 0; for (int r = 0; r < reps; r++) held = FrameCount.Hold(ps, Flat, n).Count; sw.Stop();
                var set = new HashSet<FramePiece>(ps); var one = new FramePiece(FrameKind.Floor, 3, -1, 6);
                var sw2 = Stopwatch.StartNew(); for (int r = 0; r < reps; r++) FrameCount.WouldHold(set, one, Flat, n); sw2.Stop();
                double ms = sw.Elapsed.TotalMilliseconds / reps, ms2 = sw2.Elapsed.TotalMilliseconds / reps;
                say.Add($"{want} pieces: one count {ms:F2} ms ({held} hold), one ghost question {ms2:F2} ms");
                Assert.That(held, Is.GreaterThanOrEqualTo(want - 2), "the field stands");
                Assert.That(ms, Is.LessThan(want * 0.25 + 25), $"one count of {want} pieces took {ms:F1} ms"); // a wide bar, so a slow PC does not turn the gate red: it catches only a count gone wrong by ten times or more
            }
            UnityEngine.Debug.Log("FRAME-COUNT speed (editor): " + string.Join("; ", say));
        }
    }
}
