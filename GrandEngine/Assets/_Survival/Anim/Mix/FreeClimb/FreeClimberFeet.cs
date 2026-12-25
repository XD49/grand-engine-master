using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B25 (the director, 12-23: from the ledge into the climb-down pose the legs push out too much). The turn on the edge is a clip recorded over open air:
    // his legs swing out behind him, toes up to 1.4 m from the face. Here a foot that is past the edge stays near the face and under his hips, the knee bent.
    // What is asked for follows the clip's own foot, so it comes and goes with it
    public sealed partial class FreeClimber
    {
        // a foot may be this far from the face as it goes over the edge, and this far once it is FeetUnder below it, m
        const float FeetOver = 0.3f, FeetNear = 0.11f, FeetUnder = 0.35f;
        // a foot stays at least this far under his hips, m: nearer, and the knee has no room between him and the face and goes far out to the side
        const float FeetDrop = 0.66f;
        // the clip changes as he takes the face: a foot follows at most this fast, m/s, a knee turns at most this fast, deg/s
        const float FeetMost = 3f, KneeMost = 420f;
        // after he has taken the face the hold's own feet are left alone from the first to the second of these, s
        const float FeetFree = 0.7f, FeetFreeBy = 1.1f;
        // the height of the ground he turned on
        float tTop;
        readonly Vector3[] feetAt = new Vector3[2];
        readonly Vector3[] kneeTo = new Vector3[2];
        readonly bool[] feetGo = new bool[2];

        /// <summary>The gate's before-stills only: false leaves the clip's own legs</summary>
        public static bool FeetHold = true;

        // B27 (the director's film, 12-23): with the gear on, the body's own climb down from a lower block (its turn on the edge is the same clip) has the same legs:
        // the same is asked of them there, till the feet come this near the ground, m (from the first to the second they go back to the clip's, at most this fast, m/s)
        const float FeetFloor = 0.9f, FeetFloorBy = 0.3f, FeetLand = 5f;
        // the feet are on their way back to the clip's: that is finished even when the climb is over
        const float FeetHome = 0.02f;
        // and it is over after this, s. It was asked for in the world: a foot of a man who runs or jumps is never within FeetHome of where it was,
        // so the old places pulled his legs back behind him for as long as he moved (a knee 80 cm in a frame at the next jump)
        const float FeetHomeS = 0.4f;
        float homeT;
        Vector3 homeHips;
        /// <summary>The tests only: the rule as it was before 26 Dec</summary>
        public static bool HomeOld;
        /// <summary>For the tests: how long the feet have been on their way home, s (0: they are not)</summary>
        public float FeetHomeFor => theirHome && !theirDown ? homeT : 0f;
        bool theirDown;
        bool theirHome;
        float theirEase;
        float theirFloor;

        // is the body on its own way down off an edge? Where the face is, is read once as it begins
        bool TheirDown()
        {
            bool now = FeetHold && Gear && Now == Mode.Off && !taking && Mix.Climbing && Mix.ClimbNow != null && Climber;
            now = now && (Mix.ClimbNow.name == "climb drop to freehang" || Mix.ClimbNow.name == "climb braced drop turned");
            if (now && !theirDown)
            {
                var d = Climber.LastDrop;
                if (d.Verdict == "nothing" || d.FaceNormal == Vector3.zero) return false;
                tP = d.FacePoint;
                tN = d.FaceNormal;
                tTop = d.Edge.y;
                theirFloor = d.Edge.y - d.Height;
                theirEase = 1f;
            }
            theirDown = now;
            if (now)
            {
                homeT = 0f;
                homeHips = hips.position;
                return true;
            }
            theirHome = theirHome && FeetHold && Now == Mode.Off && !taking;
            if (theirHome) theirEase = 0f;
            homeT = theirHome ? homeT + Time.deltaTime : 0f;
            if (!HomeOld && homeT > FeetHomeS) theirHome = false;
            return theirHome;
        }

        void FeetIn(float dt)
        {
            bool theirs = TheirDown();
            bool on = theirs || (FeetHold && (taking || (full && Now == Mode.On && inT < FeetFreeBy)));
            if (!on)
            {
                feetGo[0] = feetGo[1] = false;
                return;
            }
            float ease = taking || theirs ? 1f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FeetFree, FeetFreeBy, inT));
            if (theirs)
            {
                float over = Mathf.Min(limb[2].Tip.position.y, limb[3].Tip.position.y) - theirFloor;
                theirEase = Mathf.Min(theirEase, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FeetFloorBy, FeetFloor, over)));
                theirHome = false;
            }
            // on the way home the places go with his hips, and come home faster and faster
            bool homing = !HomeOld && theirs && homeT > 0f;
            float home = homing ? Mathf.Clamp01(homeT / FeetHomeS) : 0f;
            if (homing)
            {
                feetAt[0] += hips.position - homeHips;
                feetAt[1] += hips.position - homeHips;
                homeHips = hips.position;
            }
            var outw = MixClimber.Flat(tN).normalized;
            var side = Vector3.Cross(Vector3.up, outw);
            for (int i = 0; i < 2; i++)
            {
                var l = limb[i + 2];
                var toe = l.Tip.position;
                float far = Vector3.Dot(toe - tP, tN);
                // still over the top: the clip's own
                float past = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.15f, far));
                var to = toe;
                to.y = Mathf.Min(to.y, hips.position.y - FeetDrop);
                float most = Mathf.Lerp(FeetOver, FeetNear, Mathf.InverseLerp(0f, FeetUnder, tTop - to.y));
                float d = Vector3.Dot(to - tP, tN);
                if (d > most) to -= outw * ((d - most) / Mathf.Max(0.3f, Vector3.Dot(outw, tN)));
                // not across under him
                float a = Vector3.Dot(to - hips.position, side);
                to += side * (Mathf.Clamp(a, -0.3f, 0.3f) - a);
                to = Vector3.Lerp(toe, to, theirs ? past * theirEase : past);
                if (!feetGo[i])
                {
                    if (far <= 0f) continue;
                    feetGo[i] = true;
                    feetAt[i] = toe;
                    kneeTo[i] = Vector3.zero;
                }
                feetAt[i] = Vector3.MoveTowards(feetAt[i], Vector3.Lerp(feetAt[i], to, Mathf.Max(home * home, 1f - Mathf.Exp(-dt / 0.04f))), (theirs && theirEase < 1f ? FeetLand * (1f + 3f * home) : FeetMost) * dt);
                if (theirs && (feetAt[i] - toe).magnitude > FeetHome) theirHome = true;
                var goal = Vector3.Lerp(toe, feetAt[i], ease);
                float w = Mathf.SmoothStep(0f, 1f, (goal - toe).magnitude / 0.2f);
                for (int pass = 0; pass < 3; pass++)
                {
                    MixBody.TwoBone(l.A, l.B, l.C, l.C.position + goal - l.Tip.position);
                    KneeTo(l, i, outw, taking || theirs ? w : ease, pass == 0 ? KneeMost * (1f + 3f * home) * dt : 0f);
                }
            }
        }

        // the knee goes the way his hips face and a little out to its own side; where the rock is there, further out to the side
        void KneeTo(Limb l, int i, Vector3 outw, float w, float most)
        {
            var a = l.A.position;
            var ax = l.C.position - a;
            if (ax.sqrMagnitude < 1e-4f) return;
            ax.Normalize();
            var knee = Vector3.ProjectOnPlane(l.B.position - a, ax);
            if (knee.sqrMagnitude < 1e-5f) return;
            var across = (limb[3].A.position - limb[2].A.position).normalized;
            var face = Vector3.Cross(across, Vector3.up).normalized;
            var own = i == 0 ? -across : across;
            var foot = Vector3.Project(l.B.position - a, ax);
            for (float s = 0.35f; s < 3f; s *= 1.5f)
            {
                var want = Vector3.ProjectOnPlane(face + own * s, ax).normalized;
                var at = a + foot + want * knee.magnitude;
                if (Vector3.Dot(at - tP, tN) < 0.1f && s < 1.7f && at.y < tTop + 0.1f) continue;
                want = Quaternion.AngleAxis(Vector3.SignedAngle(knee, want, ax) * w, ax) * knee.normalized;
                if (kneeTo[i] == Vector3.zero) kneeTo[i] = knee.normalized;
                // in the rock: out of it faster
                var now = a + foot + Vector3.ProjectOnPlane(kneeTo[i], ax).normalized * knee.magnitude;
                if (now.y < tTop + 0.1f && Vector3.Dot(now - tP, tN) < 0.03f) most *= 3f;
                kneeTo[i] = Vector3.RotateTowards(kneeTo[i], want, most * Mathf.Deg2Rad, 0f);
                l.A.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(knee, Vector3.ProjectOnPlane(kneeTo[i], ax), ax), ax) * l.A.rotation;
                return;
            }
        }
    }
}
