# Development log
## 2026-12-22 | Milestone 1
Verified Unity 6000.7.1f1 and existing Day01_Trailhead with camera, directional light and global volume. Added the hiker, focus ray, readable marker, deterministic scenery, shared shader, scene automation and documentation. Preserved the original three scene roots and project quality settings.

Standalone Roslyn compilation passed. Unity batch compilation and ValidateAndSave completed with exit 0. Both generations checked one Trailhead, 19 mesh filters, two mesh colliders, one sign and the shader error flag. Confirmed saved scene fog, new owner and original root IDs. Local report in Logs/North-validation.log. Normalized shader line endings after import warning. No shader logic changed.

Pending creator review in Play Mode. Check camera capture, movement, marker readability, rendering, collision, FPS and memory on UHD 620. Water is solid and lighting uses simplified vertex shading. Hold subsequent work until approval.

## Milestone 1 repair | DX11 magenta environment
Unity 6000.7.1f1 with URP 17.7.0. Lighting.hlsl reached DistanceFog.hlsl and ShaderVariablesFunctions.hlsl before Core.hlsl had declared VertexPositionInputs. The earlier no-graphics batch check missed the actual DX11 failure.

Updated NorthFacets.shader in place. Core precedes RealtimeLights and DistanceFog. Fog.hlsl supplies the package keywords and BlendDistanceFog replaces the deprecated fog pair. The named UniversalForwardOnly pass retains flat normals, vertex colors and the existing sunlight calculation. No scene or material regeneration required.

Verified in the open Day01_Trailhead DX11 Scene view on the Intel UHD 620 system. Unity shader compiler logs recorded FXC ok=1 for two vertex and two fragment compilations of FacetsForward. Terrain, trail, rocks, grass, trees, lake and fog were visible in color. Assets contains one custom shader and the generator shares one material. No Play Mode or standalone build test in this repair.

The North trail Mesh Collider inspector warns about future build-time triangle baking. Terrain and lake use transient procedural meshes assigned to nonconvex MeshColliders at generation time. No imported collision asset exists to pre-bake. Left physics unchanged. Verify collider cooking in a Windows player build before release.

## Milestone 2 | Wilderness art and immersion

Creator approved the Milestone 1 walk. Verified the clean baseline 4fcdb674f46251ac270a572ab70586dc049b7daa before edits. Added Day01_Wilderness as a separate scene. Kept Day01_Trailhead, NorthFacets, Hiker, Focus, packages and project quality settings unchanged. No later gameplay systems added.

Added six procedural species, snags, windfall, clustered understory, blended soil and shoreline, simulated canopy shade, a cloud sky, water animation, original synthesized sounds and three detail presets. Low is the scene default. Reviewed DX11 captures and revised conifer fans, broadleaf crowns and water highlights. Added frustum rejection before instanced tree submission.

Validation used an isolated copy in Library/NorthQA, Unity 6000.7.1f1, URP 17.7.0 and Direct3D 11 on the Intel UHD Graphics 620. Standalone C# and Unity compilation succeeded. DX11 shader compiler logs showed successful vertex and fragment compilation for the added passes. The final Play Mode check found four supported shaders with no shader errors. No magenta fallback appeared in the [trail](Previews/NorthSpawn.png) or [lake](Previews/NorthLake.png) captures.

WildernessChecks rebuilt Low, Medium and High twice each, with matching mesh counts per preset, two surface colliders and one sign. Corrected the harness to handle disabled domain reload and look up temporary children through their owner. Deferred entry to Play Mode until editor initialization, avoiding an earlier Unity Search startup exception. Final run passed with active instancing, five audio sources, Focus, a clear 3.5 m marker ray and capsule grounding after an explicit downward Move. This contact test does not exercise manual input.

Still needed are a hands-on walk, audio mix review, checking visible detail transitions, edge cases at banks and logs, and sustained FPS/memory measurements. The lake surface remains solid. Shade is static. Distant shapes are deliberately simplified. No performance guarantee or standalone player build test.

## Milestone 2.1 | Water interaction and collision

The creator approved the wilderness presentation and reported walking across the lake. Both generators attached a solid MeshCollider to the rendered water plane. The controller correctly grounded there before reaching the terrain. Removed those plane colliders and extended the existing underwater slopes into deeper basins. Day01_Wilderness reaches about 3.8 m at the center. Preserved the shoreline function, shader, quality presets and ambient channels.

Added WaterBody depth queries, configurable Wading movement, a dry-ground fallback and synthesized entry, exit and wading sounds in the wilderness. Updated both scene validators. No swimming, kayaking or later gameplay changes.

Compiled against the installed assemblies and ran WildernessChecks in an isolated Unity 6000.7.1f1 copy on Intel UHD 620 with DX11. All presets rebuilt twice with one terrain collider, a non-solid water patch and one trail marker. Low Play Mode passed shader and capture checks, spawn contact and marker checks. The real capsule approached from west, east, north and south with sprint requested at 30 Hz and intermittent 240 ms steps. Respective measured stop depths were 0.696, 0.691, 0.700 and 0.700 m. Each approach slowed, lost sprint and returned to dry land without recovery. A separate forced placement 4 m below the surface triggered one successful dry-ground recovery.

Still requires manual review of splash timing, volume, crouch clearance and how the boundary feels when approached diagonally. The automated walk covers Day01_Wilderness only. See README for steps. Await creator approval before Milestone 3.

## Milestone 3 | Backpacking and navigation

Verified clean local and GitHub main at 3b847011d8db278996decacda41ea3468db31f8b and the earlier water QA results. Created local baseline a96b74c. The creator reported about 36.5 FPS for the earlier walk. Keep the finished milestone local until playtest approval.

Added a 14-slot equipment catalogue, field pack, five held items, physical survey and rotating compass, provisional notebook, two interaction stops, supplies, gentle needs, load effects, torch and local save slot. Added configurable keys and tuning to Trailhead. The improved scene creates the systems at runtime. Existing scene files, quality profiles and package references stayed unchanged. The Grove shader now lights the trail with the torch. High has an optional additional-light shadow path. Added an equipment pass with near-depth handling. No new external assets or services.

Standalone C# compilation passed. Unity's separate assemblies caught access errors in an early test harness. Switched those checks to public navigation and starting-state APIs. DX11 captures exposed the first square compass face. Replaced it with a round card and fixed index, checked the red locator against the spawn and verified the marker is absent by default. See [map](Previews/NorthMap.png), [compass](Previews/NorthCompass.png) and [journal](Previews/NorthJournal.png).

Final isolated Unity 6000.7.1f1 Play Mode run on Intel UHD 620 with DX11 passed. Equipment and Grove shader compiler logs showed successful vertex and fragment builds. No C# errors, shader errors or gameplay exceptions in the final log. Checks covered two generations per quality preset, capsule contact, sign and pickup reach, pack input gating, binding conflicts, supplies and stack bounds, stamina and recovery, battery depletion, journal page, held models, compass math, survey coordinates, local save replacement and invalid-load rejection. The four wading approaches stopped at 0.696, 0.691, 0.700 and 0.700 m and returned dry. Each refill yielded untreated water and drinking was blocked. Forced underwater recovery passed.

A 12-sample 1280 by 720 render plus synchronous readback comparison after two warmups averaged 28.77 ms stowed and 29.08 ms with the map raised. This single stationary batch test cannot establish a stable FPS or a comparison to the earlier Game view. Test actual mouse and keyboard use, pack clicks and layout, subjective audio, first-use hitches, walking FPS, save continuity across editor sessions and High shadow quality manually. No standalone build tested. No Milestone 4 work.

## Milestone 3.1 | Physical immersion and first-person animation

Local checkpoint 632f622 preceded implementation. Reviewed flashlight poses in DX11 captures before extending the rig. Added olive sleeves, shaped grips, moving equipment sockets, equip and stow transitions, inspection and motion controls. Reduced compass size and adjusted map and journal margins after checking thumb placement. Added folding, page turns, wrapper opening, biting, uncapping, sipping and recapping. Pack actions leave the existing green and cream menu for animated use.

The stump collider was present. A narrow aim ray and competing discovery text made the bar easy to miss. Added a proximity sweep, sight checks, a dot, a dedicated prompt and a timed reach. Looking away or blocking the path prevented transfer. A clear retry added one bar and loading kept it off the stump. Save checks on either side of the bite and supply event checks passed.

Ran WildernessChecks in an isolated Unity 6000.7.1f1 project on Intel UHD 620 with Direct3D 11. Generation at Low, Medium and High, grounding, four lake approaches, water, pickup, action save boundaries, supply and backpack checks passed. No C# or shader compilation errors appeared. Twelve stationary 1280 x 720 samples with synchronous GPU readback averaged 34.24 ms stowed and 32.41 ms holding the map. These figures include capture overhead. Sustained gameplay at 30 FPS remains unverified.

Review the [grip](Previews/NorthGrip.png), [compass](Previews/NorthHeldCompass.png), [map](Previews/NorthHeldMap.png), [journal](Previews/NorthReadJournal.png), [wrapper](Previews/NorthUnwrap.png), [bottle](Previews/NorthUncap.png) and [reach](Previews/NorthGrasp.png). Fixed grips can show pose changes or clipping. Live keyboard and mouse timing, sound sync, comfort, relaunch persistence and standalone performance still need playtesting. See README for the route. Wait for playtest approval before pushing.

## Milestone 3.1 correction | Stump pickup

Reproduced the missing prompt in non-batch Play Mode using a byte-identical copy of Day01_Wilderness. At 1.18 m horizontal distance the downward center ray hit Hiker at 0.044 m, Oat bar at 1.585 m and Stump at 1.794 m. Focus required the first hit to be the bar. The previous check moved only the camera and called ReachFor directly, leaving the controller behind. At a 1.99 m approach the slanted eye ray also exceeded the 2.05 m limit.

The single enabled Main Camera was the Hiker camera. Its equipment hierarchy had no colliders. The bar had an active non-trigger BoxCollider (0.32 x 0.16 x 0.23 m) and FieldStop on Default (0), included by DefaultRaycastLayers (-5). Ignoring triggers was correct. The stump was behind the bar. The UI ran but never received a target.

Updated Focus to skip the player hierarchy and select the nearest remaining sight hit from a reusable buffer. Retained scenery occlusion and revalidation at the grab. Pickups use horizontal approach distance with a 1.7 m vertical bound and 0.16 m aim assistance. Added a two-line prompt and F3 diagnostics in Editor and development builds. WildernessChecks now moves the whole Hiker and tests the range boundary as well as the wall and lost-sight cases.

Verified the [prompt and dot](Previews/OatPrompt.png), [F3 display](Previews/OatDebug.png) and [empty stump](Previews/OatCollected.png) in captured Game views. The old logic missed all four approaches and the corrected logic targeted the bar at 0.65, 1.18, 1.80 and 1.99 m. Queued Unity Input System E and left mouse events from restored starting states each changed four bars to five and 7.945 kg to 8.020 kg. Restoring a post-pickup save kept the bar absent. These tests used controlled player placement and simulated input. A hand-controlled walk remains a useful comfort check.

## Milestones 3 and 3.1 — complete and approved

The creator successfully playtested the corrected oat bar interaction in Day01_Wilderness and approved Milestone 3 (backpacking and navigation) and Milestone 3.1 (physical immersion and first-person animation). This closes the pickup issue and authorizes backing up both milestones to the private GitHub repository. Milestone 4 remains on hold.

## Milestone 4 | Camping, coffee and cooking

The approved local and GitHub main branches matched at 95ae4b5 before work began. Created local checkpoint 4438b0d. No package, project quality or scene recipe changes were required. New code, models and synthetic audio use the existing Unity toolchain. Publication waits for a creator playtest.

- A. Reused elapsed minutes for the day cycle, sky, fog, sun, night audio and watch. The Day 2 midnight check passed independently of narrative Day 01.
- B. Added shared placement, prompts and action events for campsite objects. Checked wet ground, overlapping placements, cancellation, carried mass, door and interior transitions near Loon Lake.
- C. Added indexed windfall bundles, ring, fuel, flame, smoke, embers, proximity audio and warmth in the vertex shaders. Tested wood collection, ignition, elapsed fuel and automatic shutoff.
- D. Integrated the gas burner and shared cooking vessels. Tested an untreated 500 ml pour, blocked early return, a partial-boil save, restored heat and return of the full treated quantity. The boil rule is an in-game abstraction.
- E. Added pour-over coffee, five-sip enamel mug, temporary fatigue relief and two recipes. Captures exposed a duplicate kettle and a sleeve ending on screen. Hid the resting kettle during the pour and extended sleeves for long reaches.
- F. Added ground and contextual seats, visible boots, seated gear use, accelerated rest and sleep. Tested seated coffee, a heat-source sleep guard and an indoor 23:00 to 07:00 transition with the sleeping bag and closed entrance retained.
- G. Added save format 2, in-memory v1 migration, state checks, restoration and packing. The first teardown test exposed a stale open-door flag on a packed tent. Packing now clears it and carries forward remaining fuel. A dedicated visual child lets the fly fold without shrinking the interaction collider mid-action.

In a separate non-batch copy of Day01_Wilderness, used controlled positioning and Unity Input System events to confirm placement, cycle from Open pack to Wear pack, retrieve it, sit, check the watch, accelerate rest, stand and move along the lake. The first timed Z press arrived while the retrieval action was busy. Waiting for completion passed. The placement preview was opened through the gameplay API. This was not a complete hand-operated walk.

Measured short Low Editor samples in the 1101 × 534 Game view on Intel UHD 620 and Direct3D 11. Fast rest with the watch measured 24.7 FPS in one run. After reusing the watch display and limiting sky updates, the follow-up measured 31.4 during fast rest, 39.9 checking the watch, 43.0 seated and 44.6 walking. These figures cover short windows at one shore. Verify sustained performance at 1280 × 720 with both burners active. No standalone build was tested.

See [pack](Previews/CampPack.png), [watch](Previews/CampWatch.png), [tent](Previews/NorthShelter.png), [fire](Previews/NorthHearth.png), [pour](Previews/NorthPour.png), [coffee](Previews/NorthCoffee.png), [night](Previews/NorthInside.png) and [morning](Previews/NorthMorning.png). Check fixed hand poses, aiming at small cookware, entry and exit comfort, occasional intersections with decorative foliage and sound balance. Controller movement remains anchored outside during the tent camera transition. Follow the README route for playtesting.

Final Unity 6000.7.1f1 batch run passed. Generated each quality twice and checked shader support, grounding, all four lake approaches, navigation, oat pickup, supply events, cancellation before spending coffee grounds, stove oats, campfire skillet, the night transition and the restored packed walk. Matched the tested C#, shader and kit files to the working project. No project C# or shader errors or runtime exceptions were found. The separate temporary editor input probe produced static-field warnings outside the tracked project. The stationary Low 720p render plus readback diagnostics were 26.42 ms stowed and 26.27 ms with map. These are capture costs, not sustained frame rates.

## Milestone 4.1 | Camping refinement

The creator playtested Milestone 4. Local checkpoint 30555e5 preserves the starting point. Publication awaits approval.

- A and B. Reviewed Unity captures of terrain-aware [boots](Previews/RefinedBoots.png), the [tent](Previews/RefinedTent.png), [sleeping bag](Previews/RefinedBag.png), [fire](Previews/RefinedHearth.png) and [kettle](Previews/RefinedKettle.png). Reused procedural geometry, added curved shelter panels, baffles, hardware, layered flames and revised hand poses.
- C and D. [Cooking inventory](Previews/RefinedPack.png) separates equipment while preserving kit mass and counts. Fuel follows the stove and the spoon appears automatically. Tested holding, placement, attachment, retrieval and packing. Placement checks line of sight again at commit.
- E and F. [Action list](Previews/RefinedActions.png) replaces cycling. Tested primary actions, [coffee guidance](Previews/RefinedGuide.png), cancelled grounds, water treatment, oats and skillet hash. A prepared meal can travel before eating.
- G. Hiking costs per world hour now default to 5 hydration, 3.5 nutrition and 4 energy. Rest and sleep have separate configurable rates. Checked overnight time, saved meals, legacy imports and deployed and packed camp recovery.

Unity 6000.7.1f1 on Intel UHD 620 DX11 passed the full isolated Day01_Wilderness run, including quality generation, shader checks, wading, pickups and supplies. Verified matching C#, shaders and JSON. No C# or shader errors or runtime exceptions found. A temporary Game view probe simulated E, X, Q, held E, number selection and Tab. It selected the kettle and started the guide programmatically. Low averaged 43.3 FPS over 200 walking frames at 1101 × 534.

Follow README.md for the full manual route. Check sustained performance with both heat sources, mouse selection, audio timing, needs over a long walk and clipping near foliage and sleeves. Hand poses are procedural. Standing boots appear only when stationary and looking down on dry ground. No scene regeneration required.

## Milestone 5 | Fishing, wildlife and field notes

The creator approved 4 and 4.1. Verified live GitHub main at 12d89e3 and created local checkpoint c0b446d. Keep this milestone local until creator review.

- A to C. Added a terrain-following deer and reusable habitat profiles, sight and noise reactions, movement states and a bounded resident pool. Added red squirrel, common loon, moose and black bear. F7 exercised all five species in the isolated Game view. Logged changes in deer position and leg rotation. Later captures prompted shorter squirrel and bear stances, changed feet and a bounding squirrel gait.
- D. Existing ambient birds continue alongside spatial synthesized calls and movement. Field signs include paired hoof marks, bear tracks, a feather and beaver sign. The first ground-target test missed the low print collider on a slope. Fit nonblocking triggers to mesh bounds, included evidence in Focus and tested targeting and repeat inspection.
- E and F. The existing [rod](Previews/FishingRod.png) uses the same hands, a flexing tip, segmented line and reusable spinner. Tested inland rejection, valid shore cast, missed bite, excessive tension, landing, release and single keep. A first capture exposed a local-space error. Recomputed [catch grips](Previews/LakeCatch.png) in camera space.
- G. Supplies reserves the next pan recipe. Add fish spends a portion at the existing meal event. The pan changes from pale to browned with simmer sound and steam. Tested the campfire skillet, duplicate ingredient rejection and existing eating action.
- H. Added [camera](Previews/TrailCamera.png), personal notes and [gallery](Previews/PhotoJournal.png). Simulated P, R and N in the Game view and verified the saved photograph appeared with metadata. The isolated editor test captured one synthetic walk image in the default local album directory. Version 4 preserves older slots on read and stores relative photo IDs. The project backup excludes personal walks and photos.
- I. Used Unity 6000.7.1f1, Intel UHD 620 and DX11 in Library/NorthQA. The Low Game view averaged 38.4 FPS over 200 moving frames at 1101 × 534 with three residents. This was a short sample before final rig adjustments. Check sustained performance and shutter pauses on the target machine. One intermediate run rejected the final camp save. Subsequent camp and full checks passed after adding diagnostics. No specific cause was established for that single failure.

Manual review remains important for audio, species silhouettes, movement and ground contact around foliage, fishing timing and a complete player-controlled overnight trip. Navigation uses local obstacle tests. Animals can hesitate near obstacles. Calls are synthesized, signs are authored, and retained fish share a portion count. Unfinished casts and unconfirmed catches are cancelled by menus or stowing. No narrative bear attack, weather, kayaking or chapter work.

Final isolated DX11 pass matched the working scripts, JSON and shaders. Regeneration at all three qualities, six shader checks, wading, contextual pickup, clock, cast outcomes, camp, overnight, migration, packed restore, sign targeting and animal pose checks passed. No C# errors, shader errors or exceptions in the final log. Reviewed controlled close-ups of [deer](Previews/NorthWildWhitetail.png), [squirrel](Previews/NorthWildSquirrel.png), [loon](Previews/NorthWildLoon.png), [moose](Previews/NorthWildMoose.png) and [bear](Previews/NorthWildBear.png). These are posed samples at a common shoreline site. For greater anatomical detail a later option is to sculpt and rig original quadrupeds in free Blender, then export skinned meshes with authored gait cycles.

## Wildlife AI and photography refinement

The previous awareness loop could overwrite a 110-degree obstacle turn at the next thought tick. Even a stationary animal rotated. Single-point bounds checks omitted other animals and most batched timber and rocks. Range now commits to a checked segment, turns only for movement and pauses after a block. A progress timeout and temporary heading exclusion support recovery. WildlifeMap tracks procedural obstacles without adding player collisions. Loons use depth and shore clearance.

The original camera moved downward during inspection and saved fixed 16:9 frames. The new [viewfinder](Previews/ZoomFinder.png) raises the model, clears the eye, zooms the gameplay camera and passes the current aspect to the shutter. The [journal](Previews/ZoomAlbum.png) shows the resulting shot. The isolated Game view used simulated keyboard and mouse events. Right mouse, two scroll steps and a left click produced one image at 2× with vertical FOV 39.93 degrees. Release, journal opening and Q each returned to 72 degrees. The test added one JPEG to local NorthPhotos.

Unity 6000.7.1f1 DX11 on UHD 620 passed the isolated Day01_Wilderness suite including tree detour, bank clearance, opposing loons, idle orientation, recovery cooldown, timeout, evidence, shader checks, water, inventory, pickup, fishing, cooking, overnight and save migration. C#, shader and JSON hashes matched the working project. A single curl error 23 appeared during editor shutdown after the checks. No C# or shader errors or runtime exceptions were found. Review longer unscripted encounters near dense scenery and compare photo edges at other resolutions. Local routes cannot guarantee escape from fully enclosed spaces. No scene, prefab, package, save schema or fishing changes.

## Wildlife AI refinement pass 2

The previous Room test skipped the player and residents had no physical blockers. Facing changed while speed was zero. Awareness was a single distance decision with no memory. Added kinematic solid capsules, proactive player clearance, curved motion, backing steps, head tracking, WildlifePerception and optional Scene view diagnostics. Existing Default to Ignore Raycast contact was enabled. No physics matrix, scene or prefab edits. The transient population resets on successful restore.

The isolated Day01_Wilderness Unity 6000.7.1f1 DX11 run passed on Intel UHD 620. The real CharacterController stopped 1.51 m from the moose root, 1.19 m from the bear and 1.06 m from the deer in controlled approaches. Verified a player entering a committed route, initial route rejection, turn radius and stationary orientation, occlusion, posture and pace inputs, rear hearing, noise events, close withdrawal or flight and awareness decay. Existing shader, shoreline, opposing traffic, photo capture and metadata, pickup, fishing, camp, cooking and save checks passed. No compiler errors or runtime exceptions appeared in the final log. Test unscripted group encounters, sloped contacts, debug overlay readability and movement quality by hand. No combat or fishing changes.

## Wildlife pass 3 | Natural behavior

Verified the previous collision, steering, detection and recovery checks before editing. Kept the wildlife meshes, kinematic blocking and route ownership. Added distance-based leg phases, heavier moose motion, independent deer ears, individual breathing and head rhythms, slope response, feeding pauses and diving. Added habitat rectangles, generated and manual activity sites, reservations, sparse spawning, optional evidence visuals and species audio overrides. No new third-party assets.

Unity 6000.7.1f1 DX11 passed the expanded isolated Day01_Wilderness suite on Intel UHD 620. Verified a reachable reserved activity, shallow versus deep moose travel, deer water exclusion, loon dive and resurfacing poses, population cap and spatial source configuration. Tested a [visible deer photograph](Previews/WildlifeRecognition.jpg), a fully blocked subject and an animal behind the lens. The visible photo was tagged and the metadata survived serialization. Also passed previous water, collision, awareness, turning, pickup, fishing, inventory, cooking, overnight, migration and shader checks. Reviewed controlled pose captures. Manual review remains necessary for foot sliding, the duration and frequency of activities, real-world sound balance, custom assets and shutter cost when several animals share a photo.

The initial development F8 probe facing the lake spawned only a loon and averaged 28.0 FPS. Added a development-only fallback to search outside the frontal cone for clear land after 18 attempts. Normal spawning retains the out-of-view rule.

Repeated the F8 probe after the change. Five species were present at both sample points. The temporary Game view input script averaged 47.9 FPS over 240 moving frames on Low. Four root positions changed during the sample. The bear stayed at the same position, so assess its longer foraging and retreat cycles in a manual walk. Short samples varied considerably. No sustained performance claim. The final project files matched the isolated test copy.

## Photography reliability and laptop controls

Logs/Editor.log recorded six array errors in Shutter. The previous catch logged just the message. Reproducing with a deer crossing the top of the frame in an isolated editor and logging the full exception identified Backpack.Subject in WildlifePhoto.cs at the old line 69. WorldToViewportPoint can return values below zero and above one. The comparison loop used those values to index original and comparison pixels with y * width + x. Clipped the rectangle before computing coverage and bounded its half-open integer ranges. Capture now handles storage failures separately. A view without animals still saves a normal JPEG.

P equips the camera. Hold right mouse or enable Toggle Camera Aim. The wheel, = / +, minus and keypad controls adjust the same optical FOV. Held keys continue zooming. R returns to 1× while framing and retains the quick shot while lowered. Left click captures and N opens the album. Updated the hints, range display and save notification.

In an isolated Day01_Wilderness Game view with simulated input and an isolated JPEG directory, the first landscape and three successive photos saved. Keyboard zoom moved the vertical FOV from 72° to 20.59° at 4×. Minus, reset, wheel, toggle aim and hold aim worked. Compared the JPEG with the 4× view and confirmed framing without overlays. Saved to a separate QA walk, exited Unity, reopened it, loaded four entries and captions and viewed a decoded 960 × 466 image. Explicitly save the walk to retain the journal index. The normal storage path in the working project is unchanged.

Final Unity 6000.7.1f1 DX11 suite passed with matching working scripts. The 13-image wildlife sequence covered visible, hidden, partial, behind-camera, all four edges at 1× and maximum zoom, duplicate discovery and two animals together. The suite also passed existing inventory, fishing, cooking, camp, movement, wildlife and save checks. Confirm keyboard layout and trackpad ergonomics manually on the laptop.

## Milestone 5 approval

The creator successfully playtested the photography fix and approved Milestone 5 for backup to the private repository. Milestone 6 remains on hold.

## Milestone 6 | Narrative and campaign foundation

The creator’s new premise follows Dad’s journal through seven Upper Peninsula locations. Added an editable itinerary, event goals and a versioned campaign ledger in the existing walk save. The temporary wilderness now places a reusable fishing tin and three birches at Birch Bend. Day 1 uses the real trail, camp and cooking systems. Dad’s journal opens with J and N jumps to Field Guide. The existing album and notes are under Photographs. Manual saves and automatic story checkpoints occupy separate slots.

In an isolated project copy, Unity 6000.7.1f1 on Intel UHD 620 with Direct3D 11 passed WildernessChecks.Run. Regeneration matched twice at Low, Medium and High. The Play Mode test used a controlled player position and journal method calls. It checked the locked cache, opening entry, actual overlook and tin collider targeting, early fragment rejection, both keepsakes, collection, checkpoint restore and duplicate prevention. Tent placement, ignition, cooking and sleep completed Day 1. The transition opened and the morning checkpoint restored inside the tent with one fragment and Day 2 unlocked. The suite also passed migration, water, pickups, supplies, fishing, photography and wildlife checks. No C# errors or runtime exceptions appeared in the passing suite.

Separate hidden Game view runs timed out before simulated keyboard input or screenshots could be confirmed. Manually verify the notebook layout and controls, the walk to the tin, sight lines, checkpoint reload after quitting, and the Day 2 preview. The cache letter is a draft. The block-print childhood image, torn corner, overlook and map are stand-ins. Later environments, recordings and the final puzzle remain deferred. Await creator playtest before publication.

## Milestone 6 approval

The creator successfully playtested Milestone 6 and approved the narrative and campaign foundation for backup to the private repository. Milestone 7 remains on hold.

## Milestone 7 | Kayaking and water physics

Milestone 6 was approved and backed up on main at 9f05107c89249c3253feebdf4cd2f1a7ef79420f before this pass. Added one copper touring kayak to the west bank in Day01_Wilderness at runtime. Added current volumes, water-relative propulsion, sampled hull clearance, a northeast collision rock, controlled push-off, shoreline transfer checks, paddle grips, seated boots, pooled spray and wake, and a drifting camera. The existing flat water shader is unchanged. The campaign accepts optional water events without Day 1 requirement changes. Walk saves retain one boat across occupancy changes.

Validated in an isolated Unity 6000.7.1f1 project on Direct3D 11, Intel UHD 620. A first run exposed the global object lookup skipping temporary generated objects. The test now queries the lake through Trailhead and setup registers the generated current explicitly. Final WildernessChecks.Run passed with matching source and prefab files. Checked distant and blocked boarding, focus from the actual bank, launch, coasting, turn, reverse, drifting JPEG capture, restricted equipment, downstream drift, upstream travel, deep exit rejection, rock stop, push-off, bank stop, landing, invalid dry restore, seated restore and single-instance shore restore. Inspected the launch, rest and alternating stroke renders under Docs/Previews. No compiler errors, shader errors or runtime exceptions appeared in the passing run. Repeated regeneration matched at three quality levels. Existing movement, water, pack, cooking, fishing, campaign, sleep, photography, wildlife and migration checks passed.

The automated sequence uses controlled positions and direct stroke inputs. Manually check keyboard and mouse timing, side glances, entry and exit blends, drift framing and zoom, landing prompts on varied shores, frame pacing, sound balance and a restart from a seated save. No authored hull or dripping clips were supplied. The optional slots are silent until assigned. Await playtest and approval before publishing or starting another milestone.

## Milestone 7 approval

The creator approved the Loon Lake kayaking foundation and requested a separate commit before river development.

## Milestone 8 | Copper Falls river practice

Committed approved Milestone 7 locally as 66d65cd1a263dfa9a8358bedde85aa004bc352a3 before starting this pass. Added a practice reach accessible from Day01_Wilderness without campaign progression. RiverProfile and RiverScene provide a curved station path, variable water levels, a shallow bank, current, rapids, boulders, snag, eddy, waterfall, carry trail and lower pool. The existing water queries and touring kayak now sample the local profile. Day 1 requirements and the original lake surface are unchanged.

Cascade generates the waterfall curtain and bounded mist. NorthRiver and RiverMist handle flowing foam and spray. The first camera check exposed visible seams where neighbouring faces used different displacement amplitudes. Using per-vertex samples fixed them. Explicitly building the generated curtain at course setup also makes it visible in same-frame test captures. The test reach uses synthesized water audio pending dedicated field recordings.

The carry is a guided bank route. It checks swept travel in small increments, restricts gear and permits placement only at the lower post. F10 recovers to the most recent stage without replacing the current inventory or story. River autosaves are separate from the Day 1 checkpoint. No new narrative chapter or survival mechanic was added.

### Milestone 8 verification

Unity 6000.7.1f1 ran WildernessChecks.Run in an isolated copy using DX11 and Intel UHD 620. Compared 83 scripts, shaders, data and prefabs against the workspace and verified 111 metadata GUIDs. Automated steering paddled continuously from the launch through the rapid gates to Z 1.25 with a save round trip during the run. A separate hazard test stopped at Z 7.89 before the lip at Z 12. Controlled positions tested upper and lower recovery, landing, early placement rejection, mid-carry restore, downstream placement and reboarding, photographing the falls, final landing, single kayak identity and returning to the forest. NorthRiver and RiverMist passed shader checks. Inspected the pool, rapids, carry and waterfall renders in Docs/Previews.

The full suite passed including repeated generation at all three quality levels, calm lake kayaking, wading, inventory, pickups, fishing, wildlife, photography, camp cooking, sleep, campaign completion and save migration. No compiler errors, shader errors or runtime exceptions appeared in the final run. Still playtest manual steering, transitions, audio, visual comfort, saving across a full restart and take-out marker visibility. Await approval before proceeding.

## Milestone 8.1 | Kayak handling, grips and interaction

The old solver discarded motion along a world axis at contact and let full current oppose the weak part of each stroke. Added rounded capsule sweeps, tangent sliding, a brief filter against inward pressure and a clearance-tested corrective push. Thrust now approaches a signed target along the craft with a configurable minimum against adverse flow. Corrective draw and low-speed turn authority apply on both the lake and river. The original manual recovery options remain.

The former one-sided paddle probe snapped the shaft to a fixed angle. Both halves and blades now check clearance, brace and ease back. The thinner shaft has mirrored anchors and a dedicated procedural hand mesh. The previous proximity-based landing check could offer an exit while looking away. Focus now draws a shared dot independently of the prompt. Boarding requires a direct hull hit. Land kayak requires a clear dry terrain hit and repeats the same safety checks on E.

Unity 6000.7.1f1 on Direct3D 11 and UHD 620 passed the expanded WildernessChecks.Run in the isolated project. Verified 83 source, shader, data and prefab files against the workspace. Calm cruise measured 2.90 m/s and reverse 1.69 m/s. In the final strong-current run both upstream directions covered 2.40 m in 85 simulated frames at 30 Hz and finished at 0.99 m/s. The earlier run finished at 1.06 m/s. Tested direct and glancing contact, automatic release at a mid-channel rock, reverse, pivot, drift, a 1.48 m gap, paddle clearance and continuous traversal. Dry land, open water, sky, blocked boarding and off-target boarding checks passed. Dot state checks covered walking, seating, pause, inventory, journal and framing. Previous campaign, portage, kayaking, fishing, photography, wildlife, camping, migration and restore checks also passed. No compiler errors, shader errors or runtime exceptions appeared in the final run.

Inspected camera renders for resting, forward, reverse and turning grips. These renders exclude the HUD. Manually review actual dot contrast, prompt timing, hand transitions, steering feel and obstruction behaviour at other angles. No commit or publication until creator approval.

## Milestone 8.2 | Assisted kayak landing

Local refinement pending creator playtest and approval. The former gate used total planar speed above 1.1 m/s, including current. Paddle input and heading had no separate gate. Swell affected sight, not speed. The single first hit had to be bed terrain within 3.35 m, 0.012 to 0.65 m above water, with normal Y at least 0.87, outside the hull, clear of cover, the falls and all capsule and line checks. The same speed warning covered every rejection. No recorded ray from the original playtest identifies which gate failed on that frame.

The dot and E now share a 3.8 m ray and a local search up to 0.85 m. Shallow edge hits can resolve to supported dry ground. Retain first-hit occlusion, full standing clearance, path, slope, mooring and falls checks. Suspend current and propulsion during the eased transfer, sweep any glide and revalidate before committing. An invalidated exit returns to the seat. Direct reboarding matches the horizontal reach. Allow rearward look, including save validation. Landing Debug and Landing Gizmos default off on TouringKayak. No new save fields, quality changes or scene regeneration in the working project.

Both assemblies compiled with the Unity 6000.7.1f1 toolchain. Existing UAC0009 in Range.cs remains. WildernessChecks.Run passed in a separate D: batch project on Direct3D 11 and UHD 620. Matched all 83 project source, shader, data and prefab files. Double regeneration matched for Low, Medium and High. Tested lake exit, current drift onto the sloped river edge, parallel left and right exits, stern exit, 1.35 m/s approach, repeated boarding and one hull, cancellation by a new obstacle, sky, submerged bed, solid first hit, portage, relaunch and final river stage. Calm cruise and reverse measured 2.90 and 1.69 m/s. Upstream forward and reverse each covered 2.41 m and ended at 1.00 m/s. Prior collision, paddle, dot, campaign, camping, fishing, wildlife, photo, migration from versions 1 to 3 and version 4 save checks passed.

Hands-on review remains open. Check E timing on uneven shorelines, visual clearance around small rocks, rocking, camera comfort, backward look, paddle stow and grip transitions, and reboarding after walking. Confirm the default reach and search radius feel natural. No publication or Milestone 9 work before approval.

## Campaign Phase A | The Beginning

The creator authorized the campaign foundation only. Reused the existing Itinerary, Journey, Backpack.Report, Focus, journal book, StoryCache, camp actions and version 4 save system. Added three data-defined missions in the existing test forest, objective alternatives and conditions, stable world flags, one-time mission events, chapter permissions, next-day resolution, day title overlay, current mission display and editor diagnostics. Earlier saves recover flags from completed goals without replaying the rewards. Day 1 stows the rod and retains the fishing implementation for regression and later use. F9 practice, kayaking, graphics settings, scene references, inventory validation and the independent world clock are unchanged.

The test follows the opening letter to Birch Bend, the photo and note in either order, the first fragment, tent, fire, meal and voluntary sleep. Overlook and wildlife photographs are optional. Only a preview of Two Hearted River is available. The new design, architectural notes, roadmap and manual test checklist distinguish the placeholders from the intended nine missions and full valley. The seven-day design is planning material. No later chapter gameplay, weather or scripted bear encounter was added.

Unity 6000.7.1f1 runtime and editor compilation passed with the prior Range.cs UAC0009 warning. The first isolated run expected IMGUI to repaint in batch mode. The runner did not produce a title repaint. Capped the intro timer step during slow startup and tested title state, text and opacity separately. The full isolated WildernessChecks.Run rerun passed on Direct3D 11 and UHD 620. Verified 84 project source, shader, data and prefab files against the workspace. Low, Medium and High matched on double regeneration. Checks included mission order, alternate paths, parallel goals, custom and recovered flags, optional completion and omission, duplicate events, manual and automatic saves, version 1–3 migration, version 4 restore, sleep, preview lock and a synthetic playable successor. Existing boating, portage, interactions, camp, cooking, equipment, fishing regression, photography and wildlife checks passed.

Separate automated Game view review captured the title, opening letter and Three Birches objective spread at 1101 × 534 in the isolated editor. Reviewed each image for text, layout and clipping. Earlier capture attempts timed out locating the temporary player or called the wrong journal overload. The corrected disposable runner used the scene owner, an explicit integer argument and simulated progress for the second spread. No capture code is part of the working project. Reference images are in Docs/Previews.

No hands-on playtest or standalone Windows build was performed. Review title legibility and sound at your usual resolution, journal navigation with actual inputs, whether the clue leads naturally to the tin, sleep timing and the preview after restore. The old opening letter mentions fishing generally but rod use is disabled throughout Day 1. Phase B awaits creator feedback and approval.

## Project guidelines

Updated the root AGENTS.md with campaign references, gameplay preservation, approval and testing requirements. Verified that all original bytes were preserved and all five document links resolve. Documentation only. No gameplay changes or open questions.

## Phase B1 | Tahquamenon Falls geography

The creator manually approved Phase A and authorized B1 only. The clean 50569c2 checkpoint and both older scenes remain intact. Added the separate Day01_Valley_B1 scene, ValleyBlockout, ValleyMap, Resources/ValleySurvey.json, editor checks, the world design and a north-up chart. Use the existing Hiker, capsule, Input System, sky, URP surfaces and procedural forms. Keep trial coordinates out of the campaign and save system. The map and region jumps are development controls. No progression or inventory event is sent. No paid assets or additional packages.

The proposal covers 2 × 2 km, 2.878 km of river centreline, eight regions, 59 uniquely named reservations and 15 paths. The 4.353 km main walk plus alternatives and spurs total 6.004 km along the terrain, approximately one kilometre above the initial network target. A short rail loop and upper river access are retained for timing review. Check whether to shorten the long inland return after the launch. The continuous upper put-in to take-out paddling estimate is 1.86 km, with 1.33 km from the story launch. No kayaking over waterfall steps. Final water, hazards and actual travel times on the new river await B2.

Compiler and validation. Unity 6000.7.1f1 runtime and editor assemblies compiled with the existing Range.cs UAC0009 warning. The first valley traversal found a steep continuation of the creek drop on the trail. Broadened the dry bank transition and reran the checks. The final isolated Direct3D 11 run checked all sites against ground, eight capsule spawns, both regenerations with a preserved sibling and short CharacterController.Move steps down all 15 paths. Maximum sampled main slope 16 degrees, steepest branch 23.3 degrees. First generation 3.485 s, repeat builds 3.242 s and 2.929 s. All 100 ground tiles and 1,264,078 generated triangles include off-camera geometry. No frame rate claim. The independent WildernessChecks.Run passed the original quality regeneration, campaign, inventory, coffee, cooking, camp, photography, fishing regression, kayaking, docking, portage, wildlife and migration/restore tests. Matched the ten B1 project and metadata files to the QA copy and all 59 IDs to the registry.

Captured and inspected all eight jumps and the map in a separate Game view. Initial captures showed close posts crossing the sightline. Hid stakes within 5 m, shifted labels off the centre dot, adjusted the upper reveal and birches, rounded path strip joins and changed the player position to a ring. Rechecked traversal and all nine captures after the changes. Screens are linked in DAY_01_WORLD_DESIGN.md. The creator still needs to check pacing, slopes in actual input, sightlines and frame pacing. No hands-on playtest or Windows standalone build. Wait for approval before B2.


## Phase B1.5 | Upper Falls visual benchmark, pending creator review

Created Builds/Checkpoints/SevenDaysNorth-before-B15.zip on D before changes. The archive includes the local B1 survey and documentation. A hash comparison of its 334 entries confirmed that all scene files, original Unity metadata, survey JSON, packages and project settings were preserved. No downloads, purchases or change to build scenes. The benchmark runs in Day01_Valley_B1 at Play time. New default entry is region 2. Map, original jumps, marker toggle, interaction dot and survey-only movement remain. All other regions stay at survey fidelity.

Runtime changes in Assets/SevenDaysNorth include the UpperBasin and UpperReach partials, BasinForms prototypes, ValleyBlockout integration, ValleyMap visibility default and opt-in ForestForms variants. Resources adds ForestFloor and Tannin and a local canopy shading option to NorthGrove. Reused the Wilderness boughs, bark, forks, roots, Facets, RiverMist, sky, existing warm sun, Hiker and URP. Editor/ValleyChecks now checks the spawn, shader support and repeatable instance counts. See [world notes and Game views](DAY_01_WORLD_DESIGN.md) and [inspection route](TESTING_CHECKLIST.md).

Automated visual review in an isolated Unity 6000.7.1f1 copy on D using Direct3D 11 and Intel UHD 620. Initial views exposed a blocking birch, crowded put-in, an intrusive sandstone shelf and long reflection streaks. Moved the framing trees, cleared the landing, lowered and recessed shelves, added cliff collision cores and revised ripple sampling. Added spatial culling, reduced distant geometry, limited the local camera range beyond the fog and skipped waterfall shading in the flatter reaches. Opening view dropped from 983,380 to 555,743 rendered triangles between development passes. This comparison is within B1.5.

The final Game view run generated 23,521 placements in 3.33 s including terrain. Seven stationary 48-frame samples at 880 × 377 after warm-up measured 20.0–23.6 FPS, with 927–1,981 visible instances. The overlook measured 20.0, photo ledge 23.2, birch corridor 22.7 and put-in 23.2 FPS. Short editor captures include editor overhead. They do not establish sustained speed at full resolution or in a standalone player. Detail Distance defaults to 0.9. Reduce it to 0.7 to test shorter undergrowth and crown ranges. No global quality edits.

Compiler and validation. Runtime and editor C# assemblies compiled. The standalone compiler reported the existing Range.cs UAC0009 warning. Unity compiled and rendered the local materials. The final isolated ValleyChecks.Run verified shaders, the initial overlook, 59 unique sites, eight grounded region jumps and 15 paths with 6,006 m of capsule walking. The 4,354.3 m main trail reached 24.1 degrees. Batch generation took 3.606 s and repeat builds 3.245 and 3.285 s with stable counts and the authored sibling intact. WildernessChecks.Run passed on the final copy including quality regeneration, campaign, interaction, inventory, save migration and restoration, camp, wildlife, photography, kayak and portage. Compared 96 source, shader, scene, data and prefab files against the test copy.

No hands-on playtest or standalone build. Review the reveal, near-water clipping, trail readability, changes in detail and frame pacing at normal resolution. Keep Lower Falls, Forgotten Falls, wider application and B2 deferred pending creator feedback.

## Phase B1.6 | Full valley review

The creator approved B1.5. Started from clean eab0f71 and archived the tracked project to Builds/Checkpoints/SevenDaysNorth-before-B16.zip before development. All project work and QA were on D. No store assets, package changes, purchases or player photos. Runtime additions are under the existing survey owner. No scene file or campaign behaviour was changed.

### B1.6a | Geography and reusable systems

The original 2 km square, main trail vertices, eight region jumps and all 59 coordinates were retained. Added 12 reservations, three islands and timber crossings, five eastern destinations, additional landings and six connected circuits including the return across Spray Island. Updated ValleySurvey.json, ValleyMap, the SVG, the full [site registry](DAY_01_WORLD_DESIGN.md) and the [player map brief](PLAYER_MAP.md). Island and deck queries now distinguish land from protected deep channels. New ValleyGeography and ValleyGrowth partials share the existing forest meshes, ground atlas, spatial batches and seed-based placements. Canopy density, biome falloffs, authored clearings, shade fade and three foliage presets support review.

### B1.6b | Environmental expansion

Removed proxy cones and trail ribbons from survey generation. ForestFloor and NorthGrove share full-map shade and trail data. Extended UpperBasin and UpperReach with streamed undergrowth, timber and stone composition in ValleyLandmarks and calmer Tannin reaches plus separate cascades in ValleyWater. The first visual pass exposed an obstructed creek, a branch over the old-growth entry and plants intersecting bridge planks and docks. Cleared the approaches, adjusted bridge abutments, lowered shelf clutter, sloped dock approaches and retained close birch detail at the final bend. The generated creek audio could not be saved locally after recovery. Forgotten Falls Loop is an unassigned spatial source slot. No substitute recording was added.

### B1.6c | Validation and open questions

Runtime and editor compiler checks passed with the existing Range.cs UAC0009 warning. Used isolated Unity 6000.7.1f1 Direct3D 11 Play Mode checks, including the survey on Intel UHD 620. The expanded ValleyChecks tested supported shaders, 71 site IDs and surfaces, eight grounded jumps, 24 routes, three reverse crossings, three island exits, six deep-channel samples, two regenerations, stable placements, 100 ground tiles, one hiker and preservation of an authored sibling. The 4,372.9 m main walk peaked at 24.1 degrees. The 24 paths total 9,449 m with rises of about 14 cm at deck edges. The steepest short island step reads as 36 degrees when sampled every 20 cm. These are automated capsule checks. They do not measure real hiking time, sightline comfort or control feel.

Final isolated batch build 7.407 s, regenerations 8.324 and 6.916 s. WildernessChecks passed quality regeneration, progress, boating and assisted landings, inventory, cooking, camping, wildlife, photography and save migration. Compared 100 scripts, shaders, scenes, JSON and prefab files with the tested copy after normalizing line endings. Verified all 71 registry entries, the 59 unchanged coordinates and 22 file references from the [comparison gallery](Previews/ValleyReview.html).

The [regional performance table](DAY_01_WORLD_DESIGN.md#performance-sample) records the last editor run at 880 × 377. Medium measured 47–68 FPS, 59–82 draws in the eight views and 699–700 MiB Unity allocations. Earlier runs varied substantially. No hands-on or standalone test. Review the six circuits, campsite slopes, irregular frame times, landing clearances, the silent creek and whether to adjust optional trail length before B2. Stop for creator approval.


## 2026-12-25 | Phase C Upper Falls benchmark

Archived the authoring inputs before changes in Builds/BeforePhaseC.zip. Audited the existing atlas, camera, forest batches, upper reach, regional lighting and independent playable clock. [Plan, controls and matched results](PHASE_C.md) · [17 captures](Previews/FallsReview.html) · [playtest steps](TESTING_CHECKLIST.md).

Added a local autumn palette, six lighting studies, sky, paint strokes, new near and far forest forms, stone and understory variations, pool color, foam near rocks, tier controls and a decorative logging crib. The first gallery exposed shrubs masking the plunge pool and flat facets in nearby foliage. Lowered the central shrubs, softened broadleaf normals and added local grain. The actual logging yard remains in region 3. All 37 scene, package and project settings files checked against the archive were identical. No publication or other region rollout.

Runtime and editor Roslyn checks passed with the existing Range.cs UAC0009 warning. Compared all 250 Assets files against the final isolated copy. Unity 6000.7.1f1 Direct3D 11 batch Play Mode passed ValleyChecks, including supported shaders, 71 sites, eight jumps, 24 routes (9,449 m), island and crossing checks, 100 collider tiles, one crib, stable regeneration and a preserved hand-authored sibling. Final generation took 6.569 s and rebuilds 6.897 and 6.595 s. WildernessChecks passed separately, including quality regeneration, movement, kayaking, landings, river hazards, action boundaries, inventory, photography, camping, migration and save round trips.

The corrected camera harness submitted the instanced forest before each manual render. Matched all five positions and checked the gallery's 13 buttons against 17 files. Medium ranged from 55.1 to 63.9 FPS at 960 × 540 in the last offscreen sample. Draw calls were unavailable. Timing varied between sessions. No standalone or hands-on result. Check moving transitions, shore foam, distant tree swaps, angular silhouettes, the decorative crib, reticle and full-resolution performance. Is the amber curtain clear enough from the spur, and should the crib remain? Stop here for creator review.


## 2026-12-25 | Phase C.2 eastern logging settlement

The creator approved the Upper Falls foundation and requested a settlement review before wider changes. Archived the project inputs to Builds/BeforePhaseC2.zip. See [report and performance](PHASE_C2.md), [before and after maps and 28 captures](Previews/MillReview.html) and [manual checks](TESTING_CHECKLIST.md).

Moved region 3 to (320, −406), relocated the related reservations, reclaimed the old yard, preserved the western forest loop and added the direct bypass, truss and rail trestle. Added shared timber construction, five furnished interiors, two sheds, sliding panels, inspection prompts, shaft-driven mill machinery, rail loading, roller haul, wharf, ambient sources and local lighting. The survey still has no campaign saves, boat controls, current simulation or dock prompts. The service gallery is decorative. No new story, weather, external assets or wider rollout.

Checked C# with Unity Roslyn (existing Range.cs warning). Used an isolated Unity 6000.7.1f1 Direct3D 11 batch editor. The first checks exposed riverbed-based bridge markers, wharf height mismatch and two lanes through loading equipment. Corrected these, inspected the images and revised lettering depth, deck grading, rail curve, camera framing and interior shade. ValleyChecks passed 74 sites, all jumps, 30 paths (10,954 m), six reverse walks, five building entries and exits, author-owned sibling preservation, two stable regenerations and four production solver passages under the bridges with temporary current. WildernessChecks passed separately, including boating, save compatibility, camping, photography and inventory. The final Assets tree matched 266 files in the test copy. Scripted Play Mode at the yard measured 69.0 FPS at 960 × 540 and 55.8 at 1280 × 720. No standalone or hands-on playtest. Check interactive doors, loop navigation, map readability, sound, hardware hitches and whether a visit rewards 10–15 minutes. Stop for creator approval.
