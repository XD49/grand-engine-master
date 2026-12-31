using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // HEATER-2: does a player get a stone hot, and is the end told. No temperature is forced. Needs, as Play starts, the switches of
    // HudGate.Forest and gear.heater,1 gear.heater_2,1.
    // FORCED: the fires are lit, the rocks are put in his pack, he is set down beside each fire and kept well. The stone is laid with Q, looking
    // into the fire, and taken with F: real keys. The clock is moved on once, for the end of the heater
    public static partial class HudGate
    {
        public static void HotStone()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("hot_stone.txt", RunHotStone(false));
        }

        // the small fire alone, where the logs lie closest to the stone: about 7 minutes, to be started several times over
        public static void HotStoneSmall()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("hot_stone_small.txt", RunHotStone(true));
        }

        sealed class StoneTry
        {
            public string Name;
            public Vector3 Fire;
            public ItemThing Laid, Beside;
            public float LaidS, FullS = -1f;
            public int Told;
        }
        static readonly int[] stoneMinutes = { 1, 2, 4, 6 };

        static IEnumerator RunHotStone(bool small)
        {
            yield return Play(true);
            yield return ForestBegin();
            Say(HotCarry.Two && HotStones.On && LoopHotStone.I && LoopHot.I, "gear.heater_2, fire.hot_stones and item.hot_stone are on");
            if (!HotCarry.Two || !LoopHotStone.I || !LoopHot.I) yield break;
            yield return ForestCalm();
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var items = Object.FindAnyObjectByType<ItemsRig>();
            float full = HotCarry.Kinds.First(k => k.Id == "hot_stone").StartC;
            var tries = new List<StoneTry>();
            var sizes = small ? new[] { ("small", 2) } : new[] { ("small", 2), ("middle", 4), ("big", 6) };
            for (int n = 0; n < sizes.Length; n++)
            {
                var t = new StoneTry { Name = sizes[n].Item1, Fire = Ground(forestHe + new Vector3(0f, 0f, 10f * n)) };
                tries.Add(t);
                O.Move.Place(Ground(t.Fire + Vector3.left * 1.6f), 90f);
                yield return Kept(1);
                CoalLogs(t.Fire, sizes[n].Item2);
                yield return Kept(4);
                Say(ForestHand(bag, "cobble"), $"{t.Name} fire: a rock is in his hand");
                yield return CoalLook(t.Fire + Vector3.up * 0.05f);
                int down = bag.StonesDown;
                yield return GateInput.Tap(Key.Q);
                yield return Kept(0.4);
                if (bag.StonesDown == down || !bag.LastStone)
                {
                    Say(false, $"{t.Name} fire: Q laid no rock; he said '{Wood.LastSay}'");
                    continue;
                }
                t.Laid = bag.LastStone;
                t.LaidS = Wood.SceneS;
                t.Beside = items.SetByHand("cobble", Ground(t.Fire + Vector3.forward * 0.62f), 0f, 980 + n);
                bag.Inv.Selected = -1;
                yield return CoalLook(t.Laid.transform.position);
                HotStones.Source(Wood.W, t.Laid.transform.position, out float source, out float seen);
                Log($"   {t.Name} fire, looking into it and Q: the rock lies {Flat(t.Laid.transform.position, t.Fire):0.00} m from its middle; it sees {seen * 100f:0} % of a fire of {source:0} C");
                string words = LoopHotStone.I.WarmWords(out _);
                Say(words.Contains("full heat in"), $"{t.Name} fire: looking at it he reads '{words}'");
                Say(LoopHotStone.I.First && StoneSign() == "F take " + bag.ShownName("cobble").ToLowerInvariant(), $"{t.Name} fire: the sign under it is the stone's too: '{StoneSign()}' ({bag.AimNote()})");
                var sign = Object.FindAnyObjectByType<GameHud>();
                bool both = sign && sign.OnScreen.Contains(HudParts.FirePlate) && sign.OnScreen.Contains(HudParts.PromptPlate);
                Say(both && !sign.Drawn(HudParts.FirePlate).Overlaps(sign.Drawn(HudParts.PromptPlate)), $"{t.Name} fire: the timer and the sign are both up and clear of each other{(both ? $": {sign.Drawn(HudParts.FirePlate)}, {sign.Drawn(HudParts.PromptPlate)}" : "")}");
                yield return StonePicture($"stone_{t.Name}_heating");
            }

            // the wait, all three at once
            while (tries.Any(t => t.Laid && t.Told < stoneMinutes.Length && !(small && t.FullS >= 0f)))
            {
                Keep();
                foreach (var t in tries)
                {
                    if (!t.Laid || t.Told >= stoneMinutes.Length) continue;
                    float s = Wood.SceneS - t.LaidS;
                    float c = LoopHotStone.LyingC(t.Laid, O.Snow.AirC);
                    if (t.FullS < 0f && c >= full) t.FullS = s;
                    if (s < stoneMinutes[t.Told] * 60f) continue;
                    var g = Wood.W.Groups.Where(x => !x.Held).OrderBy(x => Flat(x.At, t.Fire)).FirstOrDefault();
                    Log($"   {t.Name} fire, {stoneMinutes[t.Told]} min: in the flames {c:0} C, 0.62 m from the middle {LoopHotStone.LyingC(t.Beside, O.Snow.AirC):0} C; the fire {(g == null ? "is out" : $"{g.Kw:0.0} kW, {g.Radius:0.00} m wide from its middle")}; air {O.Snow.AirC:0} C");
                    t.Told++;
                }
                yield return null;
            }
            foreach (var t in tries) if (t.Laid) Log($"   {t.Name} fire: full hot ({full:0} C) after {(t.FullS < 0f ? "more than 6" : (t.FullS / 60f).ToString("0.0"))} min");
            var mid = small ? tries[0] : tries[1];
            Say(mid.Laid && mid.FullS > 0f && mid.FullS < 330f, $"at the {mid.Name} fire a player's rock is full hot in about 4 minutes, nothing forced");
            if (!mid.Laid) yield break;

            // F takes it, and it goes into the heater
            O.Move.Place(Ground(mid.Fire + Vector3.left * 1.6f), 90f);
            yield return Kept(1.5);
            yield return CoalLook(mid.Laid.transform.position);
            Log($"   he reads '{LoopHotStone.I.WarmWords(out _)}'; F would act on: {bag.AimNote()}");
            Say(LoopHotStone.I.First && LoopHotStone.I.WarmWords(out _).StartsWith("full heat:") && StoneSign() == "F take " + bag.ShownName("cobble").ToLowerInvariant(), $"looking straight at the full hot stone, nothing forced, he reads '{LoopHotStone.I.WarmWords(out _)}'; the sign '{StoneSign()}'");
            yield return StonePicture($"stone_{mid.Name}_full");
            // FORCED: the aim is on the wood that beats the stone by most, the case a run met by itself once
            var look = new Aim(O);
            var rival = Wood.W.Pieces.Where(p => p.AnyHot && !p.Stone && !p.Held && !p.Carried && Flat(p.Mid, mid.Fire) < 1f).OrderBy(p => look.Cost(p.Mid)).FirstOrDefault();
            Say(rival != null, "there is burning wood beside the stone");
            Wood.AimTest = rival;
            yield return Kept(0.3);
            Log($"   {bag.AimNote()}");
            Say(LoopHotStone.I.First && LoopHotStone.I.WarmWords(out _).StartsWith("full heat:"), $"with burning wood under his aim too he still reads '{LoopHotStone.I.WarmWords(out _)}'; the sign '{StoneSign()}'");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.6);
            Wood.AimTest = null;
            var hot = bag.Inv.Slots.SelectMany(s => s.Things).OfType<HotThing>().FirstOrDefault();
            Say(hot != null, $"F takes it out of the fire; he said '{Wood.LastSay}'");
            if (hot == null) yield break;
            O.Move.Place(Ground(forestHe + new Vector3(-40f, 0f, 0f)), 90f);
            bag.Inv.Remove(hot);
            HotCarry.PutIn(hot);
            yield return Kept(1);
            float air = O.Snow.AirC;
            float left = HotCarry.HeaterLeftS(air);
            Say(LoopHot.I.WarmC == hot.Kind.HeaterC, $"in the heater it gives {LoopHot.I.WarmC:0.0} C for {left / 60f:0.0} min; the clock stands at {HotCarry.HeaterRing(air) * 100f:0} %");
            // the wind takes a fire's warmth, not what he wears: at each fire's edge and out here
            var wind = GE.Survival.Camp.WindShelter.I;
            Say(wind, "Camp/WindShelter is in the scene");
            if (wind)
                foreach (var at in new[] { mid.Fire + Vector3.left * 1.6f, forestHe + new Vector3(-40f, 0f, 0f) })
                {
                    O.Move.Place(Ground(at), 90f);
                    yield return Kept(1);
                    var chest = O.Valley.Player.transform.position + Vector3.up * 1.2f;
                    float felt = O.Snow.ExtraHeat(chest);
                    float fire = wind.RawHeat(chest) * wind.KeepNow;
                    Say(Mathf.Abs(felt - fire - LoopHot.I.WarmC) < 0.05f, $"he feels {felt:0.00} C: {fire:0.00} of the fires with {wind.KeepNow * 100f:0} % left by the wind, and the heater's {LoopHot.I.WarmC:0} whole");
                }
            // the clock in the open pack, at the heater's place
            if (Heater.I) Heater.I.Wear();
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(bag.PackShown, "the pack is open");
            yield return StonePicture("pack_heater_clock");
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            left = HotCarry.HeaterLeftS(air);
            Say(hot.Kind.StartC == 150f, $"the table read is the new one: full hot at {hot.Kind.StartC:0} C");
            int warned = LoopHot.I.Warned, ended = LoopHot.I.Ended;
            O.Valley.Ground.PlayTime += Mathf.Max(0f, left - HotClockSettings.Live.warnS - 5f);
            yield return Until(() => LoopHot.I.Warned > warned, 20);
            Say(LoopHot.I.Warned == warned + 1 && LoopHot.I.WarmC == hot.Kind.HeaterC, $"a minute before the end he is told '{Wood.LastSay}', still at {LoopHot.I.WarmC:0} C; the clock at {HotCarry.HeaterRing(air) * 100f:0} %");
            yield return Until(() => LoopHot.I.Ended > ended, 90);
            Say(LoopHot.I.Ended == ended + 1 && LoopHot.I.WarmC == 0f && HotCarry.HeaterRing(air) == 0f, $"at the end he is told '{Wood.LastSay}'; the clock is empty and the warmth is {LoopHot.I.WarmC:0} C");
            keepWell = false;
            CursorGate.Driven = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // the prompt as drawn
        static string StoneSign()
        {
            var sign = Object.FindAnyObjectByType<GameHud>();
            string Drawn(string part) => sign && sign.OnScreen.Contains(part) ? sign.Written(part) : "";
            return (Drawn(HudParts.PromptKey) + " " + Drawn(HudParts.PromptWord)).Trim();
        }

        // the screen with the HUD on it, where the stills go (GE_CHARCOAL_OUT)
        static IEnumerator StonePicture(string name)
        {
            yield return Kept(0.5);
            yield return CoalScreen(name);
        }

        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    }
}
