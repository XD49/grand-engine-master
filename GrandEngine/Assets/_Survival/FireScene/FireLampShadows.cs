using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using GE.Survival.One;

namespace GE.Survival.FireScene
{
    // COLD-1 fix 4: the fire's light is blocked by walls, the body, trunks and terrain. Each fire has one point lamp ("Firelight",
    // made by FireView) and it cast no shadow, so it lit the snow behind the wind wall. Here the lamps nearest the player
    // (at most maxShadowed) cast soft shadows; the rest stay shadowless (a shadowed point lamp draws the scene 6 times).
    // The lamps are found by name, so FireView is not touched.
    // The look's fake bounce under each fire (FakeBounce, a shadowless light under the snow) is dimmed while a wall or the ground
    // stands between the fire and the player, so the snow behind the wall does not glow from it either. A held burning stick
    // (the torch) is a fire with its own lamp, so it takes one of the shadowed places when it is among the nearest.
    [DefaultExecutionOrder(1000)]
    public sealed class FireLampShadows : MonoBehaviour
    {
        [Tooltip("Fire lamps that cast shadows at once (the nearest to the player)")] [Range(0, 4)] public int maxShadowed = 2;
        [Tooltip("Not used: URP ignores Light.shadowResolution (PC1 warning spam 12-13); the size is the URP asset's additional-light tier")] public LightShadowResolution resolution = LightShadowResolution.Medium;
        [Tooltip("Shadow near plane, m (keeps the logs right under the lamp from blacking out the snow)")] public float nearPlane = 0.3f;
        [Tooltip("Off = every fire lamp shadowless (the old look, for the cost check)")] public bool shadowsOn = true;
        [Tooltip("Lamps are re-ranked this often, s")] public float every = 0.25f;
        [Tooltip("HARD-1 C11 (director 12-13: \"my shadow rotation follows my camera rotation\" at dusk): a lamp this near the player's chest (the torch in the hand, held toward the view) casts no shadow, m")] public float ownLampM = 1.6f;
        [Tooltip("The fake bounce under a fire hidden from the player by a wall or the ground keeps this share")] [Range(0f, 1f)] public float hiddenBounce = 0.25f;

        public int Shadowed { get; private set; }
        public int Lamps { get; private set; }
        OneRig one; float nextT; readonly List<Light> lamps = new List<Light>(), bounces = new List<Light>(); readonly Dictionary<Light, bool> hidden = new Dictionary<Light, bool>();
        public int BouncesHidden { get; private set; }

        void LateUpdate()
        {
            Rank();
            Pick();
            // after FakeBounce has set its light this frame
            if (!shadowsOn) { BouncesHidden = 0; return; }
            int h = 0;
            foreach (var b in bounces) if (b && b.enabled && hidden.TryGetValue(b, out bool hid) && hid) { b.intensity *= hiddenBounce; h++; }
            BouncesHidden = h;
        }

        // FIRE-SHADOW-RANK-1: with its switch on, the two brightest real fires, every frame
        readonly FireShadowPick pick = new FireShadowPick();
        bool picking;
        void Pick()
        {
            bool on = FireShadowRules.On && shadowsOn;
            if (picking && !on) pick.Clear();
            picking = on;
            var player = one && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform : null;
            if (!on || !player) return;
            pick.Step(player.position, player.position + Vector3.up * 1.3f, ownLampM, nearPlane, Time.deltaTime);
            Shadowed = pick.Casting;
        }

        void Rank()
        {
            if (Time.time < nextT) return; nextT = Time.time + every;
            if (!one) one = FindAnyObjectByType<OneRig>();
            var player = one && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform : null; if (!player) return;
            lamps.Clear();
            bounces.Clear(); hidden.Clear();
            foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            {
                if (l.type != LightType.Point) continue;
                if (l.name == "Firelight") lamps.Add(l);
            }
            // the bounces are DontSave objects, which FindObjectsByType skips (the gate counted 0): reach them through their FakeBounce
            foreach (var fb in FindObjectsByType<FakeBounce>(FindObjectsSortMode.None)) if (fb.name == "Firelight" && fb.Bounce) bounces.Add(fb.Bounce);
            // a bounce sits under its fire: is a wall or the ground between that fire and the player's chest?
            var chest = player.position + Vector3.up * 1.3f;
            foreach (var b in bounces)
            {
                var from = b.transform.position + Vector3.up * 1.2f; var d = chest - from; float len = d.magnitude; bool hid = false;
                if (len > 0.5f && Physics.Raycast(from, d / len, out var hit, len - 0.3f, ~0, QueryTriggerInteraction.Ignore)) hid = !hit.transform.IsChildOf(player);
                hidden[b] = hid;
            }
            Lamps = lamps.Count;
            if (picking) return;
            var at = player.position; lamps.Sort((a, b) => (a.transform.position - at).sqrMagnitude.CompareTo((b.transform.position - at).sqrMagnitude));
            int n = 0;
            foreach (var l in lamps)
            {
                // a lamp in the hand swings with the view: the body's shadow would turn with the camera once the sun fades
                bool own = (l.transform.position - chest).magnitude < ownLampM;
                bool on = shadowsOn && !own && n < maxShadowed && l.enabled && l.intensity > 0.01f && (l.transform.position - at).magnitude < l.range + 20f;
                l.shadows = on ? LightShadows.Soft : LightShadows.None;
                if (on) { l.shadowNearPlane = nearPlane; l.shadowStrength = 1f; l.shadowBias = 0.05f; l.shadowNormalBias = 0.4f; n++; }
            }
            Shadowed = n; Lamps = lamps.Count;
        }

        void OnDisable() { foreach (var l in lamps) if (l) l.shadows = LightShadows.None; }
    }
}
