using System;
using UnityEngine;

namespace GE.Survival.Move
{
    // FIGHT-LEAP-1 (the director, 3 Jan 2027). In fight mode Space always leaps, the way the move keys point (none: the way he looks).
    //   He lands lying where the leap took him and lies there till a move key is held; then he stands up and goes on.
    //   Space once more just before he lands: the landing is a roll, up to a walk, with most of his speed kept. One try for each leap.
    // Behind fight.leap, off: the dive on Left Ctrl as before. This reads no key: who reads them calls LeapKey.
    [Serializable]
    public sealed class LeapSettings
    {
        // the way through the air: m on firm ground, s
        public float farM = 3.6f, airS = 0.45f;
        // the second press counts from so long before he lands till so long after, s
        public float earlyS = 0.2f, lateS = 0.06f;
        public float rollS = 0.5f;
        // the part of the speed he leapt with that he has after the roll (never under his walk)
        public float keepShare = 0.9f;
        public float upS = 0.65f;
        public float stamina = 18f;
        // a press while he cannot leap yet is kept for so long, s
        public float askS = 0.25f;
        // no move key held: 0 = he leaps the way he looks, 1 = backward
        public float noKeyBack;
    }

    public sealed partial class MoveAct
    {
        // over an edge he may fly on for so long after the leap's own time, s
        const float FallMostS = 1f;
        // he lies at least so long before a held key gets him up, s
        const float LieLeastS = 0.12f;
        // s into the get-up's end: he goes off at this part of his walk
        const float UpGoShare = 0.7f;

        /// <summary>fight.leap</summary>
        public static bool LeapOn;
        /// <summary>Is he in fight mode? The mode's owner says it</summary>
        public static Func<bool> InFight;
        /// <summary>Space is the leap now</summary>
        public static bool LeapKeys => LeapOn && InFight != null && InFight();

        public LeapSettings leap = new LeapSettings();
        /// <summary>He is on a climb of his hands: no leap from there (the free climb says it)</summary>
        [NonSerialized] public bool OnWall;
        /// <summary>What he does now belongs to a leap</summary>
        public bool Leaping { get; private set; }
        public Vector3 Dir => dir;
        /// <summary>s since this part (the air, the lying, the roll, the get-up) began</summary>
        public float PartS => Time.time - t0;
        public int Leaps { get; private set; }
        public int LeapRolls { get; private set; }
        /// <summary>Second presses that came too early</summary>
        public int LeapEarly { get; private set; }

        float askT = -9f, landT, leapFromV;
        bool tried, rollAsked;

        /// <summary>Space in fight mode</summary>
        public void LeapKey()
        {
            if (Leaping && Now == Act.Dive)
            {
                // one try: pressing on and on is not timing
                if (tried) return;
                tried = true;
                rollAsked = InWindow(Time.time - t0, leap);
                if (!rollAsked) LeapEarly++;
                return;
            }
            askT = Time.time;
        }

        /// <summary>Does a press so long after the take-off turn the landing into a roll? After the landing the lying itself ends the window (pure)</summary>
        public static bool InWindow(float s, LeapSettings n) => s >= n.airS - n.earlyS;

        /// <summary>The speed he has after the roll, m/s (pure)</summary>
        public static float SpeedAfter(float leaptWith, float walk, LeapSettings n) => Mathf.Max(walk, leaptWith * n.keepShare);

        /// <summary>A press that waits is tried every frame till it is too old</summary>
        public void LeapTick(Vector3 held, Vector3 looks)
        {
            if (Time.time - askT > leap.askS) return;
            if (Now != Act.None || !w || w.Swimming || OnWall || Held || !w.Grounded || Time.time < KnockedUntil) return;
            askT = -9f;
            Leap(held != Vector3.zero ? held : leap.noKeyBack > 0.5f ? -looks : looks);
        }

        void Leap(Vector3 d)
        {
            d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return;
            LastBinding = "Space";
            if (!Pay(leap.stamina)) { Refuse(); return; }
            leapFromV = w.FlatVelocity.magnitude;
            dir = d.normalized;
            from = transform.position;
            want = leap.farM * SnowShare;
            LastDiveWant = want;
            LastDiveM = 0f;
            tried = rollAsked = false;
            landT = -1f;
            Begin(Act.Dive);
            w.Carry(Vector3.zero);
            Leaping = true;
            Dives++;
            Leaps++;
            Say("effort_breath", from + Vector3.up * 1.5f, 0.9f, UnityEngine.Random.Range(0.95f, 1.05f));
        }

        float SnowShare => Mathf.Clamp(body ? body.SnowHold : w.SpeedFactor, settings.diveSnowMin, 1f);
        float WalkMs => (body && body.Spec != null ? body.Spec.walkSpeed : w.Settings.walkSpeed) * SnowShare;

        void Part(Act a) { Now = a; t0 = Time.time; }

        void Slide(float ms)
        {
            var p = transform.position;
            if (cc && cc.enabled) cc.Move((dir * ms + Vector3.down * 3f) * Time.deltaTime);
            p = transform.position - p;
            p.y = 0f;
            LastDiveM += p.magnitude;
        }

        void LeapStep()
        {
            float s = PartS, fly = want / Mathf.Max(0.05f, leap.airS);
            switch (Now)
            {
                case Act.Dive:
                    if (landT < 0f && s >= leap.airS && (w.Grounded || s >= leap.airS + FallMostS)) landT = Time.time;
                    Slide(landT < 0f ? fly : fly * 0.5f);
                    if (landT < 0f) return;
                    if (rollAsked)
                    {
                        LeapRolls++;
                        Part(Act.Roll);
                        Say("dive_snow", transform.position, 0.55f, 1.15f);
                        Puff(transform.position + dir * 0.4f, 8);
                    }
                    else if (Time.time - landT >= leap.lateS) { Part(Act.Prone); rustled = false; Land(); }
                    return;
                case Act.Roll:
                    float after = SpeedAfter(leapFromV, WalkMs, leap);
                    Slide(Mathf.Lerp(Mathf.Max(fly * 0.8f, after), after, s / Mathf.Max(0.05f, leap.rollS)));
                    if (s < leap.rollS) return;
                    End();
                    w.Carry(dir * after);
                    return;
                case Act.Prone:
                    if (s < LieLeastS || HeldDir() == Vector3.zero) return;
                    LastProneS = s;
                    Part(Act.Rise);
                    Say("getup_snow_rustle", transform.position + Vector3.up * 0.4f, 0.7f, UnityEngine.Random.Range(0.95f, 1.05f));
                    return;
                case Act.Rise:
                    if (s < leap.upS) return;
                    End();
                    w.Carry(HeldDir() * (WalkMs * UpGoShare));
                    return;
            }
            // out of breath: his stumble is the old one
            Leaping = false;
        }
    }
}
