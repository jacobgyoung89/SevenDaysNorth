# Trailhead architecture
Unity 6000.7.1f1, URP 17.7.0 and Input System 6.7.0. Source lives under Assets/SevenDaysNorth. Editor code is isolated by Unity's Editor folder.

BuildTrailhead checks the scene and existing camera and light, creates or reuses a Trailhead component, sets scene fog and sun and selects the owner. Save the scene to keep the recipe. Leave its transform at identity. Keep custom objects outside Wilderness (temporary). That subtree, its meshes and shared material are disposable and excluded from saves. ExecuteAlways reconstructs them on enable. Rebuilding replaces only this owned subtree. The menu reapplies lighting. Keep the original camera tagged MainCamera and the light named Directional Light.

Trailhead.StartDay handles starting Play directly in Day01, including a fallback when the recipe has not been saved. It parents the camera to a capsule at the southern trailhead. Hiker reads keyboard and mouse directly without changing InputSystem_Actions. Movement uses CharacterController.Move, grounded downward pressure, a clearance cast on standing and optional distance-driven bob. Sensitivity is degrees per mouse delta unit. Focus checks the center ray up to 3.5 m. Put IInspectable on a collider or parent to expose a prompt and E response. TrailSign demonstrates this.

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
