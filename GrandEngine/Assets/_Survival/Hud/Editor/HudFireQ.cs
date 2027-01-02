using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-17, mend 3: what Q does with a log and a trunk by a burning fire, in the play world with the director's rows. The Q is a real
    // key press, short and held. Every frame from the press the piece's middle is read: the biggest move in one frame, when it came to rest,
    // how far from hot wood, and what the game said.
    // FORCED: noon and clear, the creatures stopped; the fire of split logs is laid and lit by call; the piece is made by call and put into the
    // arms by call (a trunk is taken by a real F); he is set down at each standing place; the piece is taken away after each line.
    public static partial class HudGate
    {
        public static void FireQ()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            PfDir();
            Begin("fire_q.txt", RunFireQ());
        }

        static readonly List<WoodPiece> fqFire = new List<WoodPiece>();
        static int fqJumps, fqLines;

        static WoodPiece FqMake(string kind, float cm, float len, Vector3 mid, Vector3 dir)
        {
            dir.y = 0f;
            dir.Normalize();
            var p = Wood.W.MakeOf(kind, cm, len, 0.1f, mid - dir * len * 0.5f, mid + dir * len * 0.5f);
            Wood.W.Pieces.Add(p);
            return p;
        }

        // his own fire: two layers of split logs, lit all over
        static void FqLay(Vector3 at)
        {
            foreach (var p in fqFire)
                Wood.W.Pieces.Remove(p);
            fqFire.Clear();
            for (int i = 0; i < 4; i++)
            {
                bool over = i >= 2;
                var side = (over ? Vector3.forward : Vector3.right) * (i % 2 == 0 ? -0.12f : 0.12f);
                var dir = over ? Vector3.right : Vector3.forward;
                var p = FqMake("log", 11f, 0.45f, at + side, dir);
                Wood.PlaceAt(p, at + side, dir, false);
                fqFire.Add(p);
            }
            FqLight();
        }

        static void FqLight()
        {
            foreach (var p in fqFire)
                for (int i = 0; i < p.S.Length; i++)
                    if (p.S[i].S == SegState.Cold || p.S[i].S == SegState.Ember)
                        Wood.W.Light(p, p.S[i].At, false);
        }

        static float FqHot(WoodPiece p)
        {
            return Wood.HotGap(p);
        }

        // one press. hold: seconds Q is down (0: a tap). Returns through the log
        static IEnumerator FqPress(string what, WoodPiece p, Vector3 fire, float hold, bool snapIsFault, string shot)
        {
            int forced = Wood.ForcedRests;
            int pulls = Wood.PitPulls;
            int soft = Wood.Hold.SoftDrops;
            int tosses = Wood.Hold.Tosses;
            yield return PfShot(shot == "" ? "" : shot + "_1_before");
            float t0 = Time.time;
            var from = p.Mid;
            var last = p.Mid;
            float jump = 0f, jumpAt = 0f, jumpDt = 0f, stillFrom = 0f, way = 0f;
            Vector3 jumpFrom = from, jumpTo = from;
            bool let = false, stillOn = false;
            float letAt = 0f;
            GateInput.Hold(Key.Q, true);
            bool down = true;
            int n = 0;
            bool shotDone = shot == "";
            while (Time.time - t0 < 11f)
            {
                Keep();
                yield return null;
                n++;
                float t = Time.time - t0;
                if (down && n >= 3 && t >= hold)
                {
                    GateInput.Hold(Key.Q, false);
                    down = false;
                }
                if (!let && p != Wood.Live && p != Wood.Dragged && !Wood.Hands.Contains(p))
                {
                    let = true;
                    letAt = t;
                }
                var m = p.Mid;
                float d = (m - last).magnitude;
                if (let && d > jump)
                {
                    jump = d;
                    jumpAt = t;
                    jumpDt = Time.deltaTime;
                    jumpFrom = last;
                    jumpTo = m;
                }
                if (let)
                    way += d;
                if (let && d > 0.0005f)
                    stillFrom = t;
                last = m;
                if (let && !shotDone && t > letAt + 0.1f)
                {
                    shotDone = true;
                    yield return PfShot(shot + "_2_after_0.1s");
                }
                if (let && !p.Held && t - stillFrom > 1.5f)
                {
                    stillOn = true;
                    break;
                }
            }
            if (down)
                GateInput.Hold(Key.Q, false);
            yield return Frames(3);
            var end = p.Mid;
            float speed = jump / Mathf.Max(1e-4f, jumpDt);
            float fall = Flat(jumpTo - jumpFrom).magnitude;
            // faster than anything let go from the arms can fly or fall in that time
            bool snap = jump > 0.12f && speed > 8f;
            fqLines++;
            fqJumps += snap ? 1 : 0;
            float toFire0 = Flat(from - fire).magnitude;
            float toFire1 = Flat(end - fire).magnitude;
            string said = $"{what}: let go {let} after {letAt:0.00} s; the biggest move in one frame {jump * 100f:0} cm ({fall * 100f:0} cm sideways, {(jumpTo.y - jumpFrom.y) * 100f:+0;-0} cm up) at {jumpAt - letAt:0.00} s, a frame of {jumpDt * 1000f:0} ms = {speed:0} m/s{(snap ? " = A JUMP" : "")}; from the fire's middle {toFire0 * 100f:0} -> {toFire1 * 100f:0} cm; at rest {stillOn} {stillFrom - letAt:0.0} s after; its way {way * 100f:0} cm; hot wood {FqHot(p) * 100f:0} cm from it; soft drops {Wood.Hold.SoftDrops - soft}, tosses {Wood.Hold.Tosses - tosses}, laid down level by the 8 s rule {Wood.ForcedRests - forced}, pit pulls {Wood.PitPulls - pulls}; he reads '{Wood.LastSay}'";
            if (snapIsFault)
                Say(let && !snap && Wood.ForcedRests == forced, said);
            else
                Log("   --   " + said);
            yield return PfShot(shot == "" ? "" : shot + "_3_at_rest");
        }

        // a piece in his arms, he stands off the fire, the crosshair on a point
        static IEnumerator FqArms(string name, string kind, float cm, float len, int count, Vector3 fire, Vector3 standDir, float stand, Vector3 aimOff, float hold, bool fault, string shot = "")
        {
            FqLight();
            standDir.Normalize();
            var at = Ground(fire + standDir * stand);
            var d = fire - at;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.3);
            var made = new List<WoodPiece>();
            for (int i = 0; i < count; i++)
            {
                var by = Ground(at + standDir * (0.5f + 0.2f * i));
                var p = FqMake(kind, cm, len, by, Vector3.Cross(Vector3.up, standDir));
                Wood.PlaceAt(p, by, Vector3.Cross(Vector3.up, standDir), false);
                made.Add(p);
            }
            yield return Frames(4);
            bool took = true;
            foreach (var p in made)
            {
                took &= Wood.TakeIntoHand(p);
                yield return Frames(4);
            }
            yield return Kept(0.8);
            var aim = fire + aimOff;
            aim.y = Ground(aim).y + 0.05f;
            yield return GateInput.LookAt(O.Valley.Camera, aim, 0.5f, 200);
            yield return Kept(0.5);
            var live = Wood.Live;
            if (!took || live == null)
            {
                Say(false, $"{name}: the piece is in the arms ({took}, {Wood.LastSay})");
            }
            else
            {
                string head = $"{name} ({live.Kind} {cm:0} cm x {len:0.00} m, {live.Kg:0.0} kg{(count > 1 ? $", {count} in the arms" : "")}; he stands {stand:0.0} m off, the crosshair {Flat(Wood.AimPoint - fire).magnitude * 100f:0} cm from the fire's middle; {(hold > 0f ? $"Q HELD {hold:0.0} s" : "Q TAPPED")})";
                yield return FqPress(head, live, fire, hold, fault, shot);
            }
            foreach (var p in made)
                Wood.W.Pieces.Remove(p);
            yield return Frames(4);
        }

        // a trunk lies towards the fire, he takes its near end by F and lets it go by Q. gap: from the trunk's far end to the fire's middle
        static IEnumerator FqTrunk(string name, Vector3 fire, Vector3 standDir, float gap, float hold, bool fault, string shot = "")
        {
            FqLight();
            standDir.Normalize();
            const float len = 2.5f;
            var mid = Ground(fire + standDir * (gap + len * 0.5f));
            var p = FqMake("trunk", 20f, len, mid, standDir);
            Wood.PlaceAt(p, mid, standDir, false);
            var near = Ground(fire + standDir * (gap + len));
            var at = Ground(fire + standDir * (gap + len + 0.7f));
            float yaw = Mathf.Atan2(-standDir.x, -standDir.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.8);
            yield return GateInput.LookAt(O.Valley.Camera, near - standDir * 0.15f + Vector3.up * 0.12f, 0.7f, 200);
            yield return Frames(4);
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.6);
            if (Wood.Dragged != p)
            {
                Say(false, $"{name}: F takes the trunk's end (dragged {(Wood.Dragged != null)}; he reads '{Wood.LastSay}')");
            }
            else
            {
                yield return GateInput.LookAt(O.Valley.Camera, fire + Vector3.up * 0.1f, 0.7f, 200);
                yield return Kept(0.4);
                string head = $"{name} (trunk 20 cm x {len:0.0} m, {p.Kg:0} kg, dragged; its far end {gap * 100f:0} cm from the fire's middle; {(hold > 0f ? $"Q HELD {hold:0.0} s" : "Q TAPPED")})";
                yield return FqPress(head, p, fire, hold, fault, shot);
            }
            Wood.W.Pieces.Remove(p);
            yield return Frames(4);
        }

        static IEnumerator RunFireQ()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            // where the wreck's own fires are, read before he is moved
            var wake = O.Valley.Player.transform.position;
            yield return ForestCalm();
            PfHook();
            foreach (var s in fdBag.Inv.Slots.Take(fdBag.Inv.BarSlots))
            {
                s.Things.Clear();
                s.Id = null;
            }
            bool fault = FqMended;
            Log($"   --   Q lets go by physics {FqMended}; hold Q for {ArmfulSettings.Live.allHoldS:0.0} s is the armful's key, within {ArmfulSettings.Live.feedReachM:0.0} m of a fire; the pit pull is {Wood.PitPullM:0.0} m");

            // a flat place for his own fire
            var fire = forestHe;
            float best = float.MaxValue;
            for (float x = -40f; x <= 40f; x += 4f)
                for (float z = -40f; z <= 40f; z += 4f)
                {
                    var q = Ground(forestHe + new Vector3(x, 0f, z));
                    if (Physics.CheckBox(q + Vector3.up * 1.5f, new Vector3(4f, 1.2f, 4f)))
                        continue;
                    float lo = float.MaxValue, hi = float.MinValue;
                    for (int i = 0; i < 9; i++)
                    {
                        float h = Ground(q + new Vector3((i % 3 - 1) * 2f, 0f, (i / 3 - 1) * 2f)).y;
                        lo = Mathf.Min(lo, h);
                        hi = Mathf.Max(hi, h);
                    }
                    if (hi - lo < best)
                    {
                        best = hi - lo;
                        fire = q;
                    }
                }
            O.Move.Place(Ground(fire + Vector3.back * 2f), 0f);
            yield return Kept(4);
            FqLay(Ground(fire));
            yield return Kept(4);
            var own = Wood.W.Groups.Where(g => g.Kw > 0f).OrderBy(g => Flat(g.At - fire).magnitude).FirstOrDefault();
            Say(own != null && Flat(own.At - fire).magnitude < 0.5f, $"his own fire burns: {(own == null ? "none" : $"{own.Kw:0} kW, {Flat(own.At - fire).magnitude * 100f:0} cm from where it was laid")}; {best * 100f:0} cm of relief over 4 m");
            if (own == null)
                yield break;
            var b = Vector3.back;
            var r = Vector3.right;

            Log("--- a split log, his own fire");
            yield return FqArms("log, on the fire", "log", 11f, 0.45f, 1, fire, b, 1.3f, Vector3.zero, 0f, fault, "log_tap");
            yield return FqArms("log, half a metre beside it", "log", 11f, 0.45f, 1, fire, b, 1.3f, r * 0.5f, 0f, fault);
            yield return FqArms("log, a metre beside it", "log", 11f, 0.45f, 1, fire, b, 1.3f, r, 0f, fault);
            yield return FqArms("log, from further off", "log", 11f, 0.45f, 1, fire, b, 2.6f, Vector3.zero, 0f, fault);
            yield return FqArms("log, on the fire", "log", 11f, 0.45f, 1, fire, b, 1.3f, Vector3.zero, 0.8f, fault, "log_held");
            yield return FqArms("log, a metre beside it", "log", 11f, 0.45f, 1, fire, b, 1.3f, r, 0.8f, fault, "log_held_1m");
            yield return FqArms("log, a metre and a half beside it", "log", 11f, 0.45f, 1, fire, b, 1.3f, r * 1.5f, 0.8f, fault);
            yield return FqArms("log, from further off", "log", 11f, 0.45f, 1, fire, b, 2.6f, Vector3.zero, 0.8f, fault);
            yield return FqArms("four logs, on the fire", "log", 11f, 0.45f, 4, fire, b, 1.3f, Vector3.zero, 0.8f, fault);

            Log("--- a round, his own fire");
            yield return FqArms("round, on the fire", "round", 25f, 0.4f, 1, fire, b, 1.3f, Vector3.zero, 0f, fault, "round_tap");
            yield return FqArms("round, on the fire", "round", 25f, 0.4f, 1, fire, b, 1.3f, Vector3.zero, 0.8f, fault, "round_held");
            yield return FqArms("round, a metre beside it", "round", 25f, 0.4f, 1, fire, b, 1.3f, r, 0.8f, fault);

            Log("--- a trunk, dragged, his own fire");
            yield return FqTrunk("trunk, its end on the fire", fire, b, 0f, 0f, fault, "trunk_tap");
            yield return FqTrunk("trunk, its end beside the fire", fire, b, 0.5f, 0f, fault);
            yield return FqTrunk("trunk, its end beside the fire", fire, b, 0.5f, 0.8f, fault);

            Log("--- the same with no fire near (is it the fire, or every put-down?)");
            var bare = Ground(fire + new Vector3(0f, 0f, -8f));
            yield return FqArms("log, no fire", "log", 11f, 0.45f, 1, bare, b, 1.3f, Vector3.zero, 0f, fault);
            yield return FqArms("log, no fire", "log", 11f, 0.45f, 1, bare, b, 1.3f, Vector3.zero, 0.8f, fault);

            Log("--- a fire of the wreck");
            O.Move.Place(Ground(wake), 0f);
            yield return Kept(5);
            var wg = Wood.W.Groups.Where(g => g.Kw > 0f && !g.Held && !fqFire.Any(p => Flat(p.Mid - g.At).magnitude < 1f)).OrderBy(g => Flat(g.At - wake).magnitude).FirstOrDefault();
            Say(wg != null, $"a fire of the wreck burns {(wg == null ? "nowhere" : $"{Flat(wg.At - wake).magnitude:0.0} m from where he woke, {wg.Kw:0} kW")}");
            if (wg != null)
            {
                var w = wg.At;
                var away = Flat(wake - w);
                fqFire.Clear();
                yield return FqArms("log, on the wreck's fire", "log", 11f, 0.45f, 1, w, away, 1.4f, Vector3.zero, 0f, fault, "wreck_tap");
                yield return FqArms("log, on the wreck's fire", "log", 11f, 0.45f, 1, w, away, 1.4f, Vector3.zero, 0.8f, fault, "wreck_held");
                yield return FqArms("log, a metre beside the wreck's fire", "log", 11f, 0.45f, 1, w, away, 1.4f, Vector3.Cross(Vector3.up, away.normalized), 0.8f, fault);
            }
            Log($"   SUM: {fqJumps} of {fqLines} put-downs jump (over 12 cm in one frame, faster than 8 m/s)");
            Say(errors.Count == err0, $"no errors in play ({errors.Count - err0}): {string.Join(" | ", errors.Skip(err0).Take(3))}");
        }

        // the mend's switch, once it is there
        static bool FqMended => GE.Survival.Hold.QLetsGo.On;
    }
}
