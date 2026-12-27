using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // STUCK-1 (office, 12-27): does he stick near (23, -133) on the walk from the far tree to the bench, with plain W held (no jump, no
    // side step)? 5 walks with a log in his arms, 5 with empty arms, each on a slightly different line through the spot. Logs his place,
    // speed and what his CharacterController touches every 0.5 s. Run with -cw40 -cwStuck1 (the cw40 world start, then this instead).
    public static partial class CwProbe
    {
        static bool CwStuck1 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwStuck1") >= 0;

        sealed class StuckHits1 : MonoBehaviour
        {
            public readonly Dictionary<string, int> Count = new Dictionary<string, int>(); public string Last = ""; public float LastT = -1f;
            void OnControllerColliderHit(ControllerColliderHit h)
            {
                if (h.normal.y > 0.7f) return; // the ground under his feet
                var c = h.collider; string n = $"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name} ({c.GetType().Name}, normal y {h.normal.y:0.00}, at ({h.point.x:0.0}, {h.point.y:0.0}, {h.point.z:0.0}))";
                string key = $"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name}"; Count[key] = Count.TryGetValue(key, out var k) ? k + 1 : 1; Last = n; LastT = Time.time;
            }
        }

        static IEnumerator RunStuck1()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; phase30 = "STUCK-1";
            yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || r == null || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; } }
            cb30 = Object.FindAnyObjectByType<ColdBody>(); var cam = T.Camera; var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>();
            Say($"=== STUCK-1, seed {(T ? T.Seed : -1)}: plain W toward the bench through (23, -133); batch {Application.isBatchMode} ===");
            if (!cc || !cb30 || W == null) { Say($"the world did not come up whole (controller {cc != null}, cold body {cb30 != null}, wood rig {W != null})"); End32("NO RUN", "", ""); yield break; }
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: the clock at 12:00; the cold body held (he cannot freeze in this probe), as in the red runs' warmth plays no part in the walk here");
            Time.captureFramerate = 30; yield return Seconds(2f);
            Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var hits = cc.gameObject.GetComponent<StuckHits1>() ?? cc.gameObject.AddComponent<StuckHits1>();
            Say($"  his controller: radius {cc.radius:0.00} m, height {cc.height:0.00} m, step offset {cc.stepOffset:0.00} m, slope limit {cc.slopeLimit:0} deg, skin {cc.skinWidth:0.000}");

            // the bench point (from the red runs: about 3 m from the wake spot; the stucks 10-15 m from it) and the line through the spot
            var bench = new Vector3(11f, 0f, -129.5f); var spot = new Vector3(23.2f, 0f, -133f);
            var dir = Flat(spot - bench).normalized; float startM = 28f;
            bool treeLine = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwStuckTree") >= 0;
            if (treeLine)
            {   // the red runs' line: from the tree the cw40 gate fells second (the standing tree nearest the bench, cost = distance + 2 x strikes) to the bench
                var axe = Object.FindAnyObjectByType<WoodAxe>(); WoodAxe.Standing t2 = null; float bc = 1e9f;
                if (axe) foreach (var tt in axe.Trees) { if (tt == null || tt.Falling || !tt.Go) continue; float c = Flat(tt.At - bench).magnitude + tt.Need * 2f; if (c < bc) { bc = c; t2 = tt; } }
                if (t2 == null) { Say("  no standing tree found for the line"); End32("NO RUN", "", ""); yield break; }
                dir = Flat(t2.At - bench).normalized; startM = 40f;
                var foot = bench + dir * Vector3.Dot(Flat(spot - bench), dir);
                Say($"  the line from the tree at ({t2.At.x:0.0}, {t2.At.z:0.0}), {Flat(t2.At - bench).magnitude:0} m from the bench point; it passes {Flat(spot - foot).magnitude:0.0} m from the red runs' spot (23.2, -133)");
            }
            var side = Vector3.Cross(Vector3.up, dir);
            float[] offs = { 0f, 0.8f, -0.8f, 1.6f, -1.6f };
            int sticks = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                bool carry = pass == 0;
                for (int i = 0; i < offs.Length; i++)
                {
                    cb30.Hold = true; cb30.Warmth = cb30.Health = 100f;
                    var start = bench + dir * startM + side * offs[i]; start.y = r.GroundY(start.x, start.z);
                    var aimEnd = bench + side * offs[i] * 0.3f; // each line ends near the bench, so the lines fan a little through the spot
                    if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.5f); }
                    T.Player.Place(start + Vector3.up * 0.1f, Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg); yield return Seconds(0.5f);
                    string held = "empty arms";
                    if (carry)
                    {
                        var a = start - dir * 1.6f - side * 0.5f; var b2 = a + side * 1.0f; a.y = r.GroundY(a.x, a.z) + 0.06f; b2.y = r.GroundY(b2.x, b2.z) + 0.06f;
                        var log = W.W.MakeOf("log", 11f, 1.0f, 0.3f, a, b2); W.W.Pieces.Add(log); W.PlaceAt(log, (a + b2) * 0.5f, Flat(b2 - a).normalized); yield return Seconds(0.3f);
                        yield return Take30(log); yield return Seconds(0.3f);
                        held = W.Hands.Count > 0 ? $"a log 1.0 m x 11 cm in his arms ({W.Hands.Count} in the arms)" : $"NOT taken ({take30Note})";
                        T.Player.Place(start + Vector3.up * 0.1f, Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg); yield return Seconds(0.5f);
                    }
                    hits.Count.Clear(); hits.Last = "";
                    Say($"  try {pass * 5 + i + 1} ({(carry ? "carried" : "empty")}, line {offs[i]:+0.0;-0.0;0.0} m): starts at ({start.x:0.0}, {start.z:0.0}), {Flat(start - bench).magnitude:0.0} m from the bench; {held}");
                    float t0 = Time.time, tLog = t0, tChk = t0; var at = pl.position; var chkAt = pl.position; bool stuck = false; float stuckT = -1f; Vector3 stuckAt = Vector3.zero; float minSpeed = 99f, nearSpot = 99f; string worst = "";
                    GateInput.Hold(Key.W, true);
                    while (Time.time - t0 < 60f)
                    {
                        var me = pl.position; Aim30(cam, aimEnd + Vector3.up * 1.2f, 30f);
                        nearSpot = Mathf.Min(nearSpot, Flat(me - spot).magnitude);
                        if (Flat(me - aimEnd).magnitude < 2.5f) break;
                        if (Time.time - tLog >= 0.5f)
                        {
                            float sp = Flat(me - at).magnitude / (Time.time - tLog); if (Flat(me - spot).magnitude < 6f) { minSpeed = Mathf.Min(minSpeed, sp); }
                            if (Flat(me - spot).magnitude < 6f || sp < 0.5f)
                                Say($"    t {Time.time - t0:0.0} s at ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}) {sp:0.00} m/s, grounded {cc.isGrounded}; last side contact {(hits.LastT > Time.time - 0.6f ? hits.Last : "none")}");
                            at = me; tLog = Time.time;
                        }
                        if (Time.time - tChk >= 3f)
                        {
                            if (Flat(me - chkAt).magnitude < 0.3f && !stuck)
                            {
                                stuck = true; stuckT = Time.time; stuckAt = me; worst = hits.Last;
                                var on = Physics.OverlapCapsule(me + Vector3.up * (cc.radius + 0.05f), me + Vector3.up * (cc.height - cc.radius), cc.radius + 0.08f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl)).Select(c => $"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name}");
                                Say($"    STUCK with plain W at ({me.x:0.00}, {me.z:0.00}) after {Time.time - t0:0.0} s: within his own radius + 8 cm [{string.Join(" | ", on)}]; the last side contact {hits.Last}");
                            }
                            else if (stuck && Flat(me - stuckAt).magnitude > 1f) { Say($"    he got free by himself after {Time.time - stuckT:0.0} s of plain W"); stuck = false; stuckT = -2f; }
                            chkAt = me; tChk = Time.time;
                        }
                        if (stuck && Time.time - stuckT > 20f) break;
                        yield return null;
                    }
                    GateInput.Hold(Key.W, false); yield return Seconds(0.3f);
                    bool arrived = Flat(pl.position - aimEnd).magnitude < 2.5f; if (stuck) sticks++;
                    Say($"  try {pass * 5 + i + 1} result: {(arrived ? "ARRIVED" : stuck ? "STUCK (not free after 20 s of plain W)" : "did not arrive in 60 s")} in {Time.time - t0:0.0} s; nearest the spot {nearSpot:0.0} m; slowest within 6 m of the spot {minSpeed:0.00} m/s; side contacts [{string.Join(", ", hits.Count.OrderByDescending(k => k.Value).Take(5).Select(k => $"{k.Key} x{k.Value}"))}]; {(carry ? $"arms {W.Hands.Count}" : "")}");
                }
            }
            Say($"  STUCK-1: {sticks} of 10 walks stuck for good with plain W");
            End32(sticks > 0 ? "STUCK" : "NO STUCK", $"{sticks} of 10", "");
        }
    }
}
