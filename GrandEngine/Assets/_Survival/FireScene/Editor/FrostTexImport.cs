using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1 body frost v05 (Art's textures in Resources/Frost/): only the albedo is colour (sRGB); the normal map is a normal map
    // (OpenGL, +Y up); roughness, growth and the body's priority map are data (linear). The priority map is read with UV0: clamped, no mips.
    public sealed class FrostTexImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/FireScene/Resources/Frost/")) return;
            var ti = (TextureImporter)assetImporter; string n = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.filterMode = FilterMode.Bilinear;
            if (n.StartsWith("rime_normal")) { ti.textureType = TextureImporterType.NormalMap; ti.wrapMode = TextureWrapMode.Repeat; return; }
            ti.textureType = TextureImporterType.Default; ti.sRGBTexture = n.StartsWith("rime_albedo");
            if (n.StartsWith("frost_prio")) { ti.wrapMode = TextureWrapMode.Clamp; ti.mipmapEnabled = false; }
            else ti.wrapMode = TextureWrapMode.Repeat;
        }
    }
}
