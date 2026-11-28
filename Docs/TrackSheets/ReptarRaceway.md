# Reptar Raceway — reference and graybox track sheet

Status: **provisional route, not a verified PS1 replica**. Updated 2026-11-28.

## Evidence

- The [PlayStation longplay](https://www.youtube.com/watch?v=xmkBaKa75ls&t=183s) labels Reptar Raceway at 03:03; the next course begins at 05:47. A [second PS1 walkthrough](https://www.youtube.com/watch?v=IJewuPVrCEQ&t=112s) labels it at 01:52. A [third PS1 playthrough](https://rumble.com/v6rnoyf-nicktoons-racing-complete-playthrough.html) labels it at 09:46. These are reference intervals for frame-by-frame capture; their indexed descriptions do not expose the individual gameplay frames.
- The [PlayStation instruction manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) confirms a six-racer, three-lap cup format, character roster, and item rules. It says the Darwin coconut launcher sends coconuts forward along the ground; the Jellyfish is the homing item. This distinction matters for the item implementation.
- The [Nicktoons Racing operator manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists Reptar Raceway as the first course in Cup 1. This arcade document supports the course identity, but not PS1 geometry.
- A [PlayStation screenshot gallery](https://www.mobygames.com/game/43073/nicktoons-racing/screenshots/) includes a frame captioned "Reptar raceway" and selection/race frames. The accessible index does not establish where that frame sits along the lap.
- Public PC screenshots show a giant mechanical dinosaur landmark. PC and PS1 course geometry may differ, so this is a landmark lead rather than proof of the PS1 layout.

The available indexed material does **not** establish a reliable overhead map, exact turn sequence, shortcut, lane width, pickup placement, or lap time. Do not describe the current Unity route as faithful until it is compared with gameplay frames or a direct PS1 capture.

## Next reference capture for the faithful course

1. Capture a clean lap from 03:03–05:47 of the linked PS1 longplay and record the start line, every corner in order, ramps/branching routes, road surface changes, background objects, and each item/boost placement. Use stills at visible transitions with source timestamps.
2. Cross-check the same observations against the second PS1 walkthrough beginning at 01:52. Mark any disagreement or obscured section as unresolved, rather than interpolating it as fact.
3. Build a route map from the observed order of turns and landmarks, then replace the current spline and place PS1-inspired scenery. Verify by driving one lap side by side with footage.
4. For a six-racer prototype selection, the PS1 manual confirms a larger roster: Tommy, Angelica, Eliza, Darwin, SpongeBob, Patrick, Stimpy, Ickis, Daggett and Norbert together, Arnold, Helga, and the Mystery Rider. The manual provides names, not sufficient front/side/back artwork or exact kart dimensions. [PS1 character footage](https://www.youtube.com/watch?v=QN6Vm0TR12Q) gives additional reference intervals (Tommy at 00:00, Angelica at 02:19, SpongeBob at 25:28), but frame capture is still needed before drawing faithful kart and driver views.

## Current implementation

`PlayableRaceBootstrap.cs` holds a closed 15-point Catmull–Rom centerline. The editor samples it for road mesh, barriers, center marks, AI waypoints, checkpoints, and pickups. The provisional route is about 341 m long. Sampled centerline and both road edges have no self-intersections; its minimum curve radius is about 9 m, above the 7 m road half-width. It has 12 ordered checkpoints and three laps. The save ID `reptar_provisional_v1` keeps its records separate from the previous oval.

[View the provisional overhead route](ReptarRacewayProvisional.svg). The numbered dots correspond to the editable control points in the Unity editor script.

Control points are a **playability blockout**. They are not measurements from the PS1 game. The first corner, course branches, scenery, and item positions require comparison with reference footage.

Two low-poly landmarks are placed inside the loop as visual placeholders: a large green robot figure and a carousel shape. Their existence is suggested by public descriptions, but their precise appearance and positions have not been verified from PS1 footage. They have no colliders and do not change race rules.

The next presentation pass adds a start arch and checkerboard, roadside trees, and corner flags. These are generic provisional dressing for route readability, not evidence of PS1 scenery. They have no colliders.

## Calibration checklist

1. Capture at least one clean lap from each PS1 video, including a visible start line and any shortcut detours. Annotate timestamped turns and landmarks.
2. Draw an overhead centerline with approximate proportions and mark required branch/checkpoint order. Replace the provisional control points in `PlayableRaceBootstrap.cs`.
3. Compare the iPhone lap to reference corner cadence and lap duration. Adjust scale and kart handling together.
4. Place blue/red boost tokens, arrows, and gift boxes from verified frames. Keep provisional placements marked until then.
5. Validate the normal route and each shortcut for lap counting, AI pathing, and safe respawn.

**App Store counterpart note:** replace the Reptar identity and course layout with an original theme and route. The spline road builder, checkpoint system, AI route data, and validation process can carry over.
