using System;
using System.Collections;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOREST-ITEMS-A 1 (Coder 5): his walk through 60 cm of loose snow in boots, measured: the first pass, then his own trail. -cw31 -cw38 -cwSnowWalk -cwSeed 1.
    // It names nothing of the snowshoes, so the same file runs on the trunk's code: the lines of the two runs are compared (what he played must not change while gear.snowshoes is off).
    public static partial class CwProbe
    {
        static bool CwSnowWalk => Arg("-cwSnowWalk");
        const float SnowDeep = 0.6f;
        static readonly TightRoom SnowLane = new TightRoom { Name = "the deep snow lanes", File = "shoes", Nx = 9, Nz = 10 };
        static float walkSpeed, walkSunk, walkLeft, walkWide; // the last walk: m/s; m under the snow beside his trail; m loose left in its middle; m wide at half its depth
        static IEnumerator SnowGo(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; } }
        static bool SnowLanes(MoveBody body)
        {
            var r = CrashWatchRig.I; if (!TightFind(SnowLane, r.WakeAt, r.HullFireAt, new System.Collections.Generic.List<Vector3>())) return false;
            var g = body.Pack.Ground; int n = 0; var c = SnowLane.At(4.5f, 5f); g.NearestPoint(c.x, c.z, out int ci, out int cj); int reach = Mathf.CeilToInt(8f / g.PointCell);
            for (int j = cj - reach; j <= cj + reach; j++) for (int i = ci - reach; i <= ci + reach; i++) { var q = g.PointPosition(i, j); if (!g.Contains(q.x, q.y) || (q - new Vector2(c.x, c.z)).magnitude > 7f) continue; var e = g.PointEdit(i, j); e.Snow += SnowDeep - g.PointLoose(i, j); g.SetPointEdit(i, j, e); n++; }
            Say($"  FORCED: noon, calm, no machines; {n} ground points, {g.PointCell * 100f:0} cm apart, set to {SnowDeep * 100f:0} cm of loose snow; the ground's spread there {SnowLane.Spread * 100f:0} cm"); return n > 0;
        }
        static IEnumerator SnowWalkLane(MoveBody body, float x, string how, Action<int> each, float seconds = 5f)
        {
            T.Player.Teleport(SnowLane.At(x, 1f) + Vector3.up * 0.8f, SnowLane.Yaw); T.Camera.Yaw = SnowLane.Yaw; T.Camera.Pitch = 12f; T.Camera.ResetClip(); body.ResetStamina(); yield return SnowGo(1.5f);
            In5.Hold(Key.W, true); yield return SnowGo(1.5f); var g = body.Pack.Ground; var side = SnowLane.Rot * Vector3.right; var a = T.Player.transform.position; float t0 = Time.time, sum = 0f; int n = 0;
            while (Time.time - t0 < seconds) { TightKeep(); In5.Tick(); yield return null; var q = T.Player.transform.position; var l = q - side * 1.6f; var o = q + side * 1.6f; sum += (T.Player.Ground.SurfaceHeight(l.x, l.z) + T.Player.Ground.SurfaceHeight(o.x, o.z)) * 0.5f - q.y; n++; each?.Invoke(n); }
            var b = T.Player.transform.position; In5.Hold(Key.W, false); float took = Time.time - t0; walkSunk = sum / Mathf.Max(1, n); { var d = b - a; d.y = 0f; walkSpeed = d.magnitude / took; } yield return SnowGo(0.6f);
            walkLeft = walkWide = 0f; const int Cuts = 9; for (int k = 0; k < Cuts; k++) { var m = Vector3.Lerp(a, b, (k + 0.5f) / Cuts); float mid = g.LooseDepth(m.x, m.z), half = (SnowDeep + mid) * 0.5f; walkLeft += mid / Cuts; for (float d = -1.5f; d <= 1.5f; d += 0.02f) { var q = m + side * d; if (g.LooseDepth(q.x, q.z) < half) walkWide += 0.02f / Cuts; } }
            Say($"  WALK {how}: {walkSpeed:0.000} m/s, he stands {walkSunk * 100f:0.0} cm under the snow beside his trail, share {body.SinkShare:0.00}; after it {walkLeft * 100f:0.0} cm loose left in the middle, {walkWide * 100f:0.0} cm wide at half its depth");
        }
        static IEnumerator SnowWalkRun()
        {
            Say($"=== SNOW-WALK, seed {T.Seed}, boots ==="); { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin(); yield return SnowGo(2f);
            var body = T.Player.GetComponent<MoveBody>(); bool ok = body && body.Pack != null && SnowLanes(body); Check22(ok, "his body with its trail, and flat free ground for the lanes"); if (ok) { yield return SnowGo(1f); yield return SnowWalkLane(body, 1.5f, "first pass", null); yield return SnowWalkLane(body, 1.5f, "second pass", null); yield return SnowWalkLane(body, 1.5f, "third pass", null); }
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
