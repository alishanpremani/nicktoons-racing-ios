# Dam Prix — second PS1 course reference

Status: direct visual notes from the local 502×360 PS1 longplay, `Docs/youtube vids/videoplayback.mp4`, approximately 05:40–09:20. The [PS1 longplay chapter list](https://www.youtube.com/watch?v=xmkBaKa75ls) places Dam Prix at 05:47. Route dimensions and exact pickup coordinates remain unmeasured.

| Recording time | Visible course cue |
| --- | --- |
| 05:40 | Loading card identifies **Dam Prix**. |
| 05:45–06:17 | Checkered start on gray asphalt. Yellow ochre mounds, orange trees, dense dark conifer backdrop, blue-edged roadside, and a bend toward a dark rock opening. |
| 06:25–06:57 | Dark passage and curved asphalt beside yellow banks. A wide sandy open area appears after the tunnel. |
| 07:05–07:33 | Blue water and large purple/brown timber or rock structure form an enclosed interior section; gift boxes sit above or near the water route. |
| 07:41–08:09 | The route returns to yellow banks, roadside trees, gray asphalt, and the blue-edged barrier. |
| 08:17–09:13 | Later laps repeat the open road, water passage, and conifer-lined return. |

The recording shows repeated lap landmarks, but it does not provide a top-down map. The initial Unity course should use a clearly labeled provisional spline, preserve this landmark order, and be checked on iPhone before any claim of exact PS1 geometry.

## Unity course study

`PlayableRaceBootstrap.cs` generates a second scene, `Assets/Scenes/DamPrix.unity`, from a separate sixteen-point closed spline. The iOS export includes both tracks, and the launch menu switches between them. Dam Prix keeps the shared six-kart race, thirteen selectable visual identities, ordered checkpoints, boost tokens/arrows, item rows, AI, and three laps.

Its gray asphalt start has a checkerboard and yellow center dashes. Ochre banks, dark pines, orange trees, roadside huts, and blue/white barriers lead to a timber and purple cavern section with blue water channels. These are newly made high-definition prototype approximations of the observed palette and landmark order. The exact spline, widths, barrier positions, hut placement, and pickup locations remain provisional because the chase-camera video cannot establish a measured overhead map.

On-device QA should drive a complete three-lap race, verify all checkpoint crossings, inspect whether the road stays visible through the cave, and check that scenery and barriers do not trap AI racers. Capture start, road, cave, and finish screenshots for direct comparison with the local video.

The first phone recording (`user feedback/screenshots/ScreenRecording_11-29-2026 18-06-01_1.mov`) shows orange decorative bank slabs extending into the cave roadway; those slabs had no colliders. The scenery builder now omits banks across the cave and its approaches and places the remaining banks farther from the route. A sampled 1,024-point clearance check finds no remaining bank centers close enough for their 9×9 m footprint to reach the road. A separate geometry check found inverted quads in the sharp provisional S-bend, so four spline points were smoothed; the 256-segment road mesh now has no inverted or degenerate quads. These changes still need an iPhone visual check.

**App Store counterpart note:** replace the Dam Prix name, recognizable Angry Beavers setting, route, props, and visual identity with an original course for a public game. The shared track builder, checkpoints, pickups, and race rules can remain.

## Copper Falls art revision

The eight-kart course now passes through autumn groves, a timber spillway with cascades, and a mill village. The skyline, kerbs, forests, mill and trusses are decorative. The mill wheel rotates at 16 degrees per second. A Unity shader animates falling water and foam. Check the approach to the arch, spillway clearance, and frame time on device. Public counterpart art direction can use the original mill village and mountain landscape with a new route and identity.

Run TrackArtPreviewExport.ExportDamFresh in Unity to refresh the scene, eight chase stills and temporary comparison data in prototype/Logs. Run Blender in background mode with -P prototype/render_dam.py to render the same waypoint 56 in Cycles. The comparison approximates diffuse materials and uses separate sky and sunlight settings. The offline lighting is not baked into the game.

## Blender art sources for build 2d4842a

Use Blender for future scenery and pickup modeling, then inspect the imported results in Unity. From prototype, use Blender in background mode with -P and one of the following scripts.

- mill_art.py exports the waterwheel FBX, cedar and shingle textures.
- valley_sky.py renders the panoramic sky.
- Assets/Game/Art/Grove/grow.py creates the tree library with baked shading.
- Assets/Game/Art/Falls/spillway.py exports cascade geometry.
- weapon_art.py exports Ribbon, Pulse and Cargo plus a studio comparison. Pulse is the current default on all tracks. DamChoices.png is a review-only substitution after the playable scene is saved.

The current passes use baked tree shading and a rendered sky with real-time sunlight. Full-scene indirect lighting from the earlier Cycles comparison is not baked into Unity. Device launch succeeded. Check frame time, animated water and wheel, and pickup readability in motion.
