# First iPhone 17 build

The starter Unity project is in [`prototype/`](prototype/). It contains an editor command that creates a minimal ground, cube, light, and camera scene, then exports an iOS Xcode project. It does not contain Nicktoons assets or game logic. The Unity editor script compiled and ran successfully on 2026-11-27, creating `prototype/Assets/Scenes/Prototype.unity` and `prototype/Builds/iOS/Unity-iPhone.xcodeproj`. Later export-setting changes in the Unity script have not yet been recompiled; the current exported Xcode project has those settings applied directly.

## Toolchain status

- Xcode 26.6 and Unity 6.3.7f1 with iOS Build Support are now installed. After installation, the Mac had about 52 GiB free.
- Full Xcode is now the active developer directory.
- The first Unity scene and iOS export are complete. The user reported a successful Xcode build on the connected iPhone 17 on 2026-11-28. App launch and appearance are not yet confirmed.
- The original Unity export selected manual provisioning. The current Xcode project has been corrected to automatic signing; quit and reopen Xcode to reload the file before choosing an Apple team. Future exports request automatic signing from Unity.
- The user selected the physical iPhone rather than **Any iOS Device**. Xcode has now written an Apple team ID into the app target settings. Future Unity exports use that same team ID.
- An unsigned `xcodebuild` from the restricted Codex environment could not finish Unity IL2CPP because local socket access was denied (`System.Net.Sockets.SocketException (13): Permission denied` in `prototype/Logs/xcode-retry-2.log`). The user's regular Xcode session successfully built the project.

## Finish setup on the Mac

1. In a normal Terminal, run `sudo xcode-select --switch /Applications/Xcode.app/Contents/Developer`, then `sudo xcodebuild -runFirstLaunch` and `xcodebuild -version`.
2. Run `unity projects add "$HOME/nicktoons racing/prototype"`, then `unity open "$HOME/nicktoons racing/prototype"`. The CLI warning that an unregistered project is opening as a file path is harmless; adding it just removes that warning.
3. Sign in to Unity and activate a Personal license if Hub prompts. Keep only one Xcode and Unity version and avoid optional simulator runtimes. A physical iPhone 17 is the primary test device.

## Create and deploy the first build

1. Quit Xcode if it is open, then reopen `prototype/Builds/iOS/Unity-iPhone.xcodeproj`. The private prototype bundle ID is already set to `com.alishanpremani.kartprototype2026`; there is no need to edit it or pick a provisioning profile.
2. Connect the iPhone 17 with a cable, unlock it, and tap **Trust** if the phone asks.
3. In Xcode, click the blue **Unity-iPhone** project icon in the left sidebar. In the middle pane, under **TARGETS**, click **Unity-iPhone**. Click **Signing & Capabilities** near the top. Leave **Automatically manage signing** checked. In the **Team** menu, choose your name or **Personal Team**. If there is no team, use **Xcode → Settings → Apple Accounts** to add your Apple account, then return here.
4. Near the top left of Xcode, next to the ▶ button, choose **Unity-iPhone** and then the connected **iPhone 17**. Press ▶. If Xcode offers **Register Device**, click it. If iPhone asks for Developer Mode, enable it under **Settings → Privacy & Security → Developer Mode** and follow the restart prompts.
5. Confirm the phone shows a sky background, gray ground, and cube. Record the iPhone iOS version and any build errors.

The first device build verifies the toolchain only. The kart controller, race scene, and touch UI come next.
