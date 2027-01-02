using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(ModeSheetRows))]

namespace GE.Survival.Loop
{
    public sealed class ModeSettings
    {
        // the time a change of mode takes: no shot and no bar in it
        public float drawS = 0.5f;
    }

    static class ModeSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<ModeSettings>(() => new[] { LoopModes.S });
            SheetRows.H<ModeSettings>("mode.draw_s", s => s.drawS, (s, v) => s.drawS = v);
            SheetRows.SwStatic("play.two_modes", () => LoopModes.Own, v => LoopModes.Active = v);
            SheetRows.SwStatic("play.wheel_bar", () => WheelGate.BarOnly, v => WheelGate.BarOnly = v); // WHEEL-BAR-1 (the director 1 Jan), off: the wheel as before
        }
    }

    // MODES-1 (the director, 12-30, to try in play): two modes on one key. Work mode is the bar as it is, with no gun. In weapon mode
    // the bar hides and the number keys are fixed. The mode reads on his body: the rifle in his hands or on his back.
    // Behind play.two_modes, off: nothing here is in the scene and every question below says no.
    // Who asks: CrashWatchPatrol (the rifle in his hands or not), WorldHud (the bar, the counts).
    public static class LoopModes
    {
        // every key of the modes is here and nowhere else
        // Tab is the director's pick (12-30): easy to understand. The pack gives it up and opens on E, only while the switch is on (I before 31 Dec, PLAY-FIX-1;
        // E did nothing in the crash world before)
        public const Key SwitchKey = Key.Tab;
        public static Key PackKey => PackKeyWith(active);
        public static Key PackKeyWith(bool twoModes) => twoModes ? Key.E : Key.Tab;
        /// <summary>The pack's key as the help lines write it</summary>
        public static string PackKeyName => active ? "E" : "Tab";
        public const Key FirstWeapon = Key.Digit1;
        public const Key SecondWeapon = Key.Digit2;
        // C5 (the director's list, 31 Dec): 1 and 2 the weapons, 3 the pistol, 4 the grenades, with the one window on or off; the injector has no key
        public const Key PistolKey = Key.Digit3;
        public const Key GrenadeKey = Key.Digit4;
        public const Key Lamp = Key.Digit5;

        public static readonly ModeSettings S = new ModeSettings();
        static readonly ModeRule rule = new ModeRule();
        static bool own;
        public static bool Own => own; // play.two_modes as its row says
        static bool active => own || GE.Survival.Inventory.OneWindow.On; // PACK-WINDOW-1: play.one_window implies the two modes

        /// <summary>play.two_modes</summary>
        public static bool Active
        {
            get => active; // own switch or play.one_window
            set
            {
                own = value;
                if (Application.isPlaying) Match();
            }
        }
        /// <summary>The rifle belongs in his hands. True from the key press on: the draw time is part of it</summary>
        public static bool WeaponOut => active && rule.Weapon;
        /// <summary>The change is under way: no shot, no bar</summary>
        public static bool Changing => active && rule.Changing;
        /// <summary>He has a weapon to draw. The one HUD says so: it knows the crash site's rifle</summary>
        public static bool HasWeapon;
        /// <summary>The mode key counts only in the open world: no pack, no list, the mouse his own now and in the frame before (a list
        /// that closed on this same press is no reason to draw), and not as a part of Alt+Tab</summary>
        public static bool KeyCounts(bool packOpen, bool listOpen, bool mouseHis, bool mouseWasHis, bool alt) => !packOpen && !listOpen && mouseHis && mouseWasHis && !alt;
        /// <summary>Presses that did nothing (gates), and why the last one did not</summary>
        public static int Refusals { get; internal set; }
        public static string RefusedWhy { get; internal set; } = "";
        internal static ModeRule Rule => rule;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            rule.Reset();
            HasWeapon = false;
            Refusals = 0;
            RefusedWhy = "";
            MoveAct.InFight = () => active ? WeaponOut : WorldPlayer.I && WorldPlayer.I.RifleOut; // FIGHT-LEAP-1
            GE.Survival.Inventory.OneWindow.Turned = () => { if (Application.isPlaying) Match(); }; // PACK-WINDOW-1
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (active && !ModeKeys.I) UnityEngine.Object.DontDestroyOnLoad(new GameObject("Modes", typeof(ModeKeys)));
            if (!active && ModeKeys.I) UnityEngine.Object.Destroy(ModeKeys.I.gameObject);
        }
    }

    // after the craft list (-600), before the crash site's rifle (-500) and the bag (9000) read the same keys
    [DefaultExecutionOrder(-550)]
    public sealed class ModeKeys : MonoBehaviour
    {
        public static ModeKeys I { get; private set; }
        LoopInventory bag;
        OneRig one;
        WoodFireRig wood;
        LoopRig loop;
        LoopHaul haul;
        LoopCraft craft;
        GridBuild grid;
        float nextLook;
        bool asked;
        bool mouseWasHis;
        bool digitsMine;
        Func<bool> hold;
        Func<bool> before;

        void Awake()
        {
            I = this;
            hold = () => true;
        }

        void OnDestroy()
        {
            LoopModes.Rule.Reset();
            GiveDigits();
            GiveTrigger();
            if (I == this) I = null;
        }

        bool Find()
        {
            if (bag) return bag.Ready;
            // a new world: he wakes in work mode
            LoopModes.Rule.Reset();
            asked = false;
            if (Time.unscaledTime < nextLook) return false;
            nextLook = Time.unscaledTime + 0.5f;
            bag = FindAnyObjectByType<LoopInventory>();
            if (!bag) return false;
            wood = bag.GetComponent<WoodFireRig>();
            loop = bag.GetComponent<LoopRig>();
            one = FindAnyObjectByType<OneRig>();
            return bag.Ready;
        }

        void Update()
        {
            if (!Find()) return;
            KeepLaid();
            // some of them are made at run time
            if (!haul) haul = bag.GetComponent<LoopHaul>();
            if (!craft) craft = bag.GetComponent<LoopCraft>();
            if (!grid) grid = bag.GetComponent<GridBuild>();
            var r = LoopModes.Rule;
            if (!LoopModes.HasWeapon && r.Weapon) r.Reset();
            if (r.Weapon && HandsFull) r.ToWork(false, LoopModes.S.drawS);
            if (r.Tick(Time.deltaTime)) BarBack(r.TakePlace());
            ReadKeys(r);
            // the bar's own number keys are off in weapon mode and while the mode changes
            if (r.Weapon || r.Changing) TakeDigits();
            else GiveDigits();
            if (r.Weapon && r.Changing) HoldTrigger();
        }

        void LateUpdate()
        {
            GiveTrigger();
            mouseWasHis = CursorGate.Locked;
        }

        /// <summary>Something he took or began after the draw fills his hands: wood, the rope, a building piece, a place of the bar</summary>
        bool HandsFull
        {
            get
            {
                if (bag.Inv.Selected >= 0) return true;
                if (wood.Live != null || wood.Dragged != null || wood.Hands.Count > 0) return true;
                if (haul && haul.Roped) return true;
                if (craft && craft.PlacingBench) return true;
                return grid && grid.Holding != GridBuild.Piece.None;
            }
        }

        void ReadKeys(ModeRule r)
        {
            var kb = Keyboard.current;
            if (kb == null || Time.timeScale <= 0f || loop && loop.RunOver || !LoopModes.KeyCounts(bag.PackShown, bag.ListText != "", CursorGate.Locked, mouseWasHis, kb.altKey.isPressed))
            {
                asked = false;
                return;
            }
            if (kb[LoopModes.SwitchKey].wasPressedThisFrame) asked = true;
            // a piece of the bar is on its way into his hand for two frames: the press waits for it
            if (asked && !bag.BarMoving)
            {
                asked = false;
                Switch(r);
                return;
            }
            if (!r.Weapon) { weaponAt = 0; return; }
            for (int i = 0; i < 4; i++) if (kb[Key.Digit1 + i].wasPressedThisFrame) weaponAt = i; // WHEEL-BAR-1: the wheel goes on from the last weapon key
            // the first weapon is the one in his hands; the second place is empty; no pistol to draw and no grenades are built yet (C5: his list, window on or off)
            if (kb[LoopModes.SecondWeapon].wasPressedThisFrame) No("no second weapon");
            if (GE.Survival.Inventory.OneWindow.On) Pistol(kb); // PACK-WINDOW-1 (the director 12-30): the pistol's key from its slot row; the injector gets no key
            else if (kb[LoopModes.PistolKey].wasPressedThisFrame) No("no pistol");
            if (kb[LoopModes.GrenadeKey].wasPressedThisFrame) No("no grenades");
            if (!kb[LoopModes.Lamp].wasPressedThisFrame) return;
            if (HeadLamp.I && HeadLamp.I.Worn) HeadLamp.I.Click();
            else No("no lamp on his head");
        }

        // PACK-WINDOW-1: the pistol's key (3 in the slot row). No pistol in its slot: nothing happens. Drawing it comes with the window's slots
        void Pistol(Keyboard kb)
        {
            int k = GE.Survival.Inventory.OneWindow.KeyOf("pistol"), g = GE.Survival.Inventory.OneWindow.GearOf("pistol");
            if (k < 1 || k > 9 || !kb[Key.Digit1 + (k - 1)].wasPressedThisFrame) return;
            if (g < 0 || g >= bag.Inv.Gear.Length || bag.Inv.Gear[g].Empty) return;
            No("the pistol is in its slot; drawing it comes with the window");
        }

        void Switch(ModeRule r)
        {
            string why = CannotWhy();
            if (why != "")
            {
                No(why);
                return;
            }
            Sfx.Play("cloth_pack_open", Me, 0.35f, 1.3f);
            if (r.Weapon)
            {
                r.ToWork(true, LoopModes.S.drawS);
                return;
            }
            int place = bag.Inv.Selected;
            EmptyHands(ref place);
            r.ToWeapon(place, LoopModes.S.drawS);
        }

        static string CannotWhy()
        {
            if (!LoopModes.HasWeapon) return "no weapon";
            if (MoveAct.Busy) return "he climbs, dives or lies";
            var him = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig : null;
            if (!him || !him.Mix) return "";
            if (him.Mix.Dead) return "dead";
            if (him.Mix.Climbing || him.Mix.ClimbExiting || him.Free && him.Free.OnWall) return "he climbs";
            return him.Player.Swimming ? "he swims" : "";
        }

        // the bar's own cold piece goes back into its place; all else is laid at his feet. A burning stick stays lit there
        void EmptyHands(ref int place)
        {
            bool fromBar = bag.FromBar != null && wood.Live == bag.FromBar && wood.Hands.Count <= 1 && !bag.FromBar.AnyHot;
            if (!fromBar && (wood.Hands.Count > 0 || wood.Dragged != null))
            {
                var lit = new List<Fire.WoodPiece>(wood.Hands);
                if (LayLit() || wood.DropAll() > 0) LoopSound.Play(LoopSound.PutDown, Me);
                if (LoopTorch.I) foreach (var p in lit) LoopTorch.I.KeepLit(p);
                place = -1;
            }
            if (haul && haul.Roped) haul.PutKey();
            if (grid && grid.Holding != GridBuild.Piece.None) grid.Hold(GridBuild.Piece.None);
            if (bag.Inv.Selected < 0) return;
            bag.HandBack(bag.Inv.Selected, -1);
            bag.Inv.Selected = -1;
        }

        // A dropped stick counts as held until it lies still (WoodFireHold, 8 s at most), and a held one warms the hands only. So a
        // burning stick is laid flat before him, a little to one side, by the rule that lays wood on a fire: it warms him as a fire from the next step on.
        // False: not a lone burning stick, or no plain ground there (a built floor, a drop, a steep bank): it falls, as before
        bool LayLit()
        {
            var p = wood.Live;
            if (p == null || wood.Dragged != null || wood.Hands.Count != 1 || !p.AnyHot) return false;
            var twin = wood.TwinOf(p);
            if (!twin || one == null || one.Valley == null || !one.Valley.Player || one.Valley.Ground == null) return false;
            var him = one.Valley.Player.transform;
            var ahead = him.forward;
            ahead.y = 0f;
            if (ahead.sqrMagnitude < 0.01f) return false;
            ahead.Normalize();
            var right = Vector3.Cross(Vector3.up, ahead);
            // to his right, where the camera looks past him; the left if that is no place for it; else straight ahead
            foreach (float side in new[] { 1f, -1f, 0f })
            {
                var at = him.position + ahead * FeetM + right * (side * AsideM);
                if (!Place(him, ref at)) continue;
                // out of the hand first: PutAway alone would toss it to where he looks
                wood.Hold.LetFall(twin, Vector3.zero);
                wood.PutAway(p);
                twin.Freeze();
                var outward = side == 0f ? right : (right * side + ahead * 0.4f).normalized;
                wood.PlaceAt(p, at, BurnsAtB(p) ? outward : -outward);
                laid.RemoveAll(l => l.P == p);
                // on other wood it belongs to that heap: only one that lies on the snow is kept in its place
                float snow = Mathf.Max(OnSnow(p.Mid, p).y, OnSnow(p.A, p).y, OnSnow(p.B, p).y);
                if (p.Mid.y - snow < WoodBodies.DropM + 0.04f) laid.Add(new Laid { P = p, At = p.Mid, Way = (p.B - p.A).normalized });
                return true;
            }
            return false;
        }

        sealed class Laid
        {
            public Fire.WoodPiece P;
            public Vector3 At;
            public Vector3 Way;
        }
        readonly List<Laid> laid = new List<Laid>();

        // The Lead's ruling: a burning stick laid by Tab rests where it is laid. As loose wood it is woken by the snow it melts and by its own
        // burning thinner, and on a slope it then goes downhill, some 0.4 m in a minute. So each time it is awake or has moved it is stilled over
        // its place again, before it is drawn, on the snow as it is now: it goes down with the snow and nowhere else.
        // Once it is out, taken up or put elsewhere it is loose wood again
        void KeepLaid()
        {
            for (int i = laid.Count - 1; i >= 0; i--)
            {
                var l = laid[i];
                var p = l.P;
                var gone = p.Mid - l.At;
                gone.y = 0f;
                bool there = wood.Bodies != null && one != null && one.Valley != null && one.Valley.Ground != null && wood.W.Pieces.Contains(p);
                if (!there || p.Held || p.Carried || !p.AnyHot || gone.magnitude > 0.3f)
                {
                    laid.RemoveAt(i);
                    continue;
                }
                var body = wood.Bodies.Of(p);
                if (gone.magnitude < 0.001f && (body == null || !body.Awake)) continue;
                // still first: a body that is awake writes its own place over the one given here
                wood.Bodies.Put(p, false);
                LayOnSnow(p, l);
                wood.Bodies.Put(p, false);
                wood.W.Moved(p);
            }
        }

        // both ends on the snow, its length kept, and lifted where the snow between them is higher
        void LayOnSnow(Fire.WoodPiece p, Laid l)
        {
            var half = l.Way * (p.Len * 0.5f);
            var way = (OnSnow(l.At + half, p) - OnSnow(l.At - half, p)).normalized;
            var mid = l.At;
            mid.y = -1e6f;
            for (int k = -2; k <= 2; k++)
            {
                var off = way * (p.Len * 0.25f * k);
                mid.y = Mathf.Max(mid.y, OnSnow(l.At + off, p).y - off.y);
            }
            p.A = mid - way * (p.Len * 0.5f);
            p.B = mid + way * (p.Len * 0.5f);
            p.Layout();
        }

        Vector3 OnSnow(Vector3 at, Fire.WoodPiece p)
        {
            at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z) + WoodFireRig.VisR(p);
            return at;
        }

        const float FeetM = 0.8f;
        const float AsideM = 0.55f;
        const float StepM = 0.6f;

        // plain ground there, about as high as where he stands, and nothing solid between
        bool Place(Transform him, ref Vector3 at)
        {
            var g = one.Valley.Ground;
            float ground = g.SurfaceHeight(at.x, at.z);
            float here = g.SurfaceHeight(him.position.x, him.position.z);
            // he sinks into soft snow, so his feet may be well under it; over it he stands on something built
            if (him.position.y > here + 0.3f || Mathf.Abs(ground - here) > StepM) return false;
            if (WoodFireRig.FloorOver != null && WoodFireRig.FloorOver(at.x, at.z) > ground) return false;
            at.y = ground;
            return !Walled(at + Vector3.up * 0.3f);
        }

        // which half of the stick has the flame: that end lies away from him, so his body does not hide it
        static bool BurnsAtB(Fire.WoodPiece p)
        {
            float a = 0f;
            float b = 0f;
            for (int i = 0; i < p.S.Length; i++)
            {
                if (p.S[i].S != Fire.SegState.Burning) continue;
                float along = (i + 0.5f) / p.S.Length;
                a += 1f - along;
                b += along;
            }
            return b >= a;
        }

        // something solid between his chest and that spot; the wood in his own hand is none
        bool Walled(Vector3 to)
        {
            var from = Me;
            var way = to - from;
            foreach (var hit in Physics.RaycastAll(from, way.normalized, way.magnitude, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform.IsChildOf(one.Valley.Player.transform)) continue;
                if (!hit.collider.GetComponentInParent<GE.Survival.Hold.HoldPiece>()) return true;
            }
            return false;
        }

        void BarBack(int place)
        {
            if (place < 0 || place >= bag.Inv.BarSlots || HandsFull || bag.Inv.Slots[place].Empty) return;
            bag.Select(place);
        }

        Vector3 Me => one != null && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position + Vector3.up * 1.1f : transform.position;

        // WHEEL-BAR-1 (switch play.wheel_bar): a wheel notch steps the four weapons as their keys 1-4 do, round at the ends
        int weaponAt;
        public int WeaponAt => weaponAt;
        public void WeaponStep(int dir)
        {
            if (!LoopModes.WeaponOut) return;
            weaponAt = ((weaponAt + dir) % 4 + 4) % 4;
            if (weaponAt == 1) No("no second weapon");
            else if (weaponAt == 2) { if (!GE.Survival.Inventory.OneWindow.On) No("no pistol"); else { int g = GE.Survival.Inventory.OneWindow.GearOf("pistol"); if (bag && g >= 0 && g < bag.Inv.Gear.Length && !bag.Inv.Gear[g].Empty) No("the pistol is in its slot; drawing it comes with the window"); } } // as its key: no pistol in its slot, nothing happens
            else if (weaponAt == 3) No("no grenades");
        }

        void No(string why)
        {
            LoopModes.Refusals++;
            LoopModes.RefusedWhy = why;
            Sfx.Play("cant_thud", Me, 0.4f, 0.95f);
        }

        void TakeDigits()
        {
            digitsMine = true;
            LoopInventory.DigitsTaken = true;
        }

        void GiveDigits()
        {
            if (!digitsMine) return;
            digitsMine = false;
            LoopInventory.DigitsTaken = false;
        }

        // the gun asks this between my Update and my LateUpdate: no shot, no aim, no reload. The one who had it before gets it back
        // in the same frame, so two who both wrap it never ask each other in a ring
        void HoldTrigger()
        {
            before = LoopGun.TriggerTaken;
            LoopGun.TriggerTaken = hold;
        }

        void GiveTrigger()
        {
            if (hold != null && LoopGun.TriggerTaken == hold) LoopGun.TriggerTaken = before;
            before = null;
        }
    }
}
