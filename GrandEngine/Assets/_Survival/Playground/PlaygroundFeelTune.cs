using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Playground
{
    // B24 (the director, 12-23): the playground's live sliders live through a Play restart, and the jump has its height and its air time.
    // Only values moved away from the built-in ones are kept, in UserSettings/PlaygroundTune.txt (this computer only, not in git). The gates (batch mode) never read it
    public sealed class PlaygroundFeelTune : MonoBehaviour
    {
        // the slider rows of the panel, by their field in FreeClimbSettings
        static readonly string[] Fields =
        {
            "drainMove", "drainHold", "lungeCost", "catchCost", "coldMul", "windMul", "rateUp", "rateDown", "rateSide", "slideSpeed",
            "looseSnowMax", "overhangDeg", "slopeFrom", "bareTo", "slopeCost", "slopeRate", "warnShake", "wallFall", "slopeTumble", "getUp", "pushFar", "topTakeS",
            "lineOn", "lineOld", "lineSide", "lineUp", "lineLong", "lineThick"
        };
        const string JumpH = "jump height", JumpT = "jump air time", GapC = "gap catch";
        // the rows' ranges (the Lead, 12-23)
        public const float JumpLeastM = 0.5f, JumpMostM = 1f, AirLeastS = 0.45f, AirMostS = 0.9f;
        public static string FilePath => Path.Combine(Path.GetDirectoryName(Application.dataPath), "UserSettings", "PlaygroundTune.txt");
        /// <summary>The gate points this at a file of its own; null: the real one, and in batch mode none</summary>
        public static string TestPath;
        // Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            TestPath = null;
        }
        static string UsePath => TestPath ?? (Application.isBatchMode ? null : FilePath);

        public float JumpHeight, JumpAir;
        /// <summary>A jump that falls short ends with his hands on the far edge (Coder 5)</summary>
        public bool GapCatch = true;
        bool gapSet;
        FreeClimber climb;
        FreeClimbSettings s;
        Walker walker;
        MoveAct act;
        readonly Dictionary<string, float> built = new Dictionary<string, float>();
        string lastText = "";
        float dirtyT = -1f;
        public int Changed { get; private set; }
        public float Gravity => walker && walker.Settings != null ? walker.Settings.gravity : 0f;

        public void Begin(FreeClimbSettings settings, Walker w, MoveAct a, FreeClimber c)
        {
            climb = c;
            s = settings;
            walker = w;
            act = a;
            built.Clear();
            foreach (var f in Fields) built[f] = Get(f);
            built[JumpH] = a.settings.jumpM;
            built[JumpT] = a.settings.jumpAirS;
            GapCatch = !c.Climber || c.BodyRules.gapCatch;
            gapSet = GapCatch;
            built[GapC] = GapCatch ? 1f : 0f;
            JumpHeight = built[JumpH];
            JumpAir = built[JumpT];
            Load();
            lastText = Text();
        }
        float Get(string f) => System.Convert.ToSingle(typeof(FreeClimbSettings).GetField(f).GetValue(s));
        void Set(string f, float v)
        {
            var field = typeof(FreeClimbSettings).GetField(f);
            if (field.FieldType == typeof(int)) field.SetValue(s, Mathf.RoundToInt(v));
            else if (field.FieldType == typeof(bool)) field.SetValue(s, v > 0.5f);
            else field.SetValue(s, v);
        }
        float Now(string k) => k == JumpH ? JumpHeight : k == JumpT ? JumpAir : k == GapC ? (GapCatch ? 1f : 0f) : Get(k);
        string Text()
        {
            var moved = built.Where(b => Mathf.Abs(Now(b.Key) - b.Value) > 0.0005f).Select(b => b.Key + "=" + Now(b.Key).ToString("0.####", CultureInfo.InvariantCulture)).ToArray();
            Changed = moved.Length;
            return string.Join("\n", moved);
        }
        void Load()
        {
            var path = UsePath;
            if (path == null || !File.Exists(path)) return;
            foreach (var line in File.ReadAllLines(path))
            {
                int i = line.IndexOf('=');
                if (i <= 0) continue;
                var k = line.Substring(0, i);
                if (!built.ContainsKey(k)) continue;
                if (!float.TryParse(line.Substring(i + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) continue;
                if (k == JumpH) JumpHeight = v;
                else if (k == JumpT) JumpAir = v;
                else if (k == GapC) GapCatch = v > 0.5f;
                else Set(k, v);
            }
        }
        public void Save()
        {
            var path = UsePath;
            if (path == null || s == null) return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, Text());
        }
        /// <summary>Every slider back to the built-in value</summary>
        public void BackToBuilt()
        {
            foreach (var b in built)
            {
                if (b.Key == JumpH) JumpHeight = b.Value;
                else if (b.Key == JumpT) JumpAir = b.Value;
                else if (b.Key == GapC) GapCatch = b.Value > 0.5f;
                else Set(b.Key, b.Value);
            }
        }
        void OnDestroy()
        {
            if (dirtyT >= 0f) Save();
        }
        void Update()
        {
            if (s == null || !walker || !act) return;
            var t = Text();
            if (t != lastText)
            {
                lastText = t;
                dirtyT = 0.5f;
            }
            else if (dirtyT >= 0f)
            {
                dirtyT -= Time.unscaledDeltaTime;
                if (dirtyT < 0f) Save();
            }
            JumpStep();
        }
        // Coder 5's jump has both as live settings: how high, and how long in the air
        float heightSet = -1f;
        float airSet = -1f;
        void JumpStep()
        {
            // only when it was moved here: the walker gate sets these itself
            if (JumpHeight != heightSet || JumpAir != airSet)
            {
                heightSet = JumpHeight;
                airSet = JumpAir;
                act.settings.jumpM = Mathf.Clamp(JumpHeight, JumpLeastM, JumpMostM);
                act.settings.jumpAirS = Mathf.Clamp(JumpAir, AirLeastS, AirMostS);
            }
            if (GapCatch == gapSet || !climb || !climb.Climber) return;
            gapSet = GapCatch;
            climb.BodyRules.gapCatch = GapCatch;
        }
    }
}
