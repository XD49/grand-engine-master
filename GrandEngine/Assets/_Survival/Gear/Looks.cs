using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Gear
{
    // What a player picked for his own body (the director, 1 January): the suit's tint, the body, the hair, the face and five sliders.
    // One for each player: Players.PartsOf(number).Of<Looks>(). Looks only: how big he is to a hit, his reach and his speed never change.
    // Only what he picked is kept. The rest is the first row of its part, so a new default reaches everyone who never chose.
    public sealed class Looks
    {
        readonly SortedDictionary<string, string> picks = new SortedDictionary<string, string>(StringComparer.Ordinal);
        readonly SortedDictionary<string, float> sliders = new SortedDictionary<string, float>(StringComparer.Ordinal);

        /// <summary>Null: he has not picked one</summary>
        public string Picked(string part) => picks.TryGetValue(part, out var id) ? id : null;

        /// <summary>False: that row is not of this part, and nothing changes</summary>
        public bool Pick(LookBook book, string part, string id)
        {
            if (!book.Rows.TryGetValue(id ?? "", out var row) || row.Part != part)
                return false;
            picks[part] = id;
            return true;
        }

        /// <summary>-1 the least, 0 as the body was made, 1 the most</summary>
        public float Slider(string id) => sliders.TryGetValue(id, out float at) ? at : 0f;

        public bool Slide(LookBook book, string id, float to)
        {
            if (!book.Sliders.ContainsKey(id ?? "") || float.IsNaN(to))
                return false;
            sliders[id] = Math.Min(1f, Math.Max(-1f, to));
            return true;
        }

        public void Clear()
        {
            picks.Clear();
            sliders.Clear();
        }

        /// <summary>"suit=suit_red;height:0.5", for the save and for the other players. Empty: nothing picked</summary>
        public string Out() => string.Join(";", picks.Select(p => p.Key + "=" + p.Value)
            .Concat(sliders.Select(s => s.Key + ":" + s.Value.ToString("R", CultureInfo.InvariantCulture))));

        /// <summary>A row this build does not have is kept and shows as the default. False: the text is broken, and he keeps what he had</summary>
        public bool In(string text)
        {
            var was = Out();
            if (Read(text))
                return true;
            Read(was);
            return false;
        }

        bool Read(string text)
        {
            Clear();
            if (string.IsNullOrEmpty(text))
                return true;
            foreach (var part in text.Split(';'))
            {
                int pick = part.IndexOf('=');
                int slide = part.IndexOf(':');
                if (pick > 0)
                    picks[part.Substring(0, pick)] = part.Substring(pick + 1);
                else if (slide > 0 && float.TryParse(part.Substring(slide + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float at) && !float.IsNaN(at))
                    sliders[part.Substring(0, slide)] = Math.Min(1f, Math.Max(-1f, at));
                else
                    return false;
            }
            return true;
        }
    }

    public sealed class LookRow
    {
        public string Id;
        public string Part;
        public string Name;
        // only a tint has one
        public Color? Tint;
        // the model's name; null: nothing is shown (no hair)
        public string Shape;
    }

    public sealed class SliderRow
    {
        public string Id;
        public string Name;
        public float Least;
        public float Most;
        public string Along;
        public IReadOnlyList<string> Bones;
    }

    public sealed class LookBook
    {
        public readonly Dictionary<string, LookRow> Rows = new Dictionary<string, LookRow>();
        public readonly Dictionary<string, SliderRow> Sliders = new Dictionary<string, SliderRow>();
        public readonly List<string> Faults = new List<string>();
        readonly Dictionary<string, LookRow> first = new Dictionary<string, LookRow>();

        public LookBook(Func<string, Table> table)
        {
            foreach (var r in table("looks").Rows)
            {
                if (!r.Has("part"))
                {
                    Faults.Add($"TABLE looks.csv: {r.Id} is left out: it names no part");
                    continue;
                }
                bool tint = r.Has("r") && r.Has("g") && r.Has("b");
                if (r.Text("part") == "suit" && !tint)
                {
                    Faults.Add($"TABLE looks.csv: {r.Id} is left out: a suit needs r, g and b");
                    continue;
                }
                var row = new LookRow
                {
                    Id = r.Id,
                    Part = r.Text("part"),
                    Name = r.Text("name"),
                    Shape = r.Has("shape") ? r.Text("shape") : null,
                };
                if (tint)
                    row.Tint = new Color(r.Number("r"), r.Number("g"), r.Number("b"));
                Rows[r.Id] = row;
                if (!first.ContainsKey(row.Part))
                    first[row.Part] = row;
            }
            foreach (var r in table("body_sliders").Rows)
                Sliders[r.Id] = new SliderRow
                {
                    Id = r.Id,
                    Name = r.Text("name"),
                    Least = r.Number("least"),
                    Most = r.Number("most"),
                    Along = r.Has("along") ? r.Text("along") : "all",
                    Bones = r.List("bones"),
                };
        }

        public IEnumerable<LookRow> Of(string part) => Rows.Values.Where(r => r.Part == part);

        /// <summary>What he shows: his pick, or the first row when he has none or this build does not have it</summary>
        public LookRow Shown(Looks looks, string part)
        {
            var id = looks.Picked(part);
            if (id != null && Rows.TryGetValue(id, out var row) && row.Part == part)
                return row;
            return first.TryGetValue(part, out var f) ? f : null;
        }

        /// <summary>The scale of a slider's bones, 1 as the body was made</summary>
        public float Scale(Looks looks, string slider)
        {
            if (!Sliders.TryGetValue(slider, out var s))
                return 1f;
            float at = looks.Slider(slider);
            return at < 0f ? 1f + (s.Least - 1f) * -at : 1f + (s.Most - 1f) * at;
        }
    }
}
