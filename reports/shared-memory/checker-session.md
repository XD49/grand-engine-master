---
name: checker-session
description: 12-23 director added an Opus Checker session (QA-1) that reads every department's report before the Lead; checker only, reads reports only; no-cross-talk was about saving tokens
metadata:
  type: project
---

Director, 23 Dec 2026: "Department do not review each other because we want to save token. And now we want to spend it." Asked for an Opus game designer / QA to cross-check every department before deliveries reach the Lead. His answers: "Only checker is fine" (no design ideas of its own); "Only read report first" (no build play-checks yet).

Started as session `checker` = local_ac38356e-69f9-4ccf-8d5d-c1dc59c9a8b5 (Opus, read-only, shares main). It keeps `reports/qa/DECISIONS.md` and writes `reports/qa/<job>/CHECK.md` with PASS / PASS WITH NOTES / SEND BACK. Checks: against recorded decisions, across departments, claims vs proof, gaps, form.

**How to apply:** send each new delivery (path + sha) to the checker before presenting it; present its verdict with the delivery. Lead's plan (mine): judge it after two days by real faults caught vs time added. This relaxes [[no-cross-talk]] for the checker only.
