# Check: START-VIEW-1, the start sets the Game view (Coder 3)

**PASS WITH NOTES by reading. The code does what the order asks, but nobody has seen it work. The Play button does not set the view, and the director has used that button before.**

Checked at `a4894d1f3`, 27 December, park read to add 546. I read the change, the batch lines, `CwPlainPlay.cs` and the gate that left the fixed size. I ran no Unity. Only `SleeperStart.cs` and report files changed.

**Faults**

1. **The Play button does not set the view.** The page says so, but not what it means for him. On 24 December he "first pressed the Play button" (memory `sleeper-play-1-12-24`). Since then that button also starts the sleeper world, and this is on by default (`CwPlainPlay.cs`). So he can start the right world with the old cropped picture. One start from the menu first avoids it, because the view setting stays until a gate changes it.
2. **After a command line start, the Play button gives the old camp.** This is older than this change. `CwPlainPlay.cs` stands aside for the whole life of an editor opened with `-executeMethod`. The hand gate's editor was opened that way (add 540). If he gets such an editor, stops and presses Play, the sleeper switches stay off. This is by reading, not by a run.
3. **The logged picture size may not be the picture's.** The line reads `Screen.width` from an editor tick, not from the game. There it can give another window's size. Trust the eye first, and the "Game view's window" part of the same line second.

**What holds**

- Every editor name it uses exists in this Unity version (batch line).
- If a step fails, it is written in the log and the Play still starts.
- A batch start sets nothing.

**Not proved**

- That the view goes to Free Aspect, 1x and maximized, and that the HUD shows whole. No window was opened. The page says this first.
- That "Free Aspect" is the first entry of the list in his editor.

**For the Lead**

- One windowed start from the menu is owed before the director's own. It takes one look: whole HUD, maximized, and the line "SLEEPER start: the Game view: ..." without "NOT set".
- Hand him an editor opened without `-executeMethod`, and give him the menu as the start: GE > Play the sleeper world.
