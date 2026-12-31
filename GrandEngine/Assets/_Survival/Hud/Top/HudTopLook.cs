using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Hud
{
    // The names of the signs: whoever gives a state and the list in the look meet here
    public static class HudSigns
    {
        public const string Burning = "burning", Frostbite = "frostbite", Wet = "wet", Oiled = "oiled", TooHeavy = "too heavy";
        public const string Heated = "heated", Sheltered = "sheltered", FedHot = "fed hot", FedCold = "fed cold";
        public const string HeadLight = "head light";
        public const string Heater = "heater";
    }

    // UI-TOP-BUILD-1: the top of the screen. Px on a 1920 x 1080 screen. A change here shows at once, in Play too, and stays after Play.
    [CreateAssetMenu(menuName = "GE/Survival/HUD top")]
    public sealed class HudTopLook : ScriptableObject
    {
        [Serializable]
        public sealed class Sign
        {
            [Tooltip("The state's name, as its giver writes it")] public string name;
            [Tooltip("Good stands on the right of the ring, bad on the left")] public bool good;
            [Tooltip("It hurts him now: larger, red, comes with a red light")] public bool hurts;
            public Texture2D plate, picture;
            [Tooltip("It has a line that gets shorter")] public bool timed;
            public bool shown = true;
        }
        [Tooltip("On each side the first of the list stands nearest to the ring")] public List<Sign> signs = new List<Sign>();

        [Header("Places")]
        public Vector2 ringMiddle = new Vector2(960f, 60f);
        public Rect ringAt = new Rect(864f, -24f, 192f, 174f);
        public Vector2 numberMiddle = new Vector2(961f, 61f);
        public int numberPx = 27;
        [Tooltip("From the ring's middle to the first sign")] public float firstSign = 96f;
        public float signTop = 3f, signGap = 3f, signSize = 36f, hurtSize = 45f;
        [Tooltip("The air round a sign's picture")] public float signAir = 14f;
        [Tooltip("The rail: its top, its height, past the last sign, and how near to the ring's middle it goes in behind it")] public float railTop = -9f, railHigh = 18f, railPast = 6f, railIn = 66f;

        [Header("Colours")]
        public Color cold = new Color32(228, 234, 240, 255);
        public Color warm = new Color32(244, 176, 96, 255);
        public Color badTime = new Color32(222, 230, 238, 255);
        // the last minute of a sign that ends at once: red, as the ring on the heater (the Lead 12-31, stand-in)
        public Color endTime = new Color32(240, 60, 44, 255);
        public Color timeStrip = new Color32(8, 8, 8, 217);
        public Color hurtLight = new Color32(238, 88, 70, 230);
        public Color hurtDark = new Color32(14, 14, 14, 255);
        [Tooltip("Tint of all metal, and of signs and number: white as long as the rest of the HUD has no light on it")] public Color metal = Color.white, ink = Color.white;

        [Header("The number and the wind")]
        [Tooltip("The number changes only when the felt temperature is this far from it, degrees")] public float numberHold = 0.7f;
        [Tooltip("Wind in the open from which there are 1, 2, 3, 4 blocks, m/s")] public float[] windSteps = { 0.75f, 3f, 7f, 11f };
        [Tooltip("Under this wind 1, 2, 3, 4 blocks go down one step, m/s: a little under the line above, so it does not flicker. The first is over clear weather's 0.5")] public float[] windOff = { 0.6f, 2.5f, 6.5f, 10.5f };

        [Header("States: on and off (SYS-STATE-1, section 8)")]
        [Range(0f, 1f)] public float wetOn = 0.10f;
        [Range(0f, 1f)] public float wetOff = 0.05f;
        public float heatedOnC = 5f, heatedOffC = 4f;
        [Range(0f, 1f)] public float shelteredOn = 0.50f;
        [Range(0f, 1f)] public float shelteredOff = 0.40f;
        [Tooltip("Frostbite comes at no warmth and goes at this much")] [Range(0f, 1f)] public float frostbiteOff = 0.05f;
        [Tooltip("Burning goes this long after the last hurt, s")] public float burningHoldS = 0.3f;

        [Header("Coming and going, s")]
        public float hurtComesPx = 72f;
        public float hurtRedS = 0.3f, hurtBigS = 0.9f, hurtSmallS = 1.1f;
        public float badComesPx = 54f, badBigS = 0.3f, badSmallS = 0.6f;
        public float goesS = 0.2f, slideS = 0.2f;

        [Header("The wanted line")]
        public float lineFrom = 83f, lineWide = 8f;
        [Tooltip("It covers this many degrees to each side at 0 and at 100")] public float lineLeast = 12f, lineMost = 130f;
        [Tooltip("The line goes its full length in this time, s")] public float lineS = 1f;
        public Rect haloAt = new Rect(510f, 0f, 900f, 560f), haloNoiseAt = new Rect(840f, 0f, 240f, 180f);
        [Tooltip("How bright the world behind is by day and at night, 0 to 1: half clear parts are mixed right for black and for this")] [Range(0.05f, 1f)] public float behindDay = 0.65f;
        [Range(0.05f, 1f)] public float behindNight = 0.2f;

        [Header("Pictures")]
        public Texture2D ring;
        public Texture2D ringGlass, rail, plateLit, markHolds, markHurts, haloBlind, haloNoise, haloRays;
        public Texture2D[] wind = new Texture2D[4], windLee = new Texture2D[4];
        public Shader spriteShader, haloShader;

        /// <summary>Goes up with every change: the top is made again</summary>
        public int Version { get; private set; }
        public void Touch() => Version++;
        void OnValidate() => Touch();
    }
}
