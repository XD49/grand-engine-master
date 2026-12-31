using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.Hud
{
    // UI-TOP-BUILD-1: the ring with the felt temperature and the wind, the rail with the signs of his states, and the wanted line round the ring.
    // It draws in GameHud's canvas, behind everything else of it, and knows only HudState and HudTopLook.
    public sealed class HudTop
    {
        sealed class Shown
        {
            public HudTopLook.Sign Row;
            public RectTransform Rt;
            public CanvasGroup Clear;
            public RawImage Lit, Picture, Mark;
            public RectTransform Time;
            // since it came; its left side and its size now
            public float Age, X, V, Px;
            public bool Told, Here, New, Ending;
            public float Share = 1f;
        }
        readonly HudTopLook look;
        readonly RectTransform root;
        readonly int version;
        readonly List<Shown> all = new List<Shown>();
        readonly Material sprites, line;
        readonly Sprite railSprite;
        readonly RawImage halo, blind, wind, ring, glass;
        readonly Image[] rails = new Image[2];
        readonly Text number, knots;
        int degrees = int.MinValue, blocks;
        float level, locked, blindNow;
        // the metal here, and the light that is on it now
        readonly List<Graphic> metals = new List<Graphic>();
        /// <summary>The light on the metal: white by day</summary>
        public Color Metal = Color.white;

        public bool Old => version != look.Version;

        public HudTop(HudTopLook l, RectTransform canvas, Font font)
        {
            look = l;
            version = l.Version;
            root = new GameObject("top").AddComponent<RectTransform>();
            root.SetParent(canvas, false);
            root.SetAsFirstSibling();
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 1f);
            root.sizeDelta = Vector2.zero;
            root.anchoredPosition = Vector2.zero;
            sprites = new Material(l.spriteShader) { hideFlags = HideFlags.HideAndDontSave };
            line = new Material(l.haloShader) { hideFlags = HideFlags.HideAndDontSave };
            line.SetTexture("_Noise", l.haloNoise);
            line.SetTexture("_Rays", l.haloRays);
            line.SetVector("_Line", new Vector4(l.lineFrom, l.lineWide * 0.5f, l.lineLeast, l.lineMost));
            line.SetVector("_Box", From(l.haloAt));
            line.SetVector("_NoiseBox", From(l.haloNoiseAt));

            // from back to front
            halo = Picture("halo", root, null, l.haloAt, Color.white);
            halo.material = line;
            blind = Picture("halo, blind", root, l.haloBlind, l.haloNoiseAt, Color.white);
            railSprite = Sprite.Create(l.rail, new Rect(0f, 0f, l.rail.width, l.rail.height), new Vector2(0.5f, 0.5f), 200f, 0, SpriteMeshType.FullRect, Vector4.one * 14f);
            for (int i = 0; i < 2; i++)
            {
                rails[i] = Rect(i == 0 ? "rail, bad" : "rail, good", root).gameObject.AddComponent<Image>();
                rails[i].sprite = railSprite;
                rails[i].type = Image.Type.Sliced;
                rails[i].material = sprites;
                rails[i].color = l.metal;
                rails[i].raycastTarget = false;
                metals.Add(rails[i]);
            }
            // the nearest to the ring lies on top of its neighbours while they make room
            for (int i = l.signs.Count - 1; i >= 0; i--) all.Insert(0, Make(l.signs[i]));
            ring = Picture("ring", root, l.ring, l.ringAt, l.metal);
            wind = Picture("wind", root, l.wind[0], l.ringAt, l.metal);
            var w = wind.rectTransform;
            w.pivot = new Vector2((l.ringMiddle.x - l.ringAt.x) / l.ringAt.width, 1f - (l.ringMiddle.y - l.ringAt.y) / l.ringAt.height);
            w.anchoredPosition = new Vector2(l.ringMiddle.x - 960f, -l.ringMiddle.y);
            glass = Picture("ring glass", root, l.ringGlass, l.ringAt, l.metal);
            metals.Add(ring);
            metals.Add(wind);
            number = Rect("felt temperature", root).gameObject.AddComponent<Text>();
            Put(number.rectTransform, new Rect(l.numberMiddle.x - 60f, l.numberMiddle.y - 30f, 120f, 60f));
            number.font = font;
            number.fontSize = l.numberPx;
            number.alignment = TextAnchor.MiddleCenter;
            number.horizontalOverflow = HorizontalWrapMode.Overflow;
            number.verticalOverflow = VerticalWrapMode.Overflow;
            number.raycastTarget = false;
            var dark = number.gameObject.AddComponent<Outline>();
            dark.effectColor = new Color32(7, 11, 14, 110);
            dark.effectDistance = new Vector2(1.5f, 1.5f);
            // PLAY-FIX-1 (4): the wind he feels where he stands, knots, a whole number, under the ring; the number's own font and outline, no new art
            knots = Rect("wind, knots", root).gameObject.AddComponent<Text>();
            Put(knots.rectTransform, new Rect(l.numberMiddle.x - 60f, l.ringMiddle.y + 58f, 120f, 26f));
            knots.font = font;
            knots.fontSize = Mathf.RoundToInt(l.numberPx * 0.6f);
            knots.alignment = TextAnchor.MiddleCenter;
            knots.horizontalOverflow = HorizontalWrapMode.Overflow;
            knots.verticalOverflow = VerticalWrapMode.Overflow;
            knots.raycastTarget = false;
            var dark2 = knots.gameObject.AddComponent<Outline>();
            dark2.effectColor = new Color32(7, 11, 14, 110);
            dark2.effectDistance = new Vector2(1.5f, 1.5f);
        }
        public void Remove()
        {
            Object.Destroy(root.gameObject);
            Object.Destroy(sprites);
            Object.Destroy(line);
            Object.Destroy(railSprite);
        }
        /// <summary>What must not start anew when the look was changed: the signs that are here, and the line's length</summary>
        public void TakeFrom(HudTop was)
        {
            degrees = was.degrees;
            blocks = was.blocks;
            level = was.level;
            locked = was.locked;
            foreach (var s in all)
            {
                var o = was.all.Find(x => x.Row.name == s.Row.name);
                if (o == null || !o.Here) continue;
                s.Here = true;
                s.Age = o.Age;
                s.X = o.X;
            }
        }

        // ---- making it ----
        Vector4 From(Rect r) => new Vector4(r.x - look.ringMiddle.x, r.y - look.ringMiddle.y, r.width, r.height);
        static RectTransform Rect(string name, RectTransform on)
        {
            var r = new GameObject(name).AddComponent<RectTransform>();
            r.SetParent(on, false);
            return r;
        }
        // px of a 1920 x 1080 screen in the root; px from its own top left in a sign
        void Put(RectTransform r, Rect at)
        {
            bool top = r.parent == root;
            r.anchorMin = r.anchorMax = top ? new Vector2(0.5f, 1f) : new Vector2(0f, 1f);
            r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(at.x - (top ? 960f : 0f), -at.y);
            r.sizeDelta = at.size;
        }
        RawImage Picture(string name, RectTransform on, Texture t, Rect at, Color c)
        {
            var i = Rect(name, on).gameObject.AddComponent<RawImage>();
            i.texture = t;
            i.color = c;
            i.material = sprites;
            i.raycastTarget = false;
            Put(i.rectTransform, at);
            return i;
        }
        Shown Make(HudTopLook.Sign row)
        {
            var s = new Shown { Row = row, Rt = Rect(row.name, root) };
            s.Clear = s.Rt.gameObject.AddComponent<CanvasGroup>();
            float px = Size(row), rim = row.hurts ? 5f : 4f, air = look.signAir, wide = px - 2f * rim;
            Put(s.Rt, new Rect(0f, look.signTop, px, px));
            metals.Add(Picture("plate", s.Rt, row.plate, new Rect(0f, 0f, px, px), look.metal));
            if (row.hurts) s.Lit = Picture("red light", s.Rt, look.plateLit, new Rect(0f, 0f, px, px), look.hurtLight);
            s.Picture = Picture("sign", s.Rt, row.picture, new Rect(-air, -air, px + 2f * air, px + 2f * air), look.ink);
            if (!row.good) s.Mark = Picture("mark", s.Rt, row.hurts ? look.markHurts : look.markHolds, new Rect(rim, rim, wide, row.hurts ? 9f : 7f), look.ink);
            if (row.timed)
            {
                Picture("time strip", s.Rt, null, new Rect(rim, px - rim - 4f, wide, 4f), look.timeStrip);
                s.Time = Picture("time", s.Rt, null, new Rect(rim, px - rim - 3f, wide, 2f), (row.good ? look.warm : look.badTime) * look.ink).rectTransform;
            }
            s.Rt.gameObject.SetActive(false);
            return s;
        }
        float Size(HudTopLook.Sign row) => row.hurts ? look.hurtSize : look.signSize;

        // ---- every frame ----
        public void Draw(HudState s, float dt)
        {
            float behind = Mathf.Lerp(look.behindNight, look.behindDay, s.Light < 0f ? 1f : s.Light);
            sprites.SetFloat("_Behind", behind);
            line.SetFloat("_Behind", behind);
            line.SetFloat("_K", Screen.height / 1080f);
            line.SetFloat("_Bright", s.Light < 0f ? 1f : s.Light);
            var c = look.metal * Metal;
            foreach (var g in metals) g.color = c;
            foreach (var x in all) x.Told = false;
            foreach (var n in s.Signs)
            {
                var x = Of(n.Name);
                if (x == null || !x.Row.shown) continue;
                x.Told = true;
                if (x.Ending != n.Ending && x.Time) x.Time.GetComponent<Graphic>().color = (n.Ending ? look.endTime : x.Row.good ? look.warm : look.badTime) * look.ink;
                x.Ending = n.Ending;
                x.Share = n.LeftS >= 0f && n.FullS > 0f ? Mathf.Clamp01(n.LeftS / n.FullS) : -1f;
            }
            bool any = Side(false, rails[0], dt);
            any |= Side(true, rails[1], dt);
            Ring(s, any);
            Halo(s, dt);
        }
        Shown Of(string name)
        {
            foreach (var x in all)
                if (x.Row.name == name) return x;
            return null;
        }
        bool Side(bool good, Image rail, float dt)
        {
            float way = good ? 1f : -1f, at = look.ringMiddle.x + way * look.firstSign, last = 0f;
            bool any = false;
            foreach (var x in all)
            {
                if (x.Row.good != good) continue;
                if (x.Told && (!x.Here || x.Clear.alpha < 1f))
                {
                    // new, or told again while it was going: it only comes back
                    x.New = !x.Here;
                    if (x.New) x.Age = 0f;
                    x.Here = true;
                    x.Clear.alpha = 1f;
                }
                else if (x.Told) x.Age += dt;
                else if (x.Here)
                {
                    x.Clear.alpha -= dt / Mathf.Max(0.01f, look.goesS);
                    if (x.Clear.alpha <= 0f) x.Here = false;
                }
                if (x.Rt.gameObject.activeSelf != x.Here) x.Rt.gameObject.SetActive(x.Here);
                if (!x.Here) continue;
                float full = Size(x.Row);
                x.Px = Coming(x, full);
                if (x.Told)
                {
                    float to = good ? at : at - x.Px;
                    if (x.New) x.X = to;
                    else if (Mathf.Abs(x.X - to) < 0.05f) x.X = to;
                    else x.X = Mathf.SmoothDamp(x.X, to, ref x.V, look.slideS * 0.35f, 1e5f, Mathf.Max(dt, 1e-4f));
                    x.New = false;
                    at += way * (x.Px + look.signGap);
                    last = good ? Mathf.Max(any ? last : 0f, x.X + x.Px) : Mathf.Min(any ? last : 1920f, x.X);
                    any = true;
                }
                x.Rt.anchoredPosition = new Vector2(x.X - 960f, -look.signTop);
                x.Rt.localScale = Vector3.one * (x.Px / full);
                if (x.Time)
                {
                    bool timed = x.Share >= 0f;
                    if (x.Time.gameObject.activeSelf != timed) x.Time.gameObject.SetActive(timed);
                    if (timed) x.Time.sizeDelta = new Vector2((full - 8f) * x.Share, x.Time.sizeDelta.y);
                }
            }
            if (rail.gameObject.activeSelf != any) rail.gameObject.SetActive(any);
            if (!any) return false;
            float a = good ? look.ringMiddle.x + look.railIn : last - look.railPast, b = good ? last + look.railPast : look.ringMiddle.x - look.railIn;
            Put(rail.rectTransform, new Rect(a, look.railTop, b - a, look.railHigh));
            return true;
        }
        // how large it is now, and the red light of what hurts
        float Coming(Shown x, float full)
        {
            if (x.Row.good) return full;
            float big = x.Row.hurts ? look.hurtComesPx : look.badComesPx, from = x.Row.hurts ? look.hurtBigS : look.badBigS, to = x.Row.hurts ? look.hurtSmallS : look.badSmallS;
            if (x.Lit)
            {
                float red = 1f - Mathf.Clamp01(x.Age / Mathf.Max(0.01f, look.hurtRedS));
                // it stands in its full light first
                red = Mathf.Sqrt(red);
                var c = look.hurtLight;
                c.a *= red;
                x.Lit.color = c;
                x.Lit.enabled = red > 0f;
                x.Picture.color = Color.Lerp(look.ink, look.hurtDark, red);
                x.Mark.enabled = red <= 0f;
            }
            return Mathf.Lerp(big, full, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, Mathf.Max(from + 0.01f, to), x.Age)));
        }
        void Ring(HudState s, bool signs)
        {
            bool on = s.Felt.HasValue || signs || s.Wanted > 0f || s.Blind;
            On(ring, on);
            On(glass, on);
            On(number, s.Felt.HasValue);
            On(knots, on && s.WindHereMs >= 0f);
            if (s.WindHereMs >= 0f) { int kn = Mathf.RoundToInt(s.WindHereMs * 1.943844f); if (kn != knotsNow || knots.text == "") { knotsNow = kn; knots.text = kn + " kn"; } knots.color = look.ink; }
            if (s.Felt.HasValue)
            {
                float f = s.Felt.Value;
                int was = degrees;
                if (degrees == int.MinValue || Mathf.Abs(f - degrees) >= look.numberHold) degrees = Mathf.RoundToInt(f);
                if (degrees != was || number.text == "") number.text = degrees > 0 ? $"+{degrees}°" : degrees < 0 ? $"\u2212{-degrees}°" : "0°";
                number.color = (degrees > 0 ? look.warm : look.cold) * look.ink;
            }
            int now = 0;
            for (int i = 0; i < look.windSteps.Length && i < 4; i++)
                if (s.WindMs >= (i < blocks && i < look.windOff.Length ? look.windOff[i] : look.windSteps[i])) now = i + 1;
            blocks = now;
            On(wind, on && blocks > 0);
            if (blocks == 0) return;
            var lee = Of(HudSigns.Sheltered);
            wind.texture = (lee != null && lee.Told ? look.windLee : look.wind)[blocks - 1];
            wind.rectTransform.localEulerAngles = new Vector3(0f, 0f, -s.WindFromDeg);
        }
        void Halo(HudState s, float dt)
        {
            blindNow = Mathf.MoveTowards(blindNow, s.Blind ? 1f : 0f, dt / Mathf.Max(0.01f, look.goesS));
            On(blind, blindNow > 0f);
            blind.color = new Color(1f, 1f, 1f, blindNow);
            bool on = s.Wanted > 0f && !s.Blind;
            // it comes at the length it has, and then follows
            if (on) level = halo.gameObject.activeSelf ? Mathf.MoveTowards(level, s.Wanted, dt / Mathf.Max(0.01f, look.lineS)) : s.Wanted;
            locked = on ? Mathf.MoveTowards(locked, s.LockedOn ? 1f : 0f, dt / Mathf.Max(0.01f, look.goesS)) : 0f;
            On(halo, on);
            line.SetFloat("_Level", Mathf.Clamp01(level));
            line.SetFloat("_Lock", locked);
        }
        static void On(Graphic g, bool on)
        {
            if (g.gameObject.activeSelf != on) g.gameObject.SetActive(on);
        }

        // ---- for the gate ----
        /// <summary>The signs that are told now, from the ring outwards, with their left sides at 1080</summary>
        public IEnumerable<(string name, float x, float px)> Signs(bool good)
        {
            foreach (var x in all)
                if (x.Row.good == good && x.Told) yield return (x.Row.name, x.X, x.Px);
        }
        public bool RailOn(bool good) => rails[good ? 1 : 0].gameObject.activeSelf;
        int knotsNow = -1;
        public string Knots => knots.gameObject.activeSelf ? knots.text : "";
        public string Number => number.gameObject.activeSelf ? number.text : "";
        public int Blocks => blocks;
        public float WindTurn => -wind.rectTransform.localEulerAngles.z;
        public float Line => halo.gameObject.activeSelf ? level : -1f;
        public bool RingOn => ring.gameObject.activeSelf;
        public Vector2 RingMiddle => wind.rectTransform.position;
        public string WindPicture => wind.texture ? wind.texture.name : "";
    }
}
