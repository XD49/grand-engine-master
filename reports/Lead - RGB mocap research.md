# RGB mocap research (Lead, 2026-12-02)

RGB mocap means turning ordinary video (a phone or webcam, no suit, no markers) into 3D animation. For us it could animate the player character in raids and the human-like enemies, using clips the director films.

## Two routes

### A. Paid apps (cloud; commercial use is part of the plan)
| Tool | What it is | Price (verify on the vendor page) | Output |
|---|---|---|---|
| Move One (Move AI) | iPhone app, single camera | about $15–18 a month; sources disagree, some say $99 | FBX, USD, MP4 |
| Rokoko Vision 3.0 | webcam or video upload in Rokoko Create, 1–2 cameras | free starter tier; paid tiers are metered (e.g. 600 s of video a month) | FBX, BVH; retargets in Rokoko Studio |
| DeepMotion Animate 3D | upload a video, physics-based clean-up | not found, check their site | FBX, BVH, glTF |

### B. Free / open source (local, needs a GPU; licence problem)
- **GVHMR** is the current base most tools build on: world-grounded motion from one video.
- Wrappers on top of GVHMR:
  - **RGBMocap** (toyxyz; there is also a Mac port): exports FBX, BVH or .blend to Blender.
  - **Motio**: adds hands, outputs SMPL-X and FBX, needs CUDA.
  - **ExMR**: adds hands and feet, exports FBX for Unity.
- **Licence:** GVHMR's weights are for non-commercial research only. The SMPL body model they use needs a paid commercial licence from Meshcapade (from about €2,000 a year for the smallest tier). ExMR is research-only. So **route B is fine for tests and reference, but not for shipping animation** unless the licences are cleared.

## Recommendation
1. Test with a paid app first. Rokoko Vision (free tier) or Move One costs almost nothing to try.
   - Film 3–4 moves we need: run, aim and shoot, crank the lever, get hit.
   - Retarget them onto our rig in Blender, then check them in Unity.
2. Use the open-source GVHMR tools only to block out timing and reference, never as shipped animation.
3. The result goes to Art as stage 0 animation (the PS2 look suits clean, simple loops; mocap needs clean-up and key reduction).

This is parked until Milestone 1 needs character animation (fight feel, track 3), unless the director wants a test now.

## Sources
- Rokoko pricing: https://rokoko.com/pricing/
- Rokoko Vision 3.0: https://www.rokoko.com/insights/introducing-rokoko-vision-3-0
- Move AI pricing: https://www.move.ai/pricing
- 2026 overview of AI mocap tools: https://www.youngju.dev/blog/culture/2026-05-16-ai-motion-capture-animation-2026-move-ai-cascadeur-deepmotion-wonder-studio-rokoko-plask-animatediff-runway-deep-dive.en
- GVHMR: https://github.com/zju3dv/GVHMR
- GVHMR model card (licence): https://huggingface.co/ryanrudes/gvhmr
- RGBMocap Mac port: https://github.com/Deexv/RGBmocap-mac-version
- Motio: https://github.com/ooooo333i/Motio
- ExMR: https://github.com/twehrbein/ExMR
- SMPL licence: https://smpl.is.tue.mpg.de/license.html
- Meshcapade licences and prices: https://meshcapade.com/assets/avatar-tech
