using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Frame;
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
    // The mending numbers are rows of numbers.csv (grid.mend_hp, grid.mend_s).
    public sealed class HammerSettings
    {
        public static readonly HammerSettings Live = new HammerSettings();
        public float mendHp = 6f, mendS = 0.6f;
    }
    static class HammerSheetRows
    {
        static void Rows()
        {
            Where<HammerSettings>(Live);
            H<HammerSettings>("grid.mend_hp", s => s.mendHp, (s, v) => s.mendHp = v);
            H<HammerSettings>("grid.mend_s", s => s.mendS, (s, v) => s.mendS = v);
        }
        static IEnumerable<HammerSettings> Live() { yield return HammerSettings.Live; }
    }

    public sealed partial class GridBuild
    {
        public const string HammerId = "hammer";
        public bool HammerInHand { get { var b = inv ? inv.Inv : null; return b != null && b.Selected >= 0 && b.Selected < b.Slots.Length && !b.Slots[b.Selected].Empty && b.Slots[b.Selected].Id == HammerId; } }
        public int Hammers => inv && inv.Inv != null ? inv.Inv.CountOf(HammerId) : 0;
        public int HammersMade, MendHits, MendPaid, TakenBack, TakenLost; public string LastMend = "";
        public static bool GateNext, GatePrev, GateMend; // the gate's presses
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetHammerGate() { GateNext = GatePrev = GateMend = false; }
        Piece lastHeld; float mendT;
        static readonly Piece[] hammerOrder = { Piece.Slab, Piece.Wall, Piece.Floor, Piece.Stair, Piece.Box, Piece.BigSlab }; // today's pieces, in today's order

        void KeysFrame(Keyboard kb, Mouse ms, bool locked)
        {
            bool b = GateB || (kb != null && kb.bKey.wasPressedThisFrame && locked); GateB = false;
            if (!HammerInHand)
            {
                if (Holding != Piece.None) { lastHeld = Holding; Holding = Piece.None; Say("the hammer is out of the hand: build mode off"); }
                if (b) { if (Hammers > 0) Say("take the hammer in the hand to build (its place on the bar)"); else MakeHammer(); }
                GateLeft = GateRight = GateTurn = GateNext = GatePrev = GateMend = false; mendT = 0f; return;
            }
            if (Holding == Piece.None) { Holding = lastHeld != Piece.None ? lastHeld : Slabs.Count == 0 ? Piece.Slab : Piece.Wall; stairTurn = 0; SayPiece(); }
            float wheel = ms != null && locked ? ms.scroll.ReadValue().y : 0f;
            if (GateNext || wheel < 0f) { GateNext = false; Step(1); } else if (GatePrev || wheel > 0f) { GatePrev = false; Step(-1); }
            if (Holding == Piece.Stair && (GateTurn || (kb != null && kb.rKey.wasPressedThisFrame && locked))) { GateTurn = false; stairTurn = (stairTurn + 1) % 4; StairTurns++; Sfx.Play("pickup_rustle", Me, 0.2f, 1.5f); }
            if (GateLeft || (ms != null && ms.leftButton.wasPressedThisFrame && locked)) { GateLeft = false; Left(); }
            if (GateRight || (ms != null && ms.rightButton.wasPressedThisFrame && locked)) { GateRight = false; Right(); }
            MendTick(GateMend || (kb != null && kb.fKey.isPressed && locked));
        }
        public void Step(int by)
        {
            int i = System.Array.IndexOf(hammerOrder, Holding); if (i < 0) i = 0;
            Holding = hammerOrder[((i + by) % hammerOrder.Length + hammerOrder.Length) % hammerOrder.Length]; stairTurn = 0; SayPiece(); Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f);
        }
        void SayPiece() => Say($"build: {Name(Holding)} ({Cost(Holding)})   left mouse: set   right mouse: take down   hold F: mend{(Holding == Piece.Stair ? "   R: turn" : "")}   wheel: next piece");
        string HintFrame()
        {
            if (Holding != Piece.None) return $"BUILD {Name(Holding)}: wheel: next piece   left mouse: set   right mouse: take down   hold F: mend{(Holding == Piece.Stair ? "   R: turn" : "")}";
            var h = hintPrev?.Invoke(); return (string.IsNullOrEmpty(h) ? "" : h + "    ") + (Hammers > 0 ? "hammer in the hand: build" : $"B: make a hammer ({HammerCost()})");
        }

        // ---------------- the hammer itself (STAND-IN: by B, until the pack's make window gives things) ----------------
        static List<(string id, int n)> HammerParts()
        {
            var l = new List<(string, int)>(); var t = TableReader.Get("recipes"); var row = t != null ? t[HammerId] : null; if (row == null) return null;
            foreach (var part in row.Text("parts").Split(';')) { var kv = part.Split(':'); if (kv.Length == 2 && int.TryParse(kv[1], out int n) && n > 0) l.Add((kv[0].Trim(), n)); }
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
            HammersMade++; Say("made a hammer: take it in the hand to build (its place on the bar)"); Sfx.Play("stone_clack", Me, 0.5f); Debug.Log($"GRID hammer made ({HammerCost()}); hammers in the pack {Hammers}");
            return true;
        }

        // ---------------- take-down and mending by the piece's health ----------------
        static bool ByHealth(GridWall w) => FrameOn && w != null && w.S != null && w.S.Frame;
        /// <summary>What a piece of a frame build gives when it is taken down: what it still holds</summary>
        public int BackOf(GridWall w) { var p = w.Stair ? Piece.Stair : Piece.Wall; return HammerRule.Back(NeedN(p), w.Hp, w.MaxHp); }
        /// <summary>Its materials into the pack, as many as it still holds. The caller takes the piece away</summary>
        public void GiveBack(GridWall w)
        {
            var p = w.Stair ? Piece.Stair : Piece.Wall; int cost = NeedN(p), n = BackOf(w); string need = Need(p);
            paid.TryGetValue(w, out var l); paid.Remove(w);
            for (int i = 0; i < n; i++) inv.Inv.Add(need, l != null && i < l.Count ? l[i] : need == "stick" ? (object)rig.W.MakeOf("stick", 3f, 0.9f, 0f, Me, Me + Vector3.right) : null);
            TakenBack += n; TakenLost += Mathf.Max(0, cost - n); LastMend = $"taken down at {w.Hp:0} of {w.MaxHp:0} health: {n} of {cost} {need}s back";
        }
        void MendTick(bool hold)
        {
            var w = hold ? AimedWall() : null;
            if (!ByHealth(w) || w.Stage >= 3 || w.Hp >= w.MaxHp) { mendT = 0f; return; }
            LoopInventory.FActedFrame = Time.frameCount; // this F is the hammer's
            if ((mendT += Time.deltaTime) < HammerSettings.Live.mendS) return;
            mendT = 0f; MendHit(w);
        }
        /// <summary>One hit of mending on this piece. False: nothing to mend, or the next line needs a material he has not got</summary>
        public bool MendHit(GridWall w)
        {
            if (!ByHealth(w) || w.Stage >= 3 || w.Hp >= w.MaxHp) return false;
            var p = w.Stair ? Piece.Stair : Piece.Wall; int cost = NeedN(p); string need = Need(p);
            float hp = HammerRule.Mend(cost, w.Hp, w.MaxHp, HammerSettings.Live.mendHp, Have(need), out int pay);
            if (hp <= w.Hp + 1e-4f) { LastMend = $"mending stops at {w.Hp:0} of {w.MaxHp:0}: the next part needs 1 {need}"; Refuse(LastMend); return false; }
            if (pay > 0) { var took = Pay(need, pay); if (!paid.TryGetValue(w, out var l)) paid[w] = l = new List<object>(); l.AddRange(took); MendPaid += pay; }
            w.Restore(hp); MendHits++; LastMend = $"mended to {hp:0} of {w.MaxHp:0}{(pay > 0 ? $", {pay} {need} taken" : "")}"; Say(LastMend); Sfx.Play("log_drop_snow", w.Mid, 0.35f, 1.4f);
            return true;
        }
    }
}
