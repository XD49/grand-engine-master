// Check "views" (rebuild step 1): a screenshot pass of every view the split has moved so far.
// Builds a small showcase patch in the engine's field, keeps it busy for a few seconds, takes pictures, then removes it.
// Run in Play mode. Output: reports/playtest/<date>_views_*.png + .txt
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Build; // third person part 2: Third is the default; this check looks from the iso view, as before
await System.Threading.Tasks.Task.Delay(1500);
string root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath).Parent.FullName.Replace('\\', '/');
string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture);
string outBase = root + "/reports/playtest/" + stamp + "_views";
System.IO.Directory.CreateDirectory(root + "/reports/playtest");
var sb = new System.Text.StringBuilder();


// the radial heat field is empty until the engine has been lit once: mark it lit (play-mode only, gone when play stops) and let the heat spread
var everLit = typeof(GrandEngine.EngineCore).GetProperty("EverLit");
everLit.SetValue(GrandEngine.EngineCore.I, true);
_ = GrandEngine.Power.FaceR;
await System.Threading.Tasks.Task.Delay(15000);
// a free 14 x 11 patch where every tile is in the heat field, nearest the engine first
UnityEngine.Vector2Int O = new UnityEngine.Vector2Int(int.MinValue, 0); float best = float.MaxValue;
for (int x = -40; x <= 40; x++) for (int y = -40; y <= 40; y++)
{
    float d = x * x + y * y; if (d >= best) continue;
    bool ok = true;
    for (int i = -1; i < 15 && ok; i++) for (int j = -1; j < 12 && ok; j++)
    {
        var t = new UnityEngine.Vector2Int(x + i, y + j);
        if (!GrandEngine.Grid.Free(t) || !GrandEngine.Power.Covers(GrandEngine.Grid.ToWorld(t))) ok = false;
    }
    if (ok) { O = new UnityEngine.Vector2Int(x, y); best = d; }
}
if (O.x == int.MinValue) return "VIEWS FAIL: no free 14x11 patch in the field";
System.Func<int, int, UnityEngine.Vector2Int> T = (x, y) => O + new UnityEngine.Vector2Int(x, y);
var mine = new System.Collections.Generic.List<GrandEngine.Building>();
var parent = new UnityEngine.GameObject("ViewsShowcase").transform;
UnityEngine.Vector2Int Back(GrandEngine.Building b) => b.origin + GrandEngine.Grid.Dirs[(b.dir + 2) % 4];

// row 1: chest -> inserter -> chest, a rack, a smelter, a charge forge
var c1 = GrandEngine.Chest.Make(T(0, 0)); mine.Add(c1);
var ins = GrandEngine.Inserter.Make(T(1, 0), 1); mine.Add(ins);
var c2 = GrandEngine.Chest.Make(T(2, 0)); mine.Add(c2);
for (int i = 0; i < 40; i++) c1.Take(i % 3 == 0 ? GrandEngine.OreType.Copper : GrandEngine.OreType.Iron, c1.origin);
var rack = GrandEngine.Rack.Make(T(4, 0)); mine.Add(rack);
foreach (var o in new[] { GrandEngine.OreType.Coal, GrandEngine.OreType.Coal, GrandEngine.OreType.Iron, GrandEngine.OreType.Copper, GrandEngine.OreType.IronBar })
    if (rack.CanTake(o, rack.origin)) rack.Take(o, rack.origin);
var sm = GrandEngine.Smelter.Make(T(6, 0), 1); mine.Add(sm);
var smOut = GrandEngine.BeltTile.Make(T(7, 0), 1); mine.Add(smOut); // emptied every feed, so the bar never waits
var fg = GrandEngine.Forge.Make(T(8, 0), 1); mine.Add(fg);
void FeedForge() { if (fg.CanTake(GrandEngine.OreType.Lens, Back(fg))) fg.Take(GrandEngine.OreType.Lens, Back(fg)); for (int i = 0; i < 2; i++) if (fg.CanTake(GrandEngine.OreType.AuriteCut, Back(fg))) fg.Take(GrandEngine.OreType.AuriteCut, Back(fg)); }
for (int k = 0; k < 2; k++) { FeedForge(); fg.Tick(GrandEngine.Tune.ForgeTime + 0.01f); } // two charges waiting on top
FeedForge();

// row 2: assembler, lab, a drill on an iron vein (with a charge found), a frozen copper vein
var asm = GrandEngine.Assembler.Make(T(0, 4), 1); mine.Add(asm);
var asmOut = GrandEngine.BeltTile.Make(T(1, 4), 1); mine.Add(asmOut);
var lab = GrandEngine.Lab.Make(T(4, 4), 1); mine.Add(lab);
var dep = GrandEngine.Deposit.Make(T(7, 4), 2, GrandEngine.OreType.Iron, 1f, parent);
var drill = GrandEngine.Drill.Place(dep); mine.Add(drill); drill.charges = 1;
int closed = -1; for (int s = 0; s < 4; s++) if (!GrandEngine.Fight.Open[s]) closed = s;
var frozen = GrandEngine.Deposit.Make(T(11, 4), 2, GrandEngine.OreType.Copper, 1f, parent);
frozen.Freeze(closed < 0 ? 0 : closed);
// row 3 (days 4-6): a belt line into a splitter; its two outputs cross at a crossing (one through a corner); a combo arm
var feed = new System.Collections.Generic.List<GrandEngine.BeltTile>();
for (int x = 0; x < 5; x++) { var bt = GrandEngine.BeltTile.Make(T(x, 8), 1); mine.Add(bt); feed.Add(bt); }
var spl = GrandEngine.Splitter.Make(T(5, 8), 1); mine.Add(spl);
foreach (var xy in new[] { (6, 8, 1), (7, 8, 1), (6, 7, 1), (7, 7, 1), (8, 7, 0), (9, 8, 1), (10, 8, 1), (8, 9, 0), (8, 10, 0) }) mine.Add(GrandEngine.BeltTile.Make(T(xy.Item1, xy.Item2), xy.Item3));
var cross = GrandEngine.Crossing.Make(T(8, 8)); mine.Add(cross);
var endE = (GrandEngine.BeltTile)GrandEngine.Grid.At(T(10, 8)); var endN = (GrandEngine.BeltTile)GrandEngine.Grid.At(T(8, 10));
var arm = GrandEngine.ComboArm.Make(T(12, 9)); mine.Add(arm);
var oreCycle = new[] { GrandEngine.OreType.Iron, GrandEngine.OreType.Copper, GrandEngine.OreType.Coal };
int fed = 0;
var oldActive = GrandEngine.Tech.Active;
if (GrandEngine.Tech.Active == null) foreach (var n in GrandEngine.Tech.Nodes) if (GrandEngine.Tech.Available(n)) { GrandEngine.Tech.Active = n; break; }

void Feed()
{
    if (sm.CanTake(GrandEngine.OreType.Iron, Back(sm))) sm.Take(GrandEngine.OreType.Iron, Back(sm));
    smOut.Drain();
    foreach (var o in asm.R.ins) if (asm.CanTake(o, Back(asm))) asm.Take(o, Back(asm));
    asmOut.Drain();
    drill.buffer.Clear();
    if (c1.items.Count < 5) for (int i = 0; i < 20; i++) c1.Take(GrandEngine.OreType.Iron, c1.origin);
    if (feed[0].CanTake(oreCycle[fed % 3], T(-1, 8))) feed[0].Take(oreCycle[fed++ % 3], T(-1, 8));
    if (endE.Count > 0 && endE.TypeAt(0) == GrandEngine.OreType.Copper) endE.Drain(); // let the east end back up a little, the north end flows
    endN.Drain();
    if (fg.Catalysts < 2) { fg.Tick(GrandEngine.Tune.ForgeTime + 0.01f); FeedForge(); } // keep two charges on top and one smelting
}

// camera: the engineer stands south of the patch; the iso camera follows him
var en = GrandEngine.Engineer.I; var cc = en.GetComponent<UnityEngine.CharacterController>();
var cam = GrandEngine.IsoCamera.I; float oldSize = cam.size;
async System.Threading.Tasks.Task Look(UnityEngine.Vector3 at, float size, int ms)
{
    cc.enabled = false; en.transform.position = at; cc.enabled = true; cam.size = size;
    for (int t = 0; t < ms; t += 100) { Feed(); await System.Threading.Tasks.Task.Delay(100); }
}
async System.Threading.Tasks.Task Shot(string name) { UnityEngine.ScreenCapture.CaptureScreenshot(outBase + "_" + name + ".png"); Feed(); await System.Threading.Tasks.Task.Delay(300); sb.Append("shot " + name + "\n"); }
var w = GrandEngine.Grid.ToWorld(T(6, 3));
await Look(w, 9f, 2500); await Shot("all");
await Look(GrandEngine.Grid.ToWorld(T(2, 0)) + new UnityEngine.Vector3(0, 0, -1.5f), 3.5f, 2000); await Shot("chest_inserter_rack_a");
await Look(GrandEngine.Grid.ToWorld(T(2, 0)) + new UnityEngine.Vector3(0, 0, -1.5f), 3.5f, 450); await Shot("chest_inserter_rack_b");
await Look(GrandEngine.Grid.ToWorld(T(7, 0)) + new UnityEngine.Vector3(0, 0, -1.5f), 3.5f, 1500); await Shot("smelter_forge");
await Look(GrandEngine.Grid.ToWorld(T(4, 4)) + new UnityEngine.Vector3(0, 0, -1.5f), 4f, 1500); await Shot("assembler_lab");
await Look(GrandEngine.Grid.ToWorld(T(10, 4)) + new UnityEngine.Vector3(0, 0, -1.5f), 4f, 1500); await Shot("drill_frozen");
var enR = en.GetComponentsInChildren<UnityEngine.Renderer>(); foreach (var r in enR) r.enabled = false; // the engineer stands right on it
await Look(GrandEngine.Grid.ToWorld(T(6, 8)) + new UnityEngine.Vector3(0, 0, -1.5f), 4.5f, 3000); await Shot("belts_splitter_crossing");
foreach (var r in enR) r.enabled = true;
GrandEngine.Belts.Ensure();
sb.Append($"belts: {GrandEngine.Belts.Lines.Count} lines in the world, fed {fed}, on the showcase lines {feed[0].line.Count} (feed) / east end {endE.line.Count} / north {endN.line.Count}, splitter filter {spl.filter}\n");
sb.Append($"patch {O}, power at lab {GrandEngine.Power.At(lab):0.00}, running: smelter {sm.Running} forge {fg.Running} (charges {fg.Catalysts}) assembler {asm.Running} ({asm.R.name}) lab {lab.Running} drill spinning {drill.Spinning} charges {drill.charges}\n");
sb.Append($"chests {c1.items.Count} -> {c2.items.Count}, inserter hand {(ins.Hand == null ? "empty" : ins.Hand.ToString())}, rack {rack.items.Count}, frozen vein face {closed} frozen {frozen.Frozen}\n");
// thaw: open the vein's face for a moment, the frost must hide
if (closed >= 0) { GrandEngine.Fight.Open[closed] = true; await Look(GrandEngine.Grid.ToWorld(T(10, 4)) + new UnityEngine.Vector3(0, 0, -1.5f), 4f, 600); await Shot("drill_thawed"); GrandEngine.Fight.Open[closed] = false; sb.Append($"thawed frozen {frozen.Frozen}\n"); }
sb.Append($"views registered {GrandEngine.Views.Count}\n");

// clean up
GrandEngine.Tech.Active = oldActive; cam.size = oldSize;
foreach (var b in mine) GrandEngine.Grid.Remove(b); // plain-data base: unregister + its view goes
foreach (var d in new[] { dep, frozen }) { for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++) GrandEngine.Grid.deposits.Remove(d.origin + new UnityEngine.Vector2Int(x, y)); GrandEngine.Deposit.All.Remove(d); }
UnityEngine.Object.Destroy(parent.gameObject);
System.IO.File.WriteAllText(outBase + ".txt", sb.ToString());
return sb.ToString() + "wrote " + outBase + "_*.png";
