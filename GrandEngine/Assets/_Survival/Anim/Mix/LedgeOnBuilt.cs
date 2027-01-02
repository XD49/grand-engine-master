using GE.Survival.Core;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.AnimMix.LedgeOnBuiltSheetRows))]

namespace GE.Survival.AnimMix
{
    // The director, joint-17 (3 Jan 2027): "I cant ledge climb on the wall i built.. 1 high. or two high".
    // The switch climb.ledge_on_built, OFF by default. Off: a top must go on 0.40 m past its edge, and 0.5 m for the place he stands.
    // A built wall is 0.375 m thick, a post 0.5 m and a column 0.3 m, so each was refused.
    // On: the top of a standing built piece may be as thin as leastM. He ends on the middle of that top, standing.
    // The heights, the reach and the clear room over the top stay as they are. Rocks, wrecks and land stay as they are.
    public static class LedgeOnBuilt
    {
        public static bool On;
        // the thinnest top he can stand on, m
        // a column is 0.30
        const float LeastM = 0.24f;
        // a top at least this deep needs nothing of this: the old rule takes it, m
        const float DeepM = 0.6f;
        const float StepM = 0.02f;
        // a top goes on while the surface is no more than this lower, m
        const float SameM = 0.2f;

        // the mantle's clip sets his front foot this far past the edge, m (measured: 0.62)
        const float ClipToeM = 0.62f;
        // standing, his front toe is this far past the middle of him, m
        const float ToeM = 0.2f;
        // the seconds of the clip over which he is carried back: the front foot is in the air
        public const float BackFromS = 2.5f, BackToS = 2.9f;

        /// <summary>How far the mantle is carried back so the front foot comes down on a thin top, m</summary>
        public static float Back(LedgeFind.Ledge l)
        {
            var d = l.Stand - l.Crest;
            d.y = 0f;
            return Mathf.Max(0f, ClipToeM - ToeM - d.magnitude);
        }

        /// <summary>Is this collider a built floor? The builder's side fills it</summary>
        public static System.Func<Collider, bool> Floor;

        static bool Built(Collider c)
        {
            if (c && Floor != null && Floor(c))
                return true;
            var b = c ? c.GetComponentInParent<IBreakCell>() : null;
            return b != null && b.Blocking;
        }

        /// <summary>The floor's edge between the rays. Seen: what the old rays found. Half: what rays half a step higher found.
        /// A built floor is 8 cm thick and the rays stand 12 cm apart, so at some heights none met it</summary>
        public static LedgeFind.Ledge Between(LedgeFind.Query q, LedgeFind.Ledge seen, LedgeFind.Ledge half)
        {
            if (!half.Ok)
                return seen;
            if (seen.Ok && Vector3.Dot(seen.Crest - half.Crest, half.Into) < 0.05f)
                return seen;
            var over = half.Crest + half.Into * 0.04f + Vector3.up * 0.35f;
            return LedgeFind.Ray(q, over, Vector3.down, 0.35f + SameM, out var h) && Built(h.collider) ? half : seen;
        }

        // how far the top goes on from a point along a way, m
        static float Along(LedgeFind.Query q, Vector3 from, Vector3 way, float most)
        {
            float d = 0f;
            while (d < most)
            {
                var x = from + way * (d + StepM) + Vector3.up * 0.35f;
                if (!LedgeFind.Ray(q, x, Vector3.down, 0.35f + SameM, out var h) || h.normal.y < 0.7f)
                    break;
                d += StepM;
            }
            return d;
        }

        /// <summary>A thin top of a standing built piece: true, with the middle of it in Stand. False: the old rule decides</summary>
        public static bool Thin(LedgeFind.Query q, ref LedgeFind.Ledge l)
        {
            if (!On)
                return false;
            var edge = l.Crest + l.Into * 0.04f;
            if (!LedgeFind.Ray(q, edge + Vector3.up * 0.35f, Vector3.down, 0.35f + SameM, out var h) || !Built(h.collider))
                return false;
            edge.y = h.point.y;
            float back = Along(q, edge, -l.Into, 0.1f);
            float deep = Along(q, edge, l.Into, DeepM);
            if (deep + back >= DeepM || deep + back < LeastM)
                return false;
            var mid = edge + l.Into * ((deep - back) * 0.5f);
            // a column is as narrow to the sides: its middle that way too
            var side = Vector3.Cross(Vector3.up, l.Into);
            float right = Along(q, mid, side, 0.4f);
            float left = Along(q, mid, -side, 0.4f);
            if (right + left < LeastM)
                return false;
            if (right + left < DeepM)
                mid += side * ((right - left) * 0.5f);
            l.Stand = mid;
            l.Thin = true;
            return true;
        }
    }

    static class LedgeOnBuiltSheetRows
    {
        static void Rows() => SwStatic("climb.ledge_on_built", () => LedgeOnBuilt.On, v => LedgeOnBuilt.On = v);
    }
}
