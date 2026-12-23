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
