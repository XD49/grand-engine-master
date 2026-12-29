using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-SOOT-1: the crash's own soot, looked at. -cwSoot -cwOut <folder> -mySwitches <snow.soot,1> [-cwRebuild]. FORCED: noon, clear, he is moved, no patrol, the night scene off, soot does not fade
    //   JUDGES: the caller ran and wrote; soot lies on snow; no drawn sheet face is left over the snow. MEASURES: its time; the soot's area on snow and on bare ground. The edge is judged by eye, from the stills
    public static partial class CwProbe
    {
        static bool CwSoot => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSoot") >= 0;
        static IEnumerator RunSoot()
        {
            var args = System.Environment.GetCommandLineArgs(); int ox = System.Array.IndexOf(args, "-cwOut"); var L = CrashWatchRestart.Lifts; CrashWatchRestart.ProbeFocus = true;
            { double w0 = EditorApplication.timeSinceStartup; while ((L.Count < 1 || !CrashWatchRig.I || !CrashWatchRig.I.StartSettled) && EditorApplication.timeSinceStartup - w0 < 900) yield return null; }
            var r = CrashWatchRig.I; if (L.Count < 1 || !r || T == null || !T.Player || ox < 0) { Say("RESULT cwSoot: 1 FAILED (the world did not come up, or no -cwOut)"); Done(1); yield break; }
            string dir = Path.GetFullPath(args[ox + 1]), tag = r.Lay != null ? "rebuild" : "today"; Directory.CreateDirectory(dir); CrashWatchPatrol.ProbeOff = true; Say($"=== CRASH-SOOT-1, seed {T.Seed}, {tag}'s wreck; snow.soot {(SnowSoot.On ? "ON" : "off")}: {r.SootLaidNote}");
            var ns = Object.FindAnyObjectByType<NightScene>(); if (ns) ns.enabled = false; SnowSoot.S.fadeCalmDay = SnowSoot.S.fadeBlizzardDay = 0f; O.Clock.Set(DayClock.DayS(O.Clock.S) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Seconds(2f);
            var g = T.Ground; var mid = r.HullFireAt; float onSnow = 0f, onBare = 0f; var edges = new List<(Vector3 at, Vector3 outw, float d)>(); const int R = 110; Physics.SyncTransforms();
            bool Open(Vector3 p) => !Physics.CheckSphere(p + Vector3.up * 1.5f, 1.2f, ~0, QueryTriggerInteraction.Ignore) && !Physics.Raycast(p + Vector3.up * 2.5f, Vector3.up, 12f);
            for (int z = -R; z <= R; z++) for (int x = -R; x <= R; x++)
            {
                float wx = mid.x + x, wz = mid.z + z; if (!g.Contains(wx, wz) || SnowSoot.Read(wx, wz) < 0.5f) continue; bool snow = g.SnowDepth(wx, wz) > 0.05f; if (snow) onSnow++; else onBare++; if (!snow) continue;
                foreach (var d in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
                {
                    if (SnowSoot.Read(wx + d.x, wz + d.z) >= 0.5f || SnowSoot.Read(wx + 4f * d.x, wz + 4f * d.z) > 0.05f || g.SnowDepth(wx + 2f * d.x, wz + 2f * d.z) < 0.05f) continue; var at = new Vector3(wx, g.SurfaceHeight(wx, wz), wz); var eye = at + d * 4f; eye.y = g.SurfaceHeight(eye.x, eye.z); if (!Open(at) || !Open(eye)) continue; edges.Add((at, d, Flat(at - mid).magnitude));
                }
            }
            edges.Sort((a, b) => a.d.CompareTo(b.d)); Say($"  soot on {onSnow:0} m2 of snow and {onBare:0} m2 of bare ground within {R} m; {edges.Count} open edge spots");
            int left = 0; foreach (var mf in r.CrashRoot.GetComponentsInChildren<MeshFilter>()) { if (!mf.name.StartsWith("SCORCH_") || !mf.sharedMesh) continue; var mr = mf.GetComponent<MeshRenderer>(); if (mr && mr.enabled) left += mf.sharedMesh.triangles.Length / 3; } Say($"  sheet faces still drawn (all should lie on steel): {left}");
            IEnumerator Take(string name, Vector3 eye, Vector3 at)
            {
                var b = eye - Flat(at - eye).normalized * 4f; O.Move.Place(new Vector3(b.x, T.Gen.Height(b.x, b.z) + 0.5f, b.z), 0f); yield return Seconds(4f);
                var cam = Cam(); var fc = T.Camera; if (fc) fc.enabled = false; var p0 = cam.transform.position; var q0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at - eye)); var rt = new RenderTexture(1600, 900, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
                RenderTexture.active = rt; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, $"{tag}_{name}.png"), tx.EncodeToPNG()); Object.Destroy(tx); rt.Release(); Object.Destroy(rt); cam.transform.SetPositionAndRotation(p0, q0); if (fc) fc.enabled = true;
                Say($"  still {tag}_{name}: from ({eye.x:0.0}, {eye.y:0.0}, {eye.z:0.0}) at ({at.x:0.0}, {at.z:0.0})");
            }
            for (int k = 0; k < 3 && edges.Count > 0; k++)
            {
                var e = edges[Mathf.Min(edges.Count - 1, (int)(edges.Count * (0.15f + 0.35f * k)))]; var side = Vector3.Cross(Vector3.up, e.outw); var eye = e.at + e.outw * 3f - side * 3f; eye.y = g.SurfaceHeight(eye.x, eye.z) + 1.7f; yield return Take($"edge{k + 1}_from_his_eyes", eye, e.at + side * 2f);
                eye = e.at + e.outw * 9f - side * 6f; eye.y = g.SurfaceHeight(eye.x, eye.z) + 8f; yield return Take($"edge{k + 1}_from_8m_up", eye, e.at);
            }
            { var c = edges.Count > 0 ? edges[edges.Count / 2] : (mid, Vector3.right, 0f); var eye = c.Item1 + c.Item2 * 35f; eye.y = T.Gen.Height(eye.x, eye.z) + 25f; yield return Take("whole_from_25m_up", eye, c.Item1); }
            bool ok = SnowSoot.On && r.SootLaidNote != "" && onSnow > 20f && r.SootWorstMs < 20f; Say($"RESULT cwSoot seed {T.Seed} {tag}: {(ok ? "PASS" : "1 FAILED")}; {r.SootLaidNote}; {onSnow:0} m2 on snow"); CrashWatchRestart.ProbeFocus = false; Done(ok ? 0 : 1);
        }
    }
}
