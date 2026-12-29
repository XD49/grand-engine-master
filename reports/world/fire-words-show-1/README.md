# FIRE-WORDS-SHOW-1: the fire's words without F12

With `fire.words` on, a fire says its words whenever he stands close and looks at it. No key. With it off, no fire says anything, as before.

## What is weak

- **Close means 4.5 m** from the edge of the fire, and the crosshair within 12 degrees of its hot wood. Further off it says nothing. These numbers were there before and are not changed.
- **The letters are a little smaller than the prompt's**: 21 against 24. The plate, the typeface and the colour are the same. The load words of hauling use this plate too.
- **It counts all the time now.** Near a fire the count takes up to 2.2 ms of some frames (its own limit). Before, that happened only with F12. The laptop was not measured.
- **One count looked wrong**: at clock 1325 it gave the hull fire 98 s, and the fire still spoke 240 s later by the PC's clock (the game clock at that moment was not logged). The words were right all the same.

## At the hull fire, seed 1

He wakes at clock 1267; the day ends at 1200 and dawn is at 1800. At 1276 the hull fire (11 kW, 0.8 kg, 2 pieces) says **"Will not last the night"**: the count gives 387 s of flame, and dawn is 525 s off.

## Proof (`reports/hud1/fire_words_show.txt`, on the PC; F12 never pressed)

- Off, looking at the fire: no words. On, looking: words. On, looking away: none.
- Words and the F prompt were on the screen together in 91 of 100 looks and never lay one over the other.
- Stills, on the PC only: `stills/night_looking_at_the_hull_fire.png`, `stills/night_looking_away.png`, `stills/night_words_and_the_prompt.png`.

In code: `FireScene/WoodFireLast.cs` (F12 no longer asked; the old bare line stays away while the one HUD is on) and `Hud/World/WorldHud.cs` (no words beside the death line). The probe is `Hud/Editor/HudFireWords.cs`.
