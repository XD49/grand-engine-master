using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Hold;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // PLAY-FIX-17 (3), switch hold.q_lets_go (Hold/HoldLetsGo.cs): what Q does while it is on. Wood only falls and rolls: nothing here
    // puts a piece anywhere. Where it comes to lie, the fire takes it or not by its own rules, which are not touched
    public sealed partial class WoodFireRig
    {
        // times a let-go piece was handed on still moving, from the hold's bodies to those of the lying wood
        public int RollsOn { get; private set; }

        bool LetOneGo(WoodPiece p)
        {
            Hold.LetRoll();
            Off(p);
            Debug.Log(Hold.LastSay);
            Say($"let the {p.Name} go");
            NextUp();
            return true;
        }

        // Q held: the whole armful at once, from where the arms hold it. At a fire all of it flies to the crosshair, else it falls
        int LetAllGo()
        {
            int n = Hands.Count;
            if (n == 0) return 0;
            var v = one.Valley.Player.FlatVelocity;
            var first = TwinOf(Live ?? Hands[n - 1]);
            if (first != null && FireNearAim() != null) v = Hold.ArcTo(first, AimPoint);
            foreach (var p in Hands)
            {
                var t = TwinOf(p);
                if (t == null) continue;
                Pose(t, p);
                Hold.LetFall(t, v);
                airborne[p] = SceneS;
            }
            Hands.Clear();
            Live = null;
            Say($"let the armful go ({n})");
            return n;
        }

        // a dragged trunk: it lies on from where it was dragged to, at his walking speed
        bool LetTrunkGo()
        {
            var p = Dragged;
            Dragged = null;
            p.Carried = false;
            PlacedAt[p.Id] = SceneS;
            CaughtAfter.Remove(p.Id);
            if (p.AnyHot) CaughtAfter[p.Id] = 0f;
            bodies?.PutMoving(p, one.Valley.Player.FlatVelocity, Vector3.zero);
            Say($"let the {p.Name} go");
            return true;
        }

        // some part of it has come down on the snow or the bare ground (not on wood or a floor above it). Taken over there and then, it rolls
        // up a melted hollow's edge; kept on the hold's floor, which lies under the snow, it came up through the edge in one frame (20 cm)
        bool OnTheLand(WoodPiece p, HoldPiece t)
        {
            if (t.Body.linearVelocity.y > 0.2f) return false;
            float r = VisR(p);
            for (int k = 0; k <= 4; k++)
            {
                var q = Vector3.Lerp(t.A, t.B, k / 4f);
                if (q.y - r - SnowTop(q.x, q.z) < 0.02f) return true;
            }
            return false;
        }

        // the hold's colliders are the firm ground: a piece that meets the loose snow goes on as lying wood does, on the snow's top,
        // with the speed it has. So does one that still moves after AirMaxS
        void TakeOver(WoodPiece p, HoldPiece t, out Vector3 v, out Vector3 spin)
        {
            v = t.Body.linearVelocity;
            spin = t.Body.angularVelocity;
            p.A = t.A;
            p.B = t.B;
            t.Freeze();
            RollsOn++;
        }

        // the count of pieces put on a fire (the play log reads it): one that came down touching hot wood
        void CountFed(WoodPiece p)
        {
            if (HotGap(p) > W.Set.contactGapM) return;
            Fed++;
            FedAt = (p.A + p.B) * 0.5f;
        }
    }
}
