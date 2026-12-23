using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 A: a jump off the wall is seen as a push. The key's own frame starts a short crouch into the rock (hands and feet stay on their holds, so elbows and knees bend);
    // then the body leaves and the legs and arms, still on the rock, stretch. S + Space: the feet leave last, the stretched limbs stay with him in the air and give way to the fall's own pose, and he flies on at the speed he pushed with
    public sealed partial class FreeClimber
    {
        float crT = 9f, pitch, sprT = 9f; Vector3 carryV, pushAt; readonly Vector3[] sprO = new Vector3[4]; readonly bool[] sprOff = new bool[4]; bool pushFree;
        public float PushT => Now == Mode.Push ? gT : -1f; public bool Crouching => (Now == Mode.Hop && crT < S.crouchS) || (Now == Mode.Push && gT < S.crouchS);
        float CrouchW => Now == Mode.Hop ? crT < S.crouchS ? Mathf.SmoothStep(0f, 1f, crT / S.crouchS) : 1f - Mathf.SmoothStep(0f, 1f, (crT - S.crouchS) / Mathf.Max(0.02f, S.extendS)) : 0f;
        void Crouch(float dt) { crT += dt; pitch = 0f; }
        Vector3 Crouched() => CrouchW > 0f ? (-N * S.crouchIn - U * S.crouchDown) * CrouchW : Vector3.zero;

        void PushStart()
        {
            pushV = MixClimber.Flat(N).normalized * S.pushOut + Vector3.up * S.pushUp; gT = 0f; pitch = 0f; pushAt = P; pushFree = false; Now = Mode.Push;
            for (int i = 0; i < 4; i++) { sprOff[i] = false; sprO[i] = limb[i].Have ? limb[i].Out : limb[i].Tip.position; }
        }
        void Pushing(float dt)
        {
            gT += dt; float c = S.crouchS, e = Mathf.Max(0.05f, S.pushS); var low = -N * S.crouchIn - U * S.crouchDown;
            if (gT < c) { float k = Mathf.SmoothStep(0f, 1f, gT / c); P = pushAt + low * k; pitch = -S.pushLean * 0.5f * k; return; }
            float t = gT - c; pitch = Mathf.Lerp(-S.pushLean * 0.5f, S.pushLean, Mathf.SmoothStep(0f, 1f, t / e));
            if (t < e) { P = pushAt + low + pushV * (t * t / (2f * e)); }
            else { pushV += Vector3.down * 9.81f * dt; P += pushV * dt; pushFree = true; }
            var o = MixClimber.Flat(N).normalized; bool wall = Physics.SphereCast(Hips, 0.2f, o, out var h, pushV.magnitude * dt + 0.15f, ~0, QueryTriggerInteraction.Ignore) && !LedgeFind.Own(Q, h.collider); if (wall) { pushV.x = pushV.z = 0f; pushFree = true; }
            if (pushFree && (pushV.y <= 0f || wall)) { carryV = MixClimber.Flat(pushV); sprT = 0f; LetGo("pushed off"); PushedOffStart(); }
        }
        // B27 (the director's film, 12-23): pushed off, he was back on his feet in the gap at once, S still down, and the next Space climbed the block behind him.
        // From the push-off till he stands and has let the move keys go, nothing carried over from it counts: no hold with the key he left with (needRelease),
        // the body's own climb takes no top (Space is only a jump), and a hold taken in that time goes up only on a new W or Space
        bool pushedOff;
        bool upWait;
        bool upWas;
        float pushedT;
        float standT;
        LedgeRules noTops;
        LedgeRules theirRules;
        const float PushStandS = 1.5f;
        /// <summary>After a push-off, till he stands with the keys let go</summary>
        public bool PushedOff => pushedOff;
        /// <summary>In a hold taken after a push-off: up only on a new W or Space</summary>
        public bool UpWaits => upWait;

        void PushedOffStart()
        {
            pushedOff = true;
            pushedT = 0f;
            standT = 0f;
            if (theirRules != null) return;
            theirRules = Climber.S.ledge;
            noTops = JsonUtility.FromJson<LedgeRules>(JsonUtility.ToJson(theirRules));
            // every top is a step to it: nothing to climb
            noTops.minHeight = 99f;
            Climber.S.ledge = noTops;
        }
        void PushedOffEnd()
        {
            pushedOff = false;
            if (theirRules == null) return;
            if (Climber && Climber.S && Climber.S.ledge == noTops) Climber.S.ledge = theirRules;
            theirRules = null;
        }
        void PushedOffStep(float dt)
        {
            if (!pushedOff) return;
            pushedT += dt;
            bool stands = Player.Grounded && pushedT > 0.1f;
            standT = stands ? standT + dt : 0f;
            bool keys = Held() != Vector3.zero;
            if (Now != Mode.Off || Mix.Climbing || Mix.ClimbExiting || (stands && !keys) || standT > PushStandS) PushedOffEnd();
        }
        void UpWait(ref Vector2 m, bool space)
        {
            if (!upWait) return;
            bool up = Player.Move.y > 0.3f;
            if (space || (up && !upWas) || Player.Move.sqrMagnitude < 0.01f) upWait = false;
            upWas = up;
            if (upWait && m.y > 0f) m.y = 0f;
        }
        void PushEnd() { sprT = 9f; carryV = Vector3.zero; pitch = 0f; crT = 9f; }
        // in the air he keeps the speed he pushed off with; on his feet it is gone in a step
        void Carry(float dt)
        {
            if (sprT < 9f)
            {
                sprT += Player.Grounded ? dt * 3f : dt;
                if (sprT > S.pushAirS) sprT = 9f;
            }
            if (carryV == Vector3.zero) return;
            if (Mix.Climbing || Now != Mode.Off)
            {
                carryV = Vector3.zero;
                return;
            }
            // W back toward the wall takes the speed away: he can still catch it
            bool back = Vector3.Dot(Held(), carryV) < -0.3f * carryV.magnitude;
            if (Player.Grounded) carryV = Vector3.MoveTowards(carryV, Vector3.zero, 18f * dt);
            else if (back) carryV = Vector3.MoveTowards(carryV, Vector3.zero, S.pushBrake * dt);
            // on the ground pressed down too: a purely sideways move tells the walker he is in the air
            var down = Player.Grounded ? Vector3.down * 0.05f : Vector3.zero;
            Player.Controller.Move(carryV * dt + down);
        }
        /// <summary>Hands and feet in the push-off: on their holds while he crouches and stretches (the hands leave first, the feet as the legs are straight), then stretched toward the wall, then the fall's own pose. True: the limb is done</summary>
        bool PushLimb(Limb l, Vector3 m, float dt)
        {
            bool air = Now == Mode.Off && sprT < 9f; if (Now != Mode.Push && !air) return false; int i = System.Array.IndexOf(limb, l); l.Planted = false; l.Keep = 0f; l.Air = 0f; var keep = l.C.rotation; var heel = l.C.position - m;
            float arm = ((l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude) * 0.985f, t = gT - S.crouchS; Vector3 goal;
            if (!air && !sprOff[i])
            {
                goal = l.Out; bool far = (goal + heel - l.A.position).magnitude > arm; if (t > 0f && (far || (l.Hand && t > S.pushS * S.handsOffAt) || pushFree)) { sprOff[i] = true; sprO[i] = goal - hips.position; }
            }
            else goal = Vector3.zero;
            if (air || sprOff[i])
            {
                float s = i % 2 == 0 ? -1f : 1f; var into = -MixClimber.Flat(N).normalized; var r = Vector3.Cross(Vector3.up, into); var to = l.Hand ? into * S.airHand.z + Vector3.up * S.airHand.y + r * (s * S.airHand.x) : into * S.airFoot.z + Vector3.up * S.airFoot.y + r * (s * S.airFoot.x);
                sprO[i] = Vector3.Lerp(sprO[i], to, 1f - Mathf.Exp(-dt / 0.10f)); goal = hips.position + sprO[i]; if (air) goal = Vector3.Lerp(goal, m, Mathf.SmoothStep(0f, 1f, sprT / Mathf.Max(0.05f, S.pushAirS)));
            }
            l.Out = goal; if ((goal - m).sqrMagnitude > 1e-8f) { MixBody.TwoBone(l.A, l.B, l.C, l.C.position + goal - m); l.C.rotation = keep; } return true;
        }
    }
}
