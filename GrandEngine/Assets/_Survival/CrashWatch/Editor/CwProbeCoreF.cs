using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Hud;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CORE-F-1 (Coder 4, the Lead's yes 12-27): one hold of F at the core does one thing. In the crash world, by the real F key and the mouse.
    // WINDOWED: Unity -projectPath . -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwCoreF -cwSeed 1
    // Every hold twice on the same things: the claim on, then the claim taken off (the game before the mend), so each check is seen able to fail.
    public static partial class CwProbe
    {
        static bool CwCoreF => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCoreF") >= 0;
        static GameHud hudCF; static LoopInventory invCF; static SwarmSleeper slCF;
        static readonly List<string> promptsCF = new List<string>(), wordsCF = new List<string>(), barCF = new List<string>();
        static bool downCF, hotCF; static int stuckCF; static float tookCF; static bool dipCF, aimedCF; static string aimNoteCF = "", promptFirstCF = "";
        const string AskCF = "F hold to take the core", UsedCF = "F let go, then hold to take the core"; static string heldLastCF = "";
        // the drawn prompt: what he reads with the used hold still down at the core, and after F is let go
        static bool SaidUsedCF() => heldLastCF == UsedCF && promptsCF.Count > 0 && promptsCF[promptsCF.Count - 1] == AskCF;
        static void Add1(List<string> l, string s) { if (!string.IsNullOrEmpty(s) && (l.Count == 0 || l[l.Count - 1] != s)) l.Add(s); }
        static string DrawnCF(string part) => hudCF.OnScreen.Contains(part) ? hudCF.Written(part) : "";
        static string PromptCF() { string w = DrawnCF(HudParts.PromptWord), k = DrawnCF(HudParts.PromptKey); return w == "" ? "" : (k + " " + w).Trim(); }
        static string BagCF() => $"stored {invCF.Stored}, gathered {invCF.Gathered}, sticks {invCF.Inv.CountOf("stick")}, cobbles {invCF.Inv.CountOf("cobble")}, in the hands {W.Hands.Count}";
        // the ice taken off with no thaw: no beat, so no Watcher and no raid
        static void FreshCF()
        {
            if (slCF.Taken) slCF.LoseCore?.Invoke(); slCF.Refreeze(); slCF.GateLit = 0; SwarmSleeper.GateBlastOff = true;
            typeof(SwarmSleeper).GetMethod("IceOff", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(slCF, null);
        }
        static IEnumerator StandCF(float deg, float outM, Vector3 look)
        {
            var dir = Quaternion.Euler(0f, deg, 0f) * slCF.transform.forward; var p = slCF.Front + dir * outM; p.y = CrashWatchRig.I.GroundY(p.x, p.z);
            var to = Flat(look - p); T.Player.Teleport(p + Vector3.up * 0.1f, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); yield return Seconds(0.8f); yield return GateInput.LookAt(T.Camera, look, 1f, 200); yield return Seconds(0.2f);
        }
        static void WatchCF(float t0)
        {
            if (downCF && !slCF.Taken) heldLastCF = PromptCF(); // downCF: this runs on the editor's tick, where the key itself always reads up
            Add1(promptsCF, PromptCF()); Add1(wordsCF, W.SayNow); Add1(barCF, DrawnCF(HudParts.Message)); if (W.Dipping != null) dipCF = true; if (downCF && (slCF.Aimed || slCF.Taken) && (bool)typeof(CrashWatchSearch).GetField("moving", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(CrashWatchSearch.I)) stuckCF++; if (tookCF < 0f && slCF.Taken) tookCF = Time.time - t0;
        }
        // F down for `s` and still down for 0.6 s after the core is taken, then up; everything written and drawn is kept. swing: the aim goes there after 0.6 s
        // the line over the bar fades by the real clock, not by the game's
        static IEnumerator QuietCF() { float q = Time.realtimeSinceStartup; while (W.SayNow != "" && Time.realtimeSinceStartup - q < 9f) yield return null; }
        static IEnumerator HoldCF(float s, Vector3? swing = null, string shot = null, float swingAt = 0.6f, float shotAt = 0.8f)
        {
            yield return null; yield return null; aimedCF = slCF.Aimed; aimNoteCF = invCF.AimNote(); promptFirstCF = PromptCF();
            stuckCF = 0; promptsCF.Clear(); wordsCF.Clear(); barCF.Clear(); tookCF = -1f; dipCF = false; yield return QuietCF(); heldLastCF = ""; hotCF = W.Live != null && W.Live.AnyHot;
            float t0 = Time.time; GateInput.Hold(Key.F, true); downCF = true; bool swung = false, seen = shot == null; if (shot != null) Say($"  the still {shot} is taken {shotAt:0.0} s into the hold");
            while (Time.time - t0 < s && (tookCF < 0f || Time.time - t0 < tookCF + 0.6f)) { WatchCF(t0); if (!seen && Time.time - t0 > shotAt) { seen = true; See32(shot); } if (swing.HasValue && !swung && Time.time - t0 > swingAt) { swung = true; yield return GateInput.LookAt(T.Camera, swing.Value, 1f, 60); } yield return null; }
            GateInput.Hold(Key.F, false); downCF = false; for (int i = 0; i < 6; i++) { yield return null; WatchCF(t0); }
        }
        static string ToldCF() => $"the last prompt with F down [{heldLastCF}]; core taken {(tookCF < 0f ? "no" : $"after {tookCF:0.00} s")}; prompts drawn [{string.Join(" | ", promptsCF)}]; line over the bar [{string.Join(" | ", barCF)}]; the bag's words [{string.Join(" | ", wordsCF)}]; dipped {dipCF}; {BagCF()}";
        static void ClaimCF(bool on) { if (on) LoopInventory.CoreClaim = claimCF; else LoopInventory.CoreClaim = null; Forced40("FORCED: noon, the place, the ice taken off with no thaw, things laid by the gate, no patrol, warmth and health held" + (on ? "" : ". THE CLAIM TAKEN OFF (the game before the mend)")); }
        static System.Func<bool> claimCF;

        static IEnumerator RunCoreF()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0) && Time.time - t < 240f) yield return null; }
            var pat = CrashWatchPatrol.I; var search = CrashWatchSearch.I; var fz = Object.FindAnyObjectByType<FrozenDead>(); var items = Object.FindAnyObjectByType<ItemsRig>(); cb30 = Object.FindAnyObjectByType<ColdBody>(); invCF = Object.FindAnyObjectByType<LoopInventory>(); hudCF = Object.FindAnyObjectByType<GameHud>();
            Say($"=== CORE-F-1, seed {T.Seed}: one hold of F at the core does one thing ===");
            Check22(pat && search && fz && items && cb30 && invCF != null && hudCF && CrashWatchSleepers.Made.Count > 0, $"the world is up (patrol {(bool)pat}, search {(bool)search}, dead {(bool)fz}, things {(bool)items}, body {(bool)cb30}, HUD {(bool)hudCF}, sleepers {CrashWatchSleepers.Made.Count})"); if (fails22 > 0) { Done(1); yield break; }
            float pw = r.S.patrolAfterWakeS, pa = r.S.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; claimCF = LoopInventory.CoreClaim; Check22(claimCF != null, "the core's claim is hooked in");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Time.captureFramerate = 30; ClaimCF(true); Say("  FORCED: 12:00; he is put at the sleeper; the ice taken off with no thaw (no beat, no raid); wood, stones, the case, the soldier and the rifle laid there by the gate; no patrol; warmth and health held; 30 frames a game second");
            yield return Seconds(1f); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            slCF = CrashWatchSleepers.Made[0]; { var p = slCF.FireSpot + slCF.transform.forward * 3f; p.y = r.GroundY(p.x, p.z); T.Player.Teleport(p + Vector3.up * 0.5f, 0f); }
            { float t = Time.time; while ((!slCF.layFire || slCF.LaidPieces <= 0 || slCF.GiveCore == null) && Time.time - t < 40f) yield return null; } yield return Seconds(3f);
            FreshCF(); yield return Seconds(0.5f); Vector3 core = slCF.CorePos, fwd = slCF.transform.forward, right = slCF.transform.right; float G(Vector3 p) => r.GroundY(p.x, p.z);
            Vector3 At(float deg, float m) { var c = core; var p = slCF.Front + Quaternion.Euler(0f, deg, 0f) * fwd * 1.9f; var q = c + Flat(p - c).normalized * m; q.y = G(q); return q; } // m before the core, on the line to where he stands
            Vector3 By(float deg, float m) { var p = slCF.Front + Quaternion.Euler(0f, deg, 0f) * fwd * m; p.y = G(p); return p; }

            // ===== 1. nothing under the aim =====
            foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(55f, 1.9f, core + Vector3.up * 0.2f); string b0 = BagCF(); yield return HoldCF(3f);
                Say($"  1 {(on ? "claim on" : "CLAIM OFF")}: {aimNoteCF}; before [{promptFirstCF}]; {ToldCF()}");
                if (on) { Check22(aimedCF && promptFirstCF == AskCF, $"1: the prompt drawn at the core is \"{AskCF}\""); Check22(tookCF > 0f && b0 == BagCF() && wordsCF.Count == 0, "1: nothing under the aim: the core is taken, the bag says and takes nothing"); Check22(!promptsCF.Contains(UsedCF), "1: a clean hold is never told to let go"); }
                else Check22(wordsCF.Any(w => w.Contains("nothing under the crosshair")), "1: the claim off: \"nothing under the crosshair\" is back (the check can fail)");
            }

            // ===== 2. three sticks under the aim =====
            var sticks = new List<WoodPiece>(); { var lie = Vector3.Cross(Vector3.up, Flat(At(55f, 1f) - core)).normalized; for (int i = 0; i < 3; i++) { var o = At(55f, 0.55f + 0.1f * i); var q = W.W.MakeOf("stick", 2.5f, 0.7f, W.startWet, o - lie * 0.35f, o + lie * 0.35f); W.W.Pieces.Add(q); W.PlaceAt(q, o, lie); sticks.Add(q); } } yield return Seconds(1f);
            int Lie() => sticks.Count(q => W.W.Pieces.Contains(q) && !q.Held && !q.Carried);
            foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(55f, 1.9f, sticks[1].Mid); string b0 = BagCF(); int l0 = Lie(); bool wood = W.Aimed != null; yield return HoldCF(3f, null, on ? "2_sticks" : "2_sticks_claim_off");
                Say($"  2 {(on ? "claim on" : "CLAIM OFF")}: {aimNoteCF}; sticks lying {l0} -> {Lie()}; before [{promptFirstCF}]; {ToldCF()}");
                if (on) { Check22(wood && aimedCF && promptFirstCF == AskCF, "2: the core and wood both under the aim, the prompt is the core's"); Check22(tookCF > 0f && b0 == BagCF() && Lie() == l0 && wordsCF.Count == 0, "2: wood under the aim: only the core is taken"); }
                else Check22(Lie() < l0, "2: the claim off: the same hold takes the sticks (the check can fail)");
            }

            // ===== 3. three stones under the aim =====
            for (int i = 0; i < 3; i++) { var p = At(-55f, 0.5f + 0.15f * i); items.SetByHand("cobble", p, 30f * i, 900 + i); } yield return Seconds(0.5f); var stoneAt = At(-55f, 0.65f);
            foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(-55f, 1.9f, stoneAt); string b0 = BagCF(); int n0 = items.ByHand.Count(x => x); string sees = $"the core aimed {slCF.Aimed}"; bool stone = invCF.ItemAimed(out _); yield return HoldCF(3f, null, on ? "3_stones" : "3_stones_claim_off");
                Say($"  3 {(on ? "claim on" : "CLAIM OFF")}: {sees}; {aimNoteCF}; stones lying {n0} -> {items.ByHand.Count(x => x)}; before [{promptFirstCF}]; {ToldCF()}");
                if (on) { Check22(stone && aimedCF && promptFirstCF == AskCF, "3: the core and a stone both under the aim, the prompt is the core's"); Check22(tookCF > 0f && b0 == BagCF() && items.ByHand.Count(x => x) == n0 && wordsCF.Count == 0, "3: stones under the aim: only the core is taken"); }
                else Check22(items.ByHand.Count(x => x) < n0, "3: the claim off: the same hold takes the stones (the check can fail)");
            }

            // ===== 4. a stick in the hand beside the burning fire =====
            {
                foreach (var p in W.W.Pieces.ToList()) if (p.Kind == "twig" && Flat(p.Mid - slCF.FireSpot).magnitude < 1.2f) W.W.Light(p, p.A, false); yield return Seconds(4f);
                
                // the fire lies between him and the core: he stands beside it, both in the aim
                float best = -1f; Vector3 fireAt = slCF.FireSpot; for (int i = 0; i < 1; i++) best = Flat(fireAt - core).magnitude; Say($"  4: the fire spot is {best:0.0} m from the core; he may take it from {slCF.settings.takeM:0.0} m");
                float edge = 2.72f - Flat(slCF.Front - core).magnitude; yield return StandCF(0f, edge, fireAt - fwd * 0.45f);
                // where he can stand and look so that the fire and the core are both in his aim (the game's own two rules): looked for, by the mouse
                bool FireAim() => W.W.Pits.Pits.Any(q => q.Live && W.AimedAtPit(q.At, q.R + W.PitPullM)); float dg4 = 0f, ed4 = edge, to4 = 0.45f; bool both = false; string tried = ""; ClaimCF(true); FreshCF();
                foreach (float dg in new[] { 0f, 20f, -20f, 35f, -35f }) { foreach (float to in new[] { 0.3f, 0.7f, 1.1f, 1.5f, 2.0f })
                {
                    var lk = fireAt - fwd * to; lk.y = G(lk); yield return StandCF(dg, ed4, lk); tried += $" {dg:0}/{to:0.0}:{(slCF.Aimed ? "core" : "-")}{(FireAim() ? "+fire" : "")}"; if (slCF.Aimed && FireAim()) { both = true; dg4 = dg; to4 = to; break; }
                } if (both) break; }
                Say($"  4: looked for a stand and an aim with both in it (degrees off the front / m past the fire):{tried}"); Check22(both, "4: there is a place where the fire and the core are both in his aim");
                foreach (bool on in new[] { true, false })
                {
                    ClaimCF(on); FreshCF(); var look = fireAt - fwd * to4; look.y = G(look); if (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); }
                    // a new cold stick for each hold: one that has caught is refused, not dipped, and would prove nothing
                    yield return StandCF(-55f, 6f, core + Vector3.up * 0.2f); var a = T.Player.transform.position + right * 0.8f + fwd * 0.6f; a.y = G(a); var h = W.W.MakeOf("stick", 2.5f, 0.8f, W.startWet, a - right * 0.4f, a + right * 0.4f); W.W.Pieces.Add(h); W.PlaceAt(h, a, right); yield return Seconds(0.3f); bool got = W.TakeIntoHand(h); Say($"  4: FORCED: a new stick put into his hand by the gate: {got}"); yield return QuietCF(); yield return StandCF(dg4, ed4, look); string b0 = BagCF(); int ref0 = W.DipRefused; int burn = W.W.Pieces.Count(p => p.AnyBurning && Flat(p.Mid - fireAt).magnitude < 1.2f);
                    yield return HoldCF(3f, null, on ? "4_held_stick" : "4_held_stick_claim_off");
                    Say($"  4 {(on ? "claim on" : "CLAIM OFF")}: in the hand {(W.Live != null ? W.Live.Name : "nothing")}, {(hotCF ? "HOT" : "cold")} before the hold and {(W.Live != null && W.Live.AnyHot ? "HOT" : "cold")} after, burning pieces at the fire {burn}; dips refused {W.DipRefused - ref0}, he is {Flat(T.Player.transform.position - core).magnitude:0.00} m from the core, the core aimed {aimedCF}; before [{promptFirstCF}]; {ToldCF()}");
                    if (on) { Check22(W.Live != null && !hotCF && FireAim() && burn > 0 && aimedCF && promptFirstCF == AskCF, "4: a cold stick in the hand, the burning fire and the core both in the aim, the prompt is the core's"); Check22(tookCF > 0f && !dipCF && b0 == BagCF() && wordsCF.Count == 0 && W.DipRefused == ref0, "4: a held stick beside the fire: only the core is taken, the stick is not dipped"); }
                    else Check22(dipCF, "4: the claim off: the same hold dips the stick into the fire (the check can fail)");
                }
                W.DipStop(); if (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); }
            }

            // ===== 5. the bag's hold swung onto the core: the hold that took wood does not go on to the core; one that did nothing does =====
            {
                ClaimCF(true); FreshCF(); var me5 = slCF.Front + Quaternion.Euler(0f, 55f, 0f) * fwd * 1.9f; var far = me5 + Quaternion.Euler(0f, 80f, 0f) * Flat(core - me5).normalized * 1.6f; far.y = G(far); if (Flat(far - slCF.FireSpot).magnitude < 1.8f) { far = me5 - Quaternion.Euler(0f, 80f, 0f) * Flat(core - me5).normalized * 1.6f; far.y = G(far); }
                var q = W.W.MakeOf("stick", 2.5f, 0.7f, W.startWet, far - right * 0.35f, far + right * 0.35f); W.W.Pieces.Add(q); W.PlaceAt(q, far, right); yield return Seconds(0.7f);
                yield return StandCF(55f, 1.9f, q.Mid); bool was = slCF.Aimed; int s0 = invCF.Gathered; yield return HoldCF(3f, core); Say($"  5 sticks first: the core aimed before {was}; {aimNoteCF}; {ToldCF()}");
                Check22(!was && invCF.Gathered > s0 && tookCF < 0f, "5: the hold that took the wood does not take the core too"); Check22(SaidUsedCF(), "5: the prompt says to let go first while that hold is down, and asks for the hold again once F is up"); yield return HoldCF(3f); Say($"  5 F let go and held again: {ToldCF()}"); Check22(tookCF > 0f, "5: a new hold takes the core");
                FreshCF(); yield return StandCF(55f, 1.9f, me5 + Flat(me5 - core).normalized * 4f + Vector3.up * 1.4f); was = slCF.Aimed; yield return HoldCF(4f, core); Say($"  5 nothing first: the core aimed before {was}; {aimNoteCF}; {ToldCF()}"); Check22(!was && tookCF > 0f, "5: a hold that took nothing goes on to the core, as today");
            }

            // ===== 6. an ammo case within reach =====
            var c6 = pat.Cases.FirstOrDefault(x => !x.Empty);
            if (c6 == null) Check22(false, "6: an ammo case with something in it");
            else foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(-55f, 1.9f, core + Vector3.up * 0.2f); var p = T.Player.transform.position + T.Player.transform.right * 1f; p.y = G(p); c6.At = p; if (c6.Root) c6.Root.position = p; yield return null; bool near = pat.CaseInReach() == c6; int left = c6.Left.Sum(x => x.n); yield return HoldCF(3f);
                Say($"  6 {(on ? "claim on" : "CLAIM OFF")}: the case in reach {near}, in it {left} -> {c6.Left.Sum(x => x.n)}; {ToldCF()}");
                if (on) Check22(near && tookCF > 0f && c6.Left.Sum(x => x.n) == left, "6: an ammo case beside him: only the core is taken"); else Check22(c6.Left.Sum(x => x.n) < left, "6: the claim off: the same press takes from the case (the check can fail)");
            }
            if (c6 != null) { c6.At += Vector3.right * 60f; if (c6.Root) c6.Root.position = c6.At; }

            // ===== 7. a place to search, 8. a frozen soldier, in the same aim =====
            var sp7 = search.Spots.FirstOrDefault(x => !x.Searched);
            if (sp7 == null) Check22(false, "7: a place to search");
            else foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(-55f, 1.9f, core); sp7.At = Vector3.Lerp(T.Player.transform.position, core, 0.6f); sp7.At.y = core.y; yield return null; yield return null; bool aim = search.Aimed == sp7; yield return HoldCF(4f); int inHold = sp7.Searched ? 1 : 0; if (!on && !sp7.Searched) { yield return HoldCF(4f); if (sp7.Searched) inHold = 2; }
                Say($"  7 {(on ? "claim on" : "CLAIM OFF")}: the place aimed {aim}, searched {(inHold == 0 ? "no" : "in hold " + inHold)}; {ToldCF()}");
                if (on) Check22(aim && aimedCF && tookCF > 0f && !sp7.Searched && search.HoldT <= 0f, "7: a place to search in the same aim: only the core is taken"); else Check22(sp7.Searched, "7: the claim off: holding F there searches it (the check can fail)");
            }
            if (sp7 != null) sp7.At += Vector3.right * 60f;
            var b8 = fz.Bodies.FirstOrDefault(x => !x.Searched);
            if (b8 == null) Check22(false, "8: a frozen soldier");
            else foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); yield return StandCF(-55f, 1.9f, core); b8.At = Vector3.Lerp(T.Player.transform.position, core, 0.6f); b8.At.y = core.y - 0.3f; yield return null; yield return null; bool aim = fz.Aimed == b8; yield return HoldCF(4f); int inHold = b8.Searched ? 1 : 0; if (!on && !b8.Searched) { yield return HoldCF(4f); if (b8.Searched) inHold = 2; }
                Say($"  8 {(on ? "claim on" : "CLAIM OFF")}: the soldier aimed {aim}, searched {(inHold == 0 ? "no" : "in hold " + inHold)}; {ToldCF()}");
                if (on) Check22(aim && aimedCF && tookCF > 0f && !b8.Searched && fz.SearchT <= 0f, "8: a frozen soldier in the same aim: only the core is taken"); else Check22(b8.Searched, "8: the claim off: holding F there searches him (the check can fail)");
            }
            if (b8 != null) b8.At += Vector3.right * 60f;

            // ===== 9. the rifle within reach keeps its place before the core =====
            {
                ClaimCF(true); FreshCF(); yield return StandCF(-55f, 1.9f, core); var at = T.Player.transform.position + T.Player.transform.right * 0.8f; typeof(CrashWatchPatrol).GetProperty("RifleAt").SetValue(pat, at); yield return null; yield return null; bool lies = pat.RifleInReach();
                yield return HoldCF(3f); Say($"  9: the rifle within reach {lies}; before [{promptFirstCF}]; has it {pat.HasRifle}; {ToldCF()}");
                Check22(lies && aimedCF && promptFirstCF == "F take the rifle" && pat.HasRifle && tookCF < 0f, "9: the rifle comes first, and the same hold does not take the core"); Check22(SaidUsedCF(), "9: the prompt says to let go first while that hold is down, and asks for the hold again once F is up"); yield return HoldCF(3f); Say($"  9 F let go and held again: {ToldCF()}"); Check22(tookCF > 0f, "9: a new hold takes the core");
            }

            // ===== 10. a case, 11. the sleeper's ammo box: F takes from it, stays down, and only then the aim goes to the core =====
            {
                ClaimCF(true); var me = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 1.9f; var away = me + Quaternion.Euler(0f, -80f, 0f) * Flat(core - me).normalized * 4f + Vector3.up * 1.4f;
                foreach (bool box in new[] { false, true })
                {
                    string nm = box ? "11 the ammo box" : "10 an ammo case"; var bx = pat.Boxes.FirstOrDefault(x => x.By == slCF); if (box ? bx == null : c6 == null) { Check22(false, nm + ": there is one"); continue; }
                    FreshCF(); yield return StandCF(-55f, 1.9f, away); var p = T.Player.transform.position + T.Player.transform.right * 0.9f; p.y = G(p);
                    if (box) { bx.Root.position = p; bx.Rifle = 6; bx.In = true; bx.BeatT = Time.time + 1e6f; } else { c6.At = p; if (c6.Root) c6.Root.position = p; c6.Left.Clear(); c6.Left.Add(("magazine", 1)); c6.Mags = 1; }
                    yield return null; yield return null; bool was = slCF.Aimed; int l0 = box ? bx.Rifle : c6.Left.Sum(x => x.n), m0 = pat.PackMags; int Left() => box ? bx.Rifle : c6.Left.Sum(x => x.n);
                    yield return HoldCF(4f, core, box ? "11_used_hold" : null, 0.6f, 3f); int l1 = Left(); Say($"  {nm}: the core aimed before {was}, at the end {slCF.Aimed}; in it {l0} -> {l1}, spare magazines {m0} -> {pat.PackMags}; {ToldCF()}");
                    Check22(!was && l1 < l0 && slCF.Aimed && tookCF < 0f, nm + ": the hold that took from it, turned to the core, does not take the core too"); Check22(SaidUsedCF(), nm + ": the prompt says to let go first while that hold is down, and asks for the hold again once F is up"); yield return HoldCF(3f); Say($"  {nm}, F let go and held again: {ToldCF()}"); Check22(tookCF > 0f && Left() == l1, nm + ": a new hold takes the core and nothing else");
                    if (box) bx.Root.position += Vector3.right * 60f; else { c6.At += Vector3.right * 60f; if (c6.Root) c6.Root.position = c6.At; }
                }
            }

            // ===== 13. the rifle, a place to search, a frozen soldier: each one answered first, then the turn to the core with F still down =====
            {
                ClaimCF(true); var me = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 1.9f; var side = Quaternion.Euler(0f, -80f, 0f) * Flat(core - me).normalized; var near = me + side * 1.2f; near.y = G(near) + 0.4f;
                foreach (string what in new[] { "the rifle", "a place to search", "a frozen soldier" })
                {
                    if (what == "a place to search" && sp7 == null || what == "a frozen soldier" && b8 == null) { Check22(false, "13 " + what + ": there is one"); continue; }
                    FreshCF(); yield return StandCF(-55f, 1.9f, near); Vector3 home = Vector3.zero;
                    if (what == "the rifle") { typeof(CrashWatchPatrol).GetField("rifleLie", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(pat, new GameObject("rifle (laid by the gate)").transform); typeof(CrashWatchPatrol).GetProperty("HasRifle").SetValue(pat, false); typeof(CrashWatchPatrol).GetProperty("RifleAt").SetValue(pat, T.Player.transform.position - T.Player.transform.right * 0.8f); }
                    else if (what == "a place to search") { home = sp7.At; sp7.Searched = false; sp7.At = near; } else { home = b8.At; b8.Searched = false; b8.At = near - Vector3.up * 0.3f; }
                    yield return null; yield return null; bool was = slCF.Aimed; string says = PromptCF(); int f0 = LoopInventory.FActedFrame; float late = what == "the rifle" ? 0.6f : 3f; yield return HoldCF(late + 3f, core, null, late);
                    Say($"  13 {what}: before [{says}], the core aimed before {was}, at the end {slCF.Aimed}; F did something {LoopInventory.FActedFrame > f0}; {ToldCF()}");
                    Check22(!was && LoopInventory.FActedFrame > f0 && slCF.Aimed && tookCF < 0f, $"13 {what}: the hold that was answered there, turned to the core, does not take the core too"); Check22(SaidUsedCF(), $"13 {what}: the prompt says to let go first, and asks for the hold again once F is up");
                    if (what == "a place to search") sp7.At = home; else if (what == "a frozen soldier") b8.At = home;
                    yield return HoldCF(3f); Say($"  13 {what}, F let go and held again: {ToldCF()}"); Check22(tookCF > 0f, $"13 {what}: a new hold takes the core");
                }
            }

            // ===== 12. the core comes into the aim in the middle of a search, the place still in the aim: the search ends at once =====
            if (sp7 != null)
            {
                ClaimCF(true); FreshCF(); sp7.Searched = false; var me = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 1.9f; var to = Flat(core - me).normalized; Vector3 Off(float deg) { var q = me + Quaternion.Euler(0f, deg, 0f) * to * 1.2f; q.y = core.y; return q; }
                float d12 = -28f; string t12 = ""; foreach (float d in new[] { -28f, -33f, -38f, -43f, -48f, -53f, -58f }) { sp7.At = Off(d + 3f); yield return StandCF(-55f, 1.9f, Off(d)); d12 = d; t12 += $" {d:0}:{(slCF.Aimed ? "core" : "-")}{(search.Aimed == sp7 ? "+place" : "")}"; if (!slCF.Aimed) break; } Say($"  12: looked for an aim beside the core (degrees off it):{t12}"); bool was = slCF.Aimed, aim = search.Aimed == sp7;
                yield return HoldCF(4f, Off(d12 + 8f)); bool after = search.Aimed == sp7; Say($"  12: the place aimed {aim} (and at the end {after}), the core aimed before {was}; searched {sp7.Searched}; frames with the core owning F and the search still going {stuckCF}; {ToldCF()}");
                Check22(aim && !was && tookCF > 0f && !sp7.Searched && stuckCF <= 2, "12: the core coming into the aim ends the search at once, and the core is taken"); sp7.At += Vector3.right * 60f;
            }
            r.S.patrolAfterWakeS = pw; r.S.patrolAfterAxeS = pa; SwarmSleeper.GateBlastOff = false; GateInput.End(); Say($"RESULT cwCoreF seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " RED")}"); Done(fails22 > 0 ? 1 : 0);
        }
    }
}
