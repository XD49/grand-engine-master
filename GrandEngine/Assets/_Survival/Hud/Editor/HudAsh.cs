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
    // ASH-1: the play world, seed 1. A fire he watches burn out, one that burns out while he is away, two 0.8 m apart, a save and
    // a load, and the switch off. The fires are real wood in the game's own fire; only the clock of the burning is made fast.
    // Pictures go to the folder in GE_ASH_OUT, outside git.
    public static partial class HudGate
    {
        public static void Ash()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("ash.txt", RunAsh());
        }

        static List<WoodPiece> LayFire(Vector3 at)
        {
            var laid = new List<WoodPiece>();
            for (int k = 0; k < 9; k++)
            {
                int row = k / 3;
                var along = row % 2 == 0 ? Vector3.right : Vector3.forward;
                var side = row % 2 == 0 ? Vector3.forward : Vector3.right;
                var mid = Ground(at) + Vector3.up * (0.05f + 0.05f * row) + side * (0.07f * (k % 3 - 1));
                var p = Wood.W.MakeOf("stick", 2f, 0.7f, 0f, mid - along * 0.35f, mid + along * 0.35f);
                for (int i = 0; i < p.S.Length; i++)
                {
                    p.S[i].S = SegState.Burning;
                    p.S[i].Heat = 1f;
                    p.S[i].Charred = true;
                }
                if (!Wood.W.Pieces.Contains(p)) Wood.W.Pieces.Add(p);
                laid.Add(p);
            }
            return laid;
        }
        static string Left(List<WoodPiece> l)
        {
            var on = l.Where(p => Wood.W.Pieces.Contains(p)).ToList();
            int cold = on.Sum(p => p.S.Count(s => s.S == SegState.Cold));
            return $"{on.Count} of {l.Count} pieces still lie, {cold} parts charred and cold, {on.Sum(p => p.Kg):0.000} kg";
        }
        static bool OutNow(List<WoodPiece> l) => !l.Any(p => Wood.W.Pieces.Contains(p) && p.AnyHot);
        static int PilesBy(Vector3 at, float m) => AshPiles.I ? AshPiles.I.Book.Piles.Count(p => (p.At - new Vector2(at.x, at.z)).magnitude < m) : 0;
        static string PileSay(Vector3 at, float m) => string.Join(", ", AshPiles.I.Book.Piles.Where(p => (p.At - new Vector2(at.x, at.z)).magnitude < m).Select(p => $"{p.Kg:0.00} kg, r {AshBook.RadiusM(p.Kg, AshPiles.S):0.00} m, drawn {(bool)p.Go}"));
        static IEnumerator AshStill(string name, Vector3 at)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_ASH_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            yield return LookAt(at);
            yield return Kept(1.5);
            yield return Shot();
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            AshClose(Path.Combine(to, name + "_close.png"), Ground(at));
        }

        static void AshClose(string file, Vector3 at)
        {
            var cam = new GameObject("ash still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            cam.transform.position = at + new Vector3(-1.5f, 1.5f, 0f);
            cam.transform.LookAt(at);
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(file, t.EncodeToPNG());
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(rt);
            Object.Destroy(t);
        }

        static IEnumerator RunAsh()
        {
            Say(!AshPiles.On, "fire.ash_pile is off as the game stands");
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
            O.Clock.Set(DayClock.StartT(O.DaySettings.clock) + 200f);
            var W = Wood.W;
            float speed = W.Set.burnSpeed;
            var home = O.Valley.Player.transform.position;
            Vector3 Spot(float east, float north) => Ground(home + new Vector3(east, 0f, north));
            void Stand(Vector3 at, Vector3 face) => O.Move.Place(Ground(at), Quaternion.LookRotation(new Vector3(face.x - at.x, 0f, face.z - at.z)).eulerAngles.y);
            Log($"burn speed {speed}; {W.Pieces.Count} pieces in the world; he stands at {home}");

            // 1: off. The same fire burns out and leaves nothing, nobody listens and nothing of it is in the scene
            var a = Spot(25f, 0f);
            Stand(a - Vector3.right * 3f, a);
            yield return Kept(2);
            var fire = LayFire(a);
            W.Set.burnSpeed = speed * 12f;
            yield return Until(() => OutNow(fire), 200);
            yield return Kept(3);
            Say(OutNow(fire), $"off: the fire is out: {Left(fire)}");
            Say(!AshPiles.I && AshOut.Hook == null && !GameObject.Find("Ash piles"), "off: no pile, no listener, nothing of it in the scene");
            yield return AshStill("off", a);

            // 2: on, he watches it die
            AshPiles.On = true;
            yield return Kept(1);
            Say(AshPiles.I && AshOut.Hook != null, "on: it listens");
            var b = Spot(25f, -12f);
            Stand(b - Vector3.right * 3f, b);
            W.Set.burnSpeed = speed;
            yield return Kept(2);
            fire = LayFire(b);
            W.Set.burnSpeed = speed * 12f;
            yield return Until(() => OutNow(fire), 200);
            yield return Kept(3);
            Say(OutNow(fire) && PilesBy(b, 2.5f) == 1, $"a fire he watches die: {PilesBy(b, 2.5f)} pile ({PileSay(b, 2.5f)}); {Left(fire)}");
            yield return AshStill("watched", b);

            // 3: two fires 0.8 m apart
            var c = Spot(25f, -24f);
            Stand(c - Vector3.right * 3f, c);
            yield return Kept(2);
            fire = LayFire(c);
            fire.AddRange(LayFire(c + Vector3.forward * 0.8f));
            yield return Until(() => OutNow(fire), 200);
            yield return Kept(3);
            Say(OutNow(fire) && PilesBy(c, 3f) == 1, $"two fires 0.8 m apart: {PilesBy(c, 3f)} pile ({PileSay(c, 3f)}); {Left(fire)}");
            yield return AshStill("two_fires", c + Vector3.forward * 0.4f);

            // 4: it dies while he is 200 m away (its page is still in the window there), then one whose page has left with him
            var d = Spot(25f, -36f);
            var e = Spot(25f, -48f);
            foreach (var (at, metres, page) in new[] { (d, 200f, false), (e, 500f, true) })
            {
                W.Set.burnSpeed = speed;
                Stand(at - Vector3.right * 3f, at);
                yield return Kept(2);
                fire = LayFire(at);
                yield return Kept(3);
                int backs = Wood.AwayPagesBack;
                int back0 = AshPiles.I.PilesBack;
                bool hot = !OutNow(fire);
                for (float m = 100f; m <= metres; m += 100f)
                {
                    Stand(at - Vector3.right * m, at);
                    yield return Kept(4);
                }
                bool gone = !fire.Any(p => W.Pieces.Contains(p));
                Log($"he is {(O.Valley.Player.transform.position - at).magnitude:0} m away: its wood left with its page {gone}; piles still in the window {AshPiles.I.Book.Piles.Count}");
                Say(hot && gone == page && PilesBy(at, 2.5f) == 0, $"it burnt when he left ({hot}) and has no pile yet");
                W.Set.burnSpeed = speed * 12f;
                yield return Kept(100);
                for (float m = metres - 100f; m > 0f; m -= 100f)
                {
                    Stand(at - Vector3.right * m, at);
                    yield return Kept(4);
                }
                Stand(at - Vector3.right * 3f, at);
                yield return Kept(4);
                Say(!W.Pieces.Any(p => p.AnyHot && new Vector2(p.Mid.x - at.x, p.Mid.z - at.z).magnitude < 2.5f) && PilesBy(at, 2.5f) == 1 && Wood.AwayPagesBack > backs == page, $"a fire that died while he was {metres:0} m away: {PilesBy(at, 2.5f)} pile ({PileSay(at, 2.5f)}); its page came back {Wood.AwayPagesBack > backs}, away {Wood.LastAwayS:0} s; {Left(fire)}");
                Say(PilesBy(b, 2.5f) == 1 && PilesBy(c, 3f) == 1 && (!page || AshPiles.I.PilesBack > back0), $"the piles that were there are still there ({AshPiles.I.PilesBack - back0} came back with their pages)");
                yield return AshStill(page ? "away_500" : "away_200", at);
            }

            // 5: save and load. The save file is the one a play by hand uses: it is kept aside and put back
            W.Set.burnSpeed = speed;
            string path = OneSave.Path;
            string aside = path + ".gate_kept";
            bool had = File.Exists(path);
            if (had) File.Copy(path, aside, true);
            string Now() => string.Join(" | ", AshPiles.I.Book.Piles.OrderBy(p => p.At.x).ThenBy(p => p.At.y).Select(p => $"{p.At.x:0.00},{p.At.y:0.00},{p.Kg:0.000}"));
            string was = Now();
            Say(O.SaveDebug(path).StartsWith("saved") && Now() == was, "a save leaves the piles as they are");
            AshPiles.I.Book.Add(new Vector2(d.x, d.z + 6f), 1f, 1f);
            string more = Now();
            string said = O.LoadDebug(path);
            yield return Kept(4);
            Say(said.StartsWith("loaded") && more != was && Now() == was, $"after a load the piles are those of the save ({said}): {Now()}");
            Say(PilesBy(d, 2.5f) == 1 && AshPiles.I.Book.Piles.Where(p => (p.At - new Vector2(d.x, d.z)).magnitude < 2.5f).All(p => p.Go), "and drawn");
            if (had)
            {
                File.Copy(aside, path, true);
                File.Delete(aside);
            }
            else File.Delete(path);

            // 6: only a mark: nothing to bump into, and off again takes all of it away
            Say(AshPiles.I.GetComponentsInChildren<Collider>(true).Length == 0 && AshPiles.I.GetComponentsInChildren<Rigidbody>(true).Length == 0, "no collider and no body on any pile");
            AshPiles.On = false;
            yield return Kept(1);
            Say(!AshPiles.I && AshOut.Hook == null && !GameObject.Find("Ash piles"), "off again: nothing of it is left");
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
