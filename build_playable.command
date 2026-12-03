#!/bin/zsh
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_DIR="$SCRIPT_DIR/prototype"
UNITY_EDITOR="/Applications/Unity/Hub/Editor/6000.3.7f1/Unity.app/Contents/MacOS/Unity"
XCODE_PROJECT="$PROJECT_DIR/Builds/PlayableIOS/Unity-iPhone.xcodeproj"
LOG_FILE="$PROJECT_DIR/Logs/playable-export.log"

if [[ ! -x "$UNITY_EDITOR" ]]; then
  print -u2 "Unity 6000.3.7f1 was not found."
  exit 1
fi

mkdir -p "$PROJECT_DIR/Logs"
export DEVELOPER_DIR=/Applications/Xcode.app/Contents/Developer

print "Creating all four Cup 1 tracks, then exporting an iPhone Xcode project..."
if ! "$UNITY_EDITOR" -batchmode -quit \
  -projectPath "$PROJECT_DIR" \
  -executeMethod PlayableRaceBootstrap.CreateAndExportPlayableIos \
  -logFile "$LOG_FILE"; then
  print -u2 "Unity did not finish the export. Recent log output:"
  tail -n 80 "$LOG_FILE" >&2
  exit 1
fi

if [[ ! -d "$XCODE_PROJECT" ]]; then
  print -u2 "The Xcode project was not created. Recent log output:"
  tail -n 80 "$LOG_FILE" >&2
  exit 1
fi

print "Export complete. Opening the playable project in Xcode..."
open "$XCODE_PROJECT"

# Keep the source milestone in the private repository after Unity validates it.
if git -C "$SCRIPT_DIR" diff --cached --quiet; then
  git -C "$SCRIPT_DIR" add .gitignore AGENTS.md README.md PLAYABLE_BUILD.md Docs build_playable.command \
    prototype/Assets/Editor prototype/Assets/Scenes prototype/Assets/Game \
    prototype/Assets/Game.meta prototype/Packages prototype/ProjectSettings
  if ! git -C "$SCRIPT_DIR" diff --cached --quiet; then
    git -C "$SCRIPT_DIR" commit -m "Animate boost pickups and shield and shorten pickup respawn"
    if ! git -C "$SCRIPT_DIR" push origin main; then
      print -u2 "The local commit succeeded, but GitHub push did not. The race build is unaffected."
    fi
  fi
else
  print "Existing staged Git changes found; skipping the automatic commit."
fi
