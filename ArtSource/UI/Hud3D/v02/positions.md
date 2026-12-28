# Where each piece goes, 1920 x 1080

`png/<piece>.png` is full weight, `png/<piece>_light.png` is light, `@2x` is double size for 4K.
Box is the piece without its rims. Pieces on an edge run past the screen: let the screen cut them. Every PNG has a clear margin round it, so place it at png left and png top.

|piece|box_left|box_top|png_left|png_top|png_width|png_height|margin|has_light|when|note|
|---|---|---|---|---|---|---|---|---|---|---|
|item_bar|579|1005|539|965|842|161|40|yes|all the time|runs off the bottom edge|
|slot_selected|588|1011|578|1001|89|89|10|yes|over the slot in his hand|slot n is + 75 px each; its lower edge is on the screen edge|
|gun_housing|1611|980|1581|950|372|164|30|yes|all the time|runs off right and bottom; glass at + 194, + 12, size 106 x 80|
|injector_frame|1858|904|1836|882|108|108|22|yes|all the time|runs off right; glass at + 34, + 32, size 24 x 26|
|clock_tab|1847|873|1833|859|102|56|14|yes|while the injector waits|also under the fed tile, at -1, 1019|
|tile_a|0|952|-14|938|92|92|14|yes|first state|in the pack list: 14, 528|
|tile_b|76|952|62|938|92|92|14|yes|second state|in the pack list: 14, 616|
|tile_c|152|952|138|938|92|92|14|yes|third state|in the pack list: 14, 704; a fourth starts at a again, + 76|
|life_housing|0|1056|-14|1042|386|52|14|yes|all the time|runs off left and bottom; slot at + 9, + 6, size 340 x 12, as v05|
|life_ice|0|1056|-14|1042|386|52|14|no|show from the left: 358 x cold|one file for both weights|
|plus_plate|361|1055|351|1045|44|44|10|no|all the time|one file for both weights|
|climb_line|1018|616|1006|604|37|182|12|yes|while he climbs|slot at + 4, + 4, size 5 x 150|
|prompt_plate|1099|536|1085|522|190|76|14|yes|example place; moves with the thing|made for 'search', stretch the middle|
|hold_bar|1100|586|1090|576|180|33|10|yes|under the prompt while held|slot at + 4, + 4, 5 high|
|pack_panel|763|516|739|492|441|402|24|yes|pack open|slots at + 12, + 42, step 75|
|hand_panel|1179|687|1155|663|453|231|24|yes|pack open|rows at + 16, + 42 and + 108, size 373 x 60|
|list_panel|0|516|-24|492|613|312|24|yes|pack open|runs off left; glass at + 467, + 15, size 80 x 28|
|map_ring|552|68|528|44|864|864|24|yes|on M|middle 960, 476; glass radius 376, not in the file|
