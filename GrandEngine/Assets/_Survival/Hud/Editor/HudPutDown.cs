using System.Collections;
using GE.Survival.Items;
using GE.Survival.Loop;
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
            yield return GateInput.Tap(Key.Q); yield return Kept(1);
            var st = bag.LastStone; bool laid = bag.StonesDown == down0 + 1 && st && st != last0 && v.CountOf("cobble") == n0 - 1;
            if (!wantLaid) { Say(!shown && !laid && v.CountOf("cobble") == n0 && bag.LastSay.StartsWith("too far"), $"{where}: no ghost, nothing laid, it says \"{bag.LastSay}\""); yield break; }
            Say(shown, $"{where}: the ghost shows before Q");
            if (!laid || !shown) { Say(false, $"{where}: Q laid the stone ({bag.LastSay})"); yield break; }
            var p = st.transform.position; float dxz = new Vector2(p.x - gAt.x, p.z - gAt.z).magnitude, dyaw = Mathf.Abs(Mathf.DeltaAngle(st.transform.eulerAngles.y, gYaw));
            float ground = O.Valley.Ground.SurfaceHeight(p.x, p.z);
            Say(dxz < 0.01f && dyaw < 0.5f && Mathf.Abs(Mathf.DeltaAngle(gYaw, face)) < 1f, $"{where}: it lies where the ghost showed ({dxz * 100f:0.0} cm off, turn {dyaw:0.0} deg off) and turned the way he faces ({gYaw:0.0} / {face:0.0})");
            Say(p.y - ground > -0.15f && p.y - ground < 0.4f, $"{where}: it sits on the snow ({p.y - ground:0.00} m above the surface; the ghost was {gAt.y - ground:0.00})");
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
            for (int i = 0; i < 4; i++) bag.Inv.Add("cobble", null); Log($"   --   FORCED: 4 stones in his pack ({bag.Inv.CountOf("cobble")})");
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
            // 3. against another stone, set by hand 1.5 m ahead on flat snow
            O.Move.Place(Ground(flat + new Vector3(0f, 0f, 4f)), 90f); yield return Kept(1.5);
            var other = items.SetByHand("cobble", Ahead(1.5f) + Vector3.up * 0.05f, 0f, 960); yield return Kept(1);
            yield return PdLay(bag, "3. against another stone", other ? other.transform.position : Ahead(1.5f), true);
            if (other && bag.LastStone && bag.LastStone != other)
            {
                float apart = Vector3.Distance(other.transform.position, bag.LastStone.transform.position);
                Say(apart > 0.12f && apart < 0.9f, $"3. it rests against the other stone, not in it: {apart:0.00} m between their middles");
            }
            // 4. out of reach
            yield return PdLay(bag, "4. out of reach (6 m)", Ahead(6f), false);
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
