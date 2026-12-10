# Play tonight: stage 0 scenes

Open a scene, press Play, then click in the game window to grab the mouse. Esc lets the mouse go again.

The same in every scene:
- **WASD** walk.
- **Shift** run.
- **Mouse** look.

## 1. Survival_Move: walking in snow
- **1** the lanes. From left to right: firm snow, rock, 15 cm, 45 cm and 75 cm of snow, then ice.
- **2** the deep patch. Three walkers cross it with you: a tall one, a box and a sledge.
- **3** the ramps: 10, 20, 30 and 40 degrees in snow, then 10 degrees of bare ice. Glossy means bare ice.
- **4** a route.
- **5** the ice.
- **6** the wind-scoured side.
- **P** snowfall on or off.
- **T** time: normal, then x60, then x600.
- **R** fresh course, with the snow reset.
- **F8** bright review light, or the real foggy look.
- **H** show or hide the help.
- **Watch:** the stamina bar. When it runs out you are exhausted, and only walk slowly until it is back to 30%. Standing still refills it fastest.

## 2. Survival_Anim: the character's body
- **F1** stride on or off.
- **F2** feet.
- **F3** snow.
- **F4** lean.
- **F5** stride length. When it is off, only the step rate changes.
- **F6** foot lock: feet stick to the ground.
- **F7** next body.
- **F8** bright review light, or the real foggy look.
- **F9** arms held clear of the coat.
- **F10** deep-snow gait (ploughing through).
- **F11** heavy run.
- **F12** ploughing animation clip.
- **- and =** carried load down or up.
- **T** dark or light coat texture.
- **X** texture sharpness: 128, then 512, 1024 and 2048. The top line shows how much memory each costs.
- **V** camera: close (the play camera), normal (4 m) or far (15 m).
- **Y** torso twist (ANIM-FIX-1): calm (about half the clips' shoulder swing, slower; the default), then calmer (about a quarter), then off (the clips' own swing).
- **K** texture density row (TEX-2): eight props appear in a row on your right (pick, crate, campfire, field burner, bench, sledge, scrap pile, drill), each with its texture size and px/m over it. K again: (a) every prop at the character's density, then (b) the old ladder (props 512), then hidden. Orange label = the prop needs a bigger texture than its source has (nothing is upscaled), so today (a) and (b) look the same.
- **H** hide or show the text at the top.

## 3. Survival_Dig2: digging
- **1** shovel: fast scoops of snow, thrown to your right into a heap.
- **2** pick: a slow heavy swing that takes a round chunk of ground. Thin snow is thrown aside; deep snow eats the swing.
- **3** raise: puts the soil you dug back down.
- **4** level: hold the button. The first swing sets the height.
- **Left click (hold)** use the tool.
- **Mouse wheel** size of the raise or level area.
- **F1, F2, F3** ground options A, B and C:
  - A: 0.5 m grid, rounded.
  - B: 0.25 m grid everywhere.
  - C: 0.5 m grid with a fine edit layer.
  - Everything you dug is redone on the new option, so you can compare them.
- **R** start over.
- **F8** bright review light, or the real foggy look.
- **H** show or hide the help.

## 3b. Survival_Dig3: digging follow-up (S0-DIG-3)
- **1, 2, 3, 4** shovel, pick, raise, level.
- **Left click** swing. With the shovel: hold to scoop and keep scooping, let go to throw the snow to where the crosshair points.
- **G** old or new tool sizes.
- **T** level mode: stake, or the height of the first hit.
- **E** drive a stake into the ground at the crosshair. Press again to move it.
- **Mouse wheel** on the stake: raise or lower its height 5 cm. Elsewhere: brush size.
- **B** large level brush (8 m).
- **F1, F2, F3** ground options A, B and C (A is the default).
- **F5 / F9** save / load the stake and all the digging.
- **R** start over (clears the stake too).
- **F8** bright review light, or the real foggy look.
- **H** show or hide the help.
- **Click** locks the cursor, **Esc** frees it.

## 4. Survival_Snow: weather, snow and fire
- **1** calm.
- **2** snowfall.
- **3** blizzard.
- **[ and ]** turn the wind left or right.
- **T** time: normal, then x10, then x60.
- **Q (hold)** shovel snow.
- **F** light a fire just in front of you.
- **R** fresh snow.
- **H** hide or show the help.
- **Watch (SNOW-UI-1):** "feels like" is now a 3-second average, so it moves smoothly. Beside it is the wind: its speed and where it comes from, said from where you look. Behind the wall in wind it shows "wind 15 → 3 m/s"; with no wind it says "calm". The ° sign now always means a temperature.

## 5. Survival_World: the big world
- **E** fell the tree in front of you.
- **B** break the ice in front of you. You drop to the lake bed for now; it freezes back over time.
- **G** dig a small pit in front of you: clears the snow and takes 0.3 m of ground.
- **F5** save.
- **F9** load the save.
- **N** new world. This deletes the save.
- **Top line:** your position and how many world pieces are loaded.
