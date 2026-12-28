---
name: tripo-two-wallets
description: Tripo has two separate accounts/wallets (API vs MCP/Studio) under the same email; MCP only loads in new chats and has no balance tool
metadata:
  node_type: memory
  type: reference
  originSessionId: fbdc3e53-c488-491d-a4bb-0098d222fd33
  modified: 2026-12-09T08:14:06.544Z
---

Director confirmed 2026-12-09: the Tripo **API** wallet (used by the Art CLI scripts; 50 credits left after the Raider5 model) and the Tripo **MCP** side (hosted server `tripo`, https://msapi.tripo3d.ai/mcp, user scope, signed in by the director 12-09) are **separate accounts and wallets, even though the email is the same**. An earlier log line saying "API and MCP share it" (12-09 12:43) is wrong.

- MCP wallet balance: **1,945 credits** (director read 2026-12-09 ~16:30; Nexus v2 quad model = 110, hd v3.1 = 25; earlier read 3,045 ~15:50; was 3,180 before Art's first two image_to_model calls = 135 for hd v3.1 + Nexus v2 quad, split unknown; count up to 90 per Nexus model). The server has no balance tool: keep a running count of calls in the session log and ask him to re-read after each batch.
- MCP tools load only in chats started after the server was added (the Lead chat of 12-09 could not see them; a fresh chat could).
- MCP offers image/text to model, smart low-poly, segment into parts, texture, rig, export. A second local server `tripo-mcp` (Blender bridge, uvx, no key) also exists.
- Art workflow stays D0 ([[ps2-art-style]]); pin the model version on every run (the CLI defaulted to P2 and cost 110 instead of 45 on Raider5).
