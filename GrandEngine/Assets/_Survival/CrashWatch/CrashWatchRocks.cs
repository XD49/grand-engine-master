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
            Rocks.Clear(); Note = ""; System.Array.Clear(why, 0, 5); var S = r.S; if (!S.coverRocks || !r.CrashRoot) return;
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
                go.transform.SetPositionAndRotation(at + Vector3.down * (low ? 0f : S.coverRockSinkM), Quaternion.LookRotation(-toEye, Vector3.up));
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
