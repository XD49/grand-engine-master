using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SHEET-LOAD-1 (Lead 12-25): the balance sheet's file in the game. -cw41 -cw19 -cwSeed N, then one of:
    //   (nothing)      today's file: every home, the check rows, the faults, then a real raid: hits to kill
    //   -sheetOff      the game without the file: every home, and the same hits
    //   -sheetFile F   another file (its numbers are what every home must read)
    //   -sheetLast F   the last good file's place (a test's own); -cwSheetLast: the file given is bad, the last good one must be in use
    //   -cwSheetDie    the rifle lies in the hull and he takes it; after the raid he dies, the scene is loaded again (CrashWatchRestart), and all of it is done once more
    //   -cwSheetBad    the file given is bad or missing and there is no last good one: the game's own numbers are in use
    //   -cwSheetTag X  a name for the facts; -cwSheetHomes: the homes only, no raid
    public static partial class CwProbe
    {
        // where a bot stuck: the solid things within 0.7 m of him (not himself, not the ground), and how far the nearest boulder is
        static string Touching41(Vector3 me)
        {
            var l = new List<string>(); foreach (var c in Physics.OverlapCapsule(me + Vector3.up * 0.5f, me + Vector3.up * 1.5f, 0.7f, ~0, QueryTriggerInteraction.Ignore)) if (!c.transform.IsChildOf(T.Player.transform) && !c.name.Contains("ground") && l.Count < 8) l.Add($"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name} at ({c.bounds.center.x:0.0}, {c.bounds.center.z:0.0}), top {c.bounds.max.y - me.y:0.0} m over his feet");
            float bd = 1e9f; foreach (var c in Physics.OverlapSphere(me, 30f, ~0, QueryTriggerInteraction.Ignore)) if (c.name.ToLowerInvariant().Contains("boulder") || (c.transform.parent && c.transform.parent.name.ToLowerInvariant().Contains("boulder"))) bd = Mathf.Min(bd, Vector3.Distance(c.bounds.ClosestPoint(me), me));
            return $"within 0.7 m: [{string.Join(" | ", l)}]; nearest boulder {(bd > 1e8f ? "none in 30 m" : bd.ToString("0.0") + " m")}";
        }
        static bool Cw41 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw41") >= 0;
        static string DumpTo41 { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-sheetDump"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; } }
        static string Tag41 { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwSheetTag"); return i >= 0 && i + 1 < a.Length ? "_" + a[i + 1] : ""; } }

        static bool Die41 => Cw41 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetDie") >= 0; static bool again41;
        static IEnumerator Run41()
        {
            fails22 = 0; again41 = false; var first = new List<string>(); yield return Once41(first); if (!Die41) yield break;
            // FORCED: killed by the gate, with the raid still on; the restart must come by itself
            { int n0 = CrashWatchRestart.Count; int alive = CrashWatchPatrol.I.Swarm.Alive; Object.FindAnyObjectByType<ColdBody>().Kill("FORCED: killed by the gate"); double t = EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && EditorApplication.timeSinceStartup - t < 180.0) yield return null;
              Check22(CrashWatchRestart.Count == n0 + 1, $"he died with {alive} machines alive and the scene was loaded again ({CrashWatchRestart.Count - n0} restart, {CrashWatchRestart.LastWhy})"); if (CrashWatchRestart.Count == n0) { Say($"RESULT cw41 seed {seed}{Tag41}: {fails22} FAILED"); Done(1); yield break; } }
            yield return Settle36(); again41 = true; Say("=== the same again IN THE RESTARTED WORLD ==="); var second = new List<string>(); yield return Once41(second);
            int diff = 0; for (int i = 0; i < Mathf.Max(first.Count, second.Count); i++) { string a = i < first.Count ? first[i] : "none", b = i < second.Count ? second[i] : "none"; if (a != b) { diff++; Say($"  FIRST {a} / RESTARTED {b}"); } }
            Check22(diff == 0 && first.Count > 0, $"every home and every result reads as in the first world ({second.Count} lines, {diff} differ)");
            Say($"RESULT cw41 seed {T.Seed}{Tag41}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
        static IEnumerator Once41(List<string> read)
        {
            CrashWatchSheet.FlameMs = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFlamePlay") >= 0 ? 1f : -1f; // the flame check as it runs in play
            yield return Up6(); var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; if (r == null || pat == null) { Say("no crash world"); Done(2); yield break; }
            var sh = CrashWatchSheet.I; bool offS = CrashWatchSheet.SwitchedOff; var cb = Object.FindAnyObjectByType<ColdBody>(); pre = $"sheet{Tag41}{(again41 ? "_again" : "")}_seed{seed}_"; CrashWatchPatrol.ProbeHold = true;
            Say($"=== SHEET-LOAD-1, seed {T.Seed}: {(offS ? "WITHOUT the file" : sh ? sh.From : "no loader")} ==="); Say($"  the clock as the gate begins: {O.Clock.Face} (the crash starts at {r.S.startHour:0.##})");
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            yield return Until(() => pat.Armed && CrashWatchSleepers.Made.Count > 0, 90f); pat.EnsureSwarm(); RaidClock.Ensure();
            if (Die41)
            {
                Check22(!pat.HasRifle && pat.RifleLies && pat.PackMags == 0, $"the rifle lies in the hull and his pack has no magazine ({pat.PackMags})"); yield return Until(() => sh && sh.ReadDone, 30f);
                T.Player.Teleport(pat.RifleAt + Vector3.up * 0.3f, T.Player.Yaw); yield return Until(() => pat.RifleInReach(), 5f); bool took = pat.TakeRifle(); Check22(took && pat.HasRifle, $"FORCED (moved there by the gate): he takes the rifle; {pat.Gun.InMag} rounds in it, {pat.PackMags} magazines in the pack"); yield return Until(() => false, 1f);
            }
            // a charger, far from him, so its numbers can be read and its open spot shot (Blast stuns it: the spot is open)
            var pt = O.Valley.Player.transform; var at = pt.position + pt.forward * 60f; at.y = r.GroundY(at.x, at.z); var br = SwarmBreaker.Make(at, Vector3.forward); br.enabled = true; yield return Until(() => false, 1.5f);
            if (DumpTo41 != null) { int n = SheetDump.Write(DumpTo41); Say($"SHEET DUMP written: {n} lines to {DumpTo41}"); Done(0); yield break; } // SHEET-READER-1: rows and switches, before/after compare
            var snap = CrashWatchSheet.Snapshot(); Say($"--- the homes: {CrashWatchSheet.NameCount} numbers in {CrashWatchSheet.HomeCount} homes ---"); foreach (var k in snap) { Say($"HOME {k.Key} = {k.Value}"); read.Add(k.Key + " = " + k.Value); }
            if (!offS)
            {
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetBad") >= 0) Check22(sh && sh.FileFaults.Count > 0 && !sh.LastGood, $"the bad or missing file is refused, there is no last good one, the game keeps its own numbers: {(sh ? string.Join("; ", sh.FileFaults) + "; last good: " + sh.NoLast : "no loader")}"); else if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetLast") >= 0) Check22(sh && sh.FileFaults.Count > 0 && sh.LastGood, $"the bad file is refused and the last good one is in use: {(sh ? string.Join("; ", sh.FileFaults) : "no loader")}"); else Check22(sh && sh.FileFaults.Count == 0, "the file is taken" + (sh && sh.FileFaults.Count > 0 ? ": " + string.Join("; ", sh.FileFaults) + (sh.LastGood ? " (the last good one is in use)" : $" (no last good one: {sh.NoLast})") : "")); if (!sh || sh.Data.Refused) { GE.Survival.Core.OldHud.ShowTests = false; yield return Until(() => false, 1f); Loud41(sh); ScreenCapture.CaptureScreenshot(outDir + pre + "play.png"); yield return Until(() => false, 1f); Say($"RESULT cw41: {fails22} FAILED"); Done(1); yield break; }
                { float c0 = Time.realtimeSinceStartup; yield return Until(() => sh.ChecksDone, CrashWatchSheet.FlameMs > 0f ? 900f : 120f); Say($"  the check rows are done {Time.realtimeSinceStartup - c0:0} s after the homes were read; the flame check's share of a frame: {(CrashWatchSheet.FlameMs > 0f ? CrashWatchSheet.FlameMs + " ms, as in play" : "400 steps, as in every gate")}"); }
                Say($"  {sh.Data.Numbers.Count} numbers in the file, {sh.Written} written over another value, {sh.ReadAs.Count} read back, waiting: {string.Join(", ", sh.Waiting())}");
                foreach (var k in sh.Off) Say($"  NOT THE FILE'S {k.Key}: {k.Value}");
                Check22(sh.Off.Count == 0 && sh.ReadAs.Count == sh.Data.Numbers.Count, $"every number reads as the file says where the game uses it ({sh.ReadAs.Count - sh.Off.Count} of {sh.Data.Numbers.Count})");
                foreach (var k in sh.Results) Say($"{k.Key},{k.Value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}{(sh.Wrong.ContainsKey(k.Key) ? "   NOT AS THE SHEET: " + sh.Wrong[k.Key] : "")}"); foreach (var k in sh.Results) read.Add($"{k.Key} = {k.Value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}"); Say("  the log flame: " + sh.LogLine);
                Say($"  {sh.Results.Count} of 21 results worked out, {sh.Wrong.Count} not as the sheet says (a difference is a fact for Systems, not a fault of the loader)"); Check22(sh.ChecksDone && sh.Results.Count == 21, "all 21 results are worked out");
                if (Tag41.Length == 0) Faults41(File.ReadAllText(sh.From));
            }
            // -cwSheetBite: the time between one machine's bites, on patrol and in the raid (LOADER-FORMAT's test by hand); the others are shot down, he stands by it, kept alive
            bool bite34 = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetBite") >= 0;
            IEnumerator Bites34(SwarmRig rg, int k, string where)
            {
                var L = pat.Life; float want = sh && !offS ? sh.Data.Numbers["swarm.bite_every_s"].Value : L.settings.biteEveryS; var f = T.Player.transform.position - rg.Pos[k]; f.y = 0f; f = f.sqrMagnitude > 0.01f ? f.normalized : Vector3.forward; var by = rg.Pos[k] + f * 5f; by.y = r.GroundY(by.x, by.z); T.Player.Teleport(by + Vector3.up * 0.3f, T.Player.Yaw);
                int seen = L.Bites; var at = new List<float>(); float until = Time.time + 90f; while (Time.time < until && at.Count < 4 && rg.IsAlive(k)) { Keep(); for (int i = 0; i < rg.Count; i++) if (i != k && rg.IsAlive(i)) rg.HitAgent(i, 1e6f, rg.Pos[i], false); if (L.Bites != seen) { seen = L.Bites; at.Add(Time.time); } yield return null; }
                float least = 1e9f; string gaps = ""; for (int i = 1; i < at.Count; i++) { least = Mathf.Min(least, at[i] - at[i - 1]); gaps += $"{at[i] - at[i - 1]:0.00} "; }
                Check22(at.Count >= 3 && least >= want - 0.02f, $"{where}: {at.Count} bites by one machine, {gaps.Trim()} s apart (the file's {want:0.##} s is the least)");
            }
            var gun = pat.Gun; float dmg = gun ? gun.rifleDamage : 10f;
            { br.Blast(Vector3.zero, 30f); yield return Until(() => false, 0.3f); int n = 0; while (br && br.Now != SwarmBreaker.State.Dead && n < 500) { br.Hit(dmg, br.transform.position, true); n++; } Say($"  LIVE a charger with its spot open: {n} rounds of {dmg:0.#}"); }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetHomes") < 0)
            {
                // one machine on patrol first (the patrol's own numbers are on the swarm), then the same in a raid
                {
                    var rg = pat.Swarm; int had = rg.Count, made = pat.SpawnPatrol(1, 0), q = -1; for (int i = 0; i < rg.Count; i++) if (rg.IsAlive(i) && !rg.FromRaid[i]) q = i; Check22(made == 1 && q >= 0 && !pat.Aside, $"one machine on patrol stands ({made} made, {had} before)");
                    if (q >= 0)
                    {
                        if (bite34) yield return Bites34(rg, q, "on patrol");
                        var p = rg.Pos[q]; float hp0 = rg.Hp[q], every = pat.Life.settings.biteEveryS; int n = 0; while (rg.IsAlive(q) && n < 500) { rg.HitAgent(q, dmg, p + Vector3.up * 0.4f, false); n++; }
                        Say($"  LIVE a machine on patrol: {hp0:0.#} health, a bite every {every:0.##} s, dead after {n} body hits of {dmg:0.#}");
                        if (sh) Check22(sh.Results.TryGetValue("check.hits_small", out float want) && want == n, $"on patrol it takes the hits the check row worked out ({n})");
                    }
                }
                // a real raid at the first sleeper: its fire counts as lit and hot, the gaze finds him, the clock sends the waves
                var sl = CrashWatchSleepers.Made[0]; var stand = sl.FireSpot + sl.transform.forward * 3.5f; stand.y = r.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.5f, T.Player.Yaw); yield return Until(() => false, 3f);
                sl.GateFaceC = 80f; sl.GateLit = 1; var rig = pat.Swarm; int k = -1;
                yield return Until(() => { for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i) && rig.FromRaid[i]) { k = i; return true; } return false; }, 120f);
                Check22(k >= 0 && pat.Aside, "the raid runs and its first machine stands");
                if (k >= 0)
                {
                    yield return Until(() => false, 1.5f); if (sh) Check22(sh.AgainN > 0 && !sh.Off.ContainsKey("swarm.bite") && !sh.Off.ContainsKey("swarm.bite_every_s"), $"the raid's bite read back again with the raid on: {pat.Life.settings.biteHurt:0.##} health, every {pat.Life.settings.biteEveryS:0.##} s");
                    if (!rig.IsAlive(k)) for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i) && rig.FromRaid[i]) k = i;
                    if (bite34) yield return Bites34(rig, k, "in the raid");
                    var p = rig.Pos[k]; float hp0 = rig.Hp[k]; int n = 0; while (rig.IsAlive(k) && n < 500) { rig.HitAgent(k, dmg, p + Vector3.up * 0.4f, false); n++; }
                    Say($"  LIVE the first machine of the raid: {hp0:0.#} health, a bite every {pat.Life.settings.biteEveryS:0.##} s, dead after {n} body hits of {dmg:0.#}");
                    if (sh) Check22(sh.Results.TryGetValue("check.hits_small", out float want) && want == n, $"in the raid it takes the hits the check row worked out ({n})");
                }
            }
            if (sh) { GE.Survival.Core.OldHud.ShowTests = false; yield return Until(() => false, 1f); Loud41(sh); ScreenCapture.CaptureScreenshot(outDir + pre + "play.png"); /* what he sees with F12 closed */ yield return Until(() => false, 1f); GE.Survival.Core.OldHud.ShowTests = true; yield return Until(() => false, 1f); Say($"the test switch (F12) opens the panel: {sh.Open}"); ScreenCapture.CaptureScreenshot(outDir + pre + "panel.png"); yield return Until(() => false, 1f); Say("PANEL\n" + sh.Text()); }
            if (Die41) yield break;
            Say($"RESULT cw41 seed {T.Seed}{Tag41}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
        // with F12 closed: the red band is on when the file was refused, and only then. Judged by its state and words, which -batchmode has too; the draw count is a line of its own, skipped by name in batch (nothing is drawn there)
        // -cwSheetBandOff    switches the band off first: with a refused file the gate must then FAIL
        static void Loud41(CrashWatchSheet sh)
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSheetBandOff") >= 0) sh.enabled = false;
            bool want = sh.FileFaults.Count > 0, on = sh.WarningOn; string words = sh.Warning.Replace("\n", " / "), name = System.IO.Path.GetFileName(sh.From);
            bool right = want ? on && words.Contains(name) && words.Contains(sh.LastGood ? "last good file, of " + sh.Data.Date : "no last good file") : !on && words.Length == 0;
            Check22(right, $"F12 is closed: the red band is {(on ? "on" : "off")}, its words: \"{words}\"; the file was {(want ? "refused" : "taken")}");
            if (Application.isBatchMode) Say("  SKIPPED in batch: BAND DRAW COUNT (nothing is drawn under -batchmode; only a windowed run proves the band on the screen)");
            else Check22(want == (sh.WarningDrawn > 0), $"BAND DRAW COUNT: drawn {sh.WarningDrawn} times, the file was {(want ? "refused" : "taken")}");
        }
        // every fault of the format page, on the text of a good file (judged only: the running game's numbers do not move)
        static void Faults41(string good)
        {
            void Bad(string what, string text, bool refused, string names) { var s = CrashWatchSheet.Parse(text); string why = string.Join("; ", refused ? s.Faults : s.Unknown); Check22(s.Refused == refused && why.Contains(names), $"{what}: {(s.Refused ? "refused" : "taken")}, says \"{why}\""); }
            const string row = "swarm.health,20,health,1,500"; Check22(good.Contains(row), "the test row is in the file");
            { var s = CrashWatchSheet.Parse(good); Check22(!s.Refused && s.Numbers.Count == 101 && s.Checks.Count == 21 && s.Unknown.Count == 0, $"the good file: {s.Numbers.Count} numbers, {s.Checks.Count} results, date {s.Date}"); }
            Bad("MISSING", good.Replace(row, "swarm.health,MISSING,health,1,500"), true, "swarm.health is MISSING"); Bad("WRONG", good.Replace(row, "swarm.health,WRONG,health,1,500"), true, "swarm.health is WRONG");
            Bad("a word", good.Replace(row, "swarm.health,many,health,1,500"), true, "swarm.health is many"); Bad("a decimal comma", good.Replace(row, "swarm.health,20,5,health,1,500"), true, "6 cells");
            Bad("too high", good.Replace(row, "swarm.health,501,health,1,500"), true, "swarm.health 501 is outside 1 to 500"); Bad("too low", good.Replace(row, "swarm.health,0,health,1,500"), true, "swarm.health 0 is outside");
            Bad("twice", good + "\n" + row + "\n", true, "swarm.health is there twice"); Bad("gone", good.Replace(row + "\r\n", "").Replace(row + "\n", ""), true, "swarm.health is gone");
            Bad("a name the game does not know", good + "\nswarm.wings,2,wings,0,4\n", false, "swarm.wings"); Bad("an empty file", "", true, "first line");
        }
    }
}
