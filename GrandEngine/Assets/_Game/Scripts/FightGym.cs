using UnityEngine;

namespace GrandEngine
{
    // Fight Gym (Lead brief Sat 5 Dec; Fight Gym section of "Lead - Playtest 2026-12-04 plan"). Opens from the F1 Test maps menu.
    // A flat grey arena south of the engine (the engine stays because the HUD and the Driver lean on it), the Driver in
    // third person with the gun out, and no raids (Fight.Quiet). F4 opens the panel (the mouse is free while it is open):
    //   F2 Raider pen: Siphon / Glowplug / Knocker x 1 / 5 / 20 at 12 or 25 m. God mode, endless ammo, slow motion.
    //   F3 Swarm arena: 50 / 100 / 300 / 500 Swarmlings (plain data, Swarm.cs) and the 100/300/500 benchmark.
    //   Rate this fight: 1-5 + a note, saved to telemetry with the fight's numbers.
    // The meter (top right) is always on: fps, frame ms (avg / worst over 1 s), swarm sim ms, GC bytes per frame.
    // Not yet: F1 firing-range dummies, F4 raid replay, Caller / ranged raider (they don't exist yet), the LD's grey-box layout.
    public class FightGym : MonoBehaviour
    {
        public static FightGym I;
        public static bool PanelOpen;
        public static bool God = true, EndlessAmmo, Slow;
        public static string BenchResult = "";
        public static bool Benching;
        static readonly Vector3 Start = new Vector3(0f, 0f, -45f); // the Driver's spot: south of the engine, looking south

        public static void Build()
        {
            Knobs.Reload();
            Layout.BeginWorld();
            EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f);
            GameState.Reset();
            Omens.Clear();
            Layers.Setup();
            Random.InitState(System.Environment.TickCount);
            GameState.SessionStart = Time.time;
            Time.timeScale = 1;

            var world = new GameObject("World").transform;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.SetParent(world, false);
            ground.transform.localScale = new Vector3(24f, 1f, 24f); // 240 m
            var gm = new Material(Prim.Lit); gm.SetColor("_BaseColor", new Color(0.24f, 0.25f, 0.26f)); gm.SetFloat("_Smoothness", 0.1f);
            ground.GetComponent<Renderer>().sharedMaterial = gm;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.1f; sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);

            // distance posts down the range (south of the Driver): 5 / 12 / 25 m, and a far line at 40 m
            foreach (var d in new[] { 5f, 12f, 25f, 40f })
                for (int sx = -1; sx <= 1; sx += 2)
                    Prim.Shape(PrimitiveType.Cube, "Post" + d, world, new Vector3(0.2f, 1.6f, 0.2f), Start + new Vector3(sx * 6f, 0.8f, -d), new Color(0.9f, 0.75f, 0.2f));

            Grid.Clear();
            Deposit.All.Clear();
            Fight.Make();
            Fight.Quiet = true; Fight.On = true; Fight.Yaw = 180f; Fight.Pitch = 10f;
            Sim.Reset(); new GameObject("Factory").AddComponent<Factory>();
            EngineCore.Make();

            Engineer.Make(Start);
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            Tutorial.Off(); Tutorial.Line = ""; Tutorial.HintNow = "";
            Telemetry.Begin();
            Power.Reset();
            var cam = IsoCamera.Make(Engineer.I.transform);
            Bootstrap.PostFx(cam.GetComponent<Camera>());
            { var al = cam.GetComponent<AudioListener>(); if (al && !al.GetComponent<MasterLimiter>()) al.gameObject.AddComponent<MasterLimiter>(); }
            new GameObject("HUD").AddComponent<Hud>();
            var gym = new GameObject("FightGym");
            I = gym.AddComponent<FightGym>();
            gym.AddComponent<SwarmRunner>();
            Swarm.Clear();
            PanelOpen = false; Benching = false; BenchResult = "";
            Telemetry.Log("gym", "station", "Fight Gym");
        }

        void OnDestroy() { if (I == this) { I = null; PanelOpen = false; Time.timeScale = 1f; } if (gcRec.Valid) gcRec.Dispose(); }

        // ---------------- spawning ----------------
        static Vector3 Ahead(float d, float side = 0f)
        {
            var en = Engineer.I; var p = en ? en.transform.position : Start; p.y = 0f;
            var f = Quaternion.Euler(0f, Fight.Yaw, 0f) * Vector3.forward;
            var r = Quaternion.Euler(0f, Fight.Yaw + 90f, 0f) * Vector3.forward;
            return p + f * d + r * side;
        }

        static void SpawnRaider(string kind, int n, float dist)
        {
            for (int i = 0; i < n; i++)
            {
                var at = Ahead(dist + Random.Range(-1.5f, 1.5f), (i - (n - 1) / 2f) * 1.6f);
                Gleaner.Make(at, 2, kind == "knocker", false, kind == "glowplug");
            }
            FightStart();
            Telemetry.Log("gym_spawn", "kind", kind, "n", n, "dist", dist);
        }

        static void SpawnSwarm(int n, float dist)
        {
            var en = Engineer.I; var p = en ? en.transform.position : Start;
            Swarm.SpawnArc(n, p, Quaternion.Euler(0f, Fight.Yaw, 0f) * Vector3.forward, dist);
            FightStart();
        }

        static void ClearAll()
        {
            foreach (var g in Gleaner.All.ToArray()) if (g) Destroy(g.gameObject);
            Gleaner.All.Clear();
            Swarm.Clear();
        }

        // ---------------- the fight's numbers (for the rating) ----------------
        static bool fighting; static float fightT0, dmgTaken; static int shots, lastAmmo, hitsTaken, kills0, swarmKills0;
        static void FightStart()
        {
            if (fighting) return;
            fighting = true; fightT0 = Time.time; dmgTaken = 0; shots = 0; hitsTaken = 0; kills0 = Fight.Kills; swarmKills0 = Swarm.Kills; lastAmmo = Fight.Ammo;
        }
        int rating; string note = "";
        float lastHp = -1f;

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f4Key.wasPressedThisFrame && !TestMapsMenu.Open) PanelOpen = !PanelOpen;
            if (PanelOpen && !TestMapsMenu.Open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            var en = Engineer.I;
            if (en)
            {
                if (lastHp >= 0f && en.hp < lastHp) { dmgTaken += lastHp - en.hp; hitsTaken++; }
                if (God && !en.Dead) en.hp = Fight.DiverHp;
                lastHp = en.hp;
            }
            if (Fight.Ammo < lastAmmo) shots += lastAmmo - Fight.Ammo;
            if (EndlessAmmo && Fight.Ammo < Fight.Mag && Fight.ReloadT <= 0f) Fight.Ammo = Fight.Mag;
            lastAmmo = Fight.Ammo;
            if (!Benching) { float want = Slow ? 0.3f : 1f; if (!Mathf.Approximately(Time.timeScale, want) && (Mathf.Approximately(Time.timeScale, 1f) || Mathf.Approximately(Time.timeScale, 0.3f))) Time.timeScale = want; }
            Meter();
        }

        // ---------------- the meter ----------------
        static float mT, mSum, mMax; static int mN; static long gcSum;
        static Unity.Profiling.ProfilerRecorder gcRec; // "GC Allocated In Frame" (System.GC's per-thread count reads 0 under Unity's Mono)
        public static float Fps, AvgMs, WorstMs, GcPerFrame;
        static void Meter()
        {
            float ms = Time.unscaledDeltaTime * 1000f;
            if (!gcRec.Valid) gcRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame");
            gcSum += gcRec.LastValue;
            mSum += ms; mMax = Mathf.Max(mMax, ms); mN++; mT += Time.unscaledDeltaTime;
            if (mT >= 1f)
            {
                AvgMs = mSum / mN; WorstMs = mMax; Fps = 1000f / AvgMs; GcPerFrame = gcSum / (float)mN;
                mT = mSum = mMax = 0f; mN = 0; gcSum = 0;
            }
        }

        // ---------------- the benchmark (F3) ----------------
        // For each count: clear, spawn that many Swarmlings in an arc 20 m ahead, let them close in for settle_s, then
        // sample sample_s of frames. God mode on, nobody fires. Result lines go to the panel, the Console and telemetry.
        public static void Bench(int[] counts = null, float settleS = 3f, float sampleS = 5f)
        {
            if (!I || Benching) return;
            I.StartCoroutine(I.BenchRun(counts ?? new[] { 100, 300, 500 }, settleS, sampleS));
        }

        System.Collections.IEnumerator BenchRun(int[] counts, float settleS, float sampleS)
        {
            Benching = true; God = true; Slow = false; Time.timeScale = 1f;
            var sb = new System.Text.StringBuilder();
            sb.Append("swarm bench (editor, ").Append(Screen.width).Append('x').Append(Screen.height).Append(", shadows ").Append(Knobs.Get("fight_swarm_shadows", 1f) > 0f ? "on" : "off").Append(")\n");
            foreach (var n in counts)
            {
                ClearAll(); yield return null;
                SpawnSwarm(n, 20f);
                float t = 0f; while (t < settleS) { t += Time.unscaledDeltaTime; yield return null; }
                var frames = new System.Collections.Generic.List<float>(1024);
                float simSum = 0f; long gcBytes = 0; int gcCount0 = System.GC.CollectionCount(0);
                t = 0f;
                while (t < sampleS) { yield return null; t += Time.unscaledDeltaTime; frames.Add(Time.unscaledDeltaTime * 1000f); simSum += Swarm.TickMs; if (gcRec.Valid) gcBytes += gcRec.LastValue; }
                frames.Sort();
                float sum = 0f; foreach (var f in frames) sum += f;
                float avg = sum / frames.Count, p95 = frames[Mathf.Min(frames.Count - 1, (int)(frames.Count * 0.95f))], worst = frames[frames.Count - 1];
                string line = $"{n,4} swarmlings ({Swarm.Count} alive): {1000f / avg:0} fps, avg {avg:0.0} ms, p95 {p95:0.0} ms, worst {worst:0.0} ms, swarm sim {simSum / frames.Count:0.00} ms, GC {gcBytes / (float)frames.Count:0} B/frame, gen0 GCs {System.GC.CollectionCount(0) - gcCount0}";
                sb.Append(line).Append('\n');
                Debug.Log("[SwarmBench] " + line);
                Telemetry.Log("swarm_bench", "n", n, "alive", Swarm.Count, "fps", 1000f / avg, "avg_ms", avg, "p95_ms", p95, "worst_ms", worst, "sim_ms", simSum / frames.Count, "gc_b_frame", gcBytes / (float)frames.Count);
            }
            ClearAll();
            BenchResult = sb.ToString();
            Benching = false;
        }

        // ---------------- the panel ----------------
        void OnGUI()
        {
            float s = Mathf.Max(1f, Screen.height / 1080f);
            var small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(14 * s) };
            // meter, top right
            var mr = new Rect(Screen.width - 330 * s, Screen.height - 150 * s, 320 * s, 64 * s);
            GUI.Box(mr, "");
            GUI.Label(new Rect(mr.x + 8 * s, mr.y + 4 * s, mr.width, 20 * s), $"{Fps:0} fps   {AvgMs:0.0} ms avg   {WorstMs:0.0} worst", small);
            GUI.Label(new Rect(mr.x + 8 * s, mr.y + 22 * s, mr.width, 20 * s), $"swarm {Swarm.Count}  sim {Swarm.TickMs:0.00} ms   raiders {Gleaner.All.Count}", small);
            GUI.Label(new Rect(mr.x + 8 * s, mr.y + 40 * s, mr.width, 20 * s), $"GC {GcPerFrame:0} B/frame   F4 = Fight Gym panel", small);
            if (!PanelOpen) return;

            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(14 * s) };
            var head = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16 * s), fontStyle = FontStyle.Bold };
            float w = 360 * s, x = 10 * s, y = 10 * s, bh = 26 * s;
            GUI.Box(new Rect(x, y, w, 590 * s), ""); GUI.Box(new Rect(x, y, w, 590 * s), "");
            x += 10 * s; w -= 20 * s; y += 6 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), "Fight Gym   (F4 closes)", head); y += 28 * s;

            GUI.Label(new Rect(x, y, w, 20 * s), "Raider pen: count @ metres ahead", head); y += 24 * s;
            var penBtn = new GUIStyle(btn) { fontSize = Mathf.RoundToInt(11 * s), padding = new RectOffset(1, 1, 2, 2) };
            foreach (var kind in new[] { "siphon", "glowplug", "knocker" })
            {
                GUI.Label(new Rect(x, y, 80 * s, bh), kind, small);
                float bx = x + 80 * s;
                foreach (var n in new[] { 1, 5, 20 })
                    foreach (var d in new[] { 12f, 25f })
                    {
                        if (GUI.Button(new Rect(bx, y, 44 * s, bh), $"{n}@{d:0}", penBtn)) SpawnRaider(kind, n, d);
                        bx += 46 * s;
                    }
                y += bh + 4 * s;
            }
            y += 6 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), "Swarm arena (Swarmlings, 20 m ahead)", head); y += 24 * s;
            {
                float bx = x;
                foreach (var n in new[] { 50, 100, 300, 500 }) { if (GUI.Button(new Rect(bx, y, 64 * s, bh), "+" + n, btn)) SpawnSwarm(n, 20f); bx += 68 * s; }
                if (GUI.Button(new Rect(bx, y, 64 * s, bh), "Clear", btn)) ClearAll();
                y += bh + 4 * s;
                GUI.enabled = !Benching;
                if (GUI.Button(new Rect(x, y, w, bh), Benching ? "Benchmark running..." : "Benchmark 100 / 300 / 500 (~30 s)", btn)) Bench();
                GUI.enabled = true;
                y += bh + 4 * s;
                if (BenchResult.Length > 0) { var bs = new GUIStyle(small) { fontSize = Mathf.RoundToInt(11 * s), wordWrap = true }; GUI.Label(new Rect(x, y, w, 96 * s), BenchResult, bs); y += 98 * s; }
            }
            y += 4 * s;
            God = GUI.Toggle(new Rect(x, y, w / 3f, bh), God, " God mode", small);
            EndlessAmmo = GUI.Toggle(new Rect(x + w / 3f, y, w / 3f, bh), EndlessAmmo, " Endless ammo", small);
            Slow = GUI.Toggle(new Rect(x + 2 * w / 3f, y, w / 3f, bh), Slow, " Slow 0.3x", small);
            y += bh + 10 * s;

            GUI.Label(new Rect(x, y, w, 20 * s), "Rate this fight", head); y += 24 * s;
            float dur = fighting ? Time.time - fightT0 : 0f;
            int kills = Fight.Kills - kills0 + Swarm.Kills - swarmKills0;
            GUI.Label(new Rect(x, y, w, 20 * s), $"{dur:0} s, kills {kills}, shots {shots}, damage taken {dmgTaken:0} ({hitsTaken} hits)", small); y += 22 * s;
            {
                string[] words = { "too easy", "easy", "right", "hard", "too hard" };
                float bw = (w - 16 * s) / 5f;
                for (int i = 0; i < 5; i++) if (GUI.Button(new Rect(x + i * (bw + 4 * s), y, bw, bh), (rating == i + 1 ? "> " : "") + (i + 1) + " " + words[i], new GUIStyle(btn) { fontSize = Mathf.RoundToInt(11 * s) })) rating = i + 1;
                y += bh + 4 * s;
            }
            note = GUI.TextField(new Rect(x, y, w, bh), note); y += bh + 4 * s;
            GUI.enabled = rating > 0;
            if (GUI.Button(new Rect(x, y, w, bh), "Save rating", btn))
            {
                Telemetry.Log("fight_rating", "rating", rating, "note", note, "secs", dur, "kills", kills, "shots", shots, "dmg_taken", dmgTaken, "hits_taken", hitsTaken,
                    "raiders_alive", Gleaner.All.Count, "swarm_alive", Swarm.Count);
                Fight.Flash($"Rated {rating}/5, saved", new Color(0.6f, 1f, 0.6f));
                rating = 0; note = ""; fighting = false;
            }
            GUI.enabled = true;
        }
    }
}
