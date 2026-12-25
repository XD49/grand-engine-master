using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-1e: the legs' last word before the picture. The clips were made for an upright wall with a square edge: on leaning faces, crests and ridges, in the top-out, the landing and the first moment of the hold, knees and toes went into the rock.
    // A toe in the rock is brought to the nearest surface; a knee in it goes round to the outside, the foot staying where it is, as a climber opens his hip. Both eased
    public sealed partial class FreeClimber
    {
        readonly Vector3[] toeFix = new Vector3[2]; readonly float[] kneeA = new float[2]; float legsT = 9f; const float LegSlack = 0.02f;
        static readonly float[] kneeTry = { 0f, 12f, 24f, 36f, 48f, 60f, 75f };
        // how deep a point is in the rock (0: it is outside), and the shortest way out: off the face, or up over the edge
        float InRock(Vector3 q, out Vector3 way)
        {
            way = N; float far = 1.2f; if (!LedgeFind.Ray(Q, q + N * far, -N, far, out var h)) { far = 0.5f; if (!LedgeFind.Ray(Q, q + N * far, -N, far, out h)) return 0f; } float d = far - h.distance;
            if (LedgeFind.Down(Q, q + Vector3.up * 1.2f, 1.2f, out var top, out _, out _) && top.y - q.y < d) { d = top.y - q.y; way = Vector3.up; } return Mathf.Max(0f, d);
        }
        // where he was last on a face; off it and this far away, m, that face says nothing of what his toes are in
        Vector3 legsAt;
        const float LegsNear = 0.8f;
        // off the face no toe is this deep in it, m: what the look meets is another thing
        const float LegsMost = 0.45f;
        // the tests only: the rule as it was before 25 Dec
        public static bool LegsOld;
        void LegsOut(float dt)
        {
            bool off = Now == Mode.Off && !topping && !taking;
            if (!off) legsAt = hips.position;
            // the director, 25 Dec: "The leg keep shooting up when climb." He let go, went to another thing and jumped at it inside 6 s:
            // the old face's way out was asked of the new thing, and a leg stood straight out at his hip for a second and a half
            bool gone = !LegsOld && off && MixClimber.Flat(hips.position - legsAt).magnitude > LegsNear;
            // B16: more than 6 s after a hold the face he was on (N) is not where he is: the walker's own climbs, jumps and falls are left as they are
            // (on a top tilted 20 degrees away this pushed a toe 38 cm into the block as the mantle ended)
            // B18: down on the ground his knees are on it by the clips' own making (a knee was turned 75 cm out of it in a frame of the roll)
            if (lieK > 0f || (Now == Mode.Off && !topping && !taking && seamT > 6f))
            {
                legsT = 9f;
                toeFix[0] = toeFix[1] = Vector3.zero;
                kneeA[0] = kneeA[1] = 0f;
                return;
            }
            bool near = Now != Mode.Off || topping || Mix.Climbing || Mix.ClimbExiting || !Player.Grounded; legsT = gone ? Mathf.Max(1.01f, legsT + dt) : near ? 0f : legsT + dt; if (!Able || taking || (Mix.Climbing && Now == Mode.Off && seamT > 6f) || (legsT > 1f && toeFix[0] == Vector3.zero && toeFix[1] == Vector3.zero && kneeA[0] == 0f && kneeA[1] == 0f)) return;
            for (int i = 0; i < 2; i++)
            {
                var l = limb[i + 2]; var keep = l.C.rotation; float d = InRock(l.Tip.position, out var way); if (off && !LegsOld && d > LegsMost) d = 0f; var want = legsT <= 1f && d > LegSlack ? way * (d - LegSlack * 0.5f) : Vector3.zero;
                toeFix[i] += Vector3.ClampMagnitude((want - toeFix[i]) * (1f - Mathf.Exp(-dt / (want.sqrMagnitude > toeFix[i].sqrMagnitude ? 0.02f : 0.07f))), 5f * dt); if (toeFix[i].sqrMagnitude < 1e-7f) toeFix[i] = Vector3.zero; else { MixBody.TwoBone(l.A, l.B, l.C, l.C.position + toeFix[i]); l.C.rotation = keep; }
                // the knee: the smallest turn about the line from hip to ankle that brings it out
                var a = l.A.position; var ax = l.C.position - a; if (ax.sqrMagnitude < 1e-4f) continue; ax.Normalize(); var k = l.B.position - a; float best = 9f, to = 0f; float side = kneeA[i] != 0f ? Mathf.Sign(kneeA[i]) : i == 0 ? -1f : 1f;
                if (legsT <= 1f) foreach (float t in kneeTry) { foreach (float sg in new[] { side, -side }) { float x = InRock(a + Quaternion.AngleAxis(t * sg, ax) * k, out _); if (x < best - 0.01f) { best = x; to = t * sg; } if (t == 0f || best <= LegSlack) break; } if (best <= LegSlack) break; }
                kneeA[i] = Mathf.MoveTowards(kneeA[i], to, 600f * dt); if (kneeA[i] == 0f) continue; l.A.rotation = Quaternion.AngleAxis(kneeA[i], ax) * l.A.rotation; l.C.rotation = keep;
            }
        }
    }
}
