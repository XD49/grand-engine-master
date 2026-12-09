using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 job C1-2: the burner drill (Factorio's). 2 x 2 tiles, building kind BKind.Drill (the old vein
    // Drill class only lives on the old Deposit spots). It mines the ore tiles under it, one tile after the other, bdrill_ore_per_s
    // (0.25), burns coal (bdrill_coal_s of work per coal) and hands the ore to the building or belt on its out tile (the front-left
    // tile, so it lines up with a 1-tile smelter or belt), or holds up to bdrill_stack ore when nothing takes it. It sleeps when it
    // is out of coal, blocked, or every tile under it is empty. Knobs are read once per Knobs.Version, not every step.
    public class BurnerDrill : Machine
    {
        public override float HeatNumber => Running ? Knobs.Get("ring1_heat_drill", 15f) : 0f; // R6b: the heat number it gives off (sheet section 7); R11 Lead call: only while it runs
        public int fuelN;                              // coal waiting
        public OreType? outType; public int outN;      // the held stack
        internal float t, burn;                        // mining progress (0..1 of one ore); seconds left on the coal now burning
        public int cur;                                // the tile it mines now: 0..3 over (0,0) (1,0) (0,1) (1,1)
        public float Progress => Mathf.Clamp01(t);
        public float BurnLeft => coalS > 0f ? Mathf.Clamp01(burn / coalS) : 0f;

        // C1-5: the heat drill is this class with kind BigDrill: no coal, heat_drill_ore_per_s at the heat share (Factorio's electric drill)
        public bool HeatFed => kind == BKind.BigDrill;
        float Share => TestShare >= 0f ? TestShare : Heat.On ? Mathf.Clamp01(PowerNow) : PowerNow > 0f ? 1f : 0f;
        [System.NonSerialized] public float TestShare = -1f; // UnlockTests: the heat share without a network
        static int kv = -1; static float rate, heatRate, coalS; static int autoFuel, fuelCap, stack;
        static void K()
        {
            if (kv == Knobs.Version) return;
            kv = Knobs.Version;
            rate = Knobs.Get("bdrill_ore_per_s", 0.25f); heatRate = Knobs.Get("heat_drill_ore_per_s", 0.5f); coalS = Knobs.Get("bdrill_coal_s", 26.7f); // Factorio: 150 kW, 4 MJ coal
            autoFuel = Knobs.GetI("bdrill_auto_fuel", 50); fuelCap = Knobs.GetI("bdrill_fuel_cap", 50); stack = Knobs.GetI("bdrill_stack", 50);
        }

        // PF-6 item 3: the burner drill is 2 x 2, the heat drill 3 x 3 (its out tile in front of the middle of its front side)
        int N => size.x; int Cells => N * N;
        Vector2Int Under(int i) => new Vector2Int(i % N, i / N);
        static readonly Vector2Int[] OutAt3 = { new Vector2Int(1, 3), new Vector2Int(3, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1) };
        static readonly Vector2Int[] FromAt3 = { new Vector2Int(1, 2), new Vector2Int(2, 1), new Vector2Int(1, 0), new Vector2Int(0, 1) };
        // the out tile and the drill tile it leaves from, per dir (the front-left tile as the view's lip shows it)
        static readonly Vector2Int[] OutAt = { new Vector2Int(0, 2), new Vector2Int(2, 1), new Vector2Int(1, -1), new Vector2Int(-1, 0) };
        static readonly Vector2Int[] FromAt = { new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(1, 0), new Vector2Int(0, 0) };
        public Vector2Int OutTile => origin + (N == 3 ? OutAt3 : OutAt)[dir & 3];
        Vector2Int FromTile => origin + (N == 3 ? FromAt3 : FromAt)[dir & 3];

        public static BurnerDrill Make(Vector2Int origin, int dir, bool heatFed = false)
        {
            var d = new BurnerDrill { kind = heatFed ? BKind.BigDrill : BKind.Drill, origin = origin, dir = dir & 3, size = Grid.SizeV(heatFed ? BKind.BigDrill : BKind.Drill) };
            Grid.Register(d);
            Views.Spawn<BurnerDrillView>(d, "BurnerDrill", d.Centre, Grid.Rot(d.dir));
            return d;
        }
        // placing: at least one ore tile under the 2 x 2
        public static bool OreUnder(Vector2Int origin, int n = 2) { for (int x = 0; x < n; x++) for (int y = 0; y < n; y++) if (OrePatches.HasOre(origin + new Vector2Int(x, y))) return true; return false; }
        public int OreLeft { get { int n = 0; for (int i = 0; i < Cells; i++) n += OrePatches.Amount(origin + Under(i)); return n; } }
        public OreType? Mining { get { for (int k = 0; k < Cells; k++) { var p = OrePatches.At(origin + Under((cur + k) % Cells), out _); if (p != null) return p.type; } return null; } }

        public override bool OutputsTo(Vector2Int to) => to == OutTile;
        public override bool CanRotate => true; // PF-3: R turns it in place (2 x 2 square: the same tiles; the out tile moves), contents kept
        public override bool CanTake(OreType o, Vector2Int from) { K(); return !HeatFed && o == OreType.Coal && from != OutTile && fuelN < autoFuel; }
        public bool AcceptsFuel(OreType o, bool auto) { K(); return !HeatFed && o == OreType.Coal && fuelN < (auto ? autoFuel : fuelCap); }
        public override void Take(OreType o, Vector2Int from) { if (o == OreType.Coal) fuelN++; Touch(); }
        public override bool AltInfo(out string name, out int n, out int cap) { name = outType.HasValue ? Ore.Name(outType.Value).ToLower() : "ore"; n = outN; cap = stack; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : outN >= stack ? 5 : !HeatFed && fuelN == 0 && burn <= 0f ? 3 : Mining == null ? 4 : 0; } }

        // window takes: slot 0 fuel, 1 the held stack
        public bool TakeOne(int slot, out OreType o)
        {
            o = default;
            if (slot == 0 && fuelN > 0) { o = OreType.Coal; fuelN--; }
            else if (slot == 1 && outN > 0) { o = outType.Value; if (--outN == 0) outType = null; }
            else return false;
            Touch(); return true;
        }
        public OreType? PeekSlot(int slot) => slot == 0 ? (fuelN > 0 ? OreType.Coal : (OreType?)null) : (outN > 0 ? outType : null);

        public override void Tick(float dt)
        {
            K();
            if (outN > 0 && Push(outType.Value, FromTile, OutTile)) { if (--outN == 0) outType = null; } // Push touches both ends
            // the tile it mines: the current one, else the next with ore (it moves on when a tile runs out)
            OrePatch p = null; int idx = -1;
            for (int k = 0; k < Cells && p == null; k++) { p = OrePatches.At(origin + Under(cur % Cells), out idx); if (p == null) cur = (cur + 1) % Cells; }
            bool room = p != null && outN < stack && (outN == 0 || outType == p.type);
            float share = HeatFed ? Share : 1f;
            bool working = room && (HeatFed ? share > 0f : burn > 0f || fuelN > 0);
            if (working)
            {
                if (HeatFed) t += dt * heatRate * share;
                else
                {
                    if (burn <= 0f) { fuelN--; burn += coalS; Touch(); } // C1-3 review: room for coal wakes the line feeding it
                    burn -= dt; t += dt * rate;
                }
                if (t >= 1f)
                {
                    t -= 1f;
                    OrePatches.Lower(p, idx);
                    outType = p.type; outN++;
                    if (outN == 1) Touch(); // PF-3: something to take now wakes an arm that napped beside the empty drill
                    Telemetry.DrillMined++;
                    if (Ring1.On) Ring1End.DrillOre++; // job 2d: the Heater III try counts drill ore
                }
            }
            Running = working;
            if (!working && !(HeatFed && room)) Sleep(); // C1-5: a heat drill waiting for heat stays awake (heat does not Touch it); no coal, the stack is full and nothing takes it, or no ore left under it; Touch wakes it
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>();
            for (int i = 0; i < fuelN; i++) l.Add(OreType.Coal);
            for (int i = 0; i < outN; i++) l.Add(outType.Value);
            fuelN = outN = 0; outType = null; t = burn = 0f;
            return l;
        }
        public override void OnWreck() { fuelN = outN = 0; outType = null; t = burn = 0f; }
    }

    // grey box: a 2 x 2 frame, a tower with a spinning head in the colour of the ore it mines, an orange lip over the out tile
    public class BurnerDrillView : View
    {
        Transform head, tower; Renderer headR; OreType? shown; bool first = true;
        ParticleSystem dust; float lastProg; Vector3 towerAt; // PF-2: it shakes and throws a dust puff per ore while it works
        BurnerDrill D => (BurnerDrill)b;
        GameObject art; // IMPORT-1: Art's drill (its out side, Socket_Buffer, on the grey box's out lip side +Z); it shakes as the tower did
        protected override void Build()
        {
            art = PropArt.Make(PropArt.Drill, "DrillA", transform);
            if (art) { PropArt.Face(art, "Socket_Buffer", 1f); PropArt.Blocker(art); tower = art.transform; towerAt = tower.localPosition; return; }
            float n = b.size.x; // PF-6 item 3: the heat drill is 3 x 3
            Prim.Box("Frame", transform, new Vector3(n - 0.2f, 0.4f, n - 0.2f), Vector3.zero, new Color(0.38f, 0.4f, 0.44f));
            tower = Prim.Box("Tower", transform, new Vector3(0.9f, 1.2f, 0.9f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.47f, 0.5f)).transform; towerAt = tower.localPosition;
            Prim.Box("Firebox", transform, new Vector3(0.5f, 0.35f, 0.3f), new Vector3(0.45f, 0.25f, -n * 0.5f + 0.15f), new Color(0.3f, 0.2f, 0.16f));
            Prim.Box("Out", transform, new Vector3(0.4f, 0.25f, 0.2f), new Vector3(n == 3 ? 0f : -0.5f, 0.15f, n * 0.5f - 0.05f), new Color(1f, 0.42f, 0.1f), false); // over the out tile (front-left; 3 x 3: front-middle)
            var h = Prim.Shape(PrimitiveType.Cylinder, "Head", transform, new Vector3(0.6f, 0.15f, 0.6f), new Vector3(0, 1.2f, 0), Color.gray);
            head = h.transform; headR = h.GetComponent<Renderer>(); // shared material per colour (no copy in edit mode)
        }
        protected override void Draw(float dt)
        {
            var d = D;
            bool run = d.Running && !d.wrecked;
            if (run && head) head.Rotate(0, 360f * dt, 0);
            // PF-2: shake while working, still when idle or out of coal; a puff each time an ore comes up (progress wraps)
            tower.localPosition = run ? towerAt + new Vector3(Mathf.Sin(Time.time * 53f), 0f, Mathf.Sin(Time.time * 47f)) * Knobs.Get("drill_shake_m", 0.025f) : towerAt;
            float pr = d.Progress;
            if (run && pr < lastProg - 0.5f)
            {
                if (!dust) dust = Puffs.Make(transform, new Vector3(0, 0.3f, 0), new Color(0.55f, 0.5f, 0.45f, 0.7f), 0.35f, 0.9f, 1.2f); // PF-2 review: made on the first ore, never for idle drills
                dust.Emit(Knobs.GetI("drill_dust_n", 6));
            }
            lastProg = pr;
            var m = d.Mining;
            if (headR && (first || m != shown)) { first = false; shown = m; headR.sharedMaterial = Prim.Mat(m.HasValue ? Ore.Color(m.Value) : Color.gray); }
        }
    }
}
