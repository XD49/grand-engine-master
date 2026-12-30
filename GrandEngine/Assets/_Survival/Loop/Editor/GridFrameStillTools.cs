using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 step 1: stills of the game for the Lead (NOT a gate: it draws, so it is not run with -nographics).
    //   -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridFrameStills -gridSeed N -stillDir <folder outside git>
    // On the seeded land (the builder is added by this tool: it is in no seeded scene) it finds a gentle slope and sets two rows of
    // wall pieces up and down it through GridBuild's own calls: one build with the switch on, one beside it with the switch off.
    // A square the rule refuses stays empty; its words go to the log and to stills.txt.
    public static partial class LoopTools
    {
        public static void GridFrameStills()
        {
            int seed = 19; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            ai = System.Array.IndexOf(args, "-stillDir"); string dir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : Path.Combine(Application.temporaryCachePath, "grid_frame_stills");
            GateGo(GridFrameStillsRun(seed, dir), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }

        static void GridStill(Camera cam, Vector3 from, Vector3 at, string path)
        {
            const int w = 1600, h = 900; var tp = cam.transform; var p0 = tp.position; var r0 = tp.rotation;
            tp.position = from; tp.rotation = Quaternion.LookRotation(at - from, Vector3.up);
            var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t); tp.position = p0; tp.rotation = r0;
            Debug.Log($"LOOPC still written: {path}");
        }

        static IEnumerator GridFrameStillsRun(int seed, string dir)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            var g = Object.FindAnyObjectByType<GridBuild>(); if (!g) g = W.gameObject.AddComponent<GridBuild>();
            yield return Seconds(2f);
            Directory.CreateDirectory(dir); var notes = new List<string> { $"BUILD-1 step 1, stills of the game, seed {seed}. The builder was added to the seeded scene by the tool; the pieces were set by the builder's own calls, not by his aim." };

            // a gentle slope along x: about 1 m of height over 8 m, level across, every square flat enough for a piece
            var home = pl.transform.position; float H(float x, float z) => gd.SurfaceHeight(x, z);
            var spots = new List<(float bad, Vector3 p, float dx, float dz)>();
            for (float x = home.x - 120f; x <= home.x + 120f; x += 4f) for (float z = home.z - 120f; z <= home.z + 120f; z += 4f)
                {
                    if (!gd.Contains(x - 22f, z - 8f) || !gd.Contains(x + 8f, z + 22f)) continue;
                    float dx = H(x + 4f, z) - H(x - 4f, z), dz = Mathf.Max(Mathf.Abs(H(x, z + 4f) - H(x, z - 4f)), Mathf.Abs(H(x, z + 18f) - H(x, z + 10f)));
                    float dx2 = H(x + 4f, z + 14f) - H(x - 4f, z + 14f); float rough = 0f;
                    for (int i = -4; i < 4; i++) rough = Mathf.Max(rough, Mathf.Abs(H(x + i + 1f, z) - H(x + i, z) - dx / 8f));
                    spots.Add((Mathf.Abs(Mathf.Abs(dx) - 1.1f) + Mathf.Abs(Mathf.Abs(dx2) - 1.1f) + dz * 2f + rough * 4f, new Vector3(x, H(x, z), z), dx, dz));
                }
            if (spots.Count == 0) { Check(false, "no place inside the window to look for a slope"); Done(); yield break; }
            spots.Sort((a, b) => a.bad.CompareTo(b.bad)); var at = spots[0].p;
            Debug.Log($"LOOPC GRIDSTILL seed {seed}: the slope at ({at.x:0}, {at.z:0}): {spots[0].dx:0.00} m over 8 m along x, {spots[0].dz:0.00} m across; {(at - home).magnitude:0} m from the start");
            notes.Add($"The slope: {Mathf.Abs(spots[0].dx):0.00} m of height over 8 m, at ({at.x:0}, {at.z:0}).");
            pl.Place(new Vector3(at.x, H(at.x, at.z - 12f), at.z - 12f) + Vector3.up * 0.2f, 0f); yield return Seconds(2f);

            // the switch on: one build, a row of wall pieces along the slope, each on its square's foot
            FrameSwitchSet(true); yield return Frames(3);
            var A = g.SetSlab(at, 0f, g.slabR); int set = 0, refused = 0; yield return null;
            for (int i = -4; i <= 4; i++)
            {
                var k = new Vector2Int(i, 0); if (i == 0 || !A.Cells.ContainsKey(k)) continue;
                int lv = g.Foot(A, k);
                if (g.PieceOk(A, k, lv, out string why) && g.SetWall(A, k, lv)) { set++; notes.Add($"ON  square {i}: a wall piece at level {lv} (ground {A.Cells[k].At.y - A.Level0:+0.00;-0.00} m from the build's level)"); }
                else { refused++; notes.Add($"ON  square {i}: REFUSED at level {lv}: {why} (ground {A.Cells[k].At.y - A.Level0:+0.00;-0.00} m from the build's level)"); }
            }
            Check(set > 0, $"switch on: {set} wall pieces stand in the row, {refused} squares refused");
            // the switch off, 14 m beside it on the same slope: today's build
            FrameSwitchSet(false); yield return Frames(3);
            var at2 = new Vector3(at.x, H(at.x, at.z + 14f), at.z + 14f); var B = g.SetSlab(at2, 0f, g.slabR); int setB = 0; yield return null;
            for (int i = -4; i <= 4; i++)
            {
                var k = new Vector2Int(i, 0); if (i == 0 || !B.Cells.ContainsKey(k)) continue;
                if (g.PieceOk(B, k, 0, out string why) && g.SetWall(B, k, 0)) { setB++; notes.Add($"OFF square {i}: a wall piece on its own ground"); } else notes.Add($"OFF square {i}: refused: {why}");
            }
            Check(setB > 0, $"switch off: {setB} wall pieces stand in the row beside it");
            yield return Seconds(3f); // the pieces settle, the snow under them is drawn

            var cam = o.Valley.Camera.Cam; float tops = A.Level0 + 1f;
            float fov0 = cam.fieldOfView; cam.fieldOfView = 42f;
            foreach (var (side, tag) in new[] { (1f, ""), (-1f, "_other_side") })
            {
                GridStill(cam, new Vector3(at.x, tops + 0.9f, at.z + side * 6.5f), new Vector3(at.x, tops - 0.5f, at.z), Path.Combine(dir, $"step1_on_side{tag}.png"));
                GridStill(cam, new Vector3(at2.x, at2.y + 1.9f, at2.z + side * 6.5f), new Vector3(at2.x, at2.y + 0.5f, at2.z), Path.Combine(dir, $"step1_off_side{tag}.png"));
            }
            notes.Add("step1_on_side.png (and _other_side): the switch ON, seen from the side: the wall tops are in one line; uphill the pieces stand sunk, downhill squares are empty where the rule refuses them.");
            notes.Add("step1_off_side.png (and _other_side): the switch OFF on the same slope: each piece on its own ground, the tops step with the land (today).");
            GridStill(cam, new Vector3(at.x - 8f, tops + 3f, at.z - 5f), new Vector3(at.x + 1f, tops - 0.5f, at.z + 7f), Path.Combine(dir, "step1_both.png"));
            notes.Add("step1_both.png: both rows from above: the near one ON, the far one OFF.");
            cam.fieldOfView = fov0;
            File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes);
            Debug.Log("LOOPC GRIDSTILL notes:\n" + string.Join("\n", notes));
            Done();
        }
    }
}
