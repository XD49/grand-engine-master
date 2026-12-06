---
name: approval-board
description: "Director's phone Approval Board artifact; department decisions live in its db collection \"decisions\""
metadata:
  node_type: memory
  type: reference
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T05:42:06.677Z
---

Approval Board (made 2026-12-01): https://claude.ai/artifact/AvbqHcKtgsFCEREF2atYXv
- Source: studio-board/approval-board.html (v6). Republish from the same file path; pass `files` for any new `img/*.jpg`.

**Card docs** (collection `decisions`, written with ArtifactData):
- Fields:
  - dept = mechanist|systems|art|sound|coder|lead; order;
  - status = open|hold|revise|decided;
  - title, question, summary, context, details[], table{columns,rows}, recommended, report, images[{src,caption}];
  - options [{id,label,detail,examples[],images[]}].
- Image src must be `img/<name>.jpg|png|webp`, published as page files. To shrink renders, run System.Drawing inline in PowerShell: .ps1 scripts are blocked by the execution policy, and PIL is not installed.
- The page writes choice, note and decidedAt.
- **Always read the card from the db before telling the director it is open or waiting.** The director answers fast, often within minutes. I got this wrong twice on 2026-12-02 and the director had to point it out.

**Workflow:**
- Departments write reports/board/<dept>.json (format in reports/board/README.md). The Lead loads them.
- Answers: read the choice and note back, then relay them to the department chat.
- revise = the director sent the card back with a note. Relay the note to the department, reload its JSON, set status open.
- Phase 1 of the upgrade plan (reports/Lead - Approval Board plan.md) still waits for the director's yes.

Latest state: reports/session-log/2026-12-01-approval-board.md. Related: [[team-agents-proposal]], [[plan-needs-approval]].

**Card dept ids** must be one of mechanist, systems, art, sound, coder or lead. Other ids were hidden until v27 (now shown under "Other"). Departments write "gm" or "eng": map them before loading.

**Audio on cards (v33+):** a card field audio[{src:"snd/<name>.mp3",caption}] shows players. Copy the mp3s into studio-board/snd and publish them in files.

- 12-06: board clips must be **.mp3** under `snd/` (the page ignores any other extension, so a .wav card shows no player). No ffmpeg on the home PC: convert with Blender's `aud` (`aud.Sound(wav).write(mp3, 44100, 2, aud.FORMAT_S16, aud.CONTAINER_MP3, aud.CODEC_MP3, 192000, 4096)`).
