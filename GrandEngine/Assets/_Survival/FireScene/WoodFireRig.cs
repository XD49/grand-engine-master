using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GE.Survival.FireScene
{
    // FIRE-WOOD-1 step 1 (director 12-12): the fire lives on the wood. Loose pieces (twig, stick, branch, log, round) each a row of
    // segments (WoodFire); a piece put in lies where it physically rests on the others; it heats, then burns; the fire is only the
    // burning wood close together, so it grows with what is put in. Real time, burn-down x3 (WoodFireSettings.burnSpeed).
    // Keys: a small crosshair always on; F takes the piece under it (a burning stick out of any fire too); X throws the piece in
    // the hands to where the crosshair points (reach 3 m); Q lays it at the feet; C strikes a match on the thin piece under it;
    // I the readout; H all keys. Survival_Fire2 only; the old FireRig / Burn stay as they are in Survival_Fire.
    public sealed partial class WoodFireRig : MonoBehaviour
    {
        [SerializeField] OneRig one; [SerializeField] FireSceneSettings view;
        public void EditorSet(OneRig o, FireSceneSettings s) { one = o; view = s; } // the scene maker only
        public WoodFireSettings Fire = new WoodFireSettings();
        [Header("the camp")]
        [Tooltip("Matches at the start")] public int startMatches = 10;
        [Tooltip("(unused since FIRE2-HOLD: G throws by the bench's rule)")] public float throwReachM = 3f;
        [Tooltip("(unused since FIRE2-HOLD: F sets down by the bench's rule)")] public float layReachM = 1.6f;
        [Tooltip("F / C reach the piece under the crosshair this far from the body, m")] public float pickReachM = 2.6f;
        [Tooltip("F takes a burning piece out of a fire up to this thick, cm (a stick, not a log)")] public float brandMaxCm = 3f;
        [Tooltip("A longer burning piece (3+ parts: a branch, a trunk) is taken by its cold end if that end's heat is under this (0..1)")] public float coldEndMax = 0.4f;
        [Tooltip("A piece heavier than the hands carry is dragged by one end: the hand holds the end this high, m")] public float dragGripM = 0.6f;
        [Tooltip("Of a dragged piece's weight, this share is on the hand (the rest on the ground)")] public float dragLoad = 0.5f;
        [Tooltip("The dragged end stays this far from the body, on whatever side it is (turning on the spot does not swing it), m")] public float dragReachM = 0.55f;
        [Tooltip("The hands carry this much at most, kg")] public float handsMaxKg = 25f;
        [Tooltip("FIX-PLAY 3 (director 12-17: the log's end jumped to the hand): the hand reaches a dragged piece's end this far from the body, m (further: walk to it); nothing moves at the grip")] public float takeReachM = 0.95f;
        [Tooltip("FIX-PLAY 3: a log (this heavy or more, kg) carried in the arms is taken only where the crosshair meets it within this far from the body, m (sticks: pickReachM as before)")] public float logReachKg = 5f, logReachM = 1.5f;
        [Tooltip("FIX-PLAY 3: a dragged end taken further out than dragReachM comes in only as he drags: this much per m walked")] public float dragSettle = 0.5f;
        [Tooltip("FIX-PLAY 3: the dragged end is lifted to dragGripM over this long, s (the hand lifting it, not a jump)")] public float dragLiftS = 0.35f;
        [Tooltip("Dead wood's water / wood at the start")] public float startWet = 0.12f;
        [Tooltip("The tinder lay this far ahead of the player at the start, m")] public float layAhead = 2f;
        [Tooltip("Wind at the start, m/s (added to the calm preset)")] public float windStartMs = 0f;
        [Tooltip("WOOD-DRAW: all the wood drawn instanced in one batch (off: a GameObject per segment, the old path, for before/after)")] public bool drawInstanced = true;
        [Tooltip("WOOD-DRAW b: draw every piece again every frame (off: only pieces that burn, glow or changed), for A/B")] public bool rebuildAllWood = false;
        [Tooltip("At most this many fire-model steps (0.1 s each) a frame: a slow frame makes the fire run slow instead of spiralling")] public int maxStepsPerFrame = 2;

        /// <summary>FOUNDATION-1: set by the builder while a build stands (grid.frame or grid.foundation on): is this spot at a build. Null: wood rests as before</summary>
        /// <summary>FOUNDATION-1: the builds' stone blocks and floors, as fixed boxes for the wood's bodies, which fall in a physics scene of their own (told by the builder; the same list again changes nothing). The bodies' floor function is not touched</summary>
        public void SolidBoxes(IList<Vector3> at, IList<Vector3> size, IList<float> yaw) => bodies?.SetSolids(at, size, yaw);
        public static System.Func<float, float, bool> SolidNear; System.Predicate<Collider> solidSkip;
        public static System.Func<float, float, float> FloorOver; // HULL-SOLID-1: the height of a solid floor over the ground at (x, z), or a very low number where there is none

        public WoodFire W { get; private set; }
        public readonly List<WoodPiece> Hands = new List<WoodPiece>();
        public int Matches;
        public bool Ready => W != null && bound != null;
        public bool InputOn = true, DebugShown, FullHelp;
        public Vector3 CampAt { get; private set; }
        public Vector3 StoreAt { get; private set; }
        public Vector3 BoardAt { get; private set; } // DRY-1: the placeholder roof (a board on four sticks) past the wood store
        WoodDryView dry;
        public WoodPiece Aimed { get; private set; }
        public bool AimedDirect { get; private set; } // FIRE2-HOLD: the crosshair is on it (not only the piece nearest the aim line)
        public WoodPiece Dragged { get; private set; } // FIRE-WOOD-1 step 3: a trunk dragged by one end (it stays on the ground, in the fire, Held false)
        bool dragByA; float dragHoldM, dragLiftK = 1f; Vector3 dragBody0;
        // FIX-PLAY 8 (Lead 12-17): a stick in the hand, F held on the fire: the hand lowers its tip into the flames (the fire model lights it
        // or not, untouched); F let go before it catches: pulled out unlit. DipLit / DipRefused count for the loop's sound
        public WoodPiece Dipping { get; private set; }
        public int DipLit { get; private set; }
        public int DipRefused { get; private set; }
        public float DipHeldS { get; private set; }
        [Tooltip("FIX-PLAY 8: s for the tip to go down into the flames")] public float dipLowerS = 2.0f;
        [Tooltip("FIX-PLAY 8: the tip this far above the burning wood's middle, m")] public float dipAboveM = 0.05f;
        Vector3 dipTo, dipTip0; bool dipByA; float dipK;
        // CORE-F-1b: the crosshair's own point is in a fire that still has flames or embers, with a cold stick in his hand (DipStart also takes a line that only passes over the fire)
        public bool DipAimed
        {
            get
            {
                if (Dipping != null) return true; // begun: the fire keeps F until he lets go (the stick that catches is not pulled out early)
                if (Live == null || Live.AnyHot) return false; var ap = new Vector2(AimPoint.x, AimPoint.z);
                foreach (var pit in W.Pits.Pits)
                {
                    if (!pit.Live || Vector2.Distance(ap, pit.At) > pit.R + PitPullM) continue;
                    foreach (var q in W.Pieces) if (!q.Held && !q.Carried && q != Live && q.AnyHot && Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), pit.At) <= pit.R + PitPullM + 0.5f) return true;
                }
                return false;
            }
        }
        public bool DipStart()
        {
            var p = Live; if (p == null) return false;
            bool aimed = false; foreach (var pit in W.Pits.Pits) if (pit.Live && AimedAtPit(pit.At, pit.R + PitPullM)) aimed = true;
            if (!aimed) return false; // not at a fire: F held is the armful gather, as before
            if (p.AnyHot) { DipRefused++; Say($"the {p.Name} burns already"); return false; }
            Vector3 best = default; float bd = float.MaxValue;
            foreach (var pit in W.Pits.Pits)
            {
                if (!pit.Live || !AimedAtPit(pit.At, pit.R + PitPullM)) continue;
                foreach (var q in W.Pieces)
                {
                    if (q.Held || q.Carried || q == p) continue;
                    for (int i = 0; i < q.S.Length; i++) { if (q.S[i].S != SegState.Burning && q.S[i].S != SegState.Ember) continue; float d = Vector2.Distance(new Vector2(q.S[i].At.x, q.S[i].At.z), pit.At) + (q.S[i].S == SegState.Ember ? 5f : 0f); if (d < bd) { bd = d; best = q.S[i].At + Vector3.up * (q.R + dipAboveM); } }
                }
            }
            if (bd == float.MaxValue) { DipRefused++; Say($"no flames or embers where you aim to hold the {p.Name} in"); return false; }
            var body = one.Valley.Player.transform.position; float far = Vector2.Distance(new Vector2(best.x, best.z), new Vector2(body.x, body.z));
            if (far > p.Len + 0.6f) { DipRefused++; Say($"step closer to the fire to hold the {p.Name} in it ({far:0.0} m)"); return false; }
            Dipping = p; dipTo = best; dipK = 0f; DipHeldS = 0f; dipByA = Vector3.Distance(p.A, best) <= Vector3.Distance(p.B, best); dipTip0 = dipByA ? p.A : p.B;
            Say($"holding the {p.Name} in the flames..."); return true;
        }
        public void DipStop()
        {
            if (Dipping == null) return; var p = Dipping; Dipping = null;
            Say(p.AnyHot ? $"the {p.Name} caught: carry it" : $"pulled the {p.Name} out unlit ({DipHeldS:0.0} s in the flames)");
        }
        void DipPose()
        {
            var p = Dipping; if (p == null) return;
            if (p != Live || p.AllAsh || !W.Pieces.Contains(p)) { Dipping = null; return; }
            if (p.AnyHot) { DipLit++; DipStop(); return; }
            var t = one.Valley.Player.transform; var fwd = Flat(t.forward).normalized;
            dipK = Mathf.MoveTowards(dipK, 1f, Time.deltaTime / Mathf.Max(0.01f, dipLowerS)); if (dipK >= 1f) DipHeldS += Time.deltaTime;
            var hand = t.position + Vector3.up * 0.9f + fwd * 0.35f + t.right * 0.2f; var tip = Vector3.Lerp(dipTip0, dipTo, dipK);
            var dir = hand - tip; dir = dir.sqrMagnitude > 1e-4f ? dir.normalized : -fwd; var other = tip + dir * p.Len;
            if (dipByA) { p.A = tip; p.B = other; } else { p.A = other; p.B = tip; } p.Layout();
            var tw = TwinOf(p); if (tw != null) Pose(tw, p);
        }
        public int OutOfReach { get; private set; } // FIX-PLAY 3: F on wood out of the hand's reach (the loop says it and plays refused)
        void TooFar(string why) { OutOfReach++; Say(why); }
        public Vector3 AimPoint { get; private set; }
        // MATCH-AIM (the Lead 12-13): what C lights with a match: the thinnest dry unburnt piece whose surface is within matchLineM of the
        // crosshair line (camera to the first ground hit), within matchReachM of the body. The label names this same piece, so they never disagree.
        public WoodPiece MatchPick { get; private set; }
        Vector3 matchAt;
        public string AimLabel => aimText ? aimText.text : "";
        public string LastSay { get; private set; } = "";
        public string Note = ""; // a line at the top right (the gate writes the time since a piece went in)
        public float SceneS { get; private set; }
        public double StepMs => W != null ? W.StepMs : 0;
        public const float StepS = 0.1f; float stepAcc;
        // what the fire costs: total ms, frames, steps, the worst step (the gate reads these)
        public double CostMs, CostWorstMs; public int CostFrames, CostSteps, CostSlow, CostSlowGc, CostGc; public string CostWorstParts = ""; // slow: steps over 1 ms (and of them, with a GC in them)
        public float WindMs => one && one.Snow && one.Snow.Weather != null ? one.Snow.Weather.WindMs : 0f;
        public Vector2 WindToward => one && one.Snow ? one.Snow.WindToward : Vector2.right;
        // WIND BY PLACE (the Lead 1 Jan, switch wind.by_place; off = the one wind above, and the hook is left to whoever takes it, as before): the wind at a place in the open, where he stands, and the fire's own hook pointed once at it.
        // Something that blows on fires by itself (the searcher) adds its wind to WindAdds: the calm of a place and that wind then work together
        public float WindMsAt(Vector3 place) => one && one.Snow ? one.Snow.WindMsAt(place) : 0f;
        public float WindMsHim => one && one.Valley != null && one.Valley.Player ? WindMsAt(one.Valley.Player.transform.position) : WindMs;
        [System.NonSerialized] public readonly List<System.Func<Vector3, Vector2>> WindAdds = new List<System.Func<Vector3, Vector2>>();
        System.Func<Vector3, (Vector2 toward, float ms)> placeHook;
        (Vector2 toward, float ms) WindOne(Vector3 q)
        {
            float ms = WindMsAt(q); var to = WindToward; if (WindAdds.Count == 0) return (to, ms);
            var w = to.normalized * ms; foreach (var add in WindAdds) w += add(q); return (w, w.magnitude);
        }
        void PointWind()
        {
            placeHook ??= WindOne; if (PlaceWind.On) { if (W.WindHook != placeHook) W.WindHook = placeHook; } else if (W.WindHook == placeHook) W.WindHook = null;
        }
        public float FallCmH => one && one.Snow && one.Snow.Weather != null ? one.Snow.Weather.FallCmPerHour : 0f;
        // when each piece first burned (s since it was put where it lies), for the readout and the gate
        public readonly Dictionary<int, float> PlacedAt = new Dictionary<int, float>(), CaughtAfter = new Dictionary<int, float>();

        SnowRig Snow => one.Snow;
        GroundData bound;
        // FIRE2-REST: the wood's physics bodies (rest on wood and on the snow top, slump as the fire burns them)
        WoodBodies bodies;
        public WoodBodies Bodies => bodies;
        // WOOD-DRAW: the instanced wood (segments and end discs: kind 0; the snow caps: kind 1)
        WoodDraw draw; Mesh cylMesh, cubeMesh;
        // WOOD-DRAW b: each piece's slots (segments, then its two end discs, then a snow cap per segment) and who must be drawn again
        readonly Dictionary<WoodPiece, int> slotOf = new Dictionary<WoodPiece, int>(); readonly WoodDirty dirtyWood = new WoodDirty(); bool wasInst;
        static int SlotN(WoodPiece p) => 2 * p.S.Length + 2;
        public int WoodRebuilt { get; private set; } // pieces drawn again the last frame
        public WoodDraw Draw => draw;
        bool Instanced => drawInstanced && draw != null && draw.Ok;
        Transform root; Material woodMat; MaterialPropertyBlock mpb;
        readonly Dictionary<WoodPiece, Transform[]> shown = new Dictionary<WoodPiece, Transform[]>();
        readonly List<FireView> views = new List<FireView>(); int kickedFed;
        Text cross, sayText, aimText, handsText, debugText, noteText; float sayUntil; bool helpSet; System.Random rng;
        static readonly int BaseId = Shader.PropertyToID("_BaseColor"), EmisId = Shader.PropertyToID("_EmissionColor");

        void Start()
        {
            if (!one || !view) { Debug.LogError("WoodFireRig: needs the OneRig and the fire view settings"); enabled = false; return; }
            one.OwnFireKey = false;
            FireWind.World = at => (WindToward, WindMsAt(at)); // WIND-1: the world's one wind, until a living wind sets FireWind.Source
            if (one.Snow) { one.Snow.OwnFire = false; one.Snow.ExtraHeat = HeatAtChest; }
            root = new GameObject("Wood fire").transform; root.SetParent(transform, false);
            woodMat = new Material(Shader.Find("Universal Render Pipeline/Lit")); woodMat.EnableKeyword("_EMISSION"); woodMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            woodMat.SetFloat("_Smoothness", 0.15f); mpb = new MaterialPropertyBlock();
            MakeHud(); MakeHold(); // FIRE2-HOLD: the hold bench's hands, hosted (WoodFireHold)
            if (!GetComponent<WoodAxe>()) gameObject.AddComponent<WoodAxe>(); // CUT-1: the axe (tool 5) and the standing trees
        }
        void OnDestroy() { if (FireWind.World != null && FireWind.World.Target == (object)this) FireWind.World = null; UnhookShift(); if (woodMat) Destroy(woodMat); CharcoalLook.Drop(lumpMat); dry?.Destroy(); bodies?.Dispose(false); bodies = null; draw?.Dispose(); draw = null; }

        // the director's switches (my-switches.csv, both off by default; reports/gate/SWITCHES.md): fire.roof = ROOF-1 (no snow falls under a roof: on the fire, stored wood, the ground);
        // fire.words = the fire's words (FIRE-STATUS-1/FIRE-WORDS-1; no key since FIRE-WORDS-SHOW-1). Off: none of the four roof questions is set (snow falls as before), and no fire words, no early count.
        public static bool RoofOn, FireWordsOn;
        public SnowOverhead SnowRoof { get; private set; } // ROOF-1: what keeps the falling snow off the fires
        public GroundRoof GroundRoof { get; private set; } // ROOF-1: and off the ground
        // ---------------- the start ----------------
        public void Setup()
        {
            bound = one.Valley.Ground; rng = new System.Random(12);
            for (int k = root.childCount - 1; k >= 0; k--) Destroy(root.GetChild(k).gameObject);
            shown.Clear(); views.Clear(); Hands.Clear(); PlacedAt.Clear(); CaughtAfter.Clear(); Dragged = null; dry?.Destroy(); dry = new WoodDryView(root);
            caps.Clear(); draw?.Dispose(); draw = null; slotOf.Clear(); dirtyWood.Clear(); wasInst = false;
            if (!cylMesh) { var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); cylMesh = c.GetComponent<MeshFilter>().sharedMesh; Destroy(c); var b = GameObject.CreatePrimitive(PrimitiveType.Cube); cubeMesh = b.GetComponent<MeshFilter>().sharedMesh; Destroy(b); }
            draw = new WoodDraw(new WoodDraw.Kind { Mesh = cylMesh, Mat = woodMat }, new WoodDraw.Kind { Mesh = cubeMesh, Mat = dry.CapMat }, StoneKind(), LumpKind());
            W = new WoodFire(Fire) { Snow = new GridWoodSnow(one.Snow.Field) }; FireRocks.Hook(W); SnowRoof = null; GroundRoof = null; if (RoofOn) { SnowRoof = new SnowOverhead(one.Valley.Player ? one.Valley.Player.transform : null) { Wood = W }; W.Overhead = SnowRoof.At; W.OverheadStored = SnowRoof.AtStored; GroundRoof = new GroundRoof(SnowRoof); } Matches = startMatches; SceneS = 0f; // ROOF-1 behind fire.roof: off, nothing over the fire or the ground is asked (snow falls as before)
            bodies?.Dispose(); var g = bound; HookHollow(); bodies = new WoodBodies(W, (x, z) => { float h = SnowTop(x, z); var over = FloorOver; return over != null ? Mathf.Max(h, over(x, z)) : h; }, () => Dragged, SnowTop); bodies.Rest.Hook(bound); // HULL-SOLID-1 (Lead grant 12-28): FloorOver, when a scene sets it, names a solid floor that lies over the ground at a spot (a hull plate at a fire); not set = the ground alone, as before
            var ds = one.DaySettings.clock; one.Clock.Set(DayClock.DayS(ds) * 0.25f); // mid-morning: the stills read in daylight
            Snow.SetWeatherNow(WeatherKind.Calm); Snow.Weather.WindAdd = windStartMs;

            var p = one.Valley.Player.transform; var fwd = p.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 0.01f ? fwd.normalized : Vector3.forward;
            var side = Vector3.Cross(Vector3.up, fwd);
            CampAt = OnSurface(p.position + fwd * layAhead);
            // a tinder lay: twigs crossed, two sticks over them
            Lay("twig", CampAt, 0f); Lay("twig", CampAt + side * 0.03f, 70f); Lay("twig", CampAt - side * 0.03f, -60f);
            Lay("stick", CampAt + fwd * 0.04f, 25f); Lay("stick", CampAt - fwd * 0.04f, 110f);
            // the wood store to one side: a heap of each kind
            StoreAt = OnSurface(CampAt + side * 1.8f - fwd * 0.6f);
            var kinds = new[] { ("twig", 10), ("stick", 8), ("stick", 8), ("log", 8), ("round", 2) };
            for (int k = 0; k < kinds.Length; k++)
            {
                var heap = OnSurface(StoreAt + fwd * (k - 2) * 0.85f);
                // side by side across the row, a second layer on top when the row is full (they rest on each other)
                float cm = 2f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kinds[k].Item1) cm = kd.cm; float step = cm / 100f + 0.015f; int perRow = Mathf.Max(1, Mathf.FloorToInt(0.55f / step));
                for (int n = 0; n < kinds[k].Item2; n++) Lay(kinds[k].Item1, heap + fwd * (((n % perRow) - (Mathf.Min(perRow, kinds[k].Item2) - 1) * 0.5f) * step + (n / perRow) * step * 0.5f), Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg + ((float)rng.NextDouble() - 0.5f) * 10f);
            }
            // step 3: a trunk on the other side, pointing at the camp (dragged by one end, its other end burns in the fire, pushed in as it burns away)
            Lay("trunk", OnSurface(CampAt - side * 2.25f + fwd * 0.3f), Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg);
            // DRY-1: the placeholder roof, past the store (out of the campfire's drying reach): no snow lands under it
            BoardAt = OnSurface(CampAt + side * 3.7f + fwd * 0.6f); W.Roofs.Add(WoodDryView.Board(root, BoardAt, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg));
            var stand = CampAt - fwd * 1.5f;
            one.Move.Place(new Vector3(stand.x, bound.SurfaceHeight(stand.x, stand.z), stand.z), Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg);
            Say("a tinder lay, the wood beside it, ten matches");
        }
        // SMALL-HOLLOW-1: the snow top the wood lies on: a small fire's hollow is in the fine layer, the ground's own height does not know it
        public float SnowTop(float x, float z) { float h = bound.SurfaceHeight(x, z); return GE.Survival.Fire.FirePits.SmallOn && W != null ? h - W.Pits.Drop(W, new Vector2(x, z)) : h; }
        void HookHollow()
        {
            if (!(W.Snow is GridWoodSnow s)) return;
            s.Prints = () => { if (!dentPrints) dentPrints = one.Move && one.Move.Prints ? one.Move.Prints : one.HostObject.GetComponent<GE.Survival.Core.SnowPrints>(); return dentPrints; };
            s.Moved = (x0, z0, x1, z1) => bodies?.Rest.MarkBox(x0, z0, x1, z1);
        }
        // a page's wood is back: its small fires' hollows go on by the time they burned away, burnt wood of a load finds its hollow
        void HollowsBack(FrozenPage f, Vector3 corner, double frozenAt, double now)
        {
            if (!GE.Survival.Fire.FirePits.SmallOn) return;
            foreach (var r in f.Fires) { var at = r.At + corner; W.Pits.Away(W, new Vector2(at.x, at.z), r.FrozeKw > 0f ? r.FrozeKw : r.Kw, (float)(System.Math.Min(now, r.DiesAt > 0 ? r.DiesAt : now) - frozenAt)); }
            foreach (var p in f.Pieces) foreach (var g in p.S) if (g.Charred && g.S != SegState.Ash) { W.Pits.Found(W, new Vector2(g.At.x, g.At.z)); break; }
            // the hollow went deeper while its wood was away: the wood comes down to the floor
            foreach (var p in f.Pieces)
            {
                if (p.Held || W.Pits.Drop(W, new Vector2(p.Mid.x, p.Mid.z)) <= 0f) continue;
                if (Mathf.Min(p.A.y - SnowTop(p.A.x, p.A.z), p.B.y - SnowTop(p.B.x, p.B.z)) - VisR(p) > 0.03f) bodies?.Put(p, true);
            }
        }
        Vector3 OnSurface(Vector3 at) { at.y = bound.SurfaceHeight(at.x, at.z); return at; }
        WoodPiece Lay(string kind, Vector3 at, float yawDeg)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f);
            var pc = W.Make(kind, startWet * (0.85f + 0.3f * (float)rng.NextDouble()), at - d, at + d); W.Pieces.Add(pc);
            PlaceAt(pc, at, d.normalized, false); return pc;
        }

        // ---------------- where a piece rests ----------------
        // FIRE2-GATE (Coder 4): the crosshair takes a thin piece it passes within this of (a twig in a pile is pickable), m
        public const float PickMinR = 0.04f;
        public static System.Func<WoodPiece, float> RadiusHook; // BUILD-PLAY-1: a game rule's radius factor by piece (null = 1)
        public static float VisR(WoodPiece p, int i) { if (p.Stone) return p.R; var s = p.S[i]; return p.R * GE.Survival.Core.SizeLook.Wood * (RadiusHook != null ? RadiusHook(p) : 1f) * Mathf.Sqrt(Mathf.Clamp(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f, 0.2f, 1f)); }
        public static float VisR(WoodPiece p) { float r = 0f; for (int i = 0; i < p.S.Length; i++) r = Mathf.Max(r, VisR(p, i)); return r; }
        // the height of the axis of a level piece a..b of radius r: on the ground, or on the pieces under it (touching, never inside)
        public float RestY(Vector3 a, Vector3 b, float r, WoodPiece self, float below = float.MaxValue)
        {
            var mid = (a + b) * 0.5f;
            float y = Mathf.Max(SnowTop(a.x, a.z), Mathf.Max(SnowTop(b.x, b.z), SnowTop(mid.x, mid.z)));
            var near = SolidNear; if (near != null && near(mid.x, mid.z))
            {   // FOUNDATION-1: where a build stands, wood rests on the solid top under it (a floor, a stone block), by the one rule (Core SolidTop)
                float from = Mathf.Max(a.y, b.y) + 0.3f; solidSkip ??= c => c.attachedRigidbody || (bodies != null && bodies.StoneBox(c));
                if (GE.Survival.Core.SolidTop.Find(a, from, y, out float t1, null, null, solidSkip)) y = t1;
                if (GE.Survival.Core.SolidTop.Find(b, from, y, out float t2, null, null, solidSkip)) y = t2;
                if (GE.Survival.Core.SolidTop.Find(mid, from, y, out float t3, null, null, solidSkip)) y = t3;
            }
            y += r;
            var fa = new Vector3(a.x, 0f, a.z); var fb = new Vector3(b.x, 0f, b.z);
            foreach (var o in W.Pieces)
            {
                if (o == self || o.Held || o.AllAsh) continue;
                float oy = (o.A.y + o.B.y) * 0.5f; if (oy >= below) continue;
                var oa = new Vector3(o.A.x, 0f, o.A.z); var ob = new Vector3(o.B.x, 0f, o.B.z);
                WoodFire.Closest(fa, fb, oa, ob, out var c1, out var c2);
                float ro = VisR(o), rr = r + ro, d = Vector3.Distance(c1, c2); if (d >= rr) continue;
                float len = Vector3.Distance(oa, ob), t = len > 1e-4f ? Vector3.Distance(oa, c2) / len : 0.5f;
                y = Mathf.Max(y, Mathf.Lerp(o.A.y, o.B.y, t) + Mathf.Sqrt(rr * rr - d * d));
            }
            return y;
        }
        /// <summary>FOUNDATION-1: a piece moved straight up (or down) as it lies, its fire untouched: the same piece, its body with it</summary>
        public void LiftPiece(WoodPiece p, float dy) { var b = bodies?.Of(p); if (b != null) b.Lift(dy); else { p.A.y += dy; p.B.y += dy; p.Layout(); } }
        // FIRE2-REST: put just above where it would rest, then it settles by physics and is frozen where it lies (settle false: frozen
        // where it is put, the camp's authored lay). Pieces fall when what held them up burns away: the rest rule wakes them (WoodBodies)
        public void PlaceAt(WoodPiece p, Vector3 at, Vector3 dir, bool settle = true)
        {
            dir.y = 0f; dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.forward;
            var a = at - dir * (p.Len * 0.5f); var b = at + dir * (p.Len * 0.5f);
            float y = RestY(a, b, VisR(p), p) + (settle && bodies != null ? WoodBodies.DropM : 0f); a.y = b.y = y; p.A = a; p.B = b; p.Held = false; p.Layout();
            bodies?.Put(p, settle);
            PlacedAt[p.Id] = SceneS; CaughtAfter.Remove(p.Id);
        }
        void FixedUpdate() { if (bodies != null && W != null) bodies.Fixed(Time.fixedDeltaTime); }

        // ---------------- the frame ----------------
        void LateUpdate() { if (helpSet && Snow && !Snow.HelpShown) Snow.HelpShown = true; if (GroundRoof != null && one && one.Ready && Snow && bound == one.Valley.Ground && one.Valley.Player) GroundRoof.Tick(Snow.Field, one.Valley.Player.transform.position); }
        void Update()
        {
            if (!one || !one.Ready || one.Clock == null) return;
            HookShift(); HookFreeze(); // TERRAIN-1b: follow the host's window, freeze the pages that leave it
            if (bound != one.Valley.Ground) Setup();
            if (FireRocks.On) FireRocks.Tend(this, bodies, one.Valley.Player.transform, (x, z) => one.Valley.Ground.SurfaceHeight(x, z), SceneS); // FIRE-ROCKS-1: cobbles round the fire
            if (HotStones.On && FireRocks.On && one.Snow) HotStones.Tend(W, FireRocks.NearStones, one.Snow.AirC, one.Valley.Ground.PlayTime); // HEAT-1: the cobbles take and keep the fire's heat
            if (!helpSet && Snow.HelpReady) { helpSet = true; ApplyHelp(); }
            if (one.Valley.Camera) one.Valley.Camera.LookDownMin = view.lookDownDeg;
            // FIRE2-GATE (Coder 4): the boom drops when looking down at the fire; the tool on the back while the hands hold wood; the debug rows off
            if (one.Valley.Camera && !boomSet) { boomSet = true; one.Valley.Camera.Boom = CalmBoom.For(one.Valley.Camera.Settings); if (one.Dig) { one.Dig.StowIdle = true; one.Dig.BigKeyOff = true; } Snow.InfoRowsShown = false; }
            if (one.Dig) one.Dig.Stowed = Hands.Count > 0 || Dragged != null;
            float dt = Time.deltaTime; SceneS += dt;
            Aim();
            if (InputOn) Keys();
            HotOutOfHands();
            HoldInHands(); HandsLeftOutside(); SyncHold(); // FIRE2-HOLD: the twins first (a piece landed from the hold clears Held), then the bodies take it
            bodies?.Sync();
            float handKg = OneRule ? 0f : DragKg; foreach (var h in Hands) handKg += h.Kg + h.S[0].Water * h.S.Length;
            one.Valley.Player.SetLoad(this, handKg);
            DragFeel();
            // the model steps at a fixed 0.1 s (what its tests are tuned on), at most maxStepsPerFrame steps a frame (the rest of a slow frame is dropped)
            stepAcc = Mathf.Min(stepAcc + dt, Mathf.Max(1, maxStepsPerFrame) * StepS + 1e-4f); CostFrames++;
            PointWind(); while (stepAcc >= StepS) { stepAcc -= StepS; W.Step(StepS, WindToward, WindMs, FallCmH); bodies?.AfterModelStep(); CostMs += W.StepMs; CostSteps++; if (W.StepGcs > 0) CostGc++; if (W.StepMs > 1.0 && SceneS > 2f) { CostSlow++; if (W.StepGcs > 0) CostSlowGc++; } if (W.StepMs > CostWorstMs && SceneS > 2f) { CostWorstMs = W.StepMs; CostWorstParts = $"give {W.PartMs[0]:0.00} / reach {W.PartMs[1]:0.00} / move {W.PartMs[2]:0.00} / fires {W.PartMs[3]:0.00} ms, {W.Pieces.Count} pieces, {W.LiveSegs} live, {W.HotSegs} hot, {W.StepGcs} GC in it, at {SceneS:0} s, frame {Time.frameCount}"; } }
            if (GE.Survival.Signals.Signals.On) FireSignals.Tell(this, W.Groups, Time.time); // SIGNALS-1, off: nobody is told
            foreach (var p in W.Pieces) if (!p.Resting && !CaughtAfter.ContainsKey(p.Id) && p.AnyBurning && PlacedAt.TryGetValue(p.Id, out var t0)) { CaughtAfter[p.Id] = SceneS - t0; Debug.Log($"WOODFIRE caught: {p.Name} {p.Cm:0} cm after {SceneS - t0:0.0} s"); }
            ShowWood(); ShowFires(dt); Hud(); LastTick(); // FIRE-STATUS-1: the fire's words
            if (!Quench) Quench = gameObject.AddComponent<QuenchView>(); Quench.Show(W, dt); // SNOW-SMOTHER: steam and hiss where snow buries hot wood
        }
        public QuenchView Quench { get; private set; }

        // the crosshair: the camera's middle. The point it is on (the ground or a piece), and the piece it is on or nearest to it
        readonly List<WoodPiece> aimNear = new List<WoodPiece>();
        void Aim()
        {
            var cam = one.Valley.Camera.Cam.transform; Vector3 o = cam.position, f = cam.forward, end = o + f * 14f;
            // LAG-MEND-A: only wood that can be within the 14 m of either line, or in reach of the player, is asked (the same answers)
            var aimFrom = W.Pieces;
            if (W.SleepOn)
            {
                aimFrom = aimNear; aimNear.Clear(); float far = 15f + Vector3.Distance(o, one.Valley.Camera.AimRay.origin) + Vector3.Distance(o, one.Valley.Player.transform.position);
                foreach (var p in W.Pieces) { float m = far + p.Len * 0.5f; if ((p.Mid - o).sqrMagnitude <= m * m) aimNear.Add(p); }
            }
            float best = 14f; WoodPiece hitP = null;
            foreach (var p in aimFrom)
            {
                if (p.Held) continue; WoodFire.Closest(o, end, p.A, p.B, out var c1, out var c2);
                if (Vector3.Distance(c1, c2) <= Mathf.Max(VisR(p) + 0.03f, PickMinR)) { float t = Vector3.Distance(o, c1); if (t < best) { best = t; hitP = p; } }
            }
            float tg = 14f; for (float t = 0.3f; t < best; t += 0.05f) { var q = o + f * t; if (bound.SurfaceHeight(q.x, q.z) >= q.y) { tg = t; break; } }
            AimPoint = o + f * Mathf.Min(best, tg);
            // the piece: the one under the crosshair, else the one whose axis passes nearest the aim line (by angle), in reach.
            // HOLD-FEEL 8b: named along the crosshair as the damped boom will rest (FollowCamera.AimRay; the camera moves as before)
            var ar = one.Valley.Camera.AimRay;
            if (ar.direction.sqrMagnitude > 0.5f && (ar.origin - o).sqrMagnitude > 1e-8f)
            {
                o = ar.origin; f = ar.direction; end = o + f * 14f; best = 14f; hitP = null;
                foreach (var p in aimFrom)
                {
                    if (p.Held) continue; WoodFire.Closest(o, end, p.A, p.B, out var c1, out var c2);
                    if (Vector3.Distance(c1, c2) <= Mathf.Max(VisR(p) + 0.02f, PickMinR)) { float t = Vector3.Distance(o, c1); if (t < best) { best = t; hitP = p; } }
                }
                tg = 14f; for (float t = 0.3f; t < best; t += 0.05f) { var q = o + f * t; if (bound.SurfaceHeight(q.x, q.z) >= q.y) { tg = t; break; } }
            }
            var me = one.Valley.Player.transform.position; WoodPiece pick = null; float bestDeg = 9f;
            {
                MatchPick = null; float mCm = 1e9f, mD = 1e9f, line = view ? view.matchLineM : 0.15f, reach = view ? view.matchReachM : pickReachM;
                float tl = 14f; for (float t = 0.3f; t < 14f; t += 0.05f) { var q = o + f * t; if (bound.SurfaceHeight(q.x, q.z) >= q.y) { tl = t; break; } }
                var gEnd = o + f * tl; // the line runs to the first ground hit (through any piece on the way: a stick lying over the twigs does not hide them)
                foreach (var p in aimFrom)
                {
                    if (p.Held || p.AnyHot || p.AllAsh || p == Dragged || W.MatchTooThick(p) || p.Cm > mCm + 1e-4f) continue;
                    WoodFire.Closest(o, gEnd, p.A, p.B, out var c1, out var c2); float d = Vector3.Distance(c1, c2) - VisR(p);
                    if (d > line || Vector3.Distance(Flat(c2), Flat(me)) > reach || !DryAt(p, c2)) continue;
                    if (p.Cm < mCm - 1e-4f || d < mD) { mCm = p.Cm; mD = d; MatchPick = p; matchAt = c2; }
                }
            }
            foreach (var p in aimFrom)
            {
                if (p.Held || p.AllAsh || p == Dragged || p.Fixed) continue; WoodFire.Closest(o, end, p.A, p.B, out var c1, out var c2);
                if (Vector3.Distance(Flat(c2), Flat(me)) > pickReachM) continue;
                float deg = Vector3.Angle(f, c2 - o); if (p == hitP && best < tg) deg = 0f;
                if (deg < bestDeg) { bestDeg = deg; pick = p; }
            }
            // (direct: the line meets the piece before the ground, or within its own thickness past it: a piece half sunk in snow)
            Aimed = pick; AimedDirect = pick != null && pick == hitP && best < tg + VisR(pick) + 0.05f;
            if (AimTest != null && W.Pieces.Contains(AimTest)) { Aimed = AimTest; AimedDirect = true; AimPoint = AimTest.Mid; }
        }
        // gates only: the crosshair is on this piece (the gate need not turn the camera onto it)
        [System.NonSerialized] public WoodPiece AimTest;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        // the match goes out on wet wood: the same test as WoodFire.Light (the unburnt part nearest the match)
        bool DryAt(WoodPiece p, Vector3 near)
        {
            int bi = -1; float bd = 1e9f; for (int i = 0; i < p.S.Length; i++) { float d = (p.S[i].At - near).sqrMagnitude; if (p.S[i].S != SegState.Ash && d < bd) { bd = d; bi = i; } }
            return bi >= 0 && p.S[bi].Wet < Fire.smotherWet * 0.5f;
        }
        // why the piece under the crosshair takes no match (the label, when nothing near the line does)
        string NoMatch(WoodPiece a) => a == null || a.AnyHot || a.AllAsh ? "" : W.MatchTooThick(a) ? ", too thick for a match" : !DryAt(a, AimPoint) ? ", too wet for a match" : "";

        void Keys()
        {
            var kb = Keyboard.current; if (kb == null) return;
            HoldKeys(kb); // FIRE2-HOLD: F / hold F / G / Tab are the bench's (the old X and Q are gone)
            if (kb.cKey.wasPressedThisFrame) Strike();
            if (GE.Survival.Core.OldHud.Tests && kb.iKey.wasPressedThisFrame) DebugShown = !DebugShown;
            if (GE.Survival.Core.OldHud.Tests && kb.f3Key.wasPressedThisFrame) Snow.InfoRowsShown = !Snow.InfoRowsShown; // FIRE2-GATE: the weather/snow/load rows (debug)
            if (GE.Survival.Core.OldHud.Tests && kb.hKey.wasPressedThisFrame) { FullHelp = !FullHelp; ApplyHelp(); }
        }
        float HandsKg { get { float k = 0f; foreach (var h in Hands) k += HandKg(h); return k; } }
        static float HandKg(WoodPiece h) => ArmfulSettings.OneWeight ? ArmfulSettings.KgOf(h) : h.Kg; // ONE-WEIGHT-1: off, the wood alone as before; on, as drawn (with its water)
        // what F may take (the aim label asks this too, so the label and F agree): a burning piece only if thin (a stick) or by a cold end
        // (3+ parts: a branch, a trunk); heavier than the hands carry: dragged by one end, with empty hands
        public bool CanTake(WoodPiece p, out string why)
        {
            why = ""; if (p == null) { why = "nothing under the crosshair in reach"; return false; }
            if (Dragged != null) { why = $"dragging the {Dragged.Name}: F lets it go"; return false; }
            if (HotRefused(p, out why)) return false;
            if (Live != null && !ArmOk(Live)) { why = $"the hands hold the {Live.Name}: Q sets it down"; return false; }
            if (Live != null && !ArmOk(p)) { why = p.AnyHot ? "a burning piece never goes in the arms" : $"the {p.Name} is carried alone: Q set down first"; return false; }
            if (Live != null && !ArmFits(p)) { why = $"the arms are full ({ArmLoad}/{ArmfulSettings.Live.budget}): Q set down, hold Q all"; return false; }
            if (p.AnyHot && p.Cm > brandMaxCm && ColdEnd(p) < 0) { why = $"the {p.Name} is burning: no cold end to take it by"; return false; }
            if (Heavy(p)) { if (Hands.Count > 0) { why = $"the {p.Name} needs both hands: put the rest down"; return false; } return true; }
            if (HandsKg + HandKg(p) > handsMaxKg) { why = "the hands are full"; return false; }
            return true;
        }
        // HANDS-2 (Lead 12-13): drag only when longer than ArmfulSettings.dragFromLenM or heavier than handsMaxKg
        bool Heavy(WoodPiece p) => DragOnly(p);
        // the end a hand can hold: 0 the A end, 1 the B end, -1 none (both ends hot). Cold, and not heating past coldEndMax
        public int ColdEnd(WoodPiece p)
        {
            int n = p.S.Length; if (n < 3) return p.AnyHot ? -1 : 0;
            bool a = p.S[0].S == SegState.Cold && p.S[0].Heat < coldEndMax, b = p.S[n - 1].S == SegState.Cold && p.S[n - 1].Heat < coldEndMax;
            if (a && b) return p.S[0].Heat + Hot(p.S[1]) * 0.01f <= p.S[n - 1].Heat + Hot(p.S[n - 2]) * 0.01f ? 0 : 1;
            return a ? 0 : b ? 1 : -1;
        }
        public bool Take()
        {
            var p = Aimed; if (!CanTake(p, out var why)) { Say(why); return false; }
            bool hot = p.AnyHot;
            if (Heavy(p))
            {
                // dragged by the end nearest the crosshair (by the cold end if it burns)
                int e = ColdEnd(p); dragByA = hot ? e == 0 : Vector3.Distance(p.A, AimPoint) <= Vector3.Distance(p.B, AimPoint);
                // FIX-PLAY 3: the hand goes to the end, the end never comes to the hand: the aimed end if in reach, else the other one
                // if that is (not a burning piece's hot end), else walk to it
                var body = one.Valley.Player.transform.position; float Reach(Vector3 end) => Vector2.Distance(new Vector2(end.x, end.z), new Vector2(body.x, body.z));
                float rA = Reach(dragByA ? p.A : p.B), rB = Reach(dragByA ? p.B : p.A);
                if (rA > takeReachM) { if (!hot && rB <= takeReachM) dragByA = !dragByA; else { TooFar($"the {p.Name}'s end is out of reach ({Mathf.Min(rA, hot ? rA : rB):0.0} m): walk to its end"); return false; } }
                dragHoldM = Mathf.Max(0.05f, Reach(dragByA ? p.A : p.B)); dragLiftK = 0f; dragBody0 = body;
                Dragged = p; p.Carried = true; PlacedAt.Remove(p.Id); Say(hot ? $"took the {p.Name} by its cold end" : $"took the {p.Name} by one end: drag it, walk into the fire to push it in, Q let go"); return true;
            }
            if (p.Kg >= logReachKg)
            {
                // FIX-PLAY 3: a log in the arms is taken where the crosshair meets it, within the arms' reach (the hold then brings it the last bit)
                var ray = one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); GE.Survival.Hold.HoldRig.ClosestRaySegment(ray, p.A, p.B, out _, out var at, out _);
                var body = one.Valley.Player.transform.position; float d = Vector2.Distance(new Vector2(at.x, at.z), new Vector2(body.x, body.z));
                if (d > logReachM) { TooFar($"the {p.Name} is out of reach ({d:0.0} m): step up to it"); return false; }
            }
            return HoldTake(p, hot);
        }
        // C: the match goes to the thinnest wood within a hand's breadth of the crosshair point (tinder under a lay), else the aimed piece
        public bool Strike()
        {
            // MATCH-AIM: the piece the label names (MatchPick); with none, the piece under the crosshair says why not, as before
            var p = MatchPick; var near = matchAt; if (p == null) { p = Aimed; near = AimPoint; }
            if (p == null) { Say("nothing to light under the crosshair"); return false; }
            if (Matches <= 0) { Say("no matches left"); return false; }
            var r = W.Light(p, near, true);
            if (r == WoodFire.LightResult.Nothing) { Say(p.Held || p.Carried ? $"the {p.Name} will not take a match in the hands: lay it down first" : $"the {p.Name} will not burn"); return false; } // PLAY-FIX-6: held or carried wood never catches, so no match is spent and it does not say "caught"
            if (r == WoodFire.LightResult.TooThick) { Say($"a match will not light a {p.Name}: put kindling under it"); return false; }
            Matches--; if (r == WoodFire.LightResult.TooWet) { Say($"the {p.Name} is too wet: the match went out"); return false; }
            Say($"the {p.Name} caught ({Matches} matches left)"); if (!CaughtAfter.ContainsKey(p.Id)) CaughtAfter[p.Id] = 0f; return true;
        }
        void HoldInHands()
        {
            var t = one.Valley.Player.transform; var fwd = Flat(t.forward).normalized;
            if (Dragged == null) handDrag = null;
            if (Dragged != null && !DragByHand(t.position))
            {
                // FIX-PLAY 3: held where it was taken; it comes in to dragReachM only as he walks (dragSettle per m), lifted over dragLiftS
                float walked = Vector2.Distance(new Vector2(t.position.x, t.position.z), new Vector2(dragBody0.x, dragBody0.z)); dragBody0 = t.position;
                dragHoldM = Mathf.MoveTowards(dragHoldM, dragReachM, walked * dragSettle); dragLiftK = Mathf.MoveTowards(dragLiftK, 1f, Time.deltaTime / Mathf.Max(0.01f, dragLiftS));
                var ge = Flat((dragByA ? Dragged.A : Dragged.B) - t.position); Drag(t.position + (ge.sqrMagnitude > 1e-4f ? ge.normalized : fwd) * dragHoldM);
            }
            DipPose(); // FIX-PLAY 8
            for (int k = 0; k < Hands.Count; k++)
            {
                var p = Hands[k]; if (p == Live) continue; // FIRE2-HOLD: the top piece is in the mover's hand
                if (p.AnyHot)
                {
                    // a torch: held by its cold end in the right hand, up and out, the burning end away from the body
                    var hand = t.position + Vector3.up * 1.0f + fwd * 0.3f + t.right * 0.28f; var tip = hand + (fwd * 0.55f + Vector3.up * 0.8f).normalized * p.Len;
                    if (Hot(p.S[0]) >= Hot(p.S[p.S.Length - 1])) { p.A = tip; p.B = hand; } else { p.A = hand; p.B = tip; }
                    p.Layout(); continue;
                }
                var mid = t.position + Vector3.up * (0.95f + 0.06f * k) + fwd * 0.45f;
                p.A = mid - t.right * (p.Len * 0.5f); p.B = mid + t.right * (p.Len * 0.5f); p.Layout();
            }
        }

        // a dragged piece: its end in the hand, the other end on the ground. Pulled, it trails behind the hand (towed); pushed, it slides
        // along its own line (into a fire: that feeds it); the hand moving sideways swings it about the end on the ground. It goes through
        // other wood (no knocks) and over the ground; the model sees it lying (Held false), so the end in the fire burns on meanwhile
        public void Drag(Vector3 hand)
        {
            var p = Dragged; if (p == null) return;
            if (p.AllAsh || !W.Pieces.Contains(p)) { p.Carried = false; Dragged = null; return; }
            Vector3 grip = dragByA ? p.A : p.B, far = dragByA ? p.B : p.A;
            float L = p.Len, r = VisR(p), lift = Mathf.Min(dragGripM, L * 0.5f) * dragLiftK, lf = Mathf.Sqrt(Mathf.Max(0.01f, L * L - lift * lift));
            var g = Flat(hand); var f = Flat(far); var v = f - g; var d0 = f - Flat(grip); d0 = d0.sqrMagnitude > 1e-6f ? d0.normalized : Flat(one.Valley.Player.transform.forward).normalized;
            if (v.magnitude >= lf) f = g + v.normalized * lf;
            else { float vd = Vector3.Dot(v, d0); f += d0 * (-vd + Mathf.Sqrt(Mathf.Max(0f, vd * vd - v.sqrMagnitude + lf * lf))); }
            var fb = f; fb.y = bound.SurfaceHeight(fb.x, fb.z) + r;
            grip = new Vector3(g.x, bound.SurfaceHeight(g.x, g.z) + r + lift, g.z); far = fb;
            if (dragByA) { p.A = grip; p.B = far; } else { p.A = far; p.B = grip; }
            p.Layout();
        }
        // FIRE2-HOLD: wood taken out of the hands by other code (the lean-to build, a death drop) leaves the hold: the hand's twin is
        // let go where it is, frozen (SyncHold then poses it from the wood), and the armful's next piece comes up
        void HandsLeftOutside()
        {
            if (Hold == null || !Hold.Ready || Live == null || Hands.Contains(Live)) return;
            var t = TwinOf(Live); Live = null;
            if (t != null) { Hold.Stow(t); t.Col.enabled = true; t.Held = false; }
            NextUp();
        }
        public float DragKg => Dragged == null ? 0f : ArmfulSettings.KgOf(Dragged) * dragLoad; // ONE-WEIGHT-1: off the same as before (wood + water); on, as drawn

        static float Hot(WoodSeg s) => s.S == SegState.Burning ? 2f : s.S == SegState.Ember ? 1f + s.Heat * 0.5f : s.Heat;
        // the warmth the fire gives the body (the snow rig adds it to the air)
        float HeatAtChest(Vector3 chest) => W == null ? 0f : FireRig.FeltCap(W.FeltC(chest) + StonesC(chest), view.feltFireMaxC) * WindKeep(chest);
        // HEAT-1: what warm cobbles give back (0 with fire.hot_stones off, so the sum is today's to the bit)
        float StonesC(Vector3 chest) => HotStones.On && one && one.Snow ? HotStones.FeltC(chest, one.Snow.AirC, W.Set.feltCPerKw) : 0f;
        // HARD-1 (Lead 12-13: the lean-to's lee keeps the fire's warmth, the windward side strips it): the felt fire heat x this.
        // The wind at the body after its shelter (the lean-to, a snow wall, the ground: the snow rig's upwind rays) strips the heat.
        // Off (FireWindStripPerMs 0) in every scene but the ones that set it.
        [System.NonSerialized] public float FireWindStripPerMs, FireWindKeepMin = 0.3f;
        public float WindKeepNow { get; private set; } = 1f;
        float WindKeep(Vector3 chest)
        {
            if (FireWindStripPerMs <= 0f || !one || !one.Snow || one.Snow.Weather == null) return WindKeepNow = 1f;
            float sh = one.Snow.ShelterAt(chest - Vector3.up * 1.2f, 1f), wind = WindMsAt(chest) * (1f - one.Snow.Settings.felt.shelterCut * sh);
            return WindKeepNow = Mathf.Clamp(1f - FireWindStripPerMs * wind, Mathf.Clamp01(FireWindKeepMin), 1f);
        }

        // ---------------- showing it ----------------
        static readonly Color DryPale = new Color(0.6f, 0.52f, 0.42f);
        static readonly Color Dry = new Color(0.46f, 0.34f, 0.22f), Char = new Color(0.07f, 0.06f, 0.055f), Crust = new Color(0.55f, 0.54f, 0.53f), Ash = new Color(0.55f, 0.55f, 0.53f);
        readonly List<WoodPiece> gone = new List<WoodPiece>(); bool boomSet;
        // FIRE2-GATE (Coder 4): the sawn ends of a log or round drawn lighter (end grain), so a round reads as a round from above, not a box
        readonly Dictionary<WoodPiece, Transform[]> caps = new Dictionary<WoodPiece, Transform[]>();
        static readonly Color Grain = new Color(0.82f, 0.68f, 0.48f);
        void EndGrain(WoodPiece p, int i, Quaternion rot, Vector3 axis, float r, WoodSeg s, Color col, Color em, int sl = 0)
        {
            if (CharcoalLook.Is(p)) return;
            if (Instanced)
            {
                var ax = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.right; bool none = p.Cm < 5f || p.Kind == "trunk";
                for (int k = 0; k < 2; k++)
                {
                    if (p.S.Length > 1 && k != (i == 0 ? 0 : 1)) continue;
                    int slot = sl + p.S.Length + k;
                    if (none || s.S == SegState.Ash) { draw.Hide(slot); continue; }
                    var cc = s.S == SegState.Cold && !s.Charred ? Color.Lerp(Grain, col, Mathf.Clamp01(Mathf.Clamp01(s.Heat) * 0.8f + Mathf.Clamp01(s.Wet / 0.5f) * 0.15f)) : col;
                    draw.Set(slot, 0, Matrix4x4.TRS(k == 0 ? p.A - ax * 0.004f : p.B + ax * 0.004f, rot, new Vector3(r * 1.94f, 0.004f, r * 1.94f)), cc, em);
                }
                return;
            }
            if (p.Cm < 5f || p.Kind == "trunk") return;
            if (!caps.TryGetValue(p, out var cp))
            {
                cp = new Transform[2];
                for (int k = 0; k < 2; k++)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name = p.Kind + " " + p.Id + " end " + k; Destroy(go.GetComponent<Collider>());
                    go.transform.SetParent(root, false); go.GetComponent<Renderer>().sharedMaterial = woodMat; cp[k] = go.transform;
                }
                caps[p] = cp;
            }
            var dir = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.right;
            for (int k = 0; k < 2; k++)
            {
                if (p.S.Length > 1 && k != (i == 0 ? 0 : 1)) continue;
                var tr = cp[k]; tr.gameObject.SetActive(s.S != SegState.Ash);
                tr.position = (k == 0 ? p.A - dir * 0.004f : p.B + dir * 0.004f); tr.rotation = rot; tr.localScale = new Vector3(r * 1.94f, 0.004f, r * 1.94f);
                // fresh sawn wood is pale; it goes toward the wood's own colour as it heats, wets or chars
                var c = s.S == SegState.Cold && !s.Charred ? Color.Lerp(Grain, col, Mathf.Clamp01(Mathf.Clamp01(s.Heat) * 0.8f + Mathf.Clamp01(s.Wet / 0.5f) * 0.15f)) : col;
                mpb.SetColor(BaseId, c); mpb.SetColor(EmisId, em); tr.GetComponent<Renderer>().SetPropertyBlock(mpb);
            }
        }
        void ShowWood()
        {
            bool inst = Instanced; WoodRebuilt = 0;
            if (inst)
            {
                if (shown.Count > 0 || caps.Count > 0) DropObjects();
                if (!wasInst) dirtyWood.Clear();
                dirtyWood.Sweep(W.Pieces, W.SleepOn);
                foreach (var g in dirtyWood.Removed) if (slotOf.TryGetValue(g, out var at0)) { draw.Free(at0, SlotN(g)); slotOf.Remove(g); }
            }
            else if (wasInst && draw != null) { foreach (var kv in slotOf) draw.Free(kv.Value, SlotN(kv.Key)); slotOf.Clear(); draw.End(); }
            wasInst = inst;
            W.NotThere(shown, gone);
            foreach (var p in gone) { foreach (var tr in shown[p]) if (tr) Destroy(tr.gameObject); shown.Remove(p); if (caps.TryGetValue(p, out var cp)) { foreach (var tr in cp) if (tr) Destroy(tr.gameObject); caps.Remove(p); } }
            float t = Time.time;
            foreach (var p in W.Pieces)
            {
                Transform[] segs = null; int sl = 0;
                if (inst)
                {
                    if (p.Resting && p.DrawnTurn == p.SnowTurns && !rebuildAllWood) continue; // LAG-MEND-A: asleep and drawn since its snow last changed
                    p.DrawnTurn = p.Resting ? p.SnowTurns : -1;
                    bool fresh = !slotOf.TryGetValue(p, out sl); if (fresh) { sl = draw.Alloc(SlotN(p)); slotOf[p] = sl; }
                    bool changed = dirtyWood.Changed(p);
                    if (!fresh && !changed && !rebuildAllWood && !WoodDirty.Live(p)) continue;
                    WoodRebuilt++;
                    if (p.Stone) { DrawPiece(sl, p, Matrix4x4.identity); continue; }
                }
                if (!inst && !shown.TryGetValue(p, out segs))
                {
                    segs = new Transform[p.S.Length];
                    for (int i = 0; i < segs.Length; i++)
                    {
                        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name = p.Kind + " " + p.Id + "/" + i; Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(root, false); go.GetComponent<Renderer>().sharedMaterial = woodMat; segs[i] = go.transform;
                    }
                    shown[p] = segs;
                }
                var axis = p.B - p.A; float segLen = axis.magnitude / p.S.Length; var rot = Quaternion.FromToRotation(Vector3.up, axis.sqrMagnitude > 1e-8f ? axis : Vector3.right);
                for (int i = 0; i < p.S.Length; i++)
                {
                    var s = p.S[i]; var tr = inst ? null : segs[i]; float r = VisR(p, i);
                    var scl = new Vector3(r * 2f, segLen * 0.5f * (s.S == SegState.Ash ? 0.6f : 1f), r * 2f);
                    if (!inst) { tr.position = s.At; tr.rotation = rot; tr.localScale = scl; }
                    // the wood: darker wet, scorching dark as it heats, black burning with an orange glow, embers red, ash grey
                    // DRY-1: dry wood pale and greyed, wet wood dark (35% wet nearly the darkest)
                    var wood = Color.Lerp(DryPale, Dry * 0.55f, Mathf.Clamp01((s.Wet - 0.1f) / 0.3f));
                    float scorch = s.S == SegState.Cold ? Mathf.Clamp01(s.Heat) * 0.7f + (s.Charred ? 0.5f : 0f) : 1f;
                    var col = s.S == SegState.Ash ? Ash : Color.Lerp(wood, Char, Mathf.Clamp01(scorch));
                    // SIZZLE (4): burnt wood out of the fire is matte black under a grey crust; water darkens it only a little (it does not go brown)
                    if (s.S == SegState.Cold && s.Charred) col = p.Kind == "charcoal" ? Char : Color.Lerp(Color.Lerp(Char, Crust, 0.15f + 0.7f * Mathf.Repeat(p.Id * 0.618f + i * 0.377f, 1f)), Char, Mathf.Clamp01(s.Wet / 0.5f) * 0.2f + Mathf.Clamp01(s.Heat) * 0.5f);
                    bool lump = CharcoalLook.Is(p);
                    if (lump) col = CharcoalLook.Tint(p, s);
                    float flick = 0.75f + 0.5f * Mathf.PerlinNoise(t * 4f, p.Id * 1.7f + i);
                    var em = WoodFlames.Glow(s, flick, ref col);   // FIRE-VIEW-W 2 (Coder 4): the burning wood's look is the view's
                    TorchHook.Draw(p, i, ref s.At, ref scl, ref col, ref em); // TORCH-1
                    if (lump) em *= CharcoalLook.S.glow;
                    if (lump && !inst) ShowLump(tr, p, i);
                    if (inst)
                    {
                        if (lump) DrawLump(sl + i, p, i, Matrix4x4.identity, col, em);
                        else draw.Set(sl + i, 0, Matrix4x4.TRS(s.At, rot, scl), col, em);
                        int cs = sl + p.S.Length + 2 + i;
                        if (dry != null && dry.CapPose(p, i, out var cm)) draw.Set(cs, 1, lump ? CharcoalLook.Cap(p, s.At, r, cm) : cm, WoodDryView.SnowCol, Color.black); else draw.Hide(cs);
                    }
                    else { if (!lump) { tr.position = s.At; tr.localScale = scl; } mpb.SetColor(BaseId, col); // TORCH-1: the drawn place and size as the torch gives them (the same values when it gives none); a lump keeps its own pose
                    mpb.SetColor(EmisId, em); tr.GetComponent<Renderer>().SetPropertyBlock(mpb); }
                    if (i == 0 || i == p.S.Length - 1) EndGrain(p, i, rot, axis, r, s, col, em, sl);
                }
            }
            dry?.Show(W, Time.deltaTime, WindToward, WindMsHim, inst ? draw : null); // DRY-1: snow caps and drying steam
            if (inst) draw.End();
        }
        // WOOD-DRAW: switched to the instanced path: the per-segment objects go
        void DropObjects()
        {
            foreach (var kv in shown) foreach (var tr in kv.Value) if (tr) Destroy(tr.gameObject);
            foreach (var kv in caps) foreach (var tr in kv.Value) if (tr) Destroy(tr.gameObject);
            shown.Clear(); caps.Clear();
        }
        // one FireView per fire (a group of burning wood): flame, glow, smoke, steam and light; the wood is drawn above (pieces = 0)
        void ShowFires(float dt)
        {
            FireView.Eye = one.Valley.Camera.Cam;
            for (int k = 0; k < W.Groups.Count; k++)
            {
                var g = W.Groups[k]; if (k == views.Count) views.Add(FireView.Make(root, view, "Wood fire " + k));
                var v = views[k]; float vis = WoodFlames.Visible(W, g); // SNOW-SMOTHER: the snow hides the glow and light of what it buries
                if (vis < 0.02f) { if (v.gameObject.activeSelf) v.gameObject.SetActive(false); continue; }
                if (!v.gameObject.activeSelf) v.gameObject.SetActive(true);
                var look = LookOf(g); look.Glow *= vis; float wet = g.WoodKg > 0f ? g.WaterKg / g.WoodKg : 0f;
                v.Held = g.Held;
                WoodFlames.FeetOf(W, g, v);   // FIRE-VIEW-W (Coder 4): the flames on its burning segments
                CharcoalLook.Low(W, g, v, ref look);
                v.Show(look, g.Kw * vis, 0, wet, g.WoodKg, g.Held ? g.At : OnSurface(g.At), WindToward, WindMsAt(g.At), dt, g.Burning, Fading.None, g.WaterKg);
            }
            for (int k = W.Groups.Count; k < views.Count; k++) if (views[k].gameObject.activeSelf) views[k].gameObject.SetActive(false);
            if (Fed != kickedFed) // AUDIT 12-17: wood laid on a fire answers at once: sparks and a jump of light on the nearest burning fire
            {
                int n = Fed - kickedFed; kickedFed = Fed; FireView best = null; float bd = 1.5f * 1.5f;
                for (int k = 0; k < W.Groups.Count && k < views.Count; k++) { float d = (W.Groups[k].At - FedAt).sqrMagnitude; if (d < bd && views[k].gameObject.activeSelf) { bd = d; best = views[k]; } }
                if (best && n > 0) best.Kick(n);
            }
        }
        public static Burn.Look LookOf(WoodGroup g)
        {
            var size = g.Burning == 0 ? FireSize.Ember : g.Kw < 8f ? FireSize.Small : g.Kw < 22f ? FireSize.Steady : FireSize.Big;
            float steam = Mathf.Clamp01(g.DryKgS * 2600f / Mathf.Max(1f, g.Kw));
            return new Burn.Look { Size = size, FlameM = g.FlameM, Glow = Mathf.Clamp01(g.EmberKw / 2f + (g.Burning > 0 ? 0.3f : 0f)), Steam = steam, Smoke = Mathf.Clamp01(0.15f + steam), Soot = 0f, Draw = 1f };
        }

        // HANDS-1: the armful as counts by kind ("3 sticks, 2 twigs"), burning pieces named
        public string ArmWords()
        {
            var n = new Dictionary<string, int>(); var order = new List<string>();
            foreach (var h in Hands) { string k = h.Name + (h.AnyBurning ? " (burning)" : ""); if (!n.ContainsKey(k)) { n[k] = 0; order.Add(k); } n[k]++; }
            var sb = new System.Text.StringBuilder(); foreach (var k in order) sb.Append(n[k] == 1 ? k : k.StartsWith("kindling") ? $"{n[k]} {k}" : $"{n[k]} {k}s").Append(", ");
            return sb.ToString().TrimEnd(' ', ',');
        }
        // HANDS-1 (12-13): the bottom line is keys only and short; the sentences live behind H
        public const string ShortHelp = "F take    Q down    hold Q all    C match    H help";
        public static string KeysHelp => GE.Survival.Core.WheelGate.BarOnly ? KeysHelpAll.Replace("     wheel turn it", "") : KeysHelpAll; // WHEEL-BAR-1: with play.wheel_bar on the wheel steps the bar
        const string KeysHelpAll = "F take, F again adds a light piece to the armful (a burning stick: a torch; a trunk by its cold end)     Q set one down     hold Q lay all on the fire / drop all     wheel turn it     G throw     C match     I readout     H all keys";
        void ApplyHelp()
        {
            if (!helpSet) return;
            Snow.SetHelp(FullHelp ? OneRig.Help.Replace("F fire here", "").Replace("5 calm  6 snowfall  7 blizzard  8 clear   [ ] turn the wind", one && one.DebugKeysNeedAlt ? "Alt+5..8 weather   Alt+[ ] wind" : "5 calm  6 snowfall  7 blizzard  8 clear   [ ] turn the wind") + "\n" + KeysHelp + "     F3 weather rows" + ExtraHelpText() : ShortHelp);
            if (one.Dig) one.Dig.HideHud = !FullHelp;
        }

        // Extra H help lines (Lead 12-13: cut-1's axe and cold-1's look keys each rewrote the whole help, so one list vanished).
        // Any rig adds its own line once under a key of its own; the full help (H) shows them all in the order they were added.
        // Call again with the same key to change it, null or "" to take it away. Never call Snow.SetHelp for the full help yourself.
        readonly List<(string Key, string Line)> extraHelp = new List<(string, string)>();
        public void SetExtraHelp(string key, string line)
        {
            int at = extraHelp.FindIndex(e => e.Key == key);
            if (string.IsNullOrEmpty(line)) { if (at >= 0) extraHelp.RemoveAt(at); }
            else if (at >= 0) { if (extraHelp[at].Line == line) return; extraHelp[at] = (key, line); }
            else extraHelp.Add((key, line));
            ApplyHelp();
        }
        public string ExtraHelpText() { var sb = new System.Text.StringBuilder(); foreach (var e in extraHelp) sb.Append('\n').Append(e.Line); return sb.ToString(); }
        public void Say(string m) => Say(m, 4f);
        public void Say(string m, float sec) { LastSay = m; sayUntil = Time.unscaledTime + sec; Debug.Log("WOODFIRE " + m); } // TIER-0: a host's short top-line word

        void MakeHud()
        {
            var c = new GameObject("Wood fire HUD").AddComponent<Canvas>(); hudCanvas = c; c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50; c.transform.SetParent(transform, false);
            var cs = c.gameObject.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1280, 720);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cross = Label(c.transform, font, 22, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40f, 40f)); cross.text = "+";
            aimText = Label(c.transform, font, 17, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -22f), new Vector2(600f, 30f));
            sayText = Label(c.transform, font, 22, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(900f, 40f));
            handsText = Label(c.transform, font, 16, TextAnchor.LowerRight, new Vector2(1f, 0f), new Vector2(-16f, 70f), new Vector2(600f, 60f));
            noteText = Label(c.transform, font, 22, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-16f, -76f), new Vector2(700f, 40f)); noteText.color = new Color(1f, 0.85f, 0.5f, 1f);
            debugText = Label(c.transform, font, 15, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(16f, -160f), new Vector2(640f, 400f)); debugText.verticalOverflow = VerticalWrapMode.Overflow;
        }
        Text Label(Transform parent, Font font, int size, TextAnchor anchor, Vector2 pivot, Vector2 pos, Vector2 box)
        {
            var t = new GameObject("Text").AddComponent<Text>(); t.transform.SetParent(parent, false); t.font = font; t.fontSize = size; t.alignment = anchor;
            t.color = new Color(0.92f, 0.92f, 0.92f, 0.95f); t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0f, 0f, 0f, 0.6f);
            var r = t.rectTransform; r.anchorMin = r.anchorMax = pivot; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = box; return t;
        }
        public static string State(WoodPiece p)
        {
            int b = 0, e = 0, a = 0; float h = 0f; foreach (var s in p.S) { if (s.S == SegState.Burning) b++; else if (s.S == SegState.Ember) e++; else if (s.S == SegState.Ash) a++; h = Mathf.Max(h, s.S == SegState.Cold ? s.Heat : 0f); }
            if (b > 0) return "burning"; if (e > 0) return "embers"; if (a == p.S.Length) return "ash";
            bool ch = false; foreach (var s in p.S) ch |= s.Charred && s.S == SegState.Cold;
            return (h > 0.05f ? $"heating {h * 100f:0}%, " : "") + (p.Wet > 0.3f ? "wet" : p.Wet > 0.18f ? "damp" : "dry") + (ch ? ", charred" : "");
        }
        static string KgWords(float kg) => kg < 0.1f ? $"{Mathf.Max(1f, kg * 1000f):0} g" : $"{kg:0.0} kg";
        // HUD-1 step 2: the words of this rig for the one HUD, which writes them in its own places
        public string SayNow => Time.unscaledTime < sayUntil ? LastSay : "";
        Canvas hudCanvas;
        void Hud()
        {
            hudCanvas.enabled = !GE.Survival.Core.OldHud.Off || DebugShown && GE.Survival.Core.OldHud.Tests || !string.IsNullOrEmpty(Note);
            cross.enabled = aimText.enabled = sayText.enabled = handsText.enabled = !GE.Survival.Core.OldHud.Off;
            sayText.text = Time.unscaledTime < sayUntil ? LastSay : ""; noteText.text = Note;
            // FIRE2-HOLD: with a piece in the hand F sets it down (beyond the hands' reach: a toss onto the crosshair), Z adds a light piece to the armful
            var a = Aimed; var m = Matches > 0 ? MatchPick : null; string held = Live != null ? (StackAimed ? "     F add to armful" : "") + "     Q set down" + (Hands.Count > 1 ? (FireNearAim() != null ? "     hold Q lay all on the fire" : "     hold Q drop all") : "") : "";
            if (m != null) aimText.text = $"{m.Name}, {State(m)}" + (Live == null && a == m && CanTake(a, out _) ? "     F take" : "") + "     C match" + (Live == null && a != null && a != m && CanTake(a, out _) ? $"     F take {a.Name}" : "") + held;
            else aimText.text = a == null ? held.TrimStart() : $"{a.Name}, {State(a)}" + (Matches > 0 ? NoMatch(a) : "") + (Live == null ? (CanTake(a, out _) ? "     F take" : "") : held);
            if (Hands.Count == 0) handsText.text = $"matches {Matches}";
            else { handsText.text = (Hands.Count > 1 || ArmOk(Hands[0]) ? $"arms {ArmLoad}/{ArmfulSettings.Live.budget}, " : "") + $"{KgWords(HandsKg)}: {ArmWords()}     matches {Matches}"; }
            if (!DebugShown || !GE.Survival.Core.OldHud.Tests) { debugText.text = ""; return; }
            var o = new System.Text.StringBuilder($"FIRE-WOOD-1  {SceneS:0} s real   wind {WindMs:0.0} m/s   snow {FallCmH:0} cm/h   step {StepMs:0.000} ms   pieces {W.Pieces.Count}\n");
            foreach (var g in W.Groups) o.Append(g.Held ? "torch: " : "fire: ").Append($"{g.Kw:0.0} kW  flame {g.FlameM:0.00} m  {g.Pieces} pieces, {g.Burning}/{g.Segs} burning  wood {g.WoodKg:0.0} kg  r {g.Radius:0.00} m" + (HotStones.On ? $"  {HotStones.WoodFireC(Mathf.Max(0f, g.Kw - g.CarriedKw)):0} C" : "") + "\n"); // HEAT-1: wood SHOWS its fire's temperature (from its row), it does not read one
            if (HotStones.On) o.Append($"warm cobbles {HotStones.Warm}\n");
            if (a != null)
            {
                o.Append($"aimed: {a.Name} {a.Cm:0} cm {a.Kg:0.00} kg  water {a.Wet * 100f:0}%"); if (CaughtAfter.TryGetValue(a.Id, out var ca)) o.Append($"  caught after {ca:0.0} s"); o.Append('\n');
                foreach (var s in a.S) o.Append($"  {s.S} heat {s.Heat * 100f:0}%  in {s.Q:0.00} kW  out {s.Kw:0.00} kW  {s.Kg:0.000} kg\n");
            }
            o.Append($"felt at the chest {HeatAtChest(one.Valley.Player.transform.position + Vector3.up * 1.3f):0} C");
            debugText.text = o.ToString();
        }
    }
}
