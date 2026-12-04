// Check "rigs" (Office brief 12 item 4): Art's Siphon and Glowplug rigs on the raider views. Spawns one of each in front of
// the Driver (their brains paused, so they hold still), then plays and pictures each take: stand, run, attack (at the tell
// frame), hit, death (on the corpse). Run in Play mode. Output: reports/playtest/<date>_rigs_*.png + .txt. Nothing is saved.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture);
string outBase = root + "/reports/playtest/" + stamp + "_rigs";
System.IO.Directory.CreateDirectory(root + "/reports/playtest");
var sb = new System.Text.StringBuilder();
GrandEngine.Tutorial.Off();
await System.Threading.Tasks.Task.Delay(3000);
var en = GrandEngine.Engineer.I; var cc = en.GetComponent<UnityEngine.CharacterController>();
var enR = en.GetComponentsInChildren<UnityEngine.Renderer>(); foreach (var r in enR) r.enabled = false;
en.enabled = false;
GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Third;
float yaw = 0f; GrandEngine.Fight.Yaw = yaw; GrandEngine.Fight.Pitch = 8f;
// an open 10 x 14 patch away from the engine: the Driver stands at its south end, the raiders 5 m north
UnityEngine.Vector2Int O = new UnityEngine.Vector2Int(int.MinValue, 0); float best = float.MaxValue;
for (int x = -40; x <= 40; x++) for (int y = -40; y <= 40; y++)
{
    float d = x * x + y * y; if (d >= best || d < 400) continue;
    bool free = true;
    for (int i = -5; i < 5 && free; i++) for (int j = -3; j < 11 && free; j++) if (!GrandEngine.Grid.Free(new UnityEngine.Vector2Int(x + i, y + j))) free = false;
    if (free) { O = new UnityEngine.Vector2Int(x, y); best = d; }
}
if (O.x == int.MinValue) return "RIGS FAIL: no open patch";
var ep = GrandEngine.Grid.ToWorld(O); cc.enabled = false; en.transform.position = ep; cc.enabled = true;
var fwd = UnityEngine.Vector3.forward; var right = UnityEngine.Vector3.right;
var sip = GrandEngine.Gleaner.Make(ep + fwd * 5f - right * 1.4f, 0, false, false, false);
var glo = GrandEngine.Gleaner.Make(ep + fwd * 5.5f + right * 1.6f, 0, false, false, true);
int ok = 0;
foreach (var g in new[] { sip, glo })
{
    g.enabled = false; // the brain waits: the check drives the rig
    g.transform.Find("Body").rotation = UnityEngine.Quaternion.Euler(0, 210, 0); // three-quarter, facing the camera
    var rig = g.GetComponent<GrandEngine.RaiderRig>();
    var a = rig ? g.GetComponentInChildren<UnityEngine.Animation>() : null;
    string clips = ""; if (a) foreach (UnityEngine.AnimationState s in a) clips += " " + s.name + "(" + s.length.ToString("0.00") + "s, " + s.wrapMode + ")";
    int on = 0, off = 0; foreach (var r in g.GetComponentsInChildren<UnityEngine.Renderer>(true)) if (r.enabled && r.gameObject.activeInHierarchy) on++; else off++;
    var head = typeof(GrandEngine.Gleaner).GetField("head", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(g) as UnityEngine.Transform;
    sb.Append($"{g.name}: rig {(rig ? "yes" : "NO")}, takes:{clips}; renderers drawn {on}, hidden {off}; head (tell glow) = {(head ? head.name : "none")}\n");
    if (rig && a && clips.Contains("Run") && clips.Contains("Attack") && clips.Contains("Hit") && clips.Contains("Death")) ok++;
}
async System.Threading.Tasks.Task Shot(string name, int waitMs)
{
    await System.Threading.Tasks.Task.Delay(waitMs);
    UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_" + name + ".png"); await System.Threading.Tasks.Task.Delay(300);
    sb.Append("shot " + name + "\n");
}
await Shot("stand", 1500);
// run: slide them sideways; the rig takes the speed from the ground speed
for (int i = 0; i < 40; i++)
{
    foreach (var g in new[] { sip, glo }) g.transform.position += right * (i < 20 ? 1f : -1f) * 4f * 0.02f;
    if (i == 12) UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_run.png");
    await System.Threading.Tasks.Task.Delay(20);
}
sb.Append("shot run\n");
await System.Threading.Tasks.Task.Delay(500);
sip.GetComponent<GrandEngine.RaiderRig>()?.Attack(0.3f, 9f / 30f); glo.GetComponent<GrandEngine.RaiderRig>()?.Attack(0.5f, 10f / 30f);
await Shot("attack_tell", 280);
await Shot("attack_strike", 350);
await System.Threading.Tasks.Task.Delay(1200);
sip.GetComponent<GrandEngine.RaiderRig>()?.Hit(); glo.GetComponent<GrandEngine.RaiderRig>()?.Hit();
await Shot("hit", 100);
await System.Threading.Tasks.Task.Delay(800);
sip.Kill(false); glo.Kill(false);
await Shot("death_mid", 450);
await Shot("death_end", 700);
int corpses = 0; foreach (var go in UnityEngine.Object.FindObjectsByType<UnityEngine.Animation>()) if (go.name == "Rig") corpses++;
sb.Append($"corpses on the ground after ~1.2 s: {corpses}\n");
foreach (var an in UnityEngine.Object.FindObjectsByType<UnityEngine.Animation>()) if (an.name == "Rig") { var rs = an.GetComponentsInChildren<UnityEngine.Renderer>(); int en2 = 0; var bb = rs.Length > 0 ? rs[0].bounds : default; foreach (var r in rs) { if (r.enabled) en2++; bb.Encapsulate(r.bounds); } sb.Append($"  corpse at {an.transform.position:F2} rot {an.transform.eulerAngles:F0} scale {an.transform.lossyScale:F2}, {en2}/{rs.Length} drawn, bounds {bb.center:F2} {bb.size:F2}, playing {an.isPlaying}\n"); }
await System.Threading.Tasks.Task.Delay(1500);
int left = 0; foreach (var go in UnityEngine.Object.FindObjectsByType<UnityEngine.Animation>()) if (go.name == "Rig") left++;
sb.Append($"corpses left after ~2.7 s (death 1.0 s + fight_raider_corpse_s 0.8): {left}\n");
foreach (var r in enR) r.enabled = true; en.enabled = true;
System.IO.File.WriteAllText(outBase + ".txt", sb.ToString());
return $"RIGS {(ok == 2 && corpses == 2 && left == 0 ? "PASS" : "FAIL")}: {ok} of 2 rigs with all four takes\n" + sb + $"wrote {outBase}_*.png\n";
