using System.Collections;
using System.IO;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1, LAYER 5 (the pieces settle): game stills of one seed for the director, by night as the game starts and by day. -cwL5 -cwSeed N.
    // His wake view from the Nose, the site from 35 m, the shelf (when the seed has one), the Nose's front bank, and every side-lying hull from outside and from inside.
    // No text on the pictures. FORCED by the probe: he is kept alive and warm; the day pictures are taken after the clock is set to 12:00.
    public static partial class CwProbe
    {
        static bool CwL5Side => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSideAll") >= 0; // FORCED: the seed made a tumbled crash with both free hulls rolled (for a side-lying Mid)
        public static void LookSay() { foreach (var g in UnityEditor.AssetDatabase.FindAssets("t:TerrainSettings")) { var path = UnityEditor.AssetDatabase.GUIDToAssetPath(g); var ts = UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(path); if (ts) Debug.Log($"CWLOOK {path}: gameLook {ts.gameLook}, torn earth {ts.look.tornEarth}, frozen soil {ts.look.frozenSoil}, from json {JsonUtility.FromJson<GE.Survival.Core.LookSettings>(JsonUtility.ToJson(ts.look)).tornEarth}"); } }
        // -cwL5Keep (Lead 12-29, the office's warning): the kept land (LAND-KEEP-1) against the crash's stamps. A restart in the same Play must give the same cut land under every piece and the shelf;
        // then the switch is turned OFF and he restarts again: the land must be made again, bare, not the kept cut land. No stills.
        static bool CwL5Keep => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwL5Keep") >= 0;
        static System.Collections.Generic.List<Vector2> L5Pts(CrashLayout L)
        {
            var pts = new System.Collections.Generic.List<Vector2>();
            foreach (var p in L.Puts) for (float a = -12f; a <= 12f; a += 1.5f) for (float c = -12f; c <= 12f; c += 1.5f) pts.Add(p.Centre + new Vector2(a, c));
            if (L.Shelf != null) for (float a = -8f; a <= 8f; a += 1f) for (float c = -8f; c <= 8f; c += 1f) pts.Add((L.Shelf.A + L.Shelf.B) * 0.5f + new Vector2(a, c));
            return pts;
        }
        static IEnumerator L5Restart(System.Action keep, string why)
        {
            var was = CrashWatchRig.I; bool went = CrashWatchRestart.Go(why); double w0 = UnityEditor.EditorApplication.timeSinceStartup;
            while ((CrashWatchRig.I == was || CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid) && UnityEditor.EditorApplication.timeSinceStartup - w0 < 300) { keep(); yield return null; }
            yield return Up6(); { float t = Time.time; while (Time.time - t < 3f) yield return null; }
            L5Say($"  restart ({why}): asked {went}; a new world {(CrashWatchRig.I != was && CrashWatchRig.I ? "came up" : "DID NOT come up")} after {UnityEditor.EditorApplication.timeSinceStartup - w0:0} s; the land is {GE.Survival.Terrain.LandKeep.LastSaid}, reused {GE.Survival.Terrain.LandKeep.Reused} time(s)"); if (T.Gen.Valley?.Forest != null) { var fo = T.Gen.Valley.Forest; var rr = CrashWatchRig.I; int n = 0; foreach (var c in Object.FindObjectsByType<Transform>()) if (c.name.StartsWith("Felled trees")) n++; L5Say($"  the forest after it: burnt answer {(fo.Burnt != null ? "given" : "none")}, free answer {(fo.KeepFree != null ? "given" : "none")}, heaps of felled trees in the scene {n}, felled trunks {(rr && rr.Lay != null && rr.Lay.Lane != null ? rr.Lay.Lane.Laid : 0)}, trees within 100 m of his place {fo.Near(rr.SpawnAt.x, rr.SpawnAt.z, 100f).Count}"); }
        }
        static IEnumerator L5Keep(CrashWatchRig r, System.Action keep)
        {
            int fails = 0; var L = r.Lay; var pts = L5Pts(L); int n = pts.Count; var gen0 = new float[n]; var gr0 = new float[n]; var bare = new float[n]; float cut = 0f; int cutN = 0;
                        for (int i = 0; i < n; i++) { gen0[i] = T.Gen.Height(pts[i].x, pts[i].y); gr0[i] = T.Ground.GroundHeight(pts[i].x, pts[i].y); bare[i] = T.Gen.BareHeight(pts[i].x, pts[i].y); float d = Mathf.Abs(gen0[i] - bare[i]); cut = Mathf.Max(cut, d); if (d > 0.02f) cutN++; }
            string place0 = L.Describe(); int stamps0 = T.Gen.Stamps != null ? T.Gen.Stamps.Count : 0;
            L5Say($"=== LAYER 5 kept land against the stamps, seed {T.Seed}: {n} points under the {L.Puts.Count} pieces{(L.Shelf != null ? " and the shelf" : " (NO shelf on this seed)")}; {stamps0} stamps; the land is cut at {cutN} of them, the most {cut:0.00} m; the land is {GE.Survival.Terrain.LandKeep.LastSaid} ===");
            // 1: a restart with nothing changed: the land is kept, and is the same cut land
            yield return L5Restart(keep, "probe: the same world again"); r = CrashWatchRig.I; var L1 = r ? r.Lay : null;
            { float dg = 0f, dd = 0f; for (int i = 0; i < n; i++) { dg = Mathf.Max(dg, Mathf.Abs(T.Gen.Height(pts[i].x, pts[i].y) - gen0[i])); dd = Mathf.Max(dd, Mathf.Abs(T.Ground.GroundHeight(pts[i].x, pts[i].y) - gr0[i])); }
              bool ok = L1 != null && dg < 0.0005f && dd < 0.0005f && L1.Describe() == place0 && GE.Survival.Terrain.LandKeep.LastSaid == "kept" && r.Pieces.Count == L1.Puts.Count; if (!ok) fails++;
              L5Say($"  {(ok ? "PASS" : "FAIL")} 1: after a restart the land under the pieces is the same: the land's own height differs by at most {dg * 1000f:0.0} mm, the ground as made by at most {dd * 1000f:0.0} mm; the layout {(L1 != null && L1.Describe() == place0 ? "the same" : "DIFFERENT")}; {(r ? r.Pieces.Count : 0)} pieces laid; the land was {GE.Survival.Terrain.LandKeep.LastSaid}"); }
            // 2: the switch turned OFF, a restart: the land must be made again and be bare
            CrashWatchRig.ForceRebuild = false;
            yield return L5Restart(keep, "probe: the rebuild switched OFF"); r = CrashWatchRig.I;
            { float db = 0f, dd = 0f; for (int i = 0; i < n; i++) { db = Mathf.Max(db, Mathf.Abs(T.Gen.Height(pts[i].x, pts[i].y) - bare[i])); dd = Mathf.Max(dd, Mathf.Abs(T.Ground.GroundHeight(pts[i].x, pts[i].y) - bare[i])); }
              int st = T.Gen.Stamps != null ? T.Gen.Stamps.Count : 0; bool ok = r && r.Lay == null && r.CrashLaid && st == 0 && db < 0.0005f && dd < 0.05f && /* the ground's cells read between their corners: a few cm off the land's own height on a slope; the cut was up to 2 m */ GE.Survival.Terrain.LandKeep.LastSaid.StartsWith("made"); if (!ok) fails++;
              L5Say($"  {(ok ? "PASS" : "FAIL")} 2: switched OFF and restarted: {st} stamps; the land's own height is the bare land within {db * 1000f:0.0} mm; the ground as made is within {dd * 1000f:0.0} mm of the bare land; the played crash site {(r && r.CrashLaid && r.Lay == null ? "is laid" : "is NOT laid")}; the land was {GE.Survival.Terrain.LandKeep.LastSaid}"); }
            // 3: the switch ON again, a restart: the cut land comes back
            CrashWatchRig.ForceRebuild = true;
            yield return L5Restart(keep, "probe: the rebuild switched ON again"); r = CrashWatchRig.I; L1 = r ? r.Lay : null;
            { float dg = 0f, dd = 0f; for (int i = 0; i < n; i++) { dg = Mathf.Max(dg, Mathf.Abs(T.Gen.Height(pts[i].x, pts[i].y) - gen0[i])); dd = Mathf.Max(dd, Mathf.Abs(T.Ground.GroundHeight(pts[i].x, pts[i].y) - gr0[i])); }
              bool ok = L1 != null && dg < 0.0005f && dd < 0.0005f && L1.Describe() == place0; if (!ok) fails++;
              L5Say($"  {(ok ? "PASS" : "FAIL")} 3: switched ON again and restarted: the land's own height differs from the first start by at most {dg * 1000f:0.0} mm, the ground as made by at most {dd * 1000f:0.0} mm; the layout {(L1 != null && L1.Describe() == place0 ? "the same" : "DIFFERENT")}; the land was {GE.Survival.Terrain.LandKeep.LastSaid}"); }
            L5Say($"RESULT layer 5 kept land seed {T.Seed}: {(fails == 0 ? "PASS" : fails + " FAILED")}"); Done(fails == 0 ? 0 : 1);
        }
        // a place for a site still: d m out at eye height, the land and the wreck clear of the whole sight line until 6 m from the target, and nothing of the wreck within 5 m of the camera
        static Vector3 SiteCam(Vector3 target, float d, Vector3 awayFrom, float eye)
        {
            stClear = false; var t = T; Vector3 bd = Flat(target - awayFrom).sqrMagnitude > 0.01f ? Flat(target - awayFrom).normalized : Vector3.forward; Vector3 best = target + bd * d; float bestBad = float.MaxValue;
            for (int k = 0; k < 24; k++)
            {
                float deg = ((k + 1) / 2) * 15f * (k % 2 == 0 ? 1f : -1f); var c = target + Quaternion.Euler(0f, deg, 0f) * bd * d; if (t.Ground == null || !t.Ground.Contains(c.x, c.z)) continue; c.y = t.Ground.SurfaceHeight(c.x, c.z) + eye;
                float bad = 0f; for (float u = 1f; u < d - 6f; u += 1f) { var q = Vector3.MoveTowards(c, target, u); if (t.Ground.SurfaceHeight(q.x, q.z) > q.y - 0.3f) bad += 1f; }
                foreach (var pc in CrashWatchRig.I.Pieces) foreach (var rn in pc.Root.GetComponentsInChildren<Renderer>()) if (rn.bounds.SqrDistance(c) < 25f) { bad += 10f; break; }
                if (Physics.Raycast(c, (target - c).normalized, out var h, d - 6f, ~0, QueryTriggerInteraction.Ignore)) bad += 3f;
                if (Physics.Raycast(target, (c - target).normalized, out var h2, d, ~0, QueryTriggerInteraction.Ignore) && h2.distance > 6f) bad += 3f; /* a wall seen from behind stops no ray: looked for from the far end too */
                bad += Mathf.Abs(deg) / 400f; if (bad < bestBad) { bestBad = bad; best = c; }
            }
            stClear = bestBad < 1f; return best;
        }
        static bool CwL5Off => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwL5Off") >= 0;
        static bool CwL5 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwL5") >= 0;
        static void L5Say(string s) { Debug.Log("CWPROBE " + s); File.AppendAllText(outDir + $"facts_seed{seed}{(CwL5Side ? "_forced" : "")}{(CwL5Keep ? "_keep" : "")}.txt", s + "\n"); }
        static IEnumerator RunL5()
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, CwLayerSheets.On12k ? "../../reports/world/crash-rebuild/layer5_12k/" : "../../reports/world/crash-rebuild/layer5/")); Directory.CreateDirectory(outDir); pre = CwL5Side ? $"s{seed}_forced_" : $"s{seed}_"; File.WriteAllText(outDir + $"facts_seed{seed}{(CwL5Side ? "_forced" : "")}{(CwL5Keep ? "_keep" : "")}.txt", "");
            CrashWatchRig.PlayOn = true; yield return Up6(); /* the rebuild's switch was set on before Play (RunAndQuit), so the land is cut */ var r = CrashWatchRig.I; var L = r ? r.Lay : null;
            if (CwL5Off)
            {   // the switch OFF: the crash site as played. Facts and two stills, to set beside the same start before the rebuild
                pre = $"s{seed}_OFF_"; File.WriteAllText(outDir + $"facts_seed{seed}_OFF.txt", ""); void Off(string s) { Debug.Log("CWPROBE " + s); File.AppendAllText(outDir + $"facts_seed{seed}_OFF.txt", s + "\n"); }
                if (T == null || r == null || !r.CrashLaid) { Off("the crash world did not come up"); Done(2); yield break; }
                { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) yield return null; } { float t = Time.time; while (Time.time - t < 8f) yield return null; }
                int st = T.Gen.Stamps != null ? T.Gen.Stamps.Count : 0; string fp = ""; for (int i = 0; i < r.FirePoints.Count; i++) fp += $" {r.FireName(i)} ({r.FirePoints[i].x:0.00}, {r.FirePoints[i].z:0.00})";
                bool ok = r.Lay == null && r.Pieces.Count == 0 && st == 0 && CrashLayout.Current == null && r.HullNightLaid;
                Off($"=== the switch OFF, seed {T.Seed}: the layout {(r.Lay == null && CrashLayout.Current == null ? "not made" : "MADE")}; {st} stamps in the land; the played crash site laid at yaw {r.CrashYaw:0}, {r.FirePoints.Count} fires:{fp}; his hull place ({r.HullBodyAt.x:0.00}, {r.HullBodyAt.z:0.00}) in {r.HullPart}, the hull fire ({r.HullFireAt.x:0.00}, {r.HullFireAt.z:0.00}), the pile ({r.PileAt.x:0.00}, {r.PileAt.z:0.00}); he woke {(r.WokeAtHull ? "in the hull" : "NOT in the hull")}; start {r.StartFace} ===");
                { var gd = T.Ground; int tornN = 0, all = 0; for (int j = 0; j < gd.Nz; j++) for (int i = 0; i < gd.Nx; i++) { all++; if (gd.KindAt(i, j) == GE.Survival.Core.GroundKind.TornEarth) tornN++; } Off($"  {(tornN == 0 ? "PASS" : "FAIL")} torn earth with the switch OFF: {tornN} of {all} ground points round him are torn earth"); }
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwL5Film") >= 0)
                {   // the pressed film (GroundVertexLit, FAST-1) on ordinary bare ground: a dug hole and a row of footprints near the camera, at midday.
                    // The same still with and without the torn earth line in the shader must not differ (Lead 12-29)
                    O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); var gd = T.Ground; var at = T.StartSite + new Vector3(9f, 0f, 3f);
                    int ci = Mathf.RoundToInt((at.x - gd.Origin.x) / gd.Cell), cj = Mathf.RoundToInt((at.z - gd.Origin.y) / gd.Cell);
                    for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) gd.SetSnow(ci + i, cj + j, 0f, 0f);
                    for (int k = 0; k < 5; k++) gd.SetSnow(ci - 4 + (k % 2), cj - 4 + k * 2, 0f, 0f);
                    { float t = Time.time; while (Time.time - t < 6f) yield return null; }
                    var look = new Vector3(gd.Origin.x + (ci - 1) * gd.Cell, 0f, gd.Origin.y + cj * gd.Cell); look.y = gd.SurfaceHeight(look.x, look.z);
                    Shot("5_film_hole_and_prints_day", look + new Vector3(2.5f, 2.2f, -4.5f), look, "the switch OFF: a hole dug to the ground and five footprints, 5 m from the camera, midday");
                    Off($"  the film still: a hole of 9 points and 5 footprints at ({at.x:0.0}, {at.z:0.0}); the ground kind there {gd.KindAt(ci, cj)}"); yield return null;
                }
                var c0 = Cam().transform; Shot("1_wake_view_night", c0.position, c0.position + c0.forward * 10f, "the switch OFF: the play camera as it stands when he wakes"); yield return null;
                var tg = r.HullFireAt + Vector3.up * 1.5f; var cm = StCam(tg, 35f, r.SpawnAt, 1.7f); Shot("2_site_35m_night", cm, tg, "the switch OFF: the played crash site from 35 m"); yield return null;
                {   // the camp's land-side walk (the one line the rebuild changed in CampRig): the walk as the trunk has it against the walk as it is now, every bearing
                    var camp = Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>(); var cs = camp ? camp.settings : null; var g = T.Gen; int nb = cs ? Mathf.Max(8, cs.bearings) : 0, differ = 0; string rs = "";
                    for (int b = 0; b < nb; b++)
                    {
                        float a = b * 2f * Mathf.PI / nb; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var o = T.StartSite; var prev = o; float rOld = 0f, rNew = 0f;
                        for (float m = 2f; m <= cs.landLookM; m += 2f) { var p = o + d * m; float dd = Vector2.Distance(new Vector2(prev.x, prev.z), new Vector2(p.x, p.z)); if (g.WaterLevel(p.x, p.z) > g.Height(p.x, p.z) + 0.05f || (dd > 0.01f && Mathf.Atan2(Mathf.Abs(g.Height(p.x, p.z) - g.Height(prev.x, prev.z)), dd) * Mathf.Rad2Deg > cs.landSteepDeg)) break; rOld = m; prev = p; }
                        prev = o; for (float m = 2f; m <= cs.landLookM; m += 2f) { var p = o + d * m; float hp = g.BareHeight(p.x, p.z); if (g.WaterLevel(p.x, p.z) > hp + 0.05f || Mathf.Atan2(Mathf.Abs(hp - g.BareHeight(prev.x, prev.z)), 2f) * Mathf.Rad2Deg > cs.landSteepDeg) break; rNew = m; prev = p; }
                        if (rOld != rNew) differ++; rs += $" {rOld:0}{(rOld != rNew ? $"/{rNew:0}" : "")}";
                    }
                    bool walkOk = camp && nb > 0 && differ == 0; ok &= walkOk;
                    Off($"  the land-side walk, {nb} bearings from the start site ({T.StartSite.x:0.0}, {T.StartSite.z:0.0}): {differ} differ between the trunk's walk and today's; the camp's pick: bearing {(camp ? Mathf.Round(Mathf.Atan2(camp.LandDir.x, camp.LandDir.z) * Mathf.Rad2Deg + 360f) % 360f : -1f):0} deg, {(camp ? camp.LandReachM : -1f):0} m; the runs in m (trunk's, /today's where they differ):{rs}");
                }
                Off($"RESULT switch OFF seed {T.Seed}: {(ok ? "PASS" : "FAIL")}"); Done(ok ? 0 : 1); yield break;
            }
            if (T == null || r == null || !r.CrashLaid || L == null) { L5Say("the crash world did not come up, or the land was made without the layout"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) { Keep(); yield return null; } }
            { float t = Time.time; while (Time.time - t < 8f) { Keep(); yield return null; } }
            if (CwL5Keep) { yield return L5Keep(r, Keep); yield break; }
            string[] types = { "SLIDE", "BROKEN", "TUMBLED" }; int side = 0; foreach (var p in L.Puts) if (p.Side != null) side++;
            L5Say($"=== LAYER 5, seed {T.Seed}{(CwL5Side ? " FORCED to a tumbled crash with both free hulls rolled" : "")}: {types[Mathf.Clamp(L.Type, 0, 2)]}; {r.Pieces.Count} of {L.Puts.Count} pieces laid, {side} hull(s) on a side; shelf {(L.Shelf != null ? "yes" : "no")}; the layout {(L.Ok ? "in range" : "NOT IN RANGE")}; he woke {(r.WokeAtHull ? "in the hull" : "NOT in the hull")} ({r.WakeNote}); weather {(O.Snow != null && O.Snow.Weather != null ? O.Snow.Weather.Kind.ToString() : "-")}; skins made {CrashPieces.SkinsMade}, missing {CrashPieces.SkinsMissing} ===");
            {   // where the world's own rules think the crash is: the wake place, the calm zone, the cold's zero height, the sleepers, the Watcher
                { float t = Time.time; while (r.S.sleepersOn && !CrashWatchSleepers.Picked && Time.time - t < 60f) { Keep(); yield return null; } }
                string sl = ""; int okN = 0; foreach (var s in CrashWatchSleepers.Spots) { if (s.Ok) okN++; sl += $" ({s.At.x:0}, {s.At.z:0}) {(s.Ok ? "ok" : "NOT ok")}, {new Vector2(s.At.x - L.Stand.x, s.At.z - L.Stand.y).magnitude:0} m;"; } var me = T.Player.transform.position;
                float dSpawn = new Vector2(r.SpawnAt.x - L.Stand.x, r.SpawnAt.z - L.Stand.y).magnitude, dZero = new Vector2(T.ZeroSite.x - L.Stand.x, T.ZeroSite.z - L.Stand.y).magnitude, dMe = new Vector2(me.x - L.Stand.x, me.z - L.Stand.y).magnitude, floorOff = T.ColdFloorY - T.Gen.Height(L.Stand.x, L.Stand.y); bool right = dSpawn < 1f && dZero < 1f && dMe < 3f && Mathf.Abs(floorOff) < 0.1f;
                L5Say($"  {(right ? "PASS" : "FAIL")} places, {(T.Land12kOn ? "the 12 km land" : "today's land")}: he stands {dMe:0.0} m from the layout's wake place, the start site is {new Vector2(T.StartSite.x - L.Stand.x, T.StartSite.z - L.Stand.y).magnitude:0} m off; SpawnAt {dSpawn:0.0} m off it, the cold's zero place {dZero:0.0} m off it, the cold's floor {floorOff:+0.00;-0.00} m against its ground");
                L5Say($"  sleepers {(r.S.sleepersOn ? "on" : "OFF in this gate")}, picked {CrashWatchSleepers.Picked}: {okN} ok of {CrashWatchSleepers.Spots.Count}:{sl} {CrashWatchSleepers.Note}"); 
            }
            Vector3 P3(Vector2 v, float up) => new Vector3(v.x, r.GroundY(v.x, v.y) + up, v.y);
            { var gd = T.Ground; int tornN = 0, bareN = 0; for (int j = 0; j < gd.Nz; j++) for (int i = 0; i < gd.Nx; i++) { if (gd.KindAt(i, j) == GE.Survival.Core.GroundKind.TornEarth) tornN++; if (gd.SnowAt(i, j) < 0.01f) bareN++; } { var site = L.WakePut.Centre; int n = 480; float step = 0.5f; var tex = new Texture2D(n, n, TextureFormat.RGB24, false); for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float wx = site.x + (x - n / 2) * step, wz = site.y + (y - n / 2) * step; int gi = Mathf.RoundToInt((wx - gd.Origin.x) / gd.Cell), gj = Mathf.RoundToInt((wz - gd.Origin.y) / gd.Cell); Color c = Color.magenta; if (gd.InRange(gi, gj)) { var k = gd.KindAt(gi, gj); float sn = gd.SnowAt(gi, gj); c = k == GE.Survival.Core.GroundKind.TornEarth ? new Color(0.5f, 0.1f, 0f) : k == GE.Survival.Core.GroundKind.Rock ? new Color(0.2f, 0.2f, 0.25f) : sn < 0.01f ? new Color(0.9f, 0.8f, 0.2f) : Color.Lerp(new Color(0.55f, 0.6f, 0.7f), Color.white, Mathf.Clamp01(sn / 1f)); } foreach (var p in L.Puts) if (p.Inside(new Vector2(wx, wz), 0f)) c = Color.Lerp(c, Color.black, 0.5f); tex.SetPixel(x, y, c); } System.IO.File.WriteAllBytes($"Logs/l6map_seed{T.Seed}.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); }
              L5Say($"  the ground round him: {tornN} points of torn earth, {bareN} points with no snow, of {gd.Nx * gd.Nz}; {CrashLayout.SnowNote}"); }
            // the ground is only drawn in full (torn earth, drifts) in a ring round him; a hull farther off is shown on the far land's plain white. He is stood 40 m past the hull, away from the wake place
            System.Collections.IEnumerator GoNear(CrashLayout.Put p)
            {
                var d = (p.Centre - L.Stand).normalized; var at = p.Centre + d * 40f; for (int k = 0; k < 12 && T.Gen.WaterLevel(at.x, at.y) > T.Gen.Height(at.x, at.y); k++) at = p.Centre + CrashLayout.Dir(CrashLayout.Bearing(d) + (k + 1) * 30f) * 40f;
                O.Move.Place(new Vector3(at.x, T.Gen.Height(at.x, at.y) + 0.5f, at.y), 0f); float t = Time.time; while (Time.time - t < 5f) { Keep(); yield return null; }
                L5Say($"  FORCED for the stills of {p.Name}: he was put {Flat(T.Player.transform.position - new Vector3(p.Centre.x, 0f, p.Centre.y)).magnitude:0} m from it, so the ground there is drawn in full");
            }
            bool fogPass = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwL5Fog") >= 0;
            for (int pass = 0; pass < (fogPass ? 3 : 2); pass++)
            {
                string tag = pass == 0 ? "night" : pass == 1 ? "day" : "fogday";
                if (pass == 2) { float t = Time.time; while (Time.time - t < 12f) { if (O.Snow.Weather.Kind != GE.Survival.Snow.WeatherKind.Calm) O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Keep(); yield return null; } int step0 = T.FogStepNow; T.SetFogStep(1); { float t2 = Time.time; while (Time.time - t2 < 3f) { Keep(); yield return null; } } L5Say($"  FORCED for the fog stills: the land's near fog step (was step {step0}; fog now from {GE.Survival.Core.ViewOptions.FogStartM:0} to {GE.Survival.Core.ViewOptions.FogEndM:0} m), the weather {O.Snow.Weather.Kind}, midday"); }
                if (pass == 1) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); float t = Time.time; while (Time.time - t < 6f) { Keep(); yield return null; } }
                L5Say($"--- {tag}: the clock {O.Clock.Face} ---");
                if (pass == 0) { var c = Cam().transform; Shot($"1_wake_view_{tag}", c.position, c.position + c.forward * 10f, "the play camera as it stands when he wakes in the Nose"); }
                else { var pl = T.Player.transform; var c = Cam().transform; Shot($"1_wake_view_{tag}", c.position, c.position + c.forward * 10f, $"the play camera as it stands, he has not moved from his wake place (he stands at {pl.position.x:0.0}, {pl.position.z:0.0})"); }
                yield return null;
                {   // the site from 35 m: looking at the wake hull across the slide line, then along it from behind
                    var w = L.WakePut; var tgt = P3(w.Centre, 1.5f); var across = new Vector2(L.Slide.y, -L.Slide.x);
                    var cam = SiteCam(tgt, 35f, P3(w.Centre + across * 10f, 0f), 1.7f); Shot($"2_site_35m_across_{tag}", cam, tgt, $"the site from {Flat(cam - tgt).magnitude:0} m, eye height 1.7 m, looking at the Nose across the slide line{(stClear ? "" : " (no clear line found: something stands between)")}"); yield return null;
                    cam = SiteCam(tgt, 38f, P3(w.Centre + L.Slide * 10f, 0f), 1.7f); Shot($"2_site_38m_along_{tag}", cam, tgt, $"the site from {Flat(cam - tgt).magnitude:0} m behind the Nose, eye height 1.7 m, looking down the slide line{(stClear ? "" : " (no clear line found)")}"); yield return null;
                }
                if (L.Shelf != null)
                {
                    var mid = (L.Shelf.A + L.Shelf.B) * 0.5f; var tgt = P3(mid, 0.3f); var cam = StCam(tgt, 9f, P3(L.WakePut.Centre, 0f), 1.7f);
                    Shot($"3_shelf_{tag}", cam, tgt, $"the shelf by the Nose's open edge from {Flat(cam - tgt).magnitude:0} m, eye height 1.7 m; it was cut because the land there leans {L.ShelfLandDeg:0.0} degrees"); yield return null;
                    cam = StCam(tgt, 7f, P3(mid + (mid - L.WakePut.Centre).normalized * 5f, 0f), 1.7f); Shot($"3_shelf_from_hull_{tag}", cam, tgt, "the shelf seen from the Nose's side, eye height 1.7 m"); yield return null;
                }
                {   // the Nose's front bank: from ahead and to each side of the slide line
                    var w = L.WakePut; var front = w.At + w.Fwd * w.F.AlongHi; var tgt = P3(front, 0.8f); var sideV = new Vector2(w.Fwd.y, -w.Fwd.x);
                    var cam = StCam(tgt, 12f, P3(front - w.Fwd * 6f - sideV * 8f, 0f), 1.7f); Shot($"4_nose_front_bank_a_{tag}", cam, tgt, $"the Nose's front and the bank ahead of it from {Flat(cam - tgt).magnitude:0} m, eye height 1.7 m"); yield return null;
                    cam = StCam(tgt, 12f, P3(front - w.Fwd * 6f + sideV * 8f, 0f), 1.7f); Shot($"4_nose_front_bank_b_{tag}", cam, tgt, "the same from the other side"); yield return null;
                }
                Vector3 wasAt = T.Player.transform.position; float wasYaw = T.Player.transform.eulerAngles.y;
                foreach (var p in L.Puts)
                {
                    if (p.Side == null) continue; if ((p.Centre - L.Stand).magnitude > 80f) yield return GoNear(p); string key = p.Name.Substring(p.Name.IndexOf('_') + 1);
                    var tgt = P3(p.Centre, 1.5f); var cam = StCam(tgt, 25f, P3(p.OpenAt - p.OpenOut * 6f, 0f), 1.7f); Shot($"5_side_{key}_outside_{tag}", cam, tgt, $"{key} on its side from {Flat(cam - tgt).magnitude:0} m, eye height 1.7 m, toward its open end"); yield return null;
                    var mouth = P3(p.OpenAt + p.OpenOut * 3f, 1.6f); Shot($"5_side_{key}_mouth_{tag}", mouth, P3(p.OpenAt - p.OpenOut * 4f, 1.4f), $"{key} on its side: standing 3 m out from its open end, eye height 1.6 m, looking in"); yield return null;
                    var inAt = p.OpenAt - p.OpenOut * 1.5f; float fl = Mathf.Max(r.GroundY(inAt.x, inAt.y), r.StandY(inAt.x, inAt.y)); var inside = new Vector3(inAt.x, fl + 1.5f, inAt.y);
                    Shot($"5_side_{key}_inside_{tag}", inside, P3(p.OpenAt - p.OpenOut * 9f, 1.5f), $"{key} on its side: 1.5 m inside its open end, 1.5 m over what he stands on there ({fl - r.GroundY(inAt.x, inAt.y):0.00} m over the ground), looking along it"); yield return null;
                    Shot($"5_side_{key}_inside_out_{tag}", inside - new Vector3(p.OpenOut.x, 0f, p.OpenOut.y) * 3f, P3(p.OpenAt + p.OpenOut * 8f, 1.2f), $"{key} on its side: from 4.5 m inside, looking out of its open end"); yield return null;
                }
                foreach (var p in L.Puts)
                {   // one upright free hull too, so the upright ones are seen on their beds
                    if (p.Side != null || p.Wake || !p.WalkIn) continue; if ((p.Centre - L.Stand).magnitude > 80f) yield return GoNear(p); string key = p.Name.Substring(p.Name.IndexOf('_') + 1);
                    var tgt = P3(p.Centre, 1.5f); var cam = StCam(tgt, 18f, P3(L.WakePut.Centre, 0f), 1.7f); Shot($"6_upright_{key}_{tag}", cam, tgt, $"{key} upright on its bed from {Flat(cam - tgt).magnitude:0} m, eye height 1.7 m"); yield return null;
                }
                if (Flat(T.Player.transform.position - wasAt).magnitude > 1f) { O.Move.Place(wasAt, wasYaw); float t = Time.time; while (Time.time - t < 4f) { Keep(); yield return null; } }
            }
            { var gd = T.Ground; int tn = 0, open = 0; double sn = 0, pk = 0; float snMax = 0f; for (int j = 0; j < gd.Nz; j++) for (int i = 0; i < gd.Nx; i++) if (gd.KindAt(i, j) == GE.Survival.Core.GroundKind.TornEarth) { tn++; var wp = new Vector2(gd.Origin.x + i * gd.Cell, gd.Origin.y + j * gd.Cell); bool und = false; foreach (var p in L.Puts) if (p.Inside(wp, 0f)) { und = true; break; } if (und) continue; open++; float s1 = gd.SnowAt(i, j); sn += s1; pk += gd.PackedAt(i, j); snMax = Mathf.Max(snMax, s1); } L5Say($"  at the end: {tn} points of torn earth, {open} of them not under a piece; on those the snow is {(open > 0 ? sn / open * 100.0 : 0):0.0} cm on average, {snMax * 100f:0.0} cm at most, packed {(open > 0 ? pk / open * 100.0 : 0):0.0} cm; a ground point is {gd.Cell:0.00} m"); }
            L5Say($"RESULT layer 5 stills seed {T.Seed}: taken"); Done(0);
        }
    }
}
