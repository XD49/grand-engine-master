using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // Packed paths. The snow at a point is loose snow on top of packed snow; the packed part lives in the ground's edit layer
    // (CellEdit.Packed, S0-MOVE-2), so Core knows the firm support (GroundData.FirmAt) a sinking walker stands on; loose = snow - packed.
    // A pass presses passShare of the loose snow down; it becomes density x as thick (the surface drops, the snow is kept, as mass).
    // New snow falls as loose snow on top, so a path fades as it fills. Only the loose snow slows you.
    // Written to the ground's edit layer (ChangeSnow), so the chunks redraw the path and Dig/World saves would see it.
    public sealed class MovePack
    {
        public readonly GroundData Data;
        readonly HashSet<int> packed = new HashSet<int>(); // the points this test has packed (for Fall and the HUD)
        readonly Dictionary<long, float> lastPass = new Dictionary<long, float>(); // (mover, point) -> time of its last pass
        public int Points => packed.Count;
        public double PressedVolume; // m of loose snow x cell area pressed so far (for the HUD/report)

        public MovePack(GroundData data) { Data = data; }

        public float PackedAt(int i, int j) => Data.PackedAt(i, j);
        public float LooseAt(int i, int j) => Data.LooseAt(i, j);
        public float LooseDepth(float x, float z) => Data.LooseDepth(x, z);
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
            var e = Data.EditAt(i, j);
            e.Packed = PackedAt(i, j) + take * s.density; // the snow under the loose part, pressed to density x its thickness
            e.Snow -= take * (1f - s.density);            // the surface drops by what the pressing squeezed out
            Data.SetEdit(i, j, e); packed.Add(n);          // one edit, one redraw
            PressedVolume += take * Data.Cell * Data.Cell;
            return true;
        }

        // new snow on the packed paths (loose, on top). Elsewhere the test keeps its set depths.
        public void Fall(float metres)
        {
            if (metres <= 0f || packed.Count == 0) return;
            var keys = new List<int>(packed);
            foreach (var n in keys) Data.ChangeSnow(n % Data.Nx, n / Data.Nx, metres);
        }

        public void Clear() { packed.Clear(); lastPass.Clear(); PressedVolume = 0; }
    }
}
