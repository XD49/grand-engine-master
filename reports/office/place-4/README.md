# PLACE-4: things placed by the land and the seed, no counts

Order of the director through home, 31 December. Branch `office/place-4` from `office/joint15-office` 0b0cab83c, not in joint-15.
**State: only the fill itself is written, with its sheet, tests and count tool. Nothing in the game calls it. The counts are not run yet (section 4).**

## 1. Weak points first

1. **`clear_m` will very likely starve crate and bush.** `clear_m` keeps a row off every place of the rows above it. With 6 soldiers that was harmless. Now soldiers fill the whole forest: no free ground is further than about 120 m from one. A crate must stay 100 m from every soldier and a bush 90 m, so little room is left. The count tool measures three versions: as in the sheet, 30 m, and none for soldier, crate and bush.
2. **The thaw side has a rule of its own that does the same.** `ThawWorld` asks for each kind's spacing against the used places of ALL kinds, not of its own kind only. Even with `clear_m` at 0, a crate would stay 150 m from every soldier. This is Coder 3's file; it needs a change there or the fill is wasted.
3. **The thaw side takes its number from `thaw_sites.csv` (count 6, 4, 2).** Until it asks for places without a count, the fill is not seen in play.
4. **A thaw save grows with every site.** `ThawWorld.Save` writes a line of about 60 to 80 letters for every site, touched or not. With 1,000 sites that is about 70 KB. It should write only the changed ones (section 3).
5. **The numbers are tied to `apart_m`.** Another spacing makes other places, also in an old save. The saved changes then belong to places that are gone. See question 2.
6. **Laid and spare are by chance, place by place.** On the whole land about 67 of 100 are laid. In a small part it can be all or none. So near the wreck there may be no soldier although places are there.
7. **The fill does not ask whether he can walk there.** Today's rows do not ask either. The count tool says how many places he reaches on foot.
8. **A landmark can still be moved by the wreck**, only if the wreck lies on the very place the land chose (chance under 1 in 1,000).
9. **Not full to the last metre.** The fill looks at 16 spots for each square of the spacing. The count tool also tries 36, to say how much is missed.

## 2. How the fill walks the land

- The land is cut into cells of a quarter of the row's spacing (soldier 30 m, crate 37.5 m, old hull 112.5 m). The cells are tied to the land's own metres, not to the start and not to the wreck.
- The seed gives every cell one spot and one rank.
- A spot is a place when it passes the row's conditions and no place with a lower rank lies within the spacing.
- To answer one spot the code looks only at neighbours with a lower rank, and those only at still lower ones. So any part of the land can be asked alone, in any order, with the same answer. No random tries, no early stop.
- Any land size works: a wider land adds cells, the old ones stay.
- **The wreck never enters the fill.** What lies on its footprint is taken away afterwards; the neighbours do not move up. `sleeper_first` still hangs on the wreck, so the fill does not keep off the sleepers by `clear_m` either: a site near a sleeper is taken away the same way.
- **At once or by page:** by page, as he comes near. The tool measures both.

## 3. What is proposed for the rest (not built, waits for the Office Lead)

- **Switch:** `place.fill`, OFF. Off, `places.csv` is read as today. On, the rows come from `places_fill.csv` (a second sheet, so no number of today's changes) and `sleeper_first` stays with `places.csv`.
- **Save:** untouched places are never saved. Saved are a taken place (row, number, when) and a spare one that is now laid: some 20 bytes each. A world with 5,000 places and 50 taken saves about 1 to 2 KB.
- **Coming back:** the nearest spare place of its kind to the old one that is not near him, not its old place and not already used. None within reach: it waits and asks again. Its old place becomes spare for others later, or the spare ones would run out. This differs from today's list, where the next place can be anywhere on the land: with pages that would mean working out the whole land.
- **Wish rules:** a wish is dropped when a count is not reached. A row without a count has nothing to reach, so it has no wishes: a condition is a must or it is not there. The new sheet has no wish column. Only `sleeper_first` keeps its wishes.
- **Berry bushes** come back at their own spot, as decided, so all are laid and none is spare.
- **Wreck footprint:** the wake place, the hulls, the wreck fires and the finds, each with its own reach. The tool uses 60 m round the wake place alone as a stand-in.

## 4. Counts

Not run yet: both Unity locks are taken. Command (no scene, one run for all six seeds):
`-executeMethod GE.Survival.Place.EditorTools.PlaceFillCount.RunAndQuit -pfOut <file>`

## 5. Questions

1. **Does a kind keep off other kinds at all?** My pick: only a short distance, so two things never stand in each other (30 m), and the longer one only from old hulls and the landmark. In the sheet that needs a second column.
2. **When a number in the sheet changes, what does an old save do?** My pick: it takes the new places, and what he took stays taken where the number still fits. The decision of PLACE-1 (an old save keeps its rare places) would mean saving every place, which is what makes the save large.
3. **For Coder 3:** can `ThawWorld` ask the spacing only of its own kind, take its sites by area instead of a count, and save only the changed ones?

## 6. What is proven

It compiles outside Unity. The tests (same places whichever way the land is walked, spacing, no holes, another start moves nothing, one landmark, the laid share) are written and not run yet.
