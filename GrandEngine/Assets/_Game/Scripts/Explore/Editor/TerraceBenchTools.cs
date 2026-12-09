using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Explore
{
    // TERRAIN-1 (Coder 2): makes the terrace scene and checks it in Play in batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.Explore.TerraceBenchTools.MakeScene   (writes Scenes/Bench_Terrace.unity)
    //   -executeMethod GrandEngine.Explore.TerraceBenchTools.Run         (Play: walks, probes, stills). Every line logged starts TERRACE.
    [InitializeOnLoad]
    public static class TerraceBenchTools
    {
        public const string ScenePath = "Assets/_Game/Scenes/Bench_Terrace.unity";
        const string Flag = "terrace_run", Stem = "../reports/playtest/2026-12-10_terrain1_";
        static int frames, phase, errors; static string firstError = ""; static double t0; static float walkT, walkS, gap, sledGap; static int air; static Vector3 w0;

        public static void MakeScene()
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("TerraceBench").AddComponent<TerraceBench>();
            EditorSceneManager.SaveScene(s, ScenePath); Debug.Log("TERRACE scene written: " + ScenePath);
        }
        static TerraceBenchTools()
        {
            // ring1_terrain_bench 1: Play in the game scene opens the bench instead (editor only; the knob ships 0)
            EditorApplication.playModeStateChanged += st =>
            {
                if (st != PlayModeStateChange.EnteredPlayMode || Mathf.RoundToInt(Knobs.Get("ring1_terrain_bench", 0f)) != 1 /* TERRAIN-2: 2 = the valley */ || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Graybox") return;
                EditorSceneManager.LoadSceneInPlayMode(ScenePath, new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
            };
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Run()
        {
            EditorSceneManager.OpenScene(ScenePath);
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { SessionState.SetBool(Flag, false); Debug.Log("TERRACE errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); EditorApplication.Exit(code); }

        static TerraceBench B => TerraceBench.I;
        static Vector3 P => Engineer.I.transform.position;
        static void Put(Vector3 p, float yaw, float pitch)
        {
            var cc = Engineer.I.GetComponent<CharacterController>(); cc.enabled = false; p.y = B.Y(p.x, p.z) + 0.1f;
            Engineer.I.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f)); cc.enabled = true; Fight.Yaw = yaw; Fight.Pitch = pitch;
            foreach (var s in Sledge.All) s.pos = p - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * Sledge.TowM;
        }
        static void Shot(string name, Camera cam = null)
        {
            const int W = 1280, H = 720; cam ??= B.Cam;
            var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG()); Object.Destroy(tex);
            Debug.Log($"TERRACE still {name}: player {P:0.0}, cam {cam.transform.position:0.0}, fog {RenderSettings.fogStartDistance:0}..{RenderSettings.fogEndDistance:0}");
        }
        static string Sled() { if (Sledge.All.Count == 0) return "no sledge"; var s = Sledge.All[0].pos; return $"sledge at {s:0.0} (ground there {B.Y(s.x, s.z):0.0}, view {(Object.FindAnyObjectByType<SledgeView>() ? "yes" : "no")})"; }
        static void Walk(Vector3 from, float yaw, float secs, int next) { Put(from, yaw, 8f); w0 = P; In.FakeMove = Vector2.up; walkT = 0f; walkS = secs; gap = sledGap = 0f; air = 0; phase = next; frames = 0; }
        static bool Walking(string what)
        {
            var cc = Engineer.I.GetComponent<CharacterController>(); walkT += Time.deltaTime;
            if (frames > 5) { gap = Mathf.Max(gap, Mathf.Abs(P.y - B.Y(P.x, P.z))); if (!cc.isGrounded) air++; if (Sledge.All.Count > 0) { var s = Sledge.All[0].pos; sledGap = Mathf.Max(sledGap, B.Y(s.x, s.z) - s.y); } }
            if (walkT < walkS) return true;
            In.FakeMove = null; var d = P - w0; d.y = 0f;
            Debug.Log($"TERRACE walk {what}: {d.magnitude:0.0} m flat in {walkT:0.0} s, rose {P.y - w0.y:0.00} m, end {P:0.0} (ground {B.Y(P.x, P.z):0.00}), largest feet gap {gap:0.00}, frames in air {air}; {Sled()}; sledge deepest under the ground {sledGap:0.00} m");
            return false;
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("TERRACE FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (EditorApplication.timeSinceStartup - t0 > 500) { Debug.Log("TERRACE FAILED: timeout in phase " + phase); Done(1); return; }
                var b = B;
                if (phase == 0 && frames > 60)
                {
                    if (!b || !b.Ready || !Engineer.I || !IsoCamera.I) { Debug.Log("TERRACE FAILED: not ready"); Done(1); return; }
                    var cc = Engineer.I.GetComponent<CharacterController>();
                    Debug.Log($"TERRACE ready: ground on {Ground.On}, ring1 {Ring1.On}, campfire on {Campfire.On} lit {b.Fire.Lit}, player {P:0.00} grounded {cc.isGrounded}, cc slope limit {cc.slopeLimit:0} step {cc.stepOffset:0.00}; gentle {TerraceBench.Gentle} steep {TerraceBench.Steep}");
                    Walk(new Vector3(TerraceBench.Gentle.center.x, 0f, TerraceBench.Gentle.yMin - 4f), 0f, 12f, 1);
                }
                else if (phase == 1 && !Walking("up the gentle ramp (15 deg, 6 m)"))
                {
                    var s = Sledge.All[0].pos; var cam = b.Cam; cam.transform.position = new Vector3(P.x + 9f, P.y + 2.5f, P.z - 3f); cam.transform.LookAt((P + s) * 0.5f + Vector3.up * 0.5f);
                    Shot("01_sledge_on_gentle_ramp", cam);
                    Walk(new Vector3(TerraceBench.Steep.center.x, 0f, TerraceBench.Steep.yMin - 4f), 0f, 8f, 2);
                }
                else if (phase == 2 && !Walking("up the steep ramp (30 deg, 3 m)"))
                {
                    var s = Sledge.All[0].pos; var cam = b.Cam; cam.transform.position = new Vector3(P.x + 8f, P.y + 2f, P.z - 4f); cam.transform.LookAt((P + s) * 0.5f + Vector3.up * 0.5f);
                    Shot("02_sledge_on_steep_ramp", cam);
                    Walk(new Vector3(30f, 0f, 2f * TerraceBench.ShelfD - 6f), 0f, 4f, 3); // straight at the cliff from shelf 1 to 2
                }
                else if (phase == 3 && !Walking("into the cliff (shelf 1 to 2)"))
                {
                    Walk(new Vector3(20f, 0f, TerraceBench.ShelfD + 8f), 180f, 8f, 4); // off the edge of shelf 1, down to shelf 0
                }
                else if (phase == 4 && !Walking("off the shelf 1 edge"))
                {
                    Put(new Vector3(36f, 0f, 2f * TerraceBench.ShelfD + 1.5f), 200f, 22f); phase = 5; frames = 0; // top shelf edge, looking down
                }
                else if (phase == 5 && frames > 50) { Shot("03_top_shelf_edge_looking_down"); Put(new Vector3(24f, 0f, 2f * TerraceBench.ShelfD - 7f), 10f, -14f); phase = 6; frames = 0; }
                else if (phase == 6 && frames > 50) { Shot("04_below_looking_up_cliff_and_ledge"); Probes(); Put(new Vector3(52f, 0f, 2f * TerraceBench.ShelfD - 76f), 0f, -12f); phase = 7; frames = 0; }
                else if (phase == 7 && frames > 50) { Shot("05_line_from_shelf0"); Put(new Vector3(48f, 0f, 2f * TerraceBench.ShelfD + 16f), 175f, 14f); phase = 8; frames = 0; }
                else if (phase == 8 && frames > 50) { Shot("06_line_from_top"); Put(TerraceBench.Mid + new Vector3(-2f, 0f, -6f), 0f, 10f); phase = 9; frames = 0; walkT = 0f; }
                else if (phase == 9 && frames > 30)
                {
                    // feed the ramp belt and the drill by hand (sim sleep off: a hand feed does not wake a belt line), then look at what moved
                    Knobs.Set("sim_sleep", 0f);
                    var foot = Grid.At(b.RampFoot) as BeltTile; if (foot != null && frames % 8 == 0 && foot.CanTake(OreType.Coal, b.RampFoot + Vector2Int.down)) { foot.Take(OreType.Coal, b.RampFoot + Vector2Int.down); for (int z = b.RampFoot.y; z < b.RampTop.y; z++) Grid.At(new Vector2Int(b.RampFoot.x, z))?.Touch(); }
                    if (b.Drill.fuelN < 5) { b.Drill.fuelN = 20; b.Drill.Touch(); }
                    walkT += Time.deltaTime; if (walkT < 40f) return; // game seconds (frames run faster than 60 a second in batch)
                    Factory(foot);
                    Shot("07_factory_mid_shelf_third");
                    var cam = b.Cam; var g = TerraceBench.Gentle; cam.transform.position = new Vector3(g.xMax + 7f, 5f, g.center.y - 2f); cam.transform.LookAt(new Vector3(g.center.x, 2f, g.center.y));
                    Shot("08_belt_up_the_ramp", cam);
                    IsoCamera.SetMode(ViewMode.Build); phase = 10; frames = 0;
                }
                else if (phase == 10 && frames > 60)
                {
                    Shot("09_build_view_on_mid_shelf");
                    In.FakeMouseWorld = TerraceBench.Mid + new Vector3(3f, 0f, 3f); phase = 11; frames = 0;
                }
                else if (phase == 11 && frames > 20)
                {
                    var gh = typeof(Builder).GetField("ghost", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(Builder.I) as Transform;
                    In.GroundUnder(b.Cam, (Vector2)b.Cam.WorldToScreenPoint(TerraceBench.Mid), out var under);
                    Debug.Log($"TERRACE build view: ghost {(gh ? (gh.gameObject.activeSelf ? "shown at " + gh.position.ToString("0.00") : "hidden") : "none")} (mouse world {In.FakeMouseWorld:0.0}, ground there {TerraceBench.Mid.y:0.0}); In.GroundUnder of a ray at the mid shelf point {TerraceBench.Mid:0.0} lands at {under:0.0}");
                    Shot("10_build_view_ghost");
                    In.FakeClear(); IsoCamera.SetMode(ViewMode.Third);
                    Done(errors > 0 ? 2 : 0);
                }
            }
            catch (System.Exception ex) { Debug.Log("TERRACE FAILED: " + ex); Done(1); }
        }

        static void Probes()
        {
            var f = Grid.ToWorld(TerraceBench.FireTile); float r = Knobs.Get("ring1_campfire_warm_m", 4f);
            Debug.Log($"TERRACE heat: fire at {f:0.0}, lit {TerraceBench.I.Fire.Lit}, reach {r} m, heat points {Heat.Points.Count}: " + string.Join("; ", Heat.Points.Select(p => $"{p.name} {p.pos:0.0} r {p.r:0.0}")));
            foreach (var (n, p) in new[] { ("mid shelf, 2 m from the fire", f + new Vector3(2f, 0f, 0f)), ("shelf 0 under the cliff, 3.5 m flat from the fire, 4 m lower", new Vector3(f.x, 0f, TerraceBench.ShelfD - 0.5f)),
                ("same flat spot 100 m up in the air", new Vector3(f.x, 100f, TerraceBench.ShelfD - 0.5f)), ("mid shelf 5 m away (out of reach)", f + new Vector3(5f, 0f, 0f)) })
                Debug.Log($"TERRACE heat probe {n} {p:0.0}: warm {Heat.WarmAt(p)} hot {Heat.HotAt(p)}");
        }

        static void Factory(BeltTile foot)
        {
            var b = TerraceBench.I; var d = b.Drill; float gy = Ground.Y(Grid.ToWorld(d.origin));
            var dv = Object.FindObjectsByType<BurnerDrillView>(FindObjectsSortMode.None).FirstOrDefault();
            Debug.Log($"TERRACE drill: centre {d.Centre:0.0}, ground there {gy:0.0}, view {(dv ? dv.transform.position.ToString("0.00") : "none")}, fuel {d.fuelN}, cold-stopped {ColdRule.Stopped(d)}, out tile {d.OutTile} holds {Grid.At(d.OutTile)?.GetType().Name ?? "nothing"}, ore deposits {Deposit.All.Count}, state {d.RawState} (2 = no heat network, 3 = no fuel, 4 = nothing to mine), mining {(d.Mining != null ? "yes" : "no")}");
            Debug.Log($"TERRACE chest by the drill: {b.Box1.items.Count} items, ramp chest on shelf 1: {b.RampChest.items.Count} items");
            int onRamp = 0; float lo = 99f, hi = -99f; var hiP = new Vector3(0f, -9f, 0f);
            for (int z = b.RampFoot.y; z < b.RampTop.y; z++) if (Grid.At(new Vector2Int(b.RampFoot.x, z)) is BeltTile bt) foreach (var it in bt.items) { var p = bt.ItemPos(it.pos, it.lane); onRamp++; if (p.y > hiP.y) hiP = p; lo = Mathf.Min(lo, p.y - B.Y(p.x, p.z)); hi = Mathf.Max(hi, p.y - B.Y(p.x, p.z)); }
            var top = Grid.At(new Vector2Int(b.RampFoot.x, b.RampTop.y - 1)) as BeltTile; float topY = -1f; if (top != null) foreach (var it in top.items) topY = Mathf.Max(topY, top.ItemPos(it.pos, it.lane).y);
            int drillBelt = 0; for (int i = 0; i < 4; i++) if (Grid.At(d.origin + new Vector2Int(2 + i, 1)) is BeltTile db) drillBelt += db.items.Count;
            Debug.Log($"TERRACE ramp belt: {onRamp} items on it, item height over the ground {lo:0.00}..{hi:0.00} m (a flat tile is 0.28); top tile (shelf 1 edge) holds {(top != null ? top.items.Count : -1)}, highest item y {topY:0.00}; highest item anywhere on the ramp {hiP:0.00}; drill belt holds {drillBelt}; power now: ramp foot {foot?.PowerNow:0.00}, top {top?.PowerNow:0.00}, drill {d.PowerNow:0.00}; asleep foot {foot?.asleep}, drill {d.asleep}; Heat.On {Heat.On}; sim ticks {Sim.TickNo}, steps last frame {Sim.StepsLastFrame}, factory {(Object.FindAnyObjectByType<GrandEngine.Factory>() ? "yes" : "NO")}, grid buildings {Grid.all.Count}");
        }
    }
}
