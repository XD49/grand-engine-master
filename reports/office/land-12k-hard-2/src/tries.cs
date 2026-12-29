// LAND-12K-HARD-2: the 12 km river net alone, many seeds: how many whole nets a start costs, whether a start place was found, how far it lies from the land's middle
using System; using GE.Survival.Terrain;
static class T3 { static void Main(string[] a) { for (int k = 0; k < a.Length; k++) { int seed = int.Parse(a[k]); var n = new ValleyNet(seed, Land12k.Net(seed)); double dx = n.StartX - 6000.0, dz = n.StartZ - 6000.0;
  Console.WriteLine($"TRIES seed {seed,3}: {n.Tries} net(s) made, start {(n.HasStart ? "found" : "NOT FOUND")}, used seed {n.UsedSeed}, start {Math.Sqrt(dx * dx + dz * dz):0} m from the land's middle, {n.BuildMs / 1000:0.0} s"); } } }
