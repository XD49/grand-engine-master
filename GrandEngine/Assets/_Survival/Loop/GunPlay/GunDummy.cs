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
        public static int Kills, HitsTaken, WeakHits; public static float LastDmg; // GUN-PLAY-2: the last hit's damage (the gate reads the drawbacks with it)
        public float maxHp = 20f, respawnS = 4f, leanPerHitDeg = 9f, leanMaxDeg = 30f, leanBackDegS = 40f;
        public float Hp { get; private set; }
        public bool Down => downT >= 0f;
        public float DownAt => downT;
        public Vector3 Home;
        public int PathKind; public float PathM = 1.5f, SpeedMs = 1f, Phase; public Vector3 PathAxis = Vector3.right; // 0 circle, 1 back and forth, 2 rush at the player
        public static System.Func<Vector3> PlayerAt; // GUN-PLAY-2: they face the shooter (the eye toward the gun); rushers run at this
        public bool Rusher => PathKind == 2;
        public bool Parked { get; private set; } // a rusher between waves: hidden, no colliders
        public void Park(bool on) { Parked = on; foreach (var r in rends) r.enabled = !on; foreach (var c in cols) c.enabled = !on && !Down; }
        public void Rush(Vector3 from) { downT = -1f; Hp = maxHp; leanDeg = 0f; Park(false); foreach (var c in cols) c.enabled = true; rb.position = from; transform.position = from; Home = from; }
        public System.Func<float, float, float> GroundAt;

        Rigidbody rb; Renderer[] rends; Collider[] cols; MaterialPropertyBlock mpb; static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        Color baseC = new Color(0.46f, 0.45f, 0.43f), flashC = new Color(1f, 0.95f, 0.85f);
        float flashT = -9f, flashK = 1f, leanDeg, downT = -1f, fallK; Vector3 leanAxis = Vector3.right; float t;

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
            if (Down || Parked) return;
            HitsTaken++; if (weakPoint) WeakHits++;
            Hp -= dmg; flashT = Time.time; LastDmg = dmg;
            // GUN-PLAY-2 (director): a weak hit looks weak: the flash's strength and the lean go by the damage (a plain pistol hit = 10 = full)
            flashK = Mathf.Clamp01(dmg / 10f);
            var away = transform.position - point; away.y = 0f; if (away.sqrMagnitude < 1e-4f) away = -transform.forward;
            leanAxis = Vector3.Cross(Vector3.up, away.normalized); leanDeg = Mathf.Min(leanMaxDeg, leanDeg + leanPerHitDeg * Mathf.Clamp(dmg / 10f, 0.15f, 2f) * (weakPoint ? 1.6f : 1f));
            if (Hp <= 0f) { downT = Time.time; fallK = 0f; Kills++; foreach (var c in cols) c.enabled = false; }
        }

        public static float GnawDps = 4f, Gnaws; // GRID-1: one rusher's damage a second on a wall; the seconds spent gnawing (all)
        const float BodyR = 0.35f;
        static GE.Survival.Core.IBreakCell WallAt(Vector3 p)
        {
            foreach (var c in GE.Survival.Core.BreakCells.All)
            {
                if (c == null || !c.Blocking) continue; var b = c.Bounds; b.Expand(new Vector3(BodyR * 2f, 4f, BodyR * 2f));
                if (b.Contains(new Vector3(p.x, b.center.y, p.z))) return c;
            }
            return null;
        }
        public Vector3 Centre => transform.position + Vector3.up * 1.0f;

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (Down)
            {
                fallK = Mathf.Min(1f, fallK + dt / 0.45f);
                if (!Rusher && Time.time - downT > respawnS) { downT = -1f; Hp = maxHp; leanDeg = 0f; foreach (var c in cols) c.enabled = true; }
            }
            else if (!Parked)
            {
                t += dt;
                float w = SpeedMs / Mathf.Max(0.2f, PathM);
                Vector3 p;
                if (PathKind == 2 && PlayerAt != null)
                {
                    var to = PlayerAt() - rb.position; to.y = 0f; var step = to.sqrMagnitude > 1e-4f ? to.normalized * Mathf.Min(to.magnitude, SpeedMs * dt) : Vector3.zero;
                    // a dense crowd, not one body: a small push from the other rushers
                    foreach (var o in All) if (o != this && o.Rusher && !o.Down && !o.Parked) { var d = rb.position - o.rb.position; d.y = 0f; float m = d.magnitude; if (m < 0.75f && m > 1e-3f) step += d / m * (0.75f - m) * 0.5f; }
                    p = rb.position + step;
                    // GRID-1: a standing wall cell (Core.BreakCells) stops a rusher; it gnaws it (Damage) until it breaks
                    var wall = WallAt(p); if (wall != null) { p = rb.position; wall.Damage(GnawDps * dt); Gnaws += dt; }
                }
                else
                {
                    Vector3 off = PathKind == 0 ? new Vector3(Mathf.Cos(t * w + Phase), 0f, Mathf.Sin(t * w + Phase)) * PathM : PathAxis.normalized * (Mathf.Sin(t * w + Phase) * PathM);
                    p = Home + off;
                }
                if (GroundAt != null) p.y = GroundAt(p.x, p.z);
                var face = PlayerAt != null ? PlayerAt() - p : p - rb.position; face.y = 0f;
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
            float k = Mathf.Clamp01(1f - (Time.time - flashT) / (0.06f + 0.1f * flashK)) * (0.25f + 0.75f * flashK);
            // the damage state: the body goes rust-dark as its hp falls (stays between flashes)
            var hurt = Color.Lerp(baseC, new Color(0.42f, 0.2f, 0.15f), 1f - Mathf.Clamp01(Hp / maxHp));
            var c = Down ? baseC * 0.6f : Color.Lerp(hurt, flashC, k);
            for (int i = 0; i < rends.Length; i++) { if (rends[i].name == "eye") continue; rends[i].GetPropertyBlock(mpb); mpb.SetColor(BaseColor, c); rends[i].SetPropertyBlock(mpb); }
        }
    }
}
