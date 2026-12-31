using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Items;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // The hand rocks in a real start of the forest (ROCKS-BACK-1): a rock he picks up stays away, is kept in the save and lies there again after the days. Needs land.biomes_by_land,1 and forest.rocks_back,1 (or without it: as today) in the -mySwitches file.
    //   -executeMethod GE.Survival.Place.EditorTools.PlaceRocksCheck.RunAndQuit -pbOut <file> [-pbSeed n]
    // Forced by the check: he is carried (30 m/s, without the fall's hurt) and kept in health, a rock is taken by the rig's own Take without the key, and the days pass by moving the ground's play time.
    public static class PlaceRocksCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("PRC " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        public static void RunAndQuit()
        {
            file = Path.GetFullPath(Arg("-pbOut")); File.Delete(file); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-pbSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"=== seed {land.seed} ==="); Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); for (int k = 0; k < errors.Count && k < 8; k++) Say("  " + errors[k]); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) { cold.Health = 100f; }
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 Me => T.Player.transform.position;
        static IEnumerator GoTo(Vector2 to, float stopM)
        {
            while (true)
            {
                var d = to - new Vector2(Me.x, Me.z); if (d.magnitude <= stopM) break; var p = new Vector2(Me.x, Me.z) + d.normalized * Mathf.Min(30f * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude - stopM + 0.01f);
                T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); yield return null;
            }
            yield return Frames(60);
        }
        static ItemsRig I; static Vector2 at; static string key;
        static ItemThing Rock() { foreach (var t in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) if (t.Key == key) return t; return null; }
        static bool Lies => Rock(); static bool Listed => I.Taken.Contains(key);
        static int Rocks() { int n = 0; foreach (var t in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) if (t.Id == ItemsRig.BackId && (t.At - at).magnitude < 60f) n++; return n; }
        // the 64 m square the rock is laid with: made now?
        static bool Cell() { var made = (IDictionary)typeof(ItemsRig).GetField("made", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(I); var q = key.Split(':'); return made.Contains(new Vector2Int(int.Parse(q[0]), int.Parse(q[1]))); }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time < t + s) yield return null; }
        static IEnumerator Still() { yield return Frames(30); int k = 0; while (!I.Settled && k++ < 3000) yield return null; yield return Frames(30); }
        static void Shadow() { if (GE.Survival.Kept.KeptWorld.On) { var d = I.KeptCompare(); Check(d.Differences == 0, $"the store agrees with the list: {d}"); } }
        static IEnumerator All()
        {
            var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null) || !I) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); if (!I) I = Object.FindAnyObjectByType<ItemsRig>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); yield return Still();
            var g = T.Ground; double day = DayClock.CycleS(O.DaySettings.clock); bool on = ItemsRig.Back; int list0 = TakenThings.Count; Say($"the switch is {(on ? "on" : "off")}; back after {ItemsRig.BackDays} days of {day:0} s"); Check(TakenThings.InUse == on, $"the list of times is {(TakenThings.InUse ? "in use" : "not in use")}, {list0} on it");
            ItemThing rock = null; float best = 1e9f; foreach (var t in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) if (t.Id == ItemsRig.BackId && t.Cx != -999999) { float d = (t.At - new Vector2(Me.x, Me.z)).magnitude; if (d > 15f && d < best) { best = d; rock = t; } }
            Check(rock, "a hand rock lies near"); if (!rock) yield break; key = rock.Key; at = rock.At; var home = at; var start = new Vector2(T.StartSite.x, T.StartSite.z); var away = home + (home - start).normalized * 480f; int all = Rocks(); Say($"  {key} at {at.x:0.0}, {at.y:0.0}, {best:0} m from him; {all} rocks within 60 m");
            IEnumerator Trip() { yield return GoTo(away, 1f); yield return Still(); Check(!Lies && !Cell(), $"{(home - new Vector2(Me.x, Me.z)).magnitude:0} m away its square is not made ({Rocks()} rocks of the squares beside it still lie within 60 m of it); the ground's window {(T.Ground.Contains(home.x, home.y) ? "still holds" : "has left")} the place"); yield return GoTo(home, 1.5f); yield return Still(); }
            string before = Path.Combine(Path.GetDirectoryName(file), "prc_before.sav"), after = Path.Combine(Path.GetDirectoryName(file), "prc_after.sav");
            yield return GoTo(home, 1.5f); yield return Still(); Say("  " + O.SaveDebug(before)); yield return Frames(5);
            rock = Rock(); Check(rock && I.Take(rock), "he takes it"); yield return Frames(200); Check(!Lies && Listed && TakenThings.Count == list0 + (on ? 1 : 0), $"it is gone; {TakenThings.Count} on the list of times"); Shadow();
            yield return Trip(); Check(!Lies && Rocks() == all - 1, $"back again: {Rocks()} of {all} lie, the taken one does not"); Say("  " + O.SaveDebug(after)); yield return Frames(5);
            Say("  " + O.LoadDebug(before)); yield return Still(); yield return Frames(200); Check(Lies && !Listed && Rocks() == all, $"the save from before: it lies there, {Rocks()} of {all}"); Shadow();
            Say("  " + O.LoadDebug(after)); yield return Still(); yield return Frames(200); Check(!Lies && Listed && Rocks() == all - 1, $"the save from after: it does not, {Rocks()} of {all}"); Shadow();
            g = T.Ground; g.PlayTime += 19 * day; yield return Frames(200); yield return Trip(); Check(!Lies && Listed, "after 19 days: not there");
            g.PlayTime += 1.2 * day; yield return Secs(5f); /* the rig looks every 2 s */ yield return Still(); Check(!Lies, "after 20 days, while he stands there: nothing appears before his eyes"); Check(Listed == !on, on ? "  and it is off the list" : "  still on the list"); Shadow();
            yield return Trip(); rock = Rock(); if (!on) { Check(!rock, "off, as today: it does not come back"); yield break; }
            Check(rock && rock.At == home && Rocks() == all, $"away and back after 20 days: it lies there, {(rock ? (rock.At - home).magnitude : -1f):0.00} m from its place, {Rocks()} of {all}"); Shadow();
            yield return Trip(); Check(Lies && !Listed, "away and back once more: it still lies there, the page's old list does not take it again");
            string third = Path.Combine(Path.GetDirectoryName(file), "prc_third.sav"); Say("  " + O.SaveDebug(third)); yield return Frames(5); Say("  " + O.LoadDebug(third)); yield return Still(); yield return Frames(200); Check(Lies && !Listed && Rocks() == all, $"saved and loaded: it lies there, {Rocks()} of {all}"); Shadow();
            rock = Rock(); Check(rock && I.Take(rock), "he takes it a second time"); yield return Frames(200); yield return Trip(); Check(!Lies && Listed, "it stays away again: its days start anew");
        }
    }
}
