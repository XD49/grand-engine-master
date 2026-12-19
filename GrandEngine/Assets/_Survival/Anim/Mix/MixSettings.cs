using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-1 (director 12-20, all player animation redone from Mixamo): the numbers of the new body. The clip table is measured by
    // MixImport (each clip's own ground speed and length); the rest are the feel numbers the bench's sliders change on a Play copy.
    [CreateAssetMenu(menuName = "Survival/Mix (ANIM-1) settings")]
    public sealed class MixSettings : ScriptableObject
    {
        [System.Serializable] public sealed class Clip { public string name; public float vx, vz, length; public float Speed => Mathf.Sqrt(vx * vx + vz * vz); }

        public GameObject body;                       // Mannequin_v03.prefab (Humanoid; only the 41 bones are read, so the mesh may change)
        public List<Clip> clips = new List<Clip>();   // measured: the body's speed over the ground in its own frame, m/s, and the clip's length, s

        [Header("Stride")]
        [Tooltip("Playback may slow to this and speed to this to keep the feet on the ground")] public float minRate = 0.55f;
        public float maxRate = 1.35f;
        [Tooltip("The walk clip alone is kept up to this playback (quicker steps) before the run blends in; the blend eases back to 1 at the run")] public float walkStretch = 1.2f;
        [Tooltip("Direction and gait follow the real velocity with these time constants, s")] public float dirSmoothS = 0.10f, gaitSmoothS = 0.18f;
        [Tooltip("Moving from this speed, m/s")] public float moveFrom = 0.15f;
        [Tooltip("Cross-fades, s")] public float fadeS = 0.2f;

        [Header("Facing")]
        [Tooltip("The body turns to the aim this fast while it moves, deg/s")] public float faceDegS = 540f;
        [Tooltip("Standing: the feet stay till the aim is this far round, deg; then a turn step")] public float turnAtDeg = 55f;
        [Tooltip("Standing twisted more than this, deg, for this long, s: a turn step squares the feet up")] public float settleDeg = 18f, settleS = 0.7f;
        [Tooltip("A turn step lasts this share of its clip")] public float turnShare = 0.75f;
        [Tooltip("Standing twist: this share of the angle goes into the spine")] public float twistShare = 1f;

        [Header("Aim")]
        [Tooltip("Share of the camera pitch on spine, chest, upper chest")] public float pitchSpine = 0.25f, pitchChest = 0.35f, pitchUpper = 0.4f;
        [Tooltip("Share of the pitch the body takes when not aiming (rifle at the ready)")] public float pitchRelaxed = 0.45f;
        [Tooltip("Aiming (RMB): the upper body takes the aiming pose by this much while moving")] public float aimLayer = 1f;
        [Tooltip("Aim in and out, s")] public float aimS = 0.18f;

        [Header("Rifle (measured from the aiming pose by MixImport)")]
        public Vector3 gripPos; public Quaternion gripRot = Quaternion.identity;   // the rifle in the right hand's frame
        public Vector3 leftPos; public Quaternion leftRot = Quaternion.identity;   // the left wrist in the rifle's frame
        [Tooltip("Left hand held on the fore-end by this much")] public float leftHand = 1f;
        public float rifleLength = 0.9f;
        [Tooltip("Art's finger poses over the clips' open hands: 0 the clip's own fingers, 1 the grip (rifle) or relaxed (no rifle) pose")] public float handPose = 1f;
        [Tooltip("Fingers close and open in, s")] public float gripS = 0.15f;
        [Tooltip("The left wrist's place is lowered by this under the fore-end, m (the cupped fingers must not sink into it)")] public float leftDown = 0f;
        [Tooltip("Aiming: the spine turns by this, deg, so the rifle's line is on the aim (the pose stands bladed)")] public float aimYawFix;

        [Header("Bench only")]
        [Tooltip("Crouched: this share of the walk speed")] public float crouchShare = 0.8f;
        [Tooltip("Hop (J): this high, m, in this long, s")] public float hopM = 0.45f, hopS = 0.6f;
        [Tooltip("The body follows the capsule's height with this time constant, s (steps)")] public float ySmoothS = 0.07f;
        [Tooltip("Falling from this long off the ground, s")] public float fallAfterS = 0.18f;

        public Clip Find(string n) { foreach (var c in clips) if (c.name == n) return c; return null; }
        public static readonly string[] Dirs = { "forward", "forward right", "right", "backward right", "backward", "backward left", "left", "forward left" };
        public static readonly string[] Gaits = { "walk", "run", "sprint", "walk crouching" };
        public static Vector2 DirPos(int d) { float a = d * 45f * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }

        // the speed the feet cover at playback 1 for gait g (0 walk, 1 run, 2 sprint, 3 crouch), going at `deg` clockwise from the
        // body's front. A blend's children run in step (their lengths blend), so its speed is (sum w v D) / (sum w D).
        public float Natural(float g, float deg)
        {
            deg = Mathf.Repeat(deg, 360f); int d0 = Mathf.FloorToInt(deg / 45f) % 8, d1 = (d0 + 1) % 8; float fd = deg / 45f - Mathf.Floor(deg / 45f);
            int g0 = Mathf.Clamp(Mathf.FloorToInt(g), 0, 3), g1 = g0 >= 2 ? g0 : g0 + 1; float fg = g0 >= 2 ? 0f : Mathf.Clamp01(g - g0);
            float L = 0f, D = 0f;
            void Add(int gi, int di, float w) { var c = Find(Gaits[gi] + " " + Dirs[di]); if (c == null || w <= 0f) return; L += w * c.Speed * c.length; D += w * c.length; }
            Add(g0, d0, (1f - fg) * (1f - fd)); Add(g0, d1, (1f - fg) * fd);
            if (g0 < 2) { Add(g1, d0, fg * (1f - fd)); Add(g1, d1, fg * fd); }
            return D > 1e-4f ? L / D : 0f;
        }

        // the gait (0..2) for a speed going at deg: the walk clip alone up to walkStretch x its speed, then the walk-run blend whose
        // feet cover the speed at a playback easing from walkStretch back to 1 at the run, then run to sprint at playback 1
        public float GaitFor(float speed, float deg)
        {
            float st = Mathf.Max(1f, walkStretch), n0 = Natural(0f, deg), n1 = Natural(1f, deg), n2 = Natural(2f, deg);
            if (speed <= n0 * st) return 0f;
            if (speed < n1) { float lo = 0f, hi = 1f; for (int i = 0; i < 14; i++) { float m = (lo + hi) * 0.5f; if (Natural(m, deg) * Mathf.Lerp(st, 1f, m) < speed) lo = m; else hi = m; } return (lo + hi) * 0.5f; }
            if (speed < n2) { float lo = 0f, hi = 1f; for (int i = 0; i < 14; i++) { float m = (lo + hi) * 0.5f; if (Natural(1f + m, deg) < speed) lo = m; else hi = m; } return 1f + (lo + hi) * 0.5f; }
            return 2f;
        }
    }
}
