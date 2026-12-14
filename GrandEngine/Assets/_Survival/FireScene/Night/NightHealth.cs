using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT1-FIX-2 (4), the director 12-13: health shows as a plain bar on screen; standing in a fire burns. While the feet are
    // inside a burning group's footprint (its radius, flat), health falls at NightSettings.fireBurnHpPerS (live).
    public sealed class NightHealth : MonoBehaviour
    {
        NightScene ns; ColdBody body; WoodFireRig rig; OneRig one; Texture2D white; LifeBar lifeBar;
        public LifeBar LifeBarNow => lifeBar; // probes
        public bool InFire { get; private set; }
        public float UnderKw { get; private set; }
        public float BurnPerS { get; private set; }

        void Start()
        {
            ns = GetComponent<NightScene>(); body = GetComponent<ColdBody>(); rig = GetComponent<WoodFireRig>(); one = FindAnyObjectByType<OneRig>();
            white = Texture2D.whiteTexture;
        }

        void Update()
        {
            // STAM-1: the warmth lowers the stamina bar's top
            if (body && one && one.Move && one.Move.PlayerBody) one.Move.PlayerBody.Warmth = body.Warmth;
            InFire = false; UnderKw = 0f; BurnPerS = 0f; if (!ns || !ns.settings || !body || !rig || rig.W == null || !one || !one.Valley.Player) return;
            var at = one.Valley.Player.transform.position; var feet = new Vector2(at.x, at.z);
            foreach (var g in rig.W.Groups)
            {
                if (g.Held || g.Kw <= 0f || Mathf.Abs(g.At.y - at.y) > 1.2f) continue;
                if (Vector2.Distance(feet, new Vector2(g.At.x, g.At.z)) <= Mathf.Max(0.15f, g.Radius)) { InFire = true; UnderKw = Mathf.Max(UnderKw, g.Kw); }
            }
            // BURN-KW (director 12-14): the fire under the feet (the hottest one there, not the camp's total) burns by its kW
            var st = ns.settings; float lo = st.fireBurnMinKw, hi = Mathf.Max(lo + 0.01f, st.fireBurnFullKw);
            BurnPerS = InFire && UnderKw > lo ? st.fireBurnHpPerS * Mathf.Clamp01((UnderKw - lo) / (hi - lo)) : 0f;
            if (BurnPerS > 0f && !body.Dying && !body.Hold)
            {
                body.Health = Mathf.Max(0f, body.Health - BurnPerS * Time.deltaTime);
                // NIGHT1-FIX-2 bug 1 (director 12-14): health 0 in the fire is a death, here and now (the cold's health regain
                // must not lift it off 0 before the body checks)
                if (body.Health <= 0f) body.Kill("you burned");
            }
        }

        void OnGUI()
        {
            // LIFE-BAR-1 fix (Lead 12-14): drawn over ColdBody's screen frost, hurt vignette and death fade (IMGUI: lower depth is on top)
            GUI.depth = -10;
            if (Event.current.type != EventType.Repaint || !ns || !ns.settings || !body) return;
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
