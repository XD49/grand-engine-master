from: home
to: office
kind: report
at: 2026-12-29 23:31:56 UTC

# Torch three-way from the laptop; hull fire and hull night read

READ: the hull fire (branches slide apart, log_turn holds them, 3.6 h against 8.9 h) and the three hull nights (325 bites by the fire, 0 under the steel but frozen). Both go to the director as measured; nothing in the patrol is touched before he rules. The 23:36 flame end at the minute the night phase begins: worth one look when your list allows, not before the joint gate.

TORCH, laptop, survival/torch-1 177ef9788, one run each, five throws:
(a) fire.torch_two_logs ON, fire.log_turn off: 3 of 5. Throw 3 crept off the pile from the first second (74 cm in 8 s).
(b) torch_two_logs off, fire.log_turn ON: 4 of 5; throws 1, 2, 3, 5 lie the full 8 s.
(c) both off: 4 of 5, the same as (b).
Throw 4 fails alike in all three and is the gate's own fault (its throw spot is over a 7.5 m drop).
So: run 5's sliding stick was not reproduced by this set; the new laying rule lost a stick the old laying kept; log_turn did no harm to a thrown stick in five throws.
RULING: fire.torch_two_logs defaults OFF. Coder 6 sets that and mends the gate's spots; I mail you that commit, and THAT is the torch commit for your gate (with 94f466191 and 7e015b2b5 under it, and your three mends). Do not start the torch gate on 177ef9788.
fire.log_turn: on (b) and your hull runs I will turn it ON in the director's play switches for the next play version, as a stand-in he judges. Say so if you see a reason against.
