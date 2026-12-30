using System.Collections;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (director 12-25): the rifle lies in the hull, the magazines live in the pack. -cw38 goes with -cw31, on the director's own start line.
    // FORCED and said so: he is set down by teleport at the rifle and at the boxes; the trigger and the reload are the gun's gate switches (the mouse is not locked in a batch run);
    // the pack is emptied and filled by calls. F is a real key through the input system.
    public static partial class CwProbe
    {
        static bool Cw38 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw38") >= 0;
        // the words the one HUD draws now (its active text parts), read without a reference to the HUD's assembly
        static string HudWords38()
        {
            var parts = new System.Collections.Generic.List<string>();
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (mb.GetType().Name != "GameHud") continue;
                foreach (var c in mb.GetComponentsInChildren<Component>(false)) { if (c == null || c.GetType().Name != "Text" || !(c is Behaviour b) || !b.isActiveAndEnabled) continue; var tp = c.GetType().GetProperty("text"); var t = tp != null ? tp.GetValue(c) as string : null; if (!string.IsNullOrEmpty(t)) parts.Add(t); }
            }
            return string.Join(" | ", parts);
        }
        static IEnumerator Rifle38()
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var S = r.S; var pl = T.Player; In5.Begin(); pre = $"rifle_seed{seed}_";
            var w38At = pl.transform.position; var w38Placed = w38At; float w38Side = 0f, w38Up = 0f, w38SideAt = -1f, w38UpAt = -1f; float w38T = Time.realtimeSinceStartup; int w38Lifts = CrashWatchRestart.Lifts.Count; In5.Hold(Key.W, true); // the Lead 12-25 late: W held from the gate's first frame, through the first-start black
            IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { In5.Tick(); yield return null; } }
            IEnumerator HoldF(float s) { In5.Hold(Key.F, true); yield return Wait(s); In5.Hold(Key.F, false); yield return Wait(0.2f); }
            { float t = Time.time; while ((pat == null || !pat.Armed) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; In5.Tick(); yield return null; } }
            if (pl) w38Placed = pl.transform.position; Say($"=== cw38, seed {T.Seed}: the rifle outside at the hull's mouth, the magazines in the pack (top-up {S.spareMagsMax}, {S.magStack} in one place of the pack, {S.startSpareMags} spare with the rifle) ===");
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 400) { In5.Tick(); yield return null; Track38(); } }
            void Track38() { if (!pl) return; var dv = pl.transform.position - w38At; float s = Flat(dv).magnitude, u = Mathf.Abs(dv.y); if (s > w38Side + 0.005f) { w38Side = s; w38SideAt = Time.realtimeSinceStartup - w38T; } if (u > w38Up + 0.005f) { w38Up = u; w38UpAt = Time.realtimeSinceStartup - w38T; } }
            Track38(); Say($"  0: in the black, from the gate's first frame: sideways {w38Side:0.000} m at the most (last grew {w38SideAt:0.0} s in), up or down {w38Up:0.000} m (last grew {w38UpAt:0.0} s in); from ({w38At.x:0.00}, {w38At.y:0.00}, {w38At.z:0.00}) by ({w38Placed.x:0.00}, {w38Placed.y:0.00}, {w38Placed.z:0.00}) to ({pl.transform.position.x:0.00}, {pl.transform.position.y:0.00}, {pl.transform.position.z:0.00})");
            { float moved = Flat(pl.transform.position - w38At).magnitude, heldS = Time.realtimeSinceStartup - w38T; In5.Hold(Key.W, false); In5.Tick(); yield return null; /* he slides up to 12 cm on the tilted hull floor as he is set down, all in the first 2 s; a key that walks him would go on */ Check22(w38Lifts == 0 && moved < 0.3f && w38SideAt < 2.5f && heldS > 3.5f && CrashWatchRestart.FirstHeldOk, $"0: W held through the first-start black does not move him (W down {heldS:0.0} s before the lift, the black was up when the gate began: {w38Lifts == 0}; he moved {moved:0.00} m over the ground; the black stayed {CrashWatchRestart.FirstHeldS:0.0} s, ready {CrashWatchRestart.FirstHeldOk}; {CrashWatchRestart.FirstInputHeld} input script held off)"); } /* the gate waits for the black to lift: the first-picture facts are written then */ 
            if (pat == null || !pat.Armed || !pat.Gun) { Check22(false, "the patrol and the gun are up"); yield break; }
            var gun = pat.Gun; var inv = Object.FindAnyObjectByType<LoopInventory>(); var I = inv.Inv; int Places() { int n = 0; foreach (var s in I.Slots) if (s.Id == CrashWatchPatrol.MagId && s.Count > 0) n++; return n; }
            // 1: the start
            first38 = pat.RifleAt;
            Check22(!pat.HasRifle && pat.RifleLies && !gun.enabled && pat.PackMags == 0 && gun.RifleMags == 0, $"1: at the start his hands are empty: has the rifle {pat.HasRifle}, it lies {pat.RifleLies}, the gun's script on {gun.enabled}, {pat.PackMags} magazines in the pack, the gun's own counter {gun.RifleMags}");
            { var L = CrashWatchRestart.Lifts; bool has = L.Count > 0 && L[0].When == "the first start"; Check22(has && L[0].Ready && L[0].HandsEmpty && !L[0].Forced, $"1: the first picture of the Play, on the real path (nothing forced): {(has ? L[0].Text : "no first picture was recorded")}"); }
            Check22(pat.RifleLiesFree, $"1: the whole rifle lies free: no seat, wall or rack within its length (free: {pat.RifleLiesFree})");
            { // the Lead 12-25: the beam must be seen from the wake spot at 20:00. His own camera where he wakes, turned to the rifle; nothing else touched
              var to0 = Flat(pat.RifleAt - pl.transform.position); float yw0 = Mathf.Atan2(to0.x, to0.z) * Mathf.Rad2Deg; T.Camera.Yaw = yw0; yield return Wait(1.5f); var cm = Cam().transform.position; var mid = pat.RifleAt + Vector3.up * (pat.DropBeamTopM * 0.5f); var top = pat.RifleAt + Vector3.up * (pat.DropBeamTopM - 1f);
              bool hM = Hid38(cm, mid, out var byM), hT = Hid38(cm, top, out var byT); // since NIGHT-FIX-1 he wakes inside the hull, a few steps from the rifle: a point 23 m up is behind the roof. Asked now: any part of the rifle or its beam, foot to top
              string open38 = "", shut38 = ""; int nOpen = 0; for (float h = 0.1f; h < pat.DropBeamTopM; h += h < 3f ? 0.25f : 1f) { if (Hid38(cm, pat.RifleAt + Vector3.up * h, out var byH)) { if (!shut38.Contains(byH)) shut38 += " " + byH; } else { nOpen++; open38 += $" {h:0.0}"; } }
              Check22(nOpen > 0, $"1: some part of the rifle or its beam is in a clear line from his camera where he wakes (heights over the rifle in sight, m:{(nOpen == 0 ? " none" : open38)}; the beam {pat.DropBeamTopM:0.0} m high; in the way:{shut38})");
              { var from = pl.transform.position; string walk = ""; for (float m = 0f; m <= 8f; m += 1f) { var e = from + Flat(r.WakeView).normalized * m; e.y = r.StandY(e.x, e.z) + 1.7f; int n = 0; for (float h = 0.1f; h < pat.DropBeamTopM; h += h < 3f ? 0.25f : 1f) if (!Hid38(e, pat.RifleAt + Vector3.up * h, out _)) n++; walk += $" {m:0}:{n}"; } Say($"  from his eyes (1.7 m) on the straight line he faces as he wakes, m walked:points of the beam in sight:{walk} (walls on that line are not asked about); he faces {Vector3.Angle(Flat(r.WakeView), to0):0} deg off the rifle"); } Say($"  the beam from the wake spot: him {to0.magnitude:0.0} m from the rifle, his camera {(mid - cm).magnitude:0.0} m from the beam's middle; the middle is {(hM ? "HIDDEN by " + byM : "in clear sight")}, the upper part {(hT ? "HIDDEN by " + byT : "in clear sight")} (a straight line from his camera; fog is not counted)");
              yield return new WaitForEndOfFrame(); ShotOwn("0a_the_beam_from_the_wake_spot", $"His own camera where he wakes, turned to the rifle {to0.magnitude:0.0} m off, {O.Clock.Face}; nothing else moved or set. The beam must be seen from here; the name need not read"); }
            { // the Lead's honest still: his own camera, the game's own light, 20:00; he stands at his hull place. He is set down there (the walk from the wake spot is 41 m on seed 1); nothing else is touched
              var hb = pat.RifleOnWayIn ? pat.RifleSeenFrom : r.HullBodyAt; Say($"  the rifle lies on his way in (outside at the hull's mouth: {pat.RifleOutside}): {pat.RifleOnWayIn}; the still is taken {Flat(pat.RifleAt - hb).magnitude:0.0} m before it on that way"); var to = Flat(pat.RifleAt - hb); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; pl.Teleport(hb + Vector3.up * 0.1f, yw); T.Camera.Yaw = yw; yield return Wait(2f);
              ShotOwn("0_his_own_camera_coming_in", $"His own camera as the game holds it, the game's own light, {O.Clock.Face}. He was set down by teleport on his way in from where he wakes, 3 m before the rifle (or at his hull place if the rifle is not on that way; the facts file says which) and turned to the rifle; the camera, the light and the rifle are untouched");
              // is the rifle in his camera's picture, with nothing between? All twelve turns of his camera, he standing still
              int seen = 0, shots = 0; string turns = "";
              for (int k = 1; k < 12; k++)
              {
                  T.Camera.Yaw = yw + k * 30f; yield return Wait(0.8f); var cam = Cam(); var aim = pat.RifleAt + Vector3.up * 0.06f; var vp = cam.WorldToViewportPoint(aim); bool inPic = vp.z > 0f && vp.x > 0.03f && vp.x < 0.97f && vp.y > 0.03f && vp.y < 0.97f;
                  bool hid = Hid38(cam.transform.position, aim, out var hit);
                  if (inPic && !hid) { seen++; turns += $" {k * 30}"; if (shots < 2) { shots++; ShotOwn($"0{(shots == 1 ? "b" : "c")}_his_own_camera_turned_{k * 30}", $"The same, his camera turned {k * 30} degrees; the rifle is in the picture at ({vp.x:0.00}, {vp.y:0.00}) of it, nothing between, {vp.z:0.0} m from the camera, {O.Clock.Face}"); } }
              }
              { T.Camera.Yaw = yw; yield return Wait(0.8f); var cam = Cam(); var aim = pat.RifleAt + Vector3.up * 0.06f; var vp = cam.WorldToViewportPoint(aim); bool inPic = vp.z > 0f && vp.x > 0.03f && vp.x < 0.97f && vp.y > 0.03f && vp.y < 0.97f; bool hid = Hid38(cam.transform.position, aim, out var hit); if (inPic && !hid) { seen++; turns = " 0" + turns; }
                Say($"  from there, his own camera turned through twelve directions: the rifle is in the picture with nothing between in {seen} of 12 (turns, degrees from facing it:{(turns == "" ? " none" : turns)}); facing it: in the picture {inPic}, hidden {hid}{(hid ? " by " + hit : "")}"); } }
            yield return Wait(0.3f); { string drawn = ""; foreach (var rd in pl.transform.root.GetComponentsInChildren<Renderer>(true)) { if (!rd.enabled || !rd.gameObject.activeInHierarchy || rd.forceRenderingOff) continue; string path = rd.name; for (var p = rd.transform.parent; p; p = p.parent) path = p.name + "/" + path; string low = path.ToLowerInvariant(); if (low.Contains("rifle") || low.Contains("gun") || low.Contains("barrel")) drawn += " [" + path + "]"; } Say("  drawn under his body with rifle, gun or barrel in the name:" + (drawn == "" ? " nothing" : drawn)); }
            Check22(!pat.BodyRifleShown && pat.BodyRifleDrawn() == 0 && pat.RifleLieLongM > 0.4f, $"1: no rifle is drawn on his back (the body's own rifle shown: {pat.BodyRifleShown}; rifle renderers really drawn on him, read from the renderers: {pat.BodyRifleDrawn()}); the one on the floor is {pat.RifleLieLongM:0.00} m long as it lies");
            float toPlace = Flat(pat.RifleAt - r.HullBodyAt).magnitude, toFire = Flat(pat.RifleAt - r.HullFireAt).magnitude, toWake = Flat(pat.RifleAt - r.SpawnAt).magnitude;
            Check22(pat.RifleLies && (pat.RifleOutside || CrashWatchPatrol.RifleInSight && pat.RifleSightNote.Contains("where he wakes")) && toPlace < 12f && toFire > 0.6f, $"1: with crash.rifle_in_sight on, where his wake picture shows it ({pat.RifleSightNote}); else the rifle lies OUTSIDE at the hull's mouth, on his way in from where he wakes (outside by the rule: {pat.RifleOutside}; {pat.RifleMouthM:0.0} m before the first step inside the hull): {toPlace:0.0} m from his hull place, {toFire:0.0} m from the hull fire, {toWake:0} m from where he wakes; at ({pat.RifleAt.x:0.0}, {pat.RifleAt.y:0.0}, {pat.RifleAt.z:0.0})");
            { int m0 = gun.InMag; LoopGun.GateHold = true; yield return Wait(0.6f); LoopGun.GateHold = false; yield return Wait(0.2f); Check22(gun.InMag == m0, $"1: FORCED trigger held 0.6 s with empty hands: no shot ({m0} -> {gun.InMag} rounds)"); }
            // 2: the pick-up
            { var by = pat.RifleAt + Flat(r.HullBodyAt - pat.RifleAt).normalized * 0.8f; by.y = r.StandY(by.x, by.z); pl.Teleport(by + Vector3.up * 0.1f, pl.Yaw); yield return Wait(1.5f); }
            Check22(pat.RifleInReach(), $"2: FORCED: set down {Flat(pl.transform.position - pat.RifleAt).magnitude:0.0} m from it: in reach by distance (RifleInReach). The HUD's prompt is checked at the tap below");
            { var sd = Vector3.Cross(Vector3.up, Flat(pat.RifleAt - r.HullBodyAt).normalized); Shot("1b_the_rifle_from_the_side", pat.RifleAt + Vector3.up * 0.45f + sd * 1.0f, pat.RifleAt + Vector3.up * 0.05f, "FORCED: set down by teleport. The rifle on the hull floor, seen from the side"); yield return Wait(0.3f);
              var go = GameObject.Find("Rifle (lying in the hull)"); if (go) { string s = ""; foreach (var rd in go.GetComponentsInChildren<Renderer>(true)) s += $" [{rd.name} {rd.GetType().Name} on {rd.enabled && rd.gameObject.activeInHierarchy} size {rd.bounds.size.x:0.00} {rd.bounds.size.y:0.00} {rd.bounds.size.z:0.00} at y {rd.bounds.center.y:0.00} mat {(rd.sharedMaterial ? rd.sharedMaterial.name + " / " + rd.sharedMaterial.shader.name : "none")}]"; Say("  the lying rifle's parts:" + s + $"; the floor there y {pat.RifleAt.y:0.00}"); } }
            Shot("1_the_rifle_where_it_lies", pat.RifleAt + Vector3.up * 1.25f - Flat(pat.RifleAt - r.HullBodyAt).normalized * 0.35f, pat.RifleAt, "FORCED: set down by teleport, the gate's own camera from above. The rifle lying at the hull's mouth, before he takes it"); yield return Wait(0.3f);
            // the Lead 12-26 (the office: no F prompt at the rifle though F took it; Coder 6's 82b3feb19): the prompt is drawn at the moment F takes, and gone after
            { yield return Wait(0.3f); string w0 = HudWords38(); bool reach0 = pat.RifleInReach(); bool had0 = w0.Contains("take the rifle") && (" | " + w0 + " | ").Contains(" | F | ");
              yield return Tap5(Key.F); bool took = pat.HasRifle; yield return Wait(0.5f); string w1 = HudWords38();
              Check22(reach0 && had0 && took && !w1.Contains("take the rifle"), $"2: the HUD's prompt: in the frame before the tap, in reach {reach0}, the HUD's words were \"{w0}\" ('F' and 'take the rifle' drawn: {had0}); the tap took it ({took}); 0.5 s after, the words are \"{w1}\" (the prompt gone: {!w1.Contains("take the rifle")}). Read from the HUD's own text parts, not from a picture"); }
            Check22(pat.HasRifle && !pat.RifleLies && gun.enabled && gun.FrameNow == GunFrame.Rifle && pat.PackMags == S.startSpareMags && gun.RifleMags == pat.PackMags && Places() == (S.startSpareMags > 0 ? 1 : 0), $"2: one tap of F: he has the rifle {pat.HasRifle}, it is in his hands {gun.enabled}, {gun.InMag} rounds in it, {pat.PackMags} magazine(s) in the pack in {Places()} place(s), the gun's counter reads {gun.RifleMags}");
            Check22(pat.BodyRifleShown && pat.BodyRifleDrawn() > 0, $"2: the body's own rifle is drawn again (shown: {pat.BodyRifleShown}, {pat.BodyRifleDrawn()} renderers drawn)");
            // 3: the sleeper's box: up to the top-up and no further; F held: more
            if (pat.Boxes.Count == 0) { Check22(false, "3: a sleeper's box stands"); yield break; }
            var box = pat.Boxes[0]; var bb = box.Root.position + box.By.transform.right * 0.8f; bb.y = r.GroundY(bb.x, bb.z); pl.Teleport(bb + Vector3.up * 0.3f, pl.Yaw); yield return Wait(5f);
            Check22(pat.PackMags == S.spareMagsMax && box.Rifle == CrashWatchPatrol.BoxFullMags - (S.spareMagsMax - S.startSpareMags) && Places() == 1, $"3: FORCED: set down at a sleeper's box: the pack rose to {pat.PackMags} (top-up {S.spareMagsMax}) and stopped, in {Places()} place; the box has {box.Rifle} left");
            { int p0 = pat.PackMags, b0 = box.Rifle; yield return HoldF(2.6f); Check22(pat.PackMags > p0 && pat.PackMags - p0 == b0 - box.Rifle && Places() == 2, $"3: F held 2.6 s at the box: {pat.PackMags - p0} more ({p0} -> {pat.PackMags} in the pack, in {Places()} places); the box has {box.Rifle} left"); }
            // 4: a reload takes one from the pack
            { LoopGun.GateHold = true; yield return Wait(0.5f); LoopGun.GateHold = false; yield return Wait(0.3f); int m0 = gun.InMag, p0 = pat.PackMags; LoopGun.GateReload = true; yield return Wait(gun.rifleReloadS + 1.5f);
              Check22(m0 < gun.rifleMag && gun.InMag == gun.rifleMag && pat.PackMags == p0 - 1 && gun.RifleMags == pat.PackMags, $"4: FORCED trigger then reload: {m0} -> {gun.InMag} rounds; the pack {p0} -> {pat.PackMags} magazines; the gun's counter reads {gun.RifleMags}"); }
            // 5: no magazine in the pack: no reload
            { int boxHad = box.Rifle; box.Rifle = 0; /* FORCED (12-26, seed 3): the F hold of step 3 took 4 of 5 in one run, and the box's own top-up then handed him its last magazine here, as the game's rule says; the box is emptied for this step and put back after */ while (I.Remove(CrashWatchPatrol.MagId)) { } yield return Wait(0.3f); LoopGun.GateHold = true; yield return Wait(0.5f); LoopGun.GateHold = false; yield return Wait(0.3f); int m0 = gun.InMag; LoopGun.GateReload = true; yield return Wait(gun.rifleReloadS + 1.5f);
              Check22(pat.PackMags == 0 && gun.RifleMags == 0 && gun.InMag == m0 && m0 < gun.rifleMag, $"5: FORCED: every magazine taken out of the pack, some rounds fired, reload asked: no reload ({m0} -> {gun.InMag} rounds, {pat.PackMags} in the pack; FORCED: the box beside him held {boxHad} and is empty for this step)"); box.Rifle = boxHad; }
            // 6: an ammo case: a tap tops up to the top-up number
            CrashWatchPatrol.Case cs = null; foreach (var c in pat.Cases) { int n = 0; foreach (var x in c.Left) if (x.word == "magazine" || x.word == "magazines") n += x.n; if (n > 0 && (cs == null || n > cs.Mags)) { cs = c; cs.Mags = n; } }
            if (cs == null) Say("  6: no ammo case with magazines on this seed: the case part is not run");
            else
            {
                int had = cs.Mags; var cb2 = cs.At; cb2.y = r.GroundY(cb2.x, cb2.z); pl.Teleport(cb2 + Vector3.forward * 0.9f + Vector3.up * 0.3f, pl.Yaw); yield return Wait(1.5f);
                int p0 = pat.PackMags; yield return Tap5(Key.F); yield return Wait(0.4f); int took = pat.PackMags - p0;
                Check22(took == Mathf.Min(had, S.spareMagsMax) && pat.PackMags <= S.spareMagsMax, $"6: FORCED: set down at an ammo case holding {had} magazines: one tap of F: {took} magazines into the pack ({pat.PackMags} in the pack; the top-up is {S.spareMagsMax})");
            }
            // 7: a full pack
            { int k = 0; while (k < 200 && I.Add("gate filler " + k, "gate filler " + k) >= 0) k++; int p0 = pat.PackMags, n0 = pat.MagsNoRoom, room = Places() * S.magStack - p0;
              var b2 = pat.Boxes.Count > 1 ? pat.Boxes[1] : null;
              if (b2 == null) Say("  7: no second box: the full pack part is not run");
              else { var q = b2.Root.position + b2.By.transform.right * 0.8f; q.y = r.GroundY(q.x, q.z); pl.Teleport(q + Vector3.up * 0.3f, pl.Yaw); yield return Wait(1.5f); yield return HoldF(4f);
                Check22(pat.PackMags - p0 <= Mathf.Max(0, room) && pat.MagsNoRoom > n0, $"7: FORCED: every free place of the pack filled ({k} filler things), then F held 4 s at a full box: {pat.PackMags - p0} magazines went in (room in the open stack: {Mathf.Max(0, room)}), 'no room in the pack' said {pat.MagsNoRoom - n0} time(s); the box keeps {b2.Rifle}"); } }
            // 8: a restart: the rifle lies at the hull's mouth again, his hands and his pack are empty
            { var cb = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); var at0 = first38; int n0 = CrashWatchRestart.Count, l0 = CrashWatchRestart.Lifts.Count; while (I.Remove("gate filler 0")) { } cb.Kill("FORCED: killed by the gate");
              double k0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Count == n0 && UnityEditor.EditorApplication.timeSinceStartup - k0 < 40.0) yield return null;
              { double t0 = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed) && UnityEditor.EditorApplication.timeSinceStartup - t0 < 60.0) yield return null; }
              { double t0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count <= l0 && UnityEditor.EditorApplication.timeSinceStartup - t0 < 60.0) yield return null; } /* the rifle's place is final as the black lifts (crash.rifle_in_sight) */
              var p2 = CrashWatchPatrol.I; yield return null; yield return null;
              Check22(CrashWatchRestart.Count == n0 + 1 && p2 != null && !p2.HasRifle && p2.RifleLies && !p2.Gun.enabled && p2.PackMags == 0 && p2.Gun.RifleMags == 0 && !p2.BodyRifleShown && (p2.RifleAt - at0).magnitude < (CrashWatchPatrol.RifleInSight ? 0.6f /* the rule looks through his camera, which settles a few cm apart */ : 0.02f), $"8: FORCED death, no key: after the restart the rifle lies at the hull's mouth again ({(p2 ? p2.RifleLies : false)}), {(p2 ? (p2.RifleAt - at0).magnitude : -1f):0.000} m from where it lay at the first start; his hands are empty (has the rifle: {(p2 ? p2.HasRifle : true)}), {(p2 ? p2.PackMags : -1)} magazines in the pack, none drawn on his back ({(p2 ? !p2.BodyRifleShown : false)})"); }
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 2 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 300) yield return null; } /* the gate waits for the black to lift: the first-picture facts are written then */ 
            { var L = CrashWatchRestart.Lifts; bool has = L.Count > 1; var f = has ? L[L.Count - 1] : default; Check22(has && f.Ready && f.HandsEmpty && !f.Forced, $"8: the first picture after that restart, on the real path (nothing forced): {(has ? f.Text : "no picture was recorded")}"); }
            // the Lead 12-25: Coder 2's snow plate fix was looked at by day only. One 20:00 still at each of the two places (a dark panel at (22.5, -154.9), a dark block at (20.0, -133.0)), his own camera, him 5 m off
            { var r9 = CrashWatchRig.I; var p9 = T.Player; if (r9 && p9) foreach (var (nm, x, z) in new[] { ("a_22_-155", 22.5f, -154.9f), ("b_20_-133", 20.0f, -133.0f) })
              { var at = new Vector3(x, r9.GroundY(x, z), z); var from = at + new Vector3(0f, 0f, -5f); from.y = r9.GroundY(from.x, from.z) + 0.2f; p9.Teleport(from, 0f); T.Camera.Yaw = 0f; { float t9 = Time.time; while (Time.time - t9 < 2.5f) yield return null; }
                yield return new WaitForEndOfFrame(); ShotOwn("9_plate_" + nm + "_2000", $"Coder 2's snow plate fix at night: his own camera at 20:00, him 5 m south of ({x:0.0}, {z:0.0}), looking at it. For the eye; no check"); } }
            // the Lead 12-26: Coder 2's build stills show a large flat black shape on the snow beside the hull's mouth at noon. What lies there: every flat, wide drawn thing within 14 m of the rifle's place, and one still by day
            { var r9 = CrashWatchRig.I; var p9 = T.Player; var pt = CrashWatchPatrol.I; if (r9 && p9 && pt) { var ra = first38; string flat = ""; int nf = 0;
                foreach (var rr in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) { if (!rr.enabled || !rr.gameObject.activeInHierarchy || rr is LineRenderer || rr is ParticleSystemRenderer) continue; var bx = rr.bounds; if (Flat(bx.center - ra).magnitude > 14f || rr.transform.IsChildOf(p9.transform)) continue; float area = bx.size.x * bx.size.z; if (area < 1.5f || bx.size.y > 0.6f) continue; var m = rr.sharedMaterial; var col = m && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m && m.HasProperty("_Color") ? m.color : Color.magenta; if (col.maxColorComponent > 0.25f) continue; nf++; if (flat.Length < 1500) flat += $" [{(rr.transform.parent ? rr.transform.parent.name + "/" : "")}{rr.name}: {bx.size.x:0.0} x {bx.size.z:0.0} m, {bx.size.y:0.00} m thick, at ({bx.center.x:0.0}, {bx.center.z:0.0}), {Flat(bx.center - ra).magnitude:0.0} m from the rifle's place, its middle {bx.center.y - r9.GroundY(bx.center.x, bx.center.z):+0.00;-0.00} m from the ground, colour ({col.r:0.00}, {col.g:0.00}, {col.b:0.00}), material {(m ? m.name : "none")}, collider {(rr.GetComponent<Collider>() ? "yes" : "no")}]"; }
                Say($"  flat dark things drawn within 14 m of the rifle's place (1.5 m2 or more, under 0.6 m thick, darker than 0.25): {nf}:{flat}");
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); var back = Flat(ra - r9.HullBodyAt).normalized; foreach (var (nm, side) in new[] { ("a", 0f), ("b", 70f), ("c", -70f) }) { var from = ra + Quaternion.Euler(0f, side, 0f) * back * 7f; from.y = r9.GroundY(from.x, from.z) + 0.2f; var to = Flat(ra - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; p9.Teleport(from, yw); T.Camera.Yaw = yw; { float t9 = Time.time; while (Time.time - t9 < 2.5f) yield return null; }
                  yield return new WaitForEndOfFrame(); ShotOwn("9_mouth_" + nm + "_day", $"The hull's mouth by day (13:00), his own camera 7 m from the rifle's place, turned to it. For the eye: the flat black shape of Coder 2's build stills"); } } }
            In5.End();
        }
        static Vector3 first38;
        // is something between the camera and the rifle? His keep-out shell is not a thing one sees (the rifle lies inside it); his own body is
        static bool Hid38(Vector3 from, Vector3 to, out string by) { by = ""; float len = (to - from).magnitude; float best = 1e9f; foreach (var h in Physics.RaycastAll(from, (to - from) / len, len - 0.08f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out") continue; if (h.distance < best) { best = h.distance; by = h.collider.name; } } return best < 1e8f; }
        // a still from the game's own camera where the game holds it: nothing moved, nothing drawn on it
        static void ShotOwn(string name, string note)
        {
            var cam = Cam(); const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(outDir + pre + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); System.IO.File.AppendAllText(outDir + "stills.txt", $"{pre}{name}.png: {note}\n"); Debug.Log($"CWPROBE still {pre}{name}: {note}");
        }
    }
}
