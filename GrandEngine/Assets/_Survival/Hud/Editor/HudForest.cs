using System.Collections;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // FOREST-ITEMS-B in the play world: a tin eaten, berries eaten, the empty tin filled at a fire, its warmth until it is out, a hearth.
    // Needs, as Play starts: -mySwitches <a file with item.eat,1 item.embers_tin,1 item.berry_bush,1 item.hot_stone,1 item.hearth,1 fire.rocks,1 fire.hot_stones,1 play.two_modes,1 grid.frame,1>.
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

        // The same with every switch of FOREST-ITEMS-B off: the switch file has play.two_modes,1 alone
        public static void ForestOff()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("forest_off.txt", RunForestOff());
        }

        // Nothing in his hand: F takes a rock from the ground, a number key picks a bar place, the pack opens and closes. Real key
        // presses. An error in the bag's keys, as in 45279b48a, stops them all, so each line here fails on it
        static IEnumerator ForestEmptyHands(LoopInventory bag, Vector3 he)
        {
            bag.Inv.Selected = -1;
            int before = errors.Count;
            yield return Kept(1);
            Say(errors.Count == before && bag.Inv.Selected < 0, $"empty hands for a second: {errors.Count - before} errors in it, {before} before it");
            var items = Object.FindAnyObjectByType<ItemsRig>();
            var th = items ? items.SetByHand("cobble", Ground(he + Vector3.right * 1.2f), 20f, 950) : null;
            yield return Kept(1);
            if (th) yield return CoalLook(th.transform.position);
            yield return Kept(0.4);
            int had = bag.Inv.CountOf("cobble");
            Log($"   F would act on: {bag.AimNote()}");
            yield return GateInput.Tap(Key.F);
            yield return Kept(1);
            Say(bag.Inv.CountOf("cobble") == had + 1, $"empty hands: F takes the rock ({had} before, {bag.Inv.CountOf("cobble")} now)");
            bag.Inv.Selected = -1;
            yield return GateInput.Tap(GateInput.Digit(1));
            yield return Kept(0.5);
            Say(bag.Inv.Selected == 1, $"empty hands: the key 2 picks the second bar place ({bag.Inv.Selected + 1})");
            bag.Inv.Selected = -1;
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            bool open = bag.PackShown;
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(open && !bag.PackShown, $"empty hands: {LoopModes.PackKeyName} opens the pack and closes it");
            Say(errors.Count == before, $"empty hands: {errors.Count - before} errors in all of it");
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

        static IEnumerator ForestBegin()
        {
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
        }

        static Vector3 forestHe;
        static IEnumerator ForestCalm()
        {
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var he = forestHe = Ground(O.Valley.Player.transform.position + new Vector3(60f, 0f, -30f));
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
        }

        static IEnumerator RunForestOff()
        {
            yield return Play(true);
            yield return ForestBegin();
            Say(!LoopEat.On && !LoopEmbers.On && !LoopHearth.On && !LoopBushes.On && !LoopHotStone.On && !HotCarry.On, "the five switches are off");
            Say(!LoopEat.I && !LoopEmbers.I && !LoopHot.I && !LoopHearth.I && !LoopBushes.I && !LoopHotStone.I, "none of their objects is in the scene");
            Say(LoopBushes.Put("berry_bush", O.Valley.Player.transform.position, 0f, "gate:off", 20f) == null, "with its switch off no bush is made");
            yield return ForestCalm();
            yield return ForestEmptyHands(Object.FindAnyObjectByType<LoopInventory>(), forestHe);
            Say(LoopEmbers.Asked == 0, $"the embers tin's code was reached {LoopEmbers.Asked} times since Play started");
            keepWell = false;
            CursorGate.Driven = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // Seeded stand-in places on the open ground here. The game's own come from the office's placement rows. Real presses of F
        static IEnumerator ForestBush(LoopInventory bag, Vector3 near)
        {
            const float Days = 20f;
            var rng = new System.Random(1);
            var spots = new System.Collections.Generic.List<Vector3>();
            for (int k = 0; k < 3; k++) spots.Add(Ground(near + new Vector3(k * 6f + (float)rng.NextDouble() * 2f, 0f, (float)rng.NextDouble() * 4f)));
            Say(LoopBushes.Put("no_such_bush", spots[0], 0f, "gate:x", Days) == null, "an unknown id makes no bush");
            Say(errors.RemoveAll(e => e.Contains("no_such_bush")) == 1, "and says so in the Console");
            var all = spots.Select((p, k) => LoopBushes.Put("berry_bush", p, (float)rng.NextDouble() * 360f, $"gate:{k}", Days)).ToList();
            Say(all.All(b => b && b.Full), "three bushes stand, all with berries");
            var bush = all[0];
            float snowTop = O.Valley.Ground.SurfaceHeight(bush.transform.position.x, bush.transform.position.z);
            Log($"   the snow is {O.Valley.Ground.SnowDepth(bush.transform.position.x, bush.transform.position.z):0.00} m there; its tips stand {bush.transform.position.y + bush.Kind.TallM - snowTop:0.00} m out of it");
            O.Move.Place(Ground(spots[0] + Vector3.left * 1.2f), 90f);
            yield return Kept(2);
            yield return CoalStill("bush_full", bush.Top, true, true);
            yield return CoalLook(bush.Top);

            // a full pack: every free place filled with something else
            var filled = new System.Collections.Generic.List<int>();
            for (int k = 0; k < bag.Inv.Slots.Length; k++)
            {
                if (!bag.Inv.Slots[k].Empty) continue;
                bag.Inv.Slots[k].Id = "power_cell";
                bag.Inv.Slots[k].Things.Add("power_cell");
                filled.Add(k);
            }
            int had = bag.Inv.CountOf("berries");
            bool room = bag.Inv.HasRoom("berries");
            if (!room)
            {
                yield return GateInput.Tap(Key.F);
                yield return Kept(0.5);
                Say(bush.Full && bag.Inv.CountOf("berries") == had, $"a full pack takes none and the bush keeps them; he said '{Wood.LastSay}'");
            }
            else Say(false, "the pack could not be filled for the check");
            foreach (int k in filled)
            {
                bag.Inv.Slots[k].Things.Clear();
                bag.Inv.Slots[k].Id = null;
            }

            yield return GateInput.Tap(Key.F);
            yield return Kept(0.5);
            Say(!bush.Full && bag.Inv.CountOf("berries") == had + bush.Kind.Count, $"F picks it: {had} berries before, {bag.Inv.CountOf("berries")} now; he said '{Wood.LastSay}'");
            Say(bush && !bush.transform.Find("berries").gameObject.activeSelf, "the bush still stands, bare");
            yield return CoalStill("bush_bare", bush.Top, true, true);
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.5);
            Say(bag.Inv.CountOf("berries") == had + bush.Kind.Count, "F on the bare bush gives nothing");
            Say(all[1].Full && all[2].Full, "the other two keep theirs");

            // its square goes and comes back
            LoopBushes.TakeAway(bush);
            yield return null;
            bush = LoopBushes.Put("berry_bush", spots[0], 0f, "gate:0", Days);
            Say(bush && !bush.Full, "made again by the same placed id it is still bare");
            double day = DayClock.CycleS(O.DaySettings.clock);
            O.Valley.Ground.PlayTime += 19.0 * day;
            yield return null;
            yield return null;
            Say(!bush.Full, "19 game days on it is bare");
            O.Valley.Ground.PlayTime += 1.0 * day;
            yield return null;
            yield return null;
            Say(bush.Full, "20 game days on the berries are back");
            LoopBushes.TakeAway(bush);
            LoopBushes.TakeAway(all[1]);
            LoopBushes.TakeAway(all[2]);
        }

        // A hand rock beside a fire, taken cold, then taken hot. FORCED: the fire's heat is given to it in one step of game time
        static IEnumerator ForestHotStone(LoopInventory bag, Vector3 near)
        {
            var at = Ground(near);
            var items = Object.FindAnyObjectByType<ItemsRig>();
            O.Move.Place(Ground(at + Vector3.left * 2f), 90f);
            yield return Kept(2);
            CoalLogs(at, 4);
            var th = items.SetByHand("cobble", Ground(at + Vector3.left * 0.75f), 0f, 960);
            int hot0 = bag.Inv.CountOf("hot_stone");
            int cold0 = bag.Inv.CountOf("cobble");
            yield return Kept(120);
            float air = O.Snow.AirC;
            float c = LoopHotStone.LyingC(th, air);
            Log($"   after two minutes the stone is {c:0} C in {air:0} C air; {HotStones.Warm} warm");
            Say(c > air + 5f, "the fire warms it");
            object lay = string.IsNullOrEmpty(th.Key) ? th : (object)th.Key;
            // FORCED: a quarter of an hour by the fire in one go
            HotStones.Put(lay, th.transform.position, 300f, 2f, air, O.Valley.Ground.PlayTime, th);
            yield return null;
            c = LoopHotStone.LyingC(th, O.Snow.AirC);
            Say(c > 200f, $"it is hot enough to take hot: {c:0} C (forced)");
            yield return CoalLook(th.transform.position);
            Log($"   F would act on: {bag.AimNote()}");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.6);
            Say(HotStones.C(lay, O.Snow.AirC) <= O.Snow.AirC + 0.01f, "the empty place it lay at is cold");
            Say(bag.Inv.CountOf("hot_stone") == hot0 + 1 && bag.Inv.CountOf("cobble") == cold0, $"F takes it hot; he said '{Wood.LastSay}'");
            var hot = bag.Inv.Slots.SelectMany(s => s.Things).OfType<HotThing>().FirstOrDefault(t => t.Kind.Id == "hot_stone");
            if (hot == null) yield break;
            Say(hot.FirstC <= hot.Kind.StartC && Mathf.Abs(hot.FirstC - Mathf.Min(c, hot.Kind.StartC)) < 15f, $"it came at {hot.FirstC:0} C; it lay at {c:0} C and {hot.Kind.StartC:0} C is the most");
            O.Move.Place(Ground(near + new Vector3(-40f, 0f, 0f)), 90f);
            yield return Kept(4);
            float says = LoopHot.I.WarmC;
            Say(says > 0.05f, $"away from the fire it gives him {says:0.0} C from the pack");
            HotCarry.Heater = hot;
            bag.Inv.Remove(hot);
            yield return null;
            yield return null;
            Say(LoopHot.I.WarmC > says * 1.8f, $"in the heater's place it gives {LoopHot.I.WarmC:0.0} C");
            HotCarry.Heater = null;
            bag.Inv.Add("hot_stone", hot);
            // set down it is a hand rock as hot as it was, and F takes it hot again
            bag.Inv.Selected = System.Array.FindIndex(bag.Inv.Slots, s => s.Id == "hot_stone");
            int down = bag.StonesDown;
            yield return GateInput.Tap(Key.Q);
            yield return Kept(0.4);
            float laidC = bag.LastStone ? LoopHotStone.LyingC(bag.LastStone, O.Snow.AirC) : 0f;
            Say(bag.StonesDown == down + 1 && bag.Inv.CountOf("hot_stone") == hot0 && bag.Inv.CountOf("cobble") == cold0, $"Q sets it down; he said '{Wood.LastSay}'");
            Say(Mathf.Abs(laidC - hot.C) < 3f, $"it lies there at {laidC:0} C; it left the hand at {hot.C:0} C");
            if (!bag.LastStone) yield break;
            // under the row's cold line F gives an ordinary one
            bool stillHot = laidC > hot.Kind.OutC + 1f;
            yield return CoalLook(bag.LastStone.transform.position);
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.6);
            Say(bag.Inv.CountOf(stillHot ? "hot_stone" : "cobble") == (stillHot ? hot0 : cold0) + 1, $"F takes it up again, {(stillHot ? "hot" : "cold")}; he said '{Wood.LastSay}'");
            O.Valley.Ground.PlayTime += 4 * 3600;
            yield return null;
            yield return null;
            Say(bag.Inv.CountOf("hot_stone") == hot0 && bag.Inv.CountOf("cobble") == cold0 + 1, $"four hours on it is an ordinary hand rock; he said '{Wood.LastSay}'");
            bag.Inv.Selected = -1;
        }

        static IEnumerator RunForest()
        {
            yield return Play(true);
            yield return ForestBegin();
            Say(LoopEat.I && LoopEmbers.I && LoopHot.I && LoopHearth.I, "the four objects are in the scene (the switches are on)");
            Say(FireRocks.On && HotStones.On, "fire.rocks and fire.hot_stones are on");
            // the hearth is paid through the build system's one place for costs, which is shut without it
            Say(GridBuild.FrameOn && GridBuild.Live, "grid.frame is on and the builder is in the world");
            if (!LoopEat.I || !LoopEmbers.I || !LoopHot.I || !LoopHearth.I) yield break;
            yield return ForestCalm();
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var he = forestHe;

            // 0. nothing in his hand, as the game starts
            yield return ForestEmptyHands(bag, he);
            Say(LoopEmbers.Asked > 0, $"the embers tin was asked about F {LoopEmbers.Asked} times");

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
            if (FPick.On)
            {
                // LOOK-AT-1: once more with the real key, not the gate's hold
                bool handed = ForestHand(bag, "empty_tin");
                yield return CoalLook(at + Vector3.up * 0.1f);
                yield return Kept(0.3);
                bool outlined = FPick.What is FirePits.Pit && FPick.By == LoopEmbers.I; int filled = LoopEmbers.I.Filled;
                yield return GateInput.HoldFor(UnityEngine.InputSystem.Key.F, LoopEmbers.S.fillS + 1f);
                Say(handed && outlined && LoopEmbers.I.Filled == filled + 1, $"look.aim_outline on: the pit is the arbiter's pick ({outlined}; it has '{FPick.What}' for {FPick.By}) and the real F held on it fills a second tin ({LoopEmbers.I.Filled - filled}); he said '{Wood.LastSay}'");
            }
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
                float times = HotCarry.Two ? tin.Kind.HeaterC / tin.Kind.PackC : 2f;
                Say(Mathf.Abs(LoopHot.I.WarmC - times * says) < 0.2f, $"in the heater's place it gives {LoopHot.I.WarmC:0.0} C");
                HotCarry.Heater = null;
                bag.Inv.Add("embers_tin", tin);
                // two hours in one step
                int empty = bag.Inv.CountOf("empty_tin");
                O.Valley.Ground.PlayTime += 7200;
                yield return null;
                yield return null;
                Say(LoopHot.I.WentOut == 1 && bag.Inv.CountOf("embers_tin") == 0 && bag.Inv.CountOf("empty_tin") == empty + 1 && LoopHot.I.WarmC == 0f, $"two hours on it is an empty tin again; he said '{Wood.LastSay}'");
            }

            // 4. the berry bushes and the hot stone, when their switches are on as well
            if (LoopBushes.I) yield return ForestBush(bag, he + new Vector3(0f, 0f, 25f));
            if (LoopHotStone.I) yield return ForestHotStone(bag, he + new Vector3(0f, 0f, -25f));

            // 5. the hearth, set by the gate at a new fire
            var hearthAt = Ground(he + new Vector3(20f, 0f, 0f));
            O.Move.Place(Ground(hearthAt + Vector3.left * 2f), 90f);
            yield return Kept(3);
            CoalLogs(hearthAt, 4);
            yield return Kept(4);
            yield return CoalLook(hearthAt + Vector3.up * 0.1f);
            // half of it in his pack, the other half lying behind him: the row's pay takes the pack first, then what lies near
            float eachKg = GridBuild.KgOfOne(LoopHearth.RockId);
            int needs = Mathf.CeilToInt(LoopHearth.I.NeedKg / eachKg - 0.001f);
            while (bag.Inv.CountOf(LoopHearth.RockId) > 0) bag.TakeOne(LoopHearth.RockId);
            var ground = Object.FindAnyObjectByType<ItemsRig>();
            var behind = hearthAt + Vector3.left * 3f;
            int lay0 = ground.CountNear(new Vector2(behind.x, behind.z), LoopHearth.RockId, 1.5f);
            for (int k = 0; k < needs / 2; k++) bag.Inv.Add(LoopHearth.RockId, LoopHearth.RockId);
            for (int k = needs / 2; k < needs - 1; k++) LayRock(k);
            void LayRock(int k) => ground.SetByHand(LoopHearth.RockId, Ground(behind + new Vector3(0.25f * (k % 3), 0f, 0.25f * (k % 5) - 0.5f)), 0f, 970 + k);
            yield return Kept(0.5);
            int free = Mathf.RoundToInt(HaulStock.KgNear("rock", O.Valley.Player.transform.position, HammerSettings.Live.nearM) / eachKg) - (needs - 1 - needs / 2);
            if (free == 0)
            {
                Say(LoopHearth.I.Build(out string shortWhy) == null && bag.Inv.CountOf(LoopHearth.RockId) == needs / 2, $"one rock short, nothing is taken; he is told '{shortWhy}'");
            }
            else Log($"   {free} rocks of the land lie near him too: the one-rock-short check is left out");
            LayRock(needs - 1);
            yield return Kept(0.5);
            int placed = 0;
            int gone = 0;
            System.Action<string, Vector3, float> onPlaced = (id, at, yaw) => placed += id == LoopHearth.PieceId ? 1 : 0;
            System.Action<string, Vector3> onGone = (id, at) => gone += id == LoopHearth.PieceId ? 1 : 0;
            BuildExtras.Placed += onPlaced;
            BuildExtras.Gone += onGone;
            var h = LoopHearth.I.Build(out string why);
            Say(h != null, $"built at the fire he aims at ({why})");
            if (h != null)
            {
                int lies = ground.CountNear(new Vector2(behind.x, behind.z), LoopHearth.RockId, 1.5f) - lay0;
                Say(bag.Inv.CountOf(LoopHearth.RockId) == 0 && (free > 0 || lies == 0), $"the pack first ({bag.Inv.CountOf(LoopHearth.RockId)} left in it), then what lies near ({lies} left)");
                Say(h.PaidKg >= LoopHearth.I.NeedKg - 0.01f && h.PaidKg < LoopHearth.I.NeedKg + eachKg + 0.5f, $"it took {h.PaidKg:0.0} kg for {LoopHearth.I.NeedKg:0} kg; {h.Stones.Count} stones, ring {h.R:0.00} m");
                yield return Kept(60);
                float air = O.Snow.AirC;
                float c = h.Stones.Average(s => HotStones.C(s.Key, air));
                Say(c > air + 5f, $"after a minute its stones are {c:0} C in {air:0} C air");
                yield return CoalStill("hearth", h.At, true);
                int back = bag.Inv.CountOf(LoopHearth.RockId);
                Say(LoopHearth.I.TakeBack(h, out why) && bag.Inv.CountOf(LoopHearth.RockId) == back + HearthRule.Back(h.PaidKg, eachKg), $"taken down, the rocks are back ({why})");
            }
            BuildExtras.Placed -= onPlaced;
            BuildExtras.Gone -= onGone;
            Say(placed == 1 && gone == 1, $"it said it stands {placed} time and that it is gone {gone} time");
            keepWell = false;
            CursorGate.Driven = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
