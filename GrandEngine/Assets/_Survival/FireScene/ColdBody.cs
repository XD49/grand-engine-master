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
        [Tooltip("The gate holds the warmth still for the stills")] [System.NonSerialized] public bool Hold;
        public ColdStage Stage { get; private set; }
        public float FeltNow { get; private set; }
        public float EffNow { get; private set; }
        public string Doing { get; private set; } = "";
        public float FrostShown { get; private set; } = 100f;
        public float LegsShown { get; private set; } = 100f;
        public int Deaths { get; private set; }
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
        void OnDestroy()
        {
            if (iceMat) Destroy(iceMat);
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

        void Update()
        {
            // COLD-1 (4): Ctrl+O steps the overlay softness 0 / 25 / 50 / 75 / 100 live, so the director can pick
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed) && kb.oKey.wasPressedThisFrame)
            { overlaySoft = Mathf.Repeat(Mathf.Round(overlaySoft * 4f) + 1f, 5f) / 4f; if (rig) rig.Say($"frost overlay softness {overlaySoft * 100f:0}"); }
            if (!one || !one.Ready || !rig || !rig.Ready) return;
            if (!walker) { walker = one.Valley.Player.GetComponent<Walker>(); FindBody(); }
            if (!walker) return;
            float dt = Time.deltaTime;
            FeltNow = walker.Env.Fed ? walker.Env.FeltC : one.Snow.ReadingAt(walker.transform.position).FeltC;
            var dig = one.Dig; if (dig && dig.Swings != swings0) { swings0 = dig.Swings; lastSwingT = Time.time; }
            float carried = 0f; foreach (var p in rig.Hands) carried += p.Kg;
            bool walking = walker.Speed > Cold.walkMs;
            bool working = Time.time - lastSwingT < 1.6f || (dig && dig.Hold) || rig.Dragged != null || (walking && carried >= Cold.heavyKg);
            Doing = working ? "working" : walking ? "walking" : "standing";
            var k = one.Snow.Weather.Kind; float sun = k == WeatherKind.Blizzard ? 0.2f : k == WeatherKind.Snowfall ? 0.5f : 1f;
            EffNow = GE.Survival.Fire.Cold.Effective(Cold, FeltNow, one.Clock != null ? one.Clock.Light : 1f, sun, walking, working);
            if (!Hold && !Dying) Warmth = GE.Survival.Fire.Cold.Step(Cold, Warmth, EffNow, dt);
            Stage = GE.Survival.Fire.Cold.StageOf(Cold, Warmth);
            // warming up: the frost and the legs lag behind (falling: at once)
            FrostShown = Warmth <= FrostShown || Hold ? Warmth : Mathf.Min(Warmth, FrostShown + Cold.frostMeltPerS * dt);
            LegsShown = Warmth <= LegsShown || Hold ? Warmth : Mathf.Min(Warmth, LegsShown + Cold.legsBackPerS * dt);
            if (Warmth <= 0f && !Dying && !Hold) { dieT = 0f; fellAt = walker.transform.position; rig.Say("you froze (placeholder: you wake at the fire)"); }
            if (Dying) DieStep(dt);
            // the legs: slower when freezing, a stumble now and then, a crawl when collapsed
            float share = Dying ? 0f : GE.Survival.Fire.Cold.SpeedShare(Cold, LegsShown);
            if (LegsShown < Cold.freezeAt && !Dying) share *= 0.75f + 0.25f * Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 0.9f, 5f) * 2f - 0.2f);
            walker.SetSpeedShare(this, share);
            adjust.saturation.value = -88f * GE.Survival.Fire.Cold.Drain(Cold, Warmth);
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : null; if (cam && Warmth < Cold.shiverAt) LookTestPost(cam);
            Breathe(dt);
        }
        static void LookTestPost(Camera c) { var ad = c.GetComponent<UniversalAdditionalCameraData>(); if (ad && !ad.renderPostProcessing) ad.renderPostProcessing = true; }

        void LateUpdate()
        {
            if (!walker) return;
            float sh = GE.Survival.Fire.Cold.Shiver(Cold, FrostShown);
            if (body) body.localPosition = bodyBase + (sh > 0f ? new Vector3(Mathf.PerlinNoise(Time.time * 23f, 1f) - 0.5f, (Mathf.PerlinNoise(Time.time * 19f, 9f) - 0.5f) * 0.4f, Mathf.PerlinNoise(Time.time * 21f, 4f) - 0.5f) * 0.035f * sh : Vector3.zero)
                + (LegsShown < Cold.collapseAt || Dying ? Vector3.down * 0.45f : Vector3.zero);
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

        // PLACEHOLDER death: 2.5 s down and fading, the carried wood drops where you fell, then the camp fire, warmth 30, fade back
        void DieStep(float dt)
        {
            float before = dieT; dieT += dt;
            if (before < 2.5f && dieT >= 2.5f)
            {
                var fwd = walker.transform.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 1e-3f ? fwd.normalized : Vector3.forward; int i = 0;
                foreach (var p in rig.Hands.ToArray()) { p.Held = false; rig.Hands.Remove(p); var at = fellAt + fwd * 0.6f + Vector3.Cross(Vector3.up, fwd) * ((i++ % 3) - 1) * 0.25f; rig.PlaceAt(p, at, Vector3.Cross(Vector3.up, fwd)); }
                var camp = rig.CampAt; var away = (fellAt - camp); away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : -fwd;
                var stand = camp + away * 1.4f; stand.y = one.Valley.Ground.SurfaceHeight(stand.x, stand.z);
                one.Move.Place(stand, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg);
                Warmth = FrostShown = Cold.wakeWarmth; LegsShown = Cold.wakeWarmth; Deaths++;
            }
            if (dieT >= 4.5f) { dieT = -1f; rig.Say("you wake by the fire, cold (placeholder death)"); }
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
            IceAmount = 0f;
            if (cover > 0.001f && Ice())
            {
                // Art's rule: ice where growth >= 1 - amount; the stages' cover (0.06 .. 0.7) maps onto amount (.. iceAtFullCover)
                IceAmount = Mathf.Clamp01(cover / MaxCover * iceAtFullCover);
                iceMat.SetFloat("_Amount", IceAmount); iceMat.SetFloat("_Soft", iceSoft); iceMat.SetFloat("_Alpha", 1f);
                iceMat.SetFloat("_Soften", overlaySoft); iceMat.SetFloat("_Specks", speckDensity); iceMat.SetFloat("_Aspect", Screen.width / Mathf.Max(1f, Screen.height));
                Graphics.DrawTexture(full, iceCol, iceMat);
            }
            else if (cover > 0.001f)
            {
                float f = Mathf.Clamp(cover / MaxCover * Levels - 1f, 0f, Levels - 1f); int a = Mathf.FloorToInt(f), b = Mathf.Min(Levels - 1, a + 1); float t = f - a;
                float fadeIn = Mathf.Clamp01(cover / (MaxCover / Levels));
                GUI.color = new Color(1f, 1f, 1f, (1f - t) * fadeIn); GUI.DrawTexture(full, frost[a], ScaleMode.StretchToFill, true);
                if (t > 0.001f) { GUI.color = new Color(1f, 1f, 1f, t * fadeIn); GUI.DrawTexture(full, frost[b], ScaleMode.StretchToFill, true); }
            }
            if (Dying) { float k = dieT < 2.5f ? dieT / 2.5f : 1f - (dieT - 2.5f) / 2f; GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(k)); GUI.DrawTexture(full, black); }
            GUI.color = old;
        }
    }
}
