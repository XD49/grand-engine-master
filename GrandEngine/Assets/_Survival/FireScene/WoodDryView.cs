using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // DRY-1 (director 12-12): drying shown on the wood itself, no gauge. The snow sitting on a piece is a white cap on its top half
    // (thicker with more snow; it melts away near the fire); wood drying in a fire's heat steams (a thin wisp from the piece itself);
    // the wet/dry tint is in WoodFireRig.ShowWood. The roof stand-in is a plain board on four sticks (a placeholder for the lean-to).
    public sealed class WoodDryView
    {
        readonly Transform root; readonly Material capMat; readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        readonly Dictionary<WoodPiece, Transform[]> caps = new Dictionary<WoodPiece, Transform[]>();
        readonly List<WoodPiece> gone = new List<WoodPiece>();
        readonly ParticleSystem steam; readonly Dictionary<long, float> owe = new Dictionary<long, float>();
        static readonly int BaseId = Shader.PropertyToID("_BaseColor");
        public static readonly Color SnowCol = new Color(0.9f, 0.92f, 0.95f);
        [Tooltip("Snow on wood, kg/m3 (fresh, a bit settled)")] public float capRho = 150f;
        [Tooltip("Steam puffs a second per gram of water a second leaving a piece")] public float puffsPerGs = 6f;

        public WoodDryView(Transform parent)
        {
            root = new GameObject("Wood dry view").transform; root.SetParent(parent, false);
            capMat = new Material(Shader.Find("Universal Render Pipeline/Lit")); capMat.SetFloat("_Smoothness", 0.25f); capMat.SetColor(BaseId, SnowCol);
            steam = MakeSteam(root);
        }
        public Material CapMat => capMat;
        public void Destroy() { if (capMat) Object.Destroy(capMat); if (root) Object.Destroy(root.gameObject); }

        // the snow cap on segment i: the snow's volume spread over the top of the piece (its width about 1.6 radii), at least a few mm to read
        public bool CapPose(WoodPiece p, int i, out Matrix4x4 m)
        {
            m = default; var s = p.S[i];
            if (!(s.SnowKg > 0.002f && s.S == SegState.Cold && !p.Held)) return false;
            var axis = p.B - p.A; float segLen = axis.magnitude / p.S.Length; var flat = new Vector3(axis.x, 0f, axis.z);
            var rot = flat.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(flat.normalized, Vector3.up) : Quaternion.identity;
            float r = WoodFireRig.VisR(p, i), top = 1.6f * r * Mathf.Max(0.05f, segLen), th = Mathf.Clamp(s.SnowKg / (capRho * Mathf.Max(1e-4f, top)), 0.006f, 0.2f);
            m = Matrix4x4.TRS(s.At + Vector3.up * (r * 0.8f + th * 0.5f), rot, new Vector3(1.6f * r * Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(th / 0.04f)), th, segLen * 0.98f));
            return true;
        }
        // draw: the instanced wood (WOOD-DRAW): the rig draws the caps into it (CapPose), here only the steam; null = a cube object per segment
        public void Show(WoodFire w, float dt, Vector2 windToward, float windMs, WoodDraw draw = null)
        {
            if (draw != null && caps.Count > 0) { foreach (var kv in caps) foreach (var tr in kv.Value) if (tr) Object.Destroy(tr.gameObject); caps.Clear(); }
            w.NotThere(caps, gone);
            foreach (var p in gone) { foreach (var tr in caps[p]) if (tr) Object.Destroy(tr.gameObject); caps.Remove(p); }
            var em = new ParticleSystem.EmitParams();
            foreach (var p in w.Pieces)
            {
                if (draw != null && p.Resting) continue; // LAG-MEND-A: asleep: nothing dries on it, no steam
                Transform[] cs = null;
                if (draw == null && !caps.TryGetValue(p, out cs))
                {
                    cs = new Transform[p.S.Length];
                    for (int i = 0; i < cs.Length; i++)
                    {
                        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = "snow on " + p.Kind + " " + p.Id + "/" + i; Object.Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(root, false); go.GetComponent<Renderer>().sharedMaterial = capMat; go.SetActive(false); cs[i] = go.transform;
                    }
                    caps[p] = cs;
                }
                var axis = p.B - p.A; float segLen = axis.magnitude / p.S.Length; var flat = new Vector3(axis.x, 0f, axis.z);
                var rot = flat.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(flat.normalized, Vector3.up) : Quaternion.identity;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var s = p.S[i]; float r = WoodFireRig.VisR(p, i);
                    // the cap: the snow's volume spread over the top of the piece (its width about 1.6 radii), at least a few mm to read
                    if (cs != null)
                    {
                        bool on = CapPose(p, i, out var cm); if (cs[i].gameObject.activeSelf != on) cs[i].gameObject.SetActive(on);
                        if (on) { cs[i].SetPositionAndRotation(cm.GetColumn(3), cm.rotation); cs[i].localScale = cm.lossyScale; }
                    }
                    // steam: water leaving a piece that is not burning (the fire's own steam is FireView's)
                    if (s.S != SegState.Cold || s.DryKgS <= 0f || s.Wet < 0.13f) continue; // dry wood barely steams
                    long key = ((long)p.Id << 8) | (uint)i; owe.TryGetValue(key, out var o); o += s.DryKgS * 1000f * puffsPerGs * dt;
                    int n = Mathf.Min(4, (int)o); o -= n; owe[key] = Mathf.Min(o, 2f);
                    for (int k = 0; k < n; k++)
                    {
                        em.position = s.At + Vector3.up * r + new Vector3(Random.Range(-0.5f, 0.5f) * (axis.x / p.S.Length), 0f, Random.Range(-0.5f, 0.5f) * (axis.z / p.S.Length));
                        em.velocity = new Vector3(windToward.x * windMs * 0.3f, 0.35f, windToward.y * windMs * 0.3f);
                        steam.Emit(em, 1);
                    }
                }
            }
        }

        static ParticleSystem MakeSteam(Transform parent)
        {
            var go = new GameObject("Drying steam"); go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = 1.4f; main.startSpeed = 0f; main.startSize = 0.06f; main.startColor = new Color(0.95f, 0.96f, 1f, 0.3f);
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 600; main.playOnAwake = false;
            var em = ps.emission; em.rateOverTime = 0f; var sh = ps.shape; sh.enabled = false;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 3f));
            var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var rnd = go.GetComponent<ParticleSystemRenderer>();
            var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); var tex = Soft();
            mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex; mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.renderQueue = 3000;
            rnd.sharedMaterial = mat; ps.Play();
            return ps;
        }
        static Texture2D Soft()
        {
            const int N = 32; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "dry steam" };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy)); t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a)); }
            t.Apply(); return t;
        }

        // the roof stand-in: a board w x d at h on four sticks, centred at `at` (on the ground); returns the box under it
        public static Bounds Board(Transform parent, Vector3 at, float yawDeg, float w = 1.4f, float d = 1.0f, float h = 0.9f)
        {
            var go = new GameObject("Dry board (placeholder roof)"); go.transform.SetParent(parent, false); go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yawDeg, 0f));
            var top = GameObject.CreatePrimitive(PrimitiveType.Cube); top.name = "board"; top.transform.SetParent(go.transform, false); top.transform.localPosition = new Vector3(0f, h, 0f); top.transform.localScale = new Vector3(w, 0.04f, d);
            for (int k = 0; k < 4; k++)
            {
                var leg = GameObject.CreatePrimitive(PrimitiveType.Cube); leg.name = "stick " + k; leg.transform.SetParent(go.transform, false);
                leg.transform.localPosition = new Vector3((k % 2 == 0 ? -1f : 1f) * (w * 0.5f - 0.04f), h * 0.5f - 0.3f, (k < 2 ? -1f : 1f) * (d * 0.5f - 0.04f)); leg.transform.localScale = new Vector3(0.04f, h + 0.6f, 0.04f);
            }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            foreach (var rr in go.GetComponentsInChildren<Renderer>()) rr.material.color = new Color(0.42f, 0.4f, 0.37f);
            // the dry box: the board's footprint (axis-aligned around the turned board), up to just under it
            var ext = Quaternion.Euler(0f, yawDeg, 0f); var a = ext * new Vector3(w * 0.5f, 0f, d * 0.5f); var b = ext * new Vector3(w * 0.5f, 0f, -d * 0.5f);
            float hx = Mathf.Max(Mathf.Abs(a.x), Mathf.Abs(b.x)) * 0.9f, hz = Mathf.Max(Mathf.Abs(a.z), Mathf.Abs(b.z)) * 0.9f;
            var bb = new Bounds(); bb.SetMinMax(new Vector3(at.x - hx, at.y - 2f, at.z - hz), new Vector3(at.x + hx, at.y + h - 0.03f, at.z + hz)); return bb;
        }
    }
}
