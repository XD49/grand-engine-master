# Stoker v09 rig: joint table (MOB-LOOK-6b)

Units: metres and degrees. Z is up, the robot faces -Y, and left is +X. Each part's origin is on its pivot. Pose = rest_q @ rotation(local axis, angle).

| Joint (part) | Parent | Kind | Local axis | Limits (deg) | Note |
|---|---|---|---|---|---|
| ankle_L | shin_L | hinge | +X | -60 .. 60 | ankle pitch pin. Negative = toes up. Flat foot: ankle = -(torso pitch + thigh + shin). |
| ankle_R | shin_R | hinge | +X | -60 .. 60 | ankle pitch pin. Negative = toes up. Flat foot: ankle = -(torso pitch + thigh + shin). |
| core_drum | torso | hinge | +Z | 0 .. 150 | the core is a door: vertical side pin, 0 = shut, opens to 150. |
| finger_a1_L | hand_L | hinge | +Y | -80 .. 5 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a1_R | hand_R | hinge | +Y | -80 .. 80 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a2_L | finger_a1_L | hinge | +Y | -80 .. 10 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_a2_R | finger_a1_R | hinge | +Y | -80 .. 80 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b1_L | hand_L | hinge | +Y | -80 .. 5 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b1_R | hand_R | hinge | +Y | -80 .. 80 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b2_L | finger_b1_L | hinge | +Y | -80 .. 5 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| finger_b2_R | finger_b1_R | hinge | +Y | -80 .. 80 | finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80. |
| foot_L | ankle_L | hinge | +Y | -30 .. 30 | ankle roll pin (fore-aft, under the pitch pin): stacked second hinge for sloped ground. |
| foot_R | ankle_R | hinge | +Y | -30 .. 30 | ankle roll pin (fore-aft, under the pitch pin): stacked second hinge for sloped ground. |
| forearm_L | upper_arm_L | hinge | +X | -60 .. 70 | elbow pin. Negative = bend. Rest already has a 58 deg bend, so -60 = 118 deg total. |
| forearm_R | upper_arm_R | hinge | +X | -60 .. 70 | elbow pin. Negative = bend. Rest already has a 58 deg bend, so -60 = 118 deg total. |
| hand_L | forearm_L | swivel | +Z | -50 .. 40 | wrist swivel about the forearm line. |
| hand_R | forearm_R | swivel | +Z | -120 .. 120 | wrist swivel about the forearm line. |
| hatch_ash | torso | hinge | +X | 0 .. 120 | service hatch on a top hinge. |
| hatch_fan | torso | hinge | +X | 0 .. 120 | service hatch on a top hinge. |
| head | torso | swivel | +Z | -150 .. 150 | neck swivel on its ring: full turn clear +-150. |
| heel_spring_L | foot_L | stretch | +Y | - | stretch spring, not driven: aim local +Y at heel_spring_X_target (child of the shin), scale Y = distance / rest length. |
| heel_spring_R | foot_R | stretch | +Y | - | stretch spring, not driven: aim local +Y at heel_spring_X_target (child of the shin), scale Y = distance / rest length. |
| hip_L | torso | swivel | +Z | -15 .. 60 | slewing ring under the hip: leg yaw. Inward stop only from the other foot when the feet stand together; the ring itself turns +-60. |
| hip_R | torso | swivel | +Z | -60 .. 15 | slewing ring under the hip: leg yaw. Inward stop only from the other foot when the feet stand together; the ring itself turns +-60. |
| shin_L | thigh_L | hinge | +X | -10 .. 110 | knee pin. Positive = knee bends (foot goes back). Rest is straight. |
| shin_R | thigh_R | hinge | +X | -10 .. 110 | knee pin. Positive = knee bends (foot goes back). Rest is straight. |
| stick | hand_L | prop | +Y | - | prop held in hand_L; detach to drop. |
| thigh_L | hip_L | hinge | +X | -105 .. 60 | hip pitch pin. Negative = thigh forward. |
| thigh_R | hip_R | hinge | +X | -105 .. 60 | hip pitch pin. Negative = thigh forward. |
| thumb1_L | hand_L | hinge | +Y | -5 .. 80 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb1_R | hand_R | hinge | +Y | -20 .. 80 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb2_L | thumb1_L | hinge | +Y | -5 .. 80 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| thumb2_R | thumb1_R | hinge | +Y | -55 .. 80 | thumb pins. Limits depend on the pose (right thumb meets the hip at rest). |
| toes_L | foot_L | hinge | +X | -70 .. 0 | toe pin with a torsion spring: toes bend up for toe-off (negative); +0 = flat on the ground. |
| toes_R | foot_R | hinge | +X | -70 .. 0 | toe pin with a torsion spring: toes bend up for toe-off (negative); +0 = flat on the ground. |
| torso | root | free | +Z | - | free body (root child): the Coder places it (position + pitch/roll/yaw). Pivot = between the hip pins. |
| upper_arm_L | torso | hinge | +X | -180 .. 90 | shoulder shaft: one axis only (swing fore-aft). No side lift. Negative = arm forward/up. |
| upper_arm_R | torso | hinge | +X | -180 .. 90 | shoulder shaft: one axis only (swing fore-aft). No side lift. Negative = arm forward/up. |
| vent | torso | fixed | +Z | - | fixed to the torso (no joint). |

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
| forearm_m | 0.1777 |
| wrist_to_fingertip_m | 0.1353 |
| shoulder_height_m | 0.8034 |
| height_m | 0.966 |
| mass_kg_assumed | 60 |
| step_length_comfortable_m | 0.255 |
| step_length_max_geometric_m | 0.46 |
| crouch_lowest_fingertip_m | 0.023 |
| feed_stick_tip_to_basket_centre_m | 0.038 |
| sit_seat_height_m | 0.184 |
