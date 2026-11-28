# Private prototype asset ledger

| Asset group | Source / reference | Created in project | Status | Public counterpart |
|---|---|---|---|---|
| Six racer and kart blockouts: SpongeBob, Patrick, Tommy, Angelica, Darwin, CatDog | [PS1 roster/manual](https://www.videogamemanual.com/ps1/Nicktoons%20Racing%20%28USA%29.pdf) and [racer research](Racers.md); exact kart frames not yet captured | `prototype/Assets/Editor/RacerVisualFactory.cs` generates primitive meshes and materials | Private approximation; no extracted game assets | Replace names, likenesses, silhouettes, portraits, and kart designs with original work. |
| Reptar themed course blockout | Local complete PS1 video; [timestamped course notes](../TrackSheets/ReptarRaceway.md) | `prototype/Assets/Editor/PlayableRaceBootstrap.cs` generates coast, cliff, tower, tunnel, fairground, road, and boost arrows | Section order observed; route and exact art remain approximations | New theme, route, props, palette, and visual language. |
| Coconut and shield effects | [PS1 manual item description](PowerUps.md) | Runtime Unity primitives in `prototype/Assets/Game/Scripts/Race/` | Mechanics partly verified by manual; shapes and timing provisional | Original item identity and visuals. |
| Bubble, Jellyfish, and Talcum Powder | [PS1 manual item description](PowerUps.md) and local race footage | Runtime weapon scripts in `prototype/Assets/Game/Scripts/Race/` | Behavior family sourced; values and models newly made for private prototype | Replace item names, models, effects, and fiction with original concepts. |
| Gift boxes and boost diamonds | [Local footage pickup study](PickupVisuals.md) | Code-built high resolution meshes and materials in `PlayableRaceBootstrap.cs` | Color, shape, and row layout observed; package print and red pickup details unresolved | New package symbol, pickup silhouette, effects, and palette. |

No screenshots or downloaded fan meshes are used as runtime textures or models. The locally downloaded source footage is excluded from Git; it is reference material only.
