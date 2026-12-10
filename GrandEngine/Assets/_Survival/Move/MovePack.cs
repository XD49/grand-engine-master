using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // Packed paths. The snow at a point is loose snow on top of packed snow; the packed part lives in the ground's edit layer
    // (CellEdit.Packed, S0-MOVE-2), so Core knows the firm support (GroundData.FirmAt) a sinking walker stands on; loose = snow - packed.
    // A pass presses passShare of the loose snow down; it becomes density x as thick (the surface drops, the snow is kept, as mass).
    // New snow falls as loose snow on top, so a path fades as it fills. Only the loose snow slows you.
    // Written to the ground's edit layer (IPointGround), so the chunks redraw the path and the world's save keeps it (S0-MOVE-3).
    public sealed class MovePack
    {
        public readonly IPointGround Ground;                // S0-MOVE-3: a test grid or the streamed world (its save keeps the paths)
        public GroundData Data => Ground as GroundData;     // the test grid, when it is one
        readonly HashSet<long> packed = new HashSet<long>(); // the points this pack has packed (for Fall and the HUD)
        readonly Dictionary<long, float> lastPass = new Dictionary<long, float>(); // (mover, point) -> time of its last pass
        public int Points => packed.Count;
        public double PressedVolume; // m of loose snow x cell area pressed so far (for the HUD/report)

        public MovePack(IPointGround ground) { Ground = ground; }

        static long Key(int gx, int gz) => ((long)gx << 32) | (uint)gz;
        public float PackedAt(int i, int j) => Ground.PointPacked(i, j);
        public float LooseAt(int i, int j) => Ground.PointLoose(i, j);
        public float LooseDepth(float x, float z) => Ground.LooseDepth(x, z);
        public float PackedDepth(float x, float z) { Ground.NearestPoint(x, z, out int i, out int j); return PackedAt(i, j); }

        // one pass of mover `who` over the points within r of (x, z), at game time `now`. Returns the points pressed.
        public int Pass(PackRules s, int who, float x, float z, float r, float now, float shareMul = 1f)
        {
            float cell = Ground.PointCell; int c = Mathf.CeilToInt(r / cell), pressed = 0;
            if (!Ground.NearestPoint(x, z, out int ci, out int cj)) return 0;
            for (int j = cj - c; j <= cj + c; j++) for (int i = ci - c; i <= ci + c; i++)
            {
                var at = Ground.PointPosition(i, j); float dx = at.x - x, dz = at.y - z;
                if (dx * dx + dz * dz > r * r || !Ground.Contains(at.x, at.y)) continue;
                long key = ((long)who << 48) ^ Key(i, j);
                if (lastPass.TryGetValue(key, out float t) && now - t < s.passGap) continue;
                lastPass[key] = now;
                if (PressPoint(s, i, j, shareMul)) pressed++;
            }
            return pressed;
        }

        // shareMul: a load that rides high (a sledge) presses only the skin it sinks through
        public bool PressPoint(PackRules s, int i, int j, float shareMul = 1f)
        {
            float loose = LooseAt(i, j); if (loose <= 0.002f) return false;
            float take = loose * s.passShare * Mathf.Clamp01(shareMul); if (take <= 0.0005f) return false;
            var e = Ground.PointEdit(i, j);
            e.Packed = PackedAt(i, j) + take * s.density; // the snow under the loose part, pressed to density x its thickness
            e.Snow -= take * (1f - s.density);            // the surface drops by what the pressing squeezed out
            Ground.SetPointEdit(i, j, e); packed.Add(Key(i, j)); // one edit, one redraw
            float cell = Ground.PointCell; PressedVolume += take * cell * cell;
            return true;
        }

        // new snow on the packed paths (loose, on top). Elsewhere the test keeps its set depths.
        public void Fall(float metres)
        {
            if (metres <= 0f || packed.Count == 0) return;
            foreach (var k in new List<long>(packed))
            {
                int i = (int)(k >> 32), j = (int)(k & 0xFFFFFFFF);
                var e = Ground.PointEdit(i, j); e.Snow += metres; Ground.SetPointEdit(i, j, e);
            }
        }

        public void Clear() { packed.Clear(); lastPass.Clear(); PressedVolume = 0; }
    }
}
