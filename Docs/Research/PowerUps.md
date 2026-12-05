# Nicktoons Racing PS1 — power-up reference

Source: the [U.S. PlayStation instruction manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf), printed pages 15–19. This document separates what the manual says from implementation decisions. The manual is authoritative for named behavior, but it does not specify physics constants, durations, cooldowns, drop odds, or whether every item can appear on every track. Those require PS1 gameplay capture.

## Pickup and activation rules from the manual

- Drive over wrapped gift boxes to acquire a power-up; the held item appears in the upper-right HUD. Press **L1** to use it (p. 16). The manual describes holding and releasing L1 to place talcum powder, trashcan, and Goooze (pp. 17–18). It does not specify whether an item can be swapped or how often a box respawns.
- Collect blue Speed Burst Tokens for one unit and red tokens for five. The boost bar holds ten, gradually leaks, and pressing **R1** can spend all or part of it (pp. 15–16). The manual does not give leak or spend rates.
- Colored track arrows give an automatic speed boost, with strength varying by color (p. 19). The manual does not map colors to magnitudes.

Boost tokens and track arrows are **course speed systems**, not held weapons. Gift boxes supply the held power-ups listed below. The manual does not state whether the named character-themed items are exclusive to their named character, whether all items are available on every course, or how any box chooses its item. Do not encode character exclusivity without gameplay evidence.

## Named power-ups

| Item | Manual behavior | Printed page | Unknowns / proposed implementation |
|---|---|---:|---|
| SpongeBob Bubble | Fired forward; catches an opponent and lifts them briefly to delay them. | 16 | **Unknown:** speed, homing, lift duration. **Proposal:** straight projectile with temporary lift/status and clear landing. |
| Jellyfish | Fired forward; homes in on an opponent and shocks them, disabling them briefly. | 17 | **Unknown:** targeting range, turn rate, stun duration. **Proposal:** limited steering toward the nearest valid racer ahead. |
| Darwin Coconut Launcher | Fires coconuts forward, rolling along the ground. | 17 | **Unknown:** count, speed, collision effect, lifetime. **Proposal:** forward ground projectile with impact slowdown; keep homing off. |
| Powdered Toast Man Crouton Launcher | Fires croutons in an arc; landing disables racers within a large area. | 17 | **Unknown:** arc, radius, duration. **Proposal:** ballistic projectile plus visible area burst/status. |
| Tommy's Talcum Powder | Dropped behind; an opponent driving into it is covered and slowed. Hold L1 to drag it; release to place it. | 17 | **Unknown:** hazard lifetime and slowdown amount. **Proposal:** held rear preview, then persistent trigger with slow status. |
| Ickis' Trashcan | Dropped behind; a hit flips the can over the racer, making steering heavier. Hold L1 to drag; release to place. | 17 | **Unknown:** hazard lifetime and steering penalty. **Proposal:** rear preview plus temporary turn-rate reduction and obvious can visual. |
| Gritty Litter | Dropped behind; a racer entering it spins out, then recovers. | 18 | **Unknown:** hold/release behavior and spin duration. **Proposal:** rear hazard with controlled spin/recovery. |
| Goooze | Dropped behind; bounces before resting. A racer hitting it bounces back and forth until stopped. Hold L1 to drag; release to place. | 18 | **Unknown:** bounce count and duration. **Proposal:** bouncing rear hazard with bounded oscillating control loss. |
| Wild Thornberrys Totem Magic | Steals an opponent's held power-up. | 18 | **Unknown:** target selection, range, effect when no target has an item. **Proposal:** select the nearest active unshielded racer carrying an item anywhere in the race; consume Totem and show clear feedback if none exists. |
| Angry Beavers Fish Egg | Surrounds the racer, blocks other power-ups, and increases top speed. | 18 | **Unknown:** lifetime and speed increase. **Proposal:** timed shield plus speed multiplier; show duration. |
| Wild Thornberrys Camera Flash | Blinds every other player, whitening their view briefly. | 18 | **Unknown:** duration and AI behavior. **Proposal:** short dim/blur or high-contrast accessibility effect for human players; AI gets brief perception/handling penalty. |
| Stumpy | Drops on opponents' heads and causes every other racer to spin out. | 19 | **Unknown:** delay, duration, whether shields block it. **Proposal:** global hit event with short controlled spin and shield check. |
| Angry Beavers Time Machine | Warps the user ahead of the racer directly in front. | 19 | **Unknown:** placement distance and checkpoint handling. **Proposal:** choose a safe road position ahead without skipping required gates or creating lap credit. |

All behaviors in the middle column come from the linked PS1 manual. The proposals in the last column are implementation choices for the private prototype and should be revised against gameplay footage. No numerical duration above is a claim about the original game.

For every item, exact active time, hit/stun time, projectile speed, steering or aiming rule, target range, area radius, and acquisition probability remain unverified unless the table says otherwise. The manual's words "briefly" and "short while" do not establish seconds. Record those values from timed PS1 footage or direct play before treating them as fidelity targets.

## Item lifecycle detail

The common acquisition path is a wrapped gift box, followed by L1 activation (manual p. 16). Every item below starts from that path unless its entry says otherwise. **Manual** describes only confirmed PS1 behavior. **Prototype proposal** describes a testable implementation, including AI behavior; it is not a claim about the original game. Fish Egg is described as blocking all other power-ups (manual p. 18), but the manual does not describe each individual impact animation or what happens when a blocked item persists.

### SpongeBob Bubble (manual p. 16)

**Manual:** L1 launches a bubble forward. It captures one opponent, lifts them, and delays them briefly. The manual does not say whether it homes, pops on scenery, or continues after a miss.

**Prototype proposal:** Spawn ahead of the kart, move along the firing direction, and test the first racer collision. On an unshielded hit, suspend driving and show a lifted bubble status, then land safely and restore control. Fish Egg absorbs it and consumes the projectile. Despawn on impact, obstacle collision, or a configurable lifetime. AI fires when an opponent is roughly centered ahead and within a tested range. Capture lift time, projectile speed, and obstacle behavior from footage.

### Jellyfish (manual p. 17)

**Manual:** L1 fires it forward; it homes toward an opponent and shocks them, disabling them briefly. The manual does not define how targets are selected or whether the jellyfish can switch targets.

**Prototype proposal:** Acquire the nearest valid racer ahead at launch, steer within a bounded turn rate, and collide once. Apply a short disabled status if unshielded; Fish Egg blocks it. Despawn on hit, scenery collision, or lifetime expiry. AI fires when it has a valid target ahead. Measure steering, range, speed, disable time, and target switching from PS1 play.

### Darwin Coconut Launcher (manual p. 17)

**Manual:** L1 launches coconuts forward, rolling along the ground. The manual does not state how many coconuts one pickup fires, what exact status a hit causes, or whether a coconut rebounds.

**Prototype proposal:** Fire one ground-level projectile straight ahead per activation, with a rolling visual. On racer contact, apply a brief slowdown and impact feedback; Fish Egg blocks the hit. Remove it on hit, wall contact, or lifetime expiry. AI aims with its kart heading and fires when a racer is ahead in the same lane. Verify count, speed, bounce, collision response, and hit duration from footage.

### Powdered Toast Man Crouton Launcher (manual p. 17)

**Manual:** L1 launches a crouton in an arc. On landing it disables anyone in a large area. The manual does not define the landing target, exact blast radius, or whether the user can hit themself.

**Prototype proposal:** Calculate a forward ballistic landing point, show an impact marker, then apply one area event to racers inside a configurable radius. Fish Egg blocks the status. End the effect after the impact animation. AI fires when a cluster of opponents occupies the prospective landing zone. Calibrate arc, range, radius, friendly fire, and disable duration from footage.

### Tommy's Talcum Powder (manual p. 17)

**Manual:** Hold L1 to drag the powder behind the kart; release to place it. An opponent driving through is covered and slows. The manual does not specify whether the hazard affects multiple opponents or how long it remains.

**Prototype proposal:** On press, attach a rear preview that follows the kart; on release, place a track hazard. On an unshielded racer trigger, apply a temporary slow and visible powder; Fish Egg blocks the status. Retire the hazard after one hit or a bounded lifetime, pending footage. AI places it when pursued and while the rear road is clear of barriers. Measure persistence, trigger size, slowdown, and reuse behavior.

### Ickis' Trashcan (manual p. 17)

**Manual:** Hold L1 to drag the can behind the kart; release to place it. Contact flips a can onto the victim's head and makes steering heavier. Duration and exact steering change are not stated.

**Prototype proposal:** Use the same held rear preview and release flow. On unshielded impact, attach a temporary can visual and reduce the affected kart's turn response; Fish Egg blocks it. Remove the hazard after impact or expiry, and remove the head visual when the status ends. AI drops it when a pursuer is close. Calibrate placement offset, persistence, steering penalty, and status duration.

### Gritty Litter (manual p. 18)

**Manual:** Dropped behind the racer. A victim driving through spins out, then recovers. Unlike talcum powder, trashcan, and Goooze, the manual does **not** explicitly say to hold and release L1 for this item.

**Prototype proposal:** Place a rear hazard on activation. On unshielded contact, run a bounded spin state and then restore normal steering; Fish Egg blocks it. Remove the hazard on hit or lifetime expiry. AI drops it when another racer is close behind. Verify whether hold/release is actually supported, how the spin looks, and how long both hazard and status last.

### Goooze (manual p. 18)

**Manual:** Hold L1 to drag it behind; release to place. The hazard bounces and then settles. A victim bounces back and forth until stopped. Bounce count, motion path, and lifetime are not given.

**Prototype proposal:** Show a rear preview, release a short bouncing hazard, then let it rest on the road. On unshielded contact, apply a controlled lateral oscillation that decays to a stop; Fish Egg blocks it. Remove after impact or expiry. AI places it with a pursuer behind, avoiding a release point off road. Calibrate bounce physics, persistence, victim motion, and status end from footage.

### Wild Thornberrys Totem Magic (manual p. 18)

**Manual:** Steals an opponent's power-up. The manual gives no targeting rule, range, or result if no opponent holds an item.

**Prototype proposal:** On L1, choose the nearest active unshielded opponent with a held item anywhere on the track, transfer that item to the user, and clear the target's slot. If no one carries a stealable item, consume the Totem and show “NO ITEM TO STEAL” instead of silently retaining it. Fish Egg blocking the transfer, global search, and consumption on failure are prototype choices because the manual does not specify these rules. AI uses Totem only while some rival has an item. Verify target priority and shield interaction from PS1 play.

### Angry Beavers Fish Egg (manual p. 18)

**Manual:** On use, an egg surrounds the racer, blocks other power-ups, and increases top speed. The manual does not give a duration, speed multiplier, or whether it can be broken by one hit.

**Prototype proposal:** Start a timed shield and top-speed bonus together; show an obvious surrounding visual and remaining time. Reject incoming weapon statuses while active and remove both effects together at timeout. AI activates before likely contact or on a straight where the speed bonus helps. Verify timing, speed change, stacking, and whether any weapon bypasses it.

### Wild Thornberrys Camera Flash (manual p. 18)

**Manual:** On activation, every other player is briefly blinded by a white screen. The manual does not explain how AI racers react or whether Fish Egg blocks the visual effect.

**Prototype proposal:** Apply a brief visibility effect to human opponents and a comparable temporary perception/handling penalty to AI. Provide a reduced-flash accessibility option. The effect ends after a configurable interval. AI activates when opponents are close enough to benefit, pending evidence. Verify duration, exact overlay, AI response, and shield interaction.

### Stumpy (manual p. 19)

**Manual:** Activation affects all other racers; Stumpy drops onto their heads and causes them to spin out. The manual does not specify delay, duration, or whether Fish Egg prevents it.

**Prototype proposal:** Broadcast a global attack event, show a brief falling object above each target, and apply a bounded spin to unshielded targets. Remove each attached visual when its spin ends. AI uses it when multiple opponents can be affected. Verify timing, shield interaction, whether all opponents are always hit, and recovery time.

### Angry Beavers Time Machine (manual p. 19)

**Manual:** Warps the user in front of the racer directly ahead. The manual does not define the gap, destination safety, or behavior when already leading.

**Prototype proposal:** Find the next racer by ordered race progress, choose a clear road point just ahead, warp there, and preserve checkpoint/lap correctness. First-place racers no longer draw Time Machine from random gift boxes because no racer is ahead to warp past. A racer who takes the lead while already holding it keeps the item and sees “NO RACER AHEAD” if they try to use it; it can be used after losing the lead. This is a private-prototype distribution rule, **not verified PS1 behavior**. The effect ends after the warp and a short visual cue. AI uses it when trailing and a safe destination exists. Measure placement gap, collision protection, leading-place behavior, and any cooldown.

## Current prototype compared with the manual

| System | Current code | Difference / next action |
|---|---|---|
| Gift boxes and item use | `ItemBox`, `ItemHolder`, `MobileKartInput`, and `AIDriver` support one held item, touch activation, and AI activation. Unassigned boxes draw from all thirteen named item types with provisional rank weights. | PS1 pickup distribution and item odds remain unknown. Current numbers are playtest tuning, not recovered game data. |
| Blue/red tokens and reserve | `BoostToken` grants 1 or 5; `BoostReserve` caps at 10, leaks, and is spent while boost is held. | Core manual rules are present. Current leak/spend rates are provisional. |
| Coconut | `CoconutProjectile` travels straight and level, with a rolling visual and impact slowdown/stun. | Forward nonhoming behavior matches the manual. Impact slowdown, 1.2-second stun, 28 m/s speed, and five-second lifetime are prototype tuning, not sourced PS1 values. |
| Fish Egg | `ItemHolder` grants four seconds of shield against item hits, adds a provisional 1.18× top-speed multiplier, and displays three rotating cyan rings. | The speed bonus now matches the manual's rule in kind; exact multiplier and duration remain unverified. Replace placeholder rings with a visual closer to PS1 reference once frames are available. |
| Other named items | Bubble, Jellyfish, Talcum Powder, arcing Crouton, Trashcan, Gritty Litter, Goooze, Totem Magic, Camera Flash, Stumpy, and Time Machine now have first-pass behavior. AI can use all types. Powder, Trashcan, and Goooze show a non-triggering rear preview while ITEM is held, then place that same hazard on release. Gritty Litter still drops on press because the manual does not specify holding it. AI deploys rear hazards immediately. | Durations, ranges, odds, status effects, visual art, and warp safety require PS1 frame study and device tuning. The preview uses the current placeholder trap art; its exact drag distance and appearance remain unverified. |
| Track boost arrows | Colored automatic boost pads exist on the provisional route. | Record PS1 placement and color strengths from footage for a fidelity pass. |

**App Store counterpart note:** the public game needs original item names, visual/audio assets, and character fiction, including distinct replacements for Stumpy, Totem Magic, Fish Egg, and the themed projectiles. The projectile, shield, hazard, status, steal, flash, and warp systems can be adapted after an original combat design pass.
