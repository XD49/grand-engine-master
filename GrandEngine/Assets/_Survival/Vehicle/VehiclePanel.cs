using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: the Tab panel and the small read-out. The rows are made from VehicleSpec itself: every number with a Range is a slider.
    public sealed partial class VehicleHost
    {
        public sealed class Row { public FieldInfo F; public string Group, Tip; public float Min, Max; public bool Shape; }
        static readonly HashSet<string> shapes = new HashSet<string> { "lengthM", "widthM", "heightM", "seatM", "bellyM", "hitchM" };
        static List<Row> rows;
        /// <summary>Every slider there is</summary>
        public static List<Row> Rows
        {
            get
            {
                if (rows != null) return rows;
                rows = new List<Row>();
                string g = "";
                foreach (var f in typeof(VehicleSpec).GetFields(BindingFlags.Public | BindingFlags.Instance))
                {
                    var h = f.GetCustomAttribute<HeaderAttribute>();
                    if (h != null) g = h.header;
                    var r = f.GetCustomAttribute<RangeAttribute>();
                    if (r == null) continue;
                    rows.Add(new Row { F = f, Group = g, Tip = f.GetCustomAttribute<TooltipAttribute>()?.tooltip ?? f.Name, Min = r.min, Max = r.max, Shape = shapes.Contains(f.Name) });
                }
                return rows;
            }
        }

        static readonly string[] sounds = { "scout", "hauler", "crawler", "truck" };
        bool panel, typing;
        public bool PanelOpen => panel;
        Vector2 scroll;
        string search = "";
        readonly HashSet<string> closed = new HashSet<string>();
        float frameMs, worstMs, worstT;

        // the ground keeps its last figure, the building of it at the start too: shown only while something is redrawn
        float groundMs;
        int groundSeen = -1;
        void GroundCost()
        {
            if (groundSeen >= 0 && Chunks.Rebuilds != groundSeen) groundMs = Chunks.LastRebuildMs;
            else groundMs = Mathf.MoveTowards(groundMs, 0f, Time.unscaledDeltaTime * 10f);
            groundSeen = Chunks.Rebuilds;
        }

        public void ShowPanel(bool on)
        {
            panel = on;
            typing = false;
            // on foot the keys stop while it is open, or a click on a slider would take the mouse
            if (!Riding) Input.enabled = !on;
            Lock(!on);
        }

        void OnGUI()
        {
            if (!Ready || !Car) return;
            if (Event.current.type == EventType.Repaint)
            {
                float ms = Time.unscaledDeltaTime * 1000f;
                frameMs = Mathf.Lerp(frameMs, ms, 0.05f);
                if (ms > worstMs || Time.unscaledTime - worstT > 2f) { worstMs = ms; worstT = Time.unscaledTime; }
            }
            Small();
            if (panel) Panel();
            else typing = false;
        }

        void Small()
        {
            float w = 700f, x = (Screen.width - w) * 0.5f, y = Screen.height - 74f;
            GUI.Box(new Rect(x, y, w, 64f), GUIContent.none);
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            string state = (Car.Spinning ? "   NO GRIP" : "") + (Car.Sliding ? "   SLIDING" : "") + (Car.Upright ? "" : "   ON ITS SIDE (R)");
            GUI.Label(new Rect(x, y + 2f, w, 20f), $"{Spec.name}   {Car.Rb.linearVelocity.magnitude:0.0} m/s   {Car.On}   slope {Car.SlopeDeg:0} deg   engine {(Engine.On ? "on" : "OFF")}, machines notice it from {Engine.NoticeM:0} m{state}", st);
            GUI.Label(new Rect(x, y + 21f, w, 20f), Time.time - noteT < 3f ? Note : Riding ? "W S drive   A D steer   Space brake   T engine   E out   R upright   Tab panel" : Near() ? "E get in   T engine   R upright   Tab panel" : "walk to the vehicle   Tab panel", st);
            GUI.Label(new Rect(x, y + 40f, w, 20f), "PLACEHOLDER hull, stand-in rider pose" + (Tow != null ? ", stand-in sledge" : ""), st);
        }

        void Panel()
        {
            var area = new Rect(10f, 10f, 430f, Screen.height - 100f);
            GUI.Box(area, GUIContent.none);
            GUI.Box(area, GUIContent.none);
            GUILayout.BeginArea(new Rect(area.x + 8f, area.y + 6f, area.width - 16f, area.height - 12f));
            scroll = GUILayout.BeginScrollView(scroll, false, true, GUIStyle.none, GUI.skin.verticalScrollbar);
            GUILayout.BeginVertical(GUILayout.Width(area.width - 40f));
            GUILayout.Label($"frame {frameMs:0.0} ms, worst {worstMs:0.0}   snow: marks {Tracks.Ms:0.00}, ground {groundMs:0.0}, ruts {rig.Prints.LastFlushMs:0.0} ms");

            Title("Presets");
            GUILayout.BeginHorizontal();
            int k = 0;
            foreach (var n in Presets.Names())
            {
                if (k > 0 && k % 3 == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                k++;
                bool his = n == Spec.name;
                bool changed = his ? !Spec.Same(Presets.Get(n)) : Presets.HasDraft(n);
                if (GUILayout.Toggle(his, changed ? n + " *" : n, GUI.skin.button, GUILayout.Width(122f)) && !his) Switch(n);
            }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("name", GUILayout.Width(40f));
            GUI.SetNextControlName("name");
            Spec.name = GUILayout.TextField(Spec.name, 40);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save")) { Presets.Save(Spec); Touch(); }
            if (GUILayout.Button("Copy")) { var c = Spec.Copy(Presets.FreeName(Spec.name)); Presets.Leave(Spec); Presets.Save(c); Use(c); }
            if (GUILayout.Button("Undo changes")) Undo();
            if (GUILayout.Button("Delete")) DeletePreset();
            if (GUILayout.Button("Export file")) Presets.Export(Spec);
            GUILayout.EndHorizontal();
            if (Presets.Hidden > 0 && GUILayout.Button("Show the deleted project presets again")) Presets.ShowAll();
            var kept = Presets.Get(Spec.name);
            GUILayout.Label((kept == null ? "not saved yet" : kept.Same(Spec) ? "saved" : "* CHANGED, not saved (kept while you drive another, and for the next Play)") + (Presets.Note == "" ? "" : "   -   " + Presets.Note));
            if (Spec.note != "") GUILayout.Label(Spec.note);

            Title("Go to");
            GUILayout.BeginHorizontal();
            k = 0;
            foreach (var l in Course.Lanes)
            {
                if (k > 0 && k % 4 == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                k++;
                if (GUILayout.Button(l.Land ? "game's land" : l.Name, GUILayout.Width(95f))) GoTo(l);
            }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Fresh snow everywhere")) FreshSnow();
            bool t = GUILayout.Toggle(Tow != null, "Tow the sledge", GUI.skin.button);
            if (t != (Tow != null)) SetTow(t);
            GUILayout.EndHorizontal();
            GUILayout.Label("The towed sledge is a STAND-IN: the game's own sledge has no solid body and cannot be towed yet. Its load is only a weight.");
            GUILayout.BeginHorizontal();
            VehicleTracks.Press = GUILayout.Toggle(VehicleTracks.Press, "it packs the snow");
            VehicleTracks.Ruts = GUILayout.Toggle(VehicleTracks.Ruts, "it draws ruts");
            GUILayout.EndHorizontal();

            ModuleRows();

            Title("It runs on");
            var runs = (Runs)GUILayout.SelectionGrid((int)Spec.runs, new[] { "wheels", "tracks", "skis + track", "runners" }, 4);
            if (runs != Spec.runs) { Spec.runs = runs; Changed(true); }
            Title("It sounds like");
            int had = System.Array.IndexOf(sounds, VehicleSound.SetOf(Spec)), to2 = GUILayout.SelectionGrid(had, sounds, 4);
            if (to2 != had) { Spec.sound = sounds[to2]; Changed(false); }

            GUILayout.BeginHorizontal();
            GUILayout.Label("find", GUILayout.Width(40f));
            GUI.SetNextControlName("find");
            search = GUILayout.TextField(search, 30);
            GUILayout.EndHorizontal();
            string g = "";
            bool open = true;
            foreach (var r in Rows)
            {
                bool hit = search == "" || r.Tip.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0 || r.F.Name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!hit) continue;
                if (r.Group != g)
                {
                    g = r.Group;
                    open = !closed.Contains(g);
                    if (GUILayout.Button((open ? "- " : "+ ") + g)) { if (open) closed.Add(g); else closed.Remove(g); }
                }
                if (!open && search == "") continue;
                float v = (float)r.F.GetValue(Spec);
                GUILayout.Label($"{r.Tip}:  {v:0.###}");
                float to = GUILayout.HorizontalSlider(v, r.Min, r.Max);
                if (Mathf.Approximately(to, v)) continue;
                r.F.SetValue(Spec, to);
                Changed(r.Shape);
            }
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            // while he types a name the letters are not keys; Enter, Tab or Esc ends it
            var e = Event.current;
            typing = GUI.GetNameOfFocusedControl() is "name" or "find";
            if (typing && e.type == EventType.KeyUp && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.Tab || e.keyCode == KeyCode.Escape)) { GUI.FocusControl(null); GUIUtility.keyboardControl = 0; typing = false; }
        }
        public void DeletePreset()
        {
            Presets.Delete(Spec.name);
            var names = Presets.Names();
            Use(Presets.Get(Spec.name) ?? (names.Count > 0 ? Presets.Get(names[0]) : new VehicleSpec()));
        }
        static void Title(string s) { GUILayout.Space(6f); GUILayout.Label("<b>" + s + "</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = 14 }); }
    }
}
