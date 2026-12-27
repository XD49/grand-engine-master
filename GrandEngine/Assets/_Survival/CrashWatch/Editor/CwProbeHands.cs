using System.Collections;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // RIFLE-RULE-1 (office, 12-27): the world's rule that puts the rifle away, in the combined world, headless. cw40 never presses a bar key
    // with the rifle out, and SleeperWorldGate (which does) needs a window. The bar keys are real key taps through the input system; the
    // carried piece and the picked place are set by code (said so). Run with -cw40 -cwHands1 (the cw40 world start, then this instead).
    public static partial class CwProbe
    {
        static bool CwHands1 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHands1") >= 0;

        static IEnumerator RunHands1()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; phase30 = "RIFLE-RULE-1";
            yield return Up6(); var pat = CrashWatchPatrol.I;
            { float t = Time.time; while ((pat == null || !pat.Armed || !pat.Gun || !pat.Gun.Ready) && Time.time - t < 240f) { pat = CrashWatchPatrol.I; yield return null; } }
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var w = W;
            Say($"=== RIFLE-RULE-1, Survival_Loop seed {(T ? T.Seed : -1)}: the hands rule of the world's rifle ===");
            if (pat == null || !pat.Armed || !inv || inv.Inv == null || !w) { Say($"the world did not come up whole (patrol armed {pat != null && pat.Armed}, pack {inv != null}, wood {w != null})"); End32("NO RUN", "", ""); yield break; }
            var gun = pat.Gun; var I = inv.Inv;
            Time.captureFramerate = 30; yield return Seconds(1f);
            Pump32(true); GateInput.Begin(); yield return null; yield return null;
            IEnumerator Wait(System.Func<bool> ok, float s) { float t = Time.time; while (!ok() && Time.time - t < s) yield return null; }
            string Hands() => $"gun on {gun.enabled}, frame {gun.FrameNow}, place {I.Selected}, held shown {(gun.Held ? gun.Held.gameObject.activeSelf.ToString() : "none")}";

            Check22(pat.HasRifle && gun.enabled && gun.FrameNow == GunFrame.Rifle && I.Selected < 0, $"1: at the start the rifle is out, hands empty (FORCED: in his hands from the start, as in cw40) ({Hands()})");

            yield return GateInput.Tap(GateInput.Digit(0)); yield return Wait(() => !gun.enabled && I.Selected == 0, 2f);
            Check22(!gun.enabled && I.Selected == 0, $"2: key 1 (a real tap): the bar's first place is picked and the rifle goes away ({Hands()})");

            yield return GateInput.Tap(GateInput.Digit(0)); yield return Wait(() => gun.enabled && I.Selected < 0, 2f);
            Check22(gun.enabled && I.Selected < 0 && gun.FrameNow == GunFrame.Rifle, $"3: key 1 again: the hands are empty and the rifle comes out ({Hands()})");

            WoodPiece piece = null; foreach (var p in w.W.Pieces) if (p != null && !p.Held && !p.Carried) { piece = p; break; }
            if (piece == null) Check22(false, "4: no wood piece to carry");
            else
            {
                piece.Carried = true; yield return Wait(() => !gun.enabled, 2f);
                Check22(!gun.enabled && I.Selected < 0, $"4: a piece carried (FORCED by code: {piece.Name} marked carried): the rifle goes away ({Hands()})");
                piece.Carried = false; yield return Wait(() => gun.enabled, 2f);
                Check22(gun.enabled && gun.FrameNow == GunFrame.Rifle, $"5: the piece put down: the rifle comes out again ({Hands()})");
            }

            I.Selected = 2; yield return Wait(() => !gun.enabled, 2f);
            Check22(!gun.enabled, $"6: a bar place picked by code (place 3): the rifle goes away ({Hands()})");
            I.Selected = -1; yield return Wait(() => gun.enabled, 2f);
            Check22(gun.enabled && gun.FrameNow == GunFrame.Rifle, $"7: the place let go: the rifle comes out again ({Hands()})");

            End32(fails22 == 0 ? "HANDS OK" : "HANDS RED", "", "");
        }
    }
}
