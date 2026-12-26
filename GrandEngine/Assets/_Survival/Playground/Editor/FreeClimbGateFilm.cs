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
            if (Want("gapcatch")) yield return GapCatch();
            if (Want("rifle")) yield return RifleExits();
            if (Want("edgespace")) yield return EdgeSpace();
            yield return UnderCam(); // HULL-CAM-1 round 7: only when FC_ONLY names "under"
            if (Want("back")) yield return BackTo();
            if (Want("built")) yield return BuiltIn();
            if (Want("turned")) yield return Turned(PlaygroundFreeClimb.Faces);
            if (Want("down")) yield return DownToFoot();
            if (Want("life")) yield return FallLife();
            if (Want("foot")) yield return SlopeFoot();
            if (Want("ctrl")) yield return EdgeCtrl();
            if (Want("seen")) yield return TurnSeen();
            if (Want("near")) yield return RifleNear();
            if (Want("line")) yield return StaminaLine();
            if (only == "linescreen") yield return LineScreen();
            if (Want("leg14")) yield return Leg14();
        }

        // ---- 1: the edge toward the gap ----
        static IEnumerator GapEdge()
        {
            Log("-- the edge toward the 1 m gap: walking at it with the gear on is the hold under it, bare hands walk off; Space jumps it");
            float farEdge = PlaygroundFreeClimb.FarZ.y;
            foreach (bool gear in new[] { true, false })
                foreach (string how in new[] { "walks on", "walks on at a slant", "runs on", "Space at the edge", "Space at the edge at a slant", "the other way, nothing in front", "the other way, a block 1.35 m across", "the other way, a block 1.7 m across" })
                {
                    bool back = how.StartsWith("the other");
                    float across = how.Contains("1.35") ? 1.35f : how.Contains("1.7") ? 1.7f : 0f;
                    // the body's own rule for bare hands: 1.5 m clear, or he walks off
                    bool open = gear || (back && across != 1.35f);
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
                    if (open && !jumpsIt)
                    {
                        if (turned + climbedDown == 0) Fail($"{nm}: he does not go down the face");
                        if (gear && (turned == 0 || !F.OnWall)) Fail($"{nm}: he is not in the hold ({Where()}, {F.TopNote})");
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
            Log("-- the push-off from the far block's face, the near block 1 m behind him: nothing takes hold till his feet are down");
            float open = PlaygroundFreeClimb.FarZ.x;
            float face = open;
            float top = CornerTop(open + 1f).y;
            var cc = H.Player.Controller;
            // the director, 12-23: from the push-off till his feet are down nothing takes hold and Space does nothing; hammered keys end with him standing in the gap
            foreach (string how in new[] { "S and Space let go", "S held, Space let go", "S and Space held", "S held, Space at 10 Hz", "keys let go, Space at 10 Hz", "W held from the air on, Space at 10 Hz", "W held from the air on", "S let go and pressed again, held", "stands 0.8 s, then S and Space" })
            {
                string nm = $"push-off, {how}";
                bool spam = how.EndsWith("10 Hz");
                bool anew = how.StartsWith("stands");
                // as he came there: from the top onto the face, a little down; the block behind him stands 1 m away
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
                // the block behind him stops him before the set distance: this much room he has
                float room = PlaygroundFreeClimb.GapM - (face - H.Player.transform.position.z) - cc.radius - cc.skinWidth;
                float want = Mathf.Min(F.S.pushFar, room);
                int starts = H.Climber.Starts, jumps = H.Climber.Act.Jumps;
                float t = 0f, begun = -1f, held = -1f, off = -1f, down = -1f, calm = -1f, high = -9f, far = 0f;
                float z0 = H.Player.transform.position.z;
                string began = "", line = "";
                int n = 0;
                bool again = false;
                Mv(0f, -1f);
                FreeClimbKeys.Hold(Key.Space, true);
                yield return Go(2.6f, () =>
                {
                    t += Time.deltaTime;
                    if (spam) FreeClimbKeys.Hold(Key.Space, Mathf.Repeat(t, 0.1f) < 0.05f);
                    else if (how != "S and Space held" && !again && t > 0.05f) FreeClimbKeys.Hold(Key.Space, false);
                    if (off < 0f && !F.OnWall) off = t;
                    bool air = off > 0f && t > off + 0.02f;
                    if (how.StartsWith("S and Space let go") || how.StartsWith("keys let go") || anew) { if (t > 0.05f && !again) Mv(0f, 0f); }
                    if (how.StartsWith("W held") && air) Mv(0f, 1f);
                    if (how.StartsWith("S let go and") && air) Mv(0f, t > off + 0.06f ? -1f : 0f);
                    if (down < 0f && off > 0f && H.Player.Grounded) down = t;
                    if (anew && !again && down > 0f && t > down + 0.8f)
                    {
                        again = true;
                        Mv(0f, -1f);
                        Tap(Key.Space);
                    }
                    if (calm < 0f && off > 0f && F.Neutral) calm = t;
                    if (held < 0f && off > 0f && F.OnWall) held = t;
                    if (begun < 0f && H.Climber.Starts > starts)
                    {
                        begun = t;
                        began = $"'{(H.Mix.ClimbNow != null ? H.Mix.ClimbNow.name : "?")}', {H.Climber.WorldNote}";
                    }
                    high = Mathf.Max(high, H.Player.transform.position.y - top);
                    if (off > 0f && t < off + 0.45f) far = Mathf.Max(far, z0 - H.Player.transform.position.z);
                    if (n++ % 9 == 0) line += $" {t:0.00}:{face - H.Player.transform.position.z:0.00}/{H.Player.transform.position.y - top:0.00}{(F.OnWall ? "h" : H.Mix.Climbing ? "c" : H.Player.Grounded ? "g" : "a")}";
                    return false;
                });
                string ends = Where();
                bool stood = H.Player.Grounded && !F.OnWall && !H.Mix.Climbing && H.Player.transform.position.y < top - 1.5f;
                int jumped = H.Climber.Act.Jumps - jumps;
                FreeClimbKeys.Hold(Key.Space, false);
                Mv(0f, 0f);
                Log($"   {nm}: hips {hips:0.00} m under the top; off the wall {off:0.00} s after the key, the fall's own pose {calm - off:0.00} s later, {far:0.00} m out ({room:0.00} m of room), feet down at {down:0.00} s; hold {(held < 0f ? "none" : $"at {held:0.00} s")}; the body's climb {(begun < 0f ? "none" : $"at {begun:0.00} s, {began}")}; jumps {jumped}; ends {ends}");
                Log("     s:m from the face/m over the top (h hold, c climb, a air, g ground)" + line);
                bool early(float at) => at >= 0f && (down < 0f || at < down);
                if (early(held) || early(begun)) Fail($"{nm}: something takes hold before his feet are down (hold {held:0.00} s, climb {begun:0.00} s, down {down:0.00} s)");
                if (far < want - 0.1f || far > want + 0.15f) Fail($"{nm}: {far:0.00} m out ({want:0.00} m wanted: {F.S.pushFar:0.00} set, {room:0.00} of room)");
                if (calm < 0f || calm - off > 0.15f) Fail($"{nm}: the fall's own pose comes {calm - off:0.00} s after he left the wall (limit 0.15)");
                if (!anew && !how.Contains("held") && !stood) Fail($"{nm}: he does not end on his feet in the gap ({ends})");
                if (spam && (!stood || held >= 0f || begun >= 0f || jumped > 0)) Fail($"{nm}: Space hammered: hold {held:0.00} s, climb {begun:0.00} s, jumps {jumped}, ends {ends}");
                if (anew && held < 0f && begun < 0f && jumped == 0) Fail($"{nm}: new keys do nothing");
                if (spam)
                {
                    // the keys rest: Space is the jump (or the climb) again
                    yield return Go(0.6f);
                    int j0 = H.Climber.Act.Jumps, s0 = H.Climber.Starts;
                    Tap(Key.Space);
                    yield return Go(0.4f);
                    if (H.Climber.Act.Jumps == j0 && H.Climber.Starts == s0) Fail($"{nm}: 0.6 s after the last key Space still does nothing");
                }
                if (F.OnWall) Tap(Key.LeftCtrl);
                yield return Go(5f, () => Settled(0.4f));
                Object.Destroy(near);
                yield return null;
            }
        }

        // ---- the Lead, 12-23: the jump across 2.5 m, gear on the same as gear off ----
        static IEnumerator GapCatch()
        {
            Log("-- a jump from the 2.2 m block to the level one across 2.5 m: his hands take the far edge, gear on the same as off");
            float edge = PlaygroundYard.GapFromZ.y;
            float farZ = PlaygroundYard.GapLevelZ.x;
            float x = PlaygroundYard.GapAtX;
            float topY = PlaygroundYard.GapGroundY + PlaygroundYard.GapH;
            foreach (string how in new[] { "W let go in the air, then Space", "W let go in the air, then S", "W held" })
            {
                var says = new string[2];
                foreach (bool gear in new[] { false, true })
                {
                    string nm = $"across 2.5 m, {(gear ? "gear on" : "bare hands")}, {how}";
                    yield return PutTop(new Vector3(x, topY, edge - 1.6f), Vector3.forward);
                    F.Gear = gear;
                    int gc = H.Climber.GapCatches, mine = F.Attaches, jumps = H.Climber.Act.Jumps;
                    float t = 0f, at = -1f, hang = 0f;
                    bool jumped = false;
                    Mv(0f, 1f);
                    yield return Go(3f, () =>
                    {
                        if (!jumped && edge - H.Player.transform.position.z < 0.35f)
                        {
                            jumped = true;
                            Tap(Key.Space);
                        }
                        if (jumped) t += Time.deltaTime;
                        // the walker stops in the air within 0.2 s of the key
                        if (how != "W held" && farZ - H.Player.transform.position.z < 0.75f) Mv(0f, 0f);
                        if (at < 0f && H.Climber.GapCatches > gc) at = t;
                        return at >= 0f || F.OnWall || (t > 0.3f && H.Player.Grounded);
                    });
                    bool caught = H.Climber.GapCatches > gc;
                    if (how != "W held" && caught)
                    {
                        yield return Go(1.2f, () =>
                        {
                            if (H.Climber.Hanging) hang += Time.deltaTime;
                            return false;
                        });
                        if (hang < 0.4f) Fail($"{nm}: he does not hang ({hang:0.00} s)");
                        if (how.EndsWith("Space")) Tap(Key.Space);
                        else Mv(0f, -1f);
                        yield return Go(0.2f);
                        Mv(0f, 0f);
                    }
                    yield return Go(4f, () => Settled(0.4f));
                    Mv(0f, 0f);
                    float up = H.Player.transform.position.y - topY;
                    bool top = up > -0.2f && H.Player.transform.position.z > farZ - 0.1f;
                    int took = F.Attaches - mine;
                    says[gear ? 1 : 0] = $"{(caught ? "caught" : "not caught")}, {(top ? "on the far top" : up < -1.5f ? "on the ground" : "between")}, my holds {took}";
                    Log($"   {nm}: jumps {H.Climber.Act.Jumps - jumps}, {says[gear ? 1 : 0]}; at {at:0.00} s, hangs {hang:0.00} s; {up:0.00} m from the top ({H.Climber.GapNote} | {F.Note})");
                    if (!caught) Fail($"{nm}: his hands do not take the far edge ({H.Climber.GapNote})");
                    if (caught && top != !how.EndsWith("S")) Fail($"{nm}: ends {up:0.00} m from the far top");
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(3f, () => Settled(0.4f));
                }
                if (says[0] != says[1]) Fail($"across 2.5 m, {how}: gear off '{says[0]}', gear on '{says[1]}'");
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
