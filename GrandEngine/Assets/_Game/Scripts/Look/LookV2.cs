using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // LOOK-1 (Coder 3): the ring 1 look, version 2, all behind ONE knob: ring1_look_v2 (0 = the game as it was).
    //   1. Horizon: the ground fogs sooner than things do and on a curve (ring1_look_ground_end, ring1_look_ground_curve), so its
    //      fade is a wide band under the horizon, not a ruler line; the dusk sky keeps the fog colour a little above the horizon
    //      (ring1_look_sky_hold).
    //   2. The snow ground (the FrostGround shader) takes the nearby point lights as pools: the home fire, mast lamps, field
    //      burners, and a small hand lamp this makes at the player (ring1_look_lamp*). The night stays dark; only pools.
    //   3. Distance fog on the real game's things: the same shorter fog end sinks buildings and the far base into the fog colour.
    // It edits nobody's file: it makes itself at start, runs after the camera each frame and only overrides while the knob is 1.
    [DefaultExecutionOrder(10000)]
    public class LookV2 : MonoBehaviour
    {
        public static LookV2 I;
        public static bool On => Ring1.On && Knobs.Get("ring1_look_v2", 0f) > 0.5f;
        public const int Max = 8;
        static readonly int idOn = Shader.PropertyToID("_GE_LookV2"), idN = Shader.PropertyToID("_GE_LookN"), idPos = Shader.PropertyToID("_GE_LookPos"), idCol = Shader.PropertyToID("_GE_LookCol"), idGround = Shader.PropertyToID("_GE_LookGround");
        readonly Vector4[] pos = new Vector4[Max], col = new Vector4[Max];
        readonly List<Light> found = new List<Light>(); float nextFind; Light lamp; bool wasOn;
        public int Pools; public float FogEnd; // tests and the stills tool read these

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init() { if (!I) Make(); }
        public static LookV2 Make()
        {
            var go = new GameObject("LookV2"); if (Application.isPlaying) DontDestroyOnLoad(go);
            I = go.AddComponent<LookV2>(); return I;
        }
        void OnDestroy() { if (I == this) { I = null; Shader.SetGlobalFloat(idOn, 0f); } }

        void LateUpdate() => Step(Camera.main, Time.unscaledTime);

        // one frame of the look; public so an edit-mode test can drive it
        public void Step(Camera cam, float now)
        {
            bool on = On && cam;
            if (!on)
            {
                if (wasOn) { Shader.SetGlobalFloat(idOn, 0f); Shader.SetGlobalInt(idN, 0); if (lamp) lamp.enabled = false; wasOn = false; Pools = 0; }
                return;
            }
            wasOn = true;
            // the hand lamp: a small warm spot light just ahead of the player's chest, aimed forward and down. It sits in front
            // of the body and only shines forward, so the backpack behind it never catches it (LOOK-1b; was a point light).
            var en = Engineer.I; float li = Knobs.Get("ring1_look_lamp", 0.5f);
            if (!lamp) { lamp = new GameObject("Hand lamp (LookV2)").AddComponent<Light>(); lamp.transform.SetParent(transform, false); lamp.type = LightType.Spot; lamp.shadows = LightShadows.None; lamp.color = new Color(1f, 0.82f, 0.6f); }
            lamp.enabled = en && li > 0f;
            if (lamp.enabled) { lamp.intensity = li; lamp.range = Mathf.Max(1f, Knobs.Get("ring1_look_lamp_m", 8f)); lamp.spotAngle = Mathf.Clamp(Knobs.Get("ring1_look_lamp_angle", 110f), 10f, 170f);
                var fw = en.transform.forward; fw.y = 0f; fw = fw.sqrMagnitude > 1e-4f ? fw.normalized : Vector3.forward;
                lamp.transform.position = en.transform.position + Vector3.up * Knobs.Get("ring1_look_lamp_up_m", 1.2f) + fw * Knobs.Get("ring1_look_lamp_fwd_m", 0.6f);
                lamp.transform.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(Knobs.Get("ring1_look_lamp_tilt", 25f), Vector3.Cross(Vector3.up, fw)) * fw, Vector3.up); }
            // the pools: the point lights nearest the camera (found again a few times a second, lights come and go)
            if (now >= nextFind || now < nextFind - 1f) { nextFind = now + 0.25f; found.Clear(); foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Point || l == lamp) found.Add(l); }
            var cp = cam.transform.position; float k = Knobs.Get("ring1_look_pool", 0.35f), reach = Mathf.Max(0.2f, Knobs.Get("ring1_look_pool_reach", 1f)); int n = 0;
            bool flash = Knobs.Get("ring1_look_pool_flash", 0f) > 0.5f; float cap = Mathf.Max(0f, Knobs.Get("ring1_look_pool_max_int", 3f));
            best.Clear();
            foreach (var l in found)
            {
                if (!l || !l.isActiveAndEnabled || l.intensity <= 0.01f) continue;
                if (!flash && IsFlash(l)) continue; // a gun's muzzle flash or the hit / kill flash: no pool (it whited out the snow on every shot)
                float d = (l.transform.position - cp).magnitude - l.range * reach; best.Add((d, l));
            }
            best.Sort((a, b) => a.d.CompareTo(b.d));
            for (int i = 0; i < best.Count && n < Max; i++)
            {
                var l = best[i].l; float r = l.range * reach; var p = l.transform.position; var c = l.color.linear * Mathf.Min(l.intensity, cap) * k;
                pos[n] = new Vector4(p.x, p.y, p.z, 1f / (r * r)); col[n] = new Vector4(c.r, c.g, c.b, 0f); n++;
            }
            for (int i = n; i < Max; i++) { pos[i] = Vector4.zero; col[i] = Vector4.zero; }
            Pools = n;
            Shader.SetGlobalVectorArray(idPos, pos); Shader.SetGlobalVectorArray(idCol, col); Shader.SetGlobalInt(idN, n); Shader.SetGlobalFloat(idOn, 1f);
            Shader.SetGlobalVector(idGround, new Vector4(Mathf.Clamp(Knobs.Get("ring1_look_ground_end", 0.75f), 0.05f, 1f), Mathf.Max(1f, Knobs.Get("ring1_look_ground_curve", 2f)), 0f, 0f));
            // the horizon and the distance fog: full fog earlier, so the far ground and the far base are the sky's colour before the
            // horizon. Third person only, and never further than the camera already set (a storm keeps its own shorter sight).
            if (IsoCamera.Third && RenderSettings.fog)
            {
                float s = RenderSettings.fogStartDistance, e = RenderSettings.fogEndDistance, far = Knobs.Get("fog_far_m", 110f);
                float e2 = Mathf.Min(e, Mathf.Max(s + 5f, far * Mathf.Clamp(Knobs.Get("ring1_look_fog_end_frac", 0.7f), 0.1f, 1f)));
                float s2 = Mathf.Min(s, e2 * Mathf.Clamp01(Knobs.Get("ring1_look_fog_start_frac", 0.12f)));
                RenderSettings.fogStartDistance = s2; RenderSettings.fogEndDistance = e2; FogEnd = e2;
                var sky = RenderSettings.skybox; // the DuskSky material: hold the fog colour higher above the horizon
                if (sky && sky.shader && sky.shader.name == "GrandEngine/DuskSky") sky.SetFloat("_Hold", Mathf.Clamp01(Knobs.Get("ring1_look_sky_hold", 0.12f)));
            }
        }
        readonly List<(float d, Light l)> best = new List<(float, Light)>();
        // the short flash lights made by a shot (Fight's "Muzzle", Feel's "Feel hit light")
        public static bool IsFlash(Light l) => l && (l.name == "Feel hit light" || l.name == "Muzzle");
    }
}
