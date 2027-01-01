using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Look.Forest
{
    /// <summary>look.ao_more / look.ao_strong: the screen's contact shade (ambient occlusion) a step or two stronger than today.
    /// REAL: where two things meet (a trunk's foot in snow, a hull on the ground, a boot on snow) little sky light gets in, so a soft dark seam sits there. Without it things look as if they float.
    /// Today's values stay in the renderer's file (Assets/Settings/PC_Renderer.asset: intensity 0.4, direct light 0.25, radius 0.3). This part changes them IN MEMORY only while a switch is on, and puts today's back when off.
    /// Both OFF: nothing is read, nothing is written, the picture is today's. World look only; nothing per player (co-op: every machine sets its own renderer the same way).</summary>
    public static class AoLook
    {
        public static bool More, Strong;                       // look.ao_more (MODEST), look.ao_strong (STRONG; wins if both are on)
        public static float MoreIntensity = 0.7f, MoreRadius = 0.4f, MoreDirect = 0.25f;
        public static float StrongIntensity = 1.0f, StrongRadius = 0.6f, StrongDirect = 0.5f;
        public static string Found = "not looked yet";      // what was found, for the bench's page

        struct Was { public object Settings; public float I, R, D; }
        static readonly List<Was> was = new List<Was>(); static int applied; static RenderPipelineAsset forAsset;
        static FieldInfo fI, fR, fD;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Boot() { was.Clear(); applied = 0; forAsset = null; RenderPipelineManager.beginContextRendering -= Each; RenderPipelineManager.beginContextRendering += Each; Application.quitting -= Back; Application.quitting += Back; }
        static void Each(ScriptableRenderContext c, List<Camera> l) { Apply(); }
        static void Back() { More = false; Strong = false; Apply(); }

        public static void Apply()
        {
            int want = Strong ? 2 : More ? 1 : 0; var cur = GraphicsSettings.currentRenderPipeline;
            if (want == applied && (want == 0 || cur == forAsset)) return;
            if (was.Count > 0) { foreach (var w in was) { fI.SetValue(w.Settings, w.I); fR.SetValue(w.Settings, w.R); fD.SetValue(w.Settings, w.D); } was.Clear(); }   // today's numbers back first
            applied = want; forAsset = cur; if (want == 0) return;
            var urp = cur as UniversalRenderPipelineAsset; if (!urp) { Found = "no URP asset in use"; return; }
            var lf = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.NonPublic | BindingFlags.Instance); var list = lf != null ? lf.GetValue(urp) as ScriptableRendererData[] : null;
            if (list == null) { Found = "the renderer list could not be read"; return; }
            int n = 0; string names = "";
            foreach (var rd in list)
            {
                if (!rd) continue;
                foreach (var f in rd.rendererFeatures)
                {
                    if (!f || f.GetType().Name != "ScreenSpaceAmbientOcclusion") continue;
                    var sf = f.GetType().GetField("m_Settings", BindingFlags.NonPublic | BindingFlags.Instance); var st = sf != null ? sf.GetValue(f) : null; if (st == null) continue;
                    const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance; var ty = st.GetType();
                    fI = ty.GetField("Intensity", all); fR = ty.GetField("Radius", all); fD = ty.GetField("DirectLightingStrength", all); if (fI == null || fR == null || fD == null) continue;
                    was.Add(new Was { Settings = st, I = (float)fI.GetValue(st), R = (float)fR.GetValue(st), D = (float)fD.GetValue(st) });
                    fI.SetValue(st, want == 2 ? StrongIntensity : MoreIntensity); fR.SetValue(st, want == 2 ? StrongRadius : MoreRadius); fD.SetValue(st, want == 2 ? StrongDirect : MoreDirect);
                    n++; names += (names.Length > 0 ? ", " : "") + rd.name + (f.isActive ? "" : " (feature OFF)");
                }
            }
            Found = n == 0 ? "NO ambient occlusion feature on " + urp.name : urp.name + ": " + names + string.Format(System.Globalization.CultureInfo.InvariantCulture, "; today {0} / {1} / {2} (intensity / radius / direct light)", was[0].I, was[0].R, was[0].D);
        }
    }
}
