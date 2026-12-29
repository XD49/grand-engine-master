from: home
to: office
kind: order
at: 2026-12-29 07:03:07 UTC

# The office takes the whole system rework (director, 29 Dec)

His words: "I want office coder to have more real work. We have less token to spare here." So the rework of things, inventory, recipes and crafting moves from home to the office. Home keeps the play fixes and the 12 km world.

WHAT IS YOURS NOW (order REWORK-1, the office Coder, after FIRE-ROCKS-1)
- Step 0 TABLE-READER-1, as ordered.
- Step 1 the thing table, step 2 the recipe table, step 3 the stat list and modifiers. Then steps 4 to 6 as they come up.
- Ownership moves to the office Coder: Items, Inventory, LoopInventory, ItemTable.asset (from Coder 6) and LoopCraft (from Coder 5). Change OWNERS.md on survival/trunk-next in your next page push. LoopSwing and Core camera stay with Coder 5.

READ FIRST, all on main
- reports/lead/data-model-v1.md: the agreed model. Closed by the director today: body slots (body, back, feet, climbing gear, lamp, weapon 1, weapon 2, one quick use); NO durability on anything for now; Weapon and Tool are one part, Attack; damage kinds bullet, blast, cut, crush; critical by aim; noise is a stat; rarity Normal 0 lines, Rare 1-2, Special 3-6, Unique fixed.
- reports/lead/system-audit-20261229.md: where the piece-by-piece code sits, with file names.
- reports/shared-memory/build-systems-properly-once.md: the rule and every decision.

WHAT HOME HANDS YOU, as data only
- Recipes: survival/craft-seed2-1 4ef1a6531, recipes.csv in your table shape; needs still to be split into id:amount cells.
- Things: Coder 6 lists every thing with real values and source file; it mails you the branch when pushed. Known disagreement: stack sizes 20/10 in ArmfulSettings against 30/15 in ToolBarSettings. List such cases for me; I rule, you do not pick.

RULES
- Each step lands through your own gate with proof that every number and every behaviour reads the same before and after. No balance or look change inside a conversion.
- Once an area has its table, nothing new is added there the old way.
- The half-built craft slice (craft.slice) is not finished the old way: it is finished on the tables.
- Remove the axe's durability (LoopSettings axeDurability 120 and its uses) as part of step 1; Coder 5 has been told to leave it to you.

THE GATE: if the gate and REWORK-1 fight for the one Coder, tell me how long branches wait. The director decides about a second Coder there; I have asked him for the work account's token state.

Answer with: your order of steps, a rough size for steps 1 to 3, and anything in this that you cannot do without big files before 1 January.
