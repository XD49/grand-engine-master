using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.WatchBeam.RaidLight
{
    // RAID-LIGHT-1: the office's taught bot (OFFICE-COREHOME-1, CwProbeWalk -cwHome) plays the whole trip; this only sets the light's switch and counts.
    // WINDOWED: -executeMethod GE.Survival.WatchBeam.RaidLight.CoreHomeTools.RunAndQuit -cw30 -cwHome -cwSeed 1 -rlOut <file> [-rlOld] [-rlFilm <folder>]
    // The bot walks, fights, lights the fire and carries the core by itself: nothing is forced here. -rlFilm: ten small pictures a second of the game's camera from the thaw on.
    // -executeMethod ...CoreHomeTools.Encode -rlFilm <folder> -rlFrom <s> -rlTo <s> -rlOut <mp4>
    public static class CoreHomeTools
    {
        static GE.Survival.Camp.PlayLog hush; static string file, film; static bool old; static int f0; static double beat;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("COREHOME-LIGHT " + s); File.AppendAllText(file, s + "\n"); }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        // one stretch of the trip
        sealed class Leg { public string Name; public float T0, Dist, Near = 1e9f, BigHp, SmallHp; public int BigN, SmallN, Bites0, Sent0, Kills0, Big; public readonly HashSet<long> Reached = new HashSet<long>(), In25 = new HashSet<long>(); public float Warm0, Hp0, PullS, OnS, LostS, FarS, Far25S, Run25, Max25, LostAt = -1f, SlowS, SlowM; public Vector3 Last; }
        static Leg leg; static SwarmSleeper sl; static ColdBody cb; static float next, filmNext; static bool wrote; static Camera eye; static RenderTexture rt; static int shot;

        public static void RunAndQuit()
        {
            file = Arg("-rlOut") ?? Path.Combine(Path.GetTempPath(), "corehome.txt"); File.WriteAllText(file, ""); film = Arg("-rlFilm"); if (film != null) Directory.CreateDirectory(film); old = System.Environment.GetCommandLineArgs().Contains("-rlOld");
            EditorApplication.update += Watch; EditorApplication.quitting += () => { if (leg != null && !wrote) End("the editor closed"); }; CwProbe.RunAndQuit();
        }
        static void Watch()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == f0) return; f0 = Time.frameCount;
            if (!hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) { hush.enabled = false; if (Time.timeScale == 0f) Time.timeScale = 1f; } } // else the game pauses itself when another window comes to the front
            var me = RaidLight.I; if (!me) return; if (me.follow == old) { me.follow = !old; Say($"RUN the raid follows the light: {(old ? "OFF" : "ON")}; the light pulls from {me.fromM:0} m, spawn at the light {me.spawnAtLight}, the view closes in {(WatchedView.I && WatchedView.I.on)}"); }
            var rig = SwarmRig.I; if (!rig || rig.Host == null || !rig.Host.Player) return; var life = rig.GetComponent<SwarmLife>(); var rc = RaidClock.I; if (!cb) cb = Object.FindAnyObjectByType<ColdBody>(); if (!cb || !life) return;
            var p = rig.Host.Player.transform.position; Track(p, rig); if (!sl) foreach (var s in CrashWatchSleepers.Made) if (s && s.FireLit) sl = s;
            string want = !sl ? "the way to the sleeper" : sl.Taken ? "the walk home with the core" : sl.Thawed ? "after the thaw, before the core" : "the raid at the sleeper";
            if (leg == null || leg.Name != want)
            {
                if (leg != null) End("next: " + want);
                leg = new Leg { Name = want, T0 = Time.time, Bites0 = life.Bites, Sent0 = rc ? rc.Sent : 0, Kills0 = rig.Kills, Warm0 = cb.Warmth, Hp0 = cb.Health, Last = p }; next = 0f; wrote = false;
                Say($"LEG {want}: warmth {cb.Warmth:0}, health {cb.Health:0}; alive {rig.Alive}, the raid {(rc && rc.Running ? $"on, wave {rc.Wave}" : "off")}");
            }
            if (leg.Name.StartsWith("the walk") && rc && Arg("-rlSame") != null) Same(rig, rc);
            { float dh = hpWas - cb.Health; if (dh > 30f) { leg.BigN++; leg.BigHp += dh; Say($"HIT {Time.time - leg.T0:0.0} s: {dh:0} health in one frame (the charger)"); } else if (dh > 5f) { leg.SmallN++; leg.SmallHp += dh; } hpWas = cb.Health; }
            if (cb.Dying && !wrote) End("HE DIED"); if (wrote) return;
            leg.Dist += Flat(p - leg.Last).magnitude; leg.Last = p; if (me.Spot != null) leg.PullS += Time.deltaTime;
            float nr = 1e9f; int n25 = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float d = Flat(rig.Pos[k] - p).magnitude; long id = (long)rig.Gen[k] * 100000 + k; if (d < nr) nr = d; if (d <= 25f) { n25++; leg.In25.Add(id); } if (d <= 4f) leg.Reached.Add(id); }
            leg.Near = Mathf.Min(leg.Near, nr);
            // do the light and the machines stay with him?
            var g = GazeRig.I; float dt = Time.deltaTime; if (g) { if (g.State == GazeState.Locked) leg.OnS += dt; else { if (leg.LostAt < 0f && leg.OnS > 0f) leg.LostAt = Time.time - leg.T0; leg.LostS += dt; } if (Flat(g.LandAt - p).magnitude > 10f) leg.FarS += dt; }
            if (n25 == 0) { leg.Far25S += dt; leg.Run25 += dt; leg.Max25 = Mathf.Max(leg.Max25, leg.Run25); } else leg.Run25 = 0f;
            var w = rig.Host.Player; var mb = GE.Survival.Loop.WorldPlayer.I && GE.Survival.Loop.WorldPlayer.I.Rig ? GE.Survival.Loop.WorldPlayer.I.Rig.Body : null; string pace = $"speed {w.Speed:0.0}, shares: snow and slope {w.SpeedFactor:0.00}, held by others (the cold) {w.HeldSpeedShare:0.00}, {w.MoveNote}, slope {(mb ? mb.SlopeDeg : 0f):0} deg, loose snow {(mb ? mb.Loose : 0f):0.00} m, stamina {(mb ? mb.Stamina : 0f):0}";
            if (w.Speed < 0.9f && w.Speed > 0.2f) { leg.SlowS += dt; leg.SlowM += w.Speed * dt; } float br = 1e9f; foreach (var b in SwarmBreaker.All) if (b && b.Now != SwarmBreaker.State.Dead) br = Mathf.Min(br, Flat(b.transform.position - p).magnitude); if (br <= 4f) leg.Big = 1;
            float t = Time.time - leg.T0;
            if (t >= next && sl) { next += leg.Name.StartsWith("the walk") ? 5f : 10f; Say($"  {t,3:0} s: {Flat(p - sl.transform.position).magnitude,3:0} m from the sleeper, walked {leg.Dist:0}; warmth {cb.Warmth:0}, health {cb.Health:0}; gaze {(g ? g.State.ToString() : "none")}, light {(g ? Flat(g.LandAt - p).magnitude : -1f):0} m from him, pulls {(me.Spot != null ? "yes" : "no")}; raid {(rc && rc.Running ? "on" : "over")} wave {(rc ? rc.Wave : 0)}, alive {rig.Alive}, {n25} within 25 m, nearest {(nr > 1e8f ? "none" : nr.ToString("0"))}{(br < 1e8f ? $", breaker {br:0}" : "")}; bites {life.Bites - leg.Bites0}, reached {leg.Reached.Count}"); if (leg.Name.StartsWith("the walk")) Say($"         {Flat(p - CrashWatchRig.I.SpawnAt).magnitude:0} m from home, at ({p.x:0}, {p.z:0}); {pace}"); }
            if (film != null && sl && (sl.Thawed || sl.Taken) && Time.time >= filmNext) { filmNext = Mathf.Max(filmNext + 0.1f, Time.time); Film(t); }
        }
        // -rlSame <file>: both trips of a pair go on from the same machines. The first trip writes down where they stand at the take, the second gets them; both are built anew, the next wave comes 8 s after the take, each wave draws from its own seed
        static bool same; static float hpWas;
        static void Same(SwarmRig rig, RaidClock rc)
        {
            if (same) { if (rc.Running && rc.NextWaveS >= 0f && rc.NextWaveS < 0.5f) Random.InitState(1000 + rc.Wave); return; }
            same = true; string f = Arg("-rlSame"); var inv = System.Globalization.CultureInfo.InvariantCulture; int was = rig.Alive; float next = rc.NextWaveS; int wave = rc.Wave, big = SwarmBreaker.All.Count(b => b && b.Now != SwarmBreaker.State.Dead); bool first = !File.Exists(f);
            if (first) File.WriteAllLines(f, Enumerable.Range(0, rig.Count).Where(rig.IsAlive).Select(k => string.Format(inv, "{0:R} {1:R} {2:R} {3:R}", rig.Pos[k].x, rig.Pos[k].y, rig.Pos[k].z, rig.Yaw(k))));
            Random.InitState(1); rig.Clear(); rig.RaidSpawn = true; foreach (var l in File.ReadAllLines(f)) { var q = l.Split(' ').Select(x => float.Parse(x, inv)).ToArray(); rig.Spawn(new Vector3(q[0], q[1], q[2]), q[3]); } rig.RaidSpawn = false;
            if (rc.Running && next >= 0f && next < 8f) rc.Hold(8f - next);
            Say($"SAME START ({(first ? "written down" : "from the other trip")}): alive {was} by itself, {rig.Alive} now; wave {wave}, breakers {big}; next wave in {next:0.0} s by itself, {rc.NextWaveS:0.0} s now");
        }
        // the snow under him over the same ground, out and back: a point every 4 m of the way out, met again within 2.5 m on the way home
        static readonly List<(Vector3 At, float T, float Loose, float Speed)> outWay = new List<(Vector3, float, float, float)>(); static readonly HashSet<int> met = new HashSet<int>(); static float jumpWas = -1f, jumpT;
        static void Track(Vector3 p, SwarmRig rig)
        {
            var b = GE.Survival.Loop.WorldPlayer.I && GE.Survival.Loop.WorldPlayer.I.Rig ? GE.Survival.Loop.WorldPlayer.I.Rig.Body : null; if (!b || !cb || cb.Dying) return; float home = Flat(p - CrashWatchRig.I.SpawnAt).magnitude, v = rig.Host.Player.Speed;
            if (!sl) { if (outWay.Count == 0 || Flat(p - outWay[outWay.Count - 1].At).magnitude > 4f) outWay.Add((p, Time.time, b.Loose, v)); }
            else if (sl.Taken)
            {
                for (int i = 0; i < outWay.Count; i++) if (!met.Contains(i) && Flat(p - outWay[i].At).sqrMagnitude < 6.25f) { met.Add(i); var o = outWay[i]; Say($"SNOW {home:0} m from home at ({p.x:0}, {p.z:0}), {Flat(p - o.At).magnitude:0.0} m from his way out: loose {o.Loose:0.00} m then, {b.Loose:0.00} m now ({Time.time - o.T:0} s later); speed {o.Speed:0.0} then, {v:0.0} now"); break; }
                if (Time.time - jumpT >= 1f) { if (jumpWas >= 0f && Mathf.Abs(b.Loose - jumpWas) > 0.15f) Say($"SNOW JUMP {jumpWas:0.00} to {b.Loose:0.00} m within a second, {home:0} m from home at ({p.x:0}, {p.z:0})"); jumpWas = b.Loose; jumpT = Time.time; }
            }
        }
        static void End(string why)
        {
            wrote = true; var rig = SwarmRig.I; var life = rig ? rig.GetComponent<SwarmLife>() : null; var rc = RaidClock.I;
            Say($"RESULT {(old ? "light off" : "light on")}, {leg.Name}: {Time.time - leg.T0:0} s, {leg.Dist:0} m; reached him (4 m) {leg.Reached.Count}{(leg.Big > 0 ? " and a breaker" : "")}, within 25 m {leg.In25.Count}, nearest {(leg.Near > 1e8f ? "none" : leg.Near.ToString("0.0") + " m")}; bites {(life ? life.Bites - leg.Bites0 : -1)}, killed {(rig ? rig.Kills - leg.Kills0 : -1)}, sent {(rc ? rc.Sent - leg.Sent0 : 0)}; warmth {leg.Warm0:0} to {(cb ? cb.Warmth : -1f):0}, health {leg.Hp0:0} to {(cb ? cb.Health : -1f):0}; the light pulled {leg.PullS:0} s ({why})"); Say($"    the light: on him {leg.OnS:0} s, not {leg.LostS:0} s{(leg.LostAt >= 0f ? $", first lost at {leg.LostAt:0} s" : "")}, more than 10 m from him {leg.FarS:0} s; no machine within 25 m for {leg.Far25S:0} s in all, {leg.Max25:0} s at the longest; slower than 0.9 m/s for {leg.SlowS:0} s over {leg.SlowM:0} m"); Say($"    health lost: small machines {leg.SmallN} hits, {leg.SmallHp:0} points; the charger {leg.BigN} hits, {leg.BigHp:0} points");
        }
        static void Film(float t)
        {
            var cam = Camera.main; if (!cam) return; if (!rt) rt = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            if (!eye) { eye = new GameObject("CoreHomeFilm").AddComponent<Camera>(); eye.enabled = false; } eye.CopyFrom(cam); eye.enabled = false; eye.targetTexture = rt; eye.transform.SetPositionAndRotation(cam.transform.position, cam.transform.rotation); eye.Render();
            string f = Path.Combine(film, $"f{shot++:00000}_{(leg.Name.StartsWith("the walk") ? "home" : "raid")}_{t:000.0}.jpg".Replace(',', '.'));
            AsyncGPUReadback.Request(rt, 0, TextureFormat.RGB24, r => { if (r.hasError) return; var tx = new Texture2D(960, 540, TextureFormat.RGB24, false); tx.LoadRawTextureData(r.GetData<byte>()); tx.Apply(false); File.WriteAllBytes(f, tx.EncodeToJPG(85)); Object.DestroyImmediate(tx); });
        }
        public static void Encode()
        {
            film = Arg("-rlFilm"); int a = int.Parse(Arg("-rlFrom") ?? "0"), b = int.Parse(Arg("-rlTo") ?? "99999"); var fs = Directory.GetFiles(film, "f*.jpg").OrderBy(x => x).Skip(a).Take(b - a).ToArray(); var tx = new Texture2D(2, 2, TextureFormat.RGBA32, false); int n = 0;
            using (var e = new UnityEditor.Media.MediaEncoder(Arg("-rlOut"), new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(10), width = 960, height = 540, includeAlpha = false, bitRateMode = VideoBitrateMode.High }))
                foreach (var f in fs) { tx.LoadImage(File.ReadAllBytes(f)); var c = new Texture2D(960, 540, TextureFormat.RGBA32, false); c.SetPixels32(tx.GetPixels32()); c.Apply(); e.AddFrame(c); Object.DestroyImmediate(c); n++; }
            Debug.Log($"ENCODED {n} pictures"); EditorApplication.Exit(0);
        }
    }
}
