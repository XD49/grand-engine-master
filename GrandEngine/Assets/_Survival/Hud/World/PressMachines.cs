using GE.Survival.Loop.Grid;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Hud.World
{
    // GROUND-PRESS-1: the builder does not know the machines and they do not know the builder; this file sees both. When a block moves
    // the land, the machines read their map of it again; and the builder asks here whether a machine or a sleeper is in the way.
    static class PressMachines
    {
        const float SleeperM = 1.5f; // how far a sleeper's own body and its ice reach from its middle (stand-in)
        const float MachineM = 0.9f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook()
        {
            GridBuild.LandMoved = Moved;
            GridBuild.LandBar = Bar;
        }

        static void Moved(Vector2 min, Vector2 max)
        {
            var s = SwarmRig.I;
            if (s)
                s.ReadGround(min - Vector2.one, max + Vector2.one);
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
            return "";
        }

        static float Off(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    }
}
