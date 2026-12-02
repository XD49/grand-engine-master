# GM: engine-only motifs to replace the hazard stripe
**GM, 2026-12-03.** For the director's order (office rule "no hazard stripes"). Everything here is PROPOSED. Art turns the top picks into a picture card.

## Two rules the motifs have to fit
1. **Each maker keeps its own marks (ch1 truth 3).**
   - The Ancients own circles, plus signs and the **timing-mark script**.
   - The Master's work is bolted steel, boxes and welds, with **no script**.
   - Raiders are scrap, spikes and asymmetry.
   
   So the timing marks and the firing order can't become the Master's mark: they belong to the Ancients. Each motif below has one owner.
2. **The ban is on the stripe pattern, not on the colour.** The Master's yellow `#F2B226` (thin "yours" bands, "never on an enemy") is a solid colour, not a stripe. **The director should confirm** whether the yellow itself stays. GM's view: keep it as a solid accent and replace only the black-and-yellow pattern.

## The motifs (8)
| # | Motif | What it means in the world | Owner and use | Reads at PS2 pixel size | Why nobody mistakes it |
|---|---|---|---|---|---|
| 1 | ★ **The temper band**: straw → bronze → purple → blue, in four flat blocks | Steel turns these colours only when it is heated. The Master's steel has been **heated at the engine**: proof of heat, and "heat is life" (truth 2) | **The Master's mark.** It replaces the chest band and the bands on tools, walls, buildings and the gun. Ownership: "this is yours" | Four 2-4 px blocks in a row; the colour order is readable even at 8 px wide | No factory game uses temper colours. It's a real effect only hot metal makes. **Flag:** keep the purple dull (not the Seizer's violet `#A86CFF`) and the blue darker than the field blue |
| 2 | ★ **The redline arc**: a gauge quarter-arc whose last segment is red, with one tick | The needle's red zone on the Lectern (Locked dial): "past here, the god burns" (the Burnout) | **Danger and warning** signs, warning frames on the HUD, a meltdown alert, "keep out" plates | A curved arc + a red end block + one tick; reads at 12 px, and the curve stands apart from all the straight lines | Every engine has a redline, but no game uses it as its warning sign. **Flag:** in the world, red `#FF3B2E` belongs only to the Knocker, so signs use a dark painted red; UI uses its HUD red `#E8553C` |
| 3 | ★ **The bore row**: four circles in a row with bolt dots between them (a head-gasket outline) | One arm of the god: four cylinders. It is the shape of the Gasket itself | **The Ancients and the game's logo look.** On Gasket stones, temple doors and the title. A raider variant smashes one circle (see #8) | Four rings, each 4-6 px; reads as "four holes" even at tiny sizes | A head gasket is unique to engines. Our logo would be our own engine's outline, not lettering |
| 4 | **Timing marks**: a TDC arrow and notch with degree ticks along an arc | The Ancients' script (Locked look rule). Every god's flywheel carries them | **Ancient** writing: service plates, the codex ("The Service Book") page frames, temple lintels | Evenly spaced 1 px ticks with one tall arrow; a ruler that reads at any size | A flywheel timing scale is engine-only. It is already our Ancient script |
| 5 | **The firing order lights**: four dots lit in the order 1-3-4-2, shown without numbers | The Ancients' prayer (ch1). The Lectern's shift lamps and the 1-3-4-2 firing row are Locked | **Ancient** seals and the logo's animated version: the dots light in order. A "sacred" mark | Four 2 px dots; the lit pattern is readable in motion | A pattern only an engine's rhythm makes. No numerals, so it stays "no script" for the Master |
| 6 | **The crank throw line**: a stepped square-wave line (a crankshaft seen from the side) | The turning shaft that drives everything, the line shafts to every machine | **Power:** where power reaches, borders on powered buildings, UI frame edges. It's the Master's practical mark beside #1 | A 2 px stepped line; it reads like a stripe border, which is the stripe's job, but it's mechanical | A crankshaft silhouette, not a hazard pattern |
| 7 | **The cam lobe**: an egg-shaped cam profile | The part that opens a valve: the god breathing in | **Shape language:** UI buttons, the shape of a cursor or pin, the codex bullet, the logo's "O" | A 6-8 px egg reads clearly; it's rounder on one side than the other | Unique to engines; not a circle, not a shield |
| 8 | **The missing beat**: the bore row (#3) with one circle smashed, or the firing dots with one dark | The raiders' engine "missing beats" (ch5 P5-3): the nest's stolen, badly tuned engine | **Raider marks:** totems, stolen plates, nest borders. It mocks the Ancients' rite | The same as #3 with a scratched gap; the break is the read | It turns our own motif against us, so only our world has it |

## Top 3 (GM)
1. **★ The temper band** replaces the stripe as **the Master's mark**: ownership on the chest band, tools, walls, buildings and stencils. It is the most "only an engine" of all, and it says the core truth: heat made this.
2. **★ The redline arc** replaces the stripe as the **danger and warning sign**.
3. **★ The bore row** is the **Ancient identity and the logo look**. The raider "missing beat" variant comes free with it.

The other five give each owner a full set. The Master uses #1 and #6. The Ancients use #3, #4 and #5. The raiders use #8. #7 is the UI's shape language.

## Where my files use the stripe (to replace later; nothing changed yet)
| File | Line / place | Today | Suggested replacement |
|---|---|---|---|
| `engine-brief/GM - Engine details lore list.md` | l.28, player-added parts | "stencilled hazard stripes" | "a temper band (straw-to-blue) and stencilled part numbers" |
| `world-book/03 - The Grand Engine.md` | l.66, everything the player builds | "stencilled hazard stripes" | the same as above |
| `world-book/Concepts - 40 ideas v01.md` + `concepts-40-v01.json` | the top rule, and the "must keep" rule on 13 ideas (#8, #17-21, #22-24, #26-27, #33, #40) | "the yellow/black band (#F2B226)" | "the temper band (the Master's mark); solid yellow accent only if the director keeps it" |
| same | #8 Gasket footing (picture) | "bolted steel plates with the yellow/black band on top" | "...with a temper band along the top edge, and the bore row cut into the old stone below" |
| same | #17 the Master by heat | "plated coat, yellow/black band" | "plated coat, temper band across the chest" (the band could even read hotter in the hot state) |
| same | #18 crank, #20 gun, #19 lamp | "the yellow/black band on the grip / stock", "the yellow band" | "a temper band on the grip / stock / helmet" |
| same | #40 the Master's stencils | "hazard bands... yellow/black bands" | "temper bands, crank-throw borders and redline-arc warning plates" |
| same | "Left out" list | (no entry yet) | add "black-and-yellow hazard stripes (another game's signature look)" |
| `world-book/05 - Creatures and raiders.md` | l.101 | "the Master's yellow `#F2B226` is never on an enemy" | This is a colour rule, not a stripe, so it stays unless the director drops the yellow |

- **Not my files; flag to Art:** `Art - Grey-box colour plan v0.md` (yellow bands on buildings and turrets) and `Art - Logistics grey boxes s0.md` (yellow chevrons and arm bands). These are solid yellow, not stripes, but Art should check them with the new motif.
- I found no stripe in ch4, ch6, ch11 or the Lexicon in my worktree. The rule file also lists ch4, ch7 and 7b; ch7 and 7b are Art's.

---

## Lore lines for the top 3 (ready for when the director picks; PROPOSED)

### ★ The temper band (the Master's mark)
- **Who uses it:** the Master, and only the Master. It goes on the chest band, tools, the gun, the crank grip, walls on the Gasket footing, and every building the Master makes.
- **Why:** the Master's steel is worked at the Grand Engine's heat. Hot steel takes these colours on its own as it cools: straw, bronze, purple, blue. The band is not paint; it's the proof that the god's heat touched it. The Ancients never needed it, because their parts were cast. The raiders can't make it: their fires are stolen and burn wrong.
- **Codex line:** *"Steel remembers the fire that worked it. Straw, bronze, violet, blue: the colours of the god's heat, the only mark the Master needs."*
  - (Note: the codex line says "violet" for the dull temper purple; the art colour must stay dull, not the Seizer's firebox violet.)

### ★ The redline arc (danger and warning)
- **Who uses it:** everyone who has to warn. The Master paints it on plates near meltdown risks, a sealed face, and the edge of the frost line at night. The Ancients carved it on every god's dial and over the shafts down to the gods. In the UI, it's the warning frame.
- **Why:** the red zone on a dial is the one place the needle must never stay. The Ancients ignored it once, and that was the Great Burnout. Everyone in this world who has learned anything has learned to fear that arc.
- **Codex line:** *"Past the red, the god burns. The Ancients carved the arc on every dial, and then they drove past it."*

### ★ The bore row (the Ancients' mark, and the game's look)
- **Who uses it:** the Ancients. It's on Gasket stones, temple doors, service plates, and above every face of the Grand Engine. It's also the title and logo look. The raiders use a broken copy (**the missing beat**: one circle smashed) on totems and stolen plates.
- **Why:** four cylinders in a row is one arm of a god, and the shape of the gasket that sealed it. To the Ancients, it was their name and their creed in one shape: four holes, one fire, the order kept. The raiders' broken row mocks it with an engine missing a beat, the sound of their nest.
- **Codex line:** *"Four bores, one fire. Where the Ancients cut this row, the god was sealed and the order was kept."*
- **Raider variant codex line:** *"They smash one bore from every row they find. Their engines miss a beat, and they want ours to miss one too."*
