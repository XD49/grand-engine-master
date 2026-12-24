using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // ART-ROCK-1: Art's seven cover rocks, one of each, within 60 m of the crash, a long side to the Watcher (Lead's order 12-24).
    // A test placing by this coder, not the Level Designer's rule (LD-ROCK-1 is not built). Places come from the wake spot alone.
    public static class CrashWatchRocks
    {
        public static readonly string[] Names = { "CoverRock_A", "CoverRock_B", "CoverRock_C", "CoverRock_D", "CoverRock_E", "CoverRock_Low_A", "CoverRock_Low_B" };
        static readonly string[] Pic = { "CoverRocks_Big1_Snow_1024", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big1_Snow_1024", "CoverRocks_Small_Snow_512", "CoverRocks_Big2_Snow_1024", "CoverRocks_Big2_Snow_1024" };
        static readonly float[] Wide = { 6.7f, 4.6f, 5.4f, 7.3f, 5.2f, 3.8f, 3.5f }, Deep = { 4.2f, 3.3f, 3.4f, 2.7f, 3.5f, 1.6f, 2.0f }; // Art's sizes, m
        public static int Drifts;
        // a drift at a rock's foot, on the Watcher's (snowy) side: one of Art's v03 trail banks (ART-BANK-1), sized to the rock and laid on the snow in the ground's own material
        static void Drift(CrashWatchRig r, Transform root, string name, Vector3 centre, Vector3 along, Vector3 across, float length, float height)
        {
            var prefab = Resources.Load<GameObject>("CrashWatch/CrashSite_v02"); MeshFilter src = null;
            if (prefab) foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>(true)) if (mf.name.StartsWith("BERM_") && !mf.name.Contains("Wedge") && !mf.name.Contains("Nose") && mf.sharedMesh && mf.sharedMesh.isReadable) { src = mf; break; }
            var gr = r.T && r.T.Chunks ? r.T.Chunks.GetComponentInChildren<MeshRenderer>() : null; if (!src || !gr) { Debug.LogError("ART-ROCK-1: no drift for " + name + (src ? ": no ground material" : ": no bank in the model")); return; }
            var m0 = src.sharedMesh; var M = src.transform.localToWorldMatrix; var v = m0.vertices; var mn = Vector3.one * 1e9f; var mx = -mn;
            for (int i = 0; i < v.Length; i++) { v[i] = M.MultiplyPoint3x4(v[i]); mn = Vector3.Min(mn, v[i]); mx = Vector3.Max(mx, v[i]); }
            var sz = mx - mn; bool longZ = sz.z > sz.x; float k = length / Mathf.Max(0.1f, longZ ? sz.z : sz.x), ky = height / Mathf.Max(0.05f, sz.y); var c0 = (mn + mx) * 0.5f; float kz = Mathf.Min(k, 2.2f / Mathf.Max(0.1f, longZ ? sz.x : sz.z)); // 2.2 m deep at most: it lies at the foot on the Watcher's side and does not reach round behind the rock
            for (int i = 0; i < v.Length; i++)
            {
                float lx = v[i].x - c0.x, lz = v[i].z - c0.z, ly = v[i].y - mn.y; if (longZ) { float t = lx; lx = lz; lz = -t; }
                var w = centre + along * (lx * k) + across * (lz * kz); w.y = r.GroundY(w.x, w.z) + ly * ky; v[i] = w;
            }
            var m = new Mesh { name = name }; m.vertices = v; m.triangles = m0.triangles; if (m0.uv.Length == v.Length) m.uv = m0.uv; if (m0.uv2.Length == v.Length) m.uv2 = m0.uv2; m.RecalculateNormals(); m.RecalculateBounds();
            if (Vector3.Dot(Vector3.Cross(along, across), Vector3.up) > 0f) { var tr = m.triangles; for (int i = 0; i < tr.Length; i += 3) { int t = tr[i]; tr[i] = tr[i + 1]; tr[i + 1] = t; } m.triangles = tr; m.RecalculateNormals(); } // a mirrored frame turns the faces: turn them back
            var go = new GameObject(name); go.transform.SetParent(root, true); go.AddComponent<MeshFilter>().sharedMesh = m; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = gr.sharedMaterial; var pb = new MaterialPropertyBlock(); gr.GetPropertyBlock(pb); mr.SetPropertyBlock(pb);
            go.AddComponent<MeshCollider>().sharedMesh = m; Drifts++;
        }
        public static readonly List<Transform> Rocks = new List<Transform>();
        public static string Note = "";
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        static Material Mat(string pic)
        {
            if (mats.TryGetValue(pic, out var m) && m) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "CW " + pic }; var tex = Resources.Load<Texture2D>("CrashWatch/" + pic);
            if (tex) { m.SetTexture("_BaseMap", tex); m.mainTexture = tex; } else Debug.LogError("ART-ROCK-1: picture missing: " + pic);
            m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", 0.05f); m.SetFloat("_Metallic", 0f); mats[pic] = m; return m;
        }

        static Transform laidRoot;
        public static void Tick(CrashWatchRig r) { if (!r.CrashLaid || !r.Built || !r.CrashRoot || laidRoot == r.CrashRoot) return; laidRoot = r.CrashRoot; Lay(r); }
        public static void Lay(CrashWatchRig r)
        {
            Rocks.Clear(); Drifts = 0; Note = ""; System.Array.Clear(why, 0, 5); var S = r.S; if (!S.coverRocks || !r.CrashRoot) return;
            var root = new GameObject("CW cover rocks").transform; root.SetParent(r.CrashRoot, true);
            var sp = r.SpawnAt; var toEye = r.EyeAt - sp; toEye.y = 0f; toEye.Normalize(); float turn = Mathf.Repeat(sp.x * 13.7f + sp.z * 7.3f, 360f);
            var taken = new List<Vector3>(); int missed = 0;
            for (int i = 0; i < Names.Length; i++)
            {
                bool got = false; Vector3 at = sp;
                for (int k = 0; k < 240 && !got; k++)
                {
                    float deg = turn + i * (360f / Names.Length) + ((k % 5) - 2) * 9f + (k / 60) * 37f, dist = S.coverRockM.x + (S.coverRockM.y - S.coverRockM.x) * (((k / 5) * 5 + i * 3) % 12) / 11f;
                    var q = sp + Quaternion.Euler(0f, deg, 0f) * Vector3.forward * dist; q.y = r.GroundY(q.x, q.z);
                    if (Ok(r, q, taken)) { at = q; got = true; }
                }
                if (!got) { missed++; Note += $"{Names[i]}: no place found; "; continue; }
                var src = Resources.Load<GameObject>("CrashWatch/" + Names[i]); if (!src) { Debug.LogError("ART-ROCK-1: model missing: " + Names[i]); continue; }
                var go = Object.Instantiate(src, root, false); go.name = Names[i]; bool low = Names[i].Contains("Low");
                // the snowy side (-Z) to the Watcher, so a long side faces it and he stands behind +Z; A to E sunk as LD-ROCK-1 says, the low two not
                // the Lead 12-24: no rock sits ON the snow like a set-down block. It leans with the ground, sinks 10 to 30 cm, and a drift lies at its foot
                float gx = (r.GroundY(at.x + 3f, at.z) - r.GroundY(at.x - 3f, at.z)) / 6f, gz = (r.GroundY(at.x, at.z + 3f) - r.GroundY(at.x, at.z - 3f)) / 6f;
                var lean = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, new Vector3(-gx, 1f, -gz).normalized), S.coverRockLeanDeg);
                go.transform.SetPositionAndRotation(at + Vector3.down * (low ? S.coverRockLowSinkM : S.coverRockSinkM), lean * Quaternion.LookRotation(-toEye, Vector3.up));
                if (S.coverRockDrift) Drift(r, root, Names[i] + " drift", at + toEye * (Deep[i] * 0.5f + 0.3f), new Vector3(-toEye.z, 0f, toEye.x), toEye, Wide[i] * 1.15f, low ? 0.4f : 0.7f);
                foreach (var mr in go.GetComponentsInChildren<Renderer>(true)) mr.sharedMaterial = Mat(Pic[i]);
                foreach (var col in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(col);
                foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true)) if (mf.sharedMesh) { var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; mc.convex = false; }
                Rocks.Add(go.transform); taken.Add(at);
            }
            if (missed > 0) Note += $"refused: near another rock {why[0]}, near a fire {why[1]}, too steep {why[2]}, something in the way {why[3]} (last: {whyName}), not seen by the Watcher {why[4]}";
            Debug.Log($"CRASHWATCH cover rocks: {Rocks.Count} of {Names.Length} laid within {S.coverRockM.y:0} m of the wake spot{(missed > 0 ? " (" + Note + ")" : "")}");
        }

        static readonly int[] why = new int[5]; static string whyName = "";
        static bool Ok(CrashWatchRig r, Vector3 q, List<Vector3> taken)
        {
            foreach (var t in taken) if ((t - q).sqrMagnitude < 14f * 14f) { why[0]++; return false; }
            foreach (var f in r.FirePoints) { var d = f - q; d.y = 0f; if (d.sqrMagnitude < 10f * 10f) { why[1]++; return false; } }
            float y = q.y; foreach (var o in new[] { new Vector2(3.5f, 0f), new Vector2(-3.5f, 0f), new Vector2(0f, 3.5f), new Vector2(0f, -3.5f) }) if (Mathf.Abs(r.GroundY(q.x + o.x, q.z + o.y) - y) > 1.0f) { why[2]++; return false; } // a gentle slope
            foreach (var c in Physics.OverlapSphere(q + Vector3.up * 1.5f, 6f, ~0, QueryTriggerInteraction.Ignore)) if (!c.name.StartsWith("Chunk")) { why[3]++; whyName = c.name; return false; } // clear of the wreck, the trees, the finds
            var p = q + Vector3.up * 1.6f; if (Physics.Raycast(p, (r.EyeAt - p).normalized, out var hh, 400f, ~0, QueryTriggerInteraction.Ignore)) { why[4]++; whyName += $" [{hh.collider.name} at {hh.distance:0.0} m]"; if (whyName.Length > 300) whyName = whyName.Substring(0, 300); return false; } // the Watcher sees this spot: a rock here is worth it
            return true;
        }
    }
}
