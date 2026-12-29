using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Camp
{
    // PLAYLOG-1 + PAUSE-1 (Lead 12-17, the director: "can we get the numbers from the play itself"; he stops to type during a play).
    // Human play of Survival_Loop only (off under -batchmode and in the LoopGate probes / gates):
    //  - PAUSE: the game freezes (time scale 0, sounds lowered) when the game window loses focus and on P; "paused" on screen.
    //  - LOG: one csv per play in reports/playlog/ (date_time): a row every 10 s of play, event rows as they happen, totals at the end.
    // Reads the others' state; changes nothing of theirs (the pause sets Time.timeScale and the listener's volume only).
    public sealed class PlayLog : MonoBehaviour
    {
        public static bool Human => Test || (!Application.isBatchMode && !System.Environment.CommandLine.Contains("LoopGate."));
        static bool Test => System.Environment.GetEnvironmentVariable("GE_PLAYLOG_TEST") == "1"; // a probe checks the log (no focus pause then)
        const float RowS = 10f, IdleS = 20f;

        NightScene ns; WoodFireRig rig; OneRig one; Expedition ex; ColdBody cold; MoveBody move;
        StreamWriter w; string path; float nextRow, playT, pausedT, idleT, idleFrom = -1f, lastInput, metres, maxD, nearFireT, nightT;
        Vector3 lastPos; bool hasPos, paused, focusPaused, wasNight, was0Stam, wasCold25, wasCold0, wasDead, beyond30, wasUncovered, wasLamp, wasHand, wasLampOn, fireUnder1, fireOut, dug;
        readonly bool[] past = new bool[4]; static readonly float[] Rings = { 30f, 60f, 100f, 200f };
        int fed0 = -1, scoops0; bool fireSeen;
        readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        float scaleWas = 1f, volWas = 1f;

        void Start()
        {
            if (!Human) { enabled = false; return; }
            live = this;
            ns = GetComponent<NightScene>(); rig = GetComponent<WoodFireRig>(); ex = GetComponent<Expedition>();
            var dir = Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playlog/")) : Path.Combine(Application.persistentDataPath, "playlog/"); Directory.CreateDirectory(dir);
            path = dir + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", System.Globalization.CultureInfo.InvariantCulture) + "_Survival_Loop.csv";
            w = new StreamWriter(path, false, new UTF8Encoding(false)) { AutoFlush = true };
            w.WriteLine("kind,play_s,clock,x,z,fire_m,feels_c,cold_reserve,stamina,fire_kw,carried_kg,light,height_above_camp_m,phase,event,fire_name,hull_fire_kw,hull_fire_state");
            LoopSound.Played += OnSound; lastInput = Time.unscaledTime; OneRig.PKeyTaken = true; GE.Survival.Terrain.TerrainOne.DebugHud = Test;
            Event("play start" + (ex && ex.enabled ? "" : " (no expedition)"));
        }

        void OnDestroy()
        {
            LoopSound.Played -= OnSound; OneRig.PKeyTaken = false; GE.Survival.Terrain.TerrainOne.DebugHud = true;
            if (paused) Resume("play stop");
            if (w == null) return;
            Event("play stop"); if (idleFrom >= 0f) idleT += Time.unscaledTime - idleFrom;
            w.WriteLine($"total,{playT:0},,,,,,,,,,,minutes played {playT / 60f:0.0}; active {(playT - idleT) / 60f:0.0}; idle {idleT / 60f:0.0}; paused {pausedT / 60f:0.0}; metres walked {metres:0}; max distance {maxD:0} m; within 10 m of the fire {nearFireT / 60f:0.0} min; by night {nightT / 60f:0.0} min");
            foreach (var kv in counts) w.WriteLine($"count,,,,,,,,,,,,{kv.Key} x{kv.Value}");
            w.Close(); w = null; Debug.Log("PLAYLOG written: " + path);
        }

        void OnApplicationFocus(bool has) { if (Test || !enabled || w == null) return; if (!has && !paused) { focusPaused = true; Pause("window lost focus"); } else if (has && paused && focusPaused) Resume("window focus back"); }

        void Pause(string why) { if (paused) return; paused = true; scaleWas = Time.timeScale > 0f ? Time.timeScale : 1f; volWas = AudioListener.volume; Time.timeScale = 0f; AudioListener.volume = volWas * 0.15f; Event("pause (" + why + ")"); }
        void Resume(string why) { if (!paused) return; paused = false; focusPaused = false; Time.timeScale = scaleWas; AudioListener.volume = volWas; Event("resume (" + why + ")"); }

        void OnGUI()
        {
            if (!paused) return;
            var st = new GUIStyle(GUI.skin.label) { fontSize = 42, alignment = TextAnchor.MiddleCenter }; st.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, 80), "paused", st);
            st.fontSize = 18; GUI.Label(new Rect(0, Screen.height * 0.4f + 60, Screen.width, 40), "P to go on", st);
        }

        void Update()
        {
            if (w == null) return;
            var kb = Keyboard.current; var ms = Mouse.current;
            if (kb != null && GE.Survival.Core.OldHud.Tests && kb.insertKey.wasPressedThisFrame) GE.Survival.Terrain.TerrainOne.DebugHud = !GE.Survival.Terrain.TerrainOne.DebugHud;
            if (kb != null && GE.Survival.Core.OldHud.Tests && kb.pKey.wasPressedThisFrame) { if (paused) Resume("P"); else { focusPaused = false; Pause("P"); } }
            bool input = (kb != null && kb.anyKey.isPressed) || (ms != null && (ms.leftButton.isPressed || ms.rightButton.isPressed || ms.delta.ReadValue().sqrMagnitude > 0.5f));
            float dt = Time.unscaledDeltaTime;
            if (paused) { pausedT += dt; lastInput += dt; if (idleFrom >= 0f) idleFrom += dt; return; } /* 12-28: paused time is not idle time (a 24 s play paused 14 min read "active -14.2") */
            if (input) { if (idleFrom >= 0f) { float s = Time.unscaledTime - idleFrom; idleT += s; Event($"idle end ({s:0} s)"); idleFrom = -1f; } lastInput = Time.unscaledTime; }
            else if (idleFrom < 0f && Time.unscaledTime - lastInput > IdleS) { idleFrom = lastInput; Event("idle start (no input 20 s)"); }

            if (!one) { one = FindAnyObjectByType<OneRig>(); cold = FindAnyObjectByType<ColdBody>(); move = FindAnyObjectByType<MoveBody>(); }
            if (!one || one.Valley == null || !one.Valley.Player || ns == null || !ns.Done) return;
            playT += Time.deltaTime;
            var p = one.Valley.Player.transform.position; var c = ns.Camp; float d = Flat(p - c);
            if (hasPos) { float step = Flat(p - lastPos); if (step > 20f) Event($"jump {step:0} m (a wake or a teleport)"); else metres += step; }
            lastPos = p; hasPos = true; maxD = Mathf.Max(maxD, d);
            if (d < 10f) nearFireT += Time.deltaTime;
            bool night = one.Clock != null && one.Clock.Night; if (night) nightT += Time.deltaTime;
            if (night != wasNight) { Event(night ? "night start" : "night end"); wasNight = night; }
            for (int i = 0; i < Rings.Length; i++) if (!past[i] && d > Rings[i]) { past[i] = true; Event($"first time beyond {Rings[i]:0} m from the fire"); }
            if (d > 30f) beyond30 = true; else if (beyond30 && d < 10f) { beyond30 = false; Event("back within 10 m of the fire"); }
            if (cold && cold.Deaths > deaths0) { deaths0 = cold.Deaths; Event("death (cold; woke at the first camp)"); }
            if (cold && cold.Dying && !wasDead) Event("dying (health 0)"); wasDead = cold && cold.Dying;
            if (ns.Phase != phase0) { if (phase0 != "") Event("weather phase: " + ns.Phase); phase0 = ns.Phase; }
            float stam = move ? move.Stamina : -1f;
            if (stam >= 0f) { bool z = stam <= 0.01f; if (z && !was0Stam) Event("stamina hit 0"); was0Stam = z; }
            if (cold)
            {
                float r = cold.Warmth;
                if (r < 25f && !wasCold25) Event("cold reserve under 25 %"); wasCold25 = r < 25f;
                if (r <= 0f && !wasCold0) Event("cold reserve at 0"); wasCold0 = r <= 0f;
            }
            if (rig != null) { if (fed0 < 0) fed0 = rig.Fed; else if (rig.Fed > fed0) { Event($"fed the fire ({rig.Fed - fed0} piece{(rig.Fed - fed0 > 1 ? "s" : "")})"); fed0 = rig.Fed; } }
            // 12-28 (Lead, logging only): the fire NEAREST him, as the rows read it; the old camp's fire is not laid in the hull night and wrote "fire out" at the start beside 9 kW of flames
            float kw = 0f; if (rig != null && rig.W != null) { float nd = -1f; foreach (var g in rig.W.Groups) { if (g.Held || g.Kw <= 0.1f) continue; float gd = Flat(g.At - p); if (nd < 0f || gd < nd) { nd = gd; kw = g.Kw; } } } else kw = ns.CampKw();
            if (kw >= 1f) fireSeen = true;
            if (fireSeen && kw < 1f && !fireUnder1) Event($"fire under 1 kW ({kw:0.0})"); fireUnder1 = kw < 1f;
            if (fireSeen && kw <= 0.01f && !fireOut) Event("fire out"); fireOut = kw <= 0.01f;
            if (ex)
            {
                if (ex.Scoops > scoops0 && !dug) { dug = true; Event("dig started"); } scoops0 = ex.Scoops;
                if (ex.Uncovered && !wasUncovered) Event("box uncovered"); wasUncovered = ex.Uncovered;
                if (ex.HasLamp && !wasLamp) Event("lamp taken"); wasLamp = ex.HasLamp;
                if (ex.HandOn != wasHand) { Event(ex.HandOn ? "hand light on" : "hand light off"); wasHand = ex.HandOn; }
                if (ex.LampOn != wasLampOn) { Event(ex.LampOn ? "lamp on" : "lamp off"); wasLampOn = ex.LampOn; }
            }
            Fires();
            if (playT >= nextRow) { nextRow = playT + RowS; Row("row", ""); }
        }

        // PLAYLOG-2 (Lead 12-18): every fire on the ground, lit and out, where (a held torch is not one)
        readonly List<Vector3> fires = new List<Vector3>(); float fireCheckT;
        void Fires()
        {
            if (rig == null || rig.W == null || Time.time < fireCheckT) return; fireCheckT = Time.time + 1f;
            for (int i = fires.Count - 1; i >= 0; i--)
            {
                bool still = false; foreach (var g in rig.W.Groups) if (!g.Held && g.Kw > 0.1f && Flat(g.At - fires[i]) < 1.5f) { still = true; break; }
                if (!still) { Event($"fire out at {fires[i].x:0.0},{fires[i].z:0.0}"); fires.RemoveAt(i); }
            }
            foreach (var g in rig.W.Groups)
            {
                if (g.Held || g.Kw <= 0.1f) continue; bool known = false;
                for (int i = 0; i < fires.Count; i++) if (Flat(g.At - fires[i]) < 1.5f) { known = true; fires[i] = g.At; break; }
                if (!known) { fires.Add(g.At); Event($"fire lit at {g.At.x:0.0},{g.At.z:0.0}"); }
            }
        }

        void OnSound(string id, Vector3 at)
        {
            string e = id switch
            {
                LoopSound.TreeFalls => "tree felled", LoopSound.AxeCut => "piece cut", LoopSound.CraftAxe => "axe made", LoopSound.BenchSet => "bench ghost placed",
                LoopSound.BenchBuilt => "bench built", LoopSound.SledgeMade => "sledge made", LoopSound.FireDies => "fire dies (sound)", LoopSound.FireCatches => "fire catches (sound)",
                LoopSound.OutOfBreath => "out of breath", LoopSound.ToolBreaks => "tool breaks", LoopSound.BenchPiece => "bench piece laid", LoopSound.MatchStrike => "match struck", _ => null
            };
            if (e != null && !paused) Event(e);
        }

        // NIGHT-DEATH-2 (Lead 12-28, logging only): fire_m and fire_kw read the fire NEAREST him (any wood on the ground giving over 0.1 kW), not the first camp's;
        // the world's own rig names it and reads the hull fire (kW, state) through these hooks. No hook: the name is its place
        public static System.Func<Vector3, string> FireNameAt; public static System.Func<(float kw, string state)> HullFireRead;
        static PlayLog live; // FROZEN-1: events from other camp parts
        public static void Note(string e) { if (live) live.Event(e); }
        void Event(string e) { counts.TryGetValue(e.Split('(')[0].Trim(), out int n); counts[e.Split('(')[0].Trim()] = n + 1; Row("event", e); }

        void Row(string kind, string e)
        {
            if (w == null) return;
            Vector3 p = one && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position : Vector3.zero;
            float d = -1f, nkw = 0f; string fname = "none";
            if (rig != null && rig.W != null) foreach (var g in rig.W.Groups) { if (g.Held || g.Kw <= 0.1f) continue; float gd = Flat(g.At - p); if (d < 0f || gd < d) { d = gd; nkw = g.Kw; fname = FireNameAt != null ? FireNameAt(g.At) : $"fire at {g.At.x:0.0};{g.At.z:0.0}"; } }
            var hull = HullFireRead != null ? HullFireRead() : (-1f, "");
            string clock = one != null && one.Clock != null ? $"{one.Clock.T:0}" : "";
            float kg = 0f; if (rig != null) { foreach (var h in rig.Hands) kg += h.Kg; kg += rig.DragKg; }
            bool light = ex && (ex.HandOn || ex.LampOn);
            float hy = ns != null ? p.y - ns.StartAt.y : 0f; // height above the first camp
            w.WriteLine($"{kind},{playT:0},{clock},{p.x:0.0},{p.z:0.0},{d:0.0},{(cold ? cold.FeltNow : 0f):0.0},{(cold ? cold.Warmth : 0f):0},{(move ? move.Stamina : 0f):0},{nkw:0.0},{kg:0.0},{(light ? "on" : "off")},{hy:0.0},{(ns != null ? ns.Phase : "")},{e.Replace(',', ';')},{fname.Replace(',', ';')},{(hull.Item1 < 0f ? "" : hull.Item1.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture))},{hull.Item2}");
        }

        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
        int deaths0; string phase0 = "";
    }
}
