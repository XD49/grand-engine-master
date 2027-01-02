using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace GE.Survival.Look.Forest
{
    // FOREST-LOOK-1 (Coder 7, 1 Jan 2027, the director: "start the looks of the environment as what the unity shader can do. The most beautiful dead tree forest").
    // A LOOK BENCH: eighteen levers (five of the AIR, added after the director: "the most beautiful atmosphere shader"; thirteen of fog in the materials, light and surface), each a switch that is OFF. With every switch off this class makes no object, loads no shader and writes nothing: the game is as before.
    // With one on, a single object appears that each frame (after OneRig 5000 and DayLook 6000 have set the day's light and fog):
    //   - lets the forest's bark material (DeadForestView.Bark, made in code) and the ground's materials draw with the bench's two shaders, and puts the game's shaders back when
    //     the last lever goes off or the Play ends (the ground's material is an asset: it must never be left on the bench's shader);
    //   - tells those shaders the levers, the wind (SnowRig's) and the snow's colour through globals;
    //   - sets the sky's light in three tones and lays one grading volume over the picture.
    // It edits no other folder's file and reaches for no player: the shaders read the camera that draws. Where a lever would need a line in someone else's file to be done
    // properly, the README (reports/lead/forest-look-1) names the file.
    [DefaultExecutionOrder(7000)]
    public sealed class ForestLook : MonoBehaviour
    {
        // ---------------- the switches (my-switches rows look.forest_*, ForestLookSheetRows) ----------------
        public static bool SnowCap, Hoar, Wood, Sway, LowFog, ToneSteps, Veil, Sparkle, Shade, Ridges, FireShadow, SkyLight, Grade;
        public static bool BarkAny => SnowCap || Hoar || Wood || Sway || LowFog || ToneSteps || Veil || Control;
        public static bool GroundAny => Sparkle || Shade || Ridges || FireShadow || LowFog || Veil || Control || SnowLook.Any || SunPath.SoftShadow;
        // THE AIR (the full-screen layer of ForestAirVeil.shader): ground mist, the fire's glow in the air, the shafts trunks cut from it, falling snow in depth, the sky's haze
        public static bool AirMist, AirGlow, AirShafts, AirSnow, AirSky;
        public static bool AirAny => AirMist || AirGlow || AirShafts || AirSnow || AirSky || SunPath.AirNeeded;
        public static bool Any => BarkAny || GroundAny || SkyLight || Grade || AirAny || SunPath.Any;
        /// <summary>The bench's control picture: both look shaders in, every lever at 0 (how far the bare shaders are from the game's own)</summary>
        public static bool Control;
        public static void AllOff() { SnowCap = Hoar = Wood = Sway = LowFog = ToneSteps = Veil = Sparkle = Shade = Ridges = FireShadow = SkyLight = Grade = Control = AirMist = AirGlow = AirShafts = AirSnow = AirSky = false; SnowLook.AllOff(); SunPath.AllOff(); }

        // ---------------- the numbers (one place; the bench may write them) ----------------
        public static float CapUp = 0.55f, CapSide = 0.75f;                       // a face counts as up from this normal y; the windward stripe's share
        public static float WoodFloor = 0.018f, WoodGrey = 0.17f, WoodWet = 0.5f; // linear: the darkest wood allowed, the dry grey, wet = bark times this
        public static float SwayM = 0.05f, TrembleM = 0.004f, SwaySpeed = 1f;     // a 6 m pole's top in a gale, m; thin parts, m
        public static float FogFallM = 22f, FogDownMax = 1.6f, Steps = 0.75f;     // the fog thins to 1/e over this height, m; the most it thickens looking down; tone steps 0..1
        public static float VeilAmt = 0.8f, VeilHighM = 1.1f, VeilPatchM = 9f;    // the low veil
        public static float RidgeAmt = 1f, SparkleAmt = 1f, ShadeAmt = 1f;
        public static Color ShadeTint = new Color(0.80f, 0.90f, 1.10f);           // linear multipliers: the shade loses red, keeps blue
        public static float SkyUp = 1.2f, SkySide = 1f, SkyDown = 0.78f;          // the flat ambient times these: from above, from the sides, from below
        public static float GradeAmt = 1f;
        public static float MistAmt = 1f, MistHighM = 1.2f, MistPerM = 0.07f, MistPatchM = 14f;   // the ground mist: falls to 1/e at this height, thickness per metre at the ground
        public static float GlowAmt = 1f, GlowK = 0.04f, ShaftAmt = 0.9f, ShaftDepthM = 4f;        // the fire's glow per metre of air; how dark a shaft, how near the fire's depth a trunk must stand
        public static float AirSnowAmt = 1f, AirSkyAmt = 1f;

        static readonly int idCap = Shader.PropertyToID("_GEF_Cap"), idWood = Shader.PropertyToID("_GEF_Wood"), idSway = Shader.PropertyToID("_GEF_Sway"), idFog = Shader.PropertyToID("_GEF_Fog"), idMist = Shader.PropertyToID("_GEF_Mist"),
            idMistAt = Shader.PropertyToID("_GEF_MistAt"), idWind = Shader.PropertyToID("_GEF_Wind"), idSnow = Shader.PropertyToID("_GEF_Snow"), idShade = Shader.PropertyToID("_GEF_ShadeCol"), idSnowCol = Shader.PropertyToID("_GEF_SnowCol");
        const string GameGround = "GE/Survival/GroundVertexLit", BenchGround = "GE/Survival/Look/ForestGround", BenchBark = "GE/Survival/Look/ForestBark";

static readonly int idAir = Shader.PropertyToID("_GEF_Air"), idAir2 = Shader.PropertyToID("_GEF_Air2"), idAirMist = Shader.PropertyToID("_GEF_AirMist"), idAirSnow = Shader.PropertyToID("_GEF_AirSnowCol"), idAirSlope = Shader.PropertyToID("_GEF_AirSlope");
        static readonly int[] idL = { Shader.PropertyToID("_GEF_AirL0"), Shader.PropertyToID("_GEF_AirL1"), Shader.PropertyToID("_GEF_AirL2"), Shader.PropertyToID("_GEF_AirL3") };
        static readonly int[] idC = { Shader.PropertyToID("_GEF_AirC0"), Shader.PropertyToID("_GEF_AirC1"), Shader.PropertyToID("_GEF_AirC2"), Shader.PropertyToID("_GEF_AirC3") };

        static ForestLook live;
        public static ForestLook Live => live;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { live = null; SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
        static void Loaded(Scene s, LoadSceneMode m) { if (Any) Ensure(); }
        /// <summary>Makes the one object if a switch is on and a Play is up. A switch thrown in the middle of a Play calls this (the bench does)</summary>
        public static void Ensure() { if (live || !Application.isPlaying || !Any) return; live = new GameObject("Forest look (FOREST-LOOK-1, bench)").AddComponent<ForestLook>(); }

        OneRig rig; Shader gameGround, benchGround, benchBark, barkWas; Material barkMat; readonly HashSet<Material> ground = new HashSet<Material>(); readonly List<Material> mats = new List<Material>();
        float nextScan; Vector2 veilAt; AmbientMode modeWas; bool modeKept; Color ambBase, ambWrote; Volume volume; VolumeProfile profile;
        /// <summary>What the last look for ground materials took, ms, and how many it holds (the bench reports them)</summary>
        public float ScanMs { get; private set; }
        public int GroundMats => ground.Count;
        // LOOK-STOPS-1, MEASURING: the last look's frame and how many materials it changed; the longest whole camera hook and its haze part since StopReset
        public int ScanFrame { get; private set; } public int ScanChanged { get; private set; } public int ScanRenderers { get; private set; }
        public static float StopPerCamMs, StopHazeMs; public static void StopReset() { StopPerCamMs = StopHazeMs = 0f; SnowLook.StopReset(); }
        public bool BarkIn => barkMat && barkMat.shader == benchBark;

        void Awake() { gameGround = Shader.Find(GameGround); benchGround = Resources.Load<Shader>("ForestGround"); benchBark = Resources.Load<Shader>("ForestBark"); if (!benchGround || !benchBark) Debug.LogError("FOREST-LOOK: the bench's shaders are not in Resources"); }

        void LateUpdate()
        {
            if (!Any) { Destroy(gameObject); return; } // the last lever went off: OnDestroy puts everything back
            if (!rig) rig = FindAnyObjectByType<OneRig>();
            Bark(BarkAny); Ground(GroundAny);

            // the wind: where it blows toward and how hard, the snow rig's own
            Vector2 toward = Vector2.right; float ms = 3f;
            if (rig && rig.Snow && rig.Snow.Weather != null) { toward = rig.Snow.WindToward; ms = rig.Snow.Weather.WindMs; }
            if (toward.sqrMagnitude < 1e-4f) toward = Vector2.right; toward.Normalize();
            veilAt += toward * (Mathf.Max(0.5f, ms * 0.35f) * Time.deltaTime);
            Shader.SetGlobalVector(idWind, new Vector4(toward.x, toward.y, ms, Time.time));
            Shader.SetGlobalVector(idMistAt, new Vector4(veilAt.x, veilAt.y, 0f, 0f));
            var snow = new Color(0.9f, 0.91f, 0.94f);
            if (rig && rig.Valley != null && rig.Valley.Chunks && rig.Valley.Chunks.Look != null) snow = rig.Valley.Chunks.Look.snow;
            Shader.SetGlobalVector(idSnowCol, (Vector4)snow.linear);

            Shader.SetGlobalVector(idCap, new Vector4(SnowCap ? 1f : 0f, Hoar ? 1f : 0f, CapUp, CapSide));
            Shader.SetGlobalVector(idWood, new Vector4(Wood ? 1f : 0f, WoodFloor, WoodGrey, WoodWet));
            Shader.SetGlobalVector(idSway, Sway ? new Vector4(SwayM, TrembleM, SwaySpeed, 1f) : Vector4.zero);
            Shader.SetGlobalVector(idFog, new Vector4(LowFog ? 1f : 0f, FogFallM, FogDownMax, ToneSteps ? Steps : 0f));
            Shader.SetGlobalVector(idMist, new Vector4(Veil ? VeilAmt : 0f, VeilHighM, VeilPatchM, 0f));
            Shader.SetGlobalVector(idSnow, new Vector4(Sparkle ? SparkleAmt : 0f, Shade || SunPath.SoftShadow ? ShadeAmt : 0f, Ridges ? RidgeAmt : 0f, FireShadow ? 1f : 0f));
            Shader.SetGlobalVector(idShade, new Vector4(ShadeTint.r, ShadeTint.g, ShadeTint.b, 1f));

            if ((AirAny || SnowLook.Fire) && Time.unscaledTime >= nextFires)
            {   // the point lights that burn: a fire, a flare, a lamp. Looked for twice a second.
                nextFires = Time.unscaledTime + 0.5f; fires.Clear();
                foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Point && l.isActiveAndEnabled) fires.Add(l);
            }
            SunPath.Frame(rig); // DAY-LOOK-1: the sun's path, the blue hour, the moon, the bright overcast (after the rig's own light; before the air reads the fog)
            Sky(SkyLight); Graded(Grade); Coloured(SunPath.Colour); Air(AirAny); SnowLook.Frame(toward, ms);
        }

        // THE AIR: one full-screen triangle, drawn for whichever camera draws (nothing here knows a player). What depends on the camera (the ground under it, the fires
        // near it) is written just before that camera draws.
        GameObject veil; Material veilMat; Mesh veilMesh; TerrainOne land; readonly List<Light> fires = new List<Light>(); float nextFires; readonly Light[] pick = new Light[4]; readonly float[] pickD = new float[4];
        public int Fires => fires.Count;
        void Air(bool on)
        {
            if (!on) { if (veil) veil.SetActive(false); Shader.SetGlobalVector(idAir, Vector4.zero); Shader.SetGlobalVector(idAir2, Vector4.zero); return; }
            if (!veil)
            {
                var sh = Resources.Load<Shader>("ForestAirVeil"); if (!sh) { Debug.LogError("FOREST-LOOK: the air shader is not in Resources"); return; }
                veilMat = new Material(sh) { name = "forest air (bench)" };
                veilMesh = new Mesh { name = "forest air" }; veilMesh.vertices = new[] { new Vector3(-1f, -1f, 0f), new Vector3(3f, -1f, 0f), new Vector3(-1f, 3f, 0f) }; veilMesh.triangles = new[] { 0, 1, 2 };
                veilMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e7f);
                veil = new GameObject("air"); veil.transform.SetParent(transform, false); veil.AddComponent<MeshFilter>().sharedMesh = veilMesh;
                var r = veil.AddComponent<MeshRenderer>(); r.sharedMaterial = veilMat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.allowOcclusionWhenDynamic = false;
            }
            if (!veil.activeSelf) veil.SetActive(true);
            float fogEnd = Mathf.Max(20f, RenderSettings.fogEndDistance);
            Shader.SetGlobalVector(idAir, new Vector4(AirMist ? MistAmt : 0f, AirGlow || AirShafts ? GlowAmt : 0f, AirShafts ? ShaftAmt * Mathf.Clamp(fogEnd / 60f, 0.35f, 1f) : 0f, AirSnow ? AirSnowAmt : 0f));
            Shader.SetGlobalVector(idAir2, new Vector4(AirSky ? AirSkyAmt : 0f, GlowK * Mathf.Clamp(140f / fogEnd, 0.6f, 1.3f), ShaftDepthM, 0.13f * Mathf.Clamp(70f / fogEnd, 1f, 2.6f)));
            Shader.SetGlobalVector(idAirSnow, (Vector4)(RenderSettings.fogColor.linear * 1.18f));
        }
        void OnEnable() { RenderPipelineManager.beginCameraRendering += PerCamera; RenderPipelineManager.endCameraRendering += AfterCamera; }
        void OnDisable() { RenderPipelineManager.beginCameraRendering -= PerCamera; RenderPipelineManager.endCameraRendering -= AfterCamera; SunPath.CameraEnd(null); }
        void AfterCamera(ScriptableRenderContext ctx, Camera cam) { SunPath.CameraEnd(cam); }
        void PerCamera(ScriptableRenderContext ctx, Camera cam) { long t = System.Diagnostics.Stopwatch.GetTimestamp(); PerCameraDo(ctx, cam); StopPerCamMs = Mathf.Max(StopPerCamMs, (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000f / System.Diagnostics.Stopwatch.Frequency); }
        void PerCameraDo(ScriptableRenderContext ctx, Camera cam)
        {
            long th = System.Diagnostics.Stopwatch.GetTimestamp();
            SunPath.CameraBegin(cam);
            if (!land) land = FindAnyObjectByType<TerrainOne>();
            SunPath.CameraHaze(cam, land && land.Ground != null ? (x, z) => land.Ground.Contains(x, z) ? land.Ground.SurfaceHeight(x, z) : land.Gen != null ? land.Gen.Height(x, z) : -1e4f : (System.Func<float, float, float>)null);
            StopHazeMs = Mathf.Max(StopHazeMs, (System.Diagnostics.Stopwatch.GetTimestamp() - th) * 1000f / System.Diagnostics.Stopwatch.Frequency);
            bool air = AirAny && veil; if (!air && !SnowLook.Any) return;
            var at = cam.transform.position; float ground = at.y - 1.7f;
            if (!land) land = FindAnyObjectByType<TerrainOne>();
            if (SnowLook.Any) SnowLook.Camera(cam, land ? land.Ground : null, fires);
            if (!air) return;
            if (land && land.Ground != null) ground = land.Ground.Contains(at.x, at.z) ? land.Ground.SurfaceHeight(at.x, at.z) : land.Gen != null ? land.Gen.Height(at.x, at.z) : ground;
            Vector2 slope = Vector2.zero;
            if (land && land.Ground != null && land.Ground.Contains(at.x + 6f, at.z + 6f) && land.Ground.Contains(at.x - 6f, at.z - 6f))
                slope = new Vector2(land.Ground.SurfaceHeight(at.x + 6f, at.z) - land.Ground.SurfaceHeight(at.x - 6f, at.z), land.Ground.SurfaceHeight(at.x, at.z + 6f) - land.Ground.SurfaceHeight(at.x, at.z - 6f)) / 12f;
            Shader.SetGlobalVector(idAirMist, new Vector4(ground, MistHighM, MistPerM, MistPatchM)); Shader.SetGlobalVector(idAirSlope, new Vector4(slope.x, slope.y, 0f, 0f));
            // the four fires nearest this camera
            for (int k = 0; k < 4; k++) { pick[k] = null; pickD[k] = 80f * 80f; }
            foreach (var l in fires)
            {
                if (!l || !l.isActiveAndEnabled || l.intensity <= 0f) continue; float d = (l.transform.position - at).sqrMagnitude;
                for (int k = 0; k < 4; k++) if (d < pickD[k]) { for (int j = 3; j > k; j--) { pick[j] = pick[j - 1]; pickD[j] = pickD[j - 1]; } pick[k] = l; pickD[k] = d; break; }
            }
            for (int k = 0; k < 4; k++)
            {
                var l = pick[k]; if (!l) { Shader.SetGlobalVector(idL[k], Vector4.zero); Shader.SetGlobalVector(idC[k], Vector4.zero); continue; }
                var p = l.transform.position; var c = l.color.linear; float top = Mathf.Max(c.r, Mathf.Max(c.g, c.b), 1e-3f);
                Shader.SetGlobalVector(idL[k], new Vector4(p.x, p.y, p.z, Mathf.Max(l.range, 1f)));
                Shader.SetGlobalVector(idC[k], (Vector4)(c / top * Mathf.Sqrt(l.intensity)));
            }
        }

        // THE BARK: one material draws every tree of the forest, the drawn tiles and the trees the axe stands
        void Bark(bool on)
        {
            if (!on) { if (barkMat && barkWas && barkMat.shader == benchBark) barkMat.shader = barkWas; return; }
            var view = DeadForestView.I; if (!view || view.Forest == null || !benchBark) return;
            var m = view.Bark; if (m != barkMat) { barkMat = m; barkWas = m.shader == benchBark ? Shader.Find("Universal Render Pipeline/Lit") : m.shader; }
            if (m.shader != benchBark) m.shader = benchBark;
        }

        // THE GROUND: the near ground, the far land, the piles at the trees' feet and the fine snow all draw with the game's ground shader, some through copies of the
        // material made later. Every 2 s the renderers are looked through for a material still on it.
        void Ground(bool on)
        {
            if (!on) { GroundBack(); return; }
            if (!gameGround || !benchGround) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (scanList != null)
            {   // LOOK-STOPS-1: a look in the making: the next ScanAFrame renderers of its list
                int to = Mathf.Min(scanList.Length, scanAt + ScanAFrame);
                for (; scanAt < to; scanAt++) { var r = scanList[scanAt]; if (!r) continue; r.GetSharedMaterials(mats); foreach (var m in mats) if (m && m.shader == gameGround) { m.shader = benchGround; ground.Add(m); scanChanged++; } }
                scanMs += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; float step = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; if (step > scanStepMax) scanStepMax = step;
                if (scanAt >= scanList.Length) { ScanFrame = Time.frameCount; ScanChanged = scanChanged; ScanRenderers = scanList.Length; ScanMs = scanMs; ScanStepMs = scanStepMax; scanList = null; }
                return;
            }
            if (Time.unscaledTime < nextScan) return; nextScan = Time.unscaledTime + 2f;
            var all = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
            if (ScanSpread && ground.Count > 0)
            {   // the list is taken now and read a little each frame (the first look of all, when nothing is held yet, is still read at once: the ground must not draw a frame in the game's shader)
                scanList = all; scanAt = 0; scanChanged = 0; scanMs = scanStepMax = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; return;
            }
            int changed = 0, seen = 0;
            foreach (var r in all)
            {
                r.GetSharedMaterials(mats); seen++;
                foreach (var m in mats) if (m && m.shader == gameGround) { m.shader = benchGround; ground.Add(m); changed++; }
            }
            ScanFrame = Time.frameCount; ScanChanged = changed; ScanRenderers = seen;
            ScanMs = ScanStepMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }
        void GroundBack() { foreach (var m in ground) if (m && m.shader == benchGround) m.shader = gameGround; ground.Clear(); nextScan = 0f; scanList = null; }
        /// <summary>LOOK-STOPS-1, THE SECOND MEND (on): the 2 s look through every mesh renderer (5,000 in the forest, 5 to 9 ms in one frame) is read ScanAFrame renderers a frame. Off = as before.</summary>
        public static bool ScanSpread = true; public static int ScanAFrame = 250;
        MeshRenderer[] scanList; int scanAt, scanChanged; float scanMs, scanStepMax;
        /// <summary>The longest single frame's share of the last look, ms</summary>
        public float ScanStepMs { get; private set; }

        // THE SKY'S LIGHT: under an overcast sky the light comes from the whole sky above, less from the sides, least from below. The game's ambient is one flat colour;
        // here it is that colour in three tones, so what looks up is lighter and an underside darker. OneRig writes the flat colour anew each frame it lights.
        void Sky(bool on)
        {
            if (!on) { if (modeKept) { RenderSettings.ambientMode = modeWas; RenderSettings.ambientLight = ambBase; modeKept = false; } return; }
            var now = RenderSettings.ambientLight; if (!modeKept || now != ambWrote) ambBase = now; // not written anew this frame: the colour is still ours from the last
            if (!modeKept) { modeWas = RenderSettings.ambientMode; modeKept = true; }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambWrote = ambBase * SkyUp; RenderSettings.ambientEquatorColor = ambBase * SkySide; RenderSettings.ambientGroundColor = ambBase * SkyDown;
        }

        // THE GRADE: the washed look kept, the darks a touch cool and lifted off pure black, the lights a touch warm. One global volume over the game's own.
        void Graded(bool on)
        {
            if (!on) { if (volume) volume.weight = 0f; return; }
            if (!volume)
            {
                var go = new GameObject("grade"); go.transform.SetParent(transform, false); volume = go.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 20f;
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                var split = profile.Add<SplitToning>(true); split.shadows.Override(new Color(0.488f, 0.5f, 0.516f)); split.highlights.Override(new Color(0.52f, 0.505f, 0.49f)); split.balance.Override(0f);
                var lgg = profile.Add<LiftGammaGain>(true); lgg.lift.Override(new Vector4(1f, 1f, 1f, 0.006f));
                volume.sharedProfile = profile;
            }
            volume.weight = Mathf.Clamp01(GradeAmt);
        }

        // MORE COLOUR (look.day_colour): the wash toned down. The grade's share: saturation and a little contrast, one global volume over the game's own.
        Volume colVolume; VolumeProfile colProfile; ColorAdjustments colAdj;
        void Coloured(bool on)
        {
            if (!on) { if (colVolume) colVolume.weight = 0f; return; }
            if (!colVolume)
            {
                var go = new GameObject("colour"); go.transform.SetParent(transform, false); colVolume = go.AddComponent<Volume>(); colVolume.isGlobal = true; colVolume.priority = 21f;
                colProfile = ScriptableObject.CreateInstance<VolumeProfile>(); colAdj = colProfile.Add<ColorAdjustments>(true); colVolume.sharedProfile = colProfile;
            }
            colAdj.saturation.Override(SunPath.ColourStep >= 2 ? SunPath.ColourSaturation2 : SunPath.ColourSaturation); colAdj.contrast.Override(SunPath.ColourContrast); colVolume.weight = 1f;
        }

        void OnDestroy()
        {
            if (colProfile) Destroy(colProfile);
            Bark(false); GroundBack(); Sky(false); Air(false); SnowLook.Release(); if (profile) Destroy(profile); if (veilMat) Destroy(veilMat); if (veilMesh) Destroy(veilMesh);
            foreach (int id in new[] { idCap, idWood, idSway, idFog, idMist, idSnow }) Shader.SetGlobalVector(id, Vector4.zero);
            if (live == this) live = null;
        }
    }
}
