using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SHEET-PROOF-1 (Lead 12-27): the patrol's path and the moment it picks him up, written beside the walk gate. It only reads.
    // -cwTrace FILE with any crash gate. One row each half second of game time from his waking; '#' lines are events.
    // "Sees him" is the game's own rule (SwarmLife.Sight): a machine within the patrol's reach takes a hunt ticket on him, seen or not.
    // The run ends itself one second after he begins to die (after that the world starts again). The same file goes on both builds.
    public static partial class CwProbe
    {
        static StreamWriter trW; static float trNext, trWoke = -1f, trDie = -1f, trTree = -1f; static bool trSee; static int trBites, trAlive, trN; static Vector3 trGoal, trSite; static ColdBody trCb; static bool trOver;
        [InitializeOnLoadMethod]
        static void TraceOn()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwTrace"); if (i < 0 || i + 1 >= a.Length) return; trPath = a[i + 1]; EditorApplication.update += TraceTick;
        }
        static string trPath;
        static string V(Vector3 v) => string.Format(CultureInfo.InvariantCulture, "{0:0.0} {1:0.0}", v.x, v.z);
        static void Ev(string s) { trW.WriteLine($"# {Time.time - trWoke:0.00} {s}"); trW.Flush(); }
        static void TraceTick()
        {
            if (trOver || !running || !EditorApplication.isPlaying) return; var p = CrashWatchPatrol.I; if (!p) return; var t = T; if (!t || !t.Player) return;
            if (trW == null) { trW = new StreamWriter(trPath, false); trWoke = p.WokeAt; trN = 0; trW.WriteLine("t,hour,him_x,him_z,health,warmth,site_x,site_z,goal_x,goal_z,alive,hunters,biting,nearest_m,m0_x,m0_z,m0_do,m1_x,m1_z,m1_do,m2_x,m2_z,m2_do"); Ev($"patrol settings: {CrashWatchRig.I.S.patrolN} machines, {CrashWatchRig.I.S.patrolAfterAxeS:0.##} s after the axe or {CrashWatchRig.I.S.patrolAfterWakeS:0.##} s after waking, reach {CrashWatchRig.I.S.patrolReachM:0.##} m, health {CrashWatchRig.I.S.patrolHp:0.##}, bite {CrashWatchRig.I.S.patrolBiteHurt:0.##} every {CrashWatchRig.I.S.patrolBiteEveryS:0.##} s"); }
            if (!trCb) trCb = Object.FindAnyObjectByType<ColdBody>(); var me = t.Player.transform.position; var rig = p.Swarm; var life = p.Life;
            float near = 1e9f; int nk = -1; if (rig) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float d = Flat(rig.Pos[k] - me).magnitude; if (d < near) { near = d; nk = k; } }
            if (rig && rig.Count > trN) { Ev($"SPAWN {rig.Count - trN} machines, the first at ({V(rig.Pos[trN])}), he at ({V(me)}), {near:0.0} m off; their pace {(rig.Vel[trN]).magnitude:0.00} m/s now"); trN = rig.Count; trAlive = rig.Alive; }
            if (rig && Flat(rig.Site - trSite).magnitude > 1f) { trSite = rig.Site; Ev($"MAP round ({V(rig.Site)}); he at ({V(me)}), nearest {near:0.0} m"); }
            if (rig && Flat(rig.Target - trGoal).magnitude > 15f) { trGoal = rig.Target; Ev($"GOAL ({V(rig.Target)})"); }
            if (rig && rig.Alive < trAlive) { Ev($"KILLED: {rig.Alive} alive"); trAlive = rig.Alive; }
            if (life) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && life.HuntOf(k) >= 0) { if (!trSee) { trSee = true; Ev($"SEES HIM: machine {k} at ({V(rig.Pos[k])}), he at ({V(me)}), {Flat(rig.Pos[k] - me).magnitude:0.0} m; health {trCb.Health:0.0}, warmth {trCb.Warmth:0.0}; phase '{phase30}'"); } break; }
            if (life && life.Hunters == 0 && trSee) { trSee = false; Ev("LOST HIM"); }
            if (life && life.Bites != trBites) { trBites = life.Bites; Ev($"BITE {trBites}: health {trCb.Health:0.0}, warmth {trCb.Warmth:0.0}"); }
            if (trTree < 0f && phase30 == "carrying wood to the fire" && W && (W.Hands.Count > 0 || W.Dragged != null)) { trTree = Time.time; Ev($"HE TAKES THE TREE at ({V(me)}); nearest {near:0.0} m; health {(trCb ? trCb.Health : 0f):0.0}, warmth {(trCb ? trCb.Warmth : 0f):0.0}"); }
            if (trCb && trCb.Dying && trDie < 0f) { trDie = Time.time; Ev($"DIES at ({V(me)}): '{trCb.Cause}'; nearest {near:0.0} m; health {trCb.Health:0.0}, warmth {trCb.Warmth:0.0}; {(trTree >= 0f ? $"{Time.time - trTree:0.00} s after he took the tree" : "no tree taken yet")}; phase '{phase30}'"); }
            if (Time.time >= trNext || trDie == Time.time)
            {
                trNext = Time.time + 0.5f; var l = new List<string> { (Time.time - trWoke).ToString("0.00", CultureInfo.InvariantCulture), O.Clock != null ? O.Clock.Face : "-", V(me).Replace(' ', ','), (trCb ? trCb.Health : -1f).ToString("0.0", CultureInfo.InvariantCulture), (trCb ? trCb.Warmth : -1f).ToString("0.0", CultureInfo.InvariantCulture) };
                if (rig) { l.Add(V(rig.Site).Replace(' ', ',')); l.Add(V(rig.Target).Replace(' ', ',')); l.Add(rig.Alive.ToString()); l.Add(life ? life.Hunters.ToString() : "0"); l.Add(life ? life.Biting.ToString() : "0"); l.Add(near > 1e8f ? "-" : near.ToString("0.0", CultureInfo.InvariantCulture)); for (int k = 0; k < Mathf.Min(3, rig.Count); k++) l.Add(rig.IsAlive(k) ? V(rig.Pos[k]).Replace(' ', ',') + "," + rig.Doing[k] : ",,dead"); }
                trW.WriteLine(string.Join(",", l)); trW.Flush();
            }
            if (trDie >= 0f && Time.time - trDie > 1f) { trOver = true; trW.Close(); Say("TRACE: he died, the run ends here"); Done(0); }
        }
    }
}
