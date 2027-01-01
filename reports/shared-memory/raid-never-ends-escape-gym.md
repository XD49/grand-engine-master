---
name: raid-never-ends-escape-gym
description: 25 Dec DECIDED - a raid never ends by killing waves, only by escape; siege + escape to be tuned together in a gym that drops back into the combined world
metadata:
  type: project
---

**25 Dec, director:** "I think the raid should never end.. we can only end in escape... However maybe we need to fine tune this later a gym or something... with setup similar to what we play.. watcher lock on to us.. the whole raid until escape... the raid we played before doesnt account the escape that much... so we can fine tune the siege raid and escape together (make it so that it can be easily combine back into combine world."

**Decided:** the raid never ends by beating waves. It ends only when he escapes (the Watcher loses him) or dies.
**Idea, not ordered yet ("later", asked the Lead's opinion):** a gym for siege + escape together, set up like the played loop with the Watcher locked on, easy to combine back into the combined world.

**Why:** the raid he played did not account for the escape; the code today stops sending waves after wave 9 and leaves the raid clock "on" with an empty world (Coder 2's trace, Swarm/RaidClock.cs).
**How to apply:** do not add a "raid won" end. Waves must keep coming until escape (how fast is his number). The gym must use the same code and the same settings as the combined world, so tuning is numbers only. Lead's proposal 25 Dec is in the park note; wait for his yes before ordering. See [[bots-check-bugs-only]], [[lab-gym-game-workflow]], [[the-watcher-idea]].

**25 Dec later:** director and Lead agree the gym WAITS until the combined world is finished and he has played it. Do not order it before. Under "raid never ends", the wave pace after wave 9 is also left for the gym; no code change to the raid end now.

**25 Dec, director, the raid curve (direction, to tune in the gym):** "I think I want the raid to always have the same curve.... so the longer we stay the same monster we see... however first tier is quite fast... but the later tier might need us to stay very long so we encounter harder enemey".
**Lead's reading (told to him, not yet confirmed):** ONE raid curve for the whole game: the same order of machines by time stayed, every raid. Tier 1's thaw is short, so he leaves early on the curve and sees only the first machines. Later tiers need a longer stay (longer thaw), so he climbs further up the same curve and meets the harder machines. Difficulty per tier = how long he must stay, not a different raid.
**Lead's cons, told to him:** every raid opens the same way (early minutes may get dull by tier 5+); staying long on purpose must never be the best way to farm drops. Numbers are his, in the gym, after the combined world.

**25 Dec, director confirmed the reading and added:** "I agree... I think moving up tier move you along the curves too". So: ONE curve; each tier STARTS further along it (and may need a longer stay). A tier = a start point on the curve + a stay time. This removes the dull-opening con. Numbers are his, in the gym.

**25 Dec, director asked:** "what if we dont build the gym but do it on top of the combine world as like a custom testing mode ?" **Lead recommended YES (waits for his confirm):** no separate gym scene; a test mode inside the combined world behind F12: start points (at the thaw / first wave / core taken) that set his place and state, quick restart to the same point, live sliders (wave pace, count, lose-sight time, tier start on the curve). Nothing to merge back, real terrain. Costs told to him: each restart loads the big world (time not measured), the start points fake the walk and thaw so the real path still needs its own bug check, and it must stay off in normal play. Still AFTER the combined world is finished and played.

**25 Dec, DECIDED:** director: "Yes inside the combined world". No separate gym. The siege + escape tuning is a TEST MODE inside the combined world, behind F12, built after the combined world is finished and played.

**25 Dec ~17:40 DECIDED:** director: "Agree with one curve with level sets how much and the place set what to come." One raid curve like a wanted level: the LEVEL sets how much pressure (how many, how often, how big); the PLACE (distance ring, [[two-tracks-up-and-out]]) sets which machines come. Attention ([[attention-follows-progress]]) is the position on the curve; escape lowers it. Lead proposal, not confirmed: bosses are hand-made and sit outside the curve or lock it. One table in the balance sheet ([[one-balance-spreadsheet]]). No code change now; tuning in the F12 test mode after he has played the combined world.

**25 Dec ~17:50 DECIDED:** each action has its own STARTING level on the curve. A later siege can start above 1 ("later it can start right at 3"); attention gained by normal exploring starts from level 1 and climbs the normal curve. Which action starts where is tuned later (a column in the balance sheet: action -> start level).

**25 Dec ~17:55 DECIDED:** director: "yes boss sit outside the curves". Boss fights are hand-made and not driven by the raid curve.

**31 Dec 2026, STAND-IN CURVE APPROVED (director: "I like your proposal. Have that as a stand in first"):** he asked for a curve where the raid slowly increases, "square curves". Lead's proposal, now the stand-in: a STAIRCASE. One level per 60 s under the Watcher's raid, flat inside a level, each step up announced by a sound + seen sign. Machines per minute by level 1-8: 6, 12, 22, 36, 54, 76, 102, 132 (= 4 + 2 x level²); tops out at level 8 and stays (raid never ends). Waves every 20 s, a wave = a third of the minute's number; big swarm one every fifth wave. Escape: each 10 s unseen drops one level, zero = raid over. Start level per action is a column (sleeper siege stand-in 1; raise to 2-3 if the fastest thaw is too soft). Level = how much; place = which machines. Fire size sets how far he climbs: biggest fire ~level 2, middle ~6, small ~8 (thaw minutes 2 / 6 / 8.5 are test stand-ins). Lead's cautions told to him: numbers NOT checked against the raid he played and liked (Coder 3 measures it first, step 0); a flat minute may feel dull at low levels (fix = shorter early steps, not a smooth ramp). Ordered at Coder 3 as RAID-CURVE-1, `raid.curve` OFF, sheet `raid_curve.csv`, after the joint-15 list; not in the forest's first draft. All numbers his to tune.

**1 Jan 2027 CORRECTION (director, death rule):** a raid does NOT end when he dies. Any "or dies" above is overruled. Machines hunt about 60 s where he fell (stand-in), then go back; he wakes at the hull; body and core lie where he fell. See [[death-body-keeps-loot]].
