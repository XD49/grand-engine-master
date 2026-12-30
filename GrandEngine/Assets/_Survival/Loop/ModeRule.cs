namespace GE.Survival.Loop
{
    // MODES-1: work mode and weapon mode, and the time the change takes. Plain rules: no scene, no keys, no clock of their own.
    public sealed class ModeRule
    {
        /// <summary>Weapon mode, from the moment he asks for it</summary>
        public bool Weapon { get; private set; }
        /// <summary>Seconds left in which he can neither shoot nor use the bar</summary>
        public float LeftS { get; private set; }
        public bool Changing => LeftS > 0f;
        /// <summary>The place of the bar that comes back to his hand in work mode; -1: none</summary>
        public int Place { get; private set; } = -1;

        /// <summary>Weapon mode; place: what the bar has in his hand now, -1: nothing</summary>
        public void ToWeapon(int place, float drawS)
        {
            if (Weapon) return;
            Weapon = true;
            Place = place;
            LeftS = drawS;
        }

        /// <summary>Work mode; keepPlace false: something else fills his hands, the bar's place does not come back</summary>
        public void ToWork(bool keepPlace, float drawS)
        {
            if (!Weapon) return;
            Weapon = false;
            if (!keepPlace) Place = -1;
            LeftS = drawS;
        }

        /// <summary>True once: work mode is ready now, Place comes back to his hand</summary>
        public bool Tick(float dt)
        {
            if (LeftS <= 0f) return false;
            LeftS -= dt;
            if (LeftS > 0f) return false;
            LeftS = 0f;
            return !Weapon;
        }

        public int TakePlace()
        {
            int i = Place;
            Place = -1;
            return i;
        }

        public void Reset()
        {
            Weapon = false;
            LeftS = 0f;
            Place = -1;
        }
    }
}
