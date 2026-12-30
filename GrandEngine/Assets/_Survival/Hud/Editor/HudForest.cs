using System.Collections;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // FOREST-ITEMS-B in the play world: a tin eaten, berries eaten, the empty tin filled at a fire, its warmth until it is out, a hearth.
    // Needs, as Play starts: -mySwitches <a file with item.eat,1 item.embers_tin,1 item.hearth,1 fire.rocks,1 fire.hot_stones,1 play.two_modes,1>.
    // FORCED: the things are put in his pack, the fire is lit, the clicks and the held F are the objects' own test calls, he is kept well
    public static partial class HudGate
    {
        public static void Forest()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("forest.txt", RunForest());
        }

        // the thing alone in a bar place, and that place in his hand
        static bool ForestHand(LoopInventory bag, string id)
        {
            if (bag.Inv.CountOf(id) == 0) bag.Inv.Add(id, id);
            int at = System.Array.FindIndex(bag.Inv.Slots, s => s.Id == id);
            if (at < 0 || at >= bag.Inv.BarSlots) return false;
            bag.Inv.Selected = at;
            return true;
        }

        static IEnumerator ForestEat(LoopInventory bag, string id, string leaves)
        {
            var eat = LoopEat.I;
            Say(ForestHand(bag, id), $"{id} is in a bar place and in his hand");
            int had = bag.Inv.CountOf(id);
            int left0 = leaves == null ? 0 : bag.Inv.CountOf(leaves);
            int ate = eat.Eaten;
            yield return Kept(1);
            Say(eat.InHand >= 0, $"{id} counts as food in the hand");
            eat.Press();
            yield return Kept(LoopEat.S.eatS + 1f);
            Say(eat.Eaten == ate + 1 && bag.Inv.CountOf(id) == had - 1, $"{id} is eaten: {had} before, {bag.Inv.CountOf(id)} now; he said '{Wood.LastSay}'");
            if (leaves != null) Say(bag.Inv.CountOf(leaves) == left0 + 1, $"it leaves one {leaves}");
            Say(eat.Rules.Fed, $"he is fed for {eat.Rules.Left:0} s more");
        }

        static IEnumerator RunForest()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            CursorGate.Driven = true;
            GateInput.Begin();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(8);
            Say(LoopEat.I && LoopEmbers.I && LoopHot.I && LoopHearth.I, "the four objects are in the scene (the switches are on)");
            Say(FireRocks.On && HotStones.On, "fire.rocks and fire.hot_stones are on");
            if (!LoopEat.I || !LoopEmbers.I || !LoopHot.I || !LoopHearth.I) yield break;
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var he = Ground(O.Valley.Player.transform.position + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            yield return Kept(4);
            // room on the bar
            foreach (var s in bag.Inv.Slots.Take(4))
            {
                s.Things.Clear();
                s.Id = null;
            }

            // 0. nothing in his hand, as the game starts: the bag still asks about F every frame
            bag.Inv.Selected = -1;
            int before = errors.Count;
            yield return Kept(1);
            Say(errors.Count == 0 && LoopInventory.FClaimed != null && !LoopInventory.FClaimed(), $"empty hands: F stays the bag's, {before} errors before this and {errors.Count - before} in it");

            // 1. eating
            yield return ForestEat(bag, "tin", "empty_tin");
            yield return ForestEat(bag, "berries", null);

            // 2. the tin filled at a fire
            var at = Ground(he + Vector3.right * 1.3f);
            CoalLogs(at, 3);
            yield return Kept(5);
            Say(ForestHand(bag, "empty_tin"), "the empty tin is in his hand");
            yield return CoalLook(at + Vector3.up * 0.1f);
            Log($"   the view is {coalOff:0.0} deg off the fire; pits {Wood.W.Pits.Pits.Count(p => p.Live)} live");
            LoopEmbers.I.Hold(true);
            yield return Kept(LoopEmbers.S.fillS + 1f);
            LoopEmbers.I.Hold(false);
            Say(LoopEmbers.I.Filled == 1 && bag.Inv.CountOf("embers_tin") == 1, $"F held on the fire fills it; he said '{Wood.LastSay}'");
            HotThing tin = bag.Inv.Slots.SelectMany(s => s.Things).OfType<HotThing>().FirstOrDefault();

            // 3. its warmth, away from the fire
            O.Move.Place(Ground(he + new Vector3(-40f, 0f, 0f)), 90f);
            yield return Kept(4);
            if (tin != null)
            {
                float with = Cold.FeltNow;
                float says = LoopHot.I.WarmC;
                int slot = System.Array.FindIndex(bag.Inv.Slots, s => s.Things.Contains(tin));
                bag.Inv.TakeFrom(slot);
                yield return null;
                yield return null;
                float without = Cold.FeltNow;
                Say(says > 0.3f && Mathf.Abs(with - without - says) < 0.5f, $"he feels {with:0.0} C with it, {without:0.0} C without; the tin at {tin.C:0} C should give {says:0.0}");
                HotCarry.Heater = tin;
                yield return null;
                yield return null;
                Say(Mathf.Abs(LoopHot.I.WarmC - 2f * says) < 0.2f, $"in the heater's place it gives {LoopHot.I.WarmC:0.0} C");
                HotCarry.Heater = null;
                bag.Inv.Add("embers_tin", tin);
                // two hours in one step
                int empty = bag.Inv.CountOf("empty_tin");
                O.Valley.Ground.PlayTime += 7200;
                yield return null;
                yield return null;
                Say(LoopHot.I.WentOut == 1 && bag.Inv.CountOf("embers_tin") == 0 && bag.Inv.CountOf("empty_tin") == empty + 1 && LoopHot.I.WarmC == 0f, $"two hours on it is an empty tin again; he said '{Wood.LastSay}'");
            }

            // 4. the hearth, set by the gate at a new fire
            var hearthAt = Ground(he + new Vector3(20f, 0f, 0f));
            O.Move.Place(Ground(hearthAt + Vector3.left * 2f), 90f);
            yield return Kept(3);
            CoalLogs(hearthAt, 4);
            yield return Kept(4);
            yield return CoalLook(hearthAt + Vector3.up * 0.1f);
            for (int k = 0; k < LoopHearth.I.Need; k++) bag.Inv.Add(LoopHearth.RockId, LoopHearth.RockId);
            int rocks = bag.Inv.CountOf(LoopHearth.RockId);
            var h = LoopHearth.I.Build(out string why);
            Say(h != null, $"built at the fire he aims at ({why})");
            if (h != null)
            {
                Say(rocks - bag.Inv.CountOf(LoopHearth.RockId) == LoopHearth.I.Need, $"it took {rocks - bag.Inv.CountOf(LoopHearth.RockId)} cobbles for {LoopHearth.S.kg:0} kg; {h.Stones.Count} stones, ring {h.R:0.00} m");
                yield return Kept(60);
                float air = O.Snow.AirC;
                float c = h.Stones.Average(s => HotStones.C(s.Key, air));
                Say(c > air + 5f, $"after a minute its stones are {c:0} C in {air:0} C air");
                yield return CoalStill("hearth", h.At, true);
                int back = bag.Inv.CountOf(LoopHearth.RockId);
                Say(LoopHearth.I.TakeBack(h, out why) && bag.Inv.CountOf(LoopHearth.RockId) == back + h.Paid, $"taken down, the rocks are back ({why})");
            }
            keepWell = false;
            CursorGate.Driven = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
