// Check "fight" (Office brief 9, third person part 1): a fight-mode smoke test after the ViewMode split.
// A. the fight key: Fight.On and the camera's ViewMode go to Third together, the camera blends over, the Builder is off.
// B. a raid: StartRaid, gleaners come, the Driver shoots them (Fight.BotFire, the bot's own fire path, same mag rules).
// C. the fight key again: back to Build (iso), the blend goes back to 0.
// D. ignite while in fight mode: Fight.ToEngine takes you out (ViewMode back to Build).
// Nothing is saved: Play mode ends after the check.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
string R = "";
string State() => $"Fight.On {GrandEngine.Fight.On}, ViewMode {GrandEngine.IsoCamera.Mode}, Blend {GrandEngine.Fight.Blend:0.00}, builder on {(GrandEngine.Builder.I ? GrandEngine.Builder.I.on.ToString() : "none")}";
int bad = 0;
void Want(bool ok, string what) { if (!ok) { bad++; R += $"  FAIL: {what}\n"; } }

R += $"start: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build, "the game starts in Build (iso), not fighting");

// ---- A. into fight mode ----
GrandEngine.In.FakeTap(GrandEngine.K.Fight);
await System.Threading.Tasks.Task.Delay(800);
R += $"A after the fight key: {State()}\n";
Want(GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Third, "fight key: On and Third together");
Want(GrandEngine.Fight.Blend > 0.99f, "the camera blended to third person");

// ---- B. a raid, and shooting ----
UnityEngine.Time.timeScale = 2f;
GrandEngine.Fight.StartRaid(6, 0);
await Wait.Until(() => GrandEngine.Gleaner.All.Count > 0, 30000);
int shots = 0, hits = 0, ammo0 = GrandEngine.Fight.Ammo; float t0 = UnityEngine.Time.realtimeSinceStartup;
while (UnityEngine.Time.realtimeSinceStartup - t0 < 40f && shots < 40)
{
    var en = GrandEngine.Engineer.I; GrandEngine.Gleaner g = null; float best = 1e9f;
    foreach (var x in GrandEngine.Gleaner.All) if (x) { float d = (x.transform.position - en.transform.position).sqrMagnitude; if (d < best) { best = d; g = x; } }
    if (g && best < 30f * 30f)
    {
        var from = en.transform.position + UnityEngine.Vector3.up * 1.3f;
        var dir = (g.transform.position + UnityEngine.Vector3.up * 0.6f - from).normalized;
        GrandEngine.Fight.Yaw = UnityEngine.Mathf.Atan2(dir.x, dir.z) * UnityEngine.Mathf.Rad2Deg;
        int r = GrandEngine.Fight.BotFire(dir);
        if (r >= 0) { shots++; hits += r; }
    }
    await System.Threading.Tasks.Task.Delay(50);
}
R += $"B raid live {GrandEngine.Fight.RaidLive}, gleaners {GrandEngine.Gleaner.All.Count}, shots {shots}, hits {hits}, ammo {ammo0} -> {GrandEngine.Fight.Ammo} (reload {GrandEngine.Fight.ReloadT:0.0} s); {State()}\n";
Want(shots > 0, "the Driver fired during the raid");
Want(GrandEngine.Fight.On && GrandEngine.IsoCamera.Third, "still in fight mode during the raid");
UnityEngine.Time.timeScale = 1f;

// ---- C. out of fight mode ----
GrandEngine.In.FakeTap(GrandEngine.K.Fight);
await System.Threading.Tasks.Task.Delay(800);
R += $"C after the fight key again: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build, "fight key: back to Build, not fighting");
Want(GrandEngine.Fight.Blend < 0.01f, "the camera blended back to iso");

// ---- D. ToEngine (ignite from fight mode) ----
GrandEngine.In.FakeTap(GrandEngine.K.Fight);
await System.Threading.Tasks.Task.Delay(300);
GrandEngine.Fight.ToEngine();
await System.Threading.Tasks.Task.Delay(300);
R += $"D fight key, then ToEngine: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build, "ToEngine: back to Build");

return $"FIGHT {(bad == 0 ? "PASS" : "FAIL x" + bad)}\n" + R;
