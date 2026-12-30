using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-CLIMB-1 step 1 (enemy.climb_high, OFF): some machines climb a wall of any height, up, over and down again; the rest gnaw as they do today.
    // Climbers have a map of their own, on which a wall's top and a roof are places to walk on and a side costs the time its climb takes. The gnawers' map is not touched.
    public sealed partial class SwarmRig
    {
        // ---- who climbs: fixed at birth by the world's seed and its birth number; the share row only says where the line lies ----
        public static int ClimbSeed = 1; // the world that owns the swarm may set its own (the playground has none)
        int births; readonly float[] climbPick = new float[Max];
        void ClimbBorn(int k) { uint h = (uint)ClimbSeed * 73856093u ^ (uint)(++births) * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16; climbPick[k] = (h & 0xffffff) / 16777216f; high[k] = High.No; }
        public bool Climber(int k) => settings.climbHigh && (climbPick[k] < settings.climbShare || high[k] >= High.Up);
        public void ClimbCount(out int climbers, out int gnawers, out int onWalls) { climbers = gnawers = onWalls = 0; for (int k = 0; k < Count; k++) if (alive[k] != 0) { if (Climber(k)) climbers++; else gnawers++; if (high[k] >= High.Up) onWalls++; } }

        // ---- the map of tops and sides ----
        const byte Wall = 1, Roof = 2; byte[] kind, sideOk; Vector3[] sideAt, sideIn; /* per side: where its face is climbed (y = the top there), and the way in, square to the face */ float[] highTop; int[] roofId; float seenLip = -1f, seenWallM = -1f; int seenVer = int.MinValue; Flow mainHigh, toPlayerHigh;
        readonly Queue<int> asks = new Queue<int>(), flood = new Queue<int>(); const int AsksAFrame = 12; int roofs;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 }; static readonly Vector3[] DV = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        public int SidesAsked { get; private set; } public int SidesOpen { get; private set; } public int SidesShut { get; private set; } public int HighClimbs { get; private set; } public int HighOver { get; private set; } public int RoofCells { get; private set; } // read-outs
        public float LastUpS { get; private set; } public float LastUpM { get; private set; } public bool FacesKnown => asks.Count == 0;
        bool IsUp(int c, int floor) => kind[c] == Wall || (kind[c] == Roof && roofId[c] != floor);
        float HighY(int c, int floor) => IsUp(c, floor) ? highTop[c] : hgt[c];
        // the roof over the place a map leads to (0 = none): under it the floor counts, not the roof
        int FloorOf(Vector3 to) { if (!InWindow(to) || kind == null) return 0; int c = Idx(to); return kind[c] == Roof && to.y < highTop[c] - 1f ? roofId[c] : 0; }

        void HighMaps(Vector3 me)
        {
            if (!settings.climbHigh) { if (kind != null) { kind = null; mainHigh = toPlayerHigh = null; asks.Clear(); for (int k = 0; k < Count; k++) if (high[k] == High.Walk) high[k] = High.No; else if (high[k] >= High.Up) Fall(k, "the switch went off"); } return; }
            if (kind == null || kind.Length != wall.Length) { int n = wall.Length; kind = new byte[n]; sideOk = new byte[n]; sideAt = new Vector3[n * 4]; sideIn = new Vector3[n * 4]; highTop = new float[n]; roofId = new int[n]; faceBusy = new float[n]; mainHigh = new Flow(this) { High = true }; toPlayerHigh = new Flow(this) { High = true }; seenVer = int.MinValue; }
            if (seenVer != wallsVer || seenLip != settings.climbLipM || seenWallM != settings.climbMaxM) Tops();
            for (int i = 0; i < AsksAFrame && asks.Count > 0; i++) { Ask(asks.Dequeue()); if (asks.Count == 0) { mainHigh.WallsVer = toPlayerHigh.WallsVer = -1; } }
            if (asks.Count > 0) return; // the sides first: the map waits for them
            mainHigh.Want = FloorOf(Target); toPlayerHigh.Want = FloorOf(me); bool two = !FollowPlayer && Chasers > 0 && Host.Player;
            Keep(mainHigh, Target, two ? 0.5f : 1f); if (two) Keep(toPlayerHigh, me, 0.5f);
        }
        // which cells are a wall's top or a roof reached from one, and which of their sides must be asked about
        void Tops()
        {
            seenVer = wallsVer; seenLip = settings.climbLipM; seenWallM = settings.climbMaxM; asks.Clear(); flood.Clear(); roofs = RoofCells = SidesOpen = SidesShut = 0;
            for (int c = 0; c < wall.Length; c++) { kind[c] = wall[c] == 1 ? Wall : (byte)0; highTop[c] = wall[c] == 1 ? wallTop[c] : 0f; sideOk[c] = 0; roofId[c] = 0; }
            Physics.SyncTransforms();
            for (int c = 0; c < wall.Length; c++) if (kind[c] == Wall && RoofAt(c, highTop[c], out float yt)) highTop[c] = Mathf.Max(highTop[c], yt); // a roof lying on the wall: its top is the roof's
            for (int c = 0; c < wall.Length; c++)
            {
                if (kind[c] != Wall) continue; int cx = c % fnx, cz = c / fnx;
                for (int d = 0; d < 4; d++)
                {
                    int s = c + DZ[d] * fnx + DX[d]; if (cx + DX[d] < 0 || cx + DX[d] >= fnx || cz + DZ[d] < 0 || cz + DZ[d] >= fnz || kind[s] != 0) continue; if (!RoofAt(s, highTop[c], out float y)) continue;
                    int id = ++roofs; kind[s] = Roof; highTop[s] = y; roofId[s] = id; flood.Enqueue(s); // one roof: spread to every cell it covers
                    while (flood.Count > 0)
                    {
                        int q = flood.Dequeue(), qx = q % fnx, qz = q / fnx; RoofCells++;
                        for (int e = 0; e < 4; e++) { int t = q + DZ[e] * fnx + DX[e]; if (qx + DX[e] < 0 || qx + DX[e] >= fnx || qz + DZ[e] < 0 || qz + DZ[e] >= fnz || kind[t] != 0 || !RoofAt(t, highTop[q], out float y2)) continue; kind[t] = Roof; highTop[t] = y2; roofId[t] = id; flood.Enqueue(t); }
                    }
                }
            }
            for (int c = 0; c < wall.Length; c++) if (kind[c] != 0) asks.Enqueue(c); if (asks.Count == 0) mainHigh.WallsVer = toPlayerHigh.WallsVer = -1;
        }
        // something solid to stand on over this cell, about as high as the top beside it, with room under it
        bool RoofAt(int c, float near, out float y)
        {
            var m = CellMid(c); y = 0f; float up = near + settings.maxStepM + 0.05f, d = SwarmFace.Ray(new Vector3(m.x, up, m.z), Vector3.down, settings.maxStepM * 2f + 0.1f); if (d < 0f) return false;
            y = up - d; return y - hgt[c] > settings.climbWallM;
        }
        void Ask(int c)
        {
            if (kind[c] == 0) return; int cx = c % fnx, cz = c / fnx;
            for (int d = 0; d < 4; d++)
            {
                int x = cx + DX[d], z = cz + DZ[d]; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue; int o = z * fnx + x; float foot = kind[o] != 0 ? highTop[o] : hgt[o]; if ((kind[o] == 0 && open[o] == 0) || highTop[c] - foot <= settings.maxStepM * fc) continue;
                var f = CellMid(o); f.y = foot; bool ok = SideFace(c, d, f, out sideAt[c * 4 + d], out sideIn[c * 4 + d]); SidesAsked++; if (ok) { sideOk[c] |= (byte)(1 << d); SidesOpen++; } else SidesShut++;
            }
        }
        // SWARM-CLIMB-1 on the grid's pieces: a wall stands at any angle to the map, its top is not everywhere as high as its highest piece, and a cell's middle may look at a wall's end or into a
        // doorway. So a side is a real place: a face a body's width wide within half a cell of the middle, its own way in, its own top
        const float WideM = 0.4f; /* from its middle to its outer feet */ static readonly float[] SideTry = { 0f, 0.25f, -0.25f, 0.5f, -0.5f };
        bool SideFace(int c, int d, Vector3 f, out Vector3 at, out Vector3 inward)
        {
            var ax = -DV[d]; var t = new Vector3(ax.z, 0f, -ax.x); at = inward = Vector3.zero;
            foreach (float s in SideTry)
            {
                if (!SwarmFace.Face(f + t * (s * fc) + Vector3.up * 0.25f, ax, fc * 2.1f, out var h, out var n) || Vector3.Dot(-n, ax) < 0.6f) continue;
                var i = -n; var w = new Vector3(i.z, 0f, -i.x) * WideM; var o = h - i * 0.4f; if (SwarmFace.Ray(o + w, i, 0.65f) < 0.2f || SwarmFace.Ray(o - w, i, 0.65f) < 0.2f) continue;
                float top = SwarmFace.TopAt(h + i * 0.1f, highTop[c] + 0.5f, f.y); if (float.IsNaN(top) || top - f.y <= settings.maxStepM * fc) continue;
                int behind = 0; for (int e = -1; e <= 1; e++) { var b = h + i * 0.9f + w * (e * 0.9f); if (SwarmFace.Ray(new Vector3(b.x, top + 0.4f, b.z), Vector3.down, 0.9f) >= 0f) behind++; } if (behind == 1 || behind == 2) continue; // another wall runs in from here: no room to come down beside it. A roof is there all the way, a thin wall not at all
                var foot = h - i * 0.6f; foot.y = f.y; if (!SwarmFace.Climbable(foot, i, 1.7f, top, settings.climbLipM, out _)) return false; at = new Vector3(h.x, top, h.z); inward = i; return true;
            }
            return false;
        }
        // a climber's step from a to its neighbour b, in the map's units: -1 = no way. Level ground to level ground: as everyone's
        int StepHigh(int a, int b, int floor)
        {
            bool ua = IsUp(a, floor), ub = IsUp(b, floor); if (!ua && !ub) return wall[a] == 1 || wall[b] == 1 ? -1 : StepCost(a, b);
            if ((ub && !ua && kind[a] == Roof) || (ua && !ub && (open[b] == 0 || kind[b] == Roof))) return -1; // no way between a roof's top and the floor under it
            int dx = b % fnx - a % fnx, dz = b / fnx - a / fnx; float rise = HighY(b, floor) - HighY(a, floor); bool diag = dx != 0 && dz != 0; float run = Mathf.Max(0.5f, (settings.speedMs.x + settings.speedMs.y) * 0.5f) / fc;
            if (rise <= settings.maxStepM * fc && rise >= -settings.maxStepM * fc) return (1 + Mathf.RoundToInt(Mathf.Max(0f, rise) * settings.climbCost)) * point;
            if (diag) return -1; int side = dx > 0 ? 0 : dx < 0 ? 1 : dz > 0 ? 2 : 3;
            if (rise > 0f) { if ((settings.climbMaxM > 0f && rise > settings.climbMaxM) || (sideOk[b] & (1 << (side ^ 1))) == 0) return -1; return (2 + Mathf.CeilToInt(rise / Mathf.Max(0.1f, settings.climbSpeedMs) * run)) * point; }
            if (-rise <= settings.dropM) return 2 * point; if ((sideOk[a] & (1 << side)) == 0) return -1; return (2 + Mathf.CeilToInt(-rise / Mathf.Max(0.1f, settings.climbDownMs) * run)) * point;
        }
        // the map this one walks by: a climber's own, unless that one knows no way from here (then it goes, and gnaws, like the others)
        Flow MapOf(int k, Flow plain)
        {
            if (!settings.climbHigh || mainHigh == null || Doing[k] == Mode.Go || Doing[k] == Mode.Drag || !Climber(k) || (HasRunTo[k] != 0 && Doing[k] == Mode.Run) || !InWindow(Pos[k])) return plain;
            var h = plain == main ? mainHigh : toPlayerHigh; if (!h.Ready || asks.Count > 0) return plain; int c = Idx(Pos[k]);
            c = StandCell(k, h); return c < 0 || h.Cost[c] == int.MaxValue ? plain : h;
        }
        // the cell it stands on, for the climb map. A wall at an angle to the map takes only a part of a cell: one at its foot may stand in a cell that counts as the wall's top. Then the nearest cell on the ground beside it; -1 = none
        int StandCell(int k, Flow h)
        {
            var p = Pos[k]; int c = Idx(p); if (!IsUp(c, h.Floor) || p.y >= highTop[c] - 1f) return c; int best = -1; float bd = 9e9f;
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int x = c % fnx + dx, z = c / fnx + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue; int n = z * fnx + x; if (IsUp(n, h.Floor) || h.Cost[n] == int.MaxValue) continue; var d = CellMid(n) - p; d.y = 0f; if (d.sqrMagnitude < bd) { bd = d.sqrMagnitude; best = n; } }
            return best;
        }

        // ---- the climb itself: to the foot, up the face, over the edge, along the top, down (climbed, or dropped off) ----
        enum High : byte { No, Walk, Up, Top, Down, Fall }
        readonly High[] high = new High[Max]; readonly Vector3[] highDir = new Vector3[Max], highAt = new Vector3[Max]; readonly int[] highCell = new int[Max]; readonly float[] highT = new float[Max], highV = new float[Max], highFrom = new float[Max]; float[] faceBusy;
        public string ClimbNote(int k) { if (!InWindow(Pos[k])) return $"off the map at {Pos[k]:0.0}"; int c = Idx(Pos[k]); var pl = Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main; var f = MapOf(k, pl); var h = pl == main ? mainHigh : toPlayerHigh; return $"{Doing[k]} {high[k]} look {Look[k]} run-to {HasRunTo[k]} at {Pos[k]:0.00} {(f.High ? "climb map" : "plain map")} cost {f.Cost[c]} way {f.Dir[c]:0.0} (climb map cost {(h != null ? h.Cost[c] : -1)}) speed {Vel[k].magnitude:0.0}, sides taken {faceNo[k] / 1000}, not to be reached {faceNo[k] % 1000}, gave up a side: too late {walkLate[k]}, someone else first {walkLost[k]}"; } // gates
        public bool OnWall(int k) => high[k] >= High.Up;
        public int HighFalls; /* read-out: let go of a wall (it broke, or a small drop) */ public readonly System.Collections.Generic.List<string> FallWhy = new System.Collections.Generic.List<string>(); void Fall(int k, string why) { HighFalls++; if (FallWhy.Count < 40) FallWhy.Add($"{why}: machine {k} at {Pos[k]:0.00}, way {highDir[k]:0.0}, far edge {(edgeFar[k] ? edgeF[k].ToString("0.00") : "none")}, round it {edgeA[k]:0.00}"); high[k] = High.Fall; highV[k] = 0f; climbPitch[k] = 0f; }
        float LandY(Vector3 p, float over) { float g = FeetY(Host.Ground, p.x, p.z), d = SwarmFace.Ray(p + Vector3.up * over, Vector3.down, over + Mathf.Max(0f, p.y - g)); return d >= 0f ? Mathf.Max(g, p.y + over - d) : g; }
        // someone stands at the foot of this side (a gnawer at its work, one about to climb)
        bool FootTaken(int k, Vector3 m)
        {
            if (!InWindow(m)) return false; int o = Idx(m); float r = ApartM * 0.6f; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                {
                    int x = o % fnx + dx, z = o / fnx + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                    for (int q = hashHead[z * fnx + x]; q >= 0; q = hashNext[q]) { if (q == k || alive[q] == 0) continue; var d = Pos[q] - m; if (d.y < 1.2f && d.x * d.x + d.z * d.z < r * r) return true; }
                }
            return false;
        }
        readonly float[] walkMax = new float[Max]; readonly int[] walkLate = new int[Max], walkLost = new int[Max]; // the time it has to reach its side; read-outs: too late there, someone else first
        readonly float[] faceWhen = new float[Max]; // it waits its turn: it looked for a side just now, and others stood at every one it could reach (a side free but not to be reached is not waiting)
        public bool GoesToSide(int k) => high[k] == High.Walk;
        public bool WaitsTurn(int k) => alive[k] != 0 && high[k] == High.No && Climber(k) && Time.time - faceWhen[k] < 1f && faceNo[k] >= 1000 && faceNo[k] % 1000 == 0;
        readonly int[] faceNo = new int[Max]; // read-out: the last time it found no side: taken x 1000 + not to be reached
        const int FaceLook = 3; // cells ahead on its way; it looks along the face twice as far as for a low wall (climbSpreadM)
        // its way leads up a side a few steps on: it takes the nearest one there with nobody at its foot (the others may stand and gnaw in front of it). True = it is on its way there
        bool TryFace(int k, Vector3 p, Vector2 f, Flow on)
        {
            if (on == null || !on.High || high[k] != High.No || f == Vector2.zero) return false; int a = StandCell(k, on), b = -1, dx = 0, dz = 0; if (a < 0 || IsUp(a, on.Floor)) return false; var eye = a == Idx(p) ? p : CellMid(a); // in a cell that is partly wall it looks from the ground beside it
            for (int i = 0; i <= FaceLook; i++)
            {
                f = on.Dir[a]; dx = f.x > 0.1f ? 1 : f.x < -0.1f ? -1 : 0; dz = f.y > 0.1f ? 1 : f.y < -0.1f ? -1 : 0; if (dx == 0 && dz == 0) return false; int x = a % fnx + dx, z = a / fnx + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) return false;
                int n = z * fnx + x; if (IsUp(n, on.Floor)) { if ((dx != 0 && dz != 0) || StepHigh(a, n, on.Floor) < 0) return false; b = n; break; } a = n;
            }
            if (b < 0) return false; int taken = 0, shut = 0; int side = dx > 0 ? 0 : dx < 0 ? 1 : dz > 0 ? 2 : 3; float now = Time.time;
            for (int r = 0; r <= Mathf.CeilToInt(settings.climbSpreadM * 2f / fc); r++) for (int s = -1; s <= 1; s += 2) for (int t = 0; t <= r * 2; t++) // t: a wall at an angle to the map steps in or out along its length
                {
                    if (r == 0 && s > 0) continue; int c = b + s * r * (dx != 0 ? fnx : 1) + (t % 2 == 0 ? t / 2 : -(t + 1) / 2) * (dz * fnx + dx), o = c - dz * fnx - dx; if (c < 0 || o < 0 || c >= wall.Length || o >= wall.Length || Mathf.Abs(c % fnx - b % fnx) > r || Mathf.Abs(o % fnx - c % fnx) > 1 || IsUp(o, on.Floor) || !IsUp(c, on.Floor) || faceBusy[c] > now || StepHigh(o, c, on.Floor) < 0) continue;
                    int q = c * 4 + (side ^ 1); if (FootTaken(k, sideAt[q] - sideIn[q] * 0.6f)) { taken++; continue; } if (o != Idx(p) && !LineOpen(eye, CellMid(o)) && !LineOpen(eye - sideIn[q] * 1.2f, CellMid(o))) { shut++; continue; } // or seen from a step back: that is how it walks along a wall, and round its corner
                    faceBusy[c] = now + 3f; high[k] = High.Walk; highCell[k] = c; highDir[k] = sideIn[q]; highAt[k] = sideAt[q]; highT[k] = now; { var far = sideAt[q] - p; far.y = 0f; walkMax[k] = 3f + 1.5f * far.magnitude / Mathf.Max(0.5f, speed[k] * snowK[k]); } return true; // a side further off gets more time
                }
            faceNo[k] = taken * 1000 + shut; faceWhen[k] = now; return false; // every side near is taken: it waits its turn, pressing on
        }
        const float OffM = 0.05f; float FeetReach(int k, float level) => Mathf.Lerp(level, BodyM.x * 0.5f + OffM, Mathf.Abs(climbPitch[k]) / 80f); // from the body's middle to its feet: on a face it hugs it
        // ---- over an edge: the body's middle goes round it in a quarter turn, its front feet already past the edge, its back feet still before it ----
        // near = the edge it climbs up to, far = where the top ends on its way (a thin wall: a step further; a roof: metres on, found when it gets near)
        readonly Vector3[] edgeN = new Vector3[Max], edgeND = new Vector3[Max], edgeF = new Vector3[Max]; readonly bool[] edgeFar = new bool[Max]; readonly float[] edgeOut = new float[Max], edgeA = new float[Max];
        readonly Vector3[] drawnFoot = new Vector3[Max * 4], drawnMid = new Vector3[Max]; public Vector3 DrawnFoot(int k, int l) => drawnFoot[k * 4 + l]; public Vector3 DrawnMid(int k) => drawnMid[k]; public float EdgeRoll(int k) => edgeA[k]; public bool Holds(int k) => high[k] >= High.Up && high[k] != High.Fall;
        float MidM => BellyM + BodyM.z * 0.5f; // from its feet to the body's middle
        // how far under (p + 0.6 m) something solid is; a second look a little further on, a third a little aside: pieces of a wall stand a finger apart
        static float Under(Vector3 p, Vector3 d, float len) { float u = SwarmFace.Ray(p + Vector3.up * 0.6f, Vector3.down, len); if (u < 0f) u = SwarmFace.Ray(p + d * 0.06f + Vector3.up * 0.6f, Vector3.down, len); return u >= 0f ? u : SwarmFace.Ray(p + new Vector3(d.z, 0f, -d.x) * 0.06f + Vector3.up * 0.6f, Vector3.down, len); }
        // does the top end within a body's length ahead of 'from' (a place on the top)? Then where
        bool FindFar(int k, Vector3 from, Vector3 d)
        {
            bool Top(float m) => Under(from + d * m, d, 0.9f) >= 0f; float a = 0.03f, b = BodyM.x; edgeFar[k] = false; if (!Top(a) || Top(b)) return false;
            for (int i = 0; i < 6; i++) { float m = (a + b) * 0.5f; if (Top(m)) a = m; else b = m; } edgeF[k] = from + d * a; edgeFar[k] = true; return true;
        }
        // where its middle is along the way over: n = metres past the near edge, f = metres past the far one (less than 0 = not there yet; on a face, the metres below the edge)
        void Along(int k, Vector3 mid, out float n, out float f)
        {
            var d = highDir[k]; bool near = Vector3.Dot(edgeND[k], d) > 0.9f, far = edgeFar[k]; float thick = near && far ? Vector3.Dot(edgeF[k] - edgeN[k], d) : 99f;
            if (high[k] == High.Up) { n = Mathf.Min(0f, mid.y - edgeN[k].y); f = n - thick; } else if (high[k] == High.Down) { f = far ? Mathf.Max(0f, edgeF[k].y - mid.y) : 99f; n = f + thick; }
            else { n = near ? Mathf.Max(0f, Vector3.Dot(mid - edgeN[k], d)) : 99f; f = far ? Mathf.Min(0f, Vector3.Dot(mid - edgeF[k], d)) : -99f; }
        }
        // near an edge the belly goes down close to it
        Vector3 EdgeMid(int k, Vector3 mid)
        {
            if (!Holds(k)) return mid; Along(k, mid, out float n, out float f); var d = highDir[k]; float z = SizeK, w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f * z, z, Mathf.Min(Mathf.Abs(n), Mathf.Abs(f)))); if (w <= 0f) return mid;
            var to = mid; bool atN = Mathf.Abs(n) < 50f; float e = atN ? Vector3.Dot(edgeN[k] - mid, d) : -99f, g = edgeFar[k] ? Vector3.Dot(edgeF[k] - mid, d) : 99f; to += d * (e > 0f ? e : g < 0f ? g : 0f); to.y = Mathf.Min(mid.y, atN ? edgeN[k].y : edgeF[k].y);
            var v = to - mid; float m = v.magnitude; return m < 1e-3f ? mid : mid + v / m * Mathf.Min(m * 0.5f, 0.22f * z * w);
        }
        // a foot s metres before the middle, set on whatever is there: the near face, the top, the far face
        Vector3 EdgeFoot(int k, Vector3 mid, Vector3 aside, float s, float lift, Vector3 plain)
        {
            if (!Holds(k)) return plain; Along(k, mid, out float n, out float f); float z = SizeK, w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.7f * z, z, Mathf.Min(Mathf.Abs(n), Mathf.Abs(f)))); if (w <= 0f) return plain;
            var d = highDir[k]; var at = mid + aside; bool atN = Mathf.Abs(n) < 50f; float e = Vector3.Dot(edgeN[k] - mid, d), g = Vector3.Dot(edgeF[k] - mid, d);
            if (f + s > 0f) { at += d * (g + lift); at.y = edgeF[k].y - f - s; } else if (n + s < 0f) { at += d * (e - lift); at.y = edgeN[k].y + n + s; } else { at += d * (atN ? e + n + s : g + f + s); at.y = (atN ? edgeN[k].y : edgeF[k].y) + lift; }
            return Vector3.Lerp(plain, at, w);
        }
        // the grid's pieces are not one flat face (a post stands 6 cm out from a panel, a floor 31): a foot that would hang more than a hand's width off what is there is set on it
        Vector3 FootOn(int k, Vector3 at)
        {
            if (!Holds(k)) return at; float r; if (high[k] != High.Top) { var i = high[k] == High.Down ? -highDir[k] : highDir[k]; r = SwarmFace.Ray(at - i * 0.3f, i, 0.8f); if (r >= 0f) return Mathf.Abs(r - 0.3f) < 0.12f ? at : at + i * (r - 0.33f); }
            r = SwarmFace.Ray(at + Vector3.up * 0.3f, Vector3.down, 0.7f); for (int i = 1; r < 0f && i <= 3; i++) { var b = Vector3.Lerp(at, new Vector3(Pos[k].x, at.y, Pos[k].z), i * 0.3f); float u = SwarmFace.Ray(b + Vector3.up * 0.3f, Vector3.down, 0.7f); if (u >= 0f) { at = b; r = u; } } // past the top's end: it steps nearer to its body
            return r < 0f || Mathf.Abs(r - 0.3f) < 0.12f ? at : at + Vector3.up * (0.33f - r);
        }
        // killed up on a wall: the shell drops to what is under it (-1 = lies)
        readonly float[] cFall = new float[MaxCorpse]; void CorpseFalls(int i, float dt) { cFall[i] += 9.8f * dt; float land = LandY(cPos[i], 0.1f); cPos[i].y -= cFall[i] * dt; if (cPos[i].y <= land) { cPos[i].y = land; cFall[i] = -1f; } }
        bool HighStep(int k, float dt)
        {
            if (high[k] == High.No) return false; var S = settings; var p = Pos[k]; var d = highDir[k]; float run = Mathf.Max(0.5f, speed[k] * snowK[k]), half = BodyM.x * 0.5f, now = Time.time;
            switch (high[k])
            {
                case High.Walk:
                {
                    int c = highCell[k]; if (now - highT[k] > walkMax[k] || kind[c] == 0) { faceBusy[c] = now + 3f; /* not the same one again at once */ walkLate[k]++; high[k] = High.No; return false; }
                    var m = highAt[k] + d * (fc * 0.5f) - p; m.y = 0f; float along = Vector3.Dot(m, d); var off = m - d * along; if (along < 2.2f && FootTaken(k, highAt[k] - d * 0.6f)) { faceBusy[c] = 0f; walkLost[k]++; high[k] = High.No; return false; } /* someone else got there first: it looks again */ float hit = SwarmFace.Ray(p + Vector3.up * 0.25f, d, fc * 2f);
                    if (off.magnitude < 0.2f && hit >= 0f && hit <= half + 0.12f) { faceBusy[c] = now + (BodyM.x + 0.2f) / Mathf.Max(0.1f, S.climbSpeedMs) + 0.4f; high[k] = High.Up; highT[k] = now; highFrom[k] = p.y; float ty = highAt[k].y, lip = SwarmFace.Ray(new Vector3(p.x, ty - 0.04f, p.z) - d * 0.3f, d, 0.35f + hit); /* a floor on the wall's top: its edge is the one it goes over */ if (lip >= 0f) lip -= 0.3f; else lip = hit; edgeN[k] = p + d * lip; edgeN[k].y = ty; edgeND[k] = d; edgeOut[k] = lip; highV[k] = p.y; edgeA[k] = 0f; FindFar(k, edgeN[k], d); HighClimbs++; Sfx.Play("swarm_scrabble_wood", p, 0.8f, Random.Range(0.9f, 1.1f)); break; }
                    var go = off.magnitude > 0.35f && along < 2.4f ? (off.normalized - d * Mathf.Clamp01(1.7f - along)).normalized : off.magnitude > 0.2f && hit >= 0f && hit < half + 0.3f ? off.normalized : (off * 2f + d).normalized; if (hit >= 0f && hit < half + 0.05f) go = off.normalized; p += go * Mathf.Min(run * dt, 0.5f); p.y = FeetY(Host.Ground, p.x, p.z); gait[k] += run * dt * S.stepsPerM * Mathf.PI * 2f; break;
                }
                case High.Up:
                {
                    float top = edgeN[k].y; bool gone = kind[highCell[k]] == 0; if (gone) { Fall(k, "the wall under it is gone"); break; } // broken under it
                    float mid = MidM; if (p.y < top - mid)
                    {
                        var aside = highAt[k] - p; aside.y = 0f; aside -= d * Vector3.Dot(aside, d); aside = Vector3.ClampMagnitude(aside, 0.5f * dt); p += aside; edgeN[k] += aside; if (edgeFar[k]) edgeF[k] += aside; // to the middle of its side: there all its feet have a face
                        p.y += S.climbSpeedMs * dt; climbPitch[k] = Mathf.MoveTowards(climbPitch[k], 80f, 400f * dt); if (SwarmFace.Ray(p, d, half + 0.65f) >= 0f) highV[k] = p.y; else if (p.y - highV[k] > 1.3f) { Fall(k, "nothing to hold on to"); break; } // a window is climbed past, a hole is not
                        if (p.y > top - mid - 0.6f) { float e = Vector3.Dot(edgeN[k] - p, d); if (e < half) p -= d * Mathf.Min(1.5f * dt, half - e); edgeOut[k] = Vector3.Dot(edgeN[k] - p, d); } // out, round a floor's edge
                        if (p.y >= top - mid) { float t = SwarmFace.TopAt(edgeN[k] + d * 0.1f, top + 0.5f, p.y); if (float.IsNaN(t)) { Fall(k, "its top is gone"); break; } if (Mathf.Abs(t - top) > 0.02f) { edgeN[k].y = t; FindFar(k, edgeN[k], d); } }
                    }
                    else { edgeA[k] = Mathf.Min(1f, edgeA[k] + S.climbSpeedMs * dt / mid); float q = edgeA[k] * Mathf.PI * 0.5f; var e = edgeN[k] + d * (0.03f * edgeA[k] - edgeOut[k] * Mathf.Cos(q)); p.x = e.x; p.z = e.z; p.y = top - mid * (1f - Mathf.Sin(q)); climbPitch[k] = 80f * (1f - edgeA[k]); if (edgeA[k] >= 1f) p.y = top; } // its middle is as high as the edge: it rolls over it, in the time the rest of the height takes
                    gait[k] += dt * Mathf.PI * 2f * 3f; if (Random.value < dt * 2.2f) Sfx.Play("swarm_scrabble_wood", p, 0.55f, Random.Range(0.9f, 1.15f));
                    if (p.y >= top) { p.y = top; LastUpS = now - highT[k]; LastUpM = top - highFrom[k]; high[k] = High.Top; highT[k] = now; highV[k] = edgeOut[k] = 0f; }
                    break;
                }
                case High.Top:
                {
                    climbPitch[k] = Mathf.MoveTowards(climbPitch[k], 0f, 300f * dt); var fl = MapOf(k, Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main); bool stood = highV[k] > 0f, thin = edgeFar[k] && Vector3.Dot(edgeND[k], d) > 0.9f && Vector3.Dot(edgeF[k] - edgeN[k], d) < BodyM.x; // stood: it has had the top under it; thin: a wall alone, straight over
                    if (stood && !thin && InWindow(p) && fl.High) { var w = fl.Dir[Idx(p)]; if (w != Vector2.zero && IsUp(Idx(p), fl.Floor)) { var was = d; d = highDir[k] = new Vector3(w.x, 0f, w.y); if (Vector3.Dot(was, d) < 0.99f) edgeFar[k] = false; } }
                    if (stood && !edgeFar[k]) FindFar(k, p, d);
                    p += d * Mathf.Min(run, 2.5f) * dt; gait[k] += run * dt * S.stepsPerM * Mathf.PI * 2f; float under = Under(p, d, 1.2f);
                    bool end = edgeFar[k] && Vector3.Dot(edgeF[k] - p, d) <= 0f; if (end) p += d * Vector3.Dot(edgeF[k] - p, d);
                    if (under >= 0f && !end) { p.y = Mathf.MoveTowards(p.y, p.y + 0.6f - under, 4f * dt); highV[k] = 1f; break; }
                    if (!stood && now - highT[k] < 1f) break; if (!stood) { Fall(k, "no top under it after the near edge"); break; }
                    // over the far edge: a small drop is jumped, a high one climbed down, its back end to the wall it came over
                    if (SwarmFace.Face(new Vector3(p.x, p.y - 0.04f, p.z) + d * 0.6f, -d, 0.9f, out var fe, out var fn) && Vector3.Dot(fn, d) > 0.1f) 
                    {   // down square to the edge, not to the map; at a corner it first steps aside, so that all its feet have a face
                        d = highDir[k] = fn; fe.y = p.y; edgeF[k] = fe; edgeFar[k] = true; var w = new Vector3(fn.z, 0f, -fn.x); var o = fe + fn * 0.3f + Vector3.down * 0.04f; bool r = SwarmFace.Ray(o + w * WideM, -fn, 0.6f) >= 0f, l = SwarmFace.Ray(o - w * WideM, -fn, 0.6f) >= 0f;
                        if (r != l && edgeOut[k] < 0.5f) { float m = Mathf.Min(run, 2.5f) * dt; edgeOut[k] += m; p += (r ? w : -w) * m; break; }
                    }
                    HighOver++; float land = LandY(p + d * half, 0.1f); /* beside the wall, not on it */ if (p.y - land <= S.dropM) { Fall(k, "a small drop"); break; } high[k] = High.Down; highFrom[k] = highV[k] = p.y; if (!edgeFar[k]) { edgeF[k] = p; edgeFar[k] = true; } edgeF[k].y = p.y; edgeA[k] = 0f; break;
                }
                case High.Down:
                {
                    if (edgeA[k] < 1f)
                    {
                        if (Under(edgeF[k] - d * 0.05f, d, 1.1f) < 0f) { Fall(k, "the far edge is gone"); break; } // broken under it
                        edgeA[k] = Mathf.Min(1f, edgeA[k] + S.climbDownMs * dt / MidM); float q = edgeA[k] * Mathf.PI * 0.5f; var e = edgeF[k] + d * ((half + OffM + 0.02f) * Mathf.Sin(q)); p.x = e.x; p.z = e.z; p.y = edgeF[k].y - MidM * (1f - Mathf.Cos(q)); climbPitch[k] = -80f * edgeA[k]; gait[k] += dt * Mathf.PI * 2f * 4f; break;
                    }
                    float land = LandY(p, 0.05f); climbPitch[k] = Mathf.MoveTowards(climbPitch[k], -80f, 400f * dt); gait[k] += dt * Mathf.PI * 2f * 4f; p.y -= S.climbDownMs * dt;
                    if (p.y <= land) { p.y = land; high[k] = High.No; climbPitch[k] = 0f; break; }
                    float bk = SwarmFace.Ray(p + Vector3.up * 0.1f, -d, half + 0.6f); if (bk < 0f) bk = SwarmFace.Ray(p + new Vector3(d.z, 0f, -d.x) * 0.06f + Vector3.up * 0.1f, -d, half + 0.6f); if (bk >= 0f) highV[k] = p.y; else if (highV[k] - p.y > 1.3f) { Fall(k, "no wall behind it on the way down"); break; } if (bk >= 0f && bk < half + OffM) p += d * Mathf.Min(3f * dt, half + OffM - bk); else if (bk >= 0f && p.y < highFrom[k] - MidM - half) p -= d * Mathf.Min(1.5f * dt, bk - half - OffM); // under a floor that stands out: back to the wall
                    break;
                }
                case High.Fall:
                {
                    highV[k] += 9.8f * dt; float land = LandY(p, 0.1f); p.y -= highV[k] * dt; climbPitch[k] = Mathf.MoveTowards(climbPitch[k], 0f, 300f * dt);
                    if (p.y <= land) { p.y = land; climbPitch[k] = 0f; int c = InWindow(p) ? Idx(p) : -1; bool up = c >= 0 && settings.climbHigh && kind != null && kind[c] != 0 && p.y > highTop[c] - 0.5f; high[k] = up ? High.Top : High.No; highV[k] = up ? 1f : 0f; edgeOut[k] = 0f; edgeND[k] = Vector3.zero; edgeFar[k] = false; }
                    break;
                }
            }
            Pos[k] = p; Vel[k] = Vector3.zero; if (d != Vector3.zero) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, S.turnDeg * dt * 2f); return true;
        }
    }
}
