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
        static string S(Color x) => $"({x.r:0.000}, {x.g:0.000}, {x.b:0.000})";
        static void Hold() { typeof(SwarmBreaker).GetProperty("Glow").GetSetMethod(true).Invoke(br, new object[] { 1f }); typeof(SwarmSleeper).GetField("flash", Any).SetValue(sl, 1f); } // FORCED: vent and core glowing, the same each time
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
            if (step >= 1) { Hold(); if (wait > 3) Time.timeScale = 0f; } // time stands while the colours are read: the glows fade by themselves, and one reading was dimmer than the other
            if (!Frames(8)) return; wait = 0;
            if (step == 1)
            {
                a = Look(); var was = new Dictionary<string, Color> { ["swarm eyeMat"] = new Color(2.4f, 0.8f, 0.22f), ["swarm hotMat"] = new Color(9f, 4.5f, 1.6f), ["swarm flashMat"] = new Color(1.2f, 1.1f, 1f), ["swarm eye base"] = new Color(1f, 0.45f, 0.15f), ["swarm hot base"] = new Color(1f, 0.85f, 0.6f), ["charger vent light"] = new Color(1f, 0.38f, 0.1f), ["charger ground light"] = new Color(1f, 0.38f, 0.1f), ["sleeper core light"] = new Color(1f, 0.42f, 0.12f), ["carried core light"] = new Color(1f, 0.42f, 0.12f), ["pulse ring"] = new Color(1f, 0.42f, 0.08f) };
                int same = 0; foreach (var s in a) if (was.TryGetValue(s.Name, out var w)) { if (s.C == w) same++; else Say($"  {s.Name} is {S(s.C)}, was {S(w)}"); } Check(same == was.Count, $"OFF = today: {same} of {was.Count} glows have the colour from before"); Check(a.Exists(s => s.Name == "carried core"), "the carried core is there");
                if (!red) SwarmGlow.IceBlue = true; step = 2; return;
            }
            if (step == 2)
            {
                b = Look(); int blue = 0, bright = 0, lamp = 0, lamps = 0, his = 0, warm = 0;
                for (int i = 0; i < a.Count; i++)
                {
                    var x = a[i]; var y = b[i]; Color lx = x.Lamp ? x.C.linear : x.C, ly = y.Lamp ? y.C.linear : y.C; float ya = SwarmGlow.Bright(lx), yb = SwarmGlow.Bright(ly);
                    bool isBlue = ly.b > ly.g && ly.g > ly.r; if (x.Name.StartsWith("carried")) { his++; if (ly.r > ly.g && ly.g > ly.b && x.C == y.C) warm++; } else if (isBlue) blue++; if (Mathf.Abs(ya - yb) <= 0.02f * ya) bright++; if (x.Range > 0f) { lamps++; if (x.Range == y.Range && Mathf.Abs(x.Strength - y.Strength) <= 0.05f * Mathf.Max(0.1f, x.Strength)) lamp++; }
                    Say($"  {x.Name}: {S(x.C)} -> {S(y.C)}, brightness {ya:0.000} -> {yb:0.000}{(x.Range > 0f ? $", strength {x.Strength:0.00} -> {y.Strength:0.00}, range {x.Range:0.0} -> {y.Range:0.0} m" : "")}");
                }
                Check(blue == a.Count - his, $"ON: {blue} of {a.Count - his} glows on machines are blue"); Check(his == 2 && warm == his, $"ON: the core on his back and its light stay as they were ({warm} of {his})"); Check(bright == a.Count, $"ON: {bright} of {a.Count} as bright as before (within 2 %)"); Check(lamp == lamps, $"ON: {lamp} of {lamps} lights keep their strength and range");
                sl.settings.carriedCoreWarm = 0f; step = 4; return;
            }
            if (step == 4)
            {
                int his = 0, blue = 0; foreach (var s in Look()) if (s.Name.StartsWith("carried")) { his++; Color l = s.Lamp ? s.C.linear : s.C; if (l.b > l.g && l.g > l.r) blue++; }
                Check(his == 2 && blue == his, $"ON, sleeper.carried_core_warm 0: they turn blue too ({blue} of {his})"); sl.settings.carriedCoreWarm = 1f; SwarmGlow.IceBlue = false; step = 3; return;
            }
            c = Look(); int back = 0; for (int i = 0; i < a.Count; i++) { bool fix = a[i].Lamp || a[i].Name.StartsWith("swarm"); if (fix ? a[i].C == c[i].C : Mathf.Abs(SwarmGlow.Bright(a[i].C) - SwarmGlow.Bright(c[i].C)) < 0.02f * SwarmGlow.Bright(a[i].C) && c[i].C.r > c[i].C.b) back++; else Say($"  {a[i].Name}: {S(a[i].C)} then {S(c[i].C)}"); }
            Check(back == a.Count, $"OFF again: {back} of {a.Count} are back"); End(fails == 0 ? 0 : 1);
        }
    }
}
