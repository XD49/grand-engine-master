using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-CLIMB-1: one question, asked with rays of anything solid (a grid piece, the wreck, a rock): can this side be climbed from here to its top?
    // No, if it is open at the foot, or if anything on the way stands LipM or more further out than the deepest part of the face below it (an overhang, a lip).
    public static class SwarmFace
    {
        static readonly RaycastHit[] hits = new RaycastHit[16];
        // what a machine can hold on to: solid, not a body (his, another machine's, the charger's), not a loose thing, not the land itself (its heights are the map's)
        public static bool Solid(Collider c) => c && !c.isTrigger && !(c is CharacterController) && !(c is TerrainCollider) && !c.attachedRigidbody && !c.GetComponentInParent<SwarmRig.Proxy>() && !c.GetComponentInParent<SwarmBreaker>() && !c.GetComponentInParent<GroundChunks>() && !c.GetComponentInParent<Walker>();
        // the nearest solid along the ray, or -1
        public static float Ray(Vector3 from, Vector3 dir, float len)
        {
            int n = Physics.RaycastNonAlloc(from, dir, hits, len, ~0, QueryTriggerInteraction.Ignore); float best = -1f;
            for (int i = 0; i < n; i++) if ((best < 0f || hits[i].distance < best) && Solid(hits[i].collider)) best = hits[i].distance;
            return best;
        }
        public const float EveryM = 0.5f;
        // foot: on the ground outside the face; inward: level, at the face; lenM: how far in to look; topY: the height to reach. faceM: how far in the deepest part of the face is
        public static bool Climbable(Vector3 foot, Vector3 inward, float lenM, float topY, float lipM, out float faceM)
        {
            faceM = -1f; float h = topY - foot.y; if (h <= 0.1f) return false; int n = Mathf.Max(1, Mathf.CeilToInt(h / EveryM));
            for (int i = 0; i <= n; i++)
            {
                float y = Mathf.Min(0.2f + i * EveryM, h - 0.06f), d = Ray(foot + Vector3.up * y, inward, lenM);
                if (d < 0f) { if (i == 0) return false; continue; } // open at the foot: nothing to hold on to. Higher up: a window or a gap, climbed past
                if (faceM >= 0f && faceM - d >= lipM) return false; faceM = Mathf.Max(faceM, d);
            }
            // a thin plate between two of the heights, or on the top: straight up, one lip's width out from the face
            var up = foot + inward * (faceM - lipM + 0.02f) + Vector3.up * 0.2f; return Ray(up, Vector3.up, h + 0.4f) < 0f;
        }
    }
}
