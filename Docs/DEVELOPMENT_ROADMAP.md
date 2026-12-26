# Development roadmap

## Phase C.2 | East bank review

The creator approved the [Upper Falls study](PHASE_C.md). [C.2](PHASE_C2.md) relocates the logging settlement, adds the river loop and opens five interiors in the survey. Review the crossings, building access and performance before any wider art rollout. B2 water gameplay, the full Phase D history, Lost Lumberjack and campaign integration remain deferred.

## Campaign progress

Phase A was manually playtested and approved. The creator approved Phase B1.5. C.2 builds on the B1.6 world survey. See the [world plan](DAY_01_WORLD_DESIGN.md). The original milestone history follows for reference. Milestones 7 through 8.2 were pushed through 147208d. See the [campaign design](CAMPAIGN_DESIGN.md), [Day 1 scope](DAY_01_DESIGN.md), [architecture](CAMPAIGN_ARCHITECTURE.md) and [test plan](TESTING_CHECKLIST.md).

| Status | Scope | Next check |
| --- | --- | --- |
| Completed | Existing inventory, camp, cooking, wildlife observation, photography, kayak, assisted landing, training river, portage and saves | Keep regression coverage |
| Completed | A · Itinerary, missions, objectives, events, flags, title, journal integration, saves, editor controls and three-mission test | Validation and review in development log |
| Partially implemented | Day 1 experience · Birch Bend, tin and campsite stand-ins, wildlife guide, map, photographic memories and optional goals | Playtest short route |
| Completed | Phase A creator playtest | Approved for B1 |
| Partially implemented | B · Day 1 world expansion | B1 is an isolated walkable survey |
| Completed | B1 · Terrain, waterfall steps, river corridor, 8 regions, trails, map and stable placement IDs | Awaiting creator geography review |
| Approved | B1.5 · Upper Falls benchmark | Preserve the approved area |
| In review | B1.6a–c · Geography, shared scenery, full valley, validation and profiling | Check composition, frame timing and route choices |
| Blocked | B2 · Water physics, currents, waterfalls and playable docking | Requires explicit approval after geography and visual review |
| Planned | B3–B6 · Trail refinement, POIs, vegetation, atmosphere and integration | See world design |
| Planned | C · Folding saw, staged tree, alternate trail, object inspection, containers and environmental puzzles | Reuse action commits |
| Planned | D · Logging camp, historical objects and map, Lost Lumberjack | Review fictional history |
| Planned | E · Northwoods guide, plants, berries, mushrooms, foraging, observations, fox rescue and conditional return | Review wildlife behavior and fictional food labels |
| Planned | F · Geocaches, stone skipping and records, rope swing, swimming, photography and seating | Extend existing seats and camera |
| Planned | G · All nine missions, clues, cache, fly guide, evening campsite and final Day 1 completion | Playtest pacing |
| Planned | H · Sound, lighting, weather, animation, music, memories, performance and polish | Profile on target hardware |
| Blocked | Days 2–7, future map transitions and bear story | Outside authorized scope, pending later direction |

## Original milestone history
1. Trailhead prototype. Validate movement, interaction, atmosphere, regeneration and performance on the target laptop. Movement and rendering approved by the creator.
2. Wilderness art and immersion. Creator approved the improved scene. Milestone 2.1 added terrain-based wading and a depth boundary.
3. **Backpacking and navigation — complete and approved.** The backpack, supplies, player needs, handheld navigation, journal and local saves are part of the approved Wilderness build.

### Milestone 3.1 — complete and approved

First-person equipment handling, eating, drinking and contextual pickups are complete. The creator successfully playtested the corrected oat bar pickup in Day01_Wilderness and approved both milestones for backup.

### Milestone 4 — complete and approved

The creator confirmed the core camping loop works.

### Milestone 4.1 — complete and approved

Camping refinement and the full approved baseline are backed up through 12d89e3.

### Milestone 5 — complete and approved

The creator approved wildlife, fishing, cooking and photography after successfully playtesting the photography fix. Further development awaits creator direction.

### Milestone 6 — complete and approved

The creator approved the Day 1 narrative prototype after playtesting. Keep the remaining landscapes and final puzzle deferred.

### Milestone 7 — complete and approved

The creator approved the Loon Lake launch, alternating strokes, steering, coasting, currents, landing, recovery, photography and save restoration. Keep Day 1 requirements unchanged. Whitewater follows in Milestone 8. Kayak fishing, capsizing and swimming remain deferred.

### Milestone 8 — river practice, awaiting playtest

Test the training gorge, controlled rapids, falls hazard, assisted portage, checkpoint recovery and lower launch. Keep Day 1 unchanged. Day 4 and Day 5 narrative environments, capsizing and swimming remain deferred.

### Milestone 8.1 — handling and interaction refinement, awaiting playtest

Review glancing contact, automatic release from obstacles, low-speed pivoting, upstream authority, shaft grips, blade clearance and the shared interaction dot. Check aimed boarding and dry-bank landings in both practice areas. These refinements were included in the subsequent 8.2 push.

## Deferred ideas

- Explore scrapbook presentation and weather.
- Design the narrative bear encounter separately.
- Connect the seven chapters through Dad’s trail notes, memories and six pieces of the capsule map. Test pacing, accessibility and scalable rendering.

These are tentative development groups. Chapter content and sequence remain creative decisions.
