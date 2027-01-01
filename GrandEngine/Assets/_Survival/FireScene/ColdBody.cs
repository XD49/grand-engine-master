using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.FireScene
{
    // COLD-1 (director 12-12): the player's hidden warmth (Fire/Cold.cs) and how it shows, with NO gauge, bar or number:
    //   the screen: frost grows in from the edges by stage (never over the crosshair) and the colour drains;
    //   the grey capsule: it shakes when shivering, walks slower and stumbles when freezing, crawls when collapsed; breath puffs.
    //   shivering sways the aim a little (Cold.aimSway turns it off).
    //   warming up: the colour comes back at once, the frost melts back over some seconds, the legs come back last.
    //   at 0: PLACEHOLDER death until the director rules: collapse, fade out, carried wood dropped where you fell, wake at the camp
    //   fire with warmth 30.
    // Only in Survival_Cold1 (the scene adds it); Fire2 and One are untouched.
    public sealed class ColdBody : MonoBehaviour
    {
        public ColdSettings Cold = new ColdSettings();
        [Range(0f, 100f)] public float Warmth = 100f;
        [Tooltip("NIGHT-1: health under the warmth (only with Cold.healthOn)")] [Range(0f, 100f)] public float Health = 100f;
        public float HeatNow { get; private set; }
        public float RateNow { get; private set; }
        public float HealthRateNow { get; private set; }
        // NIGHT-1: the scene says where the placeholder death wakes you (default: the camp fire) and hears the wake
        [System.NonSerialized] public System.Func<Vector3> WakeCamp; [System.NonSerialized] public System.Action Woke;
        // NIGHT1-FIX-2 (3): where you wake (a place and a heading); unset = beside the camp, as before
        [System.NonSerialized] public System.Func<(Vector3 at, float yaw)> WakeAt;
        public bool Hurt => Cold.healthOn && Health < 99.5f;
        [Tooltip("The gate holds the warmth still for the stills")] [System.NonSerialized] public bool Hold;
        public ColdStage Stage { get; private set; }
        public float FeltNow { get; private set; }
        public float EffNow { get; private set; }
        public string Doing { get; private set; } = "";
        public bool Running { get; private set; } // HARD-1: over Cold.runMs
        public float FrostShown { get; private set; } = 100f;
        public float LegsShown { get; private set; } = 100f;
        public int Deaths { get; private set; }
        [System.NonSerialized] public bool LoseCarried; // FREE-DAY-1: death loses what the hands carry
        public bool Dying => dieT >= 0f;

        OneRig one; WoodFireRig rig; Walker walker; Transform body; Vector3 bodyBase; int swings0; float lastSwingT = -99f;
        Texture2D[] frost; Texture2D black; Volume vol; VolumeProfile prof; ColorAdjustments adjust;
        ParticleSystem breath; Texture2D puff; float breathT; float swayYaw, swayPitch; float dieT = -1f; Vector3 fellAt;
        const int Levels = 8; const float MaxCover = 0.7f;
        public enum FrostLook { IceB, IceA, Noise }
        [Header("Frost picture")]
        [Tooltip("Art's ice overlay v01 (B = the stronger one, A = fainter), or the baked noise rime")] public FrostLook frostLook = FrostLook.IceB;
        [Tooltip("Optional drop-in: an ice picture (RGBA) to use instead of the look's own")] public Texture2D frostArt;
        [Tooltip("Optional drop-in: its growth mask (grey: white frosts first, the centre 0 never)")] public Texture2D frostMask;
        [Tooltip("Ice amount at the stage cover's top (0.7 = collapse): 0.25 thin rim, 0.6 half closed, 1 closed")] public float iceAtFullCover = 0.8f;
        [Tooltip("Ice edge softness (growth units)")] public float iceSoft = 0.06f;
        [Tooltip("COLD-1 (4): the ice overlay softer: a wider edge, a little blur, thinner (0 = as before, 1 = softest)")] [Range(0f, 1f)] public float overlaySoft = 0.5f;
        [Tooltip("COLD-1 (4): small ice specks just ahead of the frost edge, density (0 = none, 1 = most)")] [Range(0f, 1f)] public float speckDensity = 0.5f;
        public float IceAmount { get; private set; }
        Material iceMat; Texture2D iceCol, iceGrow; FrostLook iceFor = (FrostLook)(-1);

        void Start()
        {
            one = FindAnyObjectByType<OneRig>(); rig = GetComponent<WoodFireRig>();
            frost = new Texture2D[Levels]; for (int i = 0; i < Levels; i++) frost[i] = Bake((i + 1) / (float)Levels * MaxCover, null, null);
            black = new Texture2D(1, 1); black.SetPixel(0, 0, Color.black); black.Apply();
            prof = ScriptableObject.CreateInstance<VolumeProfile>(); adjust = prof.Add<ColorAdjustments>(true); adjust.saturation.overrideState = true; adjust.saturation.value = 0f;
            var vg = new GameObject("Cold colour (COLD-1)"); vg.transform.SetParent(transform, false); vol = vg.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 200f; vol.sharedProfile = prof;
        }
        // PLAY-FIX-1 (2), the Lead's grant: the frost and the ice lay over the whole HUD (OnGUI draws after every canvas; the director could not see his health or his hotbar in the cold).
        // They are shown on a canvas of their own under the HUD (the HUD is 40): the same pictures, the same alpha, the same ice material. The hurt vignette and the death black stay in OnGUI, over everything.
        public const int FrostOrder = 30; Canvas frostCanvas; UnityEngine.UI.RawImage frostA, frostB, iceImg;
        void FrostUnder()
        {
            if (frostCanvas) return;
            frostCanvas = new GameObject("Cold frost (under the HUD)").AddComponent<Canvas>(); frostCanvas.renderMode = RenderMode.ScreenSpaceOverlay; frostCanvas.sortingOrder = FrostOrder;
            UnityEngine.UI.RawImage Make(string n) { var r = new GameObject(n).AddComponent<UnityEngine.UI.RawImage>(); var t = r.rectTransform; t.SetParent(frostCanvas.transform, false); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero; r.raycastTarget = false; r.enabled = false; return r; }
            iceImg = Make("ice"); frostA = Make("frost a"); frostB = Make("frost b");
            Debug.Log($"COLD frost: on its own canvas, sort order {FrostOrder} (the HUD is 40)");
        }
        void OnDestroy()
        {
            if (frostCanvas) Destroy(frostCanvas.gameObject);
            if (iceMat) Destroy(iceMat); if (vignette) Destroy(vignette); if (gaspClip) Destroy(gaspClip);
            if (frost != null) foreach (var t in frost) if (t) Destroy(t); if (black) Destroy(black); if (puff) Destroy(puff); if (prof) Destroy(prof);
            if (walker) walker.SetSpeedShare(this, 1f);
        }

        // the frost picture for one cover: white-blue rime from the edges inward, ragged by noise, the middle clear
        static Texture2D Bake(float cover, Texture2D art, Texture2D mask)
        {
            const int w = 320, h = 180; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "cold frost" };
            var px = new Color32[w * h]; float lo = 1f - cover;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float ex = (x / (float)(w - 1) - 0.5f) * 2f, ey = (y / (float)(h - 1) - 0.5f) * 2f;
                    float r = Mathf.Max(Mathf.Sqrt(ex * ex * 0.55f + ey * ey * 0.45f), Mathf.Max(Mathf.Abs(ex), Mathf.Abs(ey)) * 0.92f);
                    float n = Mathf.PerlinNoise(x * 0.045f, y * 0.045f) * 0.6f + Mathf.PerlinNoise(x * 0.16f + 31f, y * 0.16f + 7f) * 0.3f + Mathf.PerlinNoise(x * 0.5f + 3f, y * 0.05f) * 0.1f;
                    float u = x / (float)(w - 1), vv = y / (float)(h - 1);
                    float v = mask ? mask.GetPixelBilinear(u, vv).grayscale : r + (n - 0.5f) * 0.32f;
                    float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((v - lo) / 0.14f));
                    float grain = 0.86f + 0.14f * Mathf.PerlinNoise(x * 0.9f, y * 0.9f);
                    if (art) { var c = art.GetPixelBilinear(u, vv); px[y * w + x] = new Color(c.r, c.g, c.b, a * c.a); }
                    else px[y * w + x] = new Color(0.86f * grain, 0.92f * grain, 1f * grain, a * (0.55f + 0.4f * Mathf.Clamp01((v - lo) / 0.4f)));
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        public int NanSeen { get; private set; }
        void Update()
        {
            // COLD-1 (4): O (plain, Lead 12-13: Ctrl+O is the editor's open scene) steps the overlay softness 0 / 25 / 50 / 75 / 100 live, so the director can pick
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (GE.Survival.Core.ViewOptions.DebugOk(kb) && kb.oKey.wasPressedThisFrame)
            { overlaySoft = Mathf.Repeat(Mathf.Round(overlaySoft * 4f) + 1f, 5f) / 4f; if (rig) rig.Say($"frost overlay softness {overlaySoft * 100f:0}"); }
            if (!one || !one.Ready || !rig || !rig.Ready) return;
            if (!walker) { walker = one.Valley.Player.GetComponent<Walker>(); FindBody(); }
            if (!walker) return;
            float dt = Time.deltaTime;
            FeltNow = walker.Env.Fed ? walker.Env.FeltC : one.Snow.ReadingAt(walker.transform.position).FeltC;
            var dig = one.Dig; if (dig && dig.Swings != swings0) { swings0 = dig.Swings; lastSwingT = Time.time; }
            float carried = 0f; foreach (var p in rig.Hands) carried += p.Kg;
            bool walking = walker.Speed > Cold.walkMs; Running = walker.Speed > Cold.runMs;
            bool working = Time.time - lastSwingT < 1.6f || (dig && dig.Hold) || rig.Dragged != null || (walking && carried >= Cold.heavyKg);
            Doing = working ? "working" : walking ? "walking" : "standing";
            var k = one.Snow.Weather.Kind; float sun = k == WeatherKind.Blizzard ? 0.2f : k == WeatherKind.Snowfall ? 0.5f : 1f;
            HeatNow = walker.Env.Fed ? walker.Env.HeatC : one.Snow.ReadingAt(walker.transform.position).HeatC;
            // NIGHT-1 (health on): hard work holds warmth by workDrainX, not by workC (the scene's asset sets workC 0)
            EffNow = GE.Survival.Fire.Cold.Effective(Cold, FeltNow, one.Clock != null ? one.Clock.Light : 1f, sun, walking, working);
            RateNow = Cold.healthOn ? GE.Survival.Fire.Cold.Rate(Cold, EffNow, working, Running, HeatNow) : GE.Survival.Fire.Cold.Rate(Cold, EffNow);
            // COLD-ZERO-1: the felt number alone (the HUD shows a 3 s average of this same number)
            if (Cold.zeroRule) { EffNow = FeltNow; RateNow = GE.Survival.Fire.Cold.ZeroRate(Cold, FeltNow); }
            HealthRateNow = Cold.healthOn ? GE.Survival.Fire.Cold.HealthRate(Cold, Warmth, RateNow) : 0f;
            if (!float.IsFinite(RateNow) || !float.IsFinite(HealthRateNow)) { NanSeen++; if (!float.IsFinite(RateNow)) RateNow = 0f; if (!float.IsFinite(HealthRateNow)) HealthRateNow = 0f; } // SLEEPER-FIX-1 (Lead grant 12-25): a reading that is not a number is not taken: it made the warmth NaN and the picture black for good (the director's play 12-24). FeltNow / HeatNow keep the bad reading for the log; NanSeen counts
            if (!Hold && !Dying)
            {
                Warmth = Mathf.Clamp(Warmth + RateNow * dt, 0f, 100f);
                if (Cold.healthOn) Health = Mathf.Clamp(Health + HealthRateNow * dt, 0f, 100f);
            }
            Stage = GE.Survival.Fire.Cold.StageOf(Cold, Warmth);
            // warming up: the frost and the legs lag behind (falling: at once)
            FrostShown = Warmth <= FrostShown || Hold ? Warmth : Mathf.Min(Warmth, FrostShown + Cold.frostMeltPerS * dt);
            LegsShown = Warmth <= LegsShown || Hold ? Warmth : Mathf.Min(Warmth, LegsShown + Cold.legsBackPerS * dt);
            bool dead = Cold.healthOn ? Health <= 0f : Warmth <= 0f;
            if (dead && !Dying && !Hold) Kill("you froze");
            if (Dying) DieStep(dt);
            // the legs: slower when freezing, a stumble now and then, a crawl when collapsed
            float share = Dying ? 0f : GE.Survival.Fire.Cold.SpeedShare(Cold, LegsShown);
            bool stumble = LegsShown < Cold.freezeAt;
            // NIGHT-1 (health on): the warmth phase only slows the legs a little near empty; stumble and crawl come with the health phase
            if (Cold.healthOn) { share = Dying ? 0f : Health < Cold.crawlHealth ? Cold.collapseSpeed : Health < Cold.stumbleHealth ? Cold.freezeSpeed : 1f; stumble = Health < Cold.stumbleHealth; }
            if (stumble && !Dying) share *= 0.75f + 0.25f * Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 0.9f, 5f) * 2f - 0.2f);
            walker.SetSpeedShare(this, share);
            adjust.saturation.value = -88f * GE.Survival.Fire.Cold.Drain(Cold, Warmth);
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : null; if (cam && Warmth < Cold.shiverAt) LookTestPost(cam);
            Breathe(dt);
            Gasp(dt);
        }
        static void LookTestPost(Camera c) { var ad = c.GetComponent<UniversalAdditionalCameraData>(); if (ad && !ad.renderPostProcessing) ad.renderPostProcessing = true; }

        void LateUpdate()
        {
            if (!walker) return;
            float sh = GE.Survival.Fire.Cold.Shiver(Cold, FrostShown);
            if (body) body.localPosition = bodyBase + (sh > 0f ? new Vector3(Mathf.PerlinNoise(Time.time * 23f, 1f) - 0.5f, (Mathf.PerlinNoise(Time.time * 19f, 9f) - 0.5f) * 0.4f, Mathf.PerlinNoise(Time.time * 21f, 4f) - 0.5f) * 0.035f * sh : Vector3.zero)
                + ((Cold.healthOn ? Health < Cold.crawlHealth : LegsShown < Cold.collapseAt) || Dying ? Vector3.down * 0.45f : Vector3.zero);
            // aim sway: added and taken back each frame, so the camera does not drift
            var c = one.Valley.Camera; if (!c) return;
            float ny = 0f, np = 0f;
            if (Cold.aimSway && sh > 0f && !Hold) { ny = (Mathf.PerlinNoise(Time.time * 7f, 2f) - 0.5f) * 2f * Cold.swayDeg * sh; np = (Mathf.PerlinNoise(Time.time * 6f, 8f) - 0.5f) * 2f * Cold.swayDeg * 0.7f * sh; }
            c.Yaw += ny - swayYaw; c.Pitch += np - swayPitch; swayYaw = ny; swayPitch = np;
        }

        void FindBody()
        {
            foreach (var r in walker.GetComponentsInChildren<MeshRenderer>()) if (r.transform != walker.transform) { body = r.transform; bodyBase = body.localPosition; break; }
            var go = new GameObject("Breath (COLD-1)"); go.transform.SetParent(walker.transform, false); go.transform.localPosition = new Vector3(0f, 1.62f, 0.25f);
            breath = go.AddComponent<ParticleSystem>(); breath.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = breath.main; m.loop = false; m.playOnAwake = false; m.startLifetime = 1.6f; m.startSpeed = 0.35f; m.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.22f); m.startColor = new Color(0.9f, 0.93f, 0.96f, 0.22f); m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 60; m.gravityModifier = -0.02f;
            var e = breath.emission; e.enabled = true; e.rateOverTime = 0f;
            var sh = breath.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = 0.02f;
            var sz = breath.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.4f));
            var col = breath.colorOverLifetime; col.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }); col.color = g;
            var rend = go.GetComponent<ParticleSystemRenderer>(); rend.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "breath" };
            puff = new Texture2D(32, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "breath puff" };
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(16f, 16f)) / 16f; puff.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - d), 2f))); }
            puff.Apply(); rend.sharedMaterial.SetTexture("_BaseMap", puff);
            rend.sharedMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.5f)); rend.sharedMaterial.SetFloat("_Surface", 1f); rend.sharedMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            rend.sharedMaterial.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); rend.sharedMaterial.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); rend.sharedMaterial.SetInt("_ZWrite", 0); rend.sharedMaterial.renderQueue = 3000;
        }
        // a puff each breath: faster and bigger when cold or working
        void Breathe(float dt)
        {
            if (!breath || Dying) return; breathT -= dt; if (breathT > 0f) return;
            float cold = 1f - Mathf.Clamp01(Warmth / 100f);
            breathT = Mathf.Lerp(3.2f, 1.6f, cold) * (Doing == "working" ? 0.6f : 1f);
            breath.transform.rotation = Quaternion.LookRotation(walker.transform.forward + Vector3.up * 0.1f);
            breath.Emit(Mathf.RoundToInt(Mathf.Lerp(4f, 9f, cold)));
        }

        // death from any cause (the cold here; a burn from NightHealth): health 0, down and fading, then the wake (NIGHT1-FIX-2 bug 1)
        public string Cause { get; private set; } // the last death's line (SIEGE-DEATH 12-20: the wake line names this cause, not always the cold)
        public void Kill(string say)
        {
            if (Dying || Hold) return;
            Health = 0f; dieT = 0f; fellAt = walker.transform.position; Cause = say; rig.Say(say); Sfx.Play2D("death_cold", 1f); // FREE-DAY-1: the recorded death sound (quiet: full gain)
        }
        // PLACEHOLDER death: 2.5 s down and fading, the carried wood drops where you fell, then the camp fire, warmth 30, fade back
        void DieStep(float dt)
        {
            if (waking) { if (WakeReady()) Stand(); return; }
            float before = dieT; dieT += dt;
            if (before < 2.5f && dieT >= 2.5f)
            {
                var fwd = walker.transform.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 1e-3f ? fwd.normalized : Vector3.forward; int i = 0;
                if (rig.Dragged != null) rig.QAll();
                if (LoseCarried) foreach (var p in rig.Hands.ToArray()) { p.Held = false; rig.Hands.Remove(p); rig.W.Pieces.Remove(p); } // FREE-DAY-1: lost
                foreach (var p in rig.Hands.ToArray()) { p.Held = false; rig.Hands.Remove(p); var at = fellAt + fwd * 0.6f + Vector3.Cross(Vector3.up, fwd) * ((i++ % 3) - 1) * 0.25f; rig.PlaceAt(p, at, Vector3.Cross(Vector3.up, fwd)); }
                if (WakeAt != null) { var (wa, wy) = WakeAt(); if (WakeOnGround) { WaitThere(wa, wy); return; } wa.y = one.Valley.Ground.SurfaceHeight(wa.x, wa.z); one.Move.Place(wa, wy); }
                else
                {
                    var camp = WakeCamp != null ? WakeCamp() : rig.CampAt; var away = (fellAt - camp); away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : -fwd;
                    var stand = camp + away * 1.4f; if (WakeOnGround) { WaitThere(stand, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg); return; } stand.y = one.Valley.Ground.SurfaceHeight(stand.x, stand.z);
                    one.Move.Place(stand, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg);
                }
                WakeUp();
            }
            if (dieT >= 4.5f) { dieT = -1f; if (Woke == null) rig.Say("you wake by the fire, cold (placeholder death)"); }
        }

        void WakeUp() { Warmth = FrostShown = Cold.wakeWarmth; LegsShown = Cold.wakeWarmth; Health = Cold.wakeHealth; Deaths++; Woke?.Invoke(); }

        // WAKE-GROUND-1 (the office, 1 Jan): a wake place far from where he fell has no land yet in the frame he is put there (the window follows him a frame later),
        // and its height was read off the window's edge: he could fall a long way. On: he is held there in the black, not walked and not pulled down, until the land is made
        // and its collider lies under him; then he stands on it. Off: put there at once, as before
        /// <summary>body.wake_on_ground</summary>
        public static bool WakeOnGround;
        public const float WakeWaitMaxS = 20f; // real seconds: then he is put there as with the switch off, and it is said in the log
        bool waking, walkerWas; Vector3 wakePlace; float wakeYaw, wakeT0, wakeLast; int wakeFrames, wakeSteady; string wakeNot = "";
        /// <summary>How the last wake waited, for the log and the gate; empty: it did not</summary>
        public string WakeNote { get; private set; } = "";
        void WaitThere(Vector3 at, float yaw)
        {
            waking = true; dieT = 2.5f; wakePlace = at; wakeYaw = yaw; wakeT0 = Time.realtimeSinceStartup; wakeLast = float.NaN; wakeFrames = wakeSteady = 0;
            walkerWas = walker.enabled; walker.enabled = false; walker.Teleport(at, yaw);
        }
        bool WakeReady()
        {
            walker.transform.position = wakePlace; wakeFrames++; // nothing carries him off while he waits
            var g = one.Valley.Ground; float h = walker.SupportHeight(wakePlace.x, wakePlace.z); wakeSteady = Mathf.Abs(h - wakeLast) < 0.005f ? wakeSteady + 1 : 0; wakeLast = h;
            bool land = g != null && g.Contains(wakePlace.x, wakePlace.z), solid = false;
            if (land) foreach (var hit in Physics.RaycastAll(new Vector3(wakePlace.x, h + 6f, wakePlace.z), Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore)) // the land's own collider: a ray also meets his own body, trees and the hull
                if (one.Valley.Chunks && hit.collider.transform.IsChildOf(one.Valley.Chunks.transform) && Mathf.Abs(hit.point.y - h) < 1f) { solid = true; break; }
            wakeNot = !land ? "the land is not made there" : !solid ? "no ground to stand on there" : "its height still moves";
            return land && solid && wakeSteady >= 3 || Time.realtimeSinceStartup - wakeT0 > WakeWaitMaxS && wakeFrames >= 90; // (both: one long frame is not a wait)
        }
        void Stand()
        {
            bool late = Time.realtimeSinceStartup - wakeT0 > WakeWaitMaxS && wakeFrames >= 90;
            waking = false; walker.enabled = walkerWas; one.Move.Place(wakePlace, wakeYaw);
            WakeNote = $"held {wakeFrames} frames ({Time.realtimeSinceStartup - wakeT0:0.00} s) until the ground was there, {Vector2.Distance(new Vector2(fellAt.x, fellAt.z), new Vector2(wakePlace.x, wakePlace.z)):0} m from where he fell" + (late ? $"; GAVE UP WAITING: {wakeNot}" : "");
            if (late) Debug.LogWarning("WAKE-GROUND " + WakeNote); else Debug.Log("WAKE-GROUND " + WakeNote);
            WakeUp();
        }

        // NIGHT-1 hurt read (Lead 12-13: dark, no red; a placeholder): a dark vignette that thumps on a heartbeat, the beat faster and
        // the dark deeper as health falls; gasps now and then while health drains
        Texture2D vignette; float beatPh; AudioSource gaspSrc; AudioClip gaspClip; float gaspT = 2f;
        public float HurtShown { get; private set; }
        void HurtVignette(Rect full)
        {
            if (!vignette)
            {
                const int w = 128, h = 72; vignette = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "hurt vignette" };
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                    {
                        float ex = (x / (w - 1f) - 0.5f) * 2f, ey = (y / (h - 1f) - 0.5f) * 2f; float r = Mathf.Sqrt(ex * ex * 0.6f + ey * ey * 0.8f);
                        vignette.SetPixel(x, y, new Color(0.02f, 0.015f, 0.02f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1.15f, r))));
                    }
                vignette.Apply();
            }
            float hurt = 1f - Health / 100f, bpm = Mathf.Lerp(70f, 130f, hurt);
            beatPh = Mathf.Repeat(beatPh + Time.deltaTime * bpm / 60f, 1f);
            float thump = Mathf.Exp(-beatPh * 9f) + 0.6f * Mathf.Exp(-Mathf.Repeat(beatPh - 0.22f, 1f) * 11f);
            HurtShown = Mathf.Clamp01(0.25f + 0.75f * hurt) * (0.7f + 0.3f * Mathf.Clamp01(thump)) * BurnSigns.DarkShare; // BURN-SIGN-1: the burn edge takes the dark one's place while he burns; 1 with the switch off
            var old = GUI.color; GUI.color = new Color(1f, 1f, 1f, HurtShown); GUI.DrawTexture(full, vignette, ScaleMode.StretchToFill, true); GUI.color = old;
        }
        void Gasp(float dt)
        {
            if (!Cold.healthOn || Dying || HealthRateNow >= 0f) return;
            gaspT -= dt; if (gaspT > 0f) return;
            gaspT = Mathf.Lerp(4.5f, 2.2f, 1f - Health / 100f);
            if (!gaspSrc) { gaspSrc = walker.gameObject.AddComponent<AudioSource>(); gaspSrc.spatialBlend = 0f; gaspSrc.playOnAwake = false; gaspSrc.volume = 0.5f; }
            if (!gaspClip) gaspClip = GaspClip();
            gaspSrc.pitch = 0.9f + 0.2f * Mathf.PerlinNoise(Time.time, 3f); gaspSrc.PlayOneShot(gaspClip);
        }
        // a placeholder gasp: a short breathy noise in, shaped and low-passed (no recorded voice yet)
        static AudioClip GaspClip()
        {
            const int hz = 44100; int n = (int)(hz * 0.7f); var d = new float[n]; var r = new System.Random(7); float lp = 0f, lp2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)hz, env = Mathf.Clamp01(t / 0.08f) * Mathf.Exp(-Mathf.Max(0f, t - 0.15f) * 6f);
                float w = (float)r.NextDouble() * 2f - 1f; lp += (w - lp) * 0.18f; lp2 += (lp - lp2) * 0.3f;
                d[i] = lp2 * env * 1.6f;
            }
            var c = AudioClip.Create("gasp (placeholder)", n, 1, hz, false); c.SetData(d, 0); return c;
        }

        // the ice look's textures and material (reloaded when the setting changes); false = draw the noise
        bool Ice()
        {
            if (frostLook == FrostLook.Noise && !(frostArt && frostMask)) return false;
            if (iceFor != frostLook || !iceCol || !iceGrow)
            {
                iceFor = frostLook; string v = frostLook == FrostLook.IceA ? "A" : "B";
                iceCol = frostArt ? frostArt : Resources.Load<Texture2D>("ColdOverlay/ice_overlay_color_" + v);
                iceGrow = frostMask ? frostMask : Resources.Load<Texture2D>("ColdOverlay/ice_overlay_growth_" + v);
                if (!iceMat) { var sh = Shader.Find("Hidden/GE/Survival/ColdFrost"); if (sh) iceMat = new Material(sh) { name = "cold ice" }; }
            }
            if (!iceMat || !iceCol || !iceGrow) return false;
            iceMat.SetTexture("_Growth", iceGrow); return true;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || frost == null) return;
            var full = new Rect(0f, 0f, Screen.width, Screen.height); var old = GUI.color;
            float cover = GE.Survival.Fire.Cold.FrostCover(Cold, FrostShown);
            IceAmount = 0f; bool iceOn = false, aOn = false, bOn = false;
            if (cover > 0.001f && Ice())
            {
                // Art's rule: ice where growth >= 1 - amount; the stages' cover (0.06 .. 0.7) maps onto amount (.. iceAtFullCover)
                IceAmount = Mathf.Clamp01(cover / MaxCover * iceAtFullCover);
                iceMat.SetFloat("_Amount", IceAmount); iceMat.SetFloat("_Soft", iceSoft); iceMat.SetFloat("_Alpha", 1f);
                iceMat.SetFloat("_Soften", overlaySoft); iceMat.SetFloat("_Specks", speckDensity); iceMat.SetFloat("_Aspect", Screen.width / Mathf.Max(1f, Screen.height));
                FrostUnder(); iceImg.texture = iceCol; iceImg.material = iceMat; iceOn = true; // PLAY-FIX-1 (2): on the canvas under the HUD (was Graphics.DrawTexture here, over every canvas)
            }
            else if (cover > 0.001f)
            {
                float f = Mathf.Clamp(cover / MaxCover * Levels - 1f, 0f, Levels - 1f); int a = Mathf.FloorToInt(f), b = Mathf.Min(Levels - 1, a + 1); float t = f - a;
                float fadeIn = Mathf.Clamp01(cover / (MaxCover / Levels));
                FrostUnder(); frostA.texture = frost[a]; frostA.color = new Color(1f, 1f, 1f, (1f - t) * fadeIn); aOn = true;
                if (t > 0.001f) { frostB.texture = frost[b]; frostB.color = new Color(1f, 1f, 1f, t * fadeIn); bOn = true; }
            }
            if (frostCanvas) { if (iceImg.enabled != iceOn) iceImg.enabled = iceOn; if (frostA.enabled != aOn) frostA.enabled = aOn; if (frostB.enabled != bOn) frostB.enabled = bOn; }
            if (Cold.healthOn && Health < 99.5f && !Dying) HurtVignette(full);
            if (Dying) { float k = dieT < 2.5f ? dieT / 2.5f : 1f - (dieT - 2.5f) / 2f; GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(k)); GUI.DrawTexture(full, black); }
            GUI.color = old;
        }
    }
}
