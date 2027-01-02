using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Loop.EditorTools;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // ROLLER-FEEL-1: the ball in the room. Env BALL_FILM=1 writes the frames of its clips too
    static partial class RoomGate
    {
        static Roller Put1(Vector3 at, int nr) { at.y = R.T.Ground.SurfaceHeight(at.x, at.z); var r = new Roller { Id = 900000 + nr, At = at, Goal = at, Face = Flat3(R.Me - at), Life = new EnemyLife(Q.Rollers.Count > 0 ? Q.Rollers[0].Life.Kind : lastKind, 900000 + nr, 5), State = RollerState.Free }; Q.Rollers.Add(r); return r; } static EnemyKind lastKind;
        /// <summary>On the clear ground before the start, the Shepherd sent far off and without its rollers: only the ones put there count</summary>
        static IEnumerator Far(string say) { yield return Fresh(-R.Forward * 20f, say); if (Q.Rollers.Count > 0) lastKind = Q.Rollers[0].Life.Kind; Q.Rollers.Clear(); N.guardWalkOn = 0f; var p = Q.At + R.Forward * 62f; p.y = R.T.Ground.SurfaceHeight(p.x, p.z); Q.At = p; Q.Path.Stand(999f); yield return null; }
        static IEnumerator Seventeen()
        {
            bool film = Environment.GetEnvironmentVariable("BALL_FILM") == "1"; WalkFilm f = null; var marks = new List<string>(); string had = ""; float deep = 0f, slide = 0f; var fwd = R.Forward; var side = Vector3.Cross(Vector3.up, fwd);
            WalkFilm Start(string name, float fov = 40f) { marks.Clear(); had = ""; if (!film) return null; tight = true; return new WalkFilm(Path.Combine(outDir, name)) { Fov = fov }; }
            void Stop(string name) { if (f == null) return; marks.Add(f.Frames + " end"); File.WriteAllLines(Path.Combine(outDir, name + ".txt"), marks); f.End(); f = null; tight = false; }
            void Mark(string s) { if (f != null && s != had) { had = s; marks.Add(f.Frames + " " + s); } }
            var was = new Dictionary<int, (Vector3 at, Quaternion turn)>();
            void Watch() // from the bodies that are drawn: the deepest two are in one another; how far a ball slides over the ground
            {
                var l = Q.Rollers.Where(r => !r.Under).ToList(); for (int i = 0; i < l.Count; i++) { var a = F.BodyOf(l[i]); for (int j = i + 1; j < l.Count; j++) if (F.Moves.ActOf(l[i].Id) != RollerAct.Jumps && F.Moves.ActOf(l[j].Id) != RollerAct.Jumps) deep = Mathf.Max(deep, 0.9f - Vector3.Distance(a, F.BodyOf(l[j]))); var act = F.Moves.ActOf(l[i].Id); if (act == RollerAct.Rolls && was.TryGetValue(l[i].Id, out var w) && F.Moves.VelocityOf(l[i].Id).magnitude > 0.5f) slide = Mathf.Max(slide, Mathf.Abs(Flat2(l[i].At - w.at) - Quaternion.Angle(w.turn, l[i].Turn) * Mathf.Deg2Rad * 0.45f)); was[l[i].Id] = (l[i].At, l[i].Turn); }
            }
            Vector3? eye = null; Vector3 Clear(Vector3 me) { if (eye.HasValue) return eye.Value; Vector3 to = me + fwd * 2f + Vector3.up; for (int i = 0; i < 24; i++) { var p = me + Quaternion.Euler(0f, 150f + i * 15f, 0f) * fwd * 9f + Vector3.up * 7f; if (!Physics.SphereCast(p, 1.2f, to - p, out _, Vector3.Distance(p, to) - 2.5f)) { eye = p; return p; } } eye = me - fwd * 4f + Vector3.up * 10f; return eye.Value; }
            lastKind = Q.Rollers.Count > 0 ? Q.Rollers[0].Life.Kind : lastKind;
            IEnumerator Alone(string say) { yield return Far(say); }

            // one alone: roll-up, stop, look, burnout, leap. He stands; he walks once it is in the air; he walks only while it spins and stands again as it leaps
            foreach (int mode in new[] { 0, 1, 2 })
            {
                bool walks = mode == 1, spins = mode == 2; var goes = N.rollerLockAtLeap > 0.5f ? RollerAct.Leaps : RollerAct.Charges; string clip = walks ? "miss" : spins ? "spin" : "hit"; if (spins && goes != RollerAct.Leaps) continue;
                yield return Alone(walks ? "one roller, he walks once it leaps" : spins ? "one roller, he walks while it spins, then stands" : "one roller, he stands"); var me = R.Me; var r = Put1(me + fwd * 15f, mode + 1); var mid = me + fwd * 6f; f = Start("ball_" + clip, 52f); int b0 = F.Bites; bool gone = false; float end = -1f, run = 0f; Vector3 land = default, place = default; var acts = new List<string>(); float t0 = Time.time; var pics = new HashSet<RollerAct>(); was.Clear();
                while (Time.time < t0 + 16f && !(end > 0f && Time.time > end + 4.5f))
                {
                    Aim(F.BodyOf(r)); var act = F.Moves.ActOf(r.Id); Watch(); string say = act.ToString(); if (say != had || f == null && (acts.Count == 0 || !acts[acts.Count - 1].EndsWith(say))) { if (acts.Count == 0 || !acts[acts.Count - 1].EndsWith(say)) acts.Add($"{Time.time - t0:0.0} {say}"); } Mark(say); if (F.Moves.Marks.Count > 0) place = F.Moves.Marks[0].At;
                    if (spins) GateInput.Hold(UnityEngine.InputSystem.Key.D, act == RollerAct.Charges && end < 0f); if (walks && (act == goes || gone)) { if (!gone) { gone = true; GateInput.Hold(UnityEngine.InputSystem.Key.D, true); } if (end > 0f) GateInput.Hold(UnityEngine.InputSystem.Key.D, false); }
                    if (end < 0f) foreach (var e in F.Moves.Events) if (e.Kind == SwarmEventKind.Landed || e.Kind == SwarmEventKind.Bite) { end = Time.time; land = r.At; }
                    if (end > 0f && act == RollerAct.RunsOut) run = Mathf.Max(run, Flat2(r.At - land)); f?.Tick(Vector3.Lerp(R.Me, r.At, 0.5f) + side * 7.5f + Vector3.up * 1.9f, Vector3.Lerp(R.Me, r.At, 0.5f) + Vector3.up * 0.7f);
                    if (f == null && !pics.Contains(act) && (act == RollerAct.Aims && F.Moves.AimOf(r.Id) > 0.5f || act == RollerAct.Charges && F.Moves.ChargeOf(r.Id) > 0.7f || act == RollerAct.Leaps || act == RollerAct.Bounces || act == RollerAct.RunsOut)) { pics.Add(act); if (act == RollerAct.Aims || act == RollerAct.Charges) yield return Pic($"h_{clip}_{act}_his_view"); yield return Look($"h_{clip}_{act}", r.At + side * 4.5f - fwd * 2.5f + Vector3.up * 1.7f, r.At - fwd * 1.5f + Vector3.up * 0.5f); }
                    yield return null;
                }
                GateInput.Hold(UnityEngine.InputSystem.Key.D, false); Stop("ball_" + clip); Debug.Log("ROOMGATE " + string.Join(", ", acts)); Check(end > 0f && F.Bites - b0 == (walks ? 0 : 1) || film && !walks && F.Bites > b0, $"{(walks ? "he walks once it leaps: it misses" : spins ? "he walks while it spins: it hits all the same" : "he stands: it hits")} ({F.Bites - b0} bites), it came down {Flat2(land - place):0.0} m from the locked place, rolled on {run:0.0} m");
            }
            Check(slide < 0.02f, $"a rolling ball slides {slide * 100f:0.0} cm in a frame at most");

            // the real rifle: body, then eye
            yield return Alone("shot"); { var r = Put1(R.Me + fwd * 16f, 3); f = Start("ball_shot", 45f); var mid = R.Me + fwd * 7f; int s0 = F.Stopped, p0 = F.EyeHits; float life = r.Life.Health; was.Clear(); void Each() { Mark(F.Moves.ActOf(r.Id) == RollerAct.Stunned ? "Stunned " + (F.EyeHits > p0 ? "eye" : "body") : F.Moves.ActOf(r.Id).ToString()); f?.Tick(r.At + side * 5.5f - fwd * 2f + Vector3.up * 1.7f, r.At - fwd * 1f + Vector3.up * 0.6f); }
              for (float t = Time.time + 2.2f; Time.time < t;) { Aim(F.BodyOf(r)); Each(); yield return null; }
              bool Away() => Vector3.Dot(F.IrisOf(r) - F.BodyOf(r), R.Me - F.BodyOf(r)) < -0.1f; IEnumerator One(Func<Vector3> at, Func<bool> hit, float s, Func<bool> when = null) { GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; for (float t = Time.time + s; Time.time < t && !hit();) { bool on = Aim(at(), 0.35f); GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = on && !R.Gun.Reloading && (when == null || when()); if (R.Gun.InMag < 3) R.Gun.GateFill(); Each(); yield return null; } GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; }
              yield return One(() => F.BodyOf(r), () => F.Stopped > s0, 5f, Away); float stun = F.Moves.StunOf(r.Id); Check(F.Stopped > s0 && stun > 0.3f && stun <= 0.51f, $"a round in its body stops it: {stun:0.00} s"); for (float t = Time.time + 8f; Time.time < t && !(F.Moves.ActOf(r.Id) == RollerAct.Aims && F.Moves.AimOf(r.Id) > 0.25f);) { Aim(F.BodyOf(r)); Each(); yield return null; }
              p0 = F.EyeHits; var at0 = r.At; float far = 0f, turned = 0f; yield return One(() => F.IrisOf(r), () => F.EyeHits > p0, 2.5f); var face0 = r.Turn; if (!film) yield return Look("h_shot_eye", r.At + side * 4f + Vector3.up * 1.5f, r.At + Vector3.up * 0.4f); for (float t = Time.time + 2.5f; Time.time < t;) { Each(); yield return null; if (F.Moves.ActOf(r.Id) != RollerAct.Stunned) break; far = Flat2(r.At - at0); turned = Mathf.Max(turned, Quaternion.Angle(face0, r.Turn)); } if (N.rollerEyeHolds > 0.5f) Check(turned < 0.5f, $"pushed by a round in its eye it turned {turned:0.0} degrees"); Check(F.EyeHits > p0 && far > 1f && far < 2f, $"a round in its eye while it looks: pushed {far:0.0} m, {F.EyeHits - p0} eye hits, {life - r.Life.Health:0} harm in all"); for (float t = Time.time + 1f; film && Time.time < t;) { Each(); yield return null; } Stop("ball_shot"); }

            // twelve at once
            yield return Alone("twelve at once"); { for (int i = 0; i < 12; i++) { float a = (i - 5.5f) * 14f; Put1(R.Me + Quaternion.Euler(0f, a, 0f) * fwd * (11f + i % 3), 10 + i); } deep = 0f; f = Start("ball_twelve", 55f); int b0 = F.Bites, c0 = F.Clashes, leaps = 0, most = 0; was.Clear(); bool pic = false; var me = R.Me;
              for (float t0 = Time.time; Time.time < t0 + 24f;) { Aim(me + fwd * 6f); foreach (var e in F.Moves.Events) if (e.Kind == SwarmEventKind.Leap) leaps++; most = Mathf.Max(most, F.Moves.Marks.Count); Watch(); f?.Tick(Clear(me), me + fwd * 2f); if (f == null && !pic && Time.time > t0 + 8f && F.Moves.Marks.Count >= 2) { pic = true; yield return Pic("h_twelve_his_view"); yield return Look("h_twelve", R.Me - fwd * 5f + side * 7f + Vector3.up * 5.5f, R.Me + fwd * 2f); } yield return null; }
              Stop("ball_twelve"); Check(deep < 0.1f, $"twelve: deepest two are {deep * 100f:0.0} cm in one another; {leaps} leaps, {F.Bites - b0} bites, {F.Clashes - c0} clashes, {most} marks at once, {Q.Rollers.Count} rollers"); }

            // the shield
            N.guardWalkOn = 1f; yield return Fresh(-fwd * 17f, "the shield flows"); yield return Until(() => Q.Fights, 40f); yield return Until(() => Q.State == ShepherdState.Stands && F.Blows > 1, 40f); for (int i = 0; Q.Rollers.Count(r => !r.Under) < 16 && i < 16; i++) Put1(Q.At + Quaternion.Euler(0f, 90f + i * 23f, 0f) * -fwd * 6.5f, 30 + i);
            { f = Start("ball_shield", 42f); var way = Flat3(R.Me - Q.At); float turn = 0f, hang = 0f, beat = 0f, deepW = 0f; int j0 = F.Jumps, most = 0; bool close = false, pic = false, moved = false; float full = -1f; 
              for (float t0 = Time.time; Time.time < t0 + 50f;)
              {
                  if (Time.time > beat) { beat = Time.time + 0.5f; Q.HitShepherd(0, R.Me, "shepherd_core", 0.5f); } int c = Q.Rollers.Count(r => F.Moves.ActOf(r.Id) == RollerAct.Sits); most = Mathf.Max(most, c); if (full < 0f && (c >= 7 || Time.time > t0 + 20f)) full = Time.time;
                  if (full > 0f && Time.time > full + 2f && turn < 110f) { moved = true; turn += 16f * Time.deltaTime; var p = Q.At + Quaternion.Euler(0f, turn, 0f) * way * 15f; Stand(p, Flatten(Q.At - p)); } Aim(Q.At + Vector3.up * 2f); if (turn >= 110f && Time.time > full + 16f) break;
                  foreach (var r in Q.Rollers) if (F.Moves.ActOf(r.Id) == RollerAct.Sits) { float g = r.Layer == 0 ? Mathf.Abs(r.At.y - F.Feel.Ground(r.At, 0.5f)) : Q.Rollers.Where(x => x != r && F.Moves.ActOf(x.Id) == RollerAct.Sits).Select(x => Vector3.Distance(x.At, r.At) - 0.9f).DefaultIfEmpty(0f).Min(); hang = Mathf.Max(hang, g); foreach (var x in Q.Rollers) if (x.Id > r.Id && F.Moves.ActOf(x.Id) == RollerAct.Sits) deepW = Mathf.Max(deepW, 0.9f - Vector3.Distance(x.At, r.At)); }
                  f?.Tick(Q.At + Quaternion.Euler(0f, 62f, 0f) * way * 11.5f + Vector3.up * 3.2f, Q.At + Vector3.up * 1.5f); Mark(moved ? "turns" : "builds");
                  if (f == null && !close && Q.Rollers.FirstOrDefault(r => F.Moves.ActOf(r.Id) == RollerAct.Jumps && r.Layer > 0 && r.At.y - Q.At.y > 0.5f) is Roller up) { close = true; yield return Look("h_shield_jump", Q.Wall.Foot + Quaternion.Euler(0f, 40f, 0f) * way * 6f + Vector3.up * 1.8f, Q.Wall.Foot + Vector3.up * 0.9f); }
                  if (f == null && !pic && full > 0f && Time.time > full + 1.5f) { pic = true; yield return Pic("h_shield_his_view"); yield return Look("h_shield", Q.Wall.Foot + Quaternion.Euler(0f, 50f, 0f) * way * 8f + Vector3.up * 2.4f, Q.Wall.Foot + Vector3.up); } yield return null;
              }
              float off = Mathf.Abs(Vector3.SignedAngle(Flat3(Q.Wall.Eye), Flat3(R.Me - Q.At), Vector3.up)); if (f == null) { yield return Look("h_shield_turned", Q.Wall.Foot + Quaternion.Euler(0f, turn + 50f, 0f) * way * 8f + Vector3.up * 2.4f, Q.Wall.Foot + Vector3.up); } Stop("ball_shield");
              Check(most >= 4, $"{most} rollers in the shield, {F.Jumps - j0} jumps into it"); Check(off < 25f, $"he went 110 degrees round: the shield is {off:0} degrees off him"); Check(hang < 0.05f && deepW < 0.06f, $"seated ones: {hang * 100f:0.0} cm from what bears them at most, {deepW * 100f:0.0} cm in one another at most"); }
        }
        // what twenty cost. Alone on the PC
        static IEnumerator Eighteen()
        {
            Time.captureFramerate = 0; int v = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            IEnumerator Cost(string say, int count, float ball)
            {
                N.rollerBall = ball; yield return Far(say); for (int i = 0; i < count; i++) Put1(R.Me + Quaternion.Euler(0f, i * 18f, 0f) * R.Forward * (10f + i % 3), 50 + i); yield return Secs(5f); var l = new List<float>(); var sw = new System.Diagnostics.Stopwatch(); int c0 = F.Feel.Casts; for (float t = Time.time + 14f; Time.time < t;) { Aim(R.Me + R.Forward * 8f); l.Add(Time.unscaledDeltaTime * 1000f); yield return null; } float casts = (F.Feel.Casts - c0) / (float)l.Count;
                // the rules alone, once more by themselves on the same rollers
                double ms = 0; var seen = F.Players(); for (int i = 0; i < 300; i++) { sw.Restart(); F.Moves.Step(1f / 60f, Q.Rollers, seen); ms += sw.Elapsed.TotalMilliseconds; } l.Sort(); int tris = 0; foreach (var m in F.GetComponentsInChildren<MeshFilter>()) if (m.transform.parent && m.transform.parent.name.StartsWith("roller ")) tris += (int)(m.sharedMesh.GetIndexCount(0) / 3);
                Debug.Log($"ROOMGATE cost {say}: frame {l.Average():0.00} ms mean, {l[l.Count / 2]:0.00} middle, {l[(int)(l.Count * 0.99f)]:0.0} worst in a hundred ({l.Count} frames); the moves alone {ms / 300:0.00} ms; {casts:0} casts a frame; {tris} triangles in {Q.Rollers.Count} rollers");
            }
            yield return Cost("no roller", 0, 1f); yield return Cost("20 balls", 20, 1f); yield return Cost("20 as before", 20, 0f); yield return Cost("no roller again", 0, 1f); yield return Cost("20 balls again", 20, 1f); QualitySettings.vSyncCount = v; Time.captureFramerate = 30; N.rollerBall = N.guardWalkOn = 1f;
        }
    }
}
