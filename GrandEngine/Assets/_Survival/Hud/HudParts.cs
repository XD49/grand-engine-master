using UnityEngine;

namespace GE.Survival.Hud
{
    // The names of the parts: the look, the importer and GameHud meet here
    public static class HudParts
    {
        public const string BarPlate = "bar plate";
        public const string LifePlate = "life plate", LifeGlass = "life glass", LifeRed = "life liquid", Plus = "healing sign";
        public const string WarmGlass = "warmth glass", Warm = "warmth liquid", Frost = "warmth frost", LifeFrost = "life frost", Flame = "warming sign";
        public const string InjectorPlate = "injector plate", InjectorFeet = "injector feet", Injector = "injector", InjectorCount = "injector count", InjectorClockPlate = "injector clock plate", InjectorClock = "injector clock";
        public const string GunPlate = "gun plate", GunName = "gun name", GunPicture = "gun picture", GunMark = "gun spare sign", GunRounds = "gun rounds", GunSpare = "gun spare", GunReload = "gun reload";
        public const string ClimbPlate = "climb plate", ClimbGlass = "climb glass", ClimbFill = "climb fill", ClimbMark = "climb mark";
        public const string PromptPlate = "prompt plate", PromptKey = "prompt key", PromptWord = "prompt word", PromptHoldPlate = "prompt hold plate", PromptHold = "prompt hold";
        public const string FirePlate = "fire words plate", FireWords = "fire words";
        public const string Aim = "aim", Message = "message";
        public const string ModeSign = "mode sign"; // PACK-WINDOW-1: WORK / FIGHT by the bar, with play.one_window only
    }

    public sealed partial class GameHud
    {
        void Draw(HudState s)
        {
            if (Pack && Pack.IsVisible) Show(HudParts.BarPlate);
            DrawLife(s);
            DrawGun(s);
            DrawInjector(s);
            if (!string.IsNullOrEmpty(s.Mode)) Write(HudParts.ModeSign, s.Mode); // PACK-WINDOW-1
            // the middle of the screen is the pack's while it is open
            if (!Pack || !Pack.Open)
            {
                DrawClimb(s);
                DrawPrompt(s);
                DrawFireWords(s);
                DrawHealth(s.PromptAt); // TREE-HARM: the harmed thing he looks at (look.health_bar)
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
                // no warmth left: the frost goes on over his life
                if (s.Warmth >= 0f && s.Warmth <= 0f) Show(HudParts.LifeFrost);
                Sign(HudParts.Plus, s.Healing);
            }
            if (s.Warmth < 0f) return;
            Show(HudParts.WarmGlass);
            if (s.Warmth > 0f) Fill(HudParts.Warm, s.Warmth, s.Warmth <= look.lifeLow);
            Sign(HudParts.Flame, s.Rising);
            if (s.Warmth >= 0.98f) return;
            // the frost fills what the warmth has left, from the far end
            var frost = Show(HudParts.Frost);
            if (frost == null) return;
            frost.Now.xMin = frost.P.at.xMin + frost.P.at.width * Mathf.Clamp01(s.Warmth);
        }

        void DrawGun(HudState s)
        {
            if (string.IsNullOrEmpty(s.Gun)) return;
            Show(HudParts.GunPlate);
            var gun = look.GunPicture(s.Gun);
            var face = gun ? Show(HudParts.GunPicture) : null;
            if (face != null) face.Face.texture = gun;
            else Write(HudParts.GunName, s.Gun);
            if (s.Spare >= 0)
            {
                Write(HudParts.GunSpare, Number(s.Spare));
                Show(HudParts.GunMark);
            }
            if (s.Rounds >= 0) Write(HudParts.GunRounds, Number(s.Rounds), s.Rounds <= look.roundsFew && s.Magazine > 0 && s.Rounds < s.Magazine * look.roundsLow);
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
            if (pic != null) pic.Tone = wait || s.Injectors == 0 ? pic.P.warn : pic.P.color;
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
            Warn(fill, s.Tired ?? s.Climb < look.climbLow);
            if (s.TiredBack < 0f) return;
            var mark = Show(HudParts.ClimbMark);
            if (mark != null) mark.Now.y = fill.P.at.yMax - fill.P.at.height * Mathf.Clamp01(s.TiredBack) - mark.P.at.height * 0.5f;
        }

        void DrawPrompt(HudState s)
        {
            if (string.IsNullOrEmpty(s.PromptWord)) return;
            var plate = Show(HudParts.PromptPlate);
            Write(HudParts.PromptWord, s.PromptWord);
            bool key = !string.IsNullOrEmpty(s.PromptKey);
            if (key)
            {
                Write(HudParts.PromptKey, s.PromptKey);
                var k = byName[HudParts.PromptKey];
                // the mouse's button has three letters in a place for one
                if (k.Words) k.Words.fontSize = s.PromptKey.Length > 1 ? Mathf.RoundToInt(k.P.fontPx * 0.6f) : k.P.fontPx;
            }
            if (plate == null || !byName.TryGetValue(HudParts.PromptWord, out var word) || !word.Words) return;
            const float edge = 18f;
            if (!key) word.Now.x = edge;
            // the plate grows to the right with a longer word
            float need = word.Now.x + word.Words.preferredWidth + edge;
            plate.Now.width = key ? Mathf.Max(plate.P.at.width, need) : need;
            plate.NoKey = !key;
            if (s.PromptAt.HasValue) plate.Now.position = Beside(s.PromptAt.Value, plate.Now.size, s.PromptHold >= 0f ? 20f : 0f);
            if (s.PromptHold < 0f) return;
            Show(HudParts.PromptHoldPlate);
            if (s.PromptHold > 0f) Fill(HudParts.PromptHold, s.PromptHold);
        }
        // right of the thing; never on the aim mark, on the bar, or out of the screen
        Vector2 Beside(Vector2 thing, Vector2 size, float below)
        {
            float u = 1080f / Screen.height, half = Screen.width * 0.5f * u;
            var at = new Vector2((thing.x - Screen.width * 0.5f) * u + 960f, (Screen.height - thing.y) * u);
            at += new Vector2(look.promptBeside.x, -look.promptBeside.y - size.y * 0.5f);
            // the aim mark's own room is 40 px to each side of the middle
            if (at.x < 1000f && at.x + size.x > 920f && at.y < 580f && at.y + size.y > 500f) at.x = 1000f;
            at.x = Mathf.Clamp(at.x, 960f - half + 12f, 960f + half - size.x - 12f);
            at.y = Mathf.Clamp(at.y, 190f, 985f - size.y - below);
            return at;
        }
        // UI-COAL-1: what the fire says of the night, words alone on a small plate beside the flames
        void DrawFireWords(HudState s)
        {
            if (string.IsNullOrEmpty(s.FireWords)) return;
            var plate = Show(HudParts.FirePlate);
            Write(HudParts.FireWords, s.FireWords);
            if (plate == null || !byName.TryGetValue(HudParts.FireWords, out var word) || !word.Words) return;
            plate.NoKey = true;
            plate.Now.width = word.Now.x * 2f + word.Words.preferredWidth;
            if (!s.FireWordsAt.HasValue) return;
            float u = 1080f / Screen.height, half = Screen.width * 0.5f * u;
            var at = new Vector2((s.FireWordsAt.Value.x - Screen.width * 0.5f) * u + 960f, (Screen.height - s.FireWordsAt.Value.y) * u - plate.Now.height * 0.5f) + new Vector2(look.fireWordsBeside.x, -look.fireWordsBeside.y);
            at.x = Mathf.Clamp(at.x, 960f - half + 12f, 960f + half - plate.Now.width - 12f);
            at.y = Mathf.Clamp(at.y, 190f, 940f);
            // the prompt for the wood in the same fire goes under them
            if (byName.TryGetValue(HudParts.PromptPlate, out var prompt) && prompt.On)
            {
                var q = prompt.Now;
                if (at.x < q.xMax + 6f && at.x + plate.Now.width > q.xMin - 6f && at.y < q.yMax + 6f && at.y + plate.Now.height > q.yMin - 6f) at.y = q.yMin - plate.Now.height - 8f;
            }
            plate.Now.position = at;
        }
    }
}
