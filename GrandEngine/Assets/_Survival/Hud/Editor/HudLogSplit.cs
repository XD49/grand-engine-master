using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // WOOD-SPLIT-1: the axe on a log's end, in the play world, by real mouse presses; the pictures are his own screen (GE_SPLIT_OUT).
    // Needs, as Play starts: -mySwitches <his play set plus wood.split_lengthwise,1 and wood.no_log_in_pack,1>.
    // FORCED: the logs are laid by the check, the axe is put on his bar, he is kept well and set on the ground there, the weather is clear noon
    public static partial class HudGate
    {
        public static void LogSplitRun()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("log_split.txt", RunLogSplit());
        }

        static IEnumerator SplitStill(string name)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_SPLIT_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            yield return Shot();
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            yield return CoalFree(name);
        }
        static WoodPiece LayLog(string kind, float cm, float len, Vector3 mid, Vector3 dir)
        {
            var p = Wood.W.MakeOf(kind, cm, len, 0.1f, mid - dir * len * 0.5f, mid + dir * len * 0.5f);
            Wood.W.Pieces.Add(p); Wood.PlaceAt(p, mid, dir); return p;
        }
        static Vector3 SplitAt(WoodPiece p, float fromA) => p.A + (p.B - p.A).normalized * fromA + Vector3.up * WoodFireRig.VisR(p) * 0.8f;
        static int SticksNear(Vector3 at) => Wood.W.Pieces.Count(p => p.Kind == "stick" && !p.Held && (p.Mid - at).magnitude < 4f);

        // strikes the log's end until it opens; says how many strikes it took
        static IEnumerator SplitOne(string what, WoodPiece p, string still)
        {
            var he = Ground(p.Mid + Vector3.Cross(Vector3.up, (p.B - p.A).normalized) * 1.1f + (p.A - p.Mid) * 0.8f);
            O.Move.Place(he, 0f); yield return Kept(1.5);
            var at = p.Mid; int want = LogSplitRules.Live.Sticks(p), need = LogSplitRules.Live.Strikes(p), had = SticksNear(at), made = LogSplit.I.SticksMade, hits = LogSplit.I.Strikes;
            yield return CoalLook(SplitAt(p, 0.1f)); yield return Kept(0.6);
            Say(LogSplit.I.EndAimed == p && LogSplit.I.Acts && LogSplit.I.Word.StartsWith("split along"), $"{what}: the crosshair on its end, {coalOff:0.0} degrees off; the sign says \"{LogSplit.I.Word}\" (aimed: {(Wood.Aimed == null ? "nothing" : Wood.Aimed.Name)})");
            yield return SplitStill(still + "_1_sign");
            bool half = false;
            for (int k = 0; k < need * 3 && Wood.W.Pieces.Contains(p); k++)
            {
                yield return GateInput.Click(); yield return Kept(1.6);
                if (!half && LogSplit.I.Progress(p) > 0) { half = true; yield return SplitStill(still + "_2_cracked"); }
                if (Wood.W.Pieces.Contains(p)) { yield return CoalLook(SplitAt(p, 0.1f)); yield return Kept(0.3); }
            }
            yield return Kept(1);
            bool gone = !Wood.W.Pieces.Contains(p); int n = LogSplit.I.SticksMade - made, lie = SticksNear(at) - had;
            Say(gone && n == want && lie == want && LogSplit.I.Strikes - hits == need, $"{what}: {LogSplit.I.Strikes - hits} strikes (rule {need}) gave {n} sticks (rule {want}), {lie} lie there; the log is {(gone ? "gone" : "still there")}");
            yield return CoalLook(at); yield return Kept(0.5);
            yield return SplitStill(still + "_3_sticks");
        }

        static IEnumerator RunLogSplit()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
            Say(LogSplitRules.Split && LogSplitRules.NoLogInPack && LogSplit.I && bag && axe, "both switches are on and the rule is in the scene");
            if (!LogSplit.I || !bag || !axe) yield break;
            yield return ForestCalm();
            bag.Inv.Slots[0].Id = "axe"; bag.Inv.Slots[0].Things.Clear(); bag.Inv.Slots[0].Things.Add("axe"); bag.Select(0); yield return Kept(1);
            var at = forestHe; var ax = Vector3.right;

            // 1. what his felling gives him: a 0.7 m length off a thin stem, and a trunk
            yield return SplitOne("1. a 0.7 m length, 8 cm", LayLog("log", 8f, 0.7f, Ground(at + new Vector3(0f, 0f, 4f)), ax), "length");
            var trunk = LayLog("trunk", 22f, 2.4f, Ground(at + new Vector3(0f, 0f, 9f)), ax);

            // 2. the trunk's middle: as today, a cut across
            O.Move.Place(Ground(trunk.Mid + new Vector3(0f, 0f, -1.2f)), 0f); yield return Kept(1.5);
            int s0 = LogSplit.I.Strikes; yield return CoalLook(SplitAt(trunk, 1.2f)); yield return Kept(0.6);
            string word = LogSplit.I.Word; yield return SplitStill("trunk_0_middle");
            yield return GateInput.Click(); yield return Kept(1.6);
            Say(word.StartsWith("cut across") && LogSplit.I.Strikes == s0 && LogSplit.I.Progress(trunk) == 0, $"2. the trunk's middle: the sign says \"{word}\"; a strike there is no split strike; the axe says \"{Wood.LastSay}\"");
            yield return SplitOne("3. a 2.4 m trunk, 22 cm", trunk, "trunk");

            // 4. a round and a split log: nothing of this rule
            foreach (var (kind, cm) in new[] { ("round", 24f), ("log", 11f) })
            {
                var p = LayLog(kind, cm, 0.33f, Ground(at + new Vector3(0f, 0f, kind == "round" ? 14f : 17f)), ax);
                O.Move.Place(Ground(p.Mid + new Vector3(0f, 0f, -1.1f)), 0f); yield return Kept(1.5);
                yield return CoalLook(SplitAt(p, 0.1f)); yield return Kept(0.6);
                Say(LogSplit.I.Word == "" && LogSplit.I.EndAimed == null, $"4. a {p.Name}: this rule says nothing (\"{LogSplit.I.Word}\")");
                // 5. none of them goes in the pack
                int had = bag.Inv.Slots.Sum(s => s.Count); bool took = bag.OneHand(p, out string why);
                Say(!took && why.Contains("never in the pack"), $"5. a {p.Name} into the pack: {(took ? "taken" : "refused")}, \"{why}\"");
                Say(bag.LaidNotPacked(p) && Wood.W.Pieces.Contains(p) && bag.Inv.Slots.Sum(s => s.Count) == had, $"6. a {p.Name} that was in the pack and is put away: it lies in the world, \"{bag.LastSay}\"");
            }
            var st = Wood.W.Pieces.FirstOrDefault(p => p.Kind == "stick" && !p.Held && !p.Carried);
            string no = ""; Say(st != null && bag.OneHand(st, out no), $"7. a stick of the split still goes in the pack {no}");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
