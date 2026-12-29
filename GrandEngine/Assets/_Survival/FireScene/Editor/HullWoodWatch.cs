using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // HULL-WATCH (the Lead 12-30): print only, nothing in the game changes. With -hullWatch on the command line (beside the crash
    // probe's own -cwFireNight run) it watches the hull fire's start pieces in play mode and says: the gap between the two branches
    // over time, the moment each one loses (or takes again) its flame, and every move of a branch with what was moving it then:
    // HIM (held, in his hands or dragged), A MACHINE (one within 2.5 m), PHYSICS (its body awake; "after a shrink" when the wood's
    // capsules had just been resized as they burned down; "pushed" when the other branch moved in the same frame), SNOW (snow
    // landed on it in that frame) or SETTLING (in the first 20 s after the branches were first seen).
    // CrashWatch is read by reflection, so this file needs no new assembly reference.
    [InitializeOnLoad]
    static class HullWoodWatch
    {
        const float EveryS = 10f, MoveM = 0.005f, QuietS = 1f, SettleS = 20f, MachineM = 2.5f;

        static readonly bool On = Environment.GetCommandLineArgs().Contains("-hullWatch");
        static Type rigType, lifeType;
        static List<WoodPiece> wood;
        static WoodFireRig fire;
        static OneRig one;
        static float seenT = -1f, nextT;
        static int shrunkWas;
        static readonly Dictionary<WoodPiece, Vector3> laid = new Dictionary<WoodPiece, Vector3>(), last = new Dictionary<WoodPiece, Vector3>();
        static readonly Dictionary<WoodPiece, bool> flaming = new Dictionary<WoodPiece, bool>();
        static readonly Dictionary<WoodPiece, float> snowWas = new Dictionary<WoodPiece, float>();
        static readonly Dictionary<WoodPiece, Episode> moving = new Dictionary<WoodPiece, Episode>();

        class Episode { public string From; public float StartT, LastT, Path; public Vector3 At0; public readonly HashSet<string> Why = new HashSet<string>(); }

        static HullWoodWatch()
        {
            if (!On) return;
            EditorApplication.update += Tick;
            Debug.Log("HULLWATCH on: printing the hull fire's start branches (nothing in the game changes)");
        }

        static string Clock => one && one.Clock != null ? one.Clock.Face : "-";
        static string Name(WoodPiece p) => $"branch {wood.IndexOf(p) + 1}";

        static void Tick()
        {
            if (!EditorApplication.isPlaying) { seenT = -1f; wood = null; return; }
            if (wood == null && !Find()) return;
            float now = Time.time;
            int shrunk = fire.Bodies != null ? fire.Bodies.Shrunk : 0; bool shrinkNow = shrunk != shrunkWas; shrunkWas = shrunk;
            var movedNow = new HashSet<WoodPiece>();
            foreach (var p in wood) { if (!Alive(p)) continue; if ((p.Mid - last[p]).magnitude > MoveM * 0.2f) movedNow.Add(p); }
            foreach (var p in wood)
            {
                if (!Alive(p)) { if (flaming.TryGetValue(p, out bool f) && f) { flaming[p] = false; Debug.Log($"HULLWATCH {Clock} {Name(p)} is gone (ash or taken), gap -"); } continue; }
                // flame
                bool burn = p.S.Any(s => s.S == SegState.Burning);
                if (flaming[p] != burn) { flaming[p] = burn; Debug.Log($"HULLWATCH {Clock} {Name(p)} {(burn ? "takes its flame again" : "LOSES ITS FLAME")}: gap {GapText()}, {State(p)}"); }
                // moves
                var d = p.Mid - last[p]; float snow = p.SnowKg; bool snowed = snow > snowWas[p] + 1e-5f; snowWas[p] = snow;
                if (d.magnitude > MoveM * 0.2f)
                {
                    if (!moving.TryGetValue(p, out var e)) { e = new Episode { From = Clock, StartT = now, At0 = last[p] }; moving[p] = e; }
                    e.LastT = now; e.Path += d.magnitude;
                    foreach (var w in Why(p, shrinkNow, snowed, movedNow)) e.Why.Add(w);
                    last[p] = p.Mid;
                }
                if (moving.TryGetValue(p, out var ep) && now - ep.LastT > QuietS)
                {
                    moving.Remove(p); float net = (p.Mid - ep.At0).magnitude;
                    if (net >= MoveM || ep.Path >= 2f * MoveM)
                        Debug.Log($"HULLWATCH {ep.From}-{Clock} {Name(p)} MOVED {net * 100f:0.0} cm ({ep.Path * 100f:0.0} cm of path, {Flat(p.Mid - ep.At0).magnitude * 100f:0.0} cm sideways, {(p.Mid.y - ep.At0.y) * 100f:+0.0;-0.0} cm up) while: {(ep.Why.Count > 0 ? string.Join(", ", ep.Why) : "nothing seen (the fire model's own move)")}; now {Flat(p.Mid - laid[p]).magnitude * 100f:0} cm from where it was laid, gap {GapText()}");
                }
            }
            if (now >= nextT)
            {
                nextT = now + EveryS;
                Debug.Log($"HULLWATCH {Clock} gap {GapText()} | " + string.Join(" | ", wood.Select(p => $"{Name(p)}: {(Alive(p) ? State(p) + $", {Flat(p.Mid - laid[p]).magnitude * 100f:0} cm from laid, body {Body(p)}" : "gone")}")) + " | " + Roof());
            }
        }

        static bool Find()
        {
            rigType ??= Type.GetType("GE.Survival.CrashWatch.CrashWatchRig, GE.Survival.CrashWatch");
            lifeType ??= Type.GetType("GE.Survival.Swarm.SwarmLife, GE.Survival.Swarm");
            var rig = rigType?.GetProperty("I")?.GetValue(null) as Component; if (!rig) return false;
            if (!(bool)(rigType.GetProperty("HullNightLaid")?.GetValue(rig) ?? false)) return false;
            var list = rigType.GetField("HullFireWood")?.GetValue(rig) as List<WoodPiece>; if (list == null || list.Count == 0) return false;
            fire = UnityEngine.Object.FindObjectsByType<WoodFireRig>(FindObjectsSortMode.None).FirstOrDefault(r => r.W != null && r.W.Pieces.Contains(list[0])); if (!fire) return false;
            one = UnityEngine.Object.FindAnyObjectByType<OneRig>();
            wood = new List<WoodPiece>(list); seenT = Time.time; nextT = 0f; shrunkWas = fire.Bodies != null ? fire.Bodies.Shrunk : 0;
            laid.Clear(); last.Clear(); flaming.Clear(); snowWas.Clear(); moving.Clear();
            foreach (var p in wood) { laid[p] = last[p] = p.Mid; flaming[p] = p.S.Any(s => s.S == SegState.Burning); snowWas[p] = p.SnowKg; }
            Debug.Log($"HULLWATCH {Clock} the hull fire's {wood.Count} start pieces seen: " + string.Join("; ", wood.Select(p => $"{Name(p)} {p.Cm:0.0} cm x {p.Len:0.00} m at ({p.Mid.x:0.00}, {p.Mid.y:0.00}, {p.Mid.z:0.00})")) + $"; gap {GapText()}");
            return true;
        }

        static bool Alive(WoodPiece p) => !p.AllAsh && fire.W.Pieces.Contains(p);

        static IEnumerable<string> Why(WoodPiece p, bool shrinkNow, bool snowed, HashSet<WoodPiece> movedNow)
        {
            if (Time.time - seenT < SettleS) yield return "SETTLING (first 20 s)";
            if (p.Held || fire.Hands.Contains(p) || fire.Dragged == p) yield return "HIM (held, in hand or dragged)";
            if (lifeType != null)
                foreach (var m in UnityEngine.Object.FindObjectsByType(lifeType, FindObjectsSortMode.None))
                    if (m is Component c && c && (c.transform.position - p.Mid).magnitude < MachineM) { yield return $"A MACHINE ({c.name}, {(c.transform.position - p.Mid).magnitude:0.0} m)"; break; }
            var b = fire.Bodies?.List.FirstOrDefault(x => x.P == p);
            if (b != null && b.Awake) yield return "PHYSICS (its body awake" + (shrinkNow ? ", after a shrink" : "") + (movedNow.Any(q => q != p) ? ", the other branch moving too" : "") + ")";
            else if (b != null && b.Held) yield return "PHYSICS (its body held)";
            if (snowed) yield return "SNOW (snow landed on it)";
        }

        // fire.roof's proof: is anything asked over the fire (the hook), and how many of the branches' parts the fire model keeps falling snow off (WoodFire.NoFallOn), and the snow lying on them
        static string Roof()
        {
            int under = 0, n = 0; float snow = 0f;
            foreach (var p in wood) { if (!Alive(p)) continue; snow += p.SnowKg; for (int i = 0; i < p.S.Length; i++) { n++; if (fire.W.NoFallOn(p, p.S[i])) under++; } }
            return $"ROOF hook {(fire.W.Overhead != null ? "on" : "OFF")}, parts kept from falling snow {under} of {n}, snow on the branches {snow * 1000f:0} g";
        }

        static string Body(WoodPiece p) { var b = fire.Bodies?.List.FirstOrDefault(x => x.P == p); return b == null ? "none" : b.Awake ? "awake" : b.Frozen ? "at rest" : "held"; }

        static string State(WoodPiece p)
        {
            int bu = 0, em = 0, co = 0, ash = 0; float kg = 0f, kg0 = 0f;
            foreach (var s in p.S) { kg += s.Kg; kg0 += s.Kg0; if (s.S == SegState.Burning) bu++; else if (s.S == SegState.Ember) em++; else if (s.S == SegState.Ash) ash++; else co++; }
            return $"parts burning {bu} / ember {em} / cold {co} / ash {ash}, {kg:0.000} kg ({kg / Mathf.Max(1e-6f, kg0) * 100f:0} %)";
        }

        // the two branches' surfaces apart, cm (closest points of their middle lines, less the two radii); and their middles apart
        static string GapText()
        {
            var live = wood.Where(Alive).ToList(); if (live.Count < 2) return "- (one branch left)";
            var a = live[0]; var b = live[1];
            float d = SegDist(a.A, a.B, b.A, b.B) - WoodFireRig.VisR(a) - WoodFireRig.VisR(b);
            return $"{Mathf.Max(0f, d) * 100f:0.0} cm{(d < 0f ? " (touching)" : "")}, middles {(a.Mid - b.Mid).magnitude * 100f:0} cm apart";
        }

        static float SegDist(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2; float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), s, t;
            if (a <= 1e-8f && e <= 1e-8f) return r.magnitude;
            if (a <= 1e-8f) { s = 0f; t = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, r);
                if (e <= 1e-8f) { t = 0f; s = Mathf.Clamp01(-c / a); }
                else { float b = Vector3.Dot(d1, d2), den = a * e - b * b; s = den != 0f ? Mathf.Clamp01((b * f - c * e) / den) : 0f; t = (b * s + f) / e; if (t < 0f) { t = 0f; s = Mathf.Clamp01(-c / a); } else if (t > 1f) { t = 1f; s = Mathf.Clamp01((b - c) / a); } }
            }
            return ((p1 + d1 * s) - (p2 + d2 * t)).magnitude;
        }

        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
    }
}
