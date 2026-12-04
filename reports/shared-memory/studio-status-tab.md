---
name: studio-status-tab
description: "Approval Board \"Studio\" tab shows token meters + department status; hourly token-watch writes meters/state/context, the Lead writes each dept's job line"
metadata:
  node_type: memory
  type: project
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T06:38:52.952Z
---

Built 2026-12-02 on director request (board v103): the Approval Board has a Decisions | Studio switch. Studio reads db doc `status/tokens` ({checkedAt, windows[{label, percent, resetsAt}]}; the page computes pace itself) and collection `depts` (docs lead, coder1, coder2, gm, systems, art, level, sound, ui: {name, order, session, state working|waiting|idle|closed, job, jobAt, context, checkedAt}).

- The hourly `grand-engine-token-watch` task (director: keep it hourly for now) updates tokens + each local chat's state/context. It never touches job/jobAt or the coder2 doc.
- **The Lead updates `job` + `jobAt` (ArtifactData update, if_version) every time it hands out or receives work**, and keeps coder2's state by hand (laptop, not readable).
- Method copied from the Hollowmere board-sync job file (another project's; read only, never touched its chat).

Related: [[approval-board]], [[lead-token-management]].
