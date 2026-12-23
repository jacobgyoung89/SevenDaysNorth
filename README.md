# Seven Days North
An early-autumn backpacking adventure in Michigan's Upper Peninsula. The original walk and the improved forest are separate scenes.

## Milestone 4 | Loon Lake overnight

Use Day01_Wilderness alone. Press Play and click the Game view. Start a fresh walk to test the full route. The clock starts at 08:00. A world hour takes five real minutes by default. Story Day 01 stays fixed.

- T raises or lowers the watch. In the Editor or a development build, F6 advances the sky by one hour for inspection. F3 shows interaction diagnostics.
- Tab opens the pack. Select equipment in the green list and use its placement button. Face level ground and look down. Walk or turn to adjust the preview. E or left click confirms. Q cancels. Aim at deployed equipment and press X to cycle available actions, then E to perform the one shown. Keep looking at the object until the action completes.
- Look for forked brown bundles on the edges of the trail. Collect a few on the way north. Follow the map to the western shore of Loon Lake. Try open ground inland from the water. Keep extra room around the tent for the fire.
- Place the pack from Trail pack. Tab works within six metres. Farther away it gives a bearing and distance back. Aim at the bag for Open pack or Wear pack. Select Tent to pitch. Keep the entrance clear. At the tent, use X to choose a door, sleeping bag or packing action.
- Fire starter places a stone ring. Add a stick, strike the rod, then add more wood as needed. Use X to find Extinguish. Cook kit places a gas stove. Aim at either heat source to select one shared kettle, pot or pan.
- With an empty bottle, equip B and use E in shallow water. Lake water starts untreated. Pour it into the kettle and light the burner. Wait for the boil cue. Check the status before transferring water back. Never mix a treated batch into a bottle containing untreated water. Fire and water rules are simplified game mechanics and do not provide outdoor safety guidance.

### Coffee, supper and night

1. Choose Cook kit in Tab and place the stove. Aim at it and choose Set kettle, Pour water and Light stove. The default boil takes about eight real seconds. Watch for steam and the ready message. X cycles actions on the heat source. Use the status action to check progress. Choose Return water if you only need drinking water.
2. For coffee leave at least 250 ml of boiled water in the kettle. Choose Prepare coffee, Pour through filter and Pick up coffee. G recalls or stows the mug. R takes a 50 ml sip. Five sips finish a cup. Return spare water to the bottle and lift off the empty kettle.
3. Set the pot for maple oats or the frying pan for potato hash. Pour 250 ml of drinking water. Select Add, wait for the meal cue, eat and lift off the empty cookware. If using the fire, add more fuel when needed. Close the gas valve and extinguish the ring with X and E. Active heat blocks sleep. Leaving the area shuts it down.
4. Aim at a suitable rock or fallen log, choose Sit by pack or press Z on dry ground. Z stands up. Try the mug, compass, map, journal and watch while seated. With both heat sources out, Y toggles fast rest. Use the watch to catch sunset. Turn fast rest off around 23:00.
5. Unzip the tent, enter and choose Lay sleeping bag and Zip door. Select Sleep. The default eight hours take you from 23:00 to 07:00. The world day changes independently of the notebook chapter. Try Escape > Save walk and Load walk inside the pitched tent.
6. Unzip and step outside. Roll the bag before packing the tent. Empty and remove cookware before packing the stove. Clear the extinguished ring, then wear the pack. Verify remaining food, fuel, water and collected branches after another save/load.

Controls, time rate, action duration, camera motion, branch yield and mass, burn rate, boiling and cooking durations, rest rate and sleep hours are under Wilderness > Trek. On Low, compare Game view Stats on the trail, with a fire and stove running, and while reading at camp. Check aiming from different sides, sleeve overlaps, audio levels and comfort during transitions.

Version 1 walk saves import in memory with a fresh camp. The original slot changes only on explicit save. Try a spare save before replacing a favourite walk.

## Milestone 3.1 | First-person handling

Open Day01_Wilderness alone in Unity 6000.7.1f1. Wait for scripts to reload, press Play and click the Game view. No manual rig setup or scene rebuild is needed. Keep Low active and try these steps before loading an older save.

1. Walk a few steps toward the stump on the left. Get within about two metres of the wrapped bar and look down until a dot and pickup prompt appear. Press E or left-click. Keep looking at the bar until the hand closes. Try looking away mid-reach first, then retry. Tab should show five bars after a successful first pickup.
2. Press F once, then walk and sprint. The light raises with a switch click. F switches the beam again. Right mouse brings the grip closer. Press C to try the smaller compass. Turn, inspect, then press Q to stow.
3. Press M to unfold the map and walk slowly. Use right mouse or R to inspect. Press J to open the journal, R to turn a page, then Q to close it.
4. Equip the compass, open Tab, select Oat bars and click Eat one. Watch the wrapper open. The count and nutrition change at the bite. Try Q or Tab before the bite on a fresh walk. Cancellation before the bite spends nothing. After the bite, cancellation cannot undo it. A completed meal returns to the previous held item.
5. Press B then R or use Drink in the pack. Check that 200 ml is used at the sip and that the cap returns. Use Escape > Save walk and Load walk to verify the pickup and remaining supplies. Lake water is still untreated. Stay in the shallows through the fill motion.
6. In Edit Mode, Wilderness > Trek contains Interaction Distance, Handling Motion and Camera Motion. Set Camera Motion to zero to remove the action dip. Head Bob remains independent. Check actual Game view FPS and watch for arm clipping or unreadable text.

## Milestone 3 | Day 01 field test

1. Open Unity 6000.7.1f1 and let the scripts import. Open Assets/Scenes/Day01_Wilderness.unity alone. Keep Wilderness > Quality on Low. Press Play and click the Game view. The equipment, pickup and register are created at runtime. No scene save or manual setup is necessary.
2. Press Tab. Select a row to see mass, quantity and description. Eat an oat bar. Check that nutrition increases and weight falls. Equip the bottle, close the pack and press R to drink. Check the remaining millilitres. At the trailhead, look down at the wrapped bar on the stump on the left, walk close and press E. It can be picked up once. Read the gold blaze on the right with E.
3. Press M and compare the reddish trail and blue water with the landscape. Hold right mouse to inspect. Press C and turn through a full circle. The red tip tracks north. Q frees your hands. Escape opens the trail break menu, including the optional position marker.
4. Walk north to Birch Bend. Look at the register beside the tread and press E. Press J and turn pages with R. Approach the lake and check the new journal entry. Try F against a nearby shaded tree, then F again to save battery.
5. Save with Escape > Save walk before emptying drinking water. In Tab select Water bottle > Empty bottle > Confirm empty. Close the pack and hold the bottle with B if needed. Wade in and press E. Check the untreated warning, then try R. Drinking must be blocked. Use the Milestone 4 kettle to treat the sample. Return to shore and load the earlier save.
6. Sprint until winded, walk or stand still and watch stamina recover in Tab. The pack freezes needs while open. The Escape menu lets you save, load, toggle the locator or confirm a restart. Restart does not overwrite the last save. Each new Play session starts fresh until you choose Load walk.
7. Compare Stats at 1280 by 720 on Low while walking, holding a map and using the flashlight. Note stutter on first use, any clipping, unreadable labels or blocked prompts. Check the Console. Stop Play before adjusting controls, north, labels, capacities and rates under Wilderness > Trek.

| Input | Action |
| --- | --- |
| WASD, mouse, left Shift, left Ctrl | Walk, look, sprint, crouch |
| T, G, R | Watch, mug, use or sip |
| X, E or left click, Q | Cycle action, confirm, cancel or stow |
| Z, Y | Sit or stand, toggle accelerated rest |
| Tab, Escape | Open or close pack, close interface or take a trail break |
| E or left click | Read, collect an item or fill an empty held bottle in the shallows |
| M, C, J, B | Toggle map, compass, journal or bottle |
| F | Equip and switch on flashlight, then toggle beam |
| R | Drink, turn page, switch beam or toggle close view for map and compass |
| Hold right mouse, Q | Inspect, stow |

See [backpacking architecture](Docs/TECHNICAL_ARCHITECTURE.md) for save format, limitations and checks.

## Milestone 2.1 | Wading test

Open Day01_Wilderness in Edit Mode after scripts finish compiling. Choose Seven Days North > Rebuild Wilderness once if the scene was already open. Press Play, follow the trail north and turn right at the lake. Walk into the water while holding Shift. Check that the viewpoint lowers with the lakebed, entry makes a splash, steps become slower and slosh, and sprint fades out. Hold forward at the limit, move diagonally along it, crouch, then back out. Check that the camera stays above water, no footsteps repeat while idle and running returns ashore. Repeat on another bank. Stop Play and select Wilderness > Trailhead > Wading to adjust depth and speed.

## Milestone 2 | Wilderness

1. Open the project in Unity 6000.7.1f1. If it was already open, use Assets > Refresh and wait for compilation.
2. Open Assets/Scenes/Day01_Wilderness.unity by itself. The Wilderness root rebuilds on load. Leave Quality at Low and Density at 1 for the first walk.
3. Press Play, click the Game view and use WASD and mouse. Hold left Shift to sprint or left Ctrl to crouch. Escape unlocks the cursor. Look at the gold band to the right of spawn and press E.
4. Walk north, listening to the change from dirt to leaf litter. Look right as the path approaches the lake. Compare shoreline sound, ripples, reeds and the cloud gradient. Listen for a distant call after about 25 seconds. Avoid judging the sky from Scene view if sky display is off.
5. Toggle Stats in Game view. At a fixed 1280 x 720, check frame times at spawn, facing dense foliage, sprinting and looking across water. Record resolution and quality alongside results. The goal is 33.3 ms per frame or better.
6. Stop Play before changing settings. Select Wilderness and adjust Quality, Density or Ambience. Choose Seven Days North > Rebuild Wilderness for an immediate preview. Repeat to confirm a single marker. Save only if you want to persist settings.
7. Open Day01_Trailhead separately for comparison. Keep hand-authored objects outside the generated subtree.

## Milestone 1 | Original trailhead

1. In Unity Hub open the folder containing Assets with Unity 6000.7.1f1. Wait for import.
2. Double-click Assets/Scenes/Day01_Trailhead.unity. Keep just this scene open.
3. In Edit Mode choose Seven Days North > Build Trailhead. Save with Ctrl+S. Repeat to regenerate the same layout. Day 01 holds sensitivity and head bob settings.
4. Press Play and click the Game view. Look with the mouse, walk with WASD, hold left Shift to sprint or left Ctrl to crouch. Escape releases the pointer. Click to recapture.
5. Turn slightly right toward the gold band on the post and press E when prompted. Follow the brown path north to see the lake to your right. Return with S or turn around.
6. Stop Play. Check Console for errors. Repeat the build and verify one Day 01 and one marker. Record Game view resolution, Stats FPS near the lake, sticking points and any discomfort.

See [design](Docs/GAME_DESIGN.md), [architecture](Docs/TECHNICAL_ARCHITECTURE.md), [roadmap](Docs/DEVELOPMENT_ROADMAP.md) and [log](Docs/DEVELOPMENT_LOG.md).
