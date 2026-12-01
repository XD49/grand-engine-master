# Art - Concept art methods v0 (work list #18)

Art Director, 2026-12-01. The director asked for a faster, better-looking way to make concept art for the lore than our 3D mock-ups. Board card: **art-concept**.

## The test
One scene from the GM's lore v0 (`reports/Mechanist - Lore whole picture v0.md`): a Bore-temple stone circle in the Wilds at dusk, the Waking Engine's smoke on the horizon, Siphons in the haze. It is a test only, not a culture design; culture detail is on hold until lore #15 is approved.

| # | Way | Picture | Made with |
|---|---|---|---|
| 0 | Grey box (input for 2) | `reports/board/img/Art - concept 0 grey box input.png` | `tools/blender/make_concept_test.py` |
| 1 | AI from text | `reports/board/img/Art - concept 1 AI from text.png` | Meshy text-to-image, model nano-banana-pro |
| 2 | AI paint-over of the grey box | `reports/board/img/Art - concept 2 AI paint-over.png` | Meshy image-to-image, nano-banana-pro, grey box as reference |
| 3 | Blender painterly, no AI | `reports/board/img/Art - concept 3 Blender painterly.png` | same script: EEVEE haze box, low sun, Kuwahara + bloom |
| – | All four side by side | `reports/board/img/Art - concept compare 2x2.png` | `tools/blender/make_concept_cards.py` |

Full-size sources, the prompts and the Meshy meta are in `ArtSource/Concept/T18_StoneCircle/`.

## Results
| Way | Speed per picture | Holds our shapes | Cost | Set-up | Notes |
|---|---|---|---|---|---|
| 1 AI from text | 20 s | Low | 9 credits | ready | Best for mood. The towers came out close to the brief, but the Siphons became other creatures, the dead engine became a car engine and the camera rose. |
| 2 AI paint-over | 16 s, plus about an hour of grey box | High | 9 credits | ready | Kept the camera, horizon, tower shapes, glowing dot rings and Siphons. Drift: it moved the smoke closer, added a second fallen tower and moved the dead engine forward. Change the prompt or mask to pin these. |
| 3 Blender painterly | 2 min per render, plus about an hour of set-up | Exact | free | ready | It reads as a 3D render with a filter; the ceiling is low without hand painting. |
| 4 Human artist | 3–7 days per scene | High, after a brief | about US$150–600 per scene; a style pack of 5 is about US$1,000–3,000 | find and brief someone | Rough market guide, not a quote. AI drafts and grey boxes become the brief. |

- **Meshy account:** 2,584 credits left (822 refill monthly), about 280 pictures. The test used 18.
- **ComfyUI (not tried):**
  - The app is installed in `Documents/ComfyUI`, and the GPU (RTX 5060 Ti, 16 GB) can run SDXL or Flux with ControlNet.
  - It has no image model, only the Wan 2.2 video model. A 7–12 GB model download is needed first, and that needs the director's OK.
  - It would be free and private, and ControlNet (depth or edges from our grey box) holds shapes tighter than Meshy's paint-over.

## Recommendation: a mix
- Use **1** to explore mood and lore: several variations per region, cheap and quick.
- Once a place or a locked culture shape matters, Art makes a grey box and uses **2** to paint it over.
- Later, for key art (store page, title screen), use **4**, with the 2 pictures as the brief.
- Skip **3** as a concept method. Keep its fog and light set-up for in-engine look tests.
- Possible next step: set up ComfyUI with ControlNet as a local, free version of 2 (needs the download OK).

## Rules if approved
- AI pictures are references only and are marked as concept. Nothing AI-made goes into the game; in-game assets stay hand-built in the PS2 style.
- Every picture is saved with its prompt (and its input grey box for 2). Versions are never overwritten.
- Player-facing names in prompts and captions use engine and world words only.
- The open card **art-comfyui** (AI texture drafts) is a separate question and stays as it is.
