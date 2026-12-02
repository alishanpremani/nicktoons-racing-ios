# Held item HUD icons

The [contact sheet](item_icon_contact_sheet.png) previews the 13 original 256 × 256 transparent PNG icons used beside the item name in the iPhone HUD. Source is [`generate_item_icons.py`](generate_item_icons.py); the generated Unity assets live in `prototype/Assets/Game/Resources/ItemIcons`. Regenerate with `python3 -m pip install Pillow` followed by `python3 Docs/Art/generate_item_icons.py`.

The silhouettes follow the item names and actions documented in the [PS1 manual research](../Research/PowerUps.md): coconut, egg shield, bubble, jellyfish, talcum bottle and cloud, crouton, trashcan, gritty litter, green goo, carved totem, camera and flash, tree stump, and time machine clock. The manual provides the behavior and names; the pictograms are fresh drawings. The local gameplay video (`Docs/youtube vids/videoplayback.mp4`) was used only as general HUD placement context. No original PS1 icon pixels, textures, screenshots, or traced outlines are in these assets. These icons are a clear, high resolution prototype interpretation, not verified replicas of the original item artwork.

`RaceHud` loads the picture by `HeldItemKind` name. A held item displays both picture and text. An empty item slot, a running shield status, and Time Trial best-lap text display without a held-item picture. If an asset is missing, the item name remains readable.

| Enum item | Picture |
|---|---|
| Coconut | Brown husked coconut |
| Shield | Cyan egg and shield emblem |
| Bubble | Pale blue reflective bubble |
| Jellyfish | Pink bell and tentacles |
| Powder | Talcum bottle and white powder cloud |
| Crouton | Golden toasted cube |
| Trashcan | Metal can with lid |
| GrittyLitter | Sand pile with grains and swirl |
| Goooze | Green bouncing slime blob |
| TotemMagic | Carved totem face with rays |
| CameraFlash | Camera with bright flash |
| Stumpy | Tree stump and wood rings |
| TimeMachine | Purple clock with motion arc |

**App Store counterpart:** redraw and rename every icon whose meaning relies on a Nicktoons character or named weapon. An original game can retain general readable concepts such as a bubble trap, hazard can, shield, flash, or time warp with its own item fiction and visual language. Review the final names and art together before public release.
