# First playable race

The first playable milestone started as a placeholder oval race. The current build generates a provisional curved course from editable spline points. It contains a mode menu, Race for Fun with five AI karts, and a solo Time Trial. Both modes use three laps, ordered checkpoints, touch controls, boost tokens, pause, and local records. Race for Fun also has coconut and shield item boxes. The shield now displays three rotating cyan rings around the kart while active. It is a systems test; the route is **not yet a verified Reptar Raceway replica**. See [Reptar Raceway track sheet](Docs/TrackSheets/ReptarRaceway.md) for the evidence and calibration work.

## Build on the iPhone

1. Quit the Unity editor if it is open. Double-click `build_playable.command` in this folder. It creates `prototype/Assets/Scenes/PlayableRace.unity` and exports a new Xcode project to `prototype/Builds/PlayableIOS/` without replacing the earlier blank build.
2. In the Xcode window that opens, select **Unity-iPhone** and **Alishan’s iPhone** at the top. Press **Run (▶)**. Keep the phone unlocked. Developer Mode must be enabled on the phone.
3. Choose **RACE FOR FUN** or **TIME TRIAL**. In landscape, the kart accelerates automatically. Use **◀/▶** to steer, hold **BRAKE/REVERSE** to slow and then reverse, and tap **BOOST**, **ITEM** (Race for Fun), or **PAUSE** when needed. Collect blue and red spheres for boost. Race for Fun has pink boxes for coconut projectiles and cyan boxes for a four-second shield. Time Trial has no AI or attack items and saves best lap and total time. The upper HUD shows race progress, speed, and reserve.

After a successful Unity export, the script commits the new source files and pushes them to the existing private GitHub repository. It skips this step if other changes are already staged.

Unity Play mode also works for quick checks: open `PlayableRace.unity`, press Play, and use **A/D** or left/right arrows to steer, **S** or down arrow for brake/reverse, **Space** for boost, and **E/Q** for item.

If Unity or Xcode reports an error, keep the terminal window open and share the last visible error. Unity's export log is in `prototype/Logs/playable-export.log`.

## Scope of this milestone

This is the first end-to-end race loop. On the first iPhone 17 run (2026-11-28), the course and HUD rendered, but GO did not move the player and AI karts moved vertically. The next source revision freezes the flat-track vertical axis, removes AI teleport recovery, adds a second touch-input path and visible input diagnostics, and gives karts simple wheel/body visuals. These fixes still need a device run. The remaining game modes, content, presentation, and fidelity tuning are described in `GAME_DESIGN.md` and `TECHNICAL_PLAN.md`.

The second iPhone run confirmed that GO works, the new kart visuals appear, and AI racers move around the course. The player kart appeared to steer right without input. The following revision makes steering read live touches only, clears collision-induced yaw spin, and displays the steering value in the debug HUD. This steering fix still needs a device run.

The third iPhone run reached first place and completed three laps in 40.9 seconds, validating the basic race loop and steering. The next revision enables automatic acceleration, makes brake/reverse override it, hides controls on the results screen, and gives the results screen a readable layout and a race-again button.

**App Store counterpart note:** the placeholder oval, karts, pickups, and coconut item need original names and visual/audio assets. The shared motor, AI, checkpoint, boost, HUD, and save logic can be adapted for an original game. Change the private save key prefix and bundle identifier before any public release.

The new menu and Time Trial rules can carry into an original counterpart, with original game branding, track names, and item art. The cyan shield rings are a temporary effect; a public game should use its own visual language and item presentation.

The next build adds a visible start arch, checkerboard, trees, and corner flags to make the provisional route easier to read. These props are blockout scenery and will need an original art pass for the public counterpart.

It also makes coconut projectiles fly level and steer gently toward a racer ahead. A hit slows that racer and produces orange sparks; a shielded hit produces cyan sparks. The HUD now shows a live lap timer, lap split notices, and three split times on the results screen. These behaviors are provisional tuning for phone testing. The public counterpart can reuse the systems with original item identity, effects, and course art.

For this phone run, try one coconut with an AI kart ahead: the HUD should briefly say **HIT!** and the target should slow with orange sparks. A shielded target should show **BLOCKED** and cyan sparks. Finish a race to check all three lap splits. Also check that the start arch and roadside scenery appear without blocking the road.

The next source revision makes AI racers steer toward available item boxes and use coconuts or shields. It also corrects coconuts to roll straight ahead, as the PS1 manual describes, and gives the shield its documented top-speed bonus (a provisional 1.18× value). These changes compile but have not yet had a phone test. The detailed [power-up](Docs/Research/PowerUps.md) and [racer](Docs/Research/Racers.md) sheets, plus the [first replica milestone](Docs/Research/FirstReplicaMilestone.md), guide the next art and track pass.

The following art pass uses the complete local PS1 video as a section reference. It adds a sandy coast with sea and islands, ochre cliff and tower, dark green tunnel, grassy fairground, tall ride supports, a large green figure, chevrons, palms, and automatic boost arrows. It lengthens the provisional lap toward the video's roughly 41.5-second first lap. The iPhone scene uses clean Unity geometry and 4× antialiasing, so it aims for a sharper image than the source video. The exact route and prop shapes are still approximations.

Six private-prototype racer and kart blockouts are now generated: SpongeBob, Patrick, Tommy, Angelica, Darwin, and CatDog. The mode menu allows choosing one before racing; racer physics and item behavior remain shared. These low-poly likenesses are a first on-device readability pass, not extracted PS1 sprites or verified replicas. The full PS1 recording is available locally for further comparison. The public counterpart needs wholly original racer identities and vehicle art.

## Next integrated phone build

The next source milestone adds visual kart animation (wheel spin and turn, driver lean, boost, hit, item use, finish), a hold-to-look-behind button above the left steering controls, Bubble, homing Jellyfish, and rear Talcum Powder alongside Coconut and Fish Egg shield. AI racers choose when to use the new attacks. Five lateral rows of three gold/red gift boxes draw from a provisional rank-aware item pool. Cyan and red faceted boost diamonds replace the plain spheres; a tunnel line follows the local PS1 recording. The HUD and touch controls are being reduced so the road remains visible.

For the next device test, select at least two different racers, drive one complete three-lap race, hold and release **LOOK BACK**, collect boxes from separate rows, fire each available attack, and confirm that shielded targets show **BLOCKED** while unshielded hits show **HIT**. Check that the tunnel, green Reptar legs, amusement rides, and coastal water are visible in order. Report any traffic jams, camera clipping, or unreachable pickups with a screenshot or short recording.

**App Store counterpart note:** the public build needs original racer animation, course landmarks, package artwork, item fiction, icon shapes, names, and audio. The animation controller, item state logic, rank-aware distribution, rows of pickups, camera control, and compact HUD are reusable after an original art and balance pass.

## Source prepared after the first integrated phone test

The 2026-11-28 iPhone test of commit `42a0480` reported no gameplay issues. The next source revision now includes:

- A separate **▼ FIRE BACK** button beneath the paired left/right steering arrows. Hold it first, then tap **ITEM** to fire Coconut or Bubble backward. LOOK BACK remains a separate camera button; Powder already drops behind the kart, Jellyfish stays forward-targeted, and Shield stays self-targeted. The PS1 manual describes Coconut and Bubble as forward-fired, so rear fire is a requested prototype addition rather than verified original behavior.
- Larger exhaust flares, side streaks, kart pitch/lift, and driver lean tied to actual reserve or track-pad boost. Subtle speed-sensitive kart/driver vibration adds running motion without moving physics or camera.
- Different driver gestures and release effects for Coconut, Bubble, Jellyfish, Powder, and Shield, including a rear-facing gesture for backward Coconut/Bubble shots. The visual cue begins when the item spawns. Item-specific audio remains for a later pass.
- A PS1-reference course revision: broader open sand and grass, no center dashes, a gray twin-spired castle by the ochre cliff, more enclosed dark green tunnel, giant legs, purple ride supports, red pirate ship, and revised coast boundaries. Checkpoints now cover the wider drivable apron. The precise overhead route remains unverified by the low-resolution chase-camera footage.

The Unity runtime and editor C# assemblies compile with Unity 6000.3.7f1 Roslyn. A normal Terminal run of `./build_playable.command` generated the scene, exported the iOS Xcode project, and pushed commit `9b98622`. The iPhone test is still pending. Test the new button with Coconut and Bubble, drive a full three-lap race using the open grass, and check boost/firing/running motion and the castle-to-tunnel-to-rides sequence.

**App Store counterpart note:** rear-aim controls and animation systems can carry over. Replace every licensed item identity, racer likeness, course landmark, and associated art/audio for a public counterpart.

## Race presentation pass in progress

The next integrated scene has a pulsing three-count start, a brief finish reveal before results, clearer race records and lap splits, and synthesized countdown, boost, item, hit, shield, lap, and finish sounds. A short original procedural music loop runs in the menu and race and pauses with the game. The HUD shows newly added item kinds by their data names, so each weapon remains identifiable as the item pool grows. These sounds are newly generated by code rather than copied from the PS1 game; their balance and loudness need an iPhone speaker check.

**App Store counterpart note:** the procedural audio and presentation code can be reused with original game branding and item names. The private Nicktoons title and any future licensed voice or music references must be replaced or licensed for a public build.

## Integrated two-track and full-item source revision

The current source adds **Dam Prix** as a second selectable track with its own provisional spline, asphalt, ochre banks, trees, timber cave, and water passages. Reptar Raceway gains coastal clouds and water, larger giant-foot claws, a fairground sign, and a hut lamp. Both tracks retain six physical racing karts, ordered checkpoints, three laps, pickups, and separate local records. The menu offers thirteen selectable racer visuals; the extra seven identities are inactive art donors until chosen for the player kart. The Mystery Rider visual is a black-car approximation because the available source does not show a verified reveal.

The gift-box pool now includes the thirteen manual item families. Newly added families cover the Crouton area attack, Trashcan/Gritty Litter/Goooze rear hazards, Totem item steal, Camera Flash, Stumpy global spin, and Time Machine warp. AI uses the new items. All durations, targeting, and rank probabilities are provisional. The HUD adds a reduced-flash effect and status timers, item release visuals distinguish the new weapons, and original synthesized music and cues accompany countdown, pickups, hits, laps, and finish.

**Next iPhone test:** choose one of the new racers and drive three laps on each track. Confirm the Dam Prix cave and water are visible without obscuring the road, AI racers complete laps, and all three gift boxes in each row can be collected. Use several item families, including a rear hazard, global attack, and Time Machine; note any item that appears to do nothing. Check countdown, finish result, music/cue volume, and whether long racer names fit the menu. A screenshot of any blocked road, misplaced art, or unreadable HUD will guide the next pass.

The Unity runtime and editor C# assemblies compile with Unity 6000.3.7f1 Roslyn, and `git diff --check` passes. The normal Terminal Unity export must generate `DamPrix.unity`, new `.meta` files, and the iOS Xcode project before this revision can be considered device verified. `./build_playable.command` performs that export and commits/pushes the source milestone after success.

**App Store counterpart note:** replace all Nickelodeon racer identities, both course themes and routes, and item names/models/effects with an original roster and two original courses. The common race, track-building, item, AI, selection, audio, and UI code can support that counterpart.

## Home navigation

The pause overlay offers **RESUME**, **RESTART RACE**, and **HOME**. The results screen offers **RACE AGAIN** and **HOME**. HOME restores normal game time and loads the shared main menu on Reptar Raceway, even when the player leaves Dam Prix. The selected racer remains saved; local race records remain intact. This is a navigation change and uses the same menu in the public counterpart after its branding is replaced.

## Dam Prix road and boost-arrow correction

The first Dam Prix phone recording shows noncolliding orange bank slabs jutting into the cave road. Banks are now omitted in and near the cave; remaining banks are farther from the road. The cave approach also uses a smoother provisional route through four middle control points, eliminating inverted road-mesh quads in a geometry check. The five track boost chevrons are turned 180 degrees so their visible tips point along the driving direction on both tracks. Their trigger volumes and speed effects are unchanged. Check the cave approach and one arrow from the chase camera in the next iPhone run.

## Totem Magic activation correction

Totem Magic previously did nothing and remained in the item slot if no opponent within 40 m held a stealable item. Pressing ITEM now always activates it: the Totem steals the nearest active unshielded opponent's held item anywhere on the track, or is consumed with a **NO ITEM TO STEAL** notice and a visible effect if none exists. A successful steal replaces the Totem label with the stolen item. The manual confirms only the steal effect; search range and failed-use consumption are provisional playability rules. For the next phone check, use Totem once while another racer holds an item and once when no racer does.

## Cup 1 progression and the next four-track build

The main menu now offers Cup 1 on Easy, Medium, or Hard. It races Reptar Raceway, Dam Prix, Rancid Raceway, and Bikini Bottom Blowout in that order. Six racers score 10/7/5/3/1/0 by finishing position. Results show the running points table and a **NEXT RACE** button. Completed race points, current race, difficulty, track unlock count, and qualification remain saved locally when the app closes. **HOME** during an unfinished race returns to the menu with **RESUME CUP 1**; HOME from a result offers **NEXT CUP RACE**. Restarting a race does not award it twice. Easy, Medium, and Hard currently scale AI target speed to 90%, 100%, and 110% of baseline. At the final result the player qualifies at overall top three on Easy, top two on Medium, or first on Hard. Ties use wins, then the latest race place, then stable racer slot order until a PS1 tie rule is verified.

For QA, the free-race track carousel currently exposes all four courses even before the saved Cup unlock count reaches four. The Cup unlock count records progress and the eventual public progression menu can enforce the gates after all four courses have been checked on a phone. AI order after the player's finish is ranked from live track progress at that moment; this is a temporary scoring approximation and should be replaced by final AI finishes before balancing Cup difficulty.

**Next phone test:** Start Cup 1 on Easy, finish one race, verify that the six points rows sum to 26 and the player's row matches the race result. Tap **NEXT RACE**, confirm the new course loads, then use **HOME** mid-race and **RESUME CUP 1** to check saved progress. Inspect jump/slide, held rear hazards, and both new tracks during the same run.

**App Store counterpart note:** the four Nicktoons course identities, route likenesses, racer likenesses, Cup name, and any themed awards need original replacements. The saved points table, difficulty thresholds, race transition code, and local progress system can be reused after balance and rights review.

## Trashcan release and wrong-way warning

The first four-track iPhone test found that a held Trashcan preview could vanish on finger-up while Trashcan remained in the item slot. Item release is now processed before race-state cancellation. Once a rear hazard preview has started, finger-up places it and consumes the item even if the finish gate changes race state on that frame. Pausing still cancels the preview and retains the item. The HUD briefly names a placed hazard, so a screenshot can confirm the release event. Verify Trashcan, Powder, and Goooze in the next phone run: hold ITEM to show the rear preview, release to leave a stationary hazard, and confirm ITEM becomes empty.

The HUD now shows **WRONG WAY** after the player travels against the local checkpoint direction for more than 1.35 seconds above 3 m/s. It clears after the player resumes the course direction. A brief spin, low-speed turn, or collision recovery should not trigger the warning.

**App Store counterpart note:** use original trap identities and art in the public game. The input release logic and direction warning can carry over, with public UI styling and course calibration.

## Compact touch controls

ITEM, BRAKE/REVERSE, and BOOST now use smaller right-side hit areas with newly generated diamond, brake-bar, and chevron icons. The game generates these icons locally rather than importing PS1 artwork. ITEM tracks the finger that pressed it: sliding off the control or using another finger does not end a held rear hazard; finger-up places it. A touch cancellation also places it while the race is live, so iOS gesture changes do not silently retain the item. Pausing cancels the preview. Every driving control glows yellow while held. Menu, pause, and result buttons use the same yellow pressed state.

**App Store counterpart note:** the procedural control icon concepts and input feedback can be reused, with a fresh visual treatment matched to the original public game.

### Verification status for this source revision

- Unity runtime and editor C# assemblies compiled, and `git diff --check` passed. A normal Terminal Unity export succeeded; the source was committed in `6f3a85a` and the following source update in `b809bfe`.
- The next iPhone feedback reported that Trashcan and some other items were only deploying through FIRE BACK, while the desired regular FIRE behavior was still missing. The player also reported that the scene remained too blocky. These reports drive the next integrated source steps below.
- The exact cause of the earlier disappearing Trashcan preview is not proven. The prior fix handled a finish-state change and tracked the pressing finger through lift, drift, and cancellation. The new button and item-action pass must be checked on the phone.

### Requested next integrated source steps

- Arrange four right-side controls as a PlayStation face-button diamond: triangle for Jump/Slide, circle for Boost, cross for Fire, and square for Brake/Reverse. Draw circular button bases, keep comfortable touch targets, and rename ITEM to FIRE in control text while keeping item-slot HUD wording.
- Make FIRE BACK deploy the held item directly. Coconut and Bubble fire backward; inherently rear-placed hazards drop behind the kart; forward-only or self-targeted items retain their defined behavior with a clear cue.
- Widen LOOK BACK so its touch target spans the paired left/right steering controls.
- Add a compact top-left track trace map with a distinct player marker and shared opponent marker style, updating positions during racing.
- Improve the course and kart presentation toward the PS1 reference using higher-detail geometry, materials, lighting, and recognizable landmarks while keeping new art original to this private study. Track shapes and silhouettes remain provisional until compared with better views of the PS1 courses.
- Run one integrated Unity export, then test controls, map, item release, wrong-way warning, and visual readability on the iPhone before committing and pushing the version.

### Source pass completed, pending iPhone test

- The right controls are circular buttons in a face-button diamond: △ Jump/Slide, ○ Boost, × FIRE, and □ Brake/Reverse. × FIRE uses any held item. Rear traps show a preview while × is held and place on release. The expanded LOOK BACK hit area spans both steering arrows.
- FIRE BACK acts immediately, and only for Coconut, Bubble, Powder, Trashcan, Gritty Litter, and Goooze. It is dimmed for other items. The separate button is intended to remove the need to press FIRE and FIRE BACK together.
- The top-left map traces the current course with a yellow player diamond and pink opponent dots. It also appears during Time Trial with only the player marker.
- Original generated sand and asphalt textures, rounded kart body pieces, molded fenders/cowls, and revised lighting, fog, and scenery shapes reduce the flat blockout appearance. The art remains a study; a phone screenshot should determine which silhouettes and landmarks still need the next pass.
- Next action: export from normal Terminal, run on iPhone, and check all four face controls, direct FIRE BACK eligibility, three rear trap releases, map readability, wrong-way warning, and visual changes before this source revision is considered playable.

**App Store counterpart note:** replace the PS1-style face symbol treatment, licensed racer and track identities, and any source-specific landmark silhouettes with original public-game art. The control mapping logic, minimap, generated generic surface textures, and material pipeline can be adapted after original visual direction is chosen.

## PS1 screenshot-guided town and HUD pass

The iPhone test of `e51defe` was reported as working overall. The player asked to remove the face-button symbol labels and to make the art look much closer to the PS1 game. The supplied PS1 screenshot matches Bikini Bottom Blowout near the end of lap 2 at about 15:00 in the local longplay. [The town art study](Docs/Research/BikiniTownArtPass.md) records the frame, its limits, and the source changes.

- The four round right-side controls keep their diamond arrangement and yellow touch feedback, but now show only **JUMP/SLIDE**, **FIRE**, **BRAKE/REVERSE**, and **BOOST** text. FIRE BACK shows text without a down-arrow symbol.
- The last Bikini town bend gains a violet arch and kelp, a large blue porthole building, a tall red tower on a gray base, and layered blue/purple skyline forms. The road edge gains low rounded sand banks and shallow wear marks. All large props stay beyond the road collider.
- Stimpy's chase kart gains a low blue rear deck, yellow rear rail, silver fins, fuller red back and arms, and white hands at the wheel. Other drivers missing arms gain a steering pose. These are visual meshes; shared driving physics is unchanged.
- The follow camera is lower and closer, with a narrower field of view, so kart and landmarks should occupy more of the phone frame. The top race HUD uses warm outlined Time, place, and Lap typography with thinner secondary information to echo the PS1 screenshot while preserving the mobile minimap and controls.
- A new original blue facade texture is in `prototype/Assets/Game/Art/Textures/UnderseaTownBlueAlbedo_v1.png`. Its provenance is in [GeneratedTextures.md](Docs/Art/GeneratedTextures.md). No PS1 screenshot pixels are used as runtime art.

**Next phone test:** select Stimpy, drive the final town bend in Bikini Bottom Blowout, and capture a screenshot near the finish on lap 2. Check landmark order, road clearance, kart readability, camera clipping, HUD legibility, and texture seams. This source pass still needs Unity export and iPhone verification before committing the iteration.

**App Store counterpart note:** replace the Bikini Bottom setting, town landmark identity, Stimpy likeness, and PS1-like HUD art with a distinct original world, roster, and visual language. The camera framing, material system, and presentation code can carry over after adaptation.

## Finish-place reactions

At the final finish line, the race director snapshots the player's placing before showing results. In ranked races, 1st–3rd places show a longer podium reveal while the driver leans back, sways, and lifts with six small gold sparkles around the kart. Places 4th–6th show a quieter result reveal while the driver slumps forward and three blue drops fall beside the kart. The visual animation does not move the Rigidbody or change race timing. The pose continues behind the results panel until the player chooses the next action. Time Trial has a neutral finish because it has no ranked opponents.

For the next phone check, finish one ranked race in the top three and another in fourth or lower. Check that the correct pose and reveal appear once, that the place shown matches the results table, and that the camera keeps both the kart and effect in frame. The generated effect shapes and timing are provisional; they still need on-device art tuning.

**App Store counterpart note:** the rank-based reaction state machine is reusable with original racers. The celebratory pose, disappointed pose, effects, and finish typography should be redesigned around the public game's own characters and art direction.

## Bikini Bottom second scenery pass

The local longplay was sampled across a complete lap. The playable course now places a short wooden crossing after the line, a dark overhang, an uneven tall reed fence, the larger blue cave, open pale/green seabed, and the violet arch/town near the finish in that order. Road colors and low sand/stone edges changed with the sections. The bridge gained overlapping cross planks and posts; cave roof panels became overlapping rock vaults. The course spline, checkpoints, race rules, and the other three tracks remain as before. See [the track sheet](Docs/TrackSheets/BikiniBottomBlowout.md) for time references and [the scenery asset plan](Docs/Research/BikiniSceneryAssetPipeline.md) for the next modeling pass.

Two PNGs in `Docs/Art/Concepts/` show a town-bend mood image and a whole-course art concept. They are generated visual targets, not Unity screenshots or exact maps. They are not imported into the runtime. The current scene still uses many Unity primitive meshes; dedicated sculpted models and painted materials are the next large fidelity step.

The source passes runtime and editor C# compilation, and a static clearance review found no new scenery crossing the 10 m half-width road. **Next phone check:** build with `./build_playable.command`, enter Bikini Bottom Blowout, verify the bridge/cave/fence/town order, look for visually solid objects outside the road that feel pass-through, and check whether the extra scenery affects frame rate or creates harsh shadows. A screenshot at the bridge, cave mouth, and town bend will guide the modeled-asset pass. The latest scene and Xcode export are generated by that script; these source changes have not yet had a device test.

**App Store counterpart note:** replace the identifiable Bikini Bottom world and landmark shapes with an original underwater course before public release. The scenery placement approach, segment materials, clearance checks, and model pipeline can be adapted for that counterpart.

## Immediate FIRE and smoother kart motion

The first phone run of the second Bikini scenery pass succeeded, but the player reported that the game remained very blocky and that the trashcan sometimes vanished on release while staying in the item slot. The item path still waited for a finger-up event after showing a held trap preview. This version removes the held-preview path: FIRE places powder, trashcan, gritty litter, and Goooze directly on the press frame, and the item slot clears only after a trap is created. FIRE BACK places only its eligible items. The player should see the trap remain behind the kart without holding a button.

The kart art now eases toward steering and boost poses, separates a small wheel/suspension motion from the chassis, compresses briefly on landing, and reduces repetitive body vibration. The Rigidbody, speed, collisions, and race outcomes do not use those visual offsets. Bikini cave rocks, coral, and sand berms now share a lightweight asymmetric sculpted mesh; the cave/coral materials use a new original painted stone albedo. This improves repeated sphere silhouettes and flat materials, but the racers and much of the scenery are still primitive-based. A major leap toward the PS1 art requires authored, rigged character/kart meshes and modeled landmark assets, as described in [the asset plan](Docs/Research/BikiniSceneryAssetPipeline.md).

**Next phone check:** collect and fire a trashcan with normal FIRE; confirm it appears immediately behind the kart, remains after release, and the slot becomes EMPTY. Repeat with FIRE BACK and with powder/Goooze. Drive a turn, boost, jump, and land to assess whether the kart motion looks smoother without twitching. In Bikini Bottom Blowout, check the cave and violet arch for shading seams, unexpected holes, or heavy frame-rate drops.

**App Store counterpart note:** direct-press item use and visual smoothing can carry into an original game; replace licensed item identities, character art, and Bikini-specific course shapes before public release.

## Wrong-way, boost, and control-label cleanup

The iPhone screenshots from 2026-12-01 show `BRAKE/REVERSE` and `BOOST` breaking the last letters onto extra lines, and the player reports a wrong-way warning while reversing with the kart still pointed forward. The wrong-way detector now compares the kart's **heading** with the local route direction; reverse velocity alone cannot raise the warning. A forward-facing kart also clears an existing warning after the normal correction interval. Sustained backward heading still warns at speed.

Boost previously refused to spend the final 0.25 units while passive leakage slowly drained that stranded fraction. The reserve now spends any positive remainder and stays put when the player is not boosting. The right-side circular controls measure their caption widths before drawing and shrink the type enough to keep `JUMP/SLIDE`, `BRAKE/REVERSE`, `BOOST`, and `FIRE` inside the rims without extra wrapping.

**Next phone check:** reverse along the route while facing forward and confirm no WRONG WAY notice; turn the kart to face against the route and drive long enough to confirm the notice still appears. Hold BOOST until the meter reaches exactly zero, then collect a pickup and leave it unused to confirm it stays filled. Check every right-side caption in landscape, pressed and unpressed, including the full word REVERSE.

**App Store counterpart note:** direction detection, boost accounting, and responsive button type sizing are generic game systems and can carry into the original counterpart with its own UI art.

## Held-item pictures

The top-left held-item line now pairs the item name with a distinct original 256 px picture for each of the 13 available item kinds. The [icon contact sheet and provenance](Docs/Art/ItemIcons.md) show every picture and its source. The images are clean, high-resolution prototype interpretations of the documented weapon objects, **not verified copies of the original PS1 HUD artwork**. Empty slot, Time Trial, and active status messages remain text-only. The art is loaded from `Assets/Game/Resources/ItemIcons` by item kind, and missing artwork falls back to the item name.

**Next phone check:** collect several different items, including Bubble, Trashcan, Totem Magic, and Time Machine. Confirm each icon matches the item name, stays inside the top-left HUD, leaves the minimap unobstructed, and disappears when the item is used. Compare the [contact sheet](Docs/Art/item_icon_contact_sheet.png) with the phone size before approving any icon as final.

**App Store counterpart note:** rename and redraw any Nicktoons-specific item concept before public release. The icon-loading and text fallback behavior can be reused with original item art.

## Larger item readout and boost presentation

The 2026-12-03 iPhone screenshot shows that the held-item picture and name are too small to read quickly during a race, the boost reserve is a narrow segmented strip, and the lap count sits away from the course trace. This iteration enlarges the item picture and label, presents boost as one continuous, thicker bar, and puts lap information with the minimap. The kart's turbo effect also gets a visual pass informed by the locally saved PS1 gameplay footage. These are presentation changes; item selection, boost spending, and lap counting remain governed by the existing race systems.

**Next phone check:** collect Totem Magic and a second item to compare their picture/name at race speed. Confirm the item readout stays clear of the map, the boost bar fills smoothly from zero to ten without segment jumps, the lap label updates on the minimap after crossing the line, and turbo effects read clearly behind both player and rival karts without obscuring the road.

**App Store counterpart note:** the HUD layout, continuous meter, and turbo timing can carry into the public game, with new item identities, icon art, and effect styling matched to its original visual direction.

## Rear trap release reliability

After the HUD and turbo iteration, the player saw a trashcan appear briefly behind the kart and vanish instead of remaining on the track. In a packed race, the rear hazard trigger could be consumed on its first physics step by a close rival. Trashcan, gritty litter, Goooze, and powder now drop farther behind the kart and wait 0.65 seconds before their triggers arm. A rival still inside the trigger when it arms can still be hit. The trashcan and litter visuals also settle into place over a short drop motion. FIRE and FIRE BACK now accept a thumb sliding into their button areas, as well as a touch that begins there, so the action is not missed during multitouch steering.

**Next phone check:** collect a trashcan, tap FIRE once while racing beside other karts, and confirm the item slot clears and the can remains visibly on the road after releasing the button. Repeat by sliding a thumb from BOOST into FIRE, then try FIRE BACK and a powder pickup. A rival crossing an armed trap should still receive the item effect.

**App Store counterpart note:** placement timing, trigger arming, and touch-entry handling are reusable. The public counterpart needs an original trap identity, model, and effect art.

## Trashcan-specific release fix

The next phone test showed the can appearing behind the kart but vanishing while the trashcan stayed in inventory. This distinguishes it from a successful placement consumed by a rival: `ItemHolder.UseHeldItem` only clears the item after `RearStatusHazard.Spawn` returns. The trashcan uses a runtime Cylinder primitive, while the other rear hazards use Spheres. Its build code dereferenced the primitive's collider before returning. If the iPhone player omits that optional `CapsuleCollider`, the art can appear but the exception prevents the slot from clearing. The can now uses a small procedural mesh with a renderer and no visual collider; gameplay collision remains on the rear hazard's root trigger. The shared rear-hazard code also guards optional primitive colliders, and the victim status display uses the same trashcan visual.

**Next phone check:** collect trashcan and tap FIRE once. The item slot should clear immediately, `TRASHCAN PLACED` should appear, and the can should stay on the road until a rival hits it or its lifetime expires. Check FIRE BACK too, and compare powder or Goooze to confirm those paths still work. If the slot remains filled, capture a short recording and the phone's Unity console during the tap.

**App Store counterpart note:** the collider-independent visual construction and placement state flow can carry into an original game; its can design and item identity need new art and naming.

## Placed-item self-hit and stronger impacts

Placed trashcan, gritty litter, Goooze, and powder now affect the racer who dropped them if that racer drives back over the trap after its 0.65-second arming delay. A self-hit does not add to successful weapon-hit counts. Shields and the existing short hit immunity still protect a racer, and a trap is consumed by a contact whether the effect is blocked or applied.

The provisional phone-playtest tuning makes each item easier to feel: powder cuts top speed to 42% for 3.4 seconds; trashcan cuts top speed to 62% and steering to 48% for 3.8 seconds; gritty litter produces a faster spin for 1.7 seconds; Goooze cuts top speed to 38% with stronger alternating steering for 3 seconds. Each impact also reduces current speed immediately and causes a short stumble. Victim karts now have item-colored particles and distinct body, driver, or wheel reactions while affected. These numbers are prototype tuning, not measured PS1 values.

**Next phone check:** place a trap, reverse over it after it arms, and confirm it affects your kart. Test all four placed items, both on yourself and an opponent. Compare the speed loss, steering response, spin, recovery time, and hit animation; check that shields block a trap and normal racing resumes afterward.

**App Store counterpart note:** self-hit rules, bounded status timers, and visual state signals can support an original racing game. Replace licensed item identities and design new impact art and tuning for that game's feel.

## Boost absorption, shield motion, and faster pickup return

Blue and red boost pickups now swell, spin, and move into the collecting kart over 0.38 seconds before disappearing. Their trigger disables at collection, and their art returns three seconds after collection. Gift item boxes also respawn after three seconds instead of seven. The new values are written into the generated scenes during Unity export, since existing scenes serialize their earlier respawn settings.

The shield now appears as four smooth glowing bands rather than many separated cubes. The bands grow on activation, rotate and pulse while active, then shrink and dim near expiry. The visual uses no gameplay colliders; shield timing and protection still come from the existing item rules.

**Next phone check:** collect blue and red boost pickups at speed and watch the absorption direction and respawn timing; collect a gift box and confirm it returns around three seconds later. Activate a shield and check its appearance, motion, expiry cue, and legibility around the driver and kart.

**App Store counterpart note:** absorption timing, reusable pickup art motion, and shield lifecycle animation can carry over with original pickup symbols, shield design, and item identities.

## Ramps, drift, flash, and revised controls

This pass moves FIRE BACK above the left/right steering arrows, adds a separate reverse arrow beneath them, moves LOOK BACK to the right, and leaves the right face button as BRAKE only. BRAKE now slows toward a stop without reversing; the lower arrow deliberately engages reverse. LOOK BACK flips the camera rotation instantly from the same chase position, so it no longer crosses around the kart.

Affected racers cannot use held items during an item stun, active item status, powder slow, or flash blindness. Camera Flash now fully blacks out the player's screen for one second and fades vision back over the next two seconds. Flashed AI ignores item-lane guidance and wanders with reduced speed, then regains route guidance over the same two-second fade.

Every course is 20% wider, has two raised launch lips and two shallow bumps, and exposes open roadside sections with spaced physical berms instead of uninterrupted collision walls. Kart bodies now use gravity and preserve vertical velocity so the ramp lips can produce real airtime; checkpoint triggers are taller for airborne crossings. The available PS1 footage confirms some tighter turns but does not establish exact overhead coordinates, so the new sharper bend points are **provisional course shaping**, not verified replicas. The player and AI top speed increase by about 10 mph, acceleration is faster, and AI lookahead shortens on tight bends. Holding JUMP/SLIDE while steering produces more chassis lean, tire smoke, and an original synthesized tire-scrub loop.

**Next phone check:** test BRAKE versus the new reverse arrow, FIRE BACK and LOOK BACK positions, and an instant rear-view flip with no camera translation. Fire Camera Flash from an AI opponent and verify one second of complete black followed by a two-second fade; check that items stay held during recovery. Drive both ramps and a sharp bend on each course, watch for airtime, missed checkpoints, AI corner cutting, road seams, and falls through the road. Compare drift smoke/noise and recovery after a slide.

**App Store counterpart note:** physics, control separation, status lockout, blackout timing, and drift feedback can support an original racer. Redesign the licensed track identities and landmarks, item fiction, UI styling, and course geometry for a public game.

## Acceleration correction after enabling ramp gravity

The first ramp build increased the motor acceleration number from 8 to 12 m/s², but enabling gravity also introduced default kart/road contact friction. That friction opposed the script-driven motor and made launch feel sluggish. The kart collider now uses a zero-friction contact material while the motor continues to provide its own lateral grip and braking. Base acceleration is raised to 26 m/s² for player and AI karts; all regenerated scenes serialize that value. Top speed remains 22.47 m/s, and gravity/vertical momentum remain enabled for ramp airtime.

**Next phone check:** compare the launch from standstill and recovery after a bend or hit with the prior build. Check that the kart accelerates strongly on flat road, still brakes and reverses deliberately, and does not snag or lose excessive speed on ramp approaches.

**App Store counterpart note:** the motor/contact separation is reusable in an original racing game. Tune acceleration and road grip against that game's own tracks and vehicles.

## Kart gravity and speed cap

Unity's project gravity is still 9.81 m/s² downward. Each kart now adds 4.905 m/s² of downward acceleration during physics updates, for an effective 14.715 m/s² (1.5 times the previous value). This is a handling choice for quicker landings; projectiles and other objects retain the project gravity. Base kart top speed remains 22.47 m/s (about 50.3 mph). The previous 1.35× manual boost, 1.3× strong pad, and 1.18× shield speed effects could stack to about 104 mph. A new horizontal speed ceiling of 33.528 m/s (75 mph, about 121 km/h) applies after all boosts and during slides. Vertical jump velocity is preserved, and the HUD speedometer now measures horizontal driving speed.

**Next phone check:** compare jump airtime and landing against the prior build; hold manual boost over a strong pad with a shield to check the HUD does not exceed about 121 km/h. Check that ordinary launch and corner recovery still feel responsive at the unchanged 26 m/s² acceleration.

**App Store counterpart note:** the 1.5× kart gravity and 75 mph ceiling are generic handling values. Re-tune them against the original counterpart tracks and kart designs before release.

## Off-track recovery and slide audio

All player and AI karts now remember a safe point near the route center. Falling below the road triggers prompt recovery; going well beyond the open roadside for 0.7 seconds does the same. Recovery stops the kart, places it above the last safe road point facing forward, briefly delays movement, and plays a short cyan and gold spiral with sparks and a light pulse. The camera snaps to the recovered player instead of lingering at the fall location. Lap and checkpoint progress remain unchanged. The slide sound has been replaced by a longer, softer tire brush and its volume is halved.

**Next phone check:** steer off an open beach/roadside, fall toward the water, and confirm recovery to the road with the camera and spiral together. Repeat with an AI kart if possible. Confirm the jump/slide tire sound is quieter and loops smoothly, and check normal ramps do not cause unwanted recovery.

**App Store counterpart note:** the recovery logic, generic arrival effect, and synthesized tire audio can be used in an original racer; tune recovery boundaries to its own courses.

## Moving item speed

Coconut, bubble, jellyfish, and crouton projectiles now read the firing kart's maximum horizontal speed when launched and travel horizontally 5 mph faster. At the current 75 mph kart cap, that is 80 mph (35.7632 m/s). Forward and backward coconut launches use that speed directly, without adding the kart's velocity. The crouton's arcing flight time is calculated from its travel distance so its horizontal speed follows the same setting; FIRE BACK can now throw it behind the kart, and AI racers can use that rear throw. Jellyfish turn rate increases to keep roughly the same turning radius at the higher speed. Placed and instant-effect items are unchanged.

**Next phone check:** fire the four moving items at a boosted kart, including backward bubble, coconut, and crouton. Check that each travels ahead of a 75 mph kart, that the jellyfish still homes into turns, and that the crouton impact remains visible at its shorter flight time.

**App Store counterpart note:** the shared speed offset is generic racing balance; tune it with the original counterpart weapons and vehicle cap.

## Steering grip adjustment

Normal lateral grip increases from 18 to 52 m/s² so the kart's travel direction follows steering at the current boosted speed instead of sliding wide. Steering rate at speed increases from 65 to 75 degrees per second for sharper control. Holding JUMP/SLIDE still deliberately lowers grip, now to 35% of the new normal value (18.2 m/s²), keeping a visible, controllable drift. Acceleration, gravity, and the 75 mph speed ceiling are unchanged.

**Next phone check:** take a tight turn at normal and boosted speed without JUMP/SLIDE, then repeat while holding it. The normal turn should track the kart's nose promptly; the deliberate slide should remain wider. Watch for excessive spin or AI steering changes.

**App Store counterpart note:** these generic handling values can be re-tuned for the original counterpart vehicles and course widths.

## Moving finish-screen background

When the player finishes, the result place and time still freeze and the win/lose panel stays on screen. The player kart switches to an automatic route follower, while AI karts continue following the course, so the track keeps moving behind the result screen. No kart can score more laps or use items after the result is recorded. Recovery remains active in case a post-finish kart leaves the road; the player camera keeps following. The same behavior works in solo time trial.

**Next phone check:** finish a race in a podium and non-podium position, and confirm the player and AI karts keep driving behind the stable result panel. Leave the panel up for a full extra circuit and check that place/time stay unchanged and no kart becomes stuck or falls without recovering. Check Home, Restart, and Cup continuation still work.

**App Store counterpart note:** continued race motion behind a fixed results panel is reusable presentation behavior for an original racing game.

## Speed display and slide slowdown

The former HUD reading of about 81 was **km/h**, matching the unchanged 22.47 m/s (about 50 mph) normal top speed. The 75 mph boosted ceiling remains 33.528 m/s. The HUD now labels speed in mph so these values are directly comparable. Holding JUMP/SLIDE while steering now targets at most 92% of the speed at slide entry and cannot increase horizontal speed while the slide remains held, even if boost or a pad is active. Releasing JUMP/SLIDE restores normal acceleration. Steering grip and the kart speed ceiling are otherwise unchanged.

**Next phone check:** reach about 50 mph without boost and up to 75 mph with stacked boosts. Enter a drift at either speed and check the displayed speed eases downward instead of climbing; release the button and confirm it accelerates again. Test with and without boost held.

**App Store counterpart note:** the mph display and small drift speed tradeoff are generic racing choices; tune them to the original counterpart handling and interface.

## Item reveal, difficulty speeds, and camera flash

Weapon-box pickups now reserve their rank-weighted result, cycle through the item pictures for two seconds, and reveal the selected item only when the cycle ends. An item cannot be fired or stolen while it is shuffling. The held-item picture is roughly twice its prior size, the name remains beside it, and the minimap sits lower to leave room. In Cup races, the player normal and boosted speed caps are 5 mph above AI on Easy, equal on Medium, and 5 mph below AI on Hard; other race modes use equal speeds. AI straight-line targets now match their base speed setting, with corner slowdowns retained. The Cup selector labels the speed difference.

Camera Flash now fully blacks out the world for 0.25 seconds, then fades to clear over three seconds. A short gold and white spark burst appears at the beginning. The controls, minimap, and HUD remain visible above the blackout. AI route blindness follows the same timing.

**Next phone check:** collect a weapon box and watch the icon cycle for a full two seconds; press FIRE during the shuffle and confirm the final item stays reserved. Check icon and minimap spacing on iPhone. Compare Easy, Medium, and Hard straight-line speed caps with boost, and test that Camera Flash darkens only the course and karts while controls remain readable.

**App Store counterpart note:** the item reveal timing, larger HUD layout, difficulty speed offsets, and world-only flash effect can be adapted to an original racer with new items, UI art, and track presentation.

## Item reveal and mode selection refinement

The two-second item roulette now leaves the name area blank while pictures cycle. Its icon is enlarged again from 4.25 to 5.5 HUD units, and the minimap shifts lower to clear the larger picture. The earlier Cup menu locked the difficulty arrows whenever a Cup was in progress, making a saved Hard selection look permanent. Difficulty arrows now stay usable; RESUME CUP preserves the existing Cup and its saved difficulty, while NEW CUP starts at the selected difficulty. RACE FOR FUN also uses the selected Easy/Medium/Hard speed offset; TIME TRIAL remains equal-speed so records stay comparable.

The PS1 manual says Time Machine warps ahead of the racer directly in front but does not specify first-place behavior. The prototype now excludes it from random first-place gift-box draws. If a racer reaches first while holding it, a failed activation keeps the item and shows why it cannot warp. This is a provisional playability choice pending PS1 footage of the leading-place case.

**Requested item priority, weakest to strongest (provisional):** Gritty Litter → Trashcan → Talcum Powder → Goooze → Totem Magic → Coconut → Bubble → Fish Egg Shield → Time Machine → Crouton → Jellyfish → Camera Flash → Stumpy. This is a design ordering for review, not a claim about PS1 item odds or a change to the current weighted draws.

**Next phone check:** collect a box and confirm its larger icon cycles for two seconds with no label. Check the minimap remains clear. From a saved Hard Cup, change the selector to Easy and start a new Cup; then resume an older Cup and confirm its saved difficulty remains. In first place, collect several boxes and confirm Time Machine is not drawn. If already holding Time Machine when taking the lead, confirm FIRE explains why it remains held.

**App Store counterpart note:** the menu choice, roulette layout, and conditional item distribution can be retained as mechanics for original items. Rename and redesign all licensed item identities and art for a public game.

## Eight-racer starting grid

All four playable tracks now start eight karts in four rows of two. The two additional active racers use Arnold and Helga visuals, while the full character roster remains available for player selection. Race place, minimap, AI targeting, and Cup results use the active racer count. The Cup table now displays all eight racers. Existing Cup awards for places 1–6 remain 10, 7, 5, 3, 1, 0 points; places 7 and 8 receive zero, with their placements retained for tie breaking.

**Next phone check:** start each track and verify the fourth grid row appears, eight racers show in place and results, and the minimap marks all eight. Finish a Cup race and confirm the standings display all eight names without clipping.

**App Store counterpart note:** an eight-kart field, grid layout, and Cup standings are generic racing systems. Replace licensed character identities and course art for a public counterpart.

## Wider roads and four-box pickup rows

The shared road half-width rises from 12 m to 14 m, widening all four drivable tracks from 24 m to 28 m. Road mesh, curbs, boundary placement, checkpoint width, start line, and recovery corridor all use that shared value. Every gift-box row now has four boxes at lateral offsets −9, −3, +3, and +9 m. The five row positions on each track are unchanged.

**Next phone check:** drive through the widened bends on all four tracks, including the open edge sections and Bikini Bottom caves. Confirm all four boxes in each row are reachable, curbs align with the road, and no widened section cuts across a nearby bend.

**App Store counterpart note:** road width and pickup spacing are generic track tuning values. Adapt them to the geometry and art of the original counterpart courses.

## Boost pickup art and routes

Smaller yellow boost diamonds now form single and double trails along the driving path. The full-charge pickup is orange and sits alone between trails. Road turbo arrows use sun yellow and amber, with orange accents on the strong pad.

**Next phone check:** verify that both lanes of each double trail are reachable, the orange pickup appears by itself, and warm arrow colors remain readable on each road surface.

**App Store counterpart note:** warm pickup colors and trail spacing are reusable for original boost art; redesign any shapes or placement that need to differ from licensed references before public release.

## Launch menu legibility

The home menu now has a darker backdrop that obscures the track behind its labels, with an additional near-opaque area under the mode controls. The track selector, mode buttons, difficulty caption, arrows, Cup buttons, and Cup status have more deliberate vertical spacing. The difficulty value gets more horizontal room, while the Cup button font is slightly smaller.

**Next phone check:** inspect the menu on iPhone in all four tracks, with short and long racer names, both active and inactive Cups, and each difficulty value. Confirm every control is readable and no text overlaps.

**App Store counterpart note:** the menu spacing and contrast can carry over with original title, character, and course names.

## Remove folded road triangles

The 28 m road was wider than the inner turning radius at several spline corners, producing folded triangular road edges and trapping a kart on Dam Prix. The shared centerline now uses a smoother cubic B-spline; the sharp Dam Prix hairpin control point is eased to keep its inner turn radius above the 14 m road half-width. All road, checkpoint, scenery, item, and AI placement still derive from the same centerline. If a kart remains nearly stationary while trying to drive forward for 2.4 seconds, recovery returns it to the route with the existing respawn effect.

**Next phone check:** drive the Dam Prix bend shown in the December 4 screenshot, then inspect the tightest bends on the other three tracks for triangular road pieces or blocking barriers. Drive into an edge to check that recovery occurs after sustained blockage, but does not interrupt ordinary braking or slow driving.

**App Store counterpart note:** spline smoothing and blocked-kart recovery are generic course safety fixes; tune the curve against original counterpart layouts and roadside art.

## Reptar tunnel clearance and collision

The two inset chests that protruded into the Reptar Raceway tunnel driving lane have been removed. Tunnel boulders and portal posts now sit farther outside the road edge. Tunnel walls, roof, posts, overhead beams, and boulders keep their primitive colliders, so the large visible tunnel structure is solid instead of pass-through scenery. The central driving opening remains clear.

**Next phone check:** drive down the center and near both sides of the Reptar tunnel. Confirm there are no jutting chests, no invisible blockage within the road, and no pass-through wall or portal. Check the Dam Prix bend separately for the folded triangle and blocked-kart recovery.

**App Store counterpart note:** collision matching visible scenery and keeping a clear racing line are generic course design practices; use original tunnel scenery for a public counterpart.

## Eight-place weapon odds

Random gift-box draws now use the agreed weakest-to-strongest item order explicitly, rather than enum order or three coarse place buckets. Fish Egg Shield gets a separate 10% roll at every race position. For the remaining 90%, each item's weight shifts smoothly from front-favored weak items to back-favored strong items across places 1–8. Time Machine remains excluded when the racer is in first place. The result is still reserved before the two-second visual item cycle, and the same draw applies to player and AI racers.

The editor-only simulation completed **8,000,000 seeded draws**, one million in each place, and passed probability-sum, fixed-Shield, first-place Time Machine, distribution-match, and strictly improving strong-item checks. An independent 800,000-draw Python spot check also passed. The Unity simulation observed:

| Place | Shield observed | Weak tier expected | Strong tier expected | Stumpy observed |
| --- | ---: | ---: | ---: | ---: |
| 1st | 10.05% | 60.97% | 7.95% | 1.47% |
| 2nd | 10.03% | 51.45% | 11.74% | 3.11% |
| 3rd | 10.01% | 45.87% | 16.04% | 4.83% |
| 4th | 10.01% | 40.29% | 20.35% | 6.65% |
| 5th | 10.00% | 34.71% | 24.65% | 8.33% |
| 6th | 10.02% | 29.13% | 28.96% | 10.13% |
| 7th | 10.02% | 23.55% | 33.26% | 11.88% |
| 8th | 9.97% | 17.98% | 37.56% | 13.62% |

Weak tier means Gritty Litter, Trashcan, Talcum Powder, Goooze, and Totem Magic; strong tier means Jellyfish, Camera Flash, and Stumpy. Shield is separate and the remaining items fall between those groups. These are prototype balance choices, not verified PS1 item odds.

**Next phone check:** collect many boxes from both first and last place and confirm the distribution feels helpful without making strong items guaranteed. Check the two-second picture cycle still ends on the reserved item and Shield remains available in all places.

**App Store counterpart note:** position-based item weighting and a fixed defensive-item chance are reusable mechanics; replace licensed item names and art for a public counterpart.

## Focused Bikini Bottom visual pass

The Bikini Bottom source now uses seven reusable low-poly meshes for uneven dunes, ribbon kelp, branching coral fans, reed fence panels, cave-mouth arches, sea-flower outlines, and tapered town spires. The bridge has a full-width deck and continuous solid side guards. Cave rocks, fence, sand banks, and town props were moved clear of the 14 m road half-width. The open seabed now has more green/verge variation, white flecks, and an orange grate; the blue landmark and layered town skyline have stronger chase-view silhouettes. The sky remains stylized cyan with distant underwater flower shapes. The map follows the bridge → fence → cave → green verge → violet arch/town sequence visible around 12:50–15:05 in the user's local longplay. The route is still an interpretation because the footage does not show an overhead map. The art has passed editor compilation and static clearance review; its final appearance needs a phone check.

**Next phone check:** compare the bridge, cave entrance/interior, green verge, and town approach against the saved longplay at similar camera positions. Check that the bridge guards block off-road travel without snagging karts, the cave opening stays clear, scenery never looks pass-through inside the road, and frame rate stays smooth with eight karts.

**App Store counterpart note:** the private study's recognizable Bikini Bottom architecture and course identity need original replacements before public release. The authored mesh workflow, road clearance, and performance constraints can be reused.

## Built in 6f586fc: weapon handling and randomized music

Shield duration is now five seconds in source. Camera Flash still darkens the world but no longer prevents its target from firing a held item. Coconut, Bubble, and Trashcan world visuals are modestly larger. Moving Coconut, Bubble, and Jellyfish projectiles now ignore road/ground impact and follow the local road height over bumps and ramps; Crouton's arc stays above the road surface when its landing crosses elevated track. Racer and barrier collisions remain active. Jellyfish locks to the racer one place ahead at launch regardless of their distance, follows route markers until close enough for direct steering, and has no flight-time cutoff while that target remains active. When fired from first place with no racer ahead, it flies straight for four seconds.

The private-prototype music playlist uses user-provided city and town tracks across all four maps, with no fixed map-to-song pairing. It chooses a new eligible theme when the current one finishes, avoiding repeats until the pool is exhausted. Shopping Mall Nine plays on the home page. Results switch to Victory! (Trainer) for first, Route 4 (Summer) for second or third, and a random choice of An Unwavering Heart or Cold Storage for fourth or below. Music swaps fade out before the new clip fades in; one source plays at a time. Imported clips stream from compressed audio to limit iPhone memory use. The synthesized loop remains a fallback for missing local audio. Unity export, Xcode build, and iPhone installation succeeded; listening tests on the phone remain to be done. The generated scenes now serialize the five-second Shield duration.

**Soundtrack reference for later private-prototype additions:** https://archive.org/details/pkmn-black-white-soundtrack/Disc+2/19+-+Relic+Castle.flac . Keep this reference out of a public counterpart; use original or properly licensed music there.

Time Machine now targets the racer directly ahead by race place, even when they are on another checkpoint or lap. Its warp also aligns checkpoint progress with that racer, so the jump counts in placement. First-place random draws remain excluded, and the item is replaced if a racer reaches first while its pickup animation is still cycling. The warp is in the installed build and awaits phone testing.

**Next phone check:** verify Shield expires after five seconds, fire during Camera Flash, watch each moving item cross both raised lips and shallow bumps, and test Jellyfish pursuit from far behind. Check that larger item visuals do not spawn inside the road. Test Time Machine from far behind and across a lap boundary. Confirm the home, continuous race playlist, and all three result music cases change at the intended moments without clipping or overpowering effects.

**App Store counterpart note:** projectile terrain following, item readability, and per-track music routing are generic systems. Replace Pokémon recordings and licensed item identities with original or licensed assets for public release.

## Pending next export: menu music and boost trail placement

Switching map previews on the home page now saves the current Shopping Mall Nine playback position and resumes from that sample in the new preview scene. A scene load may still introduce a short silence, but it will no longer restart the song. All four generated tracks now use eight closer-spaced yellow boost trails across varied lateral positions, with single and double paths, rather than concentrating pickups on the centerline. The count rises from 24 to 50 yellow pickups; three isolated orange full-charge pickups replace the previous two. Gift-box rows remain separately spaced. These are source-only changes; the generated scenes and installed phone app have not been updated yet.

**Next phone check:** switch repeatedly between all four home-page map previews and listen for the song's position continuing rather than beginning again. Race each map and confirm boost diamonds are close enough to collect in a line, appear across several driving lanes, and remain clear of gift boxes and scenery.

**App Store counterpart note:** continuous menu playback and varied pickup trails are generic presentation and course design choices. Replace the private-prototype recording and licensed visual identity before public release.

## Pending next export: racer and Bikini Bottom art pass

The source builds all thirteen racer visuals with a more sculpted shared kart shell, more distinct pointed/rounded character features, visible wheel spokes, and character-specific secondary motion while steering, firing, taking hits, boosting, and finishing. Front and rear source-art previews are saved in `Docs/Previews/Racers/` for review. The prototype still uses simple materials and some shared buggy proportions; these previews are a fidelity checkpoint rather than finished character assets. The arm and hand gesture pieces now move around a common shoulder point to keep the joints together.

Bikini Bottom now adds a deep blue hand-painted cave rock surface, a warm cave portal rim, bridge chevrons, rounded porthole homes, more sand-bank material variation, and gentle kelp/sea-flower sway. The seven new homes are 31–37 m from the nearest point on the whole route, beyond the 14 m road half-width. Road/collider and checkpoint geometry are unchanged. The generated blue rock texture's creation method and intended use are recorded in `Docs/Art/GeneratedTextures.md`.

**Next phone check:** compare every racer from behind at race speed, especially Patrick, SpongeBob, CatDog, Ickis, and the paired Beavers. Check arm joints during item and finish gestures, wheel-spoke cost with eight racers, and readability of the new cave/bridge/town landmarks in Bikini Bottom. Confirm the animated foliage stays outside the driveable route and frame time remains smooth. The source pass and editor compile do not replace this visual check.

**App Store counterpart note:** kart shape tools, animation hierarchy, material workflows, and road-clearance checks are reusable. Replace all licensed racer identities and recognizable Bikini Bottom landmarks before any public release.

## Pending next export: landing, racer preview, and touch controls

The project gravity remains 9.81 m/s² downward. Karts previously added 4.905 m/s² while airborne, for an effective 14.715 m/s² on ramp jumps. The source now adds 7.2 m/s², bringing ramp-jump gravity to 17.01 m/s²; other physics bodies keep the project gravity. The home-page racer preview accepts a touch drag (or an Editor mouse drag) to rotate the kart and resumes its automatic turn from the released angle.

The steering arrows are now 16% of the safe-area width each, up from 12%, and Reverse has moved to their right on the same row. Separate touch polling lets a player hold Reverse and either steering arrow at once. The revised layout and feel need an iPhone check after the next requested build.

Patrick's source-built racer visual now uses one continuous star-shaped body with a pointed crown, wide arms, lime shorts with purple patches, and a more expressive face based on the locally supplied reference. Fresh front and rear previews are in `Docs/Previews/Racers/`; this is still a stylized prototype model.

**Next phone check:** drive over ramps and compare airtime, drag and release the racer preview, then hold Reverse and Left or Right simultaneously. Check that the wider controls do not obscure nearby action buttons or cause accidental presses.

**App Store counterpart note:** jump gravity, preview rotation, and simultaneous touch controls are generic systems. The licensed racer art in the preview must be replaced for public release.

## Pending next export: placement hits and Stumpy view

The home-page racer preview's drag yaw now follows the finger's horizontal movement. Rear-placed Trashcan, Gritty Litter, Goooze, and Talcum Powder now affect a trailing rival as soon as the collision trigger runs, even if that racer was already overlapping the newly placed object. The placing racer retains a 0.65-second grace period and can still hit their own trap afterward. During Stumpy's spin, the camera now holds its full position and rotation; after the effect, normal smoothing catches up to the kart's new heading.

**Next phone check:** drag the preview in both directions; drop each rear item directly in front of a close follower and confirm the hit happens immediately; drive back into your own trap after the grace period. Use Stumpy and watch whether the road view stays still while the kart circles, then realigns at the end.

**App Store counterpart note:** direct preview dragging, immediate trap collisions, and temporary camera framing are generic mechanics. Replace licensed item and racer identities before public release.

## Pending next export: race control layout and item roulette

Left and Right steering retain their 16% safe-area width and now extend from 70% to 90% of safe-area height for easier holds. Reverse has moved off the steering row to a circular button beside the circular Look Back button on the right. Both use the same pressed yellow highlight and text fitting as the other face buttons. Touch input continues to read each finger independently, so Reverse and steering can be held together.

An untouched gift-box item still cycles for two seconds. If the player presses FIRE during that cycle, its end is capped at one second after pickup; pressing later than one second reveals it immediately. This press only accelerates the reveal, and a second FIRE press uses the selected item.

**Next phone check:** hold each taller steering arrow through a bend, then combine each with Reverse. Check that Look Back and Reverse are legible and do not overlap Jump/Slide. Pick up a box and compare a normal two-second reveal with a FIRE-shortened reveal; confirm the next FIRE press uses the item.

**App Store counterpart note:** touch layout and item reveal timing can carry over. Replace the licensed item art and names before public release.

## Next visual build: racers, Bikini Bottom, and race effects

Patrick's raised lime shorts and purple pattern are now visible over the kart seat in fresh front/rear previews, while his lower, inset eyes no longer protrude through the rear silhouette. CatDog's joined torso is sculpted as two rounded colored halves. The source-built Bikini Bottom town adds a striped storefront, tower bands, and amber cave coral, with a calmer tan/cyan sand and underwater lighting palette; chase-view stills in `Docs/Previews/Tracks/` show the town and cave before the iPhone build. The new storefront and cave coral are visual-only, and full-route sampling found at least 8.5 m and 3 m respectively between their conservative visible extents and the road edge.

Karts now create a short pooled amber burst at boost onset and warm dust on landing. Impacts show a flash and faceted shards, with new quiet boost and landing sounds. The effect component does not change kart physics. The editor preview export and source compile passed; phone appearance, sound level, and frame time still need review.

**Next phone check:** drive Bikini Bottom's cave and town and compare their lighting, storefront silhouette, road visibility, and prop clearance to the local PS1 reference. Preview Patrick and CatDog on the home page and in a race. Trigger boosts, jumps, and weapon hits with eight racers visible; check whether the new effects stay legible without clutter or frame drops.

**App Store counterpart note:** visual feedback, procedural preview tools, and mobile performance checks are reusable. Replace Patrick/CatDog likenesses, Bikini Bottom landmarks, and licensed item identities with original art before public release.

## Next visual build: fuller Bikini Bottom town and larger racers

The Bikini Bottom street now has raised sand walls and a denser sequence of colorful near-road facades. Kart bodies have lower, two-tone rear decks, fenders, stripes, vents, and badges; drivers are larger in the chase view. The chase camera is closer and slightly lower (5.5 m behind, 3.3 m above). Fresh racer and track previews are in `Docs/Previews/`. The added scenery is visual-only and does not change the road collision or kart physics.

**Next phone check:** race the Bikini Bottom town section and check the building scale, silhouette variety, clear road edge, racer readability, and frame rate. Compare the kart size and camera view to the previous build.

**App Store counterpart note:** the denser scene and camera tuning can carry over. Replace recognizable Bikini Bottom buildings, racers, and kart designs with original equivalents before a public release.
