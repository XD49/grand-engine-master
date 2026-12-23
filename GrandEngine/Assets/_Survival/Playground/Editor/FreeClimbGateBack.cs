using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B31 (director 12-23: "the character should turn around smoothly instead"): his back, his side and a shoulder to a face, gear on, with and without Space
    public static partial class FreeClimbGate
    {
        const float BackTurnMax = 12f, BackCamMax = 8f, BackLimbCm = 25f;

        static IEnumerator BackTo()
        {
            Log("-- his back or his side to a face, gear on (part back): without Space no hold, with Space he turns round first");
            foreach (string where in new[] { "face 90", "face 75", "face 55", "55 rock" })
                foreach (var way in new[] { ("facing it, W", 0f, 0f, 1f), ("side to it, A", 90f, -1f, 0f), ("side to it, D", -90f, 1f, 0f), ("back to it, S", 180f, 0f, -1f) })
                    foreach (bool space in new[] { false, true })
                    {
                        if (space && way.Item2 == 0f) continue;
                        yield return BackOne(where, way.Item1, way.Item2, new Vector2(way.Item3, way.Item4), space);
                    }
        }

        static IEnumerator BackOne(string where, string way, float yaw, Vector2 key, bool space)
        {
            string nm = $"{where}, {way}{(space ? " + Space" : "")}";
            Vector3 at;
            if (where == "55 rock") Lane(where, -1.2f, out at);
            else at = PlaygroundFreeClimb.Faces[where == "face 90" ? 4 : where == "face 75" ? 2 : 0].Foot + new Vector3(where == "face 75" ? 2f : 0f, 0f, -1.1f);
            var look = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            yield return Put(at, look);
            F.Gear = true;
            yawFor = yaw;
            yield return Go(0.6f);
            int takes = F.Attaches, backs = F.BackTakes, turns = H.Climber.TurnRounds, jumps = H.Climber.Act.Jumps;
            var legL = H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            var legR = H.Mix.Anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            float HipYaw()
            {
                var a = legR.position - legL.position;
                return Mathf.Atan2(-a.z, a.x) * Mathf.Rad2Deg;
            }
            float t = 0f, body = 0f, bodyAt = 0f, cam = 0f, limb = 0f, limbAt = 0f, held = -1f, tapped = -1f;
            float yawWas = HipYaw(), camWas = H.Camera.transform.eulerAngles.y;
            var was = new Vector3[4];
            for (int i = 0; i < 4; i++) was[i] = bones[i].position;
            if (space && yaw == 180f)
            {
                side = new Vector3(-3.2f, 0.4f, -1f);
                sideAt = hips.position;
                Film(0.08f);
            }
            Mv(key.x, key.y);
            yield return Go(2.4f, () =>
            {
                t += Time.deltaTime;
                if (space && tapped < 0f && t > 0.6f)
                {
                    tapped = t;
                    Tap(Key.Space);
                }
                if (held < 0f && F.OnWall) held = t;
                // the walk's own first step is not the turn
                bool on = !space || tapped > 0f;
                float y = HipYaw(), c = H.Camera.transform.eulerAngles.y;
                float dy = Mathf.Abs(Mathf.DeltaAngle(yawWas, y));
                if (on && t > 0.3f && dy > body)
                {
                    body = dy;
                    bodyAt = t;
                }
                if (on) cam = Mathf.Max(cam, Mathf.Abs(Mathf.DeltaAngle(camWas, c)));
                yawWas = y;
                camWas = c;
                for (int i = 0; i < 4; i++)
                {
                    float d = (bones[i].position - was[i]).magnitude;
                    was[i] = bones[i].position;
                    if (on && t > 0.3f && d > limb)
                    {
                        limb = d;
                        limbAt = t;
                    }
                }
                return false;
            });
            Mv(0f, 0f);
            bool took = F.Attaches != takes;
            float faced = Mathf.Abs(Mathf.DeltaAngle(H.Mix.transform.eulerAngles.y, 0f));
            Log($"   {nm,-36} | {(took ? $"holds at {held:0.00} s" : "no hold")}, turned by the hold {F.BackTakes - backs}, by the ledge climb {H.Climber.TurnRounds - turns}, jumps {H.Climber.Act.Jumps - jumps} | the body turns {body:0.0} deg in a frame ({bodyAt:0.00} s), the camera {cam:0.0} deg, a hand or foot {limb * 100f:0} cm ({limbAt:0.00} s); {faced:0} deg off the face at the end; {F.Note}");
            bool want = space || yaw == 0f;
            if (took != want) Fail($"{nm}: {(took ? "takes hold" : "does not take hold")} ({F.Note})");
            if (want && faced > 15f) Fail($"{nm}: ends {faced:0} deg off the face");
            if (body > BackTurnMax) Fail($"{nm}: the body turns {body:0.0} deg in a frame at {bodyAt:0.00} s (limit {BackTurnMax:0})");
            if (cam > BackCamMax) Fail($"{nm}: the camera turns {cam:0.0} deg in a frame (limit {BackCamMax:0})");
            if (want && limb * 100f > BackLimbCm) Fail($"{nm}: a hand or foot goes {limb * 100f:0} cm in a frame at {limbAt:0.00} s (limit {BackLimbCm:0})");
            if (space && yaw == 180f)
            {
                side = Vector3.zero;
                Sheet("back_" + where.Replace(" ", "_"), 6, 18);
            }
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(6f, () => Settled(0.4f) && !F.IsDown);
        }
    }
}
