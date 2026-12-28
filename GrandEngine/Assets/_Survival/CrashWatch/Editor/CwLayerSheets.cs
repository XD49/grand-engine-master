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
        const int N = 512, Gap = 16, Head = 34, Foot = 12, SheetW = Gap + 3 * (N + Gap), SheetH = Head + N + Foot; const float SteepDeg = 45f; static float Px = 0.625f;
        static Color[] col;
        static readonly Dictionary<char, string> Font = new Dictionary<char, string> {
            {'0',"111101101101111"},{'1',"010110010010111"},{'2',"111001111100111"},{'3',"111001111001111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},{'7',"111001001001001"},{'8',"111101111101111"},{'9',"111101111001111"},
            {'S',"111100111001111"},{'E',"111100111100111"},{'D',"110101101101110"},{'M',"101111111101101"},{' ',"000000000000000"} };
        static void Set(int x, int y, Color k) { if (x >= 0 && y >= 0 && x < SheetW && y < SheetH) col[y * SheetW + x] = k; }
        static void Text(string s, int x, int yTop, int sc, Color k) { foreach (char ch in s) { var b = Font[ch]; for (int r = 0; r < 5; r++) for (int c = 0; c < 3; c++) if (b[r * 3 + c] == '1') for (int v = 0; v < sc; v++) for (int u = 0; u < sc; u++) Set(x + c * sc + u, yTop - r * sc - v, k); x += 4 * sc; } }
        static void Disc(float x, float y, Color k, float r) { int R = Mathf.CeilToInt(r); for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) if (i * i + j * j <= r * r) Set(Mathf.RoundToInt(x) + i, Mathf.RoundToInt(y) + j, k); }
        static void Seg(Vector2 a, Vector2 b, Color k, float r, float dash = 0f) { float len = Vector2.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f)); for (int s = 0; s <= n; s++) { float t = s / (float)n; if (dash > 0f && Mathf.Repeat(t * len, dash * 2f) > dash) continue; var p = Vector2.Lerp(a, b, t); Disc(p.x, p.y, k, r); } }
        static void Arrow(Vector2 a, Vector2 b, Color k, float r, float head, float dash = 0f) { var d = (b - a).normalized; var n = new Vector2(d.y, -d.x); Seg(a, b, k, r, dash); Seg(b, b - d * head + n * head * 0.5f, k, r); Seg(b, b - d * head - n * head * 0.5f, k, r); }

        sealed class Seed { public int Id; public TerrainGen G; public CrashLayout L, Old; public Vector2 C, Site; public float[] Bare, Shaped, Tint; public bool[] Wet; public float Lo, Hi; public int SteepCrash, SteepLand, Rock; public float SteepMax, CutM, RaiseM, SteepToStand, SteepToHull; public int[] Cat = new int[3]; }
        // the land of one panel, read at the sheet's scale. always: the panel is centred on the middle of the crash; else only when the site moved far.
        static void Sample(Seed s, bool always)
        {
            s.C = s.Site;
            if (s.L.WakePut != null) { var mid = s.L.FromFrame((s.L.OutA0 + s.L.OutA1) * 0.5f, (s.L.OutC0 + s.L.OutC1) * 0.5f); if (always) s.C = mid; else if (Vector2.Distance(mid, s.C) > 60f) { s.C = (s.C + mid) * 0.5f + (mid - s.C).normalized * 20f; Debug.Log($"CW layers: seed {s.Id}: the three-seed picture is centred {Vector2.Distance(s.C, s.Site):0} m off the start site so the whole site shows"); } }
            int M = N + 2; s.Bare = new float[M * M]; s.Shaped = new float[M * M]; s.Tint = new float[M * M]; s.Wet = new bool[M * M]; s.Lo = float.MaxValue; s.Hi = float.MinValue;
            for (int j = 0; j < M; j++) for (int i = 0; i < M; i++)
            {
                float x = s.C.x + (i - 1 - N / 2) * Px, z = s.C.y + (j - 1 - N / 2) * Px; int q = j * M + i;
                float b = s.G.BareHeight(x, z); s.Bare[q] = b; s.Shaped[q] = s.G.Height(x, z); s.Tint[q] = s.G.Stamps.TintAt(x, z); s.Wet[q] = s.G.WaterLevel(x, z) > b + 0.05f; s.Lo = Mathf.Min(s.Lo, b); s.Hi = Mathf.Max(s.Hi, b);
            }
        }
        public static void Run()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(CwScan.TerrainPath); var site = t.startSiteOn ? new Vector3(t.startSiteM.x, 0f, t.startSiteM.y) : Vector3.zero;
                var seeds = new List<Seed>(); string winds = ""; int cw = 0, acw = 0, rcw = 0, racw = 0; var types = new int[3];
                for (int id = 1; id <= 12; id++)
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var s = new Seed { Id = id, G = new TerrainGen(id, t.shape) { Scale = TerrainOne.Scales[0] }, Site = new Vector2(site.x, site.z) }; s.G.Stamps = new LandStamps();
                    float wind = CrashLayout.WindTowardDeg(s.G, site); winds += " seed " + id + ": " + wind.ToString("0") + ";"; s.Old = CrashLayout.Unmoved(s.G, site, wind); s.L = CrashLayout.Make(s.G, site, wind);
                    seeds.Add(s); var l = s.L; types[l.Type]++; if (l.OffWindDeg > 0f) cw++; else acw++; if (l.RolledOffWindDeg > 0f) rcw++; else racw++;
                    if (!l.Ok) { code = 1; Debug.Log($"CW layers: seed {id}: NOT PLACED within the {CrashLayout.SearchM:0} m limit"); }
                    Debug.Log("CW layers: ROLLED " + l.Rolled());
                    Debug.Log($"CW layers: PLACED seed {id:00}: wind toward {l.WindToward:0}, slide heads {l.SlideDeg:0}; moved {l.ShiftUpM:0} m upwind and {l.ShiftRightM:0} m right ({Mathf.Sqrt(l.ShiftUpM * l.ShiftUpM + l.ShiftRightM * l.ShiftRightM):0} m), turned {l.OffWindDeg - l.RolledOffWindDeg:+0;-0;0} degrees off the seed's own angle; unevenness {(l.RoughM == float.MaxValue ? "-" : l.RoughM.ToString("0.0"))} m (unmoved: {(s.Old.RoughM == float.MaxValue ? "not dry, not even or no room" : s.Old.RoughM.ToString("0.0") + " m")}); water comes within {l.ShapeToWaterM:0.0} m of the true shape; his place is {(l.WakePut != null ? l.Water.At(l.Stand) : 0f):0} m from water; {l.Puts.Count} pieces, {l.Stamps.Count} stamps; {(l.Ok ? "IN RANGE" : "NOT IN RANGE")}; {sw.Elapsed.TotalSeconds:0} s");
                    foreach (var n in l.Notes) Debug.Log($"CW layers: seed {id:00} note: {n}");
                }
                Debug.Log("CW layers: the wind blows toward, by the layer 1 rule:" + winds);
                Debug.Log($"CW layers: types on seeds 1 to 12: {types[0]} slide, {types[1]} broken in the air, {types[2]} tumbled. The slide against the wind: rolled {rcw} clockwise and {racw} anticlockwise; placed {cw} clockwise and {acw} anticlockwise");
                // does every seed place as each type? (numbers only; the sheet shows the seed's own type)
                {
                    float o0 = CrashLayout.R.TypeSlideOdds, o1 = CrashLayout.R.TypeBrokenOdds, o2 = CrashLayout.R.TypeTumbledOdds; string[] names = { "slide", "broken in the air", "tumbled" };
                    for (int ty = 0; ty < 3; ty++)
                    {
                        CrashLayout.R.TypeSlideOdds = ty == 0 ? 1f : 0f; CrashLayout.R.TypeBrokenOdds = ty == 1 ? 1f : 0f; CrashLayout.R.TypeTumbledOdds = ty == 2 ? 1f : 0f; string line = "";
                        for (int id = 1; id <= 12; id++) { var g = new TerrainGen(id, t.shape) { Scale = TerrainOne.Scales[0] }; g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)); line += $" {id}: {(l.Ok ? $"{Mathf.Sqrt(l.ShiftUpM * l.ShiftUpM + l.ShiftRightM * l.ShiftRightM):0} m, {l.RoughM:0.0}" : "NOT PLACED")};"; if (!l.Ok) code = 1; }
                        Debug.Log($"CW layers: every seed forced to {names[ty]} (seed: move, unevenness):{line}");
                    }
                    CrashLayout.R.TypeSlideOdds = o0; CrashLayout.R.TypeBrokenOdds = o1; CrashLayout.R.TypeTumbledOdds = o2;
                }
                // layers 2 and 3 together on twelve seeds: 1 px = 0.8 m, each panel centred on the middle of its crash; the border's colour is the type
                Px = 0.8f; foreach (var s in seeds) Sample(s, true);
                {
                    var all = new Color[SheetW * SheetH * 4];
                    for (int r = 0; r < 4; r++) { var row = Sheet(seeds.GetRange(r * 3, 3), 5); System.Array.Copy(row, 0, all, (3 - r) * row.Length, row.Length); }
                    Save("layer23_seeds1to12.png", all, 4);
                }
                // layer 4 on the same twelve seeds: the land after the stamps
                {
                    var all = new Color[SheetW * SheetH * 4]; float a2 = Px * Px;
                    for (int r = 0; r < 4; r++) { var row = Sheet(seeds.GetRange(r * 3, 3), 4); System.Array.Copy(row, 0, all, (3 - r) * row.Length, row.Length); }
                    Save("layer4_seeds1to12.png", all, 4);
                    foreach (var s in seeds)
                    {
                        var l = s.L; if (l.WakePut == null) continue;
                        Debug.Log($"CW layer4: seed {s.Id:00} ({(l.Type == 0 ? "slide" : l.Type == 1 ? "broken" : "tumbled")}): deepest cut {-s.CutM:0.0} m, highest raise {s.RaiseM:0.0} m; crash-made faces over 45 degrees {s.SteepCrash * a2:0} m2 (steepest {s.SteepMax:0}; by a bed {s.Cat[0] * a2:0}, a bank {s.Cat[1] * a2:0}, a gouge {s.Cat[2] * a2:0} m2), over 42 degrees {s.Rock * a2:0} m2; the nearest such face is {(s.SteepCrash == 0 ? "-" : s.SteepToStand.ToString("0"))} m from his place and {(s.SteepCrash == 0 ? "-" : s.SteepToHull.ToString("0.0"))} m from a walk-in hull; slope under his place {SlopeAt(s.G, l.Stand):0.0}, the hull fire {SlopeAt(s.G, l.HullFire):0.0}, the near fire {SlopeAt(s.G, l.Fires[1].At):0.0}, the second fire {SlopeAt(s.G, l.Fires[2].At):0.0}, the pile {SlopeAt(s.G, l.Pile):0.0} degrees; shaped land to water {l.ShapeToWaterM:0.0} m; {l.Stamps.Count} stamps");
                    }
                }
                Px = 0.625f; foreach (var s in seeds.GetRange(0, 3)) Sample(s, false);
                for (int layer = 1; layer <= 4; layer++) Save($"layer{layer}_seeds123.png", Sheet(seeds.GetRange(0, 3), layer), 1);
                foreach (var s in seeds.GetRange(0, 3)) Debug.Log($"CW layers: seed {s.Id}: faces over {SteepDeg:0} degrees after the stamps: {s.SteepCrash * Px * Px:0} m2 on ground the crash shaped (steepest {s.SteepMax:0} degrees), {s.SteepLand * Px * Px:0} m2 on untouched land");
                Debug.Log("CW layers: RESULT: " + (code == 0 ? "PASS" : "FAIL"));
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        static void Save(string name, Color[] c, int rows)
        {
            var tex = new Texture2D(SheetW, SheetH * rows, TextureFormat.RGB24, false); tex.SetPixels(c); tex.Apply();
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); Directory.CreateDirectory(dir); File.WriteAllBytes(Path.Combine(dir, name), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        static Color[] Sheet(List<Seed> seeds, int layer)
        {
            col = new Color[SheetW * SheetH]; var back = new Color(0.07f, 0.08f, 0.09f); for (int q = 0; q < col.Length; q++) col[q] = back;
            for (int k = 0; k < seeds.Count; k++)
            {
                var s = seeds[k]; int ox = Gap + k * (N + Gap), oy = Foot, M = N + 2; var h = layer == 4 ? s.Shaped : s.Bare;
                Vector2 P(Vector2 w) => new Vector2(ox + (w.x - s.C.x) / Px + N / 2, oy + (w.y - s.C.y) / Px + N / 2);
                if (layer == 4) { s.SteepCrash = 0; s.SteepLand = 0; s.Rock = 0; s.SteepMax = 0f; s.CutM = 0f; s.RaiseM = 0f; s.SteepToStand = 999f; s.SteepToHull = 999f; s.Cat = new int[3]; }
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    int q = (j + 1) * M + i + 1; float gx = (h[q + 1] - h[q - 1]) / (2f * Px), gz = (h[q + M] - h[q - M]) / (2f * Px);
                    float lit = (gx + 1f - gz) / Mathf.Sqrt(1f + gx * gx + gz * gz), tone = Mathf.Lerp(0.42f, 0.86f, Mathf.InverseLerp(s.Lo, s.Hi, h[q])) * Mathf.Clamp(0.55f + 0.45f * lit, 0.3f, 1.2f);
                    var c = new Color(tone, tone, tone * 1.04f);
                    if (Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + 1] / 2f) || Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + M] / 2f)) c *= 0.78f; // a height line every 2 m
                    if (layer == 4)
                    {
                        float d = s.Shaped[q] - s.Bare[q]; c *= 1f - 0.5f * s.Tint[q]; s.CutM = Mathf.Min(s.CutM, d); s.RaiseM = Mathf.Max(s.RaiseM, d);
                        if (d > 0.02f) c = Color.Lerp(c, new Color(1f, 0.93f, 0.7f), Mathf.Clamp01(d) * 0.55f); else if (d < -0.02f) c = Color.Lerp(c, new Color(0.2f, 0.3f, 0.55f), Mathf.Clamp01(-d * 2f) * 0.65f);
                        float slope = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                        if (slope > 42f && slope <= SteepDeg) { bool made = false; for (int v = -1; v <= 1 && !made; v++) for (int u = -1; u <= 1; u++) if (Mathf.Abs(s.Shaped[q + v * M + u] - s.Bare[q + v * M + u]) > 0.005f) { made = true; break; } if (made) s.Rock++; }
                        if (slope > SteepDeg) { c = new Color(1f, 0.1f, 0.55f); bool crash = false; for (int v = -1; v <= 1 && !crash; v++) for (int u = -1; u <= 1; u++) if (Mathf.Abs(s.Shaped[q + v * M + u] - s.Bare[q + v * M + u]) > 0.005f) { crash = true; break; } if (crash) { s.SteepCrash++; s.Rock++; s.SteepMax = Mathf.Max(s.SteepMax, slope); Steep(s, new Vector2(s.C.x + (i - N / 2) * Px, s.C.y + (j - N / 2) * Px)); } else s.SteepLand++; }
                    }
                    if (s.Wet[q]) c = new Color(0.1f, 0.27f, 0.52f);
                    col[(oy + j) * SheetW + ox + i] = c;
                }
                // what a later layer adds is clipped to its own panel by drawing on a copy
                var keep = col; var draw = (Color[])col.Clone(); col = draw;
                // layer 2: the true shape (bold), the water margin round it (dashed), the unmoved place (thin grey) and the move. Layer 3: the shape thin, the line it slid along, the pieces. Layer 5 = 2 and 3 together.
                if (layer == 2 || layer == 3 || layer == 5)
                {
                    var l = s.L; float m = CrashLayout.R.WaterMarginM; bool moved = l.ShiftUpM != 0f || l.ShiftRightM != 0f || Mathf.Abs(l.OffWindDeg - l.RolledOffWindDeg) > 0.5f;
                    float edge = layer == 3 ? 0.7f : 1.4f;
                    for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                    {
                        var w = new Vector2(s.C.x + (i - N / 2) * Px, s.C.y + (j - N / 2) * Px);
                        if (layer != 3 && moved && s.Old.Puts.Count == 8) { var qo = s.Old.InFrame(w); if (qo.x > s.Old.OutA0 - 2f && qo.x < s.Old.OutA1 + 2f && qo.y > s.Old.OutC0 - 2f && qo.y < s.Old.OutC1 + 2f) { float d0 = s.Old.ShapeDist(w); if (d0 >= 0f && d0 < 0.65f) Set(ox + i, oy + j, new Color(0.5f, 0.5f, 0.5f)); } }
                        var q = l.InFrame(w); if (q.x < l.OutA0 - m - 2f || q.x > l.OutA1 + m + 2f || q.y < l.OutC0 - m - 2f || q.y > l.OutC1 + m + 2f) continue;
                        float d = l.ShapeDist(w);
                        if (d >= 0f && d < edge) Set(ox + i, oy + j, Color.white);
                        else if (layer != 3 && Mathf.Abs(d - m) < 0.45f && ((i + j) / 4) % 2 == 0) Set(ox + i, oy + j, Color.white);
                    }
                    if (layer != 3 && moved && s.Old.Puts.Count == 8) Arrow(P(s.Old.Stand), P(l.Stand), new Color(1f, 0.6f, 0.2f), 0.9f, 9f);
                }
                if (layer == 3 || layer == 5)
                {
                    var red = new Color(1f, 0.3f, 0.2f); float top = s.L.Type == 0 ? s.L.FarS + 34f : s.L.LineLen + 6f; // the line it slid along, drawn down the slide to past the wake hull
                    for (float u = top; u > -8f; u -= 12f) Seg(P(s.L.PathAt(u, 0f)), P(s.L.PathAt(Mathf.Max(u - 6f, -8f), 0f)), red, 1.1f);
                    Arrow(P(s.L.PathAt(-8f, 0f)), P(s.L.PathAt(-13f, 0f)), red, 1.1f, 12f);
                    if (s.L.Type != 0) foreach (var p in s.L.Puts) if (p.WalkIn && !p.Wake) Arrow(P(p.At - p.Fwd * (p.GougeM + 10f)), P(p.At - p.Fwd * 2f), red, 1.1f, 9f, 5f); // a fallen hull's own heading
                    foreach (var p in s.L.Puts) Piece(p, P, p.Wake ? new Color(1f, 0.87f, 0.15f) : p.WalkIn ? new Color(1f, 0.55f, 0.1f) : new Color(0.25f, 0.9f, 1f), p.WalkIn ? 1.3f : 0.6f);
                    var w = P(s.L.Stand); Disc(w.x, w.y, Color.black, 4f); Disc(w.x, w.y, new Color(1f, 0.87f, 0.15f), 2.6f);
                }
                if (layer == 4) foreach (var p in s.L.Puts) Piece(p, P, new Color(0.1f, 0.1f, 0.1f), 0.5f);
                if (layer >= 3) { var tc = s.L.Type == 0 ? new Color(1f, 0.3f, 0.2f) : s.L.Type == 1 ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.8f, 0.45f, 1f); for (int b = 0; b < 5; b++) for (int i = 0; i < N; i++) { Set(ox + i, oy + b, tc); Set(ox + i, oy + N - 1 - b, tc); Set(ox + b, oy + i, tc); Set(ox + N - 1 - b, oy + i, tc); } } // the type: red slide, green broken in the air, violet tumbled
                col = keep; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = (oy + j) * SheetW + ox + i; col[q] = draw[q]; }
                // every panel: the wind (blue, points where it blows to), north (white, up), the scale, the seed
                var wc = new Vector2(ox + 40, oy + N - 40); Disc(wc.x, wc.y, new Color(0f, 0f, 0f), 34f); var wd = CrashLayout.Dir(s.L.WindToward); Arrow(wc - wd * 24f, wc + wd * 24f, new Color(0.2f, 0.85f, 1f), 2f, 12f);
                var nc = new Vector2(ox + N - 26, oy + N - 40); Disc(nc.x, nc.y, new Color(0f, 0f, 0f), 22f); Arrow(nc - Vector2.up * 15f, nc + Vector2.up * 15f, Color.white, 0.8f, 8f);
                int bar = Mathf.RoundToInt(50f / Px); for (int y = 0; y < 30; y++) for (int x = 0; x < bar + 16; x++) Set(ox + 8 + x, oy + 8 + y, Color.black);
                for (int y = 0; y < 4; y++) for (int x = 0; x < bar; x++) Set(ox + 16 + x, oy + 14 + y, Color.white); Text("50 M", ox + 16, oy + 33, 2, Color.white);
                Text("SEED " + s.Id, ox, SheetH - 8, 4, Color.white);
            }
            return col;
        }
        // a crash-made face over 45 degrees: which stamp made it (bed, bank, gouge), and how near it lies to his place and to a walk-in hull
        static void Steep(Seed s, Vector2 w)
        {
            var l = s.L; if (l.WakePut == null) return; s.SteepToStand = Mathf.Min(s.SteepToStand, Vector2.Distance(w, l.Stand));
            foreach (var p in l.Puts) { if (!p.WalkIn) continue; var d = w - p.At; var f = p.Fwd; float a = Vector2.Dot(d, f), c = Vector2.Dot(d, new Vector2(f.y, -f.x)), da = Mathf.Max(p.F.AlongLo - a, 0f, a - p.F.AlongHi), dc = Mathf.Max(p.F.AcrossLo - c, 0f, c - p.F.AcrossHi); s.SteepToHull = Mathf.Min(s.SteepToHull, Mathf.Sqrt(da * da + dc * dc)); }
            float best = float.MaxValue; int cat = 2;
            foreach (var st in l.Stamps) { if (st.Tint > 0f && st.Depth == 0f && st.DepthB == 0f && st.Mode == LandStampMode.Add) continue; var ab = st.B - st.A; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(w - st.A, ab) / ab.sqrMagnitude) : 0f; float dd = Vector2.Distance(w, st.A + ab * t) - st.HalfWidth - Mathf.Max(st.Rim, 0f) * 0.5f; if (dd < best) { best = dd; cat = st.Name.StartsWith("bed") ? 0 : st.Name.Contains("bank") ? 1 : 2; } }
            s.Cat[cat]++;
        }
        static float SlopeAt(TerrainGen g, Vector2 p) { float gx = (g.Height(p.x + 0.5f, p.y) - g.Height(p.x - 0.5f, p.y)), gz = (g.Height(p.x, p.y + 0.5f) - g.Height(p.x, p.y - 0.5f)); return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }
        static void Piece(CrashLayout.Put p, System.Func<Vector2, Vector2> P, Color k, float r)
        {
            var f = p.Fwd; var rt = new Vector2(f.y, -f.x);
            var q = new[] { p.At + f * p.F.AlongLo + rt * p.F.AcrossLo, p.At + f * p.F.AlongHi + rt * p.F.AcrossLo, p.At + f * p.F.AlongHi + rt * p.F.AcrossHi, p.At + f * p.F.AlongLo + rt * p.F.AcrossHi };
            for (int e = 0; e < 4; e++) Seg(P(q[e]), P(q[(e + 1) % 4]), k, r);
        }
    }
}
