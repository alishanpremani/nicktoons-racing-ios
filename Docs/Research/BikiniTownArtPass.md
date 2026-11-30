# Bikini Bottom Blowout: town bend art study

## Reference and limits

The user supplied `Docs/youtube vids/Screenshot 2026-11-30 at 12.18.06 AM.png`. It matches the local full PS1 longplay `Docs/youtube vids/videoplayback.mp4` around 14:58–15:02, immediately before the checkerboard into lap 3. The image is an enlarged low-resolution frame. It is useful for **silhouette, palette, ordering, and camera composition**; it cannot establish exact mesh topology, textures, dimensions, or an overhead route. No PS1 frame pixels are imported into the Unity runtime.

## What the screenshot actually shows

| Layer | Visible PS1 cue | This source pass |
| --- | --- | --- |
| Road | Dark, broad gray pavement bending left, with uneven pale sand edges and little lane paint | The last ~18% of Bikini's provisional route uses a dark road with rounded sand banks outside the collider. Small, almost flat road marks add wear without creating obstacles. |
| Left side | Large violet coral/rock arch with kelp seen through its opening | A two-leg, rounded violet arch with a crown and kelp cluster sits beyond the left road edge near route fraction 0.855. |
| Center-left | Huge saturated blue asymmetrical T-like building with rounded shoulders and circular details | A layered blue civic landmark with broad horizontal shoulder, side buttresses, roof lobes, blue surface art, and separate porthole meshes sits near route fraction 0.908. |
| Right side | Tall coral-red cylindrical upper structure on a gray-blue lower base with a small arched door | A red tower, gray base, recessed arched doorway, portholes, and side rib sits near route fraction 0.934. |
| Distance | A stacked blue, purple, and turquoise underwater town skyline | A ring of distant blue/purple round towers and roof forms gives the bend more depth. The sky and fog retain the saturated cyan atmosphere. |
| Chase kart | Stimpy's red-and-white rear figure in a low blue open buggy with chunky dark wheels and bright yellow upper rear rail | Stimpy gets a lower rear deck, yellow rail/uprights, blue rear corners, silver fins, fuller back/arms, and hands at the wheel. Other drivers receive steering arms where missing. |
| Frame | Kart centered low, roughly a quarter of the source 4:3 width; road and town dominate the picture | The follow camera moves from 8 m/5 m/62° to 6.5 m/3.8 m/58° to enlarge the kart and lower the view. This is a provisional iPhone framing change and must be checked for clipping. |
| HUD | Warm orange/yellow outlined Time, place, and Lap at top; round character/item portraits near lower corners | Top Time, ordinal place, and Lap now use warm outlined type with smaller secondary item, speed, and boost readouts. Mobile touch buttons prevent a direct copy of the lower portrait layout; portrait art remains a later task. |

## Geometry and material implementation

- `PlayableRaceBootstrap.BuildBikiniTownLandmarks` places the town set across the last bend, just before the start/finish line. Objects are scenery meshes with no collision and sit beyond the road collider. Sand banks begin at about 16.5 m lateral offset; major buildings sit farther away.
- The blue town landmark uses original `Assets/Game/Art/Textures/UnderseaTownBlueAlbedo_v1.png`, generated for this project from a prompt for blue cartoon stucco, soft shading, sparse porthole rings, and dark linework. It is not a cropped PS1 screenshot. Texture tiling and seams still need a phone check.
- `RacerVisualFactory` changes only visible kart/driver meshes. Kart physics and collision envelopes remain shared across racers. The low blue Stimpy buggy is a chase-view reconstruction study, not a verified model replica.
- The last-bend staging uses approximate route fractions because the video lacks a reliable overhead map. The bend, landmark sizes, and placement need calibration from a side-by-side iPhone screenshot taken at the same approach as the PS1 frame.

## Device acceptance checks

1. On Bikini Bottom Blowout, approach the finish on lap 2. The violet arch, blue civic landmark, and red tower should be visible in that order and remain distinct rather than merging into one wall.
2. The sand bank edges must remain outside the drivable road; the kart must never pass through a giant town prop that appears to block the lane.
3. Select Stimpy and capture the chase view at the same bend. The red back, blue chassis, yellow rear rail, and chunky black wheels should read separately at phone size.
4. Check that the lower camera does not clip the kart, arch, or road on bends and during LOOK BACK, jumping, or close traffic.
5. Confirm the warm HUD type remains legible against cyan sky and dark road, the minimap is readable, and the circular touch controls do not obscure the kart.
6. Report a screenshot from the iPhone at this bend. Use it to adjust landmark scale, camera framing, palette, and road edge shape before spending time on tiny details.

## Remaining art work

The larger shapes should improve recognition, but the current game still uses code-built primitive scenery and character geometry. A closer PS1 match needs a measured overhead route, dedicated modeled buildings and rocks, per-racer textured faces and rear poses, authored road-edge meshes, shadow/material tuning, and a real portrait/icon set. The low-resolution longplay alone cannot prove every detail. Prioritize chase-view silhouettes and landmarks over small texture marks.

**App Store counterpart note:** the recognizable Bikini Bottom course identity, Stimpy likeness, town silhouette, and any future licensed portraits require original replacement designs for a public game. The camera, scenery placement tools, layered-material workflow, and HUD rendering approach can be reused with original art.
