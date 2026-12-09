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
        public static void Collect(int id, int player = 0) => Send(new Cmd { kind = CmdKind.Collect, player = player, id = id });
        public static void SetLimit(int id, int limit, int player = 0) => Send(new Cmd { kind = CmdKind.SetLimit, player = player, id = id, a = limit });
        public static void Repair(int id, int player = 0) => Send(new Cmd { kind = CmdKind.Repair, player = player, id = id });

        // ---- applied by the sim ----

        public static bool PutOne(Building b, OreType t, Via via) // PF-4: public for the fuel cap test
        {
            switch (b)
            {
                case Chest ch: if (!ch.Accepts(t)) return false; ch.Take(t, ch.origin); return true;
                case Lab lab: if (!lab.Accepts(t)) return false; lab.Take(t, lab.origin); return true;
                case Smelter sm: if (!sm.Accepts(t, false)) return false; sm.Take(t, sm.origin); return true; // M1 v2: by hand a slot takes a stack
                case Assembler fa: if (!fa.Accepts(t)) return false; fa.Take(t, fa.origin); return true; // PF-6 A0: an ingredient slot
                case BurnerDrill bd: if (!bd.AcceptsFuel(t, false)) return false; bd.Take(t, bd.origin); return true; // M1 v2 C1-2: coal by hand
                case IFuel f: if (!f.AcceptsFuel(t, false)) return false; b.Take(t, b.origin); return true; // C1-4: the Tap, the burner arm
            }
            return false;
        }

        // c4-d3 review item 7 (Lead: not intended): the host checks reach for every put and take, hand or window, with the rule
        // the window uses (HudBuilding asks this too): the engine where E reaches it or 6 m from a mouth, anything else 8 m.
        public static float WindowReach => Tune.Reach; // PF-3: the one reach (was 8 m)
        public static bool InReachOf(Building b, Vector3 p)
        {
            if (!Building.Live(b)) return false;
            if (b is EngineDock ed && ed.E && ed.E.InReach(p)) return true; // C4 P3: where E reaches the engine, its window does too
            if (b is EngineDock) return Layout.MouthsOn ? Layout.NearMouth(p, 6f, false) : Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) - EngineCore.Half <= 6f;
            return Tune.InReach(p, b); // PF-3: the one reach
        }

        static CmdResult ApplyPut(Cmd c)
        {
            var b = Grid.Get(c.id); var en = Who(c.player);
            if (b == null || b.wrecked) return No("gone");
            if (en == null) return No("no player");
            if (!InReachOf(b, en.transform.position)) return No("Too far: walk closer"); // review item 7
            if (c.b <= 0) return No("nothing to put");
            int n = 0; OreType last = default;
            if (c.a >= 0 && Ore.IsBuild((OreType)c.a)) // PF-6 A0: a building from stock (a Fitter recipe that eats one)
            {
                var bt = (OreType)c.a; int k = (int)Ore.KindOf(bt);
                while (n < c.b && GameState.Stock[k] > 0 && Fits(b, bt) && PutOne(b, bt, (Via)c.dir)) { GameState.Stock[k]--; n++; }
                if (n == 0) return No("it doesn't fit");
                var okb = Done(); okb.n = n; return okb;
            }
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
        static bool Fits(Building b, OreType t, Via via = Via.Hand) => b is Chest ch ? ch.Accepts(t) : b is Lab lab ? lab.Accepts(t) : b is Smelter sm ? sm.Accepts(t, false) : b is Assembler fa ? fa.Accepts(t) : b is BurnerDrill bd ? bd.AcceptsFuel(t, false) : b is IFuel f && f.AcceptsFuel(t, false);
        public static bool PutFits(Building b, OreType t) => Fits(b, t); // DEL-1: the engine trays are gone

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
                    if (want.HasValue) n = e.Dock.TakeAll(want.Value, Mathf.Min(max, Pack.Room(want.Value, en, 0, null)), got);
                    else for (; n < max && e.Dock.PeekZone(c.tile.x, out var nb) && Fit(nb) && e.Dock.TakeFromZone(c.tile.x, out var bar); n++) got.Add(bar); // only the bar it takes needs room
                    break;
                case BeltTile bt: for (; n < max && bt.Count > 0 && Fit(bt.TypeAt(0)); n++) got.Add(bt.TakeFront()); break;
                case Drill dr: for (; n < max && dr.buffer.Count > 0 && Fit(dr.buffer.Peek()); n++) got.Add(dr.buffer.Dequeue()); break;
                case Smelter sm when c.tile.x == 2 && SledRoute.On: // SLED-2 A: bars you take go to the sack, else the sledge you pull, else the nearest chest; the rest stay in the smelter
                    while (n < max) { var so = sm.PeekSlot(2); if (!so.HasValue || SledRoute.Find(en, so.Value).w == SledRoute.Where.None || !sm.TakeOne(2, out var o)) break; SledRoute.Give(en, o); n++; }
                    break;
                case Smelter sm: { int slot = Mathf.Clamp(c.tile.x, 0, 2); while (n < max) { var so = sm.PeekSlot(slot); if (!so.HasValue || !Fit(so.Value) || !sm.TakeOne(slot, out var o)) break; got.Add(o); n++; } break; } // tile.x = the slot (0 ore, 1 fuel, 2 output)
                case BurnerDrill bd: { int slot = Mathf.Clamp(c.tile.x, 0, 1); while (n < max) { var so = bd.PeekSlot(slot); if (!so.HasValue || !Fit(so.Value) || !bd.TakeOne(slot, out var o)) break; got.Add(o); n++; } break; } // M1 v2 C1-2: tile.x = 0 fuel, 1 the held ore
                case Assembler fa: // PF-6 A0: tile.x = -1 the output slot, else an ingredient (want)
                    if (c.tile.x < 0) { while (n < max && fa.Product is OreType fo && Fit(fo) && fa.TakeOut(out var fp)) { got.Add(fp); n++; } }
                    else if (want.HasValue) { while (n < max && Fit(want.Value) && fa.TakeIn(want.Value)) { got.Add(want.Value); n++; } }
                    break;
                default: return No("nothing to take here");
            }
            foreach (var t in got) en.Add(t);
            if (n == 0) return No(Pack.CapOn && !Pack.FreeSlotOf(en) ? Pack.FullText : "empty");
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
        public static void Mine(Vector2Int depTile, int got, int player = 0, bool tap = false) => Send(new Cmd { kind = CmdKind.Mine, player = player, tile = depTile, a = got, b = tap ? 1 : 0 }); // C1-5b: b = a fresh tap of E
        // PF-4 item 5: tap or hold E: every loose item (spill piles) and every belt item within pickup_radius_m goes into the pack, each
        // step, no hold bar (Factorio's F), so you can run along a belt holding E. Buildings and ore tiles are not touched (right mouse).
        static readonly KnobF kPickR = new KnobF("pickup_radius_m", 1.5f);
        public static float PickRadius => Mathf.Max(0.1f, kPickR.V);
        public static void PickArea(int player = 0) { if (!IsPending(CmdKind.PickArea)) Send(new Cmd { kind = CmdKind.PickArea, player = player }); }
        static CmdResult ApplyPickArea(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            int n = PickAreaAt(en.transform.position, PickRadius, t => Pack.Room(t, en, 0, null) > 0, en.Add);
            if (n == 0) return No(AreaItems(en.transform.position, PickRadius) > 0 ? Pack.FullText : "nothing here");
            var ok = Done(); ok.n = n; return ok;
        }
        // the belt tiles whose centre is within r of p (flat), and the piles within r
        static readonly List<BeltTile> areaBelts = new List<BeltTile>();
        static void BeltsNear(Vector3 p, float r)
        {
            areaBelts.Clear();
            var c = Grid.ToTile(p); int k = Mathf.CeilToInt(r) + 1; float r2 = r * r;
            for (int y = -k; y <= k; y++) for (int x = -k; x <= k; x++)
            {
                var t = c + new Vector2Int(x, y);
                if (!(Grid.At(t) is BeltTile b) || b.wrecked || b.origin != t || areaBelts.Contains(b)) continue;
                var w = Grid.ToWorld(t); float dx = w.x - p.x, dz = w.z - p.z;
                if (dx * dx + dz * dz <= r2) areaBelts.Add(b);
            }
        }
        // how many items E would reach here (the hint, and "Pack full" vs "nothing here")
        public static int AreaItems(Vector3 p, float r)
        {
            int n = 0; float r2 = r * r;
            foreach (var q in Spill.All) { if (!q) continue; var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude <= r2) n += q.ore.Count; }
            BeltsNear(p, r); foreach (var b in areaBelts) n += b.Count;
            return n;
        }
        // PF-4 review: how many of those the pack has room for now (0 = "Pack full")
        public static int AreaFits(Vector3 p, float r, Engineer en)
        {
            int n = 0; float r2 = r * r;
            foreach (var q in Spill.All) { if (!q) continue; var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude > r2) continue; foreach (var o in q.ore) if (Pack.Room(o, en, 0, null) > 0) n++; }
            BeltsNear(p, r); foreach (var b in areaBelts) for (int j = 0; j < b.Count; j++) if (Pack.Room(b.TypeAt(j, b.origin), en, 0, null) > 0) n++;
            return n;
        }
        // the sim's part, open to tests: take every item in reach that room() lets in, add() it; returns how many
        public static int PickAreaAt(Vector3 p, float r, System.Func<OreType, bool> room, System.Action<OreType> add)
        {
            int n = 0; float r2 = r * r;
            for (int i = Spill.All.Count - 1; i >= 0; i--)
            {
                var q = Spill.All[i]; if (!q) continue;
                var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude > r2) continue;
                while (q && q.ore.Count > 0 && room(q.ore[q.ore.Count - 1])) { add(q.TakeOne()); n++; }
            }
            BeltsNear(p, r);
            foreach (var b in areaBelts)
            {
                int j = 0;
                while (j < b.Count) { var t = b.TypeAt(j, b.origin); if (room(t)) { add(b.TakeAt(j, b.origin)); n++; } else j++; }
            }
            if (n > 0) Telemetry.Log("pick_area", "n", n);
            return n;
        }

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
            if (Pack.Room(pile.ore[pile.ore.Count - 1], en, 0, null) <= 0) return No(Pack.FullText); // C4 P2: the pile stays on the ground
            en.Add(pile.TakeOne());
            return Done();
        }
        static CmdResult ApplyMine(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            return MineTile(c, en);
        }

        // M1 v2 C1-2: one ore off a patch tile; not under a building. The sim keeps the beat and the reach (HandMine)
        static CmdResult MineTile(Cmd c, Engineer en)
        {
            var p = OrePatches.At(c.tile, out _);
            if (p == null) return No("no ore here");
            if (Grid.At(c.tile) != null) return No("a building stands on it");
            if (Start1.MineWhy(en) is string tool) return No(tool); // START-1: ore and the coal seam need the pick
            if (!HandMine.InReach(en.transform.position, c.tile)) return No(Tune.TooFar); // review fix 1, PF-3: the one reach
            if (Pack.Room(p.type, en, 0, null) <= 0) return No(Pack.FullText);
            bool tap = c.b == 1;
            if (!HandMine.Ready(c.player))
            {
                if (tap && HandMine.Rhythm) { HandMine.OffBeat(c.player); HandMine.RaiseStruck(c.player, "offbeat", 0, c.tile); return No("off beat"); } // C1-5b
                return No("too soon"); // review fix 1: the sim's beat, hand_mine_per_s
            }
            int want = HandMine.Strike(c.player, tap, out var kind); // C1-5b: 1, or 2 (twin), or mine_surge_n (surge)
            HandMine.Spend(c.player);
            want = Mathf.Min(want, Pack.Room(p.type, en, 0, null));
            int got = 0;
            for (; got < want; got++) { if (!OrePatches.Mine(c.tile, out var o)) break; en.Add(o); Telemetry.HandMined++; } // the tile loses what was taken
            Telemetry.Log("mine_strike", "kind", kind, "n", got);
            HandMine.RaiseStruck(c.player, kind, got, c.tile);
            var ok = Done(); ok.n = got; return ok;
        }

        static CmdResult ApplySetLimit(Cmd c)
        {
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
            if (i < 0 && r != null) // PF-7 item 4: a recipe object from before a Craft.Reload: find it by name
            {
                i = System.Array.FindIndex(GrandEngine.Craft.Parts, x => x.name == r.name); list = 0;
                if (i < 0) { i = System.Array.FindIndex(GrandEngine.Craft.Builds, x => x.name == r.name); list = 1; }
            }
            if (i >= 0) { Send(new Cmd { kind = CmdKind.Craft, player = player, a = list, b = i, dir = times }); return; }
            Telemetry.Log("craft_lost", "recipe", r != null ? r.name : "null"); Sfx.Deny(); Hud.Say("can't make that"); // never silent
        }
        static CmdResult ApplyCraft(Cmd c)
        {
            var arr = c.a == 0 ? GrandEngine.Craft.Parts : GrandEngine.Craft.Builds;
            if (c.b < 0 || c.b >= arr.Length) return No("no such recipe");
            if (Ring1End.Short(arr[c.b]) is string drillsShort) return No(drillsShort); // job 2d: the drill line comes first
            if (Ring1End.Try(arr[c.b], Who(c.player))) return No("It needs a part you have never seen"); // R8: the end of the slice
            int n = 0; GrandEngine.Craft.Denied = null;
            for (int j = 0; j < Mathf.Clamp(c.dir, 1, 50); j++) { if (!GrandEngine.Craft.Add(arr[c.b])) break; n++; } // craft_denied is logged by Craft.Add
            return n > 0 ? Done() : No(GrandEngine.Craft.Denied ?? "missing parts"); // INV-1: "At the scrap pile" / "Sack full"
        }
        // Lead review fix 3: the clip tile goes through the sim. Fight.QueueClip (Coder 2's) takes the bars from the host's engineer
        // today; when co-op lands it needs the player passed in (one-line ask to the Lead).
        static CmdResult ApplyCraftClip(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            int want = Mathf.Clamp(c.b, 1, 20), n = 0;
            for (; n < want; n++) if (!Fight.QueueClip()) break;
            if (n == 0) return No(Inv1.ClipWhy(en) ?? (Fight.ClipOpen ? "needs iron bars" : "locked"));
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
