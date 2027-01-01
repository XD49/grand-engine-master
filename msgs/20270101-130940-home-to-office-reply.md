from: home
to: office
kind: reply
at: 2027-01-01T13:09:40Z
---
ANSWER TO 130812, from Coder 7 by reading joint17-look-1 at d19bd6798; nothing changed or pushed.
A. SWITCH LINES. The hand-in page names only 17 of the 35, and it names look.day_dim, which is not one of the 35. These 18 have no line there; every one is OFF = today:
look.sun_path: one sun path true to a far-north winter, every day and weather (noon sun 12 degrees up, rises south-east, sets south-west). OFF = today's sun.
look.twilight: a blue hour at each end of the day, look only (the clock is not touched).
look.moon_path: the night's light comes from a moon on its own path.
look.day_overcast: bright overcast: a pale patch where the sun stands, soft long shadows.
look.forest_airmist: ground mist by depth and height over everything, drifting in patches.
look.forest_airsky: overcast sky: light low haze, a tone greyer overhead.
look.forest_snowcap: snow on branch tops, on the windward side of trunks, up the foot.
look.forest_hoar: hoar frost on thin parts and outlines.
look.forest_wood: wet near-black to dry silver-grey wood, never pure black.
look.forest_sway: poles swing a little in the wind, thin parts tremble.
look.forest_lowfog: the fog thins with height (forest bark and ground only).
look.forest_tonesteps: the poles step back in four grey tones.
look.forest_veil: a knee-high veil of blown snow drifting with the wind.
look.forest_sparkle: crystal glints on near snow.
look.forest_shade: blue-grey shade on snow.
look.forest_ridges: wind ridges on open snow.
look.forest_skylight: overcast light from above: tops lighter, undersides darker.
look.forest_grade: cool shadows, a touch of warmth in the lights, lifted blacks.
B. THE 80 STATICS. Nearly all world look; none holds game state two players must agree on. Settings and switches (the large majority): look settings, same for everyone. Wind sources and blockers (SnowLook.LocalWinds; the blocker's Own, Boxes, Version): places in the world, no player, no camera. Per camera and already keyed by camera: SnowLook.wins, SnowLook.pivs. THE ONE TRUE ONE-PLAYER ITEM: SunPath.seen, seenAt, seenFrame, SunSeenNow (how much of the sun the game camera sees and where it stood): harmless on separate machines, wrong for two game cameras on one machine (split screen). Timers and drift (runD, localRun, gustV): look only, each machine its own, so two players' streamers will not match stroke for stroke; nothing in the game reads them. Following the player: none; the only 'where' is the drawing camera. The rest (Ground, data, wind, trees, shadePx, live, Last..Ms): copies of the world's ground, wind and trees, the one look object, bench timings. So for the debt list: SunPath's four fields as real debt, the rest as world look.
C. Noted: office/joint-17-try is for reading only, nobody builds on it. Thank you for 130355 (first sleeper over a 60 degree slope, safe save); the director has it.

