# Kart racing development roadmap

The iPhone prototype has four courses, eight race slots, 13 drivers and 13 items. These are source changes pending the next requested device build. The public game needs original or cleared content. The [release review](ReleaseReview.md) tracks that work and the [sponsor plan](TrackSponsors.md) covers monetization. Preserve driving and replay flow. No ramp tricks or rewards for landing.

## 1. Race feel · implemented, tune on device

- **Start**. Acceleration stays automatic. Tap Boost as the countdown prompt turns gold in the last 0.50 seconds. Holding early does not arm the start. A correct tap grants 1.15 seconds at 1.45× acceleration and 1.20× target speed under the speed cap. Bots can time a start too.
- **Draft**. Stay 2–12 metres behind a moving kart for 0.85 seconds, heading nearly the same way at 8 m/s or faster. The narrow wake widens with distance. The blue bar fills, turns amber and grants 1.16× target speed for 1.3 seconds. Pull out and pass. Recharge begins 1.7 seconds after the burst ends. Brief steering corrections bleed charge. No drafting in time trials.
- **Rivals**. Five candidate lanes, staggered hazard scans, passing and drafting choices, anticipation of projectile paths, pursuit of fruit and weapons, drifting on sustained bends, and defensive use of shields and rear shots when leading. Keep the existing difficulty speed offsets. Measure overtakes, lap times and collisions before making them more aggressive.
- **Contact**. Kart mass affects how much each kart moves on contact. Wall scrapes throw sparks. Rebounds are capped. Vertical momentum comes from the launch, airborne steering is limited, and the axle extends in flight and compresses on contact. No fuel drain while airborne.
- **Acceptance**. Test auto-start, early hold and fresh tap, a close pass, crowded starts with two weight classes, ramp approach at full turbo, landing into a bend, braking, flash lockout, pause and resume. Verify arrows and joystick separately.

## 2. Art and presentation in motion · planned

- Rework the four environments in Blender after the art review. Give each a distinct silhouette, landmark sequence, light and material palette. Add spectators with reactions, waterfalls, foliage, ambient wildlife and moving scenery where appropriate.
- Improve shadows, atmospheric depth, tire marks, dust and debris by surface. Give each vehicle a distinct engine and exhaust. Add blinking and expressions, speed-sensitive camera movement and a reduced-motion setting. Preserve the instantaneous rear view.
- Compare before/after stills at the same camera positions, then profile a crowded 8-kart lap on iPhone 17. Target sustained 60 fps without obscuring hazards or controls.

## 3. Combat · partial

- **Implemented**. When a confirmed hit removes fruit, up to three single-fruit pickups fan out over 0.52 seconds. A different racer can collect them for eight seconds from impact. Blocked attacks and empty inventories produce none. No drops in solo trials. See [weapon rules](PineappleUpgrades.md).
- **Implemented**. One icon and kart-relative direction show the earliest predicted projectile impact within 1.35 seconds. Includes reflected shots, arcing explosives and crumbs. Color shifts as time runs out. Shield protection, pause and finish suppress irrelevant warnings. This is a prediction, so dodging or bouncing can change it.
- **Next**. Distinct gold artwork for each powered item, projectile interception, scenery reactions to explosions and multi-race simulations tracking hits, cooldowns, place changes and comeback rates. Check for chain stuns and false warnings.

## 4. Driver individuality · implemented, tune on device

Every driver spends 15 points. Ratings run from 1 to 5. For each point above or below 3, acceleration changes by 7.5%, both turn rates by 5.5%, mass by 20 kg from 180 kg, and grip by 9%. Drift affects turn multiplier by 0.06 and retained speed by two percentage points per step. Top speed remains difficulty-based. Equal point budgets need lap-time validation.

| Slot | Accel | Turn | Weight | Grip | Drift | Driving style | Podium pose |
|---|---:|---:|---:|---:|---:|---|---|
| 0 | 3 | 3 | 3 | 3 | 3 | Nods | Two-handed wave |
| 1 | 2 | 2 | 5 | 4 | 2 | Sways | Arms out |
| 2 | 5 | 4 | 1 | 3 | 2 | Tucks | Right fist pump |
| 3 | 4 | 3 | 2 | 2 | 4 | Glances out | Left wave |
| 4 | 3 | 4 | 2 | 5 | 1 | Looks through exit | Reaches right |
| 5 | 2 | 3 | 4 | 2 | 4 | Scans both sides | Alternating hands |
| 6 | 3 | 4 | 3 | 3 | 2 | Steady stance | Forward salute |
| 7 | 4 | 2 | 4 | 2 | 3 | Leads with shoulder | Left punch |
| 8 | 3 | 5 | 2 | 2 | 3 | Dives into turns | Open V |
| 9 | 2 | 2 | 5 | 2 | 4 | Counterbalances | Wide pumps |
| 10 | 4 | 3 | 1 | 2 | 5 | Leans into drift | Double punch |
| 11 | 2 | 3 | 4 | 5 | 1 | Heavy recoil | Sweeping arms |
| 12 | 2 | 3 | 3 | 2 | 5 | Looks at apex | Single raised hand |

The garage shows all five ratings. Paint cycles through Original, Ember, Glacier, Orchid and Night, saved independently for each slot. Verify paint after race restart and cup resume. Each slot has an individual disappointment pose for fourth or below. Check the hand positions at full lock and the podium camera before finalizing poses.

## 5. Courses and progression · planned

Build toward twelve original courses in three cups. Prototype one four-race story arc with a rival, opening challenge, mid-cup reversal and finish payoff. Add unlockable drivers and vehicle cosmetics, mirror and reverse modes, time-trial ghosts, achievements and championship records. Store times by course version, layout, laps and assistance rules. Test save upgrades and offline progress.

## 6. Events, sound and results · planned

Animated title, track flyovers and starting-grid introductions, podium sequences, and a race summary showing fastest lap, passes, hits and drift time. Build an original soundtrack, location ambience and improved effects with separate volume controls. Use the [music brief](ReleaseReview.md#original-music-milestone) before commissioning production versions.

## 7. Multiplayer · planned

[Room specification](FutureMultiplayer.md). Up to eight human drivers, public matchmaking, private shareable codes, AI backfill, reconnect, rematches and championships. Start with two devices, then eight, checking authority for fruit, projectile impacts, draft and finish order under latency.

## 8. Public release and sponsorship · gates before release

Clear or replace art, branding, voice, music, UI and course identity before sponsor outreach. Validate an offline sponsor mock-up and legibility on the original courses. Seek a direct, fixed-price cup partner first. No mandatory interstitials. Compare revenue per retained player and next-race starts against a no-ad control. Do not enable real ads before audience, creative, reporting, privacy and platform review.

## Verification before the next device test

The Unity Editor run passed 24 RacePaceCheck, 31 DriftPlayCheck and 23 PowerPlayCheck assertions. GarageSizeCheck checked all 13 driver slots at eight angles. The final 45-second sample saw all seven bots advance, drift, draft and collect fruit. This sample checks that behavior occurs. It cannot establish race balance, long-run frame rate or device responsiveness.

For the next requested iPhone test, try two contrasting drivers on the same course and difficulty. Time a gold start, follow one rival through a bend and pull out to pass. Have a rival collect a lost fruit, compare a rear warning with and without a shield and verify that the warning clears on pause. Check touch reach, garage paint persistence, crowded turn performance and finish gestures. Record track, driver, control scheme and lap times with any feedback. No iOS build or export was run for this source iteration.
