using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Frame;
using GE.Survival.Fire;
using GE.Survival.Items;
using UnityEngine;
using UnityEngine.InputSystem;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.Grid.HammerSheetRows))]

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 step 3 (switch grid.frame, OFF): the hammer. With the switch off nothing here is called and B builds as today.
    //   - The hammer is a thing (things.csv, recipes.csv: 1 stick + 1 hand rock, by hand). In the hand (its place on the bar) it IS build
    //     mode; out of the hand build mode ends. B no longer walks the pieces.
    //   - The wheel walks the pieces; left mouse sets, right mouse takes down, R turns a stair, hold F mends the piece aimed at.
    //   - Take-down gives what the piece still holds (HammerRule.Back: cost x health share, rounded up). Mending pays one material
    //     at each line crossed (HammerRule.Mend). A build begun with the switch off keeps today's rules.
    //   - STAND-IN, marked: B makes the hammer from its recipe row while the pack's make window does not yet give things.
    // Second part:
    //   - F: while the hammer is in the hand and he aims at a piece that can be mended, F is the hammer's (LoopInventory.FClaimed): the
    //     pack takes nothing with that hold. The wheel: with something in the hands it is the hold's (it turns the held piece), so the
    //     builder walks no piece then.
    //   - The menu: hold the menu key and the pieces show in four columns (pieces.csv's family: frame, walls, floors; camp); let go over
    //     a piece, or click it. STAND-IN, marked: the key is B, not Q: the pack reads Q with no claim (tap puts down, hold puts all down).
    //   - Paying from near: what the pack and the hand lack is taken from what lies within grid.near_m of him (sticks of the wood world,
    //     land things that go into the pack one at a time). A disc under each thing the held piece would take (STAND-IN for an outline).
    //   - The health line: the piece aimed at, its health and what it still holds.
    // The numbers are rows of numbers.csv (grid.mend_hp, grid.mend_s, grid.near_m, grid.menu_hold_s, grid.rock_allow_m, grid.take_hold_s).
    public sealed class HammerSettings
    {
        public static readonly HammerSettings Live = new HammerSettings();
        public float mendHp = 6f, mendS = 0.6f, nearM = 5f, menuHoldS = 0.25f, rockAllowM = 0.15f, takeHoldS = 0.3f;
        public float startSticks = 60f, looseSticks = 20f; // PLAY-FIX-4: what the builder gives in the seeded world (GridBuildHome); his sheet says 0 and 0
        public float startMags = 999f, startShells = 999f, startRifleMags = 999f; // PLAY-FIX-6 (the director 1 Jan): the full start ammunition goes; 999 = full as before; his sheet says 0, 0, 0
        public float startStones = 12f, looseStones = 6f; // PLAY-FIX-6 (the director 1 Jan: "remove stone in my pack when spawn", and the 6 beside him): his sheet says 0 and 0
    }
    static class HammerSheetRows
    {
        static void Rows()
        {
            Where<HammerSettings>(Live);
            H<HammerSettings>("grid.mend_hp", s => s.mendHp, (s, v) => s.mendHp = v);
            H<HammerSettings>("grid.mend_s", s => s.mendS, (s, v) => s.mendS = v);
            H<HammerSettings>("grid.near_m", s => s.nearM, (s, v) => s.nearM = v);
            H<HammerSettings>("grid.menu_hold_s", s => s.menuHoldS, (s, v) => s.menuHoldS = v);
            H<HammerSettings>("grid.rock_allow_m", s => s.rockAllowM, (s, v) => s.rockAllowM = v);
            H<HammerSettings>("grid.take_hold_s", s => s.takeHoldS, (s, v) => s.takeHoldS = v);
            H<HammerSettings>("grid.start_sticks", s => s.startSticks, (s, v) => s.startSticks = v);
            H<HammerSettings>("grid.loose_sticks", s => s.looseSticks, (s, v) => s.looseSticks = v);
            H<HammerSettings>("grid.start_stones", s => s.startStones, (s, v) => s.startStones = v);
            H<HammerSettings>("grid.loose_stones", s => s.looseStones, (s, v) => s.looseStones = v);
            H<HammerSettings>("grid.start_magazines", s => s.startMags, (s, v) => s.startMags = v);
            H<HammerSettings>("grid.start_shells", s => s.startShells, (s, v) => s.startShells = v);
            H<HammerSettings>("grid.start_rifle_magazines", s => s.startRifleMags, (s, v) => s.startRifleMags = v);
        }
        static IEnumerable<HammerSettings> Live() { yield return HammerSettings.Live; }
    }

    public sealed partial class GridBuild
    {
        public const string HammerId = "hammer";
        public bool HammerInHand { get { var b = inv ? inv.Inv : null; return b != null && b.Selected >= 0 && b.Selected < b.Slots.Length && !b.Slots[b.Selected].Empty && b.Slots[b.Selected].Id == HammerId; } }
        public int Hammers => inv && inv.Inv != null ? inv.Inv.CountOf(HammerId) : 0;
        /// <summary>JOINT-16: where the hammer lies for the words; with pack.pickups_to_pack on a made one lies in the pack until he puts it on the bar</summary>
        string HammerWhere { get { var v = inv ? inv.Inv : null; if (v != null) for (int i = 0; i < v.BarSlots && i < v.Slots.Length; i++) if (v.Slots[i].Id == HammerId && v.Slots[i].Count > 0) return "(its place on the bar)"; return v != null && v.CountOf(HammerId) > 0 ? "(it lies in your pack: put it on the bar first)" : "(its place on the bar)"; } }
        public int HammersMade, MendHits, MendPaid, TakenBack, TakenLost; public string LastMend = "";
        public static bool GateNext, GatePrev, GateMend; // the gate's presses
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetHammerGate() { GateNext = GatePrev = GateMend = GateMenu = false; GateAim = null; }
        Piece lastHeld; float mendT;
        static readonly Piece[] hammerAll = { Piece.Slab, Piece.Wall, Piece.Floor, Piece.Stair, Piece.Column, Piece.ColumnTall, Piece.Box, Piece.BigSlab }; // today's pieces, in today's order
        static readonly Piece[] hammerFound = System.Array.FindAll(hammerAll, p => p != Piece.BigSlab); // JOINT-16 (FOUNDATION-1): with grid.foundation on the big slab leaves the menu
        static readonly Piece[] hammerAllBeam = { Piece.Slab, Piece.Wall, Piece.Floor, Piece.Stair, Piece.Column, Piece.ColumnTall, Piece.Beam, Piece.Brace, Piece.Box, Piece.BigSlab }; // BEAM-1: with grid.beam on, after the columns
        static readonly Piece[] hammerFoundBeam = System.Array.FindAll(hammerAllBeam, p => p != Piece.BigSlab);
        static Piece[] HammerOrder => BeamOn ? (FoundOn ? hammerFoundBeam : hammerAllBeam) : FoundOn ? hammerFound : hammerAll;

        void KeysFrame(Keyboard kb, Mouse ms, bool locked)
        {
            HookF();
            bool b = GateB || (kb != null && kb.bKey.wasPressedThisFrame && locked); GateB = false;
            if (!HammerInHand)
            {
                if (menuOpen) CloseMenu(Piece.None); menuDownAt = -1f; GateMenu = false;
                if (Holding != Piece.None) { lastHeld = Holding; Holding = Piece.None; Say("the hammer is out of the hand: build mode off"); }
                if (b) { if (Hammers > 0) Say("take the hammer in the hand to build " + HammerWhere); else if (GE.Survival.Inventory.OneWindow.On) Say(LoopCraft.WindowWord("the hammer")); /* WINDOW-ROWS-1 (answer 5): no auto-hammer with the one window */ else MakeHammer(); }
                GateLeft = GateRight = GateTurn = GateNext = GatePrev = GateMend = false; mendT = 0f; return;
            }
            if (Holding == Piece.None) { Holding = lastHeld != Piece.None ? lastHeld : Slabs.Count == 0 ? Piece.Slab : Piece.Wall; stairTurn = 0; SayPiece(); }
            ExtraStillThere(); MenuKeys(kb, locked); if (TapMenuKeys(kb, ms)) return;
            if (menuOpen) { GateLeft = GateRight = GateTurn = GateNext = GatePrev = GateMend = false; mendT = 0f; return; } // the menu up: nothing is set, taken or mended under it
            float wheel = ms != null && locked && HandsFree ? WheelGate.Tool() : 0f; // WHEEL-BAR-1: with play.wheel_bar on 0 (no next piece by wheel; the build menu picks, the last piece stays) // something in the hands: the wheel is the hold's (it turns the held piece)
            if (GateNext || wheel < 0f) { GateNext = false; StepWithExtras(1); } else if (GatePrev || wheel > 0f) { GatePrev = false; StepWithExtras(-1); }
            if (Holding == Piece.Stair && (GateTurn || (kb != null && kb.rKey.wasPressedThisFrame && locked))) { GateTurn = false; stairTurn = (stairTurn + 1) % 4; StairTurns++; Sfx.Play("pickup_rustle", Me, 0.2f, 1.5f); }
            if (IsFramePiece(Holding) && (GateTurn || (kb != null && kb.rKey.wasPressedThisFrame && locked))) { GateTurn = false; BeamTurn(); Sfx.Play("pickup_rustle", Me, 0.2f, 1.5f); } // BEAM-1: a quarter turn (a brace: the other side)
            if (Holding == Piece.Extra && extra is IBuildExtraAt && (GateTurn || (kb != null && kb.rKey.wasPressedThisFrame && locked))) { GateTurn = false; extraTurn = (extraTurn + 1) % 4; Sfx.Play("pickup_rustle", Me, 0.2f, 1.5f); }
            if (GateLeft || (ms != null && ms.leftButton.wasPressedThisFrame && locked)) { GateLeft = false; if (Holding == Piece.Extra) ExtraLeft(); else Left(); }
            if (GateRight || RightMouse(ms, locked)) { GateRight = false; if (!ExtraRight() && Holding != Piece.Extra) Right(); }
            MendTick(GateMend || (GE.Survival.Core.FPick.Held(this) && locked && !LoopInventory.CoreOwnsF));
        }
        public void Step(int by)
        {
            int i = System.Array.IndexOf(HammerOrder, Holding); if (i < 0) i = 0;
            Holding = HammerOrder[((i + by) % HammerOrder.Length + HammerOrder.Length) % HammerOrder.Length]; stairTurn = 0; SayPiece(); Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f);
        }
        void SayPiece() => Say($"build: {HeldName} ({HeldCost})   left mouse: set   right mouse: take down   hold F: mend{(HeldTurns ? "   R: turn" : "")}{(WheelGate.BarOnly ? "" : "   wheel: next piece")}   hold {MenuKey}: all pieces");
        string HintFrame()
        {
            if (Holding != Piece.None) return $"BUILD {HeldName}: {(WheelGate.BarOnly ? "" : "wheel: next piece   ")}left mouse: set   right mouse: take down   hold F: mend{(HeldTurns ? "   R: turn" : "")}   hold {MenuKey}: all pieces";
            var h = hintPrev?.Invoke(); return (string.IsNullOrEmpty(h) ? "" : h + "    ") + (Hammers > 0 ? "hammer in the hand: build" : $"B: make a hammer ({HammerCost()})");
        }

        // ---------------- the hammer itself (STAND-IN: by B, until the pack's make window gives things) ----------------
        static List<(string id, int n)> HammerParts()
        {
            var l = new List<(string, int)>(); var t = TableReader.Get("recipes"); var row = t != null ? t[HammerId] : null; if (row == null) return null;
            foreach (var kv in row.Pairs("parts")) { int n = Mathf.RoundToInt(kv.Value); if (n > 0) l.Add((kv.Key, n)); }
            return l;
        }
        static string HammerCost() { var l = HammerParts(); if (l == null) return "no hammer row in recipes.csv"; string s = ""; foreach (var (id, n) in l) s += (s == "" ? "" : ", ") + $"{n} {id}"; return s; }
        public bool MakeHammer()
        {
            var parts = HammerParts(); if (parts == null) { Refuse("no hammer row in recipes.csv"); return false; }
            string lack = ""; foreach (var (id, n) in parts) if (Have(id) < n) lack += (lack == "" ? "" : ", ") + $"{id} {Have(id)} / {n}";
            if (lack != "") { Refuse($"a hammer needs {HammerCost()}: {lack}"); return false; }
            if (!inv.Inv.HasRoom(HammerId)) { Refuse("no room in the pack for the hammer"); return false; }
            foreach (var (id, n) in parts) Pay(id, n);
            inv.Inv.Add(HammerId, HammerId);
            HammersMade++; Say("made a hammer: take it in the hand to build " + HammerWhere); Sfx.Play("stone_clack", Me, 0.5f); Debug.Log($"GRID hammer made ({HammerCost()}); hammers in the pack {Hammers}");
            return true;
        }

        // ---------------- take-down and mending by the piece's health ----------------
        static bool ByHealth(GridWall w) => FrameOn && w != null && w.S != null && w.S.Frame;
        /// <summary>What a piece of a frame build gives when it is taken down: what it still holds</summary>
        public int BackOf(GridWall w) { var p = PieceOf(w); return HammerRule.Back(NeedN(p), w.Hp, w.MaxHp); }
        /// <summary>Its materials into the pack, as many as it still holds. The caller takes the piece away</summary>
        public void GiveBack(GridWall w)
        {
            var p = PieceOf(w); int cost = NeedN(p), n = BackOf(w); string need = Need(p);
            paid.TryGetValue(w, out var l); paid.Remove(w);
            if (need == "log") { for (int i = 0; i < n; i++) LogBack(l != null && i < l.Count ? l[i] as WoodPiece : null, w.Mid); } else // a log does not go into the pack: it is laid beside the piece
            for (int i = 0; i < n; i++) inv.Inv.Add(need, l != null && i < l.Count && l[i] != null ? l[i] : need == "stick" ? (object)rig.W.MakeOf("stick", 3f, 0.9f, 0f, Me, Me + Vector3.right) : need); // JOINT-16: holds its name, as from the land
            TakenBack += n; TakenLost += Mathf.Max(0, cost - n); LastMend = $"taken down at {w.Hp:0} of {w.MaxHp:0} health: {n} of {cost} {need}s back";
        }
        void MendTick(bool hold)
        {
            var w = hold ? AimedNow : null;
            if (w && !GateMend && !GE.Survival.Core.FPick.Is(this, w)) w = null; // LOOK-AT-1: with the arbiter on, only the piece that had the outline when he pressed
            if (!ByHealth(w) || w.Stage >= 3 || w.Hp >= w.MaxHp) { mendT = 0f; return; }
            LoopInventory.FActedFrame = Time.frameCount; // this F is the hammer's
            if ((mendT += Time.deltaTime) < HammerSettings.Live.mendS) return;
            mendT = 0f; MendHit(w);
        }
        /// <summary>One hit of mending on this piece. False: nothing to mend, or the next line needs a material he has not got</summary>
        public bool MendHit(GridWall w)
        {
            if (!ByHealth(w) || w.Stage >= 3 || w.Hp >= w.MaxHp) return false;
            var p = PieceOf(w); int cost = NeedN(p); string need = Need(p);
            float hp = HammerRule.Mend(cost, w.Hp, w.MaxHp, HammerSettings.Live.mendHp, Have(need), out int pay);
            if (hp <= w.Hp + 1e-4f) { LastMend = $"mending stops at {w.Hp:0} of {w.MaxHp:0}: the next part needs 1 {need}"; Refuse(LastMend); return false; }
            if (pay > 0) { var took = Pay(need, pay); if (!paid.TryGetValue(w, out var l)) paid[w] = l = new List<object>(); l.AddRange(took); MendPaid += pay; }
            w.Mend(hp); MendHits++; LastMend = $"mended to {hp:0} of {w.MaxHp:0}{(pay > 0 ? $", {pay} {need} taken" : "")}"; Say(LastMend); Sfx.Play("log_drop_snow", w.Mid, 0.35f, 1.4f);
            return true;
        }
        // ---------------- F and the wheel: one reader each ----------------
        bool HandsFree => rig.Hands.Count == 0 && rig.Dragged == null;
        GridWall aimedNow; int aimedFrame = -1;
        public static GridWall GateAim; // the gate's aim: this piece is under the crosshair
        GridWall AimedNow { get { if (GateAim) return GateAim; if (aimedFrame != Time.frameCount) { aimedFrame = Time.frameCount; aimedNow = AimedWall(); } return aimedNow; } }
        /// <summary>May this piece be mended now (a piece of a frame build, standing, under full health)</summary>
        public static bool Mendable(GridWall w) => ByHealth(w) && w.Stage < 3 && w.Hp < w.MaxHp;
        /// <summary>The hammer in the hand and a piece to mend under the crosshair: F is the hammer's, the pack takes nothing with it</summary>
        public bool MendClaims => FrameOn && isActiveAndEnabled && rig && one != null && !menuOpen && HammerInHand && Mendable(AimedNow);
        bool fHooked; System.Func<bool> fPrev, fMine;
        public bool FHooked => fHooked;
        void HookF() { if (fHooked) return; fHooked = true; fPrev = LoopInventory.FClaimed; var prev = fPrev; fMine = () => (prev != null && prev()) || (this && !GE.Survival.Core.FPick.On && MendClaims); LoopInventory.FClaimed = fMine;
            GE.Survival.Core.FPick.OwnPress["mend"] = "the frame build check (Loop/Editor/GridFramePlayTools.cs), H2";
            // LOOK-AT-1: the piece the hammer would mend is offered to the one arbiter of F
            GE.Survival.Core.FPick.Register(this, to => { if (!MendClaims) return; var w = AimedNow; to.Add(new GE.Survival.Core.FPick.Offer { Kind = "mend", What = w, Root = w.transform }); });
            qPrev = LoopInventory.QClaimed; var qp = qPrev; qMine = () => (qp != null && qp()) || (this && QClaims); LoopInventory.QClaimed = qMine;
            qoPrev = LoopInventory.QHoldOff; var qo = qoPrev; qoMine = () => (qo != null && qo()) || (this && QHoldMine); LoopInventory.QHoldOff = qoMine;
            hPrev = LoopInventory.HandBenchHidden; var hp = hPrev; hMine = () => (hp != null && hp()) || (this && BenchIsPiece); LoopInventory.HandBenchHidden = hMine; }
        void UnhookF() { if (!fHooked) return; fHooked = false; if (LoopInventory.FClaimed == fMine) LoopInventory.FClaimed = fPrev; fMine = fPrev = null;
            if (LoopInventory.QClaimed == qMine) LoopInventory.QClaimed = qPrev; qMine = qPrev = null; if (LoopInventory.QHoldOff == qoMine) LoopInventory.QHoldOff = qoPrev; qoMine = qoPrev = null; if (LoopInventory.HandBenchHidden == hMine) LoopInventory.HandBenchHidden = hPrev; hMine = hPrev = null; }
        System.Func<bool> qMine, qPrev, qoMine, qoPrev, hMine, hPrev;
        /// <summary>With the hammer in his hand a held Q is the hammer's from the moment it is pressed: the pack's hold never counts, whichever clock runs ahead</summary>
        public bool QHoldMine => FrameOn && isActiveAndEnabled && HammerInHand;
        // Q is shared with the pack: a tap puts one down as today; a hold with the hammer in the hand opens the menu of pieces
        // (and the pack then drops no armful). The menu opens a little before the pack's own hold would act.
        static float MenuHoldS => Mathf.Min(HammerSettings.Live.menuHoldS, GE.Survival.FireScene.ArmfulSettings.Live.allHoldS * 0.8f);
        public bool QClaims => FrameOn && isActiveAndEnabled && HammerInHand && (menuOpen || (menuDownAt >= 0f && Time.unscaledTime - menuDownAt >= MenuHoldS));
        /// <summary>The id a bench owner gives its piece in BuildExtras: while it is in the list the by-hand BENCH row is hidden</summary>
        public static string BenchId = "bench";
        public bool BenchIsPiece { get { if (!FrameOn) return false; foreach (var x in BuildExtras.All) if (x != null && x.Id == BenchId) return true; return false; } }

        // ---------------- the menu (STAND-IN key: B; the pack reads Q with no claim) ----------------
        public static Key MenuKey = Key.Q; // home's yes of 31 Dec (it was B as a stand-in)
        public static readonly string[] MenuFamilies = { "frame", "walls", "floors", "camp" };
        public static bool GateMenu; // the gate's press: opens it, or closes it with no pick
        bool menuOpen, menuByGate; float menuDownAt = -1f; Piece menuHover = Piece.None; IBuildExtra menuHoverX;
        public bool MenuOpen => menuOpen; public int MenuOpens, MenuPicks;
        /// <summary>The menu column of a piece: its row's family (pieces.csv); today's pieces with no row: the slabs frame, the ammo box camp</summary>
        public string FamilyOf(Piece p) { var r = Row(p); return r != null ? r.Text("family") : p == Piece.Slab || p == Piece.BigSlab ? "frame" : p == Piece.Floor ? "floors" : p == Piece.Box ? "camp" : "walls"; }
        public List<Piece> MenuColumn(string family) { var l = new List<Piece>(); foreach (var p in HammerOrder) if (FamilyOf(p) == family) l.Add(p); return l; }
        void MenuKeys(Keyboard kb, bool locked)
        {
            var mk = kb != null ? kb[MenuKey] : null; bool down = mk != null && mk.isPressed;
            if (GateMenu) { GateMenu = false; if (menuOpen) CloseMenu(Piece.None); else OpenMenu(); }
            if (!menuOpen)
            {
                if (mk != null && mk.wasPressedThisFrame && locked) menuDownAt = Time.unscaledTime;
                if (!down) menuDownAt = -1f;
                else if (menuDownAt >= 0f && Time.unscaledTime - menuDownAt >= MenuHoldS) OpenMenu(false);
            }
            else if (!menuByGate && !menuSticky && !down) { if (menuHoverX != null) MenuPick(menuHoverX); else CloseMenu(menuHover); } // let go over a piece: that piece
        }
        // PLAY-FIX-1 (6), the director 31 Dec: "can we 1 tap right click to open build menu ?" With the hammer in the hand a TAP of the right mouse button (let go
        // within grid.take_hold_s) opens the menu, and it stays up: a click on a piece picks it; right mouse, the menu key or Esc shuts it. The right button's job
        // of before, take the aimed piece back, is now the button HELD for grid.take_hold_s (one piece a hold). Holding Q is still the menu's other way.
        // With a weapon out (LoopModes.WeaponOut) the right button is not read here for the menu: it is the aim's, and it takes back at once as before.
        bool menuSticky, rmbTook; float rmbDownAt = -1f; public int MenuTaps { get; private set; }
        /// <summary>The check's tap of the right mouse button (the real button is read in RightMouse)</summary>
        public void GateTapMenu() { if (!menuOpen) OpenMenuTap(); }
        void OpenMenuTap() { OpenMenu(false); if (menuOpen) { menuSticky = true; MenuTaps++; } }
        // true: the right button was held long enough to take a piece back, once a hold. A tap opens the menu instead
        bool RightMouse(Mouse ms, bool locked)
        {
            if (ms == null) return false;
            if (LoopModes.WeaponOut) { rmbDownAt = -1f; return ms.rightButton.wasPressedThisFrame && locked; }
            if (ms.rightButton.wasPressedThisFrame && locked) { rmbDownAt = Time.unscaledTime; rmbTook = false; }
            if (rmbDownAt < 0f) return false; float held = Time.unscaledTime - rmbDownAt, tap = Mathf.Max(0.05f, HammerSettings.Live.takeHoldS);
            if (!ms.rightButton.isPressed) { rmbDownAt = -1f; if (!rmbTook && held < tap && locked) OpenMenuTap(); return false; }
            if (!rmbTook && held >= tap) { rmbTook = true; return locked; }
            return false;
        }
        // the tap's menu is up: it shuts on right mouse, the menu key or Esc; true in the frame it shuts
        bool TapMenuKeys(Keyboard kb, Mouse ms)
        {
            if (!menuOpen || !menuSticky) return false;
            bool shut = (ms != null && ms.rightButton.wasPressedThisFrame) || (kb != null && (kb[MenuKey].wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame));
            if (shut) CloseMenu(Piece.None); return shut; // the press that shut it is spent: it is not read as a new tap
        }
        public void OpenMenu(bool byGate = true)
        {
            if (menuOpen || !HammerInHand) return;
            menuOpen = true; menuByGate = byGate; menuHover = Piece.None; menuHoverX = null; menuDownAt = -1f; MenuOpens++;
            if (!byGate) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        }
        public void CloseMenu(Piece pick)
        {
            if (!menuOpen) return; menuOpen = false; menuDownAt = -1f; menuSticky = false; rmbDownAt = -1f;
            if (!menuByGate && inv && !inv.PackShown) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
            if (pick != Piece.None) { Holding = pick; if (pick != Piece.Extra) extra = null; stairTurn = 0; MenuPicks++; SayPiece(); Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f); }
        }
        /// <summary>The piece picked in the open menu (a click, or the gate)</summary>
        public bool MenuPick(Piece p) { if (!menuOpen || System.Array.IndexOf(HammerOrder, p) < 0) return false; CloseMenu(p); return true; }
        /// <summary>A piece of another file picked in the open menu</summary>
        public bool MenuPick(IBuildExtra x) { if (!menuOpen || x == null || !BuildExtras.All.Contains(x)) return false; extra = x; extraTurn = 0; CloseMenu(Piece.Extra); return true; }
        void MenuGUI()
        {
            const float cw = 200f, rh = 44f, pad = 12f; int rows = 1; foreach (var f in MenuFamilies) rows = Mathf.Max(rows, MenuColumn(f).Count + MenuExtras(f).Count);
            float w = cw * MenuFamilies.Length + pad * 2f, h = pad * 2f + 32f + rows * (rh + 4f) + 24f; var r = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(r, GUIContent.none);
            var head = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            var btn = new GUIStyle(GUI.skin.button) { fontSize = 13, alignment = TextAnchor.MiddleLeft };
            var hover = Piece.None; IBuildExtra hoverX = null;
            for (int c = 0; c < MenuFamilies.Length; c++)
            {
                float x = r.x + pad + c * cw; GUI.Label(new Rect(x, r.y + pad, cw - 6f, 26f), MenuFamilies[c].ToUpperInvariant(), head);
                var col = MenuColumn(MenuFamilies[c]);
                for (int i = 0; i < col.Count; i++)
                {
                    var p = col[i]; var br = new Rect(x, r.y + pad + 32f + i * (rh + 4f), cw - 6f, rh); int n = NeedN(p), have = Have(Need(p));
                    var old = GUI.color; GUI.color = p == Holding ? new Color(0.75f, 1f, 0.75f) : have >= n ? Color.white : new Color(1f, 0.75f, 0.7f);
                    bool hit = GUI.Button(br, $"{Name(p)}\n{n} {PayWord(Need(p))}{(n == 1 ? "" : "s")}  (you have {have})", btn); GUI.color = old;
                    if (hit) { MenuPick(p); return; }
                    if (br.Contains(Event.current.mousePosition)) hover = p;
                }
                var xs = MenuExtras(MenuFamilies[c]); // the pieces of other files, after the builder's own
                for (int i = 0; i < xs.Count; i++)
                {
                    var x2 = xs[i]; var br = new Rect(x, r.y + pad + 32f + (col.Count + i) * (rh + 4f), cw - 6f, rh);
                    var old = GUI.color; GUI.color = Holding == Piece.Extra && extra == x2 ? new Color(0.75f, 1f, 0.75f) : Color.white;
                    bool hit = GUI.Button(br, $"{x2.Name}\n{x2.Cost}", btn); GUI.color = old;
                    if (hit) { MenuPick(x2); return; }
                    if (br.Contains(Event.current.mousePosition)) hoverX = x2;
                }
            }
            if (Event.current.type == EventType.Repaint) { menuHover = hover; menuHoverX = hoverX; }
            GUI.Label(new Rect(r.x + pad, r.yMax - pad - 20f, w - pad * 2f, 20f), $"let go of {MenuKey} over a piece, or click it");
        }

        // ---------------- paying from what lies near ----------------
        struct NearThing { public WoodPiece Wood; public ItemThing Item; public Vector3 At; public float D, Kg; }
        readonly Dictionary<string, List<NearThing>> nearOf = new Dictionary<string, List<NearThing>>(); float nearAt = -1f; ItemsRig itemsRig; float itemsTriedAt = -9f;
        public int PaidNear, NearMarked;
        public void NearForget() { nearOf.Clear(); }
        int Own(string id) => BuildSticks.Have(inv.Inv.CountOf(id), id == "stick" && HandStick() != null);
        // byKg (BuildPay): every free piece of the kind, a log too, with its weight; else only what one hand takes, as a set piece pays
        List<NearThing> NearList(string id, bool byKg = false)
        {
            string key = byKg ? id + " kg" : id;
            if (nearAt < 0f || Time.unscaledTime - nearAt > 0.2f) { nearOf.Clear(); nearAt = Time.unscaledTime; }
            if (nearOf.TryGetValue(key, out var l)) return l;
            nearOf[key] = l = new List<NearThing>(); float r = HammerSettings.Live.nearM;
            if (!FrameOn || r <= 0f || !rig || rig.W == null || one == null || one.Valley == null || !one.Valley.Player) return l;
            var me = Me; var me2 = new Vector2(me.x, me.z); if (!wood) wood = rig.GetComponent<LoopWood>();
            foreach (var p in rig.W.Pieces)
            {
                if (p == null || p.Held || p.Carried || p.Fixed || p == rig.Dragged || p.AnyHot || p.AllAsh || (byKg || id == "log" ? p.Kind != id && LoopInventory.IdOf(p) != id : LoopInventory.IdOf(p) != id)) continue; // never one in a fire or burnt out
                float d = Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), me2); if (d > r) continue;
                if (!byKg && id != "log" && (id == "stick" ? !BuildSticks.Counts(p, wood ? wood.BundleOf(p) : 1) : !inv.OneHand(p, out _))) continue;
                l.Add(new NearThing { Wood = p, At = p.Mid, D = d, Kg = p.Kg });
            }
            if (!itemsRig && Time.unscaledTime - itemsTriedAt > 2f) { itemsTriedAt = Time.unscaledTime; itemsRig = FindAnyObjectByType<ItemsRig>(); }
            if (itemsRig && itemsRig.Table != null) foreach (var t in itemsRig.InReach(me2, id, r))
            {
                if (!t || t.Row < 0 || t.Row >= itemsRig.Table.rows.Count) continue; var row = itemsRig.Table.rows[t.Row];
                if (LoopInventory.InvId(row) != id || (!byKg && Mathf.Max(1, row.count) != 1)) continue; // by count a thing that gives several at once is not paid with: none may be lost
                var at = t.transform.position; l.Add(new NearThing { Item = t, At = at, D = Vector2.Distance(new Vector2(at.x, at.z), me2), Kg = Mathf.Max(1, row.count) * KgOfOne(id) });
            }
            l.Sort((a, b) => a.D.CompareTo(b.D));
            return l;
        }
        /// <summary>Things of this kind lying within grid.near_m of him that a piece may be paid with (0 with the switch off)</summary>
        public int NearCount(string id) => FrameOn ? NearList(id).Count : 0;
        void TakeNear(string id, int n, List<object> took)
        {
            if (n <= 0) return;
            foreach (var t in new List<NearThing>(NearList(id)))
            {
                if (n <= 0) break; int c0 = took.Count; TakeThing(id, t, took); if (took.Count > c0) n--;
            }
            nearOf.Clear();
        }
        // one thing off the ground, for a cost
        void TakeThing(string id, NearThing t, List<object> took)
        {
            object o = null;
            if (t.Wood != null) { if (rig.W.Pieces.Remove(t.Wood)) o = t.Wood; }
            else if (t.Item) { var row = itemsRig.Table.rows[t.Item.Row]; if (itemsRig.Take(t.Item)) { itemsRig.Pack.Use(ItemsPack.Into(row), Mathf.Max(1, row.count)); Loose.Remove(t.Item); o = id; } } // the pack carries a land thing as its id
            if (o != null) { took.Add(o); PaidNear++; }
        }
        /// <summary>Where the piece's cost comes from, for the line by the ghost</summary>
        public string PayLine(Piece p)
        {
            string id = Need(p); int n = NeedN(p), own = Own(id), near = NearCount(id); string ids = n == 1 ? id : id + "s";
            return own >= n ? $"{n} {ids} from the pack (you have {own})" : own + near >= n ? $"{n} {ids}: {own} from the pack, {n - own} from the ground near you" : $"{n} {ids}: you have {own}, {near} lie within {HammerSettings.Live.nearM:0} m";
        }
        public int HaveOf(string id) => Have(id);
        /// <summary>The gate's hand: the cost of a piece paid as a set piece pays it; the things taken</summary>
        public List<object> PayNow(Piece p) => Have(Need(p)) < NeedN(p) ? null : Pay(Need(p), NeedN(p));
        readonly List<Transform> nearMarks = new List<Transform>();
        void NearMarksTick()
        {
            int k = 0;
            if (FrameOn && Holding != Piece.None && Holding != Piece.Extra && !menuOpen && root)
            {
                string id = Need(Holding); int lack = NeedN(Holding) - Own(id);
                if (lack > 0 && NearCount(id) >= lack) foreach (var t in NearList(id))
                {
                    if (k >= lack) break;
                    if (k >= nearMarks.Count)
                    {
                        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name = "near mark (BUILD-1 stand-in)"; Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(root, false); go.transform.localScale = new Vector3(0.5f, 0.01f, 0.5f);
                        var mr = go.GetComponent<MeshRenderer>(); mr.sharedMaterial = ghostOk; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; nearMarks.Add(go.transform);
                    }
                    var at = t.At; at.y = G(at.x, at.z) + 0.03f; nearMarks[k].position = at; if (!nearMarks[k].gameObject.activeSelf) nearMarks[k].gameObject.SetActive(true); k++;
                }
            }
            for (int i = k; i < nearMarks.Count; i++) if (nearMarks[i] && nearMarks[i].gameObject.activeSelf) nearMarks[i].gameObject.SetActive(false);
            NearMarked = k;
        }

        // ---------------- the health line ----------------
        public string HealthLineOf(GridWall w)
        {
            if (!ByHealth(w)) return ""; var p = PieceOf(w); int cost = NeedN(p); string need = Need(p);
            if (w.Stage >= 3) return $"{Name(p)}: broken   right mouse: clear it";
            return $"{Name(p)}: {w.Hp:0} of {w.MaxHp:0} health, holds {BackOf(w)} of {cost} {need}s{(w.Hp < w.MaxHp ? "   hold F: mend" : "")}";
        }
        /// <summary>The piece under the crosshair while the hammer is in the hand, or ""</summary>
        public string HealthLine => FrameOn && HammerInHand && !menuOpen ? HealthLineOf(AimedNow) : "";
    }
}
