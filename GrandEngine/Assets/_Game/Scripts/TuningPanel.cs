using System.Globalization;
using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // Gym G1 Rev Bench: live tuning of the rev and shift feel. Each slider sets its knob for this session (Knobs.Set);
    // the engine reads them every frame (RevCurve rebuilds when the curve's inputs change). Save writes the values into
    // Resources/Data/knobs.csv (editor only; the other rows and columns are kept as they are). F2 shows / hides it.
    public class TuningPanel : MonoBehaviour
    {
        public struct Row { public string key, label; public float def, lo, hi; public float[] quick; } // quick = one-tap value buttons beside the label
        public static readonly Row[] Rows =
        {
            new Row { key = "rev_punch",         label = "Curve punch",              def = 0.5f,  lo = 0.1f,  hi = 1.5f },
            new Row { key = "rev_top_end",       label = "Curve top end",            def = 0.5f,  lo = 0.2f,  hi = 1.5f },
            new Row { key = "rev_time_s",        label = "Rev time (s)",             def = 1.05f, lo = 0.4f,  hi = 2.5f },
            new Row { key = "rev_speed",         label = "Rev speed",                def = 0.5f,  lo = 0.2f,  hi = 1.5f },
            new Row { key = "rev_gear_slow",     label = "Slower per gear",          def = 0.15f, lo = 0f,    hi = 0.5f },
            new Row { key = "win_center_lo",     label = "Green zone centre, low",   def = 0.77f, lo = 0.4f,  hi = 0.95f },
            new Row { key = "win_center_hi",     label = "Green zone centre, high",  def = 0.93f, lo = 0.4f,  hi = 0.97f },
            new Row { key = "win_half",          label = "Green zone half width",    def = 0.045f, lo = 0.01f, hi = 0.12f },
            new Row { key = "rev_bog_s",         label = "Short-shift bog (s)",      def = 0.35f, lo = 0f,    hi = 1f },
            new Row { key = "lever_needle_ease", label = "Needle smoothing (0 = off)", def = 18f, lo = 0f,    hi = 40f },
            // Piston fix A (director 2026-12-03): picked follow 30 + top 6 on PC1; quick buttons for A/B
            new Row { key = "piston_follow",     label = "Piston catch-up (0 = instant)", def = 30f, lo = 0f, hi = 30f, quick = new[] { 12f, 18f, 30f } },
            new Row { key = "piston_top_tps",    label = "Piston top speed (turns/s)", def = 6f, lo = 2f,  hi = 6f },
        };
        public static bool Show = true;
        string msg = ""; float msgUntil;

        public static string Signature()
        {
            var ci = CultureInfo.InvariantCulture; var sb = new System.Text.StringBuilder();
            foreach (var r in Rows) { if (sb.Length > 0) sb.Append(' '); sb.Append(r.key).Append('=').Append(Knobs.Get(r.key, r.def).ToString("0.###", ci)); }
            return sb.ToString();
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f2Key.wasPressedThisFrame) Show = !Show;
        }

        void OnGUI()
        {
            if (!Show || TestMapsMenu.Open) return;
            float s = Mathf.Max(1f, Screen.height / 1080f), w = 400 * s, rowH = 40 * s;
            var r = new Rect(16 * s, 228 * s, w, 60 * s + Rows.Length * rowH + 50 * s); // left, under the bench panel (the engine HUD owns the top right)
            GUI.Box(r, ""); GUI.Box(r, "");
            var h = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(17 * s), fontStyle = FontStyle.Bold };
            var l = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(13 * s) };
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(14 * s) };
            GUI.Label(new Rect(r.x + 10 * s, r.y + 6 * s, w, 24 * s), "Rev + shift tuning (live)", h);
            GUI.Label(new Rect(r.x + 10 * s, r.y + 30 * s, w - 20 * s, 20 * s), "Changes apply now. Save writes them to knobs.csv.", l);
            float y = r.y + 56 * s;
            foreach (var row in Rows)
            {
                float v = Knobs.Get(row.key, row.def);
                GUI.Label(new Rect(r.x + 10 * s, y, w - 20 * s - (row.quick != null ? row.quick.Length * 48 * s : 0f), 18 * s), $"{row.label}   {v.ToString("0.###", CultureInfo.InvariantCulture)}" + (Mathf.Abs(v - row.def) > 1e-4f ? $"   (draft 1: {row.def.ToString("0.###", CultureInfo.InvariantCulture)})" : ""), l);
                float nv = GUI.HorizontalSlider(new Rect(r.x + 10 * s, y + 20 * s, w - 20 * s, 14 * s), v, row.lo, row.hi);
                if (row.quick != null)
                    for (int q = 0; q < row.quick.Length; q++)
                    {
                        float qv = row.quick[q], bwq = 44 * s;
                        var qr = new Rect(r.x + w - 10 * s - (row.quick.Length - q) * (bwq + 4 * s), y - 2 * s, bwq, 20 * s);
                        bool on = Mathf.Abs(v - qv) < 1e-3f;
                        if (GUI.Toggle(qr, on, qv.ToString("0.###", CultureInfo.InvariantCulture), btn) && !on) nv = qv;
                    }
                if (Mathf.Abs(nv - v) > 1e-5f)
                {
                    nv = Mathf.Round(nv * 1000f) / 1000f;
                    Knobs.Set(row.key, nv);
                    if (row.key == "win_center_lo" && nv > Knobs.Get("win_center_hi", 0.93f)) Knobs.Set("win_center_hi", nv);
                    if (row.key == "win_center_hi" && nv < Knobs.Get("win_center_lo", 0.77f)) Knobs.Set("win_center_lo", nv);
                }
                y += rowH;
            }
            float bw = (w - 30 * s) / 3f;
            if (GUI.Button(new Rect(r.x + 10 * s, y + 6 * s, bw, 30 * s), "Save", btn)) Say(Save());
            if (GUI.Button(new Rect(r.x + 15 * s + bw, y + 6 * s, bw, 30 * s), "Reload file", btn)) { Knobs.Reload(); Say("Reloaded knobs.csv"); }
            if (GUI.Button(new Rect(r.x + 20 * s + 2 * bw, y + 6 * s, bw, 30 * s), "Draft 1", btn)) { foreach (var row in Rows) Knobs.Set(row.key, row.def); Say("Back to the Draft 1 values (not saved)"); }
            if (Time.unscaledTime < msgUntil) GUI.Label(new Rect(r.x, r.yMax + 4 * s, w, 22 * s), msg, l);
        }

        void Say(string m) { msg = m; msgUntil = Time.unscaledTime + 4f; }

        public static string KnobsPath => Path.Combine(Application.dataPath, "_Game", "Resources", "Data", "knobs.csv");

        // Writes the panel's values into knobs.csv: the value column of each row (a missing row is added at the end).
        public static string Save()
        {
            if (!Application.isEditor) return "Save works in the editor only (knobs.csv is baked into a build)";
            var p = KnobsPath;
            if (!File.Exists(p)) return "No knobs.csv at " + p;
            var ci = CultureInfo.InvariantCulture;
            string text = File.ReadAllText(p); string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = new System.Collections.Generic.List<string>(text.Split(new[] { nl }, System.StringSplitOptions.None));
            int changed = 0;
            foreach (var row in Rows)
            {
                string val = Knobs.Get(row.key, row.def).ToString("0.###", ci); bool found = false;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (!lines[i].StartsWith(row.key + ",")) continue;
                    found = true;
                    int a = row.key.Length + 1, b = lines[i].IndexOf(',', a);
                    string nlne = lines[i].Substring(0, a) + val + (b >= 0 ? lines[i].Substring(b) : "");
                    if (nlne != lines[i]) { lines[i] = nlne; changed++; }
                    break;
                }
                if (!found) { int at = lines.Count > 0 && lines[lines.Count - 1] == "" ? lines.Count - 1 : lines.Count; lines.Insert(at, $"{row.key},{val},\"Rev Bench tuning\""); changed++; }
            }
            File.WriteAllText(p, string.Join(nl, lines));
            Telemetry.Log("rev_bench_save", "knobs", Signature());
#if UNITY_EDITOR
            UnityEditor.AssetDatabase.ImportAsset("Assets/_Game/Resources/Data/knobs.csv");
#endif
            return changed == 0 ? "knobs.csv already has these values" : $"Saved {changed} value(s) to knobs.csv";
        }
    }
}
