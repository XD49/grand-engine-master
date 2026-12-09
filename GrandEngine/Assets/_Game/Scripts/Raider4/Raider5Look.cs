using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-5b: what the Raider5 model adds on the Raider4Rig walk (behind ring1_raider5): Art's textures on the imported materials,
    // the eye's own pulsing glow, and the ring (one rigid part) turning slowly; over the stab's windup (the orange tell) it spins up
    // to raider5_ring_fast_dps, then spins down over raider5_ring_down_s. No new damage, no new sound.
    public class Raider5Look
    {
        static Material body, ring, eye; static int ver = -1, pulseFrame = -1;
        Transform ringT; Quaternion ringRest; Vector3 axis; float angle, spd = -1f;
        public float Spin => spd;          // deg/s now (tests)
        public Transform Ring => ringT;

        public static Raider5Look Make(Transform root)
        {
            Mats(root);
            var L = new Raider5Look { ringT = Find(root, "Ring") };
            if (L.ringT) { L.ringRest = L.ringT.localRotation; L.axis = Quaternion.Inverse(L.ringT.rotation) * Vector3.up; } // the model stands unrotated here: world up = the spin axis
            return L;
        }

        static void Mats(Transform root)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++) if (ms[i]) ms[i] = Pick(ms[i]);
                r.sharedMaterials = ms;
            }
        }

        static Material Pick(Material m)
        {
            if (ver != Knobs.Version) { ver = Knobs.Version; eye = null; }
            string n = m.name;
            if (n.Contains("Eye"))
            {
                if (!eye)
                {
                    eye = new Material(m) { name = "Raider5 eye" }; eye.SetTexture("_BaseMap", Tex("Raider5_atlas_512")); eye.SetColor("_BaseColor", Color.white);
                    eye.EnableKeyword("_EMISSION"); eye.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    eye.SetTexture("_EmissionMap", Tex("Raider5_eye_emit_256")); Pulse();
                }
                return eye;
            }
            if (n.Contains("Ring")) { if (!ring) { ring = new Material(m) { name = "Raider5 ring" }; ring.SetTexture("_BaseMap", Tex("Raider5_ring_128")); ring.SetColor("_BaseColor", Color.white); } return ring; }
            if (!body) { body = new Material(m) { name = "Raider5 body" }; body.SetTexture("_BaseMap", Tex("Raider5_atlas_512")); body.SetColor("_BaseColor", Color.white); }
            return body;
        }

        static Texture2D Tex(string n) { var t = Resources.Load<Texture2D>("Raider5/" + n); if (!t) Debug.LogWarning("Raider5Look: no Resources/Raider5/" + n); return t; }

        // the eye glows raider4_eye_* (the same colour as the Raider4 eye), its strength pulsing between raider5_eye_pulse_min and 1
        // of raider4_eye_glow at raider5_eye_pulse_hz; one shared material, so every raider's eye pulses together (once a frame)
        static void Pulse()
        {
            if (!eye) return;
            float hz = Knobs.Get("raider5_eye_pulse_hz", 0.8f), lo = Mathf.Clamp01(Knobs.Get("raider5_eye_pulse_min", 0.45f));
            float k = Mathf.Lerp(lo, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * hz * 2f * Mathf.PI));
            var c = new Color(Knobs.Get("raider4_eye_r", 1f), Knobs.Get("raider4_eye_g", 0.3f), Knobs.Get("raider4_eye_b", 0.05f));
            eye.SetColor("_EmissionColor", c * Knobs.Get("raider4_eye_glow", 2.5f) * k);
        }

        public void Tick(float dt, Raider4Rig rig)
        {
            if (pulseFrame != Time.frameCount) { pulseFrame = Time.frameCount; Pulse(); }
            if (!ringT) return;
            float slow = Knobs.Get("raider5_ring_slow_dps", 40f), fast = Knobs.Get("raider5_ring_fast_dps", 1440f);
            if (spd < 0f) spd = slow;
            if (rig.Stabbing) spd = Mathf.Max(spd, Mathf.Lerp(slow, fast, Mathf.Clamp01(rig.StabT / Mathf.Max(0.01f, Raider4Rig.KN.stab_windup_s))));
            else spd = Mathf.MoveTowards(spd, slow, Mathf.Abs(fast - slow) / Mathf.Max(0.01f, Knobs.Get("raider5_ring_down_s", 0.8f)) * dt);
            angle = (angle + spd * dt) % 360f;
            ringT.localRotation = ringRest * Quaternion.AngleAxis(angle, axis);
        }

        static Transform Find(Transform t, string n) { if (t.name == n) return t; foreach (Transform c in t) { var f = Find(c, n); if (f) return f; } return null; }
    }
}
