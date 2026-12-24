using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-6 (director 12-23: "the camera tries to rotate ... which turns the S I am holding into another direction, and I move down the wall"): the view is the player's alone on a climb, and a held key keeps its meaning.
    // 1. The keys down when he takes hold go on the way they took him over the ground (into the face = up, away from it = down), whatever the view does, till all are let go.
    // 2. After that W is up and S is down, always; A and D go to the left and right of the picture, chosen as they are pressed.
    // On a slope he still goes where he looks, as when he walks (TurnKeys)
    public sealed partial class FreeClimber
    {
        // quarter turns from the key to the way on the face, for the keys he took hold with
        int keyTurn;
        bool keyKept, keyNew, slopeWas;
        // B32: a key is held that began on a wall. Just under an edge the eased angle of a 65 deg face dips to 61: for a moment it was a slope, where W goes where he looks, and W held turned into down
        bool keyWall;
        // which way D goes along the face while a side key is down: 1 = the face's right, -1 = its left (he looks away from it)
        float keySide;
        // the view this far off the face before left and right change places, deg
        const float KeySideDeg = 100f;

        void KeepKeys(ref Vector2 m)
        {
            if (m == Vector2.zero || keyNew) keyWall = false;
            bool slope = OnSlope && !keyWall, came = keyNew || slopeWas;
            if (m != Vector2.zero && !slope) keyWall = true;
            keyNew = false;
            slopeWas = slope;
            if (m == Vector2.zero)
            {
                keyKept = false;
                keySide = 0f;
                return;
            }
            if (slope && !keyKept) return;
            if (came && !slope && !keyKept)
            {
                keyKept = true;
                keyTurn = TakeTurn(m, Mathf.DeltaAngle(yaw, Player.Yaw));
            }
            if (m.x == 0f) keySide = 0f;
            else if (keySide == 0f) keySide = Cam && Mathf.Abs(Mathf.DeltaAngle(Cam.Yaw, yaw)) > KeySideDeg ? -1f : 1f;
            if (keyKept && keyTurn != 0) m = Quarter(m, keyTurn);
            else m.x *= keySide;
        }

        /// <summary>Quarter turns (clockwise, 0 to 3) from the held key to the way on the face that he went over the ground: within 60 deg of the face it is straight up it, within 60 deg of away from it straight down (pure; tested by the gate)</summary>
        public static int TakeTurn(Vector2 key, float viewOffFace)
        {
            float k = Mathf.Atan2(key.x, key.y) * Mathf.Rad2Deg, a = Mathf.DeltaAngle(0f, viewOffFace + k), off = Mathf.Abs(a);
            float to = off <= 60f ? 0f : off >= 120f ? 180f : 90f * Mathf.Sign(a);
            // of the four turns the one nearest to it; a slanting key (W and D) keeps its slant
            int best = 0;
            float least = 999f;
            for (int i = 0; i < 4; i++)
            {
                float d = Mathf.Abs(Mathf.DeltaAngle(k + 90f * i, to)) + 0.01f * Mathf.Abs(Mathf.DeltaAngle(90f * i, viewOffFace));
                if (d >= least) continue;
                least = d;
                best = i;
            }
            return best;
        }

        // B36: where the held key will take him over the ground. As he is let go the walker still has the yaw of his body; from the next frame it has the view's.
        // Read from his body, a key held on looked like a new one when he had looked away, and he took hold again at once
        Vector3 HeldByView()
        {
            if (!Cam) return Held();
            float was = Player.Yaw;
            Player.Yaw = Cam.Yaw;
            var d = Held();
            Player.Yaw = was;
            return d;
        }

        static Vector2 Quarter(Vector2 m, int turns)
        {
            for (int i = 0; i < turns; i++) m = new Vector2(m.y, -m.x);
            return m;
        }
    }
}
