# One trunk + ROADMAP.md: the plan (home Lead, 2026-12-04, FOR THE DIRECTOR'S YES)

Agreed in principle: the director confirmed the PA's 5 points (12-04). **Nothing on any branch changes until the director says yes to this page.**

## 1. The trunk = `main`
- **Why main:** it's the name everyone expects, and main is a plain ancestor of night. So main can move forward to night with no rewrite and no lost history.
- **What it changes:** the old rule "main holds the last joint version (graybox-v7.4); solo work goes on branches" ends.
  - The joint versions stay as **tags** (graybox-v7.4 and the others are already tagged), so nothing is lost.
- **`night/engine-draft1-unity` retires** once main has caught up. It's kept read-only, not deleted.

## 2. Merge order (after the office Coder's hand-back at 22:00 tonight)
A trial merge of all six office branches into night was done today: **0 conflicts.**

| Step | What | Gate |
|---|---|---|
| 1 | Merge the department branches into night: office/lead, office/gm, office/systems, office/art, office-sound, office/ui | None. They're docs and ArtSource only, and the trial was clean. |
| 2 | Skip `office/sound` (an older twin of office-sound) and `office/wip-plain-data` (obsolete). I'll ask before deleting either. | — |
| 3 | Fast-forward `main` to night. main is now the trunk. | Step 1 done |
| 4 | Write `ROADMAP.md` at the top of main (section 3) and point every starting prompt and team doc at it | — |
| 5 | **The code:** the rebuild stack `coder1/sim-split` → `third-person` → `m1-greybox` merges into main **only after its gates** | Coder 2's line-list review, PC1's bot re-take, your 15-minute play. Then the full golden check on main. |
| 6 | From then on, every work branch is cut from main, and I merge into main at least daily | — |

## 3. ROADMAP.md outline (one page, top of main; I own it)
1. **Goal:** the game in two lines, and the M1 done-when ("the director plays 30 min and says this is fun, move on").
2. **Phases 0-6**, each with its state (now / next / later) and done-when. Taken from `reports/Lead - Road map (full).md` v2.
3. **M1 scope: IN and OUT lists.** 10 building kinds, the 3 raiders, Engine v03b Open Bore, HUD v1, the loop sounds. OUT: Smelter, Turntable, Seizer, the 3-5 km world, the Deadblock, music, and the rest.
4. **M1 asset list:** each item with its owner, state (G grey box / P PS2) and file.
5. **Each department: now / next / not yet.** Departments are all at home now, with the office as overflow only.
6. **Open decisions waiting on the director**, each with a card link.
7. **Locked:** a pointer to `reports/Studio - Locked.md`, plus the last 10 locks.
8. **Work rules:**
   - Read this first, and name the ROADMAP item in every brief.
   - Plan first, then the director's yes.
   - A daily merge.
   - The cost gate: paid credits, GPU time over 30 min and new 3D production need the Lead's OK and a locked design.
   - Department moves need the item list.

## 4. What I need from you
A **yes** (or changes) on: main as the trunk, the merge order, and the ROADMAP.md outline. Then I do steps 1-4 tonight after 22:00.
