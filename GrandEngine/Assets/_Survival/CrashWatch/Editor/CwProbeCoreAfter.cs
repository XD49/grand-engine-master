using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Hud;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1, the Lead 12-27 on CORE-WORDS-1: after a hold on the core is over and the crosshair is off it, the core's claim on F
    //   must not stay on: the clothes teaching line (CrashWatch/ClothesTeach) and one craft line (the bench's "set the bench here") still come.
    //   Runs at the end of the hold gate (-cwCoreF), by the gate's own stand, hold and reading of the line over the bar. The game's own claim, not taken off.
    //   Two holds: a short one that takes nothing (0.6 s), and a whole one that takes the core.
    //   FORCED: the bench ghost is moved beside him by the gate, and for the craft line its wood count is set to 0 so it can be moved again.
    public static partial class CwProbe
    {
        static IEnumerator AfterHoldCF()
        {
            var r = CrashWatchRig.I; var craft = Object.FindAnyObjectByType<LoopCraft>(); var fd = FrozenDead.I; var se = CrashWatchSearch.I;
            Say("=== ONE-WORLD-1 on CORE-WORDS-1: after a hold on the core, the crosshair off it: the clothes line and a craft line still come (the core's own claim, not taken off) ===");
            if (!craft || slCF == null) { Check22(false, "after the hold: the world has the craft part and the sleeper"); yield break; }
            foreach (float holdS in new[] { 0.6f, 3f })
            {
                string nm = holdS < 1f ? "after a short hold (nothing taken)" : "after the hold that takes the core";
                ClaimCF(true); FreshCF(); while (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); yield return null; }
                foreach (var l in W.Hands.ToList()) { W.Hands.Remove(l); l.Held = false; W.W.Pieces.Remove(l); }
                if (craft.PlacingBench) craft.SetBench(); craft.ListShown = false; yield return Seconds(0.5f);
                var core = slCF.CorePos; yield return StandCF(-55f, 1.9f, core); yield return null; yield return null; bool onCore = slCF.Aimed && ownCF > 2;
                yield return HoldCF(holdS); bool took = tookCF > 0f;
                // the bench ghost beside him, away from the core (FORCED), and the crosshair turned to it
                var me = T.Player.transform.position; var away = Flat(me - core).normalized; float reach = craft.settings ? craft.settings.benchReachM : 2f; var o = me + away * Mathf.Min(1.5f, reach * 0.7f); o.y = r.GroundY(o.x, o.z); float yaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
                if (craft.TheBench == null) craft.OfferBench(o, yaw);
                var b = craft.TheBench; if (b == null) { Check22(false, nm + ": there is a bench ghost"); continue; }
                b.At = o; b.Yaw = yaw; if (b.Root) b.Root.SetPositionAndRotation(o, Quaternion.Euler(0f, yaw, 0f));
                yield return GateInput.LookAt(T.Camera, o + Vector3.up * 0.35f, 0.5f, 120); yield return null; yield return null; yield return null;
                // the claim: asked in the game's own frame (ownCF), F up, for 1 s
                int ownMax = 0; bool aimedCore = false; { float t = Time.time; while (Time.time - t < 1f) { ownMax = Mathf.Max(ownMax, ownCF); aimedCore |= slCF.Aimed; yield return null; } }
                Say($"  {nm}: the crosshair was on the core {onCore}, core taken {took}; then turned to the bench ghost {Flat(o - me).magnitude:0.0} m behind him (FORCED: the ghost put there): the sleeper's aimed mark {aimedCore}{(took && aimedCore ? " (left over: not written again once the core is taken)" : "")}, F is the core's for {ownMax} frames, the core's word now \"{FKey.CoreWord}\"");
                Check22(onCore && took == (holdS > 1f), nm + $": the hold was on the core and {(holdS > 1f ? "took it" : "took nothing")}");
                // the sleeper's own Aimed is not judged: once the core is taken it is not written again and stays as it was (the claim asks "not taken" and "aimed this frame" beside it)
                Check22(ownMax == 0 && (took || !aimedCore), nm + ": the crosshair off the core, the core's claim on F is off");
                // the clothes teaching line: the bench under his aim
                var lines = new List<string>(); { float t = Time.time; while (Time.time - t < 8f && !lines.Any(x => x.StartsWith("the bench:") || x.StartsWith("F: make"))) { Add1(lines, DrawnCF(HudParts.Message)); yield return null; } }
                Say($"  {nm}, the clothes line: bench aimed {craft.BenchAimed()}, built {b.Built}, wood on it {b.Filled}, clothes on {FrozenDead.ClothesOn}, the list shown {craft.ListShown}, a search place aimed {(se && se.Aimed != null)}, a soldier aimed {(fd && fd.Aimed != null)}; line over the bar [{string.Join(" | ", lines)}]");
                Check22(lines.Any(x => x.StartsWith("the bench:") || x.StartsWith("F: make")), nm + ": the clothes teaching line comes (\"the bench: ...\")");
                Check22(!lines.Any(x => x == CoreLineCF || x.Contains("the core:")), nm + ": the line over the bar no longer names the core");
                // one craft line: the bench being set down
                int filled = b.Filled; b.Filled = 0; craft.StartBench(); yield return null; yield return null; bool placing = craft.PlacingBench;
                lines.Clear(); { float t = Time.time; while (Time.time - t < 5f && !lines.Any(x => x.Contains("set the bench here"))) { Add1(lines, DrawnCF(HudParts.Message)); yield return null; } }
                Say($"  {nm}, the craft line: FORCED: the ghost's wood count {filled} set to 0 and its setting down started by the gate: the ghost follows him {placing}; line over the bar [{string.Join(" | ", lines)}]");
                Check22(placing && lines.Any(x => x.Contains("set the bench here")), nm + ": the craft line comes (\"left mouse or F: set the bench here\")");
                if (craft.PlacingBench) craft.SetBench(); if (craft.TheBench != null) craft.TheBench.Filled = filled; yield return Seconds(0.5f);
            }
            if (craft.TheBench != null) { craft.TheBench.At += Vector3.right * 60f; if (craft.TheBench.Root) craft.TheBench.Root.position += Vector3.right * 60f; }
        }
    }
}
