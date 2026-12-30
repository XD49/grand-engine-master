using UnityEngine;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Hud
{
    // HUD-1's test scene: values set by hand in the Inspector and given to the HUD each frame, as a scene's own givers will do. Under 0 or empty = not given.
    public sealed class HudBench : MonoBehaviour
    {
        public GameHud hud;
        [Range(-0.01f, 1f)] public float life = 0.62f, warmth = 0.5f, climb = 0.8f;
        public bool healing = true, warming = false;
        [Tooltip("Out of breath")] public bool tired;
        [Header("The top")]
        [Tooltip("Felt temperature, degrees; under -90: not given")] public float felt = -18f;
        [Range(-0.01f, 20f)] public float windMs = 8f;
        [Tooltip("Where the wind comes from: 0 ahead, 90 right")] [Range(-180f, 180f)] public float windFrom = -90f;
        public bool burning, frostbite, wet = true, oiled, tooHeavy, heated = true, sheltered = true, fedHot = true, fedCold;
        public bool headLight;
        public float headLightLeftS = 90f, headLightFullS = 300f;
        [Range(0f, 90f)] public float oilLeftS = 45f;
        public float fedLeftS = 240f, fedFullS = 300f;
        [Range(-0.01f, 1f)] public float wanted = 0.35f;
        public bool lockedOn, blind;
        [Tooltip("Daylight")] [Range(0f, 1f)] public float light = 1f;
        [Header("The rest")]
        public string gun = "Rifle";
        public int rounds = 32, magazine = 45, spare = 3;
        [Range(-0.01f, 1f)] public float reload = -0.01f;
        public bool aim = true;
        public int injectors = 2;
        public float injectorWaitS = 38f;
        public string promptKey = "F", promptWord = "take";
        [Range(-0.01f, 1f)] public float promptHold = 0.55f;
        public string message = "too heavy to jump", fireWords = "";
        [Tooltip("Off: no item bar and no pack")] public bool pack = true;
        public Inv Inv { get; private set; }

        /// <summary>Nothing given at all</summary>
        public void Nothing()
        {
            life = warmth = climb = reload = promptHold = injectorWaitS = windMs = wanted = -1f;
            felt = -100f;
            healing = warming = aim = tired = lockedOn = blind = false;
            burning = frostbite = wet = oiled = tooHeavy = heated = sheltered = fedHot = fedCold = headLight = false;
            gun = promptKey = promptWord = message = fireWords = "";
            rounds = magazine = spare = injectors = -1;
        }
        void Start()
        {
            if (!pack || !hud || !hud.look) return;
            Inv = new Inv(10, 30) { StackOf = _ => 50 };
            for (int i = 0; i < 12; i++) Inv.Add("stick", "stick");
            for (int i = 0; i < 34; i++) Inv.Add("kindling", "kindling");
            for (int i = 0; i < 7; i++) Inv.Add("cobble", "cobble");
            Inv.Selected = 0;
            hud.ShowPack(Inv);
        }
        void Update()
        {
            if (!hud) return;
            var s = hud.State;
            s.Life = life;
            s.Warmth = warmth;
            s.Healing = healing;
            s.Warming = warming;
            s.Rising = warming;
            s.Climb = climb;
            if (tired) s.Tired = true;
            if (tired) s.TiredBack = 0.3f;
            if (felt > -90f) s.Felt = felt;
            s.WindMs = windMs;
            s.WindFromDeg = windFrom;
            if (burning) s.Sign(HudSigns.Burning);
            if (frostbite) s.Sign(HudSigns.Frostbite);
            if (wet) s.Sign(HudSigns.Wet);
            if (oiled) s.Sign(HudSigns.Oiled, oilLeftS, 90f);
            if (tooHeavy) s.Sign(HudSigns.TooHeavy);
            if (heated) s.Sign(HudSigns.Heated);
            if (sheltered) s.Sign(HudSigns.Sheltered);
            if (fedHot) s.Sign(HudSigns.FedHot, fedLeftS, fedFullS);
            if (fedCold) s.Sign(HudSigns.FedCold, fedLeftS, fedFullS);
            if (headLight) s.Sign(HudSigns.HeadLight, headLightLeftS, headLightFullS);
            s.Light = light;
            s.Wanted = wanted;
            s.LockedOn = lockedOn;
            s.Blind = blind;
            s.Gun = gun;
            s.Rounds = rounds;
            s.Magazine = magazine;
            s.Spare = spare;
            s.Reload = reload;
            s.Aim = aim;
            s.Injectors = injectors;
            s.InjectorWaitS = injectorWaitS;
            s.PromptKey = promptKey;
            s.PromptWord = promptWord;
            s.PromptHold = promptHold;
            s.Message = message;
            s.FireWords = fireWords;
        }
    }
}
