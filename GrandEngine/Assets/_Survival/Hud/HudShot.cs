using System;
using System.Collections;
using UnityEngine;

namespace GE.Survival.Hud
{
    // For the gates: one picture of the whole screen at the end of a frame, with everything drawn over the world in it
    public sealed class HudShot : MonoBehaviour
    {
        public Action<Texture2D> Done;
        IEnumerator Start()
        {
            yield return new WaitForEndOfFrame();
            Done?.Invoke(ScreenCapture.CaptureScreenshotAsTexture());
        }
    }
}
