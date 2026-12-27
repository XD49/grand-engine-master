using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WATER-1, the jump at the steep bank: -cwSwim -cwJump -cwSeed 2. Batch. He walks into the lake five times from the same dry place (FORCED); every
    // frame is kept, and the frames round the biggest step of his place up are printed. The same file runs with and without step B.
    public static partial class CwProbe
    {
        static bool CwJump => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwJump") >= 0;
        static IEnumerator RunJump()
        {
            yield return Up6(); { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed) && Time.time - t < 240f) yield return null; }
            cb30 = Object.FindAnyObjectByType<ColdBody>(); var r = CrashWatchRig.I; var w = T.Player; var pl = w.transform; var act = w.GetComponent<MoveAct>(); var mix = WorldPlayer.I.Rig.Mix; var cam = T.Camera; var g = GSw;
            r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f));
            var flow = typeof(GroundData).GetField("FlowOf"); if (flow != null) { System.Func<float, float, Vector2> still = (x, z) => Vector2.zero; flow.SetValue(g, still); }
            Say($"=== the jump at the bank, seed {T.Seed}; step B in this build: {flow != null} ==="); Say("  FORCED: noon, no patrol, still water, the dry start place, warmth and strength 100 at each start, 30 frames a game second");
            Time.captureFramerate = 30; yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var lake = T.Seed == 2 ? new Vector3(-106f, 0f, 12f) : new Vector3(27f, 0f, 52f); yield return PutSw(cam, lake, Vector3.forward); yield return Seconds(2f);
            Vector3 way = Vector3.forward; float near = 60f; for (int k = 0; k < 36; k++) { var o = Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward; for (float m = 0.25f; m < near; m += 0.25f) { var q = lake + o * m; if (!g.Contains(q.x, q.z)) break; if (!DrySw(q)) continue; if (g.IceThickness(q.x + o.x, q.z + o.z) < 0.001f) { near = m; way = o; } break; } }
            var dry = lake + way * (near + 2f); Say($"  the bank {near:0.0} m from the lake's start place, he starts at ({dry.x:0.0}, {dry.z:0.0})");
            for (int n = 1; n <= 5; n++)
            {
                yield return PutSw(cam, dry, -way); yield return Seconds(0.5f); var rows = new List<string>(); int frame = -1, at = -1; float best = 0f, camUp = 0f, camMost = 0f, y0 = pl.position.y, c0 = Cam().transform.position.y, swam = -1f; bool wasS = false; int climbs = act.Climbs;
                yield return UntilSw(cam, () => -way, 20f, () =>
                {
                    if (Time.frameCount == frame) return false; frame = Time.frameCount; var p = pl.position; bool wl = g.WaterLevel(p.x, p.z, out float lv); float cy = Cam().transform.position.y, dy = p.y - y0, dc = cy - c0; var hip = mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position;
                    if (dy > best) { best = dy; at = rows.Count; camUp = dc; } camMost = Mathf.Max(camMost, Mathf.Abs(dc));
                    rows.Add($"({p.x:0.00}, {p.z:0.00}) feet {(wl ? (p.y - lv).ToString("0.00") : "-")} m from the surface, step {dy * 100f:0} cm; water here {g.WaterDepth(p.x, p.z):0.00} m deep, its bed {w.SupportHeight(p.x, p.z) - (wl ? lv : 0f):0.00}; swims {w.Swimming}, grounded {w.Grounded}, held {w.Held}, act {act.Now}, climbs {act.Climbs - climbs}, put {w.Teleports}, slips {w.Slips}; pose {mix.State}, hips {(wl ? hip.y - lv : 0f):0.00}; camera step {dc * 100f:0} cm");
                    y0 = p.y; c0 = cy; if (w.Swimming && !wasS) { wasS = true; swam = Time.time; } return swam > 0f && Time.time - swam > 1f;
                });
                Say($"  walk {n}: {rows.Count} frames; his place went up at most {best * 100f:0} cm in one frame, the camera {camUp * 100f:0} cm in that frame; the camera's biggest step up or down {camMost * 100f:0} cm");
                for (int i = Mathf.Max(0, at - 5); at >= 0 && best > 0.15f && i < Mathf.Min(rows.Count, at + 5); i++) Say($"    {(i == at ? ">>" : "  ")} {rows[i]}");
            }
            Time.captureFramerate = 0; watchSw = false; GateInput.End(); Pump32(false); Say($"RESULT cwJump seed {T.Seed}: measured, no pass or fail"); Done(0);
        }
    }
}
