using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // What drawing 80 machines costs, with one bound round the whole world (cell 0, as it was) and with a bound per group (Lead 12-24),
    // under a spot light with shadows on him (the Watcher's lock light's stand-in); and the swarm's sound with a second SwarmLife.
    public static partial class SwarmGate
    {
        public static void DrawGate()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunDraw()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static float Med(List<float> l) { if (l.Count == 0) return 0f; l.Sort(); return l[l.Count / 2]; }
        static IEnumerator RunDraw()
        {
            float t = Time.time; SwarmRig rig = null;
            while (Time.time - t < 60f) { rig = R; if (rig && rig.Host != null && rig.Host.Ready && rig.Host.Player && Time.time - t > 4f) break; yield return null; }
            if (!rig) { Check(false, "D0: the siege scene did not come up"); yield break; }
            holdCold = true; holdHealth = true; var me = rig.Host.Player.transform.position; int vs = QualitySettings.vSyncCount, tf = Application.targetFrameRate; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;

            // the sound: a second SwarmLife in one scene finds the loops of the first
            var life = rig.GetComponent<SwarmLife>(); rig.Spawn(me + new Vector3(30f, 0f, 0f), 0f); yield return Seconds(1f); int e0 = excs; Object.Destroy(life); yield return Frames(2);
            var loud = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(a => a.name.StartsWith("loop swarm") && a.isPlaying).Select(a => a.name).ToArray();
            rig.gameObject.AddComponent<SwarmLife>(); yield return Seconds(1f);
            Check(excs == e0, $"D1: a second SwarmLife in the same scene: {excs - e0} exceptions"); Check(loud.Length == 0, $"D1: the swarm gone, its loops are quiet: {loud.Length} still sound {string.Join(", ", loud)}"); ClearAll(rig);
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "SOUND") yield break;

            // more machines than hit boxes: the boxes go to the ones along the aim line; does the one he turned to answer on the next frame?
            {
                for (int i = 0; i < 200; i++) { float a = i * 2.39996f, r = 20f + 60f * i / 200f; var p = me + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); if (rig.Host.Ground.Contains(p.x, p.z)) rig.Spawn(OnGround(rig, p.x, p.z), 0f); }
                rig.Frozen = true; yield return Frames(5); var fc0 = rig.Host.Camera; var ct = fc0.transform; fc0.enabled = false; var eye = me + Vector3.up * 30f; int tried = 0, hit = 0, late = 0; // from above: no ground in between
                for (int i = 0; i < 90; i++)
                {
                    int k = (i * 67 + 100) % rig.Count; if (!rig.IsAlive(k) || rig.HasCollider(k)) continue; var to = rig.Pos[k] + Vector3.up * 0.53f - eye; ct.SetPositionAndRotation(eye, Quaternion.LookRotation(to)); yield return null; if (!rig.HasCollider(k)) continue; tried++;
                    if (Physics.Raycast(eye, to.normalized, out var h, 150f, ~0, QueryTriggerInteraction.Ignore) && SwarmRig.AgentOf(h.collider) >= 0) { hit++; continue; }
                    Physics.SyncTransforms(); if (Physics.Raycast(eye, to.normalized, out h, 150f, ~0, QueryTriggerInteraction.Ignore) && SwarmRig.AgentOf(h.collider) >= 0) late++;
                }
                fc0.enabled = true; rig.Frozen = false; Check(tried > 20 && hit == tried, $"D4: {rig.Alive} alive, 96 boxes: of {tried} he turned to, {hit} answer a shot on the next frame; {late} only once physics had caught up; the swarm's code {rig.UpdateMs:0.00} ms"); ClearAll(rig);
            }
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "BOXES") yield break;

            var L = new GameObject("lock light stand-in").AddComponent<Light>(); L.type = LightType.Spot; L.transform.position = me + new Vector3(25f, 45f, 0f); L.transform.LookAt(me); L.spotAngle = 14f; L.innerSpotAngle = 12f; L.range = 90f; L.intensity = 4000f; L.shadows = LightShadows.Soft;
            var names = new[] { "Draw Calls Count", "Shadow Casters Count", "SetPass Calls Count", "Vertices Count" }; var rec = names.Select(n => ProfilerRecorder.StartNew(ProfilerCategory.Render, n)).ToArray();
            var fw = rig.Host.Camera.transform.forward; fw.y = 0f; fw.Normalize(); var cells = new[] { 0f, 8f, 16f, 32f }; float keep = rig.settings.drawCellM;
            foreach (var (what, mid, r, n) in new[] { ("nobody", me, 20f, 0), ("80 round him, 2-20 m", me, 20f, 80), ("80, 45 m off behind the camera", me - fw * 45f, 10f, 80), ("80, 45 m off in front", me + fw * 45f, 10f, 80) })
            {
                var crowd = n > 0 ? SwarmCrowd.Stand(mid, r, n) : null; yield return Seconds(1.5f); int stood = n > 0 ? crowd.Standing : 0; rig.Frozen = true;
                var ms = cells.Select(_ => new List<float>()).ToArray(); var cpu = cells.Select(_ => new List<float>()).ToArray(); var cnt = cells.Select(_ => names.Select(__ => new List<float>()).ToArray()).ToArray(); var calls = new int[cells.Length]; float slack = 99f;
                for (int turn = 0; turn < 48; turn++)
                {
                    int c = turn % cells.Length; rig.settings.drawCellM = cells[c]; yield return Frames(4);
                    for (int i = 0; i < 20; i++) { yield return null; ms[c].Add(Time.unscaledDeltaTime * 1000f); cpu[c].Add(rig.UpdateMs); for (int q = 0; q < names.Length; q++) cnt[c][q].Add(rec[q].LastValue); }
                    calls[c] = rig.DrawCalls; if (n > 0) slack = Mathf.Min(slack, rig.DrawSlack());
                }
                for (int c = 0; c < cells.Length; c++) Log($"D2: {what} ({stood} stand), cell {cells[c]:0} m: the swarm asks for {calls[c]} draws; draw calls {Med(cnt[c][0]):0}, shadow casters {Med(cnt[c][1]):0}, set-pass {Med(cnt[c][2]):0}, vertices {Med(cnt[c][3]):0}; frame {Med(ms[c]):0.00} ms, swarm code {Med(cpu[c]):0.00} ms");
                L.enabled = false; for (int c = 0; c < cells.Length; c += 3) { rig.settings.drawCellM = cells[c]; yield return Frames(6); var off = names.Select(_ => new List<float>()).ToArray(); for (int i = 0; i < 20; i++) { yield return null; for (int q = 0; q < names.Length; q++) off[q].Add(rec[q].LastValue); } Log($"D2: {what}, cell {cells[c]:0} m: the lock light's stand-in costs {Med(cnt[c][0]) - Med(off[0]):0} draw calls, {Med(cnt[c][1]) - Med(off[1]):0} shadow casters, {Med(cnt[c][3]) - Med(off[3]):0} vertices"); } L.enabled = true;
                if (n > 0) Check(slack > 0f, $"D3: {what}: every part inside its group's bound, the closest {slack:0.00} m from the edge");
                rig.Frozen = false; if (n > 0) crowd.Clear(); yield return Frames(3);
            }
            rig.settings.drawCellM = keep;
            // moving, dying, thrown parts
            for (int g = 0; g < 8; g++) rig.SpawnGroup(OnGround(rig, me.x + Mathf.Sin(g) * 30f, me.z + Mathf.Cos(g) * 30f), Vector3.forward, 10, g % 2 == 0 ? SwarmRig.Shape.Clump : SwarmRig.Shape.Line);
            float worst = 99f, ts = Time.time, tk = 0f; int most = 0; while (Time.time - ts < 12f) { yield return null; worst = Mathf.Min(worst, rig.DrawSlack()); most = Mathf.Max(most, rig.DrawCalls); if (Time.time - tk > 0.25f) { tk = Time.time; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { rig.Kill(k); break; } } }
            Check(worst > 0f, $"D3: 80 running and dying for 12 s: every part inside its group's bound, the closest {worst:0.00} m from the edge; at most {most} draws asked for");
            foreach (var q in rec) q.Dispose(); QualitySettings.vSyncCount = vs; Application.targetFrameRate = tf;
        }
    }
}
