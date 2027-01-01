using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchBeam
{
    // WATCH-BEAM-1 stage 1: a pool of light where the gaze lands, on snow, rock, trees, the hull and him, drawn from the camera's
    // depth picture after the fog veil and the far land. Not a Unity light: the ground shader (Core) takes no shadows from one and
    // caps snow at 1.25 x flat snow. Its shadows come from its own picture taken from the eye, drawn only while locked. When something hides him from the eye the whole light goes out. One entry: Set(eye, landing point, width, colour, strength, found).
    // Only for the LOCK: while the Watcher searches, its approved ribbon is alone and this draws and changes nothing.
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
        // ---- the one entry. Call it each frame before this LateUpdate (7100), or once: it holds until Release. found = the gaze is LOCKED on him:
        // only then is anything drawn or dimmed; false = the search, all left to its approved ribbon. widthM is the whole width (12 = the 6 m pool) ----
        /// <summary>SEARCHER-1: the lamp is close by (the searcher): its light is a cone from the lamp, and the lamp's own carrier throws no shadow. False, as before: the far eye's even shaft</summary>
        public static bool Near; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NearOff() => Near = false;
        public static void Set(Vector3 eye, Vector3 landing, float widthM, Color colour, float strength, bool found = false, bool dim = true) // dim (Coder 3, Lead's ruling 12-24): false = the pool is drawn but the view is not dimmed (the 5 s on the lost spot); the default is as before
        {
            if (!I) return; I.called = true; I.found = found; I.dims = dim; if (!found) return; I.eye = eye; I.land = landing; I.width = widthM; I.colour = colour; I.asked = strength; // not found: a light still fading out stays where it was
        }
        public static void Release() { if (I) { I.dims = true; I.called = I.found = false; I.asked = I.strength = 0f; } } // back to the search, at once (for a fade: found = false first)

        bool called, found, dims = true; float asked, clear = 1f, checkAt; readonly RaycastHit[] hits = new RaycastHit[16];
        public bool Blocked { get; private set; } public bool UnderRoof { get; private set; }
        Vector3 eye, land; float width, strength; Color colour;
        public Vector3 LandAt => land; public float Strength => strength; public float Blizzard { get; private set; } public float Day { get; private set; } = 1f;
        Material mulMat, airMat; Mesh quad;
        public float Found { get; private set; }  // 0 searching .. 1 locked on him, faded. The lock alone decides, never his place
        public float DimNow { get; private set; } = 1f; // the view is drawn times this
        // the beam comes in on a slant: a round one draws a pool 2 to 3 times as long as it is wide. It is flattened so the pool is ROUND on
        // level ground (never flatter than 1.9 m, so he fits in it standing). xyz: the way it is flattened, w: how much (0 none)
        Vector4 Squash(Vector3 d) { float R = width * 0.5f, half = Mathf.Min(R, Mathf.Max(R * -d.y, 1.9f)); var up = Vector3.up - d * d.y; up = up.sqrMagnitude > 1e-4f ? up.normalized : Vector3.forward; return new Vector4(up.x, up.y, up.z, R / Mathf.Max(0.1f, half) - 1f); }
        // a few times a second: is something between him and the eye, and is there a roof over him
        bool Hit(Vector3 from, Vector3 dir, float len, Transform him)
        {
            int n = Physics.RaycastNonAlloc(from, dir, hits, len, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!hits[i].transform.IsChildOf(him)) return true; return false;
        }
        void Look()
        {
            var pl = one && one.Valley != null ? one.Valley.Player : null; bool lit = called ? found : S.onHim || lk > 0f;
            if (!pl || !lit) { Blocked = UnderRoof = false; clear = 1f; checkAt = 0f; return; }
            if ((checkAt -= Time.deltaTime) <= 0f)
            {
                checkAt = 0.2f; var p = pl.transform.position; var q = p - land; q.y = 0f; Vector3 head = p + Vector3.up * 1.7f, chest = p + Vector3.up * 1.1f;
                UnderRoof = Hit(head, Vector3.up, S.roofM, pl.transform);
                bool Shut(Vector3 a) { var d = eye - a; float len = d.magnitude; return Hit(a, d / len, Mathf.Min(len * 0.9f, 300f), pl.transform); } // the Watcher's own body stands beyond
                Blocked = S.blocker && q.magnitude < width && ((Shut(head) && Shut(chest)) || (cw && cw.Built && !cw.Sight(head, eye, out _)));
            }
            clear = Mathf.MoveTowards(clear, Blocked ? 0f : 1f, Time.deltaTime / Mathf.Max(0.05f, S.blockS));
        }
        void Dim()
        {
            bool on = strength > 0.001f && !Hide && !UnderRoof && !Blocked && (called ? found && dims : S.onHim);
            Found = Mathf.MoveTowards(Found, on ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, on ? S.foundInS : S.foundOutS));
            DimNow = Hide ? 1f : (1f - S.foundDim * Day * Mathf.SmoothStep(0f, 1f, Found));
        }
        Mesh box; GameObject mulGo, airGo; MeshRenderer mulR, airR; OneRig one; DayFog fog; Texture2D lut; Color[] px; const int LutN = 256; const float LutMaxM = 8000f;
        CrashWatchRig cw; Color cwCol0; bool cwHeld;
        static readonly int idEye = Shader.PropertyToID("_WbEye"), idLand = Shader.PropertyToID("_WbLand"), idDir = Shader.PropertyToID("_WbDir"), idCol = Shader.PropertyToID("_WbCol"), idP = Shader.PropertyToID("_WbP"),
            idQ = Shader.PropertyToID("_WbQ"), idA = Shader.PropertyToID("_WbA"), idB = Shader.PropertyToID("_WbB"), idFull = Shader.PropertyToID("_WbFull"), idThin = Shader.PropertyToID("_WbThin"), idR = Shader.PropertyToID("_WbR"), idFlat = Shader.PropertyToID("_WbFlat"), idLut = Shader.PropertyToID("_WbFog");

        void Awake()
        {
            var sh = Shader.Find("GE/WatchBeamLight"); if (!sh) { Debug.LogError("WATCHBEAM: GE/WatchBeamLight shader missing"); enabled = false; return; }
            box = Cube(); mulMat = new Material(sh) { name = "watch beam pool", renderQueue = 2710 }; airMat = new Material(sh) { name = "watch beam air", renderQueue = 2711 }; castMat = new Material(sh) { name = "watch beam shadow picture", enableInstancing = true }; // the fog veil 2600, CrashWatch's far land and body 2700
            mulMat.SetShaderPassEnabled("SRPDefaultUnlit", false); airMat.SetShaderPassEnabled("UniversalForward", false);
            (mulGo, mulR) = Part("pool", mulMat); (airGo, airR) = Part("lit air", airMat);
            quad = new Mesh { name = "watch beam full view", vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f) }; // both windings: the pass draws back faces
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
        // Searching: nothing of ours is drawn and nothing of CrashWatch's is changed. Locked on (S.onHim): from the search's landing and
        // width the light narrows onto him while the search ribbon fades; on release it fades where it is and the ribbon comes back
        float lk; bool wasLocked; Vector3 fromLand; float fromW;
        public float Lock => lk; // 0 searching .. 1 locked on
        // the self-lock test: in the search light long enough = locked; the light then follows at its own speed, so he can outrun it or hide
        public bool InSearch { get; private set; } public bool Seen { get; private set; } = true; public float InFor { get; private set; } public float OutFor { get; private set; } public bool AutoHeld => auto;
        bool auto; Vector3 aim; float seeAt;
        bool SearchOn(Vector3 p)
        {
            if (!cw.S.beamOn || !cw.BeamLands || Ribboned) return false; var q = p + Vector3.up - cw.BeamLandAt; q -= cw.BeamDir * Vector3.Dot(q, cw.BeamDir);
            return q.magnitude < cw.S.beamEndWidthM * 0.5f * S.autoShare && cw.Sight(p + Vector3.up * 1.6f, cw.EyeAt, out _);
        }
        bool Ribboned => cwHeld; // the ribbon is faded (a lock is coming or going): there is no search light to stand in
        void Auto(Transform him)
        {
            float dt = Time.deltaTime; InSearch = !S.onHim && SearchOn(him.position); InFor = InSearch ? InFor + dt : 0f;
            if (!S.onHim) { auto = false; OutFor = 0f; if (S.autoLock && InSearch && InFor >= S.autoInS) { S.onHim = auto = true; aim = him.position; Seen = true; seeAt = 0f; } return; }
            if (!auto) { aim = him.position; return; }
            if ((seeAt -= dt) <= 0f) { seeAt = 0.25f; Seen = cw.Sight(him.position + Vector3.up * 1.6f, cw.EyeAt, out _); }
            if (Seen) aim = Vector3.MoveTowards(aim, him.position, S.followMps * dt);
            var off = him.position - aim; off.y = 0f; OutFor = off.magnitude > S.radiusM ? OutFor + dt : 0f; if (OutFor >= S.autoOutS && OutFor > 0f) { S.onHim = auto = false; InFor = 0f; }
        }
        float foot;
        // how high above the landing point the ground between hides it from the camera: seen by day, but in a night blizzard the shaft looked cut with a knife there
        float Hidden(Vector3 to)
        {
            var c = Camera.main; if (!c || !cw || !cw.T || cw.T.Gen == null || Day > 0.99f) return 0f; var from = c.transform.position; float len = new Vector2(to.x - from.x, to.z - from.z).magnitude; if (len < 12f) return 0f; float top = -9f; var g = cw.T.Gen;
            for (int i = 1; i < 24; i++) { float f = i / 24f; if (len * (1f - f) < S.radiusM) break; var p = Vector3.Lerp(from, to, f); top = Mathf.Max(top, (g.Height(p.x, p.z) + 0.3f - from.y) / f); }
            return Mathf.Clamp(from.y + top - to.y, 0f, 60f) * (1f - Day);
        }
        void Follow()
        {
            if (!cw) cw = CrashWatchRig.I; var him = one && one.Valley != null ? one.Valley.Player : null; if (cw && cw.Built && cw.S && him) Auto(him.transform); bool locked = S.onHim && cw && cw.Built && cw.S && him;
            if (locked && !wasLocked)
            {
                bool fresh = lk <= 0f; fromLand = !fresh ? land : cw.S.beamOn && cw.BeamLands ? cw.BeamLandAt : him.transform.position; fromW = fresh ? Mathf.Max(cw.S.beamEndWidthM, S.radiusM * 2f) : width;
            }
            wasLocked = locked; lk = Mathf.MoveTowards(lk, locked ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, locked ? S.lockInS : S.lockOutS)); float e = Mathf.SmoothStep(0f, 1f, lk); Ribbon(1f - e);
            if (lk <= 0f || !cw) { strength = 0f; return; }
            if (locked) { eye = cw.EyeAt; land = Vector3.Lerp(fromLand, aim, e); width = Mathf.Lerp(fromW, S.radiusM * 2f, e); colour = S.white; }
            strength = e;
        }
        // the search ribbon and its landing glow ADD their colour: black is none. CrashWatch's Play copy only, put back exactly at share 1
        void Ribbon(float share)
        {
            if (!cw || !cw.S) { cwHeld = false; return; }
            if (share < 1f) { if (!cwHeld) { cwHeld = true; cwCol0 = cw.S.beamColour; } var c = cwCol0 * share; c.a = cwCol0.a; cw.S.beamColour = c; }
            else if (cwHeld) { cwHeld = false; cw.S.beamColour = cwCol0; }
        }
        void LateUpdate()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!fog) fog = FindAnyObjectByType<DayFog>();
            ProbeFog?.Invoke(); if (!called) { Follow(); Look(); strength *= clear; } else { Look(); if (!found) asked = Mathf.MoveTowards(asked, 0f, Time.deltaTime / Mathf.Max(0.05f, S.lockOutS)); strength = asked * clear; lk = 0f; wasLocked = false; if (!cw) cw = CrashWatchRig.I; Ribbon(1f - Mathf.Clamp01(asked)); }
            Day = one && one.Clock != null ? Mathf.Clamp01(one.Clock.Light) : 1f; Dim();
            bool draw = strength > 0.001f && width > 0.1f && !Hide && (land - eye).sqrMagnitude > 1f; bool dim = DimNow < 0.999f; airR.enabled = draw; mulR.enabled = !Hide && Day > 0.01f && (draw || dim); if (!draw) NoPicture(); if (!draw && !mulR.enabled) return;
            mulGo.GetComponent<MeshFilter>().sharedMesh = dim ? quad : box; mulMat.SetFloat(idFull, dim ? 1f : 0f); if (!draw) strength = 0f; // fading back after the light has gone: the pass only dims
            Blizzard = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 0.95f, FogShare(18f)));
            for (int i = 0; i < LutN; i++) { float u = (i + 0.5f) / LutN; px[i] = new Color(FogShare(u * u * LutMaxM), 0f, 0f); } lut.SetPixels(px); lut.Apply(false);
            var dir = (land - eye).normalized; float R = width * 0.5f, down = Mathf.Clamp(Mathf.Sqrt(dir.x * dir.x + dir.z * dir.z) / Mathf.Max(0.12f, -dir.y), 0f, 6f);
            float reach = R * S.surroundReach, along = reach * down + 40f; // the footprint runs long along a slanted beam; 40 m more for the relief
            Place(mulGo.transform, dir, -along, along, reach); var cm = Camera.main; float thin = Mathf.Tan(S.shaftMinDeg * 0.5f * Mathf.Deg2Rad), Ra = cm ? Mathf.Max(R, (Vector3.Distance(cm.transform.position, land) + 30f) * thin) : R; airMat.SetFloat(idThin, thin);
            Place(airGo.transform, dir, -Mathf.Max(S.airUpM, along), along, Ra);
            var flat = Squash(dir); Aim(dir, R, draw);
            foot = Mathf.Lerp(foot, Hidden(land), 1f - Mathf.Exp(-4f * Time.unscaledDeltaTime));
            // stronger than the first look: more light on all in the pool, and out to nearer its rim
            float more = Mathf.Max(0f, S.litInside - 1f), m3 = Mathf.Clamp01(more / 3f), rim = Mathf.Lerp(S.rim, Mathf.Max(S.rim, 0.6f), m3); var lit = new Vector4(more * Mathf.Lerp(S.litNight, S.litDay, Day), Mathf.Lerp(0.05f, 0.5f, Day), 0f, 0f);
            foreach (var m in new[] { mulMat, airMat, castMat })
            {
                if (Near) { m.EnableKeyword("WB_NEAR"); m.SetFloat("_WbNear", Mathf.Max(1f, eye.y - land.y)); } else m.DisableKeyword("WB_NEAR");
                m.SetVector(idFlat, flat); m.SetVector(idR, new Vector4(S.core, rim, S.relief, Mathf.Lerp(S.farNight, S.farDay, Day)));
                m.SetVector("_WbHim", new Vector4(0f, 0f, 0f, foot)); m.SetVector("_WbLit", lit); m.SetVector("_WbShX", shX); m.SetVector("_WbShY", shY); m.SetVector("_WbShZ", shZ); m.SetVector("_WbShP", shP); Key(m); if (shD) { m.SetTexture("_WbSh", shD); } m.SetVector(idEye, eye); m.SetVector(idLand, land); m.SetVector(idDir, dir); m.SetTexture(idLut, lut);
                m.SetVector(idCol, new Vector4(colour.r, colour.g, colour.b, Mathf.Clamp01(strength)));
                m.SetVector(idP, new Vector4(R, S.edge, S.surroundReach, S.shadowDark * Day)); m.SetVector(idQ, new Vector4(S.dayTint * Day, S.daySurround * Day, S.nightLight * (1f - Day) * Mathf.Min(1f, S.litInside), Mathf.Lerp(S.cutNight, S.cutDay, Day) * (1f - Blizzard)));
                m.SetVector(idA, new Vector4(Mathf.Lerp(Mathf.Lerp(S.airNight, S.airDay, Day), S.airBlizzardNear, Blizzard), Mathf.Max(S.airUpM, along), Mathf.Lerp(0.4f, 1f, Day), LutMaxM)); m.SetVector(idB, new Vector4(S.dayLift * Day * Mathf.Min(1f, S.litInside), Mathf.Lerp(1f, S.dayGain, Day * Mathf.Min(1f, S.litInside)), DimNow, Mathf.Lerp(Mathf.Lerp(S.shaftNight, S.shaftDay, Day), S.airBlizzard, Blizzard)));
            }
        }
        // ---- the shadow picture: the pool as the eye sees it, along the light (from so far the rays are as good as parallel). All that the game draws
        // solid is in it by Unity's own culling: him, trees, crates, machines, the snow. Made while locked only; nothing is held or drawn while it searches ----
        const float ShUp = 50f; // things up to 50 m toward the eye throw their shadow into the pool
        public static int ProbeCopies, ProbePart = 6; public static bool ProbeWide, ProbeNoCast; // a probe: draw it this many times more, to weigh it: 1 the empty shadow picture, 2 with all in it, 4 the surface directions. ProbeNoCast: nothing throws a shadow
        public bool Pictured => shD; public Vector3 Rays { get; private set; }
        RenderTexture shD, shN; Material castMat; Camera shCam; CommandBuffer shCmd; Vector4 shX, shY, shZ, shP; bool shOn;
        static readonly ShaderTagId[] shTags = { new ShaderTagId("UniversalForward"), new ShaderTagId("UniversalForwardOnly"), new ShaderTagId("SRPDefaultUnlit") };
        bool Rough => !S.smooth || !S.smoothBody; bool PrintsOnly => S.smooth && !S.smoothBody; RenderTexture shPr; static readonly int idPrN = Shader.PropertyToID("_WbPrN");
        void Key(Material m) { if (S.smooth) m.DisableKeyword("WB_AS_APPROVED"); else m.EnableKeyword("WB_AS_APPROVED"); if (PrintsOnly) m.EnableKeyword("WB_PRINTS_ONLY"); else m.DisableKeyword("WB_PRINTS_ONLY"); }
        void Aim(Vector3 dir, float R, bool draw)
        {
            float ShUp = Near ? Mathf.Clamp((eye - land).magnitude - 4f, 1f, WatchBeamRig.ShUp) : WatchBeamRig.ShUp;
            float share = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(20f, 45f, R)); shOn = draw && share > 0f; shP = Vector4.zero; if (!shOn) return; Rays = dir; int ShN = Mathf.Clamp(S.shadowPx, 128, 4096); if (shD && shD.width != ShN) { shD.Release(); Destroy(shD); shD = null; }
            if (!shD)
            {
                shD = new RenderTexture(ShN, ShN, 32, RenderTextureFormat.Shadowmap) { name = "watch beam shadow depth", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; shD.Create();
            }
            if (!shCam)
            {
                var g = new GameObject("watch beam shadow view"); g.transform.SetParent(transform, false); shCam = g.AddComponent<Camera>(); shCam.enabled = false; shCam.orthographic = true; shCam.aspect = 1f; shCam.nearClipPlane = 0f; // never drawn by itself: it only says what to cull
            }
            bool wide = ProbeWide || Rough; float half = wide ? R + 1.5f : R + 0.5f, tall = wide ? half : Mathf.Min(R, Mathf.Max(R * -dir.y, 1.9f)) + 0.5f, down = Mathf.Min(R / Mathf.Max(0.12f, new Vector2(dir.x, dir.z).magnitude) + 12f, 80f), len = ShUp + down, texel = 2f * half / ShN; var rot = Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.99f ? Vector3.forward : Vector3.up); Vector3 r = rot * Vector3.right, u = rot * Vector3.up;
            float ox = Mathf.Round(Vector3.Dot(land, r) / texel) * texel, oy = Mathf.Round(Vector3.Dot(land, u) / texel) * texel, oz = Vector3.Dot(land, dir) - ShUp; // whole texels: the edges do not crawl as it follows him
            float k = 0.5f / half; shX = new Vector4(r.x * k, r.y * k, r.z * k, 0.5f - ox * k); shY = new Vector4(u.x * k, u.y * k, u.z * k, 0.5f - oy * k); shZ = new Vector4(dir.x, dir.y, dir.z, -oz); shP = new Vector4(len, texel, share, !Rough ? Mathf.Max(S.shadowSoftM / texel, 1.5f) : S.shadowSoftM / texel);
            shCam.transform.SetPositionAndRotation(r * ox + u * oy + dir * oz, rot); shCam.orthographicSize = tall; shCam.aspect = half / tall; shCam.farClipPlane = len; // it culls to the lit pool itself, flattened as the light is: a raid leaves hundreds of trodden snow pieces round it
        }
        void NoPicture() { shOn = false; shP = Vector4.zero; if (shD) { shD.Release(); Destroy(shD); shD = null; } if (shN) { shN.Release(); Destroy(shN); shN = null; } if (shPr) { shPr.Release(); Destroy(shPr); shPr = null; } if (shCam) { Destroy(shCam.gameObject); shCam = null; } }
        void OnEnable() => RenderPipelineManager.beginCameraRendering += Picture;
        void OnDisable() { RenderPipelineManager.beginCameraRendering -= Picture; shOn = false; }
        // the wood is drawn by a BatchRendererGroup, and these passes cannot draw one: the editor leaves it out without a word, a build says an error. So the wood's own batch layer is left out here; all else is on layer 0
        static FilteringSettings NoWood(FilteringSettings f) { f.batchLayerMask = ~(1u << FireScene.WoodDraw.BatchLayer); return f; }
        void Picture(ScriptableRenderContext ctx, Camera cam)
        {
            if (!shOn || !shD || !shCam || cam.cameraType != CameraType.Game || !cam.CompareTag("MainCamera")) return;
            if (!shCam.TryGetCullingParameters(out var cp)) return; cp.cullingOptions = CullingOptions.None; cp.shadowDistance = 0f; shCam.cullingMask = cam.cullingMask; cp.cullingMask = (uint)cam.cullingMask; var seen = ctx.Cull(ref cp);
            var ds = new DrawingSettings(shTags[0], new SortingSettings(shCam) { criteria = SortingCriteria.OptimizeStateChanges }) { overrideMaterial = castMat, overrideMaterialPassIndex = 2, enableInstancing = true, perObjectData = PerObjectData.None }; for (int i = 1; i < shTags.Length; i++) ds.SetShaderPassName(i, shTags[i]);
            var dn = ds; dn.overrideMaterialPassIndex = 3; int w = cam.pixelWidth, h = cam.pixelHeight; // the same things once more from the camera, for their smooth surface directions
            bool rough = Rough, prints = PrintsOnly; int cw0 = w, ch0 = h; if (rough) w = h = shD.width; // as approved: how squarely each thing faces the eye, seen from the eye, in one go with the shadows
            if (!shN || shN.width != w || shN.height != h || shN.format != (rough ? RenderTextureFormat.RGFloat : RenderTextureFormat.ARGB2101010)) { if (shN) { shN.Release(); Destroy(shN); } shN = new RenderTexture(w, h, rough ? 0 : 32, rough ? RenderTextureFormat.RGFloat : RenderTextureFormat.ARGB2101010, RenderTextureReadWrite.Linear) { name = "watch beam surface directions", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; shN.Create(); }
            if (!prints && shPr) { shPr.Release(); Destroy(shPr); shPr = null; }
            if (prints)
            {   // trodden snow alone, from the camera: its smooth direction and how far off it is
                if (!shPr || shPr.width != cw0 || shPr.height != ch0) { if (shPr) { shPr.Release(); Destroy(shPr); } shPr = new RenderTexture(cw0, ch0, 32, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "watch beam trodden snow", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; shPr.Create(); }
                mulMat.SetTexture(idPrN, shPr); airMat.SetTexture(idPrN, shPr);
            }
            mulMat.SetTexture("_WbShN", shN); airMat.SetTexture("_WbShN", shN);
            shCmd ??= new CommandBuffer { name = "Watch beam shadow picture" }; shCmd.Clear();
            for (int i = 0; i <= ProbeCopies; i++)
            {
                var lp = new RendererListParams(seen, ds, NoWood(new FilteringSettings(RenderQueueRange.opaque, cam.cullingMask))); var list = ctx.CreateRendererList(ref lp);
                int part = i == 0 ? (ProbeNoCast ? 5 : 6) : ProbePart;
                if (rough) { shCmd.SetRenderTarget(shN.colorBuffer, shD.depthBuffer); shCmd.SetViewport(new Rect(0, 0, w, h)); shCmd.ClearRenderTarget(true, true, new Color(1f, 9999f, 0f, 1f), 1f); if ((part & 2) != 0) shCmd.DrawRendererList(list);
                    if (!prints || (part & 4) == 0) continue; var pp = new RendererListParams(seen, dn, NoWood(new FilteringSettings(RenderQueueRange.opaque, cam.cullingMask, SnowPrints.LayerBit))); var pl = ctx.CreateRendererList(ref pp);
                    shCmd.SetGlobalMatrix("_WbVP", GL.GetGPUProjectionMatrix(cam.projectionMatrix, true) * cam.worldToCameraMatrix); shCmd.SetRenderTarget(shPr); shCmd.SetViewport(new Rect(0, 0, cw0, ch0)); shCmd.ClearRenderTarget(true, true, Color.clear, 1f); shCmd.DrawRendererList(pl); continue; }
                if ((part & 3) != 0) { shCmd.SetRenderTarget(shD); shCmd.SetViewport(new Rect(0, 0, shD.width, shD.width)); shCmd.ClearRenderTarget(true, false, Color.clear, 1f); if ((part & 2) != 0) shCmd.DrawRendererList(list); }
                if ((part & 4) == 0) continue;
                var np = new RendererListParams(seen, dn, NoWood(new FilteringSettings(RenderQueueRange.opaque, cam.cullingMask))); var nl = ctx.CreateRendererList(ref np);
                shCmd.SetGlobalMatrix("_WbVP", GL.GetGPUProjectionMatrix(cam.projectionMatrix, true) * cam.worldToCameraMatrix); shCmd.SetRenderTarget(shN); shCmd.SetViewport(new Rect(0, 0, w, h)); shCmd.ClearRenderTarget(true, true, Color.clear, 1f); shCmd.DrawRendererList(nl);
            }
            ctx.ExecuteCommandBuffer(shCmd); ctx.Submit();
        }
        void Place(Transform t, Vector3 dir, float from, float to, float r) { t.SetPositionAndRotation(land + dir * (from + to) * 0.5f, Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.99f ? Vector3.forward : Vector3.up)); t.localScale = new Vector3(r * 2f, r * 2f, to - from); }
        void OnDestroy() { Ribbon(1f); NoPicture(); foreach (var o in new Object[] { mulMat, airMat, castMat, quad, box, lut, S }) if (o) Destroy(o); if (I == this) I = null; }

        // ---- the panel: its own small button under CrashWatch's "Watcher" button; the sliders change the Play copy only ----
        bool open; Vector2 scroll; Vector2 areaAt;
        public bool PanelOpen => open; public float ScreenH { get; private set; }
        public readonly System.Collections.Generic.Dictionary<string, Rect> ButtonAt = new System.Collections.Generic.Dictionary<string, Rect>(); // where each button is on the screen, y down
        bool wasFree; string hit; // the click is read on the Input System's mouse, as the Watcher panel does: free cursor only (as the last frame left it: the walker re-locks on a click)
        void Update()
        {
            var ms = UnityEngine.InputSystem.Mouse.current; if (ms != null && wasFree && ms.leftButton.wasPressedThisFrame)
            {
                var m = ms.position.ReadValue(); var p = new Vector2(m.x, Screen.height - m.y);
                foreach (var kv in ButtonAt) if ((kv.Key == "panel" || open) && kv.Value.Contains(p)) { hit = kv.Key; break; }
                if (hit == "panel") { open = !open; hit = null; }
            }
            wasFree = Cursor.lockState != CursorLockMode.Locked;
        }
        bool Btn(string key, string text)
        {
            var r = GUILayoutUtility.GetRect(new GUIContent(text), GUI.skin.button); GUI.Box(r, text, GUI.skin.button); if (Event.current.type != EventType.Repaint) return false;
            ButtonAt[key] = new Rect(r.position + areaAt - scroll, r.size); if (hit != key) return false; hit = null; return true;
        }
        void OnGUI()
        {
            if (!S) return; var b = new Rect(Screen.width - 112f, 74f, 100f, 26f);
            if (!GE.Survival.Core.OldHud.Tests)
            {
                ButtonAt.Clear();
                return;
            }
            ScreenH = Screen.height; ButtonAt["panel"] = b; GUI.Box(b, open ? "Light: close" : "Beam light", GUI.skin.button); if (!open) return;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            var r = new Rect(Screen.width - 400f, 172f, 388f, Mathf.Min(430f, Screen.height - 190f)); GUI.Box(r, ""); areaAt = new Vector2(r.x + 8f, r.y + 6f); GUILayout.BeginArea(new Rect(r.x + 8f, r.y + 6f, r.width - 16f, r.height - 12f)); scroll = GUILayout.BeginScrollView(scroll);
            float Row(string n, float v, float lo, float hi) { GUILayout.BeginHorizontal(); GUILayout.Label($"{n}  {v:0.00}", GUILayout.Width(210f)); v = GUILayout.HorizontalSlider(v, lo, hi); GUILayout.EndHorizontal(); return v; }
            if (Btn("lock", S.onHim ? "RELEASE (back to the search)" : "LOCK ON NOW")) S.onHim = !S.onHim;
            if (Btn("block", "Light goes out behind walls, rock, roofs: " + (S.blocker ? "ON" : "off"))) S.blocker = !S.blocker; GUILayout.Label($"{(Blocked ? "something hides him from the eye" : "clear to the eye")}{(UnderRoof ? "; under a roof, no dimming" : "")}");
            if (Btn("auto", "TEST: lock by itself in the search light: " + (S.autoLock ? "ON" : "off"))) { S.autoLock = !S.autoLock; if (!S.autoLock && auto) S.onHim = false; }
            GUILayout.Label(S.onHim ? auto ? $"locked by itself; outside the light {OutFor:0.0} s{(Seen ? "" : ", a hill hides him")}" : "locked by the button" : $"searching; in the search light {InFor:0.0} s");
            S.autoInS = Row("Self-lock after, s in the light", S.autoInS, 0f, 10f); S.autoOutS = Row("Lets go after, s outside it", S.autoOutS, 0f, 20f); S.followMps = Row("It follows him at, m/s", S.followMps, 1f, 5f); S.autoShare = Row("Search light counts to, share", S.autoShare, 0.1f, 1f);
            S.lockInS = Row("Lock-on: seconds to narrow", S.lockInS, 0.05f, 5f); S.lockOutS = Row("Release: seconds to fade", S.lockOutS, 0.05f, 5f);
            S.litInside = Row("Lit strength inside the pool", S.litInside, 0f, 6f); S.foundDim = Row("World dimming on lock (day)", S.foundDim, 0f, 0.9f);
            S.radiusM = Row("Light radius, m", S.radiusM, 1f, 60f); S.edge = Row("Soft edge", S.edge, 0.02f, 1f); S.core = Row("Bright middle, size", S.core, 0.1f, 2f); S.rim = Row("Light left near the rim", S.rim, 0f, 1f); S.relief = Row("Lit side against dark side", S.relief, 0f, 1f); S.shadowDark = Row("Day: shadows darker by", S.shadowDark, 0f, 0.8f); S.shadowSoftM = Row("Shadow edge, soft, m", S.shadowSoftM, 0f, 0.3f); { GUILayout.BeginHorizontal(); GUILayout.Label($"Shadow picture, pixels  {S.shadowPx}", GUILayout.Width(210f)); S.shadowPx = 1 << Mathf.RoundToInt(GUILayout.HorizontalSlider(Mathf.Log(S.shadowPx, 2f), 8f, 11f)); GUILayout.EndHorizontal(); } S.smooth = GUILayout.Toggle(S.smooth, " Smooth light on footprints (off = all as approved 12-24)"); if (S.smooth) S.smoothBody = GUILayout.Toggle(S.smoothBody, " ... and on him, machines and the rest (off = those as approved)");
            S.dayTint = Row("Day: colour on snow", S.dayTint, 0f, 1f); S.daySurround = Row("Day: darker round it", S.daySurround, 0f, 0.8f); S.surroundReach = Row("Day: dark ring reach", S.surroundReach, 1.1f, 4f);
            S.foundInS = Row("Found: seconds to dim", S.foundInS, 0.05f, 10f); S.foundOutS = Row("Found: seconds to come back", S.foundOutS, 0.05f, 10f);
            S.dayGain = Row("Day: pool brightness", S.dayGain, 0.5f, 2f); S.dayLift = Row("Day: light on him, rock, trees", S.dayLift, 0f, 1f); S.nightLight = Row("Night: brightness", S.nightLight, 0f, 2f);
            S.cutDay = Row("Seen through fog, day", S.cutDay, 0f, 1f); S.cutNight = Row("Seen through fog, night", S.cutNight, 0f, 1f);
            S.airDay = Row("Lit air, day", S.airDay, 0f, 1f); S.airNight = Row("Lit air, night", S.airNight, 0f, 1f); S.airBlizzard = Row("Lit air, blizzard", S.airBlizzard, 0f, 1f); S.airBlizzardNear = Row("Lit air, blizzard, near", S.airBlizzardNear, 0f, 1f); S.farDay = Row("Shaft at 1 km, brighter, day", S.farDay, 1f, 5f); S.farNight = Row("Shaft at 1 km, brighter, night", S.farNight, 1f, 5f); S.shaftDay = Row("Shaft from afar, day", S.shaftDay, 0f, 1f); S.shaftNight = Row("Shaft from afar, night", S.shaftNight, 0f, 1f); S.shaftMinDeg = Row("Shaft, never thinner than, deg", S.shaftMinDeg, 0f, 3f); S.airUpM = Row("Shaft, height up the beam, m", S.airUpM, 10f, 2000f);
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
    }
}
