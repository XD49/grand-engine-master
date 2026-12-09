using UnityEngine;

namespace GrandEngine
{
    // v8: the surge strip under the XP strip (resonance, surge odds, spills waiting) and labels over spills.
    public partial class Hud
    {
        void FloorStrip(float x, float y, float w, float s)
        {
            var r = Panel(new Rect(x, y, w, 30 * s));
            var st = GS(small, wordWrap: false, clipping: TextClipping.Overflow);
            if (Surges.Resonant) st.normal.textColor = Color.Lerp(new Color(1f, 0.8f, 0.3f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f));
            int piles = 0; foreach (var p in Spill.All) if (p) piles++;
            string txt = (Surges.Resonant ? $"RESONANCE {Surges.ResonanceLeft:0}s  " : "") + $"Surge {Surges.OneIn(Surges.SurgeNow)}  hits {Surges.SurgeHits + Surges.DeepHits}  SWELL {Surges.Swell:0}" + (piles > 0 ? $"  spills {piles}" : "");
            GUI.Label(new Rect(r.x + 10 * s, r.y + 4 * s, r.width - 20 * s, 22 * s), txt, st);
            if (Surges.Resonant) Fill(new Rect(r.x, r.yMax - 3 * s, r.width * Surges.ResonanceLeft / Surges.ResonanceTime, 3 * s), new Color(1f, 0.75f, 0.25f, 0.9f));
        }

        void PileLabels(float s)
        {
            var cam = Camera.main; if (!cam || Storm.HudBlind) return; // TUNE-1: none in a blizzard
            if (HudLean.On && HudLean.Fighting) return; // UI-TRIM-1 item 10: no spill counts in a fight
            var st = GS(small, alignment: TextAnchor.MiddleCenter, fontStyle: FontStyle.Bold);
            st.normal.textColor = new Color(1f, 0.85f, 0.3f);
            foreach (var p in Spill.All)
            {
                if (!p) continue;
                var v = cam.WorldToScreenPoint(p.transform.position + Vector3.up * 1.2f);
                if (v.z < 0) continue;
                GUI.Label(new Rect(v.x - 40 * s, Screen.height - v.y - 12 * s, 80 * s, 24 * s), $"{p.ore.Count}", st);
            }
        }
    }
}
