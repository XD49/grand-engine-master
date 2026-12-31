using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 layer 7, the wood contract: every piece of wood the crash lays, written out (kind, thickness, length, both ends to the
    // millimetre, how much burns), so the site can be set beside itself before and after the crash code stopped writing into the wood.
    //   -cwSeed N -cwWood <tag> : the played site (the rebuild switch as it is), a fixed step of 1/60 s so two runs can be compared
    public static partial class CwProbe
    {
        static string WoodTag { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwWood"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; } }
        static int WoodFrames => (int)ArgF(System.Environment.GetCommandLineArgs(), "-cwWoodFrames", 5f);
        static IEnumerator RunWood()
        {
            Time.captureDeltaTime = 1f / 60f; CrashWatchRig.PlayOn = true;
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-rebuild/layer7/")); Directory.CreateDirectory(dir); string file = dir + $"wood_{WoodTag}_seed{seed}.txt"; var sb = new StringBuilder();
            { float t = Time.realtimeSinceStartup; while ((CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid) && Time.realtimeSinceStartup - t < 300f) yield return null; }
            var r = CrashWatchRig.I; if (!r || !r.CrashLaid) { Debug.Log("CWPROBE wood: the crash did not come up"); Time.captureDeltaTime = 0f; Done(2); yield break; }
            void Dump(string when)
            {
                var seen = new HashSet<WoodPiece>(); int n = 0; var all = W.W.Pieces; sb.AppendLine($"== {when}");
                void Group(string name, IEnumerable<WoodPiece> l) { int k = 0; foreach (var p in l) { if (p == null || !seen.Add(p)) continue; n++; sb.AppendLine($"{name} {k++} {p.Kind} {p.Cm:0.000}x{p.Len:0.000} alone {(p.Alone ? 1 : 0)} there {(all.Contains(p) ? 1 : 0)} A {p.A.x:0.000} {p.A.y:0.000} {p.A.z:0.000} B {p.B.x:0.000} {p.B.y:0.000} {p.B.z:0.000} burning {p.S.Count(s => s.S == SegState.Burning)} ember {p.S.Count(s => s.S == SegState.Ember)} charred {p.S.Count(s => s.Charred)} kg {p.Kg:0.000} bits {Bits(p)}"); } }
                for (int i = 0; i < r.FireWood.Count; i++) Group($"F{i + 1}", r.FireWood[i]); Group("hull", r.HullFireWood); Group("pile", r.PileWood); Group("lying", r.MyWood); sb.AppendLine($"count {n}");
            }
            Dump("the crash laid"); { float t = Time.time; while (!r.HullNightLaid && !r.HullNightGivenUp && Time.time - t < 60f) yield return null; } Dump("the hull night laid"); for (int k = 0; k < WoodFrames; k++) { yield return null; Dump($"frame {k + 1} after, fixed {Time.fixedTime:0.0000} time {Time.time:0.0000}"); }
            yield return Seconds(8f); Dump("8 s after");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 5f)); yield return Seconds(3f); Dump("past every fire's hour (05:00)");
            File.WriteAllText(file, sb.ToString()); Debug.Log("CWPROBE wood written: " + file); Time.captureDeltaTime = 0f; Done(WoodWrites() == 0 || WoodTag.StartsWith("before") ? 0 : 1);
        }
        // the piece's numbers to the last bit (its ends, length, thickness, each part's place, wood, water, heat) and its body's pose
        static string Bits(WoodPiece p)
        {
            string X(float f) => System.BitConverter.SingleToInt32Bits(f).ToString("x8"); string V(Vector3 v) => X(v.x) + X(v.y) + X(v.z); string o = $"{p.Id}:{V(p.A)}:{V(p.B)}:{X(p.Len)}{X(p.Cm)}:"; uint h = 17; foreach (var s in p.S) foreach (float f in new[] { s.At.x, s.At.y, s.At.z, s.Kg, s.Kg0, s.Water, s.Heat }) h = h * 31 + (uint)System.BitConverter.SingleToInt32Bits(f);
            var b = W.Bodies != null ? W.Bodies.Of(p) : null; var rb = b == null ? null : (Rigidbody)b.GetType().GetField("Rb", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(b); return o + h.ToString("x8") + (!rb ? ":nobody" : $":{V(rb.position)}:{X(rb.rotation.x)}{X(rb.rotation.y)}{X(rb.rotation.z)}{X(rb.rotation.w)}:{(rb.isKinematic ? "k" : "f")}{(b.Frozen ? "z" : "-")}:{V(rb.linearVelocity)}");
        }
        /// <summary>The contract's own gate: the places in the crash code (not its editor probes) that still write into the wood themselves</summary>
        public static int WoodWrites()
        {
            var bad = new Regex(@"\.Pieces\.(Add|Remove|RemoveAll|Clear|Insert)\(|\.S\[[^\]]+\]\s*=[^=]|\.Layout\(\)|\.PlaceAt\(|Bodies\??\.Put\(|\b(p|pw|o)\.(A|B|Mid)(\.y)?\s*[+\-]?=[^=]|\.W\.Make(Of)?\(|\.(PlacedAt|CaughtAfter)\[[^\]]+\]\s*=[^=]");
            int n = 0; foreach (var f in Directory.GetFiles(Path.Combine(Application.dataPath, "_Survival/CrashWatch"), "*.cs")) { var ls = File.ReadAllLines(f); bool own = false; for (int i = 0; i < ls.Length; i++) { if (ls[i].Contains(" LogFlame(WoodFireSettings")) own = true; else if (ls[i].Contains("public string LogLine")) own = false; if (own) continue; /* the numbers sheet burns a log in a fire of its own, not in the world */ string l = Regex.Replace(ls[i], @"/\*.*?\*/|//.*$", ""); if (!l.Contains("new WoodAsks(")) /* the one line that hands the call its bodies */ foreach (Match m in bad.Matches(l)) { n++; Debug.Log($"CWPROBE wood write: {Path.GetFileName(f)}:{i + 1} {m.Value}"); } } }
            Debug.Log($"CWPROBE wood: {n} places in the crash code write into the wood themselves"); return n;
        }
    }
}
