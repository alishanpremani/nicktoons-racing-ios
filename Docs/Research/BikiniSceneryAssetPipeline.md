# Bikini Bottom scenery: next asset pass

## Target

Match the PS1 course's readable shapes and sequence at chase-camera speed, with cleaner materials and silhouettes at iPhone resolution. “Realistic like the game” means a convincing stylized underwater town, not photographic lighting or physically realistic buildings. Use `Docs/youtube vids/videoplayback.mp4` for ordering and the supplied town screenshot for the last bend. The video does not reveal a complete overhead map, so route measurements remain approximate.

`Docs/Art/Concepts/BikiniSceneryConcept_v1.png` is an original AI-generated *target mood image* for the town bend. It was generated on 2026-12-01 from a text prompt describing the video and supplied screenshot. It is not a screenshot of the Unity build, a copied game frame, or a model/texture imported into the game. The road, landmarks, and palette in the PNG are a visual brief for later editable 3D assets.

`Docs/Art/Concepts/BikiniWholeCourseConcept_v1.png` is an original AI-generated whole-course concept from the same date. It illustrates the intended bridge, fence, cave, open seabed, arch, and town in a single high-angle image. Its loop shape and extra background buildings were invented by the image model; it is **not** an overhead capture of the playable Unity spline or an exact PS1 map. Use the track sheet and source spline for actual placement.

`Docs/Art/Concepts/BikiniCurrentRouteFromSource.png` is a historical top-down schematic rendered from the 16 `BikiniCoursePoints` using the former Catmull–Rom equation and 20 m road width. The playable source now uses a smoother spline and a 28 m road, so this PNG is no longer an exact depiction of the active route. Bridge, cave, fence, green seabed, arch, and town markers still explain the intended landmark order; the image does not show 3D scenery or a phone camera view.

## Map work, in priority order

1. **Course sequence and turn cues.** Index the lap by start line and note each visible bridge, cave, violet arch, fence, green verge, and town transition. Place these in the same order around the current playable route. Preserve the spline, checkpoint order, and drivable width until route mapping is reliable.
2. **Road profile.** Replace the uniform ribbon look with segment-specific dark gray pavement, pale sand shoulders, plank crossings, and cave floor. Make the edges irregular but keep every scenic edge outside the drivable collider. Reduce repeated lane dashes and continuous high guardrails where the reference has open sand.
3. **Large silhouettes.** The cave should read as an enclosing blue mass with a visible mouth and darker interior; the violet arch should frame a view through it; the town should be a group of asymmetrical, rounded buildings at varied depths. These shapes matter more than small facade details.
4. **Bridge and fence.** Build the bridge as a short layered deck with cross planks and posts/rope seen from the kart, rather than a color change on the same road. Make the timber fence tall enough to be visible and break its rhythm with gaps and uneven posts.
5. **Underwater depth.** Use layered cyan/teal distance color, soft fog, seabed mounds, sparse kelp clumps, and coral clusters. Avoid a flat horizon and equally spaced props. Check silhouettes against the video at three points in the lap.
6. **Surface finish.** Author broad painted color shapes, low-frequency wear, soft gradients, window/door recesses, and restrained outlines. Tune brightness and shadow so the road remains legible on the iPhone. Fine noise or 4K maps will not solve the silhouette gap.

## Model workflow

Use **Meshy 7.1 Image to 3D** for a few large, isolated landmarks when two to four consistent views or original concept drawings are available. Its multi-view mode can use up to four views. Use **Meshy T2.5 Smart Topology** for repeatable, lower-polygon props such as coral clusters, fence posts, and small buildings. Both are cloud services; the model should generate one object at a time, not an entire drivable course. Meshy documents a 100–30,000 triangle target for T2.5. Start around 1,000–4,000 triangles for small roadside props and 5,000–12,000 for large landmarks, then measure device performance and simplify as needed. These are project targets, not guarantees from the model.

For private study, use a paid **Private** generation setting before uploading reference imagery. Meshy's free-plan output is CC BY 4.0, and Tripo says its free-plan models are public; neither free tier is a good default for a private licensed-reference prototype. Keep the reference video and raw screenshots in the untracked user-feedback/research area, and record provenance of each generated original asset. A single screenshot can only constrain visible surfaces; inspect and correct the hidden side in a mesh editor.

Import reviewed FBX or GLB into Unity under `Assets/Game/Art/Models/Bikini/`. Keep the course road, checkpoints, and collision hand-authored. Make scenery meshes non-colliding or give only intentional off-road props simple proxy colliders. Set each model's pivot at ground contact, keep scales consistent with the existing road width, use a limited material palette, and share 512–1024 px atlases where practical. Export a phone frame from the same turn as the source reference and compare: road bend, kart size, arch opening, blue landmark height, red tower depth, and visible horizon.

Blender is the practical mesh editor for cleanup, retopology, pivots, and UV fixes, but it is not currently installed on this Mac. No AI model can infer the exact track route or safe collision geometry from the chase footage. The route and collision must be built and tested in Unity.

## Asset queue

| Asset | Key read in chase view | First pass |
| --- | --- | --- |
| Violet arch | Large uneven opening; visible kelp and town through it | One authored mesh with an asymmetrical silhouette |
| Blue civic building | Broad upper shoulder, layered portholes, deep blue planes | One generated draft, manually corrected and reduced |
| Red tower and base | Tall warm tower on cooler gray base, recessed door | Separate tower, base, and door meshes |
| Deep cave | Wide mouth, dark interior, varied blue rock edges | Modular authored walls/roof, not one generated blob |
| Bridge | Crossing planks, deck edge, posts and rope | Modular authored pieces on the road spline |
| Coral/kelp set | Varied clumps, sizes, and color grouping | 4–6 reusable low-poly meshes |
| Background town | Layered rounded structures at varied depth | Shared silhouette meshes, low-detail materials |

**App Store counterpart:** replace course-specific Bikini Bottom forms, names, character references, and any PS1-style town landmarks with original underwater architecture. Keep the modular scenery pipeline, performance budgets, road/collision separation, and comparison workflow.

## Tool references checked December 2026

- [Meshy Image to 3D documentation](https://docs.meshy.ai/en/webapp/image-to-3d) — Meshy 7.1 multi-view, T2.5 Smart Topology, target triangle counts, and Private versus CC BY 4.0 generation setting.
- [Meshy model guide](https://docs.meshy.ai/en/api/models) — recommended geometry/texture model pairings for game props and multi-image reconstruction.
- [Tripo Image to 3D documentation](https://www.tripo3d.ai/features/image-to-3d-model) — cloud workflow and public/free versus private/subscriber model visibility.
