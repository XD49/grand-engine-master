# Stoker v12b rig: joint table (MOB-RIG-3; same joints as v12)

Units: metres and degrees. Z is up, the robot faces -Y, and left is +X. Each part's origin is on its pivot. Pose = rest_q @ rotation(local axis, angle).

Triangles: 7374 without the held stick, 7394 with it (player budget 7,452). v11c was 7196.

| Joint (part) | Parent | Kind | Local axis | Limits (deg) | Tris | Note |
|---|---|---|---|---|---|---|
| ankle_L | shin_L | hinge | +X | -60 .. 60 | 76 | ankle pitch pin. Negative = plate front up. Flat foot: ankle = -(torso pitch + thigh + shin). |
| ankle_R | shin_R | hinge | +X | -60 .. 60 | 76 | ankle pitch pin. Negative = plate front up. Flat foot: ankle = -(torso pitch + thigh + shin). |
| core_drum | torso | hinge | +Z | 0 .. 150 | 1558 | the core is a door: vertical side pin, 0 = shut, opens to 150. Grille + fan + ember basket are one mesh; lift off = unparent from torso at pivot_core_lift. |
| core_embers | core_drum | fixed | - | - | 96 | embers in the basket, own material c12_embers: emission = vertex colour R (glow share) x heat. Hide = empty basket. |
| core_fuel | core_drum | fixed | - | - | 16 | two sticks lying in the basket (fed wood). Hide = no fuel. |
| finger_a1_L | hand_L | hinge | +Y | -80 .. 5 | 32 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a1_R | hand_R | hinge | +Y | -80 .. 80 | 32 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a2_L | finger_a1_L | hinge | +Y | -80 .. 10 | 12 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a2_R | finger_a1_R | hinge | +Y | -80 .. 80 | 12 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b1_L | hand_L | hinge | +Y | -80 .. 5 | 32 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b1_R | hand_R | hinge | +Y | -80 .. 80 | 32 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b2_L | finger_b1_L | hinge | +Y | -80 .. 5 | 12 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b2_R | finger_b1_R | hinge | +Y | -80 .. 80 | 12 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| foot_L | ankle_L | hinge | +Y | -30 .. 30 | 52 | ankle roll pin (fore-aft, under the pitch pin): stacked second hinge for sloped ground. |
| foot_R | ankle_R | hinge | +Y | -30 .. 30 | 52 | ankle roll pin (fore-aft, under the pitch pin): stacked second hinge for sloped ground. |
| forearm_L | upper_arm_L | hinge | +X | -60 .. 70 | 146 | elbow pin. Negative = bend. Rest already has a 58 deg bend, so -60 = 118 deg total. |
| forearm_R | upper_arm_R | hinge | +X | -60 .. 70 | 146 | elbow pin. Negative = bend. Rest already has a 58 deg bend, so -60 = 118 deg total. |
| hand_L | forearm_L | swivel | +Z | -50 .. 45 | 178 | wrist swivel about the forearm line. |
| hand_R | forearm_R | swivel | +Z | -120 .. 120 | 178 | wrist swivel about the forearm line. |
| hatch_ash | torso | hinge | +X | 0 .. 120 | 84 | service hatch on a top hinge. |
| hatch_fan | torso | hinge | +X | 0 .. 120 | 84 | service hatch on a top hinge. |
| head | torso | swivel | +Z | -150 .. 150 | 216 | neck swivel on its ring: full turn clear +-150. |
| heel_spring_L | foot_L | stretch | +Y | - | 96 | stretch spring, not driven: aim local +Y at heel_spring_X_target (child of the shin), scale Y = distance / rest length. |
| heel_spring_R | foot_R | stretch | +Y | - | 96 | stretch spring, not driven: aim local +Y at heel_spring_X_target (child of the shin), scale Y = distance / rest length. |
| hip_L | torso | swivel | +Z | -25 .. 60 | 68 | turning race in a socket sunk under the hip: leg yaw. Inward stop only from the other foot when the feet stand together; the ring itself turns +-60. |
| hip_R | torso | swivel | +Z | -60 .. 25 | 68 | turning race in a socket sunk under the hip: leg yaw. Inward stop only from the other foot when the feet stand together; the ring itself turns +-60. |
| pivot_core_hinge | torso | pivot | +Z | 0 .. 150 | 0 | empty on the door pin (same place as core_drum's origin). |
| pivot_core_lift | core_drum | pivot | - | - | 0 | empty on the carry handle top: where the hand grips when the core is lifted off. |
| shin_L | thigh_L | hinge | +X | -10 .. 110 | 166 | knee pin. Positive = knee bends (foot goes back). Rest is straight. |
| shin_R | thigh_R | hinge | +X | -10 .. 110 | 166 | knee pin. Positive = knee bends (foot goes back). Rest is straight. |
| stick | hand_L | prop | +Y | - | 20 | prop held in hand_L; detach to drop. |
| thigh_L | hip_L | hinge | +X | -105 .. 60 | 286 | hip pitch pin. Negative = thigh forward. |
| thigh_R | hip_R | hinge | +X | -105 .. 60 | 286 | hip pitch pin. Negative = thigh forward. |
| thumb1_L | hand_L | hinge | +Y | -5 .. 80 | 32 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb1_R | hand_R | hinge | +Y | -20 .. 80 | 32 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb2_L | thumb1_L | hinge | +Y | -5 .. 80 | 12 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb2_R | thumb1_R | hinge | +Y | -55 .. 80 | 12 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| torso | root | free | +Z | - | 2094 | free body (root child): the Coder places it (position + pitch/roll/yaw). Pivot = between the hip pins. |
| upper_arm_L | torso | hinge | +X | -180 .. 90 | 302 | shoulder shaft: one axis only (swing fore-aft). No side lift. Negative = arm forward/up. |
| upper_arm_R | torso | hinge | +X | -180 .. 90 | 302 | shoulder shaft: one axis only (swing fore-aft). No side lift. Negative = arm forward/up. |
| vent | torso | fixed | +Z | - | 222 | fixed to the torso (no joint). |

## Lengths

| Measure | Value |
|---|---|
| thigh_m | 0.1082 |
| shin_m | 0.169 |
| foot_height_ankle_pin_m | 0.0575 |
| foot_height_roll_pin_m | 0.03 |
| hip_width_m | 0.2326 |
| hip_height_stand_m | 0.3347 |
| hip_swivel_height_m | 0.3835 |
| upper_arm_m | 0.2038 |
| forearm_m | 0.1778 |
| wrist_to_fingertip_m | 0.1353 |
| shoulder_height_m | 0.8034 |
| height_m | 0.966 |
| mass_kg_assumed | 60 |
| step_length_comfortable_m | 0.255 |
| step_length_max_geometric_m | 0.46 |
| crouch_lowest_fingertip_m | 0.023 |
| feed_stick_tip_to_basket_centre_m | 0.034 |
| sit_seat_height_m | 0.184 |
