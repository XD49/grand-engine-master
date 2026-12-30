using System.Collections;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // KNEES-1 (Coder 5): his knees on fresh loose snow, before (his feet on the snow's top) and after (his feet where his body stands), each on snow nobody has trodden. -cw31 -cw38 -cwHeadLamp -cwKnees -cwSeed 1
    // At the waking spot it tries three cheap ways out and changes nothing: less hip drop, another way to face, a flatter place close by.
    public static partial class CwProbe
    {
        const string KneeDir = "../reports/anim/knees-1/";
        sealed class KneeSum
        {
            public int N, Under; public float L, R, Low = 999f, Toe, Jump, HipWas = -99f, DropWas, BodyWas, JDrop, JBody, JClip; public readonly System.Collections.Generic.List<float> Jumps = new System.Collections.Generic.List<float>();
            public float Nine { get { Jumps.Sort(); return Jumps.Count > 0 ? Jumps[Jumps.Count * 9 / 10] : 0f; } }
            public string Tell() => N == 0 ? "not seen" : $"knees {L / N:0} / {R / N:0} deg on average, the most bent {Low:0}; his lower toe {Toe / N * 100f:0} cm over the firm layer on average, more than 6 cm inside it in {Under} of {N} frames; his hips jump at most {Jump * 100f:0.0} cm against his body in a frame, {Nine * 100f:0.0} in nine of ten (in the worst frame: {JDrop * 100f:0.0} by the hips' own drop, {JBody * 100f:0.0} by the drawn body, {JClip * 100f:0.0} by the clip)";
        }
        static void KneeStill(string name)
        {
            Directory.CreateDirectory(KneeDir); var me = T.Player.transform; var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var at = me.position + me.right * 2.4f + Vector3.up * 0.9f; var to = me.position + Vector3.up * 0.75f;
            cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(to - at)); const int W = 1280, H = 720; var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); cam.transform.SetPositionAndRotation(p0, r0);
            string f = Path.GetFullPath(KneeDir + $"seed{T.Seed}_{name}.png"); File.WriteAllBytes(f, tex.EncodeToPNG()); Object.DestroyImmediate(tex); Say($"  still {f}");
        }
        // his feet in every movement of the full check: how far a toe goes into solid ground (firm snow or a thing with a collider), and how much his hips jump. -cwFeetOld = the same with his feet on the snow's top, as before the mend
        sealed class FeetWatch
        {
            readonly MixBody m = Object.FindAnyObjectByType<MixBody>(); float worst = 9f, sum, jump, was = -99f; int n, deep; readonly System.Collections.Generic.List<float> jumps = new System.Collections.Generic.List<float>();
            public void Tick(bool doing)
            {
                if (!doing || !m || !m.Anim) { was = -99f; return; } float y = m.Walker.transform.position.y, low = 9f; foreach (var b in new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes }) { var q = m.Anim.GetBoneTransform(b).position; low = Mathf.Min(low, q.y - KneeSolid(q.x, q.z, y)); }
                n++; sum += low; worst = Mathf.Min(worst, low); if (low < -0.06f) deep++; float h = m.Anim.GetBoneTransform(HumanBodyBones.Hips).position.y - y; if (was > -90f) { jump = Mathf.Max(jump, Mathf.Abs(h - was)); jumps.Add(Mathf.Abs(h - was)); } was = h;
            }
            public string Tell() { jumps.Sort(); return n == 0 ? "not seen" : $"his lower toe {sum / n * 100f:0} cm over solid ground on average, at worst {worst * 100f:0}, more than 6 cm inside it in {deep} of {n} frames; his hips move at most {jump * 100f:0.0} cm in a frame against his body, {(jumps.Count > 0 ? jumps[jumps.Count * 9 / 10] : 0f) * 100f:0.0} in nine of ten"; }
        }
        static float KneeSolid(float x, float z, float y) { float top = T.Ground.FirmHeight(x, z); foreach (var h in Physics.RaycastAll(new Vector3(x, y + 0.6f, z), Vector3.down, 1.6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(T.Player.transform)) top = Mathf.Max(top, h.point.y); return top; }
        static IEnumerator KneeRun(System.Func<float, IEnumerator> go)
        {
            var mix = Object.FindAnyObjectByType<MixBody>(); var g = T.Ground; var pl = T.Player; var fc = T.Camera; if (!mix || !mix.Anim || g == null) { Check22(false, "a body and a ground"); yield break; }
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: noon, for the pictures; he is set down on each place");
            Transform B(HumanBodyBones b) => mix.Anim.GetBoneTransform(b);
            float Knee(bool l) { var k = B(l ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg).position; return Vector3.Angle(B(l ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg).position - k, B(l ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot).position - k); }
            void See(KneeSum s)
            {
                float a = Knee(true), b = Knee(false); s.N++; s.L += a; s.R += b; s.Low = Mathf.Min(s.Low, Mathf.Min(a, b)); float d = 9f; foreach (var t in new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes }) { var q = B(t).position; d = Mathf.Min(d, q.y - g.FirmHeight(q.x, q.z)); }
                s.Toe += d; if (d < -0.06f) s.Under++; float h = B(HumanBodyBones.Hips).position.y - pl.transform.position.y; float dr = -mix.HipDrop, bd = mix.transform.position.y - pl.transform.position.y; if (s.HipWas > -90f) { float j = Mathf.Abs(h - s.HipWas); s.Jumps.Add(j); if (j > s.Jump) { s.Jump = j; s.JDrop = dr - s.DropWas; s.JBody = bd - s.BodyWas; s.JClip = h - s.HipWas - s.JDrop - s.JBody; } } s.HipWas = h; s.DropWas = dr; s.BodyWas = bd;
            }
            bool row = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("anim.knee_reach", out var kr) && kr > 0.5f; void Reach(bool on) => GE.Survival.Rig.PlayerRig.KneeReach = on;
            { bool shown = CrashWatchSheet.I && CrashWatchSheet.I.Mine.ContainsKey("anim.knee_hips_s"); Say($"  anim.knee_hips_s is {mix.Settings.kneeHipS:0.###}{(shown ? ", from the switches file" : "")}"); }
            Check22(GE.Survival.Rig.PlayerRig.KneeReach == row, $"anim.knee_reach is as the file says ({(row ? "1" : "0 or no row")})");
            { var q = pl.transform.position + pl.transform.forward * 6f; Reach(false); float off = mix.Ground(q.x, q.z); Reach(true); float on = mix.Ground(q.x, q.z); Check22(Mathf.Abs(off - g.SurfaceHeight(q.x, q.z)) < 1e-4f && Mathf.Abs(on - pl.SupportHeight(q.x, q.z)) < 1e-4f, $"off his feet get the snow's top as before, on they get the height he stands at ({(off - on) * 100f:0} cm apart 6 m ahead)"); }
            float Solid(float x, float z, float y) { float top = g.FirmHeight(x, z); foreach (var h in Physics.RaycastAll(new Vector3(x, y + 0.6f, z), Vector3.down, 1.6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl.transform)) top = Mathf.Max(top, h.point.y); return top; }

            Vector3 lt = default, rt = default; float Gap(Vector3 p, float w, float y) { var q = Quaternion.Euler(0f, w, 0f); var a = p + q * new Vector3(lt.x, 0f, lt.z); var b = p + q * new Vector3(rt.x, 0f, rt.z); return Mathf.Abs(Solid(a.x, a.z, y) - Solid(b.x, b.z, y)); }
            // ---- where he woke: three cheap ways out, tried and put back ----
            {
                var at = pl.transform.position; float yaw = pl.transform.eulerAngles.y, y = at.y; var s = mix.Settings; float drop0 = s.maxHipDrop; KneeStill("wake_now");
                foreach (float d in new[] { 0.06f, 0f }) { s.maxHipDrop = d; yield return go(1f); KneeLine($"where he woke, hips put down at most {d * 100f:0} cm"); KneeStill($"wake_hips_{d * 100f:0}"); }
                s.maxHipDrop = drop0; yield return go(0.5f);
                lt = pl.transform.InverseTransformPoint(B(HumanBodyBones.LeftToes).position); rt = pl.transform.InverseTransformPoint(B(HumanBodyBones.RightToes).position);
                string line = ""; float bestW = yaw, best = Gap(at, yaw, y); for (int i = 0; i < 24; i++) { float w = yaw + i * 15f, k = Gap(at, w, y); if (i % 2 == 0) line += $" {i * 15} deg {k * 100f:0}"; if (k < best - 0.005f) { best = k; bestW = w; } }
                Say($"  where he woke, the floor's step between his two toes, cm, by the way he faces (0 = as he wakes):{line}; the least {best * 100f:0} cm at {Mathf.DeltaAngle(yaw, bestW):0} deg");
                Vector3 flat = at; float far = 9f; for (float rr = 0.1f; rr <= 2f && far > 8f; rr += 0.1f) for (int i = 0; i < 24; i++) { var p = at + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * rr; float f = Solid(p.x, p.z, y); if (Mathf.Abs(f - y) > 0.3f || Gap(p, yaw, y) > 0.04f) continue; p.y = f; if (Physics.CheckCapsule(p + Vector3.up * 0.55f, p + Vector3.up * 1.6f, 0.28f, ~(1 << pl.gameObject.layer), QueryTriggerInteraction.Ignore)) continue; flat = p; far = rr; break; }
                if (far < 8f) { Say($"  the nearest place with at most 4 cm between his toes, facing the same way: {far * 100f:0} cm off, at {flat - at:F2} from where he wakes"); pl.Teleport(flat + Vector3.up * 0.05f, yaw); yield return go(1.5f); KneeLine("that flatter place"); KneeStill("wake_flatter"); }
                else Say("  no place with at most 4 cm between his toes within 2 m of where he wakes");
                if (Mathf.Abs(Mathf.DeltaAngle(yaw, bestW)) > 1f) { pl.Teleport(at + Vector3.up * 0.05f, bestW); fc.Yaw = bestW; fc.ResetClip(); yield return go(2.5f); Say($"  (his body faces {Mathf.DeltaAngle(yaw, B(HumanBodyBones.Hips).eulerAngles.y):0} deg from how he wakes)"); KneeLine($"where he woke, turned {Mathf.DeltaAngle(yaw, bestW):0} deg"); KneeStill("wake_turned"); }
            }

            // ---- fresh snow: a lane 5 m long nobody trod, one for each way ----
            var used = new System.Collections.Generic.List<Vector3>(); Vector3 lane = default; float laneYaw = 0f, laneDeep = 0f, laneDeg = 0f;
            bool Find(float loMin, float loMax, float degMin, float degMax)
            {
                var c = pl.transform.position; for (float rr = 8f; rr < 90f; rr += 1.5f) for (int i = 0; i < 24; i++)
                {
                    var p = c + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * rr; if (used.Exists(u => (u - p).sqrMagnitude < 150f) /* a lane is up to 11 m long */) continue; float w = i * 45f % 360f; var f = Quaternion.Euler(0f, w, 0f) * Vector3.forward; bool ok = true; float deep = 0f, y0 = g.FirmHeight(p.x, p.z), y5 = y0;
                    for (float d = -0.5f; d <= 5.5f && ok; d += 0.5f) { var q = p + f * d; float fy = g.FirmHeight(q.x, q.z), lo = g.SurfaceHeight(q.x, q.z) - fy; deep += lo / 13f; if (lo < loMin || lo > loMax || Mathf.Abs(Solid(q.x, q.z, fy + 0.5f) - fy) > 0.08f || Physics.CheckSphere(new Vector3(q.x, fy + 1f, q.z), 0.5f, ~0, QueryTriggerInteraction.Ignore)) ok = false; if (d >= 4.99f && d < 5.4f) y5 = fy; }
                    float deg = Mathf.Atan2(y5 - y0, 5f) * Mathf.Rad2Deg; if (!ok || Gap(new Vector3(p.x, y0, p.z), w, y0) > (degMax < 5f ? 0.015f : 9f) || deg < degMin || deg > degMax) continue; lane = new Vector3(p.x, y0, p.z); laneYaw = w; laneDeep = deep; laneDeg = deg; used.Add(p); return true;
                }
                return false;
            }
            var wf = Object.FindAnyObjectByType<WorldFeet>(); var std = new KneeSum[3]; var walk = new KneeSum[3]; int[] lanes = new int[3];
            int round = 0; foreach (var (place, a, b, lo, hi) in new[] { ("flat, loose snow", 0.1f, 0.3f, -4f, 4f), ("flat, loose snow", 0.1f, 0.3f, -4f, 4f), ("flat, loose snow", 0.1f, 0.3f, -4f, 4f), ("up a slope", 0.05f, 0.35f, 10f, 22f) })
            {
                round++; for (int m = 0; m < 2; m++)
                {
                    string how = m == 0 ? "before" : "after"; bool pics = round == 1 || round == 4; bool slope = lo > 0f; if (!Find(a, b, m > 0 && slope && laneDeg > 0f ? laneDeg - 1.5f : lo, m > 0 && slope && laneDeg > 0f ? laneDeg + 1.5f : hi)) { Say($"  {place}, {how}: no fresh lane within 90 m"); continue; }
                    Reach(m > 0); pl.Teleport(lane + Vector3.up * 0.1f, laneYaw); fc.Yaw = laneYaw; fc.Pitch = 8f; fc.ResetClip(); yield return go(2f); var st = new KneeSum(); for (int i = 0; i < 30; i++) { yield return go(0.001f); See(st); }
                    Say($"  {place}, {how}: a fresh lane, {laneDeep * 100f:0} cm of loose snow, {laneDeg:0} deg up"); KneeLine($"{place}, {how}"); if (pics) KneeStill($"{(lo < 0f ? "flat" : "slope")}_{how}_standing"); Say($"  {place}, {how}, standing: {st.Tell()}");
                    var wk = new KneeSum(); int p0 = wf ? wf.Prints : 0; var from = pl.transform.position; In5.Hold(Key.W, true); yield return go(0.6f); for (int i = 0; i < 60; i++) { yield return go(0.001f); See(wk); if (i == 40 && pics) KneeStill($"{(lo < 0f ? "flat" : "slope")}_{how}_walking"); }
                    In5.Hold(Key.W, false); yield return go(1f); var gone = pl.transform.position - from; gone.y = 0f; Say($"  {place}, {how}, walking {gone.magnitude:0.0} m: {wk.Tell()}; footprints pressed {(wf ? wf.Prints - p0 : -1)}"); if (lo < 0f) { lanes[m]++; void Add(KneeSum[] to, KneeSum k) { var t = to[m] ??= new KneeSum(); t.N += k.N; t.Under += k.Under; t.L += k.L; t.R += k.R; t.Low = Mathf.Min(t.Low, k.Low); t.Toe += k.Toe; t.Jumps.AddRange(k.Jumps); if (k.Jump > t.Jump) { t.Jump = k.Jump; t.JDrop = k.JDrop; t.JBody = k.JBody; t.JClip = k.JClip; } } Add(std, st); Add(walk, wk); }
                }
            }
            Reach(row); for (int m = 0; m < 2; m++) if (walk[m] != null) Say($"  ALL FLAT LANES, {(m == 0 ? "before" : $"after, his hips follow in {mix.Settings.kneeHipS:0.00} s (before {mix.Settings.hipDampS:0.00})")}, {lanes[m]} lanes, walking: {walk[m].Tell()}");
            if (std[0] == null || std[1] == null) { Check22(false, "two fresh flat lanes"); yield break; }
            float A(KneeSum k) => Mathf.Min(k.L, k.R) / k.N;
            Check22(A(std[1]) >= 130f, $"standing on fresh loose snow his more bent knee is {A(std[1]):0} deg (before {A(std[0]):0}; on hard ground 146; 130 wanted, my own limit)");
            Check22(std[1].Under == 0, $"standing, no toe is inside the firm layer ({std[1].Under} of {std[1].N} frames)"); Check22(walk[1].Jump <= walk[0].Jump + 0.01f, $"walking, his hips do not jump more than before ({walk[1].Jump * 100f:0.0} cm in a frame, before {walk[0].Jump * 100f:0.0})");
        }
    }
}
