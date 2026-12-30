# BUILD-RESEARCH-1: Valheim's building and Minecraft's fences and walls (Office Coder, 30 Dec)

The director ordered: "do deep research on valheim building mechanic and minecraft fence system". Rules and method only, to feed BUILD-SYSTEM-1. No art, no pictures.

## For the director, in plain words

**What we take**
- **Valheim's support colour.** Every piece shows how much hold it has left: blue on the ground, then green, yellow, orange, red. Red means nothing more can hang off it, not that it is breaking. Our ghost can show the same before he places a piece: the squares of reach it has left (1 without a beam, up to 3 along one).
- **Valheim's way of thinking about support** fits your rule. Each material has a strength. Every piece up or out uses some of it. Going sideways uses more than going up.
  - Your rule ("without beam 1 square, with beam 3, other materials further") is the same idea counted in whole squares, which the player can count with his eyes.
  - Valheim's numbers are fractions, and players say they can't predict them. Whole squares are better for us.
- **Posts sunk into the slope.** Valheim players found that this is the way to build on uneven land: posts set deep, a level floor on top. That is your column that sinks, and it confirms the land doesn't need changing. Valheim has a hoe that flattens the land; we don't take it.
- **Minecraft's fence height trick.** Fences, walls and closed gates look 1 block tall but block bodies as if 1.5, so nothing jumps them. We have no jump today (GUESS), but the climbing machines and a later jump would need the same thought.
- **Minecraft's wall joining** is already our wall since 20 Dec: a post alone, arms to the neighbours, no post in a straight run, a taller wall where something sits on top. Two small differences are written below. A gate would follow Minecraft's simple rules: it swings away from the player, has no collision when open, and joins walls.

**What we leave**
- **Valheim's 22.5° turns:** you chose 15° per build. We leave that, but the research supports keeping a line-up toggle: Valheim players complain about lining things up.
- **Valheim's free placement** (Shift to place without snapping): we stay on the grid.
- **Valheim's "rain wears wood to half":** we have no weather wear on pieces; a later choice.
- **Minecraft's stepped fences on slopes:** each fence stays level and a hill becomes a staircase of posts, which leaves gaps on the steps. Our sunk columns answer slopes better.
- **Minecraft's different fence families** (wood against nether brick): players complain the joining rules are inconsistent. One rule for all our pieces is better.

**Why:** both games show players like a rule they can read with their eyes, and complain when it's hidden (Valheim's support numbers) or inconsistent (Minecraft's fence families). Your whole-square reach and one joining rule are the readable kind.

## Sources and how sure
- Each fact below is READ with its source key, or REMEMBERED (my own knowledge, not checked).
- The full notes, a line per fact with links, are in the Office notes folder (build-research-facts.md, 30 Dec).
- The Valheim fandom wiki refused automated reading and Reddit couldn't be reached, so the Valheim numbers come from pages that say they copied the community wiki or the game files.
- Players' views are THIN: two Steam threads, a feedback site, bug titles and search summaries. No Reddit, no reviews.

Source keys:
- [GV] https://gamever.io/knowledge-base/why-your-valheim-build-collapsed-stability-support-and-the-numbers-behind-it (no version; from the community wiki)
- [PG] https://physgun.com/tools/valheim-build-calculator/ (from the game files, Valheim 1.0.15)
- [TS] https://thunderstore.io/c/valheim/p/VentureValheim/Cornerstone/ (a mod's list of the game's defaults, no date)
- [TG] https://timesaver.gg/blog/valheim-building-guide-base-building-tips (patch 1.0.20, Oct 2026)
- [CLICK] https://www.theclick.gg/structural-stability-in-valheim/ (Nov 2026)
- [RAYS] https://gamever.io/knowledge-base/the-17-rays-how-valheim-decides-whether-you-are-sheltered
- [ST1] https://steamcommunity.com/app/892970/discussions/0/3144053275967089472 (2021)
- [ST2] https://steamcommunity.com/app/892970/discussions/0/4627984302713366787 (2021)
- [MCW-F] https://minecraft.wiki/w/Fence
- [MCW-W] https://minecraft.wiki/w/Wall
- [MCW-G] https://minecraft.wiki/w/Fence_Gate

Versions: the Valheim pages read cover patches 1.0.15 to 1.0.21 (2026). The material numbers match older guides, except one disagreement noted below. Minecraft is Java Edition, current, with Bedrock noted.

## 1. Valheim: support (structural integrity)
- **Grounded:** a piece touching the land, a rock or a tree has full support and shows blue. READ [GV] [ST2], and [CLICK] in general words.
  - Ours: rock is the only foundation (your rule); the ground itself holds a column.
  - Valheim's trees as ground: we leave it. Our dead trees fall, burn and are cut.
- **It flows through snapped pieces:**
  - each piece is capped by its own material's maximum;
  - it breaks at or below its minimum;
  - there is no weight limit (one piece can hold any number).
  - READ [GV] [PG]; the cap and no-weight points are one source each [GV].
- **Material strength** (maximum / loss per piece up / loss per piece sideways), READ [GV] [PG] [TS], all three agree unless noted:
  - wood: 100 / 1/8 / 1/5;
  - core wood (log beams): 140 / 1/10 / 1/6;
  - stone: 1000 / 1/8 / 1, so stone cannot reach sideways at all;
  - iron-banded wood: 1500 / 1/13 / 1/13;
  - black marble: 1500 / 1/8 / 1/2;
  - Grausten: 2000 / 1/10 / 1/3 by [GV] [PG], but 1/6 by [TS]. They DISAGREE; I trust the two that read the game files.
- **The formula is unsure:**
  - one calculator multiplies the loss per piece, so wood goes 17 pieces up [PG];
  - a guide's column heights (16 m wood, 24 m core wood, 50 m iron, one source [TG]) fit a fixed loss per piece better;
  - players say "about 5 or 6 pieces" before red [ST1] [ST2].
  - Even the fans can't agree how far wood goes. That is the case for your whole squares.
- **Against ours:**
  - Sideways costs more than up in Valheim (wood 1/5 against 1/8). Your rule says the same: 1 square sideways without a beam, while columns stack.
  - Stone that can't reach sideways matches your rock: one full block, a foundation, not a beam.
  - Valheim's later materials reach further, as your "other material might be able to go further". A per-material reach in squares is the readable form.
- **Updates:** up to 50 pieces every 0.5 s, one source [TG]. Breaking one piece can bring down the rest [GV] [CLICK].
  - Ours: the 20 Dec rule already drops the units that lost their hold one at a time, with a creak first (GridBuild.cs, FLOOR-1).
  - Valheim gives no warning; ours is better there.

## 2. Valheim: seeing it
- **Colours** on the hovered piece, with the hammer out: blue, green, yellow, orange, red. READ [CLICK] [ST1]; several guides agree on the order.
- **Red** means no support left to build further from; the piece itself may stand [CLICK] [ST1]. Some guides say "about to fall".
  - Even the colour's meaning is unclear to players. Ours should say it in words on the ghost ("reach left: 1").
- **Colour and health are separate.** A wet or damaged piece is repaired; a red piece needs more support [CLICK].
- **Players' complaints** [ST2]: the rules aren't told in the game, people learn from videos, and pieces that look supported still break.

## 3. Valheim: snapping and turning
- **Snapping:** pieces snap to points on nearby pieces. Holding Shift places freely. READ: search summaries plus [TG], three agree.
  - Choosing a snap point by hand came in 2023 (https://www.pcgamesn.com/valheim/building-snapping-update). Its keys are REMEMBERED only.
  - Players place a throwaway piece just to get a snap point, then remove it: a known annoyance (Steam threads).
  - Ours: the grid square is the snap, so we have nothing like this. Good.
- **Turning:** only round the up axis, 22.5° a scroll step, 16 to a turn, with no finer step without mods. READ: three mod pages describe the game this way; all are mod pages.
  - Ours: 15° per build, your pick, which stays.
  - Many mods add finer steps and line-up, so players want both. That supports the line-up toggle.

## 4. Valheim: uneven ground
- **Posts sunk into slopes** are the players' foundation: vertical and 45° posts driven in, a floor on top. READ: Steam threads and two guides in search, agreeing.
  - Placed pieces may stand partly in the ground. REMEMBERED; one guide says half-buried stone blocks make good slope foundations.
  - Ours: your column 1 or 2 tall that sinks is the same answer, inside the grid.
- **The hoe** flattens the ground to the height of the player's feet, about 1 m a pass; raising ground costs stone. READ: two guides in search, not opened.
  - Ours: we leave it; you dropped land changes.

## 5. Valheim: range and shelter
- **Workbench build range:** 20 m. READ by several guides ([TG], PC Gamer, allthings.how).
  - +4 m per upgrade up to 36 m: one source [TG].
  - Building outside the circle while standing inside it: one source.
  - Ours: the bench is a 1x2 grid piece (your rule), and GridBuild's aim reach is 9 m (GridBuild.cs:48 reachM, read 30 Dec on trunk db621ca97). A bench range would be a new rule; Valheim's 20 m is the one example.
- **Shelter:**
  - Valheim's cover is 17 rays, 30 m long [RAYS], one source.
  - Crafting and repair need a roof plus 70% cover, a bed 80% [RAYS], agreed by a guide.
  - Open framework is no roof [RAYS] [ST1].
  - Fires go out if the smoke can't get out for 4 s [RAYS], one source.
  - Ours: the roof is one ray straight up (ROOF-1), and wind shelter is side rays.
  - Valheim's smoke rule would be new for us. GUESS: it could cost a day; it punishes fires indoors, which our cold needs.
- **Weather wear:** unroofed wood loses health in rain, never below half [TG] [CLICK]. Repair costs nothing.
  - Ours: no wear today. Leave it.

## 6. Minecraft: fences
- **What a fence joins:** other fences of its family, gates, and solid block faces.
  - All woods join each other; nether brick fences don't join wood fences, yet do join wood gates. READ [MCW-F], agreed by a second site.
  - Fences don't join walls (READ [MCW-W]), and don't join glass panes (REMEMBERED).
- **Shape:** one post plus one bar-pair arm to each joined side. Single, straight, corner, T and cross are all "post + 1 to 4 arms". READ [MCW-F] (the states); the shape REMEMBERED.
- **Against ours:** our wall piece is Minecraft's wall rule, not its fence rule. See 7.
  - Fence lesson: players complain the joining rules differ between families (feedback.minecraft.net; bug reports MC-197992, MCPE-188800).
  - We have one family, and it should stay so: every post, wall, stair and later beam side either joins or doesn't by one rule.

## 7. Minecraft: walls
- **The post:** a centre post shows at an end, a corner and a T, and when something sits on top (a torch, banner, sign, plate). A straight run of two opposite sides has no post, and neither does a four-way cross. READ [MCW-W]; a second site disagrees on the cross, and I trust the wiki.
- **Tall sides:** a side becomes tall when a block above covers it, otherwise it stays low. Since 1.16 stacked walls have no gaps. READ [MCW-W].
- **What walls join:** walls, gates, solid faces, glass panes, iron bars. Two walls set diagonally block passage, which fences don't. READ [MCW-W].
- **Against ours** (GridWall.cs:7-11 at trunk; built on your yes of 19 Dec):
  - Alone: a pole 0.5 m, 1.0 m high. A side neighbour: an arm 0.375 m thick, 0.875 m high.
  - Two opposite sides: no pole, one straight arm.
  - End, corner, T and cross: the pole stays.
  - A piece above: the arms go full height.
- **Two differences:**
  - Our cross keeps its pole; Minecraft's doesn't. Ours reads stronger, so leave it.
  - Minecraft also raises a post for a thing on top (a torch). Ours has no such things yet.
- **Diagonals:** Minecraft's diagonal walls block passage. Ours: a piece joins only 4 ways (GridBuild works out neighbours on its level). GUESS: two diagonal pieces leave a gap a machine's 1 m map would treat as open; worth one line in BUILD-SYSTEM-1, part 5.
- **Slopes:** with a sunk column under each piece, the wall on top stays level while the column takes the slope. Minecraft has no answer here; see 9.

## 8. Minecraft: height and gates
- **Height:** fences, walls and closed gates block bodies to 1.5 blocks but look and aim as 1 block, so nothing jumps them. READ [MCW-F] [MCW-W] [MCW-G] and two more, all agreeing.
  - Exceptions: spiders climb, skeletons shoot over [MCW-F] [MCW-W].
  - Ours: a 1 m piece he can stand on (GridWall.cs:12). Our machines climb and gnaw (BUILD-SYSTEM-1 rules), so height alone isn't our defence.
  - If he ever jumps, Minecraft's 1.5 trick costs us almost nothing: a taller collider than the drawn piece.
- **Gates:**
  - they swing away from the player and face the placer [MCW-G], one source;
  - open, they have no collision at all [MCW-G], agreed by a second site;
  - they change at once and push nothing [MCW-G];
  - between walls they sit lower to line up [MCW-G], one source;
  - they join fences and walls [MCW-G].
  - Ours: no gate today. A gate piece would be one more piece in the middle of a square that joins as a wall does; open, it takes its collider off. GUESS: 1 to 2 days, plus the machines' map learning an open square.

## 9. Minecraft: slopes
- No sloped fence in Minecraft. Each fence is one block on one level, so a hill becomes a staircase of posts, joined to the higher ground's side. REMEMBERED; worked out from the joining rule.
- **The step leak:** a fence one block lower than the ground beside it stands only 0.5 above that ground, so things step over it. Bug MC-3923, marked fixed against 1.10.2. READ via search summary only.
- **Players' fix:** level the ground or stack fences at drops (REMEMBERED). Mods in other games add angled fences.
- **Ours:** the vertical grid in whole steps has the same step problem. The sunk column answers it: the column goes down to the ground, the wall's top stays level.
  - Where a run of wall steps up one level, the low piece's top is 1 m under the high square's top. That is the same leak.
  - GUESS: the step needs its own rule in BUILD-SYSTEM-1, part 2. For example, a piece next to a higher one may be raised a level on a 2-tall column.

## 10. Players' views (THIN)
- **Valheim, liked:**
  - easier and freer than Fallout 4 [ST2];
  - better materials give bigger builds, a sense of progress [ST2 + search];
  - learnable once understood [ST2].
- **Valheim, disliked:**
  - the rules aren't told [ST2];
  - colours feel unreliable [ST2];
  - roofs turn red before they're done, and flat roofs only come later [ST1];
  - snap points are fiddly (Steam);
  - one thread asked to drop stability altogether (search).
  - Many mods change support, snapping, turning and rain wear (Thunderstore), a sign of demand.
- **Minecraft, liked:** automatic joining makes long fences fast and gap-free, and the 1.5 trick makes a pen real (guides).
- **Minecraft, disliked:**
  - inconsistent joining between families;
  - no way to stop joining when you don't want it (feedback post; only the creative debug stick does it);
  - surprising joins (walls rising under pumpkins);
  - players want to jump fences (feedback post, several mods).
- **For us:**
  - one readable rule;
  - say it in words on the ghost;
  - joining automatic, with GUESS: a later way to place a piece that doesn't join (Minecraft players ask for one).

## Not verified
- Valheim's support formula (multiplied or fixed loss per piece).
- Valheim's Grausten sideways loss.
- Valheim's single-source items: the manual snap keys, the stonecutter's range, +4 m per bench upgrade, the 16/24/50 m column heights.
- Valheim on Reddit.
- Minecraft fences against glass panes.
- Minecraft on slopes: no source.
