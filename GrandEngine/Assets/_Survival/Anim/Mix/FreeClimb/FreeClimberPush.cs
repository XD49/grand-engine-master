using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 A: a jump off the wall is seen as a push. The key's own frame starts a short crouch into the rock (hands and feet stay on their holds, so elbows and knees bend);
    // then the body leaves and the legs and arms, still on the rock, stretch. S + Space: the feet leave last, the stretched limbs stay with him in the air and give way to the fall's own pose, and he flies on at the speed he pushed with
    public sealed partial class FreeClimber
    {
        float crT = 9f, pitch, sprT = 9f; Vector3 pushAt; readonly Vector3[] sprO = new Vector3[4]; readonly bool[] sprOff = new bool[4]; bool pushFree;
        public float PushT => Now == Mode.Push ? gT : -1f; public bool Crouching => (Now == Mode.Hop && crT < S.crouchS) || (Now == Mode.Push && gT < S.pushCrouchS) || NoGoOn;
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
            gT += dt; float c = Mathf.Max(0.02f, S.pushCrouchS), e = Mathf.Max(0.05f, S.pushS); var low = (-N * S.crouchIn - U * S.crouchDown) * 0.5f;
            if (gT < c) { float k = Mathf.SmoothStep(0f, 1f, gT / c); P = pushAt + low * k; pitch = -S.pushLean * 0.5f * k; return; }
            float t = gT - c; pitch = Mathf.Lerp(-S.pushLean * 0.5f, S.pushLean, Mathf.SmoothStep(0f, 1f, t / e));
            if (t < e) { P = pushAt + low + pushV * (t * t / (2f * e)); }
            else pushFree = true;
            var o = MixClimber.Flat(N).normalized; bool wall = Physics.SphereCast(Hips, 0.2f, o, out var h, pushV.magnitude * dt + 0.15f, ~0, QueryTriggerInteraction.Ignore) && !LedgeFind.Mine(Q, h.collider); if (wall) { pushV.x = pushV.z = 0f; pushFree = true; }
            if (!pushFree) return;
            // the stretch is over: the fall's own pose from here on
            var way = MixClimber.Flat(N).normalized;
            float done = Mathf.Max(0f, Vector3.Dot(P - pushAt, way));
            sprT = 0f;
            LetGo("pushed off");
            Fly(way, wall ? 0f : Mathf.Max(0f, S.pushFar - done), S.pushOut, true);
            PushedOffStart();
        }
        // B27 (the director, 12-23: he is out of it as fast as possible, and it is no jump to another wall yet).
        // From the push-off till his feet are on the ground nothing takes hold: no face, no edge, and Space does nothing.
        // Down there it goes on till Space has been still for PushQuietS and the move keys were let go once (or he stands PushStandS): keys hammered in the air do not climb the next block
        bool pushedOff;
        bool pushDown;
        bool pushKeysUp;
        float pushedT;
        float standT;
        float quietT;
        float pushTop;
        int pushFalls;
        LedgeRules noTops;
        LedgeRules theirRules;
        const float PushStandS = 0.6f;
        const float PushQuietS = 0.35f;
        const float PushMostS = 6f;
        /// <summary>After a push-off: nothing takes hold yet</summary>
        public bool PushedOff => pushedOff;
        /// <summary>The body's own ledge rules, also while a push-off has others in their place</summary>
        public LedgeRules BodyRules => theirRules ?? Climber.S.ledge;
        /// <summary>Off the wall, and nothing of the climb is left in his pose</summary>
        public bool Neutral => Now == Mode.Off && fade <= 0f && sprT >= 9f;

        void PushedOffStart()
        {
            pushedOff = true;
            pushTop = Player.transform.position.y;
            pushFalls = Body.Falls;
            pushDown = pushKeysUp = false;
            pushedT = standT = quietT = 0f;
            if (theirRules != null) return;
            theirRules = Climber.S.ledge;
            noTops = JsonUtility.FromJson<LedgeRules>(JsonUtility.ToJson(theirRules));
            // every top is a step to it: nothing to climb
            noTops.minHeight = 99f;
            // nor an edge for his hands (Coder 5's gap catch): a push-off is no jump
            noTops.gapCatch = false;
            noTops.airCatch = false;
            Climber.S.ledge = noTops;
        }
        void PushedOffEnd()
        {
            pushedOff = false;
            if (theirRules == null) return;
            if (Climber && Climber.S && Climber.S.ledge == noTops) Climber.S.ledge = theirRules;
            theirRules = null;
        }
        // ground, or a slope he can hold with bare hands: not a steep face his feet brush
        bool FeetDown()
        {
            if (!Player.Grounded || pushedT < 0.1f) return false;
            if (!LedgeFind.Down(Q, Player.transform.position + Vector3.up * 0.4f, 0.9f, out _, out var gn, out _)) return true;
            return Deg(gn) <= S.bareTo + 1f;
        }
        void PushedOffStep(float dt)
        {
            if (!pushedOff) return;
            // he goes down the slope he landed on, and gets up at its foot: only then is his Space or his key looked at again
            if (tumbling || lying != Lie.None) return;
            pushedT += dt;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            bool space = kb != null && kb.spaceKey.wasPressedThisFrame;
            quietT = space ? 0f : quietT + dt;
            if (pushedT >= 0.1f && TumbleOn(pushTop, pushFalls)) return;
            pushDown |= FeetDown();
            if (pushDown) standT += dt;
            if (pushDown && Held() == Vector3.zero) pushKeysUp = true;
            bool still = pushDown && quietT > PushQuietS && (pushKeysUp || standT > PushStandS);
            if (still || pushedT > PushMostS) PushedOffEnd();
        }
        void PushEnd()
        {
            sprT = 9f;
            flying = false;
            pitch = 0f;
            crT = 9f;
        }
        // out from the wall in the air. The push's own way (only): this far and no further, whatever key is down
        bool flying;
        bool flyOnly;
        float flySpeed;
        float flyLeft;
        Vector3 flyDir;
        Vector3 flyAt;
        void Fly(Vector3 dir, float far, float speed, bool only)
        {
            flying = true;
            flyOnly = only;
            flyDir = dir;
            flyLeft = far;
            flySpeed = speed;
            flyAt = Player.transform.position;
        }
        void Carry(float dt)
        {
            if (sprT < 9f)
            {
                sprT += dt;
                if (sprT > S.pushAirS) sprT = 9f;
            }
            if (!flying) return;
            // pushed off low he comes down before he is all the way out: he goes on to there
            if (Mix.Climbing || Now != Mode.Off || (Player.Grounded && !flyOnly) || flyLeft <= 0.02f && Player.Grounded)
            {
                flying = false;
                return;
            }
            // it ends softly
            float v = Mathf.Clamp(flyLeft * 12f, 0.3f, flySpeed);
            if (!flyOnly) flyAt = Player.transform.position;
            float go = Mathf.Min(flyLeft, v * dt);
            flyLeft -= go;
            flyAt += flyDir * go;
            var to = MixClimber.Flat(flyAt - Player.transform.position);
            // on the ground pressed down too: a purely sideways move tells the walker he is in the air
            var down = Player.Grounded ? Vector3.down * 0.05f : Vector3.zero;
            Player.Controller.Move(Vector3.ClampMagnitude(to, 0.2f) + down);
            // something stands in the way: no further
            if (MixClimber.Flat(flyAt - Player.transform.position).magnitude > 0.05f)
            {
                flyAt = Player.transform.position;
                flyLeft = 0f;
            }
        }
        /// <summary>Hands and feet in the push-off: on their holds while he crouches and stretches (the hands leave first, the feet as the legs are straight), then stretched toward the wall, then the fall's own pose. True: the limb is done</summary>
        bool PushLimb(Limb l, Vector3 m, float dt)
        {
            bool air = Now == Mode.Off && sprT < 9f; if (Now != Mode.Push && !air) return false; int i = System.Array.IndexOf(limb, l); l.Planted = false; l.Keep = 0f; l.Air = 0f; var keep = l.C.rotation; var heel = l.C.position - m;
            float arm = ((l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude) * 0.985f, t = gT - S.pushCrouchS; Vector3 goal;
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
