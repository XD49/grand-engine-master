using UnityEngine;

namespace GrandEngine
{
    // v8 slice 2: the fight HUD. Attention and the raid timer, breach charges, raid/breach banners,
    // the edge arrow, Gleaner markers, the crosshair and the Diver's health.
    public partial class Hud
    {
        static readonly Color FRed = new Color(1f, 0.38f, 0.28f), FGold = new Color(1f, 0.85f, 0.3f);

        void FightStrip(float x, float y, float w, float s)
        {
            var r = Panel(new Rect(x, y, w, 50 * s));
            var st = GS(small, wordWrap: false, clipping: TextClipping.Overflow);
            float a = Fight.Attention / 100f;
            string raid = Fight.Breaching || Fight.T < Fight.RaidQuietUntil ? "the ground is quiet for now" // raid addendum A: no "raid" word, no countdown
                : Director.M == Director.Mood.Relax ? "the ground is quiet for now"
                : "ships make Noise; at full, they come";
            string strikes = !StrikeCall.Unlocked ? ""
                : $"   Power Stroke {StrikeCall.Stored.Count}/{StrikeCall.Cap}" + (StrikeCall.Stored.Count < StrikeCall.Cap ? $" (charge {StrikeCall.Charge * 100f:0}%)" : "") + (StrikeCall.FloorLeft > 0 ? $" {StrikeCall.FloorLeft:0}s" : "");
            GUI.Label(new Rect(r.x + 10 * s, r.y + 3 * s, r.width - 20 * s, 22 * s), $"Noise {Fight.Attention:0}   {raid}{strikes}", st);
            Bar(new Rect(r.x + 10 * s, r.y + 25 * s, r.width - 20 * s, 4 * s), a, Color.Lerp(new Color(1f, 0.8f, 0.4f), FRed, a));
            string br = Fight.Breaching ? $"BREACH at the {Fight.SideName(Fight.BreachSide)}: wave {Mathf.Max(1, Fight.BreachWave)}/3, {Gleaner.CountBreach()} left"
                : Fight.BreachCool > 0 ? $"Pry bars {Fight.Charges}   retry in {Fight.BreachCool:0}s"
                : Fight.CanBreach ? $"Pry bars {Fight.Charges}: hold E at a sealed side of the engine"
                : !Fight.Tier1Done ? $"Sides open {Fight.OpenCount}/4   finish the tier 1 research for a pry bar ({Fight.Tier1Left()} left)"
                : Fight.Tier2Held && Fight.Charges > 0 ? $"Pry bars {Fight.Charges}   usable at minute {Fight.Tier2PryMin:0}"
                : !Fight.Tier2Done && Fight.OpenCount < 4 ? $"Sides open {Fight.OpenCount}/4   finish the tier 2 research for a pry bar ({Fight.Tier2Left()} left)"
                : $"Sides open {Fight.OpenCount}/4";
            var st2 = GS(st);
            if (Fight.CanBreach) st2.normal.textColor = FGold;
            GUI.Label(new Rect(r.x + 10 * s, r.y + 28 * s, r.width - 20 * s, 22 * s), br, st2);
        }

        void FightHud(float s, float W, float H)
        {
            var cam = Camera.main; var en = Engineer.I;
            // banner: raid warning or breach status
            // #41: no top banner; the objective line (top left) says "Get to / Hold the <side> seal" with its bar
            int side = Fight.Breaching ? Fight.BreachSide : -1;
            // edge arrow toward that side
            var hole = Fight.Breaching ? null : Fight.Hole; // wall v3: the arrow points at the break-in hole
            if ((side >= 0 || hole != null) && cam && !Storm.HudBlind) // TUNE-1: no edge arrow in a blizzard
            {
                var wp = hole != null ? hole.Value + Vector3.up * 2f : Fight.Out(side) * (EngineCore.Half + 14f);
                var v = cam.WorldToScreenPoint(wp);
                var c = new Vector2(W * 0.5f, H * 0.5f);
                var p = new Vector2(v.x, H - v.y);
                if (v.z < 0) p = c - (p - c);
                bool off = p.x < 60 * s || p.x > W - 60 * s || p.y < 70 * s || p.y > H - 60 * s;
                if (off)
                {
                    var d = (p - c).normalized;
                    float k = Mathf.Min((W * 0.5f - 60 * s) / Mathf.Max(0.001f, Mathf.Abs(d.x)), (H * 0.5f - 70 * s) / Mathf.Max(0.001f, Mathf.Abs(d.y)));
                    p = c + d * k;
                }
                var ast = GS(mid, alignment: TextAnchor.MiddleCenter);
                ast.normal.textColor = Fight.Breaching ? FGold : FRed;
                string tag = Fight.Breaching ? "SEAL" : "BREAK-IN";
                float bw = hole != null && !Fight.Breaching ? 70 * s : 52 * s;
                if (hole != null && !off) p.y -= 40 * s; // on screen: sit above the hole
                Fill(new Rect(p.x - bw, p.y - 16 * s, bw * 2, 32 * s), new Color(0, 0, 0, 0.5f));
                GUI.Label(new Rect(p.x - bw, p.y - 16 * s, bw * 2, 32 * s), tag, ast);
            }
            // markers over Gleaners
            if (cam && !Storm.HudBlind) // TUNE-1: none in a blizzard
            {
                var gst = GS(small, alignment: TextAnchor.MiddleCenter, fontStyle: FontStyle.Bold, wordWrap: false);
                foreach (var g in Gleaner.All)
                {
                    if (!g) continue;
                    var v = cam.WorldToScreenPoint(g.transform.position + Vector3.up * (g.brute ? 2.6f * Raider.KnockerK : g.hunter ? 1.3f : 1.7f));
                    if (g.hunter && !g.fleeing)
                    {
                        // #36: a screen-edge marker for every hunter off screen (Helldivers-style)
                        var c = new Vector2(W * 0.5f, H * 0.5f); var q = new Vector2(v.x, H - v.y);
                        if (v.z < 0) q = c - (q - c);
                        if (v.z < 0 || q.x < 30 * s || q.x > W - 30 * s || q.y < 30 * s || q.y > H - 30 * s)
                        {
                            var d = (q - c).normalized;
                            float k = Mathf.Min((W * 0.5f - 30 * s) / Mathf.Max(0.001f, Mathf.Abs(d.x)), (H * 0.5f - 30 * s) / Mathf.Max(0.001f, Mathf.Abs(d.y)));
                            q = c + d * k;
                            Star(q, 30 * s, new Color(0, 0, 0, 0.5f));
                            Star(q, 22 * s, g.Pouncing ? CHeat : CDanger); // Art fix 2: a spiked star, not a diamond
                            continue;
                        }
                    }
                    if (v.z < 0) continue;
                    gst.normal.textColor = g.fleeing ? CBrass : CDanger;
                    Star(new Vector2(v.x, H - v.y), 18 * s, g.fleeing ? CBrass : CDanger);
                    if (g.loot.Count > 0) GUI.Label(new Rect(v.x + 8 * s, H - v.y - 22 * s, 60 * s, 20 * s), g.loot.Count.ToString(), gst);
                    if (g.hp < g.MaxHp) Bar(new Rect(v.x - 18 * s, H - v.y + 10 * s, 36 * s, 4 * s), g.hp / g.MaxHp, FRed);
                }
            }
            // M0-3: the hit stop is an impact frame on this screen (a white flash), no longer a slowed world
            if (Fight.StopLeft > 0f) Fill(new Rect(0, 0, W, H), new Color(1f, 1f, 1f, Mathf.Clamp01(Fight.StopLeft / Mathf.Max(0.01f, Knobs.Get("fight_hitstop_s", 0.05f))) * Knobs.Get("fight_hitstop_flash", 0.18f)));
            // PF-2: bare hands in third person, a small dot marks what E and right mouse act on
            if (!Fight.On && IsoCamera.Third && Fight.Blend > 0.7f && !WindowOpen && !(Shift.I && Shift.I.Modal) && Engineer.FreeLook)
            { float cx = W * 0.5f, cy = H * 0.5f, d = 4 * s; Fill(new Rect(cx - d / 2, cy - d / 2, d, d), new Color(1f, 1f, 1f, 0.8f)); }
            // crosshair and hit marker
            if (Fight.On && Fight.Blend > 0.7f)
            {
                float cx = W * 0.5f, cy = H * 0.5f, g = Fight.Aiming ? 4 * s : 8 * s, l = 8 * s, t = 2 * s;
                var col = new Color(1f, 1f, 1f, 0.85f);
                Fill(new Rect(cx - g - l, cy - t / 2, l, t), col); Fill(new Rect(cx + g, cy - t / 2, l, t), col);
                Fill(new Rect(cx - t / 2, cy - g - l, t, l), col); Fill(new Rect(cx - t / 2, cy + g, t, l), col);
                if (Fight.HitMarkT > 0)
                {
                    var hc = new Color(1f, 0.4f, 0.3f, 0.95f);
                    for (int i = 0; i < 4; i++)
                    {
                        float sx = (i % 2 == 0 ? -1 : 1), sy = (i < 2 ? -1 : 1);
                        Fill(new Rect(cx + sx * 12 * s - 3 * s, cy + sy * 12 * s - 3 * s, 6 * s, 6 * s), hc);
                    }
                }
            }
            // v8.1: the strike call gauge (hold Q): the same rev and window as the engine
            if (StrikeCall.Revving)
            {
                var gr = new Rect(W * 0.5f - 200 * s, H * 0.5f + 60 * s, 400 * s, 54 * s);
                Fill(gr, new Color(0, 0, 0, 0.55f));
                var lst = GS(small, alignment: TextAnchor.MiddleCenter, wordWrap: false);
                GUI.Label(new Rect(gr.x, gr.y + 2 * s, gr.width, 20 * s), "POWER STROKE   press E in the window (let go of Q to cancel)", lst);
                var track = new Rect(gr.x + 12 * s, gr.y + 28 * s, gr.width - 24 * s, 14 * s);
                Fill(track, new Color(0.15f, 0.15f, 0.17f, 0.9f));
                Fill(new Rect(track.x + track.width * StrikeCall.WinLo, track.y, track.width * (StrikeCall.WinHi - StrikeCall.WinLo), track.height), new Color(1f, 0.6f, 0.25f, 0.9f));
                Fill(new Rect(track.x + track.width * (StrikeCall.WinCenter - StrikeCall.PerfectHalf), track.y, track.width * 2f * StrikeCall.PerfectHalf, track.height), FGold);
                Fill(new Rect(track.x + track.width * StrikeCall.Rev - 2 * s, track.y - 4 * s, 4 * s, track.height + 8 * s), Color.white);
            }
            // HUD v1 fight bottom: Power Stroke charges bottom right (short rounded bars; no ammo counter in M1)
            if (Fight.On && StrikeCall.Unlocked && !EngineCore.I.Running)
            {
                var pr = Plate(new Rect(W - 304 * s, 990 * s, 280 * s, 58 * s));
                GUI.Label(new Rect(pr.x + 12 * s, pr.y + 2 * s, pr.width, 20 * s), "POWER STROKE", Txt(15, CSteelHi));
                int cap = StrikeCall.Cap; float gap = 8 * s, bw = (pr.width - 24 * s - gap * (cap - 1)) / cap;
                for (int i = 0; i < cap; i++)
                {
                    var r = new Rect(pr.x + 12 * s + i * (bw + gap), pr.y + 30 * s, bw, 14 * s);
                    Rounded(r, CSteelLo);
                    if (i < StrikeCall.Stored.Count) Rounded(r, CBrass);
                    else if (i == StrikeCall.Stored.Count && StrikeCall.Charge > 0) Rounded(new Rect(r.x, r.y, Mathf.Max(r.height, r.width * StrikeCall.Charge), r.height), A(CBrass, 0.55f));
                }
            }
            // health: bottom left (24..324, 960..1048)
            if (en && (Fight.On || en.hp < Fight.DiverHp || en.Dead))
            {
                bool r1 = Sack.On && !Fight.On; // PLAY-0b: in ring 1 the health bar sits beside the warmth bar; this plate shows only with the gun out (clips)
                if (HudLean.On && Sack.On) { LeanAmmo(en, s); r1 = true; } // UI-TRIM-1 item 9: no box, no cells, no DOWN; a clip icon + the ammo
                var hr = r1 ? default : Plate(new Rect(24 * s, 960 * s, 300 * s, 88 * s));
                if (!r1 && en.Dead) GUI.Label(new Rect(hr.x + 12 * s, hr.y + 6 * s, hr.width - 24 * s, 22 * s), "DOWN", Txt(15, CDanger)); // lean HUD: cells + ammo, no words
                float f = en.hp / Fight.DiverHp;
                int seg = 10; float sg = 4 * s, sw = (hr.width - 24 * s - sg * (seg - 1)) / seg;
                var hc = f > 0.5f ? CBone : f > 0.25f ? CBrass : CDanger;
                for (int i = 0; i < seg && !r1; i++)
                {
                    var r = new Rect(hr.x + 12 * s + i * (sw + sg), hr.y + 40 * s, sw, 16 * s);
                    Fill(r, CSteelLo);
                    float k = Mathf.Clamp01(f * seg - i);
                    if (k > 0) Fill(new Rect(r.x, r.y, r.width * k, r.height), hc);
                }
                if (Fight.On && !en.Dead && !(HudLean.On && Sack.On)) // sys-fight-numbers-v1: the mag (placeholder until the UI ammo work lands)
                    GUI.Label(new Rect(hr.x + 12 * s, hr.y + 60 * s, hr.width - 24 * s, 22 * s), (Fight.Reloading ? "RELOADING" : Fight.Dry ? (Fight.ClipOpen ? "WRENCH  (J: clip)" : "WRENCH") : Fight.Endless ? $"{Fight.Ammo} / inf" : $"{Fight.Ammo} / {Fight.RoundsCarried}") + (Fight.ClipQueue > 0 ? $"  +{Fight.ClipQueue}" : ""),
                        Txt(15, Fight.Reloading || Fight.Dry || Fight.Ammo <= Fight.Mag / 5 ? CDanger : CBone, false, TextAnchor.MiddleRight)); // E3g: mag / rounds carried (clips x clip_rounds); +n = clips crafting
                bool feelHurt = Feel.FeelCore.MuteOld("hurt"); // PLAY-0b (Lead): in ring 1 the feel layer's red vignette replaces the old flash and the hard red frame
                if (!feelHurt && en.HurtAgo < 0.25f) Fill(new Rect(0, 0, W, H), new Color(1f, 0.1f, 0.05f, 0.18f * (1f - en.HurtAgo / 0.25f)));
                if (!feelHurt && !en.Dead && f < 0.5f) // #36: a red screen edge below half health, pulsing faster below a quarter
                {
                    float a = (0.5f - f) * 0.9f * (f < 0.25f ? 0.7f + 0.3f * Mathf.Sin(Time.unscaledTime * 9f) : 1f), e = 40 * s;
                    var rc = new Color(0.8f, 0.05f, 0.03f, a);
                    Fill(new Rect(0, 0, W, e), rc); Fill(new Rect(0, H - e, W, e), rc); Fill(new Rect(0, e, e, H - 2 * e), rc); Fill(new Rect(W - e, e, e, H - 2 * e), rc);
                }
            }
        }

        // UI-TRIM-1 item 9: the ammo at the plate's place, gun out only: a clip icon + "10 / 20" (red when low, dry or reloading)
        void LeanAmmo(Engineer en, float s)
        {
            if (!Fight.On || en.Dead) return;
            bool low = Fight.Reloading || Fight.Dry || Fight.Ammo <= Fight.Mag / 5;
            var c = low ? CDanger : CBone;
            HudLean.ClipIcon(new Rect(24 * s, 1000 * s, 18 * s, 30 * s), c);
            string t = Fight.Reloading ? "…" : Fight.Dry ? "0" : Fight.Endless ? $"{Fight.Ammo} / inf" : $"{Fight.Ammo} / {Fight.RoundsCarried}";
            if (Fight.ClipQueue > 0) t += $"  +{Fight.ClipQueue}";
            Shadowed(new Rect(52 * s, 996 * s, 300 * s, 36 * s), t, Txt(26, c, true));
        }
    }
}
