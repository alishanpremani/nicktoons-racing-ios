# Phase 3 · Combat and longer circuits

[Weapon guide](PineappleUpgrades.md) · [Powered art](PoweredWeaponRoster.png) · [Driver profiles](Roadmap.md#4-driver-individuality--implemented-tune-on-device) · [Finish dialogue](VoiceLines.md#finish-reactions)

## Measured lap times

The four regenerated layouts retain 28 m roads. Each has a new record key so a time set on a shorter circuit stays separate. Elapsed time includes the start from the grid. The last two columns show the first split of the AI-controlled player slot in an eight-kart pack.

| Circuit | Centreline | Solo | Easy | Hard |
|---|---:|---:|---:|---:|
| Reptar Raceway | 1,160.1 m | 50.7 s | 46.1 s | 54.3 s |
| Dam Prix | 1,081.6 m | 46.9 s | 44.5 s | 54.3 s |
| Rancid Raceway | 1,091.4 m | 47.7 s | 41.6 s | 53.8 s |
| Bikini Bottom Blowout | 1,104.9 m | 48.3 s | 42.8 s | 53.1 s |

The mean solo lap was 48.4 seconds. The target of roughly 50 seconds applies at neutral speed. Difficulty offsets, boosts, combat and Time Machine skips can move an individual split well outside this window. For the next tuning pass, take the median of three flying laps on each course with the same driver. Record warp-assisted times separately. Prioritize Dam Prix if it stays short.

The fourth split could previously show 0.0 when a Time Machine copied a rival's lap number without recording the elapsed time on the current lap. In the seven-lap regression, a warp crosses the line at 94.2 s after a third split ending at 72.2 s. The fourth split now reads 22.0 s with a WARP label. The seven splits sum to 164.1 s. Any entire skipped laps show WARP without an invented time. A same-lap hop leaves the clock running.

## Difficulty and handling

The neutral unboosted target is 22.47 m/s (about 50.3 mph). The neutral absolute horizontal cap is 75 mph. Easy, Medium and Hard offset both player values by +5, 0 and −5 mph respectively. Time Trial uses neutral speeds. Full fruit gives +3 mph to the drive target without raising the safety cap. Damage can still slow a powered kart.

Each driver has 15 points. Three is the baseline for each stat. Apply the following changes per point away from it, with the sign reversed below three.

| Stat | Physics change per point | Feel |
|---|---|---|
| Accel | +7.5% of base acceleration | Quicker starts and recovery after braking or hits |
| Turn | +5.5% of both base turn rates | More heading change for the same steering input |
| Weight | +20 kg from 180 kg | More inertia in kart contact. Engine acceleration is set separately |
| Grip | +9% of base lateral recovery | Less sideways slip after steering |
| Drift | +0.06 slide turn multiplier and +2 percentage points retained speed | Tighter slides with less speed lost |

A separate speed rating would stack with the difficulty gap and fruit. The longer straights would reward a fast driver continuously. Before adding a sixth stat, compare clean laps for all 13 drivers on both tight and open courses. If needed, trial a small speed tradeoff against acceleration with equal point budgets.

Hard pilots seek turbo pads and tokens, scan lanes every 75 ms instead of 110, carry more speed through bends and advance weapon decision timers 1.32 times as fast. Six of seven rivals aim for a timed start. They still pay for boost and use the normal item pool. If Hard remains easy for a human, prioritize exit-speed planning and saving fuel for overtakes. Compare victory margins and pass counts before increasing the handicap.

## Verification

These samples used Unity Editor play mode with a fixed physics step and accelerated rendering. They do not measure phone performance or predict a human win rate.

| Check | Result |
|---|---|
| CourseLengthCheck.Verify | Four layouts passed edge, recovery, ramp, grid, gate and waypoint checks |
| DriftPlayCheck.Run | 50 assertions covering drift, pickups, cap, weapon variants and gold resources |
| PowerPlayCheck.Run | 26 assertions including delayed trap contacts after 25 seconds, fast reveal, reflection and two-hop warps |
| ProjectilePlayCheck.Run | 11 assertions including a live Jellyfish collecting a token and weapon, hitting across the lap seam, interception, fan direction and unobstructed flight |
| LapTimingCheck.Run | Five assertions including the seven-lap regression, same-lap hop, skipped laps and restart |
| RacePaceCheck.Run | 29 assertions covering AI, draft, warnings, fruit, presentation and camera cuts |

CombatSimulation.Solo, Run and Hard each cycled all four scenes. Pack windows lasted 115 seconds per scene. All eight karts cleared the first lap in all eight windows. The default Easy sample counted 76 item uses and 87 successful hits, including multi-target effects. Hard counted 66 uses and 72 hits. The longest sampled continuous stun was 1.5 seconds. One Hard racer on Rancid took two impacts less than 1.3 seconds apart. Watch for repeated loss of control there. No window saw more than one Camera Flash, so these samples cannot validate repeated flash spacing. The harness counts estimated warning episodes. Assess missed or false warnings on device.

## Next phone session

- With and without an active cup, check the larger track picture, individual action rows and saved records. Test joystick and arrows. Slide a thumb from Boost across Fire, then tap Fire during a shuffle. Only a second deliberate press should spend the item.
- Collect ten fruit, hit a fresh crate, fire the fan in both directions and drive over a drop on the following lap. Compare pickup animation and audio for a forward shot versus a kart. Check the gold inventory under bright and dark lighting.
- Run seven laps, warp across the finish line, verify the result splits and retry. Check the finish mix in first, on the podium and after a loss, including a slot with fallback dialogue.
- Compare the solo and Hard times above against actual phone laps. Check the new Jellyfish wake, scenery response, frame pacing, long-lived trap counts and reduced motion with a full grid.
