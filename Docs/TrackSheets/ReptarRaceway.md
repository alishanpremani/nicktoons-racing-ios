# Reptar Raceway — reference and graybox track sheet

Status: **recording-informed HD prototype; route geometry is still provisional**. Updated 2026-11-28.

## Evidence

- The [PlayStation longplay](https://www.youtube.com/watch?v=xmkBaKa75ls&t=183s) labels Reptar Raceway at 03:03; the next course begins at 05:47. A [second PS1 walkthrough](https://www.youtube.com/watch?v=IJewuPVrCEQ&t=112s) labels it at 01:52. A [third PS1 playthrough](https://rumble.com/v6rnoyf-nicktoons-racing-complete-playthrough.html) labels it at 09:46. These are reference intervals for frame-by-frame capture; their indexed descriptions do not expose the individual gameplay frames.
- The [PlayStation instruction manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) confirms a six-racer, three-lap cup format, character roster, and item rules. It says the Darwin coconut launcher sends coconuts forward along the ground; the Jellyfish is the homing item. This distinction matters for the item implementation.
- The [Nicktoons Racing operator manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists Reptar Raceway as the first course in Cup 1. This arcade document supports the course identity, but not PS1 geometry.
- A [PlayStation screenshot gallery](https://www.mobygames.com/game/43073/nicktoons-racing/screenshots/) includes a frame captioned "Reptar raceway" and selection/race frames. The accessible index does not establish where that frame sits along the lap.
- Public PC screenshots show a giant mechanical dinosaur landmark. PC and PS1 course geometry may differ, so this is a landmark lead rather than proof of the PS1 layout.
- A [review made with the PS1 version in DuckStation](https://asphodelgaming.com/nicktoons-racing) explicitly reports that the PC version omits some background detail visible in Reptar Raceway on PS1. Use PC screenshots only as secondary clues, never as the sole reference for PS1 scenery.
- The local `Docs/youtube vids/videoplayback.mp4` contains the complete PS1 longplay at 502×360. Reptar Raceway starts at about 03:00 and the results appear around 05:00. `Screen Recording 2026-11-28 at 1.52.12 PM.mov` is a larger screen capture of the same race; its ad is irrelevant. Both source files are excluded from Git.

## Observed lap sequence from the local recording

| Approximate race time, lap one | Visible section |
|---|---|
| 00:00–00:08 | Sandy start near open blue sea, distant green islands, palm, yellow/blue chevrons, overhead mechanical dinosaur, and ochre cliff. |
| 00:08–00:16 | Stone tower beside cliff and a turn into the dark green underpass. |
| 00:16–00:25 | Dark, mossy tunnel and return to daylight. |
| 00:25–00:41 | Grassy amusement area with tall red and purple ride supports, giant Reptar structures, flags, cliff walls, and chevron barriers before the finish. |

The video shows a first lap of about 41.5 seconds. Its chase camera cannot establish a measured overhead spline, exact width, shortcut geometry, or every pickup position. Scene geometry remains an approximation; the section order and landmark types are sourced from the frames.

The available indexed material does **not** establish a reliable overhead map, exact turn sequence, shortcut, lane width, pickup placement, or lap time. Do not describe the current Unity route as faithful until it is compared with gameplay frames or a direct PS1 capture.

The local files now allow frame extraction. Further work should trace turns from dense frame samples and compare an iPhone lap side by side with the recording.

## Next reference capture for the faithful course

1. Extract dense stills from one complete lap of the local video and record every corner, road transition, branch, and pickup with source timestamps.
2. Cross-check the observations against the second PS1 walkthrough beginning at 01:52. Mark disagreement or obscured sections as unresolved.
3. Build a measured route map from the observed turn order, replace the provisional spline, and verify one iPhone lap side by side with the footage.
4. For a six-racer prototype selection, the PS1 manual confirms a larger roster: Tommy, Angelica, Eliza, Darwin, SpongeBob, Patrick, Stimpy, Ickis, Daggett and Norbert together, Arnold, Helga, and the Mystery Rider. The manual provides names, not sufficient front/side/back artwork or exact kart dimensions. [PS1 character footage](https://www.youtube.com/watch?v=QN6Vm0TR12Q) gives additional reference intervals (Tommy at 00:00, Angelica at 02:19, SpongeBob at 25:28), but frame capture is still needed before drawing faithful kart and driver views.

## Current implementation

`PlayableRaceBootstrap.cs` holds a closed 15-point Catmull–Rom centerline. The editor samples it for road mesh, barriers, center marks, AI waypoints, checkpoints, and pickups. The underlying provisional route is about 341 m long; the HD study scales it 1.65× to roughly 563 m so a lap is closer to the 41.5-second reference. It has 12 ordered checkpoints and three laps. The save ID `reptar_hd_study_v2` keeps its records separate from the previous route.

[View the underlying provisional overhead route](ReptarRacewayProvisional.svg). The current build scales this layout 1.65×; the diagram has not been regenerated. The numbered dots correspond to the editable control points in the Unity editor script.

Control points are a **playability blockout**. They are not measurements from the PS1 game. The first corner, course branches, scenery, and item positions require comparison with reference footage.

Two low-poly landmarks are placed beside the fairground route: a large green robot figure and a carousel shape. The recording supports large Reptar and amusement structures, but these precise shapes and positions are interpretations. They have no colliders and do not change race rules.

The next presentation pass adds a start arch and checkerboard, roadside trees, and corner flags. These are generic provisional dressing for route readability, not evidence of PS1 scenery. They have no colliders.

The current art pass uses a sandy coast, sea and islands, ochre cliff and tower, green tunnel, grassy fairground with tall ride supports, blue/yellow chevrons, palms, and a more detailed giant green figure. These landmarks follow the recording's visual sequence, with clean modern resolution and 4× antialiasing. The source video is low resolution; models and materials are fresh HD prototype art rather than scaled video frames. Exact shapes, route, and pickup placement remain unverified. Five colored boost arrows are provisional; the manual confirms automatic arrows but gives no color-to-strength mapping.

## Calibration checklist

1. Capture at least one clean lap from each PS1 video, including a visible start line and any shortcut detours. Annotate timestamped turns and landmarks.
2. Draw an overhead centerline with approximate proportions and mark required branch/checkpoint order. Replace the provisional control points in `PlayableRaceBootstrap.cs`.
3. Compare the iPhone lap to reference corner cadence and lap duration. Adjust scale and kart handling together.
4. Place blue/red boost tokens, arrows, and gift boxes from verified frames. Keep provisional placements marked until then.
5. Validate the normal route and each shortcut for lap counting, AI pathing, and safe respawn.

**App Store counterpart note:** replace the Reptar identity and course layout with an original theme and route. The spline road builder, checkpoint system, AI route data, and validation process can carry over.
