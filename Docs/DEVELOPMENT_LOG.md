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
