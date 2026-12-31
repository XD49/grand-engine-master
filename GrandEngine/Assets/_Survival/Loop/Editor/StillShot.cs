using System.IO;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // One way to take a still that shows what the game's screen shows (SMOKE-COLOUR-1).
    // The camera works in its target's own format (URP, CreateRenderTextureDescriptor). Drawn straight into a plain picture, every light over 1
    // is cut before smoke, flames and glass are blended over it, and fire smoke at night turns green. The game's screen draws in HDR.
    // Here the camera draws in the screen's HDR format, and the finished picture is copied down to a plain one last.
    public static class StillShot
    {
        // the HDR format of the game's screen (URP asset: HDR on, 32 bits)
        public const RenderTextureFormat ScreenFormat = RenderTextureFormat.RGB111110Float;

        // draws the camera into this plain picture; the camera keeps the target it had
        public static void Draw(Camera cam, RenderTexture plain, RenderTextureFormat format = ScreenFormat)
        {
            var hdr = RenderTexture.GetTemporary(plain.width, plain.height, 24, format);
            var target = cam.targetTexture;
            var active = RenderTexture.active;
            cam.targetTexture = hdr;
            cam.Render();
            cam.targetTexture = target;
            Graphics.Blit(hdr, plain);
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(hdr);
        }

        // the still as a texture; whoever asks destroys it
        public static Texture2D Take(Camera cam, int width, int height)
        {
            var plain = RenderTexture.GetTemporary(width, height, 24);
            Draw(cam, plain);
            var active = RenderTexture.active;
            RenderTexture.active = plain;
            var still = new Texture2D(width, height, TextureFormat.RGB24, false);
            still.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            still.Apply();
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(plain);
            return still;
        }

        public static void Save(Camera cam, int width, int height, string png)
        {
            var still = Take(cam, width, height);
            File.WriteAllBytes(png, still.EncodeToPNG());
            Object.DestroyImmediate(still);
        }
    }
}
