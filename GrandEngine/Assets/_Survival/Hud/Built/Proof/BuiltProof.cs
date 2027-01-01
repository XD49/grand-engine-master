using System;
using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Built.Proof
{
    // BUILD-READY-1: is the built game right? It does nothing without its own argument.
    //   GrandEngine.exe -builtProof <folder> -mySwitches <a copy of the switches: this run writes in it>
    // Stills: his start, an enemy close up by day and by night, the fire by night, the pack window, the hammer, the hammer's menu.
    // Then a switch is changed in the file and Alt+R pressed (is it taken without closing the game?), and last Escape is held until the game closes.
    // FORCED: his health and warmth are kept up, the clock is set, he is put on open ground and beside the fire, an enemy is put before him with time standing,
    // a hammer is put on his bar. The keys (pack, menu, Alt+R, Escape) go through the input system.
    public sealed class BuiltProof : MonoBehaviour
    {
        static string to;
        TerrainOne T;
        OneRig O;
        CrashWatchRig R;
        ColdBody body;
        Keyboard kb;
        Key[] down = new Key[0];

        static string Arg(string a)
        {
            var all = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(all, a);
            return i >= 0 && i + 1 < all.Length ? all[i + 1] : null;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            to = Arg("-builtProof");
            if (to == null || GameObject.Find("Built proof")) return;
            Directory.CreateDirectory(to);
            Application.runInBackground = true;
            var g = new GameObject("Built proof");
            DontDestroyOnLoad(g);
            g.AddComponent<BuiltProof>();
        }
        void Say(string s)
        {
            Debug.Log("PROOF " + s);
            File.AppendAllText(Path.Combine(to, "proof.txt"), s + "\n");
        }

        void Update()
        {
            if (body)
            {
                body.Health = Mathf.Max(body.Health, 90f);
                body.Warmth = Mathf.Max(body.Warmth, 80f);
            }
            if (kb == null) return;
            kb.MakeCurrent();
            InputSystem.QueueStateEvent(kb, new KeyboardState(down));
        }
        static IEnumerator Real(float s)
        {
            float end = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < end) yield return null;
        }
        IEnumerator Tap(params Key[] k)
        {
            down = k;
            yield return Real(0.12f);
            down = new Key[0];
            yield return Real(0.2f);
        }
        IEnumerator Still(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(to, name + ".png"));
            yield return Real(0.8f);
            Say($"still {name}: clock {O.Clock.Face}, {Screen.width} x {Screen.height}, {Screen.fullScreenMode}");
        }
        IEnumerator Up(string what)
        {
            float t0 = Time.realtimeSinceStartup;
            bool up = false;
            while (!up && Time.realtimeSinceStartup - t0 < 300f)
            {
                yield return null;
                T = FindAnyObjectByType<TerrainOne>();
                O = FindAnyObjectByType<OneRig>();
                R = CrashWatchRig.I;
                up = T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid && R.HullNightLaid && !CrashWatchRestart.BlackUp;
            }
            body = FindAnyObjectByType<ColdBody>();
            Say($"{what}: up {up} after {Time.realtimeSinceStartup - t0:0} s, seed {(T ? T.Seed : -1)}, ice blue {SwarmGlow.IceBlue}, clock {(O && O.Clock != null ? O.Clock.Face : "-")}");
        }
        void Hour(float h) => O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, h));
        void Look(Vector3 at)
        {
            var cam = Camera.main.transform.position;
            var d = at - cam;
            T.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            T.Camera.Pitch = -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg;
        }
        IEnumerator LookAt(Vector3 at)
        {
            for (int i = 0; i < 6; i++)
            {
                Look(at);
                yield return Real(0.15f);
            }
        }

        IEnumerator Start()
        {
            yield return Up("the first start");
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.DisableDevice(d);
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            kb = InputSystem.AddDevice<Keyboard>("ProofKeyboard");
            yield return Real(5f);
            yield return Still("1_start");

            // an enemy on open ground 45 m off the wreck, time standing
            var woke = T.Player.transform.position;
            var open = woke + Quaternion.Euler(0f, 45f, 0f) * (woke - R.HullFireAt).normalized * -45f;
            open.y = R.GroundY(open.x, open.z) + 0.3f;
            O.Move.Place(open, 0f);
            yield return Real(8f);
            yield return Enemy("2_enemy_day", 13f);
            yield return Enemy("3_enemy_night", 22f);
            O.Move.Place(woke, 0f);
            yield return Real(5f);

            // the fire by night
            Hour(23f);
            var fire = R.HullFireAt;
            var home = T.Player.transform.position;
            var side = home - fire;
            side.y = 0f;
            O.Move.Place(fire + side.normalized * Mathf.Clamp(side.magnitude, 2.2f, 3.2f), 0f);
            yield return Real(4f);
            yield return LookAt(fire + Vector3.up * 0.3f);
            yield return Still("4_fire_night");

            // the pack window, opened and closed by its own keys; a tap of Escape must not end the game
            yield return Tap(LoopModes.PackKey);
            yield return Real(1f);
            yield return Still("5_pack");
            yield return Tap(Key.Escape);
            yield return Real(1f);
            Say("a tap of Escape: the game still runs");

            // the hammer
            Hour(13f);
            yield return Real(2f);
            var inv = FindAnyObjectByType<LoopInventory>().Inv;
            if (inv.CountOf(GridBuild.HammerId) == 0) inv.Add(GridBuild.HammerId, GridBuild.HammerId);
            int from = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            if (from >= inv.BarSlots)
            {
                int free = Array.FindIndex(inv.Slots, x => x.Empty);
                if (free < 0 || free >= inv.BarSlots) free = inv.BarSlots - 1;
                (inv.Slots[free], inv.Slots[from]) = (inv.Slots[from], inv.Slots[free]);
                from = free;
            }
            inv.Selected = from;
            yield return Real(1.5f);
            var g = GridBuild.Live;
            Say($"the hammer in the hand: {g && g.HammerInHand}, the piece it offers: {(g ? g.Holding.ToString() : "-")}");
            yield return Still("6_hammer");
            down = new[] { GridBuild.MenuKey };
            yield return Real(1.2f);
            yield return Still("7_hammer_menu");
            down = new Key[0];
            yield return Real(0.5f);

            // a switch changed in the file, then Alt+R
            string file = Arg("-mySwitches");
            if (file != null)
            {
                bool was = SwarmGlow.IceBlue;
                File.WriteAllText(file, File.ReadAllText(file).Replace("enemy.ice_blue_glow,1", "enemy.ice_blue_glow,0"));
                yield return Tap(Key.LeftAlt, Key.R);
                yield return Real(2f);
                yield return Up("after Alt+R, enemy.ice_blue_glow now 0 in the file");
                Say($"the switch without closing the game: {was} -> {SwarmGlow.IceBlue}");
                yield return Real(3f);
                yield return Still("8_after_restart");
            }

            // the quit key, last: the game must end by itself
            down = new[] { Key.Escape };
            yield return Real(0.9f);
            ScreenCapture.CaptureScreenshot(Path.Combine(to, "9_quit_line.png"));
            yield return Real(6f);
            Say("FAULT: Escape was held 7 s and the game still runs");
            Application.Quit(5);
        }

        IEnumerator Enemy(string name, float hour)
        {
            Hour(hour);
            yield return Real(3f);
            var pat = CrashWatchPatrol.I;
            if (!pat || !pat.EnsureSwarm())
            {
                Say($"{name}: no swarm rig, no still");
                yield break;
            }
            var rig = pat.Swarm;
            var me = T.Player.transform.position;
            // the most level way out of the four, so that no bank stands between
            float best = 1e9f;
            var way = Vector3.forward;
            for (int i = 0; i < 16; i++)
            {
                var w = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;
                var p = me + w * 2.6f;
                float off = Mathf.Abs(R.GroundY(p.x, p.z) - me.y);
                if (Physics.SphereCast(me + Vector3.up * 1.2f, 0.4f, w, out _, 5f, ~0, QueryTriggerInteraction.Ignore)) off += 100f;
                if (off >= best) continue;
                best = off;
                way = w;
            }
            var at = me + way * 2.6f;
            at.y = R.GroundY(at.x, at.z);
            int k = rig.Spawn(at, Mathf.Atan2(-way.x, -way.z) * Mathf.Rad2Deg);
            // a moment for its body to be drawn, then time stands and only the camera turns
            yield return Real(0.3f);
            float scale = Time.timeScale;
            Time.timeScale = 0f;
            var its = k >= 0 ? rig.Pos[k] : at;
            yield return LookAt(its + Vector3.up * 0.8f);
            Say($"{name}: enemy {k}, {Vector3.Distance(its, me):0.0} m from him, ground {best:0.0} (over 100 = something in the way), ice blue {SwarmGlow.IceBlue}");
            yield return Still(name);
            if (k >= 0) rig.Remove(k);
            Time.timeScale = scale;
        }
    }
}
