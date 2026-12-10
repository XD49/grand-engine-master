using System.IO;
using UnityEngine;

namespace GE.Survival.Anim
{
    // Records video frames for the director's clips: renders its camera into a texture at the end of every frame and writes a
    // numbered JPG. With Time.captureFramerate set, game time steps a fixed 1/fps per frame, so the frames play back at real speed.
    // Only the batch check adds it.
    [DefaultExecutionOrder(10000)]
    public sealed class FrameGrabber : MonoBehaviour
    {
        public Camera Cam; public string Folder; public bool Recording; public int Width = 1280, Height = 720, Quality = 90;
        public int Count { get; private set; }
        RenderTexture rt; Texture2D tex;

        public void Begin(string folder) { Folder = folder; Directory.CreateDirectory(folder); Count = 0; Recording = true; }
        public void End() => Recording = false;

        void LateUpdate()
        {
            if (!Recording || !Cam) return;
            if (!rt) { rt = new RenderTexture(Width, Height, 24); tex = new Texture2D(Width, Height, TextureFormat.RGB24, false); }
            var old = Cam.targetTexture; Cam.targetTexture = rt; Cam.Render(); Cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); tex.Apply(); RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(Folder, $"f{Count:00000}.jpg"), tex.EncodeToJPG(Quality)); Count++;
        }

        void OnDestroy() { if (rt) Destroy(rt); if (tex) Destroy(tex); }
    }
}

namespace GE.Survival.Anim
{
    // Calls Aim at the end of every frame, before the FrameGrabber renders (the check uses it to steer the video camera).
    [DefaultExecutionOrder(9000)]
    public sealed class CamDriver : MonoBehaviour
    {
        public System.Action Aim;
        void LateUpdate() => Aim?.Invoke();
    }
}
