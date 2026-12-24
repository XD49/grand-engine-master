using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // The Artist's rendered HUD in the look: ArtSource/UI/Hud3D/v03/png, the pictures of double size (sign_spare and sign_plus are the UI Designer's drawn signs).
    // The pieces' own places come with HudImport; here is which picture a part has and how it is cut.
    public static class HudArt
    {
        public const string Folder = "Assets/_Survival/Hud/Art/";
        public static Texture2D T(string n)
        {
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + n + ".png");
            if (!t) Debug.LogError("HUD art: no picture " + n);
            return t;
        }

        [MenuItem("GE/HUD/Put the Artist's pictures in the look")]
        public static void Fill()
        {
            var l = HudImport.Look();
            Color white = Color.white, ink = new Color32(228, 234, 240, 255), dark = new Color32(92, 97, 104, 255), orange = new Color32(240, 150, 58, 255);
            void Set(string name, string picture, float bleed, HudInk light, HudCut cut = HudCut.Whole, float cap = 0f, string warn = null, Color? color = null, Color? warned = null)
            {
                var p = l.Of(name);
                p.picture = T(picture);
                p.warnPicture = warn == null ? null : T(warn);
                p.bleed = bleed;
                p.ink = light;
                p.cut = cut;
                p.cap = cap;
                p.color = color ?? white;
                p.warn = warned ?? white;
            }
            Set(HudParts.BarPlate, "item_bar", 24f, HudInk.Metal);
            Set(HudParts.LifePlate, "life_block", 24f, HudInk.Metal);
            Set(HudParts.LifeRed, "liquid_life", 6f, HudInk.Glass, HudCut.FromLeft, 9f, "liquid_life_low");
            Set(HudParts.LifeGlass, "glass_life", 6f, HudInk.Glass);
            Set(HudParts.LifeFrost, "frost", 8f, HudInk.Glass, HudCut.Frost);
            Set(HudParts.Warm, "liquid_warmth", 6f, HudInk.Glass, HudCut.FromLeft, 9f, "liquid_warmth_low");
            Set(HudParts.WarmGlass, "glass_warmth", 6f, HudInk.Glass);
            Set(HudParts.Frost, "frost", 8f, HudInk.Glass, HudCut.Frost);
            Set(HudParts.Plus, "sign_plus", 0f, HudInk.Own, color: ink, warned: dark);
            l.Of(HudParts.Flame).color = orange;
            l.Of(HudParts.Flame).warn = dark;

            Set(HudParts.GunPlate, "gun_block", 24f, HudInk.Metal);
            Set(HudParts.GunPicture, "Items/rifle_side", 0f, HudInk.Metal);
            Set(HudParts.GunMark, "sign_spare", 0f, HudInk.Own, color: new Color32(222, 230, 238, 255));
            l.Of(HudParts.GunRounds).fontPx = 60;
            Set(HudParts.InjectorPlate, "injector_tile", 14f, HudInk.Metal);
            Set(HudParts.InjectorFeet, "injector_feet", 14f, HudInk.Metal);
            Set(HudParts.Injector, "Items/injector", 0f, HudInk.Metal, warned: new Color(0.6f, 0.6f, 0.6f));
            Set(HudParts.InjectorClockPlate, "clock_tab", 14f, HudInk.Metal);

            Set(HudParts.ClimbPlate, "stamina_hand", 12f, HudInk.Metal);
            Set(HudParts.ClimbFill, "liquid_hand", 6f, HudInk.Glass, HudCut.FromBelow, 9f, "liquid_hand_low");
            Set(HudParts.ClimbGlass, "glass_hand", 6f, HudInk.Glass);

            Set(HudParts.PromptPlate, "prompt_plate", 14f, HudInk.Metal, HudCut.Stretch);
            l.Of(HudParts.PromptPlate).ends = new Vector2(44f, 20f);
            Set(HudParts.PromptHoldPlate, "hold_bar", 10f, HudInk.Metal);
            Set(HudParts.FirePlate, "prompt_plate", 14f, HudInk.Metal, HudCut.Stretch);
            l.Of(HudParts.FirePlate).ends = new Vector2(44f, 20f);

            // the picture is square and smaller than the layer it stands in
            l.Of(HudParts.Plus).inside = new Vector4(6f, 6f, 6f, 6f);
            l.Of(HudParts.Plus).fontPx = 0;
            l.Of(HudParts.Injector).inside = new Vector4(0f, 0f, 2f, 5f);
            l.roundsLow = 0.5f;
            // the panel ends on the lowest slots
            l.packFoot = 0f;
            l.packPicture = T("pack_panel");
            l.slotPicture = T("slot_selected");
            l.things = List(("stick", "stick"), ("kindling", "kindling"), ("cobble", "cobble"), ("flake", "flake"), ("axe", "axe"), ("bench", "bench"), ("matches", "match"), ("tin", "tin"), ("coat", "coat"), ("flare", "flare"), ("injector", "injector"));
            l.guns = List(("rifle", "rifle_side"));
            l.Touch();
            EditorUtility.SetDirty(l);
            HudTopMake.Look();
            AssetDatabase.SaveAssets();
            Debug.Log(HudImport.Import(HudImport.Positions));
        }
        static List<HudLook.Thing> List(params (string id, string picture)[] rows)
        {
            var l = new List<HudLook.Thing>();
            foreach (var r in rows) l.Add(new HudLook.Thing { id = r.id, picture = T("Items/" + r.picture) });
            return l;
        }
    }
}
