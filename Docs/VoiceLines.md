# Original race reactions

Record new performances in the actors’ own voices. Aim for half a second to one second per line, mono WAV, no music or reverb. Leave a beat before the second voice in paired lines.

Add approved takes to `prototype/Assets/Game/Resources/RecordedVoices/`. Use the numeric slot below, for example `0_cheer.wav` and `0_hurt.wav`. Each file is optional. Including a take enables it for that racer. Missing takes stay silent. The old synthetic clips are no longer loaded.

| Slot | Delivery | Direct hit · cheer | Taking damage · hurt |
|---|---|---|---|
| 0 | Delighted, rising | Fuck yeah! | Oh, barnacles… shit! |
| 1 | Slow, surprised | I hit ’em? Hell yeah! | Ow. What the hell? |
| 2 | Scrappy | Damn, I’m good! | Aw, crap! |
| 3 | Smug | Eat my dust, jerk! | You little shit! |
| 4 | Dry | Bloody brilliant. | Bloody hell! |
| 5 | Two voices | Nailed it! / Damn right! | My end! / My ass! |
| 6 | Understated | Hell of a shot. | Damn. That hurt. |
| 7 | Competitive | Kiss my bumper! | Son of a bitch! |
| 8 | Breathless | Holy shit, yes! | Oh, come on! |
| 9 | Rapid back-and-forth | Boom! / Hell yeah! | Your fault! / Bullshit! |
| 10 | Nervous squeal | Damn, that worked! | Oh shit, oh shit! |
| 11 | Giddy laugh | Ha! Gotcha, sucker! | Ow, my damn head! |
| 12 | Low, clipped | You’re toast. | Fuck. |

Only successful individual attacks earn a cheer. Blocks, misses, and global attacks earn none. Hurt reactions take priority if both happen in one frame.
