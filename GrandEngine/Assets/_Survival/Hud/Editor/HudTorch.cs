using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    // TORCH-1: the play world, seed 1, at night. A burning stick from the pick-up to the hand on the real clock, dropped in the
    // snow, thrown in a fire, blown out, a fat stick, and the switch off. Pictures go to GE_TORCH_OUT, outside git.
    public static partial class HudGate
    {
        public static void Torch()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            // The run must be the same each time. The game goes on a fixed step from its first frame, and all waits count on the game's
            // clock: before, they counted real seconds, so the frames in them, the wood's physics steps and the wind (it rises with the
            // time since dusk) were other ones on every run
            GateRun.Begin();
            mostS = 7200;
            Begin("torch.txt", RunTorch());
        }

        static WoodPiece TorchStick(float cm, float len)
        {
            var at = O.Valley.Player.transform.position + O.Valley.Player.transform.forward * 0.6f + Vector3.up * 0.3f;
            var p = Wood.W.MakeOf("stick", cm, len, 0f, at - Vector3.right * len * 0.5f, at + Vector3.right * len * 0.5f);
            Alight(p);
            Wood.W.Pieces.Add(p);
            return p;
        }
        static void Alight(WoodPiece p)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
        }
        // fresh: a stick lit for the test. It lies in the open for two frames before the hand has it, and one fire step in the wind
        // puts it to embers there (a fat split stick from 1.5 m/s). Embers in the hand are no torch, so it is lit again in the hand
        static IEnumerator IntoHand(WoodPiece p, bool fresh = true)
        {
            yield return null;
            yield return null;
            string before = Parts(p);
            bool took = Wood.TakeIntoHand(p);
            if (fresh && p.S.Any(s => s.S != SegState.Burning))
            {
                Alight(p);
                Log($"the wind ({Wood.WindMs:0.0} m/s) had it before the hand did: {before}; lit again in the hand");
            }
            Say(took && Wood.Live == p, "the burning stick is in the hand");
            // the fire's next step puts it on the torch list. Asked before that it reads as gone out: so the waits before throws 2 to 5
            // ended at once, and those sticks were thrown nearly whole
            if (fresh && LoopTorch.On) yield return Until(() => LoopTorch.I && LoopTorch.I.Torches.ContainsKey(p), 3);
        }

        // is it a burning torch now: one that is not on the list is a fail, said once for each stick
        static WoodPiece missed;
        static bool TorchLit(WoodPiece p)
        {
            if (LoopTorch.I && LoopTorch.I.Torches.TryGetValue(p, out var t)) return t.Alight;
            if (missed == p) return false;
            missed = p;
            Say(false, $"NOT ON THE TORCH LIST: {Parts(p)}; Held {p.Held}, in Hands {Wood.Hands.Contains(p)}, Live {Wood.Live == p}, in the world {Wood.W.Pieces.Contains(p)}, wind {Wood.WindMs:0.0} m/s, fire.torch {LoopTorch.On}");
            return false;
        }

        // the holes in the snow near it: each fire, one stick too, melts the snow down to the ground round it
        static void Pits(WoodPiece p)
        {
            foreach (var pit in Wood.W.Pits.Pits)
            {
                float d = Vector2.Distance(pit.At, new Vector2(p.Mid.x, p.Mid.z));
                if (d < 14f) Log($"   a fire's hole in the snow {d:0.0} m from it: radius {pit.R:0.00} m, a fire in it now {pit.Live}");
            }
        }
        static string Parts(WoodPiece p) => string.Join(" ", p.S.Select(s => $"{s.S}:{s.Kg * 1000f:0}g")) + $", {p.Kg * 1000f:0} g, {p.S.Sum(s => s.Kw):0.00} kW";
        static float DrawnM(WoodPiece p) => LoopTorch.I.Torches.TryGetValue(p, out var t) ? t.Drawn * p.Len : -1f;
        // the flame sign beside the ring, as drawn
        static void HeatedSign(string when, bool want)
        {
            if (!H) H = Object.FindAnyObjectByType<GameHud>();
            bool lit = H.Top.Signs(true).Any(s => s.name == HudSigns.Heated);
            Say(lit == want, $"{when}: the flame sign is {(lit ? "on" : "off")}; the torch gives {LoopTorch.I.WarmShare:0.00} of a held flame's most, the fires on him {O.Snow.Now.HeatC:0.0} C, wind {O.Snow.ShownHereMs:0.0} m/s");
        }

        static IEnumerator TorchStill(string name, bool day = false)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_TORCH_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * (day ? 0.5f : 1f) + 60f);
            yield return Kept(0.5);
            yield return Shot();
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            var me = O.Valley.Player.transform;
            var cam = new GameObject("torch still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            cam.transform.position = me.position + Vector3.up * 1.5f + me.forward * 2.1f + me.right * 1.3f;
            cam.transform.LookAt(me.position + Vector3.up * 1.15f + me.forward * 0.35f);
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            GE.Survival.Loop.EditorTools.StillShot.Draw(cam, rt);
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(to, name + "_close.png"), t.EncodeToPNG());
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(rt);
            Object.Destroy(t);
        }

        // The torch's pool on the snow, read from a picture through his own camera: the red (0-255) of the snow on rings round him,
        // the mean of 20 pictures over 3 s (five were too few for the flicker). The snow is found by rays: his body, wood and sky do not count
        static float[] poolRed;
        const int PoolShots = 20;
        static readonly float[] poolAt = { 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 5f, 6f };
        static IEnumerator SnowPool(string name)
        {
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            yield return Kept(0.5);
            var sum = new float[poolAt.Length];
            var num = new int[poolAt.Length];
            var dark = new float[poolAt.Length];
            for (int go = 0; go <= PoolShots; go++)
            {
                yield return Kept(0.15);
                var fire = LoopTorch.I.HeldFire;
                // the last picture is without the torch's lamp: what the night itself gives the snow
                bool off = go == PoolShots;
                if (off && fire) fire.Lamp.enabled = false;
                var cam = new GameObject("torch pool").AddComponent<Camera>();
                cam.CopyFrom(Camera.main);
                LookTest.PostOn(cam);
                var rt = new RenderTexture(640, 360, 24);
                cam.targetTexture = rt;
                cam.aspect = 640f / 360f;
                cam.Render();
                if (off && fire) fire.Lamp.enabled = true;
                RenderTexture.active = rt;
                var t = new Texture2D(640, 360, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
                t.Apply();
                RenderTexture.active = null;
                var me = O.Valley.Player.transform.position;
                for (int r = 0; r < poolAt.Length; r++)
                {
                    float red = 0f;
                    int n = 0;
                    for (int k = 0; k < 48; k++)
                    {
                        float a = k * Mathf.PI / 24f;
                        var g = Ground(me + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * poolAt[r]);
                        var v = cam.WorldToViewportPoint(g);
                        if (v.z <= 0f || v.x < 0.01f || v.x > 0.99f || v.y < 0.01f || v.y > 0.99f) continue;
                        var to = g - cam.transform.position;
                        if (Physics.Raycast(cam.transform.position, to.normalized, to.magnitude - 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                        red += t.GetPixel((int)(v.x * 640f), (int)(v.y * 360f)).r * 255f;
                        n++;
                    }
                    if (off) dark[r] = n > 0 ? red / n : -1f;
                    else if (n > 0)
                    {
                        sum[r] += red / n;
                        num[r]++;
                    }
                }
                cam.targetTexture = null;
                Object.Destroy(cam.gameObject);
                Object.Destroy(rt);
                Object.Destroy(t);
            }
            poolRed = sum.Select((s, r) => num[r] > 0 ? s / num[r] : -1f).ToArray();
            Log($"   the snow in the picture, {name}: red at " + string.Join(", ", poolAt.Select((m, r) => $"{m:0.0} m {poolRed[r]:0} (lamp off {dark[r]:0})")));
            var body = O.Valley.Player.transform.position;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type != LightType.Directional && l.enabled && (l.transform.position - body).magnitude < 8f) Log($"   a light near him: {l.name}, reach {l.range:0.0} m, strength {l.intensity:0.00}, {(l.transform.position - body).magnitude:0.0} m off");
        }
        // The light flickers, and at the hand it gutters (each dip takes up to seven tenths of it), by noise read off the clock: one
        // frame says nothing. The mean of 4 s, with the least and the most of it
        static float lampReach;
        static string lampWords = "";
        static IEnumerator LampMean()
        {
            float reach = 0f;
            float k = 0f;
            float least = float.MaxValue;
            float most = 0f;
            int n = 0;
            double to = NowS + 4;
            while (NowS < to)
            {
                Keep();
                yield return null;
                if (!LoopTorch.I || !LoopTorch.I.HeldFire) continue;
                reach += LoopTorch.I.LampReachM;
                k += LoopTorch.I.LampK;
                least = Mathf.Min(least, LoopTorch.I.LampK);
                most = Mathf.Max(most, LoopTorch.I.LampK);
                n++;
            }
            lampReach = n > 0 ? reach / n : 0f;
            lampWords = n > 0 ? $"mean of {n} frames: reach {lampReach:0.0} m, strength {k / n:0.00} ({least:0.00} to {most:0.00})" : "no lamp seen";
        }

        // how far out the snow is still redder than this, m
        static float PoolWide(float[] red, float over)
        {
            float to = 0f;
            for (int r = 0; r < red.Length; r++) if (red[r] >= over) to = poolAt[r];
            return to;
        }

        // Is this ground fit for a throw: the fire here, he stands on this side of it this far off. All of it level with the fire (LevelM up or
        // down), also 3 m behind him where the camera is; nothing lies over the ground or stands in the way; no other fire and no fire's hole near
        const float LevelM = 0.3f;
        const float OnPileM = 0.45f;
        static bool ThrowSpot(Vector3 fireAt, Vector3 from, float far)
        {
            var g = O.Valley.Ground;
            for (float m = -1f; m <= far + 3f; m += 0.5f)
            {
                var q = fireAt + from * m;
                if (!g.Contains(q.x, q.z)) return false;
                float y = g.SurfaceHeight(q.x, q.z);
                if (Mathf.Abs(y - fireAt.y) > LevelM) return false;
                q.y = y;
                if (Physics.Raycast(q + Vector3.up * 20f, Vector3.down, out var hit, 40f, ~0, QueryTriggerInteraction.Ignore) && hit.point.y > y + 0.3f && !hit.transform.IsChildOf(O.Valley.Player.transform)) return false;
            }
            var side = Vector3.Cross(Vector3.up, from);
            for (int k = -1; k <= 1; k += 2)
            {
                var q = fireAt + side * k;
                if (Mathf.Abs(g.SurfaceHeight(q.x, q.z) - fireAt.y) > LevelM) return false;
            }
            foreach (var pit in Wood.W.Pits.Pits) if (Vector2.Distance(pit.At, new Vector2(fireAt.x, fireAt.z)) < pit.R + far + 1f) return false;
            foreach (var q in Wood.W.Pieces) if (!q.Held && Flat(q.Mid - fireAt).magnitude < far + 1.5f) return false;
            return true;
        }
        static bool FindThrowSpot(Vector3 near, Vector3 from, float far, out Vector3 fireAt)
        {
            for (float r = 4f; r <= 60f; r += 2f)
            {
                for (int k = 0; k < 24; k++)
                {
                    fireAt = Ground(near + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.right * r);
                    if (ThrowSpot(fireAt, from, far)) return true;
                }
            }
            fireAt = near;
            return false;
        }

        static IEnumerator RunTorch()
        {
            Say(!LoopTorch.On, "fire.torch is off as the game stands");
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
            var home = O.Valley.Player.transform.position;
            var spot = Ground(home + new Vector3(25f, 0f, -12f));
            O.Move.Place(spot, 90f);
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            yield return Kept(4);
            yield return LookAt(spot + Vector3.right * 12f + Vector3.up * 1.2f);
            // the flames' own shapes are drawn from Unity's dice
            Random.InitState(1);
            var W = Wood.W;
            var ls = Object.FindAnyObjectByType<LoopRig>().settings;
            var found = WoodFire.Kinds.First(k => k.kind == "stick");
            float len = found.len;
            bool fatWas = WoodFire.FatSticksOn;
            WoodFire.FatSticksOn = false;
            Log($"a found stick is {found.cm} cm and {len} m, a split one {ls.stickCm} cm and {ls.stickLenM} m; wind {Wood.WindMs:0.0} m/s; weather {O.Snow.Weather.Kind}");

            // off: today's held stick, for the numbers to compare with
            var p = TorchStick(found.cm, len);
            float full = p.Kg;
            yield return IntoHand(p);
            yield return Kept(4);
            float kwOff = p.S.Sum(s => s.Kw);
            Say(TorchHook.Step == null && TorchHook.Foot == null && TorchHook.Look == null && !LoopTorch.I, "off: the three hooks are empty and nothing of it is in the scene");
            Log($"off, after 4 s: {Parts(p)}");
            yield return TorchStill("off");
            torchT0 = Time.timeAsDouble;
            yield return Until(() => !p.S.Any(s => s.S == SegState.Burning), 400);
            Log($"off: today's held stick flames for {Time.timeAsDouble - torchT0 + 4:0} s: {Parts(p)}");
            if (Wood.Live == p) Wood.SetDown();
            // and the same stick dropped in the snow after 20 s in the hand
            yield return StepOn();
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            yield return Kept(20);
            Wood.SetDown();
            yield return Until(() => !p.Held, 10);
            torchT0 = Time.timeAsDouble;
            yield return LastFlame(p, 300);
            Log($"off: today's stick dropped on top of the snow ({LooseCm(p):0} cm of it loose): its last flame in 300 s was at {lastFlame:0} s: {Parts(p)}");
            yield return Under(p, 60);
            Log($"off: then pushed under the snow: hot {p.AnyHot} after {Time.timeAsDouble - torchT0:0} s: {Parts(p)}");
            yield return StepOn();

            // on: a whole stick, from the pick-up to the hand
            LoopTorch.On = true;
            yield return Kept(1);
            var T = LoopTorch.I;
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            torchT0 = Time.timeAsDouble;
            for (int i = 0; i < 4; i++)
            {
                yield return Kept(1);
                Log($"   {Time.timeAsDouble - torchT0:0.0} s: drawn {DrawnM(p):0.00} m; {Parts(p)}");
                if (i == 0) yield return TorchStill("fade");
            }
            Say(p.S.Count(s => s.S == SegState.Burning) == 1, "after the fade only the far end burns");
            float kwOn = p.S.Sum(s => s.Kw);
            Log($"a whole stick {full * 1000f:0} g; flame {kwOn:0.00} kW against {kwOff:0.00} kW with the switch off; the wind that blows it out: {TorchRule.OutAtMs(W, p):0.0} m/s; the wind now {Wood.WindMs:0.0} m/s");
            yield return LookAt(O.Valley.Player.transform.position + Vector3.right * 12f + Vector3.up * 1.2f);
            yield return LampMean();
            float reachNew = lampReach;
            Say(reachNew > 0f, $"its light, {lampWords}");
            yield return TorchStill("new");
            yield return Until(() => TorchRule.Left(p) < 0.55f || !TorchLit(p), 200);
            Say(TorchLit(p), $"half way at {Time.timeAsDouble - torchT0:0} s: drawn {DrawnM(p):0.00} m; {Parts(p)}");
            yield return TorchStill("half");
            HeatedSign("half way", true);
            yield return SnowPool("half way");
            var redHalf = poolRed;
            yield return Until(() => T.Warnings > 0 || !TorchLit(p), 200);
            double warnAt = Time.timeAsDouble - torchT0;
            float health = Cold.Health;
            Say(T.Warnings == 1 && T.Hurts == 0, $"the warning comes first, at {warnAt:0} s: drawn {DrawnM(p):0.00} m");
            yield return Until(() => T.Hurts > 0 || !TorchLit(p), 100);
            double handAt = Time.timeAsDouble - torchT0;
            Say(handAt > 200 && handAt < 280, $"the front is at the hand at {handAt:0} s");
            Log($"at the hand: {Parts(p)}, the light and warmth down from {kwOn:0.00} kW");
            Say(p.S.Sum(s => s.Kw) < 0.3f * kwOn, "the flame has sunk to under a third");
            yield return LampMean();
            Say(lampReach > 0f && lampReach < 0.6f * reachNew, $"its light at the hand, {lampWords}, against {reachNew:0.0} m");
            yield return TorchStill("at_the_hand");
            HeatedSign("at the hand", false);
            yield return SnowPool("at the hand");
            // the picture decides: the same rings on the snow, as the player sees them
            var rings = Enumerable.Range(0, poolAt.Length).Where(r => redHalf[r] >= 0f && poolRed[r] >= 0f).ToArray();
            Say(rings.Length >= 4, $"{rings.Length} rings of snow seen in both pictures");
            if (rings.Length > 0)
            {
                float most = rings.Max(r => redHalf[r]);
                float least = Mathf.Min(rings.Min(r => redHalf[r]), rings.Min(r => poolRed[r]));
                float over = (most + least) * 0.5f;
                float wide0 = PoolWide(redHalf, over);
                float wide1 = PoolWide(poolRed, over);
                float mean0 = rings.Average(r => redHalf[r]);
                float mean1 = rings.Average(r => poolRed[r]);
                Say(wide1 <= 0.75f * wide0 && mean1 <= 0.8f * mean0, $"IN THE PICTURE the pool on the snow is smaller at the hand: {wide1:0.0} m wide against {wide0:0.0} m (red over {over:0}), the snow {mean1:0} against {mean0:0}");
            }
            Say(T.Cracks >= 8, $"crackles over the last {LoopTorch.S.lowM * 100f:0} cm: {T.Cracks}");
            keepWell = false;
            Cold.Health = 80f;
            int hurts = T.Hurts;
            yield return Wait(5);
            Say(Wood.Live == p && T.Hurts - hurts >= 4 && Cold.Health < 76f, $"five seconds more: {T.Hurts - hurts} hurts, health 80 to {Cold.Health:0}; the stick is still in the hand");
            keepWell = true;
            yield return Until(() => !TorchLit(p), 100);
            Say(Wood.Live == p && T.Spent == 1 && p.Kg > 0f && !p.AnyHot, $"held on to the end: spent at {Time.timeAsDouble - torchT0:0} s after {T.Hurts} hurts, still in the hand: {Parts(p)}");
            hurts = T.Hurts;
            yield return Kept(3);
            Say(T.Hurts == hurts, "a spent stub hurts no more");
            float fist = Vector3.Distance(Wood.Hold.Mover.GripPoint, T.Torches[p].HandAtA ? p.A : p.B);
            Say(DrawnM(p) > fist + 0.03f, $"the stub goes through the fist: {DrawnM(p) * 100f:0} cm drawn, the fist {fist * 100f:0} cm from its end");
            yield return TorchStill("spent");
            yield return TorchStill("spent_by_day", true);
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            Wood.SetDown();
            yield return Kept(3);
            Say(W.Pieces.Contains(p) && !p.Held, $"let go, the stub lies there: {Parts(p)}");
            yield return TorchStill("stub_down");

            // dropped in the snow
            yield return StepOn();
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            yield return Kept(20);
            string was = Parts(p);
            float kg = p.Kg;
            Wood.SetDown();
            yield return Kept(0.5);
            Say(Mathf.Abs(p.Kg - kg) < 0.05f * full, $"dropped with the weight it had: {was} -> {Parts(p)}");
            torchT0 = Time.timeAsDouble;
            yield return TorchStill("dropped");
            yield return LastFlame(p, 300);
            Log($"dropped on top of the snow ({LooseCm(p):0} cm of it loose): its last flame in 300 s was at {lastFlame:0} s: {Parts(p)}");

            // half burnt (sped up), dropped, and back as after a load: a new piece with the same parts
            yield return StepOn();
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            yield return Kept(4);
            float burnGs = LoopTorch.S.burnGs;
            LoopTorch.S.burnGs = burnGs * 10f;
            yield return Until(() => TorchRule.Left(p) < 0.4f, 60);
            LoopTorch.S.burnGs = burnGs;
            yield return Kept(4);
            Wood.SetDown();
            yield return Until(() => !p.Held, 10);
            yield return Kept(1);
            float drawnWas = DrawnM(p);
            var back = new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Side = p.Side };
            W.Pieces.Remove(p);
            T.Torches.Remove(p);
            W.Pieces.Add(back);
            yield return Kept(1);
            Say(drawnWas < 0.45f * len && Mathf.Abs(DrawnM(back) - drawnWas) < 0.02f, $"a dropped half torch comes back as long as it was: {drawnWas:0.00} m, then {DrawnM(back):0.00} m of {len} m");
            Pits(back);
            yield return TorchStill("back");

            // dropped and buried by the snow
            yield return StepOn();
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            yield return Kept(20);
            Wood.SetDown();
            yield return Until(() => !p.Held, 10);
            bool lit = p.S.Any(s => s.S == SegState.Burning);
            torchT0 = Time.timeAsDouble;
            yield return Under(p, 60);
            Say(lit && !p.AnyHot, $"under the snow it dies in {Time.timeAsDouble - torchT0:0} s: {Parts(p)}");

            Log($"the switches in this run: fire.torch_two_logs {(LoopTorch.TwoLogs ? "on" : "off")}, fire.log_turn {(WoodBodies.LogTurnOn ? "on" : "off")}");
            // Thrown into a fire, five times: from five sides and distances, onto a pile turned another way each time, with less and less of
            // the stick left. All must lie on it. The first is as long in the hand as the one throw of the runs before
            var sides = new[] { 180f, 60f, 300f, 0f, 120f };
            var fars = new[] { 1.6f, 2.4f, 3f, 3.6f, 2f };
            var turns = new[] { 0f, 25f, 50f, 70f, 110f };
            var lefts = new[] { 0.8f, 0.9f, 0.65f, 0.53f, 0.75f };
            var fire = new List<WoodPiece>();
            var fireAt = Vector3.zero;
            int stayed = 0;
            for (int go = 0; go < sides.Length; go++)
            {
                foreach (var l in fire) W.Pieces.Remove(l);
                if (go > 0) W.Pieces.Remove(p);
                fire.Clear();
                yield return StepOn();
                var from = Quaternion.Euler(0f, sides[go], 0f) * Vector3.right;
                if (!FindThrowSpot(O.Valley.Player.transform.position, from, fars[go], out fireAt))
                {
                    Say(false, $"throw {go + 1}: no level open ground within 60 m for a fire with him {fars[go]:0.0} m off: not thrown");
                    continue;
                }
                O.Move.Place(Ground(fireAt + from * fars[go]), sides[go] - 90f);
                yield return Kept(2);
                yield return LookAt(fireAt + Vector3.up * 0.1f);
                fireAt = Ground(fireAt);
                float over = Ground(O.Valley.Player.transform.position).y - fireAt.y;
                Say(Mathf.Abs(over) <= LevelM && Mathf.Abs(Flat(O.Valley.Player.transform.position - fireAt).magnitude - fars[go]) < 0.5f, $"throw {go + 1}: he stands {Flat(O.Valley.Player.transform.position - fireAt).magnitude:0.0} m from the fire, his ground {over * 100f:0} cm over the fire's");
                for (int k = 0; k < 6; k++)
                {
                    var turn = Quaternion.Euler(0f, turns[go], 0f);
                    var along = turn * (k / 3 == 0 ? Vector3.right : Vector3.forward);
                    var side = turn * (k / 3 == 0 ? Vector3.forward : Vector3.right);
                    var mid = fireAt + Vector3.up * (0.05f + 0.06f * (k / 3)) + side * (0.09f * (k % 3 - 1));
                    var l = W.MakeOf("log", 7f, 0.7f, 0f, mid - along * 0.35f, mid + along * 0.35f);
                    Alight(l);
                    W.Pieces.Add(l);
                    fire.Add(l);
                }
                p = TorchStick(found.cm, len);
                yield return IntoHand(p);
                if (go == 0) yield return Kept(60);
                else
                {
                    LoopTorch.S.burnGs = burnGs * 10f;
                    yield return Until(() => TorchRule.Left(p) <= lefts[go] || !TorchLit(p), 60);
                    LoopTorch.S.burnGs = burnGs;
                    Say(TorchLit(p) && TorchRule.Left(p) <= lefts[go], $"throw {go + 1}: burnt down for it, {TorchRule.Left(p) * 100f:0} in 100 left ({lefts[go] * 100f:0} wanted)");
                    yield return Kept(8);
                }
                yield return ThrowOn(go + 1, p, fire, full);
                if (lay) stayed++;
                yield return TorchStill("thrown_" + (go + 1));
            }
            Say(stayed == sides.Length, $"{stayed} of {sides.Length} thrown sticks lie ON the pile 8 s after they came down");
            if (W.Pieces.Contains(p) && !p.Held && Wood.HotGap(p) > 0.05f)
            {
                Log("the last throw did not stay on the pile: laid on the fire by hand for the next check");
                yield return IntoHand(p, false);
                Wood.FeedAll(W.Groups.Where(g => !g.Held).OrderBy(g => (g.At - fireAt).sqrMagnitude).First());
            }
            torchT0 = Time.timeAsDouble;
            float before = p.Kg;
            yield return Kept(10);
            Say(!W.Pieces.Contains(p) || p.Kg < before - 0.02f * full && p.S.Any(s => s.QOther > 0.05f), $"it is fuel again: {before * 1000f:0} g -> {Parts(p)} in 10 s");

            // A fire he stands at still says that it goes down. First as run 3 did it: embers with their wood still on them, to see if they flare up again
            toldEmbers = "";
            Wood.Say("-");
            yield return ToEmbers(fireAt, false);
            // then wood burnt down to its embers, which cannot flame again
            if (toldEmbers == "")
            {
                Wood.Say("-");
                yield return ToEmbers(fireAt, true);
            }
            Say(toldEmbers != "", $"the fire before him goes down and he is told: \"{toldEmbers}\"");

            // blown out, by the small fire's own rule
            yield return StepOn();
            p = TorchStick(found.cm, len);
            yield return IntoHand(p);
            yield return Kept(5);
            float outMs = TorchRule.OutAtMs(W, p);
            W.Step(0.1f, Vector2.right, outMs - 0.3f);
            Say(TorchLit(p), $"a wind of {outMs - 0.3f:0.0} m/s leaves it alight");
            W.Step(0.1f, Vector2.right, outMs + 0.3f);
            Say(!TorchLit(p) && !p.S.Any(s => s.S == SegState.Burning), $"a wind of {outMs + 0.3f:0.0} m/s blows it to embers: {Parts(p)}");
            yield return Kept(5);
            Log($"5 s later in {Wood.WindMs:0.0} m/s: {Parts(p)}, alight {TorchLit(p)}");
            Wood.SetDown();

            // a stick split from a log, thin
            yield return StepOn();
            yield return Pace("split stick, fire.fat_sticks off", ls.stickCm, ls.stickLenM, handAt, full);

            // the same two sticks with fire.fat_sticks on
            WoodFire.FatSticksOn = true;
            yield return StepOn();
            yield return Pace("split stick, fire.fat_sticks on", ls.stickCm, ls.stickLenM, handAt, full);
            yield return StepOn();
            p = TorchStick(found.cm, len);
            float fat = p.Kg;
            int hurtsWas = T.Hurts;
            yield return IntoHand(p);
            torchT0 = Time.timeAsDouble;
            Wood.Say("-");
            string told = "";
            yield return Until(() =>
            {
                if (Wood.LastSay.StartsWith("the fire")) told = Wood.LastSay;
                return false;
            }, 20);
            Log($"a found stick, fire.fat_sticks on: {fat * 1000f:0} g, x{fat / full:0.00}; blown out at {TorchRule.OutAtMs(W, p):0.0} m/s, the wind now {Wood.WindMs:0.0}; {Parts(p)}");
            yield return TorchStill("fat");
            HeatedSign("a fat torch", true);
            yield return Until(() =>
            {
                if (Wood.LastSay.StartsWith("the fire")) told = Wood.LastSay;
                return T.Hurts > hurtsWas || !TorchLit(p);
            }, 900);
            Say(told == "", $"with the torch in his hand no far fire speaks up: \"{told}\"");
            double fatAt = Time.timeAsDouble - torchT0;
            Say(T.Hurts > hurtsWas && fatAt > 520 && fatAt < 700, $"the fat stick's front is at the hand at {fatAt:0} s ({fatAt / 60:0.0} min)");
            WoodFire.FatSticksOn = fatWas;

            // off again with one in the hand
            LoopTorch.On = false;
            yield return Kept(2);
            Say(TorchHook.Step == null && TorchHook.Foot == null && TorchHook.Look == null && !LoopTorch.I, "off again: the hooks are empty, nothing of it is left");
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // one throw at the burning logs, and how the stick lies each second for 8 s after it came down
        static bool lay;
        static IEnumerator ThrowOn(int go, WoodPiece p, List<WoodPiece> fire, float full)
        {
            lay = false;
            var W = Wood.W;
            var T = LoopTorch.I;
            string was = Parts(p);
            // aimed at the logs themselves: a point over them has the crosshair on the snow behind the fire, and the throw goes there
            var core = Vector3.zero;
            foreach (var l in fire) core += l.Mid / fire.Count;
            for (int k = 0; k < 4; k++)
            {
                yield return LookAt(core);
                if (Flat(Wood.AimPoint - core).magnitude <= OnPileM) break;
            }
            float cross = Flat(Wood.AimPoint - core).magnitude;
            Say(cross <= OnPileM && Mathf.Abs(Wood.AimPoint.y - core.y) <= LevelM, $"throw {go}: the crosshair is on the pile, {cross:0.00} m from its middle, {(Wood.AimPoint.y - core.y) * 100f:0} cm over it");
            float far = Flat(O.Valley.Player.transform.position - core).magnitude;
            int laid = T.Laids;
            Say(Wood.ThrowTop(), $"throw {go}, from {far:0.0} m, {TorchRule.Left(p) * 100f:0} in 100 of the stick left, wind {Wood.WindMs:0.0} m/s: planned to land {Flat(Wood.Hold.TossLand - core).magnitude:0.00} m from it");
            // it burns on in the air and in the fire's heat: only wood that did not burn away as heat is lost
            float left0 = p.Kg;
            float burnt = 0f;
            float jump = 0f;
            double thrownAt = Time.timeAsDouble;
            while (p.Held && Time.timeAsDouble - thrownAt < 10)
            {
                float was1 = p.Kg;
                Keep();
                yield return null;
                burnt += p.S.Sum(s => s.Kw) * Time.deltaTime / W.Set.kjPerKg * W.Set.burnSpeed / Mathf.Max(0.1f, W.Set.fuelLastsMul);
                jump = Mathf.Max(jump, was1 - p.Kg);
            }
            float lost = left0 - p.Kg;
            // the wind eats wood on top of the heat it gives (the fire's own rule): the most it can be here
            float eaten = burnt * (1f + Mathf.Max(0f, W.Set.windEatPerMs) * Mathf.Min(Wood.WindMs, 12f));
            Say(lost > 0.8f * burnt - 0.01f * full && lost < 1.2f * eaten + 0.01f * full && jump < 0.02f * full, $"down after {Time.timeAsDouble - thrownAt:0.0} s: {lost * 1000f:0.0} g gone, the fire's own rule burns {burnt * 1000f:0.0} to {eaten * 1000f:0.0} g in that time, {jump * 1000f:0.0} g at most in one frame: {was} -> {Parts(p)}");
            Log($"   laid {T.Laids - laid} times: {(T.Laids > laid ? T.LastLie : "this one was not laid on the pile")}");
            Vector3 lies = default;
            float up = 0f;
            float gap = 0f;
            for (int sec = 0; sec <= 8; sec++)
            {
                if (!W.Pieces.Contains(p)) break;
                // the middle of the wood it has left: the burnt end may hang where it likes
                var mine = p.S.Where(s => s.S != SegState.Ash).Select(s => s.At).ToArray();
                if (mine.Length == 0) break;
                var mid = mine.Aggregate(Vector3.zero, (a, b) => a + b) / mine.Length;
                if (sec == 0) lies = mid;
                float logs = fire.Where(l => W.Pieces.Contains(l)).Select(l => l.Mid.y).DefaultIfEmpty(-999f).Average();
                float top = fire.Where(l => W.Pieces.Contains(l)).Select(l => l.Mid.y).DefaultIfEmpty(-999f).Max();
                up = mid.y - logs;
                gap = Wood.HotGap(p);
                Log($"   {sec} s: its wood {up * 100f:0} cm over the logs' middle ({(mid.y - top) * 100f:0} over the highest's), {gap:0.00} m from hot wood, moved {(mid - lies).magnitude * 100f:0} cm, ends {(p.B.y - p.A.y) * 100f:0} cm apart in height; {Parts(p)}");
                if (sec < 8) yield return Kept(1);
            }
            lay = W.Pieces.Contains(p) && T.Laids > laid && up > 0f && gap <= 0.05f;
            Say(lay, $"throw {go}: the stick lies ON the pile after 8 s: its wood {up * 100f:0} cm over the logs' middle, {gap:0.00} m from hot wood; the heat it takes from the fire {p.S.Max(s => s.QOther):0.00} kW");
        }

        // the word is looked for on each of 3 s of frames, never fewer than 30, also after it came: is it said once, and is it still true
        static string toldEmbers = "";
        const int EmberFrames = 30;
        static IEnumerator ToEmbers(Vector3 fireAt, bool burntDown)
        {
            var near = Wood.W.Pieces.Where(q => !q.Held && Flat(q.Mid - fireAt).magnitude < 2.5f).ToList();
            foreach (var l in near)
                for (int i = 0; i < l.S.Length; i++)
                {
                    if (l.S[i].S != SegState.Burning) continue;
                    l.S[i].S = SegState.Ember;
                    if (burntDown) l.S[i].Kg = Mathf.Min(l.S[i].Kg, 0.9f * Wood.W.Set.emberShare * l.S[i].Kg0);
                }
            int flames = 0;
            int frames = 0;
            var quiet = new HashSet<string>();
            double to = Time.timeAsDouble + 3;
            int toldAt = -1;
            int flamesAfter = 0;
            string words = "";
            while (Time.timeAsDouble < to || frames < EmberFrames)
            {
                Keep();
                yield return null;
                frames++;
                bool flame = near.Any(l => l.S.Any(s => s.S == SegState.Burning));
                if (flame) flames++;
                if (flame && toldAt >= 0) flamesAfter++;
                if (Wood.LastSay != "-" && Wood.LastSay != words)
                {
                    words = Wood.LastSay;
                    Log($"   frame {frames}: he is told \"{words}\"");
                }
                if (toldAt < 0 && words.Contains("down to embers"))
                {
                    toldAt = frames;
                    toldEmbers = words;
                }
                if (LoopTorch.Quiet != "") quiet.Add(LoopTorch.Quiet);
            }
            Log($"   to embers ({(burntDown ? "burnt down" : "wood still on them")}): a flame again in {flames} of {frames} frames; {(toldAt < 0 ? "the word never came" : $"the word came at frame {toldAt}, a flame in {flamesAfter} frames after it")}; the word held back because: {(quiet.Count > 0 ? string.Join(", ", quiet) : "never")}; the last words \"{Wood.LastSay}\"; wind {Wood.WindMs:0.0} m/s, {near.Count} pieces, the most heat one part takes from the others {near.SelectMany(l => l.S).Select(s => s.QOther).DefaultIfEmpty(0f).Max():0.00} kW");
        }

        // how long a stick would last, from 20 s of its burning
        static IEnumerator Pace(string name, float cm, float len, double handAt, float foundKg)
        {
            var p = TorchStick(cm, len);
            float kg = p.Kg;
            yield return IntoHand(p);
            float k0 = p.Kg;
            double from = Time.timeAsDouble;
            yield return Kept(20);
            float rate = (k0 - p.Kg) / (float)(Time.timeAsDouble - from);
            Say(TorchLit(p), $"{name}: {kg * 1000f:0} g, burns {rate * 1000f:0.000} g/s: about {kg / rate / 60f:0.0} min to nothing, {handAt * kg / foundKg / 60f:0.0} min to the hand; blown out at {TorchRule.OutAtMs(Wood.W, p):0.0} m/s; {p.S.Sum(s => s.Kw):0.00} kW");
        }

        static float LooseCm(WoodPiece p) => O.Valley.Ground is GE.Survival.Core.IFirmGround g ? g.LooseDepth(p.Mid.x, p.Mid.z) * 100f : -1f;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static double torchT0;
        static double lastFlame;

        // when the last flame was seen on it: a stick in embers can flame up again
        static IEnumerator LastFlame(WoodPiece p, double s)
        {
            double from = Time.timeAsDouble;
            lastFlame = 0;
            while (Time.timeAsDouble - from < s)
            {
                if (p.S.Any(g => g.S == SegState.Burning)) lastFlame = Time.timeAsDouble - from;
                yield return Kept(0.5);
            }
        }

        // held 10 cm under the snow's top until it is cold
        static IEnumerator Under(WoodPiece p, double s)
        {
            torchT0 = Time.timeAsDouble;
            while (p.AnyHot && Time.timeAsDouble - torchT0 < s)
            {
                float a = Wood.W.Snow.SurfaceAt(new Vector2(p.A.x, p.A.z)) - 0.1f;
                float b = Wood.W.Snow.SurfaceAt(new Vector2(p.B.x, p.B.z)) - 0.1f;
                p.A = new Vector3(p.A.x, a, p.A.z);
                p.B = new Vector3(p.B.x, b, p.B.z);
                yield return null;
            }
        }

        static IEnumerator StepOn()
        {
            if (Wood.Hands.Count > 0) Wood.DropAll();
            var at = O.Valley.Player.transform.position + Vector3.forward * -6f;
            O.Move.Place(Ground(at), 90f);
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            yield return Kept(2);
            yield return LookAt(at + Vector3.right * 12f + Vector3.up * 1.2f);
        }
    }
}
