# Bikini Bottom Blowout — playable Cup 1 study

## Reference and route limits

Primary reference: local PS1 longplay, `Docs/youtube vids/videoplayback.mp4`, Bikini chapter starting around 12:50, plus the user's still `Docs/youtube vids/Screenshot 2026-11-30 at 12.18.06 AM.png`. Frames sampled across an entire lap show this sequence:

| Approximate time after chapter start | Visible landmark |
| --- | --- |
| 0–12 s | Checkered line, short timber crossing with high brown sides and cross planks; sand and kelp beyond. |
| 13–19 s | Dark overhang, then gray road between pale sand and a tall reed/timber fence. |
| 20–33 s | Purple/blue rocky cave entrance and dark blue tunnel interior. |
| 34–47 s | Open gray road, sparse turn markers, reed fence, green verge and orange/black grate. |
| 48–60 s | Violet rock arch, colorful town, blue T-shaped porthole structure and red tower before the next line. |

The footage is a chase view and does **not** establish an exact overhead route, turn radius, or scale. The 16-point `BikiniCoursePoints` loop is still a playable interpretation. Landmark route fractions are approximate timing matches, not claims of exact PS1 geometry. The still supports the town palette and large silhouettes but cannot establish their plan positions.

## Playable implementation and this art pass

- Scene: `Assets/Scenes/BikiniBottomBlowout.unity`; race ID: `bikini_bottom_blowout_hd_study_v1`. Three laps, 12 checkpoint gates, eight physical racers, 13 art identities, items, boost, reverse view, race HUD and controls.
- Bridge moved near route 0.065–0.115 and made into a short contiguous timber deck with substantial rails/posts. A dark first overhang follows. The larger blue cave and its dark road are now around 0.34–0.52, with overlapping rock vaults and shoulders rather than flat cube roof panels.
- The approach uses a tall irregular reed fence; the open section has pale organic sand banks, green silt berms, kelp/coral clusters, and isolated black/yellow turn markers. The town keeps the prior violet arch, blue porthole structure, red tower, and blue/purple distant silhouettes.
- Road is mid gray outside the cave; sand is warmer and less white. The alternating tall colored barrier was changed to a low sand/stone edge for this track while retaining its collider. The course is now 28 m wide and uses a smoothed spline; checkpoints follow the regenerated centerline. Most scenery remains non-colliding, while visible bridge rails are solid.

## Focused December 2026 visual pass target

The local longplay at 12:50–15:05 provides a reliable **order of visual cues**, not exact measurements or textures. The next source pass concentrates detail where the chase camera sees it, keeping every substantial roadside silhouette beyond the 14 m road half-width with a visible clearance margin.

| Reference time | Chase-view target | Geometry and material direction |
| --- | --- | --- |
| ~12:50 | Short timber crossing with tall rough brown sides | Continuous full-width deck, uneven cross planks, layered posts and rails, readable wood color bands. |
| ~13:05 | Broad charcoal road, rope/reed fence left, pale sand right | Dark road wear, irregular low sand banks, denser fence rhythm with gaps and varied height. |
| ~13:20–14:20 | Violet boulder mouth into a nearly navy cave | One clear opening framed by irregular rock masses, layered deep blue/purple surfaces, darker interior depth, no cave pieces inside the driving corridor. |
| ~13:35–14:50 | Green silt mounds, white flecks, orange/black grate | Sculpted low mounds and sparse coral/kelp clusters rather than repeated primitive ovals. Keep route cues visible at race speed. |
| ~14:58–15:02 | Violet arch, oversized saturated blue T-shaped building, tall red tower | Stage the three silhouettes at distinct depths and heights, with portholes and a denser lavender/blue distant skyline. |

The source footage is 502×360. It supports silhouettes, colors, and sequence, but cannot establish exact mesh topology or the overhead route. The visual pass therefore uses original, editable game geometry and materials rather than imported PS1 pixels.
- Art is generated as editable Unity scene geometry/materials. The PS1 footage and screenshot are used as visual reference; no source textures, meshes, audio, or pixels are imported into the scene.

## Remaining fidelity work

1. Record a full lap with a visible minimap or map screen to derive turn order, track width and landmarks by arc distance; then replace the provisional spline.
2. Author a small set of sculpted, low-poly rock, bridge, fence and building meshes with uneven silhouettes, UVs and baked material variation. Primitives still make many faces too smooth or regular.
3. Add original hand-painted seabed/rock textures and underwater distance fog, then tune palette and contrast on iPhone in the same corners shown by the reference.
4. Convert small repeated props into GPU-instanced meshes or combined static batches before increasing foliage density. Check frame time and draw calls on the physical phone.

## App Store counterpart

Rename the course and replace Bikini Bottom and SpongeBob-specific architecture, character references, and recognizable layout/signage with an original underwater town. Keep the generic racing idea, sand/kelp ecosystem, bridge and cave progression, using original models and artwork. The current PS1-inspired silhouette study is for the private prototype.

## Next source art pass, awaiting phone build

The December 5 pass adds a darker painted blue-violet cave surface, a warm entrance lip, black-and-white bridge chevrons, seven rounded porthole homes on the town approach, and slow motion on selected kelp and sea flowers. All seven homes were checked against the full sampled route, not just their local placement points: the nearest centerline distance is 31–37 m, leaving at least 17 m beyond the 14 m road half-width before the home's own dimensions. The road and checkpoint spline remain unchanged. Check the texture tint, chevron visibility, and town composition on the physical iPhone after the next requested export.

The next town pass references the local longplay's 14:59 chase frame: a low warm stucco storefront with a red-and-cream striped awning appears before the giant blue T silhouette and coral-red tower. The storefront has two road-facing portholes, a shadowed entrance, a scalloped canopy edge, and low kelp/coral planters. Amber coral accents now break up the dark cave wall, and aged horizontal bands give the red tower a more readable height. These objects use original geometry and existing material workflows; they do not change the road mesh, checkpoints, or physical barriers. Check canopy readability and the shop-to-T-to-tower sequence on iPhone. Small decorative pieces are non-colliding and remain outside the 14 m road half-width.

The initial town preview made the shop blend into bright sand, so the storefront now has a darker rose stucco tint, a taller body, and a wider, higher-contrast striped canopy. Bikini-only sun intensity, ambient light, sand tint, fog, and procedural sky exposure have been reduced toward the local footage's muted tan and blue-cyan balance; the other three tracks keep their prior lighting. A 2,000-point route sample puts the store center 31 m from the nearest centerline. Even an 8.5 m bounding radius for the raised canopy/roof leaves 8.5 m beyond the 14 m road half-width. Recheck on iPhone because the final tint depends on device color and tone mapping.
