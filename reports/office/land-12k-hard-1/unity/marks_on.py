# temporary timing marks for the start run (never committed): TerrainOne.Rebuild's steps + the land code's stages
import sys, shutil, io
W = "D:/Game Dev/Grand Engine Master/GE-fable-office/GrandEngine/Assets/_Survival/Terrain/"; S = "<scratch folder>/"
def ins(path, marks):
    raw = io.open(path, encoding='utf-8-sig', newline='').read(); nl = '\r\n' if '\r\n' in raw else '\n'; L = raw.split(nl)
    for ln, name in sorted(marks, reverse=True): L.insert(ln - 1, '            TM.Mark("%s");' % name)
    io.open(path, 'w', encoding='utf-8', newline='').write(nl.join(L))
ins(W + 'ValleyMap.cs', [(74,'start'), (75,'map: 7 spawn, carve grids rest'), (195,'map: common setup'), (201,'map: height grid 4 m (all cores)'), (216,'map: shelter grid + sort')])
ins(W + 'ValleyMapNet.cs', [(71,'pre'), (73,'net: find start'), (74,'-'), (79,'map: fill net lakes, frame'), (100,'map: 1 lines resampled'), (177,'map: 2 line order, channels'), (211,'map: 3 pond place'), (240,'map: 4 meander'), (317,'map: cross cuts'), (356,'map: 5 lines in map, carve grids'), (372,'map: 6 pond'), (592,'map: (before carve grids)'), (596,'map: carve grid 1 (net heights)')])
ins(W + 'ValleyNet.cs', [(241,'x'), (324,'net: setup (edge, trunk, jitter, uplift noise)'), (326,'net: massif form'), (349,'net: 40 cutting steps'), (357,'net: route + sink to flat'), (358,'net: graph'), (360,'net: glacier'), (365,'net: soften + form keep'), (377,'net: fill form hollows + route'), (380,'net: lakes + graph')])
tm = open(S + "t12p/src/tm.cs", encoding="utf-8").read()
tm = tm.replace("public static void Print(string head)", "public static string Text(string head) { var sb = new System.Text.StringBuilder(); double all = 0; foreach (var n in Names) if (n != \"start\" && n != \"pre\" && n != \"x\" && n != \"-\") all += Ms[n]; foreach (var n in Names) if (n != \"start\" && n != \"x\" && n != \"-\" && n != \"pre\") sb.Append($\"{head} | {Ms[n],8:F0} ms | {n}\\n\"); sb.Append($\"{head} | {all,8:F0} ms | all marks\"); Names.Clear(); Ms.Clear(); return sb.ToString(); }\n  public static void Print(string head)")
open(W + "tm.cs", "w", encoding="utf-8").write(tm)
p = W + "TerrainOne.cs"; s = io.open(p, encoding="utf-8-sig", newline="").read(); n0 = len(s)
def rep(a, b):
    global s
    assert s.count(a) == 1, a; s = s.replace(a, b)
rep("            Ready = false;\r\n            var keep = Player.transform.position;".replace("\r\n", "\r\n" if "\r\n" in s else "\n"), "            Ready = false; Debug.Log($\"TERRAIN seed {Seed}: rebuild starts\"); TM.Mark(\"start\");\n            var keep = Player.transform.position;")
rep("Scale = WorldScale, KeepFloorM = KeepFloorM };", "Scale = WorldScale, KeepFloorM = KeepFloorM }; TM.Mark(\"one: TerrainGen rest\");")
rep("            LandStamps.Fill(Gen, StartSite);", "            TM.Mark(\"one: forest\"); LandStamps.Fill(Gen, StartSite); TM.Mark(\"one: landmark stamps\");")
rep("            if (Trees) Trees.Clear();", "            if (Trees) Trees.Clear(); TM.Mark(\"-\");")
rep("            // PULL-1: a start away from the middle: the window is moved", "            TM.Mark(\"one: ground window (0.5 m points)\");\n            // PULL-1: a start away from the middle: the window is moved")
rep("            GenerateMs = (Time.realtimeSinceStartup - t0) * 1000f;", "            GenerateMs = (Time.realtimeSinceStartup - t0) * 1000f; TM.Mark(\"one: window shift, kept copy\");")
rep("            RingMs = (Time.realtimeSinceStartup - t0) * 1000f;", "            RingMs = (Time.realtimeSinceStartup - t0) * 1000f; TM.Mark(\"one: near ground chunks\");")
rep("            GE.Survival.Core.ViewOptions.FarClipMinM =", "            TM.Mark(\"one: far land\"); GE.Survival.Core.ViewOptions.FarClipMinM =")
rep("            if (Window == null) EdgeWalls();", "            if (Window == null) EdgeWalls(); TM.Mark(\"one: ring skirts\");")
rep("            Player.Ground = Ground;", "            TM.Mark(\"one: water sheets\"); Player.Ground = Ground;")
rep("            float axisYaw = Mathf.Atan2(Gen.Axis.x, Gen.Axis.y) * Mathf.Rad2Deg; // look up the valley", "            TM.Mark(\"one: thin ice\"); float axisYaw = Mathf.Atan2(Gen.Axis.x, Gen.Axis.y) * Mathf.Rad2Deg; // look up the valley")
rep("            if (Gen.Valley != null) Debug.Log(\"BIOME \" + Gen.Valley.Describe());", "            TM.Mark(\"one: place him, rest\"); Debug.Log(TM.Text($\"TERRAIN seed {Seed} marks\"));\n            if (Gen.Valley != null) Debug.Log(\"BIOME \" + Gen.Valley.Describe());")
io.open(p, "w", encoding="utf-8", newline="").write(s); print("marks in", len(s) - n0, "chars added")
