using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // ICE-BLUE gate (29 Dec), batch: add -iceGlow to the quiet start (see EnemyGroundGate for the line). In the crash world: the glow colours with
    // the switch OFF (they must be the colours from before, written here once more), ON (every one ice blue, as bright as before, no strength or
    // range changed), and OFF again (exactly the first ones). -iceGlowRed: the switch is never turned on, so the ON checks must go red.
    [InitializeOnLoad]
    public static class IceGlowGate
    {
        static readonly bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-iceGlow") >= 0, red = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-iceGlowRed") >= 0;
        static readonly List<string> lines = new List<string>(); static int fails, step, wait; static SwarmBreaker br; static SwarmSleeper sl; static SwarmRig rig; static float t0; static List<Shot> a, b, c;
        const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        struct Shot { public string Name; public Color C; public bool Lamp; public float Strength, Range; }
        static IceGlowGate() { if (on) EditorApplication.update += Step; }
        static void Say(string s) { lines.Add(s); Debug.Log("ICEGLOW " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok     " : "FAILED ") + s); }
        static T F<T>(object o, string n) => (T)o.GetType().GetField(n, Any).GetValue(o);
        static void Step()
        {
            if (!EditorApplication.isPlaying) return; try { Do(); } catch (System.Exception e) { Say("EXCEPTION " + e); End(3); }
        }
        static void End(int code)
        {
            Say($"RESULT ICE-BLUE gate{(red ? " (RED RUN)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}"); EditorApplication.update -= Step;
            try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/ice-blue-glow")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, red ? "gate_red.txt" : "gate.txt"), lines); } catch { } EditorApplication.Exit(code);
        }
        static List<Shot> Look()
        {
            var l = new List<Shot>(); void M(string n, Material m, string p, bool lamp) => l.Add(new Shot { Name = n, C = m.GetColor(p), Lamp = lamp }); void L(string n, Light x) => l.Add(new Shot { Name = n, C = x.color, Lamp = true, Strength = x.intensity, Range = x.range });
            foreach (var n in new[] { "eyeMat", "hotMat", "flashMat" }) M("swarm " + n, F<Material>(rig, n), "_EmissionColor", false); M("swarm eye base", F<Material>(rig, "eyeMat"), "_BaseColor", true); M("swarm hot base", F<Material>(rig, "hotMat"), "_BaseColor", true);
            L("charger vent light", F<Light>(br, "ventLight")); L("charger ground light", F<Light>(br, "groundLight")); M("charger vent", F<Material>(br, "ventMat"), "_EmissionColor", false);
            L("sleeper core light", F<Light>(sl, "coreLight")); M("sleeper core", F<Material>(sl, "coreMat"), "_EmissionColor", false); M("pulse ring", F<Material>(sl, "ringMat"), "_BaseColor", true);
            var ca = F<Transform>(sl, "carried"); if (ca) { M("carried core", ca.GetComponent<Renderer>().sharedMaterial, "_EmissionColor", false); L("carried core light", ca.GetComponentInChildren<Light>()); }
            return l;
        }
        // ---- what comes out on the screen: exposure, then the look's ACES curve (URP's own sums; the red-hue touch-up left out), then sRGB. Checked against
        // the pictures of 29 Dec: the old blue eye at 17 m read (139, 183, 206), here (124, 178, 202); close by it read white, here too
        const float ExposureEv = 0.55f; // ValleySettings.exposure
        static Vector3 Mul(Vector3 a, Vector3 b, Vector3 c, Vector3 v) => new Vector3(Vector3.Dot(a, v), Vector3.Dot(b, v), Vector3.Dot(c, v));
        internal static Color Screen(Color lin)
        {
            float e = Mathf.Pow(2f, ExposureEv); var a = Mul(new Vector3(0.4397f, 0.38298f, 0.17734f), new Vector3(0.08979f, 0.81342f, 0.09676f), new Vector3(0.01754f, 0.11154f, 0.8707f), new Vector3(lin.r, lin.g, lin.b) * e);
            var v = Vector3.Max(Vector3.zero, Mul(new Vector3(1.45144f, -0.23651f, -0.21493f), new Vector3(-0.07655f, 1.17623f, -0.09968f), new Vector3(0.00832f, -0.00603f, 0.99772f), a)); var Y = new Vector3(0.27223f, 0.67408f, 0.05369f);
            float y = Vector3.Dot(Y, v); v = Vector3.one * y + 0.96f * (v - Vector3.one * y); float P(float x) => x * (278.5085f * x + 10.7772f) / (x * (293.6045f * x + 88.7122f) + 80.6889f); v = new Vector3(P(v.x), P(v.y), P(v.z));
            y = Vector3.Dot(Y, v); if (y > 1e-5f) v *= Mathf.Pow(y, 0.9811f) / y; y = Vector3.Dot(Y, v); v = Vector3.one * y + 0.93f * (v - Vector3.one * y);
            v = Mul(new Vector3(1.70505f, -0.62179f, -0.08326f), new Vector3(-0.13026f, 1.1408f, -0.01055f), new Vector3(-0.024f, -0.12897f, 1.15297f), v); return new Color(Mathf.Clamp01(v.x), Mathf.Clamp01(v.y), Mathf.Clamp01(v.z)).gamma;
        }
        static string Px(Color s) => $"({s.r * 255f:0}, {s.g * 255f:0}, {s.b * 255f:0})"; const float BlueBy = 0.2f; static bool SeenBlue(Color s) => s.b - s.r >= BlueBy && s.b >= s.g; // blue over red by a fifth of the scale
        static readonly Color nightAir = new Color(0.4f * 0.513f * 1.7f, 0.46f * 0.513f * 1.7f, 0.5f * 0.513f * 1.7f).linear; // LookTest: air x night x blizFogLift
        static float Through(float d) { float k = 0.1f * d; return Mathf.Exp(-k * k); } // LookTest.blizFogDensity, the thickest night fog
        static float PxPerM(float d) => 1080f / (2f * d * Mathf.Tan(30f * Mathf.Deg2Rad)); // a 60 degree view, 1080 lines
        static void Shown(string name, Color ball, float radius)
        {
            var hot = new Color(9f, 4.5f, 1.6f); if (name == "hunting eye") { var was = Screen(ball); Check(!SeenBlue(was), $"today's eye alone does NOT pass as blue close by: {Px(was)} on the screen"); }
            foreach (float d in new[] { 1f, 3f, 12f, 17f })
            {
                float t = Through(d); var body = new Color(0.01f, 0.01f, 0.011f); var under = ball * t + nightAir * (1f - t); var ring = Screen(SwarmGlow.OverAt(1f - SwarmGlow.RingShare * 0.3f, t, under, nightAir, 1f, d)); float wide = SwarmGlow.RingShare * radius * PxPerM(d);
                var behind = d < 5f ? body : nightAir; var glow = Screen(SwarmGlow.OverAt(1f + (SwarmGlow.Reach(d) - 1f) * 0.25f, t, behind * t + nightAir * (1f - t), nightAir, 1f, d)); var bare = Screen(behind * t + nightAir * (1f - t)); float across = 2f * SwarmGlow.Reach(d) * radius * PxPerM(d); float more = (glow.b - glow.r) - (bare.b - bare.r);
                string line = $"{name} at {d:0} m, night fog: ring {Px(ring)} {wide:0.0} px wide, glow {Px(glow)} {across:0} px across over {Px(bare)}, the middle {Px(Screen(under))}";
                Check(d < 5f ? SeenBlue(ring) && wide >= 3f : SeenBlue(ring) && more >= 0.1f && across >= 12f, line);
            }
            var snow = new Color(0.42f, 0.44f, 0.46f); Say($"  read-out: {name} on a white day at 25 m: glow {Px(Screen(SwarmGlow.OverAt(1.5f, 0.6f, snow, snow)))} on snow {Px(Screen(snow))}, {2f * radius * PxPerM(25f):0.0} px eye");
        }
        static int many; static readonly float[] ms = new float[2], ringMs = new float[2]; static int perfN;
        static string S(Color x) => $"({x.r:0.000}, {x.g:0.000}, {x.b:0.000})";
        static void Hold() { typeof(SwarmBreaker).GetProperty("Glow").GetSetMethod(true).Invoke(br, new object[] { 1f }); typeof(SwarmSleeper).GetField("flash", Any).SetValue(sl, 1f); } // FORCED: vent and core glowing, the same each time
        // the cost with 84 machines round him, frames off and on in turn (this run draws nothing: only the work of the processor is measured)
        static void Perf()
        {
            var p = rig.Host.Player.transform.position; if (many == 0) { rig.Clear(); for (int i = 0; i < 84; i++) { var q = p + Quaternion.Euler(0f, i * 37f, 0f) * Vector3.forward * (12f + i * 0.35f); q.y = rig.Host.Ground.SurfaceHeight(q.x, q.z); if (rig.Spawn(q, i * 50f) >= 0) many++; } rig.Frozen = true; Check(many == 84, $"FORCED: {many} machines stand round him for the cost"); wait = 0; return; }
            if (perfN == 60) { int eyes = 0, lit = 0; foreach (var d in F<System.Collections.IDictionary>(rig, "sets").Values) foreach (var part in new[] { "Eye", "Hot" }) foreach (var m in F<List<Matrix4x4>>(d, part)) { eyes++; foreach (var x in SwarmGlowDraw.Last) if ((x.GetPosition() - m.GetPosition()).sqrMagnitude < 1e-4f) { lit++; break; } } Check(eyes >= 84 && lit == eyes, $"ON: {lit} of {eyes} machine eyes have a ring"); }
            wait++; int side = perfN / 40 % 2; SwarmGlow.IceBlue = side == 1; if (wait < 60) return; perfN++; if (perfN % 40 > 4) { ms[side] += rig.UpdateMs; ringMs[side] += side == 1 ? SwarmGlowDraw.Ms : 0f; }
            if (perfN < 800) return; float n = 350f, off = ms[0] / n, onn = (ms[1] + ringMs[1]) / n; Check(onn - off < 0.2f, $"the cost with {rig.Alive} machines: the swarm's frame {off:0.000} ms off, {onn:0.000} ms on ({ringMs[1] / n:0.000} of it the drawer), one draw for {SwarmGlowDraw.Drawn} rings (limit 0.2 ms more)"); SwarmGlow.IceBlue = false; End(fails == 0 ? 0 : 1);
        }
        static bool Frames(int n) => ++wait > n;
        static void Do()
        {
            if (step == 0)
            {
                if (t0 == 0f) { t0 = Time.realtimeSinceStartup; Say($"=== ICE-BLUE gate, batch {Application.isBatchMode}"); }
                if (Time.realtimeSinceStartup - t0 > 900f) { Check(false, "the patrol's swarm came up (waited 900 s)"); End(1); return; }
                foreach (var r in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None)) if (r.name.Contains("CW-17 patrol") && r.FlowReady && r.Host.Player && F<Material>(r, "eyeMat")) rig = r; if (!rig) return;
                foreach (var s in Object.FindObjectsByType<SwarmSleeper>(FindObjectsSortMode.None)) if (F<Material>(s, "ringMat") && F<Light>(s, "coreLight")) sl = s;
                if (!sl) { if (!Frames(1200)) return; Check(false, "a sleeper stands in the world"); End(1); return; }
                Say($"FORCED: a charger made 60 m from him; the sleeper's core taken by code (so the carried core is seen); vent and core held glowing. The switch at the start: {SwarmGlow.IceBlue}"); Check(!SwarmGlow.IceBlue, "the switch is OFF by default");
                var p = rig.Host.Player.transform; br = SwarmBreaker.Make(p.position + p.forward * 60f, p.forward); sl.TakeNow(p); step = 1; wait = 0; return;
            }
            if (step == 5) { Perf(); return; }
            if (step >= 1) { Hold(); if (wait > 3) Time.timeScale = 0f; } // time stands while the colours are read: the glows fade by themselves, and one reading was dimmer than the other
            if (!Frames(8)) return; wait = 0;
            if (step == 1)
            {
                a = Look(); var was = new Dictionary<string, Color> { ["swarm eyeMat"] = new Color(2.4f, 0.8f, 0.22f), ["swarm hotMat"] = new Color(9f, 4.5f, 1.6f), ["swarm flashMat"] = new Color(1.2f, 1.1f, 1f), ["swarm eye base"] = new Color(1f, 0.45f, 0.15f), ["swarm hot base"] = new Color(1f, 0.85f, 0.6f), ["charger vent light"] = new Color(1f, 0.38f, 0.1f), ["charger ground light"] = new Color(1f, 0.38f, 0.1f), ["sleeper core light"] = new Color(1f, 0.42f, 0.12f), ["carried core light"] = new Color(1f, 0.42f, 0.12f), ["pulse ring"] = new Color(1f, 0.42f, 0.08f) };
                int same = 0; foreach (var s in a) if (was.TryGetValue(s.Name, out var w)) { if (s.C == w) same++; else Say($"  {s.Name} is {S(s.C)}, was {S(w)}"); } Check(same == was.Count, $"OFF = today: {same} of {was.Count} glows have the colour from before"); Check(a.Exists(s => s.Name == "carried core"), "the carried core is there"); Check(!SwarmGlowDraw.Made, "OFF: no ring is asked for and nothing is made for it");
                if (!red) SwarmGlow.IceBlue = true; step = 2; return;
            }
            if (step == 2)
            {
                b = Look(); int blue = 0, bright = 0, lamp = 0, lamps = 0, his = 0, warm = 0;
                for (int i = 0; i < a.Count; i++)
                {
                    var x = a[i]; var y = b[i]; Color lx = x.Lamp ? x.C.linear : x.C, ly = y.Lamp ? y.C.linear : y.C; float ya = SwarmGlow.Bright(lx), yb = SwarmGlow.Bright(ly);
                    bool isBlue = ly.b > ly.g && ly.g > ly.r; if (x.Name.StartsWith("carried")) { his++; if (ly.r > ly.g && ly.g > ly.b && Mathf.Abs(ly.g / ly.r - lx.g / lx.r) < 0.01f) warm++; if (!x.Lamp) ya = yb; /* dimmer on purpose */ } else if (isBlue) blue++; if (Mathf.Abs(ya - yb) <= 0.02f * ya) bright++; if (x.Range > 0f) { lamps++; if (x.Name.StartsWith("carried")) { if (y.Range < x.Range && y.Strength < x.Strength) lamp++; } else if (x.Range == y.Range && Mathf.Abs(x.Strength - y.Strength) <= 0.05f * Mathf.Max(0.1f, x.Strength)) lamp++; }
                    Say($"  {x.Name}: {S(x.C)} -> {S(y.C)}, brightness {ya:0.000} -> {yb:0.000}{(x.Range > 0f ? $", strength {x.Strength:0.00} -> {y.Strength:0.00}, range {x.Range:0.0} -> {y.Range:0.0} m" : "")}");
                }
                Check(blue == a.Count - his, $"ON: {blue} of {a.Count - his} glows on machines are blue"); Check(his == 2 && warm == his, $"ON: the core on his back and its light keep their warm hue ({warm} of {his})"); Check(bright == a.Count, $"ON: {bright} of {a.Count} as bright as before (within 2 %; the core on his back left out)"); Check(lamp == lamps, $"ON: {lamp} of {lamps} lights keep their strength and range (the one on his back must be smaller and dimmer)");
                {
                    int lit = 0; var eyes = new List<Matrix4x4>(); foreach (var d in F<System.Collections.IDictionary>(rig, "sets").Values) { eyes.AddRange(F<List<Matrix4x4>>(d, "Eye")); eyes.AddRange(F<List<Matrix4x4>>(d, "Hot")); }
                    bool Has(Matrix4x4 m) { foreach (var x in SwarmGlowDraw.Last) if ((x.GetPosition() - m.GetPosition()).sqrMagnitude < 1e-4f) return true; return false; } foreach (var m in eyes) if (Has(m)) lit++;
                    Say($"  {lit} of {eyes.Count} machine eyes near him have a ring now ({SwarmGlowDraw.Drawn} rings in all); counted again with 84 machines below"); Check(Has(F<Transform>(br, "vent").localToWorldMatrix), "ON: the charger's vent has a ring"); var ca = F<Transform>(sl, "carried"); var cs = ca.GetComponent<SwarmCarried>(); Check(cs.Body && cs.ShouldersM > 0.1f && cs.WideM <= cs.ShouldersM, $"ON: the glow on his back is {cs.WideM:0.00} m wide, his shoulders {cs.ShouldersM:0.00} m");
                    var mid = Screen(new Color(1f, 0.42f, 0.12f) * (sl.settings.carriedGlowStrength * 0.6f)); Check(mid.r - mid.b >= BlueBy && mid.r > mid.g, $"ON: between beats the middle of the core on his back is warm on the screen, not white: {Px(mid)}; the old ball {Px(Screen(new Color(1f, 0.42f, 0.12f) * 1.5f))}");
                    var bn = F<Material>(rig, "hotMat").GetColor("_EmissionColor"); float z = rig.SizeK; Shown("hunting eye", bn, 0.085f * z); Shown("calm eye", F<Material>(rig, "eyeMat").GetColor("_EmissionColor"), 0.06f * z); Shown("charger vent", F<Material>(br, "ventMat").GetColor("_EmissionColor"), 0.18f); Shown("sleeper core", SwarmGlow.Hdr(new Color(1f, 0.42f, 0.12f)) * 3.6f, 0.275f);
                    var sh = Resources.Load<Shader>("SwarmGlowRing"); Check(sh, "the ring's shader is in the build's Resources"); if (sh) foreach (var st in new[] { UnityEditor.Rendering.ShaderType.Vertex, UnityEditor.Rendering.ShaderType.Fragment }) { var v = ShaderUtil.GetShaderData(sh).GetSubshader(0).GetPass(0).CompileVariant(st, new[] { "INSTANCING_ON", "FOG_EXP2" }, UnityEditor.Rendering.ShaderCompilerPlatform.D3D, BuildTarget.StandaloneWindows64); string w = ""; if (v.Messages != null) foreach (var x in v.Messages) w += $" [{x.severity}: {x.message}]"; Check(v.Success, $"the ring's shader compiles for the game's graphics ({st}){w}"); }
                }
                sl.settings.carriedCoreWarm = 0f; step = 4; return;
            }
            if (step == 4)
            {
                int his = 0, blue = 0; foreach (var s in Look()) if (s.Name.StartsWith("carried")) { his++; Color l = s.Lamp ? s.C.linear : s.C; if (l.b > l.g && l.g > l.r) blue++; }
                Check(his == 2 && blue == his, $"ON, sleeper.carried_core_warm 0: they turn blue too ({blue} of {his})"); sl.settings.carriedCoreWarm = 1f; SwarmGlow.IceBlue = false; step = 3; return;
            }
            c = Look(); int back = 0; for (int i = 0; i < a.Count; i++) { bool fix = a[i].Lamp || a[i].Name.StartsWith("swarm"); if (fix ? a[i].C == c[i].C : Mathf.Abs(SwarmGlow.Bright(a[i].C) - SwarmGlow.Bright(c[i].C)) < 0.02f * SwarmGlow.Bright(a[i].C) && c[i].C.r > c[i].C.b) back++; else Say($"  {a[i].Name}: {S(a[i].C)} then {S(c[i].C)}"); }
            Check(back == a.Count, $"OFF again: {back} of {a.Count} are back"); step = 5; Time.timeScale = 1f; return;
        }
    }
}
