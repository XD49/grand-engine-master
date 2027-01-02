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

        static WoodPiece LogAt(Vector3 at) => Wood.W.Pieces.Where(p => (p.Kind == "log" || p.Kind == "trunk") && !p.Held && (p.Mid - at).magnitude < 0.8f).OrderBy(p => (p.Mid - at).magnitude).FirstOrDefault();
        // strikes the log's end until nothing is left of it; a strike leaves a thinner log, so it is found again by its place
        static IEnumerator SplitOne(string what, WoodPiece p, string still)
        {
            var he = Ground(p.Mid + Vector3.Cross(Vector3.up, (p.B - p.A).normalized) * 1.1f + (p.A - p.Mid) * 0.8f);
            O.Move.Place(he, 0f); yield return Kept(1.5);
            var at = p.Mid; int want = LogSplitRules.Live.Sticks(p), need = LogSplitRules.Live.Strikes(p), had = SticksNear(at), made = LogSplit.I.SticksMade, hits = LogSplit.I.Strikes;
            yield return CoalLook(SplitAt(p, 0.1f)); yield return Kept(0.6);
            Say(LogSplit.I.EndAimed == p && LogSplit.I.Acts && LogSplit.I.Word.StartsWith($"split along its length: {want} stick") && LogSplit.I.Word.Contains($", {need} strike"), $"{what}, {WoodFireRig.VisR(p) * 200f:0} cm as drawn, {p.Kg:0.0} kg: the crosshair on its end, {coalOff:0.0} degrees off; the sign says \"{LogSplit.I.Word}\" (aimed: {(Wood.Aimed == null ? "nothing" : Wood.Aimed.Name)})");
            yield return SplitStill(still + "_1_sign");
            bool half = false; var log = p;
            for (int k = 0; k < need * 3 && log != null; k++)
            {
                int s0 = LogSplit.I.Strikes, m0 = LogSplit.I.SticksMade, before = LogSplitRules.Live.Sticks(log);
                yield return GateInput.Click(); yield return Kept(1.6);
                log = LogAt(at); int off = LogSplit.I.SticksMade - m0, left = log == null ? 0 : LogSplitRules.Live.Sticks(log);
                if (LogSplit.I.Strikes > s0) Say(off == Mathf.Min(before, LogSplitRules.Live.PerStrike) && left == before - off, $"{what}: a strike took {off} off, {left} left in it{(log == null ? "" : $", now {WoodFireRig.VisR(log) * 200f:0} cm as drawn")}; it said \"{Wood.LastSay}\"");
                if (log == null) break;
                yield return CoalLook(SplitAt(log, 0.1f)); yield return Kept(0.4);
                if (!half && LogSplit.I.Strikes > s0) { half = true; yield return SplitStill(still + "_2_first_strike"); }
            }
            yield return Kept(1);
            int n = LogSplit.I.SticksMade - made, lie = SticksNear(at) - had;
            Say(log == null && n == want && lie == want && LogSplit.I.Strikes - hits == need, $"{what}: {LogSplit.I.Strikes - hits} strikes (rule {need}) gave {n} sticks (rule {want}), {lie} lie there; the log is {(log == null ? "gone" : "still there")}");
            yield return CoalLook(at); yield return Kept(0.5);
            yield return SplitStill(still + "_3_sticks");
        }

        // a save made with the rule off (sticks of odd sizes in the pack, in the world, a burnt stub) is loaded with it on. The check's own file
        static IEnumerator OldSave(LoopInventory bag, Vector3 at, Vector3 ax)
        {
            string sav = System.IO.Path.Combine(Application.temporaryCachePath, "wood_split_old.sav"); foreach (var x in new[] { "", ".bak", ".builds" }) System.IO.File.Delete(sav + x);
            var place = bag.Inv.Slots.FirstOrDefault(x => x.Empty); if (place == null) { Say(false, "8. no empty place for the old sticks"); yield break; }
            WoodPiece Make(float cm, float len) => Wood.W.MakeOf("stick", cm, len, 0.1f, Vector3.zero, Vector3.right * len);
            WoodPiece[] InPack() => bag.Inv.Slots.Where(x => x.Id == "stick").SelectMany(x => x.Things).OfType<WoodPiece>().ToArray();
            int others = InPack().Length; LogSplitRules.SetSplit(false);
            var stub = Make(2.4f, 0.7f); stub.S[0].Charred = true; stub.S[0].Kg *= 0.5f;
            place.Id = "stick"; place.Things.Clear(); place.Things.AddRange(new object[] { Make(3f, 0.9f), Make(1.7f, 0.5f), stub });
            var spot = Ground(at + new Vector3(8f, 0f, 9f)); LayLog("stick", 3f, 0.9f, spot, ax); yield return Kept(1);
            WoodPiece There() => Wood.W.Pieces.Where(x => x.Kind == "stick" && !x.Held && OneStick.IsOdd(x) && (x.Mid - spot).magnitude < 2f).OrderBy(x => (x.Mid - spot).magnitude).FirstOrDefault();
            int odd0 = InPack().Count(OneStick.IsOdd); bool lay0 = There() != null; string s1 = O.SaveDebug(sav);
            LogSplitRules.SetSplit(true); string s2 = O.LoadDebug(sav); yield return Kept(2);
            var now = InPack(); var left = now.Where(OneStick.IsOdd).ToArray(); var lying = There();
            Say(s1.StartsWith("saved") && s2.StartsWith("loaded") && odd0 == 3 && lay0, $"8. an old save: {odd0} odd sticks in the pack and {(lay0 ? "one" : "NONE")} on the ground, \"{s1}\", then \"{s2}\"");
            Say(now.Length == others + 3 && left.Length == 1 && left[0].S[0].Charred, $"8. after the load {now.Length} sticks in the pack (had {others + 3}), {left.Length} of another size (the burnt stub stays as it was)");
            Say(lying != null && Mathf.Abs(lying.Cm - 3f) < 0.01f && Mathf.Abs(lying.Len - 0.9f) < 0.01f, $"8. the one on the ground: {(lying == null ? "GONE" : $"{lying.Cm:0.0} cm x {lying.Len:0.00} m, as it was saved")}");
            if (lying == null) yield break;
            bool got = bag.Store(lying); var after = InPack();
            Say(got && after.Length == now.Length + 1 && after.Count(OneStick.IsOdd) == 1, $"8. picked up it is the standard stick: {after.Length} in the pack, {after.Count(OneStick.IsOdd)} of another size");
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

            // 1. 0.7 m lengths, 30 and 56 cm as drawn; then a trunk that is too long
            yield return SplitOne("1. a 0.7 m length", LayLog("log", 15f, 0.7f, Ground(at + new Vector3(0f, 0f, 4f)), ax), "length30");
            yield return SplitOne("1. a thick 0.7 m length", LayLog("trunk", 28f, 0.7f, Ground(at + new Vector3(5f, 0f, 4f)), ax), "length56");
            var trunk = LayLog("trunk", 20f, 2.4f, Ground(at + new Vector3(0f, 0f, 9f)), ax);

            // 2. a trunk over the longest length: its end says to cut it shorter, a strike cuts it across
            O.Move.Place(Ground(trunk.Mid + new Vector3(0f, 0f, -1.2f)), 0f); yield return Kept(1.5);
            int s0 = LogSplit.I.Strikes; yield return CoalLook(SplitAt(trunk, 0.1f)); yield return Kept(0.6);
            string word = LogSplit.I.Word; yield return SplitStill("trunk_too_long");
            yield return GateInput.Click(); yield return Kept(1.6);
            Say(word == "cut it shorter first, then split the pieces" && LogSplit.I.Strikes == s0, $"2. a 2.4 m trunk, its end: the sign says \"{word}\"; a strike there is no split strike; the axe says \"{Wood.LastSay}\"");
            // 3. a thin length, a stick of an old size, the start pack: one stick
            var thick = LayLog("stick", 3f, 0.9f, Ground(at + new Vector3(4f, 0f, 9f)), ax); int n0 = bag.Inv.CountOf("stick");
            bool got = bag.Store(thick); var last = bag.Inv.Slots.Where(x => x.Id == "stick" && !x.Empty).SelectMany(x => x.Things).OfType<WoodPiece>().ToArray();
            Say(got && bag.Inv.CountOf("stick") == n0 + 1 && last.Length > 0 && last.All(x => !OneStick.IsOdd(x)), $"3. an old 3 cm x 0.9 m stick picked up is the standard one; {last.Length} sticks in the pack, {last.Count(OneStick.IsOdd)} of another size");
            Say(Wood.W.Pieces.Where(x => x.Kind == "stick" && !x.AnyHot && OneStick.Whole(x)).All(x => !OneStick.IsOdd(x)), $"3. {Wood.W.Pieces.Count(x => x.Kind == "stick")} sticks lie in the world here, {Wood.W.Pieces.Count(OneStick.IsOdd)} of another size");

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
            yield return OldSave(bag, at, ax);
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
