// Check "bot": the bot plays today's game (tutorial off) for MINUTES game-minutes at SPEED x time scale.
// Prints the build, raid, burn and summary lines. Output: reports/playtest/<date>_bot<MINUTES>.txt + .jsonl
// Edit MINUTES / SPEED below, or let run.sh do it (./tools/bot/run.sh bot 20).
const float MINUTES = 20f, SPEED = 8f;
const string TAG = ""; // run.sh: the knob=value args, for the file name
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
// KNOBS
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string outBase = root + "/reports/playtest/" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture) + "_bot" + MINUTES + TAG;
System.IO.Directory.CreateDirectory(root + "/reports/playtest");
string tele = GrandEngine.Telemetry.PathNow;
long teleFrom = System.IO.File.Exists(tele) ? new System.IO.FileInfo(tele).Length : 0;

var b = GrandEngine.BotPlayer.Run(SPEED, MINUTES);
await Wait.Until(() => b == null || b.Finished, (int)(MINUTES * 60f / SPEED * 1000f * 3f) + 120000);
string full = GrandEngine.BotPlayer.Log.ToString();
var keep = new System.Collections.Generic.List<string>();
foreach (var l in full.Split('\n'))
    if (l.Contains("BUILT") || l.Contains("FINISH") || l.Contains("PACE") || l.Contains("RAID") || l.Contains("FIGHT") || l.Contains("DIRECTOR")
        || l.Contains("SURGES") || l.Contains("flamed") || l.Contains("blocked") || l.Contains("no room") || l.Contains("TEST WALLS")) keep.Add(l);
string head = $"layout {GrandEngine.Layout.Name}  knobs: mine_time_s {GrandEngine.Knobs.Get("mine_time_s", -1)} burn_eat_s {GrandEngine.Knobs.Get("burn_eat_s", -1)} cool_grace_s {GrandEngine.Knobs.Get("cool_grace_s", -1)} first_raid_by_min {GrandEngine.Knobs.Get("first_raid_by_min", -1)} ignite_min_load {GrandEngine.Knobs.Get("ignite_min_load", -1)} world_seed {GrandEngine.Knobs.Get("world_seed", -1)} bot_wall_mode {GrandEngine.Knobs.Get("bot_wall_mode", 0)} bot_hold_side {GrandEngine.Knobs.Get("bot_hold_side", 1)} raid_fronts {GrandEngine.Knobs.Get("raid_fronts", 1)}\n";
System.IO.File.WriteAllText(outBase + ".txt", head + full);
if (System.IO.File.Exists(tele))
{
    using (var fs = new System.IO.FileStream(tele, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
    using (var o = System.IO.File.Create(outBase + ".jsonl")) { fs.Seek(teleFrom, System.IO.SeekOrigin.Begin); fs.CopyTo(o); }
}
return head + string.Join("\n", keep) + "\nwrote " + outBase + ".txt/.jsonl";
