using UnityEngine;

namespace GrandEngine
{
    // v8-night: slag on the HUD. A strip under the XP strip, and timers over puddles that are about to wake.
    public partial class Hud
    {
        void SlagStrip(float x, float y, float w, float s)
        {
            var f = SlagField.I;
            if (!f || (f.puddles.Count == 0 && f.walkers.Count == 0)) return;
            var r = Panel(new Rect(x, y, w, 30 * s));
            float soon = f.SoonestWake();
            int jam = f.Jamming();
            var st = new GUIStyle(small) { wordWrap = false, clipping = TextClipping.Overflow };
            bool hot = f.walkers.Count > 0 || soon < SlagTune.WarnAt;
            if (hot) st.normal.textColor = Color.Lerp(new Color(1f, 0.45f, 0.25f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f));
            string txt = $"Slag {f.puddles.Count}" + (f.puddles.Count > 0 ? $" (next wakes {soon:0}s)" : "")
                + (f.walkers.Count > 0 ? $"   Slagborn {f.walkers.Count}" + (jam > 0 ? $", {jam} jamming" : "") : "");
            GUI.Label(new Rect(r.x + 10 * s, r.y + 4 * s, r.width - 20 * s, 22 * s), txt, st);
        }

        void SlagLabels(float s)
        {
            var f = SlagField.I; var cam = Camera.main;
            if (!f || !cam) return;
            var st = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            foreach (var p in f.puddles)
            {
                if (p.Left > SlagTune.WarnAt) continue;
                var v = cam.WorldToScreenPoint(p.transform.position + Vector3.up * 0.8f);
                if (v.z < 0) continue;
                st.normal.textColor = new Color(1f, 0.45f, 0.25f);
                GUI.Label(new Rect(v.x - 30 * s, Screen.height - v.y - 12 * s, 60 * s, 24 * s), $"{p.Left:0}s", st);
            }
            var en = Engineer.I;
            if (en && en.SlagHold > 0)
            {
                var v = cam.WorldToScreenPoint(en.transform.position + Vector3.up * 2.4f);
                if (v.z > 0) Bar(new Rect(v.x - 30 * s, Screen.height - v.y, 60 * s, 6 * s), en.SlagHold, new Color(1f, 0.55f, 0.2f));
            }
        }
    }
}
