using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>
    /// CLIFF-PG-1: brings Art's cliff files in and writes the list of them (Playground/Cliff/Resources/CliffKit.asset); then the one-piece facing test.
    /// -executeMethod GE.Survival.Playground.EditorTools.CliffSetup.MakeAndQuit
    /// </summary>
    public static class CliffSetup
    {
        const string Root = "Assets/_Survival/Playground/Cliff/";
        static string Out => Path.GetFullPath(Application.dataPath + "/../../reports/climb/cliffpg1/");
        static readonly StringBuilder log = new StringBuilder();
        static void Log(string s)
        {
            log.AppendLine(s);
            Debug.Log("CLIFF " + s);
        }

        public static void MakeAndQuit()
        {
            int code = 0;
            try
            {
                code = Make() ? 0 : 1;
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                code = 1;
            }
            EditorApplication.Exit(code);
        }

        [MenuItem("GE/Playground/Cliff pieces: bring in and list")]
        public static bool Make()
        {
            log.Clear();
            Directory.CreateDirectory(Out);
            AssetDatabase.Refresh();
            var mats = new Dictionary<string, Material>();
            foreach (var f in Directory.GetFiles(Root + "Tex", "*.png"))
            {
                string path = f.Replace('\\', '/');
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.maxTextureSize = 2048;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = true;
                ti.anisoLevel = 4;
                ti.SaveAndReimport();
                string n = Path.GetFileNameWithoutExtension(path);
                string key = n.Substring(0, n.LastIndexOf('_'));
                string mp = Root + "Mat/" + key + ".mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (!m)
                {
                    m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    AssetDatabase.CreateAsset(m, mp);
                }
                m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
                m.SetColor("_BaseColor", Color.white);
                m.SetFloat("_Smoothness", 0.05f);
                m.SetFloat("_Metallic", 0f);
                EditorUtility.SetDirty(m);
                mats[key] = m;
            }
            var kit = AssetDatabase.LoadAssetAtPath<CliffKit>(Root + "Resources/CliffKit.asset");
            if (!kit)
            {
                kit = ScriptableObject.CreateInstance<CliffKit>();
                AssetDatabase.CreateAsset(kit, Root + "Resources/CliffKit.asset");
            }
            kit.pieces.Clear();
            kit.farRock = mats["CliffFar"];
            bool ok = true;
            foreach (var f in Directory.GetFiles(Root + "Fbx", "*.fbx").OrderBy(x => x))
            {
                string path = f.Replace('\\', '/');
                string n = Path.GetFileNameWithoutExtension(path);
                string names = "";
                var p = new CliffKit.Piece { name = n };
                foreach (var mf in Load(path, true).GetComponentsInChildren<MeshFilter>(true))
                {
                    var t = mf.transform;
                    if (t.localPosition.magnitude > 1e-3f || Quaternion.Angle(t.localRotation, Quaternion.identity) > 0.01f || (t.lossyScale - Vector3.one).magnitude > 1e-3f)
                    {
                        Log($"BAD {n}/{mf.name}: the file's own place is not zero: {t.localPosition} {t.localRotation.eulerAngles} {t.lossyScale}");
                        ok = false;
                    }
                    if (mf.sharedMesh.name.StartsWith("COL_") || mf.name.StartsWith("COL_"))
                    {
                        p.solid = mf.sharedMesh;
                        continue;
                    }
                    p.near = mf.sharedMesh;
                    names = string.Join("+", mf.GetComponent<MeshRenderer>().sharedMaterials.Select(m => m ? m.name : "none"));
                }
                bool snow = n.Contains("Snow");
                if (!snow)
                {
                    string key = mats.Keys.FirstOrDefault(k => names.StartsWith(k));
                    if (key == null)
                    {
                        Log($"BAD {n}: no picture for material '{names}'");
                        ok = false;
                    }
                    else p.rock = mats[key];
                }
                string fp = Root + "Far/" + n + "_Far.fbx";
                if (File.Exists(fp)) p.far = Load(fp, false).GetComponentsInChildren<MeshFilter>(true).First().sharedMesh;
                if (!p.near || !p.solid)
                {
                    Log($"BAD {n}: near {(bool)p.near}, solid {(bool)p.solid}");
                    ok = false;
                    continue;
                }
                var b = p.near.bounds;
                bool two = p.near.uv != null && p.near.uv.Length > 0 && p.near.uv2 != null && p.near.uv2.Length > 0;
                Log($"{n,-24} {p.near.triangles.Length / 3,5} tris, solid {p.solid.triangles.Length / 3,5}, far {(p.far ? p.far.triangles.Length / 3 : 0),4}; x {b.min.x:0.00}..{b.max.x:0.00} y {b.min.y:0.00}..{b.max.y:0.00} z {b.min.z:0.00}..{b.max.z:0.00}; {(p.rock ? p.rock.name : snow ? "snow, both UV sets " + two : "?")}");
                kit.pieces.Add(p);
            }
            EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            Facing(kit);
            Log($"{kit.pieces.Count} pieces, {(ok ? "all good" : "SOMETHING IS BAD")}");
            File.WriteAllText(Out + "facing.txt", log.ToString());
            return ok;
        }

        static GameObject Load(string path, bool colliders)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(path);
            mi.isReadable = true;
            mi.importAnimation = false;
            mi.animationType = ModelImporterAnimationType.None;
            mi.importNormals = ModelImporterNormals.Import;
            mi.importTangents = ModelImporterTangents.None;
            mi.generateSecondaryUV = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            mi.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        // the one-piece test: which way does the raw file look in Unity at turn 0?
        static void Facing(CliffKit kit)
        {
            Log("FACING, raw file, turn 0, Unity's own axes:");
            foreach (var n in new[] { "Cliff_Hand_Cone_A", "Cliff_Hand_Cone_B", "Cliff_Steep_A", "Cliff_Hand_A1", "Cliff_Hand_A3", "Cliff_Steep_Turn15_Out_Row1", "Cliff_Steep_Turn15_InB_Row1" })
            {
                var m = kit.Find(n).near;
                var v = m.vertices;
                var t = m.triangles;
                var sum = Vector3.zero;
                for (int i = 0; i < t.Length; i += 3) sum += Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]) * 0.5f;
                sum.y = 0f;
                float toZ = v.Where(q => q.z > 0f).Count() / (float)v.Length;
                Log($"  {n}: open faces look to {(sum.magnitude > 1f ? (sum.z > 0f ? "+Z" : "-Z") : "no side")} (sum {sum.x:0.0}, {sum.z:0.0} m2); {toZ:P0} of its points lie at +Z; z {m.bounds.min.z:0.0} to {m.bounds.max.z:0.0}");
            }
            // mirrored or not: the notch of A and of B lies 0.2 m left of the middle, seen from the front (ART-CLIFF-1f)
            foreach (var n in new[] { "Cliff_Hand_A3", "Cliff_Hand_B3" })
            {
                var m = kit.Find(n).near;
                var top = m.vertices.Where(q => Mathf.Abs(q.x) < 3.5f && q.y > 4.5f).ToArray();
                var bins = new SortedDictionary<int, float>();
                foreach (var q in top)
                {
                    int k = Mathf.RoundToInt(q.x * 2f);
                    bins[k] = Mathf.Max(bins.TryGetValue(k, out float h) ? h : 0f, q.y);
                }
                Log($"  {n}: highest rock by x, m: " + string.Join("  ", bins.Select(k => $"{k.Key * 0.5f:0.0}:{k.Value:0.0}")));
            }
        }
    }
}
