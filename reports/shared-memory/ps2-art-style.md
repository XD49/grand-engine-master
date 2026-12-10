---
name: ps2-art-style
description: "Director's art style rule — low poly, low-res PS2-era textures that are NOT too real; applies to concept art too; test first (2026-12-01)"
metadata:
  node_type: memory
  type: feedback
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-01T08:26:51.935Z
---

Art for Grand Engine is low poly with low-resolution realistic PBR textures (about 128 px, nearest filtering), close to PlayStation 2 games. Metals should be dark forged steel but never near-black.

**Update 2026-12-01:** concept art also stays on the PS2 look (not PS1), and must not be too high resolution. The director warned that on an earlier game project a "PS2 style" came out too realistic: the textures looked too real. Aim for the PS2 feel: readable, slightly painted, low-res. Don't use photo-real textures. **Test first** before committing to a look.

**Update 2026-12-01 (calibration card):** realism level B ("simple real, lightly painted") is locked for **concept art only**. The in-game test failed because it read as "noise all over base colour". In-game textures must come from **real photos**, made the way PS2-era games made them (photo-sourced, painted over, baked light), and must **paint in detail the model can't show**, at low pixel res. Art is researching this and redoing the test (work list #19).

**Why:** the director said near-black isn't appealing and wants a PS2-like feel. A past project overshot into photo-real.
**How to apply:**
- Use 8–12 sided cylinders and flat shading.
- Keep metallic below 1 so surfaces don't turn black against dark skies.
- Show renders with sharp pixels.
- For any new look (concept art or textures), show a side-by-side of realism levels on the board before locking.

See [[engine-camera-cutaway]], [[cards-need-visuals]].

**12-09 ~12:55, director:** our hard square pixels (nearest filter) are not the PS2 look; PS2 textures are smooth-filtered (bilinear), hard pixels are PS1. Painting by hand onto Tripo auto-UVs gives jagged, misplaced paint: fix the art workflow before more fixes ("or else they will waste a lot of token"). Lead stopped the paint fixes and proposed a one-model workflow test; not approved yet.

**12-09 ~13:00, director: "Agree with new art workflow."** Approved recipe for Tripo models: bilinear filtering (no hard pixels), re-unwrap into clean even-density islands and bake the Tripo texture across before any painting, details as separate hand-built parts with their own UVs, no 16-colour step. First test = home heat source (WF-1); nothing else is painted until he has seen that sheet.

**12-09 ~13:02:** the older lines above saying "nearest filtering" and "sharp pixels" are SUPERSEDED: bilinear now. Director also wants PS2-size textures ("a little bit more than PS1"). Lead proposal, not yet picked by him: ~64 texels/m buildings (2 m building = 256 atlas, was 512), ~128 texels/m held items and characters; WF-1 sheet shows 128/256/512 for his pick.

**Update 12-09 afternoon (workflow D0, Lead call after the director's "why is H3 blurrier than H2" question):** re-bake onto our own UVs + value recolour blurred the model (-46% measured sharpness) and made it toy-like. New workflow: keep Tripo's mesh, UVs and texture as delivered, only downsize (512 for ~2 m buildings, 256 small props, 128 for our own parts), one global lift x1.25, bilinear, no recolour; changes are separate hand-built parts. No high-poly exists (Tripo smart low-poly, ~4.3k tris); 2048 looks the same at 10 m. DIRECTOR APPROVED 12-09: "Ok I agree with your art process pick". See [[washed-out-look]].

**Update 2026-12-10:** with the factory gone (direction v4), the director says he likes the high-res texture version of the character more and asks to drop the low-res limit. Lead agreed it is technically fine; scope (character only or whole game) and the density target not yet locked. Do not assume 128 px any more; ask or check the latest decision.

**Update 2026-12-10 (TEX-1):** director agrees with 1024 px for the player character (unofficial, he has not played the demo yet). Lead's proposed ladder, not yet confirmed: 1024 character + hand-held, 512 props/buildings, 256 distant; keep 2048 sources. The 128 px rule is dead (it was a factory rule).

**12-10 evening (official, after playing Survival_Anim):** director confirmed 1024 for the character texture. The rest of the ladder (512 props/buildings, 256 distant) is still the Lead's proposal, not confirmed.
