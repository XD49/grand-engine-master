using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Wall v3: walls are 4 m, so the ones between the camera and the Driver dither out (Resources/Wall/WallFade.shader).
    public static class WallFade
    {
        static Shader sh; static bool tried;
        static readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>();
        static readonly int From = Shader.PropertyToID("_FadeFrom"), To = Shader.PropertyToID("_FadeTo"), R = Shader.PropertyToID("_FadeR");
        public static float Radius = 1.6f, RadiusTop = 2.4f; // third person / top-down view

        public static void Apply(params Renderer[] rs)
        {
            if (!tried) { tried = true; sh = Resources.Load<Shader>("Wall/WallFade"); }
            if (!sh) return; // keeps the plain lit look
            foreach (var r in rs)
            {
                if (!r) continue;
                var c = r.sharedMaterial ? r.sharedMaterial.color : Color.gray;
                if (!mats.TryGetValue(c, out var m) || !m) { m = new Material(sh); m.SetColor("_BaseColor", c); mats[c] = m; } // the cache outlives Play mode (no domain reload); its materials do not
                r.sharedMaterial = m;
            }
        }

        // Called by the camera each frame; target null turns the fade off.
        public static void Set(Camera cam, Transform target)
        {
            if (!target || !cam) { Shader.SetGlobalFloat(R, 0f); return; }
            var to = target.position + Vector3.up * 1.2f;
            // orthographic: the sight line runs back along the view direction from the Driver
            var from = cam.orthographic ? to - cam.transform.forward * 80f : cam.transform.position;
            Shader.SetGlobalVector(From, from);
            Shader.SetGlobalVector(To, to);
            Shader.SetGlobalFloat(R, cam.orthographic ? RadiusTop : Radius);
        }
    }
}
