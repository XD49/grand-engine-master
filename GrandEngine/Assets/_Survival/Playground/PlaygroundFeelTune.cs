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
            "looseSnowMax", "overhangDeg", "slopeFrom", "bareTo", "slopeCost", "slopeRate", "warnShake"
        };
        const string JumpH = "jump height", JumpT = "jump air time";
        // the rows' ranges (the Lead, 12-23)
        public const float JumpLeastM = 0.5f, JumpMostM = 1f, AirLeastS = 0.45f, AirMostS = 0.9f;
        public static string FilePath => Path.Combine(Path.GetDirectoryName(Application.dataPath), "UserSettings", "PlaygroundTune.txt");
        /// <summary>The gate points this at a file of its own; null: the real one, and in batch mode none</summary>
        public static string TestPath;
        static string UsePath => TestPath ?? (Application.isBatchMode ? null : FilePath);

        public float JumpHeight, JumpAir;
        FreeClimbSettings s;
        Walker walker;
        MoveAct act;
        readonly Dictionary<string, float> built = new Dictionary<string, float>();
        string lastText = "";
        float dirtyT = -1f;
        // the walk's gravity as it is built, and the player's own copy of the walk settings while the air time is changed
        float g0;
        WalkerSettings own;
        int jumps;
        bool inJump;
        float jumpT, jumpY;
        public int Changed { get; private set; }
        public float Gravity => walker && walker.Settings != null ? walker.Settings.gravity : 0f;

        public static float AirOf(float heightM, float gravity) => 2f * Mathf.Sqrt(2f * Mathf.Max(0f, heightM) / Mathf.Max(0.01f, gravity));

        public void Begin(FreeClimbSettings settings, Walker w, MoveAct a)
        {
            s = settings;
            walker = w;
            act = a;
            g0 = w.Settings.gravity;
            jumps = a.Jumps;
            built.Clear();
            foreach (var f in Fields) built[f] = Get(f);
            built[JumpH] = a.settings.jumpM;
            built[JumpT] = AirOf(a.settings.jumpM, g0);
            JumpHeight = built[JumpH];
            JumpAir = built[JumpT];
            Load();
            lastText = Text();
        }
        float Get(string f) => (float)typeof(FreeClimbSettings).GetField(f).GetValue(s);
        void Set(string f, float v) => typeof(FreeClimbSettings).GetField(f).SetValue(s, v);
        float Now(string k) => k == JumpH ? JumpHeight : k == JumpT ? JumpAir : Get(k);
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
        // The jump's speed up is made from its height and the walk's gravity (MoveAct), so an air time of its own is a gravity of its own:
        // g = 8 h / T^2, from the ground he stands on till he lands. A fall that is no jump keeps the built-in gravity
        void JumpStep()
        {
            if (own == null && Mathf.Abs(JumpHeight - built[JumpH]) < 0.0005f && Mathf.Abs(JumpAir - built[JumpT]) < 0.0005f) return;
            if (own == null)
            {
                own = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(walker.Settings));
                walker.Settings = own;
            }
            act.settings.jumpM = Mathf.Clamp(JumpHeight, JumpLeastM, JumpMostM);
            float air = Mathf.Clamp(JumpAir, AirLeastS, AirMostS);
            float g = 8f * act.settings.jumpM / (air * air);
            float y = walker.transform.position.y;
            if (act.Jumps != jumps)
            {
                jumps = act.Jumps;
                inJump = true;
                jumpT = 0f;
                jumpY = y;
            }
            jumpT += Time.deltaTime;
            // landed, or he falls past the ground he jumped from
            if (inJump && ((walker.Grounded && jumpT > 0.1f) || y < jumpY - 0.3f)) inJump = false;
            own.gravity = walker.Grounded || inJump ? g : g0;
        }
    }
}
