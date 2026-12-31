using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Core;
using GE.Survival.Snow;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // HULL-OPEN-1: may the machines come in through the open side of the hull (crash.hull_open)? One play, any seed (-hoSeed n), the rows from -mySwitches.
    // On: the stored map is what the rule says now; they bite him at the bench; with a wall between, no bite; the same after a loaded save and after a restart.
    // Off (the same check without the row): the box is never read again, and the numbers are printed to be laid beside the run of the game before this change.
    // Every place is found from this world. Reads only, but for the machines it sends.
    public static partial class HudGate
    {
        const string LandAsset = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"; // LoopSceneTools.Land() is out of this assembly's reach
        public static void HullOpen()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = seed; hullProof = true; ThroughSteel = 0;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1500;
            Begin("hull_open.txt", RunWindowBites());
        }

        /// <summary>The stored map beside the rule as it answers now, cell by cell, without writing it: how many differ, and whether he stands on an open cell</summary>
        static int MapDiffers(string when, CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; T Of<T>(string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
            var open = Of<byte[]>("open"); if (open == null) { Log($"   --   {when}: the map is not laid yet"); return -1; }
            var fo = Of<Vector2>("fo"); float fc = Of<float>("fc"); var gc = (SwarmGround)typeof(SwarmRig).GetProperty("GroundCall", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(sw); var feet = (GroundFeet)typeof(SwarmRig).GetProperty("Feet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(sw);
            int nx = sw.Nx, late = 0, shut = 0, closed = 0; uint sum = 2166136261; var him = O.Valley.Player.transform.position;
            for (int c = 0; c < open.Length; c++)
            {
                bool now = !gc.Closed(fo.x + (c % nx + 0.5f) * fc, fo.y + (c / nx + 0.5f) * fc, feet, sw.Blocked); bool was = open[c] != 0; if (!was) closed++; sum = (sum ^ open[c]) * 16777619;
                if (now && !was) late++; else if (was && !now) shut++;
            }
            int h = Mathf.FloorToInt((him.z - fo.y) / fc) * nx + Mathf.FloorToInt((him.x - fo.x) / fc); bool his = h >= 0 && h < open.Length && open[h] != 0;
            Log($"   --   {when}: the stored map has {closed} closed cells (mark {sum:x8}); the rule says otherwise in {late} closed and {shut} open ones; his own cell is {(his ? "open" : "CLOSED")}; read again after the floor heights {patrol.HullReads} time(s){(patrol.HullOpenNote == "" ? "" : ": " + patrol.HullOpenNote)}");
            return late + shut;
        }

        /// <summary>From where four are sent at him: 12 m off, on an open cell, the first of eight ways round</summary>
        static Vector3 SendFrom(CrashWatchPatrol patrol, Vector3 me)
        {
            for (int a = 90; a < 450; a += 45) { var p = Ground(me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * BiteFromM); if (O.Valley.Ground.Contains(p.x, p.z) && Mathf.Abs(p.y - me.y) < 3f && !Asked<bool>(patrol, "Blocked", p) && !Asked<bool>(patrol, "BodyIn", p.x, p.z, CrashWatchPatrol.BodyRoundM)) return p; }
            return Ground(me + Vector3.right * BiteFromM);
        }

        static bool WallFound; static Vector3 WallHim, WallIt;
        /// <summary>A place at the hull where he and a machine both have room, 1.0 to 1.2 m apart, with a wall of the wreck between them</summary>
        static void FindWall(CrashWatchPatrol patrol)
        {
            WallFound = false; var r = CrashWatchRig.I; var mid = r.HullBodyAt; float best = float.MaxValue; int tried = 0;
            bool Room(Vector3 p) => O.Valley.Ground.Contains(p.x, p.z) && !Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.35f);
            for (float x = -14f; x <= 14f; x += 0.4f) for (float z = -14f; z <= 14f; z += 0.4f)
            {
                var p = mid + new Vector3(x, 0f, z); p.y = Mathf.Max(r.GroundY(p.x, p.z), r.FloorTop(p.x, p.z)); float d = FlatM(p, mid); if (d >= best || !r.InCrashBox(p) || !Room(p)) continue; tried++;
                for (int a = 0; a < 360; a += 30)
                {
                    var q = p + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 1.1f; q.y = Mathf.Max(r.GroundY(q.x, q.z), r.FloorTop(q.x, q.z));
                    if (Mathf.Abs(q.y - p.y) > 0.8f || !Room(q) || !patrol.SteelBetween(q, p)) continue; best = d; WallHim = p; WallIt = q; WallFound = true; break;
                }
            }
            Log($"   --   a wall between: {(WallFound ? $"he at ({WallHim.x:0.0}, {WallHim.z:0.0}), {best:0.0} m from where he wakes, the machine at ({WallIt.x:0.0}, {WallIt.z:0.0})" : "no place found")} ({tried} places looked at)");
        }

        static IEnumerator Attack(string name, bool must)
        {
            var patrol = CrashWatchPatrol.I; var life = patrol.Life; var me = O.Valley.Player.transform.position;
            yield return SendFour(name, SendFrom(patrol, me), life, "hull_" + name.Substring(0, 1));
            if (must) Say(FoundBites, $"{name}: they reach him and bite"); else Log($"   --   {name}: {(FoundBites ? "bitten" : "not bitten")}");
            TakeAway(life); life.enabled = false; yield return Kept(1);
        }

        static IEnumerator HullAsked(CrashWatchPatrol patrol, LoopInventory bag)
        {
            bool on = CrashWatchPatrol.HullOpenOn; Log($"   --   crash.hull_open is {(on ? "ON" : "off")}, seed {CrashWatchRig.I.T.Seed}");
            int d = MapDiffers("the first start", patrol); if (on) Say(d == 0 && patrol.HullReads == 1, "the machines' map is what the rule says now, read once more"); else Say(patrol.HullReads == 0, "off: nothing is read again");
            if (on) Say(patrol.HullOpenNote.Contains("behind the black"), "that reading lay behind the black");
            yield return Attack("A, at the bench", on);
            if (!on) yield break;

            FindWall(patrol); Say(WallFound, "a place with the hull's wall between him and a machine");
            if (WallFound)
            {
                var sw = patrol.Swarm; var life = patrol.Life; O.Move.Place(WallHim, 0f); yield return Kept(1.5); var me = O.Valley.Player.transform.position;
                sent.Clear(); sentGen.Clear(); int k = sw.Spawn(WallIt, 0f); if (k >= 0) { sent.Add(k); sentGen.Add(sw.Gen[k]); }
                life.enabled = true; yield return Frames(2); life.Call(me, 60f);
                int b0 = life.Bites, s0 = life.BitesBlocked, w0 = life.WindUps, heard = b0, through = 0, close = 0; float t0 = Time.time, first = -1f; string way = "";
                while (k >= 0 && Time.time - t0 < 15f && life.Bites == b0)
                {
                    Keep(); yield return null; var him = O.Valley.Player.transform.position; if (!StillMine(sw, 0)) break; bool steel = patrol.SteelBetween(sw.Pos[k], him);
                    if (steel && FlatM(sw.Pos[k], him) <= life.settings.meleeM) close++;
                    if (life.Bites > heard) { heard = life.Bites; first = Time.time - t0; if (steel) through++; way = $"from ({sw.Pos[k].x:0.0}, {sw.Pos[k].z:0.0}), steel between {steel}"; }
                }
                Say(k >= 0 && FlatM(me, WallHim) < 0.6f && close > 0, $"he stood {FlatM(me, WallHim):0.00} m from that place; for {close} frames it was in biting reach with the wall between");
                Say(through == 0, $"no bite through the wall: {life.BitesBlocked - s0} stopped by it, {life.WindUps - w0} wind-ups, {life.Bites - b0} bite(s){(first < 0f ? "" : $" after {first:0.0} s, {way}")}");
                TakeAway(life); life.enabled = false; yield return Kept(1);
            }

            var save = Path.Combine(Path.GetTempPath(), "hull_open_check.sav");
            Log("   --   " + O.SaveDebug(save)); yield return Kept(1); Log("   --   " + O.LoadDebug(save)); yield return Kept(7); File.Delete(save);
            patrol = CrashWatchPatrol.I; patrol.EnsureSwarm(); yield return Kept(1);
            Say(MapDiffers("a save loaded", patrol) == 0, "after the load the map is what the rule says");

            if (Win && Win.Open) yield return Shut(bag);
            int runs = CrashWatchRestart.Count; Say(CrashWatchRestart.Go("the hull check"), "a restart is asked for"); keepWell = false;
            yield return Until(() => CrashWatchRestart.Count > runs && !CrashWatchRestart.BlackUp && (O = Object.FindAnyObjectByType<OneRig>()) && O.Ready && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid, 400);
            Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>(); keepWell = true;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            patrol = CrashWatchPatrol.I; yield return Kept(2); Say(patrol.EnsureSwarm(), "restarted: the swarm is in this world"); yield return Kept(7);
            foreach (var l in Object.FindObjectsByType<SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            d = MapDiffers("restarted", patrol); Say(d == 0, "after the restart the map is what the rule says");
            if (patrol.HullReads > 0) Say(patrol.HullOpenNote.Contains("behind the black"), "that reading lay behind the black");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Move.Place(CrashWatchRig.I.HullBodyAt, 0f); yield return Kept(1.5);
            yield return Attack("W, restarted, where he wakes", true);
            Say(ThroughSteel == 0, $"in the whole run no bite came through steel ({ThroughSteel})");
        }
    }
}
