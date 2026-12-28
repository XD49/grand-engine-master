using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT-1 deadfall (director 12-13): twigs, sticks and branches lying under each dead tree. Each tree has a stock (= its cap at
    // the start); the stock is made real (wood pieces in the fire model) only when the player comes within realM. A tree refills
    // perDay pieces a game day, and more in a wind over windFromMs; a refill lands downwind under the crown, only where the player
    // is over landAwayM away and not looking. A felled tree keeps what lies under it and stops refilling. Seeded by the scene seed
    // and the tree's index, so R (same seed) lays the same wood.
    public sealed class Deadfall
    {
        public sealed class Tree
        {
            public WoodAxe.Standing Stand; public Vector3 At; public float Radius; public Vector3Int Cap; public int Index; public bool Snag;
            public int Stock; public bool Real, Felled; public float Acc; public System.Random Rng;
            public readonly List<WoodPiece> Lying = new List<WoodPiece>();
            public int CapAll => Cap.x + Cap.y + Cap.z;
        }
        public readonly List<Tree> Trees = new List<Tree>();
        public int Made, Refilled, Waiting;
        readonly DeadfallSettings s; readonly WoodFireRig rig; readonly int seed; readonly GE.Survival.Core.GroundData g;
        static readonly string[] Kinds = { "twig", "stick", "stick" }; // WOOD-4: no branches

        public Deadfall(DeadfallSettings settings, WoodFireRig rig, GE.Survival.Core.GroundData ground, int seed) { s = settings; this.rig = rig; g = ground; this.seed = seed; }

        public Tree Add(WoodAxe.Standing stand, bool snag)
        {
            var t = new Tree { Stand = stand, At = stand.At, Snag = snag, Index = Trees.Count, Radius = snag ? s.snagRadius : s.standRadius, Cap = snag ? s.snagPieces : s.standPieces };
            t.Stock = t.CapAll; t.Rng = new System.Random(seed * 7919 + t.Index * 104729 + 13); Trees.Add(t); return t;
        }

        // gameDt: clock seconds; minuteS: clock seconds in a game minute; dayS: a full cycle; windMs and windToward (xz, unit) at the stand
        public void Tick(float gameDt, float dayS, float windMs, Vector2 windToward, Vector3 player, Camera cam)
        {
            Waiting = 0; var there = rig.W.Set.quickLookup ? rig.W.PieceSet() : null; // LAG-1 C: a tree only asks after wood it laid before this tick
            foreach (var t in Trees)
            {
                t.Lying.RemoveAll(p => p.Held || !(there != null ? there.Contains(p) : rig.W.Pieces.Contains(p)) || Flat(p.Mid - t.At).magnitude > t.Radius + 1f);
                if (!t.Felled && t.Stand != null && t.Stand.Go == null) t.Felled = true;
                bool near = Flat(t.At - player).magnitude <= s.realM;
                if (!t.Real && near) { t.Real = true; for (int n = 0; n < t.Stock; n++) Lay(t, KindFor(t, n), false); t.Stock = 0; }
                if (t.Felled) continue;
                // refill: perDay a cycle, and 1 a game minute x (wind - windFromMs) / windPerMs in a strong wind
                float perS = s.perDay / Mathf.Max(1f, dayS) + Mathf.Max(0f, windMs - s.windFromMs) / Mathf.Max(0.1f, s.windPerMs) / 60f;
                int have = t.Real ? t.Lying.Count : t.Stock;
                if (have >= t.CapAll) { t.Acc = 0f; continue; }
                t.Acc += perS * gameDt;
                if (t.Acc < 1f) continue;
                if (!t.Real) { t.Stock++; t.Acc -= 1f; Refilled++; continue; }
                // made real: it lands only out of view and far enough off
                var at = t.At + new Vector3(windToward.x, 0f, windToward.y) * t.Radius * 0.5f;
                if (Flat(at - player).magnitude < s.landAwayM || Seen(cam, at)) { Waiting++; continue; }
                Lay(t, KindFor(t, t.Rng.Next(t.CapAll)), true, windToward); t.Acc -= 1f; Refilled++;
            }
        }

        string KindFor(Tree t, int n) => n < t.Cap.x ? Kinds[0] : n < t.Cap.x + t.Cap.y ? Kinds[1] : Kinds[2];

        void Lay(Tree t, string kind, bool downwind, Vector2 windToward = default)
        {
            var r = t.Rng;
            float ang = (float)r.NextDouble() * Mathf.PI * 2f, rr = t.Radius * Mathf.Sqrt((float)r.NextDouble());
            rr = Mathf.Max(rr, t.Stand != null ? t.Stand.ButtCm * 0.006f * GE.Survival.Core.SizeLook.Wood + 0.15f : 0.3f);
            var at = t.At + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * rr;
            if (downwind) at += new Vector3(windToward.x, 0f, windToward.y) * t.Radius * 0.4f;
            if (g != null) at.y = g.SurfaceHeight(at.x, at.z);
            float yaw = (float)r.NextDouble() * 360f; var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float len = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) len = kd.len;
            var p = rig.W.Make(kind, s.wet, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, dir);
            // never spawned under the snow (Lead 12-13): the piece's middle sits on the snow surface at least (poke-out dropped)
            if (g != null) { var m = (p.A + p.B) * 0.5f; float top = g.SurfaceHeight(m.x, m.z) + p.R; if (m.y < top) { var lift = Vector3.up * (top - m.y); p.A += lift; p.B += lift; p.Layout(); } }
            t.Lying.Add(p); Made++;
        }

        static bool Seen(Camera cam, Vector3 at)
        {
            if (!cam) return false;
            var v = cam.WorldToViewportPoint(at + Vector3.up * 0.3f);
            return v.z > 0f && v.x > -0.1f && v.x < 1.1f && v.y > -0.1f && v.y < 1.1f;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
