using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Hud
{
    // HUD-1: what the one HUD is told, plain values only. Whoever knows a value writes it every frame, in Update; GameHud draws in LateUpdate and then forgets it all.
    // So a value nobody gives is not drawn, and nothing stays on the screen after its giver is gone.
    public sealed class HudState
    {
        public const float None = -1f;

        // ---- life and warmth, 0 to 1 ----
        public float Life = None;
        public float Warmth = None;
        /// <summary>Life, or warmth, goes up now: its sign is lit</summary>
        public bool Healing, Rising;
        /// <summary>A fire warms him: its light is on the metal</summary>
        public bool Warming;

        // ---- the glass beside him, 0 to 1: while he climbs, and on the ground when it is not full ----
        public float Climb = None;
        /// <summary>The middle of the line on the screen, px from the bottom left; not given: the look's own place</summary>
        public Vector2? ClimbAt;
        /// <summary>Out of breath, and where the breath is back; not told: the glass warns when it is low</summary>
        public bool? Tired;
        public float TiredBack = None;

        // ---- the ring: what he feels, degrees; the wind in the open, and where it comes from: 0 ahead of the camera, 90 its right ----
        public float? Felt;
        public float WindMs = None, WindFromDeg;
        /// <summary>PLAY-FIX-1 (4): the wind where he stands (shelter counted), m/s; shown under the ring in knots. Not given: no number</summary>
        public float WindHereMs = None;
        /// <summary>Daylight, 0 to 1; not given: day</summary>
        public float Light = None;

        // ---- the states he is in, by the names in HudSigns; the look says which are drawn, where and how ----
        public struct SignNow
        {
            public string Name;
            public float LeftS, FullS;
            /// <summary>Its time is about to end: its line is red</summary>
            public bool Ending;
        }
        public readonly List<SignNow> Signs = new List<SignNow>();
        public void Sign(string name, float leftS = None, float fullS = None, bool ending = false) => Signs.Add(new SignNow { Name = name, LeftS = leftS, FullS = fullS, Ending = ending });

        // ---- the Watcher: how much he is wanted, 0 to 1; its light is on him; it is blind ----
        public float Wanted = None;
        public bool LockedOn, Blind;

        // ---- the gun, no name: he holds none ----
        public string Gun;
        public int Rounds = -1, Magazine = -1, Spare = -1;
        /// <summary>How much of the reload is done, 0 to 1</summary>
        public float Reload = None;
        public bool Aim;

        // ---- injectors, under 0: not drawn ----
        public int Injectors = -1;
        public float InjectorWaitS = None;

        // ---- the one prompt ----
        public string PromptKey, PromptWord;
        /// <summary>How much of a held key is done, 0 to 1; under 0: a tap</summary>
        public float PromptHold = None;
        /// <summary>The thing it is about, on the screen, px from the bottom left; not given: the look's own place</summary>
        public Vector2? PromptAt;

        // ---- the words of a fire he looks at, and where they start on the screen, px from the bottom left ----
        public string FireWords;
        public Vector2? FireWordsAt;

        // ---- PACK-WINDOW-1: the mode sign's word (WORK / FIGHT); null: not drawn ----
        public string Mode;

        // ---- the one line of words ----
        public string Message;
        /// <summary>It warns (over the weight limit)</summary>
        public bool MessageLoud;

        // ---- for whoever fills it ----
        /// <summary>"F  take stick" as a prompt: the key is what stands before the first two spaces</summary>
        public void Prompt(string line, float hold = None)
        {
            if (string.IsNullOrEmpty(line)) return;
            int gap = line.IndexOf("  ", System.StringComparison.Ordinal);
            bool key = gap == 1;
            PromptKey = key ? line.Substring(0, 1) : null;
            PromptWord = key ? line.Substring(gap).Trim() : line.Trim();
            PromptHold = hold;
        }

        public void Clear()
        {
            WindHereMs = Life = Warmth = Climb = TiredBack = WindMs = Light = Wanted = Reload = InjectorWaitS = PromptHold = None;
            Healing = Rising = Warming = LockedOn = Blind = Aim = MessageLoud = false;
            Felt = null;
            Tired = null;
            Signs.Clear();
            ClimbAt = PromptAt = FireWordsAt = null;
            Gun = PromptKey = PromptWord = Message = FireWords = Mode = null;
            Rounds = Magazine = Spare = Injectors = -1;
        }
    }
}
