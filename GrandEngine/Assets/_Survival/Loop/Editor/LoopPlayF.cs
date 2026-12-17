using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // LOOP-F in the new world (director 12-17: mechanics are built and gated in Survival_Loop, Coder 4's scene on survival/oneworld).
    // Step F through the real input path only (GateInput: W + mouse to walk, the mouse to look, F / Q / the left button / a click on the
    // bench's list): a big tree of the camp felled with the axe, its stem cut into logs, logs carried home by the arms to the bench, the
    // sledge made there (a click on its line), pulled out on the rope, the rest of the logs laid on it, pulled home.
    // SET UP by the gate (earlier steps, gated on their own): the axe and the reeds in the pack, the bench built by home. Nothing else.
    // WINDOWED: Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlayF (records reports/loop/clip/loop_f.mp4,
    // not committed; sheets beside it).
    public static partial class LoopTools
    {
        public static string ClipFPath => System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../reports/loop/clip/loop_f.mp4"));
        const string SceneTools = "GE.Survival.LoopScene.EditorTools.LoopSceneTools, GE.Survival.LoopScene.Editor"; // Coder 4's; called, not edited

        public static void PlayF()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            if (st == null) { Debug.LogError("LOOPC F: LoopSceneTools not found (survival/oneworld's LoopScene/Editor)"); EditorApplication.Exit(1); return; }
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(PlayFRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator Aim(Vector3 at, float tol = 0.6f) => GateInput.LookAt(O.Valley.Camera, at, tol, 240);
        // the stand point beside a log, across its axis on his side
        static Vector3 Beside(WoodPiece p, float m)
        {
            var ax = Flat(p.B - p.A).normalized; var perp = Vector3.Cross(Vector3.up, ax); var pl = O.Valley.Player.transform.position;
            if (Vector3.Dot(perp, Flat(pl - p.Mid)) < 0f) perp = -perp; var s = p.Mid + perp * m; s.y = O.Valley.Ground.SurfaceHeight(s.x, s.z); return s;
        }

        // F on a log as a player does it: step round it till the crosshair is on that log (the fire rig's own aim: the thing the ray
        // hits first wins), then F; anything else taken by mistake is put down again (F lets a drag go, Q sets the hand's piece down)
        static bool tookLog; static string takeNote = "";
        static IEnumerator TakeLog(WoodPiece lg)
        {
            tookLog = false; takeNote = ""; var rig = W;
            float[] angs = { 0f, 180f, 35f, -35f, 145f, -145f, 70f, -70f };
            foreach (float ang in angs)
            {
                var ax = Flat(lg.B - lg.A).normalized; var perp = Quaternion.Euler(0f, ang, 0f) * Vector3.Cross(Vector3.up, ax);
                var at = lg.Mid + perp * 1.0f; at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
                yield return Walk(at, 0.3f, 40f); yield return Aim(lg.Mid); yield return Frames(3);
                if (rig.Aimed != lg) { takeNote += $"[{ang:0}: aimed {(rig.Aimed != null ? $"#{rig.Aimed.Id} {rig.Aimed.Kind} {rig.Aimed.Len:0.0}m" : "none")}] "; continue; }
                yield return GateInput.Tap(Key.F); yield return Frames(4);
                if (rig.Dragged == lg || rig.Hands.Contains(lg)) { tookLog = true; yield break; }
                takeNote += $"[{ang:0}: F took {(rig.Dragged != null ? "#" + rig.Dragged.Id + " dragged" : rig.Hands.Count > 0 ? "#" + rig.Hands[rig.Hands.Count - 1].Id + " in the hands" : "nothing")}] ";
                if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else if (rig.Hands.Count > 0) yield return GateInput.Tap(Key.Q);
                yield return Frames(4);
            }
        }

        // a play-size burst (9 tiles, one every `every` frames) due so the contact falls two thirds of the way in (the follow-through shows)
        static bool PlayDue(LoopSwing sw, float period, int every)
        {
            if (!sw || sw.Contacts.Count == 0 || period <= 0f) return false;
            return Time.time - sw.Contacts[sw.Contacts.Count - 1].At >= Mathf.Max(0f, period - 6f * every / 30f);
        }
        static void FeedFire()
        {
            var f = N.Camp; for (int i = 0; i < 2; i++) Stick(f + Quaternion.Euler(0f, 90f * i, 0f) * Vector3.right * 0.15f, 9f, 0.6f, 90f * i);
            Debug.Log($"LOOPC F set up: two thick sticks laid on the camp fire (gate, not the player): {N.CampKw():0.0} kW");
        }
        static IEnumerator PlayFRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || K == null || I == null || I.Inv == null || H == null || H.Big.Count == 0) && Time.time - t < 120f) yield return null;
            var h = H; var k = K; var inv = I; var rig = W; var ns = N; var o = O; var ls = k ? k.settings : null; var axe = rig ? rig.GetComponent<WoodAxe>() : null;
            Check(h != null && h.Big.Count > 0 && axe != null, $"Survival_Loop up in {Time.time - t:0} s: the haul on the rig, {(h ? h.Big.Count : 0)} big trees from the camp");
            if (h == null || h.Big.Count == 0 || axe == null) { Done(); yield break; }
            var fire = ns.Camp; var pl = o.Valley.Player.transform; var cam = o.Valley.Camera; var g = o.Valley.Ground;
            Time.captureFramerate = 30;
            yield return Seconds(1.5f);
            var rec = new GameObject("LOOP-F clip recorder").AddComponent<ClipRecorder>(); rec.Begin(ClipFPath, 1280, 720, 30);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"a left click locks the cursor (lockState {Cursor.lockState}, focused {Application.isFocused})");

            // ---------------- 0. the fist at play size (hands only: before the axe is in the kit) ----------------
            {
                var loop = rig.GetComponent<LoopRig>(); WoodAxe.Standing ft = null;
                if (loop && inv.Inv.CountOf("axe") == 0) foreach (var b in axe.Trees) if (b.Burnt && !b.Falling && (ft == null || Flat(b.At - pl.position).magnitude < Flat(ft.At - pl.position).magnitude)) ft = b;
                if (ft == null) Check(false, "the fist: no burnt tree standing (or the axe already in the kit)");
                else
                {
                    yield return Walk(Stop(ft.At, 1.4f + ft.ButtCm * 0.005f), 0.35f, 120f); yield return Aim(ft.At + Vector3.up * 1.2f);
                    var fsw = rig.GetComponent<LoopSwing>(); int f0 = fsw ? fsw.Contacts.Count : 0; float tf = Time.time; bool fp = false;
                    GateInput.Mouse(true);
                    int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id); int bf0 = loop.BurntFelled;
                    while (Time.time - tf < 120f && !(fp && !rec.BurstBusy && loop.BurntFelled > bf0)) { Warm(); if (!fp && fsw && fsw.Contacts.Count > f0 + 1 && PlayDue(fsw, loop.FistNeed, 4)) { fp = true; rec.BurstPlay("fist_play_size_3x3", 4); } yield return null; }
                    GateInput.Mouse(false); yield return Frames(10);
                    SwingCheck(fsw, f0, false, "the fist at a burnt tree (hands only), from his camera");
                    yield return Seconds(4f); // it falls and breaks by itself
                    var bk = new Dictionary<string, int>(); foreach (var p in rig.W.Pieces) if (p.Id > maxId && Flat(p.Mid - ft.At).magnitude < ft.H + 2f) { bk.TryGetValue(p.Name, out int c); bk[p.Name] = c + 1; }
                    string bs = ""; foreach (var kv in bk) bs += $"{kv.Value} {kv.Key}, ";
                    Check(loop.BurntFelled > bf0 && bk.Count > 0 && bk.Keys.All(n => n == "stick" || n == "kindling"), $"WOOD-4: the burnt tree broken by the fist breaks into sticks: {bs.TrimEnd(' ', ',')}");
                }
            }

            // ---------------- SET UP (earlier steps) ----------------
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", "axe");
            while (inv.Inv.CountOf("reeds") < ls.sledgeCord) if (inv.Inv.Add("reeds", "reeds") < 0) break;
            var toFire0 = Flat(fire - pl.position); var landSide = Flat(pl.position - fire).sqrMagnitude > 1f ? Flat(pl.position - fire).normalized : Vector3.forward;
            WoodAxe.Standing bt = null; foreach (var b in h.Big) if (!b.Falling && (bt == null || Flat(b.At - fire).magnitude < Flat(bt.At - fire).magnitude)) bt = b;
            // the bench 4 m off the fire, on the way to the tree (as he would set it), built (step E's own gate covers the building)
            var towardTree = Flat(bt.At - fire).normalized; var benchAt = fire + Quaternion.Euler(0f, 35f, 0f) * towardTree * 4f; benchAt.y = g.SurfaceHeight(benchAt.x, benchAt.z);
            k.StartBench(); yield return null; yield return null;
            if (k.TheBench != null) { k.TheBench.At = benchAt; k.TheBench.Yaw = Mathf.Atan2(towardTree.x, towardTree.z) * Mathf.Rad2Deg + 90f; }
            k.SetBench(); typeof(LoopCraft).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(k, new object[] { k.TheBench });
            typeof(LoopCraft).GetMethod("Pose", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(k, new object[] { k.TheBench });
            yield return null;
            var bench = k.TheBench.At;
            FeedFire(); // set up: the camp fire kept alive through this long step (the run over is not this step's test)
            Check(k.TheBench.Built && inv.Inv.CountOf("axe") == 1 && inv.Inv.CountOf("reeds") >= ls.sledgeCord, $"set up: the bench built {Flat(bench - fire).magnitude:0.0} m from the fire, the axe and {inv.Inv.CountOf("reeds")} reeds in the pack");
            int axeAt = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") { axeAt = i; break; }
            Check(axeAt >= 0, $"the axe on the bar (place {axeAt + 1})");
            if (axeAt < 0) { rec.End(); Done(); yield break; }

            // ---------------- 1. out to the big tree, fell it ----------------
            float treeM = Flat(bt.At - fire).magnitude; var toTree = Flat(bt.At - pl.position).normalized;
            var stand = bt.At - toTree * 1.2f; float tw = Time.time; float s0 = B.StaminaSpent;
            yield return Walk(stand, 0.5f, 200f);
            Check(Flat(pl.position - bt.At).magnitude < 2.2f, $"walked out to the big tree ({treeM:0} m from the fire, {bt.ButtCm:0} cm, {bt.H:0} m) by W + the mouse in {Time.time - tw:0} s");
            yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.6f);
            yield return Aim(bt.At + Vector3.up * 1.5f);
            var sw = Object.FindAnyObjectByType<LoopSwing>(); int c0 = sw ? sw.Contacts.Count : 0;
            float tc = Time.time; GateInput.Mouse(true); bool burst = false, sidePlay = false;
            while (!bt.Falling && Time.time - tc < 400f)
            {
                Warm(); if (!burst && Time.time - tc > 8f && SwingBurstDue(sw, c0, AxePeriod())) { burst = true; rec.Burst("axe_side_standing_tree_30frames"); }
                else if (burst && !sidePlay && !rec.BurstBusy && Time.time - tc > 16f && PlayDue(sw, AxePeriod(), 4)) { sidePlay = true; rec.BurstPlay("axe_side_play_size_3x3", 4); }
                if ((int)(Time.time - tc) % 20 == 0 && Time.frameCount % 30 == 0) yield return Aim(bt.At + Vector3.up * 1.5f, 1.5f); // he keeps it under the crosshair
                yield return null;
            }
            GateInput.Mouse(false); while (rec.BurstBusy) yield return null;
            float fellS = Time.time - tc;
            Check(bt.Falling && h.StrikesOn(bt) >= ls.bigFellStrikes, $"the big tree felled by the held left mouse with the axe: {h.StrikesOn(bt)} strikes (bigFellStrikes {ls.bigFellStrikes}) in {fellS:0} s");
            SwingCheck(sw, c0, true, true, "the big tree, standing (axe)");
            for (float w = 0f; w < 4f; w += Time.deltaTime) { Warm(); yield return null; }
            var stem = axe.LastStem;
            Check(stem != null && rig.W.Pieces.Contains(stem) && stem.Cm >= ls.logMinCm, $"it did not shatter: one stem {(stem != null ? $"{stem.Len:0.0} m, {stem.Cm:0} cm" : "none")} on the ground");

            // ---------------- 2. the stem into logs (the cut ring offers logLenM) ----------------
            int Logs(out List<WoodPiece> l) { l = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (!p.Held && !p.Carried && h.IsLog(p) && Flat(p.Mid - bt.At).magnitude < 25f && Flat(p.Mid - k.TheBench.At).magnitude > ls.benchLogReachM + 0.5f) l.Add(p); return l.Count; }
            int cuts = 0; float cutT0 = Time.time; bool cutBurst = false;
            for (int guard = 0; guard < 16; guard++)
            {
                WoodPiece s2 = null; foreach (var p in rig.W.Pieces) if (!p.Held && p.Cm >= ls.logMinCm && p.Len > ls.logLenM + 0.3f && Flat(p.Mid - bt.At).magnitude < 25f && (s2 == null || p.Len > s2.Len)) s2 = p;
                if (s2 == null) break;
                var at = s2.A + (s2.B - s2.A).normalized * ls.logLenM; var ax = Flat(s2.B - s2.A).normalized; var perp = Vector3.Cross(Vector3.up, ax);
                if (Vector3.Dot(perp, Flat(pl.position - at)) < 0f) perp = -perp;
                yield return Walk(at + perp * 1.0f, 0.35f, 60f);
                yield return Aim(at + Vector3.up * s2.R);
                int n0 = rig.W.Pieces.Count; float t1 = Time.time; GateInput.Mouse(true); int cc0 = sw ? sw.Contacts.Count : 0;
                while (rig.W.Pieces.Count == n0 && Time.time - t1 < 90f) { Warm(); if (cuts == 0 && !cutBurst && SwingBurstDue(sw, cc0, AxePeriod())) { cutBurst = true; rec.Burst("axe_overhead_lying_log_30frames"); } yield return null; }
                GateInput.Mouse(false); while (rec.BurstBusy) yield return null; yield return Frames(4); cuts++;
                if (cuts == 1) SwingCheck(sw, cc0, true, false, "the first cut, a stem lying on the ground (axe)");
                if (rig.W.Pieces.Count == n0) { Debug.Log($"LOOPC F cut: no cut in 90 s on stem #{s2.Id} ({s2.Len:0.0} m); axe target {axe.Label}"); break; }
            }
            int nl = Logs(out var logs); string lens = ""; foreach (var p in logs) lens += $"{p.Len:0.00}m/{p.Cm:0}cm/{p.Kg:0}kg ";
            Check(nl >= ls.sledgeLogs + 2, $"cut into logs by the held left mouse: {cuts} cuts in {Time.time - cutT0:0} s, {nl} logs ({lens})");
            yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.4f); // the axe away: empty hands
            Check(inv.Inv.Selected != axeAt || !k.AxeInHand, "the axe put away by its number again (empty hands)");

            // ---------------- 3. logs home by the arms, to the bench ----------------
            FeedFire();
            var by = new List<WoodPiece>(); float armT = 0f, armM = 0f; int bagBefore = inv.Inv.Total; bool noRunSeen = true, everInv = false;
            var skip = new HashSet<WoodPiece>(); int carriedArms = 0;
            for (int trip = 0; by.Count < ls.sledgeLogs && trip < 8; trip++)
            {
                Logs(out var left); left.RemoveAll(skip.Contains); if (left.Count == 0) break;
                left.Sort((a, b) => Flat(a.Mid - pl.position).magnitude.CompareTo(Flat(b.Mid - pl.position).magnitude)); var lg = left[0];
                yield return Walk(Beside(lg, 0.9f), 0.3f, 120f);
                yield return TakeLog(lg);
                Debug.Log($"LOOPC F on a log #{lg.Id}: {(tookLog ? "taken" : "NOT taken")} {takeNote}");
                bool held = rig.Dragged == lg || rig.Hands.Contains(lg); everInv |= inv.Inv.Total != bagBefore;
                if (trip == 0) Check(held && inv.Inv.Total == bagBefore && h.NoRun, $"F on a log ({lg.Kg:0} kg, {lg.Cm:0} cm, {lg.Len:0.0} m), the crosshair on it: {(rig.Dragged == lg ? "dragged by one end" : rig.Hands.Contains(lg) ? "in the arms, alone" : "NOT taken: " + inv.AimNote())}; the inventory {bagBefore} -> {inv.Inv.Total} (a log never goes in); no run {h.NoRun}");
                if (!held) { skip.Add(lg); continue; }
                var drop = bench + Quaternion.Euler(0f, 50f * trip - 60f, 0f) * Flat(fire - bench).normalized * -2.0f; drop.y = g.SurfaceHeight(drop.x, drop.z);
                float ta = Time.time; var p0 = pl.position; if (trip == 0) rec.Burst("log_across_arms_30frames"); else if (trip == 1) rec.BurstPlay("log_across_arms_play_size_3x3", 8);
                bool inArms = rig.Hands.Contains(lg); float tiltMax = 0f, offMax = 0f, hMin = 9f, hMax = -9f; int smp = 0;
                var wkA = Walk(drop, 0.5f, 300f);
                while (wkA.MoveNext())
                {
                    if (inArms && rig.Hands.Contains(lg) && Time.time - ta > 1.5f) // after the lift
                    {
                        var ax = (lg.B - lg.A).normalized; var fw = Quaternion.Euler(0f, cam.Yaw, 0f) * Vector3.forward;
                        tiltMax = Mathf.Max(tiltMax, Mathf.Asin(Mathf.Clamp01(Mathf.Abs(ax.y))) * Mathf.Rad2Deg);
                        offMax = Mathf.Max(offMax, Mathf.Asin(Mathf.Clamp01(Mathf.Abs(Vector3.Dot(Flat(ax).normalized, fw)))) * Mathf.Rad2Deg);
                        float hy = lg.Mid.y - pl.position.y; hMin = Mathf.Min(hMin, hy); hMax = Mathf.Max(hMax, hy); smp++;
                    }
                    yield return wkA.Current;
                }
                noRunSeen &= h.NoRun;
                if (inArms) { carriedArms++; Check(smp > 30 && tiltMax < 10f && offMax < 15f && hMin > 0.7f && hMax < 1.4f, $"log #{lg.Id} ({lg.Kg:0} kg) carried across the arms: at most {tiltMax:0} deg off level, {offMax:0} deg off across the body, its middle {hMin:0.00}-{hMax:0.00} m over his feet ({smp} frames)"); }
                armT += Time.time - ta; armM += Flat(pl.position - p0).magnitude; while (rec.BurstBusy) yield return null;
                yield return Aim(drop + Flat(drop - pl.position).normalized * 0.8f);
                if (rig.Dragged == lg) yield return GateInput.Tap(Key.F); else yield return GateInput.Tap(Key.Q);
                yield return Seconds(0.8f);
                if (!lg.Held && !lg.Carried && Flat(lg.Mid - bench).magnitude <= ls.benchLogReachM) by.Add(lg); else Debug.Log($"LOOPC F trip {trip}: the log is {Flat(lg.Mid - bench).magnitude:0.0} m from the bench, held {lg.Held}, carried {lg.Carried}");
                if (by.Count < ls.sledgeLogs) yield return Walk(bt.At - toTree * 3f, 1.0f, 200f);
            }
            Check(carriedArms >= ls.sledgeLogs, $"every log home in the arms, across them (none dragged): {carriedArms} of {ls.sledgeLogs}");
            Check(by.Count >= ls.sledgeLogs && !everInv && noRunSeen, $"logs home by the arms: {by.Count} by the bench (asked {ls.sledgeLogs}), {armM:0} m in {armT:0} s loaded ({armM / Mathf.Max(1f, armT):0.00} m/s), never in the inventory, no run while carried");

            // ---------------- 4. the bench: the sledge ----------------
            yield return Walk(bench + Flat(fire - bench).normalized * 1.6f, 0.3f, 60f);
            yield return Aim(bench + Vector3.up * 0.4f);
            yield return GateInput.Tap(Key.F); yield return Frames(4);
            Check(k.ListShown && k.BenchList().Contains("READY") && !CursorGate.Locked, $"F on the bench: the list, the cursor free: {k.BenchList().Replace("\n", " | ")}");
            var list = inv.ListRect; var hud = list ? list.GetComponentInParent<Canvas>() : null;
            if (list) yield return GateInput.ClickOn(list, hud && hud.renderMode != RenderMode.ScreenSpaceOverlay ? hud.worldCamera : null);
            yield return Frames(4);
            var sl = h.TheSledge;
            Check(k.SledgeMade && sl != null && k.BenchList().Contains("nothing more yet"), $"a left click on the list's SLEDGE line: the sledge made {(sl != null ? Flat(sl.At - bench).magnitude : -1f):0.0} m off the bench; reeds left {inv.Inv.CountOf("reeds")}");
            yield return GateInput.Tap(Key.F); yield return Frames(4); // F closes the list
            yield return GateInput.Click(); yield return Frames(3); // the cursor locked again (the click in the game view)
            if (sl == null) { rec.End(); Done(); yield break; }

            FeedFire();
            // ---------------- 5. the rope, out with the empty sledge, the rest of the logs on it ----------------
            Vector3 SF() => Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.forward;
            yield return Walk(sl.Front.position + SF() * 1.0f, 0.3f, 60f);
            yield return Aim(sl.Front.position);
            yield return GateInput.Tap(Key.F); yield return Frames(4);
            Check(h.Roped && h.NoRun, "F on the sledge's front: the rope in the hand (no run)");
            Logs(out var rest); var restAt = rest.Count > 0 ? rest[0].Mid : bt.At;
            float tso = Time.time; yield return Walk(restAt - toTree * 3f, 1.0f, 300f); float outS = Time.time - tso;
            Check(Flat(sl.At - pl.position).magnitude < ls.ropeM + 1.5f && sl.TravelM > treeM * 0.6f, $"the empty sledge pulled out on the rope: it followed {sl.TravelM:0} m in {outS:0} s");
            yield return GateInput.Tap(Key.F); yield return Frames(4); Check(!h.Roped, "F: the rope let go");
            int want = Mathf.Min(ls.sledgeCap, rest.Count);
            for (int guard = 0; guard < 10 && sl.Load.Count < want; guard++)
            {
                Logs(out var lft); if (lft.Count == 0) break;
                lft.Sort((a, b) => Flat(a.Mid - sl.At).magnitude.CompareTo(Flat(b.Mid - sl.At).magnitude)); var lg = lft[0];
                yield return Walk(Beside(lg, 0.9f), 0.3f, 60f); yield return TakeLog(lg);
                if (!tookLog) { Debug.Log($"LOOPC F: log #{lg.Id} not taken {takeNote}"); continue; }
                var side = sl.At + Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.right * 1.4f;
                yield return Walk(side, 0.3f, 60f); yield return Aim(sl.At + Vector3.up * 0.2f);
                yield return GateInput.Tap(Key.F); yield return Frames(4);
            }
            Check(want > 0 && sl.Load.Count == want, $"F with a log at the sledge: laid on ({sl.Load.Count} of the {rest.Count} logs left, cap {ls.sledgeCap}; {h.LoadKg:0} kg)");

            // ---------------- 6. home on the rope ----------------
            yield return Walk(sl.Front.position + SF() * 1.0f, 0.3f, 60f); yield return Aim(sl.Front.position);
            yield return GateInput.Tap(Key.F); yield return Frames(4);
            var home = bench + Flat(fire - bench).normalized * 1.5f + Vector3.Cross(Vector3.up, Flat(fire - bench).normalized) * 2.5f;
            float pullSum = 0f; int pullN = 0; float tsh = Time.time; rec.Burst("sledge_home_30frames");
            var wk = Walk(home, 0.8f, 400f); while (wk.MoveNext()) { pullSum += h.PullKg; pullN++; yield return wk.Current; }
            while (rec.BurstBusy) yield return null;
            float homeS = Time.time - tsh;
            Check(h.Roped && Flat(sl.At - home).magnitude < ls.ropeM + 3f && sl.Load.Count == want, $"{sl.Load.Count} logs home on the sledge in one trip: {homeS:0} s, pull {pullSum / Mathf.Max(1, pullN):0} kg on average, the sledge {Flat(sl.At - fire).magnitude:0} m from the fire");
            yield return GateInput.Tap(Key.F); yield return Frames(4);
            var back = sl.At - SF() * 1.6f; yield return Walk(back, 0.3f, 60f); yield return Aim(sl.At + Vector3.up * 0.2f);
            int ld0 = sl.Load.Count; yield return GateInput.Tap(Key.F); yield return Frames(4);
            Check(sl.Load.Count == ld0 - 1, $"F on the sledge's back, empty hands: one log off beside it ({sl.Load.Count} left)");

            // ---------------- 7. WOOD-4: a round + the axe = 6 split logs; the four names on screen ----------------
            {
                WoodPiece rd = null; foreach (var p in rig.W.Pieces) if (p.Kind == "round" && !p.Held && !p.Carried && !p.AnyHot && !sl.Load.Contains(p) && (rd == null || Flat(p.Mid - pl.position).magnitude < Flat(rd.Mid - pl.position).magnitude)) rd = p;
                Check(rd != null, $"the big tree's 1 m cuts are rounds: {(rd != null ? $"#{rd.Id} {rd.Cm:0} cm x {rd.Len:0.0} m, {rd.Kg:0} kg, shown as '{rd.Name}'" : "none lying")}");
                if (rd != null)
                {
                    yield return Walk(Beside(rd, 1.0f), 0.3f, 60f);
                    if (!k.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.6f); }
                    yield return Aim(rd.Mid + Vector3.up * rd.R); yield return Frames(3);
                    string label = axe.Label; float rkg = rd.Kg; int sp0 = axe.Splits, n0 = axe.LogsMade.Count; float tsp = Time.time;
                    GateInput.Mouse(true);
                    while (axe.Splits == sp0 && Time.time - tsp < 90f) { Warm(); yield return null; }
                    GateInput.Mouse(false); yield return Frames(10);
                    var made = new List<WoodPiece>(); for (int i = n0; i < axe.LogsMade.Count; i++) made.Add(axe.LogsMade[i]);
                    float kgs = 0f; bool allSplit = made.Count > 0; foreach (var m in made) { kgs += m.Kg; allSplit &= m.Kind == "log" && m.Name == "split log"; }
                    Check(axe.Splits > sp0 && made.Count == 6 && allSplit, $"the axe on the round (the axe's label '{label}', held left mouse): split into {made.Count} split logs in {Time.time - tsp:0} s, {kgs / Mathf.Max(1, made.Count):0.0} kg each ({rkg:0} kg round)");
                    if (made.Count > 0)
                    {
                        if (k.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.4f); }
                        yield return Aim(made[0].Mid); yield return Frames(4);
                        Check(rig.AimLabel.StartsWith("split log"), $"on screen, the crosshair on one: '{rig.AimLabel.Split('\n')[0]}'");
                    }
                }
                var kinds = new Dictionary<string, int>(); int scat = 0;
                foreach (var p in rig.W.Pieces) { kinds.TryGetValue(p.Name, out int c); kinds[p.Name] = c + 1; }
                string all = ""; foreach (var kv in kinds) all += $"{kv.Value} {kv.Key}, ";
                bool noBranch = true; foreach (var p in rig.W.Pieces) if (p.Kind == "branch") noBranch = false;
                var loop = rig.GetComponent<LoopRig>(); var sc = loop ? loop.TheScatter : null;
                bool scatOk = true; if (sc != null) foreach (var p in sc.Pieces) { scat++; scatOk &= p.Kind == "twig" || p.Kind == "stick"; }
                Check(noBranch && scatOk, $"no branch anywhere; the ground scatter only kindling and sticks ({scat} laid{(sc == null ? ", scatter not found" : "")}); in the world: {all.TrimEnd(' ', ',')}");
            }

            yield return Seconds(1f);
            float secs = rec.Seconds; rec.End(); Object.Destroy(rec.gameObject);
            Debug.Log($"LOOPC F clip: {secs:0} s, {ClipFPath}");
            Done();
        }
        // one axe swing, s (the dig rig's own timing: up + strike + back)
        static float AxePeriod() => O.Dig ? O.Dig.SwingSeconds(GE.Survival.Dig2.Dig2Tool.Axe) : 1.2f;
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
    }
}
