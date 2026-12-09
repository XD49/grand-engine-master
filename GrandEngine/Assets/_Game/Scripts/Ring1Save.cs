using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // SAVE-1: one save. The world is kept when you sleep at the bunk (hold E in its warm spot for ring1_sleep_s) and nowhere else.
    // One slot (ring1_save.json in persistentDataPath). A new game with a slot loads it (ring1_save_load 1; 0 = start fresh):
    // the ore layout comes from the saved seed, then every building, belt item, ruin, sack, sledge, pocket and raid clock is put
    // back, and you wake at the bunk. Live raiders are never saved: you cannot sleep while one is out there.
    public static class Ring1Save
    {
        [System.Serializable] public class BuildS { public int kind, x, y, dir, side, n0, n1, n2, n3, n4, n5; public float hp, t, burn, burnLeft; public bool on, burntOut; public string name = ""; public List<int> items = new List<int>(); }
        [System.Serializable] public class BeltS { public int x, y, side, o; public float f, d; }
        [System.Serializable] public class RuinS { public int kind, x, y, dir; public string stove = ""; }
        [System.Serializable] public class PileS { public Vector3 pos; public int hook = -1; public List<int> items = new List<int>(); }
        [System.Serializable] public class SiteS { public Vector3 at, dir; public float heat, t; public int points, came; public bool called; }
        [System.Serializable] public class PatchS { public int[] amt; }
        [System.Serializable] public class Data
        {
            public List<int> gatherN = new List<int>(), gatherItems = new List<int>(); public float ration; // GATHER-1: what is left in each spot (empty: an older save), the ration's clock
            public int clips = -1; // INV-1: the clips you hold take slots, so they are saved (-1: an older save; only read under ring1_inv_slots)
            public int zero = -1; public bool bunk; public float litT = -1f, raid1T = -1f; // START-1b: raid1T = LitT when the first raid came (-1: not yet / an older save) // START-1: a zero-start world (-1: an older save = not), its bunk made, the raid clock since the first lit stove
            public bool bunkAtSet; public Vector3 bunkAt; // SET-1: where the player set the bunk down (false: an older save = the default spot)
            public int homeVisits = -1; // TUR-1: home raids (-1: an older save without it, then all its visits count)
            public int version = CurrentVersion, seed, visits, beltPaid, pileScrap, pileCoal, pileClips, endDrillOre, copperBars, ironBars, labs;
            public float playT, hp, stormNext = -1f, stormLeft, wxT = -1f; public bool endReached, plain; // WX-1: wxT = the weather clock (-1: none saved) // BASE-0b plain: the world began on plain snow (an older file has none = the engine stands)
            public List<int> stock = new List<int>(), held = new List<int>(), carry = new List<int>();
            public List<string> unlocks = new List<string>();
            public List<PatchS> patches = new List<PatchS>();
            public List<BuildS> builds = new List<BuildS>();
            public List<BeltS> belts = new List<BeltS>();
            public List<RuinS> ruins = new List<RuinS>();
            public List<PileS> drops = new List<PileS>(), sleds = new List<PileS>();
            public List<SiteS> sites = new List<SiteS>();
        }

        // SAVE-1 follow-up (Lead 12-09): the file carries its version; a file from another version is not loaded (a clear log line,
        // a fresh world), and the file is left where it is. Bump this when Data changes shape.
        public const int CurrentVersion = 1;
        public static bool Fits(Data d)
        {
            if (d == null) return false;
            if (d.version == CurrentVersion) return true;
            Debug.LogWarning($"Ring 1 save: the file is version {d.version}, this build reads version {CurrentVersion}. Starting a fresh world; the file is kept at {FilePath}");
            return false;
        }
        public static string PathForTest; // tests write elsewhere
        public static string FilePath => PathForTest ?? Path.Combine(Application.persistentDataPath, "ring1_save.json");
        public static float SleepS => Mathf.Max(0.1f, Knobs.Get("ring1_sleep_s", 2f));
        public static bool Exists => File.Exists(FilePath);
        public static bool WillLoad => Ring1.On && Knobs.Get("ring1_save_load", 1f) > 0f && Exists;
        public static bool CanSleep => Ring1Enemy.Alive == 0;
        public static bool FxOn => Ring1.On && Knobs.GetI("ring1_sleep_fx", 1) == 1; // PLAY-2: fade, line, full heal, E let go first
        public static event System.Action Slept; // PLAY-2: a sleep took (SleepFade)
        internal static void FireSlept() => Slept?.Invoke();
        public static int Saves, Loads; // tests / telemetry; FEEL-1b: Loads lets the feel layer forget what it watched (no effects for a loaded world)
        public static bool AtBed(Vector3 p) => Ring1.On && Start1.HasBunk && Ring1Hold.AtBunk(p); // START-1: no bed until the bunk is made
        public static string Hint() => CanSleep ? "Hold E: sleep (the world is kept)" : "Not while they are out there";

        static Data peek;
        public static bool SavedSeed(out int seed)
        {
            seed = 0; peek = null;
            if (!WillLoad) return false;
            try { peek = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)); } catch { peek = null; }
            if (!Fits(peek) || peek.seed == 0) { peek = null; return false; }
            seed = peek.seed; return true;
        }

        // BASE-0b: plain start or not is the saved world's own fact: read before the world is built (Bootstrap.Build), it wins over
        // the knob. 1 = plain, 0 = the engine stands, -1 = no save will be loaded (the knob decides).
        public static int PeekPlain()
        {
            if (!WillLoad) return -1;
            try { var d = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)); return d == null || d.version != CurrentVersion ? -1 : d.plain ? 1 : 0; } catch { return -1; }
        }

        // START-1: a zero-start world says so itself (read before the world is built, like PeekPlain): 1 / 0, -1 = no save
        public static int PeekZero()
        {
            if (!WillLoad) return -1;
            try { var d = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)); return d == null || d.version != CurrentVersion ? -1 : d.zero == 1 ? 1 : 0; } catch { return -1; }
        }

        static string NameOf(Building b) => b is HomeHeat ? HomeHeat.PointNameC : b is Campfire ? Campfire.PointNameC : b is FieldBurner ? FieldBurner.PointNameC : b is FieldMast ? FieldMast.PointNameC : b is Hopper ? Hopper.PointNameC : b is Bench ? Bench.PointNameC : ""; // INV-1: the bench
        static List<int> Ints(IEnumerable<OreType> l) { var o = new List<int>(); foreach (var t in l) o.Add((int)t); return o; }

        public static Data Capture()
        {
            var d = new Data { seed = OrePatches.Seed, visits = Ring1Visits.Visits, homeVisits = Ring1Visits.HomeVisits, clips = Fight.Clips, playT = Ring1Visits.PlayT, beltPaid = Ring1Belt.Paid,
                pileScrap = Ring1Make.PileScrap, pileCoal = Ring1Make.PileCoal, pileClips = Ring1Make.PileClips, endReached = Ring1End.Reached,
                endDrillOre = Ring1End.DrillOre, plain = Ring1.Plain, zero = Start1.On ? 1 : 0, bunk = Start1.BunkBuilt, litT = Start1.LitT, raid1T = Start1.Raid1T, stormNext = Storm.ToNext, stormLeft = Storm.Left, wxT = Weather.T, copperBars = Unlocks.CopperBarsMade, ironBars = Unlocks.IronBarsMade, labs = Unlocks.LabsBuilt };
            d.bunkAtSet = Ring1.BunkAt.HasValue; if (Ring1.BunkAt.HasValue) d.bunkAt = Ring1.BunkAt.Value; // SET-1
            d.stock.AddRange(GameState.Stock); foreach (var t in Ring1Make.Held) d.held.Add((int)t);
            d.unlocks = Unlocks.OpenList();
            var en = Engineer.I; if (en) d.carry = Ints(en.carry);
            d.hp = Players.Get(0).Dead ? Fight.DiverHp : Players.Get(0).hp;
            foreach (var p in OrePatches.All) d.patches.Add(new PatchS { amt = (int[])p.amt.Clone() });
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked || b is EngineDock || !Building.Live(b)) continue;
                var s = new BuildS { kind = (int)b.kind, x = b.origin.x, y = b.origin.y, dir = b.dir, side = (int)b.fightSide, hp = b.hp, name = NameOf(b) };
                if (b is Chest c) s.items = Ints(c.items);
                if (b is Stove st) { s.burnLeft = st.burnLeft; s.burntOut = st.burntOut; s.on = st.on; }
                if (b is Smelter m) { s.n0 = m.oreType.HasValue ? (int)m.oreType.Value + 1 : 0; s.n1 = m.oreN; s.n2 = m.fuelN; s.n3 = m.outType.HasValue ? (int)m.outType.Value + 1 : 0; s.n4 = m.outN; s.t = m.t; s.burn = m.burn; }
                if (b is BurnerDrill dr) { s.n2 = dr.fuelN; s.n3 = dr.outType.HasValue ? (int)dr.outType.Value + 1 : 0; s.n4 = dr.outN; s.n5 = dr.cur; s.t = dr.t; s.burn = dr.burn; }
                if (b is Inserter ins) { s.n0 = ins.hand.HasValue ? (int)ins.hand.Value + 1 : 0; s.t = ins.t; }
                if (b is Turret tu) { s.n0 = tu.rounds; s.t = tu.yaw; } // TUR-1: the loaded rounds and the head's turn
                d.builds.Add(s);
            }
            foreach (var it in Belts.Peek()) d.belts.Add(new BeltS { x = it.tile.origin.x, y = it.tile.origin.y, side = it.side, o = (int)it.o, f = it.f, d = it.d });
            foreach (var r in Ruin.All) if (r) d.ruins.Add(new RuinS { kind = (int)r.kind, x = r.origin.x, y = r.origin.y, dir = r.dir, stove = r.stove ?? "" });
            foreach (var g in Gather.Spots) { d.gatherN.Add(g.left.Count); d.gatherItems.AddRange(Ints(g.left)); } // GATHER-1
            d.ration = Gather.RationLeft;
            foreach (var s in Sack.Drops) d.drops.Add(new PileS { pos = s.pos, items = Ints(s.ore) });
            foreach (var s in Sledge.All) d.sleds.Add(new PileS { pos = s.pos, hook = s.hookedBy, items = Ints(s.load) });
            foreach (var s in Ring1Visits.Sites) d.sites.Add(new SiteS { at = s.at, dir = s.dir, heat = s.heat, t = s.t, points = s.points, called = s.called, came = s.came });
            return d;
        }

        public static bool Save()
        {
            if (!Ring1.On) return false;
            var d = Capture();
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(d)); }
            catch (System.Exception e) { Debug.LogWarning("ring1 save failed: " + e.Message); return false; }
            Saves++;
            Telemetry.Log("ring1_save", "builds", d.builds.Count, "belt_items", d.belts.Count, "ruins", d.ruins.Count);
            return true;
        }

        static Building Make(BuildS s)
        {
            var t = new Vector2Int(s.x, s.y); var k = (BKind)s.kind;
            if (s.name == HomeHeat.PointNameC) return HomeHeat.Make(t);
            if (s.name == FieldBurner.PointNameC) return FieldBurner.Make(t);
            if (s.name == Campfire.PointNameC) return Campfire.Make(t); // GATHER-1
            if (s.name == FieldMast.PointNameC) return FieldMast.Make(t);
            if (s.name == Bench.PointNameC) return Bench.Make(t); // INV-1
            if (s.name == Hopper.PointNameC) return Hopper.Make(t, s.dir);
            switch (k)
            {
                case BKind.Belt: return BeltTile.Make(t, s.dir);
                case BKind.Splitter: return Splitter.Make(t, s.dir);
                case BKind.Underground: UndergroundBelt.Place(t, s.dir); return Grid.At(t);
                case BKind.Chest: return Chest.Make(t);
                case BKind.Inserter: return Inserter.Make(t, s.dir);
                case BKind.Arm: return Inserter.MakeFast(t, s.dir);
                case BKind.LongArm: return Inserter.MakeLong(t, s.dir);
                case BKind.BurnerArm: BurnerArm.Make(t, s.dir); return Grid.At(t);
                case BKind.Smelter: return Smelter.Make(t, s.dir);
                case BKind.Forge: return Forge.Make(t, s.dir);
                case BKind.Drill: return BurnerDrill.Make(t, s.dir);
                case BKind.BigDrill: return BurnerDrill.Make(t, s.dir, true);
                case BKind.Wall: Wall.Make(t); return Grid.At(t);
                case BKind.Rack: return Rack.Make(t);
                case BKind.Lab: Lab.Make(t, s.dir); return Grid.At(t);
                case BKind.Turret: Turret.Make(t, s.dir); return Grid.At(t);
                case BKind.Shaft: GroundShaft.Make(t); return Grid.At(t);
                case BKind.Assembler: Assembler.Make(t, s.dir); return Grid.At(t);
            }
            Debug.LogWarning("ring1 load: no maker for " + k); return null;
        }

        // the world as it is now is cleared (the base Ring1.Build put down too) and the save put in its place
        public static bool Load(Data d = null)
        {
            d = d ?? peek;
            if (d == null) { try { d = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)); } catch { return false; } }
            if (!Fits(d)) { peek = null; return false; }
            peek = null; Loads++;
            foreach (var b in new List<Building>(Grid.all)) if (b != null && !(b is EngineDock)) Grid.Remove(b);
            foreach (var r in Ruin.All.ToArray()) if (r) Object.Destroy(r.gameObject);
            Ruin.All.Clear(); Sack.Reset(); Sledge.All.Clear(); Sledge.Version++; Belts.Restore.Clear();

            for (int i = 0; i < d.stock.Count && i < GameState.Stock.Length; i++) GameState.Stock[i] = d.stock[i];
            Ring1Make.Held.Clear(); foreach (var h in d.held) Ring1Make.Held.Add((OreType)h);
            Ring1Make.PileScrap = d.pileScrap; Ring1Make.PileCoal = d.pileCoal; Ring1Make.PileClips = d.pileClips;
            Ring1End.Reached = d.endReached; Ring1End.DrillOre = d.endDrillOre; Ring1Belt.Paid = d.beltPaid;
            Unlocks.CopperBarsMade = d.copperBars; Unlocks.IronBarsMade = d.ironBars; Unlocks.LabsBuilt = d.labs; Unlocks.OpenAll(d.unlocks);
            for (int i = 0; i < d.patches.Count && i < OrePatches.All.Count; i++)
            {
                var p = OrePatches.All[i]; var a = d.patches[i].amt;
                if (a != null && a.Length == p.amt.Length) { System.Array.Copy(a, p.amt, a.Length); p.version++; }
            }
            foreach (var s in d.builds)
            {
                var b = Make(s); if (b == null) continue;
                b.dir = s.dir; b.hp = s.hp; b.fightSide = (Side)s.side;
                if (b is Chest c) { c.items.Clear(); foreach (var o in s.items) c.items.Add((OreType)o); }
                if (b is Stove st) { st.burnLeft = s.burnLeft; st.burntOut = s.burntOut; st.on = s.on; Stove.SyncHeat(st.PointName); }
                if (b is Smelter m) { m.oreType = s.n0 > 0 ? (OreType?)(s.n0 - 1) : null; m.oreN = s.n1; m.fuelN = s.n2; m.outType = s.n3 > 0 ? (OreType?)(s.n3 - 1) : null; m.outN = s.n4; m.t = s.t; m.burn = s.burn; }
                if (b is BurnerDrill dr) { dr.fuelN = s.n2; dr.outType = s.n3 > 0 ? (OreType?)(s.n3 - 1) : null; dr.outN = s.n4; dr.cur = s.n5; dr.t = s.t; dr.burn = s.burn; }
                if (b is Inserter ins) { ins.hand = s.n0 > 0 ? (OreType?)(s.n0 - 1) : null; ins.t = s.t; }
                if (b is Turret tu) { tu.rounds = Mathf.Clamp(s.n0, 0, Turret.RoundsMax); tu.yaw = s.t; } // TUR-1
                b.Touch(); b.Wake();
            }
            foreach (var it in d.belts) if (Grid.At(new Vector2Int(it.x, it.y)) is BeltTile bt) Belts.Restore.Add((bt, it.f, it.d, it.side, (OreType)it.o));
            Belts.Dirty();
            foreach (var r in d.ruins)
            {
                var stand = Make(new BuildS { kind = r.kind, x = r.x, y = r.y, dir = r.dir, name = r.stove ?? "" });
                Ruin.Restore(stand);
                var made = Ruin.At(new Vector2Int(r.x, r.y)); if (made) made.stove = string.IsNullOrEmpty(r.stove) ? null : r.stove;
            }
            Stove.SyncHeat(HomeHeat.PointNameC); Stove.SyncHeat(FieldBurner.PointNameC); Stove.SyncHeat(Campfire.PointNameC);
            if (d.gatherN != null && d.gatherN.Count == Gather.Spots.Count) // GATHER-1: the same seed made the same spots; put back what is left
            {
                int k = 0;
                for (int i = 0; i < d.gatherN.Count; i++) { var l = Gather.Spots[i].left; l.Clear(); for (int j = 0; j < d.gatherN[i] && k < d.gatherItems.Count; j++) l.Add((OreType)d.gatherItems[k++]); }
                Gather.Version++;
            }
            Gather.RationLeft = d.ration;
            foreach (var s in d.drops) { var dp = new Sack.Dropped { pos = s.pos }; foreach (var o in s.items) dp.ore.Add((OreType)o); Sack.Drops.Add(dp); }
            Sack.Version++;
            foreach (var s in d.sleds) { var sl = new Sledge.Sled { pos = s.pos, hookedBy = -1 }; foreach (var o in s.items) sl.load.Add((OreType)o); Sledge.All.Add(sl); }
            Ring1Visits.Sites.Clear();
            foreach (var s in d.sites) Ring1Visits.Sites.Add(new Ring1Visits.Site { at = s.at, dir = s.dir, heat = s.heat, t = s.t, points = s.points, called = s.called, came = s.came });
            if (Inv1.On && d.clips >= 0) Fight.Clips = d.clips; // INV-1 (knob off: clips are not loaded, as today)
            Ring1Visits.Visits = d.visits; Ring1Visits.HomeVisits = d.homeVisits >= 0 ? d.homeVisits : d.visits; Ring1Visits.PlayT = d.playT; if (d.bunkAtSet) Ring1.BunkAt = d.bunkAt; /* SET-1: before the bunk is made, so it lies where it was set down */ if (Start1.On) { Start1.LitT = d.litT; Start1.Raid1T = d.raid1T; if (d.bunk) Start1.MakeBunk(); } /* START-1 */ Storm.ToNext = d.stormNext; Storm.Left = d.stormLeft; Weather.Loaded(d.wxT);

            var en = Engineer.I;
            if (en)
            {
                en.DropAll(); foreach (var o in d.carry) en.Add((OreType)o);
                Ring1Make.Popped.Clear(); Ring1Make.StepPop(0f, true); // START-1b: what can be made already was called out before the save
                var cc = en.GetComponent<CharacterController>(); bool was = cc && cc.enabled; if (cc) cc.enabled = false;
                en.transform.position = Engineer.WakePos; if (cc) cc.enabled = was;
            }
            var ps = Players.Get(0); ps.hp = Mathf.Clamp(d.hp, 1f, Fight.DiverHp); ps.warm = -1f; // you wake at the bunk, the meter full as on any waking
            Telemetry.Log("ring1_load", "builds", d.builds.Count, "belt_items", d.belts.Count, "ruins", d.ruins.Count);
            return true;
        }
    }

    public static partial class Cmds
    {
        // SAVE-1: the player sleeps at the bunk: the one save is written (never with a raider out there)
        static CmdResult ApplySleep(Cmd c)
        {
            var en = Who(c.player);
            if (!en || !Ring1Save.AtBed(en.transform.position)) return No("Not at the bunk");
            if (!Ring1Save.CanSleep) return No("Not while they are out there");
            WeatherSleep.Sleep(); // WX-1 part 3: at night (ring1_sleep_night) the night passes before the save; by day it does nothing
            if (!Ring1Save.Save()) return No("The sleep did not take");
            if (Ring1Save.FxOn) { var ps = Players.Get(c.player); if (!ps.Dead) ps.hp = Fight.DiverHp; Ring1Save.FireSlept(); } // PLAY-2 (Lead call): sleep heals to full
            return Done();
        }
    }
}
