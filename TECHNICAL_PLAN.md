# iOS implementation and production plan

Version 0.1 • 2026-11-27

## 1. Stack and software

**Recommended engine:** Unity 6.3 LTS, C#, Universal Render Pipeline, Input System, Unity UI Toolkit or uGUI for race HUD, and IL2CPP iOS build. Unity 6.3 LTS is supported through December 2027 according to [Unity's release policy](https://web-prd.hexagon.unity.com/releases/unity-6/support). Choose and commit one tested patch version before coding; upgrade only against a device smoke test. Unity's [iOS requirements](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/iphone/ios-introducing/ios-requirements-and-compatibility) currently list iOS 16+ and Xcode 26+, with Metal graphics and ASTC textures. Recheck the exact Unity 6.3 patch requirements at installation, because platform support changes. The [Input System](https://docs.unity.com/en-us/engine/6000.0/manual/input/introduction) supports touch and gamepads.

| Software / resource | Need | Purpose / choice |
| --- | --- | --- |
| Mac and Xcode 26+ | Required | Native iOS compilation, signing, simulator, Instruments profiling, device deploy. Install full Xcode, not only Command Line Tools. |
| Unity Hub + Unity 6.3 LTS + iOS Build Support | Required | Editor, asset pipeline, C# scripts, Xcode project generation. Unity Personal may be free if eligibility criteria are met; verify current [plan terms](https://unity.com/products). |
| Physical iPhone, preferably one older and one current | Required | Touch, thermal, haptics, real Metal performance, safe areas. Simulator is supplementary. |
| Blender 5.2 LTS | Required for custom 3D assets | Models, UVs, animation, track blockouts; [Blender release guidance](https://www.blender.org/releases/) recommends current LTS/stable for production. |
| Git and Git LFS | Required once binary assets arrive | Source, review, versioning; track `.blend`, audio, textures, and video through LFS if kept in repository. |
| 2D paint/vector editor | Required for final art | Affinity, Adobe, Krita, Inkscape, or equivalent; choose one based on artist workflow. |
| DAW / audio editor | Required for original sound | Reaper, Logic, Audacity, or equivalent for effects, music, and mix. |
| Apple ID | Required to test own device | Apple says Xcode can deploy to personal devices without paid membership. [Developer Program](https://developer.apple.com/help/account/membership/programs-overview) is needed for TestFlight/App Store distribution. |
| Issue tracker and reference capture | Recommended | Track sheets, evidence ledger, bugs, PS1 comparison footage. A spreadsheet or Markdown in this repo is sufficient at first. |

### Software inventory on this Mac (checked 2026-11-27)

| Component | Found | Action |
| --- | --- | --- |
| macOS / CPU | macOS 26.5.1, Apple silicon | Suitable platform. |
| Xcode | Full app absent from standard `/Applications` locations; active developer path is Command Line Tools (2.5 GiB) | Install full Xcode with iOS platform support. Apple's [Xcode compatibility table](https://developer.apple.com/xcode/system-requirements) lists Xcode 26.5/26.6 as supporting macOS 26.5.1. Check the iPhone's iOS version before selecting exact Xcode. |
| Unity Hub, Unity Editor, iOS Build Support | Not found in standard Applications locations or `PATH` | Install Hub, one locked Unity 6.3 LTS patch, and iOS Build Support. |
| Blender | Not found in standard Applications locations or `PATH` | Install for custom kart and track art, after the graybox if desired. |
| Git | 2.43.0 | Ready for source control. |
| Git LFS | Not found in `PATH` | Install when binary art/audio files are added to Git. |
| Visual Studio Code | Installed | Ready for C# editing once Unity extensions are added. |
| Audacity and FFmpeg | Installed | Available for basic audio editing/conversion. |
| Homebrew, Python, .NET, Swift CLI | Installed | Useful support tools; no action needed for first build. |
| Physical test device | User has an iPhone 17 | Confirm iOS version, cable or trusted wireless pairing, and free device storage at first deploy. |

This inventory checked standard application folders and shell paths; an app stored elsewhere may not appear. No software was installed or downloaded.

### Storage planning

The Mac's data volume is 460 GiB. It initially had **8 GiB available**; after user cleanup on 2026-11-27, it has **69 GiB available (about 75 GB)**. For the planned Unity-to-Xcode iOS workflow, **80 GiB free is a comfortable target**. A lean setup may work around 60 GiB free, while 100 GiB gives room for multiple builds and art. These are planning allowances, not vendor stated minimums:

| Use | Planning allowance |
| --- | ---: |
| Full Xcode, iOS platform/device components, temporary install space | 20–30 GiB |
| Unity Hub, one editor version, iOS Build Support | 10–15 GiB |
| Game source, imported asset cache, Xcode derived data, exported builds | 20–35 GiB initially |
| Free working headroom for updates and temporary files | 15–20 GiB |

An external SSD can hold a Unity project and large reference assets, but Xcode and macOS still use internal storage for components, caches, and temporary files. At 69 GiB free, install one Xcode version with only iOS components, one Unity editor with iOS Build Support, and keep optional simulator runtimes and Blender for later. Recheck free space after each installation. Apple's [Xcode components guide](https://developer.apple.com/documentation/Xcode/downloading-and-installing-additional-xcode-components) explains that components are downloaded separately and can be removed later; Unity's [iOS setup guide](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/iphone/getting-started/ios-environment-setup) requires iOS Build Support.

No backend, ads SDK, analytics SDK, payment SDK, or multiplayer service is required for the private prototype.

## 2. Repository layout to create when implementation begins

```text
NicktoonsRacingIOS/
  Assets/
    Game/
      Art/{Characters,Karts,Tracks,UI,VFX}/
      Audio/{Music,SFX,Voices}/
      Data/{Racers,Tracks,Items,Cups,Difficulty,Tuning}/
      Prefabs/{Karts,Pickups,Items,UI}/
      Scenes/{Boot,Menu,Race,Tracks}/
      Scripts/{Core,Vehicle,Race,Items,AI,UI,Persistence,Input}/
      Tests/{EditMode,PlayMode}/
  Packages/
  ProjectSettings/
  Docs/{TrackSheets,AssetLedger,ReferenceCaptures}/
  README.md
```

Unity generated `Library/`, `Temp/`, build exports, and user settings are ignored. Commit `Packages/` and `ProjectSettings/` to lock dependencies. Use GUID stable asset references and avoid renaming serialized IDs after saves exist.

## 3. Runtime architecture

```text
Touch / Gamepad ──> InputAdapter ──> KartCommand ──> KartMotor
                                            │             │
                                       ItemController   RaceProgress
                                            │             │
                                      EffectSystem     RaceDirector ──> HUD
                                            │             │
                                       AI adapters    SaveService
```

- `KartCommand`: normalized steer [-1,1], throttle [0,1], brake [0,1], and edge/held actions for jump, item, boost. Player, AI, replay, and test drivers emit the same command.
- `KartMotor`: authoritative velocity, turn, jump, slide, ground state, collision response; takes a stat config and current effects. Avoid direct transforms from UI or item code.
- `RaceProgress`: checkpoints, lap count, progress distance, wrong way and respawn eligibility. Track scene supplies path graph and safe waypoint data.
- `RaceDirector`: state machine `PreRace/Countdown/Racing/Finishing/Results/Paused`, placements, cup scoring, qualification, and interruption handling.
- `ItemDirector`: weighted grant by rank, seeded RNG, one slot policy; item definitions create reusable projectiles, hazards, shields, status effects, or warps.
- `AIController`: same kart commands from path following and tactical decisions. AI has no hidden physics privileges.
- `SaveService`: versioned JSON or binary data with atomic file replacement, schema migration, corruption fallback, and local only storage. Do not use player name or likeness in keys; use stable IDs.
- `AudioDirector`, `CameraRig`, `HUDPresenter`: subscribe to events. Gameplay model must run with visuals disabled for automated simulation.

### Data contract sketch

```text
RacerDefinition { id, displayNameKey, prefab, portrait, stats, unlockRule }
TrackDefinition { id, scene, cupId, lapCount=3, checkpointGraph, itemSet, minimap, music }
CupDefinition { id, orderedTrackIds[4], points=[10,7,5,3,1,0], unlockRule }
ItemDefinition { id, family, targetRule, duration, cooldown, rankWeights[6], visuals, audio }
GameSaveV1 { schemaVersion, completedCups, availableDifficulty, unlockedIds,
             bestLapByTrack, bestRaceByTrack, settings, inProgressCup }
```

Keep content data in ScriptableObjects; export a JSON manifest during builds so every referenced asset is audited. Validate unique IDs, track checkpoint connectivity, cup references, item weights, and unlock reachability in an editor validation command.

## 4. Track pipeline

1. Capture a PS1 track reference sheet: version, video timestamp, 2D route, branch points, landmark screenshots, lap time samples.
2. Blender or Unity ProBuilder graybox at 1 Unity unit = 1 m. Use splines for road and AI centerlines. Mark each required checkpoint and allowed shortcut route.
3. Add item/token/pad placement and run a three lap race with debug route visualization.
4. Model art as modular road, barriers, props, and background. Keep collision simpler than visible geometry. Use atlases and shared materials.
5. Bake lighting where practical; use limited realtime lights, LOD groups, occlusion and pooled effects. Build minimap from route data.
6. Capture a device lap, compare corner cadence and landmark positions with PS1 reference, then adjust route scale and handling together.

Track build gate: valid lap both normal and shortcut paths; no exploit via reverse/respawn; six AI finish 20/20 seeded races; no persistent stuck point; stable frame rate on target device.

## 5. Performance and device targets

The intended minimum is iOS 16 and a device selected by the team after availability check; **do not promise a specific old device before testing**. Landscape 16:9 through notched iPhone ratios and 4:3 iPad. Default 60 fps, dynamic quality down to 30 fps floor on the oldest supported device. Physics at a fixed 60 Hz if measured feasible. Target frame budgets: ≤16.7 ms current phone, ≤33.3 ms minimum phone during six kart action; avoid sustained thermal throttling in a 20 minute run. Use Unity Profiler, Xcode Instruments, and on device GPU capture as needed. Treat build size and memory as measured budgets in the slice, not guesses.

Graphics defaults: URP forward rendering, Metal, ASTC textures, 1–2K key character textures, small atlased prop textures, static batching, pooled projectiles/particles, transparent overdraw limits, baked track lighting, and scalable shadow distance. Never use heavy post processing to reproduce PS1 fuzz; visual readability is more important.

## 6. Verification strategy

Automated tests should guard logic that is easy to break and expensive to spot manually:

- Cup score, ties, difficulty thresholds, unlock transition, and save migration.
- Checkpoint graph and lap anti cheat, including reverse crossings, branch paths, and respawn.
- Boost capacity, blue/red token increments, leakage, partial spend, and pause behavior.
- Item slot, immunity, shield, timed effects, and safe warp placement.

Device test matrix: smallest supported iPhone, a current iPhone, and iPad; touch and controller; fresh install and resumed app; airplane mode; incoming interruption; repeated background/foreground; low battery mode; 20 minute thermal run. Record build hash, OS, device, track, fps distribution, memory, and crashes. No need to test every art variant in every build; test representative heavy track and all race logic at milestones.

## 7. Milestones and deliverables

| Stage | Deliverable | Exit gate |
| --- | --- | --- |
| 0. Reference and setup | Confirm PS1 source build, footage, asset ledger; Unity/Xcode device deploy; choose oldest test device. | Blank app launches on iPhone; first track sheet has evidence. |
| 1. Handling prototype | Graybox loop, player kart, touch/gamepad, camera, checkpoint/lap HUD. | Three laps complete consistently; steering usable on phone. |
| 2. Vertical slice | Reptar Raceway graybox, five AI, tokens/boost, one item box, two item families, results/save. | All acceptance checks in `GAME_DESIGN.md` that apply to one track; 20 seeded races finish. |
| 3. Core game | All item families, three cups, 12 graybox tracks, three difficulties, Fun and Time Trial. | Full progression works from fresh save to final cup. |
| 4. Content pass | Confirmed roster, art/audio, course landmarks, polish, accessibility, relay. | PS1 comparison sheets complete; 20 minute device performance pass. |
| 5. Optional local play | iPad two player versus and relay, two controllers. | Two human input streams and split view remain stable on device. |

Estimates depend heavily on asset fidelity and team size. Use milestone gates rather than calendar promises until the first track and kart are measured. Original character and track content is the largest production workload. Local multiplayer should not delay a strong single player race.

## 8. Public release path and rights

The private prototype can use the documented Nicktoons theme as a design target, but a public release needs a rights review. Apple says apps must have rights to protected third party content and may request [authorization documents](https://developer.apple.com/help/app-review/before-submitting-for-review/complete-review/). Replacing only names is insufficient if characters, designs, music, dialogue, branded locations, or promotional material remain recognizable. Releasing an original kart racer calls for newly created characters, world designs, track layouts, story, names, logos, art, audio, and marketing, or a license from the relevant rights holders. A lawyer should review the proposed public assets and branding before submission. This plan is production guidance, not legal advice.

The code split makes conversion manageable: `Game/Art`, `Game/Audio`, `Game/Data`, and track scenes are replaceable while kart movement, race scoring, save logic, and UI behavior remain. Keep an asset ledger with `assetId`, creator, source, license/permission, permitted use, replacement status, and approval evidence. Use placeholder IDs like `racer_01` and `track_01` in runtime data; human facing names live only in localization/content files.

