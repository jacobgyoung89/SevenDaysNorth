# Day 1 world design | Tahquamenon Falls

**C.2 · East bank review**

[Compare both maps and tour the settlement](Previews/MillReview.html) · [Review report](PHASE_C2.md)

The live registry has 74 sites and 30 paths. Region 3 moved to the east bank. The old main trail and Miller loop remain walkable. B1.6 figures and previews below describe the previous layout.
Open [Day01_Valley_B1](../Assets/Scenes/Day01_Valley_B1.unity) alone and press Play. This survey is a proposed layout for creator review. [Day 1 design](DAY_01_DESIGN.md) describes the intended missions. The approved short campaign remains playable in Day01_Wilderness. The unmodified Phase A checkpoint is 50569c2.

![North-up regional survey](Previews/MillSurvey.svg)

[Browse the full screenshot comparison](Previews/ValleyReview.html) · [Regional notes](#b16b--regional-scenery) · [Performance sample](#performance-sample)

## B1.6a | Crossing the river

The [updated survey](Previews/Day01Valley.svg) covers the same 2 km square. The 59 original site IDs and main trail vertices are unchanged. There are now 71 sites and 24 paths. The new paths add five loops to the existing network.

| Loop | Connection and purpose |
| --- | --- |
| Pine hollow | Leave the maintained arrival trail at −531, −830 and return at −320, −815 via a forest clearing. |
| Trapper cut | Connect the upper approach at −310, −528 to the forest at −302, −335. This optional bypass leaves the main story itinerary intact. |
| East bank | Take the −120 landing across Pine Island. Follow the far shore past the heron site and cross Fern Island at 500 back to the skipping beach. |
| Pine bluff | Climb from 427, 51 to the eastern high point and rejoin the east trail at 475, 202. |
| Tamarack cut | Leave the east bank at 420, 287 for a wet hollow and return at 420, 446. |

The additional Falls return connects Fern landing to the east rim, crosses Spray Island and rejoins Lower ledge. This creates a further circuit using the lower section of the main trail. East slip and Cedar beach are side trips. Miller spring leads off the old rail grade. The timber crossings have central gaps for island exploration. Decks and handrails have simple collision. Visual docks do not confer boarding or safe water access. Test the future kayak clearance under bridges before fitting B2 currents.

The developer map uses amber for the main trail, cream for secondary tracks, blue for access points, pale green for tent sites, coral for eastern discoveries and dark green for the islands. The scale remains 250 m per bar. See [the separate player map brief](PLAYER_MAP.md).

## B1.5 | Approved Upper Falls visual benchmark

Play starts at **2** with stakes hidden. Use **F2** for labels, **M** for the map and **1** for the original trailhead. See the [inspection route](TESTING_CHECKLIST.md). This remains a geography survey. This section records the approved local benchmark before the B1.6 expansion.

| View | Original B1 | B1.5 Play Mode |
| --- | --- | --- |
| Upper Falls spawn | [Original overlook](Previews/B1UpperFalls.png) | [Overlook](Previews/B15UpperFalls.png) |
| Along the spur | | [Photo ledge](Previews/B15Photo.png) |
| West of the overlook | | [Birch corridor](Previews/B15Birch.png) and [reveal](Previews/B15Approach.png) |
| Looking upstream | | [Put-in](Previews/B15Landing.png) |

The detailed reach runs 232 m from Z −788 to −556. The surrounding forest extends west to the rim approach and east across the pool for the skyline. The edge of the stand fades into survey ground. No change to the survey data, 2 km square, eight region keys or 59 reservations. The same 4 m terrain grid supplies the visible bed, ground queries and collider. Low undulations taper to zero at the water. Artist-directed openings frame the two overlooks, birch grove and approach to the put-in.

- **Forest.** UpperBasin uses ForestForms and the instanced NorthGrove material. White pine, red pine, spruce, cedar, hemlock, paper birch, maple, aspen and snags have two seeded forms and two detail levels. The new compact distant option and canopy shading are opt-in. Habitat placement distinguishes wet margins, conifer shade, sunny gaps, the trail verge and steeper banks. BasinForms supplies ground patches, fallen wood, cobbles and strata. Berry and mushroom patches are visual candidates for future field guide work. They have no pickup, species credit or persistent ID.
- **Ground and atmosphere.** ForestFloor samples a half-metre atlas of tread, shade, bank moisture and local blend, with generated noise at different scales. It keeps the old paths outside the study area. The existing sky, warm directional light and URP camera are retained. The benchmark uses soft painted canopy occlusion, cool distance haze, a small local grading and bloom adjustment and animated foliage. Occlusion approximates projected shadows. There are no new screen-space or volumetric effects.
- **Water.** UpperReach and Tannin join the river, scalloped parabolic fall and runout. Lateral flow bands, changing vertical speed, shallow transparency, broken sky and forest colours, foam and two capped RiverMist emitters suggest current and spray. Reflection colours are approximations, with no mirrored scene pass. The lower and hidden falls remain B1 placeholders. Kayak behaviour remains in Day01_Wilderness.
- **Limits.** Detail placement and shadows are seeded at generation. The large ledges have simple collision cores. Trunks, small rocks, fallen timber and foliage are visual, so clipping remains possible off trail. Close views can expose faceted crowns, reed intersections, repeated details, rock overlaps and abrupt changes in mesh detail. Expect a visible boundary with B1 water and terrain. If close-up plant detail is the limiting factor after review, species-specific cutout leaf and needle textures, bark scans and small authored branch meshes would help. No asset pack has been acquired or required.

B1.5 terrain changes bring the measured main path to 4,354.3 m and the combined walk to 6,006 m. Maximum sampled main slope is 24.1°. The seven short Game view samples on UHD 620 measured 20–24 FPS at 880 × 377. Check normal play resolution before approving wider use.

## Original B1 geography and pacing

The boundary is 2,000 × 2,000 m. Coordinates run from −1,000 to +1,000 m on both axes, with east +X and north +Z. Water runs north in this fictional valley. Trails occupy the west bank, with broad shoulders of untracked terrain and an eastern ridge for sightlines. One Unity unit is one metre. Treat the footprint as a planning envelope. The most important distances are along the routes.

| Key | Region and route | First pass | Later role |
| --- | --- | --- | --- |
| 1 | Trailhead in the southwest | Arrival clearing and approach grade | Access road, vehicle, gear retrieval, signboard and opening |
| 2 | Upper Falls | Broad 16 m drop near X 44, Z −698, rim and photo spur | Sound-led reveal, spray, platforms and viewpoint puzzle |
| 3 | Logging camp | East bank works between the truss and trestle | Five furnished buildings, two sheds, freight siding and log haul |
| 4 | Forgotten forest | Inland rail loop rejoins at the fox clearing | Overgrown shortcut, hidden shelter, rescue and historical clues |
| 5 | Valley | Main bend at Z −220, ten proposed bank access points including take-out | Kayak exploration with gentle current, islands and side channels |
| 6 | Hidden creek | West tributary at Z 240, 9 m step near X −70. Trail wraps behind the headwater | Small pool, moss, seating, photos, identification and inscription |
| 7 | Lower Falls | Two 4 m shelves near Z 650 and 690 with parallel high and low trails | Safe bypass, rocky islands, shallow channels, beach and swimming hole |
| 8 | Three Birches | West bank of the final north bend, birch cluster, old overlook and sunset loop | Father's cache, four campsite candidates, fox return and exit |

The dam-free main river centreline measures 2,878 m from map edge to edge. Its cross-sections span 50–104 m along X, narrowing in bends when measured across the flow. Upper pool elevation is 34 m, central reach 18 m and the final reach 10 m. The tributary is about 372 m from its head to the confluence. All water here is a visual survey with a bank guard. B2 must keep boats away from the drops.

| Trip | Plan distance | Estimated moving time |
| --- | ---: | ---: |
| Arrival to upper viewpoint | 689 m | 3 min 42 s |
| Upper viewpoint to logging camp | 499 m | 2 min 41 s |
| Camp to main launch via forest | 770 m | 4 min 08 s |
| Main launch to hidden creek on foot | 1,148 m | 6 min 10 s |
| Hidden creek to Three Birches on foot | 1,062 m | 5 min 43 s |
| Birches to exit | 173 m | 56 s |
| Entire amber trail | 4,341 m | 23 min 20 s |
| All unique trail centre lines | 5,987 m | 32 min 11 s before return trips |
| Upper put-in to pre-falls take-out | 1,860 m | 10 min 42 s by kayak |
| Main launch to pre-falls take-out | 1,332 m | 7 min 39 s by kayak |
| Below falls to birches landing | 156 m | 54 s by kayak |

Estimates use horizontal distances, normal Hiker speed of 3.1 m/s and the existing calm cruise benchmark of 2.90 m/s. Shift runs at 5.4 m/s. Stops, backtracking, pack weight, bends and flow change real travel time. The launch trips overlap. There is no continuous safe 2.88 km paddle. The additional kilometres of trail include alternate routes. Allow 55–65 minutes for the finished main story and 30–45 minutes optional once there are activities. B1 alone does not establish that duration.

## Marker registry

[ValleySurvey.json](../Assets/SevenDaysNorth/Resources/ValleySurvey.json) holds the surveyed river stations, ordered trail vertices and stable site IDs. Use ValleySurvey.Find(id) and ValleyBlockout.Ground(site.Flat) for the nominal position. A stake is displaced about 1.9 m east for visibility. Large amber posts mark the numbered jumps. Smaller teal posts identify reservations. Nearby labels and ground posts are developer aids toggled together with F2. No trigger credits an objective, reveals an entry, mutates inventory or changes a save. Link future components to validated campaign events only when those encounters exist.

Each row reserves the named interaction, landmark or staging area. The ten bank candidates are dock.1, launch, dock.2 through dock.5, recreation.stones, river.takeout, dock.8 and dock.9. Numbers 6 and 7 use the beach and take-out IDs. The five geo reserves are intentionally empty. Locations of buildings, activities, finds and camps are placeholders requiring ground and clearance checks in later phases.

| Stable ID | Purpose | X | Z | Jump |
| --- | --- | ---: | ---: | ---: |
| `arrival` | Trailhead | -645 | -910 | 1 |
| `arrival.gear` | Unloading bay | -630 | -912 | – |
| `arrival.board` | Route board | -601 | -900 | – |
| `upper` | Upper Falls | -54 | -659 | 2 |
| `upper.photo` | Photo ledge | -31 | -676 | – |
| `upper.rim` | Rim viewpoint | -128 | -684 | – |
| `tree` | Fallen tree | -234 | -592 | – |
| `camp` | Logging camp | 320 | -406 | 3 |
| `camp.bunk` | Bunkhouse | 340 | -359 | – |
| `camp.mess` | Mess hall | 350 | -336 | – |
| `camp.office` | Camp office | 340 | -412 | – |
| `camp.shed` | Equipment shed | 340 | -386 | – |
| `camp.mill` | Sawmill | 300 | -406 | – |
| `camp.rail` | Rail grade | 365 | -368 | – |
| `bridge.south` | Truss crossing | 106 | -512 | – |
| `bridge.north` | Rail trestle | 295 | -280 | – |
| `camp.wharf` | Log landing | 258 | -400 | – |
| `forest` | Forgotten forest | -403 | -322 | 4 |
| `shelter` | Miller shelter | -626 | -266 | – |
| `fox` | Snare clearing | -220 | -298 | – |
| `launch` | River launch | 179 | -220 | 5 |
| `creek` | Forgotten Falls | -43 | 208 | 6 |
| `creek.pool` | Plunge pool | -28 | 228 | – |
| `lower` | Lower Falls | 175 | 663 | 7 |
| `recreation.swing` | Swing tree | 129 | 748 | – |
| `recreation.swim` | Swimming hole | 117 | 758 | – |
| `recreation.stones` | Skipping beach | 261 | 500 | – |
| `birches` | Three Birches | 6 | 840 | 8 |
| `birches.lookout` | Old overlook | 25 | 815 | – |
| `birches.cache` | Father's cache | -18 | 854 | – |
| `tent.1` | Meadow camp | -62 | 877 | – |
| `tent.2` | Ridge camp | -166 | 834 | – |
| `tent.3` | Sunset camp | -206 | 890 | – |
| `tent.4` | Bend camp | -94 | 811 | – |
| `fox.return` | Evening fox | -79 | 904 | – |
| `exit` | Exit trail | -113 | 958 | – |
| `geo.1` | Cache reserve 1 | -440 | -863 | – |
| `geo.2` | Cache reserve 2 | -548 | -187 | – |
| `geo.3` | Cache reserve 3 | 120 | 65 | – |
| `geo.4` | Cache reserve 4 | -132 | 298 | – |
| `geo.5` | Cache reserve 5 | 96 | 710 | – |
| `history.rail` | Rail inscription | 365 | -352 | – |
| `history.creek` | Creek message | -109 | 216 | – |
| `plants.fern` | Fern survey | 34 | 200 | – |
| `plants.berry` | Berry patch | -300 | -335 | – |
| `plants.fungi` | Mushroom patch | -108 | 185 | – |
| `wildlife` | Wildlife blind | 316 | 154 | – |
| `lower.view` | Cascade viewpoint | 160 | 698 | – |
| `river.takeout` | Falls take-out | 207 | 608 | – |
| `dock.2` | Landing 2 | 30 | -120 | – |
| `dock.3` | Landing 3 | 188 | 40 | – |
| `dock.4` | Landing 4 | 351 | 152 | – |
| `dock.5` | Landing 5 | 94 | 360 | – |
| `dock.8` | Landing 8 | 148 | 744 | – |
| `dock.9` | Landing 9 | 38 | 840 | – |
| `camp.wagon` | Wagon yard | 365 | -386 | – |
| `creek.photo` | Creek photo | -44 | 220 | – |
| `camp.artifacts` | Artifacts | 336 | -410 | – |
| `arrival.camera` | Opening camera | -669 | -933 | – |
| `camp.tools` | Machinery | 305 | -404 | – |
| `creek.seat` | Rock seat | -35 | 219 | – |
| `dock.1` | Upper put-in | 4 | -608 | – |
| `east.bluff` | Pine bluff | 630 | 52 | – |
| `east.heron` | Heron blind | 493 | 126 | – |
| `east.marsh` | Tamarack hollow | 570 | 418 | – |
| `east.cedar` | Cedar beach | 166 | 360 | – |
| `east.rim` | East cascade rim | 296 | 680 | – |
| `isle.pine` | Pine island | 70 | -120 | – |
| `isle.fern` | Fern island | 315 | 500 | – |
| `isle.spray` | Spray island | 238 | 680 | – |
| `dock.east` | East slip | 430 | 152 | – |
| `dock.fern` | Fern landing | 371 | 500 | – |
| `spring` | Miller spring | -354 | -166 | – |
| `hollow` | Pine hollow | -433 | -715 | – |

## B1.6b | Regional scenery

| Key | Game view | Treatment |
| --- | --- | --- |
| 1 | [Trailhead](Previews/B16Arrival.png) | Gravel road, vehicle bay, information boards, directional sign and unloading benches. The opening camera and retrieval points remain free of mission triggers. |
| 2 | [Upper Falls](Previews/B16Upper.png) | Approved overlook, spur, amber curtain, foliage and mist. The local visual treatment extends into the wider forest. |
| 3 | [Logging camp](Previews/B16Logging.png) | The rail grade leads past broken sleepers and stumps to five foundations, remnants of two roofs, scattered planks and young growth. |
| 4 | [Forgotten forest](Previews/B16Forest.png) | Taller hemlock and pine, cooler haze, fern and fungus patches, downed timber, a spring and a hollow beside the old rail route. |
| 5 | [River launch](Previews/B16Launch.png) | A calmer surface follows the bends. Reeds, shallows, submerged stones and timber landing studies line the banks. |
| 6 | [Forgotten Falls](Previews/B16Creek.png) | A narrow east-flowing fall drops into the creek pool. Mossy shelves, fern clusters and a seat frame the ravine. The optional spatial audio slot has no clip. |
| 7 | [Lower Falls](Previews/B16Lower.png) | Two separate ledges flank Spray Island with rocky channel breaks and intermittent whitewater. Recreation sites remain untriggered. |
| 8 | [Three Birches](Previews/B16Birches.png) | Three paper birches frame a warm bend. Four meadow clearings, downed logs and the overlook surround the final approach. Warm haze suggests evening without moving the clock. |

Other views include the [developer map](Previews/B16Map.png), [Pine Island bridge](Previews/B16Bridge.png), [east bank](Previews/B16East.png) and [connecting trail](Previews/B16Approach.png).

## B1.6c | Implementation and constraints

The original Hiker and surveyed height queries still operate on 100 collidable terrain tiles with a 4 m lattice. Footing adds timber decks for traversal tests. Dry-land recovery distinguishes the islands and decks from deep channels. The generated root owns all additions. Hand-authored siblings are retained. The original Wilderness scene, campaign scripts, save slots and project quality settings are unchanged.

- ValleyGeography shapes the uplands, island beds, landing aprons, yard and trailhead. The original main path keeps its control points. ValleySurvey.json adds branches and site records. ValleyMap retains the live scale and position.
- ValleyGrowth reuses the B1.5 meshes, materials and detail levels from UpperBasin, ForestForms and BasinForms. The canopy is seeded once. The renderer visits nearby 32 m cells and submits visible GPU instances. The undergrowth streams within a moving window and returns list storage for reuse. Ground paint and canopy shade share a 4,000 square RGBA atlas with mipmaps. This costs about 81 MiB on the GPU before driver overhead. The height grid is unchanged.
- Low, Medium and High adjust the undergrowth count, visibility and canopy range. Upper Falls keeps the original core canopy range. Detail Distance adjusts close mesh swaps. Shade Distance controls the dapple pattern fade, not the global Unity shadow settings. Canopy Density, clearings (world X, Z and radius) and habitat falloff are read on build. Keep a handcrafted prop under a separate scene object and reserve its tree clearance on Tahquamenon survey.
- ValleyLandmarks builds the signed arrival, weathered structures, crossings and riverbank compositions. ValleyWater extends the Tannin shader and reuses UpperReach mist. Water flow, foam and reflections are visual approximations. The shallow spring follows the terrain. Trunks, timber ruins, docks and small rocks are decorative. Off-route clipping, submerged stones, visible detail changes, occasional hard seams and synchronous generation or teleport hitches remain possible.
- No mission events, interiors, real seating, pitched tents, foraging, water controls, kayaking, swimming, wildlife scripts or final player map were added. The approved short game remains in Day01_Wilderness. Check the [manual route](TESTING_CHECKLIST.md) before approving B2.

### Performance sample

Isolated Game view in Unity 6000.7.1f1, Direct3D 11, Intel UHD 620, 880 × 377, Medium. Each row is a stationary 48-frame editor sample after a short settling interval. The final run took 7.41 s to generate 184,547 persistent placements before adding streamed details. Unity reported 699–700 MiB allocated across the editor sample. This excludes untracked allocations and is not a standalone resident-memory figure.

| Key | FPS | Visible instances | Triangles | Draw calls |
| --- | ---: | ---: | ---: | ---: |
| 1 | 47.3 | 1,872 | 373,646 | 59 |
| 2 | 49.6 | 2,356 | 618,417 | 82 |
| 3 | 63.8 | 1,875 | 377,063 | 62 |
| 4 | 61.5 | 1,975 | 408,299 | 63 |
| 5 | 68.0 | 1,224 | 291,575 | 67 |
| 6 | 61.1 | 1,877 | 464,768 | 70 |
| 7 | 55.0 | 1,281 | 347,408 | 76 |
| 8 | 54.8 | 1,303 | 341,940 | 66 |

At the region 4 viewpoint Low submitted 1,095 instances and 54 draws, Medium 1,975 and 63, and High 3,112 and 74. The map raised the frame to 222 draws. Returning to Upper Falls yielded the same instance count. Earlier editor passes varied widely, including an 8 FPS sample at Upper Falls and 20–24 FPS across the first pass. Treat the last run as a snapshot. Test full-resolution walking and teleport frame times on the target machine before setting a performance target. No standalone or hands-on result is implied.

## Phase B milestones

| Phase | Deliverable | Status |
| --- | --- | --- |
| B1 | Terrain, river and waterfall positions, route paint, reservations, map and walking review | Ready for creator playtest |
| B1.6 | Full survey visuals, crossings and trail expansion | Creator review pending |
| B2 | Shared bed queries, gentle current, channels and islands, ten safe access tests, fall barriers, lower and hidden falls, original docking and upstream handling | Awaiting approval |
| B3 | Trail surfaces, grade refinement, loops, overgrown routes, rail, scenic and hiking traversal | Planned |
| B4 | Trailhead, logging blockouts, shelter, recreation, cache and campsite preparation | Planned |
| B5 | Autumn forest, debris, rocky banks, sound, lighting, mist, culling and profiling | Planned |
| B6 | Campaign integration, walking, kayaking, camping, saves, collision, performance and end-to-end validation | Planned |

Keep the full later missions, fox encounter, logging story, fishing, collecting and recreation mechanics in their own approved phases. See the [testing checklist](TESTING_CHECKLIST.md) and [development log](DEVELOPMENT_LOG.md).

## B1 measurement notes

The original B1 Unity 6000.7.1f1 batch run on the UHD 620 measured 4,352.9 m on the main surface and 6,004 m across all 15 routes including branches. The steepest sampled main segment was 16°. The pool spur reached 23.3°. The largest time cost measured here was synchronous generation, 3.485 s initially and 3.242 s then 2.929 s on rebuilds. The full static scene contains 1,264,078 generated triangles before culling, including the 500,000-triangle bed. These timings exclude editor startup. A frame-rate and memory profile during a normal walk is still required.

The longer-than-target trail network retains both the forest loop and the high bypass. Compare it with kayaking from the proposed launch before pruning optional paths. Consider moving the launch closer to the upper put-in if the intended on-water interval needs to exceed eight minutes without stops. Keep a clearly marked take-out before the lower shelves. Review the currently unused east-bank area before allocating detailed scenery there.

## Original B1 Game view references

[Arrival](Previews/B1Arrival.png) · [Upper Falls](Previews/B1UpperFalls.png) · [Logging camp](Previews/B1LoggingCamp.png) · [Forest](Previews/B1Forest.png) · [Launch](Previews/B1Launch.png) · [Creek](Previews/B1Creek.png) · [Lower Falls](Previews/B1LowerFalls.png) · [Birches](Previews/B1Birches.png) · [In-game map](Previews/B1Map.png)

These automated captures show the survey at the eight numbered spawn points. They document scale and lines of sight. Sparse tree masses, geometric falls and high-contrast path paint are temporary. The trail and forest regions still need distinct surfaces and more varied silhouettes. The western half contains most of the walking experience.
