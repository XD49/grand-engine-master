using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1: "count must scale to thousands". A pile far from him is data: out of the fire rig's list, without bodies,
    // drawn from slots that are written once. A pile goes and comes back whole, so nothing in it loses what it rests on.
    // Only a few pieces are looked at in a frame, and only the squares of the map round him are asked for what to bring back.
    public sealed partial class LoopHaul
    {
        const float SquareM = 16f;
        const int LooksAFrame = 40;
        const float WakeShare = 0.7f;
        const float FireM = 6f;
        const int BiggestPile = 400;
        sealed class Pile
        {
            public readonly List<WoodPiece> Pieces = new List<WoodPiece>();
            public readonly List<(int at, int n)> Slots = new List<(int, int)>();
            public Bounds Box;
        }
        readonly HashSet<Pile> piles = new HashSet<Pile>();
        readonly Dictionary<Vector2Int, List<Pile>> squares = new Dictionary<Vector2Int, List<Pile>>();
        readonly List<Pile> waking = new List<Pile>();
        readonly List<WoodPiece> pile = new List<WoodPiece>();
        readonly HashSet<WoodPiece> inPile = new HashSet<WoodPiece>();
        readonly List<Vector3> hot = new List<Vector3>();
        int lookAt;
        float wakeT;
        float hotT;
        /// <summary>Pieces that are data now</summary>
        public int Parked { get; private set; }
        public int PilesParked { get; private set; }
        public int PilesWoken { get; private set; }

        static Vector2Int Square(Vector3 at) => new Vector2Int(Mathf.FloorToInt(at.x / SquareM), Mathf.FloorToInt(at.z / SquareM));
        void Park()
        {
            if (Rules.parkM <= 0f || !rig.CanDrawData)
            {
                if (Parked > 0) WakeAll();
                return;
            }
            var me = one.Valley.Player.transform.position;
            Wake(me);
            var all = rig.W.Pieces;
            if (all.Count == 0) return;
            if (Time.time >= hotT)
            {
                hotT = Time.time + 1f;
                hot.Clear();
                foreach (var p in all) if (p.AnyHot) hot.Add(p.Mid);
            }
            int n = Mathf.Min(LooksAFrame, all.Count);
            for (int i = 0; i < n; i++)
            {
                if (++lookAt >= all.Count) lookAt = 0;
                if (!FarAndStill(all[lookAt], me)) continue;
                // one pile in a frame at the most
                Gather(all[lookAt], me);
                return;
            }
        }
        bool FarAndStill(WoodPiece p, Vector3 me)
        {
            if (p.Held || p.Carried || p.Fixed || p.Alone || p.AnyHot || p.AllAsh) return false;
            if (Flat(p.Mid - me).magnitude - p.Len * 0.5f < Rules.parkM) return false;
            var b = rig.Bodies?.Of(p);
            if (b == null || !b.Frozen) return false;
            foreach (var h in hot) if ((h - p.Mid).sqrMagnitude < FireM * FireM) return false;
            return true;
        }
        // everything that touches the piece, and everything that touches that; one piece of it near, warm or moving and it stays
        void Gather(WoodPiece first, Vector3 me)
        {
            pile.Clear();
            inPile.Clear();
            pile.Add(first);
            inPile.Add(first);
            for (int i = 0; i < pile.Count; i++)
            {
                var a = pile[i];
                foreach (var p in rig.W.Pieces)
                {
                    float apart = (a.Len + p.Len) * 0.5f + 0.3f;
                    if ((p.Mid - a.Mid).sqrMagnitude > apart * apart || inPile.Contains(p)) continue;
                    if (!FarAndStill(p, me)) return;
                    pile.Add(p);
                    inPile.Add(p);
                    if (pile.Count > BiggestPile) return;
                }
            }
            var made = new Pile { Box = new Bounds(first.Mid, Vector3.zero) };
            foreach (var p in pile)
            {
                made.Pieces.Add(p);
                made.Box.Encapsulate(p.A);
                made.Box.Encapsulate(p.B);
            }
            rig.W.Pieces.RemoveAll(inPile.Contains);
            piles.Add(made);
            var lo = Square(made.Box.min);
            var hi = Square(made.Box.max);
            for (int x = lo.x; x <= hi.x; x++)
                for (int z = lo.y; z <= hi.y; z++)
                {
                    var k = new Vector2Int(x, z);
                    if (!squares.TryGetValue(k, out var l)) squares[k] = l = new List<Pile>();
                    l.Add(made);
                }
            Draw(made);
            Parked += made.Pieces.Count;
            PilesParked++;
        }
        void Draw(Pile q)
        {
            q.Slots.Clear();
            foreach (var p in q.Pieces)
            {
                int at = rig.TakeSlots(p);
                q.Slots.Add((at, rig.SlotsOf(p)));
                rig.DrawPiece(at, p, Matrix4x4.identity);
            }
            rig.DrawNow();
        }
        void RedrawParked()
        {
            if (!rig.CanDrawData) return;
            foreach (var q in piles) Draw(q);
        }
        void Wake(Vector3 me)
        {
            if (Time.time < wakeT || piles.Count == 0) return;
            wakeT = Time.time + 0.25f;
            float near = Rules.parkM * WakeShare;
            var lo = Square(me - new Vector3(near, 0f, near));
            var hi = Square(me + new Vector3(near, 0f, near));
            waking.Clear();
            for (int x = lo.x; x <= hi.x; x++)
                for (int z = lo.y; z <= hi.y; z++)
                {
                    if (!squares.TryGetValue(new Vector2Int(x, z), out var l)) continue;
                    foreach (var q in l)
                    {
                        var on = q.Box.ClosestPoint(new Vector3(me.x, q.Box.center.y, me.z));
                        if (Flat(on - me).magnitude < near && !waking.Contains(q)) waking.Add(q);
                    }
                }
            foreach (var q in waking) Back(q);
        }
        void Back(Pile q)
        {
            piles.Remove(q);
            var lo = Square(q.Box.min);
            var hi = Square(q.Box.max);
            for (int x = lo.x; x <= hi.x; x++)
                for (int z = lo.y; z <= hi.y; z++)
                    if (squares.TryGetValue(new Vector2Int(x, z), out var l)) l.Remove(q);
            if (rig.DrawKey == drawnBy) foreach (var (at, n) in q.Slots) rig.GiveSlots(at, n);
            foreach (var p in q.Pieces)
            {
                rig.W.Moved(p);
                rig.W.Pieces.Add(p);
            }
            Parked -= q.Pieces.Count;
            PilesWoken++;
        }
        /// <summary>The piles that reach within r of a place are pieces again (crafting asks for what lies there)</summary>
        public void WakeNear(Vector3 at, float r)
        {
            if (piles.Count == 0) return;
            waking.Clear();
            foreach (var q in piles)
            {
                var on = q.Box.ClosestPoint(new Vector3(at.x, q.Box.center.y, at.z));
                if (Flat(on - at).sqrMagnitude <= r * r) waking.Add(q);
            }
            foreach (var q in waking) Back(q);
        }
        void WakeAll()
        {
            if (rig && rig.W != null) foreach (var q in new List<Pile>(piles)) Back(q);
            piles.Clear();
            squares.Clear();
            Parked = 0;
        }
        /// <summary>How many parked pieces of a kind lie within m of a place (who counts a pile must count these too)</summary>
        public int ParkedNear(Vector3 at, string kind, float m)
        {
            int n = 0;
            if (!squares.TryGetValue(Square(at), out var l)) return 0;
            foreach (var q in l)
                foreach (var p in q.Pieces)
                    if (p.Kind == kind && (p.Mid - at).sqrMagnitude < m * m) n++;
            return n;
        }
    }
}
