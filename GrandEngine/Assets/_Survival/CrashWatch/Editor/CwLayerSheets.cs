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
        static string Out => "../reports/world/crash-rebuild/" + (On12k ? OnCircle ? "land12k_centre/" : "land12k/" : "");
        const int N = 512, Gap = 16, Head = 34, Foot = 12, SheetW = Gap + 3 * (N + Gap), SheetH = Head + N + Foot; const float SteepDeg = 45f; static float Px = 0.625f;
        // LAND-12K-1: with -cw12k the same sheets on the 12 km land, into land12k/; without it today's land. A copy of the settings, the asset is never touched
        public static bool On12k = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw12k") >= 0;
        static bool OnCircle => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCentre") >= 0; // the rule as it was: the crash may lie on the flat start circle
        public static TerrainSettings LandSet(bool on) { if (OnCircle) CrashLayout.R.OffFlatM = 0f; var t = Object.Instantiate(AssetDatabase.LoadAssetAtPath<TerrainSettings>(CwScan.TerrainPath)); t.shape.valley.land12k = on; return t; }
        public static Vector3 At(TerrainSettings t, int id) { var p = t.StartPlaceM(id); return new Vector3(p.x, 0f, p.y); }
        static Color[] col; static int CW = SheetW, CH = SheetH;
        static readonly Dictionary<char, string> Font = new Dictionary<char, string> {
            {'0',"111101101101111"},{'1',"010110010010111"},{'2',"111001111100111"},{'3',"111001111001111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},{'7',"111001001001001"},{'8',"111101111101111"},{'9',"111101111001111"},
            {'S',"111100111001111"},{'E',"111100111100111"},{'D',"110101101101110"},{'M',"101111111101101"},{' ',"000000000000000"} };
        static void Set(int x, int y, Color k) { if (x >= 0 && y >= 0 && x < CW && y < CH) col[y * CW + x] = k; }
        static void Text(string s, int x, int yTop, int sc, Color k) { foreach (char ch in s) { var b = Font[ch]; for (int r = 0; r < 5; r++) for (int c = 0; c < 3; c++) if (b[r * 3 + c] == '1') for (int v = 0; v < sc; v++) for (int u = 0; u < sc; u++) Set(x + c * sc + u, yTop - r * sc - v, k); x += 4 * sc; } }
        static void Disc(float x, float y, Color k, float r) { int R = Mathf.CeilToInt(r); for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) if (i * i + j * j <= r * r) Set(Mathf.RoundToInt(x) + i, Mathf.RoundToInt(y) + j, k); }
        static void Seg(Vector2 a, Vector2 b, Color k, float r, float dash = 0f) { float len = Vector2.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f)); for (int s = 0; s <= n; s++) { float t = s / (float)n; if (dash > 0f && Mathf.Repeat(t * len, dash * 2f) > dash) continue; var p = Vector2.Lerp(a, b, t); Disc(p.x, p.y, k, r); } }
        static void Arrow(Vector2 a, Vector2 b, Color k, float r, float head, float dash = 0f) { var d = (b - a).normalized; var n = new Vector2(d.y, -d.x); Seg(a, b, k, r, dash); Seg(b, b - d * head + n * head * 0.5f, k, r); Seg(b, b - d * head - n * head * 0.5f, k, r); }

        sealed class Seed { public int Id; public TerrainGen G; public CrashLayout L, Old; public Vector2 C, Site; public float[] Bare, Shaped, Tint; public bool[] Wet; public float Lo, Hi; public int SteepCrash, SteepLand, Rock; public float SlopeMax, SteepMax, CutM, RaiseM, SteepToStand, SteepToHull; public int[] Cat = new int[3]; }
        // the land of one panel, read at the sheet's scale. always: the panel is centred on the middle of the crash; else only when the site moved far.
        static void Sample(Seed s, bool always, Vector2? centre = null)
        {
            s.C = s.Site; if (centre.HasValue) { s.C = centre.Value; always = true; }
            if (s.L.WakePut != null) { var mid = s.L.FromFrame((s.L.OutA0 + s.L.OutA1) * 0.5f, (s.L.OutC0 + s.L.OutC1) * 0.5f); if (centre.HasValue) { } else if (always) s.C = mid; else if (Vector2.Distance(mid, s.C) > 60f) { s.C = (s.C + mid) * 0.5f + (mid - s.C).normalized * 20f; Debug.Log($"CW layers: seed {s.Id}: the three-seed picture is centred {Vector2.Distance(s.C, s.Site):0} m off the start site so the whole site shows"); } }
            int M = N + 2; s.Bare = new float[M * M]; s.Shaped = new float[M * M]; s.Tint = new float[M * M]; s.Wet = new bool[M * M]; s.Lo = float.MaxValue; s.Hi = float.MinValue;
            for (int j = 0; j < M; j++) for (int i = 0; i < M; i++)
            {
                float x = s.C.x + (i - 1 - N / 2) * Px, z = s.C.y + (j - 1 - N / 2) * Px; int q = j * M + i;
                float b = s.G.BareHeight(x, z); s.Bare[q] = b; s.Shaped[q] = s.G.Height(x, z); s.Tint[q] = s.G.Stamps.TintAt(x, z); s.Wet[q] = s.G.WaterLevel(x, z) > b + 0.05f; s.Lo = Mathf.Min(s.Lo, b); s.Hi = Mathf.Max(s.Hi, b);
            }
        }
        // numbers only: every seed 1 to 12 forced to TUMBLED with both free hulls rolled to lie on a side. How many can, which lie upright instead and why, whether the site moves.
        public static void SideCheck()
        {
            int code = 0; float o0 = CrashLayout.R.TypeSlideOdds, o1 = CrashLayout.R.TypeBrokenOdds, o2 = CrashLayout.R.TypeTumbledOdds, so = CrashLayout.R.SideLyingOdds;
            try
            {
                var t = LandSet(On12k);
                CrashLayout.R.TypeSlideOdds = 0f; CrashLayout.R.TypeBrokenOdds = 0f; CrashLayout.R.TypeTumbledOdds = 1f; int want = 0, laid = 0, moved = 0;
                for (int id = 1; id <= 12; id++)
                {
                    CrashLayout.R.SideLyingOdds = 0f; var g0 = t.GameLand(id); g0.Stamps = new LandStamps(); var up = CrashLayout.Make(g0, At(t, id), CrashLayout.WindTowardDeg(g0, At(t, id)));
                    CrashLayout.R.SideLyingOdds = 1f; var g = t.GameLand(id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, At(t, id), CrashLayout.WindTowardDeg(g, At(t, id)));
                    if (!l.Ok) { code = 1; Debug.Log($"CW sidecheck: seed {id:00}: NOT PLACED"); continue; }
                    float mv = up.Ok ? Vector2.Distance(up.Stand, l.Stand) : -1f; if (mv > 0.5f) moved++; want += l.SideWanted; laid += l.SideLaid;
                    Debug.Log($"CW sidecheck: seed {id:00}: rolled {l.SideWanted}, lie on a side {l.SideLaid}; his place {mv:0} m from where it is with all hulls upright; " + string.Join("; ", l.SideNotes) + SideFacts(l));
                }
                // THE FALL BACK (Lead 12-29): the limits tightened until a rolled hull cannot meet them. It must then lie upright: every piece still laid, the seed still placed, the site not moved
                float w0 = CrashLayout.R.SideWingFlatDeg, b0 = CrashLayout.R.SideBedTurnDeg, c0 = CrashLayout.R.SideOpenClearM;
                foreach (var kase in new[] { (name: "wing ground flat within 1 degree (was 15)", wing: 1f, turn: b0, clear: c0), (name: "4 m clear out from the open end made 40 m", wing: w0, turn: b0, clear: 40f), (name: "both, and the bed turned at most 0 degrees", wing: 1f, turn: 0f, clear: 40f) })
                {
                    CrashLayout.R.SideWingFlatDeg = kase.wing; CrashLayout.R.SideBedTurnDeg = kase.turn; CrashLayout.R.SideOpenClearM = kase.clear; int w2 = 0, l2 = 0, back = 0, bad = 0, mv2 = 0; string who = "";
                    for (int id = 1; id <= 12; id++)
                    {
                        CrashLayout.R.SideLyingOdds = 0f; var g0 = t.GameLand(id); g0.Stamps = new LandStamps(); var up = CrashLayout.Make(g0, At(t, id), CrashLayout.WindTowardDeg(g0, At(t, id)));
                        CrashLayout.R.SideLyingOdds = 1f; var g = t.GameLand(id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, At(t, id), CrashLayout.WindTowardDeg(g, At(t, id)));
                        int onSide = 0, hulls = 0; foreach (var q in l.Puts) { if (q.Side != null) onSide++; if (q.WalkIn) hulls++; }
                        w2 += l.SideWanted; l2 += l.SideLaid; int fell = l.SideWanted - l.SideLaid; back += fell; if (fell > 0) who += $" {id}:{fell}";
                        if (!l.Ok || l.Puts.Count != up.Puts.Count || hulls != 3 || onSide != l.SideLaid) { bad++; Debug.Log($"CW sidecheck fall back: seed {id:00} BAD: placed {l.Ok}, pieces {l.Puts.Count} of {up.Puts.Count}, walk-in hulls {hulls}, on a side {onSide} against {l.SideLaid} counted"); }
                        if (Vector2.Distance(up.Stand, l.Stand) > 0.5f) mv2++;
                    }
                    if (bad > 0 || mv2 > 0) code = 1;
                    Debug.Log($"CW sidecheck fall back, {kase.name}: {w2} rolled, {l2} lie on a side, {back} fell back to upright (seed:hulls{who}); seeds with a piece lost or not placed {bad}; sites moved {mv2}");
                }
                CrashLayout.R.SideWingFlatDeg = w0; CrashLayout.R.SideBedTurnDeg = b0; CrashLayout.R.SideOpenClearM = c0;
                Debug.Log($"CW sidecheck: twelve seeds forced tumbled, both hulls rolled: {laid} of {want} lie on a side; {moved} sites moved; RESULT: {(code == 0 ? "PASS" : "FAIL")}");
            }
            catch (System.Exception e) { Debug.LogError("CW sidecheck: Exception " + e); code = 1; }
            CrashLayout.R.TypeSlideOdds = o0; CrashLayout.R.TypeBrokenOdds = o1; CrashLayout.R.TypeTumbledOdds = o2; CrashLayout.R.SideLyingOdds = so;
            EditorApplication.Exit(code);
        }
        public static void Run()
        {
            int code = 0;
            try
            {
                var t = LandSet(On12k);
                var seeds = new List<Seed>(); string winds = ""; int cw = 0, acw = 0, rcw = 0, racw = 0; var types = new int[3];
                for (int id = 1; id <= 12; id++)
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var site = At(t, id); var s = new Seed { Id = id, G = t.GameLand(id), Site = new Vector2(site.x, site.z) }; s.G.Stamps = new LandStamps();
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
                        for (int id = 1; id <= 12; id++) { var g = t.GameLand(id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, At(t, id), CrashLayout.WindTowardDeg(g, At(t, id))); line += $" {id}: {(l.Ok ? $"{Mathf.Sqrt(l.ShiftUpM * l.ShiftUpM + l.ShiftRightM * l.ShiftRightM):0} m, {l.RoughM:0.0}" : "NOT PLACED")};"; if (!l.Ok) code = 1; }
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
                        var l = s.L; if (!l.Ok) continue;
                        Debug.Log($"CW layer4: seed {s.Id:00} ({(l.Type == 0 ? "slide" : l.Type == 1 ? "broken" : "tumbled")}): deepest cut {-s.CutM:0.0} m, highest raise {s.RaiseM:0.0} m; crash-made faces over 45 degrees {s.SteepCrash * a2:0} m2 (steepest {s.SteepMax:0}; by a bed {s.Cat[0] * a2:0}, a bank {s.Cat[1] * a2:0}, a gouge {s.Cat[2] * a2:0} m2), over 42 degrees {s.Rock * a2:0} m2; the nearest such face is {(s.SteepCrash == 0 ? "-" : s.SteepToStand.ToString("0"))} m from his place and {(s.SteepCrash == 0 ? "-" : s.SteepToHull.ToString("0.0"))} m from a walk-in hull; slope under his place {l.SlopeDeg(s.G, l.Stand):0.0}, the hull fire {l.SlopeDeg(s.G, l.HullFire):0.0}, the near fire {l.SlopeDeg(s.G, l.Fires[1].At):0.0}, the second fire {l.SlopeDeg(s.G, l.Fires[2].At):0.0}, the pile {l.SlopeDeg(s.G, l.Pile):0.0} degrees; shaped land to water {l.ShapeToWaterM:0.0} m; {l.Stamps.Count} stamps");
                        Debug.Log($"CW side: seed {s.Id:00} ({(l.Type == 0 ? "slide" : l.Type == 1 ? "broken" : "tumbled")}): rolled to lie on a side {l.SideWanted}, lie on a side {l.SideLaid}" + (l.SideNotes.Count > 0 ? ": " + string.Join("; ", l.SideNotes) : "") + SideFacts(l));
                        Debug.Log($"CW ease: seed {s.Id:00}: the last pass eased {l.EasedM2:0} m2 in {l.Eased.Count} places, most by {l.EasedMostM:0.00} m; by its own count {l.EasedLeftM2:0.0} m2 it could not ease; " + FacesLeft(s));
                        Debug.Log($"CW shelf: seed {s.Id:00}: land under the wake place before the shelf and beds {l.WakeLandWasDeg:0.0} degrees, under the pile and near fire {l.ShelfLandDeg:0.0}; " + ShelfFacts(s));
                    }
                }
                // the close-up: the wake hull and its surroundings, 60 m across, lines every 0.5 m
                Px = 60f / N;
                foreach (var s in seeds)
                {
                    var l = s.L; if (!l.Ok || l.Fires.Count < 3) { Sample(s, true, s.Site); continue; } Vector2 lo = l.Stand, hi = l.Stand; void G(Vector2 w) { lo = Vector2.Min(lo, w); hi = Vector2.Max(hi, w); }
                    for (int e = 0; e < 4; e++) G(l.WakePut.Corner(e)); G(l.Pile); for (int k = 0; k < 3; k++) G(l.Fires[k].At); foreach (var st in l.Stamps) if (st.Name == "bank ahead of " + l.WakePut.Name) { G(st.A); G(st.B); }
                    Sample(s, true, (lo + hi) * 0.5f);
                }
                {
                    var all = new Color[SheetW * SheetH * 4];
                    for (int r = 0; r < 4; r++) { var row = Sheet(seeds.GetRange(r * 3, 3), 6); System.Array.Copy(row, 0, all, (3 - r) * row.Length, row.Length); }
                    Save("layer4_closeup_seeds1to12.png", all, 4);
                    foreach (var s in seeds) { var l = s.L; if (!l.Ok) continue; string rims = ""; foreach (var st in l.Stamps) if (st.Name.StartsWith("bed of Hauler_") || st.Name.StartsWith("bank ahead")) rims += $" {st.Name.Replace("Hauler_", "")} {st.Rim:0.0};"; Debug.Log($"CW close: seed {s.Id:00}: within 30 m of the wake hull the steepest crash-shaped ground is {s.SlopeMax:0} degrees, over 45: {s.SteepCrash * Px * Px:0.0} m2, over 42: {s.Rock * Px * Px:0.0} m2; rims (m):{rims}"); }
                }
                // the side-lying hulls, each 60 m across in the close-up's look (up to three, one per seed)
                {
                    var lying = new List<Seed>(); foreach (var s in seeds) { if (!s.L.Ok || lying.Count >= 3) continue; foreach (var p in s.L.Puts) if (p.Side != null) { Sample(s, true, p.Centre); lying.Add(s); break; } }
                    if (lying.Count > 0) { Save("layer4_sidelying_closeup.png", Sheet(lying, 6), 1); string ids = ""; foreach (var s in lying) ids += " " + s.Id; Debug.Log("CW side: the side-lying close-up shows seeds" + ids); }
                    else Debug.Log("CW side: no seed of the twelve has a side-lying hull; no close-up of one");
                }
                Sections(seeds, t);
                { Seed st = null; foreach (var s in seeds) if (s.L.Ok && s.L.Shelf != null && (st == null || s.L.WakeLandWasDeg > st.L.WakeLandWasDeg)) st = s; if (st != null) ShelfCut(st); else Debug.Log("CW shelf: no seed of the twelve cuts a shelf; no cut across drawn"); }
                Px = 0.625f; foreach (var s in seeds.GetRange(0, 3)) Sample(s, false);
                for (int layer = 1; layer <= 4; layer++) Save($"layer{layer}_seeds123.png", Sheet(seeds.GetRange(0, 3), layer), 1);
                foreach (var s in seeds.GetRange(0, 3)) Debug.Log($"CW layers: seed {s.Id}: faces over {SteepDeg:0} degrees after the stamps: {s.SteepCrash * Px * Px:0} m2 on ground the crash shaped (steepest {s.SteepMax:0} degrees), {s.SteepLand * Px * Px:0} m2 on untouched land");
                Debug.Log("CW layers: RESULT: " + (code == 0 ? "PASS" : "FAIL"));
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        // what is left after the last pass, measured apart from it on a 0.25 m grid: crash-shaped ground steeper than 35 and 45 degrees, leaving out the bank ahead of the wake hull and land that was that steep before the crash
        static string FacesLeft(Seed s)
        {
            var l = s.L; const float c = 0.25f; LandStamp nb = null; foreach (var st in l.Stamps) if (st.Name == "bank ahead of " + l.WakePut.Name) nb = st;
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue; foreach (var st in l.Stamps) { if (st.Mode == LandStampMode.Add && st.Depth == 0f && st.DepthB == 0f) continue; float r = st.HalfWidth + Mathf.Max(st.Rim, 0f); x0 = Mathf.Min(x0, Mathf.Min(st.A.x, st.B.x) - r); x1 = Mathf.Max(x1, Mathf.Max(st.A.x, st.B.x) + r); z0 = Mathf.Min(z0, Mathf.Min(st.A.y, st.B.y) - r); z1 = Mathf.Max(z1, Mathf.Max(st.A.y, st.B.y) + r); }
            int n35 = 0, n45 = 0, nose35 = 0, nose45 = 0; float worst = 0f; Vector2 at = Vector2.zero;
            for (float z = z0; z <= z1; z += c) for (float x = x0; x <= x1; x += c)
            {
                if (!s.G.Stamps.Covers(x, z)) continue; float b = s.G.BareHeight(x, z), h = s.G.Height(x, z); if (Mathf.Abs(h - b) <= 0.005f) continue;
                float gx = (s.G.Height(x + c, z) - s.G.Height(x - c, z)) / (2f * c), gz = (s.G.Height(x, z + c) - s.G.Height(x, z - c)) / (2f * c), sl = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; if (sl <= 35f) continue;
                float bx = (s.G.BareHeight(x + c, z) - s.G.BareHeight(x - c, z)) / (2f * c), bz = (s.G.BareHeight(x, z + c) - s.G.BareHeight(x, z - c)) / (2f * c); if (Mathf.Atan(Mathf.Sqrt(bx * bx + bz * bz)) * Mathf.Rad2Deg > 35f) continue;
                var w = new Vector2(x, z); var ab = nb != null ? nb.B - nb.A : Vector2.zero; float t = nb != null && ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(w - nb.A, ab) / ab.sqrMagnitude) : 0f;
                if (nb != null && Vector2.Distance(w, nb.A + ab * t) < nb.HalfWidth + nb.Rim) { nose35++; if (sl > 45f) nose45++; continue; }
                n35++; if (sl > 45f) n45++; if (sl > worst) { worst = sl; at = w; }
            }
            return $"measured after: crash-shaped ground over 35 degrees {n35 * c * c:0.0} m2, over 45: {n45 * c * c:0.0} m2, steepest {worst:0} degrees{(n35 > 0 ? $" ({Vector2.Distance(at, l.Stand):0} m from his place)" : "")}; left out by order, the bank ahead of the wake hull: over 35 {nose35 * c * c:0.0} m2, over 45 {nose45 * c * c:0.0} m2";
        }
        // each side-lying hull in numbers: its bed's pitch against Art's limits, the land's own lean there, the slope of the ground its wings go into, the room out from its open end
        static string SideFacts(CrashLayout l)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var p in l.Puts)
            {
                if (p.Side == null) continue; var sd = p.Side; bool openAtB = Vector2.Dot(p.Axis, p.OpenOut) > 0f; float openHigher = openAtB ? p.PitchDeg : -p.PitchDeg;
                sb.Append($" | {p.Name}: open end {(openHigher >= 0f ? "higher" : "lower")} by {Mathf.Abs(openHigher):0.0} degrees (Art: higher at most {sd.Rule.OpenHigherDeg:0}, lower at most {sd.Rule.OpenLowerDeg:0}); pivot {sd.PivotUpM:0.00} m over its bed; body {sd.BodyAlongHi - sd.BodyAlongLo:0.0} x {sd.BodyAcrossHi - sd.BodyAcrossLo:0.0} m, with its wing ground {p.F.AlongHi - p.F.AlongLo:0.0} x {p.F.AcrossHi - p.F.AcrossLo:0.0} m; {Vector2.Distance(p.Centre, l.Stand):0} m from his place");
            }
            return sb.ToString();
        }
        // the shelf in numbers: its size, the tallest cut bank and fill against the land without it, the steepest face on its rim, how flat it lies
        static string ShelfFacts(Seed s)
        {
            var l = s.L; var sh = l.Shelf; if (sh == null) return "no shelf (gentle land)";
            var before = new LandStamps(); foreach (var st in l.Stamps) if (st != sh) before.Add(st); foreach (var st in l.Eased) before.Add(st);
            float reach = sh.HalfWidth + sh.Rim, x0 = Mathf.Min(sh.A.x, sh.B.x) - reach, x1 = Mathf.Max(sh.A.x, sh.B.x) + reach, z0 = Mathf.Min(sh.A.y, sh.B.y) - reach, z1 = Mathf.Max(sh.A.y, sh.B.y) + reach; const float c = 0.2f;
            float cut = 0f, fill = 0f, face = 0f, flat = 0f; int over35 = 0, over45 = 0;
            for (float z = z0; z <= z1; z += c) for (float x = x0; x <= x1; x += c)
            {
                float w = sh.Weight(x, z, out _); if (w <= 0f || l.WakePut.Inside(new Vector2(x, z), 0f)) continue;
                float d = s.G.Height(x, z) - before.Apply(x, z, s.G.BareHeight(x, z)); cut = Mathf.Max(cut, -d); fill = Mathf.Max(fill, d);
                float gx = (s.G.Height(x + c, z) - s.G.Height(x - c, z)) / (2f * c), gz = (s.G.Height(x, z + c) - s.G.Height(x, z - c)) / (2f * c), sl = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                if (w >= 0.999f) flat = Mathf.Max(flat, sl); else { face = Mathf.Max(face, sl); if (sl > 35f) over35++; if (sl > 45f) over45++; }
            }
            float len = Vector2.Distance(sh.A, sh.B);
            return $"SHELF {len + 2f * sh.HalfWidth:0.0} m long and {2f * sh.HalfWidth:0.0} m wide, soft rim {sh.Rim:0.0} m, leans {l.ShelfTiltWasDeg:0.0} degrees along; tallest cut bank {cut:0.0} m, tallest fill {fill:0.0} m; steepest face on its rim {face:0} degrees (over 35: {over35 * c * c:0.0} m2, over 45: {over45 * c * c:0.0} m2); steepest point on its flat {flat:0.0} degrees; now under the pile {l.SlopeDeg(s.G, l.Pile):0.0}, the near fire {l.SlopeDeg(s.G, l.Fires[1].At):0.0}";
        }
        // ONE CUT ACROSS THE SHELF, true scale (1 px = 5 cm both ways): through its middle, at right angles to the slide. Grey dashes = the bare land, white = after. The pile (brown) and the near fire (red) where they lie across; a 1.8 m figure
        static void ShelfCut(Seed s)
        {
            const float S = 0.05f; const int W = 960, Hh = 560; var l = s.L; var sh = l.Shelf; var m = (sh.A + sh.B) * 0.5f; int n = W - 60; float half = n * S * 0.5f;
            CW = W; CH = Hh; col = new Color[W * Hh]; var back = new Color(0.07f, 0.08f, 0.09f); for (int q = 0; q < col.Length; q++) col[q] = back;
            var bare = new float[n]; var shp = new float[n];
            for (int i = 0; i < n; i++) { var w = m + l.RightUp * (-half + i * S); bare[i] = s.G.BareHeight(w.x, w.y); shp[i] = s.G.Height(w.x, w.y); }
            float mid = shp[n / 2] + 2.5f; int Y(float h) => Mathf.RoundToInt(Hh * 0.5f + (h - mid) / S); int X(float c) => 30 + Mathf.Clamp(Mathf.RoundToInt((c + half) / S), 0, n - 1);
            for (int i = 0; i < n; i++) { int ys = Y(shp[i]); for (int y = 12; y < ys; y++) Set(30 + i, y, new Color(0.3f, 0.31f, 0.33f)); for (int v = 0; v < 3; v++) Set(30 + i, ys - v, Color.white); float d = shp[i] - bare[i]; if (Mathf.Abs(d) > 0.02f) { int yb = Y(bare[i]); for (int y = Mathf.Min(ys, yb); y < Mathf.Max(ys, yb); y++) Set(30 + i, y, d > 0f ? new Color(1f, 0.8f, 0.25f) : new Color(0.15f, 0.35f, 0.85f)); } }
            for (int i = 0; i < n; i++) if ((i / 8) % 2 == 0) for (int v = 0; v < 2; v++) Set(30 + i, Y(bare[i]) - v, new Color(0.65f, 0.65f, 0.65f));
            { float c = Vector2.Dot(l.Pile - m, l.RightUp); int x = X(c), y0 = Y(shp[x - 30]); for (int v = 0; v <= 10; v++) for (int u = -9; u <= 9; u++) Set(x + u, y0 + 1 + v, Mathf.Abs(u) > 6 || v > 7 ? Color.white : new Color(0.5f, 0.3f, 0.1f)); }
            { float c = Vector2.Dot(l.Fires[1].At - m, l.RightUp); int x = X(c), y0 = Y(shp[x - 30]); Disc(x, y0 + 9, Color.white, 9f); Disc(x, y0 + 9, new Color(0.95f, 0.15f, 0.05f), 6.5f); }
            { float c = Vector2.Dot(l.Pile - m, l.RightUp) * 0.5f + Vector2.Dot(l.Fires[1].At - m, l.RightUp) * 0.5f; int x = X(c); float y0 = Y(shp[x - 30]); var k = new Color(0.3f, 0.95f, 1f); Seg(new Vector2(x, y0), new Vector2(x, y0 + 1.55f / S), k, 2.2f); Disc(x, y0 + 1.67f / S, k, 0.13f / S); Seg(new Vector2(x - 5, y0 + 1.3f / S), new Vector2(x + 5, y0 + 1.3f / S), k, 1.5f); }
            var tc = l.Type == 0 ? new Color(1f, 0.3f, 0.2f) : l.Type == 1 ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.8f, 0.45f, 1f); for (int b = 0; b < 4; b++) { for (int i = 0; i < W; i++) { Set(i, b, tc); Set(i, Hh - 1 - b, tc); } for (int i = 0; i < Hh; i++) { Set(b, i, tc); Set(W - 1 - b, i, tc); } }
            int bar = Mathf.RoundToInt(5f / S); for (int y = 0; y < 4; y++) for (int x = 0; x < bar; x++) Set(W - 30 - bar + x, 16 + y, Color.white); for (int y = 0; y < Mathf.RoundToInt(1f / S); y++) for (int x = 0; x < 4; x++) Set(W - 30 - 4 + x, 16 + y, Color.white); Text("5 M", W - 30 - bar, 40, 2, Color.white); Text("1 M", W - 30 - 34, 16 + 20 + 12 + 14, 2, Color.white);
            Text("SEED " + s.Id, 14, Hh - 12, 3, Color.white);
            var tex = new Texture2D(W, Hh, TextureFormat.RGB24, false); tex.SetPixels(col); tex.Apply();
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); File.WriteAllBytes(Path.Combine(dir, "layer4_shelf_cut.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); CW = SheetW; CH = SheetH;
            Debug.Log($"CW shelf: the cut across is seed {s.Id} (of the seeds with a shelf, the steepest land under the wake place: {l.WakeLandWasDeg:0.0} degrees); left of the picture = left of the slide looking up it; the picture shows {n * S:0} m");
        }
        // ONE SIDE-ON CUT PER TYPE: the land along the wake hull's line before (grey dashes) and after (white, filled) the crash, the hull's box on it (yellow), a 1.8 m figure, true scale (1 px = 5 cm both ways)
        static void Sections(List<Seed> seeds, TerrainSettings ts)
        {
            const float S = 0.05f; const int W = 1400, Hh = 330; var picks = new List<Seed>(); for (int ty = 0; ty < 3; ty++) {
                bool got = false; foreach (var s in seeds) if (s.L.Ok && s.L.WakePut != null && s.L.Type == ty) { picks.Add(s); got = true; break; }
                if (got) continue; // no seed of the twelve lies as this type: the first seed that places when forced to it stands in
                float o0 = CrashLayout.R.TypeSlideOdds, o1 = CrashLayout.R.TypeBrokenOdds, o2 = CrashLayout.R.TypeTumbledOdds; CrashLayout.R.TypeSlideOdds = ty == 0 ? 1f : 0f; CrashLayout.R.TypeBrokenOdds = ty == 1 ? 1f : 0f; CrashLayout.R.TypeTumbledOdds = ty == 2 ? 1f : 0f;
                for (int id = 1; id <= 12 && !got; id++) { var g = ts.GameLand(id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, At(ts, id), CrashLayout.WindTowardDeg(g, At(ts, id))); if (l.Ok) { picks.Add(new Seed { Id = id, G = g, L = l }); got = true; Debug.Log($"CW cut: no seed of the twelve places as type {ty}; seed {id} forced to it stands in"); } }
                CrashLayout.R.TypeSlideOdds = o0; CrashLayout.R.TypeBrokenOdds = o1; CrashLayout.R.TypeTumbledOdds = o2;
            }
            var all = new Color[W * Hh * picks.Count]; int row = 0;
            foreach (var s in picks)
            {
                CW = W; CH = Hh; col = new Color[W * Hh]; var back = new Color(0.07f, 0.08f, 0.09f); for (int q = 0; q < col.Length; q++) col[q] = back;
                var l = s.L; var p = l.WakePut; var f = p.F; float sLo = -(f.AlongHi + 16f), sHi = sLo + (W - 60) * S; // s = m up the line from the hull's pivot; the picture runs from ahead of the Nose (left) up the slide (right)
                int n = W - 60; var bare = new float[n]; var shp = new float[n]; float lo = float.MaxValue, hi = float.MinValue;
                for (int i = 0; i < n; i++) { var w = l.PathAt(sLo + i * S, 0f); bare[i] = s.G.BareHeight(w.x, w.y); shp[i] = s.G.Height(w.x, w.y); lo = Mathf.Min(lo, Mathf.Min(bare[i], shp[i])); hi = Mathf.Max(hi, Mathf.Max(bare[i], shp[i])); }
                float top = p.PivotY + f.YHi; hi = Mathf.Max(hi, top); float mid = (lo + hi) * 0.5f; int Y(float h) => Mathf.RoundToInt(Hh * 0.5f + (h - mid) / S); int X(float sv) => 30 + Mathf.RoundToInt((sv - sLo) / S);
                for (int i = 0; i < n; i++) { int ys = Y(shp[i]); for (int y = 12; y < ys; y++) Set(30 + i, y, new Color(0.3f, 0.31f, 0.33f)); for (int v = 0; v < 3; v++) Set(30 + i, ys - v, Color.white); float d = shp[i] - bare[i]; if (Mathf.Abs(d) > 0.02f) { int yb = Y(bare[i]); for (int y = Mathf.Min(ys, yb); y < Mathf.Max(ys, yb); y++) Set(30 + i, y, d > 0f ? new Color(1f, 0.8f, 0.25f) : new Color(0.15f, 0.35f, 0.85f)); } }
                for (int i = 0; i < n; i++) if ((i / 8) % 2 == 0) for (int v = 0; v < 2; v++) Set(30 + i, Y(bare[i]) - v, new Color(0.65f, 0.65f, 0.65f));
                // the hull: its solid's box, sunk and pitched as the layout stands it (along its own slide = the line here)
                { float t = Mathf.Tan(p.PitchDeg * Mathf.Deg2Rad) * (Vector2.Dot(p.Axis, p.Fwd) >= 0f ? 1f : -1f) * Mathf.Abs(Vector2.Dot(p.Axis, p.Fwd)); var k = new Color(1f, 0.87f, 0.15f);
                  Vector2 C(float along, float y) => new Vector2(X(-along), Y(p.PivotY + y + along * t)); var c0 = C(f.AlongLo, f.YLo); var c1 = C(f.AlongHi, f.YLo); var c2 = C(f.AlongHi, f.YHi); var c3 = C(f.AlongLo, f.YHi);
                  Seg(c0, c1, k, 1.3f); Seg(c1, c2, k, 1.3f); Seg(c2, c3, k, 1.3f); Seg(c3, c0, k, 1.3f); Seg(C(f.AlongLo, 0f), C(f.AlongHi, 0f), k, 0.6f, 4f); } // dashes: the pivot's level (the hull's floor line)
                // a 1.8 m figure on the ground, 6 m up the slide from the hull's open end
                { float sv = -f.AlongLo + 6f; int i = Mathf.Clamp(Mathf.RoundToInt((sv - sLo) / S), 0, n - 1); float x = 30 + i, y0 = Y(shp[i]); var k = new Color(0.3f, 0.95f, 1f); Seg(new Vector2(x, y0), new Vector2(x, y0 + 1.55f / S), k, 2.2f); Disc(x, y0 + 1.67f / S, k, 0.13f / S); Seg(new Vector2(x - 5, y0 + 1.3f / S), new Vector2(x + 5, y0 + 1.3f / S), k, 1.5f); }
                var tc = l.Type == 0 ? new Color(1f, 0.3f, 0.2f) : l.Type == 1 ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.8f, 0.45f, 1f); for (int b = 0; b < 4; b++) for (int i = 0; i < W; i++) { Set(i, b, tc); Set(i, Hh - 1 - b, tc); if (i < Hh) { Set(b, i, tc); Set(W - 1 - b, i, tc); } }
                int bar = Mathf.RoundToInt(5f / S); for (int y = 0; y < 4; y++) for (int x = 0; x < bar; x++) Set(W - 30 - bar + x, 16 + y, Color.white); for (int y = 0; y < Mathf.RoundToInt(1f / S); y++) for (int x = 0; x < 4; x++) Set(W - 30 - 4 + x, 16 + y, Color.white); Text("5 M", W - 30 - bar, 40, 2, Color.white); Text("1 M", W - 30 - 34, 16 + 20 + 12 + 14, 2, Color.white);
                Text("SEED " + s.Id, 14, Hh - 12, 3, Color.white);
                int ib = Mathf.Clamp(X(-(f.AlongHi + 1.5f)) - 30, 0, n - 1); float bankTop = float.MinValue; for (int i = Mathf.Max(0, ib - 200); i < Mathf.Min(n, ib + 200); i++) bankTop = Mathf.Max(bankTop, shp[i] - bare[i]);
                Debug.Log($"CW cut: seed {s.Id} ({(l.Type == 0 ? "slide" : l.Type == 1 ? "broken" : "tumbled")}): the wake hull's box is {f.AlongHi - f.AlongLo:0.0} m long and {f.YHi - f.YLo:0.0} m high, its pivot {p.Sink:0.00} m under its bed, pitched {p.PitchDeg:0.0} degrees; the bank ahead stands {bankTop:0.0} m over the old land on this line; the picture shows {sHi - sLo:0} m");
                System.Array.Copy(col, 0, all, (picks.Count - 1 - row) * W * Hh, W * Hh); row++;
            }
            var tex = new Texture2D(W, Hh * picks.Count, TextureFormat.RGB24, false); tex.SetPixels(all); tex.Apply();
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); File.WriteAllBytes(Path.Combine(dir, "layer4_side_cuts.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); CW = SheetW; CH = SheetH;
        }
        static void Save(string name, Color[] c, int rows)
        {
            var tex = new Texture2D(SheetW, SheetH * rows, TextureFormat.RGB24, false); tex.SetPixels(c); tex.Apply();
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); Directory.CreateDirectory(dir); File.WriteAllBytes(Path.Combine(dir, name), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        static Color[] Sheet(List<Seed> seeds, int layer)
        {
            CW = SheetW; CH = SheetH; col = new Color[SheetW * SheetH]; var back = new Color(0.07f, 0.08f, 0.09f); for (int q = 0; q < col.Length; q++) col[q] = back;
            for (int k = 0; k < seeds.Count; k++)
            {
                var s = seeds[k]; int ox = Gap + k * (N + Gap), oy = Foot, M = N + 2; bool shaped = layer == 4 || layer == 6, close = layer == 6; var h = shaped ? s.Shaped : s.Bare; float line = close ? 0.5f : 2f;
                Vector2 P(Vector2 w) => new Vector2(ox + (w.x - s.C.x) / Px + N / 2, oy + (w.y - s.C.y) / Px + N / 2);
                if (shaped) { s.SteepCrash = 0; s.SteepLand = 0; s.Rock = 0; s.SteepMax = 0f; s.SlopeMax = 0f; s.CutM = 0f; s.RaiseM = 0f; s.SteepToStand = 999f; s.SteepToHull = 999f; s.Cat = new int[3]; }
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    int q = (j + 1) * M + i + 1; float gx = (h[q + 1] - h[q - 1]) / (2f * Px), gz = (h[q + M] - h[q - M]) / (2f * Px);
                    float lit = (gx + 1f - gz) / Mathf.Sqrt(1f + gx * gx + gz * gz), tone = Mathf.Lerp(0.42f, 0.86f, Mathf.InverseLerp(s.Lo, s.Hi, h[q])) * Mathf.Clamp(0.55f + 0.45f * lit, 0.3f, 1.2f);
                    var c = new Color(tone, tone, tone * 1.04f);
                    if (Mathf.Floor(h[q] / line) != Mathf.Floor(h[q + 1] / line) || Mathf.Floor(h[q] / line) != Mathf.Floor(h[q + M] / line)) c *= Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + 1] / 2f) || Mathf.Floor(h[q] / 2f) != Mathf.Floor(h[q + M] / 2f) || !close ? 0.78f : 0.9f; // a height line every 2 m (close-up: every 0.5 m, the 2 m ones darker)
                    if (shaped)
                    {
                        float d = s.Shaped[q] - s.Bare[q]; c *= 1f - 0.5f * s.Tint[q]; s.SlopeMax = Mathf.Abs(d) > 0.005f ? Mathf.Max(s.SlopeMax, Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg) : s.SlopeMax; s.CutM = Mathf.Min(s.CutM, d); s.RaiseM = Mathf.Max(s.RaiseM, d);
                        if (close) { if (d > 0.02f) c = Color.Lerp(c, new Color(1f, 0.8f, 0.25f), 0.25f + Mathf.Clamp01(d / 2f) * 0.6f); else if (d < -0.02f) c = Color.Lerp(c, new Color(0.15f, 0.35f, 0.85f), 0.25f + Mathf.Clamp01(-d / 1f) * 0.6f); }
                        else if (d > 0.02f) c = Color.Lerp(c, new Color(1f, 0.93f, 0.7f), Mathf.Clamp01(d) * 0.55f); else if (d < -0.02f) c = Color.Lerp(c, new Color(0.2f, 0.3f, 0.55f), Mathf.Clamp01(-d * 2f) * 0.65f);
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
                    if (On12k) for (int hk = 0; hk < 720; hk++) if (hk / 12 % 2 == 0) { var hc = s.Site + CrashLayout.Dir(hk * 0.5f) * 60f; float hx = (hc.x - s.C.x) / Px + N / 2, hy = (hc.y - s.C.y) / Px + N / 2; if (hx >= 0f && hx < N && hy >= 0f && hy < N) Disc(ox + hx, oy + hy, new Color(0.55f, 1f, 0.6f), 1f); } // the flat start circle (dashed green)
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
                if (close)
                {
                    // the close-up's marks: piece boxes (black), his place (yellow dot in black), each fire (red dot in a white ring), the pile (brown square)
                    var l = s.L; if (l.Ok) { foreach (var p in l.Puts) Piece(p, P, new Color(0.05f, 0.05f, 0.05f), 1.4f);
                    if (l.Shelf != null) { var sh = l.Shelf; var ax = (sh.B - sh.A).normalized; var sd = new Vector2(ax.y, -ax.x) * sh.HalfWidth; Seg(P(sh.A + sd), P(sh.B + sd), Color.white, 0.8f, 5f); Seg(P(sh.A - sd), P(sh.B - sd), Color.white, 0.8f, 5f); for (int e = 0; e < 12; e++) { float a0 = Mathf.PI * e / 12f, a1 = Mathf.PI * (e + 1) / 12f; if (e % 2 == 1) continue; Seg(P(sh.B + sd * Mathf.Cos(a0) + ax * sh.HalfWidth * Mathf.Sin(a0)), P(sh.B + sd * Mathf.Cos(a1) + ax * sh.HalfWidth * Mathf.Sin(a1)), Color.white, 0.8f); Seg(P(sh.A + sd * Mathf.Cos(a0) - ax * sh.HalfWidth * Mathf.Sin(a0)), P(sh.A + sd * Mathf.Cos(a1) - ax * sh.HalfWidth * Mathf.Sin(a1)), Color.white, 0.8f); } }
                    foreach (var f in l.Fires) { var w = P(f.At); Disc(w.x, w.y, Color.white, 9f); Disc(w.x, w.y, new Color(0.95f, 0.15f, 0.05f), 6.5f); }
                    { var w = P(l.Pile); for (int v = -8; v <= 8; v++) for (int u = -8; u <= 8; u++) Set(Mathf.RoundToInt(w.x) + u, Mathf.RoundToInt(w.y) + v, Mathf.Abs(u) > 5 || Mathf.Abs(v) > 5 ? Color.white : new Color(0.5f, 0.3f, 0.1f)); }
                    { var w = P(l.Stand); Disc(w.x, w.y, Color.black, 9f); Disc(w.x, w.y, new Color(1f, 0.87f, 0.15f), 6f); } }
                }
                if (layer >= 3) { var tc = s.L.Type == 0 ? new Color(1f, 0.3f, 0.2f) : s.L.Type == 1 ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.8f, 0.45f, 1f); for (int b = 0; b < 5; b++) for (int i = 0; i < N; i++) { Set(ox + i, oy + b, tc); Set(ox + i, oy + N - 1 - b, tc); Set(ox + b, oy + i, tc); Set(ox + N - 1 - b, oy + i, tc); } } // the type: red slide, green broken in the air, violet tumbled
                col = keep; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = (oy + j) * SheetW + ox + i; col[q] = draw[q]; }
                // every panel: the wind (blue, points where it blows to), north (white, up), the scale, the seed
                var wc = new Vector2(ox + 40, oy + N - 40); Disc(wc.x, wc.y, new Color(0f, 0f, 0f), 34f); var wd = CrashLayout.Dir(s.L.WindToward); Arrow(wc - wd * 24f, wc + wd * 24f, new Color(0.2f, 0.85f, 1f), 2f, 12f);
                var nc = new Vector2(ox + N - 26, oy + N - 40); Disc(nc.x, nc.y, new Color(0f, 0f, 0f), 22f); Arrow(nc - Vector2.up * 15f, nc + Vector2.up * 15f, Color.white, 0.8f, 8f);
                int barM = close ? 10 : 50; int bar = Mathf.RoundToInt(barM / Px); for (int y = 0; y < 30; y++) for (int x = 0; x < bar + 16; x++) Set(ox + 8 + x, oy + 8 + y, Color.black);
                for (int y = 0; y < 4; y++) for (int x = 0; x < bar; x++) Set(ox + 16 + x, oy + 14 + y, Color.white); Text(barM + " M", ox + 16, oy + 33, 2, Color.white);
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
            foreach (var st in l.Stamps) { if (st.Mode == LandStampMode.Patch) continue; if (st.Tint > 0f && st.Depth == 0f && st.DepthB == 0f && st.Mode == LandStampMode.Add) continue; var ab = st.B - st.A; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(w - st.A, ab) / ab.sqrMagnitude) : 0f; float dd = Vector2.Distance(w, st.A + ab * t) - st.HalfWidth - Mathf.Max(st.Rim, 0f) * 0.5f; if (dd < best) { best = dd; cat = st.Name.StartsWith("bed") ? 0 : st.Name.Contains("bank") ? 1 : 2; } }
            s.Cat[cat]++;
        }
        static void Piece(CrashLayout.Put p, System.Func<Vector2, Vector2> P, Color k, float r)
        {
            var f = p.Fwd; var rt = new Vector2(f.y, -f.x); var sd = p.Side;
            // a hull on its side: the box is what stands over the ground (wider than upright), the dashed box is the ground its wings go into, the short line is the way out of its open end
            float a0 = sd != null ? sd.BodyAlongLo : p.F.AlongLo, a1 = sd != null ? sd.BodyAlongHi : p.F.AlongHi, c0 = sd != null ? sd.BodyAcrossLo : p.F.AcrossLo, c1 = sd != null ? sd.BodyAcrossHi : p.F.AcrossHi;
            var q = new[] { p.At + f * a0 + rt * c0, p.At + f * a1 + rt * c0, p.At + f * a1 + rt * c1, p.At + f * a0 + rt * c1 };
            for (int e = 0; e < 4; e++) Seg(P(q[e]), P(q[(e + 1) % 4]), k, sd != null ? r + 0.9f : r);
            if (sd == null) return;
            var w = new[] { p.At + f * sd.WingAlongLo + rt * sd.WingAcrossLo, p.At + f * sd.WingAlongHi + rt * sd.WingAcrossLo, p.At + f * sd.WingAlongHi + rt * sd.WingAcrossHi, p.At + f * sd.WingAlongLo + rt * sd.WingAcrossHi };
            for (int e = 0; e < 4; e++) Seg(P(w[e]), P(w[(e + 1) % 4]), k, Mathf.Max(0.6f, r * 0.6f), 3f);
            Seg(P(p.OpenAt), P(p.OpenAt + p.OpenOut * CrashLayout.R.SideOpenClearM), Color.white, Mathf.Max(0.8f, r * 0.7f));
        }
    }
}
