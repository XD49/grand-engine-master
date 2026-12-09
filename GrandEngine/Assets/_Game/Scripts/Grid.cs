using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    public static class Layers
    {
        public const int Player = 8, Debris = 9, Wall = 10;
        public static void Setup() => Physics.IgnoreLayerCollision(Player, Debris, true);
    }

    // 1 m tile grid. Tile (x, y) is centred on world (x, 0, y).
    public static class Grid
    {
        public static Vector2Int SizeV(BKind k) { int n = Builder.SizeOf(k); return new Vector2Int(n, n); } // PF-6 item 3: 1, 2 or 3 tiles a side
        public static readonly Dictionary<Vector2Int, Building> map = new Dictionary<Vector2Int, Building>();
        public static readonly Dictionary<Vector2Int, Deposit> deposits = new Dictionary<Vector2Int, Deposit>();
        public static readonly List<Building> all = new List<Building>();
        // Rebuild day 1: every building gets a stable id at Register (co-op ready: views, fight, HUD and later saves and network
        // messages name buildings by id, never by GameObject). Ids are never reused within a world.
        public static readonly Dictionary<int, Building> byId = new Dictionary<int, Building>();
        static int nextId;
        static long seqNext; // C1-3 part 3: Building.seq (never reset, so a new world still counts up)
        public static Building Get(int id) => id != 0 && byId.TryGetValue(id, out var b) ? b : null;

        // 0 = north (+z), 1 = east (+x), 2 = south, 3 = west
        public static readonly Vector2Int[] Dirs = { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, 0) };

        public static void Clear()
        {
            OrePatches.Clear(); // M1 v2 C1-2
            map.Clear(); deposits.Clear(); all.Clear(); byId.Clear(); nextId = 0; Views.Clear(); Belts.Reset(); Sim.Reset(); Heat.Reset();
            Chest.All.Clear(); Rack.All.Clear(); ComboArm.All.Clear(); Lab.All.Clear(); Turret.All.Clear(); // plain data: no OnDestroy drops them any more
        }

        public static Vector2Int ToTile(Vector3 w) => new Vector2Int(Mathf.RoundToInt(w.x), Mathf.RoundToInt(w.z));
        public static Vector3 ToWorld(Vector2Int t) => new Vector3(t.x, Ground.Y(t.x, t.y), t.y); // TERR-1: the ground height (0 exactly on the flat game)
        public static Building At(Vector2Int t) => map.TryGetValue(t, out var b) ? b : null;
        public static Deposit DepositAt(Vector2Int t) => deposits.TryGetValue(t, out var d) ? d : null;
        public static bool Free(Vector2Int t) => !map.ContainsKey(t) && !deposits.ContainsKey(t);
        public static Quaternion Rot(int dir) => Quaternion.Euler(0, 90 * dir, 0);

        public static int MapVersion; // PF-6 review: bumps when a building takes or frees tiles (the tall ore tiles cache)
        public static void Register(Building b)
        {
            foreach (var t in b.Tiles()) map[t] = b;
            MapVersion++;
            all.Add(b); b.seq = ++seqNext; // C1-3 part 3: Grid order, for the local line rebuild
            Belts.Dirty(b); // rebuild days 4-6: any building can make or break a belt line (corners, feeds); C1-3: only the lines round it
            if (b.id == 0) b.id = ++nextId;
            byId[b.id] = b;
            b.asleep = false; b.Touch(); // day 8: the neighbours may have something new to do
            Heat.Added(b); // C1-4: a Shaft or Tap floods its network again; a user finds its network
        }

        public static void Unregister(Building b)
        {
            foreach (var t in b.Tiles()) if (At(t) == b) map.Remove(t);
            MapVersion++;
            all.Remove(b);
            Belts.Dirty(b);
            if (Get(b.id) == b) byId.Remove(b.id);
            Heat.Removed(b); // C1-4
            b.Touch();
            b.Removed();
        }

        // Plain-data base: a building leaves the world. Unregister, then its view goes (was Destroy(b.gameObject)).
        public static void Remove(Building b)
        {
            Unregister(b);
            Views.Despawn(b);
        }
    }

    // Anything on the grid that can hold, move or use ore.
    // Rebuild, plain-data base: a plain C# object, not a MonoBehaviour. Its look is a View on a GameObject of its own (Views.Spawn).
    public abstract class Building : IFighter
    {
        [System.NonSerialized] public int id; // stable sim id (Grid.Register gives it); 0 = not registered yet. Not serialized, so
        // Instantiate() or a saved scene/prefab never copies an id (a copy would skip Register's id and overwrite byId).
        public BKind kind;
        public Vector2Int origin;
        public Vector2Int size = Vector2Int.one;
        public int dir;
        public bool wrecked;
        public float hp = -1; // v8 slice 2: -1 = full health
        // Ring 1 R6a, build rule 2: the side of who placed it (Cmds Place stamps it; ring 1 has only our players placing), and a
        // toughness of its own when set (the home heat source); else ring 1 reads Sides.BreakHp
        public Side fightSide = Side.Ours;
        public float hpMax;
        // R6b, build rule 1: the heat number this machine gives off into the shared field (Ring1Visits puts it there; visits read the field)
        public virtual float HeatNumber => 0f;
        Side IFighter.Side => fightSide;
        Vector3 IFighter.At => Centre;
        bool IFighter.Down => wrecked || !Alive || this is EngineDock; // the dock cannot be damaged (Damage ignores it)
        bool IFighter.Mobile => false;
        void IFighter.TakeHit(float dmg, Vector3 dir, IFighter by) => Cmds.DamageBuilding(id, dmg, DmgSource.Gleaner); // a sim command, lands next step

        // Plain-data base: a removed building no longer turns Unity-null. Alive = it is still the one registered under its id.
        public bool Alive => id != 0 && Grid.Get(id) == this;
        // what `if (b)` meant for a held reference: set, and not removed since
        public static bool Live(Building b) => b != null && b.Alive;
        // The engine is not a Building; its dock takes its grid slot. EngineOf(b) = the engine for its dock, else null.
        public static EngineCore EngineOf(Building b) => b is EngineDock d ? d.E : null;
        // after Unregister (was each kind's OnDestroy, for the All lists)
        protected internal virtual void Removed() { }

        // Rebuild day 8, sleep and wake: a building whose next ticks would do nothing (blocked, empty, full) goes to sleep and
        // the sim skips it. Whatever could give it something to do wakes it at once (Touch: it and the buildings around it),
        // so a factory runs exactly the same with sleep on or off (knob sim_sleep; SleepTests checks it).
        [System.NonSerialized] public bool asleep;
        [System.NonSerialized] public long seq; // C1-3 part 3: when it was registered (Grid.all order), set by Grid.Register
        public static bool SleepOn = true;
        protected void Sleep() { if (SleepOn) asleep = true; }
        public virtual void Wake() => asleep = false;
        public void Touch()
        {
            if (this is EngineDock) return; // its neighbours (inserters on the trays and the shelf) never sleep
            Wake();
            if (foot != null) { foreach (var f in foot) for (int d = 0; d < 4; d++) WakeAt(f + Grid.Dirs[d]); return; }
            for (int x = 0; x < size.x; x++) { WakeAt(new Vector2Int(origin.x + x, origin.y - 1)); WakeAt(new Vector2Int(origin.x + x, origin.y + size.y)); }
            for (int y = 0; y < size.y; y++) { WakeAt(new Vector2Int(origin.x - 1, origin.y + y)); WakeAt(new Vector2Int(origin.x + size.x, origin.y + y)); }
        }
        void WakeAt(Vector2Int t) { var b = Grid.At(t); if (b != null && b != this) b.Wake(); }
        public float MaxHp => hpMax > 0f ? hpMax : Ring1.On ? Sides.BreakHp(this) : kind == BKind.Wall ? Fight.WallHp : kind == BKind.Turret ? Turret.Hp : kind == BKind.Chest ? Fight.ChestHp : Fight.BuildingHp;
        public float HpFrac => hp < 0 ? 1f : hp / MaxHp;
        // HUD v1 Alt labels (ui-alt-labels A): what the building holds (name, count, cap; cap 0 = no cap), or where it moves things
        public virtual bool AltInfo(out string name, out int n, out int cap) { name = null; n = cap = 0; return false; }
        public virtual string AltRoute => null;
        // Building state icons (UI hotbar icon set v1, section 3): the raw state this frame, 0 = none, 1 Damaged, 2 No power,
        // 3 No fuel, 4 No input, 5 Output full (the lowest number wins). StateIcons adds the 1.5 s grace.
        public virtual int RawState => BaseState;
        protected int BaseState => wrecked ? 0 : hp >= 0 && HpFrac < 0.999f ? 1 : Heat.On ? (Heat.NoHeat(this) ? 2 : 0) : Power.Needs(this) && PowerNow < 0.5f ? 2 : 0; // C1-4: 2 = no heat (no network)
        // Rebuild day 9: this building's power (Power.At: 0 = none, 1 = normal, more = a hot burn), worked out at most once per sim tick
        // and read by the sim (speed), the views and the HUD, so they all agree within a tick. Outside play mode it is never cached.
        [System.NonSerialized] float power; [System.NonSerialized] long powerTick = -1;
        public float PowerNow
        {
            get
            {
                long t = Sim.TickNo;
                if (t == 0 || t != powerTick || !Application.isPlaying) { power = Power.At(this); powerTick = t; }
                return power;
            }
        }
        public void Damage(float d)
        {
            if (wrecked || this is EngineDock) return;
            if (hp < 0) hp = MaxHp;
            hp -= d;
            if (hp <= 0) { hp = -1; Fight.Broken++; Telemetry.Log("wrecked_by_gleaner", "kind", kind.ToString()); Ruin.Break(this); } // raid addendum B: gone, contents spill, a ghost stays
        }
        public Vector2Int[] foot; // explicit footprint (splitters); null = origin + size
        // C1-4 heat as an amount: the network it is on (Heat.cs), its place in that network's user list, its need (heat_need_<kind>)
        [System.NonSerialized] public Heat.Net heatNet; [System.NonSerialized] public int heatSlot = -1; [System.NonSerialized] public float heatNeed;
        // C1-4 review: a node's links (live Shafts and Taps in reach, kept as they change), whether it sits in the ring, a flood mark,
        // and the step it last asked for heat (so a rebuilt network carries its ask)
        [System.NonSerialized] public List<Building> heatLinks; [System.NonSerialized] public bool heatRing; [System.NonSerialized] public int heatMark, heatAskAt = -1;

        public Vector2Int Front => origin + Grid.Dirs[dir];
        // PF-4 item 13: a machine's mouth. 1 x 1: the front tile, from its own tile. 2 x 2 (stone smelter, Fitter, Lab, as the burner
        // drill): the tile in front of its front-left tile, from that tile
        static readonly Vector2Int[] Out2 = { new Vector2Int(0, 2), new Vector2Int(2, 1), new Vector2Int(1, -1), new Vector2Int(-1, 0) };
        static readonly Vector2Int[] From2 = { new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(1, 0), new Vector2Int(0, 0) };
        public Vector2Int MouthTile => size.x == 2 ? origin + Out2[dir & 3] : Front;
        public Vector2Int MouthFrom => size.x == 2 ? origin + From2[dir & 3] : origin;
        public static readonly Vector2Int Two = new Vector2Int(2, 2);
        public Vector3 Centre => new Vector3(origin.x + (size.x - 1) * 0.5f, 0, origin.y + (size.y - 1) * 0.5f);

        public IEnumerable<Vector2Int> Tiles()
        {
            if (foot != null) { foreach (var f in foot) yield return f; yield break; }
            for (int x = 0; x < size.x; x++)
                for (int y = 0; y < size.y; y++)
                    yield return origin + new Vector2Int(x, y);
        }

        public virtual bool OutputsTo(Vector2Int t) => false;
        public virtual List<OreType> Drain() => new List<OreType>();

        // R on a placed 1-tile building turns it in place.
        public virtual bool CanRotate => kind == BKind.Belt || kind == BKind.Forge; // PF-6 review: the smelter has no facing now
        public void RotateInPlace() { if (!CanRotate || wrecked) return; dir = (dir + 1) % 4; Belts.Dirty(this); Touch(); }
        public void TurnTo(int d) { dir = d & 3; Belts.Dirty(this); Touch(); }

        public virtual bool CanTake(OreType t, Vector2Int from) => false;
        public virtual void Take(OreType t, Vector2Int from) { }
        public virtual void Tick(float dt) => Sleep(); // day 8: nothing to do on its own (chests, racks, walls): ticks only when woken
        public virtual void Click() { }
        public virtual void OnWreck() { }

        // Try to hand an item to whatever sits on tile `to`, from our tile `from`.
        protected static bool Push(OreType t, Vector2Int from, Vector2Int to)
        {
            var b = Grid.At(to);
            if (b == null || b.wrecked || !b.CanTake(t, from)) return false;
            b.Take(t, from);
            b.Touch(); Grid.At(from)?.Touch(); // day 8: both ends changed
            return true;
        }

        // v6.5: belts, splitters, crossings, drills and machine outputs only hand items to belt pieces (and the combo arm,
        // which is a kind of inserter). The engine, machines and racks need an inserter in between (Factorio rules).
        public static bool IsBeltLike(Building b) => b is BeltTile || b is Splitter || b is ComboArm;
        public static bool PushBeltFrom(OreType t, Vector2Int from, Vector2Int to) => PushBelt(t, from, to); // for BeltLine
        protected static bool PushBelt(OreType t, Vector2Int from, Vector2Int to)
        {
            var b = Grid.At(to);
            if (b == null || !(IsBeltLike(b) || Ring1.On)) return false; // R11: ring 1 has no arms, so a belt end hands straight into whatever takes the item (a drill's or a stove's coal, a smelter's ore)
            return Push(t, from, to);
        }

        // A blast wreck keeps the outline: squashed and charred, repaired by hand.
        public void Wreck()
        {
            if (wrecked) return;
            wrecked = true;
            OnWreck();
            Heat.Changed(this); // C1-4: a wrecked Shaft links nothing, a wrecked Tap gives nothing
            Belts.Dirty(this); Touch(); // the look (charred, squashed) is the view's: View.Pose
        }

        public void Repair()
        {
            if (!wrecked) return;
            wrecked = false; hp = -1; asleep = false;
            Belts.Dirty(this); Touch();
            Heat.Changed(this); // C1-4
        }

        public long RepairCost => (long)Mathf.Ceil(GameState.UnitValue(kind) * Tune.WreckRepairShare); // phase 2: in bars
    }

    // Rebuild day 1: the factory no longer ticks once per frame. The frame hands its time to Sim, which ticks the buildings
    // at a fixed rate (sim_hz, 20). The heat field (Power.Tick) still runs per frame until it moves into the sim.
    public class Factory : MonoBehaviour
    {
        void Update()
        {
            float dt = Time.deltaTime;
            Power.Tick(dt);
            Sim.Advance(dt);
        }
        void LateUpdate()
        {
            // C1-3 part 3: what the camera sees (frustum + the fog round the player) first, then one pass each
            var cam = Camera.main; var en = Engineer.I;
            if (cam && en) ViewCull.Begin(cam, en.transform.position, IsoCamera.FogFar); else ViewCull.Off();
            Views.DrawAll(Time.deltaTime); // brief 7: every building view in one loop (was a LateUpdate per view)
            BeltDraw.DrawAll(); // C1-3 part 3: plain belt tiles, instanced by chunk
            ItemDraw.DrawAll(); // day 7: belt and crossing items, instanced, drawn between ticks
        }
    }
}
