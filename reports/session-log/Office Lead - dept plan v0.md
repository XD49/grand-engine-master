# Office Lead: department plan v0 (2026-12-02)

Director said yes to this plan on 2026-12-02. No department chat is started until the director names it.

## Every department brief and starting prompt (added 2026-12-03, home brief)
Add this line: **"On start, read reports/shared-memory/MEMORY.md and the memories that matter to your work."** The files live on origin/night/engine-draft1-unity (home commit 07f0314); from an office branch, read them with `git show origin/night/engine-draft1-unity:reports/shared-memory/MEMORY.md`. They are read-only and flow one way (home to git): mail corrections to the home Lead. The Locked list wins if they disagree. Home-only setup memories (wake task, PC1, hooks) can be ignored.
Also add: **"Co-op is planned (Locked 'coop-plan', 2-4 players, host runs the world). Don't design anything that only works solo: raids and pacing scale for 1-4 players; UI has per-player HUD and markers; Sound has other players' guns and steps. No co-op specs unless asked."**
Also add: **"Third person is the main point of view (Locked 'main-pov-3rd'); iso is only build mode. HUD for 3rd person first; art judged from eye height with a 3rd-person shot; the tutorial starts in 3rd person."**

## Who may move to the office PC
1. **Systems and GM first.** Mostly reading and writing, with no heavy programs, so safe while the director is at the office.
2. **UI next.** Mockups run in the browser (light).
3. **Art Director, 2D concepts only, last.** ComfyUI sheets only when the director is away and the XD49 lead clears the GPU. All 3D modelling stays on the home PC.

Each department works on its own `office/<dept>` branch and reports to the Office Lead. The Office Lead passes the work to the Home Lead, who merges it.

## Token and GPU rule (agreed in part)
- XD49 studio work comes first, always.
- Game work uses about 40% of this account's weekly budget at most (director, 2026-12-02: "40% is fine").
- The Office Lead checks with the XD49 lead before any heavy job (wide research, ComfyUI batches) and before **any GPU use** (one shared 8 GB RTX 3070). XD49 renders and ComfyUI run only after office hours.
- If the XD49 lead needs the tokens or GPU, game work pauses straight away.
- No Blender or ComfyUI while the director is working at the office.

- **Name (director 12-03):** the Seizer is now the **Deadblock**. No Deadblock in hour 1 or at the factory; first meeting = side 2, on the expedition raid. Old docs keep "Seizer" as history; code identifiers are Home's.
