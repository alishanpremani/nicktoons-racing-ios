# Future development: multiplayer rooms

**Status:** planned only. No networking or room UI is implemented in the current iPhone prototype.

## Player flow

- A player can create a room, choose a map and race settings, and invite others.
- Every room receives a unique, short code that the host can copy and share. Entering that code joins the matching room while it is open.
- A host can mark the room private (code only) or public. Public rooms can be joined through a quick **Join Random Race** action without entering a code.
- The lobby shows joined players, available slots, selected track, and a clear ready/start action. The race allows up to eight human players on one map.
- Joining and hosting should work on ordinary mobile connections without manual port forwarding or local network setup.

## Implementation requirements

- Use a hosted room/relay service to create rooms, issue collision-resistant codes, list or match public rooms, and connect players. Keep the room service separate from kart physics and presentation so it can be replaced later.
- Enforce eight-player capacity and reject duplicate or expired codes. Expire empty rooms automatically; decide whether the host can transfer ownership when leaving.
- Synchronize race start, kart movement, checkpoints/laps, items, hits, finishing places, and results. Give each player authority over their own input while the session validates race state and item outcomes.
- Handle a dropped connection with a short reconnect window and show clear lobby/race messages when a room closes or fills.
- Test room creation, shared-code joins, random public joins, full eight-player races, disconnects, and simultaneous item use across real networks.

## Decisions for the multiplayer milestone

- Whether empty slots are filled by AI racers, and whether AI can be added after human players leave.
- Whether guests can join a race already in progress or only the lobby.
- Whether public rooms use the host's chosen track/settings or a matchmaking preset.

**App Store counterpart:** room codes, public matchmaking, and eight-player races are reusable systems. Replace the private prototype's licensed characters, tracks, item names, art, and music before release.
