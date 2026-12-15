using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // TERRAIN-1b gate (windowed, no -quit): -executeMethod GE.Survival.Terrain.EditorTools.Terrain1bGate.RunAndQuit
    // The ground window on (in memory). A straight glide at vehicle speed (15 m/s) 3 km out from the start and back:
    //   every frame: the player is where it was put (no jump at a shift; the ground under it the same land)
    //   at each shift: the drawn ground (the collider) is still under the player
    //   on the way out: a hole dug and snow heaped every 250 m; on the way back: each still there
    //   frames: none over 50 ms (the shift's own cost logged apart)
    public static class Terrain1bGate
    {
        const float Speed = 15f, Out = 3000f, MarkEvery = 250f;
        static IEnumerator run; static int errors, fails; static string firstError = ""; static readonly List<string> lines = new List<string>();
        static void Log(string s) { lines.Add(s); Debug.Log("TERRAIN1BGATE " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        // -t1bsnow: the snow rig (Survival_One's snow settings: drift window, valley drift, snowfall, its wall and fire) runs on the
        // moving window too; the heaps are then not checked exactly (snow falls and drifts on them), the holes are
        static bool WithSnow => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-t1bsnow") >= 0;
        const string SnowSettingsPath = "Assets/_Survival/One/Settings/OneSnowSettings.asset";
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1b"));

        public static void RunAndQuit()
        {
            errors = 0; fails = 0; lines.Clear();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1Tools.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; t.streamWindow = true; // in memory only
            run = Gate(); EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Step()
        {
            bool more;
            try { more = run.MoveNext(); } catch (System.Exception e) { Debug.LogException(e); more = false; fails++; }
            if (more) return;
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath).streamWindow = false;
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1);
        }

        // the bare ground (with its dig edits) at the nearest point: what a shift must never move (the packed snow is the feet's)
        static float Firm(GroundData g, Vector3 local) { g.Nearest(local.x, local.z, out int i, out int j); return g.GroundAt(i, j); }
        struct Mark { public Vector2 World; public float Dug, Heaped; public int HeapDi; }
        // the dig and its heap both inside the window, 2 points clear of its edge (a mark on the edge read its heap as 0)
        static bool InWin(GroundData g, Mark m)
        {
            float e = 2f * g.Cell, hx = m.World.x + m.HeapDi * g.Cell;
            bool In(float x, float z) => x >= g.Origin.x + e && z >= g.Origin.y + e && x <= g.Origin.x + g.SizeX - e && z <= g.Origin.y + g.SizeZ - e;
            return In(m.World.x, m.World.y) && In(hx, m.World.y);
        }

        static IEnumerator Gate()
        {
            double t0 = EditorApplication.timeSinceStartup;
            while (Object.FindAnyObjectByType<TerrainOne>() is var one && (one == null || !one.Ready))
            {
                if (EditorApplication.timeSinceStartup - t0 > 120) { Check("the scene got ready", false); yield break; }
                yield return null;
            }
            var root = Object.FindAnyObjectByType<TerrainOne>();
            root.GetComponent<WalkerInput>().enabled = false;
            Directory.CreateDirectory(Stills);
            Check("the ground is a window", root.Window != null);
            if (root.Window == null) yield break;
            var w = root.Window; var g = root.Ground; var p = root.Player;
            SnowRig rig = null; Vector2 wallWorld = Vector2.zero;
            if (WithSnow)
            {
                rig = root.gameObject.AddComponent<SnowRig>(); rig.Setup(AssetDatabase.LoadAssetAtPath<SnowTestSettings>(SnowSettingsPath), root); rig.InputOn = false;
                for (int f = 0; f < 30; f++) yield return null;
                rig.TimeScale = 60f; rig.SetWeatherNow(WeatherKind.Snowfall); // a real depth falls and drifts over the trip (in memory)
                Check("the snow rig runs on the terrain's ground", rig.Field != null && ReferenceEquals(rig.Field.Data, g));
                if (rig.WallCollider) { var wp = root.WorldPos(rig.WallCollider.transform.position); wallWorld = new Vector2(wp.x, wp.z); }
            }
            Log($"window {g.Nx}x{g.Nz} points ({g.SizeX + g.Cell:0} m), page {w.Page} points, trigger {w.Trigger} m; first fill {w.LastGenerateMs:0} ms");

            var dir2 = root.Gen.Axis.normalized; var dir = new Vector3(dir2.x, 0f, dir2.y); float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            var marks = new List<Mark>(); float nextMark = 100f;
            float worst = 0f, worstAt = 0f; int frames = 0, slow = 0, jumps = 0, offGround = 0, shiftsSeen = 0; float worstJump = 0f, worstJumpCalm = 0f, worstFirm = 0f, worstGap = 0f, worstGapCalm = 0f, worstShiftFrame = 0f, worstKeep = 0f, worstMove = 0f, worstFill = 0f, worstWorld = 0f, worstSync = 0f, sumShiftMs = 0f, sumSync = 0f, sumKeep = 0f, sumMove = 0f, sumFill = 0f, sumAhead = 0f, worstAfter = 0f, worstCalm = 0f; int sinceShift = 99;
            for (int leg = 0; leg < 2; leg++)
            {
                float s = leg == 0 ? 0f : Out, end = leg == 0 ? Out : 0f, sign = leg == 0 ? 1f : -1f;
                for (int f = 0; f < 8; f++) yield return null; // settle (and the turn round)
                while (sign * (end - s) > 0f)
                {
                    float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                    s = sign > 0f ? Mathf.Min(end, s + Speed * dt) : Mathf.Max(end, s - Speed * dt);
                    var world = new Vector2(dir.x * s, dir.z * s);
                    var off = Vector2.zero; var local = new Vector3(world.x - off.x, 0f, world.y - off.y);
                    float hBefore = g.SurfaceHeight(local.x, local.z), fBefore = Firm(g, local); int shiftsBefore = w.Shifts;
                    p.Place(local, sign > 0f ? yaw : yaw + 180f); root.Camera.Yaw = sign > 0f ? yaw : yaw + 180f;
                    // the way out: dig and heap every MarkEvery m (on grid points, so the check reads them exactly)
                    if (leg == 0 && s >= nextMark)
                    {
                        nextMark += MarkEvery;
                        g.Nearest(local.x + 3f, local.z, out int i, out int j);
                        for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) g.ChangeGround(i + di, j + dj, -0.6f);
                        var ptWorld = new Vector2(g.Origin.x + i * g.Cell + off.x, g.Origin.y + j * g.Cell + off.y);
                        // BIOME-1: open water keeps no snow: the heap goes on the dry side
                        int hd = g.WaterPoint(g.Index(i - 8, j)) ? 8 : -8;
                        g.AddSnow(i + hd, j, 0.25f);
                        marks.Add(new Mark { World = ptWorld, Dug = -0.6f, Heaped = 0.25f, HeapDi = hd });
                    }
                    yield return null; // a frame: the window may shift here
                    frames++;
                    float fdt = Time.unscaledDeltaTime; sinceShift++;
                    if (frames > 3) { if (sinceShift <= 3) worstAfter = Mathf.Max(worstAfter, fdt); else worstCalm = Mathf.Max(worstCalm, fdt); } if (frames > 3 && fdt > worst) { worst = fdt; worstAt = s; } if (frames > 3 && fdt > 0.05f) slow++;
                    // the player is still over the same world point, and the ground there is the same land
                    var pw = root.WorldPos(p.transform.position); float gap = (new Vector2(pw.x, pw.z) - world).magnitude;
                    bool shifted = w.Shifts != shiftsBefore;
                    if (shifted) worstGap = Mathf.Max(worstGap, gap); else worstGapCalm = Mathf.Max(worstGapCalm, gap);
                    var off2 = Vector2.zero; var local2 = new Vector3(world.x - off2.x, 0f, world.y - off2.y);
                    float jump = Mathf.Abs(g.SurfaceHeight(local2.x, local2.z) - hBefore), firmJump = Mathf.Abs(Firm(g, local2) - fBefore);
                    if (w.Shifts == shiftsBefore) worstJumpCalm = Mathf.Max(worstJumpCalm, jump);
                    if (w.Shifts != shiftsBefore)
                    {
                        shiftsSeen++; worstJump = Mathf.Max(worstJump, jump); worstFirm = Mathf.Max(worstFirm, firmJump);
                        worstShiftFrame = Mathf.Max(worstShiftFrame, fdt); worstKeep = Mathf.Max(worstKeep, w.LastKeepMs); worstMove = Mathf.Max(worstMove, w.LastMoveMs);
                        worstFill = Mathf.Max(worstFill, w.LastFillMs); worstWorld = Mathf.Max(worstWorld, root.LastShiftWorldMs);
                        worstSync = Mathf.Max(worstSync, root.LastShiftSyncMs); sumSync += root.LastShiftSyncMs; sumShiftMs += w.LastShiftMs + root.LastShiftWorldMs;
                        sinceShift = 0; sumAhead += w.LastAheadMs;
                        sumKeep += w.LastKeepMs; sumMove += w.LastMoveMs; sumFill += w.LastFillMs;
                        // the walker moves a little each frame on its own (falls, slides): a shift may add nothing to that
                        // the firm ground must not move at all; the snow surface may change at a shift only as much as it does on calm
                        // frames (snow falls and drifts every frame on its own)
                        if (firmJump > 1e-4f || jump > Mathf.Max(0.001f, worstJumpCalm) + 0.001f || gap > worstGapCalm + 0.01f) jumps++;
                        // the drawn ground under the player (its collider) moved with the land (the player's own capsule skipped)
                        bool found = false; var hits = Physics.RaycastAll(new Vector3(local2.x, g.SurfaceHeight(local2.x, local2.z) + 60f, local2.z), Vector3.down, 200f);
                        foreach (var hit in hits)
                            if (hit.collider is MeshCollider && Mathf.Abs(hit.point.y - g.SurfaceHeight(local2.x, local2.z)) < 0.2f) found = true;
                        if (!found && offGround < 4)
                        {
                            var sb = new System.Text.StringBuilder($"off ground at shift {w.Shifts}: player {local2:F1}, ground {g.SurfaceHeight(local2.x, local2.z):0.00}; hits:");
                            foreach (var hit in hits) sb.Append($" {hit.collider.name} ({hit.collider.GetType().Name}) y {hit.point.y:0.00};");
                            g.Nearest(local2.x, local2.z, out int pi, out int pj); int ch = (pj / root.Chunks.CellsPerChunk) * root.Chunks.ChunksX + pi / root.Chunks.CellsPerChunk;
                            sb.Append($" chunk {ch} drawn {root.Chunks.Drawn(pi / root.Chunks.CellsPerChunk, pj / root.Chunks.CellsPerChunk)}");
                            Log(sb.ToString());
                        }
                        if (!found) offGround++;
                    }
                    if (leg == 0 && Mathf.Abs(s - 1500f) < Speed * 0.05f) Still(root, "01_out_1500m");
                    if (leg == 0 && Mathf.Abs(s - Out) < 0.01f) Still(root, "02_out_3000m");
                }
            }
            Log($"shift parts, worst ms: keep pages {worstKeep:0.0}, move data + listeners {worstMove:0.0}, fill pages {worstFill:0.0}, world {worstWorld:0.0} (physics sync {worstSync:0.0}); mean ms: whole shift {sumShiftMs / Mathf.Max(1, shiftsSeen):0.0}, keep {sumKeep / Mathf.Max(1, shiftsSeen):0.0}, move {sumMove / Mathf.Max(1, shiftsSeen):0.0}, fill {sumFill / Mathf.Max(1, shiftsSeen):0.0}, sync {sumSync / Mathf.Max(1, shiftsSeen):0.0}, queue ahead {sumAhead / Mathf.Max(1, shiftsSeen):0.0}; worst frame within 3 after a shift {1000f * worstAfter:0} ms, worst other frame {1000f * worstCalm:0} ms; worst shift frame {1000f * worstShiftFrame:0} ms");
            Log($"glide: {frames} frames, worst {1000f * worst:0} ms (at {worstAt:0} m), over 50 ms {slow}; shifts {w.Shifts} (seen {shiftsSeen}), worst shift {w.WorstShiftMs:0} ms, last generate {w.LastGenerateMs:0} ms; kept pages {w.KeptPages}; pages made ahead {w.PagesFromAhead}, made late {w.PagesMadeLate}");
            Check($"no frame over 50 ms on the glide ({slow}; worst {1000f * worst:0} ms)", slow == 0);
            // each shift moves at least Trigger m (in pages): out and back needs at least 2 * Out / (Trigger + a page) of them
            int least = (int)(2f * Out / (w.Trigger + w.Page * g.Cell)) - 2;
            Check($"the window shifted on the way ({w.Shifts}, at least {least})", w.Shifts >= least);
            Check($"no jump at a shift (bare ground {worstFirm * 1000f:0.00} mm; surface {worstJump * 1000f:0.0} mm vs {worstJumpCalm * 1000f:0.0} mm on calm frames, worst place error at a shift {worstGap * 100f:0.0} cm vs {worstGapCalm * 100f:0.0} cm on calm frames; {jumps} shifts off)", jumps == 0);
            Check($"the drawn ground is under the player after every shift ({offGround} off)", offGround == 0);
            // back at the start: every mark still there
            int ok = 0;
            foreach (var m in marks)
            {
                var off = Vector2.zero; float lx = m.World.x - off.x, lz = m.World.y - off.y;
                // its heap is 8 points to the side: both must be inside the window (a mark at the edge had its heap outside: read as 0)
                if (!InWin(g, m)) { Log($"mark at {m.World} is out of the window now"); continue; }
                g.Nearest(lx, lz, out int i, out int j);
                float dug = g.EditAt(i, j).Ground, heap = g.SnowAt(i + m.HeapDi, j);
                bool good = Mathf.Abs(dug - m.Dug) < 1e-4f && (rig != null || Mathf.Abs(heap - m.Heaped) < 1e-4f);
                if (good) ok++; else
                {
                    Log($"mark at {m.World:F1}: dug {dug:0.000} (want {m.Dug}), snow {heap:0.000} (want {m.Heaped})");
                    var sb = new System.Text.StringBuilder(); for (int d = -12; d <= 12; d += 2) sb.Append($" {d}:{g.SnowAt(i + d, j):0.00}/{(g.WaterPoint(g.Index(i + d, j)) ? "w" : "-")}");
                    Log($"  diag: i {i} j {j} of {g.Nx}x{g.Nz}, origin {g.Origin}, cell {g.Cell}; snow along x:{sb}; pressed {g.PressedAt(i + m.HeapDi, j):0.000}");
                }
            }
            // the marks far out are outside the window now: walk is over; read them through a second trip is not needed, the
            // window kept them: count the near ones here and the kept pages above
            int near = 0; foreach (var m in marks) if (InWin(g, m)) near++;
            Check($"the holes and heaps near the start are still there ({ok} of {near} in the window; {marks.Count} made)", ok == near && near > 0);
            if (rig != null) SnowChecks(root, rig, wallWorld);
            // out again to the far marks: each kept page comes back
            var it = Revisit(root, marks, dir, yaw, rig); while (it.MoveNext()) yield return it.Current;
        }

        // the snow followed every shift: the field heard each one, the wall stayed on its land, and the snow on gentle ground is
        // even page to page (no bare page where the catch-up missed, no doubled page)
        static void SnowChecks(TerrainOne root, SnowRig rig, Vector2 wallWorld)
        {
            var w = root.Window; var g = root.Ground; var f = rig.Field;
            Check($"the snow field took every shift ({f.ShiftsTaken} of {w.Shifts}; the rig {rig.WorldShifts}; the valley drift {(rig.Coarse != null ? rig.Coarse.ShiftsTaken.ToString() : "off")})",
                f.ShiftsTaken == w.Shifts && rig.WorldShifts == w.Shifts && (rig.Coarse == null || rig.Coarse.ShiftsTaken == w.Shifts));
            if (rig.Coarse != null) Log($"valley drift: passes {rig.Coarse.Passes}, dropped {rig.Coarse.Dropped}, cells refreshed {rig.Coarse.CellsRefreshed}, worst frame {rig.Coarse.WorstFrameMs:0.0} ms");
            if (rig.WallCollider)
            {
                var wp = root.WorldPos(rig.WallCollider.transform.position);
                Check($"the test wall stayed on its land ({(new Vector2(wp.x, wp.z) - wallWorld).magnitude * 100f:0.0} cm off)", (new Vector2(wp.x, wp.z) - wallWorld).magnitude < 0.01f);
            }
            for (int k = 0; k < 400; k++) f.CatchUpSome(100000, 0f); // bring every cell up to date, then compare pages
            float lo = float.MaxValue, hi = 0f, sum = 0f; int pages = 0;
            for (int pj = 0; pj < w.Pages; pj++) for (int pi = 0; pi < w.Pages; pi++)
            {
                float d = 0f; int flat = 0;
                for (int j = pj * w.Page; j < (pj + 1) * w.Page; j += 2) for (int i = pi * w.Page; i < (pi + 1) * w.Page; i += 2)
                {
                    float x = g.Origin.x + i * g.Cell, z = g.Origin.y + j * g.Cell;
                    if (g.Slope(x, z) > 8f || f.WallAt(g.Index(i, j))) continue;
                    d += g.SnowAt(i, j); flat++;
                }
                if (flat < w.Page * w.Page / 16) continue;
                d /= flat; lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d); sum += d; pages++;
            }
            float mean = pages > 0 ? sum / pages : 0f;
            Log($"snow: fallen {f.Fallen * 100f:0.0} cm; gentle pages {pages}: mean depth {mean * 100f:0.0} cm, lowest {lo * 100f:0.0}, highest {hi * 100f:0.0}");
            Check($"snow is even page to page after the trip (lowest {lo * 100f:0.0} cm, highest {hi * 100f:0.0} cm, mean {mean * 100f:0.0} cm)",
                pages > 0 && (mean < 0.01f || (lo > 0.5f * mean && hi < 2f * mean)));
        }

        // glide out once more (fast, 60 m/s: generation is checked above) and read every mark as the window reaches it
        static IEnumerator Revisit(TerrainOne root, List<Mark> marks, Vector3 dir, float yaw, SnowRig rig)
        {
            var w = root.Window; var g = root.Ground; var p = root.Player; int ok = 0, read = 0; var done = new HashSet<int>();
            for (float s = 0f; s <= Out + 1f; s += 60f * 0.02f)
            {
                var world = new Vector2(dir.x * s, dir.z * s); var off = Vector2.zero;
                p.Place(new Vector3(world.x - off.x, 0f, world.y - off.y), yaw);
                yield return null;
                off = Vector2.zero;
                for (int k = 0; k < marks.Count; k++)
                {
                    if (done.Contains(k)) continue; var m = marks[k];
                    float lx = m.World.x - off.x, lz = m.World.y - off.y;
                    if ((new Vector2(lx, lz) - new Vector2(p.transform.position.x, p.transform.position.z)).magnitude > 40f) continue;
                    g.Nearest(lx, lz, out int i, out int j); done.Add(k); read++;
                    float dug = g.EditAt(i, j).Ground, heap = g.SnowAt(i + m.HeapDi, j);
                    if (Mathf.Abs(dug - m.Dug) < 1e-4f && (rig != null || Mathf.Abs(heap - m.Heaped) < 1e-4f)) ok++;
                    else Log($"revisit mark {k} at {m.World:F1}: dug {dug:0.000} (want {m.Dug}), snow {heap:0.000} (want {m.Heaped})");
                }
            }
            Check($"every hole and heap is there on the way back out ({ok} of {marks.Count}, read {read})", ok == marks.Count && read == marks.Count);
        }

        static void Still(TerrainOne root, string name)
        {
            var cam = root.Camera.Cam; var rt = new RenderTexture(1280, 720, 24); var was = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(Stills, name + ".png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt);
        }
    }
}
