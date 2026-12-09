using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // ART-IN-1 (Coder 3): Art's batch 1 base models in place of the grey boxes. ONE switch, ring1_art_base (ships 0 = the grey boxes
    // exactly), and one knob per model (ring1_art_homeheat / _hopper / _bunk / _scrap / _pick, 1 = use it) so any one can fall back.
    // The files are copies in Resources/Base (tools/coder/art_in_copy.sh copies them again from ArtSource when Art makes new versions
    // with the same names). One URP Lit material per model with its atlas, as the turret has; the FBX's own materials are not used.
    public static class BaseArt
    {
        // stable names: tools/coder/art_in_copy.sh copies Art's newest version under these (Base/<Part>/VERSION.txt says which)
        public const string HomeHeatRes = "Base/HomeHeat/HomeHeat", HopperRes = "Base/Hopper/Hopper", BunkRes = "Base/Bunk/Bunk",
            ScrapRes = "Base/ScrapPile/ScrapPile", PickRes = "Base/Pick/Pick";
        public const string HomeHeat = "homeheat", Hopper = "hopper", Bunk = "bunk", Scrap = "scrap", Pick = "pick";

        public static bool On => Knobs.Get("ring1_art_base", 0f) > 0.5f;
        public static bool Use(string part) => On && Knobs.Get("ring1_art_" + part, 1f) > 0.5f;

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        public static void ClearCache() => mats.Clear(); // tests

        // the model, skinned with its atlas, or null (switch off, the model's knob 0, or the file missing: the caller keeps its grey box)
        public static GameObject Make(string part, string res, string atlas, Transform parent)
        {
            if (!Use(part)) return null;
            var m = Resources.Load<GameObject>(res); if (!m) { Debug.LogWarning("ART-IN-1: missing " + res); return null; }
            var go = Object.Instantiate(m, parent, false); go.name = "Art_" + m.name; // not the grey box names (Find("Bunk") etc. stay the grey boxes)
            var mat = Mat(res + "_" + atlas, res + "_" + atlas, null);
            if (mat) Skin(go, mat);
            return go;
        }
        // one lit material per atlas (and emission mask); shared by every copy of the model
        public static Material Mat(string key, string atlasRes, string emitRes, Color? emit = null)
        {
            if (mats.TryGetValue(key, out var m) && m) return m;
            var sh = Shader.Find("Universal Render Pipeline/Lit"); var tex = Resources.Load<Texture2D>(atlasRes);
            if (!sh || !tex) return null;
            Filter(tex);
            m = new Material(sh) { name = "ART1_" + System.IO.Path.GetFileName(atlasRes) };
            m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", new Color(Albedo, Albedo, Albedo, 1f));
            m.SetFloat("_Metallic", Metallic); m.SetFloat("_Smoothness", Smooth); // ART-IN-2: was 0.3 / 0.25 (steel went near-black under a white sky)
            if (emitRes != null)
            {
                var e = Resources.Load<Texture2D>(emitRes);
                if (e) { Filter(e); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; m.SetTexture("_EmissionMap", e); m.SetColor("_EmissionColor", emit ?? Color.white); }
            }
            mats[key] = m; return m;
        }
        // ring1_art_bilinear: 0 = Point (the team's PS2 look, as the Master and the raiders), 1 = Bilinear; mipmaps as imported
        public static bool Bilinear => Knobs.Get("ring1_art_bilinear", 0f) > 0.5f;
        public static float Metallic => Mathf.Clamp01(Knobs.Get("ring1_art_metallic", 0.1f));
        public static float Albedo => Mathf.Max(0f, Knobs.Get("ring1_art_albedo", 1f)) * WashMul; // a lift on Art's albedo (1 = as painted)
        public static float WashMul = 1f; // LOOK-3: LookWash's albedo lift (1 = none)
        public static float Smooth => Mathf.Clamp01(Knobs.Get("ring1_art_smooth", 0.2f));
        public static void Refilter() { foreach (var m in mats.Values) if (m) { m.SetFloat("_Metallic", Metallic); m.SetFloat("_Smoothness", Smooth); m.SetColor("_BaseColor", new Color(Albedo, Albedo, Albedo, 1f)); } Refilter0(); }
        static void Refilter0() { foreach (var m in mats.Values) if (m) { Filter(m.GetTexture("_BaseMap")); if (m.HasTexture("_EmissionMap")) Filter(m.GetTexture("_EmissionMap")); } }
        public static void Filter(Texture t) { if (t) t.filterMode = Bilinear ? FilterMode.Bilinear : FilterMode.Point; }
        // a part that shows an amount k (0..1) between two of Art's anchor nodes (the hopper's fill, the home heat's coal):
        // position lerps empty -> full, scale (0.6+0.4k, 0.6+0.4k, max(k, 0.05)) on the node's own axes (Z = up inside the model),
        // hidden at 0. Without the anchors it only scales its height from where it stands (v01 hopper).
        public static void Amount(Transform part, Vector3 scale0, Vector3 pos0, Transform empty, Transform full, float k)
        {
            if (!part) return;
            k = Mathf.Clamp01(k); part.gameObject.SetActive(k > 0f); if (k <= 0f) return;
            if (empty && full)
            {
                part.localPosition = Vector3.Lerp(part.parent.InverseTransformPoint(empty.position), part.parent.InverseTransformPoint(full.position), k);
                float w = 0.6f + 0.4f * k; part.localScale = Vector3.Scale(scale0, new Vector3(w, w, Mathf.Max(k, 0.05f)));
            }
            else { part.localPosition = pos0; part.localScale = new Vector3(scale0.x, scale0.y, scale0.z * k); }
        }
        public static void Skin(GameObject go, Material m)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = m; r.sharedMaterials = ms; }
        }
        // the pick in the right hand (origin = grip, handle up its +Y, spike +Z once the Z-up import is turned). Made while the body
        // is still in its bind pose: the offset puts the handle along the body's forward and the spike down from there, so the
        // Chop clip swings it with the hand. Hidden until mining. PickTip = PICK_Tip (where a hit lands).
        public static Transform PickTip;
        public static GameObject MakePick(Transform hand, Transform body)
        {
            if (!hand || !body || !Use(Pick)) return null;
            var holder = new GameObject("Pick").transform; holder.SetParent(hand, false);
            var go = Make(Pick, PickRes, "atlas_128", holder); // keeps the FBX root's own turn (Z-up to Y-up) under the holder
            if (!go) { Object.Destroy(holder.gameObject); return null; }
            holder.localPosition = Vector3.zero; holder.localScale = Vector3.one / Mathf.Max(1e-4f, hand.lossyScale.x);
            holder.rotation = Quaternion.LookRotation(-body.up, body.forward); // the spike (+Z) down, the handle (+Y) forward
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
            PickTip = Node(go.transform, "PICK_Tip");
            holder.gameObject.SetActive(false);
            return holder.gameObject;
        }
        // an unseen collider where the grey shape stood (the models come without colliders; walking into the bunk / pile stays the same)
        public static GameObject Blocker(string name, Transform parent, PrimitiveType t, Vector3 scale, Vector3 localPos)
        {
            var go = GameObject.CreatePrimitive(t); go.name = name;
            Object.DestroyImmediate(go.GetComponent<MeshRenderer>()); Object.DestroyImmediate(go.GetComponent<MeshFilter>());
            go.transform.SetParent(parent, false); go.transform.localScale = scale; go.transform.localPosition = localPos;
            return go;
        }
        // a node anywhere under the model (Art's names: HH_FuelNeedle, HOP_Fill, BUNK_Use, SCR_Make, PICK_Tip ...)
        public static Transform Node(Transform root, string name)
        {
            if (!root) return null; if (root.name == name) return root;
            foreach (Transform c in root) { var f = Node(c, name); if (f) return f; }
            return null;
        }
    }
    // ART-IN-1: the hopper's view when its model is on (the grey box stays a ChestView, Hopper.Make picks). HOP_Fill grows up from
    // its base with the fill share, hidden when empty, tinted by the ore on top; HOP_BeltOut faces the hopper's Front (+Z at dir 0).
    public class HopperView : View
    {
        Chest C => (Chest)b;
        public GameObject Art; public Transform Fill, BeltOut, PourIn, FillEmpty, FillFull, Mark, MarkEmpty, MarkFull;
        Renderer fillR; MaterialPropertyBlock mpb; int seen = -1, seenN = -1; Vector3 fill0, fillP0;
        protected override void Build()
        {
            Art = BaseArt.Make(BaseArt.Hopper, BaseArt.HopperRes, "atlas_512", transform);
            if (!Art) { Prim.Box("Box", transform, new Vector3(1.4f, 1.1f, 1.4f), new Vector3(0, 0.55f, 0), new Color(0.45f, 0.32f, 0.2f)); return; }
            Transform N(string n) => BaseArt.Node(Art.transform, n);
            Fill = N("HOP_Fill"); BeltOut = N("HOP_BeltOut"); PourIn = N("HOP_PourIn");
            FillEmpty = N("HOP_FillEmpty"); FillFull = N("HOP_FillFull"); Mark = N("HOP_LevelMark"); MarkEmpty = N("HOP_LevelMarkEmpty"); MarkFull = N("HOP_LevelMarkFull");
            if (Fill) { fill0 = Fill.localScale; fillP0 = Fill.localPosition; fillR = Fill.GetComponent<Renderer>(); mpb = new MaterialPropertyBlock(); }
            Draw(0f);
        }
        public static float FillK(Chest c) => c == null ? 0f : Mathf.Clamp01(c.items.Count / (float)Mathf.Max(1, c.Limit));
        protected override void Draw(float dt)
        {
            if (!Fill || (seen == C.Version && seenN == C.items.Count)) return; // Pour adds without a Version bump: watch the count too
            seen = C.Version; seenN = C.items.Count;
            float k = FillK(C);
            // v01b rule (Hopper_s1_v01b_numbers.json): the pile sinks toward HOP_FillEmpty and narrows as it empties; the level mark
            // slides between its two anchors (it stays shown when empty, at the bottom)
            BaseArt.Amount(Fill, fill0, fillP0, FillEmpty, FillFull, k);
            if (Mark && MarkEmpty && MarkFull) Mark.position = Vector3.Lerp(MarkEmpty.position, MarkFull.position, k);
            if (k > 0f && fillR) { fillR.GetPropertyBlock(mpb); mpb.SetColor("_BaseColor", Ore.Color(C.items[C.items.Count - 1])); fillR.SetPropertyBlock(mpb); }
        }
    }
}
