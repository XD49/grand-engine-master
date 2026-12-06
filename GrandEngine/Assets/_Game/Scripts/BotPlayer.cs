#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GrandEngine
{
    // v7.2 Editor-only playtest bot. It plays through the real input paths: it walks with WASD (In.FakeMove),
    // holds E to mine, holds F to ignite and ship, holds and releases SPACE to shift (with human-sized timing error),
    // and clicks the world to place buildings through the Builder. Menu clicks (craft, research, building windows,
    // reward picks) call the same functions the buttons call. It logs milestones so the run can be read afterwards.
    public class BotPlayer : MonoBehaviour
    {
        public static BotPlayer I;
        public static readonly StringBuilder Log = new StringBuilder();
        public float speed = 4f, minutes = 40f;
        public float shiftSd = 0.035f;      // how far a human release lands from the window centre (rev units)
        public string Status = "";
        public bool Finished;
        float t0, nextSnap, modalT;
        int lastDone, lastStage;
        public int burns, ships, flameouts, meltdowns, forgedTotal, teleports, placeFails;
        public readonly int[] shiftCounts = new int[4];
        readonly List<Chest> craftChests = new List<Chest>();
        readonly List<string> built = new List<string>();
        int[] want = new int[Ore.All.Length];

        static readonly string[] Wishlist = { "drills", "inserters", "belts", "automation", "slot2", "longburn1", "logistics", "electronics", "slot3", "labspeed1", "deepdrill", "tolerance1", "fastbelts", "longburn2", "fasthands", "tolerance2", "slot4", "longburn3", "optics", "tolerance3" }; // smelter phase 2 tree

        public static BotPlayer Run(float speed, float minutes)
        {
            if (I) Destroy(I.gameObject);
            Log.Clear();
            var go = new GameObject("BotPlayer");
            var b = go.AddComponent<BotPlayer>();
            b.speed = speed; b.minutes = minutes;
            I = b;
            return b;
        }

        Engineer En => Engineer.I;
        EngineCore E => EngineCore.I;
        Vector3 P => En.transform.position;
        float GT => Time.time - t0;
        void Note(string s) { Log.Append($"[{GT / 60f:00.0}m] {s}\n"); Telemetry.Log("bot", "note", s); }

        void Start()
        {
            Application.runInBackground = true;
            Tutorial.Off(); // the bot plays today's game (tutorial_on 0)
            IsoCamera.Mode = ViewMode.Build; // third person part 2: Third is the default; the bot plays from the Build (iso) view, as before
            t0 = Time.time; nextSnap = 0;
            Fight.OnNote = Note;
            Note($"bot start: speed x{speed}, {minutes} game minutes, shift error sd {shiftSd}");
            TopUpResearch();
            Note("queued research: " + string.Join(", ", Tech.Queue.ConvertAll(n => n.id)) + $" (rolling, {Knobs.GetI("bot_research_window", 1)} at a time, wishlist: {string.Join(", ", Wishlist)})");
            StartCoroutine(Brain());
        }

        void OnDestroy() { if (Fight.OnNote == (System.Action<string>)Note) Fight.OnNote = null; In.FakeClear(); if (Time.timeScale > 1f) Time.timeScale = 1f; }

        void Update()
        {
            if (Finished) return;
            var sh = Shift.I;
            if (sh && sh.Modal)
            {
                modalT += Time.unscaledDeltaTime;
                if (modalT < 0.8f) return;
                modalT = 0;
                if (sh.over) { Note("ENGINE DARK: the run is over"); Finish(); return; }
                return;
            }
            Time.timeScale = (E && (Continuous ? Engineer.Seated : E.Running)) || onLane ? 1f : speed; // smelter: 1x only while stepped in to rev; 1x on the stairs (LaneStep)
            if (Tech.Done.Count != lastDone)
            {
                foreach (var id in Tech.Done) if (!doneSeen.Contains(id)) { doneSeen.Add(id); Note($"RESEARCHED {id}"); }
                lastDone = Tech.Done.Count;
            }
            if (sh && sh.index != lastStage) { lastStage = sh.index; Note($"STAGE {sh.index + 1} begins, quota {sh.quota}"); }
            SpendPoints();
            CraftClips();
            if (GT >= nextSnap) { nextSnap += 120f; Snapshot(); }
            if (!testDark && Knobs.Get("bot_dark_at_min", 0f) > 0f && GT >= Knobs.Get("bot_dark_at_min", 0f) * 60f) { testDark = true; Note($"TEST: crack to integrity 0 at {GT / 60f:0.0} min (bot_dark_at_min)"); Fight.Crack(10000f); } // bot test of the dark-engine mend
            ColdTest();
            if (!testWalls && Knobs.GetI("bot_wall_mode", 0) > 0 && GT >= Knobs.Get("bot_wall_at_min", 9f) * 60f)
            {
                // R3 bot passes: wall the Gasket gaps (1 = all, 2 = leave the port open 8 m)
                testWalls = true; int n = Gasket.TestWalls(Knobs.GetI("bot_wall_mode", 0));
                Note($"TEST WALLS mode {Knobs.GetI("bot_wall_mode", 0)}: {n} walls on the Gasket gaps");
            }
            if (GT >= minutes * 60f) Finish();
        }
        readonly HashSet<string> doneSeen = new HashSet<string>();
        bool testWalls;

        // evo-ammo (spec §5): ammo is finite, so the bot keeps bot_clips_min clips (6) carried or queued, crafting one at a time from
        // the iron bars it carries (clip_iron_bars each). Without this it runs dry and loses raid 1.
        float clipCheckT; int clipsCrafted;
        void CraftClips()
        {
            if (Fight.Endless || (clipCheckT -= Time.deltaTime) > 0f) return;
            clipCheckT = 0.5f;
            var en = Engineer.I;
            if (!en || en.Dead || Fight.Clips + Fight.ClipQueue >= Knobs.GetI("bot_clips_min", 6) || en.CountOf(OreType.IronBar) < Fight.ClipBars) return;
            if (Fight.QueueClip() && ++clipsCrafted % 5 == 1) Note($"CLIP crafted #{clipsCrafted} (clips {Fight.Clips}, queued {Fight.ClipQueue})");
        }

        // v7.5-night: spend engine points as soon as they come, in a fixed order (shift skill first)
        static readonly string[] TreeOrder = { "u_window", "f_queue", "f_smelt", "u_forgive", "h_integ", "f_hot", "u_embers", "h_blast", "h_grace", "f_white" };
        EngineTree.Node sentNode; // day 11: the node command on its way; noted once the sim has applied it
        void SpendPoints()
        {
            if (Cmds.IsPending(CmdKind.EngineNode)) return; // a command, one at a time
            if (sentNode != null) { Note(EngineTree.Has(sentNode.id) ? $"ENGINE LEVEL {EngineTree.Level}: took {sentNode.name}" : $"ENGINE LEVEL {EngineTree.Level}: {sentNode.name} refused"); sentNode = null; }
            if (EngineTree.Points <= 0) return;
            foreach (var id in TreeOrder)
            {
                var n = EngineTree.Find(id);
                if (EngineTree.CanTake(n)) { Cmds.Send(new Cmd { kind = CmdKind.EngineNode, a = System.Array.IndexOf(EngineTree.Nodes, n) }); sentNode = n; return; }
            }
        }

        void Snapshot()
        {
            var sh = Shift.I;
            var c = new int[Ore.All.Length]; foreach (var t in En.carry) c[(int)t]++;
            var sb = new StringBuilder(); for (int i = 0; i < c.Length; i++) if (c[i] > 0) sb.Append($"{(OreType)i}={c[i]} ");
            int chestN = 0; foreach (var ch in Chest.All) chestN += ch.items.Count;
            Note($"snapshot: stage {sh.index + 1} shipped {sh.shipped}/{sh.quota}; engine coal {E.Count}/{GameState.Capacity} hopper {E.ForgeIn}/{GameState.Hopper} (fe {E.ForgeInOf(OreType.Iron)} cu {E.ForgeInOf(OreType.Copper)}{(cuHungry ? ", copper-short" : "")}) tray {E.output.Count}; research {Tech.Done.Count} (active {(Tech.Active != null ? Tech.Active.id : "-")}); engine lv {EngineTree.Level}; heat R {Power.HeatR:0} faces {Power.FaceR[0]:0}/{Power.FaceR[1]:0}/{Power.FaceR[2]:0}/{Power.FaceR[3]:0}; surges {Surges.SurgeHits}; resonance {(Surges.Resonant ? Surges.ResonanceMult.ToString("0.0") : "-")}; embers {GameState.Embers}; in chests {chestN}; carry {sb}; doing: {Status}; plan {(plans != null && CurPlan() is int pi && pi >= 0 ? plans[pi].name : "-")} (needs {(NeededKind()?.ToString() ?? "-")}, next research {(NextResearch()?.id ?? "-")})");
        }

        void Finish()
        {
            if (Finished) return;
            Finished = true;
            StopAllCoroutines(); onLane = false; In.FakeClear(); Time.timeScale = 1f;
            var sh = Shift.I;
            Note($"BOT FIGHT: priority targets (Caller/ranged) {priorityPicks}, Swarmling turns {swarmTurns}, Swarm kills {Swarm.Kills}");
            if (Continuous) { forgedTotal = E.SmeltBars; Note($"SMELTER: ships {E.SmeltShips}, melts {E.SmeltMelts}, bars {E.SmeltBars}, coal {E.SmeltCoal}, cranks {cranks} ({(cranks > 0 ? crankTaps / cranks : 0)} taps, {(cranks > 0 ? crankSecs / cranks : 0):0} s each), stage now {E.Stage}"); }
            Note($"FINISH at {GT / 60f:0.0} min: stage {sh.index + 1}, shipped {sh.shipped}/{sh.quota}, research {Tech.Done.Count}/{Tech.Nodes.Length}, labs {Lab.Working}, keys fed {keysFed}, engine level {EngineTree.Level} (nodes {EngineTree.Taken.Count}, cores {EngineTree.CoresThisRun}), burns {burns} (ships {ships}, flameouts {flameouts}, meltdowns {meltdowns}), bars forged {forgedTotal}, shifts short/clean/perfect/over {shiftCounts[0]}/{shiftCounts[1]}/{shiftCounts[2]}/{shiftCounts[3]}, built: {string.Join(", ", built)}, place fails {placeFails}, teleports {teleports}, integrity {GameState.Integrity:0}");
            Note(Pacing.PaceLine());
            Note($"FIGHT: raids {Fight.Raids}, breaches won {Fight.Breaches} failed {Fight.BreachFails}, sides open {Fight.OpenCount}, kills {Fight.Kills}, stolen {Fight.Stolen} ore (of {Surges.Strikes} strikes), downs {Fight.Downs}, buildings broken {Fight.Broken}, engine bites {Fight.Bites}, cracked {Fight.Cracked:0.0}%, defend trips {defends}, raids held/lost {Fight.Held}/{Fight.Lost}, gun hits {hits}/{shots} ({(shots > 0 ? 100f * hits / shots : 0):0}%), tier 1 complete {(Fight.Tier1Done ? "yes" : $"no ({Fight.Tier1Left()} left)")}, strikes called {StrikeCall.Called} (short/clean/perfect/over {StrikeCall.Results[0]}/{StrikeCall.Results[1]}/{StrikeCall.Results[2]}/{StrikeCall.Results[3]}) kills {StrikeCall.Kills}, stored {StrikeCall.Stored.Count}");
            Note($"DIRECTOR: raids {Director.RaidCount}, strain in band {100f * Director.BandShare:0}% of the time, held waves {Director.HeldWaves}, strays {Director.Strays}, haul {Director.Haul:0}; nests made {Nest.Made} killed {Nest.Killed} (first seen {(Nest.FirstSeenAt < 0 ? "never" : (Nest.FirstSeenAt / 60f).ToString("0.0") + " min")}), nest trips {nestTrips}, hold trips {holdTrips}, ship re-presses {stuckPresses}; stroke unlocked {StrikeCall.Unlocked}, charge {StrikeCall.Charge * 100f:0}%; bot think {thinkTotal / 60f:0.0} min");
            Note($"SURGES: strikes {Surges.Strikes}, twins {Surges.Twins}, surges {Surges.SurgeHits}, deep {Surges.DeepHits} ({Surges.SurgeOre} ore), swell now {Surges.Swell:0}, pile trips {pileTrips}");
            try
            {
                var dir = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "PlaytestLogs");
                System.IO.Directory.CreateDirectory(dir);
                System.IO.File.WriteAllText(System.IO.Path.Combine(dir, $"bot_{System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", System.Globalization.CultureInfo.InvariantCulture)}.txt"), Log.ToString());
            }
            catch { }
        }

        // ---------------- the plan ----------------
        IEnumerator Brain()
        {
            yield return null;
            while (true)
            {
                if (En.Dead) { Status = "dead, waiting"; In.FakeMove = Vector2.zero; yield return null; continue; }
                if (coldTest == 1) { Status = "TEST: waiting out the cold"; In.FakeMove = Vector2.zero; yield return null; continue; } // bot_cold_at_min
                Want();
                // 0. v8 slice 2: fight Gleaners near the floor, then open sealed sides when quiet
                if (Knobs.GetI("bot_hold_side", 1) == 1 && (Fight.Telling || Fight.RaidLive)) { yield return HoldSide(); continue; }
                if (Threat() != null) { yield return Defend(25f); continue; }
                if (BreachReady()) { yield return DoBreach(); continue; }
                if (NestReady()) { yield return NestTrip(); continue; }
                // 0c. integrity 0 (Locked coder-integrity-0): the engine is dark and every machine stops. Hand-feed mend parts, then burn and ship.
                if (!Continuous && Power.Dark && E.State == EngineState.Idle && Time.time >= mendBlockT && MendCarried() + MendInChests() > 0) { yield return MendDark(); continue; }
                // 1. burn when the engine is ready
                if (Continuous) { if (TendReady()) { yield return Tend(); continue; } } // smelter: crank / light / charge + ship
                else if (E.State == EngineState.Idle && ReadyToBurn() && !BuildFirst()) { yield return Burn(); continue; }
                // 1'. smelter phase 2: research eats keys from lab stock only, so carry the plugs (and cams) to a lab
                // (bot20 15-08: below the hopper/spill steps the 10 plugs waited 12.0 -> 16.2 min in the pocket next to an empty lab)
                if (FeedReady(out var flab, out var fkey)) { yield return FeedLab(flab, fkey); continue; }
                // 1a. R1c: keep the engine fed. Raw ore we carry goes in the hopper before it becomes research parts.
                if (HopperLow() && CarriedRawForEngine() > 0 && Time.time >= feedBlockT) { yield return LoadEngine(true); continue; }
                // 1a'. copper we carry goes in before anything else while copper bars are short (any tier)
                if (CuLoadReady()) { yield return LoadEngine(true); continue; }
                // 1b. v8: gather spills (they are worth a trip)
                if (Spill.All.Count > 0) { yield return GatherSpill(); continue; }
                // 2. take bars out of the tray if nothing does it for us
                if ((Continuous || E.State == EngineState.Idle) && E.output.Count >= 10 && !outputLine) { yield return TakeBars(); continue; }
                // 2a. 08-32: with an output line the tray was only emptied when full, so research bars sat in it (29 at 14 min) while research waited
                if (BarShort(out var sb2))
                {
                    if (Open && E.output.Contains(sb2) && Time.time >= barTakeT) { barTakeT = Time.time + 15f; yield return TakeBars(); continue; } // 15 s apart: never loop on a tray that won't give
                    Chest oc = null; foreach (var c in outChests) if (Building.Live(c) && c.items.Contains(sb2)) oc = c;
                    if (!Building.Live(oc) && Building.Live(outChest) && outChest.items.Contains(sb2)) oc = outChest;
                    if (Building.Live(oc)) { Status = "taking bars for research"; yield return TakeAll(oc); continue; }
                }
                // 2a'. phase 2 (bot20 14-41: the chamber sat empty from 14 to 20 min while the bot made and fed single plugs): coal first
                if (Continuous && E.Running && E.Count + En.CountOf(OreType.Coal) < Knobs.GetI("bot_charge_coal", 6)) { yield return Gather(); continue; }
                // bot20 14-55: the chamber ran 4 -> 0 in BONUS while the bot carried 9 coal (it loads only when it charges): top it up
                if (Continuous && E.EverLit && E.Count < Knobs.GetI("bot_chamber_min", 4) && En.CountOf(OreType.Coal) > 0 && Time.time >= coalTopT) { coalTopT = Time.time + 10f; Status = "topping up the coal"; yield return LoadEngine(); continue; }
                // 3. craft research parts and buildings we can make right now
                if (CraftSomething()) { yield return WaitCraft(); continue; }
                // 4. place what we have in stock
                var build = NextBuild();
                if (build != null) { yield return build; continue; }
                // 5. gather what is missing
                yield return Gather();
            }
        }

        bool coalLine, oreLine, outputLine;
        int[] wantBuild = new int[Ore.All.Length], holdBuild = new int[Ore.All.Length]; float feedBlockT; // R1c: raw ore held back for the next building only
        bool HopperLow() => (Continuous || Tech.Done.Contains("automation")) && Open && !E.QueueFull && E.ForgeIn < GameState.Hopper / 2;
        int CarriedRawForEngine() => Mathf.Max(0, Have(OreType.Iron) - holdBuild[(int)OreType.Iron]) + Mathf.Max(0, Have(OreType.Copper) - holdBuild[(int)OreType.Copper]);
        bool ReadyToBurn()
        {
            int needCoal = Mathf.Max(6, Mathf.RoundToInt(GameState.Capacity * 0.75f));
            if (E.QueueFull) return false; // plan 5: the bar shelf never fills, so bars no longer block a burn
            if (E.Count + En.CountOf(OreType.Coal) < needCoal) return false;
            int ore = E.ForgeIn + Surplus(OreType.Iron) + Surplus(OreType.Copper);
            if (Power.Shape == 2 && !E.EverLit) ore = E.ForgeIn + En.CountOf(OreType.Iron) + En.CountOf(OreType.Copper); // radial heat: nothing builds before the first fire, so light it early with any ore
            return ore >= Mathf.Min(GameState.Hopper / 2, 12); // v7.4.1: never burn coal alone (it scores nothing)
        }

        // What we want to carry for the next research and the next building (raw ore equivalents in want[]).
        Tech.Node NextResearch()
        {
            foreach (var n in Tech.Queue) { bool ready = true; foreach (var r in n.req) if (!Tech.Done.Contains(r)) ready = false; if (ready && GameState.Embers >= Tech.EmberCost(n)) return n; }
            return null;
        }
        // smelter phase 2: the keys of kind t still to bring for the research in hand (the active one, else the next), one batch at
        // a time (bot_key_batch, at most what the labs hold), minus what the labs hold now. The carry is counted by the callers.
        int KeysWanted(OreType t)
        {
            var n = Tech.Active ?? NextResearch(); if (n == null) return 0;
            int left = Tech.KeyCount(n, t);
            if (n == Tech.Active) for (int i = 0; i < Tech.UnitsStarted; i++) left -= Tech.KeysForUnit(n, t, i);
            int batch = Mathf.Min(left, Mathf.Min(Knobs.GetI("bot_key_batch", 10), Mathf.Max(1, Lab.All.Count) * Lab.PerKind));
            return Mathf.Max(0, batch - Lab.Stock(t));
        }
        // the labs are out of keys while research waits on them (then keys come before the next building)
        bool LabsStarved() => Lab.Working > 0 && (Tech.Active ?? NextResearch()) != null && Lab.Stock(OreType.Plug) + Lab.Stock(OreType.Cam) == 0 && En.CountOf(OreType.Plug) + En.CountOf(OreType.Cam) == 0;
        // Lead 12-05: keep the labs topped up once there are keys: keys are crafted before a build saves its bars while lab stock + pocket is under a batch
        bool LabsLow()
        {
            if (Lab.Working == 0 || (Tech.Active ?? NextResearch()) == null) return false;
            foreach (var t in Lab.Packs) { var r = Craft.ForItem(t); if (r != null && r.On && KeysWanted(t) > En.CountOf(t)) return true; }
            return false;
        }
        int keysFed;
        bool FeedReady(out Lab lab, out OreType key)
        {
            lab = null; key = OreType.Plug;
            foreach (var t in Lab.Packs)
            {
                if (En.CountOf(t) == 0) continue;
                int kw = KeysWanted(t), have = En.CountOf(t);
                if (have < kw && (Lab.Stock(t) >= Knobs.GetI("bot_key_low", 4) || have < Mathf.Min(Knobs.GetI("bot_key_trip_min", 3), kw))) continue; // a whole batch per trip; a part batch (3+) when the labs run low // a whole batch per trip, unless the labs ran dry
                float bd = float.MaxValue;
                foreach (var l in Lab.All) if (Building.Live(l) && l.Powered && l.Accepts(t)) { float d = (l.Centre - En.transform.position).sqrMagnitude; if (d < bd) { bd = d; lab = l; key = t; } }
                if (lab != null) return true;
            }
            return false;
        }
        IEnumerator FeedLab(Lab l, OreType t)
        {
            Status = "feeding " + Ore.Name(t).ToLower() + "s to a lab";
            yield return WalkTo(l.Centre, 3f);
            if (!Building.Live(l)) yield break;
            int n = Mathf.Min(En.CountOf(t), Lab.PerKind - l.CountOf(t)); if (n <= 0) yield break;
            Cmds.Put(l.id, t, n, Via.Hand); yield return WaitCmds();
            keysFed += n; Telemetry.Log("bot_lab_feed", "item", t.ToString(), "n", n, "lab_stock", l.CountOf(t));
        }
        // 07-02: with the whole wishlist queued, cheap techs (capacity1, queue1) started first and ate the parts gathered for automation
        // and labs. The bot queues bot_research_window techs at a time (0 = all) and adds the next as each lands.
        void TopUpResearch()
        {
            if (Cmds.IsPending(CmdKind.Research)) return; // one at a time: a second click on a queued node would take it out
            int win = Knobs.GetI("bot_research_window", 1); if (win <= 0) win = Wishlist.Length;
            foreach (var id in Wishlist)
            {
                if (Tech.Queue.Count + (Tech.Active != null ? 1 : 0) >= win) return;
                var n = Tech.Find(id);
                if (n == null || Tech.Done.Contains(id) || Tech.Queue.Contains(n) || Tech.Active == n) continue;
                Cmds.Send(new Cmd { kind = CmdKind.Research, a = Cmds.NodeIndex(n) });
                return; // the next one after the sim has taken this one
            }
        }
        void Want()
        {
            TopUpResearch();
            want = new int[Ore.All.Length];
            var items = new Dictionary<OreType, int>();
            var n = NextResearch();
            foreach (var t in Lab.Packs) { int kw = KeysWanted(t); if (kw > 0) items[t] = kw; } // phase 2: keys for the research in hand, a batch at a time
            var bk = NeededKind();
            if (bk.HasValue) foreach (var t in Craft.For(bk.Value).ins) items[t] = (items.TryGetValue(t, out var k) ? k : 0) + 1;
            // R1c: the building's share alone, so feeding the engine never eats a planned building
            wantBuild = new int[Ore.All.Length]; holdBuild = new int[Ore.All.Length];
            if (bk.HasValue)
            {
                var bi = new Dictionary<OreType, int>();
                foreach (var t in Craft.For(bk.Value).ins) bi[t] = (bi.TryGetValue(t, out var k) ? k : 0) + 1;
                var all = want; want = wantBuild; countBars = false;
                foreach (var kv in bi) AddRaw(kv.Key, Mathf.Max(0, kv.Value - (IsBar(kv.Key) ? 0 : En.CountOf(kv.Key))));
                want = holdBuild = new int[Ore.All.Length]; // 08-19: the full ore of the next building, held back from the hopper (wantBuild is only what is still missing,
                foreach (var kv in bi) AddRaw(kv.Key, kv.Value); // so a carried inserter's ore went into the hopper and nothing was built in 35 min)
                want = all; countBars = true;
            }
            barNeed = new int[Ore.All.Length];
            foreach (var kv in items) AddRaw(kv.Key, Mathf.Max(0, kv.Value - (IsBar(kv.Key) ? 0 : En.CountOf(kv.Key))));
            // Systems 12-02: bars come out of the engine, so the ore for missing bars goes in the hopper (copper next to iron), not into hand-smelting
            wantFeed = new int[Ore.All.Length];
            float perBar = Knobs.Get("bot_feed_ore_per_bar", 1.5f);
            foreach (var bar in new[] { OreType.IronBar, OreType.CopperBar })
            {
                var ore = bar == OreType.IronBar ? OreType.Iron : OreType.Copper;
                int have = En.CountOf(bar); foreach (var o in E.output) if (o == bar) have++;
                int shortBars = barNeed[(int)bar] - have;
                if (shortBars > 0) wantFeed[(int)ore] = Mathf.Max(0, Mathf.CeilToInt(shortBars * perBar) - E.ForgeInOf(ore));
            }
            // Systems 12-02 (08-02 review): copper bars sat at 9 or less while the bot carried 1000 iron, so the first tech slipped to 17 min.
            // While the copper bars on hand are short of the next techs' need, every load is copper first, up to half the hopper.
            cuHungry = CuBarsShort() > 0;
            if (cuHungry) wantFeed[(int)OreType.Copper] = Mathf.Max(wantFeed[(int)OreType.Copper], CuHalf - E.ForgeInOf(OreType.Copper));
        }
        bool cuHungry; float barTakeT;
        // a bar the next research or building needs and the bot doesn't carry enough of
        bool BarShort(out OreType bar)
        {
            bar = OreType.CopperBar;
            if (barNeed[(int)OreType.CopperBar] > En.CountOf(OreType.CopperBar)) return true;
            bar = OreType.IronBar;
            return barNeed[(int)OreType.IronBar] > En.CountOf(OreType.IronBar);
        }
        int CuHalf => GameState.Hopper / 2;
        // copper bars the next bot_cu_ahead techs still need (not the active one: its parts are paid), minus bars and parts on hand
        int CuBarsShort()
        {
            int ahead = Knobs.GetI("bot_cu_ahead", 2), need = 0, seen = 0;
            var held = new Dictionary<OreType, int>();
            foreach (var t in En.carry) held[t] = (held.TryGetValue(t, out var k) ? k : 0) + 1;
            foreach (var o in E.output) held[o] = (held.TryGetValue(o, out var k) ? k : 0) + 1;
            foreach (var c in outChests) if (Building.Live(c)) foreach (var o in c.items) held[o] = (held.TryGetValue(o, out var k) ? k : 0) + 1;
            if (Building.Live(outChest) && !outChests.Contains(outChest)) foreach (var o in outChest.items) held[o] = (held.TryGetValue(o, out var k) ? k : 0) + 1;
            var nodes = new List<Tech.Node>(); foreach (var q in Tech.Queue) if (q != Tech.Active) nodes.Add(q);
            foreach (var id in Wishlist) { var n = Tech.Find(id); if (n != null && !Tech.Done.Contains(id) && n != Tech.Active && !nodes.Contains(n)) nodes.Add(n); }
            foreach (var n in nodes)
            {
                if (seen++ >= ahead) break;
                foreach (var t in Tech.PartsCost(n))
                {
                    if (held.TryGetValue(t, out var h) && h > 0) { held[t] = h - 1; continue; }
                    need += CuBarsIn(t);
                }
            }
            held.TryGetValue(OreType.CopperBar, out var bars);
            return need - bars;
        }
        static int CuBarsIn(OreType t)
        {
            if (t == OreType.CopperBar) return 1;
            if (Ore.Raw(t) || t == OreType.Coal || IsBar(t)) return 0;
            var r = Craft.ForItem(t); if (r == null) return 0;
            int n = 0; foreach (var i in r.ins) n += CuBarsIn(i); return n;
        }
        int CarriedCuForEngine() => Mathf.Max(0, Have(OreType.Copper) - holdBuild[(int)OreType.Copper]);
        bool CuLoadReady() => cuHungry && Open && E.ForgeInOf(OreType.Copper) < CuHalf && E.ForgeIn < GameState.Hopper && CarriedCuForEngine() > 0 && Time.time >= feedBlockT;
        int[] barNeed = new int[Ore.All.Length], wantFeed = new int[Ore.All.Length]; bool countBars = true;
        static bool IsBar(OreType t) => t == OreType.IronBar || t == OreType.CopperBar;
        void AddRaw(OreType t, int n)
        {
            if (n <= 0) return;
            if (IsBar(t)) { if (countBars) barNeed[(int)t] += n; return; }
            if (Ore.Raw(t) || t == OreType.Coal) { want[(int)t] += n; return; }
            var r = Craft.ForItem(t); if (r == null) return;
            foreach (var i in r.ins) AddRaw(i, n);
        }
        int Surplus(OreType t) => Mathf.Max(0, Have(t) - Mathf.Max(want[(int)t], holdBuild[(int)t]));

        // ---------------- building plan ----------------
        class Plan { public string name; public BKind[] kinds; public System.Func<bool> ok, skip; public System.Func<IEnumerator> act; }
        List<Plan> plans;
        int planIdx;
        List<Plan> Plans()
        {
            if (plans != null) return plans;
            plans = new List<Plan>();
            var coal = VeinFor(OreType.Coal, true);
            if (coal != null) plans.Add(new Plan { name = "coal line to the engine", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Inserter, BKind.Belt }, ok = () => Tech.Unlocked[(int)BKind.Belt] && Tech.Unlocked[(int)BKind.Drill] && Tech.Unlocked[(int)BKind.Inserter], act = () => Line(coal, () => coalLine = true) });
            var cu = VeinFor(OreType.Copper, false);
            if (cu != null) plans.Add(new Plan { name = "copper drill to a chest", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.Drill] && Tech.Unlocked[(int)BKind.Inserter], act = () => ChestDrill(cu) });
            var fe = VeinFor(OreType.Iron, false);
            if (fe != null) plans.Add(new Plan { name = "iron drill to a chest", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.Drill] && Tech.Unlocked[(int)BKind.Inserter], act = () => ChestDrill(fe) });
            plans.Add(new Plan { name = "output inserter + chest for bars", kinds = Layout.TraysOn ? new[] { BKind.Inserter, BKind.Belt, BKind.Belt, BKind.Chest, BKind.Inserter, BKind.Belt, BKind.Belt, BKind.Chest, BKind.Inserter, BKind.Belt, BKind.Belt, BKind.Chest } : new[] { BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.Inserter], act = () => OutputLine() });
            var fe2 = VeinFor(OreType.Iron, true, fe);
            if (fe2 != null) plans.Add(new Plan { name = "iron line to the engine", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Inserter, BKind.Belt }, ok = () => Tech.Unlocked[(int)BKind.Belt] && Tech.Unlocked[(int)BKind.Drill], act = () => Line(fe2, () => oreLine = true) });
            var cu2 = VeinFor(OreType.Copper, false, cu);
            if (cu2 != null) plans.Add(new Plan { name = "second copper drill to a chest", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Chest }, ok = () => true, act = () => ChestDrill(cu2) });
            var coal2 = VeinFor(OreType.Coal, false, coal);
            if (coal2 != null) plans.Add(new Plan { name = "second coal drill to a chest", kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Chest }, ok = () => true, act = () => ChestDrill(coal2) });
            plans.Add(new Plan { name = "a lab in the power field", kinds = new[] { BKind.Lab }, ok = () => Tech.Unlocked[(int)BKind.Lab] && Power.HeatR > 0f, act = () => Labs(1) }); // phase 2: research needs a lab (after the drills: bars build them now, bot20 14-33 starved)
            plans.Add(ExtraDrill("third iron drill to a chest", OreType.Iron));
            plans.Add(new Plan { name = "second lab in the power field", kinds = new[] { BKind.Lab }, ok = () => Tech.Unlocked[(int)BKind.Lab], act = () => Labs(2) });
            // R1c: the tier-1 factory. Gears from engine bars, more iron, then circuits.
            plans.Add(new Plan { name = "gear assembler line", kinds = new[] { BKind.Inserter, BKind.Assembler, BKind.Belt, BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.Assembler] && Building.Live(outChest) && AsmLayout() != null, skip = () => Building.Live(outChest) && AsmLayout() == null, act = () => GearLine() });
            plans.Add(ExtraDrill("fourth iron drill to a chest", OreType.Iron));
            plans.Add(ExtraDrill("fifth iron drill to a chest", OreType.Iron));
            plans.Add(new Plan { name = "circuit assembler line", kinds = new[] { BKind.Inserter, BKind.Inserter, BKind.Inserter, BKind.Inserter, BKind.Assembler, BKind.Belt, BKind.Belt, BKind.Chest }, ok = () => Tech.RecipeOn[1] && Building.Live(gearAsm) && AsmLayout(true) != null, skip = () => !Building.Live(gearAsm) || AsmLayout(true) == null, act = () => CircuitLine() });
            plans.Add(BigDrillPlan("big iron drill to a chest", OreType.Iron));
            plans.Add(BigDrillPlan("second big iron drill to a chest", OreType.Iron));
            plans.Add(ExtraDrill("third copper drill to a chest", OreType.Copper));
            Note("build plan: " + string.Join(" > ", plans.ConvertAll(p => p.name)));
            return plans;
        }

        // A small vein whose straight column to the engine is free (line = true), or any small vein in the power field.
        Deposit VeinFor(OreType t, bool line, Deposit not = null)
        {
            Deposit best = null; float bd = float.MaxValue;
            foreach (var d in Deposit.All)
            {
                if (d.type != t || d.Big || d == not || d.drill != null || d.Frozen || !Power.Covers(d.Centre)) continue;
                if (line && LineTiles(d) == null) continue;
                if (!line && ChestTiles(d) == null) continue;
                float dist = (d.Centre - Engineer.PodPos).sqrMagnitude;
                if (dist < bd) { bd = dist; best = d; }
            }
            return best;
        }
        // B: the south edge ring (the row of tiles touching the engine), for any engine size
        static int B => -(EngineCore.R + 1);
        List<Vector2Int> LineTiles(Deposit d) => LinePath(d, out _);
        // Layout test bed: with mouths, the line runs north from the vein to a row (fuel row B-2, ore row B-3),
        // along it to the mouth's column, then north into the mouth. Without mouths it is the old straight line.
        List<Vector2Int> LinePath(Deposit d, out List<int> dirs)
        {
            dirs = new List<int>();
            int x = d.origin.x, top = d.origin.y + d.size - 1;
            var l = new List<Vector2Int>();
            if (!Layout.MouthsOn)
            {
                if (Mathf.Abs(x) > EngineCore.R || top > B - 3) return null;
                for (int y = top + 1; y <= B; y++) { var t = new Vector2Int(x, y); if (!Grid.Free(t)) return null; l.Add(t); dirs.Add(0); }
                return l;
            }
            int mx = int.MinValue;
            foreach (var m in Layout.List)
            {
                if (!m.open || m.role == Layout.Role.Out || !Layout.Takes(m.role, d.type)) continue;
                int tx = Layout.TileOf(2, m.offset).x;
                if (mx == int.MinValue || Mathf.Abs(tx - x) < Mathf.Abs(mx - x)) mx = tx;
            }
            if (mx == int.MinValue) return null;
            int row = Layout.TraysOn ? B - Knobs.GetI("stair_apron_out", 5) - 1 - (d.type == OreType.Coal ? 0 : 1) : B - (d.type == OreType.Coal ? 2 : 3); // Z2 P2: past the stair-foot no-build (rows 0-4) and the walk lane (row 5): coal row 6, ore row 7
            if (top >= row - 1) return null;
            for (int y = top + 1; y < row; y++) { l.Add(new Vector2Int(x, y)); dirs.Add(0); }
            if (x != mx)
            {
                int sx = mx > x ? 1 : -1, hd = sx > 0 ? 1 : 3;
                for (int xx = x; xx != mx; xx += sx) { l.Add(new Vector2Int(xx, row)); dirs.Add(hd); }
            }
            int stop = B - (Layout.TraysOn ? Layout.SplitDepth : 0); // A trays: the lane ends on the front feed tile (row 2) and tips into the pit
            for (int y = row; y <= stop; y++) { l.Add(new Vector2Int(mx, y)); dirs.Add(0); }
            foreach (var t in l) if (!Grid.Free(t)) return null;
            return l;
        }
        Vector2Int[] ChestTiles(Deposit d)
        {
            // try north, then the other sides: inserter tile, chest tile, inserter facing
            int x = d.origin.x, y = d.origin.y, s = d.size;
            var opts = new[] { (new Vector2Int(x, y + s), new Vector2Int(x, y + s + 1), 0), (new Vector2Int(x, y - 1), new Vector2Int(x, y - 2), 2), (new Vector2Int(x - 1, y), new Vector2Int(x - 2, y), 3), (new Vector2Int(x + s, y), new Vector2Int(x + s + 1, y), 1) };
            foreach (var (a, b, dir) in opts) if (Grid.Free(a) && Grid.Free(b) && b.y < B) return new[] { a, b, new Vector2Int(dir, 0) };
            return null;
        }

        // R1c: a step that can never fit (no free vein, no room) is skipped, so it can't block the steps after it
        // Radial heat: everything is frost until the first ignite and the front rolls out, so the bot makes its plan (which picks veins
        // in the heat) and builds only once some open face's heat has reached R
        static bool HeatReady { get { if (Power.Shape != 2) return true; var r = Power.FaceR; float R = Power.HeatR - 0.5f; foreach (var f in r) if (f >= R) return true; return false; } }
        void SkipDead()
        {
            if (!HeatReady) return;
            var ps = Plans();
            for (int i = planIdx; i < ps.Count; i++)
                if (!planDone.Contains(i) && ps[i].skip != null && ps[i].skip()) { Note($"SKIPPED {ps[i].name}: no room or no vein"); planDone.Add(i); }
            while (planIdx < ps.Count && planDone.Contains(planIdx)) planIdx++;
        }
        // Systems 12-02: a step whose research isn't in yet is passed over (it sat on "two labs" from 4 to 35 min); the bot builds the next
        // buildable step and comes back to it, earliest first, when the tech lands.
        readonly HashSet<int> planDone = new HashSet<int>(), planWaitNoted = new HashSet<int>();
        int CurPlan()
        {
            var ps = Plans();
            for (int i = planIdx; i < ps.Count; i++)
            {
                if (planDone.Contains(i)) continue;
                if (ps[i].ok()) return i;
                if (planWaitNoted.Add(i)) Note($"WAITING ON RESEARCH: {ps[i].name} (building the next step meanwhile)");
            }
            return -1;
        }
        BKind? NeededKind()
        {
            if (!HeatReady) return null;
            SkipDead();
            var ps = Plans();
            int ci = CurPlan(); if (ci < 0) return null;
            var p = ps[ci];
            var need = new Dictionary<BKind, int>();
            foreach (var k in p.kinds) need[k] = (need.TryGetValue(k, out var v) ? v : 0) + (k == BKind.Belt ? 4 : 1);
            foreach (var kv in need)
            {
                int have = GameState.Stock[(int)kv.Key] + CountQueued(kv.Key) * (kv.Key == BKind.Belt ? 10 : 1);
                if (have < kv.Value) return kv.Key;
            }
            return null;
        }
        int CountQueued(BKind k) { int n = 0; foreach (var j in Craft.Queue) if (!j.inner && j.r.building && j.r.kind == k) n++; return n; }

        IEnumerator NextBuild()
        {
            if (!HeatReady) return null;
            SkipDead();
            var ps = Plans();
            int ci = CurPlan(); if (ci < 0) return null;
            var p = ps[ci];
            if (NeededKind() != null) return null;
            foreach (var k in p.kinds) if (GameState.Stock[(int)k] <= 0) return null;
            planDone.Add(ci); while (planIdx < ps.Count && planDone.Contains(planIdx)) planIdx++;
            Status = "building: " + p.name;
            return Wrap(p);
        }
        // Retune 1: a person stops to think between build decisions (bot_think_lo..hi seconds), so the bot's pace is closer to theirs.
        IEnumerator ThinkPause()
        {
            float w = Random.Range(Knobs.Get("bot_think_lo", 2f), Knobs.Get("bot_think_hi", 4f)), t = 0;
            Status = "thinking"; thinkTotal += w;
            while (t < w) { t += Time.deltaTime; yield return null; }
        }
        float thinkTotal;
        IEnumerator Wrap(Plan p) { yield return ThinkPause(); Status = "building: " + p.name; int before = placeFails; yield return p.act(); built.Add(p.name + (placeFails > before ? " (some failed)" : "")); Note($"BUILT {p.name}" + (placeFails > before ? $" with {placeFails - before} failed placements" : "")); }

        IEnumerator Line(Deposit d, System.Action done)
        {
            var tiles = LinePath(d, out var dirs);
            if (tiles == null) { Note("line path blocked: " + d.type); yield break; }
            yield return Place(BKind.Drill, d.origin, 0);
            yield return Place(BKind.Inserter, tiles[0], 0);
            for (int i = 1; i < tiles.Count - 1; i++)
            {
                if (GameState.Stock[(int)BKind.Belt] <= 0) { Cmds.CraftAdd(Craft.For(BKind.Belt)); yield return WaitCraft(); }
                yield return Place(BKind.Belt, tiles[i], dirs[i]);
            }
            yield return Place(BKind.Inserter, tiles[tiles.Count - 1], 0);
            done();
        }
        IEnumerator ChestDrill(Deposit d)
        {
            var t = ChestTiles(d);
            if (t == null) { Note("no room for a chest drill: " + d.type); yield break; }
            yield return Place(BKind.Drill, d.origin, 0);
            yield return Place(BKind.Inserter, t[0], t[2].x);
            yield return Place(BKind.Chest, t[1], 0);
            if (Grid.At(t[1]) is Chest c) craftChests.Add(c);
        }
        IEnumerator OutputLine()
        {
            if (Layout.TraysOn)
            {
                // P2 bar shelf: one front pick per zone (tiles -3, 0, +3 on row 2, facing out), belts out from row 3, the chest at the
                // bay's edge (centre_bay_depth 5 = row 5). The centre (any) chest first: without the sorting upgrade every bar lands there.
                int bay = Knobs.GetI("centre_bay_depth", 5), row0 = Layout.SplitDepth; // the shelf is rows 0-1
                foreach (int x in new[] { 0, -3, 3 })
                {
                    var ins = new Vector2Int(x, B - row0); var ch = new Vector2Int(x, B - bay);
                    bool free = Grid.Free(ins) && Grid.Free(ch);
                    for (int y = B - row0 - 1; y > B - bay; y--) free &= Grid.Free(new Vector2Int(x, y));
                    if (!free) continue;
                    yield return Place(BKind.Inserter, ins, 2);
                    for (int y = B - row0 - 1; y > B - bay; y--) yield return Place(BKind.Belt, new Vector2Int(x, y), 2);
                    yield return Place(BKind.Chest, ch, 0);
                    if (Grid.At(ch) is Chest c0) { if (x == 0 || !Building.Live(outChest)) outChest = c0; else outChests.Add(c0); outputLine = true; }
                }
                yield break;
            }
            int x0 = Layout.MouthsOn ? 0 : 4, x1 = Layout.MouthsOn ? 0 : 12; // the output mouth is the centre tile
            for (int x = x0; x <= x1; x++)
            {
                var a = new Vector2Int(x, B); var b = new Vector2Int(x, B - 1);
                if (!Grid.Free(a) || !Grid.Free(b)) continue;
                yield return Place(BKind.Inserter, a, 2);
                yield return Place(BKind.Chest, b, 0);
                if (Grid.At(b) is Chest c) { outChest = c; outputLine = true; }
                yield break;
            }
        }
        Chest outChest;
        readonly List<Chest> outChests = new List<Chest>(); // P2: the iron and copper zone chests (outChest is the centre one)
        Chest FullestOut() { Chest b = outChest; foreach (var c in outChests) if (Building.Live(c) && (!Building.Live(b) || c.items.Count > b.items.Count)) b = c; return b; }
        IEnumerator Labs(int upto)
        {
            int placed = Lab.All.Count;
            var keepOff = FeedSpots(); keepOff.Add(EngineSpot()); // bot20 14-55: the lab went on the coal spot (-9,-26), the bot could not reach the fuel mouth and the chamber sat empty 12-20 min
            float keepM = Knobs.Get("bot_lab_keep_off_m", 3.5f);
            for (int z = B - 2; z >= B - 14 && placed < upto; z--)
                for (int x = -10; x <= 10 && placed < upto; x++)
                {
                    var t = new Vector2Int(x, z);
                    if (!Grid.Free(t) || !Power.Covers(Grid.ToWorld(t))) continue;
                    bool clear = true; for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) if (!Grid.Free(t + new Vector2Int(dx, dz))) clear = false;
                    if (!clear) continue;
                    var tw = Grid.ToWorld(t); bool nearSpot = false; foreach (var s in keepOff) { var d = s - tw; d.y = 0; if (d.magnitude < keepM) nearSpot = true; }
                    if (nearSpot) continue;
                    bool zoneOk = true; for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) if (Layout.ZoneSays(BKind.Lab, t + new Vector2Int(dx, dz)) != null) zoneOk = false;
                    if (!zoneOk) continue; // bot20 15-03: the centre bay takes only low parts, all 3 lab clicks were refused
                    yield return Place(BKind.Lab, t, 0); placed++; x += 2;
                }
            Note($"labs working: {Lab.Working}, research speed x{Tech.Speed:0.0}");
        }

        // R1c: a chest drill on whichever free small vein is nearest when its turn comes
        Plan ExtraDrill(string name, OreType t) => new Plan { name = name, kinds = new[] { BKind.Drill, BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.Drill] && Tech.Unlocked[(int)BKind.Inserter] && VeinFor(t, false) != null, skip = () => VeinFor(t, false) == null, act = () => ExtraDrillAct(t) };
        // R1c: big veins need the big drill (Deep drilling). Same chest layout, size 3.
        Deposit BigVein(OreType t)
        {
            Deposit best = null; float bd = float.MaxValue;
            foreach (var d in Deposit.All)
            {
                if (d.type != t || !d.Big || d.drill != null || !Power.Covers(d.Centre) || ChestTiles(d) == null) continue;
                float dist = (d.Centre - Engineer.PodPos).sqrMagnitude;
                if (dist < bd) { bd = dist; best = d; }
            }
            return best;
        }
        Plan BigDrillPlan(string name, OreType t) => new Plan { name = name, kinds = new[] { BKind.BigDrill, BKind.Inserter, BKind.Chest }, ok = () => Tech.Unlocked[(int)BKind.BigDrill] && BigVein(t) != null, skip = () => BigVein(t) == null, act = () => BigDrillAct(t) };
        IEnumerator BigDrillAct(OreType t)
        {
            var d = BigVein(t); if (d == null) { Note("no free big " + t + " vein"); yield break; }
            var c = ChestTiles(d);
            yield return Place(BKind.BigDrill, d.origin, 0);
            yield return Place(BKind.Inserter, c[0], c[2].x);
            yield return Place(BKind.Chest, c[1], 0);
            if (Grid.At(c[1]) is Chest ch) craftChests.Add(ch);
        }
        IEnumerator ExtraDrillAct(OreType t) { var d = VeinFor(t, false); if (d == null) { Note("no free vein for an extra " + t + " drill"); yield break; } yield return ChestDrill(d); }

        // R1c assembler lines, hung off the engine's output chest C at (x,(B - 1)); s = +1 or -1 is the side the circuit line takes.
        //  gear:    C -> ins (x,(B - 2)) -> gear asm (x,(B - 3)) -> belt (x,(B - 4)) -> ins (x,(B - 5)) -> gear chest (x,(B - 6))
        //  circuit: C -> bar-filtered ins (x+s,(B - 1)) -> belts (x+2s,-17..-20) -> ins (x+2s,(B - 5)) -> circuit asm (x+2s,(B - 6))
        //           gear chest -> ins (x+s,(B - 6)) -> circuit asm;  circuit asm -> belt (x+2s,(B - 7)) -> ins (x+2s,(B - 8)) -> chest (x+2s,(B - 9))
        Assembler gearAsm; int asmSide;
        bool FreeAll(int x, int y0, int y1) { for (int y = y0; y >= y1; y--) if (!Grid.Free(new Vector2Int(x, y))) return false; return true; }
        bool CircuitRoom(int x, int s) => s != 0 && FreeAll(x + s, (B - 1), (B - 1)) && FreeAll(x + s, (B - 6), (B - 6)) && FreeAll(x + 2 * s, (B - 1), (B - 9));
        int? AsmLayout(bool circuit = false)
        {
            if (!Building.Live(outChest)) return null;
            int x = outChest.origin.x;
            if (circuit) return CircuitRoom(x, asmSide) ? asmSide : (int?)null;
            if (!FreeAll(x, (B - 2), (B - 6))) return null;
            foreach (int s in new[] { 1, -1 }) if (CircuitRoom(x, s)) return s;
            return 0; // the gear line fits; the circuit line will not
        }
        IEnumerator PlaceBelt(Vector2Int t, int dir) { if (GameState.Stock[(int)BKind.Belt] <= 0) { Cmds.CraftAdd(Craft.For(BKind.Belt)); yield return WaitCraft(); } yield return Place(BKind.Belt, t, dir); }
        IEnumerator GearLine()
        {
            var s = AsmLayout(); if (s == null) { Note("no room for the gear line"); yield break; }
            asmSide = s.Value;
            int x = outChest.origin.x;
            yield return Place(BKind.Inserter, new Vector2Int(x, (B - 2)), 2);
            yield return Place(BKind.Assembler, new Vector2Int(x, (B - 3)), 2);
            gearAsm = Grid.At(new Vector2Int(x, (B - 3))) as Assembler;
            if (Building.Live(gearAsm)) yield return Act(new Cmd { kind = CmdKind.SetRecipe, id = gearAsm.id, a = 0 });
            yield return PlaceBelt(new Vector2Int(x, (B - 4)), 2);
            yield return Place(BKind.Inserter, new Vector2Int(x, (B - 5)), 2);
            yield return Place(BKind.Chest, new Vector2Int(x, (B - 6)), 0);
            if (Grid.At(new Vector2Int(x, (B - 6))) is Chest c) craftChests.Add(c);
        }
        IEnumerator CircuitLine()
        {
            var so = AsmLayout(true); if (so == null) { Note("no room for the circuit line"); yield break; }
            int s = so.Value, x = outChest.origin.x, cx = x + 2 * s, toward = s > 0 ? 1 : 3;
            yield return Place(BKind.Inserter, new Vector2Int(x + s, (B - 1)), toward);
            if (Grid.At(new Vector2Int(x + s, (B - 1))) is Inserter fi)
            {
                Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = fi.id, a = (int)OreType.IronBar, b = 1 });
                yield return Act(new Cmd { kind = CmdKind.SetFilter, id = fi.id, a = (int)OreType.CopperBar, b = 1 });
            }
            for (int y = (B - 1); y >= (B - 4); y--) yield return PlaceBelt(new Vector2Int(cx, y), 2);
            yield return Place(BKind.Inserter, new Vector2Int(cx, (B - 5)), 2);
            yield return Place(BKind.Assembler, new Vector2Int(cx, (B - 6)), 2);
            if (Grid.At(new Vector2Int(cx, (B - 6))) is Assembler a) yield return Act(new Cmd { kind = CmdKind.SetRecipe, id = a.id, a = 1 });
            yield return Place(BKind.Inserter, new Vector2Int(x + s, (B - 6)), toward);
            yield return PlaceBelt(new Vector2Int(cx, (B - 7)), 2);
            yield return Place(BKind.Inserter, new Vector2Int(cx, (B - 8)), 2);
            yield return Place(BKind.Chest, new Vector2Int(cx, (B - 9)), 0);
            if (Grid.At(new Vector2Int(cx, (B - 9))) is Chest c) craftChests.Add(c);
        }

        // Rebuild co-op days +1/+2: the bot is a client. It sends commands like a player and waits for the sim to apply them.
        IEnumerator Act(Cmd c) { Cmds.Send(c); yield return WaitCmds(); }
        IEnumerator WaitCmds() { float w = 0; while (Cmds.Pending > 0 && w < 2f) { w += Time.unscaledDeltaTime; yield return null; } }

        IEnumerator Place(BKind k, Vector2Int tile, int dir)
        {
            if (GameState.Stock[(int)k] <= 0) { Note($"no {k} in stock to place"); placeFails++; yield break; }
            yield return WalkTo(Grid.ToWorld(tile), 5f);
            var b = Builder.I;
            if (!Fight.On) IsoCamera.Mode = ViewMode.Build; // part 2: building only in the Build view
            b.sel = k; b.dir = dir; b.on = true;
            // day 9: catch the sim's answer to our place, so a failure always says why (the Lead, 12-03: run 16-21 logged none)
            string why = null; bool sent = false;
            System.Action<Cmd, CmdResult> on = (c, r) => { if (c.kind == CmdKind.Place && c.tile == tile) { sent = true; why = r.Ok ? null : (string.IsNullOrEmpty(r.why) ? "refused (no reason given)" : r.why); } };
            Cmds.OnResult += on;
            In.FakeMouseWorld = Grid.ToWorld(tile);
            yield return null;
            In.FakeClick();
            yield return null; yield return null;
            In.FakeLeft = false;
            yield return null;
            int pend = Cmds.Pending;
            yield return WaitCmds();
            Cmds.OnResult -= on;
            b.on = false; In.FakeMouseWorld = null;
            var at = Grid.At(tile);
            if (at == null || at.kind != k)
            {
                placeFails++;
                string reason = why ?? (sent ? "placed, then gone before the check (" + (at == null ? "empty" : at.kind.ToString()) + " there now)"
                    : Cmds.Pending > 0 ? $"no result after 2 s ({Cmds.Pending} commands still pending)"
                    : $"no place command was sent (builder: '{b.Status}', {pend} pending at the click, tile {(at == null ? (Grid.Free(tile) ? "free" : "a deposit") : at.kind.ToString())})");
                Note($"place {k} at {tile} failed: {reason}");
            }
        }

        // ---------------- crafting ----------------
        bool CraftSomething()
        {
            if (Craft.Queue.Count > 0) return false;
            // v8: a ready build plan comes before the next research (else research can eat the iron forever)
            var k0 = NeededKind();
            // Lead 12-05 (research >= 3 by 20 min, no cost changes): while a lab waits on keys they come before the next build
            if (Knobs.GetI("bot_keys_first", 1) == 1 && LabsLow() && CraftKey()) return true;
            if (k0.HasValue && Craft.CanMake(Craft.For(k0.Value))) { Cmds.CraftAdd(Craft.For(k0.Value)); Status = "crafting " + k0.Value; return true; }
            if (k0.HasValue && !RawOnly(Craft.For(k0.Value)) && !LabsLow()) return false; // save the bars for the build (unless the labs sit empty); Gather() fetches what it needs
            // a raw-ore build (drill, inserter, chest, belt) doesn't share inputs with research (gears, bars): research crafts on meanwhile
            // phase 2: research keys (plugs, cams), a batch at a time; the labs take them, never the pockets
            if (CraftKey()) return true;
            var k = NeededKind();
            if (k.HasValue && Craft.CanMake(Craft.For(k.Value))) { Cmds.CraftAdd(Craft.For(k.Value)); Status = "crafting " + k.Value; return true; }
            return false;
        }
        bool CraftKey()
        {
            foreach (var t in Lab.Packs)
            {
                if (En.CountOf(t) >= KeysWanted(t)) continue;
                var r = Craft.ForItem(t);
                if (r == null || !r.On) continue;
                if (Craft.CanMake(r)) { Cmds.CraftAdd(r); Status = "crafting " + r.name + " for research"; return true; }
            }
            return false;
        }
        static bool RawOnly(Craft.Recipe r) { if (r == null) return false; foreach (var t in r.ins) if (!Ore.Raw(t) && t != OreType.Coal) return false; return true; }
        // stage 2+: the drill chests keep the engine ready all the time, so the bot burned back to back and never built (bot25 stalled
        // at "third iron drill" from 16.7 min). A build that can be crafted or placed now goes first, up to bot_build_first_s per idle spell.
        float idleSince = -1f;
        bool BuildFirst()
        {
            if (E.State != EngineState.Idle) { idleSince = -1f; return false; }
            if (idleSince < 0f) idleSince = Time.time;
            if (Time.time - idleSince > Knobs.Get("bot_build_first_s", 30f)) return false;
            var k = NeededKind();
            if (k.HasValue) return Craft.CanMake(Craft.For(k.Value)) || RawOnly(Craft.For(k.Value)); // a raw-ore build: mine its ore before the next burn (07-31: 3 copper never mined in 25 min)
            var ps = Plans(); if (!HeatReady) return false;
            int ci = CurPlan(); if (ci < 0) return false;
            var p = ps[ci];
            foreach (var kk in p.kinds) if (GameState.Stock[(int)kk] <= 0) return false;
            return true;
        }
        // day 11: the craft is a command, so the queue fills on the next sim step: wait for it to apply first
        IEnumerator WaitCraft() { yield return WaitCmds(); float t = 0; while (Craft.Queue.Count > 0 && t < 60f) { t += Time.deltaTime; yield return null; } }

        // ---------------- gathering ----------------
        IEnumerator Gather()
        {
            // engine coal, when no line brings it
            int coalGoal = coalLine ? 0 : GameState.Capacity - E.Count - En.CountOf(OreType.Coal);
            // 07-31: a full coal top-up after every burn meant the next burn was always ready before Gather got past coal, so the
            // fifth drill's 3 copper was never mined (25 min stuck). While a build is short of ore, coal only goes to the burn minimum.
            bool buildShort = want[(int)OreType.Iron] > En.CountOf(OreType.Iron) || want[(int)OreType.Copper] > En.CountOf(OreType.Copper);
            if (buildShort && !coalLine) coalGoal = Mathf.Max(6, Mathf.RoundToInt(GameState.Capacity * 0.75f)) - E.Count - En.CountOf(OreType.Coal);
            // chests first: they hold ore the drills mined
            // ...unless an ore we want is short and the chest holds none of it (bot25 05-53: iron chests refilled faster than they emptied, copper was never mined, research sat at belts)
            int feShort = want[(int)OreType.Iron] + wantFeed[(int)OreType.Iron] - En.CountOf(OreType.Iron), cuShort = want[(int)OreType.Copper] + wantFeed[(int)OreType.Copper] - En.CountOf(OreType.Copper);
            // 07-16: a chest that holds the short ore first (the free copper veins in the heat were all drilled; copper only came from chests)
            foreach (var c in craftChests)
                if (Building.Live(c) && c.items.Count >= 4 && (cuShort > 0 && c.items.Contains(OreType.Copper) || feShort > 0 && c.items.Contains(OreType.Iron))) { Status = "emptying a drill chest (short ore)"; yield return TakeAll(c); yield return LoadEngineIfNear(); yield break; }
            foreach (var c in craftChests)
                if (Building.Live(c) && c.items.Count >= 8 && (c.items.Count >= 300 || (feShort <= 0 || c.items.Contains(OreType.Iron)) && (cuShort <= 0 || c.items.Contains(OreType.Copper)) || feShort <= 0 && cuShort <= 0)) { Status = "emptying a drill chest"; yield return TakeAll(c); yield return LoadEngineIfNear(); yield break; }
            if (FullestOut() is Chest fo && fo.items.Count >= 10) { Status = "taking bars from the output chest"; yield return TakeAll(fo); yield break; }
            // Systems 12-02: a 1000-ore carry means the hopper is the bottleneck, not mining. Load what we carry before mining more.
            if (Open && E.ForgeIn < GameState.Hopper && Time.time >= feedBlockT && (CuLoadReady() || CarriedRawForEngine() >= 12)) { yield return LoadEngine(true); yield break; }
            OreType pick; int n;
            if (coalGoal > 0) { pick = OreType.Coal; n = Mathf.Min(coalGoal, 12); }
            else
            {
                // the build's and hand-craft ore first, the hopper feed after (06-33: mining for the feed first delayed the first build from 2.2 to 10.9 min)
                int fe = want[(int)OreType.Iron] - En.CountOf(OreType.Iron), cu = want[(int)OreType.Copper] - En.CountOf(OreType.Copper);
                if (fe <= 0 && cu <= 0) { fe = feShort; cu = cuShort; }
                if (fe > 0 || cu > 0) { pick = fe >= cu ? OreType.Iron : OreType.Copper; n = Mathf.Clamp(Mathf.Max(fe, cu), 4, 12); }
                else
                {
                    // nothing needed: fill the hopper, or load what we carry
                    if ((Continuous || E.State == EngineState.Idle) && (En.CountOf(OreType.Coal) > 0 || Surplus(OreType.Iron) + Surplus(OreType.Copper) > 0) && E.ForgeIn < GameState.Hopper) { yield return LoadEngine(); yield break; }
                    if (E.ForgeIn + Surplus(OreType.Iron) + Surplus(OreType.Copper) < GameState.Hopper && !oreLine) { pick = (Time.frameCount / 7) % 2 == 0 ? OreType.Iron : OreType.Copper; n = 8; }
                    else { pick = OreType.Coal; n = 6; }
                }
            }
            Status = $"mining {n} {pick}";
            yield return Mine(pick, n);
        }

        IEnumerator Mine(OreType t, int n)
        {
            Deposit dep = null; float bd = float.MaxValue;
            foreach (var d in Deposit.All) { if (d.type != t || d.drill != null || d.Frozen) continue; float v = (d.Centre - P).sqrMagnitude; if (v < bd) { bd = v; dep = d; } } // a frozen vein gives nothing: mining it looped forever
            if (dep == null) { Status = $"no free {t} vein: waiting on drills"; float w = 0; while (w < 8f) { w += Time.deltaTime; yield return null; } yield break; }
            yield return WalkTo(dep.Centre, 1.2f + (dep.size - 2) * 0.5f);
            int start = En.CountOf(t); float tm = 0;
            In.FakePress(K.Interact);
            while (En.CountOf(t) < start + n && tm < n * GameState.MineTime * 2f + 4f) { tm += Time.deltaTime; yield return null; }
            In.FakeRelease(K.Interact);
        }

        IEnumerator TakeAll(Chest c)
        {
            yield return WalkTo(c.Centre, 3f);
            // day 11: a take command (newest first, as before); the carry fills when the sim applies it
            if (Building.Live(c) && c.items.Count > 0) { Cmds.TakeOut(c.id, null, c.items.Count, Via.Hand); yield return WaitCmds(); }
            Telemetry.Log("chest_take", "item", "all", "n", En.carry.Count);
        }

        IEnumerator TakeBars()
        {
            Status = "taking bars from the engine tray";
            yield return WalkTo(ShelfSpot(), 0.4f);
            In.FakePress(K.Interact);
            float tm = 0; while (E.output.Count > 0 && tm < 20f && (Layout.TraysOn && Layout.HasShelf || !E.Running || Continuous)) { tm += Time.deltaTime; yield return null; } // plan 5: the shelf gives bars while lit too
            In.FakeRelease(K.Interact);
        }

        // Systems' A spots (Intake trays out of the outline): bars (2, o 2.5), fuel (+-9, o 2.5), ore (+-16, o 2.5), off every bot lane
        static float SpotO => -(EngineCore.Half + Knobs.Get("bot_spot_out_m", 2.5f));
        Vector3 EngineSpot() => Layout.TraysOn ? new Vector3(Knobs.Get("bot_spot_bar_x", 5f), 0, -(EngineCore.Half + Knobs.Get("bot_spot_bar_o", 3.5f))) : Layout.MouthsOn ? new Vector3(0f, 0, B - 1.2f) : new Vector3(1.5f, 0, -16.2f); // at the output mouth (old: reach ends at |z| 17.1)
        // plan 5: bars are taken at the P2 shelf; stand one tile out past the shelf's outer row, at the any zone (x 0)
        Vector3 ShelfSpot()
        {
            if (!(Layout.TraysOn && Layout.HasShelf)) return EngineSpot();
            int depth = 2; foreach (var tr in Layout.Trays) if (tr.role == "out") depth = tr.depth;
            return Grid.ToWorld(Layout.TileOf(2, 0) + Grid.Dirs[2] * depth) + Grid.ToWorld(Grid.Dirs[2]) * Knobs.Get("bot_shelf_out_m", 0f);
        }
        // where to stand to feed: one spot per input mouth on the south side (M1's two mouths share the output spot)
        List<Vector3> FeedSpots()
        {
            var l = new List<Vector3>();
            if (!Layout.MouthsOn) { l.Add(EngineSpot()); return l; }
            foreach (var m in Layout.List)
            {
                if (!m.open || m.role == Layout.Role.Out) continue;
                if (Layout.TraysOn)
                {
                    float sx = Mathf.Sign(Layout.TileOf(2, m.offset).x);
                    var a = new Vector3(sx * (m.role == Layout.Role.Fuel ? Knobs.Get("bot_spot_fuel_x", 9f) : Knobs.Get("bot_spot_ore_x", 16f)), 0, SpotO);
                    if (!l.Contains(a)) l.Add(a);
                    continue;
                }
                var w = Grid.ToWorld(Layout.TileOf(2, m.offset)) + new Vector3(0, 0, -1.2f);
                if ((w - EngineSpot()).sqrMagnitude < 6f) w = EngineSpot();
                if (!l.Contains(w)) l.Add(w);
            }
            return l;
        }

        // integrity 0: carry the mend parts (gears, circuits, lenses) to the engine and hand-feed them all; the next ship mends it
        float mendBlockT; bool testDark;
        // warm ring proof for PC1 (Lead 12-06): bot_cold_at_min > 0 puts the fire out at that minute (bot_cold_dry 1: chamber emptied too),
        // the bot then stands still until the full freeze has held bot_cold_hold_s, and jump-starts from zero (8 hand-mined coal + crank).
        // Every COLD, zero and thaw is noted in the run log with the ring radius, whether or not the test is on.
        int coldTest; float zeroT = -1f; bool noteCold, noteZero; float noteR = -99f;
        void ColdTest()
        {
            if (!Continuous || !E) return;
            if (coldTest == 0 && Knobs.Get("bot_cold_at_min", 0f) > 0f && GT >= Knobs.Get("bot_cold_at_min", 0f) * 60f && E.Running)
            { coldTest = 1; E.TestGoCold(Knobs.GetI("bot_cold_dry", 1) != 0); Note($"TEST: fire out at {GT / 60f:0.0} min (bot_cold_at_min), the bot waits for the full freeze"); }
            if (coldTest == 1 && Power.Frozen)
            {
                if (zeroT < 0f) zeroT = GT;
                if (GT - zeroT >= Knobs.Get("bot_cold_hold_s", 5f)) { coldTest = 2; Note($"TEST: full freeze held {GT - zeroT:0} s, jump start from zero"); }
            }
            bool c = Power.FireOut && E.EverLit, z = Power.Frozen;
            if (c != noteCold) { noteCold = c; Note(c ? $"COLD: the fire is out, ring {Power.WarmR:0} m" : $"COLD over: ring {Power.WarmR:0} m"); }
            if (z != noteZero) { noteZero = z; Note(z ? "FULL FREEZE: the ring is at zero" : $"THAW: the ring is back ({Power.WarmR:0} m)"); }
            if (c && Mathf.Abs(Power.WarmR - noteR) >= 10f) { noteR = Power.WarmR; Note($"ring {Power.WarmR:0} m, hp {Players.Get(0).hp:0}"); }
        }
        // from zero the crank needs ignite_min_load coal in the chamber: hand-mine what's missing and load it
        IEnumerator ZeroCoal()
        {
            int need = E.ZeroNeed - En.CountOf(OreType.Coal);
            if (need > 0) { Status = "hand-mining coal for a jump start"; yield return Mine(OreType.Coal, need); }
            yield return LoadEngine();
            Note($"ZERO: chamber {E.Count} coal, need {E.ZeroNeed} more");
        }
        static bool Mends(OreType t) => Ore.Mend(t) > 0f;
        int MendCarried() { int n = 0; foreach (var t in En.carry) if (Mends(t)) n++; return n; }
        int MendInChests() { int n = 0; foreach (var c in Chest.All) if (Building.Live(c)) foreach (var t in c.items) if (Mends(t)) n++; return n; }
        IEnumerator MendDark()
        {
            Status = "mending the dark engine";
            if (MendCarried() == 0) { Chest best = null; int bn = 0; foreach (var c in Chest.All) { if (!Building.Live(c)) continue; int n = 0; foreach (var t in c.items) if (Mends(t)) n++; if (n > bn) { bn = n; best = c; } } if (Building.Live(best)) yield return TakeAll(best); }
            int put = 0;
            foreach (var spot in FeedSpots())
            {
                yield return WalkTo(spot, 0.4f);
                for (int j = En.carry.Count - 1; j >= 0; j--) if (Mends(En.carry[j])) PlanPut(En.carry[j]);
                int before = En.carry.Count; yield return SendPuts(); put += before - En.carry.Count;
                if (MendCarried() == 0) break;
            }
            Note($"MEND (dark): fed {put} parts at integrity {GameState.Integrity:0}");
            if (put == 0) mendBlockT = Time.time + 20f; // couldn't feed: don't loop on it
            else mendBlockT = Time.time + 5f;
        }

        // ---- day 11: the bot's hand feed as commands ----
        // A feed is planned item by item against the counts as they will be once the planned puts land (pend), then sent as Put
        // commands in that order; the sim checks each again when it applies them (next step). What landed is the carry's drop.
        readonly int[] pend = new int[System.Enum.GetValues(typeof(OreType)).Length];
        readonly List<OreType> planned = new List<OreType>();
        int Have(OreType t) => En.CountOf(t) - pend[(int)t]; // pend is all 0 outside a feed, so this is the plain count there
        int ForgeInP => E.ForgeIn + pend[(int)OreType.Iron] + pend[(int)OreType.Copper] + pend[(int)OreType.Aurite];
        int ForgeInOfP(OreType t) => E.ForgeInOf(t) + (Ore.Raw(t) ? pend[(int)t] : 0);
        // would the engine take one more t after the planned ones (same rules as EngineCore.HandAccepts, with the planned counts)
        bool WillTake(OreType t)
        {
            if (!E.HandAccepts(t)) return false;
            if (t == OreType.Coal) return (E.Running && !Continuous) || E.Count + pend[(int)t] < GameState.Capacity;
            if (Ore.Raw(t)) return ForgeInP < GameState.Hopper;
            return true;
        }
        bool PlanPut(OreType t) { if (Have(t) <= 0 || !WillTake(t)) return false; pend[(int)t]++; planned.Add(t); return true; }
        // send the plan (a run of the same ore is one command) and wait for the sim
        IEnumerator SendPuts()
        {
            for (int i = 0; i < planned.Count; )
            {
                int k = i; while (k < planned.Count && planned[k] == planned[i]) k++;
                Cmds.Put(E.id, planned[i], k - i, Via.Hand); i = k;
            }
            bool any = planned.Count > 0;
            planned.Clear();
            if (any) yield return WaitCmds();
            System.Array.Clear(pend, 0, pend.Length); // after the wait: the carry has dropped by then
        }

        IEnumerator LoadEngineIfNear() { if (Mathf.Abs(P.z) < EngineCore.Half + 6.5f && (Continuous || E.State == EngineState.Idle)) yield return LoadEngine(); }
        IEnumerator LoadEngine(bool feedFirst = false)
        {
            Status = "loading the engine (window put)";
            int put = 0, give = feedFirst ? CarriedRawForEngine() : 0;
            foreach (var spot in FeedSpots())
            {
            yield return WalkTo(spot, 0.4f);
            Want();
            // day 11: the puts are planned against the counts as they will be (pend) and sent as commands after the loop
            var used = new bool[En.carry.Count];
            for (int pass = 0; pass < 2; pass++)
            for (int cuFirst = 0; cuFirst < 2; cuFirst++)
            for (int j = En.carry.Count - 1; j >= 0; j--)
            {
                if (used[j]) continue;
                var t = En.carry[j];
                if (pass == 0 && (cuFirst == 0) != (t == OreType.Copper)) continue;
                if (pass == 0 && !(Ore.Raw(t) && wantFeed[(int)t] > 0)) continue;
                bool raw = t == OreType.Iron || t == OreType.Copper;
                if (cuHungry && t == OreType.Copper)
                {
                    // copper first, up to half the hopper, from anything not held for the next building
                    if (ForgeInOfP(OreType.Copper) < CuHalf && Have(t) > holdBuild[(int)t] && PlanPut(t)) { used[j] = true; give--; }
                    continue;
                }
                if (cuHungry && t == OreType.Iron && ForgeInP >= GameState.Hopper - Mathf.Max(0, CuHalf - ForgeInOfP(OreType.Copper)) && CarriedCuForEngine() > 0) continue; // keep room for the copper we carry (a hard iron cap at half cost early burns ore: drills 19.3 vs 17.7 min, 09-12)
                bool forced = feedFirst && raw && give > 0 && Have(t) > holdBuild[(int)t];
                bool ok = t == OreType.Coal || ((raw || t == OreType.Aurite) && Surplus(t) > 0) || forced || (raw && Power.Shape == 2 && !E.EverLit); // radial heat: the first fire takes any ore (nothing builds before it)
                if (ok && PlanPut(t)) { used[j] = true; if (raw) give--; }
            }
            int before = En.carry.Count; yield return SendPuts(); put += before - En.carry.Count;
            }
            if (put > 0) Telemetry.Log("window_put", "item", "bot", "n", put, "into", "Engine");
            if (feedFirst && put == 0) feedBlockT = Time.time + 10f; // the hopper took nothing: don't loop on it
        }

        // ---------------- spills ----------------
        public int pileTrips;
        IEnumerator GatherSpill()
        {
            Spill best = null; float bd = float.MaxValue;
            foreach (var q in Spill.All) { if (!q) continue; float d = (q.transform.position - P).sqrMagnitude; if (d < bd) { bd = d; best = q; } }
            if (best == null) { Spill.All.RemoveAll(q => !q); yield break; }
            Status = "gathering a spill"; pileTrips++;
            yield return WalkTo(best.transform.position, 1.0f);
            In.FakePress(K.Interact);
            float t = 0; while (best && t < 8f) { t += Time.deltaTime; yield return null; }
            In.FakeRelease(K.Interact);
            if (best) { Note("could not gather a spill; it stays"); Spill.All.Remove(best); }
        }

        // ---------------- the burn ----------------
        float Gauss() { float u1 = 1f - Random.value, u2 = Random.value; return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Sin(2f * Mathf.PI * u2); }

        public int stuckPresses;
        // Office brief 8: the room left to the hidden limit, as the honest gauge shows it (Closeness), is under the worst red step
        // (an over-rev: RedPushHi x 2.6 = 13 heat). A rev from below the red can't melt: its red part is capped at 13, and the
        // limit is at least red start + grace (16).
        bool TooHotToRev()
        {
            if (!E.InRed || E.Closeness <= 0.001f) return false;
            float room = (E.Heat - E.RedStart) * (1f / E.Closeness - 1f);
            return room < Tune.RedPushHi * Tune.ShiftHeat[3];
        }
        // ---- the continuous smelter (spec v02): the engine stays lit; the bot tends it ----
        static bool Continuous => EngineCore.Continuous;
        bool Open => Continuous || (E.State == EngineState.Idle && !E.Running); // the old engine took feed only between burns
        // 12-06 (Lead job 4, bot meltdown at 1.0 min): don't start a rev whose miss would fill the stress meter at this heat
        // (a short shift at heat 92.7 added 72.7 on top of 27.6). Bot-only; knob bot_miss_guard 0 turns it off.
        bool MissWouldMelt() => Knobs.GetI("bot_miss_guard", 1) != 0 && E.Stress + E.StressFor(0, E.Heat) >= 100f - 1e-3f;
        bool EngBusy => Continuous ? Engineer.Seated || E.NeedsCrank : E.Running || E.State != EngineState.Idle;
        int cranks, crankTaps; float crankSecs, coalTopT;
        bool TendReady()
        {
            if (E.NeedsCrank) return true;
            if (!E.Running) return E.State == EngineState.Idle && ReadyToBurn() && !BuildFirst(); // the first light
            if (E.RevBlocked) return false;
            if (Power.NeedShip && E.Count >= Knobs.GetI("bot_cold_ship_coal", 4)) return true; // warm ring: after a COLD the ring waits for a ship, so ship first
            bool due = E.Stage == SmeltStage.Base || (E.Stage == SmeltStage.Bonus && E.StageLeft < Knobs.Get("bot_reship_s", 25f));
            return due && E.Count + En.CountOf(OreType.Coal) >= Knobs.GetI("bot_charge_coal", 6) && E.ForgeIn + Surplus(OreType.Iron) + Surplus(OreType.Copper) >= 6;
        }
        IEnumerator Tend()
        {
            LeaveFight();
            if (E.NeedsCrank) { if (E.ZeroNeed > 0) yield return ZeroCoal(); if (E.ZeroNeed == 0) yield return CrankIt(); yield break; }
            yield return LoadEngine(HopperLow() || Continuous);
            yield return ToDeck();
            if (!E.Running)
            {
                if (!E.CanIgnite) yield break;
                Status = "lighting the engine";
                In.FakePress(K.Ignite);
                float tl = 0; while (!E.Running && tl < 3f) { tl += Time.deltaTime; yield return null; }
                In.FakeRelease(K.Ignite);
                if (!E.Running) { Note("ignite failed"); yield break; }
                yield return null; yield return null;
            }
            yield return Charge();
        }
        // A2: tap F at the lever ~3 a second (no chuff timing) until it catches
        IEnumerator CrankIt()
        {
            Status = "cranking the cold engine";
            yield return ToDeck();
            float t0 = Time.time, nextTap = 0f; int taps = 0;
            while (E.NeedsCrank && Time.time - t0 < Knobs.Get("bot_crank_give_up_s", 90f))
            {
                if (En.Dead || Fight.Telling || Fight.RaidLive) break;
                if (Time.time >= nextTap) { In.FakeTap(K.Ignite); taps++; nextTap = Time.time + Random.Range(0.3f, 0.4f); }
                yield return null;
            }
            bool caught = !E.NeedsCrank && E.Running;
            if (caught) { cranks++; crankTaps += taps; crankSecs += Time.time - t0; }
            Note($"CRANK: {(caught ? "caught" : "stopped")} after {taps} taps, {Time.time - t0:0} s (integrity {GameState.Integrity:0}, at the lever {Layout.AtLever(P)}, spin {E.Crank.Spin:0.00}, zero {Power.Frozen})");
        }
        // step in, rev to a target heat (the bet), hold F to ship; the ship steps us out
        IEnumerator Charge()
        {
            if (!E.Running || E.RevBlocked) yield break;
            Status = "charging the engine";
            if (!Engineer.Seated) { In.FakeTap(K.Ignite); yield return null; yield return null; }
            if (!Engineer.Seated) { Note("could not step in"); yield break; }
            burns++;
            float targetH = Random.Range(Knobs.Get("bot_ship_heat_lo", 90f), Knobs.Get("bot_ship_heat_hi", 100f));
            float stressStop = Knobs.Get("bot_stress_stop", 0.45f); // a player reads the tells (steam, rattle), not a number
            int melts = GameState.Meltdowns, ships0 = E.SmeltShips;
            float t0 = Time.time, next = Time.time + Random.Range(0.4f, 1f), target = 0f, pressT = Time.time;
            bool shipping = false; float shipH = 0f; var sh = new List<int>();
            while (Engineer.Seated && E.Running && Time.time - t0 < 45f)
            {
                if (En.Dead || GameState.Meltdowns > melts || E.SmeltShips > ships0) break;
                if (shipping) { if (Time.time - pressT > Tune.ShipHold + 1.5f) { In.FakeRelease(K.Ignite); yield return null; In.FakePress(K.Ignite); pressT = Time.time; stuckPresses++; } }
                else if (E.Revving)
                {
                    if (E.Rev >= target) { In.FakeTap(K.ShiftUp); yield return null; In.FakeRelease(K.Gas); next = Time.time + Random.Range(0.15f, 0.4f); }
                    else if (Time.time - pressT > 6f) { In.FakeRelease(K.Gas); next = Time.time + Random.Range(0.5f, 1.2f); }
                }
                else if (!E.Spooling && Time.time >= next)
                {
                    if (E.Heat >= targetH || E.EngineStress >= stressStop || MissWouldMelt() || E.Count < 1 || E.RevBlocked) { shipping = true; shipH = E.Heat; sh.AddRange(E.shifts); In.FakePress(K.Ignite); pressT = Time.time; }
                    else { target = Mathf.Clamp(E.WinCenter + Gauss() * shiftSd, 0.3f, 0.99f); In.FakePress(K.Gas); pressT = Time.time; }
                }
                yield return null;
            }
            In.FakeRelease(K.Ignite); In.FakeRelease(K.Gas);
            bool melted = GameState.Meltdowns > melts, shipped = E.SmeltShips > ships0;
            if (Engineer.Seated) { In.FakeTap(K.Esc); yield return null; }
            foreach (var x in sh) shiftCounts[x]++;
            if (melted) meltdowns++; else if (shipped) ships++;
            Note($"charge {burns}: {(melted ? "MELTDOWN (load lost)" : shipped ? $"shipped at heat {shipH:0} -> {E.StageLine}" : "no ship")}, target {targetH:0}, shifts {string.Join("", sh)}, bars {E.SmeltBars}, stage {Shift.I.shipped}/{Shift.I.quota}");
        }

        IEnumerator Burn()
        {
            yield return LoadEngine(HopperLow());
            if (!E.CanIgnite) yield break;
            LeaveFight();
            Status = "burning";
            int melts = GameState.Meltdowns, outBefore = E.output.Count + (Building.Live(outChest) ? outChest.items.Count : 0);
            yield return ToDeck();
            In.FakePress(K.Ignite);
            float tm = 0; while (!E.Running && tm < 3f) { tm += Time.deltaTime; yield return null; }
            In.FakeRelease(K.Ignite);
            if (!E.Running) { Note("ignite failed"); yield break; }
            burns++;
            float stopTell = Random.Range(0.8f, 0.93f); int maxPush = Random.Range(3, 7);
            float target = 0, next = Time.time + Random.Range(0.6f, 1.4f);
            bool shipping = false; float pressT = Time.time; bool noShip = Knobs.GetI("bot_no_ship", 0) == 1;
            while (E.Running)
            {
                // A press made while the Driver is downed is lost (Engineer.Update skips input), so re-press:
                // a lost F press used to leave the bot "burning" forever (R1c hold 0, 42 min).
                if (En && En.Dead) { pressT = Time.time; yield return null; continue; }
                if (shipping && E.State == EngineState.Burning && Time.time - pressT > Tune.ShipHold + 1.5f)
                { In.FakeRelease(K.Ignite); yield return null; In.FakePress(K.Ignite); pressT = Time.time; stuckPresses++; continue; }
                if (E.Revving)
                {
                    // Draft 1 keys: hold Q (gas), tap E to shift at the target; let go of Q to give up (Space no longer revs)
                    // Office brief 8: a rev started while the last push was still spooling can end in the red with too little room: give it up
                    if (!E.Spooling && TooHotToRev()) { In.FakeRelease(K.Gas); next = Time.time + Random.Range(0.15f, 0.4f); }
                    else if (E.Rev >= target) { In.FakeTap(K.ShiftUp); yield return null; In.FakeRelease(K.Gas); next = Time.time + Random.Range(0.15f, 0.4f); } // no pause after a shift: a quick human gap
                    else if (Time.time - pressT > 6f) { In.FakeRelease(K.Gas); next = Time.time + Random.Range(0.5f, 1.6f); }
                }
                else if (noShip) { } // R13: never rev, never feed coal, never ship: the burn runs until it flames out
                else if (E.State == EngineState.Burning && !shipping && Time.time >= next)
                {
                    bool starving = E.StarveIn < 1f + 2.3f * (1f + DraftOne.GearSlow * Mathf.Min(E.Pushes, DraftOne.Gears - 1)); // item 7: a rev now takes ~2-4 s; don't start one the fuel can't finish
                    // ...nor one whose push empties the chamber (a flameout): the next push burns its cost at the release (a push still
                    // spooling has paid already but not yet counted in Pushes) and about one item goes while it revs. Day 11 bots: with
                    // 9 coal a 4th push on the last 3 flamed out; whether 3 were left hung on push 3 beating the 7.5 s eat tick.
                    starving |= E.Count - 1 - Tune.PushCost(E.Pushes + (E.Spooling ? 1 : 0)) < 1;
                    // Office brief 8: no rev from inside the red unless the room the honest gauge shows (Closeness) fits the worst
                    // red step, an over-rev (RedPushHi x 2.6 = 13 heat). Bot 20 meltdowns were all this: a rev from ~92 heat, limit 97-106.
                    bool wantShip = E.Tell >= stopTell || E.Pushes >= maxPush || starving || TooHotToRev() || !E.CanPush;
                    if (wantShip && E.Pushes > 0 || starving) { shipping = true; In.FakePress(K.Ignite); pressT = Time.time; }
                    else if (E.CanPush) { target = Mathf.Clamp(E.WinCenter + Gauss() * shiftSd, 0.3f, 0.99f); In.FakePress(K.Gas); pressT = Time.time; }
                    else { shipping = true; In.FakePress(K.Ignite); pressT = Time.time; }
                }
                yield return null;
            }
            In.FakeRelease(K.Ignite); In.FakeRelease(K.Gas);
            foreach (var s in E.shifts) shiftCounts[s]++;
            bool melted = GameState.Meltdowns > melts;
            int forged = E.Last != null ? E.Last.forged : 0; // v7.3: bars queue to smelt; count what the batch will make
            if (melted) meltdowns++; else if (shipping) ships++; else flameouts++;
            forgedTotal += Mathf.Max(0, forged);
            Note($"burn {burns}: {(melted ? "MELTDOWN" : shipping ? "shipped" : "flamed out")} at x{(E.Last != null ? E.Last.mult : 0):0.00}, shifts {string.Join("", E.shifts)}, forged {forged} bars, stage {Shift.I.shipped}/{Shift.I.quota}");
            tm = 0; while (E.State == EngineState.Report && tm < 3f) { tm += Time.deltaTime; yield return null; }
            if (E.State == EngineState.Report) In.FakeTap(K.Overdrive);
            yield return null; yield return null;
        }

        // ---------------- fighting (v8 slice 2) ----------------
        public int defends;
        // Lead 12-05 fight rule: hunt Callers and ranged raiders first (within bot_priority_m, past the plain range), else the nearest
        public int priorityPicks, swarmTurns;
        static bool Priority(Gleaner g) => g && g.r != null && (g.r.caller || g.r.ranged);
        Gleaner Nearest(float range)
        {
            Gleaner best = null, pri = null; float bd = range * range, pr = Mathf.Max(range, Knobs.Get("bot_priority_m", 45f)), pd = pr * pr;
            foreach (var g in Gleaner.All)
            {
                if (!g) continue; var d = g.transform.position - P; d.y = 0; float sq = d.sqrMagnitude;
                if (Priority(g) && sq < pd) { pd = sq; pri = g; }
                if (sq < bd) { bd = sq; best = g; }
            }
            if (pri) { if (pri != lastPri) { lastPri = pri; priorityPicks++; } return pri; }
            return best;
        }
        Gleaner lastPri;
        // Lead 12-05: turn on Swarmlings in reach (they bite): aim at the nearest one inside bot_swarm_reach_m, backing off if it's on us.
        // Swarmlings are plain data (Swarm.Pos), so the aim key is the Swarmling's slot.
        int SwarmNear(float reach) { int n = 0; for (int i = 0; i < Swarm.Count; i++) { var d = Swarm.Pos[i] - P; d.y = 0; if (d.sqrMagnitude < reach * reach) n++; } return n; }
        int NearSwarm(float reach)
        {
            int best = -1; float bd = reach * reach;
            for (int i = 0; i < Swarm.Count; i++) { var d = Swarm.Pos[i] - P; d.y = 0; if (d.sqrMagnitude < bd) { bd = d.sqrMagnitude; best = i; } }
            return best;
        }
        bool SwarmFirst()
        {
            if (En.Dead) return false;
            int i = NearSwarm(Knobs.Get("bot_swarm_reach_m", 7f));
            if (i < 0) return false;
            if (!(aimAt is int k && k == i)) swarmTurns++;
            AimAt(i, Swarm.Pos[i], 0.3f);
            var d = Swarm.Pos[i] - P; d.y = 0;
            In.FakeMove = d.magnitude < 2.5f ? ToInput(-d.normalized) : Vector2.zero;
            return true;
        }
        // ---- Build A item 6: fight like a person, in Fight mode, with aim error ----
        // A new target takes a reaction time. The aim starts a few degrees off and settles while you track;
        // it lags a moving target and gets worse while you walk. Shots are real raycasts, so misses are misses.
        // knobs bot_react_s (delay before firing at a new target) and bot_aim_err_deg (aim jitter once settled; was 1.8): a bot that
        // misses like a person, so Siphons can reach it. The starting error is never below the settled one.
        static float AimReact => Knobs.Get("bot_react_s", 0.3f);
        static float AimErrFloor => Knobs.Get("bot_aim_err_deg", 4f);
        static float AimErrStartNow => Mathf.Max(AimErrStart, AimErrFloor);
        public const float AimErrStart = 7f, AimSettle = 0.8f, AimLag = 0.12f, AimWalkErr = 1.5f, TurnRate = 540f;
        public int shots, hits;
        object aimAt; float aimT; Vector2 aimBias; Vector3 aimLast, aimVel;

        void EnterFight() { if (!Fight.On) In.FakeTap(K.Fight); }
        void LeaveFight() { if (Fight.On) In.FakeTap(K.Fight); aimAt = null; IsoCamera.Mode = ViewMode.Build; } // part 2: holstering stays in Third; the bot goes back to Build (its B)

        // Turn toward g and fire when settled enough. Call once a frame while fighting.
        void AimAndFire(Gleaner g) { if (g) AimAt(g, g.transform.position, g.brute ? 1f : 0.6f); }
        void AimAt(object g, Vector3 gp, float up)
        {
            if (g == null || (g is Object uo && !uo) || En.Dead) return;
            float dt = Mathf.Max(Time.deltaTime, 1e-4f);
            // Lead 12-05 (Coder 2: the bot fired 90-135 shots a raid, the gun spec wants 6+ reloads): on a pack of Swarmlings it holds the
            // trigger: switching to the next one in the pack needs no new reaction, and it fires inside a wider cone (bot_pack_cone_deg)
            bool pack = g is int && aimAt is int && SwarmNear(Knobs.Get("bot_pack_m", 12f)) >= Knobs.GetI("bot_pack_n", 2);
            if (!Equals(g, aimAt)) { bool keep = pack; aimAt = g; aimLast = gp; aimVel = Vector3.zero; if (!keep) { aimT = 0; aimBias = Random.insideUnitCircle * AimErrStartNow; } }
            aimT += dt;
            aimVel = Vector3.Lerp(aimVel, (gp - aimLast) / dt, 1f - Mathf.Exp(-8f * dt)); aimLast = gp;
            float k = Mathf.Clamp01(aimT / AimSettle);
            float err = Mathf.Lerp(AimErrStartNow, AimErrFloor, k) + (In.FakeMove.HasValue && In.FakeMove.Value.sqrMagnitude > 0.01f ? AimWalkErr : 0f);
            var from = P + Vector3.up * 1.3f;
            var to = gp - aimVel * AimLag + Vector3.up * up;
            var dir = (to - from).normalized;
            // turn the view (the camera follows Fight.Yaw) at a human turn rate
            float want = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            Fight.Yaw = Mathf.MoveTowardsAngle(Fight.Yaw, want, TurnRate * dt);
            if ((!pack && aimT < AimReact) || Mathf.Abs(Mathf.DeltaAngle(Fight.Yaw, want)) > (pack ? Knobs.Get("bot_pack_cone_deg", 20f) : 8f) || Fight.Blend < 0.7f) return;
            var bias = aimBias * (1f - k);
            var jit = new Vector2(Gauss(), Gauss()) * err * 0.5f;
            var shot = Quaternion.AngleAxis(bias.x + jit.x, Vector3.up) * Quaternion.AngleAxis(bias.y + jit.y, Vector3.Cross(dir, Vector3.up).normalized) * dir;
            int r = Fight.BotFire(shot);
            if (r >= 0) shots++; hits = Fight.BotHits; // M0-3: the shot is a command; the host counts its hits
        }
        Gleaner Threat()
        {
            var g = Nearest(22f);
            if (g) return g;
            foreach (var x in Gleaner.All) if (x && x.loot.Count > 0 && (x.transform.position - P).magnitude < 30f) return x;
            return null;
        }
        IEnumerator Defend(float maxT)
        {
            defends++;
            Status = "defending";
            EnterFight();
            float t = 0;
            while (t < maxT)
            {
                if (En.Dead) { In.FakeMove = Vector2.zero; break; }
                if (SwarmFirst()) { t += Time.deltaTime; yield return null; continue; }
                var g = Threat();
                if (!g) break;
                var d = g.transform.position - P; d.y = 0;
                float m = d.magnitude;
                In.FakeMove = m > (Priority(g) ? Fight.GunRange * 0.7f : 9f) ? ToInput(d.normalized) : m < 4f ? ToInput(-d.normalized) : Vector2.zero;
                BotStrike(g);
                AimAndFire(g);
                t += Time.deltaTime;
                yield return null;
            }
            In.FakeMove = Vector2.zero;
            LeaveFight();
        }
        // Retune 4 (bot_hold_side 1): during the tell, walk to the raid side and stay in Fight there until the raid is over,
        // like a person who heard the alarm. It keeps near its spot and shoots whatever comes in range.
        public int holdTrips;
        IEnumerator HoldSide()
        {
            holdTrips++;
            int side = Fight.RaidSide;
            var spot = Fight.Out(side) * (EngineCore.Half + Knobs.Get("bot_hold_dist", 8f));
            Status = "holding the " + Fight.SideName(side) + " side";
            if (!En.Dead) yield return WalkTo(spot, 2f);
            EnterFight();
            float t = 0;
            while ((Fight.Telling || Fight.RaidLive || Threat() != null) && t < 300f)
            {
                if (En.Dead) { In.FakeMove = Vector2.zero; t += Time.deltaTime; yield return null; continue; }
                if (SwarmFirst()) { t += Time.deltaTime; yield return null; continue; }
                var g = Nearest(30f);
                if (g)
                {
                    var d = g.transform.position - P; d.y = 0; var home = spot - P; home.y = 0;
                    bool hunt = Priority(g) && d.magnitude > Fight.GunRange * 0.7f && home.magnitude < Knobs.Get("bot_hunt_leash_m", 30f);
                    In.FakeMove = d.magnitude < 4f ? ToInput(-d.normalized) : hunt ? ToInput(d.normalized) : home.magnitude > 8f ? ToInput(home.normalized) : Vector2.zero;
                    BotStrike(g); AimAndFire(g);
                }
                else { var home = spot - P; home.y = 0; In.FakeMove = home.magnitude > 2f ? ToInput(home.normalized) : Vector2.zero; }
                t += Time.deltaTime;
                yield return null;
            }
            In.FakeMove = Vector2.zero;
            LeaveFight();
        }

        // v8.1: call a stored strike on a pack of 3 or more, with a human-ish spread of shifts
        // Build A item 4: strokes are precious. Save them for a Knocker, or a big pack when both are stored and no nest is up.
        void BotStrike(Gleaner g)
        {
            if (StrikeCall.Stored.Count == 0 || strikeCool > Time.time || StrikeCall.FloorLeft > 0) return;
            int near = 0; var c = g.transform.position;
            foreach (var x in Gleaner.All) if (x) { var d = x.transform.position - c; d.y = 0; if (d.magnitude <= 5f) near++; }
            bool spare = !Nest.I && StrikeCall.Stored.Count >= StrikeCall.Cap;
            if (!g.brute && !(spare && near >= 5)) return;
            if (StrikeCall.Call(c, BotGrade())) strikeCool = Time.time + 4f;
        }
        static int BotGrade() { float r = Random.value; return r < 0.15f ? 0 : r < 0.5f ? 1 : r < 0.9f ? 2 : 3; }

        // Build A item 7: go and look at a new nest (that unlocks the stroke); attack it with 2 strokes and the gun.
        float nestGiveUpUntil; public int nestTrips;
        bool NestReady()
        {
            var n = Nest.I;
            if (!n || Fight.T < nestGiveUpUntil || EngBusy || Fight.RaidLive || Fight.Breaching) return false;
            foreach (var g in Gleaner.All) if (g && !g.guardAt.HasValue) return false;
            if (Nest.FirstSeenAt < 0) return true;                                  // go and look
            return StrikeCall.Stored.Count >= StrikeCall.Cap || (StrikeCall.Stored.Count >= 1 && Fight.T - Nest.FirstSeenAt > 900f);
        }
        IEnumerator NestTrip()
        {
            var n = Nest.I; nestTrips++;
            bool look = Nest.FirstSeenAt < 0;
            Status = look ? "going to look at the nest" : "attacking the nest";
            Note(look ? "NEST: going to look" : $"NEST: attacking with {StrikeCall.Stored.Count} strokes, nest hp {n.hp:0}");
            var np = n.transform.position; var d0 = np - P; d0.y = 0;
            var stand = np - d0.normalized * (look ? Mathf.Max(5f, Knobs.Get("nest_spot_m", 20f) - 5f) : 13f);
            yield return WalkTo(stand, 2f);
            if (look || !Nest.I) { nestGiveUpUntil = Fight.T + 20f; yield break; }
            EnterFight();
            float t = 0, give = 180f;
            while (t < give && Nest.I && !En.Dead)
            {
                if (SwarmFirst()) { t += Time.deltaTime; yield return null; continue; }
                var g = Nearest(11f);
                if (g) { BotStrike(g); AimAndFire(g); var dg = g.transform.position - P; dg.y = 0; In.FakeMove = dg.magnitude < 4f ? ToInput(-dg.normalized) : Vector2.zero; }
                else
                {
                    var d = np - P; d.y = 0;
                    In.FakeMove = d.magnitude > 16f ? ToInput(d.normalized) : d.magnitude < 9f ? ToInput(-d.normalized) : Vector2.zero;
                    if (StrikeCall.Stored.Count > 0 && StrikeCall.FloorLeft <= 0 && strikeCool <= Time.time) { if (StrikeCall.Call(np, BotGrade())) strikeCool = Time.time + 2f; }
                    AimAt(Nest.I, np, 1.2f);
                }
                t += Time.deltaTime;
                yield return null;
            }
            In.FakeMove = Vector2.zero;
            LeaveFight();
            if (Nest.I) { nestGiveUpUntil = Fight.T + 300f; Note($"NEST: gave up (hp {Nest.I.hp:0}{(En.Dead ? ", downed" : "")})"); }
            else Note($"NEST: killed in {t:0}s");
        }
        float strikeCool;
        bool BreachReady()
        {
            if (!Fight.CanBreach || Fight.Attention > 70f || EngBusy) return false;
            foreach (var g in Gleaner.All) if (g) return false;
            return true;
        }
        IEnumerator DoBreach()
        {
            int side = -1;
            foreach (var s in new[] { 0, 1, 3 }) if (!Fight.Open[s]) { side = s; break; }
            if (side < 0) yield break;
            Status = "breaching " + Fight.SideName(side);
            float c = EngineCore.Half + 4f;
            // walk round the engine by its corners, then to the seal
            var seal = Fight.Out(side) * (EngineCore.Half + 1.2f);
            var corner = new Vector3(Mathf.Sign(seal.x == 0 ? P.x + 0.01f : seal.x) * c, 0, Mathf.Sign(seal.z == 0 ? P.z + 0.01f : seal.z) * c);
            var near = new Vector3(Mathf.Sign(corner.x) * c, 0, -c); // the south corner on the same side
            if (side == 0) { yield return WalkTo(new Vector3(c, 0, -c), 1.5f); yield return WalkTo(new Vector3(c, 0, c), 1.5f); }
            else { yield return WalkTo(near, 1.5f); }
            yield return WalkTo(seal, 1.0f);
            In.FakePress(K.Interact);
            float t = 0; while (!Fight.Breaching && t < 4f) { t += Time.deltaTime; yield return null; }
            In.FakeRelease(K.Interact);
            if (!Fight.Breaching) { yield return Act(new Cmd { kind = CmdKind.Breach, a = side }); if (!Fight.Breaching) { Note("could not start a breach"); yield break; } }
            int fails = Fight.BreachFails;
            t = 0;
            EnterFight();
            while (Fight.Breaching && t < 240f)
            {
                if (En.Dead) { In.FakeMove = Vector2.zero; yield return null; t += Time.deltaTime; continue; }
                if (SwarmFirst()) { t += Time.deltaTime; yield return null; continue; }
                var g = Nearest(40f);
                if (g)
                {
                    var d = g.transform.position - P; d.y = 0; float m = d.magnitude;
                    In.FakeMove = m > 10f ? ToInput(d.normalized) : m < 4f ? ToInput(-d.normalized) : Vector2.zero;
                    AimAndFire(g);
                }
                else { var d = seal + Fight.Out(side) * 3f - P; d.y = 0; In.FakeMove = d.magnitude > 2f ? ToInput(d.normalized) : Vector2.zero; }
                t += Time.deltaTime;
                yield return null;
            }
            In.FakeMove = Vector2.zero;
            LeaveFight();
            Note(Fight.Open[side] ? $"breach done: {Fight.SideName(side)} open" : Fight.BreachFails > fails ? "breach failed, will retry" : "breach still running after 240 s");
            yield return WalkTo(side == 0 ? new Vector3(c, 0, c) : near, 2f);
            if (side == 0) yield return WalkTo(new Vector3(c, 0, -c), 2f);
        }

        // ---------------- walking ----------------
        Vector2 ToInput(Vector3 dir)
        {
            float yaw = Fight.Blend > 0.5f ? Fight.Yaw : IsoCamera.I ? IsoCamera.I.Yaw : 45f; // the same rule as Engineer.Move
            var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; var r = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            return new Vector2(Vector3.Dot(dir, r), Vector3.Dot(dir, f));
        }

        // The engine is a 31 x 31 block at the origin. Walking straight at a target behind it got the bot stuck
        // (its sidestep can't round 31 m), so the walk goes round the engine's corners first when it has to.
        IEnumerator WalkTo(Vector3 target, float stop)
        {
            if (P.y > 1.5f) yield return OffDeck(); // P2: down the stair first
            foreach (var wp in RouteAroundEngine(P, target)) yield return Step(wp, 1.5f);
            yield return Step(target, stop);
        }

        // P2 deck D-in: up the nearer flight (south face, foot +-8 in the slot) to the lever, and back down to the foot of the stair.
        IEnumerator ToDeck()
        {
            if (!Layout.IgniteOnDeck || Layout.AtLever(P)) yield break;
            Status = "up to the lever";
            var lv = Layout.LeverSouth; float sx = P.x >= 0 ? 1f : -1f, zs = -(EngineCore.Half - 0.95f); // the flights' centre line (stair_o -0.95)
            Vector3 lane = new Vector3(sx * 8f, 0, -(EngineCore.Half + 2f)), foot = new Vector3(sx * 8f, 0, zs), top = new Vector3(sx * 2.3f, lv.y, zs); // y only matters to a timeout teleport (deck height up top)
            yield return WalkTo(lane, 0.5f);
            yield return LaneStep(lane, foot, 0.15f); // into the 1 m foot slot, straight
            yield return LaneStep(foot, top, 0.25f);  // up the flight on its centre line to the landing
            var front = new Vector3(lv.x, lv.y, lv.z - Knobs.Get("bot_lever_front_m", 1.1f));
            yield return LaneStep(top, front, 0.4f); // in front of the box (it faces out, south = -z)
            // PC1 12-06: a stuck-walk teleport on the stairs lands at ground height, under the deck, where AtLever (deck height) refuses
            // every F tap (3 cranks of 90 s did nothing). Bot only: if the stairs failed, stand it on the deck in front of the lever.
            if (!Layout.AtLever(P))
            {
                var cc = En.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
                En.transform.position = new Vector3(lv.x, lv.y + 0.1f, lv.z - Knobs.Get("bot_lever_front_m", 1.1f)); if (cc) cc.enabled = true;
                teleports++; Note($"not at the lever after the stairs (y {P.y:0.0}), placed on the deck");
            }
        }
        IEnumerator OffDeck()
        {
            float sx = P.x >= 0 ? 1f : -1f, zs = -(EngineCore.Half - 0.95f);
            Vector3 top = new Vector3(sx * 2.3f, Layout.LeverSouth.y, zs), foot = new Vector3(sx * 8f, 0, zs), lane = new Vector3(sx * 8f, 0, -(EngineCore.Half + 2f));
            var at = P; at.y = 0;
            yield return LaneStep(at, top, 0.25f);
            yield return LaneStep(top, foot, 0.15f);
            yield return LaneStep(foot, lane, 0.5f);
        }

        // The stairs (LD v08 COL_): a flight is a 1.08 m lane between rails (dist 22.01..23.09 on the south face), treads 0.25 m,
        // risers 0.195 m, and the foot is a 1 m slot in the engine. Step's free steering stalled there (bot60 runs: stuck walking to
        // (2.30, 0, -22.55), teleported): its radial stop let the bot turn in up to 0.3 m off the centre line (the walker has 0.19 m
        // either side), its 75 deg sidesteps drove into the rails, and at the bot's 4x a frame's move (0.3-0.6 m at 30-60 fps)
        // is longer than a tread, past what the controller's 0.35 m step offset climbs in one Move. So on a lane: 1x (Update),
        // steer at a point 0.8 m ahead on the line a-b (pulls back to the centre), no sidesteps, done when past b along the line.
        bool onLane;
        IEnumerator LaneStep(Vector3 a, Vector3 b, float stop)
        {
            onLane = true; Time.timeScale = 1f;
            var ab = b - a; ab.y = 0; float len = ab.magnitude; var u = len > 1e-3f ? ab / len : Vector3.zero;
            float started = Time.time, lastCheck = Time.time, lastAlong = float.MinValue; bool stallNoted = false;
            while (true)
            {
                if (En.Dead) { In.FakeMove = Vector2.zero; yield return null; continue; }
                var ap = P - a; ap.y = 0; float along = Vector3.Dot(ap, u);
                var d = b - P; d.y = 0;
                if (along >= len - stop || d.magnitude <= stop) break;
                var aim = a + u * Mathf.Clamp(along + 0.8f, 0f, len); var dir = aim - P; dir.y = 0;
                if (dir.sqrMagnitude < 1e-4f) dir = u;
                if (Time.time - lastCheck > 1.5f)
                {
                    if (along - lastAlong < 0.3f && !stallNoted) { stallNoted = true; Note($"stalled on the stair lane at ({P.x:0.00}, {P.y:0.00}, {P.z:0.00}) going to {b}"); }
                    lastAlong = along; lastCheck = Time.time;
                }
                if (Time.time - started > 30f)
                {
                    var cc = En.GetComponent<CharacterController>(); cc.enabled = false;
                    En.transform.position = b - u * stop * 0.8f + Vector3.up * 0.1f; cc.enabled = true;
                    teleports++; Note($"stuck walking to {b}, teleported");
                    break;
                }
                In.FakeMove = ToInput(dir.normalized);
                yield return null;
            }
            In.FakeMove = Vector2.zero; onLane = false;
        }

        public static List<Vector3> RouteAroundEngine(Vector3 from, Vector3 to)
        {
            float h = EngineCore.Half + 0.35f, k = EngineCore.Half + 3f; // block plus the walker's radius; corners well clear
            var path = new List<Vector3>();
            if (!HitsBlock(from, to, h)) return path;
            var cs = new[] { new Vector3(k, 0, k), new Vector3(-k, 0, k), new Vector3(-k, 0, -k), new Vector3(k, 0, -k) };
            float best = float.MaxValue;
            foreach (var c in cs)
            {
                if (HitsBlock(from, c, h) || HitsBlock(c, to, h)) continue;
                float len = Flat(from, c) + Flat(c, to);
                if (len < best) { best = len; path = new List<Vector3> { c }; }
            }
            if (path.Count > 0) return path;
            for (int i = 0; i < 4; i++)
                foreach (int j in new[] { (i + 1) % 4, (i + 3) % 4 })
                {
                    if (HitsBlock(from, cs[i], h) || HitsBlock(cs[j], to, h)) continue;
                    float len = Flat(from, cs[i]) + Flat(cs[i], cs[j]) + Flat(cs[j], to);
                    if (len < best) { best = len; path = new List<Vector3> { cs[i], cs[j] }; }
                }
            return path; // empty when the target is on the block itself: walk straight as before
        }

        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0; return (b - a).magnitude; }

        // Does the flat segment a-b pass through the square |x|,|z| < h? (slab test)
        static bool HitsBlock(Vector3 a, Vector3 b, float h)
        {
            if (Mathf.Abs(b.x) < h && Mathf.Abs(b.z) < h) return false; // target on the block: nothing to route round
            if (Mathf.Abs(a.x) < h && Mathf.Abs(a.z) < h) return false;
            float t0 = 0f, t1 = 1f;
            float[] p = { a.x, a.z }, d = { b.x - a.x, b.z - a.z };
            for (int i = 0; i < 2; i++)
            {
                if (Mathf.Abs(d[i]) < 1e-5f) { if (Mathf.Abs(p[i]) >= h) return false; continue; }
                float u = (-h - p[i]) / d[i], v = (h - p[i]) / d[i];
                if (u > v) { var s = u; u = v; v = s; }
                t0 = Mathf.Max(t0, u); t1 = Mathf.Min(t1, v);
                if (t0 >= t1) return false;
            }
            return true;
        }

        IEnumerator Step(Vector3 target, float stop)
        {
            float started = Time.time, lastCheck = Time.time, avoidUntil = 0; var lastP = P; int side = 1;
            while (true)
            {
                if (En.Dead) { In.FakeMove = Vector2.zero; yield return null; continue; }
                var d = target - P; d.y = 0;
                if (d.magnitude <= stop) break;
                var dir = d.normalized;
                if (Time.time - lastCheck > 0.8f)
                {
                    if ((P - lastP).magnitude < 0.5f) { avoidUntil = Time.time + 0.7f; side = -side; }
                    lastP = P; lastCheck = Time.time;
                }
                if (Time.time < avoidUntil) dir = Quaternion.Euler(0, 75f * side, 0) * dir;
                if (Time.time - started > 30f)
                {
                    var cc = En.GetComponent<CharacterController>(); cc.enabled = false;
                    En.transform.position = target - d.normalized * stop * 0.8f + Vector3.up * 0.1f; cc.enabled = true;
                    teleports++; Note($"stuck walking to {target}, teleported");
                    break;
                }
                In.FakeMove = ToInput(dir);
                yield return null;
            }
            In.FakeMove = Vector2.zero;
        }
    }
}
#endif
