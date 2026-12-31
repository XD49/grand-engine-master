using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // HAUL-WEIGHT-1: hauling by weight in the playground, by real keys. What the gate sets itself is said in its line.
    //   Unity -batchmode -nographics -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.HaulWeightGate -logFile <log>
    public static partial class LoopTools
    {
        public static void HaulWeightGate() => GateGo(HaulWeightRun(), PlaygroundTools.ScenePath, () =>
        {
            GateInput.StopToTurn = true;
            System.Environment.SetEnvironmentVariable(HaulYard.OffKey, "on");
            PlaygroundTools.MakeScene();
        });

        // BATCH STAND-IN, as the crash gates have it: without a window the Input System is not updated and no cursor can be locked.
        // It is pumped once at the start of each frame, the cursor counts as taken, and the gate's left button goes to the axe's hook.
        [DefaultExecutionOrder(-32000)]
        sealed class HwPump : MonoBehaviour
        {
            LoopCraft craft;
            void Update()
            {
                InputSystem.Update();
                if (!craft) craft = FindAnyObjectByType<LoopCraft>();
                var mouse = UnityEngine.InputSystem.Mouse.current;
                if (craft) craft.GateChop = mouse != null && mouse.leftButton.isPressed && craft.AxeInHand && !craft.PlacingBench && !craft.ListShown;
            }
        }
        static void HwPumpOn()
        {
            if (!Application.isBatchMode) return;
            var mine = Object.Instantiate(InputSystem.settings);
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings = mine;
            var go = new GameObject("gate input pump (batch)") { hideFlags = HideFlags.HideAndDontSave };
            go.AddComponent<HwPump>();
            CursorGate.Driven = true;
            Debug.Log("LOOPC batch stand-in: input pumped once a frame, the cursor counts as taken, the axe by its gate hook");
        }

        static float hwSpeed;
        static float hwLoad;
        static Vector3 hwCamp;
        static bool hwBack;
        // his steady walk along a flat strip behind the camp, the snow's and the wind's own share taken out
        static IEnumerator HwWalk(string what)
        {
            var o = O;
            var pl = o.Valley.Player;
            var body = pl.GetComponent<MoveBody>();
            var from = hwCamp + new Vector3(hwBack ? 24f : 2f, 0f, -9f);
            var to = hwCamp + new Vector3(hwBack ? 2f : 24f, 0f, -9f);
            hwBack = !hwBack;
            yield return Walk(from, 0.6f, 200f);
            to.y = o.Valley.Ground.SurfaceHeight(to.x, to.z) + 1.4f;
            yield return GateInput.LookAt(o.Valley.Camera, to, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(2.5f);
            float sum = 0f;
            float load = 0f;
            int n = 0;
            float end = Time.time + 4f;
            while (Time.time < end)
            {
                sum += Flat(pl.FlatVelocity).magnitude / Mathf.Max(0.01f, body.SnowShare * body.WindShare);
                load += body.LoadShare;
                n++;
                yield return null;
            }
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.8f);
            hwSpeed = sum / Mathf.Max(1, n);
            hwLoad = load / Mathf.Max(1, n);
            Debug.Log($"LOOPC speed, {what}: {hwSpeed:0.00} m/s (snow and wind taken out), load share {hwLoad:0.000}, counted {pl.CarriedKg:0.0} kg");
        }
        // he stands at the sledge's back (or front), on the camp's side, and looks at the load
        static IEnumerator HwAtSledge(LoopHaul h, bool front)
        {
            var s = h.TheSledge;
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            var at = s.At + turn * new Vector3(0.9f, 0f, front ? 1.3f : -0.7f);
            yield return Walk(at, 0.25f, 90f);
            yield return Aim(s.At + turn * new Vector3(0f, 0.3f, front ? 0.5f : -0.3f), 1f);
            yield return Frames(4);
        }
        // every loaded piece keeps its place on the deck (measured on the sledge): a body that still wrote its pose sent the drawn piece far away
        static void HwOnDeck(LoopHaul h, string what)
        {
            int off = 0;
            float worst = 0f;
            foreach (var p in h.TheSledge.Load)
            {
                var m = p.Mid;
                float far = Mathf.Max(Mathf.Abs(m.x) - 0.35f, Mathf.Abs(m.z) - 0.95f, 0.2f - m.y, m.y - 1.6f, (p.S[0].At - m).magnitude - p.Len);
                worst = Mathf.Max(worst, far);
                if (far > 0f) off++;
            }
            Check(off == 0 && h.TheSledge.Load.Count > 0, $"5: {what}: {h.TheSledge.Load.Count} loaded pieces, {off} not on the deck (the worst {worst:0.0} m off)");
        }
        static WoodPiece HwPut(string kind, float cm, float len, Vector3 at)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z) + 0.2f;
            var p = W.W.MakeOf(kind, cm, len, 0f, at - Vector3.right * len * 0.5f, at + Vector3.right * len * 0.5f);
            W.W.Pieces.Add(p);
            W.PlaceAt(p, at, Vector3.right);
            return p;
        }
        static IEnumerator HwBreak(HaulSource rock, int blows)
        {
            var o = O;
            var foot = rock.transform.position + new Vector3(0f, 0f, 1.7f);
            yield return Walk(foot, 0.3f, 90f);
            yield return Aim(rock.transform.position + Vector3.up * 0.5f, 1.5f);
            int want = rock.Strikes + blows;
            float until = Time.time + 60f;
            GateInput.Mouse(true);
            while (rock && rock.Strikes < want && Time.time < until) yield return null;
            GateInput.Mouse(false);
            yield return Seconds(1.5f);
        }
        static IEnumerator HwFell(WoodAxe axe, WoodAxe.Standing tree)
        {
            var o = O;
            yield return Walk(tree.At + new Vector3(0f, 0f, -1.1f), 0.25f, 90f);
            var body = o.Valley.Player.GetComponent<MoveBody>();
            Debug.Log($"LOOPC at the tree {tree.At}: he stands {o.Valley.Player.transform.position}, note {o.Valley.Player.MoveNote}, grounded speed {o.Valley.Player.FlatVelocity.magnitude:0.00}");
            yield return Aim(tree.At + Vector3.up * 1.1f, 1f);
            float until = Time.time + 240f;
            GateInput.Mouse(true);
            while (!tree.Falling && axe.Trees.Contains(tree) && Time.time < until) yield return null;
            GateInput.Mouse(false);
            while (axe.Trees.Contains(tree) && Time.time < until) yield return null;
            yield return Seconds(2f);
        }

        // ===== 1c. SMALL-DROPS-LOOK-1 and the two rock sizes =====
        static (float kg, float len, float drawn, float body, float high) HwLook(WoodPiece p)
        {
            float high = p.Mid.y - O.Valley.Ground.SurfaceHeight(p.Mid.x, p.Mid.z);
            return (p.Kg, p.Len, WoodFireRig.VisR(p) * 200f, W.GrabCm(p), high);
        }
        // a burning stick with a cold one resting on it: when the cold one catches, by the fire's own steps
        static float HwCatch(LoopHaul h)
        {
            var w = new WoodFire(W.W.Set);
            var a = w.Make("stick", 0f, Vector3.zero, Vector3.right * 0.7f);
            var b = w.Make("stick", 0f, Vector3.zero, Vector3.right * 0.7f);
            float r = WoodFireRig.VisR(a) + WoodFireRig.VisR(b);
            b.A += Vector3.up * r;
            b.B += Vector3.up * r;
            b.Layout();
            w.Pieces.Add(a);
            w.Pieces.Add(b);
            for (int i = 0; i < a.S.Length; i++)
            {
                a.S[i].S = SegState.Burning;
                a.S[i].Heat = 1f;
            }
            for (int i = 1; i <= 6000; i++)
            {
                w.Step(0.1f, Vector2.zero, 0f);
                if (b.AnyHot) return i * 0.1f;
            }
            return -1f;
        }
        static IEnumerator HwDrops(LoopHaul h, HaulYard yard, Vector3 bench)
        {
            var rules = HaulRules.Live;
            var stones = Object.FindAnyObjectByType<GE.Survival.Items.ItemsRig>();
            var stick = W.W.Pieces.First(p => p.Kind == "stick" && Flat(p.Mid - yard.Patch).magnitude < 9f);
            var twig = W.W.Pieces.First(p => p.Kind == "twig" && Flat(p.Mid - yard.Patch).magnitude < 9f);
            var stone = stones.ByHand.First(t => t && t.Id == "cobble" && Flat(t.transform.position - yard.Patch).magnitude < 9f);
            Check(GE.Survival.Items.DropLook.Stick == 1.6f && GE.Survival.Items.DropLook.Kindling == 1.6f && GE.Survival.Items.DropLook.Stone == 1f, "1c: it starts with sticks and kindling at 1.6, hand stones as before");
            // 0: the thin look, 1: the sheet's
            void Look(int step)
            {
                rules.fatStick = step == 0 ? 1f : 1.6f;
                rules.fatKindling = rules.fatStick;
            }
            var s = new (float kg, float len, float drawn, float body, float high)[2];
            var k = new (float kg, float len, float drawn, float body, float high)[2];
            var stoneAt = new Vector3[2];
            var caught = new float[2];
            foreach (int step in new[] { 0, 1 })
            {
                Look(step);
                yield return Seconds(3f);
                s[step] = HwLook(stick);
                k[step] = HwLook(twig);
                stoneAt[step] = stone.transform.localScale;
                caught[step] = HwCatch(h);
                Debug.Log($"LOOPC step {step}: stick {s[step].drawn:0.0} cm drawn, {s[step].body:0.0} grabbed, {s[step].high * 100f:0.0} over the snow, {s[step].kg:0.000} kg, {s[step].len:0.00} m; kindling {k[step].drawn:0.0} cm, {k[step].body:0.0}, {k[step].high * 100f:0.0}, {k[step].kg:0.000} kg; stone x{stoneAt[step]}; a stick on a burning one catches after {caught[step]:0.0} s");
            }
            for (int i = 1; i < 2; i++)
            {
                const float f = 1.6f;
                Check(Mathf.Abs(s[i].drawn / s[0].drawn - f) < 0.02f && Mathf.Abs(k[i].drawn / k[0].drawn - f) < 0.02f && stoneAt[i] == stoneAt[0], $"1c: step {i}: sticks and kindling are drawn x{f:0.0} as thick, stones as before");
                Check(Mathf.Abs(s[i].body - s[i].drawn) < 0.4f && Mathf.Abs(k[i].body - k[i].drawn) < 0.4f, $"1c: step {i}: what he grabs is as thick as what he sees");
                Check(s[i].kg == s[0].kg && s[i].len == s[0].len && k[i].kg == k[0].kg && k[i].len == k[0].len, $"1c: step {i}: the same kg and length");
                Check(s[i].high > s[0].high, $"1c: step {i}: it lies on the snow, not sunk in it");
                Check(caught[0] > 0f && Mathf.Abs(caught[i] - caught[0]) < 0.11f, $"1c: step {i}: a stick on a burning one catches after {caught[i]:0.0} s, at step 0 after {caught[0]:0.0} s");
            }
            // picked up as before: what F would take in the crowded patch thin and at 1.6, from the same spot
            yield return Walk(stick.Mid + new Vector3(0f, 0f, -1.4f), 0.2f, 90f);
            var noted = new string[2];
            foreach (int step in new[] { 0, 1 })
            {
                Look(step);
                yield return Seconds(2f);
                yield return Aim(stick.Mid, 0.8f);
                yield return Frames(6);
                var thing = I.ItemAimed(out _);
                noted[step] = $"wood {(W.Aimed != null ? W.Aimed.Id : -1)}, stone {(thing ? thing.transform.position.ToString("0.0") : "none")}";
                Debug.Log($"LOOPC step {step}: the crosshair on stick {stick.Id}: {noted[step]}; {I.AimNote()}");
            }
            Check(noted[0] == noted[1], $"1c: the same things are under the crosshair thin and fat ({noted[0]} / {noted[1]})");
            // and a stick with nothing else round it goes into the pack
            var free = yard.Patch + new Vector3(0f, 0f, -11f);
            free.y = O.Valley.Ground.SurfaceHeight(free.x, free.z);
            var lone = W.W.Make("stick", 0.12f, free - Vector3.right * 0.35f, free + Vector3.right * 0.35f);
            W.W.Pieces.Add(lone);
            W.PlaceAt(lone, free, Vector3.right);
            yield return Walk(free + new Vector3(0f, 0f, -1.4f), 0.2f, 90f);
            int had = I.Inv.CountOf("stick");
            yield return Aim(lone.Mid, 0.8f);
            yield return Frames(4);
            Debug.Log($"LOOPC the lone stick {lone.Id}: {I.AimNote()}");
            yield return GateInput.Tap(Key.F);
            yield return Frames(6);
            Check(I.Inv.CountOf("stick") == had + 1, $"1c: F takes a fat stick into the pack ({had} -> {I.Inv.CountOf("stick")})");
            yield return Seconds(1f);

            // the hand rock: counted, and rock by its kg
            var at = bench + new Vector3(0f, 0f, -8f);
            HaulStock.PutItem("cobble", 4, at);
            yield return null;
            float one = HaulStock.HandRockKg;
            Check(HaulStock.CountNear("cobble", at, 3f) == 4 && Mathf.Abs(HaulStock.KgNear("rock", at, 3f) - 4f * one) < 0.01f, $"1c: four hand rocks: 4 counted, {HaulStock.KgNear("rock", at, 3f):0.0} kg of rock");
            HaulStock.Put("rock", 20f, at + Vector3.right);
            yield return null;
            float took = HaulStock.TakeKg("rock", 20f + one, at, 3f);
            Check(Mathf.Abs(took - 20f - one) < 0.02f && HaulStock.CountNear("cobble", at, 3f) == 3, $"1c: {20f + one:0.0} kg of rock asked: the big one and one hand rock taken ({took:0.0} kg), {HaulStock.CountNear("cobble", at, 3f)} hand rocks left");
            Check(HaulStock.TakeCount("cobble", 1, at, 3f) == 1 && HaulStock.CountNear("cobble", at, 3f) == 2, "1c: one hand rock taken by number, as the axe asks");
            float big = Mathf.PI * Mathf.Pow(yard.Rock.PieceCm / 200f, 2f) * yard.Rock.PieceLenM * W.W.DensityOf("rock");
            Check(big > rules.handsKg * 0.5f && big < rules.handsKg, $"1c: a river rock is about {big:0} kg: one fills the arms ({rules.handsKg:0} kg)");
        }

        static IEnumerator HaulWeightRun()
        {
            float t = Time.time;
            PlaygroundWorld pw = null;
            PlaygroundHost host = null;
            HaulYard yard = null;
            while (Time.time - t < 120f)
            {
                pw = Object.FindAnyObjectByType<PlaygroundWorld>();
                host = Object.FindAnyObjectByType<PlaygroundHost>();
                yard = Object.FindAnyObjectByType<HaulYard>();
                if (W != null && W.Ready && I != null && I.Inv != null && pw && pw.Started && pw.Relaid >= 3 && host && host.Ready && yard && yard.Laid && Time.time - t > 6f) break;
                yield return null;
            }
            if (!yard || !yard.Laid)
            {
                Check(false, "the haul yard did not come up");
                Done();
                yield break;
            }
            HwPumpOn();
            var rig = W;
            var o = O;
            var h = rig.GetComponent<LoopHaul>();
            var axe = yard.ThickTree != null ? Object.FindAnyObjectByType<WoodAxe>() : null;
            var rules = HaulRules.Live;
            var pl = o.Valley.Player;
            var move = pl.GetComponent<MoveBody>();
            hwCamp = rig.CampAt;
            hwBack = false;
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin();
            yield return null;
            yield return null;
            yield return GateInput.Click();
            yield return Seconds(0.5f);

            // ===== 1. the switch: on here, off in the sheet the play world reads =====
            var file = System.IO.File.ReadAllText(System.IO.Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"));
            var world = new HaulRules { byWeight = true, camera = true, lookBack = true };
            int rows = world.Read(file);
            Check(h.On && rig.OneRule, "1: the weight rule is on in the playground");
            Check(rows == HaulRules.Rows.Length && !world.byWeight && world.parkM == 0f && world.fatStick == 1.6f && world.fatKindling == 1.6f && world.fatStone == 1f && !world.camera && !world.lookBack, $"1: the play world's sheet has {rows} haul rows of {HaulRules.Rows.Length}, by weight {world.byWeight}, parking {world.parkM:0} m");
            Check(!new HaulRules().byWeight, "1: off is also the code's own default");
            var curve = move.Settings.windLoad.load;
            Check(curve.Length == 5 && curve[4].x == 200f, $"1: the load curve goes on to {curve[curve.Length - 1].x:0} kg (x{curve[curve.Length - 1].y:0.00})");

            Debug.Log($"LOOPC he stands {pl.transform.position}, the camp {hwCamp}, the thin tree {yard.ThinTree.At}, the rock {yard.Rock.transform.position}, the sledge {h.TheSledge.At}");

            // ===== 1b. what crafting asks (HaulStock) =====
            var bench = hwCamp + new Vector3(3f, 0f, -14f);
            HaulStock.Put("plank", 6f, bench);
            HaulStock.Put("plate", 9f, bench + Vector3.forward);
            HaulStock.Put("metal", 10f, bench + Vector3.back);
            HaulStock.Put("log", 12f, bench + Vector3.right * 1.5f);
            HaulStock.Put("log", 20f, bench + Vector3.right * 3f);
            HwPut("stick", 2f, 0.7f, bench + Vector3.left);
            HwPut("stick", 2f, 0.7f, bench + Vector3.left * 1.5f);
            yield return Seconds(1f);
            Check(Mathf.Abs(HaulStock.KgNear("plank", bench, 5f) - 6f) < 0.01f && Mathf.Abs(HaulStock.KgNear("plate", bench, 5f) - 9f) < 0.01f && Mathf.Abs(HaulStock.KgNear("log", bench, 5f) - 32f) < 0.02f && HaulStock.PiecesNear("log", bench, 5f) == 2 && HaulStock.CountNear("stick", bench, 5f) == 2,
                $"1b: near a point: {HaulStock.KgNear("plank", bench, 5f):0.0} kg plank, {HaulStock.KgNear("plate", bench, 5f):0.0} plate, {HaulStock.PiecesNear("log", bench, 5f)} logs of {HaulStock.KgNear("log", bench, 5f):0.0} kg, {HaulStock.CountNear("stick", bench, 5f)} sticks");
            Check(HaulStock.TakeKg("log", 40f, bench, 5f) == 0f && HaulStock.PiecesNear("log", bench, 5f) == 2 && HaulStock.TakeCount("stick", 3, bench, 5f) == 0 && HaulStock.CountNear("stick", bench, 5f) == 2, "1b: too little there: nothing is taken");
            float took = HaulStock.TakeKg("log", 15f, bench, 5f);
            Check(Mathf.Abs(took - 20f) < 0.02f && Mathf.Abs(HaulStock.KgNear("log", bench, 5f) - 12f) < 0.02f, $"1b: 15 kg of log asked: {took:0.0} kg taken in whole pieces, {HaulStock.KgNear("log", bench, 5f):0.0} left");
            Check(HaulStock.TakeCount("stick", 1, bench, 5f) == 1 && HaulStock.CountNear("stick", bench, 5f) == 1, "1b: one stick taken, one left");
            var spool = HaulStock.Make(rig, "metal", 25f, h.TheSledge.At + new Vector3(1.5f, 0f, 0f));
            yield return null;
            h.LoadPiece(spool, out _);
            Check(HaulStock.KgNear("metal", h.TheSledge.At, 5f) > 24.9f && HaulStock.TakeKg("metal", 25f, h.TheSledge.At, 1f) > 24.9f && h.TheSledge.Load.Count == 0 && h.LoadKg == 0f, "1b: metal on the sledge counts and is taken off it");
            Check(HaulRules.Words(new[] { ("log", 5) }, 35f, new (string, int)[0]) == "5 logs · 35 kg" && HaulRules.Words(new (string, int)[0], 0f, new[] { ("stick", 12) }) == "12 sticks", "1b: the readout's words: '5 logs · 35 kg', '12 sticks'");

            HaulStock.Put("glow_scrap", 8f, bench + Vector3.forward * 2f);
            Check(Mathf.Abs(HaulStock.KgNear("glow_scrap", bench, 5f) - 8f) < 0.01f && HaulStock.TakeKg("glow_scrap", 8f, bench, 5f) > 7.99f, "1b: glowing scrap counts and is taken like any bulk piece");
            HaulStock.PutItem("clothes", 1, bench + Vector3.back * 2f);
            HaulStock.PutItem("ammo_box", 2, bench + Vector3.back * 3f);
            yield return null;
            Check(HaulStock.CountNear("clothes", bench, 5f) == 1 && HaulStock.CountNear("ammo_box", bench, 5f) == 2, "1b: one coat and two ammo boxes lie at the bench's output");
            int coats = I.Inv.CountOf("clothes");
            yield return Walk(bench + Vector3.back * 2f + new Vector3(0f, 0f, 1.1f), 0.3f, 90f);
            yield return Aim(bench + Vector3.back * 2f, 1f);
            yield return Frames(4);
            yield return GateInput.Tap(Key.F);
            yield return Frames(6);
            Check(I.Inv.CountOf("clothes") == coats + 1 && HaulStock.CountNear("clothes", bench, 5f) == 0, "1b: F picks the coat up like any loot");

            yield return HwDrops(h, yard, bench);

            // ===== 2. weight from size =====
            var thinKg = 0f;
            var thickKg = 0f;
            var before = new HashSet<WoodPiece>(rig.W.Pieces);
            I.Inv.Selected = System.Array.FindIndex(I.Inv.Slots, s => s.Id == "axe");
            yield return Frames(5);
            yield return HwFell(axe, yard.ThinTree);
            foreach (var p in rig.W.Pieces) if (!before.Contains(p) && p.Kind != "twig" && p.Kind != "stick") thinKg += p.Kg;
            before = new HashSet<WoodPiece>(rig.W.Pieces);
            yield return HwFell(axe, yard.ThickTree);
            foreach (var p in rig.W.Pieces) if (!before.Contains(p) && p.Kind != "twig" && p.Kind != "stick") thickKg += p.Kg;
            Check(thinKg > 5f && thickKg > thinKg * 3f, $"2: felled by the axe: the thin tree gives {thinKg:0} kg, the thick one {thickKg:0} kg");
            var shortLog = rig.W.MakeOf("trunk", 18f, 1f, 0f, Vector3.zero, Vector3.right);
            var longLog = rig.W.MakeOf("trunk", 18f, 2f, 0f, Vector3.zero, Vector3.right * 2f);
            var fatLog = rig.W.MakeOf("trunk", 36f, 1f, 0f, Vector3.zero, Vector3.right);
            Check(Mathf.Abs(longLog.Kg / shortLog.Kg - 2f) < 0.01f && Mathf.Abs(fatLog.Kg / shortLog.Kg - 4f) < 0.01f, $"2: a log 18 cm x 1 m is {shortLog.Kg:0.0} kg, twice the length {longLog.Kg:0.0}, twice the thickness {fatLog.Kg:0.0}");

            // ===== 3. rock and ore by the axe =====
            int rocks0 = rig.W.Pieces.Count(p => p.Kind == "rock");
            yield return HwBreak(yard.Rock, 12);
            int rocks = rig.W.Pieces.Count(p => p.Kind == "rock") - rocks0;
            Check(rocks == 3 && yard.Rock.Strikes == 12, $"3: 12 blows on the rock: {rocks} pieces ({yard.Rock.Strikes} landed)");
            yield return HwBreak(yard.Ore, 8);
            var ore = rig.W.Pieces.Where(p => p.Kind == "ore").ToList();
            var rock = rig.W.Pieces.Where(p => p.Kind == "rock").ToList();
            Check(ore.Count == 2 && rock.Count > 0 && ore.Average(p => p.Kg / (p.R * p.R * p.Len)) > rock.Average(p => p.Kg / (p.R * p.R * p.Len)) * 1.2f, $"3: ore {ore.Count} pieces of {(ore.Count > 0 ? ore.Average(p => p.Kg) : 0f):0.0} kg, rock pieces of {(rock.Count > 0 ? rock.Average(p => p.Kg) : 0f):0.0} kg");
            Check(rock.All(p => !p.AnyHot) && rock.Count > 0 && !rig.CanTake(null, out _) && !I.OneHand(rock[0], out _), "3: a rock never goes in the pack");
            if (rock.Count < 3)
            {
                Done();
                yield break;
            }

            // ===== 4. the one curve =====
            yield return HwWalk("empty hands");
            float empty = hwSpeed;
            float emptyLoad = hwLoad;
            // the rocks into the arms: F held on one takes the like round it
            yield return Walk(rock[0].Mid + new Vector3(0f, 0f, 1.4f), 0.2f, 90f);
            yield return Aim(rock[0].Mid, 0.8f);
            yield return Frames(4);
            var ray = o.Valley.Camera.AimRay;
            Debug.Log($"LOOPC at the rock {rock[0].Mid}: he stands {pl.transform.position}, off the crosshair {Vector3.Angle(ray.direction, rock[0].Mid - ray.origin):0.0} deg (the camera's own {Vector3.Angle(o.Valley.Camera.Cam.transform.forward, rock[0].Mid - o.Valley.Camera.Cam.transform.position):0.0}), aimed {(rig.Aimed != null ? rig.Aimed.Kind : "none")}; the rock lies in the world's list {rig.W.Pieces.Contains(rock[0])}, rocks at {string.Join(" ", rock.Select(p => p.Mid.ToString("0.00")))}");
            GateInput.Hold(Key.F, true);
            yield return Seconds(0.8f);
            GateInput.Hold(Key.F, false);
            yield return Seconds(1f);
            var held = rig.Hands.ToList();
            float heldKg = held.Sum(p => p.Kg);
            Check(held.Count >= 1 && held.All(p => p.Kind == "rock") && heldKg <= rules.handsKg, $"4: F held at a rock: {held.Count} rocks in the arms, {heldKg:0.0} kg (the arms hold {rules.handsKg:0})");
            string words = h.LoadWords(out _, out bool carriedWords);
            yield return Seconds(0.4f);
            words = h.LoadWords(out _, out carriedWords);
            Check(words == $"{held.Count} rock{(held.Count > 1 ? "s" : "")} · {HaulRules.Kg(heldKg)}" && carriedWords, $"4: the readout: '{words}'");
            yield return HwWalk($"{heldKg:0} kg of rock in the arms");
            float hands = hwSpeed;
            float handsLoad = hwLoad;
            float asked = MoveRules.Less(MoveRules.LoadShare(move.Settings.windLoad, pl.CarriedKg), move.Settings.windLoad.lossShare);
            Check(hands < empty * 0.95f && Mathf.Abs(hands / empty - asked / emptyLoad) < 0.06f, $"4: {heldKg:0} kg in the arms: x{hands / empty:0.00} of the empty walk, the curve says x{asked / emptyLoad:0.00}");
            Check(rig.Hands.Count == held.Count, $"4: still in his arms after the walk ({rig.Hands.Count})");

            // ===== 5. onto the sledge, pulled, and off again: the same pieces =====
            var ids = held.Select(p => p.Id).OrderBy(i => i).ToList();
            yield return HwAtSledge(h, false);
            h.SledgeWord(out var key, out var word, out _);
            Check(key == "Q", $"5: at the sledge with full arms the prompt says '{key} {word}'");
            yield return GateInput.HoldFor(Key.Q, 0.8f);
            yield return Seconds(0.6f);
            var load = h.TheSledge.Load;
            Check(load.Count == held.Count && rig.Hands.Count == 0 && load.All(p => !rig.W.Pieces.Contains(p)) && Mathf.Abs(h.LoadKg - heldKg) < 0.01f, $"5: Q held: {load.Count} on the sledge, {h.LoadKg:0.0} kg, {rig.Hands.Count} left in the arms");
            Check(load.All(p => rig.Bodies.Of(p) == null), "5: what lies on the sledge has no physics body");
            HwOnDeck(h, "from the hands");
            yield return HwAtSledge(h, true);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(h.Roped, "5: F at its front: the rope in his hand");
            var pack = Object.FindAnyObjectByType<PlaygroundPack>();
            Check(pack && pack.Note == "", $"5: the playground's own pack says nothing to the F and the Q before it ('{(pack ? pack.Note : "no pack")}')");
            yield return HwWalk($"{heldKg:0} kg on the sledge");
            float pulled = hwSpeed;
            Check(h.Roped && pulled > hands * 1.03f && hwLoad > handsLoad, $"5: the same {heldKg:0} kg: {pulled:0.00} m/s on the sledge, {hands:0.00} m/s in the arms");
            yield return GateInput.Tap(Key.F);
            Check(h.Roped, "5: F never lets the rope go");
            yield return GateInput.Tap(Key.Q);
            yield return Frames(4);
            Check(!h.Roped, "5: Q lets the rope go");

            // more and more of it: slower and slower. Set by the gate: ore lumps made and laid on the sledge without the walk to it
            float last = pulled;
            foreach (int want in new[] { 100, 280 })
            {
                while (h.LoadKg + 22f < want)
                {
                    var lump = HwPut("ore", 20f, 0.24f, h.TheSledge.At + new Vector3(2f, 0f, 0f));
                    yield return null;
                    if (!h.LoadPiece(lump, out var no))
                    {
                        Debug.Log($"LOOPC the sledge at {h.LoadKg:0} kg takes no more: {no}");
                        break;
                    }
                }
                yield return HwAtSledge(h, true);
                yield return GateInput.Tap(Key.F);
                yield return Frames(4);
                yield return HwWalk($"{h.LoadKg:0} kg on the sledge");
                asked = MoveRules.Less(MoveRules.LoadShare(move.Settings.windLoad, pl.CarriedKg), move.Settings.windLoad.lossShare);
                Check(h.Roped && h.LoadKg > want - 30f && hwSpeed < last && Mathf.Abs(hwSpeed / empty - hwLoad / emptyLoad) < 0.06f, $"5: {h.LoadKg:0} kg on the sledge: {hwSpeed:0.00} m/s, x{hwSpeed / empty:0.00} of the empty walk (the curve x{hwLoad / emptyLoad:0.00}), slower than the load before");
                last = hwSpeed;
                yield return GateInput.Tap(Key.Q);
                yield return Frames(4);
            }
            // too much
            for (int i = 0; i < 3; i++)
            {
                var lump = HwPut("ore", 20f, 0.24f, h.TheSledge.At + new Vector3(2f, 0f, i * 0.4f));
                yield return null;
                h.LoadPiece(lump, out _);
            }
            Check(h.LoadKg <= rules.sledgeKg + 0.1f, $"5: never over its limit ({h.LoadKg:0} of {rules.sledgeKg:0} kg)");
            HwOnDeck(h, "pieces still falling when they were loaded");
            // one off into the hands
            yield return HwAtSledge(h, false);
            int was = load.Count;
            var top = load[load.Count - 1];
            h.SledgeWord(out key, out word, out _);
            yield return GateInput.Tap(Key.F);
            yield return Seconds(1f);
            Check(load.Count == was - 1 && rig.Hands.Contains(top), $"5: F at its back ('{word}'): the top piece in his hands {rig.Hands.Contains(top)}, {load.Count} left of {was}");
            yield return GateInput.Tap(Key.Q);
            yield return Seconds(0.5f);
            Check(load.Contains(top) && load.Count == was, "5: Q: on the sledge again");
            var on = load.ToList();
            float onKg = h.LoadKg;
            yield return HwAtSledge(h, false);
            yield return GateInput.HoldFor(Key.F, 0.8f);
            yield return Seconds(2f);
            Check(load.Count == 0 && on.All(p => rig.W.Pieces.Contains(p)) && Mathf.Abs(on.Sum(p => p.Kg) - onKg) < 0.01f && ids.All(i => on.Any(p => p.Id == i)), $"5: F held: all {on.Count} off beside it, the same pieces, {on.Sum(p => p.Kg):0.0} of {onKg:0.0} kg");
            Check(on.All(p => rig.Bodies.Of(p) != null), "5: they have their bodies again");

            // a log dragged up to the sledge and put on it
            var side = h.TheSledge.At + Quaternion.Euler(0f, h.TheSledge.Yaw, 0f) * new Vector3(1.5f, 0f, -0.7f);
            var shortStem = HwPut("trunk", 26f, 1.8f, side);
            yield return Seconds(2f);
            var shortTip = shortStem.Mid + (shortStem.B - shortStem.Mid) * 0.8f;
            yield return Walk(shortTip + new Vector3(0f, 0f, -0.9f), 0.3f, 60f);
            yield return Aim(shortTip);
            yield return Frames(3);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            bool dragged = rig.Dragged == shortStem;
            yield return HwAtSledge(h, false);
            yield return GateInput.Tap(Key.Q);
            yield return Seconds(0.6f);
            Check(dragged && load.Contains(shortStem), $"5: a dragged log of {shortStem.Kg:0} kg: Q at the sledge puts it on");
            HwOnDeck(h, "a dragged log");
            h.Unload(0);
            yield return Seconds(1f);

            // ===== 6. a dragged stem counts by the same curve =====
            var stem = HwPut("trunk", 26f, 3.2f, hwCamp + new Vector3(3f, 0f, -11f));
            yield return Seconds(2f);
            // by its end: from the middle the game says "walk to its end"
            var tip = stem.Mid + (stem.B - stem.Mid) * 0.85f;
            yield return Walk(tip + new Vector3(0f, 0f, 0.9f), 0.3f, 60f);
            yield return Aim(tip);
            yield return Frames(3);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(rig.Dragged == stem, $"6: a stem of {stem.Kg:0} kg dragged by its end, F once");
            yield return HwWalk($"a {stem.Kg:0} kg stem dragged");
            Check(rig.Dragged == stem && Mathf.Abs(hwSpeed / empty - hwLoad / emptyLoad) < 0.06f && hwSpeed < empty * 0.95f && rig.DragShareNow == 1f, $"6: x{hwSpeed / empty:0.00} of the empty walk, the curve x{hwLoad / emptyLoad:0.00}, {h.DragKgNow:0} kg counted");
            yield return GateInput.Tap(Key.Q);
            yield return Seconds(1f);

            // ===== 7. thousands of pieces =====
            float Frame(List<double> l) => (float)l.OrderBy(x => x).ElementAt(l.Count / 2);
            var clock = new System.Diagnostics.Stopwatch();
            IEnumerator Time60(List<double> l)
            {
                yield return null;
                clock.Restart();
                for (int i = 0; i < 60; i++)
                {
                    yield return null;
                    l.Add(clock.Elapsed.TotalMilliseconds);
                    clock.Restart();
                }
            }
            yield return Walk(hwCamp + new Vector3(2f, 0f, -9f), 1f, 90f);
            yield return Seconds(3f);
            var few = new List<double>();
            yield return Time60(few);
            int lying0 = rig.W.Pieces.Count;
            int parked0 = h.Parked;
            var many = new List<WoodPiece>();
            // set by the gate: 2000 lumps in 250 heaps of 8, far down the flat strip
            for (int i = 0; i < 250; i++)
                for (int k = 0; k < 8; k++)
                {
                    var at = hwCamp + new Vector3(50f + i % 25 * 2f, 0f, -12f + i / 25 * 2f) + new Vector3(k % 2 * 0.3f, 0f, k / 2 * 0.3f);
                    many.Add(HwPut("rock", 20f, 0.24f, at));
                }
            float lay = Time.time;
            while (Time.time - lay < 120f && many.Any(p => rig.W.Pieces.Contains(p))) yield return Seconds(1f);
            int parked = many.Count(p => !rig.W.Pieces.Contains(p));
            Check(parked == 2000 && h.Parked >= 2000, $"7: {parked} of 2000 far pieces became data in {Time.time - lay:0} s ({h.PilesParked} piles so far)");
            var lots = new List<double>();
            yield return Time60(lots);
            Check(Frame(lots) < Frame(few) * 1.15f + 1f, $"7: a frame takes {Frame(lots):0.0} ms with them, {Frame(few):0.0} ms before ({lying0} pieces lay there, {parked0} parked); no picture drawn in this run");
            var goal = hwCamp + new Vector3(46f, 0f, -9f);
            yield return Walk(goal, 2f, 120f);
            yield return Seconds(1f);
            var me = pl.transform.position;
            var close = many.Where(p => Flat(p.Mid - me).magnitude < rules.parkM * 0.6f).ToList();
            Check(close.Count > 20 && close.All(p => rig.W.Pieces.Contains(p) && rig.Bodies.Of(p) != null), $"7: he walks up: the {close.Count} pieces within {rules.parkM * 0.6f:0} m are real again, {h.Parked} still data");
            yield return Walk(hwCamp + new Vector3(2f, 0f, -9f), 1f, 120f);

            // ===== 8. the switch thrown while he plays =====
            var few2 = HwPut("rock", 20f, 0.24f, h.TheSledge.At + new Vector3(2f, 0f, 0f));
            yield return null;
            h.LoadPiece(few2, out _);
            for (int i = 0; i < 2; i++)
            {
                var stick = HwPut("stick", 2f, 0.7f, h.TheSledge.At + new Vector3(2f, 0f, 0.5f + i * 0.4f));
                yield return null;
                h.LoadPiece(stick, out _);
            }
            yield return HwAtSledge(h, false);
            yield return Seconds(0.5f);
            words = h.LoadWords(out _, out _);
            Check(words == $"1 rock · {HaulRules.Kg(few2.Kg)}, 2 sticks", $"8: a mixed load reads '{words}': sticks are counted, never weighed");
            rules.byWeight = false;
            yield return Frames(5);
            curve = move.Settings.windLoad.load;
            Check(!h.On && !rig.OneRule && curve.Length == 3 && h.Parked == 0 && h.TheSledge.Load.Count == 0 && rig.W.Pieces.Contains(few2) && many.All(p => rig.W.Pieces.Contains(p)) && rig.W.WoodKgM3 == 500f && ArmfulSettings.StoneCost == null, $"8: off: the curve ends at {curve[curve.Length - 1].x:0} kg as before, nothing parked, the load beside the sledge");
            rules.byWeight = true;
            yield return Frames(5);
            Check(h.On && move.Settings.windLoad.load.Length == 5, "8: and on again");
            Done();
        }
    }
}
