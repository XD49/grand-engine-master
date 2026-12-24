using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.ClothBlow
{
    // CLOTH-WIND-1 (Lead 12-24): a torn cloth on a mast, moved by a vertex shader (GE/Survival/ClothWind). No physics, no collision.
    // The wind is the game's own at that place: SnowRig.ReadingAt(the cloth's middle).WindMs, the number the cold rules use (the
    // weather's wind, stronger with height, less behind a shelter), and SnowRig.WindToward for where it blows.
    [Serializable]
    public sealed class ClothWindSettings
    {
        [Tooltip("How far it leans: the lean's tangent = this x wind x wind (0.32: 25 degrees at 1.2 m/s, 52 at 2, 79 at 4)")] public float leanK = 0.32f;
        [Tooltip("The slow wave down the cloth in no wind, radians: a hanging cloth is never quite still")] public float stillRad = 0.03f;
        [Tooltip("The slow wave at swayFullMs and more, radians")] public float swayRad = 0.26f;
        [Tooltip("The wind at which the slow wave is full, m/s")] public float swayFullMs = 2.2f;
        [Tooltip("Slow waves a second in no wind")] public float swayHz = 0.12f;
        [Tooltip("More slow waves a second for each m/s")] public float swayHzPerMs = 0.24f;
        [Tooltip("The slow wave's length down the cloth, m")] public float swayM = 7f;
        [Tooltip("The hard flap begins at this wind, m/s")] public float snapFromMs = 1.2f;
        [Tooltip("The hard flap is full at this wind, m/s")] public float snapFullMs = 3.5f;
        [Tooltip("The hard flap at its full, radians")] public float snapRad = 0.5f;
        [Tooltip("Hard flaps a second for each m/s")] public float snapHzPerMs = 0.75f;
        [Tooltip("The hard flap's length down the cloth, m")] public float snapM = 2.6f;
        [Tooltip("How far the torn strips move apart from each other (0 = as one)")] public float strips = 1f;
        [Tooltip("Sideways sway at swayFullMs, radians")] public float sideRad = 0.12f;
        [Tooltip("Gusts: the wind at the cloth goes up and down by this share")] public float gust = 0.22f;
        [Tooltip("A gust comes about every, s")] public float gustEveryS = 4f;
        [Tooltip("The cloth follows a change of wind or direction in about, s")] public float followS = 1.2f;
    }

    public sealed class ClothWind : MonoBehaviour
    {
        static readonly int idDown = Shader.PropertyToID("_Down"), idWave = Shader.PropertyToID("_Wave"), idSnap = Shader.PropertyToID("_Snap"), idTwist = Shader.PropertyToID("_Twist");
        /// <summary>One set of numbers for every cloth (the live panel's)</summary>
        public static ClothWindSettings S = new ClothWindSettings();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { S = new ClothWindSettings(); rig = null; }
        static OneRig rig;
        public float DropM = 6.394f;
        /// <summary>The wind it was given last, m/s (before the gusts), and with the gusts</summary>
        public float WindMs { get; private set; } public float NowMs { get; private set; } public float LeanDeg { get; private set; }
        public Vector2 Toward { get; private set; } = Vector2.up;
        Material mat; float read, slow, side, fast, seed; bool begun;

        void Start()
        {
            var r = GetComponent<MeshRenderer>(); mat = r.material; seed = Mathf.Repeat(transform.position.x * 0.731f + transform.position.z * 1.377f, 97f); slow = seed; fast = seed * 2.3f; side = seed * 0.7f;
            // it moves in the shader: the box Unity culls by must hold every way it can blow
            r.localBounds = new Bounds(Vector3.zero, Vector3.one * (2f * DropM + 7f)); Read();
        }
        void OnDestroy() { if (mat) Destroy(mat); }
        void Read()
        {
            read = 0.25f; if (!rig) rig = FindAnyObjectByType<OneRig>(); if (!rig || rig.Snow == null || rig.Snow.Weather == null) return;
            WindMs = rig.Snow.ReadingAt(transform.position + Vector3.down * (DropM * 0.5f)).WindMs; want = rig.Snow.WindToward;
            if (!begun) { begun = true; NowMs = WindMs; Toward = want; }
        }
        Vector2 want = Vector2.up;
        void Update()
        {
            float dt = Time.deltaTime; read -= dt; if (read <= 0f) Read();
            float g = Mathf.PerlinNoise(Time.time / Mathf.Max(0.1f, S.gustEveryS), seed) * 2f - 1f, k = 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, S.followS));
            NowMs = Mathf.Lerp(NowMs, WindMs * (1f + S.gust * g), k); float turn = Vector2.SignedAngle(Toward, want) * k * Mathf.Deg2Rad, c = Mathf.Cos(turn), n = Mathf.Sin(turn); Toward = new Vector2(Toward.x * c - Toward.y * n, Toward.x * n + Toward.y * c).normalized;
            float v = NowMs, sway = Mathf.SmoothStep(0f, 1f, v / Mathf.Max(0.1f, S.swayFullMs)), hard = Mathf.Clamp01((v - S.snapFromMs) / Mathf.Max(0.1f, S.snapFullMs - S.snapFromMs));
            const float P = 2f * Mathf.PI; float hz = S.swayHz + S.swayHzPerMs * v;
            slow = Mathf.Repeat(slow + dt * hz * P, P * 100f); side = Mathf.Repeat(side + dt * hz * 0.63f * P, P * 100f); fast = Mathf.Repeat(fast + dt * S.snapHzPerMs * v * P, P * 100f);
            float lean = Mathf.Atan(S.leanK * v * v); LeanDeg = lean * Mathf.Rad2Deg;
            mat.SetVector(idDown, new Vector4(Toward.x, Toward.y, lean, 0f));
            mat.SetVector(idWave, new Vector4(Mathf.Lerp(S.stillRad, S.swayRad, sway), P / Mathf.Max(0.1f, S.swayM), slow, 0.25f));
            mat.SetVector(idSnap, new Vector4(S.snapRad * hard, P / Mathf.Max(0.1f, S.snapM), fast, S.strips));
            mat.SetVector(idTwist, new Vector4(S.sideRad * sway, side, 0f, 0f));
        }
    }

    // the bench: one cloth on a plain mast near where he stands, in the one world (its real fog, snow and wind), with a wind slider and
    // the numbers as live rows (F7). Off by default: ForceOn (a gate), PlayOn (GE > Play the cloth bench) or -clothBench.
    [DefaultExecutionOrder(9000)]
    public sealed class ClothWindBench : MonoBehaviour
    {
        public static bool ForceOn, PlayOn; public static ClothWindBench I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { if (ForceOn || PlayOn || Array.IndexOf(Environment.GetCommandLineArgs(), "-clothBench") >= 0) new GameObject("Cloth bench (CLOTH-WIND-1)").AddComponent<ClothWindBench>(); }
        public const float MastM = 11f, TieM = 10f;
        /// <summary>The wind wanted at the cloth, m/s (-1 = the game's own)</summary>
        public float WindSet = -1f;
        public ClothWind Cloth { get; private set; } public OneRig One { get; private set; } public Vector3 Foot { get; private set; }
        /// <summary>The gate's own file, so a gate never reads or writes his numbers</summary>
        public static string GateTune => Path.Combine(Path.GetDirectoryName(Application.dataPath), "Logs", "ClothWind_gate.txt");
        static string TunePath => ForceOn ? GateTune : Application.isBatchMode ? null : Path.Combine(Path.GetDirectoryName(Application.dataPath), "UserSettings", "ClothWind.txt");
        static readonly System.Reflection.FieldInfo[] F = typeof(ClothWindSettings).GetFields();
        bool open; string kept = ""; float keepT;

        void Awake() { I = this; Load(); }
        void Update()
        {
            if (!Cloth)
            {
                if (!One) One = FindAnyObjectByType<OneRig>(); if (!One || !One.Ready || One.Snow == null || One.Snow.Weather == null || !One.Valley.Player) return;
                var p = One.Valley.Player.transform.position; var side = One.Snow.WindToward; Foot = p + new Vector3(-side.y, 0f, side.x) * 10f; Foot = new Vector3(Foot.x, One.Valley.Ground.GroundHeight(Foot.x, Foot.z), Foot.z);
                Cloth = Make(Foot, true); if (!Cloth) { enabled = false; return; }
            }
            var kb = UnityEngine.InputSystem.Keyboard.current; if (kb != null && kb.f7Key.wasPressedThisFrame) { open = !open; Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = open; }
            keepT += Time.unscaledDeltaTime; if (keepT > 0.5f) { keepT = 0f; Keep(); }
        }
        // the bench's wind goes in as the weather's own, so the cloth reads it by the game's one rule (height and shelter included)
        void LateUpdate()
        {
            if (WindSet < 0f || !Cloth) return; var w = One.Snow.Weather; float was = w.WindMs; w.WindMs = 1f;
            float gain = One.Snow.ReadingAt(Cloth.transform.position + Vector3.down * (Cloth.DropM * 0.5f)).WindMs; w.WindMs = gain > 0.05f ? WindSet / gain : was; Gain = gain;
        }
        /// <summary>The wind at the cloth for 1 m/s of the weather's wind (height and shelter)</summary>
        public float Gain { get; private set; }

        public ClothWind Make(Vector3 foot, bool mast)
        {
            var mesh = Resources.LoadAll<Mesh>("ClothWind/Cloth_Wind_S").FirstOrDefault(); var mat = Resources.Load<Material>("ClothWind/ClothWind");
            if (!mesh || !mat) { Debug.LogError("CLOTH bench: no mesh or material in Resources/ClothWind"); return null; }
            var root = new GameObject("mast").transform; root.SetParent(transform, false); root.position = foot;
            var to = One.Snow.WindToward; root.rotation = Quaternion.LookRotation(new Vector3(to.x, 0f, to.y));
            if (mast)
            {
                var lit = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.2f, 0.21f, 0.23f) }; lit.SetFloat("_Smoothness", 0.25f); made = lit;
                Bar(root, new Vector3(-3.6f, MastM * 0.5f, 0f), new Vector3(0.28f, MastM, 0.28f), lit); Bar(root, new Vector3(0f, TieM + 0.08f, 0f), new Vector3(7.4f, 0.14f, 0.14f), lit);
            }
            var g = new GameObject("torn cloth", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root, false); g.transform.localPosition = Vector3.up * TieM;
            g.GetComponent<MeshFilter>().sharedMesh = mesh; g.GetComponent<MeshRenderer>().sharedMaterial = mat; return g.AddComponent<ClothWind>();
        }
        Material made; void OnDestroy() { if (made) Destroy(made); }
        static void Bar(Transform root, Vector3 at, Vector3 size, Material m) { var b = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(b.GetComponent<Collider>()); b.transform.SetParent(root, false); b.transform.localPosition = at; b.transform.localScale = size; b.GetComponent<MeshRenderer>().sharedMaterial = m; }

        // ---- the live rows; a value moved away from the built-in one is kept in UserSettings/ClothWind.txt (this computer only)
        static string Text() { var b = new ClothWindSettings(); return string.Join("\n", F.Where(f => Mathf.Abs((float)f.GetValue(ClothWind.S) - (float)f.GetValue(b)) > 1e-4f).Select(f => f.Name + "=" + ((float)f.GetValue(ClothWind.S)).ToString("0.####", CultureInfo.InvariantCulture))); }
        void Keep() { var p = TunePath; if (p == null) return; var t = Text(); if (t == kept) return; kept = t; Directory.CreateDirectory(Path.GetDirectoryName(p)); File.WriteAllText(p, t); }
        void Load()
        {
            var p = TunePath; if (p == null || !File.Exists(p)) return;
            foreach (var line in File.ReadAllLines(p)) { int i = line.IndexOf('='); if (i <= 0) continue; var f = F.FirstOrDefault(x => x.Name == line.Substring(0, i)); if (f != null && float.TryParse(line.Substring(i + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) f.SetValue(ClothWind.S, v); }
            kept = Text();
        }
        static readonly Dictionary<string, (string say, float lo, float hi)> Rows = new Dictionary<string, (string, float, float)>
        {
            ["leanK"] = ("lean with the wind", 0f, 0.6f), ["stillRad"] = ("still-air movement, rad", 0f, 0.2f), ["swayRad"] = ("slow wave, rad", 0f, 0.8f), ["swayFullMs"] = ("slow wave full at, m/s", 0.5f, 6f), ["swayHz"] = ("slow waves a second, no wind", 0f, 1f),
            ["swayHzPerMs"] = ("more of them per m/s", 0f, 1f), ["swayM"] = ("slow wave length, m", 1f, 15f), ["snapFromMs"] = ("hard flap from, m/s", 0f, 5f), ["snapFullMs"] = ("hard flap full at, m/s", 1f, 10f), ["snapRad"] = ("hard flap, rad", 0f, 1.2f),
            ["snapHzPerMs"] = ("hard flaps a second per m/s", 0f, 2f), ["snapM"] = ("hard flap length, m", 0.8f, 8f), ["strips"] = ("strips apart", 0f, 2f), ["sideRad"] = ("sideways sway, rad", 0f, 0.6f), ["gust"] = ("gusts, share", 0f, 0.8f), ["gustEveryS"] = ("a gust every, s", 0.5f, 15f), ["followS"] = ("follows the wind in, s", 0f, 5f)
        };
        void OnGUI()
        {
            if (!open || !Cloth) return; GUI.Box(new Rect(10, 60, 430, 60 + 24 * (F.Length + 1)), "Cloth in the wind (F7 closes)"); float y = 88f;
            GUI.Label(new Rect(20, y, 210, 22), WindSet < 0f ? $"wind at the cloth: the game's {Cloth.WindMs:0.0}" : $"wind at the cloth: {WindSet:0.0} m/s"); WindSet = GUI.HorizontalSlider(new Rect(240, y + 5, 180, 20), WindSet, -1f, 8f); if (WindSet < 0f) WindSet = -1f; y += 24f;
            foreach (var f in F) { var r = Rows[f.Name]; float v = (float)f.GetValue(ClothWind.S); GUI.Label(new Rect(20, y, 210, 22), $"{r.say}: {v:0.00}"); f.SetValue(ClothWind.S, GUI.HorizontalSlider(new Rect(240, y + 5, 180, 20), v, r.lo, r.hi)); y += 24f; }
            if (GUI.Button(new Rect(240, y, 180, 22), "back to the built-in numbers")) ClothWind.S = new ClothWindSettings();
        }
    }
}
