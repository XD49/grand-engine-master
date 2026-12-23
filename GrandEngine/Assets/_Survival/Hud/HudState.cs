using UnityEngine;

namespace GE.Survival.Hud
{
    public enum FedKind { No, Cold, Hot }

    // HUD-1: what the one HUD is told, plain values only. Whoever knows a value writes it every frame, in Update; GameHud draws in LateUpdate and then forgets it all.
    // So a value nobody gives is not drawn, and nothing stays on the screen after its giver is gone.
    public sealed class HudState
    {
        public const float None = -1f;

        // ---- life and warmth, 0 to 1 ----
        public float Life = None;
        public float Warmth = None;
        /// <summary>Life, or warmth, goes up now: its sign is lit</summary>
        public bool Healing, Warming;

        // ---- the line beside him, 0 to 1, only while he climbs ----
        public float Climb = None;
        /// <summary>The middle of the line on the screen, px from the bottom left; not given: the look's own place</summary>
        public Vector2? ClimbAt;

        // ---- the state row ----
        public FedKind Fed;
        public float FedLeftS = None;
        public bool Heated, Sheltered;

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
            Life = Warmth = Climb = FedLeftS = Reload = InjectorWaitS = PromptHold = None;
            Healing = Warming = Heated = Sheltered = Aim = MessageLoud = false;
            ClimbAt = null;
            Fed = FedKind.No;
            Gun = PromptKey = PromptWord = Message = null;
            Rounds = Magazine = Spare = Injectors = -1;
        }
    }
}
