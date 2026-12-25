using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.Hud
{
    // how a part's picture follows its value or its width
    public enum HudCut { Whole, FromLeft, FromBelow, Frost, Stretch }

    // HUD art: one of the Artist's rendered pieces. The rect is the box of the piece; the picture is larger by 'Bleed' on every side (its shadow and glow).
    // Px at 1080, as the box.
    public sealed class HudStrip : RawImage
    {
        public HudCut Cut;
        public float Bleed;
        /// <summary>The round end of a liquid, px: it goes along with the level</summary>
        public float Cap;
        /// <summary>The box the picture was made for</summary>
        public Vector2 Full;
        /// <summary>Stretch: the two ends that keep their shape, px. The left one is as wide as the key's own place</summary>
        public float EndLeft, EndRight;
        /// <summary>Stretch: no place for a key, the right end stands at the left too</summary>
        public bool NoKey;
        /// <summary>The frost is clear this far past the level, and full after 'FrostSoft' more</summary>
        const float FrostClear = 7f, FrostSoft = 20f;

        VertexHelper to;
        Rect box;

        public void Again(Vector2 full, bool noKey)
        {
            if (Full == full && NoKey == noKey) return;
            Full = full;
            NoKey = noKey;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            to = vh;
            box = GetPixelAdjustedRect();
            float w = box.width, h = box.height;
            if (!texture || Full.x <= 0f || Full.y <= 0f)
            {
                Part(0f, w, 0f, h, 0f, 1f, 0f, 1f);
                return;
            }
            float b = Bleed, W = Full.x, H = Full.y;
            float down = Cut == HudCut.FromBelow ? 1f : h / H;
            switch (Cut)
            {
                case HudCut.FromLeft:
                    float end = Mathf.Min(Cap, w);
                    Piece(-b, w - end, -b, w - end, down);
                    Piece(w - end, w + b, W - end, W + b, down);
                    break;
                case HudCut.FromBelow:
                    float top = Mathf.Min(Cap, h);
                    Part(-b, w + b, -b, top, 0f, 1f, V(-b), V(top));
                    Part(-b, w + b, top, h + b, 0f, 1f, V(H - h + top), V(H + b));
                    break;
                case HudCut.Frost:
                    float level = W - w;
                    if (level < 0.5f)
                    {
                        Piece(-b, w + b, -b, W + b, down);
                        break;
                    }
                    float from = FrostClear, full = FrostClear + FrostSoft, last = w + b;
                    if (from >= last) break;
                    float mid = Mathf.Min(full, last), clear = (mid - from) / FrostSoft;
                    Piece(from, mid, level + from, level + mid, down, 0f, clear);
                    if (mid < last) Piece(mid, last, level + mid, W + b, down);
                    break;
                case HudCut.Stretch:
                    float left = NoKey ? EndRight : EndLeft;
                    // the ends are as much lower as the plate is
                    float l = left * down, r = EndRight * down, over = b * down;
                    if (NoKey) Piece(-over, l, W + b, W - left, down);
                    else Piece(-over, l, -b, left, down);
                    Piece(l, w - r, EndLeft, W - EndRight, down);
                    Piece(w - r, w + over, W - EndRight, W + b, down);
                    break;
                default:
                    float side = w / W;
                    Piece(-b * side, w + b * side, -b, W + b, down);
                    break;
            }
        }
        float U(float x) => (x + Bleed) / (Full.x + 2f * Bleed);
        float V(float y) => (y + Bleed) / (Full.y + 2f * Bleed);
        // the whole height of the picture, from x to x of the box, taken from x to x of the picture's box
        void Piece(float x0, float x1, float s0, float s1, float down, float clear0 = 1f, float clear1 = 1f)
        {
            Part(x0, x1, -Bleed * down, box.height + Bleed * down, U(s0), U(s1), 0f, 1f, clear0, clear1);
        }
        // y from the top of the box, v from the top of the picture
        void Part(float x0, float x1, float y0, float y1, float u0, float u1, float v0, float v1, float clear0 = 1f, float clear1 = 1f)
        {
            if (x1 <= x0 || y1 <= y0) return;
            int n = to.currentVertCount;
            Color a = color, c = color;
            a.a *= clear0;
            c.a *= clear1;
            to.AddVert(At(x0, y0), a, new Vector2(u0, 1f - v0));
            to.AddVert(At(x1, y0), c, new Vector2(u1, 1f - v0));
            to.AddVert(At(x1, y1), c, new Vector2(u1, 1f - v1));
            to.AddVert(At(x0, y1), a, new Vector2(u0, 1f - v1));
            to.AddTriangle(n, n + 1, n + 2);
            to.AddTriangle(n + 2, n + 3, n);
        }
        Vector3 At(float x, float y) => new Vector3(box.xMin + x, box.yMax - y);
    }
}
