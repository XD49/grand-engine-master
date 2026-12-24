using System.Collections;
using System.IO;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle.EditorTools
{
    // VEH-2, job 3: VEH_ONLY=modules. Modules can be changed inside home and nowhere else, and the locked slot says why. In a window with VEH_STILLS it also photographs the panel.
    public static partial class VehicleGate
    {
        static IEnumerator Modules()
        {
            yield return Ready();
            Time.captureFramerate = 60;
            var h = H.Home;
            at = "modules";
            Want(HomeAreas.Count == 1, $"{HomeAreas.Count} homes, not 1");
            if (play == 2)
            {
                Want(H.Spec.name == four[1] && H.Modules.In(0) == "heater", $"the module did not come through the restart ({H.Spec.name}: \"{H.Modules.In(0)}\")");
                Want(Mathf.Approximately(h.RadiusM, 18f), $"home's size did not come through the restart ({h.RadiusM:0.0} m)");
                H.SetHome(15f);
                H.Undo();
            }
            foreach (var n in four)
            {
                at = n;
                H.SetTow(false);
                H.Use(H.Presets.Get(n));
                H.GoTo(H.Course.Lanes[0]);
                yield return Go(1.5f);
                var M = H.Modules;
                Want(M.Open(out var why), "at home it is locked: " + why);
                Want(H.Swap(0, "heater") && M.In(0) == "heater", "at home the heater does not go in: " + H.Note);
                Want(!H.Swap(1, "heater"), "two heaters went in");
                Want(!H.Swap(H.Spec.slots, "winch"), "a module went into a slot it does not have");
                Want(!H.Swap(1, "rocket"), "an unknown module went in");
                Want(H.Swap(1, "winch") && H.Swap(1, "") && M.In(1) == "", "a module does not come out again");
                // the heater's price: machines notice the engine from further
                H.Engine.Switch(true);
                yield return Go(H.Spec.warmS + 0.5f);
                float hot = H.Engine.NoticeM;
                Want(Mathf.Approximately(hot, H.Spec.noticeHeaterM), $"with a heater it is noticed from {hot:0} m");
                H.Swap(0, "");
                float plain = H.Engine.NoticeM;
                Want(Mathf.Approximately(plain, H.Spec.noticeM), $"without a heater it is noticed from {plain:0} m");
                H.Swap(0, "heater");
                int had = H.Spec.slots;
                Want(H.SetSlots(had + 1) && H.Spec.slots == had + 1 && H.SetSlots(had) && H.Spec.slots == had, "at home the number of slots does not change: " + H.Note);

                // moving, at home
                yield return In();
                Keys(1f, 0f);
                yield return Go(3f, 4f, () => C.Rb.linearVelocity.magnitude > 1.5f);
                bool homeStill = HomeAreas.Inside(C.transform.position, out _, out _);
                Want(homeStill && !H.Swap(1, "light") && H.Note.Contains("stop"), $"a module goes in while it moves (at home {homeStill}): {H.Note}");
                Keys(0f, 0f);

                // just inside the edge, just outside it, and far away
                var o = Quaternion.Euler(0f, 0f, 0f) * Vector3.forward;
                string far = "";
                foreach (var (d, open) in new[] { (h.RadiusM - 0.5f, true), (h.RadiusM + 0.5f, false), (h.RadiusM + 200f, false) })
                {
                    H.GoTo(h.At + o * d, 0f);
                    Keys(0f, 0f, true);
                    yield return Go(1.5f);
                    string was = M.In(1);
                    bool went = H.Swap(1, was == "light" ? "plating" : "light");
                    Want(went == open, $"{d:0.0} m from the middle of home a module {(went ? "goes in" : "does not go in")}: {H.Note}");
                    if (!open)
                    {
                        Want(M.In(0) == "heater" && M.In(1) == was, "the locked slot was changed");
                        Want(H.Note.Contains("only at home"), "the locked slot does not say why: " + H.Note);
                        Want(!H.Swap(0, ""), "away from home a module comes out");
                        int slots = H.Spec.slots;
                        Want(!H.SetSlots(0) && H.Spec.slots == slots && VehicleModules.Has(H.Spec, "heater"), "away from home fewer slots take a module out");
                        far = H.Note;
                    }
                }
                Log($"{n}: at home modules go in and out; {h.RadiusM + 0.5f:0.0} m out they are locked: \"{far}\"; noticed from {plain:0} m, with a heater {hot:0} m");
                H.ShowPanel(true);
                if (!string.IsNullOrEmpty(stills) && play == 1 && n == four[1])
                {
                    yield return Frames(4);
                    Directory.CreateDirectory(stills);
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(stills, "5_modules_locked_away.png")));
                    yield return Frames(4);
                    H.GoTo(H.Course.Lanes[0]);
                    yield return Go(1f);
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(stills, "6_modules_open_at_home.png")));
                    yield return Frames(4);
                }
                H.ShowPanel(false);
                Keys(0f, 0f);
                H.GoTo(H.Course.Lanes[0]);
                yield return Go(1f);
                H.GetOut();
                yield return Frames(20);
            }
            // no home at all
            HomeAreas.Remove(h);
            Want(!H.Swap(0, "light") && H.Note.Contains("no home"), "without any home a module goes in: " + H.Note);
            HomeAreas.Add(h);
            if (play == 1)
            {
                H.Use(H.Presets.Get(four[1]));
                H.GoTo(H.Course.Lanes[0]);
                yield return Go(1f);
                H.Swap(0, "heater");
                H.SetHome(18f);
                yield return Go(1.5f); // it is written half a second after the last change
            }
        }
    }
}
