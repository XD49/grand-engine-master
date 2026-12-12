using UnityEditor;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1: Art's ice overlay (Resources/ColdOverlay): readable, no mipmaps, clamped; the growth masks are linear grey (one channel)
    public sealed class ColdOverlayImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Resources/ColdOverlay/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.isReadable = true; ti.mipmapEnabled = false; ti.wrapMode = UnityEngine.TextureWrapMode.Clamp; ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 2048;
            if (assetPath.Contains("growth"))
            {
                ti.textureType = TextureImporterType.SingleChannel; ti.sRGBTexture = false;
                var ss = new TextureImporterSettings(); ti.ReadTextureSettings(ss); ss.singleChannelComponent = TextureImporterSingleChannelComponent.Red; ti.SetTextureSettings(ss);
                ti.textureCompression = TextureImporterCompression.Uncompressed;
            }
            else { ti.textureType = TextureImporterType.Default; ti.alphaIsTransparency = true; ti.textureCompression = TextureImporterCompression.CompressedHQ; }
        }
    }
}
