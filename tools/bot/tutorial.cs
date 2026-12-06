// Check "tutorial": walks the tutorial's 12 steps by feeding it the events the game would log,
// then prints each step line, the unlocks and the live first-10 values. Takes two screenshots.
// Run in Play mode (see README.md). Output: reports/playtest/<date>_tutorial.txt + .jsonl (+ 2 .png)
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
await Task.Delay(1500);
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture);
string outBase = root + "/reports/playtest/" + stamp + "_tutorial";
System.IO.Directory.CreateDirectory(root + "/reports/playtest");
string tele = GrandEngine.Telemetry.PathNow;
long teleFrom = System.IO.File.Exists(tele) ? new System.IO.FileInfo(tele).Length : 0;

var sb = new System.Text.StringBuilder();
bool B(GrandEngine.BKind k) => GrandEngine.Tech.Unlocked[(int)k];
sb.Append($"active={GrandEngine.Tutorial.Active} line='{GrandEngine.Tutorial.Line}' pile={(GrandEngine.Tutorial.Pile ? GrandEngine.Tutorial.Pile.ore.Count : -1)} belts={GrandEngine.GameState.Stock[0]} canMine={GrandEngine.Tutorial.CanMine} unlocked belt/ins/drill/wall/lab/chest={B(GrandEngine.BKind.Belt)}/{B(GrandEngine.BKind.Inserter)}/{B(GrandEngine.BKind.Drill)}/{B(GrandEngine.BKind.Wall)}/{B(GrandEngine.BKind.Lab)}/{B(GrandEngine.BKind.Chest)}\n");
var en = GrandEngine.Engineer.I; var cc = en.GetComponent<UnityEngine.CharacterController>();
cc.enabled = false; en.transform.position = GrandEngine.Tutorial.Pile.transform.position + new UnityEngine.Vector3(-1.2f, 0, -1.2f); cc.enabled = true;
await Task.Delay(600);
UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_step1.png");
await Task.Delay(400);
void E(string ev, string arg, int n) { for (int i = 0; i < n; i++) GrandEngine.Tutorial.Ev(ev, arg); }
string S() => $"[{GrandEngine.Tutorial.Line}]";
E("pickup", null, 29); sb.Append("29 pickups " + S() + "\n");
E("pickup", null, 1); sb.Append("30 pickups " + S() + " belt unlocked? " + B(GrandEngine.BKind.Belt) + "\n");
E("hand_in", "Coal", 30); sb.Append("30 hand_in -> belt " + B(GrandEngine.BKind.Belt) + " belts=" + GrandEngine.GameState.Stock[0] + "\n");
E("ignite", null, 1); sb.Append("ignite " + S() + "\n");
E("shift", "SHORT SHIFT", 2); await Task.Delay(100); sb.Append("2 short " + S() + "\n");
E("shift", "CLEAN SHIFT", 1); sb.Append("3 shifts " + S() + "\n");
E("ship", null, 1); sb.Append("ship -> canMine " + GrandEngine.Tutorial.CanMine + " " + S() + "\n");
E("bars_taken", null, 1); sb.Append("bars " + S() + "\n");
E("mined", "Coal", 15); sb.Append("mined 15 " + S() + " drill " + B(GrandEngine.BKind.Drill) + "\n");
E("mined", "Coal", 5); sb.Append("mined 20 -> drill " + B(GrandEngine.BKind.Drill) + "\n");
E("mined", "Iron", 9); sb.Append("mined 9 iron (step 6b) " + S() + "\n"); // audit A7: step 6b, mine 10 iron ore
E("mined", "Iron", 1); sb.Append("mined 10 iron -> step 7 " + S() + "\n");
E("ship", null, 1); sb.Append("ship2 " + S() + "\n");
E("place", "Drill", 1); sb.Append("drill " + S() + "\n");
E("belt_in", "Coal", 1); sb.Append("belt_in " + S() + "\n");
E("place", "Belt", 20); sb.Append("20 belts -> inserter " + B(GrandEngine.BKind.Inserter) + "\n");
E("ins_in", "Iron", 1); sb.Append("ins_in " + S() + "\n");
E("combo", null, 1); sb.Append("combo -> lab " + B(GrandEngine.BKind.Lab) + " " + S() + "\n");
E("research_start", null, 1); sb.Append("research " + S() + " done=" + GrandEngine.Tutorial.LineDone + "\n");
E("gleaner_kill", null, 10); sb.Append("10 kills -> wall " + B(GrandEngine.BKind.Wall) + "\n");
E("meltdown", null, 1); await Task.Delay(300); sb.Append("hint now: '" + GrandEngine.Tutorial.HintNow + "'\n");
UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_hint.png");
await Task.Delay(400);
var eng = GrandEngine.EngineCore.I;
sb.Append($"tier0={GrandEngine.Pacing.Tier0} loadNeed='{eng.LoadNeed}' canIgnite={eng.CanIgnite} mine={GrandEngine.GameState.MineTime} eat={GrandEngine.Tune.BurnEat} hot_margin={GrandEngine.EngineCore.HotMargin}\n");
// PASS: every step line advances, done=True after research, all unlocks True, no exception in the console
sb.Append("PASS if: steps advance 1..12 in order, done=True, belt/drill/inserter/lab/wall all True\n");
System.IO.File.WriteAllText(outBase + ".txt", sb.ToString());
if (System.IO.File.Exists(tele))
{
    using (var fs = new System.IO.FileStream(tele, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
    using (var o = System.IO.File.Create(outBase + ".jsonl")) { fs.Seek(teleFrom, System.IO.SeekOrigin.Begin); fs.CopyTo(o); }
}
return sb.ToString() + "\nwrote " + outBase + ".txt/.jsonl";
