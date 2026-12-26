# SWIM-CLIPS-1: the body for swimming (Coder 5)

Branch `survival/swim-clips-1`, on `survival/sleeper-1` @ `fbb1c412a`. 26 December.

## Weak points first

1. **No clip is on the branch yet (and the page would not load for my tools on the second try, see "The download list").** Mixamo in the director's Chrome is signed out now (the page shows "Log in" and the default character). Downloads need the sign-in. I did not sign in. It was signed in this morning, when I made the list below.
2. **Mixamo has no clip for four of the eight things asked.** The list below is from searches while it was signed in (swim, water, wade, drown, pool, mud, trudge, underwater, sinking, slow walk, floating, snow). I looked at the names and the small previews, not at each clip on our body.
3. Nothing below is tried on the new body. No stills.

## The clip list

| asked | Mixamo clip | state |
|---|---|---|
| tread water | "Treading Water" | found, not downloaded |
| swim forward | "Swimming" (shown as swimming under water) and "Swimming To Edge" (breaststroke to a pool's edge) | found, not downloaded |
| wade, waist deep | none | **not on Mixamo** |
| wade, chest deep | none | **not on Mixamo** |
| enter (walk to swim) | none as one clip. "Falling Into Pool" (two: forward and sideways) is a fall in, not a walk in | **not on Mixamo** |
| climb out on a bank | none for water. Ours already: `climb to top`, `climb braced to crouch`, `climb low a` to `d` | to try from our climb clips |
| climb out over an ice edge | the same | to try from our climb clips |
| going under | none (no drowning or sinking clip). "Floating" is a man in the air flailing his arms | **not on Mixamo**; "Floating" to try |

## The download list (for when Mixamo answers; the Lead's order of 26 December)

Character on the page: MANNEQUIN_VRS (our rigged body). Settings for every clip, the same as the sets already in the game: **FBX Binary (.fbx), With Skin, 30 frames per second, no keyframe reduction.** One clip per file.

| Mixamo name (as the search shows it) | In Place box | saved as |
|---|---|---|
| Treading Water | none offered (it does not travel) | `swim tread.fbx` |
| Swimming | **ticked** if the page offers it (the game moves him) | `swim forward.fbx` |
| Swimming To Edge | not ticked (he must reach the edge) | `swim to edge.fbx` |
| Falling Into Pool (both of the two) | not ticked | `swim fall in a.fbx`, `swim fall in b.fbx` |
| Floating | none offered | `swim floating.fbx` |

Six files, five minutes. Each goes to `GrandEngine/Assets/_Survival/Art/Characters/Mannequin_v03/Clips/`.

**On disk today: no swim, tread, wade or water clip.** I looked in the game's clip folder, in `C:/Users/User/Downloads` and for `*swim*.fbx` and `*tread*.fbx` under `D:/Game Dev`. Only `roll dive.fbx` and `roll running dive.fbx` match "dive", and they are the dodge.

**26 December, afternoon: the Lead signed Mixamo in again, but the page does not answer my browser tools.** Four tries in four fresh tabs: the tab opens and its title says "Mixamo", then every read of it times out ("page still loading"). The PC stood at 100% processor load at the time. I could not see whether it shows "Log in"; I clicked nothing. No clip downloaded.

## What I would do for the four gaps (not done, not decided)

- Wading: our walk clip, slowed, with the arms held up and out by the same hand rule the rifle uses. That is made by code on the walk, not a clip.
- Enter: a blend from the wade to "Treading Water" over the depth, no clip.
- Going under: "Treading Water" slowed down, then "Floating", if it reads on our body.

These are my ideas. Nobody has ruled on them.
