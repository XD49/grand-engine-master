using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Rebuild step 1 (sim/view split): the sim core. Edit mode, no scene.
    // Run: unity command test run --mode editor --filter GrandEngine.Tests
    public class SimTests
    {
        [Test]
        public void Ids_AreStable_Unique_AndNeverReused()
        {
            Grid.Clear();
            var objs = new List<GameObject>();
            T Make<T>(string n, Vector2Int t) where T : Building { var g = new GameObject(n); objs.Add(g); var b = g.AddComponent<T>(); b.origin = t; return b; }
            try
            {
                var a = Make<Chest>("test chest a", new Vector2Int(0, -40)); var b = Make<Chest>("test chest b", new Vector2Int(2, -40));
                Grid.Register(a); Grid.Register(b);
                Assert.AreNotEqual(0, a.id, "registered buildings get an id");
                Assert.AreNotEqual(a.id, b.id, "ids are unique");
                Assert.AreSame(a, Grid.Get(a.id), "look up by id");
                int ida = a.id;
                Grid.Unregister(a);
                Assert.IsNull(Grid.Get(ida), "an unregistered building is gone from the id map");
                Grid.Register(a);
                Assert.AreEqual(ida, a.id, "a building moved or re-registered keeps its id");
                var c = Make<Chest>("test chest c", new Vector2Int(4, -40)); Grid.Register(c);
                Assert.Greater(c.id, b.id, "a new building never reuses an old id");
                Assert.IsNull(Grid.Get(0), "id 0 means none");
            }
            finally { foreach (var g in objs) Object.DestroyImmediate(g); Grid.Clear(); }
        }

        [Test]
        public void Sim_StepsAtAFixedRate_WhateverTheFrameRate()
        {
            Grid.Clear();
            float hz = Knobs.Get("sim_hz", Sim.DefaultHz), dt = 1f / hz;
            for (int i = 0; i < 60; i++) Sim.Advance(1f / 60f);   // one second of 60 fps frames
            long at60 = Sim.TickNo;
            Sim.Reset();
            for (int i = 0; i < 7; i++) Sim.Advance(1f / 7f);     // one second of 7 fps frames
            long at7 = Sim.TickNo;
            Assert.That(Mathf.Abs(at60 - hz), Is.LessThanOrEqualTo(1), "60 fps: about Hz steps a second");
            Assert.That(Mathf.Abs(at7 - hz), Is.LessThanOrEqualTo(1), "7 fps: the same steps a second");
            Sim.Reset();
            Sim.Advance(dt * (Sim.MaxStepsPerFrame + 10)); // a long hitch
            Assert.AreEqual(Sim.MaxStepsPerFrame, Sim.StepsLastFrame, "a hitch is capped, not caught up all at once");
            Assert.Greater(Sim.Dropped, 0, "and the extra time is counted as dropped");
            Grid.Clear();
        }

        [Test]
        public void Cmds_ApplyAtTheStartOfTheNextStep_AndTheSimRechecksThem()
        {
            Grid.Clear();
            CmdResult last = default; int got = 0;
            System.Action<Cmd, CmdResult> on = (c, r) => { last = r; got++; };
            Cmds.OnResult += on;
            var g = new GameObject("test turnable");
            try
            {
                // Sim.Step applies the queue first (an empty factory here, so nothing else ticks)
                Cmds.Send(new Cmd { kind = CmdKind.ClearRuin, tile = new Vector2Int(0, -44) });
                Assert.AreEqual(1, Cmds.Pending);
                Sim.Step();
                Assert.AreEqual(0, Cmds.Pending, "the next step applies the queue");
                Assert.AreEqual(1, got); Assert.IsFalse(last.Ok, "no ruin there: refused, with a reason");
                Assert.IsNotEmpty(last.why);

                var b = g.AddComponent<Assembler>(); b.origin = new Vector2Int(0, -44); // a building that can turn
                Grid.Register(b);
                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin, dir = -1 });
                Assert.AreEqual(0, b.dir, "sending changes nothing by itself");
                Assert.IsTrue(Cmds.IsPending(CmdKind.Rotate, b.origin));
                Cmds.ApplyAll();
                Assert.AreEqual(1, b.dir, "applied");
                Assert.IsTrue(last.Ok);

                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin, dir = 3, b = 1 });
                Cmds.ApplyAll();
                Assert.AreEqual(1, b.dir, "a drag turn only turns the belt this player just laid");
                Assert.IsFalse(last.Ok);

                Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = b.origin + Vector2Int.right * 9, dir = -1 });
                Cmds.Send(new Cmd { kind = CmdKind.Place, tile = b.origin, bkind = BKind.Chest });
                Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = b.id, a = 0, b = 1 });
                Cmds.ApplyAll();
                Assert.AreEqual(6, got, "every command gets an answer");
                Assert.AreEqual(1, Cmds.Applied);
                Assert.AreEqual(5, Cmds.Refused, "no ruin, the drag turn, an empty tile, no engineer, not an inserter");
                Assert.AreEqual(1, b.dir);
            }
            finally { Cmds.OnResult -= on; Object.DestroyImmediate(g); Grid.Clear(); }
        }
    }
}
