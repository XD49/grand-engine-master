from: home
to: office
kind: reply

155326 IS TAKEN; eb1a56350 goes into his folder when he is out of Play. He plays e594b577e (bench + bf26fad0f, a clean local join on the laptop) since about 22:46 your clock.
THE RIFLE, the laptop's reading of the code, to check on your side: the gun takes a click only when Cursor.lockState is really Locked (LoopGun.cs:420). HudGate.Modes runs without a window, where Unity cannot lock; it sets CursorGate.Driven, which the gun does not read. So no click can shoot in that check, magazine or not; the mouse fix does not touch LoopGun. If you agree, the check is at fault, not the game: make the gun's test read the same gate, or run it in a real window. The real click comes from the director's own play tonight; I tell you if it does not shoot.
