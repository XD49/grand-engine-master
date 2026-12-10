using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Anim
{
    // TEX-2 part 2 (K in Survival_Anim): the props in a row beside the character, on the ground to the character's right. K cycles
    // hidden -> (a) same density (every prop at the character's px/m at 1024, as near as a power of two gets) -> (b) the old ladder
    // (character 1024, props 512) -> hidden. A prop whose source is too small for its size keeps the source and says so on screen
    // ("needs N px, source has M"): nothing is upscaled. Each prop shows its name, texture size and px/m over it.
    public sealed class DensityRow : MonoBehaviour
    {
        public TexDensitySet Set;
        public AnimRig Rig;
        public int Mode { get; private set; } // 0 hidden, 1 same density, 2 old ladder
        public string ModeName => Mode == 0 ? "hidden" : Mode == 1 ? $"(a) same density: every prop at the character's {Set.target:0} px/m" : $"(b) old ladder: character {Set.bodySize}, props {Set.ladderProp}";
        public bool ShowLabels = true;

        public sealed class Placed { public DensityItem Item; public GameObject Go; public Material Mat; public DensityMath.Pick Pick; public float Px; public Bounds Box; public Vector3 Stand; }
        public readonly List<Placed> Row = new List<Placed>();
        Vector3 along;

        public void Cycle() => SetMode((Mode + 1) % 3);
        public void SetMode(int m)
        {
            Mode = m;
            if (Mode > 0 && Row.Count == 0) { var p = Rig.Valley.Player.transform; Build(p.position + Flat(p.right) * 1.0f, Flat(p.right), p.eulerAngles.y); }
            foreach (var r in Row) if (r.Go) r.Go.SetActive(Mode > 0);
            Apply();
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }

        // lays the row from `start` along `dir`, each prop turned by `yaw`, standing on the valley's ground; between two props
        // there is room for the character (Stand = where it stands beside prop i, on the near side)
        public void Build(Vector3 start, Vector3 dir, float yaw)
        {
            Clear(); along = Flat(dir); var g = Rig.Valley.Ground; var sh = Shader.Find("Universal Render Pipeline/Lit");
            float at = 0f;
            foreach (var it in Set.items)
            {
                if (it == null || !it.model || !it.source) continue;
                var go = Instantiate(it.model); go.name = "Density: " + it.name;
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * go.transform.rotation;
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) Destroy(c);
                var mat = new Material(sh) { name = "TEX2 " + it.name }; mat.SetColor("_BaseColor", Color.white); mat.SetFloat("_Metallic", 0.1f); mat.SetFloat("_Smoothness", 0.2f); // the game's BaseArt look
                Material skip = null;
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    bool other = !string.IsNullOrEmpty(it.skipNode) && r.name.Contains(it.skipNode);
                    if (other && skip == null) { skip = new Material(mat) { name = "TEX2 " + it.name + " " + it.skipNode }; skip.SetTexture("_BaseMap", it.skipTexture); }
                    var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = other ? skip : mat; r.sharedMaterials = ms;
                }
                var b = Bounds(go); float half = Mathf.Abs(Vector3.Dot(b.extents, new Vector3(Mathf.Abs(along.x), 0f, Mathf.Abs(along.z))));
                at += half; var c0 = start + along * at; float y = g.SurfaceHeight(c0.x, c0.z);
                go.transform.position += new Vector3(c0.x - b.center.x, y - b.min.y, c0.z - b.center.z);
                var stand = start + along * (at - half - Set.gap * 0.5f); stand.y = g.SurfaceHeight(stand.x, stand.z);
                Row.Add(new Placed { Item = it, Go = go, Mat = mat, Box = Bounds(go), Stand = stand });
                at += half + Set.gap;
            }
            Apply();
        }

        public void Clear() { foreach (var r in Row) if (r.Go) Destroy(r.Go); Row.Clear(); }
        void OnDestroy() => Clear();

        static Bounds Bounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>(); var b = rs.Length > 0 ? rs[0].bounds : new Bounds(go.transform.position, Vector3.zero);
            foreach (var r in rs) b.Encapsulate(r.bounds); return b;
        }

        // the textures for the mode: the character at its size, every prop at its pick
        public void Apply()
        {
            if (Mode > 0) Rig.SetTexPx(Set.bodySize);
            foreach (var r in Row)
            {
                var it = r.Item;
                r.Pick = DensityMath.Choose(it.SourcePx, it.pxAtSource, Set.target, Mode != 2, Set.ladderProp);
                var t = it.At(r.Pick.Have); r.Mat.SetTexture("_BaseMap", t);
                r.Px = DensityMath.At(it.pxAtSource, it.SourcePx, Mathf.Max(t.width, t.height));
            }
        }

        public float BodyPx => DensityMath.At(Set.bodyPxAtSource, Set.bodySource, Set.bodySize);
        public string Label(Placed r) => $"{r.Item.name}\n{r.Item.At(r.Pick.Have).width}x{r.Item.At(r.Pick.Have).height} px, {r.Px:0} px/m" + (r.Pick.Short ? $"\nneeds {r.Pick.Want} px, source has {r.Pick.Have}" : "");

        GUIStyle style;
        void OnGUI()
        {
            if (Mode == 0 || !ShowLabels || !Rig || !Rig.ShowHud) return;
            var cam = Rig.Valley.Camera ? Rig.Valley.Camera.Cam : Camera.main; if (!cam) return;
            if (style == null) { style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperCenter, fontSize = 13 }; style.normal.textColor = Color.white; }
            foreach (var r in Row) Box(cam, new Vector3(r.Box.center.x, r.Box.max.y + 0.15f, r.Box.center.z), Label(r), r.Pick.Short);
            if (Rig.Body) { var p = Rig.Body.transform.position + Vector3.up * 2.0f; Box(cam, p, $"character\n{Set.bodySize} px, {BodyPx:0} px/m", false); }
        }
        void Box(Camera cam, Vector3 world, string text, bool warn)
        {
            var s = cam.WorldToScreenPoint(world); if (s.z <= 0f) return;
            float sx = s.x * Screen.width / Mathf.Max(1f, cam.pixelWidth), sy = Screen.height - s.y * Screen.height / Mathf.Max(1f, cam.pixelHeight);
            var size = style.CalcSize(new GUIContent(text)); var c = GUI.color; if (warn) GUI.color = new Color(1f, 0.75f, 0.4f);
            GUI.Box(new Rect(sx - size.x / 2f, sy - size.y, size.x, size.y), text, style); GUI.color = c;
        }
    }
}
