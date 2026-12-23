# Check: SYS-ENV-1

## 24 December: the ice change, second pass, `0aee84671`

**PASS.** The three facts are in, and the sums are right. The 8 m patch still needs the director's yes.

- **One line on the sheet now clashes with the line marked NEW.** "An empty pack is always silent at the edge" is true only when he is alone.
- Systems is right that a sledge in tow has no weight on ice yet. My first pass said too firmly that it breaks the edge.

## 24 December: the ice change, `7fbbd51ce`

**PASS WITH NOTES.** The 8 m patch is marked on the page and on the sheet as changed since the approval. It still needs the director's yes.

Checked: the changed lines, the sheet, and the test files on `survival/env-1` (`07e432d09`). All the test numbers match.

1. **The bad side is told only for one machine.** By the same sum, two players within 4 m of each other break a 6 cm edge (160 kg on 126). Co-op is planned (`coop-plan`).
2. **A loaded sled uses 120 of the 126 kg at that edge.** Anything beside it or towed behind it now breaks the ice. The page still says it crosses.
3. **All of this is for a 6 cm edge. The game has 7.5 cm today** (line 95). That holds 197 kg, so today neither case breaks. The page does not say it.

## 23 December: the blue flame and the rest, `ffbd20a5e`

The blue flame has since been parked by the director as an idea for later.

**PASS WITH NOTES.** All round-four points are fixed. The blue flame is honestly marked as a proposal, but on its own numbers "it wins the fight without him" is a real risk, and the brakes on the page do not remove it.

Checked: `reports/systems/sys-env-1/` at `ffbd20a5e`, page and sheet. I ran `sums.py` again. All numbers match.

## Blue flame (section 6a)

1. **"Wins the fight without him" is real on the page's own numbers.**
   - Ten small machines at the edge die in about 4 s. His rifle needs about 6 s.
   - Machines come to heat, and this fire calls them from 1.7 times as far.
   - One crate burns 2 min 45 s. That is about 40 times the 4 s a group needs.
   - Its own pass test asks for under a quarter of the kills. These numbers point the other way.
   - It clashes with a decision: "The fight is shooting, swarm and reload" (`thaw-siege-design`).
   - The page names this risk first. The sheet's catch box leaves out the rifle comparison.
2. **The breaker is a thin brake.** It is the only machine that can stop the fire. The first sieges send one breaker (`balance-tiers-coop-decisions`). Once he shoots it, nothing answers the flame.
3. **The page does not say what a small machine does when it arrives.**
   - At a wood fire it pulls burning wood out. At a blue one the 4 s figure needs it to stand still at the edge.
   - Does it stand, go for the coal, or attack the blower? `enemy-must-be-aggressive` says raiders destroy the nearest building, and the blower is one.
   - The kill numbers depend on this answer.
4. **"A wood fire does not hurt machines" strains the approved build rule.**
   - Rule: "no behaviour may ask what a thing is, only what it gives off and what it reacts to" (`systemic-game`).
   - The wind table on the same page has wood fires over 30 kW. Rule 5 makes the kind of fire decide, not its heat.
   - It is put to the director as question 1, without naming this clash.
5. **It adds nine rules and a building to fire.** On 12-12 he wanted "few, visible, natural rules", after 21 rules read as bugs (`fire-v2-direction`). The page does not mention it.
6. **Wind is left out of its fuel table.** By the page's wind table, a fire over 30 kW burns hotter and faster in wind. So 2 min 45 s is the calm-air number.

**Does it make fire less dependable? The wood fire: no.** It keeps its heat, its wind rules and its ice warnings. Two cautions:
- The blue fire hurts him at 1 to 2 m, 10 a second. A wood fire hurts him only when he stands in it. So the safe place to warm up changes with the colour.
- The page says blue is hard to see by day. Then white coals and a roar carry the warning.

**Heat dilemma:** the page says "part of an answer" and "open". That is correct. **Create demand:** it fits, once coal exists. The page says coal is not in the game.

## Ice and water

7. **An ordinary loaded pack always breaks a pond edge.**
   - The edge breaks over 230. SYS-CARRY-1's first day fills 315, and 370 with one wreck.
   - The cost is wet feet only. The page gives the 230 but does not connect it to those packs.
8. **Day length does not agree.** The page counts 10 game hours as 8 min 20 s, which is a 20-minute day. The recorded plan is 30 minutes: 20 of day and 10 of night (`first-30-minutes-plan`, `fuel-day-clock-big-rounds`). I found no later decision. On 30 minutes the crate times become 12 min 30 s and 4 min 10 s.

Fixed since the last check: creak from 90%, wind by fire size, the fire-on-ice warning, falling in only at a river mouth or a hole, jump landing, shovel, crawler on river ice, and the 12-19 rejection of weight and snow as the main fight.

Matches: the five approved answers are written as decided, on page and sheet. The build order is ice and water, stone, oil. The blue flame is marked new and undecided everywhere.
