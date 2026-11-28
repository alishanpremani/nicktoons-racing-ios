# First playable race

The first playable milestone is a placeholder oval race. It contains one player kart, five AI karts, three laps, ordered checkpoints, standings, touch controls, blue and red boost tokens, item boxes, a coconut projectile, and an on-screen race HUD. It is a systems test, not a faithful Reptar Raceway recreation. The original track, characters, music, and visuals still need reference and content work.

## Build on the iPhone

1. Quit the Unity editor if it is open. Double-click `build_playable.command` in this folder. It creates `prototype/Assets/Scenes/PlayableRace.unity` and exports a new Xcode project to `prototype/Builds/PlayableIOS/` without replacing the earlier blank build.
2. In the Xcode window that opens, select **Unity-iPhone** and **Alishan’s iPhone** at the top. Press **Run (▶)**. Keep the phone unlocked. Developer Mode must be enabled on the phone.
3. In landscape, use **GO**, **◀/▶**, **BRAKE**, **BOOST**, and **ITEM**. Collect blue and red spheres for boost, and pink boxes for the coconut item. The upper HUD shows lap, place, speed, reserve, and held item.

After a successful Unity export, the script commits the new source files and pushes them to the existing private GitHub repository. It skips this step if other changes are already staged.

Unity Play mode also works for quick checks: open `PlayableRace.unity`, press Play, and use **W/A/S/D** or arrow keys, **Space** for boost, and **E/Q** for item.

If Unity or Xcode reports an error, keep the terminal window open and share the last visible error. Unity's export log is in `prototype/Logs/playable-export.log`.

## Scope of this milestone

This is the first end-to-end race loop. Course geometry, AI, vehicle response, touch layout, and frame rate have not yet been validated on the iPhone. The remaining game modes, content, presentation, and fidelity tuning are described in `GAME_DESIGN.md` and `TECHNICAL_PLAN.md`.

**App Store counterpart note:** the placeholder oval, karts, pickups, and coconut item need original names and visual/audio assets. The shared motor, AI, checkpoint, boost, HUD, and save logic can be adapted for an original game. Change the private save key prefix and bundle identifier before any public release.
