using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // The director: "The leg keep shooting up when climb." Beside a steep thing he stood with one foot at his hip, off the wall
    // (HudGate.Legs with LEGS_ONLY=stand). He is put down, walks into it, stands, walks back: how high does a toe stay while he stands?
    public static partial class HudGate
    {
        // a toe this near his hips, m, on his feet and hardly moving
        const float StandToe = -0.45f;

        static object FeetVal(string f)
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var fi = typeof(MixBody).GetField(f, all);
            return fi != null ? fi.GetValue(Climb.Mix) : "?";
        }
        static string FeetSay()
        {
            var l = new List<string>();
            foreach (var f in new[] { "footUpL", "footUpR", "footOutL", "footOutR", "feetW", "hip", "landLift", "floorHip", "legInto", "limbFeet", "limbFeetW", "handsLayerW" })
            {
                var v = FeetVal(f);
                l.Add($"{f} {(v is Vector3 q ? q.ToString("0.00") : v is float x ? x.ToString("0.00") : v)}");
            }
            var d = FeetVal("legD") as float[];
            if (d != null) l.Add("legD " + string.Join("/", d.Select(x => x.ToString("0.00"))));
            return string.Join(", ", l);
        }

        static int highFor, highTold, highTries;
        static string highIn = "";
        static string Fields(object o)
        {
            if (o == null || o is string) return "?";
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            return string.Join(" ", o.GetType().GetFields(all).Select(f => $"{f.Name}={(f.GetValue(o) is Vector3 v ? v.ToString("0.00") : f.GetValue(o))}"));
        }
        // in the ledge tries, W held: a foot by his hip for a third of a second while he is on his feet
        static void HighFoot(string name, string clip, Spot s, Transform hip, Transform[] bones)
        {
            int k = bones[0].position.y > bones[1].position.y ? 0 : 1;
            var toe = bones[k].position;
            bool high = clip == "walk" && toe.y - hip.position.y > -0.3f;
            highFor = high ? highFor + 1 : 0;
            if (highFor != 1 && highFor != 20) return;
            if (highFor == 20 && highIn != name)
            {
                highTries++;
                highIn = name;
            }
            if (highTold++ > 24) return;
            var him = O.Valley.Player;
            var an = Climb.Mix.Anim;
            Log($"HIGH {name}, frame {highFor} of it: {(k == 0 ? "left" : "right")} toe {toe.y - hip.position.y:0.00} m from his hips, {toe.y - him.transform.position.y:0.00} over his feet, {Vector3.Dot(toe - hip.position, s.Into):0.00} on; grounded {him.Grounded}, speed {him.Speed:0.00}, move {him.Move}; {FeetSay()}");
            Log($"      clips: {string.Join(", ", Enumerable.Range(0, an.layerCount).Select(i => i + " (" + an.GetLayerWeight(i).ToString("0.00") + ") " + string.Join("+", an.GetCurrentAnimatorClipInfo(i).Where(c => c.weight > 0.05f).Select(c => c.clip.name + " " + c.weight.ToString("0.00")))))}");
            Log($"      lock: {Fields(FeetVal(k == 0 ? "lockL" : "lockR"))}");
            Log($"      pin: {Fields(FeetVal(k == 0 ? "pinL" : "pinR"))}");
            Log($"      {Climb.Mix.Dbg}");
            foreach (var h in Physics.RaycastAll(new Vector3(toe.x, him.transform.position.y + 1.4f, toe.z), Vector3.down, 2f, ~0, QueryTriggerInteraction.Ignore))
                Log($"      under it: {h.collider.name}, {h.point.y - him.transform.position.y:0.00} m over his feet, {Vector3.Angle(h.normal, Vector3.up):0} deg, passes {Physics.GetIgnoreCollision(h.collider, him.Controller)}, his own {h.collider.transform.IsChildOf(him.transform)}");
        }

        // as it goes in play, by the keys alone once he is put at the foot: he takes a slope, lets go, turns, walks off, jumps
        static IEnumerator Leaves(List<Spot> steep, List<Spot> things, Vector3 start)
        {
            var an = Climb.Mix.Anim;
            var hip = an.GetBoneTransform(HumanBodyBones.Hips);
            var toes = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
            var him = O.Valley.Player;
            var at = new List<Spot>();
            foreach (var s in steep.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                if (at.Any(q => (q.Feet - s.Feet).magnitude < 3f)) continue;
                at.Add(s);
                if (at.Count >= 24) break;
            }
            foreach (bool old in new[] { true, false })
            {
                FreeClimber.LegsOld = old;
                int n = 0, held = 0, high = 0;
                float worst = -9f;
                foreach (var s in at)
                {
                    n++;
                    float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                    O.Move.Place(s.Feet, yaw);
                    O.Valley.Camera.ResetView(yaw);
                    yield return Frames(45);
                    Keep();
                    GateInput.Hold(Key.W, true);
                    yield return GateInput.Tap(Key.Space);
                    int on = 0;
                    for (int f = 0; f < 150 && on < 40; f++)
                    {
                        yield return null;
                        Keep();
                        if (Free.OnWall) on++;
                    }
                    GateInput.Hold(Key.W, false);
                    if (on < 40) continue;
                    held++;
                    yield return GateInput.Tap(Key.LeftCtrl);
                    for (int f = 0; f < 90 && !(him.Grounded && !Free.OnWall); f++) yield return null;
                    float turn = n % 3 == 0 ? 180f : n % 3 == 1 ? 75f : -75f;
                    O.Valley.Camera.Yaw = yaw + turn;
                    yield return Frames(5);
                    GateInput.Hold(Key.W, true);
                    float top = -9f;
                    int run = 0, longest = 0;
                    string where = "";
                    var from = him.transform.position;
                    var shots = new List<Texture2D>();
                    for (int f = 0; f < 200; f++)
                    {
                        if (f == 30 || f == 100) GateInput.Hold(Key.Space, true);
                        if (f == 33 || f == 103) GateInput.Hold(Key.Space, false);
                        O.Valley.Camera.Yaw = yaw + turn;
                        yield return null;
                        Keep();
                        if (f % 14 == 0 && shots.Count < 16) shots.Add(LegShot(hip.position, Quaternion.Euler(0f, yaw + turn, 0f) * Vector3.forward));
                        if (Free.OnWall || Climb.Mix.Climbing || Climb.Mix.ClimbExiting)
                        {
                            run = 0;
                            continue;
                        }
                        float h = Mathf.Max(toes[0].position.y, toes[1].position.y) - hip.position.y;
                        run = h > LegUp ? run + 1 : 0;
                        longest = Mathf.Max(longest, run);
                        if (h <= top) continue;
                        top = h;
                        where = $"{f / 60f:0.00} s, {(him.Grounded ? "on his feet" : "in the air")}, {MixFlat(him.transform.position - from).magnitude:0.0} m off";
                    }
                    GateInput.Hold(Key.W, false);
                    if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
                    worst = Mathf.Max(worst, top);
                    if (longest >= 6) high++;
                    Log($"LEAVE {(old ? "old" : "new")} {n} ({s.Height:0}, turned {turn:0}): highest toe {top:0.00} m from his hips at {where}; {longest} frames in a row over {LegUp:0.00}");
                    if (longest >= 6 || n <= 3) Strip(shots, sleeperTo + $"leave_{n:00}_{(old ? "old" : "new")}.png");
                }
                Log($"LEAVE {(old ? "old" : "new")} rule: {held} holds let go of, a leg up at his hip {high} times, highest {worst:0.00} m");
                if (!old) Say(high == 0, $"LEAVE he lets go of a slope, turns, walks off and jumps: a leg up at his hip {high} times in {held}");
            }
            FreeClimber.LegsOld = false;
            yield return LeavesTo(steep, things, start);
        }
        // the fault had the toe from 0.13 m under his hips to 0.12 over them; a high step up a snow slope comes to 0.25 under
        const float LegUp = -0.2f;

        // let go of a slope, straight to a wreck part near it and a jump at it, all by the keys
        static IEnumerator LeavesTo(List<Spot> steep, List<Spot> things, Vector3 start)
        {
            var an = Climb.Mix.Anim;
            var hip = an.GetBoneTransform(HumanBodyBones.Hips);
            var toes = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
            var him = O.Valley.Player;
            var pairs = new List<(Spot From, Spot To)>();
            foreach (var t in things.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                var near = steep.Where(q => (q.Feet - t.Feet).magnitude > 1.5f && (q.Feet - t.Feet).magnitude < 12f).OrderBy(q => (q.Feet - t.Feet).sqrMagnitude).ToList();
                if (near.Count == 0) continue;
                pairs.Add((near[0], t));
                if (pairs.Count >= 30) break;
            }
            foreach (bool old in new[] { true, false })
            {
                FreeClimber.LegsOld = old;
                int n = 0, came = 0, high = 0;
                foreach (var (s, to) in pairs)
                {
                    n++;
                    float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                    O.Move.Place(s.Feet, yaw);
                    O.Valley.Camera.ResetView(yaw);
                    yield return Frames(45);
                    Keep();
                    GateInput.Hold(Key.W, true);
                    yield return GateInput.Tap(Key.Space);
                    int on = 0;
                    for (int f = 0; f < 150 && on < 40; f++)
                    {
                        yield return null;
                        Keep();
                        if (Free.OnWall) on++;
                    }
                    GateInput.Hold(Key.W, false);
                    if (on < 40) continue;
                    yield return GateInput.Tap(Key.LeftCtrl);
                    float gone = 0f;
                    GateInput.Hold(Key.W, true);
                    bool there = false;
                    while (gone < 5f && !there)
                    {
                        var d = MixFlat(to.Feet - him.transform.position);
                        there = d.magnitude < 0.5f;
                        O.Valley.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                        yield return null;
                        Keep();
                        gone += Time.deltaTime;
                    }
                    if (!there)
                    {
                        GateInput.Hold(Key.W, false);
                        continue;
                    }
                    came++;
                    float face = Mathf.Atan2(to.Into.x, to.Into.z) * Mathf.Rad2Deg;
                    float top = -9f;
                    int run = 0, longest = 0;
                    var shots = new List<Texture2D>();
                    for (int f = 0; f < 110; f++)
                    {
                        if (f == 6) GateInput.Hold(Key.Space, true);
                        if (f == 9) GateInput.Hold(Key.Space, false);
                        O.Valley.Camera.Yaw = face;
                        yield return null;
                        Keep();
                        if (f % 10 == 0 && shots.Count < 16) shots.Add(LegShot(hip.position, to.Into));
                        if (Free.OnWall || Climb.Mix.Climbing || Climb.Mix.ClimbExiting)
                        {
                            run = 0;
                            continue;
                        }
                        float h = Mathf.Max(toes[0].position.y, toes[1].position.y) - hip.position.y;
                        run = h > LegUp ? run + 1 : 0;
                        longest = Mathf.Max(longest, run);
                        top = Mathf.Max(top, h);
                    }
                    GateInput.Hold(Key.W, false);
                    if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
                    if (longest >= 6) high++;
                    Log($"LEAVETO {(old ? "old" : "new")} {n} to {to.On} {to.Height:0.00} m, there {gone:0.0} s after he let go: highest toe {top:0.00} m from his hips, {longest} frames in a row over {LegUp:0.00}");
                    if (longest >= 6) Strip(shots, sleeperTo + $"leaveto_{n:00}_{(old ? "old" : "new")}.png");
                }
                Log($"LEAVETO {(old ? "old" : "new")} rule: {came} times there of {pairs.Count}, a leg up at his hip {high} times");
                if (!old) Say(high == 0 && came > 0, $"LEAVETO from a slope straight to a wreck part and a jump: a leg up at his hip {high} times in {came}");
            }
            FreeClimber.LegsOld = false;
        }

        static IEnumerator Stands(List<Spot> spots, Vector3 start)
        {
            var used = new HashSet<string>();
            int n = 0, bad = 0, told = 0, seen = 0;
            var an = Climb.Mix.Anim;
            var hip = an.GetBoneTransform(HumanBodyBones.Hips);
            var toes = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
            var him = O.Valley.Player;
            foreach (var s in spots.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                if (!used.Add(s.On + Mathf.RoundToInt(s.Height * 4f))) continue;
                if (++n > 40) break;
                float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                foreach (string way in new[] { "put down", "walked up" })
                {
                    var at = way == "put down" ? s.Feet : s.Feet - s.Into * 1.6f;
                    O.Move.Place(at, yaw);
                    O.Valley.Camera.ResetView(yaw);
                    yield return Frames(30);
                    Keep();
                    if (way == "walked up")
                    {
                        GateInput.Hold(Key.W, true);
                        yield return Frames(100);
                        GateInput.Hold(Key.W, false);
                        yield return Frames(40);
                    }
                    float most = -9f;
                    int foot = 0, frames = 0;
                    for (int f = 0; f < 45; f++)
                    {
                        yield return null;
                        Keep();
                        if (Free.OnWall || Climb.Mix.Climbing || !him.Grounded || him.Speed > 0.15f) continue;
                        frames++;
                        for (int k = 0; k < 2; k++)
                        {
                            float h = toes[k].position.y - hip.position.y;
                            if (h <= most) continue;
                            most = h;
                            foot = k;
                        }
                    }
                    if (frames >= 30) seen++;
                    if (frames < 30 || most < StandToe) continue;
                    bad++;
                    if (told++ >= 14) continue;
                    var toe = toes[foot].position;
                    Log($"STAND {n} {s.On} {s.Height:0.00} m, {way}: the {(foot == 0 ? "left" : "right")} toe {most:0.00} m from his hips, {Vector3.Dot(toe - him.transform.position, s.Into):0.00} m on, {toe.y - him.transform.position.y:0.00} m over his feet; {FeetSay()}; {Climb.Mix.Dbg}");
                    foreach (var h in Physics.RaycastAll(new Vector3(toe.x, him.transform.position.y + 1.4f, toe.z), Vector3.down, 2f, ~0, QueryTriggerInteraction.Ignore))
                        Log($"      under it: {h.collider.name}, {h.point.y - him.transform.position.y:0.00} m over his feet, {Vector3.Angle(h.normal, Vector3.up):0} deg, passes {Physics.GetIgnoreCollision(h.collider, him.Controller)}, his own {h.collider.transform.IsChildOf(him.transform)}");
                    var shots = new List<Texture2D> { LegShot(hip.position, s.Into) };
                    Strip(shots, sleeperTo + $"stand_{n:00}_{way.Replace(' ', '_')}.png");
                }
            }
            Say(bad == 0, $"STAND beside {Mathf.Min(n, 40)} steep things, put down and walked up, {seen} stands measured: a foot held up by his hip {bad} times");
        }
    }
}
