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
            // DAY-LOOK-1: the sun's path and the day's light (SunPath). What each is: reports/lead/day-look-1/README.md
            SwStatic("look.sun_path", () => SunPath.Path, v => { SunPath.Path = v; ForestLook.Ensure(); });            // one sun path true to a far-north winter, every day, every weather
            SwStatic("look.twilight", () => SunPath.Twilight, v => { SunPath.Twilight = v; ForestLook.Ensure(); });    // a blue hour at each end of the day, as a look only (the clock is not touched)
            SwStatic("look.moon_path", () => SunPath.Moon, v => { SunPath.Moon = v; ForestLook.Ensure(); });           // the night's light comes from a moon on its own path
            SwStatic("look.day_overcast", () => SunPath.Overcast, v => { SunPath.Overcast = v; ForestLook.Ensure(); }); // bright overcast: a pale patch where the sun stands, soft long shadows
            SwStatic("look.day_haze", () => SunPath.Haze, v => { SunPath.Haze = v; ForestLook.Ensure(); });            // the hazy sun: the foggy day with a low sun seen in the fog, shafts from the trunks, soft blue shadows
            SwStatic("look.day_colour", () => SunPath.Colour, v => { SunPath.Colour = v; ForestLook.Ensure(); });      // the wash toned down: air and shade a touch blue, sunlight a touch warm, more saturation
            // SNOW-LOOK-2: the snow itself (SnowLook). What each is: reports/lead/snow-look-2/README.md
            SwStatic("look.snow_form", () => SnowLook.Form, v => { SnowLook.Form = v; ForestLook.Ensure(); });           // flat light: hollows a tone darker, crests a touch lighter
            SwStatic("look.snow_blue", () => SnowLook.Blue, v => { SnowLook.Blue = v; ForestLook.Ensure(); });           // every shade on snow is blue-grey, never neutral grey
            SwStatic("look.snow_kinds", () => SnowLook.Kinds, v => { SnowLook.Kinds = v; ForestLook.Ensure(); });        // powder, wind crust with ridges and sheen, packed trail
            SwStatic("look.snow_contact", () => SnowLook.Contact, v => { SnowLook.Contact = v; ForestLook.Ensure(); });  // a soft dark line where things meet the snow
            SwStatic("look.snow_tracks", () => SnowLook.Tracks, v => { SnowLook.Tracks = v; ForestLook.Ensure(); });     // a dent is blue inside by its depth, crumbs at its lip
            SwStatic("look.snow_sparkle", () => SnowLook.Sparkle, v => { SnowLook.Sparkle = v; ForestLook.Ensure(); });  // crystal glints by fire and lamp, almost none by day
            SwStatic("look.snow_gale_floor", () => SnowLook.GaleFloor, v => SnowLook.GaleFloor = v);   // in a gale the ground drift keeps a steady floor between gusts (off: as the slope gale was approved)
            SwStatic("look.snow_wall_ribbons", () => SnowLook.WallRibbons, v => SnowLook.WallRibbons = v);   // snow meeting a wall as travelling ribbons (needs the blocker rule)
            SwStatic("look.snow_wall_puffs", () => SnowLook.WallPuffs, v => SnowLook.WallPuffs = v);   // snow meeting a wall as soft puffs growing out of the ground drift (needs the blocker rule)
            SwStatic("look.ao_more", () => AoLook.More, v => AoLook.More = v);   // contact shade a step stronger (MODEST): seams where things meet the snow deepen a little
            SwStatic("look.ao_strong", () => AoLook.Strong, v => AoLook.Strong = v);   // contact shade two steps stronger (STRONG); wins over look.ao_more
            SwStatic("look.snow_wall_ramp", () => SnowLook.WallRamp, v => SnowLook.WallRamp = v);   // snow meeting a wall rises before it, goes over the top and drops behind; a stronger stream off each end (needs the blocker rule)
            SwStatic("look.snow_aloft", () => SnowLook.Aloft, v => SnowLook.Aloft = v);   // blown snow as high as the wind is strong (one curve; 2.5 m at 14 m/s), more streamers aloft
            SwStatic("look.snow_aloft_high", () => SnowLook.AloftHigh, v => SnowLook.AloftHigh = v);   // the higher set of the height curve (4 m at 14 m/s, 8 m at 20 m/s); needs look.snow_aloft
            SwStatic("look.snow_aloft_haze", () => SnowLook.AloftHaze, v => SnowLook.AloftHaze = v);   // a thin grainy haze of moving snow between the streamers, clear at the feet, thicker with distance
            SwStatic("look.snow_blown", () => SnowLook.Blown, v => { SnowLook.Blown = v; ForestLook.Ensure(); });        // a thin layer of snow streaming over the surface in wind
            SwStatic("look.snow_fire", () => SnowLook.Fire, v => { SnowLook.Fire = v; ForestLook.Ensure(); });           // the fire's light wraps into the snow; a glazed ring by the fire
            SwStatic("look.snow_relief", () => SnowLook.Relief, v => { SnowLook.Relief = v; ForestLook.Ensure(); });     // wind-carved lumps and ridges 0.3 to 2 m, fine bump on top, scoured and soft patches
            SwStatic("look.snow_drifts", () => SnowLook.Drifts, v => { SnowLook.Drifts = v; ForestLook.Ensure(); });     // long low swells the wind lays across its path (drawn only)
            SwStatic("look.snow_wells", () => SnowLook.Wells, v => { SnowLook.Wells = v; ForestLook.Ensure(); });        // a hollow round each trunk foot and a tail of snow behind it (drawn only)
        }
    }
}
