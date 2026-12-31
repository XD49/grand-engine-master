# PACK-FLASH-1: the open pack flashes red when a machine hurts him

The director, 12-31: "Keep the pack open and flash red. Sometimes we might need stuffs while fighting".

- **Switch:** behind `play.one_window` (the one pack and make window). Off: nothing changes.
- **What he sees:** a machine bites him while the window is open: it stays open, and the darker world behind it and a 10 px band just
  outside its edge turn red, then fade. The band lies behind every panel, so no square is covered; a drag in progress goes on.
- **Numbers (numbers.csv, stand-ins, the director tunes):** `pack.hurt_flash` 0.35 (how strong, 0 none to 1), `pack.hurt_flash_s` 0.4
  (seconds to fade).
- **What starts it:** the bite count of the raid's machines and the patrol's (SwarmLife.Bites). Swarm's own files are untouched.
- **Known and kept (the Lead, 12-31):** a bite that does no harm (in the wake-up grace, or while he is held) flashes too.
- **Before this:** nothing closed the pack on a hit, so "stays open" was already so; the flash is what is new.
- **Test:** OneWindowTests.AHitMidDragFlashesRedAndKeepsTheWindowAndTheDrag (open, grab kept, fades, behind every panel, the drop lands).
