using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.OfficeRetest5
{
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26, "GO: the lake, facts for a ruling"): the lake at (15..31, 38..52) on seed 1.
    // 1. ice and depth over the lake at the first start's clock (NOT set) and later; walks in from four sides.
    // 2. under water with warmth and health NOT held for 60 s, against 60 s on dry snow; ways out to dry ground or ice.
    // 3. the straight way crash - sleeper 1 against the water; deep places (> 1.2 m) within 60 m of it (seeds 1, 2, 3; LAKE_PART=map).
    // 4. stills from his own camera. Every frame logs Move and the focus; held keys are sent again every update (GateInput sends only on a change).
    public static class Lake73
    {
        static readonly CultureInfo I = CultureInfo.InvariantCulture;
        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static readonly Key[] Keys = { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift };
        static string to, game, part; static int seed;
        static double t0;
        static OneRig O; static ColdBody Cold; static TerrainGen G;
        static bool dead, hold = true;
        static StringBuilder csv; static string phase = ""; static int frame, tries, invalid;
        static Vector3 crash; static Vector2 sleeper;

        public static void Run()
        {
            seed = int.TryParse(Environment.GetEnvironmentVariable("LAKE_SEED"), out var s) ? s : 1;
            part = Environment.GetEnvironmentVariable("LAKE_PART") ?? "all";
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = seed;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/lake/" + (part == "map" ? $"seed{seed}_map/" : ""));
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "lake 960x540");
        }
        static void Log(string s) { log.AppendLine(s); Debug.Log("LAKE73 " + s); }
        static void OnLog(string msg, string stack, LogType type) { if (type != LogType.Log && type != LogType.Warning) errors.Add(msg); }
        static void Tick()
        {
            int code = -1;
            try
            {
                Resend();
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 3000) throw new Exception("timeout 3000 s");
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                if (jobs.Count == 0) code = 0;
            }
            catch (Exception e) { Log("EXCEPTION " + e); code = 1; }
            if (code < 0) return;
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            if (csv != null) Save("frames_last.csv");
            Log($"errors logged {errors.Count}{(errors.Count > 0 ? ": " + errors[0] : "")}");
            Log($"RESULT the lake, seed {seed}, part {part}: done; game {game}");
            File.WriteAllText(to + "lake.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        // the Lead 12-26: GateInput sends keys only on a change, so a held key is lost after a focus change: send the held keys again every update
        static void Resend() { if (!GateInput.On) return; foreach (var k in Keys) if (GateInput.Down(k)) { GateInput.Hold(k, false); GateInput.Hold(k, true); } }
        static void Keep()
        {
            if (!Cold || !hold) return;
            Cold.Warmth = Mathf.Max(Cold.Warmth, 70f);
            Cold.Health = Mathf.Max(Cold.Health, 85f);
        }
        static IEnumerator F() { Keep(); yield return null; Row(); }
        static IEnumerator Secs(float s) { int n = Mathf.RoundToInt(s * 60f); for (int i = 0; i < n; i++) yield return F(); }
        static void AllUp() { foreach (var k in Keys) GateInput.Hold(k, false); }
        static Walker W => O.Valley.Player;
        static Vector3 Me => W.transform.position;
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static float Water(float x, float z) => W.Ground is IWaterGround wg ? wg.WaterDepth(x, z) : -1f;
        static float Ice(float x, float z) => O.Valley.Ground != null ? O.Valley.Ground.IceThickness(x, z) : -1f;
        // the ground as born (the generator, no edits): water depth (level - ground, 0 if none) and its ice
        static float BornDepth(float x, float z) { float l = G.WaterLevel(x, z, out _, out _); return l == GroundData.NoWater ? 0f : Mathf.Max(0f, l - G.Height(x, z)); }
        static float BornIce(float x, float z) { G.WaterLevel(x, z, out var ice, out _); return ice; }
        static float Level(float x, float z) => G.WaterLevel(x, z);
        static GE.Survival.Move.MoveBody MB => W.GetComponent<GE.Survival.Move.MoveBody>();
        static string P(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";
        static string N(float v) => v.ToString("0.###", I);
        static string Focus() { var f = EditorWindow.focusedWindow; return f ? f.GetType().Name : "none"; }
        static float YawTo(Vector2 a, Vector2 b) => Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;
        static Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
        static string Clock() { var s = O.DaySettings.clock; float t = O.Clock.T; return $"clock T {t:0} s of a {DayClock.CycleS(s):0} s cycle ({(t < DayClock.DayS(s) ? "day" : "night")}), daylight {DayClock.Daylight(s, t):0.00}, air {DayClock.AirC(s, t):0.0} C"; }
        static void Save(string name) { File.WriteAllText(to + name, csv.ToString()); csv = null; }
        static void Turn(float yaw)
        {
            var fc = O.Valley.Camera; float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            float ey = Mathf.DeltaAngle(fc.Yaw, yaw);
            if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
        }
        static IEnumerator PlaceAt(Vector2 a, float yaw)
        {
            AllUp();
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw);
            O.Valley.Camera.ResetView(yaw);
            for (int i = 0; i < 60; i++) { Keep(); yield return null; }
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw);
            for (int i = 0; i < 30; i++) { Keep(); yield return null; }
        }
        static void Begin(string name) { tries++; csv = new StringBuilder(Head + "\n"); frame = 0; phase = name; }
        static bool Lost() => GateInput.Down(Key.W) && W.Move.y < 0.5f && W.Move.magnitude < 0.5f;
        static string Under(Vector3 p) { float l = Level(p.x, p.z); return l == GroundData.NoWater ? "no water" : $"water level {l:0.00} (feet {p.y - l:+0.00;-0.00}), live depth {Water(p.x, p.z):0.00}, live ice {Ice(p.x, p.z):0.000}, born depth {BornDepth(p.x, p.z):0.00}, born ice {BornIce(p.x, p.z):0.000}"; }

        static Vector2 C, D, dry; static float arriveYaw;
        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                var t1 = Object.FindAnyObjectByType<TerrainOne>();
                G = t1 ? t1.Gen : null;
                if (O && O.Ready && Cold && G != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0) break;
                yield return null;
            }
            TerrainOne.DebugHud = false;
            crash = Me;
            float w0 = Cold.Warmth, h0 = Cold.Health;
            Log($"OFFICE-RETEST-5 the lake, seed {seed}, part {part}; game {game}; test Lake73");
            Log($"the first start: he stands at {P(crash)}; warmth {w0:0}, health {h0:0}, wet {W.Wet:0.00}; {Clock()} (the clock is NOT set)");
            float best = 1e9f;
            foreach (var sl in CrashWatchSleepers.Made) { if (!sl) continue; var q = XZ(sl.transform.position); float d = (q - XZ(crash)).magnitude; Log($"a sleeper at ({q.x:0.0}, {q.y:0.0}), {d:0} m from the crash"); if (d < best) { best = d; sleeper = q; } }
            Log($"sleeper 1 (the nearest) at ({sleeper.x:0.0}, {sleeper.y:0.0}); MinWalkIce {GroundData.MinWalkIce} m (thinner ice is open water: he walks on the bed)");
            Bodies();
            Corridor();
            if (part == "map") { Line(); yield break; }
            GateInput.Begin();
            double go = EditorApplication.timeSinceStartup + 8;
            while (EditorApplication.timeSinceStartup < go) yield return null;
            yield return GateInput.Click();
            Log($"after the click: {Clock()}");
            MapLake("lake_map_start.csv");
            Line();
            Log("FORCED (part 1 walks and the ways out): placed at each start; warmth held at 70+ and health 85+; the clock NOT set");
            foreach (var d in new[] { new Vector2(0, 1), new Vector2(1, 0), new Vector2(0, -1), new Vector2(-1, 0) }) yield return WalkIn(d);
            yield return Deepest();
            yield return Measure(w0, h0);
            hold = true;
            string[] outs = { "back: S 1 s, the mouse 180 deg, W", "W to the north shore", "W to the east shore", "W to the south shore", "W to the west shore" };
            for (int k = 0; k < outs.Length && !dead; k++) yield return Out(k, outs[k]);
            Log($"later: {Clock()}");
            MapLake("lake_map_later.csv", true);
            yield return Stills();
            Log($"COUNT: tries {tries}, not valid (lost key) {invalid}");
        }

        // the water bodies the generator made near the lake
        static void Bodies()
        {
            var v = G.Valley; if (v == null) { Log("no valley map"); return; }
            for (int k = 0; k < v.WaterBodies; k++)
            {
                var b = v.WaterBox(k);
                bool near = b.Overlaps(new Rect(crash.x - 400f, crash.z - 400f, 800f, 800f)) || b.Overlaps(new Rect(sleeper.x - 200f, sleeper.y - 200f, 400f, 400f));
                if (near) Log($"water body {k}: box x {b.xMin:0}..{b.xMax:0}, z {b.yMin:0}..{b.yMax:0}; level {v.WaterLevelOf(k):0.00}; frozen by its kind: {v.WaterIceOf(k)}");
            }
            Log($"river frozen (some of it): {v.RiverFrozen}");
        }

        // the lake grid, 1 m: born and live depth and ice
        static void MapLake(string name, bool compare = false)
        {
            var sb = new StringBuilder("x,z,ground,level,bornDepth,bornIce,liveDepth,liveIce\n");
            float maxD = 0f, maxIce = 0f, minIce = 9f; int wet = 0, open = 0, iced = 0, diff = 0; Vector2 deep = Vector2.zero;
            var pic = new StringBuilder(); var picI = new StringBuilder();
            for (int z = 80; z >= 25; z--)
            {
                pic.Append($"z {z,3} "); picI.Append($"z {z,3} ");
                for (int x = 0; x <= 45; x++)
                {
                    float bd = BornDepth(x, z), bi = BornIce(x, z), ld = Water(x, z), li = Ice(x, z), lv = Level(x, z);
                    sb.Append(x).Append(',').Append(z).Append(',').Append(N(G.Height(x, z))).Append(',').Append(lv == GroundData.NoWater ? "" : N(lv)).Append(',').Append(N(bd)).Append(',').Append(N(bi)).Append(',').Append(N(ld)).Append(',').Append(N(li)).Append('\n');
                    if (bd > 0.005f) { wet++; if (x >= 15 && x <= 31 && z >= 38 && z <= 52 && li < GroundData.MinWalkIce && bd > maxD) { maxD = bd; deep = new Vector2(x, z); } if (bi >= GroundData.MinWalkIce) iced++; else open++; maxIce = Mathf.Max(maxIce, bi); minIce = Mathf.Min(minIce, bi); if (Mathf.Abs(bi - li) > 0.005f) diff++; }
                    pic.Append(bd <= 0.005f ? '.' : bd < 0.5f ? '1' : bd < 1.2f ? '2' : bd < 1.7f ? '3' : bd < 3f ? '4' : '5');
                    picI.Append(bd <= 0.005f ? '.' : li < 0.005f ? 'o' : li < GroundData.MinWalkIce ? 't' : li < 0.15f ? 'i' : 'I');
                }
                pic.Append('\n'); picI.Append('\n');
            }
            File.WriteAllText(to + name, sb.ToString());
            if (!compare) C = deep;
            Log($"{name}: x 0..45, z 25..80, 1 m: {wet} wet cells; deepest OPEN water inside (15..31, 38..52): {maxD:0.00} m at ({deep.x:0}, {deep.y:0}); ice {minIce:0.000}..{maxIce:0.000} m; cells with walkable ice (>= {GroundData.MinWalkIce}) {iced}, open {open}; cells where the live ice differs from the born ice: {diff}");
            if (!compare)
            {
                Log("DEPTH picture (columns x 0..45 left to right, rows north to south): . dry, 1 under 0.5 m, 2 0.5-1.2, 3 1.2-1.7, 4 1.7-3, 5 over 3 m\n" + pic);
                Log("ICE picture (live): . dry, o open (no ice), t thin (< 0.05, not walkable), i 0.05-0.15, I 0.15 or more\n" + picI);
            }
        }

        // the straight way crash -> sleeper 1 (and home the same line): water along it, 1 m
        static void Line()
        {
            var a = XZ(crash); var b = sleeper; float L = (b - a).magnitude; float maxD = 0f, at = 0f, near = 1e9f; bool inW = false; float s0 = 0f; float iceMin = 9f, dMax = 0f;
            var prof = new StringBuilder("s,x,z,bornDepth,bornIce,open,overHead\n"); bool inO = false; float o0 = 0f, oMax = 0f; Vector2 oAt = Vector2.zero;
            for (float s = 0f; s <= L; s += 1f)
            {
                var p = Vector2.Lerp(a, b, s / L); float bd = BornDepth(p.x, p.y), bi = BornIce(p.x, p.y);
                bool open = bd > 0.005f && bi < GroundData.MinWalkIce;
                prof.Append($"{s:0},{p.x:0.0},{p.y:0.0},{bd:0.000},{bi:0.000},{(open ? 1 : 0)},{(open && bd > 1.7f ? 1 : 0)}\n");
                if (open && !inO) { inO = true; o0 = s; oMax = 0f; }
                if (open && bd > oMax) { oMax = bd; oAt = p; }
                if (!open && inO) { inO = false; var q0 = Vector2.Lerp(a, b, o0 / L); var q1 = Vector2.Lerp(a, b, s / L); Log($"STRAIGHT WAY OPEN WATER from {o0:0} to {s:0} m ({s - o0:0} m): enters ({q0.x:0.0}, {q0.y:0.0}), deepest {oMax:0.00} m at ({oAt.x:0.0}, {oAt.y:0.0}), leaves ({q1.x:0.0}, {q1.y:0.0})"); }
                for (int x = 15; x <= 31; x++) for (int z = 38; z <= 52; z++) if (BornDepth(x, z) > 0.005f) near = Mathf.Min(near, (new Vector2(x, z) - p).magnitude);
                if (bd > 0.005f && !inW) { inW = true; s0 = s; iceMin = 9f; dMax = 0f; }
                if (inW) { iceMin = Mathf.Min(iceMin, bi); dMax = Mathf.Max(dMax, bd); }
                if (bd <= 0.005f && inW) { inW = false; var q = Vector2.Lerp(a, b, s0 / L); Log($"STRAIGHT WAY in water from {s0:0} to {s:0} m from the crash (enters at ({q.x:0.0}, {q.y:0.0})): deepest {dMax:0.00} m, born ice {iceMin:0.000} m at its thinnest ({(iceMin >= GroundData.MinWalkIce ? "walkable all the way" : "open water somewhere")})"); }
                if (bd > maxD) { maxD = bd; at = s; }
            }
            File.WriteAllText(to + "straight_way_profile.csv", prof.ToString());
            var m = Vector2.Lerp(a, b, at / L);
            Log($"STRAIGHT WAY crash ({a.x:0.0}, {a.y:0.0}) -> sleeper 1 ({b.x:0.0}, {b.y:0.0}), {L:0} m: deepest water on it {maxD:0.00} m at {at:0} m ({m.x:0.0}, {m.y:0.0}); nearest it comes to the lake's water (15..31, 38..52): {near:0.0} m");
        }

        // deep places (> 1.2 m born depth) within 60 m of the straight way, 2 m grid, joined into places
        static void Corridor()
        {
            var a = XZ(crash); var b = sleeper; var dir = (b - a).normalized; var nrm = new Vector2(-dir.y, dir.x); float L = (b - a).magnitude;
            int nu = Mathf.CeilToInt((L + 120f) / 2f), nv = 61; var deep = new bool[nu, nv]; var dd = new float[nu, nv];
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { var p = a + dir * (-60f + i * 2f) + nrm * (-60f + j * 2f); float d = BornDepth(p.x, p.y); dd[i, j] = d; deep[i, j] = d > 1.2f && SegDist(p, a, b) <= 60f; }
            float oBest = 1e9f, oD = 0f, oI = 0f; Vector2 oP = Vector2.zero;
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { if (!deep[i, j]) continue; var p = a + dir * (-60f + i * 2f) + nrm * (-60f + j * 2f); float bi = BornIce(p.x, p.y); if (bi >= GroundData.MinWalkIce) continue; float sd = SegDist(p, a, b); if (sd < oBest) { oBest = sd; oP = p; oD = dd[i, j]; oI = bi; } }
            Log(oBest < 1e8f ? $"NEAREST OPEN WATER deeper than 1.2 m beside the straight way (2 m grid, within 60 m): ({oP.x:0}, {oP.y:0}), {oBest:0.0} m from the line, depth {oD:0.00} m, born ice {oI:0.000} m" : "NEAREST OPEN WATER deeper than 1.2 m beside the straight way: none within 60 m");
            var seen = new bool[nu, nv]; int n = 0;
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++)
            {
                if (!deep[i, j] || seen[i, j]) continue;
                var st = new Stack<(int, int)>(); st.Push((i, j)); seen[i, j] = true; int cells = 0; float mx = 0f; Vector2 mp = Vector2.zero, sum = Vector2.zero; float dl = 1e9f, imin = 9f, imax = 0f;
                while (st.Count > 0)
                {
                    var (u, v) = st.Pop(); cells++; var p = a + dir * (-60f + u * 2f) + nrm * (-60f + v * 2f); sum += p; float bi = BornIce(p.x, p.y); imin = Mathf.Min(imin, bi); imax = Mathf.Max(imax, bi);
                    if (dd[u, v] > mx) { mx = dd[u, v]; mp = p; } dl = Mathf.Min(dl, SegDist(p, a, b));
                    foreach (var (du, dv) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int x = u + du, y = v + dv; if (x >= 0 && y >= 0 && x < nu && y < nv && deep[x, y] && !seen[x, y]) { seen[x, y] = true; st.Push((x, y)); } }
                }
                n++; var c = sum / cells;
                Log($"DEEP PLACE {n} (seed {seed}): middle ({c.x:0}, {c.y:0}), {cells * 4} m2 deeper than 1.2 m, deepest {mx:0.00} m at ({mp.x:0}, {mp.y:0}); {dl:0} m from the straight way; born ice over it {imin:0.000}..{imax:0.000} m ({(imin >= GroundData.MinWalkIce ? "all walkable ice" : imax < GroundData.MinWalkIce ? "all open" : "part open")})");
            }
            Log($"DEEP PLACES within 60 m of the straight way crash-sleeper 1, seed {seed}: {n}");
        }
        static float SegDist(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (a + ab * t - p).magnitude; }

        // a walk in from one side toward the lake's deepest point: where he steps onto ice or into water
        static IEnumerator WalkIn(Vector2 d)
        {
            var sh = C; int dryRun = 0;
            for (float m = 0f; m < 60f && dryRun < 3; m += 1f) { var p = C + d * m; if (BornDepth(p.x, p.y) <= 0.005f) dryRun++; else { dryRun = 0; sh = p; } }
            var st = sh + d * 10f; float y0 = YawTo(st, C);
            string side = d.y > 0 ? "north" : d.y < 0 ? "south" : d.x > 0 ? "east" : "west";
            yield return PlaceAt(st, y0);
            Begin("walk in from the " + side); int n = tries;
            GateInput.Hold(Key.W, true);
            string was = "land"; bool lost = false; var tr = new List<Vector3>(); int events = 0;
            for (int f = 0; f < 50 * 60; f++)
            {
                Turn(YawTo(XZ(Me), C));
                yield return F();
                if (f > 5 && Lost()) { lost = true; break; }
                var p = Me; tr.Add(p);
                float ld = W.WaterHere, li = Ice(p.x, p.z), bd = BornDepth(p.x, p.z);
                string now = bd <= 0.005f ? "land" : ld > 0.005f ? "in the water" : "on ice";
                if (now != was) { events++; Log($"   try {n} from the {side}: {was} -> {now} at {P(p)}, {(XZ(p) - st).magnitude:0.0} m from the start; {Under(p)}; Move.y {W.Move.y:0.0}, focus {Focus()}"); was = now; }
                if ((XZ(p) - C).magnitude < 1f) { Log($"   try {n} from the {side}: reached the deepest point {P(p)}; {Under(p)}"); break; }
                if (tr.Count > 120 && (p - tr[tr.Count - 121]).magnitude < 0.3f) { Log($"   try {n} from the {side}: HELD at {P(p)}, refused {MB.Refused}, slope {MB.SlopeDeg:0} deg; {Under(p)}"); break; }
            }
            if (lost) { invalid++; Log($"   try {n} from the {side}: NOT VALID: Move 0 while W was held (lost key)"); }
            Log($"WALK IN {n} from the {side} (start ({st.x:0.0}, {st.y:0.0}), the shore at ({sh.x:0.0}, {sh.y:0.0})): ended {was} at {P(Me)}; {events} changes{(lost ? "; NOT VALID" : "")}");
            AllUp(); Save($"walkin_{side}_frames.csv");
        }

        // the deepest place he can walk to: walk from the side whose walk got nearest the deepest point
        static IEnumerator Deepest()
        {
            float bestD = -1f; Vector2 bestSt = C;
            foreach (var d in new[] { new Vector2(0, 1), new Vector2(1, 0), new Vector2(0, -1), new Vector2(-1, 0) })
            { var sh = C; int r = 0; for (float m = 0f; m < 60f && r < 3; m += 1f) { var p = C + d * m; if (BornDepth(p.x, p.y) <= 0.005f) r++; else { r = 0; sh = p; } } var st = sh + d * 10f; float dist = (st - C).magnitude; if (bestD < 0f || dist < bestD) { bestD = dist; bestSt = st; } }
            yield return PlaceAt(bestSt, YawTo(bestSt, C));
            Begin("to the deepest place"); GateInput.Hold(Key.W, true);
            float deepest = 0f; Vector2 at = bestSt; var tr = new List<Vector3>();
            for (int f = 0; f < 50 * 60; f++)
            {
                Turn(YawTo(XZ(Me), C)); yield return F(); var p = Me; tr.Add(p);
                if (W.WaterHere > deepest) { deepest = W.WaterHere; at = XZ(p); }
                if ((XZ(p) - C).magnitude < 1f) break;
                if (tr.Count > 120 && (p - tr[tr.Count - 121]).magnitude < 0.3f) break;
            }
            AllUp(); Save("to_deepest_frames.csv");
            D = at; arriveYaw = YawTo(bestSt, C);
            Log($"DEEPEST he walks to: {deepest:0.00} m at ({D.x:0.0}, {D.y:0.0}) (walked in from ({bestSt.x:0.0}, {bestSt.y:0.0})); the deepest born point is ({C.x:0}, {C.y:0}) at {BornDepth(C.x, C.y):0.00} m");
            // dry snow beside: the nearest place at least 4 m from any water
            float bd = 1e9f; dry = D;
            for (float r = 4f; r < 60f && bd > 1e8f; r += 2f) for (float a = 0f; a < 360f; a += 10f)
            {
                var q = D + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * r; bool ok = true;
                for (float u = -4f; u <= 4f && ok; u += 2f) for (float v = -4f; v <= 4f && ok; v += 2f) if (BornDepth(q.x + u, q.y + v) > 0.005f) ok = false;
                if (ok && r < bd) { bd = r; dry = q; }
            }
            Log($"dry snow beside: ({dry.x:0.0}, {dry.y:0.0}), {bd:0} m from the deep place");
        }

        // 60 s on dry snow, then 60 s at the deep place; warmth and health NOT held
        static IEnumerator Measure(float w0, float h0)
        {
            var c = O.Valley.Camera;
            for (int k = 0; k < 2; k++)
            {
                var at = k == 0 ? dry : D; string where = k == 0 ? "dry snow" : "the deep place";
                yield return PlaceAt(at, arriveYaw);
                W.Wet = 0f; Cold.Warmth = w0; Cold.Health = h0; hold = false;
                Log($"MEASURE {where} at {P(Me)}: FORCED at its start: wet 0, warmth {w0:0} and health {h0:0} (the first start's values); then NOT held, no keys, 60 s; {Clock()}");
                Begin("stand 60 s on " + where);
                for (int s = 0; s <= 60; s += 5)
                {
                    var p = Me; var cp = c.transform.position; float lv = Level(cp.x, cp.z); float head = p.y + (W.Controller ? W.Controller.height : 1.8f);
                    var e = W.Env;
                    Log($"   {where} {s,2} s: wet {W.Wet:0.00}, warmth {Cold.Warmth:0.0}, health {Cold.Health:0.0}, felt {e.FeltC:0.0} C (wet -{e.WetC:0.0}), dying {Cold.Dying}; water {W.WaterHere:0.00} m; head {(lv == GroundData.NoWater ? "no water" : $"{head - lv:+0.00;-0.00} m to the surface")}; camera {(lv == GroundData.NoWater ? "no water" : $"{cp.y - lv:+0.00;-0.00} m to the surface")}; fog {RenderSettings.fog} {RenderSettings.fogColor} {RenderSettings.fogDensity:0.0000}; Move.y {W.Move.y:0.0}, focus {Focus()}");
                    if (s < 60) yield return Secs(5f);
                    if (Cold.Dying) { Log($"   {where}: DYING at {s + 5} s"); break; }
                }
                Save(k == 0 ? "measure_dry_frames.csv" : "measure_deep_frames.csv");
                hold = true; Keep();
            }
        }

        // a way out from the deep place to dry ground or ice; where the bank refuses him for 1.5 s, Space every 0.5 s with W
        static IEnumerator Out(int k, string name)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                yield return PlaceAt(D, arriveYaw);
                Begin(name); int n = tries; bool lost = false; int taps = 0; float tOut = -1f; string refusedAt = "";
                if (k == 0) { GateInput.Hold(Key.S, true); yield return Secs(1f); GateInput.Hold(Key.S, false); for (int i = 0; i < 60; i++) { Turn(arriveYaw + 180f); yield return F(); } }
                float yaw = k == 0 ? arriveYaw + 180f : (k - 1) * 90f;
                GateInput.Hold(Key.W, true);
                var tr = new List<Vector3>(); int outF = 0; int spaceFrom = -1;
                for (int f = 0; f < 45 * 60; f++)
                {
                    Turn(yaw);
                    if (spaceFrom >= 0 && (f - spaceFrom) % 30 == 0) { GateInput.Hold(Key.Space, true); taps++; }
                    if (spaceFrom >= 0 && (f - spaceFrom) % 30 == 4) GateInput.Hold(Key.Space, false);
                    yield return F();
                    if (f > 5 && Lost()) { lost = true; break; }
                    var p = Me; tr.Add(p);
                    bool outNow = W.WaterHere < 0.005f && (BornDepth(p.x, p.z) <= 0.005f || Ice(p.x, p.z) >= GroundData.MinWalkIce);
                    outF = outNow ? outF + 1 : 0;
                    if (outF >= 30) { tOut = f / 60f; break; }
                    if (spaceFrom < 0 && tr.Count > 90 && (p - tr[tr.Count - 91]).magnitude < 0.2f) { spaceFrom = f; refusedAt = $"refused at {P(p)} after {f / 60f:0.0} s (slope {MB.SlopeDeg:0} deg, water {W.WaterHere:0.00}); Space taps from there"; }
                }
                GateInput.Hold(Key.Space, false); AllUp();
                var e = Me; bool onIce = BornDepth(e.x, e.z) > 0.005f;
                string res = tOut >= 0f ? $"OUT on {(onIce ? $"ice {Ice(e.x, e.z):0.000} m" : "dry ground")} at {P(e)} in {tOut + (k == 0 ? 2f : 0f):0.0} s{(k == 0 ? " (S 1 s and the turn 1 s included)" : "")}" : $"NOT out in 45 s: at {P(e)}, water {W.WaterHere:0.00} m, refused {MB.Refused}";
                Log($"WAY OUT {n} ({name}): {res}{(refusedAt != "" ? "; " + refusedAt + $", {taps} taps" : "")}{(lost ? " -- NOT VALID: Move 0 while W was held (lost key)" : "")}");
                Save($"out{n}_frames.csv");
                if (!lost) yield break; invalid++;
            }
        }

        static IEnumerator Stills()
        {
            // the places: under water (the deep place), the shore (the start of the walk from the crash's side) looking at the lake, where the straight way meets the water
            var a = XZ(crash); var b = sleeper; float L = (b - a).magnitude; Vector2 meet = Vector2.zero; bool found = false; Vector2 nearP = a; float nd = 1e9f;
            for (float s = 0f; s <= L; s += 1f) { var p = Vector2.Lerp(a, b, s / L); if (!found && BornDepth(p.x, p.y) > 0.005f) { meet = Vector2.Lerp(a, b, Mathf.Max(0f, s - 6f) / L); found = true; } float d = (p - C).magnitude; if (d < nd) { nd = d; nearP = p; } }
            if (!found) meet = nearP;
            var shore = C; { var d = (a - C).normalized; int r = 0; for (float m = 0f; m < 80f && r < 3; m += 1f) { var p = C + d * m; if (BornDepth(p.x, p.y) <= 0.005f) r++; else { r = 0; shore = p; } } shore += (a - C).normalized * 4f; }
            var s0 = O.DaySettings.clock; float firstT = O.Clock.T;
            var looks = new (string, float)[] { ("first", firstT), ("day", DayClock.DayS(s0) * 0.5f), ("night", DayClock.DayS(s0) + DayClock.NightS(s0) * 0.5f) };
            foreach (var (lk, t) in looks)
            {
                if (lk != "first") O.Clock.Set(t);
                Log($"stills '{lk}': {Clock()}{(lk == "first" ? " (as the clock ran, not set)" : " (FORCED: the clock set for this still)")}");
                yield return Shot($"under_water_{lk}.png", D, arriveYaw, true);
                yield return Shot($"shore_to_lake_{lk}.png", shore, YawTo(shore, C), false);
                yield return Shot($"way_meets_water_{lk}.png", meet, YawTo(a, b) + (YawTo(a, b) > 0f ? 0f : 0f), false);
            }
        }
        static IEnumerator Shot(string name, Vector2 at, float yaw, bool walk)
        {
            yield return PlaceAt(at, yaw);
            if (walk) { GateInput.Hold(Key.W, true); for (int i = 0; i < 30; i++) { Turn(yaw); Keep(); yield return null; } GateInput.Hold(Key.W, false); }
            for (int i = 0; i < 30; i++) { Keep(); yield return null; }
            var c = O.Valley.Camera.Cam; var cp = c.transform.position; float lv = Level(cp.x, cp.z);
            var rt = RenderTexture.GetTemporary(960, 540, 24); var was0 = c.targetTexture; c.targetTexture = rt; c.Render(); c.targetTexture = was0;
            var was = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); t.Apply();
            RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(to + name, t.EncodeToPNG()); Object.Destroy(t);
            Log($"still {name}: him at {P(Me)}, facing {yaw:0} deg; the camera at y {cp.y:0.00}, {(lv == GroundData.NoWater ? "no water under the camera" : $"{cp.y - lv:+0.00;-0.00} m to the water's surface")}; {Under(Me)}");
        }
        const string Head = "frame,t,phase,x,y,z,keyW,keyA,keyD,keyS,keySpace,walkerMoveX,walkerMoveY,focus,keysDead,timeScale,held,heldShare,speedFactor,walkSpeedTop,waterHere,ice,wet,snowLoose,crust,grounded,collision,flatVelX,flatVelZ,flatVelMag,speedGot,ccVelY,mbSpeedShare,mbSnowShare,mbWadeShare,mbSlopeDeg,mbFallDeg,mbRefused,mbScramble,mbSliding,mbHands,mbKind,mbSunk,mbSinkShare,stamina,exhausted,teleports,moveNote,yaw,surfaceY,feetMinusSurface";
        static void Row()
        {
            if (csv == null || !W) return;
            var w = W; var p = w.transform.position; var mb = MB; var kb = Keyboard.current; var cc = w.Controller;
            var fv = w.FlatVelocity;
            var fw = EditorWindow.focusedWindow;
            string Bo(bool b) => b ? "1" : "0";
            csv.Append(frame++).Append(',').Append(N(Time.time)).Append(',').Append(phase).Append(',')
               .Append(N(p.x)).Append(',').Append(N(p.y)).Append(',').Append(N(p.z)).Append(',')
               .Append(Bo(kb != null && kb.wKey.isPressed)).Append(',').Append(Bo(kb != null && kb.aKey.isPressed)).Append(',').Append(Bo(kb != null && kb.dKey.isPressed)).Append(',').Append(Bo(kb != null && kb.sKey.isPressed)).Append(',').Append(Bo(kb != null && kb.spaceKey.isPressed)).Append(',')
               .Append(N(w.Move.x)).Append(',').Append(N(w.Move.y)).Append(',')
               .Append(fw ? fw.GetType().Name : "none").Append(',').Append(Bo(CrashWatchRestart.KeysDead)).Append(',').Append(N(Time.timeScale)).Append(',')
               .Append(Bo(w.Held)).Append(',').Append(N(w.HeldSpeedShare)).Append(',').Append(N(w.SpeedFactor)).Append(',').Append(N(w.Settings != null ? w.Settings.walkSpeed * w.SpeedFactor : -1f)).Append(',')
               .Append(N(w.WaterHere)).Append(',').Append(N(Ice(p.x, p.z))).Append(',').Append(N(w.Wet)).Append(',').Append(N(w.SnowHere)).Append(',').Append(N(w.CrustHere)).Append(',')
               .Append(Bo(w.Grounded)).Append(',').Append(cc ? cc.collisionFlags.ToString().Replace(", ", "+") : "-").Append(',')
               .Append(N(fv.x)).Append(',').Append(N(fv.z)).Append(',').Append(N(new Vector2(fv.x, fv.z).magnitude)).Append(',').Append(N(w.Speed)).Append(',').Append(N(cc ? cc.velocity.y : 0f)).Append(',');
            if (mb) csv.Append(N(mb.SpeedShare)).Append(',').Append(N(mb.SnowShare)).Append(',').Append(N(mb.WadeShare)).Append(',').Append(N(mb.SlopeDeg)).Append(',').Append(N(mb.FallDeg)).Append(',')
                       .Append(Bo(mb.Refused)).Append(',').Append(Bo(mb.Scramble)).Append(',').Append(Bo(mb.Sliding)).Append(',').Append(Bo(mb.Hands)).Append(',').Append(mb.Kind).Append(',').Append(N(mb.Sunk)).Append(',').Append(N(mb.SinkShare)).Append(',').Append(N(mb.Stamina)).Append(',').Append(Bo(mb.Exhausted)).Append(',');
            else csv.Append(",,,,,,,,,,,,,,");
            float sy = Top(p.x, p.z);
            csv.Append(w.Teleports).Append(',').Append((w.MoveNote ?? "").Replace(',', ';')).Append(',').Append(N(O.Valley.Camera.Yaw)).Append(',').Append(N(sy)).Append(',').Append(N(p.y - sy)).AppendLine();
        }
    }
}
