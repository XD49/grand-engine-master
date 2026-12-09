using UnityEngine;

namespace GrandEngine
{
    // INV-1: the sack on screen as slots (an icon or a colour chip, a short label, the count), no sentence. Under ring1_inv_slots
    // SackView draws this row where "SACK 7/10" was; empty slots are dark, a full sack gets an ember rim on its last slot.
    public partial class Hud
    {
        static GUIStyle sackNum, sackLab;
        public static void SackRow(float x, float y, float s)
        {
            var stacks = Pack.Stacks(); int used = Pack.SlotStacks, slots = Inv1.Slots;
            float w = 34f * s, gap = 4f * s;
            if (sackNum == null) { sackNum = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerRight, fontStyle = FontStyle.Bold }; sackLab = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft }; }
            sackNum.fontSize = Mathf.RoundToInt(13 * s); sackLab.fontSize = Mathf.RoundToInt(9 * s);
            int n = Mathf.Max(slots, used);
            for (int i = 0; i < n; i++)
            {
                var r = new Rect(x + i * (w + gap), y, w, w);
                Fill(r, new Color(0.05f, 0.05f, 0.06f, 0.75f));
                if (i >= used || i >= stacks.Count) continue;
                var st = stacks[i]; var icon = Item.IsBuilding(st.id) ? Icon((BKind)st.id) : null;
                var inner = new Rect(r.x + 3 * s, r.y + 3 * s, r.width - 6 * s, r.height - 6 * s);
                if (icon) GUI.DrawTexture(inner, icon, ScaleMode.ScaleToFit);
                else { Fill(new Rect(inner.x, inner.y, inner.width, inner.height * 0.45f), Item.ColorOf(st.id)); sackLab.normal.textColor = new Color(0.85f, 0.85f, 0.8f); GUI.Label(new Rect(inner.x, inner.y + inner.height * 0.42f, inner.width + 4 * s, inner.height * 0.5f), ItemLabel(st.id), sackLab); }
                sackNum.normal.textColor = Color.black; GUI.Label(new Rect(r.x + 1, r.y + 1, r.width - 2 * s, r.height - 1 * s), Num(st.n), sackNum);
                sackNum.normal.textColor = Color.white; GUI.Label(new Rect(r.x, r.y, r.width - 2 * s, r.height - 1 * s), Num(st.n), sackNum);
                if (i >= slots) Fill(new Rect(r.x, r.yMax - 2 * s, r.width, 2 * s), new Color(1f, 0.32f, 0.12f)); // past the limit (an old save)
            }
            if (used >= slots) Fill(new Rect(x + (slots - 1) * (w + gap), y - 3 * s, w, 2 * s), new Color(1f, 0.32f, 0.12f)); // full
        }
    }
}
