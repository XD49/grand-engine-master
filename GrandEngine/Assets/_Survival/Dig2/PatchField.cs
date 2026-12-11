using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    // PIT-1: the shovel's snow at 0.1 m (the dug patches, SnowPatches) as a field the dig rules work on. A write makes the
    // patch of its grid point and the patches round it (so the wall never meets the plain grid's slope inside the dig), changes
    // the fine snow, and sums the change per grid point; Commit() puts that sum on the grid point (the patch's mean), so the
    // one grid keeps all the snow and nothing is counted twice. The ground is never changed here (the shovel moves snow only).
    public sealed class PatchField : IDigField, IPackField
    {
        public readonly SnowPatches P;
        GroundData D => P.Data;
        struct Acc { public float Take; }
        readonly Dictionary<int, Acc> acc = new Dictionary<int, Acc>();
        public int Made { get; private set; } // patches made by this field's writes, all told
        public PatchField(SnowPatches patches) { P = patches; }

        int MaxF(bool x) => ((x ? D.Nx : D.Nz) - 1) * SnowPatches.Div;
        public float Spacing => P.Fine;
        public void Near(Vector2 c, float r, List<FieldPoint> into)
        {
            into.Clear(); var o = D.Origin; float s = P.Fine;
            int a0 = Mathf.Max(0, Mathf.FloorToInt((c.x - r - o.x) / s)), a1 = Mathf.Min(MaxF(true), Mathf.CeilToInt((c.x + r - o.x) / s));
            int b0 = Mathf.Max(0, Mathf.FloorToInt((c.y - r - o.y) / s)), b1 = Mathf.Min(MaxF(false), Mathf.CeilToInt((c.y + r - o.y) / s));
            for (int b = b0; b <= b1; b++) for (int a = a0; a <= a1; a++)
            {
                float x = o.x + a * s, z = o.y + b * s, dx = x - c.x, dz = z - c.y;
                if (dx * dx + dz * dz <= r * r) into.Add(new FieldPoint { Key = FieldKey.Of(a, b), X = x, Z = z });
            }
        }
        public bool Valid(long k) { int a = FieldKey.A(k), b = FieldKey.B(k); return a >= 0 && b >= 0 && a <= MaxF(true) && b <= MaxF(false); }
        public long Step(long k, int da, int db) => FieldKey.Of(FieldKey.A(k) + da, FieldKey.B(k) + db);
        public Vector2 Position(long k) => new Vector2(D.Origin.x + FieldKey.A(k) * P.Fine, D.Origin.y + FieldKey.B(k) * P.Fine);
        public float Ground(long k) => P.GroundF(FieldKey.A(k), FieldKey.B(k));
        public float BaseGround(long k) => Ground(k);
        public float Snow(long k) => P.SnowF(FieldKey.A(k), FieldKey.B(k));
        public GroundKind Kind(long k) { var p = Position(k); return D.Kind(p.x, p.y); }
        public void AddGround(long k, float d) { }
        public bool Edited(long k) => false;
        public float Packed(long k) => P.PackedF(FieldKey.A(k), FieldKey.B(k));
        public float Loose(long k) => Mathf.Max(0f, Snow(k) - Packed(k));
        public void AddSnow(long k, float d) => Write(k, d);
        public void ShiftSnow(long k, float dLoose, float dPacked) => Write(k, dLoose + dPacked);

        void Write(long k, float d)
        {
            if (d == 0f) return;
            int fi = FieldKey.A(k), fj = FieldKey.B(k), i = SnowPatches.Owner(fi), j = SnowPatches.Owner(fj);
            if (!D.InRange(i, j)) return;
            P.Holding = true;
            if (!P.Has(i, j))
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                    if (!P.Has(i + di, j + dj) && P.Ensure(i + di, j + dj)) Made++;
            if (!P.Has(i, j)) return; // water: the plain grid only
            float made = P.AddFine(fi, fj, d);
            int n = D.Index(i, j); acc.TryGetValue(n, out var a); a.Take += made / SnowPatches.Points; acc[n] = a;
        }

        // the grid points get the means of what was written (loose first, then packed, as any snow taken off the grid)
        public int Commit()
        {
            int n = acc.Count;
            foreach (var kv in acc)
            {
                int i = kv.Key % D.Nx, j = kv.Key / D.Nx; float t = kv.Value.Take;
                if (t > 0f) { D.AddSnow(i, j, t); continue; }
                float dl = Mathf.Max(t, -D.LooseAt(i, j)), dp = t - dl;
                D.ShiftSnow(i, j, dl, dp);
            }
            acc.Clear(); P.Holding = false;
            return n;
        }
    }
}
