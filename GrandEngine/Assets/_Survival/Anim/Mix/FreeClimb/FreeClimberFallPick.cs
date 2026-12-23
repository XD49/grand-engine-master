using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B26 (the director, 12-23: "The falling / tumbling animation is a bit too funny, can we have other choices?"): the fall's other clips.
    // Three choices in FreeClimbSettings (wallFall, slopeTumble, getUp), switchable live. The one set as he comes off is the one he falls with
    public sealed partial class FreeClimber
    {
        const int AirB = 3, AirC = 4, LandC = 5, SlideC = 6, UpB = 7, UpQuick = 8, UpBack = 9, UpKnees = 10, LieN = 11;
        // the same order as the numbers above; 'fc air c' three times: he falls, lands and gets up in it, each blended into the next
        static readonly string[] LieNames =
        {
            "fc tumble roll", "fc fall flat", "fc get up face", "fc air b", "fc air c", "fc air c", "fc slide back", "fc get up b", "fc get up c", "fc get up back", "fc air c"
        };
        // fall C hangs upright in the air for this much of its clip, s, his hips this far over his feet, m
        const float AirCTo = 3.2f, AirCHips = 0.9f;
        // its landing: his feet meet the ground at the first, he is on his hands and knees at the second, s
        const float LandCFrom = 4.35f, LandCTo = 5.2f, LandCSpeed = 1.2f;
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
        public string DownPick => $"air {"ABC"[airPick]}, slope {"AB"[slidePick]}, up {(rise.Secs > 0f ? LieNames[rise.Clip] : "-")}";

        void Pick()
        {
            airPick = Mathf.Clamp(S.wallFall, 0, 2);
            slidePick = Mathf.Clamp(S.slopeTumble, 0, 1);
        }
        int AirClip => airPick == 0 ? FlatC : airPick == 1 ? AirB : AirC;
        int LandClip => airPick == 2 ? LandC : FlatC;
        int SlopeClip => slidePick == 1 ? SlideC : RollC;
        int ClipOf(Lie l) => l == Lie.Air ? AirClip : l == Lie.Land ? LandClip : l == Lie.GetUp ? rise.Clip : SlopeClip;

        Rise RiseFrom(Lie l)
        {
            // each has the keys back within 2 s of the ground or the stop (the gate's rule)
            // from his hands and knees and from his back only one clip begins as he lies
            if (l == Lie.Land && airPick == 2) return new Rise { Clip = UpKnees, From = 6.5f, To = 8.5f, Turn = -8f, Secs = 1.25f };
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
        }
        float airCT, slideT;

        // fall C goes on over the ground as he pitches forward: the walker goes with the clip's hips
        void LandCWalk(float from, float to)
        {
            var c = lieClip[LandC];
            var a = c.At(0, from / c.length);
            var b = c.At(0, to / c.length);
            var step = MixClimber.Flat(Quaternion.LookRotation(lieAcross, lieN) * new Vector3(b.x - a.x, 0f, b.z - a.z));
            if (step.sqrMagnitude > 1e-8f) Player.Controller.Move(step);
            lieWas = Player.transform.position;
        }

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
                case LandC:
                case SlideC:
                    return new Vector3(at.x, 0f, at.z);
            }
            // the walker follows a get-up's hips himself
            if (i != rise.Clip) return new Vector3(at.x, 0f, at.z);
            var a0 = c.At(0, rise.From / c.length);
            var e = c.At(0, rise.To / c.length);
            var way = Vector3.Lerp(a0, e, Mathf.SmoothStep(0f, 1f, upU));
            return new Vector3(way.x, rise.Floats, way.z);
        }
    }
}
