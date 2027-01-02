using System;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room
{
    /// <summary>One player's leap: the rule (LeapRule) on his body. It reads no key: whoever drives him calls Ask, Again and Moves. It takes his body over the way the knock-down does (MoveAct's
    /// KnockedUntil and the walk's speed share), so nothing in MoveAct or MixBody is changed</summary>
    [DefaultExecutionOrder(195)] // after the wall climb (190), before MixBody (200)
    public sealed class FightLeap : MonoBehaviour
    {
        public int Player; public PlayerRig Rig; public readonly LeapRule Rule = new LeapRule(); public LeapNumbers N = LeapNumbers.Now; public LeapPose Pose { get; private set; }
        [NonSerialized] public bool Moves; bool again; float want, yaw0, yaw1, held = -9f; Vector3 way, from, was; public Vector3 Way => way; public int Leaps { get; private set; } public int Rolls { get; private set; } public int Tired { get; private set; } public float WentM { get; private set; } public string Ended { get; private set; } = "";
        GE.Survival.Swarm.KnockDown Knock => Rig.Player.GetComponent<GE.Survival.Swarm.KnockDown>();
        void OnDisable() => Stop("off"); void OnDestroy() => Pose?.Drop();
        /// <summary>He leaps this way now. False: he cannot (in the air, climbing, down, no breath)</summary>
        public bool Ask(Vector3 to)
        {
            var w = Rig.Player; var mix = Rig.Mix; if (Rule.On || !w.Grounded || w.Swimming || mix.Dead || mix.Climbing || mix.ClimbExiting || Rig.Free && Rig.Free.OnWall || MoveAct.Busy) return false;
            var b = Rig.Body; if (b && b.Spec != null && b.Spec.usesStamina) { float cost = Rig.Act.settings.diveStamina; if (b.Stamina < cost) { Tired++; Sfx.Play("effort_breath", w.transform.position + Vector3.up * 1.6f, 0.7f, 0.75f); return false; } b.Stamina -= cost; b.StaminaSpent += cost; }
            to.y = 0f; way = to.normalized; want = N.farM * Mathf.Clamp(b ? b.SnowHold : w.SpeedFactor, N.snowLeast, 1f); from = was = w.transform.position; WentM = 0f; yaw0 = mix.transform.eulerAngles.y; yaw1 = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg; mix.Crouched = false;
            Rule.Begin(); Leaps++; Ended = ""; again = false; w.SetSpeedShare(this, 0f); Hold(); Dodge.Rolled(Player, Time.time); float T = Mathf.Max(0.1f, N.airS), up = 4f * N.upM / T, g = 8f * N.upM / (T * T); w.Jump(up, up, g); Pose ??= new LeapPose(mix, Rig.FreeCopy);
            Sfx.Play("effort_breath", from + Vector3.up * 1.5f, 0.9f, UnityEngine.Random.Range(0.98f, 1.08f)); FightBits.Burst(FightBits.Puff.Snow, from + Vector3.up * 0.1f, Vector3.up - way, 10, 2f, 0.07f); return true;
        }
        /// <summary>Space again, while he is in it</summary>
        public void Again() { if (Rule.Now == LeapRule.Phase.Leap) again = true; }
        public void Stop(string why) { if (!Rule.On) return; Rule.Stop(); Ended = why; if (Rig && Rig.Player) Rig.Player.SetSpeedShare(this, 1f); Free(); }
        void Hold() { held = Time.time + 0.1f; if (MoveAct.KnockedUntil < held) MoveAct.KnockedUntil = held; } void Free() { if (MoveAct.KnockedUntil <= held) MoveAct.KnockedUntil = -9f; }

        void Update()
        {
            if (!Rig || !Rig.Mix || !Rule.On) return; var w = Rig.Player; var kn = Knock; if (kn && kn.Down) { Rule.Stop(); Ended = "thrown"; w.SetSpeedShare(this, 1f); return; } if (Rig.Mix.Dead || w.Swimming || !w.Controller.enabled) { Stop("dead, swims or rides"); return; }
            var p = w.transform.position; if ((p - was).magnitude > 3f) { Stop("put somewhere else"); return; } float dt = Time.deltaTime; var phase = Rule.Now; bool new1 = Rule.Step(dt, again, Moves, w.Grounded); again = false;
            if (new1)
            {
                if (phase == LeapRule.Phase.Leap) { bool roll = Rule.Now == LeapRule.Phase.Roll; if (roll) { Rolls++; w.SetSpeedShare(this, 1f); } Sfx.Play("dive_snow", p, roll ? 0.6f : 0.95f, roll ? 1.15f : 1f); FightBits.Burst(FightBits.Puff.Snow, p + way * 0.7f + Vector3.up * 0.15f, Vector3.up + way * 0.5f, roll ? 14 : 26, 2.4f, 0.09f, 0.9f); if (!roll) Sfx.Play("effort_breath", p + Vector3.up * 0.4f, 0.5f, 0.9f); }
                if (Rule.Now == LeapRule.Phase.Stand) Sfx.Play("getup_snow_rustle", p + Vector3.up * 0.4f, 0.7f, 1.05f);
                if (!Rule.On) { w.SetSpeedShare(this, 1f); Ended = phase == LeapRule.Phase.Roll ? "rolled up" : "stood up"; Free(); return; }
            }
            Hold(); // the walk's own speed counts as part of it, so the keys he holds in the roll are already his run when it ends
            float ms = Rule.Speed(want / Mathf.Max(0.1f, N.airS)) - Vector3.Dot(w.FlatVelocity, way); if (ms > 0.01f) w.Controller.Move(way * (ms * dt) + (w.Grounded && Rule.Now != LeapRule.Phase.Leap ? Vector3.down * (2f * dt) : Vector3.zero)); was = w.transform.position; var m = was - from; m.y = 0f; if (Rule.Now == LeapRule.Phase.Leap || Rule.Now == LeapRule.Phase.Lie) WentM = m.magnitude; Turn();
        }
        void Turn() { float u = Mathf.Clamp01(Rule.Age / 0.1f); Rig.Mix.transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(yaw0, yaw1, u * u * (3f - 2f * u)), 0f); }
        void LateUpdate()
        {
            if (Pose == null || !Rig || !Rig.Mix) return; var w = Rig.Player; var p = w.transform.position; if (Rule.On) Turn(); var g = w.Ground; var n = Vector3.up; if (g != null && Rule.Down) n = new Vector3(g.SurfaceHeight(p.x - 0.6f, p.z) - g.SurfaceHeight(p.x + 0.6f, p.z), 1.2f, g.SurfaceHeight(p.x, p.z - 0.6f) - g.SurfaceHeight(p.x, p.z + 0.6f)).normalized;
            Pose.Show(Rule, N, Time.deltaTime, w.SunkDepth * 0.7f, n);
        }
    }

    // THE KEYS (the input layer, this machine's own player only). In Fight mode Space leaps and a second Space rolls him up. Left Ctrl is the crouch, walking too, in both modes: the old roll is gone from it.
    // A climb wins over the leap only when he HOLDS a move key at a ledge he can take: no key held, or a key away from it, is always the leap.
    // Before the rig's own keys (-1): the old answers to these two keys are kept off for this one frame; LeapAfter (0) takes that back. Coder 5's MixClimberWorld would do it in two lines
    [DefaultExecutionOrder(-3)]
    public sealed class LeapKeys : MonoBehaviour
    {
        public FightLeap Leap; public Func<bool> Fighting; internal bool Shut, Try; internal float WasKnocked, WasJump; internal Vector3 To; /// <summary>A collider that is never climbed from the leap key (the enemy)</summary>
        public Func<Collider, bool> Never; public int Climbs { get; internal set; }
        void Awake() { var a = gameObject.AddComponent<LeapAfter>(); a.Keys = this; }
        void Update()
        {
            var rig = Leap.Rig; var kb = Keyboard.current; if (!rig || !rig.Mix || kb == null || !rig.Input || !rig.Input.enabled) { Leap.Moves = false; return; }
            var k = new Vector2((kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f), (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f)); bool moves = k.sqrMagnitude > 0.01f; Leap.Moves = moves; var mix = rig.Mix; bool wall = mix.Climbing || mix.ClimbExiting || rig.Free && rig.Free.OnWall;
            if (kb.leftCtrlKey.wasPressedThisFrame && !wall && !MoveAct.Busy) { Close(); if (rig.Player.Move.sqrMagnitude >= 0.04f || moves) crouch = true; }
            if (!kb.spaceKey.wasPressedThisFrame) return; if (Leap.Rule.On) { Leap.Again(); return; } if (wall || MoveAct.Busy || !Fighting() || !rig.Player.Grounded) return;
            To = LeapRule.Way(k, rig.Cam ? rig.Cam.Yaw : rig.Player.Yaw); var act = rig.Act; if (!act) return;
            if (moves && !Enemy(rig.Player.transform.position)) { Try = true; WasJump = act.settings.jumpM; act.settings.jumpM = 0f; } /* the rig's own Space looks for a climb; its plain jump is off for this frame */ else Leap.Ask(To);
        }
        internal bool crouch; void Close() { Shut = true; WasKnocked = MoveAct.KnockedUntil; MoveAct.KnockedUntil = Time.time + 0.001f; }
        readonly RaycastHit[] hits = new RaycastHit[16];
        bool Enemy(Vector3 feet) { if (Never == null) return false; for (float y = 0.4f; y < 1.7f; y += 0.6f) { int c = Physics.RaycastNonAlloc(feet + Vector3.up * y, To, hits, 1.6f, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < c; i++) if (Never(hits[i].collider)) return true; } return false; }
    }
    [DefaultExecutionOrder(0)]
    public sealed class LeapAfter : MonoBehaviour
    {
        public LeapKeys Keys; void Update()
        {
            var k = Keys; if (k.Shut) { k.Shut = false; MoveAct.KnockedUntil = k.WasKnocked; }
            if (!k.Try) return; k.Try = false; var rig = k.Leap.Rig; rig.Act.settings.jumpM = k.WasJump; if (rig.Mix.Climbing || rig.Mix.TurningTo || rig.Free && rig.Free.OnWall) { k.Climbs++; return; } k.Leap.Ask(k.To);
        }
        // the world's own crouch rule answers Left Ctrl only when he stands still (WorldPlayer, 2000); walking it is answered here, after it
        void LateUpdate() { if (!Keys.crouch) return; Keys.crouch = false; var m = Keys.Leap.Rig.Mix; if (Keys.Leap.Rig.Player.Move.sqrMagnitude >= 0.04f) m.Crouched = !m.Crouched; }
    }
}
