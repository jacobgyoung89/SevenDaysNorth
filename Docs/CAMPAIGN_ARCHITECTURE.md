# Campaign architecture | Phase A

## Existing systems and boundaries

| Owner | Reuse | Extension boundary |
| --- | --- | --- |
| Day01_Wilderness, Trailhead, Woodland, Northwoods | Runtime-generated forest, Loon Lake, rest spots and landmarks. Preserve Day01_Trailhead for comparison. | The future valley needs authored routes, area volumes, map-specific placement and streaming decisions. Keep generated objects under their owner. |
| Hiker, Focus, FieldAction, HeldGear | Input System, controller, dot, targeted interaction, action timing and visible hands. | Publish facts at successful interactions. Avoid per-frame mission code on the controller. |
| Backpack, TrekState, TrailKit | Inventory, shortcuts, green and cream pack and world clock. | Gate activities by chapter data. Never grant physical inventory from a UI repaint or speculative event. |
| Camp, Hearth, Kitchen, Rest | Ground checks, deployed gear, wood, heat, portions and voluntary sleep. | Reuse committed actions. Add ingredients and recipes only with their later systems. |
| WaterBody, Wading, Watercraft, TouringKayak, RiverTrip | Bed and depth, currents, hull, landing assistance, portage, falls and F9 practice. | Author gentle Day 1 channels separately. Training rapids are outside the route. Swimming is future work. |
| Album, Viewfinder, wildlife, Catch | Local photos, subject detection, notebook, observations and preserved fishing loop. | Extend identification and guides separately. Rod use depends on chapter permissions. |
| TrekSave, CampSave | Version 4 walk, manual slot, checkpoints, temporary writes, backup and validated restore. | Add stable ID state to the existing snapshot. Keep player image files local. |

## Definitions and runtime

Use Resources/Journey.json for the itinerary. The existing Campaign.cs partial of Backpack coordinates gameplay producers, the journal, the generated objects and checkpoints. Itinerary resolves days, validates references and chooses the next chapter. Chapter holds content, permissions and ordered missions. Mission groups objective IDs. Goal describes an event and dependencies. Journey is the serializable state and rule evaluator. No second world manager or independent save file is required.

- Give each day a number, word label, title, location, next day (zero for the end), playable switch, fishing permission and arrays of missions, goals, entries, landmarks and caches. Empty days are previews. The shared gameTitle, region and titleSeconds configure DayTitle.cs. The overlay uses unscaled time, built-in fonts and the existing ambient mix. It yields to menus, sleep and the camera. Restarting a walk replays it. Loading a walk does not.
- Give each mission a unique ID within the day, title, required or optional goal IDs and optionally an earlier mission in after. A mission needs at least one required goal. The journal shows the first available unfinished group. Keep each group short enough for a single spread. Day-wide optional goals can sit outside groups.
- Goal IDs and discovery IDs must stay unique across the itinerary. Provide event, target (empty matches any), description, positive count, optional and needs (all required). Goals with the same prerequisites run in parallel. For alternate routes use optional branch goals and a required join with their IDs in anyOf. Use requiresFlag for conditions. The editor validates duplicate IDs, missing references and prerequisite cycles when loading the route.
- Report an event only when gameplay succeeds. Existing examples include ReadLetter, DiscoverLandmark, DiscoverCache, Collect, Equip, PhotoLandmark, PhotoWildlife, EstablishCamp, BuildFire, CookMeal, Sleep and LandKayak. Future components can publish events such as IdentifySpecies or ClearPath through the same Report method. A waypoint can publish ReachLocation. Cache contents are Entry IDs. Entry prerequisites refer to entries, while landmark and cache gates refer to goals.
- Credit snapshots eligible matches before incrementing counters. Each matching occurrence counts once up to the goal limit. Unique objects must use a discovery ID or SetWorldFlag before publishing repeatable activity. SetWorldFlag emits WorldFlag on its first successful write and queues a checkpoint. A goal's setFlag writes a condition when that goal finishes. Inspect with HasWorldFlag. Flags are monotonic. Future reversible state such as a door angle needs its own saved component data.
- Mission status derives from goal tallies. A saved mission.dayNumber.missionId flag is set before emitting CompleteMission with the mission ID. CompleteChapter records the finished day and unlock before dispatch. Optional goals never gate the chapter unless explicitly referenced. Story completion needs the committed Sleep event in the test definition. WorldDay and the legacy walk day never select a chapter.
- Itinerary.Next permits a preview only after completion. ContinueJourney accepts a later playable chapter from the normal forest and rebuilds its owned story objects. Phase A has only one playable map. Do not enable future chapters until map transition, spawn, camp and boat ownership are designed and tested. The automated test exercises a future transition in an isolated data fixture.
- FatherJournal.cs renders the existing book. Memories, photos, clues and the wildlife notebook retain their existing ownership. Later species, collectible definitions, encounters, optional mysteries and recreation scores need separate content and state. Keep authored encounter scripts outside generic controls.

## Save compatibility and testing

Version 4 and journey schema 1 remain unchanged. Existing goal IDs, counts, fragments, cache and landmark lists are retained, including historical fishing progress. Missing flags begin empty. Restore reconstructs flags from completed definitions without replaying rewards. A held rod in an older Day 1 walk is stowed after current restore validation. The rod and supplies stay in inventory. Versions 1–3 upgrade in memory through TrekSave.

Successful changes queue north-checkpoint.json after the action settles, or north-river.json in practice. Manual Save walk uses north-day01.json. The test inspector writes under Library/StoryTest. Batch checkpoints stay under Library. See [manual and automated checks](TESTING_CHECKLIST.md). Do not put player albums or saves into Git.
