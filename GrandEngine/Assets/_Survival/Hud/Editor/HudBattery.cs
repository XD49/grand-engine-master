using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Rig;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // BATTERY-BAR-1 in the play world. Needs both switches on as Play starts: -mySwitches <a file with gear.head_lamp,1 and hud.battery_bar,1>.
    // Pictures go to GE_BATTERY_OUT, outside git. FORCED: the charge is set, the cells and the spare lamp are put in the pack, noon and clear.
    public static partial class HudGate
    {
        public static void Battery()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("battery_bar.txt", RunBattery());
        }

        static IEnumerator BatteryStill(string name)
        {
            yield return Shot();
            string to = System.Environment.GetEnvironmentVariable("GE_BATTERY_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
        }

        static IEnumerator RunBattery()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            H = Object.FindAnyObjectByType<GameHud>();
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(8);
            keepWell = true;
            var lamp = HeadLamp.I;
            Say(lamp && HudBatteries.On, "gear.head_lamp and hud.battery_bar are on as Play starts");
            if (!lamp || !HudBatteries.On) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);

            var inv = bag.Inv;
            bag.PackShown = true;
            yield return Kept(1);
            Say(H.Batteries.DrawnWorn(0) < 0f && HudBatteries.WornAt.Count == 0, "no lamp on his head: no worn place");
            // worn first, or the spare would go on his head
            lamp.Wear();
            int cellInBar = Lay(inv, CellPower.PowerCell, 1, 0);
            int cellsInPack = Lay(inv, CellPower.PowerCell, 3, inv.BarSlots);
            int lampInPack = Lay(inv, HeadLamp.ThingId, 1, inv.BarSlots);
            Say(cellInBar >= 0 && cellsInPack >= 0 && lampInPack >= 0, $"one cell in place {cellInBar + 1}, three in place {cellsInPack + 1}, a spare lamp in place {lampInPack + 1}");
            if (cellInBar < 0 || cellsInPack < 0 || lampInPack < 0) yield break;

            foreach (var (name, share) in new[] { ("full", 1f), ("half", 0.5f), ("nearly_empty", 0.08f), ("empty", 0f) })
            {
                lamp.Wear(new CellPower.Kept { kind = CellPower.PowerCell, charge = share * CellPower.ChargeOf(CellPower.PowerCell) });
                yield return Kept(0.5);
                float got = H.Batteries.DrawnWorn(0);
                Say(Mathf.Abs(got - share) < 0.01f, $"worn, {name}: the bar is {got:0.00} long, the charge is {share:0.00}");
                yield return BatteryStill("worn_" + name);
            }
            Say(H.Batteries.Drawn(cellInBar) == 1f && H.Batteries.Drawn(cellsInPack) == 1f, "loose cells: full bars in the bar and in the pack");
            Say(H.Batteries.Drawn(lampInPack) == 0f, "the spare lamp: an empty bar");
            int more = Enumerable.Range(0, inv.Size).Count(i => H.Batteries.Drawn(i) >= 0f && inv.Slots[i].Id != CellPower.PowerCell && inv.Slots[i].Id != HeadLamp.ThingId);
            Say(more == 0, $"things without a battery that have a bar: {more}");
            var at = HudBatteries.WornAt[0];
            Say(!at.Overlaps(H.Pack.PlateRect) && at.xMax < Screen.width, $"the worn place is at {at}, beside the pack at {H.Pack.PlateRect}");
            var mid = new Vector2(at.center.x, Screen.height - at.center.y);
            Say(HudBatteries.Over(mid) && !HudBatteries.Over(new Vector2(5f, 5f)), "a click on the worn place is known as one, so nothing picked is dropped there");

            // the light burns: the bar follows
            lamp.Wear(new CellPower.Kept { kind = CellPower.PowerCell, charge = 50f });
            lamp.Click();
            float was = lamp.Power.Share;
            yield return Kept(10);
            Say(lamp.Power.Share < was && Mathf.Abs(H.Batteries.DrawnWorn(0) - lamp.Power.Share) < 0.01f, $"ten seconds of light: {was:0.0000} to {lamp.Power.Share:0.0000}, the bar {H.Batteries.DrawnWorn(0):0.0000}");

            bag.PackShown = false;
            yield return Kept(0.5);
            Say(H.Batteries.DrawnWorn(0) < 0f && H.Batteries.Drawn(cellInBar) == 1f && H.Batteries.Drawn(cellsInPack) < 0f, "pack closed: only the bar's own places keep theirs");
            yield return BatteryStill("pack_closed");
            HudBatteries.On = false;
            bag.PackShown = true;
            yield return Kept(0.5);
            Say(Enumerable.Range(0, inv.Size).All(i => H.Batteries.Drawn(i) < 0f) && H.Batteries.DrawnWorn(0) < 0f && HudBatteries.WornAt.Count == 0, "switch off: nothing of it is drawn");
            yield return BatteryStill("switch_off");
            HudBatteries.On = true;
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // n of a thing into the first empty place from there on; -1: none is empty
        static int Lay(GE.Survival.Inventory.Inventory inv, string id, int n, int from)
        {
            for (int i = from; i < inv.Size; i++)
            {
                if (!inv.Slots[i].Empty) continue;
                // Add bumps the version the views redraw on, so the thing goes in by it and changes places
                int to = inv.Add(id, id);
                if (to < 0) return -1;
                if (to != i)
                {
                    var t = inv.TakeFrom(to);
                    inv.Slots[i].Id = id;
                    inv.Slots[i].Things.Add(t);
                }
                for (int k = 1; k < n; k++) inv.Slots[i].Things.Add(id);
                return i;
            }
            return -1;
        }
    }
}
