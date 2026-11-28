# Source notes: PlayStation Nicktoons Racing

## Source hierarchy

1. [US PlayStation instruction manual, SLUS-01047](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf): primary source for modes, controls, rules, power-ups, and progression. The PDF is a hosted scan of the original manual.
2. [Chicago Gaming arcade manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf): primary source for the twelve track names and grouping, but it documents the arcade cabinet, **not** the PS1 build. Confirm order and geometry against PS1 gameplay before treating its track list as exact PS1 data.
3. [PS1 full game footage](https://www.youtube.com/watch?v=IJewuPVrCEQ): visual reference for camera, layouts, timing, and presentation. Footage is a secondary observation, not proof of internal rules.
4. [PlayStation Museum release entry](https://playstationmuseum.com/index.php/product/slus-01047/): corroborates PS1 release, 1–2 players, twelve tracks, five race types, and developer/publisher metadata.

## Verified PS1 rules from its manual

| Area | Original behavior |
| --- | --- |
| Race | Six racers total; a cup contains four tracks, each a three lap race. |
| Cup scoring | 1st–6th: 10, 7, 5, 3, 1, 0 points. Highest total after four races wins. |
| Cup unlocks | First cup initially available; later cups unlock through prior cup results. Easy/Medium/Hard unlock in sequence. |
| Difficulty qualification | Easy top 3, Medium top 2, Hard 1st. Manual also states falling below third in points fails qualification; exact mid cup enforcement should be checked in play. |
| Modes | Cups, Time Trial, Race for Fun, Versus, Relay, and bonus content. Relay switches among up to three selected characters after each lap. |
| Boost | Blue token adds one burst unit; red adds five. Ten units fill the bar. Stored boost leaks over time. Player can spend some or all stored boost at any time. |
| Drift | Jump while turning and hold the jump button to power slide; release to stop. Manual does not say drifting itself grants boost. |
| Items | Gift boxes grant an item; item use is a separate action. Some hazards can be held behind the kart then released. |
| Other | Colored track arrows grant an automatic speed boost. |

The PS1 controls are accelerate, brake/reverse, steer, item, boost, and jump/slide. The manual calls out menu and pause behavior. See pages 5, 8–20 of the [PS1 manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf).

## Racer reference list

The PS1 manual names Tommy, Angelica, SpongeBob, Patrick, Eliza, Darwin, Stimpy, Ickis, the Angry Beavers (Daggett and Norbert), Arnold, CatDog, and the Mystery Rider. Its character page is a layout with some paired art; the implementation database should treat each selectable racer as a separate entry only after selection screen verification. The arcade manual also lists Helga, but that does **not** establish her as a PS1 playable racer.

## Track reference list

The [arcade manual](https://www.chicago-gaming.com/manuals/NTR_Manual.pdf) lists these groups. Use as a research checklist, then capture PS1 screenshots and lap maps to validate the PS1 course set and order.

| Cup | Track 1 | Track 2 | Track 3 | Track 4 |
| --- | --- | --- | --- | --- |
| 1 | Reptar Raceway | Dam Prix | Rancid Raceway | Bikini Bottom Blowout |
| 2 | Beaver Fever | Race Madness | Nearburg Rally | Safari Speedway |
| 3 | Monster Mania | Pickles Parkway | Gritty City Circuit | Bongo Bangup |

## Item reference list

The [PS1 manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) describes: SpongeBob bubble (forward trap), jellyfish (homing stun), Darwin coconut (rolling projectile), Powdered Toast Man crouton (arc area attack), Tommy talcum powder (rear slow hazard), Ickis trashcan (rear steering penalty), Stimpy gritty litter (rear spin hazard), Goooze (bouncing rear hazard), Wild Thornberrys totem (steal item), Angry Beavers fish egg (shield and speed), camera flash (global visibility attack), Stumpy (global spin), and time machine (warp ahead). The implementation plan groups these by behavior rather than writing one bespoke physics system for each.

## Open verification tasks before calling this a faithful recreation

- Capture every PS1 course start, minimap, shortcut, item location, arrow, and finish line; the arcade track list alone is insufficient for track geometry.
- Measure lap time, kart speed, acceleration, drift radius, boost decay, boost duration, collision response, camera field of view, and item stun lengths from direct PS1 play or frame counted video.
- Check roster size, racer performance differences, exact cup tie break, item probabilities, AI aggressiveness, and whether bonus events differ from the arcade version.
- Record region and build number for every observation; PS1, PC, and arcade behavior should never be mixed silently.

