using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-1b's own parts: low (Space with the gear on), top (hold from the top), catch, early (keys too soon, keys held through), fall (its height), cost (cold, wind, tunings), sheets2
    public static partial class FreeClimbGate
    {
        static float TopZ(PlaygroundFreeClimb.Face f) => f.Foot.z + 6f / Mathf.Tan(f.Deg * Mathf.Deg2Rad);
        // from the flat top: W to the edge and on; W stays down
        static float spaceT; const float TopMaxS = 2.2f;
        static IEnumerator OverEdge(Vector3 edge, Vector3 outw, float from = 1.3f, bool? gear = null)
        {
            yield return PutTop(edge - outw * from, outw); if (gear.HasValue) F.Gear = gear.Value; /* Put gives him the gear back */ Mv(0f, 1f); yield return Go(3f, () => Vector3.Dot(edge - H.Player.transform.position, outw) < 0.45f); spaceT = Time.time; yield return Go(4f, () => F.OnWall || (OnFeet && H.Player.transform.position.y < edge.y - 0.5f));
        }
        static void Hands(string name) { Log($"   {name}: hands from the edge to the face: farthest {rec.HandFar * 100f:0} cm ({rec.HandAt}), one off for {rec.HandAir:0.00} s while he turns, both off {rec.HandBoth:0.00} s"); if (rec.HandBoth > 0.02f || rec.HandAir > 0.05f) Fail($"{name}: hands in the air (one {rec.HandAir:0.00} s, both {rec.HandBoth:0.00} s, up to {rec.HandFar * 100f:0} cm, {rec.HandAt})"); }
        // Put stands him on the ground: a built top needs him lifted onto it
        static IEnumerator PutTop(Vector3 at, Vector3 dir) { yield return Put(new Vector3(at.x, 0f, at.z) + dir * 6f, dir); H.Player.Teleport(at + Vector3.up * 0.05f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); yield return Frames(40); rec = new Rec(); }
        sealed class Air : IEnvSource { public float C = 5f, Ms, Chill; public void Read(Walker w, Vector3 feet, ref EnvReading e) { e.Fed = true; e.FeltC = C - Chill; e.ChillC = Chill; e.WindMs = Ms; e.Wind = new Vector2(0.01f, 0f); } }

        static IEnumerator More(IReadOnlyList<PlaygroundFreeClimb.Face> fc)
        {
            var f65 = fc[1]; var f75 = fc[2]; var f90 = fc[4]; Vector3 Foot(PlaygroundFreeClimb.Face f, float dx = 0f) => f.Foot + new Vector3(dx, 0f, -0.9f); Vector3 Edge(PlaygroundFreeClimb.Face f, float dx = 0f) => new Vector3(f.X + dx, 6f, TopZ(f));
            if (Want("low"))
            {
                Log("-- low faces: W held, then Space, gear off and gear on"); foreach (var s in PlaygroundYard.Shapes) { var l = LedgeFind.Find(H.Climber.Query(), s.At, s.Face); if (!l.Ok || (named != "" && !s.Name.Contains(named))) continue; yield return Pair($"{s.Name} ({l.Height:0.0} m ledge)", s.At - s.Face * 0.4f, s.Face); }
                foreach (var b in PlaygroundYard.Blocks.Where(b => b.Row == 0 && (Mathf.Abs(b.H - 1f) < 0.05f || Mathf.Abs(b.H - 1.8f) < 0.05f || Mathf.Abs(b.H - 3.2f) < 0.05f))) if (named == "") yield return Pair(b.Name, new Vector3(b.X, 0f, b.ZFront - 0.9f), Vector3.forward);
            }
            if (Want("top"))
            {
                Log("-- taking hold from the top (W straight at the edge, no key), W still held for a second, then up again"); foreach (var f in fc)
                {
                    if (named != "" && !f.Name.Contains(named)) continue; int n0 = F.FromTops; yield return OverEdge(Edge(f, f.Gap > 0f ? -2.6f : 0f), Vector3.back); bool on = F.OnWall; float y0 = F.Hips.y; if (!on) { Fail($"from the top, {f.Name}: not on the face ({F.TopNote}; {F.Note})"); Log($"   {f.Name}: {F.TopNote} | {rec}"); continue; }
                    float tOn = Time.time, down = -1f; yield return Go(1.8f, () => { if (down < 0f && F.EdgeW(1) <= 0f) down = Time.time - tOn; return false; }); float took = tOn - spaceT, hid = rec.Hid, off = Mathf.Abs(Mathf.DeltaAngle(H.Camera.Yaw, 180f)); /* ANIM-6: the view stays where he looks */ Log($"   {f.Name}: on the face {took:0.00} s after he came to the edge, free to move after {took + down:0.00} s, rock between him and the camera {hid:0.00} s, the climb turned the view {off:0} deg"); if (took > TopMaxS || hid > 0.15f /* B28: he is under the edge in 0.3 s; the rock before him fades as soon as the camera meets it */ || off > 0.5f) Fail($"from the top, {f.Name}: {took:0.00} s to the face, {hid:0.00} s behind rock, the view turned {off:0} deg"); Hands(f.Name); Log($"   {f.Name}: his last hand left the edge {down:0.00} s after he took the face; only then W takes him down"); float y1 = F.Hips.y; Mv(0f, 0f); yield return Go(0.4f); Mv(0f, -1f); yield return Go(1f); float y2 = F.Hips.y; if (F.OnSlope) { /* B32: on a slope W goes where he looks (B18): to go up again he looks at it first */ Mv(0f, 0f); float ta = 0f; yield return Go(3f, () => { ta += Time.deltaTime; H.Camera.Yaw = Mathf.LerpAngle(180f, 360f, Mathf.SmoothStep(0f, 1f, ta / 2.8f)); return false; }); } Mv(0f, 1f); yield return Go(15f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f);
                    Log($"   {f.Name}: {F.TopNote}; hips at {y0:0.0} m, W held on {y1:0.0}, S {y2:0.0}"); if (y1 > y0 - 0.1f) Fail($"from the top, {f.Name}: W held did not take him down ({y0:0.00} to {y1:0.00})"); Check($"{f.Name}: from the top, down, up again", rec, 5.8f);
                }
                // B19: who takes a walk-off: under the walker's threshold a plain drop that does not hurt; over it the body's own climb down, the free climb's hold (gear on), or the body's hang and drop (gear off, from 3.2 m)
                bool gearWas = F.Gear;
                foreach (var (h, gear) in new[] { (1f, true), (1.4f, true), (1.6f, true), (1.8f, true), (2.4f, true), (3.2f, true), (3.2f, false), (6f, false) })
                {
                    Vector3 edge;
                    if (h > 4f) edge = Edge(f90);
                    else
                    {
                        var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
                        edge = new Vector3(b.X, b.H, b.ZFront);
                    }
                    int f0 = H.Body.Falls;
                    int a0 = H.Climber.AutoDowns;
                    int d0 = H.Climber.DownFalls;
                    yield return OverEdge(edge, Vector3.back, 0.9f, gear);
                    bool on = F.OnWall;
                    Mv(0f, 0f);
                    yield return Go(0.5f);
                    Mv(0f, -1f);
                    yield return Go(10f, () => Settled(0.4f));
                    string clip = H.Climber.DownFalls != d0 ? "it turns, hangs and lets go" : H.Climber.AutoDowns != a0 ? "the climb down" : "";
                    Mv(0f, 0f);
                    yield return Go(0.7f);
                    bool fell = H.Body.Falls != f0 && H.Body.LastFallHurt > 0f, tall = h > H.Climber.S.ledge.downFromM;
                    string who = on ? "the free climb's hold" : clip != "" ? $"the body's own climb ({clip})" : "a plain walk-off";
                    Log($"   walk-off {h:0.0} m, gear {(gear ? "on" : "off")}: {who}{(fell ? $", a fall of {H.Body.LastDropM:0.00} m that hurt {H.Body.LastFallHurt:0.0}" : ", not hurt")} ({F.TopNote}), ends at {H.Player.transform.position.y:0.0} m | {rec}");
                    if (!tall && (on || clip != "")) Fail($"walk-off {h:0.0} m, gear {(gear ? "on" : "off")}: {who}, it is lower than a drop he would take");
                    if (!tall && fell) Fail($"walk-off {h:0.0} m: the plain drop hurt him ({H.Body.LastFallHurt:0.0})");
                    if (tall && gear && fell && !on) Fail($"walk-off {h:0.0} m, gear on: he fell and was hurt ({who})");
                    if (tall && gear && h >= 3.2f && !on) Fail($"walk-off {h:0.0} m, gear on: the free climb did not take the edge ({who})");
                    if (tall && !gear && on) Fail($"walk-off {h:0.0} m, gear off: the free climb took hold");
                    if (tall && !gear && clip == "") Fail($"walk-off {h:0.0} m, gear off: no climb of the body's own (a plain fall)");
                    if (H.Player.transform.position.y > 0.3f) Fail($"walk-off {h:0.0} m, gear {(gear ? "on" : "off")}: did not get down");
                }
                F.Gear = gearWas;
            }
            if (Want("top") && named == "")
            {
                // B18: W held through the body's own climb down, then S (toward the block) with no frame between: no hold till the keys have been up once
                foreach (float h in new[] { 2f, 2.4f })
                {
                    var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
                    bool gear = F.Gear;
                    F.Gear = true;
                    int d0 = F.DownHolds;
                    yield return OverEdge(new Vector3(b.X, b.H, b.ZFront), Vector3.back, 0.9f);
                    bool took = F.OnWall;
                    yield return Go(6f, () => !H.Mix.Climbing && !H.Mix.ClimbExiting && OnFeet && H.Player.transform.position.y < 0.5f);
                    bool held = false;
                    Mv(0f, -1f);
                    yield return Go(2f, () =>
                    {
                        held |= F.OnWall;
                        return false;
                    });
                    float yHeld = H.Player.transform.position.y;
                    Mv(0f, 0f);
                    yield return Frames(3);
                    // B31: his back to it is no hold: he looks at it, and W
                    yawFor = 0f;
                    H.Player.Yaw = 0f;
                    H.Camera.Yaw = 0f;
                    yield return Go(0.8f);
                    Mv(0f, 1f);
                    bool after = false;
                    yield return Go(2.5f, () =>
                    {
                        after |= F.OnWall;
                        return after;
                    });
                    Mv(0f, 0f);
                    Tap(Key.LeftCtrl);
                    yield return Go(2f, () => Settled(0.4f));
                    F.Gear = gear;
                    Log($"   gear on, block {h:0.0} m, W held over the edge: {(took ? "the free climb took the edge itself" : "the body's own climb down")}; held back {F.DownHolds - d0} time(s); S toward the block at once: {(held ? "TOOK HOLD" : "no hold")} (feet at {yHeld:0.00} m); keys up, W at it: {(after ? "took hold" : "no hold")}");
                    if (took) continue;
                    if (held) Fail($"gear on, block {h:0.0} m: a new hold after the climb down with a key still held");
                    if (F.DownHolds == d0) Fail($"gear on, block {h:0.0} m: the climb down did not hold the next hold back");
                    if (!after) Fail($"gear on, block {h:0.0} m: the keys were up once, and he still takes no hold");
                }
            }
            if (Want("catch"))
            {
                Log("-- catching a face in the air"); foreach (var f in new[] { f75, f90 }) foreach (float wait in new[] { 0.1f, 0.25f, 0.4f, 0.55f, 0.7f })
                {   if (named != "" && !$"{f.Name} {wait:0.00}".Contains(named)) continue;   // off the edge with W, then S back toward the face
                    yield return PutTop(Edge(f, f.Gap > 0f ? -2.6f : 0f) + Vector3.forward * 1f, Vector3.back); F.Gear = false; /* with the gear, walking at the edge takes the face: he walks off without it and has it on in the air */ /* B19: without the gear the body now turns and hangs on an edge this high at a walk: he runs off it (Shift) */ if (f.Gap <= 0f) FreeClimbKeys.Hold(Key.LeftShift, true); Mv(0f, 1f); yield return Go(3f, () => H.Player.transform.position.z < TopZ(f) + 0.1f && !H.Player.Grounded); FreeClimbKeys.Hold(Key.LeftShift, false); F.Gear = true; Mv(0f, 0f); yield return Go(wait); int c0 = F.Catches; float fell = 6f - H.Player.transform.position.y; Mv(0f, -1f); feetT = 0f; yield return Go(2f, () => F.OnWall || Settled(0.3f)); bool got = F.Catches > c0; if (!got && F.OnWall) { Log($"   {f.Name}: S after {wait:0.00} s: fell to the ground, S still held took the face from there"); } Log($"   {f.Name}: walked off, S after {wait:0.00} s ({fell:0.0} m down): {(got ? "caught" : "missed")} ({F.CatchNote}), {rec.CamJerk:0.0} cm camera"); if (!got) { Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); if (F.OnWall) { Tap(Key.LeftCtrl); yield return Go(3f, () => Settled(0.5f)); } yield return Go(0.7f); Check($"{f.Name}: missed after {wait:0.00} s", rec, float.NaN, false); if (f.Gap <= 0f && wait < 0.5f) Fail($"{f.Name}: S after {wait:0.00} s did not catch the face"); continue; }
                    Mv(0f, 0f); yield return Go(1f); Tap(Key.LeftCtrl); yield return Go(5f, () => Settled(0.5f)); yield return Go(0.7f); Check($"{f.Name}: caught after {wait:0.00} s", rec, float.NaN);
                }
                foreach (var (how, wait, stam, want) in new[] { ("let go, W again", 0.15f, 100f, true), ("let go, W again", 0.35f, 100f, true), ("let go, W again", 0.55f, 100f, true), ("let go, W again, tired", 0.25f, 6f, false), ("let go, W kept down", 0f, 100f, false), ("pushed off, W", 0.1f, 100f, false) })
                {
                    yield return Attach(Foot(f90), Vector3.forward); yield return Go(6f, () => F.Hips.y > 4.6f); if (how[0] == 'p') { Mv(0f, -1f); yield return Go(0.05f); Tap(Key.Space); yield return Go(1.5f, () => !F.OnWall); Mv(0f, 0f); } else { if (!how.Contains("kept")) { Mv(0f, 0f); yield return Go(0.2f); } H.Body.Stamina = stam; Tap(Key.LeftCtrl); yield return Go(0.5f, () => !F.OnWall); }
                    int c0 = F.Catches; if (wait > 0f) { yield return Go(wait); Mv(0f, 1f); } yield return Go(3f, () => F.OnWall || Settled(0.2f)); bool got = F.Catches > c0; Log($"   {how} ({wait:0.00} s): {(got ? "caught" : "fell")} ({F.CatchNote})"); if (got != want) Fail($"catch, {how} {wait:0.00} s: {(got ? "caught" : "fell")}"); Mv(0f, 0f); yield return Go(0.8f); if (F.OnWall) Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f)); yield return Go(0.7f); Check($"face 90: {how} {wait:0.00} s", rec, float.NaN);
                }
            }
            if (Want("catch"))
            {
                // he does not fall down face 65 from its top (he slides): he is dropped beside it, 0.9 m off, and takes it with W
                foreach (float wait in new[] { 0.1f, 0.25f, 0.4f }) foreach (float up in new[] { 4.5f, 3f })
                {
                    float z = TopZ(f65) - (6f - up) / Mathf.Tan(65f * Mathf.Deg2Rad) - 0.9f; yield return Put(f65.Foot + Vector3.back * 3f, Vector3.forward); H.Player.Teleport(new Vector3(f65.X, up, z), 0f); yield return Go(wait); int c0 = F.Catches; float v = up - H.Player.transform.position.y; Mv(0f, 1f); feetT = 0f; yield return Go(2f, () => F.OnWall || Settled(0.3f)); bool got = F.OnWall && H.Player.transform.position.y > 0.5f; Log($"   face 65: dropped from {up:0.0} m, W after {wait:0.00} s ({v:0.00} m down): {(F.Catches > c0 ? $"caught in the air ({F.CatchNote})" : got ? "taken while he slid along it" : "missed")}, feet at {H.Player.transform.position.y:0.0} m"); if (!got) Fail($"face 65: dropped, W after {wait:0.00} s: missed ({F.CatchNote})");
                    Mv(0f, 0f); yield return Go(1f); if (F.OnWall) Tap(Key.LeftCtrl); yield return Go(5f, () => Settled(0.5f)); yield return Go(0.7f); Check($"face 65: caught from {up:0.0} m after {wait:0.00} s", rec, float.NaN);
                }
            }
            if (Want("keys"))
            {
                Log("-- CLIMB-1e: C on the wall, W and Space in one frame, the mouse swung off the face");
                yield return Attach(Foot(f90), Vector3.forward); yield return Go(3f, () => F.Hips.y > 2.5f); Mv(0f, 0f); yield return Go(0.3f); rec = null; Tap(Key.C); yield return Go(1f); float far = (H.Player.transform.position - H.StartPoint).magnitude; Log($"   C on the wall: {far:0.00} m from the start, on the wall {F.OnWall}, climbing {H.Mix.Climbing}, grounded {H.Player.Grounded}"); if (far > 0.5f || F.OnWall || H.Mix.Climbing) Fail($"C on the wall: {far:0.0} m from the start");
                // B17: a move that is nobody's climb (a lane key) ends the free-climb hold, and the body's own climb
                {
                    yield return Attach(Foot(f90), Vector3.forward);
                    yield return Go(3f, () => F.Hips.y > 2.5f);
                    Mv(0f, 0f);
                    yield return Go(0.3f);
                    int m0 = F.MovedOff;
                    bool held = F.OnWall;
                    Tap(Key.Digit3);
                    yield return Go(0.5f);
                    float off = Mathf.Abs(H.Player.transform.position.x - H.Course.Lanes[H.LaneAt].X);
                    Log($"   key 3 on the wall (held {held}): on the wall {F.OnWall}, moved off {F.MovedOff - m0}, {off:0.00} m off the lane's middle, grounded {H.Player.Grounded}");
                    if (!held || F.OnWall || F.MovedOff != m0 + 1 || off > 0.5f) Fail("key 3 on the wall: the hold was not ended by the move");
                    var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - 1.4f) < 0.05f);
                    yield return Put(new Vector3(b.X, 0f, b.ZFront - 0.9f), Vector3.forward, false);
                    Mv(0f, 1f);
                    yield return Go(0.4f);
                    Tap(Key.Space);
                    yield return Go(2f, () => H.Mix.Climbing);
                    bool climbed = H.Mix.Climbing;
                    int c0 = H.Climber.MovedOff;
                    yield return Go(0.2f);
                    Mv(0f, 0f);
                    Tap(Key.Digit3);
                    yield return Go(0.5f);
                    off = Mathf.Abs(H.Player.transform.position.x - H.Course.Lanes[H.LaneAt].X);
                    Log($"   key 3 in the body's own climb of the 1.4 m block (climbing {climbed}): climbing {H.Mix.Climbing}, moved off {H.Climber.MovedOff - c0}, {off:0.00} m off the lane's middle");
                    if (!climbed || H.Mix.Climbing || H.Climber.MovedOff != c0 + 1 || off > 0.5f) Fail("key 3 in the body's own climb: the climb was not ended by the move");
                    yield return Go(0.5f);
                }
                foreach (var f in new[] { f65, f90 }) { int t0 = F.FromTops; yield return PutTop(Edge(f) + Vector3.forward * 0.35f, Vector3.back); yield return Go(0.3f); Mv(0f, 1f); Tap(Key.Space); yield return Go(1.5f, () => F.OnWall); Log($"   {f.Name}: W and Space in one frame at the top edge: {(F.FromTops > t0 ? "MY HOLD TOOK THE KEY" : "the key is not mine")} ({F.TopNote}; {(H.Mix.Climbing ? "a climb of the body's own" : "no climb")}, jumps {H.Climber.Act.Jumps})"); if (F.FromTops > t0) Fail($"{f.Name}: Space at the top edge started the hold from the top ({F.TopNote})"); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); if (F.OnWall) { Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f)); } Mv(0f, 0f); yield return Go(1f); Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f)); }
                foreach (float side in new[] { 130f, -130f }) { yield return Attach(Foot(f90), Vector3.forward); yield return Go(3f, () => F.Hips.y > 3f); Mv(0f, 0f); yield return Go(0.5f); float t = 0f; yield return Go(2f, () => { float s = Mathf.Min(0.4f - t, Time.deltaTime); if (s > 0f) { H.Camera.Yaw += side * s / 0.4f; t += s; } return false; }); Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f)); yield return Go(0.7f); Check($"face 90: mouse swung {side:0} deg", rec, float.NaN); }
            }
            if (Want("shapes"))
            {
                Log("-- CLIMB-1c: the ridge, the spire, the overhang"); int ov = F.Overs; yield return ToTop("ridge 60, W held over it", PlaygroundFreeClimb.RidgeFoot + Vector3.back * 0.9f, Vector3.forward, float.NaN); Log($"   ridge: {F.Way}; ends at z {H.Player.transform.position.z - PlaygroundFreeClimb.FootZ:0.0} m past its foot"); if (F.Overs == ov || H.Player.transform.position.z < PlaygroundFreeClimb.FootZ + 2.5f || H.Player.transform.position.y > 0.4f) Fail($"ridge: not over it and down the far side ({F.Way})");
                yield return ToTop("ridge 60, from the far side", PlaygroundFreeClimb.RidgeFoot + Vector3.forward * (2f * PlaygroundFreeClimb.RidgeH / Mathf.Tan(60f * Mathf.Deg2Rad) + 0.9f), Vector3.back, float.NaN); if (H.Player.transform.position.z > PlaygroundFreeClimb.FootZ + 0.5f) Fail("ridge, from the far side: not over it");
                foreach (var (name, foot) in new[] { ("spire", PlaygroundFreeClimb.SpireFoot), ("overhang", PlaygroundFreeClimb.OverhangFoot) }) { yield return Attach(foot + Vector3.back * 0.9f, Vector3.forward); float felt = 0f; yield return Go(12f, () => { felt = F.FeelW > 0.99f ? felt + Time.deltaTime : 0f; return !F.OnWall || felt > 1.9f; }); string note = F.Note; bool sign = felt > 1.9f; float y = F.Hips.y; Mv(0f, 0f); yield return Go(0.5f); bool stops = F.FeelW < 0.1f; Mv(0f, -1f); yield return Go(10f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f); Log($"   {name}: {(sign ? "the sign" : "NO SIGN")} at hips {y:0.0} m ({F.Way}; {note}), the sign {(stops ? "ends" : "GOES ON")} when W is let go, climbs down again"); if (!sign || !stops) Fail($"{name}: no sign, or it goes on ({note}; {F.Way})"); Check(name + ": up to the sign, down", rec, float.NaN); }
            }
            if (Want("clips"))
            {
                // B22 (the Lead, 12-23): the fall's clips stepped raw on his body: no blend, no IK, nothing of the climb. Is the knee whip in the clip?
                Log("-- the fall's clips, raw on his body (no blend, no IK): the most a joint moves against his hips in one step of 1/60 s");
                yield return Put(Foot(f90) + Vector3.back * 4f, Vector3.forward);
                var an = H.Mix.Anim;
                var hb = an.GetBoneTransform(HumanBodyBones.Hips);
                var jb = new[] { HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.Head };
                float upSpeed = 3.3f / Mathf.Max(0.3f, F.S.getUpS);
                foreach (var (nm, from, to, speed) in new[] { ("fc tumble roll", 0.4f, 2.5f, 1f), ("fc tumble roll", 0.4f, 2.5f, 2.1f), ("fc tumble roll", 0.4f, 2.5f, 3.4f), ("fc fall flat", 0f, 0.9f, 1f), ("fc fall flat", 0f, 0.9f, 3f), ("fc get up face", 2f, 5.3f, 1f), ("fc get up face", 2f, 5.3f, upSpeed), ("fc air b", 0f, 4.4f, 1f), ("fc air c", 0f, 3.2f, 1f), ("fc air c", 4.35f, 5.2f, 1.2f), ("fc air c", 6.5f, 8.5f, 1.6f), ("fc slide back", 1.9f, 2.5f, 0.5f), ("fc get up b", 4.6f, 8.2f, 2.1f), ("fc get up c", 0.45f, 1.7f, 1.05f), ("fc get up back", 2.9f, 5.7f, 1.75f) })
                {
                    var c = F.S.Get(nm);
                    if (c == null || !c.clip)
                    {
                        Log($"   {nm}: no clip");
                        continue;
                    }
                    var rootP = an.transform.position;
                    var rootR = an.transform.rotation;
                    var was = new Vector3[jb.Length];
                    var wasOwn = new Vector3[jb.Length];
                    float most = 0f, mostOwn = 0f, mostAt = 0f, mostOwnAt = 0f;
                    string mostB = "", mostOwnB = "", big = "";
                    bool have = false;
                    for (float ct = from; ct <= to; ct += speed / 60f)
                    {
                        c.clip.SampleAnimation(an.gameObject, ct);
                        var inv = Quaternion.Inverse(hb.rotation);
                        for (int i = 0; i < jb.Length; i++)
                        {
                            var b = an.GetBoneTransform(jb[i]);
                            var q = b.position - hb.position;
                            var own = inv * q;
                            if (have)
                            {
                                float d = (q - was[i]).magnitude, dOwn = (own - wasOwn[i]).magnitude;
                                if (d > most)
                                {
                                    most = d;
                                    mostAt = ct;
                                    mostB = jb[i].ToString();
                                }
                                if (dOwn > mostOwn)
                                {
                                    mostOwn = dOwn;
                                    mostOwnAt = ct;
                                    mostOwnB = jb[i].ToString();
                                }
                                if (dOwn > 0.3f && big.Length < 200) big += $" {jb[i]} {dOwn * 100f:0} cm at {ct:0.00} s;";
                            }
                            was[i] = q;
                            wasOwn[i] = own;
                        }
                        have = true;
                    }
                    an.transform.SetPositionAndRotation(rootP, rootR);
                    Log($"   {nm}, {from:0.0} to {to:0.0} s at x{speed:0.0}: as seen {most * 100f:0.0} cm ({mostB} at {mostAt:0.00} s); in his hips' own axes {mostOwn * 100f:0.0} cm ({mostOwnB} at {mostOwnAt:0.00} s){(big != "" ? "; over 30 cm in his own axes:" + big : "")}");
                }
                // the same clip through a graph of its own (as the fall plays it), beside the sampling above: his left knee in his hips' own axes
                {
                    var c = F.S.Get("fc get up face");
                    var rootP = an.transform.position;
                    var rootR = an.transform.rotation;
                    var kn = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                    foreach (int how in new[] { 0, 1, 2 })
                    {
                        var g = UnityEngine.Playables.PlayableGraph.Create("FreeClimbRaw");
                        g.SetTimeUpdateMode(UnityEngine.Playables.DirectorUpdateMode.Manual);
                        var cp = UnityEngine.Animations.AnimationClipPlayable.Create(g, c.clip);
                        cp.SetApplyFootIK(how == 2);
                        UnityEngine.Playables.PlayableExtensions.SetSpeed(cp, 0);
                        var o = UnityEngine.Animations.AnimationPlayableOutput.Create(g, "FreeClimbRaw", an);
                        UnityEngine.Playables.PlayableOutputExtensions.SetSourcePlayable(o, cp);
                        string line = "";
                        Vector3 was = Vector3.zero;
                        float most = 0f, mostAt = 0f;
                        for (float ct = 2.0f; ct <= 5.3f; ct += 1f / 60f)
                        {
                            if (how == 0) c.clip.SampleAnimation(an.gameObject, ct);
                            else
                            {
                                UnityEngine.Playables.PlayableExtensions.SetTime(cp, ct);
                                g.Evaluate(0f);
                            }
                            var q = Quaternion.Inverse(hb.rotation) * (kn.position - hb.position);
                            if (ct > 2.0f && (q - was).magnitude > most)
                            {
                                most = (q - was).magnitude;
                                mostAt = ct;
                            }
                            was = q;
                            if (ct > 2.93f && ct < 3.12f) line += $" {ct:0.000}: ({q.x * 100f:0} {q.y * 100f:0} {q.z * 100f:0})";
                        }
                        g.Destroy();
                        an.transform.SetPositionAndRotation(rootP, rootR);
                        Log($"   fc get up face, {(how == 0 ? "sampled" : how == 1 ? "through a graph, foot IK off (as the fall plays it)" : "through a graph, foot IK on")}: left knee {most * 100f:0.0} cm in 1/60 s at most (at {mostAt:0.00} s); cm in his hips' axes:{line}");
                    }
                }
                // FC_TRACE=1 only (it takes the walker's controller off his body for a moment): the same clip in the running game, over his body's own animation
                // as the fall plays it, with and without that animation under it. What the animator gives before any IK (the body's own trace)
                if (trace)
                {
                    var c = F.S.Get("fc get up face");
                    var ctl0 = an.runtimeAnimatorController;
                    foreach (bool under in new[] { true, false })
                    {
                        if (!under) an.runtimeAnimatorController = null;
                        var g = UnityEngine.Playables.PlayableGraph.Create("FreeClimbRawLive");
                        g.SetTimeUpdateMode(UnityEngine.Playables.DirectorUpdateMode.GameTime);
                        var cp = UnityEngine.Animations.AnimationClipPlayable.Create(g, c.clip);
                        cp.SetApplyFootIK(false);
                        UnityEngine.Playables.PlayableExtensions.SetSpeed(cp, 0);
                        var o = UnityEngine.Animations.AnimationPlayableOutput.Create(g, "FreeClimbRawLive", an);
                        UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions.SetSortingOrder(o, 2000);
                        UnityEngine.Playables.PlayableOutputExtensions.SetSourcePlayable(o, cp);
                        g.Play();
                        string line = "";
                        Vector3 was = Vector3.zero;
                        float most = 0f, mostAt = 0f;
                        bool have = false;
                        for (float ct = 2.7f; ct <= 3.4f; ct += 2.2f / 60f)
                        {
                            UnityEngine.Playables.PlayableExtensions.SetTime(cp, ct);
                            yield return null;
                            yield return new WaitForEndOfFrame();
                            var m = System.Text.RegularExpressions.Regex.Match(H.Mix.Trace, @"kneeL \(([-\d.]+) ([-\d.]+) ([-\d.]+)\).*? hips \(([-\d.]+) ([-\d.]+) ([-\d.]+)\)");
                            if (!m.Success) continue;
                            float P(int i) => float.Parse(m.Groups[i].Value, System.Globalization.CultureInfo.InvariantCulture);
                            var q = new Vector3(P(1) - P(4), P(2) - P(5), P(3) - P(6));
                            if (have && (q - was).magnitude > most)
                            {
                                most = (q - was).magnitude;
                                mostAt = ct;
                            }
                            have = true;
                            was = q;
                            if (ct > 2.9f && ct < 3.15f) line += $" {ct:0.00}: ({q.x * 100f:0} {q.y * 100f:0} {q.z * 100f:0})";
                        }
                        g.Destroy();
                        an.runtimeAnimatorController = ctl0;
                        Log($"   fc get up face in the running game at x2.2, {(under ? "over his body's own animation" : "his body's own animation taken off")}: left knee against his hips {most * 100f:0} cm in a frame at most (at {mostAt:0.00} s), before any IK; cm:{line}");
                        yield return Go(0.3f);
                    }
                }
                yield return Go(0.5f);
            }
            if (Want("tune"))
            {
                // B24: the panel's jump height, jump air time and warning shake, and that they live through a Play restart
                var T = Object.FindAnyObjectByType<PlaygroundFeelTune>();
                var act = H.Player.GetComponent<GE.Survival.Move.MoveAct>();
                var file = System.IO.Path.Combine(Application.temporaryCachePath, "gate_tune.txt");
                float g0 = T.Gravity;
                foreach (var (hh, tt) in new[] { (0.51f, 0.65f), (0.51f, 0.45f), (0.51f, 0.9f), (1f, 0.65f), (1f, 0.85f), (0.51f, 0.65f) })
                {
                    T.JumpHeight = hh;
                    T.JumpAir = tt;
                    yield return Put(Foot(f90) + Vector3.back * 4f, Vector3.back);
                    Mv(0f, 0f);
                    yield return Go(0.5f);
                    float y0 = H.Player.transform.position.y, top = 0f, air = 0f, health = PlaygroundFreeClimbHealth();
                    Tap(Key.Space);
                    yield return Go(2f, () =>
                    {
                        float up = H.Player.transform.position.y - y0;
                        top = Mathf.Max(top, up);
                        if (up > 0.02f) air += Time.deltaTime;
                        return false;
                    });
                    Log($"-- jump at height {hh:0.00} m, air time {tt:0.00} s: he rose {top:0.00} m and was in the air {air:0.00} s; health {health:0} to {PlaygroundFreeClimbHealth():0}");
                    if (Mathf.Abs(top - hh) > 0.12f || Mathf.Abs(air - tt) > 0.08f) Fail($"jump at {hh:0.00} m and {tt:0.00} s: he rose {top:0.00} m in {air:0.00} s");
                    if (PlaygroundFreeClimbHealth() < health) Fail($"jump at {hh:0.00} m: it hurt him");
                }
                // a fall that is no jump, with a slow jump set
                T.JumpHeight = 0.6f;
                T.JumpAir = 0.9f;
                yield return Attach(Foot(f90), Vector3.forward);
                yield return Go(3f, () => F.Hips.y > 2.5f);
                Mv(0f, 0f);
                Tap(Key.LeftCtrl);
                yield return Go(0.3f);
                Log($"   let go of the wall with a slow jump set: gravity {T.Gravity:0.0} in the fall ({g0:0.0} built in)");
                if (!H.Player.Grounded && Mathf.Abs(T.Gravity - g0) > 0.01f) Fail($"a fall that is no jump has the jump's gravity ({T.Gravity:0.0})");
                yield return Go(1.5f);

                // the restart: written, set back, read by a new one
                PlaygroundFeelTune.TestPath = file;
                F.S.warnShake = 2.5f;
                F.S.rateUp = 1.77f;
                F.S.wallFall = 2;
                F.S.slopeTumble = 1;
                float side0 = F.S.lineSide, thick0 = F.S.lineThick;
                F.S.lineOn = false;
                F.S.lineOld = true;
                F.S.lineSide = -0.5f;
                F.S.lineUp = 0.3f;
                F.S.lineLong = 1.1f;
                F.S.lineThick = 9f;
                T.Save();
                var wrote = System.IO.File.ReadAllText(file).Replace("\n", ", ");
                T.BackToBuilt();
                yield return null;
                float shakeBuilt = F.S.warnShake;
                bool lineBuilt = F.S.lineOn && !F.S.lineOld && F.S.lineSide == side0 && F.S.lineThick == thick0;
                var N2 = new GameObject("gate tune").AddComponent<PlaygroundFeelTune>();
                N2.enabled = false;
                N2.Begin(F.S, H.Player, act, F);
                Log($"   restart: written '{wrote}'; as built shake {shakeBuilt:0.0}; read again: shake {F.S.warnShake:0.0}, speed up {F.S.rateUp:0.00}, jump {N2.JumpHeight:0.00} m {N2.JumpAir:0.00} s");
                if (F.S.wallFall != 2 || F.S.slopeTumble != 1 || F.S.getUp != Built.getUp || shakeBuilt != Built.warnShake || F.S.warnShake != 2.5f || Mathf.Abs(F.S.rateUp - 1.77f) > 0.001f || Mathf.Abs(N2.JumpHeight - 0.6f) > 0.001f || Mathf.Abs(N2.JumpAir - 0.9f) > 0.001f) Fail("the sliders did not come through the restart");
                if (!lineBuilt || F.S.lineOn || !F.S.lineOld || F.S.lineSide != -0.5f || F.S.lineUp != 0.3f || F.S.lineLong != 1.1f || F.S.lineThick != 9f) Fail("the stamina line's rows do not live through a restart");
                Object.Destroy(N2.gameObject);
                T.BackToBuilt();
                PlaygroundFeelTune.TestPath = null;
                System.IO.File.Delete(file);
                yield return Go(0.2f);

                // the shake: his elbow's way in 1 s at 14 stamina
                foreach (float k in new[] { 0f, 1f, 3f })
                {
                    F.S.warnShake = k;
                    yield return Attach(Foot(f90), Vector3.forward);
                    yield return Go(3f, () => F.Hips.y > 2.5f);
                    Mv(0f, 0f);
                    var el = H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                    var hd = H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftHand);
                    Vector3 e0 = el.position, h0 = hd.position;
                    float eMost = 0f, hMost = 0f;
                    bool first = true;
                    System.Action look = () =>
                    {
                        if (first)
                        {
                            e0 = el.position;
                            h0 = hd.position;
                            first = false;
                        }
                        eMost = Mathf.Max(eMost, (el.position - e0).magnitude);
                        hMost = Mathf.Max(hMost, (hd.position - h0).magnitude);
                    };
                    yield return Go(0.5f);
                    H.Mix.AfterPose += look;
                    yield return Go(1.5f, () =>
                    {
                        H.Body.Stamina = 13f;
                        return false;
                    });
                    H.Mix.AfterPose -= look;
                    Log($"   warning shake x{k:0}: elbow {eMost * 100f:0.0} cm, hand {hMost * 100f:0.0} cm off its hold");
                    if (k == 0f && eMost > 0.03f) Fail($"warning shake 0: his elbow still moves {eMost * 100f:0.0} cm");
                    if (hMost > 0.05f) Fail($"warning shake x{k:0}: his hand comes {hMost * 100f:0.0} cm off the hold");
                    H.Body.Stamina = 100f;
                }
                F.S.warnShake = Built.warnShake;
                Tap(Key.LeftCtrl);
                yield return Go(1.5f);
            }
            if (Want("jumpin"))
            {
                // B25: the higher jump against the holds: into a wall, at a slope from short of its foot, and the lunge (which is not a jump)
                var T = Object.FindAnyObjectByType<PlaygroundFeelTune>();
                foreach (var (hh, tt) in new[] { (0.51f, 0.65f), (0.75f, 0.75f), (1f, 0.85f) })
                {
                    T.JumpHeight = hh;
                    T.JumpAir = tt;
                    yield return Go(0.1f);
                    Log($"-- jumping at the holds, jump {hh:0.00} m in {tt:0.00} s");
                    foreach (var what in new[] { "face 90", "50 rock", "55 rock", "60 rock" })
                    {
                        foreach (float off in new[] { 0.45f, 1f, 1.6f, 2.4f })
                        {
                            Vector3 at;
                            bool wall = what == "face 90";
                            if (wall) at = f90.Foot + Vector3.back * (off + 2f);
                            else Lane(what, -off - 2f, out at);
                            yield return Put(at, Vector3.forward);
                            yawFor = 0f;
                            float z = at.z + 2f, y0 = H.Player.transform.position.y;
                            int j0 = H.Climber.Act.Jumps, a0 = F.Attaches, c0 = F.Catches, n0 = F.Tumbles;
                            Mv(0f, 1f);
                            yield return Go(3f, () => H.Player.transform.position.z >= z);
                            Tap(Key.Space);
                            float t = 0f, on = -1f, hips = 0f;
                            yield return Go(2.5f, () =>
                            {
                                t += Time.deltaTime;
                                if (on < 0f && F.OnWall)
                                {
                                    on = t;
                                    hips = F.Hips.y - y0;
                                }
                                return false;
                            });
                            string nm = $"{what}, jump {hh:0.00} m from {off:0.0} m before it";
                            Log($"   {nm}: jumped {H.Climber.Act.Jumps - j0}, holds after {on:0.00} s with his hips {hips:0.0} m up, took hold {F.Attaches - a0} times, in the air {F.Catches - c0}, tumbled {F.Tumbles - n0} ({F.Note})");
                            if (on < 0f) Fail($"{nm}: he does not take hold ({F.Note})");
                            if (F.Attaches - a0 > 1) Fail($"{nm}: took hold {F.Attaches - a0} times");
                            Mv(0f, 0f);
                            yield return Go(0.3f);
                            if (F.OnWall) Tap(Key.LeftCtrl);
                            yield return Go(5f, () => Settled(0.5f) && !H.Body.Sliding);
                            Check(nm, rec, float.NaN, false);
                        }
                    }
                    foreach (var f in new[] { f65, f90 })
                    {
                        yield return Attach(Foot(f), Vector3.forward);
                        Mv(0f, 0f);
                        yield return Go(0.8f);
                        float y0 = F.Hips.y;
                        Tap(Key.Space);
                        yield return Go(0.1f);
                        yield return Go(2.5f, () => F.Now == FreeClimber.Mode.On);
                        float up = F.Hips.y - y0;
                        Mv(0f, -1f);
                        yield return Go(0.05f);
                        Tap(Key.Space);
                        yield return Go(2f, () => !F.OnWall);
                        float gOff = T.Gravity;
                        Mv(0f, 0f);
                        yield return Go(3f, () => Settled(0.5f));
                        Log($"   {f.Name}, the lunge with that jump set: up {up:0.00} m; pushing off, gravity {gOff:0.0}");
                        if (up < 0.3f) Fail($"{f.Name}: the lunge goes up only {up:0.00} m");
                    }
                }
                T.BackToBuilt();
                yield return Go(0.2f);
            }
            if (Want("topview"))
            {
                // what the player sees as he goes over the edge into the hold: the game's own camera, ten a second
                foreach (var (nm, at) in new[] { ("90", Edge(f90)), ("55", Edge(fc.First(x => Mathf.Abs(x.Deg - 55f) < 1f))), ("block", CornerTop(PlaygroundFreeClimb.FarZ.x)) })
                {
                    yield return PutTop(at + Vector3.forward * 0.9f, Vector3.back);
                    F.Gear = true;
                    yield return Go(0.6f);
                    Mv(0f, 1f);
                    yield return Go(3f, () => F.OnWall);
                    Film(0.1f);
                    yield return Go(2f);
                    Mv(0f, 0f);
                    Sheet($"topview_{nm}", 5, 20);
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(5f, () => Settled(0.5f));
                }
            }
            if (Want("turnfeet"))
            {
                // B25 (the director, 12-23: the legs push out too much from the ledge into the climb-down pose): how far his toes are from the face
                Log("-- the turn from the top onto the face: his toes from the face");
                FreeClimber.FeetHold = !only.Contains("before");
                foreach (var (h, from) in new[] { (2.4f, 0.9f), (2.4f, 0.65f), (3.2f, 0.9f), (6f, 0.9f), (2.2f, 1.3f), (2.2f, 0.9f) })
                {
                    Vector3 edge;
                    if (h > 4f) edge = Edge(f90);
                    // the block of the director's film, beside the gap: its side with nothing in front
                    else if (h < 2.3f) edge = CornerTop(PlaygroundFreeClimb.FarZ.x);
                    else
                    {
                        var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
                        edge = new Vector3(b.X, b.H, b.ZFront);
                    }
                    var toe = new[] { H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes), H.Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes) };
                    var kneeB = new[] { H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg), H.Mix.Anim.GetBoneTransform(HumanBodyBones.RightLowerLeg) };
                    int took = F.FromTops;
                    float took0 = 0f;
                    float t = 0f, most = 0f, mostT = 0f, past = 0f, low = 0f, deep = 0f, stepMost = 0f, stepT = 0f;
                    var was = new Vector3[4];
                    bool have = false;
                    string line = "", mostAt = "";
                    int n = 0, stepK = 0;
                    float ground = edge.y - h, drop = 0f;
                    float kick = 0f, kickT = 0f, rest = 0f, stride = 0f;
                    var hipWas = Vector3.zero;
                    var fine = new List<string>();
                    System.Action look = () =>
                    {
                        // from the moment the hips are past the edge
                        // the body's own way after the turn: the braced drop, he pushes off from the face to land. Said apart, not held to the limits
                        bool away = H.Mix.Climbing && H.Mix.ClimbNow != null && H.Mix.ClimbNow.name == "climb braced drop turned";
                        bool begun = edge.z - hips.position.z > 0f && (F.OnWall || H.Mix.Climbing);
                        float far = 0f;
                        for (int i = 0; i < 2; i++)
                        {
                            foreach (var (q, k) in new[] { (toe[i].position, i), (kneeB[i].position, i + 2) })
                            {
                                // against his own hips: the whole body goes over the edge fast
                                float st = (q - was[k] - (hips.position - hipWas)).magnitude;
                                if (have && st > stepMost)
                                {
                                    stepMost = st;
                                    stepT = t;
                                    stepK = k;
                                }
                                was[k] = q;
                                if (q.y < edge.y - 0.1f) deep = Mathf.Max(deep, q.z - edge.z);
                            }
                            // a foot still over the top is on its way
                            // and one this near the ground is landing: he comes down a step out from the face
                            if (toe[i].position.y < edge.y - 0.05f && toe[i].position.y > ground + 0.55f)
                            {
                                if (away) drop = Mathf.Max(drop, edge.z - toe[i].position.z);
                                else far = Mathf.Max(far, edge.z - toe[i].position.z);
                            }
                        }
                        have = true;
                        hipWas = hips.position;
                        // the first half is still the step he walked with
                        if (F.OnWall && F.InT <= F.S.topTakeS * 0.5f) stride = Mathf.Max(stride, hips.position.z - Mathf.Min(toe[0].position.z, toe[1].position.z));
                        else if (F.OnWall)
                        {
                            // B28: legs under him: how far a toe is out beyond his own hips
                            float beyond = hips.position.z - Mathf.Min(toe[0].position.z, toe[1].position.z);
                            if (beyond > kick)
                            {
                                kick = beyond;
                                kickT = F.InT;
                            }
                            if (F.InT > F.S.topTakeS + 0.15f) rest = Mathf.Max(rest, far);
                        }
                        if (only.Contains("fine")) fine.Add($"{t:0.000} {F.Now} in {F.InT:0.00} toes {edge - toe[0].position} {edge - toe[1].position} knees {edge - kneeB[0].position} {edge - kneeB[1].position} hips {edge - hips.position}");
                        if (!begun || t > 3f) return;
                        if (far > 0.25f) past += Time.deltaTime;
                        // both feet well under the edge: from here they belong at the face
                        if ((!F.OnWall || F.InT < 0.7f) && toe[0].position.y < edge.y - 0.4f && toe[1].position.y < edge.y - 0.4f) low = Mathf.Max(low, far);
                        if (far > most)
                        {
                            most = far;
                            mostT = t;
                            mostAt = $"{F.Now} {(H.Mix.Climbing && H.Mix.ClimbNow != null ? $"{H.Mix.ClimbNow.name} {H.Mix.ClimbClipS:0.00} s" : "")}";
                        }
                        if (n++ % 6 == 0) line += $" {t:0.00}:{(edge.z - toe[0].position.z) * 100f:0}/{(edge.z - toe[1].position.z) * 100f:0}@{edge.y - toe[0].position.y:0.0}";
                    };
                    yield return PutTop(edge + Vector3.forward * from, Vector3.back);
                    F.Gear = true;
                    yield return Go(0.4f);
                    sideAt = edge + Vector3.down * 0.7f;
                    side = new Vector3(-4.2f, 0.3f, -0.6f);
                    int wasW = shotW;
                    shotW = 640;
                    H.Mix.AfterPose += look;
                    Mv(0f, 1f);
                    Film(0.0333f);
                    yield return Go(3.2f, () =>
                    {
                        t += Time.deltaTime;
                        if (took0 <= 0f && F.OnWall) took0 = t;
                        // after the free climb's own last word on the pose
                        H.Mix.AfterPose -= look;
                        H.Mix.AfterPose += look;
                        return F.OnWall && F.InT > 1.2f;
                    });
                    H.Mix.AfterPose -= look;
                    string nm = $"turn {h:0.0} m, from {from:0.00} m";
                    var keep = shots;
                    shots = new List<Texture2D>();
                    foreach (float s in new[] { took0 - 0.07f, took0 + 0.05f, took0 + 0.12f, took0 + 0.19f, took0 + 0.3f, took0 + 0.6f }) shots.Add(keep[Mathf.Clamp(Mathf.RoundToInt(s / 0.0333f), 0, keep.Count - 1)]);
                    Sheet($"turnfeet_{h:0.0}_{from:0.00}{(FreeClimber.FeetHold ? "" : "_before")}", 3, 6);
                    shotW = wasW;
                    side = Vector3.zero;
                    Mv(0f, 0f);
                    bool mine = F.FromTops > took;
                    if (!mine) Fail($"turn {h:0.0} m, from {from:0.00} m: he does not go into the hold ({F.TopNote})");
                    Log($"   {nm}: {(mine ? "the free climb" : "the body's own climb")}; toes at most {most * 100f:0} cm from the face at {mostT:0.00} s ({mostAt}), {low * 100f:0} cm once both feet are 0.4 m under the edge, over 25 cm for {past:0.00} s; out beyond his hips {stride * 100f:0} cm in the first half of the take (his step), then {kick * 100f:0} cm at {kickT:0.00} s of the take, once in the hold {rest * 100f:0} cm from the face; knee or toe in the rock {deep * 100f:0} cm; most in a frame {stepMost * 100f:0} cm at {stepT:0.00} s ({new[] { "left toe", "right toe", "left knee", "right knee" }[stepK]})");
                    if (!mine) Log($"     then as he lets go and drops: toes at most {drop * 100f:0} cm from the face");
                    if (FreeClimber.FeetHold)
                    {
                        if (kick > 0.15f) Fail($"{nm}: his toes are {kick * 100f:0} cm out beyond his hips as he goes over (limit 15)");
                        if (rest > 0.25f) Fail($"{nm}: his toes are {rest * 100f:0} cm from the face once he is in the hold (limit 25)");
                        if (deep > 0.06f) Fail($"{nm}: a knee or toe is {deep * 100f:0} cm in the rock as he turns (limit 6)");
                        if (stepMost > 0.2f) Fail($"{nm}: a knee or toe goes {stepMost * 100f:0} cm in a frame against his hips (limit 20)");
                    }
                    foreach (var x in fine) Log("     fine " + x);
                    Log("     s:left/right cm@under the edge" + line);
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(5f, () => Settled(0.5f));
                }
            }
            if (Want("aim"))
            {
                // B23: the right mouse button aims in the playground now (Coder 5's 1dbad4857): on the hold it must change nothing, after a let-go the rifle comes at once
                yield return Attach(Foot(f90), Vector3.forward);
                yield return Go(3f, () => F.Hips.y > 2.5f);
                Mv(0f, 0f);
                yield return Go(1f);
                var ab = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.Head };
                var aNow = new Vector3[ab.Length];
                float aimMost = 0f;
                // after the free climb's own last word on the pose
                System.Action after = () =>
                {
                    for (int i = 0; i < ab.Length; i++) aNow[i] = H.Mix.Anim.GetBoneTransform(ab[i]).position;
                };
                H.Mix.AfterPose += after;
                yield return Go(0.1f);
                var a0 = (Vector3[])aNow.Clone();
                float aMost = 0f, rLow = 1f;
                string aAt = "";
                bool seen = false;
                FreeClimbKeys.Aim(true);
                yield return Go(1.5f, () =>
                {
                    seen |= H.Mix.Aiming;
                    aimMost = Mathf.Max(aimMost, H.Mix.AimW);
                    rLow = Mathf.Min(rLow, F.RifleK);
                    for (int i = 0; i < ab.Length; i++)
                    {
                        float d = (aNow[i] - a0[i]).magnitude;
                        if (d <= aMost) continue;
                        aMost = d;
                        aAt = ab[i].ToString();
                    }
                    return false;
                });
                H.Mix.AfterPose -= after;
                Log($"-- aim held on the wall: aiming {seen} (the body's aim {aimMost:0.00}), a joint moves {aMost * 100f:0.0} cm at most ({aAt}), the rifle stays on his back {rLow:0.00}, on the wall {F.OnWall}");
                if (!seen) Fail("aim: the right mouse button did not reach Mix.Aiming");
                if (!F.OnWall || aMost > 0.12f || rLow < 0.99f) Fail($"aim held on the wall: {aAt} {aMost * 100f:0.0} cm off its hold, rifle {rLow:0.00}, on the wall {F.OnWall}");
                FreeClimbKeys.Aim(false);
                yield return Go(0.5f);
                Tap(Key.LeftCtrl);
                yield return Go(0.35f);
                float k0 = F.RifleK, tHand = -1f, tt = 0f, last = F.RifleK;
                int ups = 0;
                FreeClimbKeys.Aim(true);
                yield return Go(1.5f, () =>
                {
                    tt += Time.deltaTime;
                    if (F.RifleK > last + 1e-4f) ups++;
                    last = F.RifleK;
                    if (tHand < 0f && F.RifleK <= 0f && H.Mix.StowW <= 0f) tHand = tt;
                    return false;
                });
                FreeClimbKeys.Aim(false);
                float back = 0f;
                yield return Go(1f, () =>
                {
                    back = Mathf.Max(back, Mathf.Max(F.RifleK, H.Mix.StowW));
                    return false;
                });
                Log($"   aim 0.35 s after a let-go: rifle on his back {k0:0.00}, in his hands {tHand:0.00} s later, went back {ups} frame(s); after the aim it goes to his back again {back:0.00}");
                if (tHand < 0f || tHand > 0.6f || ups > 0) Fail($"aim after a let-go: the rifle is in his hands {tHand:0.00} s later (0.6 s at most), went back {ups} frame(s)");
                if (back > 0.01f) Fail($"aim after a let-go: with the button up the rifle goes to his back again ({back:0.00})");
            }
            if (Want("warn"))
            {   // CLIMB-2 B15: the body warns before his stamina runs out; hands and toes stay on the rock
                Log($"-- the warning before his stamina runs out (switch {(F.S.tiredWarns ? "on" : "OFF")}): under {F.S.warnAt:0} / {F.S.warnHardAt:0} / {F.S.warnSlipAt:0}; measured with the shake at x1 (built in: x{Built.warnShake:0.00})");
                F.S.warnShake = 1f;
                yield return Attach(Foot(f90), Vector3.forward);
                // B18: the rifle's way from his back to his hands is seen (it was there in 0.1 s)
                yield return Go(0.6f);
                float rifleWas = F.RifleK, rAt = 0f, rFrom = -1f, rTo = -1f;
                int rTurns = 0;
                float rLast = F.RifleK, rDir = 0f;
                Log($"   the rifle on the hold: mine {F.RifleK:0.00}, the body's own stow {H.Mix.StowW:0.00}, rifle {(H.Mix.Rifle ? H.Mix.Rifle.name : "none")}");
                Mv(0f, 0f);
                Tap(Key.LeftCtrl);
                yield return Go(5f, () =>
                {
                    rAt += Time.deltaTime;
                    float rd = Mathf.Sign(F.RifleK - rLast);
                    if (F.RifleK != rLast && rd != rDir)
                    {
                        rDir = rd;
                        rTurns++;
                    }
                    rLast = F.RifleK;
                    if (rFrom < 0f && F.RifleK < rifleWas) rFrom = rAt;
                    if (rTo < 0f && F.RifleK <= 0f) rTo = rAt;
                    return false;
                });
                Log($"   the rifle: on his back {rifleWas:0.00} on the hold; let go: it stays there {rFrom:0.00} s (his way down and 0.25 s on his feet), then back in his hands over {(rTo >= 0f && rFrom >= 0f ? rTo - rFrom : -1f):0.00} s");
                if (rFrom < 0.25f || rFrom > 1.2f) Fail($"the rifle stayed on his back {rFrom:0.00} s after the let-go (0.25 to 1.2 s)");
                if (rTurns != 1) Fail($"the rifle moved {rTurns} times after the let-go (Left Ctrl), once is meant");
                // B22: the same leaving by S at the bottom (Coder 2's real keys: to his hands, back, and to his hands again)
                yield return Attach(Foot(f90), Vector3.forward);
                Mv(0f, 1f);
                yield return Go(0.8f);
                Mv(0f, -1f);
                yield return Go(5f, () => !F.OnWall);
                Mv(0f, 0f);
                {
                    float at = 0f, from = -1f, to = -1f, last = F.RifleK, dir = 0f, low = 1f;
                    int turns = 0;
                    bool off = F.OnWall;
                    yield return Go(5f, () =>
                    {
                        at += Time.deltaTime;
                        float d = Mathf.Sign(F.RifleK - last);
                        if (F.RifleK != last && d != dir)
                        {
                            dir = d;
                            turns++;
                        }
                        last = F.RifleK;
                        if (!H.Player.Grounded) low = Mathf.Min(low, F.RifleK);
                        if (from < 0f && F.RifleK < 0.999f) from = at;
                        if (to < 0f && F.RifleK <= 0f) to = at;
                        return false;
                    });
                    Log($"   the rifle, down by S to the ground{(off ? " (STILL ON THE WALL)" : "")}: on his back {from:0.00} s more (lowest {low:0.00} in the air), then to his hands over {(to >= 0f && from >= 0f ? to - from : -1f):0.00} s, moved {turns} time(s)");
                    if (off) Fail("the rifle: S did not bring him off the wall at the bottom");
                    else if (turns != 1 || low < 0.99f) Fail($"the rifle moved {turns} times after he left by S at the bottom (lowest {low:0.00} in the air), once is meant");
                }
                if (rifleWas < 0.99f) Fail($"the rifle was not on his back on the hold ({rifleWas:0.00})");
                else if (rTo < 0f || rTo - rFrom < 0.25f) Fail($"the rifle came off his back in {(rTo < 0f ? -1f : rTo - rFrom):0.00} s (0.35 s is meant)");
                yield return Attach(Foot(f90), Vector3.forward);
                yield return Go(3f, () => F.Hips.y > 2f);
                Mv(0f, 0f);
                yield return Go(0.8f);
                var wa = H.Mix.Anim;
                var wSh = wa.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                var wEl = wa.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                var wHa = wa.GetBoneTransform(HumanBodyBones.LeftHand);
                var wTl = wa.GetBoneTransform(HumanBodyBones.LeftToes);
                var wTr = wa.GetBoneTransform(HumanBodyBones.RightToes);
                var left = new[] { 80f, 40f, 20f, 10f };
                var swing = new float[4];
                var stage = new int[4];
                var slips = new int[4];
                float boot = 0f, handMost = 0f;
                for (int k = 0; k < 4; k++)
                {
                    float st = left[k];
                    yield return Go(0.6f, () =>
                    {
                        H.Body.Stamina = st;
                        return false;
                    });
                    int s0 = F.Slips;
                    Vector3 lo = Vector3.one * 99f, hi = Vector3.one * -99f, hlo = lo, hhi = hi, tl = wTl.position, tr = wTr.position;
                    float far = 0f;
                    // B18: what the game's own camera shows of it, calm and at the last stage: three frames each, 0.05 s apart
                    if (k == 0 || k == 3)
                    {
                        shotW = 1280;
                        Film(0.05f);
                        yield return Go(0.16f, () =>
                        {
                            H.Body.Stamina = st;
                            return false;
                        });
                        Sheet(k == 0 ? "warn_calm" : "warn_14", 3, 3);
                        shotW = 480;
                    }
                    yield return Go(3.2f, () =>
                    {
                        H.Body.Stamina = st;
                        var e = wEl.position - wSh.position;
                        lo = Vector3.Min(lo, e);
                        hi = Vector3.Max(hi, e);
                        hlo = Vector3.Min(hlo, wHa.position);
                        hhi = Vector3.Max(hhi, wHa.position);
                        far = Mathf.Max(far, (wTl.position - tl).magnitude, (wTr.position - tr).magnitude);
                        return false;
                    });
                    swing[k] = (hi - lo).magnitude * 100f;
                    stage[k] = F.WarnStage;
                    slips[k] = F.Slips - s0;
                    float hand = (hhi - hlo).magnitude * 100f;
                    if (k > 0) handMost = Mathf.Max(handMost, hand);
                    if (k == 3) boot = far * 100f;
                    Log($"   face 90, at rest with {st:0} stamina: stage {stage[k]}, his elbow swings {swing[k]:0.0} cm, his hand moves {hand:0.0} cm, a boot {far * 100f:0.0} cm, slips {slips[k]}{(F.OnWall ? "" : "; HE IS OFF THE WALL")}");
                }
                if (!F.OnWall) Fail("warn: he left the wall while it warned");
                if (F.S.tiredWarns)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        if (stage[k] != k) Fail($"warn: stage {stage[k]} with {left[k]:0} stamina (it is {k})");
                    }
                    if (swing[1] < swing[0] + 0.5f) Fail($"warn: under {F.S.warnAt:0} his elbow swings {swing[1]:0.0} cm, fresh {swing[0]:0.0}: no shake to see");
                    if (swing[2] < swing[1] * 1.5f) Fail($"warn: under {F.S.warnHardAt:0} his elbow swings {swing[2]:0.0} cm, before {swing[1]:0.0}: no harder");
                    if (handMost > 1.5f) Fail($"warn: his hand moves {handMost:0.0} cm on its hold while he shakes");
                    if (slips[0] + slips[1] + slips[2] > 0) Fail("warn: a boot slipped above the last threshold");
                    if (slips[3] < 1 || boot < 8f) Fail($"warn: under {F.S.warnSlipAt:0}: {slips[3]} slips, a boot went {boot:0.0} cm");
                }
                else if (stage[3] != 0 || slips[3] > 0 || swing[3] > swing[0] + 0.5f) Fail($"warn: switched off, stage {stage[3]}, slips {slips[3]}, elbow {swing[3]:0.0} cm for {swing[0]:0.0}");
                F.S.warnShake = Built.warnShake;
                H.Body.ResetStamina();
                Tap(Key.LeftCtrl);
                yield return Go(4f, () => Settled(0.5f));
                yield return Go(0.5f);
            }
            if (Want("tired"))
            {   // the director, 12-23: out of stamina he falls, and it hurts by the height; W stays down all the way, and must not catch him
                Log($"-- out of stamina: a fall from the wall, down the slope on the 55 lane (switch {(F.S.tiredTumbles ? "on" : "OFF")}); W held throughout");
                var pg = Object.FindAnyObjectByType<PlaygroundFreeClimb>();
                // B26: the panel's choices: "wall1", "wall2", "slope1", "up1", "up2" beside "tired"
                string picks = "";
                F.S.wallFall = Want("wall1") && only != "" ? 1 : Want("wall2") && only != "" ? 2 : Want("wall3") && only != "" ? 3 : Want("wall4") && only != "" ? 4 : Want("wall0") && only != "" ? 0 : Built.wallFall;
                F.S.slopeTumble = Want("slope1") && only != "" ? 1 : Want("slope2") && only != "" ? 2 : Built.slopeTumble;
                F.S.getUp = Want("up1") && only != "" ? 1 : Want("up2") && only != "" ? 2 : Want("up0") && only != "" ? 0 : Built.getUp;
                if (F.S.wallFall != Built.wallFall || F.S.slopeTumble != Built.slopeTumble || F.S.getUp != Built.getUp) picks = $"_{"ABCDE"[F.S.wallFall]}{"ABC"[F.S.slopeTumble]}{"ABC"[F.S.getUp]}";
                Log($"   the fall's clips: wall {"ABCDE"[F.S.wallFall]}, slope {"ABC"[F.S.slopeTumble]}, get up {"ABC"[F.S.getUp]}");
                foreach (float up in new[] { 3f, 6f, 10f })
                {
                    yield return Attach(PlaygroundFreeClimb.TallFoot + new Vector3(0f, 0f, -0.9f), Vector3.forward);
                    if (!F.OnWall)
                    {
                        Fail($"tired: no hold on the 12 m wall ({F.Note})");
                        continue;
                    }
                    yield return Go(40f, () =>
                    {
                        if (H.Body.Stamina < 40f) H.Body.Stamina = 60f;
                        return H.Player.transform.position.y >= up;
                    });
                    float from = H.Player.transform.position.y, h0 = pg.Health, t0 = Time.time;
                    int falls = H.Body.Falls;
                    H.Body.Stamina = 0.01f;
                    yield return Go(1f, () => !F.OnWall);
                    bool left = !F.OnWall, caught = false;
                    if (up == 6f) FilmSide(0.08f);
                    downSeen = false;
                    yield return Go(8f, () =>
                    {
                        caught |= F.OnWall;
                        DownWatch(up == 10f);
                        return Settled(0.5f) && !F.IsDown;
                    });
                    float took = Time.time - t0 - 0.5f, want = H.Body.Settings.fall.Hurt(from, 0f);
                    Mv(0f, 0f);
                    yield return Go(0.5f, () =>
                    {
                        DownWatch(false);
                        return false;
                    });
                    side = Vector3.zero;
                    Sheet("fall_wall" + picks, 6, 24);
                    DownSay($"wall, {up:0} m", up == 10f);
                    Log($"   wall 12 m, stamina out with his feet {from:0.0} m up: {F.LastExit}; on the ground {took:0.00} s later; the fall counted {H.Body.LastDropM:0.00} m, hurt {H.Body.LastFallHurt:0}; health {h0:0} -> {pg.Health:0}{(caught ? "; HE CAUGHT THE WALL AGAIN" : "")} ({F.CatchNote})");
                    if (!left) Fail($"tired, wall, {up:0} m: still holding 1 s after his stamina ran out ({F.Note})");
                    if (caught) Fail($"tired, wall, {up:0} m: he took hold again in the fall with no stamina");
                    if (H.Body.Falls == falls || Mathf.Abs(H.Body.LastDropM - from) > 0.35f) Fail($"tired, wall, {up:0} m: the fall counted {H.Body.LastDropM:0.00} m for {from:0.00}");
                    if (Mathf.Abs(h0 - pg.Health - want) > 4f) Fail($"tired, wall, {up:0} m: health {h0:0} -> {pg.Health:0}, the fall rules take {want:0} for {from:0.0} m");
                    H.Body.ResetStamina();
                    yield return Go(0.3f);
                }
                foreach (float up in new[] { 3f, 6f, 10f })
                {
                    Lane("55 rock", -1.2f, out var at);
                    bare = true;
                    yield return Put(at, Vector3.forward);
                    yawFor = 0f;
                    float y0 = H.Player.transform.position.y;
                    Mv(0f, 1f);
                    yield return Go(90f, () =>
                    {
                        if (H.Body.Stamina < 40f) H.Body.Stamina = 60f;
                        return H.Player.transform.position.y - y0 >= up;
                    });
                    float from = H.Player.transform.position.y - y0, h0 = pg.Health, t0 = Time.time, fast = 0f, still = 0f, was = H.Player.transform.position.y;
                    int n0 = F.Tumbles, falls = H.Body.Falls;
                    bool on = F.OnWall, caught = false;
                    H.Body.Stamina = 0.01f;
                    yield return Go(1f, () => !F.OnWall);
                    bool left = !F.OnWall;
                    if (up == 6f) FilmSide(0.1f);
                    downSeen = false;
                    yield return Go(20f, () =>
                    {
                        caught |= F.OnWall;
                        DownWatch(up == 10f);
                        float y = H.Player.transform.position.y;
                        float v = (was - y) / Mathf.Max(1e-4f, Time.deltaTime);
                        fast = Mathf.Max(fast, v);
                        was = y;
                        // at rest: on his feet and no longer going down
                        still = OnFeet && Mathf.Abs(v) < 0.2f ? still + Time.deltaTime : 0f;
                        return still >= 0.5f && !F.IsDown;
                    });
                    float took = Time.time - t0 - 0.5f, want = F.S.tiredTumbles ? H.Body.Settings.fall.Hurt(from, 0f) : 0f;
                    Mv(0f, 0f);
                    yield return Go(0.5f, () =>
                    {
                        DownWatch(false);
                        return false;
                    });
                    side = Vector3.zero;
                    Sheet("tumble_55" + picks, 6, 24);
                    if (F.S.tiredTumbles) DownSay($"55 rock, {up:0} m", up == 10f);
                    bare = false;
                    Log($"   55 rock, stamina out {from:0.0} m up ({(on ? "climbing" : "NOT climbing")}): {F.LastExit}; at rest {took:0.0} s later, {H.Player.transform.position.y - y0:0.0} m up, fastest {fast:0.0} m/s down; the slope cost {(F.Tumbles > n0 ? $"{F.LastTumbleM:0.00} m, hurt {F.LastTumbleHurt:0}" : "nothing")}; the walker's own falls {H.Body.Falls - falls}; health {h0:0} -> {pg.Health:0}{(caught ? "; HE HELD THE SLOPE AGAIN" : "")}");
                    if (F.S.tiredTumbles)
                    {
                        if (!left) Fail($"tired, 55 rock, {up:0} m: still holding 1 s after his stamina ran out ({F.Note})");
                        if (caught) Fail($"tired, 55 rock, {up:0} m: he held the slope again on the way down with no stamina");
                        if (F.Tumbles == n0 || Mathf.Abs(F.LastTumbleM - from) > 0.6f) Fail($"tired, 55 rock, {up:0} m: the slope cost {(F.Tumbles > n0 ? F.LastTumbleM : 0f):0.00} m for {from:0.00}");
                        if (Mathf.Abs(h0 - pg.Health - want) > 8f) Fail($"tired, 55 rock, {up:0} m: health {h0:0} -> {pg.Health:0}, the fall rules take {want:0} for {from:0.0} m");
                    }
                    else if (pg.Health < h0 || !F.OnWall && on) Fail($"tired, 55 rock, {up:0} m, switch off: he should rest on the slope unhurt ({F.LastExit}, health {h0:0} -> {pg.Health:0})");
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    H.Body.ResetStamina();
                    yield return Go(0.5f);
                }
            }
            if (Want("slope"))
            {   // CLIMB-2 B: no crawl: from 42 deg up it is all climbing, bare hands to 60
                Log($"-- climbing instead of the crawl, bare hands (switch {(F.S.slope ? "on" : "OFF")})"); bare = true; yield return Slopes(fc); bare = false;
            }
            if (Want("push"))
            {   // CLIMB-2 A: does every jump off the wall show a push: he moves in the key's frame, bends into the wall, then stretches
                Log("-- the push: the key's frame, the crouch, the stretch"); 
                foreach (var f in new[] { f65, f90 }) foreach (var (nm, k) in new[] { ("up", new Vector2(0f, 0f)), ("left", new Vector2(-1f, 0f)), ("right", new Vector2(1f, 0f)), ("away", new Vector2(0f, -1f)) })
                {
                    yield return Attach(Foot(f), Vector3.forward); yield return Go(f.Deg < 70f ? 2.6f : 3.4f); Mv(0f, 0f); yield return Go(0.4f); rec = null; var h0 = hips.position; float Leg() => Mathf.Max((hips.position - bones[2].position).magnitude, (hips.position - bones[3].position).magnitude);
                    float l0 = Leg(), lo = 9f, hi = 0f, loT = 0f, hiT = 0f, first = -1f, t = 0f, din = 0f; Mv(k.x, k.y); sideAt = h0 + new Vector3(k.x * 0.6f, 0.1f, k.y < 0f ? -0.7f : 0f); side = k.x != 0f ? new Vector3(0f, 0.6f, -4.6f) : new Vector3(-4.6f, 0.2f, -0.6f); Film(0.049f); Tap(Key.Space);
                    var q0 = hips.position; yield return Go(k.y < 0f ? 1.0f : 1.2f, () => { t += Time.deltaTime; if (first < 0f && (hips.position - q0).magnitude > 0.003f) first = t; if (t < 0.6f) { float x = Leg(); if (x < lo && t < 0.3f) { lo = x; loT = t; } if (t > loT && x > hi) { hi = x; hiT = t; } din = Mathf.Max(din, hips.position.z - h0.z); } return false; });
                    Mv(0f, 0f); side = Vector3.zero; Sheet($"push_{f.Deg:0}_{nm}", 6, 24); Log($"   {f.Name}, {nm}: his hips move {first * 60f:0} frames after the key, {din * 100f:0} cm into the wall; hip to toe {l0:0.00} m, bent {lo:0.00} at {loT:0.00} s, stretched {hi:0.00} at {hiT:0.00} s | {F.Note}");
                    if (first < 0f || first > 0.034f) Fail($"{f.Name}, {nm}: nothing moves for {first * 60f:0} frames after the key"); if (hi - lo < 0.15f) Fail($"{f.Name}, {nm}: no push to be seen (legs {lo:0.00} to {hi:0.00} m)"); if (F.OnWall) Tap(Key.LeftCtrl); yield return Go(3f, () => Settled(0.4f));
                }
            }
            if (Want("slopeside"))
            {   // the same clean slope at 42, 50 and 60, up and down, seen square from the side: rows: up as the clips are, up with the body lifted, down, down lifted
                bare = true; Lane("0 packed", 8f, out var foot); var box = GameObject.CreatePrimitive(PrimitiveType.Cube); float o0 = F.S.slopeOut, b0 = F.S.slopeBow, p0 = F.S.slopePull;
                foreach (float dg in new[] { 42f, 50f, 60f })
                {
                    float r = dg * Mathf.Deg2Rad; var along = new Vector3(0f, Mathf.Sin(r), Mathf.Cos(r)); var nn = new Vector3(0f, Mathf.Cos(r), -Mathf.Sin(r)); box.transform.localScale = new Vector3(4f, 1f, 14f); box.transform.rotation = Quaternion.LookRotation(along, nn); box.transform.position = foot + along * 6f - nn * 0.5f; Physics.SyncTransforms(); var all = new List<Texture2D>();
                    if (dg == 50f)
                    {
                        // B18: a metre sideways costs what a metre up costs
                        yield return Put(foot - Vector3.forward * 1.3f, Vector3.forward);
                        yawFor = 0f;
                        rec = null;
                        Mv(0f, 1f);
                        yield return Go(3f);
                        Mv(0f, 0f);
                        yield return Go(0.3f);
                        // B22: sideways, up and down against the panel's row (down is free); his hold point wavers, a slack of 12 cm of height and 25 cm sideways is not paid
                        foreach (var (what, mx, my) in new[] { ("sideways", 1f, 0f), ("up", 0f, 1f), ("down", 0f, -1f) })
                        {
                            H.Body.Stamina = 80f;
                            float s0 = H.Body.Stamina, x0 = F.Hips.x, y0 = F.Hips.y, pu = F.LowPaidUp, ps = F.LowPaidSide;
                            int rs = F.LowResets;
                            Mv(mx, my);
                            yield return Go(1.5f);
                            float went = Mathf.Abs(F.Hips.x - x0), rose = F.Hips.y - y0, spent = s0 - H.Body.Stamina, want = (went + Mathf.Max(0f, rose)) * F.SlopeMetreCost;
                            Mv(0f, 0f);
                            Log($"   slope 50, {what}: {went:0.00} m sideways, {rose:0.00} m of height: stamina spent {spent:0.00}, {F.SlopeMetreCost:0.00} a metre of height or sideways makes {want:0.00} (paid for height {F.LowPaidUp - pu:0.00}, for sideways {F.LowPaidSide - ps:0.00}, the count began anew {F.LowResets - rs} times){(F.OnWall ? "" : " (NOT on the slope)")}");
                            if (!F.OnWall || went + Mathf.Abs(rose) < 0.3f) Fail($"slope 50, {what}: he did not move on it ({went:0.00} m, {rose:0.00} m)");
                            else if (Mathf.Abs(spent - want) > want * 0.15f + 0.09f) Fail($"slope 50, {what}: cost {spent:0.00} stamina, {want:0.00} is meant ({went:0.00} m sideways, {rose:0.00} m of height)");
                            yield return Go(0.3f);
                        }
                        yield return Go(0.3f);
                    }
                    var up = new List<Texture2D>(); var down = new List<Texture2D>(); foreach (bool lifted in new[] { false, true })
                    {
                        F.S.slopeOut = lifted ? o0 : 0f; F.S.slopeBow = lifted ? b0 : 0f; yield return Put(foot - Vector3.forward * 1.3f, Vector3.forward); yawFor = 0f; rec = null; Mv(0f, 1f); yield return Go(3.4f); if (!F.OnWall) Log($"   side sheet {dg:0}: not on it ({F.Note})");
                        sideAt = F.Hips; Film(0.2f); yield return Go(1.15f, () => { sideAt = F.Hips; side = new Vector3(-3.1f, 0.1f, 0f); return false; }); var a = shots; shots = null; Mv(0f, 0f); yield return Go(0.5f); Mv(0f, -1f); yield return Go(0.6f); Film(0.2f); yield return Go(1.15f, () => { sideAt = F.Hips; return false; }); up.AddRange(a.Take(5)); down.AddRange(shots.Take(5)); shots = null; side = Vector3.zero; Mv(0f, 0f); Tap(Key.LeftCtrl); yield return Go(1.5f);
                    }
                    all.AddRange(up); all.AddRange(down);
                    // last row: down with the switch off (the crawl as it was): what the slope climb is compared with
                    bool sl = F.S.slope; yield return Put(foot - Vector3.forward * 1.3f, Vector3.forward); yawFor = 0f; Mv(0f, 1f); yield return Go(6f); Mv(0f, 0f); F.S.slope = false; yawFor = 180f; yield return Go(0.4f); Mv(0f, 1f); yield return Go(0.3f); sideAt = H.Player.transform.position + Vector3.up * 0.8f; side = new Vector3(-3.1f, 0.1f, 0f); Film(0.2f); yield return Go(1.15f, () => { sideAt = H.Player.transform.position + Vector3.up * 0.8f; return false; }); all.AddRange(shots.Take(5)); shots = null; side = Vector3.zero; Mv(0f, 0f); yield return Go(1.5f); F.S.slope = sl; yawFor = 0f;
                    shots = all; Sheet($"side_{dg:0}", 5, 25);
                }
                F.S.slopeOut = o0; F.S.slopeBow = b0; Object.Destroy(box); bare = false;
            }
            if (Want("slopesheets"))
            {
                bare = true; Log("-- sheets of the slope climb, bare hands"); foreach (var n in new[] { "45 rock", "45 deep 45", "55 rock", "60 rock" })
                {
                    Lane(n, -1.2f, out var at); yield return Put(at, Vector3.forward); rec = null; Film(0.3f); Mv(0f, 1f); yield return Go(3.5f); Sheet($"slope_{n.Replace(" ", "_")}_game", 4, 12);
                    Film(0.2f); float t = 0f; yield return Go(2.3f, () => { sideAt = hips.position; side = new Vector3(-3.6f, 0.6f, -0.4f); return (t += Time.deltaTime) < 0f; }); Sheet($"slope_{n.Replace(" ", "_")}_side", 4, 12); side = Vector3.zero;
                    float run = Lane(n, 0f, out at); Lane(n, run - 1.4f, out at); yield return Put(at, Vector3.forward); rec = null; Mv(0f, 1f); yield return Go(0.5f); Film(0.3f); yield return Go(6f, () => { sideAt = hips.position; side = new Vector3(-3.8f, 0.8f, -0.4f); return H.Player.transform.position.z > run + 1f; }); Sheet($"slope_{n.Replace(" ", "_")}_top", 4, 12); side = Vector3.zero;
                    Mv(0f, 0f); H.Player.Yaw = 180f; H.Camera.Yaw = 180f; yield return Go(0.4f); Film(0.25f); Mv(0f, 1f); yield return Go(4.5f, () => { sideAt = hips.position; side = new Vector3(-3.8f, 0.8f, 0.4f); return F.OnWall && F.InT > 1.6f; }); Sheet($"slope_{n.Replace(" ", "_")}_over", 4, 12); side = Vector3.zero; Mv(0f, 0f); Tap(Key.LeftCtrl); yield return Go(2f);
                }
                bare = false;
            }
            if (Want("push") || Want("away"))
            {
                Log("-- how far a jump takes him: S + Space must fly, a sideways lunge with nothing to land on must not leave the wall");
                // S + Space, then W pressed in the flight and kept down: nothing takes hold till his feet are down (the director, 12-23)
                foreach (var f in new[] { f65, f90 }) foreach (float wait in new[] { 0.15f, 0.3f, 0.45f, 0.7f })
                {
                    string nm = $"{f.Name}: S + Space, W held from {wait:0.00} s";
                    if (named != "" && !nm.Contains(named)) continue;
                    yield return Attach(Foot(f), Vector3.forward);
                    yield return Go(3.4f);
                    Mv(0f, 0f);
                    yield return Go(0.4f);
                    int c0 = F.Catches;
                    Mv(0f, -1f);
                    Tap(Key.Space);
                    yield return Go(wait);
                    Mv(0f, 1f);
                    float t = 0f;
                    yield return Go(3f, () => { t += Time.deltaTime; return F.Catches > c0 || H.Player.Grounded; });
                    bool got = F.Catches > c0;
                    Log($"   {nm}: {(got ? $"caught {t:0.00} s after W" : "fell")} ({F.CatchNote})");
                    if (got || (F.OnWall && !H.Player.Grounded)) Fail($"{nm}: he takes the wall again in the air ({F.CatchNote})");
                    Mv(0f, 0f);
                    yield return Go(0.8f);
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(4f, () => Settled(0.5f));
                    yield return Go(0.5f);
                    Check(nm, rec, float.NaN);
                }
                foreach (var f in new[] { f65, f90 })
                {
                    yield return Attach(Foot(f), Vector3.forward);
                    yield return Go(3.4f);
                    Mv(0f, 0f);
                    yield return Go(0.4f);
                    rec = null;
                    var start = H.Player.transform.position;
                    float air = 0f;
                    Mv(0f, -1f);
                    Tap(Key.Space);
                    yield return Go(0.3f);
                    Mv(0f, 0f);
                    yield return Go(4f, () =>
                    {
                        if (F.OnWall) return false;
                        air += Time.deltaTime;
                        return H.Player.Grounded;
                    });
                    var fly = H.Player.transform.position - start;
                    float drop = -fly.y;
                    fly.y = 0f;
                    float want = 0.8f * F.S.pushFar;
                    // he hung a step out from the face already, and a slope goes on under him
                    float most = F.S.pushFar + 0.35f;
                    Log($"   {f.Name}, S + Space: comes down {fly.magnitude:0.00} m from where he pushed, {drop:0.0} m lower, {air:0.00} s in the air (at least {want:0.00} m wanted)");
                    if (air < 0.2f) Fail($"{f.Name}, S + Space: he did not fly ({air:0.00} s, {F.Note})");
                    if (f.Deg > 80f && fly.magnitude > most) Fail($"{f.Name}, S + Space: {fly.magnitude:0.00} m out, {most:0.00} m at the most wanted");
                    if (fly.magnitude < want) Fail($"{f.Name}, S + Space: drops {fly.magnitude:0.00} m from the wall in {air:0.00} s, {want:0.00} m wanted");
                    yield return Go(3f, () => Settled(0.4f));
                }
                foreach (float sx in new[] { -1f, 1f })
                {
                    yield return Attach(Foot(f90), Vector3.forward);
                    yield return Go(2.4f);
                    int before = 0;
                    var was = F.Hips;
                    bool refused = false;
                    // sideways lunges till one finds nothing to land on
                    for (int n = 0; n < 8 && !refused; n++)
                    {
                        Mv(sx, 0f);
                        yield return Go(0.15f);
                        before = F.Lunges;
                        was = F.Hips;
                        Tap(Key.Space);
                        yield return Go(0.1f);
                        refused = F.Lunges == before;
                        Mv(0f, 0f);
                        yield return Go(1.3f);
                    }
                    float moved = (F.Hips - was).magnitude;
                    Log($"   face 90, {(sx < 0f ? "left" : "right")} + Space at the end of the holds: {(refused ? "refused" : "NEVER REFUSED")}, moved {moved:0.00} m, {(F.OnWall ? "still on the wall" : "OFF THE WALL")} ({F.Note})");
                    if (!refused) Fail("face 90: no sideways lunge was ever without a landing: nothing tested");
                    else if (!F.OnWall || moved > 0.5f) Fail($"face 90: a sideways lunge with no landing took him {moved:0.00} m, on the wall: {F.OnWall}");
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(3f, () => Settled(0.4f));
                }
            }
            if (Want("sheets3"))
            {
                rec = null; Log("-- sheets for the ridge, the spire and the overhang"); foreach (var (name, foot) in new[] { ("ridge", PlaygroundFreeClimb.RidgeFoot), ("spire", PlaygroundFreeClimb.SpireFoot), ("overhang", PlaygroundFreeClimb.OverhangFoot) })
                { yield return Put(foot + Vector3.back * 0.9f, Vector3.forward); rec = null; Film(name == "ridge" ? 0.4f : 0.25f); Mv(0f, 1f); yield return Go(2f, () => F.OnWall); float felt = 0f; yield return Go(14f, () => { felt = F.FeelW > 0.9f ? felt + Time.deltaTime : 0f; return !F.OnWall || felt > 1.9f; }); Mv(0f, 0f); yield return Go(0.3f); if (shots.Count > 12 && name != "ridge") shots.RemoveRange(0, shots.Count - 12); Sheet("sheet_" + name); Tap(Key.LeftCtrl); yield return Go(3f, () => Settled(0.4f)); }
            }
            if (Want("early"))
            {
                Log("-- keys pressed too soon"); foreach (var (what, x, y, at) in new[] { ("Space", 0f, 1f, 0.05f), ("Space", 0f, 1f, 0.2f), ("D and Space", 1f, 0f, 0.1f), ("a tap of D", 1f, 0f, 0.1f) })
                {
                    yield return Attach(Foot(f75, -2.6f), Vector3.forward); Mv(0f, 0f); yield return Go(at); var h0 = F.Hips; int b0 = F.Buffered; bool hop = false; if (x != 0f) Mv(x, 0f); if (what.Contains("Space")) Tap(Key.Space); yield return Go(0.1f); Mv(0f, 0f); yield return Go(1f, () => { hop |= F.Now == FreeClimber.Mode.Hop; return false; }); var d = F.Hips - h0; Log($"   {what} {at:0.00} s after he took hold: moved {d.x:0.00} m right, {d.y:0.00} m up, lunged {hop}, kept {F.Buffered - b0}"); if (what.Contains("Space") ? !hop : d.x < 0.08f) Fail($"early: {what} at {at:0.00} s was lost"); Tap(Key.LeftCtrl); Mv(0f, 0f); yield return Go(4f, () => Settled(0.5f));
                }
                Log("-- W held from 3 m away, through the hold, over the top and on"); foreach (var f in new[] { f65, f90 }) { yield return Put(f.Foot + Vector3.back * 3f, Vector3.forward); Mv(0f, 1f); yield return Go(4f, () => F.OnWall); yield return Go(25f, () => !F.OnWall); yield return Go(0.8f); Mv(0f, 0f); yield return Go(4f, () => Settled(0.5f)); yield return Go(0.7f); Log($"   attached {rec.Att} time(s)"); if (rec.Att != 1) Fail($"held W, {f.Name}: attached {rec.Att} times"); Check($"{f.Name}: W held all the way", rec, 5.8f); }
                yield return Put(f90.Foot + Vector3.back * 3f, Vector3.forward); Mv(0f, 1f); FreeClimbKeys.Hold(Key.LeftShift, true); yield return Go(4f, () => F.OnWall); yield return Go(1.5f); FreeClimbKeys.Hold(Key.LeftShift, false); Mv(0f, -1f); yield return Go(8f, () => !F.OnWall); yield return Go(0.8f); int att = F.Attaches; Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f); Check("face 90: run at it with W and Shift, S down to the ground", rec, float.NaN); if (rec.Att != 1) Fail($"run at it: attached {rec.Att} times");
            }
            if (Want("fall"))
            {
                Log("-- the fall's height: from where he let go"); foreach (var (how, y) in new[] { ("up, let go", 3f), ("up, down, let go", 2.6f), ("from the top, down, let go", 3f), ("from the top, let go at once", 9f) })
                {
                    if (how[0] == 'u') { yield return Attach(Foot(f90), Vector3.forward); yield return Go(9f, () => F.Hips.y > (how.Contains("down") ? 4.6f : y)); if (how.Contains("down")) { Mv(0f, -1f); yield return Go(9f, () => F.Hips.y < y); } } else { yield return OverEdge(Edge(f90), Vector3.back); Mv(0f, 0f); yield return Go(0.3f); Mv(0f, -1f); yield return Go(9f, () => F.Hips.y < y); }
                    Mv(0f, 0f); if (!F.OnWall) { Fail("fall: not on the wall for " + how); continue; } int n0 = H.Body.Falls; yield return Go(0.3f); Tap(Key.LeftCtrl); yield return Go(1f, () => !F.OnWall); float from = H.Player.transform.position.y; if (only.Contains("dbg")) for (int i = 0; i < 12; i++) { Log($"   lg {i} {F.Now} y {H.Player.transform.position.y:0.00} grounded {H.Player.Grounded} mixclimb {H.Mix.Climbing} exit {H.Mix.ClimbExiting} {F.LastExit} | {F.Note}"); yield return Go(0.1f); } yield return Go(5f, () => Settled(0.5f)); float want = from - H.Player.transform.position.y; Log($"   {how}: feet {want:0.00} m up when he let go, the fall counted {H.Body.LastDropM:0.00} m, hurt {H.Body.LastFallHurt:0}, falls {H.Body.Falls - n0}"); if (H.Body.Falls == n0 && want > 0.6f || Mathf.Abs(H.Body.LastDropM - want) > 0.25f) Fail($"fall, {how}: counted {H.Body.LastDropM:0.00} m for {want:0.00}");
                }
            }
            if (Want("cold")) // CLIMB-1d: the table for the director. The multipliers stay 1 (off) in the settings
            {
                Log("-- cold table: 6 m of face in the world's weather, share of a full bar (air, wind; what it feels like by the world's own wind chill)"); var air = new Air(); WalkerEnv.Add(air);
                foreach (var f in new[] { f65, f90 }) foreach (var (name, t, w) in new[] { ("calm -15", -15f, 1f), ("evening -17", -17f, 0.5f), ("blizzard, feels -30", -15.8f, 15f) }) foreach (float mul in new[] { 1f, 1.25f, 1.5f, 2f })
                {
                    float v = Mathf.Pow(w * 3.6f, 0.16f); air.C = t; air.Ms = w; air.Chill = w * 3.6f < 4.8f ? 0f : Mathf.Max(0f, t - (13.12f + 0.6215f * t - 11.37f * v + 0.3965f * t * v)); F.S.coldMul = F.S.windMul = mul; yield return Attach(Foot(f), Vector3.forward); yield return Go(25f, () => !F.OnWall); Mv(0f, 0f); float top = rec.Top; yield return Go(4f, () => Settled(0.5f));
                    Log($"   cold | {f.Name} | {name} | air {air.C:0.0} C, wind {air.Ms:0.0} m/s, feels {air.C - air.Chill:0.0} | x{mul:0.00} | {F.Spent:0} of 100, {(H.Player.transform.position.y > 5.8f ? "on top" : $"falls, hips at {top:0.0} m")}");
                }
                F.S.coldMul = F.S.windMul = 1f; WalkerEnv.Remove(air); H.Player.Env = default; H.Player.Wind = default;
            }
            if (Want("cost"))
            {
                Log("-- what a climb costs in cold and wind (6 m, face 65 and face 90)"); var air = new Air(); WalkerEnv.Add(air); foreach (var f in new[] { f65, f90 }) foreach (var (name, c, w, cm, wm) in new[] { ("mild, still", 5f, 0f, 1f, 1f), ("cold x1.5", -30f, 0f, 1.5f, 1f), ("cold x2", -30f, 0f, 2f, 1f), ("wind 15 m/s x1.5", 5f, 15f, 1f, 1.5f), ("wind 15 m/s x2", 5f, 15f, 1f, 2f), ("both x1.5", -30f, 15f, 1.5f, 1.5f), ("both x2", -30f, 15f, 2f, 2f) })
                { air.C = c; air.Ms = w; F.S.coldMul = cm; F.S.windMul = wm; yield return Attach(Foot(f), Vector3.forward); yield return Go(25f, () => !F.OnWall); Mv(0f, 0f); float top = rec.Top; yield return Go(4f, () => Settled(0.5f)); Log($"   {f.Name}, {name}: {F.Spent:0} of 100, {(H.Player.transform.position.y > 5.8f ? "on top" : $"fell off at hips {top:0.0} m")}, {rec.WallT:0.0} s"); }
                WalkerEnv.Remove(air); H.Player.Env = default; H.Player.Wind = default; F.S.coldMul = F.S.windMul = 1f;
                float dm = F.S.drainMove, dh = F.S.drainHold, lc = F.S.lungeCost; Log("-- tunings (move a second, hold a second, a lunge)"); foreach (var (name, m, h, l) in new[] { ("now", dm, dh, lc), ("CLIMB-1b", 8f, 2.5f, 15f), ("B", 5f, 1.5f, 10f), ("C", 4f, 1f, 15f) })
                {
                    F.S.drainMove = m; F.S.drainHold = h; F.S.lungeCost = l; yield return Attach(Foot(f75, -2.6f), Vector3.forward); Mv(0f, 0f); yield return Go(0.6f); float s0 = H.Body.Stamina, y0 = F.Hips.y; Mv(0f, 1f); yield return Go(2f); float up = (F.Hips.y - y0) / (s0 - H.Body.Stamina) * 100f; Mv(0f, 0f); yield return Go(0.3f); s0 = H.Body.Stamina; float x0 = F.Hips.x; Mv(1f, 0f); yield return Go(1f); float sd = Mathf.Abs(F.Hips.x - x0) / (s0 - H.Body.Stamina) * 100f; Mv(0f, 0f); yield return Go(0.3f); s0 = H.Body.Stamina; y0 = F.Hips.y; Mv(0f, 1f); Tap(Key.Space); yield return Go(0.15f); Mv(0f, 0f); yield return Go(2f, () => F.Now == FreeClimber.Mode.On); float lu = F.Hips.y - y0, lcst = s0 - H.Body.Stamina; Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f));
                    yield return Attach(Foot(f75, -2.6f), Vector3.forward); yield return Go(3f); Mv(1f, 0f); yield return Go(6f, () => F.Note == "no hold that way"); Tap(Key.Space); yield return Go(0.2f); yield return Go(2.5f, () => F.Now == FreeClimber.Mode.On); Mv(0f, 1f); yield return Go(20f, () => !F.OnWall); Mv(0f, 0f); yield return Go(4f, () => Settled(0.5f)); float trip = F.Spent; bool top = H.Player.transform.position.y > 5.8f; Log($"   {name}: move {m}, hold {h}, lunge {l}: a full bar is {up:0.0} m up, or {sd:0.0} m sideways, or {100f / lcst:0.0} lunges of {lu:0.00} m ({lcst:0.0} each), or {100f / h:0} s of hanging; the 6 m face with the sideways trip and the gap {trip:0} of 100 ({(top ? "on top" : "fell")})");
                }
                F.S.drainMove = dm; F.S.drainHold = dh; F.S.lungeCost = lc;
            }
            if (Want("sheets2"))
            {
                rec = null; Log("-- sheets for the thin tops, the hold from the top and the catch"); foreach (var s in PlaygroundYard.Shapes.Where(x => x.Name.StartsWith("RockSlot")))
                { yield return Put(s.At - s.Face * 0.4f, s.Face); rec = null; int a = F.Attaches, ov = F.Overs, asd = F.Asides; Film(0.35f); Mv(0f, 1f); yield return Go(2.5f, () => F.OnWall); if (F.Attaches == a) { shots = null; continue; } float felt = 0f; yield return Go(14f, () => { felt = F.FeelW > 0.9f ? felt + Time.deltaTime : 0f; return !F.OnWall || felt > 2.4f; }); Mv(0f, 0f); yield return Go(0.9f); if (F.Overs == ov && F.Asides == asd && felt < 2f) { shots = null; continue; } if (shots.Count > 12) shots.RemoveRange(0, shots.Count - 12); Log($"   {s.Name}: {F.Way}"); Sheet("sheet_thin_" + s.Name.Replace(", ", "_").Replace(" ", "_")); }
                foreach (var f in new[] { f65, f90 }) { yield return PutTop(Edge(f) + Vector3.forward * 1.3f, Vector3.back); rec = null; Film(0.3f); Mv(0f, 1f); yield return Go(3f, () => H.Player.transform.position.z - TopZ(f) < 0.45f); yield return Go(4f, () => F.OnWall); yield return Go(1.2f); Sheet($"sheet_from_top_{f.Deg:0}"); }
                yield return Attach(Foot(f90), Vector3.forward); yield return Go(6f, () => F.Hips.y > 4.6f); rec = null; Mv(0f, 0f); yield return Go(0.2f); Film(0.1f); Tap(Key.LeftCtrl); yield return Go(0.4f); Mv(0f, 1f); yield return Go(0.8f); Sheet("sheet_catch"); Mv(0f, 0f);
            }
        }
        static float Lane(string n, float z, out Vector3 at) { var l = H.Course.Lanes.First(x => x.Name == n); at = H.Course.At(l, z); return l.Run; }
        static float crawlMax, slideS, uprightS; static bool SlopeWatch() { crawlMax = Mathf.Max(crawlMax, H.Mix.HandsW); if (H.Body.Sliding && !F.OnWall) slideS += Time.deltaTime; float u = Under(); if (u > 46f && !F.OnWall && OnFeet) uprightS += Time.deltaTime; return true; }
        static string Slo() { string s = $"crawl layer up to {crawlMax:0.00}, slid {slideS:0.00} s, on his feet on over 46 deg {uprightS:0.00} s"; crawlMax = slideS = uprightS = 0f; return s; }
        static IEnumerator Slopes(IReadOnlyList<PlaygroundFreeClimb.Face> fc)
        {
            Vector3 at; float run; bool Do(string n) => named == "" || n.Contains(named); crawlMax = slideS = uprightS = 0f;
            // up from the foot, by walking into it; stop; down again to the ground
            foreach (var n in new[] { "40 rock", "45 rock", "45 deep 20", "45 deep 80", "50 rock", "55 rock", "60 rock", "45 packed", "70 rock" })
            {
                string nm = "lane " + n; if (!Do(nm)) continue; run = Lane(n, -1.2f, out at); bool must = n != "40 rock" && n != "45 packed" && n != "70 rock"; yield return Put(at, Vector3.forward); yawFor = 0f; float s0 = H.Body.Stamina, y0 = H.Player.transform.position.y; Mv(0f, 1f); yield return Go(7f, () => { SlopeWatch(); return false; }); float up = H.Player.transform.position.y - y0, cost = s0 - H.Body.Stamina; bool on = F.OnWall; string note = F.Note; float deg = F.FaceDeg;
                Mv(0f, 0f); yield return Go(1f, () => { SlopeWatch(); return false; }); float hold = F.Hips.y; Mv(0f, -1f); yield return Go(9f, () => { SlopeWatch(); return on && !F.OnWall; }); Mv(0f, 0f); yield return Go(0.8f);
                Log($"   {nm}: up {up:0.0} m in 7 s for {cost:0.0} stamina, {(on ? $"climbing at {deg:0} deg" : "not climbing")} ({note}); then down: {F.LastExit}, {Slo()}"); if (must != on) Fail($"{nm}: {(on ? "climbs, should not" : "does not climb")} ({note})"); if (on) Check(nm, rec, float.NaN); if (F.OnWall) Tap(Key.LeftCtrl);
            }
            // the top: he walks out; back over the edge: he goes down on it; sideways off it; standing up on it; W with the view turned downhill
            foreach (var n in new[] { "45 rock", "45 deep 45", "50 rock", "55 rock", "60 rock" })
            {
                string nm = "top of " + n; if (!Do(nm)) continue; run = Lane(n, 0f, out at); run = Lane(n, run - 2.4f, out at); yield return Put(at, Vector3.forward); if (F.OnWall || H.Player.transform.position.z < at.z - 0.5f) Log($"   {nm}: he slid {at.z - H.Player.transform.position.z:0.0} m before the key"); Mv(0f, 1f); yield return Go(12f, () => { SlopeWatch(); return H.Player.transform.position.z > run + 1.5f && OnFeet; }); Mv(0f, 0f); yield return Go(0.5f); bool top = H.Player.transform.position.z > run + 1f; Log($"   {nm}: {(top ? "walked out on top" : "NOT on top: " + F.Note)}, {F.LastExit}, {Slo()}"); if (!top) Fail(nm + ": not on top (" + F.Note + ")"); Check(nm, rec, float.NaN);
                yield return DownOnFeet(nm, at + Vector3.forward * 4f, run);
                // the rest of this lane is the old way, from the brink: its switch on
                F.S.slopeFromTop = true;
                rec = new Rec(); yawFor = 180f; float back = H.Player.transform.position.y; H.Player.Yaw = 180f; H.Camera.Yaw = 180f; yield return Go(0.3f); rec = new Rec(); Mv(0f, 1f); float t = 0f; yield return Go(9f, () => { SlopeWatch(); t = F.OnWall ? t + Time.deltaTime : 0f; return t > 3f; }); Mv(0f, 0f); yield return Go(0.4f); bool dn = F.OnWall;
                // he takes the slope from the brink: not on his feet down it first, not sliding
                if (slideS + uprightS > 0.1f) Fail($"{nm}: over the edge: {slideS:0.00} s sliding and {uprightS:0.00} s on his feet on the slope before he held it");
                Log($"   {nm}, W over the edge and down (view downhill): {(dn ? $"on the slope, {back - H.Player.transform.position.y:0.0} m down" : "NOT on it: " + F.Note)}, {Slo()}"); if (!dn) Fail(nm + ": over the edge: not on the slope (" + F.Note + ")");
                Tap(Key.LeftCtrl); yield return Go(0.1f); float tick = 0f; yield return Go(9f, () => { if (only.Contains("ctrl") && (tick += Time.deltaTime) > 0.4f) { tick = 0f; Log($"   ct {F.Now} {H.Player.transform.position} gr {H.Player.Grounded} slide {H.Body.Sliding} {F.Note} / {F.LastExit}"); } return Settled(0.4f) && !H.Body.Sliding; }); yield return Go(0.4f); Log($"   {nm}: Left Ctrl: {F.LastExit}, {(OnFeet ? "on his feet" : "not on his feet")} on {Under():0} deg"); Check(nm + ", over the edge and down", rec, float.NaN);
                F.S.slopeFromTop = false;
            }
            if (Do("keys"))
            {   // on his feet in the middle of a slope: every key takes hold; the view turned: W goes where he looks; off to the side; the switch and the gear taken off on it
                foreach (var (key, what) in new[] { (new Vector2(0f, 1f), "W"), (new Vector2(1f, 0f), "D"), (new Vector2(0f, -1f), "S") })
                {
                    Lane("45 rock", 6f, out at); yield return Put(at, Vector3.forward); yawFor = 0f; yield return Go(0.5f); bool stood = !F.OnWall; int a0 = F.Attaches; float on = -1f, t = 0f; var h0 = H.Player.transform.position; Mv(key.x, key.y); yield return Go(1.4f, () => { SlopeWatch(); t += Time.deltaTime; if (on < 0f && F.OnWall) on = t; return false; }); var went = F.Hips - h0; Mv(0f, 0f); yield return Go(0.4f);
                    Log($"   keys, standing on 45 deg ({(stood ? "stood" : "already held")}), {what}: holds after {on:0.00} s, went {went.x:0.0} m aside, {went.y - 0.9f:0.0} m up ({F.Note}), took hold {F.Attaches - a0} times"); if (on < 0f && key.y >= 0f) Fail($"keys: standing on 45 deg, {what}: does not take hold ({F.Note})"); if (F.OnWall) Tap(Key.LeftCtrl); yield return Go(0.6f); Check("keys 45 " + what, rec, float.NaN, false);
                }
                // Space at the foot of a slope, with W and without: no jump; W alone then takes hold. On it Space and Left Ctrl are the climb's
                foreach (var lane in new[] { "45 rock", "50 rock", "60 rock" }) foreach (bool w in new[] { true, false })
                {
                    string nm = $"keys: Space at the foot of {lane}{(w ? " with W" : "")}";
                    Lane(lane, -0.45f, out at);
                    yield return Put(at, Vector3.forward);
                    yawFor = 0f;
                    int j0 = H.Climber.Act.Jumps, d0 = H.Climber.Act.Dives;
                    if (w) Mv(0f, 1f);
                    Tap(Key.Space);
                    yield return Go(0.3f);
                    int j1 = H.Climber.Act.Jumps;
                    Mv(0f, 1f);
                    yield return Go(3f, () => F.OnWall);
                    bool took = F.OnWall;
                    yield return Go(1.5f);
                    Tap(Key.Space);
                    yield return Go(0.8f);
                    Mv(0f, 0f);
                    bool still = F.OnWall;
                    yield return Go(0.5f);
                    Tap(Key.LeftCtrl);
                    yield return Go(4f, () => Settled(0.4f));
                    int j2 = H.Climber.Act.Jumps, d1 = H.Climber.Act.Dives;
                    Log($"   {nm}: jumps {j1 - j0}, W takes hold {took}, Space on it keeps him on it {still}; jumps after that {j2 - j1}, rolls {d1 - d0}");
                    if (j2 != j0 || !took || !still || d1 != d0) Fail($"{nm}: jumps {j2 - j0}, takes hold {took}, stays on {still}, rolls {d1 - d0}");
                }
                // open ground: Space is the jump, the climb does not eat it
                Lane("0 packed", 4f, out at);
                yield return Put(at, Vector3.back);
                int o0 = H.Climber.Act.Jumps;
                Tap(Key.Space);
                yield return Go(1f);
                Log($"   keys: Space on open ground: jumps {H.Climber.Act.Jumps - o0}");
                if (H.Climber.Act.Jumps != o0 + 1) Fail("keys: Space on open ground: no jump");
                Lane("50 rock", -1.2f, out at); yield return Put(at, Vector3.forward); yawFor = 0f; Mv(0f, 1f); yield return Go(5f); Mv(0f, 0f); yield return Go(0.4f); float y1 = F.Hips.y; H.Camera.Yaw = 180f; rec = new Rec { Attached = true }; yield return Go(0.4f); Mv(0f, 1f); yield return Go(1.5f); Mv(0f, 0f); yield return Go(0.4f); float dy = F.Hips.y - y1; Log($"   keys, view turned downhill, W: {dy:0.0} m, on it {F.OnWall}"); if (dy > -0.3f || !F.OnWall) Fail($"keys: view downhill, W does not climb down ({dy:0.0} m)");
                H.Camera.Yaw = 90f; yield return Go(0.4f); float x1 = F.Hips.x; Mv(0f, 1f); yield return Go(1.2f); Mv(0f, 0f); float dx = F.Hips.x - x1; Log($"   keys, view turned to the side, W: {dx:0.0} m to that side"); if (dx < 0.3f) Fail($"keys: view to the side, W does not go there ({dx:0.0} m)"); H.Camera.Yaw = 0f; yield return Go(0.4f);
                if (F.OnWall) { F.S.slope = false; yield return Go(0.3f); Log($"   keys, the switch put off on the slope: {F.LastExit}, on it {F.OnWall}"); if (F.OnWall) Fail("keys: the switch does not let him go"); F.S.slope = true; } yield return Go(2f);
                var f65 = fc[1]; bare = false; yield return Attach(f65.Foot + new Vector3(0f, 0f, -0.9f), Vector3.forward); Mv(0f, 1f); yield return Go(1.5f); Mv(0f, 0f); bool held = F.OnWall; Tap(Key.N); yield return Go(0.3f); Log($"   keys, the gear taken off on 65 deg (held {held}): {F.LastExit}"); if (!held || F.OnWall) Fail("keys: gear off on 65 deg: still held, or never held"); yield return Go(2f); bare = true;
            }
            foreach (var f in new[] { fc[0], fc[1] }) if (Do(f.Name)) { bool may = f.Deg <= 60f; yield return ToTop(f.Name + ", bare hands", f.Foot + new Vector3(0f, 0f, -0.9f), Vector3.forward, may ? 5.5f : float.NaN, may, 18f); if (!may && rec.Attached) Fail(f.Name + ": bare hands hold it"); if (!may) Log($"   {f.Name}, bare hands: {F.Note}"); }
            // generated land: every place of 44 to 58 deg, up it and out
            if (named == "" || named.StartsWith("land"))
            {
                var g = H.Ground; int done = 0; var used = new List<Vector3>(); float S(float a, float b) => g.SurfaceHeight(a, b);
                for (float z = PlaygroundYard.PatchZ - 24f; z < PlaygroundYard.PatchZ + 50f && done < 10; z += 2f) for (float x = PlaygroundYard.PatchX - 4f; x < PlaygroundYard.PatchX + 60f && done < 10; x += 2f)
                {
                    var grad = new Vector3(S(x + 1f, z) - S(x - 1f, z), 0f, S(x, z + 1f) - S(x, z - 1f)) * 0.5f; float dg = Mathf.Atan(grad.magnitude) * Mathf.Rad2Deg; if (dg < 44f || dg > 58f || used.Any(u => (Flat(u) - new Vector3(x, 0f, z)).magnitude < 9f)) continue; var d = grad.normalized; at = new Vector3(x, 0f, z); int k = 0; for (; k < 24; k++) { at -= d * 0.5f; float gx = S(at.x + d.x * 0.4f, at.z + d.z * 0.4f) - S(at.x - d.x * 0.4f, at.z - d.z * 0.4f); if (gx / 0.8f < 0.7f) break; }
                    if (k == 24) continue; at.y = S(at.x, at.z); used.Add(new Vector3(x, 0f, z)); done++; string nm = $"land {x:0},{z:0} ({dg:0} deg)"; if (named != "" && !nm.Contains(named)) continue; int a0 = F.Attaches; yield return Put(at, d); yawFor = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; float y0 = H.Player.transform.position.y; float say = 0f; Mv(0f, 1f); yield return Go(14f, () => { SlopeWatch(); if (only.Contains("land") && (say += Time.deltaTime) > 0.5f) { say = 0f; var q = H.Player.transform.position; Log($"   ld {F.Now} face {F.FaceDeg:0} under {Under():0} at {q} loose {H.Ground.SnowDepth(q.x, q.z):0.00} {H.Ground.Kind(q.x, q.z)} sliding {H.Body.Sliding} stam {H.Body.Stamina:0} {F.Note} / {F.LastExit}"); } return false; }); Mv(0f, 0f); yield return Go(0.6f);
                    Log($"   {nm}: up {H.Player.transform.position.y - y0:0.0} m in 14 s, took hold {F.Attaches - a0} times, now {(F.OnWall ? $"on {F.FaceDeg:0} deg" : $"on his feet on {Under():0} deg")} ({F.Note}), {Slo()}"); if (F.Attaches - a0 > 4) Fail($"{nm}: goes back and forth between walking and climbing ({F.Attaches - a0} times)"); if (F.OnWall) { Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.4f)); yield return Go(0.4f); } Check(nm, rec, float.NaN, false);
                }
            }
        }
        // CLIMB-SNOW-1: W over the top edge of a slope and on down it: never a climb. How fast he goes and what it costs him is written down
        static IEnumerator DownOnFeet(string nm, Vector3 top, float edgeZ)
        {
            // the old lane goes on from where he stood: the foot he comes to the edge on stays the same
            var stood = H.Player.transform.position;
            top.z = Mathf.Max(top.z, edgeZ + 1.2f);
            top.y = H.Ground.SurfaceHeight(top.x, top.z);
            yield return Put(top, Vector3.back);
            yawFor = 180f;
            int took0 = F.Attaches;
            int falls0 = H.Body.Falls;
            float y0 = H.Player.transform.position.y;
            float fast = 0f, slid = 0f, t = 0f, drop = 0f, last = y0, still = 0f, z0 = H.Player.transform.position.z;
            var at = H.Player.transform.position;
            Mv(0f, 1f);
            yield return Go(12f, () =>
            {
                float dt = Mathf.Max(1e-4f, Time.deltaTime);
                t += dt;
                var p = H.Player.transform.position;
                float v = (p - at).magnitude / dt;
                still = v < 0.1f ? still + dt : 0f;
                fast = Mathf.Max(fast, v);
                at = p;
                if (H.Body.Sliding) slid += dt;
                if (!H.Player.Grounded) drop += dt;
                return p.y < 0.3f && t > 2f || still > 3f;
            });
            Mv(0f, 0f);
            yield return Go(0.5f);
            float down = y0 - H.Player.transform.position.y;
            Log($"   {nm}, W over the edge on his feet: {down:0.0} m down and {z0 - H.Player.transform.position.z:0.0} m on in {t:0.0} s, fastest {fast:0.0} m/s, sliding {slid:0.0} s, in the air {drop:0.0} s, falls {H.Body.Falls - falls0}{(H.Body.Falls > falls0 ? $" (the last hurt {H.Body.LastFallHurt:0})" : "")}, took hold {F.Attaches - took0} times{(still > 3f ? "; STOPPED on it: " + F.Note : "")}");
            if (F.Attaches != took0) Fail($"{nm}: W over the edge took hold {F.Attaches - took0} times on the way down ({F.Note})");
            if (down < 0.5f) Fail($"{nm}: W over the edge: he does not get down ({F.Note})");
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Put(stood, Vector3.forward);
        }
        static IEnumerator Pair(string name, Vector3 at, Vector3 dir)
        {
            float y0 = 0f; foreach (bool gear in new[] { false, true })
            {
                yield return Put(at, dir, gear); Mv(0f, 1f); yield return Go(0.45f); bool stuck = F.OnWall; Tap(Key.Space); yield return Go(1f, () => H.Mix.Climbing || F.Now == FreeClimber.Mode.Hop); bool own = H.Mix.Climbing; yield return Go(9f, () => !own || !H.Mix.Climbing && !H.Mix.ClimbExiting); Mv(0f, 0f); yield return Go(3f, () => Settled(0.4f)); float y = H.Player.transform.position.y; if (!gear) y0 = y; Log($"   {name}, gear {(gear ? "on" : "off")}: {(stuck ? "stuck to it first, " : "")}{(own ? "Space climb" : "no Space climb (" + H.Climber.LastDrop.Verdict + "; " + F.Note + ")")}, ends at {y:0.0} m"); if (gear && Mathf.Abs(y - y0) > 0.3f && y < y0) Fail($"{name}: worse with the gear on ({y:0.0} m, bare hands {y0:0.0} m)");
            }
        }
            // ---- out of stamina, the clips: is he shown down, how long till the keys are back, does the picture jump, is the body where the camera looks
        static bool downSeen, downWas, downFreed;
        static float downStep, downFar, downOutStep, downHipsLow, downT;
        static string downStepAt;
        static Vector3 downRel;
        // B18 (Coder 2's real-key pass): a knee, toe or hand against his hips, and the camera against the walker, in one frame; watched 0.6 s past the end
        static readonly HumanBodyBones[] downBones = { HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.LeftHand, HumanBodyBones.RightHand };
        static readonly Vector3[] downLimb = new Vector3[6];
        static float downLimbStep, downCamStep, downAfter, downEndLimb;
        static string downLimbAt, downCamAt;
        static Vector3 downCam, downCamV;
        static bool downHaveV;
        static readonly bool trace = System.Environment.GetEnvironmentVariable("FC_TRACE") == "1";
        static Quaternion downHipsR, downAnimR;
        static bool downHave;
        static string downTrace = "";
        static void DownLimbs(string when, bool ended)
        {
            var cam = H.Camera.Cam.transform.position;
            var camStep = cam - downCam;
            for (int i = 0; i < 6; i++)
            {
                var b = H.Mix.Anim.GetBoneTransform(downBones[i]);
                if (!b) continue;
                var q = b.position - hips.position;
                float d = (q - downLimb[i]).magnitude;
                if (downHave && d > downLimbStep)
                {
                    downLimbStep = d;
                    downLimbAt = $"{downBones[i]}, {when}; {F.DownState}";
                }
                if (downHave && d > 0.3f && trace) Log($"         TRACE {downBones[i]} {d * 100f:0} cm, hips turned {Quaternion.Angle(downHipsR, hips.rotation):0} deg, {q.magnitude * 100f:0} cm from the hips ({hips.name}), frame {Time.frameCount}, anim turned {Quaternion.Angle(downAnimR, H.Mix.Anim.transform.rotation):0} deg, {when}; {F.DownState}\n            BEFORE {downTrace}\n            NOW {H.Mix.Trace}");
                if (downHave && ended) downEndLimb = Mathf.Max(downEndLimb, d);
                downLimb[i] = q;
            }
            float c = (camStep - downCamV).magnitude;
            if (downHave && downHaveV && c > downCamStep)
            {
                downCamStep = c;
                downCamAt = when;
            }
            downTrace = H.Mix.Trace;
            downHipsR = hips.rotation;
            downAnimR = H.Mix.Anim.transform.rotation;
            downHaveV = downHave;
            downCamV = camStep;
            downCam = cam;
            downHave = true;
        }
        static float PlaygroundFreeClimbHealth() => Object.FindAnyObjectByType<PlaygroundFreeClimb>().Health;
        static void FilmSide(float every)
        {
            sideAt = hips.position;
            // he lies across the slope and along the wall: seen from straight beside him he is end-on, so the camera stands a little in front too
            side = new Vector3(-3.2f, 1.0f, -4.6f);
            Film(every);
        }
        static void DownWatch(bool free)
        {
            if (side != Vector3.zero) sideAt = hips.position;
            bool on = F.IsDown || F.DownShown > 0f;
            if (!on)
            {
                downWas = false;
                if (downSeen && downAfter < 0.6f)
                {
                    downAfter += Time.deltaTime;
                    DownLimbs($"{downAfter:0.00} s after the clips", true);
                }
                return;
            }
            var rel = hips.position - H.Player.transform.position;
            if (!downSeen)
            {
                downSeen = true;
                downHave = downHaveV = false;
                downLimbStep = downCamStep = downAfter = downEndLimb = 0f;
                downLimbAt = downCamAt = "";
                downStep = downFar = downOutStep = 0f;
                downHipsLow = 9f;
                downStepAt = "";
                downFreed = false;
                downT = 0f;
            }
            else if (downWas)
            {
                float d = (rel - downRel).magnitude;
                if (d > downStep)
                {
                    downStep = d;
                    downStepAt = $"{F.DownNow} at {downT:0.00} s";
                }
                if (!F.IsDown) downOutStep = Mathf.Max(downOutStep, d);
            }
            DownLimbs($"{F.DownNow} at {downT:0.00} s", !F.IsDown);
            downT += Time.deltaTime;
            downRel = rel;
            downWas = true;
            downFar = Mathf.Max(downFar, new Vector2(rel.x, rel.z).magnitude);
            if (F.DownShown >= 1f) downHipsLow = Mathf.Min(downHipsLow, rel.y);
            // the keys let go once he is down: the whole get-up is seen (held, they cut it)
            if (free && F.IsDown && !downFreed)
            {
                downFreed = true;
                Mv(0f, 0f);
            }
        }
        static void DownSay(string where, bool free)
        {
            if (!F.S.fallClips)
            {
                Log($"      the fall clips are OFF");
                return;
            }
            if (!downSeen)
            {
                Fail($"tired, {where}: he was not shown down (no roll, no flat landing)");
                return;
            }
            Log($"      shown down {downT:0.00} s; keys back {F.LastDownS:0.00} s after he stopped ({(free ? "no key: the whole get-up" : "W held: it cuts the get-up")}); the body against the walker: {downStep * 100f:0.0} cm in a frame at most ({downStepAt}), {downOutStep * 100f:0.0} cm while the clips fade out; his hips up to {downFar:0.00} m beside the walker, down to {downHipsLow:0.00} m over his feet");
            Log($"      a limb against his hips: {downLimbStep * 100f:0.0} cm in a frame at most ({downLimbAt}), {downEndLimb * 100f:0.0} cm as the clips hand him back; the camera's step changes by {downCamStep * 100f:0.0} cm from one frame to the next at most ({downCamAt})");
            // B21: after the get-up nothing of the hold is left on him, and he stands on the ground
            {
                var a = H.Mix.Anim;
                float low = Mathf.Min(a.GetBoneTransform(HumanBodyBones.LeftToes).position.y, a.GetBoneTransform(HumanBodyBones.RightToes).position.y) - H.Player.transform.position.y;
                Log($"      after the get-up: the hold's pose weighs {F.HoldWeight:0.00} on him, his lower toe is {low * 100f:0} cm over his feet's ground, on the wall {F.OnWall}");
                if (!F.OnWall && F.HoldWeight > 0.01f) Fail($"tired, {where}: after the get-up the hold's pose still weighs {F.HoldWeight:0.00} on him");
                if (!F.OnWall && low > 0.25f) Fail($"tired, {where}: after the get-up his lower toe is {low * 100f:0} cm over the ground");
            }
            // B22: the knee whip (49 and 75 cm in a frame) was the walker's foot IK on the fall's clips; they play on a skeleton of their own now (25 and 32 cm)
            if (downLimbStep > 0.4f) Fail($"tired, {where}: a limb moves {downLimbStep * 100f:0.0} cm against his hips in a frame ({downLimbAt})");
            if (downEndLimb > 0.4f) Fail($"tired, {where}: a limb jumps {downEndLimb * 100f:0.0} cm in a frame as the clips hand him back");
            if (downCamStep > 0.12f) Fail($"tired, {where}: the camera's step changes by {downCamStep * 100f:0.0} cm in a frame ({downCamAt})");
            if (F.LastDownS > 2.05f) Fail($"tired, {where}: the keys were back {F.LastDownS:0.00} s after he stopped (2 s at most)");
            if (downStep > 0.14f) Fail($"tired, {where}: the body jumps {downStep * 100f:0.0} cm in a frame ({downStepAt})");
            if (downFar > 0.9f) Fail($"tired, {where}: his hips were {downFar:0.00} m beside the walker the camera follows");
            if (downHipsLow > 0.5f) Fail($"tired, {where}: he never lay down (hips {downHipsLow:0.00} m over his feet at the lowest)");
        }
    }
}
