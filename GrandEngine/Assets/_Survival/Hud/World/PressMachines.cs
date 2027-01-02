using System;
using GE.Survival.CrashWatch;
using GE.Survival.Loop.Grid;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Hud.World
{
    // GROUND-PRESS-1: the builder does not know the machines and they do not know the builder; this file sees both. When a block moves
    // the land, the machines read their map of it again; and the builder asks here whether a machine or a sleeper is in the way.
    // The same for what the crash owns: the work bench and the things frozen in ice go with the land, and no block goes under them.
    static class PressMachines
    {
        const float SleeperM = 1.5f; // how far a sleeper's own body and its ice reach from its middle (stand-in)
        const float MachineM = 0.9f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook()
        {
            GridBuild.Press.Moved = Moved;
            GridBuild.Press.Bar = Bar;
            GridBuild.Press.Rides = Rides;
        }

        static void Moved(Vector2 min, Vector2 max)
        {
            var s = SwarmRig.I;
            if (s)
                s.ReadGround(min - Vector2.one, max + Vector2.one);
        }

        static void Rides(LandPress.Change c, Func<Vector3, float, bool> onBuild)
        {
            var craft = CraftSlice.I;
            if (craft && craft.BenchBuilt && !onBuild(craft.BenchAt, craft.BenchAt.y))
            {
                float dy = c.At(craft.BenchAt.x, craft.BenchAt.z);
                if (dy != 0f)
                    craft.LandRode(dy);
            }
            foreach (var l in CrashWatchThaw.Shown)
            {
                if (!l.Root)
                    continue;
                var p = l.Root.position;
                float dy = c.At(p.x, p.z);
                if (dy == 0f)
                    continue;
                l.Root.position = p + Vector3.up * dy;
                if (l.Spot != null)
                    l.Spot.At += Vector3.up * dy;
            }
        }

        static string Bar(Vector3 at, float reach)
        {
            foreach (var z in SwarmSleeper.All)
                if (z && z.gameObject.activeInHierarchy && Off(z.transform.position, at) < reach + SleeperM)
                    return "a sleeper lies too near: the ground it is frozen in cannot move";
            var s = SwarmRig.I;
            if (s)
                for (int i = 0; i < s.Count; i++)
                    if (s.IsAlive(i) && Off(s.Pos[i], at) < MachineM)
                        return "a machine stands here";
            var craft = CraftSlice.I;
            if (craft && craft.BenchBuilt && Off(craft.BenchAt, at) < 0.5f + 0.5f * CraftSlice.BenchLongM)
                return "the work bench stands here: build beside it";
            foreach (var l in CrashWatchThaw.Shown)
                if (l.Root && Off(l.Root.position, at) < 0.5f + 0.5f * Mathf.Max(l.Site.Kind.Size.x, l.Site.Kind.Size.z))
                    return "something frozen in ice lies here: build beside it";
            return "";
        }

        static float Off(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    }
}
