using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>Where its staff is at one moment: the hand, the way from it to the far end, the weight that hangs on it. x = the machine's right, y = up from its feet, z = ahead</summary>
    public struct StaffAt { public Vector3 Hand, Dir, Weight; public static StaffAt Between(in StaffAt a, in StaffAt b, float u) => new StaffAt { Hand = Vector3.Lerp(a.Hand, b.Hand, u), Dir = Turn(a.Dir, b.Dir, u), Weight = Vector3.Lerp(a.Weight, b.Weight, u) };
        // evenly along the arc between two ways
        static Vector3 Turn(Vector3 a, Vector3 b, float u) { float c = Mathf.Clamp(Vector3.Dot(a, b), -1f, 1f), w = Mathf.Acos(c), s = Mathf.Sin(w); return s < 1e-3f ? (c > 0f ? Vector3.Lerp(a, b, u) : a).normalized : (a * (Mathf.Sin((1f - u) * w) / s) + b * (Mathf.Sin(u * w) / s)).normalized; } }

    // One swing of the close attack as data: its own rhythm (shepherd_swings.csv) and the way its staff goes (shepherd_swing_path.csv, sampled from Art's
    // clip by Tools~/swings_from_clip.py). Seconds are as the player sees them: shepherd.clip_speed does not stretch them. The way runs in shares of each
    // part, so a changed second only plays the same movement slower or faster.
    public sealed class SwingMove
    {
        public const string Windup = "windup", Strike = "strike", Follow = "follow", Again = "again";
        public string Id, Name; public float WindupS, HoldS, StrikeS, HarmS, FollowS, RestS, AimXM, ThudS;
        readonly Dictionary<string, (float at, float frame, StaffAt p)[]> way = new Dictionary<string, (float, float, StaffAt)[]>();
        internal void Put(string part, (float, float, StaffAt)[] keys) => way[part] = keys; public bool Has(string part) => way.ContainsKey(part);
        /// <summary>The staff at a share 0..1 of one part of the swing; frame: the same moment in Art's clip</summary>
        public StaffAt At(string part, float u, out float frame)
        {
            var k = way[part]; int i = 1; while (i < k.Length - 1 && k[i].at < u) i++; float s = Mathf.InverseLerp(k[i - 1].at, k[i].at, u); frame = Mathf.Lerp(k[i - 1].frame, k[i].frame, s); return StaffAt.Between(k[i - 1].p, k[i].p, s);
        }
    }

    /// <summary>The swings of one set, in their order. Another clip = other rows with another set number; numbers.csv swing.set picks the set</summary>
    public sealed class SwingSet
    {
        public int Set; public SwingMove[] Moves;
        static readonly Dictionary<int, SwingSet> made = new Dictionary<int, SwingSet>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => made.Clear();
        /// <summary>A check hands in its own rows</summary>
        public static void Use(SwingSet s) => made[s.Set] = s;
        public static SwingSet Of(int set) { if (!made.TryGetValue(set, out var s)) made[set] = s = From(TableReader.Get("shepherd_swings"), TableReader.Get("shepherd_swing_path"), set); return s; }

        public static SwingSet From(Table swings, Table path, int set)
        {
            var r = swings.Rows.Where(q => q.Whole("set") == set).OrderBy(q => q.Whole("order")).ToList(); if (r.Count == 0) throw new KeyNotFoundException($"SHEPHERD: no swing of set {set} in shepherd_swings.csv");
            var k = new SwingSet { Set = set, Moves = r.Select(q => new SwingMove { Id = q.Id, Name = q.Text("name"), WindupS = q.Number("windup_s"), HoldS = q.Number("hold_s"), StrikeS = q.Number("strike_s"), HarmS = q.Number("harm_s"), FollowS = q.Number("follow_s"), RestS = q.Number("rest_s"), AimXM = q.Number("aim_x_m"), ThudS = q.Number("thud_s") }).ToArray() };
            for (int i = 0; i < r.Count; i++)
            {
                foreach (var g in path.Rows.Where(q => q.Whole("set") == set && q.Whole("order") == r[i].Whole("order")).GroupBy(q => q.Text("part")))
                {
                    var keys = g.Select(q => { var h = P(q, "hand"); var d = P(q, "end") - h; if (Mathf.Abs(d.magnitude - StaffCombo.LongM) > 0.1f) throw new InvalidOperationException($"SHEPHERD {q.Id}: the staff is {d.magnitude:0.00} m long here, not {StaffCombo.LongM}"); return (q.Number("at"), q.Number("frame"), new StaffAt { Hand = h, Dir = d.normalized, Weight = P(q, "weight") }); }).OrderBy(q => q.Item1).ToArray();
                    if (keys.Length < 2 || keys[0].Item1 > 1e-4f || keys[keys.Length - 1].Item1 < 1f - 1e-4f) throw new InvalidOperationException($"SHEPHERD {r[i].Id}: its {g.Key} has to run from 0 to 1 in shepherd_swing_path.csv"); k.Moves[i].Put(g.Key, keys);
                }
                foreach (var p in new[] { SwingMove.Windup, SwingMove.Strike, SwingMove.Follow }) if (!k.Moves[i].Has(p)) throw new KeyNotFoundException($"SHEPHERD {r[i].Id}: no {p} in shepherd_swing_path.csv");
            }
            return k;
        }
        static Vector3 P(TableRow q, string n) => new Vector3(q.Number(n + "_x"), q.Number(n + "_y"), q.Number(n + "_z"));
    }
}
