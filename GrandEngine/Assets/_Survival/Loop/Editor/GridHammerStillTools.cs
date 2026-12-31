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
    // BUILD-1 step 3: stills of the hammer for the director (NOT a gate: it draws, so it is not run with -nographics).
    //   -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridHammerStills -gridSeed N -stillDir <folder outside git>
    // On the seeded land, the switch grid.frame on, the hammer in his hand: he aims at the next square of a short wall (the ghost, and
    // a disc under each stick on the ground the piece would take), sets it, then mends a damaged piece. The camera is the game's own,
    // where it stands behind him. The words the game shows on screen are not in a still (they are drawn over the picture): they go to
    // stills.txt, line by line.
    public static partial class LoopTools
    {
        public static void GridHammerStills()
        {
            int seed = 19; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            ai = System.Array.IndexOf(args, "-stillDir"); string dir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : Path.Combine(Application.temporaryCachePath, "grid_hammer_stills");
            GateGo(GridHammerStillsRun(seed, dir), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }

        static IEnumerator GridHammerStillsRun(int seed, string dir)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            var g = Object.FindAnyObjectByType<GridBuild>(); if (!g) g = W.gameObject.AddComponent<GridBuild>();
            yield return Seconds(3f);
            Directory.CreateDirectory(dir); var notes = new List<string> { $"BUILD-1 step 3, stills of the hammer, seed {seed}, the switch grid.frame on. The builder was added to the seeded scene by the tool. He aims with the game's own look; the left mouse and the held F are the gate's presses." };
            void Shot(string name, string what) { var c = o.Valley.Camera.Cam; GridStill(c, c.transform.position, c.transform.position + c.transform.forward * 5f, Path.Combine(dir, name)); notes.Add($"{name}: {what}"); }

            // the most level place within 80 m of the start
            var home = pl.transform.position; float H(float x, float z) => gd.SurfaceHeight(x, z); Vector3 at = home; float best = float.MaxValue;
            for (float x = home.x - 80f; x <= home.x + 80f; x += 4f) for (float z = home.z - 80f; z <= home.z + 80f; z += 4f)
                {
                    if (!gd.Contains(x - 8f, z - 8f) || !gd.Contains(x + 8f, z + 8f)) continue;
                    float lo = float.MaxValue, hi = float.MinValue; for (int i = -5; i <= 5; i++) for (int j = -5; j <= 5; j++) { float h = H(x + i, z + j); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                    if (hi - lo < best) { best = hi - lo; at = new Vector3(x, H(x, z), z); }
                }
            notes.Add($"The place: ({at.x:0}, {at.z:0}), {best:0.00} m of height over 10 m, {(at - home).magnitude:0} m from the start.");
            FrameSwitchSet(true); yield return Frames(3);
            var A = g.SetSlab(at, 0f, g.slabR); yield return null;
            var k1 = new Vector2Int(-1, 0); var k2 = new Vector2Int(1, 0); var k3 = new Vector2Int(2, 0); int set = 0;
            foreach (var k in new[] { k1, k2 }) { string why = "no such square"; if (A.Cells.ContainsKey(k) && g.PieceOk(A, k, g.Foot(A, k), out why) && g.SetWall(A, k, g.Foot(A, k))) set++; else notes.Add($"square {k}: refused: {why}"); }
            Check(set == 2 && A.Cells.ContainsKey(k3), $"two wall pieces stand ({set}); the third square is there");
            if (set < 2 || !A.Cells.ContainsKey(k3)) { File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done(); yield break; }

            // the hammer into the pack and the hand
            var pack = I.Inv; if (pack.CountOf(GridBuild.HammerId) == 0) pack.Add(GridBuild.HammerId, GridBuild.HammerId);
            int hslot = -1; for (int i = 0; i < pack.Slots.Length; i++) if (!pack.Slots[i].Empty && pack.Slots[i].Id == GridBuild.HammerId) hslot = i;
            var stand = g.CellWorld(A, new Vector2(1.2f, -3.2f)); stand.y = H(stand.x, stand.z);
            pl.Place(stand + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f);
            I.Select(hslot); yield return Frames(4);
            Check(g.HammerInHand, $"the hammer is in the hand (bar place {hslot + 1})");
            // the pack down to one stick; four sticks on the ground beside him
            var kept = new List<object>(); while (pack.CountOf("stick") > 1) kept.Add(I.TakeOne("stick"));
            var side = g.CellWorld(A, new Vector2(3.2f, -2.2f));
            for (int i = 0; i < 4; i++)
            {
                var a = side + new Vector3(i * 0.22f, 0f, i * 0.1f); a.y = H(a.x, a.z) + 0.06f; var dir2 = Quaternion.Euler(0f, 20f + i * 25f, 0f) * Vector3.forward;
                var q = W.W.MakeOf("stick", 3f, 0.9f, 0f, a - dir2 * 0.45f, a + dir2 * 0.45f); W.W.Pieces.Add(q); W.PlaceAt(q, a, dir2);
            }
            g.Hold(GridBuild.Piece.Wall); yield return Seconds(1f);
            // the look needs the gate's mouse and a taken cursor (batch mode locks none): without these the looks below turned nothing, and the
            // check was green only where the camera happened to rest on the grid
            bool keysWere = GateInput.On, drivenWas = CursorGate.Driven; GateInput.Begin(); CursorGate.Driven = true; yield return Frames(3);
            var cam = o.Valley.Camera; var c3 = A.Cells[k3].At;
            yield return Seconds(4f); // the first picture was grey and without its sticks: the materials were not yet loaded
            yield return GateInput.LookAt(cam, c3 + Vector3.up * 0.1f, 1f, 240);
            yield return AimOn(cam, c3 + Vector3.up * 0.1f, "the third square"); yield return Seconds(0.6f); g.NearForget(); yield return Frames(3);
            Check(g.AimOk && g.NearMarked > 0, $"aimed at the third square: the ghost fits ({g.AimOk}; '{g.AimWhy}'), {g.NearMarked} sticks on the ground marked");
            Shot("step3_build_1_aim.png", $"the hammer in the hand, aimed at the next square: the green ghost of the wall piece, and a green disc under each stick on the ground it would take. The game's line: \"{g.BuildLine}\"");
            int near0 = g.NearCount("stick"), pk0 = pack.CountOf("stick"), placed0 = g.Placed; GridBuild.GateLeft = true; yield return Frames(4); g.NearForget(); yield return Seconds(0.6f);
            Check(g.Placed == placed0 + 1, $"left mouse set the piece ('{g.LastLine}'): sticks in the pack {pk0} -> {pack.CountOf("stick")}, on the ground near {near0} -> {g.NearCount("stick")}");
            Shot("step3_build_2_set.png", $"left mouse: the piece stands. It took {pk0 - pack.CountOf("stick")} stick from the pack and {near0 - g.NearCount("stick")} from the ground.");

            // mending: the middle piece damaged, aimed at, F held
            foreach (var x in kept) pack.Add("stick", x);
            var w = g.PieceAt(A, k2, g.Foot(A, k2)); if (!w) { Check(false, "the piece to mend is not there"); File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done(); yield break; }
            yield return GateInput.LookAt(cam, w.Mid, 1f, 240); yield return AimOn(cam, w.Mid, "the piece to mend"); yield return Seconds(0.5f);
            // the piece that takes the harm is the one under the crosshair: from behind him another piece may stand in front of the middle one
            foreach (var h in Physics.RaycastAll(Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), 30f).OrderBy(h => h.distance)) { var hw = h.collider.GetComponentInParent<GridWall>(); if (hw) { w = hw; break; } }
            w.Damage(w.MaxHp * 0.65f); yield return Seconds(0.5f);
            Check(g.MendClaims, $"aimed at the damaged piece: F is the hammer's ('{g.HealthLine}')");
            Shot("step3_mend_1_damaged.png", $"aimed at a damaged piece. The game's line: \"{g.HealthLine}\"");
            int hits0 = g.MendHits, st0 = pack.CountOf("stick"); float hp0 = w.Hp; GridBuild.GateMend = true; float tm = Time.time;
            while (w && w.Hp < w.MaxHp && Time.time - tm < 20f) yield return null;
            GridBuild.GateMend = false; yield return Seconds(0.5f);
            Check(w && w.Hp >= w.MaxHp && w.Stage == 0, $"F held: stage {(w ? w.Stage : -1)}, mended {hp0:0} -> {w.Hp:0} in {g.MendHits - hits0} hits, {st0 - pack.CountOf("stick")} sticks taken ('{g.LastMend}')");
            Shot("step3_mend_2_mended.png", $"F held for {Time.time - tm:0.0} s: mended from {hp0:0} to {w.Hp:0} health in {g.MendHits - hits0} hits; it took {st0 - pack.CountOf("stick")} sticks. The game's line: \"{g.HealthLine}\"");
            if (!keysWere) GateInput.End(); CursorGate.Driven = drivenWas; yield return Frames(2);
            // ---- for the director: a wall, a floor on it and a second wall, at the wreck's fire, on the ground a player would choose ----
            // By the builder's own calls (the rules a click goes through), not by the crosshair. 16 spots: 8 ways round the fire at 5 m and at 9 m.
            var fireAt = home; float fd = float.MaxValue; int pits = 0;
            foreach (var pit in W.W.Pits.Pits) { var pa = new Vector3(pit.At.x, 0f, pit.At.y); float d2 = Vector2.Distance(pit.At, new Vector2(home.x, home.z)); pits++; if (d2 < fd && d2 < 60f) { fd = d2; fireAt = pa; } }
            fireAt.y = H(fireAt.x, fireAt.z);
            notes.Add($"NEAR THE WRECK: tried round ({fireAt.x:0}, {fireAt.z:0}), {(fd < float.MaxValue ? $"the fire pit nearest the start, {fd:0} m from it" : $"the start itself: no fire pit within 60 m of it ({pits} pits in the world)")}.");
            int tried = 0, built = 0; var refusals = new Dictionary<string, int>(); var K0 = new Vector2Int(1, 0); var K1 = new Vector2Int(2, 0); // not the slab's own square: no piece goes there
            foreach (float ring in new[] { 5f, 9f }) for (int way = 0; way < 8; way++)
                {
                    var sp = fireAt + Quaternion.Euler(0f, way * 45f, 0f) * Vector3.forward * ring;
                    if (!gd.Contains(sp.x - 6f, sp.z - 6f) || !gd.Contains(sp.x + 6f, sp.z + 6f)) continue;
                    sp.y = H(sp.x, sp.z); tried++;
                    float lo2 = float.MaxValue, hi2 = float.MinValue; for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { float h = H(sp.x + i, sp.z + j); lo2 = Mathf.Min(lo2, h); hi2 = Mathf.Max(hi2, h); }
                    var S2 = g.SetSlab(sp, 0f, g.slabR); yield return null;
                    string why1 = "", why2 = "", whyF = ""; GridWall w1 = null, w2 = null; GridFloor fl = null;
                    int f0 = g.Foot(S2, K0); if (g.PieceOk(S2, K0, f0, out why1)) w1 = g.SetWall(S2, K0, f0);
                    if (w1) { float top = g.BaseY(S2, K0, f0 + 2); if (g.FloorOk(S2, K0, f0 + 2, top, out whyF)) fl = g.SetFloor(S2, K0, f0 + 2, top); } else whyF = "no wall under it";
                    int f1 = g.Foot(S2, K1); if (g.PieceOk(S2, K1, f1, out why2)) w2 = g.SetWall(S2, K1, f1);
                    bool all = w1 && fl && w2; if (all) built++;
                    foreach (var why in new[] { w1 ? "" : "wall: " + why1, fl ? "" : "floor: " + whyF, w2 ? "" : "second wall: " + why2 }) if (why != "") { refusals.TryGetValue(why, out int n); refusals[why] = n + 1; }
                    notes.Add($"  {ring:0} m, {way * 45} deg, at ({sp.x:0}, {sp.z:0}), {hi2 - lo2:0.00} m of height over 2 m, {S2.ValidN} of {S2.Cells.Count} squares flat: {(all ? "a wall, a floor on it and a second wall stand" : $"REFUSED: {(w1 ? "" : "wall '" + why1 + "' ")}{(fl ? "" : "floor '" + whyF + "' ")}{(w2 ? "" : "second wall '" + why2 + "'")}")}");
                }
            notes.Add($"NEAR THE WRECK, in short: {built} of {tried} spots took all three pieces. Refused: {(refusals.Count == 0 ? "nowhere" : string.Join("; ", refusals.Select(r => $"{r.Value} x {r.Key}")))}");
            Check(built > 0, $"near the wreck's fire a wall, a floor on it and a second wall can be set: {built} of {tried} spots ({string.Join("; ", refusals.Select(r => $"{r.Value} x {r.Key}"))})");
            File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes);
            Debug.Log("LOOPC GRIDSTILL notes:\n" + string.Join("\n", notes));
            Done();
        }

        // The look by numbers (GateInput.LookAt) turns the camera's yaw and pitch. The builder aims along the picture's own middle (FollowCamera.AimRay),
        // and that parts from the numbers when the camera swings aside for a thing beside him. So: steer on the real line until it passes the point.
        // It hides nothing: if the line cannot be brought onto the point, the check is red by name, since the player could not aim there either.
        static IEnumerator AimOn(GE.Survival.Core.FollowCamera cam, Vector3 at, string what)
        {
            if (!cam || cam.Settings == null) { Check(false, $"the crosshair on {what}: no camera"); yield break; }
            float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens), first = -1f, off = float.MaxValue; int frames = 0;
            for (; frames < 240; frames++)
            {
                var r = cam.AimRay; var d = at - r.origin; var f = r.direction;
                off = Vector3.Dot(f, d) <= 0f ? d.magnitude : Vector3.Cross(f, d).magnitude; if (first < 0f) first = off;
                if (off <= 0.12f) break;
                float ey = Mathf.DeltaAngle(Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                float ep = Mathf.Atan2(-d.y, Mathf.Max(0.05f, new Vector2(d.x, d.z).magnitude)) * Mathf.Rad2Deg - Mathf.Atan2(-f.y, Mathf.Max(0.05f, new Vector2(f.x, f.z).magnitude)) * Mathf.Rad2Deg;
                GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / sens, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens));
                yield return null;
            }
            Check(off <= 0.12f, $"the crosshair comes onto {what}: its line passes {off:0.00} m from it after {frames} frames of steering (the look by numbers had left it {first:0.00} m off; pitch {cam.Pitch:0} deg, cap {cam.PitchCap:0}; the gate's mouse {GateInput.On}, cursor taken {CursorGate.Locked})");
        }
    }
}
