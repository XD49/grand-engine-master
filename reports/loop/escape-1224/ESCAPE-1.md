# ESCAPE-1: why he dies on the way out (siege gate, line 5)

Raid coder, 24 Dec 2026. Read from the traces of 24 runs of 23 and 24 Dec: `../raid-faults-1224/siege_escape_runs.txt`.

**Short answer: it is mostly the gate's bot, not the game. Of six deaths I have a trace for, four are the bot standing still against a steep bank, one is the bot running blind into a crowd, and one is a fair death. The fix is on survival/env-1. survival/one-1 still has the old blind bot, so its line stays red until the play branch takes env-1.**

## What I do not know

1. **This line does not test the walk the director will play.** It tests the first raid's rules: 150 m from the sleeper he has escaped, and the carried core draws the swarm to him. With the Watcher's raid on, the core is silent and there is no 150 m rule. That walk has no gate yet.
2. **The three red runs on one-1 have no trace.** I did not see how he died there. I say "the bot" because the same bot, blind, died the same way here.
3. **The bot does not shoot and does not dodge well.** A man will do both. So the bot's numbers say nothing about how hard it is.
4. **It was run on the flat siege field.** Not on the crash world's land.

## The six deaths with a trace

| Bot | Killed by | How far out he got | What stopped him |
|---|---|---|---|
| Blind | The breaker | at least 44 m | Ran in one straight line. The trace stops at 19 s with 36 health; he died after that |
| Sees machines | Machines, 8 bites | 14.8 m | **A steep bank.** He stood there for 10 s, from 6 s until he was dead at 16 s |
| Sees machines | Machines, 8 bites | 14.8 m | Slowed at 10.7 m, where the bites began: 5 bites before he reached **the bank** |
| Sees machines | Machines, 3 bites, after a breaker hit of 45 | 14.8 m | **The bank** |
| Sees machines | Machines, 7 bites | 14.8 m | **The bank.** Logged: 3.3 m up within 2 m, W held |
| Sees machines and banks | The breaker | 21 m | Two breaker hits (45 and 27) and one bite. A fair death |

- **The bank was logged in one of the four runs** (the one with 7 bites). In the other three I read it from the same distance, 13 to 15 m out.
- **Four of the six end at one place:** the same bank, 14 to 15 m out. He held W against it until they came. A man would walk round it.
- The gate prints "35 m from the sleeper" for each death. That is where he woke, not where he died.

## How often, by bot

| The bot | Died |
|---|---|
| Blind, straight line (3 of 7 before, 3 of 4 on one-1, 1 of 4 here) | 7 of 15 |
| Sees machines, not banks | 4 of 10 |
| Sees machines and banks (on env-1 now) | 1 of 10 |

## What is true for the game

- **The first 10 to 20 s decide it.** Five of the six died within 18 s and within 22 m. Only the blind bot died further out. Machines stand 8 to 18 m from him when he takes the core.
- **He starts the run hurt:** health 82 to 99 before the first step.
- **One bite costs 14, one breaker hit 45.** So a hit and three bites (87) kill him from 82, where that run started. From full health he has 13 left.
- **If the director holds W against that bank with machines behind him, he dies too.** It is a place on the siege field, not a rule. In the crash world, look at the ground round the sleeper: a steep bank on the way out does the same.

## What to do

1. **Coder 3 takes env-1 into the play branch.** It brings the bot that looks (07e432d09, cfe1b3254) and the breaker's slope fix (37a1c3e91).
2. **A gate for the real walk:** take the core with the Watcher's raid on, walk 150 m, on the crash world's land. It can only be made on the play branch.
