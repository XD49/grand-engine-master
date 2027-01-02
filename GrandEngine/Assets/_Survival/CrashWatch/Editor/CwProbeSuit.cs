using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SUIT-IN-1 (Coder 5): the suit, the head cover and the goggles on his body, checked and photographed in the crash world.
    // -cw31 -cw38 -cwSuit -cwSeed 1 -cwSuitOut <folder>, with body.suit,1 or 0 in the -mySwitches file.
    // FORCED and said in the lines: noon, calm, no machines, the flat place, the rifle given, the turned head, the second body.
    public static partial class CwProbe
    {
        static bool CwSuit => Arg("-cwSuit");

        static IEnumerator SuitRun()
        {
            bool on = BodyLookSettings.Live.on; Say($"=== SUIT, seed {T.Seed}, body.suit {(on ? "ON" : "OFF")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            string dir = ArgAfter("-cwSuitOut"); Directory.CreateDirectory(dir); string Pic(string n) => Path.Combine(dir, $"{(on ? "on" : "off")}_{n}.png");
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin(); yield return SnowGo(2f);
            var who = Players.Local; var mix = who ? who.GetComponentInChildren<MixBody>() : null; var pat = CrashWatchPatrol.I; var fc = T.Camera; var r = CrashWatchRig.I; var room = new TightRoom { Name = "the walking place", File = "suit", Nx = 9, Nz = 14 };
            bool ok = mix && mix.Anim && pat && TightFind(room, r.WakeAt, r.HullFireAt, new List<Vector3>()); Check22(ok, "his body and a flat free place"); if (!ok) { In5.End(); yield break; }
            var grey = mix.transform.Find("Mannequin_v03") ? mix.transform.Find("Mannequin_v03").GetComponent<SkinnedMeshRenderer>() : mix.GetComponentInChildren<SkinnedMeshRenderer>(); var look = mix.GetComponent<BodyLook>();
            Say("  FORCED: noon, calm, no machines, set down on a flat place, 30 frames a second");
            Transform B(HumanBodyBones b) => mix.Anim.GetBoneTransform(b);

            // turn 180: his face to the sun, for the pictures from the front
            IEnumerator Set(float x, float z, float turn = 0f) { T.Player.Teleport(room.At(x, z) + Vector3.up * 0.3f, room.Yaw + turn); fc.Yaw = room.Yaw + turn; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(2f); }
            // the game's lens, moved round him: deg 0 = from behind, 180 = his face
            void Round(string name, float deg, float dist, float up, float lookUp)
            {
                var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var at = mix.transform.position + Vector3.up * lookUp; var d = Quaternion.Euler(0f, mix.transform.eulerAngles.y + deg, 0f) * Vector3.back;
                var p = at + d * dist + Vector3.up * (up - lookUp); cam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(at - p)); LookShot(1920, 1080, Pic(name)); cam.transform.SetPositionAndRotation(p0, r0);
            }
            float far = 0f;
            if (HeadLamp.I) { HeadLamp.I.Wear(); Say("  FORCED: gear.head_lamp is on, so he wears the head light: does its strap sit over the head cover and the goggles?"); }

            yield return Set(4f, 1f); far = Vector3.Distance(Cam().transform.position, mix.transform.position + Vector3.up * 1.4f); LookShot(1920, 1080, Pic("behind_stand")); Round("back_far", 20f, far, 1.9f, 1.15f); yield return Set(4f, 8f, 180f); Round("front34", 185f, far, 1.9f, 1.15f); Round("front34_close", 185f, 1.5f, 1.55f, 1.35f); Round("back_close", 20f, 1.5f, 1.7f, 1.35f); Round("feet_close", 130f, 1.3f, 0.6f, 0.15f);
            Say($"  the game's camera stands {far:0.0} m from him; the pictures 'front' are its own lens put before him");

            if (!on)
            {
                Check22(!look && grey && grey.enabled, $"off: the grey mannequin is drawn and there is no BodyLook"); int n = mix.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length, made = mix.Settings.body.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length; Check22(n == made, $"off: {n} skinned meshes on him, as many as his body is made with ({made})");
                In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); yield return SnowGo(1.3f); LookShot(1920, 1080, Pic("behind_run")); In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); In5.End(); Time.captureFramerate = 0; yield break;
            }

            Check22(look, "on: his body has the look"); if (!look) { In5.End(); yield break; }
            Check22(look.GreyDrawn == 0, $"no mesh of the grey mannequin is drawn ({look.GreyDrawn})");
            const string body = "BODY.UNDERSUIT_01 HANDS.UNDER_01 FEET.BARE_01 "; Check22(look.Drawn() == body + PlayerLook.Knit + " " + PlayerLook.Band, $"drawn: {look.Drawn()}");
            Check22(look.PlayerId == who.Id, $"the look is player {look.PlayerId}'s");
            // each piece moves with the grey body: a vertex hung on one bone keeps its place to that bone
            {
                float low(SkinnedMeshRenderer s) { var m = new Mesh(); s.BakeMesh(m, true); float y = 99f; foreach (var v in m.vertices) y = Mathf.Min(y, s.transform.TransformPoint(v).y); UnityEngine.Object.Destroy(m); return y; }
                float gy = low(grey), fy = low(look.Hangs("FEET.BARE_01")); Say($"  standing, the lowest point of his bare feet is {(gy - fy) * 100f:0.0} cm under the grey body's soles");
                foreach (var id in new[] { "BODY.UNDERSUIT_01", "HANDS.UNDER_01", "FEET.BARE_01", PlayerLook.Knit, PlayerLook.Band })
                {
                    var s = look.Hangs(id); var m = new Mesh(); s.BakeMesh(m, true); m.RecalculateBounds(); var c = s.transform.TransformPoint(m.bounds.center); UnityEngine.Object.Destroy(m); bool bones = true; foreach (var t in s.bones) bones &= t && t.IsChildOf(mix.transform);
                    Check22(bones && Vector3.Distance(c, mix.transform.position + Vector3.up * 0.9f) < 1.2f && m.bounds.size.magnitude < 3f, $"{id} hangs on his own bones, {m.bounds.size:F2} m big, in place");
                }
            }
            int painted = look.Painted; for (int i = 0; i < 60; i++) yield return null; Check22(painted == 2 && look.Painted == painted, $"his colours were laid {painted} times (the suit and the head cover) and not again in 60 frames");

            // ---- running, from behind: four moments of it ----
            yield return Set(4f, 0.5f); In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); yield return SnowGo(1.2f);
            for (int i = 0; i < 4; i++) { LookShot(1920, 1080, Pic($"behind_run{i}")); if (i == 1) Round("side_run", 70f, 2.4f, 1.3f, 1f); yield return SnowGo(0.13f); }
            In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); yield return SnowGo(0.5f);

            // ---- the head turned: FORCED on the bones for the picture ----
            yield return Set(4f, 2f);
            yield return Set(4f, 8f, 180f);
            foreach (var (name, yaw, nod) in new[] { ("turn", 55f, 0f), ("turn_nod", 55f, 20f), ("down", 0f, 35f) })
            {
                var n = B(HumanBodyBones.Neck); var h = B(HumanBodyBones.Head); var n0 = n.rotation; var h0 = h.rotation; var q = Quaternion.AngleAxis(yaw * 0.5f, Vector3.up) * Quaternion.AngleAxis(nod * 0.5f, mix.transform.right);
                n.rotation = q * n0; h.rotation = q * q * h0; Round("head_" + name, 185f, 1.3f, 1.65f, 1.5f); Round("head_" + name + "_back", 20f, 1.3f, 1.8f, 1.5f); if (name == "turn") Round("head_turn_far", 185f, far, 1.9f, 1.15f); yield return SnowGo(0.2f);
            }

            // ---- two different colours on one man, and two men ----
            var me = look.Look; me.SuitTint = new Vector3(0.22f, 0.27f, 0.33f); me.CapTint = new Vector3(0.86f, 0.30f, 0.05f); yield return null; yield return null;
            Check22(look.Painted == painted + 1 || look.Painted == painted + 2, $"a new colour is laid once ({look.Painted - painted})"); yield return Set(4f, 2f); LookShot(1920, 1080, Pic("two_tints_behind")); yield return Set(4f, 8f, 180f); Round("two_tints_front", 185f, far, 1.9f, 1.15f); Round("two_tints_close", 185f, 1.5f, 1.55f, 1.35f);
            me.SuitTint = null; me.CapTint = null; yield return null; yield return null;
            {
                var go = UnityEngine.Object.Instantiate(mix.Settings.body); go.name = "SUIT probe: a second body"; go.transform.SetPositionAndRotation(mix.transform.position + mix.transform.right * 1.1f, mix.transform.rotation); var an = go.GetComponent<Animator>(); if (an) an.enabled = false;
                var his = Players.PartsOf(1).Of<PlayerLook>(); his.SuitTint = new Vector3(0.12f, 0.30f, 0.66f); his.CapTint = new Vector3(0.82f, 0.10f, 0.07f); var two = BodyLook.Begin(1, go);
                var from = new Dictionary<string, Transform>(); foreach (var t in mix.GetComponentsInChildren<Transform>()) from[t.name] = t; foreach (var t in go.GetComponentsInChildren<Transform>()) if (t != go.transform && from.TryGetValue(t.name, out var f) && f != mix.transform) { t.localPosition = f.localPosition; t.localRotation = f.localRotation; }
                yield return null; Color32 At(BodyLook l) { var tex = (Texture2D)l.Hangs("BODY.UNDERSUIT_01").sharedMaterial.GetTexture("_BaseMap"); return tex.GetPixels32(5)[10]; }
                Check22(two && look.Look.SuitTint == null && !At(two).Equals(At(look)), $"two players, two suits: player 0 {(two ? At(look) : default)}, player 1 {(two ? At(two) : default)}; the first one's colour did not change"); LookShot(1920, 1080, Pic("two_players")); Round("two_players_front", 190f, far, 1.9f, 1.15f);
                UnityEngine.Object.Destroy(go); his.SuitTint = null; his.CapTint = null;
            }

            // ---- bare head, and no goggles ----
            me.Eyes = ""; yield return null; yield return null; Check22(look.Drawn() == body + PlayerLook.Knit, $"no goggles: {look.Drawn()}"); Round("no_goggles", 185f, 1.5f, 1.55f, 1.35f);
            me.Eyes = PlayerLook.Band; me.Head = ""; yield return null; yield return null; Check22(look.Drawn() == body + "HEAD.BARE", $"the head cover off: {look.Drawn()}"); Round("bare_head", 185f, 1.5f, 1.55f, 1.35f);
            me.Head = PlayerLook.Knit; yield return null; yield return null; Check22(look.Drawn() == body + PlayerLook.Knit + " " + PlayerLook.Band, "and on again");

            // ---- the rifle ----
            var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); if (inv) inv.Inv.Selected = -1; T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, 0f); yield return SnowGo(0.6f); Check22(pat.TakeRifle(), "FORCED: set down at the lying rifle, the game's own TakeRifle"); yield return SnowGo(2f);
            yield return Set(4f, 2f); Check22(!mix.RifleStowed, "the rifle is in his hands"); LookShot(1920, 1080, Pic("rifle_behind")); yield return Set(4f, 8f, 180f); Round("rifle_front34", 185f, far, 1.9f, 1.15f); Round("rifle_front_close", 185f, 1.6f, 1.5f, 1.25f); Round("rifle_side", 70f, 2f, 1.5f, 1.1f);
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return SnowGo(1.2f); LookShot(1920, 1080, Pic("rifle_aim")); Round("rifle_aim_front", 185f, 1.8f, 1.5f, 1.25f); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return SnowGo(0.5f);

            // ---- the camera's close-up fade (cam.tight's rule 9), FORCED to begin far off so that it is seen: his colour stays in it ----
            yield return Set(4f, 2f);
            {
                var s = look.Hangs("BODY.UNDERSUIT_01"); var own = s.sharedMaterial.GetTexture("_BaseMap"); bool tight = FollowCamera.TightOn; float from = fc.Clip.himFadeFromM, gone = fc.Clip.himGoneM; FollowCamera.TightOn = true; fc.Clip.himFadeFromM = far * 1.5f; fc.Clip.himGoneM = far * 0.5f;
                yield return SnowGo(1f); var m = s.sharedMaterial; Check22(m.name.Contains("dither") && m.GetTexture("_BaseMap") == own && Mathf.Abs(m.GetFloat("_Smoothness") - 0.276f) < 0.001f, $"FORCED fade, {fc.HimFaded * 100f:0} % gone: {m.name}, his own colour map, smoothness {m.GetFloat("_Smoothness"):0.000}"); Check22(look.GreyDrawn == 0, "no grey mesh comes back in it"); LookShot(1920, 1080, Pic("fade"));
                FollowCamera.TightOn = tight; fc.Clip.himFadeFromM = from; fc.Clip.himGoneM = gone; yield return SnowGo(1.5f); Check22(s.sharedMaterial.GetTexture("_BaseMap") == own && !s.sharedMaterial.name.Contains("dither"), "after it he has his own material again");
            }
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
