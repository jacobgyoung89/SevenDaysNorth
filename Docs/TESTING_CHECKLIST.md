# Phase B1.5 | Upper Falls visual review

1. [ ] Open Assets/Scenes/Day01_Valley_B1.unity alone in 6000.7.1f1. Press Play, wait for generation and click Game. Check the waterfall opening against [original B1](Previews/B1UpperFalls.png). Only the centre dot should remain. M toggles the map and F2 shows or hides all survey labels and stakes.
2. [ ] From 2 follow the narrow spur ahead and slightly right for 29 m to upper.photo. Watch the flow cross the lip and break into the pool. Look for floating rock, repeated stripes, flicker, missing spray, glare and dry gaps between water and banks. Check the cliff edge from a safe walking line.
3. [ ] Return with 2. Follow the wider path uphill west-southwest to upper.rim, about 78 m. Turn back and descend toward the falls. Check the birch canopy, scale, light and the moment the falls appear. Crouch by the verge to inspect roots, litter and undergrowth. Compare with Day01_Wilderness in a separate Play session.
4. [ ] From 2 follow the northwest trail to the fork and head east to dock.1. Check the sandy approach, shallows, reeds and upstream view. The survey has no boating. Visit 1 through 8, then return to 2. Inspect transitions into the rough survey beyond this area.
5. [ ] In Game view Stats, compare startup, stutter, frame rate and visible popping at the overlook, on the trail and at the shore. Note resolution and quality preset. During Play select Tahquamenon survey and compare Detail Distance at 1 and 0.7. Bloom is read at generation. Leave project quality unchanged. Record approval or specific revisions before extending the treatment.

# Phase B1 | Geography review

1. [ ] In Unity 6000.7.1f1 open Assets/Scenes/Day01_Valley_B1.unity alone. Press Play and click Game. The terrain appears in Play Mode. Time the startup. Check the centre dot and camera. WASD walks, Shift runs, left Ctrl crouches. Esc releases the pointer. Click to recapture.
2. [ ] Press M to view the north-up map and again to close it. The red ring and short white bearing show your position and facing. The map does not pause walking. Compare with the [developer chart](Previews/Day01Valley.svg). F2 toggles stakes, labels and key hints. Stakes hide inside 5 m. Top-row 1–8 jump to the named regions. Use 1 to start a timed walk.
3. [ ] From 1 follow the wide amber route east and northeast. Look for the upper rim. Continue down to 2, examine the broad drop and take the short pale photo spur. Return to amber. Follow the bank approach west and check the tree reserve and upper put-in branch.
4. [ ] At 3 walk the proposed yard. Compare the pale rail loop via the distant Miller shelter with the amber route through 4. The two meet at the fox clearing. Follow amber east to 5. Check how the launch sits relative to the shore. The survey has no boarding prompts or boat.
5. [ ] Turn northwest from 5 and stay on amber through the bends. Walk the pale bank spurs and return. From the eastern reach turn west beside the tributary toward 6. Visit the pool, then loop west around the head of the creek. Do not cross the water. Follow the north bank east, then turn north again.
6. [ ] At the proposed skipping beach and take-out, check how much warning a paddler would have before the drops. Compare the pale lower ledge trail at 7 with the inland amber bypass. Check the downstream recreation sites. Continue northwest along amber toward 8.
7. [ ] Inspect the three birches against the bend, the old overlook and the cache reserve. Walk both campsite routes to the marked exit. Check the four proposed pitches for slope, distance to water and privacy. Actual tent placement remains in the original scene.
8. [ ] Record times between regions at normal pace. Note unwanted steepness, long empty walks, missing turns, hard-to-see water, edge recovery, trail seams or low FPS with map X/Z and direction. Include Game view resolution, Unity Stats and any desired moves before B2.
9. [ ] Stop Play. Open Day01_Wilderness separately to repeat the approved campaign, save, coffee, camping, lake and F9 river checks. No B1 jumps or stakes should appear there. Keep Day01_Trailhead for comparison.

For automated B1 tests use -batchmode -force-d3d11 -executeMethod SevenDaysNorth.Editor.ValleyChecks.Run in a closed or isolated project. It enters Play and exits itself. Check for Valley QA passed. The test walks every path using short CharacterController.Move steps and checks every site against the ground. It also regenerates twice while preserving an authored sibling. Run WildernessChecks.Run separately for existing systems.

# Phase A | Playtest checklist

Use Unity 6000.7.1f1. Open Assets/Scenes/Day01_Wilderness.unity, leave quality unchanged, press Play and click Game. No scene rebuild or new input bindings are required. Start outside F9 practice. Use a spare walk for Save walk because it replaces the current manual slot. Story checkpoints update automatically. The editor test slot below is separate.

## Short route

1. [ ] Watch the six-second title over forest sound. Expect SEVEN DAYS NORTH, DAY ONE, The Beginning and Tahquamenon Falls, Upper Peninsula, Michigan. Check readability, fading and dot visibility. Esc → Restart from trailhead… → Restart walk replays the arrival.
2. [ ] Press J. Expect **A Long Way From Home** and the instruction to read Dad's letter. Press Enter or click Turn to the journal. Expect **Three Birches** with Reach the three birches active. Read Maps, close with J and walk north from the stump about 20 m along the trail toward the register. Collect forked wood bundles on the way.
3. [ ] At Birch Bend check J and Maps. The overlook should be marked and Open the fishing tin active. Optionally stand back with the birches visible, equip the camera with P, aim with right mouse, take a photo with left click and stow with Q. Check the optional overlook objective. Leave wildlife photography undone.
4. [ ] Look down between the white trunks across from the register. Centre the dot on Dad's tin and press E. Click the torn corner first. It should be locked. Select the photograph and click Examine photograph, then select the letter and click Read letter. Try the reverse order on another run. Take the corner. Close with Esc. J should now show **The First Night**. Check Memories and Clues. Reopen the tin and verify only one fragment.
5. [ ] Esc → Save walk, resume, move away, then Esc → Load walk. Check mission, fragment, discoveries and optional status. Repeat after stopping and restarting Play. Also try Load story checkpoint. Loading should not replay the title. In Tab check that the rod stays packed.
6. [ ] In a clear dry area near the west bank, use Tab to select deployable gear. Hold it, use R for preview, R to rotate and E to confirm, or use direct placement. Pitch the tent with a clear entrance. Place the fire ring, add wood and light it. Check J after each step.
7. [ ] Cook a meal. Use the ring or deploy the stove, place the pot, pour 250 ml drinking water, add maple oats and apply heat. Wait until ready. Take the meal and eat with R if desired. Extinguish the fire and close the stove valve. Check that the sleep objective is ready.
8. [ ] At the tent, unzip, lay the bag, enter, zip up and explicitly choose Sleep. After the action ends expect Day 1 complete and a Two Hearted River preview. Stay in this wilderness. Reopen J → Chapter complete and load the story checkpoint. No new map, second reward or forced departure should occur.

## Shortcuts and regression

- [ ] Select the generated Hiker with Backpack during Play. Campaign testing shows the current mission and saved ledger. Replay day title closes the journal. Check BirchBendFound, TinOpened, FirstFragmentFiled and FirstNightSlept as they occur. Use Save test slot and Load test slot for a disposable round trip. Reset campaign only resets narrative state, not camp or equipment.
- [ ] For a fast UI smoke test read the opening normally, then choose objective piece and Complete objective and prerequisites. This simulates credits only. It does not place real gear or collect cache entries. Choose night to simulate completion and close the journal so the completion screen can open. Use a fresh walk for the real test.
- [ ] Try a premature camp sleep before the mission. Only the world clock should advance. Check camera, pickup, cancellation, meals, hiking and the centre dot. Repeat boarding, moving landing, reboarding and F9 portage. Make sure progress survives the return.
- [ ] Record resolution, quality, frame pacing, legibility, unexpected prompts and the last successful step. Report any blockers before Phase B.

## Automation

Run SevenDaysNorth.Editor.WildernessChecks.Run with the exact editor in an isolated project using -batchmode -force-d3d11 -executeMethod. Never launch another editor on an open project. It enters Play Mode and exits itself. Check the log for North QA passed, compiler failures, shader errors and exceptions.

Coverage includes regeneration twice per quality, day initialization, event order, alternatives, conditions, single completion, future-day fixture, optional progress, checkpoint restore, previous version 4 flags, migrations from versions 1–3, equipment, camp, food, sleep and the Day 2 boundary. The preserved fishing loop is tested through a batch-only override after checking normal Day 1 exclusion. Human review is still required for the title, journal layout, sound, timing and route feel.

## Game view references

Compare the [arrival title](Previews/PhaseATitle.png), [opening letter](Previews/PhaseAOpening.png) and [mission spread](Previews/PhaseAObjectives.png) with the current Game view. These are automated captures from the isolated editor at 1101 × 534. The last spread uses simulated opening progress. Test the actual Enter key and page turn in person.
