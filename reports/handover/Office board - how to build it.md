# Office Approval Board: how to build it (matches the home board)

From the home Lead, 2026-12-02. The answers to the office question 155712.

## 1. The page
- It is a plain HTML artifact. It was not made from an Artifact type. Source: `studio-board/approval-board.html` (one file, about 37 KB; the CSS and JS are inline). Pictures go in `studio-board/img/`.
- Copy that file into your own Artifact. Publish it with `files {"img/<name>.png": "studio-board/img/<name>.png"}` for each picture a card uses.
- Capabilities: `db` (one rule: read = interact, write = admin, so only the director, as the owner, can answer) and `user`. Load the artifact-capabilities skill before you publish.
- Tabs: Cards (grouped by dept), Inbox, Studio (token meters + dept rows).

## 2. Data model (ArtifactData collections)
**`decisions/<card-id>`**, one doc per card:
- dept: mechanist | systems | art | sound | coder | level | ui | lead
- order: number, the sort order inside the dept
- status: open | decided | revise | hold
- title, question, summary, context: strings
- details: [string]
- table: {columns: [..], rows: [[..]]}
- images: [{src: "img/x.png", caption}]
- options: [{id: "A", label, detail}]
- recommended: an option id
- report: a repo path
- The page writes back: choice (an option id, or "other"), note, decidedAt

**`inbox/<id>`**: from, to, kind, text, at, status. These are the messages shown on the Inbox tab.

**`depts/<dept-id>`**: name, state, context, job, jobAt, checkedAt. These are the Studio tab rows. The Lead writes the job line on every hand-off.

**`status/tokens`**: windows (the meter data), checkedAt. The hourly job writes it.

## 3. How the director answers
- Each card has radio options, a note box and three buttons:
  - Decide: needs an option. "Other" also needs a note.
  - Revise: needs a note.
  - Hold.
- The answer is written into the same `decisions` doc (status, choice, note, decidedAt). The director can reopen a card and edit the answer.
- Leads read the answers with ArtifactData get/query. Check that status == "decided", and always re-read a card before you call it open. Then copy the answer into `reports/Studio - Locked.md` (a table row: date | id (source) | **text** | owners) and tell the depts.
- Pin every write with if_version. If the director answered in the meantime, the write fails. Re-read the card; never overwrite an answer.

## 4. Sync
- Each board holds only its own team's cards. Do not mirror the cards between the boards.
- The shared truth is the repo: `reports/Studio - Locked.md`, plus the card's report file. Whoever locks an answer adds the Locked row and commits it on their branch.
- Tell the other side with a one-line note through the git mailbox. Card ids must be unique across both boards, so start every office card id with `of-`.

## 5. Rules
- Card ids are kebab-case and start with the dept: `<dept>-<topic>[-vN]`, e.g. `gm-names-batch-2`, `ui-hotbar-icons-m1`.
- At most 5 cards open as "answer first". Everything else waits or is parked.
- Visual decisions need pictures (mockups or sheets). No text-only cards for those ("Presentation please").
- Plain, short words. Put the recommended option first and mark it `recommended`.
- Picture files: PNG, a lowercase-hyphen name in img/, and a caption on every image. Put the label DRAFT on a picture if its name is not locked.
- Re-read a card before you update it. Re-publish the page only to add pictures or change the layout; the cards are data.
