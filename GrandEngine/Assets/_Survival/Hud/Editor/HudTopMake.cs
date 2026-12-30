using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // UI-TOP-BUILD-1: how the UI Designer's pictures come in, and the look of the top as it starts. A look that is there already is only filled where a picture is missing.
    public sealed class HudTopMake : AssetPostprocessor
    {
        const string Folder = "Assets/_Survival/Hud/Top/", Art = Folder + "Art/", LookPath = Folder + "HudTopLook.asset";

        // up by one when the rules here change: Unity reads the pictures again
        public override uint GetVersion() => 2;
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Art) && !assetPath.StartsWith(HudArt.Folder)) return;
            var t = (TextureImporter)assetImporter;
            string n = Path.GetFileNameWithoutExtension(assetPath);
            bool numbers = n == "halo_noise" || n == "halo_rays";
            t.textureType = TextureImporterType.Default;
            t.sRGBTexture = !numbers;
            t.alphaSource = numbers ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
            t.alphaIsTransparency = !numbers;
            t.mipmapEnabled = false;
            t.npotScale = TextureImporterNPOTScale.None;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = n == "halo_rays" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.maxTextureSize = 2048;
        }

        static Texture2D T(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(Art + n + ".png");
        public static HudTopLook Look()
        {
            var l = AssetDatabase.LoadAssetAtPath<HudTopLook>(LookPath);
            bool made = !l;
            if (made) l = ScriptableObject.CreateInstance<HudTopLook>();
            l.ring = T("ring");
            l.ringGlass = T("ring_glass");
            l.rail = T("rail");
            l.plateLit = T("plate_45_lit");
            l.markHolds = T("mark_holds");
            l.markHurts = T("mark_hurts");
            l.haloBlind = T("halo_blind");
            l.haloNoise = T("halo_noise");
            l.haloRays = T("halo_rays");
            for (int i = 0; i < 4; i++)
            {
                l.wind[i] = T($"wind_{i + 1}");
                l.windLee[i] = T($"wind_{i + 1}_lee");
            }
            l.spriteShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "Shaders/HudSprite.shader");
            l.haloShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "Shaders/HudHalo.shader");
            if (l.signs.Count == 0) l.signs.AddRange(First());
            if (made) AssetDatabase.CreateAsset(l, LookPath);
            EditorUtility.SetDirty(l);
            return l;
        }
        static IEnumerable<HudTopLook.Sign> First()
        {
            HudTopLook.Sign S(string name, bool good, string plate, string picture, bool timed = false) => new HudTopLook.Sign
            {
                name = name,
                good = good,
                hurts = plate.StartsWith("45"),
                plate = T("plate_" + plate),
                picture = T("sign_" + picture),
                timed = timed
            };
            yield return S(HudSigns.Burning, false, "45_b", "burn");
            yield return S(HudSigns.Frostbite, false, "45_a", "frost");
            yield return S(HudSigns.Wet, false, "36_c", "wet");
            yield return S(HudSigns.Oiled, false, "36_a", "oil", true);
            yield return S(HudSigns.TooHeavy, false, "36_b", "load");
            yield return S(HudSigns.Heated, true, "36_b", "fire");
            yield return S(HudSigns.Sheltered, true, "36_c", "roof");
            yield return S(HudSigns.FedHot, true, "36_a", "fed_hot", true);
            yield return S(HudSigns.FedCold, true, "36_a", "fed_cold", true);
            yield return S(HudSigns.HeadLight, true, "36_a", "lamp", true);
            yield return S(HudSigns.Heater, true, "36_a", "fire", true);
        }
    }
}
