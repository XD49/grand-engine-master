using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1: "the switch off is today", by really placing. This file uses only what the builder had before BUILD-1, so the very
    // same file runs on the trunk and on the branch:
    //   -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridOffSameGate -gridSeed N -outFile <file>
    // On a slope of the seeded land it sets a build through the builder's own calls (not by a click): a row of wall pieces, second
    // pieces on some, floors, stairs on every side. It writes every answer of the rule (may a piece, a floor, a stair go here, and the
    // words if not) and every piece's place, turn and health with all digits. The two files must be the same to the letter.
    // The switch is never touched: it is off, as it ships.
    public static partial class LoopTools
    {
        public static void GridOffSameGate()
        {
            int seed = 19; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            ai = System.Array.IndexOf(args, "-outFile"); string file = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : Path.Combine(Application.temporaryCachePath, "grid_off_same.txt");
            GateGo(GridOffSameRun(seed, file), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }

        static IEnumerator GridOffSameRun(int seed, string file)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            var g = Object.FindAnyObjectByType<GridBuild>(); if (!g) g = W.gameObject.AddComponent<GridBuild>();
            yield return Seconds(2f);
            var inv = CultureInfo.InvariantCulture; string R(float v) => v.ToString("R", inv); string V(Vector3 v) => $"{R(v.x)} {R(v.y)} {R(v.z)}";
            var L = new List<string>();

            // the slope: about 1 m of height over 8 m along x, level across (the same search as the stills tool; the land is the seed's)
            var home = pl.transform.position; float H(float x, float z) => gd.SurfaceHeight(x, z);
            var spots = new List<(float bad, Vector3 p)>();
            for (float x = home.x - 120f; x <= home.x + 120f; x += 4f) for (float z = home.z - 120f; z <= home.z + 120f; z += 4f)
                {
                    if (!gd.Contains(x - 22f, z - 8f) || !gd.Contains(x + 8f, z + 22f)) continue;
                    float dx = H(x + 4f, z) - H(x - 4f, z), dz = Mathf.Abs(H(x, z + 4f) - H(x, z - 4f)); float rough = 0f;
                    for (int i = -4; i < 4; i++) rough = Mathf.Max(rough, Mathf.Abs(H(x + i + 1f, z) - H(x + i, z) - dx / 8f));
                    spots.Add((Mathf.Abs(Mathf.Abs(dx) - 1.1f) + dz * 2f + rough * 4f, new Vector3(x, H(x, z), z)));
                }
            if (spots.Count == 0) { Check(false, "no place inside the window to look for a slope"); Done(); yield break; }
            spots.Sort((a, b) => a.bad != b.bad ? a.bad.CompareTo(b.bad) : a.p.x != b.p.x ? a.p.x.CompareTo(b.p.x) : a.p.z.CompareTo(b.p.z)); var at = spots[0].p;
            L.Add($"seed {seed} slope at {V(at)}: {R(H(at.x + 4f, at.z) - H(at.x - 4f, at.z))} m over 8 m");

            var S = g.SetSlab(at, 0f, g.slabR); yield return null;
            L.Add($"slab at {V(S.At)} yaw {R(S.Yaw)} r {R(S.R)} squares {S.Cells.Count}");
            foreach (var c in S.Cells.Values.OrderBy(c => c.K.x).ThenBy(c => c.K.y)) L.Add($"square {c.K.x},{c.K.y} at {V(c.At)} valid {c.Valid} spread {R(c.Spread)}");

            var strip = new List<Vector2Int>(); for (int i = -4; i <= 4; i++) for (int j = -1; j <= 2; j++) { var k = new Vector2Int(i, j); if (S.Cells.ContainsKey(k)) strip.Add(k); }
            void Ask(string when)
            {
                foreach (var k in strip) for (int lv = 0; lv <= 3; lv++)
                    {
                        bool p = g.PieceOk(S, k, lv, out string wp); float top = g.BaseY(S, k, lv); bool f = g.FloorOk(S, k, lv, top, out string wf); bool st = g.StairOk(S, k, lv, out string ws);
                        L.Add($"{when} ask {k.x},{k.y} level {lv}: piece {p} '{wp}' | floor {f} at {R(top)} '{wf}' | stair {st} '{ws}' face {g.FaceFor(S, k, lv)}");
                    }
            }
            Ask("empty");
            int walls = 0, floors = 0, stairs = 0, no = 0;
            void Wall(Vector2Int k, int lv, int face = -1)
            {
                bool ok = face < 0 ? g.PieceOk(S, k, lv, out string why) : g.StairOk(S, k, lv, out why);
                var w = ok ? g.SetWall(S, k, lv, face) : null;
                if (w) { if (face < 0) walls++; else stairs++; } else no++;
                L.Add($"set {(face < 0 ? "wall" : "stair face " + face)} {k.x},{k.y} level {lv}: {(w ? "set" : "REFUSED '" + why + "'")}");
            }
            void Floor(Vector2Int k, int lv)
            {
                float top = g.BaseY(S, k, lv); bool ok = g.FloorOk(S, k, lv, top, out string why); var f = ok ? g.SetFloor(S, k, lv, top) : null;
                if (f) floors++; else no++; L.Add($"set floor {k.x},{k.y} level {lv} top {R(top)}: {(f ? "set" : "REFUSED '" + why + "'")}");
            }
            for (int i = -4; i <= 4; i++) if (i != 0) Wall(new Vector2Int(i, 0), 0);                       // the row, up and down the slope
            foreach (int i in new[] { -3, -2, 2, 3 }) Wall(new Vector2Int(i, 0), 1);                       // second pieces
            Wall(new Vector2Int(-2, 0), 2); Wall(new Vector2Int(4, 0), 2);                                 // a third, and one in the air (refused)
            yield return null;
            foreach (int i in new[] { -3, -2, 2, 3 }) Floor(new Vector2Int(i, 0), 2);                      // floors on the tops
            Floor(new Vector2Int(-3, 1), 2); Floor(new Vector2Int(-3, 2), 2); Floor(new Vector2Int(2, 1), 2); Floor(new Vector2Int(1, 0), 1); Floor(new Vector2Int(0, 2), 2);
            for (int i = -2; i <= 3; i++) Wall(new Vector2Int(i, -1), 0, ((i % 4) + 4) % 4);               // stairs, every side, on the slope
            Wall(new Vector2Int(-1, 1), 0, 1); Wall(new Vector2Int(-1, 1), 1, 1);
            yield return Seconds(2f);
            Ask("built");
            g.Slabs[0].Walls.First(w => w && w.K == new Vector2Int(1, 0) && w.Level == 0).Damage(25f);     // a hurt piece, and a broken one under a second
            g.Slabs[0].Walls.First(w => w && w.K == new Vector2Int(3, 0) && w.Level == 0).Damage(1000f);
            yield return Seconds(3f);

            foreach (var w in S.Walls.Where(w => w).OrderBy(w => w.K.x).ThenBy(w => w.K.y).ThenBy(w => w.Level))
                L.Add($"piece {(w.Stair ? "stair face " + w.Face : "wall")} {w.K.x},{w.K.y} level {w.Level}: at {V(w.transform.position)} turn {V(w.transform.eulerAngles)} health {R(w.Hp)} of {R(w.MaxHp)} stage {w.Stage} blocking {w.Blocking}");
            foreach (var f in S.Floors.Where(f => f).OrderBy(f => f.K.x).ThenBy(f => f.K.y).ThenBy(f => f.Level))
                L.Add($"floor {f.K.x},{f.K.y} level {f.Level}: at {V(f.transform.position)} turn {V(f.transform.eulerAngles)} top {R(f.TopY)} dist {f.Dist} standing {f.Standing}");
            L.Add($"hanging {g.Hanging(S)}; costs wall {g.wallSticks} floor {g.floorSticks} stair {g.stairSticks}; sticks left {I.Inv.CountOf("stick")}");
            Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllLines(file, L);
            Check(walls >= 6 && floors >= 3 && stairs >= 3 && no >= 1, $"seed {seed}: set by the builder's calls on the slope: {walls} wall pieces, {floors} floors, {stairs} stairs, {no} refused; {L.Count} lines written to {file}");
            Done();
        }
    }
}
