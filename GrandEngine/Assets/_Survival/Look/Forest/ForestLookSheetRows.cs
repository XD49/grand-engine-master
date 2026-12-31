using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Look.Forest.ForestLookSheetRows))]

namespace GE.Survival.Look.Forest
{
    // FOREST-LOOK-1 (bench): the look levers of the dead forest as my-switches, every one OFF: off, nothing of this folder is loaded and the game draws as before.
    // What each is: reports/lead/forest-look-1/README.md. They are proposals on a bench; none is approved.
    static class ForestLookSheetRows
    {
        static void Rows()
        {
            SwStatic("look.forest_airmist", () => ForestLook.AirMist, v => { ForestLook.AirMist = v; ForestLook.Ensure(); });         // ground mist by depth and height over everything, drifting in patches
            SwStatic("look.forest_airglow", () => ForestLook.AirGlow, v => { ForestLook.AirGlow = v; ForestLook.Ensure(); });         // a fire lights the fog around it
            SwStatic("look.forest_airshafts", () => ForestLook.AirShafts, v => { ForestLook.AirShafts = v; ForestLook.Ensure(); });   // trunks cut dark rays out of the fire's glow (turns the glow on)
            SwStatic("look.forest_airsnow", () => ForestLook.AirSnow, v => { ForestLook.AirSnow = v; ForestLook.Ensure(); });         // falling snow at three depths that takes the fire's light
            SwStatic("look.forest_airsky", () => ForestLook.AirSky, v => { ForestLook.AirSky = v; ForestLook.Ensure(); });            // overcast sky: light low haze, a tone greyer overhead
            SwStatic("look.forest_snowcap", () => ForestLook.SnowCap, v => { ForestLook.SnowCap = v; ForestLook.Ensure(); });         // snow on branch tops, on the windward side of trunks, up the foot
            SwStatic("look.forest_hoar", () => ForestLook.Hoar, v => { ForestLook.Hoar = v; ForestLook.Ensure(); });                  // hoar frost on thin parts and outlines
            SwStatic("look.forest_wood", () => ForestLook.Wood, v => { ForestLook.Wood = v; ForestLook.Ensure(); });                  // wet near-black to dry silver-grey wood, never pure black
            SwStatic("look.forest_sway", () => ForestLook.Sway, v => { ForestLook.Sway = v; ForestLook.Ensure(); });                  // poles swing a little in the wind, thin parts tremble
            SwStatic("look.forest_lowfog", () => ForestLook.LowFog, v => { ForestLook.LowFog = v; ForestLook.Ensure(); });            // the fog thins with height (forest bark and ground only)
            SwStatic("look.forest_tonesteps", () => ForestLook.ToneSteps, v => { ForestLook.ToneSteps = v; ForestLook.Ensure(); });   // the poles step back in four grey tones (not nature)
            SwStatic("look.forest_veil", () => ForestLook.Veil, v => { ForestLook.Veil = v; ForestLook.Ensure(); });                  // a knee-high veil of blown snow drifting with the wind
            SwStatic("look.forest_sparkle", () => ForestLook.Sparkle, v => { ForestLook.Sparkle = v; ForestLook.Ensure(); });         // crystal glints on near snow
            SwStatic("look.forest_shade", () => ForestLook.Shade, v => { ForestLook.Shade = v; ForestLook.Ensure(); });               // blue-grey shade on snow
            SwStatic("look.forest_ridges", () => ForestLook.Ridges, v => { ForestLook.Ridges = v; ForestLook.Ensure(); });            // wind ridges on open snow
            SwStatic("look.forest_fireshadow", () => ForestLook.FireShadow, v => { ForestLook.FireShadow = v; ForestLook.Ensure(); }); // the fire's shadows lie on the snow
            SwStatic("look.forest_skylight", () => ForestLook.SkyLight, v => { ForestLook.SkyLight = v; ForestLook.Ensure(); });      // overcast light from above: tops lighter, undersides darker
            SwStatic("look.forest_grade", () => ForestLook.Grade, v => { ForestLook.Grade = v; ForestLook.Ensure(); });               // cool shadows, a touch of warmth in the lights, lifted blacks
        }
    }
}
