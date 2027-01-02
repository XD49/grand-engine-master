using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop
{
    // LOOP-D (first loop, step D; Lead 12-17): the inventory in play. 30 places, weightless (10 on the bar, keys 1-0; 20 in the
    // pack, B shows it). Only one-hand things: cold wood no longer than oneHandMaxLenM and no heavier than oneHandMaxKg (twigs,
    // sticks, light burnt pieces), and the ground things of ITEMS-1 (kindling, flake, cobble...) where the land has them. Logs and
    // big pieces stay hauled (the fire rig's hands and drag, unchanged).
    //   tap F: the aimed one-hand thing into the inventory (anything else: the fire rig's own F, the hands / drag / set down);
    //   hold F: every one-hand thing of that kind within gatherReachM;
    //   1-0: that bar place in the hand, ONE at a time (press it again: empty hands). After a throw (G) or a set-down (Q / F) the next
    //   comes up from the same place;
    //   death: the inventory is dropped where he fell (Night1's rule for carried things); R (a new run): it is emptied.
    // The fire rig's other keys run here too (its own key reader is off, so F is ours): Q tap / hold, G, Tab, C (only with
    // matches), I, F3, H.
    [DefaultExecutionOrder(9000)]
    public sealed partial class LoopInventory : MonoBehaviour
    {
        public LoopSettings settings;
        public Inv Inv { get; private set; }
        public WoodPiece FromBar { get; private set; }   // the piece in the hand that came from the bar
        public bool PackShown;
        public string LastSay = "";
        public int Stored, Gathered, CameUp;              // counts for the gate

        WoodFireRig rig; LoopRig loop; NightScene ns; ColdBody cold; OneRig one; ItemsRig items; LoopCraft craft; LoopHaul haul;
        WoodPiece upNext; int upWait; float fDownAt = -1f, qDownAt = -1f; bool fHeld, qHeld, fDid; int dipRef0; int deaths0 = -1, restarts0 = -1;
        Vector3 lastAlive; int pickA = -1; bool wasDying;

        public bool Ready => Inv != null && rig && rig.Ready && one != null && one.Valley != null && one.Valley.Player != null;

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); loop = GetComponent<LoopRig>(); craft = GetComponent<LoopCraft>(); haul = GetComponent<LoopHaul>(); ns = GetComponent<NightScene>(); cold = GetComponent<ColdBody>(); one = FindAnyObjectByType<OneRig>(); }
            if (!haul) haul = GetComponent<LoopHaul>(); // LoopRig adds it at run time where a scene has none
            if (!settings || !rig || !rig.Ready || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (Inv == null) { Inv = new Inv(settings.barSlots, settings.packSlots) { StackOf = StackOf }; Inv.Selected = -1; }
            if (WornGear.ByHand) (worn ??= new WornLife(this, GE.Survival.Core.SaveParts.Me)).Tick(); // WORN-BY-HAND-1
            else if (worn != null) { worn.End(); worn = null; }
            PackSave.Hook(this); // PACK-SAVE-1: the pack's block of the save (save.carried off: nothing)
            Inv.PackFirst = PackFirst.On; // PACK-FIRST-1: this player's pack follows the switch, also when the sheet is read again
            if (!startGiven) { startGiven = true; GiveMatches(settings.startMatches); } // CAMP-ANYWHERE-1: the start kit's matches, in the pack
            rig.Matches = Inv.CountOf(Match); Flare();
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            rig.InputOn = false; // F is ours; the rest of its keys are read below
            Life();
            if (loop && loop.RunOver) return;
            Keys();
            BarHand(); Grace();
        }

        // Systems' one table of weights and stacks (Inventory/Resources/CarrySettings.asset) says how many of a kind one place holds; a kind it has no row for: the loop's own numbers
        GE.Survival.Inventory.CarrySettings table;
        int StackOf(string id)
        {
            if (!table) table = Resources.Load<GE.Survival.Inventory.CarrySettings>("CarrySettings");
            int n = table ? table.StackOf(id) : 0;
            return n > 0 ? n : OwnStack(id);
        }
        int OwnStack(string id) => id == Match ? settings.stackMatches : id == "axe" || id == "core" ? 1 : id == "twig" ? settings.stackTwig : id == "stick" ? (WoodRules ? settings.stackStickBuild : settings.stackStick) : id == "kindling" ? settings.stackKindling : settings.stackOther;

        // ---------------- what fits ----------------
        public bool OneHand(WoodPiece p, out string why)
        {
            why = "";
            if (p == null) { why = "nothing under the crosshair"; return false; }
            if (p.Held || p.Carried) { why = $"the {p.Name} is in the hands"; return false; }
            if (p.AnyHot) { why = $"the {p.Name} is burning: no fire in the pack"; return false; }
            if (p.AllAsh) { why = "ash"; return false; }
            if (p.Stone || p.Kind == "plank") { why = $"the {p.Name} is hauled, never in the pack"; return false; } // HAUL-WEIGHT-1
            if (WoodRules && p.Kind == "stick" && TryGetComponent<LoopWood>(out var lw) && lw.BundleOf(p) > 1) { why = $"a {p.Name} is carried in the arms, not the pack"; return false; } // BUILD-PLAY-1 note 4
            if (WoodRules && (p.Kind == "round" || p.Kind == "log" || p.Kind == "trunk")) { why = $"a {p.Name} is hauled, never in the pack (split a log at its end into sticks)"; return false; } // BUILD-PLAY-1 rule 2 (the closing paren above)
            if (LogSplitRules.NoLogInPack && LogSplitRules.IsLog(p)) { why = $"a {p.Name} is carried in the arms, never in the pack"; return false; } // WOOD-SPLIT-1 (wood.no_log_in_pack)
            if (p.Len > settings.oneHandMaxLenM) { why = $"the {p.Name} is too long for one hand ({p.Len:0.0} m): haul it"; return false; }
            // ONE-WEIGHT-1: the fire's wood and water with the switch on too. As drawn, a snow-soaked stick (water over a third of its wood)
            // would pass 1.5 kg and be refused, while the pack counts every stick the same (things.csv); which pieces go in stays as today.
            if (ArmfulSettings.FireKg(p) > settings.oneHandMaxKg) { why = $"the {p.Name} is too heavy for one hand ({ArmfulSettings.FireKg(p):0.0} kg): haul it"; return false; }
            return true;
        }
        // F-CLAIM (Lead 12-19, for Coder 4's buried box "hold F to dig"): an aimed object sets this; while it returns true, tap F
        // and hold-F (gather all, dip) do nothing here, so the object owns F
        public static System.Func<bool> FClaimed;
        // BUILD-1 (home's yes, 31 Dec), set only with grid.frame on. QClaimed: the hammer in his hand has taken this HOLD of Q for its menu of
        // pieces, so the hold does not put the armful down; a tap of Q still puts one down, and with the hammer away Q is as it was.
        // HandBenchHidden: the bench is a piece of the hammer now, so the by-hand BENCH row is not shown and makes nothing.
        public static System.Func<bool> QClaimed, QHoldOff, HandBenchHidden; // QHoldOff: while true the pack's own HOLD of Q does not count at all (the hammer is in his hand); a tap is as today
        static bool BenchHidden => HandBenchHidden != null && HandBenchHidden();
        // CORE-F-1 (Lead 12-27): the core he aims at within reach owns F: no bag, ammo case or soldier answers the same hold. Beside FClaimed,
        // not in its chain (the chain's owners put back what they found, so a claim hooked in later could be lost)
        public static System.Func<bool> CoreClaim { get => GE.Survival.Core.FKey.CoreClaim; set => GE.Survival.Core.FKey.CoreClaim = value; } public static bool CoreOwnsF => GE.Survival.Core.FKey.CoreOwns; // CORE-F-1c: the rule itself lives in Core/FKey, so the building frame can ask it too
        // CORE-F-1b (Lead 12-27): the thing under the crosshair wins over the core. What he can take or use besides the bag's own things (ammo case,
        // box, a place to search, a soldier) answers here: is it in his reach, with the aim line passing this near it (pad, m)?
        public static List<System.Func<Ray, float, bool>> CrossHas => GE.Survival.Core.FKey.CrossHas;
        public static bool Passes(Ray ray, Vector3 at, float within) => GE.Survival.Core.FKey.Passes(ray, at, within);
        public bool UnderCross(Ray ray, float pad, out string what)
        {
            what = ""; if (!Ready) return false;
            var a = rig.Aimed;
            if (a != null && rig.Dragged == null && (OneHand(a, out _) && Inv.HasRoom(IdOf(a)) || rig.CanTake(a, out _)))
            {
                WoodFire.Closest(ray.origin, ray.GetPoint(14f), a.A, a.B, out var c1, out var c2);
                if (Vector3.Distance(c1, c2) <= WoodFireRig.VisR(a) + pad) { what = a.Name; return true; }
            }
            var it = ItemAimed(out _);
            if (it) { var row = items.Table.rows[it.Row]; if (Inv.HasRoom(InvId(row)) && Passes(ray, it.transform.position, Mathf.Max(row.Size.x, row.Size.y, row.Size.z) * 0.5f * GE.Survival.Items.DropLook.Of(row).z + pad)) { what = InvId(row); return true; } }
            if (BundleAimed(out var b) && Passes(ray, b.Go.position, 0.2f + pad)) { what = "the bundle"; return true; }
            if (rig.DipAimed) { what = "the fire, for the stick in his hand"; return true; }
            if (craft && craft.BenchOnCrosshair(out _)) { what = "the bench"; return true; }
            if (craft && craft.PlacingBench) { what = "the bench he is setting down"; return true; } // F sets it, wherever he looks
            if (haul && haul.SledgeOnCross(ray, pad)) { what = "the sledge"; return true; }
            foreach (var f in CrossHas) if (f(ray, pad)) { what = "a case, a box, a place to search, a soldier or a building frame"; return true; }
            return false;
        }
        public static readonly List<System.Func<bool>> HoldAnswers = new List<System.Func<bool>>(); static bool HoldAnswered() { foreach (var f in HoldAnswers) if (f()) return true; return false; } // BOX-WORD-1 (Lead 12-27): something in reach answers a held F by itself (the sleeper's ammo box, a frozen soldier): the bag does not say "nothing under the crosshair" before it
        public static int FActedFrame { get => GE.Survival.Core.FKey.ActedFrame; set => GE.Survival.Core.FKey.ActedFrame = value; } // the last frame a hold or press of F did something (bag, rifle, case, soldier): that same hold never goes on to the core
        public static bool DigitsTaken; // GUN-PLAY-2: set by LoopGun (GunPlay): the number keys pick the weapon frame, not the bar
        public static bool WoodRules; // BUILD-PLAY-1: the director's wood rules on (LoopRig.buildPlayRules: the playground first, then Survival_Loop)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { WoodRules = OldBarSpawn = StillMode = false; StillCam = null; FClaimed = null; QClaimed = null; QHoldOff = null; HandBenchHidden = null; HoldAnswers.Clear(); } // AUDIT-STATICS-1: Play starts without a domain reload
        public static string IdOf(WoodPiece p) => WoodRules && p.Kind == "twig" ? "kindling" : p.Kind; // BUILD-PLAY-1: kindling by name (the piece stays a "twig" to the fire)

        // ---------------- keys ----------------
        void Keys()
        {
            var kb = Keyboard.current; if (kb == null) return;
            // F: tap = one into the inventory, hold = all of that kind in reach
            bool claimed = CoreOwnsF || (FClaimed != null && FClaimed());
            if (claimed) { if (fDownAt >= 0f) rig.DipStop(); fDownAt = -1f; fHeld = false; } // F-CLAIM: someone else owns F now
            else if (FPick.Down(this) && FActedFrame != Time.frameCount) { fDownAt = Time.time; fHeld = false; } // a press that just did something (a building frame filled) does nothing more in the bag
            if (FPick.Held(this) && fDownAt >= 0f && !fHeld && !(craft && craft.PlacingBench) && Time.time - fDownAt >= settings.holdFS) { fHeld = true; fDid = rig.Live != null && rig.DipStart(); if (!fDid && !(rig.Live != null && rig.DipRefused > dipRef0)) fDid = FPick.On ? HoldPicked() : (haul && haul.HoldTakeKey()) || GatherAll() > 0; dipRef0 = rig.DipRefused; } // FIX-PLAY 8: at a fire, a stick in the hand dips
            if (!FPick.Held(this)) fDid = false; if (fDid) FActedFrame = Time.frameCount; // it dips or took something (a hold that did nothing still goes on to the core)
            if (FPick.Up(this)) { if (fDownAt >= 0f && !fHeld) { if (FPick.On) TapPicked(); else TapF(); } fDownAt = -1f; rig.DipStop(); }
            // Q: tap one down, hold the armful (the fire rig's own timing)
            if (kb.qKey.wasPressedThisFrame) { qDownAt = Time.time; qHeld = false; }
            if (qDownAt >= 0f && !qHeld && QClaimed != null && QClaimed()) qHeld = true; // BUILD-1: this hold is the hammer's menu: no armful down, and no tap when he lets go
            if (kb.qKey.isPressed && qDownAt >= 0f && !qHeld && !(QHoldOff != null && QHoldOff()) && Time.time - qDownAt >= ArmfulSettings.Live.allHoldS && (rig.Hands.Count > 0 || rig.Dragged != null)) { qHeld = true; if (!(haul && haul.HoldPutKey())) rig.QAll(); }
            if (kb.qKey.wasReleasedThisFrame) { if (qDownAt >= 0f && !qHeld && !(haul && haul.PutKey()) && !PutStone()) rig.QTap(); qDownAt = -1f; }
            if (kb.gKey.wasPressedThisFrame) { int h0 = rig.Hands.Count; rig.ThrowTop(); if (rig.Hands.Count < h0) { LoopSound.VoicedFrame = Time.frameCount; LoopSound.Play(LoopSound.Throw, one.Valley.Player.transform.position + Vector3.up); } }
            if (kb.cKey.wasPressedThisFrame && Inv.CountOf(Match) > 0) StrikeMatch();
            if (GE.Survival.Core.OldHud.Tests && LoopModes.PackKey != Key.I && kb.iKey.wasPressedThisFrame) rig.DebugShown = !rig.DebugShown;
            if (GE.Survival.Core.OldHud.Tests && kb.f3Key.wasPressedThisFrame) one.Snow.InfoRowsShown = !one.Snow.InfoRowsShown;
            if (GE.Survival.Core.OldHud.Tests && kb.hKey.wasPressedThisFrame) { rig.FullHelp = !rig.FullHelp; if (one.Dig) one.Dig.HideHud = !rig.FullHelp; }
            // TIER-0 point 5: Tab opens and closes the pack (B no longer does; Tab no longer swaps the hold mode: the mover is picked by
            // the weight, and the hold bench keeps its own debug override, F3 then Tab, there only)
            // MODES-1: with play.two_modes on Tab is the mode and the pack is on E (PLAY-FIX-1; I before); LoopModes has the keys
            if (kb[LoopModes.PackKey].wasPressedThisFrame) { PackShown = !PackShown; pickA = -1; Cursor.lockState = PackShown ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = PackShown; }
            if (!DigitsTaken) for (int i = 0; i < Mathf.Min(10, Inv.BarSlots); i++) if (kb[DigitKey(i)].wasPressedThisFrame) Select(i); // GUN-PLAY-2: the weapon frames own 1-3 in GunPlay
            Wheel();
        }
        // WHEEL-BAR-1 (switch play.wheel_bar, off): the wheel steps the bar (LoopWheel says who reads it); the wood in the arms stays there
        float wheelAcc; GE.Survival.Loop.Grid.GridBuild wheelGrid;
        void Wheel()
        {
            int n = GE.Survival.Core.WheelGate.Bar(ref wheelAcc); if (n == 0) return; // the one place the wheel is read
            if (!wheelGrid) wheelGrid = FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>();
            var who = LoopWheel.Owner(this, wheelGrid); LoopWheel.LastOwner = who;
            int dir = n < 0 ? 1 : -1; // down is the next place, as the hammer's next piece
            for (int k = 0; k < Mathf.Abs(n); k++)
            {
                if (who == LoopWheel.Who.Bar) { int to = LoopWheel.Next(Inv.Selected, Mathf.Min(10, Inv.BarSlots), dir); if (to >= 0) { Select(to); LoopWheel.Steps++; } }
                else if (who == LoopWheel.Who.Weapons && ModeKeys.I) { ModeKeys.I.WeaponStep(dir); LoopWheel.WeaponSteps++; }
            }
        }
        static Key DigitKey(int i) => i == 9 ? Key.Digit0 : Key.Digit1 + i;

        public void TapF()
        {
            // F-TAKE-ONLY (director 12-19): F never lets go of, sets down or throws what is held; Q alone does (a dragged tree: Q)
            if (rig.Dragged != null) { NothingThere("Q lets the tree go"); return; }
            // LOOP-E first: setting the bench ghost, the bench looked at, a dropped bundle, an edge rock
            if (craft)
            {
                if (craft.PlacingBench) { craft.SetBench(); return; }
                if (craft.ListShown) { craft.ListShown = false; return; } // F closes the bench's list wherever he looks
                if (haul && haul.TapF()) return; // LOOP-F: the sledge (rope, a log laid on, one off)
                if (craft.BenchAimed() && BenchWins()) { craft.UseBench(); return; }
            }
            if (BundleAimed(out var bundle)) { TakeBundle(bundle); return; }
            var a = rig.Aimed; var it = ItemAimed(out float itemCost);
            // a ground thing of the land (ITEMS-1) wins when it is the nearer aim; wood is FireRig-scored by the fire rig's own aim
            if (it && (a == null || itemCost < WoodCost(a))) { StoreItem(it); return; }
            if (a != null && OneHand(a, out _) && Inv.HasRoom(IdOf(a)) && Store(a)) return;
            // what will not go into the pack (too thick, too long, burning, the pack full) the arms take, or the drag (the fire rig's own
            // F) — but only a take: with a piece in the hands its F set that piece down when nothing takeable was aimed (F-TAKE-ONLY)
            if (a == null) { NothingThere(""); return; }
            if (rig.Live != null)
            {
                if (a == rig.Live || rig.Hands.Contains(a) || a.Held) { NothingThere(""); return; }
                if (!rig.StackAimed) { rig.CanTake(a, out var why); NothingThere(string.IsNullOrEmpty(why) ? "" : why); return; }
            }
            rig.FTap();
        }

        // ---------------- LOOK-AT-1: F by the one pick (Core/FPick), with look.aim_outline on ----------------
        void OnEnable()
        {
            FPick.Register(this, Offers);
            FPick.Fallback(this);
            FPick.Lays["wood"] = at => LayWood("stick", 0.5f, 0.1f, at);
            FPick.Lays["heavy log"] = at => LayWood("log", 1.6f, 0.2f, at);
            FPick.Lays["stone"] = LayStone;
            FPick.Lays["bundle"] = LayBundle;
            FPick.Lays["sledge"] = LaySledge;
            FPick.Lays["bench"] = LayBench;
        }

        // all that F could do for the pack now. It only asks
        void Offers(List<FPick.Offer> to)
        {
            if (!Ready || loop && loop.RunOver || CoreOwnsF || FClaimed != null && FClaimed()) return;
            if (rig.Dragged != null) { to.Add(Wood(rig.Dragged)); return; } // refused in words
            if (craft && (craft.PlacingBench || craft.ListShown)) { to.Add(new FPick.Offer { Kind = "bench", What = craft, Rule = FPick.Rule.Always }); return; }
            if (haul && haul.AnswersF)
            {
                // while the rope is in his hand every tap of the pack's is the sledge's, wherever he looks: no line then (the Lead's word)
                if (haul.Roped) { to.Add(new FPick.Offer { Kind = "sledge", What = haul.TheSledge, Rule = FPick.Rule.Last }); return; }
                to.Add(new FPick.Offer { Kind = "sledge", What = haul.TheSledge, Root = haul.TheSledge.Root });
            }
            if (craft && craft.BenchAimed()) to.Add(new FPick.Offer { Kind = "bench", What = craft.TheBench, Root = craft.TheBench.Root });
            if (BundleAimed(out var bundle)) to.Add(new FPick.Offer { Kind = "bundle", What = bundle, Root = bundle.Go });
            var it = ItemAimed(out _);
            if (it) to.Add(new FPick.Offer { Kind = "stone", What = it, Root = it.transform });
            var a = rig.Aimed;
            if (a != null && a != rig.Live && !rig.Hands.Contains(a) && !a.Held) to.Add(Wood(a));
            // F is down on one and the aim slid to its neighbour: the first is still the one he pressed on, while it lies in reach
            if (FPick.Pressed is WoodPiece w && w != a && !w.Held && rig.W.Pieces.Contains(w) && rig.Live != w && !rig.Hands.Contains(w) && InReachOf(w.Mid)) to.Add(Wood(w));
            if (FPick.Pressed is ItemThing t && t && t != it && InReachOf(t.transform.position)) to.Add(new FPick.Offer { Kind = "stone", What = t, Root = t.transform });
        }
        bool InReachOf(Vector3 at) => FPick.Held(this) && Vector2.Distance(Flat2(at), Flat2(one.Valley.Player.transform.position)) <= rig.pickReachM;
        static FPick.Offer Wood(WoodPiece p) => new FPick.Offer { Kind = "wood", What = p, A = p.A, B = p.B, R = WoodFireRig.VisR(p) };

        // a tap: the outlined thing and nothing else
        void TapPicked()
        {
            object what = FPick.Wins(this) ? FPick.What : null;
            if (what == null) { NothingThere(""); return; }
            WillAct.Did(WillAct.Key.F, this, what);
            if (what is LoopHaul.Sledge) haul.TapF();
            else if (what is LoopCraft.Bench) craft.UseBench();
            else if (what is LoopCraft) { if (craft.PlacingBench) craft.SetBench(); else craft.ListShown = false; }
            else if (what is Bundle b) TakeBundle(b);
            else if (what is ItemThing it) StoreItem(it);
            else if (what is WoodPiece p) TapWood(p);
        }
        void TapWood(WoodPiece p)
        {
            if (p == rig.Dragged) { NothingThere("Q lets the tree go"); return; }
            if (OneHand(p, out _) && Inv.HasRoom(IdOf(p)) && Store(p)) return;
            if (rig.Live != null && !rig.StackAimed) { rig.CanTake(p, out var why); NothingThere(string.IsNullOrEmpty(why) ? "" : why); return; }
            if (rig.Aimed == p) rig.FTap(); // the fire rig takes what it aims at itself
            else NothingThere("");
        }
        // a hold: the outlined thing, and with it the others of its kind in reach, as before
        bool HoldPicked()
        {
            object what = FPick.Wins(this) ? FPick.What : null;
            if (what is LoopHaul.Sledge || what is WoodPiece p && p.Stone && p == rig.Aimed)
            {
                if (!haul || !haul.HoldTakeKey()) return false;
            }
            else if (what is ItemThing it) { if (GatherItems(it) == 0) return false; }
            else if (what is WoodPiece w && w != rig.Dragged) { if (GatherWood(w) == 0) return false; }
            else return false;
            WillAct.Did(WillAct.Key.F, this, what);
            return true;
        }

        // ---- one of a kind for the check ----
        FPick.Laid LayWood(string kind, float len, float thick, Vector3 at)
        {
            var p = kind == "log" ? rig.W.MakeOf(kind, thick * 100f, len, 0.2f, at, at + Vector3.right * len) : rig.W.Make(kind, thick, at, at + Vector3.right * len);
            rig.W.Pieces.Add(p);
            // a log lies along his look: across it, two of them 0.8 m apart would lie on each other and roll
            rig.PlaceAt(p, at, kind == "log" ? one.Valley.Player.transform.forward : one.Valley.Player.transform.right);
            return new FPick.Laid
            {
                What = p,
                LookAt = () => p.Mid,
                State = () => $"{rig.W.Pieces.Contains(p)} {rig.Dragged == p} {p.Held} {rig.Live == p}",
                Away = () =>
                {
                    if (rig.Dragged == p || rig.Live == p) rig.QTap();
                    rig.W.Pieces.Remove(p);
                }
            };
        }
        FPick.Laid LaySledge(Vector3 at)
        {
            var s = haul.MakeSledge(at, one.Valley.Player.transform.eulerAngles.y + 90f);
            return new FPick.Laid { What = s, LookAt = () => s.At + Vector3.up * 0.2f, State = () => $"{s.Roped} {s.Load.Count}", Away = haul.ClearSledge };
        }
        // there is one bench in a world: it is brought, and taken 200 m off again
        FPick.Laid LayBench(Vector3 at)
        {
            if (craft.TheBench == null) craft.OfferBench(at, 0f);
            var b = craft.TheBench;
            b.Built = true;
            b.At = b.Root.position = at;
            return new FPick.Laid
            {
                What = b,
                LookAt = () => b.At + Vector3.up * 0.3f,
                State = () => craft.ListShown ? "its list is open" : "closed",
                Away = () =>
                {
                    craft.ListShown = false;
                    b.At = b.Root.position = at + Vector3.right * 200f;
                }
            };
        }
        static int laidStones;
        FPick.Laid LayStone(Vector3 at)
        {
            var it = items.SetByHand("cobble", at, 0f, 930000 + laidStones++);
            return new FPick.Laid { What = it, LookAt = () => it ? it.transform.position : at, State = () => it ? "lies" : "taken", Away = () => { if (it) Destroy(it.gameObject); } };
        }
        FPick.Laid LayBundle(Vector3 at)
        {
            MakeBundle(at, new List<object> { "cobble" });
            var b = Bundles[Bundles.Count - 1];
            return new FPick.Laid
            {
                What = b,
                LookAt = () => b.Go ? b.Go.position : at,
                State = () => Bundles.Contains(b) ? "lies" : "taken",
                Away = () =>
                {
                    if (b.Go) Destroy(b.Go.gameObject);
                    Bundles.Remove(b);
                }
            };
        }
        // F with nothing to take: a soft tick and a short line, the hands keep what they hold
        void NothingThere(string why)
        {
            Say(string.IsNullOrEmpty(why) ? "nothing there to take" : why);
            LoopSound.Play(LoopSound.Refused, one.Valley.Player.transform.position);
        }

        // FIX-PLAY 1 (director 12-17: a log put down by the bench could never be taken again): F takes what the crosshair is on.
        // The bench answers F when the crosshair is on it (and no wood is hit nearer) or when nothing else is
        // aimed; a piece, an item or a bundle the aim picks wins otherwise.
        public string BenchWhy = "";
        bool BenchWins()
        {
            bool on = craft.BenchOnCrosshair(out float benchD);
            var a = rig.Aimed; var fc = one.Valley.Camera;
            if (a != null && rig.AimedDirect && fc)
            {
                float woodD = Vector3.Dot(rig.AimPoint - fc.AimRay.origin, fc.AimRay.direction);
                bool byBench = Vector2.Distance(new Vector2(a.Mid.x, a.Mid.z), new Vector2(craft.TheBench.At.x, craft.TheBench.At.z)) < 1.0f; // against or under the bench: the bench never hides it
                if (!on || byBench || woodD < benchD + 0.3f) { BenchWhy = $"the crosshair is on wood ({woodD:0.00} m; the bench {benchD:0.00} m)"; return false; } // the bench wins only clearly in front of the piece
            }
            if (on) { BenchWhy = $"the crosshair is on the bench ({benchD:0.00} m)"; return true; }
            if (a != null || BundleAimed(out _) || ItemAimed(out _)) { BenchWhy = "something else is aimed"; return false; }
            BenchWhy = "nothing else aimed"; return true;
        }

        // ---------------- stones out with Q (director 12-17): like wood ----------------
        // a cobble on the bar in the hand (nothing else held): tap Q lays one where the crosshair points (within reach, never
        // under his feet) on the snow top, as a land thing again (F takes it back). Kept by ItemsRig's hand-set list.
        public static readonly string[] StoneIds = { "cobble" }; // TIER-0: no flake
        public int StonesDown { get; private set; }
        public ItemThing LastStone { get; private set; }
        public bool StoneInHand(out string id)
        {
            id = null; if (Inv.Selected < 0 || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return false;
            var s = Inv.Slots[Inv.Selected]; if (s.Empty) return false; id = s.Id; return System.Array.IndexOf(StoneIds, id) >= 0;
        }
        public bool PutStone()
        {
            if (OnePutDown.On) return LayHauled(); // HAUL-ONE-PUTDOWN-1: the one put-down path (ghost, reach, facing yaw)
            if (!items || items.Table == null || !StoneInHand(out var id)) return false;
            int row = items.Table.rows.FindIndex(r => r.id == id); if (row < 0) { Say($"no shape for a {id} (ItemTable)"); return true; }
            var pl = one.Valley.Player.transform; var me = pl.position; var d = rig.AimPoint - me; d.y = 0f;
            float reach = Mathf.Min(rig.pickReachM, settings ? settings.stoneDownM : 2f), near = 0.7f;
            if (d.sqrMagnitude < 1e-4f) { d = pl.forward; d.y = 0f; }
            float m = Mathf.Clamp(d.magnitude, near, reach); var at = me + d.normalized * m; float landY = one.Valley.Ground.SurfaceHeight(at.x, at.z), dropY = DropY(at); bool onTop = dropY > landY + 0.01f; /* FOUNDATION-1: a stone set down over a floor or a stone block lies on its top (the one rule) */ at.y = dropY + items.Table.rows[row].Size.y * 0.35f; // the pebble's sphere sits 0.2 of its height low (+0.15 so a big, tilted stone rests on the top: Coder 4 12-17)
            float yaw = Random.Range(0f, 360f); float dent = rig.StoneDent(at, items.Table.rows[row].Size, yaw); if (!onTop) at.y -= dent; // SNOW-MARK (Coder 4, Lead one-off 12-17): it sits in its dent
            Inv.TakeFrom(Inv.Selected); StonesDown++;
            LastStone = items.SetByHand(id, at, yaw, 100000 + StonesDown);
            Say($"{id} put down ({Inv.CountOf(id)} left)"); return true;
        }

        public bool Store(WoodPiece p)
        {
            if (!OneHand(p, out var why)) { Say(why); return false; }
            if (Inv.Add(IdOf(p), OneStick.Of(rig.W, p)) < 0) { Say("the inventory is full"); return false; } // WOOD-SPLIT-1: an odd stick is the standard one from here on
            rig.W.Pieces.Remove(p); Stored++; Say($"{p.Name} into the inventory ({Inv.CountOf(IdOf(p))})"); return true;
        }

        // hold F: every one-hand thing of the aimed kind within reach
        public int GatherAll()
        {
            var a = rig.Aimed; var it = ItemAimed(out float itemCost);
            if (it && (a == null || itemCost < WoodCost(a))) return GatherItems(it);
            if (a == null) { if (!HoldAnswered()) Say("nothing under the crosshair"); return 0; }
            return GatherWood(a);
        }
        int GatherItems(ItemThing it)
        {
                int n = 0; var id = InvId(items.Table.rows[it.Row]); var body = Flat2(one.Valley.Player.transform.position);
                foreach (var t in items.InReach(body, id, settings.gatherReachM)) { if (!Inv.HasRoom(id)) break; if (StoreItem(t, quiet: true)) n++; }
                Say(n > 0 ? $"took {n} {id}" : "nothing to take"); Gathered += n; return n;
        }
        int GatherWood(WoodPiece a)
        {
            int n = 0;
            if (!OneHand(a, out var why)) { Say(why); return 0; }
            string kind = a.Kind; var me = Flat2(one.Valley.Player.transform.position);
            var all = new List<WoodPiece>();
            foreach (var p in rig.W.Pieces) if (p.Kind == kind && Vector2.Distance(Flat2(p.Mid), me) <= settings.gatherReachM && OneHand(p, out _)) all.Add(p);
            all.Sort((x, y) => Vector2.Distance(Flat2(x.Mid), me).CompareTo(Vector2.Distance(Flat2(y.Mid), me)));
            foreach (var p in all) { if (Inv.Add(kind, OneStick.Of(rig.W, p)) < 0) break; rig.W.Pieces.Remove(p); n++; }
            Stored += n; Gathered += n;
            Say(n == all.Count ? $"took all {n} {kind}{(n == 1 ? "" : "s")} in reach" : $"took {n} of {all.Count} {kind}s: the inventory is full");
            return n;
        }

        public ItemThing ItemAimed(out float cost)
        {
            cost = float.MaxValue; if (!items || items.Table == null) return null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return null;
            var p = one.Valley.Player.transform.position; var f = cam.transform.forward;
            return items.Pickable(new Vector2(f.x, f.z).normalized, Flat2(cam.transform.position), Flat2(p), out cost);
        }
        // gates only: what F would act on now, in words
        public string AimNote()
        {
            var a = rig.Aimed; var it = ItemAimed(out float ic);
            string w = a == null ? "no wood" : $"wood {a.Name} {a.Cm:0}cm {a.Len:0.00}m id {a.Id} direct {rig.AimedDirect} cost {WoodCost(a):0.000}";
            string i = it ? $"item row {it.Row} cost {ic:0.000}" : "no item";
            return $"{w}; {i}; bundle {BundleAimed(out _)}";
        }
        float WoodCost(WoodPiece a)
        {
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; var f = cam.transform.forward;
            return FireRig.AimCostOf(new Vector2(f.x, f.z).normalized, Flat2(cam.transform.position), Flat2(one.Valley.Player.transform.position), Flat2(a.Mid));
        }
        bool StoreItem(ItemThing t, bool quiet = false)
        {
            var row = items.Table.rows[t.Row]; var id = InvId(row); if (id == null) return false;
            if (!Inv.HasRoom(id)) { if (!quiet) Say("the inventory is full"); return false; }
            if (!items.Take(t)) return false;
            int c = Mathf.Max(1, row.count); for (int i = 0; i < c && Inv.Add(id, WoodRules && id == "kindling" ? (object)Kindling() : id) >= 0; i++) { } // BUILD-PLAY-1: land kindling is the same piece as a shaved one
            items.Pack.Use(ItemsPack.Into(row), c); // the rig's own pack count stays the land's record only; the inventory holds them
            Stored++; if (!quiet) Say($"{id} into the inventory ({Inv.CountOf(id)})"); return true;
        }

        // a kindling piece as the wood world makes it (the "twig" row: its thickness and length; dry)
        WoodPiece Kindling() { float cm = 1f, len = 0.5f; foreach (var kd in GE.Survival.Fire.WoodFire.Kinds) if (kd.kind == "twig") { cm = kd.cm; len = kd.len; } var at = one.Valley.Player.transform.position; return rig.W.MakeOf("twig", cm, len, 0.1f, at, at + Vector3.right * len); }
        // ---------------- the bar in the hand ----------------
        // the inventory's id for a land thing: the pack's, but reeds stay reeds (LOOP-E: cord for the sledge)
        public static string InvId(ItemRule row) => row == null ? null : row.id == "reeds" ? "reeds" : ItemsPack.Into(row);
        // one thing of `id` out (used up by hand: the axe); taken from the last place that has it
        public bool BarMoving => upNext != null; // TIER-0 point 8: a bar piece on its way to the hand
        public object TakeOne(string id)
        {
            for (int i = Inv.Size - 1; i >= 0; i--) if (Inv.Slots[i].Id == id && !Inv.Slots[i].Empty) { if (i == Inv.Selected) StowHand(); return Inv.TakeFrom(i); }
            return null;
        }

        public void Select(int i)
        {
            if (Inv.Selected == i) { Inv.Selected = -1; StowHand(); Say("hands empty"); return; }
            StowHand(); Inv.Selected = i;
            var s = Inv.Slots[i]; Say(s.Empty ? $"place {i + 1} is empty" : $"{s.Id} in the hand ({s.Count})");
        }
        // PACK-SAVE-1: the bar's piece that is in the hand, or laid for the hand to take; a load puts both back into the pack first
        public WoodPiece HandPiece => upNext ?? (FromBar != null && rig.Live == FromBar ? FromBar : null);
        public void HandBackForLoad() { if (upNext != null) { var p = upNext; upNext = null; Inv.PutBack(IdOf(p), p); rig.W.Pieces.Remove(p); } StowHand(load: true); worn?.Gear?.Forget(); }
        /// <summary>WOOD-SPLIT-1 (wood.no_log_in_pack): a log on its way back into the pack (out of the hand, a bundle, a box) is laid before him instead. False: it is no log, or the switch is off</summary>
        public bool LaidNotPacked(object t)
        {
            if (!LogSplitRules.NoLogInPack || !(t is WoodPiece p) || !LogSplitRules.IsLog(p)) return false;
            var pl = one.Valley.Player.transform; if (!rig.W.Pieces.Contains(p)) rig.W.Pieces.Add(p);
            rig.PlaceAt(p, pl.position + pl.forward * (settings ? settings.barSpawnM : 1f), pl.right); Graced(p);
            Say($"the {p.Name} lies before you: logs do not go in the pack"); return true;
        }
        // the bar's piece back into its place (cold, still in the hand)
        int barPlace = -1; // PACK-FIRST-1: the place the piece in his hand came from; with the switch on it goes back there, not to the pack
        void StowHand(bool load = false)
        {
            if (FromBar == null || rig.Live != FromBar) { FromBar = null; return; }
            var p = FromBar; FromBar = null;
            rig.PutAway(p); rig.W.Pieces.Remove(p); // out of the hand; its twin goes with it (the rig's sync)
            if (!load && LaidNotPacked(p)) { Inv.Out(-1, null); return; } // WOOD-SPLIT-1: taken out, it does not go back in
            if (Inv.PutBack(IdOf(p), p) < 0) { rig.W.Pieces.Add(p); rig.PlaceAt(p, one.Valley.Player.transform.position + one.Valley.Player.transform.forward * 0.6f, one.Valley.Player.transform.right); }
        }
        void BarHand()
        {
            if (FromBar != null && !rig.Hands.Contains(FromBar)) FromBar = null; // thrown, set down, or laid on a fire
            if (upNext != null)
            {
                if (++upWait < 2) return; // the rig makes its twin on the frame after
                var p = upNext; upNext = null;
                if (HandTake(p)) { FromBar = p; CameUp++; }
                else { Inv.PutBack(IdOf(p), p); rig.W.Pieces.Remove(p); }
                return;
            }
            if (FromBar == null) Inv.Out(-1, null); // nothing of the bar is in the hand: no place is kept
            if (Inv.Dragging) return; // the window moves things by the mouse now
            if (Inv.Selected < 0 || FromBar != null || rig.Live != null || rig.Dragged != null || rig.Hands.Count > 0) return;
            var s = Inv.Slots[Inv.Selected]; if (s.Empty || !(s.Things[s.Count - 1] is WoodPiece)) return;
            string kind = s.Id; var w = (WoodPiece)Inv.TakeFrom(Inv.Selected); Inv.Out(Inv.Selected, kind); // PLAY-FIX-3: it goes back to this place
            var pl = one.Valley.Player.transform; var at = pl.position + Vector3.up * 1.0f + pl.forward * (OldBarSpawn ? 0.45f : (settings ? settings.barSpawnM : 1.0f));
            var d = pl.right * (w.Len * 0.5f); w.A = at - d; w.B = at + d; w.Held = false;
            // CAM-DROP fix (director's play 12-17): the next bar piece is laid at rest on the ground (PlaceAt) for the two frames
            // before the hand takes it. It was laid 0.45 m ahead of his centre: inside the walker's capsule and skin (0.35 + 0.08 m), so
            // after every Q (and G, and taking a piece from the bar) the controller climbed onto it and the camera jumped with him.
            // Now it is laid barSpawnM ahead, clear of him, and graced at once (no collision with his body, the camera looks through).
            rig.W.Pieces.Add(w); rig.PlaceAt(w, at, pl.right, false); Graced(w); upNext = w; upWait = 0;
            if (!OldBarSpawn) { Physics.SyncTransforms(); Grace(); }
        }
        bool HandTake(WoodPiece p) => rig.TakeIntoHand(p);
        [System.NonSerialized] public static bool OldBarSpawn; // the gate only: the old spawn, to show the fault against the fix

        // CAM-DROP: what he holds, and what he has let go of in the last releaseGraceS, does not collide with his body, and the camera's
        // keep-out casts look through it (a release never moves the camera)
        readonly Dictionary<WoodPiece, float> graced = new Dictionary<WoodPiece, float>();
        readonly HashSet<WoodPiece> heldLast = new HashSet<WoodPiece>(), heldNow = new HashSet<WoodPiece>();
        readonly HashSet<string> gracedNames = new HashSet<string>(); readonly Collider[] near = new Collider[64];
        System.Func<Collider, bool> seeThroughBefore, seeThroughMine;
        void Graced(WoodPiece p) { if (p != null) graced[p] = Time.time; }
        public bool IsGraced(WoodPiece p) => p != null && graced.ContainsKey(p);
        void Grace()
        {
            if (OldBarSpawn) return;
            heldNow.Clear(); foreach (var p in rig.Hands) heldNow.Add(p); if (rig.Dragged != null) heldNow.Add(rig.Dragged); if (upNext != null) heldNow.Add(upNext);
            foreach (var p in heldLast) if (!heldNow.Contains(p)) graced[p] = Time.time; // let go now: the grace runs from here
            foreach (var p in heldNow) graced[p] = Time.time;
            heldLast.Clear(); foreach (var p in heldNow) heldLast.Add(p);
            float g = settings ? settings.releaseGraceS : 1.5f; var gone = new List<WoodPiece>();
            foreach (var kv in graced) if (Time.time - kv.Value > g) gone.Add(kv.Key);
            foreach (var p in gone) graced.Remove(p);
            gracedNames.Clear(); foreach (var p in graced.Keys) gracedNames.Add(p.Kind + " " + p.Id);
            var player = one.Valley.Player; var cc = player.GetComponent<CharacterController>();
            if (cc && graced.Count > 0)
            {
                var c = player.transform.position; float h = cc.height, r = cc.radius + 0.6f;
                int n = Physics.OverlapCapsuleNonAlloc(c + Vector3.up * r, c + Vector3.up * Mathf.Max(r, h - r), r, near, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++) if (Wood(near[i])) Physics.IgnoreCollision(cc, near[i], true);
            }
            var fc = one.Valley.Camera;
            if (fc && fc.SeeThrough != null && fc.SeeThrough != seeThroughMine) { seeThroughBefore = fc.SeeThrough; seeThroughMine = col => (seeThroughBefore != null && seeThroughBefore(col)) || Wood(col); fc.SeeThrough = seeThroughMine; }
        }
        bool Wood(Collider c) { var rb = c ? c.attachedRigidbody : null; return rb && gracedNames.Contains(rb.gameObject.name); }

        // ---------------- CAMP-ANYWHERE-1: matches, a pack item ----------------
        // "matches" in the inventory (each one the string "matches", so a death bundle gives them back). The bar place selected and the
        // left mouse held matchHoldS on laid thin wood strikes one (C too, from anywhere in the bar): WoodFireRig.Strike() lights the
        // thinnest wood by the crosshair with the fire model's own Light (thick: refused, the match kept; wet: the match goes out).
        // Seen: the flare in the hand (a point light, matchFlareS) and the say line, then the wood catching; heard: match_strike.
        public const string Match = "matches";
        public int MatchesStruck { get; private set; }
        public static int MatchSfx; // the gate reads it: the match_strike recording played
        public float FlareUntil { get; private set; } = -1f;
        public bool MatchInHand => Inv != null && Inv.Selected >= 0 && Inv.Slots[Inv.Selected].Id == Match && rig.Live == null && rig.Hands.Count == 0 && rig.Dragged == null;
        public void GiveMatches(int n) { for (int i = 0; i < n; i++) if (Inv.AddToBar(Match, Match) < 0) break; } // PACK-FIRST-1: what he wakes with stays on the bar
        float matchHoldT; bool matchDone;
        public void MatchHold(bool hold)
        {
            if (!hold) { matchHoldT = 0f; matchDone = false; return; }
            matchHoldT += Time.deltaTime; if (matchDone || matchHoldT < settings.matchHoldS) return;
            matchDone = true; StrikeMatch();
        }
        public bool StrikeMatch()
        {
            int have = Inv.CountOf(Match); if (have <= 0) { Say("no matches left"); LoopSound.Play(LoopSound.Refused, one.Valley.Player.transform.position); return false; }
            rig.Matches = have; bool lit = rig.Strike();
            if (rig.Matches < have)
            {
                for (int i = Inv.Size - 1; i >= 0; i--) if (Inv.Slots[i].Id == Match && !Inv.Slots[i].Empty) { Inv.TakeFrom(i); break; }
                MatchesStruck++; FlareUntil = Time.time + settings.matchFlareS;
                LoopSound.Play(LoopSound.MatchStrike, Hand()); MatchSfx++; GE.Survival.Core.Sfx.Play("match_strike", Hand(), 0.7f); // the recording (Loop/Resources/Sfx/match_strike_01..03; Camp/LoopSfx does not map this hook, so it sounds once)
            }
            else LoopSound.Play(LoopSound.Refused, rig.AimPoint);
            rig.Matches = Inv.CountOf(Match); return lit;
        }
        public Vector3 Hand() { var t = one.Valley.Player.transform; return t.position + Vector3.up * 1.0f + t.forward * 0.4f + t.right * 0.2f; }
        Light flare;
        void Flare()
        {
            bool on = Time.time < FlareUntil;
            if (on && !flare) { var g = new GameObject("Match flare (CAMP-ANYWHERE-1)"); flare = g.AddComponent<Light>(); flare.type = LightType.Point; flare.color = new Color(1f, 0.72f, 0.38f); flare.range = 3.5f; flare.shadows = LightShadows.None; }
            if (flare) { flare.enabled = on; if (on) { float k = Mathf.Clamp01((FlareUntil - Time.time) / settings.matchFlareS); flare.intensity = 3f * Mathf.Sqrt(k) * (0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 18f, 0f)); flare.transform.position = Hand(); } }
        }
        bool startGiven;
        // CAMP-ANYWHERE-1 (Lead 12-17): Coder 4's death/respawn calls this: the pack, the bar and the hands emptied (the wood in the hands
        // is gone; a dragged log is let go where it lies; what lies in the world or is built stays), then matchesOnRespawn matches
        public int LoseAllOnDeath()
        {
            int n = 0; FromBar = null; upNext = null;
            if (rig.Dragged != null) { typeof(WoodFireRig).GetMethod("LetGoDragged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(rig, null); n++; }
            foreach (var p in rig.Hands.ToArray()) { if (p == rig.Live) rig.PutAway(p); p.Held = false; rig.W.Pieces.Remove(p); n++; }
            n += Inv.Clear().Count; if (worn?.Gear != null) n += worn.Gear.TakeAll().Count; Inv.Selected = -1; rig.DipStop();
            GiveMatches(settings.matchesOnRespawn); rig.Matches = Inv.CountOf(Match); Deaths++;
            Debug.Log($"LOOP death: lost {n} things from the pack, bar and hands; {Inv.CountOf(Match)} matches given");
            Say($"you lost what you carried; {settings.matchesOnRespawn} match{(settings.matchesOnRespawn == 1 ? "" : "es")} left"); return n;
        }
        public int Deaths { get; private set; }

        // ---------------- death and a new run ----------------
        void Life()
        {
            if (cold)
            {
                if (!cold.Dying) lastAlive = one.Valley.Player.transform.position;
                if (deaths0 < 0) deaths0 = cold.Deaths;
                if (cold.Dying && !wasDying && settings.dropOnDeath) DropAll(lastAlive);
                wasDying = cold.Dying;
                deaths0 = cold.Deaths;
            }
            if (ns)
            {
                if (restarts0 < 0) restarts0 = ns.Restarts;
                if (ns.Restarts != restarts0) { restarts0 = ns.Restarts; Inv.Clear(); worn?.Gear?.TakeAll(); ClearBundles(); FromBar = null; upNext = null; Inv.Selected = -1; GiveMatches(settings.startMatches); Say($"a new run: the inventory is empty but {settings.startMatches} matches"); }
            }
        }
        // everything carried lies where he fell (wood as itself; land things as grey nothing: they are counts)
        public int DropAll(Vector3 at)
        {
            int n = 0; var fwd = one.Valley.Player.transform.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 1e-3f ? fwd.normalized : Vector3.forward;
            var side = Vector3.Cross(Vector3.up, fwd);
            if (FromBar != null) { StowHand(); }
            var rest = new List<object>();
            foreach (var t in Inv.Clear())
            {
                if (!(t is WoodPiece p)) { if (t != null) rest.Add(t); continue; }
                var pos = at + fwd * (0.5f + 0.15f * (n / 4)) + side * (((n % 4) - 1.5f) * 0.2f); pos.y = DropY(pos); // FOUNDATION-1: as in DropOut
                p.Held = false; rig.W.Pieces.Add(p); rig.PlaceAt(p, pos, side); n++;
            }
            if (worn?.Gear != null) rest.AddRange(worn.Gear.TakeAll()); // WORN-BY-HAND-1: what he wore lies there too
            Inv.Selected = -1; upNext = null;
            if (rest.Count > 0) { var bp = at + fwd * 0.35f - side * 0.5f; bp.y = DropY(bp); MakeBundle(bp, rest); }
            if (n > 0 || rest.Count > 0) Debug.Log($"LOOP-D dropped the inventory where he fell: {n} pieces, a bundle of {rest.Count} ({string.Join(", ", rest)})");
            return n;
        }

        void Say(string s) { LastSay = s; rig.Say(s, settings ? settings.wordS : 2f); if (s.Contains("inventory is full") || s.Contains("nothing to take") || s.Contains("nothing under")) LoopSound.Play(LoopSound.Refused, rig.AimPoint); }

        // ---------------- LOOP-E: the bundle a death leaves (the axe, flakes, cobbles, reeds...) ----------------
        public sealed class Bundle { public Transform Go; public List<object> Things; }
        public readonly List<Bundle> Bundles = new List<Bundle>();
        /// <summary>PACK-WINDOW-1 (play.one_window only): a make's give-back that found no room, laid before him as a bundle</summary>
        public void DropThings(List<object> things) { var pl = one.Valley.Player.transform; MakeBundle(DropAt(pl), things); }
        /// <summary>JOINT-16 (the Lead 1 Jan): a dropped bundle lands on the solid thing under it (a floor, a stone block, the hull's floor), else on
        /// the snow as before. A metre in front of him; where nothing solid is there but he himself stands on something solid, at his feet on it</summary>
        public Vector3 DropAt(Transform pl)
        {
            var g = one.Valley.Ground; var at = pl.position + pl.forward; float snow = g.SurfaceHeight(at.x, at.z), from = pl.position.y + 0.6f;
            if (GE.Survival.Core.SolidTop.Find(at, from, snow, out float top, pl)) { at.y = top; return at; }
            var feet = pl.position; float snowF = g.SurfaceHeight(feet.x, feet.z);
            if (GE.Survival.Core.SolidTop.Find(feet, from, snowF, out float topF, pl)) { feet.y = topF; return feet; }
            at.y = snow; return at;
        }
        /// <summary>JOINT-16: the height a thing he lets go of lands at: the top of what is solid there (Core SolidTop), else the snow</summary>
        float DropY(Vector3 at)
        {
            var pl = one.Valley.Player.transform; float snow = one.Valley.Ground.SurfaceHeight(at.x, at.z);
            return GE.Survival.Core.SolidTop.Find(at, pl.position.y + 0.6f, snow, out float top, pl) ? top : snow;
        }
        void MakeBundle(Vector3 at, List<object> things)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "Dropped bundle (LOOP-E)"; Destroy(g.GetComponent<Collider>());
            g.transform.position = at + Vector3.up * 0.12f; g.transform.localScale = new Vector3(0.4f, 0.24f, 0.3f); g.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "bundle (grey)" }; m.SetColor("_BaseColor", new Color(0.22f, 0.22f, 0.24f)); g.GetComponent<MeshRenderer>().sharedMaterial = m;
            Bundles.Add(new Bundle { Go = g.transform, Things = things });
        }
        public bool BundleAimed(out Bundle b)
        {
            b = null; var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return false; var me = Flat2(one.Valley.Player.transform.position);
            float best = 25f;
            foreach (var x in Bundles) { if (!x.Go || Vector2.Distance(Flat2(x.Go.position), me) > settings.gatherReachM) continue; float ang = Vector3.Angle(cam.transform.forward, x.Go.position - cam.transform.position); if (ang < best) { best = ang; b = x; } }
            return b != null;
        }
        public int TakeBundle(Bundle b)
        {
            int n = 0; var left = new List<object>();
            foreach (var t in b.Things) { if (LaidNotPacked(t)) { n++; continue; } /* WOOD-SPLIT-1 */ if (Inv.Add(t.ToString(), t) >= 0) n++; else left.Add(t); }
            b.Things = left; if (left.Count == 0) { Destroy(b.Go.gameObject); Bundles.Remove(b); }
            Say(left.Count == 0 ? $"took the bundle back ({n})" : $"took {n}; the inventory is full"); return n;
        }
        public void ClearBundles() { foreach (var b in Bundles) if (b.Go) Destroy(b.Go.gameObject); Bundles.Clear(); }
        static Vector2 Flat2(Vector3 v) => new Vector2(v.x, v.z);

        // ---------------- the grey view (uGUI) ----------------
        // In play an overlay canvas: always over the world (a camera-space canvas sorts under his frost shell, a transparent body).
        // A camera still (the gate's) cannot see an overlay: StillMode draws it with the view camera for the still.
        public static bool StillMode; public static Camera StillCam; // the gate's UI-only camera, drawn after the world
        // HUD-1 step 2: the one HUD's pack screen (Inventory/View/InventoryView in Hud/GameHud), given by Hud/World. While it is there and OldHud.Off,
        // the view below is not drawn and hears no click; the rules (hot wood, hauled logs, F, Q, G, matches) stay here.
        public interface IPackScreen
        {
            RectTransform HandRt(int i);
            RectTransform ListRt { get; }
            float WearShown(int i);
            /// <summary>Half the bar, in px of a screen 720 high</summary>
            float BarHalfPx { get; }
        }
        [System.NonSerialized] public IPackScreen Pack;
        bool OneHud => Pack != null && GE.Survival.Core.OldHud.Off;
        /// <summary>The place in the hand is about to change: what the hand took from it goes back first</summary>
        public void HandBack(int a, int b)
        {
            if (FromBar != null && FromBar.AnyHot) return; // a burning piece stays in the hand, never into the pack
            if (a == Inv.Selected || b == Inv.Selected) StowHand();
        }
        // ---------------- WORN-BY-HAND-1 (gear.worn_by_hand; off: worn is null) ----------------
        WornLife worn;
        /// <summary>What he wears; null: the switch is off</summary>
        public WornLife Worn => worn;
        internal void WearSaid(string said)
        {
            Say(said);
            GE.Survival.Core.Sfx.Play("pickup_rustle", one.Valley.Player.transform.position, 1f, 0.9f);
        }
        void DropWorn(int place)
        {
            var things = GE.Survival.Inventory.Moves.Take(Inv, place, 1, out string id);
            if (things.Count == 0) return;
            worn.Gear.Look(); // the device stops now and writes into the thing what it holds
            DropThings(things);
            Say($"dropped {ShownName(id)}");
        }

        /// <summary>n things of a place onto the ground before him: wood as itself, the rest as a bundle</summary>
        public void DropOut(int place, int n)
        {
            if (worn?.Gear != null && GE.Survival.Inventory.Moves.IsGear(Inv, place)) { DropWorn(place); return; }
            if (place < 0 || place >= Inv.Size || Inv.Slots[place].Empty) return;
            string name = ShownName(Inv.Slots[place].Id);
            var pl = one.Valley.Player.transform;
            var rest = new List<object>();
            int out_ = 0;
            for (int k = 0; k < n; k++)
            {
                var t = Inv.TakeFrom(place);
                if (t == null) break;
                out_++;
                if (!(t is WoodPiece p))
                {
                    rest.Add(t);
                    continue;
                }
                // clear of his body, as the bar's next piece is (CAM-DROP)
                var at = pl.position + pl.forward * (1f + 0.15f * (k / 4)) + pl.right * ((k % 4 - 1.5f) * 0.2f);
                at.y = DropY(at); // FOUNDATION-1: from the floor or block he stands on (the wood's rest rule reads this height only where a build stands)
                p.Held = false;
                rig.W.Pieces.Add(p);
                rig.PlaceAt(p, at, pl.right);
            }
            if (rest.Count > 0)
            {
                var at = pl.position + pl.forward * 1f;
                at.y = DropY(at);
                MakeBundle(at, rest);
            }
            if (out_ > 0) Say(out_ == 1 ? $"dropped {name}" : $"dropped {name} x{out_}");
        }
        /// <summary>What is made by hand: 0 the axe, 1 the bench. What it takes, and whether he has it</summary>
        public bool HandHidden(int i) => i == 1 && BenchHidden;
        public bool HandCan(int i) => craft && !HandHidden(i) && (i == 0 ? craft.CanAxe : LoopCraft.ByHandBenchCan != null ? LoopCraft.ByHandBenchCan() : craft.TheBench == null);
        public string HandNeeds(int i)
        {
            if (!craft) return "";
            if (i == 0) return craft.AxeNeeds;
            if (LoopCraft.ByHandBenchNeeds != null) return LoopCraft.ByHandBenchNeeds(); // CRAFT-SLICE-1
            string s = craft.SticksBench ? $"{settings.benchSticks} sticks (F on it)" : $"{settings.benchPieces} thin dead wood carried to it";
            if (craft.TheBench == null) return s;
            return craft.TheBench.Built ? "built" : $"{craft.TheBench.Filled} / {craft.BenchNeed}";
        }
        /// <summary>The bench's list as it stands; empty: closed</summary>
        public string ListText => craft && craft.ListShown && craft.TheBench != null && craft.TheBench.Built ? craft.BenchList() : "";
        public void ListClick()
        {
            if (craft && craft.SledgeReady) craft.MakeSledge();
        }
        float BarY => settings ? settings.barFromBottomPx : 64f;
        public float BarHalfWidthPx => OneHud ? Pack.BarHalfPx : barRoot ? barRoot.sizeDelta.x * 0.5f : 0f;
        Canvas hud; RectTransform barRoot, packRoot; readonly List<(Image box, Text txt, Text key, RectTransform rt)> cells = new List<(Image, Text, Text, RectTransform)>();
        const float WearPx = 3f; readonly List<(RectTransform back, RectTransform fill)> wears = new List<(RectTransform, RectTransform)>();
        public float WearShown(int i) => OneHud ? Pack.WearShown(i) : i >= 0 && i < wears.Count && wears[i].back.gameObject.activeSelf ? wears[i].fill.sizeDelta.x / wears[i].back.sizeDelta.x : -1f; // gates: the bar as drawn (-1: none)
        Text packTitle; int shownVersion = -1, shownSel = -2, shownPick = -2; bool shownPack;
        void MakeView()
        {
            hud = new GameObject("Inventory HUD (LOOP-D)").AddComponent<Canvas>(); hud.gameObject.layer = 5; hud.transform.SetParent(transform, false);
            hud.renderMode = RenderMode.ScreenSpaceOverlay; hud.sortingOrder = 40;
            var cs = hud.gameObject.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1280, 720); cs.matchWidthOrHeight = 1f;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            const float U = 46f, G = 4f;
            barRoot = Box(hud.transform, "bar", new Vector2(0.5f, 0f), new Vector2(0f, BarY), new Vector2(Inv.BarSlots * (U + G) - G, U), new Color(0, 0, 0, 0f));
            int cols = 5, rows = Mathf.CeilToInt(Inv.PackSlots / (float)cols);
            packRoot = Box(hud.transform, "pack", new Vector2(0.5f, 0f), new Vector2(0f, BarY + U + 30f), new Vector2(cols * (U + G) - G + 16f, rows * (U + G) - G + 40f), new Color(0.12f, 0.12f, 0.12f, 0.85f));
            packTitle = Label(packRoot, font, 13, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(300f, 20f));
            for (int i = 0; i < Inv.Size; i++)
            {
                bool bar = i < Inv.BarSlots; int k = bar ? i : i - Inv.BarSlots;
                var at = bar ? new Vector2(k * (U + G), 0f) : new Vector2(8f + (k % cols) * (U + G), -(28f + (k / cols) * (U + G)));
                var rt = Box(bar ? barRoot : packRoot, "place " + (i + 1), new Vector2(0f, bar ? 0f : 1f), at, new Vector2(U, U), Color.grey);
                var txt = Label(rt, font, 13, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(U, U));
                var key = Label(rt, font, 10, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(3f, -1f), new Vector2(16f, 14f)); key.text = bar ? ((i + 1) % 10).ToString() : "";
                cells.Add((rt.GetComponent<Image>(), txt, key, rt));
                // TIER-0 point 7: a worn tool's thin bar along the bottom of its place (the bar and the pack alike); a full tool shows none
                var back = Box(rt, "wear", new Vector2(0f, 0f), new Vector2(4f, 3f), new Vector2(U - 8f, WearPx), new Color(0.08f, 0.08f, 0.08f, 0.9f));
                var fill = Box(back, "left", new Vector2(0f, 0f), Vector2.zero, new Vector2(U - 8f, WearPx), new Color(0.85f, 0.85f, 0.85f, 0.95f));
                wears.Add((back, fill));
            }
            // LOOP-E: BY HAND beside the pack (two lines: the axe, the bench), and the bench's list
            float pw = cols * (U + G) - G + 16f;
            byRoot = Box(hud.transform, "by hand", new Vector2(0.5f, 0f), new Vector2(pw * 0.5f + 150f, BarY + U + 30f), new Vector2(270f, 2 * 44f + 34f), new Color(0.12f, 0.12f, 0.12f, 0.85f));
            var bt = Label(byRoot, font, 13, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(260f, 20f)); bt.text = "by hand   (click to make)";
            for (int i = 0; i < 2; i++)
            {
                var rt = Box(byRoot, i == 0 ? "axe" : "bench", new Vector2(0f, 1f), new Vector2(8f, -(28f + i * 46f)), new Vector2(254f, 42f), Color.grey);
                var t = Label(rt, font, 12, TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(240f, 40f)); t.horizontalOverflow = HorizontalWrapMode.Wrap;
                byRows.Add((rt.GetComponent<Image>(), t, rt));
            }
            listRoot = Box(hud.transform, "bench list", new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(420f, 220f), new Color(0.12f, 0.12f, 0.12f, 0.9f));
            listText = Label(listRoot, font, 15, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(18f, -14f), new Vector2(390f, 200f)); listText.horizontalOverflow = HorizontalWrapMode.Wrap;
        }
        public RectTransform ByHandRect(int i) => OneHud ? Pack.HandRt(i) : i >= 0 && i < byRows.Count ? byRows[i].rt : null; // the gate's real click (screen space overlay)
        public RectTransform ListRect => OneHud ? (ListText != "" ? Pack.ListRt : null) : listRoot; // the bench's list (the gate clicks it at its screen point)
        RectTransform byRoot, listRoot; Text listText; readonly List<(Image box, Text txt, RectTransform rt)> byRows = new List<(Image, Text, RectTransform)>();
        public void ByHand(int i)
        {
            if (!craft) return;
            if (GE.Survival.Inventory.OneWindow.On) { Say(LoopCraft.WindowWord(i == 0 ? "the axe" : "the bench")); return; } // WINDOW-ROWS-1 (answer 5): the old pack's buttons make nothing with the one window
            if (i == 0) craft.MakeAxe();
            else { PackShown = false; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; craft.StartBench(); }
        }
        void CraftView()
        {
            bool on = craft && PackShown && !GE.Survival.Inventory.OneWindow.On; byRoot.gameObject.SetActive(on); // WINDOW-ROWS-1: the old pack's buttons are not drawn over the one window
            if (on)
            {
                bool axeOk = craft.CanAxe, benchOk = LoopCraft.ByHandBenchCan != null ? LoopCraft.ByHandBenchCan() : craft.TheBench == null || (craft.TheBench.Filled == 0 && !craft.TheBench.Built);
                byRows[0].box.color = axeOk ? new Color(0.5f, 0.5f, 0.5f, 0.95f) : new Color(0.26f, 0.26f, 0.26f, 0.9f);
                byRows[0].txt.color = axeOk ? Color.white : new Color(0.62f, 0.62f, 0.62f);
                byRows[0].txt.text = "AXE    " + craft.AxeNeeds;
                byRows[1].rt.gameObject.SetActive(!BenchHidden);
                byRows[1].box.color = benchOk ? new Color(0.5f, 0.5f, 0.5f, 0.95f) : new Color(0.26f, 0.26f, 0.26f, 0.9f);
                byRows[1].txt.color = benchOk ? Color.white : new Color(0.62f, 0.62f, 0.62f);
                if (LoopCraft.ByHandBenchNeeds != null) byRows[1].txt.text = "BENCH    " + LoopCraft.ByHandBenchNeeds(); else
                byRows[1].txt.text = "BENCH    a ghost, then " + (craft.SticksBench ? settings.benchSticks + " sticks (F on it)" : settings.benchPieces + " thin dead wood carried to it") + (craft.TheBench != null ? (craft.TheBench.Built ? "  (built)" : $"  ({craft.TheBench.Filled} / {craft.BenchNeed})") : "");
            }
            bool list = craft && craft.ListShown && craft.TheBench != null && craft.TheBench.Built; listRoot.gameObject.SetActive(list);
            if (list) listText.text = craft.BenchList();
        }
        // drawn over the world whatever is nearer the camera (his body when the camera pulls in, a stick in the hand)
        static Material onTop;
        static Material OnTop { get { if (!onTop) { onTop = new Material(Canvas.GetDefaultCanvasMaterial()) { name = "inventory on top" }; onTop.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always); onTop.renderQueue = 4000; } return onTop; } }
        static RectTransform Box(Transform parent, string name, Vector2 pivot, Vector2 pos, Vector2 size, Color c)
        {
            var g = new GameObject(name).AddComponent<Image>(); g.gameObject.layer = 5; g.transform.SetParent(parent, false); g.color = c; g.raycastTarget = false; g.material = OnTop;
            var r = g.rectTransform; r.anchorMin = r.anchorMax = r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size; return r;
        }
        static Text Label(Transform parent, Font font, int size, TextAnchor anchor, Vector2 pivot, Vector2 pos, Vector2 box)
        {
            var t = new GameObject("Text").AddComponent<Text>(); t.gameObject.layer = 5; t.transform.SetParent(parent, false); t.font = font; t.fontSize = size; t.alignment = anchor; t.material = OnTop;
            t.color = new Color(0.95f, 0.95f, 0.95f, 0.95f); t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0f, 0f, 0f, 0.7f);
            var r = t.rectTransform; r.anchorMin = r.anchorMax = r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = box; return t;
        }
        // RAID-FIX-1: the word under a thing in the pack: the fire's own word for wood, else the item table's name (never a raw id like machine_scrap)
        public string ShownName(string id)
        {
            var n = WoodFire.NameOf(id); if (n != id) return n;
            var row = items && items.Table != null ? items.Table.Row(id) : null; return row != null ? row.thing.ToLowerInvariant() : id.Replace('_', ' ');
        }
        void LateUpdate()
        {
            if (Inv == null || one == null || one.Valley == null) return;
            AimHauled(); // HAUL-ONE-PUTDOWN-1: the ghost of the thing in the hand (nothing with the switch off)
            if (OneHud)
            {
                if (hud) hud.enabled = false;
                return;
            }
            if (!hud) MakeView();
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; var drawBy = StillMode && StillCam ? StillCam : cam; if (drawBy && hud.worldCamera != drawBy) hud.worldCamera = drawBy;
            var mode = StillMode ? RenderMode.ScreenSpaceCamera : RenderMode.ScreenSpaceOverlay; if (hud.renderMode != mode) hud.renderMode = mode;
            if (drawBy) hud.planeDistance = drawBy.nearClipPlane * 1.05f;
            bool off = loop && loop.RunOver; hud.enabled = !off;
            packTitle.text = $"pack   ({LoopModes.PackKeyName} closes; click two places to swap)";
            packRoot.gameObject.SetActive(PackShown); CraftView();
            if (PackShown && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                var m = Mouse.current.position.ReadValue();
                var hit = hud.renderMode == RenderMode.ScreenSpaceOverlay ? null : hud.worldCamera;
                for (int i = 0; i < cells.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(cells[i].rt, m, hit)) { Click(i); break; }
                if (craft) for (int i = 0; i < byRows.Count; i++) if (!HandHidden(i) && RectTransformUtility.RectangleContainsScreenPoint(byRows[i].rt, m, hit)) { ByHand(i); break; }
            }
            // LOOP-F: the bench's list, the sledge ready: a click on it makes the sledge (the cursor is free while it is ready)
            if (craft && craft.ListShown && craft.SledgeReady && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && listRoot.gameObject.activeSelf)
            { var hit2 = hud.renderMode == RenderMode.ScreenSpaceOverlay ? null : hud.worldCamera; if (RectTransformUtility.RectangleContainsScreenPoint(listRoot, Mouse.current.position.ReadValue(), hit2)) craft.MakeSledge(); }
            if (shownVersion == Inv.Version && shownSel == Inv.Selected && shownPick == pickA && shownPack == PackShown) return;
            shownVersion = Inv.Version; shownSel = Inv.Selected; shownPick = pickA; shownPack = PackShown;
            for (int i = 0; i < cells.Count; i++)
            {
                var s = Inv.Slots[i]; var c = cells[i];
                c.box.color = i == pickA ? new Color(0.55f, 0.52f, 0.3f, 0.95f) : i == Inv.Selected ? new Color(0.58f, 0.58f, 0.58f, 0.95f) : new Color(0.3f, 0.3f, 0.3f, 0.9f);
                c.rt.localScale = i == Inv.Selected ? new Vector3(1.08f, 1.08f, 1f) : Vector3.one;
                c.txt.text = s.Empty ? "" : $"{ShownName(s.Id).Replace(' ', '\n')}\n{s.Count}";
                var w = Inv.WornAt(i); bool worn = w != null && !w.Full; wears[i].back.gameObject.SetActive(worn);
                if (worn) wears[i].fill.sizeDelta = new Vector2(wears[i].back.sizeDelta.x * w.Share, WearPx);
            }
        }
        // the pack view: the first click picks a place, the second swaps the two (a same kind tops up)
        public void Click(int i)
        {
            if (i < 0 || i >= Inv.Size) return;
            if (pickA < 0) { pickA = i; return; }
            if (pickA == Inv.Selected || i == Inv.Selected) StowHand();
            Inv.Swap(pickA, i); pickA = -1;
        }
    }
}
