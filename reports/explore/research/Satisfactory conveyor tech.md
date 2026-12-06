# Satisfactory: how it carries many items on belts (Lead, 7 Dec 2026)
Asked by the director. Web research only; the sources are old or second hand, so treat each line as a lead, not as fact. No current developer write-up was found.

## What the sources say
| Topic | Finding | Source, quality |
|---|---|---|
| Drawing items | Items are drawn in bulk, not as scene objects. Each belt writes its shape to a shared texture; each item is told only how far along the belt it is, and the shader places it | Modding docs, marked outdated (system replaced in Update 5) |
| Distance tiers | Three tiers of item drawing: near, mid, far. The far tier drops rotation and uses a simpler mesh | Same |
| Update rate | Items are updated per frame "depending on significance and visibility of the belt": far or unseen belts get less work | Coffee Stain write-up, quoted by search only |
| Rules step | Update 3 (2020) spread the factory step over more processor cores and cut the number of engine objects per belt | Patch notes |
| Belts as runs | Version 1.0 pools whole runs of belt into one group instead of one object per segment. Buildings nobody interacts with became data only, with no scene object | Wiki road map and press, 2024 |
| Co-op | Item movement is never sent. Each player's machine moves the items itself; the host sends only "item added" and "item removed". About 48 bytes per change fell to about 3; sends fell from over 20 a second to 3 | Developer article, 2019 |
| Still hard | Players reported slow frames near belts after 1.0; the developers kept optimizing in later builds | Forum reports |

Not found: any item count or frame rate target, and whether an item is an object or plain data in today's version.

## What it means for us
- It confirms the direction of the scale list in `reports/Lead - M1 v2 jobs.md`: items as plain data drawn in bulk, belts handled as runs, less work for what is far or unseen, no scene object per belt piece.
- New for us: **distance tiers for items** (near full, mid simple, far none or no shadow). In third person most of the factory is far, so this is where we gain most.
- New for us: **co-op sends only add and remove**. Our rules already run on a fixed step with plain data, so each machine can move items itself. Note for the co-op milestone, not for M1.
- Satisfactory is the closer comparison for our camera; Factorio stays the model for the rules step.

## Sources
- https://docs.ficsit.app/satisfactory-modding/v3.3.2/Development/Satisfactory/ConveyorRendering.html
- https://gamedeveloper.com/programming/satisfactory-network-optimizations
- https://satisfactory.wiki.gg/wiki/Patch_0.3
- https://satisfactory.wiki.gg/wiki/1.0
- https://www.pcgamer.com/games/sim/after-5-years-in-early-access-satisfactory-is-finally-outheres-whats-new-in-10
