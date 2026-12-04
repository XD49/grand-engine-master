// Check "greybox" (Office brief 12 item 3): the M1 grey boxes (Art's FBXs in Assets/_Game/Art/Buildings) on every kind, from the
// iso Build view and from eye height in Third. Builds a small patch in the engine's field, takes two pictures per kind, removes it.
// The walls show whole, damaged (under half hp) and wrecked. Run in Play mode. Output: reports/playtest/<date>_greybox_*.png + .txt
// Nothing is saved: Play mode ends after the check.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Build;
await System.Threading.Tasks.Task.Delay(1500);
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture);
string outBase = root + "/reports/playtest/" + stamp + "_greybox";
System.IO.Directory.CreateDirectory(root + "/reports/playtest");
var sb = new System.Text.StringBuilder();
GrandEngine.Tutorial.Off();
// the radial heat field is empty until the engine has been lit once: mark it lit (play-mode only) so the patch can be found
typeof(GrandEngine.EngineCore).GetProperty("EverLit").SetValue(GrandEngine.EngineCore.I, true);
await System.Threading.Tasks.Task.Delay(8000);
UnityEngine.Vector2Int O = new UnityEngine.Vector2Int(int.MinValue, 0); float best = float.MaxValue;
for (int x = -40; x <= 40; x++) for (int y = -40; y <= 40; y++)
{
    float d = x * x + y * y; if (d >= best) continue;
    bool ok = true;
    for (int i = -2; i < 20 && ok; i++) for (int j = -4; j < 10 && ok; j++)
        if (!GrandEngine.Grid.Free(new UnityEngine.Vector2Int(x + i, y + j))) ok = false;
    if (ok) { O = new UnityEngine.Vector2Int(x, y); best = d; }
}
if (O.x == int.MinValue) return "GREYBOX FAIL: no free 22x14 patch";
System.Func<int, int, UnityEngine.Vector2Int> T = (x, y) => O + new UnityEngine.Vector2Int(x, y);
var mine = new System.Collections.Generic.List<GrandEngine.Building>();
var parent = new UnityEngine.GameObject("GreyboxShowcase").transform;

var chest = GrandEngine.Chest.Make(T(0, 0)); mine.Add(chest);
var ins = GrandEngine.Inserter.Make(T(3, 0), 0); mine.Add(ins);
foreach (var xy in new[] { (6, 0, 0), (6, 1, 1), (7, 1, 1) }) mine.Add(GrandEngine.BeltTile.Make(T(xy.Item1, xy.Item2), xy.Item3));
var spl = GrandEngine.Splitter.Make(T(10, 0), 0); mine.Add(spl);
var fg = GrandEngine.Forge.Make(T(13, 0), 0); mine.Add(fg);
var asm = GrandEngine.Assembler.Make(T(15, 0), 0); mine.Add(asm);
var lab = GrandEngine.Lab.Make(T(17, 0), 0); mine.Add(lab);
var dep = GrandEngine.Deposit.Make(T(0, 4), 2, GrandEngine.OreType.Iron, 1f, parent);
var drill = GrandEngine.Drill.Place(dep); mine.Add(drill);
var dep3 = GrandEngine.Deposit.Make(T(4, 4), 3, GrandEngine.OreType.Copper, 1f, parent);
var big = GrandEngine.Drill.Place(dep3); mine.Add(big);
var w0 = GrandEngine.Wall.Make(T(10, 5)); mine.Add(w0);
var w1 = GrandEngine.Wall.Make(T(11, 5)); mine.Add(w1); w1.hp = w1.MaxHp * 0.3f;
var w2 = GrandEngine.Wall.Make(T(12, 5)); mine.Add(w2); w2.wrecked = true;
// home Q8: a wall on the Gasket row (a footing piece) hides its Plinth; the plain walls above keep it
GrandEngine.Building wg = null;
if (GrandEngine.Gasket.On) for (int gx = GrandEngine.Gasket.PortHalf + 2; gx < GrandEngine.Gasket.Row - 4 && wg == null; gx++)
{
    var gt = new UnityEngine.Vector2Int(gx, -GrandEngine.Gasket.Row);
    if (GrandEngine.Gasket.KindAt(gt) == 1 && GrandEngine.Grid.Free(gt)) { wg = GrandEngine.Wall.Make(gt); mine.Add(wg); }
}
string Plinths(GrandEngine.Building w)
{
    var vw = w != null ? GrandEngine.Views.Get(w.id) : null; int on = 0, off = 0;
    if (vw) foreach (var t in vw.GetComponentsInChildren<UnityEngine.Transform>(true)) if (t.name.StartsWith("Plinth")) { if (t.gameObject.activeSelf) on++; else off++; }
    return $"{on} on, {off} off";
}
sb.Append($"plinth: plain wall {Plinths(w0)}; gasket-row wall {(wg != null ? wg.origin + " " + Plinths(wg) : "none (no Gasket here)")}\n");
await System.Threading.Tasks.Task.Delay(500);
string WallState(GrandEngine.Building w)
{
    var vw = GrandEngine.Views.Get(w.id); var m = vw ? vw.transform.Find("Model") : null; string r = "";
    if (m) foreach (var t in m.GetComponentsInChildren<UnityEngine.Transform>(true)) if (t.name == "Whole" || t.name == "Damaged" || t.name == "Wreck") r += $" {t.name} {(t.gameObject.activeSelf ? "on" : "off")}";
    string drawn = "";
    if (vw) foreach (var rr in vw.GetComponentsInChildren<UnityEngine.Renderer>()) if (rr.enabled) drawn += $" {rr.name}({(rr.sharedMaterial ? rr.sharedMaterial.shader.name : "none")})";
    return $"hp frac {w.HpFrac:0.00} wrecked {w.wrecked}:{r}; drawn:{drawn}";
}
sb.Append($"walls: whole [{WallState(w0)}], damaged [{WallState(w1)}], wreck [{WallState(w2)}]\n");
int models = 0, placeholders = 0;
foreach (var b in mine)
{
    // each view is the building's root in the scene; count the ones that drew Art's model
    var vw = GrandEngine.Views.Get(b.id); var go = vw ? vw.gameObject : null;
    bool has = go && go.transform.Find("Model");
    if (has) models++; else placeholders++;
    sb.Append($"{b.kind} at {b.origin - O}: {(has ? "Art model" : "code shapes")}\n");
}

var en = GrandEngine.Engineer.I; var cc = en.GetComponent<UnityEngine.CharacterController>();
var cam = GrandEngine.IsoCamera.I; float oldSize = cam.size;
var enR = en.GetComponentsInChildren<UnityEngine.Renderer>(); foreach (var r in enR) r.enabled = false;
float fadeR = GrandEngine.WallFade.Radius, fadeTop = GrandEngine.WallFade.RadiusTop; GrandEngine.WallFade.Radius = 0f; GrandEngine.WallFade.RadiusTop = 0f;
async System.Threading.Tasks.Task Iso(string name, UnityEngine.Vector3 at, float size)
{
    GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Build;
    cc.enabled = false; en.transform.position = at + new UnityEngine.Vector3(0, 0, -1.5f); cc.enabled = true; cam.size = size;
    await System.Threading.Tasks.Task.Delay(1500);
    UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_" + name + "_iso.png"); await System.Threading.Tasks.Task.Delay(300);
    sb.Append("shot " + name + "_iso\n");
}
async System.Threading.Tasks.Task Eye(string name, UnityEngine.Vector3 at, float back)
{
    GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Third;
    float yaw = 25f; GrandEngine.Fight.Yaw = yaw; GrandEngine.Fight.Pitch = 6f;
    var fwd = UnityEngine.Quaternion.Euler(0, yaw, 0) * UnityEngine.Vector3.forward;
    cc.enabled = false; en.transform.position = at - fwd * back; cc.enabled = true;
    await System.Threading.Tasks.Task.Delay(1800);
    UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_" + name + "_eye.png"); await System.Threading.Tasks.Task.Delay(300);
    sb.Append("shot " + name + "_eye\n");
}
UnityEngine.Vector3 W(int x, int y) => GrandEngine.Grid.ToWorld(T(x, y));
var subjects = new (string name, UnityEngine.Vector3 at, float size, float back)[]
{
    ("chest", W(0, 0), 2.5f, 3f), ("inserter", W(3, 0), 2.5f, 3f), ("belt_corner", W(6, 1) + new UnityEngine.Vector3(0.5f, 0, -0.5f), 3f, 3.5f),
    ("splitter", W(10, 0) + new UnityEngine.Vector3(0.5f, 0, 0), 3f, 3.5f), ("forge", W(13, 0), 3f, 3.5f), ("assembler", W(15, 0), 3f, 3.5f),
    ("lab", W(17, 0), 3f, 3.5f), ("drill", W(0, 4) + new UnityEngine.Vector3(0.5f, 0, 0.5f), 3.5f, 5f), ("bigdrill", W(5, 5), 4.5f, 6.5f),
    ("walls_whole_damaged_wreck", W(11, 5), 4f, 7f),
};
foreach (var s in subjects)
{
    if (s.name.StartsWith("walls")) { en.enabled = false; w1.hp = w1.MaxHp * 0.3f; w1.wrecked = false; w2.wrecked = true; w0.hp = -1; w0.wrecked = false; } // the sim mends walls over time: set the looks just before the pictures
    await Iso(s.name, s.at, s.size); await Eye(s.name, s.at, s.back);
}
en.enabled = true;
sb.Append("walls at the last picture (the Driver paused, it mends walls nearby): whole [" + WallState(w0) + "], damaged [" + WallState(w1) + "], wreck [" + WallState(w2) + "]" + System.Environment.NewLine);

GrandEngine.WallFade.Radius = fadeR; GrandEngine.WallFade.RadiusTop = fadeTop;
foreach (var r in enR) r.enabled = true;
cam.size = oldSize; GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Third;
foreach (var b in mine) GrandEngine.Grid.Remove(b);
foreach (var d in new[] { dep, dep3 }) { for (int x = 0; x < d.size; x++) for (int y = 0; y < d.size; y++) GrandEngine.Grid.deposits.Remove(d.origin + new UnityEngine.Vector2Int(x, y)); GrandEngine.Deposit.All.Remove(d); }
UnityEngine.Object.Destroy(parent.gameObject);
System.IO.File.WriteAllText(outBase + ".txt", sb.ToString());
return $"GREYBOX {(placeholders == 0 ? "PASS" : "FAIL")}: {models} Art models, {placeholders} code-shape views; patch {O}\n" + sb + $"wrote {outBase}_*.png\n";
