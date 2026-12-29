using UnityEngine;

namespace GE.Survival.Swarm
{
    // The core on his back, as it is seen. enemy.ice_blue_glow OFF: as before (a ball 0.32 m wide at a fixed place behind him, a lamp of 6 m).
    // ON (home, 29 Dec): a small warm glow that sits on his back and goes with his body: the whole glow is sleeper.carried_glow_m wide. After the body (200).
    [DefaultExecutionOrder(900)]
    public sealed class SwarmCarried : MonoBehaviour
    {
        const float BallShare = 0.45f, FromChestM = 0.13f; // the ball's share of the glow's width; from the chest bone to the ball's middle: half sunk in his back (at 0.2 the pictures showed it hang free behind him)
        public SwarmSleeper Of; public Animator Body { get; private set; } bool small; Material mat; Light lamp; float look;
        public float WideM { get; private set; } public float ShouldersM { get; private set; } // read-outs
        void Awake() { mat = GetComponent<Renderer>().sharedMaterial; lamp = GetComponentInChildren<Light>(); }
        /// <summary>hdr, lampColor: its colours now (warm, or blue with sleeper.carried_core_warm 0); flash: 0..1 just after a beat</summary>
        public void Show(Color hdr, Color lampColor, float flash, bool dark)
        {
            if (lamp) lamp.color = lampColor; var s = Of.settings;
            if (small != SwarmGlow.IceBlue) { small = SwarmGlow.IceBlue; if (!small) { transform.localPosition = new Vector3(0f, 1.25f, -0.32f); transform.localRotation = Quaternion.identity; transform.localScale = Vector3.one * 0.32f; if (lamp) lamp.range = 6f; } }
            if (!small) { mat.SetColor("_EmissionColor", hdr * (dark ? 0f : 1.5f + flash * 10f)); if (lamp) lamp.intensity = dark ? 0f : 0.4f + flash * 8f; return; }
            float k = dark ? 0f : s.carriedGlowStrength; WideM = s.carriedGlowM; transform.localScale = Vector3.one * (WideM * BallShare);
            mat.SetColor("_EmissionColor", hdr * (k * (0.6f + flash))); if (lamp) { lamp.range = 1.5f; lamp.intensity = k * (0.1f + flash * 0.4f); } // a beat still shows, on the core itself
            SwarmGlow.Soft(transform, hdr, 1f / BallShare, k * (1f + flash));
        }
        void LateUpdate()
        {
            if (!small || !transform.parent) return;
            if (!Body && Time.unscaledTime >= look) { look = Time.unscaledTime + 0.5f; foreach (var a in transform.parent.GetComponentsInChildren<Animator>()) if (a.isHuman) Body = a; }
            Transform B(HumanBodyBones b) => Body.GetBoneTransform(b); var up = Vector3.up; var back = -transform.parent.forward; var at = transform.parent.position + up * 1.3f;
            if (Body)
            {
                var chest = B(HumanBodyBones.UpperChest); if (!chest) chest = B(HumanBodyBones.Chest); if (!chest) chest = B(HumanBodyBones.Spine); var hips = B(HumanBodyBones.Hips); var l = B(HumanBodyBones.LeftUpperArm); var r = B(HumanBodyBones.RightUpperArm);
                if (chest && hips && l && r) { at = chest.position; ShouldersM = (r.position - l.position).magnitude; var b = Vector3.Cross(chest.position - hips.position, r.position - l.position); if (b.sqrMagnitude > 1e-6f) back = b.normalized; }
            }
            transform.position = at + back * FromChestM;
        }
    }
}
