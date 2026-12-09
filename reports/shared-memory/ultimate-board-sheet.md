---
name: ultimate-board-sheet
description: From 6 Dec 2026 every GE Approval Board card also goes into the director's Ultimate Board Google Sheet; answers are read from both, first answer wins
metadata:
  type: project
---

Director approved Sun 6 Dec 2026 ~16:00 ("Please do it", relayed by the PA): every Grand Engine Approval Board card is ALSO written into the Ultimate Board Sheet, and his answers are read there too. The old GE board ([[approval-board]]) stays in parallel; same card id on both; **first answer wins, never act on a second**.

- Sheet "Ultimate Board - DB", id `10QQH9W6LQUK3td5SIenPoCKhnvZg7gMWirXz_iH9PYs`, via the Google Sheets connector (his work account). Not shared; keep it that way.
- Full spec = the PA's mail `msgs/20261206-090504-pa-to-home-note.md` on the inbox branch (`git show origin/inbox:msgs/...`). Read it before the first write.
- Short form: tab `Board` cols A-M (key `ge:<id>`, project `Grand Engine`, board `ge`, id, status open/answered/closed, title, due, urgent, star, card_json, answer_json, src_version, synced). One row per key; never delete rows; never touch rows not starting `ge:`. All cells text; times `YYYY-MM-DD HH:MM` Bangkok.
- Tab `Answers` (time, key, choice, choice_label, note, status, relayed, result, from): act on `ge:*` rows with status `new`, then mark `relayed`, set the Board row `answered`, and mark the old board too. If he answers on the old board, set the Sheet row answered right away.
- Pictures: upload to Drive folder `GE Board pictures` (My Drive, unshared; did not exist yet on 12-06, create it), put the file id in `img[].drive`; ~1600 px, under 3 MB. Sound clips are not in the spec: Lead put the question to the PA (plan: Drive links in `links`).
- No money, health, private life, passwords or keys in the Sheet.
- State 12-06 17:30: 0 open GE cards, so nothing was copied yet.

**Morning checks (PA, booked):** Mon/Wed/Thu/Fri 10:00-10:15, Tue 10:15-10:30; cards ready before, star first. The PA has a stall alarm: no commit on any GE branch for 45 min = it chases the Lead.

**12-06 19:04: first real answer came through the Sheet** (Answers row 3, `ge:sys-siphon-take-ore`, choice a + note); the old board card stayed `open` with an empty note. So the director answers on the Ultimate Board: ALWAYS read the Answers tab, the note column too. After acting: Answers status `relayed` + time + result text, Board row status `answered` + answer_json, old board db status `decided`.
- 12-06 19:20 (PA request): media for Sheet cards lives in Drive folder **"Ultimate Board - GE media"**, id `1kc9feHLoBAD60ehd9dSZN-17jiHZShZw` (My Drive, unshared). Sound: upload the mp3, add `"audio":[{"drive":"<file id>","label":"..."}]` to card_json; pictures `"img":[{"drive":"<id>"}]`. Bump src_version + synced.
- 12-07 (PA): he can change an answer while its Answers row is still `new` (the row turns `withdrawn`, a later `new` row replaces it). Skip `withdrawn`; the last `new` row per key counts; re-read the row right before acting; mark `relayed` as soon as read.
- **12-09: director: "We should restart the approval again. Use the google sheet one."** Decisions go on the Sheet as `ge:` cards again (the old GE board db is not needed unless he says). Pictures upload with the Drive connector's file reference (`sha256:<hash>:<absolute path>` in base64Content, parent = the GE media folder). Open since 12-09 12:15: ge:inv-sack-rule, ge:fight-what-first, ge:art-base-concepts, ge:art-turret-v01d. Read the Answers tab at every check.
