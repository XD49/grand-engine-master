using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.HotClockSheetRows))]

namespace GE.Survival.Loop
{
    public sealed class HotClockSettings
    {
        public static readonly HotClockSettings Live = new HotClockSettings();
        // stand-ins for the director to tune: the hot things the heater holds, and what each further one adds beside the one before it
        public float slots = 3f;
        public float moreGain = 0.5f;
        // the share of its time a thing gives all its degrees. 1 (the director 12-31: no fade): all of it, and then it ends at once. Under 1:
        // after that share they go one whole degree at a time, the last at its end
        public float hold = 1f;
        // a place where a cold stone needs longer than this to full heat is too far from the fire, s
        public float tooFarS = 600f;
        // under this share of its time a warm stone is not worth taking: he is told so
        public float worth = 0.25f;
        // he is warned this long before the last hot thing of a place is out, s
        public float warnS = 60f;
    }

    static class HotClockSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.heater_2", () => HotCarry.Two, v => HotCarry.Two = v);
            SheetRows.Where<HotClockSettings>(() => new[] { HotClockSettings.Live });
            SheetRows.H<HotClockSettings>("heater.slots", s => s.slots, (s, v) => s.slots = v);
            SheetRows.H<HotClockSettings>("item.hot_more_gain", s => s.moreGain, (s, v) => s.moreGain = v);
            SheetRows.H<HotClockSettings>("item.hot_hold_share", s => s.hold, (s, v) => s.hold = v);
            SheetRows.H<HotClockSettings>("item.hot_warn_s", s => s.warnS, (s, v) => s.warnS = v);
            SheetRows.H<HotClockSettings>("item.hot_too_far_s", s => s.tooFarS, (s, v) => s.tooFarS = v);
            SheetRows.H<HotClockSettings>("item.hot_worth_share", s => s.worth, (s, v) => s.worth = v);
        }
    }

    // HEATER-2: how long carried hot things last. The heat rule cools them as ever; a carried thing only runs through it faster, so that a
    // full-hot one is spent after the minutes of its row (hot_carry.csv heater_min, pack_min). Several in one place slow each other down: the one with
    // the longest left counts whole, each further one adds its share of that times moreGain, then its square, and so on: never past double
    // at 0.5. The heater and the pack are two places and do not slow each other.
    // What he feels is whole degrees: all of them until the thing is out (item.hot_hold_share 1), so the time left is the only thing to read.
    public static class HotClock
    {
        // the air the minutes of a row are meant in, C
        public const float RowAirC = -10f;
        // the longest step: a thing that goes out in it stops slowing the others this much too late at most, s
        const float StepS = 2f;

        /// <summary>The seconds it would last lying in the open, from this temperature until it is out</summary>
        static float OpenS(HotKind k, float c, float airC)
        {
            float end = Mathf.Max(0.5f, k.OutC - airC);
            float now = c - airC;
            return now <= end ? 0f : HeatRule.TimeS(k.Heat, k.Kg, 0f) * Mathf.Log(now / end);
        }

        /// <summary>How many times faster it cools carried</summary>
        public static float Faster(HotKind k, bool pack = false)
        {
            float minutes = pack ? k.PackMin : k.HeaterMin;
            if (minutes <= 0f) return 1f;
            float open = OpenS(k, k.StartC, RowAirC);
            return open <= 0f ? 1f : open / (minutes * 60f);
        }

        /// <summary>The seconds it has left alone in the heater, or alone in the pack</summary>
        public static float AloneS(HotThing t, float airC, bool pack = false) => OpenS(t.Kind, t.C, airC) / Faster(t.Kind, pack);

        /// <summary>The share of its time it has left, 0 to 1</summary>
        public static float Share(HotThing t, float airC)
        {
            float all = OpenS(t.Kind, t.Kind.StartC, airC);
            return t.Out || all <= 0f ? 0f : Mathf.Clamp01(OpenS(t.Kind, t.C, airC) / all);
        }

        /// <summary>The longest a heater could last in this air: every place of it with a full-hot one of the kind that lasts longest, s</summary>
        public static float MostS(List<HotKind> kinds, int places, float airC)
        {
            float best = 0f;
            foreach (var k in kinds) if (k.HeaterMin > 0f) best = Mathf.Max(best, OpenS(k, k.StartC, airC) / Faster(k));
            float sum = 0f;
            float gain = 1f;
            for (int n = 0; n < places; n++)
            {
                sum += gain;
                gain *= HotClockSettings.Live.moreGain;
            }
            return best * sum;
        }

        /// <summary>The whole degrees one gives now, of so many when full hot; 0 only when it is out</summary>
        public static float Degrees(HotThing t, float full, float airC)
        {
            if (t.Out || full <= 0f) return 0f;
            float left = Share(t, airC);
            float falls = 1f - HotClockSettings.Live.hold;
            if (falls <= 0f || left >= falls) return full;
            // from the hold to the end in equal times: one degree less each
            return Mathf.Clamp(Mathf.Ceil((full - 1f) * left / falls), 1f, full);
        }

        static readonly List<float> left = new List<float>();
        static void Longest(List<HotThing> things, float airC, bool pack)
        {
            left.Clear();
            foreach (var t in things) left.Add(AloneS(t, airC, pack));
            left.Sort((a, b) => b.CompareTo(a));
        }

        /// <summary>How many times longer they last together, by the heat each still holds</summary>
        public static float Stretch(List<HotThing> things, float airC, bool pack = false)
        {
            Longest(things, airC, pack);
            if (left.Count == 0 || left[0] <= 0f) return 1f;
            float sum = 0f;
            float gain = 1f;
            foreach (float l in left)
            {
                sum += gain * l / left[0];
                gain *= HotClockSettings.Live.moreGain;
            }
            return sum;
        }

        /// <summary>The seconds until the last of them is out</summary>
        public static float AllS(List<HotThing> things, float airC, bool pack = false)
        {
            Longest(things, airC, pack);
            if (left.Count == 0 || left[0] <= 0f) return 0f;
            float a = left[0];
            float sum = 0f;
            float gain = 1f;
            // each runs down by the same seconds of its own clock, so the share of a further one shrinks as (l - s) / (a - s)
            foreach (float l in left)
            {
                sum += gain * (l >= a ? a : l - (a - l) * Mathf.Log(a / (a - l)));
                gain *= HotClockSettings.Live.moreGain;
            }
            return sum;
        }

        /// <summary>Cools the things of one place together up to now. Those spent on the way stop counting for the others</summary>
        public static void Cool(List<HotThing> things, float airC, double nowS, bool pack = false)
        {
            while (true)
            {
                float longest = 0f;
                bool hot = false;
                foreach (var t in things)
                {
                    longest = Mathf.Max(longest, t.BehindS(nowS));
                    hot |= !t.Out;
                }
                if (longest <= 0f) return;
                if (!hot)
                {
                    // all spent: nothing left to slow, one step to the end
                    foreach (var t in things) t.CoolCarried(airC, t.BehindS(nowS), Faster(t.Kind, pack));
                    return;
                }
                float by = 1f / Stretch(things, airC, pack);
                foreach (var t in things) t.CoolCarried(airC, Mathf.Min(StepS, t.BehindS(nowS)), by * Faster(t.Kind, pack));
            }
        }
    }
}
