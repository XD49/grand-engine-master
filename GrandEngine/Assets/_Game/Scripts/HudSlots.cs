using UnityEngine;

namespace GrandEngine
{
    // v8 casino: the floor strip under the XP strip (hot floor, jackpot odds, piles waiting) and labels over piles.
    public partial class Hud
    {
        void FloorStrip(float x, float y, float w, float s)
        {
            var r = Panel(new Rect(x, y, w, 30 * s));
            var st = new GUIStyle(small) { wordWrap = false, clipping = TextClipping.Overflow };
            if (Slots.Hot) st.normal.textColor = Color.Lerp(new Color(1f, 0.8f, 0.3f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f));
            int piles = 0; foreach (var p in JackpotPile.All) if (p) piles++;
            string txt = (Slots.Hot ? $"HOT {Slots.HotLeft:0}s  " : "") + $"Jackpot {Slots.OneIn(Slots.JackpotNow)}  hits {Slots.Jackpots + Slots.Grands}  POT {Slots.Pot:0}" + (piles > 0 ? $"  scoop {piles}" : "");
            GUI.Label(new Rect(r.x + 10 * s, r.y + 4 * s, r.width - 20 * s, 22 * s), txt, st);
            if (Slots.Hot) Fill(new Rect(r.x, r.yMax - 3 * s, r.width * Slots.HotLeft / Slots.HotTime, 3 * s), new Color(1f, 0.75f, 0.25f, 0.9f));
        }

        void PileLabels(float s)
        {
            var cam = Camera.main; if (!cam) return;
            var st = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            st.normal.textColor = new Color(1f, 0.85f, 0.3f);
            foreach (var p in JackpotPile.All)
            {
                if (!p) continue;
                var v = cam.WorldToScreenPoint(p.transform.position + Vector3.up * 1.2f);
                if (v.z < 0) continue;
                GUI.Label(new Rect(v.x - 40 * s, Screen.height - v.y - 12 * s, 80 * s, 24 * s), $"{p.ore.Count}", st);
            }
        }
    }
}
