# UI-AMMO-2: glowing lines for ammo (23 Dec 2026)

Pictures only. Nothing was built in Unity. Checked against locks: nothing there covers ammo, belt or magazines.

## The short answer

- The glowing line works on the belt.
- It does not work on the magazine in the rifle, because the stock hides that magazine from our camera.
- My answer: show the loaded magazine's line on the **end of the stock**, which faces the camera.
- My pick is **c**: lines, plus a number only in the last 10 rounds.

## Pages

1. [Belt, four lights, 6 / 3 / 1 / 0](1_belt_lines.png)
2. [The line on the rifle](2_line_on_the_rifle.png)
3. [Three versions to pick from](3_three_versions.png)
4. [Reload](4_reload.png)
5. [Problems and answers](5_problems.png)

## Can it be read? (1080p, our real camera)

| What | Size on screen | Can he read it? |
|---|---|---|
| Magazine in the rifle | 0 px seen aiming, 6 px not aiming | No |
| Line on the stock end, full | 34 px tall aiming, 32 not aiming, 3 wide | Full, half and red: yes. Exact count: no |
| One round on that line | 0.7 px | No |
| Red part at 10 rounds | 7 px | Only if he looks at it |
| Spare on the belt | 39 px tall, 3 wide; the two at the far edge 1 to 2 wide | 1 to 3: yes. 6: as "3 + 3" |

- The stock end stays in view looking 15° up and 35° down while aiming (31 to 37 px).
- The top of the stock is worse: 23 px aiming, and 17 px when looking down.
- "Can he read it" is my judgement from the pictures. Nobody has played it.

## Problems, cons first

- **Red at 10 is tiny.** The dry tick sound must carry the warning too.
- **White snow kills the glow.** The dark magazine shape does the work there, so the magazine must be dark.
- **Which hip: right.** Aiming, the left hip hides three of six. Facing straight ahead, the two hips are about equal. If he twists the other way, the right hip loses two.
- **Right hip costs animation.** His left hand must reach across his body. The reload clip may need changing.
- **Seen through his body.** The glow must be part of the magazine model, never a mark drawn over the picture.
- **Blob at night.** Screen glow starts at brightness 0.95. The lines must stay under that.
- **Six at a glance.** Two groups of three with a gap. He uses the ones hardest to see first.
- **Same orange as warmth.** The amber warmth tube is switched off in the game now (since 14 Dec). If it returns, it needs another place or colour.
- **Climbing.** The spares on the right hip still read. The rifle line does not, because the stock end points down. He cannot shoot then, so I accept it.

## The three versions

| | Con | Pro |
|---|---|---|
| a. Lines only | He cannot tell 14 from 20 | Cleanest screen |
| b. Number while aiming | The number does the work; the line is mostly for looks | He always knows |
| **c. Number in the last 10 (my pick)** | Something pops up mid-fight | Number only when it matters |

If c feels too blind in play, b is a small change.

## What each version needs

**Art, same for a, b and c**
- A belt with six holders on the right rear hip, 3 + 3.
- A dark magazine model, thin edge facing out, with a 10 cm x 0.8 cm strip in a dark recess.
- A 9 cm x 0.85 cm strip in a dark recess on the end of the rifle stock.
- One amber, the game's own (0.95, 0.5, 0.08), and one red.

**Coder, a**
- Show or hide six belt magazines from the spare count.
- Shorten the stock strip with the rounds left, red at 10 or less, dark at 0.
- Reload: strip dark, one spare brightens, it goes, strip lights and settles.
- Cap the strip brightness under the screen glow limit.
- Hide the old ammo text.

**Coder, b:** all of a, plus a number by the aim point while aiming.

**Coder, c:** all of a, plus the same number only at 10 or less.

**Animation, all three:** check the reload hand reaches the right hip.

## What is real and what I drew

- Real: the places, his body, both rifle poses and the climbing pose are Unity stills.
- Pasted: his body is cut from a daylight playground still and re-lit by me to fit each place.
- Drawn: belt, spares, every line, the glow, the aim mark, the numbers and the warmth tube.
- Computed: line sizes come from the game's camera numbers and the rifle's real box sizes.
- Approximate: I fitted the rifle's pose to the stills (0.85 and 0.82 overlap). I estimated his hip size and 38° body turn. Expect a few px of error.
- By eye: the spares in the climbing picture.
- Reload uses the aiming still. The hands and the lowered rifle are not shown.

Script: `tools/ui-mockups/ui_ammo_2.py`, camera maths in `ammo_view.py`. Source stills in `_raw/`.

## Fonts (added 23 Dec)

**My pick: B612 Bold, with a thin dark outline.** It was made for aircraft cockpit screens.

Pages:

6. Type in real use, four lights: [part 1](6_type_in_use_part1.png), [part 2](6_type_in_use_part2.png)
7. [Can the digits be told apart](7_digits.png)
8. [What type needs on snow](8_on_snow.png)
9. [Phone size](9_phone_size.png)

### Where we show type today

- Rounds by the aim point: 40 px bold, plus the words "RELOADING" and "EMPTY".
- Item bar count: 21 px. This is the smallest and hardest place.
- Pick-up prompt: 30 px in my mock-ups. The search test text in the build is 15 px.
- All of it uses Unity's built-in plain font, which has the same shapes as Arimo.
- The Tab test panel is not for players, so I left it.

### The six, cons first

The last four columns show the share of the ink that differs between two digits, so higher is better.

| Font | Con | Pro | 1/7 | 3/8 | 6/8 | 0/8 |
|---|---|---|---|---|---|---|
| Arimo Bold (the plain control) | No character; looks like a test build | Every word reads | 61% | 28% | 24% | 30% |
| **B612 Bold (my pick)** | A bit soft and round: instrument, not worn metal | Strong strokes, open 3, steady while counting | 60% | 51% | 34% | 35% |
| Barlow Condensed SemiBold | Narrow: its 6 and 8 are the most alike | Least room; you approved it on 2 Dec for the old screens | 52% | 44% | 17% | 26% |
| Routed Gothic | Thin, fades first; the widest | Closest to the Frontier control panel | 71% | 48% | 28% | 44% |
| Share Tech Mono | Feels like a computer | Steady while counting; suits an old screen | 62% | 41% | 32% | 26% |
| Allerta Stencil | Cuts make words busy; a small 8 looks broken | Strongest flavour; best 6/8 and 0/8 | 71% | 44% | 43% | 61% |

- The percentages are a rough shape check, not a reading test. They favour thin strokes.
- I would keep stencil type for painted plates in the world, not for the screen.
- Picking B612 replaces the Barlow Condensed approval for these marks.

### Outline or backing on snow?

- Yes, it needs one. Plain light type is lost on snow, and the soft shadow I used before is weak.
- My pick is a 2 px dark outline.
- A dark plate reads best, but it puts a box beside the aim point all the time.
- **The aim mark needs the same outline.** Without it, it nearly vanishes on snow.
- The item bar count already sits on a dark slot, so it needs nothing.

### Licences

All six are SIL Open Font License 1.1: free in a sold game. The licence text must ship with the font, and the font may not be sold alone. Nothing was paid for.

| Font | Source |
|---|---|
| Arimo | github.com/google/fonts, ofl/arimo |
| B612 | github.com/google/fonts, ofl/b612 |
| Barlow Condensed | github.com/google/fonts, ofl/barlowcondensed (already in `fonts/`) |
| Routed Gothic | github.com/dse/routed-gothic |
| Share Tech Mono | github.com/google/fonts, ofl/sharetechmono |
| Allerta Stencil | github.com/google/fonts, ofl/allertastencil |

Files and licence texts are in `_fonts/`. Nothing was put in `GrandEngine/Assets`.

### What is real and what I drew

- Real: the four places. The crewman is Art's grey box, pasted in and re-lit.
- Drawn: all type, the key, the aim mark and the item bar. Unity may draw edges slightly differently.
- All digits are set to the same height, so no font wins by being bigger.
- I painted out test text in the snow still. The mannequin at its right edge belongs to that still.

Script: `tools/ui-mockups/ui_fonts_1.py`.

## Questions for the director

- Ammo number: a, b or c?
- Font: B612 Bold, or another of the six?
