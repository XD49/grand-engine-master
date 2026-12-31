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
    // HEATER-2: with gear.heater_2,1 as well it also checks three in it, a fourth swapped with the weakest, and one going out while two stay.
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
            Give(CraftSlice.BenchPays, CraftSlice.BenchCosts);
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
            if (HotCarry.Two) { yield return HeaterMany(inv, H, kind, hot); In5.End(); Time.captureFramerate = 0; yield break; }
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

        // HEATER-2. FORCED: each hot thing, how hot it is, and the age of the one that goes out. The numbers are asked of HotCarry, none is held here
        static IEnumerator HeaterMany(LoopInventory inv, Heater H, HotKind first, HotThing hot)
        {
            Say($"=== HEATER-2: room for {HotCarry.Room} ===");
            HotKind other = null; foreach (var k in HotKind.Read(TableReader.Get("hot_carry"))) if (k.Heat.Known && k.Id != first.Id) other = k;
            Check22(HotCarry.Room == 3 && other != null, $"three places, and a second kind of hot thing ({(other != null ? other.Name : "none")})");
            if (HotCarry.Room != 3 || other == null) yield break;
            double Now() => O.Valley.Ground.PlayTime; float Air() => O.Snow.AirC; float Alone(HotThing t) => HotClock.AloneS(t, Air()) / 60f;
            var fire = inv.GetComponent<GE.Survival.FireScene.WoodFireRig>(); int In() => HotCarry.InHeater.Count;
            bool Holds(HotThing t) { foreach (var x in HotCarry.InHeater) if (x == t) return true; return false; }
            int PlaceOf(HotThing t) { for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Things.Contains(t)) return i; return -1; }
            IEnumerator Put(HotThing t) { if (PlaceOf(t) < 0) inv.Inv.Add(t.Kind.Id, t); inv.Inv.Selected = PlaceOf(t); yield return ShovelGo(0.2f); yield return Tap5(Key.J); yield return ShovelGo(0.2f); }
            HotThing Made(HotKind k, float share) => new HotThing(k, Mathf.Lerp(k.OutC, k.StartC, share), Now());

            yield return ShovelGo(0.2f); Check22(H.RingLit == 0 && H.Ring == 0f, "empty: the ring on its back is dark"); float full0 = HotClock.MostS(HotCarry.Kinds, HotCarry.Room, Air());
            yield return Put(hot); float ring1 = H.Ring, left1 = H.LeftS, warm1 = LoopHot.I.WarmC; string said1 = fire.LastSay;
            Check22(In() == 1 && Holds(hot) && said1.Contains("1 of 3") && said1.Contains("min"), $"the first goes in: '{said1}'");
            var stone = Made(other, 1f); yield return Put(stone); float ring2 = H.Ring, left2 = H.LeftS, warm2 = LoopHot.I.WarmC; string said2 = fire.LastSay;
            Check22(In() == 2 && Holds(stone) && PlaceOf(stone) < 0 && said2.Contains("2 of 3"), $"another kind goes in beside it: '{said2}'");
            var weak = Made(first, 0.4f); yield return Put(weak); float ring3 = H.Ring, left3 = H.LeftS, warm3 = LoopHot.I.WarmC; string said3 = fire.LastSay;
            Check22(In() == 3 && Holds(weak) && said3.Contains("3 of 3"), $"and a third: '{said3}'");
            Check22(left2 > left1 && left3 > left2 && left2 - left1 > left3 - left2, $"each adds time, and less than the one before: {left1 / 60f:0.0}, {left2 / 60f:0.0}, {left3 / 60f:0.0} min");
            Check22(warm2 <= warm1 + 0.01f && warm3 <= warm1 + 0.01f && warm3 > warm1 * 0.9f, $"and none adds warmth: +{warm1:0.00}, +{warm2:0.00}, +{warm3:0.00} C");
            Check22(H.LeftS <= H.FullS && SignLeft() && H.Glow > 0.5f, $"one sign for all of them, {H.LeftS / 60f:0.0} of {H.FullS / 60f:0.0} min; the grille glows {H.Glow:0.00}");
            Check22(ring1 > 0.3f && ring2 > ring1 && ring3 > ring2 && ring3 < 1f && Mathf.Abs(H.Ring - H.LeftS / full0) < 0.02f && Mathf.Abs(H.FullS - full0) < full0 * 0.02f, $"the ring goes up with each, on the sign's own scale: {ring1 * 100f:0}, {ring2 * 100f:0}, {ring3 * 100f:0} % ({H.RingLit} lights)");
            T.Camera.Yaw = T.Player.transform.eulerAngles.y; yield return ShovelGo(1f); ShovelStill("three_play", 0f, 0f); HeaterBehind("three_behind");

            // full: the fourth
            Check22(weak.C > stone.C && Alone(weak) < Alone(stone), $"the weak {first.Name} is hotter ({weak.C:0} C) than the {other.Name} ({stone.C:0} C) and still has less left: {Alone(weak):0.0} against {Alone(stone):0.0} min");
            var fourth = Made(other, 1f); yield return Put(fourth); string said4 = fire.LastSay;
            Check22(In() == 3 && Holds(fourth) && Holds(hot) && Holds(stone) && !Holds(weak) && PlaceOf(weak) >= 0 && PlaceOf(fourth) < 0, $"full: a fourth changes places with the weakest, which is in the pack again: '{said4}'");
            yield return Put(weak); string said4b = fire.LastSay;
            Check22(In() == 3 && Holds(fourth) && Holds(hot) && Holds(stone) && PlaceOf(weak) >= 0 && said4b.Contains("full"), $"full, and the weak one again: it is refused in words and stays in the pack: '{said4b}'");

            // one goes out, two stay
            inv.TakeOne(first.Id); inv.Inv.Selected = -1; HotCarry.TakeOut(fourth); var dying = new HotThing(first, first.OutC + 0.5f, Now() - 60.0); HotCarry.PutIn(dying);
            int cold = inv.Inv.CountOf(first.Cold); yield return ShovelGo(0.6f); string said5 = fire.LastSay;
            Check22(In() == 2 && Holds(hot) && Holds(stone) && inv.Inv.CountOf(first.Cold) == cold + 1 && LoopHot.I.WarmC > 0f && SignLeft(), $"FORCED old: one goes out, its {first.Cold} is in the pack, two stay and the sign stays: '{said5}'");
            Check22(H.LeftS > 60f && H.LeftS <= H.FullS, $"the sign's time goes on with the two: {H.LeftS / 60f:0.0} of {H.FullS / 60f:0.0} min");

            // none chosen: the weakest comes out, until it is empty
            var next = Alone(hot) < Alone(stone) ? hot : stone; yield return Tap5(Key.J); yield return ShovelGo(0.2f); string said6 = fire.LastSay;
            Check22(In() == 1 && !Holds(next) && PlaceOf(next) >= 0, $"J with none chosen: the weakest comes out as hot as it is: '{said6}'");
            inv.Inv.Selected = -1; yield return Tap5(Key.J); yield return ShovelGo(0.2f); string said7 = fire.LastSay;
            Check22(In() == 0 && PlaceOf(hot) >= 0 && PlaceOf(stone) >= 0 && H.Glow == 0f, $"and again: it is empty: '{said7}'");
            yield return ShovelGo(1f); Check22(!SignLeft(), "its sign is gone from the HUD");

            // the end: all its heat till then, and the ring runs to nothing in plain sight. FORCED: it is so far down already
            HotThing Left(float s) { float lo = first.OutC, hi = first.StartC; for (int i = 0; i < 40; i++) { float m = (lo + hi) * 0.5f; if (HotClock.AloneS(new HotThing(first, m, Now()), Air()) < s) lo = m; else hi = m; } return new HotThing(first, hi, Now()); }
            foreach (var k in HotCarry.Kinds) while (inv.Inv.CountOf(k.Id) > 0) inv.TakeOne(k.Id); // none hot in the pack: it would add its own degrees
            int errors = 0; string error1 = ""; void Heard(string what, string where, LogType kind) { if (kind != LogType.Exception && kind != LogType.Error) return; if (errors++ == 0) error1 = what; }
            Application.logMessageReceived += Heard;
            float gives = first.HeaterC; HotCarry.PutIn(Left(HotClockSettings.Live.warnS + 5f)); yield return ShovelGo(1f);
            Check22(!H.RingRed && H.RingLit > 0 && LoopHot.I.WarmC == gives, $"a little over a minute left: {H.RingLit} light, not red, +{LoopHot.I.WarmC:0} C");
            var calm = StripColour(); yield return ShovelGo(6f); var late = StripColour(); Check22(H.RingRed && H.RingLit > 0 && LoopHot.I.WarmC == gives && H.Glow == 1f, $"the last minute: the ring is red, he still gets +{LoopHot.I.WarmC:0} C and the grille is bright"); HeaterBehind("ending_behind");
            HotCarry.Heater = null; HotCarry.PutIn(Left(4f)); yield return ShovelGo(1f); float r1 = H.Ring; bool agree = true; float tw = Time.realtimeSinceStartup;
            while (HotCarry.InHeater.Count > 0 && Time.realtimeSinceStartup - tw < 40f) { if (H.Ring > r1 + 0.0001f || (H.RingLit > 0) != (LoopHot.I.WarmC > 0f)) agree = false; r1 = H.Ring; yield return ShovelGo(0.1f); }
            yield return ShovelGo(0.2f); Check22(agree && r1 < 0.02f && In() == 0 && H.RingLit == 0 && !H.RingRed && LoopHot.I.WarmC == 0f && H.Glow == 0f, "it ends at once: the ring only goes down, and its last light and the warmth go together");

            Application.logMessageReceived -= Heard; Check22(errors == 0, $"no error logged from before the last minute to past the end ({errors}) {error1}");
            HotCarry.PutIn(Left(HotClockSettings.Live.warnS - 5f)); yield return ShovelGo(1f); var again = StripColour(); HotCarry.PutIn(Made(first, 1f)); yield return ShovelGo(1f); var fresh = StripColour();
            Check22(calm.HasValue && late.HasValue && calm.Value != late.Value && again == late && fresh == calm, $"the strip under its sign changes colour as the last minute begins and goes back with a fresh one: {calm}, {late}; {again}, {fresh}");
            while (HotCarry.InHeater.Count > 0) HotCarry.TakeOut(HotCarry.InHeater[0]);

            // FORCED: the night
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 23f)); HotCarry.PutIn(Made(first, 1f)); HotCarry.PutIn(Made(other, 1f)); yield return ShovelGo(2f);
            T.Camera.Yaw = T.Player.transform.eulerAngles.y; yield return ShovelGo(1f); Check22(H.RingLit >= 6, $"night, {O.Clock.Face}: {H.RingLit} lights for a tin and a stone"); ShovelStill("night_play", 0f, 0f); HeaterBehind("night_behind");
        }
        // from right behind him
        static void HeaterBehind(string name)
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var me = T.Player.transform; var at = me.position - me.forward * 2f + Vector3.up * 1.3f;
            cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(me.position + Vector3.up * 1.05f - at)); ShovelStill(name, 0f, 0f); cam.transform.SetPositionAndRotation(p0, r0);
        }
        static Color? StripColour() { foreach (var i in Object.FindObjectsByType<UnityEngine.UI.RawImage>(FindObjectsSortMode.None)) if (i.name == "time" && i.transform.parent.name == GE.Survival.Hud.HudSigns.Heater) return i.color; return null; }
        static bool SignLeft() { var g = Object.FindAnyObjectByType<GE.Survival.Hud.GameHud>(); if (g && g.Top != null) foreach (var s in g.Top.Signs(true)) if (s.name == GE.Survival.Hud.HudSigns.Heater) return true; return false; }
    }
}
