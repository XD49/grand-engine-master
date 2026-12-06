using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild day 10: the player's hands and the building windows as commands. Putting items in, taking them out, collecting charges,
    // a chest's limit and filter and repairs all go through Cmds now, so a client later sends the same records and the host re-checks
    // them here (reach and the window's own rules stay on the sender's side; the building's own rules are checked again here).
    // The player's carry changes when the command applies (the next sim step), not when it is sent.
    public enum Via : byte { Hand, Window }

    public static partial class Cmds
    {
        // ---- senders (one line each for the callers) ----

        // from the player's carry into building id: up to max of ore (null: anything it accepts, newest first)
        public static void Put(int id, OreType? ore, int max, Via via = Via.Hand, int player = 0) =>
            Send(new Cmd { kind = CmdKind.Put, player = player, id = id, a = ore.HasValue ? (int)ore.Value : -1, b = max, dir = (int)via });
        // out of building id into the carry: up to max of ore (null: the next item; the engine: `zone` of its shelf, -1 none)
        public static void TakeOut(int id, OreType? ore, int max, Via via = Via.Hand, int zone = -1, int player = 0) =>
            Send(new Cmd { kind = CmdKind.Take, player = player, id = id, a = ore.HasValue ? (int)ore.Value : -1, b = max, dir = (int)via, tile = new Vector2Int(zone, 0) });
        // C4 P3 (D3): coal or ore back out of the engine's intake trays (tile.y = 1 marks the trays, not the shelf)
        public static void TakeBack(int id, OreType ore, int max, int player = 0) =>
            Send(new Cmd { kind = CmdKind.Take, player = player, id = id, a = (int)ore, b = max, dir = (int)Via.Window, tile = new Vector2Int(-1, 1) });
        public static void Collect(int id, int player = 0) => Send(new Cmd { kind = CmdKind.Collect, player = player, id = id });
        public static void SetLimit(int id, int limit, int player = 0) => Send(new Cmd { kind = CmdKind.SetLimit, player = player, id = id, a = limit });
        public static void Repair(int id, int player = 0) => Send(new Cmd { kind = CmdKind.Repair, player = player, id = id });

        // ---- applied by the sim ----

        static bool PutOne(Building b, OreType t, Via via)
        {
            switch (b)
            {
                case Chest ch: if (!ch.Accepts(t)) return false; ch.Take(t, ch.origin); return true;
                case Lab lab: if (!lab.Accepts(t)) return false; lab.Take(t, lab.origin); return true;
                case Smelter sm: if (!sm.Accepts(t, false)) return false; sm.Take(t, sm.origin); return true; // M1 v2: by hand a slot takes a stack
                case BurnerDrill bd: if (!bd.AcceptsFuel(t, false)) return false; bd.Take(t, bd.origin); return true; // M1 v2 C1-2: coal by hand
                case IFuel f: if (!f.AcceptsFuel(t, false)) return false; b.Take(t, b.origin); return true; // C1-4: the Tap, the burner arm
                case EngineDock { E: var e }:
                    if (!e.HandFeed(t, via == Via.Window)) return false; // the engine's own rule (HandAccepts: coal, ore, and mend parts; the HUD offers coal and ore)
                    if (via == Via.Hand && (t == OreType.Coal || Ore.Raw(t))) Tutorial.HandIn(t); return true; // c4-d3 review item 5: only a re-put of a hand-counted item is skipped
            }
            return false;
        }

        // c4-d3 review item 7 (Lead: not intended): the host checks reach for every put and take, hand or window, with the rule
        // the window uses (HudBuilding asks this too): the engine where E reaches it or 6 m from a mouth, anything else 8 m.
        public const float WindowReach = 8f;
        public static bool InReachOf(Building b, Vector3 p)
        {
            if (!Building.Live(b)) return false;
            if (b is EngineDock ed && ed.E && ed.E.InReach(p)) return true; // C4 P3: where E reaches the engine, its window does too
            if (b is EngineDock) return Layout.MouthsOn ? Layout.NearMouth(p, 6f, false) : Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) - EngineCore.Half <= 6f;
            var bp = b.Centre;
            return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(bp.x, bp.z)) <= WindowReach;
        }

        static CmdResult ApplyPut(Cmd c)
        {
            var b = Grid.Get(c.id); var en = Who(c.player);
            if (b == null || b.wrecked) return No("gone");
            if (en == null) return No("no player");
            if (!InReachOf(b, en.transform.position)) return No("Too far: walk closer"); // review item 7
            if (c.b <= 0) return No("nothing to put");
            int n = 0; OreType last = default;
            for (int k = 0; k < c.b; k++)
            {
                int j = -1;
                for (int i = en.carry.Count - 1; i >= 0; i--)
                    if ((c.a < 0 || (int)en.carry[i] == c.a) && Fits(b, en.carry[i], (Via)c.dir)) { j = i; break; }
                if (j < 0) break;
                last = en.carry[j];
                if (!PutOne(b, last, (Via)c.dir)) break;
                en.RemoveAt(j); n++;
            }
            if (n == 0) return No(b is EngineDock ? "the engine won't take it now" : "it doesn't fit");
            if ((Via)c.dir == Via.Window) Telemetry.Log("window_put", "item", (c.a < 0 ? last : (OreType)c.a).ToString(), "n", n, "into", b.kind.ToString());
            var ok = Done(); ok.n = n; return ok; // C4 P3b: how many went in (the held pick keeps the rest)
        }
        static bool Fits(Building b, OreType t, Via via = Via.Hand) => b is Chest ch ? ch.Accepts(t) : b is Lab lab ? lab.Accepts(t) : b is Smelter sm ? sm.Accepts(t, false) : b is BurnerDrill bd ? bd.AcceptsFuel(t, false) : b is IFuel f ? f.AcceptsFuel(t, false) : Building.EngineOf(b) is EngineCore e && e.HandAccepts(t, via == Via.Window);
        // C4 P3: what the split window's pack side may put into b (the engine: coal and raw ore, into either tray)
        public static bool PutFits(Building b, OreType t) => b is EngineDock ? (t == OreType.Coal || Ore.Raw(t)) && Fits(b, t, Via.Window) : Fits(b, t);

        static CmdResult ApplyTake(Cmd c)
        {
            var b = Grid.Get(c.id); var en = Who(c.player);
            if (b == null || b.wrecked) return No("gone");
            if (en == null) return No("no player");
            if (!InReachOf(b, en.transform.position)) return No("Too far: walk closer"); // review item 7
            int max = Mathf.Max(1, c.b), n = 0;
            OreType? want = c.a >= 0 && c.a < Ore.All.Length ? (OreType)c.a : (OreType?)null;
            var got = new List<OreType>();
            bool Fit(OreType t) => Pack.Room(t, en, 0, got) > 0; // C4 P2: the pack cap stops the take; nothing spills (fix 2: this player's pack, all of got)
            switch (b)
            {
                case Chest ch: n = TakeNewest(ch.items, want, max, i => ch.TakeAt(i), got, Fit); break;
                case Lab lab: n = TakeNewest(lab.items, want, max, i => lab.TakeAt(i), got, Fit); break;
                case EngineDock { E: var e }:
                    if (c.tile.y == 1) { if (want.HasValue) for (; n < max && Fit(want.Value) && e.TakeBack(want.Value); n++) { got.Add(want.Value); Tutorial.TookBack(want.Value); } break; } // C4 P3: the trays
                    if (want.HasValue) n = e.Dock.TakeAll(want.Value, Mathf.Min(max, Pack.Room(want.Value, en, 0, null)), got);
                    else for (; n < max && e.Dock.PeekZone(c.tile.x, out var nb) && Fit(nb) && e.Dock.TakeFromZone(c.tile.x, out var bar); n++) got.Add(bar); // only the bar it takes needs room
                    if (n > 0 && (Via)c.dir == Via.Hand) Tutorial.Ev("bars_taken");
                    break;
                case BeltTile bt: for (; n < max && bt.Count > 0 && Fit(bt.TypeAt(0)); n++) got.Add(bt.TakeFront()); break;
                case Drill dr: for (; n < max && dr.buffer.Count > 0 && Fit(dr.buffer.Peek()); n++) got.Add(dr.buffer.Dequeue()); break;
                case Smelter sm: { int slot = Mathf.Clamp(c.tile.x, 0, 2); while (n < max) { var so = sm.PeekSlot(slot); if (!so.HasValue || !Fit(so.Value) || !sm.TakeOne(slot, out var o)) break; got.Add(o); n++; } break; } // tile.x = the slot (0 ore, 1 fuel, 2 output)
                case BurnerDrill bd: { int slot = Mathf.Clamp(c.tile.x, 0, 1); while (n < max) { var so = bd.PeekSlot(slot); if (!so.HasValue || !Fit(so.Value) || !bd.TakeOne(slot, out var o)) break; got.Add(o); n++; } break; } // M1 v2 C1-2: tile.x = 0 fuel, 1 the held ore
                default: return No("nothing to take here");
            }
            foreach (var t in got) en.Add(t);
            if (n == 0) return No(Pack.CapOn && !Pack.FreeSlotOf(en) ? "Pack full" : "empty");
            if ((Via)c.dir == Via.Window && b is Chest) Telemetry.Log("chest_take", "item", want?.ToString() ?? "any", "n", n);
            if ((Via)c.dir == Via.Window && b is Drill) Telemetry.Log("drill_take", "n", n);
            if ((Via)c.dir == Via.Window && b is EngineDock) Telemetry.Log("engine_take", "item", want?.ToString() ?? "any", "n", n);
            return Done();
        }
        static int TakeNewest(List<OreType> items, OreType? want, int max, System.Func<int, OreType> takeAt, List<OreType> into, System.Func<OreType, bool> fits)
        {
            int n = 0;
            for (int k = items.Count - 1; k >= 0 && n < max; k--)
                if ((!want.HasValue || items[k] == want.Value) && fits(items[k])) { into.Add(takeAt(k)); n++; }
            return n;
        }

        static CmdResult ApplyCollect(Cmd c)
        {
            var b = Grid.Get(c.id);
            if (b == null || b.wrecked) return No("gone");
            int got;
            if (b is Forge f) { got = f.Collect(); if (got > 0) Telemetry.Log("charge_found", "source", "forge", "n", got); }
            else if (b is Drill d) { got = d.TakeCharges(); Telemetry.Log("charge_collected", "source", "drill", "n", got); }
            else return No("no charges here");
            GameState.Catalysts += got;
            return got > 0 ? Done() : No("none");
        }

        // recode sign-off: picking up from a spill pile and hand mining (both changed the carry straight from Engineer before)
        public static void PickUp(int player = 0, int pile = 0) { if (!IsPending(CmdKind.PickUp)) Send(new Cmd { kind = CmdKind.PickUp, player = player, id = pile }); } // pile = Spill.id (0 = the nearest)
        public static void Mine(Vector2Int depTile, int got, int player = 0) => Send(new Cmd { kind = CmdKind.Mine, player = player, tile = depTile, a = got });
        static CmdResult ApplyPickUp(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            Spill pile; // recode part 2: by its id when the sender named one (it must still be in reach), else the nearest
            if (c.id != 0)
            {
                pile = Spill.ById(c.id);
                if (pile != null) { var v = pile.transform.position - en.transform.position; v.y = 0; if (v.magnitude > Surges.PileReach) pile = null; }
            }
            else pile = Spill.Nearest(en.transform.position, Surges.PileReach);
            if (pile == null || pile.ore.Count == 0) return No("no pile in reach");
            if (Pack.Room(pile.ore[pile.ore.Count - 1], en, 0, null) <= 0) return No("Pack full"); // C4 P2: the pile stays on the ground
            en.Add(pile.TakeOne()); Tutorial.Ev("pickup");
            return Done();
        }
        static CmdResult ApplyMine(Cmd c)
        {
            var en = Who(c.player); var dep = Grid.DepositAt(c.tile);
            if (en == null || en.Dead) return No("no player");
            if (OrePatches.On) return MineTile(c, en);
            if (dep == null) return No("no vein");
            if (!Tutorial.CanMine) return No("not yet");
            var d0 = dep.Centre - en.transform.position; d0.y = 0;
            if (d0.magnitude > Tune.Reach) return No("Too far: walk closer");
            int got = Mathf.Clamp(c.a, 1, Mathf.Max(2, Knobs.GetI("mine_surge_n", 5)) * 4); // a surge is the most one strike wins
            got = Mathf.Min(got, Pack.Room(dep.type, en, 0, null)); // C4 P2: the pack cap
            if (got <= 0) return No("Pack full");
            for (int g = 0; g < got; g++) { en.Add(dep.type); Tutorial.Ev("mined", dep.type.ToString()); }
            Telemetry.HandMined++;
            // v6.4: a rare find. Aurite veins hide them more often. The host rolls it.
            if (Random.value < (dep.type == OreType.Aurite ? Tune.ChargeAuriteOdds : Tune.ChargeHandOdds))
            {
                GameState.Catalysts++;
                EngineCore.I?.Flash?.Invoke("YOU FOUND A CHARGE  (C at the engine)", new Color(0.8f, 0.45f, 1f));
                Telemetry.Log("charge_found", "source", "hand", "vein", dep.type.ToString());
            }
            return Done();
        }

        // M1 v2 C1-2: one ore off a patch tile; not under a building. The sim keeps the beat and the reach (HandMine)
        static CmdResult MineTile(Cmd c, Engineer en)
        {
            var p = OrePatches.At(c.tile, out _);
            if (p == null) return No("no ore here");
            if (Grid.At(c.tile) != null) return No("a building stands on it");
            if (!Tutorial.CanMine) return No("not yet");
            if (!HandMine.InReach(en.transform.position, c.tile)) return No("Too far: stand on it or face it"); // review fix 1
            if (Pack.Room(p.type, en, 0, null) <= 0) return No("Pack full");
            if (!HandMine.Ready(c.player)) return No("too soon"); // review fix 1: the sim's beat, hand_mine_per_s
            HandMine.Spend(c.player);
            OrePatches.Mine(c.tile, out var o);
            en.Add(o); Tutorial.Ev("mined", o.ToString()); Telemetry.HandMined++;
            return Done();
        }

        static CmdResult ApplySetLimit(Cmd c)
        {
            if (Grid.Get(c.id) is EngineDock { E: var e }) // recode sign-off: the engine window's inserter coal limit (-1 = full)
            {
                int el = c.a < 0 || c.a >= GameState.Capacity ? -1 : Mathf.Max(0, c.a);
                if (el == e.CoalLimit) return No("already");
                e.CoalLimit = el; Telemetry.Log("engine_coal_limit", "limit", e.CoalLimit);
                return Done();
            }
            if (!(Grid.Get(c.id) is Chest ch)) return No("not a chest");
            int l = Mathf.Clamp(c.a, 10, Chest.Cap);
            if (l == ch.Limit) return No("already");
            ch.Limit = l; Telemetry.Log("chest_limit", "limit", ch.Limit);
            return Done();
        }

        static CmdResult ApplyRepair(Cmd c)
        {
            var b = Grid.Get(c.id);
            if (b == null || b is EngineDock) return No("nothing to mend");
            if (b.wrecked) { b.Repair(); return Done(); }
            if (b.hp < 0) return No("not hurt");
            b.hp = -1; return Done(); // scratches mend free
        }
        public static void CraftAdd(GrandEngine.Craft.Recipe r, int times = 1, int player = 0)
        {
            int i = System.Array.IndexOf(GrandEngine.Craft.Parts, r), list = 0;
            if (i < 0) { i = System.Array.IndexOf(GrandEngine.Craft.Builds, r); list = 1; }
            if (i >= 0) Send(new Cmd { kind = CmdKind.Craft, player = player, a = list, b = i, dir = times });
        }
        static CmdResult ApplyCraft(Cmd c)
        {
            var arr = c.a == 0 ? GrandEngine.Craft.Parts : GrandEngine.Craft.Builds;
            if (c.b < 0 || c.b >= arr.Length) return No("no such recipe");
            int n = 0;
            for (int j = 0; j < Mathf.Clamp(c.dir, 1, 50); j++) { if (!GrandEngine.Craft.Add(arr[c.b])) break; n++; } // craft_denied is logged by Craft.Add
            return n > 0 ? Done() : No("missing parts");
        }
        // Lead review fix 3: the clip tile goes through the sim. Fight.QueueClip (Coder 2's) takes the bars from the host's engineer
        // today; when co-op lands it needs the player passed in (one-line ask to the Lead).
        static CmdResult ApplyCraftClip(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            int want = Mathf.Clamp(c.b, 1, 20), n = 0;
            for (; n < want; n++) if (!Fight.QueueClip()) break;
            if (n == 0) return No("needs iron bars");
            var ok = Done(); ok.n = n; return ok;
        }
        static CmdResult ApplyTrash(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || c.a < 0 || c.a >= Ore.All.Length) return No("nothing to throw");
            var t = (OreType)c.a; int k = Mathf.Min(c.b, en.CountOf(t));
            if (k <= 0 || !en.Take(t, k)) return No("not carried");
            Telemetry.Log("trash", "item", t.ToString(), "n", k);
            return new CmdResult { code = 1, why = k.ToString() };
        }
    }
}
