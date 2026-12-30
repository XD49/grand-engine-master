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
    // WINDOWED or BATCH (add -batchmode, no -nographics; no stills then): Unity -projectPath . -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwCoreF -cwSeed 1
    // Every hold twice on the same things: the claim on, then the claim taken off (the game before the mend), so each check is seen able to fail.
    public static partial class CwProbe
    {
        static bool CwCoreF => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCoreF") >= 0;
        static GameHud hudCF; static LoopInventory invCF; static SwarmSleeper slCF;
        static readonly List<string> promptsCF = new List<string>(), wordsCF = new List<string>(), barCF = new List<string>();
        // CORE-F-1b: what the game says is under the crosshair instead of the core (read by name: the control build has none)
        static string CrossCF() { var q = typeof(SwarmSleeper).GetProperty("CrossOn"); return q == null ? "(no such rule)" : (string)q.GetValue(slCF); }
        static bool OnFireCF(float more = 0f) => W.W.Pits.Pits.Any(q => q.Live && Vector2.Distance(new Vector2(W.AimPoint.x, W.AimPoint.z), q.At) <= q.R + W.PitPullM + more);
        static string crossCF = "";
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
            var to = Flat(look - p); T.Player.Teleport(p + Vector3.up * 0.1f, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); yield return Seconds(0.8f); yield return GateInput.LookAt(T.Camera, look, 0.2f, 300); yield return Seconds(0.2f);
        }
        // CORE-WORDS-1: the line drawn over the bar while F is the core's (from the third frame on: the line is written once a frame, after the aim), and what it must never offer then
        static readonly List<string> barCoreCF = new List<string>(); static int ownCF;
        const string CoreLineCF = "the core: hold F to take it"; static readonly string[] OthersCF = { "set the bench here", "hold F to dig", "hold F to open", "hold F to search", "F lays", "F: make", "F at its end" };
        static bool OtherCF(IEnumerable<string> l) => l.Any(x => OthersCF.Any(x.Contains));
        // who owns F is asked inside the game's frame only: on the editor's tick the key reads up, and asking there ends the core's claim on the hold that took it
        [DefaultExecutionOrder(5000)] sealed class OwnSeenCF : MonoBehaviour { void LateUpdate() => ownCF = LoopInventory.CoreOwnsF ? ownCF + 1 : 0; }
        static void OwnCF() { if (ownCF > 2) Add1(barCoreCF, DrawnCF(HudParts.Message)); }
        static readonly List<string> readCF = new List<string>();
        // F up, nothing pressed: the line over the bar as it stands, for 1 s after a short settling
        // the fire's own news (it catches, it is down to embers, it is dead) stands over any other line for a few seconds: waited out, and said
        static IEnumerator ReadCF() { readCF.Clear(); yield return null; yield return null; yield return null; { float q = Time.realtimeSinceStartup; string news = ""; while (DrawnCF(HudParts.Message).StartsWith("the fire ") && Time.realtimeSinceStartup - q < 20f) { news = DrawnCF(HudParts.Message); yield return null; } if (news != "") Say($"      (the fire's own line \"{news}\" was waited out, {Time.realtimeSinceStartup - q:0.0} real s)"); } float t = Time.time; while (Time.time - t < 1f) { Add1(readCF, DrawnCF(HudParts.Message)); yield return null; } }
        // the crosshair on the core with another thing's words at hand: the core's words; the claim off: the other's words are back
        static IEnumerator WordsCF(string nm, System.Func<bool> there, string others)
        {
            ClaimCF(true); yield return ReadCF(); bool th = there(), aim = slCF.Aimed && ownCF > 2; Say($"  {nm}, the crosshair on the core, F up: there {th}, F is the core's {aim}; line over the bar [{string.Join(" | ", readCF)}]; prompt [{PromptCF()}]");
            Check22(th && aim && readCF.Count > 0 && readCF.All(x => x == CoreLineCF) && PromptCF() == AskCF, nm + $": with the crosshair on the core the line over the bar reads only \"{CoreLineCF}\"");
            ClaimCF(false); yield return ReadCF(); Say($"  {nm}, CLAIM OFF: line over the bar [{string.Join(" | ", readCF)}]"); Check22(readCF.Any(x => x.Contains(others)), nm + $": the claim off: \"{others}\" is back (the check can fail)"); ClaimCF(true); yield return ReadCF();
        }
        static void WatchCF(float t0)
        {
            OwnCF();
            if (downCF && !slCF.Taken) heldLastCF = PromptCF(); // downCF: this runs on the editor's tick, where the key itself always reads up
            Add1(promptsCF, PromptCF()); Add1(wordsCF, W.SayNow); Add1(barCF, DrawnCF(HudParts.Message)); if (W.Dipping != null) dipCF = true; if (downCF && (slCF.Aimed || slCF.Taken) && (bool)typeof(CrashWatchSearch).GetField("moving", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(CrashWatchSearch.I)) stuckCF++; if (tookCF < 0f && slCF.Taken) tookCF = Time.time - t0;
        }
        // F down for `s` and still down for 0.6 s after the core is taken, then up; everything written and drawn is kept. swing: the aim goes there after 0.6 s
        // the line over the bar fades by the real clock, not by the game's
        static IEnumerator QuietCF() { float q = Time.realtimeSinceStartup; while (W.SayNow != "" && Time.realtimeSinceStartup - q < 9f) yield return null; }
        static IEnumerator HoldCF(float s, Vector3? swing = null, string shot = null, float swingAt = 0.6f, float shotAt = 0.8f)
        {
            yield return null; yield return null; aimedCF = slCF.Aimed; crossCF = CrossCF(); aimNoteCF = invCF.AimNote(); promptFirstCF = PromptCF();
            stuckCF = 0; promptsCF.Clear(); wordsCF.Clear(); barCF.Clear(); barCoreCF.Clear(); tookCF = -1f; dipCF = false; yield return QuietCF(); heldLastCF = ""; hotCF = W.Live != null && W.Live.AnyHot;
            float t0 = Time.time; GateInput.Hold(Key.F, true); downCF = true; bool swung = false, seen = shot == null; if (shot != null && !Application.isBatchMode) Say($"  the still {shot} is taken {shotAt:0.0} s into the hold");
            while (Time.time - t0 < s && (tookCF < 0f || Time.time - t0 < tookCF + 0.6f)) { WatchCF(t0); if (!seen && Time.time - t0 > shotAt) { seen = true; if (!Application.isBatchMode) See32(shot); } if (swing.HasValue && !swung && Time.time - t0 > swingAt) { swung = true; yield return GateInput.LookAt(T.Camera, swing.Value, 0.5f, 60); } yield return null; }
            GateInput.Hold(Key.F, false); downCF = false; for (int i = 0; i < 6; i++) { yield return null; WatchCF(t0); }
        }
        static string ToldCF() => $"under the crosshair instead of the core [{crossCF}]; the last prompt with F down [{heldLastCF}]; core taken {(tookCF < 0f ? "no" : $"after {tookCF:0.00} s")}; prompts drawn [{string.Join(" | ", promptsCF)}]; line over the bar [{string.Join(" | ", barCF)}], of it while F was the core's [{string.Join(" | ", barCoreCF)}]; the bag's words [{string.Join(" | ", wordsCF)}]; dipped {dipCF}; {BagCF()}";
        static void ClaimCF(bool on) { if (on) LoopInventory.CoreClaim = claimCF; else LoopInventory.CoreClaim = null; Forced40("FORCED: noon, the place, the ice taken off with no thaw, things laid by the gate, no patrol, warmth and health held" + (on ? "" : ". THE CLAIM TAKEN OFF (the game before the mend)")); }
        static System.Func<bool> claimCF;

        // the frame's own keys on for BuildRig alone (-50), off again before the wood rig reads its keys (0)
        [DefaultExecutionOrder(-51)] sealed class FrameKeysOnCF : MonoBehaviour { void Update() => W.InputOn = true; }
        [DefaultExecutionOrder(-49)] sealed class FrameKeysOffCF : MonoBehaviour { void Update() => W.InputOn = false; }

        // the things that answer a held F by themselves, taken off and put back (by name: the control build has none)
        static object[] HoldWordsCF(bool off) { var l = typeof(LoopInventory).GetField("HoldAnswers")?.GetValue(null) as System.Collections.IList; if (l == null) return null; var keep = l.Cast<object>().ToArray(); if (off) l.Clear(); return keep; }
        static void HoldWordsBackCF(object[] keep) { var l = typeof(LoopInventory).GetField("HoldAnswers")?.GetValue(null) as System.Collections.IList; if (l == null || keep == null) return; l.Clear(); foreach (var x in keep) l.Add(x); }

        // the box is open, with or without a lamp in it (LIGHT-OFF-1 took the lamp out). A land without Expedition.BoxOpen: the lamp says it, as before
        static readonly System.Reflection.PropertyInfo boxOpenP = typeof(Expedition).GetProperty("BoxOpen"); static bool BoxOpened(Expedition ex) => boxOpenP != null ? (bool)boxOpenP.GetValue(ex) : ex.HasLamp;
        static IEnumerator RunCoreF()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0) && Time.time - t < 240f) yield return null; }
            // every key and the mouse are dead until the start's black lifts (START-FREEZE d83b1c551 keeps it up longer): without this wait cases 1 to 3 ran behind the black, 9 red for nothing
            { float t = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - t < 240f) yield return null; Say($"  waited {Time.realtimeSinceStartup - t:0.0} real s for the start's black to lift; the keys are {(CrashWatchRestart.KeysDead ? "STILL DEAD" : "live")}"); Check22(!CrashWatchRestart.KeysDead, "the start's black has lifted, his keys are live"); }
            var pat = CrashWatchPatrol.I; var search = CrashWatchSearch.I; var fz = Object.FindAnyObjectByType<FrozenDead>(); var items = Object.FindAnyObjectByType<ItemsRig>(); cb30 = Object.FindAnyObjectByType<ColdBody>(); invCF = Object.FindAnyObjectByType<LoopInventory>(); hudCF = Object.FindAnyObjectByType<GameHud>();
            Say($"=== CORE-F-1, seed {T.Seed}: one hold of F at the core does one thing; batch {Application.isBatchMode}{(Application.isBatchMode ? " (BATCH STAND-IN: the Input System pumped once a frame, the cursor lock passed by CursorGate.Driven; no stills)" : "")} ===");
            Check22(pat && search && fz && items && cb30 && invCF != null && hudCF && CrashWatchSleepers.Made.Count > 0, $"the world is up (patrol {(bool)pat}, search {(bool)search}, dead {(bool)fz}, things {(bool)items}, body {(bool)cb30}, HUD {(bool)hudCF}, sleepers {CrashWatchSleepers.Made.Count})"); if (fails22 > 0) { Done(1); yield break; }
            float pw = r.S.patrolAfterWakeS, pa = r.S.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; claimCF = LoopInventory.CoreClaim; new GameObject("gate: who owns F").AddComponent<OwnSeenCF>(); Check22(claimCF != null, "the core's claim is hooked in");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Time.captureFramerate = 30; ClaimCF(true); Say("  FORCED: 12:00; he is put at the sleeper; the ice taken off with no thaw (no beat, no raid); wood, stones, the case, the soldier and the rifle laid there by the gate; no patrol; warmth and health held; 30 frames a game second");
            yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            slCF = CrashWatchSleepers.Made[0]; { var p = slCF.FireSpot + slCF.transform.forward * 3f; p.y = r.GroundY(p.x, p.z); T.Player.Teleport(p + Vector3.up * 0.5f, 0f); }
            { float t = Time.time; while ((!slCF.layFire || slCF.LaidPieces <= 0 || slCF.GiveCore == null) && Time.time - t < 40f) yield return null; } yield return Seconds(3f);
            FreshCF(); yield return Seconds(0.5f); Vector3 core = slCF.CorePos, fwd = slCF.transform.forward, right = slCF.transform.right; float G(Vector3 p) => r.GroundY(p.x, p.z);
            Vector3 At(float deg, float m) { var c = core; var p = slCF.Front + Quaternion.Euler(0f, deg, 0f) * fwd * 1.9f; var q = c + Flat(p - c).normalized * m; q.y = G(q); return q; } // m before the core, on the line to where he stands
            Vector3 By(float deg, float m) { var p = slCF.Front + Quaternion.Euler(0f, deg, 0f) * fwd * m; p.y = G(p); return p; }

            // an aim between the core and the things on the ground: the crosshair on neither, both still in the old wide aims
            Vector3 between = core; IEnumerator Between(float deg, System.Func<bool> thing)
            {
                string t = ""; foreach (float h in new[] { 0.75f, 0.65f, 0.55f, 0.45f, 0.35f, 0.25f })
                { var lk = core; lk.y = G(core + fwd * 0.4f) + h; yield return StandCF(deg, 1.9f, lk); string c = CrossCF(); t += $" {h:0.00}:{(slCF.Aimed ? "core" : "-")}{(thing() ? "+thing" : "")}{(c != "" ? "/" + c : "")}"; between = lk; if (slCF.Aimed && thing()) break; }
                Say($"  looked for an aim beside the core, on nothing (m up the block's face):{t}");
            }
            // the crosshair on the thing, the core within reach and in its old wide aim: F is the thing's; the same hold turned to the core takes nothing more; a new press takes the core
            IEnumerator On(string nm, float deg, float outM, Vector3 look, System.Func<bool> got, float turnAt, string word)
            {
                ClaimCF(true); yield return StandCF(deg, outM, look); var pp = T.Player.transform.position; var cn = slCF.CorePos; var cf = Flat(T.Camera.transform.forward); float away = Flat(cn - pp).magnitude, ang = Vector3.Angle(cf, Flat(cn - T.Camera.transform.position));
                string hand = W.Live != null ? (W.Live.AnyHot ? "a BURNING " : "a cold ") + W.Live.Kind : "no stick"; bool had = got(); yield return HoldCF(turnAt + 2.5f, cn, null, turnAt); bool did = got();
                Say($"  {nm}: the core {away:0.00} m off and {ang:0} degrees beside the aim; in his hand {hand}; before [{promptFirstCF}]; the thing taken or used {had} -> {did}; {ToldCF()}");
                Check22(away <= slCF.settings.takeM && ang <= slCF.settings.takeDeg, nm + ": the core is within its reach and its old aim (so the old rule gave it F)");
                Check22(!had && did && tookCF < 0f && (word == null || promptFirstCF.Contains(word)), nm + ": the crosshair on it: F is its own, and that hold turned to the core does not take the core"); Check22(SaidUsedCF(), nm + ": turned to the core, the prompt says to let go first, and asks for the hold again once F is up"); bool other1 = OtherCF(barCoreCF);
                int st = invCF.Stored; yield return HoldCF(3f); Say($"  {nm}, a new press with the crosshair on the core: {ToldCF()}"); Check22(tookCF > 0f && invCF.Stored == st, nm + ": a new press on the core takes the core and nothing else"); Check22(!other1 && !OtherCF(barCoreCF) && !barCF.Contains("digging...") && !barCF.Contains("opening..."), nm + ": while F is the core's the line over the bar never offers F for another thing, and the hold that took the core does nothing more");
            }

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
                ClaimCF(on); FreshCF(); if (on) yield return Between(55f, () => W.Aimed != null); else yield return StandCF(55f, 1.9f, between); string b0 = BagCF(); int l0 = Lie(); bool wood = W.Aimed != null; yield return HoldCF(3f, null, on ? "2_sticks" : "2_sticks_claim_off");
                Say($"  2 {(on ? "claim on" : "CLAIM OFF")}: {aimNoteCF}; sticks lying {l0} -> {Lie()}; before [{promptFirstCF}]; {ToldCF()}");
                if (on) { Check22(wood && aimedCF && promptFirstCF == AskCF, "2: the core and wood both under the aim, the prompt is the core's"); Check22(tookCF > 0f && b0 == BagCF() && Lie() == l0 && wordsCF.Count == 0, "2: wood under the aim: only the core is taken"); }
                else Check22(Lie() < l0, "2: the claim off: the same hold takes the sticks (the check can fail)");
            }

            // ===== 3. three stones under the aim =====
            for (int i = 0; i < 3; i++) { var p = At(-55f, 0.5f + 0.15f * i); items.SetByHand("cobble", p, 30f * i, 900 + i); } yield return Seconds(0.5f); var stoneAt = At(-55f, 0.65f);
            foreach (bool on in new[] { true, false })
            {
                ClaimCF(on); FreshCF(); if (on) yield return Between(-55f, () => invCF.ItemAimed(out _)); else yield return StandCF(-55f, 1.9f, between); string b0 = BagCF(); int n0 = items.ByHand.Count(x => x); string sees = $"the core aimed {slCF.Aimed}"; bool stone = invCF.ItemAimed(out _); yield return HoldCF(3f, null, on ? "3_stones" : "3_stones_claim_off");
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
                foreach (float dg in new[] { -20f, 0f, 20f, 35f, -35f }) { foreach (float to in Enumerable.Range(3, 15).Select(k => k * 0.1f))
                {
                    var lk = fireAt - fwd * to; lk.y = G(lk); yield return StandCF(dg, ed4, lk); tried += $" {dg:0}/{to:0.0}:{(slCF.Aimed ? "core" : "-")}{(FireAim() ? "+fire" : "")}{(OnFireCF() ? "/crosshair in the fire" : "")}"; if (slCF.Aimed && FireAim() && !OnFireCF(0.3f)) { both = true; dg4 = dg; to4 = to; break; }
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

            // ===== 14. CORE-F-1b: the crosshair on another thing beside the freed core =====
            yield return OnThings();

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
                ClaimCF(on); FreshCF(); yield return StandCF(-55f, 1.9f, core); b8.At = Vector3.Lerp(T.Player.transform.position, core, 0.6f); b8.At.y = core.y - 0.3f; yield return null; yield return null; bool aim = fz.Aimed == b8; if (on) yield return WordsCF("8 a frozen soldier", () => fz.Aimed == b8, "hold F to search"); yield return HoldCF(4f); int inHold = b8.Searched ? 1 : 0; if (!on && !b8.Searched) { yield return HoldCF(4f); if (b8.Searched) inHold = 2; }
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
                yield return HoldCF(4f, core); bool after = search.Aimed == sp7; Say($"  12: the place aimed {aim} (and at the end {after}), the core aimed before {was}; searched {sp7.Searched}; frames with the core owning F and the search still going {stuckCF}; {ToldCF()}");
                Check22(aim && !was && tookCF > 0f && !sp7.Searched && stuckCF <= 2, "12: the core coming into the aim ends the search at once, and the core is taken"); sp7.At += Vector3.right * 60f;
            }
            // one tap of F with the crosshair on the thing: the thing answers, the core does not; then a hold with the crosshair on the core takes the core
            IEnumerator OnTap(string nm, float deg, float outM, System.Func<Vector3> look, System.Func<bool> got, string word, bool coreToo = true)
            {
                ClaimCF(true); yield return StandCF(deg, outM, look()); var pp = T.Player.transform.position; var cn = slCF.CorePos; float away = Flat(cn - pp).magnitude, ang = Vector3.Angle(Flat(T.Camera.transform.forward), Flat(cn - T.Camera.transform.position));
                bool had = got(); yield return HoldCF(0.12f); yield return Seconds(0.3f); bool did = got();
                Say($"  {nm}: the core {away:0.00} m off and {ang:0} degrees beside the aim; before [{promptFirstCF}]; done {had} -> {did}; {ToldCF()}");
                Check22(away <= slCF.settings.takeM && ang <= slCF.settings.takeDeg && !had && did && !slCF.Taken && crossCF.Contains(word), nm + ": the core within its reach and old aim, the crosshair on it: one tap of F is its own"); if (!coreToo) yield break;
                yield return StandCF(deg, outM, cn); int st = invCF.Stored; yield return HoldCF(3f); Say($"  {nm}, then a hold with the crosshair on the core: {ToldCF()}"); Check22(tookCF > 0f && invCF.Stored == st, nm + ": a hold on the core takes the core and nothing else");
            }
            IEnumerator OnMore()
            {
                WoodPiece Put(string kind, float cm, float len) { var a = T.Player.transform.position + right * 0.8f + fwd * 0.6f; a.y = G(a); var q = W.W.MakeOf(kind, cm, len, W.startWet, a - right * len * 0.5f, a + right * len * 0.5f); W.W.Pieces.Add(q); W.PlaceAt(q, a, right); return q; }
                IEnumerator Empty() { while (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); yield return null; } foreach (var l in W.Hands.ToList()) { W.Hands.Remove(l); l.Held = false; W.W.Pieces.Remove(l); } }
                foreach (var q in W.W.Pieces.ToList()) if (q.Kind == "stick" && !q.Held) W.W.Pieces.Remove(q); yield return Empty();
                // the sledge: rope, let go, a log on, a log off
                var haul = Object.FindAnyObjectByType<LoopHaul>(); if (!haul) Check22(false, "17 the sledge: the world has the hauling"); else
                {
                    FreshCF(); var o = At(-55f, 0.7f); var lie = Vector3.Cross(Vector3.up, Flat(o - core)).normalized; float slide0 = haul.settings.sledgeSlideDeg; haul.settings.sledgeSlideDeg = 90f; var s = haul.MakeSledge(o, Mathf.Atan2(lie.x, lie.z) * Mathf.Rad2Deg); yield return Seconds(0.5f); Say("  17 FORCED: a sledge put there by the gate (nothing in this world makes one yet), and kept from sliding down the slope by itself");
                    Vector3 Deck() => s.At + Vector3.up * 0.2f;
                    yield return OnTap("17 the sledge, the rope", -55f, 1.9f, Deck, () => s.Roped, "sledge", false);
                    yield return StandCF(-55f, 1.9f, slCF.CorePos); yield return HoldCF(3f); Say($"  17 the rope in his hand, the crosshair on the core: roped {s.Roped}; {ToldCF()}"); Check22(aimedCF && tookCF > 0f && s.Roped, "17 the sledge: with the rope in his hand a hold on the core takes the core, the rope stays"); FreshCF();
                    yield return OnTap("17 the sledge, let go", -55f, 1.9f, Deck, () => !s.Roped, "sledge");
                    FreshCF(); var log = Put("log", haul.settings.logMinCm + 1f, haul.settings.logLenM); yield return Seconds(0.4f); bool inArms = W.TakeIntoHand(log); yield return QuietCF(); Say($"  17 FORCED: a log put into his arms by the gate: {inArms}, he holds a log {haul.LogInHands != null}");
                    yield return OnTap("17 the sledge, a log on", -55f, 1.9f, Deck, () => s.Load.Count == 1, "sledge", false);
                    // the back end: turned 35 degrees so that the front is clearly the far one (a sledge at rest is not posed again by the game, so the gate poses it)
                    yield return Empty(); float yaw0 = s.Yaw; float FrontFar(float y) => Vector3.Dot(Quaternion.Euler(0f, y, 0f) * Vector3.forward, Flat(s.At - T.Player.transform.position).normalized); s.Yaw = FrontFar(yaw0 + 35f) > FrontFar(yaw0 - 35f) ? yaw0 + 35f : yaw0 - 35f; typeof(LoopHaul).GetMethod("Pose", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(haul, new object[] { s }); yield return Seconds(0.3f);
                    { var me = Flat(T.Player.transform.position); Say($"  17 FORCED: the sledge turned by the gate, its front {(Flat(s.Front.position) - me).magnitude:0.00} m from him, its back {(Flat(s.At * 2f - s.Front.position) - me).magnitude:0.00} m"); }
                    yield return OnTap("17 the sledge, a log off", -55f, 1.9f, Deck, () => s.Load.Count == 0, "sledge");
                    W.W.Pieces.Remove(log); haul.ClearSledge(); haul.settings.sledgeSlideDeg = slide0;
                }
                // the bench: a ghost by the game's own offer, sticks in the pack
                var craft = Object.FindAnyObjectByType<LoopCraft>(); if (craft.TheBench != null) Say($"  17 the bench: the world has one already ({Flat(craft.TheBench.At - core).magnitude:0.0} m off), moved here by the gate");
                // CORE-F-1d (Lead 12-27): a new bench he is setting down
                {
                    FreshCF(); yield return Empty(); craft.StartBench(); yield return null; yield return null; bool up = craft.PlacingBench && craft.TheBench != null; Say($"  17 FORCED: the setting down of a new bench started by the gate (the game starts it from the pack's bench line): the ghost is up {up}"); Check22(up, "17 a new bench: its ghost follows him");
                    yield return StandCF(-55f, 1.9f, core); yield return WordsCF("17 a new bench", () => craft.PlacingBench, "set the bench here"); yield return HoldCF(3f); Check22(!OtherCF(barCoreCF), "17 a new bench: during the hold on the core the line over the bar never says to set the bench"); Say($"  17 a new bench on the ghost, a hold with the crosshair on the core: the ghost still up {craft.PlacingBench}; {ToldCF()}"); Check22(tookCF > 0f && craft.PlacingBench, "17 a new bench: with the crosshair on the core a hold takes the core, and does not set the bench down");
                    FreshCF(); yield return OnTap("17 a new bench he is setting down", -55f, 1.9f, () => At(-55f, 0.7f) + Vector3.up * 0.1f, () => !craft.PlacingBench && craft.TheBench != null, "setting down");
                }
                {
                    FreshCF(); var o = At(-55f, 0.75f); var lie = Vector3.Cross(Vector3.up, Flat(o - core)).normalized; float yaw = Mathf.Atan2(o.x - core.x, o.z - core.z) * Mathf.Rad2Deg; bool offered = craft.OfferBench(o, yaw); if (!offered && craft.TheBench != null) { craft.TheBench.At = o; craft.TheBench.Yaw = yaw; craft.TheBench.Root.SetPositionAndRotation(o, Quaternion.Euler(0f, yaw, 0f)); }
                    yield return Empty(); yield return OnTap("17 the bench, nothing in his hands", -55f, 1.9f, () => craft.TheBench.At + Vector3.up * 0.3f, () => wordsCF.Any(w => w.Contains("the bench needs thin dead wood")), "bench", false);
                    var give = Put("branch", 6f, 1f); yield return Seconds(0.4f); bool inHand = W.TakeIntoHand(give); yield return QuietCF(); int f0 = craft.TheBench.Filled; Say($"  17 FORCED: the bench ghost put there by the gate, a thin dead branch put into his hands {inHand}, good for the bench {craft.BenchPiece(give, out var whyB)} {whyB}");
                    bool onIt = false; yield return OnTap("17 the bench, a branch in his hands", -55f, 1.9f, () => craft.TheBench.At + Vector3.up * 0.3f, () => { onIt |= craft.BenchOnCrosshair(out _); return craft.TheBench.Filled > f0; }, ""); Say($"  17 the crosshair on the bench {onIt} (the fire lies in the same aim: with wood in his hand both count)"); Check22(onIt, "17 the bench: the crosshair was on it"); craft.TheBench.At += Vector3.right * 60f; craft.TheBench.Root.position += Vector3.right * 60f; yield return Empty();
                }
                // a dropped bundle
                {
                    FreshCF(); var o = At(-55f, 0.7f); o.y = G(o); typeof(LoopInventory).GetMethod("MakeBundle", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(invCF, new object[] { o, new List<object> { "scrap" } }); var mine = invCF.Bundles[invCF.Bundles.Count - 1]; yield return null; Say("  17 FORCED: a bundle with one cloth scrap laid there by the gate"); yield return OnTap("17 a dropped bundle", -55f, 1.9f, () => o + Vector3.up * 0.12f, () => !invCF.Bundles.Contains(mine), "bundle"); Say($"  17 bundles lying in the world after it: {invCF.Bundles.Count}");
                }
                // a building frame (the lean-to): one post slot, a post in his hand
                {
                    FreshCF(); var br = W.GetComponent<GE.Survival.FireScene.Build.BuildRig>(); if (!br || br.Hands == null) Check22(false, "17 a building frame: the world has the building"); else
                    {
                        // the bag switches the wood rig's own keys off every frame, and with them the frame's F and L: in this world no frame is made or filled by a key
                        Say($"  17 FORCED: the frame staged by the gate, a post put into his hand, and the frame's own keys switched on by the gate (the game has them {(W.InputOn ? "on" : "OFF")} in this world)");
                        yield return StandCF(-55f, 6f, core + Vector3.up * 0.2f); var post = Put("log", 9f, 1.5f); yield return Seconds(0.4f); bool inHand = W.TakeIntoHand(post); yield return QuietCF();
                        var o = At(-55f, 0.7f); var view = Flat(core - o).normalized; var lie = Vector3.Cross(Vector3.up, view); float yaw = Mathf.Atan2(view.x, view.z) * Mathf.Rad2Deg + 180f; var mid0 = o + Quaternion.Euler(0f, yaw, 0f) * new Vector3(1.1f, 0f, 0f); br.PlaceGhost(mid0, yaw); for (int k = 0; k < 3; k++) { var sl0 = br.Preview.Slots.OrderBy(x => Flat(x.A - o).magnitude).First(); mid0 += Flat(o - sl0.A); br.PlaceGhost(mid0, yaw); } // the post's foot onto the spot
                        var lt = br.PlacePreview(); var slot = lt.Slots.OrderBy(x => Flat(x.A - o).magnitude).First();
                        var on = new GameObject("gate: frame keys"); on.AddComponent<FrameKeysOnCF>(); on.AddComponent<FrameKeysOffCF>(); yield return null; Say($"  17 the post in his hand {inHand}, offered {br.Hands.Offered(out var hw)} ({hw.LenM:0.00} m, {hw.Cm:0} cm), the slot {Flat(slot.A - o).magnitude:0.00} m from the spot wants {slot.LenM:0.00} m, {slot.MinCm:0} cm");
                        bool frameOn = false; var own = typeof(GE.Survival.FireScene.Build.BuildRig).GetMethod("OnCross", BindingFlags.NonPublic | BindingFlags.Instance); // the frame's own answer: the fire lies in the same aim and is asked first
                        bool Filled() { var ct = T.Camera.transform; var ray = T.Camera.AimRay; if (ray.direction.sqrMagnitude < 0.5f) ray = new Ray(ct.position, ct.forward); if (slot.Open && own != null) frameOn |= (bool)own.Invoke(br, new object[] { ray, slCF.settings.crossPadM }); return !slot.Open; }
                        yield return On("17 a building frame", -55f, 1.9f, slot.A + Vector3.up * 0.45f, Filled, 1f, null); Say($"  17 the frame's own answer with the crosshair on the open slot: {frameOn}"); Check22(frameOn, "17 a building frame: the frame itself claims the crosshair, not only the fire beside it");
                        Object.DestroyImmediate(on); W.InputOn = false; br.Built.Clear(); foreach (var q in W.W.Pieces.ToList()) if (q.Fixed || q.Kind == "log") W.W.Pieces.Remove(q); yield return Empty();
                        // CORE-F-1d: a frame he is still setting down (L with empty hands), F puts it there
                        FreshCF(); on = new GameObject("gate: frame keys"); on.AddComponent<FrameKeysOnCF>(); on.AddComponent<FrameKeysOffCF>(); yield return StandCF(-55f, 1.9f, core); GateInput.Hold(Key.L, true); yield return null; yield return null; yield return null; GateInput.Hold(Key.L, false); yield return null; yield return null;
                        bool shown = br.Preview != null; Say($"  17 FORCED: the frame's own keys switched on by the gate; L pressed with empty hands, the frame is in front of him {shown}"); Check22(shown, "17 a frame he is setting down: it follows his aim");
                        yield return ReadCF(); Say($"  17 a frame he is setting down, the crosshair on the core, F up: line over the bar [{string.Join(" | ", readCF)}]; prompt [{PromptCF()}]"); Check22(slCF.Aimed && !OtherCF(readCF) && PromptCF() == AskCF, "17 a frame he is setting down: with the crosshair on the core no line offers F for the frame or another thing"); yield return HoldCF(3f); Check22(!OtherCF(barCoreCF), "17 a frame he is setting down: nor during the hold"); Say($"  17 a frame he is setting down, a hold with the crosshair on the core: still in front of him {br.Preview != null}; {ToldCF()}"); Check22(tookCF > 0f && br.Preview != null && br.Built.Count == 0, "17 a frame he is setting down: with the crosshair on the core a hold takes the core, and does not put the frame there");
                        FreshCF(); bool claims = false; bool Put17() { if (br.Preview != null) claims |= CrossCF().Contains("building frame"); return br.Preview == null && br.Built.Count == 1; }
                        yield return On("17 a frame he is setting down", -55f, 1.9f, At(-55f, 0.7f) + Vector3.up * 0.1f, Put17, 1f, null); Say($"  17 the frame he is setting down claims the crosshair: {claims}"); Check22(claims, "17 a frame he is setting down: the frame itself claims the crosshair");
                        Object.DestroyImmediate(on); W.InputOn = false; br.PlacePreview(); br.Built.Clear(); foreach (var q in W.W.Pieces.ToList()) if (q.Fixed) W.W.Pieces.Remove(q); yield return Empty();
                    }
                }
                // the buried box of the camp: dug or opened by a held F
                {
                    FreshCF(); var ex = Object.FindAnyObjectByType<Expedition>(); var bt = ex ? typeof(Expedition).GetField("boxT", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(ex) as Transform : null; if (!bt) Say("  17 the buried box: this world has none: NOT RUN"); else
                    {
                        var o = At(-55f, 0.75f); o.y = G(o); var home = ex.BoxAt; var was = bt.position; Say($"  17 FORCED: the buried box ({Flat(home - core).magnitude:0} m from this sleeper) moved here by the gate"); typeof(Expedition).GetProperty("BoxAt").SetValue(ex, o); bt.position += o - home; yield return Seconds(0.5f); int sc = ex.FScoops;
                        // CORE-F-1d: first under snow: F digs, and that hold turned to the core does not take it
                        var gd = T.Ground; gd.Nearest(o.x, o.z, out int bi, out int bj); float full = ex.settings.boxSize.y + ex.settings.buryM; int nr = Mathf.CeilToInt(1.1f / gd.Cell); var had17 = new Dictionary<Vector2Int, float>();
                        for (int j = bj - nr; j <= bj + nr; j++) for (int i = bi - nr; i <= bi + nr; i++) { float rm = new Vector2(i - bi, j - bj).magnitude * gd.Cell; if (!gd.InRange(i, j) || rm > 1.1f) continue; had17[new Vector2Int(i, j)] = gd.SnowAt(i, j); float want = full * Mathf.Clamp01((1.1f - rm) / 0.4f); if (gd.SnowAt(i, j) < want) gd.AddSnow(i, j, want - gd.SnowAt(i, j)); }
                        var deep = o; deep.y = gd.SurfaceHeight(o.x, o.z) - gd.SnowDepth(o.x, o.z); typeof(Expedition).GetProperty("BoxAt").SetValue(ex, deep); bt.position += deep - o; yield return Seconds(0.5f); var hump = deep; hump.y = G(deep); float over0 = ex.SnowOverBoxM; int sc0 = ex.FScoops;
                        Say($"  17 FORCED: snow heaped over the box by the gate: {over0 * 100f:0} cm over its top, clear of snow {ex.Uncovered}"); Check22(over0 > 0.3f && !ex.Uncovered, "17 the box under snow: it is buried"); yield return StandCF(-55f, 1.9f, slCF.CorePos); yield return WordsCF("17 the box under snow", () => ex.BoxAimed && !ex.Uncovered, "hold F to dig it out"); bool boxOn = false; bool Dug() { if (ex.FScoops == sc0) boxOn |= CrossCF().Contains("a box"); return ex.FScoops > sc0; }
                        yield return On("17 the box under snow, dug by hand", -55f, 1.9f, hump, Dug, 1f, null); Say($"  17 the box under snow: scoops {ex.FScoops - sc0}, snow over it {over0 * 100f:0} -> {ex.SnowOverBoxM * 100f:0} cm, the lamp out {BoxOpened(ex)}; the crosshair on the top of the snow heap, the box claims it: {boxOn}"); Check22(boxOn, "17 the box under snow: the box itself claims the crosshair"); Check22(!BoxOpened(ex), "17 the box under snow: only dug, not opened");
                        FreshCF(); foreach (var h17 in had17) { float d17 = h17.Value - gd.SnowAt(h17.Key.x, h17.Key.y); if (Mathf.Abs(d17) > 1e-4f) gd.AddSnow(h17.Key.x, h17.Key.y, d17); } o.y = G(o); bt.position += o - ex.BoxAt; typeof(Expedition).GetProperty("BoxAt").SetValue(ex, o); yield return Seconds(0.5f); sc = ex.FScoops; yield return StandCF(-55f, 1.9f, slCF.CorePos); yield return WordsCF("17 the buried box, clear of snow", () => ex.BoxAimed && ex.Uncovered, "hold F to open it");
                        yield return On("17 the buried box", -55f, 1.9f, o + Vector3.up * 0.2f, () => BoxOpened(ex) || ex.FScoops > sc, 1.4f, null); typeof(Expedition).GetProperty("BoxAt").SetValue(ex, home); bt.position = was;
                    }
                }
            }
            IEnumerator OnThings()
            {
                // stick
                FreshCF(); WoodPiece Lay(Vector3 o, Vector3 lie) { var q = W.W.MakeOf("stick", 2.5f, 0.7f, W.startWet, o - lie * 0.35f, o + lie * 0.35f); W.W.Pieces.Add(q); W.PlaceAt(q, o, lie); return q; }
                foreach (var q in W.W.Pieces.ToList()) if (q.Kind == "stick" && !q.Held) W.W.Pieces.Remove(q);
                { var o = At(55f, 0.7f); var q = Lay(o, Vector3.Cross(Vector3.up, Flat(o - core)).normalized); yield return Seconds(0.8f); yield return On("14 a stick on the ground", 55f, 1.9f, q.Mid, () => !W.W.Pieces.Contains(q), 1f, "take stick"); }
                { FreshCF(); var o = At(55f, 0.7f); var q = Lay(o, Vector3.Cross(Vector3.up, Flat(o - core)).normalized); yield return Seconds(0.8f); yield return StandCF(55f, 1.9f, q.Mid); yield return HoldCF(0.12f); yield return Seconds(0.3f); bool got = !W.W.Pieces.Contains(q); Say($"  14 a tap of F on a stick: taken {got}; {ToldCF()}"); Check22(got && !slCF.Taken, "14 a stick: one tap of F picks it up too"); if (!got) W.W.Pieces.Remove(q); }
                // stone
                { FreshCF(); items.ClearByHand(); var o = At(-55f, 0.7f); items.SetByHand("cobble", o, 20f, 950); yield return Seconds(0.5f); var th = items.ByHand[0]; yield return On("14 a stone on the ground", -55f, 1.9f, th.transform.position, () => !th || !th.gameObject.activeInHierarchy || !items.ByHand.Contains(th), 1f, "take"); }
                // dip at the fire
                {
                    FreshCF(); var fireAt = slCF.FireSpot; var a = T.Player.transform.position + right * 0.8f; if (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); }
                    float edge = 2.72f - Flat(slCF.Front - core).magnitude; var spot = fireAt; float dgD = 0f; string triedD = "";
                    // the camera faces the core: a stand and a point in the fire with the core inside its old reach and aim (measured, not read from the claim: that is what is tested)
                    bool foundD = false; foreach (float dg in new[] { 0f, 20f, -20f, 35f, -35f }) { foreach (float to in new[] { 0.7f, 0.5f, 0.3f, 0.9f })
                    {
                        var lk = fireAt - fwd * to; lk.y = G(lk); yield return StandCF(dg, edge, lk); float aw = Flat(core - T.Player.transform.position).magnitude, an = Vector3.Angle(Flat(T.Camera.transform.forward), Flat(core - T.Camera.transform.position)); bool inFire = OnFireCF(-0.05f);
                        triedD += $" {dg:0}/{to:0.0}:{aw:0.00} m {an:0} deg{(inFire ? " in the fire" : "")}"; if (inFire && aw <= slCF.settings.takeM - 0.03f && an <= slCF.settings.takeDeg - 2f) { foundD = true; dgD = dg; spot = lk; break; }
                    } if (foundD) break; }
                    Say($"  14 looked for a stand at the fire facing the core (degrees off the front / m from the fire's middle towards the core):{triedD}"); Check22(foundD, "14 a cold stick: there is a stand with the crosshair in the fire and the core in its old reach and aim");
                    // the stick only now: one held through the search above catches fire by itself, and a burning stick has nothing to dip
                    yield return StandCF(-55f, 6f, core + Vector3.up * 0.2f); a = T.Player.transform.position + right * 0.8f + fwd * 0.6f; a.y = G(a); var h = Lay(a, right); yield return Seconds(0.3f); bool inHand = W.TakeIntoHand(h); yield return QuietCF(); Say($"  14 FORCED: a new cold stick put into his hand by the gate: {inHand}");
                    dipCF = false; yield return On("14 a cold stick held at the fire", dgD, edge, spot, () => dipCF, 1.4f, null);
                    W.DipStop(); if (W.Live != null) { var l = W.Live; W.PutAway(l); W.W.Pieces.Remove(l); }
                }
                // the ammo case, the ammo box, a place to search, a soldier
                var c = pat.Cases.FirstOrDefault(x => !x.Empty); if (c == null) Check22(false, "14 an ammo case: there is one"); else
                { FreshCF(); var home = c.At; var o = At(-55f, 0.65f); c.At = o; if (c.Root) c.Root.position = o; int n0 = c.Left.Sum(x => x.n); yield return On("14 an ammo case", -55f, 1.9f, o + Vector3.up * 0.15f, () => c.Left.Sum(x => x.n) < n0, 0.8f, null); c.At = home; if (c.Root) c.Root.position = home; }
                var bx = pat.Boxes.FirstOrDefault(x => x.By == slCF); if (bx == null) Check22(false, "14 the ammo box: there is one"); else
                { FreshCF(); var home = bx.Root.position; float bt = bx.BeatT; int had0 = bx.Rifle; var o = At(-55f, 0.65f); bx.Root.position = o; bx.Rifle = 6; bx.In = true; bx.BeatT = Time.time + 1e6f; yield return On("14 the ammo box", -55f, 1.9f, o + Vector3.up * 0.2f, () => bx.Rifle < 6, 2f, null); bx.Root.position = home; bx.BeatT = bt; bx.Rifle = had0; }
                // BOX-WORD-1: F held at the box with nothing else in the aim: the box answers, the bag does not say "nothing under the crosshair" first
                if (bx != null) foreach (bool on in new[] { true, false })
                {
                    FreshCF(); var keep = HoldWordsCF(!on); var home = bx.Root.position; float bt = bx.BeatT; int had0 = bx.Rifle;
                    yield return StandCF(-55f, 7f, slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 14f + Vector3.up * 1.5f); var o = T.Player.transform.position + T.Player.transform.right * 0.9f; o.y = G(o); bx.Root.position = o; bx.Rifle = 6; bx.In = true; bx.BeatT = Time.time + 1e6f; yield return null; yield return null;
                    string aim = invCF.AimNote(); yield return HoldCF(2.5f); bool wrong = wordsCF.Any(w => w.Contains("nothing under the crosshair")); Say($"  16 {(on ? "the ammo box" : "THE FIX TAKEN OFF")}: {aim}; in it 6 -> {bx.Rifle}; {ToldCF()}");
                    if (on) Check22(bx.Rifle < 6 && !wrong && wordsCF.Count > 0 && wordsCF[0].StartsWith("from the box"), "16 F held at the ammo box: the first word is the box's, never \"nothing under the crosshair\""); else Check22(wrong, "16 the fix taken off: \"nothing under the crosshair\" is back (the check can fail)");
                    bx.Root.position = home; bx.BeatT = bt; bx.Rifle = had0; HoldWordsBackCF(keep);
                }
                // SOLDIER-WORD-1: F held at a frozen soldier with nothing else in the aim: he is searched, the bag does not say "nothing under the crosshair" over it
                var b18 = fz.Bodies.FirstOrDefault(x => !x.Searched); if (b18 == null) Check22(false, "18 a frozen soldier: there is one"); else foreach (bool on in new[] { true, false })
                {
                    FreshCF(); var keep = HoldWordsCF(!on); var home = b18.At; var me = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 7f; var o = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 8.4f; o.y = G(o);
                    yield return StandCF(-55f, 7f, o + Vector3.up * 0.3f); b18.At = o; b18.Searched = false; yield return null; yield return null; bool aim = fz.Aimed == b18; string note = invCF.AimNote(); yield return HoldCF(4f); bool wrong = wordsCF.Any(w => w.Contains("nothing under the crosshair"));
                    Say($"  18 {(on ? "a frozen soldier" : "THE FIX TAKEN OFF")}: aimed {aim}; {note}; searched {b18.Searched}; {ToldCF()}");
                    if (on) Check22(aim && b18.Searched && !wrong && wordsCF.Any(w => w.StartsWith("searching")), "18 F held at a frozen soldier: \"searching...\" and what was found, never \"nothing under the crosshair\""); else Check22(aim && wrong, "18 the fix taken off: \"nothing under the crosshair\" is back (the check can fail)");
                    b18.At = home; b18.Searched = false; HoldWordsBackCF(keep);
                }
                var sp = search.Spots.FirstOrDefault(x => !x.Searched); if (sp == null) Check22(false, "14 a place to search: there is one"); else
                { FreshCF(); var home = sp.At; var o = At(-55f, 0.65f) + Vector3.up * 0.3f; sp.At = o; yield return On("14 a place to search", -55f, 1.9f, o, () => sp.Searched, 2.2f, "search"); sp.At = home; sp.Searched = false; }
                var bd = fz.Bodies.FirstOrDefault(x => !x.Searched); if (bd == null) Check22(false, "14 a frozen soldier: there is one"); else
                { FreshCF(); var home = bd.At; var o = At(-55f, 0.65f); bd.At = o; yield return On("14 a frozen soldier", -55f, 1.9f, o + Vector3.up * 0.3f, () => bd.Searched, 3f, null); bd.At = home; bd.Searched = false; }

                // ===== 17. CORE-F-1c: the sledge, the bench, a dropped bundle (taps), a building frame and the buried box (presses and holds) =====
                yield return OnMore();

                // ===== 15. a core he has dropped, a stick lying beside it =====
                {
                    var at = slCF.Front + Quaternion.Euler(0f, -55f, 0f) * fwd * 4.5f; at.y = G(at); var side = Quaternion.Euler(0f, -55f, 0f) * right; var o = at + side * 0.45f; o.y = G(o); WoodPiece q = null;
                    IEnumerator DropCF() { FreshCF(); slCF.TakeNow(T.Player.transform); yield return null; typeof(SwarmSleeper).GetMethod("Drop", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(slCF, new object[] { at }); yield return Seconds(0.3f); }
                    float OutTo(float m) => 4.5f + m; yield return DropCF(); q = Lay(o, right); yield return Seconds(0.6f);
                    yield return StandCF(-55f, OutTo(1.8f), slCF.CorePos); bool wood = W.Aimed == q; bool dr = slCF.Dropped; yield return HoldCF(3f); Say($"  15 FORCED: the core dropped there by the gate: {dr}; the crosshair on it, the stick in the old wide aim {wood}; before [{promptFirstCF}]; {ToldCF()}"); Check22(dr && aimedCF && promptFirstCF == AskCF && tookCF > 0f && W.W.Pieces.Contains(q) && wordsCF.Count == 0, "15: a dropped core under the crosshair: one hold takes the core and leaves the stick");
                    W.W.Pieces.Remove(q); o = at + side * 0.75f; o.y = G(o); yield return DropCF(); q = Lay(o, right); yield return Seconds(0.6f); yield return On("15 a stick beside the dropped core", -55f, OutTo(1.8f), q.Mid, () => !W.W.Pieces.Contains(q), 1f, "take stick"); if (W.W.Pieces.Contains(q)) W.W.Pieces.Remove(q);
                }
            }
            yield return AfterHoldCF(); // ONE-WORLD-1 (Coder 3, the Lead 12-27): after a hold on the core the other lines still come; CwProbeCoreAfter.cs
            r.S.patrolAfterWakeS = pw; r.S.patrolAfterAxeS = pa; SwarmSleeper.GateBlastOff = false; GateInput.End(); Pump32(false); Say($"RESULT cwCoreF seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " RED")}"); Done(fails22 > 0 ? 1 : 0);
        }
    }
}
