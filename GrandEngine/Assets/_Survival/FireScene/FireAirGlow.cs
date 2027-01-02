using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.FireScene.FireAirGlowSheetRows))]

namespace GE.Survival.FireScene
{
    public sealed class FireAirGlowSettings
    {
        // a fire of this many kW or more draws no lit air; from half of it up it fades out
        public float mostKw = 5f;
    }

    // FIRE-LIGHT-FIX-1 (the director, 2 Jan: "every large campfire.. have a glowy orange ball above it"). The ball is the night look's lit air
    // (look.forest_airglow), drawn at each lamp: at the fire's lamp, 0.9 m and more over the wood, and again at the high far lamp of
    // fire.light_follows_warmth. On: none at the far lamp, none at a big fire, and a small fire's or a torch's sits in its flame. Only what is
    // drawn in the air: no lamp is changed. Off (fire.no_air_ball,0): lit air at every lamp, as before.
    public static class FireAirGlow
    {
        public static bool On = true;
        public static FireAirGlowSettings S { get; private set; } = new FireAirGlowSettings();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { On = true; S = new FireAirGlowSettings(); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Listen() { LampAir.Own = Air; }

        public static float Share(float kw, float mostKw) => mostKw <= 0f ? 0f : 1f - Mathf.InverseLerp(0.5f * mostKw, mostKw, kw);

        static void Air(Light lamp, ref Vector3 at, ref float share)
        {
            if (!On) return;
            var up = lamp.transform.parent;
            if (!up || !up.TryGetComponent<FireView>(out var v)) return;
            if (lamp != v.Lamp) { share = 0f; return; }
            share = Share(v.KwShown, S.mostKw);
            if (share > 0f && TorchTip.Flame(v, out var f)) at = f;
        }
    }

    // FIRE-LIGHT-FIX-1 (the director, 2 Jan: "can we link the point light to the end of the torch please ?"). The night look held a torch's lamp at
    // a set place beside the body (LookTest.torchOut). On: the lamp is in the torch's own flame, each torch by itself, whoever holds it.
    // One stick burning alone on the ground (dropped, thrown): over its burning end; the height stays the night look's, a lamp lower than that
    // burns a white disc into the snow. Off (fire.torch_light_at_tip,0): beside the body, as before.
    public static class TorchTip
    {
        public static bool On = true;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { On = true; }

        /// <summary>The middle of a fire's flames as they are drawn this frame</summary>
        public static bool Flame(FireView v, out Vector3 at)
        {
            at = Vector3.zero; float w = 0f;
            foreach (var f in v.Feet) { float k = Mathf.Max(1e-4f, f.Kw); at += f.At * k; w += k; }
            if (w <= 0f) return false;
            at = at / w + Vector3.up * 0.06f; return true;
        }
        public static bool InHand(Light lamp) => On && View(lamp, out var v) && v.Held && v.Feet.Count > 0;
        /// <summary>Puts the lamp at the torch's burning end. False: it is no torch (or off), the caller places it</summary>
        public static bool Place(Light lamp)
        {
            if (!On || !View(lamp, out var v) || (!v.Held && v.Feet.Count != 1) || !Flame(v, out var at)) return false;
            if (!v.Held) at.y = lamp.transform.position.y;
            lamp.transform.position = at; return v.Held;
        }
        static bool View(Light lamp, out FireView v) { v = null; var up = lamp.transform.parent; return up && up.TryGetComponent(out v); }
    }

    static class FireAirGlowSheetRows
    {
        static void Rows()
        {
            Where<FireAirGlowSettings>(Live);
            H<FireAirGlowSettings>("fire.air_glow_most_kw", s => s.mostKw, (s, v) => s.mostKw = v);
            SwStatic("fire.no_air_ball", () => FireAirGlow.On, v => FireAirGlow.On = v);
            SwStatic("fire.torch_light_at_tip", () => TorchTip.On, v => TorchTip.On = v);
        }
        static IEnumerable<FireAirGlowSettings> Live() { yield return FireAirGlow.S; }
    }
}
