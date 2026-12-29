using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // PLAY-INV-1's gate: the real playground, real keys and real mouse clicks, two Plays in one Unity (domain reload off, as the director plays).
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Pack   (no -quit, no -nographics). Writes reports/pack1/pack_gate.txt
    // In a window, FreeClimbGate.PackStills: the pictures, 1920 x 1080, by day and by night.
    public static partial class FreeClimbGate
    {
        static PlaygroundPack P;
        static string PackOut => Path.GetFullPath(Application.dataPath + "/../../reports/pack1/");
        static string PackFile => Path.GetFullPath(Application.dataPath + "/../Temp/pack_gate_switch.txt");
        static HashSet<object> all;

        static void PackBegin(string name, IEnumerator job)
        {
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = name;
            Directory.CreateDirectory(Out);
            Directory.CreateDirectory(PackOut);
            if (File.Exists(PackFile)) File.Delete(PackFile);
            System.Environment.SetEnvironmentVariable("PLAYGROUND_PACK_FILE", PackFile);
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear();
            jobs.Push(job);
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // the playground's own pack, on the ground without the world's rigs: with them it stands down (PackWorld below looks at that)
        public static void Pack()
        {
            System.Environment.SetEnvironmentVariable("PG_BARE", "1");
            plays = 1;
            more = PackNext;
            PackBegin("pack", PackFirst());
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            Log($"-- PLAY-INV-1, two Plays in one Unity; domain reload is {(off ? "off, as he plays" : "ON")}");
            if (!off) Fail("domain reload is on: the second Play proves nothing");
        }
        static bool PackNext()
        {
            if (over != 0 || plays == 3)
            {
                bool ok = over == 0 && errors == 0 && fails.Count == 0;
                File.WriteAllText(PackOut + "pack_gate.txt", log + $"errors logged: {errors} {firstError}\n{(ok ? "GATE PASSED" : "GATE FAILED")}\n" + string.Join("\n", fails.Select(f => "   FAIL " + f)) + "\n");
                return false;
            }
            if (plays == 1)
            {
                plays = 2;
                FreeClimbKeys.End();
                EditorApplication.isPlaying = false;
                return true;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return true;
            plays = 3;
            looped = false;
            jobs.Clear();
            jobs.Push(PackSecond());
            over = -1;
            EditorApplication.isPlaying = true;
            return true;
        }

        static IEnumerator PackReady()
        {
            yield return Ready();
            P = H.GetComponent<PlaygroundPack>();
            yield return Frames(5);
        }
        static IEnumerator Key1(Key k)
        {
            Tap(k);
            yield return Frames(7);
        }
        static Vector2 Mid(Rect r) => new Vector2(r.center.x, Screen.height - r.center.y);
        static IEnumerator ClickPlace(int i, bool right = false)
        {
            FreeClimbKeys.Click(Mid(P.View.PlaceRect(i)), right);
            yield return Frames(7);
        }
        static IEnumerator ClickOut()
        {
            FreeClimbKeys.Click(new Vector2(Screen.width * 0.9f, Screen.height * 0.8f));
            yield return Frames(7);
        }
        static float LaneX => H.Course.Lanes.First(l => l.Name == PlaygroundHost.FirstLane).X;
        static Vector3 Patch(float z) => new Vector3(LaneX + PlaygroundPack.TestX - 0.4f, 0f, z - 0.3f);
        static string Shown(int i) => P.View.Written(i);
        static int CountAt(int i) => P.Inv.Slots[i].Count;
        static string IdAt(int i) => P.Inv.Slots[i].Id;
        // every thing that was made is once in the pack or once on the ground
        static void Whole(string when)
        {
            var now = P.Inv.Slots.SelectMany(s => s.Things).Concat(P.OnGround.SelectMany(l => l.Things)).ToList();
            Say(now.Count == all.Count && new HashSet<object>(now).SetEquals(all), $"{when}: {now.Count} things in the pack and on the ground, {all.Count} made, none lost or doubled");
        }
        static float FlatFar(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        // the weight counted here kind by kind, against what the pack says
        static float Weighed()
        {
            float kg = 0f;
            foreach (var row in P.Carry.weights) kg += P.Inv.CountOf(row.id) * row.kg;
            return kg;
        }
        static void WeightRight(string when)
        {
            Say(Mathf.Abs(P.Kg - Weighed()) < 0.001f && P.View.TitleWritten.EndsWith($"{P.Kg:0.0} / {P.LimitKg:0} kg"), $"{when}: {P.Kg:0.0} kg, on the pack's title too");
        }
        // Shift and W from a standstill: his best speed, m/s, and whether the run came on
        static IEnumerator OnLane(Vector3 foot)
        {
            Mv(0f, 0f);
            H.GoTo(foot + Vector3.up * 0.05f, 0f);
            H.Player.Yaw = 0f;
            H.Camera.Yaw = 0f;
            yield return Frames(20);
        }
        static float runBest;
        static bool ranOnce;
        static IEnumerator RunTry()
        {
            yield return Stand(new Vector3(LaneX, 0f, -18f));
            H.Body.ResetStamina();
            runBest = 0f;
            ranOnce = false;
            FreeClimbKeys.Hold(Key.LeftShift, true);
            Mv(0f, 1f);
            yield return Go(1.6f, () =>
            {
                runBest = Mathf.Max(runBest, H.Player.Speed);
                ranOnce |= H.Body.Sprinting;
                return false;
            });
            FreeClimbKeys.Hold(Key.LeftShift, false);
            Mv(0f, 0f);
            yield return Go(0.5f);
        }
        static float back;
        static IEnumerator RestTry()
        {
            H.Body.Stamina = 50f;
            yield return Go(4f);
            back = H.Body.Stamina - 50f;
        }
        // the director's rule: slower, no run, jump or dodge, stamina stands still, the climb costs double, a top; F held stops at the limit
        // the test stones alone are over this one, kg
        const float TestKg = 250f;
        static IEnumerator PackSlow()
        {
            float was = P.Kg;
            P.SetCarry(TestKg, OverLimit.NoRun);
            yield return RunTry();
            float walk = runBest;
            P.SetCarry(TestKg, OverLimit.Slow);
            yield return RunTry();
            Say(!ranOnce && Mathf.Abs(runBest / walk - P.Carry.slowTimes) < 0.1f, $"rule 'slow': {runBest:0.0} m/s against his walk of {walk:0.0}, no run");
            yield return RestTry();
            Say(Mathf.Abs(back) < 0.01f, $"its stamina stands still ({back:0.00} in 4 s)");
            yield return PackActs();
            yield return PackClimb();
            P.SetCarry(TestKg, OverLimit.Slow);
            yield return Stand(Patch(PlaygroundPack.MetalZ));
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            Say(P.Inv.CountOf("metal") == 0 && P.Note.Contains("stopped"), $"F held takes nothing over the limit: '{P.Note}'");
            for (int k = 0; k < 15; k++) yield return Key1(Key.F);
            Say(P.Kg <= P.Carry.topKg && P.Kg > P.Carry.topKg - P.Carry.KgOf("metal") && P.Note.Contains("too heavy"), $"taps go on to {P.Kg:0.0} kg, then: '{P.Note}'");
            Whole("at the top");
            // the metal out again
            yield return Key1(Key.Tab);
            yield return ClickPlace(System.Array.FindIndex(P.Inv.Slots, s => s.Id == "metal"));
            yield return ClickOut();
            yield return Key1(Key.Tab);
            Say(Mathf.Abs(P.Kg - was) < 0.001f, "the metal is out again");
            yield return PackHoldAll();
        }
        static int jumped, dived, refused;
        static IEnumerator ActTry()
        {
            var act = H.Climber.Act;
            yield return Stand(new Vector3(LaneX, 0f, -18f));
            H.Body.ResetStamina();
            jumped = -act.Jumps;
            Tap(Key.Space);
            yield return Go(1.2f);
            Mv(0f, 1f);
            yield return Go(0.5f);
            Tap(Key.Space);
            yield return Go(1.2f);
            Mv(0f, 0f);
            yield return Go(0.5f);
            jumped += act.Jumps;
            dived = -act.Dives;
            refused = -act.Refusals;
            Mv(0f, 1f);
            yield return Go(0.4f);
            Tap(Key.LeftCtrl);
            yield return Go(0.3f);
            Mv(0f, 0f);
            yield return Go(3f, () => act.Now == GE.Survival.Move.MoveAct.Act.None);
            yield return Go(0.3f);
            dived += act.Dives;
            refused += act.Refusals;
        }
        static IEnumerator PackActs()
        {
            float dive = H.Climber.Act.settings.diveStamina;
            P.SetCarry(TestKg, OverLimit.Slow);
            yield return ActTry();
            Say(jumped == 0, $"over it, Space twice (standing, walking): {jumped} jumps");
            Say(dived == 0 && refused == 1 && H.Body.Stamina > 99f, $"over it, Left Ctrl: {dived} dodges, he shows that he cannot {refused} time, stamina {H.Body.Stamina:0}: '{P.Note}'");
            yield return Stand(new Vector3(LaneX, 0f, -18f));
            Tap(Key.Space);
            yield return Go(0.4f);
            Say(P.Note == "too heavy to jump", $"and Space is answered: '{P.Note}'");
            P.SetCarry(400f, OverLimit.Slow);
            yield return ActTry();
            Say(jumped == 2 && dived == 1 && refused == 0, $"under it: {jumped} jumps, {dived} dodge");
            Say(H.Climber.Act.settings.diveStamina == dive, $"the dodge costs {H.Climber.Act.settings.diveStamina:0} as before");
        }
        // what a climb costs him on the 90 face: holding, moving, a leap, a catch
        static float hold1, move1, leap1, catch1, slope1;
        static bool climbed;
        static IEnumerator Take90()
        {
            yield return Put(PlaygroundFreeClimb.Faces[4].Foot + Vector3.back * 0.9f, Vector3.forward);
            // nothing is measured on his limbs here
            rec = null;
            Mv(0f, 1f);
            yield return Go(3f, () => F.OnWall);
        }
        static IEnumerator ClimbTry(float limit)
        {
            P.SetCarry(limit, OverLimit.Slow);
            yield return Take90();
            climbed = F.OnWall;
            yield return Go(1.5f);
            Mv(0f, 0f);
            yield return Go(0.8f);
            H.Body.ResetStamina();
            yield return Go(2f);
            hold1 = (100f - H.Body.Stamina) / 2f;
            H.Body.ResetStamina();
            Mv(1f, 0f);
            yield return Go(1f);
            move1 = 100f - H.Body.Stamina;
            Mv(0f, 0f);
            yield return Go(0.8f);
            int n = F.Lunges;
            float s0 = H.Body.Stamina, t0 = Time.time;
            Mv(0f, 1f);
            Tap(Key.Space);
            yield return Go(1f, () => F.Lunges > n);
            leap1 = F.Lunges > n ? s0 - H.Body.Stamina : -1f;
            yield return Go(1.6f);
            Mv(0f, 0f);
            yield return Go(0.4f);
            // let go and taken again in the air
            H.Body.ResetStamina();
            Tap(Key.LeftCtrl);
            yield return Go(0.5f, () => !F.OnWall);
            yield return Go(0.25f);
            s0 = H.Body.Stamina;
            int c0 = F.Catches;
            Mv(0f, 1f);
            yield return Go(1.5f, () => F.Catches > c0 || H.Player.Grounded);
            catch1 = F.Catches > c0 ? s0 - H.Body.Stamina : -1f;
            Log($"   limit {limit:0}: {F.CatchNote}");
            Mv(0f, 0f);
            yield return Go(0.5f);
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(6f, () => Settled(0.5f));
            yield return Go(1f);
            // the slope for hands: by the metre
            Lane("50 rock", -1.2f, out var foot);
            yield return OnLane(foot);
            Mv(0f, 1f);
            yield return Go(6f, () => F.OnWall);
            climbed &= F.OnWall;
            yield return Go(0.8f);
            H.Body.ResetStamina();
            float y0 = F.Hips.y;
            yield return Go(1.5f);
            slope1 = F.OnWall ? (100f - H.Body.Stamina) / Mathf.Max(0.1f, F.Hips.y - y0) : -1f;
            Mv(0f, 0f);
            yield return Go(0.3f);
            Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));
        }
        static IEnumerator PackClimb()
        {
            bool gear = F.Gear;
            yield return ClimbTry(400f);
            Say(climbed && leap1 > 0f && catch1 > 0f, "under it he climbs, leaps and catches");
            float h = hold1, m = move1, l = leap1, c = catch1, s = slope1;
            yield return ClimbTry(TestKg);
            Say(climbed && P.TooHeavy, "over it he still takes the 90 face and the 50 slope");
            void Twice(string what, float one, float two) => Say(one > 0f && Mathf.Abs(two / one - P.Carry.climbTimes) < 0.25f, $"{what}: {one:0.00} under it, {two:0.00} over it (x{two / one:0.00})");
            Twice("holding still, a second", h, hold1);
            Twice("moving, a second", m, move1);
            Twice("a leap", l, leap1);
            Twice("a catch", c, catch1);
            Twice("the slope, a metre up", s, slope1);
            // under the limit again while he hangs
            yield return Take90();
            yield return Go(1f);
            Mv(0f, 0f);
            yield return Go(0.5f);
            P.SetCarry(400f, OverLimit.Slow);
            yield return Frames(2);
            H.Body.ResetStamina();
            yield return Go(2f);
            Say(F.OnWall && Mathf.Abs((100f - H.Body.Stamina) / 2f / h - 1f) < 0.1f, $"under it again on the wall: {(100f - H.Body.Stamina) / 2f:0.00} a second, the normal cost");
            Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));
            F.Gear = gear;
        }
        // F held, Systems' way: everything in reach, small things first, metal last though a machine gun weighs more; the limit leaves room for one metal
        static IEnumerator PackHoldAll()
        {
            float limit = P.LimitKg, was = P.Kg;
            Say(!P.HoldAll, "F held takes one kind, as built");
            var at = H.Player.transform.position + H.Player.transform.forward * 0.3f;
            foreach (var id in new[] { "mg", "component", "component", "component" })
            {
                var thing = new object();
                all.Add(thing);
                P.Lay(id, thing, at);
            }
            P.SetHoldAll(true);
            Say(File.ReadAllText(PackFile).Contains("hold=1"), "the choice is kept");
            P.SetCarry(was + 3f * P.Carry.KgOf("component") + P.Carry.KgOf("mg") + P.Carry.KgOf("metal") + 0.5f, OverLimit.Slow);
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            int parts = P.Inv.CountOf("component"), guns = P.Inv.CountOf("mg"), metal = P.Inv.CountOf("metal");
            Say(parts == 3 && guns == 1 && metal == 1 && P.Kg <= P.LimitKg + 0.001f, $"F held, everything: {parts} components, {guns} machine gun, then {metal} metal, {P.Kg:0.0} of {P.LimitKg:0.0} kg: '{P.Note}'");
            Whole("after taking everything");
            foreach (var id in new[] { "mg", "component", "component", "component" }) all.Remove(P.Take(id));
            yield return Key1(Key.Tab);
            yield return ClickPlace(System.Array.FindIndex(P.Inv.Slots, s => s.Id == "metal"));
            yield return ClickOut();
            yield return Key1(Key.Tab);
            Say(Mathf.Abs(P.Kg - was) < 0.001f, "all of it is out again");
            P.SetHoldAll(false);
            P.SetCarry(limit, OverLimit.Slow);
            Say(!File.ReadAllText(PackFile).Contains("hold"), "as built again: nothing kept");
        }
        static IEnumerator PackWeight()
        {
            Log("G8b the weight");
            foreach (var id in P.Kinds.Keys) Say(P.Carry.Knows(id), $"{id} is in the table ({P.Carry.KgOf(id):0.00} kg)");
            Say(P.LimitKg == P.Carry.limitKg && P.Over == OverLimit.Slow && !P.TooHeavy, $"limit {P.LimitKg:0} kg, over it: slow, no run, jump or dodge, no stamina back; he is under it with {P.Kg:0.0}");
            yield return Key1(Key.Tab);
            WeightRight("as he stands");
            float was = P.Kg;
            int from = System.Array.FindIndex(P.Inv.Slots, s => s.Id == "stick" && s.Count > 3);
            int free = System.Array.FindLastIndex(P.Inv.Slots, s => s.Empty);
            yield return ClickPlace(from);
            yield return ClickPlace(free);
            WeightRight("after a move");
            Say(P.Kg == was, "a move changes no weight");
            yield return ClickPlace(free, true);
            yield return ClickPlace(from);
            WeightRight("after a split");
            Say(P.Kg == was && P.Inv.Slots[from].Count > 0 && P.Inv.Slots[free].Count > 0, "a split changes no weight");
            int out1 = P.Inv.Slots[free].Count;
            yield return ClickPlace(free);
            yield return ClickOut();
            WeightRight("after a drop");
            Say(Mathf.Abs(was - P.Kg - out1 * P.Carry.KgOf("stick")) < 0.001f, $"the drop took {was - P.Kg:0.0} kg off him ({out1} sticks)");
            yield return Key1(Key.Tab);
            yield return Key1(Key.F);
            Say(Mathf.Abs(P.Kg - was) < 0.001f, "taken back: the same weight again");

            yield return RunTry();
            float fast = runBest;
            Say(ranOnce, $"under the limit he runs ({fast:0.0} m/s)");
            yield return RestTry();
            Say(back > 3f, $"and rest gives stamina back (+{back:0.0} in 4 s)");
            yield return Stand(Patch(PlaygroundPack.StoneZ));
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            Say(P.Inv.CountOf("stone") == 15 && !P.TooHeavy, $"fifteen stone blocks: {P.Kg:0.0} of {P.LimitKg:0} kg: still under it");
            P.SetCarry(TestKg, P.Carry.over);
            yield return Frames(3);
            Say(P.TooHeavy, $"limit {TestKg:0} kg for the test: over it, and nothing refused");
            yield return Key1(Key.Tab);
            WeightRight("after the stones");
            yield return Key1(Key.Tab);
            yield return RunTry();
            Say(!ranOnce && runBest > 0.7f && runBest < fast - 0.5f, $"over it, Shift does not run: he walks ({runBest:0.0} m/s)");
            yield return RestTry();
            Say(Mathf.Abs(back) < 0.01f, $"and rest gives nothing back ({back:0.00} in 4 s)");
            P.SetCarry(P.LimitKg, OverLimit.NoRun);
            yield return RunTry();
            bool ran = ranOnce;
            yield return RestTry();
            Say(!ran && back > 3f, $"rule 'no run' only: no run, stamina comes back (+{back:0.0})");
            P.SetCarry(P.LimitKg, OverLimit.Nothing);
            yield return RunTry();
            Say(ranOnce, "rule 'nothing': he runs with it");
            P.SetCarry(400f, OverLimit.NoRunNoRest);
            yield return RunTry();
            Say(ranOnce && !P.TooHeavy, "limit 400 kg: under it, he runs");
            yield return PackSlow();
            P.SetCarry(TestKg, P.Carry.over);

            // on the slope, bare hands or not, holding still
            {
                Lane("50 rock", -1.2f, out var foot);
                yield return OnLane(foot);
                Mv(0f, 1f);
                yield return Go(12f, () => F.OnWall);
                yield return Go(1.5f);
            }
            Mv(0f, 0f);
            yield return Go(1f);
            bool held = F.OnWall;
            yield return RestTry();
            Say(held && F.OnWall && back < 0.01f, $"holding still on the 50 slope, over it: stamina {back:0.0} in 4 s");
            Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));

            // the stones out again, by the pack
            yield return Stand(Free);
            yield return Key1(Key.Tab);
            for (int k = 0; k < 2; k++)
            {
                yield return ClickPlace(System.Array.FindIndex(P.Inv.Slots, s => s.Id == "stone"));
                yield return ClickOut();
            }
            WeightRight("after the stones went out");
            yield return Key1(Key.Tab);
            Say(P.Inv.CountOf("stone") == 0 && !P.TooHeavy, $"stones dropped: {P.Kg:0.0} kg, under it");
            P.SetCarry(P.Carry.limitKg, P.Carry.over);
            yield return RunTry();
            bool ranAgain = ranOnce;
            yield return RestTry();
            Say(ranAgain && back > 3f && H.Player.Rules is MoveBody, $"he runs and rests again (+{back:0.0}), and the walker has its own rules back");
            Whole("after the weight");
        }

        static IEnumerator PackFirst()
        {
            yield return PackReady();
            first = Statics();
            H.GoToLane(H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane), -3f);
            all = new HashSet<object>(P.OnGround.SelectMany(l => l.Things));
            Log("G1 the keys");
            Say(P && P.On && !P.Open && P.Inv.Total == 0 && P.Inv.Selected == -1, $"on when new, closed, empty; {P.Inv.BarSlots} on the bar and {P.Inv.PackSlots} above");
            Say(P.Inv.BarSlots == P.Numbers.barSlots && P.Inv.StackOf("stick") == P.Carry.StackOf("stick") && P.Carry.StackOf("stick") == 50 && P.Inv.StackOf("cobble") == P.Carry.StackOf("cobble"), $"the game's numbers: sticks {P.Inv.StackOf("stick")}, kindling {P.Inv.StackOf("kindling")}, cobbles {P.Inv.StackOf("cobble")} to a place");
            // the fifteen sticks here never fill a place of 50: for the steps below ten do
            var table = P.Inv.StackOf;
            P.Inv.StackOf = id => id == "stick" ? 10 : table(id);
            int buried = P.OnGround.Count(l => l.Go.GetComponentsInChildren<Renderer>().Any(r => Physics.CheckSphere(r.bounds.center + Vector3.up * 0.25f, 0.2f)));
            Say(buried == 0, $"{buried} of the {P.OnGround.Count} test things lie in a block");
            yield return Key1(Key.Backquote);
            Say(!H.ShowReadout, "` closes the test panel");
            yield return Key1(Key.Digit1);
            Say(H.LaneAt == H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane) && P.Inv.Selected == 0, "panel closed: 1 picks the bar's first place, no lane jump");
            yield return Key1(Key.Digit1);
            Say(P.Inv.Selected == -1, "1 again: hands empty");
            yield return Key1(Key.Backquote);
            yield return Key1(Key.Digit6);
            Say(H.ShowReadout && H.Course.Lanes[H.LaneAt].Name == PlaygroundHost.NumberLanes[5] && P.Inv.Selected == -1, $"panel open: 6 jumps to lane {H.Course.Lanes[H.LaneAt].Name}, the bar does not change");
            yield return Key1(Key.Digit3);

            Log("G2 open and closed");
            yield return Stand(Free);
            Mv(0f, 1f);
            yield return Go(1f);
            float fast = H.Player.Speed;
            Tap(Key.Tab);
            yield return Go(0.6f);
            var at = H.Player.transform.position;
            Tap(Key.Space);
            FreeClimbKeys.Aim(true);
            bool aimed = false;
            float top = 0f;
            yield return Go(1f, () =>
            {
                aimed |= H.Mix.Aiming;
                top = Mathf.Max(top, H.Player.transform.position.y - at.y);
                return false;
            });
            FreeClimbKeys.Aim(false);
            Say(P.Open && !H.Input.enabled && !H.ShowReadout, "Tab opens it, the test panel goes away, the walk keys are off");
            Say(fast > 0.7f && FlatFar(at, H.Player.transform.position) < 0.02f, $"W still held: he stands (walked {fast:0.0} m/s before, moved {FlatFar(at, H.Player.transform.position):0.000} m since)");
            Say(!aimed && top < 0.02f, $"the right button does not aim and Space does not jump ({top:0.000} m)");
            yield return Key1(Key.Tab);
            yield return Go(1f);
            Say(!P.Open && H.Input.enabled && FlatFar(at, H.Player.transform.position) > 0.5f, $"Tab closes it and he walks on ({FlatFar(at, H.Player.transform.position):0.0} m)");
            Mv(0f, 0f);
            yield return Key1(Key.Tab);
            yield return Key1(Key.Escape);
            Say(!P.Open && H.Input.enabled, "Esc closes it too");
            yield return Key1(Key.Tab);
            yield return Key1(Key.Backquote);
            Say(!P.Open && H.ShowReadout, "` while it is open: the pack closes, the test panel opens");
            yield return Key1(Key.Backquote);

            Log("G3 taking up");
            yield return Stand(Patch(PlaygroundPack.StickZ));
            Say(P.Hint.Contains("take stick"), $"by the sticks it says '{P.Hint}'");
            yield return Key1(Key.F);
            Say(P.Inv.CountOf("stick") == 1 && IdAt(0) == "stick", $"F takes one: '{P.Note}'");
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            int max = P.Inv.StackOf("stick");
            Say(P.Inv.CountOf("stick") == 15 && CountAt(0) == max && CountAt(1) == 15 - max, $"F held takes the rest: places of {CountAt(0)} and {CountAt(1)}: '{P.Note}'");
            Say(Shown(0) == $"stick|{max}" && Shown(1) == $"stick|{15 - max}" && Shown(2) == "|", $"the bar shows {Shown(0)} and {Shown(1)}");
            // the hauling yard keeps the pack quiet; here the pack is asked for its own words
            P.Quiet = false;
            yield return Key1(Key.F);
            Say(P.Inv.CountOf("stick") == 15 && P.Note.Contains("nothing"), $"F with nothing there: '{P.Note}'");
            yield return Stand(Patch(PlaygroundPack.KindlingZ));
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            Say(P.Inv.CountOf("kindling") == 10 && IdAt(2) == "kindling", $"ten kindling: '{P.Note}'");
            Whole("after taking");

            Log("G4 moving, by real clicks");
            yield return Key1(Key.Tab);
            yield return ClickPlace(1);
            Say(P.View.Picked == 1 && P.View.PickedN == 5, "a click picks the 5 sticks");
            yield return ClickPlace(15);
            Say(IdAt(15) == "stick" && CountAt(15) == 5 && P.Inv.Slots[1].Empty, "they lie in the pack's sixth place");
            yield return ClickPlace(0);
            yield return ClickPlace(2);
            Say(IdAt(0) == "kindling" && IdAt(2) == "stick", "sticks and kindling change places");
            yield return ClickPlace(2, true);
            Say(P.View.PickedN == 5, "a right click picks half of ten");
            yield return ClickPlace(20);
            Say(CountAt(2) == 5 && CountAt(20) == 5 && IdAt(20) == "stick", "half goes to an empty place");
            yield return ClickPlace(2, true);
            yield return ClickPlace(0);
            Say(CountAt(2) == 5 && IdAt(0) == "kindling" && P.Note.Contains("half"), $"half onto another kind: nothing moves: '{P.Note}'");
            yield return ClickPlace(15);
            yield return ClickPlace(2);
            Say(CountAt(2) == 10 && P.Inv.Slots[15].Empty, "a stack onto its own kind tops it up");
            yield return ClickPlace(20);
            yield return ClickPlace(2);
            Say(CountAt(2) == 10 && CountAt(20) == 5, "onto a full one: what does not fit stays");
            yield return ClickPlace(20);
            yield return Key1(Key.Tab);
            Say(CountAt(20) == 5 && P.View.Picked < 0, "closed with a stack picked: it is where it was");
            Whole("after moving");

            Log("G5 putting down and taking back");
            yield return Stand(Free);
            yield return Key1(Key.Digit3);
            yield return Key1(Key.Q);
            Say(P.Inv.CountOf("stick") == 14 && P.Nearest() != null && P.Nearest().Id == "stick", $"Q puts one stick down: '{P.Note}'");
            yield return Key1(Key.F);
            Say(P.Inv.CountOf("stick") == 15 && P.Nearest() == null, "F takes it back");
            yield return Key1(Key.Tab);
            yield return ClickPlace(0);
            yield return ClickOut();
            Say(P.Inv.CountOf("kindling") == 0 && P.Nearest() != null && P.Nearest().Things.Count == 10, $"a click outside drops the stack: '{P.Note}'");
            yield return ClickPlace(20, true);
            FreeClimbKeys.Click(new Vector2(P.View.PlateRect.x + 20f, Screen.height - P.View.PlateRect.y - 6f));
            yield return Frames(7);
            Say(P.Inv.CountOf("stick") == 15 && P.View.PickedN == 3, "a click on the pack's plate drops nothing");
            P.View.LeftHigh = 264f;
            var room = P.View.LeftRoom;
            float u = Screen.height / 1080f;
            FreeClimbKeys.Click(new Vector2(room.center.x * u, Screen.height - room.center.y * u));
            yield return Frames(7);
            Say(P.Inv.CountOf("stick") == 15, "a click on the list's room drops nothing");
            P.View.LeftHigh = 0f;
            yield return Key1(Key.Tab);
            float lies = P.Nearest().Go.transform.position.y - H.Ground.SurfaceHeight(P.Nearest().At.x, P.Nearest().At.z);
            Say(Mathf.Abs(lies) < 0.02f, $"it lies on the snow ({lies:0.000} m)");
            yield return Key1(Key.F);
            Say(P.Inv.CountOf("kindling") == 10 && P.Nearest() == null, $"F takes the stack back in one: '{P.Note}'");
            Whole("after dropping");

            Log("G6 full, and a carry limit");
            var filler = new List<int>();
            for (int i = 0; i < P.Inv.Size; i++)
            {
                if (!P.Inv.Slots[i].Empty) continue;
                P.Inv.Slots[i].Id = "filler " + i;
                P.Inv.Slots[i].Things.Add("filler");
                filler.Add(i);
            }
            yield return Stand(Patch(PlaygroundPack.CobbleZ));
            int lay = P.OnGround.Count;
            yield return Key1(Key.F);
            Say(P.OnGround.Count == lay && P.Note.Contains("full"), $"a full pack takes nothing: '{P.Note}'");
            foreach (int i in filler)
            {
                P.Inv.Slots[i].Things.Clear();
                P.Inv.Slots[i].Id = null;
            }
            P.Kinds["cobble"].Most = () => 2;
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            Say(P.Inv.CountOf("cobble") == 2 && P.Note.Contains("2 at most"), $"a kind he carries 2 of at most: '{P.Note}'");
            P.Kinds["cobble"].Most = null;
            Whole("after the full pack");

            Log("G7 on the wall");
            yield return ToWall(PlaygroundFreeClimb.Faces[4].Foot + new Vector3(0f, 0f, -0.9f));
            yield return Go(1.8f);
            Mv(0f, 0f);
            yield return Go(0.5f);
            at = H.Player.transform.position;
            yield return Key1(Key.F);
            Say(P.Note.Contains("wall"), $"F on the wall: '{P.Note}'");
            yield return Key1(Key.Tab);
            int stick = System.Array.FindIndex(P.Inv.Slots, s => s.Id == "stick");
            yield return ClickPlace(stick);
            Tap(Key.Space);
            yield return ClickOut();
            yield return Go(0.5f);
            var low = P.OnGround.Last();
            Say(F.OnWall && (H.Player.transform.position - at).magnitude < 0.05f, $"he hangs where he hung ({(H.Player.transform.position - at).magnitude:0.000} m), Space and the clicks do nothing to him");
            Say(low.Id == "stick" && at.y > 1f && low.At.y < 0.3f, $"a stack dropped from {at.y:0.0} m lies at {low.At.y:0.00} m, {FlatFar(low.At, at):0.0} m from the wall's foot");
            yield return Key1(Key.Tab);
            Mv(0f, 1f);
            yield return Go(0.6f);
            Say(H.Player.transform.position.y > at.y + 0.1f, "closed: he climbs on");
            Mv(0f, 0f);
            Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));
            yield return Stand(low.At + new Vector3(0f, 0f, -0.6f));
            yield return Key1(Key.F);
            Whole("after the wall");

            Log("G8 the picture's places");
            yield return Key1(Key.Tab);
            yield return Frames(3);
            float off = 0f;
            bool cross = false;
            for (int i = 0; i < P.Inv.Size; i++)
            {
                off = Mathf.Max(off, P.View.DrawnOff(i));
                for (int k = 0; k < i; k++) cross |= P.View.PlaceRect(i).Overlaps(P.View.PlaceRect(k));
            }
            var before = P.View.PlateRect;
            P.View.LeftHigh = 352f;
            room = P.View.LeftRoom;
            Say(off < 1.5f && !cross, $"drawn where the clicks find them (at most {off:0.0} px off on {Screen.width} x {Screen.height}), no two overlap");
            Say(before == P.View.PlateRect && room.xMax * u <= before.x, $"the list's room ({room.x:0}, {room.y:0}, {room.width:0} wide) ends left of the pack; the pack did not move");
            P.View.LeftHigh = 0f;
            yield return Key1(Key.Tab);

            yield return PackWeight();

            Log("G9 the switch");
            P.SetCarry(55f, OverLimit.Slow);
            P.Switch(false);
            yield return Frames(3);
            yield return Key1(Key.Tab);
            yield return Key1(Key.Digit6);
            Say(!P.Open && !P.View.IsVisible && H.Course.Lanes[H.LaneAt].Name == PlaygroundHost.NumberLanes[5], "off: no bar, Tab does nothing, the numbers jump to the lanes");
            Say(P.Inv.CountOf("stick") == 15, "what he had is kept");
        }

        static IEnumerator PackSecond()
        {
            yield return PackReady();
            Log("G10 the second Play");
            Tell(first, Statics());
            Say(!P.On && P.LimitKg == 55f && P.Over == OverLimit.Slow, "the switch is off, the limit 55 kg and the rule 'slow', as he left them");
            P.SetCarry(P.Carry.limitKg, P.Carry.over);
            Say(!File.ReadAllText(PackFile).Contains("limit") && !File.ReadAllText(PackFile).Contains("over"), "back at the asset's numbers nothing is kept: new ones from Systems will show");
            P.Switch(true);
            yield return Frames(3);
            P.StandDown();
            P.SetCarry(55f, OverLimit.Slow);
            yield return Frames(3);
            Say(!P.On && !P.View.IsVisible && File.ReadAllText(PackFile).Contains("on=1"), "stood down for the world's pack: off, and the file still says on");
            P.SetCarry(P.Carry.limitKg, P.Carry.over);
            P.Switch(true);
            yield return Frames(3);
            all = new HashSet<object>(P.OnGround.SelectMany(l => l.Things));
            Say(P.Inv.Total == 0 && P.Inv.Selected == -1 && !P.Open && all.Count == 63, $"an empty pack, {all.Count} things on the ground");
            H.GoToLane(H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane), -3f);
            yield return Stand(Patch(PlaygroundPack.StickZ));
            yield return Key1(Key.F);
            yield return Key1(Key.Tab);
            Say(P.Open && P.Inv.CountOf("stick") == 1, "F takes, Tab opens");
            yield return ClickPlace(0);
            yield return ClickPlace(12);
            Say(IdAt(12) == "stick", "a click moves");
            yield return ClickPlace(12);
            yield return ClickOut();
            yield return Key1(Key.Tab);
            Say(!P.Open && H.Input.enabled && P.Inv.Total == 0, "dropped and closed, once each: nothing of the first Play listens too");
            Whole("second Play");
        }

        // ---- the playground as he plays it: the world's rigs stand there, and the one pack is the world's ----
        static LoopInventory wBag;
        static InventoryView wView;
        static bool WOpen => wView.Open || wBag.PackShown;
        static IEnumerator WClick(Rect r)
        {
            FreeClimbKeys.Click(Mid(r));
            yield return Frames(7);
        }
        static float wWent;
        static Vector3 wStand;
        // W for a second: how far he comes
        static IEnumerator WWalk()
        {
            // the same flat place every time
            H.Player.Place(wStand, 0f);
            yield return Go(0.3f);
            var a = H.Player.transform.position;
            Mv(0f, 1f);
            yield return Go(1f);
            Mv(0f, 0f);
            wWent = FlatFar(a, H.Player.transform.position);
            yield return Go(0.5f);
        }
        public static void PackWorld()
        {
            more = null;
            PackBegin("packworld", PackWorldRun());
        }
        static IEnumerator PackWorldRun()
        {
            yield return Ready();
            PlaygroundWorld pw = null;
            yield return Go(60f, () => (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) && pw.Started);
            yield return Go(3f);
            wBag = Object.FindAnyObjectByType<LoopInventory>();
            wView = GE.Survival.Hud.GameHud.Get().Pack;
            Say(pw && pw.Started && wBag && wBag.Inv != null && wView, "the playground is up with the world's rigs, the pack screen is there");
            var own = H.GetComponent<PlaygroundPack>();
            Say(own && !own.On && !own.View, "the playground's own test pack stands down and has no screen");
            Say(wView.Inv == wBag.Inv, "the pack screen and the bar show HIS things");
            var inv = wBag.Inv;
            int axe = System.Array.FindIndex(inv.Slots, s => s.Id == "axe");
            int fire = System.Array.FindIndex(inv.Slots, s => s.Id == LoopInventory.Match);
            Say(axe >= 0 && fire >= 0 && wView.IconOf("axe") && wView.Written(fire).EndsWith("|" + inv.Slots[fire].Count), $"the axe he is given is at place {axe + 1}, with its picture; the matches at {fire + 1}, their number shown '{(fire >= 0 ? wView.Written(fire) : "")}'");
            yield return Frames(5);
            wStand = H.Player.transform.position;

            // the number keys are the item bar, with the test panel open and closed
            for (int k = 0; k < 2; k++)
            {
                string panel = H.ShowReadout ? "open" : "closed";
                int lane = H.LaneAt;
                yield return Key1(Key.Digit6);
                Say(inv.Selected == 5 && H.LaneAt == lane, $"test panel {panel}: 6 picks the bar's sixth place ({inv.Selected + 1}), no lane jump");
                yield return Key1(Key.Digit6);
                Say(inv.Selected == -1 && H.LaneAt == lane, $"test panel {panel}: 6 again, hands empty");
                yield return Key1(Key.Backquote);
            }
            yield return WWalk();
            Say(wWent > 0.5f, $"he walks ({wWent:0.0} m)");

            Tap(Key.Tab);
            yield return Go(0.5f);
            Say(WOpen && wView.Open, "Tab opens it");
            yield return WWalk();
            Say(wWent < 0.05f, $"W while it is open: he stands ({wWent:0.00} m)");
            int free = System.Array.FindLastIndex(inv.Slots, s => s.Empty);
            int many = fire >= 0 ? inv.Slots[fire].Count : 0;
            yield return WClick(wView.PlaceRect(fire));
            Say(wView.Picked == fire && wView.PickedN == many, $"one click picks the {many} matches (picked place {wView.Picked + 1}, {wView.PickedN})");
            yield return WClick(wView.PlaceRect(free));
            Say(inv.Slots[free].Id == LoopInventory.Match && inv.Slots[free].Count == many && inv.Slots[fire].Empty && wView.Picked < 0, $"one click lays them in place {free + 1}");
            yield return WClick(wView.PlaceRect(free));
            yield return WClick(wView.PlaceRect(fire));
            Say(inv.Slots[fire].Id == LoopInventory.Match && inv.Slots[free].Empty, "and back again");
            int lie = wBag.Bundles.Count;
            yield return WClick(wView.PlaceRect(fire));
            yield return ClickOut();
            Say(inv.CountOf(LoopInventory.Match) == 0 && wBag.Bundles.Count == lie + 1, $"a click outside drops them, once ({wBag.Bundles.Count - lie} bundle)");

            yield return Key1(Key.Escape);
            bool shut = !WOpen;
            yield return Go(0.5f);
            Say(shut && !WOpen, "Esc closes it and it stays closed");
            yield return WWalk();
            Say(H.Input.enabled && wWent > 0.5f, $"after Esc he walks ({wWent:0.0} m)");
            for (int k = 0; k < 2; k++)
            {
                yield return Key1(Key.Tab);
                Say(WOpen == (k == 0), k == 0 ? "Tab opens it again" : "Tab closes it");
            }
            yield return WWalk();
            Say(H.Input.enabled && wWent > 0.5f, $"after Tab he walks ({wWent:0.0} m)");
            yield return Key1(Key.Tab);
            yield return Key1(Key.Backquote);
            yield return Go(0.3f);
            Say(!WOpen && H.ShowReadout, "` while it is open: the pack closes, the test panel opens");
            yield return Key1(Key.Backquote);
            yield return WWalk();
            Say(H.Input.enabled && !H.ShowReadout && wWent > 0.5f, $"and he walks ({wWent:0.0} m)");

            // what makes something from the pack closes it by itself
            yield return Key1(Key.Tab);
            yield return WClick(wView.HandRect(1));
            yield return Go(0.5f);
            Say(!WOpen, "a click on Bench closes the pack");
            yield return WWalk();
            Say(H.Input.enabled && wWent > 0.5f, $"after the click on Bench he walks ({wWent:0.0} m)");
            Say(wView.Inv == wBag.Inv && !own.On, "at the end still his things, the test pack still down");
        }

        // ---- the pictures ----
        public static void PackStills()
        {
            more = null;
            PackBegin("packstills", PackPictures());
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Pack1 1920x1080");
        }
        static IEnumerator PackPicture(string name)
        {
            yield return Frames(4);
            ScreenCapture.CaptureScreenshot(PackOut + name + ".png");
            yield return Frames(4);
            Log($"   {name}: {Screen.width} x {Screen.height}");
        }
        static IEnumerator PackPictures()
        {
            yield return PackReady();
            H.GoToLane(H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane), -3f);
            Cursor.lockState = CursorLockMode.None;
            yield return Go(4.5f);
            yield return PackPicture("day_test_panel");
            yield return Key1(Key.Backquote);
            yield return Stand(Patch(PlaygroundPack.StickZ) + new Vector3(0.4f, 0f, -1.4f));
            yield return PackPicture("day_closed_sticks");
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Stand(Patch(PlaygroundPack.KindlingZ));
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Stand(Patch(PlaygroundPack.CobbleZ));
            FreeClimbKeys.Hold(Key.F, true);
            yield return Go(0.6f);
            FreeClimbKeys.Hold(Key.F, false);
            yield return Frames(6);
            yield return Key1(Key.Digit1);
            yield return Key1(Key.Tab);
            yield return ClickPlace(1);
            yield return ClickPlace(14);
            yield return Go(3f);
            yield return PackPicture("day_open");
            yield return ClickPlace(0, true);
            yield return PackPicture("day_open_half_picked");
            yield return ClickOut();
            yield return Key1(Key.Tab);
            yield return PackPicture("day_dropped_bundle");
            Light("night");
            yield return Go(3f);
            yield return PackPicture("night_closed");
            yield return Key1(Key.Tab);
            yield return PackPicture("night_open");
            yield return Key1(Key.Tab);
            Light("day");
            yield return Stand(Patch(PlaygroundPack.StoneZ) + new Vector3(0.4f, 0f, -1.2f));
            yield return Go(3f);
            yield return PackPicture("day_stones");
            foreach (float z in new[] { PlaygroundPack.StoneZ, PlaygroundPack.MetalZ })
            {
                yield return Stand(Patch(z));
                FreeClimbKeys.Hold(Key.F, true);
                yield return Go(0.6f);
                FreeClimbKeys.Hold(Key.F, false);
            }
            // F held stops at the limit: two taps more bring him over it
            yield return Frames(6);
            yield return Key1(Key.F);
            yield return Key1(Key.F);
            yield return Go(3f);
            Say(P.TooHeavy, $"for the picture he is over it: {P.Kg:0.0} kg");
            yield return PackPicture("day_too_heavy_closed");
            yield return Key1(Key.Tab);
            yield return ClickPlace(System.Array.FindIndex(P.Inv.Slots, s => s.Id == "kindling"));
            yield return PackPicture("day_too_heavy_open");
            Say(P.View.TitleGap > 20f, $"the title and the weight do not touch ({P.View.TitleGap:0} px between them)");
            Log($"   open: the mouse is {Cursor.lockState}");
            yield return Key1(Key.Escape);
            Log($"   closed with Esc: the mouse is {Cursor.lockState}");
            Say(!P.Open && H.Input.enabled && Cursor.lockState == CursorLockMode.Locked, "in a window, Esc closes the pack and the mouse is his view again");
        }
    }
}
