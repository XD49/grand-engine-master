using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // SLED-0 (Coder 4): measures how the sledge moves today. Logs only; changes nothing in the game. Batch (no -quit: it exits itself):
    //   Unity -batchmode -projectPath ... -executeMethod GrandEngine.SledgeMeasure.Run -logFile x.log
    // Opens Graybox, enters Play, drives the player with In.FakeMove / In.FakeHeld, and logs every line as "SLED0 ...".
    // Phases (game seconds): walk, run, pull empty, pull full, a U-turn, a 90-degree turn, hold L to unhook.
    [InitializeOnLoad]
    public static class SledgeMeasure
    {
        const string Flag = "sled0_measure";
        static double t0; static int phase = -1; static float pt; static Vector3 p0; static int errors;
        static readonly List<string> rows = new List<string>();
        static float maxGap, minGap = 99f, maxSide; static int onBuilt, frames, stuck; static Vector3 last; static float minY = 99f, maxY = -99f, gY;

        static SledgeMeasure()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) errors++; };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static void Log(string s) { Debug.Log("SLED0 " + s); rows.Add(s); }
        static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static readonly string[] names = { "settle", "walk (no key)", "run (Shift)", "pull empty", "pull full (60 ore)", "U-turn (back)", "90-degree turn (right)", "hold L 1.2 s (unhook)", "walk free after unhook" };
        static readonly float[] lens = { 6f, 4f, 3f, 5f, 5f, 4f, 4f, 1.4f, 3f };

        static void Step()
        {
            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("SLED0 FAILED: no Play in 150 s"); Done(3); }
                return;
            }
            var en = Engineer.I;
            if (!en) { if (Time.time > 30f) { Log("FAILED: no engineer after 30 s"); Done(3); } return; }
            if (phase < 0) { Begin(0, en); return; }
            frames++;
            if (In.FakeMove.HasValue && Time.deltaTime > 0f && Flat(en.transform.position, last) / Time.deltaTime < 0.5f) stuck++; last = en.transform.position;
            var s = Sledge.HookedTo(en.id);
            if (s != null)
            {
                float gap = Flat(s.pos, en.transform.position); maxGap = Mathf.Max(maxGap, gap); minGap = Mathf.Min(minGap, gap);
                minY = Mathf.Min(minY, s.pos.y); maxY = Mathf.Max(maxY, s.pos.y); gY = en.transform.position.y;
                var t = Grid.ToTile(s.pos); if (Grid.At(t) != null) onBuilt++;
                var d = s.pos - p0; d.y = 0f; var fw = en.transform.position - p0; fw.y = 0f;
                if (fw.sqrMagnitude > 0.01f) maxSide = Mathf.Max(maxSide, Vector3.Cross(fw.normalized, d).magnitude);
            }
            pt += Time.deltaTime;
            if (pt < lens[phase]) return;
            End(en, s);
            if (phase + 1 < names.Length) Begin(phase + 1, en);
            else
            {
                Log($"errors logged in Play: {errors}");
                System.IO.File.WriteAllLines(System.IO.Path.Combine(Application.dataPath, "../Logs/sled0.txt"), rows);
                Done(errors > 0 ? 2 : 0);
            }
        }

        static void Begin(int i, Engineer en)
        {
            if (i >= 1 && i != 5 && i != 6 && i != 7) Put(en, i);
            phase = i; pt = 0f; p0 = en.transform.position; last = p0; stuck = 0; maxGap = 0f; minGap = 99f; maxSide = 0f; onBuilt = 0; frames = 0; minY = 99f; maxY = -99f;
            In.FakeHeld.Clear(); In.FakeMove = null;
            switch (i)
            {
                case 0: Log($"knobs: walk {Ring1Pace.Walk:0.00} run {Ring1Pace.Run:0.00} pace_v2 {(Ring1Pace.On ? 1 : 0)} sledge mult {Sledge.SpeedMult} tow {Sledge.TowM} reach {Sledge.ReachM} unhook {Sledge.UnhookS} s, cap {Sledge.Cap}"); break;
                case 1: In.FakeMove = new Vector2(0f, 1f); break;
                case 2: In.FakeMove = new Vector2(0f, 1f); In.FakeHeld.Add(K.Run); break;
                case 3:
                    en.carry.Add(OreType.Sledge); var s = Sledge.Press(en);
                    Log(s != null ? $"set down + hooked: sledge {Flat(s.pos, en.transform.position):0.00} m behind" : "FAILED: Press gave no sledge");
                    In.FakeMove = new Vector2(0f, 1f); break;
                case 4: { var h = Sledge.HookedTo(en.id); if (h != null) { while (h.load.Count < Sledge.Cap) h.load.Add(OreType.Iron); Sledge.Version++; } In.FakeMove = new Vector2(0f, 1f); In.FakeHeld.Add(K.Run); break; }
                case 5: In.FakeMove = new Vector2(0f, -1f); break;
                case 6: In.FakeMove = new Vector2(1f, 0f); break;
                case 7: In.FakeHeld.Add(K.Hitch); break;
                case 8: In.FakeMove = new Vector2(0f, 1f); In.FakeHeld.Add(K.Run); break;
            }
        }

        static void End(Engineer en, Sledge.Sled s)
        {
            if (phase == 0) return;
            float dist = Flat(en.transform.position, p0), v = dist / Mathf.Max(0.01f, pt);
            string line = $"{names[phase]}: {v:0.00} m/s over {pt:0.0} s ({dist:0.0} m, {frames} frames, {stuck} slowed under 0.5 m/s), pulling {(Sledge.Pulling(en.id) ? "yes" : "no")}, stamina {Ring1Pace.Stamina:0}";
            if (s != null) line += $"; sledge gap {minGap:0.00}-{maxGap:0.00} m, sideways swing {maxSide:0.00} m, frames on a built tile {onBuilt}, sledge y {minY:0.00}..{maxY:0.00} (player y {gY:0.00}), load {s.load.Count}";
            if (phase == 7) line += $"; sledges left standing {Sledge.All.FindAll(x => x.hookedBy < 0).Count}";
            Log(line);
        }

        // every straight phase starts on open ground far from the base (the first run walked into the base's walls)
        static void Put(Engineer en, int i)
        {
            var p = Ring1.Base + new Vector3(80f + 40f * i, 0f, 80f);
            var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            en.transform.position = p + Vector3.up * 0.1f; if (cc) cc.enabled = true;
            var h = Sledge.HookedTo(en.id); if (h != null) h.pos = new Vector3(p.x, 0f, p.z - Sledge.TowM);
            Log($"  (phase {i} starts at {p.x:0},{p.z:0}; ground ray {(Physics.Raycast(p + Vector3.up * 50f, Vector3.down, out var hit, 100f) ? hit.collider.name + " y " + hit.point.y.ToString("0.00") : "none")})");
        }

        static void Done(int code) { In.FakeHeld.Clear(); In.FakeMove = null; SessionState.SetBool(Flag, false); EditorApplication.Exit(code); }
    }
}
