using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.LowLevel;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-CLIMB-1 step 1, pictures of the swarm playground for the eye, no game window, one frozen moment each. Pictures never go into git.
    //   -batchmode -executeMethod GE.Survival.Swarm.EditorTools.SwarmClimbStills.Go -climbOut <folder>     (with -nographics: everything but the drawing)
    public static class SwarmClimbStills
    {
        const int W = 1600, H = 900; static string dir; static SwarmRig rig; static SwarmClimbYard yard; static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static bool done, hooked; static int taken, missed; static float yMin;
        struct Last { }
        public static void Go()
        {
            var a = System.Environment.GetCommandLineArgs(); dir = a[System.Array.IndexOf(a, "-climbOut") + 1]; Directory.CreateDirectory(dir); SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath); job.Clear(); job.Push(Run()); done = hooked = false;
            EditorApplication.update += Hook; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Hook()
        {
            if (EditorApplication.timeSinceStartup > 1500) End(2); if (!EditorApplication.isPlaying || hooked) return; hooked = true; ShaderUtil.allowAsyncCompilation = false; var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++) if (loop.subSystemList[k].type == typeof(UnityEngine.PlayerLoop.PreLateUpdate)) { var s = loop.subSystemList[k]; var l = s.subSystemList.ToList(); l.Add(new PlayerLoopSystem { type = typeof(Last), updateDelegate = After }); s.subSystemList = l.ToArray(); loop.subSystemList[k] = s; }
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void After()
        {
            if (done || !EditorApplication.isPlaying) return; Time.captureFramerate = 30; var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f; }
            try { while (job.Count > 0) { var j = job.Peek(); if (!j.MoveNext()) { job.Pop(); continue; } if (j.Current is IEnumerator i) { job.Push(i); continue; } return; } End(missed == 0 ? 0 : 1); } catch (System.Exception e) { Debug.Log("CLIMBSTILLS EXCEPTION " + e); End(3); }
        }
        static void End(int code) { if (done) return; done = true; Debug.Log($"CLIMBSTILLS END {code}: {taken} pictures, {missed} moments missed"); EditorApplication.update -= Hook; EditorApplication.Exit(code); }
        static IEnumerator Frames(int n) { while (n-- > 0) yield return null; }
        static void Picture(string name, Vector3 from, Vector3 at)
        {
            Debug.Log($"CLIMBSTILLS {name}: camera {from:0.0} looks at {at:0.0}"); taken++; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return; var fc = rig.Host.Camera; var cam = fc.GetComponent<Camera>(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; cam.transform.position = from; cam.transform.LookAt(at);
            var rt = RenderTexture.GetTemporary(W, H, 24); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); cam.transform.SetPositionAndRotation(p0, r0);
        }
        static int Who(string state, float over = 0f) { for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.ClimbNote(k).Contains(" " + state + " ") && rig.Pos[k].y > yMin + over) return k; return -1; }
        // one in the middle of its roll over an edge
        static int Rolls(string state) { for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.ClimbNote(k).Contains(" " + state + " ") && rig.EdgeRoll(k) > 0.35f && rig.EdgeRoll(k) < 0.75f) return k; return -1; }
        static IEnumerator Start(int i, float hp, int n, Vector3? him = null) { rig.Clear(); yard.StandIn(i); foreach (var p in yard.Pieces[i]) p.hp = hp; if (him.HasValue) rig.Host.Player.Place(him.Value, 0f); yMin = yard.Middle(i).y; yield return Frames(120); Random.InitState(100 + i); yard.Send(n); }
        static IEnumerator Until(System.Func<bool> ok, float s) { for (float t = 0f; t < s && !ok(); t += Time.deltaTime) yield return null; if (!ok()) { missed++; Debug.Log("CLIMBSTILLS a moment did not come"); } }
        static int Up() { rig.ClimbCount(out _, out _, out int u); return u; }
        static IEnumerator Run()
        {
            while (!rig) { rig = Object.FindAnyObjectByType<SwarmRig>(); yield return null; } while (rig.Host == null || !rig.Host.Ready || !rig.Host.Player) yield return null; yield return Frames(120); yard = rig.GetComponent<SwarmClimbYard>(); rig.settings.climbHigh = true; yard.Build(); yield return Frames(60);
            var U = Vector3.up; var S = Vector3.back; var E = Vector3.right;
            yield return Start(1, 1e5f, 12); var m = yard.Middle(1); yield return Until(() => Up() >= 3 && Who("Up", 3f) >= 0, 40f);
            Picture("1_six_metre_wall", m + S * 17f + E * 9f + U * 3.5f, m + S * 5.5f + U * 2.5f); { int k = Mathf.Max(0, Who("Up", 1f)); var p = rig.Pos[k] + U * 0.7f; Picture("2_close_on_the_wall", p + S * 2.2f + E * 2.4f + U * 0.5f, p); Picture("2b_close_from_the_side", p + S * 0.9f + E * 3f, p); }
            yield return Until(() => Who("Top") >= 0, 20f); { int k = Mathf.Max(0, Who("Top")); var p = rig.Pos[k] + U * 0.2f; Picture("3_over_the_edge", p + S * 2f + E * 2.5f + U * 0.8f, p); Picture("3b_on_the_edge_from_the_side", p + E * 3f + U * 0.3f, p); }
            yield return Until(() => Rolls("Up") >= 0, 20f); { int k = Mathf.Max(0, Rolls("Up")); var p = rig.Pos[k] + U * 0.6f; Picture("3a_tipping_over_the_edge", p + S * 1.6f + E * 2.6f + U * 0.5f, p); }
            yield return Until(() => Who("Down") >= 0 && rig.Pos[Who("Down")].y < yMin + 4.5f, 20f); { int k = Mathf.Max(0, Who("Down")); var p = rig.Pos[k] + U * 0.7f; Picture("4_climbing_down_inside", p - S * 2.4f + E * 2f + U * 0.4f, p); Picture("4b_his_view_from_the_middle", m + U * 1.7f, p); }
            yield return Start(2, 1e5f, 12); m = yard.Middle(2); yield return Frames(30 * 20); Picture("5_the_wall_with_a_lip", m + S * 13f + E * 7f + U * 3f, m + S * 5.5f + U * 1.2f);
            yield return Start(3, 1e5f, 12); m = yard.Middle(3); yield return Frames(30 * 20); Picture("6_the_hut_he_is_inside", m + S * 9f + E * 7f + U * 4f, m + U * 1.2f);
            rig.settings.climbSpeedMs = rig.settings.climbDownMs = 8f; yield return Start(3, 1e5f, 12, m - S * 6f + U * 0.1f); yield return Until(() => { for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.OnWall(k) && rig.Pos[k].y > yMin + 2.5f && Mathf.Abs(rig.Pos[k].z - m.z) < 2f) return true; return false; }, 40f); Picture("7_over_the_huts_roof", m + S * 5f + E * 8f + U * 5f, m + U * 2.5f); rig.settings.climbSpeedMs = 8f; yield return Start(3, 1e5f, 12, m - S * 6f + U * 0.1f); yield return Until(() => Rolls("Up") >= 0, 40f); { int k = Mathf.Max(0, Rolls("Up")); var p = rig.Pos[k] + U * 0.6f; Picture("8_the_huts_roof_edge", p + S * 1.8f + E * 2.8f + U * 0.8f, p); }
        }
    }
}
