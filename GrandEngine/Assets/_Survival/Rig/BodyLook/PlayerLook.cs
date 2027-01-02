using UnityEngine;

namespace GE.Survival.Rig
{
    // SUIT-IN-1: what ONE player looks like. It lies under his number (Players.PartsOf(id).Of<PlayerLook>()), so it outlives his body and
    // two players never share it. Pieces are named by lasting ids (BodyLookSet), colours are his own choice. Colours are LINEAR, as Art
    // gives them: (0.5, 0.5, 0.5) leaves a piece as it is painted.
    public sealed class PlayerLook
    {
        public const string Knit = "HEAD.BALACLAVA.KNIT_01", Band = "EYES.GOGGLES.BAND_01", HeadLight = "HEAD.LAMP.BAND_01";

        string head = Knit, eyes = Band, hands = "", feet = "", lamp = "";
        Vector3? suit, cap;

        /// <summary>The id of what covers his head; "" = bare</summary>
        public string Head { get => head; set { head = value ?? ""; Version++; } }
        /// <summary>The id of what is over his eyes; "" = nothing. Shown only on a covered head: no design is fitted to a bare one</summary>
        public string Eyes { get => eyes; set { eyes = value ?? ""; Version++; } }
        /// <summary>The ids of what he wears on his hands and on his feet; "" = bare, as he starts. Set from his gear places (WornLife), so they are not saved here</summary>
        public string Hands { get => hands; set { value = value ?? ""; if (value == hands) return; hands = value; Version++; } }
        public string Feet { get => feet; set { value = value ?? ""; if (value == feet) return; feet = value; Version++; } }
        /// <summary>The id of the head light he wears; "" = none. Set from his own HeadLamp, lit or not, so it is not saved here</summary>
        public string Lamp { get => lamp; set { value = value ?? ""; if (value == lamp) return; lamp = value; Version++; } }
        /// <summary>The colour he chose for the suit; null: he has not chosen, the sheet's default</summary>
        public Vector3? SuitTint { get => suit; set { suit = value; Version++; } }
        /// <summary>The colour he chose for the head cover, apart from the suit's; null: the sheet's default, which follows the suit</summary>
        public Vector3? CapTint { get => cap; set { cap = value; Version++; } }
        /// <summary>Goes up with every change: whoever draws him looks at this</summary>
        public int Version { get; private set; }

        public Vector3 SuitNow(BodyLookSettings s) => suit ?? s.Suit;
        public Vector3 CapNow(BodyLookSettings s) => cap ?? (s.CapFollows ? SuitNow(s) : s.Cap);
    }

    /// <summary>SUIT-IN-1: the default colours (rows body.* in numbers.csv), for a player who has not chosen. Stand-ins for the director</summary>
    public sealed class BodyLookSettings
    {
        public static readonly BodyLookSettings Live = new BodyLookSettings();
        /// <summary>The switch body.suit, read when a body is made</summary>
        public bool on;
        public float suitR = 0.86f, suitG = 0.30f, suitB = 0.05f; // the orange of the approved pictures
        public float capR = -1f, capG = -1f, capB = -1f; // any below 0: the head cover has the suit's colour
        public Vector3 Suit => new Vector3(suitR, suitG, suitB);
        public Vector3 Cap => new Vector3(capR, capG, capB);
        public bool CapFollows => capR < 0f || capG < 0f || capB < 0f;
    }

    /// <summary>Art's tint rule: base = lerp(A, A x tint x 2, mask), counted in linear light</summary>
    public static class TintRule
    {
        static readonly float[] Lin = Linear();
        static float[] Linear()
        {
            var t = new float[256];
            for (int i = 0; i < 256; i++) { float c = i / 255f; t[i] = c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f); }
            return t;
        }
        static byte Out(float c) { c = Mathf.Clamp01(c); return (byte)Mathf.RoundToInt(255f * (c <= 0.0031308f ? c * 12.92f : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f)); }

        public static Color32 One(Color32 a, byte mask, Vector3 tint)
        {
            if (mask == 0) return a;
            float k = mask / 255f; var l = Lin;
            return new Color32(Out(l[a.r] * (1f - k + k * tint.x * 2f)), Out(l[a.g] * (1f - k + k * tint.y * 2f)), Out(l[a.b] * (1f - k + k * tint.z * 2f)), a.a);
        }
        public static Color32[] All(Color32[] albedo, Color32[] mask, Vector3 tint)
        {
            var o = new Color32[albedo.Length];
            for (int i = 0; i < o.Length; i++) o[i] = One(albedo[i], mask[i].r, tint);
            return o;
        }
    }
}
