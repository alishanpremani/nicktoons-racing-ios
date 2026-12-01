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

- Scene: `Assets/Scenes/BikiniBottomBlowout.unity`; race ID: `bikini_bottom_blowout_hd_study_v1`. Three laps, 12 checkpoint gates, six physical racers, 13 art identities, items, boost, reverse view, race HUD and controls.
- Bridge moved near route 0.065–0.115 and made into a short contiguous timber deck with substantial rails/posts. A dark first overhang follows. The larger blue cave and its dark road are now around 0.34–0.52, with overlapping rock vaults and shoulders rather than flat cube roof panels.
- The approach uses a tall irregular reed fence; the open section has pale organic sand banks, green silt berms, kelp/coral clusters, and isolated black/yellow turn markers. The town keeps the prior violet arch, blue porthole structure, red tower, and blue/purple distant silhouettes.
- Road is mid gray outside the cave; sand is warmer and less white. The alternating tall colored barrier was changed to a low sand/stone edge for this track while retaining its collider. Scenic pieces have no colliders and sit outside the drivable road. All course spline points and checkpoint positions remain as before.
- Art is generated as editable Unity scene geometry/materials. The PS1 footage and screenshot are used as visual reference; no source textures, meshes, audio, or pixels are imported into the scene.

## Remaining fidelity work

1. Record a full lap with a visible minimap or map screen to derive turn order, track width and landmarks by arc distance; then replace the provisional spline.
2. Author a small set of sculpted, low-poly rock, bridge, fence and building meshes with uneven silhouettes, UVs and baked material variation. Primitives still make many faces too smooth or regular.
3. Add original hand-painted seabed/rock textures and underwater distance fog, then tune palette and contrast on iPhone in the same corners shown by the reference.
4. Convert small repeated props into GPU-instanced meshes or combined static batches before increasing foliage density. Check frame time and draw calls on the physical phone.

## App Store counterpart

Rename the course and replace Bikini Bottom and SpongeBob-specific architecture, character references, and recognizable layout/signage with an original underwater town. Keep the generic racing idea, sand/kelp ecosystem, bridge and cave progression, using original models and artwork. The current PS1-inspired silhouette study is for the private prototype.
