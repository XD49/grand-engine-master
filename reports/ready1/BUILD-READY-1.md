# BUILD-READY-1: the built game as an option for the director (Coder 6, 1 Jan 2027)

Branch `survival/build-ready-1`, on the final joint-16, office/joint-16-found 276ea3144.

## Weak points first
- No build has run on the laptop. All of this is the home PC, 2560 x 1440.
- The hammer's menu (Q) is drawn at a fixed size, so its words are small at 2560 x 1440. It is an office file (Loop/Grid). The pack and the HUD grow with the screen.
- While the screen is black (start, death, restart) the game's own rule drops every key but the Alt ones, so holding Esc does nothing there. Alt+F4 closes it.
- Windows may warn about an unknown game, because it is not signed. The page says what to click.
- One shader set is still asked for and not there: `DOTS_INSTANCING_ON PROCEDURAL_INSTANCING_ON`, pass 2, of Particles/Unlit, GE/ParticleVeil and Particles/Simple Lit. An instanced material (the kind of row BuildKeep has) was tried and does NOT cure it. I saw no harm in the stills. **No row to add for it.**

## What is new
- `Hud/Built/BuiltGame.cs`: lives only in a build. Full screen at the screen's own size, or a 1600 x 900 window with `-window`. Hold Esc 1.5 s to close the game; after 0.4 s a line and a bar show (both times are stand-ins). A tap of Esc does what it did. The quit goes through one call with a player number (co-op).
- `Hud/Built/Editor/MakeGame.cs`: makes the hand-over folder in one go (about 2 minutes when the project is imported).
- The folder `Grand Engine`: `PLAY.cmd`, `PLAY in a window.cmd`, `CHANGE my switches.cmd`, `CHANGE the numbers.cmd`, `HOW TO CHANGE THINGS.txt`, and `game` with his 59 rows in `my-switches.csv` beside the exe.
- `Hud/Built/Proof/BuiltProof.cs`: the proof run. It does nothing without `-builtProof`.
- My workaround for WallPlate is gone: the office's BuildKeep row is there and works.

## The row for the office (Loop/Editor/BuildKeep.cs)
```
("glow_ring", "GE/SwarmGlowRing", new string[0], true), // the enemies' blue ring: drawn instanced by a material made in code
```
Then run the menu "GE/Build/Make the shader list again". The office has it on office/j17-buildkeep-glow for joint-17. Until it is there, `Hud/Built/Resources/BuiltKeep/glow_ring.mat` keeps the set. With it the log no longer asks for the ring (it did 432 times in the LAG-1 build).

## Proof, in the build, seed 1, his 59 rows
| Check | Result |
|---|---|
| Start in the hull at 20:04 | up, no error, no row refused |
| Enemy 3 m away, day and night | white eye, blue ring and glow, blue light cone at night |
| Fire by night | flames, smoke, light on the steel, the words "Lasts the night" |
| Pack window | opens on its key, closes on a tap of Esc, the game goes on |
| Hammer and its menu | piece offered, menu opens |
| A switch changed in the file, then Alt+R | taken without closing the game (enemy.ice_blue_glow 1 to 0) |
| Esc held | the line shows, the game ends by itself |

FORCED in the proof: no old save is looked for (the question "go on with the old save?" would stop the run), health and warmth kept up, the clock set, he is put at places, the enemy is put before him with time standing, the hammer is put on his bar.
Also tried: `PLAY.cmd` started by itself comes up full screen with the rows read and no argument. `-window` gives 1600 x 900 and passes the same proof. A number changed in the build's numbers.csv (world.start_hour 20 to 19.2) is taken at the next start.
Not tried: a hand on the real keyboard and mouse (the keys went in through a virtual keyboard), the "CHANGE" files opening Notepad, a number changed and then Alt+R.

## What the build lacks against the editor
- Live sliders: a number is changed in the file, then the game is started again.
- The GE menus: other playgrounds, start presets, test starts. The build holds the crash world only.
- The Inspector and the Scene view.
- The Console: the log is a file in AppData.
- F12 (the test panel) works in the build too.
- New work needs a new build (2 minutes) and a copy of about 250 MB, not a git fetch.

## What it gives (LAG-1, home PC)
About a third less time per frame than the editor, and about 1.5 GB less memory.
