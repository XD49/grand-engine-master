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
        // OFFICE-COREHOME-1: -cwHome = the bot plays the whole trip as a player would: it fights where a player fights (the crash, the walk,
        // the tree, the wood), drops what it carries to shoot, holds the raid from the top of the sleeper's block (the director's own way),
        // clears what is left before it takes the core, warms at the fire, and walks home the way it came. Real keys and the mouse only.
        static bool Home30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHome") >= 0;
        static int guards30; static float guardS30; static readonly List<Vector3> crumbs30 = new List<Vector3>(); static bool crumbOn30;
        static bool FellFirst30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFellFirst") >= 0;
        static bool Near30(float m) { Nearest30(T.Player.transform.position, out float bd); return bd < m; }
        // a player's answer to machines in reach: whatever is in his hands goes down (Q), the rifle comes out, he shoots until none is in reach
        static IEnumerator Guard30(float reach, float maxS = 60f)
        {
            if (!Home30 || Dead30 || !Near30(reach)) yield break;
            guards30++; float t0 = Time.time; var inv = Object.FindAnyObjectByType<LoopInventory>();
            GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); GateInput.Hold(Key.F, false);
            if (W.Hands.Count > 0 || W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            if (inv && inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
            while (!Dead30 && Near30(reach) && Time.time - t0 < maxS) yield return Fight30(reach + 6f, maxS - (Time.time - t0));
            guardS30 += Time.time - t0;
        }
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
            for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float d = Flat(rig.Pos[k] - me).magnitude; if (d < bd && (!Home30 || Knows30(rig.Pos[k] + Vector3.up * 0.4f, null, d))) { bd = d; best = k; } }
            return best;
        }
        // COREHOME-1, a player's knowledge only: he knows a machine he can see (a clear line from his eye, within sight30) or one
        // close enough to hear its steps and bites (hearM30). Other machines' bodies and his own body do not block the line
        static float sight30 = 150f; const float hearM30 = 8f; static readonly RaycastHit[] los30 = new RaycastHit[24];
        static bool Sees30(Vector3 at, Transform owner)
        {
            var cam = T.Camera; if (!cam) return true; var from = cam.transform.position; var dv = at - from; float m = dv.magnitude;
            if (m > sight30) return false; if (m < 0.5f) return true;
            int n = Physics.RaycastNonAlloc(from, dv / m, los30, m - 0.35f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = los30[i].collider; if (!c) continue; var t = c.transform;
                if (owner && t.IsChildOf(owner)) continue; if (t.IsChildOf(T.Player.transform)) continue;
                if (c.name.StartsWith("swarm hit") || c.name == "eye" || c.name.Contains("keep-out") || (t.root && t.root.name.StartsWith("Hold (hosted)"))) continue;
                if (c.GetComponentInParent<SwarmBreaker>()) continue;
                return false;
            }
            return true;
        }
        static bool Knows30(Vector3 at, Transform owner, float flatD) => flatD < hearM30 || Sees30(at, owner);
        static bool SeesNow30(Vector3 at, Transform owner) => Sees30(at, owner);
        // the seeing bot's heading (the siege gate's rule, plus things that stand in the way): of 11 headings the cheapest, degrees off the straight line
        static float Pick30(CrashWatchRig r, Vector3 me, Vector3 gd, float was, float look, bool shy)
        {
            float best = -1e9f, pick = 0f; var rig = Rig30; var gr = T.Ground;
            for (int a = -7; a <= 7; a++)
            {
                float deg = a * 15f, cost = Mathf.Abs(deg) * 0.02f + Mathf.Abs(deg - was) * 0.01f; var h = Quaternion.Euler(0f, deg, 0f) * gd;
                // open water he can see ahead (he gets wet in it and freezes): he keeps to the bank, on the side he first took, until ice or land leads across
                if (gr != null) for (float m = 1f; m <= 30f; m += 1f) { var pw = me + h * m; if (gr.WaterDepth(pw.x, pw.z) > 0.08f) { cost += (31f - m) * 0.8f + (was != 0f && Mathf.Sign(deg) != Mathf.Sign(was) ? 6f : 0f); break; } }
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
        static IEnumerator Go30(Vector3 to, float within, float maxS, bool run, bool shy = false, System.Func<bool> stop = null, Vector3? line = null)
        {
            var r = CrashWatchRig.I; var cam = T.Camera; var pl = T.Player.transform;
            float t0 = Time.time, offT = -9f, off = 0f, stuckT = Time.time; Vector3 stuckAt = pl.position, last = pl.position; go30Ok = false; go30Why = ""; int stuckHere = 0;
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; bool sprint = run;
            while (true)
            {
                if (crumbOn30 && (crumbs30.Count == 0 || Flat(pl.position - crumbs30[crumbs30.Count - 1]).magnitude > 4f)) crumbs30.Add(pl.position); // COREHOME: his own way out, from the wake spot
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
                if (Time.time - stuckT > 3f)
                {   // W held and not 0.3 m moved in 3 s: a jump, then a way round
                    if (Flat(me - stuckAt).magnitude < 0.3f && GateInput.Down(Key.W))
                    {
                        stuck30++; stuckHere++;
                        var on = Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.75f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl)).Select(c => $"{(c.transform.parent ? c.transform.parent.name : "")}/{c.name}").Distinct().Take(5);
                        Say($"  STUCK ({stuck30}) in '{phase30}' at ({me.x:0.0}, {me.z:0.0}), {dist:0.0} m from the point: touching [{string.Join(" | ", on)}]; rise ahead at 0.5/1/2 m {r.GroundY(me.x + h.x * 0.5f, me.z + h.z * 0.5f) - me.y:0.00}/{r.GroundY(me.x + h.x, me.z + h.z) - me.y:0.00}/{r.GroundY(me.x + h.x * 2f, me.z + h.z * 2f) - me.y:0.00} m");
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
        // COREHOME-1: a player's bursts: the eye when its collider is up (one hit kills), the crosshair within the target's own size,
        // and the trigger let go while the spread blooms (it settles in a quarter second); reload when the magazine is empty
        static int shots40, held40;
        static void Shoot40(FollowCamera cam, LoopGun gun, int k, float bd)
        {
            var rig = Rig30; var tgt = rig.Pos[k] + Vector3.up * (rig.BellyM + rig.BodyM.z * 0.5f); bool eye = false;
            int nh = Physics.OverlapSphereNonAlloc(tgt, 1.2f, eye30, ~0, QueryTriggerInteraction.Collide); float eb = 9f;
            for (int q = 0; q < nh; q++) if (eye30[q].name == "eye") { float de = (eye30[q].bounds.center - tgt).sqrMagnitude; if (de < eb) { eb = de; tgt = eye30[q].bounds.center; eye = true; } }
            float dist = Mathf.Max(1f, Vector3.Distance(cam.transform.position, tgt)), half = eye ? 0.1f : 0.2f;
            float tol = Mathf.Clamp(Mathf.Atan2(half, dist) * Mathf.Rad2Deg, 0.25f, 6f);
            bool on = Aim30(cam, tgt, tol); bool can = gun && gun.enabled && gun.Ready;
            bool fire = on && can && gun.InMag > 0 && gun.Bloom < Mathf.Max(0.3f, tol * 0.8f) && SeesNow30(tgt, null);
            GateInput.Mouse(fire); if (fire) shots40++; else if (on) held40++;
            GateInput.Hold(Key.R, can && gun.InMag == 0 && gun.RifleMags > 0 && !gun.Reloading && Time.frameCount % 12 < 4);
        }
        // COREHOME-1: the wall breaker. Its shell takes a twelfth of a round; the vent on its brow opens (glows, whines) only in the
        // wind-up and when it is stunned after a crash. A player sees the big machine and its glow: shoot the vent then, never the shell
        static int ventShots40; const float quietS30 = 20f;
        static bool Breaker30Any() { foreach (var b in SwarmBreaker.All) if (b && b.Now != SwarmBreaker.State.Dead) return true; return false; } // the truth, for the log only
        static SwarmBreaker Breaker30(Vector3 at, float within)
        {
            SwarmBreaker best = null; float bd = within;
            foreach (var b in SwarmBreaker.All) { if (!b || b.Now == SwarmBreaker.State.Dead) continue; float d = Flat(b.transform.position - at).magnitude; if (d < bd && Knows30(b.transform.position + Vector3.up * 1.2f, b.transform, d)) { bd = d; best = b; } }
            return best;
        }
        static Transform Vent30(SwarmBreaker b) { foreach (var t in b.GetComponentsInChildren<Transform>()) if (t.name == "eye") return t; return null; }
        static bool ShootVent30(FollowCamera cam, LoopGun gun, SwarmBreaker b)
        {
            var v = Vent30(b); if (!v || b.Glow < 0.3f) return false;
            float dist = Mathf.Max(1f, Vector3.Distance(cam.transform.position, v.position)), tol = Mathf.Clamp(Mathf.Atan2(0.15f, dist) * Mathf.Rad2Deg, 0.25f, 6f);
            bool on = Aim30(cam, v.position, tol); bool can = gun && gun.enabled && gun.Ready;
            bool fire = on && can && gun.InMag > 0 && gun.Bloom < Mathf.Max(0.3f, tol * 0.8f) && SeesNow30(v.position, b.transform);
            GateInput.Mouse(fire); if (fire) ventShots40++;
            GateInput.Hold(Key.R, can && gun.InMag == 0 && gun.RifleMags > 0 && !gun.Reloading && Time.frameCount % 12 < 4);
            return true;
        }
        static void Shoot30(FollowCamera cam, LoopGun gun, int k, float bd)
        {
            if (Home30) { Shoot40(cam, gun, k, bd); return; }
            var rig = Rig30; var tgt = rig.Pos[k] + Vector3.up * (rig.settings.bellyM + rig.settings.bodyM.z * 0.5f);
            int nh = Physics.OverlapSphereNonAlloc(tgt, 1.0f, eye30, ~0, QueryTriggerInteraction.Collide); float eb = 9f; // the eye (one hit kills) when its collider is up
            for (int q = 0; q < nh; q++) if (eye30[q].name == "eye") { float de = (eye30[q].bounds.center - tgt).sqrMagnitude; if (de < eb) { eb = de; tgt = Vector3.Lerp(tgt, eye30[q].bounds.center, 0.7f); } }
            bool on = Aim30(cam, tgt, bd < 4f ? 6f : 3f); bool can = gun && gun.enabled && gun.Ready;
            GateInput.Mouse(on && can && gun.InMag > 0);
            GateInput.Hold(Key.R, can && gun.InMag == 0 && gun.RifleMags > 0 && !gun.Reloading && Time.frameCount % 12 < 4);
        }
        // F on a piece of wood as a player does it: beside it, the crosshair on it, F
        static bool took30; static string take30Note = "";
        static bool PileTrace30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwPileTrace") >= 0; // PILE trace (test only): what F meets and what the game says
        static string Piece30(WoodPiece q) { if (q == null) return "nothing"; var cam = T.Camera; var me = T.Player.transform.position; return $"#{q.Id} '{q.Name}' ({q.Kind}) {q.Len:0.00} m x {q.Cm:0} cm, {q.Kg:0.0} kg, fixed {q.Fixed}, held {q.Held}, hot {q.AnyHot}; its middle {Flat(q.Mid - me).magnitude:0.00} m from him, {q.Mid.y - me.y:+0.00;-0.00} m up, {Vector3.Angle(cam.transform.forward, q.Mid - cam.transform.position):0.0} deg off the view; ends ({q.A.x:0.00}, {q.A.y:0.00}, {q.A.z:0.00}) to ({q.B.x:0.00}, {q.B.y:0.00}, {q.B.z:0.00})"; }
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
                if (PileTrace30) Say($"  PILE side {ang:0}: wanted {Piece30(p)} | the crosshair's piece {Piece30(rig.Aimed)} (direct {rig.AimedDirect}); the aim point {Flat(rig.AimPoint - T.Player.transform.position).magnitude:0.00} m from him");
                if (rig.Aimed != p) { take30Note += $"[{ang:0}: the crosshair is on {(rig.Aimed != null ? rig.Aimed.Name + " " + rig.Aimed.Len.ToString("0.0") + " m" : "nothing")}] ";
                    if (PileTrace30 && ang == -120f && rig.Aimed != null) { var other = rig.Aimed; yield return GateInput.Tap(Key.F); yield return Seconds(0.3f); Say($"  PILE F on the crosshair's piece anyway: the game said '{rig.LastSay}'; in the hands: {(rig.Hands.Count > 0 ? Piece30(rig.Hands[rig.Hands.Count - 1]) : "nothing")}; dragged {(rig.Dragged != null ? rig.Dragged.Name : "nothing")}; the wanted log now {Piece30(p)}"); if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else if (rig.Hands.Count > 0) yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); Say($"  PILE put it back down: '{rig.LastSay}'"); }
                    continue; }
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
            int guarded = 0;
            for (int tries = 0; tries < 4 && !ms.Searched && !Dead30; tries++)
            {
                if (Home30) yield return Guard30(28f);
                var by = ms.At + Quaternion.Euler(0f, tries * 90f, 0f) * Flat(pl.position - ms.At).normalized * 1.2f; by.y = pl.position.y;
                yield return Go30(by, 0.5f, 45f, false, false, Home30 ? () => Near30(25f) : (System.Func<bool>)null);
                if (Home30 && go30Why == "stopped" && guarded < 6) { guarded++; tries--; continue; }
                yield return GateInput.LookAt(cam, ms.At, 2f, 200); yield return Seconds(0.2f);
                GateInput.Hold(Key.F, true); float th = Time.time; while (Time.time - th < S.searchHoldS + 1.0f && !ms.Searched) { Aim30(cam, ms.At, 2f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.4f);
                if (!ms.Searched) Say($"  search try {tries + 1} for {what}: not searched; he is {Flat(pl.position - ms.At).magnitude:0.0} m from it ({pl.position.y - ms.At.y:+0.0;-0.0} m in height), reach {S.searchReachM:0.0} m; aimed {(search.InAim() == ms ? "yes" : "no")}; {go30Why}");
            }
            Say($"  {what}: '{ms.Row.name}', {Flat(ms.At - CrashWatchRig.I.SpawnAt).magnitude:0} m from the wake spot; the search took {Time.time - t2:0} s; found: '{ms.Got}'");
        }
        static void End30(string how, string detail)
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false); SnowEnd30();
            int run = (int)ArgF(System.Environment.GetCommandLineArgs(), "-cwRun", 0f);
            Say($"RESULT cw30 seed {T.Seed}{(run > 0 ? $" run {run}" : "")}: {how}{(detail.Length > 0 ? " (" + detail + ")" : "")}; {fails22} FAILED; stuck {stuck30} times; walked {walked30:0} m");
            System.IO.File.AppendAllText(outDir + "../../sleeper1/walk_runs.txt", $"{System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} | seed {T.Seed} run {run} | {how} | {detail} | red lines {fails22} | stuck {stuck30} | walked {walked30:0} m\n");
            GateInput.End(); Done(fails22 > 0 ? 1 : 0);
        }
        // he is dying: wait for the wake, write the death, end the run
        static IEnumerator Died30(SwarmSleeper sl, LoopInventory inv, bool carried)
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false); SnowEnd30();
            var r = CrashWatchRig.I; var pl = T.Player.transform; var at = pl.position; Nearest30(at, out float bd); var rig = Rig30; int alive = rig ? rig.Alive : 0;
            string cause = cb30.Cause ?? ""; float t = Time.time; while (cb30.Deaths == deaths30 && Time.time - t < 25f) { if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? ""; yield return null; }
            if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? "no cause given";
            yield return Seconds(2f); var rc = RaidClock.I;
            Say($"DIED in '{phase30}': cause '{cause}'; where: ({at.x:0}, {at.z:0}), {Flat(at - r.SpawnAt).magnitude:0} m from the crash, {Flat(at - sl.transform.position).magnitude:0} m from the sleeper; the nearest machine was {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}, {alive} alive; warmth {cb30.Warmth:0} after the wake");
            Say($"  after the wake: he stands {Flat(pl.position - r.SpawnAt).magnitude:0} m from the crash; the raid clock {(rc && rc.Running ? "STILL RUNS" : "is not running")}; the sleeper: thaw {sl.Thaw:0.00}, taken {sl.Taken}, the core on the snow {sl.Dropped}; core rows in the pack {inv.Inv.CountOf("core")}; the pack holds {inv.Inv.Total} things");
            Check22(!(rc && rc.Running), "his death ends the raid clock");
            if (carried) Check22(inv.Inv.CountOf("core") == 0 && sl.Dropped, $"he died carrying the core: it lies on the snow ({sl.Dropped}) and the pack row is gone ({inv.Inv.CountOf("core")} left)");
            End30("DEAD", $"in '{phase30}': {cause}");
        }

        // ===== COREHOME-1: from the lit fire to home, as a player plays it =====
        static float TopY30(SwarmSleeper sl) => sl.transform.position.y + sl.settings.blockM.y;
        static bool OnTop30(SwarmSleeper sl) { var p = T.Player.transform.position; var lp = sl.transform.InverseTransformPoint(p); return p.y > TopY30(sl) - 0.4f && Mathf.Abs(lp.x) < sl.settings.blockM.x * 0.5f + 0.3f && Mathf.Abs(lp.z) < sl.settings.blockM.z * 0.5f + 0.3f; }
        static int climbs30, climbTries30, falls30;
        // up onto the block: from behind it (away from the fire), facing it, W held, Space; then a few steps to the place by the ammo box
        static IEnumerator Climb30(SwarmSleeper sl)
        {
            var r = CrashWatchRig.I; var cam = T.Camera; var pl = T.Player.transform; var c = sl.transform.position; var fwd = sl.transform.forward; var side = sl.transform.right;
            float hz = sl.settings.blockM.z * 0.5f + 0.2f, hx = sl.settings.blockM.x * 0.5f + 0.2f;
            Vector3[] from = { c - fwd * (hz + 0.7f), c - fwd * (hz + 0.7f) + side * 0.8f, c - side * (hx + 0.7f), c - fwd * (hz + 0.7f) - side * 0.8f };
            for (int i = 0; i < from.Length * 2 && !OnTop30(sl) && !Dead30; i++)
            {
                if (Near30(6f)) { yield return Guard30(10f, 15f); continue; }
                climbTries30++; var at = from[i % from.Length]; at.y = r.GroundY(at.x, at.z); var face = c + (at - c) * 0.2f; face.y = TopY30(sl) - 0.3f;
                yield return Go30(at, 0.35f, 15f, false); yield return GateInput.LookAt(cam, face, 2f, 150);
                GateInput.Hold(Key.W, true); yield return Seconds(0.25f); yield return GateInput.Tap(Key.Space);
                float t = Time.time; while (!OnTop30(sl) && Time.time - t < 4.5f && !Dead30) { Aim30(cam, face, 5f); yield return null; }
                GateInput.Hold(Key.W, false); yield return Seconds(0.6f);
                Say($"  climb try {climbTries30}: from the {(i % from.Length == 2 ? "left side" : "back")}, he is {(OnTop30(sl) ? "ON TOP" : "not up")}: feet {pl.position.y - sl.transform.position.y:0.00} m over the block's foot (its top {sl.settings.blockM.y:0.0} m), {Flat(pl.position - c).magnitude:0.0} m from its middle");
            }
            if (!OnTop30(sl)) yield break;
            climbs30++;
            var stand = StandAt30(sl);
            for (int k = 0; k < 3 && OnTop30(sl) && Flat(pl.position - stand).magnitude > 0.4f; k++) yield return Go30(stand, 0.3f, 5f, false);
        }
        static Vector3 StandAt30(SwarmSleeper sl) { var p = sl.transform.position + sl.transform.right * (sl.settings.blockM.x * 0.5f - 0.25f) - sl.transform.forward * 0.2f; p.y = TopY30(sl); return p; }
        static IEnumerator HomeRest30(SwarmSleeper sl, LoopInventory inv, GazeRig g, LoopGun gun, CrashWatchPatrol pat, string forced, float tStart)
        {
            var r = CrashWatchRig.I; var cam = T.Camera; var pl = T.Player.transform; var sp = r.SpawnAt; var fwd = sl.transform.forward; var side = sl.transform.right; var fs = sl.FireSpot;
            var rig = Rig30; var life = rig ? rig.GetComponent<SwarmLife>() : null; CrashWatchPatrol.SleeperBox box = null; foreach (var b in pat.Boxes) if (b.By == sl) box = b;
            int found = 0; g.OnFound += _ => found++;
            float Kw() { float k = 0f; foreach (var gr in W.W.Groups) if (Flat(gr.At - fs).magnitude < 1.8f) k += gr.Kw; return k; }
            int kills0 = rig ? rig.Kills : 0, shots0 = gun.RifleShots, bites0 = life ? life.Bites : 0, beats0 = pat.BoxBeats;
            string Line(float t0) { var rc = RaidClock.I; Nearest30(pl.position, out float bd); return $"thaw {sl.Thaw:0.00}, face {sl.FaceC:0} C, fire {Kw():0.0} kW (lit {sl.FireLit}); raid clock {(rc && rc.Running ? "on" : "off")}, wave {(rc ? rc.Wave : 0)}/{(rc ? rc.Waves : 0)}; alive {(rig ? rig.Alive : 0)}, killed {(rig ? rig.Kills - kills0 : 0)}, nearest {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}; he is {(OnTop30(sl) ? "on top" : "on the ground")} ({pl.position.y - sl.transform.position.y:+0.00;-0.00} m); health {cb30.Health:0}, warmth {cb30.Warmth:0}; rifle {gun.InMag}+{gun.RifleMags}, the box {(box != null ? box.Rifle.ToString() : "none")} left; bites {(life ? life.Bites - bites0 : 0)}; gaze {g.State}; it is {O.Clock.Face}"; }

            // ===== 7b. the fire fed from the sleeper's log pile, while he warms by it =====
            phase30 = "feeding the fire from the pile"; float tFeed = Time.time; int fedP = 0, failP = 0; float warmF = cb30.Warmth;
            for (int n = 0; n < 8 && fedP < 4 && failP < 1 && !Dead30 && Time.time - tFeed < 30f; n++)
            {
                if (Near30(30f)) { Say($"  pile: a machine within 30 m, up onto the block"); break; } // the raid is here: up onto the block
                var log = W.W.Pieces.Where(p => p.Kind == "log" && !p.AnyHot && !p.Held && !p.AllAsh && Flat(p.Mid - fs).magnitude > 1.0f && Flat(p.Mid - fs).magnitude < 5f).OrderBy(p => Flat(p.Mid - pl.position).magnitude).FirstOrDefault();
                if (log == null) { Say($"  no cold log within 5 m of the fire"); break; }
                yield return Take30(log); if (!took30) { failP++; Say($"  pile: could not take the {log.Name}: {take30Note}"); continue; }
                yield return Go30(fs + Flat(pl.position - fs).normalized * 1.4f, 0.5f, 10f, false);
                yield return GateInput.LookAt(cam, fs + Vector3.up * 0.15f, 1.5f, 120);
                if (PileTrace30) { string gs = ""; foreach (var gr in W.W.Groups) if (gr.Kw > 0f && Flat(gr.At - fs).magnitude < 4f) gs += $"[a fire group {gr.Kw:0.0} kW, {Flat(W.AimPoint - gr.At).magnitude:0.00} m from the aim point] "; Say($"  PILE feed: he stands {Flat(pl.position - fs).magnitude:0.00} m from the fire's middle; the aim point {Flat(W.AimPoint - pl.position).magnitude:0.00} m from him, {Flat(W.AimPoint - fs).magnitude:0.00} m from the fire's middle; the reach to lay on a fire {GE.Survival.FireScene.ArmfulSettings.Live.feedReachM:0.0} m; {gs}; key {(W.Dragged == log ? "F (dragged)" : "Q (in the arms)")}; in the arms {Piece30(log)}"); }
                yield return GateInput.Tap(W.Dragged == log ? Key.F : Key.Q); yield return Seconds(0.5f);
                if (PileTrace30) Say($"  PILE feed answer: '{W.LastSay}'; the log now {Flat(log.Mid - fs).magnitude:0.00} m from the fire's middle");
                if (W.LastSay.Contains("on the fire") || Flat(log.Mid - fs).magnitude < 0.8f) fedP++; else { failP++; Say($"  pile feed failed: '{W.LastSay}'; the log lies {Flat(log.Mid - fs).magnitude:0.0} m from the fire"); }
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            Say($"  fed {fedP} logs from the pile in {Time.time - tFeed:0} s (failed {failP}); warmth {warmF:0} to {cb30.Warmth:0}; {Line(tFeed)}");

            // ===== 8. the raid, held from the top of the block =====
            phase30 = "climbing onto the sleeper"; float tRaid = Time.time;
            yield return Climb30(sl);
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            Check22(OnTop30(sl), $"8: he climbs onto the sleeper's block by W and Space ({climbTries30} tries, {Time.time - tRaid:0} s); {Line(tRaid)}");
            if (!OnTop30(sl)) { End30("FAULT", "could not climb onto the sleeper"); yield break; }
            float tTop = Time.time; int bitesTop0 = life ? life.Bites : 0; float hpTopLow = cb30.Health; int shotsAll0 = gun.RifleShots;
            phase30 = "the raid, on top of the sleeper"; float logT = Time.time, hpLow = cb30.Health, warmLow = cb30.Warmth, foundAt = -1f; int aliveMax = 0;
            while (!Dead30 && !sl.Thawed && Time.time - tRaid < 600f)
            {
                if (found > 0 && foundAt < 0f) foundAt = Time.time - tRaid; if (rig) aliveMax = Mathf.Max(aliveMax, rig.Alive); hpLow = Mathf.Min(hpLow, cb30.Health); warmLow = Mathf.Min(warmLow, cb30.Warmth);
                if (Time.time - logT > 20f) { logT = Time.time; Say($"  raid {Time.time - tRaid:0} s: {Line(tRaid)}"); }
                if (!OnTop30(sl)) { falls30++; GateInput.Mouse(false); Say($"  OFF THE TOP at raid {Time.time - tRaid:0} s: {Line(tRaid)}"); yield return Climb30(sl); if (!OnTop30(sl)) break; continue; }
                { var br = Breaker30(pl.position, 60f); if (br && ShootVent30(cam, gun, br)) { yield return null; continue; } }
                int k = Nearest30(pl.position, out float bd);
                if (k >= 0 && bd < 45f) { Shoot30(cam, gun, k, bd); yield return null; continue; }
                GateInput.Mouse(false); GateInput.Hold(Key.R, false);
                var stand = StandAt30(sl); if (Flat(pl.position - stand).magnitude > 0.6f) { yield return Go30(stand, 0.3f, 4f, false); continue; }
                yield return null;
            }
            GateInput.Mouse(false); GateInput.Hold(Key.R, false);
            Say($"  the raid: found {(foundAt >= 0f ? foundAt.ToString("0") + " s" : "NEVER")} after the climb began; most alive {aliveMax}; killed {(rig ? rig.Kills - kills0 : 0)} with {gun.RifleShots - shots0} rounds; bites {(life ? life.Bites - bites0 : 0)}; magazines from the box {pat.BoxBeats - beats0}; trigger pulled {shots40} frames, held back for the spread {held40} frames; lowest health {hpLow:0}, lowest warmth {warmLow:0}; off the top {falls30} times");
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            Check22(sl.Thawed, $"8: he holds on the block until the ice is off: {Time.time - tRaid:0} s; {Line(tRaid)}");
            if (!sl.Thawed) { End30("FAULT", "the thaw did not finish in 10 minutes"); yield break; }
            yield return Seconds(0.3f);
            Check22(sl.BlastT > 0f, $"8: the last pulse is the blast (killed {sl.BlastKilled}, thrown {sl.BlastThrown}); gaze {g.State}; {(rig ? rig.Alive : 0)} alive after it");

            // ===== 9. what is left, cleared from the top; warm at the fire =====
            // he leaves on what a player has: no machine or breaker seen or heard for quietS30, then a look all the way round from the
            // top finds none. The game gives no raid-over sign to the player (RaidClock.End only writes the log), so there is none to use
            phase30 = "clearing what is left, on top"; float tClear = Time.time; logT = Time.time; float lastKnown = Time.time; int looks = 0;
            while (!Dead30 && Time.time - tClear < 300f && (gun.InMag + gun.RifleMags > 0 || (box != null && box.Rifle > 0)))
            {
                if (Time.time - logT > 20f) { logT = Time.time; Say($"  clearing {Time.time - tClear:0} s: quiet {Time.time - lastKnown:0} s; {Line(tRaid)}"); }
                if (!OnTop30(sl)) { falls30++; GateInput.Mouse(false); yield return Climb30(sl); if (!OnTop30(sl)) break; continue; }
                var brk = Breaker30(pl.position, 150f); if (brk) lastKnown = Time.time;
                if (brk && ShootVent30(cam, gun, brk)) { yield return null; continue; }
                int k = Nearest30(pl.position, out float bd); if (k >= 0) lastKnown = Time.time;
                if (k >= 0 && bd < 60f) { Shoot30(cam, gun, k, bd); yield return null; continue; }
                GateInput.Mouse(false); GateInput.Hold(Key.R, gun.InMag < 30 && gun.RifleMags > 0 && !gun.Reloading && Time.frameCount % 12 < 4);
                if (Time.time - lastKnown >= quietS30)
                {
                    // the look round: eight headings, a little below the horizon, a second on each
                    looks++; bool any = false; var eyeP = cam.transform.position;
                    for (int h = 0; h < 8 && !any && !Dead30; h++)
                    {
                        float a = h * 45f * Mathf.Deg2Rad; var lookAt = eyeP + new Vector3(Mathf.Sin(a), -0.15f, Mathf.Cos(a)) * 30f;
                        yield return GateInput.LookAt(cam, lookAt, 0.8f, 120); yield return Seconds(0.25f);
                        if (Nearest30(pl.position, out _) >= 0 || Breaker30(pl.position, 150f)) any = true;
                    }
                    if (!any) { Say($"  the look round {looks}: nothing seen or heard after {Time.time - lastKnown:0} s quiet; he takes the core (the truth: {(rig ? rig.Alive : 0)} alive, breaker {(Breaker30Any() ? "ALIVE" : "dead or none")}, the raid table {(RaidClock.I && RaidClock.I.Running ? $"wave {RaidClock.I.Wave}/{RaidClock.I.Waves}" : "ended")})"); break; }
                    Say($"  the look round {looks}: something seen; he stays"); lastKnown = Time.time;
                }
                yield return null;
            }
            GateInput.Mouse(false); GateInput.Hold(Key.R, false);
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            { var bl = Breaker30(pl.position, 1e4f); Say($"  cleared in {Time.time - tClear:0} s: {Line(tRaid)}; the breaker: {(bl ? $"ALIVE {Flat(bl.transform.position - pl.position).magnitude:0} m off, {bl.Now}, hp {bl.Hp:0}, crashes {bl.Crashes}" : "dead or none")}; rounds at its vent {ventShots40}"); }
            float tWarm = Time.time; while (!Dead30 && cb30.Warmth < 95f && Time.time - tWarm < 150f) { int k = Nearest30(pl.position, out float bd); if (k >= 0 && bd < 60f && OnTop30(sl)) Shoot30(cam, gun, k, bd); else GateInput.Mouse(false); yield return null; }
            GateInput.Mouse(false);
            Say($"  warmed at the fire {Time.time - tWarm:0} s: warmth {cb30.Warmth:0}, fire {Kw():0.0} kW, it is {O.Clock.Face}");

            // ===== 10. the core, from the top =====
            phase30 = "taking the core"; float tTake = Time.time;
            for (int tries = 0; tries < 6 && !sl.Taken && !Dead30; tries++)
            {
                if (!OnTop30(sl)) yield return Climb30(sl);
                var st = sl.transform.position - fwd * 0.3f + side * (tries % 2 == 0 ? 0.3f : -0.3f); st.y = TopY30(sl); if (OnTop30(sl)) yield return Go30(st, 0.3f, 4f, false);
                yield return GateInput.LookAt(cam, sl.CorePos, 1.5f, 120);
                GateInput.Hold(Key.F, true); float t = Time.time; while (!sl.Taken && !Dead30 && Time.time - t < sl.settings.takeHoldS + 1.5f) { Aim30(cam, sl.CorePos, 1.5f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.2f);
                if (!sl.Taken) Say($"  take try {tries + 1}: not taken; {Flat(pl.position - sl.CorePos).magnitude:0.0} m from the core (within {sl.settings.takeM:0.0}), aimed {sl.Aimed}, held {sl.TakeHold:0.00} s; on top {OnTop30(sl)}");
            }
            if (Dead30) { yield return Died30(sl, inv, sl.Taken); yield break; }
            Say($"  ON TOP: {Time.time - tTop:0} s on the block (climb to the core); bites up there {(life ? life.Bites - bitesTop0 : 0)}; health {cb30.Health:0} now; rounds fired from the top {gun.RifleShots - shotsAll0}; the rifle {gun.InMag}+{gun.RifleMags}, the box {(box != null ? box.Rifle : 0)} left");
            Check22(sl.Taken && inv.Inv.CountOf("core") == 1, $"9: hold F takes the core from the top of the block ({Time.time - tTake:0} s; {inv.Inv.CountOf("core")} row in the pack, on his back {sl.CarriedShown})");
            if (!sl.Taken) { End30("FAULT", "the core could not be taken"); yield break; }
            Shot("4_core_taken", pl.position + fwd * 4f + side * 2f + Vector3.up * 2f, pl.position + Vector3.up * 1f, $"{forced}COREHOME: the core taken, on his back"); yield return Seconds(0.2f);

            // ===== 11. home, the way he came, fighting what comes =====
            phase30 = "the walk home with the core"; float tRun = Time.time, wRun = walked30, warmR = cb30.Warmth, hpR = cb30.Health; int stuckR = stuck30, bitesR = life ? life.Bites : 0, fightsR = 0, alive0 = rig ? rig.Alive : 0; float walkLog = Time.time;
            var back = sl.transform.position - fwd * 4.5f; back.y = r.GroundY(back.x, back.z); yield return Go30(back, 1.0f, 20f, false);
            var wk = T.Player; float deepR = 0f, wetR = 0f, walkedH = 0f, nextMark = 50f; Vector3 lastH = pl.position;
            Say($"  WARMTH 0 m: warmth {cb30.Warmth:0}, health {cb30.Health:0}, 0 s since the core, speed {wk.Speed:0.0} m/s");
            // the way he came: his own footsteps from the walk out (every 6 m), in reverse; the nearest one ahead of him first
            var way = new List<Vector3>(crumbs30); way.Reverse(); way.Add(sp); int wi = 0; { float bd = 1e9f; for (int i = 0; i < way.Count; i++) { float d = Flat(way[i] - pl.position).magnitude; if (d < bd) { bd = d; wi = i; } } }
            Say($"  home by his own footsteps: {crumbs30.Count} points from the walk out, starting at the {wi + 1}th, {Flat(way[wi] - pl.position).magnitude:0} m off");
            if (SnowTrace30) Say($"  SNOWPT on the way home: crumb 9, 15, 21, 43 are footsteps {crumbs30.Count - 9}, {crumbs30.Count - 15}, {crumbs30.Count - 21}, {crumbs30.Count - 43} of {way.Count}");
            float slowLog = -9f; System.Func<bool> homeStop = () => { if (Time.time - slowLog >= 1f) { slowLog = Time.time; var mbS = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; var vS = wk.FlatVelocity; var toS = Flat(way[Mathf.Min(wi, way.Count - 1)] - pl.position); var fS = Flat(T.Camera.transform.forward); Say($"  SLOW {Time.time - tRun:0} s, footstep {wi + 1}/{way.Count} {toS.magnitude:0.0} m off: speed {wk.Speed:0.00}; heading off the footstep {(vS.sqrMagnitude > 0.01f ? Vector3.Angle(vS, toS) : -1f):0} deg, view off the walk {(vS.sqrMagnitude > 0.01f ? Vector3.Angle(vS, fS) : -1f):0} deg" + (mbS ? $"; shares: snow {mbS.SnowShare:0.00} (loose {mbS.Loose:0.00} m, sunk {mbS.Sunk:0.00}), wind {mbS.WindShare:0.00} (headwind {mbS.Headwind:0.0}), load {mbS.LoadShare:0.00} ({wk.CarriedKg:0.0} kg), wade {mbS.WadeShare:0.00}, all {mbS.SpeedShare:0.00}; slope {mbS.SlopeDeg:0} deg; held (cold/health) {wk.HeldSpeedShare:0.00}; sprinting {mbS.Sprinting}, stamina {mbS.Stamina:0}/{mbS.Top:0}, exhausted {mbS.Exhausted}; hands {mbS.Hands}, refused {mbS.Refused}, scramble {mbS.Scramble}, sliding {mbS.Sliding}; warmth {cb30.Warmth:0}, health {cb30.Health:0}" : "")); } walkedH += Flat(pl.position - lastH).magnitude; lastH = pl.position; if (walkedH >= nextMark) { Say($"  WARMTH {nextMark:0} m: warmth {cb30.Warmth:0}, health {cb30.Health:0}, {Time.time - tRun:0} s since the core, speed {wk.Speed:0.0} m/s"); nextMark += 50f; } deepR = Mathf.Max(deepR, wk.WaterHere); wetR = Mathf.Max(wetR, wk.Wet); if (Time.time - walkLog > 30f) { walkLog = Time.time; Nearest30(pl.position, out float b0); var mbH = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; Say($"  home {Time.time - tRun:0} s: {Flat(pl.position - sp).magnitude:0} m to go (footstep {wi + 1} of {way.Count}); warmth {cb30.Warmth:0}, health {cb30.Health:0}, stamina {(mbH ? mbH.Stamina : 0f):0}, speed {wk.Speed:0.0}; wet {wk.Wet:0.00}; alive {(rig ? rig.Alive : 0)}, nearest {(b0 > 1e8f ? "none" : b0.ToString("0") + " m")}; gaze {g.State}; it is {O.Clock.Face}"); } return Near30(25f); };
            while (!Dead30 && Time.time - tRun < 900f && wi < way.Count)
            {
                if (Flat(pl.position - sp).magnitude <= 8f) { wi = way.Count - 1; go30Ok = true; break; } // home: the crash camp
                // the furthest footstep ahead within 12 m (up to 8 ahead): his own loops and zig-zags around the wreck fall away
                for (int j = Mathf.Min(way.Count - 1, wi + 8); j > wi; j--) if (Flat(way[j] - pl.position).magnitude < 12f) { wi = j; break; }
                bool last = wi == way.Count - 1;
                yield return Go30(way[wi], last ? 6f : 2.5f, Mathf.Min(60f, 900f - (Time.time - tRun)), true, false, () => homeStop() || Flat(pl.position - sp).magnitude <= 8f);
                if (go30Why == "stopped") { if (Near30(25f)) { fightsR++; yield return Guard30(28f); } continue; }
                if (!go30Ok && !Dead30) Say($"  home: footstep {wi + 1} of {way.Count} not reached ({go30Why}); on to the next");
                if (last && go30Ok) break;
                wi++;
            }
            go30Ok = Flat(pl.position - sp).magnitude <= 10f; if (!go30Ok && go30Why == "") go30Why = $"{Flat(pl.position - sp).magnitude:0} m from the crash";
            Say($"  home: the deepest water {deepR:0.00} m, wettest {wetR:0.00}");
            if (Dead30) { Say($"  on the walk home: {walked30 - wRun:0} m in {Time.time - tRun:0} s; warmth {warmR:0} at the start"); yield return Died30(sl, inv, true); yield break; }
            bool home = go30Ok && inv.Inv.CountOf("core") == 1;
            Check22(home, $"10: he walks home with the core: {walked30 - wRun:0} m in {Time.time - tRun:0} s, stuck {stuck30 - stuckR} times, {fightsR} fights, bitten {(life ? life.Bites - bitesR : 0)} times; warmth {warmR:0} to {cb30.Warmth:0}, health {hpR:0} to {cb30.Health:0}; {alive0} alive at the take, {(rig ? rig.Alive : 0)} now; it is {O.Clock.Face}{(home ? "" : "; NOT home: " + go30Why)}");
            Shot("5_home", pl.position - Flat(sp - pl.position).normalized * 5f + Vector3.up * 2.5f, pl.position + Vector3.up * 1f, $"{forced}COREHOME: back at the crash with the core"); yield return Seconds(0.2f);
            Say($"  the whole trip took {Time.time - tStart:0} s of play ({(Time.time - tStart) / 60f:0.0} minutes); it is {O.Clock.Face}; warmth {cb30.Warmth:0}, health {cb30.Health:0}; the rifle {gun.InMag}+{gun.RifleMags} left, {gun.RifleShots} rounds fired in all; guards {guards30} ({guardS30:0} s), climbs {climbs30} ({climbTries30} tries), off the top {falls30}; walked {walked30:0} m");
            End30(home ? "HOME with the core" : "FAULT", home ? forced.Trim() : "the walk home: " + go30Why);
        }

        // ===== NIGHT IN THE HULL (Lead 12-25, test only: -cwHullNight with -cwNight) =====
        // He waits out the night at the hull fire the game lays, feeds it with wood he takes and carries himself, and leaves when he sees first light:
        // the brightness of his own view out of the hull (his camera, rendered small) rises well over the night's darkest. No clock change, no skipped time.
        static bool HullNight30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHullNight") >= 0;
        static float Lum30(Camera cam, string save = null)
        {
            const int Wd = 320, Ht = 180; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            // the bright part of what he sees (the sky or lit snow through the opening): the brightest 1% of the frame, the HUD's words left out (top band, lower left)
            var px = tex.GetPixels(); var lv = new List<float>(); for (int y = (int)(Ht * 0.20f); y < (int)(Ht * 0.88f); y++) for (int x = (int)(Wd * 0.32f); x < (int)(Wd * 0.95f); x++) { var c = px[y * Wd + x]; lv.Add(0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b); }
            lv.Sort(); float sum = lv.Count > 0 ? lv[(int)(lv.Count * 0.99f)] * Wd * Ht : 0f;
            if (save != null) { try { var dir = System.Environment.GetEnvironmentVariable("CH_VIEWS"); if (!string.IsNullOrEmpty(dir)) { System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, save + ".png"), tex.EncodeToPNG()); } } catch { } }
            Object.DestroyImmediate(tex); return sum / (Wd * Ht);
        }
        // a walk that stops for a machine he sees or hears within 28 m and fights it, as every other walk of his does, then goes on
        static IEnumerator GoGuard30(Vector3 to, float within, float maxS)
        {
            float t0 = Time.time;
            while (!Dead30 && Time.time - t0 < maxS)
            {
                yield return Guard30(28f); if (Dead30) yield break;
                yield return Go30(to, within, maxS - (Time.time - t0), false, false, () => Near30(28f));
                if (go30Why != "stopped") yield break;
            }
        }
        // the hull's walls and berms: he goes in and out along the trail he walked in by, and leaves it where a straight line is free
        static readonly List<Vector3> hullTrail30 = new List<Vector3>();
        static string hullWalk30 = "";
        static bool LineFree30(Vector3 a, Vector3 b)
        {   // knee to chest height, the ground and loose wood not counted: walls, berms and wreck parts block
            var pr = T.Player.transform.root; var d = Flat(b - a); if (d.magnitude < 0.05f) return true;
            foreach (float hgt in new[] { 0.7f, 1.3f })
                foreach (var h in Physics.SphereCastAll(a + Vector3.up * hgt, 0.25f, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore))
                {
                    var t = h.collider.transform; if (t.root == pr || t.root.name.StartsWith("Hold") || h.collider is TerrainCollider || t.name.ToLower().Contains("ground") || t.GetComponentInParent<Rigidbody>() != null) continue;
                    return false;
                }
            return true;
        }
        static IEnumerator HullOut30(Vector3 to, float within, float maxS)
        {   // from his place: back along the trail (its last 15 points at most) until the line to the target is free
            int n = hullTrail30.Count, lo = Mathf.Max(0, n - 15), k = lo; bool free = false; for (int i = n - 1; i >= lo; i--) if (LineFree30(hullTrail30[i], to)) { k = i; free = true; break; }
            int walked = 0; for (int i = n - 1; i > k && !Dead30; i--) { if (Flat(T.Player.transform.position - hullTrail30[i]).magnitude < 0.6f) continue; walked++; yield return GoGuard30(hullTrail30[i], 0.5f, 6f); }
            hullWalk30 = $"out: {walked} trail points{(free ? "" : " (no free line found)")}";
            if (!Dead30) yield return GoGuard30(to, within, maxS);
        }
        static IEnumerator HullIn30(Vector3 body, float maxS)
        {   // back to his place: to the trail point nearest his place he can walk to straight, then along the trail
            var me = T.Player.transform.position; int n = hullTrail30.Count, k = -1; for (int i = n - 1; i >= Mathf.Max(0, n - 15); i--) if (LineFree30(me, hullTrail30[i])) { k = i; break; }
            if (k < 0) { float bd = 1e9f; for (int i = 0; i < n; i++) { float d = Flat(hullTrail30[i] - me).magnitude; if (d < bd) { bd = d; k = i; } } }
            int walked = 0; for (int i = Mathf.Max(0, k); i < n && !Dead30; i++) { if (Flat(T.Player.transform.position - hullTrail30[i]).magnitude < 0.6f) continue; walked++; yield return GoGuard30(hullTrail30[i], 0.5f, 6f); }
            hullWalk30 += $", in: {walked} trail points";
            if (!Dead30) yield return GoGuard30(body, 0.4f, maxS);
        }
        // a player takes the piece under his crosshair: he looks at the wood he wants, and takes it if F may (a piece lying on it is as good)
        static WoodPiece took30P;
        static IEnumerator TakeAimed30(WoodPiece want, System.Func<WoodPiece, bool> ok, float maxS)
        {
            took30 = false; took30P = null; take30Note = ""; var cam = T.Camera; var pl = T.Player.transform; float t0 = Time.time;
            if (W.Dragged != null || W.Hands.Count > 0) { took30 = true; took30P = W.Dragged ?? W.Hands[W.Hands.Count - 1]; take30Note = "[already in his hands] "; yield break; }
            for (int tries = 0; tries < 6 && !Dead30 && Time.time - t0 < maxS; tries++)
            {
                if (!W.W.Pieces.Contains(want) || want.Held) { take30Note += "[gone] "; break; }
                var dir = Flat(pl.position - want.Mid); if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward; dir = Quaternion.Euler(0f, tries * 60f, 0f) * dir.normalized;
                if (tries > 0 || Flat(want.Mid - pl.position).magnitude > 1.3f) { var at = want.Mid + dir * 0.9f; at.y = CrashWatchRig.I.GroundY(at.x, at.z); yield return GoGuard30(at, 0.4f, 6f); if (Dead30) yield break; }
                WoodPiece on = null; foreach (var pt in new[] { want.Mid, Vector3.Lerp(want.A, want.B, 0.3f), Vector3.Lerp(want.A, want.B, 0.7f) }) { yield return GateInput.LookAt(cam, pt, 1.2f, 200); yield return Seconds(0.25f); on = W.Aimed; if (on != null) break; }
                string why = "";
                if (on == null || !ok(on) || !W.CanTake(on, out why)) { take30Note += $"[{(on == null ? "nothing" : on.Name)} under the crosshair{(why != "" ? ": " + why : "")}] "; continue; }
                int h0 = W.Hands.Count; yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
                if (W.Dragged != null || W.Hands.Count > h0) { took30 = true; took30P = W.Dragged ?? W.Hands[W.Hands.Count - 1]; if (took30P != on) take30Note += $"[F took the {took30P.Name}, not the {on.Name} aimed] "; yield break; }
                take30Note += $"['{W.LastSay}'] ";
            }
        }
        static IEnumerator HullNightRun30(CrashWatchRig r, LoopInventory inv, GazeRig g)
        {
            phase30 = "the night in the hull"; var cam = T.Camera; var pl = T.Player.transform; var rig = Rig30; var life = rig ? rig.GetComponent<SwarmLife>() : null;
            if (!r.HullNightLaid) { Say("  HULL: the game laid no hull fire tonight; there is no hull night to wait out"); yield break; }
            var body = r.HullBodyAt; var fire = r.HullFireAt; var pileAt = Vector3.zero; int pileN = 0; foreach (var p in r.PileWood) if (W.W.Pieces.Contains(p)) { pileAt += p.Mid; pileN++; }
            if (pileN > 0) pileAt /= pileN; else pileAt = body + Flat(body - fire).normalized * 5f;
            var outDir = Flat(pileAt - body).sqrMagnitude > 0.01f ? Flat(pileAt - body).normalized : Vector3.forward; var outLook = body + outDir * 10f + Vector3.up * (1.6f + 4.7f); // out of the hull, 25 degrees up
            WoodGroup Grp() { WoodGroup best = null; float bd = 1.3f; foreach (var gr in W.W.Groups) { if (gr.Held || (gr.Kw <= 0f && gr.EmberKw <= 0f)) continue; float d = Flat(gr.At - fire).magnitude; if (d < bd) { bd = d; best = gr; } } return best; }
            hullTrail30.Clear(); hullTrail30.Add(pl.position); { var from = pl.position; int n = Mathf.CeilToInt(Flat(body - from).magnitude / 1.0f); for (int i = 1; i < n && !Dead30; i++) { var w = Vector3.Lerp(from, body, i / (float)n); w.y = r.GroundY(w.x, w.z); yield return GoGuard30(w, 0.5f, 15f); hullTrail30.Add(pl.position); } }
            yield return GoGuard30(body, 0.4f, 120f); hullTrail30.Add(pl.position); if (Dead30) yield break;
            Say($"  HULL: the trail in has {hullTrail30.Count} points from {Flat(hullTrail30[0] - body).magnitude:0.0} m off{(go30Ok ? "" : $"; his place not reached ({go30Why}), {Flat(pl.position - body).magnitude:0.0} m off")}");
            var awayF = Flat(body - fire).normalized; var sideF = Vector3.Cross(Vector3.up, awayF); var stockAt = body + awayF * 1.0f; bool stockFree = false;
            foreach (var cand in new[] { body + awayF * 1.0f, body + (awayF + sideF).normalized * 1.0f, body + (awayF - sideF).normalized * 1.0f, body + sideF * 1.0f, body - sideF * 1.0f })
                if (LineFree30(body, cand) && Flat(cand - fire).magnitude >= 2.1f) { stockAt = cand; stockFree = true; break; }
            stockAt.y = r.GroundY(stockAt.x, stockAt.z);
            var lost = new HashSet<WoodPiece>(); // wood his crosshair cannot find: he gives up on it
            bool InStock(WoodPiece p) => !lost.Contains(p) && Flat(p.Mid - stockAt).magnitude < 1.0f && Flat(p.Mid - fire).magnitude > 1.6f;
            bool Cold(WoodPiece p) => p != null && !p.Held && !p.AnyHot && !p.AllAsh && !p.Fixed && p != W.Dragged && p.Kg < 6f;
            {   // the way his eye sees out of the hull: of 24 headings and 3 heights, the one whose line of sight runs farthest before it meets anything
                var eye = cam.Cam.transform.position; var pr = pl.root; float bestD = -1f; Vector3 bestDir = outDir; string seen = "";
                for (int yaw = 0; yaw < 360; yaw += 15) foreach (float pitch in new[] { 8f, 18f, 30f })
                {
                    var dir = Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward; float dd = 80f;
                    foreach (var h in Physics.RaycastAll(eye, dir, 80f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.transform.root != pr && h.distance < dd) { dd = h.distance; }
                    if (dd > bestD) { bestD = dd; bestDir = dir; }
                }
                outLook = eye + bestDir * 10f; Say($"  HULL: his view out: heading {Mathf.Atan2(bestDir.x, bestDir.z) * Mathf.Rad2Deg:0} deg, {Mathf.Asin(bestDir.y) * Mathf.Rad2Deg:0} deg up; the line of sight runs {(bestD >= 80f ? "past 80 m (open sky)" : bestD.ToString("0.0") + " m")}");
            }
            yield return GateInput.LookAt(cam, outLook, 1.0f, 120); yield return Seconds(0.3f);
            float lum0 = Lum30(cam.Cam), lumMin = lum0, tH = Time.time, kgFed = 0f, tFeed = -99f, tFetch = -99f, lastHalf = -1f, minW = 999f, minHp = 999f, outS = 0f, coldOut = 0f;
            int fed = 0, failed = 0, lumUp = 0, trips = 0, bites0 = life ? life.Bites : 0, matches0 = inv.Inv.CountOf(LoopInventory.Match); string came = "", minWAt = "";
            { var gr0 = Grp(); Say($"  HULL start {O.Clock.Face}: he stands {Flat(pl.position - body).magnitude:0.0} m from his place by the hull fire ({r.HullPart}); warmth {cb30.Warmth:0}, health {cb30.Health:0}; the fire's flame {(gr0 != null ? gr0.FlameM : 0f):0.00} m; the pile: {pileN} pieces {Flat(pileAt - body).magnitude:0.0} m off; his stock goes {Flat(stockAt - body).magnitude:0.0} m from his place, {Flat(stockAt - fire).magnitude:0.0} m from the fire{(stockFree ? "" : " (no free spot found: behind him)")}; his view out of the hull: brightness {lum0:0.000}"); }
            while (!Dead30 && Time.time - tH < 2700f)
            {
                if (Near30(28f)) { int k = Nearest30(pl.position, out float bd); came += $"[{O.Clock.Face}: a machine {bd:0} m off, {(rig ? rig.Alive : 0)} alive] "; yield return Guard30(28f); if (Dead30) break; yield return HullIn30(body, 20f); }
                var gr = Grp(); float flame = gr != null ? gr.FlameM : 0f; bool glow = gr != null && gr.EmberKw > 0.01f;
                var stock = W.W.Pieces.Where(p => Cold(p) && InStock(p)).ToList();
                if (flame < 0.42f && stock.Count > 0 && Time.time - tFeed > 10f)
                {   // he feeds from his stock: thin wood when the flame is small, a split log when it holds
                    tFeed = Time.time; bool small = flame < 0.15f;
                    var want = (small ? stock.OrderBy(p => p.Cm) : stock.OrderByDescending(p => p.Kind == "log" ? 1 : 0).ThenByDescending(p => p.Cm)).First();
                    yield return TakeAimed30(want, p => Cold(p) && InStock(p), 12f); if (Dead30) break;
                    if (!took30) { failed++; lost.Add(want); Say($"  HULL {O.Clock.Face}: could not take the {want.Name} from his stock ({Flat(want.Mid - body).magnitude:0.0} m from his place, {want.Mid.y - body.y:0.00} m up): {take30Note}; he gives up on it"); }
                    else
                    {
                        var pc = took30P; yield return GoGuard30(body, 0.4f, 8f); yield return GateInput.LookAt(cam, fire, 1.0f, 120); yield return Seconds(0.2f);
                        yield return GateInput.Tap(W.Dragged == pc ? Key.F : Key.Q); yield return Seconds(0.5f);
                        bool on = W.LastSay.Contains("on the fire") || Flat(pc.Mid - fire).magnitude < 0.8f; if (on) { fed++; kgFed += pc.Kg; } else failed++;
                        Say($"  HULL {O.Clock.Face}: {(on ? "fed" : "NOT fed")} a {pc.Name} ({pc.Cm:0} cm, {pc.Kg:0.0} kg) from his stock at a flame of {flame:0.00} m{(glow ? ", glowing" : "")}; '{W.LastSay}'; it lies {Flat(pc.Mid - fire).magnitude:0.0} m from the fire's middle; {stock.Count - 1} left in the stock");
                    }
                }
                else if (Time.time - tFetch > 4f && ((stock.Count < 6 && cb30.Warmth >= 70f && flame >= 0.2f) || (stock.Count == 0 && flame < 0.35f && cb30.Warmth >= 25f)))
                {   // a trip out for one piece (the pile's pieces go one at a time), set down in his stock, or on the fire if it is low
                    var far = W.W.Pieces.Where(p => Cold(p) && !lost.Contains(p) && !InStock(p) && Flat(p.Mid - fire).magnitude > 1.6f && Flat(p.Mid - body).magnitude < 30f && (r.PileWood.Contains(p) || Sees30(p.Mid + Vector3.up * 0.1f, null)))
                        .OrderBy(p => Flat(p.Mid - body).magnitude).ToList();
                    tFetch = Time.time;
                    if (far.Count == 0) { if (failed++ % 20 == 0) Say($"  HULL {O.Clock.Face}: no cold wood he knows of within 30 m; the stock {stock.Count}"); }
                    else
                    {
                        trips++; var want = far[0]; float tS = Time.time, w0 = cb30.Warmth; string ck = O.Clock.Face; hullWalk30 = "";
                        yield return Guard30(28f); if (Dead30) break; yield return HullOut30(want.Mid, 1.6f, 15f); if (Dead30) break;
                        yield return TakeAimed30(want, p => Cold(p) && !InStock(p), 15f); if (Dead30) break; if (!took30) lost.Add(want);
                        var pc = took30P; string tn = take30Note; yield return HullIn30(body, 20f); if (Dead30) break;
                        string put = "nothing taken";
                        if (pc != null)
                        {
                            var gr2 = Grp(); bool toFire = (gr2 == null ? 0f : gr2.FlameM) < 0.35f;
                            yield return GateInput.LookAt(cam, toFire ? fire : stockAt, 1.0f, 140); yield return Seconds(0.2f);
                            yield return GateInput.Tap(W.Dragged == pc ? Key.F : Key.Q); yield return Seconds(0.5f);
                            bool onF = W.LastSay.Contains("on the fire") || Flat(pc.Mid - fire).magnitude < 0.8f; if (onF) { fed++; kgFed += pc.Kg; }
                            put = onF ? "on the fire" : InStock(pc) ? "in his stock" : $"set down {Flat(pc.Mid - stockAt).magnitude:0.0} m from the stock spot";
                        }
                        outS += Time.time - tS; coldOut += Mathf.Max(0f, w0 - cb30.Warmth);
                        Say($"  HULL trip {trips} ({ck}): for the {want.Name} {Flat(want.Mid - body).magnitude:0.0} m off{(r.PileWood.Contains(want) ? " (the pile)" : " (seen)")}: {(pc != null ? $"took a {pc.Name} ({pc.Cm:0} cm, {pc.Kg:0.0} kg)" : "took nothing " + tn)}; {put}; '{W.LastSay}'; {hullWalk30}; {Time.time - tS:0} s, warmth {w0:0} to {cb30.Warmth:0}; back {Flat(pl.position - body).magnitude:0.0} m from his place");
                        if (W.Hands.Count > 0 || W.Dragged != null) { yield return GateInput.Tap(W.Dragged != null ? Key.F : Key.Q); yield return Seconds(0.3f); }
                    }
                }
                if (cb30.Warmth < minW) { minW = cb30.Warmth; minWAt = O.Clock.Face; } minHp = Mathf.Min(minHp, cb30.Health);
                float hn = Mathf.Repeat(O.Clock.HourNow - 20f, 24f);
                if (Mathf.Floor(hn * 2f) != lastHalf)
                {
                    lastHalf = Mathf.Floor(hn * 2f); yield return GateInput.LookAt(cam, outLook, 0.8f, 120); yield return Seconds(0.2f); float lum = Lum30(cam.Cam, lastHalf % 2f == 0f ? "view_" + O.Clock.Face.Replace(":", "") : null); lumMin = Mathf.Min(lumMin, lum);
                    Say($"  HULL {O.Clock.Face}: warmth {cb30.Warmth:0}, health {cb30.Health:0}; the fire's flame {flame:0.00} m{(glow ? ", glowing" : "")} ({(gr != null ? gr.Kw : 0f):0.0} kW, not seen by him); fed {fed} ({kgFed:0.0} kg); the stock {W.W.Pieces.Count(p => Cold(p) && InStock(p))}; he is {Flat(pl.position - body).magnitude:0.0} m from his place; the bright part of his view out {lum:0.000} (the night's darkest {lumMin:0.000}); gaze {g.State}; alive {(rig ? rig.Alive : 0)}");
                    // first light: after midnight, the bright part of his view out at 0.5 or more and twice the night's darkest, two readings in a row; he goes when warm (90), or two readings later
                    bool light = hn > 4f && lum >= 0.5f && lum >= lumMin * 2f;
                    lumUp = light ? lumUp + 1 : 0; if (lumUp >= 2 && (cb30.Warmth >= 90f || lumUp >= 4)) { Say($"  HULL first light {O.Clock.Face}: the view out is {lum:0.000}, {lum / Mathf.Max(lumMin, 1e-4f):0.0} times the night's darkest; he leaves"); break; }
                }
                yield return Seconds(1f);
            }
            if (Dead30) { Say($"  HULL: he died in the hull at {O.Clock.Face}; fed {fed} ({kgFed:0.0} kg); {trips} trips out ({outS:0} s, {coldOut:0} warmth lost out there); coldest {minW:0} at {minWAt}"); yield break; }
            Say($"  HULL night: {Time.time - tH:0} s of play; fed {fed} pieces ({kgFed:0.0} kg), {failed} failed; {trips} trips out ({outS:0} s, {coldOut:0} warmth lost out there); coldest warmth {minW:0} at {minWAt}, lowest health {minHp:0}; machines that came: {(came == "" ? "none" : came)}; bites {(life ? life.Bites - bites0 : 0)}; matches {matches0} to {inv.Inv.CountOf(LoopInventory.Match)}; it is {O.Clock.Face}");
            sight30 = 150f; Say($"  HULL: by day he knows machines within {sight30:0} m by sight again");
        }
        static IEnumerator Run30()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; phase30 = "the start"; guards30 = 0; guardS30 = 0f; ventShots40 = 0; crumbs30.Clear(); crumbOn30 = false; shots40 = 0; held40 = 0; climbs30 = 0; climbTries30 = 0; falls30 = 0;
            yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I;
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
            int pick = Mathf.Clamp((int)ArgF(System.Environment.GetCommandLineArgs(), "-cwSleeper", 1f) - 1, 0, CrashWatchSleepers.Made.Count - 1); var sl = CrashWatchSleepers.Made[pick]; var spot0 = CrashWatchSleepers.Spots[pick];
            bool night = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNight") >= 0; string dayForced = "";
            float hour = ArgF(System.Environment.GetCommandLineArgs(), "-cwHour", 12f);
            sight30 = night ? 30f : 150f; if (Home30) Say($"  COREHOME sight: he knows a machine he has a clear line to within {sight30:0} m{(night ? " (night: a guess, the game has no sight number; no extra light given)" : "")}, or one within {hearM30:0} m (heard)");
            if (!night) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, hour)); dayForced = $"FORCED: the clock set to {hour:00}:00 (the first night is not in this gate). "; Say($"  FORCED: the clock set from 20:00 to {hour:00}:00 by the gate: at night he freezes on the way (run with -cwNight to see it); the first night at the crash is not part of this gate"); }
            if (Home30) SnowBegin30(sp); // the snow trace, -cwSnowTrace only (print only)
            if (Home30 && SnowTrace30 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwPond") >= 0) { yield return SnowPond30(); Say("RESULT pond still: done, the walk not run"); Done(0); yield break; }
            Time.captureFramerate = 30; yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            if (Home30) { crumbs30.Add(sp); crumbs30.Add(pl.position); crumbOn30 = true; }
            Say($"  he wakes {Flat(pl.position - sp).magnitude:0.0} m from the wake spot; it is {O.Clock.Face}; warmth {cb30.Warmth:0}, health {cb30.Health:0}; the rifle {gun.InMag} + {gun.RifleMags} magazines; the pack holds {inv.Inv.Total} things, {inv.Inv.CountOf(LoopInventory.Match)} matches");
            Say($"  sleeper {pick + 1} is {Flat(sl.transform.position - sp).magnitude:0} m from the crash ({sl.transform.position.x - sp.x:0} east, {sl.transform.position.z - sp.z:0} north), {(spot0.Easy ? "easy" : "not easy")}");
            float tStart = Time.time;

            // ===== 1. the axe =====
            phase30 = "taking the axe";
            for (int tries = 0; tries < 3 && !r.AxeTaken && !Dead30; tries++)
            {
                if (Home30) yield return Guard30(28f);
                var by = r.AxeAt + Quaternion.Euler(0f, tries * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; by.y = r.GroundY(by.x, by.z);
                yield return Go30(by, 0.4f, 20f, false); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                if (Home30)
                {   // trace (COREHOME-1): what the take sees before F
                    bool aimedB = inv.BundleAimed(out var bAim); var cc = cam.transform; float nb = 1e9f, na = 0f; int nBund = inv.Bundles.Count, nGo = 0;
                    foreach (var x in inv.Bundles) { if (!x.Go) continue; nGo++; float dd = Flat(x.Go.position - pl.position).magnitude; if (dd < nb) { nb = dd; na = Vector3.Angle(cc.forward, x.Go.position - cc.position); } }
                    Say($"  axe try {tries + 1}: he is {Flat(pl.position - r.AxeAt).magnitude:0.0} m from AxeAt ({go30Why}); bundles {nBund} ({nGo} with a body), nearest {(nb > 1e8f ? "none" : nb.ToString("0.0") + " m, " + na.ToString("0") + " deg off the view")}; aimed {aimedB}; dragged {(W.Dragged != null)}, hands {W.Hands.Count}");
                }
                yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
            }
            if (Dead30) { yield return Died30(sl, inv, false); yield break; }
            int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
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
                        if (Home30) yield return Guard30(28f);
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

            if (HullNight30 && Home30) { yield return HullNightRun30(r, inv, g); if (Dead30) { yield return Died30(sl, inv, false); yield break; } }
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
                    return bd < (Home30 ? 25f : 9f); }, sp);
                if (go30Ok && fireGoal) break;
                if (go30Ok) { float t = Time.time; while (!sl.layFire && Time.time - t < 30f) yield return null; if (!sl.layFire) break; continue; }
                if (go30Why == "stopped") { fights++; if (Home30) yield return Guard30(28f); else yield return Fight30(14f, 25f); continue; }
                break;
            }
            if (Dead30) { Say($"  on the walk: the deepest water he waded {deepest:0.00} m, wettest {wettest:0.00}; walked {walked30 - w0:0} m in {Time.time - tWalk:0} s; stuck {stuck30 - stuck0} times"); yield return Died30(sl, inv, false); yield break; }
            { float t = Time.time; while ((!sl.layFire || sl.LaidPieces == 0) && Time.time - t < 30f) yield return null; } yield return Seconds(1f);
            var fs = sl.FireSpot; fs.y = r.GroundY(fs.x, fs.z); var fwd = sl.transform.forward; var side = sl.transform.right;
            bool arrived = Flat(pl.position - fs).magnitude < 9f && sl.layFire;
            Check22(arrived, $"3: he walks from the crash to sleeper {pick + 1}: {walked30 - w0:0} m in {Time.time - tWalk:0} s ({(walked30 - w0) / Mathf.Max(1f, Time.time - tWalk):0.0} m/s), stuck {stuck30 - stuck0} times, {fights} fights on the way; warmth {warm0:0} to {cb30.Warmth:0}, health {cb30.Health:0}; the deepest water he waded {deepest:0.00} m, wettest {wettest:0.00}; it is {O.Clock.Face}{(arrived ? "" : $"; NOT there: {Flat(pl.position - fs).magnitude:0} m off; {go30Why}")}");
            if (!arrived) { End30("FAULT", $"the walk: {go30Why}"); yield break; }
            Say($"  the Watcher's gaze on the way: state {g.State}, in its light {g.InLight}; the patrol: {(pat.Swarm ? pat.Swarm.Alive : 0)} alive; the raid clock {(RaidClock.I && RaidClock.I.Running ? "RUNS" : "is not running")}");
            crumbOn30 = false;
            Shot("1_at_the_sleeper", fs + fwd * 9f + side * 4f + Vector3.up * 2.6f, sl.transform.position + Vector3.up * 1.2f, $"the walk gate: he reached sleeper {pick + 1} on foot"); yield return Seconds(0.3f);

            // ===== 4. one dead tree felled =====
            phase30 = "felling a tree"; yield return Seconds(1.5f);
            WoodAxe.Standing tree = null; { float bd = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float ds = Flat(t.At - sl.transform.position).magnitude; if (ds > S.sleeperTreesM) continue; float d = Flat(t.At - pl.position).magnitude; if (d < bd) { bd = d; tree = t; } } }
            Check22(tree != null, $"4: a tree he can fell stands within {S.sleeperTreesM:0} m of the sleeper ({(tree != null ? $"{Flat(tree.At - sl.transform.position).magnitude:0} m from it, {tree.ButtCm:0} cm thick, {tree.H:0.0} m tall, {tree.Need} strikes" : "none")})");
            var before = new HashSet<WoodPiece>(W.W.Pieces); bool felled = false; WoodPiece carriedWood = null;
            if (Home30 && !FellFirst30 && tree != null) Say($"  COREHOME order: the fire first (he is at warmth {cb30.Warmth:0}); the tree is left standing, the sleeper's laid fire and its log pile feed it (-cwFellFirst = the tree first)");
            if (tree != null && (!Home30 || FellFirst30))
            {
                float tF = Time.time; int sw0 = axe.SwingsFell, fell0 = axe.Felled, fightsF = 0;
                while (!Dead30 && Time.time - tF < 240f && axe.Trees.Contains(tree) && !tree.Falling)
                {
                    yield return Go30(tree.At, 1.7f, 120f, true, false, () => { Nearest30(pl.position, out float bd); return bd < (Home30 ? 22f : 8f); });
                    if (go30Why == "stopped") { fightsF++; if (Home30) { yield return Guard30(24f); continue; } if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; }
                    if (!go30Ok) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    if (!craft.AxeInHand) { Say($"  the axe did not come into the hand with key {axeSlot + 1} (bar place picked {inv.Inv.Selected + 1})"); break; }
                    var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200); yield return Seconds(0.2f);
                    if (axe.OnTree != tree) Say($"  the crosshair on the trunk, but the axe's guide is on {(axe.OnTree != null ? "another tree" : axe.OnPiece != null ? "a lying " + axe.OnPiece.Name : "nothing")} ({Flat(pl.position - tree.At).magnitude:0.0} m from the tree)");
                    GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                    while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 90f)
                    {
                        Aim30(cam, notch, 1.5f); Nearest30(pl.position, out float bd); if (bd < (Home30 ? 18f : 6f)) break;
                        if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; // 8 s of the mouse held and no strike landed
                        yield return null;
                    }
                    GateInput.Mouse(false); yield return Seconds(0.2f);
                    { Nearest30(pl.position, out float bdF); if (Home30 && bdF < 20f && !Dead30) { fightsF++; yield return Guard30(24f); continue; } if (bdF < 8f && !Dead30) { fightsF++; if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; } }
                    if (axe.SwingsFell == swHere && axe.Trees.Contains(tree) && !tree.Falling) { Nearest30(pl.position, out float bd2); if (bd2 >= (Home30 ? 18f : 6f)) { Say($"  the left mouse held 8 s and no strike landed on the tree; axe in hand {craft.AxeInHand}, guide on this tree {axe.OnTree == tree}, he is {Flat(pl.position - tree.At).magnitude:0.0} m from it; '{W.LastSay}'"); break; } }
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
                if (felled)
                {
                    int Rank(WoodPiece p) => p.Kind == "log" ? 0 : p.Kind == "stick" ? 1 : p.Kind == "branch" ? 2 : p.Kind == "twig" ? 4 : 3;
                    var order = fresh.OrderBy(Rank).ThenBy(p => Flat(p.Mid - pl.position).magnitude).Take(5).ToList(); string notes = "";
                    foreach (var p in order) { if (Dead30) break; yield return Take30(p); if (took30) { carriedWood = p; break; } notes += $"{p.Name}: {take30Note}; "; }
                    Check22(carriedWood != null, $"5: F takes a piece of the felled tree ({(carriedWood != null ? $"a {carriedWood.Name}, {carriedWood.Len:0.0} m, {carriedWood.Kg:0.0} kg, {(W.Dragged == carriedWood ? "dragged by one end" : "in his arms")}" : "none taken: " + notes)})");
                    if (carriedWood != null)
                    {
                        float dCarry = Flat(pl.position - fs).magnitude, tC = Time.time; bool rifleAway = !gun.enabled;
                        yield return Go30(fs + fwd * 1.5f, 0.7f, 180f, false, false, Home30 ? () => Near30(20f) : (System.Func<bool>)null);
                        for (int again = 0; Home30 && go30Why == "stopped" && again < 6 && !Dead30; again++)
                        {   // machines while he carries: the wood goes down, the rifle comes out; then he takes it up again
                            yield return Guard30(24f); if (Dead30) break;
                            if (W.Dragged != carriedWood && !W.Hands.Contains(carriedWood)) { yield return Take30(carriedWood); if (!took30) { Say($"  the wood could not be taken up again after the fight: {take30Note}"); break; } }
                            yield return Go30(fs + fwd * 1.5f, 0.7f, 180f, false, false, () => Near30(20f));
                        }
                        if (Dead30) { yield return Died30(sl, inv, false); yield break; }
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
            phase30 = "trying the core before the thaw"; if (Home30) { yield return Guard30(25f); if (Dead30) { yield return Died30(sl, inv, false); yield break; } }
            var coreStand = sl.Front + fwd * 1.4f; coreStand.y = r.GroundY(coreStand.x, coreStand.z);
            yield return Go30(coreStand, 0.5f, 30f, false); yield return GateInput.LookAt(cam, sl.CorePos, 1.5f, 200);
            GateInput.Hold(Key.F, true); { float t = Time.time; while (Time.time - t < sl.settings.takeHoldS + 1.0f) { Aim30(cam, sl.CorePos, 1.5f); yield return null; } } GateInput.Hold(Key.F, false); yield return Seconds(0.3f);
            Check22(!sl.Taken && sl.Thaw < 1f, $"6: with the ice on, hold F at the core takes nothing (taken {sl.Taken}, thaw {sl.Thaw:0.00}, {Flat(pl.position - sl.Front).magnitude:0.0} m from its face)");
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); } // F may have picked wood up at his feet: set it down

            // ===== 7. the match =====
            phase30 = "lighting the fire";
            float Kw() { float k = 0f; foreach (var gr in W.W.Groups) if (Flat(gr.At - fs).magnitude < 1.8f) k += gr.Kw; return k; }
            var tinder = W.W.Pieces.Where(p => p.Kind == "twig" && Flat(p.Mid - fs).magnitude < 0.6f).OrderBy(p => Flat(p.Mid - pl.position).magnitude).ToList();
            int m0 = inv.Inv.CountOf(LoopInventory.Match); float tLight = Time.time;
            for (int tries = 0; tries < 8 && !sl.FireLit && Kw() < 0.05f && inv.Inv.CountOf(LoopInventory.Match) > 0 && !Dead30; tries++)
            {
                if (Home30) { yield return Guard30(25f); if (Dead30) break; }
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
            if (Home30) { yield return HomeRest30(sl, inv, g, gun, pat, forced, tStart); yield break; }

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
