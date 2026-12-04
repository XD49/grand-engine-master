// Check "third" (Office brief 12, third person part 2): a short walk / build / fight / ignite pass from eye height,
// with screenshots in reports/playtest/<date>_third_*.png. Nothing is saved: Play mode ends after the check.
// 1 start (Third, gun away)  2 walk  6 gun out  7 holstered  8 at the lever, ignite: the REV view glides in
// 9 shipped: the view glides back to Third  a B: Build (iso)  b a belt placed  c B: back to Third.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture);
string outBase = root + "/reports/playtest/" + stamp + "_third";
GrandEngine.Tutorial.Off();
string R = ""; int bad = 0;
void Want(bool ok, string what) { if (!ok) { bad++; R += $"  FAIL: {what}\n"; } }
string State() => $"view {GrandEngine.IsoCamera.Mode}, gun {GrandEngine.Fight.On}, blend {GrandEngine.Fight.Blend:0.00}, relic {GrandEngine.IsoCamera.I.Relic}, builder on {GrandEngine.Builder.I.on}";
async System.Threading.Tasks.Task Shot(string name) { UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_" + name + ".png"); await System.Threading.Tasks.Task.Delay(300); R += $"{name}: {State()}\n"; }
var en = GrandEngine.Engineer.I;

await Shot("1_start");
Want(GrandEngine.IsoCamera.Third && !GrandEngine.Fight.On, "starts in Third, gun away");
var p0 = en.transform.position;
GrandEngine.In.FakeMove = new UnityEngine.Vector2(0, 1); await System.Threading.Tasks.Task.Delay(1500); GrandEngine.In.FakeMove = null;
await Shot("2_walk");
R += $"  walked {(en.transform.position - p0).magnitude:0.0} m\n";
Want((en.transform.position - p0).magnitude > 1f, "walks in Third");
var pw = en.transform.position;

GrandEngine.In.FakeTap(GrandEngine.K.Fight); await System.Threading.Tasks.Task.Delay(800);
await Shot("6_gun_out");
Want(GrandEngine.Fight.On && GrandEngine.IsoCamera.Third, "gun out in Third");
GrandEngine.In.FakeTap(GrandEngine.K.Fight); await System.Threading.Tasks.Task.Delay(800);
await Shot("7_holstered");
Want(!GrandEngine.Fight.On && GrandEngine.IsoCamera.Third, "holstered, still Third");

// ignite from Third with no gun: the REV view glides in, and back out to Third after the ship
var eng = GrandEngine.EngineCore.I;
var cc = en.GetComponent<UnityEngine.CharacterController>();
cc.enabled = false; en.transform.position = GrandEngine.Layout.LeverSouth; cc.enabled = true;
for (int i = 0; i < 12; i++) eng.AddFuel(GrandEngine.OreType.Coal);
for (int i = 0; i < 12; i++) eng.AddFuel(GrandEngine.OreType.Iron);
await System.Threading.Tasks.Task.Delay(500);
R += $"  at the lever {GrandEngine.Layout.AtLever(en.transform.position)}, canIgnite {eng.CanIgnite} loadNeed '{eng.LoadNeed}'\n";
GrandEngine.In.FakePress(GrandEngine.K.Ignite);
float t = 0; while (!eng.Running && t < 4f) { t += 0.1f; await System.Threading.Tasks.Task.Delay(100); }
GrandEngine.In.FakeRelease(GrandEngine.K.Ignite);
await System.Threading.Tasks.Task.Delay(2500);
await Shot("8_rev_view");
Want(eng.Running && GrandEngine.IsoCamera.I.Relic != GrandEngine.IsoCamera.RelicPhase.Off, "ignite from Third: the REV view");
Want(GrandEngine.IsoCamera.Third, "the view stays Third under the REV view");
await System.Threading.Tasks.Task.Delay(1500);
GrandEngine.In.FakePress(GrandEngine.K.Ignite); // hold to ship
t = 0; while (eng.State == GrandEngine.EngineState.Burning && t < 6f) { t += 0.1f; await System.Threading.Tasks.Task.Delay(100); }
GrandEngine.In.FakeRelease(GrandEngine.K.Ignite);
t = 0; while (GrandEngine.IsoCamera.I.Relic != GrandEngine.IsoCamera.RelicPhase.Off && t < 15f) { t += 0.2f; await System.Threading.Tasks.Task.Delay(200); }
await System.Threading.Tasks.Task.Delay(1000);
await Shot("9_after_ship");
Want(GrandEngine.IsoCamera.I.Relic == GrandEngine.IsoCamera.RelicPhase.Off && GrandEngine.IsoCamera.Third && GrandEngine.Fight.Blend > 0.99f, "after the burn: back to Third");
// building is locked until the engine has been lit once ("Too cold"), so the Build view comes after the burn
cc.enabled = false; en.transform.position = pw; cc.enabled = true; await System.Threading.Tasks.Task.Delay(500);
GrandEngine.In.FakeTap(GrandEngine.K.Build); await System.Threading.Tasks.Task.Delay(800);
await Shot("a_build_view");
Want(GrandEngine.IsoCamera.Mode == GrandEngine.ViewMode.Build && GrandEngine.Fight.Blend < 0.01f, "B: Build (iso)");
int belts0 = GrandEngine.GameState.Stock[(int)GrandEngine.BKind.Belt];
var outDir = new UnityEngine.Vector3(en.transform.position.x, 0, en.transform.position.z).normalized; // away from the engine (not the stair foot)
var tile = GrandEngine.Grid.ToTile(en.transform.position + outDir * 3.5f);
var b = GrandEngine.Builder.I; b.sel = GrandEngine.BKind.Belt; b.dir = 0; b.on = true;
GrandEngine.In.FakeMouseWorld = GrandEngine.Grid.ToWorld(tile); await System.Threading.Tasks.Task.Delay(200);
string why = "no command"; System.Action<GrandEngine.Cmd, GrandEngine.CmdResult> onRes = (c, r) => { if (c.kind == GrandEngine.CmdKind.Place) why = r.Ok ? "ok" : r.why; };
GrandEngine.Cmds.OnResult += onRes;
GrandEngine.In.FakeClick(); await System.Threading.Tasks.Task.Delay(60); GrandEngine.In.FakeLeft = false; await System.Threading.Tasks.Task.Delay(600);
GrandEngine.Cmds.OnResult -= onRes; string bst = b.Status; bool ovUi = GrandEngine.Hud.OverUI(GrandEngine.In.Mouse); float dist = (GrandEngine.Grid.ToWorld(tile) - en.transform.position).magnitude;
await Shot("b_belt_placed");
GrandEngine.In.FakeMouseWorld = null; b.on = false;
R += $"  belts in stock {belts0} -> {GrandEngine.GameState.Stock[(int)GrandEngine.BKind.Belt]}, at the tile: {GrandEngine.Grid.At(tile)?.kind.ToString() ?? "nothing"}, place result: {why}, builder status '{bst}', over UI {ovUi}, {dist:0.0} m away\n";
Want(GrandEngine.Grid.At(tile) != null && GrandEngine.Grid.At(tile).kind == GrandEngine.BKind.Belt, "a belt placed in the Build view");

GrandEngine.In.FakeTap(GrandEngine.K.Build); await System.Threading.Tasks.Task.Delay(800);
await Shot("c_back_to_third");
Want(GrandEngine.IsoCamera.Third && GrandEngine.Fight.Blend > 0.99f && !GrandEngine.Builder.I.on, "B: back to Third, builder off");
GrandEngine.In.FakeClear();
return $"THIRD {(bad == 0 ? "PASS" : "FAIL x" + bad)}\n" + R;
