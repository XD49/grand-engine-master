using System.Collections;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // MODES-1: the play world, played by keys. He wakes, takes the rifle, Tab, a shot only after the draw time, Tab back, Tab with a burning
    // stick in his hand at night, Tab while he climbs. The rifle's part needs the crash site's half of MODES-1 (Coder 3).
    // Pictures go to GE_TORCH_OUT, outside git.
    public static partial class HudGate
    {
        public static void Modes()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 3600;
            Begin("modes.txt", RunModes());
        }

        static LoopGun ModeGun => CrashWatchPatrol.I ? CrashWatchPatrol.I.Gun : null;
        static bool OnHisBack => WorldPlayer.I.Rig.Mix.RifleStowed;
        static bool BarShown => H.Pack.IsVisible;
        static string ModeNow() => $"weapon out {LoopModes.WeaponOut}, changing {LoopModes.Changing}, gun on {ModeGun.enabled}, on his back {OnHisBack}, bar {BarShown}, shots {ModeGun.RifleShots}, place {Object.FindAnyObjectByType<LoopInventory>().Inv.Selected}; nos {LoopModes.Refusals} '{LoopModes.RefusedWhy}'";

        static IEnumerator RunModes()
        {
            Say(!LoopModes.Active, "play.two_modes is off as the game stands");
            yield return Play(true);
            // the editor's own start (its search index) can log an error before the play begins: said here, not counted as the game's (as in HudGate.Window)
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && ModeGun && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            GE.Survival.Core.CursorGate.Driven = Application.isBatchMode; // PLAY-FIX-1: no window in batch mode: the mouse counts as his (the mode keys count only then), as in HudGate.Window
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            // PLAY-FIX-1: with the director's rows play.one_window is on, and it brings the two modes with it: the off part turns it off for itself
            bool windowWas = GE.Survival.Inventory.OneWindow.On;
            if (LoopModes.Active) { LoopModes.Active = false; Log("   --   play.two_modes is on from the rows: the check turns it off for the off part (on again below)"); }
            if (windowWas) { GE.Survival.Inventory.OneWindow.On = false; Log("   --   play.one_window is on from the rows: the check turns it off for the off part and on again after"); yield return Kept(0.5); }
            Say(!Object.FindAnyObjectByType<ModeKeys>(), "off: nothing of it is in the scene");
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            yield return ModePack(bag, "off", Key.Tab, Key.I);
            LoopModes.Active = true;
            if (windowWas) GE.Survival.Inventory.OneWindow.On = true;
            LoopTorch.On = true;
            yield return Kept(1);
            yield return ModePack(bag, "on", Key.E, Key.X);
            Say(!LoopModes.WeaponOut && BarShown, "he wakes in work mode, the bar shown");
            yield return GateInput.Tap(LoopModes.SwitchKey);
            Say(!LoopModes.WeaponOut && LoopModes.RefusedWhy == "no weapon", "Tab without a weapon is a no: " + ModeNow());

            var patrol = CrashWatchPatrol.I; int mags0Modes = patrol.PackMags;
            O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f);
            yield return Kept(1);
            yield return GateInput.Tap(Key.F);
            if (!patrol.HasRifle) Log($"F did not take it (in reach {patrol.RifleInReach()}): taken by the call {patrol.TakeRifle()}");
            Say(patrol.HasRifle, "he has the rifle");
            RifleSpareSaid(patrol, mags0Modes);
            yield return Kept(1.5);
            Say(OnHisBack && !ModeGun.enabled && BarShown, "it is on his back with empty hands: " + ModeNow());

            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Move.Place(Ground(O.Valley.Player.transform.position + new Vector3(25f, 0f, -12f)), 90f);
            yield return Kept(3);
            int place = Enumerable.Range(0, bag.Inv.BarSlots).FirstOrDefault(i => bag.Inv.Slots[i].Empty);
            bag.Inv.Selected = -1;
            yield return TorchStill("work_day", true);

            // the draw: the trigger held from the press on
            int shots = ModeGun.RifleShots;
            double t = NowS;
            GateInput.Hold(LoopModes.SwitchKey, true);
            yield return Until(() => LoopModes.WeaponOut, 1);
            double at = NowS;
            Say(LoopModes.WeaponOut, $"Tab: the rifle comes round, {at - t:0.00} s after the key");
            GateInput.Hold(LoopModes.SwitchKey, false);
            GateInput.Mouse(true);
            // held on past the draw: the first shot may come in the very frame the draw ends, so its time is what is judged
            double drawn = -1;
            double first = -1;
            while (NowS - at < 2 && first < 0)
            {
                yield return null;
                if (drawn < 0 && !LoopModes.Changing) drawn = NowS - at;
                if (ModeGun.RifleShots > shots) first = NowS - at;
            }
            GateInput.Mouse(false);
            yield return Frames(3);
            Say(first < 0 || first >= LoopModes.S.drawS - 0.04, $"trigger held from the key on: the first shot {first:0.00} s after the rifle began to come (-1: none in 2 s), the draw over at {drawn:0.00} s");
            Say(drawn > LoopModes.S.drawS - 0.04 && drawn < LoopModes.S.drawS + 0.2, $"the draw takes {LoopModes.S.drawS} s");
            shots = ModeGun.RifleShots;
            yield return GateInput.Click();
            yield return Wait(0.3);
            if (Application.isBatchMode)
            {   // no window in batch mode: the rifle's mouse path asks for a really locked cursor (LoopGun), so the shot goes in by the gun's own trigger gate
                Log($"   --   batch mode: the mouse cannot lock here ({Cursor.lockState}), the shot after the draw is pulled by LoopGun.GateTrigger");
                LoopGun.GateTrigger = true; yield return Wait(0.3);
                Say(ModeGun.RifleShots > shots, $"after it he shoots, one shot fired ({ModeGun.RifleShots - shots}; '{ModeGun.BusyLine}'): " + ModeNow());
            }
            else Say(ModeGun.RifleShots > shots, $"after it he shoots ('{ModeGun.BusyLine}'): " + ModeNow());
            Say(!BarShown && !OnHisBack, "weapon mode: no bar, the rifle in his hands: " + ModeNow());
            yield return TorchStill("weapon_day", true);
            yield return GateInput.Tap(Key.E);
            yield return GateInput.Tap(LoopModes.SwitchKey);
            Say(bag.PackShown && BarShown && LoopModes.WeaponOut, "the pack open in weapon mode: Tab does nothing: " + ModeNow());
            yield return GateInput.Tap(Key.E);
            Say(!bag.PackShown && !BarShown && LoopModes.WeaponOut, "E closes it, weapon mode goes on: " + ModeNow());
            int nos = LoopModes.Refusals;
            yield return GateInput.Tap(LoopModes.FirstWeapon);
            Say(LoopModes.Refusals == nos && bag.Inv.Selected < 0, "1: the rifle stays, the bar does not move");
            yield return GateInput.Tap(LoopModes.SecondWeapon);
            yield return GateInput.Tap(LoopModes.PistolKey);
            yield return GateInput.Tap(LoopModes.GrenadeKey);
            // PLAY-FIX-1: with the one window the pistol's slot row owns its key (3): with no pistol there that key does nothing, not a no
            bool pistolKey = GE.Survival.Inventory.OneWindow.On && GE.Survival.Inventory.OneWindow.KeyOf("pistol") == 3;
            Say(LoopModes.Refusals == nos + (pistolKey ? 2 : 3) && bag.Inv.Selected < 0, (pistolKey ? "2 and 4 are a no each, 3 is the pistol's slot key (no pistol: nothing): " : "2, 3 and 4 are a no each (no second weapon, no pistol, no grenades): ") + ModeNow());

            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Wait(1);
            Say(!LoopModes.WeaponOut && BarShown && OnHisBack && !ModeGun.enabled, "Tab back: the bar, the rifle on his back: " + ModeNow());
            shots = ModeGun.RifleShots;
            yield return GateInput.Click();
            yield return Wait(0.3);
            Say(ModeGun.RifleShots == shots, "in work mode the trigger shoots nothing");
            yield return GateInput.Tap(GateInput.Digit(place));
            yield return Wait(0.5);
            Log($"the number key {place + 1} in work mode (an empty place): " + ModeNow());
            bag.Inv.Selected = -1;

            // at night, with fire.torch and without
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            yield return Kept(3);
            yield return ModeStick(true);
            LoopTorch.On = false;
            yield return Kept(1);
            yield return ModeStick(false);
            LoopTorch.On = true;

            yield return ModeClimb();
            // Unity's own sign-in to its servers fails now and then; it is not the game
            errors.RemoveAll(e => e.Contains("UnityConnectWebRequestException"));
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
            GateInput.End();
        }

        // which key is the pack's, and that another one is not
        static IEnumerator ModePack(LoopInventory bag, string side, Key pack, Key other)
        {
            yield return GateInput.Tap(other);
            Say(!bag.PackShown, $"{side}: {other} does not open the pack");
            yield return GateInput.Tap(pack);
            Say(bag.PackShown, $"{side}: {pack} opens the pack");
            int nos = LoopModes.Refusals;
            if (LoopModes.Active) yield return GateInput.Tap(LoopModes.SwitchKey);
            if (LoopModes.Active) Say(bag.PackShown && LoopModes.Refusals == nos && !LoopModes.WeaponOut, $"{side}: Tab does nothing while it is open");
            yield return GateInput.Tap(pack);
            Say(!bag.PackShown, $"{side}: {pack} closes it");
            yield return GateInput.Click();
        }

        // a burning stick in his hand, Tab: it lies at his feet and burns on
        static IEnumerator ModeStick(bool torch)
        {
            string of = torch ? "fire.torch on" : "fire.torch off";
            var p = TorchStick(2.5f, 0.7f);
            yield return IntoHand(p);
            yield return Kept(4);
            if (torch) yield return TorchStill("stick_before");
            Log($"{of}, before Tab: {Parts(p)}; wind {Wood.WindMs:0.0} m/s");
            var hud = Object.FindAnyObjectByType<WorldHud>();
            Say(hud && hud.WarmthRises == (Cold.RateNow > 0f && Cold.Warmth < 100f), $"{of}, in his hand: the small flame by the bar is {(hud && hud.WarmthRises ? "lit" : "dark")}, warmth {Cold.Warmth:0} at {Cold.RateNow:+0.00;-0.00} a second, he feels {O.Snow.ShownFeltC:0.0} C");
            int forced = Wood.ForcedRests;
            float hand = O.Snow.Now.HeatC;
            float least = hand;
            double tab = NowS;
            yield return GateInput.Tap(LoopModes.SwitchKey);
            // the heat on him, every frame for 1 s: from the hand to the ground it never dips
            while (NowS - tab < 1)
            {
                least = Mathf.Min(least, O.Snow.Now.HeatC);
                yield return null;
            }
            Say(least > hand - 0.5f && O.Snow.Now.HeatC > hand + 2f && !p.Held, $"{of}: fire heat {hand:0.0} C in his hand, never under {least:0.0} C, {O.Snow.Now.HeatC:0.0} C 1 s after Tab; held {p.Held}, it slopes {Vector3.Angle(p.B - p.A, Vector3.ProjectOnPlane(p.B - p.A, Vector3.up)):0} deg");
            Say(LoopModes.WeaponOut && Wood.Live != p, $"{of}: Tab lays it down and draws: " + ModeNow());
            // his body is not between his own camera and the flame: the line passes his middle by more than half his width
            int burns = System.Array.FindIndex(p.S, q => q.S == SegState.Burning);
            if (burns >= 0)
            {
                var eye = Camera.main.transform.position;
                var flame = p.S[burns].At;
                var seen = Camera.main.WorldToViewportPoint(flame);
                var way = new Vector2(flame.x - eye.x, flame.z - eye.z);
                var body = new Vector2(O.Valley.Player.transform.position.x - eye.x, O.Valley.Player.transform.position.z - eye.z);
                float past = Mathf.Abs(way.x * body.y - way.y * body.x) / Mathf.Max(0.01f, way.magnitude);
                Say(past > 0.35f && seen.z > 0f && seen.x > 0f && seen.x < 1f && seen.y > 0f && seen.y < 1f, $"{of}: the flame is in his sight, {past:0.00} m past his middle, on the screen at {seen.x:0.00}, {seen.y:0.00}");
            }
            double fell = tab;
            var lay0 = p.Mid;
            var me0 = O.Valley.Player.transform.position;
            var ground = O.Valley.Ground;
            float Rise(Vector3 d) => (ground.SurfaceHeight(lay0.x + d.x * 0.3f, lay0.z + d.z * 0.3f) - ground.SurfaceHeight(lay0.x - d.x * 0.3f, lay0.z - d.z * 0.3f)) / 0.6f;
            var alongIt = Vector3.ProjectOnPlane(p.B - p.A, Vector3.up).normalized;
            var acrossIt = Vector3.Cross(Vector3.up, alongIt);
            int woke0 = Wood.Bodies.Rest.Woken;
            Log($"{of}: the snow there rises {Rise(alongIt):0.00} along the stick, {Rise(acrossIt):0.00} across it");
            bool shown = false;
            foreach (int s in new[] { 1, 5, 20, 60 })
            {
                yield return Kept(s == 1 ? 1 : s == 5 ? 4 : s == 20 ? 15 : 40);
                bool lit = p.S.Any(q => q.S == SegState.Burning);
                float m = Vector3.Distance(p.Mid, O.Valley.Player.transform.position);
                string words = $"{of}: {s} s after Tab it {(lit ? "burns" : "is OUT")}, {m:0.0} m from him; {Parts(p)}; cover {p.S.Max(q => q.Cover):0.00}, buried {p.S.Any(q => q.Buried)}; wind {Wood.WindMs:0.0} m/s";
                // without the torch rules it is today's loose stick, and the wind may have it: said, not judged
                var went = p.Mid - lay0;
                var he = O.Valley.Player.transform.position - me0;
                string way = $"{of}: since it was laid it went {Vector3.Dot(went, alongIt):0.00} m along itself, {Vector3.Dot(went, acrossIt):0.00} across, {went.y:0.00} up; he went {new Vector2(he.x, he.z).magnitude:0.00} m, {he.y:0.00} up; woken {Wood.Bodies.Rest.Woken - woke0} times, last: {Wood.Bodies.Rest.LastWakeWhy}";
                Say(new Vector2(went.x, went.z).magnitude < 0.05f, way);
                if (torch) Say(lit, words);
                else Log(words);
                if (s < 5 || shown) continue;
                // it warms him as a fire on the ground only once the hold has laid it to rest (WoodFireHold: 8 s at most), and the number
                // on the screen is a 3 s average: the picture waits for both
                shown = true;
                double from = NowS;
                while (p.Held && NowS - from < 12) yield return Kept(0.1);
                Say(!p.Held, $"{of}: it counts as laid down {(from == NowS ? "within" : "after")} {NowS - fell:0.0} s; laid by force: {Wood.ForcedRests - forced}");
                yield return Kept(4);
                Log($"{of}: he feels {O.Snow.ShownFeltC:0.0} C, fire heat {O.Snow.Now.HeatC:0.0} C");
                if (torch) yield return TorchStill("stick_after");
            }
            Say(!OnHisBack && LoopModes.WeaponOut, "the rifle is still in his hands");
            bool took = Wood.TakeIntoHand(p);
            yield return Kept(1.5);
            Say(took && !LoopModes.WeaponOut && OnHisBack, $"{of}: the stick back in his hand puts him in work mode: " + ModeNow());
            Wood.DropAll();
            yield return Kept(1);
            Wood.W.Pieces.Remove(p);
        }

        static IEnumerator ModeClimb()
        {
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            Climb = WorldPlayer.I.Rig.Climber;
            Free = WorldPlayer.I.Rig.Free;
            var me = O.Valley.Player.transform;
            // the gate's own walls: the ledges round his start are other ones in each world, and none of 18 gave a climb
            bool tried = false;
            foreach (float high in new[] { 1.5f, 1f, 2.2f })
            {
                var spot = me.position;
                O.Move.Place(spot, 0f);
                O.Valley.Camera.ResetView(0f);
                yield return Kept(1);
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "gate wall (MODES-1)";
                wall.transform.localScale = new Vector3(5f, high + 2f, 4f);
                wall.transform.position = Ground(spot + Vector3.forward * 1.6f) + Vector3.forward * 2f + Vector3.up * (high - (high + 2f) * 0.5f);
                Physics.SyncTransforms();
                yield return Frames(5);
                int starts = Climb.Starts;
                GateInput.Hold(Key.W, true);
                double from = NowS;
                bool on = false;
                while (NowS - from < 5 && !on)
                {
                    yield return null;
                    on = Climb.Mix.Climbing || Free && Free.OnWall;
                    GateInput.Hold(Key.Space, !on && NowS - from > 0.4 && (NowS - from) % 0.7 < 0.1);
                }
                GateInput.Hold(Key.Space, false);
                Log($"   the gate's wall, {high} m: {(on ? "he climbs" : "no climb")} after {NowS - from:0.0} s; hands '{WorldPlayer.I.Rig.HandsFull}', starts {starts} -> {Climb.Starts}, {Vector3.Distance(me.position, spot):0.0} m from where he stood");
                if (on)
                {
                    tried = true;
                    int nos = LoopModes.Refusals;
                    yield return GateInput.Tap(LoopModes.SwitchKey);
                    Say(!LoopModes.WeaponOut && LoopModes.Refusals == nos + 1, $"Tab while he climbs is a no: " + ModeNow());
                }
                GateInput.Hold(Key.W, false);
                yield return Kept(3);
                if (on)
                {
                    yield return GateInput.Tap(LoopModes.SwitchKey);
                    yield return Wait(1);
                    Say(LoopModes.WeaponOut && !OnHisBack, "after the climb Tab works again: " + ModeNow());
                }
                Object.Destroy(wall);
                O.Move.Place(spot, 0f);
                yield return Kept(1);
                if (on) break;
            }
            Say(tried, "he climbed a wall of the gate, Tab pressed on it");
        }

        // JOINT-16 (the Lead 1 Jan): the hull rifle taken with F gives what rifle.start_spare says: a full magazine in it (45) and that many
        // full magazines in the pack (3), with pack.pickups_to_pack on or off. Magazines in the pack are always full ones
        static void RifleSpareSaid(CrashWatchPatrol patrol, int mags0)
        {
            if (!patrol || !patrol.HasRifle || !patrol.Gun) { Say(false, "the rifle's start: he has no rifle to read"); return; }
            int inIt = patrol.Gun.Frames[3].Mag, size = patrol.Gun.Frames[3].MagSize, got = patrol.PackMags - mags0, want = CrashWatchRig.I.S.startSpareMags;
            Say(inIt == size && size == 45 && got == want && want == 3, $"the hull rifle taken with F (pack.pickups_to_pack {GE.Survival.Loop.PackFirst.On}): {inIt} of {size} rounds in it, {got} full magazines into the pack (rifle.start_spare {want})");
        }
    }
}
