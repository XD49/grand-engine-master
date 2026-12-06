using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 job C1-4: the buildings of heat as an amount (Heat.cs runs the networks). Grey boxes only.
    //   Tap (BKind.Tap): bolted on a Tap place on the Engine's first side. Turns the Engine's motion and coal into heat: up to
    //     heat_tap_heat (90), coal burnt in step with the heat its network takes (full load: one coal every heat_tap_coal_s, 4.4 s).
    //     Coal by hand or by an arm. With no coal it gives nothing; nothing asked, it burns nothing.
    //   Ground Shaft (BKind.Shaft): one tile. Warms a 5 x 5 square and links to Shafts and Taps within 7.5 tiles.
    //   Burner arm (BKind.BurnerArm): an arm that burns coal instead of heat (about 0.8 items a second), so a start with no heat
    //     works, as in Factorio.

    // a building you can put coal into by hand (CmdItems)
    public interface IFuel { bool AcceptsFuel(OreType o, bool auto); }

    public class Tap : Building, IFuel
    {
        public int coalN;           // coal waiting
        float burn;                 // heat-seconds left on the coal now burning
        public float Given;         // heat it gave last step
        public float BurnLeft => burn / Mathf.Max(1f, Heat.TapHeat * CoalS);
        static readonly KnobF kCoalS = new KnobF("heat_tap_coal_s", 4.4f), kAuto = new KnobF("heat_tap_auto_fuel", 5), kCap = new KnobF("heat_tap_fuel_cap", 50);
        public static float CoalS => Mathf.Max(0.1f, kCoalS.V);

        // only on a Tap place; anywhere else is a loud error (the build view refuses it first: Builder.Check)
        public static Tap Place(Vector2Int tile)
        {
            if (!Heat.IsTapPlace(tile)) { Debug.LogError($"Tap refused at {tile}: {Heat.OffPlace}"); return null; }
            if (!Grid.Free(tile)) { Debug.LogError($"Tap refused at {tile}: the tile is taken"); return null; }
            var t = new Tap { kind = BKind.Tap, origin = tile, dir = 2 };
            Grid.Register(t);
            Views.Spawn<TapView>(t, "Tap", Grid.ToWorld(tile));
            return t;
        }

        public bool CanGive => !wrecked && (burn > 0f || coalN > 0);
        // Heat.Step: give h heat this step; burn coal for it
        public void Give(float h, float dt)
        {
            Given = h;
            if (h <= 0f) return;
            burn -= h * dt;
            while (burn <= 0f && coalN > 0) { coalN--; burn += Heat.TapHeat * CoalS; Touch(); } // room for coal wakes the arm feeding it
            if (burn < 0f) burn = 0f;
        }
        public override bool CanTake(OreType o, Vector2Int from) => o == OreType.Coal && !wrecked && coalN < kAuto.I;
        public bool AcceptsFuel(OreType o, bool auto) => o == OreType.Coal && !wrecked && coalN < (auto ? kAuto.I : kCap.I);
        public override void Take(OreType o, Vector2Int from) { if (o == OreType.Coal) coalN++; Touch(); }
        public override void Tick(float dt) => Sleep(); // Heat.Step drives it
        public override List<OreType> Drain() { var l = new List<OreType>(); for (int i = 0; i < coalN; i++) l.Add(OreType.Coal); coalN = 0; return l; }
        public override void OnWreck() => Drain();
        public override bool AltInfo(out string name, out int n, out int cap) { name = "coal"; n = coalN; cap = kCap.I; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : !CanGive ? 3 : 0; } }
    }

    public class GroundShaft : Building
    {
        public static GroundShaft Make(Vector2Int tile)
        {
            var s = new GroundShaft { kind = BKind.Shaft, origin = tile };
            Grid.Register(s);
            Views.Spawn<ShaftView>(s, "GroundShaft", Grid.ToWorld(tile));
            return s;
        }
        public override void Tick(float dt) => Sleep(); // nothing to do: Heat links it
    }

    public class BurnerArm : Inserter, IFuel
    {
        public int fuelN; float burn;
        static readonly KnobF kCycle = new KnobF("burner_arm_cycle_s", 1.25f), kCoalS = new KnobF("burner_arm_coal_s", 30f), kAuto = new KnobF("burner_arm_auto_fuel", 1), kCap = new KnobF("burner_arm_fuel_cap", 5);
        protected override float Cycle => Mathf.Max(0.1f, kCycle.V); // 0.8 items a second
        public float BurnLeft => burn / Mathf.Max(0.1f, kCoalS.V);

        public static new BurnerArm Make(Vector2Int tile, int dir)
        {
            var s = new BurnerArm { kind = BKind.BurnerArm, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<InserterView>(s, "BurnerArm", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }
        public bool AcceptsFuel(OreType o, bool auto) => o == OreType.Coal && fuelN < (auto ? kAuto.I : kCap.I);
        public override bool CanTake(OreType o, Vector2Int from) => o == OreType.Coal && from != Front && fuelN < kAuto.I;
        public override void Take(OreType o, Vector2Int from) { if (o == OreType.Coal) fuelN++; Touch(); }
        public override void Tick(float dt)
        {
            if (burn <= 0f)
            {
                if (fuelN > 0) { fuelN--; burn += kCoalS.V; }
                else if (EatHeldCoal()) burn += kCoalS.V; // like Factorio's: it fuels itself from the coal it carries
                else { Sleep(); return; } // no fuel: Take (coal by hand or by an arm) wakes it
            }
            burn -= dt;
            base.Tick(dt);
        }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : fuelN == 0 && burn <= 0f ? 3 : base.RawState; } }
        public override List<OreType> Drain() { var l = base.Drain(); for (int i = 0; i < fuelN; i++) l.Add(OreType.Coal); fuelN = 0; return l; }
    }

    // ---- grey boxes ----
    public class TapView : View
    {
        Renderer lamp; bool lit;
        protected override void Build()
        {
            Prim.Box("Body", transform, new Vector3(0.9f, 0.9f, 0.9f), new Vector3(0, 0.45f, 0), new Color(0.42f, 0.4f, 0.38f));
            Prim.Box("Shaft", transform, new Vector3(0.25f, 0.25f, 0.6f), new Vector3(0, 0.6f, 0.55f), new Color(0.3f, 0.3f, 0.32f)); // into the Engine (north of a south-side Tap)
            lamp = Prim.Box("Lamp", transform, new Vector3(0.3f, 0.08f, 0.3f), new Vector3(0, 0.94f, 0), new Color(0.25f, 0.2f, 0.18f), false).GetComponent<Renderer>();
        }
        protected override void Draw(float dt)
        {
            bool on = ((Tap)b).Given > 0f;
            if (on == lit || lamp == null) return;
            lit = on; lamp.material.color = on ? new Color(1f, 0.55f, 0.2f) : new Color(0.25f, 0.2f, 0.18f);
        }
    }
    public class ShaftView : View
    {
        protected override void Build()
        {
            Prim.Box("Pad", transform, new Vector3(0.9f, 0.06f, 0.9f), new Vector3(0, 0.03f, 0), new Color(0.36f, 0.34f, 0.32f), false);
            Prim.Box("Post", transform, new Vector3(0.3f, 0.7f, 0.3f), new Vector3(0, 0.35f, 0), new Color(0.55f, 0.38f, 0.25f));
        }
        protected override void Draw(float dt) { }
    }
}
