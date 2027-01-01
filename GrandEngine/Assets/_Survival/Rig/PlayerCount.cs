using System.Collections.Generic;
using System.Reflection;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Rig
{
    // ONE-1 sha 2: the count behind the one-player one-HUD gate. Any gate, in any scene, at any moment, calls Take and reads the lines.
    // A player = a Walker that the player's keys (WalkerInput) and a player camera (FollowCamera) both point at. A Walker alone is
    // not a player: enemies and stand-ins have one too.
    // What draws on the screen is found live, by what it is (a Canvas, a UI document, a script with OnGUI), never by file name.
    public sealed class PlayerCount
    {
        public string Moment = "";
        public int Players, Rigs, Cameras, Inputs, Bodies, OldBodies, Listeners, Huds;
        public readonly List<string> PlayerNames = new List<string>();
        /// <summary>Everything live that draws on the screen and is not the one HUD: "kind: type on object"</summary>
        public readonly List<string> Drawers = new List<string>();
        /// <summary>The red lines of this count, each one named</summary>
        public readonly List<string> Red = new List<string>();
        /// <summary>Red lines that wait for a later sha (the HUD lines until sha 5)</summary>
        public readonly List<string> Waiting = new List<string>();
        /// <summary>Bodies in the list of players (Core/Players), and whether the player of this PC is the one the keys drive</summary>
        public int Listed;
        public bool LocalDriven;
        public bool PlayerOk => Listed == 1 && LocalDriven && Players == 1 && Rigs == 1 && Cameras == 1 && Inputs == 1 && Bodies == 1 && OldBodies == 0 && Listeners == 1;
        public bool HudOk => Huds == 1 && Drawers.Count == 0;

        static readonly Dictionary<System.Type, bool> drawsCache = new Dictionary<System.Type, bool>();
        static bool HasOnGui(System.Type t)
        {
            if (drawsCache.TryGetValue(t, out bool v)) return v;
            v = false;
            for (var k = t; k != null && k != typeof(MonoBehaviour); k = k.BaseType)
                if (k.GetMethod("OnGUI", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) != null) { v = true; break; }
            drawsCache[t] = v; return v;
        }
        static string Where(Component c) => c.gameObject.name;

        /// <summary>Counts the live scene now. `hudWaitsFor` names the sha the HUD lines wait for ("" = they are plain red)</summary>
        public static PlayerCount Take(string moment, string hudWaitsFor = "sha 5")
        {
            var n = new PlayerCount { Moment = moment };
            var walkers = Object.FindObjectsByType<Walker>(FindObjectsSortMode.None);
            var inputs = Object.FindObjectsByType<WalkerInput>(FindObjectsSortMode.None);
            var cams = Object.FindObjectsByType<FollowCamera>(FindObjectsSortMode.None);
            n.Inputs = inputs.Length; n.Cameras = cams.Length;
            foreach (var w in walkers)
            {
                bool keys = false, cam = false;
                foreach (var i in inputs) keys |= i.Walker == w;
                foreach (var c in cams) cam |= c.Target == w;
                if (keys || cam) { n.Players++; n.PlayerNames.Add($"{Where(w)} (keys {(keys ? "yes" : "NO")}, camera {(cam ? "yes" : "NO")})"); }
            }
            n.Listed = Core.Players.All.Count;
            var local = Core.Players.Local;
            foreach (var i in inputs)
                n.LocalDriven |= local && i.Walker == local.Body;
            n.Rigs = Object.FindObjectsByType<PlayerRig>(FindObjectsSortMode.None).Length;
            n.Bodies = Object.FindObjectsByType<MixBody>(FindObjectsSortMode.None).Length;
            n.Listeners = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length;
            foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (!m) continue;
                var t = m.GetType(); string name = t.Name;
                if (name == "ColdMannequin") { n.OldBodies++; continue; }
                if (name == "GameHud") { n.Huds++; continue; }
                if (!m.isActiveAndEnabled) continue;
                if (name == "UIDocument") { n.Drawers.Add($"UI document on {Where(m)}"); continue; }
                if (HasOnGui(t)) n.Drawers.Add($"OnGUI: {name} on {Where(m)}");
            }
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!c.isActiveAndEnabled || !c.isRootCanvas) continue;
                bool hud = false;
                foreach (var m in c.GetComponentsInParent<MonoBehaviour>(true)) hud |= m && m.GetType().Name == "GameHud";
                if (!hud) n.Drawers.Add($"Canvas: {Where(c)}");
            }
            n.Drawers.Sort(System.StringComparer.Ordinal);

            void Line(bool ok, string s) { if (!ok) n.Red.Add($"{moment}: {s}"); }
            Line(n.Players == 1, $"{n.Players} players, must be 1 ({string.Join("; ", n.PlayerNames)})");
            Line(n.Listed == 1, $"{n.Listed} players in the list (Core/Players), must be 1");
            Line(local, "the player of this PC is not in the list");
            Line(!local || n.LocalDriven, "the player of this PC is not the walker the keys drive");
            Line(n.Rigs == 1, $"{n.Rigs} PlayerRig, must be 1");
            Line(n.Cameras == 1, $"{n.Cameras} player cameras, must be 1");
            Line(n.Inputs == 1, $"{n.Inputs} sets of player keys, must be 1");
            Line(n.Bodies == 1, $"{n.Bodies} shown bodies, must be 1");
            Line(n.OldBodies == 0, $"{n.OldBodies} old bodies (ColdMannequin), must be 0");
            Line(n.Listeners == 1, $"{n.Listeners} audio listeners, must be 1");
            void Hud(string s) { if (string.IsNullOrEmpty(hudWaitsFor)) n.Red.Add($"{moment}: {s}"); else n.Waiting.Add($"{moment}: {s} (waiting for {hudWaitsFor})"); }
            if (n.Huds != 1) Hud($"{n.Huds} GameHud, must be 1");
            foreach (var d in n.Drawers) Hud($"draws on the screen outside the one HUD: {d}");
            return n;
        }

        public string Summary => $"{Moment}: players {Players}, PlayerRig {Rigs}, player cameras {Cameras}, key sets {Inputs}, bodies {Bodies}, old bodies {OldBodies}, listeners {Listeners} | GameHud {Huds}, other drawers {Drawers.Count}";
    }
}
