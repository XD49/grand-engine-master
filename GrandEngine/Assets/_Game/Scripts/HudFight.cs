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
            var st = new GUIStyle(small) { wordWrap = false, clipping = TextClipping.Overflow };
            float a = Fight.Attention / 100f;
            string raid = Fight.Breaching ? "raids paused (breach)"
                : Fight.T < Fight.RaidQuietUntil ? $"raids paused {Fight.RaidQuietUntil - Fight.T:0}s"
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
                : $"Sides open {Fight.OpenCount}/4";
            var st2 = new GUIStyle(st);
            if (Fight.CanBreach) st2.normal.textColor = FGold;
            GUI.Label(new Rect(r.x + 10 * s, r.y + 28 * s, r.width - 20 * s, 22 * s), br, st2);
        }

        void FightHud(float s, float W, float H)
        {
            var cam = Camera.main; var en = Engineer.I;
            // banner: raid warning or breach status
            string banner = null; Color bc = FRed; int side = -1;
            if (Fight.Breaching)
            {
                side = Fight.BreachSide; bc = FGold;
                banner = Fight.BreachT < 0 ? $"BREACH in {-Fight.BreachT:0}s   the {Fight.SideName(side)} side"
                    : $"BREACH   wave {Fight.BreachWave}/3   {Gleaner.CountBreach()} left   stay up!";
            }
            else
            {
                int raiders = 0; foreach (var g in Gleaner.All) if (g && !g.fleeing && !g.hunter) raiders++; // #36: the hunter's name stays off the banner until the director picks it
                if (raiders > 0) { banner = $"RAID!   {raiders} Siphons out of the Cold Smoke, {Fight.SideName(Fight.RaidSide)} side"; side = Fight.RaidSide; }
            }
            if (banner != null)
            {
                var bst = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter };
                bst.normal.textColor = Color.Lerp(bc, Color.white, 0.25f + 0.25f * Mathf.Sin(Time.unscaledTime * 5f));
                var br = new Rect(W * 0.5f - 330 * s, 16 * s, 660 * s, 36 * s);
                Fill(br, new Color(0, 0, 0, 0.5f));
                GUI.Label(br, banner, bst);
            }
            // edge arrow toward that side
            var hole = Fight.Breaching ? null : Fight.Hole; // wall v3: the arrow points at the break-in hole
            if ((side >= 0 || hole != null) && cam)
            {
                var wp = hole != null ? hole.Centre + Vector3.up * 2f : Fight.Out(side) * (EngineCore.Half + 14f);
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
                var ast = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter };
                ast.normal.textColor = Fight.Breaching ? FGold : FRed;
                string tag = Fight.Breaching ? "BREACH" : hole != null ? "BREAK-IN" : "RAID";
                float bw = hole != null && !Fight.Breaching ? 70 * s : 52 * s;
                if (hole != null && !off) p.y -= 40 * s; // on screen: sit above the hole
                Fill(new Rect(p.x - bw, p.y - 16 * s, bw * 2, 32 * s), new Color(0, 0, 0, 0.5f));
                GUI.Label(new Rect(p.x - bw, p.y - 16 * s, bw * 2, 32 * s), tag, ast);
            }
            // markers over Gleaners
            if (cam)
            {
                var gst = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false };
                foreach (var g in Gleaner.All)
                {
                    if (!g) continue;
                    var v = cam.WorldToScreenPoint(g.transform.position + Vector3.up * (g.brute ? 2.6f : g.hunter ? 1.3f : 1.7f));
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
                            Fill(new Rect(q.x - 9 * s, q.y - 9 * s, 18 * s, 18 * s), new Color(0, 0, 0, 0.55f));
                            Fill(new Rect(q.x - 5 * s, q.y - 5 * s, 10 * s, 10 * s), g.Pouncing ? new Color(1f, 0.75f, 0.4f) : FRed);
                            continue;
                        }
                    }
                    if (v.z < 0) continue;
                    gst.normal.textColor = g.fleeing ? FGold : FRed;
                    string t = g.loot.Count > 0 ? $"! {g.loot.Count}" : "!";
                    GUI.Label(new Rect(v.x - 40 * s, H - v.y - 12 * s, 80 * s, 24 * s), t, gst);
                    if (g.hp < g.MaxHp) Bar(new Rect(v.x - 18 * s, H - v.y + 10 * s, 36 * s, 4 * s), g.hp / g.MaxHp, FRed);
                }
            }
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
                var lst = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
                GUI.Label(new Rect(gr.x, gr.y + 2 * s, gr.width, 20 * s), "POWER STROKE   press E in the window (let go of Q to cancel)", lst);
                var track = new Rect(gr.x + 12 * s, gr.y + 28 * s, gr.width - 24 * s, 14 * s);
                Fill(track, new Color(0.15f, 0.15f, 0.17f, 0.9f));
                Fill(new Rect(track.x + track.width * StrikeCall.WinLo, track.y, track.width * (StrikeCall.WinHi - StrikeCall.WinLo), track.height), new Color(1f, 0.6f, 0.25f, 0.9f));
                Fill(new Rect(track.x + track.width * (StrikeCall.WinCenter - StrikeCall.PerfectHalf), track.y, track.width * 2f * StrikeCall.PerfectHalf, track.height), FGold);
                Fill(new Rect(track.x + track.width * StrikeCall.Rev - 2 * s, track.y - 4 * s, 4 * s, track.height + 8 * s), Color.white);
            }
            // health
            if (en && (Fight.On || en.hp < Fight.DiverHp || en.Dead))
            {
                var hr = new Rect(W * 0.5f - 160 * s, H - 150 * s, 320 * s, 40 * s);
                Fill(hr, new Color(0, 0, 0, 0.45f));
                var hst = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
                string ht = en.Dead ? "DOWN   the pod is on its way" : $"HEALTH {en.hp:0}   carry {en.carry.Count}";
                GUI.Label(new Rect(hr.x, hr.y + 2 * s, hr.width, 20 * s), ht, hst);
                float f = en.hp / Fight.DiverHp;
                Bar(new Rect(hr.x + 10 * s, hr.y + 25 * s, hr.width - 20 * s, 8 * s), f, f > 0.5f ? new Color(0.45f, 0.9f, 0.5f) : f > 0.25f ? new Color(1f, 0.75f, 0.3f) : FRed);
                if (en.HurtAgo < 0.25f) Fill(new Rect(0, 0, W, H), new Color(1f, 0.1f, 0.05f, 0.18f * (1f - en.HurtAgo / 0.25f)));
                if (!en.Dead && f < 0.5f) // #36: a red screen edge below half health, pulsing faster below a quarter
                {
                    float a = (0.5f - f) * 0.9f * (f < 0.25f ? 0.7f + 0.3f * Mathf.Sin(Time.unscaledTime * 9f) : 1f), e = 40 * s;
                    var rc = new Color(0.8f, 0.05f, 0.03f, a);
                    Fill(new Rect(0, 0, W, e), rc); Fill(new Rect(0, H - e, W, e), rc); Fill(new Rect(0, e, e, H - 2 * e), rc); Fill(new Rect(W - e, e, e, H - 2 * e), rc);
                }
            }
        }
    }
}
