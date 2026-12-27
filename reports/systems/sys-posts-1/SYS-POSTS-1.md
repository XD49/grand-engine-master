# SYS-POSTS-1: posts that stand in the ground, and the foundation block later

26 Dec 2026. Mended after the Checker's notes. A proposal on paper. Nothing is built, and nothing is built before the director has played the combined world.

![posts](SYS-POSTS-1_posts.png)

## Weak points first
1. **Valheim has no depth rule.** There a post only has to touch the ground. "Dig into the ground" is the director's own step further, so Valheim does not prove that it is fun.
2. **The rule makes a decided thing narrower.** On 20 Dec the director decided floors on any wall height with a reach of 3 m. Today one lone column of any height gives reach 3. Under this rule a lone column over 4 m gives 2 and over 8 m gives 1, on flat ground too. This is question 3.
3. **The length rule can be passed for double the sticks.** Two columns side by side tie each other all the way up, so they keep reach 3 at any height. I would leave it: a thicker post is a fair price. But then the rule is only about thin posts.
4. **Posts are cheap, so a slope costs him little.** Under a 6 x 6 m floor at 35 degrees I count 36 sticks of posts and 72 sticks of floor. If a slope should feel like hard ground to build on, the price will not do it.
5. **Weight does not count.** A post holds floor by distance, never by load. A tall tower full of machines on four posts would stand. Valheim is the same.
6. **The room under a floor is a hiding place for the swarm.** They can bite the posts from below, where he can not see them. This may be great or annoying. Only a play tells.
7. **Today's grid can hardly be used on a slope.** By my sum a square is refused above about 10 to 15 degrees. The grid must first learn to hang in the air over a slope. That is real work for a coder.
8. **All limits are mine and worked out by hand** (`posts.py`). I did not run the game.
9. LD's count of 25, 35 and 45 degrees is not on main yet, so I could not compare.

## 1. How Valheim does it
| | What it does | Source |
|---|---|---|
| Start | A piece that touches ground, natural rock or a tree has full support. | [1] |
| Loss | Each piece further away has less. Sideways costs more than upward for wood. | [1] |
| End | A piece at its lowest limit breaks, and what hangs on it follows. The game counts again every 0.5 s. | [1] |
| Material | Wood starts at 100, core wood 140, stone 1000, iron 1500. | [1] |
| Height | By my sum from these numbers: wood 16 m, core wood 24 m, iron 50 m. | [1] |
| Sideways | About four 2 m wood beams, so about 8 m. My sum, rough. | [1] |
| Stone below wood | The wood starts again with its own full support. This is why players build on stone. | [1] [2] |
| Load | Does not count at all. | [1] |
| What he sees | Colours: blue on the ground, then green, yellow, red near the limit. | [2] [3] |

**On slopes** players raise or level the ground with the hoe, or keep the uphill side near the ground and put longer posts downhill. I have this only from the text of a search result, not from a page I read.

**Worth taking:** support that thins out with distance, and stone that starts it again.
**Not worth taking:** hidden numbers with four decimals. Ours can be counted by eye in whole pieces.

## 2. The rule for us
**A post holds as well as the ground it stands in. How well it holds is how far a floor may reach out from it.**

Today every floor piece holds up to 3 pieces out from a wall top. That rule stays. Only the 3 may become smaller.

### What ground
| Ground | What the post does | Reach |
|---|---|---|
| Frozen earth, rubble | Goes in at least 0.5 m | 3 |
| Rock, with a stone foot | Can not go in. Two stones wedge it | 3 |
| Bare rock, or lake ice | Only stands on it. My reading, question 2 | 1 |
| Snow | Nothing. The post goes through the snow until it meets ground | none |

- **He does not dig the hole.** The post is driven in as he places it, with a few heavy blows. A hole dug by hand for every post would be a chore.
- **The post is the same 1 m pole that exists.** The lowest one grows a foot that goes 0.5 m into the ground, and the foot costs nothing. So a 1 m wall on flat ground is still one piece and 3 sticks, as today.
- **Low walls do not change** on earth or rubble. On bare rock or ice a wall still stands and stops wind, but a floor on it reaches only 1.
- **Digging the earth away from a post takes its hold.** If less than 0.5 m is left in the ground, its reach goes to 1. He can already dig next to a post, so this comes from the world and is not a new rule.
- **Lake ice** breaks and melts. A house on it is his own choice.

### How much one post carries
| Reach | One post alone holds | A 6 x 6 m floor on four posts | The same, one post broken |
|---|---|---|---|
| 3 | 25 pieces | all 36 | 3 fall |
| 2 | 13 pieces | all 36 | 7 fall |
| 1 | 5 pieces | only 20 of 36 | 5 more fall, 15 are left |

- **At reach 2 nothing falls by itself.** The floor only loses more when the swarm gets one post. That fits the raid he liked.
- **At reach 1 the floor does fall.** If all four posts drop to 1, because he dug their feet free or lost a tie, 16 of 36 pieces come down with no post broken.
- These are floors on four equal posts. One weak post among good ones matters less, because the good ones still hold their part.

### How long before it is weak
The length counts from the hard ground up to the first tie.

| Free length | Reach |
|---|---|
| Up to 4 m | 3 |
| 4 to 8 m | 2, and it sways a little in wind |
| Over 8 m | 1, and it groans |

- **A tie is any floor or wall piece that joins it to another held post.** Above a tie the count starts again.
- **A wall counts as tied,** because its columns stand side by side. So any height of **wall** stays as it is today. Only a lone post changes.
- **The game never refuses a long post.** It stands, looks thin and holds little. This is the decided way: the player may build badly.
- When ground and length both make it weak, the smaller reach counts.

### What he sees, with no numbers
- **Set well:** a deep thud, earth thrown up round the foot, the post does not move.
- **Only standing:** a hollow knock, a gap at the foot, the post leans slightly.
- **Too long:** it sways, and small bits of frost fall from it.
- **Before he places a floor piece:** the ghost shows firm or shaking. It does not say why in words.

### Steps
- One grid holds one level floor. The next floor is one or more whole metres higher or lower.
- The stair block that exists climbs 1 m for each metre, so it can follow any slope up to 45 degrees.
- At 35 degrees a floor deeper than about 7 m has posts over 4 m. He ties them, or he makes a step.

## 3. The foundation block: the machines now, he later
**Decided by the director, 27 December:** the machines may build with it now, and he makes it later. The swarm cannot break it. He may take his own away. The rest of this section is still my proposal.

A full 1 x 1 x 1 m block of stone or poured concrete. It fills the space between the floor and the ground.

- **It counts as ground.** Whatever stands on it starts new, with reach 3 and a new length.
- **It holds on bare rock** without a wedge.
- **It carries heavy things:** the thaw burner, big turrets, rail. Posts then carry only people, walls and light stations. This is the one place where weight comes in, as a plain yes or no.
- **It holds back earth.** A cut bank of bare earth slides when it is steeper than 55 degrees. A wall of blocks keeps it upright. So digging flat gets a clean edge.
- **It leaves no room under the floor,** so the swarm can not get at any post.
- **Its price is work:** 8 stones a block, my stand-in. A 6 x 6 m floor on a 35 degree slope needs about 76 cubic metres filled, so about 600 stones. That is too much by hand. It is a reason to want a machine that makes blocks.
- The daughters and the fortress stand on the same block. He sees it there first, and learns what it is for.
- Snow and lake ice do not hold it.

## 4. The steepest slope
| | 25 degrees | 35 degrees | 45 degrees |
|---|---|---|---|
| Rise for each metre | 0.47 m | 0.70 m | 1.00 m |
| Longest post under a 6 m deep floor | 2.1 m | 3.2 m | 4.5 m |
| Deepest floor before a post passes 4 m, last post 1.5 m in from the edge | 10.1 m | 7.2 m | 5.5 m |
| Post sticks for the 6 x 6 m floor | 24 | 36 | 42 |
| Dug flat instead, half cut and half raised | 1.4 m each way | 2.1 m each way | 3.0 m each way |
| What the ground is | frozen earth, rubble from 30 | rubble | bare rock from 42 |

The game lets him dig 2 m down and raise 2 m. So digging a 6 m floor flat works up to about 33 degrees. Above that only posts, steps or blocks do it.

**My pick**
- **For what the world builds: 35 degrees.** It is the Lead's number too. Posts stay under 4 m, and Lone Hill and Wind Gap are about 35.
- **For the player: no fixed limit.** The ground itself says stop. From 42 degrees it is bare rock, a post does not go in, and he can hardly stand there. With stones and patience he may still hang something on it.

**Trap at 35 degrees:** a 20 m deep station would rise 14 m from front to back. No post rule solves that. The fortress must be built in steps of about 7 m, or stand on blocks.

## 5. Numbers, all stand-ins of mine
| What | Number |
|---|---|
| Least depth in the ground | 0.5 m |
| Post stays strong up to | 4 m |
| Post is very weak over | 8 m |
| Reach by hold | 3, 2, 1 |
| Stone foot on rock | 2 stones |
| Foundation block | 8 stones |
| Steepest ground for the world's works | 35 degrees |

Already in the game or decided: reach 3, 3 sticks for a pole piece, 2 sticks for a floor piece, 3 stones for the slab, dig and raise 2 m, earth slides over 55 degrees.

## 6. Questions for the director, with my pick
1. **Is the post driven in by itself as he places it, or must he dig the hole?** Pick: by itself, with heavy blows he sees and hears.
2. **What about a post that is not in the ground?** The director said it must dig in to be stable. Pick: on rock it holds fully with a stone foot, or high ground can not be built on. Without one it stands, but holds only 1 piece out. That is a change too: today it holds 3 on any ground, as decided on 20 Dec. The stricter way is that it holds nothing.
3. **May a lone post over 4 m get weaker?** This narrows the rule of 20 Dec. Pick: yes, only weaker, never refused. If no, posts of any length stay as they are and only the ground counts.
4. **Is a fixed slope limit needed for the player?** Pick: no. 35 degrees only for what the world builds.
5. **Do his heavy machines need the foundation block?** Pick: yes, once he can make it. Until then they stand on the ground. **Still open:** his yes of 27 December was about what the machines build. Ask it when he can make the block.
6. **May the swarm go under a raised floor and bite the posts?** Pick: yes, try it. It is the price of building on a slope.

## Sources
1. [Valheim Wiki, Building stability](https://valheim.weirdgloop.org/w/Building_stability)
2. [The Click, structural stability](https://www.theclick.gg/structural-stability-in-valheim/)
3. [gamever.io, why your build collapsed](https://gamever.io/knowledge-base/why-your-valheim-build-collapsed-stability-support-and-the-numbers-behind-it)

These are community pages. A subagent of mine read them, and I did not play Valheim to check. Our own numbers were read in the code on `origin/survival/roof-1` at `399ce7671`.
