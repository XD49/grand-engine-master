using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using GE.Survival.Swarm.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Vehicle.EditorTools
{
    // VEH-2: a running engine draws machines like a fire. The game's own swarm in its own playground, a real vehicle, a real wood fire. In a window (the swarm is drawn only in the real frame).
    //   Unity -projectPath . -executeMethod GE.Survival.Vehicle.EditorTools.EngineHeatGate.Run -logFile <log>
    // Two Plays in one Unity. It looks for bugs and writes numbers down; whether 40 m is the right distance is for the director.
    public static class EngineHeatGate
    {
        const string Out = "../reports/vehicle/veh2/";
        const string OnlyRaiders = " All 24 machines are raiders (the game's own mix: 8 of 24)";
        const int Many = 24;
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> fails = new List<string>();
        static int play, errors;
        static bool next, begun;
        static double t0;
        static string firstError;
        static SwarmRig rig;
        static SwarmLife life;
        static WoodFireRig fire;
        static VehicleBody car;
        static VehicleEngine engine;

        public static void Run()
        {
            log.Clear(); fails.Clear(); jobs.Clear();
            play = errors = 0; firstError = "";
            Directory.CreateDirectory(Out);
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            if (!off) Check(false, "domain reload is on: two Plays prove nothing");
            SwarmTools.Make();
            EditorSceneManager.OpenScene(SwarmTools.ScenePath);
            Application.logMessageReceived += OnLog;
            t0 = EditorApplication.timeSinceStartup;
            next = true;
            EditorApplication.update += Step;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            if (errors++ == 0) firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Check(false, "timeout"); Done(); return; }
            if (next)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                next = false;
                if (play == 2) { Done(); return; }
                play++;
                begun = false;
                Log($"---- Play {play}");
                EditorApplication.isPlaying = true;
                return;
            }
            if (!EditorApplication.isPlaying) return;
            if (!begun) { begun = true; jobs.Push(Whole()); }
            var cold = Object.FindAnyObjectByType<ColdBody>();
            if (cold) { cold.Hold = true; cold.Warmth = cold.Health = 100f; }
            try
            {
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
            }
            catch (System.Exception e) { Check(false, "exception " + e); jobs.Clear(); }
            if (jobs.Count > 0) return;
            EditorApplication.isPlaying = false;
            next = true;
        }
        static void Log(string s) { log.AppendLine(s); Debug.Log("HEAT " + s); }
        static void Check(bool ok, string s) { Log((ok ? "ok   " : "NOT  ") + s); if (!ok) fails.Add($"Play {play}: {s}"); }
        static void Done()
        {
            EditorApplication.update -= Step;
            Application.logMessageReceived -= OnLog;
            if (errors > 0) fails.Add($"{errors} errors in the log, the first: {firstError}");
            Log($"==== {(fails.Count == 0 ? "PASSED" : $"FAILED: {fails.Count}")}, {EditorApplication.timeSinceStartup - t0:0} s");
            foreach (var f in fails) log.AppendLine("  " + f);
            File.WriteAllText(Out + "heat_gate.txt", log.ToString());
            EditorApplication.Exit(fails.Count == 0 ? 0 : 1);
        }

        // ---------------- helpers ----------------
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static Vector3 G(float x, float z) => new Vector3(x, rig.Host.Ground.SurfaceHeight(x, z), z);
        static float FromHull(Vector3 p) { p.y = car.Hull.bounds.center.y; var d = car.Hull.ClosestPoint(p) - p; d.y = 0f; return d.magnitude; }
        static float Flat(Vector3 a) { a.y = 0f; return a.magnitude; }
        // the vehicle stands here; the machines' own goal is far the other way, so one that comes was drawn
        static readonly Vector2 Spot = new Vector2(110f, 0f);
        static readonly Vector3 Goal = new Vector3(70f, 0f, -70f);

        static IEnumerator Shot(string name, Vector3 from, Vector3 look, string says)
        {
            if (play != 1) yield break;
            var label = car.gameObject.AddComponent<BuildLabel>();
            label.Says = says;
            var fc = rig.Host.Camera;
            var cam = fc.GetComponent<Camera>();
            fc.enabled = false;
            cam.transform.position = from;
            cam.transform.LookAt(look);
            yield return null;
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Out + name + ".png"));
            yield return Frames(2);
            Object.Destroy(label);
            fc.enabled = true;
        }

        sealed class Seen { public int Came, Aimed, Inside, Drags; public float First = -1f, Near = 999f, Far; public override string ToString() => $"{Came} of {Many} came to it{(First >= 0f ? $", the first after {First:0.0} s" : "")}; most drawn at once {Aimed}; nearest {Near:0.0} m from it"; }
        static readonly bool[] came = new bool[SwarmRig.Max], drawn = new bool[SwarmRig.Max];
        static void Look(Seen r, float t0, Vector3 at, bool hull)
        {
            int aimed = 0;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k)) continue;
                float d = hull ? FromHull(rig.Pos[k]) : Flat(rig.Pos[k] - at);
                if (life.DrawnBy(k, engine))
                {
                    aimed++;
                    if (!drawn[k]) r.Far = Mathf.Max(r.Far, d);
                    drawn[k] = true;
                }
                r.Near = Mathf.Min(r.Near, d);
                if (hull && d < 0.02f) r.Inside++;
                if (d > 2.5f || came[k]) continue;
                came[k] = true;
                r.Came++;
                if (r.First < 0f) r.First = Time.time - t0;
            }
            r.Aimed = Mathf.Max(r.Aimed, aimed);
        }
        static void Send(float metres, int seed)
        {
            Random.InitState(seed);
            rig.Clear();
            System.Array.Clear(came, 0, came.Length);
            System.Array.Clear(drawn, 0, drawn.Length);
            // from the south-east; metres from the hull's near side to the middle of the group
            var dir = new Vector3(1f, 0f, -0.3f).normalized;
            var at = new Vector3(Spot.x, 0f, Spot.y) + dir * (metres + car.S.widthM * 0.5f);
            rig.SpawnGroup(G(at.x, at.z), Vector3.back, Many, SwarmRig.Shape.Clump);
        }
        static IEnumerator Test(Seen r, float metres, float seconds, bool hull = true)
        {
            Send(metres, 7);
            int d0 = life.Drags;
            float t = Time.time;
            while (Time.time - t < seconds) { Look(r, t, G(Spot.x, Spot.y), hull); yield return null; }
            r.Drags = life.Drags - d0;
        }
        static IEnumerator Warm(bool on)
        {
            engine.Switch(on);
            float t = Time.time;
            while (engine.Heat != (on ? 1f : 0f) && Time.time - t < 60f) yield return null;
        }

        // ---------------- the parts ----------------
        static IEnumerator Whole()
        {
            float t = Time.time;
            while (!(rig = Object.FindAnyObjectByType<SwarmRig>()) || rig.Host == null || !rig.Host.Ready || !(fire = Object.FindAnyObjectByType<WoodFireRig>()) || !fire.Ready || Time.time - t < 3f)
            { if (Time.time - t > 120f) { Check(false, "the swarm playground never got ready"); yield break; } yield return null; }
            life = rig.GetComponent<SwarmLife>();
            var sleeper = Object.FindAnyObjectByType<SwarmSleeper>();
            if (sleeper) sleeper.enabled = false;
            // he stands far off: none hunts him
            rig.Host.Player.Place(G(-50f, 70f) + Vector3.up * 0.1f, 90f);
            rig.FollowPlayer = false;
            rig.SetSite(new Vector3(Spot.x, 0f, Spot.y - 20f));
            rig.Target = Goal;
            var S = life.settings;
            Log($"the machines' numbers: raiders {S.fireW:0.00}, wall {S.wallW:0.00}, guards {S.guardW:0.00}; a small fire is noticed from {S.fireNoticeM:0} m");
            float w0 = S.wallW, g0 = S.guardW;
            Check(HeatSources.Givers == 1, $"one giver of heat before there is a vehicle: {HeatSources.Givers}");

            var go = new GameObject("Vehicle");
            car = go.AddComponent<VehicleBody>();
            car.Ground = rig.Host.Ground;
            car.Set(new VehiclePresets().Get(VehicleHost.FirstPreset));
            engine = go.AddComponent<VehicleEngine>();
            Material Grey(float g) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", new Color(g, g, g)); return m; }
            go.AddComponent<VehicleLook>().Build(car, new VehicleLook.Kit { Hull = Grey(0.42f), Run = Grey(0.13f), Glass = Grey(0.25f), Clear = Grey(0.25f) });
            car.Put(G(Spot.x, Spot.y), 0f);
            yield return Frames(30);
            Check(HeatSources.Givers == 2 && !engine.On && engine.NoticeM == 0f, $"the vehicle gives heat too ({HeatSources.Givers} givers); cold and off it is noticed from {engine.NoticeM:0} m");

            // all of them raiders, so the numbers are about the heat alone
            S.wallW = S.guardW = 0f;
            var off = new Seen();
            yield return Test(off, 25f, 22f);
            Log($"engine off, 25 m away: {off}");
            Check(off.Came == 0 && off.Aimed == 0, "off and cold it draws nobody");
            yield return Shot("1_engine_off", G(Spot.x - 9f, Spot.y + 9f) + Vector3.up * 6f, G(Spot.x + 4f, Spot.y - 2f), "engine off." + OnlyRaiders);

            float tw = Time.time;
            engine.Switch(true);
            yield return Frames(2);
            Check(engine.NoticeM < 5f, $"just started it is noticed from {engine.NoticeM:0.0} m only");
            yield return Warm(true);
            Log($"warm after {Time.time - tw:0.0} s: noticed from {engine.NoticeM:0} m");
            Check(Mathf.Abs(Time.time - tw - car.S.warmS) < 0.5f && Mathf.Approximately(engine.NoticeM, car.S.noticeM), "it warms in the time the slider says, to the distance the slider says");
            foreach (float m in new[] { 25f, 35f, 48f })
            {
                var r = new Seen();
                yield return Test(r, m, m < 30f ? 22f : 28f);
                Log($"engine hot, {m:0} m away: {r}; the furthest was {r.Far:0.0} m away when drawn; frames x bodies inside the hull {r.Inside}");
                if (m < 40f) Check(r.Came >= Many * 0.75f, $"hot it draws them from {m:0} m");
                // from here their own way passes it 37 m off, so some come within its distance by themselves
                Check(r.Far <= engine.NoticeM + 0.5f, $"nobody is drawn from further than its distance ({r.Far:0.0} of {engine.NoticeM:0} m)");
                Check(r.Inside == 0, "none stands inside the hull");
                if (m == 25f) yield return Shot("2_engine_hot", G(Spot.x - 9f, Spot.y + 9f) + Vector3.up * 6f, G(Spot.x + 1f, Spot.y), "engine hot, they came from 25 m." + OnlyRaiders);
            }
            // switched off while they stand at it: it cools, and they leave
            {
                var r = new Seen();
                yield return Test(r, 25f, 20f);
                int at0 = life.AtHeat;
                float t1 = Time.time, gone = -1f;
                engine.Switch(false);
                while (Time.time - t1 < car.S.coolS + 12f) { if (gone < 0f && life.AtHeat == 0) gone = Time.time - t1; yield return null; }
                int near = 0;
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && FromHull(rig.Pos[k]) < 6f) near++;
                Log($"switched off with {at0} at it: the last lets go after {gone:0.0} s (cold after {car.S.coolS:0}); 12 s later {near} are within 6 m");
                Check(at0 > 0 && gone > 0f && gone <= car.S.coolS + 1f && near == 0, "off, it cools and they leave");
            }
            // it drives: they run after it
            {
                yield return Warm(true);
                Send(20f, 7);
                float t1 = Time.time;
                while (Time.time - t1 < 4f) yield return null;
                car.Parked = false;
                int most = 0, inside = 0;
                float z0 = car.transform.position.z, end = 0f;
                t1 = Time.time;
                while (Time.time - t1 < 10f)
                {
                    car.Throttle = 1f;
                    most = Mathf.Max(most, life.AtHeat);
                    for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && FromHull(rig.Pos[k]) < 0.02f) inside++;
                    end = car.transform.position.z;
                    if (end - z0 > 24f) break; // the plateau starts at z 30
                    yield return null;
                }
                car.Throttle = 0f;
                int still = life.AtHeat;
                float behind = 0f;
                for (int k = 0; k < rig.Count; k++) if (life.DrawnBy(k, engine)) behind = Mathf.Max(behind, FromHull(rig.Pos[k]));
                Log($"it drives {end - z0:0} m in {Time.time - t1:0.0} s: {most} after it at most, {still} at the end, the furthest {behind:0} m behind; frames x bodies inside the hull {inside}");
                Check(end - z0 > 15f && still >= Many / 2, "it drives with its engine on and they run after it");
                yield return Shot("3_driving", G(Spot.x - 14f, end + 6f) + Vector3.up * 9f, G(Spot.x + 4f, end - 8f), "driving, engine hot." + OnlyRaiders);
                // off, W does nothing
                car.Brake = true;
                t1 = Time.time;
                while (Time.time - t1 < 3f) yield return null;
                car.Brake = false;
                engine.Switch(false);
                float zz = car.transform.position.z;
                car.Throttle = 1f;
                t1 = Time.time;
                while (Time.time - t1 < 3f) yield return null;
                Check(Mathf.Abs(car.transform.position.z - zz) < 0.5f, $"with the engine off W does not drive it ({car.transform.position.z - zz:0.00} m)");
                car.Throttle = 0f;
                car.Parked = true;
                rig.Clear();
                car.Put(G(Spot.x, Spot.y), 0f);
                yield return Warm(false);
            }
            // the same rule for wood: a small fire where the vehicle stood, and then both
            {
                car.Put(G(Spot.x, Spot.y + 20f), 90f);
                yield return Frames(20);
                yield return Kindle();
                int burning = Burning();
                var near = new Seen();
                yield return Test(near, 11f, 12f, false);
                Log($"a wood fire of {burning} burning pieces, 11 m away: {near}; pieces dragged off {near.Drags}");
                Check(burning > 0 && near.Drags > 0, "burning wood still draws them and is dragged off, as before");
                yield return Shot("4_wood_fire", G(Spot.x - 7f, Spot.y - 8f) + Vector3.up * 5f, G(Spot.x + 1f, Spot.y), "a small wood fire, 11 m from them." + OnlyRaiders);
                Douse();
                yield return Kindle();
                var far = new Seen();
                yield return Test(far, 25f, 12f, false);
                Log($"the same fire from 25 m: {far}; pieces dragged off {far.Drags}");
                Check(far.Drags == 0, "a small fire is not noticed from 25 m (its number is 14)");
                yield return Warm(true);
                Douse();
                yield return Kindle();
                var both = new Seen();
                yield return Test(both, 11f, 20f, false);
                int at = life.AtHeat;
                Log($"the fire at 11 m and a hot engine 20 m behind it: pieces dragged off {both.Drags}; at the engine at the end {at}");
                Check(both.Drags > 0 || at > 0, "with both, somebody is drawn");
                Douse();
                rig.Clear();
                yield return Warm(false);
                car.Put(G(Spot.x, Spot.y), 0f);
            }
            // the game's own shares of raiders, wall gnawers and guards
            {
                S.wallW = w0; S.guardW = g0;
                yield return Warm(true);
                var r = new Seen();
                yield return Test(r, 25f, 22f);
                Log($"with the game's own shares, hot, 25 m away: {r}");
                Check(r.Aimed > 0 && r.Aimed < Many, "only the raiders among them go for it");
            }
            // gone, it gives nothing
            rig.Clear();
            Object.Destroy(go);
            yield return Frames(3);
            Check(HeatSources.Givers == 1, $"the vehicle is gone and so is its heat ({HeatSources.Givers} giver)");
            Log($"the swarm's own script: {life.LifeMs:0.00} ms in the last frame");
        }
        static int Burning() { int n = 0; foreach (var p in fire.W.Pieces) if (p.AnyBurning && Flat(p.Mid - G(Spot.x, Spot.y)) < 6f) n++; return n; }
        static IEnumerator Kindle()
        {
            var at = G(Spot.x, Spot.y) + Vector3.up * 0.1f;
            for (int i = 0; i < 8; i++)
            {
                var dir = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.right;
                var p = fire.W.Make("stick", 0.02f, at - dir * 0.35f, at + dir * 0.35f);
                fire.W.Pieces.Add(p);
                fire.PlaceAt(p, at, dir, true);
                fire.W.Light(p, p.Mid, false);
            }
            float t = Time.time;
            while (Burning() < 4 && Time.time - t < 10f) yield return null;
        }
        // burnt pieces are taken away, not put out: the next test starts with a fresh fire
        static void Douse()
        {
            rig.Clear();
            foreach (var p in fire.W.Pieces.Where(p => Flat(p.Mid - G(Spot.x, Spot.y)) < 12f).ToArray()) fire.W.Pieces.Remove(p);
        }
    }
}
