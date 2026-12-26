# Phase C | Upper Falls only

## Audit and plan

Day01_Valley_B1 builds 100 collider tiles, a half-metre RGBA habitat atlas and instanced stands with cell streaming, frustum culling and near/far meshes. UpperReach already supplies depth, flow, a continuous curtain and spray. The survey has no world clock. Wilderness owns the playable systems. Leave those, the survey registry, terrain, quality assets and the other seven destinations alone.

1. Archive authoring inputs locally in Builds/BeforePhaseC.zip. Use an independent copy for Unity tests. The historical Medium sample at the entry is 49.6 FPS (20.2 ms), 82 draws, 699–700 MiB editor allocations at 880 × 377. Do not compare that directly with offscreen renders.
2. Capture fixed views before changing the renderer. Reuse survey seeds and placements. Gate new prototypes, painterly materials, light and atmosphere to the existing basin. The old logging yard is in region 3. Demonstrate timber detail with a ruined logging crib beside the Upper Falls trail, leaving the yard intact.
3. Recheck five frames, light studies, route safety and two rebuilds. Stop for review. No weather simulation or rollout.

## Composition opportunities

Keep the arrival road as a lead into the trailhead, open the spur between birch and pine at Upper Falls, frame the winter camp through its collapsed roof, use the old-growth trunks as a narrow corridor, let the launch open onto the bend, reveal the creek drop behind the shelf, layer the island crossings at Lower Falls and silhouette the three birches against the last reach. Only the Upper Falls study is authorized.

## Art controls

Open [the comparison viewer](Previews/FallsReview.html) locally. Drag the divider or choose a lighting study. The high vista is an elevated camera for reviewing the crest, not a new hiking destination. The crib view shows the same stretch of trail before and after construction.

In the valley scene, select Tahquamenon survey. Set Autumn before entering Play. Its colors feed canopy prototypes, timber, ground and water. F3 cycles the six LightKey entries in FallsDirection. The existing basin weight controls sun, grade, fog and material response. The sky material switches at the perimeter and neutral tonemapping switches halfway through the blend on Medium and High. Inspect transitions on foot. The playable Backpack clock in FieldTime remains independent.

The forest uses separate local prototypes in the existing instanced renderer. Folded conifer boughs, branching snags, broken broadleaf clusters, bent grass and reed tips, fern arcs, berry patches and decayed wood share the placement seed. Cell bounds reduce empty scans. Rigid forms share a windless material. Camera distance selects the canopy mesh. Atlas shade, base stamps and cool ambient fill approximate contact and canopy shadows. There are no new shadow maps or screen-space passes. Occlusion baking is unsuitable for this runtime-generated survey.

Terrain uses the original tread, shade, moisture and gravel atlas with slope, height and directional brush marks. Near-water rocks seed a vertex foam mask on the existing flowing sheet. The pool uses view-angle sky tint and a low haze layer. Spray reuses the original particle emitters. Separate lakes, rapids, regional buildings, signage, bridges, docks and the actual rail yard remain outside this demonstration. No new weather, collisions, photo data or missions.

## Reproduction

Use a closed disposable copy of Assets, Packages and ProjectSettings with the exact editor. Run with `-batchmode -force-d3d11 -projectPath <copy> -executeMethod SevenDaysNorth.Editor.FallsReview.Run -logFile <log>`. Allow the method to exit. For the control, use the checkpoint inputs plus FallsReview.cs and its meta. Collect Frames and the FALLS lines before switching versions. Run ValleyChecks.Run and WildernessChecks.Run separately. Never run a second editor on the same project.

The local checkpoint is Builds/BeforePhaseC.zip, SHA-256 `9E2DDB7679A53783C9D8CB1275E2255553F611A0CB3D80086756CAA8C28B6614`. Recover into a separate folder and compare before restoring changes. It contains project sources, settings, packages and documentation. Build caches and user saves are excluded.

## Matched samples

Unity 6000.7.1f1, Direct3D 11, Intel UHD 620, 960 × 540, 60° vertical FOV. Each stationary Medium render had 16 settling frames followed by 48 timed editor updates. Each update submits the visible stands and renders a single offscreen camera. This excludes player input, the HUD and presentation to a display. The render texture does not capture the OnGUI reticle. The original and final logs matched all five camera coordinates. An earlier experiment missed instanced draws and was discarded.

| View | Original FPS | Original ms | Phase C FPS | Phase C ms | Instances before → after | Unity MiB before → after |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Overlook | 29.9 | 33.41 | 58.6 | 17.06 | 2,081 → 2,084 | 555 → 555 |
| Trail | 47.7 | 20.95 | 55.1 | 18.15 | 1,696 → 1,706 | 555 → 555 |
| Bank | 62.2 | 16.08 | 56.6 | 17.67 | 1,532 → 1,533 | 555 → 555 |
| Crib site | 51.7 | 19.34 | 62.9 | 15.89 | 1,893 → 1,906 | 556 → 555 |
| Vista | 61.3 | 16.32 | 63.9 | 15.65 | 1,531 → 1,531 | 557 → 555 |

At the overlook Low submitted 909 instances at 72.8 FPS (13.74 ms) and High submitted 2,285 at 64.0 FPS (15.63 ms). Morning, golden hour, sunset, overcast and night measured 15.64, 13.72, 17.42, 16.75 and 16.15 ms respectively on Medium.

These are short, asynchronous editor samples. Warm-up and system load can dominate the results. The previous study measured 31.71 ms at the overlook. The final bank sample cost 1.59 ms more than the control. Do not infer a general speedup or rank the tiers by FPS. Both UnityStats and the draw counter returned zero in manual batch rendering, so draw calls are unavailable. Instance counts are separate. Memory is total Unity allocation in the editor, rounded down to MiB, excluding untracked and driver memory. Capture Game Stats while walking before approval.
