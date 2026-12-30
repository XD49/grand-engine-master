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
    }
}
