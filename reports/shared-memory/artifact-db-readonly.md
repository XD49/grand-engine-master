---
name: artifact-db-readonly
description: Artifact db snapshot data (d.data()) arrives frozen/read-only; always clone before mutating
metadata:
  node_type: memory
  type: reference
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-30T14:55:04.572Z
---

In artifact pages (runtime contract 0.2.99, seen 2026-11-30), objects from `db` snapshots (`d.data()`) are read-only. Assigning a field on them throws "Cannot assign to read only property". This silently broke shifting in the Mechanic Lab for about 20 minutes: the shift crashed while logging the try, and nothing saved. Fixed with `docs[id]=clone(d)` in applyDoc (commit 95223b2) in studio.html and tech-tree.html ([[grand-engine-project]]).

**How to apply:** in any artifact page that caches db docs and edits them, deep-copy on load. Local file tests use the offline localStorage path and will NOT catch this, so a page-side error log (window error → visible line or a db debug doc) is the fast way to see what the real page does.
