using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-1a (Lead 12-19: measure first): frame time with 0 / 50 / 100 / 200 / 400 alive, the player standing at the start and the
    // swarm running at him from a ring (the dense worst case: all of them crowding one point). F8 (Alt+F8 with debug keys on Alt) in
    // the playground runs it by hand; the editor gate runs it windowed. Logs "SWARM measure" lines; Done when finished.
    public sealed class SwarmMeasure : MonoBehaviour
    {
        public int[] counts = { 0, 50, 100, 200, 400 };
        public float settleS = 14f, sampleS = 6f, ringM = 45f;
        public bool Done { get; private set; }
        public readonly List<string> Lines = new List<string>();
        public static SwarmMeasure Run(SwarmRig rig) { var m = rig.gameObject.AddComponent<SwarmMeasure>(); m.StartCoroutine(m.Go(rig)); return m; }

        IEnumerator Go(SwarmRig rig)
        {
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            while (rig.Host == null || !rig.Host.Ready) yield return null;
            var at = rig.Host.Player.transform.position;
            Lines.Add($"SWARM measure on {SystemInfo.deviceName} | {SystemInfo.processorType} | {SystemInfo.graphicsDeviceName} | {Screen.width}x{Screen.height} | editor {Application.isEditor}");
            foreach (int n in counts)
            {
                rig.Clear();
                for (int i = 0; i < n; i++) { float a = Random.value * 360f, r = ringM + Random.value * 25f; var p = at + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * r; p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); rig.Spawn(p, a + 180f); }
                float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < settleS) yield return null;
                var ft = new List<float>(); float upd = 0f, upMax = 0f; int f = 0; t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < sampleS) { yield return null; ft.Add(Time.unscaledDeltaTime * 1000f); upd += rig.UpdateMs; upMax = Mathf.Max(upMax, rig.UpdateMs); f++; }
                ft.Sort(); float avg = 0f; foreach (var x in ft) avg += x; avg /= Mathf.Max(1, ft.Count);
                float p95 = ft.Count > 0 ? ft[Mathf.Min(ft.Count - 1, Mathf.FloorToInt(ft.Count * 0.95f))] : 0f, p99 = ft.Count > 0 ? ft[Mathf.Min(ft.Count - 1, Mathf.FloorToInt(ft.Count * 0.99f))] : 0f;
                int nearT = 0, plate = 0, r15 = 0, r30 = 0; for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; if ((p - rig.Target).magnitude < 6f) nearT++; var w = SwarmHost.Where(p); if (w == "the plateau") plate++; else if (w == "the 15 deg ramp") r15++; else if (w == "the 30 deg ramp") r30++; }
                Lines.Add($"SWARM measure {n,3} alive: at the player {nearT}, on the plateau {plate}, on the 15/30 deg ramps {r15}/{r30}, unreachable now {rig.StuckNow} |");
                Lines.Add($"SWARM measure {n,3} alive: frame avg {avg:0.0} ms ({1000f / Mathf.Max(0.01f, avg):0} fps), 95% {p95:0.0} ms, 99% {p99:0.0} ms | swarm cpu avg {upd / Mathf.Max(1, f):0.00} ms, max {upMax:0.00} ms | one flow rebuild {rig.FlowMs:0.00} ms | {f} frames");
                Debug.Log(Lines[Lines.Count - 1]);
            }
            rig.Clear(); Done = true;
        }
    }
}
