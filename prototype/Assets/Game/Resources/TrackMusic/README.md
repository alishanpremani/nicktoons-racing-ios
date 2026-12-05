# Private prototype music library

These `.ogg` files are compressed copies of the user's downloaded FLACs in
`Docs/Music/`. The FLACs are source files; the game loads only the copies here.
This franchise music is for the private prototype. An App Store counterpart
needs original compositions or music licensed for distribution.

| Game moment | Unity resource path | Source track |
| --- | --- | --- |
| Home page | `TrackMusic/Menu/ShoppingMallNine` | Black/White — Shopping Mall Nine |
| Race | All clips in `TrackMusic/Race/` | Every city/town track in the three downloaded soundtracks, including day/night and alternate versions |
| 1st place | `TrackMusic/Results/VictoryTrainer` | Black/White — Victory! (Trainer) |
| 2nd or 3rd place | `TrackMusic/Results/Route4Summer` | Black/White — Route 4 (Summer) |
| 4th place or lower | `TrackMusic/Results/UnwaveringHeart` or `TrackMusic/Results/ColdStorage` | Black/White — An Unwavering Heart / Cold Storage |

Race files use a stable `GAME_DISC_TRACKTITLE.ogg` name. `RSE`, `DP`, and `BW`
mean Ruby/Sapphire/Emerald, Diamond/Pearl, and Black/White. Race music is
chosen independently of the map. Its current song plays to its natural end;
then the game chooses another eligible race song. The home and result tracks
loop until the player changes screens.

The editor imports these clips as streaming audio to keep memory use low.
Keep newly added source downloads in ignored `Docs/Music/`, then make an `.ogg`
copy in `Race/` or a named menu/result slot before a requested build. Do not
commit uncompressed source downloads or user feedback files.
