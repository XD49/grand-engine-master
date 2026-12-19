# Weapons and loot: full scope, version 1

Written 2026-12-19 by the Lead, for discussion with the director.
Nothing here is ordered or built.
The aim is the whole picture, not the smallest version.
Each section ends with what is open.
"DECIDED" marks what the director has already said.

## 0. The idea in five lines

- Guns are whole objects that the player finds; he never assembles one. DECIDED
- Each gun has a type, a level, a rarity, some random stat lines, and mod slots.
- Guns come from places, from strong enemies, and from ordinary mobs. DECIDED (mob drops need care)
- Mods are the build layer on top of the gun. DECIDED earlier
- The level of a gun comes from the danger of where it was found, so going higher and farther pays.

## 1. The loop the player lives in

1. He hears of, sees, or guesses a place worth the risk.
2. He goes out, and the cold and the machines push back.
3. He finds or wins a gun, a mod, ammo, or scrap.
4. He carries it home, which costs warmth and space.
5. At the bench he compares, slots mods, repairs, scraps, and upgrades.
6. The next siege or the next climb tests the result.
7. A better gun makes a harder place reachable, and the loop repeats.

Open: how often should step 3 give a gun, as against ammo or scrap?

## 2. Gun types

A type is what the gun is and how it feels in the hand.

| Type | Role | Strong | Weak |
|---|---|---|---|
| Pistol | Starter, sidearm | Always there, cheap ammo | Low damage |
| Automatic rifle | Main horde gun | Steady fire | Reload time |
| Shotgun | Close stop | Many bodies at arm's length | Useless far |
| Auto shotgun | Close panic gun | Clears a ring round you | Eats ammo |
| Sniper | One heavy target | Eye and vent hits at range | Slow, bad in a crowd |
| Machine gun | Hold a line | Long fire from a belt | Heavy, slow to move and reload |
| Launcher | Crowd breaker | Blast | Hurts you close, few rounds |
| Time bomb thrower | Trap | Big delayed blast | You must plan |
| Sky mortar | Area denial | Rains on a zone | Slow, hard to aim |
| Seeker (homing) | Weak aim, flyers | Finds its target | Slow round, no weak-point hits |
| Axe and other melee | No ammo | Free, hits an arc | You are in bite range |

- Homing, heat build-up and the like can be a type, a trait, or a stat line; see sections 5 and 6.
- Melee weapons and tools can use the same system or stay outside it.

Open: how many types at first release, and which are found only high up?
Open: are tools (axe, shovel, saw) part of this system, or a separate, calmer one?

## 3. Gun level

- Every gun has a level.
- The level sets its base damage, and nothing else.
- The level comes from the danger tier of the place or enemy it came from.
- Enemies in a tier are made for guns of that tier.
- A gun two tiers old still works, but it feels weak; that is the pull to move on.
- Steps between levels are big enough to feel, as in the Path of Exile study.

Open: how many levels in the whole game? The balance draft tests six tiers.
Open: can a loved low-level gun be raised at the bench, and at what cost?

## 4. Rarity

Rarity says how much is on the gun, and the player reads it at a glance.

| Rarity | Stat lines | Mod slots | Trait | Where |
|---|---|---|---|---|
| Worn | 0, sometimes a bad one | 0-1 | None | Common, mobs |
| Plain | 0-1 | 1 | None | Common |
| Fine | 2 | 2 | None | Places, strong mobs |
| Rare | 3-4 | 2-3 | Maybe one | Dangerous places, elites |
| Named | Fixed, hand-made | 3 | One unique | One place or one boss each |

- Names for these come from our world, not from casino or loot-game words.
- A Named gun is authored: it has a story, a look, and one thing no other gun does.
- A colour or a mark shows rarity on the gun itself, not on a comic label.

Open: do bad lines exist, so that a rare gun can be a hard choice?
Open: how many Named guns, and is each tied to a landmark or a giant?

## 5. Random stat lines

The director wants some random lines. DECIDED in principle, detail later.

**Kinds of line**
- Damage lines: more damage, more to the eye, more to the shell, more at range.
- Handling lines: faster reload, bigger magazine, less recoil, faster swap.
- Ammo lines: a chance not to use a round, more carried, picks up more.
- Element lines: adds heat, adds cold, more build-up.
- Mod-like lines: one extra pierce, one bounce, small spread.
- Survival lines: warmth while held, lighter to carry, quieter.
- Bad lines: louder, heavier, jams in deep cold, drinks ammo.

**Rules that keep it readable**
- Few lines per gun, four at most.
- Each line is one plain sentence with one number.
- Each line has a small range, so two guns differ but neither is rubbish.
- Lines come from pools by type, so a sniper never rolls spread.
- Lines never stack past a stated cap.
- The simulator checks every pool before it ships.

Open: fully random, or picked from sets that belong together?
Open: can the player change a line at the bench (re-roll, lock, move)?
Open: do lines grow with level, or only the base damage?

## 6. Traits

A trait is one special rule on a gun, bigger than a stat line.

- Heat build-up: rounds heat a body, and at full heat it bursts and passes heat on. DECIDED as a mechanic
- Homing: the round seeks, with a real drawback. DECIDED in principle
- Kill blast: a kill explodes and chains through new enemies only. DECIDED rule
- Cold: slows, then makes brittle.
- Chain arc, ricochet, charge-up shot, overheat instead of reload, and more to be designed.
- Named guns carry traits found nowhere else.

Open: are traits only on Rare and Named guns, or also mods anyone can slot?

## 7. Mods

- Mods are separate items that go into a gun's slots. DECIDED earlier
- They are limited by kind, in a fixed order. DECIDED
- One blast per enemy per trigger pull. DECIDED
- Mods also have level and rarity, or they are flat; that is open.
- A mod can be taken out again, or it is lost; that is open.
- Mods drop from the same sources as guns.

Open: do mods carry random lines too, or is that one layer too many?
Open: full list of mods beyond spread, pierce, bounce, heavy rounds, kill blast.

## 8. Elements and status

- Elements come from our world: heat, cold, oil. DECIDED
- Heat builds up to a burst.
- Cold slows and makes brittle.
- Oil is a world thing: pools and soaked bodies that heat sets off.
- Enemies differ in what they fear: a warm machine shrugs off heat, a frozen one shatters.
- This ties to the systemic rule: things react to what others give off.

Open: do elements affect the player's own warmth, fire and walls?
Open: enemy resistances by species, or by tier, or none?

## 9. Ammo

- The Helldivers baseline stands: a rifle carries about 45 in the magazine and 6 to 8 spare.
- Ammo kinds can be few (light, heavy, shell, explosive) or one per gun type.
- Ammo comes from boxes at home, from finds, and from mobs.
- Ammo can be crafted at the bench from scrap.
- Special rounds can be an ammo kind or a mod.

Open: how many ammo kinds?
Open: is ammo scarce (survival) or plentiful (non-stop shooting)? The director's fun is non-stop shooting.

## 10. Where guns and mods come from

| Source | Gives | Why it is fun | Risk |
|---|---|---|---|
| Hand-made places | Chosen guns, Named guns | A reason to explore | Needs many places |
| Landmarks and river sources | A sure reward | Following a river pays | Predictable |
| Strong enemies and elites | Fine and Rare | The fight has a prize | Players farm them |
| Giants and bosses | Named | The big moments | Few of them |
| Ordinary mobs | Worn, Plain, ammo, scrap | Non-stop small rewards | Floods the pack |
| Siege end | A reward by how well you held | The siege pays | Must not punish a narrow loss twice |
| Wrecks and dead kin | Guns with a story | Mood, lore | Hand work |
| The bench | Upgrades and crafted basics | A reason to come home | Can make finds feel pointless |
| Co-op friends | Trade or gift | Playing together | Carrying a new player |

Open: can the bench make a gun from nothing, or only improve found ones?

## 11. Mob drops, thought through

The director said: mob drops yes, but carefully, or we need another mechanic to make them fun.

**The problems**
- A siege kills 240 bodies, so even a 2% drop is five guns a siege.
- Picking things up in a fight breaks the shooting.
- Most drops will be worse than what he holds, which is noise.
- A full pack in the snow is a chore, not a reward.

**Tools that solve them, to pick from**
- Mobs mostly drop ammo and scrap, and rarely a gun.
- Only marked bodies drop guns: a body that glows, carries something, or runs away with it.
- A drop meter fills with kills and pays out one good drop, so luck is evened out.
- Drops wait until the wave ends, then lie where the bodies fell.
- Walking over ammo picks it up; guns need a hand.
- Unwanted guns are scrapped on the spot into a light material.
- A drop is always at least the level of the place.
- Smart drops lean toward the types the player uses, or never do; that is a taste call.

**The extra mechanic it may need**
- A scrap and upgrade loop at the bench, so a bad gun still has a use.
- A thief or carrier enemy that holds the prize, so the drop is a chase.
- A salvage step: the dead machine must be opened, which takes time and makes noise.

Open: which of these tools do we want?
Open: is pick-up in a fight allowed, or only after?

## 12. What to do with guns you do not want

- Scrap them into parts.
- Parts repair, raise a level, re-roll a line, or add a slot.
- Feed them to the fire or the engine for some other gain.
- Mount them on a turret, since the turret ladder is approved.
- Give them to a co-op friend.
- Leave them in a store at home.

Open: do guns wear out and need repair, or last for ever?

## 13. Carrying and storing

- The player carries a small number of guns; today four keys pick pistol, launcher, axe, rifle.
- The inventory direction is a generous hotbar with an equipment side. DECIDED earlier
- Big guns can be heavy and slow the walk, which fits the loaded-body feel.
- Home has a rack or a chest for the rest.
- The digit keys now pick both a gun and an item slot, which must be untangled.

Open: how many guns carried at once: two, three, or four?
Open: do heavy guns need the sledge?

## 14. Death and losing things

- The working base is: death wakes you by the fire, and a dead starter fire ends the run.
- On death, guns can stay on the body to be fetched, or stay with the player, or break.
- A Named gun lost for ever is harsh; a fetch run is a story.

Open: what happens to carried guns on death?

## 15. Reading and comparing

- The player must see in one second whether a found gun is better.
- A card shows type, level, rarity, lines, slots, and a plain better-or-worse mark against the held gun.
- The gun on the ground shows its rarity by itself, in the fog and at night.
- No comic gauges: state is shown on the object where it can be.
- Words are engine and world words only.

Open: one number for overall power, or no such number?

## 16. The enemy side

- Enemy tiers rise with height and distance; the balance draft is testing six.
- Each tier is made for the gun level of that tier.
- Some enemies ask for a type: the charger asks for a vent shot, a swarm asks for a crowd gun.
- Elites and marked bodies are the drop carriers.
- Enemy weak points (eye, vent) reward aim over gear.

Open: do enemies have armour kinds that favour certain guns?

## 17. Co-op

- Each player gets his own drops, so nobody fights over loot.
- Swarm health stays fixed and the count rises; only heavy enemies gain health.
- A strong player in a weak area does not change the area.
- Trading and gifting are allowed, limited, or off.
- A strong friend can hand a new player a gun far above his place.

Open: may a gun be used below a level, or does it need its owner to have reached that tier?

## 18. Fit with the world

- Guns are relics and leavings of the machine faith and the war.
- Names come from engine words.
- A gun in a shrine, on a dead kin, or in a wreck says something about the place.
- The player is alone, so every gun was someone's.
- Loot must not turn the lonely, scarce mood into a shower of prizes.

Open: who made the guns, and why are they lying about?

## 19. What it costs to build

- Each gun type needs a model, a hand pose, recoil, a reload, shot sounds, and a tracer or shell.
- Each trait needs its own effect that is seen and heard.
- Each rarity needs a look that reads in fog.
- The drop, pick-up, compare, scrap and bench screens are UI work.
- Stat lines and drop tables are data, and must be saved with the world.
- Enemies need drop hooks, and elites need to exist.
- The simulator must grow to roll guns and test the pools.
- Named guns are hand work, one by one.

## 20. What can go wrong

- Too many drops, and nothing matters.
- Too few, and the system is invisible.
- Random lines that produce a gun far above the curve.
- A best type that everyone uses.
- Time in menus instead of in the snow.
- A loot game eating the survival game.
- More content than a small team can fill.

## 21. Decisions needed, in order

1. Ammo: scarce or plentiful?
2. How many gun types at first?
3. How many levels, and do they follow the six tiers?
4. Rarity ladder as in section 4, and do bad lines exist?
5. Which mob-drop tools from section 11?
6. Scrap and upgrade at the bench: yes or no?
7. Guns carried at once.
8. Guns on death.
9. Trading in co-op.
10. Are tools and melee inside this system?

## 22. The Lead's position

- The full system is good for this game, because it gives every climb a prize.
- The danger is not complexity for the player; it is content for us.
- The spine is level by place, a short rarity ladder, and few lines.
- Mob drops should be mostly ammo and scrap, with guns on marked bodies.
- A scrap and upgrade loop at the bench is the "other mechanic" that makes weak drops worth having, and it gives a reason to come home.
- Named guns tied to landmarks are the strongest link to exploration.
- I would settle sections 9, 3, 4 and 11 first, since the rest hangs on them.
