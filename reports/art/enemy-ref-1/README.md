# ENEMY-REF-1: which way for the Swarm and the Shepherd

Art 2 (enemies). Reference step only: no models, no final concepts.
Open `00_SUMMARY_all_silhouettes.jpg` first. All pictures are 1920 wide, made for a phone.

## Weak points of this delivery, first

- **The silhouettes are crude.** Flat black shapes drawn by script, side view only. They show stance, size and outline, not design. Judge the idea, not the drawing.
- **Many reference tiles are our own earlier AI rounds** (20 of 54). They show what we already tried, not new outside evidence. The outside evidence is 34 museum and archive photographs.
- **No photo of the Landes stilt shepherds** could be fetched under a clear licence. Board G only names them in words.
- **The fog strip is a flat grey mock**, not the game's fog. It shows size on screen at 30 m, not the real look.
- **Triangle counts are my estimates**, not measured.
- **Nothing was tested moving.** Every "walks right in snow" is a judgement from real animals and vehicles.
- The 27 Dec story change was not passed to Art, so these boards use only the decided facts in the brief.

## Why today's swarm reads as an insect (two lines)

1. **The legs:** four thin pointed legs splay OUT from a small body, knees higher than the belly. That is a spider or crab stance, and in fog the thin legs fade first.
2. **No front:** a round pod with a flat ring has no neck, head or facing. It looks the same from every side, like a tick, and it scuttles with the body level.

So every direction here keeps legs UNDER the body (or has none), has a clear front, and uses few thick limbs. See `00_WHY_today_is_an_insect.jpg`.

## My ranking, frank

| Rank | Board | In one line | Its weak point |
|---|---|---|---|
| 1 | **A FAITH** | Robed iron bells in a line, a Shepherd with staff, lamp and bell | A small robed figure can read as a monk or child, not a machine. A robe that rushes and piles looks odd. The robe must be rigid plate. |
| 2 | **D HERD ANIMAL** | Iron hounds and an ox-sized ram with horns and halo | Robot-dog cliche, and Horizon owns machine herds. Four legs cost the most to animate. |
| 3 | **G STILT WADER** (my own) | Two-leg heron machines, a 3 m Shepherd on stilts with a crook | Close to known game machines (Horizon Watcher, AT-ST). A round body turns it into a chicken. |
| 4 | B FOUNDRY-CAST | Crucible pots on two legs, a walking furnace | A pot on legs is funny. He has rejected comic looks. |
| 5 | F NOT LEGS | Ski sleds with a spiked wheel, a tracked bell shrine | Vehicles, not creatures. No body language. Cannot climb or pile like our swarm does. |
| 6 | E BROKEN HUMAN | Crawling torsos, a tall hanging puppet | The crawler is buried in 40 cm of snow and its elbows read as a grasshopper. Pulls toward husks, which he did not want. Good for ONE tall later enemy, not the swarm. |
| 7 | C WAR MACHINE | Tracked wedges and a walking tank | He already judged the military round: too clean, not scary. No faith in it. |

**Top two: A and D.**

**What I would do:** mix them. A for the Shepherd (robed, staff, lamp, bell: a real shepherd). D for the flock (legs under, neck, head). B's casting marks (sprue stubs, hoops, a glowing core door) as the surface on all of them, because that is the part of B that is ours and not funny.

Where I am least sure: A against D for the swarm itself. A is the stronger fog shape and the cheapest. D moves better in a rush. A still picture cannot settle that; a grey-box walk test of both would.

## The pictures

| File | What |
|---|---|
| `00_SUMMARY_all_silhouettes.jpg` | All seven silhouette pairs at the same scale, with my rank |
| `00_WHY_today_is_an_insect.jpg` | Today's model and the two reasons |
| `A_FAITH.jpg` | Board A |
| `B_FOUNDRY_CAST.jpg` | Board B |
| `C_WAR_MACHINE.jpg` | Board C |
| `D_HERD_ANIMAL.jpg` | Board D |
| `E_BROKEN_HUMAN.jpg` | Board E |
| `F_NOT_LEGS.jpg` | Board F |
| `G_STILT_WADER.jpg` | Board G, added by Art 2 |

Each board has: the silhouette pair (swarm, Shepherd, 1.8 m man, orange dot = core, dashed line = 40 cm of snow), one line each for Swarm and Shepherd, the pair at game size in fog at 30 m, 6 to 10 references with what we TAKE from each, a list of named works to look at, the eight fixed needs as a table, and the weak point.

## Reference rules kept

- Only our own pictures and public-domain or CC0 photographs are in the folder. Every one is listed in `SOURCES.md` with licence and link.
- Games, films and artists are named in words on each board ("LOOK AT"). None of their pictures are here.
- The director's reference screenshots in `reports/explore/enemies/refs_cyberpunk` were looked at and not copied.
- Nothing downloaded was fed into an AI tool. Nothing new was AI-generated for this task.
- Three old book scans carry the Flickr Commons tag "no known copyright restrictions" (1889 to 1909) rather than a plain public-domain mark. Marked in `SOURCES.md`.

## Rebuild

`tools/` holds the scripts (Python + Pillow). From `tools/`: `python boards.py all`.
Text for the boards is in `tools/boards_data.py`, picture picks in `tools/picks_src.py`.

## Not in git

The repo ignores pictures outside GrandEngine/ (`.gitignore`), so the nine board pictures and `refs/` are on the home PC disk in this folder only. Git holds the README, SOURCES and the tools.
