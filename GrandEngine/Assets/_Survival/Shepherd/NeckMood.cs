using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>What its lamp's neck shows. Watch: it just keeps its eye on its player</summary>
    public enum LampMood { Watch, Searching, Curious, Angry }

    /// <summary>What a mood asks of the neck: where to look (the feet of it, in the world), how fast, how it holds itself. Everything 0 = a plain watch</summary>
    public struct NeckPose
    {
        public bool On; public Vector3 To; /// <summary>A mood, not the plain watch</summary>
        public bool Mood; /// <summary>Degrees a second; 0 = shepherd.lamp_turn_deg_s</summary>
        public float DegS; /// <summary>m the head comes nearer to what it looks at (minus: draws back), m aside, m higher</summary>
        public float Reach, Aside, Higher; /// <summary>m over the feet of what it looks at; 0 = as high as it always is</summary>
        public float Low; /// <summary>It rears: as high as the neck goes, as long as he still has it on his screen</summary>
        public bool Rear; /// <summary>Degrees the head leans to its right; degrees it trembles; degrees it looks beside them (right, up)</summary>
        public float Tilt, Tremble; public Vector2 Beside;
    }

    // THE MOOD OF THE SHEPHERD, TOLD BY ITS NECK ALONE (the director 2 Jan: "the movement should state character or the shepherd emotion.. curious ? Searching ? Angry (been attacked). The head can do that. But dont need to be fast. Can be slow").
    //   SEARCHING  nobody seen, or just lost: slow from spot to spot; at each it stops and stares.   CURIOUS  it has just found a player, or a place shots came from: the neck cranes, the head tilts one way, then the other.
    //   ANGRY      hurt by a player it knows, or hurt enough to go and look: the neck rears, then comes low and forward at them and stares.
    // One at a time. A stronger one takes over at once; back down only after shepherd.lamp_mood_hold_s. World state of one Shepherd, of facts and its own clock alone: every machine gets the same. It changes nothing in the fight.
    public sealed class NeckMood
    {
        readonly ShepherdNumbers n; readonly int seed, id; public NeckMood(ShepherdNumbers numbers, int worldSeed, int squad) { n = numbers; seed = worldSeed; id = squad; }
        public LampMood Kind { get; private set; } = LampMood.Searching; /// <summary>Seconds it has been shown: they count only while the neck is up</summary>
        public float S { get; private set; } /// <summary>The player it is about, -1 = none; and where they are, or were</summary>
        public int Who { get; private set; } = -1; public Vector3 At { get; private set; } /// <summary>How often it changed; how often it went to another spot (a check's)</summary>
        public int Changes { get; private set; } public int Spots { get; private set; } public bool Stares { get; private set; }
        float hitLeft, calmT = 999f, whoT, lostT = 999f, newLeft, spotT, spotS, goS, yaw; bool saw;

        /// <summary>It was hurt by this player. known: it knows of them, or it is looking for who shoots (a little harm from somebody it does not see gives them not away). broke: a part came off. One outburst lasts shepherd.lamp_angry_s, rounds do not make it longer; the next one comes shepherd.lamp_angry_again_s after it, or when a part breaks: in between it watches, also under fire</summary>
        public void Hurt(int player, Vector3 from, bool known, bool broke = false)
        {
            if (!known || n.lampAngryS <= 0f) return; if (hitLeft > 0f) { if (player != Who && whoT >= n.lampHoldS) { Who = player; whoT = 0f; At = from; } return; } if (calmT < n.lampAngryAgainS && !broke) return; Who = player; whoT = 0f; At = from; hitLeft = n.lampAngryS;
        }
        /// <summary>The moods are off (shepherd.lamp_moods 0)</summary>
        public void Off() { Kind = LampMood.Watch; Who = -1; S = hitLeft = newLeft = 0f; calmT = 999f; saw = false; lostT = 999f; Stares = false; }
        /// <summary>One step. shown: its neck is up. works: lamp and machine live. on: the player its lamp would be on, -1 = nobody, at. look: it turns to a place where shots came from, there. lost: where it last saw anybody. knows: where a player is, if it knows of them</summary>
        public void Step(float dt, bool shown, bool works, int on, Vector3 at, bool look, Vector3 there, Vector3 self, Vector3 front, Vector3 lost, System.Func<int, Vector3?> knows)
        {
            whoT += dt; bool sees = on >= 0; if (sees && !saw && lostT >= n.lampCuriousAgainS) newLeft = n.lampCuriousS; lostT = sees ? 0f : lostT + dt; saw = sees; if (hitLeft > 0f) { hitLeft = Mathf.Max(0f, hitLeft - (shown ? dt : 0f)); calmT = 0f; } else calmT += dt; if (!works) { hitLeft = newLeft = 0f; }
            bool spotted = sees && newLeft > 0f; var want = hitLeft > 0f ? LampMood.Angry : spotted || (look && !sees) ? LampMood.Curious : sees || (Kind != LampMood.Searching && lostT < n.lampMoodHoldS) ? LampMood.Watch : LampMood.Searching; // out of sight for a moment: it keeps its eye where he was
            if (want != Kind && (Rank(want) > Rank(Kind) || S >= n.lampMoodHoldS || !shown)) { if (Kind == LampMood.Curious) newLeft = want == LampMood.Watch ? 0f : newLeft; if (want == LampMood.Angry) newLeft = 0f; Kind = want; S = 0f; Changes++; if (want == LampMood.Searching) First(self, front, lost); }
            if (shown) { S += dt; if (Kind == LampMood.Curious) newLeft = Mathf.Max(0f, newLeft - dt); }
            switch (Kind)
            {
                case LampMood.Angry: { var p = knows(Who); if (p.HasValue) At = p.Value; break; }
                case LampMood.Curious: if (sees) { Who = on; At = at; } else if (look) { Who = -1; At = there; } break;
                case LampMood.Watch: if (sees) { Who = on; At = at; } break;
                default: Who = -1; if (shown) Spot(dt, self, front); At = self + Flat.Turned(front, yaw) * spotM; break;
            }
        }
        static int Rank(LampMood m) => m == LampMood.Angry ? 3 : m == LampMood.Curious ? 2 : m == LampMood.Watch ? 1 : 0;
        float spotM = 12f;
        // the first spot is where it lost them, if that was just now
        void First(Vector3 self, Vector3 front, Vector3 lost) { float d = Flat.Dist(self, lost); if (lostT < 20f && d > 1f) { yaw = Mathf.Clamp(Mathf.DeltaAngle(Flat.Yaw(front), Flat.Yaw(Flat.Dir(self, lost))), -150f, 150f); spotM = Mathf.Clamp(d, 5f, 20f); goS = 0.6f; } else goS = 0f; spotT = 0f; spotS = goS + n.lampSearchHoldS; }
        // on to the next: to the other side, near or far; it stares at each, longer or shorter. From the seed, its id and the number of the spot
        void Spot(float dt, Vector3 self, Vector3 front)
        {
            spotT += dt; Stares = spotT >= goS; if (spotT < spotS) return; Spots++; float was = yaw; float a = Roll.Share(seed, id, Spots, 401), b = Roll.Share(seed, id, Spots, 402), c = Roll.Share(seed, id, Spots, 403), side = Spots % 3 == 2 ? Mathf.Sign(was) : -Mathf.Sign(was); // mostly over to the other side, now and then a little further on
            yaw = side * Mathf.Lerp(0.25f, 1f, a) * n.lampSearchWideDeg; if (Mathf.Abs(yaw - was) < 15f) yaw = was > 0f ? was - 25f : was + 25f; spotM = Mathf.Lerp(12f, 30f, b) /* far off: over him, not at his feet */; spotT = 0f; goS = Mathf.Abs(yaw - was) / Mathf.Max(5f, n.lampSearchDegS) + n.lampEaseS * 2f; spotS = goS + n.lampSearchHoldS * Mathf.Lerp(0.6f, 1.4f, c);
        }

        /// <summary>What the neck does for it now</summary>
        public NeckPose Pose(float clock)
        {
            var p = new NeckPose { On = true, To = At, Mood = Kind != LampMood.Watch };
            switch (Kind)
            {
                case LampMood.Searching: p.DegS = n.lampSearchDegS; p.Reach = n.lampSearchReachM * (Stares ? 1f : 0f); p.Higher = n.lampSearchHighM; p.Tilt = Stares ? n.lampSearchTiltDeg * (Spots % 2 == 0 ? 1f : -1f) : 0f; break;
                case LampMood.Curious:
                {
                    float a = 0.6f, b = a + Mathf.Max(0.3f, n.lampCuriousTiltS), c = b + Mathf.Max(0.3f, n.lampCuriousTiltS); p.DegS = n.lampCuriousDegS; p.Reach = n.lampCuriousReachM; p.Higher = -0.4f * n.lampCuriousReachM; float way = S < a ? 0f : S < b ? 1f : S < c ? -0.8f : Roll.Share(seed, id, (int)((S - c) / Mathf.Max(0.3f, n.lampCuriousTiltS)), 411) * 1.4f - 0.7f; if (S >= c) { p.Reach += 0.6f; p.Higher -= 0.8f; } p.Tilt = way * n.lampCuriousTiltDeg; p.Aside = way * 0.35f; // one way, then the other, then nearer and lower
                    int k = (int)(S / 0.9f); p.Beside = new Vector2(Roll.Share(seed, id, k, 412) * 2f - 1f, Roll.Share(seed, id, k, 413) - 0.5f) * n.lampCuriousNudgeDeg; break; // small slow corrections
                }
                case LampMood.Angry:
                    p.DegS = n.lampAngryDegS; if (S < n.lampAngryRearS) { p.Rear = true; p.Reach = -n.lampAngryBackM; } else { p.Reach = n.lampAngryReachM; p.Low = n.lampAngryLowM; float t = Mathf.Repeat(S - n.lampAngryRearS - 0.5f, 1.7f); if (S > n.lampAngryRearS + 0.5f && t < 0.45f) p.Tremble = n.lampAngryTrembleDeg * Mathf.Sin(Mathf.PI * t / 0.45f); } break;
            }
            return p;
        }
    }

    // A JOINT WITH A MOTOR: it gets up to speed, runs, and brakes in time for its place
    public static class NeckMotor
    {
        /// <summary>One step towards to. speed: degrees a second along its way now (at a right angle to now). most: its top speed. ease: seconds to get up to it</summary>
        public static void Turn(ref Vector3 now, ref Vector3 speed, Vector3 to, float most, float ease, float dt)
        {
            float acc = most / Mathf.Max(0.02f, ease); for (float left = dt; left > 1e-5f;)
            {
                float h = Mathf.Min(left, 0.02f), off = Vector3.Angle(now, to); left -= h; var side = to - now * Vector3.Dot(now, to); if (side.sqrMagnitude < 1e-8f) side = off > 90f ? new Vector3(-now.z, 0f, now.x) + Vector3.up * 1e-3f : Vector3.zero; side = side.sqrMagnitude > 1e-12f ? side.normalized : Vector3.zero;
                speed = Vector3.MoveTowards(speed, side * Mathf.Min(most, Mathf.Min(Mathf.Sqrt(1.6f * acc * off), off * 10f)), acc * h); float v = speed.magnitude; if (v < 1e-4f) continue;
                var way = speed / v; float r = v * h * Mathf.Deg2Rad; now = (now * Mathf.Cos(r) + way * Mathf.Sin(r)).normalized; speed -= now * Vector3.Dot(speed, now);
            }
        }
        public static float Turn(float now, ref float speed, float to, float most, float ease, float dt) { float acc = most / Mathf.Max(0.02f, ease); for (float left = dt; left > 1e-5f;) { float h = Mathf.Min(left, 0.02f), off = to - now; left -= h; speed = Mathf.MoveTowards(speed, Mathf.Sign(off) * Mathf.Min(most, Mathf.Min(Mathf.Sqrt(1.6f * acc * Mathf.Abs(off)), Mathf.Abs(off) * 10f)), acc * h); now += speed * h; } return now; }
    }
}
