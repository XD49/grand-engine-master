# Check: OFFICE-RETEST-5, the mouse with no button (Office, `7152d7db1`, game `3c907c0f7`)

**PASS.** The fault is proved on all three seeds, and this is a good "before" for Coder 3's mend.

Checked: the page, all three run logs, the test `CwProbeMouse66.cs` (`dbf8f6c59`), `WalkerInput.cs`, and all nine stills.

## What holds

- After every lift the view turns 0.0° with no button, 9 of 9. After one left click it turns 48.0 to 58.2°.
- Just before each death and Alt+R the same mouse move turned the view 51.0 to 63.0°. So the test's mouse works.
- The test never sets the lock or `CursorGate.Driven`. Driven is False in every reading. This is what the batch gates could not show.
- The cause fits the code. `WalkerInput.cs` turns the view only while the cursor is locked, and there only a left click locks it.
- Only test files differ from `3c907c0f7`, no game code.
- The nine stills show "nothing to strike in reach" after the click, as the page says.

## Notes

1. **The table and the watch disagree by a few frames.** The table says the cursor is free "from the black's 2nd frame". The watch says it is still locked when the black comes and free 4 frames later, on all six blacks. The watch is the exact one.
2. **The weak points are in the message, not on the page.** Three are missing there: focus was given by the test, the click was made only with empty hands, and there is one try of each kind per seed.
3. **The click is not free of effect.** It also counts as a strike: the game answers "nothing to strike in reach". With the axe or the rifle in hand it is not known.

## For the check of the mend

The same test must turn the view on the "1" lines of all three seeds, before any click. Its focus call must be named, because a play with no focus is not covered.

## Not checked

- I ran no Unity.
- A real hand on a real mouse is not tested by anyone here.
