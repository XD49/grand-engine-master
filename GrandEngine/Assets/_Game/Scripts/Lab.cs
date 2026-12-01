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
        public const int PerKind = 10;
        public static readonly OreType[] Packs = { OreType.Gear, OreType.IronBar, OreType.CopperBar, OreType.Circuit, OreType.AuriteCut, OreType.Lens };
        public readonly List<OreType> items = new List<OreType>();
        Transform dome;

        public static Lab Make(Vector2Int tile, int dir)
        {
            var root = new GameObject("Lab");
            root.transform.position = Grid.ToWorld(tile);
            var l = root.AddComponent<Lab>();
            l.kind = BKind.Lab; l.origin = tile; l.dir = 0;
            l.Body("Lab", new Color(0.3f, 0.32f, 0.4f), 0.7f);
            l.dome = Prim.Shape(PrimitiveType.Sphere, "Dome", root.transform, new Vector3(0.6f, 0.45f, 0.6f), new Vector3(0, 0.45f, 0), new Color(0.45f, 0.75f, 1f)).transform;
            Grid.Register(l);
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
        public override void Take(OreType t, Vector2Int from) => items.Add(t);
        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); return t; }
        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); return l; }
        public override void OnWreck() { }
        void OnDestroy() => All.Remove(this);

        public override void Tick(float dt)
        {
            bool on = Tech.Active != null && Powered;
            Glow(on, new Color(0.45f, 0.8f, 1f));
            if (on && dome) dome.Rotate(0, 90f * dt, 0, Space.Self);
        }

        // ---- all labs together
        public static int Working { get { int n = 0; foreach (var l in All) if (l && l.Powered) n++; return n; } }
        public bool Powered => !wrecked && Power.At(this) > 0f;
        public static int Stock(OreType t) { int n = 0; foreach (var l in All) if (l && !l.wrecked) n += l.CountOf(t); return n; }
        public static bool TakeOne(OreType t)
        {
            foreach (var l in All)
                if (l && !l.wrecked) { int i = l.items.IndexOf(t); if (i >= 0) { l.items.RemoveAt(i); return true; } }
            return false;
        }
    }
}
