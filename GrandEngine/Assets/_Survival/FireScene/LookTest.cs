using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene
{
    // LOOK-TEST (12-12, the director's BioShock night reference): a switch in Survival_Fire2, OFF by default; L turns it on (was Ctrl+L).
    // When on it goes over the scene's own look every frame (after the day light, OneRig at 5000): a dark blue night, the fire
    // the only warm colour; exponential-squared fog so shapes go flat at 20-30 m; dense sideways wind streaks lit by the lights
    // (the snow glows near a fire); a fake bounce on every light (FakeBounce); a halo on each fire seen far off in the snow; a
    // test spotlight (flashlight in the hand + a lighthouse on a pole) with its beam visible in the air; a rim on the body.
    // When off it writes nothing: the scene's own rigs put their look back the next frame. Nothing here touches the rules.
    [DefaultExecutionOrder(6200)] // NIGHT-BLEND-1: after the snow ladder (6100), so the night look blends over the fog it wrote this frame
    public sealed class LookTest : MonoBehaviour
    {
        public static float StreakHush; // POST-WALL-1: 0..1, the share of wind streaks a shelter takes away (Camp's PostWall sets it from the body's shelter)
        [System.Serializable]
        public sealed class LookTestSettings
        {
            [Header("Night grade")]
            // pass 3 (director 12-12: "now it's like purple"): slate / steel blue-grey, a touch toward teal, never indigo; the
            // fog is a paler haze than what stands in it, so trunks and the body read as dark shapes against it far off
            [Tooltip("The air / fog colour at night: the haze far things sink into")] public Color air = new Color(0.40f, 0.46f, 0.50f);
            [Tooltip("Flat ambient (kept low: unlit ground near the player stays unreadable)")] public Color ambient = new Color(0.018f, 0.023f, 0.027f);
            [Tooltip("The moon (the scene's sun at night)")] public Color moon = new Color(0.62f, 0.72f, 0.78f);
            public float moonIntensity = 0.10f;
            [Tooltip("Pass 3b: how bright the night is (1 = pass 3; default 0.513 = step v09, the director's pick 12-12). Scales the haze, the ambient and the moon together, so the hue and the haze-over-silhouette ratio stay; local lights are not touched")] [Range(0.1f, 1f)] public float night = 0.513f;
            [Tooltip("Exponential-squared fog density: 0.07 = 90% at 10 m clear, about 5% left at 25 m")] public float fogDensity = 0.05f;
            [Tooltip("Far clip while the test is on, m (exp2 fog at 0.07 leaves 0.005% at 45 m)")] public float farClip = 45f;
            [Tooltip("FREE-DAY-1 (Lead 12-17): at the full night blizzard (BlizzardShare 1) the fog density goes to this (0.1: ~10% left at 15 m, gone by 25 m)")] public float blizFogDensity = 0.1f;
            [Tooltip("FREE-DAY-1: at the full blizzard the streak rate x this, and each streak's largest size x blizSizeMul")] public float blizStreakMul = 3.5f, blizSizeMul = 1.8f;
            [Tooltip("FREE-DAY-1: at the full blizzard the fog colour x this (air full of snow scatters what light there is: a grey wall, not plain dark)")] public float blizFogLift = 1.7f;
            [Tooltip("Shadows pulled toward slate (shadows/midtones/highlights)")] public Vector4 shadowsTint = new Vector4(0.96f, 1.0f, 1.03f, 0f);
            public Vector4 midtonesTint = new Vector4(0.99f, 1.0f, 1.01f, 0f);
            public float bloom = 0.55f;
            [Header("Wind streaks")]
            [Tooltip("Streaks a second at 15 m/s (scaled by wind)")] public float streakRate = 9000f;
            [Tooltip("Streak length per m/s of speed (stretched billboard velocity scale)")] public float streakStretch = 0.012f;
            public Vector2 streakSize = new Vector2(0.008f, 0.016f);
            [Tooltip("Largest a flake may draw, share of the screen (caps the near ones)")] public float flakeMaxScreen = 0.006f;
            [Tooltip("Lit flakes take this share of the light's colour (0 = white, 1 = the light's own colour): snow near a fire reads pale warm white")] [Range(0f, 1f)] public float flakeColour = 0.3f;
            [Range(0f, 1f)] public float streakAlpha = 0.55f;
            [Tooltip("Hide the scene's own falling snow while on")] public bool hideFlakes = true;
            [Tooltip("Pass 2: the streaks are lit only by local lights (no moon, no ambient): this x the light on them")] public float flakeGain = 2.2f;
            [Tooltip("... and this much brighter looking toward the light (forward scattering)")] public float flakeForward = 3f;
            [Tooltip("Streaks a second in calm air, as a share of the windy rate")] [Range(0f, 1f)] public float calmShare = 0.35f;
            [Header("Pass 2: fire light")]
            [Tooltip("The fire's lamp reaches this x sqrt(kW), m (15 kW: 12 m, 100 kW: 30 m); the scene's lamp is kept to the pile")] public float fireRangeK = 3f;
            [Tooltip("The fire's lamp intensity = this x kW^fireIntensityPow (pass 3: below linear, so a big fire does not blow the snow out next to it)")] public float fireIntensityK = 1.7f;
            public float fireIntensityPow = 0.78f;
            [Tooltip("The lamp is never lower than this over the fire, m (a low lamp burns a white disc into the snow round the pile)")] public float fireLampMinUp = 0.9f;
            [Tooltip("A torch (a burning piece in the hands) gives at least this intensity and range: a flame at eye height, close")] public Vector2 torchMin = new Vector2(3f, 9f);
            [Tooltip("The lamp sits this x the flame's height above the fire (a tall flame lights trunks and walls higher up)")] public float fireLampUp = 0.8f;
            [Tooltip("Smoke lit only by the lights (alpha), a faint edge so the column is not a hole")] public float smokeGain = 0.6f;
            public float smokeLift = 0.006f;
            public Color smokeTint = new Color(0.62f, 0.6f, 0.58f);
            [Header("Bounce")]
            [Tooltip("Share of a light carried by its bounce")] [Range(0f, 1f)] public float bounceShare = 0.5f;
            [Tooltip("Bounce reach = the light's range x this")] public float bounceRange = 2.4f;
            [Header("Halo and beam")]
            [Tooltip("Halo size = (0.6 + 0.9 sqrt(intensity)) x this x (1 + distance / haloSpread), m: the farther, the more air scatters it")] public float haloSize = 1.1f;
            public float haloSpread = 30f;
            [Tooltip("COLD-1 beam pop (Lead 12-13): light in the air (beams, halos, glare) is seen this far, m, then gone; it was cut at the view's far plane (~45 m), a cut that moved as the camera turned")] public float airFarM = 160f;
            [Tooltip("COLD-1: over this last stretch, m, it fades out (no hard cut)")] public float airFadeM = 50f;
            [Tooltip("Halo brightness per unit of light intensity")] public float haloGain = 0.07f;
            [Tooltip("Beam brightness")] public float beamGain = 0.12f;
            [Tooltip("Blowing snow in the halo and beam (0 smooth .. 1 streaky)")] [Range(0f, 1f)] public float airNoise = 0.7f;
            [Header("Test spotlights")]
            // COLD-1 hand torch (director 12-13): a hot centre about 25 deg with a soft edge, a faint spill out to about 60 deg, reach about 30 m.
            // COLD-1 torch fix (Lead 12-13): held level over flat snow it lit one patch ~5 m out and nothing past 10 m: on flat ground the light
            // falls ~ distance cubed (grazing x distance squared), so the beam is now narrow and strong, its hot core a few deg below the
            // horizon landing 10-20 m out, its soft edge dimming the near snow; the cap by the light that lands keeps walls and feet from white
            public float flashIntensity = 2000f; public float flashRange = 42f; public float flashAngle = 24f;
            [Tooltip("COLD-1 fix C: inner cone as a share of the cone (low = a soft edge that fades out over most of the pool)")] [Range(0f, 1f)] public float flashInner = 0.12f;
            [Tooltip("COLD-1 fix C: a pool nearer than this, m, gets no brighter than one this far (aimed down at the feet the snow burnt white)")] public float flashFullM = 9f;
            [Tooltip("COLD-1 fix C: the lamp this far ahead of the body, m (at 0.15 its cone lit the body's own side: a white bar by the body)")] public float flashForward = 0.45f;
            [Tooltip("COLD-1 fix C: the beam in the air fades in over this many m from the lamp (from behind, its bright tip drew a white bar by the body)")] public float flashBeamNear = 1.5f;
            [Tooltip("Flashlight pitched down from the crosshair, deg (COLD-1: 3 put the pool ~30 m out on open ground, at the range's end: nothing showed; 8 lands it ~11 m out, beside the body)")] public float flashDown = 0f;
            [Tooltip("COLD-1 motion: the lamp turned this many deg toward the camera's side, so its pool lands beside the body's silhouette, not behind it")] public float flashYaw = 7f;
            [Tooltip("COLD-1 motion: looking level or up, the pool lands at most this far out, m (far and thin); looking down it comes near")] public float flashFarM = 30f;
            [Tooltip("COLD-1 motion: a pool nearer than this never gets dimmer than this share (the near cap, from the nearest thing in the cone)")] [Range(0f, 1f)] public float flashNearMin = 0.02f;
            [Tooltip("COLD-1 torch fix 2: the wide faint spill, its brightest spot as light (like flashCapE; the cap by light keeps it even, no hot spot): the snow from the feet to ~4 m reads grey, not black")] [Range(0f, 0.5f)] public float flashSpill = 0.07f;
            [Tooltip("COLD-1 torch fix 2: 90 puts the snow from the feet out inside the spill (60 left 2 m at its soft lower edge)")] public float flashSpillAngle = 90f; public float flashSpillRange = 24f;
            [Tooltip("COLD-1 torch fix: the hand torch is carried this many deg below the aim line (held level, its hot centre still lands on the snow a few m ahead, as people carry one)")] public float handCarryDown = 1.5f;
            [Tooltip("COLD-1 torch fix: the near cap by the light that lands (angle and distance) instead of the distance alone: level over flat snow the cone's lower edge met the snow at ~4 m and the old cap dimmed the whole torch ~6x")] public bool flashCapByLight = true;
            [Tooltip("COLD-1 torch fix: with the cap by light, the most light any surface gets (intensity x cos / distance^2): 0.9 is bright snow, not white")] public float flashCapE = 1.2f;
            [Tooltip("The torch's light held out from the body: right (camera side), forward, up, m")] public Vector3 torchOut = new Vector3(0.5f, 1.25f, 0.55f);
            [Tooltip("COLD-1 motion: 2500 burnt its ground pool white (3x the flashlight's full pool, and 900 still did as it swept past); the beam in the air and the glare do not use this")] public float lighthouseIntensity = 350f; public float lighthouseRange = 90f; public float lighthouseAngle = 14f;
            [Tooltip("Lighthouse sweep, deg/s (0 = still)")] public float lighthouseSweep = 9f;
            [Tooltip("Pass 2: the lighthouse beam meets the ground this far out, m (a moving pool on the snow)")] public float lighthouseHitM = 30f;
            [Tooltip("Lighthouse place from the camp, m (x right, z ahead of the start view), and its height")] public Vector3 lighthouseAt = new Vector3(-14f, 9f, 22f);
            [Tooltip("COLD-1 D: the lamp's glare, brightness (looking into the beam the cone's walls are edge-on and draw nothing)")] public float houseGlareGain = 1.6f;
            [Tooltip("COLD-1 D: glare size in the beam, m at the lamp (grows with distance like a halo)")] public float houseGlareSize = 2.4f;
            [Tooltip("COLD-1 D: glare seen from the side (out of the beam), share of full: the lamp as a small hot dot")] [Range(0f, 1f)] public float houseGlareSide = 0.06f;
            [Tooltip("COLD-1 motion: the glare's peak width, share of the beam's half angle (a bell on the angle from the axis: a clear peak as you walk across, not a flat top)")] public float houseGlareWidth = 0.7f;
            [Tooltip("COLD-1 (3): rays on the glare, strength (0 = none, 1 = full): uneven soft grey-white streaks, strongest at the glare's peak, a slight shimmer")] [Range(0f, 1f)] public float houseGlareRays = 0.5f;
            [Tooltip("COLD-1 (3): the rays' reach, as a share of the glare's size")] public float houseGlareRaysSize = 2.2f;
            [Header("Rim")]
            [Tooltip("Rim light on the body only (rendering layer 2) per unit of nearby light")] public float rimGain = 1.2f;
            public bool rim = true;
        }

        public LookTestSettings settings = new LookTestSettings();
        public static LookTest I { get; private set; }
        // COLD-1: the flashlight held in a hand (ColdMannequin's HandAim): its pose; null = the old shoulder lamp
        public static System.Func<Pose?> HandLamp;
        public bool On { get; private set; }
        // the flashlight and the bounce start off inside the look (J, K): the bounce leaks through walls (Lead 12-12)
        public bool Flashlight = false, Lighthouse = true, BounceOn = false;
        [System.NonSerialized] public bool KeysNeedAlt;
        // NIGHT-LOOK (Lead 12-13, the director: Night1 must ship the approved night, step C dial 0.513): in a NightScene the look
        // turns itself on while the clock is dark and off by day (this grade has no day). Alt+L takes it back to the hand switch.
        [System.NonSerialized] public bool AutoNight;
        // the share of the night grade over the scene's own look: 1 below autoNightLight.x, 0 at .y (dusk and dawn blend, no step)
        public float Weight { get; private set; } = 1f;
        [Tooltip("Old daylight window (unused since NIGHT-BLEND-1: the dusk and dawn times below drive the night look)")] public Vector2 autoNightLight = new Vector2(0.30f, 0.40f);
        // NIGHT-BLEND-1 (director 12-14: the night came on too suddenly): one dusk value 0..1 from the clock, a smooth curve, and
        // everything the night look adds (the grade, the fires' longer lamps, halos, snow bounce, rim, lit streaks) follows it.
        // Game minutes on the 24 h face. Old: the whole blend between daylight 0.40 and 0.30 = about 18:28 to 18:34.
        [Tooltip("Dusk: the night look starts this many game minutes before 19:00 (x) and takes this many minutes to come in fully (y)")] public Vector2 duskBlendMin = new Vector2(86f, 60f);
        // Old dawn: the whole blend between daylight 0.30 and 0.40 = about 05:27 to 05:38; the mirror starts there and takes an hour.
        [Tooltip("Dawn: the night look starts to leave this many game minutes before 07:00 (x) and takes this many minutes to go (y); keep x >= y so it is gone by 07:00")] public Vector2 dawnBlendMin = new Vector2(90f, 60f);
        public static float NightShare(DayClockSettings c, float t, Vector2 dusk, Vector2 dawn)
        {
            // a face minute is day/720 of clock time by day and night/720 by night (both halves show 12 hours)
            float day = DayClock.DayS(c), cyc = DayClock.CycleS(c), gm = day / 720f, gn = DayClock.NightS(c) / 720f; t = Mathf.Repeat(t, cyc);
            float d0 = day - dusk.x * gm, d1 = d0 + Mathf.Max(1f, dusk.y) * gm;      // rises over [d0, d1]
            float a0 = cyc - dawn.x * gn, a1 = a0 + Mathf.Max(1f, dawn.y) * gn;      // falls over [a0, a1] (past dawn only if y > x: t wraps)
            float up = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(d0, d1, t));
            float tw = t < d0 ? t + cyc : t;                                          // the dawn fall measured on from the dusk
            float down = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a0, a1, tw));
            return Mathf.Clamp01(Mathf.Min(up, down));
        }
        // pass 2 parts, each its own switch for the cost table: lit flakes (else the pass-1 streaks), lit smoke, the fires' longer lamps
        public bool LitFlakes = true, LitSmoke = true, BigLamps = true;
        // FREE-DAY-1 (Lead 12-17): 0..1, how far into the night blizzard (NightScene sets it as the wind rises; 0 = the plain night look)
        public static float BlizzardShare;
        [System.NonSerialized] public float HouseYaw = float.NaN; // the gate's hand on the lighthouse (NaN = it sweeps)
        public int Bounces => bounces.Count;

        OneRig one; Volume volume; VolumeProfile profile;
        ParticleSystem streaks; ParticleSystem.EmissionModule streakEm; ParticleSystem.VelocityOverLifetimeModule streakVel; Material streakMat, flakeMat; Texture2D dot; ParticleSystemRenderer streakR;
        readonly Dictionary<ParticleSystemRenderer, Material> smokes = new Dictionary<ParticleSystemRenderer, Material>(); Material smokeMat; WoodFireRig wood;
        Light flash, spill, house, rim; Transform housePole; MeshRenderer flashBeam, houseBeam, houseGlare, houseRays; Material beamMatF, beamMatH, haloMat, raysMat; Mesh cone;
        readonly Dictionary<Light, MeshRenderer> halos = new Dictionary<Light, MeshRenderer>();
        readonly List<FakeBounce> bounces = new List<FakeBounce>();
        float scanAt; Renderer flakesR; static readonly int NearId = Shader.PropertyToID("_Near"), LenId = Shader.PropertyToID("_Len"), ColorId = Shader.PropertyToID("_Color"), WindId = Shader.PropertyToID("_Wind"), NoiseId = Shader.PropertyToID("_Noise"), ModeId = Shader.PropertyToID("_Mode"), RadiusId = Shader.PropertyToID("_Radius"), AxisId = Shader.PropertyToID("_Axis");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (SceneManager.GetActiveScene().name != "Survival_Fire2" || I) return;
            new GameObject("Look test (L)").AddComponent<LookTest>();
        }
        void Awake() { I = this; }
        void Start() { if (FindAnyObjectByType<NightScene>()) AutoNight = true; }
        void OnDestroy() { if (I == this) I = null; BlizzardShare = 0f; Set(false); if (profile) Destroy(profile); foreach (var o in new Object[] { streakMat, flakeMat, smokeMat, dot, beamMatF, beamMatH, haloMat, cone }) if (o) Destroy(o); }

        public void Set(bool on)
        {
            if (on == On) return; On = on; GE.Survival.WeatherLook.SnowIntensity.YieldToLookTest = on;
            if (on) Build();
            if (volume) volume.enabled = on;
            if (streaks) { if (on) streaks.Play(); else streaks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); }
            if (flakesR) flakesR.enabled = !on || !settings.hideFlakes;
            foreach (var b in bounces) if (b) b.enabled = on && BounceOn;
            foreach (var h in halos.Values) if (h) h.enabled = on;
            if (flash) flash.enabled = on && Flashlight; if (spill) spill.enabled = on && Flashlight; if (flashBeam) flashBeam.enabled = on && Flashlight;
            if (house) house.enabled = on && Lighthouse; if (houseBeam) houseBeam.enabled = on && Lighthouse; if (housePole) housePole.gameObject.SetActive(on && Lighthouse); if (houseGlare) houseGlare.enabled = on && Lighthouse; if (houseRays) houseRays.enabled = on && Lighthouse;
            if (rim) rim.enabled = on && settings.rim;
            if (!on) Smokes(false);
        }
        // the fires' smoke drawn with the lit-air material while on (put back when off)
        void Smokes(bool lit)
        {
            foreach (var kv in smokes) if (kv.Key) kv.Key.sharedMaterial = lit && smokeMat ? smokeMat : kv.Value;
        }

        void Update()
        {
            if (AutoNight)
            {
                if (!one) one = FindAnyObjectByType<OneRig>();
                float l = one && one.Clock != null ? Mathf.Clamp01(one.Clock.Light) : 0f;
                Weight = one && one.Clock != null ? NightShare(one.Clock.S, one.Clock.T, duskBlendMin, dawnBlendMin) : 1f - l;
                bool want = Weight > 0.001f; if (want != On) Set(want);
            }
            var k = Keyboard.current; if (k == null) return;
            // COLD-1 keys (Lead 12-13): plain keys, no Ctrl: the editor keeps Ctrl+letters in Play (Ctrl+O opened a scene, Ctrl+B builds)
            // NIGHT-1 play (Lead 12-13): KeysNeedAlt = the look test's L / J / K only with Alt held (L alone is the lean-to ghost)
            if (KeysNeedAlt && (!GE.Survival.Core.OldHud.Tests || !(k.leftAltKey.isPressed || k.rightAltKey.isPressed))) return; // over the one HUD they need F12 too
            if (k.lKey.wasPressedThisFrame) { AutoNight = false; Weight = 1f; Set(!On); }
            if (On && k.kKey.wasPressedThisFrame) { BounceOn = !BounceOn; foreach (var b in bounces) if (b) b.enabled = BounceOn; }
            if (On && k.jKey.wasPressedThisFrame) { Flashlight = !Flashlight; if (flash) flash.enabled = Flashlight; if (spill) spill.enabled = Flashlight; if (flashBeam) flashBeam.enabled = Flashlight; }
        }

        void Build()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!volume)
            {
                volume = gameObject.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 50f;
                profile = ScriptableObject.CreateInstance<VolumeProfile>(); volume.sharedProfile = profile;
                profile.Add<ShadowsMidtonesHighlights>(true); profile.Add<Bloom>(true);
            }
            if (!dot)
            {
                dot = new Texture2D(16, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { float d = new Vector2(x - 7.5f, y - 7.5f).magnitude / 7.5f; dot.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d * d))); }
                dot.Apply();
            }
            if (!streaks) MakeStreaks();
            var air = Shader.Find("GE/Survival/AirGlow");
            if (!haloMat && air) { haloMat = new Material(air) { name = "Halo (look test)" }; haloMat.SetFloat(ModeId, 0f); }
            if (!cone) cone = MakeCone(24);
            if (!flash) { flash = Spot("Flashlight (look test)"); flashBeam = Beam("Flashlight beam", out beamMatF); }
            if (!spill) spill = Spot("Flashlight spill (look test)");
            if (!house)
            {
                house = Spot("Lighthouse (look test)"); houseBeam = Beam("Lighthouse beam", out beamMatH);
                housePole = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; housePole.name = "Lighthouse pole (look test)"; Destroy(housePole.GetComponent<Collider>());
                housePole.SetParent(transform, false); PlaceHouse();
            }
            if (!houseGlare && haloMat)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Lighthouse glare (look test)"; Destroy(q.GetComponent<Collider>()); q.transform.SetParent(transform, false);
                houseGlare = q.GetComponent<MeshRenderer>(); NeverCulled(houseGlare); houseGlare.sharedMaterial = haloMat; houseGlare.shadowCastingMode = ShadowCastingMode.Off; houseGlare.receiveShadows = false;
            }
            var raysSh = Shader.Find("GE/Survival/GlareRays");
            if (!houseRays && raysSh)
            {
                raysMat = new Material(raysSh) { name = "Glare rays (look test)" };
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Lighthouse glare rays (look test)"; Destroy(q.GetComponent<Collider>()); q.transform.SetParent(transform, false);
                houseRays = q.GetComponent<MeshRenderer>(); NeverCulled(houseRays); houseRays.sharedMaterial = raysMat; houseRays.shadowCastingMode = ShadowCastingMode.Off; houseRays.receiveShadows = false;
            }
            if (!rim)
            {
                rim = new GameObject("Rim (look test)").AddComponent<Light>(); rim.transform.SetParent(transform, false);
                rim.type = LightType.Point; rim.shadows = LightShadows.None; rim.renderingLayerMask = 2;
            }
            var fl = GameObject.Find("Falling snow"); flakesR = fl ? fl.GetComponent<ParticleSystemRenderer>() : null;
            if (flash) AddBounce(flash); if (house) AddBounce(house);
            scanAt = 0f;
        }

        Light Spot(string name)
        {
            var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(transform, false);
            l.type = LightType.Spot; l.shadows = LightShadows.None; l.color = new Color(1f, 0.985f, 0.95f); return l;
        }
        // COLD-1 beam pop: Unity skips a renderer whose bounds lie past the view's far plane (~45 m), so a far lamp's cone or glare
        // vanished whole as the view turned; these few air-light pieces are always drawn (the shader keeps them inside the far plane
        // and fades them out by distance)
        // gates: a camera that makes its own depth texture and no post (URP), so the air light it draws is tested against its own view
        public static void OwnDepth(Camera c) { var ad = c.GetUniversalAdditionalCameraData(); ad.requiresDepthOption = CameraOverrideOption.On; ad.renderPostProcessing = false; }
        static void NeverCulled(Renderer r) { r.localBounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); }
        MeshRenderer Beam(string name, out Material m)
        {
            var g = new GameObject(name); g.transform.SetParent(transform, false);
            g.AddComponent<MeshFilter>().sharedMesh = cone; var r = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; NeverCulled(r);
            m = new Material(Shader.Find("GE/Survival/AirGlow")) { name = name }; m.SetFloat(ModeId, 1f); r.sharedMaterial = m; return r;
        }
        // NIGHT-1: a scene puts the lighthouse at a world spot (on the ground there) instead of the camp-relative default
        [System.NonSerialized] public bool HouseAtSet; [System.NonSerialized] public Vector3 HouseAt;
        public void PlaceHouseAt(Vector3 at) { HouseAtSet = true; HouseAt = at; if (housePole) PlaceHouse(); }
        void PlaceHouse()
        {
            var v = one ? one.Valley : null; if (v == null || !v.Player) return;
            if (HouseAtSet)
            {
                var w = HouseAt; w.y = v.Ground.SurfaceHeight(w.x, w.z);
                housePole.position = w + Vector3.up * settings.lighthouseAt.y * 0.5f; housePole.localScale = new Vector3(0.35f, settings.lighthouseAt.y * 0.5f, 0.35f);
                house.transform.position = w + Vector3.up * (settings.lighthouseAt.y + 0.3f); return;
            }
            var p = v.Player.transform; var f = p.forward; f.y = 0f; f.Normalize(); var right = new Vector3(f.z, 0f, -f.x);
            var at = p.position + right * settings.lighthouseAt.x + f * settings.lighthouseAt.z; at.y = v.Ground.SurfaceHeight(at.x, at.z);
            housePole.position = at + Vector3.up * settings.lighthouseAt.y * 0.5f; housePole.localScale = new Vector3(0.35f, settings.lighthouseAt.y * 0.5f, 0.35f);
            house.transform.position = at + Vector3.up * (settings.lighthouseAt.y + 0.3f);
        }

        void MakeStreaks()
        {
            // SNOW-STREAKS (12-13): the streaks are the shared SnowStreaks system (the snow ladder draws the same one)
            var ss = GE.Survival.WeatherLook.SnowStreaks.Make(transform, "Wind streaks (look test)", 30000, new Vector2(1.3f, 2.0f), settings.streakSize, settings.streakAlpha, new Vector3(34f, 14f, 34f), settings.streakStretch, settings.flakeMaxScreen, dot);
            streaks = ss.Ps; streakEm = streaks.emission; streakVel = streaks.velocityOverLifetime; streakR = ss.R; streakMat = ss.Plain; flakeMat = ss.Lit;
            if (flakeMat) flakeMat.name = "Lit flakes (look test)";
            var la = Shader.Find("GE/Survival/LitAir");
            if (la)
            {
                smokeMat = new Material(la) { name = "Lit smoke (look test)", renderQueue = (int)RenderQueue.Transparent };
                smokeMat.SetFloat("_Mode", 1f); smokeMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); smokeMat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); smokeMat.SetFloat("_Forward", 1.5f);
            }
        }

        static Mesh MakeCone(int n)
        {
            // an open cone from the apex (0,0,0) to a ring of radius 1 at z = 1; uv.y = 0 at the apex .. 1 at the end
            var m = new Mesh { name = "Beam cone" }; var v = new List<Vector3>(); var nr = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int i = 0; i <= n; i++)
            {
                float a = i * Mathf.PI * 2f / n; var ring = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 1f); var nm = new Vector3(Mathf.Cos(a), Mathf.Sin(a), -1f).normalized;
                v.Add(Vector3.zero); nr.Add(nm); uv.Add(new Vector2(i / (float)n, 0f));
                v.Add(ring); nr.Add(nm); uv.Add(new Vector2(i / (float)n, 1f));
            }
            for (int i = 0; i < n; i++) { int a = i * 2; t.Add(a); t.Add(a + 1); t.Add(a + 3); t.Add(a); t.Add(a + 3); t.Add(a + 2); }
            m.SetVertices(v); m.SetNormals(nr); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.bounds = new Bounds(new Vector3(0f, 0f, 0.5f), new Vector3(2f, 2f, 1f)); return m;
        }

        void AddBounce(Light l)
        {
            var b = l.GetComponent<FakeBounce>(); if (!b) { b = l.gameObject.AddComponent<FakeBounce>(); bounces.Add(b); }
            b.share = settings.bounceShare; b.rangeMul = settings.bounceRange; b.enabled = On && BounceOn;
        }

        // the H help line for the look keys (and the frost softness key in Cold1), under the wood rig's own help
        public const string LookHelp = "L look test     J flashlight     K bounce";
        WoodFireRig helpRig; bool helpWas;
        void HelpLine()
        {
            if (!helpRig) helpRig = FindAnyObjectByType<WoodFireRig>(); if (!helpRig) return;
            // merge 12-13: through the rig's extra-help registry (the axe's line shows too); checked when the full help opens
            bool full = helpRig.FullHelp; if (full == helpWas) return; helpWas = full; if (!full) return;
            string cold = FindAnyObjectByType<ColdBody>() ? "     O frost softness" : "";
            helpRig.SetExtraHelp("look", (KeysNeedAlt ? "Alt+L look test     Alt+J flashlight     Alt+K bounce" : LookHelp) + cold);
        }
        static readonly int AirFarId = Shader.PropertyToID("_GE_AirFar"), AirFadeId = Shader.PropertyToID("_GE_AirFade");
        void LateUpdate()
        {
            HelpLine(); Shader.SetGlobalFloat(AirFarId, settings.airFarM); Shader.SetGlobalFloat(AirFadeId, settings.airFadeM);
            if (!On) return;
            if (!one) one = FindAnyObjectByType<OneRig>(); var v = one ? one.Valley : null; if (v == null || !v.Ready) return;
            var s = settings; var cam = v.Camera ? v.Camera.Cam : null; var snow = one.Snow;
            FakeBounce.GroundY = (x, z) => v.Ground.SurfaceHeight(x, z);
            // 1: the night grade (NIGHT-LOOK: at Weight < 1, dusk/dawn, blended over the scene's own look written this frame)
            float W = Mathf.Clamp01(Weight);
            var fog0 = RenderSettings.fogColor; var amb0 = RenderSettings.ambientLight; var mode0 = RenderSettings.fogMode;
            float st0 = RenderSettings.fogStartDistance, en0 = RenderSettings.fogEndDistance, far0 = cam ? cam.farClipPlane : s.farClip;
            // the fog: exp2 always, its density set so the sight at 20 m matches the scene's linear fog at W 0 and the approved at W 1
            float tLin = Mathf.Clamp01((en0 - 20f) / Mathf.Max(0.01f, en0 - st0)); // the scene rigs write linear start/end every frame
            float B = Mathf.Clamp01(BlizzardShare), dens = Mathf.Lerp(s.fogDensity, s.blizFogDensity, B); // FREE-DAY-1: the night blizzard closes the fog in
            float tApp = Mathf.Exp(-Mathf.Pow(dens * 20f, 2f)), t20 = Mathf.Clamp(Mathf.Lerp(tLin, tApp, W), 0.005f, 0.999f);
            // NIGHT-BLEND-1: the fog KIND changed at once when the look came on (the scene's linear fog -> exp2 matched only at 20 m:
            // the far land showed up again for a moment). Now it stays linear through the blend, its start and end moving to the
            // approved fog's equivalent (the same 95% and 50% points: the fire's surroundings read the same), and turns exp2 only at the full night, where the two read the same.
            RenderSettings.fog = true;
            if (W >= 0.999f) { RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = dens; }
            else
            {
                float dn = Mathf.Max(0.001f, dens), linSt = Mathf.Sqrt(-Mathf.Log(0.95f)) / dn, half = Mathf.Sqrt(Mathf.Log(2f)) / dn, linEn = 2f * half - linSt;
                RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = Mathf.Lerp(st0, linSt, W); RenderSettings.fogEndDistance = Mathf.Lerp(en0, linEn, W);
                RenderSettings.fogDensity = Mathf.Sqrt(-Mathf.Log(t20)) / 20f;
            }
            // night scales the sRGB colours by k and the moon's (linear) intensity by k^2.2: every unlit pixel scales by about k
            float k = Mathf.Clamp(s.night, 0.05f, 1f); var airK = new Color(s.air.r * k, s.air.g * k, s.air.b * k, 1f);
            airK *= Mathf.Lerp(1f, s.blizFogLift, B); airK.a = 1f;
            var air = Color.Lerp(fog0, airK, W); air.a = 1f;
            RenderSettings.fogColor = air; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.Lerp(amb0, new Color(s.ambient.r * k, s.ambient.g * k, s.ambient.b * k, 1f), W);
            if (cam) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = air; cam.farClipPlane = Mathf.Lerp(Mathf.Max(s.farClip, far0), s.farClip, W); }
            var sun = RenderSettings.sun; if (!sun) { var look = one.HostObject.GetComponentInChildren<SurvivalLook>(); sun = look ? look.Sun : null; }
            if (sun) { sun.color = Color.Lerp(sun.color, s.moon, W); sun.intensity = Mathf.Lerp(sun.intensity, s.moonIntensity * Mathf.Pow(k, 2.2f), W); }
            if (volume) volume.weight = W;
            // the streaks hand over mid band: the scene's snow until W 0.5, the approved Cold1 streaks after
            GE.Survival.WeatherLook.SnowIntensity.YieldToLookTest = W >= 0.999f; GE.Survival.WeatherLook.SnowIntensity.YieldShare = W; // the scene's snow thins as the night streaks thicken
            if (profile.TryGet<ShadowsMidtonesHighlights>(out var smh)) { smh.shadows.Override(s.shadowsTint); smh.midtones.Override(s.midtonesTint); }
            if (profile.TryGet<Bloom>(out var bl)) bl.intensity.Override(s.bloom);
            // 2: wind streaks, from the scene's wind
            float windMs = snow && snow.Weather != null ? snow.Weather.WindMs : 0f; Vector2 tw = snow ? snow.WindToward : Vector2.right;
            var wind3 = new Vector3(tw.x, 0f, tw.y) * windMs;
            if (streaks && cam)
            {
                // the box round the camera (from 5.5 m under the eye to 8.5 m over it), set back upwind by the distance a streak
                // drifts in half its life, so the view volume is full near, mid and low (the scene's flakes start 8 m up: a band at the top)
                streaks.transform.position = cam.transform.position + Vector3.up * 1.5f - wind3 * 0.8f;
                streakEm.rateOverTime = (1f - Mathf.Clamp01(StreakHush)) * W * s.streakRate * Mathf.Lerp(s.calmShare, 1f, Mathf.Clamp01(windMs / 15f)) * Mathf.Lerp(1f, s.blizStreakMul, B);
                streakVel.x = new ParticleSystem.MinMaxCurve(wind3.x * 0.85f - 0.6f, wind3.x * 1.15f + 0.6f); streakVel.z = new ParticleSystem.MinMaxCurve(wind3.z * 0.85f - 0.6f, wind3.z * 1.15f + 0.6f);
                streakVel.y = new ParticleSystem.MinMaxCurve(-1.6f, windMs > 4f ? 0.4f : -0.7f);
                var want = LitFlakes && flakeMat ? flakeMat : streakMat;
                if (streakR && streakR.sharedMaterial != want) streakR.sharedMaterial = want;
                if (flakeMat) { flakeMat.SetFloat("_Gain", s.flakeGain); flakeMat.SetFloat("_Forward", s.flakeForward); flakeMat.SetFloat("_Colour", s.flakeColour); }
                if (streakR) streakR.maxParticleSize = s.flakeMaxScreen * Mathf.Lerp(1f, s.blizSizeMul, B);
            }
            if (flakesR) flakesR.enabled = !s.hideFlakes;
            Shader.SetGlobalVector(WindId, new Vector4(wind3.x, 0f, wind3.z, s.airNoise));
            // 3+4: the fires' lights get a bounce and a halo (fire views make and drop their lights as fires come and go)
            if (Time.unscaledTime >= scanAt) { scanAt = Time.unscaledTime + 0.5f; Scan(); }
            var pl = v.Player ? v.Player.transform : null;
            heldOut = pl && cam ? pl.position + cam.transform.right * (s.torchOut.x * CamSide(pl, cam)) + Vector3.up * s.torchOut.y + pl.forward * s.torchOut.z : (Vector3?)null;
            if (BigLamps) Lamps();
            foreach (var kv in halos) Halo(kv.Key, kv.Value, cam);
            if (smokeMat) { smokeMat.SetFloat("_Gain", s.smokeGain); smokeMat.SetFloat("_Lift", s.smokeLift); smokeMat.SetColor("_Tint", s.smokeTint); }
            Smokes(LitSmoke && W >= 0.5f);
            // the test spotlights
            var p = v.Player ? v.Player.transform : null;
            if (flash && p && cam)
            {
                flash.enabled = Flashlight; flashBeam.enabled = Flashlight; if (spill) spill.enabled = Flashlight;
                flash.intensity = s.flashIntensity; flash.range = s.flashRange; flash.spotAngle = s.flashAngle; flash.innerSpotAngle = s.flashAngle * s.flashInner;
                // pass 3: at the shoulder on the camera's side (the body hid the pool), pointed a little more down
                float side = CamSide(p, cam); var right = cam.transform.right; flash.transform.position = p.position + Vector3.up * 1.45f + right * (0.42f * side) + p.forward * s.flashForward;
                var hand = HandLamp?.Invoke();
                // COLD-1 fix: pointed from the shoulder at what the crosshair is on, so it follows the aim up and down as well as the heading.
                // COLD-1 motion: looking level or up (no ground within flashFarM) it lands flashFarM out along the heading (far and thin),
                // looking down it comes near; turned flashYaw toward the camera's side so the pool sits beside the body, not behind it
                var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); var head = ray.direction; head.y = 0f; head = head.sqrMagnitude > 1e-4f ? head.normalized : p.forward;
                var aimAt = flash.transform.position + head * s.flashFarM; aimAt.y = p.position.y;
                if (FakeBounce.Hit(ray.origin, ray.direction, 80f, out var aimHit) && Vector3.Distance(flash.transform.position, aimHit) < s.flashFarM) aimAt = aimHit;
                var aimDir = aimAt - flash.transform.position; if (aimDir.sqrMagnitude < 0.25f) aimDir = ray.direction;
                flash.transform.rotation = Quaternion.AngleAxis(s.flashYaw * side, Vector3.up) * Quaternion.LookRotation(aimDir.normalized) * Quaternion.Euler(settings.flashDown, 0f, 0f);
                if (hand is Pose hp) { flash.transform.SetPositionAndRotation(hp.position, hp.rotation); flash.transform.rotation = Quaternion.AngleAxis(s.handCarryDown, flash.transform.right) * flash.transform.rotation; } // COLD-1: from the hand, along its aim, carried a little low
                // the light on the snow falls with distance squared: a pool at the feet was many times one at 9 m (blown white). COLD-1 motion:
                // the nearest thing anywhere in the cone, out to its edge (a hump, a wall, the snow under a low aim) sets it, so nothing burns white
                float pd = s.flashRange; var fT = flash.transform; float off = Mathf.Tan(s.flashAngle * 0.48f * Mathf.Deg2Rad);
                foreach (var d in new[] { fT.forward, (fT.forward + fT.right * off).normalized, (fT.forward - fT.right * off).normalized, (fT.forward + fT.up * off).normalized, (fT.forward - fT.up * off).normalized })
                    if (FakeBounce.Hit(fT.position, d, s.flashRange, out var poolAt)) pd = Mathf.Min(pd, Vector3.Distance(fT.position, poolAt));
                float full = Mathf.Max(0.5f, s.flashFullM), near = Mathf.Clamp(pd * pd / (full * full), s.flashNearMin, 1f);
                if (s.flashCapByLight) near = Mathf.Clamp(s.flashCapE * CapByLight(fT, s.flashAngle, s.flashInner, s.flashRange) / Mathf.Max(1f, s.flashIntensity), s.flashNearMin, 1f);
                CapNow = near;
                flash.intensity = s.flashIntensity * near;
                if (spill)
                {
                    spill.transform.SetPositionAndRotation(fT.position, fT.rotation); spill.range = s.flashSpillRange; spill.spotAngle = s.flashSpillAngle; spill.innerSpotAngle = s.flashSpillAngle * 0.3f;
                    // COLD-1 torch fix 2: the spill reaches the feet, capped by its own light that lands (its brightest spot = flashSpill),
                    // not by the main pool's cap (aiming level that left the snow from the feet to 4 m black)
                    spill.intensity = s.flashSpill * CapByLight(spill.transform, s.flashSpillAngle, 0.3f, s.flashSpillRange);
                }
                BeamOn(flash, flashBeam, beamMatF, cam);
            }
            if (house) { house.enabled = Lighthouse; houseBeam.enabled = Lighthouse; housePole.gameObject.SetActive(Lighthouse); }
            if (house && Lighthouse)
            {
                house.intensity = s.lighthouseIntensity; house.range = s.lighthouseRange; house.spotAngle = s.lighthouseAngle; house.innerSpotAngle = s.lighthouseAngle * 0.5f;
                // pass 2: tipped down so the beam meets the snow lighthouseHitM out: a pool that sweeps over the ground
                float tip = Mathf.Atan2(s.lighthouseAt.y + 0.3f, Mathf.Max(1f, s.lighthouseHitM)) * Mathf.Rad2Deg;
                house.transform.rotation = Quaternion.Euler(tip, float.IsNaN(HouseYaw) ? Time.time * s.lighthouseSweep : HouseYaw, 0f);
                BeamOn(house, houseBeam, beamMatH, cam);
            }
            Glare(house && Lighthouse ? house : null, cam, p);
            foreach (var b in bounces) if (b) { b.share = s.bounceShare * W; b.rangeMul = s.bounceRange; }
            // 5: a rim on the body: a light behind the player (from the camera), on rendering layer 2 only (the body's renderers)
            if (rim && p && cam)
            {
                rim.enabled = s.rim; if (s.rim) { Rim(p, cam); rim.intensity *= Mathf.Clamp01(Weight); }
            }
        }

        public string Report(Camera cam)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var kv in halos) { var l = kv.Key; if (!l) continue; float d = cam ? Vector3.Distance(cam.transform.position, l.transform.position) : 0f; sb.Append($"halo: light {(l.isActiveAndEnabled && l.enabled ? "on" : "off")} {l.intensity:0.00} range {l.range:0.0} m at {d:0.0} m, quad {(kv.Value && kv.Value.enabled ? "on" : "off")} {(kv.Value ? kv.Value.transform.localScale.x : 0f):0.0} m; "); }
            foreach (var b in bounces) if (b && b.Bounce) sb.Append($"bounce of {b.name}: {(b.Bounce.enabled ? "on" : "off")} {b.Bounce.intensity:0.00} range {b.Bounce.range:0.0}; ");
            if (rim) sb.Append($"rim {rim.intensity:0.00}; far clip {(cam ? cam.farClipPlane : 0f):0}");
            return sb.ToString();
        }

        void Scan()
        {
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.name != "Firelight" || halos.ContainsKey(l)) continue;
                AddBounce(l);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Halo (look test)"; Destroy(q.GetComponent<Collider>()); q.transform.SetParent(transform, false);
                var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = haloMat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; halos[l] = r;
                var fv = l.transform.parent;
                if (fv) foreach (var pr in fv.GetComponentsInChildren<ParticleSystemRenderer>(true)) if (pr.name == "Smoke" && !smokes.ContainsKey(pr))
                {
                    smokes[pr] = pr.sharedMaterial; if (smokeMat && pr.sharedMaterial && pr.sharedMaterial.mainTexture) smokeMat.SetTexture("_MainTex", pr.sharedMaterial.mainTexture);
                }
            }
            var gone = new List<ParticleSystemRenderer>(); foreach (var kv in smokes) if (!kv.Key) gone.Add(kv.Key); foreach (var g in gone) smokes.Remove(g);
            var dead = new List<Light>(); foreach (var kv in halos) if (!kv.Key) { dead.Add(kv.Key); if (kv.Value) Destroy(kv.Value.gameObject); }
            foreach (var d in dead) halos.Remove(d);
            bounces.RemoveAll(b => !b);
            var v = one.Valley; if (v != null && v.Player) foreach (var r in v.Player.GetComponentsInChildren<Renderer>()) r.renderingLayerMask |= 2u;
        }

        static readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        void Halo(Light l, MeshRenderer r, Camera cam)
        {
            if (!l || !r || !cam) return;
            bool lit = l.enabled && l.isActiveAndEnabled && l.intensity > 0.01f; r.enabled = lit; if (!lit) return;
            float dist = Vector3.Distance(cam.transform.position, l.transform.position);
            // sized by the light's strength (a fire's lamp is kept short)
            float size = (0.6f + 0.5f * Mathf.Pow(l.intensity, 0.3f)) * settings.haloSize * (1f + dist / Mathf.Max(1f, settings.haloSpread)); var t = r.transform;
            t.position = l.transform.position + Vector3.up * (TorchTip.InHand(l) ? 0f : 0.25f); t.rotation = Quaternion.LookRotation(t.position - cam.transform.position); t.localScale = Vector3.one * size;
            // softer up close, where the flame itself is seen. (12-12 pass 2: this line used to sit after a comment and never ran:
            // the halo drew with its material's colour and radius, not the light's)
            mpb.Clear(); mpb.SetColor(ColorId, l.color * Mathf.Pow(l.intensity, 0.6f) * settings.haloGain * Mathf.Clamp01(Weight) * Mathf.Lerp(0.4f, 1f, Mathf.Clamp01(dist / 20f)));
            mpb.SetFloat(RadiusId, size); r.SetPropertyBlock(mpb);
        }

        // pass 2: each fire's lamp reaches by its output (the scene keeps it to the pile): fireRangeK x sqrt(kW) and lifted with the
        // flame, after the fire view has set it this frame (this runs later). The torch is a fire too (a held group).
        Vector3? heldOut;
        void Lamps()
        {
            if (!wood) wood = FindAnyObjectByType<WoodFireRig>(); if (!wood || wood.W == null) return;
            var s = settings;
            foreach (var l in halos.Keys)
            {
                if (!l || !l.enabled) continue;
                WoodGroup best = null; float bd = 2.5f; var at = l.transform.parent ? l.transform.parent.position : l.transform.position;
                foreach (var g in wood.W.Groups) { if (g.Kw <= 0f) continue; float d = Vector3.Distance(new Vector3(g.At.x, 0f, g.At.z), new Vector3(at.x, 0f, at.z)); if (d < bd) { bd = d; best = g; } }
                if (best == null) continue;
                float rk = Mathf.Sqrt(best.Kw), flick = 1f + 0.12f * (Mathf.PerlinNoise(Time.time * 5f, (l.transform.position.x + l.transform.position.z) * 0.37f) - 0.5f) * 2f;
                float range = s.fireRangeK * rk, inten = s.fireIntensityK * Mathf.Pow(Mathf.Min(best.Kw, 150f), s.fireIntensityPow);
                if (best.Held) { range = Mathf.Max(range, s.torchMin.y); inten = Mathf.Max(inten, s.torchMin.x); }
                // NIGHT-BLEND-1: the longer reach and the stronger glow grow with the dark, not at once
                float wN = Mathf.Clamp01(Weight);
                l.range = Mathf.Lerp(l.range, Mathf.Max(l.range, range), wN);
                l.intensity = Mathf.Lerp(l.intensity, Mathf.Max(l.intensity, inten * flick), wN);
                var lp = l.transform.localPosition; lp.y = Mathf.Max(lp.y, s.fireLampUp * best.FlameM, best.Held ? 0f : s.fireLampMinUp); l.transform.localPosition = lp;
                // pass 3: the torch's light held out from the body, forward and on the camera's side (the body hid the ground it lit);
                // only the light moves, the burning stick stays where the hands hold it
                // FIRE-LIGHT-FIX-1: in the torch's own flame (fire.torch_light_at_tip); off: held out as it was
                if (!TorchTip.Place(l) && best.Held && heldOut.HasValue) l.transform.position = heldOut.Value;
            }
        }
        public Light TorchLamp(Vector3 near, float within = 2.5f)
        {
            Light best = null; float bd = within; foreach (var l in halos.Keys) { if (!l) continue; float d = Vector3.Distance(l.transform.position, near); if (d < bd) { bd = d; best = l; } } return best;
        }
        public IEnumerable<Light> FireLamps => halos.Keys;
        public Light FlashLight => flash; public Light HouseLight => house;
        // the side of the body the camera sits on (+1 right, -1 left), seen along the camera
        static float CamSide(Transform p, Camera cam) { float d = Vector3.Dot(cam.transform.position - p.position, cam.transform.right); return Mathf.Abs(d) < 0.05f ? 1f : Mathf.Sign(d); }
        // the gate's small measuring camera renders with the look's grade (URP camera data lives in this assembly)
        public static void PostOn(Camera c) { var ad = c.GetComponent<UniversalAdditionalCameraData>() ?? c.gameObject.AddComponent<UniversalAdditionalCameraData>(); ad.renderPostProcessing = true; ad.antialiasing = AntialiasingMode.None; }

        // COLD-1 torch fix: 1 / the most light any surface in the cone gets (cos of the angle it is hit at / distance squared, times the
        // cone's falloff at that ray), so the torch is dimmed only as much as its brightest spot needs: a grazing hit on flat snow
        // gets a small share of the light that a wall square to the beam at the same distance would
        [System.NonSerialized] public float CapNow = 1f;
        static float CapByLight(Transform fT, float angle, float inner, float range)
        {
            float half = angle * 0.5f, inHalf = angle * inner * 0.5f, worst = 1e-6f;
            for (int ring = 0; ring < 4; ring++)
            {
                float a = ring == 0 ? 0f : Mathf.Lerp(inHalf * 0.5f, half * 0.95f, (ring - 1) / 2f);
                float fall = Mathf.Clamp01(Mathf.InverseLerp(Mathf.Cos(half * Mathf.Deg2Rad), Mathf.Cos(inHalf * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad))); fall *= fall;
                for (int k = 0; k < (ring == 0 ? 1 : 8); k++)
                {
                    var d = Quaternion.AngleAxis(k * 45f, fT.forward) * (Quaternion.AngleAxis(a, fT.right) * fT.forward);
                    if (!FakeBounce.Hit(fT.position, d, range, out var hit)) continue;
                    float dist = Mathf.Max(0.3f, Vector3.Distance(fT.position, hit)); var n = Vector3.up;
                    if (FakeBounce.GroundY != null) { float e = 0.5f, hx = FakeBounce.GroundY(hit.x + e, hit.z) - FakeBounce.GroundY(hit.x - e, hit.z), hz = FakeBounce.GroundY(hit.x, hit.z + e) - FakeBounce.GroundY(hit.x, hit.z - e); n = new Vector3(-hx, 2f * e, -hz).normalized; }
                    worst = Mathf.Max(worst, fall * Mathf.Max(0.05f, Vector3.Dot(-d, n)) / (dist * dist));
                }
            }
            return 1f / worst;
        }

        void BeamOn(Light l, MeshRenderer beam, Material m, Camera cam)
        {
            float len = l.range; var o = l.transform.position; var f = l.transform.forward;
            if (FakeBounce.Hit(o, f, l.range, out var hit)) len = Vector3.Distance(o, hit);
            float r = Mathf.Tan(l.spotAngle * 0.5f * Mathf.Deg2Rad) * len;
            beam.transform.SetPositionAndRotation(o, l.transform.rotation); beam.transform.localScale = new Vector3(r, r, Mathf.Max(0.1f, len));
            m.SetColor(ColorId, l.color * settings.beamGain * Mathf.Pow(Mathf.Min(l.intensity, 200f), 0.35f)); m.SetFloat(RadiusId, 1.5f); m.SetVector(AxisId, l.transform.forward);
            m.SetFloat(NearId, l == flash ? settings.flashBeamNear : 0f); m.SetFloat(LenId, Mathf.Max(0.1f, len));
        }

        // COLD-1 D: the lighthouse lamp's glare. Inside the beam the cone's walls are edge-on and draw nothing, so the lamp itself
        // flares: a halo quad at the lamp, big and bright when the eye is in the beam, a small hot dot from the side, hidden by walls.
        [System.NonSerialized] public float GlareK;
        void Glare(Light l, Camera cam, Transform body)
        {
            GlareK = 0f; if (houseRays) houseRays.enabled = false; if (!houseGlare) return;
            if (!l || !cam || !l.enabled) { houseGlare.enabled = false; return; }
            var s = settings; var o = l.transform.position; var e = cam.transform.position; var toEye = e - o; float dist = toEye.magnitude;
            float half = l.spotAngle * 0.5f * Mathf.Deg2Rad, cosA = Vector3.Dot(l.transform.forward, toEye / Mathf.Max(0.01f, dist));
            // COLD-1 motion: a bell on the angle from the beam's axis (it sat at the full cap for 2.6 s across the beam): a clear peak
            // as you walk across, the same in and out; the side floor stays as the small hot dot
            float ang = Mathf.Acos(Mathf.Clamp(cosA, -1f, 1f)), w = Mathf.Max(1e-3f, half * s.houseGlareWidth);
            float inBeam = Mathf.Exp(-(ang / w) * (ang / w));
            float k = Mathf.Lerp(s.houseGlareSide, 1f, inBeam);
            // a wall (or the ground) between the lamp and the eye hides it; the body itself does not
            var hits = Physics.RaycastAll(o + toEye / Mathf.Max(0.01f, dist) * 0.4f, toEye, Mathf.Max(0f, dist - 0.6f), ~0, QueryTriggerInteraction.Ignore);
            foreach (var h in hits) if (!body || !h.transform.IsChildOf(body)) { k = 0f; break; }
            GlareK = k; houseGlare.enabled = k > 0.001f; if (k <= 0.001f) return;
            float size = s.houseGlareSize * Mathf.Lerp(0.35f, 1f, inBeam) * (1f + dist / Mathf.Max(1f, s.haloSpread));
            var t = houseGlare.transform; t.position = o; t.rotation = Quaternion.LookRotation(o - e); t.localScale = Vector3.one * size;
            mpb.Clear(); mpb.SetColor(ColorId, l.color * s.houseGlareGain * k); mpb.SetFloat(RadiusId, Mathf.Min(size, dist * 0.5f)); houseGlare.SetPropertyBlock(mpb);
            // COLD-1 (3): the rays ride on the glare, grey-white, strongest at its peak (k), drawn only in the beam's bell
            float rk = s.houseGlareRays * Mathf.Clamp01((k - s.houseGlareSide) / Mathf.Max(1e-3f, 1f - s.houseGlareSide));
            if (houseRays && rk > 0.001f)
            {
                houseRays.enabled = true; var rt = houseRays.transform; rt.position = o; rt.rotation = t.rotation; rt.localScale = Vector3.one * size * s.houseGlareRaysSize;
                var grey = Color.Lerp(l.color, Color.white, 0.7f); grey = Color.Lerp(grey, new Color(0.8f, 0.82f, 0.85f), 0.3f);
                mpb.Clear(); mpb.SetColor(ColorId, grey * s.houseGlareGain * rk); mpb.SetFloat(RadiusId, Mathf.Min(size, dist * 0.5f)); houseRays.SetPropertyBlock(mpb);
            }
        }

        void Rim(Transform p, Camera cam)
        {
            var chest = p.position + Vector3.up * 1.2f; float sum = 0f; Color col = Color.black;
            foreach (var kv in halos) { var l = kv.Key; if (!l || !l.enabled || l.intensity <= 0f) continue; float d2 = (l.transform.position - chest).sqrMagnitude; float w = l.intensity / (1f + d2); sum += w; col += l.color * w; }
            if (flash && flash.enabled) { sum += 0.15f; col += flash.color * 0.15f; }
            col = sum > 1e-4f ? col / sum : Color.white;
            var back = chest - cam.transform.position; back.y = 0f; back = back.sqrMagnitude > 1e-4f ? back.normalized : p.forward;
            rim.transform.position = chest + back * 1.1f + Vector3.up * 0.5f; rim.range = 2.6f;
            rim.color = Color.Lerp(col, new Color(0.85f, 0.9f, 1f), 0.4f); rim.intensity = settings.rimGain * Mathf.Min(sum, 6f) * (BounceOn ? 1f : 0f);
        }
    }
}
