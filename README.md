# Nicktoons Racing for iOS — design package

**Status:** design specification for a private, faithful prototype. No game code or copyrighted game assets are present yet. Research checked 2026-11-27.

Start with [GAME_DESIGN.md](GAME_DESIGN.md), then [TECHNICAL_PLAN.md](TECHNICAL_PLAN.md) and [SOURCE_NOTES.md](SOURCE_NOTES.md). The game design has an **App Store counterpart note** for each major design area. These are future content and product changes, not decisions required for this private prototype.

The first build preparation is in [FIRST_BUILD.md](FIRST_BUILD.md), with a minimal Unity starter project in [`prototype/`](prototype/). The device build is pending installation of Unity and full Xcode.

## Product decision

Build a landscape iPhone and iPad kart racer that reproduces the PlayStation game's race structure, handling concepts, boost tokens, item strategy, cup progression, time trials, and relay. Preserve original character and track names only inside this private prototype. Separate all names, art, sound, and track content from gameplay code so a later public game can use wholly original content or licensed content.

## Immediate next build target

A **vertical slice**: one race on a graybox Reptar Raceway, six karts, three laps, touch and controller input, blue/red boost tokens, one item box and two items, standings, pause, and local saving. Target a real iPhone build before producing the remaining eleven tracks.

## Important assumptions

- Single player first; no online multiplayer or account system.
- Native landscape iOS app built in Unity, tested on physical iPhone and iPad.
- Two player modes in the PS1 game are represented in the design, but local multiplayer is a later milestone because split screen on a phone is poor; iPad split screen and two controllers are the candidate implementation.
- Values marked **initial tuning target** are proposed for the remake and must be tuned against PS1 reference footage or direct play. They are not claims about hidden original game constants.
- This package is an implementation design, not a grant of rights to distribute Nickelodeon content.

## Decisions still to make

1. Which iPhone and iPad models are the minimum supported test devices?
2. Can the team supply lawful private reference footage, a PS1 disc, or captured audio and screenshots for calibration? Do not add ripped assets to the repository until provenance and permitted use are recorded.
3. Should the first playable prototype use placeholder racers and props, or privately created Nicktoons likenesses? The game systems work with either.
4. Is iPad local two player required for the first playable release, or after the single player cups?

## Ready to implement when

- The Mac has enough free storage for full Xcode, Unity, their iOS modules, and build outputs. After cleanup on 2026-11-27, the workspace check showed **69 GiB free (about 75 GB)**. This is enough to try a lean setup with one Xcode and one Unity version, while retaining a working reserve. The earlier 8 GiB storage blocker is resolved.
- Full Xcode and a compatible Unity editor with iOS Build Support are installed, and a blank Unity app runs on a physical iPhone. Blender can wait until the first 3D art pass.
- The first target device is an **iPhone 17**. Confirm its current iOS version when connecting it. An iPad is needed later for iPad layout and local two player testing.
- We have a PS1 reference source for the first course and handling, or agree to build the first graybox from footage and mark differences for later correction.
- The first playable uses placeholders unless the team already has privately usable character and track assets. This does not block vehicle, race, AI, or UI implementation.

No downloads are needed to continue the design. The large development tools are needed when implementation and device testing start.

