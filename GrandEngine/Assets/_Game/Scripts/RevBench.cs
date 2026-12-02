using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // Gym station G1 Rev Bench (test maps plan phase 1). Keeps the engine fed so you can rev, shift and ship again and
    // again, and logs every rev attempt in the Mechanic Lab's format (studio.html logAttempt) so the two can be compared:
    //   r = 0 short, 1 good, 2 perfect, 3 over;  e = (rev - window centre) / half window, signed (+ late, - early);
    //   t = time in ms since 1970 (the Lab's Date.now()).
    // File: reports/playtest/rev-bench/attempts_<date>.csv (one row per attempt, appended; the header once per file).
    public class RevBench : MonoBehaviour
    {
        public static RevBench I;
        public readonly List<(int r, float e)> session = new List<(int, float)>();
        string path; float reportAt = -1f;
        static readonly string[] Name = { "short", "good", "perfect", "over" };
        static readonly Color[] Col = { new Color(0.6f, 0.6f, 0.6f), new Color(0.35f, 0.65f, 1f), new Color(0.3f, 0.95f, 0.5f), new Color(1f, 0.35f, 0.3f) };

        void Awake()
        {
            I = this;
            EngineCore.RevGraded += OnGraded;
            var dir = Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "reports", "playtest", "rev-bench"))
                                           : Path.Combine(Application.persistentDataPath, "rev-bench");
            Directory.CreateDirectory(dir);
            path = Path.Combine(dir, "attempts_" + System.DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv");
            if (!File.Exists(path)) File.WriteAllText(path, "t,r,e,grade,rev,center,half,perfect_half,gear,heat,in_red,map,knobs\n");
        }
        void OnDestroy() { EngineCore.RevGraded -= OnGraded; if (I == this) I = null; }

        public static string Path0 => I ? I.path : "";

        void OnGraded(EngineCore e, int r, float rev)
        {
            float half = e.WinHalf, err = (rev - e.WinCenter) / Mathf.Max(1e-4f, half);
            session.Add((r, err));
            var ci = CultureInfo.InvariantCulture;
            long t = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            int gear = e.Gear;
            string row = string.Join(",", t.ToString(ci), r.ToString(ci), err.ToString("0.000", ci), Name[r], rev.ToString("0.0000", ci), e.WinCenter.ToString("0.0000", ci),
                half.ToString("0.0000", ci), (half * EngineTree.PerfectFrac).ToString("0.0000", ci), gear.ToString(ci), e.Heat.ToString("0.0", ci), e.InRed ? "1" : "0", "gym",
                "\"" + TuningPanel.Signature() + "\"");
            try { File.AppendAllText(path, row + "\n"); } catch (System.Exception ex) { Debug.LogWarning("RevBench: could not write " + path + ": " + ex.Message); }
        }

        void Update()
        {
            var e = EngineCore.I; if (!e) return;
            // keep it fed: idle, load it to light; burning, top it up so a burn never starves while you practise
            // Playtest 2026-12-02 bug 6: the Gym has no one to carry bars, so the tray filled (40), smelting paused, the queue stayed
            // full and F could never ignite again; meanwhile this loop added 120 fuel a frame (burns of 78k+ coal). The bench now
            // clears the tray, and only adds fuel while fuel is what is missing.
            if (e.output.Count > 0) e.output.Clear();
            if (e.State == EngineState.Idle) { for (int i = 0; i < 60 && !e.CanIgnite && !e.QueueFull && e.Count < 24; i++) { e.AddFuel(OreType.Coal); e.AddFuel(OreType.Iron); } }
            else if (e.Running && e.Count < 12) { e.AddFuel(OreType.Coal); e.AddFuel(OreType.Iron); }
            // the burn report closes by itself on the bench
            if (e.State == EngineState.Report) { if (reportAt < 0f) reportAt = Time.time + 2.5f; else if (Time.time >= reportAt) { e.CloseReport(); reportAt = -1f; } }
            else reportAt = -1f;
        }

        void OnGUI()
        {
            if (TestMapsMenu.Open) return;
            float s = Mathf.Max(1f, Screen.height / 1080f);
            var r = new Rect(16 * s, 16 * s, 430 * s, 196 * s);
            GUI.Box(r, ""); GUI.Box(r, "");
            var h = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18 * s), fontStyle = FontStyle.Bold };
            var l = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(13 * s), wordWrap = true };
            GUI.Label(new Rect(r.x + 10 * s, r.y + 6 * s, r.width, 26 * s), "GYM  G1 Rev Bench", h);
            var e = EngineCore.I;
            string st = !e ? "" : e.Running ? $"rev {e.Rev:0.000}   window {e.WinCenter - e.WinHalf:0.000}-{e.WinCenter + e.WinHalf:0.000}   gear {e.Gear}" : "Hold F at the lever to light it";
            GUI.Label(new Rect(r.x + 10 * s, r.y + 32 * s, r.width - 20 * s, 20 * s), st, l);
            GUI.Label(new Rect(r.x + 10 * s, r.y + 52 * s, r.width - 20 * s, 20 * s), "Hold Q gas, E shift, hold F ship.   F1 Test maps   F2 tuning", l);
            // the Lab's feel strip: the last 30 tries, above the line = late, below = early; green band = window, darker = perfect
            var g = new Rect(r.x + 10 * s, r.y + 76 * s, r.width - 20 * s, 70 * s);
            Fill(g, new Color(0f, 0f, 0f, 0.35f));
            float span = 3f; System.Func<float, float> Y = v => g.center.y - Mathf.Clamp(v, -span, span) / span * (g.height / 2f - 4 * s);
            Fill(new Rect(g.x, Y(1f), g.width, Y(-1f) - Y(1f)), new Color(0.3f, 0.95f, 0.5f, 0.15f));
            float pf = EngineTree.PerfectFrac; Fill(new Rect(g.x, Y(pf), g.width, Y(-pf) - Y(pf)), new Color(0.3f, 0.95f, 0.5f, 0.3f));
            int n0 = Mathf.Max(0, session.Count - 30);
            for (int i = n0; i < session.Count; i++) { float x = g.x + 8 * s + (i - n0) * (g.width - 16 * s) / 30f; Fill(new Rect(x - 4 * s, Y(session[i].e) - 4 * s, 8 * s, 8 * s), Col[session[i].r]); }
            GUI.Label(new Rect(r.x + 10 * s, g.yMax + 4 * s, r.width - 20 * s, 40 * s), Summary(), l);
        }

        // the Lab's readout (drawFeel): last 20 tries
        public string Summary()
        {
            int n = Mathf.Min(20, session.Count); if (n == 0) return "No tries yet. Each dot is one shift.";
            int[] c = new int[4]; float bias = 0f; int inW = 0;
            for (int i = session.Count - n; i < session.Count; i++) { c[session[i].r]++; if (session[i].r == 1 || session[i].r == 2) { bias += session[i].e; inW++; } }
            string b = inW >= 3 ? (Mathf.Abs(bias / inW) < 0.1f ? "  Right on centre." : $"  {Mathf.Abs(bias / inW):0.00} half-windows {(bias > 0 ? "late" : "early")}.") : "";
            return $"Last {n}: {c[2]} perfect, {c[1]} good, {c[0]} short, {c[3]} over. In the window {Mathf.RoundToInt((c[1] + c[2]) * 100f / n)}%.{b}";
        }

        static void Fill(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = o; }
    }
}
