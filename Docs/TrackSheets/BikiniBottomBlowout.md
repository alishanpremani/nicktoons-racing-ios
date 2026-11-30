# Bikini Bottom Blowout — playable Cup 1 study

## Evidence and limits

- Primary visual reference: local PS1 longplay, `Docs/youtube vids/videoplayback.mp4`, approximately 12:30–15:30. The [public chaptered longplay](https://www.youtube.com/watch?v=xmkBaKa75ls) starts Bikini Bottom Blowout at 12:50; the [manufacturer's arcade manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists the course. The loading screen reads “Bikini Bottom Blowout.” Visible gameplay shows a sand and kelp starting area, gray road, bright cyan underwater sky, a deep blue cave, fencing and turn chevrons, colorful small buildings, a wooden bridge, and coral/sea plants.
- The chase camera does **not** reveal an exact overhead map. `BikiniCoursePoints` is an original provisional closed spline matching the observed scene types, not a 1:1 geometry reconstruction. Mark turns and landmark positions as provisional until a full lap can be mapped frame by frame.

## Playable implementation

- Scene: `Assets/Scenes/BikiniBottomBlowout.unity`; race ID: `bikini_bottom_blowout_hd_study_v1`.
- Three laps, 12 checkpoint gates, six physical racers, 13 selectable art identities, shared item rows, boost pickups, boost arrows, reverse view, and the current race HUD and controls.
- Surface sequence: blue-gray seabed road, dark cave floor, road through town, short plank bridge section, and open seabed road. Scenery has no colliders; the continuous road mesh carries collision.
- Scene silhouettes: distant cyan seabed, sand dunes and stalk-like kelp, purple/pink coral, dark cave walls and overhead panels, wooden bridge planks and rails, small blue/red dome houses.
- Current 16 control points and prop placement are provisional. Next fidelity pass: index footage by lap and mark each cave, bridge, and village transition against a turn-by-turn route diagram before changing the spline.

## App Store counterpart

Rename the course and replace Bikini Bottom and SpongeBob-specific world design with an original underwater town. Use original building silhouettes and signage; retain only generic underwater and bridge racing concepts. No PS1 textures, audio, or geometry are imported into this scene.
