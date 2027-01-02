using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-17, the Lead's question: can he still feed a fire with Q? At a small and a big fire a log, a round, a split log and a stick are
    // let go 10 times each, from ten sides, by the real key, the crosshair on the fire. Read: does it catch, when, does it still burn 60 s on,
    // and how far from the hot wood it lay. A measure: no line of it can fail for not catching.
    // FORCED: as in HudFireQ; the fire is laid new and lit all over by call before each let-go; once the piece lies still the game runs 6 times
    // as fast, with enough fire steps a frame that none is dropped.
    public static partial class HudGate
    {
        const float FfWaitS = 240f;
        const float FfBurnOnS = 60f;
        const float FfFast = 6f;
        static Vector3 ffAt;
        static string ffTable = "";

        public static void FireFeed()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            PfDir();
            mostS = 9000;
            Begin("fire_feed.txt", RunFireFeed());
        }

        // n split logs in crossed layers of two (the last of an odd number lies across the middle), all lit
        static void FfLay(int n, float cm)
        {
            foreach (var p in Wood.W.Pieces.Where(p => Flat(p.Mid - ffAt).magnitude < 4f && !p.Held).ToList())
                Wood.W.Pieces.Remove(p);
            fqFire.Clear();
            for (int i = 0; i < n; i++)
            {
                bool over = i / 2 % 2 == 1;
                float off = i == n - 1 && n % 2 == 1 ? 0f : i % 2 == 0 ? -0.12f : 0.12f;
                var side = (over ? Vector3.forward : Vector3.right) * off;
                var dir = over ? Vector3.right : Vector3.forward;
                var p = FqMake("log", cm, 0.45f, ffAt + side, dir);
                Wood.PlaceAt(p, ffAt + side, dir, false);
                fqFire.Add(p);
            }
            FqLight();
        }

        static float FfKw()
        {
            var g = Wood.W.Groups.Where(x => x.Kw > 0f && !x.Held).OrderBy(x => Flat(x.At - ffAt).magnitude).FirstOrDefault();
            return g == null || Flat(g.At - ffAt).magnitude > 1f ? 0f : g.Kw;
        }

        static void FfNoon()
        {
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
        }

        // his place, the piece in his arms, the crosshair on the fire. Gives the piece back through the box, null when he could not take it
        static IEnumerator FfReady(string kind, float cm, float len, Vector3 standDir, float stand, Vector3 off, WoodPiece[] box)
        {
            box[0] = null;
            standDir.Normalize();
            var at = Ground(ffAt + standDir * stand);
            float yaw = Mathf.Atan2(-standDir.x, -standDir.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.3);
            var across = Vector3.Cross(Vector3.up, standDir);
            var by = Ground(at + standDir * 0.5f);
            var p = FqMake(kind, cm, len, by, across);
            Wood.PlaceAt(p, by, across, false);
            yield return Frames(4);
            bool took = Wood.TakeIntoHand(p);
            yield return Kept(0.8);
            var aim = ffAt + off;
            aim.y = fqFire.Max(q => Mathf.Max(q.A.y, q.B.y));
            yield return GateInput.LookAt(O.Valley.Camera, aim, 0.5f, 200);
            yield return Kept(0.4);
            if (took && Wood.Live == p)
                box[0] = p;
            else
                Wood.W.Pieces.Remove(p);
        }

        sealed class FfRow
        {
            public bool Caught, BurnsOn;
            public float After, Gap, Mid, Kw;
        }

        static IEnumerator FfOne(string kind, float cm, float len, int i, int logs, float logCm, List<FfRow> rows)
        {
            FfNoon();
            FfLay(logs, logCm);
            yield return Kept(3);
            var dir = Quaternion.AngleAxis(36f * i + 10f, Vector3.up) * Vector3.back;
            float stand = 1.2f + 0.1f * (i % 5);
            // no hand points at the same spot twice: up to 8 cm off the middle
            var off = Quaternion.AngleAxis(137f * i, Vector3.up) * Vector3.forward * (0.02f * (i % 5));
            var box = new WoodPiece[1];
            yield return FfReady(kind, cm, len, dir, stand, off, box);
            var p = box[0];
            if (p == null)
            {
                Say(false, $"{i + 1}: the piece is in the arms ({Wood.LastSay})");
                yield break;
            }
            var row = new FfRow { Kw = FfKw(), After = -1f };
            float crossOff = Flat(Wood.AimPoint - ffAt).magnitude;
            bool held = i % 2 == 1;
            GateInput.Hold(Key.Q, true);
            float t0 = Time.time;
            int n = 0;
            while (n < 3 || (held && Time.time - t0 < 0.8f))
            {
                Keep();
                yield return null;
                n++;
            }
            GateInput.Hold(Key.Q, false);
            while (p == Wood.Live && Time.time - t0 < 2f)
                yield return null;
            float let = Time.time;
            bool gone = p != Wood.Live;
            // at rest, or 8 s
            var last = p.Mid;
            float still = Time.time;
            while (Time.time - let < 8f && Time.time - still < 0.7f)
            {
                Keep();
                yield return null;
                if ((p.Mid - last).magnitude > 0.0005f)
                    still = Time.time;
                last = p.Mid;
                if (!row.Caught && p.AnyBurning)
                {
                    row.Caught = true;
                    row.After = Time.time - let;
                }
            }
            row.Gap = Wood.HotGap(p);
            row.Mid = Flat(p.Mid - ffAt).magnitude;
            int steps = Wood.maxStepsPerFrame;
            Wood.maxStepsPerFrame = 40;
            Time.timeScale = FfFast;
            while (!row.Caught && Time.time - let < FfWaitS && Wood.W.Pieces.Contains(p))
            {
                Keep();
                yield return null;
                if (p.AnyBurning)
                {
                    row.Caught = true;
                    row.After = Time.time - let;
                }
            }
            float caughtAt = Time.time;
            while (row.Caught && Time.time - caughtAt < FfBurnOnS && Wood.W.Pieces.Contains(p))
            {
                Keep();
                yield return null;
            }
            // a stick may be burnt to ash by then: it did burn
            row.BurnsOn = row.Caught && (p.AnyBurning || p.AllAsh || !Wood.W.Pieces.Contains(p));
            float kwEnd = FfKw();
            Time.timeScale = 1f;
            Wood.maxStepsPerFrame = steps;
            rows.Add(row);
            Log($"   --   {i + 1,2} {(held ? "held" : "tap ")} from {stand:0.0} m, crosshair {crossOff * 100f:0} cm off the middle, fire {row.Kw:0.0} kW: let go {gone}; lay {row.Gap * 100f:0} cm from hot wood, {row.Mid * 100f:0} cm from the middle; {(row.Caught ? $"CAUGHT after {row.After:0} s, {(row.BurnsOn ? "burns on" : "WENT OUT")}" : $"not in {FfWaitS:0} s")}; fire at the end {kwEnd:0.0} kW");
            Wood.W.Pieces.Remove(p);
            yield return Frames(4);
        }

        static IEnumerator FfSet(string fire, int logs, float logCm, string name, string kind, float cm, float len)
        {
            Log($"--- {fire}: {name} ({cm:0} cm x {len:0.00} m)");
            var rows = new List<FfRow>();
            for (int i = 0; i < 10; i++)
                yield return FfOne(kind, cm, len, i, logs, logCm, rows);
            if (rows.Count == 0)
                yield break;
            var got = rows.Where(r => r.Caught).OrderBy(r => r.After).ToList();
            var gaps = rows.Select(r => r.Gap * 100f).OrderBy(g => g).ToList();
            string when = got.Count == 0 ? "-" : $"{got[0].After:0} / {got[got.Count / 2].After:0} / {got[got.Count - 1].After:0} s";
            string line = $"   SUM: {fire}, {name}: {got.Count} of {rows.Count} caught, {got.Count(r => r.BurnsOn)} burn on; caught after (first / middle / last) {when}; gap to hot wood (least / middle / most) {gaps[0]:0} / {gaps[gaps.Count / 2]:0} / {gaps[gaps.Count - 1]:0} cm; fire {rows.Average(r => r.Kw):0.0} kW";
            Log(line);
            ffTable += line + "\n";
        }

        // one picture from a fixed place beside the fire
        static IEnumerator FfShot(string name, Vector3 from, Vector3 to)
        {
            if (pfDir == "")
                yield break;
            pfDue.Add(() =>
            {
                var t = O.Valley.Camera.transform;
                var pos = t.position;
                var rot = t.rotation;
                t.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
                pfNoCross = true;
                PfWrite(name);
                pfNoCross = false;
                t.SetPositionAndRotation(pos, rot);
            });
            while (pfDue.Count > 0)
                yield return null;
        }

        // the pictures for the director: the same fire, place, aim and camera with the switch on and off
        static IEnumerator FfStills(string name, string kind, float cm, float len)
        {
            FfNoon();
            FfLay(4, 11f);
            yield return Kept(3);
            var box = new WoodPiece[1];
            yield return FfReady(kind, cm, len, Vector3.back, 1.3f, Vector3.zero, box);
            var p = box[0];
            if (p == null)
                yield break;
            var seat = ffAt + new Vector3(2.3f, 1.35f, -0.9f);
            var look = ffAt + new Vector3(0f, 0.5f, -0.6f);
            Time.captureDeltaTime = 1f / 60f;
            yield return FfShot(name + "_1", seat, look);
            GateInput.Hold(Key.Q, true);
            float t0 = Time.time;
            while (p == Wood.Live && Time.time - t0 < 2f)
            {
                yield return null;
                if (Time.time - t0 > 0.05f)
                    GateInput.Hold(Key.Q, false);
            }
            GateInput.Hold(Key.Q, false);
            float let = Time.time;
            while (Time.time - let < 0.1f)
                yield return null;
            yield return FfShot(name + "_2", seat, look);
            while (Time.time - let < 4f)
                yield return null;
            yield return FfShot(name + "_3", seat, look);
            Time.captureDeltaTime = 0f;
            Wood.W.Pieces.Remove(p);
            yield return Frames(4);
        }

        static IEnumerator FfPick(float want, (int n, float cm)[] tries, int[] best)
        {
            float off = float.MaxValue;
            for (int k = 0; k < tries.Length; k++)
            {
                FfLay(tries[k].n, tries[k].cm);
                yield return Kept(6);
                float kw = FfKw();
                Log($"   --   a fire of {tries[k].n} split logs of {tries[k].cm:0} cm: {kw:0.0} kW");
                if (Mathf.Abs(kw - want) < off)
                {
                    off = Mathf.Abs(kw - want);
                    best[0] = k;
                }
            }
        }

        static IEnumerator RunFireFeed()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            yield return ForestCalm();
            PfHook();
            foreach (var s in fdBag.Inv.Slots.Take(fdBag.Inv.BarSlots))
            {
                s.Things.Clear();
                s.Id = null;
            }
            Log($"   --   Q lets go by physics {FqMended}; a flame's touch reaches {Wood.W.Set.contactGapM * 100f:0} cm");
            ffAt = FfFlat(forestHe);
            O.Move.Place(Ground(ffAt + Vector3.back * 2f), 0f);
            yield return Kept(4);
            var at = ffAt;
            ffAt = Ground(at);

            Log("--- the pictures");
            yield return FfStills("splitlog", "log", 11f, 0.45f);
            yield return FfStills("round", "round", 25f, 0.4f);

            var small = new[] { (1, 8f), (1, 11f), (2, 6f), (2, 8f), (2, 11f) };
            var big = new[] { (4, 11f), (5, 11f), (6, 11f), (8, 11f) };
            var s0 = new int[1];
            var b0 = new int[1];
            yield return FfPick(5f, small, s0);
            yield return FfPick(30f, big, b0);
            ffTable = "";
            foreach (var (fire, lay) in new[] { ("small fire", small[s0[0]]), ("big fire", big[b0[0]]) })
            {
                yield return FfSet(fire, lay.Item1, lay.Item2, "log", "log", 18f, 1.2f);
                yield return FfSet(fire, lay.Item1, lay.Item2, "round", "round", 25f, 0.4f);
                yield return FfSet(fire, lay.Item1, lay.Item2, "split log", "log", 11f, 0.45f);
                yield return FfSet(fire, lay.Item1, lay.Item2, "stick", "stick", 3f, 0.9f);
            }
            Log("--- all");
            foreach (var l in ffTable.Split('\n'))
                if (l != "")
                    Log(l);
            Say(errors.Count == err0, $"no errors in play ({errors.Count - err0}): {string.Join(" | ", errors.Skip(err0).Take(3))}");
        }

        static Vector3 FfFlat(Vector3 near)
        {
            var at = near;
            float best = float.MaxValue;
            for (float x = -40f; x <= 40f; x += 4f)
                for (float z = -40f; z <= 40f; z += 4f)
                {
                    var q = Ground(near + new Vector3(x, 0f, z));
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
                        at = q;
                    }
                }
            return at;
        }
    }
}
