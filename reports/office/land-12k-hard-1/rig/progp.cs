using System; using GE.Survival.Terrain;
static class PP { static void Main(string[] a) { string rt = Type.GetType("Mono.Runtime") != null ? "Mono" : ".NET";
  for (int k = 2; k < a.Length; k++) { var v = P.Shape(a[0]); int seed = int.Parse(a[k]); Prog2.Switch(v, a[1] == "on"); TM.Mark("start"); var m = new ValleyMap(seed, v); TM.Mark("map: sub-biome grid, waters, rest"); TM.Print($"{rt} {a[1]} seed {seed} tries {m.Net.Tries}:"); } } }
