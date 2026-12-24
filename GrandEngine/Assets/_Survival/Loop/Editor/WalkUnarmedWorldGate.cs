using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // WALK-UNARMED-1 (Coder 5): the plain walk proved in the crash world, not only on the bench. The rifle goes on his back by the bar key,
    // he stands, walks and runs forward by real keys; stills from behind and from the side.
    // Windowed:  -executeMethod GE.Survival.Loop.EditorTools.LoopTools.WalkUnarmedWorldGate
    public static partial class LoopTools
    {
        public static void WalkUnarmedWorldGate() => GateGo(WalkUnarmedWorldRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });
        static IEnumerator WalkUnarmedWorldRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || !wp.Rig.Mix) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var mix = rig.Mix; var pl = rig.Player.transform; var cam = rig.Cam; var gun = wp.Gun;
            Time.captureFramerate = 30; yield return Seconds(6f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var an = mix.GetComponentInChildren<Animator>(); Transform sl = an.GetBoneTransform(HumanBodyBones.LeftUpperArm), sr = an.GetBoneTransform(HumanBodyBones.RightUpperArm), hl = an.GetBoneTransform(HumanBodyBones.LeftUpperLeg), hr = an.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            Debug.Log($"LOOPC WALK-UNARMED-1 in the crash world. plain clips in the set {mix.Settings.plainClips}, plainWalk {mix.Settings.plainWalk:0.00}, crouch speed {mix.Settings.crouchSpeed:0.00} m/s. Turned = degrees to his right of the way he goes (standing: of his own front), mean over 2 s, the run 1.2 s (least to most)");

            float[] sh = new float[6], hp = new float[6]; int row = 0; Vector3 home = pl.position;
            IEnumerator Go(string tag, string what, bool walk, bool run, bool shots)
            {
                var back = home - pl.position; back.y = 0f; float want = back.magnitude > 2f ? Mathf.Atan2(back.x, back.z) * Mathf.Rad2Deg : pl.eulerAngles.y; /* back over the ground he has walked: the crash site is ringed with boulders, and running into one he climbs it */ float win = run ? 1.2f : 2f;
                float way = OpenWay(wp, pl.position, want, 10f, out bool open); cam.ResetView(way); yield return Seconds(0.8f);
                if (walk) GateInput.Hold(Key.W, true); if (run) GateInput.Hold(Key.LeftShift, true);
                yield return Seconds(run ? 0.6f : walk ? 1.0f : 0.3f);
                float sS = 0f, sH = 0f, loS = 999f, hiS = -999f, top = 0f, plain = 0f; int n = 0; string states = ""; float until = Time.time + win; Vector3 from = pl.position; bool shot = false;
                while (Time.time < until)
                {
                    var v = rig.Player.FlatVelocity; v.y = 0f; var go = walk && v.sqrMagnitude > 0.25f ? v.normalized : FlatWu(mix.transform.forward);
                    var a = sr.position - sl.position; a.y = 0f; var b = hr.position - hl.position; b.y = 0f; var right = Vector3.Cross(Vector3.up, go);
                    float ds = Vector3.SignedAngle(right, a, Vector3.up), dh = Vector3.SignedAngle(right, b, Vector3.up);
                    sS += ds; sH += dh; n++; loS = Mathf.Min(loS, ds); hiS = Mathf.Max(hiS, ds); top = Mathf.Max(top, rig.Player.Speed); plain += mix.PlainW; if (!states.Contains(mix.State)) states += mix.State + " ";
                    if (shots && !shot && Time.time > until - win * 0.5f)
                    {
                        shot = true; var f = FlatWu(mix.transform.forward); var r = Vector3.Cross(Vector3.up, f);
                        Shot("walk_unarmed_world_" + tag + "_behind", pl.position - f * 3.2f + Vector3.up * 1.3f, pl.position + Vector3.up * 1.0f, "WALK-UNARMED-1, the crash world: " + what + ", from behind"); yield return null;
                        Shot("walk_unarmed_world_" + tag + "_side", pl.position + r * 3.2f + Vector3.up * 1.2f, pl.position + Vector3.up * 1.0f, "WALK-UNARMED-1, the crash world: " + what + ", from the side");
                    }
                    yield return null;
                }
                GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false);
                sh[row] = sS / n; hp[row] = sH / n; row++;
                Debug.Log($"LOOPC   {what,-44} went {Vector3.Distance(from, pl.position):0.0} m in {win:0.0} s, top speed {top:0.00} m/s  shoulders {sS / n:+0.0;-0.0} ({loS:+0;-0} to {hiS:+0;-0})  hips {sH / n:+0.0;-0.0}  plain {plain / n:0.00}  rifle on his back {mix.RifleStowed}  states {states} open way {(open ? "found" : "NOT found")}");
                yield return Seconds(0.8f);
            }
            float w = Time.time; while (Time.time - w < 5f && (!wp.RifleOut || mix.RifleStowed || mix.Reaching)) yield return null;
            Check(wp.RifleOut && !mix.RifleStowed, "1: the rifle is in his hands at the start");
            yield return Go("armed_idle", "the rifle in his hands, standing", false, false, false);
            yield return Go("armed_walk", "the rifle in his hands, walking", true, false, true);
            yield return GateInput.Tap(GateInput.Digit(0)); w = Time.time; while (Time.time - w < 4f && !(mix.RifleStowed && !gun.enabled)) yield return null;
            Check(mix.RifleStowed, $"2: a bar place picked: the rifle is on his back (on his back {mix.RifleStowed})"); yield return Seconds(1.5f);
            Check(mix.PlainW > 0.99f, $"2: standing with the rifle on his back, the plain set is in (plain {mix.PlainW:0.00})");
            yield return Go("unarmed_idle", "the rifle on his back, standing", false, false, true);
            yield return Go("unarmed_walk", "the rifle on his back, walking", true, false, true);
            yield return Go("unarmed_run", "the rifle on his back, running (Left Shift)", true, true, true);
            Check(Mathf.Abs(sh[2]) < 8f && Mathf.Abs(hp[2]) < 8f, $"3: standing unarmed he stands square (shoulders {sh[2]:+0.0;-0.0}, hips {hp[2]:+0.0;-0.0}; limit 8)");
            Check(Mathf.Abs(sh[3]) < 8f && Mathf.Abs(hp[3]) < 8f, $"3: walking unarmed he is square to the way he goes (shoulders {sh[3]:+0.0;-0.0}, hips {hp[3]:+0.0;-0.0}; limit 8; with the rifle in his hands {sh[1]:+0.0;-0.0}, {hp[1]:+0.0;-0.0})");
            Check(Mathf.Abs(sh[4]) < 8f && Mathf.Abs(hp[4]) < 8f, $"3: running unarmed he is square to the way he goes (shoulders {sh[4]:+0.0;-0.0}, hips {hp[4]:+0.0;-0.0}; limit 8)");
            yield return GateInput.Tap(GateInput.Digit(0)); w = Time.time; while (Time.time - w < 5f && !(wp.RifleOut && !mix.RifleStowed && !mix.Reaching)) yield return null; yield return Seconds(0.8f);
            Check(wp.RifleOut && !mix.RifleStowed && mix.PlainW < 0.01f, $"4: the same key again: the rifle is in his hands and the rifle set plays (plain {mix.PlainW:0.00})");
            GateInput.End(); SleeperStart.Set(false); Done();
        }
        static Vector3 FlatWu(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
    }
}
