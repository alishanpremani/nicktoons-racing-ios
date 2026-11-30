# Rancid Raceway — playable Cup 1 study

## Evidence and limits

- Primary visual reference: local PS1 longplay, `Docs/youtube vids/videoplayback.mp4`, approximately 09:30–12:00. The [public chaptered longplay](https://www.youtube.com/watch?v=xmkBaKa75ls) starts Rancid Raceway at 09:36; the [manufacturer's arcade manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists the course. The footage shows a standing start outdoors, a black-and-white checker line, dense green treeline, pale industrial corridors, a striped magenta canopy, dark factory passages, saturated green and magenta lighting, black chevron signs, and a return outdoors.
- The recording is a chase camera with cuts across laps. It does **not** provide a reliable overhead route. `RancidCoursePoints` is a distinct provisional closed spline, not a traced PS1 layout. Its location order and color rhythm are study approximations. Do not describe geometry as measured or exact.

## Playable implementation

- Scene: `Assets/Scenes/RancidRaceway.unity`; race ID: `rancid_raceway_hd_study_v1`.
- Three laps, 12 checkpoint gates, six physical racers, 13 selectable art identities, shared item rows, boost pickups, boost arrows, reverse view, and the current race HUD and controls.
- Surface sequence: worn asphalt at the outdoor opening, pale warehouse floor through factory corridors, vivid neon interior section, then outdoor asphalt. Road remains a single collider and all scenic factory pieces have colliders removed, avoiding misleading visual obstructions.
- Scene silhouettes: wooded start/return, blue steel and concrete factory walls and roof, alternating neon strips, dark direction boards with yellow chevrons.
- Current 16 control points and placement of scenery are provisional. Next fidelity pass: capture a complete lap into ordered landmark frames, map left/right turns and tunnel entrances, then redraw the spline and relocate item rows.

## App Store counterpart

Replace the Rancid Raceway name and Nickelodeon/Rugrats-specific setting with an original industrial fairground course. Retain the gameplay loop and broad outdoor-to-factory visual contrast, while redesigning distinctive signs, buildings, and decorative motifs from original concept art. No PS1 textures, audio, or geometry are imported into this scene.
