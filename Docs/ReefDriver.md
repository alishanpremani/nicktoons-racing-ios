# Driver art pass

The original SpongeBob_WIP.blend contains a single sculpted body. Preserve it as input. From prototype, run the following with Blender 5.3.1 to regenerate ReefDriver.blend and Assets/Game/Art/ReefDriver.fbx.

    /Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec SpongeBob_WIP.blend --python-exit-code 1 -P sculpt_driver.py

The script rebuilds from the input and overwrites both outputs. Save hand edits separately. Unity assigns materials by FBX slot name and adds animated arms. The skin uses the supplied [ambientCG Sponge 001](https://ambientcg.com/view?id=Sponge001) color and normal maps. The [Meshy candidate](https://www.meshy.ai/posts/019b7eb4-cb21-7167-acb5-0bd510a48e90) was not used.

RacerVisualFactory constructs the driver and roadster for racer 0 and a fitted star figure for racer 1. Patrick and the roadster cache their meshes in Generated. Bump their asset versions when changing the mesh formulas. Run RacerArtPreviewExport.ExportFresh for front and rear stills. The existing saved scenes retain their previous art until regeneration. Check arm and wheel motion, mobile frame time and menu lighting on the next device build. Facial expressions are static.

For a public counterpart, retain the generation and shading techniques and substitute original driver designs.
