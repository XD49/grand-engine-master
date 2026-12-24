using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.BuildPlay
{
    // BUILD-PLAY-1: what makes the pad a playground, and nothing else (no mechanic lives here):
    //   - the loop's settings are a Play copy (sliders change the copy; Save writes the slider values into the real LoopSettings asset)
    //   - the day stands still at noon, the cold does not drain (ColdBody.Hold: the gate's own switch)
    //   - endless piles beside the start: logs (2 m), sticks, kindling; one taken comes back after pileEveryS
    //   - an axe and a few matches in the pack at the start (the bench and the axe recipe are still there to try)
    //   - the wind switch: F11 (or the panel) 0 <-> 6 m/s; backquote opens the slider panel (the cursor is free while it is open)
    [DefaultExecutionOrder(-300)]
    public sealed class BuildPlayRules : MonoBehaviour, IPlayPiles
    {
        LoopSettings IPlayPiles.Asset => settings; float IPlayPiles.PileEveryS => pileEveryS;
        public LoopSettings settings;     // the real asset (the scene maker sets it); the rigs get a copy
        public float pileEveryS = 3f;
        public int logsKept = 3, sticksKept = 12, kindlingKept = 12;
        public float logLenM = 2f, logCm = 18f;
        public float windOnMs = 6f;
        public bool WindOn { get; private set; }
        public bool PanelOpen { get; private set; }
        public LoopSettings Copy { get; private set; }
        public int Relaid { get; private set; }
        public Vector3 LogPile { get; private set; }
        public Vector3 StickPile { get; private set; }
        public Vector3 KindlingPile { get; private set; }
        WoodFireRig rig; LoopInventory inv; OneRig one; ColdBody cold; BuildPlayHost host; GE.Survival.Core.WalkerInput input;
        bool started; float pileT; string said = ""; Vector2 scroll;

        sealed class Slider { public string Group, Name, Fmt; public float Min, Max, Game; public System.Func<LoopSettings, float> Get; public System.Action<LoopSettings, float> Set; public bool Whole; }
        readonly List<Slider> sliders = new List<Slider>();
        void Add(string g, string n, float min, float max, System.Func<LoopSettings, float> get, System.Action<LoopSettings, float> set, string fmt = "0.00", bool whole = false)
            => sliders.Add(new Slider { Group = g, Name = n, Min = min, Max = max, Get = get, Set = set, Fmt = fmt, Whole = whole, Game = get(settings) });

        void Awake()
        {
            if (!settings) { Debug.LogError("BuildPlayRules: no LoopSettings"); enabled = false; return; }
            Copy = Instantiate(settings); Copy.name = settings.name + " (Play copy)";
            var lr = GetComponent<LoopRig>(); if (lr) { lr.settings = Copy; lr.buildPlayRules = true; }
            var li = GetComponent<LoopInventory>(); if (li) li.settings = Copy;
            var lc = GetComponent<LoopCraft>(); if (lc) lc.settings = Copy;
            Add("split", "end zone: a strike this near an end splits, m", 0.05f, 0.6f, s => s.splitEndM, (s, v) => s.splitEndM = v);
            Add("split", "sticks per metre of log", 2f, 16f, s => s.sticksPerM, (s, v) => s.sticksPerM = v, "0", true);
            Add("split", "cm opened per strike (strikes = cm / this)", 2f, 30f, s => s.splitCmPerStrike, (s, v) => s.splitCmPerStrike = v, "0.0");
            Add("split", "stick length, m", 0.3f, 2f, s => s.stickLenM, (s, v) => s.stickLenM = v);
            Add("split", "stick thickness, cm", 1.5f, 5f, s => s.stickCm, (s, v) => s.stickCm = v, "0.0");
            Add("shave", "hold to shave, s", 0.1f, 3f, s => s.shaveHoldS, (s, v) => s.shaveHoldS = v);
            Add("shave", "kindling from one stick", 1f, 8f, s => s.shaveKindling, (s, v) => s.shaveKindling = Mathf.RoundToInt(v), "0", true);
            Add("bench", "bench, sticks", 1f, 40f, s => s.benchSticks, (s, v) => s.benchSticks = Mathf.RoundToInt(v), "0", true);
        }

        bool Ready()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); inv = GetComponent<LoopInventory>(); cold = GetComponent<ColdBody>(); one = FindAnyObjectByType<OneRig>(); host = FindAnyObjectByType<BuildPlayHost>(); input = host ? host.GetComponent<GE.Survival.Core.WalkerInput>() : null; }
            return rig && rig.Ready && inv && inv.Inv != null && one != null && one.Valley != null && one.Valley.Player && host && host.Ready;
        }
        void Begin()
        {
            started = true;
            var c = rig.CampAt; var me = one.Valley.Player.transform; var right = me.right; var fwd = me.forward;
            LogPile = Flat(c + right * 5f + fwd * 1f); StickPile = Flat(c + right * 5f - fwd * 2.5f); KindlingPile = Flat(c + right * 3f - fwd * 4.5f);
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", Copy.axeDurability));
            inv.GiveMatches(Mathf.Max(0, 5 - inv.Inv.CountOf(LoopInventory.Match)));
            for (int i = 0; i < 8; i++) Relay();
            Debug.Log($"BUILDPLAY start: camp {c}, piles: logs {LogPile}, sticks {StickPile}, kindling {KindlingPile}; axe given; day held at noon, cold held");
        }
        Vector3 Flat(Vector3 p) => new Vector3(p.x, host.Ground.SurfaceHeight(p.x, p.z), p.z);

        void Update()
        {
            if (!Ready()) return;
            if (!started) Begin();
            // the day at noon, the cold held
            if (one.Clock != null) { one.Clock.Paused = true; float noon = DayClock.DayS(one.Clock.S) * 0.5f; if (Mathf.Abs(one.Clock.T - noon) > 1f) one.Clock.Set(noon); }
            if (cold) cold.Hold = true;
            // the wind switch
            var kb = Keyboard.current;
            if (kb != null && kb.f11Key.wasPressedThisFrame) SetWind(!WindOn);
            if (kb != null && kb.backquoteKey.wasPressedThisFrame) SetPanel(!PanelOpen);
            pileT += Time.deltaTime; if (pileT >= pileEveryS) { pileT = 0f; Relay(); }
        }
        void LateUpdate()
        {
            if (!started || one.Snow == null || one.Snow.Weather == null) return;
            var w = one.Snow.Weather; float want = WindOn ? windOnMs : 0f, baseMs = w.WindMs - w.WindAdd;
            w.WindAdd = want - baseMs;
        }
        public void SetWind(bool on) { WindOn = on; rig.Say(on ? $"wind on: {windOnMs:0} m/s" : "wind off: calm", 2f); Debug.Log($"BUILDPLAY wind {(on ? windOnMs : 0f):0} m/s"); }
        public void SetPanel(bool open)
        {
            PanelOpen = open; if (input) input.enabled = !open;
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; one.Valley.Player.Move = Vector2.zero; one.Valley.Player.Sprint = false; }
            else { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }

        // one piece back on each pile that is short (pieces that lie there, not held, not carried, not burning)
        void Relay()
        {
            int Near(Vector3 at, string kind) { int n = 0; foreach (var p in rig.W.Pieces) if (p.Kind == kind && !p.Held && !p.Carried && !p.AnyHot && (p.Mid - at).sqrMagnitude < 2.2f * 2.2f) n++; return n; }
            float twigCm = 1f, twigLen = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == "twig") { twigCm = kd.cm; twigLen = kd.len; }
            if (Near(LogPile, "trunk") < logsKept) Lay("trunk", logCm, logLenM, LogPile, 0.5f);
            if (Near(StickPile, "stick") < sticksKept) Lay("stick", Copy.stickCm, Copy.stickLenM, StickPile, 0.3f);
            if (Near(KindlingPile, "twig") < kindlingKept) Lay("twig", twigCm, twigLen, KindlingPile, 0.25f);
        }
        void Lay(string kind, float cm, float len, Vector3 at, float spread)
        {
            var dir = Quaternion.Euler(0f, Random.Range(-12f, 12f), 0f) * Vector3.right;
            var p0 = at + new Vector3(Random.Range(-spread, spread), 0.15f, Random.Range(-spread, spread));
            var p = rig.W.MakeOf(kind, cm, len, 0f, p0 - dir * (len * 0.5f), p0 + dir * (len * 0.5f));
            rig.W.Pieces.Add(p); rig.PlaceAt(p, p0, dir); Relaid++;
        }

        // ---------------- the slider panel ----------------
        void OnGUI()
        {
            if (!started) return;
            // HUD-1 step 2: a test line, not the player's: with H, or with the sliders open
            if (GE.Survival.Core.OldHud.Off && !GE.Survival.Core.OldHud.Help && !PanelOpen) return;
            GUI.color = Color.white;
            GUI.Label(new Rect(10, Screen.height - 46, 900, 20), $"BUILD-PLAY   {BuildPlayHost.Where(one.Valley.Player.transform.position)}   wind {(WindOn ? windOnMs : 0f):0} m/s (F11)   ` sliders   piles: logs, sticks, kindling come back");
            if (!PanelOpen) return;
            float w = 560f, h = Mathf.Min(Screen.height - 20f, 520f), x = Screen.width - w - 10f;
            GUI.Box(new Rect(x, 10, w, h), GUIContent.none); GUI.Box(new Rect(x, 10, w, h), GUIContent.none);
            GUILayout.BeginArea(new Rect(x + 8, 16, w - 16, h - 12));
            int changed = 0; foreach (var s in sliders) if (Mathf.Abs(s.Get(Copy) - s.Game) > 1e-4f) changed++;
            GUILayout.Label($"<b>BUILD-PLAY sliders</b> (the loop's wood rules)   ` closes   {changed} changed   {said}", Rich);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save to LoopSettings", GUILayout.Width(170))) Save();
            if (GUILayout.Button("Reset", GUILayout.Width(80))) { foreach (var s in sliders) s.Set(Copy, s.Game); said = "the asset's values back (not saved)"; }
            if (GUILayout.Button(WindOn ? "Wind: 6 m/s" : "Wind: 0", GUILayout.Width(110))) SetWind(!WindOn);
            GUILayout.EndHorizontal();
            scroll = GUILayout.BeginScrollView(scroll); string group = null;
            foreach (var s in sliders)
            {
                if (s.Group != group) { group = s.Group; GUILayout.Label($"<b>{group}</b>", Rich); }
                float v = s.Get(Copy); bool diff = Mathf.Abs(v - s.Game) > 1e-4f;
                GUILayout.BeginHorizontal();
                GUILayout.Label((diff ? "<color=#ffd060>" : "") + s.Name + (diff ? "</color>" : ""), Rich, GUILayout.Width(260));
                float nv = GUILayout.HorizontalSlider(v, s.Min, s.Max, GUILayout.Width(150)); if (s.Whole) nv = Mathf.Round(nv);
                GUILayout.Label(v.ToString(s.Fmt) + (diff ? $"  <color=#9a9a9a>asset {s.Game.ToString(s.Fmt)}</color>" : ""), Rich, GUILayout.Width(110));
                GUILayout.EndHorizontal();
                if (!Mathf.Approximately(nv, v)) s.Set(Copy, nv);
            }
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
        // Save: the slider values into the real asset (the copy's other values are not written)
        public void Save()
        {
#if UNITY_EDITOR
            foreach (var s in sliders) { float v = s.Get(Copy); s.Set(settings, v); s.Game = v; }
            UnityEditor.EditorUtility.SetDirty(settings); UnityEditor.AssetDatabase.SaveAssets();
            said = "saved to " + UnityEditor.AssetDatabase.GetAssetPath(settings) + " " + System.DateTime.Now.ToString("HH:mm:ss");
#else
            said = "Save writes the asset in the editor only";
#endif
            Debug.Log("BUILDPLAY " + said);
        }
        static GUIStyle rich; static GUIStyle Rich => rich ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
    }
}
