# UI-MAP-3: warm ground on the map, and machines as dots

**Version 2, 25 Dec.** The director said yes to machines as dots. He asked for warmth like a thermal camera over the whole ground. **He approved the thermal picture on 25 Dec: it is the one he meant.** The tube is the approved one from [UI-MAP-2](../ui-map-2/UI-MAP-2.md), unchanged.

![Warmth like a thermal camera](4_thermal.png)

## 1. Warmth like a thermal camera

### Cons first
- **Not in the game today:** the whole map tube, this warm picture, and the click that turns it over.
- **The blues only compare.** Dark blue is colder than the rest of this ground. It does not say how cold.
- So the hatch of version 1 is gone, and with it "his warmth is gone in under 5 minutes". The number at the top of the screen says how cold it is where he stands, but not where he wants to go. **So nothing on this map says which ground kills him.** That is part of the question below.
- **The open ground on this glass differs by about 1 degree by day, and 2.3 at night.** In shelter at night it is up to 5 more. I stretched the colours, as a real thermal camera does. Without that it is all one blue. So a hill can look worse than it is.
- **Colour everywhere is busier.** The height lines and the wreck are fainter than before.

### Does it stay readable? My frank view
- **Yes for fires, machines, him and home.** Every mark keeps its dark gap, so the colour never touches it.
- **Yes for hills by day.** They now show as a dark blue shape. That is better than the thin lines.
- **Only just for hills at night on the old tube.** It is dark, and the dead side and the coarse dots eat part of it.
- **It is clearest in look 1 of the radar study.** The last two pictures on the sheet show that.
- It tells him little new on flat ground. The picture earns its place through fires and hills.

### What he sees
| On the glass | What it means |
|---|---|
| **Amber to yellow** | It warms him. Yellow is warmer. This always means the same |
| **Green-blue** | The warmest of the open ground. It still cools him: slowly by day, **fast at night** |
| **Dark blue to violet** | The coldest ground on the glass, mostly high and windy |
| **Amber at the rim** | Something warm, farther than the map hears. Only the side |

- **No red and no white in the heat.** Red stays for machines, and white light for the Watcher.
- The arm does not make the ground brighter as it passes, except a little. A bright strip would look like warmth.
- **The fire has a new mark:** the warm ground itself, with the flame cut out of it. He sees how far it warms.
- When the wind makes that spot smaller than the sign, the flame sign comes back. His home must always read.
- He, his home, machines and north are in both pictures.

### The loop it makes
1. He sees amber at the rim. Something is warm there.
2. He walks that way. It costs him warmth.
3. Within 80 m the amber turns into a place with a size.
4. He finds a wreck that burns, a fire, or something else.

### How he turns it over
- **Left click, with the map open.** My pick. The mouse wheel already zooms there, so his hand is on the mouse.
- The arm paints the new picture over the old one. That takes one turn, 4 s.
- The map opens with the picture he used last.
- To check in the game: a left click must not fire the gun while the map is open.

### What it must not give away
1. **The Watcher.** Never, not even as a cold or a warm spot.
2. **Machines he cannot hear.** Their heat is not drawn. Otherwise this picture beats the radar, and a moving amber spot would tell him everything.
3. **What the warm thing is,** and how far. The rim shows a side only.
4. **Frozen soldiers and loot.** They are as cold as the snow.
5. **Shelter in a wreck he has not been to.** It shows only the ground outside.

In a blizzard it reaches half as far, as in UI-MAP-2, and the amber at the rim goes.

### With the radar study
The colours and the red dots are the same in the tube and in look 1. Look 1 adds rings, metres and a box on the nearest machine.

Version 1, for comparison: [1_warmth.png](1_warmth.png).

![Machines as dots](2_machines.png)

## 2. Machines as dots (the director said yes)

### Cons first
- **Not in the game today:** the map, its line and the dots.
- **The dot is where the machine was** when the line passed. That is up to 4 s ago. A fast one can be somewhere else.
- **All machines look the same.** The old red sign had one shape for all too, so nothing is lost. But nothing is gained.
- Dots closer than 4 to 6 m run together. He sees "many", not a number.

### How it works
- The line passes, and the dot flashes: 30 px, pale red.
- After about 0.7 s it is 18 px, after 2 s it is 12 px. It waits there for the next pass.
- **It never goes out.** We said a machine that is heard must always be on the map. So it gets smaller, and keeps its red.
- It jumps to its new place only when the line passes again.

| | What he reads |
|---|---|
| 1 | One dot, one direction |
| 8 | Four together, two together, two alone |
| 30 | Five groups, and the gap he can run through |

With the old sign, 30 machines are one red heap in each place. See the picture.

## Question for the director
**Answered on 25 Dec: yes, this is the thermal picture he meant.** Without the old hatch, nothing on the map says which ground kills him. If he wants that back, I can put one thin line round that ground. Reasoned, not drawn.

## What is real, and what is a guess
- **Real, from the game:** how far a fire warms (12 kW reaches 7 m, `Burn.cs`), and what wind does to it (`BurnSettings.cs`: 0.45 kW lost for each m/s). **Corrected after the Checker's note:** the warm spots at night were a little too big. The air and the wind come from Systems' `cold_rules.py`.
- **The stretch of the blues is my choice.** The degrees under it come from the rules above.
- **My guesses:** the burning wreck (40 kW), the shelter behind it and behind his camp, the warm places at the rim, and how far the rim may see. I also guessed how many metres one step of the height picture is, that the lowest ground on the glass is height zero, and where the wind comes from.
- He wears the first clothes in all pictures (+6 degrees).
- The ground is the real height picture of seed 1. I placed every mark on it.
- Stills only. I have not seen it move, not even as a small film.
- The day and night worlds are real game stills. He is pasted in.
- **Contrast,** the lowest of six moments in four lights: a machine alone 3.6, his home 6.2, he 12.2. The new fire mark: 4.8 in one day picture. My floor is 3. That is version 1.
- **Version 2:** the lowest separate machine dot is 3.3, over four moments by day and six at night. His home is 4.7 by day, his flame 6.3 at night, he 12.2. Two dots that touch, just lit, measure 2.8, because the neighbour is red too. By eye they are the clearest thing on the glass.
- I did not measure look 1 with the thermal ground. By eye it is clear.
- In the picture with 30, single dots measure down to 2.3, because their neighbours are red too.

Whole screen, still with the warmth of version 1: [night, eight machines](3_whole_screen_1080p.png). Scripts: `tools/ui-mockups/ui_map_4.py` (thermal), `ui_map_3.py`, and two small openings in `ui_map_2.py` for it. I compared one old picture: it comes out the same.
