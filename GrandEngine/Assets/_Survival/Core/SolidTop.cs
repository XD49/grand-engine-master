using UnityEngine;

namespace GE.Survival.Core
{
    /// <summary>JOINT-16 (the Lead 1 Jan): the one rule for "the top of what is solid at this spot": the highest surface he could stand on
    /// (a floor, a stone block, the hull's floor, a rock) between fromY and the snow, more than 2 cm over the snow. A thing set down there
    /// rests on it; with none, on the snow as before. Loose bodies (a non-kinematic rigidbody), triggers, and what lies under the skipped
    /// roots (the thing itself, the player) are not surfaces. Used by a dropped bundle and the storage box's settling; the crash's finds take it too.</summary>
    public static class SolidTop
    {
        public const float OverSnowM = 0.02f, FlatUp = 0.6f;
        static readonly RaycastHit[] hits = new RaycastHit[24];
        public static bool Find(Vector3 at, float fromY, float snowY, out float top, Transform skipA = null, Transform skipB = null, System.Predicate<Collider> skip = null)
        {
            top = snowY; if (fromY <= snowY + OverSnowM) return false;
            int n = Physics.RaycastNonAlloc(new Vector3(at.x, fromY, at.z), Vector3.down, hits, fromY - snowY, ~0, QueryTriggerInteraction.Ignore);
            bool any = false;
            for (int i = 0; i < n; i++)
            {
                var h = hits[i]; var c = h.collider; if (!c) continue;
                if (skipA && c.transform.IsChildOf(skipA) || skipB && c.transform.IsChildOf(skipB)) continue;
                if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) continue;
                if (skip != null && skip(c)) continue; // FOUNDATION-1 (wood): the asker's own kind of thing is no surface for it
                if (h.normal.y < FlatUp || h.point.y <= snowY + OverSnowM) continue;
                if (!any || h.point.y > top) { top = h.point.y; any = true; }
            }
            return any;
        }
    }
}
