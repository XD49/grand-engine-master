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
Video: "Is This The End of Paid Motion Capture Subscriptions?" (Stefan 3D AI, 15 min), https://www.youtube.com/watch?v=XF-ouvnWlx8. I read the video's description, the tool's GitHub page and (after installing yt-dlp) the video's auto captions. Part of the video is a sponsor spot for Higgsfield, an AI video service.
- **The tool:** RGB MoCap by toyxyz (https://github.com/toyxyz/toyxyz_RGBMocap, 4.4k stars), a native Windows app that runs locally and, according to the video, works on 8 GB of VRAM.
  - **Inside:** it bundles several models: ExMR, FlowHMR and GVHMR, plus optional PromptHMR, MAMMA for multiple cameras, GEM-X, and hands.
  - **Clean-up:** foot and contact correction, edited on a timeline.
  - **Retargeting:** onto Mixamo, VRM and PMX humanoid characters.
  - **Export:** FBX or BVH, Blender projects, and the UE5 mannequin.
  - **Live:** streams to Blender and to Unreal Live Link.
- **The video's test:** RGB MoCap against QuickMagic (paid) and MetaHuman Animator on 6 AI-generated videos. RGB MoCap won 5 of 6, with the best foot locking, ground contact and stability.
- **Licence (the catch):** the app's own code is MIT, but "third-party components and model files retain their own licenses". The models it runs (GVHMR, ExMR and others) are mostly research or non-commercial, and several use the SMPL body model, which needs a paid commercial licence. So the app is free, but **animation made with it may not be cleared for a commercial game.** Each model's licence must be checked before anything ships.
- **For us:** it fits our pipeline well: Windows, FBX into Blender, Mixamo-style humanoid retargeting into Unity. It needs an NVIDIA GPU.

### From the video's transcript
- **Install:**
  1. Clone the repo and run its install command.
  2. Download three core models by hand, because the repo can't ship them:
     - **SMPL-X** and **MANO**: sign up on their sites.
     - **SAM 3D Body**: a gated Hugging Face model; approval comes quickly.
  3. Download the mocap models in the app's Model Manager. This takes a lot of disk space.
- **Models:**
  - **FlowHMR** was the most accurate and is the one he used most.
  - **ExMR** also tracks the fingers.
  - **MAMMA** handles several cameras and several people.
  - Face tracking uses MediaPipe. He calls it weak, and it needs more VRAM.
- **Settings that matter:**
  - Camera: set "static" if the camera does not move. It gives a better result than "unknown".
  - Ground: flat, or multi-level for stairs.
  - Contact: foot and hand locks, for standing on the floor or touching a wall.
  - Floor height: can be set by hand.
  - Resource mode: auto, or low memory (slower).
- **Hardware:** on an 8 GB VRAM laptop the GPU was enough, but **system RAM was the limit**. He had to close other apps. One clip took about 2 minutes to reconstruct.
- **The test:** 6 AI-generated clips: walk, backflip, breakdance, hip-hop, sword attack, talking and a run. All three results were viewed together in Unreal.
  - **QuickMagic** (paid, about $1 a clip) came last. Hands went through the floor, the floor was not found, and the feet slid on the run.
  - **MetaHuman Animator** is free but hard to set up and tied to Unreal. It was close to RGB MoCap and a bit more dynamic on the sword attack, but the feet drifted on the run.
  - **RGB MoCap** won 5 of 6. Its run was "flawless", and it gives the most control over foot and hand locks.
- **His workflow:**
  1. Generate a short AI video of the move. The shortest is about 3 s, made in slow motion and sped up later.
  2. Run RGB MoCap with a preset known to work for that kind of move.
  3. Claude assembles it in Blender.
  4. He reviews it, mostly the speed.
  5. The agent adds it to the game.

  He says this saves hours of fixing compared with having Claude key the animation from the video.
- **New licence point:** SMPL-X and MANO are free for research only, and SAM 3D Body has its own licence. This adds to the licence catch above: all three must be cleared before shipping. AI-generated source video is a second question, because that service's terms decide who owns the clip.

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
