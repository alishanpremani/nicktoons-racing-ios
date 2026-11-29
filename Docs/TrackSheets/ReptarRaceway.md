# Reptar Raceway — reference and graybox track sheet

Status: **recording-informed HD prototype; route geometry is still provisional**. Updated 2026-11-29.

## Evidence

- The [PlayStation longplay](https://www.youtube.com/watch?v=xmkBaKa75ls&t=183s) labels Reptar Raceway at 03:03; the next course begins at 05:47. A [second PS1 walkthrough](https://www.youtube.com/watch?v=IJewuPVrCEQ&t=112s) labels it at 01:52. A [third PS1 playthrough](https://rumble.com/v6rnoyf-nicktoons-racing-complete-playthrough.html) labels it at 09:46. These are reference intervals for frame-by-frame capture; their indexed descriptions do not expose the individual gameplay frames.
- The [PlayStation instruction manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) confirms a six-racer, three-lap cup format, character roster, and item rules. It says the Darwin coconut launcher sends coconuts forward along the ground; the Jellyfish is the homing item. This distinction matters for the item implementation.
- The [Nicktoons Racing operator manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists Reptar Raceway as the first course in Cup 1. This arcade document supports the course identity, but not PS1 geometry.
- A [PlayStation screenshot gallery](https://www.mobygames.com/game/43073/nicktoons-racing/screenshots/) includes a frame captioned "Reptar raceway" and selection/race frames. The accessible index does not establish where that frame sits along the lap.
- Public PC screenshots show a giant mechanical dinosaur landmark. PC and PS1 course geometry may differ, so this is a landmark lead rather than proof of the PS1 layout.
- A [review made with the PS1 version in DuckStation](https://asphodelgaming.com/nicktoons-racing) explicitly reports that the PC version omits some background detail visible in Reptar Raceway on PS1. Use PC screenshots only as secondary clues, never as the sole reference for PS1 scenery.
- The local `Docs/youtube vids/videoplayback.mp4` contains the complete PS1 longplay at 502×360. Reptar Raceway starts at about 03:00 and the results appear around 05:00. `Screen Recording 2026-11-28 at 1.52.12 PM.mov` is a larger screen capture of the same race; its ad is irrelevant. Both source files are excluded from Git.

## Lap trace from the complete local recording

The race begins at approximately 03:07 in `videoplayback.mp4`. The HUD reports a first-lap time of **00:41:53** and later laps of **00:34:75** and **00:38:56**. Times below are the on-screen race clock on lap one, not frame-accurate video offsets. The second and third laps repeat the same landmark order despite different racing lines, weapons, and flashes.

| Race clock | Observed landmark and course transition | Turn cue and confidence |
|---|---|---|
| 00:00–00:05 | Broad sandy start/finish at the coast. Blue sea and green islands sit to the **left**; tall ochre cliff rises to the **right**. A flying orange dinosaur or ride prop hangs over the road. Blue/yellow chevron barriers and a palm line the coast. Three gift boxes span the road shortly after the line. | Coast straight rises and bends gently; exact radius unresolved. |
| 00:05–00:14 | Ochre cliff continues on the right; stone castle tower with dark doorway appears ahead/right. The driver passes into a wide sandy area between tower and cliff. | The approach appears to bend left around the tower, then aim right toward the green opening; camera/weapon effects obscure part of the line. |
| 00:14–00:21 | Road enters a dark green covered tunnel. Visible details: green posts and roof, layered dark walls, hanging pale lamps, rounded moss/boulder forms, brown inset props, and a **longitudinal line of cyan diamond pickups**. The surface is very dark green. | Definite rightward entrance at about 00:14–00:15; interior contains a bend but its full shape is unresolved. |
| 00:21–00:27 | Tunnel exits onto a short sandy uphill section, then a grassy corridor beside a long brown fence with pointed green trim. Giant green Reptar legs/feet straddle or flank the route; pale claws are prominent close to the camera. | Exit aims right/uphill; next section reads mostly straight. |
| 00:27–00:34 | Open grassy fairground. Tall tapered purple/magenta ride tower, small tan hut, wall-mounted yellow lamp, star sign, and blue/yellow chevron blocks appear. | Course bends around ride supports; one strong change of direction is clear, but exact left/right centerline through the broad grass is uncertain. |
| 00:34–00:39 | Large **red pirate-ship swing** with angled red legs and suspended green-red ship dominates the view. Chevron barrier wraps its base, and ocean reappears behind it. | Driver wraps around the ride toward the coast; footage supports a broad turn, not a measured hairpin radius. |
| 00:39–00:41.5 | Red flags and palm beside the blue sea, then sandy start/finish and the overhead flying prop again. | Coastal return into the line; no branch or shortcut is confirmed. |

The track is an open, broad racing area in several places, especially by the tower and rides. The video does **not** establish a precise overhead spline, lane width, legal path boundary, exact pickup coordinates, or a shortcut. Do not claim the present route geometry is a PS1 copy until a top-down trace or side-by-side lap comparison supports it.

### Frame-by-frame course correction, 2026-11-28

I sampled the local 502×360 PS1 video once per second over the first lap (about 03:07–03:49 in the file). The in-game clock is easier to compare across footage, so the cues below use that clock. The chase camera and wide off-road racing areas prevent a measured overhead map; left/right calls are only made where successive frames show a clear landmark change.

| Clock | High-confidence visual and route cue | Geometry implication for the HD build |
|---|---|---|
| 00:00–00:05 | The checker line crosses **open tan sand**. Saturated blue sea, green islands, white cloud shapes, a palm, and blue/yellow chevrons are on the left. Ochre cliff fills the right. A large orange flying dinosaur/ride crosses overhead. The gift-box row spans three lateral positions around 00:04. | Wide coastal sand with a sea-side rail only; no center dashes or continuous cliff-side rail. Sea edge sweeps away toward an opening. |
| 00:05–00:14 | A gray twin-spired castle/tower with a tall dark door grows ahead. At about 00:11–00:12 the tower is close on the right of the view, while by 00:14 it is left of the kart. Ochre cliff remains on the right and the sea is still visible left. The kart passes through the gap between castle and cliff. | Broad sandy apron before a tighter castle/cliff gap; castle belongs on the **left of the tunnel approach**, cliff on the right. Give the tower a dark inset door and spires, not merely a flat pillar. |
| 00:14–00:21 | The kart turns **right** into a green-framed tunnel beside the cliff, not through the gray castle door. Inside: dark mottled green floor, rounded green banks along the walls, brown/green trim beams, pale hanging lamps, and large orange-brown inset forms. Cyan faceted diamonds make a longitudinal line, mostly toward the center-left of the driver's view. Bright exit appears to the right by 00:20–00:21. | Make a clearly enclosed, multi-second interval with dark but readable material contrast; place the pickups along its length. Exit turns right onto sand. |
| 00:21–00:27 | Short sandy incline leaves the tunnel with a tall dark wall on the left. A pointed-top brown fence follows the grassy outside edge. Three gold/red gift boxes span the route around 00:23. Huge green legs straddle the route near 00:25, with four pale lavender/white claws on each foot. | Transition from sand to broad grass. Put the feet above/around the route, not a small single figure beside it. Fence and legs are more legible than a painted road edge. |
| 00:27–00:34 | Open green fairground, tan hut, square yellow wall lamp, star sign, and tall tapered purple/magenta ride supports. The kart passes between supports toward visible sea; grass has no obvious road paving or lane marks. | Widen the drivable grass and break any continuous wall/road-strip silhouette. Keep supports far enough apart for six racers and place the purple landmark before the pirate ship. |
| 00:34–00:40 | Red pirate-ship swing sits ahead with two red A-frame supports and a suspended green/red hull. Blue/yellow chevrons curve around the left of its base. Sea is behind it. The kart threads the supports; then a red flag and palm appear on the left and a brown pillar on the right. | Large pirate-ship silhouette and a local chevron corner, followed by an open coastal return to the checker line. |

The most important mismatch in the 19:49 iPhone screenshot is the road treatment: the prototype reads as a narrow, pale, continuously walled road with white dashed centerlines. PS1 footage reads as a broad open sandy/grass course. Continuous barriers should be replaced by **section-specific** chevrons at the sea drop and ride corners; cliff, castle, tunnel, fence, and ride structures define the other boundaries. The HD build should preserve the PS1 section palette (deep blue water, ochre cliff, gray castle, dark teal tunnel, green grass, purple supports, red pirate ship) while using cleaner geometry and lighting. These are visual corrections, not claims of exact PS1 measurements.

### HD implementation guidance from the trace

1. Preserve the visible order: coastal start → cliff/tower → green tunnel → fenced grass and giant feet → purple ride → red pirate-ship swing → coastal flags/finish. This order is more reliable than inferred turn direction.
2. Show saturated blue water immediately beyond the coastal chevron barrier in the chase camera, with a narrow sand shore and layered green island silhouettes on the horizon. The 2026-11-28 iPhone screenshot shows a broad pale or white void instead. The current ground plane covers the sea surface near the track; use a route-following coastline or a separate sea-side terrain/ocean mesh that is visibly above the ground outside the barrier without covering the road.
3. Give the tunnel visible posts, layered green rock, hanging lamps, and a dark but readable floor. The recording shows a distinct enclosed interval; avoid one flat rectangular roof with an even material.
4. Place a large green dinosaur's **two feet around the road** in the grassy corridor. A separate flying orange dinosaur/ride prop belongs over the coastal start. The existing single figure at the fairground should not serve as both landmarks.
5. Build the tall purple tower and red swinging ship as separate readable silhouettes, with the latter near the turn back toward the ocean. Use the PS1 framing and colors as reference, but model them with crisp geometry and lighting for iPhone resolution.

## Remaining reference work for the faithful course

1. Cross-check the second-by-second local trace against the second PS1 walkthrough beginning at 01:52. Mark disagreement or obscured sections as unresolved.
2. Build a measured route map if overhead or repeatable steering footage becomes available; replace the provisional spline and verify one iPhone lap side by side with the PS1 footage.
3. For a six-racer prototype selection, the PS1 manual confirms a larger roster: Tommy, Angelica, Eliza, Darwin, SpongeBob, Patrick, Stimpy, Ickis, Daggett and Norbert together, Arnold, Helga, and the Mystery Rider. The manual provides names, not sufficient front/side/back artwork or exact kart dimensions. [PS1 character footage](https://www.youtube.com/watch?v=QN6Vm0TR12Q) gives additional reference intervals (Tommy at 00:00, Angelica at 02:19, SpongeBob at 25:28), but frame capture is still needed before drawing faithful kart and driver views.

## Current implementation

`PlayableRaceBootstrap.cs` holds a closed 15-point Catmull–Rom centerline. The editor samples it for the road mesh, boundary colliders, AI waypoints, checkpoints, and pickups. The HD study scales the provisional route 1.65× toward the recording's 41.5-second first lap. It has 12 ordered checkpoints and three laps. The new export uses save ID `reptar_hd_study_v3` to keep results separate from the previous route; it has not yet been tested on iPhone.

[View the earlier provisional overhead route](ReptarRacewayProvisional.svg). The new source adjusts some coast points and retains the 1.65× scale; this diagram has not been regenerated and should not be used as a precise v3 map.

Control points are a **playability blockout**. They are not measurements from the PS1 game. The first corner, course branches, scenery, and item positions require comparison with reference footage.

The v3 source removes the generic start arch and center dashes, widens the driving area, adds open grass beyond the road mesh, and confines visible chevrons to coast and ride hazards. Hidden boundaries sit by the cliff/tunnel or farther into the open fairground. Checkpoint triggers cover the full drivable corridor. The castle base remains on sand.

The next visual pass extends distant water behind the castle while moving its near shoreline outward around the tower base. Separate pale cloud clusters sit over the green sea islands. The giant feet now have four pale claws each; the grassy fairground has a yellow star sign and a yellow lamp face on the tan hut. These additions follow visible first-lap cues from the local recording. The spline, checkpoint order, and boundary colliders stay at the tested v3 positions because the chase-camera recording does not support a measured replacement route.

New landmarks follow the observed order: sea and islands beside the sandy start, ochre stratified cliff on the right, gray castle on the left of the approach, dark green portal tunnel with lamps and banks, fenced grass and giant feet, purple ride supports, then the red pirate-ship swing and coastal return. The materials and geometry are fresh HD prototype art. Exact shapes, route, and pickup positions remain unverified, and the five colored boost arrows are provisional because the manual gives no color-to-strength mapping.

## Calibration checklist

1. Capture at least one clean lap from each PS1 video, including a visible start line and any shortcut detours. Annotate timestamped turns and landmarks.
2. Draw an overhead centerline with approximate proportions and mark required branch/checkpoint order. Replace the provisional control points in `PlayableRaceBootstrap.cs`.
3. Compare the iPhone lap to reference corner cadence and lap duration. Adjust scale and kart handling together.
4. Place blue/red boost tokens, arrows, and gift boxes from verified frames. Keep provisional placements marked until then.
5. Validate the normal route and each shortcut for lap counting, AI pathing, and safe respawn.

**App Store counterpart note:** replace the Reptar identity and course layout with an original theme and route. The spline road builder, checkpoint system, AI route data, and validation process can carry over.
