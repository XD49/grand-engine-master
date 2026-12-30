using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // WALL-OUT-1 (12-30): cw40's bot came down through the edge of the mid hull's roof and hung between the two skins of its wall, 18 cm apart: no way out in 16 directions, jumping or not, and he froze there.
    // The net under every such gap, known or not: with the switch crash.wall_out on, when the wreck stands nearer than his own radius on two opposite sides of his middle line, where his body cannot be, and he has not
    // moved 5 cm in 0.75 s, he is set back on the last place he stood free. It asks four times a second, and only while he stands still near the wreck
    public sealed partial class CrashWatchRig
    {
        public static bool WallOutOn; public int WallOuts { get; private set; } public string WallOutNote { get; private set; } = "";
        float woNext, woHeldT = -1f; Vector3 woAt, woFree; bool woHasFree;
        /// <summary>the wreck closer than 0.24 m on both sides of him, front or back faces, at his knees and at his chest</summary>
        public bool InWreckWall(Vector3 me)
        {
            bool bf = Physics.queriesHitBackfaces, both = true; Physics.queriesHitBackfaces = true;
            foreach (float up in new[] { 0.5f, 1.2f })
            {
                bool here = false; for (int k = 0; k < 8 && !here; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; here = Close(me + Vector3.up * up, d) && Close(me + Vector3.up * up, -d); }
                if (!here) { both = false; break; }
            }
            Physics.queriesHitBackfaces = bf; return both;
        }
        bool Close(Vector3 o, Vector3 d) { foreach (var h in Physics.RaycastAll(o, d, 0.24f, ~0, QueryTriggerInteraction.Ignore)) if (WalkHit(h.collider)) return true; return false; }
        void WallOutLate()
        {
            if (!WallOutOn || Jumping || Time.time < woNext || !T || !T.Player || !crashRoot) return; woNext = Time.time + 0.25f; var pl = T.Player; var me = pl.transform.position;
            if ((me - woAt).sqrMagnitude > 0.0025f) { woAt = me; woHeldT = -1f; if (pl.Controller.isGrounded && !InWreckWall(me)) { woFree = me; woHasFree = true; } return; }
            if (woHeldT >= 0f && Time.time - woHeldT < 0.45f) return;
            if (!InWreckWall(me)) { woHeldT = -1f; return; }
            if (woHeldT < 0f) { woHeldT = Time.time; return; }
            var to = woHasFree && Flat(woFree - me).magnitude < 60f ? woFree : HullBodyAt; woHeldT = -1f; WallOuts++; WallOutNote = $"he hung in the wreck's wall at ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}); set back to ({to.x:0.00}, {to.y:0.00}, {to.z:0.00}), {Vector3.Distance(me, to):0.0} m";
            pl.Teleport(to + Vector3.up * 0.03f, pl.transform.eulerAngles.y); ClearFall(); JumpGraceUntil = Time.time + JumpGraceS; woAt = to; Debug.Log("CW wall out: " + WallOutNote);
        }
        // WALL-SOLID-1 (12-30): the cause mended. A walk-in hull is two skins 12 to 26 cm apart, solid from both sides, with nothing between them: whoever slips through one skin hangs in the gap. With crash.wall_solid on
        // each face of a hull gets a solid piece behind it that reaches just past the middle of the wall, so there is no gap to be in. It starts 1 cm under the skin: every line still meets the skin first, and nothing is drawn
        public static bool WallSolidOn; Transform wallRoot; public int WallSolidN { get; private set; }
        void WallSolid()
        {
            if (wallRoot) { Destroy(wallRoot.gameObject); wallRoot = null; } WallSolidN = 0; if (!WallSolidOn || !crashRoot) return; var sw = System.Diagnostics.Stopwatch.StartNew(); Physics.SyncTransforms();
            wallRoot = new GameObject("HULL walls solid (WALL-SOLID-1)").transform; string by = ""; float thin = 9f, thick = 0f;
            foreach (var c in HullWalls)
            {
                if (!(c is MeshCollider mc) || !mc.sharedMesh || !mc.sharedMesh.isReadable) continue; var v = mc.sharedMesh.vertices; var t = mc.sharedMesh.triangles; var tm = mc.transform.localToWorldMatrix; int n0 = WallSolidN, none = 0;
                for (int k = 0; k + 2 < t.Length / 2; k += 3) // the first half: the second is the same faces turned round
                {
                    Vector3 a = tm.MultiplyPoint3x4(v[t[k]]), b = tm.MultiplyPoint3x4(v[t[k + 1]]), d = tm.MultiplyPoint3x4(v[t[k + 2]]); var n = Vector3.Cross(b - a, d - a); if (n.magnitude < 0.004f) continue; n.Normalize(); var mid = (a + b + d) / 3f; float gap = 9f;
                    for (int q = 0; q < 4; q++) { var o = q == 0 ? mid : Vector3.Lerp(mid, q == 1 ? a : q == 2 ? b : d, 0.8f); if (mc.Raycast(new Ray(o - n * 0.002f, -n), out var h, 0.6f)) gap = Mathf.Min(gap, h.distance + 0.002f); }
                    if (gap > 1f || gap < 0.03f) { none++; continue; } thin = Mathf.Min(thin, gap); thick = Mathf.Max(thick, gap); float deep = gap * 0.55f; var vs = new Vector3[6]; int e = 0;
                    foreach (var p in new[] { a, b, d }) { var w = Vector3.MoveTowards(p, mid, 0.01f); vs[e] = w - n * 0.01f; vs[e + 3] = w - n * deep; e++; }
                    var go = new GameObject("HULL_wall_solid"); go.layer = mc.gameObject.layer; go.transform.SetParent(wallRoot, false); var m = new Mesh { vertices = vs, triangles = new[] { 0, 1, 2, 3, 5, 4, 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2, 2, 5, 3, 2, 3, 0 } }; var s = go.AddComponent<MeshCollider>(); s.convex = true; s.sharedMesh = m; WallSolidN++;
                }
                by += $" {mc.name} {WallSolidN - n0} ({none} without);";
            }
            wallRoot.SetParent(crashRoot, true); Physics.SyncTransforms(); Debug.Log($"CW hull walls: {WallSolidN} pieces between the skins, walls {thin * 100f:0} to {thick * 100f:0} cm, in {sw.ElapsedMilliseconds} ms:{by}");
        }
    }
}
