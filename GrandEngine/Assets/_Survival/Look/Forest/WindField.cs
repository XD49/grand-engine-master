using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Look.Forest
{
    /// <summary>
    /// WIND SYSTEM step 1 (DAY-LOOK-1, the director 1 Jan: "how it will react with uneven land or cliffs? ... The system should account all of that").
    /// ONE WIND, SHAPED BY THE LAND. A plain world function: give it the ground, the world wind and a place, and it says what the wind does THERE. It knows no
    /// camera and no player (co-op: world state; any code may ask at any place). The snow look keeps a small drawn copy of it round each camera (SnowLook, the
    /// _GES_Field texture); that copy is only a cache of this function.
    /// It is a LOOK, not a solver: everything comes from height differences of the game's own surface.
    ///   In nature (as I know it; no source checked: UNVERIFIED):
    ///   - over a crest or ridge the air is squeezed and runs faster (here up to 1.5 times);
    ///   - behind a ridge, a bank or a wall there is a lee of slack, turning air some eight to ten times as long as the thing is high (here down to 0.2 times);
    ///   - against a steep face the wind cannot go through: it turns along the face and up it;
    ///   - where the ground drops away on the downwind side (a crest, a cliff top) the air leaves the surface and takes the snow with it: spindrift.
    /// </summary>
    public static class WindField
    {
        public struct Reading
        {
            public Vector2 Dir;   // where the wind blows toward here (unit, world xz), bent by the land
            public float Factor;  // its speed against the open wind: 0.2 deep in a lee, 1 in the open, up to 1.5 on a crest
            public float Lift;    // 0..1: the air climbs here (the windward side of a steep face)
            public float Spill;   // 0..1: the ground drops away downwind (a crest's lip, a cliff top): the air leaves the surface
            public float Cross;   // the bent wind's sideways share (across the open wind, per metre along it): what the drawn streamers follow
        }

        // rows (the bench tunes them; the sheet may take them later)
        public static float LeeLongs = 8f;      // a lee is this many times as long as the thing that makes it is high
        public static float CrestFullM = 2f;    // standing this far above the ground round about = the full speed-up
        public static float CrestGain = 0.5f;   // the speed-up on a crest, as a share of the open wind
        public static float LeeLeast = 0.2f;    // the wind deep in a lee, as a share of the open wind
        public static float SteepFrom = 0.45f, SteepFull = 1.4f; // a face turns the wind from this slope (rise over run) and turns it fully at this
        public static float SpillFromM = 0.25f, SpillFullM = 2.0f; // a drop of this much over 3 m downwind starts to spill, and this much spills fully

        static readonly float[] upM = { 2f, 4f, 8f, 16f, 32f };

        static float H(GroundData g, float x, float z)
        {
            float fi = (x - g.Origin.x) / g.Cell, fj = (z - g.Origin.y) / g.Cell;
            int i = Mathf.Clamp(Mathf.FloorToInt(fi), 0, g.Nx - 2), j = Mathf.Clamp(Mathf.FloorToInt(fj), 0, g.Nz - 2);
            float u = Mathf.Clamp01(fi - i), v = Mathf.Clamp01(fj - j);
            return Mathf.Lerp(Mathf.Lerp(g.SurfaceAt(i, j), g.SurfaceAt(i + 1, j), u), Mathf.Lerp(g.SurfaceAt(i, j + 1), g.SurfaceAt(i + 1, j + 1), u), v);
        }

        /// <summary>The wind at a place on the ground. windToward: the open wind's direction (unit, world xz). Costs about 14 height readings.</summary>
        public static Reading At(GroundData g, Vector2 windToward, float x, float z)
        {
            var r = new Reading { Dir = windToward, Factor = 1f };
            if (g == null) return r;
            var wd = windToward; var ac = new Vector2(-wd.y, wd.x);
            float h0 = H(g, x, z);
            // THE LEE: look upwind. If the ground there stands above a line falling 1 in LeeLongs toward this place, this place is behind it
            float shade = 0f;
            for (int k = 0; k < upM.Length; k++) { float d = upM[k]; shade = Mathf.Max(shade, (H(g, x - wd.x * d, z - wd.y * d) - h0) / d); }
            float edge = 1f / Mathf.Max(1f, LeeLongs); // the slope of that line
            float lee = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge * 0.5f, edge * 1.8f, shade));
            // THE CREST: how far this place stands above the ground round about (8 m out, four ways)
            float round = 0.25f * (H(g, x - wd.x * 8f, z - wd.y * 8f) + H(g, x + wd.x * 8f, z + wd.y * 8f) + H(g, x - ac.x * 8f, z - ac.y * 8f) + H(g, x + ac.x * 8f, z + ac.y * 8f));
            float crest = Mathf.Clamp01((h0 - round) / Mathf.Max(0.1f, CrestFullM));
            r.Factor = Mathf.Lerp(1f, LeeLeast, lee) * (1f + CrestGain * crest * (1f - lee));
            // THE FACE: the slope here over 2 m each way
            var grad = new Vector2(H(g, x + 2f, z) - H(g, x - 2f, z), H(g, x, z + 2f) - H(g, x, z - 2f)) / 4f; // rise over run, pointing uphill
            float steep = grad.magnitude, into = steep > 1e-4f ? Vector2.Dot(wd, grad / steep) : 0f;             // +1 = the wind blows straight at the face
            float turn = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SteepFrom, SteepFull, steep)) * Mathf.Clamp01(into);
            if (turn > 0f)
            {
                var up = grad / steep; var along = wd - up * (Vector2.Dot(wd, up) * turn); // the share that runs into the face is taken away: what is left runs along it
                if (along.sqrMagnitude > 1e-4f) r.Dir = along.normalized;
                r.Lift = turn; r.Factor *= 1f - 0.35f * turn; // and the air piles up and slows at its foot
            }
            // THE SPILL: the ground falls away downwind
            float drop = h0 - H(g, x + wd.x * 3f, z + wd.y * 3f);
            r.Spill = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SpillFromM, SpillFullM, drop)) * (1f - lee);
            float al = Vector2.Dot(r.Dir, wd); r.Cross = Mathf.Clamp(Vector2.Dot(r.Dir, ac) / Mathf.Max(0.3f, al), -0.6f, 0.6f);
            return r;
        }

        /// <summary>The wind as a vector (m/s, world xz) at a place, for anything that wants one number: openMs is the weather's open wind.</summary>
        public static Vector2 Vector(GroundData g, Vector2 windToward, float openMs, float x, float z) { var r = At(g, windToward, x, z); return r.Dir * (openMs * r.Factor); }

        // ---------------- the drawn cache: a square of readings round a place, for the graphics card ----------------
        /// <summary>Fills px (n x n x 4 numbers) with the field over a square: R = Factor, G = the streamers' sideways shift m (see below), B = Lift, A = Spill.
        /// x0, z0 = the square's corner; cell = metres a point. The sideways shift: a streamer follows the bent wind. Its line is found by summing the wind's
        /// sideways share along the open wind from 32 m upwind to here; the shaders add it to "across the wind", so the drawn lines bend round what bends the air.</summary>
        public static void Fill(float[] px, float[] cross, int n, GroundData g, Vector2 windToward, float x0, float z0, float cell)
        {
            for (int v = 0; v < n; v++) for (int u = 0; u < n; u++)
            {
                var r = At(g, windToward, x0 + (u + 0.5f) * cell, z0 + (v + 0.5f) * cell); int at = (v * n + u) * 4;
                px[at] = r.Factor; px[at + 2] = r.Lift; px[at + 3] = r.Spill; cross[v * n + u] = r.Cross;
            }
            // first run: the raw shift drew fat worms (where it changes fast across the wind the drawn lines are pulled wide). So it is smoothed over 6 m and halved:
            // the lines lean round a face, they do not knot
            var sm = new float[n * n];
            for (int v = 0; v < n; v++) for (int u = 0; u < n; u++) { float a = 0f; int c = 0; for (int dv = -1; dv <= 1; dv++) for (int du = -1; du <= 1; du++) { int iu = u + du, iv = v + dv; if (iu < 0 || iv < 0 || iu >= n || iv >= n) continue; a += cross[iv * n + iu]; c++; } sm[v * n + u] = 0.5f * a / c; }
            System.Array.Copy(sm, cross, n * n);
            const int steps = 16; var wd = windToward;
            for (int v = 0; v < n; v++) for (int u = 0; u < n; u++)
            {
                float sum = 0f;
                for (int s = 0; s < steps; s++)
                {
                    float fu = u - wd.x * s, fv = v - wd.y * s; int iu = Mathf.RoundToInt(fu), iv = Mathf.RoundToInt(fv);
                    if (iu < 0 || iv < 0 || iu >= n || iv >= n) break;
                    sum += cross[iv * n + iu] * cell * (1f - s / (float)steps); // what bent the air far upwind has faded by here: the lines close again behind an obstacle
                }
                px[(v * n + u) * 4 + 1] = -sum;
            }
        }

        // TREES IN THE FIELD (wind system, the step after the proofs; CODE ONLY, not yet run).
        // The fact: behind a standing trunk the wind is slack for some ten trunk widths and the snow it carried drops there: a thin drift tail points downwind from
        // every trunk. One trunk is a small thing; a stand of them takes the wind off the ground for good, which is why a forest floor is calm when the open is not.
        // The rule, the same for one place (TrunkShade) and for the whole window (Trunks): each standing trunk shades a strip downwind of it, TrunkLeeM long and
        // TrunkWideM to each side, by its thickness over 40 cm; the shades add, and the wind keeps 1 - TrunkLoss x shade, never less than TrunkLeast.
        // Weak point, said plainly: the strip is wider than a real trunk's wake (the field has 2 m points), so this is the stand's shelter, not one trunk's tail;
        // a fallen log (a low wall the snow drifts behind) is not counted yet.
        public static float TrunkLeeM = 8f, TrunkWideM = 1.5f, TrunkLoss = 0.35f, TrunkLeast = 0.25f;
        static float Shade(in ForestTree t, Vector2 windToward, float x, float z)
        {
            if (t.Kind == ForestTreeKind.Fallen) return 0f;
            float dx = x - t.Pos.x, dz = z - t.Pos.y, along = dx * windToward.x + dz * windToward.y; if (along <= 0f || along >= TrunkLeeM) return 0f;
            float side = Mathf.Abs(dx * windToward.y - dz * windToward.x); if (side >= TrunkWideM) return 0f;
            return t.ButtCm / 40f * (1f - side / TrunkWideM) * (1f - along / TrunkLeeM);
        }
        /// <summary>The share of the wind the trunks near one place leave it, 1 = all of it. near = the trees within TrunkLeeM + 2 m of the place.</summary>
        public static float TrunkShade(List<ForestTree> near, Vector2 windToward, float x, float z)
        {
            float s = 0f; for (int k = 0; k < near.Count; k++) s += Shade(near[k], windToward, x, z); return Mathf.Max(TrunkLeast, 1f - TrunkLoss * s);
        }
        /// <summary>The same for a whole window: multiplies the speed factor (px, every 4th number) of each point the window's trees shade.</summary>
        public static void Trunks(float[] px, float[] shade, int n, List<ForestTree> trees, Vector2 windToward, float x0, float z0, float cell)
        {
            System.Array.Clear(shade, 0, n * n); int reach = Mathf.CeilToInt(TrunkLeeM / cell) + 1;
            for (int k = 0; k < trees.Count; k++)
            {
                var t = trees[k]; if (t.Kind == ForestTreeKind.Fallen) continue; int cu = Mathf.FloorToInt((t.Pos.x - x0) / cell), cv = Mathf.FloorToInt((t.Pos.y - z0) / cell);
                for (int v = Mathf.Max(0, cv - reach); v <= Mathf.Min(n - 1, cv + reach); v++) for (int u = Mathf.Max(0, cu - reach); u <= Mathf.Min(n - 1, cu + reach); u++)
                    shade[v * n + u] += Shade(t, windToward, x0 + (u + 0.5f) * cell, z0 + (v + 0.5f) * cell);
            }
            for (int i = 0; i < n * n; i++) px[i * 4] *= Mathf.Max(TrunkLeast, 1f - TrunkLoss * shade[i]);
        }
    }
}
