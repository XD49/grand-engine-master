using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Anim.EditorTools
{
    // TEX-1: real smaller copies of a body's lighter base colour (128 / 512 / 1024), for the in-game size comparison (X).
    // Made from the full-size source file: halved again and again with a 2x2 box in linear light (what a mip chain does), saved
    // as PNG beside the body (Sizes/), and imported exactly like the original (same sRGB, mips, filter, aniso, compression per
    // platform) with the max size set to the file's own size. So each level is a real texture with its own mips, as it would ship.
    public static class TexSizes
    {
        public static readonly int[] Sizes = { 128, 512, 1024 };

        [MenuItem("GE/Anim/Make texture sizes")]
        public static void Make()
        {
            var s = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath);
            if (!s) { Debug.LogError("TexSizes: no AnimSettings"); return; }
            foreach (var b in s.bodies)
            {
                if (b == null || !b.light || b.name != s.defaultBody) continue; // the default body only (keeps the repo small)
                b.lightSizes = MakeFor(b.light);
                Debug.Log($"TexSizes: body {b.name}: {b.lightSizes.Length} sizes of {b.light.name}");
            }
            EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
        }

        // TEX-1: the body's sizes, beside the source (Sizes/)
        public static Texture2D[] MakeFor(Texture2D src)
        {
            string path = AssetDatabase.GetAssetPath(src);
            return MakeSizes(src, Sizes, Path.GetDirectoryName(path).Replace('\\', '/') + "/Sizes");
        }

        // TEX-2: any texture, any list of sizes (px, the longer side), into dir. Only sizes SMALLER than the source are made (never
        // upscaled); the array has null where a size was not made. Halved again and again with a 2x2 box in linear light from
        // the source file, saved as PNG, imported with the source's own settings and its own max size.
        public static Texture2D[] MakeSizes(Texture2D src, int[] sizes, string dir)
        {
            string path = AssetDatabase.GetAssetPath(src);
            var srcImp = (TextureImporter)AssetImporter.GetAtPath(path);
            var img = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); img.LoadImage(File.ReadAllBytes(path)); // full size, raw bytes
            int w = img.width, h = img.height; var px = img.GetPixels32(); Object.DestroyImmediate(img);
            // linear light, so halving does not darken the detail
            var lin = new Vector4[px.Length];
            for (int i = 0; i < px.Length; i++) lin[i] = new Vector4(Mathf.GammaToLinearSpace(px[i].r / 255f), Mathf.GammaToLinearSpace(px[i].g / 255f), Mathf.GammaToLinearSpace(px[i].b / 255f), px[i].a / 255f);
            Directory.CreateDirectory(dir);
            var order = new int[sizes.Length]; for (int i = 0; i < order.Length; i++) order[i] = i;
            System.Array.Sort(order, (a, b) => sizes[b].CompareTo(sizes[a])); // largest first: each size is halved down from the one above
            var outs = new Texture2D[sizes.Length]; int full = Mathf.Max(w, h);
            foreach (int k in order)
            {
                int n = sizes[k];
                if (n >= full) continue; // not smaller than the source: no copy (never upscaled)
                while (Mathf.Max(w, h) > n) Halve(ref lin, ref w, ref h);
                if (Mathf.Max(w, h) != n) continue;
                var o = new Texture2D(w, h, TextureFormat.RGBA32, false, true); var op = new Color32[w * h];
                for (int i = 0; i < op.Length; i++) { var c = lin[i]; op[i] = new Color32(G(c.x), G(c.y), G(c.z), (byte)Mathf.RoundToInt(Mathf.Clamp01(c.w) * 255f)); }
                o.SetPixels32(op); o.Apply(false);
                string p = $"{dir}/{Path.GetFileNameWithoutExtension(path)}_{n}.png";
                File.WriteAllBytes(p, o.EncodeToPNG()); Object.DestroyImmediate(o);
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(p);
                var ts = new TextureImporterSettings(); srcImp.ReadTextureSettings(ts); imp.SetTextureSettings(ts);
                var def = srcImp.GetDefaultPlatformTextureSettings(); def.maxTextureSize = Mathf.Max(32, Mathf.NextPowerOfTwo(n)); imp.SetPlatformTextureSettings(def);
                foreach (var plat in new[] { "Standalone", "Android", "iPhone", "WebGL" })
                {
                    var ps = srcImp.GetPlatformTextureSettings(plat); if (!ps.overridden) continue;
                    ps.maxTextureSize = Mathf.Max(32, Mathf.NextPowerOfTwo(n)); imp.SetPlatformTextureSettings(ps);
                }
                imp.maxTextureSize = Mathf.Max(32, Mathf.NextPowerOfTwo(n));
                imp.SaveAndReimport();
                outs[k] = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            return outs;
        }

        static byte G(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(Mathf.LinearToGammaSpace(Mathf.Clamp01(v))) * 255f);

        static void Halve(ref Vector4[] a, ref int w, ref int h)
        {
            int nw = Mathf.Max(1, w / 2), nh = Mathf.Max(1, h / 2); var b = new Vector4[nw * nh];
            for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++)
            {
                int x0 = Mathf.Min(w - 1, x * 2), x1 = Mathf.Min(w - 1, x * 2 + 1), y0 = Mathf.Min(h - 1, y * 2), y1 = Mathf.Min(h - 1, y * 2 + 1);
                b[y * nw + x] = (a[y0 * w + x0] + a[y0 * w + x1] + a[y1 * w + x0] + a[y1 * w + x1]) * 0.25f;
            }
            a = b; w = nw; h = nh;
        }
    }
}
