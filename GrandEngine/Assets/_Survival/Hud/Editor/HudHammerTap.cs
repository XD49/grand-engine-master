using System.Collections;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-1 (6): the right mouse button with the hammer, played by the virtual mouse and keyboard in the seeded world. Run with
    // the director's rows (-mySwitches: grid.frame on). FORCED: noon and clear, a hammer laid on the bar, one slab set by the check
    // to have a piece to aim at, the creatures that hunt him stopped.
    public static partial class HudGate
    {
        public static void HammerTap()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1500;
            Begin("hammer_tap.txt", RunHammerTap());
        }
        static IEnumerator RightFor(int frames, double s) { GateInput.Right(true); if (s > 0) yield return RealS(s); else yield return Frames(frames); GateInput.Right(false); yield return Frames(4); }

        // real seconds: the builder's tap and hold times are real time, the check's own clock is the game's
        static IEnumerator RealS(double s) { float to = Time.unscaledTime + (float)s; while (Time.unscaledTime < to) { Keep(); yield return null; } }

        static IEnumerator RunHammerTap()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bag.Inv; var g = Object.FindAnyObjectByType<GridBuild>();
            Say(g && GridBuild.FrameOn, $"his rows are read: grid.frame {GridBuild.FrameOn}"); if (!g || !GridBuild.FrameOn) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var hull = O.Valley.Player.transform.position; var from = hull + new Vector3(40f, 0f, 0f);
            O.Move.Place(Ground(from), 0f); var cam = O.Valley.Camera; if (cam) cam.ResetView(0f); yield return Kept(2);
            if (g.Hammers == 0) Lay(v, GridBuild.HammerId, 1, 0);
            int slot = -1; for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == GridBuild.HammerId) slot = i;
            Say(slot >= 0, $"a hammer lies on the bar (place {slot + 1})"); if (slot < 0) yield break;
            if (v.Selected != slot) bag.Select(slot); yield return Kept(1);
            Say(g.HammerInHand && !LoopModes.WeaponOut, $"the hammer is in the hand, no weapon out; the mouse is {Cursor.lockState}; a frame takes {Time.unscaledDeltaTime * 1000f:0} ms");

            GridBuild.GateLocked = Cursor.lockState != CursorLockMode.Locked; if (GridBuild.GateLocked) Log("   --   no window here, the mouse cannot be locked: the builder is told it is the game's (GridBuild.GateLocked), then the buttons and keys below are the virtual mouse and keyboard, read by the game's own lines");
            // a slab 4 m ahead to aim at
            var at = Ground(from + Vector3.forward * 4f); var slab = g.SetSlab(at, 0f, g.slabR); yield return Kept(1);
            Say(slab != null && g.Slabs.Count >= 1, "a slab is set 4 m ahead (by the check)"); 
            yield return GateInput.LookAt(cam, at + Vector3.up * 0.1f, 1f, 240); yield return Frames(5);

            // ===== a tap: the menu, and nothing is taken back =====
            Log($"   --   the game's clock runs at {Time.timeScale:0.##} times real time here; the tap time is {HammerSettings.Live.takeHoldS:0.##} s real");
            int opens = g.MenuOpens, removed = g.Removed, refused = g.Refused, placed = g.Placed, slabs = g.Slabs.Count;
            yield return RightFor(2, 0);
            Say(g.MenuOpen && g.MenuOpens == opens + 1 && g.MenuTaps == 1, $"a tap of the right mouse button opens the build menu (opens {g.MenuOpens - opens}, taps {g.MenuTaps})");
            Say(g.Removed == removed && g.Slabs.Count == slabs && g.Refused == refused, $"the tap took nothing back with the slab under the crosshair (removed {g.Removed - removed}, slabs {g.Slabs.Count})");
            yield return Kept(1.5);
            Say(g.MenuOpen, $"it stays up with the button let go; the mouse is free ({Cursor.lockState})");
            // a click in the open menu, beside the pieces (the top left corner of the screen): no piece is set, the camera is not taken
            float yaw0 = cam ? cam.Yaw : 0f, pitch0 = cam ? cam.Pitch : 0f;
            yield return GateInput.ClickAt(new Vector2(30f, Screen.height - 30f)); yield return Frames(4);
            GateInput.At(new Vector2(Screen.width * 0.5f + 200f, Screen.height * 0.5f + 100f)); yield return Frames(6);
            Say(g.MenuOpen && g.Placed == placed && g.Slabs.Count == slabs && (!cam || (Mathf.Abs(Mathf.DeltaAngle(cam.Yaw, yaw0)) < 0.01f && Mathf.Abs(cam.Pitch - pitch0) < 0.01f)),
                $"a left click in the open menu, off the pieces: nothing set (placed {g.Placed - placed}), the menu still up, the mouse still free ({Cursor.lockState}), the view not turned by the mouse moving after it");
            yield return RightFor(2, 0);
            Say(!g.MenuOpen && g.MenuOpens == opens + 1 && g.Removed == removed, "a second tap shuts it, and takes nothing back");
            yield return Kept(0.5);
            // Esc shuts it too
            yield return RightFor(2, 0); bool up = g.MenuOpen; yield return GateInput.Tap(Key.Escape); yield return Frames(3);
            Say(up && !g.MenuOpen, "opened by a tap again, Esc shuts it");
            yield return Kept(0.5);

            // ===== the button held: the take-back of before =====
            yield return GateInput.LookAt(cam, at + Vector3.up * 0.1f, 1f, 240); yield return Frames(5);
            opens = g.MenuOpens; removed = g.Removed; refused = g.Refused;
            yield return RightFor(0, 0.8);
            Say(!g.MenuOpen && g.MenuOpens == opens && g.Removed == removed + 1 && g.Refused == refused && g.Slabs.Count == slabs - 1, $"the button held 0.8 s (real time): no menu, the slab under the crosshair is taken back, once (removed {g.Removed - removed}, refused {g.Refused - refused}; '{g.LastLine}')");
            // ===== Q held, as before =====
            yield return Kept(0.5);
            GateInput.Hold(GridBuild.MenuKey, true); yield return RealS(0.8);
            Say(g.MenuOpen, $"holding {GridBuild.MenuKey} still opens it");
            GateInput.Hold(GridBuild.MenuKey, false); yield return Frames(4);
            Say(!g.MenuOpen, $"letting {GridBuild.MenuKey} go shuts it, as before");
            // ===== no hammer in the hand =====
            bag.Select(slot); yield return Kept(1);
            opens = g.MenuOpens;
            yield return RightFor(2, 0);
            Say(!g.HammerInHand && !g.MenuOpen && g.MenuOpens == opens, "the hammer out of the hand: a right tap opens nothing");
            Log("   --   NOT played here: a weapon out (the right button is then read as before, by the code's one line), the sign's words on screen, and whether the mouse is freed and taken again (no window here)");
        }
    }
}
