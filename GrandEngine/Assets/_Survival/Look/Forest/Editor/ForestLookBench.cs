using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Look.Forest.EditorTools
{
    // FOREST-LOOK-1: the bench. A real start of the one world (seed 1, the land by its geography, the dead forest), the game's own weather and clock, and fixed cameras.
    //   -executeMethod GE.Survival.Look.Forest.EditorTools.ForestLookBench.RunAndQuit -flOut <folder> [-flMode scout|all] [-flCams <file>] [-flNums <file>] [-flBest a,b,c] [-flSeed n] [-flCost 0|1]
    // Needs land.biomes_by_land,1 in the -mySwitches file (the forest the director plays).
    // The cameras' file: one per line, "name x z overSnowM yawDeg pitchDeg fovDeg" (a b c d by day, e by the fire at night, f in the blizzard).
    // The numbers' file: "Name=value" for ForestLook's static numbers.
    // Forced by the bench, and said on every sheet: the clock is paused at midday or midnight, the weather is set by the game's own SetWeatherNow and given 60 s to come in,
    // he is kept in health and stands 2.5 m behind the camera, time stands still while one camera's pictures are taken (so the falling snow is the same in each).
    // Stills are taken the HDR way (the camera draws into the screen's HDR format, then is copied down), as StillShot on survival/smoke-colour-1 does.
    public static class ForestLookBench
    {
        struct Cam { public string Name; public float X, Z, Over, Yaw, Pitch, Fov; }
        static string dir, mode; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold; static readonly Dictionary<string, Cam> cams = new Dictionary<string, Cam>(); static string[] best;
        const int W = 1920, H = 1080;
        static readonly string[] Levers = { "airmist", "airglow", "airshafts", "airsnow", "airsky", "snowcap", "hoar", "wood", "sway", "lowfog", "tonesteps", "veil", "sparkle", "shade", "ridges", "fireshadow", "skylight", "grade" };
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static readonly string[] SnowLevers = { "s_form", "s_blue", "s_kinds", "s_contact", "s_tracks", "s_sparkle", "s_blown", "s_fire", "s_wells", "s_drifts", "s_relief" }; static string[] snowBest; static bool walking; static float walkYaw;

        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("FLB " + s); File.AppendAllText(Path.Combine(dir, "bench.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        static float F(string s) => float.Parse(s, Inv);

        // This worktree's Library was copied from another worktree; some of its imported assets did not load (the valley's settings came back null). Imports the game's folders anew.
        public static void Reimport()
        {
            const string v = "Assets/_Survival/Settings/ValleySettings.asset"; bool before = AssetDatabase.LoadAssetAtPath<Object>(v);
            AssetDatabase.ImportAsset(v, ImportAssetOptions.ForceUpdate); bool one = AssetDatabase.LoadAssetAtPath<Object>(v);
            if (!one) { AssetDatabase.ImportAsset("Assets/_Survival", ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive); AssetDatabase.ImportAsset("Assets/Settings", ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive); }
            int nulls = 0, all = 0; foreach (var g in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/_Survival", "Assets/Settings" })) { all++; if (!AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(g))) nulls++; }
            int bare = 0; foreach (var f in Directory.GetFiles("Assets/_Survival", "*.asset", SearchOption.AllDirectories)) if (!AssetDatabase.LoadMainAssetAtPath(f.Replace('\\', '/'))) { bare++; Debug.Log("FLB does not load: " + f); }
            Debug.Log($"FLB reimport: the valley settings loaded before {before}, after its own import {one}, now {(bool)AssetDatabase.LoadAssetAtPath<Object>(v)}; {nulls} of {all} found settings objects null; {bare} .asset files do not load");
        }
        public static void RunAndQuit()
        {
            dir = Path.GetFullPath(Arg("-flOut")); Directory.CreateDirectory(dir); File.Delete(Path.Combine(dir, "bench.txt")); File.Delete(Path.Combine(dir, "shots.csv")); File.Delete(Path.Combine(dir, "cost.csv"));
            mode = Arg("-flMode") ?? "scout"; best = (Arg("-flBest") ?? "airmist,airglow,airshafts,airsnow,airsky,lowfog,fireshadow,skylight,snowcap,wood,sway,shade").Split(',');
            snowBest = (Arg("-flSnowBest") ?? "s_form,s_blue,s_kinds,s_contact,s_tracks,s_sparkle,s_blown,s_fire,s_wells,s_drifts,s_relief").Split(',');
            string cf = Arg("-flCams"); if (cf != null) foreach (var line in File.ReadAllLines(cf)) { var q = line.Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries); if (q.Length < 7 || q[0].StartsWith("#")) continue; cams[q[0]] = new Cam { Name = q[0], X = F(q[1]), Z = F(q[2]), Over = F(q[3]), Yaw = F(q[4]), Pitch = F(q[5]), Fov = F(q[6]) }; }
            string nf = Arg("-flNums"); if (nf != null) foreach (var line in File.ReadAllLines(nf)) { var q = line.Split('='); if (q.Length != 2 || line.StartsWith("#")) continue; var f = typeof(ForestLook).GetField(q[0].Trim(), BindingFlags.Static | BindingFlags.Public); if (f == null) { Debug.LogError("FLB no number " + q[0]); continue; } if (f.FieldType == typeof(Color)) { var c = q[1].Split(','); f.SetValue(null, new Color(F(c[0]), F(c[1]), F(c[2]))); } else f.SetValue(null, F(q[1])); }
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-flSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"  assets: land {(land ? land.name : "NULL")}, valley settings {(AssetDatabase.LoadAssetAtPath<Object>("Assets/_Survival/Settings/ValleySettings.asset") ? "there" : "NULL")}, main objects at the land's path {AssetDatabase.LoadAllAssetsAtPath(LoopSceneTools.TerrainPath).Length}");
            Say($"=== FOREST-LOOK-1 bench, mode {mode}, seed {land.seed}, {cams.Count} cameras, {SystemInfo.graphicsDeviceName}, {SystemInfo.processorType} ===");
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; ForestLook.AllOff(); Time.timeScale = 1f; Time.captureFramerate = 0;
            var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); for (int k = 0; k < errors.Count && k < 12; k++) Say("  " + errors[k]); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 3000) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) { cold.Health = 100f; cold.Hold = true; }
            if (walking && T) { T.Player.Move = new Vector2(0f, 1f); T.Player.Yaw = walkYaw; T.Player.Sprint = false; }
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        // The game's own night rule (NightScene, "free day") turns Clear and Blizzard back into the day's snowfall every frame. While the bench holds a weather it
        // switches that rule off in memory (never saved) and puts it back after; the night blizzard is NOT held: the bench waits for the game to bring it.
        static object nightSet; static FieldInfo freeDay; static bool free0, freeKnown;
        static void Rule(bool on)
        {
            if (!freeKnown)
            {
                foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "NightScene")
                { var pr = mb.GetType().GetProperty("Settings"); nightSet = pr != null ? pr.GetValue(mb) : null; if (nightSet != null) freeDay = nightSet.GetType().GetField("freeDay"); }
                if (freeDay != null) { free0 = (bool)freeDay.GetValue(nightSet); freeKnown = true; Say($"  the night rule (free day) is {(free0 ? "on" : "off")} in the game"); } else { Say("  NO night rule found: a held weather may turn back"); return; }
            }
            freeDay.SetValue(nightSet, on && free0);
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time < t + s) yield return null; }
        // WIND SYSTEM proofs: real places on the one world's land that show what the wind must do. Searched on the generator's height (no ground needed), 20 m apart,
        // out to 2 km from the bench's start; the three nearest of each kind. A CLIFF: the land drops 8 m or more within 10 m. A RIDGE: 3 m or more above the ground
        // 20 m away on both sides, across it. A BUMPY SLOPE: 12 to 25 degrees over 40 m with lumps of 0.4 m or more off the even slope.
        static void Places()
        {
            var me = T.Player.transform.position; var g = T.Gen; var cl = new List<(float d, string s)>(); var rd = new List<(float d, string s)>(); var sl = new List<(float d, string s)>();
            for (float z = -2000f; z <= 2000f; z += 20f) for (float x = -2000f; x <= 2000f; x += 20f)
            {
                float px = me.x + x, pz = me.z + z, h = g.Height(px, pz), dist = Mathf.Sqrt(x * x + z * z); if (dist > 2000f) continue;
                float drop = 0f, ridge = 0f; int dropA = 0, ridgeA = 0;
                for (int k = 0; k < 8; k++)
                {
                    float rad = k * 45f * Mathf.Deg2Rad, sx = Mathf.Sin(rad), sz = Mathf.Cos(rad);
                    float d10 = h - g.Height(px + sx * 10f, pz + sz * 10f); if (d10 > drop) { drop = d10; dropA = k * 45; }
                    if (k < 4) { float r = Mathf.Min(h - g.Height(px + sx * 20f, pz + sz * 20f), h - g.Height(px - sx * 20f, pz - sz * 20f)); if (r > ridge) { ridge = r; ridgeA = k * 45; } }
                }
                if (drop >= 8f) cl.Add((dist, $"x {px:0} z {pz:0} height {h:0}: drops {drop:0.0} m within 10 m toward {dropA} deg; {dist:0} m from the start"));
                if (ridge >= 3f) rd.Add((dist, $"x {px:0} z {pz:0} height {h:0}: stands {ridge:0.0} m over the ground 20 m to each side, across {ridgeA} deg; {dist:0} m from the start"));
                if (drop < 8f && ridge < 3f)
                {
                    float gx = (g.Height(px + 20f, pz) - g.Height(px - 20f, pz)) / 40f, gz = (g.Height(px, pz + 20f) - g.Height(px, pz - 20f)) / 40f, deg = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                    if (deg >= 12f && deg <= 25f)
                    {
                        float lump = 0f; for (int k = 0; k < 8; k++) { float rad = k * 45f * Mathf.Deg2Rad, sx = Mathf.Sin(rad) * 6f, sz = Mathf.Cos(rad) * 6f; lump = Mathf.Max(lump, Mathf.Abs(g.Height(px + sx, pz + sz) - (h + gx * sx + gz * sz))); }
                        if (lump >= 0.4f) sl.Add((dist, $"x {px:0} z {pz:0} height {h:0}: {deg:0} deg slope falling toward {(Mathf.Atan2(-gx, -gz) * Mathf.Rad2Deg + 360f) % 360f:0} deg, lumps {lump:0.0} m; {dist:0} m from the start"));
                    }
                }
            }
            Say($"  PLACES for the wind proofs (seed {LoopSceneTools.Land().seed}, within 2 km of x {me.x:0} z {me.z:0}, the world wind blows toward {O.Snow.WindDeg:0} deg): {cl.Count} cliff points, {rd.Count} ridge points, {sl.Count} bumpy slope points");
            void Three(string name, List<(float d, string s)> l) { l.Sort((p, q) => p.d.CompareTo(q.d)); float last = -1e9f; int n = 0; foreach (var e in l) { if (e.d - last < 120f) continue; Say($"    {name}: {e.s}"); last = e.d; if (++n >= 4) break; } }
            Three("cliff", cl); Three("ridge", rd); Three("bumpy slope", sl);
            {   // a map of the land 300 m round the start, 1 m a point: grey = height (black the lowest), red = steeper than 45 degrees; north is up, the start is the middle
                const int n = 600; var tex = new Texture2D(n, n, TextureFormat.RGB24, false); var hs = new float[n * n]; float lo = 1e9f, hi = -1e9f;
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float h = g.Height(me.x + i - n / 2, me.z + j - n / 2); hs[j * n + i] = h; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    float h = hs[j * n + i], v = (h - lo) / Mathf.Max(1f, hi - lo); int i1 = Mathf.Min(n - 1, i + 1), j1 = Mathf.Min(n - 1, j + 1); float sx = hs[j * n + i1] - h, sz = hs[j1 * n + i] - h; bool steep = sx * sx + sz * sz > 1f;
                    bool line = Mathf.FloorToInt(h / 5f) != Mathf.FloorToInt(hs[j * n + i1] / 5f) || Mathf.FloorToInt(h / 5f) != Mathf.FloorToInt(hs[j1 * n + i] / 5f);
                    tex.SetPixel(i, j, steep ? new Color(0.9f, 0.2f + 0.5f * v, 0.2f) : line ? new Color(0.1f, 0.3f, 0.9f) : new Color(v, v, v));
                }
                tex.Apply(); File.WriteAllBytes(Path.Combine(dir, "land_map.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
                Say($"  land_map.png: 600 m square, 1 m a point, middle = x {me.x:0} z {me.z:0}, heights {lo:0} to {hi:0} m, blue lines every 5 m, red = steeper than 45 degrees");
            }
        }
        static float Y(float x, float z) => T.Ground.Contains(x, z) ? T.Ground.SurfaceHeight(x, z) : T.Gen.Height(x, z);

        // ---------------- the levers ----------------
        static void Lever(string n, bool on)
        {
            switch (n)
            {
                case "airmist": ForestLook.AirMist = on; break; case "airglow": ForestLook.AirGlow = on; break; case "airshafts": ForestLook.AirShafts = on; break; case "airsnow": ForestLook.AirSnow = on; break; case "airsky": ForestLook.AirSky = on; break;
                case "snowcap": ForestLook.SnowCap = on; break; case "hoar": ForestLook.Hoar = on; break; case "wood": ForestLook.Wood = on; break; case "sway": ForestLook.Sway = on; break;
                case "lowfog": ForestLook.LowFog = on; break; case "tonesteps": ForestLook.ToneSteps = on; break; case "veil": ForestLook.Veil = on; break; case "sparkle": ForestLook.Sparkle = on; break;
                case "shade": ForestLook.Shade = on; break; case "ridges": ForestLook.Ridges = on; break; case "fireshadow": ForestLook.FireShadow = on; break; case "skylight": ForestLook.SkyLight = on; break;
                case "grade": ForestLook.Grade = on; break; case "control": ForestLook.Control = on; break;
                // SNOW-LOOK-2
                case "light": SnowLook.Light = on; break;
                case "s_form": SnowLook.Form = on; break; case "s_blue": SnowLook.Blue = on; break; case "s_kinds": SnowLook.Kinds = on; break; case "s_contact": SnowLook.Contact = on; break; case "s_tracks": SnowLook.Tracks = on; break;
                case "s_sparkle": SnowLook.Sparkle = on; break; case "s_blown": SnowLook.Blown = on; break; case "s_fire": SnowLook.Fire = on; break; case "s_wells": SnowLook.Wells = on; break; case "s_drifts": SnowLook.Drifts = on; break; case "s_relief": SnowLook.Relief = on; break;
                // DAY-LOOK-1
                case "sunpath": SunPath.Path = on; SunPath.NoonDeg = 12f; break; case "sunpath22": SunPath.Path = on; SunPath.NoonDeg = on ? 22f : 12f; break;
                case "haze": SunPath.Haze = on; break; case "haze_v2": SunPath.Haze = on; if (on) SunPath.HazeVisibility = 2f; break; case "haze_v4": SunPath.Haze = on; if (on) SunPath.HazeVisibility = 4f; break; case "haze_v12": SunPath.Haze = on; if (on) SunPath.HazeVisibility = 12f; break;
                case "hazebest": SunPath.Haze = on; if (on) SunPath.HazeVisibility = hazeVis; break; case "noshaft": if (on) SunPath.HazeShaftMode = 0; break; case "rays": if (on) SunPath.HazeShaftMode = 2; break; case "march": if (on) SunPath.HazeShaftMode = 1; break; case "softoff": if (on) SunPath.HazeSoft = 0f; break; case "soft2": if (on) SunPath.HazeSoft = 0.025f; break; case "softurp": SunPath.HazeSoftUrp = on; break;
                case "colour2": SunPath.Colour = on; if (on) SunPath.ColourStep = 2; break; case "bump1": if (on) SnowLook.BumpAmt = 1f; break; case "noline": if (on) SnowLook.LineAmt = 0f; break; case "s3c": if (on) { SnowLook.BumpAmt = 1f; SnowLook.LineAmt = 0f; } break; case "bump3": if (on) SnowLook.BumpAmt = 3f; break; case "colour": SunPath.Colour = on; break;
                case "twilight": SunPath.Twilight = on; break; case "moon": SunPath.Moon = on; break; case "overcast": SunPath.Overcast = on; break;
                default: throw new System.Exception("no lever " + n);
            }
        }
        /// <summary>"today" = every switch off; "control" = the bench's shaders in, every lever 0; "best" = the combined set; else one lever alone</summary>
        static void Set(string set)
        {
            ForestLook.AllOff(); SunPath.NoonDeg = 12f; SunPath.HazeVisibility = 1f; SunPath.HazeShaft = 0.85f; SunPath.HazeShaftMode = 2; SunPath.HazeSoft = 0.0125f; SunPath.HazeSoftUrp = false; SunPath.ColourStep = 1; SnowLook.BumpAmt = 2f; SnowLook.LineAmt = 1f; SnowLook.Light = false;
            if (set == "best") foreach (var b in best) Lever(b, true); else if (set == "snowbest") foreach (var b in snowBest) Lever(b, true); else if (!set.StartsWith("today")) foreach (var b in set.Split('+')) { if (b == "snowbest") foreach (var q in snowBest) Lever(q, true); else Lever(b, true); }
            ForestLook.Ensure();
        }

        // ---------------- the pictures ----------------
        static Camera Aim(Cam c, out Vector3 pos, out Quaternion rot, out float fov)
        {
            var cam = T.Camera.Cam; pos = cam.transform.position; rot = cam.transform.rotation; fov = cam.fieldOfView;
            if (Game(c)) return cam; // a camera whose name begins with g: the game's own camera behind him, left where the game put it
            cam.transform.SetPositionAndRotation(new Vector3(c.X, Y(c.X, c.Z) + c.Over, c.Z), Quaternion.Euler(c.Pitch, c.Yaw, 0f)); cam.fieldOfView = c.Fov; return cam;
        }
        static void Shot(Cam c, string set, string state, float fogMul = 1f, string forced = "")
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) { Check(false, "no graphics device"); return; }
            var cam = Aim(c, out var pos, out var rot, out float fov);
            float end = RenderSettings.fogEndDistance; if (fogMul != 1f) RenderSettings.fogEndDistance = end * fogMul;
            var hdr = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var plain = RenderTexture.GetTemporary(W, H, 0);
            var target = cam.targetTexture; cam.targetTexture = hdr; cam.Render(); cam.targetTexture = target; Graphics.Blit(hdr, plain);
            RenderTexture.active = plain; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(hdr); RenderTexture.ReleaseTemporary(plain);
            string name = $"{state}_{c.Name}_{set}{(fogMul != 1f ? "_fogx" + fogMul.ToString("0.#", Inv) : "")}.png"; File.WriteAllBytes(Path.Combine(dir, name), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            var w = O.Snow.Weather; var fc = RenderSettings.fogColor;
            File.AppendAllText(Path.Combine(dir, "shots.csv"), string.Format(Inv, "{0},{1},{2},{3},{4},{5},{6:0},{7:0.0},{8:0.0},{9:0.00} {10:0.00} {11:0.00},{12:0.0},{13:0.0},{14},{15}\n", name, c.Name, set, state, w.Kind, O.Clock.Night ? "night" : "day", O.Clock.T, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance, fc.r, fc.g, fc.b, w.WindMs, w.FallCmPerHour, ForestLook.Live ? ForestLook.Live.GroundMats : 0, forced));
            RenderSettings.fogEndDistance = end; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
        }
        // STAND-INS for the building pieces (the bench's world has no building): plain dark boxes at the real pieces' sizes (walls 0.375 m thick, 1 m a level,
        // 3 levels), seen by the camera and entered in WindBlock.Own. No colliders. kind by the view's name: wall = one 12 m wall across the wind;
        // gap = the same with a 1 m gap in its middle; room = a closed 6 x 6 m room with a roof and one 1 x 2 m doorway in a wall that lies along the wind.
        static readonly List<GameObject> standIns = new List<GameObject>(); static Material standMat;
        static void StandBox(Vector3 mid, float yaw, Vector3 local, Vector3 size)
        {
            var rot = Quaternion.Euler(0f, yaw, 0f); var p = mid + rot * local; var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = "wind stand-in (bench)";
            var col = go.GetComponent<Collider>(); if (col) Object.DestroyImmediate(col);
            go.transform.SetPositionAndRotation(p, rot); go.transform.localScale = size; go.GetComponent<Renderer>().sharedMaterial = standMat; standIns.Add(go);
            WindBlock.Own.Add(WindBox.Make(p, size, yaw));
        }
        static bool StandIns(string name, float sx, float sz, float windDeg)
        {
            string kind = name.StartsWith("wall") ? "wall" : name.StartsWith("gap") ? "gap" : name.StartsWith("room") ? "room" : null; if (kind == null) return false;
            if (!standMat) { var sh = Shader.Find("Universal Render Pipeline/Lit"); if (!sh) { Say("  NO lit shader found: no stand-ins"); return false; } standMat = new Material(sh) { name = "wind stand-in (bench)", hideFlags = HideFlags.HideAndDontSave, color = new Color(0.16f, 0.13f, 0.11f) }; standMat.SetFloat("_Smoothness", 0.1f); }
            float yaw = windDeg + 90f; var mid = new Vector3(sx, Y(sx, sz), sz); const float th = 0.375f, hi = 3f, sink = 0.4f, s = 6f; float wy = (hi - sink) * 0.5f, wh = hi + sink; // its own z lies across the wind; +x is the windward side
            if (kind == "wall") StandBox(mid, yaw, new Vector3(0f, wy, 0f), new Vector3(th, wh, 12f));
            else if (kind == "gap") { StandBox(mid, yaw, new Vector3(0f, wy, -3.25f), new Vector3(th, wh, 5.5f)); StandBox(mid, yaw, new Vector3(0f, wy, 3.25f), new Vector3(th, wh, 5.5f)); }
            else
            {
                float side = (s + th - 1f) * 0.5f;
                StandBox(mid, yaw, new Vector3(s * 0.5f, wy, 0f), new Vector3(th, wh, s + th)); StandBox(mid, yaw, new Vector3(-s * 0.5f, wy, 0f), new Vector3(th, wh, s + th)); StandBox(mid, yaw, new Vector3(0f, wy, s * 0.5f), new Vector3(s + th, wh, th));
                StandBox(mid, yaw, new Vector3(0.5f + side * 0.5f, wy, -s * 0.5f), new Vector3(side, wh, th)); StandBox(mid, yaw, new Vector3(-0.5f - side * 0.5f, wy, -s * 0.5f), new Vector3(side, wh, th));
                StandBox(mid, yaw, new Vector3(0f, 2.5f, -s * 0.5f), new Vector3(1f, 1f, th));                       // the lintel over the doorway, 2 to 3 m
                StandBox(mid, yaw, new Vector3(0f, hi + 0.04f, 0f), new Vector3(s + 2f * th, 0.08f, s + 2f * th));   // the roof
            }
            WindBlock.Touch(); return true;
        }
        static void ClearStandIns() { foreach (var go in standIns) if (go) Object.DestroyImmediate(go); standIns.Clear(); if (WindBlock.Own.Count > 0) { WindBlock.Own.Clear(); WindBlock.Touch(); } }
        static bool Game(Cam c) => c.Name.StartsWith("g");
        static IEnumerator Stand(Cam c)
        {
            if (Game(c)) { T.Player.Teleport(new Vector3(c.X, Y(c.X, c.Z) + 0.05f, c.Z), c.Yaw); T.Camera.ResetView(c.Yaw); T.Camera.Pitch = c.Pitch; yield return Secs(4f); yield break; }
            var back = Quaternion.Euler(0f, c.Yaw, 0f) * Vector3.back * 2.5f; float x = c.X + back.x, z = c.Z + back.z;
            T.Player.Teleport(new Vector3(x, Y(x, z) + 0.05f, z), c.Yaw); yield return Secs(4f);
        }
        static void Light(bool night, WeatherKind k, bool held = false)
        {
            var c = O.Clock; float day = DayClock.DayS(c.S); c.Paused = true; c.Set(night ? day + DayClock.NightS(c.S) * 0.5f : day * 0.5f); Rule(!held); O.SetWeatherNow(k);
        }
        // the day blizzard, held (the night rule off meanwhile). The clear day is not shot: another rule of the game turns it back, and it is not an approved look.
        static IEnumerator Held(Dictionary<string, Cam> cams)
        {
            Light(false, WeatherKind.Blizzard, true); yield return Secs(60f); yield return Series(cams["f"], "blizzard", true); if (cams.ContainsKey("g3")) yield return Series(cams["g3"], "blizzard", false);
            Rule(true);
        }
        // the game's own night: calm and clear for some minutes after dark, then its blizzard with the wind rising. The bench only waits for it.
        static IEnumerator NightBlizzard(Dictionary<string, Cam> cams, bool fresh)
        {
            if (fresh) { Light(false, WeatherKind.Snowfall); yield return Secs(20f); Light(true, WeatherKind.Snowfall); yield return Stand(cams["e"]); yield return Secs(20f); yield return Fire(cams["e"]); }
            float t0 = Time.time; while (Time.time < t0 + 420f && O.Snow.Weather.Kind != WeatherKind.Blizzard) yield return null; yield return Secs(60f);
            Say($"  the game's night weather after {Time.time - t0:0} s: {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s");
            yield return Series(cams["e"], "nightbliz", true); if (cams.ContainsKey("g2")) yield return Series(cams["g2"], "nightbliz", false);
        }
        static IEnumerator Series(Cam c, string state, bool levers)
        {
            yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
            var sets = new List<string> { "today" }; if (levers) { sets.Add("control"); sets.AddRange(Levers); }
            sets.Add("best"); sets.Add("today_again");
            foreach (var s in sets) { Set(s); yield return Frames(6); Shot(c, s, state); }
            Time.timeScale = 1f; Say($"  {state} {c.Name}: {sets.Count} pictures");
        }

        // ---------------- SNOW-LOOK-2 ----------------
        // He walks by the game's own walker (the keys' component off meanwhile), so tracks and the packed trail are the game's, not the bench's.
        static IEnumerator Walk(float yaw, float metres)
        {
            foreach (var wi in Object.FindObjectsByType<WalkerInput>(FindObjectsSortMode.None)) wi.enabled = false;
            var from = T.Player.transform.position; walkYaw = yaw; walking = true; T.Camera.ResetView(yaw); float t = Time.time;
            while (Time.time < t + 90f && Vector2.Distance(new Vector2(from.x, from.z), new Vector2(T.Player.transform.position.x, T.Player.transform.position.z)) < metres) yield return null;
            walking = false; T.Player.Move = Vector2.zero; float went = Vector3.Distance(from, T.Player.transform.position); yield return Secs(0.6f);
            if (went < metres * 0.8f) Say($"  WALK SHORT: {went:0.0} of {metres:0.0} m at yaw {yaw:0}");
        }
        static IEnumerator Pairs(Cam c, string state, bool stand = true)
        {
            if (stand) yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
            var sets = new List<string> { "today" }; sets.AddRange(SnowLevers); sets.Add("snowbest"); sets.Add("today_again");
            foreach (var s in sets) { Set(s); yield return Frames(8); Shot(c, s, state); }
            Set("today"); yield return Frames(3); Time.timeScale = 1f;
            Say($"  {state} {c.Name}: {sets.Count} pictures; the window copy took {SnowLook.LastWindowMs:0.00} ms, the trees' feet {SnowLook.LastFeetMs:0.00} ms (processor)");
        }
        static IEnumerator SnowCost(Cam c, string state)
        {
            yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
            var sets = new List<string> { "today", "today2", "control" }; sets.AddRange(SnowLevers); sets.Add("snowbest");
            var got = new Dictionary<string, List<double>>(); foreach (var s in sets) got[s] = new List<double>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
            for (int round = 0; round < 7; round++)
                foreach (var s in sets)
                {
                    Set(s); yield return Frames(6);
                    var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                    double ms = Draws(cam, rt, one, 30); cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                    if (round > 0) got[s].Add(ms);
                }
            RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
            foreach (var s in sets) { var l = got[s]; l.Sort(); File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "{0},{1},{2},{3:0.000},{4:0.000},{5:0.000}\n", state, c.Name, s, l[l.Count / 2], l[0], l[l.Count - 1])); }
            Say($"  cost {state} {c.Name}: today {got["today"][3]:0.000} ms, snowbest {got["snowbest"][3]:0.000} ms a draw (median of 6 rounds of 30)");
        }
        // DAY-LOOK-1: one day at four times (sunrise, noon, sunset, twilight) and midnight, in the forest looking north and south and on open ground; the white day (snowfall)
        // and, held by the bench, the CLEAR day. Every still gets a row in day_shots.csv: where the camera looks, where the light comes from, the clock's face.
        static void DayShot(Cam c, string set, string state)
        {
            Shot(c, set, state); var cam = T.Camera.Cam; var sun = O.Sun; Vector3 to = sun ? -sun.transform.forward : Vector3.up;
            File.AppendAllText(Path.Combine(dir, "day_shots.csv"), string.Format(Inv, "{0}_{1}_{2}.png,{3:0},{4:0},{5:0.0},{6:0},{7:0.0},{8:0},{9:0.0},{10},{11:0.00},{12:0.000},{13:0.00},{14}\n", state, c.Name, set,
                WorldCompass.YawOf(cam.transform.forward), WorldCompass.YawOf(to), Mathf.Asin(Mathf.Clamp(to.y, -1f, 1f)) * Mathf.Rad2Deg, SunPath.SunYawNow, SunPath.SunDegNow, SunPath.MoonYawNow, SunPath.MoonDegNow,
                O.Clock.Face, O.Clock.Light, sun ? sun.intensity : 0f, sun ? sun.shadowStrength : 0f, O.Snow.Weather.Kind));
        }
        // The game has NO clear day today: by day the night rule sets its "mild" weather (snowfall) every frame, and without that rule the expedition turns Clear back
        // to snowfall. To show a clear day the bench changes the mild weather's kind IN MEMORY (never saved) and puts it back after.
        static object mildKind0; static bool mildKnown;
        static void MildDay(bool clear)
        {
            if (nightSet == null) return; var mf = nightSet.GetType().GetField("mild"); if (mf == null) { Say("  NO mild weather row found: the clear day cannot be held"); return; }
            object mild = mf.GetValue(nightSet); var kf = mild.GetType().GetField("kind"); if (kf == null) { Say("  NO kind in the mild weather"); return; }
            if (!mildKnown) { mildKind0 = kf.GetValue(mild); mildKnown = true; }
            kf.SetValue(mild, clear ? (object)WeatherKind.Clear : mildKind0); if (mild.GetType().IsValueType) mf.SetValue(nightSet, mild);
        }
        static IEnumerator Day()
        {
            var parts = new HashSet<string>((Arg("-flParts") ?? "white").Split(',')); SnowLook.RowsADraw = 256; if (Arg("-flRows") != null) SnowLook.RowsADraw = int.Parse(Arg("-flRows")); /* the game copies 64 rows a draw and spreads the wind field over draws: -flRows 64 runs the bench that way */
            File.WriteAllText(Path.Combine(dir, "day_shots.csv"), "file,camera looks toward (compass),light comes from (compass),light height deg,path sun yaw,path sun deg,path moon yaw,path moon deg,clock,daylight,sun strength,shadow strength,weather\n");
            var c0 = O.Clock; float dayS = DayClock.DayS(c0.S), turn = DayClock.TurnS(c0.S), nightS = DayClock.NightS(c0.S);
            // clock seconds: the sun is up from -turn/2 to day - turn/2 (as the CLEAR look's). sunrise and sunset = the sun 3 deg up on the 12 deg path; twilight = inside the blue hour's stretch
            var times = new (string name, float t, string[] sets)[]
            {
                ("sunrise", dayS * 0.08f - turn * 0.5f, new[] { "today", "sunpath", "sunpath+overcast", "sunpath+overcast+snowbest", "sunpath+snowbest", "sunpath+s_relief" }),
                ("noon", dayS * 0.5f - turn * 0.5f, new[] { "today", "sunpath", "sunpath22", "sunpath+overcast", "sunpath22+overcast", "sunpath+overcast+snowbest", "sunpath+snowbest", "sunpath+s_relief", "today_again" }),
                ("sunset", dayS * 0.92f - turn * 0.5f, new[] { "today", "sunpath", "sunpath+overcast", "sunpath+overcast+snowbest", "sunpath+snowbest" }),
                ("twilight", dayS - turn * 0.5f - 45f, new[] { "today", "sunpath", "sunpath+twilight", "sunpath+twilight+snowbest" }),
                ("midnight", dayS + nightS * 0.5f - turn * 0.5f, new[] { "today", "sunpath+moon", "today_again" }),
            };
            var names = new[] { "gs1", "gs4", "go" }; foreach (var n in names) if (!cams.ContainsKey(n)) { Check(false, "no camera " + n); yield break; }
            foreach (var wx in new[] { "white", "clear" })
            {
                if (!parts.Contains(wx)) continue;
                foreach (var tm in times)
                {
                    if (wx == "clear" && (tm.name == "twilight" || tm.name == "midnight")) continue;
                    c0.Paused = true; c0.Set(tm.t); Rule(true); MildDay(wx == "clear"); O.SetWeatherNow(wx == "clear" ? WeatherKind.Clear : WeatherKind.Snowfall);
                    yield return Secs(wx == "clear" ? 45f : 12f); Say($"  {wx} {tm.name}: clock {c0.Face}, daylight {c0.Light:0.00}, weather {O.Snow.Weather.Kind}, clear share {O.Snow.Weather.ClearSky:0.00}");
                    foreach (var n in names)
                    {
                        yield return Stand(cams[n]); Time.timeScale = 0f; yield return Frames(3);
                        foreach (var s in tm.sets) { if (wx == "clear" && s.Contains("overcast")) continue; Set(s); yield return Frames(8); DayShot(cams[n], s, wx + "_" + tm.name); }
                        Set("today"); yield return Frames(3); Time.timeScale = 1f;
                    }
                }
                Rule(true); MildDay(false);
            }
            if (parts.Contains("cost"))
            {
                c0.Paused = true; c0.Set(dayS * 0.5f - turn * 0.5f); O.SetWeatherNow(WeatherKind.Snowfall); yield return Secs(12f);
                var c = cams["gs1"]; yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                var sets = new List<string> { "today", "today2", "control", "sunpath", "overcast", "sunpath+overcast", "twilight", "moon", "sunpath+overcast+snowbest" };
                var got = new Dictionary<string, List<double>>(); foreach (var s in sets) got[s] = new List<double>();
                var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
                for (int round = 0; round < 7; round++)
                    foreach (var s in sets)
                    {
                        { int w = s.IndexOf('@'); SnowLook.BenchWindMs = w < 0 ? -1f : float.Parse(s.Substring(w + 1), Inv); Set(w < 0 ? s : s.Substring(0, w)); } yield return Frames(6); // "@14" = the wind held at 14 m/s: the ground wind's own cost
                        var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                        double ms = Draws(cam, rt, one, 30); cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                        if (round > 0) got[s].Add(ms);
                    }
                RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
                foreach (var s in sets) { var l = got[s]; l.Sort(); File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "day_noon,{0},{1},{2:0.000},{3:0.000},{4:0.000}\n", c.Name, s, l[l.Count / 2], l[0], l[l.Count - 1])); }
            }
            c0.Paused = true; Rule(true); Set("today"); yield return Frames(5);
            int left = 0; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) foreach (var m in r.sharedMaterials) if (m && m.shader && m.shader.name.StartsWith("GE/Survival/Look/")) left++;
            Check(!ForestLook.Live && left == 0, $"switches off again: no look object, {left} materials left on a bench shader");
        }
        // look.day_haze: the hazy sun. parts: vis = "how much can we combine" (noon, toward the sun, four visibilities, forest and open ground); times = the pick (-flHazeVis)
        // at sunrise, sunset and looking away from the sun; wash = the wash as today against look.day_colour; clip = a walk toward the sun (-flClip); cost
        static float hazeVis = 2f;
        static Cam Turned(Cam c, string name, float yaw, float pitch = 5f) => new Cam { Name = name, X = c.X, Z = c.Z, Over = c.Over, Yaw = yaw, Pitch = pitch, Fov = c.Fov };
        static IEnumerator HazeRun()
        {
            var parts = new HashSet<string>((Arg("-flParts") ?? "vis").Split(',')); SnowLook.RowsADraw = 256; if (Arg("-flRows") != null) SnowLook.RowsADraw = int.Parse(Arg("-flRows")); /* the game copies 64 rows a draw and spreads the wind field over draws: -flRows 64 runs the bench that way */ if (Arg("-flHazeVis") != null) hazeVis = F(Arg("-flHazeVis"));
            File.WriteAllText(Path.Combine(dir, "day_shots.csv"), "file,camera looks toward (compass),light comes from (compass),light height deg,path sun yaw,path sun deg,path moon yaw,path moon deg,clock,daylight,sun strength,shadow strength,weather\n");
            foreach (var n in new[] { "gs2", "go" }) if (!cams.ContainsKey(n)) { Check(false, "no camera " + n); yield break; }
            var c0 = O.Clock; float dayS = DayClock.DayS(c0.S), turn = DayClock.TurnS(c0.S); Cam f = cams["gs2"], o = cams["go"]; // gs4 stands in the shadow of a ridge to the south at 12 deg: no sun reaches it
            System.Func<string, float, IEnumerator> at = null;
            at = (name, t) => AtTime(c0, name, t);
            if (parts.Contains("places")) Places();
            if (parts.Contains("vis"))
            {
                yield return at("noon", dayS * 0.5f - turn * 0.5f);
                foreach (var c in new[] { Turned(f, "gfsun", 180f), Turned(o, "gosun", 180f) })
                {
                    yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in new[] { "today", "haze", "haze_v2", "haze_v4", "haze_v12", "haze+snowbest", "haze_v2+snowbest", "haze_v4+snowbest", "haze_v12+snowbest", "haze_v2+noshaft", "sunpath22+haze_v2", "sunpath22+haze_v4", "today_again" }) { Set(s); yield return Frames(8); DayShot(c, s, "vis_noon"); }
                    Set("today"); yield return Frames(3); Time.timeScale = 1f;
                }
            }
            if (parts.Contains("times"))
            {
                foreach (var tm in new (string name, float t, float yaw)[] { ("sunrise", dayS * 0.15f - turn * 0.5f, 148f), ("sunset", dayS * 0.92f - turn * 0.5f, 218f), ("noonaway", dayS * 0.5f - turn * 0.5f, 0f), ("noonside", dayS * 0.5f - turn * 0.5f, 110f) })
                {
                    yield return at(tm.name, tm.t);
                    foreach (var c in new[] { Turned(f, "gft", tm.yaw), Turned(o, "got", tm.yaw) })
                    {
                        yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                        foreach (var s in new[] { "today", "hazebest", "hazebest+snowbest", "hazebest+snowbest+colour" }) { Set(s); yield return Frames(8); DayShot(c, s, "time_" + tm.name); }
                        Set("today"); yield return Frames(3); Time.timeScale = 1f;
                    }
                }
            }
            if (parts.Contains("wash"))
            {
                yield return at("noon", dayS * 0.5f - turn * 0.5f);
                foreach (var c in new[] { Turned(f, "gfsun", 180f), Turned(o, "gosun", 180f), Turned(f, "gfn", 0f) })
                {
                    yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in new[] { "today", "colour", "snowbest", "snowbest+colour", "hazebest+snowbest", "hazebest+snowbest+colour" }) { Set(s); yield return Frames(8); DayShot(c, s, "wash_noon"); }
                    Set("today"); yield return Frames(3); Time.timeScale = 1f;
                }
            }
            if (parts.Contains("fu"))
            {   // the second pass (the Lead, 1 Jan): rays against the march, soft shadow edges, the colour in two steps, the ridge, the bumps under the low sun
                yield return at("noon", dayS * 0.5f - turn * 0.5f);
                var groups = new (Cam c, string[] sets)[]
                {
                    (Turned(cams["wide2"], "gwsun", 180f, 8f), new[] { "today", "hazebest+snowbest+noshaft", "hazebest+snowbest+march", "hazebest+snowbest", "hazebest+snowbest+colour", "hazebest+snowbest+colour2" }),
                    (Turned(o, "gosun", 180f), new[] { "today", "hazebest+snowbest+noshaft", "hazebest+snowbest+march", "hazebest+snowbest", "hazebest+snowbest+colour", "hazebest+snowbest+colour2" }),
                    (Turned(o, "gosw", 215f, 10f), new[] { "today", "hazebest+snowbest+noshaft", "hazebest+snowbest+march", "hazebest+snowbest" }),
                    (Turned(o, "gothl", 163f, 10f), new[] { "hazebest+snowbest+noshaft", "hazebest+snowbest", "hazebest+snowbest+colour2" }),
                    (Turned(o, "gothr", 197f, 10f), new[] { "hazebest+snowbest+noshaft", "hazebest+snowbest", "hazebest+snowbest+colour2" }),
                    (Turned(o, "goside", 250f, 14f), new[] { "hazebest+snowbest+softoff", "hazebest+snowbest+softurp", "hazebest+snowbest", "hazebest+snowbest+soft2", "hazebest+snowbest+colour", "hazebest+snowbest+colour2", "hazebest+snowbest+s3c" }),
                    (Turned(f, "gfn", 0f), new[] { "today", "snowbest", "snowbest+colour", "snowbest+colour2" }),
                    (Turned(o, "gon", 20f, 14f), new[] { "today", "hazebest+snowbest", "hazebest+snowbest+softoff", "hazebest+snowbest+colour", "hazebest+snowbest+colour2", "hazebest+snowbest+s3c" }),
                    (Turned(o, "gobump", 140f, 14f), new[] { "hazebest+snowbest", "hazebest+snowbest+noline", "hazebest+snowbest+s3c", "hazebest+snowbest+bump3" }),
                };
                foreach (var g in groups)
                {
                    yield return Stand(g.c); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in g.sets) { Set(s); yield return Frames(8); DayShot(g.c, s, "fu"); Say($"  fu {g.c.Name} {s}: the sun is seen {SunPath.SunSeenNow:0.00}"); }
                    Set("today"); yield return Frames(3); Time.timeScale = 1f;
                }
                if (cams.ContainsKey("gs4"))
                {
                    var c = Turned(cams["gs4"], "gridge", 180f); yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in new[] { "today", "hazebest+snowbest", "hazebest+snowbest+colour" }) { Set(s); yield return Frames(8); DayShot(c, s, "fu"); Say($"  fu gridge {s}: the sun is seen {SunPath.SunSeenNow:0.00}"); }
                    Set("today"); yield return Frames(3); Time.timeScale = 1f;
                }
            }
            if (parts.Contains("lt"))
            {   // A CHEAPER SNOW (the Lead, 1 Jan: "the snow is 88% of the cost and the laptop is the limit"): the accepted set beside the same set with look.snow_light
                yield return at("noon", dayS * 0.5f - turn * 0.5f);
                foreach (var c in new[] { Turned(o, "gon", 20f, 14f), Turned(o, "gosun", 180f), Turned(o, "goside", 250f, 14f), Turned(o, "gobump", 140f, 14f), Turned(f, "gfn", 0f) })
                {
                    yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in new[] { "hazebest+snowbest+colour2", "hazebest+snowbest+colour2+light" }) { Set(s); yield return Frames(8); DayShot(c, s.EndsWith("light") ? "light" : "full", "lt"); }
                    Set("today"); yield return Frames(3); Time.timeScale = 1f;
                }
                if (Arg("-flClip") != null)
                {   // the walking clip on the light snow: the noise must stay nailed to the ground as he walks
                    string cd = Path.GetFullPath(Arg("-flClip")); Directory.CreateDirectory(cd); yield return Stand(Turned(o, "gosun", 180f)); Set("hazebest+snowbest+colour2+light"); yield return Frames(8);
                    int nl = 0; yield return Filmed(Walk(180f, 8f), cd, () => nl++); yield return Filmed(Walk(250f, 8f), cd, () => nl++); Set("today"); Say($"  lt clip: {nl} frames in {cd}");
                }
            }
            if (parts.Contains("wcost")) yield return WindCost(at, dayS * 0.5f - turn * 0.5f);
            if (parts.Contains("wp") && Arg("-flClip") != null && Arg("-flWp") != null)
            {   // WIND PROOFS on the real land (the director, 1 Jan: uneven land, cliffs, the radial source). -flWp <file>, a line a view:
                //   name x z yaw pitch windTowardDeg(-1 = the world's own) ms local(0|1) clip(0|1) [over fov [lx lz]]   The player stands at x z; the game's own camera looks along yaw.
                //   With over and fov: a FREE camera stands at x z, over metres above the ground (a side view); the player 2.5 m behind it. lx lz: where the local source hangs.
                yield return at("noon", dayS * 0.5f - turn * 0.5f); string cd = Path.GetFullPath(Arg("-flClip")); float deg0 = O.Snow.WindDeg;
                foreach (var line in File.ReadAllLines(Arg("-flWp")))
                {
                    var q = line.Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries); if (q.Length < 9 || q[0].StartsWith("#")) continue;
                    float F(int k) => float.Parse(q[k], System.Globalization.CultureInfo.InvariantCulture);
                    bool free = q.Length >= 11; SnowLook.TreesIn = q[0].EndsWith("_t") /* a view whose name ends in _t: the trunks are in the field */; var c = new Cam { Name = (free ? "f" : "g") + q[0], X = F(1), Z = F(2), Yaw = F(3), Pitch = F(4), Over = free ? F(9) : 0f, Fov = free ? F(10) : 0f }; O.Snow.WindDeg = F(5) >= 0f ? F(5) : deg0; SnowLook.BenchWindMs = F(6);
                    yield return Stand(c); Set("hazebest+snowbest+colour2"); yield return Secs(3f);
                    bool fill = q[0].EndsWith("_fill"); /* a name ending in _fill: the stand-in is placed as the clip starts, and the map is made a little each draw as in the game */ bool built = !fill && free && q.Length >= 13 && q[7] != "1" && StandIns(q[0], F(11), F(12), O.Snow.WindDeg); if (built) yield return Secs(1.5f); // BUILDINGS BLOCK THE WIND: a view named wall.., gap.. or room.. gets stand-in boxes at its last two numbers (x z)
                    SnowLook.LocalWind lw = null; if (q[7] == "1") { lw = new SnowLook.LocalWind { RadiusM = 6f, Ms = 16f, HeightM = q[0].EndsWith("_hi") ? 18f : 6f /* a name ending in _hi: the source hangs three radii up, the rim wall should stand much lower */ }; SnowLook.LocalWinds.Add(lw); var f2 = Quaternion.Euler(0f, c.Yaw, 0f) * Vector3.forward; lw.At = q.Length >= 13 ? new Vector3(F(11), 0f, F(12)) : T.Player.transform.position + f2 * 14f; yield return Secs(1f); }
                    var pp = T.Player.transform.position; var r = WindField.At(SnowLook.Ground, O.Snow.WindToward, pp.x, pp.z);
                    Say($"  wp {q[0]}: at x {pp.x:0} z {pp.z:0} height {pp.y:0}, looking {c.Yaw:0} deg, wind toward {O.Snow.WindDeg:0} deg at {SnowLook.BenchWindMs:0} m/s; the field here: factor {r.Factor:0.00}, lift {r.Lift:0.00}, spill {r.Spill:0.00}; the sun is seen {SunPath.SunSeenNow:0.00}");
                    {   // the lip by numbers (the Lead): the place of most spill within 60 m along the wind through the player, and 5 m either side of it: wind factor, spill, loose snow
                        var g = SnowLook.Ground; var wt = O.Snow.WindToward; float bs = -1f, bd = 0f;
                        for (float d = -60f; d <= 60f; d += 1f) { var rr = WindField.At(g, wt, pp.x + wt.x * d, pp.z + wt.y * d); if (rr.Spill > bs) { bs = rr.Spill; bd = d; } }
                        string row = ""; foreach (float o5 in new[] { -5f, 0f, 5f })
                        {
                            float lx = pp.x + wt.x * (bd + o5), lz = pp.z + wt.y * (bd + o5); var rr = WindField.At(g, wt, lx, lz);
                            int li = Mathf.Clamp(Mathf.RoundToInt((lx - g.Origin.x) / g.Cell), 0, g.Nx - 1), lj = Mathf.Clamp(Mathf.RoundToInt((lz - g.Origin.y) / g.Cell), 0, g.Nz - 1);
                            row += string.Format(Inv, " [{0:+0;-0;0} m: factor {1:0.00} spill {2:0.00} loose {3:0} cm]", o5, rr.Factor, rr.Spill, g.LooseAt(li, lj) * 100f);
                        }
                        Say(string.Format(Inv, "    most spill along the wind: {0:0} m {1} of the player, x {2:0} z {3:0}:{4}", Mathf.Abs(bd), bd >= 0f ? "downwind" : "upwind", pp.x + wt.x * bd, pp.z + wt.y * bd, row));
                    }
                    if (built)
                    {   // the blockers by numbers: the share of the wind left along the wind through the stand-in's middle (minus = upwind of it)
                        var wt = O.Snow.WindToward; string row = "";
                        foreach (float d in new[] { -8f, -1f, 1.5f, 3f, 5f, 8f, 11f, 16f, 30f }) { var br = WindBlock.At(SnowLook.Ground, wt, F(11) + wt.x * d, F(12) + wt.y * d); row += string.Format(Inv, " [{0:+0.#;-0.#;0} m: {1:0.00}{2}{3}{4}]", d, br.Share, br.Lift > 0f ? " lift " + br.Lift.ToString("0.0", Inv) : "", br.Roofed ? " roofed" : "", br.Inside ? " in a wall" : ""); }
                        Say(string.Format(Inv, "    blockers: {0} boxes (STAND-INS, plain boxes at the real pieces' sizes); the drawn map took {1:0.0} ms for {2} points; wind left along the wind:{3}", WindBlock.Boxes.Count, SnowLook.LastCoverMs, SnowLook.LastCoverPoints, row));
                    }
                    else if (WindBlock.Boxes.Count > 0) Say(string.Format(Inv, "    blockers in the world here: {0} (from the cold's wall list); the drawn map took {1:0.0} ms for {2} points", WindBlock.Boxes.Count, SnowLook.LastCoverMs, SnowLook.LastCoverPoints));
                    DayShot(c, q[0], "wp");
                    if (q[0].StartsWith("cliff")) { Shader.SetGlobalVector("_GES_Count", new Vector4(1f, 0f, 0f, 0f)); DayShot(c, q[0] + "_count", "wp"); Shader.SetGlobalVector("_GES_Count", Vector4.zero); } // THE COUNT: the same view with every far plume that stands painted flat pink
                    if (q[8] == "1") { string d = Path.Combine(cd, "wp_" + q[0]); Directory.CreateDirectory(d); int nf = 0; filmFree = free; filmCam = c; if (fill) { SnowLook.BenchSpread = true; StandIns(q[0], F(11), F(12), O.Snow.WindDeg); } yield return Filmed(lw != null && q.Length < 13 ? PassOver(lw, 9f) : Secs(6f), d, () => nf++); filmFree = false; SnowLook.BenchSpread = false; }
                    if (lw != null) SnowLook.LocalWinds.Remove(lw); ClearStandIns(); Set("today");
                }
                O.Snow.WindDeg = deg0; SnowLook.BenchWindMs = -1f; SnowLook.TreesIn = false;
            }
            if (parts.Contains("gw") && Arg("-flClip") != null)
            {   // GROUND WIND under the low hazy sun, judged in motion: the camera stands, the snow runs. The bench holds the wind: calm, a fresh wind, a gale
                yield return at("noon", dayS * 0.5f - turn * 0.5f); string cd = Path.GetFullPath(Arg("-flClip"));
                foreach (var c in new[] { Turned(o, "gosun", 180f), Turned(o, "gothr", 197f, 10f) }) // both in the accepted look: toward the sun, and the sun at the left third
                    foreach (var w in new[] { 0f, 7f, 14f })
                    {
                        SnowLook.BenchWindMs = w; yield return Stand(c); Set("hazebest+snowbest+colour2"); yield return Secs(2f); DayShot(c, "wind" + w.ToString("0"), "gw");
                        Say($"  gw {c.Name} wind held at {w:0} m/s, the sun is seen {SunPath.SunSeenNow:0.00}");
                        if (w > 0f) { string d = Path.Combine(cd, c.Name + "_" + w.ToString("0")); Directory.CreateDirectory(d); int nf = 0; yield return Filmed(Secs(6f), d, () => nf++); }
                        Set("today");
                    }
                SnowLook.BenchWindMs = -1f;
                {   // THE WIND TURNS AND RISES (the director: "Is it dynamic too?"). Nothing of the look is held here: the bench asks the GAME for its own change of weather
                    // (the mild day to a blizzard, the game's own 6 s blend) and turns the world's wind 90 degrees in the same 10 s. The blown snow, the plumes and the
                    // game's falling snow all read that one wind. (A wind written straight into the weather does not stay: the night scene writes it every frame.)
                    var c = Turned(o, "gothr", 197f, 10f); yield return Stand(c); Set("hazebest+snowbest+colour2"); float d0 = O.Snow.WindDeg; var k0 = O.Snow.Weather.Kind; float m0 = O.Snow.Weather.WindMs;
                    yield return Secs(2f); string d = Path.Combine(cd, "turn"); Directory.CreateDirectory(d); int nf = 0;
                    Rule(false); O.Snow.Weather.Set(O.Snow.Settings.weather, GE.Survival.Snow.WeatherKind.Blizzard);
                    yield return Filmed(TurnWind(d0, 10f), d, () => nf++); Say($"  gw turn: the world's wind from {d0:0} to {O.Snow.WindDeg:0} deg and from {m0:0.0} to {O.Snow.Weather.WindMs:0.0} m/s ({k0} to {O.Snow.Weather.Kind}); the look read {SnowLook.WindAt(new Vector3(0f, 0f, 1e6f)).magnitude:0.0} m/s; {nf} frames");
                    DayShot(c, "turned", "gw"); O.Snow.WindDeg = d0; O.Snow.Weather.Force(O.Snow.Settings.weather, k0); Rule(true); Set("today");
                }
                {   // A LOCAL WIND passes overhead (a stand-in for the searcher: 12 m across): the air is almost still, the source crosses 9 m in front of him in 9 s
                    var c = Turned(o, "gothr", 197f, 10f); SnowLook.BenchWindMs = 2f; yield return Stand(c); Set("hazebest+snowbest+colour2"); yield return Secs(2f);
                    var lw = new SnowLook.LocalWind { RadiusM = 6f, Ms = 16f }; SnowLook.LocalWinds.Add(lw);
                    string d = Path.Combine(cd, "local"); Directory.CreateDirectory(d); int nf = 0; yield return Filmed(PassOver(lw, 9f), d, () => nf++);
                    { var f2 = T.Camera.Cam.transform.forward; f2.y = 0f; lw.At = T.Player.transform.position + f2.normalized * 14f; } yield return Secs(1f); Time.timeScale = 0f; yield return Frames(3); DayShot(c, "local", "gw"); Time.timeScale = 1f;
                    SnowLook.LocalWinds.Remove(lw); SnowLook.BenchWindMs = -1f; Set("today"); Say($"  gw local: a 6 m source at 16 m/s passed; {nf} frames; {SnowLook.LocalWinds.Count} local winds left");
                }
                {   // THE WIND FIELD over the 128 m round the player: what the land does to the wind here, and its lee against the cold's own shelter (SnowRig.ShelterAt) at five places
                    var g = SnowLook.Ground; var wt = O.Snow.WindToward; var pp = T.Player.transform.position;
                    if (g != null)
                    {
                        float lo = 9f, hi = 0f, spill = 0f, lift = 0f, loose = 0f, hMin = 1e9f, hMax = -1e9f; int lee = 0, n = 0; Vector2 pLo = default, pHi = default, pSp = default;
                        for (float z = -62f; z <= 62f; z += 4f) for (float x = -62f; x <= 62f; x += 4f)
                        {
                            var r = WindField.At(g, wt, pp.x + x, pp.z + z); n++; if (r.Factor < 0.6f) lee++;
                            if (r.Factor < lo) { lo = r.Factor; pLo = new Vector2(pp.x + x, pp.z + z); } if (r.Factor > hi) { hi = r.Factor; pHi = new Vector2(pp.x + x, pp.z + z); }
                            if (r.Spill > spill) { spill = r.Spill; pSp = new Vector2(pp.x + x, pp.z + z); } lift = Mathf.Max(lift, r.Lift);
                            int gi = Mathf.Clamp(Mathf.RoundToInt((pp.x + x - g.Origin.x) / g.Cell), 0, g.Nx - 1), gj = Mathf.Clamp(Mathf.RoundToInt((pp.z + z - g.Origin.y) / g.Cell), 0, g.Nz - 1);
                            loose += g.LooseAt(gi, gj); float h = g.SurfaceAt(gi, gj); hMin = Mathf.Min(hMin, h); hMax = Mathf.Max(hMax, h);
                        }
                        Say($"  wind field here: speed factor {lo:0.00} to {hi:0.00}; {100f * lee / n:0}% of the ground in a lee (under 0.6); most spill {spill:0.00}, most lift {lift:0.00}; the ground spans {hMax - hMin:0.0} m of height; loose snow {100f * loose / n:0.0} cm on average; the drawn field took {SnowLook.LastFieldMs:0.0} ms (processor, once a window)");
                        var five = new[] { pLo, pHi, pSp, new Vector2(pp.x, pp.z), new Vector2(pp.x, pp.z) - wt * 20f }; var names = new[] { "deepest lee", "fastest", "most spill", "the player", "20 m upwind" };
                        for (int k = 0; k < 5; k++)
                        {
                            var r = WindField.At(g, wt, five[k].x, five[k].y); int gi = Mathf.Clamp(Mathf.RoundToInt((five[k].x - g.Origin.x) / g.Cell), 0, g.Nx - 1), gj = Mathf.Clamp(Mathf.RoundToInt((five[k].y - g.Origin.y) / g.Cell), 0, g.Nz - 1);
                            float sh = O.Snow.ShelterAt(new Vector3(five[k].x, g.SurfaceAt(gi, gj), five[k].y), 1f);
                            Say($"    {names[k]} ({five[k].x:0}, {five[k].y:0}): my wind factor {r.Factor:0.00} (lee = {1f - Mathf.Min(1f, r.Factor):0.00}); the cold's shelter there {sh:0.00}");
                        }
                    }
                    else Say("  wind field: no ground known to the look");
                }
            }
            if (parts.Contains("clip") && Arg("-flClip") != null)
            {   // a walk toward the sun through the trunks, the pick on. Frames only; the film is made outside and stays out of git
                yield return at("noon", dayS * 0.5f - turn * 0.5f); var c = Turned(o, "gosun", 180f); yield return Stand(c); // from open sunlit ground: the forest spot lies in the ridge's shadow at 12 degrees
                string cd = Path.GetFullPath(Arg("-flClip")); Directory.CreateDirectory(cd); Set("hazebest+snowbest+colour2"); yield return Frames(8); int fr = 0;
                yield return Filmed(Walk(180f, 12f), cd, () => fr++); yield return Filmed(Walk(250f, 8f), cd, () => fr++); yield return Filmed(Walk(20f, 6f), cd, () => fr++); Set("today"); Say($"  the clip: {fr} frames in {cd}");
            }
            if (parts.Contains("cost"))
            {
                yield return at("noon", dayS * 0.5f - turn * 0.5f); var c = Turned(f, "gfsun", 180f); yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
                var sets = new List<string> { "today", "today2", "haze+noshaft+softoff", "haze+march+softoff", "haze+softoff", "haze+noshaft", "haze+noshaft+softurp", "haze", "colour", "snowbest", "haze+snowbest", "haze+snowbest+colour", "haze+snowbest+colour2" };
                if (parts.Contains("shares")) { sets = new List<string> { "today", "today2", "haze+colour2", "haze+snowbest+colour2", "haze+snowbest+colour2+light", "haze+snowbest+colour2+noline", "haze+snowbest+colour2@7", "haze+snowbest+colour2@14" }; if (parts.Contains("levers")) foreach (var lv in SnowLevers) { var rest = new List<string>(SnowLevers); rest.Remove(lv); sets.Add("haze+colour2+" + string.Join("+", rest)); sets.Add("haze+colour2+light+" + string.Join("+", rest)); } } // each snow lever LEFT OUT of the full set: its share, full and light
                var got = new Dictionary<string, List<double>>(); foreach (var s in sets) got[s] = new List<double>();
                var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
                for (int round = 0; round < 7; round++)
                    foreach (var s in sets)
                    {
                        { int w = s.IndexOf('@'); SnowLook.BenchWindMs = w < 0 ? -1f : float.Parse(s.Substring(w + 1), Inv); Set(w < 0 ? s : s.Substring(0, w)); } yield return Frames(6); // "@14" = the wind held at 14 m/s: the ground wind's own cost
                        var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                        double ms = Draws(cam, rt, one, 30); cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                        if (round > 0) got[s].Add(ms);
                    }
                RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
                foreach (var s in sets) { var l = got[s]; l.Sort(); File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "haze_noon,{0},{1},{2:0.000},{3:0.000},{4:0.000}\n", c.Name, s, l[l.Count / 2], l[0], l[l.Count - 1])); Say($"  cost {s}: {l[l.Count / 2]:0.000} ms a draw (least {l[0]:0.000}, most {l[l.Count - 1]:0.000})"); }
            }
            c0.Paused = true; Rule(true); Set("today"); yield return Frames(5);
            int left = 0; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) foreach (var m in r.sharedMaterials) if (m && m.shader && m.shader.name.StartsWith("GE/Survival/Look/")) left++;
            Check(!ForestLook.Live && left == 0, $"switches off again: no look object, {left} materials left on a bench shader");
        }
        static IEnumerator AtTime(DayClock c0, string name, float t)
        {
            c0.Paused = true; c0.Set(t); Rule(true); MildDay(false); O.SetWeatherNow(WeatherKind.Snowfall); yield return Secs(12f);
            Say($"  {name}: clock {c0.Face}, daylight {c0.Light:0.00}, weather {O.Snow.Weather.Kind}, fog {RenderSettings.fogStartDistance:0} to {RenderSettings.fogEndDistance:0} m");
        }
        // parts (-flParts, comma): day = white day at gs1 (in the forest) and gs2 (open ground); trail = he walks a line four times, then once more half way; bliz = the day
        // blizzard, held; night = by one fire; cost = the timing (only when alone); clip = frames of a walk (-flClip folder)
        static IEnumerator Snow()
        {
            var parts = new HashSet<string>((Arg("-flParts") ?? "day").Split(',')); SnowLook.RowsADraw = 256; if (Arg("-flRows") != null) SnowLook.RowsADraw = int.Parse(Arg("-flRows")); /* the game copies 64 rows a draw and spreads the wind field over draws: -flRows 64 runs the bench that way */
            foreach (var n in new[] { "gs1", "gs2" }) if (!cams.ContainsKey(n)) { Check(false, "no camera " + n); yield break; }
            if (parts.Contains("day")) { yield return Pairs(cams["gs1"], "day"); yield return Pairs(cams["gs2"], "day"); }
            if (parts.Contains("cost")) yield return SnowCost(cams["gs1"], "day");
            if (parts.Contains("trail"))
            {
                var c = cams["gs2"]; yield return Stand(c);
                for (int k = 0; k < 2; k++) { yield return Walk(c.Yaw, 14f); yield return Walk(c.Yaw + 180f, 14f); }
                yield return Walk(c.Yaw + 180f, 5f); yield return Walk(c.Yaw, 1.5f); T.Camera.ResetView(c.Yaw); T.Camera.Pitch = c.Pitch; yield return Secs(3f);
                var at = T.Player.transform.position; Say($"  the trail: he stands at {at.x:0.0}, {at.z:0.0}");
                yield return Pairs(cams["gs2"], "trail", false);
                if (parts.Contains("clip") && Arg("-flClip") != null)
                {   // the clip: along the packed trail, then off it through fresh snow; the levers of the pick on. Frames only; the film is made outside and stays out of git
                    string cd = Path.GetFullPath(Arg("-flClip")); Directory.CreateDirectory(cd); bool on = Arg("-flClipSet") != "today"; Set(on ? "snowbest" : "today"); yield return Frames(8);
                    int f = 0; System.Func<IEnumerator, IEnumerator> film = null;
                    film = inner => Filmed(inner, cd, () => f++);
                    yield return film(Walk(c.Yaw, 12f)); yield return film(Walk(c.Yaw + 70f, 10f)); Set("today"); Say($"  the clip: {f} frames in {cd}");
                }
            }
            if (parts.Contains("c3"))
            {   // pass 3c: feet, forest midfield, open ground and a high wide look (no two places alike), each against today
                foreach (var nm in new[] { "gs3", "gs1", "go", "wide", "wide2" })
                {
                    if (!cams.ContainsKey(nm)) continue; yield return Stand(cams[nm]); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var s in new[] { "today", "snowbest+s3c", "snowbest+noline", "snowbest+bump1", "snowbest", "snowbest+bump3" }) { Set(s); yield return Frames(8); Shot(cams[nm], s, "c3"); }
                    Set("today"); Time.timeScale = 1f;
                }
            }
            if (parts.Contains("feet"))
            {   // pass 2: the grain seen close at his feet (gs3 looks down), by day and by the fire's light at night is in the night part
                if (cams.ContainsKey("gs3")) { yield return Stand(cams["gs3"]); Time.timeScale = 0f; yield return Frames(3); foreach (var s in new[] { "today", "s_kinds", "snowbest" }) { Set(s); yield return Frames(8); Shot(cams["gs3"], s, "feet"); } Set("today"); Time.timeScale = 1f; }
            }
            if (parts.Contains("wind") && Arg("-flClip") != null)
            {   // pass 2, GROUND WIND, judged in motion: the camera stands, the snow runs. A breeze (the bench holds the wind at 6 m/s: said on the clip) and the game's blizzard
                string cd = Path.GetFullPath(Arg("-flClip")); var c = cams["gs2"];
                foreach (var w in new[] { "breeze", "blizzard" })
                {
                    if (w == "blizzard") { Light(false, WeatherKind.Blizzard, true); yield return Secs(60f); SnowLook.BenchWindMs = -1f; } else SnowLook.BenchWindMs = 6f;
                    yield return Stand(c); Set("snowbest"); yield return Secs(2f); Say($"  wind clip {w}: the weather's wind {O.Snow.Weather.WindMs:0.0} m/s, held at {SnowLook.BenchWindMs:0.0} (-1 = not held)");
                    Shot(c, "snowbest", "wind_" + w); Set("today"); yield return Frames(4); Shot(c, "today", "wind_" + w); Set("snowbest"); yield return Frames(4);
                    string d = Path.Combine(cd, w); Directory.CreateDirectory(d); int f = 0; yield return Filmed(Secs(7f), d, () => f++); Say($"  wind clip {w}: {f} frames in {d}"); Set("today");
                }
                SnowLook.BenchWindMs = -1f; Rule(true);
            }
            if (parts.Contains("bliz")) { Light(false, WeatherKind.Blizzard, true); yield return Secs(60f); yield return Pairs(cams["gs2"], "blizzard"); yield return Pairs(cams["gs1"], "blizzard"); Rule(true); }
            if (parts.Contains("night"))
            {
                Light(true, WeatherKind.Snowfall, false); yield return Stand(cams["e"]); yield return Secs(50f); yield return Fire(cams["e"]); yield return Pairs(cams["g2"], "night"); yield return Pairs(cams["e"], "night");
                if (parts.Contains("cost")) yield return SnowCost(cams["g2"], "night");
            }
            Rule(true); Set("today"); yield return Frames(5);
            int left = 0; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) foreach (var m in r.sharedMaterials) if (m && m.shader && m.shader.name.StartsWith("GE/Survival/Look/")) left++;
            Check(!ForestLook.Live && left == 0 && SnowLook.Windows == 0, $"switches off again: no look object, {left} materials left on a bench shader, {SnowLook.Windows} snow windows left");
        }
        // runs a routine and takes a picture of the game's camera every frame of it (30 a second of game time)
        static IEnumerator TurnWind(float deg0, float secs)
        {
            float t0 = Time.time; while (Time.time - t0 < secs) { float k = (Time.time - t0) / secs; O.Snow.WindDeg = Mathf.Repeat(deg0 + 90f * k, 360f); yield return null; }
        }
        static IEnumerator PassOver(SnowLook.LocalWind lw, float secs)
        {
            var p = T.Player.transform.position; var cam = T.Camera.Cam.transform; var fwd = cam.forward; fwd.y = 0f; fwd.Normalize(); var right = cam.right; right.y = 0f; right.Normalize();
            float t0 = Time.time; while (Time.time - t0 < secs) { float k = (Time.time - t0) / secs; lw.At = p + fwd * 14f + right * Mathf.Lerp(-18f, 18f, k) + Vector3.up * 20f; yield return null; }
        }
        static bool filmFree; static Cam filmCam; // a clip from a free camera (a side view): held at its place for each filmed frame, then given back to the game
        static IEnumerator Filmed(IEnumerator inner, string folder, System.Func<int> next)
        {
            var st = new Stack<IEnumerator>(); st.Push(inner);
            while (st.Count > 0)
            {
                var e = st.Peek(); if (!e.MoveNext()) { st.Pop(); continue; } if (e.Current is IEnumerator deeper) { st.Push(deeper); continue; }
                var cam = T.Camera.Cam; var hdr = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.RGB111110Float); var plain = RenderTexture.GetTemporary(1280, 720, 0);
                Vector3 fp = default; Quaternion fr = default; float ff = 0f; if (filmFree) Aim(filmCam, out fp, out fr, out ff);
                var target = cam.targetTexture; cam.targetTexture = hdr; cam.Render(); cam.targetTexture = target; Graphics.Blit(hdr, plain);
                if (filmFree) { cam.transform.SetPositionAndRotation(fp, fr); cam.fieldOfView = ff; }
                RenderTexture.active = plain; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); RenderTexture.active = null;
                RenderTexture.ReleaseTemporary(hdr); RenderTexture.ReleaseTemporary(plain); File.WriteAllBytes(Path.Combine(folder, $"f{next():0000}.jpg"), tex.EncodeToJPG(92)); Object.DestroyImmediate(tex);
                yield return null;
            }
        }

        // ---------------- the cost ----------------
        // One camera's whole draw (culling, shadows, the opaque pass, post) into a 1920x1080 HDR target, n times, the GPU made to finish by reading one pixel back. Not the game's whole frame.
        // ---------------- THE WIND'S COST (the director, 1 Jan: "check wind cost before we move to next step") ----------------
        // Against off = today, 1920 x 1080, in the EDITOR (batch mode, not a built game), on this PC. Each draw is timed alone and made to FINISH (one pixel read back),
        // so a number is processor + graphics card + the wait between them. 5 rounds of 40 draws a row, rows taken in turn so a drift of the PC falls on all alike:
        // the median and the slowest twentieth (the 95th of 100) of the 200. A part's cost = the full gale row minus the row without that part.
        static void Timed(Camera cam, RenderTexture rt, Texture2D one, int n, List<double> into)
        {
            for (int k = 0; k < 3; k++) cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
            for (int k = 0; k < n; k++) { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); into.Add((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); }
            RenderTexture.active = null;
        }
        static void Pieces(int n, Vector3 mid, float windDeg)
        {   // n stand-in wall pieces (1 m long, 3 m high, 0.375 m thick: the real piece's size) laid as the walls of rooms 5 m apart round a place, half across the wind and half along it
            WindBlock.Own.Clear(); int side = Mathf.CeilToInt(Mathf.Sqrt(n / 8f)); int made = 0;
            for (int r = 0; r < side * side && made < n; r++)
            {
                float rx = mid.x + ((r % side) - (side - 1) * 0.5f) * 5f, rz = mid.z + ((r / side) - (side - 1) * 0.5f) * 5f;
                for (int k = 0; k < 8 && made < n; k++, made++)
                {   // a 2 x 2 m room: two pieces a side
                    int sd = k / 2; float o = (k % 2) - 0.5f; var p = sd == 0 ? new Vector3(rx + o, 0f, rz - 1f) : sd == 1 ? new Vector3(rx + o, 0f, rz + 1f) : sd == 2 ? new Vector3(rx - 1f, 0f, rz + o) : new Vector3(rx + 1f, 0f, rz + o);
                    p.y = Y(p.x, p.z) + 1.3f; WindBlock.Own.Add(WindBox.Make(p, sd < 2 ? new Vector3(1f, 3.4f, 0.375f) : new Vector3(0.375f, 3.4f, 1f), 0f));
                }
            }
            WindBlock.Touch();
        }
        static IEnumerator WindCost(System.Func<string, float, IEnumerator> at, float noonT)
        {
            yield return at("noon", noonT); float deg0 = O.Snow.WindDeg; const string look = "hazebest+snowbest+colour2";
            Say("THE WIND'S COST: editor in batch mode (NOT a built game), 1920 x 1080, this PC only. ms a draw, each draw finished before the next. 'off' = today, every switch off.");
            // rows: name, set, wind m/s (-1 = the weather's own), local wind, parts left out, blockers (0 = the blocker rule off)
            var rows = new List<(string n, string set, float ms, bool local, int skip, int boxes)>
            {
                ("off", "today", -1f, false, 0, 0), ("off again", "today2", -1f, false, 0, 0),
                ("look, calm (1 m/s)", look, 1f, false, 0, 0), ("look, fresh wind (7 m/s)", look, 7f, false, 0, 0), ("look, gale (14 m/s)", look, 14f, false, 0, 0),
                ("calm + one local wind", look, 1f, true, 0, 0), ("fresh + one local wind", look, 7f, true, 0, 0), ("gale + one local wind", look, 14f, true, 0, 0),
                ("gale without the sheet", look, 14f, false, 1, 0), ("gale without the near plumes", look, 14f, false, 2, 0), ("gale without the streamers", look, 14f, false, 4, 0), ("gale without the far plumes", look, 14f, false, 8, 0),
                ("gale, nothing of the wind drawn", look, 14f, false, 15, 0), ("fresh without the sheet", look, 7f, false, 1, 0), ("fresh without the streamers", look, 7f, false, 4, 0),
                ("gale with a blocker map (100 pieces)", look, 14f, false, 0, 100),
            };
            var places = new[] { new Cam { Name = "gwcflat", X = 70f, Z = -1094f, Yaw = 185f, Pitch = 3f }, new Cam { Name = "gwcslope", X = 204f, Z = -1180f, Yaw = 190f, Pitch = 8f } };
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
            foreach (var c in places)
            {
                yield return Stand(c); Set(look); SnowLook.BenchWindMs = 14f; yield return Secs(3f); Time.timeScale = 0f; yield return Frames(3);
                var pp = T.Player.transform.position; var lw = new SnowLook.LocalWind { RadiusM = 6f, Ms = 16f, HeightM = 6f, At = pp + Quaternion.Euler(0f, c.Yaw, 0f) * Vector3.forward * 14f };
                Say($" PLACE {c.Name}: x {pp.x:0} z {pp.z:0}, looking {c.Yaw:0} deg");
                var got = new List<double>[rows.Count]; for (int k = 0; k < rows.Count; k++) got[k] = new List<double>();
                var stats = new string[rows.Count];
                for (int round = 0; round < 6; round++)
                    for (int k = 0; k < rows.Count; k++)
                    {
                        var r = rows[k]; SnowLook.BenchWindMs = r.ms; SnowLook.BenchSkip = r.skip; Set(r.set);
                        if (r.local) SnowLook.LocalWinds.Add(lw);
                        bool on = r.boxes > 0; if (on) Pieces(r.boxes, pp, O.Snow.WindDeg); else if (WindBlock.Own.Count > 0) { WindBlock.Own.Clear(); WindBlock.Touch(); } if (WindBlock.On != on) { WindBlock.On = on; WindBlock.Touch(); }
                        yield return Frames(6);
                        var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                        if (round == 0) { var warm = new List<double>(); Timed(cam, rt, one, 10, warm); } else Timed(cam, rt, one, 40, got[k]);
                        cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                        if (round == 1) { yield return null; stats[k] = string.Format(Inv, "editor's own counter after a frame: {0} draw calls, {1} set-pass, {2} k triangles", UnityStats.drawCalls, UnityStats.setPassCalls, UnityStats.triangles / 1000); }
                        if (r.local) SnowLook.LocalWinds.Remove(lw);
                    }
                double off = 0;
                for (int k = 0; k < rows.Count; k++)
                {
                    var l = got[k]; l.Sort(); double med = l[l.Count / 2], p95 = l[Mathf.Min(l.Count - 1, (int)(l.Count * 0.95f))]; if (k == 0) off = med;
                    File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "wind,{0},{1},{2:0.000},{3:0.000},{4:0.000},{5}\n", c.Name, rows[k].n, med, l[0], p95, l.Count));
                    Say(string.Format(Inv, "  wcost {0} | {1}: median {2:0.000} ms, slowest twentieth {3:0.000} ms, least {4:0.000} ms ({5:+0.000;-0.000} against off) | {6}", c.Name, rows[k].n, med, p95, l[0], med - off, stats[k]));
                }
                // THE PROCESSOR'S SHARE, each timed alone at this place
                Set(look); SnowLook.BenchWindMs = 14f; SnowLook.BenchSkip = 0; WindBlock.On = false; WindBlock.Own.Clear(); WindBlock.Touch(); yield return Frames(6);
                var fm = new List<float>(); for (int k = 0; k < 9; k++) { SnowLook.BenchRefill(); fm.Add(SnowLook.LastFieldMs); } fm.Sort();
                Say(string.Format(Inv, "  wcost {0} | the field made again for one camera's window (64 x 64 points): median {1:0.00} ms, most {2:0.00} ms of 9. It is made when the window moves 4 m or the wind turns, not every frame. Last window copy {3:0.00} ms, last tracks pass {4:0.00} ms.", c.Name, fm[4], fm[8], SnowLook.LastWindowMs, SnowLook.LastFeetMs));
                {
                    var g = SnowLook.Ground; var wt = O.Snow.WindToward; const int N = 20000; float sum = 0f;
                    long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); for (int k = 0; k < N; k++) sum += WindField.At(g, wt, pp.x + ((k * 37) % 101 - 50) * 0.6f, pp.z + ((k * 53) % 103 - 51) * 0.6f).Factor;
                    double q1 = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1e6 / System.Diagnostics.Stopwatch.Frequency / N;
                    t0 = System.Diagnostics.Stopwatch.GetTimestamp(); for (int k = 0; k < N; k++) sum += SnowLook.WindAt(new Vector3(pp.x + ((k * 37) % 101 - 50) * 0.6f, pp.y, pp.z + ((k * 53) % 103 - 51) * 0.6f)).x;
                    double q2 = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1e6 / System.Diagnostics.Stopwatch.Frequency / N;
                    Say(string.Format(Inv, "  wcost {0} | one WindField.At query: {1:0.00} microseconds; one SnowLook.WindAt (the field + trunks + local winds, no blockers): {2:0.00} microseconds (mean of {3}; check sum {4:0})", c.Name, q1, q2, N, sum));
                }
                foreach (int n in new[] { 10, 100, 300 })
                {   // THE BLOCKERS, on only for these lines: the map's processor pass, and one query, with n pieces near
                    WindBlock.On = true; Pieces(n, pp, O.Snow.WindDeg); yield return Frames(3);
                    var cm = new List<float>(); for (int k = 0; k < 5; k++) { SnowLook.BenchRefill(); cm.Add(SnowLook.LastCoverMs); } cm.Sort();
                    var g = SnowLook.Ground; var wt = O.Snow.WindToward; const int N = 4000; float sum = 0f;
                    long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); for (int k = 0; k < N; k++) sum += WindBlock.At(g, wt, pp.x + ((k * 37) % 101 - 50) * 0.4f, pp.z + ((k * 53) % 103 - 51) * 0.4f).Share;
                    double q1 = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1e6 / System.Diagnostics.Stopwatch.Frequency / N;
                    Say(string.Format(Inv, "  wcost {0} | blockers, {1} pieces ({2} in the world's list): the drawn map's pass median {3:0.0} ms, most {4:0.0} ms of 5, for {5} points asked; one WindBlock.At query {6:0.00} microseconds (check sum {7:0})", c.Name, n, WindBlock.Boxes.Count, cm[2], cm[4], SnowLook.LastCoverPoints, q1, sum));
                    {   // AS THE GAME RUNS IT (after run wc1): the work spread over draws. One wall placed among the n, then taken away; the whole map over again (the wind turned); the field over again.
                        var cam2 = Aim(c, out _, out _, out _); var tg2 = cam2.targetTexture; cam2.targetTexture = rt; SnowLook.BenchSpread = true;
                        for (int k = 0; k < 4; k++) cam2.Render();
                        var wall = WindBox.Make(new Vector3(pp.x + 2.5f, Y(pp.x + 2.5f, pp.z + 2.5f) + 1.3f, pp.z + 2.5f), new Vector3(1f, 3.4f, 0.375f), 0f);
                        string line = "";
                        for (int act = 0; act < 4; act++)
                        {
                            SnowLook.BenchStepReset(); float touch = 0f;
                            if (act == 0) { WindBlock.Own.Add(wall); WindBlock.Touch(); touch = WindBlock.LastTouchMs; }
                            else if (act == 1) { WindBlock.Own.RemoveAt(WindBlock.Own.Count - 1); WindBlock.Touch(); touch = WindBlock.LastTouchMs; }
                            else if (act == 2) SnowLook.BenchMapAgain(); else SnowLook.BenchFieldAgain();
                            int draws = 0; do { cam2.Render(); draws++; } while (SnowLook.PendingFor(cam2) && draws < 4000);
                            line += string.Format(Inv, " [{0}: list {1:0.000} ms, then {2} draws with work, the heaviest {3:0.00} ms{4}]", act == 0 ? "one wall placed" : act == 1 ? "it is removed" : act == 2 ? "whole map again" : "field again", touch, SnowLook.LastSteps, SnowLook.LastStepMs, draws >= 4000 ? ", NOT DONE in 4000 draws" : "");
                        }
                        SnowLook.BenchSpread = false; cam2.targetTexture = tg2;
                        Say(string.Format(Inv, "  wcost {0} | spread over draws ({1:0.0} ms a draw allowed), {2} pieces:{3}", c.Name, SnowLook.StepMs, n, line));
                    }
                }
                WindBlock.Own.Clear(); WindBlock.On = true; WindBlock.Touch(); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
            }
            RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); O.Snow.WindDeg = deg0;
            Say(string.Format(Inv, " graphics card: {0} ({1} MB); processor: {2} ({3} threads)", SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize, SystemInfo.processorType, SystemInfo.processorCount));
        }
        static double Draws(Camera cam, RenderTexture rt, Texture2D one, int n)
        {
            for (int k = 0; k < 3; k++) cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
            var sw = System.Diagnostics.Stopwatch.StartNew(); for (int k = 0; k < n; k++) cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); sw.Stop(); RenderTexture.active = null;
            return sw.Elapsed.TotalMilliseconds / n;
        }
        static IEnumerator NightCost(Cam c, int w, int h)
        {
            yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
            var sets = new List<string> { "today", "today2", "nodepth", "control", "airglow", "airshafts", "fireshadow", "airsnow", "airglow+airshafts+fireshadow", "airglow+airshafts+fireshadow+airsnow" };
            var got = new Dictionary<string, List<double>>(); foreach (var s in sets) got[s] = new List<double>();
            var rp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline; var dp = rp.GetType().GetProperty("supportsCameraDepthTexture"); bool depthWas = (bool)dp.GetValue(rp);
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
            for (int round = 0; round < 9; round++)
                foreach (var s in sets)
                {
                    Set(s == "nodepth" ? "today" : s); dp.SetValue(rp, s == "nodepth" ? false : depthWas); yield return Frames(5); // nodepth: today's picture with the render asset's depth texture off (in memory, put back below)
                    var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                    double ms = Draws(cam, rt, one, 30); cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                    if (round > 0) got[s].Add(ms);
                }
            dp.SetValue(rp, depthWas); RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
            foreach (var s in sets) { var l = got[s]; l.Sort(); File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "night,{0},{1}x{2},{3},{4:0.000},{5:0.000},{6:0.000}\n", c.Name, w, h, s, l[l.Count / 2], l[0], l[l.Count - 1])); }
            Say($"  night cost {w}x{h}: depth texture was {(depthWas ? "on" : "off")} in the render asset {rp.name}; today {got["today"][4]:0.000} ms, without depth {got["nodepth"][4]:0.000} ms");
        }
        static IEnumerator Cost(Cam c, string state)
        {
            yield return Stand(c); Time.timeScale = 0f; yield return Frames(3);
            var sets = new List<string> { "today", "today2", "control" }; sets.AddRange(Levers); sets.Add("best");
            var got = new Dictionary<string, List<double>>(); foreach (var s in sets) got[s] = new List<double>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.RGB111110Float); var one = new Texture2D(1, 1, TextureFormat.RGB24, false);
            for (int round = 0; round < 7; round++)
                foreach (var s in sets)
                {
                    Set(s); yield return Frames(5);
                    var cam = Aim(c, out var pos, out var rot, out float fov); var target = cam.targetTexture; cam.targetTexture = rt;
                    double ms = Draws(cam, rt, one, 30); cam.targetTexture = target; cam.transform.SetPositionAndRotation(pos, rot); cam.fieldOfView = fov;
                    if (round > 0) got[s].Add(ms); // the first round warms the shaders' variants
                }
            RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); SnowLook.BenchWindMs = -1f; Set("today"); yield return Frames(4); Time.timeScale = 1f;
            foreach (var s in sets) { var l = got[s]; l.Sort(); File.AppendAllText(Path.Combine(dir, "cost.csv"), string.Format(Inv, "{0},{1},{2},{3:0.000},{4:0.000},{5:0.000}\n", state, c.Name, s, l[l.Count / 2], l[0], l[l.Count - 1])); }
            Say($"  cost {state} {c.Name}: today {got["today"][3]:0.000} ms, best {got["best"][3]:0.000} ms a draw (median of 6 rounds of 30)");
        }

        // ---------------- the fire ----------------
        static IEnumerator Fire(Cam c)
        {
            var rig = Object.FindAnyObjectByType<WoodFireRig>(); if (!rig || !rig.Ready) { Check(false, "no wood fire rig"); yield break; }
            // a place in front of the camera with no trunk within 2 m: a fire is not laid against a tree
            var forest = T.Gen.Valley.Forest; Vector3 at = default; float bestD = -1f;
            for (float f = 5f; f <= 8f; f += 0.5f) for (float r = -2.5f; r <= 2.5f; r += 0.5f)
            {
                var p = new Vector3(c.X, 0f, c.Z) + Quaternion.Euler(0f, c.Yaw, 0f) * new Vector3(r, 0f, f); float near = 9f;
                foreach (var t in forest.Near(p.x, p.z, 4f)) near = Mathf.Min(near, (t.Pos - new Vector2(p.x, p.z)).magnitude);
                // and no trunk standing between the camera and the fire
                var c2 = new Vector2(c.X, c.Z); var p2 = new Vector2(p.x, p.z); var mid = (c2 + p2) * 0.5f;
                foreach (var t in forest.Near(mid.x, mid.y, 6f)) { float u = Mathf.Clamp01(Vector2.Dot(t.Pos - c2, p2 - c2) / (p2 - c2).sqrMagnitude); near = Mathf.Min(near, (t.Pos - (c2 + (p2 - c2) * u)).magnitude * 1.6f); }
                near -= 0.15f * Mathf.Abs(r) + 0.1f * (f - 5f); if (near > bestD) { bestD = near; at = p; }
            }
            at.y = Y(at.x, at.z) + 0.05f;
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log", "log" }; WoodPiece first = null;
            for (int k = 0; k < lay.Length; k++)
            {
                var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k); var up = Vector3.up * 0.04f * k;
                var p = rig.W.Make(lay[k], 0.12f, at - d + up, at + d + up); rig.W.Pieces.Add(p); first ??= p;
            }
            Say($"  the fire at {at}: {rig.W.Light(first, first.Mid, true)}"); yield return Secs(45f);
        }

        // ---------------- the run ----------------
        // LOOK-STOPS-1 (2 Jan 2027): the walking freezes. The switches are the -mySwitches file's own (his play set): the bench throws none. He is slid straight
        // out through the forest at a run's speed (-flSpeed, 6 m/s) for -flM metres (500), the game's own camera draws each frame into a 1920 x 888 picture (batch has
        // no window: without this no camera would draw and the camera hook would never run), and every frame's real time is kept beside the parts of the look's work.
        //   -flFeetOld   the trees' feet the old way (all in the swap's draw): the BEFORE run          -flYaw n   the way (else the way with the most trees)
        //   -flParts walk,still   (both by default)
        static IEnumerator RealSecs(float s) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < t + s) yield return null; }
        static IEnumerator Stops()
        {
            var parts = new HashSet<string>((Arg("-flParts") ?? "walk,still").Split(','));
            Time.captureFramerate = 0; SnowLook.FeetAside = ForestLook.ScanSpread = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-flFeetOld") < 0; ForestLook.Ensure();
            var view = DeadForestView.I; var cam = T.Camera.Cam; var hull = T.Player.transform.position;
            Say($"LOOK-STOPS-1: he wakes at {hull.x:0.0}, {hull.z:0.0}; seed {T.Seed}; the trees' feet {(SnowLook.FeetAside ? "BESIDE the game (the mend)" : "THE OLD WAY, in the swap's draw")}; rows a draw {SnowLook.RowsADraw}; look object {(ForestLook.Live ? "made" : "NOT MADE")}");
            Say($"  switches on: snow form {SnowLook.Form}, blue {SnowLook.Blue}, kinds {SnowLook.Kinds}, contact {SnowLook.Contact}, tracks {SnowLook.Tracks}, sparkle {SnowLook.Sparkle}, blown {SnowLook.Blown}, fire {SnowLook.Fire}, wells {SnowLook.Wells}, drifts {SnowLook.Drifts}, relief {SnowLook.Relief}; haze {SunPath.Haze}, colour {SunPath.Colour}; air glow {ForestLook.AirGlow}, shafts {ForestLook.AirShafts}, fire shadow {ForestLook.FireShadow}");
            var rt = RenderTexture.GetTemporary(1920, 888, 24, RenderTextureFormat.RGB111110Float); var target0 = cam.targetTexture;
            System.Action draw = () => { cam.targetTexture = rt; cam.Render(); cam.targetTexture = target0; };
            { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < t + 20f) { draw(); yield return null; } }
            float m = float.TryParse(Arg("-flM"), NumberStyles.Float, Inv, out float mm) ? mm : 500f, speed = float.TryParse(Arg("-flSpeed"), NumberStyles.Float, Inv, out float sp) ? sp : 6f;
            float way = 0f; int most = -1;
            if (float.TryParse(Arg("-flYaw"), NumberStyles.Float, Inv, out float gy)) way = gy;
            else for (int a = 0; a < 360; a += 15)
            {   // the way with the most trees along it, water counted against it (the office's LagMeter picks its way the same)
                var dd = Quaternion.Euler(0f, a, 0f) * Vector3.forward; int n = 0; bool wet = false;
                for (float s = 0f; s <= m; s += 10f)
                {
                    var p = hull + dd * s; if (T.Gen.Valley.WaterWithin(p.x, p.z, 1f)) wet = true;
                    int i0 = Mathf.FloorToInt(p.x / DeadForest.CellM), j0 = Mathf.FloorToInt(p.z / DeadForest.CellM);
                    if (view && view.Forest != null) for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) if (view.Forest.TreeInCell(new Vector2Int(i0 + i, j0 + j), out _)) n++;
                }
                if (wet) n /= 4; if (n > most) { most = n; way = a; }
            }
            var d = Quaternion.Euler(0f, way, 0f) * Vector3.forward; T.Camera.ResetView(way);
            if (parts.Contains("still"))
            {   // THE SAME PICTURE: one place in the forest, time held; the window made from nothing the old way, then with the mend; the two pictures and the two feet maps set side by side
                var mid = hull + d * Mathf.Min(m * 0.5f, 60f); /* taken BEFORE the walk: by the walk's end the game's clock has reached night */ T.Player.Place(mid, way); T.Camera.ResetView(way);
                { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < t + 8f) { draw(); yield return null; } }
                float ts0 = Time.timeScale; Time.timeScale = 0f; yield return Frames(3); bool aside0 = SnowLook.FeetAside, spread0 = ForestLook.ScanSpread; var gc = new Cam { Name = "gstop" }; var hash = new string[2]; var png = new string[2];
                for (int k = 0; k < 2; k++)
                {
                    SnowLook.FeetAside = ForestLook.ScanSpread = k == 1; SnowLook.BenchRemake(); int n = 0;
                    for (; n < 2000; n++) { draw(); yield return null; if (n > 4 && !SnowLook.PendingFor(cam)) break; }
                    for (int q = 0; q < 6; q++) { draw(); yield return null; }
                    hash[k] = SnowLook.BenchFeetHash(cam); string set = k == 0 ? "feet_old_way" : "feet_mended"; Shot(gc, set, "stops"); png[k] = Path.Combine(dir, $"stops_gstop_{set}.png");
                    Say($"  STILL {set}: window whole after {n} draws; feet map: {hash[k]}; {SnowLook.StopFeetTrees} trees");
                }
                SnowLook.FeetAside = aside0; ForestLook.ScanSpread = spread0; Time.timeScale = ts0;
                var ta = new Texture2D(2, 2); ta.LoadImage(File.ReadAllBytes(png[0])); var tb = new Texture2D(2, 2); tb.LoadImage(File.ReadAllBytes(png[1])); var pa = ta.GetPixels32(); var pb = tb.GetPixels32(); int diff = 0, worst = 0;
                for (int k = 0; k < pa.Length && k < pb.Length; k++) { int dk = Mathf.Max(Mathf.Abs(pa[k].r - pb[k].r), Mathf.Max(Mathf.Abs(pa[k].g - pb[k].g), Mathf.Abs(pa[k].b - pb[k].b))); if (dk > 0) { diff++; worst = Mathf.Max(worst, dk); } }
                Object.DestroyImmediate(ta); Object.DestroyImmediate(tb);
                Check(hash[0] == hash[1] && !hash[0].StartsWith("no"), "the feet map is the same number for number, old way and mended");
                Check(pa.Length == pb.Length && diff == 0, $"the picture is the same in every pixel, old way and mended ({diff} of {pa.Length} differ, the most by {worst} of 255)");
            }
            if (parts.Contains("day"))
            {   // THE SAME PICTURE BY DAY, AFTER A REAL RE-CENTRING: for this run only the game's clock is held at noon (his switches untouched); he is stepped toward a place with trees' feet 5 to 15 m ahead until the window re-centres, then stands; stills 2 and 30 draws after the swap, the old way and mended
                var c = O.Clock; Say($"  DAY PAIR: the clock was at {c.T:0} s ({(c.Night ? "night" : "day")}); for this run only it is held at noon ({DayClock.DayS(c.S) * 0.5f:0} s of a {DayClock.DayS(c.S):0} s day)"); c.Paused = true; c.Set(DayClock.DayS(c.S) * 0.5f);
                var near = new List<ForestTree>(); System.Func<Vector3, int> ahead = at => { int n = 0; near.Clear(); if (view) view.Near(at.x, at.z, 16f, near); foreach (var t in near) { var v = new Vector3(t.Pos.x - at.x, 0f, t.Pos.y - at.z); float r = v.magnitude; if (r >= 5f && r <= 15f && Vector3.Angle(v, d) < 28f) n++; } return n; };
                Vector3 best = hull + d * 60f; int bestN = -1; for (float s1 = 50f; s1 <= 200f; s1 += 2f) { var p = hull + d * s1; if (T.Gen.Valley.WaterWithin(p.x, p.z, 8f)) continue; int n = Mathf.Min(ahead(p), ahead(p - d * 1.5f)); n = Mathf.Min(n, ahead(p + d * 1.5f)); if (n > bestN) { bestN = n; best = p; } }
                float ts0 = Time.timeScale; bool aside0 = SnowLook.FeetAside, spread0 = ForestLook.ScanSpread; var gc = new Cam { Name = "gday" }; var png = new string[4]; var hash = new string[2]; var stood = new Vector3[2];
                for (int k = 0; k < 2; k++)
                {
                    SnowLook.FeetAside = ForestLook.ScanSpread = k == 1; /* the game's time is held from the first pass on: the falling snow and his pose must not move between the two */ if (k == 0) T.Player.Place(best, way); T.Camera.ResetView(way); /* he stands at the place; the window is then told to re-centre on the camera there, by the same spread copy and swap as when he walks 24 m from its middle */
                    if (k == 0) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < t + 4f || SnowLook.PendingFor(cam)) { draw(); yield return null; } }
                    else while (SnowLook.PendingFor(cam)) { draw(); yield return null; }
                    Time.timeScale = 0f; yield return Frames(3); for (int q = 0; q < 6; q++) { draw(); yield return null; }
                    float gone = 0f; SnowLook.BenchRecentreNow = true; yield return null; draw(); bool began = SnowLook.PendingFor(cam) && !SnowLook.BenchRecentreNow;
                    stood[k] = T.Player.transform.position; int waited = 0; SnowLook.StopReset(); bool swapped = false;
                    for (; waited < 2000 && !swapped; waited++) { yield return null; SnowLook.StopReset(); draw(); swapped = SnowLook.StopSwaps > 0; }
                    string set = k == 0 ? "old_way" : "mended";
                    draw(); yield return null; draw(); Shot(gc, set + "_2_after", "stops"); png[k * 2] = Path.Combine(dir, $"stops_gday_{set}_2_after.png");
                    for (int q = 0; q < 28; q++) { yield return null; draw(); }
                    Shot(gc, set + "_30_after", "stops"); png[k * 2 + 1] = Path.Combine(dir, $"stops_gday_{set}_30_after.png"); hash[k] = SnowLook.BenchFeetHash(cam);
                    Say($"  DAY {set}: standing ({gone:0} m moved), re-centring begun {began}, swapped in {swapped} after {waited} draws standing; he stands at {stood[k].x:0.00}, {stood[k].z:0.00}; trees 5 to 15 m ahead {ahead(stood[k])}; clock {c.T:0} s {(c.Night ? "night" : "day")}; feet map: {hash[k]}; {SnowLook.StopFeetTrees} trees");
                    Check(began && swapped, $"{set}: the window re-centred as he stepped, and was swapped in");
                }
                SnowLook.FeetAside = aside0; ForestLook.ScanSpread = spread0; Time.timeScale = ts0;
                Check(hash[0] == hash[1] && !hash[0].StartsWith("no"), "day: the feet map is the same number for number, old way and mended");
                for (int q = 0; q < 2; q++)
                {
                    var ta = new Texture2D(2, 2); ta.LoadImage(File.ReadAllBytes(png[q])); var tb = new Texture2D(2, 2); tb.LoadImage(File.ReadAllBytes(png[2 + q])); var pa = ta.GetPixels32(); var pb = tb.GetPixels32(); int diff = 0, worst = 0, x0 = int.MaxValue, x1 = -1, y0 = int.MaxValue, y1 = -1;
                    for (int k = 0; k < pa.Length && k < pb.Length; k++) { int dk = Mathf.Max(Mathf.Abs(pa[k].r - pb[k].r), Mathf.Max(Mathf.Abs(pa[k].g - pb[k].g), Mathf.Abs(pa[k].b - pb[k].b))); if (dk > 0) { diff++; worst = Mathf.Max(worst, dk); int x = k % ta.width, y = ta.height - 1 - k / ta.width; x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); } }
                    Check(pa.Length == pb.Length && diff == 0, $"day, {(q == 0 ? 2 : 30)} draws after the swap: the picture is the same in every pixel, old way and mended ({diff} of {pa.Length} differ, the most by {worst} of 255{(diff > 0 ? $", inside x {x0}-{x1}, y {y0}-{y1} from the top left" : "")})");
                    Object.DestroyImmediate(ta); Object.DestroyImmediate(tb);
                }
            }
            if (parts.Contains("walk"))
            {
                Say($"  {m:0} m straight out at {way:0} degrees ({most} trees counted along it), slid at {speed:0.0} m/s, picture 1920 x 888");
                var all = new List<float>(); var lines = new List<string>(); var swapCam = new List<float>(); var swapFrame = new List<float>(); var csv = new System.Text.StringBuilder("frame,ms,walked_m,x,z,draw_ms,camera_hook_ms,haze_ms,snow_ms,copy_ms,feet_in_draw_ms,feet_beside_ms,swaps,feet_trees,scan_ms,scan_changed,scan_renderers,ground_mats\n");
                int over100 = 0, over50 = 0, over100Swap = 0, scans = 0, scanChangedAll = 0, scanChangedMax = 0, swaps = 0; float scanMax = 0f, scanSum = 0f, scanMaxWithChange = 0f, done = 0f, lastStop = -1f; double drawSum = 0;
                long prev = System.Diagnostics.Stopwatch.GetTimestamp(); ForestLook.StopReset(); int lastScan = ForestLook.Live ? ForestLook.Live.ScanFrame : 0;
                while (done < m)
                {
                    yield return null;
                    long now = System.Diagnostics.Stopwatch.GetTimestamp(); float ms = (now - prev) * 1000f / System.Diagnostics.Stopwatch.Frequency; prev = now;
                    // this frame's time holds: the game's own frame, then the draw below of the frame BEFORE. The parts read now are that draw's.
                    var L = ForestLook.Live; bool scan = L && L.ScanFrame != lastScan; if (scan) { lastScan = L.ScanFrame; scans++; scanChangedAll += L.ScanChanged; scanChangedMax = Mathf.Max(scanChangedMax, L.ScanChanged); scanMax = Mathf.Max(scanMax, L.ScanStepMs); scanSum += L.ScanMs; if (L.ScanChanged > 0) scanMaxWithChange = Mathf.Max(scanMaxWithChange, L.ScanMs); }
                    all.Add(ms); var at = T.Player.transform.position; bool swap = SnowLook.StopSwaps > 0;
                    if (swap) { swaps += SnowLook.StopSwaps; swapCam.Add(ForestLook.StopPerCamMs); swapFrame.Add(ms); }
                    if (ms > 50f) over50++; if (ms > 100f) { over100++; if (swap) over100Swap++; }
                    string row = string.Format(Inv, "{0},{1:0.0},{2:0.0},{3:0.0},{4:0.0},{5:0.0},{6:0.00},{7:0.00},{8:0.00},{9:0.00},{10:0.00},{11:0.00},{12},{13},{14:0.00},{15},{16},{17}", Time.frameCount, ms, done, at.x, at.z, lastDrawMs, ForestLook.StopPerCamMs, ForestLook.StopHazeMs, SnowLook.StopCamMs, SnowLook.StopCopyMs, SnowLook.StopFeetMs, SnowLook.StopFeetAsideMs, SnowLook.StopSwaps, SnowLook.StopFeetTrees, scan ? L.ScanMs : 0f, scan ? L.ScanChanged : 0, scan ? L.ScanRenderers : 0, L ? L.GroundMats : 0);
                    if (ms > 33f || swap || (scan && L.ScanChanged > 0)) csv.AppendLine(row + "," + PartsNow());
                    if (ms > 100f)
                    {
                        lines.Add($"   stop {over100}: {ms:0} ms, walked {done:0.0} m{(lastStop >= 0f ? $" ({done - lastStop:0.0} m after the last)" : "")}, at {at.x:0.0}, {at.z:0.0}: the draw {lastDrawMs:0} ms; the look's camera hook {ForestLook.StopPerCamMs:0.0} ms (snow {SnowLook.StopCamMs:0.0}: window copy and swap {SnowLook.StopCopyMs:0.0}, of it the trees' feet {SnowLook.StopFeetMs:0.0} for {SnowLook.StopFeetTrees} trees; haze {ForestLook.StopHazeMs:0.0}); PARTS: {PartsNow()}; blockers {SnowLook.StopBoxes}; window swapped in {(swap ? "YES" : "no")}; material look this frame {(scan ? $"{L.ScanMs:0.0} ms, {L.ScanChanged} changed of {L.ScanRenderers} renderers" : "none")}");
                        lastStop = done;
                    }
                    ForestLook.StopReset();
                    done += speed * Mathf.Min(ms * 0.001f, 0.25f); T.Player.Place(hull + d * done, way);
                    long t1 = System.Diagnostics.Stopwatch.GetTimestamp(); draw(); lastDrawMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t1) * 1000f / System.Diagnostics.Stopwatch.Frequency; drawSum += lastDrawMs;
                }
                all.Sort(); float Q(float q) => all[Mathf.Clamp(Mathf.RoundToInt(q * (all.Count - 1)), 0, all.Count - 1)];
                Say($"  FRAMES while he went {m:0} m: {all.Count}; middle {Q(0.5f):0.0} ms, 95 in 100 under {Q(0.95f):0.0}, 99 in 100 under {Q(0.99f):0.0}, slowest {all[all.Count - 1]:0}; the draw alone {drawSum / all.Count:0.0} ms on average");
                Say($"  FRAMES OVER 100 MS: {over100} (over 50 ms: {over50}); of the {over100}, {over100Swap} were a frame in which a snow window was swapped in");
                swapCam.Sort(); swapFrame.Sort();
                Say($"  SNOW WINDOW SWAPS: {swaps}; the look's camera hook in those draws: {(swapCam.Count > 0 ? $"least {swapCam[0]:0.0} ms, middle {swapCam[swapCam.Count / 2]:0.0}, most {swapCam[swapCam.Count - 1]:0.0}" : "none")}; those frames whole: {(swapFrame.Count > 0 ? $"least {swapFrame[0]:0}, middle {swapFrame[swapFrame.Count / 2]:0}, most {swapFrame[swapFrame.Count - 1]:0} ms" : "none")}");
                Say($"  MATERIAL LOOKS (every 2 s, {(ForestLook.ScanSpread ? $"read {ForestLook.ScanAFrame} renderers a frame" : "read at once, the old way")}): {scans}; a whole look {(scans > 0 ? scanSum / scans : 0f):0.00} ms on average; the most in ONE frame {scanMax:0.00} ms; longest of those that changed a material {scanMaxWithChange:0.00} ms; materials changed in all {scanChangedAll}, most in one look {scanChangedMax}; materials held at the end {(ForestLook.Live ? ForestLook.Live.GroundMats : 0)}");
                foreach (var l in lines) Say(l);
                File.WriteAllText(Path.Combine(dir, "stops.csv"), csv.ToString());
                Check(true, "the walk ran");
            }
            cam.targetTexture = target0; RenderTexture.ReleaseTemporary(rt);
        }
        static float lastDrawMs;
        static string PartsNow() { var b = new System.Text.StringBuilder(); for (int k = 0; k < SnowLook.StopPart.Length; k++) if (SnowLook.StopPart[k] >= 0.5f) b.Append($"{SnowLook.StopPartName[k]} {SnowLook.StopPart[k]:0.0} ms; "); return b.Length > 0 ? b.ToString() : "none over 0.5 ms"; }
        static IEnumerator All()
        {
            var black = typeof(GE.Survival.CrashWatch.CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null)) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>();
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "FallHurt") Object.DestroyImmediate(mb);
            if (mode == "stops") { yield return Stops(); yield break; }
            Time.captureFramerate = 30; yield return Frames(30);
            var me = T.Player.transform.position; var forest = T.Gen.Valley.Forest;
            Say($"he wakes at {me.x:0.0}, {me.y:0.0}, {me.z:0.0}; land by its geography {(LandGeo.On ? "on" : "OFF")}; {(forest != null ? forest.Summary() : "NO FOREST")}");
            Check(forest != null && DeadForestView.I, "the dead forest is there"); if (forest == null) yield break;
            Check(!ForestLook.Any && !ForestLook.Live, "every look switch is off at the start and the look object is not made");
            Light(false, WeatherKind.Snowfall); yield return Secs(60f);

            if (mode == "scout") { yield return Scout(me, forest); yield break; }
            if (mode == "snow") { yield return Snow(); yield break; }
            if (mode == "day") { yield return Day(); yield break; }
            if (mode == "haze") { yield return HazeRun(); yield break; }
            if (mode == "nightset")
            {   // the night set for the hand-in: calm night and night blizzard, each lever and the set
                string[] ns = { "today", "today_ctl", /* the control: two pictures with no switch between */ "airglow", "airglow+airshafts", "fireshadow", "airglow+airshafts+fireshadow", "airglow+airshafts+fireshadow+airsnow", "today_again" };
                Light(true, WeatherKind.Snowfall, false); yield return Stand(cams["e"]); yield return Secs(50f); yield return Fire(cams["e"]);
                foreach (var n in new[] { "g2", "e" }) { yield return Stand(cams[n]); yield return Secs(5f); /* the fire's light and the flakes need running time after the camera moves: without it the first picture is taken before they are back (j17a) */ Time.timeScale = 0f; yield return Frames(3); foreach (var st in ns) { Set(st); yield return Frames(6); Shot(cams[n], st, "night"); } Set("today"); Time.timeScale = 1f; }
                Light(true, WeatherKind.Blizzard, true); yield return Secs(60f);
                foreach (var n in new[] { "g2", "e" }) { yield return Stand(cams[n]); yield return Secs(5f); /* the fire's light and the flakes need running time after the camera moves: without it the first picture is taken before they are back (j17a) */ Time.timeScale = 0f; yield return Frames(3); foreach (var st in ns) { Set(st); yield return Frames(6); Shot(cams[n], st, "nightblizzard"); } Set("today"); Time.timeScale = 1f; }
                Rule(true); Set("today"); yield return Frames(5); yield break;
            }
            if (mode == "nightcost")
            {   // the night set's cost split for the office: the depth texture alone, each lever, and the set, at two picture sizes (what grows with the pixels shows between them)
                Light(true, WeatherKind.Snowfall, false); yield return Stand(cams["e"]); yield return Secs(50f); yield return Fire(cams["e"]);
                foreach (var size in new[] { new Vector2Int(1920, 1080), new Vector2Int(1280, 720), new Vector2Int(2560, 1440) }) yield return NightCost(cams["g2"], size.x, size.y);
                Rule(true); Set("today"); yield return Frames(5); yield break;
            }
            if (mode == "air")
            {   // a short run for the air alone: day at a, b and behind him; night by the fire at e and behind him
                string[] daySets = { "today", "airmist", "airsky", "airsnow", "best" }, nightSets = { "today", "airglow", "airshafts", "airsnow", "best" };
                foreach (var n in new[] { "a", "b", "g1" }) { yield return Stand(cams[n]); Time.timeScale = 0f; yield return Frames(3); foreach (var s in daySets) { Set(s); yield return Frames(6); Shot(cams[n], s, "day"); } Set("today"); Time.timeScale = 1f; }
                Light(true, WeatherKind.Snowfall); yield return Stand(cams["e"]); yield return Secs(50f); yield return Fire(cams["e"]);
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Point && l.isActiveAndEnabled) Say($"  point light {l.name}: intensity {l.intensity:0.00}, range {l.range:0.0}, colour {l.color}, at {l.transform.position}");
                foreach (var n in new[] { "e", "g2" }) { yield return Stand(cams[n]); Time.timeScale = 0f; yield return Frames(3); foreach (var s in nightSets) { Set(s); yield return Frames(6); Shot(cams[n], s, "night"); } Set("today"); Time.timeScale = 1f; }
                yield break;
            }
            if (mode == "wx")
            {   // a short run: the sky by day, the held clear day and blizzard, and the game's own night blizzard by the fire
                foreach (var n in new[] { "a", "b" }) { yield return Stand(cams[n]); Time.timeScale = 0f; yield return Frames(3); foreach (var st in new[] { "today", "airsky", "best" }) { Set(st); yield return Frames(6); Shot(cams[n], st, "day"); } Set("today"); Time.timeScale = 1f; }
                yield return Held(cams); yield return NightBlizzard(cams, true); Rule(true); Set("today"); yield return Frames(5); yield break;
            }
            foreach (var n in new[] { "a", "b", "c", "d", "e", "f" }) if (!cams.ContainsKey(n)) { Check(false, "no camera " + n); yield break; }
            // the white day, snow falling
            foreach (var n in new[] { "a", "b", "c", "d" }) yield return Series(cams[n], "day", true);
            if (cams.ContainsKey("g1")) yield return Series(cams["g1"], "day", false); // the game's own camera behind him
            // the fog thinned: forced (the fog's end times 2.5), and the game's own calm and clear days
            foreach (var n in new[] { "a", "b" }) { yield return Stand(cams[n]); Time.timeScale = 0f; foreach (var s in new[] { "today", "best" }) { Set(s); yield return Frames(6); Shot(cams[n], s, "day", 2.5f, "fog end x2.5 (forced)"); } Set("today"); Time.timeScale = 1f; }
            if (Arg("-flCost") != "0") yield return Cost(cams["a"], "day");
            Light(false, WeatherKind.Calm); yield return Secs(60f); foreach (var n in new[] { "a", "b" }) yield return Series(cams[n], "calm", false);
            yield return Held(cams);
            // the night by one fire
            Light(true, WeatherKind.Snowfall, false); yield return Stand(cams["e"]); yield return Secs(50f); yield return Fire(cams["e"]); yield return Series(cams["e"], "night", true); if (cams.ContainsKey("g2")) yield return Series(cams["g2"], "night", false);
            if (Arg("-flCost") != "0") yield return Cost(cams["e"], "night");
            yield return NightBlizzard(cams, false); Rule(true);
            // everything off again: nothing of the bench may be left
            Set("today"); yield return Frames(5);
            int left = 0; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) foreach (var m in r.sharedMaterials) if (m && m.shader && m.shader.name.StartsWith("GE/Survival/Look/")) left++;
            Check(!ForestLook.Live && left == 0 && DeadForestView.I.Bark.shader.name == "Universal Render Pipeline/Lit" && RenderSettings.ambientMode != UnityEngine.Rendering.AmbientMode.Trilight, $"switches off again: no look object, {left} materials left on a bench shader, the bark on {DeadForestView.I.Bark.shader.name}, ambient {RenderSettings.ambientMode}");
        }

        // Where to put the cameras: what stands near the place he wakes, how far the forest goes and where the high land is; then either the cameras of the file or eight looks round.
        static IEnumerator Scout(Vector3 me, DeadForest forest)
        {
            var sb = new System.Text.StringBuilder("x,z,kind,heightM,buttCm,leanDeg,leanYaw,broken,burnt,groundY\n");
            foreach (var t in forest.Near(me.x, me.z, 90f)) sb.AppendFormat(Inv, "{0:0.0},{1:0.0},{2},{3:0.0},{4:0},{5:0},{6:0},{7},{8},{9:0.0}\n", t.Pos.x, t.Pos.y, t.Kind, t.HeightM, t.ButtCm, t.LeanDeg, t.LeanYaw, t.Broken ? 1 : 0, t.Burnt ? 1 : 0, Y(t.Pos.x, t.Pos.y));
            File.WriteAllText(Path.Combine(dir, "scout_trees.csv"), sb.ToString());
            for (int k = 0; k < 16; k++)
            {
                float yaw = k * 22.5f; var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float edge = -1f, top = -99f, topAt = 0f;
                for (float m = 10f; m <= 1500f; m += 10f) if (forest.Share(me.x + d.x * m, me.z + d.z * m) <= 0.5f) { edge = m; break; }
                for (float m = 200f; m <= 6000f; m += 100f) { float a = Mathf.Atan2(T.Gen.Height(me.x + d.x * m, me.z + d.z * m) - me.y, m) * Mathf.Rad2Deg; if (a > top) { top = a; topAt = m; } }
                Say(string.Format(Inv, "  yaw {0:0.0}: forest edge at {1:0} m, highest land {2:0.0} deg up at {3:0} m", yaw, edge, top, topAt));
            }
            if (cams.Count > 0) { foreach (var c in cams.Values) { yield return Stand(c); Shot(c, "today", "scout"); } Light(false, WeatherKind.Clear); yield return Secs(60f); foreach (var c in cams.Values) { yield return Stand(c); Shot(c, "today", "scoutclear"); } yield break; }
            for (int k = 0; k < 8; k++) { var c = new Cam { Name = "yaw" + k * 45, X = me.x, Z = me.z, Over = 1.65f, Yaw = k * 45f, Pitch = 0f, Fov = 60f }; if (k == 0) yield return Stand(c); Shot(c, "today", "scout"); }
        }
    }
}
