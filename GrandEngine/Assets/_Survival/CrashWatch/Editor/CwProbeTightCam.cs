using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CAM-TIGHT-1 (Coder 5, the Lead's order 12-27, the director: "Yes fix camera in tight space. We have more for sure when building our own hut or inside the daughter"):
    // his own camera in tight places that are NOT the hull. The rooms are stood up by this probe from the game's own building pieces (GridWall.Make, GridFloor.Make:
    // the wood wall piece and the floor unit, joined by the pieces' own Shape rule), on open ground of the crash world. FORCED and said so in the lines: the rooms are
    // not built by a player (no slab, no cost), he is set down by teleport, the machines are held off and his warmth is kept up so a long run is not cut by his death.
    //   ... -cw31 -cw38 -cwCam -cwCamTight [-cwCamPlay] [-cwTightHigh] [-cwTightPic] [-cwTightAim] [-cwTightWalk] -cwCamTag <tag> -cwSeed 1
    public static partial class CwProbe
    {
        static bool Arg(string a) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), a) >= 0;

        sealed class TightRoom
        {
            public string Name, File; public Vector3 Origin; public float Yaw, BaseY, Spread; public int Nx, Nz, Levels, DoorI; public bool Corridor; public float RoofM; public Transform Root;
            public Quaternion Rot => Quaternion.Euler(0f, Yaw, 0f);
            /// <summary>A point of the room's own frame (x across, z from the door wall inward, m from the middle of cell 0,0), on the ground there</summary>
            public Vector3 At(float x, float z) { var p = Origin + Rot * new Vector3(x, 0f, z); p.y = TightY(p.x, p.z); return p; }
            public float InX0 => -0.8125f; public float InX1 => Nx - 1 + 0.8125f; public float InZ0 => -0.8125f; public float InZ1 => Nz - 1 + 0.8125f; // the inner faces of straight walls (a piece is 0.375 m thick, in the middle of its cell)
            public Vector2 Mid => new Vector2((Nx - 1) * 0.5f, (Nz - 1) * 0.5f);
        }
        struct TightSpot { public TightRoom R; public string Name, File; public float X, Z; }

        // the ground he really stands on there: the first solid thing under a line from high up (the land's own height query was 5 m under his feet on this map)
        static float TightY(float x, float z) { float best = -1e9f; var pl = T.Player; foreach (var h in Physics.RaycastAll(new Vector3(x, 400f, z), Vector3.down, 800f, ~0, QueryTriggerInteraction.Ignore)) { if (pl && h.collider.transform.IsChildOf(pl.transform)) continue; if (h.collider.name.StartsWith("Chunk") && h.point.y > best) best = h.point.y; } return best > -1e8f ? best : CrashWatchRig.I.StandY(x, z); }
        static Material tightWood, tightDark, tightRoof;
        static void TightBuild(TightRoom rm)
        {
            if (!tightWood) { var sh = Shader.Find("Universal Render Pipeline/Lit"); tightWood = new Material(sh) { name = "probe wood" }; tightWood.SetColor("_BaseColor", new Color(0.36f, 0.27f, 0.18f)); tightDark = new Material(sh) { name = "probe dark" }; tightDark.SetColor("_BaseColor", new Color(0.15f, 0.11f, 0.07f)); tightRoof = new Material(sh) { name = "probe roof" }; tightRoof.SetColor("_BaseColor", new Color(0.30f, 0.23f, 0.16f)); }
            rm.Root = new GameObject($"CAM-TIGHT-1 {rm.Name} (probe)").transform; var has = new HashSet<Vector3Int>();
            for (int lv = 0; lv < rm.Levels; lv++) for (int i = -1; i <= rm.Nx; i++) for (int j = -1; j <= rm.Nz; j++)
            {
                bool side = i == -1 || i == rm.Nx, end = j == -1 || j == rm.Nz; if (!side && !end) continue;
                if (rm.Corridor && end) continue;                                   // a corridor: two side walls, open at both ends
                if (!rm.Corridor && j == -1 && i == rm.DoorI && lv < 2) continue;   // the one door: a piece's width, two pieces high
                has.Add(new Vector3Int(i, lv, j));
            }
            foreach (var c in has)
            {
                var at = rm.Origin + rm.Rot * new Vector3(c.x, 0f, c.z); at.y = rm.BaseY + c.y * GridWall.LevelH;
                var w = GridWall.Make(rm.Root, at, rm.Yaw, tightWood, tightDark, (wl, st) => { }); var nb = new bool[4];
                for (int d = 0; d < 4; d++) nb[d] = has.Contains(new Vector3Int(c.x + GridWall.D4[d].x, c.y, c.z + GridWall.D4[d].y));
                w.Shape(nb, true); // a piece or the roof is over every piece: the arms at the full height, as the game shapes them under a floor unit
            }
            float top = rm.RoofM > 0f ? rm.BaseY + rm.RoofM + GridFloor.Thick : rm.BaseY + rm.Levels * GridWall.LevelH; int j0 = rm.Corridor ? 0 : -1, j1 = rm.Corridor ? rm.Nz - 1 : rm.Nz;
            for (int i = -1; i <= rm.Nx; i++) for (int j = j0; j <= j1; j++) { var mid = rm.Origin + rm.Rot * new Vector3(i, 0f, j); GridFloor.Make(rm.Root, mid, top, rm.Yaw, 1f, tightRoof); }
            Physics.SyncTransforms();
        }
        // a flat, free spot for a footprint of (nx + 2) x (nz + 2) cells: outward from where he wakes, the least height spread of those found free
        static bool TightFind(TightRoom rm, Vector3 from, Vector3 hull, List<Vector3> used)
        {
            var r = CrashWatchRig.I; var pl = T.Player; float best = 1e9f; bool got = false; float hx = (rm.Nx + 2) * 0.5f + 0.5f, hz = (rm.Nz + 2) * 0.5f + 0.5f, need = Mathf.Sqrt(hx * hx + hz * hz) + 2f;
            for (float rad = 24f; rad <= 150f && best > 0.06f; rad += 6f) for (float a = 0f; a < 360f && best > 0.06f; a += 20f)
            {
                var c = from + Quaternion.Euler(0f, a, 0f) * Vector3.forward * rad; if (Flat(c - hull).magnitude < 30f) continue; bool far = true; foreach (var u in used) if (Flat(c - u).magnitude < 18f) far = false; if (!far) continue;
                float lo = 1e9f, hi = -1e9f; for (float x = -hx; x <= hx; x += 1f) for (float z = -hz; z <= hz; z += 1f) { float y = TightY(c.x + x, c.z + z); lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
                if (hi - lo >= best) continue; c.y = (lo + hi) * 0.5f; bool free = true;
                for (int k = 0; k < 16 && free; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; foreach (float hh in new[] { 0.6f, 1.6f, 2.6f }) if (CamLine(c + Vector3.up * hh, c + Vector3.up * hh + d * (need + 4f), pl, out _, 0f)) free = false; }
                if (!free) continue; best = hi - lo; got = true;
                // the room's own middle on the spot: cell 0,0 is half the inner size back from it
                rm.Yaw = 0f; rm.Spread = hi - lo; rm.BaseY = (lo + hi) * 0.5f; rm.Origin = new Vector3(c.x - rm.Mid.x, rm.BaseY, c.z - rm.Mid.y);
            }
            if (got) used.Add(rm.Origin + new Vector3(rm.Mid.x, 0f, rm.Mid.y)); return got;
        }
        static ColdBody tightCold; static GE.Survival.Loop.GunPlay.LoopGun tightGun;
        static void TightKeep() { if (!tightCold) tightCold = Object.FindAnyObjectByType<ColdBody>(); if (tightCold) tightCold.Warmth = 100f; if (tightGun) tightGun.GateHeal(); var pat = CrashWatchPatrol.I; if (pat && pat.Swarm && pat.Swarm.Alive > 0) pat.Swarm.Clear(); }
        static IEnumerator TightWait(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); yield return null; } }

        // extra to (a), not a limit: the same count in the middle half of the picture's width only (walls beside the camera in a narrow place fill the picture's edges without hiding him or what he looks at)
        static float TightMid(Camera cam, Walker pl)
        {
            int na = 0, n = 0; float dHim = (pl.transform.position + Vector3.up * 1.1f - cam.transform.position).magnitude - 0.25f;
            for (int j = 0; j < 9; j++) for (int i = 4; i < 12; i++)
            {
                var ray = cam.ViewportPointToRay(new Vector3((i + 0.5f) / 16f, (j + 0.5f) / 9f, 0f)); n++; float best = 1e9f; RaycastHit bh = default; bool any = false;
                foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; bh = h; any = true; }
                if (!any || bh.collider.transform.IsChildOf(pl.transform) || best >= dHim || bh.normal.y >= 0.7f) continue; na++;
            }
            return na / (float)n;
        }
        // the picture, standing: the same two starting limits as in the hull (the Lead 12-27), over 2.5 s after 2.5 s of standing, in each of 8 turns
        static int tightPicTurns, tightPicBad, tightPicA, tightPicB, tightWallTurns, tightPicMid, tightPicDown;
        static IEnumerator TightPicture(string place, string file, Vector3 at, float yaw0, float p0, bool stills)
        {
            int bad = 0, badA = 0, badB = 0, wallN = 0, midN = 0, downN = 0; string which = "";
            for (int k = 0; k < 8; k++)
            {
                var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); yield break; }
                float yaw = yaw0 + k * 45f; pl.Teleport(at + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return TightWait(2.5f); CamWhy(fc, pl, yaw, $"{place}, turn {k * 45} deg, standing 2.5 s");
                float t0 = Time.time, covMax = 0f, covNfMax = 0f, covNfRun = 0f, covNfLong = 0f, inMin = 9f, inRun = 0f, inLong = 0f, seenMin = 9f, tWall = 0f, sideMin = 9f, sideMax = -9f, midRun = 0f, midLong = 0f, midMax = 0f, downMax = 0f; bool haveBody = true; int fr = 0; var own = new OwnTrack();
                while (Time.time - t0 < 2.5f)
                {
                    TightKeep(); yield return null; fr++; float dt = Time.deltaTime; var cp = fc.Cam.transform.position;
                    CamCovered(fc.Cam, pl, out float cv, out float cvNf); own.Tick(fc, pl, dt, "standing"); covMax = Mathf.Max(covMax, cv); covNfMax = Mathf.Max(covNfMax, cvNf); covNfRun = cvNf > 0.25f ? covNfRun + dt : 0f; covNfLong = Mathf.Max(covNfLong, covNfRun); float md = TightMid(fc.Cam, pl); midMax = Mathf.Max(midMax, md); midRun = md > 0.25f ? midRun + dt : 0f; midLong = Mathf.Max(midLong, midRun); downMax = Mathf.Max(downMax, Mathf.DeltaAngle(0f, fc.Cam.transform.eulerAngles.x) - p0);
                    if (CamBody(fc.Cam, pl, out float bi, out float bs)) { inMin = Mathf.Min(inMin, bi); seenMin = Mathf.Min(seenMin, bs); inRun = bi < 0.5f ? inRun + dt : 0f; inLong = Mathf.Max(inLong, inRun); } else haveBody = false;
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out _, 0.02f)) tWall += dt; sideMin = Mathf.Min(sideMin, fc.RoomSideNow); sideMax = Mathf.Max(sideMax, fc.RoomSideNow);
                }
                bool redA = covNfLong > 0.5f, redB = haveBody && inLong > 0.5f; if (redA) badA++; if (redB) badB++; if (redA || redB) { bad++; which += $" {k * 45}{(redA ? "a" : "")}{(redB ? "b" : "")}"; } if (tWall > 0f) wallN++; if (midLong > 0.5f) midN++; if (downMax > 15f) downN++;
                CamSay($"    picture, {place}, turn {k * 45,3} deg ({fr} frames): (a) covered by the WORLD nearer than he is (his own body apart, see c): at the most {covMax:0.00} of the picture (without the floor {covNfMax:0.00}), over a quarter for {covNfLong:0.00} s unbroken (floor left out); (b) {(haveBody ? $"of 16 points of his body at the least {inMin:0.00} inside the frame, under half for {inLong:0.00} s unbroken; inside and not hidden at the least {seenMin:0.00}" : "his body's bones were not found, not measured")}; a wall between his head and the camera for {tWall:0.00} s; shoulder {(sideMin < 0f ? "LEFT" : "right")} ({sideMin:0.00} to {sideMax:0.00}), slot {fc.SlotNow:0.00}; EXTRA (no limit): in the middle half of the picture's width covered at the most {midMax:0.00}, over a quarter for {midLong:0.00} s; the camera looks at the most {downMax:0} deg further down than the view he asked for; {own.Say()}; at the Lead's starting limits: {(redA || redB || own.Red ? "RED" + (redA ? " (a)" : "") + (redB ? " (b)" : "") + (own.Red ? " (c)" : "") : "ok")}");
                if (stills) CamStill(fc, pl, $"{file}_turn{k * 45}");
            }
            tightPicTurns += 8; tightPicBad += bad; tightPicA += badA; tightPicB += badB; tightWallTurns += wallN; tightPicMid += midN; tightPicDown += downN;
            CamSay($"  PICTURE NUMBERS, {place}: bad turns {bad} of 8 (a: {badA}, b: {badB}){(which == "" ? "" : ", turns" + which)}; a wall between his head and the camera in {wallN} of 8; EXTRA: the middle half covered over a quarter for over 0.5 s in {midN} of 8; his view turned more than 15 deg down by the camera in {downN} of 8");
        }
        // the aim, as in the hull: start view and level view, 8 turns, from the hip and aiming; a turn has a fault when the + is on his own keep-out or the round lands more than 0.3 m from the + point
        static int tightAimTurns, tightAimBadTurns;
        static IEnumerator TightAim(string place, string file, Vector3 at, float yaw0, float p0, GE.Survival.Loop.GunPlay.LoopGun gun, GameObject board, bool stills)
        {
            int badTurns = 0, turns = 0; string which = "";
            foreach (var (nm, pitch) in new[] { ("start view", p0), ("level view", 0f) })
                for (int k = 0; k < 8; k++)
                {
                    var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); yield break; }
                    float yaw = yaw0 + k * 45f; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; pl.Teleport(at + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = pitch; fc.ResetClip(); yield return TightWait(2.5f);
                    int off0 = shotOff, own0 = shotOwn; CamSay($"  {place}, {nm}, turn {k * 45} deg"); ShotMeasure(fc, pl, gun, board, yaw, "from the hip");
                    GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return TightWait(1.2f); ShotMeasure(fc, pl, gun, board, yaw, "aiming (FORCED by the gate's aim switch)");
                    if (stills && pitch == p0) CamStill(fc, pl, $"{file}_aim_turn{k * 45}"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
                    turns++; if (shotOff > off0 || shotOwn > own0) { badTurns++; which += $" {k * 45} ({nm})"; }
                }
            tightAimTurns += turns; tightAimBadTurns += badTurns;
            CamSay($"  AIM TURNS, {place}: turns with an aim fault {badTurns} of {turns} (8 turns in two views){(which == "" ? "" : ":" + which)}"); ShotSum($"{place}, 8 turns, two views, hip and aiming");
        }

        static int tightF0;
        static IEnumerator TightCam(Vector3 hb, float yawF, float p0)
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var fc = T.Camera;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/cam-tight-1/")); Directory.CreateDirectory(outDir); pre = $"{CamTag}_seed{seed}_";
            { string was = camLines; camLines = outDir + $"cam_tight_lines_{CamTag}_seed{seed}.txt"; File.WriteAllText(camLines, File.Exists(was) ? File.ReadAllText(was) : ""); }
            float roofM = 0f; { var av = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(av, "-cwTightRoofM"); if (ai >= 0 && ai + 1 < av.Length) float.TryParse(av[ai + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out roofM); } string only = null; { var av = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(av, "-cwTightOnly"); if (ai >= 0 && ai + 1 < av.Length) only = av[ai + 1]; }
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); CamSay("  FORCED: the clock is set to 13:00 (the stills in the white day)");
            bool high = Arg("-cwTightHigh") || roofM > 0f, doPic = Arg("-cwTightPic"), doAim = Arg("-cwTightAim"), doWalk = Arg("-cwTightWalk"); if (!doPic && !doAim && !doWalk && !Arg("-cwTightClimb")) doPic = doAim = true; int lv = high ? 3 : 2;
            // the rifle first (the game's own TakeRifle), then the machines held off
            bool took = false; if (pat && T.Player) { T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.6f); took = pat.TakeRifle(); yield return Seconds(0.6f); }
            CrashWatchPatrol.ProbeHold = true; if (pat && pat.Swarm) pat.Swarm.Clear(); tightGun = pat ? pat.Gun : null;
            CamSay($"  FORCED: he was set down at the lying rifle and the game's own TakeRifle was called: {(took ? "he has the rifle" : "NOT taken")}; rifle in his hands: {(pat ? pat.HasRifle : false)}. FORCED for the whole run: the machines are held off (the probe's hold, the swarm cleared), his warmth is set to 100 and his health filled every frame");
            if (!pat || !pat.Gun || !pat.HasRifle) { CamCheck(false, "he has the rifle (without it nothing below is measured)"); yield break; }
            var rooms = new List<TightRoom>
            {
                new TightRoom { Name = "hut 2.6 x 2.6 m inside", File = "hut26", Nx = 2, Nz = 2, DoorI = 1, Levels = lv },
                new TightRoom { Name = "hut 3.6 x 3.6 m inside", File = "hut36", Nx = 3, Nz = 3, DoorI = 1, Levels = lv },
                new TightRoom { Name = "long room 1.6 x 3.6 m inside", File = "long16", Nx = 1, Nz = 3, DoorI = 0, Levels = lv },
                new TightRoom { Name = "corridor 1.6 m wide, 6 m long, open at both ends", File = "corridor", Nx = 1, Nz = 6, DoorI = 0, Levels = lv, Corridor = true },
            };
            if (roofM > 0f) foreach (var rm in rooms) rm.RoofM = roofM; if (only != null) rooms.RemoveAll(q => q.File != only);
            var used = new List<Vector3>(); var spots = new List<TightSpot>();
            foreach (var rm in rooms)
            {
                if (!TightFind(rm, r.SpawnAt, hb, used)) { CamCheck(false, $"a flat free spot for the {rm.Name} is found within 150 m of where he wakes"); continue; }
                TightBuild(rm); var mid = rm.At(rm.Mid.x, rm.Mid.y); float roofY = (rm.RoofM > 0f ? rm.BaseY + rm.RoofM + GridFloor.Thick : rm.BaseY + rm.Levels * GridWall.LevelH) - GridFloor.Thick; { int nc = 0, on = 0; var bb = new Bounds(mid, Vector3.zero); foreach (var c in rm.Root.GetComponentsInChildren<Collider>()) { nc++; if (c.enabled) { on++; bb.Encapsulate(c.bounds); } } CamSay($"    its pieces: {rm.Root.childCount}, colliders {on} on of {nc}, their box {bb.size.x:0.0} x {bb.size.y:0.0} x {bb.size.z:0.0} m, its middle {(bb.center - mid).x:0.0}, {(bb.center - mid).y:0.0}, {(bb.center - mid).z:0.0} m from the room's middle on the ground"); }
                CamSay($"  BUILT by the probe from the game's own pieces (GridWall, GridFloor; not by a player): {rm.Name}, {(rm.Corridor ? "no end walls" : $"one door a piece wide and 2 m high in the wall he has behind him at turn 0")}; walls {rm.Levels} pieces high{(rm.RoofM > 0f ? ", the roof FORCED to a free height (the game lays a floor unit on whole pieces only)" : ", the roof laid on them as the game does")}, the roof's underside {roofY - mid.y:0.00} m over the ground in its middle; the ground under it differs by {rm.Spread:0.00} m; {Flat(mid - r.SpawnAt).magnitude:0} m from where he wakes, {Flat(mid - hb).magnitude:0} m from his hull place");
                spots.Add(new TightSpot { R = rm, Name = $"{rm.Name}, the middle", File = rm.File + "_mid", X = rm.Mid.x, Z = rm.Mid.y });
                if (rm.Corridor) continue;
                if (rm.Nx >= 2) spots.Add(new TightSpot { R = rm, Name = $"{rm.Name}, a corner (0.5 m from two walls)", File = rm.File + "_corner", X = rm.InX0 + 0.5f, Z = rm.InZ1 - 0.5f });
                else spots.Add(new TightSpot { R = rm, Name = $"{rm.Name}, its far end (0.5 m from the end wall)", File = rm.File + "_end", X = rm.Mid.x, Z = rm.InZ1 - 0.5f });
            }
            yield return TightWait(0.5f);
            GameObject board = null; if (doAim) { board = GameObject.CreatePrimitive(PrimitiveType.Cube); board.name = "aim board (probe)"; board.transform.localScale = new Vector3(4f, 4f, 0.05f); board.GetComponent<Renderer>().enabled = false; board.SetActive(false); }
            GE.Survival.Core.FollowCamera.MeterCasts = 0; GE.Survival.Core.FollowCamera.MeterMs = 0; GE.Survival.Core.FollowCamera.Meter = true; tightF0 = Time.frameCount; foreach (var s in spots)
            {
                var at = s.R.At(s.X, s.Z); var pl = T.Player; if (!pl) break; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); pl.Teleport(at + Vector3.up * 0.1f, s.R.Yaw); fc.Yaw = s.R.Yaw; fc.Pitch = p0; fc.ResetClip(); yield return TightWait(2f); CamSay($"    he stands {(pl.transform.position - at).x:0.00}, {(pl.transform.position - at).y:0.00}, {(pl.transform.position - at).z:0.00} m from the asked spot; the room's root {(s.R.Root ? "is there, " + s.R.Root.childCount + " pieces, at " + (s.R.Root.GetChild(0).position - at).magnitude.ToString("0.0") + " m" : "IS GONE")}");
                { string room = ""; var chest = pl.transform.position + Vector3.up * 1.3f; for (int k = 0; k < 8; k++) { var d = Quaternion.Euler(0f, s.R.Yaw + k * 45f, 0f) * Vector3.forward; room += $" {k * 45}: {(CamLine(chest, chest + d * 8f, pl, out var h, 0f) ? h.distance.ToString("0.00") + " m " + h.collider.name : "open")};"; }
                  CamSay($"=== {s.Name}: the room at chest height, degrees from turn 0:{room} over his head: {(CamLine(pl.transform.position + Vector3.up * 1.0f, pl.transform.position + Vector3.up * 7f, pl, out var hu, 0f) ? (hu.distance + 1f).ToString("0.00") + " m over his feet, " + hu.collider.name : "open")} ==="); }
                if (doPic) yield return TightPicture(s.Name, s.File, at, s.R.Yaw, p0, true); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f));
                if (doAim) yield return TightAim(s.Name, s.File, at, s.R.Yaw, p0, pat.Gun, board, true);
            }
            if (Arg("-cwTightClimb")) foreach (var rm in rooms) if (rm.Root && !rm.Corridor) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); yield return TightClimb(rm, p0); }
            if (doWalk) foreach (var rm in rooms) if (rm.Root) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); yield return TightWalk(rm, p0); }
            if (board) Object.Destroy(board);
            CamSay($"  COST of the camera's pose, this whole run in the rooms ({Time.frameCount - tightF0} frames): {GE.Survival.Core.FollowCamera.MeterCasts / (float)Mathf.Max(1, Time.frameCount - tightF0):0.0} casts a frame, {GE.Survival.Core.FollowCamera.MeterMs / Mathf.Max(1, Time.frameCount - tightF0):0.000} ms a frame (this PC, batch mode, the meter itself included)"); GE.Survival.Core.FollowCamera.Meter = false;
            if (doPic) CamSay($"  ALL PLACES, PICTURE: bad turns {tightPicBad} of {tightPicTurns} (a: {tightPicA}, b: {tightPicB}); a wall between his head and the camera in {tightWallTurns} of {tightPicTurns}; EXTRA: the middle half covered in {tightPicMid}; his view turned more than 15 deg down by the camera in {tightPicDown}");
            if (doAim) CamSay($"  ALL PLACES, AIM: turns with an aim fault {tightAimBadTurns} of {tightAimTurns}");
            CrashWatchPatrol.ProbeHold = false;
        }
        // the walk: in through the door (or along the corridor) and out again, by real keys, while the view turns one full circle each way.
        // FORCED: the view's turn is set by the probe (a steady turn), not by a mouse; the keys are chosen each frame so he keeps to the line whatever way he looks.
        static int tightWalkBad, tightWalkN, tightWalkSwaps;
        static void TightKeys(float viewYaw, Vector3 want)
        {
            float rel = Mathf.DeltaAngle(viewYaw, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg); int oct = Mathf.RoundToInt(rel / 45f); oct = ((oct % 8) + 8) % 8; // 0 = ahead, 2 = right, 4 = back, 6 = left
            In5.Hold(Key.W, oct == 7 || oct == 0 || oct == 1); In5.Hold(Key.D, oct >= 1 && oct <= 3); In5.Hold(Key.S, oct >= 3 && oct <= 5); In5.Hold(Key.A, oct >= 5 && oct <= 7);
        }
        // CAM-TIGHT-1 point 4: climbing under a roof. The climbing gear is FORCED on; W held into the room's far wall for 8 s; the same two measures while he is on the wall
        static IEnumerator TightClimb(TightRoom rm, float p0)
        {
            var fc = T.Camera; var pl = T.Player; var cl = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>(); if (!pl || !fc || !cl) { CamCheck(false, "climb under a roof: no body, camera or free climber; not run"); yield break; }
            bool gearWas = cl.Gear; cl.Gear = true; var at = rm.At(rm.Mid.x, rm.Nz - 0.55f);
            pl.Teleport(at + Vector3.up * 0.1f, rm.Yaw); fc.Yaw = rm.Yaw; fc.Pitch = p0; fc.ResetClip(); yield return TightWait(1.5f); In5.Begin(); In5.Hold(Key.W, true);
            float t0 = Time.time, covRun = 0f, covLong = 0f, inRun = 0f, inLong = 0f, tWall = 0f, onT = 0f, topY = pl.transform.position.y, y0 = topY, nextStill = 0f, ownMax = 0f, nearM = 99f; int stills = 0; string modes = "", nearWhy = ""; var own = new OwnTrack();
            while (Time.time - t0 < 8f)
            {
                fc.Yaw = rm.Yaw; In5.Tick(); TightKeep(); yield return null; float dt = Time.deltaTime; pl = T.Player; if (!pl) break; var cp = fc.Cam.transform.position;
                string m = cl.Now.ToString(); if (!modes.EndsWith(m)) modes += (modes == "" ? "" : " > ") + m; topY = Mathf.Max(topY, pl.transform.position.y);
                if (cl.OnWall)
                {
                    onT += dt; CamCovered(fc.Cam, pl, out _, out float cvNf); own.Tick(fc, pl, dt, $"at {Time.time - t0:0.0} s"); ownMax = Mathf.Max(ownMax, CamOwnShare); { float hd = (cp - (pl.transform.position + Vector3.up * 1.6f)).magnitude; if (hd < nearM) { nearM = hd; var rel = Quaternion.Inverse(Quaternion.Euler(0f, fc.Yaw, 0f)) * (cp - pl.transform.position); nearWhy = $"at {Time.time - t0:0.0} s the camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet, looks {Mathf.DeltaAngle(0f, fc.Cam.transform.eulerAngles.x):0} deg down (asked {fc.Pitch:0}), arm {fc.DistNow:0.00}, side {fc.SideM:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}, roof {fc.RoofOverM:0.00} m over his feet, pressed down {fc.UpLowNow:0.00} m, last thing that cut the arm: {(fc.LastHit ? fc.LastHit.name : "none")}, straight behind his head free for {(CamLine(pl.transform.position + Vector3.up * 1.6f, pl.transform.position + Vector3.up * 1.6f - Quaternion.Euler(0f, fc.Yaw, 0f) * Vector3.forward * 4f, pl, out var hbk, 0.02f) ? hbk.distance.ToString("0.00") + " m (" + hbk.collider.name + ")" : "4 m")}"; } } covRun = cvNf > 0.25f ? covRun + dt : 0f; covLong = Mathf.Max(covLong, covRun);
                    if (CamBody(fc.Cam, pl, out float bi, out _)) { inRun = bi < 0.5f ? inRun + dt : 0f; inLong = Mathf.Max(inLong, inRun); }
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out _, 0.02f)) tWall += dt;
                }
                if (Time.time - t0 >= nextStill && stills < 16) { CamStill(fc, pl, $"climb_{rm.File}_{stills:00}"); stills++; nextStill += 0.5f; }
            }
            In5.Hold(Key.W, false); In5.Tick(); yield return null; In5.End(); cl.Gear = gearWas;
            CamSay($"  CLIMB UNDER A ROOF, {rm.Name} (the climbing gear FORCED on, W held into the far wall for 8 s): on the wall for {onT:0.0} s, his feet rose {topY - y0:0.00} m at the most; the climber's states: {modes}{(cl.Note != "" ? " (" + cl.Note + ")" : "")}; while on the wall: (a) over a quarter covered by the world for {covLong:0.00} s unbroken at the longest; (b) under half his body in frame for {inLong:0.00} s unbroken; a wall between his head and the camera for {tWall:0.00} s; {own.Say()}; at the limits: {(covLong > 0.5f || inLong > 0.5f || own.Red ? "RED" + (covLong > 0.5f ? " (a)" : "") + (inLong > 0.5f ? " (b)" : "") + (own.Red ? " (c)" : "") : "ok")}; the camera nearest his head point at 1.6 m: {nearM:0.00} m, {nearWhy}");
            CamCheck(onT > 1f, $"climb under a roof, {rm.Name}: he is on the wall for more than 1 s (else the measures prove nothing)");
        }
        static IEnumerator TightWalk(TightRoom rm, float p0)
        {
            var fc = T.Camera; float xd = rm.DoorI, zOut = rm.Corridor ? -3f : -4f, zIn = rm.Corridor ? rm.Nz + 2f : rm.Mid.y; Vector3 a = rm.At(xd, zOut), b = rm.At(xd, zIn);
            foreach (var (leg, from, to, turn) in new[] { ("in", a, b, 360f), ("out again", b, a, -360f) })
            {
                var pl = T.Player; if (!pl || !fc) yield break; float len = Flat(to - from).magnitude, yawGo = Mathf.Atan2((to - from).x, (to - from).z) * Mathf.Rad2Deg;
                pl.Teleport(from + Vector3.up * 0.1f, yawGo); fc.Yaw = yawGo; fc.Pitch = p0; fc.ResetClip(); yield return TightWait(1.5f); In5.Begin();
                float t0 = Time.time, covRun = 0f, covLong = 0f, inRun = 0f, inLong = 0f, tWall = 0f, tBadA = 0f, tBadB = 0f, jumpMax = 0f, lastSide = fc.RoomSideNow, nextStill = 0f, went = 0f, tMax = len / 0.8f + 6f; int swaps = 0, stills = 0, fr = 0; bool there = false;
                Vector3 camWas = fc.Cam.transform.position, plWas = pl.transform.position; string swapAt = ""; var own = new OwnTrack();
                while (Time.time - t0 < tMax)
                {
                    pl = T.Player; if (!pl) break; var pp = pl.transform.position; float along = Vector3.Dot(Flat(pp - from), Flat(to - from).normalized); went = Mathf.Max(went, along); if (along >= len - 0.25f) { there = true; break; }
                    fc.Yaw = yawGo + turn * Mathf.Clamp01(along / len); // one full circle over the leg, by how far he has come (so a stop at a wall does not hide part of the circle)
                    var aimAt = from + Flat(to - from).normalized * Mathf.Min(len, along + 1.2f); TightKeys(fc.Yaw, Flat(aimAt - pp)); In5.Tick(); TightKeep(); yield return null; fr++; float dt = Time.deltaTime;
                    pl = T.Player; if (!pl) break; var cp = fc.Cam.transform.position;
                    CamCovered(fc.Cam, pl, out _, out float cvNf); own.Tick(fc, pl, dt, $"at {along:0.0} m"); covRun = cvNf > 0.25f ? covRun + dt : 0f; covLong = Mathf.Max(covLong, covRun); if (cvNf > 0.25f) tBadA += dt;
                    if (CamBody(fc.Cam, pl, out float bi, out _)) { inRun = bi < 0.5f ? inRun + dt : 0f; inLong = Mathf.Max(inLong, inRun); if (bi < 0.5f) tBadB += dt; }
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out _, 0.02f)) tWall += dt;
                    float jump = ((cp - camWas) - (pl.transform.position - plWas)).magnitude; jumpMax = Mathf.Max(jumpMax, jump); camWas = cp; plWas = pl.transform.position;
                    float side = fc.RoomSideNow; if (Mathf.Sign(side) != Mathf.Sign(lastSide) && Mathf.Abs(side) > 0.05f) { swaps++; swapAt += $" {along:0.0} m"; lastSide = side; }
                    if (Time.time - t0 >= nextStill && stills < 40) { CamStill(fc, pl, $"walk_{rm.File}_{(turn > 0f ? "in" : "out")}_{stills:00}"); stills++; nextStill += 0.5f; }
                }
                foreach (var k in new[] { Key.W, Key.A, Key.S, Key.D }) In5.Hold(k, false); In5.Tick(); yield return null; In5.End();
                bool redA = covLong > 0.5f, redB = inLong > 0.5f; tightWalkN++; if (redA || redB || own.Red) tightWalkBad++; tightWalkSwaps += swaps;
                CamSay($"  WALK, {rm.Name}, {leg} ({len:0.0} m, the view turned {turn:0} deg on the way, {fr} frames, {Time.time - t0:0.0} s; he {(there ? "came through" : $"did NOT come through: he got {went:0.0} m")}): (a) over a quarter covered by the world: {tBadA:0.00} s in all, {covLong:0.00} s unbroken at the longest; (b) under half his body in frame: {tBadB:0.00} s in all, {inLong:0.00} s unbroken; a wall between his head and the camera for {tWall:0.00} s; the shoulder changed {swaps} time(s){(swapAt == "" ? "" : " at" + swapAt)}; the camera's largest move in one frame beyond his own: {jumpMax:0.00} m; {stills} stills; {own.Say()}; at the Lead's starting limits: {(redA || redB || own.Red ? "RED" + (redA ? " (a)" : "") + (redB ? " (b)" : "") + (own.Red ? " (c)" : "") : "ok")}");
                CamCheck(there, $"walk, {rm.Name}, {leg}: he comes through on real keys");
            }
        }
    }
}
