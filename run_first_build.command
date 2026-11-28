#!/bin/zsh
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_DIR="$SCRIPT_DIR/prototype"
UNITY_EDITOR="/Applications/Unity/Hub/Editor/6000.3.7f1/Unity.app/Contents/MacOS/Unity"
XCODE_PROJECT="$PROJECT_DIR/Builds/iOS/Unity-iPhone.xcodeproj"
LOG_FILE="$PROJECT_DIR/Logs/first-build.log"

if [[ ! -x "$UNITY_EDITOR" ]]; then
  print -u2 "Unity 6000.3.7f1 was not found at $UNITY_EDITOR"
  exit 1
fi

if [[ ! -d /Applications/Xcode.app ]]; then
  print -u2 "Full Xcode was not found in /Applications."
  exit 1
fi

mkdir -p "$PROJECT_DIR/Logs"
export DEVELOPER_DIR=/Applications/Xcode.app/Contents/Developer

print "Preparing scene and exporting the iOS Xcode project..."
if ! "$UNITY_EDITOR" -batchmode -quit \
  -projectPath "$PROJECT_DIR" \
  -executeMethod PrototypeBootstrap.PrepareAndExportIos \
  -logFile "$LOG_FILE"; then
  print -u2 "Unity failed. Recent log output:"
  tail -n 60 "$LOG_FILE" >&2
  exit 1
fi

if [[ ! -d "$XCODE_PROJECT" ]]; then
  print -u2 "Unity exited but the Xcode project was not created. Recent log output:"
  tail -n 60 "$LOG_FILE" >&2
  exit 1
fi

print "Export complete. Opening Xcode..."
open "$XCODE_PROJECT"
