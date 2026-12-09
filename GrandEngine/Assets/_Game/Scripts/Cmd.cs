using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1, co-op days +1/+2: the one command path. Every player action that changes the world is a small Cmd record
    // sent into one queue; the sim applies the queue at the start of each fixed step (Sim.Step), on the host. Callers (Builder,
    // HUD windows, Engineer, tutorial, BotPlayer) never change a sim object directly: they check locally for instant feedback
    // (ghost colour, deny sound), then Send. Later a client sends the same records over the network; the host re-checks them all.
    // Records name buildings by sim id or by tile, never by GameObject.
    public enum CmdKind : byte
    {
        Place,      // tile, dir, bkind
        Remove,     // tile: pick the building back up, its contents into the player's stack
        Rotate,     // tile; dir < 0 turns it a quarter, dir >= 0 sets it; b = 1: only if it is the last belt this player laid
                    // (a belt drag turning the tile before; a failed or skipped place must not turn someone else's belt)
        Rebuild,    // tile of a ruin: build it again from stock
        ClearRuin,  // tile of a ruin
        Click,      // id: a building's own toggle (the splitter cycles its filter)
        SetFilter,  // id, a = ore index, b = 1 on / 0 off (inserter or, day 10, chest filter)
        SetRecipe,  // id, a = recipe index (assembler)
        Research,   // a = node index in Tech.Nodes: start it, queue it, or take it out of the queue
        Breach,     // a = side: start a breach (the pry bar, held E at a seal)
        Damage,     // day 9 (API freeze): id, f = amount, a = source (DmgSource). Raiders hurt buildings only through this (Cmds.DamageBuilding)
        // day 10 (CmdItems.cs): the player's hands and the windows
        Put,        // id, a = ore (-1 anything it accepts), b = how many, dir = Via: from the player's carry into a chest, lab or the engine
        Take,       // id, a = ore (-1 the next), b = how many, dir = Via, tile.x = engine shelf zone: chest, lab, engine shelf, belt, drill
        Collect,    // id: the charges in a forge or a drill
        SetLimit,   // id, a = limit (chest)
        Repair,     // id: mend a wreck, or the scratches on a hurt building
        Craft,      // a = list (0 parts, 1 builds), b = recipe index, dir = how many (hand crafting from the carry)
        CraftCancel,// a = queue index: cancel that chain, parts back
        EngineNode, // a = node index in EngineTree.Nodes: take it with a point
        BuyRelic,   // a = index in EngineTree.Relics: buy it with cores
        Trash,      // a = ore, b = how many: throw them out of the carry
        // +3 (CmdEngine.cs): the engine. The rev game is local (EngineView); only its result comes here
        Ignite,     // light the engine
        Shift,      // a = grade (0 short, 1 clean, 2 perfect, 3 over-rev), f = the rev at the release
        Ship,       // the lever: ship the burn
        Vent,
        Socket,     // a charge from the player's stock into an engine socket
        CloseReport,
        FireArm,    // id = the combo arm: drop its three into the burn
        // recode sign-off (office brief 12e item 1): the player's hands at the ground
        PickUp,     // one ore from the nearest spill pile within reach of the player (the host finds the pile)
        Mine,       // tile = the deposit, a = ore this pick strike won (the strike rhythm is local, like Shift; the host adds and rolls the charge)
        // recode part 2 (Sat 5 Dec): host-only world restart. It lands even while a modal pauses the game (Sim.Advance), and
        // after the rest of that step's queue (it wipes the grid and the queue).
        Restart,
        FeedTurret, // turret placing: id = the turret, b = most clips (0 = as many as fit), from the player's ammo (Turret.cs)
        Crank,      // DEL-1: the hand crank is gone; the name stays so the kinds after it keep their numbers
        CraftClip,  // Lead review fix 3: b = how many clips to queue (MAKE > FIGHT clip tile; iron bars from the player's stack)
        Shoot,      // M0-3 (Coder 2, CmdFight.cs): id = the shot's aim (Cmds.Shoot), b = 1 from the bot; the host takes the round and raycasts
        Strike,     // M0-3 (Coder 2, CmdFight.cs): id = the aimed point (Cmds.Strike), a = grade; the host lands a stored Power Stroke
        PickArea,   // PF-4 item 5: E held: every loose item and belt item within pickup_radius_m of the player into the pack (CmdItems.cs)
        Sleep,      // SAVE-1 (Ring1Save.cs): sleep at the bunk, which writes the one save
        Relight,    // R14 (Ring1Hold.cs): id = a stove that went out, held E: light it on its coal or one from the sack
        SetDown,    // PLAY-2 (Ring1SetDown.cs): tile, a = OreType: set a field burner or mast down from the pockets
        Gather,     // GATHER-1 (Ring1Gather.cs): id = the spot: take what lies there into the sack
        Eat,        // GATHER-1: eat a tinned ration by a lit fire
        SledMove,   // SLED-1 (SledWin.cs): dir = SledWin.Dest, a = ore, b = how many, tile.x = the sledge, id = the building, tile.y = its slot
    }

    public struct Cmd
    {
        public CmdKind kind;
        public int player;      // 0 = the host's own engineer (the only one until networking)
        public int id;
        public Vector2Int tile;
        public int dir, a, b;
        public float f;         // day 9: a float payload (Damage: the amount)
        public BKind bkind;
        public long tick;       // the sim tick it was sent on (Send fills it)
        public override string ToString() => $"{kind} p{player} id{id} {tile} dir{dir} a{a} b{b} f{f:0.##} {bkind}";
    }

    // What happened to a command once the sim applied it. code: 0 refused, 1 done; Research also 2 = queued.
    // Research: 1 started, 2 queued, 3 taken out of the queue.
    // who hurt a building (telemetry and later the network; it doesn't change the damage)
    public enum DmgSource : byte { Unknown, Gleaner, Brute, Hunter, Siphon }

    public struct CmdResult { public int code; public string why; public int n; public bool Ok => code > 0; } // n: how many a Put moved

    public static partial class Cmds
    {
        static readonly List<Cmd> queue = new List<Cmd>(), applying = new List<Cmd>();
        public static int Pending => queue.Count;
        public static long Sent { get; private set; }
        public static long Applied { get; private set; }
        public static long Refused { get; private set; }
        public static string LastRefusal { get; private set; } = "";
        // The sender's feedback (HUD flash, bot note). Later: sent back to the client that owns cmd.player.
        public static event System.Action<Cmd, CmdResult> OnResult;

        public static void Send(Cmd c) { c.tick = Sim.TickNo; queue.Add(c); Sent++; }
        // day 9: raider damage (Gleaner bites, brute hits). Applied at the start of the next sim step, by building id; the host only.
        public static void Restart(int player = 0) { if (!IsPending(CmdKind.Restart)) Send(new Cmd { kind = CmdKind.Restart, player = player }); }
        public static void DamageBuilding(int id, float amount, DmgSource source) => Send(new Cmd { kind = CmdKind.Damage, player = -1, id = id, f = amount, a = (int)source });
        public static bool IsPending(CmdKind k) { foreach (var c in queue) if (c.kind == k) return true; return false; }
        public static bool IsPending(CmdKind k, Vector2Int tile) { foreach (var c in queue) if (c.kind == k && c.tile == tile) return true; return false; }
        public static void Reset() { queue.Clear(); applying.Clear(); Sent = Applied = Refused = 0; LastRefusal = ""; lastBelt.Clear(); }

        // the belt each player laid last (sim id), for a drag turning it (Rotate with b = 1)
        static readonly Dictionary<int, int> lastBelt = new Dictionary<int, int>();
        static int LastBelt(int player) => lastBelt.TryGetValue(player, out var id) ? id : 0;
        public static Vector2Int? LastBeltTile(int player) => Grid.Get(LastBelt(player)) is BeltTile b && !b.wrecked ? b.origin : (Vector2Int?)null; // R13: the belt end the circle moves with

        // Called by Sim.Step before the buildings tick. A command sent while applying (one handler sending another) waits a step.
        public static void ApplyAll()
        {
            if (queue.Count == 0) return;
            applying.AddRange(queue); queue.Clear();
            foreach (var c in applying)
            {
                CmdResult r;
                try { r = Apply(c); }
                catch (System.Exception e) { Debug.LogException(e); r = new CmdResult { why = "error: " + e.Message }; }
                if (r.Ok) Applied++; else if (c.kind != CmdKind.Damage) { Refused++; LastRefusal = $"{c.kind}: {r.why}"; } // a bite on a building wrecked earlier this step is no refusal
                OnResult?.Invoke(c, r);
            }
            applying.Clear();
            RunRestart();
        }

        // Recode part 2: the host's pause (a modal sets Time.timeScale 0, so no sim step runs). Commands that answer a paused
        // modal still land: they're applied here, every paused frame. The rest wait in the queue for the next step.
        public static bool PauseOk(CmdKind k) => k == CmdKind.Restart;
        public static void ApplyPaused()
        {
            if (queue.Count == 0) return;
            for (int i = 0; i < queue.Count; i++) if (PauseOk(queue[i].kind)) applying.Add(queue[i]);
            if (applying.Count == 0) return;
            queue.RemoveAll(c => PauseOk(c.kind));
            foreach (var c in applying) { var r = Apply(c); if (r.Ok) Applied++; OnResult?.Invoke(c, r); }
            applying.Clear();
            RunRestart();
        }

        static bool restartPending;
        static void RunRestart()
        {
            if (!restartPending) return;
            restartPending = false;
            GrandEngine.Shift.Restart(); // clears the grid, the sim and this queue, then builds the world again
        }

        static CmdResult Done(int code = 1) => new CmdResult { code = code };
        static CmdResult No(string why) => new CmdResult { why = why ?? "refused" };

        // The engineer a command acts for. One player today; co-op maps player -> engineer here.
        public static Engineer Who(int player) => Engineer.I;

        public static CmdResult Apply(Cmd c)
        {
            switch (c.kind)
            {
                case CmdKind.Place: return Place(c);
                case CmdKind.Remove: return Remove(c);
                case CmdKind.Rotate:
                {
                    var b = Grid.At(c.tile);
                    if (b == null || b.wrecked || !b.CanRotate) return No("nothing to turn");
                    if (c.b == 1 && (b.id == 0 || b.id != LastBelt(c.player))) return No("not the belt just laid");
                    if (c.b != 1) { var en = Who(c.player); if (en != null && !Tune.InReach(en.transform.position, b)) return No(Tune.TooFar); } // PF-3: R by hand, the one reach (no engineer = a headless sim turn)
                    if (c.dir < 0) b.RotateInPlace(); else b.TurnTo(c.dir);
                    return Done();
                }
                case CmdKind.Rebuild: return Rebuild(c);
                case CmdKind.ClearRuin: { var r = Ruin.At(c.tile); if (r == null) return No("no ruin"); r.Clear(); if (Ring1.On) { var en = Who(c.player); for (int i = 0; en && i < Ring1Hold.RuinScrap && Pack.Room(OreType.Scrap) > 0; i++) en.Add(OreType.Scrap); } return Done(); } // R14: a wreck gives scrap
                case CmdKind.Relight: return ApplyRelight(c);
                case CmdKind.Sleep: return ApplySleep(c);
                case CmdKind.SetDown: return ApplySetDown(c);
                case CmdKind.Gather: return ApplyGather(c);
                case CmdKind.Eat: return ApplyEat(c);
                case CmdKind.SledMove: return ApplySledMove(c); // SLED-1
                case CmdKind.Click: { var b = Grid.Get(c.id); if (b == null || b.wrecked) return No("gone"); b.Click(); return Done(); }
                case CmdKind.SetFilter:
                {
                    if (c.a < 0 || c.a >= Ore.All.Length) return No("no such ore");
                    var fb = Grid.Get(c.id);
                    if (fb is EngineDock) return No("the engine has no filter"); // C4 P3 (D3): the engine's ore filter is gone
                    if (fb is Chest fch) { fch.Filter[c.a] = c.b != 0; fch.Touch(); return Done(); } // day 10: the chest window's filter too
                    if (!(fb is Inserter ins)) return No("not an inserter or chest");
                    ins.SetFilter((OreType)c.a, c.b != 0); return Done();
                }
                case CmdKind.SetRecipe:
                {
                    if (!(Grid.Get(c.id) is Assembler asm)) return No("not an assembler");
                    int before = asm.recipe; asm.SetRecipe(c.a);
                    return asm.recipe == c.a ? Done() : No(before == c.a ? "already" : "recipe locked");
                }
                case CmdKind.Research:
                {
                    var nodes = Tech.Nodes;
                    if (c.a < 0 || c.a >= nodes.Length) return No("no such research");
                    if (Tech.NoLabYet) return No(Tech.NoLabText); // PF-4 item 9: the tree reads from the start, research starts after the first Lab
                    bool wasQueued = Tech.Queued(nodes[c.a]);
                    int got = Tech.Click(nodes[c.a]);
                    return got > 0 ? Done(got) : wasQueued ? Done(3) : No("not ready"); // 1 started, 2 queued, 3 taken out of the queue
                }
                case CmdKind.Breach: return Fight.StartBreach(c.a) ? Done() : No("can't breach here");
                case CmdKind.FeedTurret: return FeedTurret(c);
                case CmdKind.Put: return ApplyPut(c);
                case CmdKind.Take: return ApplyTake(c);
                case CmdKind.Collect: return ApplyCollect(c);
                case CmdKind.SetLimit: return ApplySetLimit(c);
                case CmdKind.Repair: return ApplyRepair(c);
                case CmdKind.Craft: return ApplyCraft(c);
                case CmdKind.CraftCancel: if (c.a < 0 || c.a >= GrandEngine.Craft.Queue.Count) return No("not queued"); GrandEngine.Craft.Cancel(c.a); return Done();
                case CmdKind.EngineNode: return c.a >= 0 && c.a < EngineTree.Nodes.Length && EngineTree.Take(EngineTree.Nodes[c.a]) ? Done() : No("can't take that node");
                case CmdKind.BuyRelic: return c.a >= 0 && c.a < EngineTree.Relics.Length && EngineTree.BuyRelic(EngineTree.Relics[c.a]) ? Done() : No("can't buy that relic");
                case CmdKind.Trash: return ApplyTrash(c);
                case CmdKind.CraftClip: return ApplyCraftClip(c);
                case CmdKind.PickUp: return ApplyPickUp(c);
                case CmdKind.PickArea: return ApplyPickArea(c);
                case CmdKind.Mine: return ApplyMine(c);
                case CmdKind.Shoot: return ApplyShoot(c);
                case CmdKind.Strike: return ApplyStrike(c);
                case CmdKind.Restart: if (c.player != 0) return No("host only"); restartPending = true; return Done();
                case CmdKind.Ignite: case CmdKind.Shift: case CmdKind.Ship: case CmdKind.Vent: case CmdKind.Socket: case CmdKind.CloseReport: case CmdKind.FireArm:
                    return ApplyEngine(c);
                case CmdKind.Damage:
                {
                    var b = Grid.Get(c.id);
                    if (b == null || b.wrecked) return No("gone");
                    if (!(c.f > 0f) || float.IsInfinity(c.f)) return No("bad amount");
                    b.Damage(c.f); return Done();
                }
            }
            return No("unknown command");
        }

        public static int NodeIndex(Tech.Node n) { var a = Tech.Nodes; for (int i = 0; i < a.Length; i++) if (a[i] == n) return i; return -1; }

        // ---------- the sim side of building (was Builder.TryPlace / Remove / Rebuild) ----------
        static CmdResult Place(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no engineer");
            var k = c.bkind;
            var origin = c.tile;
            var why = Builder.Check(k, origin, null, en.transform.position, c.dir, null);
            if (why != null) return No(why);
            if (k == BKind.Belt && Ring1Belt.On) { if (!Ring1Belt.Pay(en, c.player)) return No(Ring1Belt.NoPay(en, c.player)); } // R7: a belt from stock, else 4 ore
            else if (!(k == BKind.Wall && Gasket.WallIsFree(origin))) Inv1.UseBuilt(k, en.transform.position); // INV-1: home stock first, else off a sledge near you // foundation walls: foundation_wall_cost_mult
            Telemetry.Placed(k, origin, true);
            Unlocks.Built(k); // C1-5: the first Lab opens the study pack
            lastBelt.Remove(c.player);
            switch (k)
            {
                case BKind.Rack: Rack.Make(origin); break;
                case BKind.Arm: Inserter.MakeFast(origin, c.dir); break; // C1-5: the fast arm (the combo arm is off the list)
                case BKind.Inserter: Inserter.Make(origin, c.dir); break;
                case BKind.LongArm: Inserter.MakeLong(origin, c.dir); break; // PF-7 item 1
                case BKind.Chest: Chest.Make(origin); break;
                case BKind.Wall: Wall.Make(origin); break;
                case BKind.Lab: Lab.Make(origin, c.dir); break;
                case BKind.Turret: Turret.Make(origin, c.dir); break;
                case BKind.Belt: lastBelt[c.player] = BeltTile.Make(origin, c.dir).id; break;
                case BKind.Splitter: PlaceSplitter(en, origin, c.dir); break;
                case BKind.Tap: Tap.Place(origin); break; // C1-4 (Builder.Check has refused anything off a Tap place)
                case BKind.Shaft: GroundShaft.Make(origin); break;
                case BKind.BurnerArm: BurnerArm.Make(origin, c.dir); break;
                case BKind.Underground: UndergroundBelt.Place(origin, c.dir); break; // M1 v2 C1-3: entry, or the exit of the entry behind it
                case BKind.Smelter: Smelter.Make(origin, c.dir); break;
                case BKind.Forge: Forge.Make(origin, c.dir); break;
                case BKind.Assembler: Assembler.Make(origin, c.dir); break;
                case BKind.Drill: BurnerDrill.Make(origin, c.dir); break; // M1 v2 C1-2
                case BKind.BigDrill: BurnerDrill.Make(origin, c.dir, true); break; // C1-5: the heat drill
            }
            var placed = Grid.At(origin); if (placed != null) placed.fightSide = Sides.OfPlayer(c.player); // R6a build rule 2: the placer's side
            return Done();
        }

        // PF-4 item 11: a splitter onto belts of its own facing replaces them: the belts go back to the pack, their items stay on
        // the splitter on their lanes (what does not fit goes to the pack)
        public static Splitter PlaceSplitter(Engineer en, Vector2Int origin, int dir)
        {
            var lanes = new[] { new List<OreType>(), new List<OreType>() };
            foreach (var t in new[] { origin, origin + Grid.Dirs[(dir + 1) % 4] })
            {
                var b = Grid.At(t);
                if (!Splitter.Replaces(b, dir)) continue;
                var got = ((BeltTile)b).DrainLanes(); lanes[0].AddRange(got[0]); lanes[1].AddRange(got[1]);
                GameState.Stock[(int)BKind.Belt]++;
                Grid.Remove(b);
                Telemetry.Log("splitter_on_belt", "tile", t.ToString(), "items", got[0].Count + got[1].Count);
            }
            var s = Splitter.Make(origin, dir);
            for (int l = 0; l < 2; l++) foreach (var o in lanes[l]) if (!s.Seed(l, o)) // PF-4 review: what does not fit goes to the pack if it has room, else lies loose on the tile
                {
                    if (en != null && Pack.Room(o, en, 0, null) > 0) en.Add(o);
                    else Spill.MakeAt(Grid.ToWorld(origin), o, 1);
                }
            return s;
        }

        // Pick a building back up. Whatever ore it held goes into the player's carry stack (Factorio-style).
        static CmdResult Remove(Cmd c)
        {
            var b = Grid.At(c.tile);
            var en = Who(c.player);
            if (b == null || b is EngineDock || en == null) return No("nothing to pick up");
            if (!Tune.InReach(en.transform.position, b)) return No(Tune.TooFar); // PF-3: the one reach
            if (Ring1.On && (b is Hopper || b is HomeHeat)) return No("It is part of the base"); // W2 F1: no Chest in the stock, no dead Hopper.I
            if (Inv1.PickUpWhy(b, en) is string full) return No(full); // INV-1: no room for it = it stays
            if (!b.wrecked)
            {
                if (b is FieldMast) en.Add(OreType.FieldMast); else if (b is Campfire) en.Add(OreType.Campfire); else if (b is FieldBurner) en.Add(OreType.FieldBurner); else if (b is Bench) en.Add(OreType.Bench); else GameState.Stock[(int)b.kind]++; // wrecks are scrap; R13: a mast goes back to the pockets; W2 F1: so does a burner
                foreach (var o in b.Drain()) Inv1.Give(en, o); // INV-1: what it held and does not fit drops at your feet (knob off: en.Add)
            }
            if (b is Drill d) { d.deposit.drill = null; GameState.Catalysts += d.TakeCharges(); }
            Telemetry.Placed(b.kind, c.tile, false);
            Grid.Remove(b);
            return Done();
        }

        // Raid addendum B: rebuild a ruin. It costs the item again (its full recipe): no refund, no free rebuild.
        static CmdResult Rebuild(Cmd c)
        {
            var r = Ruin.At(c.tile);
            if (r == null) return No("no ruin");
            if (c.b == 1) return RepairByHand(c, r); // R14
            if (GameState.Stock[(int)r.kind] <= 0) return No($"No {GameState.BNames[(int)r.kind].Replace(" x2", "")} to rebuild with: craft one (TAB)");
            var p = Place(new Cmd { kind = CmdKind.Place, player = c.player, tile = r.origin, dir = r.dir, bkind = r.kind, tick = c.tick });
            if (!p.Ok) return No(p.why ?? "Can't rebuild here");
            Telemetry.Log("rebuild", "kind", r.kind.ToString());
            r.Clear();
            return Done();
        }
    }
}
