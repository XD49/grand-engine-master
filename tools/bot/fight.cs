// Check "fight" (Office brief 9 part 1, updated for brief 12 part 2): a fight-mode smoke test.
// Part 2 rules: Third is the default, B toggles Build <-> Third, the fight key is only the gun.
// A. the fight key in Third: the gun is out, the view stays Third.
// B. a raid: StartRaid, gleaners come, the Driver shoots them (Fight.BotFire, the bot's own fire path, same mag rules).
// C. the fight key again: holstered, still Third.
// E. B: Build (iso), blend 0. The fight key in Build: gun out AND Third. B with the gun out: Build, holstered.
// D. ignite with the gun out: Fight.ToEngine holsters, the view stays.
// Nothing is saved: Play mode ends after the check.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
string R = "";
string State() => $"Fight.On {GrandEngine.Fight.On}, ViewMode {GrandEngine.IsoCamera.Mode}, Blend {GrandEngine.Fight.Blend:0.00}, builder on {(GrandEngine.Builder.I ? GrandEngine.Builder.I.on.ToString() : "none")}";
int bad = 0;
void Want(bool ok, string what) { if (!ok) { bad++; R += $"  FAIL: {what}\n"; } }

R += $"start: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Third, "the game starts in Third, gun away");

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
int shots = 0, hits = 0, hits0 = GrandEngine.Fight.BotHits, ammo0 = GrandEngine.Fight.Ammo; /* M0-3: a shot is a command; the host counts its hits in Fight.BotHits */ float t0 = UnityEngine.Time.realtimeSinceStartup;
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
        if (r >= 0) shots++; hits = GrandEngine.Fight.BotHits - hits0;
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
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Third, "fight key: holstered, still Third");
Want(GrandEngine.Fight.Blend > 0.99f, "the camera stays in third person");

// ---- E. B, and the fight key from Build ----
GrandEngine.In.FakeTap(GrandEngine.K.Build);
await System.Threading.Tasks.Task.Delay(800);
R += $"E1 after B: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build, "B: Build view");
Want(GrandEngine.Fight.Blend < 0.01f, "the camera blended to iso");
GrandEngine.In.FakeTap(GrandEngine.K.Fight);
await System.Threading.Tasks.Task.Delay(800);
R += $"E2 fight key in Build: {State()}\n";
Want(GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Third, "drawing in Build goes to Third");
GrandEngine.In.FakeTap(GrandEngine.K.Build);
await System.Threading.Tasks.Task.Delay(800);
R += $"E3 B with the gun out: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build, "B holsters and goes to Build");
GrandEngine.In.FakeTap(GrandEngine.K.Build);
await System.Threading.Tasks.Task.Delay(800);
Want(GrandEngine.IsoCamera.Third && GrandEngine.Fight.Blend > 0.99f, "B again: back to Third");

// ---- D. ToEngine (ignite from fight mode) ----
GrandEngine.In.FakeTap(GrandEngine.K.Fight);
await System.Threading.Tasks.Task.Delay(300);
GrandEngine.Fight.ToEngine();
await System.Threading.Tasks.Task.Delay(300);
R += $"D fight key, then ToEngine: {State()}\n";
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Third, "ToEngine: holstered, the view stays Third");

return $"FIGHT {(bad == 0 ? "PASS" : "FAIL x" + bad)}\n" + R;
