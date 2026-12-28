# Original race reactions

The prototype includes 26 original Sound-generated reactions for 13 racer slots, with two speakers for each duo. The [listening reel](Previews/RaceReactions.wav) follows the table in order, cheer then hurt. The words below are the script. Slot 9’s second hurt voice sounds like “Woo, shit!” in this take. These performances use original voices, with pitch, timing, and level edits. They are not recordings of the TV cast.

Unity loads only the selected racer’s reactions from `prototype/Assets/Game/Resources/RecordedVoices/` during countdown. To replace a take, use a dry mono WAV with the same filename, such as `0_cheer.wav` or `0_hurt.wav`. Missing takes stay silent. Hurt interrupts a cheer and the dedicated voice channel pauses with gameplay.

For a public release, review the explicit language and replace any franchise-specific dialogue alongside the original racer redesigns.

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

## Finish reactions

Race for Fun and Cup play one reaction after the finish cue. First uses a win take, second and third use the cheer, and fourth or lower uses a loss take. Time Trial skips placement dialogue. The six new mono 24 kHz files use the same slot IDs with the suffixes `_win.wav` and `_lose.wav`.

| Slot | First | Fourth or lower |
|---|---|---|
| 9, one member of the pair | We won! | You… dammit! |
| 10 | I won? I won! | Oh shit, can we start over? |
| 12 | Lights out. I win! | Who the hell taught you to drive? |

Sound blocked other requested takes. The remaining ten slots use their existing cheer and hurt recordings. Some of those lines refer to an attack. For a dedicated recording pass, check that the words fit the result, both voices in a pair are represented, and the line is audible over the result cue.
