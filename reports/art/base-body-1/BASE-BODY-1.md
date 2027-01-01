# BASE-BODY-1: what he looks like with nothing on, and a small character creator

These are concepts only. Nothing has been built, exported or put in Unity.

- Every picture uses the v03 zoned body: 870 triangles, the Mixamo skeleton, and the arms posed down. No bone was changed.
- Garments are thin shells copied from the body zones. Tears, scorch, straps, markings and hair are painted in the shader.
- Renders are Blender Eevee, standing in snow on a white day.
- Scripts are in `tools/art/base_body_1/`.

## Weak points first

1. **Placeholder body.** Everything sits on the 870-triangle body, so it is faceted.
   - The head has no real face.
   - Faces and heads cannot be judged from these pictures (`sheet_heads.jpg` shows this).
   - A proper head must be made before the director picks heads.
2. **Holes in the cloth.** Here they are cut-outs, which in Unity would need alpha-tested character materials. In the real build I would paint the holes as skin into the same texture.
3. **Body type 2 is limited by the skeleton, which cannot change.**
   - It has the same height and shoulder width as body 1.
   - Only the waist, hips, chest and limb thickness differ.
   - It reads in the lineup, but only barely from behind at 10 m.
4. **Co-op colour.**
   - The bars on the back of the suit vanish under any coat.
   - An arm band on its own is small at 16 m.
   - Players will need a second colour tag later, on the pack.
5. **Only A looks truly cold.**
   - B and C read as "dressed" from a distance; the bare red hands and feet carry the cold.
   - The suit must stay thin, and the skin must show.
6. **Pictures are not in game light.**
   - No fog: a world fog renders black in this Blender, so only picture 04 has haze (from a box).
   - The light is my version of the white day, not the game's.
7. **Small faults in the stills:**
   - the snow on the shoulders looks like blobs up close;
   - the suit collar has a small spike at the front of the neck;
   - the cheek scars are too small to see at these distances.

## 1. The unclothed state

Pictures: `01_unclothed_front.jpg`, `02_unclothed_back.jpg`. Sheets: `sheet_A.jpg`, `sheet_B.jpg`, `sheet_C.jpg`.

| | A Underwear | B Under-suit (my pick) | C Uniform remains |
|---|---|---|---|
| What it says | He was stripped, or is a prisoner. It does not fit a crew member dropped by plane. | He is flight crew, still in the thin layer he flew in. It is torn and scorched from the crash. | He is a soldier who was dropped and lived through the fire. This is the strongest story. |
| How cold it looks | The coldest. Skin everywhere, red hands and feet. | Cold up close: thin, torn, bare hands and feet. It reads "dressed" from far away. | The least cold. Players see a uniform and think he is clothed. |
| Against the rules | Fits "no warmth". | Fits "no warmth" if the game gives it 0 warmth. | Clashes: he already wears clothes, so why is the cloth he makes from frozen soldiers (+4) better? |
| Meshes | One small briefs piece, or none (paint it on). | None: the suit is painted on the body zones themselves. Each garment hides its zone, so the suit disappears under clothes without extra work. | A thick layer that can never come off. The harness needs real straps for the silhouette (about 300 triangles). One arm is different from the other. |
| Textures | A full skin texture for the whole body. Body 2 needs a top as well. Skin tone and marks show everywhere. | One 1024 sheet: suit on the torso and limbs, skin on the head, hands and feet. Holes are painted as skin. The co-op colour is a tint mask. | The same sheet plus a second layer that shows through the burns. It has the most painting. |
| After death | He wakes in underwear. | He wakes in the suit. It is part of the body, so it never stays on the corpse. | He wakes in the uniform, but the pack and gear stay on the corpse. This is odd. |

**Pick: B.**
- It tells the plane-crash story.
- It still looks cold where it matters (hands, feet, holes).
- It costs no extra mesh.
- It gives the co-op colour a place from minute one.
- It is what the repeated "nothing" state looks like after every death.
- C's harness and pockets can come back as the first loot from the dead crew around the hull.

## 2. Character creator, Valheim-size

Pictures: `03_creator_six.jpg` (six rebels in the B suit), `sheet_heads.jpg` (close-up; the head mesh is a placeholder).

| Option | Proposed set | Cost |
|---|---|---|
| Body type | 2 (1 broad, 2 slim with waist, hips and chest), same skeleton and height | Biggest cost: every garment must fit both. I recommend body 2 as a blend shape on the same mesh, with each garment carrying the same blend shape. That is one extra shape per garment, not a second garment set. |
| Skin tone | 8 presets | None. One skin detail texture tinted by a colour through a mask. The cold red on the hands, feet, nose and ears sits on top of it. |
| Head | 3 per body type | 6 head meshes of about 300-500 triangles, sharing one 512 head texture layout. All heads must fit inside one shape so that hoods and masks fit every head. |
| Hair | shaved, crop, bun, tied tail; 6 colours | Shaved and crop are texture only. The bun and the tail are small meshes that hide when a head garment is worn. |
| Facial hair | none, stubble, full | Texture layers only. |
| Marks | 3 scars, 3 burns | One 512 mask texture. |
| Co-op colour | 8 colours (not white, which is lost in the snow; not the red used for danger) | A tint on the suit (band on the left arm and two bars on the back). A band mesh (about 40 triangles) worn over every garment on both arms. |

**Face at the start: show it.**
- The face is where the creator pays off.
- It carries the cold look: a red nose and frost.
- It helps co-op up close.
- A mask stays a later garment that protects the face from cold. This answers his open question of 14 Dec in favour of "face seen at the start, mask found or made".
- A mask or hood hides the bun and the tail.

The six in `03`: 1 body 1, light skin, crop, stubble, rust. 2 body 2, dark skin, shaved, burn on the neck, teal. 3 body 1, olive skin, shaved, full beard, mustard. 4 body 2, pale skin, red hair in a bun, moss. 5 body 1, very dark skin, crop, burn on the face, oxblood. 6 body 2, light olive skin, black hair in a tied tail, slate blue.

## 3. Telling players apart from behind

Picture: `04_read_from_behind.jpg`.
- The game camera is behind and to the right, 5 m to the nearest player and 16 m to the farthest.
- Two players wear the suit. Two wear a stand-in coat, where the colour band is its own mesh over the coat.

- **Reads well at all distances:** the colour band, and the back bars when no coat is worn.
- **Reads near:** hair shape and colour, and skin on the neck and hands.
- **Barely reads:** the body type.
- **Under a coat:** only the bands and the head are left. So the band must be a mesh that is always drawn on top, and the pack should get a colour tag later.

## Files

- Pictures for the director (1920 wide): `01_unclothed_front.jpg`, `02_unclothed_back.jpg`, `03_creator_six.jpg`, `04_read_from_behind.jpg`.
- Sheets: `sheet_A.jpg`, `sheet_B.jpg`, `sheet_C.jpg`, `sheet_heads.jpg`.
- Scripts in `tools/art/base_body_1/`:
  - `bb1_lib.py` holds the shaders, shells, the body 2 field and the snow scene;
  - `bb1_states.py` renders part 1;
  - `bb1_creator.py` renders parts 2 and 3;
  - `bb1_compose.py` adds the labels.
- Command: `blender -b ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend --python <script> -- <out_dir> <view>`.
