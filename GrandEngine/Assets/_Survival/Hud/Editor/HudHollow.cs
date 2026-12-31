using System.Collections;
using System.Collections.Generic;
using System.IO;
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

namespace GE.Survival.Hud.EditorTools
{
    // SMALL-HOLLOW-1 (fire.small_hollow) in the play world, seed 1: a burning stick dropped on snow with the switch off and on, a torch
    // laid and thrown, a fire that grows into today's pit, away and near, a save and a load. Pictures go to GE_HOLLOW_OUT, outside git.
    // FORCED: he is kept well, the hull's own night scene and the machines are off, the weather is held clear.
    public static partial class HudGate
    {
        public static void Hollow() => HollowBegin("small_hollow.txt", RunHollow());
        public static void HollowCost() => HollowBegin("small_hollow_cost.txt", RunHollowCost(), false);
        public static void HollowBack() => HollowBegin("small_hollow_back.txt", RunHollowBack());
        public static void HollowSquare() => HollowBegin("small_hollow_square.txt", RunHollowSquare());
        static void HollowBegin(string to, IEnumerator run, bool fixedStep = true)
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            if (fixedStep) GateRun.Begin();
            mostS = 7200;
            Begin(to, run);
        }
        static IEnumerator HollowWorld()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(8);
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            Random.InitState(1);
        }

        static SnowPrints Fine => O.Move && O.Move.Prints ? O.Move.Prints : O.HostObject.GetComponent<SnowPrints>();
        // the snow as drawn, from a middle out to 1.6 m, the mean of eight ways round
        const int HollowN = 17;
        static float[] Drawn(Vector3 at)
        {
            var a = new float[HollowN];
            for (int k = 0; k < HollowN; k++)
                for (int w = 0; w < 8; w++)
                {
                    var d = Quaternion.Euler(0f, w * 45f, 0f) * Vector3.forward * (k * 0.1f);
                    a[k] += Fine.TopHeight(at.x + d.x, at.z + d.z) / 8f;
                }
            return a;
        }
        static string Cms(float[] was, float[] now) => string.Join(" ", was.Select((y, k) => $"{(y - now[k]) * 100f:0}"));
        static float LooseHere(Vector3 at) => O.Valley.Ground.LooseDepth(at.x, at.z);
        static FirePits.Pit HoleOf(Vector3 at)
        {
            var p = Wood.W.Pits.Near(new Vector2(at.x, at.z));
            return p != null && Vector2.Distance(p.At, new Vector2(at.x, at.z)) < 1f ? p : null;
        }
        static string Hole(Vector3 at)
        {
            var p = HoleOf(at);
            return p == null ? "no hole" : $"{(p.Hollow ? "hollow" : "pit")} radius {p.R:0.00} m, {p.Depth * 100f:0.0} cm deep, turned {p.Turn:0.00}, {p.Kw:0.00} kW";
        }
        // how far the wood hangs over, or lies under, the snow that is drawn: its two ends and its middle, the lowest gap, m
        static float OverSnow(WoodPiece p) => new[] { p.A, p.Mid, p.B }.Min(v => v.y - Fine.TopHeight(v.x, v.z));

        static WoodPiece HollowPiece(string kind, float cm, float len, Vector3 at, float turn = 0f)
        {
            var half = Quaternion.Euler(0f, turn, 0f) * Vector3.right * len * 0.5f;
            var p = Wood.W.MakeOf(kind, cm, len, 0f, at - half, at + half);
            Alight(p);
            Wood.W.Pieces.Add(p);
            return p;
        }
        static WoodPiece DropStick(Vector3 at)
        {
            var k = WoodFire.Kinds.First(q => q.kind == "stick");
            at = Ground(at);
            at.y = Wood.SnowTop(at.x, at.z) + k.cm * 0.005f + 0.01f;
            return HollowPiece("stick", k.cm, k.len, at);
        }
        // by day and by night, from a man's eye 2.2 m off and from close above
        static IEnumerator HollowStill(string name, Vector3 at)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_HOLLOW_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            float clock = O.Clock.T;
            foreach (bool day in new[] { true, false })
            {
                O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * (day ? 0.5f : 1f) + 60f);
                O.Snow.SetWeatherNow(WeatherKind.Clear);
                yield return Kept(0.4);
                var cam = new GameObject("hollow still").AddComponent<Camera>();
                cam.CopyFrom(Camera.main);
                LookTest.PostOn(cam);
                var rt = new RenderTexture(1280, 720, 24);
                cam.targetTexture = rt;
                cam.aspect = 1280f / 720f;
                var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                foreach (bool close in new[] { false, true })
                {
                    cam.transform.position = at + (close ? new Vector3(-0.5f, 1.2f, -0.7f) : new Vector3(-1.4f, 1.6f, -1.7f));
                    cam.transform.LookAt(at);
                    GE.Survival.Loop.EditorTools.StillShot.Draw(cam, rt);
                    RenderTexture.active = rt;
                    t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                    t.Apply();
                    RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(to, $"{name}_{(day ? "day" : "night")}{(close ? "_close" : "")}.png"), t.EncodeToPNG());
                }
                cam.targetTexture = null;
                Object.Destroy(cam.gameObject);
                Object.Destroy(rt);
                Object.Destroy(t);
            }
            O.Clock.Set(clock);
        }

        static IEnumerator RunHollow()
        {
            Say(!FirePits.SmallOn, "fire.small_hollow is off as the game stands");
            yield return HollowWorld();
            var home = O.Valley.Player.transform.position;
            var he = Ground(home + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);

            // 1. one burning stick, by its own rule, off and on
            Vector3 stickAt = default;
            float stickR = 0f, stickD = 0f;
            foreach (bool on in new[] { false, true })
            {
                FirePits.SmallOn = on;
                string word = on ? "on" : "off";
                var at = Ground(he + new Vector3(4f, 0f, on ? 4f : -4f));
                var was = Drawn(at);
                float loose = LooseHere(at);
                var p = DropStick(at);
                yield return Kept(2);
                var mid = p.Mid;
                Log($"{word}: a burning stick dropped, {loose * 100f:0} cm loose snow; drawn hole every 0.1 m from its middle after 2 s, cm: {Cms(was, Drawn(at))}; {Hole(mid)}; {Parts(p)}");
                yield return HollowStill($"1_stick_{word}_2s", at);
                double end = Time.timeAsDouble + 240;
                double dead = -1;
                int sec = 0;
                float worst = 0f, least = 0f;
                while (Time.timeAsDouble < end && dead < 0)
                {
                    yield return Kept(10);
                    sec += 10;
                    float gap = OverSnow(p);
                    worst = Mathf.Max(worst, gap);
                    least = Mathf.Min(least, gap);
                    if (sec % 30 == 0) Log($"   {sec} s: {Hole(p.Mid)}; it lies {gap * 100f:0.0} cm over the drawn snow; {Parts(p)}");
                    if (sec == 60) yield return HollowStill($"1_stick_{word}_60s", at);
                    if (!p.AnyHot) dead = sec;
                }
                Log($"{word}: {(dead < 0 ? "still hot after 240 s" : $"dead after {dead:0} s")}; drawn hole, cm: {Cms(was, Drawn(at))}; {Hole(p.Mid)}; {Parts(p)}");
                yield return HollowStill($"1_stick_{word}_end", at);
                var hole = HoleOf(p.Mid);
                if (!on)
                {
                    Say(hole != null && !hole.Hollow && hole.R >= 0.5f, "off: today's hole, 1 m wide or more");
                    continue;
                }
                Say(hole != null && hole.Hollow && hole.R < 0.4f && hole.Depth > 0.02f, "on: a small hollow, not a pit");
                Say(worst < 0.06f && least > -0.04f, $"the stick lies on the hollow's floor: {least * 100f:0.0} to {worst * 100f:0.0} cm over the drawn snow");
                Say(was[8] - Drawn(at)[8] < 0.02f, "the snow 0.8 m off stands");
                stickAt = p.Mid;
                stickR = hole != null ? hole.R : 0f;
                stickD = was[0] - Drawn(hole != null ? new Vector3(hole.At.x, 0f, hole.At.y) : at)[0];
            }

            // 2. the torch in the hand: laid down, and thrown
            LoopTorch.On = true;
            var k0 = WoodFire.Kinds.First(k => k.kind == "stick");
            foreach (bool thrown in new[] { false, true })
            {
                O.Move.Place(Ground(he + (thrown ? new Vector3(12f, 0f, -14f) : new Vector3(-6f, 0f, 0f))), thrown ? 90f : 270f);
                yield return Kept(3);
                var p = TorchStick(k0.cm, k0.len);
                yield return IntoHand(p);
                yield return Kept(6);
                yield return LookAt(O.Valley.Player.transform.position + (thrown ? Vector3.right * 6f : Vector3.left * 2f));
                if (thrown) Say(Wood.ThrowTop(), "the torch is thrown at the snow");
                else Wood.SetDown();
                yield return Until(() => !p.Held, 10);
                yield return Kept(4);
                var at = p.Mid;
                float worst = 0f, least = 0f;
                for (int sec = 0; sec <= 90; sec += 10)
                {
                    float gap = OverSnow(p);
                    if (sec >= 10) { worst = Mathf.Max(worst, gap); least = Mathf.Min(least, gap); }
                    if (sec % 30 == 0) Log($"   {(thrown ? "thrown" : "laid")}, {sec} s: {Hole(p.Mid)}; {gap * 100f:0.0} cm over the drawn snow, moved {(p.Mid - at).magnitude * 100f:0} cm; {LooseHere(p.Mid) * 100f:0} cm loose snow there; {Parts(p)}");
                    if (sec == 60) yield return HollowStill(thrown ? "2_torch_thrown_60s" : "2_torch_laid_60s", p.Mid);
                    yield return Kept(10);
                }
                var hole = HoleOf(p.Mid);
                Say(hole != null && hole.Hollow, $"{(thrown ? "thrown" : "laid")}: it has a small hollow; {Hole(p.Mid)}");
                Say(worst < 0.08f && least > -0.04f, $"{(thrown ? "thrown" : "laid")}: it lies on the snow that is drawn: {least * 100f:0.0} to {worst * 100f:0.0} cm over it");
            }

            // 3. a fire that grows: a stick more every 20 s, then a log; kept burning
            O.Move.Place(Ground(he + new Vector3(0f, 0f, 14f)), 90f);
            yield return Kept(3);
            {
                var at = Ground(he + new Vector3(4f, 0f, 14f));
                var first = Drawn(at);
                var last = first;
                float half = 0f;
                var fire = new List<WoodPiece> { DropStick(at) };
                float turnKw = 0f, step = 0f, wide = 0f;
                double t0G = Time.timeAsDouble, next = t0G + 20, turned = -1, looked = t0G;
                bool stillA = false, stillB = false;
                while (Time.timeAsDouble < t0G + 420)
                {
                    foreach (var p in fire) for (int i = 0; i < p.S.Length; i++) { p.S[i].Kg = p.S[i].Kg0; if (p.S[i].S != SegState.Burning) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; } }
                    Keep();
                    yield return null;
                    double now = Time.timeAsDouble;
                    if (now >= next && fire.Count < 14)
                    {
                        next = now + 20;
                        var on = fire[0].Mid + Vector3.up * (0.05f + 0.02f * fire.Count);
                        fire.Add(fire.Count < 8 ? HollowPiece("stick", k0.cm, k0.len, on, fire.Count * 50f) : HollowPiece("log", 8f, 0.45f, on, fire.Count * 50f));
                    }
                    var hole = HoleOf(at);
                    if (hole == null || now - looked < 0.5) continue;
                    var y = Drawn(new Vector3(hole.At.x, 0f, hole.At.y));
                    if (looked > t0G + 1) for (int k = 0; k < HollowN; k++) step = Mathf.Max(step, Mathf.Abs(y[k] - last[k]));
                    // half as deep as the middle: the hole's edge
                    float lip = y[HollowN - 1], mark = 0.5f * (lip + y[0]), r = 0f;
                    for (int k = 1; k < HollowN; k++) if (y[k] >= mark) { r = (k - (y[k] - mark) / Mathf.Max(1e-4f, y[k] - y[k - 1])) * 0.1f; break; }
                    if (half > 0f && lip - y[0] > 0.05f) wide = Mathf.Max(wide, Mathf.Abs(r - half));
                    if (lip - y[0] > 0.05f) half = r;
                    if (turnKw == 0f && hole.Turn > 0f) { turnKw = hole.Kw; Log($"   {now - t0G:0} s: it starts to go over at {turnKw:0.00} kW; {Hole(at)}"); }
                    if (turned < 0 && !hole.Hollow) { turned = now - t0G; Log($"   {turned:0} s: today's pit now; {Hole(at)}"); }
                    if ((int)((now - t0G) / 30) != (int)((looked - t0G) / 30)) Log($"   {now - t0G:0} s, {fire.Count} pieces: {Hole(at)}; drawn, cm: {Cms(first, y)}");
                    last = y;
                    looked = now;
                    if (!stillA && hole.Turn > 0.45f) { stillA = true; yield return HollowStill("3_grows_half_over", at); last = null; }
                    if (!stillB && turned > 0 && now - t0G > turned + 60) { stillB = true; yield return HollowStill("3_grows_todays_pit", at); last = null; }
                    if (last == null) { last = Drawn(new Vector3(hole.At.x, 0f, hole.At.y)); half = 0f; }
                }
                Say(turnKw >= 2.5f, $"it goes over into today's pit at {turnKw:0.00} kW");
                Say(turned > 0, "and it is today's pit in the end");
                Say(step < 0.03f, $"the largest step down of the drawn snow in half a second: {step * 1000f:0} mm");
                Say(wide < 0.06f, $"the largest step of the hole's half width in half a second: {wide * 1000f:0} mm");
                foreach (var p in fire) Wood.W.Pieces.Remove(p);
            }

            Vector3 nearAt = default, awayAt = default;
            // 4. he goes away while a stick burns, against one he stood by
            LoopTorch.On = false;
            {
                O.Move.Place(Ground(he + new Vector3(0f, 0f, 26f)), 90f);
                yield return Kept(3);
                var near = Ground(he + new Vector3(4f, 0f, 26f));
                var away = Ground(he + new Vector3(4f, 0f, 30f));
                var wasN = Drawn(near);
                var pn = DropStick(near);
                yield return Kept(60);
                var hn = HoleOf(pn.Mid);
                float nr = hn != null ? hn.R : 0f, nd = hn != null ? hn.Depth : 0f;
                Log($"near, 60 s: {Hole(pn.Mid)}; drawn, cm: {Cms(wasN, Drawn(near))}; {Parts(pn)}");
                var wasA = Drawn(away);
                DropStick(away);
                yield return Kept(15);
                int pages = 0;
                double gone = 0;
                System.Action<WoodFireRig.FrozenPage, Vector3> back = (f, c) =>
                {
                    foreach (var q in f.Fires)
                    {
                        if (((q.At + c) - away).magnitude > 1.5f) continue;
                        pages++;
                        gone = System.Math.Min(O.Valley.Ground.PlayTime, q.DiesAt) - f.FrozenAt;
                    }
                };
                Wood.PageBack += back;
                O.Move.Place(Ground(he + new Vector3(700f, 0f, 0f)), 90f);
                yield return Kept(40);
                O.Move.Place(Ground(he + new Vector3(0f, 0f, 26f)), 90f);
                yield return Until(() => pages > 0, 30);
                O.Move.Place(Ground(he + new Vector3(0f, 0f, 26f)), 90f); // the ground here is loaded only now: the first height was the far one's
                yield return Kept(1);
                var left = Wood.W.Pieces.FirstOrDefault(q => Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), new Vector2(away.x, away.z)) < 0.5f);
                Say(left != null && OverSnow(left) < 0.06f && OverSnow(left) > -0.04f, $"a second after he is back its stick lies on the floor: {(left != null ? OverSnow(left) * 100f : -99f):0.0} cm over the drawn snow");
                Wood.PageBack -= back;
                var ha = HoleOf(away);
                Log($"away: its page came back {pages} time(s), it burnt {gone:0} s without him; {Hole(away)}; drawn, cm: {Cms(wasA, Drawn(away))}");
                Say(pages > 0 && ha != null && ha.Hollow, "the fire he left has a small hollow");
                Say(ha != null && Mathf.Abs(ha.R - nr) < 0.03f && Mathf.Abs(ha.Depth - nd) < 0.05f, $"as wide and deep as the one he stood by: {(ha != null ? ha.R : 0f):0.00} against {nr:0.00} m, {(ha != null ? ha.Depth * 100f : 0f):0} against {nd * 100f:0} cm");
                yield return HollowStill("4_he_was_away", away);
                // FORCED: the near one put out, for the load
                for (int i = 0; i < pn.S.Length; i++) { pn.S[i].S = SegState.Cold; pn.S[i].Heat = 0f; pn.S[i].Kw = 0f; }
                nearAt = pn.Mid;
                awayAt = away;
                yield return Kept(3);
            }

            // 5. a save and a load: a dead stick's hollow stays, a burning one's too
            {
                var h1 = HoleOf(stickAt);
                var mid = h1 != null ? new Vector3(h1.At.x, 0f, h1.At.y) : stickAt;
                var y0 = Drawn(mid);
                string save = Path.Combine(Application.temporaryCachePath, "small_hollow.sav");
                Log("   " + O.SaveDebug(save));
                Log("   " + O.LoadDebug(save));
                yield return Kept(4);
                Log($"after a load: the first stick's {Hole(stickAt)}; it was {stickR:0.00} m, {stickD * 100f:0} cm");
                Say(Mathf.Abs(Drawn(mid)[0] - y0[0]) < 0.02f, $"a save and a load leave the drawn hollow: {(Drawn(mid)[0] - y0[0]) * 100f:0.0} cm moved");
                foreach (var (who, at) in new[] { ("the dead stick", nearAt), ("the burning stick", awayAt) })
                {
                    var lies = Wood.W.Pieces.Where(q => Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), new Vector2(at.x, at.z)) < 0.5f).ToArray();
                    Say(lies.Length > 0 && HoleOf(at) != null && lies.All(q => OverSnow(q) < 0.06f && OverSnow(q) > -0.04f), $"after the load {who} lies in its hollow: {string.Join(", ", lies.Select(q => $"{OverSnow(q) * 100f:0.0} cm"))} over the drawn snow; {Hole(at)}");
                }
                yield return HollowStill("5_after_a_load", nearAt);
            }
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // the thin square line in the snow round a hollow: does the fine snow layer draw it for a footprint too, with every switch off?
        // By day, from the same eye as the other pictures. Then the light is changed bit by bit, to see what makes the line
        // a stick that burned while he was away: are its flames drawn when he is back, with fire.small_hollow off and on? And why his own steps left no print
        static IEnumerator RunHollowBack()
        {
            yield return HollowWorld();
            var home = O.Valley.Player.transform.position;
            var he = Ground(home + new Vector3(60f, 0f, -30f));
            foreach (bool on in new[] { false, true })
            {
                FirePits.SmallOn = on;
                string name = on ? "back_on" : "back_off";
                var stand = Ground(he + new Vector3(0f, 0f, on ? 26f : 0f));
                var away = stand + new Vector3(4f, 0f, 4f);
                O.Move.Place(stand, 90f);
                yield return Kept(3);
                DropStick(Ground(away));
                yield return Kept(15);
                Log($"{name}, before he goes: {LightAt(away)}; {Tongues(away)}");
                yield return HollowStill(name + "_0_before", Ground(away));
                O.Move.Place(Ground(he + new Vector3(700f, 0f, 0f)), 90f);
                yield return Kept(40);
                bool back = false;
                System.Action<WoodFireRig.FrozenPage, Vector3> came = (f, c) => { if (f.Fires.Any(q => (q.At + c - away).magnitude < 1.5f)) back = true; };
                Wood.PageBack += came;
                O.Move.Place(stand, 90f);
                yield return Until(() => back, 30);
                Wood.PageBack -= came;
                O.Move.Place(Ground(stand), 90f); // the ground here is loaded only now: the first height was the far one's, 138 m up
                Say(back, name + ": its page came back");
                float t0 = Time.time;
                foreach (float s in new[] { 1f, 3f, 6f, 12f, 25f })
                {
                    while (Time.time - t0 < s) yield return Kept(0.1);
                    Log($"{name}, {Time.time - t0:0.0} s: {LightAt(away)}; {Tongues(away)}");
                    yield return HollowStill($"{name}_{s:00}s", Ground(away));
                }
            }
            FirePits.SmallOn = false;
            Say(Cold.Deaths == 0, "he died no time");
            GateInput.Begin();
            yield return GateInput.Click();
            var feet = WorldFeet.I;
            O.Move.Place(Ground(he + new Vector3(0f, 0f, 12f)), 90f);
            yield return Kept(3);
            int prints = feet.Prints, lands = feet.Lands;
            var w = GateInput.WalkTo(O.Valley.Camera, O.Valley.Player.transform, Ground(he + new Vector3(10f, 0f, 12f)), 0.6f, 30f);
            while (w.MoveNext()) { Keep(); yield return w.Current; }
            Log($"his steps: {feet.Lands - lands} landed, {feet.Prints - prints} prints; the last without one: {feet.LastWhy}; loose snow there {Loose(he + new Vector3(5f, 0f, 12f)) * 100f:0.0} cm");
            GateInput.End();
            yield return HollowStill("steps", Ground(he + new Vector3(5f, 0f, 12f)));
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
        static float Loose(Vector3 p) => Fine.UntouchedTop(p.x, p.z) - O.Valley.Ground.FirmHeight(p.x, p.z);
        static string Tongues(Vector3 at)
        {
            var v = Object.FindObjectsByType<FireView>(FindObjectsSortMode.None).OrderBy(q => (q.transform.position - at).sqrMagnitude).FirstOrDefault();
            if (!v) return "no fire drawn";
            var on = v.GetComponentsInChildren<MeshRenderer>().Where(r => r.name.IndexOf("tongue", System.StringComparison.OrdinalIgnoreCase) >= 0 || r.name.IndexOf("flame", System.StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            return $"rank {v.NearRank}, {on.Length} flame cards: " + string.Join(", ", on.Select(r => $"{r.name} {r.transform.lossyScale.y * 100f:0} cm high, middle {(r.transform.position.y - Drawn(r.transform.position)[0]) * 100f:0} cm over the snow, {(new Vector2(r.transform.position.x - at.x, r.transform.position.z - at.z)).magnitude:0.00} m off"));
        }
        static IEnumerator RunHollowSquare()
        {
            yield return HollowWorld();
            Say(!FirePits.SmallOn, "fire.small_hollow is off");
            var home = O.Valley.Player.transform.position;
            var he = Ground(home + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);
            var bare = Ground(he + new Vector3(4f, 0f, 4f));
            yield return HollowStill("sq0_bare_snow", bare);
            var foot = Ground(he + new Vector3(8f, 0f, 4f));
            Fine.PressSole(foot, Vector3.forward, 0.16f, 0.07f, O.Valley.Ground.FirmHeight(foot.x, foot.z));
            yield return Kept(2);
            yield return HollowStill("sq1_one_footprint", foot);
            Log("one footprint: " + Seam(foot));
            int n = Fine.PressBowl(bare, 0.35f, 0.14f, 0.15f);
            Log($"PressBowl alone, no fire: {n} points");
            yield return Kept(2);
            yield return HollowStill("sq2_bowl_alone", bare);
            Log("PressBowl alone: " + Seam(bare));

            var chunks = O.Valley.Chunks.GetComponentsInChildren<MeshRenderer>(true);
            var prints = Fine.GetComponentsInChildren<MeshRenderer>(true).Where(r => !chunks.Contains(r)).ToArray();
            Log($"{chunks.Length} ground pieces ({chunks[0].shadowCastingMode}, material {chunks[0].sharedMaterial.name}), {prints.Length} fine pieces ({prints[0].shadowCastingMode}, {prints[0].sharedMaterial.name}, {(prints[0].sharedMaterial == chunks[0].sharedMaterial ? "the same" : "another")} material)");
            var cast = chunks.Select(r => r.shadowCastingMode).ToArray();
            foreach (var r in chunks) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            yield return HollowStill("sq3_ground_casts_no_shadow", bare);
            for (int i = 0; i < chunks.Length; i++) chunks[i].shadowCastingMode = cast[i];
            foreach (var r in prints) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            yield return HollowStill("sq4_fine_casts_no_shadow", bare);
            foreach (var r in prints) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            var sun = RenderSettings.sun;
            var sh = sun.shadows;
            sun.shadows = LightShadows.None;
            yield return HollowStill("sq5_no_sun_shadow", bare);
            sun.shadows = sh;
            Fine.ProbeJoin(false);
            yield return Kept(1);
            yield return HollowStill("sq6_no_sheets", bare);
            Fine.ProbeJoin(true);

            // his own steps: he walks past
            var from = Ground(he + new Vector3(0f, 0f, 12f));
            var to = Ground(he + new Vector3(10f, 0f, 12f));
            O.Move.Place(from, 90f);
            yield return Kept(3);
            var w = GateInput.WalkTo(O.Valley.Camera, O.Valley.Player.transform, to, 0.6f, 30f);
            while (w.MoveNext()) { Keep(); yield return w.Current; }
            yield return Kept(2);
            yield return HollowStill("sq7_his_own_steps", Ground(he + new Vector3(5f, 0f, 12f)));
            Log("his own steps: " + Seam(Ground(he + new Vector3(5f, 0f, 12f))));

            // the hollow under a real fire, fed until it is today's pit: the seam before, during and after, measured on the drawn meshes
            FirePits.SmallOn = true;
            O.Move.Place(Ground(he + new Vector3(0f, 0f, -20f)), 90f);
            yield return Kept(4);
            var fed = Ground(he + new Vector3(4f, 0f, -20f));
            yield return HollowStill("sq8_fed_0_before", fed);
            var first = DropStick(fed);
            foreach (int s in new[] { 5, 30, 60 })
            {
                yield return Kept(s == 5 ? 5 : s == 30 ? 25 : 30);
                yield return HollowStill($"sq8_fed_1_one_stick_{s}s", fed);
                Log($"one stick, {s} s: {Hole(first.Mid)}; {Seam(fed)}");
            }
            bool half = false, over = false;
            var fire = new List<WoodPiece> { first };
            var kind = WoodFire.Kinds.First(k => k.kind == "stick");
            for (int s = 0; s < 240 && !over; s += 10)
            {
                if (s % 20 == 0 && fire.Count < 8) fire.Add(HollowPiece("stick", kind.cm, kind.len, first.Mid + Vector3.up * (0.05f + 0.02f * fire.Count), fire.Count * 50f));
                yield return Fed(fire, 10);
                var h = HoleOf(fed);
                if (h == null) continue;
                Log($"fed, {s + 10} s, {fire.Count} sticks: {Hole(fed)}; {Seam(fed)}");
                if (!half && h.Hollow && h.Turn > 0.3f) { half = true; yield return HollowStill("sq8_fed_2_half_over", fed); }
                if (!h.Hollow) { over = true; yield return HollowStill("sq8_fed_3_just_a_pit", fed); }
            }
            yield return Fed(fire, 60);
            Say(over, "the fed fire went over into a pit");
            yield return HollowStill("sq8_fed_4_pit", fed);
            Log($"the pit in the end: {Seam(fed)}");

            // a stick left alone: its light and flame when he is back, and ten seconds on
            FirePits.SmallOn = true;
            O.Move.Place(Ground(he + new Vector3(0f, 0f, 26f)), 90f);
            yield return Kept(3);
            var away = Ground(he + new Vector3(4f, 0f, 30f));
            DropStick(away);
            yield return Kept(15);
            Log("before he goes: " + LightAt(away));
            O.Move.Place(Ground(he + new Vector3(700f, 0f, 0f)), 90f);
            yield return Kept(40);
            O.Move.Place(Ground(he + new Vector3(0f, 0f, 26f)), 90f);
            yield return Until(() => Wood.W.Pieces.Any(q => (q.Mid - away).magnitude < 1f), 30);
            for (int s = 0; s <= 30; s++)
            {
                if (s < 5 || s % 5 == 0) Log($"back, {s} s: " + LightAt(away));
                yield return Kept(1);
            }
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
        // the drawn meshes within 2.5 m: the largest step between two fine tiles at a point both draw, and between a fine tile and the
        // ground piece at a ground point both draw (the ground sinks its points under the fine layer, those are left out), in mm; and
        // how far their normals lean apart there, deg, and their bend (uv1.x)
        static string Seam(Vector3 at)
        {
            var chunkFilters = O.Valley.Chunks.GetComponentsInChildren<MeshFilter>(true);
            var isChunk = new HashSet<MeshFilter>(chunkFilters);
            var seen = new Dictionary<Vector2Int, List<(MeshFilter mf, float y, Vector3 n, float bend)>>();
            void Read(MeshFilter mf, bool ground)
            {
                var m = mf ? mf.sharedMesh : null;
                if (!m || m.vertexCount == 0) return;
                var b = m.bounds; b.center += mf.transform.position; b.Expand(new Vector3(5f, 999f, 5f));
                if (!b.Contains(at)) return;
                var vs = m.vertices; var ns = m.normals; var uv = new List<Vector2>(); m.GetUVs(1, uv);
                for (int i = 0; i < vs.Length; i++)
                {
                    var p = mf.transform.TransformPoint(vs[i]);
                    if (Mathf.Abs(p.x - at.x) > 2.5f || Mathf.Abs(p.z - at.z) > 2.5f) continue;
                    if (ground && p.y < O.Valley.Ground.SurfaceHeight(p.x, p.z) - 0.2f) continue;
                    var k = new Vector2Int(Mathf.RoundToInt((p.x - O.Valley.Ground.Origin.x) / Fine.Fine), Mathf.RoundToInt((p.z - O.Valley.Ground.Origin.y) / Fine.Fine));
                    if (!seen.TryGetValue(k, out var l)) seen[k] = l = new List<(MeshFilter, float, Vector3, float)>();
                    l.Add((mf, p.y, ns.Length > i ? ns[i] : Vector3.up, uv.Count > i ? uv[i].x : 0f));
                }
            }
            foreach (var mf in chunkFilters) Read(mf, true);
            foreach (var mf in Fine.GetComponentsInChildren<MeshFilter>(true)) if (!isChunk.Contains(mf) && mf.name.StartsWith("Snow prints ")) Read(mf, false);
            var step = new float[2]; var lean = new float[2]; var bend = new float[2]; var n = new int[2]; var over1 = new int[2]; var where = new Vector2Int[2];
            foreach (var kv in seen)
                for (int a = 0; a < kv.Value.Count; a++)
                    for (int c = a + 1; c < kv.Value.Count; c++)
                    {
                        var p = kv.Value[a]; var q = kv.Value[c];
                        if (p.mf == q.mf || (isChunk.Contains(p.mf) && isChunk.Contains(q.mf))) continue;
                        int g = isChunk.Contains(p.mf) || isChunk.Contains(q.mf) ? 1 : 0;
                        float d = Mathf.Abs(p.y - q.y);
                        n[g]++;
                        if (d > 0.001f) over1[g]++;
                        if (d > step[g]) { step[g] = d; where[g] = kv.Key; }
                        lean[g] = Mathf.Max(lean[g], Vector3.Angle(p.n, q.n));
                        bend[g] = Mathf.Max(bend[g], Mathf.Abs(p.bend - q.bend));
                    }
            string One(int g) => $"{n[g]} shared points, {over1[g]} over 1 mm apart, most {step[g] * 1000f:0.00} mm, normals {lean[g]:0.0} deg, bend {bend[g]:0.000}";
            return $"SEAM fine to fine: {One(0)}; fine to ground: {One(1)}";
        }
        // FORCED: the wood keeps burning and loses nothing
        static IEnumerator Fed(List<WoodPiece> fire, double s)
        {
            double to = Time.timeAsDouble + s;
            while (Time.timeAsDouble < to)
            {
                foreach (var p in fire) for (int i = 0; i < p.S.Length; i++) { p.S[i].Kg = p.S[i].Kg0; if (p.S[i].S != SegState.Burning) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; } }
                Keep();
                yield return null;
            }
        }
        static string LightAt(Vector3 at)
        {
            var g = Wood.W.Groups.OrderBy(q => (q.At - at).sqrMagnitude).FirstOrDefault();
            var v = Object.FindObjectsByType<FireView>(FindObjectsSortMode.None).Where(q => q.Lamp).OrderBy(q => (q.transform.position - at).sqrMagnitude).FirstOrDefault();
            string fire = g != null && (g.At - at).magnitude < 1f ? $"{g.Kw:0.00} kW, flame {g.FlameM:0.00} m, {g.Burning} of {g.Segs} parts burn" : "no fire";
            return fire + (v ? $"; its light {(v.Lamp.enabled ? "on" : "off")} {v.Lamp.intensity:0.00}, colour {v.Lamp.color}, {v.Feet.Count} flame feet" : "; no light");
        }

        // ten small fires kept burning, the switch off and on by turns: the frame's middle, ms. A reading; run alone on the PC
        static IEnumerator RunHollowCost()
        {
            yield return HollowWorld();
            var home = O.Valley.Player.transform.position;
            int vs = QualitySettings.vSyncCount, fps = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            var ms = new[] { new List<float>(), new List<float>() };
            var flush = new[] { new List<(float Ms, float Flush, int Tiles)>(), new List<(float Ms, float Flush, int Tiles)>() };
            for (int round = 0; round < 8; round++)
            {
                int on = round % 2;
                FirePits.SmallOn = on == 1;
                var he = Ground(home + new Vector3(60f, 0f, -30f + round * 12f));
                O.Move.Place(he, 90f);
                yield return Kept(4);
                var fires = new List<WoodPiece>();
                for (int k = 0; k < 10; k++) fires.Add(DropStick(he + new Vector3(3f + 2f * (k % 5), 0f, k < 5 ? -1.5f : 1.5f)));
                yield return Kept(3);
                int seenF = Time.frameCount;
                double end = UnityEditor.EditorApplication.timeSinceStartup + 25;
                while (UnityEditor.EditorApplication.timeSinceStartup < end)
                {
                    foreach (var p in fires) for (int i = 0; i < p.S.Length; i++) { p.S[i].Kg = p.S[i].Kg0; p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; }
                    Keep();
                    yield return null;
                    if (Time.frameCount == seenF) continue;
                    seenF = Time.frameCount;
                    ms[on].Add(Time.unscaledDeltaTime * 1000f);
                    // what the drawn snow's fine tiles took of that same frame
                    flush[on].Add((Time.unscaledDeltaTime * 1000f, Fine.LastFlushMs, Fine.LastFlushMs > 0f ? Fine.LastTiles : 0));
                }
                var holes = Wood.W.Pits.Pits.Where(q => q.Live).ToArray();
                Log($"   round {round}, {(on == 1 ? "on" : "off")}: {holes.Length} holes, {holes.Count(q => q.Hollow)} of them small hollows");
                foreach (var p in fires) Wood.W.Pieces.Remove(p);
            }
            for (int on = 0; on < 2; on++)
            {
                var s = ms[on].OrderBy(x => x).ToList();
                Log($"{(on == 1 ? "on " : "off")}: {s.Count} frames, middle {s[s.Count / 2]:0.00} ms, one in a hundred over {s[s.Count * 99 / 100]:0.0} ms, mean {s.Average():0.00} ms");
                var slow = flush[on].OrderByDescending(x => x.Ms).Take(Mathf.Max(1, s.Count / 100)).ToList();
                var drew = flush[on].Where(x => x.Tiles > 0).ToList();
                Log($"{(on == 1 ? "on " : "off")}: the fine tiles were built again in {drew.Count} frames, {(drew.Count > 0 ? drew.Average(x => x.Tiles) : 0):0.0} tiles and {(drew.Count > 0 ? drew.Average(x => x.Flush) : 0):0.0} ms each time, at most {(drew.Count > 0 ? drew.Max(x => x.Tiles) : 0)} tiles, {(drew.Count > 0 ? drew.Max(x => x.Flush) : 0):0.0} ms; of the slowest {slow.Count} frames {slow.Count(x => x.Tiles > 0)} did, {slow.Average(x => x.Flush):0.0} ms of each on the mean");
            }
            QualitySettings.vSyncCount = vs;
            Application.targetFrameRate = fps;
        }
    }
}
