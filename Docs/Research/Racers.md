# PS1 racer and kart reference

Status: **candidate roster cross-checked against the manual; twelve racers now have directly inspected PS1 selection frames**. This sheet concerns the PlayStation version of *Nicktoons Racing*. Do not substitute PC, GBA, GBC, or arcade roster details for PS1 evidence.

## Sources and evidence rules

- The [US PlayStation instruction manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf), especially printed pages 12–14, names several racers, describes character selection, and calls the Mystery Rider's vehicle a sleek black car. It does not give dimensions, color sheets, or kart statistics by character.
- A [Dailymotion gameplay upload labeled PS1](https://www.dailymotion.com/video/x8mofr5) has a retrieved description listing 13 character chapters. The uploader also calls the footage “PS1, PC,” so the page alone does not prove every frame comes from PS1. An [independent YouTube uploader’s indexed description](https://www.youtube.com/watch?v=QN6Vm0TR12Q) lists the same 13 characters with different chapter times; its direct page could not be fetched here. The YouTube timestamps are useful leads, while the table uses the Dailymotion chapter list retrieved directly from its page. Capture and inspect actual PS1 frames before specifying kart geometry or treating names missing from the manual text layer as final.

The manual's named power-ups are **themed item names**, not proof that only the named character may collect or use each item. Its general instruction says players collect power-ups by driving over wrapped gift boxes and activate the held power-up with L1. It does not state character locks or personal weapon rules. **Inference for implementation:** use a common item pool unless PS1 gameplay capture demonstrates restrictions. The present prototype already follows that rule.

## Candidate PS1 selection roster from uploader chapters

The chapter times below come from the retrieved Dailymotion uploader description, not independent frame inspection. “Manual item association” means a name attached to a power-up in the manual; it does not imply an exclusive character ability.

| Selectable entry | Uploaded video chapter | Manual item association | Kart identity established so far |
| --- | --- | --- | --- |
| Tommy Pickles | 02:49 | Tommy's Talcum Powder | Olive buggy and purple bumper visible in local selection frame at 02:12. |
| Angelica Pickles | 03:54 | None named for her | Pink rail car visible in local selection frame at 02:14. |
| Arnold Shortman | 04:46 | None named for him | Wide football head and wood-colored tall-nosed kart in local selection frame at 02:16. |
| Helga Pataki | 06:00 | None named for her | Tall pink side panels and tan front in local selection frame at 02:17. |
| Eliza Thornberry | 07:06 | Wild Thornberrys Totem Magic and Camera Flash are franchise themed | Yellow square safari kart in local selection frame at 02:19. |
| Darwin Thornberry | 08:16 | Darwin Coconut Launcher; Wild Thornberrys items also franchise themed | Olive safari jeep visible in local selection frame at 02:21. |
| CatDog | 09:33 | None named for CatDog | Tall gray-green vehicle and paired heads visible in local selection frame at 02:22. |
| Daggett & Norbert Beaver | 10:53 | Fish Egg, Stumpy, and Time Machine are Angry Beavers themed | Paired entry with brown log-like kart in local selection frame at 02:24. |
| SpongeBob SquarePants | 00:00 | SpongeBob Bubble | Deep-blue open kart visible in local selection frame at 02:26. |
| Patrick Star | 01:25 | None named for him | Red-and-white kart visible in local selection frame at 02:28. |
| Ickis | 12:19 | Ickis' Trashcan | Purple pointed-ear figure on green bug-like kart in local selection frame at 02:29. |
| Stimpy J. Cat | 13:35 | Gritty Litter | Red-and-white figure in dark blue kart in local selection frame at 02:31. |
| Mystery Rider (uploader labels this Plankton; identity not confirmed by manual) | 14:45 | None named for the rider | Manual confirms a sleek black car. Shape details pending frame capture. |

The [manual's power-up pages 16–19](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) also name Jellyfish, Powdered Toast Man Crouton Launcher, and Goooze without assigning them to a selectable racer in the item descriptions.

## Six-racer visual reference from the local PS1 recording

The local `Docs/youtube vids/videoplayback.mp4` is 502×360. I captured the selection preview for the six current Unity racers at the timestamps below. The linked crops are **reference frames only**, not runtime textures or HD art. The vehicles show perspective and volume, but the recording cannot prove whether every character part is a mesh or a directional sprite plane. Code-built three-dimensional figures are a workable prototype approach; their front and rear views still need comparison. The available selection frames show mainly the **front**; clean rear, side, and chase-camera views for all six remain unverified.

| Racer | Direct PS1 frame | Front silhouette and colors | Kart details visible in selection | Rear/side/chase evidence and model priority |
| --- | --- | --- | --- | --- |
| Tommy | [02:12](../References/Racers/Tommy_PS1_selection_02m12s.png) | Very large pale round bald head, tiny hair marks, turquoise shirt, red/orange shoes. | Olive-green squat buggy, purple curved front bumper, oversized black tires, upright sides. | Rear/side unknown. Current generic kart needs green/purple body and larger wheel mass; head should dominate the driver silhouette. |
| Angelica | [02:14](../References/Racers/Angelica_PS1_selection_02m14s.png) | Bright yellow hair with wide two-sided pigtails and purple ties; small pink/purple torso. | Dusty-pink ornate body with high curved side rails, light blue front band, dark wheels. | Rear/side unknown. Wide pigtails and tall pink rails are the recognition cues from chase distance. |
| Darwin | [02:21](../References/Racers/Darwin_PS1_selection_02m21s.png) | Dark brown head, long tan muzzle, small dark hair/cap, ears extending sideways. | Olive safari jeep front with upright grille, two round headlamps, dark blue oversized tires. | Rear/side unknown. The tall jeep grille and tan muzzle matter more than small facial detail. |
| CatDog | [02:22](../References/Racers/CatDog_PS1_selection_02m22s.png) | Two visibly separate upright heads: taller golden Dog on one side and shorter orange Cat on the other. | Tall gray-green boxy vehicle with rectangular windshield/front, dark tires. | Rear/side unknown. Both heads must stay separately visible above the vehicle from the chase camera; a split nose alone does not capture the PS1 silhouette. |
| SpongeBob | [02:26](../References/Racers/SpongeBob_PS1_selection_02m26s.png) | Broad yellow square body with dark pores and very large white/blue eyes. | Deep-blue open frame and oversized blue tires; rounded orange/yellow front pod. | Rear/side unknown. Keep the square porous body taller than the chassis and make the blue frame readable from behind. |
| Patrick | [02:28](../References/Racers/Patrick_PS1_selection_02m28s.png) | Tall pink star point, wide pink arms, green waistband/shorts. | White/silver pointed front with red side panels and oversized dark wheels. | Rear/side unknown. The pointed star silhouette and red/white kart should replace a generic pink sphere on a standard chassis. |

These details are visible in the cited front-facing selection crops. They are not sufficient to claim exact vehicle dimensions, rear artwork, animation frames, or true sprite/mesh topology. The source is too small for reliable eye, badge, or printed texture reconstruction; those should be newly drawn at HD resolution and checked on-device.

### Second roster art pass: local PS1 selection frames

These newly inspected frames support the other six visible selection entries. The image is small and predominantly frontal; rear bodywork and exact materials are inferred for the code-built models. The Mystery Rider is shown as a question-mark slot at this point in the recording, so its private black-car study uses only the manual's broad description.

| Racer | Frame | Directly visible identity cues | Current HD study |
| --- | --- | --- | --- |
| Arnold | [02:16](../References/Racers/Arnold_PS1_selection_02m16s.png) | Very wide yellow football head and tan/brown tall front vehicle. | Wide head and hair wings; wooden radiator and side walls. |
| Helga | [02:17](../References/Racers/Helga_PS1_selection_02m17s.png) | Yellow side hair, pink outfit, pink/red high-sided kart with tan nose. | Tall pigtails, brow, pink rails and gold hood. |
| Eliza | [02:19](../References/Racers/Eliza_PS1_selection_02m19s.png) | Orange side hair, glasses, yellow safari-like square kart. | Red pigtails and glasses, yellow square nose and red side stripes. |
| Daggett & Norbert | [02:24](../References/Racers/Beavers_PS1_selection_02m24s.png) | Brown furry figure(s) above a brown/tan log-like chassis. The low resolution does not separate both faces reliably. | Two separate beaver figures visible from behind on a log deck. |
| Ickis | [02:29](../References/Racers/Ickis_PS1_selection_02m29s.png) | Purple small figure with large pointed ears and yellow eyes; rounded green vehicle front. | Ear and eye silhouette above a green bug nose. |
| Stimpy | [02:31](../References/Racers/Stimpy_PS1_selection_02m31s.png) | Red and white round face with large blue nose, dark blue kart and yellow front lamps. | Blue kart and broad red/white cat with prominent blue nose. |

## Per-racer implementation briefs

These are **asset briefs**, not claims that the PS1 vehicle art has already been reconstructed. “Manual” refers to the US PlayStation manual above; “upload” refers to the two gameplay descriptions above. Every private prototype racer needs a selection portrait, readable driving figure, its own kart visual, rear and side chase-view checks, steering/hit/boost poses, and a data entry. Do not add racer-specific performance values until they are measured or deliberately marked as proposed tuning.

### Tommy Pickles — *Rugrats*

The manual names Tommy and the Tommy-themed talcum powder item; the upload has a Tommy chapter. Capture his face, seated driving pose, and the kart's front, side, and rear separately. Build a private driver figure, kart mesh, portrait, and small HUD icon, with the item association recorded as theme only.

### Angelica Pickles — *Rugrats*

The manual names Angelica, and the upload gives her a separate chapter; no Angelica-named item appears in the manual's item list. Capture how her silhouette and kart differ from Tommy rather than recoloring one vehicle. Build her own figure, portrait, and kart art on the shared kart controller.

### Arnold Shortman — *Hey Arnold!*

The Dailymotion chapter labels Arnold as a Hey Arnold! racer; the manual text layer used here does not independently confirm his name. Verify a PS1 selection frame, then capture head silhouette, seat position, and vehicle geometry. His proposed asset package is a separate portrait, driver visual, kart visual, and standard driving reactions; no personal item is established.

### Helga Pataki — *Hey Arnold!*

Both upload descriptions list Helga as a separate entry; the manual text layer does not establish her. Confirm the PS1 select slot and capture how her figure and kart differ from Arnold's. Give her independent portrait, figure, and kart assets; leave performance and any personal weapon unspecified.

### Eliza Thornberry — *The Wild Thornberrys*

The manual names Eliza, and the upload has a separate chapter. The manual also names franchise-themed Totem Magic and Camera Flash, without stating that Eliza alone uses them. Capture Eliza's driving pose and her kart's silhouette from multiple angles; build an independent portrait, figure, and kart visual.

### Darwin Thornberry — *The Wild Thornberrys*

The manual names Darwin and the Darwin Coconut Launcher. Capture Darwin's figure proportions and how he occupies his kart; a generic human seating pose may be unsuitable. Build a dedicated driver pose and portrait, then a separately matched kart mesh. The current coconut behavior is provisional and does not establish a character lock.

### CatDog — *CatDog*

The upload lists CatDog as one entry. Before modelling, confirm the PS1 select frame and record whether both ends of the character remain visible from the chase camera, plus how the body fits the kart. Build one racer entry with a purpose-built driver figure and kart; the manual item text has no CatDog-named item.

### Daggett & Norbert — *The Angry Beavers*

The manual names the pair together, and the upload gives them one chapter. Determine from PS1 frames whether one or both beavers are visible while driving and how the kart accommodates them. The manual's Fish Egg, Stumpy, and Time Machine are franchise themed; implement one combined selection entry and a paired visual arrangement only after frame confirmation.

### SpongeBob SquarePants — *SpongeBob SquarePants*

The manual names SpongeBob and the SpongeBob Bubble, and both uploads list a separate chapter. Capture the full kart profile and the character's seated proportions; a portrait alone will not make the chase view recognizable. Build a separate driver figure, kart visual, portrait, and reactions while keeping the bubble in the shared item system unless gameplay establishes exclusivity.

### Patrick Star — *SpongeBob SquarePants*

The manual and uploads list Patrick separately. No Patrick-named item appears in the manual's power-up list. Capture Patrick's driving silhouette and compare his kart to SpongeBob's; use independent driver, kart, and portrait assets rather than a color variant.

### Ickis — *Aaahh!!! Real Monsters*

The manual names Ickis and Ickis' Trashcan. Capture small-driver seating, how much of Ickis is visible above the chassis, and the kart's wheel/body proportions. Build a distinct driver figure and kart, with a separate trashcan icon/effect only when that item is implemented.

### Stimpy J. Cat — *The Ren & Stimpy Show*

The manual names Stimpy and the Gritty Litter item; the uploads list a separate chapter. Capture Stimpy's seated shape, face readability, and the kart's profile from rear and side views. Build a dedicated portrait, figure, and vehicle art; the item name remains a theme association, not an exclusive skill.

### Mystery Rider — identity not established by the manual

The manual says this opponent drives a sleek black car and withholds the rider's identity. The upload descriptions label the chapter Plankton, but that identification needs an inspected reveal or selection frame before entering it as a confirmed PS1 fact. First capture the black car's silhouette, then the rider and unlock presentation. Keep this racer locked in the prototype data until its actual availability rule is verified.

## Selection behavior established by the manual

- In one-player modes, left/right cycles racers and confirm selects one.
- Two-player mode lets Player 1 choose first, then Player 2; Player 1 can undo before Player 2 confirms.
- One-player relay permits up to three racer selections. Two-player relay alternates selections up to three each.
- The manual introduces the Mystery Rider as a recurring opponent whose identity is revealed by reaching the end of the game. The precise selection unlock rule is not established by the cited manual text. Both gameplay upload descriptions include a Mystery Rider chapter; confirm selection access in captured frames.
- The manual does not document character-specific speed, handling, or weight values. Any initial stat differences in Unity must be marked as tuning proposals, not recovered PS1 values.

## Current prototype art

The Unity art factory now builds thirteen **code-built visual studies**: SpongeBob, Patrick, Tommy, Angelica, Darwin, CatDog, Arnold, Helga, Eliza, Daggett & Norbert, Ickis, Stimpy, and the Mystery Rider. The latter is a black masked approximation, because only the manual's sleek-black-car description is established. The first twelve draw on directly inspected selection frames. A scene-side visual donor system allows the expanded roster to use the same six-kart race physics and rotating selection preview. These are newly made meshes, not extracted PS1 models or finished sprite art; all rear and side silhouettes need phone checks.

The December 5 source pass adds a swept kart shell, softer body edges, more defined character points/ears, and secondary motion for hair, ears, tails, arms, and paired heads. Fresh source renders of all thirteen front and rear views are in `Docs/Previews/Racers/`. The visuals remain simple material and mesh studies; their shared buggy understructure still differs from the distinctive PS1 vehicle designs. The next art stage should use these previews to choose one racer for a fully modeled, textured, rigged benchmark before applying that quality bar to the roster. The updated source has passed editor compilation but has not yet been exported to the iPhone.

## Asset capture checklist for one faithful private race

1. Choose the first playable racer and two or more AI rivals from the verified roster. Use the existing six-racer race size.
2. For each chosen racer, capture a clean front, side, rear, and driving pose from PS1 selection/race footage; annotate timestamp and source. Record silhouette, head/body proportions, pose, main colors, wheels, chassis, exhaust, and any kart emblem separately.
3. Capture each kart's driving motion: wheel turn, bounce, boost, hit, and finish reaction. Mark what is visible and leave unseen angles unknown.
4. Create private prototype art from the references. Track each generated/modelled sprite or mesh in an asset ledger with source, creator, file path, and rights status. Do not label footage screenshots or unverified reconstructions as original game assets.
5. Add a racer data entry (`id`, display name, prefab, portrait, kart visual, voice placeholder, unlock state, and provisional stats). Keep handling/item code independent of racer identity.
6. Compare on-device chase view and selection portrait against the recorded PS1 frames; revise silhouettes before multiplying the asset work across all 13 entries.

**App Store counterpart note:** the roster's recognizable character silhouettes, names, colors arranged as character identifiers, distinctive kart shapes, and any later portraits, emblems, or voices need newly designed original counterparts for a public game. The rotating preview, selection controls, visual-swap architecture, physics, race rules, and animation state system can be reused with those replacements. Keep the PS1 frame crops as private research references; do not ship them as textures.
