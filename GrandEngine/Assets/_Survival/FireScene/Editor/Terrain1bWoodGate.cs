using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.Terrain;
using GE.Survival.Terrain.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // T1BWOOD (TERRAIN-1b step 3, Lead 12-14): the wood and the fire on the ground window, through many shifts.
    // Survival_Terrain1bWood (seed 1). The gate uses the rig's own calls (the axe's Hit, WoodFire.Light, the hands' Take with the
    // crosshair put on the piece) and glides the walker over the land at 15 m/s (a teleport each frame: the walk rules are
    // T1BWALK's): fell a tree, lay, light and feed a fire, 500 pieces in all, take a 15 kg log and carry it 3 km out and back
    // (turning back 4 x at the first shift line on the way), then drag the felled trunk out over a shift and back.
    // Checks: every lying piece back within 1 cm of where it lay; the fire's kW and wood as when its page left; the carried log in
    // the hands through every shift with no jump; no shift or freeze from turning at a shift line; the dragged trunk kept; trees
    // hidden off the window; the shift frames with 500 pieces.
    //   -executeMethod GE.Survival.FireScene.EditorTools.Terrain1bWoodGate.RunAndQuit   (windowed; about 10 min)
    public static class Terrain1bWoodGate
    {
        const double LimitS = 3000; const float Speed = 15f, Out = 3000f;
        static IEnumerator run; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running, hooked; static double t0;
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_t1bwood"));
        static void Log(string s) { lines.Add(s); Debug.Log("T1BWOOD " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 8) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("T1BWOOD: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); running = true;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1bWoodScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; // in memory only
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1); } return; }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Done("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog; if (hooked) Hook(false);
            if (why != "done") fails++;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors} ({why})");
            Directory.CreateDirectory(Stills); File.WriteAllText(Path.Combine(Stills, "wood_log.txt"), string.Join("\n", lines));
            Debug.Log("T1BWOOD done\n" + string.Join("\n", lines));
            EditorApplication.isPlaying = false;
        }
        struct T1bWoodEarly { }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(T1bWoodEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(T1bWoodEarly), updateDelegate = Early });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }

        static TerrainOne T; static WoodFireRig R; static WoodAxe Axe;
        static Vector3 World(Vector3 local) => T.WorldPos(local);
        static Vector3 Local(Vector3 world) => world - (T.WorldPos(Vector3.zero));
        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
        static Vector3 Me => T.Player.transform.position;
        static float Ground(Vector3 l) => T.Ground.SurfaceHeight(l.x, l.z);
        static Vector3 OnGround(Vector3 l) { l.y = Ground(l); return l; }

        // ---- the watch, once a frame while gliding ----
        static int lastShifts, shiftFrames, calmFrames, slowShift, lostAt = -1; static float worstShiftMs, worstCalmMs, worstRigShiftMs, worstShiftJump, worstCalmJump;
        static WoodPiece carry; static Vector3 lastOff; static bool haveOff;
        static readonly List<(WoodFireRig.FrozenFire f, Vector3 c, int frame)> fireDue = new List<(WoodFireRig.FrozenFire, Vector3, int)>();
        static readonly List<(string what, bool ok)> fireSeen = new List<(string, bool)>();
        static float thawT = -1f; static Vector3 thawAt;
        static readonly List<(WoodPiece p, Vector3 at, bool hot)> campThaw = new List<(WoodPiece, Vector3, bool)>(); // diag: the camp's pieces as they came back
        static void Watch()
        {
            float ms = Time.unscaledDeltaTime * 1000f; bool shifted = T.Window.Shifts != lastShifts; lastShifts = T.Window.Shifts;
            if (shifted) { shiftFrames++; worstShiftMs = Mathf.Max(worstShiftMs, ms); worstRigShiftMs = Mathf.Max(worstRigShiftMs, R.LastShiftMs); if (ms > 50f) slowShift++; }
            else { calmFrames++; worstCalmMs = Mathf.Max(worstCalmMs, ms); }
            for (int k = fireDue.Count - 1; k >= 0; k--)
            {
                var (f, c, fr) = fireDue[k]; var g = FireNear(c + f.At, 1.5f); if (g == null && Time.frameCount - fr < 300) continue; fireDue.RemoveAt(k); thawT = Time.time; thawAt = c + f.At; float kwE = g != null ? Mathf.Abs(g.Kw - f.Kw) / Mathf.Max(0.1f, f.Kw) : 1f, kgE = g != null ? Mathf.Abs(g.WoodKg - f.WoodKg) / Mathf.Max(0.1f, f.WoodKg) : 1f;
                int hot = 0; foreach (var p in R.W.Pieces) if (p.AnyHot && Flat(p.Mid - (c + f.At)).magnitude < 1.5f) hot++;
                foreach (var (cp, cat, chot) in campThaw) Log($"  camp piece {cp.Kind} {cp.Id} {cp.Kg:0.00} kg: hot {chot}->{cp.AnyHot}, moved {(cp.Mid - cat).magnitude * 100f:0.0} cm since the thaw, {Flat(cp.Mid - (c + f.At)).magnitude:0.00} m from the fire, in the model {R.W.Pieces.Contains(cp)}");
                foreach (var gg in R.W.Groups) if (gg.Kw > 0.1f) Log($"  group {gg.Kw:0.0} kW {gg.WoodKg:0.00} kg at {Flat(gg.At - (c + f.At)).magnitude:0.00} m from the fire");
                fireSeen.Add(($"the fire as it left: {f.Kw:0.0} kW, {f.WoodKg:0.00} kg wood, {f.Wet * 100f:0}% wet -> {Time.frameCount - fr} frames after its page came back (the model's first regroup): {(g != null ? $"{g.Kw:0.0} kW, {g.WoodKg:0.00} kg" : "no fire")} (kW {kwE * 100f:0}% off, wood {kgE * 100f:0.0}% off; {hot} piece(s) alight there; the wood round a fire is counted inside its own radius, which shrinks as it burns down: shown, not checked)", g != null && kwE <= 0.1f));
            }
            if (carry == null) { haveOff = false; return; }
            if (!R.Hands.Contains(carry) && lostAt < 0) lostAt = T.Window.Shifts;
            var off = carry.Mid - Me;
            if (haveOff) { float j = (off - lastOff).magnitude; if (shifted) worstShiftJump = Mathf.Max(worstShiftJump, j); else worstCalmJump = Mathf.Max(worstCalmJump, j); }
            lastOff = off; haveOff = true;
        }
        // glide `metres` along `dir` (flat) at Speed, the walker put on the ground each frame
        static IEnumerator Glide(Vector3 dir, float metres, System.Func<bool> stop = null)
        {
            dir.y = 0f; dir.Normalize(); float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, done = 0f; haveOff = false; // a teleport between glides is no jump
            while (done < metres && (stop == null || !stop()))
            {
                Watch();
                float step = Mathf.Min(Speed * Mathf.Min(Time.deltaTime, 0.05f), metres - done); done += step;
                T.Player.Teleport(OnGround(Me + dir * step) + Vector3.up * 0.05f, yaw);
                yield return null;
            }
            Watch();
        }
        static IEnumerator GoTo(Vector3 worldGoal)
        {
            var d = Local(worldGoal) - Me; d.y = 0f; float m = d.magnitude; if (m < 0.2f) yield break;
            yield return Glide(d, m);
        }
        static WoodPiece Lay(string kind, float wet, Vector3 at, Vector3 dir, bool settle = true, float cm = 0f, float len = 0f)
        {
            dir.y = 0f; dir.Normalize(); var w = R.W;
            var p = cm > 0f ? w.MakeOf(kind, cm, len, wet, at - dir * len * 0.5f, at + dir * len * 0.5f) : w.Make(kind, wet, at - dir * 0.5f, at + dir * 0.5f);
            w.Pieces.Add(p); R.PlaceAt(p, at, dir, settle); return p;
        }
        static bool Free(WoodPiece p) => !R.Hands.Contains(p) && p != R.Dragged && !p.Held && !p.Carried && !p.Fixed;
        static IEnumerator SaveLoad(Vector3 axis, Vector3 campW, Vector3 homeW)
        {
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); string path = Path.Combine(Application.temporaryCachePath, "t1bwood_save.sav");
            if (one == null) { Check("the save: a OneRig on the host", false); yield break; }
            yield return GoTo(homeW + axis * 2f); yield return Frames(10);
            var at = new Dictionary<int, (Vector3 a, Vector3 b)>(); var campL0 = Local(campW);
            foreach (var p in R.W.Pieces) if (Free(p) && Flat(p.Mid - campL0).magnitude > 3f) at[p.Id] = (World(p.A), World(p.B));
            yield return Glide(axis, 600f); yield return Frames(10);
            WoodFireRig.FrozenFire fz = default; bool haveFz = false; var kgAt = new Dictionary<int, float>();
            foreach (var f in R.FrozenPagesNow) { foreach (var fr in f.Fires) if (!haveFz || fr.Kw > fz.Kw) { fz = fr; haveFz = true; } foreach (var p in f.Pieces) kgAt[p.Id] = p.Kg; }
            int frozenS = R.FrozenPieceCount, liveS = 0; foreach (var p in R.W.Pieces) if (Free(p)) liveS++;
            var meW = World(Me); var offS = T.Window.Offset; double ptS = T.Ground.PlayTime;
            foreach (var p in R.W.Pieces) if (Free(p)) Log($"  live at the save: {p.Kind} {p.Id} {Flat(World(p.Mid) - meW).magnitude:0} m from the walker, in the window {T.Ground.Contains(p.Mid.x, p.Mid.z)}");
            string said = one.SaveDebug(path); long kb = File.Exists(path) ? new FileInfo(path).Length / 1024 : -1;
            Check($"saved 600 m out: {said}; {R.PiecesSaved} pieces in it ({frozenS} frozen with the camp's pages, {liveS} live here); {one.LastSaveMs:0} ms; camp fire frozen at {fz.Kw:0.0} kW {fz.WoodKg:0.00} kg",
                kb > 0 && R.PiecesSaved == frozenS + liveS && haveFz && frozenS > 0);
            yield return Glide(-axis, 600f); yield return Seconds(10f);
            var g0 = FireNear(Local(campW)); string now0 = g0 != null ? $"{g0.Kw:0.0} kW {g0.WoodKg:0.00} kg" : "none";
            int j0 = T.Window.Jumps, ld0 = R.PiecesLoaded;
            said = one.LoadDebug(path); yield return Frames(2);
            int liveL = 0; foreach (var p in R.W.Pieces) if (Free(p)) liveL++;
            float meOff = Flat(World(Me) - meW).magnitude, winOff = (T.Window.Offset - offS).magnitude;
            Check($"loaded at home ({now0} burning there then): {said} in {one.LastLoadMs:0} ms; the walker back 600 m out ({meOff * 100f:0.0} cm off), the window where it stood ({winOff:0.00} m off), play time {T.Ground.PlayTime:0.0} s (saved {ptS:0.0}); {liveL} pieces live (saved {liveS}), {R.FrozenPieceCount} in memory",
                said.StartsWith("loaded") && T.Window.Jumps == j0 + 1 && meOff < 0.05f && winOff < 0.01f && System.Math.Abs(T.Ground.PlayTime - ptS) < 0.5 && liveL == liveS && R.FrozenPieceCount == 0);
            // home: stop at the thaw (the camp's page back) and read the fire at the model's first regroup, then on home
            int thw = R.PiecesThawed; var toHome = Local(homeW + axis * 2f) - Me;
            WoodFireRig.FrozenFire fb = default; bool gotB = false; // FIRE-AWAY-1: the fire as it comes back (moved on to the thaw's time)
            System.Action<WoodFireRig.FrozenPage, Vector3> onB = (pg, c) => { foreach (var fr in pg.Fires) if (fr.FrozeKw == fz.Kw && fr.At == fz.At) { fb = fr; gotB = true; } };
            R.PageBack += onB;
            yield return Glide(toHome, Flat(toHome).magnitude, () => gotB); // stop at the camp page's thaw (other pages come back first)
            R.PageBack -= onB; if (gotB) Log($"  the saved fire came back after {R.LastAwayS:0} s away: {fz.Kw:0.0} kW {fz.WoodKg:0.00} kg -> {fb.Kw:0.0} kW {fb.WoodKg:0.00} kg"); else fb = fz;
            fz = fb;
            WoodGroup g1 = null; int fr0 = Time.frameCount; for (int k = 0; k < 300 && g1 == null; k++) { g1 = FireNear(Local(campW)); if (g1 == null) yield return null; }
            float kwE = g1 != null ? Mathf.Abs(g1.Kw - fz.Kw) / Mathf.Max(0.1f, fz.Kw) : 1f, kgE = g1 != null ? Mathf.Abs(g1.WoodKg - fz.WoodKg) / Mathf.Max(0.01f, fz.WoodKg) : 1f;
            Check($"home after the load: the camp fire {Time.frameCount - fr0} frames after its page came back: {(g1 != null ? $"{g1.Kw:0.0} kW {g1.WoodKg:0.00} kg" : "none")}, as saved and moved on to now {fz.Kw:0.0} kW {fz.WoodKg:0.00} kg (off {kwE * 100f:0.0}% / {kgE * 100f:0.0}%)",
                g1 != null && kwE < 0.02f && kgE < 0.02f);
            yield return GoTo(homeW + axis * 2f); yield return Frames(10);
            Check($"home after the load: {R.PiecesLoaded - ld0} pieces read back from the save ({frozenS} frozen + {liveS} live when saved), {R.FrozenPieceCount} still frozen", R.PiecesLoaded - ld0 == frozenS + liveS && R.FrozenPieceCount == 0);
            var byId = new Dictionary<int, WoodPiece>(); int dup = 0; foreach (var p in R.W.Pieces) { if (byId.ContainsKey(p.Id)) dup++; else byId[p.Id] = p; }
            int same = 0, off = 0, gone = 0, kgOff = 0; float worst = 0f;
            foreach (var kv in at)
            {
                if (!byId.TryGetValue(kv.Key, out var p)) { gone++; Log($"  gone after the load: id {kv.Key} at {Flat(kv.Value.a - homeW).magnitude:0} m from home"); continue; }
                float e = Mathf.Max((World(p.A) - kv.Value.a).magnitude, (World(p.B) - kv.Value.b).magnitude); worst = Mathf.Max(worst, e);
                if (e <= 0.01f) same++; else off++;
                if (kgAt.TryGetValue(kv.Key, out var kg) && Mathf.Abs(p.Kg - kg) > 0.001f + 0.01f * kg) kgOff++;
            }
            Check($"after the load every lying piece as saved: {same}/{at.Count} within 1 cm (worst {worst * 100f:0.0} cm), {off} off, {gone} gone, {dup} doubled, {kgOff} with other wood", same == at.Count && off == 0 && gone == 0 && dup == 0 && kgOff == 0);
            yield return Seconds(30f);
            var g2 = FireNear(Local(campW)); Check($"30 s after: the loaded fire {(g2 != null && g2.Kw > 1f ? $"burns, {g2.Kw:0.0} kW {g2.WoodKg:0.00} kg" : "is OUT")}", g2 != null && g2.Kw > 1f);
            var back = one.LoadDebug(path + ".none"); Check($"a missing save: \"{back}\", nothing moved", back.StartsWith("no debug save"));
        }

        static WoodGroup FireNear(Vector3 local, float r = 2.5f) { WoodGroup best = null; foreach (var g in R.W.Groups) if (g.Kw > 0.1f && Flat(g.At - local).magnitude < r && (best == null || g.Kw > best.Kw)) best = g; return best; }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 150f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(R = Object.FindAnyObjectByType<WoodFireRig>()) || !R.Ready || R.Hold == null || !R.Hold.Ready)) yield return null;
            if (!T || !T.Ready || !R || !R.Ready || R.Hold == null || !R.Hold.Ready) { Log($"STUCK the scene did not get ready (terrain {(T ? T.Ready : false)}, rig {(R ? R.Ready : false)}, hands {(R && R.Hold ? R.Hold.Ready : false)})"); fails++; yield break; }
            if (T.Window == null) { Log("STUCK no window"); fails++; yield break; }
            Axe = R.GetComponent<WoodAxe>(); yield return Frames(60);
            if (!Axe) { Log("STUCK no axe"); fails++; yield break; }
            Check($"the wood rig runs on the terrain host (OneRig host {R.GetComponent<WoodFireRig>() != null}, ground {(R.W != null)}; {R.W.Pieces.Count} pieces at the start)", R.W != null);
            var axis = new Vector3(T.Gen.Axis.x, 0f, T.Gen.Axis.y).normalized; var side = Vector3.Cross(Vector3.up, axis);
            var homeL = Me; var homeW = World(homeL); lastShifts = T.Window.Shifts;

            // 1. fell a tree, keep one standing
            var treeAt = OnGround(homeL + side * 6f); var tree = Axe.PlantAt(treeAt, 28f, 10f, 9f, "t1b pine");
            var standAt = OnGround(homeL - side * 8f); var stand = Axe.PlantAt(standAt, 24f, 9f, 8f, "t1b standing");
            int before = R.W.Pieces.Count; T.Player.Teleport(OnGround(homeL + side * 4.8f) + Vector3.up * 0.05f, 90f);
            for (int k = 0; k < 200 && !tree.Falling; k++) { Axe.Hit(tree.At + Vector3.up * 0.6f); yield return Frames(4); }
            float until = Time.time + 25f; while (Time.time < until && R.W.Pieces.Count <= before) yield return null;
            yield return Seconds(4f);
            int felled = R.W.Pieces.Count - before; WoodPiece trunk = null;
            foreach (var p in R.W.Pieces) if (R.DragOnly(p) && (trunk == null || p.Kg > trunk.Kg)) trunk = p;
            Check($"felled a tree: {felled} piece(s) on the ground (heaviest {(trunk != null ? $"{trunk.Kind} {trunk.Kg:0} kg {trunk.Len:0.0} m" : "none")}); one still standing", felled > 0 && trunk != null);
            yield return GoTo(homeW);

            // 2. lay, light and feed a fire 4 m ahead
            var camp = OnGround(Local(homeW) + axis * 4f); var campW = World(camp);
            var twig = Lay("twig", 0.05f, camp + Vector3.up * 0.02f, side);
            Lay("stick", 0.05f, camp + Vector3.up * 0.06f, axis); Lay("stick", 0.05f, camp + Vector3.up * 0.06f, axis + side);
            Lay("stick", 0.05f, camp + Vector3.up * 0.08f, axis - side);
            var lit = R.W.Light(twig, twig.Mid, true); Log($"match on the twig: {lit}");
            until = Time.time + 60f; while (Time.time < until && (FireNear(camp) == null || FireNear(camp).Kw < 4f)) yield return null;
            Lay("log", 0.1f, camp + Vector3.up * 0.12f, side); Lay("log", 0.1f, camp + Vector3.up * 0.16f, axis);
            yield return Seconds(25f);
            var fire = FireNear(Local(campW)); Check($"a lit, fed fire at the camp: {(fire != null ? $"{fire.Kw:0.0} kW, {fire.WoodKg:0.0} kg wood" : "none")}", fire != null && fire.Kw > 3f);

            // 3. 500 pieces in all, lying within 200 m of home (some on pages that will leave)
            var rng = new System.Random(7); string[] kinds = { "stick", "log", "branch", "round" };
            for (int k = R.W.Pieces.Count; k < 500; k++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = 12f + (float)rng.NextDouble() * 188f;
                var at = OnGround(Local(homeW) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r) + Vector3.up * 0.1f;
                Lay(kinds[k % kinds.Length], 0.1f, at, new Vector3(Mathf.Sin(a * 3f), 0f, Mathf.Cos(a * 3f)), false);
            }
            yield return Seconds(4f);
            Log($"{R.W.Pieces.Count} pieces in the world");

            // 4. the 15 kg log, taken by the hands beside it
            var logAt = OnGround(Local(homeW) - axis * 3f) + Vector3.up * 0.1f;
            carry = Lay("log", 0.1f, logAt, side, true, 22f, 0.8f);
            if (Mathf.Abs(carry.Kg - 15f) > 1.5f) { float len = Mathf.Clamp(0.8f * 15f / Mathf.Max(0.1f, carry.Kg), 0.3f, 2.4f); R.W.Pieces.Remove(carry); carry = Lay("log", 0.1f, logAt, side, true, 22f, len); }
            yield return Seconds(2f);
            T.Player.Teleport(OnGround(carry.Mid - axis * 1.3f) + Vector3.up * 0.05f, Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg); yield return Frames(10);
            R.AimTest = carry; yield return Frames(2); bool took = R.Take(); R.AimTest = null; yield return Frames(30);
            Check($"took the {carry.Kg:0.0} kg log in the hands ({carry.Len:0.00} m, {carry.Cm:0} cm)", took && R.Hands.Contains(carry));
            if (!R.Hands.Contains(carry)) carry = null;

            // the snapshot: every piece lying still (not the carried log, not near the fire, not alight), where it is in the world
            var snap = new Dictionary<int, (Vector3 a, Vector3 b, WoodPiece p)>();
            foreach (var p in R.W.Pieces) if (p != carry && !p.AnyHot && Flat(World(p.Mid) - campW).magnitude > 3f) snap[p.Id] = (World(p.A), World(p.B), p);
            int total = R.W.Pieces.Count;
            fireDue.Clear(); fireSeen.Clear(); thawT = -1f; System.Action<WoodFireRig.FrozenPage, Vector3> onBack = (pg, c) => { foreach (var f in pg.Fires) { fireDue.Add((f, c, Time.frameCount)); campThaw.Clear(); foreach (var p in pg.Pieces) if (Flat(p.Mid - (c + f.At)).magnitude < 3f) campThaw.Add((p, p.Mid, p.AnyHot)); Log($"  fire page back: away {R.LastAwayS:0.0} s (froze at {pg.FrozenAt:0.0}, now {T.Ground.PlayTime:0.0}), froze {f.FrozeKw:0.0} kW {f.FrozeKg:0.00} kg, dies at {f.DiesAt:0.0}, now {f.Kw:0.0} kW {f.WoodKg:0.00} kg; {pg.Pieces.Count} pieces on the page, {R.AwayFiresOut} out / {R.AwayFiresResumed} resumed"); } };
            R.PageBack += onBack;

            // 5. carry it 3 km out (turn back 4 x at the first shift line) and back home
            int s0 = T.Window.Shifts; lostAt = -1; haveOff = false;
            yield return Glide(axis, Out, () => T.Window.Shifts > s0);
            int fr0 = R.PiecesFrozen, th0 = R.PiecesThawed, sLine = T.Window.Shifts;
            Log($"first shift {Flat(World(Me) - homeW).magnitude:0} m out; {R.FrozenPieceCount} piece(s) frozen on {R.FrozenPages} page(s)");
            for (int k = 0; k < 4; k++) { yield return Glide(-axis, 40f); yield return Glide(axis, 40f); }
            Check($"turn-back at a shift line: 4 x 40 m back and forth gave {T.Window.Shifts - sLine} shift(s), {R.PiecesFrozen - fr0} froze, {R.PiecesThawed - th0} thawed", T.Window.Shifts == sLine && R.PiecesFrozen == fr0 && R.PiecesThawed == th0);
            float left = Out - Flat(World(Me) - homeW).magnitude; yield return Glide(axis, left);
            int outShifts = T.Window.Shifts - s0; int hidden = R.TreesHidden; int frozenFar = R.FrozenPieceCount;
            Log($"{Flat(World(Me) - homeW).magnitude:0} m out: {outShifts} shifts, {frozenFar} pieces frozen on {R.FrozenPages} pages, {hidden} tree(s) hidden, {R.W.Pieces.Count} live");
            Check($"the carried log is still in the hands 3 km out after {outShifts} shifts", carry != null && R.Hands.Contains(carry) && lostAt < 0);
            Check($"wood froze as its pages left ({frozenFar}; {snap.Count} lie away from the fire) and the trees there are hidden ({hidden})", frozenFar >= snap.Count && hidden >= 1);
            yield return GoTo(homeW + axis * 2f); yield return Frames(20);
            int allShifts = T.Window.Shifts - s0;
            Check($"home again: every frozen piece back ({R.FrozenPieceCount} still frozen, {R.PiecesFrozen} froze, {R.PiecesThawed} thawed; {R.W.Pieces.Count} live, {total} before the walk: the fire burns some away); trees shown ({R.TreesHidden} hidden)", R.FrozenPieceCount == 0 && R.PiecesFrozen == R.PiecesThawed && R.TreesHidden == 0);
            Check($"the carried log kept through {allShifts} shifts (at least 10), no jump at a shift: worst {worstShiftJump * 100f:0.0} cm at a shift vs {worstCalmJump * 100f:0.0} cm in calm frames", carry != null && R.Hands.Contains(carry) && lostAt < 0 && allShifts >= 10 && worstShiftJump <= worstCalmJump + 0.05f);

            // where every lying piece is now against the snapshot
            int same = 0, off = 0, gone = 0; float worst = 0f; string worstWhy = "";
            foreach (var kv in snap)
            {
                var p = kv.Value.p; if (!R.W.Pieces.Contains(p)) { gone++; continue; }
                float e = Mathf.Max((World(p.A) - kv.Value.a).magnitude, (World(p.B) - kv.Value.b).magnitude);
                if (e <= 0.01f) same++; else { off++; if (e > worst) { worst = e; worstWhy = $"{p.Kind} {p.Id} {Flat(kv.Value.a - homeW).magnitude:0} m from home"; } }
            }
            Check($"lying pieces where they lay: {same}/{snap.Count} within 1 cm, {off} off (worst {worst * 100f:0.0} cm: {worstWhy}), {gone} gone", off == 0 && gone == 0 && same == snap.Count);

            // the fire, as its page left and as it came back (the next model step after the thaw)
            yield return Frames(3);
            if (fireSeen.Count == 0) Check("the camp fire's page left and came back with its fire", false);
            foreach (var (what, ok) in fireSeen) Check(what, ok);
            // the Lead (12-14): what the player sees: 30 s after the page is back, standing at the camp, is the fire still burning?
            if (thawT >= 0f)
            {
                var campL = Local(campW); T.Player.Teleport(OnGround(campL - axis * 1.6f) + Vector3.up * 0.05f, Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg);
                while (Time.time < thawT + 30f) yield return null;
                var g = FireNear(campL); int hot = 0, buried = 0; float cover = 0f, wet = 0f, quench = 0f; int n = 0;
                foreach (var p in R.W.Pieces) { if (Flat(p.Mid - campL).magnitude > 1.5f) continue; n++; if (p.AnyHot) hot++; foreach (var s in p.S) { if (s.Buried) buried++; cover = Mathf.Max(cover, s.Cover); quench = Mathf.Max(quench, s.Quench); } wet = Mathf.Max(wet, p.Wet); }
                Check($"30 s after the camp page came back, the player at the camp: the fire {(g != null && g.Kw > 1f ? $"burns, {g.Kw:0.0} kW, {g.WoodKg:0.00} kg" : "is OUT")} ({hot}/{n} pieces alight; buried segments {buried}, snow cover up to {cover * 100f:0}%, quench up to {quench * 100f:0}%, wettest {wet * 100f:0}%; {Time.time - thawT:0} s after the thaw)", g != null && g.Kw > 1f);
            }
            else Check("30 s after the camp page came back: no thaw seen", false);
            R.PageBack -= onBack;

            // 5b. TERRAIN-1b step 4, the save on the world's anchor: save 600 m out (the camp frozen with its page), come home (the
            // fire burns on), load (the window jumps back out; the camp is frozen again as saved), come home again: every piece and
            // the fire as saved
            int trunkId = trunk != null ? trunk.Id : -1;
            yield return SaveLoad(axis, campW, homeW);
            if (trunk != null && !R.W.Pieces.Contains(trunk)) trunk = R.W.Pieces.Find(p => p.Id == trunkId);

            // 6. drag the felled trunk 350 m out over a shift and back
            var dropped = R.DropAll(); carry = null; yield return Frames(20);
            if (trunk != null && R.W.Pieces.Contains(trunk))
            {
                T.Player.Teleport(OnGround(trunk.A - (trunk.B - trunk.A).normalized * 1.0f) + Vector3.up * 0.05f, 0f); yield return Frames(10);
                R.AimTest = trunk; yield return Frames(2); bool dr = R.Take(); R.AimTest = null; yield return Frames(20);
                Check($"took the felled {trunk.Kind} ({trunk.Kg:0} kg) by one end to drag", dr && R.Dragged == trunk);
                int sd = T.Window.Shifts; float worstGap = 0f;
                System.Func<bool> watchGap = () => { if (R.Dragged == trunk) worstGap = Mathf.Max(worstGap, Mathf.Min(Flat(trunk.A - Me).magnitude, Flat(trunk.B - Me).magnitude)); return false; };
                yield return Glide(-axis, 350f, watchGap); yield return Glide(axis, 350f, watchGap);
                Check($"the dragged {trunk.Kind} kept through {T.Window.Shifts - sd} shift(s): still dragged, its near end at most {worstGap:0.0} m from the walker", R.Dragged == trunk && T.Window.Shifts - sd >= 1 && worstGap < 4f);
            }
            else Check("the felled trunk to drag", false);

            Check($"shift frames with {total} pieces: {shiftFrames}, worst {worstShiftMs:0} ms (the wood's part {worstRigShiftMs:0.0} ms, its freeze {R.WorstFreezeMs:0.0} ms, the window {T.Window.WorstShiftMs:0.0} ms), {slowShift} over 50 ms; calm frames worst {worstCalmMs:0} ms", slowShift == 0);
            Check($"the wood took every shift: rig {R.Shifts}, window {T.Window.Shifts}", R.Shifts == T.Window.Shifts);

            // 7. FIRE-AWAY-1: leave the camp fire with N game minutes left, come back at N/2 (it burns on, with the wood it would have
            // then) and leave it again (a new N; lit afresh if it went out) and come back at 2N (out: ash and char as the model leaves them). The play time is held at the target
            // on the way home, so the thaw reads it exactly
            R.DropAll(); yield return Frames(10);
            yield return FireAway(axis, campW, homeW, 0.5);
            yield return FireAway(axis, campW, homeW, 2.0);
        }

        static IEnumerator FireAway(Vector3 axis, Vector3 campW, Vector3 homeW, double share)
        {
            string tag = share < 1 ? "N/2" : "2N";
            yield return GoTo(homeW + axis * 2f);
            var campL = Local(campW);
            if (FireNear(campL) == null)
            {
                var side = Vector3.Cross(Vector3.up, axis); var tw = Lay("twig", 0.05f, campL + Vector3.up * 0.02f, side);
                Lay("stick", 0.05f, campL + Vector3.up * 0.06f, axis); Lay("stick", 0.05f, campL + Vector3.up * 0.06f, axis + side);
                R.W.Light(tw, tw.Mid, true); yield return Seconds(20f);
            }
            var g0 = FireNear(campL); if (g0 == null) { Check($"away {tag}: a fire at camp to leave", false); yield break; }
            yield return Seconds(5f);
            yield return Glide(axis, 600f); yield return Frames(10);
            WoodFireRig.FrozenPage fp = null; int fi = -1;
            foreach (var f in R.FrozenPagesNow) for (int i = 0; i < f.Fires.Count; i++) if (fp == null || f.Fires[i].FrozeKw > fp.Fires[fi].FrozeKw) { fp = f; fi = i; }
            if (fp == null) { Check($"away {tag}: the camp fire frozen with its page", false); yield break; }
            var fr0 = fp.Fires[fi]; double n = fr0.DiesAt - fp.FrozenAt, target = fp.FrozenAt + n * share;
            float kg0 = R.HotKgAt(fp, fp.FrozenAt), kgP = R.HotKgAt(fp, target);
            var ids = new HashSet<int>(); foreach (var p in fp.Pieces) ids.Add(p.Id);
            Log($"  away {tag}: the fire left at {fr0.FrozeKw:0.0} kW, {kg0:0.00} kg burning, {fr0.FrozeKg:0.00} kg wood round it; dies in N = {n / 60.0:0.0} game min; back at {n * share / 60.0:0.0} min: {kgP:0.00} kg burning expected");
            int thw = R.PiecesThawed; WoodFireRig.FrozenFire fb = default; bool got = false;
            double away = -1;
            System.Action<WoodFireRig.FrozenPage, Vector3> on = (pg, c) => { if (pg == fp) { fb = pg.Fires[fi]; got = true; away = R.LastAwayS; } };
            R.PageBack += on; var toHome = Local(homeW + axis * 2f) - Me;
            yield return Glide(toHome, Flat(toHome).magnitude, () => { T.Ground.PlayTime = target; return got; });
            R.PageBack -= on; yield return Frames(2);
            float kgNow = 0f; int hotSegs = 0, ash = 0, charred = 0, piecesBack = 0;
            foreach (var p in R.W.Pieces)
            {
                if (!ids.Contains(p.Id)) continue; piecesBack++;
                foreach (var s in p.S) { if (s.S == SegState.Burning || s.S == SegState.Ember) { kgNow += s.Kg; hotSegs++; } else if (s.S == SegState.Ash) ash++; else if (s.Charred) charred++; }
            }
            string Segs() { var sb = new System.Text.StringBuilder(); foreach (var p in R.W.Pieces) { if (!ids.Contains(p.Id)) continue; foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) sb.Append($" [{p.Kind} {p.Cm:0}cm {s.S} {s.Kg:0.000}kg heat {s.Heat:0.00} rate {s.Rate:0.00} {s.Kw:0.00}kW Qo {s.QOther:0.00} need {R.W.KeepNeed(p.Cm):0.00}]"); } return sb.ToString(); }
            Log($"  away {tag} at the thaw:{Segs()}");
            float kgE = Mathf.Abs(kgNow - kgP) / Mathf.Max(0.01f, kgP);
            if (share < 1)
                Check($"away N/2: back after {away / 60.0:0.0} game min (N {n / 60.0:0.0}): the fire burns on, {fb.Kw:0.0} kW (left at {fr0.FrozeKw:0.0}), {kgNow:0.00} kg burning = {kgNow / Mathf.Max(0.01f, kg0) * 100f:0}% of what it left with (expected {kgP:0.00} kg, {kgE * 100f:0.0}% off); {hotSegs} hot segments",
                    got && System.Math.Abs(away - n * share) < 1.0 && fb.Kw > 0.1f && hotSegs > 0 && kgE < 0.01f && R.AwayFiresResumed > 0);
            else
                Check($"away 2N: back after {away / 60.0:0.0} game min (N {n / 60.0:0.0}): the fire is out ({fb.Kw:0.0} kW), {hotSegs} hot segments, {ash} ash, {charred} charred cold segments on {piecesBack} pieces back",
                    got && System.Math.Abs(away - n * share) < 1.0 && fb.Kw == 0f && hotSegs == 0 && R.AwayFiresOut > 0);
            for (int k = 0; k < 3; k++) { yield return Seconds(1f); Log($"  away {tag} {k + 1} s after:{Segs()}"); }
            var g1 = FireNear(Local(campW)); Check($"away {tag}: 3 s after, the model's camp fire {(g1 != null ? $"{g1.Kw:0.0} kW" : "none")}", share < 1 ? g1 != null && g1.Kw > 0.1f : g1 == null);
        }
    }
}
