using System.Collections;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.EditorTools;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // HAUL-ONE-PUTDOWN-1: the one put-down path with a stone, in the play world. Needs, as Play starts: -mySwitches <his play set plus
    // haul.one_putdown,1>. Real Q presses; the stone is aimed by turning the view. Four lays: on flat snow, on a slope, against another stone,
    // and out of reach (words, no ghost, nothing laid). Each lay: the stone lies where the ghost showed (x, z, turn), turned the way he faces.
    // FORCED: stones are put in his pack, he is kept well and set on the ground where each part plays, the other stone is set by hand
    public static partial class HudGate
    {
        public static void PutDown()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("put_down.txt", RunPutDown());
        }

        static IEnumerator PdLay(LoopInventory bag, string where, Vector3 aim, bool wantLaid)
        {
            var v = bag.Inv; int slot = System.Array.FindIndex(v.Slots, s => s.Id == "cobble" && !s.Empty);
            if (slot >= v.BarSlots) { int free = -1; for (int i = 0; i < v.BarSlots; i++) if (v.Slots[i].Empty) { free = i; break; } if (free < 0) free = v.BarSlots - 1; v.Swap(slot, free); slot = free; }
            if (v.Selected != slot) bag.Select(slot); yield return Kept(0.5);
            yield return CoalLook(aim); yield return Kept(0.6);
            bool shown = bag.HauledGhostShown; var gAt = bag.HauledGhostAt; float gYaw = bag.HauledGhostYaw;
            var pl = O.Valley.Player.transform; var f = pl.forward; f.y = 0f; float face = Quaternion.LookRotation(f.normalized, Vector3.up).eulerAngles.y;
            int n0 = v.CountOf("cobble"), down0 = bag.StonesDown; var last0 = bag.LastStone;
            Log($"   --   {where}: aimed {Vector3.Distance(new Vector3(aim.x, 0f, aim.z), new Vector3(pl.position.x, 0f, pl.position.z)):0.00} m ahead; ghost {(shown ? $"at {gAt.x:0.00}, {gAt.z:0.00}, turned {gYaw:0.0}" : "none")}; he faces {face:0.0}");
            // JOINT-16 (the Lead 1 Jan, put-down 2 cm in 1 run of 5): the ghost frame by frame from the reading to Q (nobody moves the mouse), and the last one before Q
            var heAt = pl.position; float heYaw = pl.eulerAngles.y; float gMost = 0f; int gFrames = 0; var gQ = gAt; for (int fr = 0; fr < 8 && shown; fr++) { yield return null; if (!bag.HauledGhostShown) break; gQ = bag.HauledGhostAt; gFrames++; gMost = Mathf.Max(gMost, new Vector2(gQ.x - gAt.x, gQ.z - gAt.z).magnitude); }
            yield return GateInput.Tap(Key.Q); yield return Kept(1);
            var st = bag.LastStone;
            if (st && shown) { var sp = st.transform.position; Log($"   --   {where}: GHOST AT Q: the stone {new Vector2(sp.x - gQ.x, sp.z - gQ.z).magnitude * 100f:0.0} cm from the ghost of the last frame before Q, {new Vector2(sp.x - gAt.x, sp.z - gAt.z).magnitude * 100f:0.0} cm from the ghost read before; the ghost moved up to {gMost * 100f:0.0} cm over {gFrames} frames with the mouse still; he moved {new Vector2(pl.position.x - heAt.x, pl.position.z - heAt.z).magnitude * 100f:0.0} cm and turned {Mathf.DeltaAngle(heYaw, pl.eulerAngles.y):0.0} deg from the reading to after Q"); } bool laid = bag.StonesDown == down0 + 1 && st && st != last0 && v.CountOf("cobble") == n0 - 1;
            if (!wantLaid) { Say(!shown && !laid && v.CountOf("cobble") == n0 && bag.LastSay.StartsWith("too far"), $"{where}: no ghost, nothing laid, it says \"{bag.LastSay}\""); yield break; }
            Say(shown, $"{where}: the ghost shows before Q");
            if (!laid || !shown) { Say(false, $"{where}: Q laid the stone ({bag.LastSay})"); yield break; }
            // PUTDOWN-CHECK-17 (the Lead 1 Jan): measured against the ghost of the last frame before Q, the ghost he sees when he lays it; the one
            // read 0.6 s before still rides with the camera easing after the tilt (the low boom, 0.25 s), up to 3 cm beside another stone. 1 cm as it was
            var p = st.transform.position; float dxz = new Vector2(p.x - gQ.x, p.z - gQ.z).magnitude, dyaw = Mathf.Abs(Mathf.DeltaAngle(st.transform.eulerAngles.y, gYaw));
            float ground = O.Valley.Ground.SurfaceHeight(p.x, p.z);
            Say(dxz < 0.01f && dyaw < 0.5f && Mathf.Abs(Mathf.DeltaAngle(gYaw, face)) < 1f, $"{where}: it lies where the ghost showed at Q ({dxz * 100f:0.0} cm off, turn {dyaw:0.0} deg off) and turned the way he faces ({gYaw:0.0} / {face:0.0})");
            Say(p.y - ground > -0.15f && p.y - ground < 0.4f, $"{where}: it sits on the snow ({p.y - ground:0.00} m above the surface; the ghost was {gAt.y - ground:0.00})");
        }

        // the laid stone and the other one: their collider boxes do not overlap, and their middles are near (it rests against it)
        static IEnumerator PdAgainst(LoopInventory bag, string where, Vector3 stand, float yaw, ItemThing other)
        {
            if (!other) { Say(false, $"{where}: the other stone was set (FORCED)"); yield break; }
            O.Move.Place(Ground(stand), yaw); yield return Kept(1.5);
            yield return PdLay(bag, where, other.transform.position, true);
            var st = bag.LastStone; if (!st || st == other) yield break;
            var a = other.GetComponentInChildren<Collider>(); var b = st.GetComponentInChildren<Collider>();
            float apart = Vector3.Distance(other.transform.position, st.transform.position);
            bool overlap = a && b && Physics.ComputePenetration(a, a.transform.position, a.transform.rotation, b, b.transform.position, b.transform.rotation, out _, out float depth) && depth > 0.005f;
            Say(!overlap && apart > 0.12f && apart < 0.9f, $"{where}: it rests against the other stone, not in it: {apart:0.00} m between their middles, their boxes {(overlap ? "overlap" : "do not overlap")}");
        }
        // a block (a wall piece, FORCED: set by the check) 3 m ahead: the stone stops at its side; then right before it: red ghost, words, nothing laid
        static IEnumerator PdBlock(LoopInventory bag, Vector3 at)
        {
            var gb = GridBuild.Live; if (!gb) { Say(false, "3d. the builder is there for a block"); yield break; }
            var s = gb.SetSlab(Ground(at), 90f, 1f); var w = s != null ? gb.SetWall(s, Vector2Int.zero, 0) : null; yield return Kept(1);
            var wc = w ? w.GetComponentInChildren<Collider>() : null;
            Say(wc, "3d. a block stands (FORCED: set by the check)"); if (!wc) yield break;
            var wb = wc.bounds; float half = wb.extents.x;
            O.Move.Place(Ground(new Vector3(wb.center.x - half - 1.4f, 0f, wb.center.z)), 90f); yield return Kept(1.5);
            yield return PdLay(bag, "3d. against a block's side", wb.center, true);
            var st = bag.LastStone; var sc = st ? st.GetComponentInChildren<Collider>() : null;
            if (sc)
            {
                bool overlap = Physics.ComputePenetration(wc, wc.transform.position, wc.transform.rotation, sc, sc.transform.position, sc.transform.rotation, out _, out float depth) && depth > 0.005f;
                float gap = (wb.center.x - half) - sc.bounds.max.x;
                Say(!overlap && gap > -0.005f && gap < 0.3f, $"3d. it rests against the block's side, not in it: {gap * 100f:0.0} cm between the stone and the block, their boxes {(overlap ? "overlap" : "do not overlap")}");
            }
            // 3f. (his rule: everything lands on the top of what is there) the crosshair on the block's TOP: a green ghost there, the stone lies on the top
            {
                var top = new Vector3(wb.center.x - half + 0.3f, wb.max.y, wb.center.z);
                O.Move.Place(Ground(new Vector3(wb.center.x - half - 1.2f, 0f, wb.center.z)), 90f); yield return Kept(1.5);
                var cam = O.Valley.Camera; Log($"   --   3f. the block's top is {cam.AimRay.origin.y - wb.max.y:0.00} m under his eye");
                yield return CoalLook(top); yield return Kept(0.6);
                bool shown = bag.HauledGhostShown, redT = bag.HauledGhostRed; var gAt = bag.HauledGhostAt; var v0 = bag.Inv; int n1 = v0.CountOf("cobble"), dn = bag.StonesDown;
                yield return GateInput.Tap(Key.Q); yield return Kept(1);
                var st2 = bag.LastStone; bool laid2 = bag.StonesDown == dn + 1 && st2 && v0.CountOf("cobble") == n1 - 1;
                var q = laid2 ? st2.transform.position : Vector3.zero;
                bool onIt = laid2 && q.x > wb.min.x && q.x < wb.max.x && q.z > wb.min.z && q.z < wb.max.z && q.y - wb.max.y > -0.02f && q.y - wb.max.y < 0.12f;
                Say(shown && !redT && onIt && new Vector2(q.x - gAt.x, q.z - gAt.z).magnitude < 0.01f, $"3f. the crosshair on the block's top: ghost {(shown ? (redT ? "red" : "green") : "none")}; the stone {(laid2 ? $"lies {q.y - wb.max.y:0.00} m over the top, {new Vector2(q.x - gAt.x, q.z - gAt.z).magnitude * 100f:0.0} cm from the ghost" : $"was not laid ({bag.LastSay})")}");
            }
            // 3e. right before the block (its side 0.4 m from him): every place in reach is taken
            O.Move.Place(Ground(new Vector3(wb.center.x - half - 0.4f, 0f, wb.center.z)), 90f); yield return Kept(1.5);
            var v = bag.Inv; int n0 = v.CountOf("cobble"), down0 = bag.StonesDown;
            // JOINT-16 (a5: the look at the block's middle from 0.4 m met its TOP, where by his rule the stone lies, green): the look goes to its side
            yield return CoalLook(new Vector3(wb.min.x, wb.min.y + Mathf.Min(0.15f, wb.size.y * 0.3f), wb.center.z)); yield return Kept(0.6);
            bool red = bag.HauledGhostRed; string said = bag.LastSay;
            yield return GateInput.Tap(Key.Q); yield return Kept(1);
            Say(red && said.StartsWith("no room") && bag.StonesDown == down0 && v.CountOf("cobble") == n0 && bag.LastSay.StartsWith("no room"), $"3e. no free place in reach: the ghost shows red ({red}) and says \"{said}\"; Q lays nothing and says \"{bag.LastSay}\"");
        }

        static IEnumerator RunPutDown()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var items = Object.FindAnyObjectByType<ItemsRig>();
            Say(bag && bag.Inv != null && items, "he has a pack and the land has things"); if (!bag || bag.Inv == null || !items) yield break;
            Say(OnePutDown.On && OnePutDown.Hauled("cobble") && !OnePutDown.Hauled("stick"), $"haul.one_putdown is on ({OnePutDown.On}); the stone's row says hauled ({OnePutDown.Hauled("cobble")}), the stick's not yet");
            if (!OnePutDown.On) yield break;
            yield return ForestCalm();
            for (int i = 0; i < 9; i++) bag.Inv.Add("cobble", null); Log($"   --   FORCED: 9 stones in his pack ({bag.Inv.CountOf("cobble")})");
            var pl = O.Valley.Player.transform; Vector3 Ahead(float m) { var f = pl.forward; f.y = 0f; return Ground(pl.position + f.normalized * m); }

            // 1. flat snow: the flattest spot near where he stands
            Vector3 flat = forestHe, slope = forestHe; float best = 9f, steep = 0f; var g = O.Valley.Ground;
            for (int x = -30; x <= 30; x += 3) for (int z = -30; z <= 30; z += 3)
            {
                var c = forestHe + new Vector3(x, 0f, z); float h = g.SurfaceHeight(c.x, c.z), sx = Mathf.Abs(g.SurfaceHeight(c.x + 2f, c.z) - h), sz = Mathf.Abs(g.SurfaceHeight(c.x, c.z + 2f) - h), s = Mathf.Max(sx, sz) / 2f;
                if (s < best) { best = s; flat = c; } if (s > steep && s < 0.7f) { steep = s; slope = c; }
            }
            O.Move.Place(Ground(flat), 90f); yield return Kept(1.5);
            yield return PdLay(bag, "1. flat snow (slope " + (best * 100f).ToString("0") + " %)", Ahead(1.5f), true);
            // 2. a slope
            O.Move.Place(Ground(slope), 90f); yield return Kept(1.5);
            yield return PdLay(bag, "2. a slope (" + (steep * 100f).ToString("0") + " %)", Ahead(1.5f), true);
            // 3. against another stone, set by hand 1.5 m ahead: from one side, from the other side, and on the slope
            // JOINT-16 (the Lead 1 Jan): the ghost itself must stop at the other stone, so the stone lies where he saw it; tried from two sides
            // and on the slope, and the two stones' boxes must not overlap (not only their middles apart)
            var sA = Ground(flat + new Vector3(0f, 0f, 4f) + Vector3.right * 1.5f);
            var other = items.SetByHand("cobble", sA + Vector3.up * 0.05f, 0f, 960); yield return Kept(1);
            yield return PdAgainst(bag, "3a. against another stone, from one side", sA - Vector3.right * 1.5f, 90f, other);
            yield return PdAgainst(bag, "3b. against the same stone, from the other side", sA + Vector3.right * 1.5f, 270f, other);
            var sS = Ground(slope + Vector3.right * 1.5f);
            var other2 = items.SetByHand("cobble", sS + Vector3.up * 0.05f, 0f, 961); yield return Kept(1);
            yield return PdAgainst(bag, "3c. against another stone on the slope", slope, 90f, other2);
            // 3d. against a block's side; 3e. a block right before him: no free place in reach
            yield return PdBlock(bag, Ground(flat + new Vector3(0f, 0f, -5f)));
            // 4. out of reach
            yield return PdLay(bag, "4. out of reach (6 m)", Ahead(6f), false);
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
