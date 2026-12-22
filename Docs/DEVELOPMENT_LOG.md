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
