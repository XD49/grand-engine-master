using System.Collections;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // EAT-CHECK-1 (Coder 5): eating and the tin of embers where he wakes, with the rifle and the two modes: -cw31 -cw38 -cwEat -cwRebuild -cwSeed 1.
    // The -mySwitches file needs play.two_modes,1 item.eat,1 item.embers_tin,1; a tin is found only with crash.finds_by_rule,1 too.
    // What HudGate.Forest (Coder 6) does not do: a tin found at the wreck, the bar's real keys, Tab with food in the hand, F really held at the
    // wreck's own fire, a second filling, and that no shot or blow goes off while he eats.
    // Real: the keys and the left button. FORCED and said in the lines: day, calm, no machines, kept warm, his places, his health, the search's
    // call, the berries, the hours. The left button is also called by LoopEat.Press where the batch run can not lock the mouse.
    public static partial class CwProbe
    {
        static bool CwEat => Arg("-cwEat");

        static IEnumerator EatRun()
        {
            var r = CrashWatchRig.I; shovelStills = "eat-1";
            Say($"=== EAT-CHECK-1, seed {T.Seed} ===");
            int errors = 0; string firstError = "";
            void Heard(string text, string stack, LogType kind)
            {
                if (kind != LogType.Error && kind != LogType.Exception && kind != LogType.Assert) return;
                if (errors++ == 0) firstError = text;
            }
            Application.logMessageReceived += Heard;
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            Time.captureFramerate = 30; In5.Begin();
            bool oldGate = CursorGate.Driven; CursorGate.Driven = true;
            var oldLock = Cursor.lockState; Cursor.lockState = CursorLockMode.Locked;
            void End()
            {
                Application.logMessageReceived -= Heard; CursorGate.Driven = oldGate; Cursor.lockState = oldLock;
                In5.End(); Time.captureFramerate = 0;
            }
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var pat = CrashWatchPatrol.I; var se = CrashWatchSearch.I;
            var cold = Object.FindAnyObjectByType<ColdBody>();
            // warm, but not healed: what the food gives must show
            IEnumerator Go(float s)
            {
                float until = Time.time + s;
                while (Time.time < until)
                {
                    cold.Warmth = 100f;
                    if (pat.Swarm && pat.Swarm.Alive > 0) pat.Swarm.Clear();
                    In5.Tick();
                    yield return null;
                }
            }
            IEnumerator Tap(Key k) { In5.Hold(k, true); yield return Go(0.1f); In5.Hold(k, false); yield return Go(0.4f); }
            IEnumerator Click()
            {
                bool real = Cursor.lockState == CursorLockMode.Locked;
                if (!real) LoopEat.I.Press();
                In5.Mouse(true); yield return Go(0.1f);
                In5.Mouse(false); yield return Go(0.1f);
            }
            IEnumerator LookAt(Vector3 at)
            {
                for (int i = 0; i < 30; i++)
                {
                    var e = Quaternion.LookRotation(at - Cam().transform.position).eulerAngles;
                    T.Camera.Yaw = e.y; T.Camera.Pitch = e.x > 180f ? e.x - 360f : e.x;
                    cold.Warmth = 100f; In5.Tick();
                    yield return null;
                }
            }
            int Has(string id) => inv.Inv.CountOf(id);
            int PlaceOf(string id) { for (int i = 0; i < inv.Inv.BarSlots; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == id) return i; return -1; }
            Key KeyOf(int place) => place == 9 ? Key.Digit0 : Key.Digit1 + place;
            string Is() => $"gun out {pat.Gun.enabled}, bar place {inv.Inv.Selected + 1}, food in hand {LoopEat.I.InHand >= 0}, he said '{W.LastSay}'";
            int Blows() => pat.Gun.Shots + pat.Gun.Swings;

            Check22(LoopModes.Active && LoopEat.I && LoopEmbers.I && LoopHot.I, "the two modes, eating and the embers tin are on");
            if (!LoopModes.Active || !LoopEat.I || !LoopEmbers.I || !LoopHot.I || !inv || !pat || !cold) { End(); yield break; }
            Say($"  the mouse {(Cursor.lockState == CursorLockMode.Locked ? "is locked: the left button is the real one" : "can not be locked in this run: FORCED, the left button is LoopEat.Press beside the real one")}");
            Say("  FORCED: midday, calm, no machines, he is kept warm");

            // ---- the rifle, so the two modes have something to change to ----
            T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, T.Player.Yaw); yield return Go(0.6f); inv.Inv.Selected = -1; yield return Go(0.3f);
            yield return Tap(Key.F);
            if (!pat.HasRifle) { Say($"  FORCED: F did not take the rifle, the game's own call did: {pat.TakeRifle()}"); yield return Go(0.4f); }
            Check22(pat.HasRifle && !pat.Gun.enabled, $"he has the rifle, on his back ({Is()})");

            // ---- a tin, found where it lies ----
            var spot = se ? se.Spots.Find(s => s.Row.name == "nose_tins") : null;
            Check22(spot != null, "the tins lie at the Nose (needs crash.finds_by_rule)");
            if (spot != null)
            {
                var by = spot.At + Flat(r.HullBodyAt - spot.At).normalized * 1.2f; by.y = r.GroundY(by.x, by.z);
                O.Move.Place(by, 0f); yield return Go(0.5f);
                Say($"  FORCED: set down beside them, searched by the game's own call: '{se.Search(spot)}'"); yield return Go(0.5f);
            }
            int tins = Has("tin");
            Check22(tins >= 1, $"tins in his pack from the search: {tins}");
            if (tins == 0) { Say("  FORCED: a tin put in his pack, so the rest can run"); inv.Inv.Add("tin", "tin"); tins = 1; }
            Say("  FORCED: two frozen berries put in his pack: nothing in this world gives them yet"); inv.Inv.Add("berries", "berries"); inv.Inv.Add("berries", "berries");
            yield return Go(0.3f);
            int tinAt = PlaceOf("tin"), berryAt = PlaceOf("berries");
            Check22(tinAt >= 0 && berryAt >= 0, $"both lie on the bar, not only in the pack (tin place {tinAt + 1}, berries place {berryAt + 1})");
            if (tinAt < 0 || berryAt < 0) { End(); yield break; }

            // away from the fires, so only the food can be what changes
            var open = r.HullBodyAt + Flat(r.HullBodyAt - r.HullFireAt).normalized * 1.5f; open.y = r.HullBodyAt.y;
            O.Move.Place(open, T.Player.Yaw); yield return Go(1.5f);

            // ---- Tab with food in the hand, both ways ----
            yield return Tap(KeyOf(tinAt));
            Check22(inv.Inv.Selected == tinAt && LoopEat.I.InHand >= 0, $"the tin's number key takes it into his hand ({Is()})");
            int ate = LoopEat.I.Eaten;
            yield return Tap(LoopModes.SwitchKey); yield return Go(0.8f);
            Check22(pat.Gun.enabled && LoopEat.I.InHand < 0 && Has("tin") == tins, $"Tab: the rifle comes out, the tin goes back to the bar and is not lost ({Is()})");
            yield return Tap(KeyOf(tinAt));
            Check22(LoopEat.I.InHand < 0 && pat.Gun.enabled, $"with the rifle out the tin's key takes no food ({Is()})");
            yield return Tap(LoopModes.SwitchKey); yield return Go(0.9f);
            Check22(!pat.Gun.enabled && inv.Inv.Selected == tinAt && LoopEat.I.InHand >= 0 && LoopEat.I.Eaten == ate, $"Tab again: the rifle on his back, the tin in his hand again, nothing eaten ({Is()})");

            // ---- the tin eaten ----
            cold.Health = 50f; Say("  FORCED: his health set to 50"); yield return Go(LoopEat.S.hurtWaitS + 2f);
            float h0 = cold.Health; yield return Go(5f); float plain = cold.Health - h0;
            int blows = Blows(), emptyWas = Has("empty_tin");
            Check22(LoopEat.I.InHand >= 0, $"the tin is still in his hand ({Is()})");
            yield return Click(); bool began = LoopEat.I.Rules.Eating;
            var hand = LoopHandItem.I; float mouth = -1f;
            if (hand) Check22(hand.Shown == "tin", $"the tin is seen in his hand ({hand.Shown ?? "nothing"})");
            yield return Go(LoopEat.S.eatS * 0.5f);
            if (hand && hand.Body) mouth = Vector3.Distance(hand.At, hand.Body.Mouth);
            ShovelStill("eating", 0.9f, 0.3f); // half way through
            if (hand) Check22(mouth >= 0f && mouth < 0.15f, $"half way through the tin is at his mouth: {mouth * 100f:0} cm from it");
            yield return Go(LoopEat.S.eatS * 0.5f + 0.5f);
            Check22(began && LoopEat.I.Eaten == ate + 1 && Has("tin") == tins - 1, $"the left button eats it in {LoopEat.S.eatS:0.0} s: {tins} before, {Has("tin")} now ({Is()})");
            Check22(Has("empty_tin") == emptyWas + 1, "it leaves an empty tin");
            Check22(Blows() == blows, $"no shot and no blow while he eats ({Blows() - blows})");
            h0 = cold.Health; yield return Go(5f); float fed = cold.Health - h0;
            float gives = LoopEat.I.Menu.HealthS(LoopEat.I.Menu.Of("tin")) * 5f;
            Check22(LoopEat.I.Rules.Fed && Mathf.Abs(fed - plain - gives) < 0.4f, $"his health comes back faster: {plain:0.0} in 5 s before, {fed:0.0} after; the row says {gives:0.0} more");

            // ---- berries: broken off by a step, then eaten ----
            ate = LoopEat.I.Eaten; int had = Has("berries");
            if (inv.Inv.Selected != berryAt) yield return Tap(KeyOf(berryAt));
            Check22(LoopEat.I.InHand >= 0 && inv.Inv.Selected == berryAt, $"the berries' key takes them into his hand ({Is()})");
            yield return Click(); yield return Go(0.8f); began = LoopEat.I.Rules.Eating;
            In5.Hold(Key.W, true); yield return Go(0.6f); In5.Hold(Key.W, false); yield return Go(0.3f);
            Check22(began && !LoopEat.I.Rules.Eating && LoopEat.I.Eaten == ate && Has("berries") == had, $"a step breaks it off and the berries are not lost ({Is()})");
            yield return Go(1.5f); yield return Click(); yield return Go(LoopEat.S.eatS + 0.5f);
            Check22(LoopEat.I.Eaten == ate + 1 && Has("berries") == had - 1, $"standing still he eats one: {had} before, {Has("berries")} now ({Is()})");

            // ---- the empty tin, filled at the wreck's own fire ----
            var fire = r.HullFireAt; var side = fire + Flat(r.HullBodyAt - fire).normalized * 1.3f; side.y = r.HullBodyAt.y;
            O.Move.Place(side, 0f); yield return Go(1f);
            int emptyAt = PlaceOf("empty_tin"); Check22(emptyAt >= 0, $"the empty tin lies on the bar (place {emptyAt + 1})");
            if (emptyAt < 0) { End(); yield break; }
            if (inv.Inv.Selected != emptyAt) yield return Tap(KeyOf(emptyAt));
            yield return LookAt(fire + Vector3.up * 0.1f);
            Say($"  he stands {Flat(T.Player.transform.position - fire).magnitude:0.0} m from the hull fire; F would act on: {inv.AimNote()}");
            int filled = LoopEmbers.I.Filled, sticks = Has("stick"), pieces = W.W.Pieces.Count;
            float high = hand ? hand.At.y : 0f;
            if (hand) Check22(hand.Shown == "empty_tin", $"the empty tin is seen in his hand ({hand.Shown ?? "nothing"})");
            In5.Hold(Key.F, true); yield return Go(LoopEmbers.S.fillS * 0.6f);
            if (hand) Check22(high - hand.At.y > 0.15f, $"he holds it down to the fire: {(high - hand.At.y) * 100f:0} cm lower than before, {Vector3.Distance(hand.At, fire):0.0} m from the fire");
            ShovelStill("filling", 0.9f, 0.3f);
            yield return Go(LoopEmbers.S.fillS * 0.4f + 0.6f); In5.Hold(Key.F, false); yield return Go(0.4f);
            Check22(LoopEmbers.I.Filled == filled + 1 && Has("embers_tin") == 1 && Has("empty_tin") == emptyWas, $"F held for {LoopEmbers.S.fillS:0.0} s fills it ({Is()})");
            if (hand) Check22(hand.Shown == "embers_tin" || PlaceOf("embers_tin") != inv.Inv.Selected, $"the full tin is seen in his hand ({hand.Shown ?? "nothing"})");
            Check22(W.Hands.Count == 0 && Has("stick") == sticks && W.W.Pieces.Count == pieces, $"the same F takes nothing out of the fire (in his hands {W.Hands.Count}, sticks {Has("stick") - sticks}, pieces {W.W.Pieces.Count - pieces})");
            HotThing Hot() => inv.Inv.Slots.SelectMany(s => s.Things).OfType<HotThing>().FirstOrDefault();
            var hot = Hot();
            if (hot == null) { Check22(errors == 0, $"errors logged: {errors} {firstError}"); End(); yield break; }

            // ---- filled again while it is still hot ----
            yield return Go(20f); float before = hot.C;
            int hotAt = PlaceOf("embers_tin"); if (hotAt >= 0 && inv.Inv.Selected != hotAt) yield return Tap(KeyOf(hotAt));
            yield return LookAt(fire + Vector3.up * 0.1f);
            In5.Hold(Key.F, true); yield return Go(LoopEmbers.S.fillS + 0.6f); In5.Hold(Key.F, false); yield return Go(0.4f);
            Check22(LoopEmbers.I.Filled == filled + 2 && Has("embers_tin") == 1 && hot.C > before, $"a second F fills the same tin again: {before:0} C, now {hot.C:0} C, tins {Has("embers_tin")}");

            // ---- carried: on his back in both modes ----
            // what he feels counts fires too, and the crash has many: of 16 places round the hull the one with the least heat on him
            inv.Inv.Selected = -1; var far = r.HullBodyAt; float least = float.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                var q = r.HullBodyAt + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (i < 8 ? 45f : 70f); q.y = r.GroundY(q.x, q.z);
                O.Move.Place(q, 0f); yield return Go(0.5f);
                if (cold.HeatNow < least) { least = cold.HeatNow; far = q; }
            }
            O.Move.Place(far, 0f); yield return Go(2f);
            Say($"  FORCED: set down in the open {Flat(far - r.HullBodyAt).magnitude:0} m from his place, all heat on him there {cold.HeatNow:0.0} C, the tin's own {LoopHot.I.WarmC:0.0} C");
            Check22(cold.HeatNow - LoopHot.I.WarmC < 1f, "no fire warms him there, only the tin");
            float work = LoopHot.I.WarmC, feels = cold.FeltNow;
            Check22(work > 0.3f, $"away from every fire the tin warms him by {work:0.0} C (he feels {feels:0.0} C)");
            yield return Tap(LoopModes.SwitchKey); yield return Go(0.9f);
            Check22(pat.Gun.enabled && Mathf.Abs(LoopHot.I.WarmC - work) < 0.3f && Has("embers_tin") == 1, $"and with the rifle out as well: {LoopHot.I.WarmC:0.0} C ({Is()})");
            yield return Tap(LoopModes.SwitchKey); yield return Go(0.9f);
            int slot = System.Array.FindIndex(inv.Inv.Slots, s => s.Things.Contains(hot)); inv.Inv.TakeFrom(slot); yield return Go(0.2f);
            float bare = cold.FeltNow; inv.Inv.Add("embers_tin", hot); yield return Go(0.2f);
            Check22(cold.FeltNow - bare > work * 0.6f, $"it reaches what he feels: {bare:0.0} C with the tin taken out (FORCED), {cold.FeltNow:0.0} C with it");

            // ---- it goes out ----
            int empties = Has("empty_tin"); O.Valley.Ground.PlayTime += 7200; Say("  FORCED: two hours on"); yield return Go(0.5f);
            Check22(Has("embers_tin") == 0 && Has("empty_tin") == empties + 1 && LoopHot.I.WarmC == 0f, $"it is an empty tin again and warms him no more ({Is()})");
            Check22(errors == 0, $"errors logged: {errors} {firstError}");
            End();
        }
    }
}
