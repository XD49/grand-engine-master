using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // In the crash world a death loads the scene again (CrashWatchRestart: the game's own rule), so the player a gate holds is gone and
    // its readings with him. A gate that is not about dying keeps him alive, says what he was hurt by, and ends in plain words if he dies.
    public static partial class LoopTools
    {
        static ColdBody aliveCold;
        static SwarmRig aliveSwarm;
        static float aliveHurt;
        static float aliveMost;
        static float aliveCold0;
        static float aliveSaidAt;
        static int aliveCleared;

        static void KeepAlive()
        {
            aliveCold = Object.FindAnyObjectByType<ColdBody>();
            aliveSwarm = Object.FindAnyObjectByType<SwarmRig>();
            aliveHurt = 0f;
            aliveMost = 0f;
            aliveCold0 = 0f;
            aliveCleared = 0;
            aliveSaidAt = Time.time;
            Debug.Log($"LOOPC he is kept alive in this gate: health and warmth held at 100, a raid's machines cleared (body {(bool)aliveCold}, swarm {(bool)aliveSwarm})");
            EditorApplication.update -= AliveTick;
            EditorApplication.update += AliveTick;
        }

        static void AliveTick()
        {
            if (!running)
            {
                EditorApplication.update -= AliveTick;
                return;
            }
            if (!EditorApplication.isPlaying) return;
            if (!aliveCold || aliveCold.Dying)
            {
                EditorApplication.update -= AliveTick;
                Check(false, aliveCold ? $"he died although he is kept alive: {aliveCold.Cause}" : "the crash world was loaded again under the gate: the player it held is gone");
                GateInput.End();
                LoopGun.GateAim = false;
                SleeperStart.Set(false);
                Done();
                return;
            }
            if (aliveSwarm && aliveSwarm.Count > 0)
            {
                aliveCleared += aliveSwarm.Count;
                aliveSwarm.Clear();
            }
            float hurt = 100f - aliveCold.Health;
            aliveHurt += hurt;
            aliveMost = Mathf.Max(aliveMost, hurt);
            aliveCold0 += 100f - aliveCold.Warmth;
            aliveCold.Health = 100f;
            aliveCold.Warmth = 100f;
            if (Time.time - aliveSaidAt < 10f) return;
            if (aliveHurt > 1f || aliveCleared > 0) Debug.Log($"LOOPC kept alive, the last 10 s: {aliveHurt:0} health taken from him (at most {aliveMost:0} in one frame), {aliveCold0:0.0} warmth, {aliveCleared} machines cleared");
            aliveHurt = 0f;
            aliveMost = 0f;
            aliveCold0 = 0f;
            aliveCleared = 0;
            aliveSaidAt = Time.time;
        }
    }
}
