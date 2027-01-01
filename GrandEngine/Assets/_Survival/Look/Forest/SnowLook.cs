using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Look.Forest
{
    // SNOW-LOOK-2 (Coder 7, 1 Jan 2027, the director: "Snow is really big part of the screen during the day. We should have it beautiful snow").
    // The snow levers of the look bench, each a switch that is OFF (my-switches rows look.snow_*). With all off nothing here runs.
    // NO SECOND SNOW SYSTEM: everything drawn comes from the game's own snow (GroundData: the surface, the loose snow, the born crust, what feet pressed) and the
    // forest's own trees. This class only COPIES a 128 m window of that data round each camera into one small texture the ground shader reads, and keeps it current
    // through GroundData.CellChanged. It draws through the bench's ground shader (Resources/ForestGround.shader), which ForestLook puts in and takes out.
    // Co-op: one window per camera that draws; nothing knows a player.
    public static class SnowLook
    {
        // ---------------- the switches ----------------
        public static bool Form, Blue, Kinds, Contact, Tracks, Sparkle, Blown, Fire, Wells, Drifts, Relief;
        public static bool Any => Form || Blue || Kinds || Contact || Tracks || Sparkle || Blown || Fire || Wells || Drifts || Relief;
        static bool MapAny => Form || Kinds || Tracks || Wells || Drifts || Blown;
        public static void AllOff() { Form = Blue = Kinds = Contact = Tracks = Sparkle = Blown = Fire = Wells = Drifts = Relief = false; }

        // ---------------- the numbers ----------------
        public static float FormAmt = 1f, BlueAmt = 1f, KindsAmt = 1f, ContactAmt = 1f, TracksAmt = 1f, SparkleAmt = 0.35f, BlownAmt = 1f, FireAmt = 1f, WellsAmt = 1f, DriftsAmt = 1f;
        public static float ReliefWindTowardDeg = 90f;               // the PREVAILING wind that carved the relief blows toward this compass yaw (the born snow's own 90: a west wind). Fixed: a passing front's veer must not turn the lumps
        public static float GrainLit = 0.4f, GrainShade = 1.5f;     // pass 3c: the grain's strength in lit white snow, and in shade (1 = pass 3b's, the same everywhere)
        public static float BumpAmt = 2f;                            // the bumps' strength alone (1 = pass 3c, 2 = pass 3d: "I want the bump higher"; the grain and the whiter step do not follow it)
        public static float LineAmt = 1f;                            // pass 3d: the fine drift lines on the bumps' upwind flanks (0 = none, as pass 3c)
        public static float ReliefWhiter = 0.07f;                    // pass 3c: the lit snow a step brighter (share of its own light)
        public static float ReliefAmt = 1f;                          // pass 3: the surface relief (lumps, ridges, fine bump)
        public static float BlownFromMs = 4f, BlownFullMs = 13f;   // blown snow starts to creep at this wind and is a full running layer at this, m/s
        public static float LiftFromMs = 8f, LiftFullMs = 13f;     // above this the wind lifts it off the ground: the upper sheet (40 cm) comes in
        /// <summary>THE ONE CALL for "the wind at a place", m/s toward (world). Today it is the world's one wind everywhere. A local wind (the searcher's downwash) would be added HERE; not wired.</summary>
        /// WIND SYSTEM step 1: the world wind is now SHAPED BY THE LAND (WindField: slack in a lee, faster on a crest, turned along a steep face). It asks the world's
        /// ground, not a camera: any code may ask at any place, for any player. Ground is set by whoever owns the ground (today: the first camera draw; see HANDOVER).
        public static GroundData Ground; public static bool FieldOn = true;
        public static float HighAmt = 0f; // was 1.8: the raised sheet read as plastic film from the side (run g11). Kept as a row, at 0.
        public static bool Streamers = true; public static float StreamLenM = 7f, StreamTopM = 1.1f; public static bool RingWall; /* the rim wall as one surface (SnowWindRing): OFF since g12, it read as glassy ribbon walls; the streamers make the rim now */ // step 2: height from separate ribbons. A full gale's ribbons run up to StreamTopM over the ground (waist), a fresh wind's to a third of it; at a face or a lip up to 4 times                          // step 2 first cut: in a gust a full wind lifts the running layers by this many times their own height (12 cm to knee, 40 cm to waist)
        public static float LastFieldMs { get; private set; }
        /// <summary>THE COST RUN only: parts of the drawn wind left out (1 the sheet, 2 the near plumes, 4 the streamers, 8 the far plumes), so each can be timed by its absence. 0 in the game.</summary>
        public static int BenchSkip;
        /// <summary>THE COST RUN only: make every camera's wind field (and blocker map) again now; the time is in LastFieldMs and LastCoverMs.</summary>
        public static void BenchRefill() { if (Ground == null) return; foreach (var w in wins.Values) if (w.Ready && w.Row < 0) { FieldStart(w, w.I0, w.J0); FieldStep(w, Ground, 1e9f); FieldSwap(w); w.CoverOff = true; CoverTick(w, Ground, 1e9f); } }
        static readonly int idField = Shader.PropertyToID("_GES_Field"), idHigh = Shader.PropertyToID("_GES_High");
        /// <summary>The trunks take wind off the ground (WindField.Trunks). OFF until it has run once on the bench: the code is written, not yet seen.</summary>
        public static bool TreesIn; static readonly List<ForestTree> askTrees = new List<ForestTree>(); static float[] shadePx;
        public static Vector3 WindAt(Vector3 place)
        {
            var w2 = FieldOn && Ground != null ? WindField.Vector(Ground, wind, windMs, place.x, place.z) : wind * windMs;
            if (FieldOn && TreesIn) { var view = DeadForestView.I; if (view && view.Forest != null) { askTrees.Clear(); view.Near(place.x, place.z, WindField.TrunkLeeM + 2f, askTrees); w2 *= WindField.TrunkShade(askTrees, wind, place.x, place.z); } }
            bool walls = FieldOn && WindBlock.On && WindBlock.Boxes.Count > 0 && Ground != null; // BUILDINGS BLOCK THE WIND: the same rule the drawn map is made of
            if (walls) { var br = WindBlock.At(Ground, wind, place.x, place.z); float cs = Vector2.Dot(wind, br.Dir), sn = wind.x * br.Dir.y - wind.y * br.Dir.x; w2 = new Vector2(w2.x * cs - w2.y * sn, w2.x * sn + w2.y * cs) * br.Share; } // DEFLECTION: the turned direction and the corner speed reach every body, fire and flake that asks
            var w = new Vector3(w2.x, 0f, w2.y);
            foreach (var l in LocalWinds) { var d = new Vector3(place.x - l.At.x, 0f, place.z - l.At.z); float r = d.magnitude, rn = r / Mathf.Max(0.1f, l.RadiusM); if (rn < 3f && r > 0.01f) w += d / r * (l.Ms * Mathf.SmoothStep(0f, 1f, (rn - 0.2f) / 0.8f) * (1f - Mathf.SmoothStep(0f, 1f, (rn - 1f) / 2f)) * (walls ? WindBlock.At(Ground, new Vector2(d.x, d.z) / r, place.x, place.z).Share : 1f)); }
            return w;
        }
        // THE LIGHT SNOW (row look.snow_light, OFF): the ground's noise is read from a 256 x 256 picture of random numbers (made once from a fixed seed: the same on
        // every machine, co-op safe) instead of worked out per pixel. The look's sizes and strengths are the same; the places of the bumps differ.
        public static bool Light; static Texture2D noise; static bool lightOn; static readonly int idNoise = Shader.PropertyToID("_GES_Noise");
        static void LightNow(bool on)
        {
            if (on == lightOn) return; lightOn = on;
            if (on)
            {
                if (!noise)
                {
                    noise = new Texture2D(256, 256, TextureFormat.R16, false, true) { name = "snow noise (bench)", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                    var px = new ushort[256 * 256]; uint s = 0x9E3779B9u; for (int k = 0; k < px.Length; k++) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; px[k] = (ushort)(s >> 16); }
                    noise.SetPixelData(px, 0); noise.Apply(false, true);
                }
                Shader.SetGlobalTexture(idNoise, noise); Shader.EnableKeyword("_GES_LIGHT");
            }
            else Shader.DisableKeyword("_GES_LIGHT");
        }
        public static float PlumeFromMs = 6f, PlumeFullMs = 13f;   // wind second pass: plumes torn up off lips start at this wind and are full at this, m/s
        public static float PlumeLenM = 4.5f, PlumeHighM = 1.3f;   // a full plume's length downwind and its height (each plume 0.6 to 1.4 of it)
        static Mesh Ribbons(int g, string name)
        {
            const int seg = 4; var v = new List<Vector3>(); var id = new List<Vector2>(); var tri = new List<int>();
            for (int j = 0; j < g; j++) for (int i = 0; i < g; i++)
            {
                int b = v.Count;
                for (int q = 0; q <= seg; q++) { v.Add(new Vector3(q / (float)seg, -1f, 0f)); v.Add(new Vector3(q / (float)seg, 1f, 0f)); id.Add(new Vector2(i - g / 2, j - g / 2)); id.Add(new Vector2(i - g / 2, j - g / 2)); }
                for (int q = 0; q < seg; q++) { int a = b + q * 2; tri.Add(a); tri.Add(a + 1); tri.Add(a + 2); tri.Add(a + 2); tri.Add(a + 1); tri.Add(a + 3); }
            }
            var m = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(v); m.SetUVs(0, id); m.SetTriangles(tri, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f); return m;
        }
        static Mesh stream; static MaterialPropertyBlock streamBlock, wallBlock, wallFar;
        static Mesh plume; static Material plumeMat; static MaterialPropertyBlock plumeBlock, plumeFar, plumeFar2; static readonly int idPlumeC = Shader.PropertyToID("_GES_PlumeC"); static readonly int idPlume = Shader.PropertyToID("_GES_Plume"), idPlumeB = Shader.PropertyToID("_GES_PlumeB");
        public static bool FarPlumes = true; public static float FarLenM = 12f, FarHighM = 2f; // a far plume's base length and height; at a full lip 2.5 and 4 times that
        // ---------------- LOCAL WINDS (the Lead, 1 Jan: the searcher's downwash) ----------------
        /// <summary>The shape of a local wind. Outward = a downwash: it blows out from under the source along the ground, strongest at the rim. (A blast is not built yet.)</summary>
        public enum WindShape { Outward }
        /// <summary>One local wind. At = where the SOURCE is (world; only x and z are used, the snow under it is found from the ground). RadiusM = the radius of its disc
        /// (a 12 m rotor: 6). Ms = the wind it makes AT THE GROUND at the rim, m/s (the caller lowers it with height; 13 = a full running layer).</summary>
        public sealed class LocalWind { public Vector3 At; public float RadiusM = 6f, Ms = 14f; public WindShape Shape;
            /// <summary>The source's height over the ground, m (0 = not said). The lower it comes, the higher the wall of snow at its rim: at one radius up or less 1.5 times, at three radii 0.4 times.</summary>
            public float HeightM; internal float Wall => HeightM <= 0f ? 1f : Mathf.Lerp(1.5f, 0.4f, Mathf.Clamp01((HeightM - RadiusM) / (2f * RadiusM))); }
        /// <summary>WORLD STATE, co-op neutral: every local wind that blows now. Other code adds its own LocalWind, moves its At each frame, and removes it when it stops.
        /// Nothing here knows a player. The four nearest each camera are drawn.</summary>
        public static readonly List<LocalWind> LocalWinds = new List<LocalWind>();
        static float runD, localRun; static Vector2 gustV; static readonly Dictionary<Camera, Vector4> pivs = new Dictionary<Camera, Vector4>(); static readonly Vector4[] lwArr = new Vector4[4]; static readonly float[] lwWall = new float[4];
        /// <summary>look.snow_gale_floor: in a gale the ground drift never drops to nothing between gusts (a steady floor with the gusts on top). OFF by default: the slope gale was approved without it.</summary>
        public static bool GaleFloor;
        /// <summary>look.snow_aloft: the height of blown snow follows the wind's speed on ONE curve (AloftMs -> AloftTopM), and a second set of streamers lives in its upper half. OFF: the gale he approved stays as it is.
        /// In life: drifting snow creeps within about 10 cm of the ground; as the wind grows the grains are carried up, and blowing snow is by definition raised above eye height, dense low and thinning upward. (The Lead's facts, not checked by me.)</summary>
        public static bool Aloft;
        /// <summary>look.snow_aloft_haze: a thin grainy haze of moving snow between the streamers, clear within 4 m of the eye and thickening to 20 m. OFF. The risky part for look and cost.</summary>
        public static bool AloftHaze;
        /// <summary>THE CURVE, the director's to tune: wind m/s -> the top of the blown snow, m. NEEDS A HOOK: these belong in a data row of the sheet; my switch rows carry only on/off.</summary>
        public static float[] AloftMs = { 6f, 10f, 14f, 20f }, AloftTopM = { 0.2f, 0.5f, 2.5f, 5f };
        /// <summary>look.snow_aloft_high: the SECOND set of heights for the same four speeds (the director, 1 Jan, on the first set: "I think wind this strong can even be higher"). The Lead's starting numbers, his to tune. OFF = the first set.</summary>
        public static bool AloftHigh; public static float[] AloftTopHighM = { 0.2f, 1f, 4f, 8f };
        public static float AloftTop(float ms)
        {
            var a = AloftMs; var b = AloftHigh ? AloftTopHighM : AloftTopM; if (ms <= a[0]) return b[0] * Mathf.Clamp01(ms / Mathf.Max(a[0], 0.1f));
            for (int k = 1; k < 4; k++) if (ms < a[k]) return Mathf.Lerp(b[k - 1], b[k], (ms - a[k - 1]) / Mathf.Max(a[k] - a[k - 1], 0.01f));
            return b[3];
        }
        static MaterialPropertyBlock streamHi, streamHaze; static readonly int idAloftMs = Shader.PropertyToID("_GES_AloftMs"), idAloftTop = Shader.PropertyToID("_GES_AloftTop"), idAloftK = Shader.PropertyToID("_GES_AloftK");
        /// <summary>look.snow_wall_ribbons: snow meeting a wall drawn as travelling ribbons (batch 6; g24: reads as rags). ON so the picture stays as run g24 until the puffs are judged.</summary>
        public static bool WallRibbons = true;
        /// <summary>look.snow_wall_puffs: snow meeting a wall drawn as soft round puffs that start in the ground drift, climb the face, roll back or go over the top. OFF: not yet run.</summary>
        public static bool WallPuffs;
        /// <summary>look.snow_wall_ramp: the ordinary streamers rise before a windward face, go over its top edge and drop behind it; a stronger stream off each end. No separate wall pass is drawn. OFF = today.</summary>
        public static bool WallRamp;
        static MaterialPropertyBlock puffNear, puffFar;
        static GE.Survival.Snow.SnowRig coldRig; static float nextWalls; static readonly int idCover = Shader.PropertyToID("_GES_Cover"), idTurn = Shader.PropertyToID("_GES_Turn"), idCoverOn = Shader.PropertyToID("_GES_CoverOn");
        static readonly int idRun = Shader.PropertyToID("_GES_Run"), idPiv = Shader.PropertyToID("_GES_Piv"), idLW = Shader.PropertyToID("_GES_LW"), idLWWall = Shader.PropertyToID("_GES_LWWall");
        public static float BenchWindMs = -1f; // the bench holds the ground wind's speed for a clip; -1 = the weather's own
        static float windMs; static Mesh sheet; static Material sheetMat; static MaterialPropertyBlock sheetLow, sheetHigh; static Mesh ring; static Material ringMat; static readonly MaterialPropertyBlock[] ringBlock = new MaterialPropertyBlock[4]; static readonly int idRing = Shader.PropertyToID("_GES_Ring"); const float SheetHalf = 24f;
        static readonly int idSheet = Shader.PropertyToID("_GES_Sheet");
        public static int RowsADraw = 64;                           // rows of a new window copied per draw of its camera (256 = at once; the bench sets it)
        const int N = 256, NF = 512;                                // the window: N points of the ground grid a side; the trees' feet at twice that
        /// <summary>What the copying cost on the processor: the last whole window, ms (summed over its draws), and how many were made</summary>
        public static float LastWindowMs { get; private set; }
        public static float LastFeetMs { get; private set; }
        public static int Windows { get; private set; }

        static readonly int idCarve = Shader.PropertyToID("_GES_Carve"), idA = Shader.PropertyToID("_GES_A"), idB = Shader.PropertyToID("_GES_B"), idC = Shader.PropertyToID("_GES_C"), idD = Shader.PropertyToID("_GES_D"), idMap = Shader.PropertyToID("_GES_Map"), idFeet = Shader.PropertyToID("_GES_Feet"),
            idWin = Shader.PropertyToID("_GES_MapWin"), idF0 = Shader.PropertyToID("_GES_Fire0"), idF1 = Shader.PropertyToID("_GES_Fire1"), idFC0 = Shader.PropertyToID("_GES_FireCol0"), idFC1 = Shader.PropertyToID("_GES_FireCol1");

        sealed class Win
        {
            public Texture2D Tex, Feet, Field, Cover, Turn; public Color32[] CoverPx, CoverTmp, TurnPx, TurnTmp; public List<WindBox>[] Buck; public bool[] BuckStale; public bool CovProv, CovUpOwed; public int CovUpN; public int CoverVer = -1, CovDRow; /* CovDRow: how many POINTS of the first square on the list are made (it was rows) */ public bool CoverAny, CoverOff = true, FDone; public Vector2 CoverWind; public float CovMs, FMs; public readonly List<RectInt> CovDirty = new List<RectInt>();
            public float[] FieldPx, Cross, FieldNext, CrossNext; public int FRow = -1, FI0, FJ0; public Vector2 FWind; public bool FTrees; public Vector2 FieldWind; public bool FieldTrees; public float[] Cur = new float[N * N * 4], Next = new float[N * N * 4]; public float[] FeetPx;
            public int I0, J0, NI0, NJ0, Row = -1; public bool Ready, Dirty, FeetIn; public float NextApply, Ms; public Vector2 Wind;
        }
        static readonly Dictionary<Camera, Win> wins = new Dictionary<Camera, Win>(); static readonly List<Camera> dead = new List<Camera>();
        static GroundData data; static Vector2 wind = Vector2.right; static readonly List<ForestTree> trees = new List<ForestTree>();

        /// <summary>Once a frame, from ForestLook (which lives while any lever of the bench is on)</summary>
        public static void Frame(Vector2 windToward, float ms)
        {
            wind = windToward; if (BenchWindMs >= 0f) ms = BenchWindMs; windMs = ms; LightNow(Light && Any);
            if (Any && FieldOn && WindBlock.On && Time.unscaledTime >= nextWalls)
            {   // the walls the cold's shelter rays meet (SnowRig.ExtraWalls, Coder 4's; READ ONLY) are the wind's walls too, so cold and wind agree
                if (!coldRig) coldRig = Object.FindAnyObjectByType<GE.Survival.Snow.SnowRig>(); nextWalls = Time.unscaledTime + (coldRig ? 0.5f : 3f);
                if (coldRig) WindBlock.Walls(coldRig.ExtraWalls, coldRig.ExtraShare);
            }
            float dt = Time.deltaTime; runD += Mathf.Max(3f, ms * 0.75f) * dt; gustV += wind * (ms * 0.8f * dt); localRun += 9f * dt; // the snow runs a little slower than the wind that carries it
            Shader.SetGlobalVector(idRun, new Vector4(runD, gustV.x, gustV.y, localRun));
            float blown = Blown ? BlownAmt * Mathf.Clamp01((ms - BlownFromMs) / Mathf.Max(0.1f, BlownFullMs - BlownFromMs)) : 0f;
            Shader.SetGlobalVector(idA, new Vector4(Form ? FormAmt : 0f, Blue ? BlueAmt : 0f, Kinds ? KindsAmt : 0f, Contact ? ContactAmt : 0f));
            Shader.SetGlobalVector(idB, new Vector4(Tracks ? TracksAmt : 0f, Sparkle ? SparkleAmt : 0f, blown, Fire ? FireAmt : 0f));
            { var cv = WorldCompass.Toward(ReliefWindTowardDeg, 0f); Shader.SetGlobalVector(idCarve, new Vector4(cv.x, cv.z, Relief ? GrainLit : 1f, Relief ? GrainShade : 1f)); Shader.SetGlobalVector(idD, new Vector4(Relief ? ReliefWhiter : 0f, BumpAmt, Relief ? LineAmt : 0f, 0f)); }
            Shader.SetGlobalVector(idC, new Vector4(Wells ? WellsAmt : 0f, Drifts ? DriftsAmt : 0f, Relief ? ReliefAmt : 0f, MapAny ? 1f : 0f));
            if (!Any) Release();
        }

        /// <summary>Just before a camera draws: its window of the snow, and the two fires nearest it</summary>
        public static void Camera(Camera cam, GroundData ground, List<Light> fires)
        {
            if (cam.cameraType != CameraType.Game) return;
            var at = cam.transform.position;
            {   // the wind frame pivots on this camera: walking adds to it (nothing swims), a turn of the wind turns the streamers round the eye
                var p = new Vector2(at.x, at.z); var ac = new Vector2(-wind.y, wind.x);
                if (!pivs.TryGetValue(cam, out var pv)) pv = new Vector4(p.x, p.y, Vector2.Dot(p, ac), Vector2.Dot(p, wind));
                else { var d = p - new Vector2(pv.x, pv.y); pv = new Vector4(p.x, p.y, pv.z + Vector2.Dot(d, ac), pv.w + Vector2.Dot(d, wind)); }
                pivs[cam] = pv; Shader.SetGlobalVector(idPiv, pv);
            }
            int nLocal = 0;
            {   // the four local winds nearest this camera
                for (int k = 0; k < 4; k++) lwArr[k] = Vector4.zero;
                if (Blown) foreach (var l in LocalWinds)
                {
                    if (l == null || l.Ms <= 0f || l.RadiusM <= 0f) continue; float d = new Vector2(l.At.x - at.x, l.At.z - at.z).magnitude; if (d > 3f * l.RadiusM + SheetHalf) continue;
                    var v = new Vector4(l.At.x, l.At.z, l.RadiusM, BlownAmt * l.Ms / Mathf.Max(0.1f, BlownFullMs)); int slot = nLocal < 4 ? nLocal++ : -1;
                    if (slot < 0) { float worst = d; for (int k = 0; k < 4; k++) { float dk = new Vector2(lwArr[k].x - at.x, lwArr[k].y - at.z).magnitude; if (dk > worst) { worst = dk; slot = k; } } }
                    if (slot >= 0) { lwArr[slot] = v; lwWall[slot] = l.Wall; }
                }
                Shader.SetGlobalVectorArray(idLW, lwArr); Shader.SetGlobalFloatArray(idLWWall, lwWall); // the rim's height goes to the streamers (the rim wall is made of them since g13)
            }
            // the two fires nearest this camera (the glazed ring by the fire)
            Light a = null, b = null; float da = 60f * 60f, db = da;
            if (Fire) foreach (var l in fires) { if (!l || !l.isActiveAndEnabled || l.intensity <= 0f) continue; float d = (l.transform.position - at).sqrMagnitude; if (d < da) { b = a; db = da; a = l; da = d; } else if (d < db) { b = l; db = d; } }
            SetFire(idF0, idFC0, a); SetFire(idF1, idFC1, b);

            if (!MapAny || ground == null) { Shader.SetGlobalVector(idWin, Vector4.zero); Shader.SetGlobalVector(idCoverOn, Vector4.zero); return; }
            Ground = ground; if (data != ground) { if (data != null) data.CellChanged -= Changed; data = ground; data.CellChanged += Changed; foreach (var w0 in wins.Values) { w0.Ready = false; w0.Row = -1; } }
            if (!wins.TryGetValue(cam, out var w)) { wins[cam] = w = new Win(); Windows++; }
            int ci = Mathf.RoundToInt((at.x - ground.Origin.x) / ground.Cell), cj = Mathf.RoundToInt((at.z - ground.Origin.y) / ground.Cell);
            int far = Mathf.Max(Mathf.Abs(ci - (w.I0 + N / 2)), Mathf.Abs(cj - (w.J0 + N / 2)));
            float budget = RowsADraw >= N && !BenchSpread ? 1e9f : StepMs; frameWork = 0f;
            if (w.Row < 0 && (!w.Ready || far * ground.Cell > 24f || (Wells && Vector2.Dot(w.Wind, wind) < 0.9f))) { w.NI0 = ci - N / 2; w.NJ0 = cj - N / 2; w.Row = 0; w.Ms = 0f; w.FRow = -1; w.FDone = false; }
            if (w.Row >= 0) Copy(w, ground, budget);
            else if (w.Ready)
            {
                if (w.FRow < 0 && FieldOn && (Vector2.Dot(w.FieldWind, wind) < 0.985f || w.FieldTrees != TreesIn)) FieldStart(w, w.I0, w.J0);
                if (w.FRow >= 0) { if (FieldStep(w, ground, budget)) FieldSwap(w); }
                else if (w.FeetIn != Wells) Feet(w, ground); // the wells' switch was thrown: the trees' feet are drawn in or wiped
                if (FieldOn && (frameWork <= 0f || budget > 1e8f)) CoverTick(w, ground, budget); // a wall was built or broken, or the wind turned
            }
            if (frameWork > 0f) { LastSteps++; if (frameWork > LastStepMs) LastStepMs = frameWork; }
            if (w.Ready && w.Dirty && Time.unscaledTime >= w.NextApply) { w.Tex.SetPixelData(w.Cur, 0); w.Tex.Apply(false, false); w.Dirty = false; w.NextApply = Time.unscaledTime + 0.2f; }
            if (!w.Ready) { Shader.SetGlobalVector(idWin, Vector4.zero); Shader.SetGlobalVector(idCoverOn, Vector4.zero); return; }
            Shader.SetGlobalTexture(idMap, w.Tex); Shader.SetGlobalTexture(idFeet, w.Feet); Shader.SetGlobalTexture(idField, w.Field); Shader.SetGlobalVector(idHigh, new Vector4(HighAmt, 1f, 0f, 0f));
            { bool cov = FieldOn && WindBlock.On && w.CoverAny && w.Cover; Shader.SetGlobalVector(idCoverOn, new Vector4(cov ? 1f : 0f, GaleFloor ? 1f : 0f, WallPuffs && WindBlock.Deflect ? 1f : 0f, WallRamp && WindBlock.Deflect ? 1f : 0f)); Shader.SetGlobalTexture(idCover, cov ? w.Cover : Texture2D.blackTexture); Shader.SetGlobalTexture(idTurn, cov && w.Turn ? w.Turn : Texture2D.grayTexture); }
            if (Blown && (windMs > BlownFromMs || nLocal > 0)) Sheets(cam, at, nLocal > 0);
            // uv = (xz - xy) * z: the centre of texel 0 is grid point I0
            Shader.SetGlobalVector(idWin, new Vector4(ground.Origin.x + (w.I0 - 0.5f) * ground.Cell, ground.Origin.y + (w.J0 - 0.5f) * ground.Cell, 1f / (N * ground.Cell), 1f));
        }
        // GROUND WIND: two flat grids round the camera, 12 cm and 40 cm over the snow (the shader lifts them onto the snow's own height from the window)
        static void Sheets(Camera cam, Vector3 at, bool local)
        {
            if (!sheetMat) { var sh = Resources.Load<Shader>("SnowWindSheet"); if (!sh) return; sheetMat = new Material(sh) { name = "snow wind (bench)", hideFlags = HideFlags.HideAndDontSave }; sheetLow = new MaterialPropertyBlock(); sheetHigh = new MaterialPropertyBlock(); }
            if (!sheet)
            {
                const int n = 48; var v = new Vector3[(n + 1) * (n + 1)]; var tri = new int[n * n * 6];
                for (int j = 0; j <= n; j++) for (int i = 0; i <= n; i++) v[j * (n + 1) + i] = new Vector3(i - n * 0.5f, 0f, j - n * 0.5f);
                for (int j = 0, k = 0; j < n; j++) for (int i = 0; i < n; i++) { int a = j * (n + 1) + i; tri[k++] = a; tri[k++] = a + n + 1; tri[k++] = a + 1; tri[k++] = a + 1; tri[k++] = a + n + 1; tri[k++] = a + n + 2; }
                sheet = new Mesh { name = "snow wind sheet (bench)", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = tri, bounds = new Bounds(Vector3.zero, new Vector3(2f * SheetHalf, 400f, 2f * SheetHalf)) };
            }
            var m = Matrix4x4.Translate(new Vector3(Mathf.Round(at.x), at.y, Mathf.Round(at.z))); // snapped to its own cell so the sheet's points do not swim as he walks
            float lift = Mathf.Clamp01((windMs - LiftFromMs) / Mathf.Max(0.1f, LiftFullMs - LiftFromMs));
            if ((BenchSkip & 1) == 0) { sheetLow.SetVector(idSheet, new Vector4(0.12f, 1f, SheetHalf, 0f)); Graphics.DrawMesh(sheet, m, sheetMat, 0, cam, 0, sheetLow, false, false, false); }
            if ((BenchSkip & 1) == 0 && (lift > (Light ? 0.3f : 0.01f)) || local) { sheetHigh.SetVector(idSheet, new Vector4(0.40f, lift, SheetHalf, 17.3f)); Graphics.DrawMesh(sheet, m, sheetMat, 0, cam, 0, sheetHigh, false, false, false); }
            if (local)
            {   // THE RIM WALL of each local wind near this camera: one draw each
                if (!ringMat) { var sh = Resources.Load<Shader>("SnowWindRing"); if (sh) ringMat = new Material(sh) { name = "snow ring (bench)", hideFlags = HideFlags.HideAndDontSave }; }
                if (ringMat)
                {
                    if (!ring)
                    {
                        const int n = 64, up = 6; var v = new Vector3[(n + 1) * (up + 1)]; var tri = new int[n * up * 6];
                        for (int j = 0; j <= up; j++) for (int i = 0; i <= n; i++) v[j * (n + 1) + i] = new Vector3(i / (float)n, j / (float)up, 0f);
                        for (int j = 0, q = 0; j < up; j++) for (int i = 0; i < n; i++) { int a = j * (n + 1) + i; tri[q++] = a; tri[q++] = a + n + 1; tri[q++] = a + 1; tri[q++] = a + 1; tri[q++] = a + n + 1; tri[q++] = a + n + 2; }
                        ring = new Mesh { name = "snow ring (bench)", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f) };
                    }
                    for (int q = 0; q < 4; q++) if (RingWall && lwArr[q].w > 0.02f) { var b = ringBlock[q] ?? (ringBlock[q] = new MaterialPropertyBlock()); { var rv = lwArr[q]; rv.w *= lwWall[q]; b.SetVector(idRing, rv); } Graphics.DrawMesh(ring, Matrix4x4.identity, ringMat, 0, cam, 0, b, false, false, false); }
                }
            }
            float pk = Mathf.Clamp01((windMs - PlumeFromMs) / Mathf.Max(0.1f, PlumeFullMs - PlumeFromMs)) * BlownAmt; if (pk <= 0.01f && !local) return;
            if (!plumeMat) { var sh = Resources.Load<Shader>("SnowWindPlume"); if (!sh) return; plumeMat = new Material(sh) { name = "snow plume (bench)", hideFlags = HideFlags.HideAndDontSave }; plumeBlock = new MaterialPropertyBlock(); }
            if (!plume)
            {   // 16 x 16 ribbons, each 4 steps long; where each stands is worked out on the graphics card
                const int g = 16, seg = 4; var v = new List<Vector3>(); var id = new List<Vector2>(); var tri = new List<int>();
                for (int j = 0; j < g; j++) for (int i = 0; i < g; i++)
                {
                    int b = v.Count;
                    for (int q = 0; q <= seg; q++) { v.Add(new Vector3(q / (float)seg, -1f, 0f)); v.Add(new Vector3(q / (float)seg, 1f, 0f)); id.Add(new Vector2(i - g / 2, j - g / 2)); id.Add(new Vector2(i - g / 2, j - g / 2)); }
                    for (int q = 0; q < seg; q++) { int a = b + q * 2; tri.Add(a); tri.Add(a + 1); tri.Add(a + 2); tri.Add(a + 2); tri.Add(a + 1); tri.Add(a + 3); }
                }
                plume = new Mesh { name = "snow plumes (bench)", hideFlags = HideFlags.HideAndDontSave }; plume.SetVertices(v); plume.SetUVs(0, id); plume.SetTriangles(tri, 0); plume.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f);
            }
            plumeBlock.SetVector(idPlume, new Vector4(pk, PlumeLenM, PlumeHighM, 3f)); plumeBlock.SetVector(idPlumeB, new Vector4(0f, 15f, 22f, 2.5f));
            if ((BenchSkip & 2) == 0) Graphics.DrawMesh(plume, Matrix4x4.identity, plumeMat, 0, cam, 0, plumeBlock, false, false, false);
            if (FieldOn && Streamers && pk > 0.01f && (BenchSkip & 4) == 0)
            {   // THE STREAMERS: 32 x 32 ribbons, a 2 m square each, 64 m across, gone by 32 m. One draw, 8 192 triangles, thin.
                if (!stream) stream = Ribbons(32, "snow streamers (bench)"); if (streamBlock == null) streamBlock = new MaterialPropertyBlock();
                float sTop = Aloft ? AloftTop(windMs) : StreamTopM; Shader.SetGlobalVector(idAloftMs, new Vector4(AloftMs[0], AloftMs[1], AloftMs[2], AloftMs[3])); { var atp = AloftHigh ? AloftTopHighM : AloftTopM; Shader.SetGlobalVector(idAloftTop, new Vector4(atp[0], atp[1], atp[2], atp[3])); } Shader.SetGlobalVector(idAloftK, new Vector4(BlownFullMs / Mathf.Max(BlownAmt, 0.01f), 0f, 0f, 0f));
                streamBlock.SetVector(idPlumeC, new Vector4(0f, 0f, Aloft ? 1f : 0f, 0f)); streamBlock.SetVector(idPlume, new Vector4(pk, StreamLenM, sTop, 1.5f)); streamBlock.SetVector(idPlumeB, new Vector4(2f, 18f, 24f, 1.5f)); // 1.5 m squares: 48 m across, gone by 24 m
                Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, streamBlock, false, false, false);
                if (Aloft && (BenchSkip & 256) == 0)
                {   /* STEP A: the same 1 024 ribbons once more, shifted half a square, living only in the upper half of the height. One more draw of 8 192 thin triangles. */
                    if (streamHi == null) streamHi = new MaterialPropertyBlock();
                    streamHi.SetVector(idPlume, new Vector4(pk, StreamLenM, sTop, 1.5f)); streamHi.SetVector(idPlumeB, new Vector4(2f, 18f, 24f, 1.5f)); streamHi.SetVector(idPlumeC, new Vector4(0.5f, 0.5f, 2f, 0f));
                    Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, streamHi, false, false, false);
                }
                if (AloftHaze && (BenchSkip & 512) == 0)
                {   /* STEP B: the haze. The same mesh on 3 m squares (96 m across), each a patch 3.6 to 6.4 m across, gone by 45 m. One more draw; what it costs is its AREA on screen. */
                    if (streamHaze == null) streamHaze = new MaterialPropertyBlock();
                    streamHaze.SetVector(idPlume, new Vector4(pk, StreamLenM, AloftTop(windMs), 3f)); streamHaze.SetVector(idPlumeB, new Vector4(2f, 30f, 45f, 2f)); streamHaze.SetVector(idPlumeC, new Vector4(0.25f, 0.25f, 3f, 0f));
                    Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, streamHaze, false, false, false);
                }
                if (WindBlock.On && WindBlock.Deflect && WindBlock.Boxes.Count > 0)
                {   /* batch 6, SNOW MEETING A WALL (the director: "lift a bit before it hit the wall. And at the wall it curl up"): the same 1 024 ribbons once more on 0.5 m squares, 16 m across, fading from 6 m and gone by 8 m.
                       Only those born in the 3 m before a windward face are drawn. THE BUDGET: at most 144 on a 12 m wall (one per square of its 3 m strip), none at a wall farther than 8 m from the eye; one more draw of 8 192 thin triangles. */
                    if (WallRibbons && !WallRamp && (BenchSkip & 16) == 0) {
                    if (wallBlock == null) wallBlock = new MaterialPropertyBlock();
                    wallBlock.SetVector(idPlume, new Vector4(pk, StreamLenM, StreamTopM, 0.5f)); wallBlock.SetVector(idPlumeB, new Vector4(3f, 6f, 8f, 1f));
                    Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, wallBlock, false, false, false); /* the Lead: 8 m is too near, he walks up to his buildings from far. The same ribbons a third time on 1.25 m squares (40 m across): they come in between 5 and 8 m, fade from 14 m and are gone by 20 m. So the count FALLS with distance: up to 144 on a 12 m wall within 8 m, at most 23 beyond. One more draw. */ if (wallFar == null) wallFar = new MaterialPropertyBlock(); wallFar.SetVector(idPlume, new Vector4(pk, StreamLenM, StreamTopM, 1.25f)); wallFar.SetVector(idPlumeB, new Vector4(3f, 14f, 20f, 5f)); Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, wallFar, false, false, false);
                    }
                    if ((WallPuffs || (BenchSkip & 64) != 0) && (BenchSkip & 32) == 0)
                    {   /* THE PUFFS (mode 4). Same mesh, each ribbon flattened to one round patch up to 0.7 m across. THE BUDGET: near pass 0.75 m squares (24 m across), fading 9 to 12 m: at most about 64 on a 12 m wall;
                           far pass 1.5 m squares, in from 8 m, fading 14 to 20 m: at most about 16. Two draws of 8 192 triangles, most thrown away in the vertex stage. What costs is their AREA (soft patches over each other), so the cost run must measure it. */
                        if (puffNear == null) { puffNear = new MaterialPropertyBlock(); puffFar = new MaterialPropertyBlock(); }
                        puffNear.SetVector(idPlume, new Vector4(pk, StreamLenM, StreamTopM, 0.5f)); puffNear.SetVector(idPlumeB, new Vector4(4f, 9f, 12f, 1f)); Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, puffNear, false, false, false);
                        puffFar.SetVector(idPlume, new Vector4(pk, StreamLenM, StreamTopM, 1.5f)); puffFar.SetVector(idPlumeB, new Vector4(4f, 14f, 20f, 8f)); Graphics.DrawMesh(stream, Matrix4x4.identity, plumeMat, 0, cam, 0, puffFar, false, false, false);
                    }
                }
            }
            if (FieldOn && FarPlumes && pk > 0.01f && (BenchSkip & 8) == 0)
            {   // SPINDRIFT SEEN FROM AFAR (wind system step 3): the same ribbons once more, 8 m squares over the whole 128 m window, only at lips where the ground falls
                // away downwind (a ridge crest, a cliff top), each up to 8 m high and 30 m long. One more draw; few pixels. Without it nothing blew beyond 22 m.
                if (plumeFar == null) plumeFar = new MaterialPropertyBlock();
                plumeFar.SetVector(idPlume, new Vector4(pk, FarLenM, FarHighM, 8f)); plumeFar.SetVector(idPlumeB, new Vector4(1f, 95f, 115f, 14f)); // was 55..64 m: a lip 55 m above the eye and 40 m off is 68 m away, so the cliff seen from its foot was OUT OF RANGE (worked out, run g11 showed nothing there)
                Graphics.DrawMesh(plume, Matrix4x4.identity, plumeMat, 0, cam, 0, plumeFar, false, false, false);
                // g15's count: the far plumes stood but could not be seen (few, huge, white on white). They are smaller now (shader), so a second set in squares shifted by half fills the lip
                if (plumeFar2 == null) plumeFar2 = new MaterialPropertyBlock();
                plumeFar2.SetVector(idPlume, new Vector4(pk, FarLenM, FarHighM, 8f)); plumeFar2.SetVector(idPlumeB, new Vector4(1f, 95f, 115f, 14f)); plumeFar2.SetVector(idPlumeC, new Vector4(0.5f, 0.5f, 0f, 0f));
                Graphics.DrawMesh(plume, Matrix4x4.identity, plumeMat, 0, cam, 0, plumeFar2, false, false, false);
            }
        }
        static void SetFire(int idP, int idCol, Light l)
        {
            if (!l) { Shader.SetGlobalVector(idP, Vector4.zero); Shader.SetGlobalVector(idCol, Vector4.zero); return; }
            var p = l.transform.position; var c = l.color.linear; float top = Mathf.Max(c.r, Mathf.Max(c.g, c.b), 1e-3f);
            Shader.SetGlobalVector(idP, new Vector4(p.x, p.y, p.z, 1f)); Shader.SetGlobalVector(idCol, (Vector4)(c / top));
        }

        // one point of the ground grid into four numbers: R the surface's height m, G loose snow m, B what feet pressed m, A the born wind crust m
        static void Put(float[] px, int at, GroundData g, int i, int j)
        {
            i = Mathf.Clamp(i, 0, g.Nx - 1); j = Mathf.Clamp(j, 0, g.Nz - 1);
            px[at] = g.SurfaceAt(i, j); px[at + 1] = g.LooseAt(i, j); px[at + 2] = g.PressedAt(i, j); px[at + 3] = g.BasePackedAt(i, j);
        }
        static void Copy(Win w, GroundData g, float budget)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            int to = Mathf.Min(N, w.Row + Mathf.Max(1, RowsADraw)); bool rows = to > w.Row;
            for (int v = w.Row; v < to; v++) for (int u = 0; u < N; u++) Put(w.Next, (v * N + u) * 4, g, w.NI0 + u, w.NJ0 + v);
            w.Row = to; w.Ms += Since(t0);
            if (to < N || (rows && budget < 1e8f)) return;
            // the rows are in. The new window's wind field is made BEFORE the swap, a little each draw, so it is never drawn against the wrong window
            if (!w.FDone) { if (w.FRow < 0) FieldStart(w, w.NI0, w.NJ0); if (!FieldStep(w, g, budget)) return; w.FDone = true; if (budget < 1e8f) return; }
            if (!w.Tex) { w.Tex = new Texture2D(N, N, TextureFormat.RGBAFloat, false, true) { name = "snow window (bench)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave }; }
            t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            int di = w.NI0 - w.I0, dj = w.NJ0 - w.J0;
            (w.Cur, w.Next) = (w.Next, w.Cur); w.I0 = w.NI0; w.J0 = w.NJ0; w.Row = -1;
            w.Tex.SetPixelData(w.Cur, 0); w.Tex.Apply(false, false); w.Dirty = false; w.Ms += Since(t0); LastWindowMs = w.Ms;
            t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Feet(w, g); LastFeetMs = Since(t0);
            FieldSwap(w); w.FDone = false;
            if (!w.Ready) w.CoverOff = true; else CoverShift(w, di, dj, g); // the blocker map moves with the window: only the new strips are made
            w.Ready = true;
            if (budget > 1e8f && FieldOn) CoverTick(w, g, budget);
        }
        // THE DRAWN CACHE of the world wind field (WindField) over this camera's window: 64 x 64 points, 2 m each (the same 128 m square as the snow window).
        // Made when the window is, and again when the wind has turned about 10 degrees. Off (FieldOn false): open wind everywhere, as before.
        // Run wc1 timed it at 7.5 ms in one frame. Now it is made into a second buffer a few rows each draw (StepMs a draw) and swapped in when whole.
        const int NW = 64;
        /// <summary>The most processor time the wind's field and blocker map may take in one draw of a camera, ms. They are made a little each draw.</summary>
        public static float StepMs = 0.6f;
        /// <summary>THE COST RUN only: spread the work as the game does, though the bench copies its windows at once.</summary>
        public static bool BenchSpread;
        /// <summary>THE COST RUN: the longest single step and the number of steps since BenchStepReset.</summary>
        public static float LastStepMs { get; private set; } public static int LastSteps { get; private set; } static float frameWork;
        public static void BenchStepReset() { LastStepMs = 0f; LastSteps = 0; }
        /// <summary>THE COST RUN: as if the wind had turned: the whole blocker map (BenchMapAgain) or the field (BenchFieldAgain) is made over, spread as in the game.</summary>
        public static void BenchMapAgain() { foreach (var w in wins.Values) w.CoverWind = Vector2.zero; }
        public static void BenchFieldAgain() { foreach (var w in wins.Values) w.FieldWind = Vector2.zero; }
        /// <summary>Some window, field or blocker map is still being made.</summary>
        public static bool Pending { get { foreach (var w in wins.Values) if (Busy(w)) return true; return false; } }
        /// <summary>The same for one camera's window.</summary>
        public static bool PendingFor(Camera cam) => cam && wins.TryGetValue(cam, out var w) && Busy(w);
        static bool Busy(Win w) => w.Row >= 0 || w.FRow >= 0 || w.CovDirty.Count > 0 || w.CovUpOwed || (w.Ready && FieldOn && (Vector2.Dot(w.FieldWind, wind) < 0.985f || (WindBlock.On && WindBlock.Boxes.Count > 0 && (w.CoverOff || w.CoverVer != WindBlock.Version || Vector2.Dot(w.CoverWind, wind) < 0.9962f))));
        static void FieldStart(Win w, int i0, int j0)
        {
            if (w.FieldNext == null) { w.FieldNext = new float[NW * NW * 4]; w.CrossNext = new float[NW * NW]; }
            w.FRow = 0; w.FI0 = i0; w.FJ0 = j0; w.FWind = wind; w.FTrees = TreesIn; w.FMs = 0f;
        }
        /// <summary>true when the field in the second buffer is whole</summary>
        static bool FieldStep(Win w, GroundData g, float budget)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            float c = N * g.Cell / NW, ox = g.Origin.x + (w.FI0 - 0.5f) * g.Cell, oz = g.Origin.y + (w.FJ0 - 0.5f) * g.Cell;
            if (!FieldOn) { for (int k = 0; k < w.FieldNext.Length; k += 4) { w.FieldNext[k] = 1f; w.FieldNext[k + 1] = w.FieldNext[k + 2] = w.FieldNext[k + 3] = 0f; } w.FRow = NW; }
            else
            {
                while (w.FRow < NW)
                {
                    WindField.FillRows(w.FieldNext, w.CrossNext, NW, g, w.FWind, ox, oz, c, w.FRow, w.FRow + 1); w.FRow++;
                    if (Since(t0) > budget) { float ms = Since(t0); w.FMs += ms; frameWork += ms; return false; }
                }
                WindField.FillEnd(w.FieldNext, w.CrossNext, NW, w.FWind, c);
                if (w.FTrees)
                {
                    var view = DeadForestView.I;
                    if (view && view.Forest != null)
                    {
                        float half = N * g.Cell * 0.5f; if (shadePx == null) shadePx = new float[NW * NW];
                        askTrees.Clear(); view.Near(ox + half, oz + half, half * 1.42f + WindField.TrunkLeeM, askTrees); WindField.Trunks(w.FieldNext, shadePx, NW, askTrees, w.FWind, ox, oz, c);
                    }
                }
            }
            { float ms = Since(t0); w.FMs += ms; frameWork += ms; }
            return true;
        }
        static void FieldSwap(Win w)
        {
            if (w.FieldNext == null) return;
            (w.FieldPx, w.FieldNext) = (w.FieldNext, w.FieldPx); (w.Cross, w.CrossNext) = (w.CrossNext, w.Cross);
            if (!w.Field) w.Field = new Texture2D(NW, NW, TextureFormat.RGBAFloat, false, true) { name = "wind field (bench)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            w.Field.SetPixelData(w.FieldPx, 0); w.Field.Apply(false, false); w.FieldWind = w.FWind; w.FieldTrees = w.FTrees; w.FRow = -1; LastFieldMs = w.FMs;
        }
        // THE DRAWN MAP OF THE BLOCKERS (WindBlock) over this camera's window: one point per point of the snow window (0.5 m), each the answer of WindBlock.At there.
        // R = the share of the wind left / 1.25, G = lift at a windward face, B = under a roof, A = inside a wall.
        // Run wc1: made whole in one frame it froze the game (33 ms for 10 pieces, 494 ms for 300). Now nothing is ever made whole in a frame:
        //  - the map keeps a list of squares still to make, and makes them a little each draw (StepMs);
        //  - a piece placed or removed puts only what it can reach (its lee, its face, its ends) on that list, at the front;
        //  - the window moved: the map is slid along with it and only the new strips go on the list;
        //  - the wind turned 5 degrees (was 2): the whole window goes on the list and is made over in place, old answers standing until each row is reached;
        //  - each 8 m square of the window keeps its own short list of the pieces that can reach it, so a point asks few of them.
        // No blockers near: no map, and the shaders do not ask (the picture is the same as before in every pixel).
        public static float LastCoverMs { get; private set; } public static int LastCoverPoints { get; private set; }
        const int BK = 16, NB = N / BK; static readonly Color32 coverOpen = new Color32(170, 0, 0, 0); /* 170 / 255 x 1.5 = all of the wind */
        // THE TURN MAP (deflection): beside the blocker map, the way the air goes at each point (r, g), the height / 8 m of a wall whose top spills snow here (b, 0 = no spill), and the sideways shift of the air's lines (a: 128 = none, 8 steps a metre)
        static Color32 TurnOf(Vector2 d, float spill, float top, float shift = 0f) => new Color32((byte)Mathf.RoundToInt((d.x * 0.5f + 0.5f) * 255f), (byte)Mathf.RoundToInt((d.y * 0.5f + 0.5f) * 255f), (byte)Mathf.RoundToInt(Mathf.Clamp01(top / 8f * Mathf.Clamp01(spill)) * 255f), (byte)Mathf.Clamp(Mathf.RoundToInt(128f + shift * 8f), 0, 255)); static readonly List<WindBox> changedBoxes = new List<WindBox>();
        static void Bucket(List<WindBox> l, int bu, int bv, Win w, GroundData g)
        {
            l.Clear(); float c = g.Cell; // point (u, v) of the window is grid point (I0 + u, J0 + v)
            WindBlock.Gather(g.Origin.x + (w.I0 + bu * BK + (BK - 1) * 0.5f) * c, g.Origin.y + (w.J0 + bv * BK + (BK - 1) * 0.5f) * c, w.CoverWind, BK * c * 0.71f, l);
        }
        static void BuckAlloc(Win w) { if (w.Buck == null) { w.Buck = new List<WindBox>[NB * NB]; for (int k = 0; k < w.Buck.Length; k++) w.Buck[k] = new List<WindBox>(); } if (w.BuckStale == null) w.BuckStale = new bool[NB * NB]; }
        static void BucketsAll(Win w, GroundData g)
        {
            BuckAlloc(w); System.Array.Clear(w.BuckStale, 0, w.BuckStale.Length); w.CovProv = false;
            bool any = false; for (int bv = 0; bv < NB; bv++) for (int bu = 0; bu < NB; bu++) { var l = w.Buck[bv * NB + bu]; Bucket(l, bu, bv, w, g); any |= l.Count > 0; }
            w.CoverAny = any;
        }
        static void CoverPoint(Win w, int u, int v, GroundData g)
        {
            int bk = (v / BK) * NB + u / BK; var l = w.Buck[bk]; if (w.BuckStale[bk]) { Bucket(l, u / BK, v / BK, w, g); w.BuckStale[bk] = false; } /* a square's short list is made when its first point is asked, not all 256 lists in one draw */
            if (l.Count == 0) { w.CoverPx[v * N + u] = coverOpen; w.TurnPx[v * N + u] = TurnOf(w.CoverWind, 0f, 0f); return; }
            float c = g.Cell, h = g.SurfaceAt(Mathf.Clamp(w.I0 + u, 0, g.Nx - 1), Mathf.Clamp(w.J0 + v, 0, g.Nz - 1));
            var r = WindBlock.At(l, h, w.CoverWind, g.Origin.x + (w.I0 + u) * c, g.Origin.y + (w.J0 + v) * c); LastCoverPoints++;
            w.CoverPx[v * N + u] = new Color32((byte)Mathf.RoundToInt(Mathf.Clamp01(r.Share / 1.5f) * 255f), (byte)Mathf.RoundToInt(Mathf.Clamp01(r.Lift) * 255f), (byte)(r.Roofed ? 255 : 0), (byte)(r.Inside ? 255 : 0));
            w.TurnPx[v * N + u] = TurnOf(r.Dir, Mathf.Max(r.Spill, r.Lift > 0.02f ? 1f : 0f) /* batch 5: the wall's height is also written before its windward face, for the snow that climbs it */, r.Top, r.Shift);
        }
        static void CoverUp(Win w)
        {
            if (!w.Cover) w.Cover = new Texture2D(N, N, TextureFormat.RGBA32, false, true) { name = "wind blockers (bench)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            w.Cover.SetPixelData(w.CoverPx, 0); w.Cover.Apply(false, false);
            if (!w.Turn) w.Turn = new Texture2D(N, N, TextureFormat.RGBA32, false, true) { name = "wind turn (bench)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            w.Turn.SetPixelData(w.TurnPx, 0); w.Turn.Apply(false, false);
        }
        // the square being made is cut down to what is left of it, so another can go in front
        static void CoverSplit(Win w)
        {
            if (w.CovDirty.Count > 0 && w.CovDRow > 0) { var r = w.CovDirty[0]; int rows = r.width > 0 ? w.CovDRow / r.width : 0; /* whole rows made; a row half made is made again */ w.CovDirty[0] = new RectInt(r.xMin, r.yMin + rows, r.width, r.height - rows); }
            w.CovDRow = 0;
        }
        // the whole window over again, in place (first time, or the wind turned)
        static void CoverWhole(Win w, GroundData g)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            bool fresh = w.CoverOff || w.CoverPx == null; if (w.CoverPx == null) w.CoverPx = new Color32[N * N]; if (w.TurnPx == null) w.TurnPx = new Color32[N * N];
            w.CoverWind = wind; BuckAlloc(w); for (int k = 0; k < w.BuckStale.Length; k++) w.BuckStale[k] = true; w.CoverAny = true; w.CovProv = true; /* until the pass is through, the map is taken to hold something */ w.CovDirty.Clear(); w.CovDRow = 0; LastCoverPoints = 0;
            if (fresh) { var to = TurnOf(wind, 0f, 0f); for (int k = 0; k < w.CoverPx.Length; k++) { w.CoverPx[k] = coverOpen; w.TurnPx[k] = to; } }
            if (w.CoverAny) w.CovDirty.Add(new RectInt(0, 0, N, N));
            w.CoverVer = WindBlock.Version; w.CoverOff = false; w.CovMs = Since(t0); frameWork += w.CovMs;
        }
        // the window moved by (di, dj) points: the map is slid with it, the new strips go on the list
        static void CoverShift(Win w, int di, int dj, GroundData g)
        {
            if (w.CoverPx == null || w.CoverOff || (di == 0 && dj == 0)) return;
            if (Mathf.Abs(di) >= N || Mathf.Abs(dj) >= N) { w.CoverOff = true; w.CovDirty.Clear(); w.CovDRow = 0; return; }
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            CoverSplit(w); if (w.CoverTmp == null) w.CoverTmp = new Color32[N * N]; if (w.TurnTmp == null) w.TurnTmp = new Color32[N * N]; var tOpen = TurnOf(w.CoverWind, 0f, 0f);
            int u0 = Mathf.Max(0, -di), u1 = Mathf.Min(N, N - di);
            for (int v = 0; v < N; v++)
            {
                int sv = v + dj, row = v * N;
                if (sv < 0 || sv >= N) { for (int u = 0; u < N; u++) { w.CoverTmp[row + u] = coverOpen; w.TurnTmp[row + u] = tOpen; } continue; }
                for (int u = 0; u < u0; u++) { w.CoverTmp[row + u] = coverOpen; w.TurnTmp[row + u] = tOpen; } for (int u = u1; u < N; u++) { w.CoverTmp[row + u] = coverOpen; w.TurnTmp[row + u] = tOpen; }
                System.Array.Copy(w.CoverPx, sv * N + u0 + di, w.CoverTmp, row + u0, u1 - u0); System.Array.Copy(w.TurnPx, sv * N + u0 + di, w.TurnTmp, row + u0, u1 - u0);
            }
            (w.CoverPx, w.CoverTmp) = (w.CoverTmp, w.CoverPx); (w.TurnPx, w.TurnTmp) = (w.TurnTmp, w.TurnPx);
            for (int k = w.CovDirty.Count - 1; k >= 0; k--)
            {
                var r = w.CovDirty[k]; int x0 = Mathf.Clamp(r.xMin - di, 0, N), x1 = Mathf.Clamp(r.xMax - di, 0, N), y0 = Mathf.Clamp(r.yMin - dj, 0, N), y1 = Mathf.Clamp(r.yMax - dj, 0, N);
                if (x1 <= x0 || y1 <= y0) w.CovDirty.RemoveAt(k); else w.CovDirty[k] = new RectInt(x0, y0, x1 - x0, y1 - y0);
            }
            BucketsAll(w, g);
            if (w.CoverAny)
            {
                if (di > 0) w.CovDirty.Add(new RectInt(N - di, 0, di, N)); else if (di < 0) w.CovDirty.Add(new RectInt(0, 0, -di, N));
                if (dj > 0) w.CovDirty.Add(new RectInt(0, N - dj, N, dj)); else if (dj < 0) w.CovDirty.Add(new RectInt(0, 0, N, -dj));
            }
            else { w.CovDirty.Clear(); w.CovDRow = 0; }
            CoverUp(w); LastShiftMs = Since(t0);
        }
        public static float LastShiftMs { get; private set; }
        // the points of this window a piece can reach: from 2 m upwind of it to the end of its lee, widening downwind (the same bounds as WindBlock.Gather)
        static RectInt CoverReach(in WindBox b, Win w, GroundData g)
        {
            var wd = w.CoverWind; var ac = new Vector2(-wd.y, wd.x); float ta = -(2f + b.Rad), tb = WindBlock.ReachM + b.Rad, sd = tb / 3f + b.Rad * 1.2f + 1.5f;
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            for (int k = 0; k < 4; k++) { var q = b.At + wd * (k < 2 ? ta : tb) + ac * ((k & 1) == 0 ? sd : -sd); x0 = Mathf.Min(x0, q.x); x1 = Mathf.Max(x1, q.x); z0 = Mathf.Min(z0, q.y); z1 = Mathf.Max(z1, q.y); }
            float c = g.Cell;
            int u0 = Mathf.Clamp(Mathf.FloorToInt((x0 - g.Origin.x) / c) - w.I0, 0, N), u1 = Mathf.Clamp(Mathf.CeilToInt((x1 - g.Origin.x) / c) - w.I0 + 1, 0, N);
            int v0 = Mathf.Clamp(Mathf.FloorToInt((z0 - g.Origin.y) / c) - w.J0, 0, N), v1 = Mathf.Clamp(Mathf.CeilToInt((z1 - g.Origin.y) / c) - w.J0 + 1, 0, N);
            return new RectInt(u0, v0, u1 - u0, v1 - v0);
        }
        // once a draw for a window that stands: keeps its blocker map true, within the draw's budget
        static void CoverTick(Win w, GroundData g, float budget)
        {
            if (!(WindBlock.On && WindBlock.Boxes.Count > 0)) { w.CoverAny = false; w.CoverOff = true; w.CovUpOwed = false; w.CovProv = false; w.CovDirty.Clear(); w.CovDRow = 0; w.CoverVer = WindBlock.Version; return; }
            bool whole = w.CoverOff || w.CoverPx == null || w.Buck == null || Vector2.Dot(w.CoverWind, wind) < 0.9962f;
            if (!whole && w.CoverVer != WindBlock.Version)
            {
                changedBoxes.Clear();
                if (!WindBlock.ChangesSince(w.CoverVer, changedBoxes)) whole = true; // too much changed at once (a base loaded): the whole window
                else
                {
                    long t1 = System.Diagnostics.Stopwatch.GetTimestamp(); if (w.CovDirty.Count == 0) { w.CovMs = 0f; LastCoverPoints = 0; }
                    foreach (var b in changedBoxes)
                    {
                        var r = CoverReach(b, w, g); if (r.width <= 0 || r.height <= 0) continue; CoverSplit(w); w.CovDirty.Insert(0, r);
                        for (int bv = r.yMin / BK; bv <= (r.yMax - 1) / BK; bv++) for (int bu = r.xMin / BK; bu <= (r.xMax - 1) / BK; bu++) Bucket(w.Buck[bv * NB + bu], bu, bv, w, g);
                    }
                    w.CoverVer = WindBlock.Version; bool any = w.CovProv; foreach (var l in w.Buck) if (l.Count > 0) { any = true; break; }
                    w.CoverAny = any; { float ms = Since(t1); w.CovMs += ms; frameWork += ms; }
                }
            }
            if (whole) CoverWhole(w, g);
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (w.CovDirty.Count == 0)
            {   // nothing left to make: only the copy to the card may still be owed, and it gets a draw to itself
                if (w.CovUpOwed) { CoverUp(w); w.CovUpOwed = false; coverUpMs = Since(t0); w.CovMs += coverUpMs; frameWork += coverUpMs; LastCoverMs = w.CovMs; }
                return;
            }
            // THE SLICES (the alone cost run of 1 Jan: the heaviest draw took 3 to 12.5 ms against the 0.6 allowed). Three causes, three mends:
            //  - the time was looked at once a ROW (up to 256 points, 30 microseconds each with 300 pieces): now after every point;
            //  - all 256 short lists of pieces were made in the first draw: now each when its first point is asked (CoverPoint);
            //  - both maps (2 x 256 x 256) went to the card every draw: now every 8th draw, and that draw makes fewer points.
            // What it costs: a placed wall counts a little later (it blocks the wind once its squares have reached the card, at most 8 draws after they are made).
            bool up = budget > 1e8f || (++w.CovUpN & 7) == 0; float pb = budget > 1e8f ? budget : Mathf.Max(0.05f, budget - frameWork - 0.05f - (up ? coverUpMs : 0f)); bool full = false;
            while (w.CovDirty.Count > 0 && !full)
            {
                var r = w.CovDirty[0]; int n = r.width * r.height;
                while (w.CovDRow < n)
                {
                    CoverPoint(w, r.xMin + w.CovDRow % r.width, r.yMin + w.CovDRow / r.width, g); w.CovDRow++;
                    if (Since(t0) > pb) { full = true; break; }
                }
                if (w.CovDRow >= n) { w.CovDirty.RemoveAt(0); w.CovDRow = 0; }
            }
            if (w.CovDirty.Count == 0 && w.CovProv) { bool any = false; for (int k = 0; k < w.Buck.Length && !any; k++) any = !w.BuckStale[k] && w.Buck[k].Count > 0; w.CoverAny = any; w.CovProv = false; } /* the pass is through: is anything near at all? */
            w.CovUpOwed = true; if (up) { long t1 = System.Diagnostics.Stopwatch.GetTimestamp(); CoverUp(w); w.CovUpOwed = false; if (budget < 1e8f) coverUpMs = Since(t1); }
            { float ms = Since(t0); w.CovMs += ms; frameWork += ms; } if (w.CovDirty.Count == 0 && !w.CovUpOwed) LastCoverMs = w.CovMs;
        }
        static float coverUpMs = 0.15f; /* what the last copy of both maps to the card took */
        static float Since(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;

        // a point of the snow changed (a foot, the drift, the shovel, the fire): the same point of every window that holds it
        static void Changed(int i, int j)
        {
            foreach (var w in wins.Values)
            {
                if (!w.Ready) continue; int u = i - w.I0, v = j - w.J0; if (u < 0 || v < 0 || u >= N || v >= N) continue;
                Put(w.Cur, (v * N + u) * 4, data, i, j); w.Dirty = true;
            }
        }

        // THE TREES' FEET: round a standing pole the wind scours a hollow on the side it hits and lays a tail of snow behind. The game's snow does not carry this
        // (its grid is 0.5 m, a pole is 0.2 m), so here it is only DRAWN: a small height in metres (+ up, - down) per 0.25 m, which the shader shades as form.
        // The real thing belongs in the born drift (needs a hook: BornDrift and the forest's placement).
        static void Feet(Win w, GroundData g)
        {
            if (!w.Feet) { w.Feet = new Texture2D(NF, NF, TextureFormat.RFloat, false, true) { name = "snow feet (bench)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave }; w.FeetPx = new float[NF * NF]; }
            System.Array.Clear(w.FeetPx, 0, w.FeetPx.Length); w.Wind = wind; w.FeetIn = Wells;
            var view = DeadForestView.I;
            if (Wells && view && view.Forest != null)
            {
                float cell = g.Cell * 0.5f, ox = g.Origin.x + (w.I0 - 0.5f) * g.Cell, oz = g.Origin.y + (w.J0 - 0.5f) * g.Cell, half = N * g.Cell * 0.5f;
                trees.Clear(); view.Near(ox + half, oz + half, half * 1.42f, trees);
                foreach (var t in trees)
                {
                    if (t.Kind == ForestTreeKind.Fallen) continue;
                    float r0 = Mathf.Max(0.06f, t.ButtCm * 0.005f); // the foot's radius, m
                    int u0 = Mathf.FloorToInt((t.Pos.x - 1.6f - ox) / cell), u1 = Mathf.CeilToInt((t.Pos.x + 4.2f - ox) / cell), v0 = Mathf.FloorToInt((t.Pos.y - 4.2f - oz) / cell), v1 = Mathf.CeilToInt((t.Pos.y + 4.2f - oz) / cell);
                    u0 = Mathf.FloorToInt((t.Pos.x - 4.2f - ox) / cell);
                    for (int v = Mathf.Max(0, v0); v <= Mathf.Min(NF - 1, v1); v++) for (int u = Mathf.Max(0, u0); u <= Mathf.Min(NF - 1, u1); u++)
                    {
                        var d = new Vector2(ox + (u + 0.5f) * cell - t.Pos.x, oz + (v + 0.5f) * cell - t.Pos.y);
                        float s = Vector2.Dot(d, wind), c = d.x * wind.y - d.y * wind.x, r = d.magnitude;
                        float well = -0.09f * Mathf.Exp(-Sq(r / (0.6f + r0 * 2f)));                                                   // the well round the foot
                        float scour = -0.06f * Mathf.Exp(-Sq((d + wind * (0.55f + r0)).magnitude / 0.85f));                         // the crescent the wind digs in front
                        float tail = s > 0.1f ? 0.08f * Mathf.SmoothStep(0.1f, 1.3f, s) * Mathf.Exp(-s / 2.0f) * Mathf.Exp(-Sq(c / (0.38f + 0.16f * s))) : 0f; // the tail behind, widening and dying
                        w.FeetPx[v * NF + u] += well + scour + tail;
                    }
                }
            }
            w.Feet.SetPixelData(w.FeetPx, 0); w.Feet.Apply(false, false);
        }
        static float Sq(float x) => x * x;

        /// <summary>Everything this class made goes; the globals are zero (the shader's lines do nothing)</summary>
        public static void Release()
        {
            if (data != null) { data.CellChanged -= Changed; data = null; }
            LightNow(false); if (noise) Object.Destroy(noise); noise = null; pivs.Clear(); for (int k = 0; k < 4; k++) { lwArr[k] = Vector4.zero; lwWall[k] = 1f; } Shader.SetGlobalVectorArray(idLW, lwArr); Shader.SetGlobalFloatArray(idLWWall, lwWall);
            foreach (var w in wins.Values) { if (w.Tex) Object.Destroy(w.Tex); if (w.Feet) Object.Destroy(w.Feet); if (w.Field) Object.Destroy(w.Field); if (w.Cover) Object.Destroy(w.Cover); if (w.Turn) Object.Destroy(w.Turn); } Shader.SetGlobalVector(idCoverOn, Vector4.zero);
            wins.Clear(); Windows = 0; if (sheet) Object.Destroy(sheet); if (sheetMat) Object.Destroy(sheetMat); sheet = null; sheetMat = null; if (stream) Object.Destroy(stream); stream = null; if (ring) Object.Destroy(ring); if (ringMat) Object.Destroy(ringMat); ring = null; ringMat = null; if (plume) Object.Destroy(plume); if (plumeMat) Object.Destroy(plumeMat); plume = null; plumeMat = null;
            foreach (int id in new[] { idA, idB, idC, idWin, idF0, idF1, idFC0, idFC1 }) Shader.SetGlobalVector(id, Vector4.zero);
        }
    }
}
