using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Swarm.EditorTools
{
    // CORPSE-COUNT-1, addition (Lead 12-27): the trap again with the REAL player: PlayerRig (body, ledge climbs, free climb) with the game's move rules
    // (MoveRig), driven by real key presses on a virtual keyboard. The plain walker goes first, on the same heaps, as the control.
    public static partial class CorpseCount
    {
        sealed class RigHost : IGroundHost
        {
            public bool Ready => true; public GroundData Ground => host.Ground; public GroundChunks Chunks => host.Chunks; public Walker Player => rig.Player; public FollowCamera Camera => rig.Cam;
            public Vector3 StartPoint => host.StartPoint; public LookSettings Look => ((IGroundHost)host).Look; public Material GroundMaterial => ((IGroundHost)host).GroundMaterial; public event System.Action WindowMoved { add { } remove { } }
        }
        static PlayerRig rig; static MoveRig moveRig; static Keyboard kb; static Mouse ms;
        static Walker Him => rig ? rig.Player : host.Player;
        static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));

        static IEnumerator MakeRig()
        {
            foreach (var l in host.GetComponentsInChildren<AudioListener>()) Object.Destroy(l);
            host.Player.gameObject.SetActive(false);
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            kb = InputSystem.AddDevice<Keyboard>("CorpseKeyboard"); ms = InputSystem.AddDevice<Mouse>("CorpseMouse"); kb.MakeCurrent(); ms.MakeCurrent();
            var s = PlayerRigSettings.Load(); var go = new GameObject("Real player"); rig = PlayerRig.Build(go, s, 1000f);
            rig.World(host.Ground, (x, z) => host.Ground.SurfaceHeight(x, z), (x, z) => host.Ground.FirmHeight(x, z)); rig.Enter(new Vector3(20f, 0f, -70f), 90f);
            moveRig = new GameObject("MoveRig").AddComponent<MoveRig>(); moveRig.EditorSetHost(null, s.move); moveRig.UseHost(new RigHost());
            for (int i = 0; i < 100 && !(moveRig.Ready && rig.Embodied && rig.Free && rig.Free.Body); i++) yield return null;
            Say($"the real player: body {(rig.Embodied ? "made" : "MISSING")}, move rules {(rig.Body ? "on" : "MISSING")}, act {(rig.Act ? "on" : "MISSING")}, free climb {(rig.Free ? "on" : "MISSING")}, ledges up to {rig.MixCopy.ledge.maxHeight:0.0} m, without gear slopes up to {rig.FreeCopy.bareTo:0} deg; radius {rig.Player.Settings.radius:0.00}, step {rig.Player.Settings.stepOffset:0.00} m, walk {rig.Player.Settings.walkSpeed:0.0} m/s; ground collider on firm {host.Chunks.CollideOnFirm}");
            // the harness itself: W must walk him and Space must lift him on empty snow, or every number below is worthless
            rig.Cam.ResetView(90f); var a = rig.Player.transform.position; Keys(Key.W); for (int i = 0; i < 100; i++) yield return null; float went = Flat(a, rig.Player.transform.position), y0 = rig.Player.transform.position.y, top = 0f;
            Keys(Key.W, Key.Space); for (int i = 0; i < 40; i++) { if (i == 3) Keys(Key.W); yield return null; top = Mathf.Max(top, rig.Player.transform.position.y - y0); }
            Keys(); Say($"harness check: W for 2 s moved him {went:0.0} m, Space lifted him {top:0.00} m"); if (went < 2f || top < 0.2f) throw new System.Exception("the keys do not drive the real player");
        }
        static void EndReal() { if (kb != null) InputSystem.RemoveDevice(kb); if (ms != null) InputSystem.RemoveDevice(ms); kb = null; ms = null; }

        // W held toward yaw; with `space`, Space is tapped at once and every 1.2 s, as a player who wants out does
        static IEnumerator Press(float yaw, float s, bool live, bool space)
        {
            rig.Cam.ResetView(yaw); float tap = 0f; int down = 0; Keys(Key.W);
            for (float t = 0f; t < s; t += 0.02f)
            {
                if (space) { if (t >= tap) { Keys(Key.W, Key.Space); down = 3; tap += 1.2f; } else if (down > 0 && --down == 0) Keys(Key.W); }
                yield return null; if (live) Physics.Simulate(0.02f); topM = Mathf.Max(topM, Up(Him.transform.position)); if (Off()) offS += 0.02f;
            }
            Keys();
        }
        static bool Off() => rig && (rig.Mix.Climbing || rig.Mix.ClimbExiting || (rig.Free && rig.Free.OnWall)); static float offS;
        static IEnumerator Still()
        {   // every try begins on his feet, off any climb, rested
            Keys(); if (rig.Free.OnWall) rig.Free.LetGo("the next try"); rig.Player.Place(new Vector3(20f, 0f, -70f), 0f); for (int i = 0; i < 150 && (i < 25 || Off() || !rig.Player.Grounded); i++) yield return null; if (rig.Body) rig.Body.ResetStamina();
        }
        static readonly Dictionary<string, string> keptMarks = new Dictionary<string, string>();
        static uint Mark()
        {   // where every body of the heap lies, to the centimetre: the same number = the same heap
            uint h = 2166136261; foreach (var d in all) { var p = d.Body.position; var e = d.Body.up; foreach (float f in new[] { p.x, p.y, p.z, e.x, e.y, e.z }) h = (h ^ (uint)Mathf.RoundToInt(f * 100f)) * 16777619; } return h;
        }

        const int Tries = 30; // the first 10 are the ten of Walks "fell on him"
        static readonly Dictionary<string, (Vector3 p, Quaternion q)[][]> kept = new Dictionary<string, (Vector3, Quaternion)[][]>(); // the control's frozen heaps: every body and leg as it came to rest; the real player gets exactly these
        static IEnumerable<Transform> Limbs(Dead d) => new[] { d.Body }.Concat(d.Legs);
        static IEnumerator Trap(Kind k, string form, string who)
        {
            bool again = rig && form == "box"; if (!rig && form == "box") kept[k.Name] = new (Vector3, Quaternion)[Tries][];
            bool live = form == "live"; int free = 0, stuck = 0, onFoot = 0; float hi = 0f; var notes = new List<string>(); var marks = new List<string>();
            for (int t = 0; t < Tries; t++)
            {
                if (rig) yield return Still(); Clear(); var w = Him; var at = new Vector3(70f, 0f, -20f + t % 10 * 4f); w.Move = Vector2.zero; w.Place(at, 0f); int n = k.Name == "swarm" ? 14 : 4; topM = 0f; offS = 0f;
                // the same heaps as in Walks "fell on him"
                for (int i = 0; i < n; i++) { float ang = i * 360f / (n > 4 ? 7 : 4) + t * 13f, r = k.Name == "swarm" ? 1.1f : 2.1f; var p = w.transform.position + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * r; p.y = ground + (k.Name == "swarm" ? 0.9f + i / 7 * 1.1f : 1.3f); all.Add(Ragdoll(k, p, Quaternion.Euler(0f, ang + 90f, 0f), Vector3.zero)); }
                if (again)
                {   // no falling: the kept heap is put back
                    int m = 0; var h = kept[k.Name][t]; foreach (var d in all) foreach (var l in Limbs(d)) { l.SetPositionAndRotation(h[m].p, h[m].q); m++; }
                }
                else { Physics.SyncTransforms(); Settle(300); }
                if (!live) Freeze(k); Physics.SyncTransforms(); if (!rig && !live) kept[k.Name][t] = all.SelectMany(Limbs).Select(l => (l.position, l.rotation)).ToArray(); marks.Add(Mark().ToString("X8")); yield return null;
                var a = w.transform.position; bool ok = false; int how = 0; float took = 0f;
                if (rig && !live && t == 0) { cam.transform.position = a + new Vector3(-6f, 6f, -6f); cam.transform.LookAt(a + Vector3.up * 0.8f); Shot($"trap_{k.Name}_{who.Replace(' ', '_')}"); }
                foreach (bool j in new[] { false, true })
                {
                    for (int y = 0; y < 8 && !ok; y++) { how++; float s = rig && j ? 5f : 3f; if (rig) yield return Press(y * 45f, s, live, j); else yield return Go(y * 45f, s, live, j); took += s; ok = Flat(a, w.transform.position) > 3f; }
                    if (ok) break;
                }
                hi = Mathf.Max(hi, topM);
                if (ok) { free++; if (how <= 8) onFoot++; else notes.Add($"try {t}: walking alone did not do it; out with Space in direction {how - 8} of 8, climbing {offS:0.0} s, highest {topM:0.00} m"); }
                else { stuck++; notes.Add($"try {t}: STUCK, {Flat(a, w.transform.position):0.00} m away after {took:0} s of trying, climbing {offS:0.0} s, highest {topM:0.00} m"); }
            }
            Say($"TRAP {k.Name}, {form}, {who}: out {free} of {Tries} ({onFoot} on foot, {free - onFoot} with Space), STUCK {stuck}; highest {hi:0.00} m"); foreach (var s in notes) Say("   " + s); string all1 = string.Join(" ", marks); if (!rig && !live) keptMarks[k.Name] = all1; Say(again ? (all1 == keptMarks[k.Name] ? "   the same heaps as the plain walker's, body for body (checksums equal)" : "   HEAPS DIFFER from the plain walker's") : "   heaps " + all1);
        }

        // across the settled heaps, frozen with their boxes: W, and Space when he is held
        static IEnumerator Cross(Kind k)
        {
            yield return Still(); Clear(); Drop(k, k.PileN * 8, true, 7); Physics.SyncTransforms(); Settle(500); Freeze(k); Physics.SyncTransforms(); yield return null; int over8 = 0, gave = 0, helds = 0; float secs = 0f; var notes = new List<string>(); topM = 0f;
            for (int i = 0; i < 8; i++) for (int q = 0; q < 2; q++)
            {
                yield return Still(); var c = Vector3.zero; foreach (var d in all.Skip(i * k.PileN).Take(k.PileN)) c += d.Body.position / k.PileN; float yaw = q * 90f + 20f; var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                rig.Player.Place(c - dir * 7f, yaw); var a = rig.Player.transform.position; float t = 0f; bool ok = false; int h = 0;
                while (t < 60f && !(ok = Vector3.Dot(rig.Player.transform.position - a, dir) > 14f)) { var p = rig.Player.transform.position; yield return Press(yaw, 1f, false, false); t += 1f; if (Flat(p, rig.Player.transform.position) < 0.15f && !Off()) { h++; yield return Press(yaw + (h % 3 == 2 ? 45f : h % 3 == 0 ? -45f : 0f), 3f, false, true); t += 3f; } }
                helds += h; secs += t; if (ok) over8++; else { gave++; if (notes.Count < 6) notes.Add($"heap {i}: not across in 60 s, stands at {rig.Player.transform.position}, {Up(rig.Player.transform.position):0.00} m up"); }
            }
            Say($"CROSS {k.Name} heaps, box, the real player with bare hands: across {over8} of 16, given up after 60 s {gave}; held {helds} times; {secs / 16f:0} s a crossing (14 m); highest {topM:0.00} m"); foreach (var s in notes) Say("   " + s);
        }

        static IEnumerator Real(Kind k)
        {
            Time.captureDeltaTime = 0.02f;
            if (!rig)
            {   // the control, for both machines, before the real player is made
                foreach (var n in new[] { "swarm", "charger" }) yield return Trap(n == k.Name ? k : MakeKind(n), "box", "plain walker"); yield return Trap(MakeKind("charger"), "live", "plain walker"); Clear(); yield return MakeRig();
            }
            foreach (var f in new[] { "box", "live" }) { rig.Free.Gear = false; yield return Trap(k, f, "real player bare hands"); }
            rig.Free.Gear = true; yield return Trap(k, "box", "real player with gear"); rig.Free.Gear = false;
            yield return Cross(k); Time.captureDeltaTime = 0f;
        }
    }
}
