using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Core
{
    // The dusk look, by value from the old game: blue-grey sky = fog colour, linear fog, one dim cold sun, flat ambient,
    // bloom + ACES. Apply() is called every frame by the scene root so the Inspector tunes it live.
    public sealed class SurvivalLook : MonoBehaviour
    {
        public LookSettings Settings;
        public Camera Cam;
        public Light Sun;
        Volume volume; VolumeProfile profile; Bloom bloom; ColorAdjustments adjust;

        public static Light MakeSun(Transform parent)
        {
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.transform.SetParent(parent, false);
            sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
            return sun;
        }

        void Awake()
        {
            volume = gameObject.AddComponent<Volume>(); volume.isGlobal = true;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = profile.Add<Bloom>(true); bloom.threshold.Override(0.95f); bloom.scatter.Override(0.7f);
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.ACES);
            adjust = profile.Add<ColorAdjustments>(true);
            volume.sharedProfile = profile;
        }
        void OnDestroy() { if (profile) Destroy(profile); }

        void LateUpdate() => Apply();

        public void Apply()
        {
            var s = Settings; if (s == null) return;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = s.fogStart; RenderSettings.fogEndDistance = Mathf.Max(s.fogStart + 1f, s.fogEnd);
            RenderSettings.fogColor = s.sky;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = s.sky * s.ambient;
            if (Cam)
            {
                Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = s.sky;
                Cam.farClipPlane = RenderSettings.fogEndDistance + 5f; Cam.nearClipPlane = 0.1f;
                var data = Cam.GetUniversalAdditionalCameraData(); if (data) data.renderPostProcessing = true;
            }
            if (Sun) { Sun.color = s.sunColor; Sun.intensity = s.sunIntensity; Sun.transform.rotation = Quaternion.Euler(s.sunAngles.x, s.sunAngles.y, 0f); }
            if (bloom) bloom.intensity.Override(s.bloom);
            if (adjust) adjust.postExposure.Override(s.exposure);
        }
    }
}
