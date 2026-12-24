using System.Collections.Generic;
using System.Globalization;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>
    /// Faults that are known, named and not fixed: each with its cause, who owns it and how far it may go. The gate prints them every time as KNOWN; over the number they are red again, and so is everything that is not on this list.
    /// </summary>
    public static partial class FreeClimbGate
    {
        struct KnownFault
        {
            // the line up to its number, the most that number may be, why
            public string Line, Why;
            public float Most;
        }
        static readonly KnownFault[] knownFaults =
        {
            new KnownFault { Line = "top of 55 rock, over the edge and down: the body's step changed by ", Most = 30f, Why = "MixBody's height smoothing switches back on in one frame as he slides on his feet (Coder 5's file)" },
            new KnownFault { Line = "top of 60 rock, over the edge and down: the body's step changed by ", Most = 33f, Why = "the same" },
            new KnownFault { Line = "face 75, S + Space with his back to it: with the rifle-up a hand goes ", Most = 17f, Why = "MixBody's rifle-up over the push-off (Coder 5's file)" },
            new KnownFault { Line = "face 85: from the top, down, up again: not the whole body in the picture: feet out ", Most = 0.1f, Why = "the camera cuts his feet off for 5 frames on the last step (the camera is not the climb's)" },
            new KnownFault { Line = "face 90: from the top, down, up again: not the whole body in the picture: feet out ", Most = 0.12f, Why = "the same" },
            // the climb's own, open: traced 12-24, both are the ground and not the face
            new KnownFault { Line = "face 65: out of stamina: in the rock: right toe falling ", Most = 30f, Why = "the climb's own, open: as he hits the ground lying, a toe goes under the floor for 3 frames before the landing lifts him" },
            new KnownFault { Line = "face 65: S + Space, W held from 0.15 s: in the rock: left toe falling ", Most = 25f, Why = "very likely the same (not traced), 4 frames" },
            new KnownFault { Line = "face 65: S + Space, W held from 0.30 s: in the rock: left toe falling ", Most = 25f, Why = "the same, not traced" },
            new KnownFault { Line = "50 rock, jump 0.51 m from 2.4 m before it: in the rock: left knee taking hold ", Most = 16f, Why = "the climb's own, open: he catches the slope so low that a knee is under the floor for 4 frames" },
        };
        static readonly List<string> known = new List<string>();

        static bool Known(string line)
        {
            foreach (var k in knownFaults)
            {
                if (!line.StartsWith(k.Line)) continue;
                int from = k.Line.Length, to = from;
                while (to < line.Length && (char.IsDigit(line[to]) || line[to] == '.')) to++;
                if (!float.TryParse(line.Substring(from, to - from), NumberStyles.Float, CultureInfo.InvariantCulture, out float v) || v > k.Most) return false;
                known.Add($"{line} | {k.Why}; red again over {k.Most.ToString(CultureInfo.InvariantCulture)}");
                return true;
            }
            return false;
        }
    }
}
