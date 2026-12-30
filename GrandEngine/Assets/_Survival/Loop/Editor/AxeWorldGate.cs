using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // AXE-MIX (Coder 5; the director 12-25: "Please fix axe chopping too. Animation is really bad. Try mixamo ?"): in the crash world, by the real mouse,
    // he fells a standing tree with the sideways cut and cuts lying wood with the overhead cut, the button held all the time. Red if a blow is not a
    // clip, if the frame of a hit does not show the clip's hit, if the time from blow to blow is not the swing's own, if his hips rise or sink from blow
    // to blow (the old fault: he stood up straight in the fourth blow), or if his hand jumps where one swing goes into the next.
    // Every frame of both cuts is saved twice (from the side, and the play view), 30 a second = game speed: %TEMP%/axe_mix/<cut>_<view>/f00000.jpg
    // Windowed:  -executeMethod GE.Survival.Loop.EditorTools.LoopTools.AxeWorldGate
    public static partial class LoopTools
    {
        public const string AxeStandIn = "STAND-IN clips (one-handed), not the final ones. Placed by the test: the tree, the lying trunk, the axe, where he stands.";
        public static void AxeWorldGate() => GateGo(AxeWorldRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });
        public static string AxeClipFolder => Path.Combine(Path.GetTempPath(), "axe_mix");

        static float PieceM(Vector3 feet, GE.Survival.Fire.WoodPiece p) { var q = feet + Vector3.up * 1.2f; var ab = p.B - p.A; float t = Mathf.Clamp01(Vector3.Dot(q - p.A, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)); return Vector3.Distance(q, p.A + ab * t) - p.R; } // WoodAxe.PieceOk's measure
        static Camera axeCam; static RenderTexture axeRt; static Texture2D axeTex;
        static void AxeGrab(Vector3 from, Vector3 at, float fov, string path)
        {
            if (!axeCam) { var go = new GameObject("AxeFilm"); axeCam = go.AddComponent<Camera>(); axeCam.enabled = false; axeCam.nearClipPlane = 0.05f; axeCam.farClipPlane = 400f; axeRt = new RenderTexture(960, 540, 24); axeTex = new Texture2D(960, 540, TextureFormat.RGB24, false); }
            var main = Camera.main; if (main) { axeCam.clearFlags = main.clearFlags; axeCam.backgroundColor = main.backgroundColor; axeCam.cullingMask = main.cullingMask; }
            axeCam.fieldOfView = fov; axeCam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at - from));
            axeCam.targetTexture = axeRt; axeCam.Render(); axeCam.targetTexture = null; var prev = RenderTexture.active; RenderTexture.active = axeRt;
            axeTex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); axeTex.Apply(); RenderTexture.active = prev; File.WriteAllBytes(path, axeTex.EncodeToJPG(88));
        }

        // the picture just taken, at half its size
        static Color32[] AxeHalf() { var px = axeTex.GetPixels32(); var o = new Color32[480 * 270]; for (int y = 0; y < 270; y++) for (int x = 0; x < 480; x++) o[y * 480 + x] = px[y * 2 * 960 + x * 2]; return o; }
        // pictures side by side, left to right and down
        static void AxeSheet(List<Color32[]> pics, string name)
        {
            if (pics.Count == 0) { Debug.Log($"LOOPC   no strip {name}: no frame after the last swing"); return; }
            const int cols = 4; int rows = (pics.Count + cols - 1) / cols; var tex = new Texture2D(cols * 480, rows * 270, TextureFormat.RGB24, false); tex.SetPixels32(new Color32[cols * 480 * rows * 270]);
            for (int i = 0; i < pics.Count; i++) tex.SetPixels32(i % cols * 480, (rows - 1 - i / cols) * 270, 480, 270, pics[i]);
            tex.Apply(); string file = Path.GetFullPath($"../reports/anim/axe-mix-1/{name}.jpg"); File.WriteAllBytes(file, tex.EncodeToJPG(88)); UnityEngine.Object.DestroyImmediate(tex); Debug.Log($"LOOPC   strip {file}: {pics.Count} frames, every second one from the end of the last swing on");
        }

        struct Blow { public float At, ClipS, W, Hips, Lean, HandUp, HandFwd, HeadCm, EdgeCm, ReachM, PalmCm, TurnDeg, BendDeg, LeftCm, HandleDeg, CarryCm, WristsCm, HipsDeg; public bool Clip, Side; }
        // the button held until done() or maxBlows: every frame filmed and measured
        static IEnumerator AxeChop(string cut, WorldPlayer wp, LoopSwing sw, System.Func<bool> done, int maxBlows, float afterS, List<Blow> blows, float[] seam, System.Action<string> log, Vector3? trunk = null, float trunkR = 0f)
        {
            var rig = wp.Rig; var mix = rig.Mix; var pl = rig.Player.transform; var an = mix.Anim; var cam = rig.Cam;
            Transform hips = an.GetBoneTransform(HumanBodyBones.Hips), hand = an.GetBoneTransform(HumanBodyBones.RightHand), chest = an.GetBoneTransform(HumanBodyBones.UpperChest) ?? an.GetBoneTransform(HumanBodyBones.Chest);
            Transform fl = an.GetBoneTransform(HumanBodyBones.LeftFoot), fr = an.GetBoneTransform(HumanBodyBones.RightFoot);
            string dSide = Path.Combine(AxeClipFolder, cut + "_side"), dPlay = Path.Combine(AxeClipFolder, cut + "_play"); foreach (var d in new[] { dSide, dPlay }) { if (Directory.Exists(d)) Directory.Delete(d, true); Directory.CreateDirectory(d); }
            var body0 = mix.transform; Vector3 sideFrom = pl.position + body0.right * 4.2f + body0.forward * 0.6f + Vector3.up * 1.25f, sideAt = pl.position + body0.forward * 0.6f + Vector3.up * 1.0f;
            var grip = sw.GetComponent<LoopGrip>(); int g0 = grip ? grip.Samples.Count : 0; int c0 = sw.Contacts.Count, n = 0, frames = 0; float t0 = Time.time, lastT = -1f, endAt = -1f; Vector3 lastHand = body0.InverseTransformPoint(hand.position), lastHips = body0.InverseTransformPoint(hips.position);
            Vector3 flMin = Vector3.one * 999f, flMax = -flMin, frMin = flMin, frMax = -flMin, plMin = flMin, plMax = -flMin, lfMin = flMin, lfMax = -flMin; float lfAtT = -1f, lfFar = 0f; int lfBlow = 0; Vector3 lf0 = Vector3.zero; bool lfHave = false; float worstHand = 0f, worstAt = 0f; string worstPart = "";
            // AXE-IN-1: which frames are inside, and the head's way back after every hit
            GateInput.Mouse(true); bool said = false; int inTrunk = 0; var axeIn = new System.Text.StringBuilder(); var axeWay = new System.Text.StringBuilder(); var axeEnd = new System.Text.StringBuilder(); Vector3 headWas = Vector3.zero, handWas = Vector3.zero; var rotWas = Quaternion.identity; Vector3 lineWas = Vector3.forward; float endTurn = 0f; string endTurnAt = ""; var strip = new List<Color32[]>(); var stripP = new List<Color32[]>(); int endFrame = 0; bool headHad = false; float swungAt = -9f, endStep = 0f; string endStepAt = ""; var handL = an.GetBoneTransform(HumanBodyBones.LeftHand);
            while (Time.time - t0 < 90f)
            {
                yield return null; Warm(); frames++;
                var h = body0.InverseTransformPoint(hand.position); var hp = body0.InverseTransformPoint(hips.position); float t = sw.SwingT; float step = (h - lastHand).magnitude;
                if (lastT >= 0f && t >= 0f && t < lastT - 0.3f) { seam[0] = Mathf.Max(seam[0], step); seam[1] = Mathf.Max(seam[1], (hp - lastHips).magnitude); seam[2]++; } // one swing into the next
                if (mix.ChopW > 0.5f && step > worstHand) { worstHand = step; worstAt = Time.time - t0; worstPart = t < 0f ? "between swings" : t < sw.SwingUp ? "wind-up" : t < sw.SwingUp + sw.SwingStrike + 0.001f ? "strike" : "way back"; }
                if (mix.ChopW > 0.9f) { flMin = Vector3.Min(flMin, fl.position); flMax = Vector3.Max(flMax, fl.position); frMin = Vector3.Min(frMin, fr.position); frMax = Vector3.Max(frMax, fr.position); plMin = Vector3.Min(plMin, pl.position); plMax = Vector3.Max(plMax, pl.position); var lf = pl.InverseTransformPoint(fl.position); if (!lfHave) { lfHave = true; lf0 = lf; } lfMin = Vector3.Min(lfMin, lf); lfMax = Vector3.Max(lfMax, lf); if ((lf - lf0).magnitude > lfFar) { lfFar = (lf - lf0).magnitude; lfAtT = sw.SwingT; lfBlow = blows.Count; } }
                // the Checker's note 3: away from the hit, is the axe's head inside the trunk? (the hit itself: from the strike's start to 0.15 s after it)
                if (trunk.HasValue && grip && mix.ChopW > 0.5f && !(t >= sw.SwingUp - 0.02f && t <= sw.SwingUp + sw.SwingStrike + 0.15f) && Flat(grip.HeadAt - trunk.Value).magnitude < trunkR && grip.HeadAt.y > trunk.Value.y) { inTrunk++; axeIn.Append($" [after blow {n}: {Time.time - t0:0.00} s, {(t < 0f ? "no swing" : t < sw.SwingUp ? "wind-up" : t < sw.SwingUp + sw.SwingStrike ? "strike" : "way back")}, clock {t:0.000} (up {sw.SwingUp:0.000}, strike {sw.SwingStrike:0.000}, back {sw.SwingBack:0.000}), clip {mix.ChopClipS:0.000} s, {(trunkR - Flat(grip.HeadAt - trunk.Value).magnitude) * 100f:0.0} cm inside, {(grip.HasAim ? Vector3.Distance(grip.HeadAt, grip.AimAt) * 100f : -1f):0.0} cm from the aimed wood, arms carried {grip.CarryCm:0.0} cm]"); }
                if (t >= 0f) swungAt = Time.time;
                if (grip)
                {
                    var hl = Quaternion.Inverse(pl.rotation) * (grip.HeadAt - hand.position); var hr = Quaternion.Inverse(pl.rotation) * grip.HandleRot; float ht = Quaternion.Angle(rotWas, hr); float hs = (grip.HeadAt - headWas).magnitude * 100f, hd = (hand.position - handWas).magnitude * 100f;
                    if (t < 0f && n > 0 && headHad && Time.time - swungAt < 1.2f)
                    {
                        if (hs > endStep) { endStep = hs; endStepAt = $"after blow {n}, {Time.time - swungAt:0.00} s after the swing"; }
                        if (ht > endTurn) { endTurn = ht; endTurnAt = $"after blow {n}, {Time.time - swungAt:0.00} s after the swing"; }
                        axeEnd.Append($" {n}:{Time.time - swungAt:0.00}={(trunk.HasValue ? $"{(Flat(grip.HeadAt - trunk.Value).magnitude - trunkR) * 100f:0}" : "-")}/{hs:0}/{hd:0}/{Vector3.Angle(lineWas, hl):0}/{ht:0}/{grip.RawTurnDeg:0}/{grip.TwoW:0.00}/{grip.HandW01:0.00}/{mix.ChopW:0.00}");
                    }
                    headWas = grip.HeadAt; handWas = hand.position; lineWas = hl; rotWas = hr; headHad = true;
                }
                if (trunk.HasValue && grip && mix.ChopW > 0.5f && t >= sw.SwingUp) axeWay.Append($" {n}:{t - sw.SwingUp - sw.SwingStrike:+0.00;-0.00}={(Flat(grip.HeadAt - trunk.Value).magnitude - trunkR) * 100f:0.0}/{grip.CarryCm:0}");
                lastHand = h; lastHips = hp; if (t >= 0f) lastT = t;
                AxeGrab(sideFrom, sideAt, 42f, Path.Combine(dSide, $"f{frames - 1:00000}.jpg"));
                bool keep = t < 0f && n > 0 && Time.time - swungAt < 1.05f; if (t >= 0f) { strip.Clear(); stripP.Clear(); endFrame = 0; } else if (keep) endFrame++;
                keep &= endFrame % 2 == 1; if (keep) strip.Add(AxeHalf()); // every second frame after the last swing
                var mc = cam.Cam.transform; AxeGrab(mc.position, mc.position + mc.forward, cam.Cam.fieldOfView, Path.Combine(dPlay, $"f{frames - 1:00000}.jpg")); if (keep) stripP.Add(AxeHalf());
                while (sw.Contacts.Count > c0 + n)
                {
                    var c = sw.Contacts[c0 + n]; n++; var up = body0.InverseTransformDirection(chest.position - hips.position).normalized;
                    blows.Add(new Blow { At = Time.time - t0, ClipS = mix.ChopClipS, W = mix.ChopW, Hips = hp.y, Lean = Mathf.Asin(up.z) * Mathf.Rad2Deg, HandUp = h.y, HandFwd = h.z, Clip = c.Clip, Side = c.Side, WristsCm = handL ? (hand.position - handL.position).magnitude * 100f : -1f, HipsDeg = grip && grip.HasAim ? Vector3.Angle(Flat(mix.transform.forward), Flat(grip.AimAt - pl.position)) : -1f });
                    File.Copy(Path.Combine(dSide, $"f{frames - 1:00000}.jpg"), Path.GetFullPath($"../reports/anim/axe-mix-1/{cut}_blow_{n}_side.jpg"), true);
                    File.Copy(Path.Combine(dPlay, $"f{frames - 1:00000}.jpg"), Path.GetFullPath($"../reports/anim/axe-mix-1/{cut}_blow_{n}_play.jpg"), true);
                }
                if (n == 0 && Time.time - t0 > 8f) break; // nothing swung
                if (n > 0 && endAt < 0f && !said && sw.SwingT < 0f && Time.time - t0 - blows[n - 1].At > 4f) { said = true; var dg = Object.FindFirstObjectByType<GE.Survival.Dig2.Dig2Rig>(); log($"{cut}: no new swing 4 s after blow {n}: hold {(dg ? dg.Hold : false)}, stowed {(dg ? dg.Stowed : false)}, tool {(dg ? dg.Tool.ToString() : "none")}, on wood {(dg && dg.AxeTarget != null && dg.AxeTarget() != null)}, aim {(dg ? dg.HasAim : false)} in reach {(dg ? dg.AimInReach : false)}, he at {wp.transform.position}"); }
                if (endAt < 0f && (done() || n >= maxBlows)) { endAt = Time.time; GateInput.Mouse(false); }
                if (endAt >= 0f && Time.time - endAt > afterS) break;
            }
            GateInput.Mouse(false);
            if (trunk.HasValue) { log($"{cut}: the frames with the axe's head inside the trunk (its radius here {trunkR * 100f:0.0} cm):{(inTrunk == 0 ? " none" : axeIn.ToString())}"); log($"{cut}: the head's way from the strike on, blow:s from the hit=cm outside the bark (minus = inside)/cm the arms carried it:{axeWay}"); }
            // AXE-WHIP-1: after the last blow the head whipped round, up to 62 cm in a frame. 30 is my own limit: between two blows it moves 22
            log($"{cut}: the 1.2 s after a swing, blow:s after it=cm outside the bark/cm the head moved in the frame/cm his right hand moved/deg the line from hand to head turned/deg the whole axe turned, its facing too/deg the one-handed hold's own hold turned before the easing/two hands' share/hand's share against the back/the cut's share of his body:{axeEnd}");
            if (grip) Check(endStep > 0f && endStep < 30f, $"{cut}: after a swing the axe comes to rest without a whip: its head moves at most {endStep:0} cm in a frame ({endStepAt}; limit 30)");
            // 15 is my own limit too: the hold turns the handle at most 8 deg in a frame, his own body's turn comes on top
            if (grip) Check(endTurn > 0f && endTurn < 15f, $"{cut}: after a swing the axe does not flick round: it turns at most {endTurn:0} deg in a frame, its facing too ({endTurnAt}; limit 15)");
            AxeSheet(strip, $"{cut}_after_the_last_blow_side"); AxeSheet(stripP, $"{cut}_after_the_last_blow_play");
            if (trunk.HasValue) Check(inTrunk == 0, $"{cut}: away from the hit the axe's head stays out of the trunk ({inTrunk} frames inside it; the hit is the strike and 0.15 s after it)");
            // the axe's head to the wood it was going for, in the frame of each hit (the grip's own measure)
            if (grip) { int bi = 0; for (int i = g0; i < grip.Samples.Count && bi < blows.Count; i++) { var sm = grip.Samples[i]; if (sm.Phase != "hit") continue; var b = blows[bi]; b.HeadCm = sm.HeadAimCm; b.EdgeCm = sm.EdgeAimCm; b.ReachM = sm.ArmToAimM; b.PalmCm = sm.PalmCm; b.TurnDeg = sm.HandTurnDeg; b.BendDeg = sm.HandBendDeg; b.LeftCm = sm.LeftCm; b.HandleDeg = sm.ClipHandleDeg; b.CarryCm = sm.CarryCm; blows[bi++] = b; } }
            log($"{cut}: feet, where the movement is: his body's own place moved in a box {(plMax.x - plMin.x) * 100f:0} x {(plMax.z - plMin.z) * 100f:0} cm (world axes, as the feet's boxes); his left foot against his body, in his own axes: {(lfMax.x - lfMin.x) * 100f:0} cm sideways, {(lfMax.z - lfMin.z) * 100f:0} cm forward and back, {(lfMax.y - lfMin.y) * 100f:0} cm up and down; furthest from where it began {lfFar * 100f:0} cm, {lfAtT:0.00} s into a swing, after blow {lfBlow}");
            log($"{cut}: {n} blows in {frames} frames ({frames / 30f:0.0} s, filmed in {AxeClipFolder}); his right hand's longest step in one frame {worstHand * 100f:0} cm (at {worstAt:0.00} s, in the {worstPart}); where one swing goes into the next: hand at most {seam[0] * 100f:0} cm, hips {seam[1] * 100f:0.0} cm in the frame ({seam[2]:0} such frames); his feet over the whole cut: left moved in a box {(flMax - flMin).x * 100f:0} x {(flMax - flMin).z * 100f:0} cm, right {(frMax - frMin).x * 100f:0} x {(frMax - frMin).z * 100f:0} cm");
        }
        static void AxeBlows(string cut, List<Blow> blows, bool side, float hitClipS, float swingS, float[] seam)
        {
            string s = ""; float hMin = 9f, hMax = -9f, lMin = 99f, lMax = -99f; int clips = 0, onHit = 0, full = 0, sided = 0; float worstGap = 0f;
            for (int i = 0; i < blows.Count; i++)
            {
                var b = blows[i]; hMin = Mathf.Min(hMin, b.Hips); hMax = Mathf.Max(hMax, b.Hips); lMin = Mathf.Min(lMin, b.Lean); lMax = Mathf.Max(lMax, b.Lean); if (b.Clip) clips++; if (Mathf.Abs(b.ClipS - hitClipS) < 0.02f) onHit++; if (b.W > 0.95f) full++; if (b.Side == side) sided++;
                if (i > 0) worstGap = Mathf.Max(worstGap, Mathf.Abs(b.At - blows[i - 1].At - swingS));
                s += $" [{i + 1}: {b.At:0.00} s, clip at {b.ClipS:0.00} s, on him {b.W:0.00}, hips {b.Hips * 100f:0} cm, chest leans {b.Lean:0} deg, hand {b.HandUp * 100f:0} cm up {b.HandFwd * 100f:0} cm ahead, axe head {b.HeadCm:0} cm from the aimed wood (edge {b.EdgeCm:0}; the wood {b.ReachM:0.00} m from his shoulder), palm to handle {b.PalmCm:0.0} cm, the grip turned his hand {b.TurnDeg:0} deg from the clip's, hand bent {b.BendDeg:0} deg off the forearm, left palm to handle {b.LeftCm:0.0} cm, handle {b.HandleDeg:0} deg off the clip's own line, both arms carried the hands {b.CarryCm:0} cm to the wood, wrists {b.WristsCm:0} cm apart, hips {b.HipsDeg:0} deg off the wood]";
            }
            Debug.Log($"LOOPC   {cut}, the blows:{s}");
            float worstHead = 0f; int headSeen = 0; foreach (var b in blows) { if (b.ReachM > 0f) headSeen++; worstHead = Mathf.Max(worstHead, b.ReachM > 0f ? b.HeadCm : 999f); }
            Check(blows.Count > 0 && headSeen == blows.Count && worstHead < 10f, $"{cut}: in the frame of every hit the axe's head is on the wood it was going for (furthest {worstHead:0} cm; limit 10, the grip gate's own; measured in {headSeen} of {blows.Count} blows)");
            float tMin = 999f, tMax = -999f, leftWorst = 0f, palmWorst = 0f; foreach (var b in blows) { tMin = Mathf.Min(tMin, b.TurnDeg); tMax = Mathf.Max(tMax, b.TurnDeg); leftWorst = Mathf.Max(leftWorst, b.LeftCm < 0f ? 999f : b.LeftCm); palmWorst = Mathf.Max(palmWorst, b.PalmCm); }
            Check(blows.Count > 0 && tMax - tMin < 15f, $"{cut}: the grip turns his right hand the same in every blow: {tMin:0} to {tMax:0} deg from the clip's (within {tMax - tMin:0}; limit 15). The old fault: 84 deg in three blows and 116 in the fourth");
            Check(blows.Count > 0 && tMax < 60f, $"{cut}: the grip's turn of his right hand at the hit stays under 60 deg (most {tMax:0}; the one-handed stand-in had 66 to 116)");
            Check(blows.Count > 0 && leftWorst < 6f && palmWorst < 6f, $"{cut}: both hands on the handle at every hit: left palm at most {leftWorst:0.0} cm from the handle's line, right {palmWorst:0.0} cm (limit 6)");
            { float wMax = 0f, hMax2 = 0f; foreach (var b in blows) { wMax = Mathf.Max(wMax, b.WristsCm); hMax2 = Mathf.Max(hMax2, b.HipsDeg); } Check(blows.Count > 0 && wMax < 40f && hMax2 < 15f, $"{cut}: at every hit his wrists are together on the handle and his hips face the wood: wrists at most {wMax:0} cm apart (limit 40; 66 before the hung arms were taken off the clip), hips at most {hMax2:0} deg off the wood (limit 15; 57 before he was turned to it)"); }
            Check(blows.Count >= 4, $"{cut}: at least four blows with the button held ({blows.Count})");
            Check(clips == blows.Count && sided == blows.Count, $"{cut}: every blow is the {(side ? "sideways" : "overhead")} clip ({clips} clips, {sided} of the right kind, of {blows.Count})");
            Check(onHit == blows.Count, $"{cut}: the frame of every hit shows the clip's hit ({hitClipS:0.00} s into the clip; {onHit} of {blows.Count})");
            Check(full == blows.Count, $"{cut}: at every hit the clip has all of him ({full} of {blows.Count} over 0.95)");
            Check(blows.Count < 2 || worstGap < 0.12f, $"{cut}: blow to blow takes the swing's own time ({swingS:0.00} s; furthest off {worstGap:0.00} s): the damage's timing is where it was");
            Check(hMax - hMin < 0.05f && lMax - lMin < 8f, $"{cut}: he stands the same in every blow: his hips within {(hMax - hMin) * 100f:0.0} cm (limit 5), his chest's lean within {lMax - lMin:0} deg (limit 8). The old fault: he stood up straight in the fourth");
            Check(seam[2] >= 2 && seam[0] < 0.12f && seam[1] < 0.03f, $"{cut}: one swing goes into the next without a jump: hand {seam[0] * 100f:0} cm, hips {seam[1] * 100f:0.0} cm in that frame (limits 12 and 3; {seam[2]:0} such frames)");
        }

        static IEnumerator AxeWorldRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || !wp.Rig.Mix) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var mix = rig.Mix; var pl = rig.Player.transform; var cam = rig.Cam; var one = O; var loop = L; var sw = loop ? loop.GetComponent<LoopSwing>() : null; var axe = loop ? loop.GetComponent<WoodAxe>() : null; var wood = W;
            Time.captureFramerate = 30; yield return Seconds(6f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            Check(sw && axe && wood && I != null && I.Inv != null, $"0: the swing, the axe's rules, the wood and the pack are there (swing {(bool)sw}, axe {(bool)axe}, wood {(bool)wood})");
            if (!sw || !axe || !wood || I == null) { GateInput.End(); SleeperStart.Set(false); Done(); yield break; }
            Directory.CreateDirectory(Path.GetFullPath("../reports/anim/axe-mix-1"));
            if (I.Inv.CountOf("axe") == 0) { I.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); yield return Frames(3); }
            int at = AxePlace(); if (at >= 0 && !K.AxeInHand) yield return GateInput.Tap(GateInput.Digit(at)); yield return Seconds(0.8f);
            Check(at >= 0 && K.AxeInHand, $"0: the axe in his hand (given by the test, bar place {at + 1}); rifle in his hands {wp.RifleOut}");
            float swingS = loop.AxeSwingS; Debug.Log($"LOOPC AXE-MIX in the crash world. One swing {swingS:0.00} s (the rig's own). The clips, s: sideways start {sw.sideClip.x:0.00}, wound back {sw.sideClip.y:0.00}, hit {sw.sideClip.z:0.00}, end {sw.sideClip.w:0.00}; overhead start {sw.overClip.x:0.00}, top {sw.overClip.y:0.00}, hit {sw.overClip.z:0.00}, end {sw.overClip.w:0.00}");

            // ---- the slide back looks behind him (the Checker's notes 2 and 3, check 6dd5f3665): asked of the rule itself at three kinds of place ----
            {
                var g0 = wp.T.Ground; var h0 = pl.position; Vector3 fl = h0; bool flat = false, edge = false, fire = false; Vector3 eP = h0, eD = Vector3.forward, fP = h0, fD = Vector3.forward;
                for (float r = 0f; r <= 14f && !fire; r += 0.25f) for (int k = 0; k < (r == 0f ? 1 : 24) && !fire; k++) { var q = h0 + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * r; q.y = g0.SurfaceHeight(q.x, q.z); if (axe.FlameAt(q, 0.1f)) { fire = true; fD = Flat(q - h0).sqrMagnitude > 0.01f ? Flat(q - h0).normalized : Vector3.forward; fP = q - fD * 1.0f; fP.y = g0.SurfaceHeight(fP.x, fP.z); } }
                for (float r = 4f; r <= 400f && !(edge && flat); r += 2f) for (int k = 0; k < 24 && !(edge && flat); k++)
                {
                    var q = h0 + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * r; if (!g0.Contains(q.x - 2f, q.z - 2f) || !g0.Contains(q.x + 2f, q.z + 2f)) continue; q.y = g0.SurfaceHeight(q.x, q.z);
                    for (int d = 0; d < 8; d++) { var dd = Quaternion.Euler(0f, d * 45f, 0f) * Vector3.forward; float drop = q.y - g0.SurfaceHeight(q.x + dd.x * 0.6f, q.z + dd.z * 0.6f); if (!edge && drop > sw.backDropM + 0.15f && q.y - g0.SurfaceHeight(q.x + dd.x * 0.1f, q.z + dd.z * 0.1f) < sw.backDropM) { edge = true; eP = q; eD = dd; } }
                    if (!flat) { bool lv = true; for (int d = 0; d < 8; d++) { var dd = Quaternion.Euler(0f, d * 45f, 0f) * Vector3.forward; if (Mathf.Abs(q.y - g0.SurfaceHeight(q.x + dd.x * 0.7f, q.z + dd.z * 0.7f)) > 0.2f) lv = false; } if (lv && !axe.FlameAt(q, 2f)) { flat = true; fl = q; } }
                }
                float bF = flat ? sw.BackFree(fl, Vector3.forward, 0.7f) : -1f; string wF = sw.BackCutWhy;
                Check(flat && Mathf.Abs(bF - 0.7f) < 0.001f && wF == "", $"0: the slide's look behind, on level ground with no fire near: 0.7 m asked, {bF:0.00} m free (cut short by: '{wF}')");
                float bE = edge ? sw.BackFree(eP, eD, 0.7f) : -1f; string wE = sw.BackCutWhy;
                if (edge) Check(bE < 0.6f && wE == "an edge", $"0: the slide's look behind, with the ground {(eP.y - g0.SurfaceHeight(eP.x + eD.x * 0.6f, eP.z + eD.z * 0.6f)) * 100f:0} cm lower 0.6 m behind him ({Flat(eP - h0).magnitude:0} m from where he woke): 0.7 m asked, {bE:0.00} m free (cut short by: '{wE}'; the limit is a drop of {sw.backDropM * 100f:0} cm)");
                else Debug.Log("LOOPC   the slide's look behind at an edge: NOT TESTED, no place within 400 m where the ground drops that much over 0.6 m");
                float bB = fire ? sw.BackFree(fP, fD, 0.7f) : -1f; string wB = sw.BackCutWhy;
                if (fire) Check(bB < 0.7f && wB == "a fire", $"0: the slide's look behind, with a flaming piece 1.0 m behind him ({Flat(fP - h0).magnitude:0.0} m from where he woke): 0.7 m asked, {bB:0.00} m free (cut short by: '{wB}'; he is kept {sw.backFlameM * 100f:0} cm from a flame)");
                else Debug.Log("LOOPC   the slide's look behind at a fire: NOT TESTED, no flaming piece within 14 m of where he woke");
            }

            // ---- the sideways cut: a standing tree that needs at least five blows; one is planted if none stands near ----
            var g = wp.T.Ground; WoodAxe.Standing tree = null; float bd = float.MaxValue;
            foreach (var s in axe.Trees) { if (s.Falling || !s.Go || s.Swings > 0 || s.Burnt) continue; float d = Flat(s.At - pl.position).magnitude; if (d > 3f && d < 600f && s.Need >= 5 && s.Need <= 9 && d < bd) { bd = d; tree = s; } }
            // the crash keeps its own ground free of trees he can fell (it turns them to charred stumps), so the test plants one just outside that ground and puts him 6 m from it
            MonoBehaviour cw = null; foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "CrashWatchRig") cw = mb;
            var zd = cw ? cw.GetType().GetMethod("ZoneDist") : null; var cs = cw ? cw.GetType().GetField("S")?.GetValue(cw) : null; float noTree = cs != null ? (float)cs.GetType().GetField("noTreeM").GetValue(cs) : 0f;
            System.Func<Vector3, float> zone = q => zd != null ? (float)zd.Invoke(cw, new object[] { q }) : 999f; var dir0 = Flat(mix.transform.forward).normalized; Vector3 spot = pl.position; bool found = false;
            for (int a = 0; a < 12 && !found; a++) for (float d = 20f; d <= 160f && !found; d += 10f)
            {
                var p = pl.position + Quaternion.Euler(0f, a * 30f, 0f) * dir0 * d; if (!g.Contains(p.x - 8f, p.z - 8f) || !g.Contains(p.x + 8f, p.z + 8f)) break;
                if (zone(p) < noTree + 10f) continue; p.y = g.SurfaceHeight(p.x, p.z); float slope = Mathf.Abs(g.SurfaceHeight(p.x + 2f, p.z) - p.y) + Mathf.Abs(g.SurfaceHeight(p.x, p.z + 2f) - p.y); if (slope > 0.5f) continue;
                bool clear = true; foreach (var s in axe.Trees) if (Flat(s.At - p).magnitude < 5f) clear = false; if (!clear) continue; spot = p; found = true;
            }
            float cmAsk = float.TryParse(System.Environment.GetEnvironmentVariable("AXE_TREE_CM"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ca) ? ca : 14f; if (float.TryParse(System.Environment.GetEnvironmentVariable("AXE_BACK_MAX"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float bm)) sw.standBackMaxM = bm;
            tree = null; if (found) for (float cm = cmAsk; cm <= 40f && (tree == null || tree.Need < 5); cm += 3f)
            {
                if (tree != null && tree.Go) { axe.Trees.Remove(tree); Object.Destroy(tree.Go.gameObject); }
                tree = axe.PlantAt(spot, cm, cm * 0.5f, 6f, "thin tree");
            }
            if (tree != null) { var off = Quaternion.Euler(0f, 90f, 0f) * Flat(pl.position - spot).normalized * 6f; var p0 = spot + off; p0.y = g.SurfaceHeight(p0.x, p0.z); bd = Flat(pl.position - spot).magnitude; one.Move.Place(p0, Quaternion.LookRotation(-off).eulerAngles.y); yield return Seconds(1.5f); }
            Check(tree != null && tree.Need >= 5, $"1: a standing tree to fell ({(tree != null ? $"{tree.ButtCm:0} cm at the foot, {tree.H:0.0} m, needs {tree.Need} blows, planted by the test {bd:0} m from where he woke, outside the crash's ground; the test puts him 6 m from it" : "none")})");
            if (tree != null)
            {
                var to = Flat(pl.position - tree.At).normalized; float atM = float.TryParse(System.Environment.GetEnvironmentVariable("AXE_AT_M"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float am) ? am : -1f; var stand = tree.At + to * (atM > 0f ? atM : 1.2f + tree.ButtCm * 0.005f); stand.y = g.SurfaceHeight(stand.x, stand.z);
                { // AXE-MIX-1 (Lead 12-25): from just outside the reach there is no prompt and the cut does nothing
                    var so = tree.At + to * (axe.treeReach + 0.2f); so.y = g.SurfaceHeight(so.x, so.z); yield return GateInput.WalkTo(cam, pl, so, 0.12f, 60f); yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.4f, 0.6f, 240); yield return Seconds(1.2f);
                    float dOut = Flat(pl.position - tree.At).magnitude; string lab = axe.Label; int f0 = axe.SwingsFell; bool swung = false; var dgo = Object.FindFirstObjectByType<GE.Survival.Dig2.Dig2Rig>(); int sw0 = dgo ? dgo.Swings : 0, held0 = dgo ? dgo.AxeTooFarHolds : 0, ref0 = LoopSound.Count(LoopSound.Refused); string say0 = wood.SayNow, saidNew = ""; GateInput.Mouse(true); for (float t1 = Time.time; Time.time - t1 < 3f;) { yield return null; swung |= sw.SwingT >= 0f; var sn = wood.SayNow; if (sn != "" && sn != say0 && !saidNew.Contains(sn)) saidNew += "[" + sn + "]"; } GateInput.Mouse(false); yield return Seconds(1.5f); int swN = dgo ? dgo.Swings - sw0 : -1, refN = LoopSound.Count(LoopSound.Refused) - ref0, heldN = dgo ? dgo.AxeTooFarHolds - held0 : 0; bool quiet = !swung && swN == 0 && refN == 0 && saidNew == "" && heldN > 0; string quietS = $"; and the game stays quiet: no swing ({swN} started, seen on him {swung}), no new line on the screen ({(saidNew == "" ? "none" : saidNew)}), no refusal sound ({refN}); the dig rig held the press back in {heldN} frames";
                    Check(dOut > axe.treeReach && lab == "" && tree.Swings == 0 && axe.SwingsFell == f0 && quiet, $"1: from just outside the reach ({dOut:0.00} m from the tree's middle, reach {axe.treeReach:0.00}): no prompt ('{lab}') and 3 s of the cut held take nothing off the tree (blows on it {tree.Swings}, counted {axe.SwingsFell - f0}){quietS}");
                    // the Checker's bug (check 6dd5f3665): the same stand, the crosshair still on the tree out of reach, and now something the
                    // axe can hurt in its arc (1.0 m ahead, 0.45 m to his left, off the crosshair's line): he must swing at it
                    var fwd = Flat(tree.At - pl.position).normalized; var lft = Vector3.Cross(fwd, Vector3.up); var bp = pl.position + fwd * 1.0f + lft * 0.45f; bp.y = g.SurfaceHeight(bp.x, bp.z);
                    var gb = GE.Survival.Loop.GunPlay.GunDummy.Make(null, bp, null, null); gb.PathM = 0f; gb.SpeedMs = 0f; gb.maxHp = 9999f; var bgo = gb.gameObject; int hit0 = GE.Survival.Loop.GunPlay.GunDummy.HitsTaken; /* the gun bench's own dummy, standing still */
                    yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.4f, 0.6f, 240); yield return Seconds(0.6f);
                    // (a) as the crash world is: the gun rig is held on the rifle there (LoopGun.RifleOnly), so the pack's axe hurts nothing and the far tree keeps the press back
                    bool onTree = axe.WoodTooFar(); int sw1 = dgo ? dgo.Swings : 0, es0 = wp.Gun.EnemySwings, held1 = dgo ? dgo.AxeTooFarHolds : 0; GateInput.Mouse(true); for (float t1 = Time.time; Time.time - t1 < 2.5f;) yield return null; GateInput.Mouse(false); yield return Seconds(1.5f);
                    Debug.Log($"LOOPC   a body the axe could hurt, {Flat(bgo.transform.position - pl.position).magnitude:0.00} m from him, off the crosshair; the crosshair on the tree out of reach (the far-wood rule read {onTree}). As the crash world is (the gun rig held on the rifle: {GE.Survival.Loop.GunPlay.LoopGun.RifleOnly}, its frame {wp.Gun.FrameNow}): {(dgo ? dgo.Swings - sw1 : -1)} swings started, the body hit {GE.Survival.Loop.GunPlay.GunDummy.HitsTaken - hit0} times, the press held back in {(dgo ? dgo.AxeTooFarHolds - held1 : -1)} frames. The gun rig is switched {(wp.Gun.enabled ? "on" : "off")} while the axe is in his hand, and the dig rig has the other-target hook: {(dgo && dgo.AxeOtherTarget != null)}. So in the crash world the axe hurts no enemy at all (older than this job), and the case \"an enemy in the arc, the crosshair on a far tree\" can only come up where the gun rig's own axe frame is live (the gun bench). Not a check.");
                    Object.Destroy(bgo); yield return Seconds(0.5f);
                }
                yield return GateInput.WalkTo(cam, pl, stand, 0.1f, 60f); yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.4f, 0.6f, 240); yield return Seconds(1.2f);
                Debug.Log($"LOOPC   before the sideways cut: he stands {Flat(pl.position - tree.At).magnitude:0.00} m from the tree (at {tree.At}, he at {pl.position}), the view is {Vector3.Angle(cam.Cam.transform.forward, tree.At + Vector3.up * 1.4f - cam.Cam.transform.position):0} deg off it, the tree's object {(tree.Go ? tree.Go.position.ToString() : "gone")}, axe in hand {K.AxeInHand}, label '{axe.Label}', the tree {tree.ButtCm:0} cm thick at the butt");
                var blows = new List<Blow>(); var seam = new float[3]; var tr = tree; int need = tree.Need, sf0 = axe.SwingsFell; float d0 = Flat(pl.position - tree.At).magnitude, drawnR = WoodAxe.TrunkR(tree);
                yield return AxeChop("sideways", wp, sw, () => tr.Falling, 40, 3.5f, blows, seam, m => Debug.Log("LOOPC   " + m), tree.At, drawnR);
                float d1 = Flat(pl.position - tree.At).magnitude; Debug.Log($"LOOPC   sideways, too near: the tree is drawn {drawnR * 200f:0} cm thick; he stood {d0:0.00} m from its middle ({d0 - drawnR:0.00} m from the drawn bark), the clip's stand is {sw.sideStandM:0.00} m from the bark, the slide may be at most {sw.standBackMaxM:0.00} m; after the cut he stands {d1:0.00} m from its middle ({d1 - drawnR:0.00} m from the bark): he went back {d1 - d0:0.00} m; the last swing asked {sw.BackAsked:0.00} m and went {sw.BackDone:0.00} m");
                Check(tree.Falling && axe.SwingsFell - sf0 == need, $"1: the tree fell at its own number of blows ({axe.SwingsFell - sf0} of {need}): the damage is untouched");
                AxeBlows("1: sideways into a standing tree", blows, true, sw.sideClip.z, swingS, seam);
            }

            // ---- the overhead cut: a trunk laid on the ground ahead of him ----
            yield return Seconds(1.5f);
            {
                var fwd = Flat(mix.transform.right).normalized; var mid = pl.position + fwd * 4f; mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.1f; var lax = Vector3.Cross(Vector3.up, fwd);
                var log = wood.W.MakeOf("trunk", 20f, 3f, 0.3f, mid - lax * 1.5f, mid + lax * 1.5f); wood.W.Pieces.Add(log); wood.PlaceAt(log, mid, lax); yield return Frames(10);
                float atM = float.TryParse(System.Environment.GetEnvironmentVariable("AXE_AT_M"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float am) ? am : 0.9f; var stand = log.Mid - fwd * atM; stand.y = g.SurfaceHeight(stand.x, stand.z);
                { // the same from just outside the lying wood's reach
                    var so = log.Mid - fwd * 1.45f; so.y = g.SurfaceHeight(so.x, so.z); yield return GateInput.WalkTo(cam, pl, so, 0.12f, 40f); yield return GateInput.LookAt(cam, log.Mid + Vector3.up * log.R, 0.5f, 240); yield return Seconds(1.2f);
                    float mOut = PieceM(pl.position, log); string lab = axe.Label; int c0 = axe.SwingsCut, a0 = axe.SwingsAll, r1 = axe.RoundsOff; bool swung = false; var dgo = Object.FindFirstObjectByType<GE.Survival.Dig2.Dig2Rig>(); int sw0 = dgo ? dgo.Swings : 0, held0 = dgo ? dgo.AxeTooFarHolds : 0, ref0 = LoopSound.Count(LoopSound.Refused); string say0 = wood.SayNow, saidNew = ""; GateInput.Mouse(true); for (float t1 = Time.time; Time.time - t1 < 3f;) { yield return null; swung |= sw.SwingT >= 0f; var sn = wood.SayNow; if (sn != "" && sn != say0 && !saidNew.Contains(sn)) saidNew += "[" + sn + "]"; } GateInput.Mouse(false); yield return Seconds(1.5f); int swN = dgo ? dgo.Swings - sw0 : -1, refN = LoopSound.Count(LoopSound.Refused) - ref0, heldN = dgo ? dgo.AxeTooFarHolds - held0 : 0; bool quiet = !swung && swN == 0 && refN == 0 && saidNew == "" && heldN > 0; string quietS = $"; and the game stays quiet: no swing ({swN} started, seen on him {swung}), no new line on the screen ({(saidNew == "" ? "none" : saidNew)}), no refusal sound ({refN}); the dig rig held the press back in {heldN} frames";
                    Check(mOut > axe.pieceReach && lab == "" && axe.SwingsAll == a0 && axe.RoundsOff == r1 && quiet, $"2: from just outside the reach (his chest {mOut:0.00} m from the bark, reach {axe.pieceReach:0.00}): no prompt ('{lab}') and 3 s of the cut held do nothing to the log (blows counted {axe.SwingsAll - a0}, cutting {axe.SwingsCut - c0}){quietS}");
                }
                yield return GateInput.WalkTo(cam, pl, stand, 0.25f, 40f); yield return GateInput.LookAt(cam, log.Mid + Vector3.up * log.R, 0.5f, 240); yield return Seconds(1.2f); Debug.Log($"LOOPC   before the overhead cut: he stands {Flat(pl.position - log.Mid).magnitude:0.00} m from the log's middle; by the game's own measure (his chest to the wood's surface) {PieceM(pl.position, log):0.00} m, the log {log.R * 200f:0} cm thick, label '{axe.Label}'");
                var blows = new List<Blow>(); var seam = new float[3]; int r0 = axe.RoundsOff, sc0 = axe.SwingsCut;
                yield return AxeChop("overhead", wp, sw, () => axe.RoundsOff > r0, 12, 2f, blows, seam, m => Debug.Log("LOOPC   " + m));
                Debug.Log($"LOOPC   overhead: {axe.SwingsCut - sc0} cutting blows counted by the axe's rules, rounds cut off {axe.RoundsOff - r0}");
                AxeBlows("2: overhead into lying wood", blows, false, sw.overClip.z, swingS, seam);
            }
            GateInput.End(); SleeperStart.Set(false); Done();
        }
    }
}
