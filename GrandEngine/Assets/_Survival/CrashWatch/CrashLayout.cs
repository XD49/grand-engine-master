using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-REBUILD-1 step 3 (HULL-METHOD-1 A2 to A4). THE CRASH'S LAYOUT, made from the seed, the bare land and the snow's wind, before the land is built:
    // which pieces, where, which turn; the fire places; where he wakes; and the stamps the crash cuts into the land.
    // Everything is laid in the WIND's frame, never to north, so every seed gives the walk he locked on seed 1: outward into the wind, home with it at his back.
    // Nothing here makes an object. The rig lays the pieces from this, once, and nothing after it moves a piece.
    public sealed class CrashLayout
    {
        // The rule's numbers. Seed 1's values as played are the stand-ins. The director's three open answers are each ONE number or rule here.
        public static class R
        {
            public static string WakeHull = "Hauler_Nose";   // OPEN ANSWER 2: is the wake hull always the nose? One rule: this name.
            public static float FireDryM = 2f, FireSeekM = 60f; // LAYER 7 (Lead 12-28): no fire on water or ice; one of the ring or the far one that would stand nearer to water than the first goes to the nearest dry ground, looked for this far out
            public static float FireOffBankM = 0.5f;         // OPEN ANSWER 3: every fire keeps this clear of a bank's foot (the three fires moved by half a metre).
            // LAYER 3 (director 12-28: every seed a different wreck; only the wake place and the items beside it stay). Each range is a stand-in, both ends named.
            public static float SlideOffWindLoDeg = 10f, SlideOffWindHiDeg = 40f; // the slide heads this far off where the wind blows to, either side, by seed (played seed 1 was 25 clockwise)
            public static float HullGapNearLoM = 28f, HullGapNearHiM = 46f;       // the wake hull to the next hull, m up the slide (was 36)
            public static float HullGapFarLoM = 36f, HullGapFarHiM = 58f;         // that hull to the far hull (was 48)
            public static float BendLoDeg = 40f, BendHiDeg = 80f, BendOverM = 100f; // a curved line bends this much over BendOverM, either way; it starts 10 m up from the wake hull
            public static float FanSideLoM = 7f, FanSideHiM = 15f, FanTurnLoDeg = 15f, FanTurnHiDeg = 40f; // a broken line: the two hulls off the line on opposite sides, each turned
            public static float HullTurnDeg = 10f, TailTurnDeg = 30f;             // on a straight or curved line: the mid body turns up to this, the tail up to this, either way
            public static float ScatterAlongLoM = 10f, ScatterPastFarM = 28f;     // the five small pieces lie from this far up the slide to this far past the far hull
            public static float ScatterSideLoM = 9f, ScatterSideHiM = 26f;        // and this far off the line, either side; any turn
            public static float PieceGapM = 2f, HullClearM = 3f, KernelClearM = 3f; // GUARDS: room between small pieces; clear ground all round a walk-in hull (its doors); room round the wake place's fires and pile
            // THE CRASH'S TYPE, by seed (director 12-28: "more crash types"). One number per type: its share of the odds.
            public static float TypeSlideOdds = 1f, TypeBrokenOdds = 1f, TypeTumbledOdds = 1f; // SLIDE: one long line. BROKEN IN THE AIR: the hulls fell far apart, no common line. TUMBLED: the hulls lie close at odd angles.
            public static float OwnSlideLoM = 28f, OwnSlideHiM = 40f;             // broken and tumbled: the wake hull's own short slide (it must hold the wake place's two fires)
            public static float BrokenNearLoM = 50f, BrokenNearHiM = 110f, BrokenFarLoM = 120f, BrokenFarHiM = 200f; // broken: one hull this far from the wake hull and the other this far, on any bearing that is dry and even
            public static float BrokenGougeLoM = 14f, BrokenGougeHiM = 30f, BrokenHeadingDeg = 70f, BrokenScatterM = 30f; // broken: each fallen hull's own short gouge; its heading up to this far off the wake hull's slide; small pieces up to this far off the straight lines between the hulls
            public static float TumbleGapLoM = 15f, TumbleGapHiM = 35f, TumbleTurnLoDeg = 40f, TumbleTurnHiDeg = 140f; // tumbled: clear ground between a hull and the one it lies by; each turned this far off the one before
            public static float TumbleGougeLoM = 6f, TumbleGougeHiM = 12f, TumbleGougeDeepM = 0.8f, TumbleScatterM = 40f; // tumbled: short deep gouges; small pieces thrown all round within this of the middle
            // SIDE-LYING (director 12-29: "yes built side lying hulls in to layer 3", "yes 50%"). TUMBLED only; the Mid and the Tail each roll alone; the wake Nose never. Art's limits are in CrashPieces.Sides.
            public static float SideLyingOdds = 0.5f;        // the chance one tumbled hull lies on a side; which side is down is an even chance; roll and sink come from Art's ranges by seed
            public static float SideOpenClearM = 4f;         // STAND-IN: this far out from its open end no piece and no bank may lie
            public static float SideBedTurnDeg = 6f;         // STAND-IN: its bed may turn the land at most this much along its length to bring it inside Art's slope limits; more and it lies upright
            public static float SideWingFlatDeg = 15f;       // STAND-IN: the ground its wings go into is at most this steep (Art: "near flat"), and keeps the water margin
            public static float GroupEvenM = 3f;                                  // a hull lying free of the line: the land under it may be this uneven at most
            public static float TurnStepDeg = 10f, TurnCostPerDeg = 0.05f;        // the site search may also turn the slide inside the range above; each degree off the seed's own angle costs this much unevenness
            // the fires' places: Tables/crash_fires.csv, one row a fire
            public static float PileUpM = 0.5f, PileLeftM = 2.5f; // the wood pile, from the open edge
            public static float OwnGougeFullShare = 0.7f; // STAND-IN (5b), owed to the balance sheet as crash.own_gouge_full_share (LAYERS.md): a fallen hull's own gouge starts at the hull's middle, so the hull hides its near half; it keeps its full depth over this share of its length and runs out over the rest (0 = runs out from the middle on, as before)
            public static float GougeDeepM = 0.5f, GougeRimM = 2.5f, BedRimM = 3f; // the berms' numbers: Tables/berms.csv
            public static float FireBedDeg = 10f, FireBedM = 1f, FireBedRimM = 1.4f; // FIRE-BED-1 (Lead 31 Dec: the wood of a laid fire comes to rest at the fire, on any slope): with crash.fires_at_wreck on, a burning wreck fire on ground steeper than the first gets a level bed this wide each way, eased back to the slope over the rim. STAND-INS
            public static float FireLieDeg = 25f; // FIRE-LIE-1 (Lead 31 Dec, seed 1: F3 stood on the lip of a cliff and its wood slid 2.7 m down): with crash.fires_at_wreck on, a fire lies where the ground round it is no steeper than this, or its wood does not stay. STAND-IN
            public static float FireOffPieceLoM = 3f, FireOffPieceHiM = 5f; // CRASH-FIRES-1 (Lead 12-30, from the director's words): with crash.fires_at_wreck on, a fire stands this far off the piece it belongs to
            public static float ForestFanDeg = 90f; // CRASH-FOREST-SIDE-1 (stand-in): with crash.forest_side on, the first place tried lies within this fan, half each side of the line from the start centre to the dead forest's middle
            public static float WakeLandDeg = 25f;           // GUARD (director 12-29, stand-in): the site search takes land under the wake place (his place, its three fires, the pile) up to this steep; the crash cuts a shelf there
            public static float ShelfFromDeg = 10f, ShelfTiltDeg = 3f, ShelfSpareM = 1.5f, ShelfFillM = 0.6f; // THE SHELF (stand-ins): cut when the land under the pile or the near fire is steeper than the first; it leans at most the second; it holds the pile and the near fire with this much to spare; it is raised over the land by at most the last, sloping down from the bed's edge where more would be needed
            public static float OpenRiseM = 5f, OpenRiseFarM = 20f; // CLEAR-GROUND-1 (stand-ins, crash.open_rise_m and crash.open_rise_far_m): with crash.clear_ground on, the bare land straight out of the wake hull's open end rises at most the first over his floor within the second
            public static float DriftHours = 3f, DriftWindMs = 12f, DriftMaxShare = 3f, DriftMarginM = 40f, DriftEdgeM = 10f, DriftWallEaseM = 1.5f, DriftFireClearM = 2.5f, DriftWayHalfM = 1.5f, DriftFloorShare = 0.6f; /* the snow thins to nothing over DriftWallEaseM toward a piece; within DriftFireClearM of a fire and DriftWayHalfM of his way out of the wake hull no drift builds (the even cover at most) */ // SNOW LIE (layer 6, stand-ins): the one wind works this long at this speed on the shaped land with the pieces standing on it; a drift is at most this many times the even cover; the patch reaches this far past the pieces and eases to the even cover over its last metres. No snow lies under a piece.
            public static float TornFromM = 0.25f, TornFromDeg = 0f, TornDeepM = 0.6f, TornBuryShare = 1.6f, TornBareDeg = 16f, TornDustShare = 0.45f; /* 5b second pass: the lean no longer counts (gouge floors and bank tops are torn too); a drift of TornBuryShare times the even cover or more buries torn ground */ // TORN GROUND (layer 5b, stand-ins): land the crash moved this much and leaning this much lies bare (no snow); rock from the third, torn earth under it; a cut this deep is bare whatever its lean
            public static float FaceSteepDeg = 35f;          // GUARD (Lead's stand-in): the steepest face the crash may make; a bank, bed or own gouge widens its soft rim until it is under this
            public static float RimWidestM = 10f;            // the widest a soft rim may grow for that (stand-in)
            public static float SinkM = 0.25f;               // every walk-in hull, inside Art's limits (10 to 40 cm; Mid 35)
            public static float OffFlatM = 60f, OffFlatSpareM = 10f, FirstPlaceLoM = 100f, FirstPlaceHiM = 150f; // LAND-12K-1 only (Lead 12-29: the site is NOT centred on the flat start circle): the wake place lies wholly this far off the start centre plus the spare; the seed picks the first place between the last two, on any bearing. 0 = the rule as on today's land (stand-ins)
            public static float WaterMarginM = 10f;          // STAND-IN: the whole outline of the crash (pieces, shaped land, the fires and pile at the hull) keeps this far from any water
            public static float EvenLastM = 12f;             // STAND-IN: where no place is even enough the limit rises by half metres to this at most
            public static float TiltShare = 0.7f;            // a hull leans with the land up to this share of Art's limit
        }
        public sealed class Put
        {
            public string Name; public CrashPieces.Facts F; public Vector2 At; public float Yaw, Sink, PivotY, PitchDeg; public bool Wake, WalkIn; public float S, SideM, TurnDeg; // S: m up the line; SideM: m right of it; TurnDeg: off the line's heading there
            public float GougeM, GougeDeep; public bool Burnt; // its own gouge behind it: how long, how deep at the piece; burnt ground along it
            public CrashPieces.SideFacts Side; // not null: it lies on a side (Art's model <Name>_Side, turned Side.RollDeg about its length)
            public Vector2 OpenAt => W(Side.Open); public Vector2 OpenOut => F.World(Side.Length, Vector2.zero, Yaw).normalized; public Vector2 G0 => At + new Vector2(Fwd.y, -Fwd.x) * F.GougeMid; // the middle of its open end, the way out of it; where its own gouge ends
            public Vector3 BedA, BedB; public Vector2 Axis; // the bed it stands on (walk-in hulls and the hull slice): its two ends with their heights, and its long axis
            public Vector2 W(Vector3 local) => F.World(local, At, Yaw);
            public Vector2 Fwd => F.World(F.Slide, Vector2.zero, Yaw).normalized;
            public Vector2 Centre { get { var f = Fwd; return At + f * ((F.AlongLo + F.AlongHi) * 0.5f) + new Vector2(f.y, -f.x) * ((F.AcrossLo + F.AcrossHi) * 0.5f); } }
            public float Rad => 0.5f * Mathf.Sqrt((F.AlongHi - F.AlongLo) * (F.AlongHi - F.AlongLo) + (F.AcrossHi - F.AcrossLo) * (F.AcrossHi - F.AcrossLo));
            public Vector2 Corner(int e) { var f = Fwd; return At + f * (e < 2 ? F.AlongLo : F.AlongHi) + new Vector2(f.y, -f.x) * (e % 2 == 0 ? F.AcrossLo : F.AcrossHi); }
            public bool Inside(Vector2 p, float margin) { var d = p - At; var f = Fwd; var r = new Vector2(f.y, -f.x); float a = Vector2.Dot(d, f), c = Vector2.Dot(d, r); return a > F.AlongLo - margin && a < F.AlongHi + margin && c > F.AcrossLo - margin && c < F.AcrossHi + margin; }
        }
        public struct FirePlace { public string Kind, Name; public bool AtWake; public Vector2 At; public float MovedM; }
        // what the seed rolled: the slide's angle off the wind, the line's shape (0 straight, 1 curved, 2 broken fan), its bend, the two gaps, which hull lies far
        public float OffWindDeg = float.NaN, RolledOffWindDeg, BendDeg, Gap1, Gap2, NearS, FarS, LineLen; public int Type, Shape; public string NearHull, FarHull; // Type: 0 slide, 1 broken in the air, 2 tumbled; LineLen: how long the wake hull's own line is
        public static int TypeOf(int seed) { float a = Mathf.Max(0f, R.TypeSlideOdds), b = Mathf.Max(0f, R.TypeBrokenOdds), c = Mathf.Max(0f, R.TypeTumbledOdds), u = H01(seed, 40, 20) * (a + b + c); return u < a ? 0 : u < a + b ? 1 : 2; }
        public int Seed; public float WindToward, SlideDeg; public Vector2 Site, Up, Slide, UpSlide, RightUp, Stand, HullFire, OpenEdge, Pile; public float ShiftUpM, ShiftRightM;
        public readonly List<Put> Puts = new List<Put>(); public readonly List<FirePlace> Fires = new List<FirePlace>(); public readonly List<LandStamp> Stamps = new List<LandStamp>(); public readonly List<string> Notes = new List<string>();
        public readonly List<(Vector2 a, Vector2 b, float foot)> Banks = new List<(Vector2, Vector2, float)>();
        public Put WakePut; public bool Ok = true;
        public static CrashLayout Current;
        // LAYER 5: the crash cuts the land. The land's maker calls this before the ground is made, on every Rebuild (a restart makes the same land and the same layout again).
        static readonly System.Action<TerrainGen, Vector3> maker = CutLand;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Hook() { Current = null; LandStamps.Makers.Remove(maker); LandStamps.Makers.Add(maker); LandStamps.Keys.Remove(keyOf); LandStamps.Keys.Add(keyOf); }
        // CRASH-FOREST-SIDE-1 (Lead 12-29, OFF): the seed's first place lies on the dead forest's side. It sets the FIRST place only: on rough or wet land the search may still end on another side. No forest, or today's land = as before
        public static bool ForestSideOn = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-crashAnySide") < 0; /* ON since 12-30: the director's 12-28, the wreck crashes INTO the forest; seed 40 lay outside it, no tree along its lane */ public Vector2 FirstTry; // FirstTry: the first place tried, world xz
        // what the crash's stamps depend on besides the seed and the land: the switches and the rolled odds. Kept land (LAND-KEEP-1) is only taken again when this is the same
        static readonly System.Func<string> keyOf = KeyOf;
        public static void ReadSheet() { R.OwnGougeFullShare = CrashWatchSheet.Early("crash.own_gouge_full_share", R.OwnGougeFullShare); if (FiresAtWreckOn) { R.FireLieDeg = CrashWatchSheet.Early("crash.fire_lie_deg", R.FireLieDeg); R.FireBedDeg = CrashWatchSheet.Early("crash.fire_bed_deg", R.FireBedDeg); } if (ClearGroundOn) { R.OpenRiseM = CrashWatchSheet.Early("crash.open_rise_m", R.OpenRiseM); R.OpenRiseFarM = CrashWatchSheet.Early("crash.open_rise_far_m", R.OpenRiseFarM); } } // the land is cut before the rig loads the sheet
        public static bool FiresAtWreckOn; // CRASH-FIRES-1, off: the fires stand by their rows, up the slide
        static string KeyOf() { var s = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); bool on = CrashWatchRig.SwitchedOn(s) && (!s || s.crashOn), all = CrashWatchRig.RebuildOn(s, false); /* the land's own settings are in the key beside this, so its 12 km switch is not asked here */ if (on) ReadSheet(); return on ? $"crash rebuild{(all ? "" : " on the 12 km land only")} {R.OffFlatM}/{R.OffFlatSpareM}/{R.FirstPlaceLoM}/{R.FirstPlaceHiM}/{R.TypeSlideOdds}/{R.TypeBrokenOdds}/{R.TypeTumbledOdds}/{R.SideLyingOdds}/{R.SideOpenClearM}/{R.SideBedTurnDeg}/{R.SideWingFlatDeg}/{R.DriftHours}/{R.DriftWindMs}/{R.DriftMaxShare}/{R.DriftMarginM}/{R.DriftEdgeM}/{R.DriftWallEaseM}/{R.DriftFireClearM}/{R.DriftWayHalfM}/{R.DriftFloorShare}/{R.TornFromM}/{R.TornFromDeg}/{R.TornBuryShare}/{R.TornBareDeg}/{R.TornDustShare}/{R.TornDeepM}/{R.OwnGougeFullShare}/{R.FireDryM}/{R.EvenLastM}{(GE.Survival.Terrain.LandSide.SeedWind ? "/seed wind" : "")}/{CrashTables.Key("crash_lanes")}/{CrashTables.Key("crash_fires")}/{CrashTables.Key("berms")}/{(s ? s.noTreeM : 0f)}{(ForestSideOn ? $"/forest side {R.ForestFanDeg}" : "")}{(ClearGroundOn ? $"/clear ground {R.OpenRiseM} in {R.OpenRiseFarM}" : "")}{(FiresAtWreckOn ? $"/fires at the wreck {R.FireOffPieceLoM}/{R.FireOffPieceHiM}/{R.FireLieDeg}/{R.FireBedDeg}/{R.FireBedM}/{R.FireBedRimM}" : "")}" : "crash as played"; }
        public CrashLane Lane; // layer 7: null without a forest
        static void CutLand(TerrainGen g, Vector3 site)
        {
            Current = null; var s = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); if (!CrashWatchRig.SwitchedOn(s) || (s && !s.crashOn) || !CrashWatchRig.RebuildOn(s, g.Shape.valley.land12k && g.Shape.valley.fromNet)) { CrashLane.Give(g, null); return; } // the one switch off: the land is not cut, the played crash site stands on it as before
            var camp = Resources.Load<GE.Survival.Camp.CampSettings>("Camp/CampSettings"); // the camp's own numbers when they can be read; its defaults else (36 bearings, 160 m, 25 degrees)
            ReadSheet(); float wind = camp ? WindTowardDeg(g, site, camp.bearings, camp.landLookM, camp.landSteepDeg) : WindTowardDeg(g, site);
            Current = Make(g, site, wind); Current.FireBeds(g); if (Current.Ok && Current.WakePut != null) g.CrashAt = Current.Stand; /* the cold's zero height and the fog's floor are read where he wakes */ Debug.Log($"CW layout: {Current.Describe()} [the land cut with own_gouge_full_share {R.OwnGougeFullShare}]"); Current.Lane = CrashLane.Give(g, Current); /* before the snow's lie: the forest holds more snow */ Dress(g, Current);
        }
        // layers 5b and 6 on a cut land: where the earth lies torn, and the snow's lie
        public static void Dress(TerrainGen g, CrashLayout l)
        {
            if (g.Stamps != null) { g.Stamps.TornFromM = R.TornFromM; g.Stamps.TornFromDeg = R.TornFromDeg; g.Stamps.TornDeepM = R.TornDeepM; g.Stamps.TornBuryShare = R.TornBuryShare; g.Stamps.TornBareDeg = R.TornBareDeg; g.Stamps.TornDustShare = R.TornDustShare; SnowLie(g, l); } /* layer 5b: the cut lies bare; layer 6: the snow's lie */
        }

        // LAYER 6: the snow's lie on the crash site. The world's own born drift (Core/BornDrift: the live drift's rules, the total kept) is run on a patch round the pieces,
        // with each piece standing on the shaped land as a block, under the one wind. Its depth against the even cover is the share the land's snow takes there.
        public static string SnowNote = "";
        static void SnowLie(TerrainGen g, CrashLayout l)
        {
            var st = g.Stamps; SnowNote = ""; if (st == null || l == null || l.Puts.Count == 0 || R.DriftHours <= 0f) return; var sw = System.Diagnostics.Stopwatch.StartNew();
            float xa = float.MaxValue, xb = float.MinValue, za = float.MaxValue, zb = float.MinValue;
            foreach (var p in l.Puts) for (int e = 0; e < 4; e++) { var c = p.Corner(e); xa = Mathf.Min(xa, c.x); xb = Mathf.Max(xb, c.x); za = Mathf.Min(za, c.y); zb = Mathf.Max(zb, c.y); }
            const float cell = 0.5f; xa = Mathf.Floor(xa - R.DriftMarginM); za = Mathf.Floor(za - R.DriftMarginM); int nx = Mathf.CeilToInt((xb + R.DriftMarginM - xa) / cell) + 1, nz = Mathf.CeilToInt((zb + R.DriftMarginM - za) / cell) + 1;
            var ground = new float[nx, nz]; var under = new bool[nx * nz]; var near = new bool[nx * nz]; float cover = g.BornSnowM > 0f ? g.BornSnowM : 0.2f;
            void Row(int j) { for (int i = 0; i < nx; i++)
            {
                float x = xa + i * cell, z = za + j * cell, h = g.Height(x, z); var pt = new Vector2(x, z);
                foreach (var p in l.Puts) if (p.Inside(pt, 0f)) { h += Mathf.Max(0.5f, p.F.YHi - Mathf.Max(0f, p.Sink)); under[j * nx + i] = true; break; }
                if (!under[j * nx + i]) foreach (var p in l.Puts) if (p.Inside(pt, R.DriftWallEaseM)) { near[j * nx + i] = true; break; }
                ground[i, j] = h;
            } }
            if (OneByOne) for (int j = 0; j < nz; j++) Row(j); else Parallel.For(0, nz, Row);
            var depth = GE.Survival.Core.BornDrift.Make(ground, cell, Dir(l.WindToward), R.DriftWindMs, cover, GE.Survival.Core.DriftParams.Default, new GE.Survival.Core.BornDriftSettings { hours = R.DriftHours }, out var rep);
            var share = new float[nx * nz]; float top = 0f; int bare = 0, deep = 0, open = 0;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                int q = j * nx + i; float s = under[q] ? 0f : Mathf.Min(depth[i, j] / cover, R.DriftMaxShare);
                float edge = Mathf.Min(Mathf.Min(i, nx - 1 - i), Mathf.Min(j, nz - 1 - j)) * cell; if (edge < R.DriftEdgeM) s = Mathf.Lerp(1f, s, edge / R.DriftEdgeM);
                if (!under[q] && s > 1f) { var pt = new Vector2(xa + i * cell, za + j * cell); bool keep = SegDist(pt, l.Stand, l.Pile) < R.DriftWayHalfM; if (!keep) foreach (var f in l.Fires) if ((f.At - pt).sqrMagnitude < R.DriftFireClearM * R.DriftFireClearM) { keep = true; break; } if (keep) s = 1f; }
                if (near[q]) s = Mathf.Min(s, 1f) * 0.5f; if (!under[q]) s = Mathf.Max(s, R.DriftFloorShare); /* scoured ground keeps a thin crust: bare ground on the site is torn ground only */
                share[q] = s; if (!under[q]) { open++; top = Mathf.Max(top, s); if (s < 0.1f) bare++; if (s > 2f) deep++; }
            }
            for (int pass = 0; pass < 2; pass++) { var b = (float[])share.Clone(); for (int j = 1; j < nz - 1; j++) for (int i = 1; i < nx - 1; i++) { int q = j * nx + i; if (under[q]) continue; share[q] = (b[q] * 4f + (b[q - 1] + b[q + 1] + b[q - nx] + b[q + nx]) * 2f + b[q - nx - 1] + b[q - nx + 1] + b[q + nx - 1] + b[q + nx + 1]) / 16f; } } // evened: no teeth where a drift meets a wall
            st.SX0 = xa; st.SZ0 = za; st.SCell = cell; st.SNx = nx; st.SNz = nz; st.SShare = share;
            SnowNote = $"the snow's lie: a patch {(nx - 1) * cell:0} by {(nz - 1) * cell:0} m, the wind toward {l.WindToward:0} at {R.DriftWindMs:0} m/s for {R.DriftHours:0.#} h; the even cover {cover * 100f:0} cm; deepest drift {top * cover * 100f:0} cm; scoured bare {100f * bare / Mathf.Max(1, open):0.0}% of the open patch, over twice the cover {100f * deep / Mathf.Max(1, open):0.0}%; {sw.ElapsedMilliseconds} ms";
            Debug.Log("CW layout: " + SnowNote);
        }

        public static Vector2 Dir(float bearingDeg) => new Vector2(Mathf.Sin(bearingDeg * Mathf.Deg2Rad), Mathf.Cos(bearingDeg * Mathf.Deg2Rad));
        public static float Bearing(Vector2 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);
        static float H01(int seed, int k, int salt) { uint h = (uint)(seed * 73856093) ^ (uint)(k * 19349663) ^ (uint)(salt * 83492791); h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; return (h & 0xFFFFFF) / 16777216f; }
        static float Jit(int seed, int k, int salt, float m) => (H01(seed, k, salt) * 2f - 1f) * m;
        static float Sgn(int seed, int k, int salt) => H01(seed, k, salt) < 0.5f ? -1f : 1f;
        public static float RollOffWind(int seed) => Sgn(seed, 40, 8) * Mathf.Lerp(R.SlideOffWindLoDeg, R.SlideOffWindHiDeg, H01(seed, 40, 9));
        // the line the aircraft slid along, s m up from the wake hull's pivot: straight through the wake place, bending only from 10 m up
        public Vector2 PathAt(float s, out Vector2 dir)
        {
            var o = WakePut.At; const float s0 = 10f; dir = UpSlide;
            if (BendDeg == 0f || s <= s0) return o + UpSlide * s;
            float ub = Bearing(UpSlide), t = s0; var p = o + UpSlide * s0;
            while (t < s) { float step = Mathf.Min(1f, s - t); p += Dir(ub + BendDeg * ((t + step * 0.5f - s0) / R.BendOverM)) * step; t += step; }
            dir = Dir(ub + BendDeg * ((s - s0) / R.BendOverM)); return p;
        }
        public Vector2 PathAt(float s, float right) { var p = PathAt(s, out var d); return p + new Vector2(d.y, -d.x) * right; }

        // The snow's wind at the start, from the BARE land: the same reading as the camp's land side (Camp/CampRig.Land), which sets the snow's wind.
        // The wind blows FROM the land side: the best dry, walkable run out from the start site, smoothed over its neighbours.
        public static float WindTowardDeg(TerrainGen g, Vector3 site, int bearings = 36, float lookM = 160f, float steepDeg = 25f)
        {
            int nb = Mathf.Max(8, bearings); var reach = new float[nb];
            for (int b = 0; b < nb; b++)
            {
                float a = b * 2f * Mathf.PI / nb; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var prev = site; float r = 0f;
                for (float m = 2f; m <= lookM; m += 2f)
                {
                    var p = site + d * m; bool wet = g.WaterLevel(p.x, p.z) > g.BareHeight(p.x, p.z) + 0.05f;
                    float dd = Vector2.Distance(new Vector2(prev.x, prev.z), new Vector2(p.x, p.z)); bool steep = dd > 0.01f && Mathf.Atan2(Mathf.Abs(g.BareHeight(p.x, p.z) - g.BareHeight(prev.x, prev.z)), dd) * Mathf.Rad2Deg > steepDeg;
                    if (wet || steep) break; r = m; prev = p;
                }
                reach[b] = r;
            }
            int best = GE.Survival.Terrain.LandSide.Best(g, reach); // one pick for the camp and the crash
            return Mathf.Repeat(best * 360f / nb + 180f, 360f);
        }

        // Where the crash lies. On wet or rough land the whole site moves and the slide may turn inside its range: the unmoved place when it is dry and even enough, else the places round it are tried from the nearest outward.
        // The search stops SearchPastM beyond the first ring that holds a good place. The middle of the wake hull's line sits on the start site, so a line turned clockwise and one turned anticlockwise get the same ground to try.
        public const float SearchM = 200f, SearchStepM = 10f, EvenEnoughM = 9f, SearchPastM = 30f, GridSlackM = 1.5f; public float RoughM, EvenM = EvenEnoughM; // EvenM: the unevenness this place was allowed
        // EVERY SEED MUST PLACE (12-30, seeds 32 and 91: the least uneven place there is just over 9 m): only when no place is even enough, the limit goes up by half metres to R.EvenLastM and the first that gives a place is taken
        [System.ThreadStatic] static bool nearWide;
        // SEARCH-FAST-1 (31 Dec, seed 91: 153 s and no place). Two savings that cannot change which place is taken: a place over the limit with its hulls alone is dropped before its small pieces are laid (each hull only
        // adds unevenness); and the repeats with a higher limit remember every place tried: one that failed for another reason stays failed, one too uneven is laid again only when the limit reaches it. false = the search as it was (the test compares both)
        public static bool FastSearch = true; [System.ThreadStatic] static Dictionary<(float up, float right, float turn), float> tried; const float Dead = float.MaxValue; float tooRough; bool full;
        public static CrashLayout Make(TerrainGen g, Vector3 site, float windToward, float searchM = SearchM)
        {
            var full = CrashFullForest.Make(g, site, windToward, searchM); if (full != null) return full; // FULL-FOREST-1: with land.start_low only; off = null, nothing else runs
            var sw = System.Diagnostics.Stopwatch.StartNew(); var l = MakeAt(g, site, windToward, searchM, EvenEnoughM, out _);
            if (l.Ok) return l;
            try
            {   // refused: first the next hull a little further up the slide, so its bank keeps off the wake place's second fire (seeds 32, 91: that alone refused every place); then rougher ground, by half metres
                nearWide = true; tried = FastSearch ? new Dictionary<(float up, float right, float turn), float>() : null; CrashLayout last = null;
                for (float even = EvenEnoughM; even <= R.EvenLastM + 0.01f; even += 0.5f) { var m = MakeAt(g, site, windToward, searchM, even, out _); if (m.Ok) { m.Notes.Add($"refused at first: the next hull set {m.NearS:0.0} m up the slide{(even > EvenEnoughM ? $", and no place within {EvenEnoughM:0.0} m of unevenness: taken at {m.RoughM:0.0} m, the limit raised to {even:0.0}" : "")}"); return m; } last = m; }
                if (last != null) l.Notes.AddRange(last.Notes.FindAll(x => x.StartsWith("REFUSED: no place")));
            }
            finally { nearWide = false; tried = null; }
            Debug.LogWarning($"CW crash: SEED {g.Seed} HAS NO CRASH PLACE, said after {sw.Elapsed.TotalSeconds:0.0} s; {string.Join("; ", l.Notes)}");
            return l;
        }
        // FOREST-GEO-1 (switch land.biomes_by_land): the start lies deep in a forest whose shape follows the land, so its middle and width say nothing. There the crash asks only for the forest itself: he wakes in it and the nose lies in it
        public static float ForestShareLeast = 0.5f; public static bool ByShare(TerrainGen g) => ForestSideOn && LandGeo.On && g.Shape.valley.land12k && g.Valley?.Forest != null;
        // START-WAIT-1 (31 Dec, seed 2: 6 s of the start): one try does not touch another, so the tries of the search are worked out side by side, a batch at a time, and then judged one by one in the old order. The place taken is
        // the same by the way it is made. OneByOne = the search as it was (the proof compares both, never in the game). A try only reads: the models and the tables are read here first, as Unity reads a model on the main thread only
        public static bool OneByOne; const int Batch = 48;
        static bool ReadFirst() { TableReader.Get("crash_fires"); TableReader.Get("berms"); foreach (var r in CrashPieces.All) if (CrashPieces.FactsOf(r.Name) == null) return false; return true; }
        static CrashLayout MakeAt(TerrainGen g, Vector3 site, float windToward, float searchM, float even, out float leastRough)
        {
            CrashLayout best = null; float bestCost = float.MaxValue; int n = Mathf.RoundToInt(searchM / SearchStepM);
            float roll = RollOffWind(g.Seed); var turns = new List<float> { roll };
            for (float a = R.SlideOffWindLoDeg; a <= R.SlideOffWindHiDeg + 0.01f; a += R.TurnStepDeg) { if (Mathf.Abs(a - roll) > 1f) turns.Add(a); if (Mathf.Abs(-a - roll) > 1f) turns.Add(-a); }
            // THE 12 KM LAND: its start centre is a level dry circle on every seed, kept for a home. There the search begins at a place the seed picks off that circle, and no place on the circle is taken.
            bool off = R.OffFlatM > 0f && g.Shape.valley.land12k && g.Shape.valley.fromNet; float up0 = 0f, right0 = 0f;
            if (off) { float b0 = (ForestSideOn && g.Valley?.Forest != null && !ByShare(g) ? Bearing(g.Valley.Forest.Centre - new Vector2(site.x, site.z)) + (H01(g.Seed, 40, 30) - 0.5f) * R.ForestFanDeg : 360f * H01(g.Seed, 40, 30)) - windToward - 180f, m0 = Mathf.Lerp(R.FirstPlaceLoM, R.FirstPlaceHiM, H01(g.Seed, 40, 31)); up0 = m0 * Mathf.Cos(b0 * Mathf.Deg2Rad); right0 = m0 * Mathf.Sin(b0 * Mathf.Deg2Rad); }
            var first = Plan(g, site, windToward, up0, right0, roll, false, 0, even, true); leastRough = float.MaxValue;
            if (off ? first.RoughM <= even && first.OffFlat(g) : !first.Ok || first.RoughM <= even) best = first;
            else
            {
                // EVENNESS BEFORE NEARNESS (Lead 12-28): only a place that is dry by the true shape AND even enough is taken; among those, the least uneven, with a small cost for moving and for turning off the seed's own angle
                var places = new List<(float far, float up, float right)>();
                if (!off) for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++) { float up = j * SearchStepM, right = i * SearchStepM, far = Mathf.Sqrt(up * up + right * right); if (far <= searchM + 0.5f) places.Add((far, up, right)); }
                // off the circle: far is measured from the seed's first place; the 200 m stay round the start centre
                if (off) for (int j = -2 * n; j <= 2 * n; j++) for (int i = -2 * n; i <= 2 * n; i++) { float du = j * SearchStepM, dr = i * SearchStepM, up = up0 + du, right = right0 + dr, c = Mathf.Sqrt(up * up + right * right); if (c <= searchM + 0.5f && c >= R.OffFlatM) places.Add((Mathf.Sqrt(du * du + dr * dr), up, right)); }
                places.Sort((a, b) => a.far != b.far ? a.far.CompareTo(b.far) : a.up != b.up ? a.up.CompareTo(b.up) : a.right.CompareTo(b.right));
                float stopAt = float.MaxValue;
                float least = leastRough; var memo = tried; bool wide = nearWide; // both are kept per thread: the side tries get them handed in
                bool Known((float far, float up, float right) pl, float turn, out float was) { was = 0f; return memo != null && memo.TryGetValue((pl.up, pl.right, turn), out was) && was > even; } // SEARCH-FAST-1: tried at a lower limit and still out
                void Judge(CrashLayout l, (float far, float up, float right) pl, float turn)
                {
                    if (l == null) { if (Known(pl, turn, out float was) && was < least) least = was; return; }
                    if (l.RoughM < least) least = l.RoughM; if (l.RoughM > even || (off && !l.OffFlat(g))) { if (memo != null) memo[(pl.up, pl.right, turn)] = l.RoughM > even ? l.RoughM : Dead; return; }
                    float cost = l.RoughM + 0.05f * pl.far + R.TurnCostPerDeg * Mathf.Abs(turn - roll); if (cost < bestCost) { bestCost = cost; best = l; } stopAt = Mathf.Min(stopAt, pl.far + SearchPastM);
                }
                if (OneByOne || !ReadFirst())
                {
                    foreach (var pl in places) { if (pl.far > stopAt) break; foreach (float turn in turns) if (pl.far != 0f || turn != roll) Judge(Known(pl, turn, out _) ? null : Plan(g, site, windToward, pl.up, pl.right, turn, false, 0, even), pl, turn); }
                }
                else
                {
                    var tries = new List<((float far, float up, float right) pl, float turn)>(); foreach (var pl in places) foreach (float turn in turns) if (pl.far != 0f || turn != roll) tries.Add((pl, turn));
                    if (g.Stamps == null) g.Stamps = new LandStamps(); WaterField.For(g, new Vector2(site.x, site.z)); // both are made once, before the tries share them
                    var got = new CrashLayout[Batch];
                    for (int from = 0; from < tries.Count && tries[from].pl.far <= stopAt; from += Batch)
                    {
                        int many = Mathf.Min(Batch, tries.Count - from), at = from; float stop = stopAt;
                        Parallel.For(0, many, k =>
                        {
                            var t = tries[at + k]; got[k] = null; if (t.pl.far > stop || Known(t.pl, t.turn, out _)) return;
                            bool was = nearWide; nearWide = wide; try { got[k] = Plan(g, site, windToward, t.pl.up, t.pl.right, t.turn, false, 0, even); } finally { nearWide = was; }
                        });
                        for (int k = 0; k < many && tries[from + k].pl.far <= stopAt; k++) Judge(got[k], tries[from + k].pl, tries[from + k].turn);
                    }
                }
                leastRough = least;
                if (best == null) { best = first; best.Ok = false; best.Notes.Add($"REFUSED: no place within {searchM:0} m of the start is both {R.WaterMarginM:0} m clear of water and even enough ({even:0.0} m); {(leastRough == float.MaxValue ? "no place there is clear of water at all" : $"the least uneven place has at least {leastRough:0.0} m")}"); }
            }
            // CLEAR-GROUND-1: today's place is kept whole when it passes; only when it does not is the search made again with the rule as one more guard, on rougher ground by half metres if it must. No clear place at all: today's place, said aloud (every seed must place)
            if (ClearGroundOn && off && !needClear && best.Ok && best.RiseOut(g) > R.OpenRiseM)
            {
                float rise = best.RiseOut(g); CrashLayout c = null; try { needClear = true; for (float e = even; (c == null || !c.Ok) && e <= R.EvenLastM + 0.01f; e += 0.5f) c = MakeAt(g, site, windToward, searchM, e, out _); } finally { needClear = false; }
                if (c.Ok) { c.Notes.Add($"CLEAR GROUND: the first place ({best.Stand.x:0.0}, {best.Stand.y:0.0}) faced land rising {rise:0.0} m within {R.OpenRiseFarM:0} m of the open end (at most {R.OpenRiseM:0.#}); moved to where it rises {c.RiseOut(g):0.0} m, evenness limit {c.EvenM:0.0} m"); return c; }
                best.Notes.Add($"CLEAR GROUND: NO PLACE has clear ground before the open end; the land rises {rise:0.0} m there (at most {R.OpenRiseM:0.#})"); Debug.LogError($"CW crash: seed {g.Seed} has no place with clear ground before the open end; the first place is kept");
            }
            // SIDE-LYING never moves the site: the place is found with every hull upright; then, at that place, the rolled hulls are laid on their sides (both, else one alone). If the place does not hold that way they lie upright.
            if (best.Ok && best.SideWanted > 0)
                foreach (int mask in new[] { 3, 1, 2 }) { var sl = Plan(g, site, windToward, best.ShiftUpM, best.ShiftRightM, best.OffWindDeg, false, mask, even); if (sl.Ok && sl.RoughM <= even && sl.SideLaid > 0 && (!off || sl.OffFlat(g))) { best = sl; break; } }
            best.FirstTry = first.Site + first.Up * up0 + new Vector2(first.Up.y, -first.Up.x) * right0; return best.Finish(g);
        }
        // a reading for a refused seed (CwLandCompare -cwWhy): every place out to searchM round the start centre, off the circle, and what stops it. Nothing is cut or taken
        public static string Why(TerrainGen g, Vector3 site, float windToward, float searchM)
        {
            int n = Mathf.RoundToInt(searchM / SearchStepM), all = 0, wet = 0, rough = 0, lean = 0, near = 0, good = 0; float least = 999f, leastC = 0f, nearest = 9999f; var by = new int[6]; string low = "";
            for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
            {
                float up = j * SearchStepM, right = i * SearchStepM, c = Mathf.Sqrt(up * up + right * right); if (c > searchM + 0.5f || c < R.OffFlatM) continue;
                for (float turn = -R.SlideOffWindHiDeg; turn <= R.SlideOffWindHiDeg + 0.01f; turn += R.TurnStepDeg)
                {
                    if (Mathf.Abs(turn) < R.SlideOffWindLoDeg - 0.01f) continue; all++; var l = Plan(g, site, windToward, up, right, turn); if (l.RoughM > 1e6f) { wet++; continue; }
                    bool off = l.OffFlat(g); if (l.RoughM > EvenEnoughM) { rough++; if (off) { for (int k = 0; k < 6; k++) if (l.RoughM <= 9.5f + k * 0.5f) by[k]++; if (l.RoughM < least) { least = l.RoughM; leastC = c; } } continue; }
                    if (off) { good++; nearest = Mathf.Min(nearest, c); if (low.Length < 200) low += $" {c:0} m out {l.RoughM:0.0};"; } else { bool onC = false; foreach (var k in l.Kernel()) if (Vector2.Distance(k, l.Site) < R.OffFlatM + R.OffFlatSpareM) onC = true; if (onC) near++; else lean++; }
                }
            }
            Refusals = new Dictionary<string, int>(); string why = ""; nearWide = true; // counted with the next hull set clear of the second fire
            try
            {
                for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
                {
                    float up = j * SearchStepM, right = i * SearchStepM, c = Mathf.Sqrt(up * up + right * right); if (c > searchM + 0.5f || c < R.OffFlatM) continue;
                    for (float turn = -R.SlideOffWindHiDeg; turn <= R.SlideOffWindHiDeg + 0.01f; turn += R.TurnStepDeg) if (Mathf.Abs(turn) >= R.SlideOffWindLoDeg - 0.01f) Plan(g, site, windToward, up, right, turn, false, 0, R.EvenLastM);
                }
                foreach (var kv in Refusals) why += $" [{kv.Value} x {kv.Key}]";
            }
            finally { Refusals = null; nearWide = false; }
            return $"out to {searchM:0} m: {all} places and turns; water, or a guard fails {wet}; over {EvenEnoughM:0} m uneven {rough}; even but he would wake on the start circle {near}; even but a piece on land over {R.WakeLandDeg:0} deg {lean}; GOOD {good}{(good > 0 ? $", the nearest {nearest:0} m out:{low}" : "")}; too uneven only, the least {least:0.00} m at {leastC:0} m out; would pass (evenness) at 9.5 / 10 / 10.5 / 11 / 11.5 / 12 m: {string.Join(" / ", by)}; the guards at {R.EvenLastM:0} m:{why}";
        }
        // the whole wake place (his place, its fires, the pile) lies off the flat start circle, with the spare; and no piece lies on land over WakeLandDeg (the site is on land up to 25 degrees)
        // CLEAR-GROUND-1 (Lead 12-31, seed 4: the open end faced a slope of 25 degrees, and the shelf's cut stood before it as a bank of 5 m). Switch crash.clear_ground, OFF: the place search never asks what lies before the open end. The 12 km land only, like OffFlat
        public static bool ClearGroundOn; [System.ThreadStatic] static bool needClear; // needClear: this search asks for it. Read only by OffFlat, which the search asks on its own thread (Judge): the tries at its side need not know it
        /// <summary>how high the bare land, straight out of the wake hull's open end, stands over his floor at the most</summary>
        public float RiseOut(TerrainGen g)
        {
            Vector2 a = new Vector2(WakePut.BedA.x, WakePut.BedA.z), ab = new Vector2(WakePut.BedB.x, WakePut.BedB.z) - a; float len = ab.sqrMagnitude, floor = len > 1e-4f ? Mathf.LerpUnclamped(WakePut.BedA.y, WakePut.BedB.y, Vector2.Dot(Stand - a, ab) / len) : WakePut.BedA.y, most = float.MinValue;
            for (float m = 1f; m <= R.OpenRiseFarM + 0.01f; m += 1f) { var p = OpenEdge + UpSlide * m; most = Mathf.Max(most, g.BareHeight(p.x, p.y) - floor); } return most;
        }
        bool OffFlat(TerrainGen g) { if (needClear && RiseOut(g) > R.OpenRiseM) return false; foreach (var p in Puts) { var c = p.Centre; float gx = (g.BareHeight(c.x + 2f, c.y) - g.BareHeight(c.x - 2f, c.y)) * 0.25f, gz = (g.BareHeight(c.x, c.y + 2f) - g.BareHeight(c.x, c.y - 2f)) * 0.25f; if (Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg > R.WakeLandDeg) return false; } /* the bare land, before the cut */ foreach (var k in Kernel()) if (Vector2.Distance(k, Site) < R.OffFlatM + R.OffFlatSpareM) return false; return true; }
        public CrashLayout Finish(TerrainGen g) { if (Ok && WakePut != null) FarFireWay(); Cut(g); Check(g); return this; }
        // which guard refuses the places that are even enough (CwLandCompare -cwWhy): null = not counted
        public static Dictionary<string, int> Refusals; static void Tally(string s) { Refusals.TryGetValue(s, out int n); Refusals[s] = n + 1; }
        // one candidate place: the pieces and fires placed, the stamps and fire moves worked out WITHOUT touching the land, so its true shape is known before anything is cut
        static CrashLayout Plan(TerrainGen g, Vector3 site, float windToward, float up, float right, float offWind, bool measure = false, int sideMask = 0, float even = EvenEnoughM, bool full = false)
        {
            var l = new CrashLayout { sideMask = sideMask, EvenM = even, Seed = g.Seed, WindToward = windToward, Site = new Vector2(site.x, site.z), ShiftUpM = up, ShiftRightM = right, OffWindDeg = offWind, RolledOffWindDeg = RollOffWind(g.Seed), measuring = measure, full = full || measure || sideMask != 0 || Refusals != null || !FastSearch };
            l.Water = WaterField.For(g, l.Site); bool dry = l.Place(g); l.RoughM = float.MaxValue; if (l.tooRough > 0f) { l.RoughM = l.tooRough; return l; }
            if (!l.Ok || l.WakePut == null || (!dry && !measure)) return l; // a piece or fire stands in water, or a fallen hull found no ground: nothing more to work out
            float rough = l.Rough(g); if (rough > even && !measure) { l.RoughM = rough; return l; } // too uneven: never taken, so its shape is not worked out
            int notes = l.Notes.Count; l.planOnly = true; l.Cut(g); l.planOnly = false; l.MoveFires(); l.Outline(); l.ShapeToWaterM = l.ShapeClear();
            bool ok = dry && l.ShapeToWaterM >= R.WaterMarginM + GridSlackM;
            if (Refusals != null && !measure) Tally(dry ? $"even enough, the finished shape {(ok ? "dry" : "under the water margin")}" : "wet");
            if (ok && !measure) { int c0 = l.Notes.Count; l.Check(g); if (!l.Ok) { ok = false; l.Ok = true; if (Refusals != null) for (int k = c0; k < l.Notes.Count; k++) Tally(System.Text.RegularExpressions.Regex.Replace(l.Notes[k], "[0-9]+[.][0-9]", "n")); } else if (Refusals != null) Tally("PASSES EVERY GUARD"); } // a place whose guards fail is never taken
            if (!measure) { l.Stamps.Clear(); l.Banks.Clear(); } l.Notes.RemoveRange(notes, l.Notes.Count - notes); // a measured layout (the maps' old place) keeps its stamps to be drawn; it is never cut into the land
            if (ok) l.RoughM = rough; return l;
        }
        // the crash at the start site with no move, not cut into the land: what the search began from (the layer maps draw it as the old place)
        public static CrashLayout Unmoved(TerrainGen g, Vector3 site, float windToward) => Plan(g, site, windToward, 0f, 0f, RollOffWind(g.Seed), true);
        // How far each point of the BARE land is from water, on a 2 m grid round the start site: read once per seed, so a candidate place is tested by look-ups.
        public sealed class WaterField
        {
            public const float Cell = 2f; readonly float x0, z0; readonly int n; readonly float[] d;
            static WaterField last; static TerrainGen lastG; static Vector2 lastC;
            public static WaterField For(TerrainGen g, Vector2 c, float half = 480f) { if (last == null || lastG != g || lastC != c) { last = new WaterField(g, c, half); lastG = g; lastC = c; } return last; }
            WaterField(TerrainGen g, Vector2 c, float half)
            {
                n = Mathf.CeilToInt(2f * half / Cell) + 1; x0 = c.x - half; z0 = c.y - half; d = new float[n * n]; const float Inf = 1e7f;
                void Row(int j) { for (int i = 0; i < n; i++) { float x = x0 + i * Cell, z = z0 + j * Cell; d[j * n + i] = g.WaterLevel(x, z) > g.BareHeight(x, z) + 0.05f ? 0f : Inf; } } if (OneByOne) for (int j = 0; j < n; j++) Row(j); else Parallel.For(0, n, Row);
                // the exact distance to the nearest wet cell: along the rows, then down the columns
                var f = new float[n]; var o = new float[n]; var v = new int[n]; var zz = new float[n + 1];
                void Line(int start, int step)
                {
                    for (int q = 0; q < n; q++) f[q] = d[start + q * step];
                    int k = 0; v[0] = 0; zz[0] = float.NegativeInfinity; zz[1] = float.PositiveInfinity;
                    for (int q = 1; q < n; q++)
                    {
                        float s = ((f[q] + q * q) - (f[v[k]] + v[k] * v[k])) / (2f * q - 2f * v[k]);
                        while (s <= zz[k]) { k--; s = ((f[q] + q * q) - (f[v[k]] + v[k] * v[k])) / (2f * q - 2f * v[k]); }
                        k++; v[k] = q; zz[k] = s; zz[k + 1] = float.PositiveInfinity;
                    }
                    k = 0; for (int q = 0; q < n; q++) { while (zz[k + 1] < q) k++; o[q] = (q - v[k]) * (q - v[k]) + f[v[k]]; }
                    for (int q = 0; q < n; q++) d[start + q * step] = o[q];
                }
                for (int j = 0; j < n; j++) Line(j * n, 1);
                for (int i = 0; i < n; i++) Line(i, n);
                for (int q = 0; q < d.Length; q++) d[q] = Mathf.Sqrt(d[q]) * Cell;
            }
            // m to the nearest water; 0 outside the field
            public float At(Vector2 p) { int i = Mathf.RoundToInt((p.x - x0) / Cell), j = Mathf.RoundToInt((p.y - z0) / Cell); return i < 0 || j < 0 || i >= n || j >= n ? 0f : d[j * n + i]; }
        }
        public WaterField Water; bool measuring;
        // The site in the slide's frame, from the wake hull's pivot (A = m up the slide, C = m right of it). Box = the eight pieces + 5 m (the first outline).
        // Out = what the crash really takes up: the pieces, every stamp out to the end of its rim, the hull fire, the two near fires and the pile (1 m each). The far fire and the middle ring are outside it.
        public float BoxA0, BoxA1, BoxC0, BoxC1, OutA0, OutA1, OutC0, OutC1; bool planOnly;
        public Vector2 InFrame(Vector2 w) { var d = w - WakePut.At; return new Vector2(Vector2.Dot(d, UpSlide), Vector2.Dot(d, RightUp)); }
        public Vector2 FromFrame(float a, float c) => WakePut.At + UpSlide * a + RightUp * c;
        void Grow(Vector2 w, float r) { var q = InFrame(w); OutA0 = Mathf.Min(OutA0, q.x - r); OutA1 = Mathf.Max(OutA1, q.x + r); OutC0 = Mathf.Min(OutC0, q.y - r); OutC1 = Mathf.Max(OutC1, q.y + r); }
        void Outline()
        {
            OutA0 = OutC0 = float.MaxValue; OutA1 = OutC1 = float.MinValue;
            foreach (var p in Puts) for (int e = 0; e < 4; e++) Grow(p.Corner(e), 0f);
            BoxA0 = OutA0 - 5f; BoxA1 = OutA1 + 5f; BoxC0 = OutC0 - 5f; BoxC1 = OutC1 + 5f;
            foreach (var s in Stamps) { float r = s.HalfWidth + Mathf.Max(s.Rim, 0f); Grow(s.A, r); Grow(s.B, r); }
            foreach (var f in Fires) if (f.Kind == "hull" || f.Kind == "near" || f.Kind == "second") Grow(f.At, 1f);
            Grow(Pile, 1f);
        }
        // THE TRUE SHAPE (Lead 12-28): how far a point is from what the crash really takes up: each piece's box, each stamp to the end of its rim, the wake place's fires and pile (1 m each). Under 0 = inside.
        public float ShapeDist(Vector2 w)
        {
            float best = float.MaxValue;
            foreach (var s in Stamps) best = Mathf.Min(best, SegDist(w, s.A, s.B) - s.HalfWidth - Mathf.Max(s.Rim, 0f));
            foreach (var p in Puts) { var d = w - p.At; var f = p.Fwd; float a = Vector2.Dot(d, f), c = Vector2.Dot(d, new Vector2(f.y, -f.x)); float da = Mathf.Max(p.F.AlongLo - a, 0f, a - p.F.AlongHi), dc = Mathf.Max(p.F.AcrossLo - c, 0f, c - p.F.AcrossHi); best = Mathf.Min(best, Mathf.Sqrt(da * da + dc * dc)); }
            foreach (var k in Kernel()) best = Mathf.Min(best, Vector2.Distance(w, k) - 1f);
            return best;
        }
        // THE TRUE SHAPE against water (lake, pond or river alike): the least room between any part of the crash and water, read off the water field every 2 m along each stamp and each piece's edge
        public float ShapeToWaterM = -1f;
        float ShapeClear()
        {
            float best = 99f;
            foreach (var s in Stamps) { float reach = s.HalfWidth + Mathf.Max(s.Rim, 0f); int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(s.A, s.B) / 2f)); for (int k = 0; k <= n; k++) best = Mathf.Min(best, Water.At(Vector2.Lerp(s.A, s.B, k / (float)n)) - reach); }
            foreach (var p in Puts) foreach (var q in Edge(p, 2f)) best = Mathf.Min(best, Water.At(q));
            foreach (var k in Kernel()) best = Mathf.Min(best, Water.At(k) - 1f);
            return best;
        }
        // points round a piece's box, at most `step` m apart, and its centre
        static IEnumerable<Vector2> Edge(Put p, float step)
        {
            yield return p.Centre; var c = new[] { p.Corner(0), p.Corner(1), p.Corner(3), p.Corner(2) };
            for (int e = 0; e < 4; e++) { var a = c[e]; var b = c[(e + 1) % 4]; int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / step)); for (int k = 0; k < n; k++) yield return Vector2.Lerp(a, b, k / (float)n); }
        }
        // how uneven the bare land is where the crash would lie, m: the height range under each walk-in hull, and the side lean across the wake hull's line
        float Rough(TerrainGen g)
        {
            float sum = 0f; foreach (var p in Puts) if (p.WalkIn) sum += HullRange(g, p);
            float lean = 0f, end = Type == 0 ? FarS + 20f : LineLen; int k = 0;
            for (float s = -4f; s <= end; s += 8f, k++) { var c = PathAt(s, 0f); var a = PathAt(s, 12f); var b = PathAt(s, -12f); if (!Dry(g, a) || !Dry(g, b) || !Dry(g, c)) return float.MaxValue; lean += Mathf.Abs(g.BareHeight(a.x, a.y) - g.BareHeight(b.x, b.y)); }
            return sum + lean / Mathf.Max(1, k);
        }
        float HullRange(TerrainGen g, Put p)
        {
            var f = p.Fwd; var r = new Vector2(f.y, -f.x); float lo = float.MaxValue, hi = float.MinValue;
            for (int a = 0; a < 3; a++) for (int c = 0; c < 3; c++) { var q = p.At + f * Mathf.Lerp(p.F.LowAlongLo, p.F.LowAlongHi, a * 0.5f) + r * Mathf.Lerp(p.F.LowAcrossLo, p.F.LowAcrossHi, c * 0.5f); float h = g.BareHeight(q.x, q.y); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
            return hi - lo;
        }

        bool Dry(TerrainGen g, Vector2 p) => g.WaterLevel(p.x, p.y) <= g.BareHeight(p.x, p.y) + 0.05f;
        // a piece s m up the line and `right` m beside it, heading the way the line slid there, turned by turnDeg
        Put New(string name, float s, float right, float turnDeg)
        {
            var f = CrashPieces.FactsOf(name); if (f == null) { Ok = false; Notes.Add("REFUSED: piece " + name + " cannot be read"); return null; }
            Vector2 at, d; if (WakePut == null) { at = Vector2.zero; d = UpSlide; } else { at = PathAt(s, out d); at += new Vector2(d.y, -d.x) * right; }
            return new Put { Name = name, F = f, At = at, Yaw = CrashPieces.Facts.YawFor(f.Slide, Dir(Bearing(-d) + turnDeg)), WalkIn = f.Rule.WalkIn, Sink = Mathf.Clamp(R.SinkM, f.Rule.SinkLo, f.Rule.SinkHi), S = s, SideM = right, TurnDeg = turnDeg, GougeM = f.Rule.WalkIn ? 12f : 7f, GougeDeep = f.Rule.WalkIn ? 0.45f : 0.3f };
        }
        // a piece lying free of the line: its middle at `centre`, heading the way it came down
        Put NewAt(string name, Vector2 centre, float headingDeg)
        {
            var f = CrashPieces.FactsOf(name); if (f == null) { Ok = false; Notes.Add("REFUSED: piece " + name + " cannot be read"); return null; }
            var p = new Put { Name = name, F = f, Yaw = CrashPieces.Facts.YawFor(f.Slide, Dir(headingDeg)), WalkIn = f.Rule.WalkIn, Sink = Mathf.Clamp(R.SinkM, f.Rule.SinkLo, f.Rule.SinkHi), GougeM = f.Rule.WalkIn ? 12f : 7f, GougeDeep = f.Rule.WalkIn ? 0.45f : 0.3f };
            MoveTo(p, centre); return p;
        }
        static void MoveTo(Put p, Vector2 centre) { p.At += centre - p.Centre; }
        void Frame(Put p) { var d = p.At - WakePut.At; p.S = Vector2.Dot(d, UpSlide); p.SideM = Vector2.Dot(d, RightUp); p.TurnDeg = Mathf.DeltaAngle(Bearing(Slide), Bearing(p.Fwd)); }
        // two pieces' boxes nearer than `gap`
        static bool Clash(Put a, Put b, float gap) { foreach (var q in Edge(a, 2f)) if (b.Inside(q, gap)) return true; foreach (var q in Edge(b, 2f)) if (a.Inside(q, gap)) return true; return false; }
        // GUARD for a hull lying free of the line: its box keeps `gap` from every piece; its box, its own gouge and the bank ahead of it keep clear of the wake place and of water; no gouge runs through a piece; the land under it is even enough
        bool HullFits(TerrainGen g, Put q, float gap)
        {
            foreach (var p in Puts) if (Clash(p, q, gap)) return false;
            Vector2 ga = q.G0 - q.Fwd * q.GougeM, gb = q.G0; float gw = Mathf.Max(0.5f, q.F.GougeWidth * 0.5f) + R.GougeRimM, m = R.WaterMarginM + GridSlackM;
            var mid = q.W((q.F.DugA + q.F.DugB) * 0.5f); var ahead = q.Fwd * (q.F.LowAlongHi - Vector2.Dot(mid - q.At, q.Fwd) + 1.5f); Vector2 ba = q.W(q.F.DugA) + ahead, bb = q.W(q.F.DugB) + ahead; float br = WidestAhead;
            foreach (var k in Kernel()) if (q.Inside(k, R.KernelClearM) || SegDist(k, ga, gb) < gw + 0.75f || SegDist(k, ba, bb) < br + R.FireOffBankM + 0.25f) return false;
            for (float s = 0f; s <= LineLen; s += 3f) if (q.Inside(PathAt(s, 0f), WakePut.F.GougeWidth * 0.5f + 1f)) return false; // never across the wake hull's own line
            foreach (var p in Puts)
            {
                for (int k = 0; k <= 6; k++) if (p.Inside(Vector2.Lerp(ga, gb, k / 6f), 1f)) return false;
                if (!p.Wake) for (int k = 0; k <= 6; k++) if (q.Inside(Vector2.Lerp(p.At - p.Fwd * p.GougeM, p.At, k / 6f), 1f)) return false;
            }
            foreach (var e in Edge(q, 4f)) if (Water.At(e) < R.BedRimM + m) return false;
            if (Water.At(ga) < gw + m || Water.At((ga + gb) * 0.5f) < gw + m || Water.At(ba) < br + m || Water.At(bb) < br + m) return false;
            if (!DryWalk(WakePut.Centre, q.Centre)) return false;
            // the ground out from a side-lying hull's open end stays clear: of this hull and its bank ahead when another's open end is there, of every piece and bank when it is this one's
            foreach (var p in Puts) if (p.Side != null) for (float k = 0f; k <= R.SideOpenClearM; k += 1f) { var o = p.OpenAt + p.OpenOut * k; if (q.Inside(o, 0.5f) || (q.Side == null && SegDist(o, ba, bb) < 0.6f + SideFalloff * 1.2f)) return false; }
            if (q.Side != null && !SideFits(g, q)) return false;
            return HullRange(g, q) <= R.GroupEvenM;
        }
        // GUARDS for a hull on its side (Art's limits): the land along its length is inside its slope limits, or near enough for its bed to bring it there;
        // the ground its wings go into is near flat, dry and keeps the water margin; out from its open end no piece and no bank
        public string SideWhyNot;
        bool SideFits(TerrainGen g, Put q)
        {
            var sf = q.Side; float lean = SideLean(g, q, out _, out _), pitch = Mathf.Clamp(lean, -sf.Rule.OpenLowerDeg, sf.Rule.OpenHigherDeg);
            if (Mathf.Abs(lean - pitch) > R.SideBedTurnDeg) { SideWhyNot = "the land along it leans too far for its slope limits"; return false; }
            var f = q.Fwd; var rt = new Vector2(f.y, -f.x);
            for (int a = 0; a < 3; a++) for (int c = 0; c < 3; c++)
            {
                var w = q.At + f * Mathf.Lerp(sf.WingAlongLo, sf.WingAlongHi, a * 0.5f) + rt * Mathf.Lerp(sf.WingAcrossLo, sf.WingAcrossHi, c * 0.5f);
                if (Water.At(w) < R.WaterMarginM + GridSlackM) { SideWhyNot = "water too near the ground its wings go into"; return false; }
                float gx = (g.BareHeight(w.x + 1f, w.y) - g.BareHeight(w.x - 1f, w.y)) * 0.5f, gz = (g.BareHeight(w.x, w.y + 1f) - g.BareHeight(w.x, w.y - 1f)) * 0.5f;
                if (Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg > R.SideWingFlatDeg) { SideWhyNot = "the ground its wings go into is too steep"; return false; }
            }
            for (float k = 0f; k <= R.SideOpenClearM; k += 1f)
            {
                var o = q.OpenAt + q.OpenOut * k;
                foreach (var p in Puts) { if (p.Inside(o, 0.5f)) { SideWhyNot = "a piece lies at its open end"; return false; } if (p.WalkIn && p.Side == null) { BankAhead(p, out var ba, out var bb, out float reach); if (SegDist(o, ba, bb) < reach) { SideWhyNot = "a bank lies at its open end"; return false; } } }
                foreach (var kp in Kernel()) if (Vector2.Distance(o, kp) < 1f) { SideWhyNot = "the wake place lies at its open end"; return false; }
            }
            return true;
        }
        // how the bare land leans along a side-lying hull's length, degrees: plus = its open end lies higher. Also the two ends of what lies on the ground.
        float SideLean(TerrainGen g, Put q, out Vector2 closed, out Vector2 open)
        {
            var fq = q.F; var f = q.Fwd; var rt = new Vector2(f.y, -f.x); var e = q.OpenOut; var mid = q.At + f * ((fq.LowAlongLo + fq.LowAlongHi) * 0.5f) + rt * ((fq.LowAcrossLo + fq.LowAcrossHi) * 0.5f);
            float half = 0.5f * Mathf.Max(fq.LowAlongHi - fq.LowAlongLo, fq.LowAcrossHi - fq.LowAcrossLo) - 1.5f; closed = mid - e * half; open = mid + e * half;
            float hc = 0f, ho = 0f; for (int k = 0; k < 9; k++) { float dx = (k % 3 - 1) * 1.5f, dz = (k / 3 - 1) * 1.5f; hc += g.BareHeight(closed.x + dx, closed.y + dz); ho += g.BareHeight(open.x + dx, open.y + dz); }
            return Mathf.Atan2((ho - hc) / 9f, 2f * half) * Mathf.Rad2Deg;
        }
        static float SideFalloff => CrashBerm.Find("side", null, out var s) ? s.Falloff : 0f; // how far a side berm falls away: the room the fires and the free-lying hulls ask for
        // the widest berm any hull pushes ahead of itself: the room a free-lying hull is asked to keep, whichever hull it is
        static float WidestAhead { get { float w = 0f; foreach (var r in TableReader.Get("berms").Rows) if (r.Id.StartsWith("ahead", System.StringComparison.Ordinal)) w = Mathf.Max(w, new CrashBerm.Shape(r).Reach); return w; } }
        // the bank a sliding hull pushed up ahead of its dug-in edge: its two ends and how far it reaches (plain rim)
        void BankAhead(Put p, out Vector2 a, out Vector2 b, out float reach)
        {
            var mid = p.W((p.F.DugA + p.F.DugB) * 0.5f); var ahead = p.Fwd * (p.F.LowAlongHi - Vector2.Dot(mid - p.At, p.Fwd) + 1.5f); 
            a = p.W(p.F.DugA) + ahead; b = p.W(p.F.DugB) + ahead; reach = CrashBerm.Find("ahead", p.Name, out var bs) ? bs.Reach : 0f;
        }
        // a hull laid on a side: Art's model for it, turned; the pivot stands over its bed, so its "sink" is under zero
        bool LaySide(Put q, int side, float roll, float sink)
        {
            var sf = CrashPieces.SideOf(q.Name, side, roll, sink); if (sf == null) return false;
            q.Side = sf; q.F = sf.F; q.Sink = -sf.PivotUpM; return true;
        }
        public readonly List<string> SideNotes = new List<string>(); public int SideWanted, SideLaid; int sideMask; // sideMask: which of the two free hulls may be laid on a side in this try (bit 0, bit 1)
        // BROKEN IN THE AIR and TUMBLED: the two other hulls lie free of the wake hull's line. Each is put where the seed rolled; when that ground is wet, uneven or taken, its own small search tries other bearings and distances inside the same ranges.
        bool Fallen(TerrainGen g, List<string> names)
        {
            float sb = Bearing(Slide), lastHeading = sb; bool broken = Type == 1;
            for (int h = 0; h < 2; h++)
            {
                Put got = null; float bearing = H01(Seed, 60 + h, 1) * 360f, u = H01(Seed, 60 + h, 2), heading;
                if (broken) heading = sb + Jit(Seed, 60 + h, 3, R.BrokenHeadingDeg);
                else
                {
                    float turn = Sgn(Seed, 60 + h, 4) * Mathf.Lerp(R.TumbleTurnLoDeg, R.TumbleTurnHiDeg, H01(Seed, 60 + h, 5)); heading = lastHeading + turn;
                    if (Mathf.Abs(Mathf.DeltaAngle(heading, sb)) < R.TumbleTurnLoDeg && Mathf.Abs(Mathf.DeltaAngle(lastHeading - turn, sb)) >= R.TumbleTurnLoDeg) heading = lastHeading - turn; // also off the wake hull's heading
                }
                var anchor = broken || h == 0 || H01(Seed, 61, 6) < 0.5f ? WakePut : Puts[Puts.Count - 1];
                // SIDE-LYING: a tumbled hull may lie on a side. It is tried on its side at every place first; when no place meets its limits it lies upright, as before. It is never dropped.
                bool rolled = !broken && H01(Seed, 60 + h, 8) < R.SideLyingOdds, wantSide = rolled && (sideMask & (1 << h)) != 0; int sideDown = H01(Seed, 60 + h, 9) < 0.5f ? 0 : 1; string whyNot = null;
                float roll = Mathf.Lerp(CrashPieces.SideRollLo, CrashPieces.SideRollHi, H01(Seed, 60 + h, 10)), sideSink = Mathf.Lerp(CrashPieces.SideSinkLo, CrashPieces.SideSinkHi, H01(Seed, 60 + h, 11));
                if (rolled) SideWanted++;
                for (int pass = wantSide ? 0 : 1; pass < 2 && got == null; pass++)
                for (int n = 0; n < 54 && got == null; n++)
                {
                    int bi = n / 3; float b = bearing + (bi % 2 == 0 ? 1f : -1f) * ((bi + 1) / 2) * 20f, uu = Mathf.Repeat(u + (n % 3) / 3f, 1f);
                    var q = NewAt(names[h], Vector2.zero, heading); if (q == null) return false;
                    if (pass == 0 && !LaySide(q, sideDown, roll, sideSink)) { whyNot = "its side-lying model cannot be read"; break; }
                    SideWhyNot = null;
                    if (broken)
                    {
                        MoveTo(q, WakePut.Centre + Dir(b) * (h == 1 ? Mathf.Lerp(R.BrokenFarLoM, R.BrokenFarHiM, uu) : Mathf.Lerp(R.BrokenNearLoM, R.BrokenNearHiM, uu)));
                        q.GougeM = Mathf.Lerp(R.BrokenGougeLoM, R.BrokenGougeHiM, H01(Seed, 60 + h, 7)); q.Burnt = true;
                        if (h == 1 && Vector2.Distance(q.Centre, Puts[1].Centre) < R.BrokenNearLoM) continue; // the two fallen hulls lie apart from each other too
                    }
                    else
                    {
                        float gap = Mathf.Lerp(R.TumbleGapLoM, R.TumbleGapHiM, uu); q.GougeM = Mathf.Lerp(R.TumbleGougeLoM, R.TumbleGougeHiM, H01(Seed, 60 + h, 7)); q.GougeDeep = R.TumbleGougeDeepM;
                        bool set = false; for (float d = gap; d < gap + 60f && !set; d += 1f) { MoveTo(q, anchor.Centre + Dir(b) * d); set = !Clash(anchor, q, gap); }
                        if (!set) continue;
                    }
                    if (HullFits(g, q, broken ? R.HullClearM : R.TumbleGapLoM)) got = q; else if (pass == 0 && SideWhyNot != null) whyNot = SideWhyNot;
                }
                if (got == null) return false; Frame(got); Puts.Add(got); lastHeading = Bearing(got.Fwd);
                if (got.Side != null) { SideLaid++; SideNotes.Add($"{got.Name} lies on its side, {got.Side.Rule.SideDown} down, roll {Mathf.Abs(got.Side.RollDeg):0}, sunk {got.Side.SinkM * 100f:0} cm"); }
                else if (rolled) SideNotes.Add($"{got.Name} rolled to lie on its side ({CrashPieces.Sides[(names[h] == "Hauler_Tail" ? 2 : 0) + sideDown].SideDown} down) but lies upright: {whyNot ?? (wantSide ? "no place had room for its wider outline" : "the site does not hold with it on its side")}");
            }
            return true;
        }
        // GUARD: the straight walk between two places crosses no water, so nothing that fell free of the line lies over a river or lake from the wake place
        bool DryWalk(Vector2 a, Vector2 b) { int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 2f)); for (int k = 0; k <= n; k++) if (Water.At(Vector2.Lerp(a, b, k / (float)n)) < WaterField.Cell) return false; return true; }
        // a small piece lying free of the line: room from every piece and the wake place, off every gouge, clear of water
        bool SmallFits(Put p)
        {
            if (!Room(p) || !DryWalk(WakePut.Centre, p.Centre) || Water.At(p.Centre) < p.Rad + 2f + R.WaterMarginM + GridSlackM || Water.At(p.At - p.Fwd * p.GougeM) < 3f + R.WaterMarginM + GridSlackM) return false;
            foreach (var h in Puts) if (h.Side != null) for (float k = 0f; k <= R.SideOpenClearM; k += 1f) if (p.Inside(h.OpenAt + h.OpenOut * k, 1f)) return false; // never at a side-lying hull's open end
            foreach (var h in Puts) if (h.WalkIn && !h.Wake && SegDist(p.Centre, h.G0 - h.Fwd * h.GougeM, h.G0) < p.Rad + Mathf.Max(0.5f, h.F.GougeWidth * 0.5f) + R.GougeRimM) return false;
            for (float s = 0f; s <= LineLen; s += 4f) if (Vector2.Distance(p.Centre, PathAt(s, 0f)) < p.Rad + WakePut.F.GougeWidth * 0.5f + R.GougeRimM) return false;
            return true;
        }
        // GUARD: a piece keeps its room from every piece already laid and from the wake place's fires and pile
        bool Room(Put q)
        {
            var c = q.Centre; float r = q.Rad;
            foreach (var p in Puts) if (Vector2.Distance(c, p.Centre) < r + p.Rad + (p.WalkIn || q.WalkIn ? R.HullClearM : R.PieceGapM)) return false;
            foreach (var k in Kernel()) if (Vector2.Distance(c, k) < r + R.KernelClearM) return false;
            return true;
        }
        // ---- the fires, one row each (Tables/crash_fires.csv). A new fire is a new row
        //   from: open_edge  bearing_deg (clockwise of up the slide) and dist_m from the wake hull's open edge. These belong to the wake place: they never move, and the seed is refused if they do not fit. The first two are the near one and the second
        //         line       up_m along the slide's line and right_m off it, each moved up to jitter_m by the seed; goes to dry ground by itself
        //         stand      dist_m from his place up the slide, on the line when it bends; goes to dry ground by itself
        //   name: as the sheet and the settings know it (F1 to F8). kind: what the notes call it. The hull's own fire is a mark on the hull model, no row
        static List<TableRow> FireRows(string from) { var l = new List<TableRow>(); foreach (var r in TableReader.Get("crash_fires").Rows) if (r.Text("from") == from) l.Add(r); return l; }
        void FiresAtWake(float upDeg) { foreach (var r in FireRows("open_edge")) Fires.Add(new FirePlace { Kind = r.Text("kind"), Name = r.Text("name"), AtWake = true, At = OpenEdge + Dir(upDeg + r.Number("bearing_deg")) * r.Number("dist_m") }); }
        // CRASH-FIRES-1: the same fires with the same names (so the same hours and wood), but each belongs to a piece of the wreck. The two other hulls get one each, the far one goes to the outermost piece without a fire,
        // each of the rest to the piece that lies farthest from any fire. The old wake fire is never lit on a rebuilt crash, so it is handed out last and takes no lit one's piece.
        public string[] FireOf; // which piece each fire belongs to, by the fires' order; null: no piece
        void FiresAtPieces()
        {
            var rows = FireRows("line"); int first = Fires.Count, far0 = first + rows.Count; foreach (var r in rows) Fires.Add(new FirePlace { Kind = r.Text("kind"), Name = r.Text("name") }); foreach (var r in FireRows("stand")) Fires.Add(new FirePlace { Kind = r.Text("kind"), Name = r.Text("name") });
            FireOf = new string[Fires.Count]; var free = new List<Put>(); foreach (var p in Puts) if (!p.Wake) free.Add(p); var set = new List<Vector2>(); for (int k = 0; k < first; k++) set.Add(Fires[k].At);
            void Give(int k, Put p)
            {   // a side of the piece picked by the seed; the first of 12 round it that is clear of every piece and of the fires already given
                float a0 = 360f * H01(Seed, 60 + k, 1), off = Mathf.Lerp(R.FireOffPieceLoM, R.FireOffPieceHiM, H01(Seed, 60 + k, 2)); var at = Vector2.zero; bool ok = false;
                for (int n = 0; n < 12 && !ok; n++)
                {
                    var d = Dir(a0 + (n % 2 == 0 ? 1 : -1) * ((n + 1) / 2) * 30f); float m = 0f; while (m < 40f && p.Inside(p.Centre + d * m, off)) m += 0.25f; var q = p.Centre + d * m; ok = Vector2.Distance(q, Pile) >= 4f;
                    foreach (var o in Puts) if (o.Inside(q, 2.5f)) ok = false; foreach (var o in set) if (Vector2.Distance(o, q) < 5f) ok = false; if (ok || n == 0) at = q;
                }
                var f = Fires[k]; f.At = at; Fires[k] = f; FireOf[k] = p.Name; set.Add(at); free.Remove(p);
            }
            Put Best(System.Func<Put, float> of) { Put b = null; float m = float.MinValue; foreach (var p in free) { float v = of(p); if (v > m) { m = v; b = p; } } return b; }
            Put Lonely() => Best(p => { float m = float.MaxValue; foreach (var q in set) m = Mathf.Min(m, Vector2.Distance(q, p.Centre)); return m; });
            var order = new List<int>(); for (int k = first; k < far0; k++) if (Fires[k].Name != UnlitName) order.Add(k); int next = 0;
            foreach (var p in Puts.ToArray()) if (p.WalkIn && !p.Wake && next < order.Count) Give(order[next++], p);
            for (int k = far0; k < Fires.Count && free.Count > 0; k++) Give(k, Best(p => Vector2.Distance(p.Centre, Stand)));
            while (next < order.Count && free.Count > 0) Give(order[next++], Lonely());
            for (int k = first; k < far0; k++) if (Fires[k].Name == UnlitName && free.Count > 0) Give(k, Lonely());
        }
        public const string UnlitName = "F1"; // the fire at the old wake spot (NIGHT-FIX-1: he wakes at the hull, so it is not lit)
        // the nearest place to where it stands that is clear, dry and (when asked) on a dry way from him
        bool FireNear(int k, float outM, System.Func<Vector2, bool> way)
        {
            var c = Fires[k].At; for (float deg = R.FireLieDeg; ; deg = deg < 60f ? deg + 5f : 90f) { // FIRE-LIE-1: the nearest even place; none within outM: the nearest of the least steep
            for (float m = 0f; m <= outM; m += 0.5f) { int n = m == 0f ? 1 : Mathf.CeilToInt(m * 8f); for (int a = 0; a < n; a++) { var q = c + Dir(a * 360f / n) * m; if (!FireClear(k, q) || !FireDry(q) || (way != null && !way(q)) || (deg < 90f && FireSteepDeg(q) > deg)) continue; var f = Fires[k]; f.MovedM += m; f.At = q; Fires[k] = f; return true; } } if (deg >= 90f) return false; }
        }
        /// <summary>The steepest way down or up from a fire's middle to the edge of its wood and a step past it (0.7 and 1.5 m), degrees</summary>
        public float FireSteepDeg(Vector2 p) { if (land == null) return 0f; float h = H(land, p.x, p.y), worst = 0f; for (int i = 0; i < 16; i++) { float m = i < 8 ? 0.7f : 1.5f; var q = p + Dir(i * 45f) * m; worst = Mathf.Max(worst, Mathf.Abs(H(land, q.x, q.y) - h) / m); } return Mathf.Atan(worst) * Mathf.Rad2Deg; }
        /// <summary>FIRE-BED-1: a level bed in the land under every burning wreck fire on a slope. Laid last, when every place is chosen: no piece, fire or find rule of this layout is moved by it. Half cut, half raised round the fire's own height</summary>
        public int FireBeds(TerrainGen g)
        {
            if (!FiresAtWreckOn || !Ok || own == null || land == null) return 0; int n = 0; var deg = new float[Fires.Count]; for (int k = 0; k < Fires.Count; k++) deg[k] = FireSteepDeg(Fires[k].At);
            for (int k = 0; k < Fires.Count; k++)
            {
                var f = Fires[k]; if (f.Kind == "hull" || f.Name == UnlitName || deg[k] <= R.FireBedDeg) continue; float h = H(g, f.At.x, f.At.y); n++;
                Stamp(g, new LandStamp { Name = "bed of fire " + f.Name, Mode = LandStampMode.Level, A = f.At, B = f.At, HalfWidth = R.FireBedM, Rim = R.FireBedRimM, LevelA = h, LevelB = h }); Notes.Add($"fire {f.Name}: a level bed, the ground there sloped {deg[k]:0} degrees");
            }
            return n;
        }
        /// <summary>How far a fire stands from the edge of the piece it belongs to, m; -1: it belongs to none</summary>
        public float FireOffM(int k) { if (FireOf == null || k >= FireOf.Length || FireOf[k] == null) return -1f; foreach (var p in Puts) if (p.Name == FireOf[k]) { float m = 0f; while (m < 60f && !p.Inside(Fires[k].At, m)) m += 0.1f; return m; } return -1f; }
        void FiresAlong()
        {
            if (FiresAtWreckOn) { FiresAtPieces(); return; }
            int k = 0; foreach (var r in FireRows("line")) { float j = r.Number("jitter_m"); Fires.Add(new FirePlace { Kind = r.Text("kind"), Name = r.Text("name"), At = PathAt(r.Number("up_m") + Jit(Seed, 20 + k, 11, j), r.Number("right_m") + Jit(Seed, 20 + k, 13, j)) }); k++; }
            foreach (var r in FireRows("stand"))
            {   // as far from his place as ever; on a curved line it lies on the line, not off beside it
                float m = r.Number("dist_m"); var at = Stand + UpSlide * m; if (Type == 0 && BendDeg != 0f) { float s = m * 0.8f; while (s < m * 1.4f && Vector2.Distance(PathAt(s, 0f), Stand) < m) s += 0.25f; at = PathAt(s, 0f); }
                Fires.Add(new FirePlace { Kind = r.Text("kind"), Name = r.Text("name"), At = at });
            }
        }
        static float WakeFiresReach() { float m = 0f; foreach (var r in FireRows("open_edge")) m = Mathf.Max(m, r.Number("dist_m") * Mathf.Cos(r.Number("bearing_deg") * Mathf.Deg2Rad)); return m; } // up the slide from the open edge
        IEnumerable<Vector2> Kernel() { yield return Stand; yield return Pile; foreach (var f in Fires) if (f.AtWake) yield return f.At; }
        // which pieces, where, which turn; the fire places. True when every piece and fire stands on dry land.
        // THE WAKE KERNEL never moves by seed: he wakes at the same place in the wake hull, its fire, the two near fires and the pile at the same offsets from the hull. All else is rolled from the seed.
        bool Place(TerrainGen g)
        {
            Up = Dir(WindToward + 180f); var rightW = new Vector2(Up.y, -Up.x);
            RolledOffWindDeg = RollOffWind(Seed); if (float.IsNaN(OffWindDeg)) OffWindDeg = RolledOffWindDeg;
            SlideDeg = Mathf.Repeat(WindToward + OffWindDeg, 360f); Slide = Dir(SlideDeg); UpSlide = -Slide; RightUp = new Vector2(UpSlide.y, -UpSlide.x);
            Type = TypeOf(Seed); Shape = Type != 0 ? 0 : Mathf.Min(2, (int)(H01(Seed, 40, 1) * 3f)); BendDeg = Type == 0 && Shape == 1 ? Sgn(Seed, 40, 5) * Mathf.Lerp(R.BendLoDeg, R.BendHiDeg, H01(Seed, 40, 6)) : 0f;
            Gap1 = Mathf.Lerp(R.HullGapNearLoM, R.HullGapNearHiM, H01(Seed, 40, 3)); Gap2 = Mathf.Lerp(R.HullGapFarLoM, R.HullGapFarHiM, H01(Seed, 40, 4)); NearS = Gap1; FarS = Gap1 + Gap2;
            var wf = CrashPieces.FactsOf(R.WakeHull); if (wf == null) { Ok = false; Notes.Add("REFUSED: the wake hull " + R.WakeHull + " cannot be read"); return true; }
            if (FireRows("open_edge").Count < 2) { Ok = false; Notes.Add("REFUSED: crash_fires.csv has not the wake place's two fires (from open_edge)"); return true; }
            var others = new List<string> { "Hauler_Nose", "Hauler_Mid", "Hauler_Tail" }; others.Remove(R.WakeHull); if (H01(Seed, 40, 2) < 0.5f) others.Reverse();
            NearHull = others[0]; FarHull = others[1];
            if (Type == 0)
            {
                // GUARD: the next hull's own front bank stays clear of the wake place's second fire, so that fire never has to move
                var hf = CrashPieces.FactsOf(others[0]); float fireS = -wf.AlongLo + WakeFiresReach(), need = hf == null ? 0f : fireS + R.FireOffBankM + 0.6f + SideFalloff * 1.2f + 1.5f + hf.LowAlongHi + 1f;
                if (hf != null && nearWide)
                {   // CRASH-WOOD-NEAR (2): the bank ahead of that hull is wider than a side bank, and a turned hull reaches further down the slide. Asked only for a seed that got no place without it, so no other crash moves
                    float turn = Shape == 2 ? Mathf.Lerp(R.FanTurnLoDeg, R.FanTurnHiDeg, H01(Seed, 41, 3)) : R.HullTurnDeg; need = fireS + R.FireOffBankM + WidestAhead + 1.5f + hf.LowAlongHi + 1f + Mathf.Sin(turn * Mathf.Deg2Rad) * 0.5f * (hf.LowAcrossHi - hf.LowAcrossLo);
                }
                if (NearS < need) { NearS = need; Gap1 = need; FarS = NearS + Gap2; }
                LineLen = FarS + 26f;
            }
            else LineLen = Mathf.Lerp(R.OwnSlideLoM, R.OwnSlideHiM, H01(Seed, 40, 21));
            // the wake hull. The middle of its line lies on the start site (plus the search's move), whichever way the line is turned.
            var w = New(R.WakeHull, 0f, 0f, 0f); w.At = Site + Up * ShiftUpM + rightW * ShiftRightM - UpSlide * (LineLen * 0.5f); w.Wake = true; WakePut = w; Puts.Add(w); var nose = w.At; Stand = w.W(wf.Stand);
            if (!measuring) { float room = wf.GougeWidth * 0.5f + R.GougeRimM + R.WaterMarginM + GridSlackM; for (float s = 0f; s <= LineLen; s += 8f) if (Water.At(PathAt(s, 0f)) < room) return false; } // quick: the line itself is too near water
            if (!measuring && ByShare(g) && (g.Valley.Forest.Share(Stand.x, Stand.y) < ForestShareLeast || g.Valley.Forest.Share(nose.x, nose.y) < ForestShareLeast)) { if (Refusals != null) Tally("he would wake, or the nose lie, out of the forest"); return false; }
            // the kernel's fires and pile, from the wake hull alone
            HullFire = WakePut.W(wf.Fire); OpenEdge = nose + UpSlide * (-wf.AlongLo); float ub = Bearing(UpSlide);
            Fires.Add(new FirePlace { Kind = "hull", Name = "F0", AtWake = true, At = HullFire });
            FiresAtWake(ub);
            Pile = OpenEdge + UpSlide * R.PileUpM - RightUp * R.PileLeftM;
            // the two other hulls. SLIDE: on the line, which lies far, how far, on or off the line, how turned. BROKEN and TUMBLED: free of the line.
            if (Type == 0)
            {
                float fanSide = Sgn(Seed, 40, 7);
                for (int h = 0; h < 2; h++)
                {
                    float side = Shape == 2 ? (h == 0 ? fanSide : -fanSide) * Mathf.Lerp(R.FanSideLoM, R.FanSideHiM, H01(Seed, 41 + h, 1)) : Jit(Seed, 41 + h, 1, 1.5f);
                    float turn = Shape == 2 ? Sgn(Seed, 41 + h, 2) * Mathf.Lerp(R.FanTurnLoDeg, R.FanTurnHiDeg, H01(Seed, 41 + h, 3)) : Jit(Seed, 41 + h, 3, others[h] == "Hauler_Tail" ? R.TailTurnDeg : R.HullTurnDeg);
                    var p = New(others[h], h == 0 ? NearS : FarS, side, turn); if (p != null) Puts.Add(p);
                }
            }
            else if (!Fallen(g, others)) return !Ok; // no ground for a fallen hull here: this place is not taken
            if (!full && Ok) { float r = Rough(g); if (r > EvenM) { tooRough = r; return false; } } // SEARCH-FAST-1: over the limit with the hulls alone
            // the five small pieces. SLIDE: beside the line. BROKEN: between the hulls. TUMBLED: all round the heap.
            var small = new[] { "Hauler_Engine", "Hauler_WingEnd", "Hauler_HullSlice", "Hauler_Fin", "Hauler_Propeller" };
            var heap = Vector2.zero; int hulls = 0; foreach (var p in Puts) if (p.WalkIn) { heap += p.Centre; hulls++; } heap /= Mathf.Max(1, hulls);
            for (int k = 0; k < small.Length && Ok; k++)
            {
                bool laid = false;
                for (int n = 0; n < 40 && !laid; n++)
                {
                    float h1 = H01(Seed, 50 + k, 10 + n * 3), sg = Sgn(Seed, 50 + k, 11 + n * 3), h2 = H01(Seed, 50 + k, 12 + n * 3), turn = H01(Seed, 50 + k, 9) * 360f; Put p;
                    if (Type == 0) { p = New(small[k], Mathf.Lerp(R.ScatterAlongLoM, FarS + R.ScatterPastFarM, h1), sg * Mathf.Lerp(R.ScatterSideLoM, R.ScatterSideHiM, h2), turn); if (p == null) break; if (Room(p) || n == 39) { Puts.Add(p); laid = true; } continue; }
                    Vector2 at;
                    if (Type == 1) { var a = Puts[(k + n) % 3].Centre; var b = Puts[(k + n + 1) % 3].Centre; var d = (b - a).normalized; at = Vector2.Lerp(a, b, Mathf.Lerp(0.1f, 0.9f, h1)) + new Vector2(d.y, -d.x) * (sg * h2 * R.BrokenScatterM); }
                    else at = heap + Dir(h1 * 360f) * Mathf.Lerp(8f, R.TumbleScatterM, h2);
                    p = NewAt(small[k], at, turn); if (p == null) break; if (SmallFits(p)) { Frame(p); Puts.Add(p); laid = true; }
                }
                if (!laid && Ok) return false; // no room for a small piece here: this place is not taken
            }
            if (!Ok) return true;
            FiresAlong();
            foreach (var p in Puts) for (int c = 0; c < 5; c++) if (!Dry(g, c == 4 ? p.At : p.Corner(c))) return false;
            foreach (var f in Fires) if (f.AtWake && !Dry(g, f.At)) return false; // the ring and the far fire move to dry ground themselves (MoveFires)
            land = g;
            return true;
        }

        // the land with this crash's own stamps on it, the same whether the place is only being tried or is really cut
        LandStamps own;
        public float H(TerrainGen g, float x, float z) { float b = g.BareHeight(x, z); return own == null ? b : own.Apply(x, z, b); }
        public float SlopeDeg(TerrainGen g, Vector2 p) { float gx = (H(g, p.x + 1f, p.y) - H(g, p.x - 1f, p.y)) * 0.5f, gz = (H(g, p.x, p.y + 1f) - H(g, p.x, p.y - 1f)) * 0.5f; return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }
        void Stamp(TerrainGen g, LandStamp s) { Stamps.Add(s); own.Add(s); if (!planOnly) g.Stamps.Add(s); }
        float Mean(TerrainGen g, Vector2 p, float r) { float s = 0f; for (int k = 0; k < 9; k++) s += H(g, p.x + (k % 3 - 1) * r, p.y + (k / 3 - 1) * r); return s / 9f; }
        // SOFT RIMS (R.FaceSteepDeg): how steeply the land already leans where a stamp will lie, and the rim that keeps the stamp's own face under the limit on that land.
        // A soft rim's steepest point adds 1.5 x height / rim to the land's lean. Land already over the limit keeps the plain rim: that face is the land's own.
        float LandTan(TerrainGen g, Vector2 a, Vector2 b) { float m = 0f; for (int k = 0; k <= 2; k++) { var p = Vector2.Lerp(a, b, k * 0.5f); float gx = (H(g, p.x + 2f, p.y) - H(g, p.x - 2f, p.y)) * 0.25f, gz = (H(g, p.x, p.y + 2f) - H(g, p.x, p.y - 2f)) * 0.25f; m = Mathf.Max(m, Mathf.Sqrt(gx * gx + gz * gz)); } return m; }
        float SoftRim(TerrainGen g, Vector2 a, Vector2 b, float rim, float high, float landShare = 1f)
        {
            float lim = Mathf.Tan(R.FaceSteepDeg * Mathf.Deg2Rad), land = LandTan(g, a, b); if (land >= lim) return rim;
            float room = lim - land * landShare; return Mathf.Clamp(room <= 0.02f ? R.RimWidestM : 1.5f * Mathf.Abs(high) / room, rim, Mathf.Max(rim, R.RimWidestM));
        }
        // the crash cuts the land: burnt ground, the gouges, the banks at their sides and ahead of each hull, then a bed under each hull
        void Cut(TerrainGen g)
        {
            if (!Ok || WakePut == null) return; if (g.Stamps == null) g.Stamps = new LandStamps(); own = new LandStamps();
            var nose = WakePut.At; float far = LineLen, half = WakePut.F.GougeWidth * 0.5f;
            // the burnt ground and the main gouge follow the line: one stamp when it is straight, a chain of 10 m pieces when it bends
            var ss = new List<float> { 0f }; if (BendDeg != 0f) for (float s = 10f; s < far - 5f; s += 10f) ss.Add(s); ss.Add(far);
            for (int k = 0; k + 1 < ss.Count; k++)
            {
                var a = PathAt(k == 0 ? -6f : ss[k], 0f); var b = PathAt(ss[k + 1], 0f);
                Stamp(g, new LandStamp { Name = "crash burnt ground", Mode = LandStampMode.Add, Chain = 1, A = a, B = b, HalfWidth = half + 2.5f, Rim = 4f, Tint = 0.9f });
            }
            for (int k = 0; k + 1 < ss.Count; k++)
                Stamp(g, new LandStamp { Name = "crash gouge", Mode = LandStampMode.Add, Chain = 2, A = PathAt(ss[k], 0f), B = PathAt(ss[k + 1], 0f), HalfWidth = half, Rim = R.GougeRimM, Depth = Mathf.Lerp(-R.GougeDeepM, -0.05f, ss[k] / far), DepthB = Mathf.Lerp(-R.GougeDeepM, -0.05f, ss[k + 1] / far) });
            foreach (var p in Puts)
            {
                if (p == WakePut) continue; float w = p.F.GougeWidth * 0.5f, back = p.GougeM, deep = p.GougeDeep; var up = -p.Fwd;
                if (p.Burnt) Stamp(g, new LandStamp { Name = "burnt ground of " + p.Name, Mode = LandStampMode.Add, A = p.G0 + up * (back + 4f), B = p.G0, HalfWidth = Mathf.Max(0.5f, w) + 2.5f, Rim = 4f, Tint = 0.9f });
                float gr = SoftRim(g, p.G0 + up * back * 0.5f, p.G0, p.WalkIn ? R.GougeRimM : 2f, deep), full = p.WalkIn ? Mathf.Clamp(R.OwnGougeFullShare, 0f, 0.95f) : 0f; int chain = full > 0f ? 10 + Puts.IndexOf(p) : 0; var joint = p.G0 + up * (back * full);
                Stamp(g, new LandStamp { Name = "gouge of " + p.Name, Mode = LandStampMode.Add, Chain = chain, A = p.G0 + up * back, B = joint, HalfWidth = Mathf.Max(0.5f, w), Rim = gr, Depth = 0f, DepthB = -deep, Tint = p.WalkIn ? 0f : 0.6f });
                if (full > 0f) Stamp(g, new LandStamp { Name = "gouge of " + p.Name, Mode = LandStampMode.Add, Chain = chain, A = joint, B = p.G0, HalfWidth = Mathf.Max(0.5f, w), Rim = gr, Depth = -deep, DepthB = -deep });
            }
            // a bed under each hull: the cut land drawn to one plane along the hull's long side, leaning with the land inside Art's limit.
            // It is worked out here, before the banks, so its soft rim answers to the land and the gouge alone; it is stamped after the banks, so the ground under a hull is always its bed.
            var beds = new Dictionary<Put, LandStamp>();
            foreach (var p in Puts)
            {
                if (!p.WalkIn && p.Name != "Hauler_HullSlice") continue;
                var f = p.F; var fw = p.Fwd; var rt = new Vector2(fw.y, -fw.x); float la = f.LowAlongHi - f.LowAlongLo, lc = f.LowAcrossHi - f.LowAcrossLo; bool along = la >= lc;
                var axis = along ? fw : rt; float lo = along ? f.LowAlongLo : f.LowAcrossLo, hi = along ? f.LowAlongHi : f.LowAcrossHi, sLo = along ? f.LowAcrossLo : f.LowAlongLo, sHi = along ? f.LowAcrossHi : f.LowAlongHi, hw = (sHi - sLo) * 0.5f;
                var mid = p.At + (along ? rt : fw) * ((sLo + sHi) * 0.5f); var a = mid + axis * (lo + hw); var b = mid + axis * (hi - hw); if (hi - lo < 2f * hw + 0.5f) { a = mid + axis * ((lo + hi) * 0.5f - 0.25f); b = mid + axis * ((lo + hi) * 0.5f + 0.25f); }
                float ha = Mean(g, a, 1.5f), hb = Mean(g, b, 1.5f), len = Vector2.Distance(a, b), lim = (along ? f.Rule.TiltAlong : f.Rule.TiltAcross) * R.TiltShare, mean = (ha + hb) * 0.5f;
                float degLo = -lim, degHi = lim;
                if (p.Side != null) { bool openAtB = Vector2.Dot(axis, p.OpenOut) > 0f; degLo = openAtB ? -p.Side.Rule.OpenLowerDeg : -p.Side.Rule.OpenHigherDeg; degHi = openAtB ? p.Side.Rule.OpenHigherDeg : p.Side.Rule.OpenLowerDeg; } // on its side: Art's two limits for the open end, along its length only
                float deg = Mathf.Clamp(Mathf.Atan2(hb - ha, len) * Mathf.Rad2Deg, degLo, degHi), dh = Mathf.Tan(deg * Mathf.Deg2Rad) * len * 0.5f; ha = mean - dh; hb = mean + dh;
                if (Mathf.Abs(Mathf.Atan2(Mean(g, b, 1.5f) - Mean(g, a, 1.5f), len) * Mathf.Rad2Deg) > 12f) Notes.Add($"the land under {p.Name} slopes more than 12 degrees along its long side; its bed is a deep cut");
                // how far the bed's plane stands off the land at its edge: that step is what its soft rim has to carry
                float step = 0f, ew = hw + 0.3f; var sideV = along ? rt : fw;
                for (int e = 0; e < 8; e++) { float te = e < 6 ? (e / 2) * 0.5f : e == 6 ? 0f : 1f; var q = e < 6 ? Vector2.Lerp(a, b, te) + sideV * (e % 2 == 0 ? ew : -ew) : e == 6 ? a - axis * ew : b + axis * ew; step = Mathf.Max(step, Mathf.Abs(Mathf.Lerp(ha, hb, te) - H(g, q.x, q.y))); }
                beds[p] = new LandStamp { Name = "bed of " + p.Name, Mode = LandStampMode.Level, A = a, B = b, HalfWidth = ew, Rim = SoftRim(g, a, b, R.BedRimM, step, 1.25f), LevelA = ha, LevelB = hb };
                p.BedA = new Vector3(a.x, ha, a.y); p.BedB = new Vector3(b.x, hb, b.y); p.Axis = axis; p.PitchDeg = deg;
                float t = len > 0.01f ? Vector2.Dot(p.At - a, b - a) / (len * len) : 0.5f; p.PivotY = Mathf.LerpUnclamped(ha, hb, t) - p.Sink; // the bed's own line under the pivot, also when the pivot lies past the bed's end
            }
            // side banks along the main gouge, in runs with gaps; none beside the mid body's own wide cut
            float off = half + R.GougeRimM + 2f; int run = 0; float midS = -999f; if (Type == 0) foreach (var p in Puts) if (p.Name == "Hauler_Mid" && !p.Wake) midS = p.S;
            if (CrashBerm.Find("side", null, out var sb)) for (int side = -1; side <= 1; side += 2)
                for (float s = 5f; s < far - 6f;)
                {
                    float len = sb.RunLo + H01(Seed, run, 31) * (sb.RunHi - sb.RunLo), gap = sb.GapLo + H01(Seed, run, 32) * (sb.GapHi - sb.GapLo), s1 = Mathf.Min(s + len, far - 4f); run++;
                    if (Mathf.Abs((s + s1) * 0.5f - midS) > 17f + len * 0.5f)
                    {
                        float hi = sb.HighAt(H01(Seed, run, 33)); var a = PathAt(s, side * off); var b = PathAt(s1, side * off); float brim = SoftRim(g, a, b, sb.Falloff, hi);
                        bool hits = false; foreach (var kp in Kernel()) if (SegDist(kp, a, b) < sb.Half + brim + R.FireOffBankM + 0.25f) hits = true; // GUARD: no bank at the wake place's fires or pile
                        if (Type != 0) foreach (var hp in Puts) { if (!hp.WalkIn || hp.Wake) continue; foreach (var e in Edge(hp, 3f)) if (SegDist(e, a, b) < sb.Half + brim + 1f) hits = true; for (int e = 0; e <= 4; e++) if (hp.Inside(Vector2.Lerp(a, b, e / 4f), 1f)) hits = true; } // nor where a fallen hull lies
                        foreach (var hp in Puts) if (hp.Side != null) for (float k = 0f; k <= R.SideOpenClearM; k += 1f) if (SegDist(hp.OpenAt + hp.OpenOut * k, a, b) < sb.Half + brim) hits = true; // nor out from a side-lying hull's open end
                        if (hits) { s = s1 + gap; continue; }
                        Stamp(g, CrashBerm.Stamp(sb, "side bank", a, b, hi, brim)); Banks.Add((a, b, sb.Half + brim));
                    }
                    s = s1 + gap;
                }
            // the snow and soil each hull pushed ahead of its dug-in edge
            foreach (var p in Puts)
            {
                if (!p.WalkIn || p.Side != null) continue; /* a hull on its side rolled there: it pushed no bank ahead */ var mid = p.W((p.F.DugA + p.F.DugB) * 0.5f); var a = p.W(p.F.DugA); var b = p.W(p.F.DugB); var ahead = p.Fwd * (p.F.LowAlongHi - Vector2.Dot(mid - p.At, p.Fwd) + 1.5f);
                if (!CrashBerm.Find("ahead", p.Name, out var ab)) continue; float hi = ab.HighAt(H01(Seed, Puts.IndexOf(p), 34)), rim = SoftRim(g, a + ahead, b + ahead, ab.Falloff, hi);
                Stamp(g, CrashBerm.Stamp(ab, "bank ahead of " + p.Name, a + ahead, b + ahead, hi, rim)); Banks.Add((a + ahead, b + ahead, ab.Half + rim));
            }
            // THE SHELF (director 12-29): on steep land the crash cuts a flat place beside the wake hull's open end for the pile and the near fire.
            // It lies at the level of the hull's bed there, so he steps out onto it; the uphill side is cut, the downhill side filled. On gentle land there is none.
            Shelf = null; WakeLandWasDeg = 0f; foreach (var k in Kernel()) WakeLandWasDeg = Mathf.Max(WakeLandWasDeg, SlopeDeg(g, k));
            // the land there is read with the wake hull's bed on it: the bed's own rim can tip the ground at the pile
            beds.TryGetValue(WakePut, out var wb); { var real = own; if (wb != null) { own = new LandStamps(); foreach (var st in real.List) own.Add(st); own.Add(wb); } ShelfLandDeg = Mathf.Max(SlopeDeg(g, Pile), SlopeDeg(g, Fires[1].At)); own = real; }
            if (ShelfLandDeg > R.ShelfFromDeg && wb != null)
            {
                Vector2 pi = Pile - OpenEdge, fi = Fires[1].At - OpenEdge; float pa = Vector2.Dot(pi, UpSlide), fa = Vector2.Dot(fi, UpSlide), pc = Vector2.Dot(pi, RightUp), fc = Vector2.Dot(fi, RightUp);
                float cm = (pc + fc) * 0.5f, hw = Mathf.Abs(pc - fc) * 0.5f + R.ShelfSpareM; var a = OpenEdge + UpSlide * Mathf.Min(pa, fa) + RightUp * cm; var b = OpenEdge + UpSlide * Mathf.Max(pa, fa) + RightUp * cm; float len = Vector2.Distance(a, b);
                var wab = wb.B - wb.A; float wt = wab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(OpenEdge - wb.A, wab) / wab.sqrMagnitude) : 0f, h0 = Mathf.Lerp(wb.LevelA, wb.LevelB, wt);
                float deg = Mathf.Clamp(Mathf.Atan2(Mean(g, b, 1.5f) - Mean(g, a, 1.5f), len) * Mathf.Rad2Deg, -R.ShelfTiltDeg, R.ShelfTiltDeg), hb = h0 + Mathf.Tan(deg * Mathf.Deg2Rad) * len;
                float step = 0f; var sideV = RightUp;
                // THE FILL CAP (Lead 12-29): the shelf stands at most R.ShelfFillM over the land; where more would be needed its far end is lowered, so it slopes down from the bed's edge
                for (int e = 2; e < 8; e++) { if (e == 6) continue; float te = e < 6 ? (e / 2) * 0.5f : 1f; var q = e < 6 ? Vector2.Lerp(a, b, te) + sideV * (e % 2 == 0 ? hw : -hw) : b + UpSlide * hw; hb = Mathf.Min(hb, h0 + (H(g, q.x, q.y) + R.ShelfFillM - h0) / te); }
                deg = Mathf.Atan2(hb - h0, len) * Mathf.Rad2Deg;
                for (int e = 0; e < 8; e++) { float te = e < 6 ? (e / 2) * 0.5f : e == 6 ? 0f : 1f; var q = e < 6 ? Vector2.Lerp(a, b, te) + sideV * (e % 2 == 0 ? hw : -hw) : e == 6 ? a - UpSlide * hw : b + UpSlide * hw; step = Mathf.Max(step, Mathf.Abs(Mathf.Lerp(h0, hb, te) - H(g, q.x, q.y))); }
                Shelf = new LandStamp { Name = "shelf at the wake hull", Mode = LandStampMode.Level, A = a, B = b, HalfWidth = hw, Rim = SoftRim(g, a, b, R.BedRimM, step, 1.25f), LevelA = h0, LevelB = hb }; ShelfTiltWasDeg = deg; Stamp(g, Shelf);
            }
            foreach (var p in Puts) { if (beds.TryGetValue(p, out var bed)) Stamp(g, bed); else p.PivotY = H(g, p.At.x, p.At.y) - p.Sink; }
            Eased.Clear(); EasedM2 = 0f; EasedMostM = 0f; EasedLeftM2 = 0f; if (!planOnly) Ease(g);
        }
        // THE LAST PASS (Lead 12-29): where several stamps together made a face over R.FaceSteepDeg, the shaped land there is eased until it is under it.
        // Only land the crash shaped moves. Never: land the crash did not touch, the ground under a piece, a bed's or the shelf's flat part, the bank ahead of the wake hull (left as it is by order).
        // It is one more stamp (a small grid of height changes), so every reader of the land gets the same eased land. It is not worked out for a place that is only tried: it moves no guard.
        public readonly List<LandStamp> Eased = new List<LandStamp>(); public float EasedM2, EasedMostM, EasedLeftM2;
        void Ease(TerrainGen g)
        {
            const float c = 0.5f; float find = Mathf.Tan(R.FaceSteepDeg * Mathf.Deg2Rad) * c, aim = Mathf.Tan((R.FaceSteepDeg - 4f) * Mathf.Deg2Rad) * c;
            LandStamp nb = null; var flats = new List<LandStamp>(); foreach (var st in Stamps) { if (st.Name == "bank ahead of " + WakePut.Name) nb = st; if (st.Mode == LandStampMode.Level) flats.Add(st); }
            var hc = new Dictionary<long, float>(); var fx = new Dictionary<long, bool>();
            long Key(int i, int j) => ((long)(i + 1000000) << 32) | (uint)(j + 1000000);
            float Hc(int i, int j) { long k = Key(i, j); if (!hc.TryGetValue(k, out float h)) { h = H(g, i * c, j * c); hc[k] = h; } return h; }
            bool Fixed(int i, int j)
            {
                long k = Key(i, j); if (fx.TryGetValue(k, out bool f)) return f; var w = new Vector2(i * c, j * c);
                f = Mathf.Abs(Hc(i, j) - g.BareHeight(w.x, w.y)) <= 0.005f || (nb != null && SegDist(w, nb.A, nb.B) < nb.HalfWidth + nb.Rim);
                if (!f) foreach (var p in Puts) if (p.Inside(w, 0.3f)) { f = true; break; }
                if (!f) foreach (var st in flats) { for (int o = 0; o < 9 && !f; o++) if (st.Weight(w.x + (o % 3 - 1) * c, w.y + (o / 3 - 1) * c, out _) >= 0.999f) f = true; if (f) break; } // a flat part and the grid points around it: the change is read between points, so a moved point beside a flat would tip its edge
                fx[k] = f; return f;
            }
            float Lean(float h, float l, float r, float d, float u) { float gx = Mathf.Max(Mathf.Abs(l - h), Mathf.Abs(r - h)), gz = Mathf.Max(Mathf.Abs(d - h), Mathf.Abs(u - h)); return Mathf.Sqrt(gx * gx + gz * gz); }
            // find the faces
            var seen = new HashSet<long>(); var boxes = new List<int[]>(); const int pad = 8;
            foreach (var st in Stamps)
            {
                if (st.Mode == LandStampMode.Add && st.Depth == 0f && st.DepthB == 0f) continue; float r = st.HalfWidth + Mathf.Max(st.Rim, 0f);
                int i0 = Mathf.FloorToInt((Mathf.Min(st.A.x, st.B.x) - r) / c), i1 = Mathf.CeilToInt((Mathf.Max(st.A.x, st.B.x) + r) / c), j0 = Mathf.FloorToInt((Mathf.Min(st.A.y, st.B.y) - r) / c), j1 = Mathf.CeilToInt((Mathf.Max(st.A.y, st.B.y) + r) / c);
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    if (!seen.Add(Key(i, j))) continue; var w = new Vector2(i * c, j * c); if (SegDist(w, st.A, st.B) > r) { seen.Remove(Key(i, j)); continue; }
                    if (Lean(Hc(i, j), Hc(i - 1, j), Hc(i + 1, j), Hc(i, j - 1), Hc(i, j + 1)) <= find || Fixed(i, j)) continue;
                    int[] hit = null; foreach (var bx in boxes) if (i >= bx[0] - pad && i <= bx[1] + pad && j >= bx[2] - pad && j <= bx[3] + pad) { hit = bx; break; }
                    if (hit == null) boxes.Add(new[] { i, i, j, j }); else { hit[0] = Mathf.Min(hit[0], i); hit[1] = Mathf.Max(hit[1], i); hit[2] = Mathf.Min(hit[2], j); hit[3] = Mathf.Max(hit[3], j); }
                }
            }
            for (int k = 0; k < boxes.Count; k++) { boxes[k][0] -= pad; boxes[k][1] += pad; boxes[k][2] -= pad; boxes[k][3] += pad; }
            for (bool again = true; again;) { again = false; for (int a = 0; a < boxes.Count && !again; a++) for (int b = a + 1; b < boxes.Count; b++) { var A = boxes[a]; var B = boxes[b]; if (A[0] <= B[1] + 1 && B[0] <= A[1] + 1 && A[2] <= B[3] + 1 && B[2] <= A[3] + 1) { A[0] = Mathf.Min(A[0], B[0]); A[1] = Mathf.Max(A[1], B[1]); A[2] = Mathf.Min(A[2], B[2]); A[3] = Mathf.Max(A[3], B[3]); boxes.RemoveAt(b); again = true; break; } } }
            // ease each: a point on a face too steep moves halfway to the mean of its four neighbours, again and again, until no face is left or nothing more can move
            foreach (var bx in boxes)
            {
                int nx = bx[1] - bx[0] + 1, nz = bx[3] - bx[2] + 1; var h = new float[nx * nz]; var was = new float[nx * nz]; var mv = new bool[nx * nz];
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int q = j * nx + i; h[q] = was[q] = Hc(bx[0] + i, bx[2] + j); mv[q] = i > 0 && j > 0 && i < nx - 1 && j < nz - 1 && !Fixed(bx[0] + i, bx[2] + j); }
                var nh = (float[])h.Clone(); int left = 0;
                for (int it = 0; it < 600; it++)
                {
                    left = 0;
                    for (int j = 1; j < nz - 1; j++) for (int i = 1; i < nx - 1; i++) { int q = j * nx + i; if (!mv[q]) continue; if (Lean(h[q], h[q - 1], h[q + 1], h[q - nx], h[q + nx]) > aim) { nh[q] = h[q] + 0.5f * ((h[q - 1] + h[q + 1] + h[q - nx] + h[q + nx]) * 0.25f - h[q]); left++; } else nh[q] = h[q]; }
                    var sw = h; h = nh; nh = sw; if (left == 0) break;
                }
                var dl = new float[nx * nz]; float most = 0f; int moved = 0, still = 0;
                for (int q = 0; q < dl.Length; q++) { dl[q] = h[q] - was[q]; float ad = Mathf.Abs(dl[q]); if (ad > 0.01f) moved++; most = Mathf.Max(most, ad); }
                for (int j = 1; j < nz - 1; j++) for (int i = 1; i < nx - 1; i++) { int q = j * nx + i; if (mv[q] && Lean(h[q], h[q - 1], h[q + 1], h[q - nx], h[q + nx]) > find) still++; }
                EasedLeftM2 += still * c * c; if (most < 0.002f) continue;
                var ps = new LandStamp { Name = "eased faces", Mode = LandStampMode.Patch, A = new Vector2((bx[0] + bx[1]) * 0.5f * c, (bx[2] + bx[3]) * 0.5f * c), B = new Vector2((bx[0] + bx[1]) * 0.5f * c, (bx[2] + bx[3]) * 0.5f * c), GX0 = bx[0] * c, GZ0 = bx[2] * c, GCell = c, GNx = nx, GNz = nz, GDelta = dl };
                Eased.Add(ps); own.Add(ps); g.Stamps.Add(ps); EasedM2 += moved * c * c; EasedMostM = Mathf.Max(EasedMostM, most);
            }
        }
        public LandStamp Shelf; public float WakeLandWasDeg, ShelfLandDeg, ShelfTiltWasDeg; // the shelf (null on gentle land); the steepest land under the wake place and under the pile and near fire before the shelf and the beds

        static float SegDist(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return Vector2.Distance(p, a + ab * t); }
        public float FootOfBank(Vector2 p) { float best = float.MaxValue; foreach (var (a, b, foot) in Banks) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, Vector2.Distance(p, a + ab * t) - foot); } return best; }
        // the fires and the pile are moved clear of the pieces and of the banks' feet, then the layout is read against A2's ranges
        TerrainGen land; // the land the fires are moved on
        // dry ground: no water or ice within R.FireDryM. The water field answers first (2 m cells); near a shore the land itself is asked
        bool FireDry(Vector2 p)
        {
            if (Water != null && Water.At(p) >= R.FireDryM + WaterField.Cell) return true; if (land == null) return true;
            for (int k = 0; k < 17; k++) if (!Dry(land, k == 0 ? p : p + Dir(k * 45f) * (k > 8 ? R.FireDryM : R.FireDryM * 0.5f))) return false; return true;
        }
        bool FireClear(int k, Vector2 at)
        {
            if (FootOfBank(at) < R.FireOffBankM || Vector2.Distance(at, Pile) < 4f) return false; foreach (var p in Puts) if (p.Inside(at, 2.5f)) return false;
            for (int j = 0; j < k; j++) if (Vector2.Distance(Fires[j].At, at) < 5f) return false; return true;
        }
        // THE FAR FIRE CAN BE WALKED TO DRY (12-30, seed 40: water all round it): when no dry way on foot leads from his place to it, it goes round the crash, its distance kept, to the nearest bearing that has one. The one place that has a way stays
        public string FarFireNote = "";
        void FarFireWay()
        {
            for (int k = 1; k < Fires.Count; k++)
            {
                if (FireOf != null) { if (Fires[k].AtWake) continue; var walk = Reach(160f); if (!walk(Fires[k].At) && !FireNear(k, 12f, walk)) Notes.Add($"the fire {Fires[k].Name} at {FireOf[k]} has NO dry way"); continue; }
                var f = Fires[k]; if (f.Kind != "far" || f.AtWake) continue; var ok = Reach(160f); if (ok(f.At)) continue; var to = f.At - Stand; float m = to.magnitude, b = Bearing(to); bool found = false;
                for (float a = 3f; a <= 180f && !found; a += 3f) for (int s = -1; s <= 1 && !found; s += 2) { var q = Stand + Dir(b + s * a) * m; if (FireClear(k, q) && FireDry(q) && ok(q)) { float d = Vector2.Distance(q, f.At); f.At = q; f.MovedM += d; Fires[k] = f; found = true; FarFireNote = $"the far fire had no dry way: moved {s * a:+0;-0} deg round the crash, {d:0} m, still {m:0} m from him"; } }
                if (!found) FarFireNote = "the far fire has NO dry way, on any side at its distance"; Notes.Add(FarFireNote);
            }
        }
        // which places he can walk to dry-shod from his own: spread cell by cell over the water field, one cell's room to the water
        System.Func<Vector2, bool> Reach(float half)
        {
            const float c = WaterField.Cell; int n = Mathf.CeilToInt(2f * half / c) + 1; var o = Stand - Vector2.one * half; var got = new bool[n * n]; var q = new Queue<int>(); int mid = Mathf.RoundToInt(half / c); got[mid * n + mid] = true; q.Enqueue(mid * n + mid);
            while (q.Count > 0) { int i = q.Dequeue(), x = i % n, z = i / n; for (int k = 0; k < 4; k++) { int a = x + (k == 0 ? 1 : k == 1 ? -1 : 0), b = z + (k == 2 ? 1 : k == 3 ? -1 : 0); if (a < 0 || b < 0 || a >= n || b >= n || got[b * n + a] || Water.At(o + new Vector2(a, b) * c) < c) continue; got[b * n + a] = true; q.Enqueue(b * n + a); } }
            return p => { int a = Mathf.RoundToInt((p.x - o.x) / c), b = Mathf.RoundToInt((p.y - o.y) / c); return a >= 0 && b >= 0 && a < n && b < n && got[b * n + a]; };
        }
        void MoveFires()
        {
            for (int k = 1; k < Fires.Count; k++)
            {
                if (FireOf != null) { if (!Fires[k].AtWake && !(FireClear(k, Fires[k].At) && FireDry(Fires[k].At) && FireSteepDeg(Fires[k].At) <= R.FireLieDeg)) FireNear(k, 12f, null); continue; } // a fire of a piece stays by its piece
                var f = Fires[k]; if (f.AtWake) continue; var from = f.At; float side = Vector2.Dot(f.At - WakePut.At, RightUp) >= 0f ? 1f : -1f; // the wake place's fires never move
                for (int n = 0; n < 40; n++)
                {
                    bool bad = FootOfBank(f.At) < R.FireOffBankM; foreach (var p in Puts) if (p.Inside(f.At, 2.5f)) bad = true;
                    for (int j = 0; j < k; j++) if (Vector2.Distance(Fires[j].At, f.At) < 5f) bad = true;
                    if (!bad) break; f.At += (f.Kind == "far" ? UpSlide : RightUp * side) * 0.5f;
                }
                if (nearWide && f.Kind == "ring")
                {   // CRASH-WOOD-NEAR (3), only for a seed refused without it (91): on a curved slide the straight way to a fire is shorter than the line, and a bank runs to the side, so a fire pushed sideways goes along it. A fire whose row
                    // puts it 40 m or more up the line goes to the nearest clear, dry ground inside the ring the guard asks for (40 to 70 m from him); the first one only to clear, dry ground
                    bool inRing = false; foreach (var r in FireRows("line")) if (r.Text("name") == f.Name) inRing = r.Number("up_m") >= 40f;
                    bool Good(Vector2 q) { float d = Vector2.Distance(Stand, q); return (!inRing || (d >= 40.2f && d <= 69.8f)) && FireClear(k, q) && FireDry(q); }
                    bool got = Good(from); if (got) f.At = from; for (float m = 0.5f; m <= 30f && !got; m += 0.5f) { int n = Mathf.CeilToInt(m * 8f); for (int a = 0; a < n; a++) { var q = from + Dir(a * 360f / n) * m; if (Good(q)) { f.At = q; got = true; break; } } }
                }
                if (!FireDry(f.At))
                {   // the nearest ground that is dry and clear, out in rings of 1 m
                    bool found = false; for (float m = 1f; m <= R.FireSeekM && !found; m += 1f) { int n = Mathf.CeilToInt(m * 4f); for (int a = 0; a < n; a++) { var q = f.At + Dir(a * 360f / n) * m; if (FireClear(k, q) && FireDry(q)) { f.At = q; found = true; break; } } }
                }
                f.MovedM += Vector2.Distance(from, f.At); Fires[k] = f;
            }
        }
        void Check(TerrainGen g)
        {
            if (!Ok) return; MoveFires();
            float nearM = Vector2.Distance(OpenEdge, Fires[1].At), secM = Vector2.Distance(OpenEdge, Fires[2].At), standFire = Vector2.Distance(Stand, HullFire), pileM = Vector2.Distance(Stand, Pile); int ringN = 0, farN = 0; float minPair = float.MaxValue;
            for (int k = 0; k < Fires.Count; k++) { float d = Vector2.Distance(Stand, Fires[k].At); if (Fires[k].Kind == "ring" && d >= 40f && d <= 70f) ringN++; if (d >= 100f && d <= 130f) farN++; for (int j = 0; j < k; j++) minPair = Mathf.Min(minPair, Vector2.Distance(Fires[j].At, Fires[k].At)); }
            void Range(string what, float v, float lo, float hi) { if (v < lo - 0.05f || v > hi + 0.05f) { Ok = false; Notes.Add($"OUT OF RANGE: {what} {v:0.0} (rule {lo:0.#} to {hi:0.#})"); } }
            Range("fires at the start", Fires.Count, 8, 10); Range("his place to the hull fire, m", standFire, 1.2f, 1.5f); Range("near fire from the open edge, m", nearM, 4f, 6f); Range("second fire from the open edge, m", secM, 12f, 16f);
            if (FireOf == null) { Range("fires in the middle ring (40 to 70 m)", ringN, 3, 5); Range("far fires (100 to 130 m)", farN, 0, 1); }
            else for (int k = 1; k < Fires.Count; k++) if (!Fires[k].AtWake) Range($"the fire {Fires[k].Name} from its piece {FireOf[k]}, m", FireOffM(k), 2.4f, 15f);
            Range("nearest two fires, m", minPair, 4f, 45f); Range("the pile from his place, m", pileM, 5f, 7f);
            foreach (var f in Fires) if (f.Kind != "hull" && Vector2.Distance(f.At, Pile) < 4f) { Ok = false; Notes.Add("OUT OF RANGE: a fire stands under 4 m from the pile"); }
            foreach (var f in Fires) if (!f.AtWake && !FireDry(f.At)) { Ok = false; Notes.Add($"OUT OF RANGE: the {f.Kind} fire has no dry ground within {R.FireSeekM:0} m"); }
            // GUARD of layer 4 (director 12-29): the crash may lie on steep land, up to R.WakeLandDeg under the wake place; the shelf makes the ground for the fire and the pile
            if (own != null && WakeLandWasDeg > R.WakeLandDeg + 0.05f) { Ok = false; Notes.Add($"OUT OF RANGE: the land under the wake place slopes {WakeLandWasDeg:0.0} degrees (limit {R.WakeLandDeg:0})"); }
            // GUARDS of layer 3: the wake place's fires stand clear without being moved; no two pieces overlap; clear ground all round each walk-in hull
            foreach (var f in Fires) { if (!f.AtWake || f.Kind == "hull") continue; bool bad = FootOfBank(f.At) < R.FireOffBankM; foreach (var p in Puts) if (p.Inside(f.At, 2.5f)) bad = true; if (bad) { Ok = false; Notes.Add($"OUT OF RANGE: the {f.Kind} fire of the wake place is not clear of a piece or a bank"); } }
            for (int i = 0; i < Puts.Count; i++) for (int j = 0; j < Puts.Count; j++)
            {
                if (i == j) continue; var a = Puts[i]; var b = Puts[j]; float gap = a.WalkIn || b.WalkIn ? R.HullClearM : R.PieceGapM; bool hit = b.Inside(a.Centre, gap); for (int e = 0; e < 4 && !hit; e++) hit = b.Inside(a.Corner(e), gap);
                if (hit) { Ok = false; Notes.Add($"OUT OF RANGE: {a.Name} lies within {gap:0.#} m of {b.Name}"); }
            }
        }

        public string Rolled()
        {
            string shape = Shape == 0 ? "straight" : Shape == 1 ? $"curved {Mathf.Abs(BendDeg):0} degrees to the {(BendDeg > 0f ? "right" : "left")}" : "broken fan";
            string type = Type == 0 ? "SLIDE" : Type == 1 ? "BROKEN IN THE AIR" : "TUMBLED"; if (Type != 0) shape = $"its own, {LineLen:0} m long";
            var sb = new System.Text.StringBuilder($"seed {Seed}: {type}; slide {Mathf.Abs(OffWindDeg):0} degrees {(OffWindDeg > 0f ? "clockwise" : "anticlockwise")} of the wind{(Mathf.Abs(OffWindDeg - RolledOffWindDeg) > 0.5f ? $" (the seed rolled {RolledOffWindDeg:+0;-0}; turned to fit the land)" : "")}; line {shape}; ");
            foreach (var p in Puts) if (p.WalkIn && !p.Wake) sb.Append($"{p.Name.Replace("Hauler_", "")} {p.S:0} m up, {Mathf.Abs(p.SideM):0} m {(p.SideM >= 0f ? "right" : "left")}{(Type != 0 ? $" ({Vector2.Distance(p.Centre, WakePut.Centre):0} m off), own gouge {p.GougeM:0} m" : "")}, turned {p.TurnDeg:+0;-0}; ");
            sb.Append("small pieces:"); foreach (var p in Puts) if (!p.WalkIn) sb.Append($" {p.Name.Replace("Hauler_", "")} {p.S:0} up {Mathf.Abs(p.SideM):0} {(p.SideM >= 0f ? "right" : "left")};");
            return sb.ToString();
        }
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Rolled() + "\n");
            sb.Append($"seed {Seed}: wind blows toward {WindToward:0}, the slide heads {SlideDeg:0}; he wakes at ({Stand.x:0.0}, {Stand.y:0.0}) in {R.WakeHull}, land unevenness {RoughM:0.0} m, {Vector2.Distance(Stand, HullFire):0.00} m from its fire, {Vector2.Distance(Stand, Site):0.0} m from the start site{(ShiftUpM != 0f || ShiftRightM != 0f ? $" (the whole site shifted {ShiftUpM:0} m upwind, {ShiftRightM:0} m right, to lie dry and even)" : "")}; {(Ok ? "IN RANGE" : "NOT IN RANGE")}");
            foreach (var p in Puts) sb.Append($"\n   {p.Name} at ({p.At.x:0.0}, {p.At.y:0.0}) turned {Mathf.Repeat(p.Yaw, 360f):0}, {Vector2.Dot(p.At - WakePut.At, UpSlide):0} m up the slide and {Vector2.Dot(p.At - WakePut.At, RightUp):0} m right; sunk {p.Sink * 100f:0} cm, pivot height {p.PivotY:0.00}{(p.BedA != p.BedB ? $", bed leans {p.PitchDeg:0.0} degrees" : "")}");
            for (int k = 0; k < Fires.Count; k++) { var f = Fires[k]; var d = f.At - HullFire; sb.Append($"\n   fire {k + 1} ({f.Kind}) at ({f.At.x:0.0}, {f.At.y:0.0}): {Vector2.Distance(Stand, f.At):0.0} m from his place, {(k == 0 ? "-" : $"{Mathf.DeltaAngle(WindToward + 180f, Bearing(d)):+0;-0} degrees off upwind from the hull fire")}, {(k == 0 ? "-" : $"{Vector2.Distance(OpenEdge, f.At):0.0} m from the open edge")}{(f.MovedM > 0.01f ? $", moved {f.MovedM:0.0} m clear" : "")}{(FireOf != null && FireOf[k] != null ? $"; {FireOffM(k):0.0} m off {FireOf[k].Replace("Hauler_", "")}" : "")}"); }
            sb.Append($"\n   the pile at ({Pile.x:0.0}, {Pile.y:0.0}), {Vector2.Distance(Stand, Pile):0.0} m from his place; {Stamps.Count} stamps ({Banks.Count} banks)");
            foreach (var n in Notes) sb.Append("\n   " + n);
            return sb.ToString();
        }
    }
}
