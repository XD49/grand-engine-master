using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // LOOK-AT-1: one press of F changes one thing, for every two kinds that have joined the arbiter (Core/FPick.Lays). A new kind comes in by
    // joining: nothing is written here for it. What a press did is read from each thing's own State, not from what the parts say.
    public static partial class CwProbe
    {
        static IEnumerator LookPairs(Vector3 home, float yaw)
        {
            var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>();
            var fire = UnityEngine.Object.FindAnyObjectByType<WoodFireRig>();
            var kinds = FPick.Lays.Keys.ToList();
            var unlaid = TableReader.Get("f_order").Rows.Select(r => r.Id).Where(id => !FPick.Lays.ContainsKey(id) && !FPick.OwnPress.ContainsKey(id)).ToList();
            foreach (var own in FPick.OwnPress) Say($"  not laid here: {own.Key}. Its own press: {own.Value}");
            Say($"  every two of: {string.Join(", ", kinds)}. FORCED: laid 0.8 m from each other before him, the pack and his hands emptied each time");
            Check22(kinds.Count > 0 && unlaid.Count == 0, $"every kind in f_order.csv can be laid for this check (not: {(unlaid.Count == 0 ? "none" : string.Join(", ", unlaid))})");

            Vector3 At(float deg)
            {
                var q = home + Quaternion.Euler(0f, yaw + deg, 0f) * Vector3.forward * 1.35f;
                q.y = T.Player.Ground.SurfaceHeight(q.x, q.z);
                return q;
            }
            void Clear()
            {
                foreach (var s in inv.Inv.Slots) while (!s.Empty) inv.TakeOne(s.Id);
                inv.Inv.Selected = -1;
                foreach (var p in fire.W.Pieces.ToArray()) if (Flat(p.Mid - home).magnitude < 3f && p != fire.Dragged && p != fire.Live) fire.W.Pieces.Remove(p);
            }

            // the words: what the sign reads when each kind lies alone and the arbiter has it; then, for every pair, the sign must be the picked thing's
            var sign = UnityEngine.Object.FindAnyObjectByType<GE.Survival.Hud.GameHud>();
            string Sign() => sign && sign.OnScreen.Contains(GE.Survival.Hud.HudParts.PromptWord) ? ((sign.OnScreen.Contains(GE.Survival.Hud.HudParts.PromptKey) ? sign.Written(GE.Survival.Hud.HudParts.PromptKey) : "") + " " + sign.Written(GE.Survival.Hud.HudParts.PromptWord)).Trim() : "";
            var alone = new Dictionary<string, string>(); var wordFaults = new List<string>(); int wordsRead = 0;
            foreach (var kind in kinds)
            {
                Clear(); O.Move.Place(home, yaw);
                var one = FPick.Lays[kind](At(0f));
                yield return ShovelGo(0.15f); yield return ShovelLook(one.LookAt); yield return ShovelGo(0.3f);
                if (ReferenceEquals(FPick.What, one.What)) alone[kind] = Sign(); else Say($"  WORDS {kind}: lying alone it is not the arbiter's thing, so its sign is not known");
                one.Away(); yield return ShovelGo(0.1f);
            }
            Say("  WORDS alone: " + string.Join("; ", alone.Select(x => $"{x.Key} = '{x.Value}'")));

            int presses = 0, thirds = 0, refused = 0, bypassed = FPick.Bypassed;
            var faults = new List<string>();
            // AIM-OUTLINE-2 (the Lead 1 Jan): one act = one press until its release, on the thing outlined when it began; beats of one hold on that thing are one act.
            // Two claims of their own keep what the beats no longer count: nothing else changes in an act, and a hold never goes over to another thing
            var otherChanged = new List<string>(); var wentOver = new List<string>(); var beats = new List<string>(); var landOnly = new List<string>();
            string Own(string s) { int k = s.IndexOf(" | land", StringComparison.Ordinal); return k < 0 ? s : s.Substring(0, k); }
            for (int i = 0; i < kinds.Count; i++)
            for (int j = i; j < kinds.Count; j++)
            for (int way = 0; way < 4; way++) // a tap on the one, a tap on the other, a tap between them, a hold on the one
            {
                Clear();
                O.Move.Place(home, yaw);
                var a = FPick.Lays[kinds[i]](At(-17f));
                var b = FPick.Lays[kinds[j]](At(17f));
                if (ReferenceEquals(a.What, b.What)) // the world has only one of this kind
                {
                    a.Away();
                    break;
                }
                yield return ShovelGo(0.15f);
                yield return ShovelLook(way == 1 ? b.LookAt : way == 2 ? () => Vector3.Lerp(a.LookAt(), b.LookAt(), 0.5f) : a.LookAt);
                object aimed = way == 1 ? b.What : way == 2 ? null : a.What;
                bool right = aimed == null || ReferenceEquals(FPick.What, aimed) || Before(FPick.What, a, b, aimed); // asked before the press: it may open a list
                {
                    yield return ShovelGo(0.1f);
                    string pk = ReferenceEquals(FPick.What, a.What) ? kinds[i] : ReferenceEquals(FPick.What, b.What) ? kinds[j] : null;
                    if (pk != null && alone.TryGetValue(pk, out string wantWords))
                    {
                        wordsRead++; string got = Sign();
                        if (got != wantWords) { string wf = $"{kinds[i]} and {kinds[j]}: the arbiter has the {(ReferenceEquals(FPick.What, a.What) ? "first" : "second")} ({pk}), the sign reads '{got}', alone it reads '{wantWords}'"; if (!wordFaults.Contains(wf)) wordFaults.Add(wf); }
                    }
                }
                string a0 = a.State(), b0 = b.State();
                int far = fire.OutOfReach;
                lookDid.Clear();
                if (way == 3)
                {
                    In5.Hold(Key.F, true);
                    yield return ShovelGo(0.9f);
                    In5.Hold(Key.F, false);
                }
                else yield return Tap5(Key.F);
                yield return ShovelGo(0.2f);
                presses++;
                object shown = FPick.Pressed; // what had the outline in the frame F went down
                bool third = shown != null && !ReferenceEquals(shown, a.What) && !ReferenceEquals(shown, b.What);
                if (third) thirds++;
                bool no = fire.OutOfReach != far && shown is GE.Survival.Fire.WoodPiece; // the outlined log said "step up to it": an answer, and nothing may change
                if (no) refused++;

                string a1 = a.State(), b1 = b.State();
                bool ca = Own(a1) != Own(a0), cb = Own(b1) != Own(b0); // the thing's own state; the land's change (snow thrown on it) is logged apart
                var acts = lookDid.FindAll(d => d.on == WillAct.Key.F);
                var onShown = acts.FindAll(d => ReferenceEquals(d.what, shown)); var onOther = acts.FindAll(d => !ReferenceEquals(d.what, shown));
                int partsOn = onShown.Select(d => d.by).Distinct().Count();
                string Of(object o) => o == null ? "nothing" : ReferenceEquals(o, a.What) ? kinds[i] : ReferenceEquals(o, b.What) ? (i == j ? "the other " : "") + kinds[j] : "a third thing";
                string why = "";
                if (shown == null) why = "nothing is outlined";
                else if (!right) why = "the crosshair is on another thing than the outline";
                // a hold takes the others of its kind with it
                else if (ca && cb && !(way == 3 && i == j)) why = "one press changed both";
                else if (no && (ca || cb)) why = "refused in words, and something changed";
                else if (way != 3 && !third && !no && !ca && !cb) why = "the press changed nothing";
                else if (ca != cb && !ReferenceEquals(ca ? a.What : b.What, shown)) why = "another thing changed than the outlined one";
                else if (onOther.Count > 0) why = "the part says it acted on another thing";
                else if (partsOn > 1) why = "two parts acted on it";
                else if (way != 3 && onShown.Count > 1) why = "one tap acted twice";
                string pairName = $"{kinds[i]} and {kinds[j]}, {new[] { "tap on the first", "tap on the second", "tap between them", "hold on the first" }[way]}";
                if (shown != null && right && !no && (ca != cb && !ReferenceEquals(ca ? a.What : b.What, shown) || ca && cb && !(way == 3 && i == j))) otherChanged.Add($"{pairName} (outlined {Of(shown)})");
                if (onOther.Count > 0) wentOver.Add($"{pairName} (outlined {Of(shown)}; acted on {string.Join(", ", onOther.Select(d => Of(d.what)).Distinct())})");
                if (way == 3 && onShown.Count > 1) beats.Add($"{Of(shown)} {onShown.Count}");
                if (a1 != a0 && !ca || b1 != b0 && !cb) landOnly.Add($"{pairName}: {(a1 != a0 && !ca ? kinds[i] : "")} {(b1 != b0 && !cb ? kinds[j] : "")}");
                if (why != "") faults.Add($"{kinds[i]} and {kinds[j]}, {new[] { "tap on the first", "tap on the second", "tap between them", "hold on the first" }[way]}: {why} (outlined {Of(shown)}; changed {(ca ? kinds[i] : "")} {(cb ? kinds[j] : "")})");
                if (fire.Dragged != null || fire.Live != null)
                {
                    yield return Tap5(Key.Q);
                    yield return ShovelGo(0.3f);
                }
                a.Away();
                b.Away();
                yield return ShovelGo(0.1f);
            }
            foreach (var f in faults.Take(20)) Say("  FAULT " + f);
            Check22(faults.Count == 0 && FPick.Bypassed == bypassed, $"{presses} presses over every two kinds: one press, one thing, the outlined one ({faults.Count} faults, {thirds} went to a thing of the world's lying there, {refused} refused in words as out of reach, {FPick.Bypassed - bypassed} acts past the arbiter {FPick.BypassedBy})");

            Say($"  BEATS per held act (the outlined thing, beats in one hold; each hold one act): {(beats.Count == 0 ? "none over 1" : string.Join("; ", beats))}");
            Say($"  LAND only (snow thrown on it, its own state unchanged: not the press's act on it): {landOnly.Count}{(landOnly.Count == 0 ? "" : ": " + string.Join("; ", landOnly.Take(12)))}");
            foreach (var f in otherChanged.Take(10)) Say("  OTHER CHANGED " + f);
            Check22(otherChanged.Count == 0, $"in every act no other thing than the outlined one changes its own state ({otherChanged.Count} acts where one did; a hold gathering its own kind in reach excepted)");
            foreach (var f in wentOver.Take(10)) Say("  WENT OVER " + f);
            Check22(wentOver.Count == 0, $"no press goes over to another thing before its release ({wentOver.Count} presses where a part acted on another thing than the outlined one)");
            foreach (var wf in wordFaults) Say("  WORDS MISMATCH " + wf);
            Say($"  WORDS: {wordsRead} signs read over the pairs, {wordFaults.Count} name another thing than the arbiter's (a note, not a red line: each is looked at on its own)");

            // one sign: a thick tree in his hands (as when it stands behind the thing, inside the hands' flat cone) must not take the sign from the arbiter's thing
            {
                var loopRig = UnityEngine.Object.FindAnyObjectByType<LoopRig>(); var axe = UnityEngine.Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>();
                var thick = loopRig && axe ? axe.Trees.Where(t => t != null && !t.Falling && !loopRig.Thin(t)).OrderBy(t => Flat(t.At - home).sqrMagnitude).FirstOrDefault() : null;
                if (thick == null || !sign || !FPick.Lays.ContainsKey("stone")) Check22(false, $"a thick tree behind the thing: could not be set up (thick tree {thick != null}, the HUD {(bool)sign}, a stone can be laid {FPick.Lays.ContainsKey("stone")})");
                else
                {
                    Clear(); O.Move.Place(home, yaw);
                    var st = FPick.Lays["stone"](At(0f));
                    yield return ShovelGo(0.15f); yield return ShovelLook(st.LookAt); yield return ShovelGo(0.3f);
                    string aloneS = Sign(); bool had = ReferenceEquals(FPick.What, st.What);
                    loopRig.GateTree = thick; yield return ShovelGo(0.4f);
                    string signWith = Sign(), tree = loopRig.TreeLine; bool has = ReferenceEquals(FPick.What, st.What);
                    loopRig.GateTree = null; st.Away(); yield return ShovelGo(0.1f);
                    Check22(had && has && tree != "" && aloneS.StartsWith("F ") && signWith == aloneS, $"FORCED a thick tree in his hands behind the stone he looks at ('{tree}'): the sign still names the stone: '{signWith}' (without the tree: '{aloneS}'; the arbiter has the stone {had} / {has})");
                }
            }

            // the check itself: a part that acts without asking must be seen
            int n = FPick.Bypassed;
            WillAct.Did(WillAct.Key.F, fire, fire);
            Check22(FPick.Bypassed == n + 1, "FORCED a part that acts on F without having won: it is counted");
        }

        // is the outlined one also under the crosshair, and in front of the aimed one?
        static bool Before(object shown, FPick.Laid a, FPick.Laid b, object aimed)
        {
            if (!ReferenceEquals(shown, a.What) && !ReferenceEquals(shown, b.What)) return false;
            var s = FPick.OffCross(T.Camera.AimRay, FPick.Shown);
            var at = ReferenceEquals(aimed, a.What) ? a.LookAt() : b.LookAt();
            return s.Off <= 0f && s.Deep < Vector3.Distance(T.Camera.AimRay.origin, at);
        }
    }
}
