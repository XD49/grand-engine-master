using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene
{
    // COLD-1 (5), director 13 Dec, grey-box: try A + F first, D + F as the fallback (one switch, `read`).
    //   F (always): frost on the body, rising from the feet as the warmth drops (ColdBody.FrostShown, which lags while warming),
    //     plus a small body figure at the screen's edge only when near death (under edgeUnder %).
    //   A: one plain glass tube in the pack, amber, filled to the warmth (the back bar). No segments, no numbers.
    //   D: the edge body figure always shown, no tube.
    // Added by ColdMannequin to the mannequin; reads the warmth from ColdBody on the wood rig.
    public sealed class ColdBodyFrost : MonoBehaviour
    {
        public enum Read { TubeA, EdgeD }
        [Tooltip("A = the amber tube in the pack (+ the edge figure near death); D = the edge figure always (no tube)")] public Read read = Read.TubeA;
        [Tooltip("F: frost reach at warmth 0, m above the feet (it rises in step with the lost warmth)")] public float frostTopM = 1.75f;
        [Tooltip("F: frost strength (0 = none)")] [Range(0f, 2f)] public float frostStrength = 1f;
        [Tooltip("F: the edge figure shows under this warmth, %")] public float edgeUnder = 30f;
        [Tooltip("The edge figure's height, share of the screen")] public float edgeSize = 0.14f;
        [Tooltip("A: the tube behind the chest bone: back, up, right (m, in the body's frame)")] public Vector3 tubeAt = new Vector3(0.24f, 0.28f, 0f);
        [Tooltip("A: tube length and radius, m")] public Vector2 tubeSize = new Vector2(0.42f, 0.024f);
        [Tooltip("A: the fill's colour (amber, unlit)")] public Color amber = new Color(1f, 0.55f, 0.12f);

        ColdBody cold; AnimRig rig; Animator anim; Transform chest; Walker walker;
        Material frostMat; Renderer[] frosted; Transform tube, fill; Material fillMat, glassMat; Texture2D figure;
        public float FrostH { get; private set; }
        public float TubeShare { get; private set; }
        public bool EdgeShown { get; private set; }
        public string Log { get; private set; } = "";
        bool fitted; float hookT; Vector3 tubeLocal; Quaternion tubeLocalRot = Quaternion.identity;
        public Transform Tube => tube;
        public Transform Fill => fill;
        public Transform Chest => chest;

        void Update()
        {
            if (!cold) cold = FindAnyObjectByType<ColdBody>();
            if (!rig) rig = GetComponent<AnimRig>();
            if (!cold || !rig || !rig.Body) return;
            if (!anim || anim.gameObject != rig.Body.gameObject) Hook();
            if (!walker) { var o = FindAnyObjectByType<OneRig>(); if (o && o.Valley.Player) walker = o.Valley.Player.GetComponent<Walker>(); }
            // fit once the body has stood posed and turned for a second (at the hook it is still in its rest pose and facing)
            if (!fitted && tube && walker && chest && Time.time - hookT > 1f) { fitted = true; FitTube(); }
        }

        void Hook()
        {
            anim = rig.Body.GetComponent<Animator>(); chest = anim && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Chest) : null; if (!chest && anim && anim.isHuman) chest = anim.GetBoneTransform(HumanBodyBones.Spine); if (!chest) chest = rig.Body.transform;
            var sh = Shader.Find("GE/Survival/BodyFrost"); if (!sh) { Log = "no BodyFrost shader"; return; }
            if (!frostMat) frostMat = new Material(sh) { name = "body frost (COLD-1)" };
            var list = new System.Collections.Generic.List<Renderer>(); var sb = new System.Text.StringBuilder();
            foreach (var r in rig.Body.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer || r.transform == tube || (tube && r.transform.IsChildOf(tube))) continue;
                var mats = r.sharedMaterials; if (System.Array.IndexOf(mats, frostMat) >= 0) continue;
                var nm = new Material[mats.Length + 1]; mats.CopyTo(nm, 0); nm[mats.Length] = frostMat; r.sharedMaterials = nm; list.Add(r);
                var mesh = r is SkinnedMeshRenderer smr ? smr.sharedMesh : r.GetComponent<MeshFilter>() ? r.GetComponent<MeshFilter>().sharedMesh : null;
                sb.Append($" {r.name} ({(mesh ? mesh.subMeshCount : 0)} parts)");
            }
            frosted = list.ToArray(); Log = $"frost on {frosted.Length} renderers:{sb}; chest bone {(chest ? chest.name : "none")}";
            if (!tube) MakeTube(); fitted = false; hookT = Time.time;
        }

        void MakeTube()
        {
            tube = new GameObject("Warmth tube (COLD-1 A)").transform; tube.SetParent(transform, false);
            glassMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "tube holder" }; glassMat.color = new Color(0.16f, 0.16f, 0.17f);
            fillMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "tube amber" }; fillMat.color = amber;
            GameObject Part(PrimitiveType t, Material m, string n)
            { var g = GameObject.CreatePrimitive(t); g.name = n; Destroy(g.GetComponent<Collider>()); g.transform.SetParent(tube, false); var r = g.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; return g; }
            // the holder: a dark strip behind the glass, two caps; the fill: an amber rod grown from the bottom
            var back = Part(PrimitiveType.Cube, glassMat, "holder"); back.transform.localScale = new Vector3(tubeSize.y * 3.2f, tubeSize.x + 0.03f, 0.012f); back.transform.localPosition = new Vector3(0f, 0f, tubeSize.y * 1.2f);
            foreach (float e in new[] { -1f, 1f }) { var cap = Part(PrimitiveType.Cylinder, glassMat, "cap"); cap.transform.localScale = new Vector3(tubeSize.y * 2.8f, 0.012f, tubeSize.y * 2.8f); cap.transform.localPosition = new Vector3(0f, e * tubeSize.x * 0.5f, 0f); }
            fill = Part(PrimitiveType.Cylinder, fillMat, "amber").transform;
        }

        void LateUpdate()
        {
            if (!cold || !rig || !rig.Body) return;
            float feet = walker ? walker.transform.position.y : rig.Body.transform.position.y;
            FrostH = frostStrength > 0f ? frostTopM * Mathf.Clamp01(1f - cold.FrostShown / 100f) : 0f;
            if (frostMat) { frostMat.SetFloat("_FeetY", feet); frostMat.SetFloat("_H", FrostH); frostMat.SetColor("_Tint", new Color(0.78f, 0.84f, 0.9f, Mathf.Clamp01(frostStrength))); frostMat.SetFloat("_Lit", Lit()); }
            TubeShare = Mathf.Clamp01(cold.Warmth / 100f);
            bool showTube = read == Read.TubeA && chest && fitted;
            if (tube) tube.gameObject.SetActive(showTube);
            if (showTube && tube)
            {
                // riding on the chest bone (the pack is skinned to it), at the place FitTube found
                tube.SetPositionAndRotation(chest.TransformPoint(tubeLocal), chest.rotation * tubeLocalRot);
                float len = tubeSize.x * TubeShare; fill.gameObject.SetActive(len > 0.002f);
                fill.localScale = new Vector3(tubeSize.y * 2f, len * 0.5f, tubeSize.y * 2f); fill.localPosition = new Vector3(0f, -tubeSize.x * 0.5f + len * 0.5f, 0f);
            }
            EdgeShown = read == Read.EdgeD || cold.Warmth < edgeUnder;
        }

        // the light on the rime: the day's light (blizzard and snowfall dim it), a floor at night; COLD-1 grey-box, no lights of its own
        OneRig one;
        float Lit()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!one || one.Clock == null) return 1f;
            var k = one.Snow ? one.Snow.Weather.Kind : GE.Survival.Snow.WeatherKind.Calm; float wx = k == GE.Survival.Snow.WeatherKind.Blizzard ? 0.8f : 1f;
            return Mathf.Lerp(0.1f, 0.95f, one.Clock.Light) * wx;
        }
        // the tube on the pack's back: the body's own mesh (posed now) searched for its farthest point behind the chest, in a band at the
        // the pack's back, found by casting from behind onto the posed body (baked into a temporary collider) at the tube's top and bottom:
        // the tube lies on the surface it hits, tilted with it, its holder against the pack
        void FitTube()
        {
            var smr = rig.Body.GetComponentInChildren<SkinnedMeshRenderer>(); if (!smr || !chest) return;
            var m = new Mesh(); smr.BakeMesh(m, true);
            var go = new GameObject("tube fit (temporary)"); go.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
            var mc = go.AddComponent<MeshCollider>(); mc.sharedMesh = m; Physics.SyncTransforms();
            var b = Frame(); float h = tubeSize.x * 0.5f; Vector3? top = Hit(tubeAt.y + h), bot = Hit(tubeAt.y - h);
            Vector3? Hit(float up)
            {
                var o = chest.position + b.up * up + b.right * tubeAt.z - b.forward * 1.5f;
                return mc.Raycast(new Ray(o, b.forward), out var hit, 1.5f) ? hit.point : (Vector3?)null;
            }
            Destroy(go); Destroy(m);
            if (top == null || bot == null) { Log += "; tube: the pack was not hit, tube left at its default place"; return; }
            var axis = (top.Value - bot.Value).normalized; var fwd = Vector3.ProjectOnPlane(b.forward, axis).normalized;
            var rot = Quaternion.LookRotation(fwd, axis); var at = (top.Value + bot.Value) * 0.5f - fwd * (tubeSize.y * 1.2f + 0.008f);
            tubeLocal = chest.InverseTransformPoint(at); tubeLocalRot = Quaternion.Inverse(chest.rotation) * rot;
            tubeAt.x = Vector3.Dot(chest.position - at, b.forward);
            Log += $"; tube on the pack: {tubeAt.x:0.00} m behind the chest, {tubeAt.y:+0.00;-0.00} m up, tilted {Vector3.Angle(axis, b.up):0} deg with the pack";
        }
        // the body's facing: the walker's (the body model's own transform may face the other way)
        Transform Frame() => walker ? walker.transform : rig.Body.transform;
        // the edge figure: a plain body outline (bake once), frost filled from the feet to the same share as on the body
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !EdgeShown || !cold) return;
            if (!figure) figure = BakeFigure();
            float h = Screen.height * edgeSize, w = h * 0.5f; var r = new Rect(Screen.height * 0.03f, Screen.height - h - Screen.height * 0.05f, w, h);
            float near = read == Read.EdgeD ? 1f : Mathf.Clamp01((edgeUnder - cold.Warmth) / 5f);
            float pulse = cold.Warmth < 10f ? 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 4f) : 1f;
            var old = GUI.color;
            GUI.color = new Color(0.55f, 0.56f, 0.58f, 0.55f * near); GUI.DrawTexture(r, figure);
            float f = Mathf.Clamp01(FrostH / Mathf.Max(0.01f, frostTopM));
            if (f > 0.001f) { GUI.color = new Color(0.85f, 0.93f, 1f, 0.9f * near * pulse); GUI.DrawTextureWithTexCoords(new Rect(r.x, r.yMax - h * f, w, h * f), figure, new Rect(0f, 0f, 1f, f)); }
            GUI.color = old;
        }
        static Texture2D BakeFigure()
        {
            const int W = 64, H = 128; var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "edge figure" };
            float Cap(Vector2 p, Vector2 a, Vector2 b, float r) { var ab = b - a; float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (p - (a + ab * k)).magnitude - r; }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                float d = Mathf.Min(Mathf.Min(Cap(p, new Vector2(32, 112), new Vector2(32, 112), 9f), Cap(p, new Vector2(32, 96), new Vector2(32, 64), 12f)),
                          Mathf.Min(Mathf.Min(Cap(p, new Vector2(26, 58), new Vector2(24, 6), 5.5f), Cap(p, new Vector2(38, 58), new Vector2(40, 6), 5.5f)),
                                    Mathf.Min(Cap(p, new Vector2(20, 96), new Vector2(13, 62), 4.5f), Cap(p, new Vector2(44, 96), new Vector2(51, 62), 4.5f))));
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - d)));
            }
            t.Apply(); return t;
        }
        void OnDestroy()
        {
            if (frosted != null) foreach (var r in frosted) if (r) { var m = r.sharedMaterials; int i = System.Array.IndexOf(m, frostMat); if (i >= 0) { var l = new System.Collections.Generic.List<Material>(m); l.RemoveAt(i); r.sharedMaterials = l.ToArray(); } }
            if (frostMat) Destroy(frostMat); if (fillMat) Destroy(fillMat); if (glassMat) Destroy(glassMat); if (figure) Destroy(figure);
        }
    }
}
