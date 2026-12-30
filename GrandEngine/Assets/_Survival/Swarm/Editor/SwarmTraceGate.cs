using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-CLIMB-1: "OFF equals today". The swarm playground at a fixed frame length, the maps made whole in one frame, one seed: 40 machines at a closed 3 m wall round him, 40 s.
    // Writes where every machine is each second. This file knows nothing of the climb, so it runs on the code before it too; the two files must be the same.
    //   -batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmTraceGate.Go -traceOut <file>
    public static class SwarmTraceGate
    {
        static int n; static double t0; static readonly List<string> lines = new List<string>(); static SwarmRig rig; static SwarmLife life;
        public static void Go()
        {
            SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath); t0 = EditorApplication.timeSinceStartup; n = -1; lines.Clear();
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static int seen = -1;
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Debug.Log("SWARMTRACE timeout"); End(2); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == seen) return; seen = Time.frameCount;
            try { Frame(); } catch (System.Exception e) { Debug.Log("SWARMTRACE EXCEPTION " + e); End(3); }
        }
        static void Frame()
        {
            Time.captureFramerate = 30; if (!rig) { rig = Object.FindAnyObjectByType<SwarmRig>(); return; } if (rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f; }
            if (Time.frameCount < 200) return; n++; var me = new Vector3(20f, 0f, -45f); me.y = rig.Host.Ground.SurfaceHeight(me.x, me.z);
            if (n == 0)
            {
                life = rig.GetComponent<SwarmLife>(); rig.settings.flowBudgetMs = 1e6f;
                for (int a = -4; a <= 4; a++) for (int s = 0; s < 4; s++) for (int y = 0; y < 2; y++)
                        {
                            if (s >= 2 && Mathf.Abs(a) == 4) continue; bool ax = s < 2; float o = s % 2 == 0 ? -4f : 4f; var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            go.transform.position = me + new Vector3((ax ? a : o) + 0.5f, 0.75f + y * 1.5f, (ax ? o : a) + 0.5f); go.transform.localScale = new Vector3(ax ? 0.98f : 0.3f, 1.5f, ax ? 0.3f : 0.98f); go.AddComponent<SwarmWallCell>().hp = 400f;
                        }
                GE.Survival.Core.BreakCells.Changed(); rig.Host.Player.Place(me + Vector3.up * 0.1f, 0f); return;
            }
            Random.InitState(4711 + n); // every frame: something that goes by the real clock draws from the same dice
            if (n < 60) return; if (n == 60) { Random.InitState(4711); rig.Clear(); rig.SpawnGroup(On(20f, -68f), Vector3.forward, 20, SwarmRig.Shape.Clump); rig.SpawnGroup(On(45f, -45f), Vector3.left, 20, SwarmRig.Shape.Line); }
            if (n % 30 == 0) { ulong h = 1469598103934665603UL; for (int k = 0; k < rig.Count; k++) { var p = rig.Pos[k]; foreach (var v in new[] { p.x, p.y, p.z, rig.Yaw(k) }) h = (h ^ (uint)System.BitConverter.ToInt32(System.BitConverter.GetBytes(v), 0)) * 1099511628211UL; } var q = rig.Pos[0]; lines.Add($"{(n - 60) / 30,3} s  alive {rig.Alive}  hash {h:x16}  first ({q.x:R}, {q.y:R}, {q.z:R})  gnaws {life.Gnaws}  bites {life.Bites}"); }
            if (n >= 60 + 40 * 30) End(0);
        }
        static Vector3 On(float x, float z) => new Vector3(x, rig.Host.Ground.SurfaceHeight(x, z), z);
        static void End(int code)
        {
            EditorApplication.update -= Step; var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-traceOut"); if (i >= 0 && code == 0) File.WriteAllLines(a[i + 1], lines); foreach (var l in lines) Debug.Log("SWARMTRACE " + l); Debug.Log($"SWARMTRACE END {code}"); Time.captureFramerate = 0; EditorApplication.Exit(code);
        }
    }
}
