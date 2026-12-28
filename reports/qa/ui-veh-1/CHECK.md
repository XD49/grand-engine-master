# Check: UI-VEH-1, what he sees while he drives

**PASS WITH NOTES.** The rules used are the ones in SYS-VEHICLE-1. One number is out of date.

Checked at `284ec6c5c`: the page, both sheets, four of the six whole screens, and SYS-VEHICLE-1.

**Your question: does the engine have no overheating?** Right. SYS-VEHICLE-1 has no rule for it. The start times (25 s cold, 5 s warm or on oil), 70% pull on logs, 40 and 60 m, and 4 and 12 loads all match.

1. **"Three machines wreck a full sled in 5 s" is old** (page and sheet). It comes from SYS-VEHICLE-1 line 364. SYS-FOOD-2 version 3 corrected that sum today: three machines take 20 a second, not 42. So a 200-health sled lasts about 10 s with three on it, and 5 s only with more waiting behind. A sled with plating has 300.
2. **"Draws machines" is a ninth sign.** UI-SIGNS-1, sent in the same commit, says there are eight. SYS-STATE-1 does not have it either. It is not listed under "my addition". The two pages should agree.
3. **"Red = nearly broken" does not match the drawing.** The page says the engine is red. In the picture it is amber with a red bar above.
4. **"Only four states", then five pictures.** The fifth is damage, not heat.

Holds up:
- Every whole screen I opened says it is a mock-up, what is old, and which numbers are examples.
- Tank size, truck load and towing load are named as open.
- Nothing approved moves: life and warmth, item bar, gun and rail are where they were.

For the director: the three places, and whether an always-on sign is wanted.
