using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Turret placing (2026-12-05): the 2x2 gun turret goes in through the Place command, takes all four tiles, refuses an
    // overlap, loads clips through Coder 2's TakeHeldClips hook (one clip = clip_rounds), ticks FireTick, and picks back up.
    public class TurretTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() => FreshStatics.End();

        static readonly Vector2Int O = new Vector2Int(-4, -26); // the field ring south of the engine (as ReplayTests)
        readonly List<GameObject> objs = new List<GameObject>();

        [Test]
        public void Turret_Places2x2_Feeds_Ticks_AndPicksUp()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make builds its look too (edit-mode material warnings); not under test
            float shape0 = Knobs.Get("field_shape", 1f); Knobs.Set("field_shape", 1f); // the heat field is a build rule: off here
            var fire0 = Turret.FireTick; var take0 = Turret.TakeHeldClips;
            try
            {
                if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
                Grid.Clear(); Cmds.Reset();
                EngineCore.Make();
                var enGo = new GameObject("test engineer"); objs.Add(enGo);
                var en = enGo.AddComponent<Engineer>(); Engineer.I = en;
                en.transform.position = Grid.ToWorld(O + new Vector2Int(3, 2));
                Tech.Unlocked[(int)BKind.Turret] = true; GameState.Stock[(int)BKind.Turret] = 2;

                var r = new List<CmdResult>(); System.Action<Cmd, CmdResult> rec = (c, res) => r.Add(res);
                Cmds.OnResult += rec;
                Cmds.Send(new Cmd { kind = CmdKind.Place, tile = O, dir = 1, bkind = BKind.Turret });
                Cmds.Send(new Cmd { kind = CmdKind.Place, tile = O + new Vector2Int(1, 1), bkind = BKind.Turret }); // overlaps
                Sim.Step();
                Assert.IsTrue(r[0].Ok, "placed: " + r[0].why);
                Assert.IsFalse(r[1].Ok, "an overlapping turret is refused");
                Assert.AreEqual(1, Turret.All.Count);
                var t = Turret.All[0];
                int mapped = 0; foreach (var tile in t.Tiles()) if (Grid.At(tile) == t) mapped++;
                Assert.AreEqual(4, mapped, "all four tiles");
                Assert.AreEqual(1, GameState.Stock[(int)BKind.Turret]);
                Assert.AreEqual(90f, t.yaw, "faces the placing direction");
                Assert.AreEqual(Turret.Hp, t.MaxHp);
                Assert.IsTrue(Power.Needs(t), "a heat building: it fires only in heat (Coder 2 note 3)");
                Assert.IsTrue(t.RawState == 4 || t.RawState == 2, "empty = no input (or no heat)");

                // the default hook takes from Fight.Clips
                int clips0 = Fight.Clips; Fight.Clips = 2; r.Clear(); Cmds.Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id }); Sim.Step();
                Assert.IsTrue(r[0].Ok); Assert.AreEqual(2 * Turret.ClipRounds, t.rounds); Assert.AreEqual(0, Fight.Clips); Fight.Clips = clips0; t.rounds = 0;
                // an inserter can put a clip item in
                Assert.IsTrue(t.CanTake(OreType.Clip, O)); Assert.IsFalse(t.CanTake(OreType.IronBar, O)); t.Take(OreType.Clip, O); Assert.AreEqual(Turret.ClipRounds, t.rounds); t.rounds = 0;
                // no hook: nothing to load
                Turret.TakeHeldClips = null; r.Clear(); Cmds.Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id, b = 1 }); Sim.Step();
                Assert.IsFalse(r[0].Ok); Assert.AreEqual(0, t.rounds);
                // the hook hands over 3 clips, one per command; the 4th is refused
                int bank = 3; Turret.TakeHeldClips = (p, want) => { int g = Mathf.Min(want, bank); bank -= g; return g; };
                r.Clear(); for (int i = 0; i < 4; i++) { Cmds.Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id, b = 1 }); Sim.Step(); }
                Assert.AreEqual(3 * Turret.ClipRounds, t.rounds); Assert.IsFalse(r[3].Ok);
                Assert.IsTrue(t.UseRound()); Assert.AreEqual(3 * Turret.ClipRounds - 1, t.rounds);
                // full: refused before the hook is asked
                t.rounds = Turret.RoundsMax; bank = 5; r.Clear();
                Cmds.Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id }); Sim.Step();
                Assert.IsFalse(r[0].Ok); Assert.AreEqual(5, bank);

                int ticks = 0; Turret.FireTick = (tu, dt) => ticks++;
                for (int i = 0; i < 5; i++) Sim.Step();
                Assert.AreEqual(5, ticks, "FireTick every sim tick (a turret never sleeps)");

                r.Clear(); Cmds.Send(new Cmd { kind = CmdKind.Remove, tile = O + new Vector2Int(1, 1) }); Sim.Step();
                Assert.IsTrue(r[0].Ok, "picked up: " + r[0].why);
                Assert.AreEqual(0, Turret.All.Count);
                Assert.IsNull(Grid.At(O));
                Assert.AreEqual(2, GameState.Stock[(int)BKind.Turret]);
                Cmds.OnResult -= rec;
            }
            finally
            {
                Turret.FireTick = fire0; Turret.TakeHeldClips = take0;
                Knobs.Set("field_shape", shape0);
                foreach (var g in objs) if (g) Object.DestroyImmediate(g);
                if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
                Grid.Clear(); Cmds.Reset();
            }
        }
    }
}
