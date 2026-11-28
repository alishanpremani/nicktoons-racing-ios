# Nicktoons Racing iOS — game design specification

Version 0.1 • 2026-11-27 • target: private faithful PS1 prototype

**Counterpart convention:** each section below has a short App Store counterpart note describing the content or design change for a future original game. These notes do not change the private prototype scope.

## 1. Design goal and boundaries

Recreate the original's short, colorful six kart races and its distinct **token funded boost**: players gather tokens, choose when to spend the leaking reserve, slide through tight corners, and use one held item to disrupt other racers. The player should finish a three lap race in roughly 2–4 minutes, subject to calibration against the PS1 game. Use landscape touch controls as the primary iOS interaction and support external controllers.

The first complete playable version includes 12 tracks, three cups, Easy/Medium/Hard, Race for Fun, Time Trial, local records, unlocks, and a one player relay. iPad local versus/relay is a later feature. Bonus events are optional until they are documented from PS1 play. No monetization, accounts, or online services are in scope.

**Fidelity rule:** preserve documented structure and abilities. Where the manual does not provide exact values, start with the values below, measure the PS1 reference, and revise. No invented drift boost reward: the original's boost comes from tokens and track arrows.

**App Store counterpart note:** give the public game its own title, premise, visual language, characters, courses, and audio. The token funded boost and short race rhythm can remain as design ideas, subject to final rights review.

## 2. Core play loop

`Choose mode → choose racer(s) → choose available cup/track → load → countdown → 3 lap race → results → save progress → next race/menu`.

- On each lap, players choose racing line versus detour to a red token or gift box.
- A boost reserve decays, encouraging timely use, while retaining the choice to save for a long straight.
- One item occupies one slot. The player can hold a rear hazard behind the kart and release it tactically.
- Cup score and unlock progress persist after each race. A completed cup presents ranking, points, trophy, and unlocks.

**App Store counterpart note:** replace the Krusty Krab award story and trophy imagery with an original competition theme. Retain the race flow if it still serves the new game.

## 3. Modes and progression

| Mode | Rules | Completion / persistence |
| --- | --- | --- |
| Cups | Four fixed tracks, three laps each, six racers. Score 10/7/5/3/1/0 by finish position. | Save points after each race. Award cup to highest total. Apply original qualification thresholds: Easy top 3, Medium top 2, Hard 1st. Show a clear qualification warning before the final race if needed. |
| Race for Fun | One unlocked track, three laps, five AI racers. | Show finish result; repeat or choose another track. Original trophy streak can be added after verified, behind a data flag. |
| Time Trial | One kart, three laps, no attack items or AI; boost tokens and arrows remain if present on reference track. | Save best lap and best total time per track and racer. Store a local ghost from sampled transforms if performance permits. |
| Relay | Choose up to three racers. Switch active racer at each lap crossing; retain shared race position. | Single player first. Show next racer near lap end. Verify whether stats, item, and boost persist through a switch. |
| Versus | Two human racers plus up to four AI as verified. | iPad only in initial multiplayer plan, two connected controllers; split viewport. Build after single player stability. |

Unlock data is explicit: `availableCup`, `availableDifficulty`, `availableTracks`, `unlockedRacers`, `bestTimes`. The prototype should ship with a developer option to unlock everything for QA. The player facing game follows PS1 progression. For ties in cup points, use highest count of first place finishes, then most recent race placing until the PS1 tie rule is verified.

**App Store counterpart note:** name and illustrate cups and progression independently. Reevaluate exact course order, unlock conditions, and bonus events after original tracks and characters are designed.

## 4. Racer model

Each racer entry contains `id`, `displayName`, `kartPrefab`, `portrait`, `voiceSet`, `speed`, `acceleration`, `turn`, `traction`, `weight`, `unlockCondition`, and visual identity colors. Use a common kart controller; character differences are stat multipliers with a tight range, so any pick can win. Initial tuning range: speed ±5%, acceleration ±8%, turn ±8%, traction ±8%, weight ±10% from baseline. Measure and replace with reference values where possible.

For a private faithful prototype, record the PS1 roster in [SOURCE_NOTES.md](SOURCE_NOTES.md) and add only confirmed selectable racers. A graybox can use numbered color karts before likeness art exists. Do not hardcode character names into game logic, save keys, item behavior, or UI layout.

**App Store counterpart note:** replace every Nickelodeon likeness, name, voice, kart silhouette, portrait, and biography with an original racer. Rebalance stats for the new roster.

## 5. Driving model

Use an arcade ground vehicle model with a rigid body, four suspension probes or a grounded capsule, simplified longitudinal/lateral velocity, and a single collider envelope. Fixed physics tick: 60 Hz target. Movement phases: grounded, airborne/jump, sliding, stunned, respawn, and finish autopilot.

| Parameter | Initial tuning target | Rationale / test |
| --- | --- | --- |
| Forward speed | 18 m/s baseline | Fast enough for ~2 minute races on a ~600 m course; adjust after track scale is known. |
| Acceleration | 8 m/s² from rest | Reach most of top speed in ~3 seconds. |
| Brake / reverse | 14 m/s² brake; reverse cap 6 m/s | Recover from wall impacts without trapping the player. |
| Steering | Speed based yaw, 115°/s at low speed tapering to 65°/s at top speed | Tight corners remain playable. |
| Slide | Turn input + held jump; reduce lateral grip to 0.55 baseline | Faster corner rotation, wider exit; no slide generated boost. |
| Jump | 0.35 s airtime on flat ground, cooldown 0.25 s | Sufficient visual lift to initiate slide. |
| Collision | Keep 65–85% forward speed on glancing wall hit; stronger head on loss | Avoid a frustrating full stop on phone. |
| Respawn | After 2 s off course or inverted; place on last safe waypoint | Restore heading and 60% baseline speed; 1 s item immunity. |

The reference should decide final values. Expose all numbers in a tuning asset and add a debug overlay for speed, traction, state, checkpoint, item, and boost.

### Boost reserve

- Capacity: 10 units. Blue token = 1; red token = 5, as stated in the PS1 manual.
- Initial tuning target: reserve leakage 0.12 units/s after a 1 s grace period from pickup. Boost button held spends 2.5 units/s and grants +35% target top speed; release preserves the rest. Start boost at ≥0.25 units. A player may spend partial reserve.
- Show reserve as 10 clearly segmented units. Pickups flash the segment count and use a short sound. Boost adds speed lines and engine pitch, but camera motion stays restrained.
- Track arrows are immediate speed pads with color configured strength. They do not fill the token reserve unless direct PS1 observation says so.

### Race position and lap validation

Each track has an ordered checkpoint graph with optional branch paths that rejoin. Only increment a lap after the kart crosses the start line in the forward direction having visited mandatory checkpoints in order. Rank racers by lap count, furthest validated checkpoint, then projected distance along the current segment. Reject reverse line crossings and teleport shortcuts. Show wrong way cue after 1.5 s heading against route tangent.

**App Store counterpart note:** the shared vehicle, boost, and checkpoint systems can carry over. Tune handling to the new kart designs and track dimensions; new boost token shapes and effects should fit the original visual language.

## 6. Items

Item boxes grant one randomly selected item when the slot is empty. If the slot is full, keep it and leave the box available to others. Initial box respawn target: 7 s. Item weights vary by rank, with light catch up help; never guarantee a win. The PS1 distribution is not documented, so weights are provisional. For private prototype parity, preserve named item behavior from the manual, represented with shared components:

| Behavior family | PS1 items | Implementation rule |
| --- | --- | --- |
| Forward trap | SpongeBob bubble | Projectile catches target in volume, lifts/disables briefly. |
| Homing attack | Jellyfish | Acquire nearest ahead in cone, steer at limited rate, short stun. |
| Straight / lobbed projectile | Coconut; crouton | Ground roll or ballistic arc; crouton has area effect. |
| Rear hazard | Talcum powder; trashcan; gritty litter; Goooze | Hold button to tow behind kart; release to place. Distinct slow, steer penalty, spin, bounce effects. |
| Steal / defense | Totem; fish egg | Steal a valid opponent's held item; shield blocks item effects and increases speed briefly. |
| Global / reposition | Camera flash; Stumpy; time machine | Apply limited visibility, spin opponents, or move safely ahead of next racer. |

Initial combat tuning targets: direct attack stun 0.7–1.2 s, bubble trap 1.4 s, shield 4 s, hazard lifetime 12 s, item immunity 1 s after a hit. Do not stack control loss: newer hits during immunity show feedback but do not restun. Camera flash should use a brief dim/blur overlay, not a full white screen, with an accessibility setting to replace it with an icon and audio warning. Time machine must choose a safe waypoint ahead of the next racer without skipping required checkpoints.

Item weighting proposal: front ranks mostly defense/hazards; middle mixed; trailing ranks more forward attacks and occasional warp. Seedable random generator for replayable QA. Log item grants during development.

**App Store counterpart note:** create a new item roster with original names, models, sounds, icons, and fiction. Revisit distinctive item combinations and effects as part of the public game's own combat design; reusable projectile, hazard, shield, and status code can remain.

## 7. Track design

Create 12 scenes or addressable track assets listed in [SOURCE_NOTES.md](SOURCE_NOTES.md). For each track, maintain a one page track sheet with: top down centerline, lane width, mandatory checkpoint gates, branch paths, safe respawn points, token/item/pad coordinates, hazards, landmark visibility, texture/material list, and three sample lap times (novice, competent, expert). Build each in three passes: graybox and timed race; art and navigation; optimization and reference comparison.

**First track, Reptar Raceway:** use as the handling benchmark. Graybox the actual PS1 turns and shortcuts from captured footage before detailed art. Ensure the first corner supports a useful slide, place a blue token trail on the primary line, put a red token on a meaningful detour, and give one clear item choice. These placements are provisional until reference capture.

Track shape criteria: readable bend silhouette at race speed; props outside drivable space or with clear collision; at least one alternate line where PS1 geometry supports it; shortcuts rejoin before mandatory checkpoints; no blind unavoidable collision after a jump; consistent visual marking for speed arrows and track edges.

**App Store counterpart note:** build fresh worlds and course layouts, not a renamed copy of the twelve Nicktoons locations. Reuse only the track tools, checkpoint logic, and quality criteria.

## 8. AI racers

Five AI racers use a path graph with per lane targets and lookahead steering. Each has a `RacerProfile` with speed tolerance, steering error, item aggression, recovery speed, and preferred branch. AI perceives track, item boxes, racers within a limited forward/rear range, and hazards. AI decisions update at 5–10 Hz; vehicle physics uses the same controller as the player.

- Easy: aim for a forgiving racing line, miss some boost pickups, recover slowly after impact.
- Medium: better path choice and item timing.
- Hard: close to expert line and more deliberate item use; no unearned speed above configured kart limits.
- If a kart is stuck for >2 s, reverse and turn toward path; after >5 s, safe respawn with normal penalty.
- Tune race pace using line quality and item skill, not teleporting or sudden hidden speed. Log AI lap times and finish spread over many seeded races.

**App Store counterpart note:** AI code can carry over; retrain racing lines and item decisions for new course shapes and a new item set.

## 9. Camera, HUD, and touch controls

Landscape only. Camera follows behind and above the kart, with smoothed yaw, modest speed based distance, obstacle avoidance, and a stable horizon. Initial targets: 65° vertical field of view, 5 m behind, 2.3 m above, 0.15 s positional lag. In a split viewport, tune independently and reduce far scenery.

```text
┌──────────────────────────────────────────────────────────────┐
│ 2 / 6     LAP 2 / 3         BOOST ▰▰▰▱▱▱▱▱▱▱       ITEM [icon] │
│                                                              │
│                       race view                              │
│                                                 [minimap]    │
│                                                              │
│ [steer ◀────●────▶]              [jump/slide] [item] [boost] │
│                              [brake]            [accelerate] │
└──────────────────────────────────────────────────────────────┘
```

Default touch scheme: left thumb horizontal steering zone with a visible thumb anchor; right thumb large accelerate hold area. Brake/reverse, jump/slide, item, and boost are individually reachable right side actions. Support a second scheme with left/right steering buttons and automatic acceleration. Touch targets ≥44 pt, adjusted to safe area, with draggable control placement and opacity. Pause sits top center in a safe area. Never obscure the road apex with UI. Visual cues and audio both report item acquisition, stun, incoming attack, wrong way, and lap change.

Gamepad mapping: left stick steer, right trigger accelerate, left trigger brake/reverse, face south jump/slide, face west item, right bumper boost, menu pause. Remapping in settings is desirable; touch layout customization is required. Confirm controller pairing through iOS and show the connected state in settings. On connection or disconnect, keep the race paused until a valid control scheme is active.

Menus: large illustrated cards for Play, Racer, Cup/Track, and results. A new player starts Cup 1 in at most four taps. Results show positions, points by race, running cup table, unlocked content, and obvious Continue/Retry/Exit. Save settings and progress locally without login.

**App Store counterpart note:** retain the touch and controller accessibility principles. Replace menu composition, icon art, fonts, color system, and branded language with an original interface.

## 10. Audio, art, and accessibility

Visual target: colorful low polygon 3D course silhouettes with clean modern readability, character driven karts, saturated landmarks, and restrained effects. For faithful private art, use an asset ledger with creator/source, rights status, and destination. Do not use downloaded fan assets as production assets. Retain original soundtrack and voice work only if lawful source and use are established; temporary licensed or self made placeholders are fine for the graybox.

Audio layers: engine loop by RPM, skid, collision, boost, item pickup/use/hit, lap and countdown stingers, character barks, music per course. Separate music/effects/voice sliders; mute with system silent mode policy chosen during implementation. Limit repetitive barks. Haptics: short pickup, boost onset, collision, item hit; separate toggle.

Accessibility: readable HUD text and high contrast mode, color plus shape for token and pad type, motion reduction (less camera shake/speed lines), non-flashing flash attack alternative, subtitle text for meaningful voice lines, adjustable control position/size, one touch auto accelerate option, and pause on app interruption.

**App Store counterpart note:** create or license all public art, music, sound effects, and voices. The accessibility settings and audio architecture can remain.

## 11. Screens and state flow

Boot → Profile load → Main menu → Mode → Racer/Relay team → Cup/Track → Pre race card → Loading → Countdown → Race → Results → Cup standings / Track select. Settings and credits open from Main menu; Pause offers Resume, Restart Race, Restart Cup (cup only), Settings, Exit. Confirm destructive restart. On app background, pause simulation/audio and save current cup state. Resume interrupted **race** from start of that race; retain already completed cup scores. Never silently award a finish.

**App Store counterpart note:** the state flow can remain; update story screens, title, credits, and any terms used by the public game's theme.

## 12. Acceptance criteria

- A new player can select a racer, finish a three lap race using touch only, see correct rank, and return to menu.
- Six karts can race with correct lap/checkpoint counting even when using a branch, going backward, colliding, or respawning.
- Cup points exactly follow 10/7/5/3/1/0; the next cup unlocks at the configured qualifying place; app restart retains results.
- Blue/red tokens add 1/5 units to a 10 unit bar; reserve leaks; partial boost spending works; sliding grants no boost.
- Item slot, pickup, activation, held rear placement, immunity, and shield interaction behave consistently.
- Race is playable at 30 fps minimum on the agreed oldest device, aiming at 60 fps on current test hardware, without thermal degradation over 20 minutes.
- UI is fully usable with touch and one external controller, on small iPhone and iPad landscape viewports, with safe area and interruption handling.
- Track and character data can be replaced without editing race, save, or UI code.

