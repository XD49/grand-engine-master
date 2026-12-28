using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene
{
    // TOOLBAR (Lead 12-13, agreed with Coder 4): seven fixed slots on keys 1-7: 1 axe, 2 shovel, 3 pick, 4 level, 5 matches,
    // 6 kindling, 7 sticks. The same key again puts the slot away (empty hands). A scene calls SetKit(ids) and SetCount(id, n);
    // the matches count is the wood rig's own (one number: SetCount("matches", n) writes it there). With the matches in the hands a
    // click strikes one (C still does). It adds itself to any scene with a OneRig (no wood rig: no matches slot), and acts on its keys only: checks that pick
    // tools through Dig2Rig.SelectTool are followed, never fought.
    public sealed class ToolBar : MonoBehaviour
    {
        public readonly ToolBarState State = new ToolBarState();
        public bool InputOn = true;
        public bool Shown = true;
        public static ToolBar I { get; private set; }

        OneRig one; WoodFireRig wood; Dig2Rig dig; bool kitSet, woodLooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; AddIfOne(); }
        static void Loaded(Scene s, LoadSceneMode m) => AddIfOne();
        static void AddIfOne()
        {
            var o = FindAnyObjectByType<OneRig>(); if (!o || o.GetComponent<ToolBar>()) return;
            o.gameObject.AddComponent<ToolBar>();
        }

        void OnEnable() { I = this; }
        void OnDisable() { if (dig) dig.OwnDigitKeys = true; if (I == this) I = null; }

        public void SetKit(IEnumerable<string> ids) { State.SetKit(ids); kitSet = true; Apply(); }
        public void SetCount(string id, int n)
        {
            if (id == "matches" && Find() && wood) wood.Matches = Mathf.Max(0, n);
            State.SetCount(id, n); Apply();
        }
        public void Press(int slot) { State.Press(slot); Apply(); }

        bool Find()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!woodLooked) { wood = FindAnyObjectByType<WoodFireRig>(); woodLooked = one; } // looked for once the scene is up (no search every frame)
            if (!dig && one) dig = one.Dig;
            return one && dig;
        }

        static int SlotOfTool(Dig2Tool t) => t == Dig2Tool.Axe ? 0 : t == Dig2Tool.Shovel ? 1 : t == Dig2Tool.Pick ? 2 : t == Dig2Tool.Level ? 3 : ToolBarState.None;
        static Dig2Tool ToolOfSlot(int s) => s == 0 ? Dig2Tool.Axe : s == 1 ? Dig2Tool.Shovel : s == 2 ? Dig2Tool.Pick : Dig2Tool.Level;

        // the hands: a tool slot takes the dig rig's tool out; any other slot (or none) puts it away
        void Apply()
        {
            if (!Find()) return;
            int s = State.Selected;
            if (ToolBarState.IsTool(s)) { dig.Away = false; if (dig.Tool != ToolOfSlot(s)) dig.SelectTool(ToolOfSlot(s)); }
            else dig.Away = true;
        }

        void Update()
        {
            if (!Find()) return;
            dig.OwnDigitKeys = false;
            if (wood) State.SetCount("matches", wood.Matches);
            else if (!kitSet && State.Has("matches")) { State.SetKit(new[] { "axe", "shovel", "pick", "level" }); kitSet = true; }
            // a check (or another rig) picked a tool through the dig rig: the bar shows it
            if (!dig.Away) { int s = SlotOfTool(dig.Tool); if (s != State.Selected && State.Has(s)) State.Show(s); }
            if (!InputOn) return;
            var kb = Keyboard.current; if (kb == null) return;
            int key = kb.digit1Key.wasPressedThisFrame ? 0 : kb.digit2Key.wasPressedThisFrame ? 1 : kb.digit3Key.wasPressedThisFrame ? 2 : kb.digit4Key.wasPressedThisFrame ? 3
                : kb.digit5Key.wasPressedThisFrame ? 4 : kb.digit6Key.wasPressedThisFrame ? 5 : kb.digit7Key.wasPressedThisFrame ? 6 : ToolBarState.None;
            if (key != ToolBarState.None) Press(key);
            var ms = Mouse.current;
            if (State.SelectedId == "matches" && wood && ms != null && ms.leftButton.wasPressedThisFrame && GE.Survival.Core.CursorGate.Locked) wood.Strike();
        }

        // ---- drawing: seven small boxes along the bottom, the number, a short name, the count; the slot in the hands lit ----
        static readonly string[] Short = { "axe", "shovel", "pick", "level", "match", "kindl.", "sticks" };
        GUIStyle num, name, cnt;
        void OnGUI()
        {
            if (!Shown || Event.current.type != EventType.Repaint) return;
            if (num == null)
            {
                num = new GUIStyle(GUI.skin.label) { fontSize = 11, alignment = TextAnchor.UpperLeft };
                name = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
                cnt = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.LowerRight, fontStyle = FontStyle.Bold };
            }
            const float w = 54f, h = 40f, gap = 4f;
            float x0 = Screen.width * 0.5f - (ToolBarState.Count * (w + gap) - gap) * 0.5f, y = Screen.height - h - 40f; // over the wood rig's help line at the bottom
            var old = GUI.color;
            for (int i = 0; i < ToolBarState.Count; i++)
            {
                var r = new Rect(x0 + i * (w + gap), y, w, h);
                bool has = State.Has(i), sel = State.Selected == i, empty = ToolBarState.IsCounted(i) && State.CountOf(i) == 0;
                float a = !has ? 0.18f : empty ? 0.45f : 1f;
                GUI.color = sel ? new Color(1f, 0.72f, 0.35f, 0.55f) : new Color(0f, 0f, 0f, 0.35f * a);
                GUI.DrawTexture(r, Texture2D.whiteTexture);
                var tc = new Color(0.9f, 0.92f, 0.94f, a);
                GUI.color = Color.white; num.normal.textColor = tc; name.normal.textColor = tc; cnt.normal.textColor = tc;
                GUI.Label(new Rect(r.x + 3f, r.y + 1f, 14f, 14f), (i + 1).ToString(), num);
                if (has) GUI.Label(r, Short[i], name);
                if (has && ToolBarState.IsCounted(i)) GUI.Label(new Rect(r.x, r.y, r.width - 3f, r.height - 1f), State.CountOf(i).ToString(), cnt);
            }
            GUI.color = old;
        }
    }
}
