// Check "walls" (rebuild day 12): a wall's look after the fight moved onto the sim API (WallView) and the views took the wreck look.
// A. wreck() a wall: the View-base wreck look (charred, squashed, tilted) and a WreckMarker pin; repair: the look comes back.
// B. a raider-style break (Cmds.DamageBuilding past its hp): the wall leaves the grid (not `wrecked`), its view goes with it, a ruin shows.
// C. a real raid against a ring of walls round the base: a wall the raiders break shows B's result.
// Nothing is saved: Play mode ends after the check.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Build; // third person part 2: Third is the default; this check looks from the iso view, as before
string R = "";
System.Func<UnityEngine.Vector2Int, bool> free3 = t => { for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (!GrandEngine.Grid.Free(t + new UnityEngine.Vector2Int(i, j))) return false; return true; };
UnityEngine.Vector2Int Spot(int z0) { for (int z = z0; z < z0 + 60; z += 2) for (int x = -20; x <= 20; x += 2) { var t = new UnityEngine.Vector2Int(x, -z); if (free3(t)) return t; } return new UnityEngine.Vector2Int(int.MinValue, 0); }
System.Func<GrandEngine.Building, string> look = b =>
{
    var v = GrandEngine.Views.Get(b.id);
    if (v == null) return "no view";
    var rs = v.GetComponentsInChildren<UnityEngine.Renderer>(); string mats = "";
    foreach (var r in rs) mats += (r.sharedMaterial ? r.sharedMaterial.name : "null") + ",";
    return $"view {v.GetType().Name}, scale y {v.transform.localScale.y:0.00}, tilt {UnityEngine.Quaternion.Angle(v.transform.rotation, GrandEngine.Grid.Rot(b.dir)):0.0} deg, {rs.Length} renderers [{mats.TrimEnd(',')}]";
};

// ---- A. wreck and repair ----
var tA = Spot(30);
var wa = GrandEngine.Wall.Make(tA);
int f = 0; await Wait.Until(() => ++f > 3, 5000);
R += $"A wall {wa.id} at {tA}: built: {look(wa)}\n";
wa.Wreck();
f = 0; await Wait.Until(() => ++f > 3, 5000);
int marked = GrandEngine.WreckMarker.MarkAll();
f = 0; await Wait.Until(() => ++f > 3, 5000);
var markerGo = UnityEngine.GameObject.Find("WreckMarker");
R += $"  wrecked (wrecked={wa.wrecked}, in grid {GrandEngine.Grid.Get(wa.id) == wa}): {look(wa)}; MarkAll made {marked}, markers {GrandEngine.WreckMarker.Count}, a marker object {(markerGo ? "at " + markerGo.transform.position.ToString("0.0") : "none")}\n";
GrandEngine.Cmds.Repair(wa.id);
f = 0; await Wait.Until(() => ++f > 10, 5000);
R += $"  repaired (wrecked={wa.wrecked}): {look(wa)}; markers {GrandEngine.WreckMarker.Count}\n";

// ---- B. a raider-style break ----
var tB = Spot(40);
var wb = GrandEngine.Wall.Make(tB); int idB = wb.id;
f = 0; await Wait.Until(() => ++f > 3, 5000);
GrandEngine.Cmds.DamageBuilding(idB, 9999f, GrandEngine.DmgSource.Gleaner);
f = 0; await Wait.Until(() => ++f > 10, 5000);
R += $"B wall {idB} at {tB}: after a 9999 bite: in grid {GrandEngine.Grid.Get(idB) != null}, view {(GrandEngine.Views.Get(idB) != null ? "still there" : "gone")}, wall object {(wb.Alive ? "still there" : "destroyed")}, tile free {GrandEngine.Grid.Free(tB)}, ruin {(GrandEngine.Ruin.At(tB) ? "shows" : "none")}\n";

// ---- C. a real raid against a ring of walls ----
float ring = GrandEngine.EngineCore.Half + 14f; int rr = UnityEngine.Mathf.CeilToInt(ring);
var walls = new System.Collections.Generic.Dictionary<int, UnityEngine.Vector2Int>(); int skipped = 0;
for (int x = -rr; x <= rr; x++) for (int y = -rr; y <= rr; y++)
{
    if (UnityEngine.Mathf.Max(UnityEngine.Mathf.Abs(x), UnityEngine.Mathf.Abs(y)) != rr) continue;
    var t = new UnityEngine.Vector2Int(x, y);
    if (GrandEngine.Grid.Free(t)) { var w = GrandEngine.Wall.Make(t); walls[w.id] = t; } else skipped++;
}
R += $"C ring of {walls.Count} walls at {rr} m round the engine ({skipped} tiles taken by other buildings)\n";
GrandEngine.Fight.StartRaid(24, 0);
UnityEngine.Time.timeScale = 4f;
int brokeId = 0; float t0 = UnityEngine.Time.realtimeSinceStartup;
await Wait.Until(() =>
{
    foreach (var kv in walls) if (GrandEngine.Grid.Get(kv.Key) == null) { brokeId = kv.Key; return true; }
    return UnityEngine.Time.realtimeSinceStartup - t0 > 150f;
}, 200000);
f = 0; await Wait.Until(() => ++f > 5, 5000);
if (brokeId != 0)
{
    var tc = walls[brokeId]; int broken = 0; foreach (var kv in walls) if (GrandEngine.Grid.Get(kv.Key) == null) broken++;
    int wrecked = 0; foreach (var kv in walls) { var b = GrandEngine.Grid.Get(kv.Key); if (b != null && b.wrecked) wrecked++; }
    R += $"  raiders broke wall {brokeId} at {tc} after {UnityEngine.Time.realtimeSinceStartup - t0:0} s real (x4): in grid {GrandEngine.Grid.Get(brokeId) != null}, view {(GrandEngine.Views.Get(brokeId) != null ? "still there" : "gone")}, ruin {(GrandEngine.Ruin.At(tc) ? "shows" : "none")}, tile free {GrandEngine.Grid.Free(tc)}; walls broken so far {broken}, wrecked (still standing) {wrecked}, Fight.Broken {GrandEngine.Fight.Broken}\n";
}
else R += $"  no wall broken in 150 s real (x4); raid live {GrandEngine.Fight.RaidLive}\n";
// every view in the map still belongs to a building in the grid (no orphans)
int orphans = 0; foreach (var v in UnityEngine.Object.FindObjectsByType<GrandEngine.View>(UnityEngine.FindObjectsInactive.Exclude)) if (GrandEngine.Grid.Get(v.Id) == null) orphans++;
R += $"views without a building in the grid: {orphans}\n";
UnityEngine.Time.timeScale = 1f;
return "WALLS\n" + R;
