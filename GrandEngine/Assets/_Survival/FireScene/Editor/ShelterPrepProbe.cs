using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // SHELTER-PREP 1 (Lead 12-12): is the drift grid fine enough for a 2.5 m lean-to? A 2.5 m x 1.2 m lean-to (open side downwind) stands
    // in a 10-minute blizzard as the drift's own obstacle, two ways: a solid block 1.2 m high (the roof's top, nothing under it, the most
    // shelter it can give) and a ramp (three strips 0.4 / 0.8 / 1.2 m high rising to the open side, the roof's real slope). A campfire
    // burns 0.5, 1 or 1.5 m out from the opening (one lean-to each), one more in the open. Logged: the grid's cell sizes, the snow profile
    // downwind of each layout every 2.5 min, each fire alight or out and its snow, the drift shelter at the fire.
    // Batch: -executeMethod GE.Survival.FireScene.EditorTools.ShelterPrepProbe.Run (writes ../reports/playtest/2026-12-12_shelter_prep/log.txt)
    public static class ShelterPrepProbe
    {
        static IEnumerator job; static readonly List<string> lines = new List<string>();
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-12_shelter_prep/";
        static void Log(string s) { lines.Add(s); Debug.Log("SHELTER " + s); System.IO.Directory.CreateDirectory(Dir); System.IO.File.WriteAllLines(Dir + "log.txt", lines); }
        [MenuItem("Survival/SHELTER prep: lean-to in the drift grid (batch, ~5 min)")]
        public static void Run()
        {
            EditorSceneManager.OpenScene(WoodFireSceneTools.ScenePath); lines.Clear();
            job = Go(); EditorApplication.update += Tick; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            bool more; try { more = job.MoveNext(); } catch (System.Exception e) { Log("exception " + e); more = false; }
            if (!more) { EditorApplication.update -= Tick; Time.captureDeltaTime = 0f; if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.isPlaying = false; }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static Vector2 Xz(Vector3 v) => new Vector2(v.x, v.z);
        class Site { public string Name; public Vector3 At; public List<WoodPiece> Mine; public float OutS = -1f; }

        static IEnumerator Go()
        {
            float give = Time.realtimeSinceStartup + 120f; OneRig o = null; WoodFireRig r = null;
            while (Time.realtimeSinceStartup < give) { o = Object.FindAnyObjectByType<OneRig>(); r = Object.FindAnyObjectByType<WoodFireRig>(); if (o && o.Ready && r && r.Ready) break; yield return null; }
            if (!o || !r) { Log("scene not ready"); yield break; }
            var snow = o.Snow; var f = snow.Field; Time.captureDeltaTime = 1f / 30f;
            r.Setup(); yield return Frames(10); // (the rig's setup sets calm weather: the blizzard comes after it)
            snow.SetWeatherNow(WeatherKind.Blizzard); yield return Frames(3); Wind(snow, 15f); yield return Frames(3);
            var to = snow.WindToward; var cross = new Vector3(to.y, 0f, -to.x); var t3 = new Vector3(to.x, 0f, to.y); var camp = r.CampAt;
            Vector3 At(float c, float d) { var q = camp + cross * c + t3 * d; q.y = f.Data.SurfaceHeight(q.x, q.z); return q; }
            Log($"ground point {f.Data.Cell:0.00} m, {f.K} points a drift cell side, drift cell {f.Drift.Cell:0.00} m, window {f.Drift.Nx} x {f.Drift.Nz} cells (radius {f.WindowRadius:0} m)");
            Log($"blizzard: wind {snow.Weather.WindMs:0} m/s, snowfall {r.FallCmH:0} cm/h toward {snow.WindDeg:0} deg, snow clock x{snow.TimeScale:0}, burn clock x{r.Fire.burnSpeed:0}");
            // sites across the wind, 8 m apart round the camp; each on ground levelled 26 m upwind (as the snow gate)
            float[] cs = { -24f, -16f, -8f, 8f, 16f, 24f, 32f }; float[] outM = { 0.5f, 1f, 1.5f };
            var sites = new List<Site>(); var backs = new List<(string, Vector3)>();
            r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
            int k = 0;
            foreach (bool ramp in new[] { false, true })
                for (int m = 0; m < 3; m++, k++)
                {
                    var b = At(cs[k], 0f); Level(f.Data, b, cross, t3); b = At(cs[k], 0f);
                    float g = f.Data.SurfaceHeight(b.x, b.z) - f.DepthAt(b.x, b.z);
                    // the lean-to's back edge at b (upwind), 1.2 m deep along the wind, its open side at b + 1.2 m downwind
                    if (!ramp) f.SetWall(b + t3 * 0.6f, snow.WindDeg, 2.5f, 1.2f, g + 1.2f);
                    else for (int s = 0; s < 3; s++) f.SetWall(b + t3 * (0.2f + 0.4f * s), snow.WindDeg, 2.5f, 0.4f, g + 0.4f * (s + 1));
                    string name = $"{(ramp ? "ramp" : "block")}_out{outM[m] * 10f:00}";
                    sites.Add(new Site { Name = name, At = At(cs[k], 1.2f + outM[m]) }); if (m == 1) backs.Add((ramp ? "ramp" : "block", b));
                    f.Data.Nearest(b.x, b.z, out int bi, out int bj); bi /= f.K; bj /= f.K;
                    Log($"{name}: back edge in the window {f.InWindow(bi, bj)}");
                }
            { var b = At(cs[6], 0f); Level(f.Data, b, cross, t3); sites.Add(new Site { Name = "open", At = At(cs[6], 1.2f + 1f) }); backs.Add(("open", At(cs[6], 0f))); }
            foreach (var s in sites) { ResetSnow(f, s.At, 1.6f, 0.15f); s.At.y = f.Data.SurfaceHeight(s.At.x, s.At.z); s.Mine = BuildFire(r, s.At); }
            float t0 = r.SceneS; int shot = 0; Time.captureDeltaTime = 0.2f;
            Profile(f, backs, t3, "0 min");
            while (r.SceneS - t0 < 600f)
            {
                yield return Frames(25);
                foreach (var s in sites) if (s.OutS < 0f && !HotOf(s.Mine, r)) s.OutS = r.SceneS - t0;
                if (r.SceneS - t0 >= 150f * (shot + 1)) { shot++; Profile(f, backs, t3, $"{shot * 2.5f:0.0} min"); Log($"  wind {snow.Weather.WindMs:0.0} m/s, snowfall {r.FallCmH:0} cm/h, {snow.Weather.Kind}"); }
            }
            Time.captureDeltaTime = 1f / 30f;
            foreach (var s in sites)
            {
                float kw = 0f; foreach (var p in s.Mine) if (r.W.Pieces.Contains(p)) foreach (var g in p.S) kw += g.Kw;
                Log($"{s.Name}: {(s.OutS < 0f ? $"ALIGHT at 10 min, {kw:0.0} kW" : $"out after {s.OutS / 60f:0.0} min")} | {SnowOn(f, r, s.Mine, s.At)} | drift shelter at the fire {new GridWoodSnow(f).ShelterAt(Xz(s.At)):0.00}, wind at the fire {r.WindMs * (1f - new GridWoodSnow(f).ShelterAt(Xz(s.At))):0.0} m/s");
            }
        }
        // snow depth (cm) along the wind from 1 m upwind of the back edge to 5 m downwind, every 0.25 m, and the drift shelter
        static void Profile(SnowField f, List<(string, Vector3)> backs, Vector3 t3, string when)
        {
            foreach (var (name, b) in backs)
            {
                var sb = new System.Text.StringBuilder($"profile {when} {name,-5} snow cm from the back edge (-1 .. +5 m, 0.25 m):");
                for (float d = -1f; d <= 5.01f; d += 0.25f) { var q = b + t3 * d; sb.Append(' ').Append((f.DepthAt(q.x, q.z) * 100f).ToString("0")); }
                var sh = new System.Text.StringBuilder(" | shelter at +1.7/2.2/2.7/3.2/4.2 m:"); var ws = new GridWoodSnow(f);
                foreach (float d in new[] { 1.7f, 2.2f, 2.7f, 3.2f, 4.2f }) sh.Append(' ').Append(ws.ShelterAt(Xz(b + t3 * d)).ToString("0.00"));
                Log(sb.ToString() + sh);
            }
        }
        static void Wind(SnowRig s, float ms) { s.Weather.WindAdd = 0f; float baseMs = s.Weather.WindMs; s.Weather.WindAdd = ms - baseMs; }
        // copies of the snow gate's helpers (WoodFireGate is shared: not touched)
        static void Level(GroundData d, Vector3 at, Vector3 cross, Vector3 t3)
        {
            d.Nearest(at.x, at.z, out int ci, out int cj); float h = d.GroundAt(ci, cj);
            float r = 27f; d.Nearest(at.x - r, at.z - r, out int i0, out int j0); d.Nearest(at.x + r, at.z + r, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var q = d.PointAt(i, j) - at; float a = Vector3.Dot(q, t3), c = Vector3.Dot(q, cross);
                if (a < -26f || a > 6f || Mathf.Abs(c) > 4f) continue;
                float dh = h - d.GroundAt(i, j); if (Mathf.Abs(dh) > 1e-4f) d.ChangeGround(i, j, dh);
            }
        }
        static void ResetSnow(SnowField f, Vector3 at, float rad, float depth)
        {
            var d = f.Data; d.Nearest(at.x - rad, at.z - rad, out int i0, out int j0); d.Nearest(at.x + rad, at.z + rad, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { var p = d.PointAt(i, j); if (Vector2.Distance(Xz(p), Xz(at)) <= rad && !f.WallAt(d.Index(i, j))) d.SetSnow(i, j, depth, 0f); }
            d.MarkSnowChanged(i0, j0, i1, j1);
        }
        static List<WoodPiece> BuildFire(WoodFireRig r, Vector3 at)
        {
            var list = new List<WoodPiece>(); at.y = r.RestY(at, at, 0f, null);
            void Put(string k, float yaw, Vector3 off) { float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == k) len = x.len; var p = r.W.Make(k, 0.1f, at, at + Vector3.forward * len); r.W.Pieces.Add(p); r.PlaceAt(p, at + off, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward); list.Add(p); }
            Put("log", 0f, new Vector3(-0.09f, 0f, 0f)); Put("log", 0f, new Vector3(0.09f, 0f, 0f)); Put("branch", 90f, Vector3.zero); Put("stick", 45f, Vector3.zero); Put("stick", 135f, Vector3.zero);
            foreach (var p in list) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.Heat = 1f; s.Charred = true; s.S = SegState.Burning; p.S[i] = s; }
            return list;
        }
        static bool HotOf(List<WoodPiece> ps, WoodFireRig r) { foreach (var p in ps) { if (!r.W.Pieces.Contains(p)) continue; foreach (var s in p.S) if (s.S == SegState.Burning || (s.S == SegState.Ember && s.Heat >= 0.3f)) return true; } return false; }
        static string SnowOn(SnowField f, WoodFireRig r, List<WoodPiece> ps, Vector3 at)
        {
            var d = f.Data; float over = 0f, cover = 0f; int n = 0, b = 0;
            foreach (var p in ps) { if (!r.W.Pieces.Contains(p)) continue; for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S == SegState.Ash) continue; n++; over += Mathf.Max(0f, d.SurfaceHeight(s.At.x, s.At.z) - (s.At.y + WoodFire.SegR(p, i))); cover += s.Cover; if (s.Buried) b++; } }
            if (n == 0) return $"all ash, snow in the middle {f.DepthAt(at.x, at.z) * 100f:0} cm";
            return $"snow over the wood {over / n * 100f:0.0} cm, in the middle {f.DepthAt(at.x, at.z) * 100f:0} cm, covered {cover / n:P0}, buried {(float)b / n:P0}";
        }
    }
}
