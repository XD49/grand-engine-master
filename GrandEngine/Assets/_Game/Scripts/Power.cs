using UnityEngine;

namespace GrandEngine
{
    // v7: the engine powers the factory. Machines inside the power field run (no fuel of their own);
    // outside it they stand still. A burn surges the field (the multiplier is the power level),
    // a ship leaves a surge that fades, a meltdown blacks the factory out. Belts, splitters and racks need no power.
    public static class Power
    {
        public const float BaseRadius = 13f, RadiusPerStage = 8f, SurgeTime = 40f, BlackoutTime = 25f, BurnReach = 0.06f;
        public static float Surge, SurgeMult = 1f, Blackout;
        static LineRenderer ring;
        static float shownR = -1f; static int shownMode = -1;

        public static int Stage => Shift.I ? Shift.I.index : 0;
        public static float Level
        {
            get
            {
                if (Blackout > 0) return 0f;
                var e = EngineCore.I;
                if (e && e.Running) return e.Multiplier;
                if (Surge > 0) return Mathf.Lerp(1f, SurgeMult, Surge / SurgeTime);
                return 1f;
            }
        }
        public static float Radius => (BaseRadius + RadiusPerStage * Stage) * (1f + BurnReach * Mathf.Max(0, Level - 1f));

        public static bool Needs(Building b) => !(b is BeltTile || b is Splitter || b is Crossing || b is Rack || b is EngineCore);
        public static bool Covers(Vector3 p) { p.y = 0; return p.magnitude <= Radius; }
        public static float At(Building b) => !Needs(b) ? 1f : Covers(b.Centre) ? Level : 0f;

        public static void OnShip(float mult) { SurgeMult = Mathf.Max(1f, mult); Surge = SurgeTime; }
        public static void OnMeltdown() { Blackout = BlackoutTime; Surge = 0; }
        public static void Reset() { Surge = 0; SurgeMult = 1f; Blackout = 0; shownR = -1f; }

        public static void Make()
        {
            var go = new GameObject("PowerField");
            ring = go.AddComponent<LineRenderer>();
            ring.loop = true; ring.positionCount = 96; ring.useWorldSpace = true;
            ring.widthMultiplier = 0.22f;
            ring.sharedMaterial = Prim.Emissive(new Color(0.3f, 0.75f, 1f));
            ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        public static void Tick(float dt)
        {
            Surge = Mathf.Max(0, Surge - dt);
            Blackout = Mathf.Max(0, Blackout - dt);
            if (!ring) return;
            float r = Radius;
            int mode = Blackout > 0 ? 2 : Level > 1.01f ? 1 : 0;
            if (Mathf.Abs(r - shownR) > 0.05f)
            {
                shownR = r;
                for (int i = 0; i < 96; i++) { float a = i / 96f * Mathf.PI * 2f; ring.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0.12f, Mathf.Sin(a) * r)); }
            }
            if (mode != shownMode)
            {
                shownMode = mode;
                var c = mode == 2 ? new Color(1f, 0.25f, 0.2f) : mode == 1 ? new Color(1f, 0.75f, 0.3f) : new Color(0.3f, 0.75f, 1f);
                var m = Prim.Emissive(c); m.SetColor("_EmissionColor", c * 1.6f);
                ring.sharedMaterial = m;
            }
        }
    }
}
