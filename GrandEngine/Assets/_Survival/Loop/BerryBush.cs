using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

[assembly: TablesFrom(typeof(GE.Survival.Loop.BushTables))]

namespace GE.Survival.Loop
{
    static class BushTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("bushes")
                .Text("name", 30)
                .Text("gives", 40)
                .Number("count", 1f, 100f)
                .Number("tall_m", 0.1f, 5f)
                .Number("wide_m", 0.1f, 5f)
                .Number("out_m", 0.05f, 5f)
                .Text("berry_colour", 6)
                .Number("berry_m", 0.01f, 0.2f)
                .OptionalText("note", 200));
        }
    }

    // one row of Tables/bushes.csv
    public sealed class BushKind
    {
        public string Id;
        public string Name;
        // the thing it gives, and how many
        public string Gives;
        public int Count;
        public float TallM;
        public float WideM;
        // however deep the snow, this much of it stands out
        public float OutM;
        // of the berries, as six hex digits; the stems stay grey
        public Color BerryColour;
        // across one berry
        public float BerryM;

        public static List<BushKind> Read(Table table)
        {
            var all = new List<BushKind>();
            foreach (var r in table.Rows)
            {
                all.Add(new BushKind
                {
                    Id = r.Id,
                    Name = r.Text("name"),
                    Gives = r.Text("gives"),
                    Count = Mathf.Max(1, Mathf.RoundToInt(r.Number("count"))),
                    TallM = r.Number("tall_m"),
                    WideM = r.Number("wide_m"),
                    OutM = r.Number("out_m"),
                    BerryColour = Hex(r.Text("berry_colour")),
                    BerryM = r.Number("berry_m"),
                });
            }
            return all;
        }

        /// <summary>RRGGBB as a colour</summary>
        public static Color Hex(string s)
        {
            if (s == null || s.Length != 6) throw new System.FormatException($"a colour is six hex digits, not '{s}'");
            int n = System.Convert.ToInt32(s, 16);
            return new Color((n >> 16 & 255) / 255f, (n >> 8 & 255) / 255f, (n & 255) / 255f);
        }

        /// <summary>Where its foot goes: on the ground, or higher under deep snow</summary>
        public float FootY(float groundY, float snowTopY) => Mathf.Max(groundY, snowTopY - Mathf.Max(0f, TallM - OutM));
    }

    // what was picked, and when (the game's own seconds). Known by the placed id, so a bush made again when its square comes back is still
    // the picked one. NOT SAVED yet: a load gives every bush its berries back. The one store of kept changes reads All and gives it
    // back by Set
    public sealed class BushPicks
    {
        readonly Dictionary<string, double> at = new Dictionary<string, double>();
        double last = double.MinValue;
        public IReadOnlyDictionary<string, double> All => at;

        public void Set(string placedId, double nowS) => at[placedId] = nowS;
        public void Forget() => at.Clear();

        // time that runs back is another world: nothing of this one is picked
        public void Time(double nowS)
        {
            if (nowS < last) Forget();
            last = nowS;
        }

        /// <summary>backDays: game days until the berries are back; 0 is never. The placing gives it</summary>
        public bool Full(string placedId, float backDays, double nowS, float dayS)
        {
            if (!at.TryGetValue(placedId, out double t)) return true;
            if (backDays <= 0f || nowS - t < (double)backDays * dayS) return false;
            at.Remove(placedId);
            return true;
        }
    }

    // a bush standing in the world. LoopBushes makes it and tends it
    public sealed class BerryBush : MonoBehaviour
    {
        public BushKind Kind { get; internal set; }
        public string PlacedId { get; internal set; }
        public float BackDays { get; internal set; }
        public bool Full { get; internal set; }
        internal GameObject Berries;
        // the middle of what stands out of the snow
        public Vector3 Top => transform.position + Vector3.up * (Kind.TallM - Kind.OutM * 0.5f);
    }

    // the grey stand-in: bare twigs fanning up from one foot, and the berries near their tips as a mesh of their own
    static class BushShape
    {
        const int Twigs = 16;
        const float TwigM = 0.012f;
        // berries hang in bunches of this many, big enough to be told from a bare bush some metres off
        const int Bunch = 4;

        public static void Make(BushKind k, out Mesh twigs, out Mesh berries)
        {
            var rng = new System.Random(7);
            float Roll() => (float)rng.NextDouble();
            var tv = new List<Vector3>();
            var tt = new List<int>();
            var bv = new List<Vector3>();
            var bt = new List<int>();
            for (int i = 0; i < Twigs; i++)
            {
                float turn = (i + Roll()) / Twigs * Mathf.PI * 2f;
                float lean = Mathf.Sqrt(Roll()) * k.WideM * 0.5f;
                var tip = new Vector3(Mathf.Cos(turn) * lean, k.TallM * (0.75f + 0.25f * Roll()), Mathf.Sin(turn) * lean);
                Twig(tv, tt, Vector3.zero, tip);
                for (int b = 0; b < 2; b++)
                {
                    var on = Vector3.Lerp(Vector3.zero, tip, 1f - 0.18f * b - 0.06f * Roll());
                    float half = k.BerryM * 0.5f;
                    float around = Roll() * 360f;
                    for (int n = 0; n < Bunch; n++)
                    {
                        var off = n == 0 ? Vector3.down * 1.5f : Quaternion.Euler(0f, around + n * 120f, 0f) * Vector3.right * 0.95f;
                        Berry(bv, bt, on + (off + Vector3.down * 0.5f) * half, half);
                    }
                }
            }
            twigs = Built(tv, tt, "bush twigs");
            berries = Built(bv, bt, "bush berries");
        }

        // a thin prism of three sides, narrower at the tip
        static void Twig(List<Vector3> v, List<int> t, Vector3 a, Vector3 b)
        {
            var side = Vector3.Cross(b - a, Vector3.right).normalized;
            var other = Vector3.Cross(b - a, side).normalized;
            for (int s = 0; s < 3; s++)
            {
                Vector3 Out(int n) => (side * Mathf.Cos(n * Mathf.PI * 2f / 3f) + other * Mathf.Sin(n * Mathf.PI * 2f / 3f)) * TwigM;
                Vector3 p = a + Out(s);
                Vector3 q = a + Out(s + 1);
                Vector3 r = b + Out(s + 1) * 0.4f;
                Vector3 u = b + Out(s) * 0.4f;
                Face(v, t, (a + b) * 0.5f, p, q, r);
                Face(v, t, (a + b) * 0.5f, p, r, u);
            }
        }

        static void Berry(List<Vector3> v, List<int> t, Vector3 at, float half)
        {
            var up = Vector3.up * half;
            for (int s = 0; s < 4; s++)
            {
                var p = at + Quaternion.Euler(0f, s * 90f, 0f) * Vector3.right * half;
                var q = at + Quaternion.Euler(0f, (s + 1) * 90f, 0f) * Vector3.right * half;
                Face(v, t, at, p, q, at + up);
                Face(v, t, at, p, q, at - up);
            }
        }

        // a face of its own corners, turned away from the middle
        static void Face(List<Vector3> v, List<int> t, Vector3 middle, Vector3 a, Vector3 b, Vector3 c)
        {
            bool away = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - middle) > 0f;
            int n = v.Count;
            v.Add(a);
            v.Add(away ? b : c);
            v.Add(away ? c : b);
            t.Add(n);
            t.Add(n + 1);
            t.Add(n + 2);
        }

        static Mesh Built(List<Vector3> v, List<int> t, string name)
        {
            var m = new Mesh { name = name };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }
    }
}
