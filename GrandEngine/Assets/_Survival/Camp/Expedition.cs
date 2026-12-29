using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Camp
{
    // PULL-1 (Lead 12-17, director "yes do it"): the one-day expedition test, built from what exists. Round the camp at the scouted
    // gully mouth: a boulder maze at the foot of the nearest wall (the x2.5 boulders, packed, gaps 0.8-1.5 m), one far light on a
    // pole 150-250 m out that blinks slowly and shows only at night (a glow the fog does not swallow; the land still hides it),
    // one grey box buried 60-100 m out under a snow hump that hums (3D, muffled while buried), dug out by hand (hold Z: scoop the
    // snow ahead, thrown aside), and in it the prize: a lamp (F to take, U on/off) that lights ~9 m round the player.
    // Laid again each time the camp lays its stones (start and R). Numbers are the settings' (guesses unless said).
    public sealed class Expedition : MonoBehaviour
    {
        public CampSettings settings;
        CampRig camp; NightScene ns; WoodFireRig rig; OneRig one; TerrainOne T; ItemsRig items;
        Vector3 glowAt; int laidFor = -1; Transform root; Material glowMat, boxMat; Transform glow; Light farLamp; AudioSource hum; AudioLowPassFilter muffle;
        Light lamp, hand; Transform lampBody; float scoopT, saidT = -99f;
        Transform boxT, lid; Light inner; float openT = -1f; // PLAY-FIX 12-19: the box's lid swings up on opening, a warm light from inside
        public bool BoxAimed { get; private set; }
        public float BoxAimDegNow { get; private set; } = 999f; public float BoxDistNow { get; private set; } = 999f; // for gates
        public float OpenHold { get; private set; }
        public int FScoops { get; private set; }
        // what a gate / probe reads
        public int MazeN { get; private set; }
        public Vector3 MazeAt { get; private set; }
        public Vector3 LightAt { get; private set; }
        public Vector3 BoxAt { get; private set; }
        public float WallDeg { get; private set; }
        public bool Uncovered { get; private set; }
        public bool HasLamp { get; private set; }
        public bool LampOn { get; private set; }
        public int Scoops { get; private set; }
        public float GlowA { get; private set; }
        public float SnowOverBoxM => T && T.Ground != null ? T.Ground.SnowDepth(BoxAt.x, BoxAt.z) - settings.boxSize.y : 0f;
        const float BoxSink = 0.05f;

        // CORE-F-1c: the crosshair on the buried box: F digs or opens it, not the core
        bool OnCross(Ray ray, float pad) => BoxAimed && FKey.Passes(ray, BoxAt + Vector3.up * settings.boxSize.y * 0.5f, settings.boxSize.x * 0.5f + pad);
        void Start() { FKey.CrossHas.Add(OnCross); camp = GetComponent<CampRig>(); ns = GetComponent<NightScene>(); rig = GetComponent<WoodFireRig>(); }

        void LateUpdate()
        {
            if (!settings || !camp || !ns) return;
            if (!one) { one = FindAnyObjectByType<OneRig>(); T = FindAnyObjectByType<TerrainOne>(); items = FindAnyObjectByType<ItemsRig>(); }
            if (LootBoxes.On && !boxes && items && items.Table != null && T) { boxes = gameObject.AddComponent<LootBoxes>(); boxes.Begin(items, T); } // before the land is ready
            if (!one || !T || !T.Ready || T.Ground == null || !ns.Done || one.Valley == null || !one.Valley.Player) return;
            if (!T.Settings || !T.Settings.startSiteOn) { if (root) Destroy(root.gameObject); return; } // the one switch: off = the old camp, no expedition
            // the director (12-17): snow keeps falling, always, at the new site (to show the cold): no clear or calm weather
            if (!ns.Settings.freeDay && one.Snow != null && one.Snow.Weather != null && (one.Snow.Weather.Kind == GE.Survival.Snow.WeatherKind.Clear || one.Snow.Weather.Kind == GE.Survival.Snow.WeatherKind.Calm)) one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Snowfall);
            if (camp.StonesLaid != laidFor && camp.StonesLaid > 0) { laidFor = camp.StonesLaid; Lay(); }
            if (!root) return;
            if (boxDue && CrashPlace != null && CrashPlace().wake is Vector3 wake) { boxDue = false; BoxRoundCrash(wake); }
            if (ns.House && ns.House.gameObject.activeSelf) ns.House.gameObject.SetActive(false); // the one far light is this one
            Glow(); Hum(); Dig(); Lamp(); SteamTick();
        }

        // FREE-DAY-1 landmark rule (director 12-17): every landmark gives something visible on arrival: a few things lie on the snow by
        // the box, and the snow over it is scooped about (disturbed), so the spot reads as dug at before; digging gives more
        // Lead 12-17: laid AFTER the hump (it buried the first scoops and items); the churned patch is darker and ~2 m wide, a few
        // thrown clods on it; the items lie in a tight group on the snow right by the box's end, on the camp side
        void Landmark(Vector3 fromCamp, Vector3 tipAt)
        {
            var away = fromCamp; away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; var side = Vector3.Cross(Vector3.up, away);
            for (int k = 0; k < 5; k++) { float a = k * 72f * Mathf.Deg2Rad; var at = BoxAt + (side * Mathf.Cos(a) + away * Mathf.Sin(a)) * 0.6f; ScoopAt(at, side * (k % 2 == 0 ? 1f : -1f)); }
            Scoops = 0; // the player's own digging counts from here
            Patch(BoxAt - away * 0.3f);
            if (!items || settings.landmarkItems == null) return;
            var near = tipAt - away * 0.9f; near.y = 0f;
            for (int k = 0; k < settings.landmarkItems.Length; k++)
            {
                // PLAY-FIX: beside the box, not in front of it (aimed at the box, hold F took the cobbles)
                var at = new Vector3(near.x, 0f, near.z) + side * ((k % 2 == 0 ? 1f : -1f) * (settings.landmarkSideM + 0.4f * (k / 2))) - away * ((k % 2) * 0.35f); at.y = Surf(at.x, at.z) + settings.patchLiftM;
                var th = items.SetByHand(settings.landmarkItems[k], at, Random.Range(0f, 360f), 0); if (th) LandmarkItems++;
            }
        }
        GameObject patch;
        // the churned snow: a ragged disc laid on the surface as it is now, cooler and darker than the fresh snow, with thrown clods;
        // gone once the player digs here (the real dig shows then)
        void Patch(Vector3 at)
        {
            patch = new GameObject("Dug-at patch"); patch.transform.SetParent(root, false);
            int rings = 6, segs = 28; float R = settings.patchM * 0.5f; var v = new List<Vector3>(); var tri = new List<int>();
            float lift = settings.patchLiftM; // over the far (coarser) ground mesh too, so it reads from ~30 m
            v.Add(new Vector3(at.x, Surf(at.x, at.z) + lift, at.z));
            for (int r = 1; r <= rings; r++) for (int s = 0; s < segs; s++)
            {
                float a = s * Mathf.PI * 2f / segs, rag = r == rings ? 0.75f + 0.45f * Mathf.PerlinNoise(s * 0.61f, 3.3f) : 1f, rr = R * r / rings * rag;
                float x = at.x + Mathf.Cos(a) * rr, z = at.z + Mathf.Sin(a) * rr; v.Add(new Vector3(x, Surf(x, z) + (r == rings ? lift * 0.4f : lift), z));
            }
            for (int s = 0; s < segs; s++) { tri.Add(0); tri.Add(1 + (s + 1) % segs); tri.Add(1 + s); }
            for (int r = 1; r < rings; r++) for (int s = 0; s < segs; s++)
            {
                int a0 = 1 + (r - 1) * segs + s, a1 = 1 + (r - 1) * segs + (s + 1) % segs, b0 = a0 + segs, b1 = a1 + segs;
                tri.Add(a0); tri.Add(a1); tri.Add(b0); tri.Add(a1); tri.Add(b1); tri.Add(b0);
            }
            for (int i = 0; i < v.Count; i++) v[i] -= at; patch.transform.position = at;
            var mesh = new Mesh { name = "dug-at patch" }; mesh.SetVertices(v); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            if (!patchMat) { patchMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "churned snow" }; patchMat.SetColor("_BaseColor", settings.patchColour); patchMat.SetFloat("_Smoothness", 0.05f); }
            patch.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = patch.AddComponent<MeshRenderer>(); mr.sharedMaterial = patchMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var rnd = new System.Random(Mathf.RoundToInt(at.x * 7f + at.z * 13f));
            for (int k = 0; k < 9; k++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, rr = R * (0.55f + 0.5f * (float)rnd.NextDouble()), sz = 0.14f + 0.16f * (float)rnd.NextDouble();
                var p = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * rr; p.y = Surf(p.x, p.z) + settings.patchLiftM + sz * 0.2f;
                var cl = GameObject.CreatePrimitive(PrimitiveType.Sphere); cl.name = "clod"; Destroy(cl.GetComponent<Collider>()); cl.transform.SetParent(patch.transform, true);
                cl.transform.position = p; cl.transform.localScale = new Vector3(sz, sz * 0.55f, sz * 0.8f); cl.transform.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                cl.GetComponent<MeshRenderer>().sharedMaterial = clodMat ? clodMat : (clodMat = ClodMat());
            }
        }
        Material patchMat, clodMat;
        // Lead 12-17: a thin steam wisp from the warm slit, 2-3 m, leaning with the wind; seen by day from 30-60 m, faintly lit by the
        // slit at night; it stops once the lamp is taken
        ParticleSystem steam; ParticleSystem.VelocityOverLifetimeModule steamVel; Light slitLight;
        void Steam(Transform slit)
        {
            var go = new GameObject("Box steam"); go.transform.SetParent(root, false); go.transform.position = slit.position + Vector3.up * 0.05f;
            steam = go.AddComponent<ParticleSystem>(); steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = steam.main; m.loop = true; m.playOnAwake = false; m.startLifetime = new ParticleSystem.MinMaxCurve(3.4f, 4.4f); m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.45f); m.startColor = settings.steamColour; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 200;
            var e = steam.emission; e.rateOverTime = settings.steamRate; var sh = steam.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.06f;
            steamVel = steam.velocityOverLifetime; steamVel.enabled = true; steamVel.space = ParticleSystemSimulationSpace.World;
            steamVel.x = new ParticleSystem.MinMaxCurve(0f, 0f); steamVel.y = new ParticleSystem.MinMaxCurve(0.6f, 0.85f); steamVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var sz = steam.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 4.5f));
            var col = steam.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.75f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var r = go.GetComponent<ParticleSystemRenderer>(); var sd = Shader.Find("Universal Render Pipeline/Particles/Simple Lit");
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f; tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d))); }
            tex.Apply();
            if (sd) { var mat = new Material(sd) { name = "box steam" }; mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.renderQueue = 3000; mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white); r.sharedMaterial = mat; }
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            slitLight = new GameObject("slit light").AddComponent<Light>(); slitLight.transform.SetParent(go.transform, false); slitLight.transform.localPosition = Vector3.up * 0.4f;
            slitLight.type = LightType.Point; slitLight.range = 3f; slitLight.color = new Color(1f, 0.62f, 0.3f); slitLight.intensity = 0f; slitLight.shadows = LightShadows.None;
            steam.Play();
        }
        void SteamTick()
        {
            if (!steam) return;
            if (BoxOpen) { if (steam.isEmitting) steam.Stop(true, ParticleSystemStopBehavior.StopEmitting); if (slitLight) slitLight.enabled = false; return; }
            var w = one && one.Snow ? one.Snow.WindToward * (one.Snow.Weather != null ? one.Snow.Weather.WindMs : 0f) : Vector2.zero; float k = settings.steamWindShare;
            steamVel.x = new ParticleSystem.MinMaxCurve(w.x * k * 0.8f, w.x * k * 1.2f); steamVel.z = new ParticleSystem.MinMaxCurve(w.y * k * 0.8f, w.y * k * 1.2f);
            if (slitLight) slitLight.intensity = settings.slitNightLight * (one && one.Clock != null ? 1f - one.Clock.Light : 0f);
        }
        Material ClodMat() { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "snow clod" }; m.SetColor("_BaseColor", Color.Lerp(settings.patchColour, Color.white, 0.45f)); m.SetFloat("_Smoothness", 0.05f); return m; }
        public int LandmarkItems { get; private set; }
        float H(float x, float z) => T.Gen.Height(x, z);
        float Surf(float x, float z) => T.Ground.SurfaceHeight(x, z);
        static Vector3 Dir(float deg) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0f, Mathf.Cos(deg * Mathf.Deg2Rad));
        static float Off(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a, b));
        float SlopeDeg(float x, float z) { float d = 1.5f, hx = (H(x + d, z) - H(x - d, z)) / (2f * d), hz = (H(x, z + d) - H(x, z - d)) / (2f * d); return Mathf.Atan(Mathf.Sqrt(hx * hx + hz * hz)) * Mathf.Rad2Deg; }
        bool Wet(float x, float z) => T.Gen.WaterLevel(x, z) > T.Gen.Height(x, z) + 0.05f;

        void Lay()
        {
            if (root) Destroy(root.gameObject);
            root = new GameObject("Expedition (PULL-1)").transform; HasLamp = false; LampOn = false; Uncovered = false; Scoops = 0;
            if (lamp) Destroy(lamp.gameObject); if (lampBody) Destroy(lampBody.gameObject); if (hand) Destroy(hand.gameObject);
            var c = ns.Camp;
            // the nearest wall: the bearing whose land rises most within 40 m
            float bestV = -1f; for (int b = 0; b < 32; b++) { var d = Dir(b * 11.25f); float v = 0f; for (float r = 4f; r <= 40f; r += 4f) v = Mathf.Max(v, (H(c.x + d.x * r, c.z + d.z * r) - c.y) / r); if (v > bestV) { bestV = v; WallDeg = b * 11.25f; } }
            Maze(c); FarLight(c); if (boxes) boxes.Clear();
            // BOX-LOOT-1: in the crash world the first box lies round the crash, laid once he has his place there (still in the black); with box.loot off, or with no crash, round the camp as before
            boxDue = boxes && CrashPlace != null && CrashPlace().crash; if (!boxDue) Box(c);
            Debug.Log($"PULL-1 laid: wall at {WallDeg:0} deg; maze {MazeN} boulders at {Flat(MazeAt - c):0} m; far light {Flat(LightAt - c):0} m at {Deg(LightAt - c):0} deg; {(boxDue ? "the box waits for the crash" : $"box {Flat(BoxAt - c):0} m at {Deg(BoxAt - c):0} deg under {SnowOverBoxM * 100f:0} cm of snow")}");
        }
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        static float Deg(Vector3 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, 360f);

        // the maze (Lead 12-17 ruling 4): a cluster 15-20 m across at the foot of the nearest wall, made of dead-end pockets: each pocket is
        // an arc of boulders (open one way) round a small floor; sizes x1.5-x3.5 (on the x2.5 row: k 0.6-1.4), squashed and tilted so they
        // stop reading as half-spheres; neighbours keep 0.8-1.5 m gaps (the walk-through), nothing on the camp, the lying tree or water
        void Maze(Vector3 c)
        {
            MazeN = 0; if (!items) return;
            var rng = new System.Random(T.Seed * 131 + 7); float R() => (float)rng.NextDouble();
            // the middle: toward the wall (then either side of it), the first flat dry spot 14-30 m out
            Vector3 centre = c + Dir(WallDeg + 180f) * settings.mazeAtM; bool found = false;
            foreach (float da in new[] { 0f, 25f, -25f, 50f, -50f, 80f, -80f })
            {
                var wl = Dir(WallDeg + da);
                foreach (float r in new[] { settings.mazeAtM, settings.mazeAtM - 4f, settings.mazeAtM + 4f, settings.mazeAtM - 8f, settings.mazeAtM + 8f })
                { var p = c + wl * r; if (!Wet(p.x, p.z) && SlopeDeg(p.x, p.z) < 22f && Flat(p - c) >= 14f) { centre = p; found = true; break; } }
                if (found) break;
            }
            centre.y = Surf(centre.x, centre.z); MazeAt = centre;
            var placed = new System.Collections.Generic.List<(Vector3 p, float r)>();
            bool Free(Vector3 p, float r)
            {
                if (Flat(p - c) < 9f + r || Wet(p.x, p.z) || SlopeDeg(p.x, p.z) > 38f) return false;
                if (camp.Lying != null && Vector2.Distance(new Vector2(p.x, p.z), Mid(camp.Lying.A, camp.Lying.B)) < Vector3.Distance(camp.Lying.A, camp.Lying.B) * 0.5f + r + 2f) return false;
                foreach (var o in placed) if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(o.p.x, o.p.z)) - o.r - r < settings.mazeGapM.x) return false;
                return true;
            }
            void Put(Vector3 p, float k)
            {
                float sx = Mathf.Lerp(0.85f, 1.25f, R()), sz = Mathf.Lerp(0.85f, 1.25f, R()), sy = Mathf.Lerp(0.55f, 1f, R()), r = settings.mazeHalfM * k * Mathf.Max(sx, sz);
                if (placed.Count >= settings.mazeCount || !Free(p, r)) return;
                p.y = Surf(p.x, p.z); float yaw = R() * 360f;
                var th = items.SetByHand("boulder", p, yaw, 970000 + placed.Count); if (!th) return;
                th.transform.localScale = Vector3.Scale(th.transform.localScale, new Vector3(k * sx, k * sy, k * sz));
                th.transform.rotation = Quaternion.Euler(Mathf.Lerp(-14f, 14f, R()), yaw, Mathf.Lerp(-14f, 14f, R()));
                Cap(th.gameObject);
                placed.Add((p, r));
            }
            float K() => Mathf.Lerp(settings.mazeScale.x, settings.mazeScale.y, R());
            // pockets round the middle, each an arc opening toward the middle (the way in), its floor ~1.6 m across
            int pockets = Mathf.Max(1, settings.mazePockets); float spin = R() * 360f;
            for (int q = 0; q < pockets; q++)
            {
                var pc = centre + Dir(spin + q * 360f / pockets) * settings.mazePocketM; float open = Deg(centre - pc);
                float ang = open + 60f; // the arc runs 240 deg, from open+60 round to open-60
                while (ang < open + 300f)
                {
                    float k = K(), r0 = settings.mazeHalfM * k * 1.05f, rr = settings.mazeFloorM + r0;
                    Put(pc + Dir(ang) * rr, k);
                    float gap = Mathf.Lerp(settings.mazeGapM.x, settings.mazeGapM.y, R());
                    ang += (2f * r0 + gap) / rr * Mathf.Rad2Deg;
                }
            }
            // the rest: loose boulders round the pockets, keeping the gaps
            for (int tries = 0; placed.Count < settings.mazeCount && tries < 600; tries++) Put(centre + Dir(R() * 360f) * Mathf.Lerp(2f, settings.mazeAcrossM * 0.5f, R()), K());
            MazeN = placed.Count;
        }
        // the Lead (12-17): boulders in the rock's grey family with a snow cap on top, not black eggs (the maze's own; the world's boulders are Coder 2's)
        Material greyMat, capMat;
        void Cap(GameObject b)
        {
            var mr = b.GetComponentInChildren<MeshRenderer>(); var mf = mr ? mr.GetComponent<MeshFilter>() : null; if (!mr || !mf || !mf.sharedMesh) return;
            if (!greyMat) { greyMat = new Material(mr.sharedMaterial) { name = "maze boulder grey" }; greyMat.SetColor("_BaseColor", settings.boulderGrey); if (greyMat.HasProperty("_Color")) greyMat.SetColor("_Color", settings.boulderGrey); }
            if (!capMat) { capMat = new Material(mr.sharedMaterial) { name = "maze boulder snow cap" }; capMat.SetColor("_BaseColor", new Color(0.92f, 0.93f, 0.96f)); if (capMat.HasProperty("_Color")) capMat.SetColor("_Color", new Color(0.92f, 0.93f, 0.96f)); if (capMat.HasProperty("_Smoothness")) capMat.SetFloat("_Smoothness", 0.15f); }
            // the ground's snow is lifted toward the day air by its own shader; a Lit boulder is not, so it read near-black: a flat lift as emission
            greyMat.EnableKeyword("_EMISSION"); greyMat.SetColor("_EmissionColor", settings.boulderGrey * settings.boulderLift);
            capMat.EnableKeyword("_EMISSION"); capMat.SetColor("_EmissionColor", new Color(0.92f, 0.93f, 0.96f) * settings.boulderLift * 1.3f);
            mr.sharedMaterial = greyMat;
            var cap = new GameObject("snow cap"); cap.transform.SetParent(mr.transform, false);
            var bb = mf.sharedMesh.bounds; cap.transform.localScale = new Vector3(0.86f, settings.capShare, 0.86f);
            cap.transform.localPosition = new Vector3(bb.center.x * 0.14f, (1f - settings.capShare) * (bb.center.y + bb.extents.y) + bb.extents.y * 0.04f, bb.center.z * 0.14f);
            cap.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh; var cr = cap.AddComponent<MeshRenderer>(); cr.sharedMaterial = capMat; cr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        static Vector2 Mid(Vector3 a, Vector3 b) => new Vector2((a.x + b.x) * 0.5f, (a.z + b.z) * 0.5f);

        // the far light: the nearest distance to the asked one, on a bearing the fire's eye can see over the land, off the wall side
        void FarLight(Vector3 c)
        {
            var eye = c + Vector3.up * 1.7f; float bestS = float.MaxValue; Vector3 best = c + Dir(WallDeg + 180f) * settings.lightM.y;
            for (int b = 0; b < 72; b++)
            {
                float deg = b * 5f; if (Off(deg, WallDeg) < 60f) continue; var d = Dir(deg);
                for (float m = settings.lightM.x; m <= settings.lightM.z; m += 10f)
                {
                    var p = c + d * m; if (Wet(p.x, p.z)) continue; p.y = H(p.x, p.z); var top = p + Vector3.up * (settings.lightPoleM + 0.4f);
                    bool seen = true; for (float t = 6f; t < m - 2f; t += 4f) { var q = Vector3.Lerp(eye, top, t / m); if (H(q.x, q.z) + 0.3f > q.y) { seen = false; break; } }
                    if (!seen) continue;
                    float s = Mathf.Abs(m - settings.lightM.y) + Off(deg, WallDeg + 180f) * 0.2f; if (s < bestS) { bestS = s; best = p; }
                }
            }
            best.y = Surf(best.x, best.z); LightAt = best;
            var g = new GameObject("Far light"); g.transform.SetParent(root, false); g.transform.position = best;
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder); pole.name = "pole"; Destroy(pole.GetComponent<Collider>()); pole.transform.SetParent(g.transform, false);
            pole.transform.localPosition = Vector3.up * settings.lightPoleM * 0.5f; pole.transform.localScale = new Vector3(0.18f, settings.lightPoleM * 0.5f, 0.18f);
            var pm = new Material(lit) { name = "far light pole" }; pm.SetColor("_BaseColor", new Color(0.28f, 0.28f, 0.29f)); pole.GetComponent<MeshRenderer>().sharedMaterial = pm;
            var head = GameObject.CreatePrimitive(PrimitiveType.Cube); head.name = "lamp box"; Destroy(head.GetComponent<Collider>()); head.transform.SetParent(g.transform, false);
            head.transform.localPosition = Vector3.up * (settings.lightPoleM + 0.2f); head.transform.localScale = Vector3.one * 0.45f; head.GetComponent<MeshRenderer>().sharedMaterial = pm;
            var q2 = GameObject.CreatePrimitive(PrimitiveType.Quad); q2.name = "glow (no fog)"; Destroy(q2.GetComponent<Collider>()); glow = q2.transform; glow.SetParent(g.transform, false);
            glow.localPosition = Vector3.up * (settings.lightPoleM + 0.45f); glowAt = glow.position; glow.SetParent(root, true); // drawn along its line of sight (below)
            if (!glowMat) { var sh = Shader.Find("GE/NoFogGlow"); glowMat = sh ? new Material(sh) { name = "far light glow" } : null; }
            var mr = q2.GetComponent<MeshRenderer>(); mr.sharedMaterial = glowMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            var lg = new GameObject("light"); lg.transform.SetParent(g.transform, false); lg.transform.localPosition = Vector3.up * (settings.lightPoleM + 0.2f);
            farLamp = lg.AddComponent<Light>(); farLamp.type = LightType.Point; farLamp.range = 18f; farLamp.color = settings.lightColour; farLamp.shadows = LightShadows.None;
        }

        // the box: 60-100 m out, well round from the light and off the wall, reachable from home, flat; laid on the bare ground under a hump
        LootBoxes boxes; LootBox loot; bool boxDue; public LootBoxes Boxes => boxes; public LootBox Loot => loot;
        /// <summary>BOX-LOOT-1: is this a world with a crash, and where he wakes there (null: not laid yet). Set by LoopScene/World/CrashPlace.cs</summary>
        public static System.Func<(bool crash, Vector3? wake)> CrashPlace;
        public string BoxSpotNote { get; private set; } = "";
        // the first box's place with box.loot on: the same rule as Box (dry, flat, walked to in a straight line, off the far light and the wall), from the crash, on a spot with
        // nothing solid on it. No spot in the ring: a wider one, said as a warning. None at all: no box, said as an error; never a place nobody looked at
        void BoxRoundCrash(Vector3 c)
        {
            float lightDeg = Deg(LightAt - c); var found = new List<(float s, Vector3 p)>(); float from = settings.boxM.x, to = settings.boxM.z, most = Mathf.Max(to, settings.boxWidenM.y); var g = T.Ground;
            while (true)
            {
                found.Clear();
                for (int b = 0; b < 72; b++)
                {
                    float deg = b * 5f; if (Off(deg, lightDeg) < 90f || Off(deg, WallDeg) < 40f) continue; var d = Dir(deg);
                    for (float m = from; m <= to; m += 5f)
                    {
                        var p = c + d * m; p.y = H(p.x, p.z); if (!g.Contains(p.x - 5f, p.z - 5f) || !g.Contains(p.x + 5f, p.z + 5f) || Wet(p.x, p.z) || (T.Gen.Valley != null && T.Gen.Valley.WaterWithin(p.x, p.z, 10f)) || SlopeDeg(p.x, p.z) > 15f || !camp.Reachable(c, p, 2f)) continue;
                        found.Add((Mathf.Abs(m - settings.boxM.y) + Off(deg, lightDeg + 180f) * 0.1f, p));
                    }
                }
                found.Sort((a, b) => a.s != b.s ? a.s.CompareTo(b.s) : a.p.x != b.p.x ? a.p.x.CompareTo(b.p.x) : a.p.z.CompareTo(b.p.z));
                foreach (var f in found)
                {
                    if (Physics.CheckSphere(new Vector3(f.p.x, Surf(f.p.x, f.p.z) + 1.5f, f.p.z), 1.2f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    BoxSpotNote = $"box {Flat(f.p - c):0} m from where he wakes, {found.Count} spots passed the land's rule in {from:0} to {to:0} m";
                    if (from > settings.boxM.x) Debug.LogWarning($"PULL-1 box: no spot within {settings.boxM.z:0} m of the crash passes, the ring was widened: {BoxSpotNote}");
                    Debug.Log("PULL-1 " + BoxSpotNote); BoxAtSpot(c, f.p); return;
                }
                if (to >= most) break; from = to + 5f; to = Mathf.Min(most, to + Mathf.Max(5f, settings.boxWidenM.x));
            }
            BoxSpotNote = $"no box: no spot passes within {most:0} m of the crash"; Debug.LogError("PULL-1 " + BoxSpotNote);
        }
        void Box(Vector3 c)
        {
            float lightDeg = Deg(LightAt - c), mazeDeg = WallDeg; Vector3 best = c + Dir(lightDeg + 180f) * settings.boxM.y; float bestS = float.MaxValue;
            for (int b = 0; b < 72; b++)
            {
                float deg = b * 5f; if (Off(deg, lightDeg) < 90f || Off(deg, mazeDeg) < 40f) continue; var d = Dir(deg);
                for (float m = settings.boxM.x; m <= settings.boxM.z; m += 5f)
                {
                    var p = c + d * m; p.y = H(p.x, p.z); if (Wet(p.x, p.z) || (T.Gen.Valley != null && T.Gen.Valley.WaterWithin(p.x, p.z, 10f)) || SlopeDeg(p.x, p.z) > 15f || !camp.Reachable(p, 2f)) continue;
                    float s = Mathf.Abs(m - settings.boxM.y) + Off(deg, lightDeg + 180f) * 0.1f; if (s < bestS) { bestS = s; best = p; }
                }
            }
            if (bestS == float.MaxValue) Debug.LogWarning($"PULL-1 box: no spot passes the rule round the camp; it lies at ({best.x:0}, {best.z:0}), a place that was not checked (box.loot off keeps today's place)");
            BoxAtSpot(c, best);
        }
        void BoxAtSpot(Vector3 c, Vector3 best)
        {
            var g = T.Ground; float bare = g.SurfaceHeight(best.x, best.z) - g.SnowDepth(best.x, best.z);
            BoxAt = new Vector3(best.x, bare, best.z);
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "Buried box"; box.transform.SetParent(root, false); boxT = box.transform; lid = null; inner = null; openT = -1f;
            box.transform.position = BoxAt + Vector3.up * (settings.boxSize.y * 0.5f - BoxSink); box.transform.rotation = Quaternion.Euler(0f, Deg(best - c) + 20f, 0f); box.transform.localScale = settings.boxSize;
            if (!boxMat) { boxMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "buried box" }; boxMat.SetColor("_BaseColor", new Color(0.46f, 0.465f, 0.47f)); boxMat.SetFloat("_Smoothness", 0.3f); boxMat.SetFloat("_Metallic", 0.1f);
                boxMat.EnableKeyword("_EMISSION"); boxMat.SetColor("_EmissionColor", new Color(0.46f, 0.465f, 0.47f) * settings.boulderLift); } // mid grey in the grey day (Lead 12-17)
            box.GetComponent<MeshRenderer>().sharedMaterial = boxMat;
            if (boxes) loot = boxes.Add(0, settings.boxKind, BoxAt, Mathf.Max(settings.boxSize.x, settings.boxSize.z) * 0.5f + 0.7f, ShowOpen); else loot = null;
            // one small warm glowing slit on its side: it reads as a machine, not a rock (Lead 12-17)
            var slit = GameObject.CreatePrimitive(PrimitiveType.Cube); slit.name = "warm slit"; Destroy(slit.GetComponent<Collider>()); slit.transform.SetParent(box.transform, false);
            slit.transform.localPosition = new Vector3(0.3f, 0.505f, 0f); slit.transform.localScale = new Vector3(0.3f, 0.02f, 0.09f); // on the top face, at the end that stands out (Lead 12-17)
            var sm = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "box slit" }; sm.SetColor("_BaseColor", new Color(1f, 0.62f, 0.28f) * 1.6f);
            var sr = slit.GetComponent<MeshRenderer>(); sr.sharedMaterial = sm; sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // the hump: the box's height + buryM over it, feathered out to the snow as it lies
            float want = settings.boxSize.y + settings.buryM, rIn = Mathf.Max(settings.boxSize.x, settings.boxSize.z) * 0.6f, rOut = rIn + settings.humpFeatherM;
            g.Nearest(BoxAt.x, BoxAt.z, out int ci, out int cj); int n = Mathf.CeilToInt(rOut / g.Cell);
            for (int j = cj - n; j <= cj + n; j++) for (int i = ci - n; i <= ci + n; i++)
            {
                if (!g.InRange(i, j)) continue; float r = Vector2.Distance(new Vector2(i - ci, j - cj) * g.Cell, Vector2.zero); if (r > rOut) continue;
                float cur = g.SnowAt(i, j), tgt = Mathf.Lerp(want, cur, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rIn, rOut, r)));
                if (tgt > cur) g.AddSnow(i, j, tgt - cur);
            }
            // Lead 12-17: one end of the box stands 20-30 cm out of the snow (its slit with it), the rest under the hump
            box.transform.rotation = box.transform.rotation * Quaternion.Euler(0f, 0f, settings.boxTiltDeg);
            var tip = box.transform.TransformPoint(new Vector3(0.5f, 0.5f, 0f)); float outBy = g.SurfaceHeight(tip.x, tip.z) + settings.boxOutM - tip.y;
            box.transform.position += Vector3.up * outBy;
            Landmark(best - c, box.transform.TransformPoint(new Vector3(0.5f, 0f, 0f)));
            Steam(slit.transform);
            // the hum
            var clip = Resources.Load<AudioClip>("Sfx/" + settings.humClip); bool own = clip; if (!clip) clip = Resources.Load<AudioClip>("Sfx/" + settings.humStandIn);
            hum = box.AddComponent<AudioSource>(); hum.clip = clip; hum.loop = true; hum.spatialBlend = 1f; hum.rolloffMode = AudioRolloffMode.Linear;
            hum.minDistance = 3f; hum.maxDistance = settings.humHeardM; hum.dopplerLevel = 0f; hum.pitch = own ? 1f : settings.humStandInPitch; hum.volume = settings.humVol * Sfx.Master;
            muffle = box.AddComponent<AudioLowPassFilter>(); muffle.cutoffFrequency = settings.humBuriedHz;
            if (clip) hum.Play();
            Debug.Log($"PULL-1 hum: {(own ? settings.humClip : settings.humStandIn + $" x{settings.humStandInPitch} pitch (stand-in)")}{(clip ? "" : " MISSING")}");
        }

        void Glow()
        {
            if (!glow || !glowMat) return; var cam = Camera.main; float dark = one.Clock != null ? 1f - one.Clock.Light : 1f;
            float night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.85f, dark));
            float cyc = Mathf.Max(0.5f, settings.blinkOnS + settings.blinkOffS), t = Mathf.Repeat(Time.time, cyc), e = 0.35f; // on blinkOnS with soft 0.35 s edges, then off
            float on = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(t / e, (settings.blinkOnS - t) / e + 1f)));
            GlowA = night * Mathf.Lerp(0.08f, 1f, on);
            var col = settings.lightColour; col.a = settings.glowAlpha * GlowA; glowMat.SetColor("_Color", col);
            glow.gameObject.SetActive(GlowA > 0.01f);
            if (cam)
            {
                // the night camera's far clip can be short (the night fog): draw the glow on the same line of sight inside it, its size kept by angle
                var c = cam.transform.position; var d = glowAt - c; float dist = d.magnitude, put = Mathf.Min(dist, cam.farClipPlane * 0.85f);
                glow.position = c + d / Mathf.Max(0.01f, dist) * put; glow.rotation = Quaternion.LookRotation(d);
                glow.localScale = Vector3.one * Mathf.Max(1.2f, dist * settings.glowSizePerM) * (put / Mathf.Max(0.01f, dist));
            }
            farLamp.intensity = settings.lightIntensity * GlowA; farLamp.enabled = GlowA > 0.02f;
        }

        void Hum()
        {
            if (!hum) return; float over = SnowOverBoxM; Uncovered = over < -0.1f;
            muffle.cutoffFrequency = Mathf.Lerp(muffle.cutoffFrequency, Uncovered ? 6000f : Mathf.Lerp(settings.humBuriedHz * 1.8f, settings.humBuriedHz, Mathf.InverseLerp(0f, settings.buryM, over)), Time.deltaTime * 2f);
            if (BoxOpen) hum.volume = Mathf.MoveTowards(hum.volume, settings.humVol * Sfx.Master * 0.35f, Time.deltaTime * 0.2f); // quieter once the box is open
        }

        // hold Z: scoop the snow at the hands (1.1 m ahead) and throw it aside; slow, by hand
        void Dig()
        {
            var kb = Keyboard.current; if (kb == null || !kb.zKey.isPressed || Time.time < scoopT) return; scoopT = Time.time + settings.scoopS;
            var p = one.Valley.Player.transform; var at = p.position + p.forward * 1.1f; ScoopAt(at, p.right);
            if (patch && Flat(at - BoxAt) < settings.patchM) { Destroy(patch); patch = null; } // the real dig shows from here
        }
        // one scoop at `at`, thrown 1.8 m toward `side` (a probe calls it too). Returns the snow taken, m3-ish (sum of metres)
        public float ScoopAt(Vector3 at, Vector3 side)
        {
            var g = T.Ground; g.Nearest(at.x, at.z, out int ci, out int cj);
            int n = Mathf.CeilToInt(settings.scoopRadiusM / g.Cell); float took = 0f;
            for (int j = cj - n; j <= cj + n; j++) for (int i = ci - n; i <= ci + n; i++)
            {
                if (!g.InRange(i, j) || Vector2.Distance(new Vector2(i - ci, j - cj) * g.Cell, Vector2.zero) > settings.scoopRadiusM) continue;
                took -= g.AddSnow(i, j, -settings.scoopM);
            }
            if (took <= 0.0005f) return 0f;
            var to = at + side * 1.8f; g.Nearest(to.x, to.z, out int ti, out int tj); int cells = 0; for (int j = tj - 1; j <= tj + 1; j++) for (int i = ti - 1; i <= ti + 1; i++) if (g.InRange(i, j)) cells++;
            for (int j = tj - 1; j <= tj + 1; j++) for (int i = ti - 1; i <= ti + 1; i++) if (g.InRange(i, j)) g.AddSnow(i, j, took / Mathf.Max(1, cells));
            Scoops++; Sfx.Play("footstep_deep", at, 0.7f, Random.Range(0.85f, 1.05f)); Throw(at, to); return took;
        }
        // DIG seen (Lead ruling 5): a puff of snow clumps lifts from the scoop and arcs onto the pile
        ParticleSystem puff;
        void Throw(Vector3 from, Vector3 to)
        {
            if (!puff)
            {
                var go = new GameObject("Dig snow puff"); go.transform.SetParent(transform, false); puff = go.AddComponent<ParticleSystem>();
                puff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var m = puff.main; m.playOnAwake = false; m.loop = false; m.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.8f); m.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
                m.startColor = new Color(0.93f, 0.94f, 0.97f, 1f); m.gravityModifier = 1f; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 400;
                var e = puff.emission; e.rateOverTime = 0f; var sh = puff.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.25f;
                var r = go.GetComponent<ParticleSystemRenderer>(); var sd = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (sd) { var mat = new Material(sd); mat.SetColor("_BaseColor", Color.white); r.sharedMaterial = mat; }
            }
            // throw speed for a 0.7 s arc onto the pile (flat distance / time, plus the lift to fall back in that time)
            var d = to - from; float tt = 0.7f; var v = new Vector3(d.x / tt, 0.5f * 9.81f * tt + d.y / tt, d.z / tt);
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = true };
            for (int k = 0; k < 28; k++) { ep.position = from + Vector3.up * 0.1f; ep.velocity = v * Random.Range(0.75f, 1.1f) + Random.insideUnitSphere * 0.8f; puff.Emit(ep, 1); }
        }
        public AudioSource HumSource => hum;
        public float HumCutoff => muffle ? muffle.cutoffFrequency : 0f;

        void Lamp()
        {
            var kb = Keyboard.current; var p = one.Valley.Player.transform;
            float near = Flat(p.position - BoxAt);
            OpenBox(kb, p); LidSwing();
            if (HasLamp && kb != null && kb.uKey.wasPressedThisFrame) SetLamp(!LampOn);
            // FAST-1 (director 12-17): a weak narrow hand light from minute 0 on U, so the night by the fire is not dead time; the box lamp replaces it
            // LIGHT-OFF-1 (director 29 Dec: "We scrap the while thing"): made only with the switch light.hand_from_start on; off, no light, U does nothing before the box lamp
            if (!HandFromStart && !TestHand) return;
            var cam = Camera.main;
            if (!hand && cam)
            {
                hand = new GameObject("Hand light (FAST-1)").AddComponent<Light>(); hand.transform.SetParent(p, false); hand.transform.localPosition = new Vector3(0.2f, 1.3f, 0.25f); // in his hand, aimed where the camera looks (below)
                hand.type = LightType.Spot; hand.range = settings.handRangeM; hand.spotAngle = settings.handConeDeg; hand.innerSpotAngle = settings.handConeDeg * 0.5f;
                hand.intensity = settings.handIntensity; hand.color = settings.lampColour; hand.shadows = LightShadows.None; hand.enabled = false;
            }
            if (hand)
            {
                var f = cam ? cam.transform.forward : p.forward; hand.transform.rotation = Quaternion.LookRotation(Vector3.Lerp(f, Vector3.down, 0.25f).normalized);
                if (TestHand) hand.enabled = true; // probes only
                else if (HasLamp) hand.enabled = false;
                else if (kb != null && kb.uKey.wasPressedThisFrame) { HandOn = !HandOn; hand.enabled = HandOn; Sfx.Play(HandOn ? "lamp_on" : "lamp_off", p.position + Vector3.up, 0.4f); if (HandOn && !handSaid && rig) { rig.Say("the hand light: U on / off", 4f); handSaid = true; } }
            }
        }
        // PLAY-FIX (Lead 12-19, the director found the box by its smoke but did not know how to open it: the dig was hold Z with no
        // hint, then F within 2.6 m). Now aiming at it shows the action like the frozen soldier: buried, "hold F to dig it out" (each
        // scoop throws snow off it, heard as the deep footstep crunch); dug out, "hold F to open it": the lid swings up with a clunk,
        // a warm light spills out and the lamp comes to the hands. Hold Z still digs anywhere.
        void OpenBox(Keyboard kb, Transform p)
        {
            BoxAimed = false; if (BoxOpen || !boxT) { OpenHold = 0f; return; }
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return;
            var top = BoxAt + Vector3.up * settings.boxSize.y;
            BoxDistNow = Flat(p.position - BoxAt); var cf = cam.transform.forward; cf.y = 0f; var tc = top - cam.transform.position; tc.y = 0f;
            BoxAimDegNow = Vector3.Angle(cf, tc); // flat, like the items' aim: the third-person camera looks over the shoulder, so the box at the feet is below its line
            if (BoxDistNow > settings.boxReachM || BoxAimDegNow > settings.boxAimDeg) { OpenHold = 0f; return; }
            BoxAimed = true; bool hold = kb != null && kb.fKey.isPressed && !FKey.CoreOwns;
            if (FKey.CoreOwns) { OpenHold = 0f; if (rig) rig.Say(FKey.CoreWord, 0.3f); return; } // CORE-WORDS-1: this F is the core's, the line says so
            if (!Uncovered)
            {
                OpenHold = 0f;
                if (!hold) { if (rig) rig.Say("a buried box: hold F to dig it out", 0.3f); return; }
                if (rig) rig.Say("digging...", 0.3f);
                if (Time.time >= scoopT) { scoopT = Time.time + settings.scoopS; FKey.Acted(); var side = Vector3.Cross(Vector3.up, (BoxAt - p.position).normalized); if (ScoopAt(BoxAt, Random.value < 0.5f ? side : -side) > 0f) FScoops++; }
                if (patch && Flat(p.position - BoxAt) < settings.patchM + 3f) { Destroy(patch); patch = null; }
                return;
            }
            if (!hold) { OpenHold = 0f; if (rig) rig.Say("the box: hold F to open it", 0.3f); return; }
            OpenHold += Time.deltaTime; if (rig) rig.Say("opening...", 0.3f);
            if (OpenHold >= settings.boxOpenHoldS) { FKey.Acted(); OpenNow(); }
        }
        public void OpenNow()
        {
            if (BoxOpen || !boxT) return; OpenHold = 0f; openT = Time.time; LidOn();
            if (steam) steam.Emit(30);
            Sfx.Play("stone_clack", boxT.position, 1f, 0.55f); if (BoxLamp) Sfx.Play("lamp_on", boxT.position, 0.5f, 0.8f); // a heavy lid clunk, then the lamp's click
            PlayLog.Note($"box opened at {BoxAt.x:0},{BoxAt.z:0}");
            if (boxes && loot != null) boxes.OpenBox(loot); // BOX-LOOT-1: its things fall round it, on the ground
            TakeLamp();
        }
        // a load: the box as the save has it, with no sound and no glow
        void ShowOpen(bool open)
        {
            if (!boxT || open == BoxOpen) return;
            if (open) { openT = Time.time - 60f; LidOn(); return; }
            openT = -1f; if (lid) Destroy(lid.parent.gameObject); if (inner) Destroy(inner.gameObject); lid = null; inner = null; if (steam) steam.Play(); if (slitLight) slitLight.enabled = true; if (hum) hum.volume = settings.humVol * Sfx.Master;
        }
        void LidOn()
        {
            // the lid: a slab on the box's top, hinged on the buried end, swings up ~110 deg over 0.4 s (LidSwing)
            var hinge = new GameObject("Box lid hinge").transform; hinge.SetParent(boxT, false); hinge.localPosition = new Vector3(-0.5f, 0.5f, 0f);
            lid = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; lid.name = "Box lid"; Destroy(lid.GetComponent<Collider>()); lid.SetParent(hinge, false);
            lid.localPosition = new Vector3(0.5f, 0.04f, 0f); lid.localScale = new Vector3(1.02f, 0.08f, 1.02f); lid.GetComponent<MeshRenderer>().sharedMaterial = boxMat;
            inner = new GameObject("Box inner light").AddComponent<Light>(); inner.transform.SetParent(boxT, false); inner.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            inner.type = LightType.Point; inner.color = new Color(1f, 0.62f, 0.3f); inner.range = 3f; inner.intensity = 3f; inner.shadows = LightShadows.None;
        }
        void LidSwing()
        {
            if (openT < 0f || !lid) return; float t = Time.time - openT;
            lid.parent.localRotation = Quaternion.Euler(0f, 0f, 110f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.4f)));
            if (inner) { inner.intensity = 3f * Mathf.Clamp01(1f - (t - 0.3f) / 2.5f); if (inner.intensity <= 0f) { Destroy(inner.gameObject); inner = null; } }
        }
        public static bool HandFromStart; // my-switches light.hand_from_start (CampSheetRows), off
        public static bool BoxLamp; // my-switches light.box_lamp, off (director 29 Dec: "clean slate. We have no light on us"): the box opens and gives no lamp
        public bool BoxOpen => openT >= 0f; // opened, with or without a lamp in it
        public bool HandOn { get; private set; } bool handSaid; public static bool TestHand;
        public Light HandLight => hand;
        public void TakeLamp()
        {
            if (HasLamp || !BoxLamp) return; HasLamp = true; var p = one.Valley.Player.transform;
            lampBody = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; lampBody.name = "Lamp (held)"; Destroy(lampBody.GetComponent<Collider>());
            lampBody.SetParent(p, false); lampBody.localPosition = new Vector3(0.22f, 1.0f, 0.18f); lampBody.localScale = new Vector3(0.12f, 0.18f, 0.12f); lampBody.GetComponent<MeshRenderer>().sharedMaterial = boxMat;
            lamp = new GameObject("Lamp light").AddComponent<Light>(); lamp.transform.SetParent(p, false); lamp.transform.localPosition = new Vector3(0.2f, 1.25f, 0.35f);
            lamp.type = LightType.Point; lamp.range = settings.lampRangeM; lamp.intensity = settings.lampIntensity; lamp.color = settings.lampColour; lamp.shadows = LightShadows.Soft;
            Sfx.Play("pickup_rustle", p.position, 0.6f); if (rig) rig.Say("the lamp: U to light it", 5f);
            SetLamp(true);
        }
        public void SetLamp(bool on) { LampOn = on && HasLamp; if (lamp) lamp.enabled = LampOn; Sfx.Play(LampOn ? "lamp_on" : "lamp_off", one.Valley.Player.transform.position + Vector3.up, 0.6f); }
        void OnDestroy() { FKey.CrossHas.Remove(OnCross); if (root) Destroy(root.gameObject); if (glowMat) Destroy(glowMat); if (boxMat) Destroy(boxMat); }
    }
}
