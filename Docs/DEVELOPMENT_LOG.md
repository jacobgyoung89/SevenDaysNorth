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
