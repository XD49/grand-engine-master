using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.Grid
{
    // GRID-1 (Lead 12-19, the week's JOB 2). The build grid, the first pieces. Sits beside the loop on the fire rig object.
    //   THE SLAB: a flat stone made of slabStones cobbles from the pack, set on the ground where the crosshair meets it, facing
    //     the way the camera looks. It sets a grid round it: radius slabR (a second test slab: bigSlabR), cells cellM square on
    //     the slab's own axes. A cell is valid when its ground is flat: the spread of 5 heights (4 corners + middle) under
    //     flatSpreadM. Dig levelling flattens: the cells are read again every reReadS, so a levelled cell turns valid. The slab
    //     has no collider: wood laid on it lies on the ground as before, so a fire burns on the slab unchanged.
    //   B: the build mode, B again cycles the piece: WALL -> AMMO BOX -> SLAB -> BIG SLAB (8 m, test) -> off (with no slab yet
    //     it starts on SLAB). While a grid piece is held the valid cells of the grid under the crosshair are drawn faintly.
    //     Left mouse sets the ghost's piece (green: it fits; red: why not, said); right mouse takes the aimed piece back (its cost
    //     returns). The gun does not fire or aim in the build mode (LoopGun.TriggerTaken).
    //   THE WALL (GRID-2): a piece in the MIDDLE of a cell (GridWall: the stone-wall-style joining in wood), wallSticks sticks;
    //     it joins the pieces beside it on its own level and re-shapes them at once. Pieces stack: aim at a piece's top to set one
    //     on it, at its side to set one beside it on the same level (a piece may hang off a side neighbour: windows). Taking one
    //     back that would leave another with no support (no ground, nothing below, nothing beside) is refused. Blocks bodies (he
    //     can stand on top), the wind and the swarm, breaks by damage. The swarm's height query: BreakCells.PiecesHigh.
    //   THE AMMO BOX: on a cell: boxSticks sticks. Left mouse on a box in the build mode (any piece) puts every carried
    //     magazine and shell into it. Walking within boxTakeM: it tops you up from its stock (the pile's rule, but finite: what
    //     you put in is all there is). Seen: the magazines on its lid, the line; heard: pickup_rustle; empty: says so.
    //   BOX-1 (director 12-20, Coder 4 under the Lead's grant): a new box comes FULL (boxFullMags magazines of the gun in hand's
    //     kind); standing within boxTakeM tops the spares up one magazine a beat (boxBeatS) while below the maximum, every time
    //     (no leave-and-return or only-when-dry rule). Seen: a magazine leaves its stack, the count ticks; heard: reload_end a
    //     magazine; empty: the stack is gone and one dry click as you step up. Filling it from the pack still works.
    //   FLOOR-1 (director 12-20): a FLOOR unit, one cell, on a wall top of ANY height (systemic: the player decides), its top flush
    //     with that level's top. A unit is HELD when a path of at most floorReachN floor units (4 ways, same level) leads to a
    //     CAPPED unit (a standing wall piece, held down to the ground, right under it). Placing: on a wall top, or beside a held
    //     floor within the reach. After every break or take-back the units that lost their hold are booked to fall one at a
    //     time outward from the change: each creaks floorCreakS first (a shake, a tilt toward the gap, a low crack), then
    //     falls (its collider off at once: he and the ammo box on it drop with it), lands on what is under it, splits into
    //     planks with no colliders. A support set back before a unit's turn saves it. floorSticks sticks a unit.
    //   WALLS-CW-2 (Lead 12-24): wallStarts: no stone slab. The first wall sets the grid (its cell is the middle, facing his look) for its
    //     own sticks only; the grid grows slabR round every wall set, and a wall up to joinM from its walls joins the same rows; farther
    //     off starts a new grid. A grid with nothing left on it is gone. Off (every old scene): the slab, as before.
    //   STAIR-1 (director 12-20, "for me only"): a STAIR block, one cell, 1 m: steps of stairStepM (0.25: 4) up to a wall top's height,
    //     walked up with W only. A wall piece in every rule (held, gnawed, broken, the swarm's 1 m wall: they climb or gnaw it; they
    //     do not walk it). On the ground or on a held wall piece (level n); nothing goes on it. Its high side faces the way he looks,
    //     or a floor / wall top beside it at its top's height; R turns it. A floor beside its high side, one level up, is held by
    //     it as by a wall top. Its support gone, it drops (FLOOR-1b). stairSticks sticks.
    [DefaultExecutionOrder(9600)]
    public sealed class GridBuild : MonoBehaviour, IWallStack
    {
        [Header("the slab")] public float slabR = 4f, bigSlabR = 8f, cellM = 1f, flatSpreadM = 0.25f, reReadS = 0.5f; public int slabStones = 3;
        [Header("the pieces")] public int wallSticks = 3, boxSticks = 2; public float reachM = 9f, wallHp = 60f;
        [Header("the ammo box")] public float boxTakeM = 1.4f;
        [Tooltip("BOX-1: magazines (of the gun in hand's kind) a new ammo box holds")] public int boxFullMags = 10;
        [Tooltip("BOX-1: one magazine from the box to his spares every this many s while he stands by it")] public float boxBeatS = 0.4f;
        public int BoxBeats, BoxDryClicks; // BOX-1 read-outs (gates)
        [Header("the floor (FLOOR-1)")] public int floorSticks = 2;
        [Tooltip("FLOOR-1: a floor unit holds while a path of at most this many floor units leads to a capped unit (one right on a wall top)")] public int floorReachN = 3;
        [Tooltip("FLOOR-1: a unit that lost its hold creaks this long, then falls, s")] public float floorCreakS = 0.6f;
        [Tooltip("FLOOR-1: the next unit of a crumble falls this much later, s (one at a time, outward)")] public float floorStepS = 0.3f;
        public int FloorsLaid, FloorsFallen, FloorCrumbles; // read-outs (gates)
        [Header("the stair (STAIR-1)")] public int stairSticks = 3;
        [Tooltip("STAIR-1: the rise of a step, m (1 m over a whole number of steps: 0.25 = 4 steps; his walker steps up 0.4 m at most)")] public float stairStepM = 0.25f;
        public int StairsLaid, StairTurns; int stairTurn; public static bool GateTurn;
        public void Restep() { foreach (var s in Slabs) foreach (var w in s.Walls) if (w && w.Stair) w.Restep(stairStepM); }

        public enum Piece { None, Wall, Box, Slab, BigSlab, Floor, Stair }
        public Piece Holding { get; private set; }
        public sealed class Cell { public Vector2Int K; public Vector3 At; public bool Valid; public float Spread; public AmmoBox Box; }
        public sealed class Slab { public int ClosedFrame = -1; public readonly HashSet<Vector2Int> ClosedWalls = new HashSet<Vector2Int>(), ClosedIn = new HashSet<Vector2Int>(); /* CLOSED-BOX-1 */ public Vector3 At; public float Yaw, R; public Transform Root; public readonly Dictionary<Vector2Int, Cell> Cells = new Dictionary<Vector2Int, Cell>(); public readonly List<GridWall> Walls = new List<GridWall>(); public readonly List<GridFloor> Floors = new List<GridFloor>(); public int ValidN; public MeshFilter View; public readonly List<Collider> Drifts = new List<Collider>(); /* WALLS-CW-1 */ public bool Free; /* WALLS-CW-2: begun by a wall, no slab */ }
        public sealed class AmmoBox { public Slab S; public Cell C; public Transform Root; public int Mags, Shells, Rifle; /* GUN-4: rifle magazines */ public readonly List<GameObject> Shown = new List<GameObject>(); public bool In; public int MarkMags = -1, MarkShells = -1, MarkRifle = -1; public float FlyT = -9f, BeatT = -9f; public GridFloor On; /* FLOOR-1: set on a floor unit */ }
        public readonly List<Slab> Slabs = new List<Slab>();
        public readonly List<AmmoBox> Boxes = new List<AmmoBox>();
        public int Placed, Removed, Refused, BoxTakes, BoxFills, BoxEmptyVisits, WallStages; public string LastLine = "";

        WoodFireRig rig; LoopInventory inv; OneRig one; LoopGun gun;
        [System.NonSerialized] public Material WallPanelMat, WallPostMat; // MAT-WALL-2: what new wall pieces wear (null: the grey-box wood, as before)
        Material floorMat, stoneMat, woodMat, darkMat, ghostOk, ghostNo, cellMat, crateMat, magMat;
        Transform root, ghost, ghostPole; readonly Transform[] ghostArms = new Transform[4]; GameObject ghostWall, ghostBox, ghostSlab, ghostFloor, ghostStair; Transform ghostStairLook; Material ghostStairMat; GridFloor aimFloor; float aimTopY; float readT;
        bool aimOk; string aimWhy = ""; Slab aimSlab; Cell aimCell; Vector2Int aimK; int aimLv; Vector3 aimAt; bool aimHas;
        public Vector2Int AimK => aimK; public int AimLevel => aimLv; public bool AimOk => aimOk; public string AimWhy => aimWhy; public bool GhostPole => ghostPole && ghostPole.gameObject.activeSelf;
        public static bool GateB, GateLeft, GateRight; // the gate's presses (real input is read too)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetGate() { GateTurn = GateB = GateLeft = GateRight = false; } // AUDIT-STATICS-1: Play starts without a domain reload

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); inv = GetComponent<LoopInventory>(); gun = GetComponent<LoopGun>(); one = FindAnyObjectByType<OneRig>(); }
            if (!rig || !rig.Ready || !inv || inv.Inv == null || one == null || one.Valley == null || !one.Valley.Player) return;
            if (!root) Make();
            if (gun) LoopGun.TriggerTaken = () => Holding != Piece.None;
            if (!stocked && (!gun || gun.Ready)) Stock();
            ClosedHook(closedShelters);
            if (stonesDueT > 0f && Time.time >= stonesDueT) { stonesDueT = 0f; LayStones(); }
            if (LoopRig.MouseHint != hintMine) { hintPrev = LoopRig.MouseHint; hintMine = Hint; LoopRig.MouseHint = hintMine; }
            Keys();
            if ((readT += Time.deltaTime) >= reReadS) { readT = 0f; foreach (var s in Slabs) Read(s); }
            Aim(); Ghost(); Views(); BoxesTick(); FloorsTick(); SagTick();
        }

        // ---------------- GRID-1b: the playground never blocks on gathering (director 12-19 "no stone") ----------------
        // the pack starts with stones for 3 slabs + the big slab, sticks for 20 walls, full ammo; loose stones and sticks lie
        // beside the start (F takes them, as anywhere)
        [Header("start pack (playground)")] public int startStones = 12, startSticks = 60, looseStones = 6, looseSticks = 20;
        [Tooltip("The playground fills his ammo at the start (off in the one world)")] public bool startAmmo = true;
        [Tooltip("B also offers the 8 m test slab (off in the one world)")] public bool testSlab = true;
        [Header("on real land (WALLS-CW-1)"), Tooltip("The land rules: feet down to firm ground, joined tops, rocks and hulls in the way (off: flat ground only, as in the playground)")] public bool onLand;
        [Tooltip("Land: a wall, floor post or stair goes on a cell whose 5 heights lie within this, m (0.7 = about 27 degrees)")] public float landSpreadM = 0.7f;
        [Tooltip("Land: a piece takes the height of the standing piece beside it (level tops) while its bottom is at most this far over the snow, m; beyond it steps down to its own ground")] public float legM = 1.2f;
        [Tooltip("Land: ... and while the snow stands at most this far up its foot, m; beyond it steps up")] public float buryM = 0.25f;
        [Tooltip("Land: the biggest step between two pieces side by side, wall tops and floors, m (his walk steps up 0.3 at most). It goes before the two rules above: on a steep slope a foot gets longer or a wall stands deeper in the snow. 0 = off")] public float stepCapM = 0.3f;
        [Tooltip("Land: ... a piece that touches nothing keeps to it too when others of its grid stand this near, cells (so they can still be joined)")] public int stepNearN = 4;
        [Tooltip("Land: a stair's bottom stands at most this far over the lowest snow at its edges, m, so he can walk onto its first step (0.25 m; he steps 0.3). Its top may then end this much under the floor")] public float stairLegM = 0.04f;
        [Tooltip("Land: ... but on a steep slope its top ends at most this much under the wall or floor beside it, m (he steps up 0.3); its ramp goes on down to the snow")] public float stairDropM = 0.25f;
        public int FeetDeepened; // read-out (gates)
        [Header("the closed box (CLOSED-BOX-1)"), Tooltip("On: inside a closed ring of walls he and his fire always get the shelter a wall gives on flat ground, on any slope. Off: only the wind rays count, as before")] public bool closedShelters;
        [Header("no slab (WALLS-CW-2)"), Tooltip("On: the first wall starts the grid, no stone slab. Off: the stone slab first, as in the old scenes")] public bool wallStarts;
        [Tooltip("No slab: a wall this near to a standing piece, m, joins that grid's rows; farther off it starts a new grid")] public float joinM = 8f;
        bool stocked; float stonesDueT; System.Func<string> hintPrev, hintMine;
        public int StockedStones, StockedSticks, LooseStonesLaid, LooseSticksLaid; public Vector3 LooseAt;
        public readonly List<GE.Survival.Items.ItemThing> Loose = new List<GE.Survival.Items.ItemThing>();
        void Stock()
        {
            stocked = true; var pl = one.Valley.Player.transform; var me = pl.position;
            for (int i = 0; i < startStones; i++) if (inv.Inv.Add("cobble", null) >= 0) StockedStones++;
            for (int i = 0; i < startSticks; i++) if (inv.Inv.Add("stick", rig.W.MakeOf("stick", 3f, 0.9f, 0f, me, me + Vector3.right)) >= 0) StockedSticks++;
            if (gun && startAmmo) { gun.TopUp(999, 999); gun.TopUpRifle(999); }
            var right = Vector3.ProjectOnPlane(pl.right, Vector3.up).normalized; var fwd = Vector3.ProjectOnPlane(pl.forward, Vector3.up).normalized;
            LooseAt = me + right * 2.5f + fwd * 1f;
            if (!FindAnyObjectByType<GE.Survival.Items.ItemsRig>()) gameObject.AddComponent<GE.Survival.Items.ItemsRig>(); // the pad has no land items: one rig for the stones set by hand (F takes them, Q lays them)
            if (looseStones > 0) stonesDueT = Time.time + 1.5f; // after LoopCraft's first Plant (it clears the stones set by hand, then lays its stream's)
            var sp = LooseAt + right * 1.5f;
            for (int i = 0; i < looseSticks; i++)
            {
                var a = sp + new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.3f, 0.3f)); a.y = one.Valley.Ground.SurfaceHeight(a.x, a.z) + 0.06f + (i / 5) * 0.06f;
                var dir = Quaternion.Euler(0f, Random.Range(-20f, 20f), 0f) * fwd;
                var p = rig.W.MakeOf("stick", 3f, 0.9f, 0f, a - dir * 0.45f, a + dir * 0.45f); rig.W.Pieces.Add(p); rig.PlaceAt(p, a, dir); LooseSticksLaid++;
            }
            if (startAmmo) Say($"the playground pack: {StockedStones} stones, {StockedSticks} sticks, full ammo; more stones and sticks lie to your right. B: build");
            Debug.Log($"GRID start pack: {StockedStones}/{startStones} stones, {StockedSticks}/{startSticks} sticks in the pack; {LooseStonesLaid} loose stones, {LooseSticksLaid} loose sticks at {LooseAt}");
        }
        void LayStones()
        {
            var items = FindAnyObjectByType<GE.Survival.Items.ItemsRig>(); if (!items || items.Table == null) return;
            for (int i = 0; i < looseStones; i++)
            {
                var at = LooseAt + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.45f; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z) + 0.05f;
                var th = items.SetByHand("cobble", at, Random.Range(0f, 360f), 300000 + i); if (th != null) { Loose.Add(th); LooseStonesLaid++; }
            }
            Debug.Log($"GRID loose stones: {LooseStonesLaid} at {LooseAt}");
        }
        string Hint()
        {
            if (Holding != Piece.None) return $"BUILD {Name(Holding)}: B next piece   left mouse: set   right mouse: take back{(Holding == Piece.Stair ? "   R: turn" : "")}";
            var h = hintPrev?.Invoke(); return (string.IsNullOrEmpty(h) ? "" : h + "    ") + "B: build";
        }

        // ---------------- input ----------------
        void Keys()
        {
            var kb = Keyboard.current; var ms = Mouse.current; bool locked = Cursor.lockState == CursorLockMode.Locked && !inv.PackShown;
            if (GateB || (kb != null && kb.bKey.wasPressedThisFrame && locked)) { GateB = false; Cycle(); }
            if (Holding == Piece.None) { GateLeft = GateRight = GateTurn = false; return; }
            if (Holding == Piece.Stair && (GateTurn || (kb != null && kb.rKey.wasPressedThisFrame && locked))) { GateTurn = false; stairTurn = (stairTurn + 1) % 4; StairTurns++; Sfx.Play("pickup_rustle", Me, 0.2f, 1.5f); }
            if (GateLeft || (ms != null && ms.leftButton.wasPressedThisFrame && locked)) { GateLeft = false; Left(); }
            if (GateRight || (ms != null && ms.rightButton.wasPressedThisFrame && locked)) { GateRight = false; Right(); }
        }
        public void Cycle()
        {
            Holding = Holding == Piece.None ? (Slabs.Count == 0 && !wallStarts ? Piece.Slab : Piece.Wall) : Holding == Piece.Wall ? Piece.Floor : Holding == Piece.Floor ? Piece.Stair : Holding == Piece.Stair ? Piece.Box : Holding == Piece.Box && !wallStarts ? Piece.Slab : Holding == Piece.Slab && testSlab ? Piece.BigSlab : Piece.None;
            stairTurn = 0;
            Say(Holding == Piece.None ? "build mode off" : $"build: {Name(Holding)} ({Cost(Holding)})   left mouse: set   right mouse: take back{(Holding == Piece.Stair ? "   R: turn" : "")}   B: next piece");
            Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f);
        }
        public void Hold(Piece p) { Holding = p; }
        static string Name(Piece p) => p == Piece.Wall ? "WOOD WALL" : p == Piece.Floor ? "FLOOR" : p == Piece.Stair ? "STAIR" : p == Piece.Box ? "AMMO BOX" : p == Piece.Slab ? "STONE SLAB" : p == Piece.BigSlab ? "BIG SLAB (8 m, test)" : "";
        string Cost(Piece p) => p == Piece.Wall ? $"{wallSticks} sticks, you have {inv.Inv.CountOf("stick")}" : p == Piece.Floor ? $"{floorSticks} sticks, you have {inv.Inv.CountOf("stick")}" : p == Piece.Stair ? $"{stairSticks} sticks, you have {inv.Inv.CountOf("stick")}" : p == Piece.Box ? $"{boxSticks} sticks, you have {inv.Inv.CountOf("stick")}" : $"{slabStones} stones, you have {inv.Inv.CountOf("cobble")}";
        string Need(Piece p) => p == Piece.Wall || p == Piece.Box || p == Piece.Floor || p == Piece.Stair ? "stick" : "cobble";
        int NeedN(Piece p) => p == Piece.Wall ? wallSticks : p == Piece.Box ? boxSticks : p == Piece.Floor ? floorSticks : p == Piece.Stair ? stairSticks : slabStones;

        void Left()
        {
            // a box under the crosshair takes your carried ammo, whatever piece is held
            var box = AimedBox(); if (box != null) { Fill(box); return; }
            if (!aimHas || !aimOk) { Refuse(aimHas || aimWhy != "" ? aimWhy : "aim at the ground within reach"); return; }
            if (inv.Inv.CountOf(Need(Holding)) < NeedN(Holding)) { Refuse($"the {Name(Holding).ToLowerInvariant()} needs {Cost(Holding)}"); return; }
            var took = new List<object>(); for (int i = 0; i < NeedN(Holding); i++) took.Add(inv.TakeOne(Need(Holding)));
            Object made = null;
            switch (Holding)
            {
                case Piece.Slab: case Piece.BigSlab: made = SetSlab(aimAt, CamYaw(), Holding == Piece.BigSlab ? bigSlabR : slabR).Root; if (onLand && Holding == Piece.Slab) Holding = Piece.Wall; break; // WALLS-CW-2: on to the wall, the build mode stays on
                case Piece.Wall: if (aimSlab == fresh) StartGrid(); made = SetWall(aimSlab, aimK, aimLv); break;
                case Piece.Box: made = (aimFloor ? SetBox(aimSlab, aimCell, aimFloor) : SetBox(aimSlab, aimCell)).Root; break;
                case Piece.Floor: made = SetFloor(aimSlab, aimK, aimLv, aimTopY); break;
                case Piece.Stair: made = SetWall(aimSlab, aimK, aimLv, aimFace); break;
            }
            paid[made] = took;
            Placed++;
        }
        void Right()
        {
            var box = AimedBox();
            if (box != null) { Give(box.Root, Piece.Box); if (gun && box.Mags + box.Shells > 0) gun.TopUp(box.Mags, box.Shells, 999, 999); if (gun && box.Rifle > 0) gun.TopUpRifle(box.Rifle, 999); if (box.C != null && box.C.Box == box) box.C.Box = null; if (box.On) box.On.Unride(box.Root); Boxes.Remove(box); Destroy(box.Root.gameObject); Removed++; Say("the ammo box taken back (its ammo to you, what fits)"); Sfx.Play("pickup_rustle", Me, 0.5f); return; }
            var fl = AimedFloor(out float fd);
            var w = AimedWall(fd);
            if (fl != null && w == null)
            {
                if (!CanTakeFloor(fl, out var whyF)) { Refuse(whyF); return; }
                fl.S.Floors.Remove(fl); Give(fl, Piece.Floor); var fat = fl.transform.position; Destroy(fl.gameObject); Removed++;
                Reshape(fl.S, fl.K, fl.Level - 1); Support(fl.S, fat); Say($"the floor unit taken up: its sticks back ({inv.Inv.CountOf("stick")} sticks)"); Sfx.Play("log_drop_snow", fat, 0.4f, 1.2f); Sfx.Play("pickup_rustle", Me, 0.35f, 1.1f); return;
            }
            if (w != null)
            {
                if (w.Blocking && !CanTake(w, out var why)) { Refuse(why); return; }
                foreach (var s in Slabs) s.Walls.Remove(w); if (w.Stage < 3) Give(w, w.Stair ? Piece.Stair : Piece.Wall); Destroy(w.gameObject); Removed++;
                ReshapeAround(w.S, w.K, w.Level); WindDrop(w); Support(w.S, w.transform.position);
                Say(w.Stage < 3 ? $"the {(w.Stair ? "stair" : "wall piece")} taken down: its sticks back ({inv.Inv.CountOf("stick")} sticks)" : "the broken piece cleared"); Sfx.Play("log_drop_snow", w.Mid, 0.5f); Sfx.Play("pickup_rustle", Me, 0.35f, 1.1f); return;
            }
            var sl = AimedSlab();
            if (sl != null)
            {
                bool used = sl.Walls.Count > 0 || sl.Floors.Count > 0; foreach (var b in Boxes) if (b.S == sl) used = true;
                if (used) { Refuse("take its walls and boxes back first"); return; }
                Give(sl.Root, sl.R > slabR + 0.01f ? Piece.BigSlab : Piece.Slab); Slabs.Remove(sl); Destroy(sl.Root.gameObject); Removed++; Say("the slab taken up"); Sfx.Play("stone_clack", Me, 0.5f); return;
            }
            Refuse("nothing of the grid under the crosshair");
        }
        // what a piece cost goes back into the pack: the very things taken for it (a piece set by the gate: new ones)
        readonly Dictionary<Object, List<object>> paid = new Dictionary<Object, List<object>>();
        void Give(Object piece, Piece p)
        {
            if (piece && paid.TryGetValue(piece, out var l)) { foreach (var o in l) inv.Inv.Add(Need(p), o); paid.Remove(piece); return; }
            for (int i = 0; i < NeedN(p); i++) inv.Inv.Add(Need(p), Need(p) == "stick" ? (object)rig.W.MakeOf("stick", 3f, 0.9f, 0f, Me, Me + Vector3.right) : null);
        }
        void Refuse(string why) { Refused++; Say(why); Sfx.Play("cant_thud", Me, 0.35f); }
        void Say(string s) { LastLine = s; rig.Say(s, 3f); }
        Vector3 Me => one.Valley.Player.transform.position;
        float CamYaw() { var f = one.Valley.Camera ? one.Valley.Camera.AimRay.direction : one.Valley.Player.transform.forward; return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }
        float G(float x, float z) => one.Dig && one.Dig.Fine != null ? one.Dig.Fine.SurfaceHeight(x, z) : one.Valley.Ground.SurfaceHeight(x, z);

        // ---------------- the grid ----------------
        public Slab SetSlab(Vector3 at, float yaw, float r)
        {
            var s = new Slab { At = at, Yaw = yaw, R = r, Root = new GameObject($"stone slab r{r:0} (GRID-1)").transform }; s.Root.SetParent(root, false);
            FindDrifts(s); s.At.y = Land(s, at.x, at.z); s.Root.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            var st = Part(s.Root, PrimitiveType.Cube, new Vector3(0f, -0.02f, 0f), new Vector3(0.8f, 0.09f, 0.8f), stoneMat); st.name = "the slab";
            int n = Mathf.CeilToInt(r / cellM);
            for (int i = -n; i <= n; i++) for (int j = -n; j <= n; j++) if (new Vector2(i, j).magnitude * cellM <= r) s.Cells[new Vector2Int(i, j)] = new Cell { K = new Vector2Int(i, j) };
            s.View = MakeView();
            Slabs.Add(s); Read(s);
            Say($"the slab is set: a grid of {s.Cells.Count} cells ({s.ValidN} flat), radius {r:0} m"); Sfx.Play("stone_drop_snow", s.At, 0.8f); Sfx.Play("stone_clack", s.At, 0.5f, 0.8f);
            return s;
        }
        // ---------------- no slab: the first wall starts the grid (WALLS-CW-2) ----------------
        Slab fresh; Slab looseS; Vector2Int looseK; int looseF = -1; Cell looseC;
        bool Bare(Slab s) { if (!s.Free || s.Walls.Count > 0 || s.Floors.Count > 0) return false; foreach (var b in Boxes) if (b.S == s) return false; return true; }
        // the grid the next wall would start: its middle cell only, read where he aims
        Slab FreshAt(Vector3 at)
        {
            fresh = new Slab { At = at, Yaw = CamYaw(), R = slabR, Free = true }; FindDrifts(fresh); fresh.At.y = Land(fresh, at.x, at.z);
            var c = new Cell(); fresh.Cells[c.K] = c; ReadCell(fresh, c); return fresh;
        }
        public Slab StartGrid(Vector3 at, float yaw) { FreshAt(at); fresh.Yaw = yaw; ReadCell(fresh, fresh.Cells[Vector2Int.zero]); var s = fresh; StartGrid(); return s; } // gates
        void StartGrid()
        {
            for (int i = Slabs.Count - 1; i >= 0; i--) if (Bare(Slabs[i])) { if (Slabs[i].View) Destroy(Slabs[i].View.gameObject); if (Slabs[i].Root) Destroy(Slabs[i].Root.gameObject); Slabs.RemoveAt(i); }
            var s = fresh; fresh = null; s.Root = new GameObject("grid begun by a wall (WALLS-CW-2)").transform; s.Root.SetParent(root, false); s.Root.SetPositionAndRotation(s.At, Quaternion.Euler(0f, s.Yaw, 0f));
            s.View = MakeView(); Slabs.Add(s); Grow(s, Vector2Int.zero);
        }
        // the cells within slabR of a wall belong to the grid
        void Grow(Slab s, Vector2Int k)
        {
            s.R = Mathf.Max(s.R, ((Vector2)k).magnitude * cellM + slabR); FindDrifts(s); int n = Mathf.CeilToInt(slabR / cellM);
            for (int i = -n; i <= n; i++) for (int j = -n; j <= n; j++)
            { var q = k + new Vector2Int(i, j); if (new Vector2(i, j).magnitude * cellM > slabR || s.Cells.ContainsKey(q)) continue; var c = new Cell { K = q }; s.Cells[q] = c; ReadCell(s, c); if (WallGround(c)) s.ValidN++; }
        }
        // a cell of the grid; with no slab also one it does not hold yet (read as he aims at it)
        bool CellAt(Slab s, Vector2Int k, out Cell c)
        {
            if (s.Cells.TryGetValue(k, out c)) return true; if (!s.Free || !wallStarts) return false;
            if (looseS != s || looseK != k || looseF != Time.frameCount) { looseS = s; looseK = k; looseF = Time.frameCount; looseC = new Cell { K = k }; ReadCell(s, looseC); }
            c = looseC; return true;
        }
        // the grid a point belongs to with no slab: one that holds its cell, else the nearest with a standing piece within joinM
        Slab FreeGridAt(Vector3 at)
        {
            Slab best = null; float bd = joinM;
            foreach (var s in Slabs)
            {
                if (!s.Free || Bare(s)) continue; var l = ToLocal(s, at); if (s.Cells.ContainsKey(new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y)))) return s;
                if (wallStarts && Holding == Piece.Wall) foreach (var w in s.Walls) if (w && w.Blocking) { float d = Vector3.Distance(Flat(w.transform.position), Flat(at)); if (d < bd) { bd = d; best = s; } }
            }
            return best;
        }
        // two grids that grew into each other: no piece inside a piece of the other
        bool OtherGridIn(Slab s, Vector2Int k, int lv)
        {
            var m = PieceBase(s, k, lv);
            foreach (var o in Slabs) if (o != s && (o.Free || s.Free)) foreach (var w in o.Walls) if (w && w.Blocking && Mathf.Abs(w.transform.position.y - m.y) < GridWall.LevelH * 0.9f && Vector3.Distance(Flat(w.transform.position), Flat(m)) < cellM * 0.9f) return true;
            return false;
        }
        MeshFilter MakeView() { var v = new GameObject("valid cells").AddComponent<MeshFilter>(); v.transform.SetParent(root, false); v.gameObject.AddComponent<MeshRenderer>().sharedMaterial = cellMat; v.mesh = new Mesh { name = "grid cells" }; return v; }
        // ---------------- on real land (WALLS-CW-1) ----------------
        // where a wall or a stair may stand: flat ground, or on land any cell that is not too steep (its feet take the slope up)
        public bool WallGround(Cell c) => c.Valid || (onLand && c.Spread < landSpreadM);
        // solid snow drifts laid as models (the crash site's) are ground he walks on, but the ground's own heights do not know them
        static bool IsDrift(Collider c) => c && (c.name.StartsWith("COL_") || c.name.StartsWith("BERM_"));
        static readonly Collider[] over = new Collider[64];
        void FindDrifts(Slab s)
        {
            s.Drifts.Clear(); if (!onLand) return;
            foreach (var c in Physics.OverlapBox(s.At, new Vector3(s.R + 1f + (s.Free ? joinM : 0f), s.Free ? 6f + s.R : 6f, s.R + 1f + (s.Free ? joinM : 0f)), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) if (IsDrift(c)) s.Drifts.Add(c);
        }
        float Land(Slab s, float x, float z)
        {
            float h = G(x, z); if (s == null) return h;
            foreach (var c in s.Drifts) if (c && x > c.bounds.min.x && x < c.bounds.max.x && z > c.bounds.min.z && z < c.bounds.max.z && c.Raycast(new Ray(new Vector3(x, h + 5f, z), Vector3.down), out var hit, 5f)) h = Mathf.Max(h, hit.point.y);
            return h;
        }
        float FirmG(float x, float z) => one.Dig && one.Dig.Fine != null ? one.Dig.Fine.GroundHeight(x, z) : one.Valley.Ground.GroundHeight(x, z);
        bool Near(Slab s) => !onLand || (one.Valley.Ground.Contains(s.At.x - s.R - 1f, s.At.z - s.R - 1f) && one.Valley.Ground.Contains(s.At.x + s.R + 1f, s.At.z + s.R + 1f));
        // the lowest firm ground under a cell: a piece's feet go down to it, so no gap opens when the snow is dug, trodden or melted
        float FirmLow(Slab s, Vector2Int k)
        {
            float lo = float.MaxValue;
            foreach (var o in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero }) { var p = CellWorld(s, k + o); lo = Mathf.Min(lo, FirmG(p.x, p.z)); }
            return lo;
        }
        float EdgeLow(Slab s, Vector2Int k) { float lo = float.MaxValue; foreach (var d in GridWall.D4) { var p = CellWorld(s, k + (Vector2)d * 0.5f); lo = Mathf.Min(lo, Land(s, p.x, p.z)); } return lo; }
        void SetFeet(GridWall w)
        {
            if (!onLand || w.Level != 0) return; var p = w.transform.position; float d = p.y - (FirmLow(w.S, w.K) - 0.05f); float snow = p.y - Land(w.S, p.x, p.z);
            if (d > w.FootM + 0.03f || Mathf.Abs(snow - w.LegM) > 0.05f) { if (w.FootM > 0f && d > w.FootM + 0.03f) FeetDeepened++; w.Feet(Mathf.Max(d, w.FootM), Mathf.Max(0f, snow)); }
        }
        // a rock, a tree or a wreck in the middle of a cell (its edge may touch: a wall closes up against a rock)
        bool SolidIn(Slab s, Vector2Int k, int lv, bool stair, out string what)
        {
            what = ""; if (!onLand) return false; var at = PieceBase(s, k, lv, stair);
            int n = Physics.OverlapBoxNonAlloc(at + Vector3.up * 0.6f, new Vector3(0.2f, 0.3f, 0.2f), over, Quaternion.Euler(0f, s.Yaw, 0f), ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (Solid(over[i])) { what = "a rock, a tree or a wreck stands there"; return true; }
            return false;
        }
        bool Solid(Collider c)
        {
            if (!c || IsDrift(c) || c is CharacterController || c.transform.IsChildOf(root) || c.transform.IsChildOf(one.Valley.Player.transform)) return false;
            if (c.GetComponentInParent<IBreakCell>() != null) return false;
            var rb = c.attachedRigidbody; if (rb) { var th = rb.isKinematic ? rb.GetComponent<GE.Survival.Items.ItemThing>() : null; return th && th.MassKg > 40f; } // a big rock keeps a sleeping body; what lies loose, is held or walks is not the land
            if (c is MeshCollider && (c.GetComponentInParent<GroundChunks>() || c.GetComponentInParent<GE.Survival.Dig2.FineMesh>())) return false; // the ground itself
            return true;
        }
        public Vector3 CellWorld(Slab s, Vector2 local) => s.At + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(local.x * cellM, 0f, local.y * cellM);
        Vector2 ToLocal(Slab s, Vector3 w) { var d = Quaternion.Euler(0f, -s.Yaw, 0f) * (w - s.At); return new Vector2(d.x / cellM, d.z / cellM); }
        public void Read(Slab s)
        {
            if (!s.Free && !Near(s)) return; // WALLS-CW-1: the ground is not here while he is far off: the last reading stands
            FindDrifts(s); int valid = 0;
            foreach (var c in s.Cells.Values) { if (!s.Free || Here(CellWorld(s, c.K))) ReadCell(s, c); if (WallGround(c)) valid++; } // a grid with no slab may be long: cell by cell
            s.ValidN = valid;
            if (onLand) foreach (var w in s.Walls) if (w && w.Blocking && (!s.Free || Here(w.transform.position))) SetFeet(w);
        }
        bool Here(Vector3 p) => one.Valley.Ground.Contains(p.x - 1f, p.z - 1f) && one.Valley.Ground.Contains(p.x + 1f, p.z + 1f);
        void ReadCell(Slab s, Cell c)
        {
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var o in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero })
            { var p = CellWorld(s, c.K + o * 0.96f); float h = Land(s, p.x, p.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
            c.Spread = hi - lo; c.Valid = c.Spread < flatSpreadM; var m = CellWorld(s, c.K); c.At = new Vector3(m.x, Land(s, m.x, m.z), m.z);
        }
        // ---------------- the wall pieces (GRID-2) ----------------
        public GridWall PieceAt(Slab s, Vector2Int k, int lv, bool standingOnly = true)
        {
            if (s == null || lv < 0) return null;
            foreach (var w in s.Walls) if (w && w.K == k && w.Level == lv && (!standingOnly || w.Blocking)) return w;
            return null;
        }
        // the foot of a level in a cell: the column's ground piece sets it (so a stack is straight), else the cell's ground
        public float BaseY(Slab s, Vector2Int k, int lv, bool stair = false)
        {
            var g0 = PieceAt(s, k, 0, false); if (g0) return g0.transform.position.y + lv * GridWall.LevelH;
            float gy; if (CellAt(s, k, out var c)) gy = c.At.y; else { var m = CellWorld(s, k); gy = G(m.x, m.z); }
            if (onLand)
            {   // level tops: the height of the standing column beside it, while its bottom stays near the snow (the nearest one, if they differ)
                float best = float.MaxValue, by = 0f, over1 = float.MaxValue;
                foreach (var d in GridWall.D4) { var q = PieceAt(s, k + d, 0); if (!q || (q.Stair && !stair)) continue; float y = q.transform.position.y, off = y - gy; if (stair && stepCapM > 0f && off > legM && off < over1) over1 = off; if (off > legM || off < -buryM || Mathf.Abs(off) >= best) continue; best = Mathf.Abs(off); by = y; }
                if (stair && best == float.MaxValue && over1 < float.MaxValue) { best = over1; by = gy + over1; } // WALLS-STEP-1: the cap keeps a wall higher than legM: its stair still reaches it
                if (stair) { float y = Mathf.Min(best < float.MaxValue ? by : gy - 0.03f, EdgeLow(s, k) + stairLegM); if (best < float.MaxValue) y = Mathf.Max(y, by - stairDropM); return y + lv * GridWall.LevelH; }
                return Capped(s, k, best < float.MaxValue ? by : gy - 0.03f) + lv * GridWall.LevelH;
            }
            return gy - 0.03f + lv * GridWall.LevelH;
        }
        // WALLS-STEP-1 (Lead 12-24, "he must be able to walk across his own floor holding W only"): the foot height nearest to `want` that
        // leaves no step over stepCapM. It looks at every standing wall and floor joined to the cell, not only the ones beside it: y may
        // differ by the cap for each cell between them. So a ring built round and closed again closes within the cap too
        readonly Dictionary<Vector2Int, float> capY = new Dictionary<Vector2Int, float>(); readonly HashSet<Vector2Int> capSeen = new HashSet<Vector2Int>(); readonly Queue<Vector2Int> capOpen = new Queue<Vector2Int>();
        float Capped(Slab s, Vector2Int k, float want)
        {
            if (!onLand || stepCapM <= 0f || s == null) return want;
            capY.Clear(); capSeen.Clear(); capOpen.Clear();
            foreach (var w in s.Walls) if (w && w.Blocking && w.Level == 0 && !w.Stair) capY[w.K] = w.transform.position.y;
            foreach (var f in s.Floors) if (f && f.Standing && !capY.ContainsKey(f.K)) capY[f.K] = f.TopY - f.Level * GridWall.LevelH;
            if (capY.TryGetValue(k, out float own)) return own;
            capOpen.Enqueue(k); while (capOpen.Count > 0) { var c = capOpen.Dequeue(); foreach (var d in GridWall.D4) { var n = c + d; if (capY.ContainsKey(n) && capSeen.Add(n)) capOpen.Enqueue(n); } }
            float lo = float.MinValue, hi = float.MaxValue;
            foreach (var kv in capY)
            {
                int n = Mathf.Abs(kv.Key.x - k.x) + Mathf.Abs(kv.Key.y - k.y); if (n > stepNearN && !capSeen.Contains(kv.Key)) continue;
                lo = Mathf.Max(lo, kv.Value - stepCapM * n); hi = Mathf.Min(hi, kv.Value + stepCapM * n);
            }
            return lo > hi ? (lo + hi) * 0.5f : Mathf.Clamp(want, lo, hi);
        }
        /// <summary>The height a floor unit gets: on the wall under it, else the height it was aimed from, kept within the step cap</summary>
        public float FloorTop(Slab s, Vector2Int k, int lv, float from) => PieceAt(s, k, lv - 1) ? BaseY(s, k, lv) : Capped(s, k, from - lv * GridWall.LevelH) + lv * GridWall.LevelH;
        // floors side by side carry each other over a step of the cap, no more
        bool Joined(float a, float b) => Mathf.Abs(a - b) < (onLand ? Mathf.Max(0.3f, stepCapM + 0.01f) : 0.3f);
        public Vector3 PieceBase(Slab s, Vector2Int k, int lv, bool stair = false) { var m = CellWorld(s, k); m.y = BaseY(s, k, lv, stair); return m; }
        bool[] Nb(Slab s, Vector2Int k, int lv, GridWall without = null)
        {
            var nb = new bool[4];
            for (int i = 0; i < 4; i++) { var q = PieceAt(s, k + GridWall.D4[i], lv); nb[i] = q != null && q != without && !q.Stair; } // STAIR-1: walls do not join a stair
            return nb;
        }
        bool Above(Slab s, Vector2Int k, int lv) => PieceAt(s, k, lv + 1) != null || FloorAt(s, k, lv + 1) != null; // FLOOR-1: a floor on it: full-height arms (flush with the pole)
        void Reshape(Slab s, Vector2Int k, int lv) { var w = PieceAt(s, k, lv); if (w) w.Shape(Nb(s, k, lv), Above(s, k, lv)); }
        public void ReshapeAround(Slab s, Vector2Int k, int lv)
        {
            if (s == null) return;
            Reshape(s, k, lv); Reshape(s, k, lv - 1); foreach (var d in GridWall.D4) Reshape(s, k + d, lv);
        }
        public bool PieceOk(Slab s, Vector2Int k, int lv, out string why)
        {
            why = "";
            if (!CellAt(s, k, out var c)) { why = s.Free ? "outside the grid: set a wall nearer first" : "outside the slab's grid"; return false; }
            var any = PieceAt(s, k, lv, false);
            if (any && !any.Blocking) { why = "a broken piece lies there: clear it first (right mouse)"; return false; }
            if (any) { why = "a piece stands there: aim at its top to stack, or at its side to set one beside it"; return false; }
            if (FloorAt(s, k, lv) != null) { why = "a floor is there"; return false; }
            if (lv == 0)
            {
                if (!WallGround(c)) { why = onLand ? $"too steep here ({c.Spread:0.0} m over one cell; {landSpreadM:0.0} at most): level it with the dig" : $"not flat here (a spread of {c.Spread:0.00} m; under {flatSpreadM:0.00}): level it with the dig"; return false; }
                if (c.Box != null) { why = "a box is there"; return false; }
                if (!s.Free && k == Vector2Int.zero) { why = "the slab itself: the next cell"; return false; }
            }
            else
            {
                var below = PieceAt(s, k, lv - 1); if (below && below.Stair) { why = "nothing goes on a stair"; return false; }
                bool held = below != null; foreach (var d in GridWall.D4) if (PieceAt(s, k + d, lv) != null) held = true;
                if (!held) { why = "nothing holds it up: set it on a piece, or beside one on the same level"; return false; }
            }
            if (SolidIn(s, k, lv, Holding == Piece.Stair, out why)) return false;
            if (OtherGridIn(s, k, lv)) { why = "another grid's wall stands there"; return false; }
            // not on him: his body in the cell at this level
            var lp = ToLocal(s, Me); float r = 0.35f / cellM, y0 = BaseY(s, k, lv, Holding == Piece.Stair), py = Me.y;
            if (Mathf.Abs(lp.x - k.x) < 0.5f + r && Mathf.Abs(lp.y - k.y) < 0.5f + r && py < y0 + GridWall.LevelH && py + 1.8f > y0) { why = "you stand there"; return false; }
            return true;
        }
        // taking w back: every other standing piece must still hang together down to the ground (a piece on the ground, a piece
        // below, a piece beside on its level, all the way down); else refused with the piece that would be left in the air
        public bool CanTake(GridWall w, out string why)
        {
            why = ""; var s = w.S; if (s == null) return true;
            if (FloorAt(s, w.K, w.Level + 1) != null) { why = "a floor rests on it: take the floor up first"; LastRefusedAt = w; return false; }
            if (w.Stair) { var fl = FloorAt(s, w.K + GridWall.D4[w.Face], w.Level + 1); if (fl && fl.Dist == 0 && !PieceAt(s, fl.K, fl.Level - 1)) { why = "a floor rests on its top step: take the floor up first"; LastRefusedAt = w; return false; } }
            var before = Held(s, null); var after = Held(s, w);
            GridWall loose = null; float ld = float.MaxValue;
            foreach (var kv in before) if (kv.Value != w && !after.ContainsKey(kv.Key)) { float d = (kv.Value.transform.position - w.transform.position).sqrMagnitude; if (d < ld) { ld = d; loose = kv.Value; } }
            if (loose == null) return true;
            var off = loose.K - w.K; int up = loose.Level - w.Level;
            string where = up > 0 && off == Vector2Int.zero ? "the piece above it" : up == 0 && Mathf.Abs(off.x) + Mathf.Abs(off.y) == 1 ? "the piece beside it" : $"a piece {(loose.Level + 1)} high nearby";
            why = $"can't take it down: {where} would be left hanging in the air (no ground, nothing below, nothing beside): take that one down first";
            LastRefusedAt = loose; return false;
        }
        public GridWall LastRefusedAt { get; private set; }
        // the standing pieces that hang together down to the ground (without one taken out); a swarm break can leave some in the air
        Dictionary<Vector3Int, GridWall> Held(Slab s, GridWall without)
        {
            var at = new Dictionary<Vector3Int, GridWall>();
            foreach (var q in s.Walls) if (q && q != without && q.Blocking) at[new Vector3Int(q.K.x, q.Level, q.K.y)] = q;
            var held = new Dictionary<Vector3Int, GridWall>(); var open = new Queue<Vector3Int>();
            foreach (var kv in at) if (kv.Key.y == 0) { held[kv.Key] = kv.Value; open.Enqueue(kv.Key); }
            while (open.Count > 0) { var c = open.Dequeue(); foreach (var d in Steps6) { var n = c + d; if (at.TryGetValue(n, out var q) && !held.ContainsKey(n)) { held[n] = q; open.Enqueue(n); } } }
            return held;
        }
        static readonly Vector3Int[] Steps6 = { Vector3Int.up, Vector3Int.down, Vector3Int.right, Vector3Int.left, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };
        public int Hanging(Slab s) { int n = 0; var h = Held(s, null); foreach (var q in s.Walls) if (q && q.Blocking && !h.ContainsValue(q)) n++; return n; }
        public GridWall SetWall(Slab s, Vector2Int k, int lv, int stairFace = -1)
        {
            var at = PieceBase(s, k, lv, stairFace >= 0);
            var w = GridWall.Make(s.Root, at, s.Yaw, WallPanelMat ? WallPanelMat : woodMat, darkMat, (wl, st) => { WallStages++; if (st >= 3) { Say(Time.time - creakSaidT < 2.5f ? creakLine + "  (a wall piece is broken)" : "a wall piece is broken: a gap"); ReshapeAround(wl.S, wl.K, wl.Level); WindDrop(wl); Support(wl.S, wl.transform.position); sag.Add(wl.S); } }, WallPostMat);
            w.S = s; w.K = k; w.Level = lv; w.MaxHp = wallHp; w.Damage(0f); s.Walls.Add(w);
            if (stairFace >= 0) { w.BeStair(stairFace, stairStepM, woodMat, floorMat); StairsLaid++; }
            if (s.Free) Grow(s, k);
            SetFeet(w); ReshapeAround(s, k, lv); WindIn(w); Support(s, w.transform.position);
            Sfx.Play("log_drop_snow", w.Mid, 0.6f); Sfx.Play("wood_crack", w.Mid, 0.15f, 1.4f);
            Say(w.Stair ? $"a stair set{(lv > 0 ? $" (level {lv + 1})" : "")}: {w.Steps} steps of {1f / w.Steps:0.00} m, up toward {(new[] { "+x", "-x", "+z", "-z" })[w.Face]} ({inv.Inv.CountOf("stick")} sticks left)" : $"a wood wall piece set{(lv > 0 ? $" (level {lv + 1})" : "")}: {w.ShapeName} ({inv.Inv.CountOf("stick")} sticks left)");
            return w;
        }
        // the swarm's question (BreakCells.PiecesHigh): standing pieces rising unbroken from the ground in the cell at this point
        public int PiecesHigh(Vector3 world, out IBreakCell top)
        {
            top = null;
            foreach (var s in Slabs)
            {
                var l = ToLocal(s, world); var k = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y)); if (!s.Cells.ContainsKey(k)) continue;
                int n = 0; GridWall t = null, q; while ((q = PieceAt(s, k, n)) != null) { t = q; n++; }
                if (n > 0) { top = t; return n; }
            }
            return 0;
        }
        void OnEnable() => BreakCells.RegisterStack(this);
        // the wind: every standing box of a piece blocks it (share 1); a piece's shape changes which boxes are on
        readonly HashSet<Collider> windMine = new HashSet<Collider>();
        void WindIn(GridWall w) { var sn = one.Snow; if (!sn) return; foreach (var c in w.Colliders) { windMine.Add(c); if (!sn.ExtraWalls.Contains(c)) sn.ExtraWalls.Add(c); sn.ExtraShare[c] = 1f; } }
        void WindDrop(GridWall w) { var sn = one.Snow; if (!sn) return; foreach (var c in w.Colliders) { sn.ExtraWalls.Remove(c); sn.ExtraShare.Remove(c); windMine.Remove(c); } }
        void WindTick()
        {
            var sn = one.Snow; if (!sn) return;
            foreach (var s in Slabs) foreach (var w in s.Walls)
                {
                    if (!w) continue;
                    foreach (var c in w.Colliders)
                    {
                        bool on = w.Blocking && c.enabled, inList = sn.ExtraWalls.Contains(c);
                        if (on && !inList) { sn.ExtraWalls.Add(c); sn.ExtraShare[c] = 1f; windMine.Add(c); }
                        else if (!on && inList) { sn.ExtraWalls.Remove(c); sn.ExtraShare.Remove(c); }
                    }
                }
            sn.ExtraWalls.RemoveAll(c => c == null); windMine.RemoveWhere(c => c == null);
        }
        // ---------------- the closed box (CLOSED-BOX-1) ----------------
        // CLOSED: from a cell you cannot get out to the open past the standing ground walls, going side to side or corner to corner, so
        // every wall of the ring touches the next one. One missing or broken wall, a corner too, opens it; a stair is no wall. Any size,
        // one wall high is enough, no roof asked. INSIDE: on the ground in such a cell, up to the wall's face; on a wall or a floor: no.
        const float ClosedGroundM = 0.5f; // he counts as on the ground up to this far over it
        GE.Survival.Snow.SnowRig closedSnow; System.Func<Vector3, bool> closedFn; GridWoodSnow closedWood; System.Func<Vector2, float> closedWoodFn;
        void ClosedHook(bool on)
        {
            var sn = on ? one.Snow : null; var ws = on ? rig.W.Snow as GridWoodSnow : null;
            if (closedFn == null) { closedFn = InClosedBox; closedWoodFn = xz => { var p = new Vector3(xz.x, 0f, xz.y); if (!closedSnow || !ClosedCellAt(p, out var s) || !Here(p)) return 0f; p.y = Land(s, p.x, p.z); return closedSnow.FireShelterAt(p); }; }
            if (closedSnow != sn) { if (closedSnow && closedSnow.ClosedIn == closedFn) closedSnow.ClosedIn = null; closedSnow = sn; if (sn) sn.ClosedIn = closedFn; }
            if (closedWood != ws) { if (closedWood != null && closedWood.ClosedShelter == closedWoodFn) closedWood.ClosedShelter = null; closedWood = ws; if (ws != null) ws.ClosedShelter = closedWoodFn; }
        }
        public bool InClosedBox(Vector3 at) => ClosedCellAt(at, out var s) && Here(at) && at.y <= Land(s, at.x, at.z) + ClosedGroundM;
        bool ClosedCellAt(Vector3 at, out Slab box)
        {
            foreach (var s in Slabs)
            {
                var c = ClosedCells(s); if (c.Count == 0) continue;
                var l = ToLocal(s, at); var k = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y)); box = s; if (c.Contains(k)) return true;
                if (!s.ClosedWalls.Contains(k)) continue;
                // in a wall's own cell: beside its planks it is the cell on that side he stands in
                float half = GridWall.Arm * 0.5f / cellM; var o = l - k; int sx = o.x > half ? 1 : o.x < -half ? -1 : 0, sy = o.y > half ? 1 : o.y < -half ? -1 : 0;
                if ((sx != 0 && c.Contains(k + new Vector2Int(sx, 0))) || (sy != 0 && c.Contains(k + new Vector2Int(0, sy))) || (sx != 0 && sy != 0 && c.Contains(k + new Vector2Int(sx, sy)))) return true;
            }
            box = null; return false;
        }
        // the cells of a grid the open cannot reach; worked out again only when a ground wall came, went or broke (looked at once a frame)
        HashSet<Vector2Int> ClosedCells(Slab s)
        {
            if (s.ClosedFrame == Time.frameCount) return s.ClosedIn; s.ClosedFrame = Time.frameCount;
            int n = 0, same = 0; foreach (var w in s.Walls) if (w && w.Blocking && w.Level == 0 && !w.Stair) { n++; if (s.ClosedWalls.Contains(w.K)) same++; }
            if (n == same && n == s.ClosedWalls.Count) return s.ClosedIn;
            s.ClosedWalls.Clear(); s.ClosedIn.Clear(); var lo = new Vector2Int(int.MaxValue, int.MaxValue); var hi = new Vector2Int(int.MinValue, int.MinValue);
            foreach (var w in s.Walls) if (w && w.Blocking && w.Level == 0 && !w.Stair) { s.ClosedWalls.Add(w.K); lo = Vector2Int.Min(lo, w.K); hi = Vector2Int.Max(hi, w.K); }
            if (n < 4) return s.ClosedIn; lo -= Vector2Int.one; hi += Vector2Int.one;
            var open = new HashSet<Vector2Int> { lo }; var todo = new Stack<Vector2Int>(); todo.Push(lo);
            while (todo.Count > 0)
            {
                var k = todo.Pop();
                for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++)
                    { var q = k + new Vector2Int(x, y); if (q.x < lo.x || q.y < lo.y || q.x > hi.x || q.y > hi.y || s.ClosedWalls.Contains(q) || !open.Add(q)) continue; todo.Push(q); }
            }
            for (int x = lo.x; x <= hi.x; x++) for (int y = lo.y; y <= hi.y; y++) { var q = new Vector2Int(x, y); if (!open.Contains(q) && !s.ClosedWalls.Contains(q)) s.ClosedIn.Add(q); }
            return s.ClosedIn;
        }
        public AmmoBox SetBox(Slab s, Cell c, GridFloor on = null)
        {
            var b = new AmmoBox { S = s, C = c, Root = new GameObject("ammo box (GRID-1)").transform }; b.Root.SetParent(s.Root, false);
            var bAt = on ? new Vector3(on.transform.position.x, on.TopY, on.transform.position.z) : c.At;
            b.Root.SetPositionAndRotation(bAt, Quaternion.Euler(0f, s.Yaw, 0f));
            Part(b.Root, PrimitiveType.Cube, new Vector3(0f, 0.22f, 0f), new Vector3(0.7f, 0.44f, 0.45f), crateMat).name = "crate";
            var col = b.Root.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 0.22f, 0f); col.size = new Vector3(0.7f, 0.44f, 0.45f);
            for (int i = 0; i < 12; i++) { var m = Part(b.Root, PrimitiveType.Cube, new Vector3(-0.27f + (i % 6) * 0.11f, 0.5f + (i / 6) * 0.13f, -0.1f + (i / 6) * 0.08f), new Vector3(0.07f, 0.12f, 0.04f), magMat); m.SetActive(false); b.Shown.Add(m); }
            if (on) { b.On = on; on.Ride(b.Root); } else c.Box = b;
            Boxes.Add(b);
            // BOX-1: it comes full, of the gun in hand's kind
            var kind = gun ? gun.FrameNow : GunFrame.Rifle; int full = Mathf.Max(0, boxFullMags);
            if (kind == GunFrame.Pistol) b.Mags = full; else if (kind == GunFrame.Launcher) b.Shells = full; else b.Rifle = full;
            Say($"the ammo box is set: {full} {(kind == GunFrame.Pistol ? "magazines" : kind == GunFrame.Launcher ? "shells" : "rifle magazines")} in it. Stand by it to refill your spares"); Sfx.Play("log_drop_snow", bAt, 0.5f, 1.2f);
            return b;
        }

        // ---------------- the floor (FLOOR-1) ----------------
        public GridFloor FloorAt(Slab s, Vector2Int k, int lv) { if (s == null) return null; foreach (var f in s.Floors) if (f && f.Standing && f.K == k && f.Level == lv) return f; return null; }
        public GridFloor SetFloor(Slab s, Vector2Int k, int lv, float topY)
        {
            var f = GridFloor.Make(s.Root, CellWorld(s, k), topY, s.Yaw, cellM, floorMat); f.S = s; f.K = k; f.Level = lv; s.Floors.Add(f); FloorsLaid++;
            Reshape(s, k, lv - 1); Support(s, f.transform.position);
            float up = topY - (s.Cells.TryGetValue(k, out var c) ? c.At.y : G(f.transform.position.x, f.transform.position.z));
            Sfx.Play("log_drop_snow", f.transform.position, 0.55f, 1.3f); Sfx.Play("wood_crack", f.transform.position, 0.12f, 1.6f);
            Say($"a floor unit set, {up:0.0} m up: {(f.Dist == 0 ? "on a wall top" : $"{f.Dist} from a wall top ({floorReachN} at most)")} ({inv.Inv.CountOf("stick")} sticks left)");
            return f;
        }
        // the floor steps from a capped unit a new unit at k would have (0: on a held wall top), -1: none in reach
        public int FloorDistIf(Slab s, Vector2Int k, int lv, float top)
        {
            var held0 = Held(s, null); var w = PieceAt(s, k, lv - 1); if (w && !w.Stair && held0.ContainsValue(w)) return 0;
            if (StairCap(s, k, lv, held0) != null) return 0; // STAIR-1: beside a held stair's high side, at its top
            int best = -1;
            foreach (var d in GridWall.D4) { var f = FloorAt(s, k + d, lv); if (f && f.Dist >= 0 && f.FallAt < 0f && Joined(f.TopY, top) && f.Dist + 1 <= floorReachN && (best < 0 || f.Dist + 1 < best)) best = f.Dist + 1; }
            return best;
        }
        public bool FloorOk(Slab s, Vector2Int k, int lv, float top, out string why)
        {
            why = "";
            if (lv < 1) { why = "a floor goes on a wall top"; return false; }
            if (!s.Cells.ContainsKey(k)) { why = "outside the slab's grid"; return false; }
            if (FloorAt(s, k, lv) != null) { why = "a floor is there"; return false; }
            var any = PieceAt(s, k, lv, false); if (any) { why = any.Blocking ? "a wall piece stands there" : "a broken piece lies there: clear it first (right mouse)"; return false; }
            var under = PieceAt(s, k, lv - 1); if (under && under.Stair) { why = "a stair is under it: set the floor past its top step"; return false; }
            if (FloorDistIf(s, k, lv, top) < 0) { why = $"nothing holds it: a floor reaches {floorReachN} units from a wall top"; return false; }
            var lp = ToLocal(s, Me); float r = 0.35f / cellM, py = Me.y;
            if (Mathf.Abs(lp.x - k.x) < 0.5f + r && Mathf.Abs(lp.y - k.y) < 0.5f + r && py < top - 0.05f && py + 1.8f > top - GridFloor.Thick) { why = "you stand there"; return false; }
            return true;
        }
        // taking a unit up: a box on it first; and no other unit may lose its hold by it
        public bool CanTakeFloor(GridFloor f, out string why)
        {
            why = "";
            foreach (var b in Boxes) if (b.On == f) { why = "an ammo box stands on it: take the box first"; return false; }
            var s = f.S; var before = FloorHold(s, null); var after = FloorHold(s, f);
            foreach (var kv in before) if (kv.Key != f && kv.Value >= 0 && (!after.TryGetValue(kv.Key, out int d) || d < 0)) { why = "can't take it up: the floor beyond it would lose its hold: take that up first"; return false; }
            return true;
        }
        // every standing unit's floor steps to a capped unit (-1: none within floorReachN); caps: a held wall right under it
        Dictionary<GridFloor, int> FloorHold(Slab s, GridFloor without)
        {
            var res = new Dictionary<GridFloor, int>(); var held = Held(s, null);
            var at = new Dictionary<Vector3Int, GridFloor>();
            foreach (var f in s.Floors) if (f && f.Standing && f != without) { at[new Vector3Int(f.K.x, f.Level, f.K.y)] = f; res[f] = -1; }
            var open = new Queue<Vector3Int>();
            foreach (var kv in at) { var w = PieceAt(s, kv.Value.K, kv.Value.Level - 1); if ((w && !w.Stair && held.ContainsValue(w)) || StairCap(s, kv.Value.K, kv.Value.Level, held) != null) { res[kv.Value] = 0; open.Enqueue(kv.Key); } }
            while (open.Count > 0)
            {
                var c = open.Dequeue(); var fc = at[c]; int dc = res[fc]; if (dc >= floorReachN) continue;
                foreach (var d in GridWall.D4) { var n = new Vector3Int(c.x + d.x, c.y, c.z + d.y); if (at.TryGetValue(n, out var fn) && res[fn] < 0 && Joined(fn.TopY, fc.TopY)) { res[fn] = dc + 1; open.Enqueue(n); } }
            }
            return res;
        }
        // STAIR-1: the held stair whose high side is cell k, one level under lv (its top is that level's floor height), or null
        GridWall StairCap(Slab s, Vector2Int k, int lv, Dictionary<Vector3Int, GridWall> held)
        {
            for (int i = 0; i < 4; i++) { var q = PieceAt(s, k - GridWall.D4[i], lv - 1); if (q && q.Stair && q.Face == i && held.ContainsValue(q)) return q; }
            return null;
        }
        // after any change of the grid: which units hold; the ones that lost it are booked to fall one at a time, outward from
        // the change (the nearest first), each creaking floorCreakS first; a unit held again before its turn is saved
        public int FloorsSaved;
        // a hidden ramp at each step between two floors side by side (only on land: elsewhere the floors of a level are one height)
        void Lips(Slab s)
        {
            if (!onLand) return;
            foreach (var f in s.Floors) if (f && f.Standing) for (int i = 0; i < 4; i++) { var q = FloorAt(s, f.K + GridWall.D4[i], f.Level); f.Lip(i, q && q.Standing && Joined(q.TopY, f.TopY) ? q.TopY - f.TopY : 0f, cellM); }
        }
        public void Support(Slab s, Vector3 from)
        {
            if (s == null) return; Lips(s);
            var hold = FloorHold(s, null); var lost = new List<GridFloor>(); int saved = 0;
            foreach (var q in s.Walls) if (q) q.Capped = false;
            foreach (var kv in hold)
            {
                var f = kv.Key; f.Dist = kv.Value;
                if (f.Dist == 0) { var w = PieceAt(s, f.K, f.Level - 1); if (w && !w.Stair) w.Capped = true; }
                if (f.Dist >= 0 && f.FallAt >= 0f) { f.Uncreak(); saved++; }
                else if (f.Dist < 0 && f.FallAt < 0f) lost.Add(f);
            }
            if (saved > 0) { FloorsSaved += saved; Say($"the floor holds again: {saved} unit{(saved > 1 ? "s" : "")} saved"); Sfx.Play("log_drop_snow", from, 0.3f, 1.4f); }
            if (lost.Count == 0) return;
            lost.Sort((a, b) => Flat(a.transform.position - from).sqrMagnitude.CompareTo(Flat(b.transform.position - from).sqrMagnitude));
            for (int i = 0; i < lost.Count; i++)
            {
                var f = lost[i]; f.FallAt = Time.time + floorCreakS + i * floorStepS; f.CreakFrom = f.FallAt - floorCreakS; f.GapDir = Flat(from - f.transform.position);
            }
            FloorCrumbles++; creakLine = $"the floor creaks: {lost.Count} unit{(lost.Count > 1 ? "s" : "")} lost {(lost.Count > 1 ? "their" : "its")} hold"; creakSaidT = Time.time; Say(creakLine);
            Debug.Log($"GRID FLOOR crumble: {lost.Count} units booked, from {from}, the first in {floorCreakS:0.00} s, one every {floorStepS:0.00} s");
        }
        // where a falling unit comes to rest: the top of what stands under it (a wall piece, a lower floor), else the ground
        public float LandY(Slab s, GridFloor f)
        {
            var held = Held(s, null); // a piece left hanging (its column broke under it) is no landing
            for (int lv = f.Level - 1; lv >= 0; lv--)
            {
                var lf = lv >= 1 ? FloorAt(s, f.K, lv) : null; if (lf && lf.Dist >= 0 && lf.FallAt < 0f) return lf.TopY + GridFloor.Thick;
                var w = PieceAt(s, f.K, lv); if (w && held.ContainsValue(w)) return w.Top.y + GridFloor.Thick;
            }
            var m = f.transform.position; return (s.Cells.TryGetValue(f.K, out var c) ? c.At.y : G(m.x, m.z)) + GridFloor.Thick;
        }
        public int BoxesRodeDown;
        // FLOOR-1b: the HUD keeps the creak line when a wall piece breaks in the same moment (it is said with it)
        string creakLine = ""; float creakSaidT = -9f;
        // FLOOR-1b: a wall piece left with no hold (its column broken under it, nothing beside it) drops: broken, one frame after the
        // break that left it (so Coder 4's BreakAbove, which runs on swarm breaks, goes first; this catches what it leaves)
        readonly HashSet<Slab> sag = new HashSet<Slab>(); public int SagDrops;
        void SagTick()
        {
            if (sag.Count == 0) return; var now = new List<Slab>(sag); sag.Clear();
            foreach (var s in now)
            {
                if (s == null || !Slabs.Contains(s)) continue; var held = Held(s, null);
                foreach (var w in s.Walls.ToArray()) if (w && w.Blocking && !held.ContainsValue(w)) { SagDrops++; Sfx.Play("wall_smash_wood", w.Mid, 0.45f, 0.9f); w.Damage(w.MaxHp * 10f); }
            }
        }
        void FloorsTick()
        {
            foreach (var s in Slabs)
            {
                s.Floors.RemoveAll(f => f == null);
                foreach (var f in s.Floors)
                {
                    if (f.Down) { foreach (var b in Boxes) if (b.On == f) { b.On = null; BoxesRodeDown++; if (b.C != null && b.C.Box == null && Mathf.Abs(b.Root.position.y - b.C.At.y) < 0.3f) b.C.Box = b; } continue; }
                    if (f.Falling || f.FallAt < 0f) continue;
                    if (f.CreakedAtT < 0f && Time.time >= f.CreakFrom) f.Creak(f.GapDir);
                    if (Time.time >= f.FallAt) { f.Fall(LandY(s, f)); FloorsFallen++; Lips(s); Reshape(s, f.K, f.Level - 1); }
                }
            }
        }
        void AimFloorPiece(Ray ray, float groundD)
        {
            float lim = Mathf.Min(groundD, reachM + 6f);
            GridWall hw = null; GridFloor hf = null; RaycastHit best = default; float bd = lim;
            foreach (var h in Physics.RaycastAll(ray, lim, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.distance >= bd) continue;
                var f = h.collider.GetComponent<GridFloor>(); if (f && f.Standing && f.S != null) { bd = h.distance; best = h; hf = f; hw = null; continue; }
                var w = h.collider.GetComponentInParent<GridWall>(); if (w && w.Blocking && w.S != null) { bd = h.distance; best = h; hw = w; hf = null; }
            }
            Slab s = null; Vector2Int k = default; int lv = 0; float top = 0f; Vector3 at = best.point;
            if (hw)
            {
                if (best.normal.y <= 0.6f) { aimHas = true; aimAt = best.point; aimSlab = hw.S; aimWhy = "aim at the top of a wall piece, or past a floor's edge"; return; }
                s = hw.S; k = hw.K; lv = hw.Level + 1; top = BaseY(s, k, lv);
                if (hw.Stair) k = hw.K + GridWall.D4[hw.Face]; // STAIR-1: on a stair: the cell past its top step, at its top
            }
            else if (hf)
            {
                s = hf.S; lv = hf.Level; top = hf.TopY; var l = ToLocal(s, best.point) - (Vector2)hf.K;
                if (Mathf.Max(Mathf.Abs(l.x), Mathf.Abs(l.y)) < 0.3f) { aimHas = true; aimAt = best.point; aimSlab = s; aimWhy = "a floor is there: aim near its edge to set one beside it"; return; }
                k = hf.K + (Mathf.Abs(l.x) > Mathf.Abs(l.y) ? new Vector2Int(l.x > 0f ? 1 : -1, 0) : new Vector2Int(0, l.y > 0f ? 1 : -1));
            }
            else
            {   // past a floor's edge: the plane of each floor in reach, the empty cell beside a unit
                float bt = lim; if (Mathf.Abs(ray.direction.y) > 1e-3f)
                    foreach (var sl in Slabs) foreach (var f in sl.Floors)
                        {
                            if (!f || !f.Standing || Vector3.Distance(Flat(f.transform.position), Flat(Me)) > reachM + 2f) continue;
                            float t = (f.TopY - ray.origin.y) / ray.direction.y; if (t <= 0f || t >= bt) continue;
                            var p = ray.GetPoint(t); var l = ToLocal(sl, p); var kk = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y));
                            if (Mathf.Abs(kk.x - f.K.x) + Mathf.Abs(kk.y - f.K.y) != 1) continue;
                            bt = t; s = sl; k = kk; lv = f.Level; top = f.TopY; at = p;
                        }
                if (s == null) { aimWhy = "aim at the top of a wall piece, or past a floor's edge"; return; }
            }
            top = FloorTop(s, k, lv, top); // a wall right under it: on its top
            aimHas = true; aimAt = at; aimSlab = s; aimK = k; aimLv = lv; aimTopY = top;
            if (Vector3.Distance(Flat(CellWorld(s, k)), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return; }
            aimOk = FloorOk(s, k, lv, top, out aimWhy);
        }
        bool AimBoxOnFloor(Ray ray, float groundD)
        {
            GridFloor hf = null; RaycastHit best = default; float bd = Mathf.Min(groundD, reachM + 6f);
            foreach (var h in Physics.RaycastAll(ray, bd, ~0, QueryTriggerInteraction.Ignore)) { var f = h.collider.GetComponent<GridFloor>(); if (f && f.Standing && f.S != null && h.distance < bd) { bd = h.distance; best = h; hf = f; } }
            if (hf == null) return false;
            aimHas = true; aimAt = best.point; aimSlab = hf.S; aimFloor = hf; hf.S.Cells.TryGetValue(hf.K, out aimCell);
            if (best.normal.y <= 0.6f) { aimWhy = "aim at the floor's top"; return true; }
            if (Vector3.Distance(Flat(aimAt), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return true; }
            foreach (var b in Boxes) if (b.On == hf) { aimWhy = "a box is there"; return true; }
            if (aimCell == null) { aimWhy = "outside the slab's grid"; return true; }
            aimOk = true; return true;
        }
        public GridFloor AimedFloor(out float dist)
        {
            GridFloor best = null; dist = float.MaxValue; var ray = AimRay;
            foreach (var s in Slabs) foreach (var f in s.Floors) if (f && f.Standing && f.Col.Raycast(ray, out var h, reachM + 4f) && h.distance < dist) { dist = h.distance; best = f; }
            return best;
        }

        // ---------------- the aim and the ghost ----------------
        void Aim()
        {
            aimHas = false; aimOk = false; aimWhy = ""; aimSlab = null; aimCell = null; aimFloor = null;
            if (Holding == Piece.None) return;
            var cam = one.Valley.Camera; var ray = cam ? cam.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            // the ground under the crosshair: march, then halve
            float lo = 0f, hi = -1f, step = 0.25f;
            for (float d = 0.5f; d < 40f; d += step) { var q = ray.GetPoint(d); if (q.y <= G(q.x, q.z)) { hi = d; lo = d - step; break; } }
            if (hi >= 0f) for (int k = 0; k < 6; k++) { float m = (lo + hi) * 0.5f; var q = ray.GetPoint(m); if (q.y > G(q.x, q.z)) lo = m; else hi = m; }
            if (onLand)
            {   // WALLS-CW-1: a solid snow drift is ground; a rock, a tree or a wreck in front of the ground stops the aim
                float lim = hi < 0f ? 40f : hi, own = Vector3.Dot(Me - ray.origin, ray.direction), drift = float.MaxValue, solid = float.MaxValue;
                foreach (var h in Physics.RaycastAll(ray, lim, ~0, QueryTriggerInteraction.Ignore)) { if (IsDrift(h.collider)) drift = Mathf.Min(drift, h.distance); else if (h.distance > own && h.distance < lim - 0.3f && Solid(h.collider)) solid = Mathf.Min(solid, h.distance); }
                if (drift < lim) hi = drift;
                if (solid < (hi < 0f ? 40f : hi)) { aimWhy = "a rock, a tree or a wreck is in the way"; if (!((Holding == Piece.Wall || Holding == Piece.Stair) && AimPiece(ray, solid))) { if (Holding == Piece.Floor) { aimWhy = ""; AimFloorPiece(ray, solid); } } return; }
            }
            // GRID-2: a wall piece under the crosshair nearer than the ground: its top = stack on it, its side = beside it, same level
            if ((Holding == Piece.Wall || Holding == Piece.Stair) && AimPiece(ray, hi < 0f ? float.MaxValue : hi)) return;
            aimFloor = null;
            if (Holding == Piece.Floor) { AimFloorPiece(ray, hi < 0f ? float.MaxValue : hi); return; }
            if (Holding == Piece.Box && AimBoxOnFloor(ray, hi < 0f ? float.MaxValue : hi)) return;
            if (hi < 0f) { aimWhy = "aim at the ground"; return; }
            aimAt = ray.GetPoint(hi); aimHas = true; aimWhy = "";
            if (Vector3.Distance(Flat(aimAt), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return; }
            if (Holding == Piece.Slab || Holding == Piece.BigSlab)
            {
                foreach (var s in Slabs) if (!s.Free && Vector3.Distance(Flat(s.At), Flat(aimAt)) < 1.2f) { aimWhy = "a slab is there"; return; }
                aimOk = true; return;
            }
            // the grid the point is in (the nearest slab whose radius holds it)
            float best = float.MaxValue;
            foreach (var s in Slabs) { if (s.Free) continue; float d = Vector3.Distance(Flat(s.At), Flat(aimAt)); if (d <= s.R + cellM && d < best) { best = d; aimSlab = s; } }
            if (aimSlab == null) aimSlab = FreeGridAt(aimAt);
            if (aimSlab == null && wallStarts && Holding == Piece.Wall) aimSlab = FreshAt(aimAt); // WALLS-CW-2: this wall starts a grid
            if (aimSlab == null) { aimWhy = wallStarts ? "set a wall first (B: WOOD WALL): it starts the grid" : Slabs.Count == 0 ? "set a stone slab first (B: SLAB): it makes the grid" : "outside every slab's grid"; return; }
            var l = ToLocal(aimSlab, aimAt); var k0 = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y));
            if (Holding == Piece.Box)
            {
                if (!aimSlab.Cells.TryGetValue(k0, out aimCell)) { aimWhy = "outside the slab's grid"; return; }
                if (!aimCell.Valid) { aimWhy = $"not flat here (a spread of {aimCell.Spread:0.00} m; under {flatSpreadM:0.00}): level it with the dig"; return; }
                if (aimCell.Box != null) { aimWhy = "a box is there"; return; }
                { var wp = PieceAt(aimSlab, k0, 0, false); if (wp != null) { aimWhy = wp.Stair ? "a stair is there (an ammo box goes on the ground or a floor)" : "a wall piece is there"; return; } }
                if (!aimSlab.Free && k0 == Vector2Int.zero) { aimWhy = "the slab itself: the next cell"; return; }
                aimOk = true; return;
            }
            // the wall: the cell the point is in, on the ground
            aimK = k0; aimLv = 0; aimOk = Holding == Piece.Stair ? StairOk(aimSlab, k0, 0, out aimWhy) : PieceOk(aimSlab, k0, 0, out aimWhy);
            if (Holding == Piece.Stair) aimFace = FaceFor(aimSlab, k0, 0);
        }
        // STAIR-1: a stair goes where a wall piece goes, but up a stack only on a held piece right under it (not hung off a side)
        public bool StairOk(Slab s, Vector2Int k, int lv, out string why)
        {
            if (!PieceOk(s, k, lv, out why)) return false;
            if (lv > 0) { var u = PieceAt(s, k, lv - 1); if (!u || !Held(s, null).ContainsValue(u)) { why = "a stair stands on the ground or on a wall piece"; return false; } }
            return true;
        }
        // its high side: a floor at its top's level beside it (else a wall top at that height), the one nearest his look; else his
        // look; then his R turns
        public int FaceFor(Slab s, Vector2Int k, int lv)
        {
            var f = Quaternion.Euler(0f, -s.Yaw, 0f) * (one.Valley.Camera ? one.Valley.Camera.AimRay.direction : one.Valley.Player.transform.forward);
            int look = Mathf.Abs(f.x) > Mathf.Abs(f.z) ? (f.x > 0f ? 0 : 1) : (f.z > 0f ? 2 : 3);
            int pick = -1; float bestDot = -9f;
            for (int pass = 0; pass < 2 && pick < 0; pass++)
                for (int i = 0; i < 4; i++)
                {
                    var n = k + GridWall.D4[i]; var q = PieceAt(s, n, lv);
                    bool fits = pass == 0 ? FloorAt(s, n, lv + 1) != null : q != null && !q.Stair && PieceAt(s, n, lv + 1) == null;
                    float dot = GridWall.D4[i].x * f.x + GridWall.D4[i].y * f.z; if (fits && dot > bestDot) { bestDot = dot; pick = i; }
                }
            int face = pick >= 0 ? pick : look;
            for (int t = 0; t < stairTurn; t++) face = face == 0 ? 2 : face == 2 ? 1 : face == 1 ? 3 : 0; // a quarter turn each R
            return face;
        }
        public int AimFace => aimFace; int aimFace;
        bool AimPiece(Ray ray, float groundD)
        {
            GridWall hw = null; RaycastHit best = default; float bd = Mathf.Min(groundD, reachM + 6f);
            foreach (var h in Physics.RaycastAll(ray, bd, ~0, QueryTriggerInteraction.Ignore))
            {
                var w = h.collider.GetComponentInParent<GridWall>(); if (!w || !w.Blocking || w.S == null) continue;
                if (h.distance < bd) { bd = h.distance; best = h; hw = w; }
            }
            if (hw == null) return false;
            aimAt = best.point; aimHas = true; aimSlab = hw.S;
            var n = Quaternion.Euler(0f, -hw.S.Yaw, 0f) * best.normal;
            if (n.y > 0.6f) { aimK = hw.K; aimLv = hw.Level + 1; }
            else { aimK = hw.K + (Mathf.Abs(n.x) > Mathf.Abs(n.z) ? new Vector2Int(n.x > 0f ? 1 : -1, 0) : new Vector2Int(0, n.z > 0f ? 1 : -1)); aimLv = hw.Level; }
            if (Vector3.Distance(Flat(aimAt), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return true; }
            aimOk = Holding == Piece.Stair ? StairOk(aimSlab, aimK, aimLv, out aimWhy) : PieceOk(aimSlab, aimK, aimLv, out aimWhy);
            if (Holding == Piece.Stair) aimFace = FaceFor(aimSlab, aimK, aimLv);
            return true;
        }
        void Ghost()
        {
            ghostWall.SetActive(false); ghostBox.SetActive(false); ghostSlab.SetActive(false); ghostFloor.SetActive(false); ghostStair.SetActive(false);
            if (Holding == Piece.None || !aimHas) return;
            var mat = aimOk ? ghostOk : ghostNo;
            if (Holding == Piece.Wall && aimSlab != null)
            {
                // the ghost in the true joined shape it will take (its neighbours on its level, a piece above)
                ghost.SetPositionAndRotation(PieceBase(aimSlab, aimK, aimLv), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostWall.SetActive(true);
                GridWall.Lay(ghostPole, ghostArms, Nb(aimSlab, aimK, aimLv), Above(aimSlab, aimK, aimLv));
                foreach (var r in ghostWall.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = mat;
            }
            else if (Holding == Piece.Stair && aimSlab != null)
            {
                ghost.SetPositionAndRotation(PieceBase(aimSlab, aimK, aimLv, true), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostStair.SetActive(true);
                if (!ghostStairLook || ghostStairMat != mat) { if (ghostStairLook) Destroy(ghostStairLook.gameObject); ghostStairLook = GridWall.MakeStairLook(ghostStair.transform, mat, mat, mat); ghostStairMat = mat; }
                ghostStairLook.localRotation = Quaternion.LookRotation(new Vector3(GridWall.D4[aimFace].x, 0f, GridWall.D4[aimFace].y));
            }
            else if (Holding == Piece.Floor && aimSlab != null)
            {
                var m = CellWorld(aimSlab, aimK); ghost.SetPositionAndRotation(new Vector3(m.x, aimTopY, m.z), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostFloor.SetActive(true); ghostFloor.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else if (Holding == Piece.Box && aimSlab != null && aimFloor)
            {
                ghost.SetPositionAndRotation(new Vector3(aimFloor.transform.position.x, aimFloor.TopY, aimFloor.transform.position.z), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostBox.SetActive(true); ghostBox.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else if (Holding == Piece.Box && aimSlab != null)
            {
                var c = aimCell != null ? aimCell.At : CellWorld(aimSlab, ToLocal(aimSlab, aimAt)); if (aimCell == null) c.y = G(c.x, c.z);
                ghost.SetPositionAndRotation(c, Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostBox.SetActive(true); ghostBox.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else if (Holding == Piece.Slab || Holding == Piece.BigSlab) { ghost.SetPositionAndRotation(aimAt, Quaternion.Euler(0f, CamYaw(), 0f)); ghostSlab.SetActive(true); ghostSlab.GetComponent<MeshRenderer>().sharedMaterial = mat; }
        }
        // the valid cells, faint, of the grid the crosshair is in (all slabs while a slab is held: where the grids lie)
        void Views()
        {
            foreach (var s in Slabs)
            {
                bool show = Holding == Piece.Wall || Holding == Piece.Box || Holding == Piece.Floor || Holding == Piece.Stair ? (aimSlab == s || (aimSlab == null && Vector3.Distance(Flat(s.At), Flat(Me)) < s.R + 4f)) : Holding != Piece.None;
                if (show && Bare(s)) show = false;
                s.View.gameObject.SetActive(show); if (!show) continue;
                var vs = new List<Vector3>(); var ts = new List<int>(); var rot = Quaternion.Euler(0f, s.Yaw, 0f);
                foreach (var c in s.Cells.Values)
                {
                    if (!(Holding == Piece.Box ? c.Valid : WallGround(c)) || c.Box != null) continue;
                    // a thin square outline 0.9 m across, 3 cm over the ground
                    float h = 0.45f, t = 0.035f;
                    void Quad(Vector2 a, Vector2 b)
                    {
                        int i0 = vs.Count;
                        foreach (var o in new[] { a, new Vector2(b.x, a.y), b, new Vector2(a.x, b.y) }) { var p = CellWorld(s, c.K + o / cellM); p.y = Land(s, p.x, p.z) + 0.03f; vs.Add(p); }
                        ts.AddRange(new[] { i0, i0 + 2, i0 + 1, i0, i0 + 3, i0 + 2 });
                    }
                    Quad(new Vector2(-h, -h), new Vector2(h, -h + t)); Quad(new Vector2(-h, h - t), new Vector2(h, h)); Quad(new Vector2(-h, -h + t), new Vector2(-h + t, h - t)); Quad(new Vector2(h - t, -h + t), new Vector2(h, h - t));
                }
                var mesh = s.View.mesh; mesh.Clear(); mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.SetVertices(vs); mesh.SetTriangles(ts, 0); mesh.RecalculateBounds();
            }
            WindTick();
        }

        // ---------------- the ammo box ----------------
        void Fill(AmmoBox b)
        {
            if (!gun) { Refuse("no gun here"); return; }
            var (m, s) = gun.HandOver(); int r = gun.HandOverRifle();
            if (m + s + r == 0) { Refuse("you carry no spare ammo: fill up at the pile first"); return; }
            b.Mags += m; b.Shells += s; b.Rifle += r; b.MarkMags = 0; b.MarkShells = 0; b.MarkRifle = 0; BoxFills++;
            Say($"into the box: {m} magazines, {s} shells, {r} rifle magazines (it holds {b.Mags} / {b.Shells} / {b.Rifle})"); Sfx.Play("pickup_rustle", b.Root.position, 0.6f, 0.9f);
        }
        void BoxesTick()
        {
            foreach (var b in Boxes)
            {
                int shown = Mathf.Min(b.Shown.Count, b.Mags + b.Shells + b.Rifle); for (int i = 0; i < b.Shown.Count; i++) b.Shown[i].SetActive(i < shown);
                if (!gun || !gun.AmmoOn) continue;
                var d = Flat(Me - b.Root.position); bool inside = d.magnitude < boxTakeM && Mathf.Abs(Me.y - b.Root.position.y) < 1.2f; // FLOOR-1: a box on a floor serves him up there, not under it
                if (inside)
                {
                    // BOX-1: one magazine a beat, the kind in his hand first, while he is below his maximum and the box has it
                    bool hR = b.Rifle > 0 && gun.RifleMags < gun.rifleSpareMax, hM = b.Mags > 0 && gun.Mags < gun.magsMax, hS = b.Shells > 0 && gun.Shells < gun.shellsMax;
                    if (!b.In) { b.BeatT = Time.time - boxBeatS * 0.5f; if (b.Mags + b.Shells + b.Rifle == 0) { BoxEmptyVisits++; BoxDryClicks++; Say("the ammo box is empty"); Sfx.Play("rifle_empty", b.Root.position + Vector3.up * 0.4f, 0.6f, 0.8f); } }
                    if ((hR || hM || hS) && Time.time - b.BeatT >= boxBeatS)
                    {
                        b.BeatT = Time.time; var k = gun.FrameNow;
                        int pick = k == GunFrame.Rifle && hR ? 0 : k == GunFrame.Pistol && hM ? 1 : k == GunFrame.Launcher && hS ? 2 : hR ? 0 : hM ? 1 : 2;
                        int got = 0; string what;
                        if (pick == 0) { got = gun.TopUpRifle(1); b.Rifle -= got; what = $"+1 rifle magazine ({gun.RifleMags} / {gun.rifleSpareMax})"; }
                        else if (pick == 1) { got = gun.TopUp(1, 0).mags; b.Mags -= got; what = $"+1 magazine ({gun.Mags} / {gun.magsMax})"; }
                        else { got = gun.TopUp(0, 1).shells; b.Shells -= got; what = $"+1 shell ({gun.Shells} / {gun.shellsMax})"; }
                        if (got > 0) { BoxTakes++; BoxBeats++; LastLine = $"from the box: {what}; it has {b.Mags + b.Shells + b.Rifle} left"; /* only under the crosshair (Lead 12-20: not twice) */ Sfx.Play("reload_end", b.Root.position + Vector3.up * 0.4f, 0.55f); gun.Line(LastLine); }
                    }
                }
                b.In = inside;
            }
        }

        // ---------------- what the crosshair is on ----------------
        Ray AimRay => one.Valley.Camera ? one.Valley.Camera.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        public AmmoBox AimedBox() { foreach (var b in Boxes) { var c = b.Root.GetComponent<BoxCollider>(); if (c && c.Raycast(AimRay, out var h, reachM + 4f)) return b; } return null; }
        public GridWall AimedWall(float nearer = float.MaxValue)
        {
            GridWall best = null; float bd = nearer; var ray = AimRay;
            foreach (var s in Slabs) foreach (var w in s.Walls)
            {
                if (!w) continue; float d = float.MaxValue;
                if (w.Blocking) { foreach (var col in w.Colliders) if (col.enabled && col.Raycast(ray, out var h, reachM + 4f) && h.distance < d) d = h.distance; if (d == float.MaxValue) continue; }
                else { var bb = w.StumpBounds; bb.Expand(0.1f); if (!bb.IntersectRay(ray, out d) || d > reachM + 4f) continue; }
                if (d < bd) { bd = d; best = w; }
            }
            return best;
        }
        Slab AimedSlab() { if (!aimHas) return null; foreach (var s in Slabs) if (!s.Free && Vector3.Distance(Flat(s.At), Flat(aimAt)) < 0.8f) return s; return null; }

        // ---------------- the parts ----------------
        void Make()
        {
            root = new GameObject("Grid (GRID-1)").transform;
            Material Lit(string n, Color c, bool see = false)
            {
                var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f);
                if (see) { m.SetFloat("_Surface", 1f); m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; }
                return m;
            }
            stoneMat = Lit("slab stone (grey)", new Color(0.42f, 0.42f, 0.44f)); woodMat = Lit("wall wood (grey box, the mock-up's wood)", new Color(0.55f, 0.42f, 0.26f)); darkMat = Lit("cracks", new Color(0.05f, 0.04f, 0.03f));
            crateMat = Lit("ammo box (grey)", new Color(0.3f, 0.32f, 0.27f)); magMat = Lit("magazine", new Color(0.66f, 0.67f, 0.63f)); /* PULSE-1 commit (Lead 12-20): pale steel, reads against the dark crate */
            ghostOk = Lit("ghost fits", new Color(0.55f, 0.95f, 0.55f, 0.35f), true); ghostNo = Lit("ghost no", new Color(1f, 0.35f, 0.3f, 0.35f), true); cellMat = Lit("valid cells", new Color(0.85f, 0.95f, 1f, 0.28f), true);
            ghost = new GameObject("ghost").transform; ghost.SetParent(root, false);
            ghostWall = new GameObject("ghost wall piece"); ghostWall.transform.SetParent(ghost, false);
            ghostPole = Part(ghostWall.transform, PrimitiveType.Cube, Vector3.zero, Vector3.one, ghostOk).transform;
            for (int i = 0; i < 4; i++) ghostArms[i] = Part(ghostWall.transform, PrimitiveType.Cube, Vector3.zero, Vector3.one, ghostOk).transform;
            ghostBox = Part(ghost, PrimitiveType.Cube, new Vector3(0f, 0.22f, 0f), new Vector3(0.7f, 0.44f, 0.45f), ghostOk);
            ghostSlab = Part(ghost, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.8f, 0.09f, 0.8f), ghostOk);
            ghostFloor = Part(ghost, PrimitiveType.Cube, new Vector3(0f, -GridFloor.Thick * 0.5f, 0f), new Vector3(cellM, GridFloor.Thick, cellM), ghostOk);
            floorMat = Lit("floor wood (grey box)", new Color(0.6f, 0.47f, 0.3f));
            ghostStair = new GameObject("ghost stair"); ghostStair.transform.SetParent(ghost, false);
        }
        static GameObject Part(Transform parent, PrimitiveType t, Vector3 local, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.transform.SetParent(parent, false); g.transform.localPosition = local; g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        void OnDisable() { if (closedFn != null) ClosedHook(false); BreakCells.UnregisterStack(this); LoopGun.TriggerTaken = null; if (LoopRig.MouseHint == hintMine) LoopRig.MouseHint = hintPrev; }

        void OnGUI()
        {
            if (Holding == Piece.None) return;
            var st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; st.normal.textColor = aimOk ? new Color(0.75f, 1f, 0.75f) : new Color(1f, 0.75f, 0.7f);
            string s = $"BUILD: {Name(Holding)}   ({Cost(Holding)})   {(aimOk ? "left mouse: set it" : aimWhy)}   right mouse: take back{(Holding == Piece.Stair ? "   R: turn" : "")}   B: next";
            GUI.Label(new Rect(Screen.width * 0.5f - 420f, Screen.height * 0.5f + 40f, 840f, 26f), s, st);
        }
    }
}
