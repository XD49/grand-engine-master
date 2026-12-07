using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v7.5 Lab, Factorio's idea adapted: a lab holds research parts (our science packs).
    // Queued research starts from lab stock when it has the parts, with nobody carrying anything,
    // and every working lab makes research faster. Inserters and your hand feed it; an inserter
    // between two labs passes parts from one to the next.
    public class Lab : Machine
    {
        public static readonly List<Lab> All = new List<Lab>();
        // smelter phase 2 (Systems keys note, LOCKED): the lab takes keys only, 20 a kind. Research needs a lab: each research
        // unit eats its keys from this lab's stock as it starts, and every working lab runs units side by side (Factorio).
        static readonly KnobF kHold = new KnobF("lab_hold", 20); // C1-3: cached (inserters ask it every step)
        public static int PerKind => Mathf.Max(1, kHold.I);
        public static readonly OreType[] Packs = { OreType.Plug }; // C1-5: the study pack only (Cam is copper wire now)
        public readonly List<OreType> items = new List<OreType>();
        public readonly List<float> units = new List<float>(); // the research units running here (seconds in)

        public static Lab Make(Vector2Int tile, int dir)
        {
            var l = new Lab { kind = BKind.Lab, origin = tile, dir = 0, size = Grid.SizeV(BKind.Lab) }; // PF-4 item 13: 2 x 2; PF-6 item 3: 3 x 3
            Grid.Register(l);
            Views.Spawn<LabView>(l, "Lab", l.Centre); // rebuild day 3: the view draws the body and spins the dome while it works
            All.Add(l);
            return l;
        }

        public static bool IsPack(OreType t) => System.Array.IndexOf(Packs, t) >= 0;
        public int CountOf(OreType t) { int n = 0; foreach (var x in items) if (x == t) n++; return n; }
        public bool Accepts(OreType t) => IsPack(t) && CountOf(t) < PerKind;
        public override bool CanRotate => false;
        public override bool AltInfo(out string name, out int n, out int cap) { name = "packs"; n = items.Count; cap = PerKind * Packs.Length; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : items.Count == 0 ? 4 : 0; } }
        public override bool OutputsTo(Vector2Int to) => false;
        public override bool CanTake(OreType t, Vector2Int from) => Accepts(t);
        public override void Take(OreType t, Vector2Int from) { items.Add(t); Touch(); }
        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); Touch(); return t; }
        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); return l; }
        public override void OnWreck() { Tech.UnitsLost(units.Count); units.Clear(); } // a wrecked lab loses the units it ran (their keys too)
        protected internal override void Removed() { Tech.UnitsLost(units.Count); units.Clear(); All.Remove(this); }

        public override void Tick(float dt)
        {
            Running = units.Count > 0 && Powered;
        }
        // this lab has the keys unit i of the active research eats
        public bool HasKeysFor(Tech.Node n, int i) { foreach (var t in Packs) if (Tech.KeysForUnit(n, t, i) > CountOf(t)) return false; return true; }
        public void EatKeysFor(Tech.Node n, int i) { foreach (var t in Packs) for (int k = Tech.KeysForUnit(n, t, i); k > 0; k--) items.Remove(t); Touch(); }

        // ---- all labs together
        public static int Working { get { int n = 0; foreach (var l in All) if (l != null && l.Powered) n++; return n; } }
        public bool Powered => TestPowered || (!wrecked && PowerNow > 0f);
        // C1-4 review: research runs at the heat share (a lab on a half-fed network researches at half speed); the old rules: full
        public float Speed => TestPowered ? 1f : wrecked ? 0f : Heat.On ? Mathf.Clamp01(PowerNow) : PowerNow > 0f ? 1f : 0f;
        [System.NonSerialized] public bool TestPowered; // ResearchTests: a lab with no engine heat around it
        public static int Stock(OreType t) { int n = 0; foreach (var l in All) if (l != null && !l.wrecked) n += l.CountOf(t); return n; }
        public static bool TakeOne(OreType t)
        {
            foreach (var l in All)
                if (l != null && !l.wrecked) { int i = l.items.IndexOf(t); if (i >= 0) { l.items.RemoveAt(i); l.Touch(); return true; } }
            return false;
        }
    }
}
