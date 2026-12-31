using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOREST-ITEMS-A 2 (Coder 5): the shovel. -cw31 -cw38 -cwShovel -cwSeed 1, with gear.shovel,1, craft.slice,1 and fire.charcoal,1 in the -mySwitches file.
    // With gear.shovel at 0 it only checks that nothing of it exists.
    // FORCED and said in the lines: day, calm, no machines, the parts, his place, the small fire and its flame, the left button (ShovelTool.GateHold:
    // the mouse is never locked in a batch run), the charcoal's wait.
    public static partial class CwProbe
    {
        static bool CwShovel => Arg("-cwShovel"); static string shovelStills = "shovel-1";

        static IEnumerator ShovelGo(float s)
        {
            float until = Time.time + s;
            while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; }
        }

        // the crosshair on a point of the ground, by turning the camera as he would
        static IEnumerator ShovelLook(Func<Vector3> to)
        {
            for (int i = 0; i < 30; i++)
            {
                var way = to() - Cam().transform.position;
                var e = Quaternion.LookRotation(way).eulerAngles;
                T.Camera.Yaw = e.y;
                T.Camera.Pitch = e.x > 180f ? e.x - 360f : e.x;
                TightKeep(); In5.Tick();
                yield return null;
            }
        }

        static void ShovelStill(string name, float right, float up)
        {
            string dir = $"../reports/anim/{shovelStills}/";
            Directory.CreateDirectory(dir);
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var old = cam.targetTexture;
            var me = T.Player.transform;
            if (right != 0f)
            {
                var at = me.position + me.right * right + me.forward * 1.4f + Vector3.up * up;
                cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(me.position + Vector3.up * 0.9f + me.forward * 0.4f - at));
            }
            var rt = RenderTexture.GetTemporary(1280, 720, 24);
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            cam.transform.SetPositionAndRotation(p0, r0);
            string f = Path.GetFullPath(dir + $"seed{T.Seed}_{name}.png");
            File.WriteAllBytes(f, tex.EncodeToPNG()); UnityEngine.Object.Destroy(tex);
            Say("  STILL " + f);
        }

        // one press: a scoop, held for so long, then let go
        static IEnumerator ShovelLoad(float hold)
        {
            ShovelTool.GateHold = true;
            yield return ShovelGo(hold);
        }
        static IEnumerator ShovelThrow()
        {
            ShovelTool.GateHold = false;
            yield return ShovelGo(0.6f);
        }

        static IEnumerator ShovelRun()
        {
            var r = CrashWatchRig.I;
            bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.shovel", out var sw) && sw > 0.5f;
            Say($"=== SHOVEL-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            Time.captureFramerate = 30; In5.Begin();

            LoopInventory inv = null; tw = Time.realtimeSinceStartup;
            while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < 90f)
            {
                yield return null;
                if (!inv) inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>();
            }
            var cs = CraftSlice.I; var dig = O.Dig;
            Check22(inv && cs && dig && dig.Ready, "the pack, the bench's list and the digging are there");
            if (!inv || !cs || !dig || !dig.Ready) { In5.End(); yield break; }
            void Give(string id, float n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); }
            int Has(string id) => inv.Inv.CountOf(id);
            yield return ShovelGo(1f);
            var kit = N.settings.startKit;

            if (!want)
            {
                Give("stick", 6); Give(CraftSlice.Metal, 6);
                yield return ShovelGo(0.3f);
                Check22(cs.Rows == 2, $"off: with sticks and metal in his pack the bench shows its {cs.Rows} rows of today");
                Check22(!UnityEngine.Object.FindAnyObjectByType<ShovelTool>() && !ShovelTool.InHand && !kit.Contains("shovel"), "off: no shovel exists and the kit has none");
                int put = inv.Inv.Add("shovel", "shovel"); inv.Inv.Selected = put;
                int s0 = dig.Strikes;
                ShovelTool.GateHold = true; yield return ShovelGo(1.5f); ShovelTool.GateHold = false;
                Check22(dig.Strikes == s0, "off: FORCED a shovel into his hand, a press digs nothing");
                In5.End(); Time.captureFramerate = 0; yield break;
            }

            // ---- at the bench ----
            var L = ShovelCosts.Live;
            Check22(UnityEngine.Object.FindAnyObjectByType<ShovelTool>() && Has("shovel") == 0 && !ShovelTool.InHand, "on: he has no shovel at the start");
            if (!cs.BenchBuilt)
            {
                Give(CraftSlice.BenchPays, CraftSlice.BenchCosts);
                for (int a = 0; a < 12 && !cs.BenchBuilt; a++)
                {
                    var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z);
                    O.Move.Place(at, a * 30f + 180f);
                    yield return ShovelGo(0.5f);
                    inv.ByHand(1);
                    yield return ShovelGo(0.3f);
                }
            }
            Check22(cs.BenchBuilt, "FORCED metal and a place beside its spot: the bench stands");
            while (Has("stick") > 0) inv.TakeOne("stick");
            while (Has(CraftSlice.Metal) > 0) inv.TakeOne(CraftSlice.Metal);
            cs.OpenList(); yield return ShovelGo(0.4f);
            Check22(cs.ListOpen && cs.Rows == 4, $"the bench's list has the plate and the shovel under its own two: {cs.Rows} rows");
            yield return Click5(cs.MakeAtRow(3)); yield return ShovelGo(0.3f);
            Check22(Has("shovel") == 0 && cs.LastSaid.Contains("still needs"), $"MAKE without the parts is refused: '{cs.LastSaid}'");
            Give("stick", L.costStick + 1); Give(CraftSlice.Metal, L.plateMetal * L.costPlate);
            yield return ShovelGo(0.3f);
            int m0 = cs.Have(CraftSlice.Metal);
            for (int i = 0; i < L.costPlate; i++) { yield return Click5(cs.MakeAtRow(2)); yield return ShovelGo(0.3f); }
            Check22(Has("plate") == (int)L.costPlate && cs.Have(CraftSlice.Metal) == m0 - (int)(L.plateMetal * L.costPlate), $"a plate from {L.plateMetal:0} wreck metal: '{cs.LastSaid}'");
            int st0 = Has("stick");
            yield return Click5(cs.MakeAtRow(3)); yield return ShovelGo(0.3f);
            Check22(Has("shovel") == 1 && Has("plate") == 0 && Has("stick") == st0 - (int)L.costStick, $"a shovel from {L.costStick:0} sticks and {L.costPlate:0} plate: '{cs.LastSaid}'");
            cs.CloseList(); yield return ShovelGo(0.3f);

            // ---- in his hand: dig ----
            if (!TightFind(SnowLane, r.WakeAt, r.HullFireAt, new List<Vector3>())) { Check22(false, "a flat free place"); In5.End(); yield break; }
            Vector3 On(Vector3 q) { q.y = T.Player.Ground.SurfaceHeight(q.x, q.z); return q; }
            var stand = SnowLane.At(4.5f, 3f); var hole = SnowLane.At(4.5f, 4.5f);
            T.Player.Teleport(On(stand) + Vector3.up * 0.2f, SnowLane.Yaw); T.Camera.ResetClip();
            yield return ShovelGo(1f);
            int slot = -1; for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "shovel") slot = i;
            Check22(slot >= 0 && slot < inv.Inv.BarSlots, $"it went to the bar, place {slot + 1}");
            inv.Inv.Selected = slot; yield return ShovelGo(0.5f);
            var grip = UnityEngine.Object.FindAnyObjectByType<LoopGrip>();
            Check22(ShovelTool.InHand && dig.Tool == Dig2Tool.Shovel && !dig.OnBack, "picked on the bar it is in his hands");
            yield return ShovelGo(2.5f);
            Check22(!dig.OnBack && grip && grip.ShovelHandCm >= 0f && grip.ShovelHandCm < 6f, $"left alone for 3 s it stays in his hands; the further palm {(grip ? grip.ShovelHandCm : -1f):0.0} cm from the handle");
            yield return ShovelLook(() => On(hole));
            ShovelStill("held_play", 0f, 0f); ShovelStill("held_side", 2.2f, 1.2f);
            float d0 = T.Ground.SnowDepth(hole.x, hole.z), taken0 = dig.Strikes;
            yield return ShovelLoad(0.35f); ShovelStill("scoop_side", 2.2f, 1.2f);
            yield return ShovelGo(1.2f);
            var cut = dig.LastImpact; float load = dig.Load, d1 = T.Ground.SnowDepth(hole.x, hole.z);
            ShovelStill("loaded_play", 0f, 0f); ShovelStill("loaded_side", 2.2f, 1.2f);
            float hands = grip ? grip.ShovelHandCm : -1f;
            Check22(load > 0.001f && dig.Strikes > taken0 && d1 < d0 - 0.02f, $"a held press digs: snow at the spot {d0 * 100f:0} to {d1 * 100f:0} cm, {load * 1000f:0} litres on the blade, the cut {Flat(cut - hole).magnitude * 100f:0} cm from the crosshair's spot");
            Check22(hands >= 0f && hands < 8f, $"his hands stay on the loaded shovel: {hands:0.0} cm");
            var heap = SnowLane.At(5.7f, 5f); float h0 = T.Ground.SnowDepth(heap.x, heap.z);
            yield return ShovelLook(() => On(heap)); yield return ShovelThrow();
            float h1 = T.Ground.SnowDepth(heap.x, heap.z);
            Check22(dig.Load < 1e-4f && h1 > h0 + 0.02f, $"let go, it lands where he looks: snow there {h0 * 100f:0} to {h1 * 100f:0} cm, the blade empty");

            // ---- snow on a fire ----
            var spot = On(SnowLane.At(4.5f, 5.6f)); stand = SnowLane.At(4.5f, 3.6f);
            var wood = new List<WoodPiece>();
            for (int i = 0; i < 7; i++)
            {
                bool twig = i < 4; var lie = Quaternion.Euler(0f, i * 50f, 0f) * Vector3.forward;
                var at = spot + Vector3.up * (0.04f + i * 0.02f); float half = twig ? 0.25f : 0.35f;
                var p = W.W.MakeOf(twig ? "twig" : "stick", twig ? 1f : 3f, half * 2f, 0.05f, at - lie * half, at + lie * half);
                W.W.Pieces.Add(p); W.PlaceAt(p, at, lie); wood.Add(p);
            }
            T.Player.Teleport(On(stand) + Vector3.up * 0.2f, SnowLane.Yaw); yield return ShovelGo(1f);
            foreach (var p in wood) W.W.Light(p, p.A, false);
            yield return ShovelGo(18f);
            void Count(out int hot, out float kg)
            {
                hot = 0; kg = 0f;
                foreach (var p in wood) foreach (var g in p.S) { if (g.S == SegState.Burning || g.S == SegState.Ember) hot++; kg += g.Kg; }
            }
            // each part still hot: how far its middle stands over the snow, how far it is from the spot, and whether its log lies still
            string Where()
            {
                string s = "";
                foreach (var p in wood) foreach (var g in p.S) if (g.S == SegState.Burning || g.S == SegState.Ember) { var b = W.Bodies?.Of(p); s += $" [{(g.At.y - W.SnowTop(g.At.x, g.At.z)) * 100f:0} cm over, {Flat(g.At - spot).magnitude * 100f:0} cm off, {(b != null && b.Awake ? "loose" : "still")}]"; }
                return s == "" ? "nothing hot" : "hot:" + s;
            }
            Count(out int hot0, out float kg0);
            Check22(hot0 > 0 && kg0 > 0f, $"FORCED a small fire: {hot0} parts hot, {kg0:0.00} kg of wood left");
            ShovelStill("fire_before", 2.2f, 1.4f);
            int throws = 0, hotN = hot0; float kgN = kg0, tf = Time.time;
            while (hotN > 0 && throws < 14)
            {
                // each load from snow he has not dug yet: he walks on round the fire and scoops behind him (from one pit the blade came up empty after the first)
                var way = Quaternion.Euler(0f, SnowLane.Yaw + 180f + throws * 30f + (throws >= 12 ? 15f : 0f), 0f) * Vector3.forward; var from = spot + way * 4f;
                T.Player.Teleport(On(spot + way * 2.3f) + Vector3.up * 0.2f, Quaternion.LookRotation(-way).eulerAngles.y); yield return ShovelGo(0.6f);
                yield return ShovelLook(() => On(from)); float pitWas = T.Ground.SnowDepth(from.x, from.z); yield return ShovelLoad(1.6f); float held = dig.Load;
                yield return ShovelLook(() => On(spot)); int loose = 0; foreach (var p in wood) { var b = W.Bodies?.Of(p); if (b != null && b.Awake) loose++; }
                yield return ShovelThrow();
                throws++; Count(out hotN, out kgN);
                Say($"  throw {throws}: {hotN} parts hot, {kgN:0.00} kg left, snow over the fire's spot {T.Ground.SnowDepth(spot.x, spot.z) * 100f:0} cm; {held * 1000f:0} litres on the blade, from {pitWas * 100f:0} cm of snow, he looked {Flat(dig.AimPoint - spot).magnitude * 100f:0} cm beside it; {loose} logs loose before it; {Where()}");
            }
            float tq = Time.time; while (hotN > 0 && Time.time - tq < 30f) { yield return ShovelGo(1f); Count(out hotN, out kgN); }
            ShovelStill("fire_after", 2.2f, 1.4f);
            Check22(hotN == 0 && kgN > 0f, $"snow thrown on it puts the fire out: {throws} throws, {Time.time - tf:0} s, {kgN:0.00} kg of wood left");
            if (LoopCharcoal.On)
            {
                float was = LoopCharcoal.S.waitS; LoopCharcoal.S.waitS = 2f; int Coals() { int n = 0; foreach (var p in W.W.Pieces) if (p.Kind == CharcoalRule.Kind && Flat(p.Mid - spot).magnitude < 2f) n++; return n; }
                float tc = Time.time; while (Coals() == 0 && Time.time - tc < 40f) yield return ShovelGo(0.5f);
                Check22(Coals() > 0, $"FORCED the charcoal's wait to 2 s: {Coals()} lumps of charcoal where the fire was"); LoopCharcoal.S.waitS = was;
            }

            // ---- the buried box ----
            var ex = UnityEngine.Object.FindAnyObjectByType<Expedition>();
            if (!ex) Say("  BOX: not in this world; not checked");
            else
            {
                var box = ex.BoxAt; Vector3 Out(float a) => On(box + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 1.7f);
                T.Player.Teleport(Out(0f) + Vector3.up * 0.4f, 180f); yield return ShovelGo(1.5f);
                float over0 = ex.SnowOverBoxM; Check22(!ex.Uncovered, $"the box is under the snow: {over0 * 100f:0} cm over it");
                int scoops = 0;
                while (!ex.Uncovered && scoops < 24)
                {
                    if (scoops % 6 == 0) { T.Player.Teleport(Out(scoops * 15f) + Vector3.up * 0.4f, scoops * 15f + 180f); yield return ShovelGo(0.8f); }
                    yield return ShovelLook(() => On(box)); yield return ShovelLoad(1.6f);
                    var me = T.Player.transform; var away = box + (me.position - box).normalized * 1.2f + me.right * 2.4f;
                    yield return ShovelLook(() => On(away)); yield return ShovelThrow(); scoops++;
                }
                ShovelStill("box", 2.2f, 1.6f);
                Check22(ex.Uncovered, $"dug out with the shovel alone: {scoops} loads, snow over it {over0 * 100f:0} to {ex.SnowOverBoxM * 100f:0} cm");
            }

            // ---- put away ----
            inv.Inv.Selected = -1; yield return ShovelGo(0.6f); int sPut = dig.Strikes;
            ShovelTool.GateHold = true; yield return ShovelGo(1f); ShovelTool.GateHold = false;
            Check22(!ShovelTool.InHand && dig.Stowed && dig.Strikes == sPut, "put away: it hangs on his back and a press digs nothing");
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
