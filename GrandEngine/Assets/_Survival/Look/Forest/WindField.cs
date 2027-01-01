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

        internal static float H(GroundData g, float x, float z)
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
            FillRows(px, cross, n, g, windToward, x0, z0, cell, 0, n); FillEnd(px, cross, n, windToward, cell);
        }
        /// <summary>Fill in two parts, so a caller can spread it over frames: rows v0 to v1 (not v1 itself) of the raw field; then FillEnd once, when all rows are in.</summary>
        public static void FillRows(float[] px, float[] cross, int n, GroundData g, Vector2 windToward, float x0, float z0, float cell, int v0, int v1)
        {
            for (int v = v0; v < v1 && v < n; v++) for (int u = 0; u < n; u++)
            {
                var r = At(g, windToward, x0 + (u + 0.5f) * cell, z0 + (v + 0.5f) * cell); int at = (v * n + u) * 4;
                px[at] = r.Factor; px[at + 2] = r.Lift; px[at + 3] = r.Spill; cross[v * n + u] = r.Cross;
            }
        }
        public static void FillEnd(float[] px, float[] cross, int n, Vector2 windToward, float cell)
        {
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

    // ---------------- BUILDINGS BLOCK THE WIND (the director, 1 Jan: "No snow or wind go through our building") ----------------
    // The facts: a solid wall leaves a calm strip behind it about 8 times as long as the wall is high; the air it stops piles against the windward face and
    // climbs it (snow rises and heaps there); round the wall's ends the air squeezes past faster. Through a gap in a lone wall a jet runs far (about 8 gap
    // widths); into a room with no second opening the air cannot pass, so the jet dies in about 3 widths and the room is calm. Under a roof no snow lies loose.
    // ONE RULE, two users: At(...) is the answer at any place for game code (cold, fire, bodies pushed by wind); SnowLook draws a map of the very same call
    // round each camera for the shaders. World state, no camera, no "the player".
    /// <summary>One thing that stops wind: an upright box. At = its middle (world x, z); Half = half its size along its own x and z; Lo, Hi = its underside and top (world height).</summary>
    public struct WindBox
    {
        public Vector2 At, Half; public float Cos, Sin, Lo, Hi, Share, Rad;
        /// <summary>centre and full size in metres, turned yawDeg about the upright axis; share = how much of the wind it stops (1 = solid)</summary>
        public static WindBox Make(Vector3 centre, Vector3 size, float yawDeg, float share = 1f)
        {
            float a = yawDeg * Mathf.Deg2Rad; var h = new Vector2(Mathf.Abs(size.x) * 0.5f, Mathf.Abs(size.z) * 0.5f);
            return new WindBox { At = new Vector2(centre.x, centre.z), Half = h, Cos = Mathf.Cos(a), Sin = Mathf.Sin(a), Lo = centre.y - Mathf.Abs(size.y) * 0.5f, Hi = centre.y + Mathf.Abs(size.y) * 0.5f, Share = Mathf.Clamp01(share), Rad = h.magnitude };
        }
    }
    public static class WindBlock
    {
        public static bool On = true;
        public const float ReachM = 26f;        // a blocker is not asked about beyond this (a 3 m wall's lee is 24 m)
        public static float WallFromM = 0.3f;   // lower than this over the ground it is no wall (a floor slab on the snow)
        public static float RoofFromM = 1.2f;   // with its underside this far over the ground it is a roof (or a lintel): the wind passes under it
        public static float EndGain = 0.4f;     // the speed-up beside a wall's end, as a share of the open wind (DEFLECTION: was 0.25 within 1.5 m; now within one wall height)
        public static bool Deflect = true;      // DEFLECTION (the director, 1 Jan: "the moment the wind hit the wall, it shouldn't get cut off like that. The wind kind of spread around the wall or move up"): the air turns along a windward face, runs faster round the ends, spills over the top, and closes in behind from the ends (a wedge, with a weak return curl near the wall)
        public static float WedgeSlope = 0.25f, CurlShare = 0.15f, FaceSlow = 0.4f; // the calm closes in from each end at 1 in 4; the return curl's strength; the speed left at the middle of a windward face
        /// <summary>Blockers nobody else lists (the bench's stand-in walls). Call Touch() after changing it.</summary>
        public static readonly List<WindBox> Own = new List<WindBox>();
        /// <summary>Every blocker in the world now.</summary>
        public static readonly List<WindBox> Boxes = new List<WindBox>();
        /// <summary>Goes up whenever Boxes changed: a drawn map made for an older number is stale.</summary>
        public static int Version { get; private set; }
        static readonly List<WindBox> fromWalls = new List<WindBox>(); static long wallsSum = -1;
        // Run wc1: one query asked every piece in reach (26 microseconds with 300). Now the pieces lie in a grid of 8 m squares and a query takes only those
        // that can matter to it: from 2 m downwind of the place to the reach upwind, in a strip that widens upwind.
        const float GridM = 8f; static readonly Dictionary<long, List<WindBox>> grid = new Dictionary<long, List<WindBox>>(); static float maxRad;
        static long CellKey(int i, int j) => ((long)i << 32) ^ (uint)j;
        // What changed, Touch by Touch, so a drawn map can remake only what a placed or removed piece can reach
        struct Change { public int Ver; public WindBox Box; }
        static readonly List<Change> log = new List<Change>(); static int logFloor; static HashSet<long> keys = new HashSet<long>(), keys2 = new HashSet<long>(); static readonly List<WindBox> prev = new List<WindBox>();
        public static float LastTouchMs { get; private set; }
        static long Key(in WindBox b)
        {
            unchecked
            {
                long h = 17; h = h * 31 + System.BitConverter.SingleToInt32Bits(b.At.x); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.At.y); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Half.x); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Half.y);
                h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Cos); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Sin); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Lo); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Hi); h = h * 31 + System.BitConverter.SingleToInt32Bits(b.Share); return h;
            }
        }
        public static void Touch()
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            prev.Clear(); prev.AddRange(Boxes); Boxes.Clear(); Boxes.AddRange(fromWalls); Boxes.AddRange(Own); Version++;
            keys2.Clear(); foreach (var b in Boxes) keys2.Add(Key(b)); int n0 = log.Count;
            foreach (var b in Boxes) if (!keys.Contains(Key(b))) log.Add(new Change { Ver = Version, Box = b });
            foreach (var b in prev) if (!keys2.Contains(Key(b))) log.Add(new Change { Ver = Version, Box = b });
            if (log.Count - n0 > 64) { log.Clear(); logFloor = Version; }
            else if (log.Count > 256) { logFloor = log[127].Ver; log.RemoveRange(0, 128); } // the oldest half is forgotten: a map older than that is made whole again // too much at once (a base loaded): whoever keeps a map makes it whole again
            (keys, keys2) = (keys2, keys);
            foreach (var l0 in grid.Values) l0.Clear(); maxRad = 0f; // the lists are kept: no garbage each time a piece is placed
            foreach (var b in Boxes)
            {
                long k = CellKey(Mathf.FloorToInt(b.At.x / GridM), Mathf.FloorToInt(b.At.y / GridM));
                if (!grid.TryGetValue(k, out var l)) grid[k] = l = new List<WindBox>(); l.Add(b); if (b.Rad > maxRad) maxRad = b.Rad;
            }
            LastTouchMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }
        /// <summary>The pieces placed or removed since version ver, added to into. false: too much changed to tell (make the whole map again).</summary>
        public static bool ChangesSince(int ver, List<WindBox> into)
        {
            if (ver < logFloor) return false; foreach (var c in log) if (c.Ver > ver) into.Add(c.Box); return true;
        }
        /// <summary>The pieces that can matter to the wind at a place (or anywhere within margin metres of it), added to into.</summary>
        public static void Gather(float x, float z, Vector2 windToward, float margin, List<WindBox> into)
        {
            if (Boxes.Count == 0) return; if (Boxes.Count <= 12) { into.AddRange(Boxes); return; } float R = ReachM + maxRad + margin;
            int i0 = Mathf.FloorToInt((x - R) / GridM), i1 = Mathf.FloorToInt((x + R) / GridM), j0 = Mathf.FloorToInt((z - R) / GridM), j1 = Mathf.FloorToInt((z + R) / GridM);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                if (!grid.TryGetValue(CellKey(i, j), out var l)) continue;
                for (int k = 0; k < l.Count; k++)
                {
                    var b = l[k]; float dx = b.At.x - x, dz = b.At.y - z, up = -(dx * windToward.x + dz * windToward.y), side = Mathf.Abs(dz * windToward.x - dx * windToward.y);
                    if (up < -(2f + b.Rad + margin) || up > ReachM + b.Rad + margin) continue;
                    if (side > Mathf.Max(up, 0f) / 3f + b.Rad * 1.2f + 1.5f + margin * 1.34f) continue;
                    into.Add(b);
                }
            }
        }
        [System.ThreadStatic] static List<WindBox> scratch;
        /// <summary>The cold's own list of walls (SnowRig.ExtraWalls and ExtraShare, read only): cheap to call often, it rebuilds only when the list changed.
        /// An upright box collider enters as itself; anything else (a hull's mesh) as the upright box round it, which is too big for a hollow thing: a weak point.</summary>
        public static void Walls(List<Collider> walls, Dictionary<Collider, float> share)
        {
            long sum = walls.Count;
            for (int k = 0; k < walls.Count; k++) { var c = walls[k]; if (!c || !c.enabled || !c.gameObject.activeInHierarchy) continue; var b = c.bounds; sum = sum * 31 + (long)(b.center.x * 16f) + 7 * (long)(b.center.y * 16f) + 13 * (long)(b.center.z * 16f) + 17 * (long)(b.size.sqrMagnitude * 16f); }
            if (sum == wallsSum) return; wallsSum = sum; fromWalls.Clear();
            for (int k = 0; k < walls.Count; k++)
            {
                var c = walls[k]; if (!c || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                float s = 1f; if (share != null && share.TryGetValue(c, out float s0)) s = s0;
                if (c is BoxCollider bc && bc.transform.up.y > 0.98f) { var t = bc.transform; fromWalls.Add(WindBox.Make(t.TransformPoint(bc.center), Vector3.Scale(bc.size, t.lossyScale), t.eulerAngles.y, s)); }
                else { var b = c.bounds; fromWalls.Add(WindBox.Make(b.center, b.size, 0f, s)); }
            }
            Touch();
        }
        /// <summary>Share = the speed left (0 none, 1 all, more beside an end). Dir = the way the air goes HERE (unit; the wind's own way where nothing turns it). Lift = climbing a windward face.
        /// Spill = 0..1 just behind a wall's top edge, where snow comes over it; Top = that wall's height over the ground there (m).
        /// Shift = how far (m, across the wind, + to the left of it) the air that passes here has been pushed aside since it was far upwind: the drawn lines use it to run round a wall.</summary>
        public struct Reading { public float Share, Lift, Spill, Top, Shift; public Vector2 Dir; public bool Roofed, Inside; }
        // how much the blockers stop along one line upwind (0 free .. 1 stopped)
        static float Stop(List<WindBox> boxes, float ground, float x, float z, Vector2 wd, Vector2 ac, float slope, float edge)
        {
            float dx = -wd.x + ac.x * slope, dz = -wd.y + ac.y * slope, inv = 1f / Mathf.Sqrt(dx * dx + dz * dz), stop = 0f; dx *= inv; dz *= inv;
            for (int k = 0; k < boxes.Count && stop < 1f; k++)
            {
                var b = boxes[k]; if (b.Hi - ground <= WallFromM || b.Lo - ground >= RoofFromM) continue;
                float t = Hit(b, x, z, dx, dz, ReachM); if (t < 0f) continue;
                stop = Mathf.Max(stop, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge * 0.5f, edge * 1.8f, (b.Hi - ground) / Mathf.Max(t, 0.25f))) * b.Share);
            }
            return stop;
        }
        // is the lee open to one side: the lines at 1, 1/2 and the wedge's slope must all pass (a gap in a longer wall fails the steep ones). 0 no, 0.5 yes, 1 close to the edge
        /// <summary>How far (m, across the wind) the air passing a place has been pushed aside by the walls near it. Also answered INSIDE a wall, so the drawn lines have no jump at its foot.</summary>
        static float ShiftOf(List<WindBox> boxes, float ground, float x, float z, Vector2 wd, Vector2 ac)
        {
            float sh = 0f;
            for (int k = 0; k < boxes.Count; k++)
            {
                var b2 = boxes[k]; float hb = b2.Hi - ground; if (hb <= 0.5f || b2.Lo - ground >= RoofFromM) continue;
                float rx2 = x - b2.At.x, rz2 = z - b2.At.y, sAc = rx2 * ac.x + rz2 * ac.y, uW = rx2 * wd.x + rz2 * wd.y;
                float aW = Mathf.Abs(ac.x * b2.Cos - ac.y * b2.Sin) * b2.Half.x + Mathf.Abs(ac.x * b2.Sin + ac.y * b2.Cos) * b2.Half.y, bD = Mathf.Abs(wd.x * b2.Cos - wd.y * b2.Sin) * b2.Half.x + Mathf.Abs(wd.x * b2.Sin + wd.y * b2.Cos) * b2.Half.y;
                float hh = Mathf.Max(1.5f, hb), asb = Mathf.Abs(sAc); if (aW < 0.25f || asb >= aW + hh) continue;
                float kq = uW < -bD ? 1f - (-uW - bD) / Mathf.Clamp(1.5f * hb, 1.5f, 6f) : uW <= bD ? 1f : 1f - (uW - bD) * WedgeSlope / aW; if (kq <= 0f) continue; kq = kq * kq * (3f - 2f * kq) * b2.Share; /* batch 4: eased in and out, so a line CURVES round the wall (g19: a straight line out and a straight line back made a V kink at the wall) */ if (kq <= 0f) continue;
                float ka = kq * aW, s0 = asb <= ka ? 0f : (asb - ka) / (1f - ka / (aW + hh));
                sh += (sAc < 0f ? -s0 : s0) - sAc;
            }
            return sh;
        }
        /// <summary>A blocker's two ends as the wind sees them (its farthest points across the wind), which of them lies downwind, and how slanted it stands to the wind: 0 = square on, 1 = at 45 degrees or more.</summary>
        static void Ends(in WindBox b, Vector2 wd, Vector2 ac, out Vector2 dn, out Vector2 up, out float sl)
        {
            float mx = -1e9f, mn = 1e9f; Vector2 c0 = default, c1 = default, c2 = default, c3 = default;
            for (int i = 0; i < 4; i++)
            {
                float ox = (i & 1) == 0 ? -b.Half.x : b.Half.x, oz = (i & 2) == 0 ? -b.Half.y : b.Half.y; var c = new Vector2(b.At.x + ox * b.Cos + oz * b.Sin, b.At.y - ox * b.Sin + oz * b.Cos);
                if (i == 0) c0 = c; else if (i == 1) c1 = c; else if (i == 2) c2 = c; else c3 = c; float a = Vector2.Dot(c, ac); if (a > mx) mx = a; if (a < mn) mn = a;
            }
            Vector2 sMax = Vector2.zero, sMin = Vector2.zero; float nMax = 0f, nMin = 0f; // corners that tie (a wall square to the wind: both corners of an end) count together, so a square wall or room is never taken for a slanted one
            for (int i = 0; i < 4; i++) { var c = i == 0 ? c0 : i == 1 ? c1 : i == 2 ? c2 : c3; float a = Vector2.Dot(c, ac); if (a >= mx - 0.05f) { sMax += c; nMax++; } if (a <= mn + 0.05f) { sMin += c; nMin++; } }
            sMax /= Mathf.Max(nMax, 1f); sMin /= Mathf.Max(nMin, 1f); var d = sMax - sMin; float e = Vector2.Dot(d, wd), l = d.magnitude;
            sl = l > 0.5f ? Mathf.Clamp01((Mathf.Abs(e) / l - 0.1f) * 1.65f) : 0f; if (e >= 0f) { dn = sMax; up = sMin; } else { dn = sMin; up = sMax; }
        }
        public static float LeanSlope = 0.3f; // a wall slanted to the wind: the calm behind it leans toward its downwind end's side, by this much per metre at 45 degrees
        static float SideOpen(List<WindBox> boxes, float ground, float x, float z, Vector2 wd, Vector2 ac, float sgn, float edge)
        {
            if (Stop(boxes, ground, x, z, wd, ac, sgn * WedgeSlope, edge) > 0.5f || Stop(boxes, ground, x, z, wd, ac, sgn * 0.5f, edge) > 0.5f || Stop(boxes, ground, x, z, wd, ac, sgn, edge) > 0.5f) return 0f;
            return Stop(boxes, ground, x, z, wd, ac, sgn * WedgeSlope * 0.5f, edge) > 0.5f ? 0.5f : 1f;
        }
        // where a ray from (px, pz) along (dx, dz) enters the box's ground plan: metres along the ray, 0 if it starts inside, -1 if it misses or is past maxT
        static float Hit(in WindBox b, float px, float pz, float dx, float dz, float maxT)
        {
            float rx = px - b.At.x, rz = pz - b.At.y;
            float ox = rx * b.Cos - rz * b.Sin, oz = rx * b.Sin + rz * b.Cos, ex = dx * b.Cos - dz * b.Sin, ez = dx * b.Sin + dz * b.Cos;
            float t0 = 0f, t1 = maxT;
            if (Mathf.Abs(ex) < 1e-6f) { if (Mathf.Abs(ox) > b.Half.x) return -1f; }
            else { float a = (-b.Half.x - ox) / ex, c = (b.Half.x - ox) / ex; if (a > c) { float q = a; a = c; c = q; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) return -1f; }
            if (Mathf.Abs(ez) < 1e-6f) { if (Mathf.Abs(oz) > b.Half.y) return -1f; }
            else { float a = (-b.Half.y - oz) / ez, c = (b.Half.y - oz) / ez; if (a > c) { float q = a; a = c; c = q; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) return -1f; }
            return t0;
        }
        static readonly float[] fanOpen = { 0f, 1f / 20f, -1f / 20f, 1f / 10f, -1f / 10f } /* g15: behind a 1 m gap the jet was whole to 4 m, 3/4 to 8 m, gone after; now whole to 5 m, 3/4 to 10 m: about 8 widths */, fanRoom = { 0f, 1f / 6f, -1f / 6f, 1f / 3f, -1f / 3f };
        /// <summary>What the blockers leave of the wind at a place. Share: 0 = none, 1 = all, up to 1 + EndGain beside a wall's end. Lift: 0..1, the air climbing a
        /// windward face. boxes = the blockers to ask (any list: those out of reach are skipped); ground = the ground's height at the place; windToward = unit.</summary>
        public static Reading At(List<WindBox> boxes, float ground, Vector2 windToward, float x, float z)
        {
            var r = new Reading { Share = 1f, Dir = windToward }; bool any = false;
            for (int k = 0; k < boxes.Count; k++)
            {
                var b = boxes[k]; float rx = x - b.At.x, rz = z - b.At.y, reach = ReachM + b.Rad; if (rx * rx + rz * rz > reach * reach) continue; any = true;
                float ox = rx * b.Cos - rz * b.Sin, oz = rx * b.Sin + rz * b.Cos; if (Mathf.Abs(ox) > b.Half.x || Mathf.Abs(oz) > b.Half.y) continue;
                if (b.Lo - ground >= RoofFromM) r.Roofed = true; else if (b.Hi - ground > WallFromM) r.Inside = true;
            }
            if (!any) return r;
            if (r.Inside) { r.Share = 0f; if (Deflect && !r.Roofed) r.Shift = ShiftOf(boxes, ground, x, z, windToward, new Vector2(-windToward.y, windToward.x)); return r; }
            var wd = windToward; var ac = new Vector2(-wd.y, wd.x); float edge = 1f / Mathf.Max(1f, WindField.LeeLongs);
            float xs = x, zs = z;
            if (Deflect && !r.Roofed)
            {   /* 45 DEGREES (g21: the calm closed in evenly from both ends). REAL: the air that slides along a slanted face leaves its downwind end still moving sideways and carries the wake with it,
                   so the calm leans toward that end's side and its long edge lies there. The lee is asked at a place moved back across the wind, more the farther behind the wall. */
                for (int k = 0; k < boxes.Count; k++)
                {
                    var b = boxes[k]; if (b.Hi - ground <= WallFromM || b.Lo - ground >= RoofFromM) continue;
                    Ends(b, wd, ac, out var eDn, out var eUp, out float eSl); if (eSl < 0.1f) continue;
                    float qx = x - b.At.x, qz = z - b.At.y, uW = qx * wd.x + qz * wd.y, sA = qx * ac.x + qz * ac.y, aW = 0.5f * Mathf.Abs(Vector2.Dot(eDn - eUp, ac));
                    if (uW <= 0f || uW > ReachM || Mathf.Abs(sA) > aW + 0.3f * uW + 2f) continue;
                    float lean = Mathf.Sign(Vector2.Dot(eDn - b.At, ac)) * LeanSlope * eSl * Mathf.Max(0f, (x - eDn.x) * wd.x + (z - eDn.y) * wd.y) /* g23: counted from the wall's MIDDLE the calm had already moved 1.3 m at the downwind end and swallowed the stream that leaves it. The lean starts at that end */ * b.Share; xs = x - ac.x * lean; zs = z - ac.y * lean;
                }
            }
            var fan = r.Roofed ? fanRoom : fanOpen; float open = 0f, tC = 1e9f, hC = 0f;
            for (int f = 0; f < fan.Length; f++)
            {   // upwind: five lines, fanned. Behind a gap the middle ones pass and the outer ones meet the wall: the jet thins with distance
                float dx = -wd.x + ac.x * fan[f], dz = -wd.y + ac.y * fan[f], inv = 1f / Mathf.Sqrt(dx * dx + dz * dz), stop = 0f; dx *= inv; dz *= inv;
                for (int k = 0; k < boxes.Count && stop < 1f; k++)
                {
                    var b = boxes[k]; if (b.Hi - ground <= WallFromM || b.Lo - ground >= RoofFromM) continue;
                    float t = Hit(b, xs, zs, dx, dz, ReachM); if (t < 0f) continue;
                    float lee = r.Roofed && t < 12f ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge * 0.5f, edge * 1.8f, (b.Hi - ground) / Mathf.Max(t, 0.25f))); // under a roof the air cannot come down over the wall
                    stop = Mathf.Max(stop, lee * b.Share); if (f == 0 && lee * b.Share > 0.5f && t < tC) { tC = t; hC = b.Hi - ground; }
                }
                open += 1f - stop;
            }
            open /= fan.Length; r.Share = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.8f, open));
            bool defl = Deflect && !r.Roofed;
            if (defl && tC < 3f) { r.Spill = Mathf.Clamp01((3f - tC) / 1f); r.Top = hC; } /* batch 2: the strip is 3 m deep (1.5 m gave a few dots, not a sheet) */ // just behind the wall: snow comes over its top edge as a thin sheet
            if (defl && r.Share < 0.99f)
            {   // THE LEE IS A WEDGE: the gale closes in again from the wall's two ends
                float oL = SideOpen(boxes, ground, xs, zs, wd, ac, 1f, edge), oR = SideOpen(boxes, ground, xs, zs, wd, ac, -1f, edge), o = Mathf.Max(oL, oR);
                if (o > 0f && tC < 1e8f)
                {
                    r.Share = Mathf.Max(r.Share, o >= 1f ? 0.8f : 0.45f);
                    if (oL > oR) r.Dir = (wd - ac * WedgeSlope).normalized; else if (oR > oL) r.Dir = (wd + ac * WedgeSlope).normalized; // the air comes in from the open side
                }
                else if (o >= 1f) r.Share = Mathf.Max(r.Share, 0.92f); // g17: just outside a wall's end the old half shade read 0.74, less than inside the wedge. Beside an END it is all but the full wind (a gap in a longer wall fails the side test and keeps its thinning jet)
                else if (tC < 1e8f && r.Share < CurlShare && tC < 2f * hC)
                {   // calm but not dead: close behind a lone wall a weak curl runs back toward it. Not in a yard closed on both sides (g17: the test by steep lines left a hole on the middle line; now a line straight out to each side, 12 m)
                    bool freeL = true, freeR = true;
                    for (int k = 0; k < boxes.Count; k++) { var b2 = boxes[k]; if (b2.Hi - ground <= 0.5f || b2.Lo - ground >= RoofFromM) continue; if (Hit(b2, xs, zs, ac.x, ac.y, 12f) >= 0f) freeL = false; if (Hit(b2, xs, zs, -ac.x, -ac.y, 12f) >= 0f) freeR = false; }
                    if (freeL || freeR) { r.Share = CurlShare; r.Dir = -wd; }
                }
            }
            if (defl && !r.Inside)
            {   // THE LINES RUN ROUND IT: the air that would have met the wall is pushed out past its ends; before the face a dead wedge opens, behind it the two sides close in again at the wedge's slope
                r.Shift = ShiftOf(boxes, ground, x, z, wd, ac);
            }
            if (r.Share <= 0f) return r;
            float turnK = 0f, faceGain = 0f;
            for (int k = 0; k < boxes.Count; k++)
            {   // downwind: a wall close ahead. The air piles against it and climbs; what runs INTO the face dies, what runs ALONG it stays and is sent to the nearer end
                var b = boxes[k]; if (b.Hi - ground <= 0.5f || b.Lo - ground >= RoofFromM) continue;
                float t = Hit(b, x, z, wd.x, wd.y, defl ? 4.5f : 2f);
                if (t >= 0f && !defl) r.Lift = Mathf.Max(r.Lift, (1f - t / 2f) * b.Share);
                else if (t >= 0f)
                {   /* batch 5, the director: "the wind need to lift a bit before it hit the wall. And at the wall it curl up". REAL: air meeting a wall slows, rises up the windward face and rolls in a standing curl at its foot.
                       The lift starts 3 m before the face (measured square to it), is strongest at the face's middle (near the ends the air goes round instead) and falls with how square the wind meets the face: at 45 degrees half of it, the rest slides along. */
                    float hx = x + wd.x * t - b.At.x, hz = z + wd.y * t - b.At.y, fx = hx * b.Cos - hz * b.Sin, fz = hx * b.Sin + hz * b.Cos, ewx = wd.x * b.Cos - wd.y * b.Sin, ewz = wd.x * b.Sin + wd.y * b.Cos;
                    bool zFace = Mathf.Abs(Mathf.Abs(fz) - b.Half.y) < Mathf.Abs(Mathf.Abs(fx) - b.Half.x);
                    float sq = Mathf.Abs(zFace ? ewz : ewx), al = zFace ? Mathf.Abs(fx) / Mathf.Max(b.Half.x, 0.01f) : Mathf.Abs(fz) / Mathf.Max(b.Half.y, 0.01f), e1 = Mathf.Clamp01((al - 0.5f) / 0.5f), midK = 1f - 0.6f * e1 * e1 * (3f - 2f * e1);
                    float lf = Mathf.Clamp01(1f - t * sq / 3f) * b.Share * sq * sq * midK;
                    if (lf > r.Lift) { r.Lift = lf; r.Top = Mathf.Max(r.Top, b.Hi - ground); }
                }
                if (!defl) continue;
                float rx = x - b.At.x, rz = z - b.At.y, ox = rx * b.Cos - rz * b.Sin, oz = rx * b.Sin + rz * b.Cos;
                float cx = Mathf.Clamp(ox, -b.Half.x, b.Half.x), cz = Mathf.Clamp(oz, -b.Half.y, b.Half.y), ddx = ox - cx, ddz = oz - cz, dist = Mathf.Sqrt(ddx * ddx + ddz * ddz);
                float range = Mathf.Clamp(1.5f * (b.Hi - ground), 1.5f, 6f); if (dist < 1e-3f || dist >= range) continue;
                float nx = ddx / dist, nz = ddz / dist, wlx = wd.x * b.Cos - wd.y * b.Sin, wlz = wd.x * b.Sin + wd.y * b.Cos, into = -(wlx * nx + wlz * nz); if (into <= 0.05f) continue;
                float tx = -nz, tz = nx, half = Mathf.Max(0.5f, Mathf.Abs(tx) * b.Half.x + Mathf.Abs(tz) * b.Half.y), along = Mathf.Clamp((cx * tx + cz * tz) / half, -1f, 1f), k1 = (1f - dist / range) * b.Share;
                float kk = k1 * into * Mathf.Clamp01(half - 0.5f); /* 45 DEGREES: a wall's thin END is no face (g21: beyond the upwind end the air was slowed to 0.62 and turned 39 degrees the wrong way: it had "met" the 0.4 m wide end) */ if (kk <= turnK) continue; turnK = kk;
                /* 45 DEGREES: on a slanted face all the air slides ONE way, to the downwind end, and gathers speed as it goes (square on it parts to both ends, as before) */
                float wt = wlx * tx + wlz * tz, slT = (Mathf.Abs(ddx) < 1e-4f || Mathf.Abs(ddz) < 1e-4f) ? Mathf.Clamp01(Mathf.Abs(wt) * 1.6f - 0.15f) : 0f /* g23: only on a face. At a corner the nearest point's direction is slanted by itself, and the square wall gained speed beside its ends */, sgT = wt < 0f ? -1f : 1f; faceGain = 0.7f * slT * k1 * (along * sgT + 1f) * 0.5f; along = Mathf.Lerp(along, sgT, slT);
                float vx = wlx + nx * into * k1 + tx * (k1 * into * 0.8f * along), vz = wlz + nz * into * k1 + tz * (k1 * into * 0.8f * along), vl = Mathf.Sqrt(vx * vx + vz * vz);
                if (vl > 1e-3f) r.Dir = new Vector2((vx * b.Cos + vz * b.Sin) / vl, (-vx * b.Sin + vz * b.Cos) / vl);
            }
            if (!defl) r.Share *= 1f - 0.35f * r.Lift;
            else if (turnK > 0f) r.Share *= Mathf.Lerp(1f, FaceSlow, turnK) * (1f + faceGain); // slowest at the middle of the face, where the air runs straight into it
            if (open >= 0.999f && r.Lift <= 0f && turnK <= 0f)
            {   // beside a wall's end: the air squeezes past faster, within about one wall height
                float near = 0f, stream = 0f, upCut = 0f;
                for (int k = 0; k < boxes.Count; k++)
                {
                    var b = boxes[k]; if (b.Hi - ground <= 0.5f || b.Lo - ground >= RoofFromM) continue; float rng = defl ? Mathf.Clamp(b.Hi - ground, 1.5f, 4f) : 1.5f;
                    if (defl)
                    {   /* 45 DEGREES (g21: no stream left the downwind end). The air that slid along the face leaves the DOWNWIND end as one strong stream, 8 m long and fading; the upwind end gets little */
                        Ends(b, wd, ac, out var eDn, out var eUp, out float eSl);
                        if (eSl > 0.1f)
                        {
                            float qx = x - eDn.x, qz = z - eDn.y, s = qx * wd.x + qz * wd.y, dp = Mathf.Abs((qx * ac.x + qz * ac.y) * Mathf.Sign(Vector2.Dot(eDn - b.At, ac)) - LeanSlope * eSl * Mathf.Max(s, 0f) - 1.2f); /* g23: the stream runs along the calm's leaned edge, its middle 1.2 m outside it */
                            if (s > -1f && s < 8f && dp < 2.5f) stream = Mathf.Max(stream, 1.5f * eSl * b.Share * (1f - dp / 2.5f) * (1f - Mathf.Max(s, 0f) / 8f) * Mathf.Clamp01(s + 1f));
                            float ux = x - eUp.x, uz = z - eUp.y; upCut = Mathf.Max(upCut, eSl * Mathf.Clamp01(1f - Mathf.Sqrt(ux * ux + uz * uz) / 4f));
                        }
                    }
                    float t = Hit(b, x, z, ac.x, ac.y, rng); if (t >= 0f) near = Mathf.Max(near, 1f - t / rng);
                    t = Hit(b, x, z, -ac.x, -ac.y, rng); if (t >= 0f) near = Mathf.Max(near, 1f - t / rng);
                }
                r.Share *= 1f + (defl ? EndGain : 0.25f) * Mathf.Max(near * (1f - upCut), stream);
            }
            return r;
        }
        /// <summary>The same for any code that has only a place: the world's blockers and the land's own height there.</summary>
        public static Reading At(GroundData g, Vector2 windToward, float x, float z)
        {
            if (!On || Boxes.Count == 0 || g == null) return new Reading { Share = 1f, Dir = windToward };
            var l = scratch ?? (scratch = new List<WindBox>(32)); l.Clear(); Gather(x, z, windToward, 0f, l); if (l.Count == 0) return new Reading { Share = 1f, Dir = windToward };
            return At(l, WindField.H(g, x, z), windToward, x, z);
        }
    }
}
