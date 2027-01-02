using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Items
{
    // TIER-0 dead wood everywhere (director's play 12-17, Lead): twigs, sticks and branches lie about the land in general, so a short walk
    // always finds some, and many more lie under trees. A bare ring round the fire (the camp's own lay is the start's).
    // Any ground host: the caller gives the fire rig (whose fire model the pieces join), a height function and the trees; the land is cut
    // into cells of cellM, and a cell's wood is made real (fire-model pieces, placed as the fire rig places wood) the first time the player
    // comes within realM of it. Seeded by the seed and the cell, so a restart with the same seed lays the same wood. No refill (Deadfall
    // refills under its own trees). Pieces taken stay taken; a new fire model (a restart) starts the cells again.
    //   var sc = new WoodScatter(settings, fireRig, (x, z) => ground.SurfaceHeight(x, z), seed) { Bare = camp };
    //   sc.Under.Add((tree.At, 0f)); ... each frame: sc.Tick(player.position);
    [System.Serializable]
    public sealed class WoodScatterSettings
    {
        [Tooltip("Pieces per 100 m2 on open ground")] public float openPer100 = 5f;
        [Tooltip("Pieces per 100 m2 under a tree (within underM of its trunk), on top of the open ground's")] public float underPer100 = 30f;
        [Tooltip("Under a tree: within this of the trunk, m")] public float underM = 3f;
        [Tooltip("The mix: twig, stick, branch (shares, any scale)")] public Vector3 mix = new Vector3(0.45f, 0.35f, 0.2f);
        [Tooltip("Nothing within this of the fire, m")] public float bareM = 4f;
        [Tooltip("A cell's wood is made real when the player comes within this of it, m")] public float realM = 35f;
        [Tooltip("Cell size, m")] public float cellM = 10f;
        [Tooltip("Dead wood's water share")] public float wet = 0.12f;
        [Tooltip("Off: no scatter")] public bool on = true;
    }

    public sealed class WoodScatter
    {
        public readonly WoodScatterSettings S; readonly WoodFireRig rig; readonly System.Func<float, float, float> height; readonly int seed;
        public Vector3 Bare; public bool HasBare = true;
        public readonly List<(Vector3 at, float r)> Under = new List<(Vector3, float)>(); // trees (r: trunk radius, m)
        public int Made { get; private set; }
        public readonly List<WoodPiece> Pieces = new List<WoodPiece>(); // what it laid (the gate; taken or burnt ones stay listed)
        public int Cells => done.Count;
        readonly HashSet<long> done = new HashSet<long>(); WoodFire builtFor;
        static readonly string[] Kinds = { "twig", "stick", "stick" }; // WOOD-4: no branches

        public WoodScatter(WoodScatterSettings s, WoodFireRig rig, System.Func<float, float, float> height, int seed) { S = s ?? new WoodScatterSettings(); this.rig = rig; this.height = height; this.seed = seed; }

        public void Tick(Vector3 player)
        {
            if (!S.on || rig == null || rig.W == null) return;
            if (rig.W != builtFor) { builtFor = rig.W; done.Clear(); Made = 0; Pieces.Clear(); }
            float c = Mathf.Max(2f, S.cellM); int r = Mathf.CeilToInt(S.realM / c) + 1;
            int cx0 = Mathf.FloorToInt(player.x / c), cz0 = Mathf.FloorToInt(player.z / c);
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                {
                    int cx = cx0 + dx, cz = cz0 + dz; long key = ((long)cx << 32) ^ (uint)cz; if (done.Contains(key)) continue;
                    // the cell's nearest point to the player
                    float nx = Mathf.Clamp(player.x, cx * c, cx * c + c), nz = Mathf.Clamp(player.z, cz * c, cz * c + c);
                    if ((nx - player.x) * (nx - player.x) + (nz - player.z) * (nz - player.z) > S.realM * S.realM) continue;
                    done.Add(key); Cell(cx, cz, c);
                }
        }

        void Cell(int cx, int cz, float c)
        {
            var rng = new System.Random(unchecked(seed * 92821 + cx * 73856093 ^ cz * 19349663));
            float R() => (float)rng.NextDouble();
            // open ground: a Poisson-ish count (the mean, rounded by chance)
            float mean = S.openPer100 * c * c / 100f; int n = Mathf.FloorToInt(mean); if (R() < mean - n) n++;
            for (int i = 0; i < n; i++) Lay(new Vector3(cx * c + R() * c, 0f, cz * c + R() * c), rng);
            // under the trees whose trunk is in this cell
            foreach (var t in Under)
            {
                if (Mathf.FloorToInt(t.at.x / c) != cx || Mathf.FloorToInt(t.at.z / c) != cz) continue;
                float m = S.underPer100 * Mathf.PI * S.underM * S.underM / 100f; int k = Mathf.FloorToInt(m); if (R() < m - k) k++;
                for (int i = 0; i < k; i++)
                {
                    float a = R() * Mathf.PI * 2f, rr = Mathf.Max(t.r + 0.25f, S.underM * Mathf.Sqrt(R()));
                    Lay(t.at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * rr, rng);
                }
            }
        }

        void Lay(Vector3 at, System.Random rng)
        {
            if (HasBare && (new Vector2(at.x - Bare.x, at.z - Bare.z)).sqrMagnitude < S.bareM * S.bareM) return;
            float sum = Mathf.Max(1e-4f, S.mix.x + S.mix.y + S.mix.z), u = (float)rng.NextDouble() * sum;
            string kind = u < S.mix.x ? Kinds[0] : u < S.mix.x + S.mix.y ? Kinds[1] : Kinds[2];
            float len = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) len = kd.len;
            len *= 0.8f + 0.4f * (float)rng.NextDouble(); if (kind == "stick") len = OneStick.LenOr(len); // WOOD-SPLIT-1: one standard stick
            var dir = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward;
            at.y = height != null ? height(at.x, at.z) : at.y;
            var p = rig.W.Make(kind, S.wet, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, dir);
            // never under the snow: the middle on the surface at least (as Deadfall)
            if (height != null) { var m = (p.A + p.B) * 0.5f; float top = height(m.x, m.z) + p.R; if (m.y < top) { var lift = Vector3.up * (top - m.y); p.A += lift; p.B += lift; p.Layout(); } }
            Made++; Pieces.Add(p);
        }
    }
}
