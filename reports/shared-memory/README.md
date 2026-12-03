# Shared memory (home Lead → office)
A copy of the home Lead's memory, so the office chats know the same facts and decisions. Set up 2026-12-03 because the director asked.

- **Start with `MEMORY.md`**: one line per memory. Open the files that matter to your work.
- **It flows one way: home → git.** Don't edit these files. If something is wrong or missing, mail the home Lead (`tools/studio/send-mail.ps1 -From office -To home`) and the home Lead fixes the memory and re-mirrors.
- The home Lead refreshes it with `bash tools/studio/sync-memory.sh` every time a memory is saved, then commits and pushes. E-mail addresses are removed.
- Rules still come first from `reports/Studio - Locked.md`. If the two disagree, the Locked list wins; tell the home Lead.
- Some memories are about home-only setup (wake tasks, PC1, hooks). Office chats can ignore those.
