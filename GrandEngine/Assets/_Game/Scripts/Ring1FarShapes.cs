using UnityEngine;

namespace GrandEngine
{
    // ZERO-1 polish 3 (ring1_zero_far_on, ships 0, on under ring1_fire_only): pull outward. A few grey shapes stand out past a safe trip,
    // seen from the fire through the fog: a wreck, a mast, a broken tower, and a faint far light that shows only at night.
    // Nothing to do there yet: no pickups, no colliders. Grey boxes only (no new art).
    public static class Ring1FarShapes
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_zero_far_on", 0) == 1;
        // zrun1: at 80 m (84-112 m each) the white-day fog (85 m) hid all of them from the fire; at 62 m (65-74 m) they show on a white
        // day, beyond a safe blizzard (46 m) or night (57 m) trip, but inside a white-day one (95 m out); zrun3: 62 m read too faint, 55 m
        public static float DistM => Mathf.Max(10f, Knobs.Get("ring1_zero_far_m", 55f));
        static GameObject root; static Light far; static Renderer farLamp;

        public static void Reset() { if (root) Object.Destroy(root); root = null; far = null; farLamp = null; }

        // Ring1.Build after the fire (Start1.Build): around the fire, at bearings that are not behind the camera's first view
        public static void Build(Vector3 fire)
        {
            Reset();
            if (!On) return;
            root = new GameObject("Ring1FarShapes");
            var grey = new Color(0.30f, 0.31f, 0.33f); var dark = new Color(0.2f, 0.2f, 0.21f);
            float d = DistM;
            // 1 the wreck: a tipped hull and a snapped boom
            var w = At("Wreck", fire, 20f, d * 1.05f);
            Box("Hull", w, new Vector3(9f, 3.2f, 4f), new Vector3(0f, 1.2f, 0f), dark, new Vector3(0f, 15f, 11f));
            Box("Cab", w, new Vector3(3f, 2.6f, 3f), new Vector3(-3.5f, 3.4f, 0.3f), grey, new Vector3(0f, 15f, 11f));
            Box("Boom", w, new Vector3(0.5f, 11f, 0.5f), new Vector3(3f, 4.5f, 0f), grey, new Vector3(0f, 0f, -38f));
            // 2 the mast: a tall lattice post with a crossbar
            var m = At("Mast", fire, 115f, d * 1.2f);
            Box("Post", m, new Vector3(0.6f, 24f, 0.6f), new Vector3(0f, 12f, 0f), dark, Vector3.zero);
            Box("Bar", m, new Vector3(6f, 0.4f, 0.4f), new Vector3(0f, 21f, 0f), dark, new Vector3(0f, 0f, 6f));
            Box("Stay", m, new Vector3(0.15f, 16f, 0.15f), new Vector3(3.5f, 8f, 0f), grey, new Vector3(0f, 0f, 22f));
            // 3 a broken tower: a stub of a building
            var t = At("Tower", fire, 215f, d * 1.1f);
            Box("Stub", t, new Vector3(6f, 13f, 6f), new Vector3(0f, 6.5f, 0f), dark, new Vector3(0f, 30f, 3f));
            Box("Top", t, new Vector3(4f, 3f, 2f), new Vector3(1f, 14f, 0f), grey, new Vector3(0f, 30f, -14f));
            // 4 the faint far light: a lamp on a pole that glows only at night (Draw)
            var l = At("FarLight", fire, 300f, d * 1.15f);
            Box("Pole", l, new Vector3(0.3f, 9f, 0.3f), new Vector3(0f, 4.5f, 0f), dark, Vector3.zero);
            var lamp = Box("Lamp", l, new Vector3(0.7f, 0.7f, 0.7f), new Vector3(0f, 9.2f, 0f), new Color(1f, 0.75f, 0.4f), Vector3.zero);
            farLamp = lamp.GetComponent<Renderer>();
            if (farLamp && Application.isPlaying) farLamp.material.EnableKeyword("_EMISSION");
            far = new GameObject("Glow").AddComponent<Light>(); far.transform.SetParent(l, false); far.transform.localPosition = new Vector3(0f, 9.2f, 0f);
            far.type = LightType.Point; far.color = new Color(1f, 0.7f, 0.35f); far.range = 14f; far.intensity = 0f;
            Telemetry.Log("zero_far_shapes", "m", d);
        }

        // Ring1 tick: the far light is lit only by night (WeatherLights' day share), a slow flicker
        public static void Draw()
        {
            if (!far) return;
            float night = 1f - Mathf.Clamp01(Weather.Light);
            float k = night * (0.8f + 0.2f * Mathf.Sin(Time.time * 1.7f));
            far.intensity = Knobs.Get("ring1_zero_far_light", 3f) * k;
            if (farLamp && Application.isPlaying) farLamp.material.SetColor("_EmissionColor", new Color(3f, 1.8f, 0.6f) * k);
        }

        static Transform At(string name, Vector3 fire, float bearingDeg, float m)
        {
            var g = new GameObject(name); g.transform.SetParent(root.transform, false);
            float a = bearingDeg * Mathf.Deg2Rad; var p = fire + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * m;
            p.y = Ground.Y(p) - 0.3f; g.transform.position = p; g.transform.rotation = Quaternion.Euler(0f, bearingDeg * 1.7f, 0f);
            return g.transform;
        }
        static GameObject Box(string name, Transform parent, Vector3 size, Vector3 local, Color c, Vector3 euler)
        {
            var b = Prim.Box(name, parent, size, local, c, false);
            b.transform.localRotation = Quaternion.Euler(euler);
            return b;
        }
    }
}
