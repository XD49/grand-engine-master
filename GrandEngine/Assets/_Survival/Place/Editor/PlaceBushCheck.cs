using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.CrashWatch;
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
    // The bushes in a real start of the forest: they stand where the sheet says, and picked ones stay picked through leaving, a load and the days. Needs item.berry_bush,1 and land.biomes_by_land,1 in the -mySwitches file.
    //   -executeMethod GE.Survival.Place.EditorTools.PlaceBushCheck.RunAndQuit -pbOut <file> [-pbSeed n]
    // Forced by the check: he is carried to the bush (30 m/s) and kept in health, the pick is LoopBushes' own code called without the key, and the days pass by moving the ground's play time.
    public static class PlaceBushCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("PBC " + s); File.AppendAllText(file, s + "\n"); }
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
        static BerryBush At(Vector2 a) { foreach (var b in LoopBushes.I.All) if (b && (new Vector2(b.transform.position.x, b.transform.position.z) - a).magnitude < 0.1f) return b; return null; }
        static IEnumerator All()
        {
            PlaceBushes pb = null; var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null) || !Places.Ready || !pb || pb.Listed == 0 && Places.Of("berry_bush").Count > 0) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); if (!pb) pb = Object.FindAnyObjectByType<PlaceBushes>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<GE.Survival.Camp.FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); /* he is carried down slopes at 30 m/s: the game took that for a fall and he died of it (31 Dec) */ yield return Frames(60); var spots = Places.Of("berry_bush"); double day = DayClock.CycleS(O.DaySettings.clock); var g = T.Ground; float Days() => Places.BackDays("berry_bush");
            Check(spots.Count > 0 && pb.Listed == spots.Count, $"{pb.Listed} bushes on the list, {spots.Count} by the sheet, back after {Days()} days of {day:0} s"); if (spots.Count == 0) yield break;
            PlaceSpot s = spots[0]; foreach (var q in spots) if ((q.At - new Vector2(Me.x, Me.z)).sqrMagnitude < (s.At - new Vector2(Me.x, Me.z)).sqrMagnitude) s = q; float far = (s.At - new Vector2(Me.x, Me.z)).magnitude; int near = 0; foreach (var q in spots) if ((q.At - new Vector2(Me.x, Me.z)).magnitude < PlaceBushes.NearM) near++;
            Check(pb.Standing == near, $"where he wakes {pb.Standing} stand, {near} lie within {PlaceBushes.NearM} m; the nearest is {far:0} m off"); Check(TakenThings.Count == 0 && TakenThings.InUse, "nothing is taken yet");
            yield return GoTo(s.At, 2f); var b = At(s.At); Check(b && b.Full, $"bush {s.Id} stands at its spot with berries"); if (!b) yield break; var at = b.transform.position; Say($"  its foot {at.y - g.GroundHeight(at.x, at.z):0.00} m over the ground, snow {g.SurfaceHeight(at.x, at.z) - g.GroundHeight(at.x, at.z):0.00} m, turned {b.transform.eulerAngles.y:0} (the sheet {s.TurnDeg:0})");
            string before = Path.Combine(Path.GetDirectoryName(file), "pb_before.sav"), after = Path.Combine(Path.GetDirectoryName(file), "pb_after.sav"); var pick = typeof(LoopBushes).GetMethod("Pick", BindingFlags.Instance | BindingFlags.NonPublic); ulong id = (ulong)s.Id; double Left() => TakenThings.DaysLeft("berry_bush", id, Days(), (float)day);
            Say("  " + O.SaveDebug(before)); yield return Frames(5); pick.Invoke(LoopBushes.I, new object[] { b }); yield return Frames(5); Check(!b.Full && TakenThings.Count == 1 && Left() > 19.9 && Left() <= 20.0, $"picked: bare, {TakenThings.Count} on the list, {Left():0.00} days left");
            Say("  " + O.LoadDebug(before)); yield return Frames(60); b = At(s.At); Check(b && b.Full && TakenThings.Count == 0, $"the save from before the picking: full again, {TakenThings.Count} on the list");
            pick.Invoke(LoopBushes.I, new object[] { b }); yield return Frames(5); g.PlayTime += 3 * day; yield return Frames(5); Say("  " + O.SaveDebug(after)); g.PlayTime += 30 * day; yield return Frames(10); b = At(s.At); Check(b && b.Full && TakenThings.Count == 0, "33 days after the picking: full, off the list");
            Say("  " + O.LoadDebug(after)); yield return Frames(60); b = At(s.At); Check(b && !b.Full && TakenThings.Count == 1 && System.Math.Abs(Left() - 17) < 0.1, $"the save from 3 days after the picking: bare, {Left():0.00} days left");
            var home = s.At; var away = home + (new Vector2(T.StartSite.x, T.StartSite.z) - home).normalized * (PlaceBushes.NearM + 60f); yield return GoTo(away, 2f); Check(!At(home), $"{PlaceBushes.NearM + 60f:0} m away it has no body"); yield return GoTo(home, 2f); b = At(home); Check(b && !b.Full, "back again: still bare");
            g.PlayTime += (Left() - 0.05) * day; yield return Frames(5); Check(!b.Full && TakenThings.Count == 1, "just short of 20 days: bare"); g.PlayTime += 0.1 * day; yield return Frames(10); Check(b && b.Full && TakenThings.Count == 0, "just past 20 days: berries again, off the list");
        }
    }
}
