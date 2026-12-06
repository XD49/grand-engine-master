using UnityEngine;

namespace GrandEngine
{
    // #25 (reports/Sound - Test switch list.md): in-game A/B switches so the director can compare by ear.
    //   F8  Sound set: Recorded (A, today) / Engine (B, Resources/Sfx_engine): bell, bonus-2/3, fail; gun, hit, die, pick.
    //   F7  Mix: old / new. New = Sound's loudness ladder as dB offsets per group (knobs snd_new_*_db), factory ducked in a fight.
    // Both are remembered between sessions (PlayerPrefs), shown on screen for 2 s, logged in telemetry. No scene reload.
    public class SoundSet : MonoBehaviour
    {
        public enum Grp { Engine, Combat, Factory, UI }
        const string KeySet = "snd_set_b", KeyMix = "snd_mix_new";
        public static bool B { get; private set; }
        public static bool NewMix { get; private set; }
        public static float EngineGain = 1f; // read on the audio thread (EngineVoice), so cached here
        public static float CatchGain = 1f, MasterGain = 1f, StrikeGain = 1f; // round 2: the catch burst, the master lift, the strike boom
        static readonly float[] gain = { 1f, 1f, 1f, 1f };
        static SoundSet I;
        float showT; string showS; bool logged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I) return;
            var go = new GameObject("SoundSet"); DontDestroyOnLoad(go);
            I = go.AddComponent<SoundSet>();
            // Build A player: the director's picks are the defaults (set B: gun B, Kindler death B, the hit clips; the approved
            // loudness rule = the new mix); the first-run wipe clears any old switch, and F7/F8 need -dev. Editor: A and old, as before.
            int def = BuildStamp.IsBuild ? 1 : 0;
            B = PlayerPrefs.GetInt(KeySet, def) == 1;
            NewMix = PlayerPrefs.GetInt(KeyMix, def) == 1;
            Recalc();
        }

        public static float Gain(Grp g) => gain[(int)g];
        // Set B clips are already mixed to Sound's ladder (README volumes), so the new-mix offsets don't stack on them;
        // only the fight duck of the factory group applies.
        // Sound's measured offsets (reports/Sound - loudness offsets.md): B's combat and factory clips sit under the ladder, so they rise.
        public static float GainB(Grp g) => !NewMix ? 1f
            : g == Grp.Factory ? Db("snd_b_factory_db", 8.5f) * (Fight.On || Fight.RaidLive ? Db("snd_fight_duck_db", -8f) : 1f)
            : g == Grp.Combat ? Db("snd_b_combat_db", 5.7f) : 1f;
        // Round 2: set B has no clip for chip, place, craft or bar, so those set-A cues still play in B; they get B's extra lift too.
        public static float GainOld(Grp g) => B && NewMix && g == Grp.Factory ? Db("snd_b_factory_old_db", 5.3f) : 1f;

        // Round 3: the strike boom is one clip for both sets; B's strike sits 4 dB under A's.
        public static float StrikeB => B && NewMix ? Db("snd_b_strike_db", -4f) : 1f;

        static float Db(string knob, float def) => Mathf.Pow(10f, Knobs.Get(knob, def) / 20f);
        // Offsets from today's levels, worked out from the cue volumes in Sfx.cs against ignition (0.8 = 0 dB):
        // gun 1.0 (+2) -> -8 is -10 dB; place 0.6 (-2.5) -> -18 is -15.5; research 0.7 (-1) -> -14 is -13. Engine stays.
        static void Recalc()
        {
            bool fight = Fight.On || Fight.RaidLive;
            gain[(int)Grp.Engine] = NewMix ? Db("snd_new_engine_db", 3.4f) : 1f;
            gain[(int)Grp.Combat] = NewMix ? Db("snd_new_combat_db", -3.7f) : 1f;
            gain[(int)Grp.Factory] = NewMix ? Db("snd_new_factory_db", -6.3f) * (fight ? Db("snd_fight_duck_db", -8f) : 1f) : 1f;
            gain[(int)Grp.UI] = NewMix ? Db("snd_new_ui_db", -13f) : 1f;
            EngineGain = NewMix ? Db("snd_new_engine_run_db", -10.3f) : 1f;
            CatchGain = NewMix ? Db("snd_new_catch_db", 3.4f) : 1f;
            StrikeGain = NewMix ? Db("snd_new_strike_db", 5.2f) : 1f;
            MasterGain = NewMix ? Db("snd_master_db", 3f) : 1f; // the running/idle voice only; ignition, shift and strike cues stay at snd_new_engine_db
        }

        public static void Toggle(bool set)
        {
            if (set) { B = !B; PlayerPrefs.SetInt(KeySet, B ? 1 : 0); }
            else { NewMix = !NewMix; PlayerPrefs.SetInt(KeyMix, NewMix ? 1 : 0); }
            PlayerPrefs.Save();
            Recalc();
            if (I) { I.showT = 2f; I.showS = set ? "Sound set: " + (B ? "Engine (B)" : "Recorded (A)") : "Mix: " + (NewMix ? "new" : "old"); }
            Telemetry.Log("sound_set", "set", B ? "B" : "A", "mix", NewMix ? "new" : "old");
        }

        void Update()
        {
            if (!logged && !string.IsNullOrEmpty(Telemetry.PathNow)) { logged = true; Telemetry.Log("sound_set", "set", B ? "B" : "A", "mix", NewMix ? "new" : "old"); }
            if (!Hud.Typing)
            {
                if (In.Down(K.SoundSet)) Toggle(true);
                if (In.Down(K.SoundMix)) Toggle(false);
            }
            Recalc();
            showT -= Time.unscaledDeltaTime;
        }

        void OnGUI()
        {
            if (showT <= 0f || string.IsNullOrEmpty(showS)) return;
            float s = Screen.height / 1080f * 1.4f;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(22 * s), fontStyle = FontStyle.Bold };
            st.normal.textColor = new Color(1f, 0.85f, 0.4f, Mathf.Clamp01(showT * 2f));
            var r = new Rect(Screen.width * 0.5f - 260 * s, Screen.height * 0.22f, 520 * s, 44 * s);
            var old = GUI.color; GUI.color = new Color(0, 0, 0, 0.55f * Mathf.Clamp01(showT * 2f)); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = old;
            GUI.Label(r, showS, st);
        }
    }
}
