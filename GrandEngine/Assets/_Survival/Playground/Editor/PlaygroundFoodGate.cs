using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Food;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // FOOD-1's gate: the real playground in Play, real keys, two Plays in one Unity (domain reload off, as the director plays).
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Food   (no -quit, no -nographics). Writes reports/food1/food_gate.txt
    public static partial class FreeClimbGate
    {
        static PlaygroundFood E;
        static PlaygroundFreeClimb C;
        static string FoodOut => Path.GetFullPath(Application.dataPath + "/../../reports/food1/");
        static string FoodFile => Path.GetFullPath(Application.dataPath + "/../Temp/food_gate_rows.txt");

        public static void Food()
        {
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "food";
            Directory.CreateDirectory(Out);
            Directory.CreateDirectory(FoodOut);
            if (File.Exists(FoodFile)) File.Delete(FoodFile);
            System.Environment.SetEnvironmentVariable("PLAYGROUND_FOOD_FILE", FoodFile);
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            Log($"-- FOOD-1, two Plays in one Unity; domain reload is {(off ? "off, as he plays" : "ON")}");
            if (!off) Fail("domain reload is on: the second Play proves nothing");
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            plays = 1;
            more = FoodNext;
            jobs.Clear();
            jobs.Push(FoodFirst());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static bool FoodNext()
        {
            if (over != 0 || plays == 3)
            {
                bool ok = over == 0 && errors == 0 && fails.Count == 0;
                File.WriteAllText(FoodOut + "food_gate.txt", log + $"errors logged: {errors} {firstError}\n{(ok ? "GATE PASSED" : "GATE FAILED")}\n" + string.Join("\n", fails.Select(f => "   FAIL " + f)));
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
            jobs.Push(FoodSecond());
            over = -1;
            EditorApplication.isPlaying = true;
            return true;
        }

        static void Say(bool ok, string s)
        {
            Log($"   {(ok ? "ok  " : "FAIL")} {s}");
            if (!ok) Fail(s);
        }
        static void Num(string what, float got, float want, float within) => Say(Mathf.Abs(got - want) <= within, $"{what}: {got:0.00} (wanted {want:0.00}, within {within:0.00})");
        static void Row(string key, float v) => E.Tune.Find(key).Set(v);
        static IEnumerator FoodReady()
        {
            yield return Ready();
            E = H.GetComponent<PlaygroundFood>();
            C = H.GetComponent<PlaygroundFreeClimb>();
            yield return Frames(3);
        }
        static IEnumerator Stand(Vector3 at, float yaw = 0f)
        {
            Mv(0f, 0f);
            at.y = H.Course.Data.SurfaceHeight(at.x, at.z) + 0.05f;
            H.GoTo(at, yaw);
            H.Player.Yaw = yaw;
            H.Camera.Yaw = yaw;
            yield return Go(0.6f, () => false);
        }
        static float CampX => H.Course.Lanes.First(l => l.Name == PlaygroundHost.FirstLane).X;
        // a free place: in the camp's line, away from the fire, the post and the roof
        static Vector3 Free => new Vector3(CampX - 14f, 0f, PlaygroundFoodCamp.Z);
        static Vector3 ByFire => new Vector3(CampX, 0f, PlaygroundFoodCamp.Z + 1.5f);
        static IEnumerator Healed(float s, float[] rate)
        {
            float h = C.Health, t = 0f;
            while (t < s)
            {
                yield return null;
                t += Time.deltaTime;
            }
            rate[0] = (C.Health - h) / t;
        }
        static IEnumerator WaitOut() { yield return Go(30f, () => E.Rules.HurtWait <= 0f); }

        // the same keys from the same place: what he does with the food part switched off must be what he does without it
        static IEnumerator Walked(List<float> r)
        {
            H.GoToLane(H.LaneAt, -14f);
            H.Player.Yaw = 0f;
            H.Camera.Yaw = 0f;
            yield return Go(1f);
            Mv(0f, 1f);
            FreeClimbKeys.Hold(Key.LeftShift, true);
            yield return Go(2f);
            FreeClimbKeys.Hold(Key.LeftShift, false);
            Mv(1f, 0f);
            yield return Go(0.5f);
            Mv(0f, 0f);
            foreach (var k in new[] { Key.E, Key.Z, Key.X, Key.Q })
            {
                Tap(k);
                yield return Frames(6);
            }
            yield return Go(0.5f);
            var p = H.Player.transform.position;
            r.AddRange(new[] { p.x, p.y, p.z, H.Body.Stamina, C.Health, H.Player.Rules != null ? 1f : 0f });
        }
        static Dictionary<string, int> Names() => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).GroupBy(t => t.root.name + "/" + t.name).ToDictionary(g => g.Key, g => g.Count());
        // what a tuning file needs to be written is real time; the bot's frames run faster than that
        static IEnumerator Real(float s)
        {
            double until = EditorApplication.timeSinceStartup + s;
            while (EditorApplication.timeSinceStartup < until) yield return null;
        }
        static int Things() => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        static float Far(List<float> a, List<float> b) => a.Zip(b, (x, y) => Mathf.Abs(x - y)).Max();

        static IEnumerator FoodFirst()
        {
            yield return FoodReady();
            var statics = Statics();
            first = statics;
            H.GoToLane(H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane), -3f);
            Log("G1 the switch is off");
            Say(E && !E.Place.On && !E.Camp, "off when new, nothing built");
            int things = Things();
            List<float> a = new List<float>(), b = new List<float>(), d = new List<float>();
            E.enabled = false;
            yield return Walked(a);
            yield return Walked(a = new List<float>());
            E.enabled = true;
            yield return Walked(b);
            Say(Far(a, b) < 0.02f, $"a walk, a run and the four keys: the same with and without the part (largest difference {Far(a, b):0.0000})");
            int offThings = Things();
            var offNames = Names();

            Log("G2, G3 the food, by its keys");
            Row("on", 1f);
            yield return Frames(3);
            Say(E.Camp && E.Camp.FireKw > 1f, $"on: the camp stands, the fire gives {(E.Camp ? E.Camp.FireKw : 0f):0.0} kW, {Things() - offThings} things more");
            yield return Take(0);
            yield return Take(0);
            yield return Take(1);
            Say(E.Has(0) == 2 && E.Has(1) == 1, $"F took {E.Has(0)} tins and {E.Has(1)} bar into the pack");
            Say(E.Pack.Inv.Total == 3 && Mathf.Abs(E.Pack.Kg - 2.5f) < 0.01f, $"they weigh {E.Pack.Kg:0.0} kg there (the table: 1, 1 and 0.5)");
            Tap(Key.Z);
            yield return Frames(6);
            Say(!E.Rules.Eating && E.Note.Contains("in the hand"), $"Z with empty hands: '{E.Note}'");
            yield return Stand(ByFire);
            Log($"   by the fire he feels {E.Man.FeltC:0.0} degrees; 6 m off {E.Camp.FireC(ByFire + new Vector3(0f, 0f, 4.5f)):0.0}, 12 m off {E.Camp.FireC(ByFire + new Vector3(0f, 0f, 10.5f)):0.0}");
            yield return Hand(0);
            Tap(Key.E);
            yield return Frames(6);
            Say(E.Camp.Heating.Count == 1 && E.Has(0) == 1, $"E set the tin in his hand by the fire (the movement takes {H.Mix.Settings.act.reachS:0.0} s)");
            float t = Time.time;
            yield return Go(30f, () => E.Camp.HotOne != null);
            Num("the tin is hot after, s", Time.time - t, 20f, 0.3f);
            t = Time.time;
            Tap(Key.Z);
            bool armsEat = false, heldTin = false;
            yield return Go(6f, () =>
            {
                armsEat |= H.Mix.Acting == ArmAct.Eat;
                heldTin |= H.Mix.ActHand.childCount > 0;
                return E.Rules.Fed;
            });
            Num("eaten after, s", Time.time - t, 3f, 0.15f);
            Say(armsEat && heldTin, $"his arms eat ({armsEat}), the tin is in his left hand ({heldTin})");
            Say(E.Rules.FedHot && E.Rules.Meal == 0 && E.Camp.Heating.Count == 0 && E.Has(0) == 1, "he is fed hot by the tin; the one in the pack is still there");
            Num("it lasts, s", E.Rules.Left, 90f, 0.1f);
            Num("it warms, degrees", E.Rules.MealC, 4f, 0.01f);
            Tap(Key.Z);
            yield return Frames(6);
            Say(!E.Rules.Eating && E.Note.Contains("hot meal"), $"a cold tin over a hot one: '{E.Note}'");
            yield return Go(1.6f);
            Say(E.Hud.Tiles.Count == 2 && E.Hud.Tiles[0].What == FoodHud.Tile.FedHot && E.Hud.Tiles[1].What == FoodHud.Tile.Heated, "the row: " + string.Join(", ", E.Hud.Tiles.Select(x => x.What)));
            Say(E.Hud.FedTime == FoodHud.Clock(E.Rules.Left) || E.Hud.FedTime.StartsWith("1:2"), $"the countdown reads {E.Hud.FedTime} with {E.Rules.Left:0.0} s left");
            Say(H.Mix.ActHand.childCount == 0, "his hand is empty again");
            Tap(Key.Tab);
            yield return Frames(6);
            var room = E.Pack.View.LeftRoom;
            // the batch window is narrow, so the shapes of real screens are asked for by themselves
            float u = Screen.height / 1080f;
            var pack = E.Pack.View.PlateRect;
            Say(E.Pack.Open && E.Hud.ListHigh == 176f && room.height == 176f && room.x == 40f && Mathf.Abs(room.y * u - pack.y) < 1f && room.xMax * u <= pack.x, $"the pack open: two states listed left of it, level with it, {room}: '{E.Hud.Line(FoodHud.Tile.FedHot)}'");
            // the room left of the pack follows from the pack's own width, by the same sum as the game's
            float Room(float screen) => Mathf.Clamp(screen * 0.5f - pack.width / u * 0.5f - 12f - 40f, 0f, 565f);
            Say(Mathf.Abs(Room(Screen.width / u) - room.width) < 1f, $"this window's room by that sum: {Room(Screen.width / u):0} (the game's {room.width:0})");
            foreach (var (shape, wide, least) in new[] { ("16:9", Room(1920f), 20f), ("16:10", Room(1728f), 15f), ("this window", room.width, 8f) })
                foreach (FoodHud.Tile tile in System.Enum.GetValues(typeof(FoodHud.Tile)))
                {
                    float px = E.Hud.LinePx(tile, wide, 1f), end = FoodHud.ListTextX + E.Hud.TextWide(E.Hud.Line(tile), px, 1f);
                    Say(px >= least && end <= wide, $"{shape}: the line of {tile} ends at {end:0} of {wide:0}, letters {px:0} px");
                }
            Tap(Key.Tab);
            yield return Frames(6);
            Say(!E.Pack.Open && E.Pack.View.LeftHigh == 0f, "closed: the list is gone");
            // the walker's own refill is the same in both seconds, so the difference is the meal's
            var gain = new float[2];
            for (int i = 0; i < 2; i++)
            {
                Row("tin.hotStamina", i == 0 ? 0f : 2f);
                H.Body.Stamina = 20f;
                yield return Go(1f);
                float s0 = H.Body.Stamina;
                t = Time.time;
                yield return Go(2f);
                gain[i] = (H.Body.Stamina - s0) / (Time.time - t);
            }
            Num("a hot tin gives stamina a second", gain[1] - gain[0], 2f, 0.1f);
            // a moved foot breaks it off, nothing is lost
            Row("tin.hotS", 5f);
            yield return Go(100f, () => !E.Rules.Fed);
            Row("tin.hotS", 90f);
            yield return Stand(Free);
            yield return Hand(1);
            Tap(Key.Z);
            yield return Go(1f);
            int packed = Foods;
            Say(E.Rules.Eating, "he begins a cold one away from the fire");
            Mv(0f, 1f);
            yield return Go(0.5f);
            Mv(0f, 0f);
            Say(!E.Rules.Eating && !E.Rules.Fed && Foods == packed, "he walks: broken off, nothing eaten");
            yield return Go(0.8f);
            // put down in the middle of it: nothing is eaten, it lies there, and F takes it up again
            Tap(Key.Z);
            yield return Go(1f);
            Tap(Key.Q);
            yield return Frames(6);
            Say(!E.Rules.Eating && !E.Rules.Fed && Foods == packed - 1, $"put down while he eats it: '{E.Note}'");
            Tap(Key.F);
            yield return Frames(6);
            Say(Foods == packed, "F takes it up again");
            yield return Hand(1);
            int kind = E.FoodInHand;
            Tap(Key.Z);
            yield return Go(5f, () => E.Rules.Fed);
            Say(E.Rules.Fed && !E.Rules.Hot && E.Rules.MealC == 0f && Foods == packed - 1, $"cold {E.Settings.foods[kind].name}: fed cold, no warmth");
            Num("it lasts, s", E.Rules.Left, E.Settings.foods[kind].coldS, 0.1f);

            Log("G4 the injector");
            yield return Take(-1);
            yield return Take(-1);
            yield return Take(-1);
            Say(E.Rules.Injectors == 2, $"he took 3 times and carries {E.Rules.Injectors}: '{E.Pack.Note}'");
            yield return Stand(new Vector3(CampX + PlaygroundFoodCamp.DummyX - 1f, 0f, PlaygroundFoodCamp.Z));
            yield return Go(12f, () => C.Health < 50f);
            float low = C.Health;
            int bites = E.Bites;
            Say(bites >= 4 && low < 50f && low > 20f, $"the post bit {bites} times, health {low:0}");
            // the meal's own healing is not to be counted here
            Row("fedHealth", 0f);
            // the lane's bare run-up: in the snow beside it he cannot run at all
            yield return Stand(new Vector3(CampX, 0f, -15f));
            C.AddHealth(low - C.Health);
            Mv(0f, 1f);
            FreeClimbKeys.Hold(Key.LeftShift, true);
            yield return Go(3f, () => H.Player.Speed > H.Player.Settings.walkSpeed + 1f);
            float ran = H.Player.Speed;
            float before = C.Health;
            Say(E.Rules.HurtWait > 0f, $"he was hurt {5f - E.Rules.HurtWait:0.0} s ago");
            FreeClimbKeys.Aim(true);
            t = Time.time;
            Tap(Key.X);
            float slowest = 99f;
            bool aimed = false, climbOn = false, armsInject = false;
            yield return Go(3f, () =>
            {
                armsInject |= H.Mix.Acting == ArmAct.Inject && H.Mix.ActHand.childCount > 0;
                if (E.Rules.Injecting && E.Rules.InjectShare > 0.1f)
                {
                    aimed |= H.Mix.Aiming;
                    climbOn |= F.enabled;
                }
                if (E.Rules.InjectShare > 0.6f) slowest = Mathf.Min(slowest, H.Player.Speed);
                return E.Rules.Injectors == 1;
            });
            Num("used after, s", Time.time - t, 1f, 0.12f);
            Say(ran > slowest + 0.8f && slowest < H.Player.Settings.walkSpeed + 0.3f && slowest > 0.5f, $"with the run key down he slows from {ran:0.0} to {slowest:0.0} m/s and still walks (walk speed {H.Player.Settings.walkSpeed:0.0})");
            Say(!aimed && !climbOn, "he does not aim and takes hold of nothing meanwhile");
            Say(armsInject, "his left arm does it, the injector in the hand");
            Num("the wait begins, s", E.Rules.Wait, 15f, 0.1f);
            yield return Go(0.4f);
            Say(E.Hud.WaitTime == "0:15" && F.enabled, $"the square: count {E.Rules.Injectors}, wait {E.Hud.WaitTime}, shot left {E.Rules.FlowShare:P0}; climbing is back");
            float again = H.Player.Speed;
            yield return Go(0.6f);
            again = H.Player.Speed;
            Mv(0f, 0f);
            yield return Go(1.7f);
            FreeClimbKeys.Aim(false);
            FreeClimbKeys.Hold(Key.LeftShift, false);
            Mv(0f, 0f);
            Num("health it gave", C.Health - before, 50f, 1.5f);
            Say(again > slowest + 0.8f, $"he runs again after it ({again:0.0} m/s)");
            Row("fedHealth", 0.4f);
            Tap(Key.X);
            yield return Frames(6);
            Say(!E.Rules.Injecting && E.Rules.Injectors == 1, $"a second one at once: '{E.Note}'");
            yield return Go(16f, () => E.Rules.Wait <= 0f);
            Num("the next is ready after, s", Time.time - t, 16f, 0.2f);

            Log("G5, G6 warmth heals, and waits after a hurt");
            var rate = new float[1];
            yield return Go(200f, () => !E.Rules.Fed);
            foreach (var (air, want) in new[] { (0f, 0f), (8f, 0.32f), (17f, 0.68f), (20f, 0.8f), (35f, 1f) })
            {
                Row("air", air);
                yield return Stand(Free);
                C.AddHealth(40f - C.Health);
                yield return Frames(2);
                yield return WaitOut();
                yield return Healed(3f, rate);
                Num($"at {air:+0;-0;0} degrees, health a second", rate[0], want, 0.02f);
            }
            Row("air", 17f);
            yield return Stand(new Vector3(CampX + PlaygroundFoodCamp.DummyX - 1.2f, 0f, PlaygroundFoodCamp.Z));
            int at = E.Bites;
            yield return Go(4f, () => E.Bites > at);
            H.Player.Place(new Vector3(Free.x, H.Course.Data.SurfaceHeight(Free.x, Free.z) + 0.05f, Free.z), 0f);
            t = Time.time;
            float h0 = C.Health;
            yield return Go(9f, () => C.Health > h0 + 0.001f);
            Num("after a bite of 14 the first healing comes, s", Time.time - t, 5f, 0.1f);
            // a real fall: off the 12 m wall with no stamina
            yield return ToWall(PlaygroundFreeClimb.TallFoot + new Vector3(0f, 0f, -0.9f));
            Mv(0f, 1f);
            yield return Go(20f, () => H.Player.transform.position.y >= 5f);
            yield return WaitOut();
            h0 = C.Health;
            H.Body.Stamina = 0.01f;
            yield return Go(8f, () => C.Health < h0 - 2f);
            float fell = h0 - C.Health;
            yield return Frames(2);
            Mv(0f, 0f);
            Say(fell > 2f && E.Rules.HurtWait > 4.8f, $"a fall off the wall took {fell:0} and starts the same wait ({E.Rules.HurtWait:0.0} s)");
            yield return Go(9f, () => OnFeet && !F.IsDown);
            Tap(Key.N);
            yield return Frames(5);

            Log("the cold, a roof, death");
            Row("air", -30f);
            yield return Stand(Free);
            float w0 = E.Man.Warmth100;
            yield return Go(3f);
            Num("at -30 warmth goes, a second", (E.Man.Warmth100 - w0) / 3f, -3.12f, 0.1f);
            E.Man.SetWarmth(0f);
            yield return WaitOut();
            yield return Healed(3f, rate);
            Num("at no warmth the cold takes, a second", rate[0], -3.12f * 1.5f, 0.15f);
            Say(E.Rules.HurtWait <= 0f, "what the cold takes is no hurt: no wait");
            yield return Stand(new Vector3(CampX + PlaygroundFoodCamp.RoofX, 0f, PlaygroundFoodCamp.Z));
            yield return Go(1.4f);
            Say(E.Hud.Tiles.Exists(x => x.What == FoodHud.Tile.Sheltered), "under the roof the row shows Sheltered");
            Row("air", 0f);
            E.Man.SetWarmth(100f);
            Row("bite", 60f);
            yield return Stand(new Vector3(CampX + PlaygroundFoodCamp.DummyX - 1f, 0f, PlaygroundFoodCamp.Z));
            yield return Go(4f);
            Num("health stops at", C.Health, 1f, 0.05f);
            Row("stopsAt1", 0f);
            yield return Go(3f, () => E.Dead);
            Say(E.Dead && H.Mix.Dead, "with that row off he dies");
            t = Time.time;
            yield return Go(6f, () => !E.Dead);
            Num("he begins again after, s", Time.time - t, 3f, 0.1f);
            yield return Frames(3);
            Say(!H.Mix.Dead && C.Health > 99f && Foods == 0 && E.Rules.Injectors == 0 && H.Player.transform.position.z > -4f, $"on his feet at the start: health {C.Health:0}, nothing carried");

            Log("the switch goes off again");
            yield return Take(0);
            yield return Hand(0);
            Tap(Key.Q);
            yield return Frames(4);
            yield return Take(1);
            Row("on", 0f);
            yield return Frames(4);
            Say(E.Pack.Inv.Total == 0 && !E.Pack.OnGround.Exists(l => l.Id == "tin" || l.Id == "bar" || l.Id == "officer" || l.Id == "injector"), "no food in the pack and none on the ground, the put down tin neither");
            var left = Names().Where(n => !offNames.TryGetValue(n.Key, out int was) || n.Value > was).ToList();
            var ours = left.Where(n => !n.Key.StartsWith("Sfx/") && !n.Key.Contains("/Snow prints ") && !n.Key.EndsWith("/act hand")).ToList();
            Say(!E.Camp && ours.Count == 0, $"the camp is gone; new since before it, besides the sound player and his tracks in the snow: {(ours.Count == 0 ? "nothing" : string.Join(", ", ours.Select(n => n.Key + " x" + n.Value)))}");
            yield return Walked(d);
            Say(Far(a, d) < 0.02f, $"the walk is the one from before ({Far(a, d):0.0000})");
            // for the next Play
            foreach (var r in E.Tune.Rows) r.Set(r.Built);
            Row("on", 1f);
            Row("bite", 20f);
            Row("tin.hotC", 6f);
            Row("injCarry", 3f);
            yield return Real(1f);
            Say(File.Exists(FoodFile) && File.ReadAllText(FoodFile).Contains("tin.hotC=6"), "the rows are written: " + (File.Exists(FoodFile) ? File.ReadAllText(FoodFile).Replace("\n", ", ") : "-"));
            // Play stops in the middle of a use: nothing gets to end tidily
            yield return Take(-1);
            C.AddHealth(-30f);
            Tap(Key.X);
            yield return Go(0.5f);
            Log($"   Play is stopped {(E.Rules.Injecting ? "in the middle of an injection" : "")}");
        }
        static int Foods => E.Has(0) + E.Has(1) + E.Has(2);
        // the bar's place with this food, by its number key
        static IEnumerator Hand(int food)
        {
            string id = E.Settings.foods[food].id;
            int at = System.Array.FindIndex(E.Pack.Inv.Slots, x => x.Id == id);
            if (at < 0 || at > 9)
            {
                Say(false, $"no {id} on the bar");
                yield break;
            }
            // with the test panel open 1 to 0 jump to the lanes
            if (H.ShowReadout)
            {
                Tap(Key.Backquote);
                yield return Frames(6);
            }
            if (E.Pack.Inv.Selected != at) Tap(at == 9 ? Key.Digit0 : Key.Digit1 + at);
            yield return Frames(6);
        }
        // next to a thing of this kind that lies there, and F
        static IEnumerator Take(int food)
        {
            var t = E.Camp.Things.Find(x => x.Food == food && x.There);
            if (t == null)
            {
                Say(false, $"no thing of kind {food} lies there");
                yield break;
            }
            yield return Stand(t.At);
            Tap(Key.F);
            yield return Frames(6);
        }

        static IEnumerator FoodSecond()
        {
            yield return FoodReady();
            Log($"G8, G9 the second Play, ready at {Time.time:0.0} s");
            Tell(first, Statics());
            Say(E.Place.On && E.Camp, "the switch is on, as it was left");
            Say(E.Place.Bite == 20f && E.Settings.foods[0].hotC == 6f && E.Settings.injCarry == 3f && E.Tune.Changed == 4, $"the three numbers are as they were left ({E.Tune.Changed} rows changed)");
            Say(Foods == 0 && E.Rules.Injectors == 0 && !E.Rules.Fed && C.Health > 99f && F.enabled, "he himself is new: nothing carried, not fed, unhurt");
            yield return Take(0);
            yield return Take(-1);
            yield return Stand(Free);
            yield return Hand(0);
            Tap(Key.Z);
            yield return Go(5f, () => E.Rules.Fed);
            Say(E.Rules.Fed && !E.Rules.Hot, "he eats at once");
            C.AddHealth(-60f);
            yield return Frames(2);
            Tap(Key.X);
            float h = C.Health;
            yield return Go(3.8f);
            Num("and the injector gives", C.Health - h, 50f, 1.5f);
            E.Tune.BackToBuilt();
            yield return Real(1f);
            Say(E.Place.On && E.Tune.Changed == 1 && File.ReadAllText(FoodFile) == "on=1", "'all as built' puts the numbers back and leaves the switch");
        }
    }
}
