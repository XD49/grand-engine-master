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
        public FedKind fed = FedKind.Hot;
        public float fedLeftS = 245f;
        public bool heated = true, sheltered = true;
        public string gun = "Rifle";
        public int rounds = 32, magazine = 45, spare = 3;
        [Range(-0.01f, 1f)] public float reload = -0.01f;
        public bool aim = true;
        public int injectors = 2;
        public float injectorWaitS = 38f;
        public string promptKey = "F", promptWord = "take";
        [Range(-0.01f, 1f)] public float promptHold = 0.55f;
        public string message = "too heavy to jump";
        [Tooltip("Off: no item bar and no pack")] public bool pack = true;
        public Inv Inv { get; private set; }

        /// <summary>Nothing given at all</summary>
        public void Nothing()
        {
            life = warmth = climb = reload = promptHold = fedLeftS = injectorWaitS = -1f;
            healing = warming = heated = sheltered = aim = false;
            fed = FedKind.No;
            gun = promptKey = promptWord = message = "";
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
            s.Climb = climb;
            s.Fed = fed;
            s.FedLeftS = fedLeftS;
            s.Heated = heated;
            s.Sheltered = sheltered;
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
        }
    }
}
