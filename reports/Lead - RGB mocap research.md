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

## The director's video: RGB MoCap (toyxyz) vs paid tools
Video: "Is This The End of Paid Motion Capture Subscriptions?" (Stefan 3D AI, 15 min), https://www.youtube.com/watch?v=XF-ouvnWlx8. I read the video's description and the tool's GitHub page; the captions could not be read.
- **The tool:** RGB MoCap by toyxyz (https://github.com/toyxyz/toyxyz_RGBMocap, 4.4k stars), a native Windows app that runs locally and, according to the video, works on 8 GB of VRAM.
  - **Inside:** it bundles several models: ExMR, FlowHMR and GVHMR, plus optional PromptHMR, MAMMA for multiple cameras, GEM-X, and hands.
  - **Clean-up:** foot and contact correction, edited on a timeline.
  - **Retargeting:** onto Mixamo, VRM and PMX humanoid characters.
  - **Export:** FBX or BVH, Blender projects, and the UE5 mannequin.
  - **Live:** streams to Blender and to Unreal Live Link.
- **The video's test:** RGB MoCap against QuickMagic (paid) and MetaHuman Animator on 6 AI-generated videos. RGB MoCap won 5 of 6, with the best foot locking, ground contact and stability.
- **Licence (the catch):** the app's own code is MIT, but "third-party components and model files retain their own licenses". The models it runs (GVHMR, ExMR and others) are mostly research or non-commercial, and several use the SMPL body model, which needs a paid commercial licence. So the app is free, but **animation made with it may not be cleared for a commercial game.** Each model's licence must be checked before anything ships.
- **For us:** it fits our pipeline well: Windows, FBX into Blender, Mixamo-style humanoid retargeting into Unity. It needs an NVIDIA GPU.

## Recommendation
1. Test with a paid app first. Rokoko Vision (free tier) or Move One costs almost nothing to try.
   - Film 3–4 moves we need: run, aim and shoot, crank the lever, get hit.
   - Retarget them onto our rig in Blender, then check them in Unity.
2. Use the open-source tools (RGB MoCap is the best packaged one) for tests, timing and reference. To ship with them, first find a model whose licence allows commercial use (check each model in RGB MoCap's Model Manager), or buy the SMPL commercial licence.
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
