using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.GunPlay
{
    // GUN-PLAY-1: a grey-box target that walks a small path and answers a hit (Core's IHit, Coder 4's interface):
    //   seen: it flashes pale, leans away from the hit (more per hit), and at 0 hp tips over; it stands up again at home after respawnS
    //   the eye (a small glowing sphere on the head, collider named "eye") is the weak point
    // Moved by a kinematic body (MovePosition), so the shots' casts see where it is now.
    [RequireComponent(typeof(Rigidbody))]
    public sealed class GunDummy : MonoBehaviour, IHit
    {
        public static readonly List<GunDummy> All = new List<GunDummy>();
        public static int Kills, HitsTaken, WeakHits;
        public float maxHp = 40f, respawnS = 4f, leanPerHitDeg = 9f, leanMaxDeg = 30f, leanBackDegS = 40f;
        public float Hp { get; private set; }
        public bool Down => downT >= 0f;
        public Vector3 Home;
        public int PathKind; public float PathM = 1.5f, SpeedMs = 1f, Phase; public Vector3 PathAxis = Vector3.right; // 0 circle, 1 back and forth
        public System.Func<float, float, float> GroundAt;

        Rigidbody rb; Renderer[] rends; Collider[] cols; MaterialPropertyBlock mpb; static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        Color baseC = new Color(0.46f, 0.45f, 0.43f), flashC = new Color(1f, 0.95f, 0.85f);
        float flashT = -9f, leanDeg, downT = -1f, fallK; Vector3 leanAxis = Vector3.right; float t;

        public static GunDummy Make(Transform parent, Vector3 home, Material body, Material eye)
        {
            var go = new GameObject("dummy"); go.transform.SetParent(parent, false); go.transform.position = home;
            var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            Part(go.transform, PrimitiveType.Capsule, "body", new Vector3(0f, 0.85f, 0f), new Vector3(0.5f, 0.85f, 0.4f), body);
            Part(go.transform, PrimitiveType.Sphere, "head", new Vector3(0f, 1.82f, 0f), Vector3.one * 0.34f, body);
            Part(go.transform, PrimitiveType.Sphere, "eye", new Vector3(0f, 1.84f, 0.15f), Vector3.one * 0.11f, eye);
            var d = go.AddComponent<GunDummy>(); d.Home = home; return d;
        }
        static void Part(Transform p, PrimitiveType k, string name, Vector3 at, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(k); g.name = name; g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        void Awake() { rb = GetComponent<Rigidbody>(); rends = GetComponentsInChildren<Renderer>(); cols = GetComponentsInChildren<Collider>(); mpb = new MaterialPropertyBlock(); Hp = maxHp; }
        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public void Hit(float dmg, Vector3 point, bool weakPoint)
        {
            if (Down) return;
            HitsTaken++; if (weakPoint) WeakHits++;
            Hp -= dmg; flashT = Time.time;
            var away = transform.position - point; away.y = 0f; if (away.sqrMagnitude < 1e-4f) away = -transform.forward;
            leanAxis = Vector3.Cross(Vector3.up, away.normalized); leanDeg = Mathf.Min(leanMaxDeg, leanDeg + leanPerHitDeg * (weakPoint ? 1.6f : 1f));
            if (Hp <= 0f) { downT = Time.time; fallK = 0f; Kills++; foreach (var c in cols) c.enabled = false; }
        }

        public Vector3 Centre => transform.position + Vector3.up * 1.0f;

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (Down)
            {
                fallK = Mathf.Min(1f, fallK + dt / 0.45f);
                if (Time.time - downT > respawnS) { downT = -1f; Hp = maxHp; leanDeg = 0f; foreach (var c in cols) c.enabled = true; }
            }
            else
            {
                t += dt;
                float w = SpeedMs / Mathf.Max(0.2f, PathM);
                Vector3 off = PathKind == 0 ? new Vector3(Mathf.Cos(t * w + Phase), 0f, Mathf.Sin(t * w + Phase)) * PathM : PathAxis.normalized * (Mathf.Sin(t * w + Phase) * PathM);
                var p = Home + off; if (GroundAt != null) p.y = GroundAt(p.x, p.z);
                var face = (p - rb.position); face.y = 0f;
                rb.MovePosition(p);
                leanDeg = Mathf.MoveTowards(leanDeg, 0f, leanBackDegS * dt);
                var yaw = face.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(face.normalized) : rb.rotation;
                rb.MoveRotation(Quaternion.AngleAxis(leanDeg, leanAxis) * Quaternion.Euler(0f, yaw.eulerAngles.y, 0f));
                return;
            }
            rb.MoveRotation(Quaternion.AngleAxis(Mathf.SmoothStep(0f, 85f, fallK) + leanDeg * (1f - fallK), leanAxis) * Quaternion.Euler(0f, rb.rotation.eulerAngles.y, 0f));
        }

        void Update()
        {
            float k = Mathf.Clamp01(1f - (Time.time - flashT) / 0.12f);
            var c = Down ? baseC * 0.6f : Color.Lerp(baseC, flashC, k);
            for (int i = 0; i < rends.Length; i++) { if (rends[i].name == "eye") continue; rends[i].GetPropertyBlock(mpb); mpb.SetColor(BaseColor, c); rends[i].SetPropertyBlock(mpb); }
        }
    }
}
