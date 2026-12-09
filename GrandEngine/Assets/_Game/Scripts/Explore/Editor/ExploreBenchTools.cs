using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-1 tools, batch-mode friendly: build the bench scene, and capture the stills, the clip and the numbers for the note.
    public static class ExploreBenchTools
    {
        public const string ScenePath = "Assets/_Game/Scenes/Bench_Explore.unity";
        const string Stem = "../reports/playtest/2026-12-09_exp1b_";

        // EXP-2: six stills of the mood: low (the lake shore), middle (rolling ground), high (the ridge flank), two looks each,
        // the character running in the CAM-1 moving framing
        public static void Exp2()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name)
            {
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_exp2_" + name + ".png", tex.EncodeToPNG());
            }
            void At(string name, Vector3 p, float yaw)
            {
                b.Put(p); b.Yaw = yaw; b.Pitch = Knobs.Get("master_cam_pitch_deg", 12f);
                for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false); // 1.5 s of running: the gait and the snow settle
                Shot(name); var f = b.Walker.position; Debug.Log($"EXP2 {name}: at {f}, ground {W.Sample(f.x, f.z):0.0} m");
            }
            At(null, new Vector3(W.Lake.x, 0f, W.Lake.y - W.LakeR - 30f), 0f); // warm the shaders
            float px0 = W.PassX.Count > 0 ? W.PassX[0] : W.Size * 0.5f, rx = px0 + 120f, rz = W.RidgeZ(rx);
            At("low_a", new Vector3(W.Lake.x, 0f, W.Lake.y - W.LakeR - 30f), 0f);          // toward the frozen lake
            At("low_b", new Vector3(W.Lake.x + W.LakeR * 0.5f, 0f, W.Lake.y), 90f);        // on the ice, toward the shore
            var st = W.Spots.Find(s => s.kind == ExploreWorld.Start).p;
            At("mid_a", st + new Vector3(10f, 0f, -30f), 0f);                               // rolling ground by the start
            At("mid_b", new Vector3(px0, 0f, W.RidgeZ(px0) - W.Half - 70f), 0f);           // the ridge and its pass ahead
            Vector3 top = st; float topY = -99f; // the highest rolling ground away from the ridge wall (the wall itself is too steep to stand on)
            for (float z = 40f; z < W.Size - 40f; z += 10f) for (float x = 40f; x < W.Size - 40f; x += 10f)
            { float y = W.Sample(x, z); if (y > topY && W.RidgeDist(x, z) > W.Half * 2.5f && W.Open(new Vector2(x, z), 2f)) { topY = y; top = new Vector3(x, 0f, z); } }
            At("high_a", top + new Vector3(0f, 0f, -12f), 0f);                              // up onto the highest rolling ground
            At("high_b", top + new Vector3(0f, 0f, 4f), 180f);                              // from the top, looking back down
            Debug.Log("EXP2 stills done");
        }

        // EXP-3: six stills on the new relief: in the bowl, on the big hill's slope, and from its top down onto the lake
        public static void Exp3()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void At(string name, Vector2 to, float yaw, float pitch)
            {
                var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; // start 9 m short: 1.5 s of running ends on the spot (the gait and the snow settle)
                b.Put(new Vector3(to.x, 0f, to.y) - fwd * 9f); b.Yaw = yaw; b.Pitch = pitch;
                for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_exp3_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP3 {name}: at {f}, ground {W.Sample(f.x, f.z):0.0} m, slope {Mathf.Atan(W.Slope(f.x, f.z)) * Mathf.Rad2Deg:0} deg, {(new Vector2(f.x, f.z) - to).magnitude:0.0} m from the spot");
            }
            float pit = Knobs.Get("master_cam_pitch_deg", 12f), toLake = Radar.Bearing(new Vector3(W.Lake.x - W.HillTop.x, 0f, W.Lake.y - W.HillTop.y));
            var dl = (W.Lake - W.HillTop).normalized; var hill = W.Bumps[0]; var side = new Vector2(-dl.y, dl.x);
            At(null, W.Valley, 0f, pit); // warm the shaders
            At("valley_a", W.Valley, 40f, pit);                                      // the bottom of the bowl: the rim all round
            At("valley_b", W.Valley + new Vector2(0f, -hill.r * 0.25f), 200f, 4f);   // part way up its side, looking across it
            At("slope_a", W.HillTop + dl * hill.r * 0.5f, toLake + 180f, 0f);        // mid slope, facing up the hill
            At("slope_b", W.HillTop + dl * hill.r * 0.5f + side * 9f, toLake + 90f, pit); // mid slope, across the face
            At("top_a", W.View, toLake, 22f);                                        // the view point: down onto the lake
            At("top_b", W.HillTop, toLake, 14f);                                     // the very top
            float lo = float.MaxValue, hi = float.MinValue;
            for (int z = 0; z < W.N; z++) for (int x = 0; x < W.N; x++) { if (W.RidgeDist(x * W.Cell, z * W.Cell) < W.Half + 5f) continue; lo = Mathf.Min(lo, W.H[z, x]); hi = Mathf.Max(hi, W.H[z, x]); }
            Debug.Log($"EXP3 world: relief off the ridge {hi - lo:0.0} m ({lo:0.0} to {hi:0.0}); lake {W.LakeY:0.0} m; hill top {W.Sample(W.HillTop.x, W.HillTop.y):0.0} m, radius {hill.r:0} m; view point {W.Sample(W.View.x, W.View.y):0.0} m, {(W.View - W.Lake).magnitude - W.LakeR:0} m from the ice; bowl {W.Sample(W.Valley.x, W.Valley.y):0.0} m; bumps {W.Bumps.Count}; flake shader {(Resources.Load<Shader>("Explore/ExploreFlake") ? "found in Resources" : "MISSING")}");
        }

        // EXP-5: the walk out is a game. Numbers: seeds 1 to 5 (the route, what the start and the hill top can see, the whole trip by
        // the stand-in with and without warming up). Stills on the bench seed: the start looking out, each warm spot, the seam, the
        // worst-cold moment with the frost and the bars, the colossus from the top
        public static void Exp5Numbers()
        {
            Knobs.Reload(); Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z); float need = K("glow_seen");
            for (int seed = 1; seed <= 5; seed++)
            {
                var w = Make(seed); var fire = XZ(w.Fire); Vector3 eye = w.Fire + Vector3.up * 1.7f, top = new Vector3(w.HillTop.x, w.Sample(w.HillTop.x, w.HillTop.y) + 1.7f, w.HillTop.y);
                int fromStart = 0, fromTop = 0; string s = ""; Vector2 prev = fire; int i = 0;
                foreach (var l in w.Lands)
                {
                    float a = w.LightSeen(eye, l.light), b2 = w.LightSeen(top, l.light); if (a >= need) fromStart++; if (b2 >= need) fromTop++;
                    var from = l.warm ? prev : fire; float near = float.MaxValue; if (!l.warm) { foreach (var m in w.Lands) if (m.warm) near = Mathf.Min(near, (XZ(m.p) - XZ(l.p)).magnitude); near = Mathf.Min(near, (fire - XZ(l.p)).magnitude); }
                    s += $"\n   {i++} {(l.kind == LMast ? "mast" : l.kind == LRing ? "ring" : "wreck")}{(l.warm ? "" : " (LIES, cold)")}{(l.seam == 1 ? " +coal" : l.seam == 2 ? " +ore" : "")}: {(XZ(l.p) - fire).magnitude:0} m from the fire, {(l.warm ? $"leg {(XZ(l.p) - prev).magnitude:0} m" : $"nearest heat {near:0} m")}, light seen from the start {a:0.00}, from the hill top {b2:0.00}, walkable {w.Walkable(fire, XZ(l.p))}";
                    if (l.warm) prev = XZ(l.p);
                }
                var log = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c = ExploreTrip.Run(w, true, log); string t = "";
                foreach (var st in log) t += $"\n   {st.name}: t {st.t:0} s, walked {st.walked:0} m, warmth on arrival {st.share * 100f:0}%, on leaving {st.leftShare * 100f:0}%";
                var log2 = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c2 = ExploreTrip.Run(w, false, log2); string t2 = "";
                foreach (var st in log2) t2 += $"\n   {st.name}: t {st.t:0} s, walked {st.walked:0} m, warmth {st.share * 100f:0}%";
                Debug.Log($"EXP5 seed {seed}: {w.Lands.Count} far things (route tier {w.RouteTier}, dice go {w.RouteGo}); lights findable from the start {fromStart}, from the hill top {fromTop} (hill top {(w.HillTop - fire).magnitude:0} m from the fire){s}\n  TRIP with warming: deaths {c.Deaths}, sack {c.Coal} coal + {c.Ore} ore, full sack home at {c.FullAt:0} s, lowest warmth {c.MinShare * 100f:0}%{(c.FullAt < 0f ? " WHY " + ExploreTrip.Why : "")}{t}\n  TRIP straight to the ore and back, no warming: deaths {c2.Deaths}{(c2.Deaths > 0 ? $", fell {(XZ(c2.DiedAt) - fire).magnitude:0} m from the fire at {c2.Clock:0} s" : "")}, lowest warmth {c2.MinShare * 100f:0}%{t2}");
            }
        }
        // EXP-6: the route (uneven legs, where the coal is, the light that lies) and the stand-in's trips on seeds 1 to 5
        // EXP-7 numbers: per seed the route (legs, coal, the poor seam, the ice crossing, the lair), then each plan by the stand-in:
        // the best plan with health untouched, the best alive, feed every stop; and for the far ore: never feed on the way back,
        // never feed, a first-timer. Seeds from the environment variable EXP_SEEDS ("1,2"), else 1 to 5. One line each, "EXP7 s<seed>".
        // EXP-7: only the routes of seeds 1 to 5 (fast): legs, coal, the ice crossing
        public static void Exp7Routes()
        {
            Knobs.Reload(); Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            for (int seed = 1; seed <= 10; seed++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); var w = Make(seed); var chain = w.Lands.FindAll(l => l.warm); string s = ""; var prev = XZ(w.Fire);
                foreach (var l in chain) { s += $" {(XZ(l.p) - prev).magnitude:0}{(l.seam == 1 ? "C" : "")}"; prev = XZ(l.p); }
                Debug.Log($"EXP7 route s{seed} START: {w.StartNote}"); Debug.Log($"EXP7 route s{seed}: tier {w.RouteTier} go {w.RouteGo}, {sw.Elapsed.TotalSeconds:0.0} s to make, legs{s}, lake {(w.Lake - XZ(w.Fire)).magnitude:0} m from the fire, " + (w.IceA < 0 ? "NO ICE CROSSING" : $"ice crossing light {w.IceA + 1} to {w.IceA + 3}: {w.IceM:0} m, {w.Chord(XZ(chain[w.IceA].p), XZ(chain[w.IceA + 2].p)):0} m on ice, {w.IceShare * 100f:0}% of a meter, round {(XZ(chain[w.IceA + 1].p) - XZ(chain[w.IceA].p)).magnitude + (XZ(chain[w.IceA + 2].p) - XZ(chain[w.IceA + 1].p)).magnitude:0} m{(chain[w.IceA + 1].seam == 1 ? ", skips the COAL light" : "")}"));
                if (w.IceA < 0 && w.RouteDiag != "") Debug.Log($"EXP7 route s{seed} failed goes:{w.RouteDiag}");
            }
        }
        // EXP-8: the plans with the faster hunter, seeds from EXP_SEEDS (default 1 to 10): the route, then each plan feeding every stop,
        // and on the far route every one-brazier-skipped-on-the-way-home trip
        // EXP-8: what the hunter does when you mine at the fed ore light and then run for the light before it (a trace, every 2 s)
        public static void Exp8Trace()
        {
            Knobs.Reload(); int.TryParse(System.Environment.GetEnvironmentVariable("EXP_SEEDS"), out int seed); if (seed <= 0) seed = 2;
            var w = Make(seed); var chain = w.Lands.FindAll(l => l.warm); var ore = chain[chain.Count - 1]; var back = chain[chain.Count - 2]; int oi = w.Lands.FindIndex(x => x.p == ore.p);
            var c = new ExploreCold(); var pos = ore.seamAt; c.Tick(w, ref pos, 0.05f, false); c.Burn[oi] = 60f; c.RichMined = 3; float next = 0f;
            Debug.Log($"EXP8T s{seed}: ore seam {ExploreCold.Flat(ore.seamAt, ore.fireAt):0.0} m from its bowl, lair {ExploreCold.Flat(w.Lair, ore.fireAt):0.0} m from the bowl, next light {ExploreCold.Flat(back.fireAt, ore.fireAt):0} m off");
            for (float t = 0f; t < 70f; t += 0.05f)
            {
                var h = c.Hunter; if (t >= next) { next += t > 11f && t < 22f ? 0.5f : 2f; Debug.Log($"EXP8T t {t:0.0}: at {h.At.x:0.0},{h.At.z:0.0} you {pos.x:0.0},{pos.z:0.0} bowl {ore.fireAt.x:0.0},{ore.fireAt.z:0.0} hold {h.HoldT:0.0} held {h.Held} | hunter state {h.State} {ExploreCold.Flat(h.At, pos):0.0} m from you, {ExploreCold.Flat(h.At, ore.fireAt):0.0} m from the ore bowl, speed {h.Speed:0.0}, edge {h.AtEdge}, strikes {h.Strikes}, flinches {h.Recoils}, lost {h.Lost}, hp {c.Hp:0}, you {ExploreCold.Flat(pos, ore.fireAt):0.0} m from the bowl"); }
                bool up = c.Tick(w, ref pos, 0.05f, false);
                if (up && t > 12f) { var d = back.fireAt - pos; d.y = 0f; d.Normalize(); pos = w.Walk(pos, d * K("run_v") * w.SpeedOn(pos, d) * 0.05f, K("walk_slope_deg"), K("walker_r_m")); }
            }
            Debug.Log("EXP8T done");
        }
        public static void Exp8Numbers()
        {
            Knobs.Reload(); Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            var env = System.Environment.GetEnvironmentVariable("EXP_SEEDS"); var seeds = new System.Collections.Generic.List<int>();
            if (!string.IsNullOrEmpty(env)) foreach (var t in env.Split(',')) { if (int.TryParse(t.Trim(), out int v)) seeds.Add(v); }
            if (seeds.Count == 0) for (int s = 1; s <= 10; s++) seeds.Add(s);
            string R(ExploreCold c) => $"deaths {c.Deaths}, ore {c.HomeOre}, fed {c.Feeds}, {c.Clock:0} s, low {c.MinShare * 100f:0}%, hp {c.Hp:0}, strikes {c.Hunter.Strikes}, flinches {c.Hunter.Recoils}, lost {c.Hunter.Lost}, woke {c.Hunter.Wakes}";
            foreach (int seed in seeds)
            {
                var w = Make(seed); var fire = XZ(w.Fire); var chain = w.Lands.FindAll(l => l.warm); string P = "EXP8 s" + seed + " "; string legs = ""; var prev = fire;
                foreach (var l in chain) { legs += $" {(XZ(l.p) - prev).magnitude:0}{(l.seam == 1 ? "C" : "")}"; prev = XZ(l.p); }
                Debug.Log($"{P}ROUTE tier {w.RouteTier} go {w.RouteGo}, legs{legs}, lake {(w.Lake - fire).magnitude:0} m from the fire, poor seam {(w.HasPoor ? "yes" : "NO")}, " + (w.IceA < 0 ? "NO ICE CROSSING" : $"ice light {w.IceA + 1} to {w.IceA + 3}: {w.IceM:0} m, {w.Chord(XZ(chain[w.IceA].p), XZ(chain[w.IceA + 2].p)):0} m on ice, {w.IceShare * 100f:0}% of a meter"));
                for (int plan = 0; plan <= 4; plan++)
                {
                    string tag = "[" + ExploreTrip.PlanName[plan] + "] "; var vis = ExploreTrip.Visits(w, plan, out int outN); if (vis.Count == 0) { Debug.Log($"{P}{tag}not in this world"); continue; }
                    Debug.Log($"{P}{tag}FEED EVERY STOP: {R(ExploreTrip.Run(w, true, null, 1500f, -1, false, false, plan))}");
                    if (plan != 0) continue;
                    int all = (1 << vis.Count) - 1; string skips = "";
                    for (int j = outN; j < vis.Count; j++) { var c = ExploreTrip.Run(w, true, null, 1500f, all & ~(1 << j)); skips += $" [{vis[j].name}: {(c.Deaths > 0 ? "DEAD" : "hp " + c.Hp.ToString("0"))}, strikes {c.Hunter.Strikes}]"; }
                    Debug.Log($"{P}{tag}ONE BRAZIER SKIPPED ON THE WAY HOME:{skips}");
                    Debug.Log($"{P}{tag}FEED OUT, NEVER BACK: {R(ExploreTrip.Run(w, true, null, 1500f, (1 << outN) - 1))}");
                    Knobs.Set("explore_hunter_on", 0f); Debug.Log($"{P}{tag}FEED EVERY STOP, hunter off: {R(ExploreTrip.Run(w, true, null, 1500f, -1))}"); Knobs.Reload();
                }
            }
            Debug.Log("EXP8 numbers done");
        }
        public static void Exp7Numbers()
        {
            Knobs.Reload(); Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            var env = System.Environment.GetEnvironmentVariable("EXP_SEEDS"); var seeds = new System.Collections.Generic.List<int>();
            if (!string.IsNullOrEmpty(env)) foreach (var t in env.Split(',')) { if (int.TryParse(t.Trim(), out int v)) seeds.Add(v); }
            if (seeds.Count == 0) seeds.AddRange(new[] { 1, 2, 3, 4, 5 });
            foreach (int seed in seeds)
            {
                var w = Make(seed); var fire = XZ(w.Fire); var chain = w.Lands.FindAll(l => l.warm); string P = "EXP7 s" + seed + " ";
                Debug.Log($"{P}ROUTE tier {w.RouteTier}, dice go {w.RouteGo}; lake {(w.Lake - fire).magnitude:0} m from the fire; poor seam {(w.HasPoor ? "at light 2" : "NONE")}; lair {ExploreCold.Flat(w.Lair, chain[chain.Count - 1].seamAt):0} m beyond the ore");
                Vector2 prev = fire; int i = 0;
                foreach (var l in chain) { i++; Debug.Log($"{P}light {i}{(l.seam == 1 ? " COAL" : l.seam == 2 ? " RICH ORE" : "")}{(i == 2 && w.HasPoor ? " +poor ore" : "")}: leg {(XZ(l.p) - prev).magnitude:0} m (ice under it {w.Chord(prev, XZ(l.p)):0} m), {(XZ(l.p) - fire).magnitude:0} m from the fire"); prev = XZ(l.p); }
                if (w.IceA >= 0) { Vector2 a = XZ(chain[w.IceA].p), b = XZ(chain[w.IceA + 1].p), c = XZ(chain[w.IceA + 2].p); Debug.Log($"{P}ICE CROSSING light {w.IceA + 1} to light {w.IceA + 3}, skipping light {w.IceA + 2}{(chain[w.IceA + 1].seam == 1 ? " (THE COAL LIGHT)" : "")}: {w.IceM:0} m straight with {w.Chord(a, c):0} m on the ice, costs {w.IceShare * 100f:0}% of a meter; round by the light {(b - a).magnitude + (c - b).magnitude:0} m"); }
                else Debug.Log($"{P}ICE CROSSING: none in this world");
                string R(ExploreCold c) => c == null ? "NONE GETS HOME" : $"deaths {c.Deaths}, ore home {c.HomeOre}, coal fed {c.Feeds}, time {c.Clock:0} s, worst warmth {c.MinShare * 100f:0}%, health left {c.Hp:0}, hunter woke {c.Hunter.Wakes}, came within {(c.Hunter.Wakes > 0 ? c.Hunter.Nearest.ToString("0") + " m" : "-")}, strikes {c.Hunter.Strikes}";
                void Steps(string tag, System.Collections.Generic.List<ExploreTrip.Stop> log) { foreach (var st in log) Debug.Log($"{P}{tag}   {st.name}{(st.fed ? " FED" : "")}: t {st.t:0} s, walked {st.walked:0} m, warmth in {st.share * 100f:0}%, out {st.leftShare * 100f:0}%, sack {st.coal} coal {st.ore} ore"); }
                for (int plan = 0; plan <= 3; plan++)
                {
                    string tag = "[" + ExploreTrip.PlanName[plan] + "] "; var vis = ExploreTrip.Visits(w, plan, out int outN); if (vis.Count == 0) { Debug.Log($"{P}{tag}not in this world"); continue; }
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var ls = new System.Collections.Generic.List<ExploreTrip.Stop>(); var safe = ExploreTrip.Best(w, true, out int ms, ls, out int ts, plan);
                    Debug.Log($"{P}{tag}BEST, health untouched (feed mask {System.Convert.ToString(ms, 2)}, {ts} tried, {sw.Elapsed.TotalSeconds:0} s): {R(safe)}"); if (safe != null && plan != 4) Steps(tag, ls);
                    if (safe == null) { var la = new System.Collections.Generic.List<ExploreTrip.Stop>(); var alive = ExploreTrip.Best(w, false, out int ma, la, out int ta, plan); Debug.Log($"{P}{tag}BEST ALIVE (feed mask {System.Convert.ToString(ma, 2)}, {ta} tried): {R(alive)}"); if (alive != null) Steps(tag, la); }
                    var lf = new System.Collections.Generic.List<ExploreTrip.Stop>(); var all = ExploreTrip.Run(w, true, lf, 1500f, -1, false, false, plan); Debug.Log($"{P}{tag}FEED EVERY STOP: {R(all)}"); if (plan == 0) Steps(tag, lf);
                    int outAll = (1 << outN) - 1; Debug.Log($"{P}{tag}FEED ON THE WAY OUT, NEVER ON THE WAY BACK: {R(ExploreTrip.Run(w, true, null, 1500f, outAll, false, false, plan))}");
                    if (plan == 0)
                    {
                        Debug.Log($"{P}{tag}NEVER FEED: {R(ExploreTrip.Run(w, true, null, 1500f, 0))}");
                        Debug.Log($"{P}{tag}FIRST-TIMER (feeds while it has coal, mines no coal): {R(ExploreTrip.Run(w, true, null, 1500f, -1, true))}");
                        Knobs.Set("explore_hunter_on", 0f); Debug.Log($"{P}{tag}FEED EVERY STOP, hunter knob off: {R(ExploreTrip.Run(w, true, null, 1500f, -1))}");
                        Debug.Log($"{P}{tag}FEED ON THE WAY OUT ONLY, hunter knob off: {R(ExploreTrip.Run(w, true, null, 1500f, outAll))}");
                        Knobs.Set("explore_pilot_cap", 1f); Debug.Log($"{P}{tag}FEED ON THE WAY OUT ONLY, a pilot that warms you fully (cap 1), hunter OFF: {R(ExploreTrip.Run(w, true, null, 1500f, outAll))}");
                        Knobs.Set("explore_hunter_on", 1f); Debug.Log($"{P}{tag}FEED ON THE WAY OUT ONLY, a pilot that warms you fully (cap 1), hunter ON: {R(ExploreTrip.Run(w, true, null, 1500f, outAll))}");
                        Knobs.Set("explore_hunter_on", 0f); Knobs.Set("explore_pilot_cap", 0.4f);
                        Knobs.Set("explore_hunter_on", 1f); Knobs.Set("explore_pilot_cap", 0.6f); var b6 = ExploreTrip.Best(w, true, out int m6, null, out _); Debug.Log($"{P}{tag}BEST with the EXP-6 pilot (cap 0.6), hunter ON (feed mask {System.Convert.ToString(m6, 2)}): {R(b6)}");
                        Knobs.Set("explore_hunter_on", 0f); var b7 = ExploreTrip.Best(w, true, out int m7, null, out _); Debug.Log($"{P}{tag}BEST with the EXP-6 pilot (cap 0.6), hunter OFF (feed mask {System.Convert.ToString(m7, 2)}): {R(b7)}"); Knobs.Set("explore_pilot_cap", 0.4f);
                        Knobs.Set("explore_slope_on", 0f); Debug.Log($"{P}{tag}FEED EVERY STOP, hunter off and slopes off (the EXP-6 trip): {R(ExploreTrip.Run(w, true, null, 1500f, -1))}"); Knobs.Reload();
                    }
                }
            }
            Debug.Log("EXP7 numbers done");
        }
        public static void Exp6Numbers()
        {
            Knobs.Reload(); Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z); float need = K("glow_seen");
            for (int seed = 1; seed <= 5; seed++)
            {
                var sw0 = System.Diagnostics.Stopwatch.StartNew(); var w = Make(seed); var fire = XZ(w.Fire); Vector3 eye = w.Fire + Vector3.up * 1.7f, prevEye = eye;

                string s = ""; Vector2 prev = fire; int i = 0; float firstSeen = 0f, bestSeen = 0f; var chain = w.Lands.FindAll(l => l.warm);
                foreach (var l in w.Lands)
                {
                    float a = w.LightSeen(eye, l.light); if (l.warm) { if (i == 0) firstSeen = a; bestSeen = Mathf.Max(bestSeen, a); }
                    if (l.warm) { s += $"\n   light {++i} {(l.kind == LMast ? "mast" : l.kind == LRing ? "ring" : "wreck")}{(l.seam == 1 ? " +COAL" : l.seam == 2 ? " +ORE" : "")}: leg {(XZ(l.p) - prev).magnitude:0} m, {(XZ(l.p) - fire).magnitude:0} m from the fire, its light seen {w.LightSeen(prevEye, l.light):0.00} from the stop before, {a:0.00} from the start"; prev = XZ(l.p); prevEye = l.p + Vector3.up * 1.7f; }
                    else
                    {
                        int off = -1; float od = float.MaxValue; for (int k = 0; k < chain.Count; k++) { float dd = (XZ(chain[k].p) - XZ(l.p)).magnitude; if (dd < od) { od = dd; off = k; } }
                        s += $"\n   THE LIE (mast, cold): {od:0} m off light {off + 1}, {(XZ(l.p) - fire).magnitude:0} m from the fire, seen {w.LightSeen(chain[off].p + Vector3.up * 1.7f, l.light):0.00} from light {off + 1}, {a:0.00} from the start (first true light {firstSeen:0.00})";
                    }
                }
                string T(System.Collections.Generic.List<ExploreTrip.Stop> log) { string t = ""; foreach (var st in log) t += $"\n     {st.name}{(st.fed ? " FED" : "")}: t {st.t:0} s, walked {st.walked:0} m, warmth on arrival {st.share * 100f:0}%, on leaving {st.leftShare * 100f:0}%, sack {st.coal} coal {st.ore} ore"; return t; }
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var lb = new System.Collections.Generic.List<ExploreTrip.Stop>(); var best = ExploreTrip.Best(w, true, out int mask, lb, out int tried);
                var lg = new System.Collections.Generic.List<ExploreTrip.Stop>(); var gam = ExploreTrip.Best(w, false, out int gmask, lg, out int gtried);
                var l0 = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c0 = ExploreTrip.Run(w, true, l0, 1500f, 0);
                var l1 = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c1 = ExploreTrip.Run(w, true, l1, 1500f, -1, true);
                var l2 = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c2 = ExploreTrip.Run(w, true, l2, 1500f, -1);
                var l3 = new System.Collections.Generic.List<ExploreTrip.Stop>(); var c3 = ExploreTrip.Run(w, false, l3);
                string R(ExploreCold c) => c == null ? "none gets home" : $"deaths {c.Deaths}, ore home {c.HomeOre}, coal fed {c.Feeds}, time {c.Clock:0} s, worst warmth {c.MinShare * 100f:0}%, health left {c.Hp:0}";
                Debug.Log($"EXP6 seed {seed}: {w.Lands.Count} far things (route tier {w.RouteTier}, dice go {w.RouteGo}){s}\n  BEST SAFE PLAN (health never touched; feed mask {System.Convert.ToString(mask, 2)}, plan {tried} tried, {sw.Elapsed.TotalSeconds:0.0} s to search both): {R(best)}{T(lb)}\n  BEST GAMBLE (spends health; feed mask {System.Convert.ToString(gmask, 2)}, plan {gtried} tried): {R(gam)}{T(lg)}\n  FEED EVERY STOP: {R(c2)}{T(l2)}\n  NEVER FEED: {R(c0)}{T(l0)}\n  FIRST-TIMER (feeds while it has coal, mines no coal): {R(c1)}{T(l1)}\n  STRAIGHT to the ore, no stops: {R(c3)}{T(l3)}");
            }
        }
        // EXP-7 stills (seed 1): the new flame and smoke, the hunter asleep, at the edge of a fed light and behind you in the fog,
        // the ice shortcut, the poor seam, the dropped sack's glow.
        // EXP-8 stills: the hunter tipping back from the hand lamp, a fed brazier against a pilot from 250 m, the hunter on the ice,
        // its eye in its head, the poor seam's rust glow. One world (seed 1), no HUD tricks: the bench camera as the player has it.
        public static void Exp8()
        {
            Knobs.Reload(); EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name)
            {
                b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                if (name != null)
                {
                    GL.PushMatrix(); GL.LoadPixelMatrix(0, Wd, Ht, 0);
                    b.DrawCold((r, c) => Graphics.DrawTexture(r, Texture2D.whiteTexture, new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f), Wd, Ht);
                    GL.PopMatrix();
                }
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name == null) return; System.IO.File.WriteAllBytes("../reports/playtest/2026-12-10_exp8_" + name + ".png", tex.EncodeToPNG());
                var h = b.Cold.Hunter; Debug.Log($"EXP8 still {name}: you at {b.Walker.position}, hunter {ExploreCold.Flat(h.At, b.Walker.position):0.0} m off, recoil {h.RecoilT:0.00}, health {b.Cold.Hp:0}");
            }
            Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            float Bear(Vector2 from, Vector2 to) => Radar.Bearing(new Vector3(to.x - from.x, 0f, to.y - from.y));
            void Still(int n = 3) { for (int i = 0; i < n; i++) b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false); }
            void At(Vector2 at, Vector2 look, float pitch, bool fresh = true)
            {
                float yaw = Bear(at, look); b.Put(new Vector3(at.x, 0f, at.y)); b.Yaw = yaw; b.Pitch = pitch; b.T = 20f; if (fresh) b.Cold = new ExploreCold(); Still(4);
            }
            void Feed(Land l, bool on) { Still(1); int i = W.Lands.FindIndex(x => x.p == l.p); b.Cold.Burn[i] = on ? K("brazier_burn_s") : 0f; Still(2); }
            void Hunt(Vector2 at, float yawTo) { var h = b.Cold.Hunter; h.Placed = true; h.State = 1; h.At = new Vector3(at.x, W.Sample(at.x, at.y), at.y); h.Yaw = yawTo; b.Cold.RichMined = 99; }
            var fire = XZ(W.Fire); var chain = W.Lands.FindAll(l => l.warm); var ore = chain[chain.Count - 1]; var before = chain[chain.Count - 2];
            At(fire, fire + Vector2.up, 2f); Shot(null);
            // 1, 2: on the open leg home, looking back: the hunter coming at 9 m, then tipping back from the lamp at 5 m
            {
                Vector2 a = XZ(ore.fireAt), c = XZ(before.fireAt), d = (c - a).normalized, me = Vector2.Lerp(a, c, 0.5f);
                At(me, me - d * 10f, 6f); Hunt(me - d * 9f, Bear(me - d * 9f, me)); b.Cold.Hunter.HoldT = 9f; Still(3); Shot("01_hunter_coming_9m_behind");
                At(me, me - d * 10f, 6f); Hunt(me - d * 5f, Bear(me - d * 5f, me)); b.Cold.Hunter.HoldT = 9f; b.Cold.Hunter.RecoilT = K("hunter_recoil_s"); Still(3); b.Cold.Hunter.RecoilT = K("hunter_recoil_s"); Still(1);
                Shot("02_hunter_recoils_from_the_lamp_5m");
                // 3: its eye, close and from the side: is it in the head?
                var side = new Vector2(-d.y, d.x); At(me - d * 5f + side * 5f, me - d * 5f, 4f); Hunt(me - d * 5f, Bear(me - d * 5f, me)); b.Cold.Hunter.HoldT = 9f; Still(3); Shot("03_hunter_eye_from_the_side_5m");
            }
            // 4, 5: 250 m from a brazier: pilot only, then fed. Same spot, same look.
            {
                Vector2 c = XZ(before.fireAt), a = XZ(ore.fireAt), from = c + (c - a).normalized * 250f; int tries = 0;
                while (tries < 72 && (from.x < 20f || from.y < 20f || from.x > W.Size - 20f || from.y > W.Size - 20f || !W.Free(from.x, from.y, 1f) || W.Sample(from.x, from.y) < W.Sample(c.x, c.y) - 12f))
                { tries++; float an = tries * 5f * Mathf.Deg2Rad; from = c + new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * 250f; }
                float fogEnd = RenderSettings.fogEndDistance;
                At(from, c, 3f); Feed(before, false); Shot("04_pilot_from_250m"); At(from, c, 3f); Feed(before, true); Shot("05_fed_from_250m");
                var mid = c + (from - c).normalized * 120f; At(mid, c, 3f); Feed(before, false); Shot("06_pilot_from_120m"); At(mid, c, 3f); Feed(before, true); Shot("07_fed_from_120m");
                Debug.Log($"EXP8 far look: from {from}, tries {tries}, fog end {fogEnd:0} m");
            }
            // 8: the hunter on the ice, you ahead of it on the crossing
            if (W.IceA >= 0 && W.IceA + 2 < chain.Count)
            {
                Vector2 a = XZ(chain[W.IceA + 2].fireAt), c = XZ(chain[W.IceA].fireAt), me = Vector2.Lerp(a, c, 0.5f); for (float k = 0.2f; k < 0.8f; k += 0.05f) { var q = Vector2.Lerp(a, c, k); if (W.OnIce(new Vector3(q.x, 0f, q.y))) { me = q; if (k > 0.45f) break; } }
                var d = (c - a).normalized; At(me, me - d * 10f, 7f); Hunt(me - d * 8f, Bear(me - d * 8f, me)); b.Cold.Hunter.HoldT = 9f; Still(3);
                Shot("08_hunter_on_the_ice_8m_behind"); Debug.Log($"EXP8 ice: you on ice {W.OnIce(b.Walker.position)}, hunter on ice {W.OnIce(b.Cold.Hunter.At)}");
            }
            else Debug.Log("EXP8 ice: no ice route on this seed");
            // 9: the poor seam's rust glow from 25 m
            { var p = XZ(W.PoorAt); var from = p + (fire - p).normalized * 25f; At(from, p, 5f); Shot("09_poor_seam_rust_glow_25m"); }
            Debug.Log("EXP8 stills done");
        }

        public static void Exp7()
        {
            Knobs.Reload(); EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name, bool hud = true)
            {
                b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                if (hud)
                {
                    GL.PushMatrix(); GL.LoadPixelMatrix(0, Wd, Ht, 0);
                    if (b.FrostK > 0.002f) { var c = GrandEngine.Feel.Feel.FrostTint; Graphics.DrawTexture(GrandEngine.Feel.Feel.FrostRect(Wd, Ht, b.FrostK), GrandEngine.Feel.Feel.EdgeTex(true), new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f); }
                    b.DrawCold((r, c) => Graphics.DrawTexture(r, Texture2D.whiteTexture, new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f), Wd, Ht);
                    GL.PopMatrix();
                }
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name == null) return; System.IO.File.WriteAllBytes("../reports/playtest/2026-12-10_exp7_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP7 still {name}: at {f}, warmth {b.Cold.Share * 100f:0}%, health {b.Cold.Hp:0}, frost {b.Cold.Frost:0.00}, sack {b.Cold.Coal} coal {b.Cold.Ore} ore");
            }
            Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            float Bear(Vector2 from, Vector2 to) => Radar.Bearing(new Vector3(to.x - from.x, 0f, to.y - from.y));
            void Still(int n = 3) { for (int i = 0; i < n; i++) b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false); }
            // the walker at `at`, the camera behind it looking at `look`
            void At(Vector2 at, Vector2 look, float pitch, bool fresh = true)
            {
                float yaw = Bear(at, look); b.Put(new Vector3(at.x, 0f, at.y)); b.Yaw = yaw; b.Pitch = pitch; b.T = 20f; if (fresh) b.Cold = new ExploreCold(); Still(4);
            }
            void Feed(Land l, bool on) { Still(1); int i = W.Lands.FindIndex(x => x.p == l.p); b.Cold.Burn[i] = on ? K("brazier_burn_s") : 0f; Still(2); }
            void Steady(Land l) { if (l.kind != LMast) return; float per = K("lmast_blink_s"), t = (0.25f - (l.p.x * 0.37f) % 1f + 1f) * per; for (int i = 0; i < 80 && Thin(t) > 0.01f; i++) t += per; b.T = t; }
            void Hunt(Vector2 at) { var h = b.Cold.Hunter; h.Placed = true; h.State = 1; h.At = new Vector3(at.x, W.Sample(at.x, at.y), at.y); b.Cold.RichMined = 99; }
            var fire = XZ(W.Fire); var chain = W.Lands.FindAll(l => l.warm); var ore = chain[chain.Count - 1]; var before = chain[chain.Count - 2];
            At(fire, fire + Vector2.up, 2f); Shot(null, false);
            // 1, 2: the new flame and smoke, close, and the unfed pilot beside it for scale
            { var bw = XZ(ore.fireAt); var from = bw + (XZ(ore.fireAt) - XZ(ore.p)).normalized * 14f; At(from, bw, 12f); Shot("01_pilot_unfed"); Feed(ore, true); Shot("02_fed_flame_and_smoke_14m"); b.T += 0.4f; Still(1); Feed(ore, true); Shot("03_fed_flame_a_moment_later"); }
            // 4, 5: the smoke from a leg away, and from half way
            { Vector2 a = XZ(before.fireAt), c = XZ(ore.fireAt); At(a + (c - a).normalized * 9f, c, 6f); Feed(ore, true); Steady(ore); Shot($"04_smoke_from_{(c - a).magnitude - 9f:0}m"); var mid = Vector2.Lerp(a, c, 0.5f); At(mid, c, 8f); Feed(ore, true); Steady(ore); Shot($"05_smoke_from_{(c - mid).magnitude:0}m"); }
            // 6: the hunter asleep at its lair, seen from the ore seam
            { var s = XZ(ore.seamAt); At(s + (s - XZ(W.Lair)).normalized * 4f, XZ(W.Lair), 4f); Shot($"06_hunter_asleep_{ExploreCold.Flat(W.Lair, ore.seamAt):0}m_from_the_seam"); }
            // 7: the hunter at the edge of a fed light: it came for you and the fire stops it
            {
                var bw = XZ(ore.fireAt); var lair = XZ(W.Lair); var me = bw + (lair - bw).normalized * 7f; At(me, lair, 5f); Feed(ore, true); b.Cold.RichMined = 99;
                for (int i = 0; i < 900 && !b.Cold.Hunter.AtEdge; i++) Still(1); Still(20); Feed(ore, true);
                var h = b.Cold.Hunter; b.Yaw = Bear(XZ(b.Walker.position), XZ(h.At)); Still(2); Shot($"07_hunter_at_the_edge_of_the_fed_light_{ExploreCold.Flat(h.At, b.Walker.position):0}m");
                Debug.Log($"EXP7 the hunter woke, came {ExploreCold.Flat(W.Lair, h.At):0} m and stands {ExploreCold.Flat(h.At, ore.fireAt):0} m from the bowl (pool {K("brazier_fed_m"):0} m), at edge {h.AtEdge}, strikes {h.Strikes}, health {b.Cold.Hp:0}");
            }
            // 8, 9, 10: on the way back, the hunter behind you in the fog at 85, 60 and 30 m: the eye first, then the body
            {
                Vector2 a = XZ(ore.fireAt), c = XZ(before.fireAt); var me = Vector2.Lerp(a, c, 0.45f); var back = (a - c).normalized; int n = 8;
                foreach (float far in new[] { 85f, 60f, 30f })
                {
                    At(me, me + back * 50f, 3f); Hunt(me + back * far); Still(2); Hunt(me + back * far); b.Cold.Hunter.Yaw = Bear(a, c); Still(1);
                    Shot($"{n:00}_hunter_behind_{far:0}m"); n++;
                }
            }
            // 11, 12: the ice shortcut: from the light it starts at, looking across; and out on the ice
            if (W.IceA >= 0)
            {
                var A = chain[W.IceA]; var C = chain[W.IceA + 2]; Vector2 a = XZ(A.fireAt), c = XZ(C.p);
                At(a + (c - a).normalized * 9f, c, 5f); Feed(A, true); Steady(C); Shot($"11_ice_shortcut_{W.IceM:0}m_from_light_{W.IceA + 1}");
                var mid = new Vector2(W.Lake.x, W.Lake.y); var on = a + (c - a).normalized * Vector2.Dot(mid - a, (c - a).normalized); At(on, c, 4f); b.Cold.Warm = ExploreCold.Max * 0.35f; Still(30); Steady(C); Shot("12_on_the_ice");
                Debug.Log($"EXP7 ice: light {W.IceA + 3} seen {W.LightSeen(A.fireAt + Vector3.up * 1.7f, C.light):0.00} from light {W.IceA + 1}, {W.LightSeen(b.cam.transform.position, C.light):0.00} from the ice; on ice {W.OnIce(b.Walker.position)}");
            }
            // 13: the near poor ore seam beside the second light
            if (W.HasPoor) { var s = XZ(W.PoorAt); var away = (s - XZ(chain[1].p)).normalized; var from = s + away * 10f + new Vector2(-away.y, away.x) * 3f; At(from, s, 7f); Shot("13_poor_ore_seam_light_2"); }
            // 14, 15: the dropped sack's glow, 60 m and 30 m
            {
                var mid = Vector2.Lerp(XZ(chain[0].p), XZ(chain[1].p), 0.5f); At(mid, XZ(chain[1].p), 4f);
                b.Cold.Coal = 1; b.Cold.Ore = 6; b.Cold.Warm = 0f; b.Cold.Hp = 1f; for (int i = 0; i < 400 && b.Cold.Deaths == 0; i++) Still(1);
                var drop = XZ(b.Cold.DropAt); for (int i = 0; i < 300 && b.Cold.Down > 0f; i++) Still(1);
                int n = 14; foreach (float far in new[] { 60f, 30f })
                {
                    var at = drop + (XZ(chain[0].p) - drop).normalized * far; b.Put(new Vector3(at.x, 0f, at.y)); b.Yaw = Bear(at, drop); b.Pitch = 5f; b.T = K("sack_glow_pulse_s") * 20.25f; b.Cold.Warm = ExploreCold.Max * 0.3f; Still(1); b.T = K("sack_glow_pulse_s") * 20.25f; Shot($"{n}_dropped_sack_{far:0}m"); n++;
                }
            }
            Debug.Log("EXP7 stills done");
        }
        // EXP-6 stills (seed 1): a brazier unfed and fed, the fed column from a leg away, two lights to choose between, the dropped
        // sack's glow, the sack pips.
        public static void Exp6()
        {
            Knobs.Reload(); EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name, bool hud = true)
            {
                b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                if (hud)
                {
                    GL.PushMatrix(); GL.LoadPixelMatrix(0, Wd, Ht, 0);
                    if (b.FrostK > 0.002f) { var c = GrandEngine.Feel.Feel.FrostTint; Graphics.DrawTexture(GrandEngine.Feel.Feel.FrostRect(Wd, Ht, b.FrostK), GrandEngine.Feel.Feel.EdgeTex(true), new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f); }
                    b.DrawCold((r, c) => Graphics.DrawTexture(r, Texture2D.whiteTexture, new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f), Wd, Ht);
                    GL.PopMatrix();
                }
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name == null) return; System.IO.File.WriteAllBytes("../reports/playtest/2026-12-10_exp6_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP6 still {name}: at {f}, warmth {b.Cold.Share * 100f:0}%, health {b.Cold.Hp:0}, frost {b.Cold.Frost:0.00}, sack {b.Cold.Coal} coal {b.Cold.Ore} ore");
            }
            Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            float Bear(Vector2 from, Vector2 to) => Radar.Bearing(new Vector3(to.x - from.x, 0f, to.y - from.y));
            void Still(int n = 3) { for (int i = 0; i < n; i++) b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false); }
            // stand `back` metres short of `to` on the line from `from`, looking at `look`
            void Stand(Vector2 from, Vector2 to, float back, Vector2 look, float pitch, bool fresh = true)
            {
                var at = to + (from - to).normalized * back; float yaw = Bear(at, look); var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                b.Put(new Vector3(at.x, 0f, at.y) - fwd * 6f); b.Yaw = yaw; b.Pitch = pitch; b.T = 20f; if (fresh) b.Cold = new ExploreCold();
                for (int i = 0; i < 30; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
            }
            void Feed(Land l, bool on) { Still(1); int i = W.Lands.FindIndex(x => x.p == l.p); b.Cold.Burn[i] = on ? K("brazier_burn_s") : 0f; Still(2); }
            void Steady(Land l) { if (l.kind != LMast) return; float per = K("lmast_blink_s"), t = (0.25f - (l.p.x * 0.37f) % 1f + 1f) * per; for (int i = 0; i < 80 && Thin(t) > 0.01f; i++) t += per; b.T = t; }
            var fire = XZ(W.Fire); var chain = W.Lands.FindAll(l => l.warm); var liar = W.Lands.Find(l => !l.warm);
            Stand(fire, fire, 0f, fire + Vector2.up, 2f); Shot(null, false);
            // the shortest and the longest leg
            int sh = 1, lg = 1; float Leg(int i) => (XZ(chain[i].p) - XZ(chain[i - 1].p)).magnitude;
            for (int i = 1; i < chain.Count; i++) { if (Leg(i) < Leg(sh)) sh = i; if (Leg(i) > Leg(lg)) lg = i; }
            var sA = chain[sh - 1]; var sB = chain[sh];
            // 1, 2: one brazier, unfed then fed, same place
            var bw = XZ(sB.fireAt); var side = bw + (XZ(sB.fireAt) - XZ(sB.p)).normalized * 30f;
            Stand(side, bw, 13f, bw, 9f); Steady(sB); Shot("01_brazier_unfed_pilot");
            Feed(sB, true); Steady(sB); Shot("02_brazier_fed_same_place");
            // 3, 4: from the stop before, down the short leg: the far light alone, then with the fed column under it
            Stand(XZ(sB.p), XZ(sA.fireAt), 9f, XZ(sB.p), 4f); Feed(sB, false); Steady(sB); Shot($"03_short_leg_{Leg(sh):0}m_pilot_only");
            Feed(sB, true); Steady(sB); Shot($"04_short_leg_{Leg(sh):0}m_fed_column"); Debug.Log($"EXP6 short leg {Leg(sh):0} m: far light seen {W.LightSeen(b.cam.transform.position, sB.light):0.00}");
            // 5, 6: the same down the long leg
            var gA = chain[lg - 1]; var gB = chain[lg];
            Stand(XZ(gB.p), XZ(gA.fireAt), 9f, XZ(gB.p), 4f); Feed(gB, false); Steady(gB); Shot($"05_long_leg_{Leg(lg):0}m_pilot_only");
            Feed(gB, true); Steady(gB); Shot($"06_long_leg_{Leg(lg):0}m_fed_column"); Debug.Log($"EXP6 long leg {Leg(lg):0} m: far light seen {W.LightSeen(b.cam.transform.position, gB.light):0.00}");
            // 7: half way down the long leg, looking back: the fire you lit behind you
            { var mid = Vector2.Lerp(XZ(gA.p), XZ(gB.p), 0.5f); Stand(XZ(gA.p), mid, 0f, XZ(gA.fireAt), 4f); Feed(gA, true); Steady(gA); Shot($"07_looking_back_{(mid - XZ(gA.fireAt)).magnitude:0}m_fed_behind"); }
            // 8: two lights to choose between: at the link the lie hangs off, the true next light and the lie both in view
            if (liar.p != Vector3.zero)
            {
                int off = 0; for (int k = 0; k < chain.Count - 1; k++) if ((XZ(chain[k].p) - XZ(liar.p)).magnitude < (XZ(chain[off].p) - XZ(liar.p)).magnitude) off = k;
                Vector2 o = XZ(chain[off].fireAt), nx = XZ(chain[off + 1].p), lp = XZ(liar.p); var midDir = ((nx - o).normalized + (lp - o).normalized).normalized;
                Stand(o + midDir, o, 9f, o + midDir * 100f, 4f); Steady(liar); Shot("08_two_lights_one_lies");
                Debug.Log($"EXP6 the choice at light {off + 1}: the true next light {(nx - o).magnitude:0} m, seen {W.LightSeen(b.cam.transform.position, chain[off + 1].light):0.00}; the lie {(lp - o).magnitude:0} m, seen {W.LightSeen(b.cam.transform.position, liar.light):0.00}; {Vector2.Angle(nx - o, lp - o):0} deg apart");
            }
            // 9, 10: the dropped sack. Fall half way down a leg, wake at the fire, walk back toward it
            {
                var mid = Vector2.Lerp(XZ(chain[0].p), XZ(chain[1].p), 0.5f); Stand(XZ(chain[0].p), mid, 0f, XZ(chain[1].p), 4f);
                b.Cold.Coal = 1; b.Cold.Ore = 6; b.Cold.Warm = 0f; b.Cold.Hp = 1f; for (int i = 0; i < 400 && b.Cold.Deaths == 0; i++) Still(1);
                var drop = XZ(b.Cold.DropAt); for (int i = 0; i < 300 && b.Cold.Down > 0f; i++) Still(1);
                Debug.Log($"EXP6 fell at {b.Cold.DiedAt}, woke at {b.Walker.position} with {b.Cold.Coal} coal, the sack lies {(drop - XZ(b.Walker.position)).magnitude:0} m away");
                foreach (float far in new[] { 60f, 30f })
                {
                    var at = drop + (XZ(chain[0].p) - drop).normalized * far; float yaw = Bear(at, drop); var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                    b.Put(new Vector3(at.x, 0f, at.y) - fwd * 5f); b.Yaw = yaw; b.Pitch = 5f; b.T = 20f; b.Cold.Warm = ExploreCold.Max * 0.3f; Still(4); Shot($"{(far > 40f ? "09" : "10")}_dropped_sack_{far:0}m");
                }
            }
            // 11: the sack pips, the bars and the frost, near the end of the long leg
            {
                var a = XZ(gA.fireAt); var c = XZ(gB.p); Stand(c, a, -25f, c, 3f); b.Cold.Coal = 3; b.Cold.Ore = 7; b.Cold.Warm = ExploreCold.Max * 0.22f;
                for (int i = 0; i < 150; i++) { b.Yaw = Bear(XZ(b.Walker.position), c); b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false); }
                Steady(gB); Shot("11_sack_pips_bars_frost");
            }
            Debug.Log("EXP6 stills done");
        }
        public static void Exp5()
        {
            Exp5Numbers();
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name, bool hud = true)
            {
                b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                if (hud) // the frost and the two bars are drawn by OnGUI in play; here the same calls onto the still
                {
                    GL.PushMatrix(); GL.LoadPixelMatrix(0, Wd, Ht, 0);
                    if (b.FrostK > 0.002f) { var c = GrandEngine.Feel.Feel.FrostTint; Graphics.DrawTexture(GrandEngine.Feel.Feel.FrostRect(Wd, Ht, b.FrostK), GrandEngine.Feel.Feel.EdgeTex(true), new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f); }
                    b.DrawCold((r, c) => Graphics.DrawTexture(r, Texture2D.whiteTexture, new Rect(0, 0, 1, 1), 0, 0, 0, 0, c * 0.5f), Wd, Ht);
                    GL.PopMatrix();
                }
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-10_exp5_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP5 still {name}: at {f}, warmth {b.Cold.Share * 100f:0}%, health {b.Cold.Hp:0}, frost {b.Cold.Frost:0.00}, sack {b.Cold.Coal} coal {b.Cold.Ore} ore, far fog thin {Thin(b.T):0.00}");
            }
            Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            float Bear(Vector2 from, Vector2 to) => Radar.Bearing(new Vector3(to.x - from.x, 0f, to.y - from.y));
            void Go(Vector2 to, float yaw, float pitch, float t = 20f)
            {
                var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; b.Put(new Vector3(to.x, 0f, to.y) - fwd * 9f); b.Yaw = yaw; b.Pitch = pitch; b.T = t; // T 20: the far fog is closed
                b.Cold = new ExploreCold(); for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
            }
            Vector2 Off(Vector2 from, Vector2 to, float back) => to + (from - to).normalized * back; // a place `back` metres short of `to`, on the way from `from`
            void Steady(Land l) { if (l.kind != LMast) return; float per = K("lmast_blink_s"), t = (0.25f - (l.p.x * 0.37f) % 1f + 1f) * per; for (int i = 0; i < 80 && Thin(t) > 0.01f; i++) t += per; b.T = t; } // the mast's blink at its brightest, the far fog closed
            var fire = XZ(W.Fire); var chain = W.Lands.FindAll(l => l.warm); var liar = W.Lands.Find(l => !l.warm);
            Go(fire, 0f, 2f); Shot(null);
            if (chain.Count > 0) { var l0 = XZ(chain[0].p); Go(fire + (l0 - fire).normalized * 4f, Bear(fire, l0), 3f); Steady(chain[0]); Shot("01_start_out"); }
            Go(fire + new Vector2(-6f, -9f), Bear(fire + new Vector2(-6f, -9f), fire), 10f); Shot("02_start_fire");
            Vector2 prev = fire; int n = 0;
            foreach (var l in chain)
            {
                var p = XZ(l.p); var at = Off(prev, p, l.kind == LMast ? 60f : 48f); Go(at, Bear(at, p), l.kind == LMast ? -8f : -2f); Steady(l); Shot($"0{3 + n}_warm_spot_{n + 1}"); n++;
                if (l.seam != 0) { var sp = XZ(l.seamAt); var a2 = Off(p, sp, -1.5f); Go(a2, Bear(a2, sp), 16f); for (int i = 0; i < 150; i++) b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false, true); Shot(l.seam == 1 ? "06_seam_coal" : "07_seam_ore"); }
                prev = p;
            }
            if (liar.p != Vector3.zero) { var p = XZ(liar.p); float best = float.MaxValue; Vector2 from = fire; foreach (var m in chain) if ((XZ(m.p) - p).magnitude < best) { best = (XZ(m.p) - p).magnitude; from = XZ(m.p); } if ((fire - p).magnitude < best) from = fire; var at = Off(from, p, 60f); Go(at, Bear(at, p), -8f); Steady(liar); Shot("08_the_light_that_lies"); }
            if (chain.Count > 1) // the worst cold: the last of the longest leg, walked for real from the light before it
            {
                int worst = 1; for (int i = 1; i < chain.Count; i++) if ((XZ(chain[i].p) - XZ(chain[i - 1].p)).magnitude > (XZ(chain[worst].p) - XZ(chain[worst - 1].p)).magnitude) worst = i;
                Vector2 a = XZ(chain[worst - 1].p), c = XZ(chain[worst].p); float yaw = Bear(a, c);
                var a1 = a + (c - a).normalized * 11f; b.Put(new Vector3(a1.x, 0f, a1.y)); b.Yaw = yaw; b.Pitch = 3f; b.T = 20f; b.Cold = new ExploreCold(); for (int i = 0; i < 6; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
                Shot("09_leg_light_ahead"); Debug.Log($"EXP5 leg {worst}: {(c - a).magnitude:0} m; the light ahead seen {W.LightSeen(b.cam.transform.position, chain[worst].light):0.00}");
                for (int i = 0; i < 4000 && (XZ(b.Walker.position) - c).magnitude > K("spot_warm_m") + 14f; i++) { b.Yaw = Bear(XZ(b.Walker.position), c); b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false); }
                Steady(chain[worst]); Shot("10_worst_cold");
                for (int i = 0; i < 4000 && b.Cold.Deaths == 0; i++) b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false); // stand in the cold till you fall (not the light's circle): the sack and the wake
                Debug.Log($"EXP5 stood still short of the light: fell after {b.Cold.Clock:0} s in all, deaths {b.Cold.Deaths}");
            }
            var top = W.HillTop; float away = W.HillTop.y < W.RidgeZ(W.HillTop.x) ? 180f : 0f;
            Go(top, away + 60f, 2f); if (b.Col != null) { var f = b.Walker.position; var dir = Quaternion.Euler(0f, away + 60f, 0f) * Vector3.forward; b.Col.Place(f + dir * K("colossus_far_m"), away + 150f); float t0 = b.T; for (float t = 0f; t < 6f; t += 1f / 30f) b.Col.Tick(1f / 30f, f); b.T = t0; }
            Shot("11_colossus_top_closed"); int g0 = b.Groans;
            for (int i = 0; i < 4; i++) { b.T = K("colossus_show_s") * (0.1f + 0.1f * i); b.Tick(1f / 30f, Vector2.zero, Vector2.zero, false, false, false); }
            b.T = K("colossus_show_s") * 0.5f; Shot("12_colossus_top_open"); Debug.Log($"EXP5 the far sound played {b.Groans - g0} time(s) as the fog opened");
            float bl = chain.Count > 0 ? Bear(top, XZ(chain[0].p)) : 0f; Go(top, bl, 6f); if (chain.Count > 0) Steady(chain[0]); Shot("13_top_snow_and_lights");
            Go(top, Bear(top, W.Lake), 10f); Shot("14_top_lake_snow");
            Debug.Log("EXP5 stills done");
        }

        // EXP-4: a reason to climb, a reason to be afraid. Stills: the hill top three ways, a far light with no shape from the ground,
        // the colossus from the top and from the ground (fog closed, fog thinned), the horizon, the rock in beds
        public static void Exp4()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name)
            {
                b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_exp4_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP4 {name}: at {f}, camera {b.cam.transform.position.y:0.0} m up, ground fog end {b.FogEnd:0} m, far fog thin {Thin(b.T):0.00}" + (b.Col != null ? $", colossus {Vector3.Distance(new Vector3(b.Col.Pos.x, 0f, b.Col.Pos.z), new Vector3(f.x, 0f, f.z)):0} m off" : ""));
            }
            void Go(Vector2 to, float yaw, float pitch)
            {
                var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; b.Put(new Vector3(to.x, 0f, to.y) - fwd * 9f); b.Yaw = yaw; b.Pitch = pitch; b.T = 20f; // T 20: the far fog is closed
                for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
            }
            float Bear(Vector2 from, Vector2 to) => Radar.Bearing(new Vector3(to.x - from.x, 0f, to.y - from.y));
            Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
            void ColAt(float yaw, float secs) // the colossus stands off in the way the camera looks, then walks a while
            {
                if (b.Col == null) return; var f = b.Walker.position; var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                b.Col.Place(f + dir * K("colossus_far_m"), yaw + 90f); float t0 = b.T;
                for (float t = 0f; t < secs; t += 1f / 30f) b.Col.Tick(1f / 30f, f);
                b.T = t0;
            }
            var top = W.HillTop; float pit = 6f, away = W.HillTop.y < W.RidgeZ(W.HillTop.x) ? 180f : 0f;
            foreach (var l in W.Lands) Debug.Log($"EXP4 far thing kind {l.kind} at {l.p}: {(XZ(l.p) - top).magnitude:0} m from the hill top, bearing {Bear(top, XZ(l.p)):0}");
            Debug.Log($"EXP4 hill top {W.Sample(top.x, top.y):0.0} m; lake centre {(W.Lake - top).magnitude:0} m off; ridge {W.RidgeDist(top.x, top.y):0} m off; world edge {Mathf.Min(Mathf.Min(top.x, top.y), Mathf.Min(W.Size - top.x, W.Size - top.y)):0} m off");
            Go(top, 0f, pit); Shot(null); // warm the shaders
            Go(top, Bear(top, W.Lake), 10f); Shot("top_lake");
            Go(top, away + 180f, 2f); Shot("top_ridge");
            if (W.Lands.Count > 0) { Go(top, Bear(top, XZ(W.Lands[0].p)), pit); b.T = (0.25f - (W.Lands[0].p.x * 0.37f) % 1f + 1f) * K("lmast_blink_s"); Shot("top_far_a"); }
            if (W.Lands.Count > 1) { Go(top, Bear(top, XZ(W.Lands[1].p)), pit); Shot("top_far_b"); }
            Go(top, away + 60f, 2f); ColAt(away + 60f, 6f); Shot("top_colossus");
            b.T = K("colossus_show_s") * 0.5f; Shot("top_colossus_thin");
            Go(top, away - 50f, 0f); ColAt(away + 130f, 0f); Shot("horizon_top");
            // from the ground: a far light with no shape. Stand on low open ground about 430 m from the far mast, and 150 m from the wreck
            Vector2 Stand(Vector2 at, float d, float tall = 6f)
            {
                Vector2 best = at; float lo = float.MaxValue;
                for (int i = 0; i < 72; i++)
                {
                    var p = at + new Vector2(Mathf.Sin(i * 5f * Mathf.Deg2Rad), Mathf.Cos(i * 5f * Mathf.Deg2Rad)) * d;
                    if (p.x < 30f || p.y < 30f || p.x > W.Size - 30f || p.y > W.Size - 30f || !W.Open(p, 10f)) continue;
                    bool blocked = false; for (float u = 0.02f; u < 1f; u += 0.02f) { var q = Vector2.Lerp(p, at, u); blocked |= W.Sample(q.x, q.y) > Mathf.Lerp(W.Sample(p.x, p.y) + 1.8f, W.Sample(at.x, at.y) + tall, u); } // a clear line from the eye to its light
                    float y = W.Sample(p.x, p.y); if (!blocked && y < lo) { lo = y; best = p; }
                }
                return best;
            }
            var mast = W.Lands.Find(l => l.kind == LMast); var wreck = W.Lands.Find(l => l.kind == LWreck);
            var g1 = Stand(XZ(mast.p), 430f, K("lmast_h_m")); Go(g1, Bear(g1, XZ(mast.p)), 2f); ColAt(Bear(g1, XZ(mast.p)) + 180f, 0f); b.T = (0.25f - (mast.p.x * 0.37f) % 1f + 1f) * K("lmast_blink_s"); Shot("ground_light");
            var g2 = Stand(XZ(wreck.p), 150f); Go(g2, Bear(g2, XZ(wreck.p)), 2f); ColAt(Bear(g2, XZ(wreck.p)) + 180f, 0f); b.T = (0.25f - 0.3f + 1f) * K("wreck_blink_s"); Shot("ground_wreck_light");
            var g3 = Stand(XZ(wreck.p), 45f); Go(g3, Bear(g3, XZ(wreck.p)), 4f); Shot("wreck_near");
            var ring = W.Lands.Find(l => l.kind == LRing); var g4 = Stand(XZ(ring.p), 60f); Go(g4, Bear(g4, XZ(ring.p)), -4f); Shot("ring_near");
            var g5 = Stand(XZ(mast.p), 70f, K("lmast_h_m")); Go(g5, Bear(g5, XZ(mast.p)), -14f); Shot("mast_near");
            var st = W.Spots.Find(s => s.kind == ExploreWorld.Start).p; var g6 = XZ(st) + new Vector2(10f, -30f);
            Go(g6, away, -2f); ColAt(away, 6f); Shot("ground_colossus_closed");
            b.T = K("colossus_show_s") * 0.5f; Shot("ground_colossus_thin");
            Go(g6, away + 90f, 0f); ColAt(away - 90f, 0f); Shot("horizon_ground");
            float px0 = W.PassX.Count > 0 ? W.PassX[0] : W.Size * 0.5f, rx = px0 + 120f, side = away == 180f ? -1f : 1f;
            Go(new Vector2(rx, W.RidgeZ(rx) + side * (W.Half + 28f)), away + 180f, -8f); Shot("rock_ridge");
            var dl = (W.Lake - W.HillTop).normalized; Go(W.HillTop + dl * W.Bumps[0].r * 0.5f, Bear(top, W.Lake) + 180f, 0f); Shot("rock_hill");
            // numbers: does the colossus keep off when the walker runs straight at it for two minutes?
            Go(g6, away, 0f); ColAt(away, 0f); float least = float.MaxValue;
            for (int i = 0; i < 3600; i++)
            {
                var f = b.Walker.position; var to = b.Col.Pos - f; to.y = 0f; b.Yaw = Radar.Bearing(to);
                b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false); least = Mathf.Min(least, to.magnitude);
            }
            Debug.Log($"EXP4 colossus: the walker ran at it for 120 s; it was never closer than {least:0} m; it is {b.Col.H:0} m tall");
            Debug.Log("EXP4 stills done");
        }

        [MenuItem("Grand Engine/Explore/Build bench scene")]
        public static void BuildScene()
        {
            var sc = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            var b = new GameObject("Explore Bench").AddComponent<ExploreBench>();
            b.tall = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Scripts/Explore/ExploreTall.shader"); b.cam = Camera.main;
            EditorSceneManager.SaveScene(sc, ScenePath);
            Debug.Log("EXPLORE scene saved " + ScenePath);
        }

        // EXP-1b: the downhill clip. From the steepest walkable ground the walker runs straight down the slope at full speed;
        // the log says how far the feet ever were from the ground and how much the camera's height jumped in one frame.
        static void Downhill(ExploreBench b, System.Action<string, bool> shot, Texture2D tex)
        {
            var W = b.W; var s = Steepest(W); b.Put(s); b.Pitch = 12f; b.Yaw = Radar.Bearing(Down(W, s));
            var enc = new UnityEditor.Media.MediaEncoder(Stem + "downhill.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = (uint)tex.width, height = (uint)tex.height });
            float off = 0f, jump = 0f, run = 0f, lastCam = b.cam.transform.position.y, lastD = 0f;
            for (int i = 0; i < 300; i++)
            {
                var p = b.Walker.position; b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
                var q = b.Walker.position; run += (q - p).magnitude; off = Mathf.Max(off, Mathf.Abs(q.y - W.Sample(q.x, q.z)));
                float dy = b.cam.transform.position.y - lastCam; if (i > 1) jump = Mathf.Max(jump, Mathf.Abs(dy - lastD)); lastD = dy; lastCam = b.cam.transform.position.y;
                shot(null, false); enc.AddFrame(tex);
            }
            enc.Dispose();
            Debug.Log($"EXPLORE downhill: from {s} (slope {Mathf.Atan(W.Slope(s.x, s.z)) * Mathf.Rad2Deg:0} deg) ran {run:0} m in 10 s; feet off the ground at most {off * 100f:0.00} cm; the camera's climb or drop changed by at most {jump * 100f:0.0} cm from one frame to the next");
        }
        public static Vector3 Down(ExploreWorld W, Vector3 p) => new Vector3(W.Sample(p.x - 1f, p.z) - W.Sample(p.x + 1f, p.z), 0f, W.Sample(p.x, p.z - 1f) - W.Sample(p.x, p.z + 1f));
        public static Vector3 Steepest(ExploreWorld W) // the steepest walkable spot with walkable, lower ground 5, 10 and 20 m straight down from it
        {
            float max = Mathf.Tan(K("walk_slope_deg") * Mathf.Deg2Rad), best = 0f; Vector3 at = default;
            for (int z = 30; z < W.N - 30; z += 3) for (int x = 30; x < W.N - 30; x += 3)
            {
                var p = new Vector3(x * W.Cell, W.H[z, x], z * W.Cell); float sl = W.Slope(p.x, p.z); if (sl > max || sl <= best) continue;
                var d = Down(W, p).normalized; bool ok = true; float last = p.y;
                foreach (float m in new[] { 5f, 10f, 20f }) { var q = p + d * m; float y = W.Sample(q.x, q.z); ok &= y < last && W.Slope(q.x, q.z) <= max; last = y; }
                if (ok) { best = sl; at = p; }
            }
            return at;
        }

        [MenuItem("Grand Engine/Explore/Capture stills")]
        public static void Capture()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); float cold = b.BuildMs; b.Build();
            var W = b.W; int Wd = 1280, Ht = 720;
            Debug.Log($"EXPLORE seed {W.Seed}: world {b.GenMs:0} ms, world + scene {b.BuildMs:0} ms (first build {cold:0} ms); passes {W.PassX.Count}, trees {W.Trees.Count}, spots {W.Spots.Count}");
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name, bool radar)
            {
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); RenderTexture.active = null; b.cam.targetTexture = null;
                if (radar)
                {
                    var px = tex.GetPixels32();
                    b.DrawRadar((r, c) =>
                    {
                        for (int y = Mathf.Max(0, (int)r.yMin); y < Mathf.Min(Ht, (int)r.yMax); y++)
                            for (int x = Mathf.Max(0, (int)r.xMin); x < Mathf.Min(Wd, (int)r.xMax); x++)
                            { int i = (Ht - 1 - y) * Wd + x; px[i] = Color32.Lerp(px[i], c, c.a); }
                    }, Wd);
                    tex.SetPixels32(px);
                }
                tex.Apply(); if (name != null) System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG());
            }
            void Run(float s, Vector2 mv, bool tab, bool lv) { for (float t = 0f; t < s; t += 1f / 30f) b.Tick(1f / 30f, mv, Vector2.zero, tab, lv, false); }
            Vector3 Near(Vector3 at, float d) // an open spot d from at, the walker facing at
            {
                for (int i = 0; i < 36; i++)
                {
                    float a = i * 10f; var p = at + Quaternion.Euler(0f, a, 0f) * Vector3.back * d;
                    if (p.x > 5 && p.z > 5 && p.x < W.Size - 5 && p.z < W.Size - 5 && W.Open(new Vector2(p.x, p.z), 2f)) { b.Put(p); b.Yaw = a; return p; }
                }
                b.Put(at + Vector3.back * d); b.Yaw = 0f; return at;
            }
            // 1. a grove in the fog, from the ground, then its crowns from further off
            var grove = W.Trees[0]; int most = 0;
            foreach (var t in W.Trees) { int n = W.Trees.FindAll(u => (u.p - t.p).magnitude < K("grove_r_m")).Count; if (n > most) { most = n; grove = t; } }
            Near(grove.p, 70f); b.Pitch = -10f; Run(0.2f, Vector2.zero, false, false); Shot("grove_fog", false);
            Near(grove.p, 220f); b.Pitch = -6f; Run(0.2f, Vector2.zero, false, false); Shot("crowns_far", false);
            // 2. the ridge with a pass, from the south
            float px0 = W.PassX.Count > 0 ? W.PassX[0] : W.Size * 0.5f;
            b.Put(new Vector3(px0, 0f, W.RidgeZ(px0) - W.Half - 40f)); b.Yaw = 0f; b.Pitch = -4f; Run(0.2f, Vector2.zero, false, false); Shot("ridge_pass", false);
            // 3. the clip: walk to the nest with the radar held; raiders hear the sweeps and come; the last frame is the radar still
            var nest = W.Spots.Find(s => s.kind == ExploreWorld.Nest).p; Near(nest, 75f); b.Pitch = 2f;
            var enc = new UnityEditor.Media.MediaEncoder(Stem + "clip.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = (uint)Wd, height = (uint)Ht });
            var sim = new System.Diagnostics.Stopwatch(); var ren = new System.Diagnostics.Stopwatch(); int frames = 0; var from = b.Walker.transform.position;
            for (float t = 0f; t < 12f; t += 1f / 30f, frames++)
            {
                sim.Start(); b.Tick(1f / 30f, t < 9f ? Vector2.up : Vector2.zero, Vector2.zero, t > 1f, false, t < 0.04f); sim.Stop();
                ren.Start(); Shot(null, b.RadarOn); ren.Stop(); enc.AddFrame(tex);
            }
            enc.Dispose(); Shot("radar_nest", true);
            Debug.Log($"EXPLORE clip: walked {(b.Walker.transform.position - from).magnitude:0.0} m in 9 s (radar held, half speed); sim {sim.Elapsed.TotalMilliseconds / frames:0.000} ms a frame, render {ren.Elapsed.TotalMilliseconds / frames:0.00} ms a frame (batch); blips {b.Blips.Count}");
            Downhill(b, Shot, tex);
            // 4. a levelled pad on a slope near the start
            Vector3 pad = default; float bestS = 0f; // the steepest walkable spot on the ridge's lower south flank, away from the pass
            for (int i = 0; i < 400; i++)
            {
                float x = W.Size * (0.1f + 0.8f * (i % 40) / 40f), z = W.RidgeZ(x) - W.Half * (0.9f + 0.04f * (i / 40)); var p = new Vector3(x, 0f, z);
                if (Mathf.Abs(x - px0) < 80f || (new Vector2(x, z) - W.Lake).magnitude < W.LakeR + 40f) continue;
                float sl = new Vector2(W.Sample(x + 3f, z) - W.Sample(x - 3f, z), W.Sample(x, z + 3f) - W.Sample(x, z - 3f)).magnitude / 6f;
                if (sl > bestS && sl < 0.55f) { bestS = sl; pad = p; }
            }
            b.Put(pad); Run(2.5f, Vector2.zero, false, true);
            float dev = 0f; for (int z = 0; z < W.N; z++) for (int x = 0; x < W.N; x++) dev = Mathf.Max(dev, Mathf.Abs(W.H[z, x] - W.H0[z, x]));
            b.Put(pad + new Vector3(-6f, 0f, -12f)); b.Yaw = 25f; b.Pitch = 20f; Run(0.1f, Vector2.zero, false, false); Shot("level_pad", false);
            Debug.Log($"EXPLORE pad at {pad} (slope {Mathf.Atan(bestS) * Mathf.Rad2Deg:0} deg): largest ground move {dev:0.00} m");
            // 5. the whole square from above, no fog, with a marker on each thing to find
            b.Snow.gameObject.SetActive(false); RenderSettings.ambientLight = Color.white * 0.6f; // daylight for the map picture only
            RenderSettings.fog = false; Shader.SetGlobalVector("_ExpFog", new Vector4(1e5f, 1e6f, 1f, 0f));
            var top = new GameObject("Top").AddComponent<Camera>(); top.orthographic = true; top.orthographicSize = W.Size * 0.5f; top.farClipPlane = 2000f;
            top.transform.SetPositionAndRotation(new Vector3(W.Size * 0.5f, 500f, W.Size * 0.5f), Quaternion.Euler(90f, 0f, 0f));
            top.clearFlags = CameraClearFlags.SolidColor; top.backgroundColor = Color.black;
            foreach (var s in W.Spots)
            {
                var m = GameObject.CreatePrimitive(PrimitiveType.Sphere); m.transform.position = s.p; m.transform.localScale = Vector3.one * 16f;
                var mm = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.GetComponent<Renderer>().sharedMaterial = mm;
                mm.SetColor("_BaseColor", s.kind == ExploreWorld.Start ? Color.white : s.kind == ExploreWorld.Nest ? Color.red : s.kind == Metal ? Color.cyan : new Color(1f, 0.5f, 0f));
            }
            var rt2 = new RenderTexture(1024, 1024, 24); var tex2 = new Texture2D(1024, 1024, TextureFormat.RGBA32, false);
            top.targetTexture = rt2; top.Render(); RenderTexture.active = rt2; tex2.ReadPixels(new Rect(0, 0, 1024, 1024), 0, 0); tex2.Apply(); RenderTexture.active = null;
            System.IO.File.WriteAllBytes(Stem + "topdown.png", tex2.EncodeToPNG());
            // numbers: corner to corner, and how far a crown still shows
            float v = K("run_v"), pz = W.RidgeZ(px0), via = new Vector2(px0, pz).magnitude + (new Vector2(W.Size, W.Size) - new Vector2(px0, pz)).magnitude;
            Debug.Log($"EXPLORE corner to corner: straight {W.Size * 1.4142f / v:0} s, by the pass {via / v:0} s at {v} m/s; walkable {W.Walkable(Vector2.one * 2f, Vector2.one * (W.Size - 2f))}");
            IsoCamera.FogRange(Knobs.Get("fight_cam_back_m", 4f), Knobs.Get("fog_far_m", 110f), Knobs.Get("fog_start_frac", 0.1f), false, out var fs, out var fe);
            foreach (float h in new[] { K("tree_h_min"), K("tree_h_max") })
            {
                float mid = h * (1f - K("crown_share") * 0.5f), end = fe * (1f + mid / K("fog_tall_m"));
                Debug.Log($"EXPLORE fog {fs:0}-{fe:0} m on the ground; a {h:0} m tree's crown middle ({mid:0} m up) is 90% fogged at {fs + 0.9f * (end - fs):0} m, gone at {end:0} m");
            }
        }
    }
}
