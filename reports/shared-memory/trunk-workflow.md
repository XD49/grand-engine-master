---
name: trunk-workflow
description: "29 Dec APPROVED: one play trunk merged into daily, unfinished work behind off switches, automatic gate on every merge, folder ownership map, crash rebuild into the trunk behind a switch"
metadata:
  node_type: memory
  type: project
  originSessionId: 13c47e6b-52ca-424f-9ac7-6bb1db73b7ab
  modified: 2026-12-28T19:03:39.088Z
---

**29 Dec, director:** asked how professional teams divide code and combine easily; the Lead proposed four changes; his answer: "agree with all your new workflow proposal.. can we make sure the office work delagate accordingly".

The four approved changes:
1. One play trunk (now `survival/sleeper-1`); every coder merges into it at least daily; branches live hours to two days. Unfinished work goes in behind a switch that is OFF.
2. An automatic gate on the trunk (batch compile + seed 1 start + bot checks) run on every merge; red blocks the merge without the Lead.
3. A written ownership map: each folder has one owner and a short list of calls other areas may use (contracts instead of "do not touch" rules).
4. The crash rebuild moves into the trunk behind a switch at its next layer.

**Why:** six finished deliveries sat unmerged for days, merges waited on a person (Coder 3 or the Lead), and "do not touch" rules blocked the office Coder (enemy ground rules live in crash files).

**How to apply:** every coder order, home or office, names the trunk, a two-day branch limit and the switch. Office gets the setup work (gate, ownership map, merging the waiting deliveries) because its tokens are free until 31 Dec 09:00. [[liked-is-locked]] still holds: a merge may not change behaviour he played; such changes land switched off. Replaces the single-combiner part of [[one-combiner-mechanics-elsewhere]] once the gate works. Lead's stand-ins, not his words: staging branch `survival/trunk-next` until the gate is proven; the Lead fast-forwards the trunk from it. Related: [[office-pc-work-account]], [[consolidate-and-delete-old-code]].
