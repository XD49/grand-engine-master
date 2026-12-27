using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // WATER-1 step B: every water number as a live row (the test panel only: F12, then the Watcher panel). The rows are read from
    // WaterSettings itself, so a new number there gets its row by itself. A moved row is kept on this computer into the next Play; the
    // asset goes back as it was when Play stops. A gate never reads or writes the kept numbers.
    public sealed class WaterPanel : MonoBehaviour
    {
        const string Key = "water1.";
        static bool Keeps => !Application.isBatchMode && string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("GE_PLAYLOG_TEST"));
        sealed class Line { public FieldInfo F; public string Name; public float Lo, Hi, Built; public bool Switch; }
        readonly List<Line> lines = new List<Line>();
        public int Rows => lines.Count;
        WaterSettings s; CrashWatchPanel panel; GUIStyle st; Vector2 scroll; bool open;
        float Get(Line l) => l.Switch ? ((bool)l.F.GetValue(s) ? 1f : 0f) : (float)l.F.GetValue(s);
        void Set(Line l, float v) { if (l.Switch) l.F.SetValue(s, v > 0.5f); else l.F.SetValue(s, v); }

        void OnEnable()
        {
            s = WaterSettings.Live; lines.Clear();
            foreach (var f in typeof(WaterSettings).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var r = f.GetCustomAttribute<RangeAttribute>(); bool sw = f.FieldType == typeof(bool); if (!sw && (r == null || f.FieldType != typeof(float))) continue;
                var tip = f.GetCustomAttribute<TooltipAttribute>(); var l = new Line { F = f, Name = tip != null ? tip.tooltip : f.Name, Lo = sw ? 0f : r.min, Hi = sw ? 1f : r.max, Switch = sw };
                l.Built = Get(l); lines.Add(l); if (Keeps && PlayerPrefs.HasKey(Key + f.Name)) Set(l, PlayerPrefs.GetFloat(Key + f.Name));
            }
        }
        void OnDisable() { if (s) foreach (var l in lines) Set(l, l.Built); lines.Clear(); if (Keeps) PlayerPrefs.Save(); }

        void OnGUI()
        {
            if (!OldHud.Tests) return; if (!panel) panel = FindAnyObjectByType<CrashWatchPanel>(); if (!panel || !panel.Open || !s) return;
            if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            float x = 520f, w = Mathf.Min(640f, CrashWatchPanel.PanelRect.x - x - 8f); if (w < 300f) { x = 12f; w = 500f; }
            float top = x < 100f ? 404f : 174f; if (GUI.Button(new Rect(x, top, 150f, 26f), open ? "Water  x" : "Water numbers")) open = !open; if (!open) return;
            float h = Mathf.Max(120f, Screen.height - top - 60f); GUI.Box(new Rect(x, top + 30f, w, h), GUIContent.none); GUI.Box(new Rect(x, top + 30f, w, h), GUIContent.none);
            GUILayout.BeginArea(new Rect(x + 8f, top + 36f, w - 16f, h - 12f)); scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("STAND-INS, the director's to set. A moved row is kept on this computer; * = moved.", st);
            foreach (var l in lines)
            {
                float v = Get(l), n; bool moved = Mathf.Abs(v - l.Built) > 1e-4f; GUILayout.Label((moved ? "* " : "") + l.Name, st); GUILayout.BeginHorizontal();
                if (l.Switch) n = GUILayout.Toggle(v > 0.5f, v > 0.5f ? " on" : " off") ? 1f : 0f; else { n = GUILayout.HorizontalSlider(v, l.Lo, l.Hi, GUILayout.Width(w - 200f)); if (n != v) n = Mathf.Round(n * 100f) / 100f; GUILayout.Label(v.ToString("0.00") + (moved ? "  (was " + l.Built.ToString("0.##") + ")" : ""), st); }
                GUILayout.EndHorizontal(); if (Mathf.Abs(n - v) > 1e-4f) { Set(l, n); if (Keeps) PlayerPrefs.SetFloat(Key + l.F.Name, n); }
            }
            if (GUILayout.Button("all water numbers back to the built ones")) foreach (var l in lines) { Set(l, l.Built); if (Keeps) PlayerPrefs.DeleteKey(Key + l.F.Name); }
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
    }
}
