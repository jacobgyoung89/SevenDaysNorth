# Seven Days North
An early-autumn backpacking adventure in Michigan's Upper Peninsula. The original walk and the improved forest are separate scenes.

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
