using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Rig.EditorTools
{
    // SUIT-IN-1: sets the import of the suit's files, makes their materials and Rig/Resources/BodyLookSet.asset, and checks that every
    // piece fits the mannequin's skeleton. Run again after new files from Art. -executeMethod GE.Survival.Rig.EditorTools.BodyLookTools.Make
    public static class BodyLookTools
    {
        const string Art = "Assets/_Survival/Art/Characters/UnderSuit/", Tex = Art + "Textures/";
        public const string SetPath = "Assets/_Survival/Rig/Resources/" + BodyLookSet.ResourceName + ".asset";
        const string Grey = "Assets/_Survival/Art/Characters/Mannequin_v03/Mannequin_v03.fbx", GreyZones = "Assets/_Survival/Art/Characters/Mannequin_v03/Mannequin_v03_zoned.fbx";

        // the head light: its lens is a part of its own, and its light starts and points as in Art's HEADLAMP_facts.json (right, up, ahead of the head's joint)
        const string Lamp = "PL_HeadLamp_01"; static readonly Vector3 BeamAt = new Vector3(0.0004f, 0.1873f, 0.1497f), BeamWay = new Vector3(0f, -0.1045f, 0.9945f);

        // the mean smoothness of each map, from tools/anim/suit_in_1/pack_maps.py: for the camera's close-up fade
        static readonly (string file, string id, BodyLookSet.Slot slot, BodyLookSet.Tint tint, string smooth)[] Rows =
        {
            ("PL_UnderSuit", "BODY.UNDERSUIT_01", BodyLookSet.Slot.Always, BodyLookSet.Tint.Suit, "0.278"),
            ("PL_Gloves_01", "HANDS.BARE_01", BodyLookSet.Slot.BareHands, BodyLookSet.Tint.None, "0.175"), // STAND-IN: the gloves, until Art's bare hands are here; then only this file name changes
            ("PL_Gloves_01", "HANDS.GLOVES.KNIT_01", BodyLookSet.Slot.Hands, BodyLookSet.Tint.None, "0.175"),
            ("PL_BareFeet", "FEET.BARE_01", BodyLookSet.Slot.BareFeet, BodyLookSet.Tint.None, "0.443"),
            ("PL_Balaclava_01", PlayerLook.Knit, BodyLookSet.Slot.Head, BodyLookSet.Tint.Cap, "0.104"),
            ("PL_Goggles_01", PlayerLook.Band, BodyLookSet.Slot.Eyes, BodyLookSet.Tint.None, "0.369"),
            (Lamp, PlayerLook.HeadLight, BodyLookSet.Slot.Lamp, BodyLookSet.Tint.None, "0.238"),
        };

        [MenuItem("Survival/Player Rig/Make the suit's materials and its set")]
        public static void Make()
        {
            var pieces = new List<BodyLookSet.Piece>();
            var weave = Map("PL_SuitWeave_DN", false, true, false);
            foreach (var r in Rows)
            {
                var mi = (ModelImporter)AssetImporter.GetAtPath(Art + r.file + ".fbx");
                mi.animationType = ModelImporterAnimationType.Generic; mi.avatarSetup = ModelImporterAvatarSetup.NoAvatar; /* None would drop the skinning */ mi.optimizeGameObjects = false; mi.importAnimation = false; mi.importBlendShapes = false; mi.importCameras = false; mi.importLights = false;
                mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.isReadable = false; mi.SaveAndReimport();
                bool lamp = r.file == Lamp, tinted = r.tint != BodyLookSet.Tint.None;
                var a = Map(r.file + "_A", true, false, tinted, lamp); var t = tinted ? Map(r.file + "_T", false, false, true) : null;
                string mp = Art + r.file + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, mp); }
                m.SetTexture("_BaseMap", a); m.SetColor("_BaseColor", Color.white);
                m.SetTexture("_BumpMap", Map(r.file + "_N", false, true, false, lamp)); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_MetallicGlossMap", Map(r.file + "_MS", false, false, false, lamp)); m.SetFloat("_Smoothness", 1f); m.EnableKeyword("_METALLICSPECGLOSSMAP");
                if (r.file == "PL_UnderSuit")
                {
                    m.SetTexture("_DetailNormalMap", weave); m.SetFloat("_DetailNormalMapScale", 0.25f); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * 49.2f); m.SetTextureScale("_DetailNormalMap", Vector2.one * 49.2f);
                    m.EnableKeyword("_DETAIL_MULX2");
                }
                m.SetOverrideTag(FollowCamera.FadeSmoothTag, r.smooth); EditorUtility.SetDirty(m);
                Material lens = null;
                if (lamp)
                {
                    string lp = Art + Lamp + "_Lens.mat"; lens = AssetDatabase.LoadAssetAtPath<Material>(lp); if (!lens) { lens = new Material(m); AssetDatabase.CreateAsset(lens, lp); } else lens.CopyPropertiesFromMaterial(m);
                    lens.SetOverrideTag(FollowCamera.FadeSmoothTag, r.smooth); lens.EnableKeyword("_EMISSION"); lens.SetColor("_EmissionColor", Color.black); lens.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; EditorUtility.SetDirty(lens); // dark until he lights it
                }
                pieces.Add(new BodyLookSet.Piece { id = r.id, slot = r.slot, model = AssetDatabase.LoadAssetAtPath<GameObject>(Art + r.file + ".fbx"), mesh = r.file, material = m, tint = r.tint, albedo = tinted ? a : null, mask = t, lens = lens, beamAt = lamp ? BeamAt : default, beamWay = lamp ? BeamWay : default });
            }
            // the bare head: the mannequin's own, grey, until the head Art is making is handed over
            pieces.Add(new BodyLookSet.Piece { id = "HEAD.BARE", slot = BodyLookSet.Slot.BareHead, model = AssetDatabase.LoadAssetAtPath<GameObject>(GreyZones), mesh = "Body_Head" });
            var set = AssetDatabase.LoadAssetAtPath<BodyLookSet>(SetPath);
            if (!set) { set = ScriptableObject.CreateInstance<BodyLookSet>(); AssetDatabase.CreateAsset(set, SetPath); }
            set.pieces = pieces.ToArray(); EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            string bad = Fits(set); Debug.Log("BODYLOOK " + (bad == "" ? "made; every piece fits the skeleton" : "FAULT " + bad));
            if (Application.isBatchMode) EditorApplication.Exit(bad == "" ? 0 : 1);
        }

        static Texture2D Map(string file, bool colour, bool normal, bool read, bool hard = false)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(Tex + file + ".png");
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = colour; ti.mipmapEnabled = true; ti.isReadable = read;
            ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false; ti.anisoLevel = hard ? 1 : 4; ti.filterMode = hard ? FilterMode.Point : FilterMode.Bilinear; ti.wrapMode = TextureWrapMode.Repeat;
            ti.textureCompression = read ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ; // one that is read is painted from: no blocks in it
            ti.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + file + ".png");
        }

        /// <summary>"" when each piece, hung on the mannequin's bones, has every vertex where its own file puts it (1 mm): same bones, same rest pose</summary>
        public static string Fits(BodyLookSet set)
        {
            var grey = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Grey), Vector3.zero, Quaternion.identity); string bad = "";
            var bones = grey.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            foreach (var p in set.pieces)
            {
                var own = p.model ? Object.Instantiate(p.model, Vector3.zero, Quaternion.identity) : null; var r = own ? own.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(x => x.name == p.mesh) : null;
                string none = r ? string.Join(" ", r.bones.Where(x => !bones.ContainsKey(x.name)).Select(x => x.name)) : "";
                if (!r || none != "") bad += r ? $"{p.id}: no bone {none}; " : $"{p.id}: no skinned mesh {p.mesh}; ";
                else
                {
                    Vector3[] At() { var m = new Mesh(); r.BakeMesh(m, true); var v = m.vertices; for (int i = 0; i < v.Length; i++) v[i] = r.transform.TransformPoint(v[i]); Object.DestroyImmediate(m); return v; }
                    var made = At(); r.bones = r.bones.Select(x => bones[x.name]).ToArray(); var hung = At(); float off = 0f; var box = new Bounds(hung[0], Vector3.zero);
                    for (int i = 0; i < made.Length; i++) { off = Mathf.Max(off, Vector3.Distance(made[i], hung[i])); box.Encapsulate(hung[i]); }
                    Debug.Log($"BODYLOOK {p.id}: {made.Length} verts, {r.bones.Length} bones, from {box.min:F3} to {box.max:F3}, no vertex more than {off * 1000f:0.00} mm off on his skeleton");
                    if (p.lens)
                    {
                        var s = r.sharedMesh; if (s.subMeshCount != 2 || s.GetIndexCount(1) >= s.GetIndexCount(0)) bad += $"{p.id}: the lens is not its second part; ";
                        else { var mid = Vector3.zero; var d = s.GetSubMesh(1); for (int i = d.firstVertex; i < d.firstVertex + d.vertexCount; i++) mid += made[i] / d.vertexCount; float gap = Vector3.Distance(mid, bones["mixamorig:Head"].position + p.beamAt); Debug.Log($"BODYLOOK {p.id}: its light starts {gap * 1000f:0.0} mm from the middle of its lens"); if (gap > 0.005f) bad += $"{p.id}: its light is {gap * 1000f:0} mm off its lens; "; }
                    }
                    if (off > 0.001f) bad += $"{p.id} {off * 1000f:0.0} mm off; ";
                }
                if (own) Object.DestroyImmediate(own);
            }
            Object.DestroyImmediate(grey); return bad;
        }
    }
}
