# Seven Days North
An early-autumn backpacking adventure in Michigan's Upper Peninsula. The original walk and the improved forest are separate scenes.

## Phase C.2 | East bank logging settlement

Open **Assets/Scenes/Day01_Valley_B1.unity** in Unity 6000.7.1f1. Press Play and click the Game view. **3** visits the mill. **M** opens the updated map. **E** operates sliding doors and examines selected objects. **F3** cycles local light studies. Use **2** for Upper Falls and **5** for River Launch. Both the truss and trestle are walkable. The playable kayak remains in Day01_Wilderness.

[Interactive survey and gallery](Docs/Previews/MillReview.html) · [Review report](Docs/PHASE_C2.md) · [Playtest](Docs/TESTING_CHECKLIST.md)

## Phase C | Upper Falls

Use the valley scene below. Press **2** to visit the overlook and **F3** to cycle six lighting studies. Select **Tahquamenon survey** for Environment and the autumn palette. Set palette values before generation. See the [benchmark](Docs/PHASE_C.md) and [walking checks](Docs/TESTING_CHECKLIST.md).

## Phase B1.6 | Previous Day 1 valley review

Open **Assets/Scenes/Day01_Valley_B1.unity** alone with Unity 6000.7.1f1. Press Play and click the Game view. Allow a few seconds to generate the terrain. You start at Upper Falls with labels off. Follow the spur to the photo ledge or turn around and climb into the forest. Press 1 for the original trailhead and 2 to return here. Use WASD, mouse, Shift and left Ctrl. M toggles the survey map. The top-row keys 1–8 jump to each region. F2 shows or hides the survey stakes and labels. Esc releases the pointer. Click to resume.

The 2 km square now has 24 walkable routes, three island crossings and full-map vegetation. Inspect all eight regions using the numbered keys. On Tahquamenon survey, Environment controls the foliage preset. Try Low on integrated graphics. See the [visual comparison](Docs/Previews/ValleyReview.html) and [inspection steps](Docs/TESTING_CHECKLIST.md). The survey is for geography and walking. Water and future activities are marked for review. The original Day01_Wilderness retains the playable campaign, camping, kayaking and saves. See the [world plan and registry](Docs/DAY_01_WORLD_DESIGN.md), [survey map](Docs/Previews/Day01Valley.svg) and [walking checklist](Docs/TESTING_CHECKLIST.md).

## Campaign Phase A | The Beginning

Open Day01_Wilderness in Unity 6000.7.1f1 and press Play. Watch the title, open Dad's journal with J and choose Turn to the journal. Follow the trail north to Birch Bend, inspect the tin and set up camp. Day 1 ends by choosing sleep after the camp objectives. Day 2 is a preview. The forest and three missions are temporary. Fishing is closed during this chapter.

See [playtest steps](Docs/TESTING_CHECKLIST.md), [campaign design](Docs/CAMPAIGN_DESIGN.md), [Day 1 plan](Docs/DAY_01_DESIGN.md), [architecture](Docs/CAMPAIGN_ARCHITECTURE.md) and [progress](Docs/DEVELOPMENT_ROADMAP.md). Earlier milestone notes below describe their original test scope.

## Milestone 8.2 | Assisted landing playtest

The small centre dot is shared across walking, equipment handling, carrying and kayaking. It hides in menus, sleep, seat transitions and the camera finder. Change Dot Size, Dot Opacity or Dot Color on Wilderness. Inspector → Paddling exposes Cruise, Reverse, Upstream, Pivot Boost, Draw and Assistance.

1. On foot, aim the dot directly at the hull and tap E. Try looking just beyond it before boarding. Check the dot while running, crouching and inspecting equipment, then in Tab, J and the photo finder.
2. On Loon Lake, keep paddling or drift beside the bank. Look at nearby sand, gravel or the waterline. Press E when Land kayak appears. Watch the step onto shore, then aim directly at the hull to board again. Repeat on both sides and look back over the stern. Aim at sky, deep water and rocks too. E should do nothing there.
3. On Loon Lake approach the northeast boulder slowly, then at an angle. Check that a glancing impact preserves movement. Reverse with S, pivot with A or D and try short Shift strokes. Look at the hands and both blades when passing close to a rock.
4. Try F9 river practice. Coast in the current, turn upstream and hold W, then face downstream and hold S. Test drawing away from a rock while the current pushes toward it. Backspace and F10 remain available if needed. Near the left gold marker aim at the bank while drifting, land and continue with K. Check a sloping shore and a narrow beach. Watch for camera jolts, clipping and prompts flickering as the boat rocks.

For diagnostics, select the generated TouringKayak in Play Mode. Landing Reach defaults to 3.8 m and Landing Search to 0.85 m. Enable Landing Debug for the Game view readout or Landing Gizmos for the selected kayak in Scene view. Cyan shows the aim ray, red shows rejected samples and green marks accepted footing. Both switches default off.

## Milestone 8 | Copper Falls training route

Open Day01_Wilderness, press Play and click the Game view. From a standing position use Escape → River practice or F9. No story progress is required. This test area is separate from Day 1. Return with F9 or Escape → Return to lake. Save a favourite walk manually before testing. River autosaves use a separate slot.

1. Look down to the orange hull and tap E. Turn slightly right toward midstream and paddle north. Use W and S for power and braking, A and D to steer, Shift for strong strokes, Space to coast and the mouse to look around. The first gold marker is on the west bank.
2. Enter the current. Aim between alternating boulders and keep clear of the snag on the right. Test strong corrective strokes and drifting. The rapid channel opens into a quieter reach upstream of the falls.
3. Approach the **left bank** near the second gold marker. Aim at the bank and press E when Land kayak appears. Aim at the hull and press **K**. Walk the fixed portage with W or back up with S. At 100% press K to put the kayak in the lower pool. Reboard with E. Carrying restricts gear use.
4. Turn around in the pool to see the falls. Try P, right mouse, keyboard zoom and left click. Continue north to the last marker and land on the shallow bank. The route ends here.
5. Test Backspace for push-off. Use F10 or Escape → Recover to bank to keep current gear and progress while resetting your position to the latest safe bank. Use Escape → Load river checkpoint to roll the walk back to a river autosave. Save walk and Load walk still share the ordinary manual slot. Try saving during a carry, quitting Play Mode and loading that walk.
6. Escape → Reduce motion removes boat-induced camera rotation and heave. For a development readout enable Wilderness → River → Debug in the Inspector. Set course geometry before entering practice.

## Milestone 7 | Loon Lake paddle

Open Day01_Wilderness and play. Follow the path north past Birch Bend, then head east to the west bank of Loon Lake. Look for the orange kayak just south of the lake midpoint (world X 10.82, Z −0.5). No scene changes or regeneration are needed. A fresh walk starts with the kayak moored. Load an earlier walk to continue it.

- Wade alongside the cockpit, look down at the hull and tap E. Gear is stowed automatically. Look around with the mouse.
- Hold W to paddle or S to slow and reverse. A and D steer, Shift strengthens strokes, and Space stops stroking while the boat coasts. Approach obstacles slowly. Backspace pushes off along a clear path if you get pinned.
- Drift near the lake centre (20, 6) to feel the gentle northbound current. Try paddling south against it. Approach the rock northeast of centre (24, 11), then back away.
- P switches to the camera. Aim, zoom and capture as on foot. Q or P stows the camera. J opens Dad’s journal, N opens Field Guide, Tab reviews the pack, and Escape accesses manual saves. Gear use and fishing are restricted on the water.
- Approach the shore, aim at the bank and press E when the landing prompt appears. Try a deep-water exit first. After landing, walk away, return and board again.
- Save while drifting, quit Play Mode, reload with Load walk, then repeat after landing. Check for one boat, the same gear and the same journal. Use a spare walk for testing.

## Milestone 6 | Dad’s journal

Open Day01_Wilderness and enter Play Mode. The existing trail stands in for Tahquamenon Falls. The world clock and story chapter advance independently.

1. Press J, read the letter and choose Turn to the journal. Use the tabs or left/right arrows. Up/down turns pages and Enter selects. J or Escape returns to the walk. When typing a field note, Escape exits.
2. Follow the winding path north past the oat bar to the register at Birch Bend. Look across the path for three birches and a green tin with a copper lid. Aim down at it and tap E. Examine the photo and read the folded letter in either order. Select the torn corner and take it. Check Memories and Clues. Reopen the tin and verify one fragment.
3. Pitch the tent in a clearing. Gather a branch bundle, set down a ring, feed it and light it. Cook a meal on the stove or fire. See the camping guide below. Shut off both heat sources. Lay the bag, enter and zip up the tent, then sleep. Day 2 is a preview. Revisit it from Journey.
4. Escape → Load story checkpoint restores the most recent automatic checkpoint, including the walk, gear, camp and album index. Save walk and Load walk use a separate manual slot. A new run can replace the automatic checkpoint. Keep an explicit save before testing. For a restart test, quit after taking the fragment or finishing Day 1, return to Play Mode and load the checkpoint.
5. Optional goals include photographing wildlife and the overlook. N goes straight to Field Guide. Choose Photographs for images and written observations. M still unfolds the map. The old physical notebook remains available in the pack.

For editor testing select the generated player’s Backpack during Play Mode. Use Campaign testing to select a day, reset narrative progress, complete objectives, unlock entries, inspect caches or round-trip a separate Library/StoryTest slot. These commands change the live walk and can trigger a checkpoint. Use a disposable walk. Days 2–7 expose chapter data in the same forest.

## Milestone 5 | Field walk

Open Day01_Wilderness, press Play and click the Game view. No regeneration is required. Save slots from versions 1 through 3 migrate in memory. Explicit saves now use version 4. Back up a favourite walk before replacing it.

### Observation and photography

1. Walk north beyond the stump and look down near the right side of the path around Z −28. Aim at the paired hoof marks and press E. Inspect again and confirm N shows just one entry. Look for a broader trail near the marsh and shoreline signs.
2. Watch quietly from a distance. Compare walking, sprinting and crouching. Look steadily toward an animal to record it. Give bears and moose room. Check the shoreline from several directions and listen at dusk.
3. P equips the lowered camera. Hold right mouse to aim. Tap or hold = / + and − to zoom, or use the wheel. The numeric keypad + and − also work. R resets to 1× while aiming. Left-click to save a JPEG. Release right mouse to lower the camera. R remains a quick shot while lowered. N opens Field Guide. Select Photographs. Browse with Previous and Next, type an observation and choose Record note. Escape closes the journal. J opens Dad’s journal.
4. Save the walk, reload and check the photo, note, time and location. Photos live in NorthPhotos under Unity’s persistent data directory, normally `%USERPROFILE%\AppData\LocalLow\DefaultCompany\SevenDaysNorth\NorthPhotos`. Keep the folder with the walk. The default limit is 36 files across walks. Restarting preserves existing images. Moving a file elsewhere makes it unavailable in the gallery.

### Wildlife and viewfinder checks

- Walk along the forest edge. Compare a feeding deer with a disturbed one. Check that stationary animals hold their body orientation, and watch turns and pauses near trunks, logs and nearby animals. Use F7 for test encounters and observe loons near the bank.
- Try 1× and 2× photos with a landmark along a grid line. Compare all four edges with the journal. The photo should omit hands, grid, prompts and reticle. Open Tab or N while zoomed and check the normal view returns. Check Q while aiming.
- Wilderness → Trek exposes Toggle Camera Aim, Keyboard Zoom Rate, Max Zoom, Zoom Step and Raise Seconds. Enable Toggle Camera Aim to raise and lower with separate right clicks. Keyboard Zoom Rate is magnification per second after the initial tap. Test a landscape first, then frame wildlife crossing each edge at 1× and maximum zoom. Open N to review and explicitly save the walk before quitting so the album index and discoveries are restored. Ecology → Profiles contains per-species radius, stopping distance, acceleration, turn rate, personal space, aquatic mode and shore buffer. Leave the default profiles in place for the editor checks.
- For wildlife diagnostics in Play Mode, turn on Wilderness → Trek → Ecology → Debug Wildlife, enable Scene view Gizmos and select the generated player with Backpack. Green shows sight, yellow hearing and red player space. Cyan shows the destination and intended direction. Labels include awareness, state, sight and recovery status. Turn the option off for normal play.
- Compare the same encounter from a crouch and a sprint. Look for an alert head turn, a curved departure or backing step if forward space is blocked, and eventual calming when you move away. Check that animals stop or redirect if the player occupies their path. Check controller contact on uneven ground in a development scene.
- In Ecology → Profiles, Player Space controls the response to intrusion. Personal Space pads the gap between animals. Turn Radius, Turn Rate and Heading Dead Zone shape turns. Range, Sight, Field Of View, Hearing Range, Hearing, Caution, Cautious At, Alert At, Avoid At and Decay tune perception. Keep the three thresholds in increasing order.

### Pass 3 field walk

Open Day01_Wilderness and click Play. No scene regeneration or asset import is needed beyond Unity’s normal script refresh.

1. Start with normal spawning. Look for deer feeding in clearings and pausing to scan. Watch the ears and front feet on slopes. Compare a walk, a startled run and a moose changing direction. Bears may forage near brush or fallen wood.
2. Visit the west bank. Look for moose browsing or wading along shallow edges. Watch a loon in deeper water for a short dive and return. Listen near dawn or dusk. The wildlife sounds use available project clips and optional species slots.
3. Photograph a clearly visible animal. Check its species and estimated distance in N. Compare a distant speck or an animal entirely behind a trunk. Save and load to check the caption. Only the largest qualifying subject is tagged. A normal landscape photo still saves without a species tag.
4. In the Editor or development build, use F7 for one species or F8 for a group near the player. Loons require lake water. These controls bypass normal encounter probabilities. Use Debug Wildlife to review the selected site, habitat, current speed and audio status.
5. Check pacing during a longer walk, while taking photos of a group, at camp and after reloading. Verify foot contact in rough terrain and that animals clear one another at shared sites.

Wilderness → Trek → Ecology contains Spawn Scale, Min Photo Fraction, Custom Evidence and the species profiles. To author an extra site before Play, attach WildlifePoint to an empty object, select the activity and set its radius, species, capacity and duration. WildlifeHabitat marks a local rectangle for a habitat override. River is available as a classification for future use. It does not generate water. Species Sounds fields and Evidence Prefab are optional. Leave Custom Evidence off to use the procedural signs.

### A lake supper

Historical fishing regression only. The rod remains packed in Day 1. Use oats or potato hash for the campaign meal.

1. In Tab → Gear equip Fishing rod. Try an inland cast first. Stand near the west bank facing open water, around X 7 and Z 6. Hold R briefly to draw back, then release. About half a second gives a medium cast. The reusable spinner is fitted.
2. Watch the line. Tap R when the float dips, then hold R in short bursts. Ease off when the rod bends sharply. Test a missed bite, too much tension and too much slack. Tap R while waiting to retrieve the line. Q stows the rod.
3. Once the fish is in both hands, K keeps it and R releases it. Wait for the confirmation before changing gear. N records landed fish, including releases. Check Supplies after each choice. Only kept fish enter the creel, up to six portions.
4. Under Supplies → Lake fish choose Prepare fish. Attach the frying pan to the stove or ring. Pour 250 ml drinking water and choose Add fish. Apply heat and watch for the colour change and steam. Take the meal and press R to eat. Try saving during cooking and before eating. Verify one portion was spent and the potato hash count stayed unchanged.
5. Check Low frame pacing during a long walk, around animals, while fishing and at a busy camp. Compare before and after a photo. Listen for repeated calls, check foot contact on slopes and inspect grips from different camera angles.

In the Editor or a development build F7 cycles test encounters in profile order. The loon appears on Loon Lake. F3 shows interaction diagnostics and F6 advances the clock. Under Wilderness → Trek, Ecology controls species and density, Fishery controls casting, bite timing and fish, and Photo Width and Photo Limit control the album.

## Milestone 4.1 | Loon Lake playtest

Open Day01_Wilderness alone, press Play and click the Game view. No regeneration is needed. Try a new walk first. Keep a spare copy of an older walk before explicitly saving.

- Tap E or left click for the displayed action. Hold E briefly or press X for the list. Click, press a number or use arrows and Enter. Q or Escape closes the list. Keep looking at the target through the action.
- Tab opens the pack. Choose gear to hold, inspect with right mouse and stow with Q. For deployable gear press R to preview, R again to rotate, then E to confirm on clear dry ground. Check blocked placements and cancel one. Direct placement from the pack also works.
- T shows the watch. One hour takes five minutes by default. F3 shows targeting and F6 advances the sky one hour in development.

### A night at the lake

1. Collect forked branch bundles on the trail north. Find open ground inland of Loon Lake’s western shore. Place the pack and pitch the tent with room for its entrance. Try Tab beyond six metres and follow the bearing back.
2. Place the fire ring, add a stick and light it. Check flames, smoke and crackle. Try adding held wood. Extinguish the fire. Under Cooking hold the portable stove and place it nearby. Check that the fuel travels with it.
3. Choose Make coffee on the kettle in Cooking. Follow the guide. Hold the kettle and aim at the stove to attach it. Pour water from the bottle and light the stove. Check steam and the boil cue after about eight seconds. For untreated water, equip an empty bottle with B and use E in shallow water. Keep untreated and treated batches separate.
4. Leave at least 250 ml boiled water in the kettle. Prepare coffee, pour it and pick up the mug. G recalls or stows it. Sit with Z on dry ground, look down at the boots and sip with R. Five 50 ml sips finish the cup. Stand with Z. Return spare water and lift off the empty kettle. Check it appears in hand before Q.
5. Attach the pot for maple oats or pan for potato hash. Pour 250 ml drinking water, add ingredients, wait and take the meal. Save and reload before eating. Stow it, recover Prepared meal under Supplies and eat with R. Check portions, weight and fuel. Repeat on the other heat source. Try cancelling a pour and confirm nothing was spent.
6. Shut down both heat sources. Y toggles accelerated seated rest. Watch sunset and stop fast rest around 23:00. Unzip the tent, lay the sleeping bag, enter, zip up and sleep. Expect 07:00 after eight hours with the same journal chapter. Save and load inside the tent.
7. Step outside, roll the bag, pack the tent and stove, clear the cold ring and wear the pack. Save and reload. Check each item appears once, including after retrieval and stowing.

Review sleeves, grips, sounds and camera comfort on slopes. Compare Low Game view Stats on the trail, around both heat sources and in the tent. Check needs after one world hour of walking and after sleeping. Tune time, survival and camp settings under Wilderness > Trek.

## Milestone 3.1 | First-person handling

Open Day01_Wilderness alone in Unity 6000.7.1f1. Wait for scripts to reload, press Play and click the Game view. No manual rig setup or scene rebuild is needed. Keep Low active and try these steps before loading an older save.

1. Walk a few steps toward the stump on the left. Get within about two metres of the wrapped bar and look down until a dot and pickup prompt appear. Press E or left-click. Keep looking at the bar until the hand closes. Try looking away mid-reach first, then retry. Tab should show five bars after a successful first pickup.
2. Press F once, then walk and sprint. The light raises with a switch click. F switches the beam again. Right mouse brings the grip closer. Press C to try the smaller compass. Turn, inspect, then press Q to stow.
3. Press M to unfold the map and walk slowly. Use right mouse or R to inspect. Equip the physical notebook from the pack, use R to turn a page, then Q to stow it.
4. Equip the compass, open Tab, select Oat bars and click Eat one. Watch the wrapper open. The count and nutrition change at the bite. Try Q or Tab before the bite on a fresh walk. Cancellation before the bite spends nothing. After the bite, cancellation cannot undo it. A completed meal returns to the previous held item.
5. Press B then R or use Drink in the pack. Check that 200 ml is used at the sip and that the cap returns. Use Escape > Save walk and Load walk to verify the pickup and remaining supplies. Lake water is still untreated. Stay in the shallows through the fill motion.
6. In Edit Mode, Wilderness > Trek contains Interaction Distance, Handling Motion and Camera Motion. Set Camera Motion to zero to remove the action dip. Head Bob remains independent. Check actual Game view FPS and watch for arm clipping or unreadable text.

## Milestone 3 | Day 01 field test

1. Open Unity 6000.7.1f1 and let the scripts import. Open Assets/Scenes/Day01_Wilderness.unity alone. Keep Wilderness > Quality on Low. Press Play and click the Game view. The equipment, pickup and register are created at runtime. No scene save or manual setup is necessary.
2. Press Tab. Select a row to see mass, quantity and description. Eat an oat bar. Check that nutrition increases and weight falls. Equip the bottle, close the pack and press R to drink. Check the remaining millilitres. At the trailhead, look down at the wrapped bar on the stump on the left, walk close and press E. It can be picked up once. Read the gold blaze on the right with E.
3. Press M and compare the reddish trail and blue water with the landscape. Hold right mouse to inspect. Press C and turn through a full circle. The red tip tracks north. Q frees your hands. Escape opens the trail break menu, including the optional position marker.
4. Walk north to Birch Bend. Look at the register beside the tread and press E. Press J and select Maps. Approach the lake and check the new journal entry. Try F against a nearby shaded tree, then F again to save battery.
5. Save with Escape > Save walk before emptying drinking water. In Tab select Water bottle > Empty bottle > Confirm empty. Close the pack and hold the bottle with B if needed. Wade in and press E. Check the untreated warning, then try R. Drinking must be blocked. Use the Milestone 4 kettle to treat the sample. Return to shore and load the earlier save.
6. Sprint until winded, walk or stand still and watch stamina recover in Tab. The pack freezes needs while open. The Escape menu lets you save, load, toggle the locator or confirm a restart. Restart does not overwrite the last save. Each new Play session starts fresh until you choose Load walk.
7. Compare Stats at 1280 by 720 on Low while walking, holding a map and using the flashlight. Note stutter on first use, any clipping, unreadable labels or blocked prompts. Check the Console. Stop Play before adjusting controls, north, labels, capacities and rates under Wilderness > Trek.

| Input | Action |
| --- | --- |
| WASD, mouse, left Shift, left Ctrl | Walk, look, sprint, crouch |
| T, G, R | Watch, mug, use or sip |
| X, E or left click, Q | Open action list, confirm, cancel or stow |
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
