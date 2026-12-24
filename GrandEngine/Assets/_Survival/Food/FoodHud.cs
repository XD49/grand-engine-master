using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Food
{
    // FOOD-1: the state row bottom left (UI-STATE-1) and the injector square bottom right (UI-HUD-1). All sizes are px at 1920 x 1080
    // and go with the screen's height. It only draws what it is told; Step once a frame, Draw in OnGUI (Repaint).
    public sealed class FoodHud
    {
        public enum Tile { FedHot, FedCold, Heated, Sheltered }
        /// <summary>What is true now</summary>
        public struct State
        {
            public bool FedHot, FedCold, Heated, Sheltered;
            public float Left, Total;
            /// <summary>Degrees the meal warms him</summary>
            public float MealC;
            /// <summary>The injector square is wanted: gun in hands, hurt, or waiting</summary>
            public bool Injector;
            public int Injectors;
            /// <summary>How much of a shot is still to come, 1 to 0</summary>
            public float Flow;
            public float Wait;
        }
        public sealed class Shown
        {
            public Tile What;
            public float Alpha;
            public bool On;
            /// <summary>Its left edge, px at 1080</summary>
            public float X;
        }

        public const float RowX = 40f, RowY = 912f, Square = 64f, Pitch = 76f, TimeY = 993f, TimePx = 22f, Inset = 4f;
        public const float InjRight = 40f, InjY = 860f, InjWaitY = 843f, CountPx = 24f, CountRight = 7f, CountY = 47f;
        /// <summary>The list left of the pack: one state, px at 1080</summary>
        public const float ListPitch = 88f, ListIn = 12f, ListTextX = 90f, RoomEnd = 16f;
        public const float FadeS = 0.2f, SettleS = 1f, BlinkFromS = 10f;
        static readonly Color back = C(14, 16, 19, 0.86f), edge = C(96, 104, 114, 0.8f), plate = C(14, 16, 19, 0.92f), line = C(176, 186, 197), orange = C(232, 138, 40), pale = C(190, 208, 224), text = C(228, 234, 240), grey = C(112, 120, 130);
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        /// <summary>Off: the colour in the square sinks instead</summary>
        public bool Numbers = true;
        /// <summary>1 by day, 0.8 in a dark night</summary>
        public float Bright = 1f;
        /// <summary>The state row stands this much higher, screen px (something else is at the bottom of the screen)</summary>
        public float LiftPx;
        /// <summary>The tiles on the screen, left to right</summary>
        public readonly List<Shown> Tiles = new List<Shown>();
        public float InjectorAlpha { get; private set; }
        /// <summary>The countdown under the Fed tile and over the injector, as written; empty: none</summary>
        public string FedTime { get; private set; } = "";
        public string WaitTime { get; private set; } = "";
        /// <summary>The Fed tile's blink, 0 to 1</summary>
        public float Blink { get; private set; } = 1f;
        public int Drawn { get; private set; }

        State now;
        bool heated, sheltered;
        float heatedT, shelteredT;
        Texture2D[] glyphs;
        Texture2D tube;
        Font font;
        GUIStyle style;

        /// <summary>Rounded up: it never says 0:00 while there is time left</summary>
        public static string Clock(float s)
        {
            int n = Mathf.CeilToInt(s - 1e-3f);
            return $"{n / 60}:{n % 60:00}";
        }
        // a fire's or a roof's edge must not make the tile flicker
        static void Settle(ref bool shown, ref float t, bool want, float dt)
        {
            t = want == shown ? 0f : t + dt;
            if (t < SettleS) return;
            shown = want;
            t = 0f;
        }

        public void Step(in State s, float dt)
        {
            now = s;
            Settle(ref heated, ref heatedT, s.Heated, dt);
            Settle(ref sheltered, ref shelteredT, s.Sheltered, dt);
            Want(Tile.FedHot, s.FedHot, dt);
            Want(Tile.FedCold, s.FedCold, dt);
            Want(Tile.Heated, heated, dt);
            Want(Tile.Sheltered, sheltered, dt);
            // hot and cold share one place: the old one does not stand beside the new one
            var old = s.FedHot ? Tile.FedCold : Tile.FedHot;
            if (s.FedHot || s.FedCold) Tiles.RemoveAll(t => t.What == old);
            Tiles.RemoveAll(t => !t.On && t.Alpha <= 0f);
            for (int i = 0; i < Tiles.Count; i++) Tiles[i].X = RowX + Pitch * i;
            bool fed = s.FedHot || s.FedCold;
            FedTime = fed && Numbers ? Clock(s.Left) : "";
            Blink = fed && s.Left <= BlinkFromS ? 0.65f + 0.35f * Mathf.Cos(s.Left * Mathf.PI * 2f) : 1f;
            InjectorAlpha = Mathf.MoveTowards(InjectorAlpha, s.Injector ? 1f : 0f, dt / FadeS);
            WaitTime = s.Injectors > 0 && s.Wait > 0f ? Clock(s.Wait) : "";
        }
        void Want(Tile what, bool on, float dt)
        {
            var t = Tiles.Find(k => k.What == what);
            if (t == null)
            {
                if (!on) return;
                t = new Shown { What = what };
                int at = 0;
                while (at < Tiles.Count && Tiles[at].What < what) at++;
                Tiles.Insert(at, t);
            }
            t.On = on;
            t.Alpha = Mathf.MoveTowards(t.Alpha, on ? 1f : 0f, dt / FadeS);
        }
        public void Clear()
        {
            Tiles.Clear();
            heated = sheltered = false;
            heatedT = shelteredT = InjectorAlpha = 0f;
        }

        void Load()
        {
            Texture2D T(string n)
            {
                var t = Resources.Load<Texture2D>("Food/" + n);
                if (!t) Debug.LogWarning("FOOD-1: no picture Food/" + n);
                return t;
            }
            glyphs = new[] { T("glyph_fed_hot"), T("glyph_fed_cold"), T("glyph_flame"), T("glyph_roof") };
            tube = T("glyph_injector");
            font = Resources.Load<Font>("Food/B612-Bold");
        }

        /// <summary>The list's height, px at 1080; none: 0</summary>
        public float ListHigh => ListPitch * Tiles.Count;
        public static string Name(Tile t) => t == Tile.FedHot ? "Fed hot" : t == Tile.FedCold ? "Fed cold" : t.ToString();
        public string Line(Tile t) => t switch
        {
            Tile.FedHot => $"+{now.MealC:0.#} degrees, stamina and health return faster",
            Tile.FedCold => "Stamina and health return faster, no warmth",
            Tile.Heated => "A fire warms you. Warmer heals faster",
            _ => "Less wind, so you lose warmth slower",
        };
        /// <summary>The line's size, px at 1080: 20, or smaller where the list is narrow (a 16:10 screen), so it never runs in under the pack</summary>
        public float LinePx(Tile t, float wide, float u)
        {
            float room = wide - ListTextX - RoomEnd, w = TextWide(Line(t), 20f, u);
            return w <= room || w <= 0f ? 20f : Mathf.Floor(20f * room / w);
        }
        /// <summary>How wide a text is drawn, px at 1080</summary>
        public float TextWide(string s, float px, float u)
        {
            if (glyphs == null) Load();
            style ??= new GUIStyle { wordWrap = false, clipping = TextClipping.Overflow };
            style.font = font;
            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(px * u));
            return style.CalcSize(new GUIContent(s)).x / u;
        }
        // UI-STATE-1, 2: the same squares, each with its name, its time and what it does
        void DrawList(Rect at, float u)
        {
            if (Tiles.Count == 0) return;
            GUI.DrawTexture(R(at.x, at.y, at.width, ListHigh, u), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, plate, 0f, 4f * u);
            for (int i = 0; i < Tiles.Count; i++)
            {
                var t = Tiles[i];
                bool fed = t.What == Tile.FedHot || t.What == Tile.FedCold;
                float y = at.y + ListPitch * i, x = at.x + ListIn;
                var col = t.What == Tile.FedHot || t.What == Tile.Heated ? orange : pale;
                Plate(x, y + ListIn, u, t.Alpha);
                if (!Numbers) Fill(x, y + ListIn, u, fed && now.Total > 0f ? now.Left / now.Total : 1f, col, t.Alpha);
                Glyph(glyphs[(int)t.What], x, y + ListIn, u, col, t.Alpha);
                Text(Name(t.What), at.x + ListTextX, y + 30f, 24f, text, t.Alpha, u, TextAnchor.MiddleLeft);
                if (fed && FedTime != "" && t.On) Text(FedTime, at.xMax - RoomEnd, y + 30f, 24f, text, t.Alpha, u, TextAnchor.MiddleRight);
                Text(Line(t.What), at.x + ListTextX, y + 60f, LinePx(t.What, at.width, u), line, t.Alpha, u, TextAnchor.MiddleLeft);
                Drawn++;
            }
        }

        /// <summary>list: the room left of the open pack, px at 1080; the list stands there instead of the row</summary>
        public void Draw(Rect? list = null)
        {
            if (glyphs == null) Load();
            float u = Screen.height / 1080f, up = LiftPx / u;
            if (list.HasValue) DrawList(list.Value, u);
            else foreach (var t in Tiles)
            {
                bool fed = t.What == Tile.FedHot || t.What == Tile.FedCold;
                float a = t.Alpha * (fed ? Blink : 1f), y = RowY - up;
                var col = t.What == Tile.FedHot || t.What == Tile.Heated ? orange : pale;
                Plate(t.X, y, u, t.Alpha);
                if (!Numbers) Fill(t.X, y, u, fed && now.Total > 0f ? now.Left / now.Total : 1f, col, t.Alpha);
                Glyph(glyphs[(int)t.What], t.X, y, u, col, a);
                if (fed && FedTime != "" && t.On) Text(FedTime, t.X + Square * 0.5f, TimeY - up, TimePx, text, a, u);
                Drawn++;
            }
            if (InjectorAlpha <= 0f) return;
            float x = Screen.width / u - InjRight - Square, al = InjectorAlpha;
            bool going = now.Flow > 0f, none = now.Injectors <= 0;
            Plate(x, InjY, u, al);
            if (going) Fill(x, InjY, u, now.Flow, pale, al);
            Glyph(tube, x, InjY, u, going || !none && now.Wait <= 0f ? pale : grey, al);
            Text(now.Injectors.ToString(), x + Square - CountRight, InjY + CountY, CountPx, none ? grey : text, al, u, TextAnchor.MiddleRight);
            if (WaitTime != "") Text(WaitTime, x + Square * 0.5f, InjWaitY, TimePx, text, al, u);
            Drawn++;
        }

        static Rect R(float x, float y, float w, float h, float u) => new Rect(Mathf.Round(x * u), Mathf.Round(y * u), Mathf.Round(w * u), Mathf.Round(h * u));
        static void Plate(float x, float y, float u, float a)
        {
            var r = R(x, y, Square, Square, u);
            Color b = back, e = edge;
            b.a *= a;
            e.a *= a;
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, b, 0f, 4f * u);
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, e, Mathf.Max(1f, Mathf.Round(u)), 4f * u);
        }
        void Fill(float x, float y, float u, float share, Color c, float a)
        {
            float h = (Square - 2f * Inset) * Mathf.Clamp01(share);
            if (h < 0.5f) return;
            var k = c * (0.42f * Bright);
            k.a = a;
            GUI.DrawTexture(R(x + Inset, y + Square - Inset - h, Square - 2f * Inset, h, u), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, k, 0f, 0f);
        }
        void Glyph(Texture2D t, float x, float y, float u, Color c, float a)
        {
            if (!t) return;
            var k = c * Bright;
            k.a = a;
            GUI.DrawTexture(R(x, y, Square, Square, u), t, ScaleMode.StretchToFill, true, 0f, k, 0f, 0f);
        }
        static readonly Vector2[] ring = Ring();
        static Vector2[] Ring()
        {
            var v = new Vector2[12];
            for (int i = 0; i < v.Length; i++) v[i] = new Vector2(Mathf.Cos(i * Mathf.PI / 6f), Mathf.Sin(i * Mathf.PI / 6f));
            return v;
        }
        /// <summary>A text with its dark outline, px at 1080; the row's own type</summary>
        public void Text(string s, float x, float y, float px, Color c, float a, float u, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            if (glyphs == null) Load();
            style ??= new GUIStyle { wordWrap = false, clipping = TextClipping.Overflow };
            style.font = font;
            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(px * u));
            style.alignment = anchor;
            float w = 600f * u, h = px * 1.6f * u, left = anchor == TextAnchor.MiddleRight ? x * u - w : anchor == TextAnchor.MiddleLeft ? x * u : x * u - w * 0.5f;
            var r = new Rect(left, y * u - h * 0.5f, w, h);
            // two soft rings, together about 85 %
            var dark = new Color(0.02f, 0.02f, 0.03f, 0.3f * a);
            style.normal.textColor = dark;
            foreach (float d in new[] { 1.2f, 2.2f })
                foreach (var o in ring) GUI.Label(new Rect(r.x + o.x * d * u, r.y + o.y * d * u, r.width, r.height), s, style);
            var k = c * Bright;
            k.a = a;
            style.normal.textColor = k;
            GUI.Label(r, s, style);
        }
    }
}
