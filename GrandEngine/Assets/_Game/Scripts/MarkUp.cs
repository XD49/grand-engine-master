using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // F9 playtest note with screenshot markup (director 2026-12-02, via the Lead). Grows the old F9 feeling marker:
    //   F9 pauses and grabs the screen first (before any marker UI draws), then shows that shot full screen with a markup layer:
    //   Pen (scribble), Box (drag), Text (click, type, Enter), red / yellow / white, Undo, Clear. A TYPE is required:
    //   Feeling (the old feeling buttons), Design, Art, Technical. The free note line is there for every type.
    //   Save writes reports/playtest/notes/<yyyy-MM-dd>/<HHmmss>_<type>_marked.png + _clean.png, logs a Telemetry "mark" line
    //   with the game moment, then resumes. Cancel / Esc resumes without saving (Esc while typing a text mark drops that text).
    // Drawn on top of every other OnGUI (GUI.depth) and it eats the mouse and keys, so nothing under it reacts. Hud.MarkOpen
    // (= Hud.Typing) stays the flag the rest of the game checks.
    public class MarkUp : MonoBehaviour
    {
        enum Phase { Off, Grab, Edit, Save }
        enum Tool { Pen, Box, Text }
        class Shape { public Tool tool; public Color col; public List<Vector2> pts = new List<Vector2>(); public Rect box; public Vector2 at; public string text = ""; }

        public static readonly string[] Types = { "Feeling", "Design", "Art", "Technical" };
        static readonly string[] TypeTips = { "how it feels", "gameplay / design", "how it looks", "a bug or code problem" };
        public static readonly string[] Feelings = { "Fun", "Tense", "Proud", "Bored", "Confused", "Frustrated", "What now?", "Too grindy", "Too easy" };
        static readonly Color[] Cols = { new Color(1f, 0.18f, 0.15f), new Color(1f, 0.86f, 0.1f), Color.white };
        static readonly string[] ColNames = { "Red", "Yellow", "White" };

        public static MarkUp I;
        public static bool On => I && I.phase != Phase.Off;
        public static string LastMarked = "", LastClean = "";

        Phase phase;
        Tool tool = Tool.Pen;
        int col;
        int type = -1;
        string feel, note = "";
        Texture2D shot;
        readonly List<Shape> shapes = new List<Shape>();
        Shape live;     // the pen stroke / box being dragged
        Shape typing;   // the text mark being typed
        float prevScale = 1f;
        Hud hud;
        readonly List<Rect> ui = new List<Rect>();
        static Texture2D white;
        static Material mat;

        public static MarkUp For(Hud h)
        {
            if (!I) I = h.gameObject.GetComponent<MarkUp>() ?? h.gameObject.AddComponent<MarkUp>();
            I.hud = h;
            return I;
        }

        // F9: pause now, grab this frame at its end (the marker draws nothing until the shot is taken).
        public void Begin()
        {
            if (phase != Phase.Off) return;
            Hud.MarkOpen = true;
            prevScale = Time.timeScale; Time.timeScale = 0f;
            shapes.Clear(); live = typing = null; type = -1; feel = null; note = ""; tool = Tool.Pen;
            phase = Phase.Grab;
            StartCoroutine(Grab());
        }

        IEnumerator Grab()
        {
            yield return new WaitForEndOfFrame();
            if (shot) Destroy(shot);
            shot = ScreenCapture.CaptureScreenshotAsTexture();
            phase = Phase.Edit;
        }

        void End()
        {
            phase = Phase.Off;
            live = typing = null;
            if (shot) { Destroy(shot); shot = null; }
            GUIUtility.keyboardControl = 0;
            Hud.MarkOpen = false;
            Time.timeScale = prevScale <= 0f ? 1f : prevScale;
        }

        public void Cancel() { if (phase == Phase.Edit) { Telemetry.Log("mark_cancel"); End(); } }

        bool CanSave => type >= 0 && (type != 0 || feel != null || note.Trim().Length > 0);

        void StartSave()
        {
            if (!CanSave || phase != Phase.Edit) return;
            Commit();
            phase = Phase.Save; // the next frame draws only the shot and the marks
            StartCoroutine(SaveRoutine());
        }

        IEnumerator SaveRoutine()
        {
            yield return new WaitForEndOfFrame();
            var marked = ScreenCapture.CaptureScreenshotAsTexture();
            string tName = Types[type].ToLowerInvariant(), stamp = System.DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture);
            string dir = NotesDir();
            string pm = Path.Combine(dir, $"{stamp}_{tName}_marked.png"), pc = Path.Combine(dir, $"{stamp}_{tName}_clean.png");
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllBytes(pm, marked.EncodeToPNG());
                File.WriteAllBytes(pc, shot.EncodeToPNG());
                LastMarked = pm; LastClean = pc;
            }
            catch (System.Exception ex) { Debug.LogWarning("F9 note: could not write the PNGs: " + ex.Message); pm = pc = ""; }
            Destroy(marked);
            Log(tName, pm, pc);
            if (hud) hud.Noted(Types[type] + (feel != null ? ": " + feel : ""));
            End();
        }

        public static string NotesDir()
        {
            string day = System.DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "reports", "playtest", "notes", day))
                                        : Path.Combine(Application.persistentDataPath, "notes", day);
        }

        void Log(string tName, string pm, string pc)
        {
            var e = EngineCore.I; var en = Engineer.I;
            Vector3 p = en ? en.transform.position : Vector3.zero;
            Telemetry.Log("mark", "type", tName, "feel", feel ?? "", "note", note.Trim(), "marked", pm, "clean", pc,
                "t", Time.time, "real_t", Time.realtimeSinceStartup, "map", TestMapsMenu.Current.ToString().ToLowerInvariant(),
                "engine", e ? e.State.ToString() : "", "gear", e ? e.Gear : 0, "rev", e ? e.Rev : 0f, "heat", e ? e.Heat : 0f,
                "in_red", e && e.InRed, "raid", Fight.RaidLive, "fight", Fight.On,
                "x", p.x, "y", p.y, "z", p.z, "marks", shapes.Count,
                "charges", GameState.Catalysts, "researched", Tech.Done.Count, "vpm", GameState.ValuePerMinute);
        }

        // ---------- drawing + input ----------
        void OnGUI()
        {
            if (phase == Phase.Off || phase == Phase.Grab || !shot) return;
            GUI.depth = -1000; // on top of every other OnGUI
            float W = Screen.width, H = Screen.height, s = Mathf.Max(0.6f, H / 1080f);
            var ev = Event.current;
            if (ev.type == EventType.Repaint || phase == Phase.Save) GUI.DrawTexture(new Rect(0, 0, W, H), shot, ScaleMode.StretchToFill, false);
            DrawShapes(s);
            if (phase == Phase.Save) { if (ev.type != EventType.Repaint && ev.type != EventType.Layout) ev.Use(); return; }

            if (ev.type == EventType.Layout) ui.Clear();
            Keys(ev);
            Panels(s, W, H);
            Canvas(ev, s);
            // nothing under the marker gets the mouse or keys
            if (ev.isMouse || ev.isKey || ev.type == EventType.ScrollWheel) ev.Use();
        }

        void Keys(Event ev)
        {
            if (ev.type != EventType.KeyDown) return;
            if (typing != null && GUIUtility.keyboardControl != 0) Commit(); // clicked into the note line: the text mark is done
            if (typing != null)
            {
                if (ev.keyCode == KeyCode.Escape) { typing = null; ev.Use(); return; }
                if (ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter) { Commit(); ev.Use(); return; }
                if (ev.keyCode == KeyCode.Backspace) { if (typing.text.Length > 0) typing.text = typing.text.Substring(0, typing.text.Length - 1); ev.Use(); return; }
                char c = ev.character;
                if (c >= ' ' && c != 127 && typing.text.Length < 80) typing.text += c;
                ev.Use();
                return;
            }
            if (ev.keyCode == KeyCode.Escape) { ev.Use(); Cancel(); return; }
            if (GUIUtility.keyboardControl != 0) // the note line has focus: Enter saves
            {
                if ((ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter) && CanSave) { ev.Use(); StartSave(); }
                return;
            }
            if (ev.control && ev.keyCode == KeyCode.Z) { Undo(); ev.Use(); }
        }

        void Commit()
        {
            if (typing != null && typing.text.Trim().Length > 0) shapes.Add(typing);
            typing = null;
        }

        void Undo() { if (typing != null) typing = null; else if (shapes.Count > 0) shapes.RemoveAt(shapes.Count - 1); }

        bool OverUi(Vector2 m) { foreach (var r in ui) if (r.Contains(m)) return true; return false; }

        void Canvas(Event ev, float s)
        {
            var m = ev.mousePosition;
            if (ev.type == EventType.MouseDown && ev.button == 0 && !OverUi(m))
            {
                GUIUtility.keyboardControl = 0;
                Commit();
                if (tool == Tool.Text) typing = new Shape { tool = Tool.Text, col = Cols[col], at = m };
                else { live = new Shape { tool = tool, col = Cols[col] }; live.pts.Add(m); live.box = new Rect(m, Vector2.zero); }
                ev.Use();
            }
            else if (ev.type == EventType.MouseDrag && live != null)
            {
                if (live.tool == Tool.Pen) { if ((m - live.pts[live.pts.Count - 1]).sqrMagnitude > 4f) live.pts.Add(m); }
                else live.box = Rect.MinMaxRect(Mathf.Min(live.pts[0].x, m.x), Mathf.Min(live.pts[0].y, m.y), Mathf.Max(live.pts[0].x, m.x), Mathf.Max(live.pts[0].y, m.y));
                ev.Use();
            }
            else if (ev.type == EventType.MouseUp && live != null)
            {
                bool keep = live.tool == Tool.Pen ? live.pts.Count > 0 : live.box.width > 3f && live.box.height > 3f;
                if (keep) shapes.Add(live);
                live = null;
                ev.Use();
            }
        }

        void Panels(float s, float W, float H)
        {
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(16 * s), fontStyle = FontStyle.Bold };
            var lab = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * s) };
            var head = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20 * s), fontStyle = FontStyle.Bold };
            lab.normal.textColor = head.normal.textColor = Color.white;
            Color bg = new Color(0.03f, 0.06f, 0.09f, 0.88f);

            // top bar: tools, colours, undo / clear
            float bh = 40 * s, bw = 86 * s, gap = 6 * s, x = 12 * s, y = 12 * s;
            var bar = new Rect(x - 6 * s, y - 6 * s, 3 * (bw + gap) + 20 * s + 3 * (bh + gap) + 20 * s + 2 * (bw + gap) + 6 * s, bh + 12 * s);
            Box(bar, bg);
            string[] tools = { "Pen", "Box", "Text" };
            for (int i = 0; i < 3; i++)
            {
                if (Toggle(new Rect(x, y, bw, bh), tools[i], (int)tool == i, btn)) { Commit(); tool = (Tool)i; }
                x += bw + gap;
            }
            x += 20 * s;
            for (int i = 0; i < Cols.Length; i++)
            {
                var r = new Rect(x, y, bh, bh);
                if (col == i) Fill(new Rect(r.x - 3 * s, r.y - 3 * s, r.width + 6 * s, r.height + 6 * s), Color.white);
                Fill(r, Color.black); Fill(new Rect(r.x + 3 * s, r.y + 3 * s, r.width - 6 * s, r.height - 6 * s), Cols[i]);
                if (GUI.Button(r, new GUIContent("", ColNames[i]), GUIStyle.none)) { col = i; if (typing != null) typing.col = Cols[i]; }
                x += bh + gap;
            }
            x += 20 * s;
            if (GUI.Button(new Rect(x, y, bw, bh), "Undo", btn)) Undo();
            x += bw + gap;
            if (GUI.Button(new Rect(x, y, bw, bh), "Clear", btn)) { shapes.Clear(); typing = null; }
            ui.Add(bar);
            string help = tool == Tool.Pen ? "Drag to draw" : tool == Tool.Box ? "Drag a box" : typing != null ? "Type, then ENTER (ESC drops it)" : "Click where the words go";
            GUI.Label(new Rect(bar.xMax + 12 * s, y + 8 * s, 420 * s, 26 * s), help, Shadowed(lab));

            // bottom panel: TYPE row, feelings, note, save / cancel
            bool feelRow = type == 0;
            float pw = Mathf.Min(W - 24 * s, 980 * s), ph = (feelRow ? 268 : 196) * s;
            var p = new Rect((W - pw) / 2f, H - ph - 12 * s, pw, ph);
            Box(p, bg); ui.Add(p);
            float px = p.x + 14 * s, py = p.y + 10 * s;
            GUI.Label(new Rect(px, py, 140 * s, 30 * s), "TYPE", head);
            float tw = (pw - 28 * s - 90 * s - 3 * gap) / 4f;
            for (int i = 0; i < Types.Length; i++)
            {
                var r = new Rect(px + 90 * s + i * (tw + gap), py - 2 * s, tw, 38 * s);
                if (Toggle(r, new GUIContent(Types[i], TypeTips[i]), type == i, btn)) { type = i; if (i != 0) feel = null; }
            }
            py += 46 * s;
            if (feelRow)
            {
                float fw = (pw - 28 * s - 8 * gap) / 9f;
                var small = new GUIStyle(btn) { fontSize = Mathf.RoundToInt(13 * s), wordWrap = true };
                for (int i = 0; i < Feelings.Length; i++)
                    if (Toggle(new Rect(px + i * (fw + gap), py, fw, 58 * s), Feelings[i], feel == Feelings[i], small)) feel = feel == Feelings[i] ? null : Feelings[i];
                py += 70 * s;
            }
            GUI.Label(new Rect(px, py, pw, 24 * s), type < 0 ? "Pick a TYPE first. Then a few words (optional), and Save." : "Note (optional), ENTER or Save:", lab);
            py += 26 * s;
            GUI.SetNextControlName("marknote");
            var tf = new GUIStyle(GUI.skin.textField) { fontSize = Mathf.RoundToInt(17 * s) };
            note = GUI.TextField(new Rect(px, py, pw - 28 * s, 36 * s), note, 200, tf);
            py += 46 * s;
            bool was = GUI.enabled; GUI.enabled = CanSave;
            if (GUI.Button(new Rect(px, py, 180 * s, 40 * s), "Save", btn)) StartSave();
            GUI.enabled = was;
            if (GUI.Button(new Rect(px + 190 * s, py, 180 * s, 40 * s), "Cancel (ESC)", btn)) Cancel();
            GUI.Label(new Rect(px + 384 * s, py + 8 * s, pw - 400 * s, 26 * s), "Saves to reports/playtest/notes/", lab);
            if (!string.IsNullOrEmpty(GUI.tooltip)) GUI.Label(new Rect(px + 90 * s, p.y - 28 * s, 400 * s, 26 * s), GUI.tooltip, Shadowed(lab));
        }

        bool Toggle(Rect r, string t, bool on, GUIStyle st) => Toggle(r, new GUIContent(t), on, st);
        bool Toggle(Rect r, GUIContent t, bool on, GUIStyle st)
        {
            var c = GUI.backgroundColor;
            if (on) GUI.backgroundColor = new Color(1f, 0.75f, 0.2f);
            bool hit = GUI.Button(r, t, st);
            GUI.backgroundColor = c;
            return hit;
        }

        static GUIStyle Shadowed(GUIStyle st) { var o = new GUIStyle(st); o.normal.textColor = Color.white; return o; }

        static void Fill(Rect r, Color c)
        {
            if (!white) { white = new Texture2D(1, 1); white.SetPixel(0, 0, Color.white); white.Apply(); }
            var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, white); GUI.color = o;
        }
        static void Box(Rect r, Color c) => Fill(r, c);

        // ---------- marks ----------
        void DrawShapes(float s)
        {
            var ev = Event.current;
            if (ev.type != EventType.Repaint) return;
            float th = Mathf.Max(2f, 4f * s);
            var text = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(28 * s), fontStyle = FontStyle.Bold, wordWrap = false };
            if (BeginGL())
            {
                foreach (var sh in shapes) Lines(sh, th);
                if (live != null) Lines(live, th);
                GL.PopMatrix();
            }
            foreach (var sh in shapes) if (sh.tool == Tool.Text) Words(sh, text, false);
            if (typing != null) Words(typing, text, true);
        }

        static void Words(Shape sh, GUIStyle st, bool caret)
        {
            string t = sh.text + (caret && (Time.realtimeSinceStartup % 1f) < 0.55f ? "|" : "");
            if (t.Length == 0) t = caret ? " " : "";
            var size = st.CalcSize(new GUIContent(t));
            var r = new Rect(sh.at.x, sh.at.y - size.y * 0.5f, size.x + 4, size.y);
            // tinted with contentColor: the label skin's own text colour won out over normal.textColor (red came out grey)
            var fg = new GUIStyle(st); fg.normal.textColor = Color.white;
            float o = Mathf.Max(1f, st.fontSize / 14f);
            var cc = GUI.contentColor; GUI.contentColor = new Color(0, 0, 0, 0.9f);
            foreach (var d in new[] { new Vector2(o, o), new Vector2(-o, o), new Vector2(o, -o), new Vector2(-o, -o) })
                GUI.Label(new Rect(r.x + d.x, r.y + d.y, r.width, r.height), t, fg);
            GUI.contentColor = sh.col;
            GUI.Label(r, t, fg);
            GUI.contentColor = cc;
        }

        static void Lines(Shape sh, float th)
        {
            if (sh.tool == Tool.Pen)
            {
                for (int i = 0; i < sh.pts.Count; i++)
                {
                    var a = sh.pts[i];
                    Dot(a, th * 0.5f, sh.col);
                    if (i > 0) Seg(sh.pts[i - 1], a, th, sh.col);
                }
            }
            else if (sh.tool == Tool.Box)
            {
                var b = sh.box;
                Seg(new Vector2(b.xMin, b.yMin), new Vector2(b.xMax, b.yMin), th, sh.col);
                Seg(new Vector2(b.xMax, b.yMin), new Vector2(b.xMax, b.yMax), th, sh.col);
                Seg(new Vector2(b.xMax, b.yMax), new Vector2(b.xMin, b.yMax), th, sh.col);
                Seg(new Vector2(b.xMin, b.yMax), new Vector2(b.xMin, b.yMin), th, sh.col);
                foreach (var c in new[] { new Vector2(b.xMin, b.yMin), new Vector2(b.xMax, b.yMin), new Vector2(b.xMax, b.yMax), new Vector2(b.xMin, b.yMax) }) Dot(c, th * 0.5f, sh.col);
            }
        }

        static bool BeginGL()
        {
            if (!mat)
            {
                var sh = Shader.Find("Hidden/Internal-Colored"); if (!sh) return false;
                mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
                mat.SetInt("_ZWrite", 0);
                mat.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            }
            mat.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix(0f, Screen.width, Screen.height, 0f); // y down, the same space as GUI
            return true;
        }

        static void Seg(Vector2 a, Vector2 b, float th, Color c)
        {
            var d = b - a; if (d.sqrMagnitude < 1e-4f) return;
            var n = new Vector2(-d.y, d.x).normalized * th * 0.5f;
            GL.Begin(GL.QUADS); GL.Color(c);
            GL.Vertex3(a.x + n.x, a.y + n.y, 0); GL.Vertex3(b.x + n.x, b.y + n.y, 0);
            GL.Vertex3(b.x - n.x, b.y - n.y, 0); GL.Vertex3(a.x - n.x, a.y - n.y, 0);
            GL.End();
        }

        static void Dot(Vector2 p, float r, Color c)
        {
            GL.Begin(GL.TRIANGLES); GL.Color(c);
            const int N = 8;
            for (int i = 0; i < N; i++)
            {
                float a0 = i * Mathf.PI * 2f / N, a1 = (i + 1) * Mathf.PI * 2f / N;
                GL.Vertex3(p.x, p.y, 0); GL.Vertex3(p.x + Mathf.Cos(a0) * r, p.y + Mathf.Sin(a0) * r, 0); GL.Vertex3(p.x + Mathf.Cos(a1) * r, p.y + Mathf.Sin(a1) * r, 0);
            }
            GL.End();
        }

        // ---------- scripted samples (tests / captures) ----------
        public void ScriptMark(int t, string f, string n, System.Action<MarkUpScript> draw)
        {
            type = t; feel = f; note = n ?? "";
            draw?.Invoke(new MarkUpScript(this));
        }
        public bool Editing => phase == Phase.Edit;
        public void ScriptSave() => StartSave();
        public class MarkUpScript
        {
            readonly MarkUp m; public MarkUpScript(MarkUp m) { this.m = m; }
            public void Pen(int c, params Vector2[] pts) { var sh = new Shape { tool = Tool.Pen, col = Cols[c] }; sh.pts.AddRange(pts); m.shapes.Add(sh); }
            public void Box(int c, Rect r) => m.shapes.Add(new Shape { tool = Tool.Box, col = Cols[c], box = r });
            public void Text(int c, Vector2 at, string t) => m.shapes.Add(new Shape { tool = Tool.Text, col = Cols[c], at = at, text = t });
        }

        void OnDestroy() { if (I == this) { if (phase != Phase.Off) End(); I = null; } }
    }
}
