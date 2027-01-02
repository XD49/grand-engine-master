using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>A dodged attack answers, whoever made it: a short whoosh, a cold flash at his body and a ring of snow. Stand-ins; no slow motion (the world is shared)</summary>
    public sealed class DodgeSign : MonoBehaviour
    {
        const float FlashS = 0.14f, FlashMost = 20f; static DodgeSign one; Light lamp; float left;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => one = null;
        public static void Need() { if (one) return; var g = new GameObject("dodge sign"); one = g.AddComponent<DodgeSign>(); one.lamp = g.AddComponent<Light>(); one.lamp.type = LightType.Point; one.lamp.color = new Color(0.75f, 0.88f, 1f); one.lamp.range = 5f; one.lamp.shadows = LightShadows.None; one.lamp.enabled = false; }
        void OnEnable() => Dodge.Dodged += Show; void OnDisable() => Dodge.Dodged -= Show;
        void Show(int player, Vector3 at, string by) { transform.position = at + Vector3.up * 0.6f; left = FlashS; lamp.enabled = true; lamp.intensity = FlashMost; Sfx.Play("axe_whoosh", at, 1f, 1.35f); FightBits.Ring(at + Vector3.up * 0.3f, 0.5f, 16, 4f); }
        void Update() { if (left <= 0f) return; left -= Time.deltaTime; lamp.intensity = FlashMost * Mathf.Clamp01(left / FlashS); if (left <= 0f) lamp.enabled = false; }
    }
}
