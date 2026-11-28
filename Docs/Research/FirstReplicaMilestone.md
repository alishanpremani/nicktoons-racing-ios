# First PS1 replica milestone: Reptar Raceway

The next substantial iPhone test should show one recognizable PS1 course and racers, not another generic scenery pass. This is the target for the private prototype. The [track sheet](../TrackSheets/ReptarRaceway.md) records current evidence and remaining route uncertainty; the [power-up](PowerUps.md) and [racer](Racers.md) sheets define the gameplay and art references.

## Deliverable for the next full visual test

1. Capture a complete PS1 Reptar Raceway lap from the [PS1 longplay](https://www.youtube.com/watch?v=xmkBaKa75ls) starting at 03:03, plus the [second PS1 walkthrough](https://www.youtube.com/watch?v=IJewuPVrCEQ) starting at 01:52. Store frame timestamps and a route sketch. The current 15-point course is provisional; replace its centerline and checkpoints only after the turn order is established.
2. Rebuild the course's distinctive surfaces, barriers, giant landmarks, and at least one track-specific set piece from verified frames. Keep route geometry and decoration separate so visual revisions do not break lap logic. Mark any unseen section as an approximation.
3. Replace the anonymous driver spheres with recognizable private-prototype racer art. Start with the chosen player and five visible opponents, using the [PS1 all-character footage](https://www.youtube.com/watch?v=QN6Vm0TR12Q) for front/side/rear reference. Give each a distinct kart silhouette and portrait. A simple racer selection screen should choose the player before Race for Fun or Time Trial.
4. Keep six racers, three laps, boost tokens, item boxes, and the now working hit feedback. AI should collect and use items. Add the manual's colored track boost arrows at positions verified in footage. Any item placement not visible in reference remains labeled provisional.
5. Compare on-device screenshots at the start line, first corner, landmark, and finish against the captured PS1 frames. A phone build passes the milestone when the player can identify the course and selected racer from the chase camera without relying on the menu title.

## Asset work needed

For each art asset, record source video/frame or manual page, creator, file path, and whether it is a reference capture, newly drawn sprite, or new mesh. Reference frames stay in `Docs/References/` and are not used as runtime textures. Runtime sprites, textures, meshes, and sounds go in Unity `Assets/Game/Art/` with matching `.meta` files. The private build may use faithful Nickelodeon likenesses; the [App Store counterpart](../../GAME_DESIGN.md) needs original characters, course layout, props, logos, names, and audio.

## Fidelity gate

The public video chapter labels confirm the course name but do not by themselves prove the overhead route or exact model shapes. Do not call a visual or route PS1 accurate until its source frame and comparison are recorded. If frame capture is unavailable, keep the current course playable and label new art as an approximation.
