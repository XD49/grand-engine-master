using UnityEngine;

namespace GrandEngine
{
    // UI - Tutorial lines build sheet v01: the three slots for the COLD steps (Tutorial / TutorialCold), px at 2048x960.
    //   Title      the flash slot (1024,282), 48 px bold, ice / frost white; fade 0.2 in, 2.5 hold, 0.4 out. The first cold / freeze
    //              title IS that flash: the ENGINE STALLED / FROZEN flash never shows with it.
    //   Objective  top left (tick 20,40-24,62, line at x 36, y 51), 26 px bold #ECECEC, no bar, no number; it replaces Stage + bar.
    //              Fades in 0.3 s as the title starts to fade; when done the tick flashes amber 0.6 s, then 0.3 s out.
    //   Hint pill  bottom centre (1024,772), text width + 36 x 40 at y 752-792, 24 px bone on the panel; hidden under a key prompt.
    // View only.
    public partial class Hud
    {
        public static bool TitleUp, PromptUp;
        const float TitleS = 3.1f, TitleIn = 0.2f, TitleOut = 0.4f;
        // the step title now in the flash slot: C4's title has the same words as the ENGINE FROZEN flash, so a title is known by
        // where it came from (TakeTitle / a HUD shot), not by its text
        static string stepTitle;
        static bool IsStepTitle(string t) => t != null && t == stepTitle;
        string coldObj = ""; float coldObjA, coldDoneT = -1f;

        void TutLinesUpdate(float dt)
        {
            if (Tutorial.TakeTitle(out var t, out var c)) { flash = t; flashColor = c; flashT = TitleS; stepTitle = t; }
            if (flashT <= 0f || flash != stepTitle) stepTitle = null; // over, or another flash took the slot
            TitleUp = flashT > 0f && IsStepTitle(flash);
            string want = RevScreen.On ? "" : HudShot.On && HudShot.ColdLine != null ? HudShot.ColdLine : Tutorial.ColdLine; // + HUD shots
            bool titleHold = TitleUp && flashT > TitleOut && !(HudShot.On && HudShot.ColdLine != null); // the objective starts as the title begins to fade
            if (want != "" && !titleHold)
            {
                if (coldObj != want) { coldObj = want; coldObjA = 0f; }
                coldDoneT = -1f; coldObjA = Mathf.MoveTowards(coldObjA, 1f, dt / 0.3f);
            }
            else if (coldObj != "")
            {
                if (want == "" && !RevScreen.On && coldObjA > 0f) // done: the tick flashes amber 0.6 s, then 0.3 s out (Stage returns)
                {
                    if (coldDoneT < 0f) coldDoneT = 0f;
                    coldDoneT += dt;
                    if (coldDoneT > 0.6f) coldObjA = Mathf.MoveTowards(coldObjA, 0f, dt / 0.3f);
                    if (coldObjA <= 0f) { coldObj = ""; coldDoneT = -1f; }
                }
                else { coldObj = ""; coldObjA = 0f; coldDoneT = -1f; } // under a new title or the rev view
            }
        }
        // the cold objective now (null = none); tick = the done flash
        string ColdObjective(out float a, out bool tick)
        {
            a = coldObjA; tick = coldDoneT >= 0f && coldDoneT <= 0.6f && Mathf.Repeat(coldDoneT, 0.2f) < 0.1f;
            return coldObj != "" && coldObjA > 0f ? coldObj : null;
        }

        // the bottom-centre hint pill (C2, C3, "Make clips from bars")
        void TutHintPill(float W, float H)
        {
            bool shot = HudShot.On && HudShot.Pill != null; // HUD shots: a forced pill
            string t = shot ? HudShot.Pill : Tutorial.HintNow;
            if (string.IsNullOrEmpty(t) || !shot && !Tutorial.IsPill(Tutorial.HintId) || PromptUp || TitleUp || RevScreen.On || WindowOpen) return;
            float k = H / 960f, a = shot ? 1f : Tutorial.HintAlpha;
            var st = T9(24, A(CCellFull, a), false, TextAnchor.MiddleCenter);
            float tw = st.CalcSize(new GUIContent(t)).x;
            var r = new Rect(W / 2f - tw / 2f - 18f * k, 752f * k, tw + 36f * k, 40f * k);
            Fill(r, A(CPanel, CPanel.a * a));
            GUI.Label(r, t, st);
        }
    }
}
