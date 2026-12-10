using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // Packed paths. The snow at a point is loose snow on top of packed snow: Packed[n] is the packed part, m; loose = snow - packed.
    // A pass presses passShare of the loose snow down; it becomes density x as thick (the surface drops, the snow is kept, as mass).
    // New snow falls as loose snow on top, so a path fades as it fills. Only the loose snow slows you.
    // Written to the ground's edit layer (ChangeSnow), so the chunks redraw the path and Dig/World saves would see it.
    public sealed class MovePack
    {
        public readonly GroundData Data;
        readonly Dictionary<int, float> packed = new Dictionary<int, float>();
        readonly Dictionary<long, float> lastPass = new Dictionary<long, float>(); // (mover, point) -> time of its last pass
        public int Points => packed.Count;
        public double PressedVolume; // m of loose snow x cell area pressed so far (for the HUD/report)

        public MovePack(GroundData data) { Data = data; }

        public float PackedAt(int i, int j) => packed.TryGetValue(Data.Index(i, j), out var p) ? Mathf.Min(p, Data.SnowAt(i, j)) : 0f;
        public float LooseAt(int i, int j) => Mathf.Max(0f, Data.SnowAt(i, j) - PackedAt(i, j));

        public float LooseDepth(float x, float z)
        {
            float fx = Mathf.Clamp((x - Data.Origin.x) / Data.Cell, 0f, Data.Nx - 1.0001f), fz = Mathf.Clamp((z - Data.Origin.y) / Data.Cell, 0f, Data.Nz - 1.0001f);
            int i = (int)fx, j = (int)fz; float tx = fx - i, tz = fz - j;
            float a = Mathf.Lerp(LooseAt(i, j), LooseAt(i + 1, j), tx), b = Mathf.Lerp(LooseAt(i, j + 1), LooseAt(i + 1, j + 1), tx);
            return Mathf.Lerp(a, b, tz);
        }
        public float PackedDepth(float x, float z) { Data.Nearest(x, z, out int i, out int j); return PackedAt(i, j); }

        // one pass of mover `who` over the points within r of (x, z), at game time `now`. Returns the points pressed.
        public int Pass(PackRules s, int who, float x, float z, float r, float now)
        {
            int c = Mathf.CeilToInt(r / Data.Cell), pressed = 0;
            Data.Nearest(x, z, out int ci, out int cj);
            for (int j = cj - c; j <= cj + c; j++) for (int i = ci - c; i <= ci + c; i++)
            {
                if (!Data.InRange(i, j)) continue;
                float dx = Data.Origin.x + i * Data.Cell - x, dz = Data.Origin.y + j * Data.Cell - z;
                if (dx * dx + dz * dz > r * r) continue;
                int n = Data.Index(i, j); long key = ((long)who << 32) | (uint)n;
                if (lastPass.TryGetValue(key, out float t) && now - t < s.passGap) continue;
                lastPass[key] = now;
                if (PressPoint(s, i, j)) pressed++;
            }
            return pressed;
        }

        public bool PressPoint(PackRules s, int i, int j)
        {
            float loose = LooseAt(i, j); if (loose <= 0.002f) return false;
            float take = loose * s.passShare; int n = Data.Index(i, j);
            packed[n] = PackedAt(i, j) + take * s.density;
            PressedVolume += take * Data.Cell * Data.Cell;
            Data.ChangeSnow(i, j, -take * (1f - s.density));
            return true;
        }

        // new snow on the packed paths (loose, on top). Elsewhere the test keeps its set depths.
        public void Fall(float metres)
        {
            if (metres <= 0f || packed.Count == 0) return;
            var keys = new List<int>(packed.Keys);
            foreach (var n in keys) Data.ChangeSnow(n % Data.Nx, n / Data.Nx, metres);
        }

        public void Clear() { packed.Clear(); lastPass.Clear(); PressedVolume = 0; }
    }
}
