using UnityEngine;

namespace GE.Survival.Hud
{
    // The names of the parts: the look, the importer and GameHud meet here
    public static class HudParts
    {
        public const string BarPlate = "bar plate";
        public const string LifePlate = "life plate", LifeGlass = "life glass", LifeRed = "life liquid", Plus = "healing sign";
        public const string WarmGlass = "warmth glass", Warm = "warmth liquid", Frost = "warmth frost", Flame = "warming sign";
        public const string FedPlate = "fed plate", FedHot = "fed hot", FedCold = "fed cold", FedClockPlate = "fed clock plate", FedClock = "fed clock";
        public const string HeatedPlate = "heated plate", Heated = "heated", ShelteredPlate = "sheltered plate", Sheltered = "sheltered";
        public const string InjectorPlate = "injector plate", InjectorFeet = "injector feet", Injector = "injector", InjectorCount = "injector count", InjectorClockPlate = "injector clock plate", InjectorClock = "injector clock";
        public const string GunPlate = "gun plate", GunName = "gun name", GunRounds = "gun rounds", GunSpare = "gun spare", GunReload = "gun reload";
        public const string ClimbPlate = "climb plate", ClimbGlass = "climb glass", ClimbFill = "climb fill";
        public const string PromptPlate = "prompt plate", PromptKey = "prompt key", PromptWord = "prompt word", PromptHoldPlate = "prompt hold plate", PromptHold = "prompt hold";
        public const string Aim = "aim", Message = "message";
    }

    public sealed partial class GameHud
    {
        void Draw(HudState s)
        {
            if (Pack && Pack.IsVisible) Show(HudParts.BarPlate);
            DrawLife(s);
            DrawRow(s);
            DrawGun(s);
            DrawInjector(s);
            // the middle of the screen is the pack's while it is open
            if (!Pack || !Pack.Open)
            {
                DrawClimb(s);
                DrawPrompt(s);
                if (s.Aim) Show(HudParts.Aim);
            }
            if (string.IsNullOrEmpty(s.Message)) return;
            Write(HudParts.Message, s.Message, s.MessageLoud);
            if (!Pack || !Pack.Open || !byName.TryGetValue(HudParts.Message, out var m)) return;
            // over the open pack, whatever stands on top of it
            m.Now.y = Pack.PlateHighAt - look.messageOverPack - m.P.at.height * 0.5f;
        }
        void DrawLife(HudState s)
        {
            if (s.Life < 0f && s.Warmth < 0f) return;
            Show(HudParts.LifePlate);
            if (s.Life >= 0f)
            {
                Show(HudParts.LifeGlass);
                if (s.Life > 0f) Fill(HudParts.LifeRed, s.Life, s.Life <= look.lifeLow);
                Sign(HudParts.Plus, s.Healing);
            }
            if (s.Warmth < 0f) return;
            Show(HudParts.WarmGlass);
            if (s.Warmth > 0f) Fill(HudParts.Warm, s.Warmth, s.Warmth <= look.lifeLow);
            Sign(HudParts.Flame, s.Warming);
            if (s.Warmth >= 0.98f) return;
            // the frost fills what the warmth has left, from the far end
            var frost = Show(HudParts.Frost);
            if (frost == null) return;
            frost.Now.xMin = frost.P.at.xMin + frost.P.at.width * Mathf.Clamp01(s.Warmth);
        }

        // the tiles stand from the left with no hole: the second is where 'heated' is in the look, the third where 'sheltered' is
        static readonly string[] tilePlates = { HudParts.FedPlate, HudParts.HeatedPlate, HudParts.ShelteredPlate };
        int tiles;
        void DrawRow(HudState s)
        {
            tiles = 0;
            if (s.Fed != FedKind.No)
            {
                Tile(0, s.Fed == FedKind.Hot ? HudParts.FedHot : HudParts.FedCold);
                if (s.FedLeftS >= 0f)
                {
                    Show(HudParts.FedClockPlate);
                    Write(HudParts.FedClock, Clock(s.FedLeftS));
                }
            }
            if (s.Heated) Tile(1, HudParts.Heated);
            if (s.Sheltered) Tile(2, HudParts.Sheltered);
        }
        void Tile(int own, string picture)
        {
            var plate = Show(tilePlates[own]);
            Show(picture);
            if (plate == null || !byName.TryGetValue(tilePlates[tiles], out var place)) return;
            plate.Now.x = place.P.at.x;
            tiles++;
        }

        void DrawGun(HudState s)
        {
            if (string.IsNullOrEmpty(s.Gun)) return;
            Show(HudParts.GunPlate);
            Write(HudParts.GunName, s.Gun);
            if (s.Spare >= 0) Write(HudParts.GunSpare, Number(s.Spare));
            if (s.Rounds >= 0) Write(HudParts.GunRounds, Number(s.Rounds), s.Magazine > 0 && s.Rounds < s.Magazine * look.roundsLow);
            if (s.Reload >= 0f) Fill(HudParts.GunReload, s.Reload);
        }
        void DrawInjector(HudState s)
        {
            if (s.Injectors < 0) return;
            Show(HudParts.InjectorPlate);
            // it stands on the gun block; the look hides it with that
            Show(HudParts.InjectorFeet);
            bool wait = s.InjectorWaitS > 0f;
            var pic = Show(HudParts.Injector);
            if (pic != null && pic.Face) pic.Face.color = wait || s.Injectors == 0 ? pic.P.warn : pic.P.color;
            Write(HudParts.InjectorCount, Number(s.Injectors));
            if (!wait) return;
            Show(HudParts.InjectorClockPlate);
            Write(HudParts.InjectorClock, Clock(s.InjectorWaitS));
        }

        void DrawClimb(HudState s)
        {
            if (s.Climb < 0f) return;
            var plate = Show(HudParts.ClimbPlate);
            var fill = Show(HudParts.ClimbFill);
            if (plate == null || fill == null) return;
            Show(HudParts.ClimbGlass);
            if (s.ClimbAt.HasValue)
            {
                float u = 1080f / Screen.height;
                plate.Now.center = new Vector2((s.ClimbAt.Value.x - Screen.width * 0.5f) * u + 960f, (Screen.height - s.ClimbAt.Value.y) * u);
            }
            // it empties from its top
            fill.Now.yMin = fill.P.at.yMax - fill.P.at.height * Mathf.Clamp01(s.Climb);
            fill.Face.color = s.Climb < look.climbLow ? fill.P.warn : fill.P.color;
        }

        void DrawPrompt(HudState s)
        {
            if (string.IsNullOrEmpty(s.PromptWord)) return;
            var plate = Show(HudParts.PromptPlate);
            Write(HudParts.PromptWord, s.PromptWord);
            if (!string.IsNullOrEmpty(s.PromptKey))
            {
                Write(HudParts.PromptKey, s.PromptKey);
            }
            // the plate grows to the right with a longer word
            if (plate != null && byName.TryGetValue(HudParts.PromptWord, out var word) && word.Words)
            {
                float need = look.Full(word.P).x + word.Words.preferredWidth + 14f - look.Full(plate.P).x;
                plate.Now.width = Mathf.Max(plate.P.at.width, need);
            }
            if (s.PromptHold < 0f) return;
            Show(HudParts.PromptHoldPlate);
            if (s.PromptHold > 0f) Fill(HudParts.PromptHold, s.PromptHold);
        }
    }
}
