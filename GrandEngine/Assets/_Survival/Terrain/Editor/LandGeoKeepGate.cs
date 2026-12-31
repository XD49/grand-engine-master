using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // FOREST-KEEP-1: the biome map from the disk against the map worked out, on many seeds: the map, the start, the tiers and every tree near the start and round the patch's middle, the same bits.
    // -executeMethod ...LandGeoKeepGate.CheckAndQuit -gkDir <folder of its own> -gkOut <file> [-gkSeeds 1,2]
    // [-gkAsk made|read]: only asks for seed 1 in the folder as an earlier run left it, and says what it should hear (other tables with -tableLast: "made")
    public static class LandGeoKeepGate
    {
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static string Hex(float v) => BitConverter.SingleToInt32Bits(v).ToString("x8");
        static ulong Mix(ulong h, int v) { h ^= (uint)v; return h * 1099511628211UL; }
        static string Trees(DeadForest f, Vector2 at, float r)
        {
            ulong h = 1469598103934665603UL; int n = 0; foreach (var t in f.Near(at.x, at.y, r)) { n++; h = Mix(h, t.Cell.x); h = Mix(h, t.Cell.y); h = Mix(h, (int)t.Kind | (t.Burnt ? 64 : 0) | (t.Broken ? 128 : 0)); foreach (float v in new[] { t.Pos.x, t.Pos.y, t.ButtCm, t.TopCm, t.HeightM, t.LeanDeg, t.LeanYaw }) h = Mix(h, BitConverter.SingleToInt32Bits(v)); }
            return $"{n} trees {h:x16}";
        }
        static string[] Facts(TerrainGen g)
        {
            var o = g.Valley.Geo; var t = o.Tiers; ulong w = 1469598103934665603UL; for (int i = 0; i < o.N * o.N; i++) { w = Mix(w, t.WayOf(i)); w = Mix(w, t.TierOf(i)); w = Mix(w, t.WalkCmOf(i)); }
            return new[] { $"map {o.Fingerprint():x16}", $"tiers {t.Fingerprint():x16} {w:x16} home {t.Home} tower {t.Tower} summit {t.SummitCells}", $"start {o.StartCell} {Hex(o.Start.x)} {Hex(o.Start.y)} {Hex(o.PatchHa)} {Hex(o.PatchMiddle.x)} {Hex(o.PatchMiddle.y)} {Hex(o.StartDeepM)} {Hex(o.StartRoughM)} {o.StartPass} wind {Hex(o.WindFromDeg)} ids {string.Join(",", o.Ids)}",
                "within 600 m of the start: " + Trees(g.Valley.Forest, o.Start, 600f), "within 600 m of the patch's middle: " + Trees(g.Valley.Forest, o.PatchMiddle, 600f), $"heights {Heights(g, o.Start):x16}" };
        }
        static ulong Heights(TerrainGen g, Vector2 c) { ulong h = 1469598103934665603UL; for (int z = -20; z <= 20; z++) for (int x = -20; x <= 20; x++) h = Mix(h, BitConverter.SingleToInt32Bits(g.Height(c.x + x * 25f, c.y + z * 25f))); return h; }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new StringBuilder(); void Say(string s) { o.AppendLine(s); Debug.Log("GEOKEEP " + s); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            try
            {
                LandGeo.On = true; NetKeep.On = true; LandGeoKeep.GateFolder = Path.GetFullPath(Arg("-gkDir")); var set = Land12kGate.Copy(); set.shape.valley.land12k = set.shape.valley.deadForest = true;
                LandGeo Ask(int s) { var net = NetKeep.Get(s, Land12k.Net(s)); var g = LandGeoKeep.Get(s, net, ValleyMap.WindTowardOf(set.shape.valley, s)); LandGeoKeep.Writing?.Wait(); return g; }
                string ask = Arg("-gkAsk"); if (ask != null)
                {
                    LandGeoKeep.On = true; var had = Files(); var g = Ask(1); Check(LandGeoKeep.LastSaid.StartsWith(ask), $"asked once more, it should be {ask}: {LandGeoKeep.LastSaid}; {g.Summary()}"); var now = Files();
                    Check(now.Length == 1 && (ask == "read") == now.SequenceEqual(had), $"files of seed 1 before: {string.Join(" ", had)}; after: {string.Join(" ", now)}"); return;
                }
                if (Directory.Exists(LandGeoKeep.Folder)) foreach (var f in Directory.GetFiles(LandGeoKeep.Folder, "geo_*.bin")) File.Delete(f); // the gate's own folder
                var seeds = Array.ConvertAll((Arg("-gkSeeds") ?? "2,3,4,5,6,7,8,9,10,11,12,19,1").Split(','), int.Parse); int same = 0; double made = 0, read = 0;
                foreach (int s in seeds)
                {
                    LandGeoKeep.On = false; var g0 = set.GameLand(s); var a = Facts(g0); Check(!g0.Valley.Geo.Kept, $"seed {s}, switch off: worked out"); made += g0.Valley.Geo.BuildMs;
                    LandGeoKeep.On = true; Ask(s); Check(LandGeoKeep.LastSaid.StartsWith("made: not on the disk yet"), $"seed {s}, first start: {LandGeoKeep.LastSaid}");
                    var g1 = set.GameLand(s); string said = LandGeoKeep.LastSaid; var b = Facts(g1); Check(g1.Valley.Geo.Kept && said.StartsWith("read from the disk"), $"seed {s}, second start: {said}, against {g0.Valley.Geo.BuildMs:0} ms worked out"); read += g1.Valley.Geo.BuildMs;
                    var d = a.Where((x, i) => x != b[i]).ToList(); if (d.Count == 0) same++; Check(d.Count == 0, $"seed {s}: {a.Length - d.Count} of {a.Length} facts the same: {a[0]}; {a[3]}; {a[4]}"); foreach (var x in d) Say("     differs: " + x);
                }
                Say($"{same} of {seeds.Length} seeds the same; worked out {made / seeds.Length:0} ms a seed, unpacked {read / seeds.Length:0} ms a seed");
                // what the map is made from: each change is another key; a broken file is made again
                int q = seeds[seeds.Length - 1]; float wind = ValleyMap.WindTowardOf(set.shape.valley, q); var n0 = NetKeep.Get(q, Land12k.Net(q)); string k0 = LandGeoKeep.Key(q, n0, wind); Check(k0 != null && k0 == LandGeoKeep.Key(q, NetKeep.Get(q, Land12k.Net(q)), wind), "the same net, wind and tables give the same key");
                Check(k0 != LandGeoKeep.Key(q, n0, BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(wind) + 1)), "the wind's last bit is another key");
                void One(string what, float[] f) { int i = f.Length / 2; float v = f[i]; f[i] = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(v) + 1); Check(k0 != LandGeoKeep.Key(q, n0, wind), $"the last bit of one cell's {what} is another key"); f[i] = v; } One("height", n0.H); One("water", n0.Water); One("drained area", n0.Area); if (n0.Inland8 != null) One("coast", n0.Inland8);
                { int i = n0.Recv.Length / 2; n0.Recv[i]++; Check(k0 != LandGeoKeep.Key(q, n0, wind), "one cell's way out is another key"); n0.Recv[i]--; } Check(k0 == LandGeoKeep.Key(q, n0, wind), "all put back: the first key again");
                var file = Directory.GetFiles(LandGeoKeep.Folder, $"geo_{q}_*.bin").Single(); var bytes = File.ReadAllBytes(file); bytes[bytes.Length / 2] ^= 1; File.WriteAllBytes(file, bytes); Ask(q); Check(LandGeoKeep.LastSaid == "made: its file is broken", $"one bit wrong in the file: {LandGeoKeep.LastSaid}"); Ask(q); Check(LandGeoKeep.LastSaid.StartsWith("read"), $"and after it: {LandGeoKeep.LastSaid}");
                Check(Directory.GetFiles(LandGeoKeep.Folder, "geo_*.bin").Length <= 4, $"at most four files stay: {Directory.GetFiles(LandGeoKeep.Folder, "geo_*.bin").Length}, {new FileInfo(file).Length / 1048576f:0.0} MB each");
            }
            catch (Exception e) { Check(false, "exception " + e); }
            finally { Say(bad == 0 ? "GATE PASS" : $"GATE FAIL: {bad}"); LandGeoKeep.On = false; LandGeo.On = false; NetKeep.On = false; LandGeoKeep.GateFolder = null; File.WriteAllText(Arg("-gkOut"), o.ToString()); EditorApplication.Exit(bad == 0 ? 0 : 1); }
        }
        static string[] Files() => Directory.Exists(LandGeoKeep.Folder) ? Directory.GetFiles(LandGeoKeep.Folder, "geo_1_*.bin").Select(Path.GetFileName).OrderBy(x => x).ToArray() : new string[0];
    }
}
