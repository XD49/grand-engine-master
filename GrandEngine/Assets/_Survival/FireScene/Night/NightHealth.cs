using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT1-FIX-2 (4), the director 12-13: health shows as a plain bar on screen; standing in a fire burns.
    // BURN-2 (director 12-14, "it make me burn even if im standing right there"): the feet burn only when they stand within
    // fireBurnTouchM of a FLAMING segment's surface (each segment a capsule along its piece, flat); embers, hot and cold wood never
    // burn, and the fire's circle (its group radius, which a long pole or a stick end stretches) no longer counts. The rate follows
    // the kW of the flaming segments within fireBurnNearM of the feet (the line fireBurnMinKw .. fireBurnFullKw).
    public sealed class NightHealth : MonoBehaviour
    {
        NightScene ns; ColdBody body; WoodFireRig rig; OneRig one; Texture2D white; LifeBar lifeBar;
        public LifeBar LifeBarNow => lifeBar; // probes
        public bool InFire { get; private set; }
        public float UnderKw { get; private set; }
        public float BurnPerS { get; private set; }
        public bool OnEmbers { get; private set; }
        // BURN-SIGN-1: how far the feet are from the nearest flaming and the nearest ember surface (the rule's own measure), m, and where that is
        public float FlameGap { get; private set; } = Far; public float EmberGap { get; private set; } = Far;
        public Vector2 FlameSpot { get; private set; } public Vector2 EmberSpot { get; private set; }
        public const float Far = 1e9f;

        void Start()
        {
            ns = GetComponent<NightScene>(); body = GetComponent<ColdBody>(); rig = GetComponent<WoodFireRig>(); one = FindAnyObjectByType<OneRig>();
            white = Texture2D.whiteTexture;
        }

        void Update()
        {
            // STAM-1: the warmth lowers the stamina bar's top
            if (body && one && one.Move && one.Move.PlayerBody) one.Move.PlayerBody.Warmth = body.Warmth;
            InFire = false; UnderKw = 0f; BurnPerS = 0f; FlameGap = EmberGap = Far; if (!ns || !ns.settings || !body || !rig || rig.W == null || !one || !one.Valley.Player) return;
            var at = one.Valley.Player.transform.position; var feet = new Vector2(at.x, at.z);
            var st = ns.settings;
            InFire = FlameAtFeet(rig.W.Pieces, at, st.fireBurnTouchM, st.fireBurnNearM, out float kw, out float fg, out var fs); UnderKw = kw; FlameGap = fg; FlameSpot = fs;
            OnEmbers = EmberAtFeet(rig.W.Pieces, at, st.fireBurnTouchM, out float eg, out var es); EmberGap = eg; EmberSpot = es;
            BurnPerS = Rate(st, InFire, UnderKw, OnEmbers);
            if (BurnSigns.On) BurnSigns.Tell(this, st, one, body);
            if (BurnPerS > 0f && !body.Dying && !body.Hold)
            {
                body.Health = Mathf.Max(0f, body.Health - BurnPerS * Time.deltaTime);
                // NIGHT1-FIX-2 bug 1 (director 12-14): health 0 in the fire is a death, here and now (the cold's health regain
                // must not lift it off 0 before the body checks)
                if (body.Health <= 0f) body.Kill("you burned");
            }
        }

        // BURN-2: do the feet stand in a flame? kwNear = the kW of the flaming segments within nearM of the feet (flat, within 1.2 m up or down)
        public static bool FlameAtFeet(System.Collections.Generic.IList<WoodPiece> pieces, Vector3 feet, float touchM, float nearM, out float kwNear) => FlameAtFeet(pieces, feet, touchM, nearM, out kwNear, out _, out _);
        public static bool FlameAtFeet(System.Collections.Generic.IList<WoodPiece> pieces, Vector3 feet, float touchM, float nearM, out float kwNear, out float least, out Vector2 spot)
        {
            bool touch = false; kwNear = 0f; least = Far; spot = default; var f = new Vector2(feet.x, feet.z);
            foreach (var p in pieces)
            {
                if (p.Held || !p.AnyBurning) continue;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S != SegState.Burning) continue;
                    WoodFire.SegEnds(p, i, out var a, out var b);
                    var a2 = new Vector2(a.x, a.z); var ab = new Vector2(b.x, b.z) - a2; float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(f - a2, ab) / ab.sqrMagnitude) : 0f;
                    float y = Mathf.Lerp(a.y, b.y, t); if (Mathf.Abs(y - feet.y) > 1.2f) continue;
                    float gap = Vector2.Distance(f, a2 + ab * t) - p.R;
                    if (gap <= touchM) touch = true;
                    if (gap < least) { least = gap; spot = a2 + ab * t; }
                    if (gap <= nearM) kwNear += g.Kw;
                }
            }
            return touch;
        }
        // EMBER-BURN (director 12-14, "ember hurt a little"): do the feet touch an ember segment (the flame's touch test, embers only)?
        public static bool EmberAtFeet(System.Collections.Generic.IList<WoodPiece> pieces, Vector3 feet, float touchM) => EmberAtFeet(pieces, feet, touchM, out _, out _);
        public static bool EmberAtFeet(System.Collections.Generic.IList<WoodPiece> pieces, Vector3 feet, float touchM, out float least, out Vector2 spot)
        {
            least = Far; spot = default; var f = new Vector2(feet.x, feet.z);
            foreach (var p in pieces)
            {
                if (p.Held || !p.AnyHot) continue;
                for (int i = 0; i < p.S.Length; i++)
                {
                    if (p.S[i].S != SegState.Ember) continue;
                    WoodFire.SegEnds(p, i, out var a, out var b);
                    var a2 = new Vector2(a.x, a.z); var ab = new Vector2(b.x, b.z) - a2; float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(f - a2, ab) / ab.sqrMagnitude) : 0f;
                    float y = Mathf.Lerp(a.y, b.y, t); if (Mathf.Abs(y - feet.y) > 1.2f) continue;
                    float gap = Vector2.Distance(f, a2 + ab * t) - p.R; if (gap < least) { least = gap; spot = a2 + ab * t; }
                }
            }
            return least <= touchM;
        }
        // the burn: the flames' line, or the small ember burn when the feet touch embers, whichever is more
        public static float Rate(NightSettings st, bool touch, float kw, bool onEmbers) => Mathf.Max(Rate(st, touch, kw), onEmbers ? st.emberBurnHpPerS : 0f);
        public static float Rate(NightSettings st, bool touch, float kw)
        {
            float lo = st.fireBurnMinKw, hi = Mathf.Max(lo + 0.01f, st.fireBurnFullKw);
            return touch && kw > lo ? st.fireBurnHpPerS * Mathf.Clamp01((kw - lo) / (hi - lo)) : 0f;
        }

        void OnGUI()
        {
            // LIFE-BAR-1 fix (Lead 12-14): drawn over ColdBody's screen frost, hurt vignette and death fade (IMGUI: lower depth is on top)
            GUI.depth = -10;
            if (Event.current.type != EventType.Repaint || !ns || !ns.settings || !body) return;
            if (GE.Survival.Core.OldHud.Off)
            {
                // the one HUD has the bars; the key help stands clear above them
                if (one && one.Snow) one.Snow.LiftHelp(Screen.height * 0.17f);
                return;
            }
            var st = ns.settings; float h = Screen.height, w = h * 0.22f, t = h * 0.012f, x = h * 0.03f, y = h - h * 0.035f - t;
            var old = GUI.color;
            // LIFE-BAR-1: the ice life bar where the bars were (its lowest spike on their bottom line); stamina a thin line over it
            float staminaY = y - t * 4f, staminaW = w, staminaT = t;
            if (st.lifeBar)
            {
                lifeBar ??= new LifeBar();
                lifeBar.Draw(x, h - h * 0.035f, st.lifeBarScale, body.Health / 100f, body.Warmth / 100f, st.lifeBarFade);
                float u = LifeBar.UnitFor(st.lifeBarScale); staminaT = Mathf.Max(2f, Mathf.Round(3f * h / 720f));
                staminaY = h - h * 0.035f - (LifeBar.Spike * 2f + LifeBar.H + 2f) * u - staminaT; staminaW = LifeBar.W * u;
                y = staminaY - t * 2f; // the old bars, when shown to compare, go above
            }
            if ((!st.lifeBar || st.oldBars) && st.healthBar) Bar(new Rect(x, y, w, t), body.Health / 100f, BurnPerS > 0f ? new Color(0.85f, 0.35f, 0.15f, 0.95f) : new Color(0.62f, 0.14f, 0.12f, 0.9f));
            if ((!st.lifeBar || st.oldBars) && st.warmthBar) Bar(new Rect(x, y - t * 2f, w, t), body.Warmth / 100f, new Color(0.85f, 0.6f, 0.25f, 0.9f));
            // STAM-1: a plain temporary stamina bar; the part over the cold's top is shaded; red while exhausted
            var sb = one && one.Move ? one.Move.PlayerBody : null;
            if (sb && sb.Settings)
            {
                var r = new Rect(x, staminaY, staminaW, staminaT); float max = Mathf.Max(1f, sb.Settings.stamina.max);
                Bar(r, sb.Stamina / max, sb.Exhausted ? new Color(0.8f, 0.3f, 0.25f, 0.9f) : new Color(0.75f, 0.8f, 0.85f, 0.9f));
                float top = Mathf.Clamp01(sb.Top / max);
                if (top < 0.999f) { GUI.color = new Color(0.25f, 0.4f, 0.6f, 0.5f); GUI.DrawTexture(new Rect(r.x + r.width * top, r.y, r.width * (1f - top), r.height), white); }
            }
            GUI.color = old;
            // LIFE-BAR-1: the key-hint line (bottom left) goes above whatever is drawn here, 6 px clear
            if (one && one.Snow) one.Snow.LiftHelp(st.lifeBar ? h - (st.oldBars ? y - t * (st.warmthBar ? 2f : 0f) : staminaY) + 6f * h / 720f : 0f);
        }
        void Bar(Rect r, float share, Color c)
        {
            GUI.color = new Color(0.05f, 0.05f, 0.06f, 0.6f); GUI.DrawTexture(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), white);
            GUI.color = c; GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(share), r.height), white);
        }
    }
}
