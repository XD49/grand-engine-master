using System;
using System.Reflection;
using UnityEngine;

namespace GE.Survival.Loop
{
    // BUILD-1: in the editor the plain Play button throws the switches of the sleeper world (CwPlainPlay, SleeperStart). Both are editor
    // code, so a built game started the old camp without them. This throws the same four, by the same names, when a BUILD starts.
    // The editor never runs it. Keep the list the same as SleeperStart.Switches (BuildKeep's check compares the two).
    public static class BuildStart
    {
        public static readonly (string type, string field)[] Switches =
        {
            ("GE.Survival.Loop.WorldPlayer", "PlayOn"),
            ("GE.Survival.CrashWatch.CrashWatchRig", "PlayOn"),
            ("GE.Survival.WatchBeam.WatchBeamRig", "ForceOn"),
            ("GE.Survival.WatchGaze.GazeRig", "ForceOn"),
        };
#if !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Throw()
        {
            int n = 0;
            foreach (var (type, field) in Switches)
            {
                FieldInfo f = null;
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType(type, false); if (t != null) { f = t.GetField(field, BindingFlags.Public | BindingFlags.Static); break; } }
                if (f == null || f.FieldType != typeof(bool)) { Debug.LogError($"BUILD start: the switch {type}.{field} is not in this build"); continue; }
                f.SetValue(null, true); n++;
            }
            Debug.Log($"BUILD start: the sleeper world, {n} of {Switches.Length} switches on");
        }
#endif
    }
}
