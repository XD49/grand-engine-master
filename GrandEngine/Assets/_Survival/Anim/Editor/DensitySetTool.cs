using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Anim.EditorTools
{
    // TEX-2 part 2: GE/Anim/Make density set. Measures the props the game imports now (Resources copies of Art's files: a hand
    // tool, a crate, the scrap pile, the campfire, the bench, the sledge, the field burner, the drill) and the default body: px/m
    // at the source size from the mesh (UV area against world area, per triangle, area-weighted). Then makes every smaller power
    // of two of each atlas (TexSizes.MakeSizes, never upscaled) and wires the set into AnimSettings.density.
    public static class DensitySetTool
    {
        public const string Dir = "Assets/_Survival/Anim/TexDensity", SetPath = Dir + "/TexDensitySet.asset";
        const string R = "Assets/_Survival/Anim/DensityProps/Resources/";

        // name, model, atlas, renderers to leave out (own texture), that texture
        static readonly (string name, string model, string atlas, string skip, string skipTex)[] Props =
        {
            ("Pick (hand tool)", "Base/Pick/Pick.fbx", "Base/Pick/Pick_atlas_128.png", null, null),
            ("Supply crate", "Props/SupplyCrateA/SupplyCrateA.fbx", "Props/SupplyCrateA/SupplyCrateA_atlas.png", null, null),
            ("Campfire", "Props/CampfireA/CampfireA.fbx", "Props/CampfireA/CampfireA_atlas.png", "Ember", "Props/CampfireA/CAMP_Ember_albedo_64.png"),
            ("Field burner", "Props/FieldBurnerA/FieldBurnerA.fbx", "Props/FieldBurnerA/FieldBurnerA_atlas.png", null, null),
            ("Bench", "Props/BenchA/BenchA.fbx", "Props/BenchA/BenchA_atlas.png", null, null),
            ("Sledge", "Props/SledgeA/SledgeA.fbx", "Props/SledgeA/SledgeA_atlas.png", null, null),
            ("Scrap pile", "Base/ScrapPile/ScrapPile.fbx", "Base/ScrapPile/ScrapPile_atlas_256.png", null, null),
            ("Drill (building)", "Props/DrillA/DrillA.fbx", "Props/DrillA/DrillA_atlas.png", null, null),
        };
        static readonly int[] Pow2 = { 32, 64, 128, 256, 512, 1024, 2048 };

        [MenuItem("GE/Anim/Make density set")]
        public static void Make()
        {
            var s = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath);
            if (!s) { Debug.LogError("DensitySet: no AnimSettings"); return; }
            System.IO.Directory.CreateDirectory(Dir);
            var set = AssetDatabase.LoadAssetAtPath<TexDensitySet>(SetPath);
            if (!set) { set = ScriptableObject.CreateInstance<TexDensitySet>(); AssetDatabase.CreateAsset(set, SetPath); }
            var items = new List<DensityItem>();
            foreach (var p in Props)
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(R + p.model); var src = AssetDatabase.LoadAssetAtPath<Texture2D>(R + p.atlas);
                if (!model || !src) { Debug.LogError($"DensitySet: missing {p.model} or {p.atlas}"); continue; }
                var it = new DensityItem { name = p.name, model = model, source = src, skipNode = p.skip, skipTexture = p.skipTex != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(R + p.skipTex) : null };
                it.pxAtSource = Measure(model, src, p.skip, out it.pxP10, out it.pxP90, out float area, out it.sizeM);
                it.sizes = TexSizes.MakeSizes(src, Pow2, Dir + "/Sizes").Where(t => t).OrderBy(t => t.width).ToArray();
                items.Add(it);
                Debug.Log($"DensitySet: {p.name}: {src.width}x{src.height}, {it.pxAtSource:0} px/m (p10-p90 {it.pxP10:0}-{it.pxP90:0}), surface {area:0.00} m2, size {it.sizeM.x:0.00} x {it.sizeM.y:0.00} x {it.sizeM.z:0.00} m, {it.sizes.Length} smaller copies");
            }
            set.items = items.ToArray();
            // the character: the default body's lighter base colour (the 2048 source), measured on its rest-pose mesh
            var body = s.bodies.FirstOrDefault(b => b != null && b.name == s.defaultBody);
            if (body != null && body.prefab && body.light)
            {
                set.bodySource = Mathf.Max(body.light.width, body.light.height);
                set.bodyPxAtSource = Measure(body.prefab, body.light, null, out float p10, out float p90, out float area, out var size);
                Debug.Log($"DensitySet: body {body.name}: {set.bodySource} px source = {set.bodyPxAtSource:0} px/m (p10-p90 {p10:0}-{p90:0}), at {set.bodySize}: {DensityMath.At(set.bodyPxAtSource, set.bodySource, set.bodySize):0} px/m; surface {area:0.00} m2");
            }
            EditorUtility.SetDirty(set); s.density = set; EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
        }

        // px/m over every renderer of the model (with the asset root's own turn and scale, as the game instantiates it), except those named `skip`; read from the imported mesh data (the editor can read it: Read/Write is not needed)
        static float Measure(GameObject model, Texture2D tex, string skip, out float p10, out float p90, out float area, out Vector3 size)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); var b = new Bounds(); bool any = false;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (!string.IsNullOrEmpty(skip) && r.name.Contains(skip)) continue;
                Mesh m = r is SkinnedMeshRenderer sk ? sk.sharedMesh : r.GetComponent<MeshFilter>() ? r.GetComponent<MeshFilter>().sharedMesh : null;
                if (!m) continue;
                var mv = m.vertices; var mu = m.uv; if (mu == null || mu.Length != mv.Length) continue;
                var toRoot = r.transform.localToWorldMatrix; // the asset's own root turn and scale count (the game keeps them)
                int o = v.Count;
                foreach (var p in mv) { var w = toRoot.MultiplyPoint3x4(p); v.Add(w); if (!any) { b = new Bounds(w, Vector3.zero); any = true; } else b.Encapsulate(w); }
                uv.AddRange(mu); foreach (int i in m.triangles) tri.Add(o + i);
            }
            size = b.size;
            return DensityMath.PxPerMetre(v.ToArray(), uv.ToArray(), tri.ToArray(), Matrix4x4.identity, tex.width, tex.height, out area, out p10, out p90);
        }
    }
}
