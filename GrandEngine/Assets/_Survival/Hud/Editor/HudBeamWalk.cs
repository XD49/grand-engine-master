using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // BEAM-1, the home mouse walk of the office's beam (the Lead 2 Jan 2027), in the play world with the director's rows.
    // Needs, as Play starts: -mySwitches <his rows plus grid.beam,1>; with grid.foundation,1 too the stone block part runs, else the slab part.
    // Real (the check's virtual mouse and keyboard, read by the game's own lines): the look, the left click that sets, the right tap that opens
    // the menu, the right button held that takes down, R, W.
    // FORCED: the pick in the open menu (drawn by the old GUI, no window here); logs laid on the ground near him; sticks, stones and the hammer in
    // his pack; he is set down at each standing place; a column broken by Damage (no tool of his breaks one); the save goes to the check's own file.
    public static partial class HudGate
    {
        public static void BeamWalk()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-liftStills");
            bwDir = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
            if (bwDir != "")
                Directory.CreateDirectory(bwDir);
            bool block = Array.IndexOf(args, "-beamBlock") >= 0;
            Begin(block ? "beam_walk_block.txt" : "beam_walk_slab.txt", RunBeamWalk(block));
        }

        static string bwDir = "";
        static GridBuild.Slab bwS;
        static int bwTries;
        static readonly Dictionary<string, int> bwWords = new Dictionary<string, int>();

        static Vector2Int V2(int x, int y) => new Vector2Int(x, y);

        static void BwSwitch(string name, bool on)
        {
            var h = SheetRows.switches.Find(x => x.Name == name);
            Say(h != null, $"the switch {name} is found and put {(on ? "ON" : "OFF")}");
            h?.Set(SheetRows.StaticSwitch.One, on ? 1f : 0f);
        }

        // ---- stills: taken after every LateUpdate, where the game draws ----
        static readonly List<Action> bwDue = new List<Action>();

        struct BwLate { }

        static void BwHook()
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++)
            {
                if (loop.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.PostLateUpdate))
                    continue;
                var list = loop.subSystemList[i].subSystemList.ToList();
                list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(BwLate), updateDelegate = BwTake });
                loop.subSystemList[i].subSystemList = list.ToArray();
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop);
        }

        static void BwTake()
        {
            foreach (var a in bwDue)
                a();
            bwDue.Clear();
        }

        static IEnumerator BwShot(string name, Vector3 from, Vector3 at)
        {
            bwDue.Add(() => BwWrite(name, from, Quaternion.LookRotation(at - from, Vector3.up)));
            while (bwDue.Count > 0)
                yield return null;
        }

        static IEnumerator BwView(string name)
        {
            bwDue.Add(() => BwWrite(name, O.Valley.Camera.transform.position, O.Valley.Camera.transform.rotation));
            while (bwDue.Count > 0)
                yield return null;
            Log($"   in that still the crosshair (the middle) reads: '{fdG.BuildWord}' | '{fdG.BuildLine}'");
        }

        static void BwWrite(string name, Vector3 from, Quaternion look)
        {
            if (bwDir == "")
                return;
            var cam = O.Valley.Camera.GetComponent<Camera>();
            var tp = cam.transform;
            var p0 = tp.position;
            var r0 = tp.rotation;
            tp.SetPositionAndRotation(from, look);
            var rt = RenderTexture.GetTemporary(1600, 900, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = old;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            t.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(bwDir, name + ".png"), t.EncodeToPNG());
            Object.DestroyImmediate(t);
            tp.SetPositionAndRotation(p0, r0);
            Log($"   still: {name}.png");
        }

        static IEnumerator BwSee(string name, Vector2 from, float up, Vector2 at, float atUp)
        {
            var a = Ground(fdG.CellWorld(bwS, from)) + Vector3.up * up;
            var b = fdG.CellWorld(bwS, at);
            b.y = bwS.Level0 + atUp;
            // FORCED, for the picture only: no machines walk in it and the ghost is not drawn
            foreach (var pat in Object.FindObjectsByType<GE.Survival.CrashWatch.CrashWatchPatrol>(FindObjectsSortMode.None))
                TakeOut(pat);
            yield return Frames(2);
            bwDue.Add(() => BwNoGhost(() => BwWrite(name, a, Quaternion.LookRotation(b - a, Vector3.up))));
            while (bwDue.Count > 0)
                yield return null;
        }

        static void BwNoGhost(Action shot)
        {
            var hid = new List<Renderer>();
            foreach (var f in typeof(GridBuild).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic))
                if (f.Name.StartsWith("ghost") && f.FieldType == typeof(GameObject) && f.GetValue(fdG) is GameObject o && o)
                    hid.AddRange(o.GetComponentsInChildren<Renderer>().Where(r => r.enabled));
            foreach (var r in hid)
                r.enabled = false;
            shot();
            foreach (var r in hid)
                r.enabled = true;
        }

        // ---- his hands ----
        static IEnumerator BwStock()
        {
            if (fdBag.Inv.CountOf("stick") < 6 || fdBag.Inv.CountOf("cobble") < 6)
                FdStock();
            int have = fdG.NearCount("log");
            var me = O.Valley.Player.transform.position;
            var back = -O.Valley.Player.transform.forward;
            for (int i = have; i < 4; i++)
            {
                var at = Ground(me + back * (1.6f + 0.35f * i));
                at.y += 0.15f;
                var side = Vector3.Cross(Vector3.up, back) * 0.6f;
                var p = Wood.W.MakeOf("log", 18f, 1.2f, 0f, at - side, at + side);
                if (!Wood.W.Pieces.Contains(p))
                    Wood.W.Pieces.Add(p);
                Wood.PlaceAt(p, at, side.normalized);
            }
            fdG.NearForget();
            yield return Frames(2);
        }

        static IEnumerator BwPick(GridBuild.Piece p)
        {
            if (fdG.Holding == p)
                yield break;
            // he looks up at the sky first: on a slow frame the tap counts as a hold, and that takes down what he looks at
            var me = O.Valley.Player.transform;
            if (!fdG.MenuOpen)
                yield return GateInput.LookAt(O.Valley.Camera, me.position + me.forward * 20f + Vector3.up * 25f, 3f, 120);
            for (int i = 0; i < 3 && !fdG.MenuOpen; i++)
                yield return RightFor(2, 0);
            bool listed = GridBuild.MenuFamilies.Any(f => fdG.MenuColumn(f).Contains(p));
            bool ok = fdG.MenuPick(p);
            if (!ok)
                Say(false, $"the right tap opens the menu and {p} is picked (menu open {fdG.MenuOpen}, listed {listed})");
            yield return Frames(4);
        }

        static IEnumerator BwGo(Vector2 stand, Vector3 look, float tol = 0.3f)
        {
            var at = Ground(fdG.CellWorld(bwS, stand));
            var d = look - at;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.5);
            yield return GateInput.LookAt(O.Valley.Camera, look, tol, 200);
            yield return Frames(4);
            yield return GateInput.LookAt(O.Valley.Camera, look, tol, 60);
            yield return Frames(3);
        }

        static Vector3 BwAt(Vector2 k, float up)
        {
            var p = fdG.CellWorld(bwS, k);
            p.y = bwS.Level0 + up;
            return p;
        }

        // He stands at each of the places in turn until the crosshair is on the square he means; then the left click.
        // want: shall it go. shot: a still of his view before the click. way: the beam's way, 9 = not asked.
        static bool bwWent;
        // the hint line as he reads it just before the click
        static string bwLine = "";

        static IEnumerator BwSet(string what, GridBuild.Piece p, Vector2Int k, Vector3 look, bool want, string shot, int axis, int way, params Vector2[] stands)
        {
            var g = fdG;
            yield return BwPick(p);
            int tries = 0;
            bool on = false;
            foreach (var st in stands)
            {
                yield return BwGo(st, look);
                yield return BwStock();
                yield return Frames(3);
                tries++;
                on = g.AimK == k && (axis < 0 || (g.AimBeamAxis == axis && g.AimBeamWay == way));
                if (on && (g.AimOk || !want))
                    break;
                Log($"      from ({st.x:0.0}, {st.y:0.0}) the crosshair gives square {g.AimK}{(axis < 0 ? "" : $", axis {g.AimBeamAxis} way {g.AimBeamWay}")}, {(g.AimOk ? "green" : $"'{g.AimWhy}'")} (meant {k})");
            }
            bwTries += tries;
            bool green = g.AimOk;
            string why = g.AimWhy;
            bwLine = g.BuildLine;
            bool ghost = GridBuild.IsFramePiece(p) ? g.GhostBeam : GridBuild.IsColumn(p) ? g.GhostColumn : true;
            if (shot != "")
                yield return BwView(shot);
            int placed = g.Placed;
            int refused = g.Refused;
            string len = p == GridBuild.Piece.Beam && green ? $" {g.AimBeamLen} m" : "";
            yield return GateInput.Click();
            yield return Frames(3);
            bwWent = g.Placed == placed + 1;
            if (!bwWent)
            {
                string key = System.Text.RegularExpressions.Regex.Replace(g.LastLine ?? "", @"\d+(\.\d+)?", "#");
                bwWords.TryGetValue(key, out int n);
                bwWords[key] = n + 1;
            }
            Say(bwWent == want && on, $"{what}: {(bwWent ? "SET" + len : g.Refused > refused ? $"REFUSED '{g.LastLine}'" : "the click did nothing")} (square {k}, hit {on}, ghost {(ghost ? green ? "green" : "red" : "none")}{(green == bwWent ? "" : " THE GHOST LIED")}, {tries} standing place(s))");
        }

        static GridWall BwCol(Vector2Int k) => bwS.Walls.FirstOrDefault(w => w && w.K == k && w.Blocking);

        static IEnumerator BwColumn(Vector2Int k, GridBuild.Piece p = GridBuild.Piece.ColumnTall)
        {
            var at = Ground(fdG.CellWorld(bwS, (Vector2)k));
            if (bwS.Found && fdG.BlockOn(bwS, k))
                at.y = fdG.BaseY(bwS, k, fdG.Foot(bwS, k)) + 0.02f;
            yield return BwSet($"a column at {k}", p, k, at, true, "", -1, 9, (Vector2)k + new Vector2(0.3f, -2.6f), (Vector2)k + new Vector2(0.3f, 2.6f), (Vector2)k + new Vector2(-2.4f, -1f), (Vector2)k + new Vector2(2.4f, 1f));
        }

        static float BwTop(Vector2Int k)
        {
            var c = BwCol(k);
            return c ? fdG.BaseY(bwS, k, c.Level + 2) - bwS.Level0 : 2f;
        }

        // the first beam: he stands behind the column and looks the way it shall run
        static IEnumerator BwFirst(string what, Vector2Int k, int a, int d, bool want, string shot = "")
        {
            var run = a == 0 ? new Vector2(d, 0f) : new Vector2(0f, d);
            var side = new Vector2(run.y, run.x);
            float up = BwTop(k) * 0.6f;
            yield return BwSet(what, GridBuild.Piece.Beam, k, BwAt(k, up), want, shot, a, d, (Vector2)k - run * 2.6f + side * 0.4f, (Vector2)k - run * 2.6f - side * 0.4f, (Vector2)k - run * 3.6f + side * 0.9f);
        }

        // the next beam: he stands at the side of the row and aims at the end of the last one
        static IEnumerator BwNext(string what, Vector2Int end, int a, int d, float top, bool want, string shot = "")
        {
            var run = a == 0 ? V2(d, 0) : V2(0, d);
            var side = a == 0 ? new Vector2(0f, 1f) : new Vector2(1f, 0f);
            yield return BwSet(what, GridBuild.Piece.Beam, end + run, BwAt((Vector2)end + (Vector2)run * 0.2f, top - 0.12f), want, shot, a, d, (Vector2)end - side * 2.6f, (Vector2)end + side * 2.6f, (Vector2)end - side * 3.6f - (Vector2)run, (Vector2)end - side * 4f + (Vector2)run);
        }

        static IEnumerator BwBrace(string what, Vector2Int foot, int a, int d, float top, bool want, string shot = "")
        {
            var run = a == 0 ? V2(d, 0) : V2(0, d);
            var side = a == 0 ? new Vector2(0f, 1f) : new Vector2(1f, 0f);
            var k = (Vector2)(foot + run);
            yield return BwSet(what, GridBuild.Piece.Brace, foot, BwAt(k, top - 0.12f), want, shot, a, d, k - side * 2.6f - (Vector2)run * 1.2f, k + side * 2.6f - (Vector2)run * 1.2f, k - side * 3.4f - (Vector2)run * 0.4f);
        }

        static IEnumerator BwFloorOn(string what, Vector2Int k, float top, bool want, string shot = "")
        {
            yield return BwSet(what, GridBuild.Piece.Floor, k, BwAt(k, top - 0.1f), want, shot, -1, 9, (Vector2)k + new Vector2(0f, -2.6f), (Vector2)k + new Vector2(0f, 2.6f), (Vector2)k + new Vector2(0.4f, -3.6f));
        }

        static IEnumerator BwFloorBeside(string what, Vector2Int k, float top, bool want, string shot = "")
        {
            yield return BwSet(what, GridBuild.Piece.Floor, k, BwAt(k, top), want, shot, -1, 9, (Vector2)k + new Vector2(0f, 2f), (Vector2)k + new Vector2(0.3f, 2.8f), (Vector2)k + new Vector2(0f, 1.3f), (Vector2)k + new Vector2(1.6f, 1.6f), (Vector2)k + new Vector2(-1.6f, 1.6f));
        }

        // the way round when a row does not go on past its 1 m beam: that one taken down, 2 m laid in its place
        static IEnumerator BwRound1(string what, Vector2Int end, float top)
        {
            var one = (Vector2)end + new Vector2(1f, 0f);
            yield return BwHold($"{what}: the 1 m beam taken away", one + new Vector2(0.2f, -2.6f), BwAt(one, top - 0.1f), true);
            yield return BwNext($"{what}: 2 m in its place", end, 0, 1, top, true);
        }

        // the right button held, on what the look meets
        static IEnumerator BwHold(string what, Vector2 stand, Vector3 look, bool want)
        {
            var g = fdG;
            yield return BwGo(stand, look);
            int removed = g.Removed;
            yield return RightFor(0, 0.8);
            yield return Frames(4);
            if (g.MenuOpen)
                yield return GateInput.Tap(Key.Escape);
            Say(g.Removed == removed + (want ? 1 : 0), $"{what}: right held: {(g.Removed > removed ? "taken down" : "not taken")}; he reads '{g.LastLine}'");
        }

        static (int beams, int braces, int walls, int floors, int blocks) BwCount()
        {
            int b = 0, r = 0, w = 0, f = 0, k = 0;
            foreach (var s in fdG.Slabs)
            {
                b += fdG.BeamsOf(s).Count(x => !x.Brace);
                r += fdG.BeamsOf(s).Count(x => x.Brace);
                w += s.Walls.Count(x => x && x.Blocking);
                f += s.Floors.Count(x => x && x.Standing);
                k += s.Cells.Values.Count(c => c.Block);
            }
            return (b, r, w, f, k);
        }

        static string BwList() => string.Join(" ", fdG.Slabs.SelectMany(s => fdG.BeamsOf(s)).Select(b => $"{(b.Brace ? "brace" : "beam")}{b.K0}a{b.A}d{b.D}k{b.K}").OrderBy(x => x));

        // ---- the save, on and off ----
        static IEnumerator BwSaves(string tag)
        {
            Log("--- 6. save with the switch ON, load ON, load OFF, save OFF, load ON (the check's own file, the game's own save and load calls)");
            string path = Path.Combine(Path.GetTempPath(), "beam_walk_" + tag + ".sav");
            var at = bwS.At;
            var c0 = BwCount();
            string l0 = BwList();
            Log($"   the pieces: {l0}");
            Log($"   before: {c0}; said '{O.SaveDebug(path)}'");
            foreach (bool on in new[] { true, false })
            {
                BwSwitch("grid.beam", on);
                string said = O.LoadDebug(path);
                yield return Kept(4);
                var c1 = BwCount();
                Say(c1.Equals(c0) && BwList() == l0, $"load with grid.beam {(on ? "ON" : "OFF")} ('{said}'): beams, braces, walls, floors, blocks {c0} -> {c1}, every beam and brace on its own squares {BwList() == l0}{(BwList() == l0 ? "" : "; LOST: " + string.Join(" ", l0.Split(' ').Except(BwList().Split(' '))))}");
                bwS = fdG.Slabs.OrderBy(s => (Flat3(s.At) - Flat3(at)).sqrMagnitude).First();
            }
            string path2 = path + "2";
            O.SaveDebug(path2);
            BwSwitch("grid.beam", true);
            O.LoadDebug(path2);
            yield return Kept(4);
            var c2 = BwCount();
            Say(c2.Equals(c0) && BwList() == l0, $"saved again with it OFF and loaded with it ON: {c0} -> {c2}");
            bwS = fdG.Slabs.OrderBy(s => (Flat3(s.At) - Flat3(at)).sqrMagnitude).First();
            File.Delete(path);
            File.Delete(path2);
        }

        // ---- where the crosshair reads from any side ----
        static IEnumerator BwRound(string what, GridBuild.Piece p, Vector2 target, float up, string shot)
        {
            yield return BwPick(p);
            var g = fdG;
            int green = 0, all = 0;
            var words = new Dictionary<string, int>();
            foreach (float r in new[] { 1.5f, 3f, 5f, 7.5f })
                for (int i = 0; i < 8; i++)
                {
                    float a = (i * 45f + 20f) * Mathf.Deg2Rad;
                    var st = target + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                    yield return BwGo(st, BwAt(target, up), 0.5f);
                    all++;
                    string w = g.AimOk ? "green" : g.AimWhy == "" ? "no ghost and no words" : g.AimWhy;
                    if (g.AimOk)
                        green++;
                    FdCount(words, $"{r:0.0} m: {w}");
                    if (shot != "" && i == 1 && r == 3f)
                        yield return BwView(shot);
                }
            Log($"   ODD ANGLES {what}: green from {green} of {all} places; {string.Join("; ", words.Select(x => $"{x.Value} x {x.Key}"))}");
        }

        static IEnumerator BwWalkUnder(string what, Vector2 from, Vector2 to, float top)
        {
            var a = Ground(fdG.CellWorld(bwS, from));
            var b = Ground(fdG.CellWorld(bwS, to));
            var mid = Ground((a + b) * 0.5f);
            float yaw = Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;
            O.Move.Place(a, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.8);
            float t = Time.time;
            yield return GateInput.WalkTo(O.Valley.Camera, O.Valley.Player.transform, b, 0.5f, 8f);
            float left = (Flat3(O.Valley.Player.transform.position) - Flat3(b)).magnitude;
            Log($"   WALK UNDER {what}: the beam's underside is {bwS.Level0 + top - GridBeam.Deep - mid.y:0.00} m over the snow there; he {(left < 0.8f ? $"walks through in {Time.time - t:0.0} s" : $"IS STOPPED {left:0.0} m short")}");
        }

        static IEnumerator BwPlaceSlab(Vector3 at, GridBuild.Piece p)
        {
            var g = fdG;
            yield return BwPick(p);
            var st = Ground(at - Vector3.forward * 3f);
            O.Move.Place(st, 0f);
            O.Valley.Camera.ResetView(0f);
            FdStock();
            yield return Kept(1);
            yield return GateInput.LookAt(O.Valley.Camera, Ground(at), 0.3f, 240);
            yield return Frames(5);
            int n = g.Slabs.Count;
            string why = g.AimWhy;
            yield return GateInput.Click();
            yield return Kept(1);
            bwS = g.Slabs.Count > n ? g.Slabs[g.Slabs.Count - 1] : null;
            Say(bwS != null, $"{p} set by the left click at ({at.x:0}, {at.z:0}){(bwS == null ? $": '{why}' / '{g.LastLine}'" : "")}");
        }

        static float BwRelief(Vector3 p, float half)
        {
            float lo = float.MaxValue, hi = float.MinValue, deep = 0f;
            var gd = O.Valley.Ground;
            for (float x = -half; x <= half; x += 2f)
                for (float z = -half; z <= half; z += 2f)
                {
                    float h = FdH(p.x + x, p.z + z);
                    lo = Mathf.Min(lo, h);
                    hi = Mathf.Max(hi, h);
                    deep = Mathf.Max(deep, h - gd.GroundHeight(p.x + x, p.z + z));
                }
            return hi - lo + deep;
        }

        static bool BwClear(Vector3 p, float half)
        {
            for (float x = -half; x <= half; x += 1f)
                for (float z = -half; z <= half; z += 1f)
                {
                    var q = Ground(p + new Vector3(x, 0f, z));
                    if (fdG.WorldThingIn(q + Vector3.up * 1.3f, new Vector3(0.5f, 1.2f, 0.5f), 0f) != "")
                        return false;
                }
            return true;
        }

        static IEnumerable<Vector3> BwSpots(float half, int most)
        {
            var l = new List<(float e, Vector3 p)>();
            for (float x = -150f; x <= 150f; x += 6f)
                for (float z = -150f; z <= 150f; z += 6f)
                {
                    var p = forestHe + new Vector3(x, 0f, z);
                    if (new Vector2(x, z).magnitude > 15f)
                        l.Add((BwRelief(p, half), Ground(p)));
                }
            return l.OrderBy(x => x.e).Where(x => BwClear(x.p, half)).Select(x => x.p).Take(most);
        }

        static IEnumerator RunBeamWalk(bool block)
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && GridBuild.BeamOn && GridBuild.FoundOn == block, $"grid.frame {GridBuild.FrameOn}, grid.beam {GridBuild.BeamOn}, grid.foundation {GridBuild.FoundOn} (wanted {block})");
            if (!g || !fdBag || !GridBuild.BeamOn || GridBuild.FoundOn != block)
                yield break;
            yield return ForestCalm();
            BwHook();
            GridBuild.GateLocked = true;
            FdStock();
            var inv = fdBag.Inv;
            if (inv.CountOf(GridBuild.HammerId) == 0)
                inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            if (inv.Selected != hs)
                yield return GateInput.Tap(GateInput.Digit(hs));
            yield return Kept(1);
            Say(g.HammerInHand, $"the hammer is in the hand (place {hs + 1})");
            yield return block ? BwBlocks() : BwRows();
            Log($"WORDS of the refusals: {string.Join("; ", bwWords.Select(x => $"{x.Value} x '{x.Key}'"))}");
            Say(errors.Count == err0, $"no error was logged during the walk ({errors.Count - err0}){(errors.Count > err0 ? ": " + errors[err0] : "")}");
        }

        // ---- on a stone slab, the office's rows ----
        static IEnumerator BwRows()
        {
            var g = fdG;
            var need = new[] { V2(-5, -4), V2(-4, -1), V2(4, -1), V2(-4, 2), V2(-4, 5) };
            var site = Vector3.zero;
            bool found = false;
            foreach (var p in BwSpots(8f, 25))
            {
                var t = g.SetSlab(p, 0f, g.bigSlabR);
                yield return Frames(2);
                found = need.All(k => g.ColumnOk(t, k, GridBuild.Piece.ColumnTall, out _, out _, out _));
                g.ClearBuilds();
                yield return Frames(2);
                if (!found)
                    continue;
                site = p;
                break;
            }
            Say(found, $"a level open place for the rows: ({site.x:0}, {site.z:0}), up and down plus snow {BwRelief(site, 8f):0.0} m");
            if (!found)
                yield break;
            yield return BwPlaceSlab(site, GridBuild.Piece.BigSlab);
            if (bwS == null)
                yield break;

            Log("--- 1. a bare beam: 4 m, the next refused");
            var ka = V2(-5, -4);
            yield return BwColumn(ka);
            float ta = BwTop(ka);
            yield return BwPick(GridBuild.Piece.Stair);
            string stair = g.BuildLine;
            yield return BwFirst("the first beam on the column", ka, 0, 1, true, "1a_ghost_of_the_first_beam");
            Log($"   the hint line with a beam held, aimed at the column: '{bwLine}'");
            Say(bwLine.Contains("R: turn") == stair.Contains("R: turn"), $"the hint line says 'R: turn' for the beam as it does for the stair (stair {stair.Contains("R: turn")}, beam {bwLine.Contains("R: turn")})");
            yield return BwNext("the second beam", V2(-4, -4), 0, 1, ta, true);
            yield return BwNext("the third beam (squares 5 and 6 m out)", V2(-2, -4), 0, 1, ta, false, "1b_third_beam_refused");
            yield return BwWalkUnder("row A, a 2 m column", new Vector2(-3f, -7f), new Vector2(-3f, -2f), ta);

            Log("--- a second beam from the same column at a right angle (a corner of a room)");
            yield return BwFirst("a beam off the same column at a right angle", ka, 1, 1, true, "1c_right_angle_at_one_column");

            Log("--- 2. floors on and beside the beam");
            yield return BwFloorOn("a floor on the beam", V2(-3, -4), ta, true);
            yield return BwFloorBeside("a floor 1 square beside", V2(-3, -3), ta, true);
            yield return BwFloorBeside("a floor 2 squares beside", V2(-3, -2), ta, false, "2a_floor_two_beside_refused");
            yield return BwSee("2b_floors_on_and_beside", new Vector2(-1f, -8f), 2.6f, new Vector2(-3.5f, -4f), 1.4f);

            Log("--- a brace under this row, begun at the column as a player would");
            yield return BwBrace("a knee brace from the column", ka, 0, 1, ta, true);
            yield return BwNext("with the brace, a third beam (1 m)", V2(-2, -4), 0, 1, ta, true, "4z_brace_carries_one_metre_more");
            yield return BwNext("with the brace, a fourth", V2(-1, -4), 0, 1, ta, false);

            Log("--- 3. 8 m between two columns: first as a player would, from each column towards the other");
            var kl = V2(-4, -1);
            var kr = V2(4, -1);
            yield return BwColumn(kl);
            yield return BwColumn(kr);
            float tb = BwTop(kl);
            Say(Mathf.Abs(BwTop(kr) - tb) < 0.01f, $"both tops at one height ({tb:0.00}, {BwTop(kr):0.00})");
            yield return BwRound("a beam held, the crosshair on a column", GridBuild.Piece.Beam, kr, tb * 0.6f, "0_ghost_from_an_odd_side");
            yield return BwFirst("left column, towards the right", kl, 0, 1, true);
            yield return BwNext("left, the second", V2(-3, -1), 0, 1, tb, true);
            yield return BwNext("left alone, the third", V2(-1, -1), 0, 1, tb, false);
            yield return BwFirst("right column, towards the left", kr, 0, -1, true);
            yield return BwNext("right, the second", V2(3, -1), 0, -1, tb, true);
            yield return BwNext("the last 1 m in the middle, from the left", V2(-1, -1), 0, 1, tb, true, "3a_one_metre_left_open");
            bool closed = bwWent;
            yield return BwSee("3b_bridge_the_natural_way", new Vector2(1f, -6f), 2.4f, new Vector2(0f, -1f), 1.6f);
            yield return BwRound("a beam held, the crosshair on a beam's end", GridBuild.Piece.Beam, new Vector2(1f, -1f), tb - 0.12f, "");
            if (!closed)
            {
                yield return BwHold("the right inner beam", new Vector2(1.5f, 1.6f), BwAt(new Vector2(1.5f, -1f), tb - 0.12f), true);
                yield return BwHold("the right outer beam", new Vector2(3f, 1.6f), BwAt(new Vector2(3.1f, -1f), tb - 0.12f), true);
                Log("--- 3. again the office's way: the right row begins 1 square outside the column");
                yield return BwFirst("right column, a beam outwards", kr, 0, 1, true);
                yield return BwNext("right, inwards", kr, 0, -1, tb, true);
                yield return BwNext("the middle beam closes it", V2(2, -1), 0, -1, tb, true);
            }
            yield return BwSee("3c_bridge_8m_whole", new Vector2(1f, -6f), 2.4f, new Vector2(0f, -1f), 1.6f);
            yield return BwFloorOn("a floor in the middle of the bridge", V2(0, -1), tb, true);

            Log("--- 4. one knee brace: 5 m; set one square out: 6 m");
            var kc = V2(-4, 2);
            yield return BwColumn(kc);
            float tc = BwTop(kc);
            yield return BwFirst("a beam one square behind the column", kc, 0, -1, true);
            yield return BwNext("the row forward", kc, 0, 1, tc, true);
            yield return BwNext("no brace: the last 1 m of the bare row", V2(-2, 2), 0, 1, tc, true);
            yield return BwNext("no brace: 1 m more", V2(-1, 2), 0, 1, tc, false);
            yield return BwBrace("the knee brace", kc, 0, 1, tc, true, "4a_brace_ghost");
            yield return BwNext("one brace: 1 m more, 5 m in all", V2(-1, 2), 0, 1, tc, true);
            if (!bwWent)
                yield return BwRound1("one brace", V2(-2, 2), tc);
            yield return BwNext("one brace: 6 m", V2(0, 2), 0, 1, tc, false);
            var kd = V2(-4, 5);
            yield return BwColumn(kd);
            float td = BwTop(kd);
            yield return BwFirst("row D, the first beam", kd, 0, 1, true);
            yield return BwNext("row D, the second", V2(-3, 5), 0, 1, td, true);
            yield return BwNext("row D, no brace: 6 m", V2(-1, 5), 0, 1, td, false);
            yield return BwPick(GridBuild.Piece.Brace);
            yield return BwGo(new Vector2(-3.4f, 2.9f), BwAt(new Vector2(-2f, 5f), td - 0.12f));
            var f0 = g.AimK;
            int w0 = g.AimBeamWay;
            yield return GateInput.Tap(Key.R);
            yield return Frames(4);
            Say(g.AimBeamWay == -w0 && g.AimK != f0, $"R puts the brace on the other side (foot {f0} way {w0} -> foot {g.AimK} way {g.AimBeamWay})");
            yield return GateInput.Tap(Key.R);
            yield return Frames(4);
            Say(g.AimK == f0 && g.AimBeamWay == w0, "R again puts the brace back on the first side");
            yield return BwBrace("row D, the brace 1 square out, its foot on the ground", V2(-3, 5), 0, 1, td, true, "4b_brace_on_the_ground_ghost");
            yield return BwNext("row D, the brace 1 square out: 6 m", V2(-1, 5), 0, 1, td, true);
            yield return BwSee("4c_rows_with_braces", new Vector2(0f, 8.5f), 2.4f, new Vector2(-2f, 3.5f), 1.2f);

            Log("--- a beam onto a wall piece");
            var kw = V2(4, 3);
            yield return BwSet("a wall piece on the ground", GridBuild.Piece.Wall, kw, Ground(g.CellWorld(bwS, (Vector2)kw)), true, "", -1, 9, (Vector2)kw + new Vector2(0f, -2.6f), (Vector2)kw + new Vector2(-2.4f, 1f));
            if (BwCol(kw))
            {
                // two R on the brace: are they still on the beam?
                yield return BwPick(GridBuild.Piece.Beam);
                yield return BwGo((Vector2)kw + new Vector2(0.4f, -2.6f), BwAt(kw, BwTop(kw) * 0.6f));
                bool straight = g.AimBeamAxis == 1 && g.AimBeamWay == 1;
                Say(straight, $"after R, R on a brace the next beam runs the way he looks (axis {g.AimBeamAxis} way {g.AimBeamWay}, he looks along axis 1 way 1)");
                if (!straight)
                    for (int i = 0; i < 2; i++)
                    {
                        yield return GateInput.Tap(Key.R);
                        yield return Frames(4);
                    }
                yield return BwFirst("a beam on the wall piece", kw, 1, 1, true, "0_beam_on_a_wall_ghost");
                yield return BwSee("0_beam_on_a_wall", new Vector2(7.5f, 1.5f), 2f, new Vector2(4f, 4f), 0.7f);
            }

            yield return BwSaves("slab");

            Log("--- 5. a column goes: its beams and floors fall, the held ones stay");
            yield return BwHold("row A's brace while it carries the 1 m beam", new Vector2(-3.6f, -6.4f), BwAt(new Vector2(-4.38f, -4f), ta - 0.62f), false);
            yield return BwHold("row A's 1 m beam", new Vector2(-0.8f, -6.6f), BwAt(new Vector2(-1f, -4f), ta - 0.1f), true);
            yield return BwHold("row A's brace (its foot stands on the ground and would hold the row)", new Vector2(-3.6f, -6.4f), BwAt(new Vector2(-4.38f, -4f), ta - 0.62f), true);
            var all = BwCount();
            yield return BwSee("5a_before", new Vector2(4f, -9.5f), 4.2f, new Vector2(-1f, -1.5f), 1f);
            int fell = g.BeamsFallen;
            int braces = g.BracesFallen;
            BwCol(ka).Damage(99999f);
            yield return Kept(0.5);
            string said = g.LastLine;
            yield return Kept(5);
            var one = BwCount();
            Log($"   FORCED break of row A's column: {g.BeamsFallen - fell} beams and {g.BracesFallen - braces} braces fell, {all.floors - one.floors} floors; he reads '{said}'; counts {all} -> {one}");
            Say(!g.BeamsOf(bwS).Any(b => b.K0.y == -4) && !bwS.Floors.Any(f => f && f.Standing && f.K.y <= -2), "nothing of row A hangs in the air");
            Say(g.BeamsOf(bwS).Count(b => b.K0.y == -1) == 5, "the bridge beside it did not lose a beam");
            int bridge = g.BeamsOf(bwS).Count(b => b.K0.y == -1);
            fell = g.BeamsFallen;
            yield return BwHold("the bridge's right column, by hand with beams on it: the first time warns", new Vector2(4.4f, -3.6f), BwAt(kr, tb * 0.5f), false);
            Say(g.LastLine.Contains("carries"), $"the warning says what it carries ('{g.LastLine}')");
            yield return Kept(6);
            yield return BwHold("the same column more than 5 s later warns again", new Vector2(4.4f, -3.6f), BwAt(kr, tb * 0.5f), false);
            int back = g.TakenBack;
            yield return RightFor(0, 0.8);
            yield return Frames(4);
            Say(!BwCol(kr), $"held again at once: the column is taken ('{g.LastLine}')");
            yield return Kept(1);
            Log($"   {g.TakenBack - back} logs came back (a column 2 m cost 2 logs)");
            yield return Kept(5);
            Log($"   taking that column by hand dropped {g.BeamsFallen - fell} of the bridge's {bridge} beams; the left part keeps {g.BeamsOf(bwS).Count(b => b.K0.y == -1)}");
            Say(g.BeamsOf(bwS).Count(b => b.K0.y == -1) >= 2, "the left part of the bridge still stands");
            yield return BwSee("5b_after", new Vector2(4f, -9.5f), 4.2f, new Vector2(-1f, -1.5f), 1f);
            yield return BwSlope(false);
        }

        static IEnumerator BwStep(string what, Vector2Int k)
        {
            yield return Kept(1);
            int slabs = fdG.Slabs.Count;
            yield return BwSet(what, GridBuild.Piece.Slab, k, Ground(fdG.CellWorld(bwS, (Vector2)k)), true, "", -1, 9, (Vector2)k + new Vector2(0f, -2.6f), (Vector2)k + new Vector2(0f, 2.6f));
            if (fdG.Slabs.Count > slabs)
                Log("   THAT BLOCK BEGAN A BUILD OF ITS OWN");
        }

        // ---- on stone blocks, the rule the director plays with ----
        static IEnumerator BwBlocks()
        {
            var g = fdG;
            var site = BwSpots(6f, 1).First();
            yield return BwPlaceSlab(site, GridBuild.Piece.Slab);
            if (bwS == null)
                yield break;
            var k0 = V2(0, 0);
            yield return BwColumn(k0);
            float t = BwTop(k0);
            Log("--- 1. bare beams off a column on a stone block");
            yield return BwFirst("the first beam", k0, 0, 1, true, "b1a_ghost");
            yield return BwNext("the second beam", V2(1, 0), 0, 1, t, true);
            yield return BwNext("the third beam", V2(3, 0), 0, 1, t, false, "b1b_refused");
            yield return BwWalkUnder("a 2 m column on a block", new Vector2(2.5f, -3f), new Vector2(2.5f, 2.5f), t);
            Log("--- 2. floors: first at the far end of the beam, 3 squares from the block");
            yield return BwFloorOn("a floor on the beam's far end, no floor nearer", V2(3, 0), t, true, "b2a_floor_on_the_far_end");
            if (!bwWent)
            {
                yield return BwFloorOn("a floor on the beam 2 squares out", V2(2, 0), t, true);
                yield return Kept(1);
                yield return BwFloorOn("then the far end", V2(3, 0), t, true);
            }
            yield return Kept(1);
            yield return BwFloorOn("a floor on the beam 2 squares out, beside the first", V2(2, 0), t, true);
            yield return Kept(1);
            yield return BwFloorBeside("a floor 1 square beside", V2(2, 1), t, true);
            yield return Kept(1);
            yield return BwFloorBeside("a floor 2 squares beside", V2(2, 2), t, false, "b2b_two_beside_refused");
            yield return BwSee("b2c_floors", new Vector2(5f, -4.5f), 2.6f, new Vector2(2f, 0f), 1.4f);
            Log("--- 4. the knee brace from the column");
            yield return BwBrace("the knee brace", k0, 0, 1, t, true, "b4a_brace_ghost");
            yield return BwNext("a third beam with the brace", V2(3, 0), 0, 1, t, true);
            Log("--- a beam onto the top of a stone block");
            var kb = V2(0, -2);
            yield return BwSet("a second stone block", GridBuild.Piece.Slab, kb, Ground(g.CellWorld(bwS, (Vector2)kb)), true, "", -1, 9, (Vector2)kb + new Vector2(0f, -2.6f), (Vector2)kb + new Vector2(-2.4f, 0f));
            if (bwWent)
            {
                var top = g.CellWorld(bwS, (Vector2)kb);
                top.y = g.BaseY(bwS, kb, g.Foot(bwS, kb)) + 0.01f;
                yield return BwSet("a beam on the block's top", GridBuild.Piece.Beam, kb, top, true, "b0_beam_on_a_block_ghost", 1, -1, (Vector2)kb + new Vector2(0.5f, 1.5f), (Vector2)kb + new Vector2(-0.6f, 1.6f), (Vector2)kb + new Vector2(0.9f, 2.4f));
                foreach (var q in new[] { kb, kb + V2(0, -1) })
                {
                    var w = g.CellWorld(bwS, (Vector2)q);
                    Log($"   beam on the block, square {q}: the beam's top {g.BaseY(bwS, kb, g.BeamsOf(bwS).Last(b => !b.Brace).K) - FdH(w.x, w.z):0.00} m over the snow, {g.BaseY(bwS, kb, g.BeamsOf(bwS).Last(b => !b.Brace).K) - O.Valley.Ground.GroundHeight(w.x, w.z):0.00} m over the earth, {g.BaseY(bwS, kb, g.BeamsOf(bwS).Last(b => !b.Brace).K) - g.BaseY(bwS, kb, g.Foot(bwS, kb)):0.00} m over the block's top");
                }
                yield return BwSee("b0_beam_on_a_block", new Vector2(3.5f, -4.5f), 1.5f, new Vector2(0f, -2.5f), 0.1f);
            }
            Log("--- 3. 8 m between two columns on blocks: a block 8 m away first");
            var far = V2(-8, 0);
            for (int x = -2; x >= -8; x -= 2)
                yield return BwStep($"a stepping block at {x}", V2(x, 0));
            if (g.BlockOn(bwS, far))
            {
                yield return Kept(1);
                yield return BwColumn(far);
                float t2 = BwTop(far);
                Say(Mathf.Abs(t2 - t) < 0.01f, $"both tops at one height ({t:0.00}, {t2:0.00})");
                yield return BwNext("from the first column's row, backwards over the column", k0, 0, -1, t, true);
                yield return BwNext("the last 1 m backwards, no far row yet", V2(-2, 0), 0, -1, t, true);
                yield return BwFirst("the far column, towards the first", far, 0, 1, true);
                yield return BwNext("the far row's second beam", V2(-7, 0), 0, 1, t2, true);
                yield return BwNext("the last beam closes the 8 m", V2(-5, 0), 0, 1, t2, true);
            }
            yield return BwSee("b3b_bridge", new Vector2(-3.5f, -7f), 2.6f, new Vector2(-4f, 0f), 1.5f);
            Log("--- 4. one brace on blocks: 5 m (a 2 m column), 6 m (a 1 m column, the brace's foot on the ground)");
            yield return BwStep("a block for row C", V2(0, 2));
            yield return BwStep("a block for row C", V2(0, 4));
            var kc = V2(0, 4);
            yield return BwColumn(kc);
            float tc = BwTop(kc);
            yield return BwFirst("row C, one square behind", kc, 0, -1, true);
            yield return BwNext("row C, forward", kc, 0, 1, tc, true);
            yield return BwNext("row C, no brace: the last 1 m of the bare row", V2(2, 4), 0, 1, tc, true);
            yield return BwNext("row C, no brace: 1 m more", V2(3, 4), 0, 1, tc, false);
            yield return BwBrace("row C, the knee brace", kc, 0, 1, tc, true);
            yield return BwNext("row C, one brace: 1 m more, 5 m in all", V2(3, 4), 0, 1, tc, true);
            if (!bwWent)
                yield return BwRound1("row C, one brace", V2(2, 4), tc);
            yield return BwStep("a block for row D", V2(0, 6));
            var kd = V2(0, 6);
            yield return BwColumn(kd, GridBuild.Piece.Column);
            float td = BwTop(kd);
            yield return BwFirst("row D, the first beam", kd, 0, 1, true);
            yield return BwNext("row D, the second", V2(1, 6), 0, 1, td, true);
            yield return BwBrace("row D, the brace 1 square out", V2(1, 6), 0, 1, td, true);
            yield return BwNext("row D, one brace: 6 m", V2(3, 6), 0, 1, td, true);
            yield return BwSee("b4b_rows_with_braces", new Vector2(3f, 11f), 2.6f, new Vector2(2f, 4f), 1.2f);
            yield return BwSaves("block");
            Log("--- 5. the first column broken");
            var c0 = BwCount();
            BwCol(k0).Damage(99999f);
            yield return Kept(0.5);
            string said = g.LastLine;
            yield return Kept(5);
            Log($"   he reads '{said}'; counts {c0} -> {BwCount()}; left: {BwList()}");
            yield return BwSee("b5_after", new Vector2(-3.5f, -7f), 2.6f, new Vector2(-1f, 0f), 1.2f);
            yield return BwSlope(true);
        }

        // ---- on a slope: a row up the hill and a row down it ----
        static IEnumerator BwSlope(bool block)
        {
            var g = fdG;
            Log("--- on a slope");
            Vector3 at = default;
            float best = float.MaxValue;
            for (float x = -150f; x <= 150f; x += 6f)
                for (float z = -150f; z <= 150f; z += 6f)
                {
                    var p = Ground(forestHe + new Vector3(x, 0f, z));
                    if (g.Slabs.Any(o => (Flat3(o.At) - Flat3(p)).magnitude < 20f))
                        continue;
                    float e = Mathf.Abs(FdDeg(p) - 17f) + 0.4f * (Mathf.Abs(FdDeg(p + Vector3.right * 4f) - 17f) + Mathf.Abs(FdDeg(p - Vector3.right * 4f) - 17f) + Mathf.Abs(FdDeg(p + Vector3.forward * 4f) - 17f));
                    if (e < best && BwClear(p, 5f))
                    {
                        best = e;
                        at = p;
                    }
                }
            Log($"   the slope at ({at.x:0}, {at.z:0}): {FdDeg(at):0} degrees");
            yield return BwPlaceSlab(at, GridBuild.Piece.Slab);
            if (bwS == null)
                yield break;
            // the grid's axis that runs most up the hill
            float Hi(Vector2 k) { var w = g.CellWorld(bwS, k); return FdH(w.x, w.z); }
            float gx = Hi(new Vector2(3f, 0f)) - Hi(new Vector2(-3f, 0f));
            float gy = Hi(new Vector2(0f, 3f)) - Hi(new Vector2(0f, -3f));
            int a = Mathf.Abs(gx) > Mathf.Abs(gy) ? 0 : 1;
            int d = (a == 0 ? gx : gy) > 0f ? 1 : -1;
            var run = a == 0 ? V2(d, 0) : V2(0, d);
            var k = block ? V2(0, 0) : run * -1;
            yield return BwColumn(k);
            if (!BwCol(k))
                yield break;
            float t = BwTop(k);
            yield return BwFirst("slope: a beam up the hill", k, a, d, true, "s1_up_the_hill");
            yield return BwNext("slope: the second up the hill", k + run, a, d, t, true);
            foreach (var b in g.BeamsOf(bwS))
                foreach (var q in new[] { b.K0, b.K1 })
                {
                    float over = bwS.Level0 + t - Hi(q);
                    Log($"   beam square {q}: its top is {over:0.00} m over the snow{(over < GridBeam.Deep ? ": IT LIES IN THE GROUND" : "")}");
                }
            yield return BwNext("slope: a beam down the hill, back over the column", k, a, -d, t, true, "s2_down_the_hill");
            yield return BwNext("slope: the last 1 m down the hill", k - run * 2, a, -d, t, true);
            yield return BwNext("slope: 1 m more down the hill", k - run * 3, a, -d, t, false);
            var side = a == 0 ? new Vector2(0f, -6f) : new Vector2(-6f, 0f);
            yield return BwSee("s3_slope_from_the_side", (Vector2)k + side, 2f, k, 1f);
        }
    }
}
