using System.Collections.Generic;
using System.IO;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 layers 1 to 4, drawn from above with no Play: one sheet per layer, seeds 1, 2, 3 side by side, north up, 1 px = 0.625 m, each panel centred on the start site.
    // 1 bare land + water + wind; 2 + where the site sits (and the old place); 3 + slide line and the eight pieces; 4 the land after the stamps, faces over 45 degrees marked.
    public static class CwLayerSheets
    {
        const string Out = "../reports/world/crash-rebuild/";
        const int N = 512, Gap = 16, Head = 34, Foot = 12, SheetW = Gap + 3 * (N + Gap), SheetH = Head + N + Foot; const float Px = 0.625f, SteepDeg = 45f;
        static Color[] col;
        static readonly Dictionary<char, string> Font = new Dictionary<char, string> {
            {'0',"111101101101111"},{'1',"010110010010111"},{'2',"111001111100111"},{'3',"111001111001111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},{'7',"111001001001001"},{'8',"111101111101111"},{'9',"111101111001111"},
            {'S',"111100111001111"},{'E',"111100111100111"},{'D',"110101101101110"},{'M',"101111111101101"},{' ',"000000000000000"} };
        static void Set(int x, int y, Color k) { if (x >= 0 && y >= 0 && x < SheetW && y < SheetH) col[y * SheetW + x] = k; }
        static void Text(string s, int x, int yTop, int sc, Color k) { foreach (char ch in s) { var b = Font[ch]; for (int r = 0; r < 5; r++) for (int c = 0; c < 3; c++) if (b[r * 3 + c] == '1') for (int v = 0; v < sc; v++) for (int u = 0; u < sc; u++) Set(x + c * sc + u, yTop - r * sc - v, k); x += 4 * sc; } }
        static void Disc(float x, float y, Color k, float r) { int R = Mathf.CeilToInt(r); for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) if (i * i + j * j <= r * r) Set(Mathf.RoundToInt(x) + i, Mathf.RoundToInt(y) + j, k); }
        static void Seg(Vector2 a, Vector2 b, Color k, float r, float dash = 0f) { float len = Vector2.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f)); for (int s = 0; s <= n; s++) { float t = s / (float)n; if (dash > 0f && Mathf.Repeat(t * len, dash * 2f) > dash) continue; var p = Vector2.Lerp(a, b, t); Disc(p.x, p.y, k, r); } }
        static void Arrow(Vector2 a, Vector2 b, Color k, float r, float head, float dash = 0f) { var d = (b - a).normalized; var n = new Vector2(d.y, -d.x); Seg(a, b, k, r, dash); Seg(b, b - d * head + n * head * 0.5f, k, r); Seg(b, b - d * head - n * head * 0.5f, k, r); }

        sealed class Seed { public int Id; public TerrainGen G; public CrashLayout L, Old; public Vector2 C; public float[] Bare, Shaped, Tint; public bool[] Wet; public float Lo, Hi; public int SteepCrash, SteepLand; public float SteepMax; }
        public static void Run()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(CwScan.TerrainPath); var site = t.startSiteOn ? new Vector3(t.startSiteM.x, 0f, t.startSiteM.y) : Vector3.zero;
                var seeds = new List<Seed>();
                foreach (int id in new[] { 1, 2, 3 })
                {
                    var s = new Seed { Id = id, G = new TerrainGen(id, t.shape) { Scale = TerrainOne.Scales[0] }, C = new Vector2(site.x, site.z) }; s.G.Stamps = new LandStamps();
                    float wind = CrashLayout.WindTowardDeg(s.G, site); s.Old = CrashLayout.Unmoved(s.G, site, wind); s.L = CrashLayout.Make(s.G, site, wind); if (!s.L.Ok) code = 1;
                    int M = N + 2; s.Bare = new float[M * M]; s.Shaped = new float[M * M]; s.Tint = new float[M * M]; s.Wet = new bool[M * M]; s.Lo = float.MaxValue; s.Hi = float.MinValue;
                    for (int j = 0; j < M; j++) for (int i = 0; i < M; i++)
                    {
                        float x = s.C.x + (i - 1 - N / 2) * Px, z = s.C.y + (j - 1 - N / 2) * Px; int q = j * M + i;
                        float b = s.G.BareHeight(x, z); s.Bare[q] = b; s.Shaped[q] = s.G.Height(x, z); s.Tint[q] = s.G.Stamps.TintAt(x, z); s.Wet[q] = s.G.WaterLevel(x, z) > b + 0.05f; s.Lo = Mathf.Min(s.Lo, b); s.Hi = Mathf.Max(s.Hi, b);
                    }
                    seeds.Add(s);
                    Debug.Log($"CW layers: seed {id}: at the unmoved place water comes within {s.Old.ShapeToWaterM:0.0} m of the crash's true shape (40 = 40 or more; under 0 = inside it); the box round the shape is what the search tests");
                    if (!s.L.Ok)
                    {
                        float keep = CrashLayout.R.WaterMarginM; bool stay = false, any = false;
                        for (float m = keep - 1f; m >= 0f && !(stay && any); m -= 1f)
                        {
                            CrashLayout.R.WaterMarginM = m; s.G.Stamps = new LandStamps(); var w = CrashLayout.Make(s.G, site, wind);
                            if (w.Ok && !any) { any = true; Debug.Log($"CW layers: seed {id}: the {CrashLayout.SearchM:0} m search first finds a place at a water margin of {m:0} m (moved {w.ShiftUpM:0} m upwind, {w.ShiftRightM:0} m right, unevenness {w.RoughM:0.0} m)"); }
                            if (w.Ok && !stay && w.ShiftUpM == 0f && w.ShiftRightM == 0f) { stay = true; Debug.Log($"CW layers: seed {id}: the unmoved place is first kept at a water margin of {m:0} m"); }
                        }
                        CrashLayout.R.WaterMarginM = keep; s.G.Stamps = new LandStamps();
                    }
                    if (!s.L.Ok) for (float lim = CrashLayout.SearchM + 10f; lim <= 300f; lim += 10f) { s.G.Stamps = new LandStamps(); var w = CrashLayout.Make(s.G, site, wind, lim); if (w.Ok) { Debug.Log($"CW layers: seed {id}: REFUSED at {CrashLayout.SearchM:0} m; the search finds a place at a limit of {lim:0} m (moved {w.ShiftUpM:0} m upwind, {w.ShiftRightM:0} m right, unevenness {w.RoughM:0.0} m)"); s.L = w; break; } }
                    if (s.L.WakePut != null && s.L.Stamps.Count > 0)
                    {
                        var l = s.L; var A = new List<(Vector2, float)>(); var B = new List<(Vector2, float)>(); var Cc = new List<(Vector2, float)>(); var F = new List<(Vector2, float)>();
                        foreach (var st in l.Stamps) { float r = st.HalfWidth + Mathf.Max(st.Rim, 0f); A.Add((st.A, r)); A.Add((st.B, r)); }
                        foreach (var f in l.Fires) { if (f.Kind == "ring") Cc.Add((f.At, 1f)); else if (f.Kind == "far") F.Add((f.At, 1f)); else B.Add((f.At, 1f)); }
                        B.Add((l.Pile, 1f));
                        Debug.Log($"CW layers: seed {id}: reach past the box (pieces + 5 m), m: (a) shaped land: {Reach(l, A)}; (b) hull fire, near fires, pile: {Reach(l, B)}; (c) middle ring: {Reach(l, Cc)}; far fire: {(F.Count > 0 ? Reach(l, F) : "none")}");
                        Debug.Log($"CW layers: seed {id}: box {l.BoxA1 - l.BoxA0:0.0} x {l.BoxC1 - l.BoxC0:0.0} m; outline {l.OutA1 - l.OutA0:0.0} x {l.OutC1 - l.OutC0:0.0} m (past the box: left {l.BoxC0 - l.OutC0:+0.0;-0.0}, right {l.OutC1 - l.BoxC1:+0.0;-0.0}, nose end {l.BoxA0 - l.OutA0:+0.0;-0.0}, tail end {l.OutA1 - l.BoxA1:+0.0;-0.0}); with the {CrashLayout.R.WaterMarginM:0} m water margin {l.OutA1 - l.OutA0 + 2f * CrashLayout.R.WaterMarginM:0.0} x {l.OutC1 - l.OutC0 + 2f * CrashLayout.R.WaterMarginM:0.0} m");
                        float wOut = float.MaxValue; for (float a = l.OutA0; a <= l.OutA1; a += 1f) for (float c = l.OutC0; c <= l.OutC1; c += 1f) if (a < l.OutA0 + 1f || a > l.OutA1 - 1f || c < l.OutC0 + 1f || c > l.OutC1 - 1f) wOut = Mathf.Min(wOut, ToWater(s.G, l.FromFrame(a, c), 40f));
                        string fires = ""; foreach (var f in l.Fires) if (f.Kind == "ring" || f.Kind == "far") fires += $" {f.Kind} {ToWater(s.G, f.At, 60f):0}";
                        Debug.Log($"CW layers: seed {id}: his place is {ToWater(s.G, l.Stand):0} m from water (at the unmoved place {(s.Old.WakePut != null ? ToWater(s.G, s.Old.Stand).ToString("0") : "?")} m); the outline's edge is {(wOut >= 40f ? "40+" : wOut.ToString("0"))} m from water at its nearest; fires outside the outline, m from water (60 = 60 or more):{fires}");
                    }
                    Debug.Log($"CW layers: seed {id}: wind blows toward {s.L.WindToward:0}, slide heads {s.L.SlideDeg:0}; old place unevenness {(s.Old.RoughM == float.MaxValue ? "wet (no reading)" : s.Old.RoughM.ToString("0.0") + " m")}, kept place {s.L.RoughM:0.0} m, moved {s.L.ShiftUpM:0} m upwind and {s.L.ShiftRightM:0} m right; land in the picture {s.Lo:0} to {s.Hi:0} m high; {(s.L.Ok ? "IN RANGE" : "NOT IN RANGE")}");
                }
                for (int layer = 1; layer <= 4; layer++) Sheet(seeds, layer);
                foreach (var s in seeds) Debug.Log($"CW layers: seed {s.Id}: faces over {SteepDeg:0} degrees after the stamps: {s.SteepCrash * Px * Px:0} m2 on ground the crash shaped (steepest {s.SteepMax:0} degrees), {s.SteepLand * Px * Px:0} m2 on untouched land");
                Debug.Log("CW layers: RESULT: " + (code == 0 ? "PASS" : "FAIL"));
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        static void Sheet(List<Seed> seeds, int layer)
        {
            col = new Color[SheetW * SheetH]; var back = new Color(0.07f, 0.08f, 0.09f); for (int q = 0; q < col.Length; q++) col[q] = back;
            for (int k = 0; k < seeds.Count; k++)
            {
                var s = seeds[k]; int ox = Gap + k * (N + Gap), oy = Foot, M = N + 2; var h = layer == 4 ? s.Shaped : s.Bare;
                Vector2 P(Vector2 w) => new Vector2(ox + (w.x - s.C.x) / Px + N / 2, oy + (w.y - s.C.y) / Px + N / 2);
                if (layer == 4) { s.SteepCrash = 0; s.SteepLand = 0; s.SteepMax = 0f; }
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    int q = (j + 1) * M + i + 1; float gx = (h[q + 1] - h[q - 1]) / (2f * Px), gz = (h[q + M] - h[q - M]) / (2f * Px);
                    float lit = (gx + 1f - gz) / Mathf.Sqrt(1f + gx * gx + gz * gz), tone = Mathf.Lerp(0.42f, 0.86f, Mathf.InverseLerp(s.Lo, s.Hi, h[q])) * Mathf.Clamp(0.55f + 0.45f * lit, 0.3f, 1.2f);
                    var c = new Color(tone, tone, tone * 1.04f);
                    if (Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + 1] / 2f) || Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + M] / 2f)) c *= 0.78f; // a height line every 2 m
                    if (layer == 4)
                    {
                        float d = s.Shaped[q] - s.Bare[q]; c *= 1f - 0.5f * s.Tint[q];
                        if (d > 0.02f) c = Color.Lerp(c, new Color(1f, 0.93f, 0.7f), Mathf.Clamp01(d) * 0.55f); else if (d < -0.02f) c = Color.Lerp(c, new Color(0.2f, 0.3f, 0.55f), Mathf.Clamp01(-d * 2f) * 0.65f);
                        float slope = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                        if (slope > SteepDeg) { c = new Color(1f, 0.1f, 0.55f); bool crash = false; for (int v = -1; v <= 1 && !crash; v++) for (int u = -1; u <= 1; u++) if (Mathf.Abs(s.Shaped[q + v * M + u] - s.Bare[q + v * M + u]) > 0.005f) { crash = true; break; } if (crash) { s.SteepCrash++; s.SteepMax = Mathf.Max(s.SteepMax, slope); } else s.SteepLand++; }
                    }
                    if (s.Wet[q]) c = new Color(0.1f, 0.27f, 0.52f);
                    col[(oy + j) * SheetW + ox + i] = c;
                }
                // what a later layer adds is clipped to its own panel by drawing on a copy
                var keep = col; var draw = (Color[])col.Clone(); col = draw;
                if (layer >= 2 && layer <= 3)
                {
                    var grey = new Color(0.75f, 0.75f, 0.75f); var white = Color.white;
                    bool moved = s.L.ShiftUpM != 0f || s.L.ShiftRightM != 0f;
                    if (moved && s.Old.WakePut != null) { Rect(s.Old, s.Old.OutA0, s.Old.OutA1, s.Old.OutC0, s.Old.OutC1, P, new Color(0.55f, 0.55f, 0.55f), 0.5f, 0f); Arrow(P(Mid(s.Old)), P(Mid(s.L)), new Color(1f, 0.6f, 0.2f), 0.9f, 9f); }
                    var l = s.L; float m = CrashLayout.R.WaterMarginM;
                    Rect(l, l.BoxA0, l.BoxA1, l.BoxC0, l.BoxC1, P, layer == 2 ? white : white * 0.8f, 0.5f, 0f); // the first box: pieces + 5 m
                    if (layer == 2) { Rect(l, l.OutA0, l.OutA1, l.OutC0, l.OutC1, P, white, 1.5f, 0f); Rect(l, l.OutA0 - m, l.OutA1 + m, l.OutC0 - m, l.OutC1 + m, P, white, 0.7f, 5f); }
                }
                if (layer == 3)
                {
                    var nose = s.L.WakePut.At; Arrow(P(nose + s.L.UpSlide * (CrashLayout.R.TailUpM + 34f)), P(nose + s.L.Slide * 12f), new Color(1f, 0.3f, 0.2f), 1.1f, 12f, 6f);
                    foreach (var p in s.L.Puts) Piece(p, P, p.Wake ? new Color(1f, 0.87f, 0.15f) : p.WalkIn ? new Color(1f, 0.55f, 0.1f) : new Color(0.25f, 0.9f, 1f), p.WalkIn ? 1.3f : 0.6f);
                    var w = P(s.L.Stand); Disc(w.x, w.y, Color.black, 4f); Disc(w.x, w.y, new Color(1f, 0.87f, 0.15f), 2.6f);
                }
                if (layer == 4) foreach (var p in s.L.Puts) Piece(p, P, new Color(0.1f, 0.1f, 0.1f), 0.5f);
                col = keep; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = (oy + j) * SheetW + ox + i; col[q] = draw[q]; }
                // every panel: the wind (blue, points where it blows to), north (white, up), the scale, the seed
                var wc = new Vector2(ox + 40, oy + N - 40); Disc(wc.x, wc.y, new Color(0f, 0f, 0f), 34f); var wd = CrashLayout.Dir(s.L.WindToward); Arrow(wc - wd * 24f, wc + wd * 24f, new Color(0.2f, 0.85f, 1f), 2f, 12f);
                var nc = new Vector2(ox + N - 26, oy + N - 40); Disc(nc.x, nc.y, new Color(0f, 0f, 0f), 22f); Arrow(nc - Vector2.up * 15f, nc + Vector2.up * 15f, Color.white, 0.8f, 8f);
                int bar = Mathf.RoundToInt(50f / Px); for (int y = 0; y < 30; y++) for (int x = 0; x < bar + 16; x++) Set(ox + 8 + x, oy + 8 + y, Color.black);
                for (int y = 0; y < 4; y++) for (int x = 0; x < bar; x++) Set(ox + 16 + x, oy + 14 + y, Color.white); Text("50 M", ox + 16, oy + 33, 2, Color.white);
                Text("SEED " + s.Id, ox, SheetH - 8, 4, Color.white);
            }
            var tex = new Texture2D(SheetW, SheetH, TextureFormat.RGB24, false); tex.SetPixels(col); tex.Apply();
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); Directory.CreateDirectory(dir); File.WriteAllBytes(Path.Combine(dir, $"layer{layer}_seeds123.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        static Vector2 Mid(CrashLayout l) => l.FromFrame((l.OutA0 + l.OutA1) * 0.5f, (l.OutC0 + l.OutC1) * 0.5f);
        static void Rect(CrashLayout l, float a0, float a1, float c0, float c1, System.Func<Vector2, Vector2> P, Color k, float r, float dash)
        {
            var q = new[] { l.FromFrame(a0, c0), l.FromFrame(a1, c0), l.FromFrame(a1, c1), l.FromFrame(a0, c1) };
            for (int e = 0; e < 4; e++) Seg(P(q[e]), P(q[(e + 1) % 4]), k, r, dash);
        }
        // how far a set of things reaches past the first box (pieces + 5 m), per side: left, right, nose end, tail end (minus = stays inside)
        static string Reach(CrashLayout l, List<(Vector2 w, float r)> pts)
        {
            float a0 = float.MaxValue, a1 = float.MinValue, c0 = float.MaxValue, c1 = float.MinValue;
            foreach (var (w, r) in pts) { var q = l.InFrame(w); a0 = Mathf.Min(a0, q.x - r); a1 = Mathf.Max(a1, q.x + r); c0 = Mathf.Min(c0, q.y - r); c1 = Mathf.Max(c1, q.y + r); }
            return $"left {l.BoxC0 - c0:+0.0;-0.0}, right {c1 - l.BoxC1:+0.0;-0.0}, nose end {l.BoxA0 - a0:+0.0;-0.0}, tail end {a1 - l.BoxA1:+0.0;-0.0}";
        }
        static float ToWater(TerrainGen g, Vector2 p, float lookM = 200f)
        {
            float best = lookM; for (float z = -lookM; z <= lookM; z += 1f) for (float x = -lookM; x <= lookM; x += 1f) { float d = Mathf.Sqrt(x * x + z * z); if (d < best && g.WaterLevel(p.x + x, p.y + z) > g.BareHeight(p.x + x, p.y + z) + 0.05f) best = d; }
            return best;
        }
        static void Piece(CrashLayout.Put p, System.Func<Vector2, Vector2> P, Color k, float r)
        {
            var f = p.Fwd; var rt = new Vector2(f.y, -f.x);
            var q = new[] { p.At + f * p.F.AlongLo + rt * p.F.AcrossLo, p.At + f * p.F.AlongHi + rt * p.F.AcrossLo, p.At + f * p.F.AlongHi + rt * p.F.AcrossHi, p.At + f * p.F.AlongLo + rt * p.F.AcrossHi };
            for (int e = 0; e < 4; e++) Seg(P(q[e]), P(q[(e + 1) % 4]), k, r);
        }
    }
}
