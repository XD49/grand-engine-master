using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>CLIMB-ROCK-1: import settings for Art's crag and its rock material. -executeMethod GE.Survival.Playground.EditorTools.CragSetup.MakeAndQuit</summary>
    public static class CragSetup
    {
        const string Root = "Assets/_Survival/Playground/Crag/";

        public static void MakeAndQuit()
        {
            int code = 1;
            try
            {
                code = Make() ? 0 : 1;
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
            EditorApplication.Exit(code);
        }

        static bool Make()
        {
            AssetDatabase.Refresh();
            bool ok = true;
            foreach (var f in Directory.GetFiles(Root + "Resources/Crag", "*.fbx"))
            {
                string path = f.Replace('\\', '/');
                var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                mi.isReadable = true;
                mi.importAnimation = false;
                mi.animationType = ModelImporterAnimationType.None;
                mi.importNormals = ModelImporterNormals.Import;
                mi.importTangents = ModelImporterTangents.None;
                mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.SaveAndReimport();
                foreach (var mf in AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MeshFilter>(true))
                {
                    var b = mf.sharedMesh.bounds;
                    Debug.Log($"CRAG {mf.name}: {mf.sharedMesh.triangles.Length / 3} tris, {mf.sharedMesh.vertexCount} points, from {b.min} to {b.max}, at {mf.transform.localPosition} {mf.transform.localEulerAngles} {mf.transform.lossyScale}");
                }
            }
            var ti = (TextureImporter)AssetImporter.GetAtPath(Root + "CragRock_256.jpg");
            ti.maxTextureSize = 256;
            ti.sRGBTexture = true;
            ti.mipmapEnabled = true;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.SaveAndReimport();
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "CragRock.shader");
            ok &= shader && !ShaderUtil.ShaderHasError(shader);
            string mp = Root + "Resources/CragRock.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (!m)
            {
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, mp);
            }
            m.shader = shader;
            m.SetTexture("_Rock", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "CragRock_256.jpg"));
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            Debug.Log("CRAG setup " + (ok ? "good" : "BAD"));
            return ok;
        }
    }
}
