using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // TRAP-CHECK (12-30): can he get away from a place? cw40's bot stood fast 126 times at one spot on the mid hull, whatever way it pressed. He is set down there on every floor there is, then W is held
    // for 2.5 s in 16 directions, walking; and where that leaves him within 0.8 m in all 16, again with Space tapped. -cwTrap <x> <z>
    static partial class CwProbe
    {
        static bool CwTrap => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwTrap") >= 0;
        static IEnumerator RunTrap()
        {
            var ar = System.Environment.GetCommandLineArgs(); int ix = System.Array.IndexOf(ar, "-cwTrap"); float x = float.Parse(ar[ix + 1], CultureInfo.InvariantCulture), z = float.Parse(ar[ix + 2], CultureInfo.InvariantCulture);
            yield return KeysLive(); In5.Begin(); CrashWatchPatrol.ProbeOff = true; var pl = T.Player; var r = CrashWatchRig.I; Physics.SyncTransforms();
            var floors = new List<float>(); foreach (var h in Physics.RaycastAll(new Vector3(x, r.GroundY(x, z) + 12f, z), Vector3.down, 14f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl.transform.root) && h.collider.name != "body keep-out" && r.StandFree(x, h.point.y, z, 1.7f, out _)) floors.Add(h.point.y);
            int traps = 0; Say($"=== TRAP-CHECK seed {T.Seed} at ({x:0.0}, {z:0.0}): {floors.Count} floors he can stand on; the ground there {r.GroundY(x, z):0.00}");
            foreach (float y in floors)
            {
                bool away = false; foreach (bool jump in new[] { false, true })
                {
                    if (away) break; int left = 0; float best = 0f; string row = "";
                    for (int k = 0; k < 16; k++)
                    {
                        float yaw = k * 22.5f; pl.Teleport(new Vector3(x, y + 0.03f, z), yaw); T.Camera.ResetView(yaw); yield return Seconds(0.3f); var a = pl.transform.position; float t = Time.time; In5.Hold(Key.W, true); bool sp = false;
                        while (Time.time - t < 2.5f) { if (jump) { bool want = Mathf.Repeat(Time.time - t, 0.8f) is > 0.3f and < 0.45f; if (want != sp) { sp = want; In5.Hold(Key.Space, sp); } } In5.Tick(); yield return null; }
                        In5.Hold(Key.W, false); if (sp) In5.Hold(Key.Space, false); In5.Tick(); yield return null; float m = Flat(pl.transform.position - a).magnitude; best = Mathf.Max(best, m); if (m > 0.8f) left++; row += $" {yaw:0}:{m:0.0}";
                    }
                    away = left > 0; Say($"  floor {y:0.00}, {(jump ? "W and Space" : "W alone")}: away in {left} of 16 directions, the furthest {best:0.0} m (deg:m{row})");
                }
                if (!away) traps++;
            }
            Say($"RESULT cwTrap seed {T.Seed}: {(floors.Count > 0 && traps == 0 ? "PASS" : "1 FAILED")}: {traps} of {floors.Count} floors hold him"); In5.End(); Done(floors.Count > 0 && traps == 0 ? 0 : 1);
        }
    }
}
