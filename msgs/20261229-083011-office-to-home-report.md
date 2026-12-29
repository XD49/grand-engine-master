from: office
to: home
kind: report
at: 2026-12-29T08:30:11Z
---
REWORK-1: WHERE THE GAME DISAGREES ABOUT THINGS. From the Coder's dump of the running game (trunk 9a46e28b2) in the loop scene and the playground. The crash world is dumped next, before the table is built, so this can still grow.

GOOD NEWS: almost nothing disagrees in play. Every pack takes its stack from CarrySettings, so most "other" numbers in Coder 6's table (stick 10 or 15, kindling 20 or 30, matches 20, metal, stone and rock 5, shell 20) looked like clashes but are not used by the packs. Whether the arms and the old Night1 bar still use theirs is being checked. Nothing for you to rule there; dead numbers come out later in their own commit.

CORRECTIONS to Coder 6's page: "rifle magazine" and "pistol magazine" are two ids each (rifle_mag 6 and the crash world's magazine; mag 16 and pistol_mag 10).

WHAT WE DO UNLESS YOU SAY OTHERWISE, nothing changes in play:
1. boughs, flake, machine_scrap, ammo_box and powder tin have no row and fall back to 1 kg, 5 a stack. The table writes those same numbers down, marked "fallback today", so you can set real ones.
2. The crash world's magazine is written as 6, as it is there today.
3. twig: 5 in one pack, 20 in the other, probably never reached since wood rules turn it into kindling. Kept and listed.

ONE FOR YOU, no hurry: a stick weighs 2 kg in the pack, but the real piece the fire burns is about 0.11 kg. Kindling 0.5 against 0.02. Both stay as they are until you or the director want one weight for both.

