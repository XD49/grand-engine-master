using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // B27: what the director filmed on 12-23 with the gear on, at the two 2.2 m blocks with the 1 m gap: the edge toward the gap, the push-off across it, the 1.4 m block
    public static partial class FreeClimbGate
    {
        static float CornerMid => H.Course.Lanes.First(l => l.Name == PlaygroundHost.FirstLane).X + PlaygroundFreeClimb.CornerX;

        static Vector3 CornerTop(float z)
        {
            var from = new Vector3(CornerMid, 6f, z);
            return Physics.Raycast(from, Vector3.down, out var h, 8f, ~0, QueryTriggerInteraction.Ignore) ? h.point : new Vector3(CornerMid, 0f, z);
        }

        static string Where()
        {
            var p = H.Player.transform.position;
            float over = CornerTop(PlaygroundFreeClimb.FarZ.x + 1f).y - p.y;
            string on = F.OnWall ? "in the hold" : H.Mix.Climbing || H.Mix.ClimbExiting ? $"in the body's climb ({(H.Mix.ClimbNow != null ? H.Mix.ClimbNow.name : "")})" : H.Player.Grounded ? "on his feet" : "in the air";
            string at = p.z > PlaygroundFreeClimb.HighZ.x - 0.1f ? "the near block" : p.z < PlaygroundFreeClimb.FarZ.y + 0.1f ? "the far block" : "the gap";
            return $"{on}, {over:0.00} m under the tops, at {at}";
        }

        static IEnumerator FilmPart()
        {
            if (Want("gapedge")) yield return GapEdge();
            if (Want("gappush")) yield return GapPush();
            if (Want("leg14")) yield return Leg14();
        }

        // ---- 1: the edge toward the gap ----
        static IEnumerator GapEdge()
        {
            Log("-- the edge toward the 1 m gap: no turn onto the face, with the gear on too; Space jumps it");
            float farEdge = PlaygroundFreeClimb.FarZ.y;
            foreach (bool gear in new[] { true, false })
                foreach (string how in new[] { "walks on", "walks on at a slant", "runs on", "Space at the edge", "Space at the edge at a slant", "the other way, nothing in front", "the other way, a block 1.35 m across", "the other way, a block 1.7 m across" })
                {
                    bool back = how.StartsWith("the other");
                    float across = how.Contains("1.35") ? 1.35f : how.Contains("1.7") ? 1.7f : 0f;
                    bool open = back && across != 1.35f;
                    var dir = back ? Vector3.back : Vector3.forward;
                    float edgeZ = back ? PlaygroundFreeClimb.FarZ.x : farEdge;
                    GameObject other = null;
                    if (across > 0f)
                    {
                        other = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        other.transform.localScale = new Vector3(2f, 4f, 2f);
                        other.transform.position = new Vector3(CornerMid, CornerTop(edgeZ + 0.5f).y - 2f, edgeZ - across - 1f);
                        Physics.SyncTransforms();
                    }
                    string nm = $"2.2 m block, {(gear ? "gear on" : "bare hands")}, {how}";
                    // at a slant past the near block's corner: straight ahead of him is open air
                    bool slant = how.EndsWith("slant");
                    var from = CornerTop(edgeZ - dir.z * 1.3f);
                    if (slant)
                    {
                        dir = Quaternion.Euler(0f, 24f, 0f) * dir;
                        from.x += how.StartsWith("Space") ? -0.7f : 0f;
                    }
                    yield return PutTop(from, dir);
                    F.Gear = gear;
                    int tops = F.FromTops, downs = H.Climber.AutoDowns, jumps = H.Climber.Act.Jumps;
                    float topY = H.Player.transform.position.y;
                    FreeClimbKeys.Hold(Key.LeftShift, how == "runs on");
                    Mv(0f, 1f);
                    yield return Go(3f, () => (edgeZ - H.Player.transform.position.z) * Mathf.Sign(dir.z) < 0.25f || F.OnWall || H.Mix.Climbing);
                    bool jumpsIt = how.StartsWith("Space");
                    if (jumpsIt) Tap(Key.Space);
                    yield return Go(1.6f, () => F.OnWall || (jumpsIt && H.Player.Grounded && H.Player.transform.position.z > PlaygroundFreeClimb.HighZ.x + 0.15f));
                    int turned = F.FromTops - tops, climbedDown = H.Climber.AutoDowns - downs, jumped = H.Climber.Act.Jumps - jumps;
                    float z = H.Player.transform.position.z;
                    Log($"   {nm}: turned onto the face {turned}, climbs down begun {climbedDown}, jumps {jumped}; now {Where()} ({F.TopNote} | {H.Climber.WorldNote})");
                    FreeClimbKeys.Hold(Key.LeftShift, false);
                    Mv(0f, 0f);
                    if (open)
                    {
                        if (turned + climbedDown == 0) Fail($"{nm}: he does not go down the face");
                    }
                    else
                    {
                        if (turned + climbedDown > 0) Fail($"{nm}: he is turned round onto the face with the other block {(back ? across : PlaygroundFreeClimb.GapM):0.00} m away");
                        if (how.StartsWith("Space") && (jumped == 0 || z < PlaygroundFreeClimb.HighZ.x - 0.1f || H.Player.transform.position.y < topY - 0.3f)) Fail($"{nm}: the jump does not take him across ({Where()})");
                    }
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(5f, () => Settled(0.4f));
                    if (other) Object.Destroy(other);
                    yield return null;
                }
        }

        // ---- 3: the push-off across the gap ----
        static IEnumerator GapPush()
        {
            Log("-- the push-off from the far block's face, the near block 1 m behind him: no climb without a new key");
            float open = PlaygroundFreeClimb.FarZ.x;
            float face = open;
            float top = CornerTop(open + 1f).y;
            // how: the keys after the push-off
            foreach (string how in new[] { "S and Space let go", "S held, Space let go", "S and Space held", "S held, Space again 0.02 s after", "S held, Space again 0.10 s after", "S held, Space again 0.40 s after", "W pressed in the air, held", "S let go and pressed again, held", "S let go and pressed again, then Space after the catch", "S let go, stands 0.5 s, S and Space again" })
            {
                string nm = $"push-off, {how}";
                // as he came there: from the top, turned round onto the face, a little down; the block behind him stands 1 m away
                yield return PutTop(CornerTop(open + 0.65f), Vector3.back);
                F.Gear = true;
                Mv(0f, 1f);
                yield return Go(4f, () => F.OnWall);
                Mv(0f, 0f);
                yield return Go(1.2f);
                if (!F.OnWall)
                {
                    Fail($"{nm}: he does not take hold of the face ({F.Note})");
                    continue;
                }
                var near = GameObject.CreatePrimitive(PrimitiveType.Cube);
                near.transform.localScale = new Vector3(2f, 4f, 2f);
                near.transform.position = new Vector3(CornerMid, top - 2f, open - PlaygroundFreeClimb.GapM - 1f);
                Physics.SyncTransforms();
                yield return Go(0.2f);
                float hips = top - F.Hips.y;
                int starts = H.Climber.Starts, air = H.Climber.AirCatches, jc = H.Climber.JumpCatches, mine = F.Catches;
                float t = 0f, begun = -1f, caught = -1f, off = -1f, high = -9f;
                string began = "", pend = "", line = "";
                int n = 0;
                bool again = false;
                Mv(0f, -1f);
                FreeClimbKeys.Hold(Key.Space, true);
                yield return Go(2.6f, () =>
                {
                    t += Time.deltaTime;
                    if (t > 0.1f && how != "S and Space held") { if (!again) FreeClimbKeys.Hold(Key.Space, false); }
                    if (t > 0.12f && how == "S and Space let go") Mv(0f, 0f);
                    if (off < 0f && !F.OnWall) off = t;
                    if (how == "W pressed in the air, held" && off > 0f && t > off + 0.02f) Mv(0f, 1f);
                    if (how.StartsWith("S held, Space again") && !again && off > 0f && t > off + float.Parse(how.Split(' ')[4], System.Globalization.CultureInfo.InvariantCulture))
                    {
                        again = true;
                        Tap(Key.Space);
                    }
                    if (how.StartsWith("S let go and") && off > 0f && t > off + 0.02f) Mv(0f, t > off + 0.06f ? -1f : 0f);
                    if (how.StartsWith("S let go, stands") && off > 0f)
                    {
                        Mv(0f, t > off + 0.6f ? -1f : 0f);
                        if (!again && t > off + 0.65f)
                        {
                            again = true;
                            Tap(Key.Space);
                        }
                    }
                    if (caught < 0f && off > 0f && F.OnWall) caught = t;
                    if (how.EndsWith("after the catch") && !again && caught > 0f && t > caught + 0.6f)
                    {
                        again = true;
                        Tap(Key.Space);
                    }
                    if (pend == "" && H.Climber.CatchPending) pend = $"; the body's catch is waiting from {t:0.00} s";
                    if (begun < 0f && H.Climber.Starts > starts)
                    {
                        begun = t;
                        began = $"'{(H.Mix.ClimbNow != null ? H.Mix.ClimbNow.name : "?")}', {H.Climber.WorldNote}";
                    }
                    high = Mathf.Max(high, H.Player.transform.position.y - top);
                    if (n++ % 9 == 0) line += $" {t:0.00}:{face - H.Player.transform.position.z:0.00}/{H.Player.transform.position.y - top:0.00}{(F.OnWall ? "h" : H.Mix.Climbing ? "c" : H.Player.Grounded ? "g" : "a")}";
                    return false;
                });
                FreeClimbKeys.Hold(Key.Space, false);
                Mv(0f, 0f);
                Log($"   {nm}: hips {hips:0.00} m under the top; leaves at {off:0.00} s; my hold after it {(caught < 0f ? "none" : $"at {caught:0.00} s")}; the body's climb {(begun < 0f ? "none" : $"at {begun:0.00} s, {began}")} (air {H.Climber.AirCatches - air}, jump {H.Climber.JumpCatches - jc}){pend}; ends {Where()}");
                Log("     s:m from the face/m over the top (h hold, c climb, a air, g ground)" + line);
                bool key = again && !how.StartsWith("S held");
                if (caught >= 0f && (how.StartsWith("S held") || how.StartsWith("S and Space held"))) Fail($"{nm}: the S he pushed off with, still down, takes hold of the block behind him at {caught:0.00} s");
                if (key && how.Contains("stands") && begun < 0f && caught < 0f) Fail($"{nm}: new keys do nothing");
                if (begun >= 0f && !key) Fail($"{nm}: the body climbs the block behind him at {begun:0.00} s with no new key ({began})");
                if (high > -0.3f && !key && begun < 0f) Fail($"{nm}: he ends up on top without a new key");
                if (F.OnWall) Tap(Key.LeftCtrl);
                yield return Go(5f, () => Settled(0.4f));
                Object.Destroy(near);
                yield return null;
            }
        }

        // ---- 4: the wide leg at the 1.4 m block ----
        static IEnumerator Leg14()
        {
            Log("-- Space at the 1.4 m block: how far a foot goes out to the side, in the game and in the clip alone");
            var an = H.Mix.Anim;
            var hb = an.GetBoneTransform(HumanBodyBones.Hips);
            var toe = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
            var at = CornerTop((PlaygroundFreeClimb.MidZ.x + PlaygroundFreeClimb.MidZ.y) * 0.5f);
            yield return Put(new Vector3(CornerMid, at.y - PlaygroundFreeClimb.MidH, PlaygroundFreeClimb.MidZ.x - 0.6f), Vector3.forward);
            var right = Vector3.right;
            float t = 0f;
            var most = new float[2];
            var mostS = new string[2];
            var clipAt = new float[2];
            AnimationClip clip = null;
            string name = "";
            string line = "";
            int n = 0;
            System.Action look = () =>
            {
                if (!H.Mix.Climbing && !H.Mix.ClimbExiting) return;
                if (H.Mix.ClimbNow != null) name = H.Mix.ClimbNow.name;
                for (int i = 0; i < 2; i++)
                {
                    float x = Vector3.Dot(toe[i].position - hb.position, right) * (i == 0 ? -1f : 1f);
                    if (x <= most[i]) continue;
                    most[i] = x;
                    clipAt[i] = H.Mix.ClimbClipS;
                    mostS[i] = $"{t:0.00} s, clip {H.Mix.ClimbClipS:0.00} s{(H.Mix.ClimbJoining ? ", still blending in" : "")}{(H.Mix.ClimbExiting ? ", blending out" : "")}";
                }
                if (n++ % 6 == 0) line += $" {H.Mix.ClimbClipS:0.00}:{-Vector3.Dot(toe[0].position - hb.position, right) * 100f:0}/{Vector3.Dot(toe[1].position - hb.position, right) * 100f:0}";
            };
            sideAt = at + Vector3.up * 0.2f;
            side = new Vector3(0f, 1.2f, -3.6f);
            Mv(0f, 1f);
            H.Mix.AfterPose += look;
            Tap(Key.Space);
            Film(0.1f);
            yield return Go(2.4f, () =>
            {
                t += Time.deltaTime;
                return false;
            });
            H.Mix.AfterPose -= look;
            Mv(0f, 0f);
            Sheet("leg14", 6, 24);
            side = Vector3.zero;
            Log($"   in the game, '{name}': left foot at most {most[0] * 100f:0} cm out from the hips ({mostS[0]}), right {most[1] * 100f:0} cm ({mostS[1]})");
            Log("     clip s:left/right cm out" + line);
            yield return Go(3f, () => Settled(0.4f));
            foreach (var g in UnityEditor.AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets/_Survival" }))
                foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(UnityEditor.AssetDatabase.GUIDToAssetPath(g)))
                    if (!clip && o is AnimationClip c && c.name == name) clip = c;
            if (name == "" || !clip)
            {
                Fail($"the 1.4 m block: no climb, or its clip is not found ('{name}')");
                yield break;
            }
            var p0 = an.transform.position;
            var r0 = an.transform.rotation;
            var raw = new float[2];
            var rawS = new float[2];
            var same = new float[2];
            for (float s = 0f; s <= clip.length; s += 1f / 60f)
            {
                clip.SampleAnimation(an.gameObject, s);
                var rt = an.transform.right;
                for (int i = 0; i < 2; i++)
                {
                    float x = Vector3.Dot(toe[i].position - hb.position, rt) * (i == 0 ? -1f : 1f);
                    if (Mathf.Abs(s - clipAt[i]) < 0.009f) same[i] = x;
                    if (s < 1.85f || x <= raw[i]) continue;
                    raw[i] = x;
                    rawS[i] = s;
                }
            }
            an.transform.SetPositionAndRotation(p0, r0);
            Log($"   the clip alone, from 1.85 s: left {raw[0] * 100f:0} cm at {rawS[0]:0.00} s, right {raw[1] * 100f:0} cm at {rawS[1]:0.00} s; at the game's worst moments: left {same[0] * 100f:0}, right {same[1] * 100f:0} cm");
        }
    }
}
