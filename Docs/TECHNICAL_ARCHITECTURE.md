# Trailhead architecture
Unity 6000.7.1f1, URP 17.7.0 and Input System 6.7.0. Source lives under Assets/SevenDaysNorth. Editor code is isolated by Unity's Editor folder.

BuildTrailhead checks the scene and existing camera and light, creates or reuses a Trailhead component, sets scene fog and sun and selects the owner. Save the scene to keep the recipe. Leave its transform at identity. Keep custom objects outside Wilderness (temporary). That subtree, its meshes and shared material are disposable and excluded from saves. ExecuteAlways reconstructs them on enable. Rebuilding replaces only this owned subtree. The menu reapplies lighting. Keep the original camera tagged MainCamera and the light named Directional Light.

Trailhead.StartDay handles starting Play directly in Day01, including a fallback when the recipe has not been saved. It parents the camera to a capsule at the southern trailhead. Hiker reads keyboard and mouse directly without changing InputSystem_Actions. Movement uses CharacterController.Move, grounded downward pressure, a clearance cast on standing and optional distance-driven bob. Sensitivity is degrees per mouse delta unit. The original trailhead retains a 3.5 m interaction range. Put IInspectable on a collider or parent to expose a prompt and E response. TrailSign demonstrates this.

Woodland uses seed 709, an 88 by 96 metre warped grid, a sinusoidal path and an elliptical depression. The lake is visual only above a continuous collision bed. Invisible perimeter colliders bound the walk. Facets builds flat triangles with vertex colors. NorthFacets uses one shared opaque URP material for soil, water and plants, vertex sunlight and fog. Sixteen grove meshes allow coarse culling. Trunks and stones use boxes. No realtime shadow casting, reflections or extra packages. Profile frame time and memory before increasing density. No project quality changes.

With Unity closed the batch entry SevenDaysNorth.Editor.BuildTrailhead.ValidateAndSave opens Day01, checks two generations and saves the scene on success. This writes the lighting and owner. Check rendering separately in Game view.

## Milestone 2 | Wilderness

Day01_Wilderness uses a separate scene, the same Trailhead owner, and the original Hiker, Focus and TrailSign. The path selects Northwoods. Neither the old scene nor NorthFacets changed. The editor rebuild command discards only the temporary child and owned meshes/materials. The original Day01 scene still uses Woodland. Run one scene at a time.

### Shape and placement

Northwoods uses seed 709 for site selection. Perlin fields bias mixed hardwood and conifer stands. Cedar prefers the bank. Reject trees in the walking corridor or within about 2.26 m of another base. ForestForms builds shared local-space prototypes for six species plus snags, three color variants and two detail levels. Stem bends, forks, radial branch fans, pale bark scars and asymmetric leaf clusters add variation. Tree trunks use simplified box collision. Logs, small stones, branches and foliage are decorative. Wading uses the terrain beneath the lake.

The ground is an indexed half-metre grid with averaged normals. Soil, litter, turf and shoreline mix per vertex. Height, tree placement, audio and litter reuse the same path and bank functions. A continuous ground MeshCollider extends beneath the collider-free lake. The generator retains the earlier procedural mesh baking caveat. ForestForms and Understory create litter and vegetation in 11 by 12 metre tiles. The tree layout stays consistent across quality settings at fixed density. Fine vegetation can change between presets.

### Rendering and controls

NorthFacets lights vertex colors with the main light but does not sample shadow attenuation. Its renderer disables shadow casting. Grove keeps Core before RealtimeLights and DistanceFog, uses hemispheric fill and directional lighting, and accepts GPU instance IDs. The forest floor bakes soft root and canopy footprints into vertex colors when generated. This approximation assumes a fixed sun. No dynamic shadow maps or reflections. NorthLake uses world-space waves and a view-dependent sky tint. October.mat uses NorthSky for gradient, sun and drifting noise clouds.

| Environment | Near tree radius in Play Mode with instancing | Patch attempts per tile at density 1 | Understory LOD screen threshold |
| --- | ---: | ---: | ---: |
| Low | 16 m | 24 | 39% |
| Medium | 24 m | 34 | 30.8% |
| High | 32 m | 44 | 22.6% |

TreeBatches groups matrices by shared mesh and submits up to 256 per draw. Beyond 62 m trees drop out behind fog. Edit Mode and non-instancing devices use shared renderers with screen-relative LODGroups. Density scales placement attempts from 0.5 to 1.5. Presets are independent of Unity project Quality settings. Leave Low active for the first laptop test. Measure before tuning. The 30 FPS goal is unverified.

### Sound and licenses

ForestSound creates short mono 22.05 kHz clips in memory at startup. Three looping layers cover wind, leaves and water. A panned channel alternates bird phrases with a distant loon-like call. Grounded horizontal distance triggers a separate step source. Soil, duff, gravel and shallow water vary by path and shore position. Ambience controls the overall mix. The calls are synthesized sketches. All added sound, meshes and shader patterns are original procedural work. No external recording, paid service, new dependency or attribution license is involved. Existing Unity packages retain their own licenses.

### Validation

With a closed test copy, run Unity with -batchmode -force-d3d11 -projectPath <copy> -executeMethod SevenDaysNorth.Editor.WildernessChecks.Run and a log file. Omit -quit so the editor can enter Play Mode and exit through the test. Check the North QA messages, shader compiler logs and Library/NorthSpawn.png and Library/NorthLake.png. Counts detect accidental accumulation, not bitwise determinism. Inspect actual color and silhouettes. A no-graphics run cannot validate DX11.


## Milestone 2.1 | Water and collision

Both scene generators create a WaterBody on a horizontal water mesh instead of a second solid floor. Its local XZ bounds define a rectangular query area. The ground protruding through that plane shapes the actual shore. DepthAt measures the vertical water column to the assigned bed with Collider.Raycast. Dry ground returns zero and a missing bed inside a patch returns positive infinity. Sampling ignores the character, reeds and props. For another lake or river reach, generate a flat patch with vertices at local y=0, assign its bed, and parent it to the generated owner before Play initializes the hiker. Overlapping patches use the greatest depth. Sloping flows, clothing state and buoyancy are deferred.

Trailhead exposes Wading settings. Depth is in metres. The sprint bonus fades to zero at Stop Sprint Depth (0.25). At Max Depth (0.70), the hiker retains Deep Speed Fraction (0.38) of walking or crouching pace. The limit is capped at 0.75 for crouch clearance. Wading samples proposed horizontal steps, projects blocked movement along the depth contour when possible, and retains vertical gravity. If a step goes too deep or the capsule drops below safe clearance it returns to the last grounded dry position. No Rigidbody, trigger polling, per-frame mesh generation or new shader is involved.

ForestSound in Day01_Wilderness uses separate water entry and exit thresholds (4.5 and 1.2 cm), a synthesized splash, and distance-driven sloshing with pitch and volume varying by depth. The original comparison scene remains silent. The depth sampler and movement policy are independent of audio.

## Milestone 3 | Equipment and navigation

Day01_Wilderness is the primary test scene. Trailhead.Play attaches Backpack after creating the controller, Focus and ForestSound. Runtime setup places an oat bar on a stump and a trail register beside the route. The comparison scene receives no backpack or extra props. Neither scene asset needs a manual reference change. The original project quality profile is unchanged.

### Data, input and simulation

Resources/TrailKit.json defines 14 slots with category, description, mass in kg, starting count and stack limit. The order matches Gear and is part of save version 1. Append new slots with a migration before shipping. Battery charge represents the flashlight's finite service life. Other reusable tools have no wear yet. TrailKit is shared definition data. TrekState stores the current quantities, charge, equipped slot, bottle, needs, journal and pickup. Use its checked methods for transfers. Backpack coordinates presentation, action audio and recalculating weight. Reserved items have no gameplay actions.

Trailhead > Trek holds bindings and tuning. Bindings.Valid checks distinct Input System keyboard keys. Invalid bindings fall back to defaults. Right mouse inspection is a fixed secondary gesture. Backpack handles panels before Hiker.Update and blocks movement, camera and context actions while open. Both panels suspend needs and battery, leaving water, sky and ambient sound running. The interface uses immediate-mode GUI scaled to the Game view. It is mouse-driven. Pack capacity is a stack limit per item. There is no hard total weight limit.

TrekState.Tick advances simulated minutes from elapsed seconds. Food, hydration and energy rates are per simulated hour. Battery and stamina use real gameplay seconds. A depleted hiker waits for stamina to reach the resume threshold before sprinting again. Movement remains available. WaterBody and Wading continue to control the terrain boundary. Holding an empty bottle and pressing Interact while wet obtains untreated water. Drinking refuses it, and emptying requires confirmation. No purification or automatic safe refill.

### Field objects and presentation

FieldStop implements IInspectable for the stump supply and register. Wilderness Focus defaults to 2.05 m and prioritizes the held bottle in water. Discoveries use bits 1, 2 and 4 for the trailhead, bend and lake. Note pages and current objective are drawn from the day, page and discovery mask. A later save revision can add typed observations and photo references. No wildlife or photography mechanics exist yet.

HeldGear builds a camera-relative model on first use and caches it per walk. NorthGear compresses depth near the camera to prevent scenery swallowing the item. Models have no colliders. Right mouse interpolates closer. Generated textures include a paper fold, custom bitmap letters, the compass card and the journal pages. New sounds use original synthesized clips. No external art, fonts or recordings were added.

FieldPaper.Chart evaluates the same 177 by 193 vertex grid and triangle diagonal as Northwoods.GroundMesh. Survey scale is 6 pixels per metre with a half-metre contour interval. World (x,z) maps to (300+6x,336+6z) pixels. NorthYaw is clockwise from +Z. The sheet arrow points along that heading and the compass card rotates by player yaw minus NorthYaw. Keep the chart with +Z at the top when comparing to the mesh. The accessibility dot is a shader uniform and does not regenerate the chart. Add future discovery annotations using MapPixel.

The flashlight runs a Unity spotlight and provides a matching vertex cone to NorthGrove because the custom material does not normally evaluate additional lights. Low and Medium use no flashlight shadow maps. High can opt into hard shadows for instanced trees with High Beam Shadows. That path assumes the flashlight is the scene's only additional light and is at index zero. Review it when adding new lights. Stowing or exhausting the light shuts off the beam.

### Local saves

Save walk writes north-day01.json in Application.persistentDataPath through a sibling .new file. File.Replace preserves the previous slot as .bak. Only the current slot loads through the UI. The game starts fresh and never autosaves. Restart resets memory after confirmation without deleting the save. Load checks file size, version, numeric ranges, inventories, held state, water, ground height, safe depth and capsule clearance. It places the capsule just above the sampled ground, restores orientation and resets fall speed. Settings, panel state, crouch and ambient playback are not progress. Changing equipment capacities can invalidate an old slot.

WildernessChecks runs its own save round-trip in the isolated project's Library/NorthSaveTest. Use the batch invocation documented above. Keep the editor project closed or run a separate test copy. Review the map and compass captures as well as shader messages. The short 720p render/readback comparison is diagnostic only and cannot measure sustained walking performance.

## Milestone 3.1 | First-person handling

HeldGear owns camera-local equipment sockets. TrailArms builds tapered sleeve and hand meshes with mirrored grip presets for torch, cradle, page and flask. Fingers are shaped for each pose and do not solve contact dynamically. NorthSleeve shares the existing gear depth convention in the main camera. The meshes and shader are original project work with no external asset licenses or paid dependencies. Handling Motion controls equipment motion. Camera Motion scales the action dip separately from head bob.

Backpack coordinates FieldAction and the visible prop. The clock waits for the requested prop to rise. SupplyPose animates the packet and bottle parts. A one-shot event applies a bite at 57% of 1.80 seconds, a sip at 53% of 1.95 seconds or a pickup at 51% of 0.84 seconds. Cancellation discards unfinished motion. Only committed inventory, needs and world changes survive a reload. A collected supply is restored as absent. A fill still requires water at the event.

Focus uses a reusable 24-hit buffer and 0.16 m sphere sweep with a separate visibility ray. The nearest non-player collider determines visibility. Pickup range is horizontal with a 1.7 m vertical limit. F3 shows targeting diagnostics in the Editor and development builds. Configure Interaction Distance on the Wilderness Trek settings. Both request and grab require the target to be visible and reachable. Inventory must accept the supply before the world object disappears. Prompt and discovery text have separate display space.

## Milestone 4 | Camping

The Day01_Wilderness player owns the simulation through partial Backpack classes. CampPoint implements IInspectable. Focus retains its player exclusion, sight ray and cursor checks. Camp points measure proximity to the accessible face of a collider. The preview and tent interior use the same focus input and prompt. Job options are rebuilt from current ownership. Hold E or press X for ActionList. A short E release or left click begins the primary FieldAction. The commit checks eligibility and reach again. Menus and Q cancel in-flight work. Look beyond the prop for movement and timing problems during a manual review.

CampState holds four fixed slots in Site order (pack, tent, fire and stove). An inactive model also serves as its placement preview with collision disabled. Nine ground samples test footprint relief and clearance. The placement check also tests shoreline distance, generated obstacles, nearby vegetation and minimum separation. Pack and tent models use batched local facets. The controller stays at the exterior return point during the tent camera transition. Seat and sleep poses share the same player camera. Cooking, rest and camp visuals have no secondary camera.

The old TrekState minutes field measures elapsed minutes from 08:00. Clock and WorldDay are derived. The journal day remains the narrative chapter. One normal Tick or a rest advance applies needs. Heat uses the same normal elapsed interval. Accelerated rest and sleep require both burners off. The sky and forest shaders share global night and solar values. The fire uses a warm vertex contribution, mesh flames and synthesized spatial sound, without another shadow map. Low omits sparks. The watch reuses one display texture. New art and sound are generated in project code.

Kitchen owns one vessel on a specified heat source. It tracks integer water volume, raw state, heat, filter, mug, portions, cooking progress and gas. Treatment consumes time. Boiled water remains treated after cooling. A pending filter or mug reserves the kettle. Cookware must be empty before removal. Recipe selection follows the vessel. A later ingredient can extend Recipe, Available and AddMeal. A sip grants reduced exertion drain for 45 world minutes. The placed pack removes its contents from carried mass except personal tools, bottle, sticks and carried coffee. Unburned fire time travels with the packed ring.

TrekSave migrates a v1 walk to v2 in memory and preserves the explicit write and backup flow. The four deployment slots and the 30-bit windfall collection mask are persistent identifiers. Never reorder them without migration. A preview or unfinished action is discarded on load. A committed action survives once. ClearForRestore checks the saved footprint arrangement and player clearance before replacing the walk. Current sites are temporarily excluded. Serialized data rejects inconsistent heat, sleeping, vessel and supply states.

Run WildernessChecks.Run with the normal batch arguments for all checks or add -northCamp for the camp sequence. QA writes under Library, including the legacy, intermediate and packed test slots. Controlled player placement and direct action steps cover state transitions. Live input and subjective comfort need separate review.

### Camping 4.1

PackCatalog presents individual cooking items over the original ownership counts. Component masses partition the original kits. Carry and CampHands share the existing action events with Camp, which rechecks placement and transfers ownership at commit. CoffeeGuide derives its next instruction from kitchen state. Prepared food survives stowing. Version 3 reads version 2 camp data and version 1 walks. Ordinary elapsed time and the explicit sleep interval charge needs separately.

TrailLegs solves boot contacts and knee bends. CampCraft builds the shelter and gear locally. Hearth animates shared-material meshes near the fire. WildernessChecks exercises Day01_Wilderness including old save imports, action cancellation and meal recovery.

## Milestone 5 | Field systems

Ecology contains species profiles. Range selects sites from the procedural bank, terrain and nearby colliders, reuses residents and reduces decisions and animation rates at distance. Fauna builds jointed meshes under the generated owner. Spoor uses Focus and IInspectable. Notebook stores one discovery mask, up to 120 dated entries and photo references. Routine animal positions are transient.

Fishery queries WaterBody.DepthAt and tests segmented flight and line clearance. Catch advances a temporary cast from charge through landing and disposition. A committed keep adds one kitchen portion. Gear changes and restore clear live casts. The existing meal action consumes a prepared portion once. The original rod count and mass include its reusable tackle. Camera and tackle entries preserve the original slot numbering.

Version 4 upgrades older walks on read. JPEG files live outside JSON. The field journal loads one selected image at a time. Album.Shutter uses the gameplay camera and a temporary render target only during capture. A backup of a personal walk must include NorthPhotos. The project repository contains no player archive.

All new models, animations and sounds are original procedural work using project code. No third-party asset licences, attribution or paid services were added. Synthesized calls are stylized approximations.

### Wildlife movement and camera framing

Range owns the only position and orientation updates for wildlife. Short validated routes suit the generated terrain and moving neighbours without requiring baked navigation data. WildlifeMap indexes substantial rocks, stumps and fallen timber from Understory. Physics queries check solid colliders while ignoring evidence triggers and the ground mesh. Reeds remain decorative. Water routes sample the lake depth and bank clearance. Each step rechecks the corridor. Recovery remembers a blocked heading and waits before choosing another.

Viewfinder adjusts the active eye camera in LateUpdate. While framing, Focus suppresses interaction and the pack overlay draws the grid after scene rendering. The shutter uses the current vertical field of view and derives image height from the camera aspect ratio. Gear visibility and render targets are restored in a finally block. The original journal, JPEG path and save format are unchanged.

### Wildlife pass 2

Range owns movement. A planned leg integrates heading over traveled metres. SmoothStep limits peak curvature to the reciprocal of the species turn radius. Speed is bounded by turn rate during the bend. Movement checks each candidate step against static clearance, resident positions and a buffer around the hiker. The fallback in a tight space is a short backing step. Fauna animates the local neck and legs separately from body orientation.

Each generated animal has a gravity-free kinematic Rigidbody and paired solid capsules on the built-in Ignore Raycast layer. The project matrix permits contact with the Default player. This keeps the controller physically blocked while ordinary focus rays and camp validation ignore transient bodies. Animal geometry remains visible on child renderers. Restoring a walk retires old residents before moving the controller.

WildlifePerception maintains a 0–100 awareness score per resident. Sight uses a forward cone, solid physics ray and sampled understory occlusion. Noise events, movement and player proximity contribute independently. Thresholds have a nine-point release margin. Range applies reaction cooldowns, directs alert head tracking and selects species responses. The optional Scene overlay is editor-only. No NavMesh, layer matrix, prefab, fishing or save schema edits are required.

### Wildlife pass 3

Fauna retains the generated body, neck and leg transforms. Leg phases advance in proportion to displacement and blend stance, swing and gait spacing. A terrain slope estimate drives torso pitch and roll. The ears use the existing deer geometry with independent pivots. The loon body dips relative to its validated water-surface root.

FieldActivities samples the bank, vegetation and clearings once and reads optional WildlifePoint and WildlifeHabitat components on startup. A point is reserved only at a valid position or after checking a curved approach and the final stopping point. Interruption or recovery releases it. Ecology controls population and spacing. Normal spawning samples outside the current gaze. Development F7 and F8 bypass habitat preferences but retain terrain, capacity and collision tests.

WildlifeSounds provides per-species clip slots. Footfalls and water reuse the project’s ForestSound synthesis. Loon and squirrel calls can use existing stylized synthesis. Missing specialized vocalizations and feeding clips remain silent. Spoor can use supplied visual prefabs at the existing deer, moose and bear sign sites. Their interaction volumes remain project-owned.

WildlifePhoto measures the changed pixels within a candidate’s projected bounds when its renderers are excluded from a second exposure. Extra renders occur only at shutter time. The largest qualifying visible subject is linked by JPEG ID with day, minute, camera position, distance and frame fraction. Notebook.photographed is independent of ordinary sighting flags. The additive version 4 fields default empty for older walks. No album reindexing is required.

## Milestone 6 | Campaign

Resources/Journey.json is the itinerary. Use unique stable IDs across days for goals, landmarks, caches and entries. A chapter's next number identifies its transition. Empty chapters are previews. Keep day 1 as the active forest until a second scene is available. The story chapter lives in TrekState.journey independently of the legacy walk's day field and WorldDay.

Backpack.Report accepts an event name and optional target. The Journey ledger matches eligible goals at the time of the action. A goal's needs list contains goal IDs. Empty target accepts any subject. All required goals must finish before the next chapter unlocks. Completion emits CompleteChapter with the day number. Use that event for optional follow-up work. New activity verbs require only a producer at the successful action and a matching definition. Entry prerequisites contain entry IDs. The cache and landmark requires fields instead refer to a goal ID. Waypoints are expressed as trail Z and a lateral offset in metres.

StoryCache.prefab owns the interaction trigger. Campaign builds the tin and birches under the temporary wilderness root. The existing map texture is shared with the Maps tab unless a chapter supplies its own Resources texture path. Entry image paths replace printed placeholders. The audio field reserves a future recording reference. Photographs and wildlife stay in Notebook. The six-fragment threshold is a readiness flag only.

Version 4 walk saves gain a schema 1 journey ledger. Older files without that field start with a fresh ledger. Successful narrative changes schedule an atomic checkpoint after the current action settles. Manual saves use north-day01.json, checkpoints use north-checkpoint.json, and both rely on the existing NorthPhotos directory. Batch checks redirect checkpoints under Library.

## Milestone 7 | Touring kayak

The wilderness player creates a single Resources/TouringKayak prefab during Backpack.Setup. The capsule is solid while moored. TouringArt builds the local hull, cockpit and paddle meshes through Trailhead ownership. TouringKayak supplies the seat, eye and landing reach. Replace the meshes at Setup to retain the interaction and physics. The camera faces local +Z. The default hull is four metres long and 0.75 m wide. The shaft runs across local X.

Paddling routes input through the existing Backpack panel gates. Focus checks range and line of sight before boarding. The walking capsule switches off during occupancy. Hiker yields camera control, and the existing sleeves, hands, trousers and boots follow paddle and seat transforms. Landing samples both sides at five longitudinal positions and checks speed, wading limit, bed slope, clearance, sight lines and batched scenery. The boat stays moored where the player leaves it. Backspace scores clear short paths and imparts a push without moving the craft instantly.

Watercraft uses a planar velocity and angular rate with bounded integration steps up to 1/60 s. The stroke phase gates drive. Water-relative drag, lateral damping and speed-sensitive turns determine movement. Each proposed pose checks the hull, head clearance, seven centreline samples, six side samples and batched obstacle footprints. NorthLake has no vertex displacement. WaterBody.Swell uses its travelling phase for a small visual heave and bank, while the waterline constraint fixes physical elevation. Whitewater and capsizing are deferred.

Wilderness → Paddling defaults to 3.6 m/s top speed, 3.8 thrust, 0.72 drag, 56 degrees/s turn rate, 0.15 m draft and wave response 1. Volume and Effects scale audio and the fixed ring/drop pool. The stroke uses ForestSound spray, and flow reuses the lake loop. Assign optional stroke, drip, hull and flow clips to replace or supplement them. Use loopable hull and flow audio. Disable Test Current to remove the generated zone. Add WaterCurrent to a scene object before Play, rotate its local +Z downstream, and set Size, Speed, Feather, Turbulence and Gizmos. Sampled velocities add in overlapping volumes.

Journey.json accepts EnterKayak, LaunchKayak, PaddleMetre, ReachWater, DiscoverShoreline, LandKayak and ExitKayak. Use count for whole metres travelled, including drift. Water landmarks use water=true, offset as world X, z as world Z, radius in metres and their ID as the goal target. Set shoreline=true for DiscoverShoreline. No new Day 1 goals are required.

TrekState.boat adds a compatible version 4 record for position, heading, drift, steering rate, occupancy, look yaw, launch flag and partial metres. The walk's pitch stores vertical look. Missing records start moored. Restore validates the proposed hull and walk against the generated world and repositions the same instance. The controller and collider are restored if checks fail.

## Milestone 8 | Copper Falls practice

RiverProfile on Trailhead defines a training reach in the existing scene. RiverScene builds it on first visit or restore, under Trailhead ownership and outside the original walking area. The original lake geometry and shader stay intact. WaterBody selects local bed, level, depth and swell by position. Watercraft samples the same profile for current, shallow clearance and elevation. BoatState.river selects stronger turn response and a 6.6 m/s absolute cap. The existing low-speed lake policy remains active elsewhere.

Author stations before entering practice. Use increasing world Z, with lateral X offsets relative to Origin X, width in metres, positive depth, upstream elevation before the waterfall drop, signed current in m/s, bearing offset in degrees and turbulence, wave, foam and volume in the 0–1 range. A cubic Hermite curve connects station centres. WaterKind labels the reach for inspection. Numeric fields determine its behaviour, including negative speed for the eddy. The Scene view shows banks, centre depths, current vectors and the carry link with Wilderness selected. This prototype follows increasing Z without hairpins. Keep the channel within the 32 m terrain strip, leave clearance at both moorings and use the supplied layout for automated checks. Course obstacles and scenery are authored for this layout. Rebuild by restarting Play Mode after geometry edits.

NorthRiver receives flow data per vertex independently of colour space. Surface displacement follows RiverProfile.Wave. Streaks use coordinates relative to the curving channel. Obstacle wakes and the plunge pool add foam. Quality controls surface tessellation. Effects scales foam and spray. Cascade builds a separate curtain with Amber, Narrow, Cascade and Terraces profiles. Place its origin at the lip with local +Z downstream. Supply matching pool terrain and a water surface when using Cascade separately. Width, height, flare, speed, tint, hazard, range, volume, spray and impassability are editable before Play. The test route configures one impassable fall. Its spatial roar and the upstream current and rapids use the existing lake loop at different pitches when dedicated clips are absent. Impact falls back to water spray. Optional clips live under River on Wilderness.

F9 exchanges the current shore position and mooring for the practice launch using the existing Restore path. On the river, the original lake boat is data only. The same hull is reused. The player can review the journal and pack, take photos and save. Camping and wildlife remain in the original area. The carry follows a constrained bank path, checking player and hull capsules before advancing. K places only at the lower mooring. Reduce motion selects the level camera reference instead of the deck reference. Debug is development-only.

The additive version 4 fields record home position and mooring, river stage, discovery flags, carry origin and fraction, plus existing kayak motion. Stage 0 is the pool, 1 the lead-in, 2 the take-out, 3 the downstream launch and 4 the final landing. F10 moves to the safe bank for the current stage, using the lower launch for stage 4. It keeps the live inventory, album and journal. Loading north-river.json explicitly rolls the whole walk back to the river snapshot. The manual walk and north-checkpoint.json remain separate.

Journey goal event and target pairs are EnterRiver/training, RiverCheckpoint/upper, CompleteRapids/chute, RiverLanding/portage, BeginPortage/copper, CompletePortage/copper, DiscoverWaterfall/copper, PhotoWaterfall/copper, RiverLanding/end and DownstreamDestination/end. Use ordinary needs, count and optional fields in Journey.json. The training area does not require any new Day 1 goals.

## Milestone 8.1 | Watercraft contact and aimed transfers

The moored kayak has a capsule collider. While occupied, Watercraft integrates a horizontal velocity in steps up to 1/60 s. The query hull sweeps its rounded capsule along each step and checks the final pose against solid geometry, headroom, batched scenery, depth and waterfall bounds. On contact, remove the inward normal component and retain the tangent. Brief contact memory filters repeated inward flow. A blocked bow can deflect laterally. Sustained low progress tests nearby directions for a short recovery impulse, still subject to normal collision checks. Backspace explicitly pushes off and clears the assistance state.

The stroke direction selects a signed water-relative cruise target. The component of the current along the hull contributes to that target, limited against the player's requested direction during powered strokes. Idle drift remains current-driven. Default cruise is 2.95 m/s, reverse 1.82 m/s, adverse-current target 1.1 m/s. Thrust controls how quickly strokes approach that target. Shift increases the target and turning authority. Pivot Boost (0.67) favours low-speed steering, Draw (0.92) adds lateral correction and Assistance (0.85) scales automatic release. Contact and obstruction state are transient and reset on restore.

TouringKayak checks both shaft halves and blades with query capsules. It raises, redirects or tucks the paddle before easing it back. The paddle's child anchors drive mirrored procedural grips with opposed thumbs and wrist-aligned sleeves. Water effects are gated by blade proximity. No player mesh or animation rig replacement is required.

Focus draws one configurable dot independently of the contextual prompt. Aiming at the kayak requires the first centre ray hit in addition to the existing reach and boarding checks. Landing and its prompt share Backpack.Landing.

## Milestone 8.2 | Assisted shore exit

The centre ray uses the default physics mask and ignores triggers. The water is rendered above a collidable bed. Compare the first bed hit to the local water level, accepting up to 8 cm of water at the edge. Search the hit and two rings of eight samples within Landing Search. Require dry footing within 5 mm mesh tolerance, at most 38 degrees or the controller limit, with hull separation, falls exclusion, solid footprint, standing capsule and swept path checks. Ordinary waves only change the camera ray. The first hit still determines intent.

E locks the candidate for a 0.56 second transfer. Keep the hiker controller and hull collider disabled and the boat occupied while suspending powered strokes and current integration. Dampen speed and deck response. Sweep the hull before each short glide and recheck the exit throughout. If blocked, blend back into the seat. Only a completed transfer enables the controller and hull, secures the boat and reports landing. Restore clears the transient transfer. No save fields changed. Seated yaw now permits looking back through 180 degrees in either direction. Direct hull boarding uses Landing Reach horizontally while other pickup distances stay unchanged.
