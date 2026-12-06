using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Office brief 12e item 2 (recode sign-off): the host-authoritative path is whole. A short scripted session (2 min of sim)
    // sends its player actions only as Cmds; every command the sim applied or refused is recorded with its tick. A fresh sim
    // gets the same start (stock, carry, engine) and the recorded commands on the same ticks, and must end in the same state:
    // building ids and data, the carry and stock counts, and the engine state. Edit mode, no scene.
    public class ReplayTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() => FreshStatics.End();

        static readonly Vector2Int O = new Vector2Int(-4, -26); // in the field ring south of the engine (the south side opens at the start)
        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);
        const int Steps = 2400; // 2 min at the default 20 Hz

        GameObject enGo; readonly List<GameObject> objs = new List<GameObject>();
        int[] startStock; int cat0;

        void FreshWorld()
        {
            foreach (var g in objs) if (g) Object.DestroyImmediate(g);
            objs.Clear();
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Grid.Clear(); // ids start again at 1: a save-free restart
            Cmds.Reset();
            EngineCore.Make(); // the real engine (its dock is building #1): the engine commands and its state are part of the check
            enGo = new GameObject("test engineer"); objs.Add(enGo);
            var en = enGo.AddComponent<Engineer>(); Engineer.I = en;
            en.transform.position = Grid.ToWorld(P(4, 2));
            en.carry.Clear();
            for (int i = 0; i < 30; i++) en.Add(OreType.Iron);
            for (int i = 0; i < 10; i++) en.Add(OreType.Coal);
            System.Array.Copy(startStock, GameState.Stock, startStock.Length); GameState.Catalysts = 0;
        }

        // The session a player would play: build a chest-to-chest line, feed it, change settings, rebuild a tile, take items out.
        static void Script(long t)
        {
            switch (t)
            {
                case 1:
                    Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(0, 0), bkind = BKind.Chest });
                    Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(1, 0), dir = 1, bkind = BKind.Inserter });
                    for (int x = 2; x <= 6; x++) Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(x, 0), dir = 1, bkind = BKind.Belt });
                    Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(7, 0), dir = 1, bkind = BKind.Inserter });
                    Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(8, 0), bkind = BKind.Chest });
                    break;
                case 20: Cmds.Put(Grid.At(P(0, 0))?.id ?? 0, OreType.Iron, 20); break;
                case 40: Cmds.Put(Grid.At(P(0, 0))?.id ?? 0, null, 5); break;
                case 600: Cmds.SetLimit(Grid.At(P(8, 0))?.id ?? 0, 12); break;
                case 900: Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = P(4, 0), dir = -1 }); break;
                case 960: Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = P(4, 0), dir = 1 }); break;
                case 1200: Cmds.Send(new Cmd { kind = CmdKind.Remove, tile = P(5, 0) }); break;
                case 1210: Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(5, 0), dir = 1, bkind = BKind.Belt }); break;
                case 1500: Cmds.TakeOut(Grid.At(P(8, 0))?.id ?? 0, null, 4); break;
                case 1800: Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(4, 3), bkind = BKind.Wall }); break;
                case 1900: Cmds.Send(new Cmd { kind = CmdKind.Remove, tile = P(4, 3) }); break;
                case 2000: Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(3, 3), bkind = BKind.Chest }); break;
                case 2100: Cmds.Send(new Cmd { kind = CmdKind.Place, tile = P(30, 30), bkind = BKind.Chest }); break; // out of reach: refused
                case 2150: Cmds.Put(EngineCore.I ? EngineCore.I.Dock.id : 0, OreType.Coal, 6); break;
                case 2170: Cmds.Put(EngineCore.I ? EngineCore.I.Dock.id : 0, OreType.Iron, 4); break;
                case 2200: Cmds.Ignite(); break;
            }
        }

        // The player's own movement: not a Cmd (a client moves itself and sends its position), but the host checks reach
        // against it, so a replay plays the same moves on the same ticks.
        static void Moves(long t)
        {
            if (t == 2140) Engineer.I.transform.position = MouthAt(Layout.Role.Fuel);
            if (t == 2160) Engineer.I.transform.position = MouthAt(Layout.Role.Ore);
        }

        static Vector3 MouthAt(Layout.Role want)
        {
            foreach (var m in Layout.List)
                if (m.open && (m.role == want || m.role == Layout.Role.Any)) { var w = Grid.ToWorld(Layout.TileOf(2, m.offset)); w.y = 0f; return w; }
            return Vector3.zero;
        }

        static string State()
        {
            var sb = new StringBuilder();
            foreach (var b in Grid.all)
            {
                b.AltInfo(out _, out int n, out _);
                sb.Append($"#{b.id} {b.kind} {b.origin} d{b.dir} w{b.wrecked} raw{b.RawState} n{n}\n");
            }
            var en = Engineer.I; var counts = new SortedDictionary<OreType, int>();
            foreach (var o in en.carry) counts[o] = counts.TryGetValue(o, out var k) ? k + 1 : 1;
            foreach (var kv in counts) sb.Append($"carry {kv.Key} {kv.Value}\n");
            sb.Append("stock " + string.Join(",", GameState.Stock) + $" catalysts {GameState.Catalysts}\n");
            var e = EngineCore.I;
            sb.Append(e ? $"engine {e.State} count {e.Count}\n" : "engine none\n");
            return sb.ToString();
        }

        [Test]
        public void Commands_Replayed_OnAFreshSim_EndInTheSameState()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make also builds its look (edit-mode material warnings); the look is not under test
            var origStock = (int[])GameState.Stock.Clone(); cat0 = GameState.Catalysts;
            var open0 = (bool[])Fight.Open.Clone(); System.Array.Clear(Fight.Open, 0, 4); Fight.Open[2] = true; // the south side, as at the game start
            float shape0 = Knobs.Get("field_shape", 1f); Knobs.Set("field_shape", 1f); // the heat field is a build rule, not the command path: off here
            float stall0 = Knobs.Get("burn_stall_s", 4f); Knobs.Set("burn_stall_s", 999f); // A1: a cold engine with no gas stalls; no view revs here, so keep it lit
            for (int i = 0; i < GameState.Stock.Length; i++) GameState.Stock[i] = 0;
            GameState.Stock[(int)BKind.Chest] = 4; GameState.Stock[(int)BKind.Inserter] = 2; GameState.Stock[(int)BKind.Belt] = 6; GameState.Stock[(int)BKind.Wall] = 1;
            startStock = (int[])GameState.Stock.Clone();
            var log = new List<Cmd>(); var answers = new List<string>();
            System.Action<Cmd, CmdResult> rec = (c, r) => { log.Add(c); answers.Add($"{c.kind}@{c.tick}:{r.code} {r.why}"); };
            try
            {
                FreshWorld();
                Cmds.OnResult += rec;
                for (long t = 0; t < Steps; t++) { Moves(Sim.TickNo); Script(Sim.TickNo); Sim.Step(); }
                Cmds.OnResult -= rec;
                string first = State();
                var firstAnswers = new List<string>(answers);

                FreshWorld();
                answers.Clear();
                Cmds.OnResult += rec;
                int next = 0; var replay = new List<Cmd>(log); log.Clear();
                for (long t = 0; t < Steps; t++)
                {
                    Moves(Sim.TickNo);
                    while (next < replay.Count && replay[next].tick == Sim.TickNo) Cmds.Send(replay[next++]);
                    Sim.Step();
                }
                Cmds.OnResult -= rec;
                string second = State();

                Debug.Log($"[replay] {replay.Count} commands, {firstAnswers.FindAll(a => a.Contains(":0 ")).Count} refused\n{first}");
                Assert.AreEqual(replay.Count, next, "every recorded command was sent again");
                Assert.Greater(replay.Count, 15, "the session sent its commands");
                Assert.IsTrue(firstAnswers.Exists(a => a.StartsWith("Place@2100:0 ")), "the out-of-reach place was refused (the sim checks it)");
                Assert.AreEqual(1, EngineCore.I.Dock.id, "a fresh sim gives ids from 1 again (save-free restart): the engine dock is #1");
                StringAssert.StartsWith("#2 Chest", first, string.Join(" | ", firstAnswers));
                string all = string.Join(" | ", firstAnswers);
                foreach (var want in new[] { "Put@20:1", "SetLimit@600:1", "Rotate@900:1", "Remove@1200:1", "Place@1210:1", "Remove@1900:1", "Take@1500:1" })
                    Assert.IsTrue(firstAnswers.Exists(x => x.StartsWith(want)), $"{want} was applied: {all}");
                // DEL-1: no trays and no smelting loop: the engine refuses the feed and the ignite (the replay must refuse them the same way)
                foreach (var want in new[] { "Put@2150:0 ", "Put@2170:0 ", "Ignite@2200:0 " })
                    Assert.IsTrue(firstAnswers.Exists(x => x.StartsWith(want)), $"{want} was refused: {all}");
                StringAssert.Contains("engine Idle", first, "the engine stays unlit");
                CollectionAssert.AreEqual(firstAnswers, answers, "the same commands get the same answers");
                Assert.AreEqual(first, second, "the replayed sim ends in the same state");
                StringAssert.Contains("carry", first);
            }
            finally
            {
                Cmds.OnResult -= rec;
                foreach (var g in objs) if (g) Object.DestroyImmediate(g);
                objs.Clear();
                Engineer.I = null;
                Grid.Clear();
                if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
                System.Array.Copy(origStock, GameState.Stock, origStock.Length); GameState.Catalysts = cat0; Knobs.Set("field_shape", shape0); Knobs.Set("burn_stall_s", stall0); System.Array.Copy(open0, Fight.Open, 4);
            }
        }
    }
}
