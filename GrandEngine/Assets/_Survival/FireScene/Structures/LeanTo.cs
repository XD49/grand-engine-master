using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.FireScene.Build
{
    // LEAN-TO 1 (the director 12-13): a structure is a ghost you place, then fill piece by piece with wood you cut and hauled. Each slot
    // takes any piece at least as long and as thick as it needs (a longer one is trimmed, the off-cut drops); too short is refused.
    // Pieces in a filled structure are held by rule (fixed), but stay real wood: they burn, and a burnt piece leaves its slot.
    public enum SlotRole { Post, Ridge, Pole, Cover }

    public sealed class Slot
    {
        public SlotRole Role;
        public Vector3 A, B;   // world: A the foot (the end on the ground or lower), B the other end
        public float LenM;     // the length it wants (a longer piece is trimmed to this)
        public float MinCm;    // the thinnest piece it takes, diameter
        public int Piece = -1; // the piece in it (the hands' id), -1 open
        public float RefusedAt = -99f;
        public bool Open => Piece < 0;
    }

    // what the player holds, for the build: written once against this; Fire2's hands (WoodFireRig) now, the one-key carry (HoldRig)
    // with the rig merge
    public struct HeldWood { public int Id; public float LenM, Cm; public bool Hot; }
    public interface IBuildHands
    {
        bool Ready { get; }
        // the piece the hands would put in (the last one taken); false: nothing that can go in (empty hands, or dragging)
        bool Offered(out HeldWood w);
        bool HandsEmpty { get; }
        // the offered piece goes into a slot from a to b, held by rule, trimmed to lenM (the off-cut drops by the hands); its id
        int Fill(Vector3 a, Vector3 b, float lenM);
        // still in the world and not ash
        bool Alive(int id);
        // a flame on it now (any segment burning)
        bool Burning(int id);
        // the fire's felt warmth at a point, C over the air (0 with no fire)
        float FeltC(Vector3 at);
        // MELT-REACH: the net heat that melts a snow face here, kW/m2 (the fire pit's rule, x its speed-up; 0 with no fire)
        float MeltKwM2(Vector3 at);
        // out of the structure: loose wood again, put down at rest where it is (no launch)
        // the piece no longer held by rule: laid at rest on what is under the line at..dir (loose wood again)
        void Loosen(int id, Vector3 at, Vector3 dir);
        // the hands' own keys skip this frame (the build used F)
        void SkipKeysThisFrame();
        // the world was set up again (the pieces are new): the structures go
        int World { get; }
    }

    // LEAN-TO 1 as data: 2 posts 1.4 m, a ridge 2.4 m across them, 6 poles 2.2 m leaned from the ridge to the ground behind, 12 cover
    // branches 1 m across the poles (the Lead's counts 12-13). Local frame: x across the opening, y up, z back (the opening at z 0).
    public sealed class LeanTo
    {
        public const float PostLen = 1.4f, PostCm = 8f, PostX = 1.1f;
        public const float RidgeLen = 2.4f, RidgeCm = 6f, RidgeR = 0.04f;
        public const int PoleN = 6; public const float PoleLen = 2.2f, PoleCm = 4f, PoleR = 0.03f, PoleOverM = 0.2f, PoleSpanX = 1.0f;
        public const int CoverRows = 4, CoverPerRow = 3; public const float CoverLen = 1.0f, CoverCm = 2f, CoverR = 0.02f;
        // the wall (wind) turns on with this many poles in; the cover is offered from this many
        public const int WallFromPoles = 4, CoverFromPoles = 3;
        public const float LenSlackM = 0.01f, CmSlack = 0.25f;

        public readonly List<Slot> Slots = new List<Slot>();
        public Vector3 Origin { get; private set; }
        public float YawDeg { get; private set; }
        public Vector3 Across => Quaternion.Euler(0f, YawDeg, 0f) * Vector3.right;
        public Vector3 Back => Quaternion.Euler(0f, YawDeg, 0f) * Vector3.forward;

        // origin: the middle of the opening on the ground; yaw: the way the back faces (deg); ground(x, z): the ground's height
        public LeanTo(Vector3 origin, float yawDeg, System.Func<float, float, float> ground) { Layout(origin, yawDeg, ground); }
        // TERRAIN-1b: the world moved by d
        public void Shift(Vector3 d) { Origin += d; foreach (var s in Slots) { s.A += d; s.B += d; } }

        public void Layout(Vector3 origin, float yawDeg, System.Func<float, float, float> ground)
        {
            Origin = origin; YawDeg = yawDeg; var rot = Quaternion.Euler(0f, yawDeg, 0f); float y0 = origin.y;
            Vector3 W(float x, float y, float z) => origin + rot * new Vector3(x, y, z);
            Vector3 OnGround(Vector3 p) { p.y = ground != null ? ground(p.x, p.z) : y0; return p; }
            var old = new List<Slot>(Slots); Slots.Clear();
            // posts: their foot on the ground, the top at the opening's ground + PostLen
            for (int s = -1; s <= 1; s += 2) { var foot = OnGround(W(s * PostX, 0f, 0f)); Slots.Add(new Slot { Role = SlotRole.Post, A = foot, B = new Vector3(foot.x, y0 + PostLen, foot.z), LenM = PostLen, MinCm = PostCm }); }
            // the ridge across the post tops
            Slots.Add(new Slot { Role = SlotRole.Ridge, A = W(-RidgeLen * 0.5f, PostLen + RidgeR, 0f), B = W(RidgeLen * 0.5f, PostLen + RidgeR, 0f), LenM = RidgeLen, MinCm = RidgeCm });
            // the poles: the foot on the ground behind, resting on the ridge, PoleOverM past it in front
            float topY = PostLen + 2f * RidgeR + PoleR, rest = PoleLen - PoleOverM, back = Mathf.Sqrt(Mathf.Max(0.01f, rest * rest - topY * topY));
            FootBack = back; TopY = topY;
            for (int k = 0; k < PoleN; k++)
            {
                float x = Mathf.Lerp(-PoleSpanX, PoleSpanX, k / (float)(PoleN - 1));
                var foot = OnGround(W(x, 0f, back)); var top = W(x, topY, 0f); var d = (top - foot).normalized;
                Slots.Add(new Slot { Role = SlotRole.Pole, A = foot, B = foot + d * PoleLen, LenM = PoleLen, MinCm = PoleCm });
            }
            // the cover: rows across the poles, on their top side
            for (int r = 0; r < CoverRows; r++)
            {
                float t = (r + 0.5f) / CoverRows;
                for (int c = 0; c < CoverPerRow; c++)
                {
                    float x = (c - (CoverPerRow - 1) * 0.5f) * 0.85f;
                    var foot = W(x, 0f, back); var top = W(x, topY, 0f); var d = (top - foot).normalized; var n = Vector3.Cross(Across, d).normalized; if (n.y < 0f) n = -n;
                    var mid = Vector3.Lerp(foot, top, t) + n * (PoleR + CoverR); var h = Across * (CoverLen * 0.5f);
                    Slots.Add(new Slot { Role = SlotRole.Cover, A = mid - h, B = mid + h, LenM = CoverLen, MinCm = CoverCm });
                }
            }
            for (int k = 0; k < old.Count && k < Slots.Count; k++) { Slots[k].Piece = old[k].Piece; Slots[k].RefusedAt = old[k].RefusedAt; }
        }

        public int Filled(SlotRole r) { int n = 0; foreach (var s in Slots) if (s.Role == r && !s.Open) n++; return n; }
        public int Count(SlotRole r) { int n = 0; foreach (var s in Slots) if (s.Role == r) n++; return n; }
        public bool Done { get { foreach (var s in Slots) if (s.Open) return false; return true; } }
        // the back wall as the snow and the wind see it (the brief: wind only, ~2.5 x 1.2 m): a line across under the poles' slope
        public const float WallLen = 2.5f, WallTop = 1.2f, WallThick = 0.3f, WallBackM = 0.65f;
        public Vector3 WallCentre => Origin + Back * WallBackM;
        public float FootBack { get; private set; }  // the poles' feet this far behind the opening, m
        public float TopY { get; private set; }      // the poles' line over the ridge, m up
        public bool WallOn => Filled(SlotRole.Post) == 2 && Filled(SlotRole.Ridge) == 1 && Filled(SlotRole.Pole) >= WallFromPoles;

        // ---- the snow on the frame (the director 12-13: the wall closes by shovelling snow onto the frame) ----
        // The sloped back (poles + cross rows) is SnowCols x SnowRows panels; each holds SnowThickM of packed snow over its area when
        // full (0..1 fill). A panel holds snow only where a cross piece under it is in (the bottom row first: snow on an empty bottom
        // row slides off the top one too). A load goes to the column it lands at, bottom row up, and spills sideways when full.
        // Shelter: each panel blocks the wind by LatticeShare (bare lattice) + the rest x its fill (felt); a column whose mean fill is
        // past DriftFromFill is a wall for the drifting snow (top = 1.2 m x fill). Heat past MeltFromC (the fire's felt warmth at the
        // panel) melts it: FluxKwM2PerC kW/m2 per degree over, 334 kJ/kg. A burning piece under a column drops that column's snow.
        public const int SnowCols = 5, SnowRows = 2;
        public const float SnowThickM = 0.9f, SnowRho = 350f, LatticeShare = 0.1f, DriftFromFill = 0.5f, MeltFromC = 10f, FluxKwM2PerC = 0.03f, MeltKjPerKg = 334f;
        public readonly float[] SnowFill = new float[SnowCols * SnowRows];
        public static float ColX(int c) => (c - (SnowCols - 1) * 0.5f) * (WallLen / SnowCols);
        public float PanelArea => WallLen / SnowCols * (PoleLen - PoleOverM) / SnowRows;
        public float PanelCapM3 => PanelArea * SnowThickM;
        public float SnowM3 { get { float v = 0f; foreach (var f in SnowFill) v += f; return v * PanelCapM3; } }
        public float SnowShare { get { float v = 0f; foreach (var f in SnowFill) v += f; return v / SnowFill.Length; } }
        public float ColFill(int c) { float v = 0f; for (int r = 0; r < SnowRows; r++) v += SnowFill[r * SnowCols + c]; return v / SnowRows; }
        // a cross piece under the panel: cover slot k lies in row k / CoverPerRow, across x (k % CoverPerRow - 1) x 0.85, 1 m long
        public bool PanelHeld(int c, int r)
        {
            if (!WallOn) return false; if (r > 0 && !PanelHeld(c, r - 1)) return false;
            int per = CoverRows / SnowRows, k = 0; float x = ColX(c);
            foreach (var s in Slots)
            {
                if (s.Role != SlotRole.Cover) continue; int row = k / CoverPerRow; float cx = (k % CoverPerRow - (CoverPerRow - 1) * 0.5f) * 0.85f; k++;
                if (s.Open || row / per != r) continue; if (Mathf.Abs(x - cx) <= CoverLen * 0.5f + 0.05f) return true;
            }
            return false;
        }
        // the share of the wind panel (c, r) blocks (0 with no cross piece under it): half its own snow, half the whole wall's (the
        // wind goes round a full panel through the open ones beside it, so a patch of snow shelters less than a closed wall)
        public const float OwnShare = 0.5f;
        public float PanelBlock(int c, int r) => PanelHeld(c, r) ? LatticeShare + (1f - LatticeShare) * (OwnShare * SnowFill[r * SnowCols + c] + (1f - OwnShare) * SnowShare) : 0f;
        // a load of vol m3 landing at column col: bottom row up, then the columns either side; returns what found no room
        readonly List<int> ring = new List<int>(2);
        public float AddSnow(int col, float vol)
        {
            float cap = PanelCapM3; col = Mathf.Clamp(col, 0, SnowCols - 1);
            for (int k = 0; k < SnowCols && vol > 1e-7f; k++)
            {
                ring.Clear(); if (col - k >= 0) ring.Add(col - k); if (k > 0 && col + k < SnowCols) ring.Add(col + k); if (ring.Count == 0) continue;
                float share = vol / ring.Count, left = 0f;
                foreach (int c in ring)
                {
                    float give = share;
                    for (int r = 0; r < SnowRows && give > 1e-7f; r++)
                    {
                        if (!PanelHeld(c, r)) break; int i = r * SnowCols + c; float put = Mathf.Min(give, (1f - SnowFill[i]) * cap);
                        SnowFill[i] += put / cap; give -= put;
                    }
                    left += give;
                }
                vol = left;
            }
            return vol;
        }
        // a column's snow comes off (melted frame, burning piece under it); returns m3
        public float DropColumn(int c) { float v = 0f; for (int r = 0; r < SnowRows; r++) { int i = r * SnowCols + c; v += SnowFill[i]; SnowFill[i] = 0f; } return v * PanelCapM3; }
        // melt by heat: felt warmth feltC at the panel for dt s; returns m3 melted
        public float Melt(int c, int r, float feltC, float dt)
        {
            int i = r * SnowCols + c; if (feltC <= MeltFromC || SnowFill[i] <= 0f) return 0f;
            float m3 = FluxKwM2PerC * (feltC - MeltFromC) * PanelArea * dt / MeltKjPerKg / SnowRho, had = SnowFill[i] * PanelCapM3;
            m3 = Mathf.Min(m3, had); SnowFill[i] -= m3 / PanelCapM3; return m3;
        }
        // MELT-REACH (director 12-13): the same rule as the fire's pit: net kW/m2 on the panel (FirePits.NetKwM2) melts it, packed snow
        public float MeltBy(int c, int r, float netKwM2, float dt)
        {
            int i = r * SnowCols + c; if (netKwM2 <= 0f || SnowFill[i] <= 0f) return 0f;
            float m3 = Mathf.Min(netKwM2 * PanelArea * dt / MeltKjPerKg / SnowRho, SnowFill[i] * PanelCapM3); SnowFill[i] -= m3 / PanelCapM3; return m3;
        }
        // the seam for later jobs: where panel (c, r) sits on the sloped back (its middle, on the lattice), and the slope's up direction
        public Vector3 PanelCentre(int c, int r)
        {
            var foot = Origin + Back * FootBack + Across * ColX(c); var top = Origin + Vector3.up * TopY + Across * ColX(c);
            return Vector3.Lerp(foot, top, (r + 0.5f) / SnowRows);
        }
        public Vector3 SlopeUp => (Origin + Vector3.up * TopY - (Origin + Back * FootBack)).normalized;

        // the order rule: posts first, the ridge on both posts, poles on the ridge, the cover from CoverFromPoles poles
        public bool Allowed(Slot s)
        {
            if (!s.Open) return false;
            switch (s.Role)
            {
                case SlotRole.Post: return true;
                case SlotRole.Ridge: return Filled(SlotRole.Post) == 2;
                case SlotRole.Pole: return Filled(SlotRole.Ridge) == 1;
                default: return Filled(SlotRole.Pole) >= CoverFromPoles;
            }
        }
        // a piece fits a slot: at least as long and as thick (a hair of slack for the cut's rounding)
        public static bool Fits(Slot s, float lenM, float cm) => lenM >= s.LenM - LenSlackM && cm >= s.MinCm - CmSlack;
        public enum Why { Fits, TooShort, TooThin, Hot, NotYet, Full }
        public Why Check(Slot s, HeldWood w)
        {
            if (!s.Open) return Why.Full;
            if (!Allowed(s)) return Why.NotYet;
            if (w.Hot) return Why.Hot;
            if (w.LenM < s.LenM - LenSlackM) return Why.TooShort;
            if (w.Cm < s.MinCm - CmSlack) return Why.TooThin;
            return Why.Fits;
        }

        // what has to come out when a slot empties (the collapse rule): a post gone drops the ridge, the poles and the cover; the ridge
        // gone drops the poles and the cover; under CoverFromPoles poles the cover drops. Returns the slots to empty now
        public List<Slot> Unsupported()
        {
            var o = new List<Slot>();
            bool posts = Filled(SlotRole.Post) == 2, ridge = posts && Filled(SlotRole.Ridge) == 1, cover = ridge && Filled(SlotRole.Pole) >= CoverFromPoles;
            foreach (var s in Slots)
            {
                if (s.Open) continue;
                if (s.Role == SlotRole.Ridge && !posts) o.Add(s);
                else if (s.Role == SlotRole.Pole && !ridge) o.Add(s);
                else if (s.Role == SlotRole.Cover && !cover) o.Add(s);
            }
            return o;
        }

        // the open slots near a point (the cut guide): length and thinnest diameter
        public void Needed(Vector3 near, float radiusM, List<(float lenM, float minCm)> into)
        {
            if (Vector3.Distance(new Vector3(near.x, 0f, near.z), new Vector3(Origin.x, 0f, Origin.z)) > radiusM) return;
            foreach (var s in Slots) if (s.Open) into.Add((s.LenM, s.MinCm));
        }
    }
}
