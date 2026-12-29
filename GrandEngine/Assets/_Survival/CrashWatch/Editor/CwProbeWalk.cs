using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SLEEPER-1, the walk gate (Lead 12-24): the first sleeper loop from the director's start line, by real keys and the mouse only.
    // WINDOWED:  Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwSeed 1 [-cwSleeper 1..3] [-cwRun N]
    // The bot: wakes at the crash, takes the axe (F), searches the crewman who holds the matches (hold F), walks to the sleeper looking
    // where he goes, fells one dead tree there (the axe from the bar, the left mouse), carries wood from it to the sleeper's fire (F, Q),
    // tries the core before the thaw (it must not come), lights the fire with a match (C), holds through the Watcher's raid with the
    // rifle and feeds the fire, takes the core when the ice is off (hold F), and runs home to the crash with it.
    // Nothing keeps him alive: a death ends the run and is written with its cause. Anything the gate had to force is written FORCED.
    public static partial class CwProbe
    {
        static bool Cw30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw30") >= 0;
        static ColdBody cb30; static int deaths30; static string phase30 = "the start"; static int stuck30; static float walked30; static bool go30Ok; static string go30Why = "";
        static bool Dead30 => cb30 && (cb30.Dying || cb30.Deaths != deaths30);
        static SwarmRig Rig30 => CrashWatchPatrol.I ? CrashWatchPatrol.I.Swarm : null;
        static readonly Collider[] eye30 = new Collider[16];

        // one frame of the mouse toward a point (the walker faces where the camera faces); true = on it
        static bool Aim30(FollowCamera cam, Vector3 at, float tolDeg)
        {
            float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens);
            var d = at - cam.transform.position; var flat = new Vector3(d.x, 0f, d.z);
            float yawWant = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, pitchWant = Mathf.Atan2(-d.y, Mathf.Max(0.05f, flat.magnitude)) * Mathf.Rad2Deg;
            float ey = Mathf.DeltaAngle(cam.Yaw, yawWant), ep = pitchWant - cam.Pitch;
            GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / sens, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens));
            return Mathf.Abs(ey) < tolDeg && Mathf.Abs(ep) < tolDeg * 1.5f;
        }
        static int Nearest30(Vector3 me, out float bd)
        {
            var rig = Rig30; int best = -1; bd = 1e9f; if (!rig) return -1;
            for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float d = Flat(rig.Pos[k] - me).magnitude; if (d < bd) { bd = d; best = k; } }
            return best;
        }
        // -cwIceKnown (ICE-CRACK-1): he goes round ice that would break, as one who has learned where it is thin; without it he walks onto it, as on his first time
        static bool IceKnown30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwIceKnown") >= 0;
        static void Ice30() { Say($"  thin ice {(IceKnown30 ? "KNOWN: he goes round ice under the breaking thickness" : "not known: he walks straight onto it")}: creaked {(BreaksSw >= 0 && iceSw ? iceSw.Creaks : 0)}, cracked {(iceSw ? iceSw.Cracks : 0)}, broke {BreaksSw} times"); }
        static bool Weak30(Vector3 p) { int b = BreaksSw; return iceSw && iceSw.IceUnder(p, out float cm) && cm < GE.Survival.Core.WaterSettings.Live.iceBreakCm; }
        // the seeing bot's heading (the siege gate's rule, plus things that stand in the way): of 11 headings the cheapest, degrees off the straight line
        static float Pick30(CrashWatchRig r, Vector3 me, Vector3 gd, float was, float look, bool shy)
        {
            float best = -1e9f, pick = 0f; var rig = Rig30; var gr = T.Ground;
            for (int a = -7; a <= 7; a++)
            {
                float deg = a * 15f, cost = Mathf.Abs(deg) * 0.02f + Mathf.Abs(deg - was) * 0.01f; var h = Quaternion.Euler(0f, deg, 0f) * gd;
                // open water he can see ahead (he gets wet in it and freezes): he keeps to the bank, on the side he first took, until ice or land leads across
                if (gr != null) for (float m = 1f; m <= 30f; m += 1f) { var pw = me + h * m; if (gr.WaterDepth(pw.x, pw.z) > 0.08f || (IceKnown30 && Weak30(pw))) { cost += (31f - m) * 0.8f + (was != 0f && Mathf.Sign(deg) != Mathf.Sign(was) ? 6f : 0f); break; } }
                float y0 = r.GroundY(me.x, me.z);
                for (float m = 0.5f; m <= look; m += 0.5f)
                {   // a bank he cannot run up: more than 0.5 m of rise in half a metre
                    var p1 = me + h * m; float y1 = r.GroundY(p1.x, p1.z); if (y1 - y0 > 0.5f) { cost += (15f - m) * 1.5f; break; } y0 = y1;
                }
                // a rock, a tree, a hull, the sleeper's block
                if (Physics.SphereCast(me + Vector3.up * 1.0f, 0.4f, h, out var hit, Mathf.Min(look, 6f), ~0, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.6f) cost += (7f - hit.distance) * 1.0f;
                if (shy && rig) for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue; var v = rig.Pos[k] - me; v.y = 0f; float al = Vector3.Dot(v, h); if (al < -1f || al > 14f) continue;
                    float ac = (v - h * al).magnitude; if (ac < 5f) cost += (5f - ac) * (15f - Mathf.Max(0f, al)) * 0.05f;
                }
                if (-cost > best) { best = -cost; pick = deg; }
            }
            return pick;
        }
        // walk (or run) to a point by W, Left Shift and the mouse, looking where he goes. Ends: there, out of time, dead, or `stop` says so
        static float trace30 = -9f;
        static IEnumerator Go30(Vector3 to, float within, float maxS, bool run, bool shy = false, System.Func<bool> stop = null, Vector3? line = null)
        {
            var r = CrashWatchRig.I; var cam = T.Camera; var pl = T.Player.transform;
            float t0 = Time.time, offT = -9f, off = 0f, stuckT = Time.time; Vector3 stuckAt = pl.position, last = pl.position; go30Ok = false; go30Why = ""; int stuckHere = 0;
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; bool sprint = run;
            while (true)
            {
                if (run && mb) { if (mb.Stamina < 12f) sprint = false; else if (mb.Stamina > 45f) sprint = true; } // he runs while he has the breath, walks to get it back
                GateInput.Hold(Key.LeftShift, run && sprint);
                var me = pl.position; var d = Flat(to - me); float dist = d.magnitude; walked30 += Flat(me - last).magnitude; last = me;
                if (dist <= within) { go30Ok = true; break; }
                if (Time.time - t0 > maxS) { go30Why = $"not there after {maxS:0} s, {dist:0.0} m off"; break; }
                if (Dead30) { go30Why = "he died"; break; }
                if (stop != null && stop()) { go30Why = "stopped"; break; }
                var gd = d / Mathf.Max(0.01f, dist);
                if (line.HasValue && dist > 14f)
                {   // a long walk keeps to the straight line from where he set out (the Level Designer checked that line): he steps round a thing and comes back to it
                    var l0 = Flat(line.Value); var ld = Flat(to - line.Value); float ll = ld.magnitude; ld /= Mathf.Max(0.01f, ll);
                    float al = Mathf.Clamp(Vector3.Dot(Flat(me) - l0, ld) + 12f, 0f, ll); var aim = l0 + ld * al; var ad = aim - Flat(me); if (ad.magnitude > 1f) gd = ad.normalized;
                }
                if (Time.time - offT > 0.25f) { offT = Time.time; off = dist < 3f ? 0f : Pick30(r, me, gd, off, Mathf.Min(dist - 0.3f, 14f), shy); }
                var h = Quaternion.Euler(0f, off, 0f) * gd;
                Aim30(cam, me + h * 20f + Vector3.up * 1.2f, 30f);
                float ey = Mathf.Abs(Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg));
                GateInput.Hold(Key.W, ey < (dist < 2.5f ? (dist < 0.8f ? 25f : 12f) : 50f));
                if (phase30 == "taking the axe" && Time.time - trace30 > 2f) { trace30 = Time.time; var cc = pl.GetComponent<CharacterController>(); Say($"  trace: t {Time.time - t0:0.0} s, him ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}), {dist:0.00} m to the point, his camera's yaw {cam.Yaw:0}, wanted {Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg:0} (off {ey:0}), W down {GateInput.Down(Key.W)}, speed {(cc ? Flat(cc.velocity).magnitude : -1f):0.00} m/s, time scale {Time.timeScale:0.00}, the death stop {CrashWatchDeath.Stopped}, a restart busy {CrashWatchRestart.Busy}, cursor {Cursor.lockState}, taken {GE.Survival.Core.CursorGate.Locked}, input on {(Object.FindAnyObjectByType<GE.Survival.Core.WalkerInput>() ? Object.FindAnyObjectByType<GE.Survival.Core.WalkerInput>().enabled : false)}, pack shown {Object.FindAnyObjectByType<LoopInventory>().PackShown}, mouse devices {UnityEngine.InputSystem.InputSystem.devices.Count(dv => dv is UnityEngine.InputSystem.Mouse)}, current is the gate's {UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.name.StartsWith("GateMouse")}"); }
                if (Time.time - stuckT > 3f)
                {   // W held and not 0.3 m moved in 3 s: a jump, then a way round
                    if (Flat(me - stuckAt).magnitude < 0.3f && GateInput.Down(Key.W))
                    {
                        stuck30++; stuckHere++;
                        var on = Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.75f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl)).Select(c => $"{(c.transform.parent ? c.transform.parent.name : "")}/{c.name}").Distinct().Take(5);
                        Say($"  STUCK ({stuck30}) in '{phase30}' at ({me.x:0.0}, {me.z:0.0}), {dist:0.0} m from the point: touching [{string.Join(" | ", on)}]; his body: {(T.Player.TryGetComponent(out GE.Survival.Move.MoveAct ma) && ma.Now == GE.Survival.Move.MoveAct.Act.Climb ? "HANDS (climbing)" : "legs")}; rise ahead at 0.5/1/2 m {r.GroundY(me.x + h.x * 0.5f, me.z + h.z * 0.5f) - me.y:0.00}/{r.GroundY(me.x + h.x, me.z + h.z) - me.y:0.00}/{r.GroundY(me.x + h.x * 2f, me.z + h.z * 2f) - me.y:0.00} m");
                        if (stuckHere > 8) { go30Why = $"stuck {stuckHere} times on the way, {dist:0.0} m off"; break; }
                        yield return GateInput.Tap(Key.Space); off = stuckHere % 2 == 1 ? 60f : -60f; offT = Time.time + 1.2f;
                    }
                    stuckT = Time.time; stuckAt = me;
                }
                yield return null;
            }
            GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return null; yield return null;
        }
        // the rifle at the nearest machine within `reach`, for at most maxS; the left mouse held while on it
        static IEnumerator Fight30(float reach, float maxS)
        {
            var cam = T.Camera; var pl = T.Player.transform; var gun = CrashWatchPatrol.I ? CrashWatchPatrol.I.Gun : null; float t0 = Time.time;
            while (Time.time - t0 < maxS && !Dead30)
            {
                int k = Nearest30(pl.position, out float bd); if (k < 0 || bd > reach) break;
                Shoot30(cam, gun, k, bd); yield return null;
            }
            GateInput.Mouse(false); GateInput.Hold(Key.R, false); yield return null;
        }
        static void Shoot30(FollowCamera cam, LoopGun gun, int k, float bd)
        {
            var rig = Rig30; var tgt = rig.Pos[k] + Vector3.up * (rig.settings.bellyM + rig.settings.bodyM.z * 0.5f);
            int nh = Physics.OverlapSphereNonAlloc(tgt, 1.0f, eye30, ~0, QueryTriggerInteraction.Collide); float eb = 9f; // the eye (one hit kills) when its collider is up
            for (int q = 0; q < nh; q++) if (eye30[q].name == "eye") { float de = (eye30[q].bounds.center - tgt).sqrMagnitude; if (de < eb) { eb = de; tgt = Vector3.Lerp(tgt, eye30[q].bounds.center, 0.7f); } }
            bool on = Aim30(cam, tgt, bd < 4f ? 6f : 3f); bool can = gun && gun.enabled && gun.Ready;
            GateInput.Mouse(on && can && gun.InMag > 0);
            GateInput.Hold(Key.R, can && gun.InMag == 0 && gun.RifleMags > 0 && !gun.Reloading && Time.frameCount % 12 < 4);
        }
        // F on a piece of wood as a player does it: beside it, the crosshair on it, F
        static bool took30; static string take30Note = "";
        static IEnumerator Take30(WoodPiece p)
        {
            took30 = false; take30Note = ""; var rig = W; var cam = T.Camera; var r = CrashWatchRig.I;
            float[] angs = { 0f, 180f, 60f, -60f, 120f, -120f };
            foreach (float ang in angs)
            {
                if (Dead30 || !rig.W.Pieces.Contains(p)) yield break;
                var ax = Flat(p.B - p.A).normalized; var perp = Quaternion.Euler(0f, ang, 0f) * Vector3.Cross(Vector3.up, ax);
                var at = p.Mid + perp * 1.0f; at.y = r.GroundY(at.x, at.z);
                yield return Go30(at, 0.35f, 12f, false); yield return GateInput.LookAt(cam, p.Mid, 0.8f, 200); yield return Seconds(0.15f);
                if (rig.Aimed != p) { take30Note += $"[{ang:0}: the crosshair is on {(rig.Aimed != null ? rig.Aimed.Name + " " + rig.Aimed.Len.ToString("0.0") + " m" : "nothing")}] "; continue; }
                yield return GateInput.Tap(Key.F); yield return Seconds(0.2f);
                if (rig.Dragged == p || rig.Hands.Contains(p)) { took30 = true; yield break; }
                take30Note += $"[{ang:0}: F took {(rig.Dragged != null ? "a " + rig.Dragged.Name + " (dragged)" : rig.Hands.Count > 0 ? "a " + rig.Hands[rig.Hands.Count - 1].Name : "nothing")}; '{rig.LastSay}'] ";
                if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else if (rig.Hands.Count > 0) yield return GateInput.Tap(Key.Q);
                yield return Seconds(0.2f);
            }
        }
        // hold F on a place in the wreck, as a player does it: beside it, the crosshair on it, F held
        static IEnumerator Search30(CrashWatchSearch.Spot ms, string what)
        {
            var search = CrashWatchSearch.I; var S = CrashWatchRig.I.S; var cam = T.Camera; var pl = T.Player.transform; float t2 = Time.time;
            for (int tries = 0; tries < 4 && !ms.Searched && !Dead30; tries++)
            {
                var by = ms.At + Quaternion.Euler(0f, tries * 90f, 0f) * Flat(pl.position - ms.At).normalized * 1.2f; by.y = pl.position.y;
                yield return Go30(by, 0.5f, 45f, false); yield return GateInput.LookAt(cam, ms.At, 2f, 200); yield return Seconds(0.2f);
                GateInput.Hold(Key.F, true); float th = Time.time; while (Time.time - th < S.searchHoldS + 1.0f && !ms.Searched) { Aim30(cam, ms.At, 2f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.4f);
                if (!ms.Searched) Say($"  search try {tries + 1} for {what}: not searched; he is {Flat(pl.position - ms.At).magnitude:0.0} m from it ({pl.position.y - ms.At.y:+0.0;-0.0} m in height), reach {S.searchReachM:0.0} m; aimed {(search.InAim() == ms ? "yes" : "no")}; {go30Why}");
            }
            Say($"  {what}: '{ms.Row.name}', {Flat(ms.At - CrashWatchRig.I.SpawnAt).magnitude:0} m from the wake spot; the search took {Time.time - t2:0} s; found: '{ms.Got}'");
        }
        static void End30(string how, string detail)
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            int run = (int)ArgF(System.Environment.GetCommandLineArgs(), "-cwRun", 0f);
            Ice30(); bool got = how != "DEAD" && how != "FAULT"; Say($"  the checks on the way: {fails22} FAILED; stuck {stuck30} times; walked {walked30:0} m");
            Say($"RESULT cw30 seed {T.Seed}{(run > 0 ? $" run {run}" : "")}: run ended: {(how != "DEAD" ? how : detail.Contains("froze") ? "frozen" : "dead")}{(detail.Length > 0 ? " (" + detail + ")" : "")}{(got ? "" : "; NOT A PASS")}");
            System.IO.File.AppendAllText(outDir + "../../sleeper1/walk_runs.txt", $"{System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} | seed {T.Seed} run {run} | {how} | {detail} | red lines {fails22} | stuck {stuck30} | walked {walked30:0} m\n");
            GateInput.End(); Pump32(false); Done(fails22 > 0 || !got ? 1 : 0);
        }
        // he is dying: wait for the wake, write the death, end the run
        static IEnumerator Died30(SwarmSleeper sl, LoopInventory inv, bool carried)
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            var r = CrashWatchRig.I; var pl = T.Player.transform; var at = pl.position; Nearest30(at, out float bd); var rig = Rig30; int alive = rig ? rig.Alive : 0; var slAt = sl.transform.position; var spawn = r.SpawnAt;
            string cause = cb30.Cause ?? ""; float t = Time.time; while (cb30.Deaths == deaths30 && Time.time - t < 25f) { if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? ""; yield return null; }
            if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? "no cause given";
            yield return Seconds(2f); var rc = RaidClock.I;
            // since 0b3b40d4e a death restarts the world by itself: the sleeper, the pack and the body of the dead world are gone then, and the restart gate (cw36) checks the fresh one
            if (!sl || !pl) { Say($"DIED in '{phase30}': cause '{cause}'; where: ({at.x:0}, {at.z:0}), {Flat(at - spawn).magnitude:0} m from the crash, {Flat(at - slAt).magnitude:0} m from the sleeper; the nearest machine was {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}, {alive} alive"); Say("  the world restarted by itself after the death (the gate cw36 checks the fresh world); the walk ends here"); End30("DEAD", $"in '{phase30}': {cause}"); yield break; }
            Say($"DIED in '{phase30}': cause '{cause}'; where: ({at.x:0}, {at.z:0}), {Flat(at - r.SpawnAt).magnitude:0} m from the crash, {Flat(at - sl.transform.position).magnitude:0} m from the sleeper; the nearest machine was {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}, {alive} alive; warmth {cb30.Warmth:0} after the wake");
            Say($"  after the wake: he stands {Flat(pl.position - r.SpawnAt).magnitude:0} m from the crash; the raid clock {(rc && rc.Running ? "STILL RUNS" : "is not running")}; the sleeper: thaw {sl.Thaw:0.00}, taken {sl.Taken}, the core on the snow {sl.Dropped}; core rows in the pack {inv.Inv.CountOf("core")}; the pack holds {inv.Inv.Total} things");
            Check22(!(rc && rc.Running), "his death ends the raid clock");
            if (carried) Check22(inv.Inv.CountOf("core") == 0 && sl.Dropped, $"he died carrying the core: it lies on the snow ({sl.Dropped}) and the pack row is gone ({inv.Inv.CountOf("core")} left)");
            End30("DEAD", $"in '{phase30}': {cause}");
        }

        static IEnumerator Run30()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; phase30 = "the start";
            yield return Up6(); yield return KeysLive(); var r = CrashWatchRig.I; var g = GazeRig.I;
            { float t = Time.time; while ((g == null || !g.Ready) && Time.time - t < 60f) { g = GazeRig.I; yield return null; } }
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0 || !r.AxeLaid) && Time.time - t < 240f) yield return null; }
            var wp = WorldPlayer.I; var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); cb30 = Object.FindAnyObjectByType<ColdBody>();
            Say($"=== SLEEPER-1 the walk gate, seed {(T ? T.Seed : -1)}: from the start line, real keys and the mouse, nothing keeps him alive ===");
            Check22(wp != null && wp.Rig && wp.Rig.Mix, "the start line's one player is up (the new body)");
            Check22(r != null && r.CrashLaid && g != null && g.Ready && g.Calls, "the crash world and the Watcher's gaze are up");
            Check22(pat && pat.Armed && pat.Gun && pat.Gun.Ready, "the rifle is in his hands");
            Check22(CrashWatchSleepers.Made.Count == r.S.sleeperN, $"{r.S.sleeperN} sleepers stand ({CrashWatchSleepers.Made.Count})");
            if (wp == null || !wp.Rig || r == null || !r.CrashLaid || !pat || !pat.Gun || inv == null || inv.Inv == null || !axe || !cb30 || CrashWatchSleepers.Made.Count == 0 || g == null) { Say("the world did not come up whole: no run"); fails22++; End30("FAULT", "the world did not come up"); yield break; }
            var gun = pat.Gun; var cam = T.Camera; var pl = T.Player.transform; var S = r.S; var sp = r.SpawnAt; deaths30 = cb30.Deaths; pre = $"walk_seed{seed}_";
            int pick = Mathf.Clamp((int)ArgF(System.Environment.GetCommandLineArgs(), "-cwSleeper", 1f) - 1, 0, CrashWatchSleepers.Made.Count - 1); var sl = CrashWatchSleepers.Made[pick]; int restarts30 = CrashWatchRestart.Count; var spot0 = CrashWatchSleepers.Spots[pick];
            bool night = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNight") >= 0; string dayForced = "";
            float hour = ArgF(System.Environment.GetCommandLineArgs(), "-cwHour", 12f);
            if (!night) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, hour)); dayForced = $"FORCED: the clock set to {hour:00}:00 (the first night is not in this gate). "; Say($"  FORCED: the clock set from 20:00 to {hour:00}:00 by the gate: at night he freezes on the way (run with -cwNight to see it); the first night at the crash is not part of this gate"); }
            Time.captureFramerate = 30; yield return Seconds(2f);
            Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            Say($"  after the gate's click: cursor {Cursor.lockState}, taken {GE.Survival.Core.CursorGate.Locked}, batch {Application.isBatchMode}");
            Say($"  he wakes {Flat(pl.position - sp).magnitude:0.0} m from the wake spot; it is {O.Clock.Face}; warmth {cb30.Warmth:0}, health {cb30.Health:0}; the rifle {gun.InMag} + {gun.RifleMags} magazines; the pack holds {inv.Inv.Total} things, {inv.Inv.CountOf(LoopInventory.Match)} matches");
            Say($"  sleeper {pick + 1} is {Flat(sl.transform.position - sp).magnitude:0} m from the crash ({sl.transform.position.x - sp.x:0} east, {sl.transform.position.z - sp.z:0} north), {(spot0.Easy ? "easy" : "not easy")}");
            float tStart = Time.time;

            // ===== 1. the axe =====
            phase30 = "taking the axe";
            for (int tries = 0; tries < 3 && !r.AxeTaken && !Dead30; tries++)
            {
                var by = r.AxeAt + Quaternion.Euler(0f, tries * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; by.y = r.GroundY(by.x, by.z);
                yield return Go30(by, 0.4f, 20f, false); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
            { string bs = ""; foreach (var x in inv.Bundles) bs += x.Go ? $" [bundle at ({x.Go.position.x:0.0}, {x.Go.position.y:0.0}, {x.Go.position.z:0.0}), {Flat(x.Go.position - pl.position).magnitude:0.00} m from him, {Vector3.Angle(cam.Cam.transform.forward, x.Go.position - cam.Cam.transform.position):0} deg off his camera, {(x.Things != null ? x.Things.Count : -1)} things]" : " [a bundle with no object]"; Say($"  the last walk to it: reached {go30Ok}, '{go30Why}'"); Say($"  the axe point ({r.AxeAt.x:0.0}, {r.AxeAt.y:0.0}, {r.AxeAt.z:0.0}), him at ({pl.position.x:0.0}, {pl.position.y:0.0}, {pl.position.z:0.0}); {inv.Bundles.Count} bundles:{bs}"); }
            Check22(r.AxeTaken && axeSlot >= 0, $"1: F takes the axe by the wake spot (taken {r.AxeTaken}, bar place {axeSlot + 1}; '{W.LastSay}')");
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); } // hands empty: the rifle

            // ===== 2. the matches =====
            phase30 = "searching for the matches"; var search = CrashWatchSearch.I; CrashWatchSearch.Spot ms = null;
            { float t = Time.time; while (search && !search.Laid && Time.time - t < 45f) yield return null; }
            if (search) foreach (var x in search.Spots) foreach (var q in x.Left) if (q.word.StartsWith("match")) ms = x;
            CrashWatchSearch.Spot coat = null; if (search) foreach (var x in search.Spots) foreach (var q in x.Left) if (q.word == "coat") coat = x;
            float feels0 = GE.Survival.Camp.FrozenDead.CoatC;
            if (coat != null) { yield return Search30(coat, "the coat"); Check22(GE.Survival.Camp.FrozenDead.CoatC > feels0, $"2: hold F on the crewman in the seat row gives the coat, worn at once (+{GE.Survival.Camp.FrozenDead.CoatC:0} C; '{coat.Got}')"); }
            else Say("  no place in the wreck holds a coat");
            int matches0 = inv.Inv.CountOf(LoopInventory.Match); if (ms != null) { yield return Search30(ms, "the matches"); Say($"  the wreck's matches: {matches0} in the pack before the search, {inv.Inv.CountOf(LoopInventory.Match)} after"); } else Say($"  no place in the wreck holds matches; {matches0} in the pack from the start");
            {   // the nearest ammunition case: a tap of F beside it
                CrashWatchPatrol.Case mag = null; float bd = 1e9f; foreach (var c in pat.Cases) { if (c.Empty) continue; float d = Flat(c.At - pl.position).magnitude; if (d < bd) { bd = d; mag = c; } }
                int mags0 = pat.Gun.RifleMags;
                if (mag != null && !Dead30)
                {
                    for (int tries = 0; tries < 3 && pat.Gun.RifleMags == mags0 && !Dead30; tries++)
                    {
                        var by = mag.At + Quaternion.Euler(0f, tries * 120f, 0f) * Flat(pl.position - mag.At).normalized * 1.1f; by.y = pl.position.y;
                        yield return Go30(by, 0.5f, 45f, false); yield return GateInput.LookAt(cam, mag.At + Vector3.up * 0.2f, 3f, 120); yield return Seconds(0.2f);
                        yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
                        if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); } // F took wood lying there instead
                    }
                    Check22(pat.Gun.RifleMags > mags0, $"2: a tap of F at the nearest ammunition case ('{mag.Name}', {bd:0} m off) gives magazines ({mags0} to {pat.Gun.RifleMags} spare; '{W.LastSay}')");
                }
                else Say("  no ammunition case holds anything");
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            int matches = inv.Inv.CountOf(LoopInventory.Match); bool matchForced = false;
            Check22(matches > 0, ms != null && ms.Searched ? $"2: hold F on the crewman gives the matches ({matches} in the pack)" : $"2: he has matches ({matches} in the pack from the start; no search was needed{(ms == null ? "; no place in the wreck holds matches" : "")})");
            if (matches == 0) { inv.GiveMatches(2); matchForced = true; Say("  FORCED: 2 matches given by the gate so the rest of the loop can be tested"); }

            // ===== 3. the walk to the sleeper =====
            phase30 = "the walk to the sleeper"; float tWalk = Time.time, w0 = walked30; int stuck0 = stuck30, fights = 0; float warm0 = cb30.Warmth;
            var dirS = Flat(sl.transform.position - sp).normalized; float walkLog = Time.time, deepest = 0f, wettest = 0f; string under = "on land"; var wk = T.Player;
            while (!Dead30 && Time.time - tWalk < 900f)
            {
                bool fireGoal = sl.layFire; var goal = fireGoal ? sl.FireSpot + sl.transform.forward * 4f : sl.transform.position - dirS * 8f;
                yield return Go30(goal, 2.0f, 900f - (Time.time - tWalk), true, false, () => { Nearest30(pl.position, out float bd); if (Time.time - walkLog > 30f) { walkLog = Time.time; Say($"  walk {Time.time - tWalk:0} s: {Flat(pl.position - sp).magnitude:0} m from the crash, {Flat(pl.position - sl.transform.position).magnitude:0} m to go; warmth {cb30.Warmth:0}, health {cb30.Health:0}, stamina {(wp.Rig.Body ? wp.Rig.Body.Stamina : 0f):0}; wet {wk.Wet:0.00}, speed {wk.Speed:0.0} m/s; it is {O.Clock.Face}"); }
                    {   // water and ice under his feet: said when it changes
                        var gp = pl.position; var gr = T.Ground; float wd = wk.WaterHere, ice = gr != null ? gr.IceThickness(gp.x, gp.z) : 0f; string on = wd > 0.02f ? "in open water" : ice >= 0.05f ? "on ice" : "on land";
                        if (on != under) { under = on; Say($"  {Time.time - tWalk:0} s: {on} at ({gp.x:0}, {gp.z:0}), {Flat(gp - sp).magnitude:0} m from the crash: water {wd:0.00} m deep, ice {ice:0.00} m thick, wet {wk.Wet:0.00}, warmth {cb30.Warmth:0}"); }
                        if (wd > deepest) deepest = wd; if (wk.Wet > wettest) wettest = wk.Wet;
                    }
                    return bd < 9f; }, sp);
                if (go30Ok && fireGoal) break;
                if (go30Ok) { float t = Time.time; while (!sl.layFire && Time.time - t < 30f) yield return null; if (!sl.layFire) break; continue; }
                if (go30Why == "stopped") { fights++; yield return Fight30(14f, 25f); continue; }
                break;
            }
            if (Dead30) { Ice30(); Say($"  on the walk: the deepest water he waded {deepest:0.00} m, wettest {wettest:0.00}; walked {walked30 - w0:0} m in {Time.time - tWalk:0} s; stuck {stuck30 - stuck0} times"); yield return Died30(sl, inv, false); yield break; }
            { float t = Time.time; while ((!sl.layFire || sl.LaidPieces == 0) && Time.time - t < 30f) yield return null; } yield return Seconds(1f);
            var fs = sl.FireSpot; fs.y = r.GroundY(fs.x, fs.z); var fwd = sl.transform.forward; var side = sl.transform.right;
            bool arrived = Flat(pl.position - fs).magnitude < 9f && sl.layFire;
            Check22(arrived, $"3: he walks from the crash to sleeper {pick + 1}: {walked30 - w0:0} m in {Time.time - tWalk:0} s ({(walked30 - w0) / Mathf.Max(1f, Time.time - tWalk):0.0} m/s), stuck {stuck30 - stuck0} times, {fights} fights on the way; warmth {warm0:0} to {cb30.Warmth:0}, health {cb30.Health:0}; the deepest water he waded {deepest:0.00} m, wettest {wettest:0.00}; it is {O.Clock.Face}{(arrived ? "" : $"; NOT there: {Flat(pl.position - fs).magnitude:0} m off; {go30Why}")}");
            if (!arrived) { End30("FAULT", $"the walk: {go30Why}"); yield break; }
            Say($"  the Watcher's gaze on the way: state {g.State}, in its light {g.InLight}; the patrol: {(pat.Swarm ? pat.Swarm.Alive : 0)} alive; the raid clock {(RaidClock.I && RaidClock.I.Running ? "RUNS" : "is not running")}");
            Shot("1_at_the_sleeper", fs + fwd * 9f + side * 4f + Vector3.up * 2.6f, sl.transform.position + Vector3.up * 1.2f, $"the walk gate: he reached sleeper {pick + 1} on foot"); yield return Seconds(0.3f);

            // ===== 4. one dead tree felled =====
            phase30 = "felling a tree"; yield return Seconds(1.5f);
            WoodAxe.Standing tree = null; { float bd = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float ds = Flat(t.At - sl.transform.position).magnitude; if (ds > S.sleeperTreesM) continue; float d = Flat(t.At - pl.position).magnitude; if (d < bd) { bd = d; tree = t; } } }
            Check22(tree != null, $"4: a tree he can fell stands within {S.sleeperTreesM:0} m of the sleeper ({(tree != null ? $"{Flat(tree.At - sl.transform.position).magnitude:0} m from it, {tree.ButtCm:0} cm thick, {tree.H:0.0} m tall, {tree.Need} strikes" : "none")})");
            var before = new HashSet<WoodPiece>(W.W.Pieces); bool felled = false; WoodPiece carriedWood = null;
            if (tree != null)
            {
                float tF = Time.time; int sw0 = axe.SwingsFell, fell0 = axe.Felled, fightsF = 0;
                while (!Dead30 && Time.time - tF < 240f && axe.Trees.Contains(tree) && !tree.Falling)
                {
                    yield return Go30(tree.At, 1.3f /* inside the axe's reach, 1.5 m since AXE-MIX-1 */, 120f, true, false, () => { Nearest30(pl.position, out float bd); return bd < 8f; });
                    if (go30Why == "stopped") { fightsF++; if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; }
                    if (!go30Ok) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    if (!craft.AxeInHand) { Say($"  the axe did not come into the hand with key {axeSlot + 1} (bar place picked {inv.Inv.Selected + 1})"); break; }
                    var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200); yield return Seconds(0.2f);
                    if (axe.OnTree != tree) Say($"  the crosshair on the trunk, but the axe's guide is on {(axe.OnTree != null ? "another tree" : axe.OnPiece != null ? "a lying " + axe.OnPiece.Name : "nothing")} ({Flat(pl.position - tree.At).magnitude:0.0} m from the tree)");
                    GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                    while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 90f)
                    {
                        Aim30(cam, notch, 1.5f); Nearest30(pl.position, out float bd); if (bd < 6f) break;
                        if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; // 8 s of the mouse held and no strike landed
                        yield return null;
                    }
                    GateInput.Mouse(false); yield return Seconds(0.2f);
                    { Nearest30(pl.position, out float bdF); if (bdF < 8f && !Dead30) { fightsF++; if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; } }
                    if (axe.SwingsFell == swHere && axe.Trees.Contains(tree) && !tree.Falling) { Nearest30(pl.position, out float bd2); if (bd2 >= 6f) { Say($"  the left mouse held 8 s and no strike landed on the tree; axe in hand {craft.AxeInHand}, guide on this tree {axe.OnTree == tree}, he is {Flat(pl.position - tree.At).magnitude:0.0} m from it; '{W.LastSay}'"); break; } }
                }
                { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.5f);
                if (Dead30) { yield return Died30(sl, inv, false); yield break; }
                felled = axe.Felled > fell0 && !axe.Trees.Contains(tree);
                var fresh = W.W.Pieces.Where(p => !before.Contains(p)).ToList();
                Check22(felled, $"4: the axe from the bar and the left mouse fell it: {axe.SwingsFell - sw0} strikes in {Time.time - tF:0} s, {fightsF} fights meanwhile; it left {fresh.Count} pieces ({string.Join(", ", fresh.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))})");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                if (felled) { Shot("2_tree_felled", tree.At + Vector3.up * 3f + Flat(pl.position - tree.At).normalized * 6f, tree.At + Vector3.up * 0.3f, "the walk gate: one dead tree by the sleeper felled with the axe"); yield return Seconds(0.3f); }

                // ===== 5. its wood carried to the fire =====
                phase30 = "carrying wood to the fire";
                if (felled && Cw35) { yield return F35(fresh); yield break; }
                if (felled)
                {
                    int Rank(WoodPiece p) => p.Kind == "log" ? 0 : p.Kind == "stick" ? 1 : p.Kind == "branch" ? 2 : p.Kind == "twig" ? 4 : 3;
                    var order = fresh.OrderBy(Rank).ThenBy(p => Flat(p.Mid - pl.position).magnitude).Take(5).ToList(); string notes = "";
                    foreach (var p in order) { if (Dead30) break; yield return Take30(p); if (took30) { carriedWood = p; break; } notes += $"{p.Name}: {take30Note}; "; }
                    Check22(carriedWood != null, $"5: F takes a piece of the felled tree ({(carriedWood != null ? $"a {carriedWood.Name}, {carriedWood.Len:0.0} m, {carriedWood.Kg:0.0} kg, {(W.Dragged == carriedWood ? "dragged by one end" : "in his arms")}" : "none taken: " + notes)})");
                    if (carriedWood != null)
                    {
                        float dCarry = Flat(pl.position - fs).magnitude, tC = Time.time; bool rifleAway = !gun.enabled;
                        yield return Go30(fs + fwd * 1.5f, 0.7f, 180f, false);
                        bool still = W.Dragged == carriedWood || W.Hands.Contains(carriedWood);
                        yield return GateInput.LookAt(cam, fs + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                        yield return GateInput.Tap(W.Dragged == carriedWood ? Key.F : Key.Q); yield return Seconds(0.6f);
                        float off = Flat(carriedWood.Mid - fs).magnitude;
                        Check22(still && off < 3.5f && W.Dragged != carriedWood && !W.Hands.Contains(carriedWood), $"5: he carries it {dCarry:0} m to the sleeper's fire in {Time.time - tC:0} s and sets it down there (still his at the fire {still}; it lies {off:0.0} m from the fire spot; the rifle was on his back meanwhile {rifleAway}; '{W.LastSay}')");
                    }
                }
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }

            // ===== 6. the core before the thaw =====
            phase30 = "trying the core before the thaw";
            if (!sl || CrashWatchRestart.Count != restarts30) { Say($"  the world started over during the walk ({CrashWatchRestart.Count - restarts30} restart, the sleeper of the old world is gone): the gate stops here (the office 12-26: it threw on the old sleeper)"); Check22(false, "6: the walk reached the sleeper in the world it began in"); yield break; }
            var coreStand = sl.Front + fwd * 1.4f; coreStand.y = r.GroundY(coreStand.x, coreStand.z);
            yield return Go30(coreStand, 0.5f, 30f, false); yield return GateInput.LookAt(cam, sl.CorePos, 1.5f, 200);
            GateInput.Hold(Key.F, true); { float t = Time.time; while (Time.time - t < sl.settings.takeHoldS + 1.0f) { Aim30(cam, sl.CorePos, 1.5f); yield return null; } } GateInput.Hold(Key.F, false); yield return Seconds(0.3f);
            if (Dead30 || !pl || !sl || CrashWatchRestart.Count != restarts30) { Check22(false, $"6: he lives to try the core before the thaw (dead {Dead30}, the world started over {CrashWatchRestart.Count - restarts30} times; he reached the sleeper with warmth and health as line 3 says)"); End30("DEAD", "before the thaw"); yield break; }
            Check22(!sl.Taken && sl.Thaw < 1f, $"6: with the ice on, hold F at the core takes nothing (taken {sl.Taken}, thaw {sl.Thaw:0.00}, {Flat(pl.position - sl.Front).magnitude:0.0} m from its face)");
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); } // F may have picked wood up at his feet: set it down

            // ===== 7. the match =====
            phase30 = "lighting the fire";
            float Kw() { float k = 0f; foreach (var gr in W.W.Groups) if (Flat(gr.At - fs).magnitude < 1.8f) k += gr.Kw; return k; }
            var tinder = W.W.Pieces.Where(p => p.Kind == "twig" && Flat(p.Mid - fs).magnitude < 0.6f).OrderBy(p => Flat(p.Mid - pl.position).magnitude).ToList();
            int m0 = inv.Inv.CountOf(LoopInventory.Match); float tLight = Time.time;
            for (int tries = 0; tries < 8 && !sl.FireLit && Kw() < 0.05f && inv.Inv.CountOf(LoopInventory.Match) > 0 && !Dead30; tries++)
            {
                var stand = fs + Quaternion.Euler(0f, (tries / 2) * 70f, 0f) * fwd * 1.15f - side * 0.3f; stand.y = r.GroundY(stand.x, stand.z);
                yield return Go30(stand, 0.3f, 15f, false);
                var tw = tinder.Count > 0 ? tinder[tries % tinder.Count] : null; var at = tw != null ? Vector3.Lerp(tw.A, tw.B, tries % 2 == 0 ? 0.5f : 0.3f) : fs;
                yield return GateInput.LookAt(cam, at, 0.8f, 200); yield return Seconds(0.5f); yield return GateInput.LookAt(cam, at, 0.8f, 200); yield return Seconds(0.1f);
                if (W.MatchPick == null) { Say($"  match try {tries + 1}: no wood under the crosshair takes a match (aimed {(W.Aimed != null ? W.Aimed.Name : "nothing")}); no match struck"); continue; }
                yield return GateInput.Tap(Key.C); yield return Seconds(3f);
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            { float t = Time.time; while (!sl.FireLit && Kw() > 0.05f && Time.time - t < 8f) yield return null; }
            int used = m0 - inv.Inv.CountOf(LoopInventory.Match);
            Check22(sl.FireLit, $"7: a match (C) on the laid twigs lights the sleeper's fire ({used} of {m0} matches{(matchForced ? ", FORCED matches" : "")}; the fire {Kw():0.0} kW after {Time.time - tLight:0} s; '{W.LastSay}')");
            bool fireForced = false;
            if (!sl.FireLit) { foreach (var p in tinder) W.W.Light(p, p.A, false); fireForced = true; Say("  FORCED: the twigs lit by the gate (no match did it) so the raid can be tested"); float t = Time.time; while (!sl.FireLit && Time.time - t < 10f) yield return null; }
            if (!sl.FireLit) { End30("FAULT", "the sleeper's fire could not be lit"); yield break; }
            string forced = dayForced + (matchForced ? "FORCED: matches given. " : "") + (fireForced ? "FORCED: fire lit by the gate. " : "");

            // ===== 8. the raid: hold with the rifle, feed the fire =====
            phase30 = "the raid at the sleeper"; var hold = fs + fwd * 3.4f + side * 1.5f; hold.y = r.GroundY(hold.x, hold.z);
            yield return Go30(hold, 0.8f, 8f, false); /* back from the fire: it burns him within about 2 m once it is up */ var rig = Rig30; var life = rig ? rig.GetComponent<SwarmLife>() : null;
            float tRaid = Time.time, feedT = Time.time, logT = 0f, foundAt = -1f, clockAt = -1f, hpLow = cb30.Health, warmLow = cb30.Warmth; int kills0 = rig ? rig.Kills : 0, shots0 = gun.RifleShots, bites0 = life ? life.Bites : 0, fed = 0, feedFail = 0, aliveMax = 0, waveMax = 0; bool midShot = false, carriedFed = false; int found = 0; g.OnFound += _ => found++;
            while (!Dead30 && !sl.Thawed && Time.time - tRaid < 600f)
            {
                var me = pl.position; int k = Nearest30(me, out float bd); var rc = RaidClock.I; rig = Rig30; if (rig) aliveMax = Mathf.Max(aliveMax, rig.Alive);
                if (found > 0 && foundAt < 0f) foundAt = Time.time - tRaid; if (rc && rc.Running) { if (clockAt < 0f) clockAt = Time.time - tRaid; waveMax = Mathf.Max(waveMax, rc.Wave); }
                hpLow = Mathf.Min(hpLow, cb30.Health); warmLow = Mathf.Min(warmLow, cb30.Warmth);
                if (Time.time - logT > 30f) { logT = Time.time; Say($"  raid {Time.time - tRaid:0} s: thaw {sl.Thaw:0.00}, face {sl.FaceC:0} C, fire {Kw():0.0} kW (lit {sl.FireLit}), wave {(rc ? rc.Wave : 0)}/{(rc ? rc.Waves : 0)} (clock {(rc && rc.Running ? "on" : "off")}), alive {(rig ? rig.Alive : 0)}, killed {(rig ? rig.Kills - kills0 : 0)}, nearest {(bd > 1e8f ? 0f : bd):0.0} m, health {cb30.Health:0}, warmth {cb30.Warmth:0}, rifle {gun.InMag}+{gun.RifleMags}, gaze {g.State}"); }
                if (!midShot && sl.Thaw > 0.5f && rig && rig.Alive >= 4) { midShot = true; Shot("3_the_raid", fs + fwd * 12f + side * 6f + Vector3.up * 5f, fs + Vector3.up * 0.8f, $"{forced}the walk gate: the raid at half thaw, {rig.Alive} machines alive"); }
                if (Flat(me - fs).magnitude < 2.4f && W.Hands.Count == 0 && W.Dragged == null) { GateInput.Mouse(false); yield return Go30(hold, 1.0f, 4f, false); continue; }
                bool feedNow = (!sl.FireLit || sl.FaceC < sl.settings.fullC + 8f || Kw() < 5f) && Time.time - feedT > 12f && feedFail < 6 && bd > 7f && W.Hands.Count == 0 && W.Dragged == null;
                if (k >= 0 && bd < 26f && !feedNow) { Shoot30(cam, gun, k, bd); yield return null; continue; }
                GateInput.Mouse(false); GateInput.Hold(Key.R, false);
                if (feedNow)
                {
                    feedT = Time.time;
                    var log = W.W.Pieces.Where(p => (p.Kind == "log" || p.Kind == "stick" || p == carriedWood) && !p.AnyHot && !p.Held && !p.AllAsh && Flat(p.Mid - fs).magnitude > 1.0f && Flat(p.Mid - fs).magnitude < 9f).OrderBy(p => p == carriedWood ? -1f : Flat(p.Mid - me).magnitude).FirstOrDefault();
                    if (log == null) { feedFail++; Say($"  no cold wood within 9 m of the fire to feed it ({Kw():0.0} kW)"); }
                    else
                    {
                        yield return Take30(log);
                        if (took30)
                        {
                            yield return Go30(fs + Flat(pl.position - fs).normalized * 1.4f, 0.5f, 10f, false, false, () => { Nearest30(pl.position, out float b2); return b2 < 3f; });
                            yield return GateInput.LookAt(cam, fs + Vector3.up * 0.15f, 1.5f, 120); yield return GateInput.Tap(W.Dragged == log ? Key.F : Key.Q); yield return Seconds(0.4f);
                            if (W.LastSay.Contains("on the fire")) { fed++; if (log == carriedWood) carriedFed = true; } else { feedFail++; Say($"  feed failed: '{W.LastSay}'; the {log.Name} lies {Flat(log.Mid - fs).magnitude:0.0} m from the fire"); }
                        }
                        else { feedFail++; Say($"  feed: could not take the {log.Name}: {take30Note}"); }
                    }
                    continue;
                }
                if (Flat(me - hold).magnitude > 3.5f && bd > 10f) { yield return Go30(hold, 1.2f, 8f, false, false, () => { Nearest30(pl.position, out float b2); return b2 < 8f; }); continue; }
                yield return null;
            }
            GateInput.Mouse(false); GateInput.Hold(Key.R, false);
            if (Dead30) { Say($"  the raid until he fell: {Time.time - tRaid:0} s, thaw {sl.Thaw:0.00}, wave {waveMax}, most alive {aliveMax}, killed {(rig ? rig.Kills - kills0 : 0)} with {gun.RifleShots - shots0} rounds, bites {(life ? life.Bites - bites0 : 0)}, fed {fed} (failed {feedFail}), the rifle {gun.InMag}+{gun.RifleMags}"); yield return Died30(sl, inv, false); yield break; }
            Say($"  the raid: found {(foundAt >= 0f ? foundAt.ToString("0") + " s" : "NEVER")} after the fire was lit, the raid clock on {(clockAt >= 0f ? clockAt.ToString("0") + " s" : "NEVER")}; {waveMax} waves; most alive {aliveMax}; killed {(rig ? rig.Kills - kills0 : 0)} with {gun.RifleShots - shots0} rounds; bites {(life ? life.Bites - bites0 : 0)}; lowest health {hpLow:0}, lowest warmth {warmLow:0}; fed the fire {fed} times (failed {feedFail}); the rifle {gun.InMag}+{gun.RifleMags}");
            Check22(clockAt >= 0f, "8: the lit sleeper's beat brings the Watcher's raid (the raid clock ran)");
            Check22(sl.Thawed, $"8: he holds until the ice is off: {Time.time - tRaid:0} s (thaw {sl.Thaw:0.00})");
            if (carriedWood != null) { bool burnt = carriedWood.AnyHot || carriedWood.AllAsh || !W.W.Pieces.Contains(carriedWood); Check22(carriedFed || burnt, $"8: the wood he carried from the felled tree burns in the sleeper's fire ({(carriedFed ? "fed by Q" : burnt ? "it caught where he set it down, on the fire spot" : "no: it lies cold")})"); }
            if (!sl.Thawed) { End30("FAULT", "the thaw did not finish in 10 minutes"); yield break; }
            yield return Seconds(0.3f); { var rc = RaidClock.I; 
                Check22(sl.BlastT > 0f && g.State == GazeState.Blind, $"8: the last pulse is the blast and it blinds the Watcher: blast {(sl.BlastT > 0f ? "yes" : "NO")} (killed {sl.BlastKilled}, thrown {sl.BlastThrown}), gaze {g.State}; the raid clock {(rc && rc.Running ? "still runs (held while it is blind; it ends when he is free)" : "ended")}; {(Rig30 ? Rig30.Alive : 0)} machines alive after the blast"); }

            // ===== 9. the core =====
            phase30 = "taking the core"; float tTake = Time.time;
            for (int tries = 0; tries < 5 && !sl.Taken && !Dead30; tries++)
            {
                yield return Go30(coreStand, 0.5f, 12f, true); yield return GateInput.LookAt(cam, sl.CorePos, 1.5f, 120);
                GateInput.Hold(Key.F, true); float t = Time.time; while (!sl.Taken && !Dead30 && Time.time - t < sl.settings.takeHoldS + 1.5f) { Aim30(cam, sl.CorePos, 1.5f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.2f);
                if (!sl.Taken && !Dead30) { Say($"  take try {tries + 1}: not taken; {Flat(pl.position - sl.Front).magnitude:0.0} m from the face (within {sl.settings.takeM:0.0}), aimed {sl.Aimed}, held {sl.TakeHold:0.00} s; wood in his hands {W.Hands.Count}"); if (W.Hands.Count > 0) yield return GateInput.Tap(Key.Q); yield return Fight30(6f, 6f); }
            }
            if (Dead30) { yield return Died30(sl, inv, sl.Taken); yield break; }
            Check22(sl.Taken, $"9: with the ice off, hold F takes the core ({Time.time - tTake:0} s after the thaw's end)");
            Check22(sl.Taken && inv.Inv.CountOf("core") == 1 && sl.CarriedShown, $"9: the core is in the pack ({inv.Inv.CountOf("core")} row) and seen on his back ({sl.CarriedShown})");
            if (!sl.Taken) { End30("FAULT", "the core could not be taken"); yield break; }
            Shot("4_core_taken", pl.position + fwd * 4f + side * 2f + Vector3.up * 2f, pl.position + Vector3.up * 1f, $"{forced}the walk gate: the core taken, on his back"); yield return Seconds(0.2f);

            // ===== 10. the run home =====
            phase30 = "the run home with the core"; float tRun = Time.time, wRun = walked30; int stuckR = stuck30, bitesR = life ? life.Bites : 0; int aliveAtTake = rig ? rig.Alive : 0; float hpRun = cb30.Health;
            yield return Go30(sp, 10f, 600f, true, true, null, pl.position);
            if (Dead30) { yield return Died30(sl, inv, true); yield break; }
            bool home = go30Ok && inv.Inv.CountOf("core") == 1;
            Nearest30(pl.position, out float nearHome); int leaving = 0; if (rig) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Leaving[k]) leaving++;
            { var rc2 = RaidClock.I; Say($"  at home: gaze {g.State}, in its light {g.InLight}; the raid clock {(rc2 && rc2.Running ? "still runs" : "ended")}, wave {(rc2 ? rc2.Wave : 0)}"); }
            Check22(home, $"10: he runs home with the core: {walked30 - wRun:0} m in {Time.time - tRun:0} s, stuck {stuck30 - stuckR} times, bitten {(life ? life.Bites - bitesR : 0)} times (health {hpRun:0} to {cb30.Health:0}); {aliveAtTake} machines alive at the take, {(rig ? rig.Alive : 0)} now ({leaving} leaving), the nearest {(nearHome > 1e8f ? "none" : nearHome.ToString("0") + " m")}; core rows in the pack {inv.Inv.CountOf("core")}{(home ? "" : "; NOT home: " + go30Why)}");
            Shot("5_home", pl.position - Flat(sp - pl.position).normalized * 5f + Vector3.up * 2.5f, pl.position + Vector3.up * 1f, $"{forced}the walk gate: back at the crash with the core"); yield return Seconds(0.2f);
            { int others = 0; for (int i = 0; i < CrashWatchSleepers.Made.Count; i++) { var o = CrashWatchSleepers.Made[i]; if (o && o != sl && !o.Taken && o.Thaw == 0f && !o.FireLit) others++; } Check22(others == CrashWatchSleepers.Made.Count - 1, $"10: the other {CrashWatchSleepers.Made.Count - 1} sleepers are untouched ({others})"); }
            Say($"  the whole loop took {Time.time - tStart:0} s of play ({(Time.time - tStart) / 60f:0.0} minutes); it is {O.Clock.Face}; warmth {cb30.Warmth:0}, health {cb30.Health:0}; the rifle {gun.InMag}+{gun.RifleMags}");
            End30(home ? "HOME with the core" : "FAULT", home ? forced.Trim() : "the run home: " + go30Why);
        }
    }
}
