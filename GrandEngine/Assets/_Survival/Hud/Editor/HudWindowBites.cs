using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // WINDOW-BITES-1: four machines sent at him from 12 m with the one window open, at two places in one play.
    // A: beside the bench at the wake hull, as the window check did it. The director's "steel protects" holds there, so A is only printed.
    // B: open ground, 25 m or more from every solid of the wreck, each machine with a clear line to him before it is sent. There they
    // must bite, the window must stay open and must flash red.
    // Once a second each sent machine is logged: where it is, what it does, whether it sees him and what stands in the way.
    // Reads only: the patrol's private read-outs are asked by name, no rule of the game is changed. The rows come from -mySwitches.
    public static partial class HudGate
    {
        const float BiteFromM = 12f, OpenOffWreckM = 25f, BiteWaitS = 40f;
        const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

        public static void WindowBites()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1200;
            Begin("window_bites.txt", RunWindowBites());
        }

        static T Asked<T>(CrashWatchPatrol p, string method, params object[] with) => (T)typeof(CrashWatchPatrol).GetMethod(method, Hidden).Invoke(p, with);
        static T Held<T>(CrashWatchPatrol p, string field) => (T)typeof(CrashWatchPatrol).GetField(field, Hidden).GetValue(p);
        static bool LineTo(CrashWatchPatrol p, Vector3 from, Vector3 him, out string by)
        {
            bool clear = Asked<bool>(p, "LineClear", from + Vector3.up * 0.6f, him + Vector3.up * 1.1f); // the patrol's own sight line, eye to chest
            by = clear ? "" : Held<string>(p, "blockedBy");
            return clear;
        }
        static float FlatM(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static bool FoundBites, FoundFlash, hullProof; static int ThroughSteel;
        static readonly List<int> sent = new List<int>();
        static readonly List<int> sentGen = new List<int>();
        static bool StillMine(SwarmRig sw, int i) => sw.IsAlive(sent[i]) && sw.Gen[sent[i]] == sentGen[i];

        /// <summary>Four sent at him from there. Ends at the first bite and its flash, or after 40 s. Leaves the answer in FoundBites and FoundFlash</summary>
        static System.Action eachFrame; static bool callAgain; // the hull check: a call lasts some seconds only and the way round a wreck can be longer, so it calls again when none hunts
        static IEnumerator SendFour(string name, Vector3 from, SwarmLife life, string still)
        {
            FoundBites = FoundFlash = false; sent.Clear(); sentGen.Clear();
            var patrol = CrashWatchPatrol.I; var sw = life.GetComponent<SwarmRig>(); var own = Held<System.Array>(patrol, "own");
            var me = O.Valley.Player.transform.position;
            var before = new Dictionary<int, int>(); for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) before[k] = sw.Gen[k];
            int made = sw.SpawnGroup(from, me - from, 4, SwarmRig.Shape.Line);
            for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && !(before.TryGetValue(k, out int g) && g == sw.Gen[k])) { sent.Add(k); sentGen.Add(sw.Gen[k]); }
            life.enabled = true;
            yield return Frames(2);
            int called = life.Call(me, 60f), b0 = life.Bites, s0 = life.BitesBlocked, w0 = life.WindUps, f0 = Win.Flashes;
            string Say1() => $"bites {life.Bites - b0}, stopped by steel {life.BitesBlocked - s0}, wind-ups {life.WindUps - w0}";
            Log($"   --   {name}: he stands at ({me.x:0.0}, {me.y:0.00}, {me.z:0.0}), ground there {O.Valley.Ground.SurfaceHeight(me.x, me.z):0.00}, hull floor {CrashWatchRig.I.FloorTop(me.x, me.z):0.00}; {patrol.BodyNote(me)}. {made} sent from ({from.x:0.0}, {from.z:0.0}), {called} called, {before.Count} others alive; clock {O.Clock.Face}, night or fog {patrol.OwnDark}, in the forest {patrol.InWoods(me)}");
            float t0 = Time.time, next = 0f, alpha = 0f; int bitesHeard = b0;
            var lives = Object.FindObjectsByType<SwarmLife>(FindObjectsSortMode.None); int on = 0; foreach (var l in lives) if (l.enabled) on++;
            Log($"   --   {name}: the hunting script runs again {life.isActiveAndEnabled} ({on} of {lives.Length} in this world run), its machines held still {sw.Frozen}");
            var nearM = new float[sent.Count]; var nearUp = new float[sent.Count]; for (int i = 0; i < sent.Count; i++) nearM[i] = float.MaxValue;
            while (Time.time - t0 < BiteWaitS && !(life.Bites > b0 && Win.Flashes > f0))
            {
                Keep();
                var him = O.Valley.Player.transform.position;
                if (life.Bites > bitesHeard) { bitesHeard = life.Bites; if (life.LastBiter >= 0 && patrol.SteelBetween(sw.Pos[life.LastBiter], him)) ThroughSteel++; }
                for (int i = 0; i < sent.Count; i++) if (StillMine(sw, i)) { float d = FlatM(sw.Pos[sent[i]], him); if (d < nearM[i]) { nearM[i] = d; nearUp[i] = sw.Pos[sent[i]].y - him.y; } }
                eachFrame?.Invoke(); if (callAgain && life.Hunters == 0) life.Call(him, 60f);
                if (Time.time - t0 >= next)
                {
                    next += 1f; me = O.Valley.Player.transform.position;
                    Log($"   --   {name} {Time.time - t0:0} s: {Say1()}, hunting {life.Hunters}, {patrol.HuntNow}, map round ({sw.Site.x:0}, {sw.Site.z:0}), lost {life.Lost}, he is dying {Cold.Dying}");
                    for (int i = 0; i < sent.Count; i++)
                    {
                        int k = sent[i];
                        if (!StillMine(sw, i)) { Log($"          machine {k}: gone"); continue; }
                        var p = sw.Pos[k]; bool clear = LineTo(patrol, p, me, out string by);
                        Log($"          machine {k}: {FlatM(p, me):0.0} m off at ({p.x:0.0}, {p.z:0.0}), {p.y - me.y:+0.00;-0.00} m high; {own.GetValue(k)}, {sw.FlowNote(k)}, hunts {life.HuntOf(k) >= 0}, holds a bite {life.BiteOf(k) >= 0}; {(clear ? "clear line" : "NO line: " + by)}; steel between {patrol.SteelBetween(p, me)}; {patrol.BodyNote(p)}");
                    }
                }
                yield return null;
            }
            if (life.Bites > bitesHeard && life.LastBiter >= 0 && patrol.SteelBetween(sw.Pos[life.LastBiter], O.Valley.Player.transform.position)) ThroughSteel++;
            FoundBites = life.Bites > b0;
            float took = Time.time - t0;
            if (Win.Flashes > f0)
            {
                // the red as it stands in the drawn band, read over the frames after the bite; the picture is taken at the first red frame
                for (int i = 0; i < 6 && alpha <= 0.01f; i++) { alpha = Win.FlashBandColour.a; if (alpha <= 0.01f) yield return null; }
                FoundFlash = alpha > 0.01f && Win.FlashBandColour.r > Win.FlashBandColour.g;
                yield return Shot();
                string to = System.Environment.GetEnvironmentVariable("GE_WINDOW_OUT");
                if (!string.IsNullOrEmpty(to)) { Directory.CreateDirectory(to); File.WriteAllBytes(Path.Combine(to, still + ".png"), shot.EncodeToPNG()); Log($"still {still}.png"); }
            }
            Log($"   --   {name}: {Say1()} in {took:0.0} s; red flashes {Win.Flashes - f0}, the red {alpha:0.00}; the window {(Win.Open ? "open" : "SHUT")}");
            me = O.Valley.Player.transform.position;
            for (int i = 0; i < sent.Count; i++)
                Log($"          machine {sent[i]} at the end: {(StillMine(sw, i) ? $"{FlatM(sw.Pos[sent[i]], me):0.00} m from him, {sw.Pos[sent[i]].y - me.y:+0.00;-0.00} m high" : "gone")}; its nearest in the run {nearM[i]:0.00} m, {nearUp[i]:+0.00;-0.00} m high then (a bite needs {life.settings.meleeM:0.00} m and under 1.5 m of height)");
        }
        static void TakeAway(SwarmLife life) { var sw = life.GetComponent<SwarmRig>(); for (int i = 0; i < sent.Count; i++) if (StillMine(sw, i)) sw.Remove(sent[i]); sent.Clear(); sentGen.Clear(); }

        /// <summary>The proof asked by the Lead 31 Dec: is the machines' stored map of open and closed ground older than the rule it is made from? The map is copied, read again by
        /// the game's own ReadGround, and compared cell by cell. Only this check reads it again; the game does not</summary>
        static void ReadMapAgain(SwarmRig sw, Vector3 him)
        {
            T Of<T>(string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
            var was = (byte[])Of<byte[]>("open").Clone(); var ms = new List<string>();
            for (int i = 0; i < 3; i++) { var w = System.Diagnostics.Stopwatch.StartNew(); sw.ReadGround(); ms.Add($"{w.Elapsed.TotalMilliseconds:0.0}"); }
            var now = Of<byte[]>("open"); var fo = Of<Vector2>("fo"); float fc = Of<float>("fc"); int nx = sw.Nx, nz = sw.Nz, opened = 0, shut = 0, nearOpened = 0, nearShut = 0, nearSame = 0;
            for (int c = 0; c < now.Length; c++)
            {
                bool near = FlatM(new Vector3(fo.x + (c % nx + 0.5f) * fc, 0f, fo.y + (c / nx + 0.5f) * fc), him) <= 8f;
                if (was[c] == now[c]) { if (near) nearSame++; } else if (now[c] != 0) { opened++; if (near) nearOpened++; } else { shut++; if (near) nearShut++; }
            }
            int hx = Mathf.FloorToInt((him.x - fo.x) / fc), hz = Mathf.FloorToInt((him.z - fo.y) / fc), h = hz * nx + hx;
            Log($"   --   the machines' map read again ({nx} x {nz} cells of {fc:0.0} m; one full read takes {string.Join(", ", ms)} ms): {opened} cells were closed and are open, {shut} were open and are closed; within 8 m of him {nearOpened} opened, {nearShut} closed, {nearSame} the same. His own cell: was {(was[h] != 0 ? "open" : "CLOSED")}, is {(now[h] != 0 ? "open" : "CLOSED")}");
            Log("   --   the cells round him, north up: H him, . open, # closed, o was closed and is open, x was open and is closed");
            for (int z = Mathf.Min(nz - 1, hz + 9); z >= Mathf.Max(0, hz - 9); z--)
            {
                var row = new System.Text.StringBuilder("          ");
                for (int x = Mathf.Max(0, hx - 12); x <= Mathf.Min(nx - 1, hx + 12); x++) { int c = z * nx + x; row.Append(c == h ? 'H' : was[c] == now[c] ? now[c] != 0 ? '.' : '#' : now[c] != 0 ? 'o' : 'x').Append(' '); }
                Log(row.ToString());
            }
        }

        static bool OpenFound; static Vector3 OpenFrom;
        /// <summary>Puts him on the nearest open ground 25 m or more from every solid of the wreck, where four machines 12 m off all see him. Read from this world, no fixed place</summary>
        static IEnumerator ToOpenGround()
        {
            OpenFound = false; var r = CrashWatchRig.I; var patrol = CrashWatchPatrol.I; var sw = patrol.Swarm; var him = O.Valley.Player.transform.position;
            var solids = new List<Bounds>(); foreach (var c in r.CrashRoot.GetComponentsInChildren<Collider>()) if (c.enabled && !c.isTrigger && !c.attachedRigidbody && !CrashWatchRig.WalkBank(c) && c.name != "HULL_floor_fill") solids.Add(c.bounds);
            float OffWreck(Vector3 p) { float best = float.MaxValue; foreach (var b in solids) best = Mathf.Min(best, FlatM(b.ClosestPoint(new Vector3(p.x, b.center.y, p.z)), p)); return best; }
            float half = sw.settings.windowM * 0.5f - 4f; bool OnTheirMap(Vector3 p) => Mathf.Abs(p.x - sw.Site.x) < half && Mathf.Abs(p.z - sw.Site.z) < half;
            var tries = new List<Vector3>();
            for (float x = -half; x <= half; x += 4f) for (float z = -half; z <= half; z += 4f)
            {
                var p = new Vector3(sw.Site.x + x, 0f, sw.Site.z + z);
                if (!Asked<bool>(patrol, "Blocked", p) && OffWreck(p) >= OpenOffWreckM) tries.Add(p);
            }
            tries.Sort((a, b) => FlatM(a, him).CompareTo(FlatM(b, him)));
            Log($"   --   open ground: {solids.Count} solids of the wreck, {tries.Count} places on the machines' map {OpenOffWreckM:0} m or more from all of them");
            Vector3 last = new Vector3(float.MaxValue, 0f, 0f); int asked = 0; string why = "";
            foreach (var t in tries)
            {
                if (FlatM(t, last) < 8f) continue; if (++asked > 12) break; last = t;
                var at = t; at.y = r.GroundY(t.x, t.z) + 0.1f; O.Move.Place(at, 270f); yield return Kept(2);
                O.Move.Place(Ground(t), 270f); yield return Kept(1.5); // again on the fine ground, which has followed him by now
                var me = O.Valley.Player.transform.position; if (FlatM(me, t) > 2f) { why = "he did not stay there"; continue; }
                for (int a = 0; a < 360 && !OpenFound; a += 45)
                {
                    var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward; var side = Vector3.Cross(Vector3.up, way); bool ok = true;
                    for (int s = -1; s <= 1 && ok; s++)
                    {
                        var p = me + way * BiteFromM + side * (s * 3f); // the line of four is some 5 m wide
                        if (!OnTheirMap(p) || !O.Valley.Ground.Contains(p.x, p.z)) { ok = false; why = "off the map"; break; }
                        p = Ground(p); if (Mathf.Abs(p.y - me.y) > 1.5f) { ok = false; why = "too steep"; break; }
                        if (!LineTo(patrol, p, me, out string by)) { ok = false; why = by; break; }
                        for (int m = 1; m < 12 && ok; m++) if (Asked<bool>(patrol, "Blocked", Vector3.Lerp(p, me, m / 12f))) { ok = false; why = "closed ground on the way"; }
                    }
                    if (ok) { OpenFound = true; OpenFrom = Ground(me + way * BiteFromM); }
                }
                if (OpenFound) { Log($"   --   open ground: place {asked}, {OffWreck(me):0.0} m from the nearest solid of the wreck, {FlatM(me, r.SiteAt):0.0} m from its middle; clear lines from 12 m"); yield break; }
            }
            Log($"   --   open ground: none of {Mathf.Min(asked, 12)} places tried would do; the last because: {why}");
        }

        /// <summary>A, then B. He stands at the bench and the window is open when it begins; it ends with him on the open ground, the window open and the four of B alive</summary>
        static IEnumerator BitesAtBoth(SwarmLife life, bool proof = false)
        {
            var me = O.Valley.Player.transform.position;
            yield return SendFour("A, at the bench", Ground(me + new Vector3(BiteFromM, 0f, 0f)), life, "bites_a");
            Log($"   --   A, at the bench (printed only: steel protects him there): {(FoundBites ? "bitten" : "not bitten")}");
            TakeAway(life); life.enabled = false;
            yield return Kept(1);
            if (proof)
            {
                ReadMapAgain(life.GetComponent<SwarmRig>(), me); yield return Kept(1);
                yield return SendFour("A2, at the bench, map read again", Ground(me + new Vector3(BiteFromM, 0f, 0f)), life, "bites_a2");
                Log($"   --   A2, at the bench with the map read again (printed only): {(FoundBites ? "BITTEN" : "not bitten")}");
                TakeAway(life); life.enabled = false; yield return Kept(1);
            }
            yield return ToOpenGround();
            Say(OpenFound, "open ground 25 m or more from the wreck, with a clear line from 12 m");
            if (!OpenFound) yield break;
            yield return SendFour("B, open ground", OpenFrom, life, "window_attacked");
            Say(FoundBites && Win.Open, "B, open ground: the machines bite him and the window stays open");
            Say(FoundFlash && Win.Open, "B, open ground: the open window flashes red at the bite");
        }

        static IEnumerator RunWindowBites()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var patrol = CrashWatchPatrol.I; Say(patrol.EnsureSwarm(), "the swarm is in this world");
            if (!patrol.Swarm) yield break;
            if (mapProof) { yield return MapAsked(patrol); yield break; } // MAP-READ-1's check
            if (enemyPart != null) { yield return EnemyAsked(patrol); yield break; } // PATROL-PLAYER-1's check
            if (trunkProof) { yield return TrunksAsked(patrol); yield break; } // TRUNKS-BLOCK-1's check
            if (awayProof) { yield return PatrolMapAsked(patrol); yield break; } // PATROL-MAP-1's check
            if (twoProof) { yield return TwoSleepers(patrol); yield break; } // SLEEPER-MAP-1's check
            foreach (var l in Object.FindObjectsByType<SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var cs = CraftSlice.I;
            Say(OneWindow.On && CrashWatchPatrol.SearchOn && cs, $"seed {CrashWatchRig.I.T.Seed}, the play set is in: one window {OneWindow.On}, patrol search {CrashWatchPatrol.SearchOn}, forest sight {CrashWatchPatrol.ForestSight}, clear ground {CrashLayout.ClearGroundOn}, the crash site's crafting {(bool)cs}");
            if (!OneWindow.On || !cs) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);

            // the bench by hand and he beside it, as the window check has it
            if (CraftSlice.BenchByHammer)
            {   // grid.frame on (his full set): the bench is a piece of the hammer. He stands where the check always had him, the bench goes to its place at the hull first, else to clear ground round him
                var spot = cs.BenchAt; float yaw = cs.BenchYaw; O.Move.Place(Ground(spot + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(1.5);
                Lay(v, CraftSlice.BenchPays, CraftSlice.BenchCosts, v.BarSlots); yield return Frames(4); var me = O.Valley.Player.transform.position; cs.SetAt(spot, yaw, out string why); string first = why; bool atHull = cs.BenchSets > 0;
                for (int k = 0; k < 16 && cs.BenchSets == 0; k++) { float a = k * 45f; cs.SetAt(Ground(me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * (k < 8 ? 3.5f : 6f)), a + 180f, out why); }
                yield return Until(() => cs.BenchBuilt, 20); yield return Kept(4);
                Say(cs.BenchBuilt, $"grid.frame on: the bench set the hammer's way for {CraftSlice.BenchCosts} {CraftSlice.BenchPays}, {(atHull ? "at its place at the hull" : $"{FlatM(cs.BenchAt, me):0.0} m from him (its place at the hull: {first})")} ({cs.BenchNote}{(cs.BenchBuilt ? "" : "; last word: " + why)})");
            }
            for (int i = 0; i < 12 && !CraftSlice.BenchByHammer && !cs.CanBuildBench; i++) { Lay(v, CraftSlice.Metal, 1, v.BarSlots); if (i == 0) { O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(1.5); } }
            if (!CraftSlice.BenchByHammer) { bool built = cs.BuildBench(); yield return Kept(4); Say(built && cs.BenchBuilt, $"the bench built by hand ({cs.BenchNote})"); }
            if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(Win && Win.Open, $"{LoopModes.PackKeyName} opens the one window");
            if (!Win || !Win.Open) yield break;

            if (hullProof) yield return HullAsked(patrol, bag);
            else yield return BitesAtBoth(patrol.Life, true);
            patrol = CrashWatchPatrol.I; bag = Object.FindAnyObjectByType<LoopInventory>(); // a restart made new ones
            TakeAway(patrol.Life); patrol.Life.enabled = false;
            yield return Shut(bag);
            keepWell = false;
            CursorGate.Driven = false;
            GateInput.End();
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
