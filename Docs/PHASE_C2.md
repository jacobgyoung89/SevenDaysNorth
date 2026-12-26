# Phase C.2 | East bank timber settlement

## Audit and plan

The approved Upper Falls visuals remain local. The B16 map and ValleySurvey.json show the old camp west of the river. The survey uses generated terrain, a survey-only hiker, named reservations and a map baked from routes. Its positions are never stored in the Wilderness saves. River Launch is a reservation here. Actual boating, current, docking and saves belong to Day01_Wilderness.

Use the relatively broad east shoulder near (320, −406) for the mill street. At the two crossings the channel is about 62 and 76 m across. Cross at −512 and −280, away from the drop at −698 and the launch at −220. Keep the riverbed open, grade only the approaches, rail bed and building pads and reconnect the western footpath at both ends. Reclaim the western clearing and retain its hiking circuit.

Build the frame kit and bridges first, then the machinery, rail and wharf, furnished rooms, inspection points, weathering, sound and framed views. Test bidirectional capsule walks, bridge clearance, room access, regeneration, gameplay regression and matched renders. Stop here for review before wider art changes or story work.

Recovery archive `Builds/BeforePhaseC2.zip` contains Assets, Packages, ProjectSettings, Docs, README and AGENTS. SHA-256 `1385A4D00AA14D94C685BAF70028319912D9B5E476EB6678BF17002E8FE1BC9F`. Extract to a separate directory for comparison or recovery.

## Review

[Compare maps and browse the photographs](Previews/MillReview.html) · [Walking checklist](TESTING_CHECKLIST.md) · [Approved Upper Falls benchmark](PHASE_C.md)

Use Day01_Valley_B1 alone. Select the Loop view in the gallery to compare the western camp with the relocated works. The maps use the survey JSON, including the sampled channel, numbered sites and route vertices. In Play, M uses the same survey over terrain contours. F2 shows the stakes. The original B1.6 screenshots and SVG are historical comparisons.

| Walk | Direction from Upper Falls | Landmarks |
| --- | --- | --- |
| Shared approach | From 2 go northwest to (−109, −610) and turn northeast | Split at (34, −512) |
| Western bypass | Follow the amber trail north along the west shoulder | Rejoin at (214, −280) and continue to 5 |
| Eastern works | Cross the southern truss, turn north through the yard, cross the rail trestle west | Join the same last stretch to 5 |
| Forest detour | Keep west at (−109, −610) | Former clearing, Miller loop and 4 |

The full west trail from the first fork to 5 measures 579.6 m. The mill branch between the two bridge junctions measures 621.8 m. Optional lanes add about 302 m. Exploration time depends on stops. A 10–15 minute visit is a design target.

## Construction

The river feeds a log boom and roller haul below the mill. Inside, a carriage runs past the circular saw to a roller table and stacked boards. The boiler, piston rods, flywheels, overhead shaft and belts occupy the opposite side of the aisle. The dry yard has a crane, flatcar, siding, two switch stands, two service sheds and a rail connection to the trestle. The forge sits near the yard, while the sleeping and dining rooms are farther north. The desk tally, boots, lever bank and lunch tin support short E inspections. They establish no named resident or cause for the closure.

TimberKit builds local-space joinery, wheels, ironwork and furnishings. Hall dimensions drive footings, walls, roof, floor and clearances. All components live under the survey generator. Distance groups replace each shell with a silhouette, and the environment tier changes detail range. Combined meshes share the rigid paint material. The atlas and projected window light approximate shade without extra real-time lights. Local mono water and eave loops use filtered noise and source attenuation. No external assets or paid services.

## Scope and limitations

The western camp and old rail geometry are gone. The former camp site ID and its related reservations moved east. No runtime Wilderness save coordinates are remapped. The campaign, story gates, weather, full regional art rollout and B2 remain separate. The log landing is a walkable work wharf. There is no survey docking prompt or playable river. Machines, ladder, service gallery and railcar are static. Collision is simplified around major objects. Small set dressing is visual. Window light is an approximation and does not follow the sun geometrically. Inspect door clearances, distant swaps, stair lips, sound levels and any remaining intersections on foot. The settlement is fictional and historically inspired.

## Repeating the checks

Use a closed isolated project with Unity 6000.7.1f1, `-batchmode -force-d3d11` and one `-executeMethod` at a time. Run `SevenDaysNorth.Editor.ValleyChecks.Run`, `SevenDaysNorth.Editor.FallsReview.Settlement` and `SevenDaysNorth.Editor.WildernessChecks.Run`. Let each method exit. The capture method writes MillFrames, followed by two short scripted walks. The survey scene and gameplay scene remain separate.


## Validation

Unity 6000.7.1f1 with Direct3D 11, Intel UHD 620 and the installed URP and Input System. Compiler checks passed with the existing Range.cs UAC0009 warning. The final isolated project matched all 266 Assets files. The generator took 9.295 seconds initially and 7.018 and 7.480 seconds on two rebuilds. The automated survey checks passed 74 unique sites, eight grounded region jumps and 30 paths totalling 10,954 m. Both new routes and their four connecting lanes also passed in reverse. The survey retained the authored sibling, 100 terrain collider tiles, one hiker, one settlement and the Upper Falls crib.

The capsule went up the entrance steps, into the centre aisle and back out at the mill, bunkhouse, dining hall, office and forge. The sliding panels start open. Hands-on operation, sound balance, off-path exploration and full visits remain untested. The first tests caught two side lanes intersecting the freight equipment. The final lanes go around the platform. The bridge markers now use deck height and the wharf apron collider matches its surface.

The editor test mounted a temporary WaterBody over each real terrain collider and applied an isolated downstream WaterCurrent at 0.65 m/s. The production Watercraft solver traversed 18 m each way at both crossings without blocking or grounding. Separate clearance sweeps tested the centre and offsets of ±3 m. This validates bridge passage in controlled conditions. It does not simulate the full valley river, island traffic or docking at the work wharf.

Both SVGs parsed successfully. The gallery script selected each of the 28 image paths and both survey layers in a local logic check. The full survey data used for the map matched the runtime JSON. No additional screenshot was present beside the brief, so the audit used Docs/Previews/B16Map.png and the registry.


## Performance on the UHD 620

The [complete table](Previews/MillSamples.csv) covers 28 manual camera renders in the graphics-enabled batch editor on Medium at 960 × 540. Each view settled for 16 frames and ran for 48 timed frames. The original Phase C overlook is the matched location and facing. The other rows are new viewpoints. The manual draw counters returned zero, so their draw counts are unavailable. Instances are reported separately.

| Camera | FPS | ms/frame | Unity allocated MiB | Visible instances |
| --- | ---: | ---: | ---: | ---: |
| Approved Phase C overlook | 58.6 | 17.06 | 555 | 2,084 |
| C.2 same overlook | 52.0 | 19.22 | 575 | 2,084 |
| Southern approach | 63.8 | 15.68 | 576 | 1,181 |
| Sawmill exterior | 70.1 | 14.27 | 576 | 855 |
| Mill aisle | 74.2 | 13.48 | 576 | 876 |
| Saw close-up | 63.5 | 15.75 | 577 | 910 |
| Freight yard | 76.4 | 13.08 | 578 | 1,292 |
| Work wharf | 68.4 | 14.61 | 578 | 806 |
| Bunkhouse interior | 57.4 | 17.43 | 578 | 1,028 |
| Trestle | 83.9 | 11.92 | 579 | 911 |
| Western bypass | 61.9 | 16.16 | 579 | 1,542 |
| Golden hour mill | 53.9 | 18.54 | 581 | 855 |

The matched overlook took 2.16 ms longer and reported 20 MiB more allocated in this run. This is whole-editor allocation, excluding driver memory. Camera captures add allocations as the run progresses. Earlier rates varied substantially, so the comparison does not isolate the hardware cost of the settlement.

### Scripted Play Mode movement

After the stills, the harness re-enabled the normal hiker, camera and survey updates. It moved the controller toward the mill from 3, with 16 settling frames followed by 96 measured camera completions at each size. The output went to a render texture. Both walks ended at (316.22, 23.52, −404.30) without recovery.

| Medium | FPS | ms/frame | Last frame draws |
| --- | ---: | ---: | ---: |
| 960 × 540 | 69.0 | 14.49 | 44 |
| 1280 × 720 | 55.8 | 17.93 | 44 |

These are scripted batch Play Mode samples. There was no standalone build, hands-on session or extended traversal measurement. Check flicker, canopy gaps, indoor navigation and normal Game view performance on the target machine. A foreground bough partially frames the bunkhouse sign. The last stills use the corrected rail curve, exposed freight deck and depth-tested signs.


WildernessChecks passed separately on the same isolated project, including Low, Medium and High regeneration, first-person actions, kayak targeting, steering, drift, current, landing, river checkpoints, hazard and portage, inventory, photo metadata, cooking, camp, sleep and legacy migration. No personal photographs were used for the gallery. F2 retains the survey label “Equipment shed” for the forge approach.
