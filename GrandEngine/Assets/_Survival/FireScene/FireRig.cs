using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Haul;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GE.Survival.FireScene
{
    // S0-FIRE stage 2: the scene Survival_Fire. Survival_One (one valley, one grid, Move + Dig + Snow, the day clock) plus the fire
    // rules of stage 1 (Burn, OilSpill, Spread), wired to the world:
    //   the snow under a fire is the one snow grid (GridFireSnow): its melt pit shows, the walker and the drift see the same snow;
    //   the fire's heat goes into "feels like" through SnowRig.ExtraHeat (lee side, windward side, ground in between);
    //   the wind at a fire is the weather's wind, its shelter the same ground rays the body's shelter uses (dig a pit, raise a wall);
    //   snowfall wets the fire and the wood lying in the open; spread is Spread.Catches between every burning thing and every piece;
    //   the fire shows its state itself (FireView: flame, coals' glow, smoke, steam, soot, dark wet wood). No gauges; I = debug only.
    // The start: dusk, beside a fire in embers, a few damp branches round it, a dead tree 40 m off, the wind rising.
    [DefaultExecutionOrder(5100)] // after OneRig: the light, the clock and the help line are set; this goes on top
    public sealed partial class FireRig : MonoBehaviour
    {
        [SerializeField] OneRig one;
        [SerializeField] FireSceneSettings settings;
        public void EditorSet(OneRig o, FireSceneSettings s) { one = o; settings = s; } // the scene maker only

        public sealed class Lying { public FuelPiece P; public Transform T; public string Kind; }
        public sealed class WorldFire { public Burn B; public FireView V; public float Shelter; public bool Spot; public Transform Stones; }
        public sealed class WorldSpill { public OilSpill S; public Transform Pool; public FireView V; public float LitT, SputterS; public bool SputterSaid; public TrunkRig OnTrunk; } // FIRE-PLAY-2: how long lit (the flame runs on from it), the sputter sign, oil on a trunk

        public readonly List<WorldFire> Fires = new List<WorldFire>();
        public readonly List<Lying> Wood = new List<Lying>();
        public readonly List<WorldSpill> Spills = new List<WorldSpill>();
        public readonly List<Lying> Hands = new List<Lying>();
        public int Matches; public float OilL, Hurt, HurtNow, SceneS; public int Chops; public bool TreeDown;
        public Vector3 TreeAt { get; private set; } // today's far tree (Trees[0])
        // FOREST-1: the standing dead trees: [0] today's far tree, then the stand at the camp's side
        public sealed class StandTree { public Transform T; public Vector3 At; public float Dia, Len; public int Chops, Blows; public bool Down, Thin, Snag; public float LeanDeg; public Vector2Int Gives; public TrunkRig Rig; }
        public readonly List<StandTree> Trees = new List<StandTree>();
        public Vector3 PlateAt { get; private set; }
        public Vector3 FireAt { get; private set; }
        public string LastSay { get; private set; } = "";
        public bool InputOn = true, DebugShown;
        public FireSceneSettings Settings => settings;
        public BurnSettings B => settings.burn;
        public OneRig One => one;
        public bool Ready => one && one.Ready && bound != null && bound == one.Valley.Ground;

        public const string FireHelp =
            "FIRE   F tap: pick up a piece, grab / drop the trunk's end   F hold: the axe (the dead tree, rounds off the trunk, a round in front splits into logs)   X put one in the fire   Q lay one down here   C strike a match\n" +
            "V throw a shovel of snow on the fire   L lay a new fire place (Shift+L on stones)   O pour oil   K shoot   I fire readout";

        SnowRig Snow => one.Snow;
        GroundData bound; GridFireSnow gsnow; Transform root, tree, plate; System.Random rng; float chopAt, spreadAt, sayUntil, shelterAt;
        TrunkRig trunk; TapHold fPress; // TRUNK-1 step 4: the felled tree is one trunk; F tap / hold
        Text sayText, handsText, debugText, burnText; Image hurtFlash; Texture2D edgeTex; float burnShow; bool helpSet; Material woodLit, stoneMat, plateMat, oilMat;

        void Start()
        {
            if (!one || !settings) { Debug.LogError("FireRig: needs the OneRig and its settings"); enabled = false; return; }
            aimedFn = Trunk; TrunkRig.Aimed = aimedFn; // CUT-1: key 9 acts on the trunk F would act on
            one.OwnFireKey = false;
            if (one.Snow) { one.Snow.OwnFire = false; one.Snow.ExtraHeat = HeatAtChest; }
            WalkerEnv.Add(env = new FireEnv(this)); // ENV-ALL: fire hurt for every walker, not only the player
            root = new GameObject("Fire scene").transform; root.SetParent(transform, false);
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            woodLit = new Material(lit) { color = settings.wetWood }; stoneMat = new Material(lit) { color = new Color(0.32f, 0.32f, 0.33f) };
            plateMat = new Material(lit) { color = new Color(0.45f, 0.47f, 0.5f) }; plateMat.SetFloat("_Metallic", 0.8f);
            oilMat = new Material(lit) { color = new Color(0.03f, 0.03f, 0.03f) }; oilMat.SetFloat("_Smoothness", 0.9f);
            MakeHud();
        }

        FireEnv env;
        void OnDestroy() { if (TrunkRig.Aimed == aimedFn) TrunkRig.Aimed = null; WalkerEnv.Remove(env); foreach (var m in new[] { woodLit, stoneMat, plateMat, oilMat, handFlameMat }) if (m) Destroy(m); if (edgeTex) Destroy(edgeTex); }

        // ---------------- the start ----------------
        public void Setup()
        {
            bound = one.Valley.Ground; gsnow = new GridFireSnow(Snow.Field); rng = new System.Random(settings.seed);
            for (int k = root.childCount - 1; k >= 0; k--) Destroy(root.GetChild(k).gameObject);
            Fires.Clear(); Wood.Clear(); Spills.Clear(); Hands.Clear(); tosses.Clear(); brands.Clear(); brandHeld.Clear();
            Matches = B.startMatches; OilL = settings.canL; Hurt = HurtNow = 0f; Chops = 0; TreeDown = false; SceneS = 0f;
            if (trunk) trunk.Remove(); // TRUNK-1: start over = the tree standing again, no trunk
            foreach (var r in TrunkRig.All.ToArray()) if (r && r != trunk && (r.name.Contains("piece") || r.name.Contains("forest"))) { r.Remove(); Destroy(r.gameObject); } // CUT-1 / FOREST-1: the pieces and the stand's trunks go
            Trees.Clear();

            var ds = one.DaySettings.clock;
            B.DayS = DayClock.CycleS(ds); // the burn clock follows the day: 24 h of wood in one game day (x48 for 20 + 10 min)
            if (settings.liveStart) one.Clock.Set(DayClock.DayS(ds) * Mathf.Clamp01((settings.liveStartHour - 7f) / 12f)); // TRUNK8 Lead: the morning, the loop in daylight
            else one.Clock.Set(DayClock.DayS(ds) - DayClock.TurnS(ds) - settings.startBeforeDuskS);
            Snow.SetWeatherNow(WeatherKind.Calm); Snow.Weather.WindAdd = settings.windStartMs;

            // the fire in embers ahead of the player, on the nearest grid point (its pit is centred on the grid)
            var p = one.Valley.Player.transform; var fwd = p.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 0.01f ? fwd.normalized : Vector3.forward;
            var fa = Snap(p.position + fwd * settings.fireAhead);
            // a fire that has burned down to embers has long melted through the snow under it to the ground (since the valley got its
            // packed base, 15 cm of crust lay under the start fire and its meltwater soaked every new piece: two logs never made it big)
            gsnow.Melt(new Vector2(fa.x, fa.z), B.baseRadius, 5f); fa = Snap(fa);
            var f = AddFire(fa, false, true);
            if (settings.liveStart)
            {
                // TRUNK8 Lead: a LIVE fire safe to leave for one trip: twigs + logs lit and burned in for a game minute, then the rounds on
                // and half a minute more (the same steps as the probe; the burn rules are unchanged)
                var calm = new FireWeather(2f);
                for (int k = 0; k < 6; k++) f.B.Add(FuelPiece.Wood(settings.twig.x, settings.twig.y, settings.deadWet));
                for (int k = 0; k < settings.liveLogs; k++) f.B.Add(FuelPiece.Wood(settings.log.x, settings.log.y, settings.deadWet));
                int m = 1; f.B.Strike(B, ref m, calm); for (int k = 0; k < 60; k++) f.B.Step(B, 1f, calm, gsnow);
                for (int k = 0; k < settings.liveRounds; k++) f.B.Add(FuelPiece.Wood(settings.round.x, settings.round.y, settings.deadWet));
                // FIRE-PLAY-3: rounds now catch on the catch curve (not at once): half a minute more, then on until they have caught (at most 3 min)
                for (int k = 0; k < 180 && (k < 30 || f.B.LitCount < f.B.Pieces.Count); k++) f.B.Step(B, 1f, calm, gsnow);
            }
            else
            {
                f.B.CoalsKg = settings.startCoalsKg; f.B.Kw = settings.startKw;
                f.B.Add(FuelPiece.Wood(settings.branch.x * 0.4f, settings.branch.y, settings.dampWet)); // a half-burned damp stub
                f.B.Step(B, 0.02f, new FireWeather(Snow.Weather.WindMs), gsnow);
            }
            FireAt = f.V.transform.position;

            // damp branches and twigs lying round it
            for (int k = 0; k < settings.dampBranches + settings.dampTwigs; k++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = Mathf.Lerp(settings.lyingRing.x, settings.lyingRing.y, (float)rng.NextDouble());
                bool twig = k >= settings.dampBranches; var size = twig ? settings.twig : settings.branch;
                Drop(new Vector3(fa.x + Mathf.Cos(a) * r, 0f, fa.z + Mathf.Sin(a) * r), FuelPiece.Wood(size.x, size.y, settings.dampWet * (0.85f + 0.3f * (float)rng.NextDouble())), twig ? "twig" : "branch");
            }

            // the dead tree, toward the middle of the valley, and the metal plate across from it
            var g = bound; var mid = new Vector3(g.Origin.x + g.SizeX / 2f, 0f, g.Origin.y + g.SizeZ / 2f);
            var dir = mid - fa; dir.y = 0f; dir = dir.sqrMagnitude > 1f ? dir.normalized : fwd;
            TreeAt = Inside(fa + dir * settings.treeDistance, 8f); AddTree(TreeAt, settings.treeDiaM, 7f, false);
            MakeStand(fa, dir); // FOREST-1
            // TRUNK7 Lead: a small DRY pile beside the fire (twigs + split logs), off to the side away from the tree
            { var away = fa - TreeAt; away.y = 0f; away = away.sqrMagnitude > 1e-3f ? away.normalized : -fwd; var pside = new Vector3(-away.z, 0f, away.x);
              var pile = fa + (away * 0.6f + pside * 0.8f).normalized * settings.dryPileM;
              for (int k = 0; k < settings.dryPileTwigs + settings.dryPileLogs + settings.dryPileRounds; k++)
              {
                  if (k >= settings.dryPileTwigs + settings.dryPileLogs) { Drop(pile + new Vector3(0.6f, 0f, -0.4f), FuelPiece.Wood(settings.round.x, settings.round.y, settings.deadWet), "round", 0.4f); continue; }
                  bool twig = k < settings.dryPileTwigs; float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = 0.15f + 0.35f * (float)rng.NextDouble();
                  Drop(pile + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), twig ? FuelPiece.Wood(settings.twig.x, settings.twig.y, settings.deadWet) : FuelPiece.Wood(settings.log.x, settings.log.y, settings.deadWet), twig ? "twig" : "log");
              } }
            var side = Vector3.Cross(Vector3.up, dir);
            PlateAt = Inside(fa + side * settings.plateDistance, 5f); MakePlate(PlateAt);

            // the player beside the fire, facing it
            var stand = fa - fwd * 1.5f;
            one.Move.Place(new Vector3(stand.x, g.SurfaceHeight(stand.x, stand.z), stand.z), Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg);
            Say(settings.liveStart ? "the fire is burning. morning: get wood before night." : "a fire in embers. night is coming.");
        }

        Vector3 Snap(Vector3 at) { bound.Nearest(at.x, at.z, out int i, out int j); var q = bound.PointAt(i, j); return q; }
        Vector3 Inside(Vector3 at, float margin)
        {
            var g = bound; at.x = Mathf.Clamp(at.x, g.Origin.x + margin, g.Origin.x + g.SizeX - margin); at.z = Mathf.Clamp(at.z, g.Origin.y + margin, g.Origin.y + g.SizeZ - margin);
            at.y = g.SurfaceHeight(at.x, at.z); return at;
        }
        Vector3 OnSurface(Vector3 at) { at.y = bound.SurfaceHeight(at.x, at.z); return at; }

        public WorldFire AddFire(Vector3 at, bool stones, bool spot)
        {
            at = Snap(at);
            var f = new WorldFire { B = new Burn(new Vector2(at.x, at.z), stones), Spot = spot };
            f.V = FireView.Make(root, settings, "Fire " + Fires.Count); f.V.transform.position = at;
            if (stones)
            {
                f.Stones = new GameObject("Stones").transform; f.Stones.SetParent(f.V.transform, false);
                for (int k = 0; k < 8; k++)
                {
                    var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); s.name = "Stone"; Destroy(s.GetComponent<Collider>());
                    s.GetComponent<Renderer>().sharedMaterial = stoneMat; s.transform.SetParent(f.Stones, false);
                    float a = k * Mathf.PI / 4f; s.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.55f, 0.05f, Mathf.Sin(a) * 0.55f);
                    s.transform.localScale = new Vector3(0.28f, 0.18f, 0.24f);
                }
            }
            Fires.Add(f); return f;
        }

        public Lying Drop(Vector3 at, FuelPiece p, string kind, float lenM = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name = kind; Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().material = woodLit; go.transform.SetParent(root, false);
            float len = lenM > 0f ? lenM : kind == "round" ? 0.4f : kind == "log" ? 0.9f : kind == "branch" ? 0.55f : settings.twigLenM;
            float th = kind == "twig" ? HandfulM(settings.twig, settings.twigLenM, p.Wet) : kind == "round" ? p.Cm / 100f : Mathf.Max(0.02f, p.Cm / 100f * 1.4f);
            go.transform.localScale = new Vector3(th, len * 0.5f, th);
            go.transform.rotation = Quaternion.Euler(90f, (float)rng.NextDouble() * 360f, 0f);
            at = OnSurface(at); go.transform.position = at + Vector3.up * th * 0.5f;
            var l = new Lying { P = p, T = go.transform, Kind = kind }; Wood.Add(l); Tint(l); return l;
        }
        void Tint(Lying l) { var c = Color.Lerp(settings.dryWood, settings.wetWood, Mathf.Clamp01(l.P.Wet / 0.6f)); l.T.GetComponent<Renderer>().material.color = l.P.Charred ? Color.Lerp(c, settings.charredWood, 0.8f) : c; }

        // a standing dead tree of its size (today's: 0.4 m thick, 7 m tall, 0.3 m of it in the snow); FOREST-1: any size
        // FOREST-1 ref: a broken snag has no stubs and a slanted broken top; a leaner tips from its foot by leanDeg
        StandTree AddTree(Vector3 at, float dia, float len, bool thin, bool snag = false, float leanDeg = 0f, float leanYaw = 0f)
        {
            // an unscaled holder at the stem's middle (so stubs are not sheared by the stem's scale); the stem keeps the name
            // "Dead tree" (its collider reads as wood)
            var tree = new GameObject(snag ? "Dead snag" : "Standing tree").transform; tree.SetParent(root, false); tree.position = at + Vector3.up * (len * 0.5f - 0.3f);
            Transform Part(PrimitiveType pt, string name, Vector3 scale, Vector3 pos, Quaternion rot, bool collide)
            {
                var c = GameObject.CreatePrimitive(pt).transform; c.name = name; if (!collide) Destroy(c.GetComponent<Collider>());
                c.GetComponent<Renderer>().sharedMaterial = woodLit; c.SetParent(tree, false); c.localScale = scale; c.localPosition = pos; c.localRotation = rot; return c;
            }
            Part(PrimitiveType.Cylinder, "Dead tree", new Vector3(dia, len * 0.5f, dia), Vector3.zero, Quaternion.identity, true);
            // short stubs up the stem (thin: six little ones from low on, like dead spruce; thick: four heavier ones up top)
            int stubs = snag ? 0 : thin ? 6 : 4; float bw = thin ? 0.035f : 0.09f, bl = thin ? 0.4f : 0.7f;
            for (int k = 0; k < stubs; k++)
            {
                float h = thin ? Mathf.Lerp(-0.25f, 0.42f, k / (float)Mathf.Max(1, stubs - 1)) * len : (0.08f + 0.09f * k) * len;
                var q = Quaternion.Euler(thin ? 72f : 58f, k * 97f + leanYaw, 0f);
                Part(PrimitiveType.Cylinder, "Dead branch", new Vector3(bw, bl * 0.5f, bw), new Vector3(0f, h, 0f) + q * Vector3.up * (bl * 0.5f + dia * 0.3f), q, false);
            }
            if (snag) Part(PrimitiveType.Cube, "Broken top", new Vector3(dia * 0.8f, 0.5f, dia * 0.45f), new Vector3(dia * 0.2f, len * 0.5f + 0.2f, 0f), Quaternion.Euler(0f, 0f, 16f), false);
            if (leanDeg > 0f) { var foot = at + Vector3.up * -0.3f; var lq = Quaternion.AngleAxis(leanDeg, Quaternion.Euler(0f, leanYaw, 0f) * Vector3.right); tree.position = foot + lq * (tree.position - foot); tree.rotation = lq; }
            var g = settings.treeGives; float f = Mathf.Clamp01(dia / settings.treeDiaM);
            var st = new StandTree { T = tree, At = at, Dia = dia, Len = len, Thin = thin, Snag = snag, LeanDeg = leanDeg, Blows = FellBlows(settings, dia), Gives = new Vector2Int(Mathf.Max(1, Mathf.RoundToInt(g.x * f)), Mathf.Max(thin ? 0 : 1, Mathf.RoundToInt(g.y * f))) };
            Trees.Add(st); return st;
        }
        // FOREST-1: axe blows to fell a tree: the notch goes through its cross-section (today's 0.4 m tree = chopsToFell); never under 2
        public static int FellBlows(FireSceneSettings s, float dia) => Mathf.Max(2, Mathf.RoundToInt(s.chopsToFell * (dia / s.treeDiaM) * (dia / s.treeDiaM)));
        // FOREST-1 (director 12-11): the first camp at the edge of a dead-tree stand: forestTrees on the camp's side away from the
        // plate, the nearest forestNearM from the fire, the rest out to about forestFarM, each 2.5-6 m from its nearest neighbour;
        // the nearest is a thin pole, then thin and thick half and half; its own seed, so every run has the same stand
        // KNOWN FAULTS (FOREST-1, Lead 12-11, left for now): a felled tree passes through standing trees and other lying trunks
        // (no collision between stems); it can lie across a standing one, and the axe then needs the crosshair on that stem.
        void MakeStand(Vector3 fa, Vector3 dir)
        {
            int n = settings.forestTrees; if (n <= 0) return;
            var side = -Vector3.Cross(Vector3.up, dir); var r = new System.Random(settings.forestSeed);
            var spots = StandSpots(new Vector2(fa.x, fa.z), new Vector2(side.x, side.z), n, settings.forestNearM, settings.forestFarM, settings.forestGapM, settings.forestClearM, r);
            var kind = StandKinds(spots.Count, settings.thickShare, settings.snagShare, settings.leaners, r, out var lean);
            for (int k = 0; k < spots.Count; k++)
            {
                float u = (float)r.NextDouble(), v = (float)r.NextDouble(), lw = (float)r.NextDouble();
                var dz = kind[k] == 0 ? settings.poleDiaM : kind[k] == 1 ? settings.thickDiaM : settings.snagDiaM;
                var lz = kind[k] == 0 ? settings.poleLenM : kind[k] == 1 ? settings.thickLenM : settings.snagLenM;
                float ld = lean[k] ? Mathf.Lerp(settings.leanDeg.x, settings.leanDeg.y, lw) : 0f;
                AddTree(Inside(new Vector3(spots[k].x, 0f, spots[k].y), 8f), Mathf.Lerp(dz.x, dz.y, u), Mathf.Lerp(lz.x, lz.y, v), kind[k] == 0, kind[k] == 2, ld, lw * 360f);
            }
        }
        // the stand's mix (tested): 0 thin pole, 1 thick, 2 broken snag; the first (nearest) is always a thin pole and never leans;
        // thick and snag counts are their shares of n rounded half up, the rest thin; `leaners` standing (not snag) trees lean
        public static int[] StandKinds(int n, float thickShare, float snagShare, int leaners, System.Random r, out bool[] lean)
        {
            var kind = new int[n]; lean = new bool[n]; if (n == 0) return kind;
            int thick = Mathf.FloorToInt(n * thickShare + 0.5f), snag = Mathf.FloorToInt(n * snagShare + 0.5f);
            var order = new List<int>(); for (int k = 1; k < n; k++) order.Add(k);
            for (int k = order.Count - 1; k > 0; k--) { int j = r.Next(k + 1); (order[k], order[j]) = (order[j], order[k]); }
            int c = 0; for (int k = 0; k < thick && c < order.Count; k++) kind[order[c++]] = 1; for (int k = 0; k < snag && c < order.Count; k++) kind[order[c++]] = 2;
            int l = 0; for (int k = order.Count - 1; k >= 0 && l < leaners; k--) if (kind[order[k]] != 2) { lean[order[k]] = true; l++; }
            return kind;
        }
        // the stand's spots (tested): the first on `dir` at `near`; each next one 2.5-6 m from a tree already placed, within 45 deg of
        // `dir`, between near and far from the fire, never nearer than gap.x to another (so its nearest neighbour is gap.x..gap.y)
        public static List<Vector2> StandSpots(Vector2 fire, Vector2 dir, int n, float near, float far, Vector2 gap, float clear, System.Random r)
        {
            dir = dir.normalized; var o = new List<Vector2> { fire + dir * Mathf.Max(near, clear) };
            for (int k = 1; k < n; k++)
                for (int t = 0; t < 2000; t++)
                {
                    var from = o[r.Next(o.Count)]; float a = (float)r.NextDouble() * Mathf.PI * 2f, d = Mathf.Lerp(gap.x, gap.y, (float)r.NextDouble());
                    var c = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d; float fd = Vector2.Distance(c, fire);
                    if (fd < Mathf.Max(near, clear) || fd > far || Vector2.Angle(c - fire, dir) > 45f) continue;
                    bool ok = true; foreach (var q in o) if (Vector2.Distance(q, c) < gap.x) { ok = false; break; }
                    if (ok) { o.Add(c); break; }
                }
            return o;
        }
        // FOREST-1 gate run: the standing tree the axe fells, only if it is looked at more than a lying trunk in cutting reach
        // (at a cut stance in the stand a tree 2 m off took the blows meant for the trunk)
        public StandTree AxeTree()
        {
            var st = TreeInReach(); if (st == null) return null;
            var tr = Trunk(); if (!tr || !tr.Has || tr.T.Held) return st;
            var me = one.Valley.Player.transform.position; if (tr.Distance(me) > CutReachM) return st;
            var c = one.Valley.Camera.transform; var aim = new Vector2(c.forward.x, c.forward.z); var eye = Xz(c.position);
            if (CrosshairOnTree(aim, eye, Xz(st.At), st.Dia * 0.5f)) return st; // FOREST-1 Lead: the tree under the crosshair wins
            float tc = AimCost(TrunkRules.Closest(Xz(tr.T.Head), Xz(tr.T.Tail), Xz(me))), sc = AimCost(new Vector2(st.At.x, st.At.z));
            return sc <= tc ? st : null;
        }
        // the crosshair (flat aim from the camera) is on a standing stem: within its half-width seen from the eye, plus a little
        public const float OnTreeSlackDeg = 4f;
        public static bool CrosshairOnTree(Vector2 aim, Vector2 eye, Vector2 tree, float radius)
        {
            var e = tree - eye; float d = e.magnitude; if (d < 1e-3f || aim.sqrMagnitude < 1e-6f) return true;
            return Vector2.Angle(aim, e) <= Mathf.Atan2(radius, d) * Mathf.Rad2Deg + OnTreeSlackDeg;
        }
        // the standing tree the axe works on: in reach (2.6 m), the one looked at
        public StandTree TreeInReach()
        {
            if (one == null || one.Valley == null || !one.Valley.Player) return null;
            var pp = PlayerXZ; StandTree best = null; float bc = float.MaxValue;
            foreach (var t in Trees) { if (t.Down) continue; var at = new Vector2(t.At.x, t.At.z); if (Vector2.Distance(pp, at) > 2.6f) continue; float c = AimCost(at); if (c < bc) { bc = c; best = t; } }
            return best;
        }
        void MakePlate(Vector3 at)
        {
            var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; post.name = "Post"; post.SetParent(root, false);
            post.GetComponent<Renderer>().sharedMaterial = woodLit; post.localScale = new Vector3(0.08f, 0.7f, 0.08f); post.position = at + Vector3.up * 0.7f;
            plate = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; plate.name = "Metal plate"; plate.SetParent(root, false);
            plate.GetComponent<Renderer>().sharedMaterial = plateMat; plate.localScale = new Vector3(0.7f, 0.5f, 0.03f);
            plate.position = at + Vector3.up * 1.55f; var to = FireAt - at; to.y = 0f; plate.rotation = Quaternion.LookRotation(to.sqrMagnitude > 0.01f ? to : Vector3.forward);
        }

        // ---------------- the frame ----------------
        // JOB 3: OneRig sets the ambient in its LateUpdate; this runs after it (execution order) and adds the night sky fill
        void LateUpdate()
        {
            if (helpSet && Snow && !Snow.HelpShown) Snow.HelpShown = true; // TRUNK7: H is ours here (OneRig's H would hide the short line)
            if (!one || !one.Ready || one.Clock == null || !settings) return;
            float dark = 1f - Mathf.Clamp01(one.Clock.Light);
            if (dark > 0.001f) RenderSettings.ambientLight += settings.nightSkyFill * dark;
        }

        void Update()
        {
            if (!one || !one.Ready || one.Clock == null) return;
            if (bound != one.Valley.Ground) Setup();
            if (!helpSet && Snow.HelpReady) { helpSet = true; ApplyHelp(); }
            if (one.Valley.Camera) one.Valley.Camera.LookDownMin = settings.lookDownDeg; // FIRE-PLAY-1: look down at the ground at the feet
            float rdt = Time.deltaTime, gdt = rdt * Snow.TimeScale;
            if (InputOn) Keys(rdt);
            float handKg = 0f; foreach (var l in Hands) handKg += l.P.Kg + Mathf.Max(0f, l.P.Water);
            one.Valley.Player.SetLoad(this, handKg); // MOVE-LOAD: the pieces in the hands (wood + the water in it)
            Step(gdt);
            Show(rdt);
            Hud();
        }

        // one world step of gdt game seconds (the play check calls it too)
        public void Step(float gdt)
        {
            if (gdt <= 0f || bound == null) return;
            SceneS += gdt;
            Snow.Weather.WindAdd = Mathf.Lerp(settings.windStartMs, settings.windRiseToMs, Mathf.Clamp01(SceneS / Mathf.Max(1f, settings.windRiseS)));
            float wind = Snow.Weather.WindMs, fall = Snow.Weather.FallCmPerHour / 3600f; // fresh snow ~100 kg/m3: 1 cm = 1 kg/m2 of water
            var toward = Snow.WindToward;
            bool rays = Time.unscaledTime >= shelterAt; if (rays) shelterAt = Time.unscaledTime + 0.25f;
            SetNearKw(wind);

            for (int k = Fires.Count - 1; k >= 0; k--)
            {
                var f = Fires[k];
                if (rays) f.Shelter = Snow.FireShelterAt(FirePos(f)); f.B.PitInShelter = true; // FIRE-PLAY-3: the rays read the snow surface, its own melted pit included: Burn must not add the pit again
                f.B.Step(B, gdt, new FireWeather(wind, f.Shelter, fall), gsnow);
                // FIRE-PLAY-1: a spread-made fire that has burned out goes and leaves its charred pieces on the ground (no plate);
                // the fire places the player made stay
                if (!f.Spot && !f.B.Alive) { foreach (var p in LeftOnGround(f.B)) Drop(OnSurface(new Vector3(f.B.At.x + ((float)rng.NextDouble() - 0.5f) * 0.4f, 0f, f.B.At.y + ((float)rng.NextDouble() - 0.5f) * 0.4f)), p, KindOf(settings, p)); Destroy(f.V.gameObject); Fires.RemoveAt(k); }
            }
            JoinSideFires();
            foreach (var sp in Spills)
            {
                foreach (var f in Fires) if (!sp.S.Lit && (f.B.Size >= FireSize.Small || f.B.LitCount > 0) && Vector2.Distance(f.B.At, sp.S.At) <= sp.S.Radius + 0.3f) sp.S.LightByFlame(); // FIRE-PLAY-2: any flame, a brand's too
                sp.S.Step(B, gdt);
            }
            StepOil(gdt);
            StepTrunks();

            // the wood lying about: snowfall wets it in the open; the heat at its spot dries it (Burn.DryBeside)
            foreach (var l in Wood)
            {
                var xz = new Vector2(l.T.position.x, l.T.position.z); float heat = HeatAt(xz, 1f);
                if (fall > 0f) l.P.Water += fall * settings.pieceCatchM2 * gdt;
                Burn.DryBeside(B, ref l.P, heat, gdt);
            }
            foreach (var h in Hands) if (!h.P.Lit) Burn.DryBeside(B, ref h.P, HeatAt(PlayerXZ, 1f), gdt);
            StepBrands(gdt, wind, fall);

            // spread (rule 6): every burning thing against every piece lying near it, and a burning spill under a fire's wood
            if (Time.unscaledTime >= spreadAt) { spreadAt = Time.unscaledTime + settings.spreadEveryS; Spread_(); }

            // rule 8: standing in a flame or a burning spill
            HurtNow = HurtAt(PlayerXZ);
            Hurt += HurtNow * gdt;
        }
        // rule 8 at any point (ENV-ALL: every walker reads it through FireEnv)
        public float HurtAt(Vector2 pp)
        {
            float h = 0f;
            foreach (var f in Fires) h += f.B.HurtPerS(B, Vector2.Distance(pp, f.B.At));
            foreach (var sp in Spills) if (sp.S.Lit && sp.S.Covers(pp)) h += B.hurtPerKw * 10f;
            return h;
        }

        void Spread_()
        {
            for (int k = Wood.Count - 1; k >= 0; k--)
            {
                var l = Wood[k]; var xz = new Vector2(l.T.position.x, l.T.position.z);
                float best = 0f; WorldFire into = null;
                foreach (var f in Fires)
                {
                    if (!f.B.Alive || f.B.Kw <= 0f) continue; float d = Vector2.Distance(xz, f.B.At);
                    if (d < 4f && Spread.Catches(B, f.B.Kw, d, l.P, Snow.Weather.WindMs)) { best = Mathf.Max(best, f.B.Kw); if (d <= B.baseRadius + 0.3f) into = f; }
                }
                foreach (var sp in Spills)
                {
                    if (!sp.S.Lit) continue; float d = Mathf.Max(0f, Vector2.Distance(xz, sp.S.At) - sp.S.Radius);
                    if (d < 4f && Spread.Catches(B, sp.S.Kw, d, l.P, Snow.Weather.WindMs)) best = Mathf.Max(best, sp.S.Kw);
                }
                if (best <= 0f) continue;
                Wood.RemoveAt(k); Destroy(l.T.gameObject);
                if (into != null) { into.B.Add(l.P); continue; }
                var nf = AddFire(l.T.position, false, false); nf.B.Add(l.P);
                var q = nf.B.Pieces[0]; q.Lit = true; nf.B.Pieces[0] = q; nf.B.Kw = B.matchKw;
                Say($"the {l.Kind} caught");
            }
            foreach (var sp in Spills)
            {
                if (!sp.S.Lit) continue;
                foreach (var f in Fires)
                {
                    float d = Mathf.Max(0f, Vector2.Distance(f.B.At, sp.S.At) - sp.S.Radius); if (d > 3f) continue;
                    for (int i = 0; i < f.B.Pieces.Count; i++) { var p = f.B.Pieces[i]; if (!p.Lit && Spread.Catches(B, sp.S.Kw, d, p, Snow.Weather.WindMs)) { p.Lit = true; f.B.Pieces[i] = p; } }
                }
            }
        }

        // FIRE-PLAY-1b: each fire's held heat from the other fires and burning spills near by, by the spread rule (Spread.HeldKw): the
        // same number the spread test lights a lying piece with, so what caught from a neighbour stays alight while it holds
        void SetNearKw(float wind)
        {
            foreach (var f in Fires)
            {
                float best = 0f;
                foreach (var g in Fires) { if (g == f || !g.B.Alive || g.B.Kw <= 0f) continue; float d = Vector2.Distance(f.B.At, g.B.At); if (d < 4f) best = Mathf.Max(best, Spread.HeldKw(B, Spread.Reaching(B, g.B.Kw, d), wind)); }
                foreach (var sp in Spills) { if (!sp.S.Lit) continue; float d = Mathf.Max(0f, Vector2.Distance(f.B.At, sp.S.At) - sp.S.Radius); if (d < 4f) best = Mathf.Max(best, Spread.HeldKw(B, Spread.Reaching(B, sp.S.Kw, d), wind)); }
                f.B.NearKw = best;
            }
        }

        // ---------------- heat: the one heat field ----------------
        // felt heat (deg C) at a point from every fire and burning spill; openShare < 1 when ground stands between
        public float HeatAt(Vector2 xz, float openShare)
        {
            float h = 0f, wind = Snow.Weather.WindMs; var toward = Snow.WindToward;
            foreach (var f in Fires) if (f.B.Kw > 0f) h += f.B.HeatAt(B, xz, toward, wind, 0f, openShare);
            foreach (var sp in Spills) if (sp.S.Lit && sp.S.Kw > 0f) h += SpillHeat(sp.S, xz);
            return h;
        }
        float SpillHeat(OilSpill s, Vector2 xz)
        {
            float kw = s.Kw, reach = B.reachPerSqrtKw * Mathf.Sqrt(kw), d = Mathf.Max(0f, Vector2.Distance(xz, s.At) - s.Radius);
            if (d >= reach) return 0f; float t = 1f - d / reach; return Mathf.Min(B.heatMaxC, kw * B.heatCPerKw) * t * t;
        }
        // SnowRig.ExtraHeat: the heat at the player's chest, ground between the fire and the chest cuts it
        float HeatAtChest(Vector3 chest)
        {
            if (bound == null) return 0f;
            float h = 0f, wind = Snow.Weather.WindMs; var toward = Snow.WindToward; var xz = new Vector2(chest.x, chest.z);
            float blocked = Snow.Settings.fire.blockedShare;
            foreach (var f in Fires)
            {
                if (f.B.Kw <= 0f) continue; var src = FirePos(f) + Vector3.up * 0.5f;
                h += f.B.HeatAt(B, xz, toward, wind, 0f, Open(src, chest) ? 1f : blocked);
            }
            foreach (var sp in Spills) if (sp.S.Lit) h += SpillHeat(sp.S, xz);
            return FeltCap(h, settings.feltFireMaxC);
        }
        // Lead call 12-11: the felt fire heat stays as it is up to half the cap, then eases toward the cap (never past it)
        // fix c: the twigs in one twig piece (a handful), from its mass, one twig's size and dry wood density (TrunkSettings.dryKgM3, with the piece's water)
        public static int TwigsInHandful(Vector3 twig, float lenM, float wet) => Mathf.Max(1, Mathf.RoundToInt(twig.x * (1f + wet) / GE.Survival.Haul.Trunk.Mass(lenM, twig.y / 200f, new TrunkSettings().dryKgM3, wet)));
        // the handful's thickness on the ground: the twigs side by side, packed about 60%
        public static float HandfulM(Vector3 twig, float lenM, float wet) => twig.y / 100f * Mathf.Sqrt(TwigsInHandful(twig, lenM, wet) / 0.6f);

        public static float FeltCap(float h, float cap)
        {
            if (cap <= 0f || h <= 0f) return Mathf.Max(0f, h);
            float knee = cap * 0.5f; if (h <= knee) return h;
            float room = cap - knee; return knee + room * (1f - Mathf.Exp(-(h - knee) / room));
        }
        bool Open(Vector3 a, Vector3 b)
        {
            var d = b - a; float len = d.magnitude; if (len < 0.5f) return true; d /= len;
            for (float s = 0.5f; s < len; s += 0.4f) { var q = a + d * s; if (bound.SurfaceHeight(q.x, q.z) > q.y + 0.05f) return false; }
            return true;
        }

        public Vector3 FirePos(WorldFire f) => new Vector3(f.B.At.x, bound.SurfaceHeight(f.B.At.x, f.B.At.y), f.B.At.y);
        Vector2 PlayerXZ { get { var p = one.Valley.Player.transform.position; return new Vector2(p.x, p.z); } }

        // ---------------- what the player does (the keys, and the play check) ----------------
        public WorldFire NearestFire(Vector2 xz, float within)
        {
            WorldFire best = null; float bd = within;
            foreach (var f in Fires) { float d = Vector2.Distance(xz, f.B.At); if (d <= bd) { bd = d; best = f; } }
            return best;
        }

        public bool PickUp()
        {
            if (Hands.Count >= settings.handsHold || HoldsBigRound) { Say("hands full"); return false; }
            var best = Pickable(out _); // TRUNK6: the one looked at, not the nearest
            if (best == null) { if (HotRoundInReach()) Say("the round is burning: too hot to carry"); return false; }
            if (best.T == null) return TakeFromFire(tapFire, tapIdx); // FIRE-PLAY-1: out of a side fire
            Wood.Remove(best); best.T.gameObject.SetActive(false); Hands.Add(best); Say(Describe(best)); return true;
        }

        public bool IntoFire()
        {
            if (Hands.Count == 0) { Say("nothing in your hands"); return false; }
            var f = FeedTarget(); if (f == null) { if (Hands[Hands.Count - 1].P.Lit) return LayDown(); Say("no fire in reach"); return false; } // FIRE-PLAY-1: the one aimed at; reach grows with the fire
            var l = Hands[Hands.Count - 1]; Hands.RemoveAt(Hands.Count - 1); f.B.AddKeepLit(B, l.P); GiveBrand(l, f.B); Toss(l, f); // a brand goes in still lit
            return true;
        }

        public bool LayDown()
        {
            if (Hands.Count == 0) return false;
            var p = one.Valley.Player.transform; var l = Hands[Hands.Count - 1]; Hands.RemoveAt(Hands.Count - 1);
            var at = OnSurface(p.position + p.forward * 0.7f);
            if (l.P.Lit) { LayBrand(l, at); return true; } // FIRE-PLAY-1: a brand laid down is a small fire; FIRE-PLAY-2: in a fire lay it lights the lay, by dry wood it lights it, on oil it lights the oil
            l.T.gameObject.SetActive(true);
            l.T.position = at + Vector3.up * l.T.localScale.x * 0.5f; Wood.Add(l); return true;
        }

        public Burn.LightResult StrikeMatch()
        {
            var f = NearestFire(PlayerXZ, settings.fireReachM);
            if (MatchOnOil(f, out var oilR)) return oilR; // FIRE-PLAY-2: oil in reach, nearer than the fire place
            if (f == null) { Say("no fire place in reach"); return Burn.LightResult.NoDryTinder; }
            var r = f.B.Strike(B, ref Matches, new FireWeather(Snow.Weather.WindMs, f.Shelter));
            Say(r == Burn.LightResult.Lit ? $"the match took  ({Matches} left)" :
                r == Burn.LightResult.NoDryTinder ? (ThickDryIn(f) ? $"the match burned down: too thick to catch, put dry twigs in  ({Matches} left)" : $"the match burned down, nothing dry to catch  ({Matches} left)") : r == Burn.LightResult.NoMatches ? "no matches left" : "it is burning");
            return r;
        }

        // TRUNK6: dry wood is in, but none of it thin enough for a match
        bool ThickDryIn(WorldFire f) { foreach (var p in f.B.Pieces) if (!p.Lit && p.Wet <= B.burnWet && p.Cm > B.tinderMaxCm) return true; return false; }

        public float ThrowSnow()
        {
            var p = one.Valley.Player.transform; var f = NearestFire(PlayerXZ, 3f);
            // the shovel takes from the deepest snow in reach, not only under the boots (the ground by a fire is often scoured or melted bare)
            float bx = p.position.x, bz = p.position.z, bd = Snow.Field.DepthAt(bx, bz), c = Snow.Field.Data.Cell;
            for (float dz = -settings.reachM; dz <= settings.reachM; dz += c)
                for (float dx = -settings.reachM; dx <= settings.reachM; dx += c)
                {
                    if (dx * dx + dz * dz > settings.reachM * settings.reachM) continue;
                    float x = p.position.x + dx, z = p.position.z + dz;
                    if (f != null && Vector2.Distance(new Vector2(x, z), f.B.At) < B.baseRadius + 0.5f) continue; // not out of the fire's own pit
                    float d = Snow.Field.DepthAt(x, z); if (d > bd + 0.02f) { bd = d; bx = x; bz = z; }
                }
            float vol = Snow.Field.Scoop(bx, bz, settings.throwScoopR, settings.throwShare), kg = vol * settings.throwDensity;
            if (vol <= 0f) { Say("no snow here"); return 0f; }
            float most = settings.throwMaxKg / Mathf.Max(1f, settings.throwDensity); // one shovelful at most: the rest stays where it was
            if (vol > most) { Snow.Field.Pile(bx, bz, settings.throwScoopR, vol - most); vol = most; kg = vol * settings.throwDensity; }
            if (f != null) { f.B.ThrowSnow(B, kg); Say("hiss"); }
            else { var at = p.position + p.forward * 1.5f; Snow.Field.Pile(at.x, at.z, 0.6f, vol); }
            return kg;
        }

        public WorldFire NewFirePlace(bool stones)
        {
            var p = one.Valley.Player.transform; var f = AddFire(p.position + p.forward * settings.newFireAhead, stones, true);
            Say(stones ? "a fire place on stones" : "a fire place"); return f;
        }

        public void PourOil()
        {
            if (OilL <= 0f) { Say("the can is empty"); return; }
            float l = Mathf.Min(OilL, settings.pourL); OilL -= l;
            var p = one.Valley.Player.transform; var at = OnSurface(p.position + p.forward * 1.2f); var xz = new Vector2(at.x, at.z);
            var f = NearestFire(xz, B.baseRadius + 0.4f);
            if (f != null) { f.B.PourOil(l); Say($"oil on the fire  ({OilL:0.#} l left)"); return; }
            PourOilAt(at, l);
            Say($"oil on the ground  ({OilL:0.#} l left)");
        }
        public WorldSpill PourOilAt(Vector3 at, float litres)
        {
            var xz = new Vector2(at.x, at.z);
            foreach (var sp in Spills) if (sp.S.Covers(xz)) { sp.S.Pour(B, litres); return sp; }
            var fire = NearestFire(xz, 1.2f);
            var s = new OilSpill(B, xz, litres, Snow.Field.DepthAt(at.x, at.z) > B.bareM, fire != null && fire.B.PoolKg > 0.5f);
            var pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; pool.name = "Oil"; Destroy(pool.GetComponent<Collider>());
            pool.GetComponent<Renderer>().sharedMaterial = oilMat; pool.SetParent(root, false);
            var w = new WorldSpill { S = s, Pool = pool, V = FireView.Make(root, settings, "Oil fire") }; Spills.Add(w); return w;
        }

        // K: one shot where the camera looks. A bullet never lights oil itself; off metal or stone it may throw a spark (rule 7)
        public bool Shoot(Ray ray, out string what)
        {
            what = "nothing";
            Vector3 hit; Surface surf;
            if (Physics.Raycast(ray, out var rh, settings.shotRangeM, ~0, QueryTriggerInteraction.Ignore))
            {
                hit = rh.point; var n = rh.collider.name;
                surf = n == "Metal plate" ? Surface.Metal : n == "Dead tree" || n == "Post" ? Surface.Wood : Surface.Snow;
                if (rh.collider.transform == one.Valley.Player.transform) return false;
            }
            else if (!GroundHit(ray, out hit)) return false;
            else surf = Snow.Field.DepthAt(hit.x, hit.z) > B.bareM ? Surface.Snow : Surface.Ground;
            what = surf.ToString().ToLower();
            bool spark = Spread.ShotSparks(B, surf, (float)rng.NextDouble());
            if (!spark) { Say($"the shot hit {what}"); return false; }
            int litN = 0; var xz = new Vector2(hit.x, hit.z);
            foreach (var sp in Spills)
                if (hit.y - bound.SurfaceHeight(hit.x, hit.z) < 2.5f && Vector2.Distance(xz, sp.S.At) <= sp.S.Radius + settings.sparkReachM && sp.S.LightBySpark(B)) litN++;
            Say(litN > 0 ? "a spark off the " + what + "  - the oil caught" : "a spark off the " + what);
            return litN > 0;
        }
        bool GroundHit(Ray r, out Vector3 at)
        {
            for (float d = 0.5f; d < settings.shotRangeM; d += 0.25f) { at = r.GetPoint(d); if (!bound.Contains(at.x, at.z)) break; if (bound.SurfaceHeight(at.x, at.z) >= at.y) return true; }
            at = default; return false;
        }

        // F by the dead tree: one blow of the axe. The first blows knock down dry twigs; the last fells it into dry wood
        // FOREST-1: any standing tree in reach (the one looked at); blows by its size (FellBlows), twigs and branches by its thickness
        public bool Chop()
        {
            var st = AxeTree(); if (st == null) return false;
            var pp = PlayerXZ; var at0 = st.At; bool far = Trees.Count > 0 && st == Trees[0];
            st.Chops++; if (far) Chops = st.Chops;
            var dry = settings.deadWet; float a0 = (float)rng.NextDouble() * 6.28f;
            Vector3 Around(float r) { float a = a0 + (float)rng.NextDouble() * 6.28f; return at0 + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); }
            if (st.Chops <= Mathf.Min(settings.twigBlows, st.Blows - 1)) { Drop(Around(1.2f), FuelPiece.Wood(settings.twig.x, settings.twig.y, dry), "twig"); Say("dry twigs fell"); }
            else Say("chop");
            if (st.Chops < st.Blows) return true;
            st.Down = true; if (far) TreeDown = true;
            var tree = st.T; float rad = st.Dia * 0.5f, len = st.Len;
            var down = (new Vector3(pp.x, at0.y, pp.y) - at0); down.y = 0f; down = down.sqrMagnitude > 0.01f ? -down.normalized : Vector3.forward;
            tree.position = at0 + down * (len * 0.5f - 0.2f) + Vector3.up * (rad + 0.05f); tree.rotation = Quaternion.FromToRotation(Vector3.up, down);
            var gives = st.Gives;
            for (int k = 0; k < gives.x; k++) Drop(Around(1.5f + k * 0.4f), FuelPiece.Wood(settings.twig.x, settings.twig.y, dry), "twig");
            for (int k = 0; k < gives.y; k++) Drop(at0 + down * (1.5f + k * 1.2f) + Vector3.Cross(Vector3.up, down) * 0.8f, FuelPiece.Wood(settings.branch.x, settings.branch.y, dry), "branch");
            var tr = far ? SceneTrunk() : StandRig(Trees.IndexOf(st)); // TRUNK-1: the stem is one trunk of its real size; the logs come off it with the axe
            if (tr)
            {
                float lift = rad - 0.05f;
                tr.Felled(at0 - down * 0.2f + Vector3.up * lift, at0 + down * (len - 0.2f) + Vector3.up * lift, rad, dry); st.Rig = tr;
                tree.gameObject.SetActive(false);
                Say(st.Snag ? $"the snag is down: one short length, {tr.T.Kg:0} kg, {tr.T.Length:0.0} m" : st.Thin ? $"the pole is down: {tr.T.Kg:0} kg, {tr.T.Length:0.0} m. F by an end to drag it home" : $"the dead tree is down: {tr.T.Kg:0} kg of trunk. Hold F by it to cut rounds");
                return true;
            }
            for (int k = 0; k < settings.treeGives.z; k++) Drop(at0 + down * (1f + k * 1.6f), FuelPiece.Wood(settings.log.x, settings.log.y, dry), "log");
            Say("the dead tree is down: dry wood");
            return true;
        }
        // the scene's own trunk (today's far tree), never one of the stand's or a cut piece
        TrunkRig SceneTrunk()
        {
            if (trunk) return trunk;
            foreach (var r in TrunkRig.All) if (r && !r.name.Contains("piece") && !r.name.Contains("forest")) { trunk = r; return trunk; }
            if (one) { trunk = new GameObject("Trunk").AddComponent<TrunkRig>(); trunk.One = one; }
            return trunk;
        }
        // FOREST-1: a trunk of its own for a stand tree (the scene trunk's rules)
        TrunkRig StandRig(int k)
        {
            var src = SceneTrunk(); if (!src) return null;
            var p = new GameObject($"Trunk forest {k}").AddComponent<TrunkRig>(); p.Rules = src.Rules; p.SnowRules = src.SnowRules; p.ShowInfo = src.ShowInfo; p.One = one ? one : src.One;
            return p;
        }

        // ---- TRUNK-1 step 4: the felled trunk ----
        // CUT-1: a cut in two leaves several trunks (TrunkRig.All). The one F and the HUD act on: the held one, else the one looked
        // at (the aim cost of its nearest point, within cutting reach), else the nearest; with none lying, the scene's own (the fell).
        System.Func<TrunkRig> aimedFn;
        TrunkRig Trunk()
        {
            SceneTrunk();
            if (!one || one.Valley == null || !one.Valley.Player) return trunk;
            var me = one.Valley.Player.transform.position; TrunkRig best = null; float bc = float.MaxValue;
            foreach (var r in TrunkRig.All)
            {
                if (!r || !r.Has) continue; if (r.T.Held) return r;
                float d = r.Distance(me), c = d <= CutReachM && one.Valley.Camera ? AimCost(TrunkRules.Closest(Xz(r.T.Head), Xz(r.T.Tail), Xz(me))) : 1000f + d;
                if (c < bc) { bc = c; best = r; }
            }
            return best ? best : trunk;
        }
        public IReadOnlyList<TrunkRig> Trunks => TrunkRig.All;
        public TrunkRig TrunkNow => Trunk(); public string HandsLine => handsText ? handsText.text : ""; // CUT-1: the HUD hint the gate script reads
        const float CutReachM = 2.6f;
        float EndReachM(TrunkRig tr) => TrunkRules.GrabReachM(tr.Rules);
        // TRUNK6: F goes to what the player looks at. Cost = degrees off the aim (the camera's forward, flat) + 5 per metre away
        // a thing under the feet (0.35 m) counts as 30 deg off (TRUNK8).
        float AimCost(Vector2 at)
        {
            var c = one.Valley.Camera.transform; return AimCostOf(new Vector2(c.forward.x, c.forward.z), new Vector2(c.position.x, c.position.z), PlayerXZ, at);
        }
        // TRUNK8 (gate run 6 diagnosis): the angle is seen from the CAMERA (behind and beside the body), the metres from the body.
        // Measured from the body, a round 0.7 m away under the crosshair read 34 deg off and a log beside it won the tap.
        public static float AimCostOf(Vector2 aim, Vector2 eye, Vector2 from, Vector2 at)
        {
            aim = aim.sqrMagnitude > 1e-4f ? aim.normalized : Vector2.up; var e = at - eye; float m = Vector2.Distance(at, from);
            return (m < 0.35f ? UnderFeetDeg : (e.sqrMagnitude < 1e-6f ? 0f : Vector2.Angle(aim, e.normalized))) + m * AimPerM;
        }
        public const float AimPerM = 5f; // TRUNK7: was 15/m: a round just past the trunk's end lost to the nearer end even when looked at
        // the rule alone (tested): degrees off the flat aim + AimPerM per metre; under the feet (0.35 m) counts as UnderFeetDeg off
        // (TRUNK8 gate run 6: at 0 a split log or a twig underfoot beat the round or the trunk end looked at, every time)
        public const float UnderFeetDeg = 30f;
        public static float AimCostOf(Vector2 aim, Vector2 from, Vector2 at)
        {
            aim = aim.sqrMagnitude > 1e-4f ? aim.normalized : Vector2.up; var d = at - from; float m = d.magnitude;
            return (m < 0.35f ? UnderFeetDeg : Vector2.Angle(aim, d / m)) + m * AimPerM;
        }
        // TRUNK7 (PC1): with anything in the hands F tap never takes the trunk's end (the hands are not free for it)
        // FOREST-1 Lead: a loose piece and a trunk end within TapTieDeg of each other: the loose piece wins
        public static bool TapTakesEnd(int inHands, float endCost, float pieceCost) => inHands == 0 && endCost < pieceCost - TapTieDeg;
        public const float TapTieDeg = 10f;
        // ITEMS-1 step 4 (Lead 12-16): the ground items share the F tap. ItemsCost(flat aim, eye, body) is the aim cost of the item looked at
        // (MaxValue: none), ItemsTake takes it into the pack. Null (no items in the scene) = the tap as before. The looked-at thing wins.
        public static System.Func<Vector2, Vector2, Vector2, float> ItemsCost; public static System.Func<bool> ItemsTake;
        public static bool TapTakesItem(float itemCost, float endCost, float pieceCost) => itemCost < float.MaxValue && itemCost < endCost && itemCost < pieceCost;
        static Vector2 Xz(Vector3 p) => new Vector2(p.x, p.z);
        // the piece F tap would take: within reach, looked at most (a round only into empty hands)
        // FIRE-PLAY-1: a spread-made side fire in reach offers its heaviest piece the hands can take (lit, charred or unlit) as a
        // Lying with no transform (tapFire / tapIdx say where it is)
        WorldFire tapFire; int tapIdx;
        Lying Pickable(out float cost)
        {
            var pp = PlayerXZ; Lying best = null; cost = float.MaxValue; tapFire = null; tapIdx = -1;
            foreach (var l in Wood)
            {
                if (!CanTake(Hands.Count, settings.handsHold, HoldsBigRound, BigRound(l))) continue; var at = Xz(l.T.position); if (Vector2.Distance(pp, at) > settings.reachM) continue;
                float c = AimCost(at); if (c < cost) { cost = c; best = l; }
            }
            foreach (var f in Fires)
            {
                if (f.Spot || Vector2.Distance(pp, f.B.At) > settings.reachM) continue;
                int i = SidePiece(settings, f.B.Pieces, Hands.Count, HoldsBigRound); if (i < 0) continue;
                float c = AimCost(f.B.At); if (c < cost) { cost = c; tapFire = f; tapIdx = i; best = new Lying { P = f.B.Pieces[i], Kind = KindOf(settings, f.B.Pieces[i]) }; }
            }
            if (best != null && best.T != null) { tapFire = null; tapIdx = -1; }
            return best;
        }
        // the piece F tap takes out of a side fire (tested): the heaviest the hands can take; -1 none
        public static int SidePiece(FireSceneSettings s, IReadOnlyList<FuelPiece> pieces, int inHands, bool holdsBigRound)
        {
            int best = -1;
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i]; if (TooHot(s, p) || p.Tag != 0) continue; bool big = KindOf(s, p) == "round" && p.Kg >= s.armfulRoundKg;
                if (!CanTake(inHands, s.handsHold, holdsBigRound, big)) continue; if (best < 0 || p.Kg > pieces[best].Kg) best = i;
            }
            return best;
        }
        // the director 12-11: a burning round is too hot to carry
        public static bool TooHot(FireSceneSettings s, FuelPiece p) => p.Lit && KindOf(s, p) == "round";
        bool HotRoundInReach() { foreach (var f in Fires) { if (f.Spot || Vector2.Distance(PlayerXZ, f.B.At) > settings.reachM) continue; foreach (var p in f.B.Pieces) if (TooHot(settings, p)) return true; } return false; }
        bool TakeFromFire(WorldFire f, int i)
        {
            if (f == null || i < 0 || i >= f.B.Pieces.Count) return false;
            var p = f.B.Pieces[i]; f.B.Pieces.RemoveAt(i);
            var l = Drop(OnSurface(new Vector3(f.B.At.x, 0f, f.B.At.y)), p, KindOf(settings, p)); Wood.Remove(l); l.T.gameObject.SetActive(false); Hands.Add(l);
            Say(p.Lit ? $"a burning {l.Kind} out of the fire" : Describe(l)); return true;
        }
        // what a piece is, from its thickness (a piece in a fire has lost its kind): twig, branch, log, round
        public static string KindOf(FireSceneSettings s, FuelPiece p) => p.Cm <= s.twig.y * 2.5f ? "twig" : p.Cm <= s.branch.y * 1.6f ? "branch" : p.Cm <= s.log.y * 1.2f ? "log" : "round";
        // a burned-out fire's pieces, out on the ground (tested): unlit, not warming, charred if they burned
        public static List<FuelPiece> LeftOnGround(Burn b)
        {
            var o = new List<FuelPiece>(); foreach (var p0 in b.Pieces) { var p = p0; p.Lit = false; p.Warm = 0f; p.LitS = 0f; o.Add(p); }
            b.Pieces.Clear(); return o;
        }
        // ---- FIRE-PLAY-1: side fires join the fire they touch ----
        // the fire's edge: a fire place at least its base; a spread-made one its flame, at least SideEdgeM
        public const float SideEdgeM = 0.15f;
        public static float EdgeR(BurnSettings s, Burn b, bool spot) => Mathf.Max(spot ? s.baseRadius : SideEdgeM, b.FlameRadius(s));
        public static bool Touches(Vector2 a, float ra, Vector2 b, float rb) => Vector2.Distance(a, b) <= ra + rb;
        // the side fire's pieces (lit ones still lit), coals and output move into the fire place
        public static void Join(BurnSettings s, Burn into, Burn from)
        {
            foreach (var p in from.Pieces) into.AddKeepLit(s, p);
            from.Pieces.Clear(); into.CoalsKg += from.CoalsKg; into.Kw += from.Kw; from.CoalsKg = 0f; from.Kw = 0f;
        }
        void JoinSideFires()
        {
            for (int k = Fires.Count - 1; k >= 0; k--)
            {
                var f = Fires[k]; if (f.Spot) continue;
                foreach (var m in Fires)
                {
                    if (!m.Spot || !Touches(f.B.At, EdgeR(B, f.B, false), m.B.At, EdgeR(B, m.B, true))) continue;
                    Join(B, m.B, f.B); Destroy(f.V.gameObject); Fires.RemoveAt(k); Say("it burns into the fire"); break;
                }
            }
        }
        // ---- FIRE-PLAY-1 (director 12-11: "I want to be able to carry the fire"): the brand ----
        // a burning piece in the hands is a fire of its own (one piece, open air, the burn rules): it burns down, can go out
        // (charred) or burn away; X or Q gives its flame and coals to the fire it goes into or the small fire it starts
        readonly Dictionary<Lying, Burn> brands = new Dictionary<Lying, Burn>();
        public static Burn NewBrand(BurnSettings s, FuelPiece p, Vector2 at) { var b = new Burn(at); b.AddKeepLit(s, p); return b; }
        public Burn BrandOf(Lying l) => l != null && brands.TryGetValue(l, out var b) ? b : null;
        void StepBrands(float gdt, float wind, float fall)
        {
            for (int k = Hands.Count - 1; k >= 0; k--)
            {
                var l = Hands[k]; if (!brands.TryGetValue(l, out var b)) { if (!l.P.Lit) continue; brands[l] = b = NewBrand(B, l.P, PlayerXZ); brandHeld[l] = 0f; }
                b.At = PlayerXZ; float held = brandHeld.TryGetValue(l, out var hs) ? hs : 0f;
                int end = BrandStep(B, b, ref held, gdt, new FireWeather(wind, settings.brandShelter, fall), settings.brandMaxS); brandHeld[l] = held; // the body shields the flame it carries
                if (end == 2) { Hands.RemoveAt(k); brands.Remove(l); brandHeld.Remove(l); Destroy(l.T.gameObject); Say($"the {l.Kind} burned away in your hands"); continue; }
                l.P = b.Pieces[0];
                if (end == 1) { brands.Remove(l); brandHeld.Remove(l); Say($"the {l.Kind} went out: charred"); }
            }
            if (brands.Count > Hands.Count) { var gone = new List<Lying>(); foreach (var kv in brands) if (!Hands.Contains(kv.Key)) gone.Add(kv.Key); foreach (var g in gone) { brands.Remove(g); brandHeld.Remove(g); } }
        }
        readonly Dictionary<Lying, float> brandHeld = new Dictionary<Lying, float>();
        // the director 12-11: "I want that fire to go out in 30 seconds": the burn rules run (sooner if they end it), and after maxS
        // game seconds in the hands it goes out whatever the piece. 0 = burning, 1 = out (a charred piece in the hands), 2 = burned away
        public static int BrandStep(BurnSettings s, Burn b, ref float heldS, float gdt, FireWeather w, float maxS)
        {
            b.Step(s, gdt, w); heldS += gdt;
            if (b.Pieces.Count == 0) return 2;
            var p = b.Pieces[0];
            // FIRE-PLAY-3 (gate 12-12): a lone branch's own output is under the keep line, so the fire rule put it out in a third of a
            // second of wind; the hands' rule is the one that holds: it burns till brandMaxS (or burns away, or is soaked)
            if (!p.Lit && heldS < maxS && p.Wet < s.smotherWet) { p.Lit = true; b.Pieces[0] = p; b.Kw = Mathf.Max(b.Kw, s.matchKw); }
            if (p.Lit && heldS < maxS) return 0;
            p.Lit = false; p.Charred = true; p.LitS = 0f; p.Warm = 0f; b.Pieces[0] = p; b.Kw = 0f; b.CoalsKg = 0f; return 1;
        }
        // game seconds of flame left for the burning piece in the hands, or -1
        public float BrandLeftS() { float left = -1f; foreach (var l in Hands) if (brands.ContainsKey(l) && brandHeld.TryGetValue(l, out var h)) left = Mathf.Max(left, settings.brandMaxS - h); return left; }
        void GiveBrand(Lying l, Burn into) { if (!brands.TryGetValue(l, out var b)) return; into.Kw = Mathf.Max(into.Kw, b.Kw); into.CoalsKg += b.CoalsKg; brands.Remove(l); brandHeld.Remove(l); }
        // the flame in the hands (looks only; FireView stays Coder 4's): two crossed quads and a light, sized by the brand's output
        Transform handFlame, handStick; Light handLight; Material handFlameMat;
        // a soft additive flame tongue (its own small texture: FireView's are its own)
        static Material TongueMat()
        {
            const int W = 32, H = 64; var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "brand flame" };
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float v = (y + 0.5f) / H, u = Mathf.Abs((x + 0.5f) / W * 2f - 1f);
                float half = 0.85f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + 0.9f * Mathf.Pow(v, 0.6f))) * (1f - 0.75f * v) + 0.03f;
                float a = Mathf.Clamp01((half - u) / (0.1f + 0.3f * half)); a = a * a * (3f - 2f * a) * Mathf.Clamp01((1f - v) * 2.2f) * Mathf.Clamp01(v * 8f);
                var c = Color.Lerp(new Color(1f, 0.9f, 0.6f), new Color(1f, 0.45f, 0.1f), Mathf.Clamp01(v * 1.6f + u * 0.5f)); c.a = a; t.SetPixel(x, y, c);
            }
            t.Apply(true);
            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); m.SetTexture("_BaseMap", t); m.mainTexture = t;
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000;
            return m;
        }
        void ShowHandFlame()
        {
            Burn b = null; Lying held = null; foreach (var l in Hands) if (brands.TryGetValue(l, out var x)) { b = x; held = l; }
            bool on = b != null && b.LitCount > 0;
            if (!handFlame)
            {
                if (!on) return;
                handFlameMat = TongueMat();
                handFlame = new GameObject("Hand flame").transform; handFlame.SetParent(root.parent, false);
                for (int k = 0; k < 2; k++) { var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.GetComponent<Renderer>().sharedMaterial = handFlameMat; q.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.transform.SetParent(handFlame, false); q.transform.localRotation = Quaternion.Euler(0f, k * 90f, 0f); q.transform.localPosition = Vector3.up * 0.5f; }
                var st = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(st.GetComponent<Collider>()); st.name = "Brand"; handStick = st.transform; handStick.SetParent(root.parent, false); st.GetComponent<Renderer>().sharedMaterial = woodLit;
                handLight = new GameObject("Hand light").AddComponent<Light>(); handLight.transform.SetParent(handFlame, false); handLight.transform.localPosition = Vector3.up * 0.3f;
                handLight.type = LightType.Point; handLight.color = new Color(1f, 0.6f, 0.3f); handLight.shadows = LightShadows.None; handLight.renderMode = LightRenderMode.ForcePixel;
            }
            handFlame.gameObject.SetActive(on); handStick.gameObject.SetActive(on); if (!on) return;
            var p = one.Valley.Player.transform; var camT = one.Valley.Camera ? one.Valley.Camera.transform : p; var fwdF = camT.forward; fwdF.y = 0f; fwdF = fwdF.sqrMagnitude > 1e-4f ? fwdF.normalized : p.forward; var rightF = Vector3.Cross(Vector3.up, fwdF);
            var hand = p.position + Vector3.up * 1.15f + fwdF * 0.3f + rightF * 0.5f;   // held out to the right as the camera sees it, clear of the body
            float th = Mathf.Clamp(held.P.Cm / 100f, 0.02f, 0.12f); handStick.position = hand; handStick.rotation = Quaternion.LookRotation(fwdF) * Quaternion.Euler(60f, 0f, 0f); handStick.localScale = new Vector3(th, 0.3f, th);
            var tip = hand + handStick.up * 0.3f; float leftShare = brandHeld.TryGetValue(held, out var hh) ? Mathf.Clamp01(1f - hh / Mathf.Max(1f, settings.brandMaxS)) : 1f;   // the time left shows as the flame shrinking
            float h = Mathf.Clamp(B.flameHPerSqrtKw * Mathf.Sqrt(Mathf.Max(0f, b.Kw)), 0.2f, 0.6f) * Mathf.Lerp(0.25f, 1f, leftShare) * (0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 7f, 0.3f));
            handFlame.position = tip; handFlame.localScale = new Vector3(h * 0.5f, h, h * 0.5f);
            var cam = one.Valley.Camera ? one.Valley.Camera.transform : null; if (cam) { var fw = cam.forward; fw.y = 0f; if (fw.sqrMagnitude > 1e-4f) handFlame.rotation = Quaternion.LookRotation(fw); }
            handLight.range = 2f + 2f * Mathf.Sqrt(Mathf.Max(0f, b.Kw)); handLight.intensity = (1.2f + 0.5f * Mathf.Sqrt(Mathf.Max(0f, b.Kw))) * Mathf.Lerp(0.3f, 1f, leftShare);
        }
        // ---- FIRE-PLAY-1: X is aimed, its reach grows with the fire ----
        // feed reach (tested): fireReachM up to Small, then + perSqrtKw per square root kW above it, at most maxM
        public static float FeedReachM(float baseM, float perSqrtKw, float maxM, float smallKw, float kw) =>
            Mathf.Min(Mathf.Max(baseM, maxM), baseM + perSqrtKw * Mathf.Max(0f, Mathf.Sqrt(Mathf.Max(0f, kw)) - Mathf.Sqrt(Mathf.Max(0f, smallKw))));
        public float FeedReach(WorldFire f) => FeedReachM(settings.fireReachM, settings.feedReachPerSqrtKw, settings.feedReachMaxM, B.smallKw, f.B.Kw);
        public struct FeedCand { public float Dist, Reach, OffDeg, RadiusDeg; public bool Burning; public FeedCand(float dist, float reach, bool burning, float offDeg, float radiusDeg) { Dist = dist; Reach = reach; Burning = burning; OffDeg = offDeg; RadiusDeg = radiusDeg; } }
        // the fire X feeds (tested): of those in reach, the one under the crosshair (its edge seen from the camera, + OnTreeSlackDeg);
        // none looked at: the burning one before an unlit one, then the nearest. -1: none in reach
        public static int PickFeed(IReadOnlyList<FeedCand> c, out int inReach)
        {
            inReach = 0; int look = -1, burn = -1, near = -1;
            for (int i = 0; i < c.Count; i++)
            {
                var x = c[i]; if (x.Dist > x.Reach) continue; inReach++;
                if (x.OffDeg <= x.RadiusDeg + OnTreeSlackDeg && (look < 0 || x.OffDeg < c[look].OffDeg)) look = i;
                if (x.Burning && (burn < 0 || x.Dist < c[burn].Dist)) burn = i;
                if (near < 0 || x.Dist < c[near].Dist) near = i;
            }
            return look >= 0 ? look : burn >= 0 ? burn : near;
        }
        readonly List<FeedCand> feedC = new List<FeedCand>();
        public WorldFire FeedTarget() => FeedTarget(out _);
        public WorldFire FeedTarget(out int inReach)
        {
            inReach = 0; if (one == null || one.Valley == null || !one.Valley.Player) return null;
            var cam = one.Valley.Camera ? one.Valley.Camera.transform : null; var pp = PlayerXZ; feedC.Clear();
            foreach (var f in Fires)
            {
                float off = 180f, rad = 0f;
                if (cam) { float fh = f.B.LitCount > 0 ? B.flameHPerSqrtKw * Mathf.Sqrt(Mathf.Max(0f, f.B.Kw)) : 0f; off = OffFlameDeg(cam.position, cam.forward, FirePos(f), fh, out float dm); rad = Mathf.Atan2(EdgeR(B, f.B, true), Mathf.Max(0.1f, dm)) * Mathf.Rad2Deg; }
                feedC.Add(new FeedCand(Vector2.Distance(pp, f.B.At), FeedReach(f), f.B.Size >= FireSize.Small, off, rad)); // burning = a flame (Small and up), not a bed of embers
            }
            int i = PickFeed(feedC, out inReach); return i < 0 ? null : Fires[i];
        }
        // degrees between the crosshair and the nearest point of the fire's column (its base + 0.1 m up to its flame top, at least
        // 0.3 m) seen from the eye, and that point's distance (tested). A big fire close by is looked at anywhere on its flame.
        public static float OffFlameDeg(Vector3 eye, Vector3 fwd, Vector3 baseP, float flameH, out float dist)
        {
            float best = 180f; dist = 1f; float top = Mathf.Max(0.3f, flameH);
            for (int k = 0; k <= 8; k++) { var q = baseP + Vector3.up * Mathf.Lerp(0.1f, top, k / 8f); var to = q - eye; float a = Vector3.Angle(fwd, to); if (a < best) { best = a; dist = to.magnitude; } }
            return best;
        }
        public string FireName(WorldFire f) => (f.Spot ? "the fire" : "the side fire") + " (" + (f.B.Alive ? f.B.Size.ToString().ToLower() : "unlit") + ")";
        // the piece flies from the hands into the fire (looks only: it is in the fire already)
        readonly List<(Transform t, Vector3 a, Vector3 b, float s)> tosses = new List<(Transform, Vector3, Vector3, float)>();
        void Toss(Lying l, WorldFire f)
        {
            var p = one.Valley.Player.transform; l.T.gameObject.SetActive(true);
            tosses.Add((l.T, p.position + Vector3.up * 1.2f + p.forward * 0.3f, FirePos(f) + Vector3.up * 0.15f, 0f));
        }
        void ShowTosses(float rdt)
        {
            for (int k = tosses.Count - 1; k >= 0; k--)
            {
                var x = tosses[k]; x.s += rdt; float u = x.s / Mathf.Max(0.01f, settings.tossS);
                if (!x.t || u >= 1f) { if (x.t) Destroy(x.t.gameObject); tosses.RemoveAt(k); continue; }
                float arc = 0.25f + 0.15f * Vector3.Distance(x.a, x.b); x.t.position = Vector3.Lerp(x.a, x.b, u) + Vector3.up * (4f * u * (1f - u) * arc); tosses[k] = x;
            }
        }
        // TRUNK8: the piece F tap takes now (null: none), as the HUD names it; for the scripted gate run
        public Lying TapPiece => Hands.Count >= settings.handsHold ? null : Pickable(out _);
        // the trunk end F tap would take, and its aim cost (MaxValue: none in reach)
        float EndCost(TrunkRig tr)
        {
            if (!tr || !tr.Has || tr.T.Held || Hands.Count > 0) return float.MaxValue; var me = one.Valley.Player.transform.position;
            if (tr.EndDistance(me, out bool head) > EndReachM(tr)) return float.MaxValue; return AimCost(Xz(head ? tr.T.Head : tr.T.Tail));
        }
        // F tapped: drop a held trunk; else the nearer of a trunk end (within EndReachM) and a piece (PickUp)
        void TapF()
        {
            var tr = Trunk();
            if (tr && tr.Has && tr.T.Held) { tr.TapEnd(0f); return; }
            float endCost = EndCost(tr); Pickable(out float pieceCost); // TRUNK6: the one looked at wins, not the nearer
            float itemCost = ItemsCost != null && one.Valley.Camera ? ItemsCost(Xz(one.Valley.Camera.transform.forward), Xz(one.Valley.Camera.transform.position), PlayerXZ) : float.MaxValue; // ITEMS-1 step 4
            if (TapTakesItem(itemCost, endCost, pieceCost) && ItemsTake()) return;
            if (TapTakesEnd(Hands.Count, endCost, pieceCost)) { tr.TapEnd(EndReachM(tr)); return; }
            PickUp();
        }
        // F held: one blow, on the standing tree or (once it is down) on a round (split) or the trunk (a round off).
        // TRUNK7 Lead rule, no aim test in the hold; one hold, one job, picked when F is first held:
        //   1. a round in the hands: set it down at the feet and split it (the taught way: lift the round, hold F)
        //   2. empty hands, the trunk in cutting reach: cut a round off, whatever lies near
        //   3. empty hands, no trunk in reach, a loose round in reach: split it
        bool splitHold; Lying axeRound;
        public enum AxeJob { Tree, SplitHeld, CutTrunk, SplitLying, Nothing }
        public AxeJob LastAxeJob { get; private set; }
        // the rule alone (tested): what one hold of F works on
        public static AxeJob PickAxe(bool treeDown, bool holdsRound, bool trunkInReach, bool roundInReach) =>
            !treeDown ? AxeJob.Tree : holdsRound ? AxeJob.SplitHeld : trunkInReach ? AxeJob.CutTrunk : roundInReach ? AxeJob.SplitLying : AxeJob.Nothing;
        void PickAxeJob()
        {
            axeRound = null; splitHold = false;
            var tr = Trunk(); var me = one.Valley.Player.transform.position; var ahead = RoundAhead();
            LastAxeJob = PickAxe(AxeTree() == null, SplitsHeld, tr && tr.Has && !tr.T.Held && tr.Distance(me) <= CutReachM, ahead != null);
            if (LastAxeJob == AxeJob.SplitHeld && Hands[Hands.Count - 1].P.Lit) { LastAxeJob = AxeJob.Nothing; Say("it is burning: put it in the fire"); return; } // FIRE-PLAY-1
            if (LastAxeJob == AxeJob.SplitHeld)
            {
                while (Hands[Hands.Count - 1].Kind != "round") { var x = Hands[Hands.Count - 1]; Hands.RemoveAt(Hands.Count - 1); Hands.Insert(0, x); }
                if (LayDown()) { axeRound = Wood[Wood.Count - 1]; splitHold = true; Say("the round set down: split it"); }
            }
            else if (LastAxeJob == AxeJob.SplitLying) { axeRound = ahead; splitHold = true; }
        }
        void Axe() { if (LastAxeJob == AxeJob.Tree) Chop(); else if (splitHold) SplitRound(); else CutTrunk(); } // FOREST-1: the job picked at the hold's start
        public bool HoldsRound { get { foreach (var l in Hands) if (l.Kind == "round") return true; return false; } }
        // ARMFUL (Lead 12-11): a round under armfulRoundKg carries like a log; a big round needs empty hands and fills them
        public bool BigRound(Lying l) => l.Kind == "round" && l.P.Kg >= settings.armfulRoundKg;
        public bool CanTakeNow(Lying l) => CanTake(Hands.Count, settings.handsHold, HoldsBigRound, BigRound(l));
        public bool HoldsBigRound { get { foreach (var l in Hands) if (BigRound(l)) return true; return false; } }
        public static bool CanTake(int inHands, int handsHold, bool holdsBigRound, bool isBigRound) => !holdsBigRound && inHands < handsHold && (!isBigRound || inHands == 0);
        // F held with a round in the hands splits it (set down at the feet) when it is a big round, or the only piece held;
        // an armful (two or more small pieces) by a trunk: the axe cuts the trunk and the new round drops at the feet
        public bool SplitsHeld => HeldSplits(Hands.Count, HoldsBigRound, HoldsRound);
        public static bool HeldSplits(int inHands, bool holdsBigRound, bool holdsRound) => holdsBigRound || (inHands == 1 && holdsRound);
        // the nearest lying round within reach and in front (within about 60 deg of where the body faces)
        Lying RoundAhead()
        {
            var t = one.Valley.Player.transform; var f = new Vector2(t.forward.x, t.forward.z).normalized; var pp = PlayerXZ; Lying best = null; float bd = settings.reachM;
            foreach (var l in Wood)
            {
                if (l.Kind != "round") continue; var d = new Vector2(l.T.position.x, l.T.position.z) - pp; float m = d.magnitude;
                if (m <= bd && (m < 0.4f || Vector2.Dot(d / m, f) > 0.5f)) { bd = m; best = l; }
            }
            return best;
        }
        Lying splitting; int splitHits;
        // one blow on the round ahead; after splitBlows it splits into logs of settings.log size (its wood and water shared out). Returns the logs.
        public int SplitRound()
        {
            var r = axeRound != null && Wood.Contains(axeRound) ? axeRound : RoundAhead(); if (r == null) return 0; // TRUNK7: the hold's round first
            if (r != splitting) { splitting = r; splitHits = 0; }
            if (++splitHits < settings.splitBlows) { Say("chop"); return 0; }
            Wood.Remove(r); var at = r.T.position; Destroy(r.T.gameObject); splitting = null;
            int n = Mathf.Max(1, Mathf.CeilToInt(r.P.Kg / Mathf.Max(0.1f, settings.log.x) - 1e-3f));
            var lay = new List<(Vector2, Vector2, float)>(); foreach (var q in TrunkRig.All) if (q && q.Has && !q.T.Held) lay.Add((Xz(q.T.Head), Xz(q.T.Tail), q.T.Radius));
            for (int k = 0; k < n; k++)
            {
                // TRUNK9: on the player's side, never against or under a trunk (gate run 7: logs past the trunk's end were out of reach)
                var p = LogSpot(Xz(at), PlayerXZ, (float)rng.NextDouble(), (float)rng.NextDouble(), lay);
                Drop(new Vector3(p.x, at.y, p.y), FuelPiece.Wood(r.P.Kg / n, settings.log.y, r.P.Wet), "log");
            }
            Say($"split: {n} logs"); return n;
        }
        // TRUNK9: where a split log lands: 0.3-0.7 m from the round, within 60 deg of the way to the player; a spot on a trunk's far
        // side is mirrored to the player's side, and every spot is kept LogClearM off a trunk's side (never against or under it)
        public const float LogClearM = 0.25f;
        public static Vector2 LogSpot(Vector2 at, Vector2 player, float u, float v, IReadOnlyList<(Vector2 a, Vector2 b, float r)> trunks)
        {
            var to = player - at; var dir = to.sqrMagnitude > 1e-4f ? to.normalized : Vector2.right;
            float ang = (u - 0.5f) * 120f * Mathf.Deg2Rad, d = 0.3f + 0.4f * v, c = Mathf.Cos(ang), sn = Mathf.Sin(ang);
            var p = at + new Vector2(dir.x * c - dir.y * sn, dir.x * sn + dir.y * c) * d;
            for (int pass = 0; pass < 2; pass++)
                foreach (var (a, b, r) in trunks)
                {
                    var ab = b - a; if (ab.sqrMagnitude < 1e-6f) continue;
                    float side = Cross(ab, p - a), me = Cross(ab, player - a), k = Vector2.Dot(p - a, ab) / ab.sqrMagnitude;
                    var n = new Vector2(-ab.y, ab.x).normalized; if (me < 0f) n = -n; // the normal toward the player
                    if (k > 0f && k < 1f && side * me < 0f) p -= n * (2f * Vector2.Dot(p - a, n)); // far side: mirrored
                    var q = GE.Survival.Haul.TrunkRules.Closest(a, b, p); var gap = p - q; float clear = r + LogClearM;
                    if (gap.magnitude < clear) p = q + (gap.sqrMagnitude > 1e-6f && Vector2.Dot(gap, n) >= 0f ? gap.normalized : n) * clear;
                }
            return p;
        }
        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        // one blow of the axe on the lying trunk (never one held); after blowsPerCut a round comes off whole (mass kept).
        // Returns the rounds dropped (0 = a blow only).
        public int CutTrunk()
        {
            var tr = Trunk(); if (!tr || !tr.Has || tr.T.Held) return 0;
            var me = one.Valley.Player.transform.position; if (tr.Distance(me) > CutReachM) return 0;
            if (tr.CutKind(me, EndReachM(tr)) == TrunkRules.Cut.InTwo) // CUT-1: at the side, no end in reach: cut in two here
            {
                var piece = tr.BlowInTwo(me); if (!piece) { Say("chop"); return 0; }
                Say($"cut in two: {tr.T.Length:0.0} m + {piece.T.Length:0.0} m"); return 0;
            }
            float wet = tr.T.Wet, kg = tr.Blow(me, out var at, out bool whole);
            if (kg <= 0f) { Say("chop"); return 0; }
            // director 12-11: a cut drops ONE round (its wood and water kept), whole; split it with the axe for logs
            float dryKg = kg / (1f + wet), len = whole ? Mathf.Max(tr.Rules.cutM, kg / Mathf.Max(0.01f, GE.Survival.Haul.Trunk.Mass(1f, tr.T.Radius, tr.Rules.dryKgM3, wet))) : tr.Rules.cutM;
            // TRUNK7 Lead: the round rests on the player's side, about a metre off (was: tipped 2 m to the far side, out of reach)
            if (!whole) at = RoundSpot(at, tr.T.Head - tr.T.Tail, me, tr.T.Radius);
            Drop(at, FuelPiece.Wood(dryKg, tr.T.Radius * 200f, wet), "round", len);
            Say(whole ? $"the last of the trunk: a round of {dryKg:0} kg" : $"a round off: {dryKg:0} kg");
            return 1;
        }

        // FOREST-1 Lead: a round off an end lands RoundClearM clear of the trunk (its own side to the trunk's side), on the player's side
        public const float RoundClearM = 0.5f;
        public static Vector3 RoundSpot(Vector3 cutAt, Vector3 axis, Vector3 player, float radius)
        {
            var perp = new Vector3(-axis.z, 0f, axis.x); perp = perp.sqrMagnitude > 1e-6f ? perp.normalized : Vector3.right; if (Vector3.Dot(perp, player - cutAt) < 0f) perp = -perp;
            return cutAt + perp * (2f * radius + RoundClearM);
        }
        void Keys(float rdt)
        {
            var kb = Keyboard.current; if (kb == null) return;
            // F: a tap (released before holdS) picks up / grabs / drops on the release; held past holdS the axe swings, the first blow at once
            var tr = Trunk(); var press = fPress.Update(kb.fKey.isPressed, rdt, tr ? tr.Rules.holdS : 0.3f);
            if (press == Press.Tap) TapF();
            if (press == Press.HoldStart) { chopAt = 0f; PickAxeJob(); }
            if (press == Press.HoldStart || press == Press.Holding) { chopAt -= rdt; if (chopAt <= 0f) { chopAt = settings.chopEveryS; Axe(); } }
            if (kb.xKey.wasPressedThisFrame) IntoFire();
            if (kb.qKey.wasPressedThisFrame) LayDown();
            if (kb.cKey.wasPressedThisFrame) StrikeMatch();
            if (kb.vKey.wasPressedThisFrame) ThrowSnow();
            if (kb.lKey.wasPressedThisFrame) NewFirePlace(kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
            Pour(kb.oKey.isPressed, rdt); // FIRE-PLAY-2: held, where the crosshair points
            if (kb.kKey.wasPressedThisFrame) { var c = one.Valley.Camera.Cam.transform; Shoot(new Ray(c.position, c.forward), out _); }
            if (kb.iKey.wasPressedThisFrame) DebugShown = !DebugShown;
            if (kb.hKey.wasPressedThisFrame) { FullHelp = !FullHelp; ApplyHelp(); }
        }

        // TRUNK7 Lead HUD trim: by default one short key line for the fire loop; H shows all the keys and the trunk's debug line.
        // The dig panel and aim ring stay: they have no switch outside Dig2Rig (disabling the dig rig stalls OneRig.Ready, so R start over hangs).
        public const string ShortHelp = "F tap: pick up / grab the trunk's end     F hold: the axe     X into the fire     Q lay down     C match     I readout     H all keys";
        public bool FullHelp;
        void ApplyHelp()
        {
            if (!helpSet) return;
            Snow.SetHelp(FullHelp ? OneRig.Help.Replace("F fire here", "") + "\n" + FireHelp : ShortHelp);
            var tr = Trunk(); if (tr) tr.ShowInfo = FullHelp;
            if (one.Dig) one.Dig.HideHud = !FullHelp; // TRUNK8 Lead: the dig panel and aim ring only with H
        }

        // ---------------- showing it ----------------
        void Show(float rdt)
        {
            float wind = Snow.Weather.WindMs; var toward = Snow.WindToward;
            if (one.Valley.Camera) FireView.Eye = one.Valley.Camera.Cam; // JOB 4: the flame tongues face the player's camera
            foreach (var f in Fires)
            {
                float wet = 0f, kg = f.B.WoodKg; foreach (var p in f.B.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
                f.V.Show(f.B.Looks(B), f.B.Kw, f.B.Pieces.Count, wet, kg, FirePos(f), toward, f.B.WindAtFire, rdt, f.B.LitCount, f.B.Fading, f.B.WaterKg);
            }
            foreach (var sp in Spills)
            {
                var at = SpillAt(sp); float r = SpillShowR(sp); sp.SputterS = Mathf.Max(0f, sp.SputterS - rdt);
                sp.Pool.gameObject.SetActive(sp.S.Litres > 0.01f); sp.Pool.position = at + Vector3.up * 0.01f; sp.Pool.localScale = new Vector3(r * 2f, 0.005f, r * 2f);
                var look = new Burn.Look { FlameM = sp.S.Lit ? B.flameHPerSqrtKw * Mathf.Sqrt(Mathf.Min(sp.S.Kw, 400f)) : 0f, Smoke = sp.S.Lit ? (sp.S.OnSnow ? 1f : 0.5f) : 0f, Steam = sp.S.Lit && sp.S.OnSnow ? 0.6f : sp.SputterS > 0f ? 1f : 0f, Soot = 1f }; // FIRE-PLAY-2: on snow weak, smoky, steaming; a white puff when it sputters out
                sp.V.PoolRadius = r; // FLAME-4 (Coder 4): a trail patch's flame is its own pool, not the kW spread
                sp.V.Show(look, sp.S.Lit ? Mathf.Min(sp.S.Kw, 200f) : 0f, 0, 0f, 0f, at, toward, wind, rdt);
            }
            if (Time.frameCount % 15 == 0) foreach (var l in Wood) Tint(l);
            ShowTosses(rdt); ShowHandFlame();
        }

        public void Say(string m) { LastSay = m; sayUntil = Time.unscaledTime + 4f; Debug.Log("FIRE " + m); }

        void MakeHud()
        {
            var c = new GameObject("Fire HUD").AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50; c.transform.SetParent(root.parent, false);
            var cs = c.gameObject.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1280, 720);
            hurtFlash = new GameObject("Hurt").AddComponent<Image>(); hurtFlash.transform.SetParent(c.transform, false);
            var hr = hurtFlash.rectTransform; hr.anchorMin = Vector2.zero; hr.anchorMax = Vector2.one; hr.offsetMin = hr.offsetMax = Vector2.zero; hurtFlash.color = new Color(1f, 0.35f, 0.08f, 0f); hurtFlash.raycastTarget = false;
            // JOB 3: the burn shows at the screen's sides (clear in the middle, so the fire and the way out stay visible)
            edgeTex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
            {
                float dx = Mathf.Abs(x - 31.5f) / 31.5f, dy = Mathf.Abs(y - 31.5f) / 31.5f, e = Mathf.Max(dx * 1.0f, dy * 0.8f);
                edgeTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, e))));
            }
            edgeTex.Apply(); hurtFlash.sprite = Sprite.Create(edgeTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            sayText = Label(c.transform, font, 22, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(900f, 40f)); // JOB 3: below the "wind chill / fire" line
            handsText = Label(c.transform, font, 16, TextAnchor.LowerRight, new Vector2(1f, 0f), new Vector2(-16f, 70f), new Vector2(600f, 60f)); handsText.verticalOverflow = VerticalWrapMode.Overflow; // CUT-1: one more hint line grows up, never cut off
            debugText = Label(c.transform, font, 15, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(16f, -318f), new Vector2(560f, 300f)); // JOB 3: under the dig HUD (OnGUI, top-left, from y 160, ~150 px)
            burnText = Label(c.transform, font, 26, TextAnchor.LowerCenter, new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(900f, 40f));
            burnText.color = new Color(1f, 0.62f, 0.3f, 1f);
        }
        Text Label(Transform parent, Font font, int size, TextAnchor anchor, Vector2 pivot, Vector2 pos, Vector2 box)
        {
            var t = new GameObject("Text").AddComponent<Text>(); t.transform.SetParent(parent, false); t.font = font; t.fontSize = size; t.alignment = anchor;
            t.color = new Color(0.92f, 0.92f, 0.92f, 0.95f); t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0f, 0f, 0f, 0.6f);
            var r = t.rectTransform; r.anchorMin = r.anchorMax = pivot; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = box; return t;
        }

        string Describe(Lying l) => l.P.Lit ? $"{l.Kind}, burning" : $"{l.Kind}, {(l.P.Charred ? "charred, " : "")}{(l.P.Wet > B.burnWet ? "damp" : "dry")}";

        int trunkSaid; // TRUNK6: the trunk's messages (too heavy, lost the grip) go on the main message line, not only the debug line
        void Hud()
        {
            if (!sayText) return;
            if (TrunkRig.SaidAllN != trunkSaid) { trunkSaid = TrunkRig.SaidAllN; Say(TrunkRig.SaidAll); } // CUT-1: any trunk's line
            sayText.text = Time.unscaledTime < sayUntil ? LastSay : "";
            var h = new System.Text.StringBuilder();
            if (Hands.Count > 0) { h.Append("in hands: "); for (int k = 0; k < Hands.Count; k++) h.Append(k > 0 ? ", " : "").Append(Describe(Hands[k])); h.Append('\n');
                float bl = BrandLeftS(); if (bl >= 0f && bl <= settings.brandHintS) h.Append("the flame is dying: put it in a fire\n");
              var nf = FeedTarget(out int fn); // FEED-HINT: the piece X puts in next, against the fire X feeds; FIRE-PLAY-1: named when two are in reach
              if (nf != null && fn > 1) h.Append("X: into ").Append(FireName(nf)).Append('\n');
              }
            { var tr = Trunk(); float ec = EndCost(tr); float pc = float.MaxValue; var pk = Hands.Count >= settings.handsHold || HoldsBigRound ? null : Pickable(out pc); // TRUNK6: what F tap takes, before it is taken
              if (ec < float.MaxValue && (pk == null || ec < pc)) h.Append("F: the trunk's end\n"); else if (pk != null) h.Append("F: ").Append(Describe(pk)).Append('\n');
              var standing = AxeTree(); // FOREST-1: by a standing tree (looked at more than a trunk in reach) the axe fells it
              if (standing != null) h.Append(standing.Thin ? "hold F: fell the pole\n" : "hold F: fell the tree\n");
              else if (SplitsHeld) h.Append("hold F: set it down and split it\n");
              // CUT-1: what the axe does to the trunk from here
              else if (tr && tr.Has && !tr.T.Held && tr.Distance(one.Valley.Player.transform.position) <= CutReachM)
              {
                  var me = one.Valley.Player.transform.position; var k = tr.CutKind(me, EndReachM(tr));
                  if (k == TrunkRules.Cut.Round) h.Append("hold F: a round off\n");
                  else if (k == TrunkRules.Cut.InTwo) { var two = tr.InTwoLengths(me); h.Append($"hold F: cut in two here ({two.x:0.0} m + {two.y:0.0} m)\n"); }
                  if (tr.CutSlides(me, EndReachM(tr))) h.Append("it will slide here\n"); // TRUNK9: the cut leaves a piece on a slope its friction does not hold
              }
              // TRUNK8 (gate run 6): full hands never take the trunk's end; say so where the end is in reach
              if (Hands.Count > 0 && tr && tr.Has && !tr.T.Held && tr.EndDistance(one.Valley.Player.transform.position, out _) <= EndReachM(tr)) h.Append("the trunk's end: Q lay down what you carry first\n"); }
            h.Append($"matches {Matches}   oil {OilL:0.#} l");
            handsText.text = h.ToString();
            // JOB 3: only while standing in a flame or a lit spill (HurtNow > 0); strong at once, fades over half a second after
            burnShow = HurtNow > 0f ? Mathf.Clamp(0.55f + HurtNow * 0.01f, 0.55f, 0.9f) : Mathf.MoveTowards(burnShow, 0f, Time.unscaledDeltaTime * 1.8f);
            hurtFlash.color = new Color(1f, 0.35f, 0.08f, burnShow);
            burnText.text = HurtNow > 0f ? "burning: step out of the fire" : "";
            debugText.enabled = DebugShown;
            if (!DebugShown) return;
            var f = NearestFire(PlayerXZ, 50f); var d = new System.Text.StringBuilder("FIRE READOUT (debug, I)\n");
            if (f != null)
            {
                var b = f.B;
                d.Append($"size {b.Size}  {b.Kw:0.0} kW  losing to: {b.Fading}\n");
                d.Append($"gross {b.GrossKw:0.0}  drying -{b.DryKw:0.0}  snow -{b.SnowKw:0.0}  wind -{b.WindLossKw:0.0}  pool -{b.PoolLossKw:0.0} kW\n");
                d.Append($"wind at fire {b.WindAtFire:0.0} m/s (open {Snow.Weather.WindMs:0.0}, shelter {f.Shelter:0.00})\n");
                d.Append($"wood {b.WoodKg:0.00} kg in {b.Pieces.Count} pieces, {b.LitCount} lit, water {b.WaterKg:0.00} kg\n");
                d.Append($"coals {b.CoalsKg:0.000} kg  pool {b.PoolKg:0.0} kg  sunk {b.SinkM * 100f:0} cm  snow under {Snow.Field.DepthAt(b.At.x, b.At.y) * 100f:0} cm  base {(b.HasBase ? "stones" : "none")}\n");
                d.Append($"heat at 1 m {b.HeatC(B):0} C, reach {b.Reach(B):0.0} m\n");
            }
            d.Append($"fires {Fires.Count}  spills {Spills.Count}  hurt {Hurt:0}  wind added {Snow.Weather.WindAdd:0.0} m/s");
            debugText.text = d.ToString();
        }
    }
}
