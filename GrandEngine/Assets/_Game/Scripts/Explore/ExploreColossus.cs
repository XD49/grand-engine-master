using UnityEngine;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-4: something colossal beyond the fog. One huge upright shape on four long thin legs that walks slowly round the walker at
    // explore_colossus_far_m, along the edge of sight. It never comes close: when the walker closes in it strides away faster than
    // the walker runs, and it never hurts anyone. A mood test, not an enemy. Stand-in boxes; every number is an explore_colossus_* knob.
    public class ExploreColossus
    {
        public Vector3 Pos; public float Yaw, Speed, H; public Transform Root, Head;
        ExploreWorld W; Transform body; readonly Transform[] thigh = new Transform[4], shin = new Transform[4];
        readonly Vector3[] foot = new Vector3[4], from = new Vector3[4]; readonly bool[] air = new bool[4];
        float phase, turn = 1f;
        static readonly float[] Order = { 0f, 0.5f, 0.75f, 0.25f }; // front left, front right, back left, back right: one foot in the air at a time
        static float C(string k) => K("colossus_" + k);

        public static ExploreColossus Make(Transform parent, ExploreWorld w, Material dark, Vector3 at, float yaw)
        {
            var c = new ExploreColossus { W = w, H = Mathf.Max(10f, C("h_m")), Pos = at, Yaw = yaw, Speed = C("v") };
            c.Root = new GameObject("Colossus").transform; c.Root.SetParent(parent);
            float h = c.H; c.body = new GameObject("Body").transform; c.body.SetParent(c.Root);
            Transform Box(Transform on, Vector3 p, Vector3 s)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); var col = g.GetComponent<Collider>();
                if (Application.isPlaying) Object.Destroy(col); else Object.DestroyImmediate(col);
                g.transform.SetParent(on, false); g.transform.localPosition = p; g.transform.localScale = s; g.GetComponent<Renderer>().sharedMaterial = dark;
                g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform;
            }
            // the body's origin is the hips. An upright trunk, narrow shoulders, a thin neck and a small head: tall, not wide
            Box(c.body, new Vector3(0f, h * 0.13f, 0f), new Vector3(h * 0.13f, h * 0.26f, h * 0.09f));
            Box(c.body, new Vector3(0f, h * 0.27f, 0f), new Vector3(h * 0.2f, h * 0.035f, h * 0.07f));
            Box(c.body, new Vector3(0f, h * 0.32f, 0f), new Vector3(h * 0.03f, h * 0.08f, h * 0.03f));
            c.Head = Box(c.body, new Vector3(0f, h * 0.36f, h * 0.012f), new Vector3(h * 0.065f, h * 0.045f, h * 0.075f));
            foreach (float sx in new[] { -1f, 1f }) Box(c.body, new Vector3(sx * h * 0.1f, h * 0.1f, 0f), new Vector3(h * 0.014f, h * 0.36f, h * 0.014f)).localRotation = Quaternion.Euler(0f, 0f, sx * 4f); // two long things that hang
            for (int i = 0; i < 4; i++)
            {
                c.thigh[i] = Box(c.Root, Vector3.zero, Vector3.one); c.shin[i] = Box(c.Root, Vector3.zero, Vector3.one);
                c.foot[i] = c.Ground(c.Rest(i));
            }
            c.Pose(); return c;
        }

        Quaternion Rot => Quaternion.Euler(0f, Yaw, 0f);
        Vector3 Ground(Vector3 p) => new Vector3(p.x, W.Ground(p.x, p.z), p.z);
        Vector3 Hip(int i) => new Vector3((i % 2 == 0 ? -1f : 1f) * H * 0.055f, 0f, (i < 2 ? 1f : -1f) * H * 0.035f);
        Vector3 Rest(int i) => Pos + Rot * new Vector3((i % 2 == 0 ? -1f : 1f) * H * 0.15f, 0f, (i < 2 ? 1f : -1f) * H * 0.12f);

        // put it somewhere at once (the capture tool): feet under it, no stride half done
        public void Place(Vector3 at, float yaw) { Pos = at; Yaw = yaw; for (int i = 0; i < 4; i++) { foot[i] = Ground(Rest(i)); air[i] = false; } Pose(); }

        // one step of the walk. walker = where the walker stands (the colossus keeps its distance from it)
        public void Tick(float dt, Vector3 walker)
        {
            float far = C("far_m"), min = Mathf.Min(far - 1f, C("min_m")), v = C("v"), stride = Mathf.Max(1f, H * C("stride"));
            var to = Pos - walker; to.y = 0f; float d = Mathf.Max(0.01f, to.magnitude); var rad = to / d; var tan = new Vector3(-rad.z, 0f, rad.x) * turn;
            float push = Mathf.Clamp((far - d) / Mathf.Max(1f, far - min), -1f, 1f); // over 0: the walker is closer than it likes
            var want = (tan * (1f - Mathf.Abs(push)) + rad * push * 1.2f).normalized;
            Speed = Mathf.Lerp(v, Mathf.Max(v, C("flee_v")), Mathf.Clamp01(push));
            Yaw = Mathf.MoveTowardsAngle(Yaw, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg, C("turn_dps") * dt);
            var step = Rot * Vector3.forward * Speed * dt;
            // it may turn only so fast: if it faces the wrong way while the walker is close, it backs straight off instead of walking in
            if (push > 0f && Vector3.Dot(step, rad) < Speed * dt * push) step = rad * Speed * dt;
            Pos += step; phase += Speed * dt / stride;
            for (int i = 0; i < 4; i++)
            {
                float u = Mathf.Repeat(phase + Order[i], 1f) / 0.25f; // the first quarter of its cycle is the swing
                if (u < 1f)
                {
                    if (!air[i]) { air[i] = true; from[i] = foot[i]; }
                    var end = Ground(Rest(i) + Rot * Vector3.forward * stride * 0.375f); float s = u * u * (3f - 2f * u);
                    foot[i] = Vector3.Lerp(from[i], end, s) + Vector3.up * H * C("lift") * Mathf.Sin(Mathf.PI * u);
                }
                else air[i] = false;
            }
            Pose();
        }

        void Pose()
        {
            float gy = 0f; for (int i = 0; i < 4; i++) gy += W.Ground(foot[i].x, foot[i].z) * 0.25f;
            Pos.y = gy; float hipY = H * 0.62f, l = H * 0.36f, w = H * C("leg_w");
            var hips = new Vector3(Pos.x, gy + hipY + Mathf.Sin(phase * 4f * Mathf.PI) * H * 0.006f, Pos.z);
            body.SetPositionAndRotation(hips, Rot * Quaternion.Euler(2f, 0f, 0f));
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = hips + Rot * Hip(i), b = foot[i], ab = b - a; float d = Mathf.Min(ab.magnitude, 2f * l - 0.01f); var along = ab.normalized;
                var pole = Rot * new Vector3(i % 2 == 0 ? -1f : 1f, 0.35f, i < 2 ? 0.5f : -0.5f); pole = (pole - along * Vector3.Dot(pole, along)).normalized;
                var knee = a + along * d * 0.5f + pole * Mathf.Sqrt(Mathf.Max(0f, l * l - d * d * 0.25f)); // the knee stands out and up
                Bar(thigh[i], a, knee, w); Bar(shin[i], knee, a + along * d, w * 0.8f);
            }
        }
        static void Bar(Transform t, Vector3 a, Vector3 b, float w)
        {
            var d = b - a; t.SetPositionAndRotation((a + b) * 0.5f, d.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(d) : Quaternion.identity);
            t.localScale = new Vector3(w, w, d.magnitude + w * 0.5f);
        }
    }
}
