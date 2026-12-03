---
name: pc1-bot-runs
description: "From 2026-12-02 bot playtests run on PC1 (Playtester peer), not the Coder; PC1 pushes logs to reports/playtest/"
metadata:
  node_type: memory
  type: project
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-01T19:15:57.246Z
---

Director approved 2026-12-02: the Coder codes + compiles + quick tests and moves on; Lead commits; the "Playtester (PC1)" Remote Control peer pulls `night/engine-draft1-unity`, runs the bot checks from `tools/bot/README.md`, and pushes **only** `reports/playtest/<date>_<check>.jsonl` logs (the one exception to "only the Lead commits"). Lead relays results to the Coder.

**Why:** the Coder was the bottleneck, waiting ~20 min per bot run; logs in the repo give the Coder the feedback directly.

**How to apply:** after each Coder item, commit + push, then SendMessage "Playtester (PC1)" with the check and targets. Before committing, `git pull --rebase --autostash` (plain `--rebase` fails: the tree has unrelated local changes). The PC1 route reports no delivery; its replies arrive as cross-session messages. Related: [[team-agents-proposal]], [[context-handoff]].
