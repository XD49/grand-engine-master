# Brief: Coder 1, Sat 5 Dec 10:00: THROWAWAY smelter test
Lead, 2026-12-05 09:58 Bangkok. GO from the director (relayed by the PA, his words ~10:10: "we can do a throwaway smelter test now. So lead can suggest a better idea on the smelter.").

**Where:** `D:\Game Dev\GE-rebuild`. `git fetch`; branch **`lab/smelter-continuous`** from `origin/main` (73e01862 or newer). Throwaway: never merged, nothing locked, main untouched. Push the branch so the Lead can look.

## The idea to test
Plan: `reports/Lead - Smelter change plan (for the 13-15 talk).md`. While the engine is ON it keeps smelting whatever is in the trays, like a Factorio furnace. No ignite -> batch -> ship -> report rounds.
Start from the Lead's picks:
1. Output full -> smelting pauses, fuel kept, a lamp/HUD line says so.
2. Fuel burns only while smelting.
3. Ore in as today (hand + belts + inserters into the trays).
4. Raids: leave Director timing as close to today as you can (just note how it reads ships).
5. A rev raises **heat**. Heat -> faster smelting + an ore multiplier; heat decays over ~2-3 min. Past red = crack risk as today.
6. No report screen; a small toast per finished bar or per minute.
7. One ore at a time (1 slot), ~3.2 s per bar at base heat.

## Rules
- Quick and dirty is fine: a knob `smelt_continuous 1` switch, or a hack in EngineCore. Put new numbers in knobs.csv rows `smelt_*` so we can tune them.
- Don't fix the tutorial, tests or golden check for this. Note what breaks.
- Time box: stop by **12:30** wherever you are.

## Bring back (in `reports/Coder - Throwaway smelter test.md`, on the branch)
1. A short clip or 2-3 screenshots of it running (reports/playtest/).
2. Play it yourself 10 min + a bot run if the bot still works: bars/min vs today, how often the player has to touch the engine.
3. What felt good, what felt flat, what surprised you.
4. Your real cost estimate for doing it properly (days), which files.
5. One better idea if the test suggests one.
Message the Lead (under 10 lines) when done.

## Don't touch
Coder 2's fight files. main.
