using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // FIRE-WORDS-SHOW-1 (Lead, 12-29): fire.words on, F12 never pressed. The play world, seed 1, the night he wakes in: he looks at the
    // hull fire and it says its words; he looks away and it does not. Pictures go to the folder in GE_WORDS_OUT, outside git.
    public static partial class HudGate
    {
        public static void FireSays()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("fire_words_show.txt", RunFireSays());
        }

        static string WordsNow => H.OnScreen.Contains(HudParts.FirePlate) ? Wood.LastWords : "";
        static IEnumerator WordsStill(string name)
        {
            yield return Shot();
            string to = System.Environment.GetEnvironmentVariable("GE_WORDS_OUT");
            if (!string.IsNullOrEmpty(to))
            {
                Directory.CreateDirectory(to);
                File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            }
            Log($"   {name}: clock {O.Clock.T:0}, words '{WordsNow}', on the screen: {string.Join(", ", H.OnScreen)}");
            string others = OthersCanvases(true);
            Say(others == "", $"{name}: no text from anyone else {others}");
        }
        static IEnumerator RunFireSays()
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
            GateInput.Begin();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(12);
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            var hull = CrashWatchRig.I.HullFireAt;
            Log($"clock {O.Clock.T:0}, the day ends at {DayClock.DayS(O.Clock.S):0}, the whole round is {DayClock.CycleS(O.Clock.S):0}; old HUD off {OldHud.Off}, F12 {OldHud.ShowTests}; the sheet's fire.words is {WoodFireRig.FireWordsOn}");
            Say(!OldHud.Tests, "the test text is off (F12 never pressed)");
            Vector3 spot = default;
            float bestS = 1e9f;
            for (int a = 0; a < 360; a += 10)
            {
                var q = Ground(hull + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 3f);
                bool blocked = Physics.Linecast(hull + Vector3.up * 0.7f, q + Vector3.up * 1.4f, ~0, QueryTriggerInteraction.Ignore);
                float s = Mathf.Abs(q.y - hull.y) + (blocked ? 100f : 0f);
                if (s >= bestS) continue;
                bestS = s;
                spot = q;
            }
            Log($"he stands at {spot}, 3 m from the hull fire, score {bestS:0.0} (100 and over = not in sight)");
            O.Move.Place(spot, Quaternion.LookRotation(new Vector3(hull.x - spot.x, 0f, hull.z - spot.z)).eulerAngles.y);
            yield return Kept(2);

            WoodFireRig.FireWordsOn = false;
            yield return LookAt(hull + Vector3.up * 0.15f);
            yield return Kept(3);
            Say(WordsNow == "" && Wood.LastWords == "", $"fire.words off, looking at the fire: no words ('{WordsNow}')");
            WoodFireRig.FireWordsOn = true;
            yield return LookAt(hull + Vector3.up * 0.15f);
            yield return Until(() => WordsNow != "", 10);
            yield return Kept(2);
            var f = Wood.LastFire;
            Say(WordsNow != "", $"on, looking at the fire: it says '{WordsNow}'; {(f == null ? "" : $"{f.Kw:0.0} kW, {f.WoodKg:0.0} kg, {f.Pieces} pieces, ")}the count gives {Wood.LastLeftS:0} s of flame, dawn in {Wood.LastToDawnS:0} s, wind at the fire {Wood.LastWindAtFire:0.0} m/s");
            yield return WordsStill("night_looking_at_the_hull_fire");
            var away = spot + (spot - hull).normalized * 20f;
            yield return LookAt(away + Vector3.up * 1f);
            yield return Kept(1);
            Say(WordsNow == "", $"looking away: no words ('{WordsNow}')");
            yield return WordsStill("night_looking_away");

            // the prompt and the words together: his eye goes over the fire and its rim, from four sides
            int both = 0;
            int over = 0;
            bool taken = false;
            var said = new Dictionary<string, int>();
            for (int side = 0; side < 4; side++)
            {
                var at = Ground(hull + Quaternion.Euler(0f, 90f * side, 0f) * (spot - hull).normalized * 2f);
                O.Move.Place(at, Quaternion.LookRotation(new Vector3(hull.x - at.x, 0f, hull.z - at.z)).eulerAngles.y);
                yield return Kept(1);
                for (int k = 0; k < 25; k++)
                {
                    var aim = hull + new Vector3((k % 5 - 2) * 0.35f, 0.05f, (k / 5 - 2) * 0.35f);
                    Look(aim);
                    yield return Kept(0.2);
                    if (WordsNow != "") said[WordsNow] = said.TryGetValue(WordsNow, out int c) ? c + 1 : 1;
                    if (WordsNow == "" || !H.OnScreen.Contains(HudParts.PromptPlate)) continue;
                    both++;
                    if (H.Drawn(HudParts.FirePlate).Overlaps(H.Drawn(HudParts.PromptPlate))) over++;
                    if (taken) continue;
                    taken = true;
                    yield return WordsStill("night_words_and_the_prompt");
                }
            }
            Say(both > 0 && over == 0, $"words and prompt on the screen together in {both} of 100 looks, one over the other in {over}; said: {string.Join(", ", said.Select(p => $"'{p.Key}' {p.Value}"))}");

            // what it costs a frame now that it always counts, and what it says as the night goes on, unfed
            Wood.LastEarlyReset();
            O.Move.Place(spot, 0f);
            yield return LookAt(away + Vector3.up * 1f);
            yield return Kept(20);
            Log($"near the fire and looking away, 20 s: counts at most {Wood.LastEarlyMaxMs:0.00} ms of a frame, {Wood.LastEarlyBusy} frames with a count under way");
            float t0s = O.Clock.T;
            string was = null;
            double stop = UnityEditor.EditorApplication.timeSinceStartup + 240;
            yield return LookAt(hull + Vector3.up * 0.15f);
            while (UnityEditor.EditorApplication.timeSinceStartup < stop)
            {
                Keep();
                Look(hull + Vector3.up * 0.15f);
                if (WordsNow != was)
                {
                    was = WordsNow;
                    Log($"   {O.Clock.T - t0s:0} s later (clock {O.Clock.T:0}): '{was}', the count gives {Wood.LastLeftS:0} s, dawn in {Wood.LastToDawnS:0} s");
                }
                yield return null;
            }
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
