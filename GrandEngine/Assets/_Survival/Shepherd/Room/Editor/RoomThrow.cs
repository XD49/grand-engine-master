using System.Collections;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // The staff's hit throws him: each swing, a dodged one, one against a wall, and where the ground ends
    static partial class RoomGate
    {
        static Vector3 Flat3(Vector3 v) { v.y = 0f; return v.normalized; }
        static IEnumerator Nine()
        {
            var n = ShepherdNumbers.Now; yield return Fresh(-R.Forward * StandM, "the staff throws him"); Q.Rollers.Clear(); yield return Until(() => Q.State == ShepherdState.Swings, 40f); R.GateSafe = true; float was = n.swingThrowM;
            /* a hit at 4.6 m throws him out of its range and ends the round: here he goes back in at once */ void Back() { KeepOn(); if (!(R.Knock && R.Knock.Down) && Flat2(Q.At - R.Me) > 4.9f) Roll5(C.Way); }
            IEnumerator To(int i) { n.swingThrowM = i == 0 ? was : 0f; yield return Until(() => { Back(); return C.Phase == SwingPhase.Winds && C.Swing == i && C.Share < 0.3f; }, 30f); Roll5(C.Way); yield return Until(() => { KeepOn(); return C.Phase == SwingPhase.Strikes; }, 9f); n.swingThrowM = was; Check(C.Swing == i, $"it is swing {C.Swing + 1}"); }
            for (int i = 0; i < 3; i++)
            {
                if (i == 0) yield return Until(() => C.Phase != SwingPhase.Winds || C.Swing != 0, 9f); yield return To(i); var p = R.Me; int t0 = F.Throws, d0 = R.Knock ? R.Knock.Downs : 0; yield return Until(() => F.Throws > t0, 2f); float at = Time.time; if (F.Throws == t0) { Check(false, $"swing {i + 1} threw him"); continue; } yield return Secs(0.2f); yield return Pic($"9_swing{i + 1}_thrown_his_view"); yield return Secs(0.25f);
                var went = Vector3.ProjectOnPlane(R.Me - p, Vector3.up); float off = Vector3.Angle(went, F.LastThrow); yield return Look($"9_swing{i + 1}_lies", R.Me + F.LastThrow * 1f + C.Way * 6f + Vector3.up * 2.2f, R.Me + Vector3.up * 0.6f); bool busy = GE.Survival.Move.MoveAct.Busy; yield return Until(() => !R.Knock.Down, 4f); float s = Time.time - at; yield return Secs(0.3f);
                Check(R.Knock.Downs == d0 + 1 && Mathf.Abs(went.magnitude - n.swingThrowM) < 0.5f && off < 15f, $"swing {i + 1} threw him {went.magnitude:0.0} m, {off:0} degrees off the staff's way, x {Vector3.Dot(F.LastThrow, new Vector3(C.Way.z, 0f, -C.Way.x)):0.0} ahead {Vector3.Dot(F.LastThrow, C.Way):0.0}"); Check(Vector3.Dot(F.LastThrow, Flat3(p - Q.At)) > -0.3f, $"not to its feet: he was {Flat2(p - Q.At):0.0} m from it, now {Flat2(R.Me - Q.At):0.0}"); Check(busy && Mathf.Abs(s - n.swingDownS) < 0.15f && !GE.Survival.Move.MoveAct.Busy, $"he was down {s:0.00} s, no gun while down, then up"); Check(Mathf.Abs(R.Me.y - R.T.Ground.SurfaceHeight(R.Me.x, R.Me.z)) < 0.3f, $"he stands on the snow: {R.Me.y - R.T.Ground.SurfaceHeight(R.Me.x, R.Me.z):0.00} m over it"); yield return Look($"9_swing{i + 1}_up", R.Me + C.Way * 5f + Vector3.up * 2f, R.Me + Vector3.up);
            }
            { yield return To(0); int t0 = F.Throws, g0 = F.StaffDodged; var p = R.Me; float end = Time.time + 1.2f; while (Time.time < end && F.StaffDodged == g0 && F.Throws == t0) { GE.Survival.Core.Dodge.Rolled(0, Time.time - 0.1f); yield return null; } yield return Secs(0.4f); Check(F.StaffDodged > g0 && F.Throws == t0 && Vector3.Distance(p, R.Me) < 0.1f, $"a dodged swing pushes nothing: he moved {Vector3.Distance(p, R.Me):0.00} m"); }
            var wall = R.Pieces.First(x => x.name.StartsWith("hide wall")).transform; foreach (float gap in new[] { 1.2f, 0.5f })
            {   // a thin wall in the way he is thrown, higher than he is
                yield return Until(() => { Back(); return C.Phase == SwingPhase.Winds && C.Swing == 0 && C.Share < 0.3f; }, 30f); Roll5(C.Way); yield return Until(() => { KeepOn(); return C.Holds; }, 9f); var left = new Vector3(-C.Way.z, 0f, C.Way.x); wall.SetPositionAndRotation(R.Me + left * gap + Vector3.up, Quaternion.LookRotation(left)); wall.localScale = new Vector3(6f, 3f, 0.15f); wall.position += C.Way * 2.2f; Physics.SyncTransforms(); int t0 = F.Throws; var p = R.Me; yield return Until(() => F.Throws > t0, 2f); yield return Secs(0.5f); float far = Vector3.Dot(R.Me - p, left); yield return Look($"9_wall_{gap:0.0}", R.Me + C.Way * 5f - left * 2f + Vector3.up * 2.5f, R.Me + Vector3.up * 0.8f);
                Check(F.Throws > t0 && far > -0.1f && far < gap, $"a wall {gap:0.0} m beside him: thrown {far:0.00} m, he is on this side of it"); wall.position += Vector3.down * 30f; yield return Secs(1f);
            }
            var feel = F.Feel; var nowhere = new Vector3(90000f, 0f, 90000f); Check(feel.Solid(nowhere, Vector3.right, 3.5f) == 0f && feel.Solid(R.Me, R.Forward, 3.5f) == 3.5f, $"where no ground is he is thrown {feel.Solid(nowhere, Vector3.right, 3.5f):0.0} m; here {feel.Solid(R.Me, R.Forward, 3.5f):0.0} m");
        }
    }
}
