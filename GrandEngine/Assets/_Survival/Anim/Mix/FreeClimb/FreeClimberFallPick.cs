using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B26 (the director, 12-23: "The falling / tumbling animation is a bit too funny, can we have other choices?"): the fall's other clips.
    // Three choices in FreeClimbSettings (wallFall, slopeTumble, getUp), switchable live. The one set as he comes off is the one he falls with
    public sealed partial class FreeClimber
    {
        const int AirB = 3, AirC = 4, LandC = 5, SlideC = 6, UpB = 7, UpQuick = 8, UpBack = 9, UpKnees = 10;
        // 12-23, the last of the downloaded clips: D on his back, E lands and rolls out, and down a slope C on his seat
        const int AirD = 11, LandD = 12, AirE = 13, LandE = 14, UpRoll = 15, SitC = 16, LieN = 17;
        // the same order as the numbers above; 'fc air c' three times: he falls, lands and gets up in it, each blended into the next
        static readonly string[] LieNames =
        {
            "fc tumble roll", "fc fall flat", "fc get up face", "fc air b", "fc air c", "fc air c", "fc slide back", "fc get up b", "fc get up c", "fc get up back", "fc air c",
            "fc slide back", "fc slide back", "fc fall to roll", "fc fall to roll", "fc fall to roll", "fc sit down"
        };
        // fall C hangs upright in the air for this much of its clip, s, his hips this far over his feet, m
        const float AirCTo = 3.2f, AirCHips = 0.9f;
        // its landing: his feet meet the ground at the first, he is on his hands and knees at the second, s
        const float LandCFrom = 4.35f, LandCTo = 5.2f, LandCSpeed = 1.2f;
        // fall D: in the air he leans back between the first two; from the second he goes down on his back, there by the third, s; its hips at the second, m
        const float AirDFrom = 0.55f, LandDFrom = 0.75f, LandDTo = 1.6f, LandDSpeed = 1.8f, AirDHips = 0.47f;
        // fall E: his feet under him, rowing up to the first; he meets the ground at the second, is over his shoulder at the third, stands at the fourth
        const float AirETo = 0.3f, LandEFrom = 0.47f, LandETo = 1.2f, RollUpTo = 1.9f, AirEHips = 0.97f;
        // on his seat, leaning back on his hands, between these, s; there his head is this far round from straight up the slope, deg
        const float SitFrom = 1.0f, SitTo = 1.35f, SitTurn = 48f;
        // from his seat he turns onto his feet: the get-up's clip comes in over this time, s
        const float SitUpInS = 0.45f;
        // the slide: he lies still on his back between these, s
        const float SlideFrom = 1.9f, SlideTo = 2.5f;
        // he lies still this long where the slide ends before he gets up, s, and he goes from the hold onto his back in this time, s
        const float SlideRestS = 0.28f, SlideInS = 0.5f;

        // a get-up: its clip lies still till From and stands by To, s; he ends turned Turn from where the clip's frame points, deg;
        // it takes Secs; the clip floats this far over the ground, m
        struct Rise
        {
            public int Clip;
            public float From, To, Turn, Secs, Floats;
        }
        Rise rise;
        int airPick, slidePick;

        /// <summary>For the gate and the panel: what he falls with now</summary>
        public string DownPick => $"air {"ABCDE"[airPick]}, slope {"ABC"[slidePick]}, up {(rise.Secs > 0f ? LieNames[rise.Clip] : "-")}";

        void Pick()
        {
            airPick = Mathf.Clamp(S.wallFall, 0, 4);
            slidePick = Mathf.Clamp(S.slopeTumble, 0, 2);
        }
        /// <summary>Down a slope he slides, feet first, and does not roll</summary>
        bool Slides => slidePick > 0;
        // the way the clip's frame points down a slope: across it for the roll, down it for a slide
        Vector3 SlopeFrame(int pick, Vector3 down, Vector3 n)
        {
            if (pick == 0) return Vector3.Cross(down, n).normalized;
            return pick == 2 ? Quaternion.AngleAxis(SitTurn, n) * down : down;
        }
        // down the slope, whatever the clip's frame is
        Vector3 SlideWay => slidePick == 2 ? Quaternion.AngleAxis(-SitTurn, lieN) * lieAcross : lieAcross;
        // the way the clip's frame points off a wall: along it; on his back his feet stay to it; to roll out he goes away from it
        Vector3 AirFrame(int pick) => Quaternion.Euler(0f, yaw + (pick == 3 ? 0f : pick == 4 ? 180f : 90f), 0f) * Vector3.forward;
        int AirClip => airPick == 0 ? FlatC : airPick == 1 ? AirB : airPick == 2 ? AirC : airPick == 3 ? AirD : AirE;
        int LandClip => airPick == 2 ? LandC : airPick == 3 ? LandD : airPick == 4 ? LandE : FlatC;
        float LandFrom => airPick == 2 ? LandCFrom : airPick == 3 ? LandDFrom : LandEFrom;
        float LandTo => airPick == 2 ? LandCTo : airPick == 3 ? LandDTo : LandETo;
        float LandSpeed => airPick == 2 ? LandCSpeed : airPick == 3 ? LandDSpeed : 1f;
        int SlopeClip => slidePick == 1 ? SlideC : slidePick == 2 ? SitC : RollC;
        int ClipOf(Lie l) => l == Lie.Air ? AirClip : l == Lie.Land ? LandClip : l == Lie.GetUp ? rise.Clip : SlopeClip;

        Rise RiseFrom(Lie l)
        {
            // FIGHT-LEAP-1: a quick push-up, as long as the leap's own get-up
            if (leapLie) return new Rise { Clip = UpQuick, From = 0.45f, To = 1.7f, Turn = 29f, Secs = Mathf.Max(0.1f, Climber.Act.leap.upS), Floats = 0.16f };
            // each has the keys back within 2 s of the ground or the stop (the gate's rule)
            // from his hands and knees and from his back only one clip begins as he lies
            if (l == Lie.Land && airPick == 2) return new Rise { Clip = UpKnees, From = 6.5f, To = 8.5f, Turn = -8f, Secs = 1.25f };
            if (l == Lie.Land && airPick == 3) return new Rise { Clip = UpBack, From = 2.9f, To = 5.7f, Turn = 55f, Secs = 1.45f };
            if (l == Lie.Land && airPick == 4) return new Rise { Clip = UpRoll, From = LandETo, To = RollUpTo, Turn = 44f, Secs = RollUpTo - LandETo };
            // the same way up from the back, begun where it has him sitting
            if (l != Lie.Land && slidePick == 2) return new Rise { Clip = UpBack, From = 4.2f, To = 5.7f, Turn = 55f, Secs = 1.25f };
            if (l != Lie.Land && slidePick == 1) return new Rise { Clip = UpBack, From = 2.9f, To = 5.7f, Turn = 55f, Secs = 1.6f };
            if (S.getUp == 1) return new Rise { Clip = UpB, From = 4.6f, To = 8.2f, Turn = -3f, Secs = 1.45f };
            if (S.getUp == 2) return new Rise { Clip = UpQuick, From = 0.45f, To = 1.7f, Turn = 29f, Secs = 1.2f, Floats = 0.16f };
            return new Rise { Clip = UpC, From = UpFrom, To = UpTo, Turn = UpTurn, Secs = Mathf.Max(0.3f, S.getUpS) };
        }

        // the clips that only run on
        void PickTimes(float dt)
        {
            lieAt[AirB] = Mathf.Repeat(lieAt[AirB] + dt, lieClip[AirB].clip.length);
            airCT += dt;
            lieAt[AirC] = Mathf.PingPong(airCT, AirCTo);
            // the clip's own rocking by the speed he slides at
            slideT += dt * Mathf.Clamp(dragV / 3f, 0f, 1.5f);
            lieAt[SlideC] = SlideFrom + Mathf.PingPong(slideT, SlideTo - SlideFrom);
            lieAt[SitC] = SitFrom + Mathf.PingPong(slideT * 0.6f, SitTo - SitFrom);
            lieAt[AirD] = AirDFrom + Mathf.PingPong(airCT * 0.3f, LandDFrom - AirDFrom);
            lieAt[AirE] = Mathf.PingPong(airCT * 0.4f, AirETo);
        }
        float airCT, slideT;

        // the landings C, D and E go on over the ground: the walker goes with the clip's hips
        void LandWalk(float from, float to)
        {
            var c = lieClip[LandClip];
            var a = c.At(0, from / c.length);
            var b = c.At(0, to / c.length);
            var step = MixClimber.Flat(Quaternion.LookRotation(lieAcross, lieN) * new Vector3(b.x - a.x, 0f, b.z - a.z));
            if (step.sqrMagnitude > 1e-8f) Player.Controller.Move(step);
            lieWas = Player.transform.position;
        }

        // how far along its way a get-up is; out of the roll he goes on at the roll's speed
        float UpWay => rise.Clip == UpRoll ? upU : Mathf.SmoothStep(0f, 1f, upU);

        // where a clip has his hips over its own origin: taken out, the walker carries him
        Vector3 OffOf(int i)
        {
            var c = lieClip[i];
            var at = c.At(0, lieAt[i] / c.length);
            switch (i)
            {
                case RollC:
                    return new Vector3(at.x, 0f, 0f);
                case FlatC:
                    return new Vector3(at.x, (at.y - AirHips) * (lying == Lie.Air ? 1f : airLand ? 1f - Mathf.InverseLerp(0f, AirTo, lieAt[i]) : 0f), at.z);
                case AirB:
                    return new Vector3(at.x, at.y - AirHips, at.z);
                case AirC:
                    return new Vector3(at.x, at.y - AirCHips, at.z);
                case AirD:
                    return new Vector3(at.x, at.y - AirDHips, at.z);
                case AirE:
                    return new Vector3(at.x, at.y - AirEHips, at.z);
                case LandC:
                case LandD:
                case LandE:
                case SlideC:
                case SitC:
                    return new Vector3(at.x, 0f, at.z);
            }
            // the walker follows a get-up's hips himself
            if (i != rise.Clip) return new Vector3(at.x, 0f, at.z);
            var a0 = c.At(0, rise.From / c.length);
            var e = c.At(0, rise.To / c.length);
            var way = Vector3.Lerp(a0, e, UpWay);
            return new Vector3(way.x, rise.Floats, way.z);
        }
    }
}
