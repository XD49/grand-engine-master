using System.Collections;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOREST-ITEMS-A 4 (Coder 5): the heater. -cw31 -cw38 -cwHeater -cwSeed 1, with gear.heater,1 and craft.slice,1 in the -mySwitches file.
    // With gear.heater at 0 it only checks that nothing of it exists. FORCED and said in the lines: day, calm, no machines, the parts and the hot
    // tin in his pack, his place, the bench, the tin's age.
    public static partial class CwProbe
    {
        static bool CwHeater => Arg("-cwHeater");

        static IEnumerator HeaterRun()
        {
            var r = CrashWatchRig.I; shovelStills = "heater-1";
            bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.heater", out var sw) && sw > 0.5f;
            Say($"=== HEATER-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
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
                if (!inv) inv = Object.FindAnyObjectByType<LoopInventory>();
            }
            var cs = CraftSlice.I;
            Check22(inv && cs, "the pack and the bench's list are there");
            if (!inv || !cs) { In5.End(); yield break; }
            void Give(string id, int n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); }
            int Has(string id) => inv.Inv.CountOf(id);
            int SlotOf(string id) { for (int i = 0; i < inv.Inv.Size; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == id) return i; return -1; }
            bool SignOn() { var g = Object.FindAnyObjectByType<GE.Survival.Hud.GameHud>(); if (g && g.Top != null) foreach (var s in g.Top.Signs(true)) if (s.name == GE.Survival.Hud.HudSigns.Heater) return true; return false; }
            yield return ShovelGo(1f);
            if (!want)
            {
                Give("heater", 1); yield return ShovelGo(0.5f); yield return Tap5(Key.J); yield return ShovelGo(0.3f);
                Check22(!Heater.I && (LoopHot.I ? HotCarry.On && LoopHot.I.WarmC == 0f : !HotCarry.On) && !SignOn() && HotCarry.Heater == null && Has("heater") == 1 && !GameObject.Find("Heater"), "off: FORCED a heater in his pack, nothing is worn, no heat is counted, and J does nothing");
                In5.End(); Time.captureFramerate = 0; yield break;
            }
            var H = Heater.I;
            Check22(H && !H.Worn, "on: he wakes without a heater");
            if (!H) { In5.End(); yield break; }

            // ---- the bench ----
            const string M = CraftSlice.Metal; var S = HeaterSettings.Live;
            Give(M, r.S.craftBenchMetal);
            for (int a = 0; a < 12 && !cs.BenchBuilt; a++)
            {
                var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z);
                O.Move.Place(at, a * 30f + 180f); yield return ShovelGo(0.4f);
                inv.ByHand(1); yield return ShovelGo(0.4f);
            }
            Check22(cs.BenchBuilt, "FORCED metal and a place beside its spot: the bench stands");
            while (Has(M) > 0) inv.TakeOne(M);
            Give("plate", (int)S.costPlate); Give("wire", (int)S.costWire); Give("moving_part", (int)S.costMoving - 1); Give("chip", (int)S.costChip);
            cs.OpenList(); yield return ShovelGo(0.4f);
            yield return Click5(cs.MakeAtRow(3)); yield return ShovelGo(0.3f);
            Check22(!H.Worn && Has("chip") == (int)S.costChip, "one moving part short: it is refused and nothing is taken");
            Give("moving_part", 1);
            yield return Click5(cs.MakeAtRow(3)); yield return ShovelGo(0.3f); cs.CloseList();
            Check22(H.Worn && Has("plate") + Has("wire") + Has("moving_part") + Has("chip") == 0, $"made from {S.costPlate} plate, {S.costWire} wire, {S.costMoving} moving parts, {S.costChip} chip, and worn at once");

            // ---- the warmth, away from the wreck's fires ----
            var me = T.Player.transform; var open = me.position + Flat(me.position - cs.BenchAt).normalized * 40f; open.y = r.GroundY(open.x, open.z);
            O.Move.Place(open, 0f); T.Camera.Yaw = 0f; yield return ShovelGo(1f);
            yield return Tap5(Key.J); yield return ShovelGo(0.3f);
            Check22(HotCarry.Heater == null && LoopHot.I && LoopHot.I.WarmC == 0f && !SignOn(), "empty: J puts nothing in, it gives no warmth and the HUD has no sign for it");
            HotKind kind = null; foreach (var k in HotKind.Read(TableReader.Get("hot_carry"))) if (k.Heat.Known) { kind = k; break; }
            Check22(kind != null, "hot_carry.csv has a hot thing with known heat");
            if (kind == null) { In5.End(); yield break; }
            double Now() => O.Valley.Ground.PlayTime;
            var hot = new HotThing(kind, kind.StartC, Now()); inv.Inv.Add(kind.Id, hot); yield return ShovelGo(0.3f);
            float pack = LoopHot.I.WarmC, feltPack = O.Snow.ExtraHeat(me.position + Vector3.up * 1.2f);
            inv.Inv.Selected = SlotOf(kind.Id); yield return ShovelGo(0.2f); yield return Tap5(Key.J); yield return ShovelGo(0.3f);
            float worn = LoopHot.I.WarmC, feltWorn = O.Snow.ExtraHeat(me.position + Vector3.up * 1.2f);
            Check22(HotCarry.Heater == hot && Has(kind.Id) == 0, $"J puts the {kind.Name} in, out of the pack");
            Check22(pack > 0.1f && worn > pack * 1.5f, $"warmer than from the pack: +{pack:0.0} C there, +{worn:0.0} C in the heater");
            Check22(feltWorn - feltPack > (worn - pack) * 0.7f, $"and it reaches what he feels: +{feltPack:0.0} to +{feltWorn:0.0} C");
            Say($"  it lasts {H.LeftS / 60f:0.0} of {H.FullS / 60f:0.0} minutes in this air ({O.Snow.AirC:0} C)");
            yield return ShovelGo(1f); Check22(H.LeftS > 60f && H.LeftS <= H.FullS && SignOn(), "the HUD draws its sign, with the time left");
            ShovelStill("hot_play", 0f, 0f); ShovelStill("hot_side", 1.6f, 1.2f);

            // ---- out and in by J ----
            inv.Inv.Selected = -1; yield return ShovelGo(0.2f); yield return Tap5(Key.J); yield return ShovelGo(0.3f);
            Check22(HotCarry.Heater == null && Has(kind.Id) == 1 && hot.C > kind.StartC - 60f, $"J with empty hands takes it out again, still {hot.C:0} C");
            var old = new HotThing(kind, kind.OutC + 40f, Now()); HotCarry.Heater = old;
            inv.Inv.Selected = SlotOf(kind.Id); yield return ShovelGo(0.2f); yield return Tap5(Key.J); yield return ShovelGo(0.3f);
            Check22(HotCarry.Heater == hot && Has(kind.Id) == 1, "a fresh one changes places with an old one");
            while (Has(kind.Id) > 0) inv.TakeOne(kind.Id); inv.Inv.Selected = -1;

            // ---- it goes out ----
            int cold = Has(kind.Cold); HotCarry.Heater = new HotThing(kind, kind.OutC + 0.5f, Now() - 60.0); yield return ShovelGo(0.5f);
            yield return ShovelGo(1f); Check22(!SignOn(), "its sign is gone from the HUD");
            Check22(HotCarry.Heater == null && Has(kind.Cold) == cold + 1 && LoopHot.I.WarmC == 0f && H.Worn, $"FORCED old: it goes out, the {kind.Cold} is back in the pack, no warmth is left, and the heater is whole");
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
