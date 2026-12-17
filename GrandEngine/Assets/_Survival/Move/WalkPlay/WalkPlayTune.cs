using System.Collections.Generic;
using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.WalkPlay
{
    // WALK-PLAY: the live slider panel (backquote opens it; the cursor is free while it is open). Every slider changes a Play copy
    // (MoveSettings, the walker, the camera, AnimSettings, WalkFeel), never an asset. Save writes the preset json; Reset puts the
    // game's values back. A saved preset is read at the next Play.
    public sealed class WalkPlayTune : MonoBehaviour
    {
        public sealed class Slider { public string Group, Name, Fmt; public float Min, Max, Game; public System.Func<float> Get; public System.Action<float> Set; }
        public readonly List<Slider> All = new List<Slider>();
        public bool Open; public WalkPlayHost Host;
        public static string PresetPath => System.IO.Path.Combine(Application.dataPath, "_Survival/Move/WalkPlay/Settings/WalkPlay_preset.json");
        public string Said = "";
        Vector2 scroll; bool built;

        void Add(string g, string n, float min, float max, System.Func<float> get, System.Action<float> set, string fmt = "0.00")
            => All.Add(new Slider { Group = g, Name = n, Min = min, Max = max, Get = get, Set = set, Fmt = fmt, Game = get() });

        public void Build(MoveSettings m, WalkerSettings w, CameraSettings c, AnimSettings a, WalkFeel f)
        {
            var gs = m.ground; var sp = m.player; var sl = m.slope; var pk = m.pack; var cl = m.climb;
            Add("walk", "walk speed, m/s (x speed mul)", 0.5f, 3f, () => sp.walkSpeed, v => sp.walkSpeed = v);
            Add("walk", "run speed (Shift), m/s", 1f, 5f, () => sp.sprintSpeed, v => sp.sprintSpeed = v);
            Add("walk", "speed mul (player)", 0.5f, 2f, () => cl.walkSpeedMul, v => cl.walkSpeedMul = v);
            Add("walk", "to full speed, firm, s", 0.02f, 1.5f, () => gs.accelTime, v => gs.accelTime = v);
            Add("walk", "to full speed, deep, s", 0.02f, 2f, () => gs.deepAccelTime, v => gs.deepAccelTime = v);
            Add("walk", "stop time, s (-1 = as to full speed)", -1f, 1.5f, () => f.stopTimeS, v => f.stopTimeS = v < -0.5f ? -1f : Mathf.Max(0.02f, v));
            Add("walk", "turn rate, deg/s", 60f, 1080f, () => w.turnSpeedDeg, v => w.turnSpeedDeg = v, "0");
            for (int k = 1; k <= 3; k++)
            {
                int kk = k; float cm = gs.snow[k].ratio * sp.leg * 100f;
                Add("snow", $"speed share at {cm:0} cm loose", 0.02f, 1f, () => gs.snow[kk].speed, v => gs.snow[kk].speed = v);
            }
            Add("snow", "plough extra share (deep)", 0.3f, 1f, () => gs.ploughSpeed, v => gs.ploughSpeed = v);
            Add("snow", "trail: share packed per pass", 0f, 1f, () => pk.passShare, v => pk.passShare = v);
            Add("snow", "trail: same walker repacks after, s", 0f, 10f, () => pk.passGap, v => pk.passGap = v, "0.0");
            Add("slope", "uphill slow (Tobler k)", 0f, 5f, () => sl.toblerK, v => sl.toblerK = v);
            Add("slope", "downhill faster, share", 0f, 0.6f, () => sl.downBonus, v => sl.downBonus = v);
            if (a != null)
            {
                var st = a.stride; var ln = a.lean; var fe = a.feel;
                Add("body", "cadence: walk clip speed (lower = quicker steps)", 0.7f, 2.4f, () => st.walkClipSpeed, v => st.walkClipSpeed = v);
                Add("body", "cadence: fastest playback", 1f, 2.2f, () => st.maxRate, v => st.maxRate = v);
                Add("body", "lean per slope deg", 0f, 1f, () => ln.perSlopeDeg, v => ln.perSlopeDeg = v);
                Add("body", "lean max, deg", 0f, 30f, () => ln.maxDeg, v => ln.maxDeg = v, "0.0");
                Add("body", "run lean, deg", 0f, 20f, () => fe.runLeanDeg, v => fe.runLeanDeg = v, "0.0");
                Add("body", "load lean at full load, deg", 0f, 25f, () => fe.loadLeanDeg, v => fe.loadLeanDeg = v, "0.0");
            }
            Add("camera", "bob per step, cm", 0f, 8f, () => f.bobCm, v => f.bobCm = v, "0.0");
            Add("camera", "sway per stride, cm", 0f, 6f, () => f.swayCm, v => f.swayCm = v, "0.0");
            Add("camera", "lag, s", 0f, 0.4f, () => f.lagS, v => f.lagS = v, "0.00");
            Add("camera", "field of view, deg", 50f, 90f, () => c.fov, v => c.fov = v, "0");
            Add("camera", "run zoom, deg", 0f, 15f, () => c.sprintFov, v => c.sprintFov = v, "0.0");
            Add("sound", "step length, m", 0.3f, 1.5f, () => f.stepM, v => f.stepM = v);
            Add("sound", "step volume", 0f, 1f, () => f.stepVol, v => f.stepVol = v);
            Add("sound", "breath every, s", 1f, 8f, () => f.breathEveryS, v => f.breathEveryS = v, "0.0");
            Add("sound", "tired breath under stamina, %", 0f, 60f, () => f.tiredAt, v => f.tiredAt = v, "0");
            Add("sound", "breath volume", 0f, 1f, () => f.breathVol, v => f.breathVol = v);
            Add("load", "carried, kg (L cycles 0/20/35)", 0f, 45f, () => f.loadKg, v => f.loadKg = v, "0");
            built = true;
            Said = Load() ? "preset read: " + PresetPath.Replace(Application.dataPath, "Assets") : "game values (no preset saved)";
        }

        [System.Serializable] sealed class Preset { public List<string> names = new(); public List<float> values = new(); }
        public void Save()
        {
            var p = new Preset(); foreach (var s in All) { p.names.Add(s.Name); p.values.Add(s.Get()); }
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PresetPath));
            System.IO.File.WriteAllText(PresetPath, JsonUtility.ToJson(p, true));
            Said = "saved " + System.DateTime.Now.ToString("HH:mm:ss");
        }
        bool Load()
        {
            if (!System.IO.File.Exists(PresetPath)) return false;
            var p = JsonUtility.FromJson<Preset>(System.IO.File.ReadAllText(PresetPath)); if (p == null) return false;
            for (int i = 0; i < p.names.Count && i < p.values.Count; i++) foreach (var s in All) if (s.Name == p.names[i]) s.Set(p.values[i]);
            return true;
        }
        public void ResetAll() { foreach (var s in All) s.Set(s.Game); Said = "game values back (not saved)"; }
        public int Changed { get { int n = 0; foreach (var s in All) if (Mathf.Abs(s.Get() - s.Game) > 1e-4f) n++; return n; } }

        void OnGUI()
        {
            if (!built || !Open || Host == null) return;
            float w = 560f, h = Mathf.Min(Screen.height - 20f, 900f), x = Screen.width - w - 10f;
            GUI.color = Color.white; GUI.Box(new Rect(x, 10, w, h), GUIContent.none); GUI.Box(new Rect(x, 10, w, h), GUIContent.none);
            GUILayout.BeginArea(new Rect(x + 8, 16, w - 16, h - 12));
            GUILayout.Label($"<b>WALK-PLAY sliders</b>   ` closes   {Changed} changed from the game   {Said}", Rich);
            GUILayout.Label(Host.Readout(), Rich);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save preset", GUILayout.Width(120))) Save();
            if (GUILayout.Button("Reset to game", GUILayout.Width(120))) ResetAll();
            GUILayout.EndHorizontal();
            scroll = GUILayout.BeginScrollView(scroll);
            string group = null;
            foreach (var s in All)
            {
                if (s.Group != group) { group = s.Group; GUILayout.Label($"<b>{group}</b>", Rich); }
                float v = s.Get();
                GUILayout.BeginHorizontal();
                bool diff = Mathf.Abs(v - s.Game) > 1e-4f;
                GUILayout.Label((diff ? "<color=#ffd060>" : "") + s.Name + (diff ? "</color>" : ""), Rich, GUILayout.Width(250));
                float nv = GUILayout.HorizontalSlider(v, s.Min, s.Max, GUILayout.Width(150));
                GUILayout.Label(v.ToString(s.Fmt) + (diff ? $"  <color=#9a9a9a>game {s.Game.ToString(s.Fmt)}</color>" : ""), Rich, GUILayout.Width(120));
                GUILayout.EndHorizontal();
                if (!Mathf.Approximately(nv, v)) s.Set(nv);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
        static GUIStyle rich; static GUIStyle Rich => rich ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
    }
}
