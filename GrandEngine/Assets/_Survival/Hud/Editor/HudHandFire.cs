using System.Collections;
using System.Collections.Generic;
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
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // HAND-FIRE-1 (the Office Lead 1 Jan): nobody has yet lit a fire by hand in the candidate. His own first fire, with his rows, seed 1, by his keys:
    // wood lying in the world picked up by F (the game's own pick-up, into his pack), brought to the bar by the pack window's own move (E, the
    // window's Moves.Move: the drag by mouse is not played), taken into the hand by its number key, laid by Q; the matches into the hand by their
    // number key, the crosshair on the laid wood, the left mouse held as the game's hint says ("hold left mouse: strike a match on laid kindling";
    // LoopRig reads that hold in batch too). FORCED, and said: noon and clear, the creatures stopped, he is set beside each piece and at the fire
    // spot (no walking is judged here), his warmth set to 70 just before the strike so a rise can show.
    // Claims: a match is used up, a laid piece burns, still burning 60 s later, and he gets warmer beside it (the heat at his place and his warmth's
    // rate, against the same place and minute before the fire). A ring of stones: played only where his rows give him one at the start.
    public static partial class HudGate
    {
        public static void HandFire()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("hand_fire.txt", RunHandFire());
        }
        static IEnumerator RunHandFire()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode; // PLAY-FIX-1, as HudModes: no window in batch, the mouse counts as his (the mode keys count only then)
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var w = Wood.W;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear);
            for (float w0 = Time.realtimeSinceStartup; Time.realtimeSinceStartup - w0 < 20f;) { var gb0 = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); if (gb0 && gb0.StartDone) break; yield return null; }
            var hull = O.Valley.Player.transform.position;
            Log($"   --   his rows: two_modes {LoopModes.Active}, pack first {v.PackFirst}, fat sticks {WoodFire.FatSticksOn}, wood rules {LoopInventory.WoodRules}, hearth {LoopHearth.On}; match hold {bag.settings.matchHoldS:0.00} s");
            { var sb = new System.Text.StringBuilder(); for (int i = 0; i < v.BarSlots; i++) sb.Append($" {(i + 1) % 10}:{(v.Slots[i].Empty ? "-" : v.Slots[i].Id + "x" + v.Slots[i].Count)}"); Log($"   --   his bar at the start:{sb}"); }

            // the fire spot: open ground east of where he woke, away from the wreck's own fires
            var spot = Ground(hull + new Vector3(12f, 0f, 0f));
            for (int k = 0; k < 12 && w.Groups.Any(g => g.Kw > 0f && Flat(g.At - spot).magnitude < 10f); k++) spot = Ground(spot + new Vector3(0f, 0f, 4f));
            float fireNear = 1e9f; foreach (var g in w.Groups) if (g.Kw > 0f) fireNear = Mathf.Min(fireNear, Flat(g.At - spot).magnitude);
            Log($"   --   the fire spot: ({spot.x:0.0}, {spot.z:0.0}), {Flat(spot - hull).magnitude:0.0} m from where he woke; the nearest burning fire {fireNear:0.0} m");

            // 1. gather: twigs (what a match lights) and sticks lying in the world, each picked up by F
            var twigs = Lying(w, "twig", hull, 3); var sticks = Lying(w, "stick", hull, 2);
            Log($"   --   lying in the world: {twigs.Count} twigs and {sticks.Count} sticks taken as the nearest to where he woke ({string.Join(", ", twigs.Concat(sticks).Select(p => $"{p.Kind} {Flat(p.Mid - hull).magnitude:0} m, {p.Cm:0.0} cm"))})");
            Say(twigs.Count > 0, $"1: there is kindling lying in the world for him to gather ({twigs.Count} twigs within 150 m)"); if (twigs.Count == 0) yield break;
            int got = 0; var ids = new HashSet<string>();
            foreach (var p in twigs.Concat(sticks))
            {
                string id = LoopInventory.IdOf(p); int n0 = v.CountOf(id);
                var me = Ground(p.Mid + Flat(hull - p.Mid).normalized * 1.0f); O.Move.Place(me, Quaternion.LookRotation(Flat(p.Mid - me)).eulerAngles.y); yield return Kept(1);
                yield return GateInput.LookAt(O.Valley.Camera, p.Mid, 1f, 240); yield return Frames(4);
                yield return GateInput.Tap(Key.F); yield return Kept(0.6);
                bool inPack = v.CountOf(id) > n0; if (inPack) { got++; ids.Add(id); }
                Log($"   --   F on a {p.Kind} ({p.Cm:0.0} cm, {p.Len:0.00} m): {(inPack ? $"in his {(Place(v, id) >= v.BarSlots ? "pack" : "bar")} as \"{id}\" (place {Place(v, id) + 1})" : $"NOT taken; it said \"{Wood.LastSay}\"")}");
            }
            Say(ids.Contains(LoopInventory.IdOf(twigs[0])), $"1: F puts the kindling he looks at into his pack ({got} of {twigs.Count + sticks.Count} pieces taken)");
            if (!ids.Contains(LoopInventory.IdOf(twigs[0]))) yield break;

            // 2. lay: to the bar by the window's own move, the number key, Q for each piece, at the fire spot
            var stand = Ground(spot - Vector3.forward * 1.3f); O.Move.Place(stand, 0f); yield return Kept(1);
            var laid = new List<WoodPiece>(); int pieces0 = w.Pieces.Count;
            foreach (var id in new[] { LoopInventory.IdOf(twigs[0]), sticks.Count > 0 ? LoopInventory.IdOf(sticks[0]) : null })
            {
                if (id == null || v.CountOf(id) == 0) continue;
                int at = Place(v, id);
                if (at >= v.BarSlots)
                {
                    int to = -1; for (int i = 0; i < v.BarSlots; i++) if (v.Slots[i].Empty && i != v.Selected) { to = i; break; }
                    yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); bool shown = bag.PackShown;
                    var mv = GE.Survival.Inventory.Moves.Move(v, at, to, v.Slots[at].Count); yield return Frames(3);
                    yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                    Log($"   --   \"{id}\": the window opened with {LoopModes.PackKey} (shown {shown}), its own move place {at + 1} to bar place {to + 1}: {mv}; closed (shown {bag.PackShown})"); at = Place(v, id);
                }
                int count = v.CountOf(id);
                yield return GateInput.LookAt(O.Valley.Camera, spot, 1f, 240); yield return Frames(3);
                yield return GateInput.Tap(GateInput.Digit(at)); yield return Kept(0.6);
                for (int i = 0; i < count + 1 && (bag.FromBar != null || Wood.Hands.Count > 0); i++)
                {
                    var held = Wood.Live ?? (Wood.Hands.Count > 0 ? Wood.Hands[Wood.Hands.Count - 1] : null);
                    yield return GateInput.LookAt(O.Valley.Camera, spot, 1f, 240); yield return Frames(2);
                    yield return GateInput.Tap(Key.Q); yield return Kept(0.8);
                    if (held != null && !held.Held && w.Pieces.Contains(held)) laid.Add(held);
                }
                Log($"   --   \"{id}\": bar place {at + 1} by its number key, then Q: {laid.Count(p => LoopInventory.IdOf(p) == id)} laid; {v.CountOf(id)} left in his things; hands {Wood.Hands.Count}");
            }
            var onSpot = w.Pieces.Where(p => !p.Held && !p.Stone && Flat(p.Mid - spot).magnitude < 1.5f).ToList(); // the world at the spot (the rig lays a twin of the held piece: references do not carry)
            Say(onSpot.Any(p => p.Kind == "twig"), $"2: the kindling laid by Q where he looks ({onSpot.Count} pieces within 1.5 m of the spot: {string.Join(", ", onSpot.Select(p => p.Kind))})");
            if (!onSpot.Any(p => p.Kind == "twig")) yield break;
            var tw = onSpot.First(p => p.Kind == "twig");
            Log($"   --   the laid kindling: its own {tw.Cm:0.00} cm, the fire's {tw.FireCm:0.00} cm; too thick for a match {w.MatchTooThick(tw)}; wet {tw.Wet:0.00}");

            // 3. the matches into the hand by their number key, the crosshair on the laid kindling, the left mouse held
            int mp = -1; for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == LoopInventory.Match) { mp = i; break; }
            Say(mp >= 0, $"3: the matches are on his bar (place {mp + 1})"); if (mp < 0) yield break;
            if (v.Selected != mp) yield return GateInput.Tap(GateInput.Digit(mp)); yield return Kept(0.5);
            yield return GateInput.LookAt(O.Valley.Camera, tw.Mid, 1f, 240); yield return Frames(5);
            Log($"   --   in hand: matches {bag.MatchInHand}; the match pick {(Wood.MatchPick == null ? "none" : onSpot.Contains(Wood.MatchPick) ? "the laid wood" : Wood.MatchPick.Name)}; the hint \"{FindHint()}\"");
            // before the fire: the heat at his place and his warmth's rate, at 70, for 10 s (FORCED: warmth 70 so a rise can show)
            keepWell = false; Cold.Warmth = 70f; yield return Wait(10.0);
            float heat0 = Cold.HeatNow, warm0 = Cold.Warmth; double tB = 10.0; float rate0 = (warm0 - 70f) / (float)tB;
            int m0 = v.CountOf(LoopInventory.Match), s0 = bag.MatchesStruck;
            GateInput.Mouse(true); yield return Wait(bag.settings.matchHoldS + 0.5); GateInput.Mouse(false); yield return Wait(4.0);
            System.Func<List<WoodPiece>> At = () => w.Pieces.Where(p => !p.Held && !p.Stone && Flat(p.Mid - spot).magnitude < 1.5f).ToList();
            onSpot = At(); bool lit = onSpot.Any(p => p.AnyHot);
            Log($"   --   the left mouse held {bag.settings.matchHoldS + 0.5:0.0} s: matches {m0} to {v.CountOf(LoopInventory.Match)}, struck {bag.MatchesStruck - s0}; it said \"{Wood.LastSay}\"");
            Say(v.CountOf(LoopInventory.Match) < m0, $"3: a match is used up ({m0} to {v.CountOf(LoopInventory.Match)})");
            Say(lit, $"3: a laid piece burns ({onSpot.Count(p => p.AnyHot)} of {onSpot.Count} hot)");
            if (!lit)
            {
                int c0 = v.CountOf(LoopInventory.Match); yield return GateInput.Tap(Key.C); yield return Wait(4.0);
                Log($"   --   (logged, not a claim) C, the game's other match key: matches {c0} to {v.CountOf(LoopInventory.Match)}, lit {At().Any(p => p.AnyHot)}; it said \"{Wood.LastSay}\"");
                keepWell = true; yield break;
            }
            Cold.Warmth = 70f; double t0 = NowS; yield return Wait(60.0);
            float heat1 = Cold.HeatNow, warm1 = Cold.Warmth; float rate1 = (warm1 - 70f) / (float)(NowS - t0);
            onSpot = At(); Say(onSpot.Any(p => p.AnyHot), $"3: still burning 60 s later ({onSpot.Count(p => p.AnyHot)} hot; kg left {onSpot.Sum(p => p.Kg):0.00})");
            Say(heat1 > heat0 + 0.5f && rate1 > rate0, $"3: he gets warmer beside it: the heat at his place {heat0:0.0} to {heat1:0.0}; his warmth {rate0 * 60f:+0.0;-0.0} a minute before the fire, {rate1 * 60f:+0.0;-0.0} a minute beside it ({Flat(Me2() - spot).magnitude:0.0} m from it)");
            keepWell = true;

            // 4. a ring of stones: only where his rows give him one at the start
            int hearths = v.CountOf(LoopHearth.PieceId), stones = v.CountOf("cobble");
            Log($"   ===  in a ring of stones: NOT PLAYED. His rows give him none at the start: hearth in his things {hearths}, stones in his pack {stones}; the hearth (item.hearth {LoopHearth.On}) is built round a fire and paid in rock (Tables/pieces.csv), not given");
        }
        static Vector3 Me2() => O.Valley.Player.transform.position;
        static int Place(GE.Survival.Inventory.Inventory v, string id) { for (int i = 0; i < v.Size; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == id) return i; return -1; }
        static List<WoodPiece> Lying(WoodFire w, string kind, Vector3 from, int n) =>
            w.Pieces.Where(p => p.Kind == kind && !p.Held && !p.Stone && !p.AnyHot && Flat(p.Mid - from).magnitude < 150f).OrderBy(p => Flat(p.Mid - from).magnitude).Take(n).ToList();
        static string FindHint() { var r = Object.FindAnyObjectByType<LoopRig>(); return r ? r.HandHint : "?"; }
    }
}
