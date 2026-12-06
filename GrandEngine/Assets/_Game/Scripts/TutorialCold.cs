using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The COLD steps C1-C4 (reports/explore/Systems - Tutorial COLD step v01.md) and the clips hint (Lead 12-06), placed per
    // reports/explore/ui/UI - Tutorial lines build sheet v01.md. Event steps like 13: outside the fixed line, on the first real loss.
    //   C1 first COLD after step 7:  title "The fire is out" (it IS the first ENGINE STALLED flash), objective "Crank the Engine awake"
    //                                until a ship refills the ring.
    //   C2 hint once: COLD, outside the ring, 12 hp lost to the cold.        C3 hint once: COLD, the falling edge freezes a building.
    //   C4 first full freeze:        title "ENGINE FROZEN" (the first ENGINE FROZEN flash, same words), objective "Bring coal to the fire"
    //                                (no count: the freeze pips count it) until the jump start ships.
    //   clips hint once: the gun is empty with no clips carried; skipped if a clip was ever crafted.
    // Titles and objectives wait while the rev view is open, and while a raider is within 20 m (max 10 s). The ring never waits.
    // Logged tut_cold_c1..c4 (what = due / show / done / skip) with the sim time, for the PC1 bot.
    public static partial class Tutorial
    {
        static int c1, c4;                // 0 not yet, 1 due (waiting to show), 2 running, 3 done
        static float dueT, scanT, hintWait;
        static Building c3B;              // the building C3 points at
        static readonly HashSet<Building> frozenAtC1 = new HashSet<Building>();
        static string titleDue; static Color titleCol;
        public static string HintId = "";
        public static readonly Color CTitleIce = new Color(0x78 / 255f, 0xB4 / 255f, 0xEB / 255f), CTitleFrost = new Color(0xF0 / 255f, 0xF6 / 255f, 1f);
        public const string TitleC1 = "The fire is out", TitleC4 = Hud.FlashFrozen; // Lead 12-06: one text for the full freeze (was "Everything froze")
        public const float PillHold = 8f, PillIn = 0.3f, PillOut = 0.5f;

        // the objective while a COLD step runs ("" = none): it replaces Stage + bar
        public static string ColdLine => !Active ? "" : c4 == 2 ? C4Line : c1 == 2 ? "Crank the Engine awake" : "";
        // audit B3: C4's line moves on with the player: coal in -> crank, caught -> ship
        static bool c4Caught;
        static string C4Line => c4Caught ? "Ship a burn to warm the ring" : CoalIn ? "Crank the Engine awake" : "Bring coal to the fire";
        // Systems cold sheet: a frozen Engine with under ignite_min_load (8) coal in the chamber = bring coal; the coal is there = crank.
        // (Was ZeroNeed == 0, which is also 0 when the ring isn't frozen or there is no engine: it said "crank" with no coal in.)
        static bool CoalIn => EngineCore.I && EngineCore.I.Count > 0 && EngineCore.I.Count >= Knobs.GetI("ignite_min_load", 8);
        // the HUD takes a step title once; it shows in the flash slot
        public static bool TakeTitle(out string t, out Color c) { t = titleDue; c = titleCol; titleDue = null; return t != null; }
        // the first ENGINE STALLED / FROZEN flash belongs to the step title while it waits: never both
        public static bool OwnsFlash(string f) => Active && ((f == Hud.FlashStalled || f == Hud.FlashCold) && c1 == 1 || f == Hud.FlashFrozen && c4 == 1);
        // the hints that sit on the bottom-centre pill (UI sheet: hold until done, max 8 s)
        public static bool IsPill(string id) => id == "cold_warmth" || id == "cold_frost" || id == "clips";
        public static float HintAlpha => !IsPill(HintId) || HintNow == "" ? 1f : Mathf.Min(Mathf.Clamp01((PillHold + PillOut - hintLeft) / PillIn), Mathf.Clamp01(hintLeft / PillOut));

        static void ColdReset() { c1 = c4 = 0; c4Caught = false; dueT = scanT = hintWait = 0f; c3B = null; frozenAtC1.Clear(); titleDue = null; HintId = ""; }
        static bool PastStep(int id) => LineDone || steps[Cur].id > id;
        static void ColdLog(string step, string what) => Telemetry.Log("tut_cold_" + step, "what", what, "t", Mathf.Round(Sim.Time * 10f) / 10f);
        static bool ColdNow => Power.RingOn && (Power.NeedShip || Power.FireOut);

        static void ColdEvent(string ev)
        {
            if (ev == "cold_start" && c1 == 0 && PastStep(7))
            {
                c1 = 1; dueT = 0f; ColdLog("c1", "due");
                frozenAtC1.Clear(); foreach (var b in Grid.all) if (!b.wrecked && Power.Needs(b) && Power.At(b) <= 0f) frozenAtC1.Add(b);
            }
            if (ev == "ring_zero" && c4 == 0)
            {
                c4 = 1; dueT = 0f; ColdLog("c4", "due");
                if (c1 == 1) { c1 = 2; ColdLog("c1", "skip"); } // C4's title takes the slot; C1 still ends on the ship
            }
            if (ev == "jump_start") // audit B3: the catch ends C1; C4 waits for the ship
            {
                if (c1 == 1 || c1 == 2) { c1 = 3; ColdLog("c1", "done"); }
                if (c4 == 1 || c4 == 2) c4Caught = true;
            }
            if (ev == "ring_ship") // a ship refills the ring. From zero it needs ignite_min_load coal first, so C4's "8 coal + a ship" is this ship
            {
                if (c4 == 1 || c4 == 2) { c4 = 3; ColdLog("c4", "done"); }
                if (c1 == 1 || c1 == 2) { c1 = 3; ColdLog("c1", "done"); }
            }
        }

        static void ColdTick(float dt)
        {
            // a title due waits for the rev view to close, and for raiders within 20 m (10 s at most)
            if (c1 == 1 || c4 == 1)
            {
                dueT += dt;
                if (!RevScreen.On && (dueT >= Kn("tut_raid_wait_s", 10f) || !RaiderNear()))
                {
                    if (c4 == 1) { c4 = 2; titleDue = TitleC4; titleCol = CTitleFrost; ColdLog("c4", "show"); }
                    else { c1 = 2; titleDue = TitleC1; titleCol = CTitleIce; ColdLog("c1", "show"); }
                }
            }
            bool cold = ColdNow;
            // C2: outside the ring while COLD, 12 hp lost to it
            if (c1 == 2 && cold && !Shown("cold_warmth"))
            {
                var p = Players.Get(0);
                if (p.coldTaken >= Kn("tut_cold_hp", 12f)) { Hint("cold_warmth"); ColdLog("c2", "due"); }
            }
            // C3: the falling edge freezes the first building (one that ran when the COLD began)
            if (c1 == 2 && cold && c3B == null && !Shown("cold_frost") && (scanT -= dt) <= 0f)
            {
                scanT = 0.5f;
                foreach (var b in Grid.all)
                    if (!b.wrecked && Power.Needs(b) && !frozenAtC1.Contains(b) && Power.At(b) <= 0f) { c3B = b; Hint("cold_frost"); ColdLog("c3", "due"); break; }
            }
            // the clips hint: the gun is empty and no clips are carried
            if (!Shown("clips") && Fight.Dry)
            {
                if (N("clip_craft") > 0 || N("clip_made") > 0) { shown.Add("clips"); Telemetry.Log("hint_skipped", "id", "clips"); }
                else Hint("clips");
            }
        }

        // a pill hint is done (it fades out early)
        static bool PillDone(string id)
        {
            switch (id)
            {
                case "cold_warmth": return !ColdNow || !Players.OutInTheCold(0);
                case "cold_frost": return c3B == null || c3B.wrecked || Power.At(c3B) > 0f;
                case "clips": return !Fight.Dry || N("clip_craft") > 0;
            }
            return false;
        }
        // a pill waits behind a title, the rev view, and raiders within 20 m (10 s at most)
        static bool PillHeld(float dt)
        {
            if (Hud.TitleUp || RevScreen.On) return true;
            if (RaiderNear()) { hintWait += dt; return hintWait < Kn("tut_raid_wait_s", 10f); }
            hintWait = 0f; return false;
        }
        // hidden (and its clock paused) under a key prompt, a title or the rev view
        static bool PillHidden => Hud.PromptUp || Hud.TitleUp || RevScreen.On || Hud.WindowOpen;

        static bool RaiderNear()
        {
            var en = Engineer.I; if (!en) return false;
            var p = en.transform.position; float r2 = 20f * 20f;
            foreach (var g in Gleaner.All) if (g && (g.transform.position - p).sqrMagnitude < r2) return true;
            foreach (var r in Raider.All) if (r != null && !r.dead && (r.pos - p).sqrMagnitude < r2) return true;
            return false;
        }

        // tests: the tutorial on with its line past step 7, nothing else set up (no world, no pile); off clears it all again
        public static void ColdForTest(bool on)
        {
            count.Clear(); shown.Clear(); queue.Clear(); HintNow = ""; HintId = ""; hintLeft = 0f; ColdReset();
            Active = on; if (!on) return;
            Load(); Cur = 0; while (!LineDone && steps[Cur].id <= 7) Cur++;
        }

        // the hint clock (from Tick): one at a time, the first queued first
        static void HintClock(float dt)
        {
            bool pill = IsPill(HintId);
            if (hintLeft > 0f)
            {
                if (!(pill && PillHidden)) hintLeft -= dt;
                if (pill && hintLeft > PillOut && PillDone(HintId)) hintLeft = PillOut;
                if (hintLeft <= 0f) { HintNow = ""; HintId = ""; }
            }
            if (hintLeft > 0f || queue.Count == 0) return;
            if (IsPill(queue.Peek().id) && PillHeld(dt)) return;
            var h = queue.Dequeue();
            if (IsPill(h.id) && PillDone(h.id)) { Telemetry.Log("hint_skipped", "id", h.id); return; }
            HintNow = h.text; HintId = h.id;
            hintLeft = IsPill(h.id) ? PillHold + PillOut : Hud.HintTime(h.text); // HUD v1: 1.5 s + 0.3 s a word, at least 3 s
            Telemetry.Log("hint", "id", h.id);
        }
    }
}
