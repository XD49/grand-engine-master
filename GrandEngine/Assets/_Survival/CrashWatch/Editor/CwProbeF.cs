using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (Lead 12-25): "F takes nothing": the game or the bot's aim? One run of the walk gate up to the felled tree, then he STANDS STILL
    // beside each kind of piece, the crosshair on its middle, and the run prints what the crosshair ray hits, what the game says he aims at, and what F does.
    // WINDOWED:  ... -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cw35 -cwSeed 1
    // FORCED in this run (it is not the walk gate): the probe shoots the patrol for him and keeps his warmth and health full, so a death cannot hide the answer.
    public static partial class CwProbe
    {
        static bool Cw35 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw35") >= 0;
        static void Keep35() { var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb && !cb.Dying) { cb.Warmth = 100f; cb.Health = 100f; } }
        static IEnumerator F35(List<WoodPiece> fresh)
        {
            var rig = W; var fc = T.Camera; var r = CrashWatchRig.I; var pl = O.Valley.Player.transform;
            Say("=== cw35: F on the pieces of the felled tree, standing still (FORCED: the patrol shot for him, warmth and health kept full) ===");
            int tried = 0, aimedOk = 0, took = 0, rayOnWoodNotAimed = 0, rayOffWood = 0, aimedNoTake = 0;
            foreach (var grp in fresh.GroupBy(p => p.Name))
            {
                foreach (var p in grp.OrderBy(p => Flat(p.Mid - pl.position).magnitude).Take(2))
                {
                    foreach (float side in new[] { 1.0f, -1.0f, 1.6f })
                    {
                        if (!rig.W.Pieces.Contains(p)) break;
                        var ax = Flat(p.B - p.A).normalized; var perp = Vector3.Cross(Vector3.up, ax);
                        var at = p.Mid + perp * side; at.y = r.GroundY(at.x, at.z);
                        yield return Go30(at, 0.3f, 12f, false); yield return GateInput.LookAt(fc, p.Mid, 0.8f, 200); yield return Seconds(0.5f);
                        tried++;
                        var cam = Cam(); string ray = "nothing within 6 m"; bool onWood = false;
                        if (cam && Physics.Raycast(cam.transform.position, cam.transform.forward, out var h, 30f, ~0, QueryTriggerInteraction.Ignore))
                        {
                            WoodFire.Closest(p.A, p.B, h.point, h.point + Vector3.up * 0.001f, out var q, out _);
                            float off = (q - h.point).magnitude; onWood = off < 0.25f;
                            ray = $"'{h.collider.name}' under '{(h.collider.transform.parent ? h.collider.transform.parent.name : "-")}', {h.distance - (cam.transform.position - pl.position).magnitude:+0.0;-0.0} m past his body, {off:0.00} m from this piece's axis";
                        }
                        WoodFire.Closest(p.A, p.B, pl.position, pl.position + Vector3.up * 0.001f, out var near, out _);
                        bool aimed = rig.Aimed == p; if (aimed) aimedOk++; else if (onWood) rayOnWoodNotAimed++; else rayOffWood++;
                        string line = $"  {p.Name} {p.Len:0.0} m, {p.Kg:0.0} kg, its middle {p.Mid.y - r.GroundY(p.Mid.x, p.Mid.z):+0.00;-0.00} m over the ground; he stands {Flat(near - pl.position).magnitude:0.00} m from it (asked {Mathf.Abs(side):0.0}), speed {(Flat(pl.position - at).magnitude):0.00} m off his spot; the crosshair ray hits {ray}; the game says he aims at {(rig.Aimed != null ? (aimed ? "THIS piece" : "another: " + rig.Aimed.Name + " " + rig.Aimed.Len.ToString("0.0") + " m") : "nothing")}";
                        string say0 = rig.LastSay;
                        yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
                        bool got = rig.Dragged == p || rig.Hands.Contains(p), packed = !rig.W.Pieces.Contains(p) || rig.LastSay != say0 && rig.LastSay.Contains("into the inventory"), told = rig.LastSay.Contains("out of reach"); if (got || packed) took++; else if (aimed && !told) aimedNoTake++; // (small wood goes into the pack; the trunk is dragged by its end and says so: both are answers)
                        line += $"; F: {(got ? (rig.Dragged == p ? "took it (dragged by one end)" : "took it (in his arms)") : rig.Dragged != null ? "took ANOTHER: " + rig.Dragged.Name : rig.Hands.Count > 0 ? "took ANOTHER: " + rig.Hands[rig.Hands.Count - 1].Name : packed ? "into the pack" : "took nothing")}; the game said '{(rig.LastSay != say0 ? rig.LastSay : "(no new words)")}'";
                        Say(line);
                        if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else if (rig.Hands.Count > 0) yield return GateInput.Tap(Key.Q);
                        yield return Seconds(0.5f);
                    }
                }
            }
            Say($"  in all: {tried} tries; the game aimed at the piece {aimedOk} times and F took it {took} times; aimed but not taken {aimedNoTake}; the ray on the piece but the game aims elsewhere {rayOnWoodNotAimed}; the ray off the piece (the bot's aim) {rayOffWood}");
            Say($"RESULT cw35 seed {T.Seed}: {(aimedNoTake == 0 && rayOnWoodNotAimed == 0 ? "no fault of the game seen" : "LOOK: " + (aimedNoTake + rayOnWoodNotAimed) + " tries where the game did not answer the crosshair")}");
            Done(0);
        }
    }
}
