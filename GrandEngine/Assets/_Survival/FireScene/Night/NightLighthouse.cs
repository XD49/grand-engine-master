using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene
{
    // NIGHT-1 (Lead 12-13): the lighthouse as its own object, not part of the L look: a pole, a lamp head that glows, a spot light that
    // sweeps round and meets the snow hitM out, and a faint beam in the air. Day and night: the light and the beam scale with the dark
    // (1 - daylight), the glowing head is always there (the way-back mark also by day).
    public sealed class NightLighthouse : MonoBehaviour
    {
        [Tooltip("Pole height, m")] public float height = 9f;
        [Tooltip("Sweep, deg/s")] public float sweepDegS = 9f;
        [Tooltip("The beam meets the snow this far out, m")] public float hitM = 30f;
        [Tooltip("Spot light at full dark: intensity, range, angle")] public float intensity = 900f, range = 90f, angle = 14f;
        [Tooltip("Beam in the air: alpha at full dark, length m")] public float beamAlpha = 0.08f, beamM = 45f;
        public Color colour = new Color(1f, 0.93f, 0.78f);
        [System.NonSerialized] public float Dark = 1f; // 0 day .. 1 night (the scene sets it)
        [System.NonSerialized] public float Yaw;
        Light lamp; Transform head, turn; Material headMat, beamMat; MeshRenderer beam; Mesh cone;

        public void Build(Vector3 groundAt)
        {
            transform.position = groundAt;
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder); pole.name = "pole"; Destroy(pole.GetComponent<Collider>());
            pole.transform.SetParent(transform, false); pole.transform.localPosition = Vector3.up * height * 0.5f; pole.transform.localScale = new Vector3(0.35f, height * 0.5f, 0.35f);
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var pm = new Material(lit) { name = "Lighthouse pole" }; pm.SetColor("_BaseColor", new Color(0.3f, 0.3f, 0.31f)); pole.GetComponent<MeshRenderer>().sharedMaterial = pm;
            var hd = GameObject.CreatePrimitive(PrimitiveType.Sphere); hd.name = "lamp head"; Destroy(hd.GetComponent<Collider>()); head = hd.transform;
            head.SetParent(transform, false); head.localPosition = Vector3.up * (height + 0.3f); head.localScale = Vector3.one * 0.7f;
            headMat = new Material(lit) { name = "Lighthouse lamp" }; headMat.SetColor("_BaseColor", colour); headMat.EnableKeyword("_EMISSION");
            hd.GetComponent<MeshRenderer>().sharedMaterial = headMat; hd.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            turn = new GameObject("turn").transform; turn.SetParent(transform, false); turn.localPosition = head.localPosition;
            var lg = new GameObject("lamp"); lg.transform.SetParent(turn, false);
            lamp = lg.AddComponent<Light>(); lamp.type = LightType.Spot; lamp.color = colour; lamp.range = range; lamp.spotAngle = angle; lamp.innerSpotAngle = angle * 0.5f; lamp.shadows = LightShadows.None;
            float tip = Mathf.Atan2(height + 0.3f, Mathf.Max(1f, hitM)) * Mathf.Rad2Deg; lg.transform.localRotation = Quaternion.Euler(tip, 0f, 0f);
            // the beam: a long thin cone, additive, faint
            var bg = new GameObject("beam"); bg.transform.SetParent(lg.transform, false);
            cone = Cone(20); bg.AddComponent<MeshFilter>().sharedMesh = cone; beam = bg.AddComponent<MeshRenderer>(); beam.shadowCastingMode = ShadowCastingMode.Off; beam.receiveShadows = false;
            bg.transform.localScale = new Vector3(Mathf.Tan(angle * 0.5f * Mathf.Deg2Rad) * beamM, Mathf.Tan(angle * 0.5f * Mathf.Deg2Rad) * beamM, beamM);
            beamMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "Lighthouse beam" };
            beamMat.SetFloat("_Surface", 1f); beamMat.SetFloat("_Blend", 2f); beamMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            beamMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); beamMat.SetInt("_DstBlend", (int)BlendMode.One); beamMat.SetInt("_ZWrite", 0); beamMat.SetInt("_Cull", 0); beamMat.renderQueue = 3000;
            beam.sharedMaterial = beamMat;
        }
        void Update()
        {
            if (!lamp) return;
            Yaw = Mathf.Repeat(Yaw + sweepDegS * Time.deltaTime, 360f); turn.localRotation = Quaternion.Euler(0f, Yaw, 0f);
            lamp.intensity = intensity * Dark; lamp.enabled = Dark > 0.02f;
            headMat.SetColor("_EmissionColor", colour * Mathf.Lerp(1.5f, 6f, Dark));
            var c = colour; c.a = beamAlpha * Dark; beamMat.SetColor("_BaseColor", c); beam.enabled = Dark > 0.02f;
        }
        void OnDestroy() { foreach (var o in new Object[] { headMat, beamMat, cone }) if (o) Destroy(o); }
        // unit cone: tip at 0, base radius 1 at z 1; alpha fades along it (vertex colour)
        static Mesh Cone(int n)
        {
            var v = new Vector3[n + 1]; var col = new Color[n + 1]; var t = new int[n * 3]; v[0] = Vector3.zero; col[0] = Color.white;
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; v[i + 1] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 1f); col[i + 1] = new Color(1f, 1f, 1f, 0f); t[i * 3] = 0; t[i * 3 + 1] = i + 1; t[i * 3 + 2] = (i + 1) % n + 1; }
            var m = new Mesh { name = "lighthouse beam", vertices = v, colors = col, triangles = t }; m.RecalculateBounds(); m.bounds = new Bounds(Vector3.forward * 0.5f, Vector3.one * 3f); return m;
        }
    }
}
