using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Fight Gym (Lead brief Sat 5 Dec; Fight Gym section of "Lead - Playtest 2026-12-04 plan"). Opens from the F1 Test maps menu.
    // A flat grey arena south of the engine (the engine stays because the HUD and the Driver lean on it), the Driver in
    // third person with the gun out, and no raids (Fight.Quiet). F4 opens the panel (the mouse is free while it is open):
    //   F2 Raider pen: Siphon / Glowplug / Knocker x 1 / 5 / 20 at 12 or 25 m; Caller x 1 / 3 at 25 or 40 m; ranged raider x 1 / 3 at 30 or 45 m. God mode, endless ammo, slow motion.
    //   F3 Swarm arena: 50 / 100 / 300 / 500 Swarmlings (plain data, Swarm.cs) and the 100/300/500 benchmark.
    //   Rate this fight: 1-5 + a note, saved to telemetry with the fight's numbers.
    // The meter (top right) is always on: fps, frame ms (avg / worst over 1 s), swarm sim ms, GC bytes per frame.
    //   Raid replay: re-runs the spawns since the last Clear. Practice dummies: Siphon / Glowplug / Knocker size at 5 / 12 / 25 m.
    // Not yet: Caller / ranged raider (they don't exist yet), the LD's grey-box layout.
    public class FightGym : MonoBehaviour
    {
        public static FightGym I;
        public static bool PanelOpen;
        public static bool God = true, EndlessAmmo, Slow, Grown;
        public static string BenchResult = "";
        public static bool Benching;
        static readonly Vector3 Start = new Vector3(0f, 0f, -45f); // the Driver's spot: south of the engine, looking south

        public static void Build()
        {
            Knobs.Reload();
            Layout.BeginWorld();
            EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f);
            GameState.Reset();
            Layers.Setup();
            Random.InitState(System.Environment.TickCount);
            GameState.SessionStart = Time.time;
            Time.timeScale = 1;

            var world = new GameObject("World").transform;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.SetParent(world, false);
            ground.transform.localScale = new Vector3(44f, 1f, 44f); // 440 m: a swarm can start 150 m out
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
            PushDrill.Make(gym); // F6: the Push drill (Final push v02 §5)
            Swarm.Clear(); Raider.ResetV2Stats(); // knockdowns too: a new world
            PanelOpen = false; Benching = false; BenchResult = "";
            Dummy.MakeRow(Start);
            replay.Clear(); newSet = true;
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

        // ---------------- raid replay: the spawns since the last Clear, re-run with one button ----------------
        struct Spawn { public string kind; public int n; public float dist; }
        static readonly System.Collections.Generic.List<Spawn> replay = new System.Collections.Generic.List<Spawn>();
        static bool newSet = true, replaying;
        static void Record(string kind, int n, float dist)
        {
            if (replaying) return;
            if (newSet) { replay.Clear(); newSet = false; }
            replay.Add(new Spawn { kind = kind, n = n, dist = dist });
        }
        static string ReplayText()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var r in replay) { if (sb.Length > 0) sb.Append(", "); sb.Append(r.n).Append(' ').Append(r.kind).Append(" @").Append(r.dist.ToString("0")); }
            return sb.ToString();
        }
        public static void Replay()
        {
            if (replay.Count == 0) return;
            ClearAll(); fighting = false;
            replaying = true;
            foreach (var r in replay) { if (r.kind == "swarm") SpawnSwarm(r.n, r.dist); else if (r.kind == "master") SpawnMaster(r.dist); else SpawnRaider(r.kind, r.n, r.dist); }
            replaying = false; newSet = false;
            Telemetry.Log("gym_replay", "set", ReplayText());
        }

        public static float SwarmDist = 20f; // the swarm's start distance (F4: 20 / 75 / 150 m; the LD's question)

        static void SpawnRaider(string kind, int n, float dist)
        {
            Record(kind, n, dist);
            for (int i = 0; i < n; i++)
            {
                var at = Ahead(dist + Random.Range(-1.5f, 1.5f), (i - (n - 1) / 2f) * 1.6f);
                var g = Gleaner.Make(at, 2, kind == "knocker" || kind == "knocker2", false, kind == "glowplug", kind == "caller", kind == "ranged");
                if (kind == "knocker2") { g.r.MakeV2(); var to = (Engineer.I ? Engineer.I.transform.position : Start) - at; to.y = 0f; if (to.sqrMagnitude > 0.01f) g.transform.rotation = g.r.rot = g.r.rootRot = g.r.prevRot = Quaternion.LookRotation(to); } // Knocker v2 spec v01 (Gym only)
                if (Grown && kind != "caller" && kind != "ranged") g.Grow(); // E3d evolution A preview
            }
            FightStart();
            Telemetry.Log("gym_spawn", "kind", kind, "n", n, "dist", dist);
        }

        // a real grid turret (2x2), dist m ahead; 1 m to your right so it isn't on your line
        public static Turret GridTurret(float dist)
        {
            var at = Ahead(dist, 1f); var o = Grid.ToTile(at);
            for (int dx = 0; dx < Turret.Size; dx++) for (int dz = 0; dz < Turret.Size; dz++) // all its tiles free, or none placed (no stacked turrets)
                if (Grid.At(o + new Vector2Int(dx, dz)) != null) { Telemetry.Log("gym_grid_turret", "dist", dist, "blocked", true); return null; }
            var t = Turret.Make(o, 0);
            Telemetry.Log("gym_grid_turret", "dist", dist);
            return t;
        }
        public static void ClearGridTurrets() { foreach (var t in Turret.All.ToArray()) if (t != null) Grid.Remove(t); }

        static void SpawnSwarm(int n, float dist)
        {
            Record("swarm", n, dist);
            var en = Engineer.I; var p = en ? en.transform.position : Start;
            Swarm.SpawnArc(n, p, Quaternion.Euler(0f, Fight.Yaw, 0f) * Vector3.forward, dist, 50f, false); // gym swarms don't leave
            FightStart();
        }

        static void SpawnMaster(float dist)
        {
            Record("master", 40, dist);
            var en = Engineer.I; var p = en ? en.transform.position : Start; p.y = 0f;
            SwarmMaster.Spawn(Ahead(dist), Knobs.GetI("master_brood", 40), p);
            FightStart();
        }

        public static void ClearPen() { ClearAll(); SwarmMaster.Clear(); } // the Push drill's reset
        static void ClearAll()
        {
            foreach (var g in Gleaner.All.ToArray()) if (g) Destroy(g.gameObject);
            Gleaner.All.Clear();
            Swarm.Clear();
            Raider.ResetV2Stats();
            newSet = true; // the next spawn starts a new replay set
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
                replaying = true; SpawnSwarm(n, 20f); replaying = false;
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
            var tog = new GUIStyle(GUI.skin.toggle) { fontSize = Mathf.RoundToInt(14 * s) }; // a toggle needs the toggle style, or no box shows
            var penBtn0 = new GUIStyle(btn) { fontSize = Mathf.RoundToInt(11 * s), padding = new RectOffset(1, 1, 2, 2) };
            float w = 360 * s, x = 10 * s, y = 10 * s, bh = 26 * s;
            GUI.Box(new Rect(x, y, w, 1010 * s), ""); GUI.Box(new Rect(x, y, w, 1010 * s), "");
            x += 10 * s; w -= 20 * s; y += 6 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), "Fight Gym   (F4 closes)", head); y += 28 * s;

            GUI.Label(new Rect(x, y, w, 20 * s), "Raider pen: count @ m", head);
            Grown = GUI.Toggle(new Rect(x + w - 170 * s, y, 80 * s, 22 * s), Grown, " Grown", tog);
            if (GUI.Button(new Rect(x + w - 86 * s, y, 86 * s, 22 * s), "+10 clips", penBtn0)) { Fight.Clips += 10; Telemetry.Log("gym_clips", "clips", Fight.Clips); }
            y += 24 * s;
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
            {
                // E3e the Caller: it walks out to its spot outside the base, plants and calls (kill it in time or the next raid grows)
                GUI.Label(new Rect(x, y, 80 * s, bh), "caller", small);
                float bx = x + 80 * s;
                foreach (var (n, d) in new[] { (1, 25f), (1, 40f), (3, 40f) }) { if (GUI.Button(new Rect(bx, y, 68 * s, bh), $"{n}@{d:0}", penBtn)) SpawnRaider("caller", n, d); bx += 70 * s; }
                if (GUI.Button(new Rect(bx, y, w - (bx - x), bh), "next x1", penBtn)) Fight.CallerNext = 1f;
                y += bh + 2 * s;
                string cs = ""; foreach (var r in Raider.All) if (r.caller && !r.dead) cs += r.Calling ? $" CALLING {r.CallLeft:0.0}s" : " walking";
                GUI.Label(new Rect(x, y, w, 20 * s), $"next raid x{Fight.CallerNext:0.00}  |{(cs.Length > 0 ? cs : " no Callers")}", small);
                y += 22 * s;
            }
            {
                // E3f the ranged raider: shells you from 38 m; run at it and it can't get away
                GUI.Label(new Rect(x, y, 80 * s, bh), "ranged", small);
                float bx = x + 80 * s;
                foreach (var (n, d) in new[] { (1, 30f), (1, 45f), (3, 45f) }) { if (GUI.Button(new Rect(bx, y, 68 * s, bh), $"{n}@{d:0}", penBtn)) SpawnRaider("ranged", n, d); bx += 70 * s; }
                y += bh + 2 * s;
                GUI.Label(new Rect(x, y, w, 20 * s), $"shells {RangedShells.Fired}, hit you {RangedShells.HitPlayer}, hit buildings {RangedShells.HitBuildings}", small);
                y += 22 * s;
            }
            {
                // Knocker v2 (Systems spec v01, approved for now; Gym only): armour zones, the 0.8 s tell, the 13 m/s charge
                GUI.Label(new Rect(x, y, 80 * s, bh), "knocker v2", small);
                float bx = x + 80 * s;
                foreach (var (n, d) in new[] { (1, 15f), (1, 30f), (3, 30f) }) { if (GUI.Button(new Rect(bx, y, 68 * s, bh), $"{n}@{d:0}", penBtn)) SpawnRaider("knocker2", n, d); bx += 70 * s; }
                y += bh + 2 * s;
                var ks = new GUIStyle(small) { fontSize = Mathf.RoundToInt(11 * s), wordWrap = true };
                GUI.Label(new Rect(x, y, w, 46 * s), Raider.V2Status(), ks); y += 48 * s;
                // a real grid turret (Coder 1's Turret, via its public Make) so the v2 charge-at-turret path can be tested.
                // It doesn't fire in the Gym (turrets fire only in the engine's heat); the practice turrets below do fire.
                GUI.Label(new Rect(x, y, 80 * s, bh), "grid turret", small);
                bx = x + 80 * s;
                foreach (var d in new[] { 10f, 20f }) { if (GUI.Button(new Rect(bx, y, 68 * s, bh), $"@{d:0}", penBtn)) GridTurret(d); bx += 70 * s; }
                if (GUI.Button(new Rect(bx, y, 68 * s, bh), "clear", penBtn)) ClearGridTurrets();
                bx += 70 * s;
                { int n = 0; float hp = 0f; foreach (var t in Turret.All) if (t != null && !t.wrecked) { n++; hp += t.hp < 0f ? Turret.Hp : t.hp; } GUI.Label(new Rect(bx, y, w - (bx - x), bh), n == 0 ? "none" : $"{n} up, hp {hp:0}", small); }
                y += bh + 4 * s;
            }
            y += 6 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), $"Swarm arena (Swarmlings, {SwarmDist:0} m ahead)", head); y += 24 * s;
            {
                GUI.Label(new Rect(x, y, 90 * s, bh), "start at", small);
                float dx = x + 90 * s;
                foreach (var d in new[] { 20f, 75f, 150f }) { if (GUI.Button(new Rect(dx, y, 70 * s, bh), (Mathf.Approximately(SwarmDist, d) ? "> " : "") + d.ToString("0") + " m", btn)) SwarmDist = d; dx += 74 * s; }
                y += bh + 4 * s;
                float bx = x;
                foreach (var n in new[] { 50, 100, 300, 500 }) { if (GUI.Button(new Rect(bx, y, 64 * s, bh), "+" + n, btn)) SpawnSwarm(n, SwarmDist); bx += 68 * s; }
                if (GUI.Button(new Rect(bx, y, 64 * s, bh), "Clear", btn)) ClearAll();
                y += bh + 4 * s;
                // the swarm master (v02 §3; Gym only, its place in the progression is parked)
                GUI.Label(new Rect(x, y, 90 * s, bh), "master+40", small);
                bx = x + 90 * s;
                foreach (var d in new[] { 30f, 45f, 60f }) { if (GUI.Button(new Rect(bx, y, 56 * s, bh), "@" + d.ToString("0"), penBtn)) SpawnMaster(d); bx += 58 * s; }
                y += bh + 2 * s;
                GUI.Label(new Rect(x, y, 90 * s, bh), "order now", small);
                bx = x + 90 * s;
                foreach (var o in new[] { SwarmMaster.Rush, SwarmMaster.Defend, SwarmMaster.Split, SwarmMaster.Burrow })
                { if (GUI.Button(new Rect(bx, y, 58 * s, bh), SwarmMaster.Names[o], penBtn)) SwarmMaster.Force(o); bx += 60 * s; }
                y += bh + 2 * s;
                { var ms = new GUIStyle(small) { fontSize = Mathf.RoundToInt(11 * s), wordWrap = true }; GUI.Label(new Rect(x, y, w, 46 * s), SwarmMaster.Status(), ms); y += 48 * s; }
                GUI.enabled = !Benching;
                if (GUI.Button(new Rect(x, y, w, bh), Benching ? "Benchmark running..." : "Benchmark 100 / 300 / 500 (~30 s)", btn)) Bench();
                GUI.enabled = true;
                y += bh + 4 * s;
                if (BenchResult.Length > 0) { var bs = new GUIStyle(small) { fontSize = Mathf.RoundToInt(11 * s), wordWrap = true }; GUI.Label(new Rect(x, y, w, 96 * s), BenchResult, bs); y += 98 * s; }
            }
            y += 4 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), "Raid replay", head); y += 24 * s;
            GUI.enabled = replay.Count > 0;
            if (GUI.Button(new Rect(x, y, w, bh), replay.Count > 0 ? "Replay: " + ReplayText() : "Replay (spawn something first)", new GUIStyle(btn) { fontSize = Mathf.RoundToInt(12 * s), clipping = TextClipping.Clip })) Replay();
            GUI.enabled = true;
            y += bh + 4 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), "Practice dummies (5 / 12 / 25 m)", head); y += 24 * s;
            {
                bool show = GUI.Toggle(new Rect(x, y, w / 3f, bh), Dummy.Shown, " Show", tog);
                if (show != Dummy.Shown) Dummy.Show(show);
                Dummy.Moving = GUI.Toggle(new Rect(x + w / 3f, y, w / 3f, bh), Dummy.Moving, " Moving", tog);
                if (GUI.Button(new Rect(x + 2 * w / 3f, y, w / 3f, bh), "Reset", btn)) Dummy.ResetAll();
                y += bh + 4 * s;
            }
            y += 4 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), $"Turret stand-in (until Coder 1's Turret): {GymTurret.Status}", small); y += 22 * s;
            if (GUI.Button(new Rect(x, y, w / 4f - 2 * s, bh), "Place 8 m", penBtn0)) GymTurret.Place();
            if (GUI.Button(new Rect(x + w / 4f, y, w / 4f - 2 * s, bh), "+1 clip", penBtn0)) GymTurret.Load(1);
            if (GUI.Button(new Rect(x + w / 2f, y, w / 4f - 2 * s, bh), "Clear", penBtn0)) GymTurret.ClearAll();
            GymTurret.Heated = GUI.Toggle(new Rect(x + 3 * w / 4f, y, w / 4f, bh), GymTurret.Heated, " Heat", tog);
            y += bh + 8 * s;
            God = GUI.Toggle(new Rect(x, y, w / 3f, bh), God, " God mode", tog);
            EndlessAmmo = GUI.Toggle(new Rect(x + w / 3f, y, w / 3f, bh), EndlessAmmo, " Endless ammo", tog);
            Slow = GUI.Toggle(new Rect(x + 2 * w / 3f, y, w / 3f, bh), Slow, " Slow 0.3x", tog);
            y += bh + 10 * s;

            GUI.Label(new Rect(x, y, w, 20 * s), "Rate this fight", head); y += 24 * s;
            float dur = fighting ? Time.time - fightT0 : 0f;
            int kills = Fight.Kills - kills0 + Swarm.Kills - swarmKills0 + SwarmMaster.Kills;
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
            CamPanel(s, small, btn, head);
        }

        // Fight camera tuning (director 12-05): live sliders for the fight_cam_* knobs (Knobs.Set, this session), Save writes
        // them into knobs.csv (editor only), Reset goes back to the file. Right mouse in the gym shows the aim values.
        static readonly (string key, string label, float lo, float hi)[] CamRows =
        {
            ("fight_cam_back_m", "Behind (m)", 0.4f, 5f), ("fight_cam_right_m", "Right (m)", -1f, 1.5f),
            ("fight_cam_up_m", "Height (m)", 0.8f, 2.6f), ("fight_cam_fov", "FOV", 30f, 90f),
            ("fight_cam_aim_back_m", "Aim: behind (m)", 0.3f, 4f), ("fight_cam_aim_right_m", "Aim: right (m)", -1f, 1.5f),
            ("fight_cam_aim_up_m", "Aim: height (m)", 0.8f, 2.6f), ("fight_ads_fov_mult", "Aim: FOV x", 0.4f, 1f),
            ("fight_ads_in_s", "Aim: in (s)", 0.02f, 0.6f),
        };
        static readonly float[] camDefs = { 1.2f, 0.6f, 1.65f, 60f, 0.9f, 0.55f, 1.6f, 0.75f, 0.15f };
        string camMsg = "";
        void CamPanel(float s, GUIStyle small, GUIStyle btn, GUIStyle head)
        {
            float w = 300 * s, x = 380 * s, y = 10 * s, rh = 36 * s;
            GUI.Box(new Rect(x, y, w, (66 + CamRows.Length * 36 + 52) * s), ""); GUI.Box(new Rect(x, y, w, (66 + CamRows.Length * 36 + 52) * s), "");
            x += 10 * s; w -= 20 * s; y += 6 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), "Fight camera (fight_cam_*)", head); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), Fight.Aiming ? "aiming (right mouse)" : "hip (hold right mouse to see aim)", small); y += 22 * s;
            for (int i = 0; i < CamRows.Length; i++)
            {
                var r = CamRows[i]; float v = Knobs.Get(r.key, camDefs[i]);
                GUI.Label(new Rect(x, y, w, 18 * s), $"{r.label}: {v:0.00}", small);
                float nv = GUI.HorizontalSlider(new Rect(x, y + 20 * s, w, 14 * s), v, r.lo, r.hi);
                if (Mathf.Abs(nv - v) > 1e-4f) Knobs.Set(r.key, Mathf.Round(nv * 100f) / 100f);
                y += rh;
            }
            if (GUI.Button(new Rect(x, y, w / 2f - 2 * s, 26 * s), "Save to knobs.csv", btn)) camMsg = SaveCam();
            if (GUI.Button(new Rect(x + w / 2f + 2 * s, y, w / 2f - 2 * s, 26 * s), "Reset (file)", btn)) { Knobs.Reload(); camMsg = "Back to knobs.csv"; }
            y += 28 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), camMsg, small);
        }

        static string SaveCam()
        {
            if (!Application.isEditor) return "Save works in the editor only";
            var p = TuningPanel.KnobsPath; if (!System.IO.File.Exists(p)) return "No knobs.csv";
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            string text = System.IO.File.ReadAllText(p); string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = new List<string>(text.Split(new[] { nl }, System.StringSplitOptions.None));
            int changed = 0;
            for (int i = 0; i < CamRows.Length; i++)
            {
                string key = CamRows[i].key, val = Knobs.Get(key, camDefs[i]).ToString("0.###", ci);
                for (int j = 0; j < lines.Count; j++)
                {
                    if (!lines[j].StartsWith(key + ",")) continue;
                    int a = key.Length + 1, b = lines[j].IndexOf(',', a);
                    string nline = lines[j].Substring(0, a) + val + (b >= 0 ? lines[j].Substring(b) : "");
                    if (nline != lines[j]) { lines[j] = nline; changed++; }
                    break;
                }
            }
            System.IO.File.WriteAllText(p, string.Join(nl, lines));
            Telemetry.Log("fight_cam_save", "changed", changed);
#if UNITY_EDITOR
            UnityEditor.AssetDatabase.ImportAsset("Assets/_Game/Resources/Data/knobs.csv");
#endif
            return changed == 0 ? "knobs.csv already has these" : $"Saved {changed} value(s)";
        }
    }

    // Fight Gym F1 firing range: practice dummies the size of each raider (same collider), with that raider's health,
    // in a row right of the firing lane (the lane between the posts stays clear for spawns).
    // They stand still (or strafe 3 m side to side with Moving), show each hit's damage and the health left, and say
    // how many shots and seconds a kill took. A killed dummy stands up again after 1.5 s; Reset refills them all.
    public class Dummy : MonoBehaviour
    {
        public static readonly System.Collections.Generic.List<Dummy> All = new System.Collections.Generic.List<Dummy>();
        public static bool Shown = true, Moving;
        string kind; float dist, maxHp, hp, firstHitT = -1f, killedT = -1f, killSecs, baseX, phase; int hits, killShots;
        struct Pop { public float dmg, t; public Vector3 at; }
        readonly System.Collections.Generic.List<Pop> pops = new System.Collections.Generic.List<Pop>();
        GameObject look;

        public static void MakeRow(Vector3 start)
        {
            All.Clear(); Shown = true; Moving = false;
            foreach (var d in new[] { 5f, 12f, 25f })
            {
                Make("siphon", start + new Vector3(-8f, 0f, -d), d);
                Make("glowplug", start + new Vector3(-11f, 0f, -d), d);
                Make("knocker", start + new Vector3(-14.5f, 0f, -d), d);
            }
        }

        static void Make(string kind, Vector3 at, float dist)
        {
            var go = new GameObject("Dummy_" + kind + "_" + dist);
            go.transform.position = at;
            var dm = go.AddComponent<Dummy>();
            dm.kind = kind; dm.dist = dist; dm.baseX = at.x; dm.phase = Random.value * 6f;
            var c = new Color(0.78f, 0.74f, 0.66f); // pale sandbag, so it never reads as a live raider
            if (kind == "knocker")
            {
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(1.6f, 2f, 1.4f); col.center = new Vector3(0, 1f, 0);
                dm.look = Prim.Shape(PrimitiveType.Cube, "Look", go.transform, new Vector3(1.5f, 1.9f, 1.3f), new Vector3(0, 0.95f, 0), c);
                dm.maxHp = Knobs.Get("fight_knocker_hp", 12f);
            }
            else if (kind == "glowplug")
            {
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(0.8f, 0.9f, 1.8f); col.center = new Vector3(0, 0.45f, 0);
                dm.look = Prim.Shape(PrimitiveType.Cube, "Look", go.transform, new Vector3(0.7f, 0.85f, 1.7f), new Vector3(0, 0.43f, 0), c);
                dm.maxHp = Knobs.Get("fight_hunter_hp", 6f);
            }
            else
            {
                var col = go.AddComponent<CapsuleCollider>(); col.radius = 0.45f; col.height = 1.3f; col.center = new Vector3(0, 0.65f, 0);
                dm.look = Prim.Shape(PrimitiveType.Capsule, "Look", go.transform, new Vector3(0.85f, 0.65f, 0.85f), new Vector3(0, 0.65f, 0), c);
                dm.maxHp = Knobs.Get("fight_siphon_hp", 3f);
            }
            foreach (var cl in dm.look.GetComponentsInChildren<Collider>()) Prim.Kill(cl); // the root collider is the raider's
            dm.hp = dm.maxHp;
            All.Add(dm);
        }

        public static void Show(bool on) { Shown = on; foreach (var d in All) if (d) d.gameObject.SetActive(on); }
        public static void ResetAll() { foreach (var d in All) if (d) d.Refill(); }
        void Refill() { hp = maxHp; hits = 0; firstHitT = killedT = -1f; pops.Clear(); look.SetActive(true); }
        void OnDestroy() => All.Remove(this);

        public void Hit(float dmg, Vector3 at, float range)
        {
            if (killedT >= 0f) return;
            if (firstHitT < 0f) firstHitT = Time.time;
            hits++; hp -= dmg;
            pops.Add(new Pop { dmg = dmg, t = Time.time, at = at });
            if (hp <= 0f)
            {
                hp = 0f; killedT = Time.time; killShots = hits; killSecs = Time.time - firstHitT;
                look.SetActive(false); Tracer.Spark(transform.position + Vector3.up, Vector3.up);
                Telemetry.Log("dummy_kill", "kind", kind, "dist", dist, "range", range, "shots", killShots, "secs", killSecs, "moving", Moving);
            }
        }

        void Update()
        {
            if (killedT >= 0f && Time.time - killedT > 1.5f) Refill();
            var p = transform.position;
            p.x = Moving ? baseX + Mathf.Sin(Time.time * Knobs.Get("fight_dummy_speed", 4f) / 3f + phase) * 3f : baseX;
            transform.position = p;
            for (int i = pops.Count - 1; i >= 0; i--) if (Time.time - pops[i].t > 0.9f) pops.RemoveAt(i);
        }

        static GUIStyle st;
        void OnGUI()
        {
            var cam = Camera.main; if (!cam) return;
            float s = Mathf.Max(1f, Screen.height / 1080f);
            if (st == null) st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            st.fontSize = Mathf.RoundToInt(13 * s);
            var top = transform.position + Vector3.up * (kind == "knocker" ? 2.4f : 1.6f);
            var sp = cam.WorldToScreenPoint(top);
            if (sp.z <= 0f || sp.z > 35f) return;
            float y = Screen.height - sp.y;
            string line = killedT >= 0f ? $"KILLED  {killShots} shots, {killSecs:0.0} s" : $"{kind} {dist:0} m   {hp:0.#}/{maxHp:0} hp";
            st.normal.textColor = killedT >= 0f ? new Color(1f, 0.85f, 0.3f) : Color.white;
            GUI.Label(new Rect(sp.x - 110 * s, y - 12 * s, 220 * s, 22 * s), line, st);
            foreach (var pp in pops)
            {
                float a = (Time.time - pp.t) / 0.9f;
                var ps = cam.WorldToScreenPoint(pp.at + Vector3.up * (0.3f + a * 0.8f));
                if (ps.z <= 0f) continue;
                st.normal.textColor = new Color(1f, 0.55f, 0.3f, 1f - a);
                GUI.Label(new Rect(ps.x - 40 * s, Screen.height - ps.y - 11 * s, 80 * s, 22 * s), "-" + pp.dmg.ToString("0.##"), st);
            }
        }
    }

    // A stand-in for Coder 1's Turret (plain-data building) so turret FIRING can be tested in the Fight Gym before it lands:
    // a grey box with a pivot, its own rounds and yaw, driven by the same TurretFire.Step the real one's FireTick will call.
    // Fight Gym only. "Heat" stands for Power.At(turret) > 0 (the arena is outside the engine's heat).
    public class GymTurret : MonoBehaviour
    {
        public static readonly List<GymTurret> All = new List<GymTurret>();
        public static bool Heated = true;
        static int nextKey = 900000;
        int key; public int rounds; public float yaw; public int targetId; Transform pivot, muzzle;
        public static string Status { get { int n = 0, r = 0; foreach (var t in All) if (t) { n++; r += t.rounds; } return n == 0 ? "none" : $"{n} up, {r} rounds, kills {TurretFire.Kills}, shots {TurretFire.Shots}"; } }
        public static void Place()
        {
            var en = Engineer.I; if (!en) return;
            var fwd = Quaternion.Euler(0f, Fight.Yaw, 0f) * Vector3.forward;
            var at = en.transform.position + fwd * 8f; at.y = 0f;
            var go = new GameObject("GymTurret"); go.transform.position = at;
            var t = go.AddComponent<GymTurret>(); t.key = ++nextKey; t.yaw = Fight.Yaw;
            Prim.Shape(PrimitiveType.Cube, "Base", go.transform, new Vector3(1.8f, 0.6f, 1.8f), new Vector3(0, 0.3f, 0), new Color(0.3f, 0.3f, 0.32f));
            t.pivot = new GameObject("Pivot").transform; t.pivot.SetParent(go.transform, false); t.pivot.localPosition = new Vector3(0, 0.9f, 0);
            Prim.Shape(PrimitiveType.Cube, "Head", t.pivot, new Vector3(0.8f, 0.5f, 0.8f), Vector3.zero, new Color(0.45f, 0.42f, 0.38f));
            Prim.Shape(PrimitiveType.Cube, "Barrel", t.pivot, new Vector3(0.15f, 0.15f, 1.1f), new Vector3(0, 0.05f, 0.75f), new Color(0.15f, 0.15f, 0.15f));
            t.muzzle = new GameObject("Muzzle").transform; t.muzzle.SetParent(t.pivot, false); t.muzzle.localPosition = new Vector3(0, 0.05f, 1.35f);
            t.rounds = Knobs.GetI("turret_clips_max", 3) * Fight.Mag;
            All.Add(t);
            Telemetry.Log("gym_turret", "rounds", t.rounds);
        }
        public static void Load(int clips) { foreach (var t in All) if (t) t.rounds = Mathf.Min(t.rounds + clips * Fight.Mag, Knobs.GetI("turret_clips_max", 3) * Fight.Mag); }
        public static void ClearAll() { foreach (var t in All) if (t) { TurretFire.Forget(t.key); Destroy(t.gameObject); } All.Clear(); }
        bool UseRound() { if (rounds <= 0) return false; rounds--; return true; }
        void OnDestroy() => All.Remove(this);
        void Update()
        {
            TurretFire.Step(key, transform.position, ref yaw, ref targetId, Heated, UseRound, muzzle, Time.deltaTime);
            pivot.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
