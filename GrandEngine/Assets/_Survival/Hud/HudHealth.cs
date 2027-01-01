using UnityEngine;

namespace GE.Survival.Hud
{
    // TREE-HARM: the health bar of the thing he looks at (Core/LookHealth). Thin, plain, no number and no words.
    // Its metal is the held key's bar, its fill the pale of the mark on the stamina glass: the held key's orange means "a key is being held".
    // A part named "health bar plate" or "health bar" in the look takes the place of the one made here.
    // Nothing is made until a bar is asked for the first time.
    public sealed partial class GameHud
    {
        public const string HealthPlate = "health bar plate", HealthFill = "health bar";
        const float underPromptPx = 6f, underHoldPx = 5f;
        float health = HudState.None;
        Vector2? healthAt;

        /// <summary>Said every frame, in Update: health left, 0 to 1, and where the thing is on the screen, px from the bottom left</summary>
        public void ThingHealth(float left, Vector2? at) { health = left; healthAt = at; }

        // called in Draw, after the prompt and the fire's words
        void DrawHealth(Vector2? promptFor)
        {
            float left = health; health = HudState.None;
            if (left < 0f || !HealthParts()) return;
            var plate = Show(HealthPlate); Fill(HealthFill, left);
            // under the prompt when the prompt speaks of the same thing (under a held key's bar, if that is there), else beside the thing. A prompt
            // of ANOTHER thing (F takes the trunk on the stump he cuts) must not carry this bar: where the two would touch, the bar stands over it
            if (byName.TryGetValue(HudParts.PromptPlate, out var prompt) && prompt.On && (!healthAt.HasValue || promptFor.HasValue && (promptFor.Value - healthAt.Value).magnitude < Screen.height * 0.05f))
            {
                float y = prompt.Now.yMax + underPromptPx;
                if (byName.TryGetValue(HudParts.PromptHoldPlate, out var hold) && hold.On) y = prompt.Now.y + hold.Now.yMax + underHoldPx;
                plate.Now.position = new Vector2(prompt.Now.x, y);
            }
            else if (healthAt.HasValue)
            {
                plate.Now.position = Beside(healthAt.Value, plate.Now.size, 0f);
                if (prompt != null && prompt.On && plate.Now.Overlaps(new Rect(prompt.Now.x, prompt.Now.y - underPromptPx, prompt.Now.width, prompt.Now.height + 2f * underPromptPx))) plate.Now.y = prompt.Now.y - plate.Now.height - 2f * underPromptPx;
            }
        }
        bool HealthParts()
        {
            if (byName.ContainsKey(HealthPlate) && byName.ContainsKey(HealthFill)) return true;
            var metal = look.Of(HudParts.PromptHoldPlate); var line = look.Of(HudParts.PromptHold); var pale = look.Of(HudParts.ClimbMark);
            if (metal == null || line == null) return false;
            var p = Like(metal, HealthPlate); p.at = new Rect(look.Full(metal).position, metal.at.size);
            var f = Like(line, HealthFill); f.parent = HealthPlate; f.with = HudWith.HidesWithIt; f.at = new Rect(line.at.position - metal.at.position, line.at.size);
            if (pale != null) f.color = f.warn = pale.color;
            // behind everything of the HUD: the fill first, then its metal behind it
            if (!byName.ContainsKey(HealthFill)) Strip(f);
            if (!byName.ContainsKey(HealthPlate)) Strip(p);
            byName[HealthFill].In = byName[HealthPlate];
            return true;
        }
        static HudLook.Part Like(HudLook.Part o, string name) => new HudLook.Part { name = name, picture = o.picture, across = o.across, up = o.up, color = o.color, warn = o.warn, bleed = o.bleed, cut = o.cut, cap = o.cap, ends = o.ends, ink = o.ink };
        void Strip(HudLook.Part p)
        {
            var s = new Shown { P = p, Now = p.at, Tone = p.color };
            s.Rt = new GameObject(p.name).AddComponent<RectTransform>(); s.Rt.SetParent(root, false); s.Rt.SetAsFirstSibling();
            s.Face = s.Rt.gameObject.AddComponent<HudStrip>(); s.Face.texture = p.picture; s.Face.material = Art; s.Face.raycastTarget = false;
            s.Face.Cut = p.cut; s.Face.Bleed = p.bleed; s.Face.Cap = p.cap; s.Face.EndLeft = p.ends.x; s.Face.EndRight = p.ends.y;
            s.Rt.gameObject.SetActive(false); all.Add(s); byName[p.name] = s;
        }
    }
}
