using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw58carry, run 3 (the Lead 12-25): the face at x 22-23 on seed 1.
    //   1. a scan, no walking: the ground height every 0.25 m along x 32 -> 15, rows y -100..-200 every 1 m; per row the steepest slope met going west.
    //      A row is open when nothing on it is over the walk cap. One still at (23, -145) looking west, from his own camera.
    //   2. without the trunk: from (25, -145) west for 20 s; the refusal and the ground kind if he is stopped.
    //   3. the carry through the nearest open row, then to the nose pinch and his hull place; where he stops on ground under the cap: what touches him and the trunk.
    public static partial class CwProbe
    {
        // the ground's height (the ground mesh), and the top of anything solid, at (x, z)
        static void Top58(CrashWatchRig r, Transform pl, float x, float z, out float g, out float a, out string an)
        {
            g = float.NegativeInfinity; a = float.NegativeInfinity; an = "";
            foreach (var h in Physics.RaycastAll(new Vector3(x, 600f, z), Vector3.down, 1200f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.collider.transform.IsChildOf(pl)) continue;
                bool ground = h.collider.name.EndsWith(" ground") || h.collider.name.StartsWith("Chunk");
                if (ground && h.point.y > g) g = h.point.y;
                if (h.point.y > a) { a = h.point.y; an = (h.collider.transform.parent ? h.collider.transform.parent.name + "/" : "") + h.collider.name; }
            }
            if (float.IsNegativeInfinity(g)) g = r.GroundY(x, z);
            if (float.IsNegativeInfinity(a)) { a = g; an = "ground"; }
        }

        // 1: the rows; returns the open ones (by the ground mesh)
        static List<float> Scan58(CrashWatchRig r, Transform pl, float cap)
        {
            var open = new List<float>(); var closedRows = new List<string>();
            Say($"  7a SCAN (no walking): the ground every 0.25 m along x 32 -> 15 (going west), rows y -100..-200 every 1 m; the walk cap {cap:0} deg; open = nothing on the row's ground over the cap");
            for (int yi = -100; yi >= -200; yi--)
            {
                float z = yi; float pg = 0f, pa = 0f; bool first = true;
                float wg = -90f, xg = 0f, wa = -90f, xa = 0f; string na = ""; float gAt32 = 0f, gAt15 = 0f;
                for (int i = 0; i <= 68; i++)
                {
                    float x = 32f - i * 0.25f; Top58(r, pl, x, z, out float g, out float a, out string an);
                    if (i == 0) gAt32 = g; if (i == 68) gAt15 = g;
                    if (!first)
                    {
                        float sg = Mathf.Atan2(g - pg, 0.25f) * Mathf.Rad2Deg; if (sg > wg) { wg = sg; xg = x; }
                        float sa = Mathf.Atan2(a - pa, 0.25f) * Mathf.Rad2Deg; if (sa > wa) { wa = sa; xa = x; na = an; }
                    }
                    pg = g; pa = a; first = false;
                }
                bool isOpen = wg < cap; if (isOpen) open.Add(z);
                Say($"  7a row y {z:0}: {(isOpen ? "OPEN" : "closed")}: steepest going west on the ground {wg:0.0} deg at x {xg:0.00}; on anything solid {wa:0.0} deg at x {xa:0.00} ('{na}'); ground at x 32 {gAt32:0.00} m, at x 15 {gAt15:0.00} m");
            }
            // the open rows as runs
            var runs = new List<string>(); for (int k = 0; k < open.Count;) { int j = k; while (j + 1 < open.Count && Mathf.Abs(open[j + 1] - open[j]) < 1.01f) j++; runs.Add(j == k ? $"{open[k]:0}" : $"{open[k]:0} to {open[j]:0}"); k = j + 1; }
            Say($"  7a SCAN RESULT: {open.Count} open rows of 101: {(open.Count == 0 ? "NONE" : string.Join(", ", runs))}");
            return open;
        }

        // 2: from where he stands, west for secs with no trunk; what MoveBody says
        static string bare58 = ""; static bool bareUp58;
        static IEnumerator Bare58(Transform pl, float secs, string tag)
        {
            var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); var p0 = pl.position; float minX = p0.x; bool refused = false; float maxSlope = 0f; var kinds = new HashSet<string>(); string refAt = "";
            bool Watch() { if (mb) { if (mb.Refused && !refused) { refused = true; refAt = $"({pl.position.x:0.0}, {pl.position.z:0.0}) slope {mb.SlopeDeg:0.0} deg, ground kind {mb.Kind}, scramble {mb.Scramble}, hands {mb.Hands}, sliding {mb.Sliding}"; } maxSlope = Mathf.Max(maxSlope, mb.SlopeDeg); kinds.Add(mb.Kind.ToString()); } minX = Mathf.Min(minX, pl.position.x); return false; }
            yield return GoF55(new Vector3(p0.x - 25f, p0.y, p0.z), 0.5f, secs, false, Watch);
            bareUp58 = minX < 21.5f;
            bare58 = $"{tag}: from ({p0.x:0.0}, {p0.z:0.0}) west for {secs:0} s with nothing dragged (dragged {(W.Dragged != null ? W.Dragged.Name : "none")}): furthest west x {minX:0.0}, ended at ({pl.position.x:0.0}, {pl.position.z:0.0}); {(bareUp58 ? "GOT UP past the face (x < 21.5)" : "HELD below the face")}; MoveBody refused {refused}{(refused ? " first at " + refAt : "")}; the steepest slope under him {maxSlope:0.0} deg; ground kinds {string.Join("/", kinds)}; touching now: {Touch42(pl, pl.GetComponent<CharacterController>())}";
            Say("  7b " + bare58);
        }

        // take the trunk again by its near end (the same way as at the tree: 0.65 m out, crosshair along its first half metre, a loose piece into the pack first)
        static IEnumerator TakeEnd58(WoodPiece p, Transform pl, GE.Survival.Core.FollowCamera cam, GE.Survival.Loop.LoopInventory inv)
        {
            var end = Flat(p.A - pl.position).magnitude < Flat(p.B - pl.position).magnitude ? p.A : p.B; var axis = end - p.Mid; axis.y = 0f; axis.Normalize();
            var stand = end + axis * 0.65f; yield return GoF55(new Vector3(stand.x, end.y, stand.z), 0.15f, 40f);
            took30 = false;
            foreach (float m in new[] { 0.05f, 0.2f, 0.35f, 0.5f })
            {
                for (int k = 0; k < 4 && !took30 && !Dead30; k++)
                {
                    var at = end + (p.Mid - end).normalized * m; yield return GateInput.LookAt(cam, at, 0.8f, 200); yield return Seconds(0.3f);
                    var aim = W.Aimed;
                    if (aim == p) { yield return GateInput.Tap(Key.F); yield return Seconds(0.8f); took30 = W.Dragged == p; Say($"  7: took the trunk again {m:0.00} m in from its end: his {took30}; '{W.LastSay}'"); break; }
                    if (aim != null && aim.Kind != "log") { string nm = aim.Name; yield return GateInput.Tap(Key.F); yield return Seconds(0.6f); Say($"  7: a loose '{nm}' under the crosshair went into the pack; aiming again"); if (W.Hands.Count > 0 && W.Dragged == null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); } continue; }
                    break;
                }
                if (took30 || Dead30) break;
            }
        }
    }
}
