using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SOOT-1, the fire's own writer, in the play world: a fire that burns a night's ten minutes, a stick dropped alight, a load,
    // and a fire he walks away from. Needs snow.soot on as Play starts: -mySwitches <a file with snow.soot,1>.
    // Pictures go to GE_SOOT_OUT, outside git. FORCED: the fire is kept fed, he is kept well, the night scene's own weather is off.
    public static partial class HudGate
    {
        public static void FireSoot()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("fire_soot.txt", RunFireSoot());
        }

        static void Burns(WoodPiece p)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
        }

        static WoodPiece[] SootFire(Vector3 at)
        {
            var logs = new WoodPiece[3];
            for (int k = 0; k < logs.Length; k++)
            {
                var along = Quaternion.Euler(0f, k * 60f, 0f) * Vector3.right * 0.22f;
                var mid = at + Vector3.up * (0.06f + 0.1f * k);
                logs[k] = Wood.W.MakeOf("log", 11f, 0.45f, 0f, mid - along, mid + along);
                Burns(logs[k]);
                Wood.W.Pieces.Add(logs[k]);
            }
            return logs;
        }

        static void Feed(WoodPiece[] logs)
        {
            foreach (var l in logs)
                for (int i = 0; i < l.S.Length; i++)
                {
                    if (l.S[i].Kg > 0.6f * l.S[i].Kg0 && l.S[i].S == SegState.Burning) continue;
                    l.S[i].Kg = l.S[i].Kg0;
                    l.S[i].S = SegState.Burning;
                    l.S[i].Heat = 1f;
                }
        }

        // the mean soot on a ring round a place
        static float SootRing(Vector3 at, float r)
        {
            float sum = 0f;
            for (int k = 0; k < 24; k++)
            {
                var d = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * r;
                sum += SnowSoot.Read(at.x + d.x, at.z + d.z);
            }
            return sum / 24f;
        }
        static string SootRow(Vector3 at) => string.Join("  ", new[] { 0f, 0.25f, 0.5f, 0.75f, 1f, 1.5f, 2f, 3f, 4f }.Select(r => $"{r:0.00} m {SootRing(at, r):0.00}"));

        // the brightness of the snow on a ring round a place, in a picture from above by day
        static float ringLight;
        // the same on a second ring, clean snow past the mark
        static float cleanLight;
        static float RingLight(Camera cam, Texture2D t, Vector3 at, float ring)
        {
            float sum = 0f;
            for (int k = 0; k < 24; k++)
            {
                var v = cam.WorldToViewportPoint(Ground(at + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * ring));
                sum += t.GetPixelBilinear(v.x, v.y).grayscale;
            }
            return sum / 24f;
        }
        static IEnumerator SootStill(string name, Vector3 at, float ring, float cleanRing = 2.2f)
        {
            float clock = O.Clock.T;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            yield return Kept(1);
            var cam = new GameObject("soot still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.aspect = 1280f / 720f;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            foreach (bool above in new[] { false, true })
            {
                cam.transform.position = at + (above ? new Vector3(0.3f, 6f, 0.3f) : new Vector3(-3.2f, 1.7f, -2.4f));
                cam.transform.LookAt(at);
                cam.Render();
                RenderTexture.active = rt;
                t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                t.Apply();
                RenderTexture.active = null;
                string to = System.Environment.GetEnvironmentVariable("GE_SOOT_OUT");
                if (string.IsNullOrEmpty(to)) continue;
                Directory.CreateDirectory(to);
                File.WriteAllBytes(Path.Combine(to, name + (above ? "_above.png" : "_4m.png")), t.EncodeToPNG());
            }
            ringLight = RingLight(cam, t, at, ring);
            cleanLight = RingLight(cam, t, at, cleanRing);
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(rt);
            Object.Destroy(t);
            O.Clock.Set(clock);
        }

        static IEnumerator RunFireSoot()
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
            Say(SnowSoot.On && FireScene.FireSoot.I, "snow.soot is on and the fire's writer is in the scene");
            if (!SnowSoot.On) yield break;
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var set = FireScene.FireSoot.S;
            var home = O.Valley.Player.transform.position;
            var he = Ground(home + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);
            var at = Ground(he + Vector3.right * 5f);
            Say(SootRing(at, 0.5f) == 0f && SootRing(at, 2f) == 0f, $"clean snow before the fire, {O.Valley.Ground.SnowDepth(at.x, at.z):0.00} m deep");
            yield return SootStill("fire_0_before", at, 1.2f);
            float clean = ringLight;

            // 1. a fire kept fed for ten minutes
            var logs = SootFire(at);
            for (int m = 1; m <= 10; m++)
            {
                double to = Time.timeAsDouble + 60;
                while (Time.timeAsDouble < to)
                {
                    Feed(logs);
                    Keep();
                    yield return null;
                }
                var near = Wood.W.Pits.Near(new Vector2(at.x, at.z));
                Log($"   {m} min: hole {(near != null ? near.R : 0f):0.00} m, burnt {(near != null ? near.BurnS : 0f):0} s; soot at {SootRow(at)}");
                if (m == 2) yield return SootStill("fire_1_two_minutes", at, 1.2f);
                if (m != 5) continue;
                yield return SootStill("fire_1_five_minutes", at, 2f, 4.5f);
                Say(SootRing(at, 2f) > 0.2f && SootRing(at, 3f) < 0.5f * SootRing(at, 2f), $"five minutes: grey at 2 m ({SootRing(at, 2f):0.00}), thinning out at 3 m ({SootRing(at, 3f):0.00})");
                Say(ringLight < 0.93f * cleanLight, $"IN THE PICTURE the snow at 2 m is darker by day: {ringLight:0.00} against {cleanLight:0.00} clean");
            }
            var pit = Wood.W.Pits.Near(new Vector2(at.x, at.z));
            Say(pit != null && Vector2.Distance(pit.At, new Vector2(at.x, at.z)) < 1f, "the fire has its hole in the snow");
            if (pit == null) yield break;
            // where soot must be seen: just outside the hole
            var mid = Ground(new Vector3(pit.At.x, 0f, pit.At.y));
            float seen = pit.R + 0.3f * set.edgeM;
            Log("   past the edge: " + string.Join("  ", new[] { 0.1f, 0.25f, 0.5f, 0.75f, 1f, 1.5f }.Select(d => $"+{d:0.00} m {SootRing(mid, pit.R + d):0.00}")));
            Say(SootRing(mid, seen) > 0.6f, $"just past the melted edge ({pit.R:0.00} m) the soot is strong: {SootRing(mid, seen):0.00} at {seen:0.00} m");
            Say(SootRing(mid, pit.R + set.edgeM) < 0.5f * SootRing(mid, seen), $"it thins out past the edge: {SootRing(mid, pit.R + set.edgeM):0.00} at {pit.R + set.edgeM:0.00} m");
            Say(SootRing(at, 6f) < 0.01f, $"none at 6 m: {SootRing(at, 6f):0.00}");
            yield return SootStill("fire_2_ten_minutes", mid, seen);
            Say(ringLight < 0.85f * clean, $"IN THE PICTURE the snow round the hole is darker: {ringLight:0.00} against {clean:0.00} clean");

            // 2. a burning stick dropped alone
            var stickAt = Ground(at + new Vector3(0f, 0f, 9f));
            var k0 = WoodFire.Kinds.First(k => k.kind == "stick");
            var half = Vector3.right * k0.len * 0.5f;
            var up = Vector3.up * 0.1f;
            var stick = Wood.W.MakeOf("stick", k0.cm, k0.len, 0f, stickAt + up - half, stickAt + up + half);
            Burns(stick);
            Wood.W.Pieces.Add(stick);
            double t1 = Time.timeAsDouble + 30;
            while (Time.timeAsDouble < t1)
            {
                Feed(logs);
                Keep();
                yield return null;
            }
            // it melts a small hole of its own: the mark must show past that
            var stickPit = Wood.W.Pits.Near(new Vector2(stick.Mid.x, stick.Mid.z));
            bool own = stickPit != null && Vector2.Distance(stickPit.At, new Vector2(stick.Mid.x, stick.Mid.z)) < 1f;
            var markAt = own ? Ground(new Vector3(stickPit.At.x, 0f, stickPit.At.y)) : stick.Mid;
            float past = own ? stickPit.R + 0.1f : 0.2f;
            Say(SootRing(markAt, past) > 0.6f && SootRing(markAt, 2f) < 0.01f, $"a dropped torch leaves one small mark past its hole ({(own ? stickPit.R : 0f):0.00} m): soot at {SootRow(markAt)}");
            yield return SootStill("torch_mark", markAt, past);
            Say(ringLight < 0.8f * cleanLight, $"IN THE PICTURE the dropped torch's mark is plain: {ringLight:0.00} against {cleanLight:0.00} clean");

            // 2b. a torch burnt down to the hand and let go. FORCED: the hand's burning is not waited for, all but its last part is made ash
            // well away from the fire and from the other stick: their soot must not be read as the mark
            var by = Ground(he + new Vector3(-8f, 0f, 0f));
            O.Move.Place(by, 270f);
            yield return Kept(3);
            var down = Wood.W.MakeOf("stick", k0.cm, k0.len, 0f, by + up - half, by + up + half);
            Wood.W.Pieces.Add(down);
            yield return Wait(0.2);
            bool held = Wood.TakeIntoHand(down);
            yield return Kept(1);
            Burns(down);
            // the writer looks every 2 s
            double t2 = Time.timeAsDouble + 5;
            while (Time.timeAsDouble < t2)
            {
                Burns(down);
                Keep();
                yield return null;
            }
            for (int i = 0; i < down.S.Length; i++)
            {
                down.S[i].S = i == 0 ? SegState.Cold : SegState.Ash;
                down.S[i].Heat = 0f;
                down.S[i].Kw = 0f;
                if (i > 0) down.S[i].Kg = 0f;
            }
            Say(held && down.Held, "the burnt-down torch is in his hand");
            var lies = O.Valley.Player.transform.position;
            Say(SootRing(lies, 0.5f) < 0.01f, $"none falls from it while he holds it: {SootRing(lies, 0.5f):0.00}");
            Wood.QTap();
            yield return Kept(8);
            Say(!down.AnyHot, "it lies there dead");
            var end = down.S[0].At;
            float smudge = new[] { 0f, 0.2f }.Max(r => SootRing(end, r));
            float clear = new[] { mid, markAt }.Min(q => Vector2.Distance(new Vector2(q.x, q.z), new Vector2(end.x, end.z)));
            Say(clear > 6f, $"it lies {clear:0.0} m from the nearest fire");
            Say(smudge > 0.9f && SootRing(end, 1.2f) < 0.01f, $"let go it leaves the same small mark: soot at {SootRow(end)}");
            yield return SootStill("torch_burnt_down_mark", end, 0.2f);
            Say(ringLight < 0.8f * cleanLight, $"IN THE PICTURE the burnt-down torch's mark is plain: {ringLight:0.00} against {cleanLight:0.00} clean");
            O.Move.Place(he, 90f);
            yield return Kept(2);

            // 3. a save and a load give the soot back, and the load writes nothing by itself
            string save = Path.Combine(Application.temporaryCachePath, "fire_soot.sav");
            float before = SootRing(mid, seen);
            Log("   " + O.SaveDebug(save));
            Log("   " + O.LoadDebug(save));
            yield return Kept(4);
            float after = SootRing(mid, seen);
            Say(after > before - 0.02f && after < before + 0.08f, $"a save and a load: {before:0.00} before, {after:0.00} after");

            // 4. he walks away while a fire burns: what it burnt without him is on the snow when he is back
            var far = Ground(he + new Vector3(0f, 0f, -25f));
            logs = SootFire(far);
            yield return Kept(20);
            foreach (var l in logs) for (int i = 0; i < l.S.Length; i++) l.S[i].Kg = l.S[i].Kg0;
            float left = SootRing(far, 0.4f);
            int pages = 0;
            System.Action<WoodFireRig.FrozenPage, Vector3> back = (f, c) =>
            {
                foreach (var q in f.Fires)
                {
                    if (((q.At + c) - far).magnitude > 2f) continue;
                    pages++;
                    Log($"   the fire is back: it burnt {System.Math.Min(O.Valley.Ground.PlayTime, q.DiesAt) - f.FrozenAt:0} s without him");
                }
            };
            Wood.PageBack += back;
            O.Move.Place(Ground(he + new Vector3(700f, 0f, 0f)), 90f);
            yield return Kept(180);
            O.Move.Place(he, 180f);
            yield return Kept(6);
            Wood.PageBack -= back;
            Say(pages > 0, $"its page froze and came back ({pages})");
            float now = new[] { 0.4f, 0.6f, 0.8f, 1f }.Max(r => SootRing(far, r));
            Say(now > left + 0.1f, $"3 minutes away: the soot round it was {left:0.00}, now {now:0.00}; {SootRow(far)}");
            yield return SootStill("fire_3_he_was_away", far, 0.8f);
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
