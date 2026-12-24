# UI-MAP-3: warm ground on the map, and machines as dots

**All of this is a proposal.** The tube itself is the approved one from [UI-MAP-2](../ui-map-2/UI-MAP-2.md). I changed nothing in it.

![How warm the ground is](1_warmth.png)

## 1. How warm the ground is

### Cons first
- **Not in the game today:** the whole map tube, this warm picture, and the click that turns it over.
- **On a calm day the low ground is all the same.** With clothes he is not cold there. The picture then tells him only about hills and fires.
- **A small fire keeps him warm to about 6 m by day.** In the open, in the deep night wind, it is 1.5 m at most. On a map of 80 m that is a small spot.
- Deep in the night everything is hatched but the warm places. That is true, but it is one simple message for a whole picture.
- He loses the wrecks and the metal while he looks at it.

### What he sees
| On the glass | What it means |
|---|---|
| **Amber ground** | It warms him. Brighter is warmer |
| **Plain ground, with the height lines** | He can stay 20 minutes and more. On most of it, as long as he likes |
| **Thin lines, far apart** | Slowly colder. He has more than 5 minutes |
| **Thick hatch** | He should not stand there. His warmth is gone in under 5 minutes |
| **Amber at the rim** | Something warm, farther than the map hears. Only the side |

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

### Cold ground: hatch or black
- **A, hatch: my pick.** He already knows a hatch as "you cannot" from the build ghost.
- B, black, is calmer. But black already means "too far to hear".

![Machines as dots](2_machines.png)

## 2. Machines as dots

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

## Questions for the director
1. **Do we take the warm picture?** My pick: yes, with the hatch. It gives a reason to walk somewhere at night.
2. **May the rim show a warm place far away?** My pick: yes, the side only.
3. **The dots: do they shrink but stay?** My pick: yes. The other way is that they go out before the next pass. That is more frightening, but he could miss a machine.

## What is real, and what is a guess
- **Real, from the game:** how far a fire warms (12 kW reaches 7 m, `Burn.cs`), and what wind does to it (`BurnSettings.cs`: 0.45 kW lost for each m/s). **Corrected after the Checker's note:** the warm spots at night were a little too big. The air and the wind come from Systems' `cold_rules.py`.
- **"5 minutes"** is my line. The rule under it is real: he loses 0.104 warmth a second for each degree.
- **My guesses:** the burning wreck (40 kW), the shelter behind it and behind his camp, the warm places at the rim, and how far the rim may see. I also guessed how many metres one step of the height picture is, that the lowest ground on the glass is height zero, and where the wind comes from.
- He wears the first clothes in all pictures (+6 degrees).
- The ground is the real height picture of seed 1. I placed every mark on it.
- Stills only. I have not seen it move, not even as a small film.
- The day and night worlds are real game stills. He is pasted in.
- **Contrast,** the lowest of six moments in four lights: a machine alone 3.6, his home 6.2, he 12.2. The new fire mark: 4.8 in one day picture. My floor is 3.
- In the picture with 30, single dots measure down to 2.3, because their neighbours are red too.

Whole screen: [night, eight machines](3_whole_screen_1080p.png). Scripts: `tools/ui-mockups/ui_map_3.py`, and two small openings in `ui_map_2.py` for it. I compared one old picture: it comes out the same.
