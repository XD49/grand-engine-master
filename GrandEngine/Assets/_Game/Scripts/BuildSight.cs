using UnityEngine;
using UnityEngine.Rendering;

namespace GrandEngine
{
    // PLAY3-1 (Coder 3, director play 3, 12-09): the build view (top view) shows no more than third person, or players use it to
    // spot enemies. ONE switch, ring1_build_sight (ships 1; 0 = the build view as before).
    //   - In third person it reads the sight the fog leaves (all the looks have set the fog by the time the camera renders):
    //     R0 = along the ground from the player where the fog is ring1_build_sight_from (0.4) thick, R1 = where it is 0.95.
    //   - In the build view a flat sheet in the air's colour lies over everything round the player: clear inside R0, all air
    //     by R1 (SightCover.shader). Whatever stands out there (raiders, ore, buildings) is under it, as in third person.
    //   - Markers (state icons, Alt labels) beyond R1 are not drawn in the build view (Hidden).
    // The sight is the one last seen in third person; the build view's own wider fog stays under the sheet.
    public static class BuildSight
    {
        public static bool On => Ring1.On && Knobs.Get("ring1_build_sight", 1f) > 0.5f;
        public static float R0 = -1f, R1 = -1f; // along the ground from the player (m); -1 = not read yet
        static GameObject sheet; static Material mat;
        static readonly int idC = Shader.PropertyToID("_SightC"), idCol = Shader.PropertyToID("_SightCol"),
                            idR0 = Shader.PropertyToID("_SightR0"), idR1 = Shader.PropertyToID("_SightR1");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook() { RenderPipelineManager.beginCameraRendering -= Begin; RenderPipelineManager.beginCameraRendering += Begin; R0 = R1 = -1f; }

        // the sight in metres along the ground past a point d metres from the camera, from fog numbers (pure: tests use it)
        public static void SightOf(FogMode mode, float start, float end, float density, float d, float from, out float r0, out float r1)
        {
            from = Mathf.Clamp(from, 0.01f, 0.94f);
            float x0, x1;
            if (mode == FogMode.Linear) { x0 = start + (end - start) * from; x1 = start + (end - start) * 0.95f; }
            else
            {
                float k = Mathf.Max(1e-4f, density), l0 = -Mathf.Log(1f - from), l1 = -Mathf.Log(0.05f);
                if (mode == FogMode.ExponentialSquared) { l0 = Mathf.Sqrt(l0); l1 = Mathf.Sqrt(l1); }
                x0 = l0 / k; x1 = l1 / k;
            }
            r1 = Mathf.Max(2f, x1 - d); r0 = Mathf.Clamp(x0 - d, 0f, r1 - 1f);
        }

        // a marker at w is out of sight (build view only)
        public static bool Hidden(Vector3 w)
        {
            if (!On || IsoCamera.Mode != ViewMode.Build || R1 <= 0f || !Engineer.I) return false;
            var p = Engineer.I.transform.position; float dx = w.x - p.x, dz = w.z - p.z;
            return dx * dx + dz * dz > R1 * R1;
        }

        static void Begin(ScriptableRenderContext ctx, Camera cam)
        {
            if (cam != Camera.main) return;
            var en = Engineer.I;
            bool on = On && en && RenderSettings.fog;
            if (on && IsoCamera.Third)
            {
                float d = Vector3.Distance(cam.transform.position, en.transform.position);
                SightOf(RenderSettings.fogMode, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance, RenderSettings.fogDensity, d,
                        Knobs.Get("ring1_build_sight_from", 0.4f), out R0, out R1);
            }
            bool show = on && IsoCamera.Mode == ViewMode.Build && R1 > 0f;
            if (!show) { if (sheet && sheet.activeSelf) sheet.SetActive(false); return; }
            if (!sheet && !Make()) return;
            if (!sheet.activeSelf) sheet.SetActive(true);
            // PLAY3-5: the scene fog counts from the camera (30 m back in the top view), so under the washed look it fogs the base itself.
            // In the build view the air is cleared and the sheet (counted from the player, the third person sight) does the hiding.
            // The look scripts set the fog again every frame, so this lasts for this camera's render only.
            if (Knobs.Get("ring1_build_sight_clear", 1f) > 0.5f)
            {
                float far = R1 + Vector3.Distance(cam.transform.position, en.transform.position) + 20f;
                if (RenderSettings.fogMode == FogMode.Linear) { RenderSettings.fogStartDistance = far; RenderSettings.fogEndDistance = far * 2f; }
                else RenderSettings.fogDensity = (RenderSettings.fogMode == FogMode.ExponentialSquared ? 1.73f : 3f) / (far * 2f); // 95% only well past the sheet
                RenderSettings.fogStartDistance = Mathf.Max(RenderSettings.fogStartDistance, far); RenderSettings.fogEndDistance = Mathf.Max(RenderSettings.fogEndDistance, far * 2f); // the ground's linear path
            }
            var p = en.transform.position;
            sheet.transform.position = new Vector3(p.x, p.y + 0.02f, p.z);
            Shader.SetGlobalVector(idC, new Vector4(p.x, p.y, p.z, 0f));
            var fc = RenderSettings.fogColor; Shader.SetGlobalVector(idCol, QualitySettings.activeColorSpace == ColorSpace.Linear ? (Vector4)fc.linear : (Vector4)fc); // the fog colour as the fog uses it (a global vector is not converted)
            Shader.SetGlobalFloat(idR0, R0); Shader.SetGlobalFloat(idR1, R1);
        }

        static bool Make()
        {
            var sh = Shader.Find("GrandEngine/SightCover"); if (!sh) { Debug.LogWarning("PLAY3-1: SightCover shader missing"); return false; }
            mat = new Material(sh);
            sheet = GameObject.CreatePrimitive(PrimitiveType.Quad); sheet.name = "BuildSightCover";
            Object.Destroy(sheet.GetComponent<Collider>());
            sheet.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            float size = Mathf.Max(200f, Knobs.Get("ring1_build_sight_sheet_m", 4000f));
            sheet.transform.localScale = new Vector3(size, size, 1f);
            var r = sheet.GetComponent<MeshRenderer>(); r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return true;
        }
    }
}
