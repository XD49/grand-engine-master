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
        static IEnumerator Rifle38()
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var S = r.S; var pl = T.Player; In5.Begin(); pre = $"rifle_seed{seed}_";
            IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { In5.Tick(); yield return null; } }
            IEnumerator HoldF(float s) { In5.Hold(Key.F, true); yield return Wait(s); In5.Hold(Key.F, false); yield return Wait(0.2f); }
            { float t = Time.time; while ((pat == null || !pat.Armed) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; yield return null; } }
            Say($"=== cw38, seed {T.Seed}: the rifle in the hull, the magazines in the pack (top-up {S.spareMagsMax}, {S.magStack} in one place of the pack, {S.startSpareMags} spare with the rifle) ===");
            if (pat == null || !pat.Armed || !pat.Gun) { Check22(false, "the patrol and the gun are up"); yield break; }
            var gun = pat.Gun; var inv = Object.FindAnyObjectByType<LoopInventory>(); var I = inv.Inv; int Places() { int n = 0; foreach (var s in I.Slots) if (s.Id == CrashWatchPatrol.MagId && s.Count > 0) n++; return n; }
            // 1: the start
            Check22(!pat.HasRifle && pat.RifleLies && !gun.enabled && pat.PackMags == 0 && gun.RifleMags == 0, $"1: at the start his hands are empty: has the rifle {pat.HasRifle}, it lies {pat.RifleLies}, the gun's script on {gun.enabled}, {pat.PackMags} magazines in the pack, the gun's own counter {gun.RifleMags}");
            yield return Wait(0.3f); Check22(!pat.BodyRifleShown && pat.RifleLieLongM > 0.4f, $"1: no rifle is drawn on his back (the body's own rifle shown: {pat.BodyRifleShown}); the one on the floor is {pat.RifleLieLongM:0.00} m long as it lies");
            float toPlace = Flat(pat.RifleAt - r.HullBodyAt).magnitude, toFire = Flat(pat.RifleAt - r.HullFireAt).magnitude, toWake = Flat(pat.RifleAt - pl.transform.position).magnitude;
            Check22(pat.RifleLies && toPlace < 1.5f && toFire > 0.6f, $"1: the rifle lies in the hull: {toPlace:0.0} m from his hull place, {toFire:0.0} m from the hull fire, {toWake:0} m from where he wakes; at ({pat.RifleAt.x:0.0}, {pat.RifleAt.y:0.0}, {pat.RifleAt.z:0.0})");
            { int m0 = gun.InMag; LoopGun.GateHold = true; yield return Wait(0.6f); LoopGun.GateHold = false; yield return Wait(0.2f); Check22(gun.InMag == m0, $"1: FORCED trigger held 0.6 s with empty hands: no shot ({m0} -> {gun.InMag} rounds)"); }
            // 2: the pick-up
            { var by = pat.RifleAt + Flat(r.HullBodyAt - pat.RifleAt).normalized * 0.8f; by.y = r.StandY(by.x, by.z); pl.Teleport(by + Vector3.up * 0.1f, pl.Yaw); yield return Wait(1.5f); }
            Check22(pat.RifleInReach(), $"2: FORCED: set down {Flat(pl.transform.position - pat.RifleAt).magnitude:0.0} m from it: in reach (the line 'a rifle: F to take' shows)");
            { var sd = Vector3.Cross(Vector3.up, Flat(pat.RifleAt - r.HullBodyAt).normalized); Shot("1b_the_rifle_from_the_side", pat.RifleAt + Vector3.up * 0.45f + sd * 1.0f, pat.RifleAt + Vector3.up * 0.05f, "FORCED: set down by teleport. The rifle on the hull floor, seen from the side"); yield return Wait(0.3f);
              var go = GameObject.Find("Rifle (lying in the hull)"); if (go) { string s = ""; foreach (var rd in go.GetComponentsInChildren<Renderer>(true)) s += $" [{rd.name} {rd.GetType().Name} on {rd.enabled && rd.gameObject.activeInHierarchy} size {rd.bounds.size.x:0.00} {rd.bounds.size.y:0.00} {rd.bounds.size.z:0.00} at y {rd.bounds.center.y:0.00} mat {(rd.sharedMaterial ? rd.sharedMaterial.name + " / " + rd.sharedMaterial.shader.name : "none")}]"; Say("  the lying rifle's parts:" + s + $"; the floor there y {pat.RifleAt.y:0.00}"); } }
            Shot("1_the_rifle_in_the_hull", pat.RifleAt + Vector3.up * 1.25f - Flat(pat.RifleAt - r.HullBodyAt).normalized * 0.35f, pat.RifleAt, "FORCED: set down by teleport. The rifle lying in the hull, before he takes it"); yield return Wait(0.3f);
            yield return Tap5(Key.F); yield return Wait(0.5f);
            Check22(pat.HasRifle && !pat.RifleLies && gun.enabled && gun.FrameNow == GunFrame.Rifle && pat.PackMags == S.startSpareMags && gun.RifleMags == pat.PackMags && Places() == (S.startSpareMags > 0 ? 1 : 0), $"2: one tap of F: he has the rifle {pat.HasRifle}, it is in his hands {gun.enabled}, {gun.InMag} rounds in it, {pat.PackMags} magazine(s) in the pack in {Places()} place(s), the gun's counter reads {gun.RifleMags}");
            Check22(pat.BodyRifleShown, $"2: the body's own rifle is drawn again (shown: {pat.BodyRifleShown})");
            // 3: the sleeper's box: up to the top-up and no further; F held: more
            if (pat.Boxes.Count == 0) { Check22(false, "3: a sleeper's box stands"); yield break; }
            var box = pat.Boxes[0]; var bb = box.Root.position + box.By.transform.right * 0.8f; bb.y = r.GroundY(bb.x, bb.z); pl.Teleport(bb + Vector3.up * 0.3f, pl.Yaw); yield return Wait(5f);
            Check22(pat.PackMags == S.spareMagsMax && box.Rifle == CrashWatchPatrol.BoxFullMags - (S.spareMagsMax - S.startSpareMags) && Places() == 1, $"3: FORCED: set down at a sleeper's box: the pack rose to {pat.PackMags} (top-up {S.spareMagsMax}) and stopped, in {Places()} place; the box has {box.Rifle} left");
            { int p0 = pat.PackMags, b0 = box.Rifle; yield return HoldF(2.6f); Check22(pat.PackMags > p0 && pat.PackMags - p0 == b0 - box.Rifle && Places() == 2, $"3: F held 2.6 s at the box: {pat.PackMags - p0} more ({p0} -> {pat.PackMags} in the pack, in {Places()} places); the box has {box.Rifle} left"); }
            // 4: a reload takes one from the pack
            { LoopGun.GateHold = true; yield return Wait(0.5f); LoopGun.GateHold = false; yield return Wait(0.3f); int m0 = gun.InMag, p0 = pat.PackMags; LoopGun.GateReload = true; yield return Wait(gun.rifleReloadS + 1.5f);
              Check22(m0 < gun.rifleMag && gun.InMag == gun.rifleMag && pat.PackMags == p0 - 1 && gun.RifleMags == pat.PackMags, $"4: FORCED trigger then reload: {m0} -> {gun.InMag} rounds; the pack {p0} -> {pat.PackMags} magazines; the gun's counter reads {gun.RifleMags}"); }
            // 5: no magazine in the pack: no reload
            { while (I.Remove(CrashWatchPatrol.MagId)) { } yield return Wait(0.3f); LoopGun.GateHold = true; yield return Wait(0.5f); LoopGun.GateHold = false; yield return Wait(0.3f); int m0 = gun.InMag; LoopGun.GateReload = true; yield return Wait(gun.rifleReloadS + 1.5f);
              Check22(pat.PackMags == 0 && gun.RifleMags == 0 && gun.InMag == m0 && m0 < gun.rifleMag, $"5: FORCED: every magazine taken out of the pack, some rounds fired, reload asked: no reload ({m0} -> {gun.InMag} rounds, {pat.PackMags} in the pack)"); }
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
            In5.End();
        }
    }
}
