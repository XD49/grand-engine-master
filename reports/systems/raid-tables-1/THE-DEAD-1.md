# THE-DEAD-1: the bodies, and who comes for them

The table stands in the [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit), tab **The dead**.

![The dead](THE-DEAD-1_picture.png)

## Weak points first

1. **Two rules work against each other.** A raid ends only when he escapes, so he must run away from his loot. He picks up during the fight, or he comes back later.
2. **The game can draw about 800 small machines, or about 400 as heavy as final models may be.** That is CORPSE-COUNT-1, measured on a noisy PC with stand-in models. How many a raid leaves is on [SYS-BODIES-1](../sys-bodies-1/SYS-BODIES-1.md). Today the code draws at most 384. (27 December.)
3. **The new curve makes more bodies.** A siege of 3 minutes sends 203 machines. Two such fights pass 384.
4. **Loot lies until night.** The director decided it on 26 December. After a small fight that is not true: my hauler comes only for 20 bodies or more, and the rest lies on. My scavengers take some of it by day. He has not said yes or no to that. See question 1.
5. **Scavengers could become a chore.** After every fight he must guard the field or lose parts.
6. **Neither machine exists.** The hauler and the scavenger have no model, no moves and no sound.
7. **"Hauler" is now two machines.** The big raid machine has the same name. One needs a new one.
8. **There are hardly any night attacks today.** The game has two patrols on the first night, and nothing more. So "fewer" cannot be felt until they exist.

## The bodies

- A body stays, and it is the loot. (Decided.) Today it sinks away after 8 seconds.
- A whole raid of today leaves 84 bodies. Four of them hold a machine's part, with CRAFT-1's stand-ins. The charger's part comes on top.
- If there are too many, far bodies are drawn cheaply first. That the oldest body goes is now my last choice, because bodies stay (decided). See SYS-BODIES-1.

## The hauler

- It comes only at night, and it never makes a raid stronger. (Decided.)
- It comes 2 minutes after dark, to the one place with the most bodies, and only if 20 or more lie there. (Stand-ins.)
- It takes 20 bodies a minute, so a raid of 84 takes 4 minutes.
- What it does not reach lies there the next day. (My pick.)

## The scavengers

- Robots come to loot, they also roam, and he must fight them. (Decided.) That they are small is my pick.
- Two come, 3 minutes after the fight. (Stand-ins.)
- One strips a body in 30 seconds. Two of them need 21 minutes for 84 bodies, about one day.
- Each has the health of two small machines. Killed, it drops what it took. (Stand-in and my pick.)
- One pair roams by day. It bites only when he comes near. (Stand-in and my pick.)

## A taken daughter foundry

- Fewer patrols near it, fewer attacks at night, its loot, and maybe an outpost. (Decided, like a nest in Factorio.)
- Her own patrols, 800 m around her, and the night attacks she sends stop. The other daughters go on. (Stand-ins. They replace half of both in 1,500 m.)
- The whole proposal is on [SYS-DAUGHTER-1](../sys-daughter-1/SYS-DAUGHTER-1.md).
- It stays so for the whole game. (My pick.)
- Entering a running one brings a big raid at once. (Decided.) Its start level is on [the raid curve](RAID-CURVE-2.md).

## Numbers that need the director

| # | Number | Stand-in | If higher |
|---|---|---|---|
| 1 | The hauler comes after dark | 2 minutes | More time to fetch loot in the dark |
| 2 | Fewest bodies that call it | 20 | It is seen less often |
| 3 | Bodies it takes | 20 a minute | Less time to save the rest |
| 4 | Places in one night | 1 | Less loot is left the next day |
| 5 | Scavengers come after a fight | 3 minutes | More quiet time to loot |
| 6 | How many come | 2 | Harder, and loot goes faster |
| 7 | Seconds for one body | 30 | More loot is left for him |
| 8 | Health of one, in small machines | 2 | A longer fight |
| 9 | Pairs that roam by day | 1 | A busier world |
| 10 | How far a daughter's patrols walk | 800 m | More dangerous land, and more quiet land once she falls |
| 11 | Her own patrols, once she is taken | none | Less reward |
| 12 | Night attacks she sends, once she is taken | none | Less reward |

The most bodies at once is not a question of taste. CORPSE-COUNT-1 gave it: about 800 small machines, or 400 heavy ones, on a noisy PC with stand-in models.

## Questions for the director

1. **May scavengers carry loot off by day?** The first half of this question is answered: loot lies until night. With my numbers the scavengers take 52 of 84 bodies by dark, if he does not fight them. He also said that scavengers come and try to loot, and that they must be fought. My pick: yes, because then there is something to fight for.
2. **Can he fight the hauler?** Nothing is decided. My pick: no, not in tier 1. He hides and watches it.
3. **Does a taken daughter foundry stay taken?** My pick: yes.

## Not checked

- Nothing was run in the game.
- "Today" means read in the code at fbb1c412a.
