using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    public sealed partial class FreeClimber
    {
        /// <summary>The last hold ended with him standing up (the top, the foot, a slope's end); false: he fell, let go or jumped</summary>
        public bool LeftStanding { get; private set; }
        public Transform HipsBone => hips;
    }

    // UI-NIGHT-1, 1A (the director, 12-23): his stamina on a hold is one thin upright line beside him, on a dark backing.
    // It comes when he takes hold and empties from the top. Under warnHardAt it is red and beats with his breath.
    // It goes 1 s after he stands, at once when he falls.
    // Our camera is behind him: the line stands to his right and below his hands, so it is off his hands and off the next hold.
    // Seen from the side it stands on the side away from the wall: his hands are on the other one.
    [DefaultExecutionOrder(400)]
    public sealed class FreeClimbLine : MonoBehaviour
    {
        public FreeClimber Climb;
        /// <summary>0: not there, 1: all there</summary>
        public float Shown { get; private set; }
        public bool Red { get; private set; }
        /// <summary>What is left, 0 to 1</summary>
        public float Share { get; private set; }
        /// <summary>His breath, 0 (out) to 1 (in), and how many a second: a breath cloud or a sound can hang on it later</summary>
        public float Breath { get; private set; }
        public float BreathHz { get; private set; }
        /// <summary>True while the line stands in for the old stamina reading</summary>
        public bool HidesOld => Shown > 0f && !Climb.S.lineOld;
        public int Drawn { get; private set; }
        /// <summary>Something else stands at the bottom of the screen, this high, pixels: the line stays over it</summary>
        public float BottomPx;

        const float InS = 0.12f, OutS = 0.15f, FollowS = 0.12f;
        // off the hold and on nothing for this long: he fell, whatever the hold's end said
        const float AirS = 0.25f;
        const float BreathSlowHz = 0.9f, BreathFastHz = 1.5f;
        static readonly Color white = new Color(0.86f, 0.88f, 0.9f), red = new Color(0.9f, 0.22f, 0.16f), dark = new Color(0.03f, 0.035f, 0.045f, 0.78f);

        Vector3 at, atV;
        float stoodT, airT, breathT;
        // on the other side of him than lineSide says; and how much of the line is there while it changes sides
        bool other;
        float sideW = 1f;
        const float OtherAt = 0.35f, BackAt = 0.15f, SwapS = 0.1f;
        public bool OtherSide => other;

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            var c = Climb;
            if (dt <= 0f) return;
            if (!c || !c.S || !c.Body || !c.HipsBone || !c.S.lineOn)
            {
                Shown = 0f;
                return;
            }
            var hips = c.HipsBone.position;
            if (c.OnWall)
            {
                if (Shown <= 0f)
                {
                    at = hips;
                    atV = Vector3.zero;
                    breathT = 0f;
                    sideW = 1f;
                    other = WallOnThatSide(OtherAt);
                }
                SideStep(dt);
                stoodT = airT = 0f;
                Shown = Mathf.MoveTowards(Shown, 1f, dt / InS);
            }
            else if (Shown > 0f) Leaving(c, dt);
            if (Shown <= 0f) return;
            at = Vector3.SmoothDamp(at, hips, ref atV, FollowS, 99f, dt);
            float left = c.Body.Stamina;
            Share = Mathf.Clamp01(left / Mathf.Max(1f, c.Body.Settings.stamina.max));
            Red = left < c.S.warnHardAt;
            BreathHz = Red ? Mathf.Lerp(BreathFastHz, BreathSlowHz, left / Mathf.Max(1f, c.S.warnHardAt)) : 0f;
            breathT = Red ? breathT + dt * BreathHz : 0f;
            Breath = 0.5f + 0.5f * Mathf.Cos(breathT * 2f * Mathf.PI);
        }

        // the wall is on the line's side of the picture, by more than this (0: he is seen from behind, 1: from the side)
        bool WallOnThatSide(float from)
        {
            if (!Climb.Cam) return false;
            var right = Climb.Cam.Cam.transform.right;
            return Vector3.Dot(right, -Climb.N) * Mathf.Sign(Climb.S.lineSide) > from;
        }

        // it goes on one side and comes on the other: it never passes over him
        void SideStep(float dt)
        {
            bool want = WallOnThatSide(other ? BackAt : OtherAt);
            if (want == other)
            {
                sideW = Mathf.MoveTowards(sideW, 1f, dt / SwapS);
                return;
            }
            sideW = Mathf.MoveTowards(sideW, 0f, dt / SwapS);
            if (sideW <= 0f) other = want;
        }

        void Leaving(FreeClimber c, float dt)
        {
            if (!c.LeftStanding || c.IsDown)
            {
                Shown = 0f;
                return;
            }
            // the way over the top and the blend to his feet still belong to the climb
            if (c.Climber.Mix.Climbing || c.Climber.Mix.ClimbExiting) return;
            airT = c.Climber.Player.Grounded ? 0f : airT + dt;
            if (airT > AirS)
            {
                Shown = 0f;
                return;
            }
            stoodT += dt;
            if (stoodT >= 1f - OutS) Shown = Mathf.MoveTowards(Shown, 0f, dt / OutS);
        }

        /// <summary>Where the line is on a picture w x h pixels, y from the top; false: nothing to draw</summary>
        public bool Place(Camera cam, float w, float h, out Rect back, out Rect fill, out Color ink, out Color backing)
        {
            back = fill = default;
            ink = backing = default;
            if (Shown <= 0f || !cam) return false;
            var s = Climb.S;
            var v = cam.WorldToViewportPoint(at);
            if (v.z < 0.2f) return false;
            // metres beside him, whichever way the camera looks at him
            float perM = h / (2f * v.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad));
            float k = h / 1080f;
            float thick = Mathf.Max(2f, Mathf.Round(s.lineThick * k));
            float tall = Mathf.Max(8f, Mathf.Round(s.lineLong * perM));
            float edge = Mathf.Max(1f, Mathf.Round(2f * k));
            float x = v.x * w + (other ? -s.lineSide : s.lineSide) * perM;
            float y = (1f - v.y) * h - s.lineUp * perM - tall * 0.5f;
            // kept in the picture
            float rim = 12f * k;
            x = Mathf.Round(Mathf.Clamp(x, rim, w - rim - thick));
            y = Mathf.Round(Mathf.Clamp(y, rim, Mathf.Max(rim, h - Mathf.Max(rim, BottomPx + 2f * edge) - tall)));
            back = new Rect(x - edge, y - edge, thick + 2f * edge, tall + 2f * edge);
            float full = Mathf.Round(tall * Share);
            // it empties from the top
            fill = new Rect(x, y + tall - full, thick, full);
            ink = Red ? red : white;
            ink.a = Shown * sideW * (Red ? Mathf.Lerp(0.45f, 1f, Breath) : 1f);
            backing = dark;
            backing.a *= Shown * sideW;
            return true;
        }

        void OnGUI()
        {
            if (GE.Survival.Core.OldHud.Off) return;
            if (Event.current.type != EventType.Repaint || !Climb || !Climb.Cam) return;
            if (!Place(Climb.Cam.Cam, Screen.width, Screen.height, out var back, out var fill, out var ink, out var backing)) return;
            // under the test panels
            GUI.depth = 10;
            var was = GUI.color;
            GUI.color = backing;
            GUI.DrawTexture(back, Texture2D.whiteTexture);
            GUI.color = ink;
            GUI.DrawTexture(fill, Texture2D.whiteTexture);
            GUI.color = was;
            Drawn++;
        }
    }
}
