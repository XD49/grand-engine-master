using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchBeam
{
    // WATCH-BEAM-1 stage 1: a pool of light where the gaze lands, on snow, rock, trees, the hull and him, drawn from the camera's
    // depth picture after the fog veil and the far land. No real light (by day the ground shader caps one at 1.25 x flat snow) and
    // NO SHADOWS yet: it shines through rock and roofs. One entry: Set(eye, landing point, width, colour, strength).
    // Nobody calling Set = it follows CrashWatch's search beam (read only; its glow and ribbon width change on the Play copy only).
    [DefaultExecutionOrder(7100)] // after CrashWatchRig (7000) has aimed the beam and DayFog (6150) has set the fog
    public sealed class WatchBeamRig : MonoBehaviour
    {
        public static bool ForceOn; // a probe's switch (the asset stays off)
        public static bool Hide;    // a probe: not drawn, to compare
        public static System.Action ProbeFog; // a probe: a forced whiteout, written after every other fog writer
        public static WatchBeamRig I { get; private set; }
        static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { hooked = false; I = null; Hide = false; ProbeFog = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { if (!hooked) { hooked = true; SceneManager.sceneLoaded += Loaded; } Attach(); }
        static void Loaded(Scene s, LoadSceneMode m) => Attach();
        static void Attach()
        {
            var s = Resources.Load<WatchBeamSettings>("WatchBeam/WatchBeamSettings");
            if (!(ForceOn || (s && s.on) || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-watchBeam") >= 0) || I) return;
            if (!s) s = ScriptableObject.CreateInstance<WatchBeamSettings>();
            var go = new GameObject("Watch beam light (WATCH-BEAM-1)"); I = go.AddComponent<WatchBeamRig>(); I.S = Instantiate(s); I.S.name = "WatchBeamSettings (Play copy)";
            Debug.Log("WATCHBEAM: the switch is ON");
        }

        public WatchBeamSettings S;
        // ---- the one entry. strength 0 = no light. Call it each frame (or once: it holds until Release) ----
        public static void Set(Vector3 eye, Vector3 landing, float widthM, Color colour, float strength)
        {
            if (!I) return; I.called = true; I.eye = eye; I.land = landing; I.width = widthM; I.colour = colour; I.strength = strength;
        }
        public static void Release() { if (I) { I.called = false; I.strength = 0f; } } // back to following the search beam

        bool called; Vector3 eye, land; float width, strength; Color colour;
        public Vector3 LandAt => land; public float Strength => strength; public float Blizzard { get; private set; } public float Day { get; private set; } = 1f;
        Material mulMat, airMat; Mesh box; GameObject mulGo, airGo; MeshRenderer mulR, airR; OneRig one; DayFog fog; Texture2D lut; Color[] px; const int LutN = 256; const float LutMaxM = 8000f;
        CrashWatchRig cw; float cwGlow0, cwEnd0; bool cwHeld;
        static readonly int idEye = Shader.PropertyToID("_WbEye"), idLand = Shader.PropertyToID("_WbLand"), idDir = Shader.PropertyToID("_WbDir"), idCol = Shader.PropertyToID("_WbCol"), idP = Shader.PropertyToID("_WbP"),
            idQ = Shader.PropertyToID("_WbQ"), idA = Shader.PropertyToID("_WbA"), idB = Shader.PropertyToID("_WbB"), idLut = Shader.PropertyToID("_WbFog");

        void Awake()
        {
            var sh = Shader.Find("GE/WatchBeamLight"); if (!sh) { Debug.LogError("WATCHBEAM: GE/WatchBeamLight shader missing"); enabled = false; return; }
            box = Cube(); mulMat = new Material(sh) { name = "watch beam pool", renderQueue = 2710 }; airMat = new Material(sh) { name = "watch beam air", renderQueue = 2711 }; // the fog veil 2600, CrashWatch's far land and body 2700
            mulMat.SetShaderPassEnabled("SRPDefaultUnlit", false); airMat.SetShaderPassEnabled("UniversalForward", false);
            (mulGo, mulR) = Part("pool", mulMat); (airGo, airR) = Part("lit air", airMat);
            lut = new Texture2D(LutN, 1, TextureFormat.RFloat, false, true) { name = "watch beam fog by distance", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; px = new Color[LutN];
        }
        (GameObject, MeshRenderer) Part(string n, Material m)
        {
            var g = new GameObject("watch beam " + n); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = box; var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = false; return (g, r);
        }
        static Mesh Cube()
        {
            var v = new Vector3[8]; for (int i = 0; i < 8; i++) v[i] = new Vector3((i & 1) - 0.5f, ((i >> 1) & 1) - 0.5f, ((i >> 2) & 1) - 0.5f);
            return new Mesh { name = "watch beam box", vertices = v, triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 }, bounds = new Bounds(Vector3.zero, Vector3.one) };
        }
        // the fog share as the world draws it (the day fog's own curve, else Unity's fog)
        public float FogShare(float d)
        {
            if (!RenderSettings.fog) return 0f;
            if (RenderSettings.fogMode == FogMode.Linear) return fog && fog.On ? Mathf.Clamp01(fog.ShareAt(d)) : Mathf.Clamp01((d - RenderSettings.fogStartDistance) / Mathf.Max(0.01f, RenderSettings.fogEndDistance - RenderSettings.fogStartDistance));
            float k = RenderSettings.fogDensity * d; return 1f - Mathf.Exp(RenderSettings.fogMode == FogMode.ExponentialSquared ? -k * k : -k);
        }
        void Follow()
        {
            if (!cw) cw = CrashWatchRig.I; bool ok = cw && cw.Built && cw.S && cw.S.beamOn && cw.BeamLands; Hold(ok);
            if (!ok) { strength = 0f; return; }
            eye = cw.EyeAt; land = cw.BeamLandAt; width = S.widthM; colour = S.colour; strength = 1f;
        }
        // CrashWatch's settings are its Play copy: the asset is never written; put back when this lets go
        void Hold(bool on)
        {
            if (!cw || !cw.S) { cwHeld = false; return; }
            if (on) { if (!cwHeld) { cwHeld = true; cwGlow0 = cw.S.beamLandGlow; cwEnd0 = cw.S.beamEndWidthM; } cw.S.beamLandGlow = cwGlow0 * S.oldGlowKeep; cw.S.beamEndWidthM = S.ribbonFits ? S.widthM : cwEnd0; }
            else if (cwHeld) { cwHeld = false; cw.S.beamLandGlow = cwGlow0; cw.S.beamEndWidthM = cwEnd0; }
        }
        void LateUpdate()
        {
            ProbeFog?.Invoke(); if (!called) Follow(); else Hold(false);
            bool draw = strength > 0.001f && width > 0.1f && !Hide && (land - eye).sqrMagnitude > 1f; airR.enabled = draw; mulR.enabled = draw && Day > 0.01f; if (!draw) return;
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!fog) fog = FindAnyObjectByType<DayFog>();
            Day = one && one.Clock != null ? Mathf.Clamp01(one.Clock.Light) : 1f;
            Blizzard = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 0.95f, FogShare(18f)));
            for (int i = 0; i < LutN; i++) { float u = (i + 0.5f) / LutN; px[i] = new Color(FogShare(u * u * LutMaxM), 0f, 0f); } lut.SetPixels(px); lut.Apply(false);
            var dir = (land - eye).normalized; float R = width * 0.5f, down = Mathf.Clamp(Mathf.Sqrt(dir.x * dir.x + dir.z * dir.z) / Mathf.Max(0.12f, -dir.y), 0f, 6f);
            float reach = R * S.surroundReach, along = reach * down + 40f; // the footprint runs long along a slanted beam; 40 m more for the relief
            Place(mulGo.transform, dir, -along, along, reach); Place(airGo.transform, dir, -Mathf.Max(S.airUpM, along), along, R);
            foreach (var m in new[] { mulMat, airMat })
            {
                m.SetVector(idEye, eye); m.SetVector(idLand, land); m.SetVector(idDir, dir); m.SetTexture(idLut, lut);
                m.SetVector(idCol, new Vector4(colour.r, colour.g, colour.b, Mathf.Clamp01(strength)));
                m.SetVector(idP, new Vector4(R, S.edge, S.surroundReach, S.backShare)); m.SetVector(idQ, new Vector4(S.dayTint * Day, S.daySurround * Day, S.nightLight * (1f - Day), Mathf.Lerp(S.cutNight, S.cutDay, Day) * (1f - Blizzard)));
                m.SetVector(idA, new Vector4(Mathf.Lerp(Mathf.Lerp(S.airNight, S.airDay, Day), S.airBlizzard, Blizzard), Mathf.Max(S.airUpM, along), Mathf.Lerp(0.4f, 1f, Day), LutMaxM)); m.SetVector(idB, new Vector4(S.dayLift * Day, 0f, 0f, 0f));
            }
        }
        void Place(Transform t, Vector3 dir, float from, float to, float r) { t.SetPositionAndRotation(land + dir * (from + to) * 0.5f, Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.99f ? Vector3.forward : Vector3.up)); t.localScale = new Vector3(r * 2f, r * 2f, to - from); }
        void OnDestroy() { Hold(false); foreach (var o in new Object[] { mulMat, airMat, box, lut, S }) if (o) Destroy(o); if (I == this) I = null; }

        // ---- the panel: its own small button under CrashWatch's "Watcher" button; the sliders change the Play copy only ----
        bool open; Vector2 scroll;
        void OnGUI()
        {
            if (!S) return; var b = new Rect(Screen.width - 112f, 74f, 100f, 26f);
            if (GUI.Button(b, open ? "Light: close" : "Beam light")) open = !open; if (!open) return;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            var r = new Rect(Screen.width - 400f, 172f, 388f, Mathf.Min(430f, Screen.height - 190f)); GUI.Box(r, ""); GUILayout.BeginArea(new Rect(r.x + 8f, r.y + 6f, r.width - 16f, r.height - 12f)); scroll = GUILayout.BeginScrollView(scroll);
            float Row(string n, float v, float lo, float hi) { GUILayout.BeginHorizontal(); GUILayout.Label($"{n}  {v:0.00}", GUILayout.Width(210f)); v = GUILayout.HorizontalSlider(v, lo, hi); GUILayout.EndHorizontal(); return v; }
            S.widthM = Row("Light width, m", S.widthM, 10f, 200f); S.edge = Row("Soft edge", S.edge, 0.02f, 1f);
            S.dayTint = Row("Day: amber on snow", S.dayTint, 0f, 1f); S.daySurround = Row("Day: darker round it", S.daySurround, 0f, 0.8f); S.surroundReach = Row("Day: dark ring reach", S.surroundReach, 1.1f, 4f);
            S.dayLift = Row("Day: light on him, rock, trees", S.dayLift, 0f, 1f); S.nightLight = Row("Night: brightness", S.nightLight, 0f, 2f); S.backShare = Row("Light on far sides", S.backShare, 0f, 1f);
            S.cutDay = Row("Seen through fog, day", S.cutDay, 0f, 1f); S.cutNight = Row("Seen through fog, night", S.cutNight, 0f, 1f);
            S.airDay = Row("Lit air, day", S.airDay, 0f, 1f); S.airNight = Row("Lit air, night", S.airNight, 0f, 1f); S.airBlizzard = Row("Lit air, blizzard", S.airBlizzard, 0f, 1f); S.airUpM = Row("Lit air, height up the beam, m", S.airUpM, 10f, 600f);
            S.colour.r = Row("Colour red", S.colour.r, 0f, 1f); S.colour.g = Row("Colour green", S.colour.g, 0f, 1f); S.colour.b = Row("Colour blue", S.colour.b, 0f, 1f);
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
    }
}
