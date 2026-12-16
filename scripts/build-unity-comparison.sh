#!/usr/bin/env bash
set -euo pipefail

root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)
target=${1:-linux}
case "$target" in
  linux) method=Linux; build_target=Linux64 ;;
  web) method=Web; build_target=WebGL ;;
  *) printf 'Usage: %s [linux|web]\n' "$0" >&2; exit 2 ;;
esac
godot=${GODOT_BIN:-godot}
unity=${UNITY_EDITOR:-"$HOME/Unity/Hub/Editor/6000.7.0f1/Editor/Unity"}
mkdir -p "$root/build/unity" "$root/unity/Assets/Resources"
"$godot" --headless --path "$root" --script res://src/adapters/inbound/godot/tools/record_excavation.gd -- \
  "$root/unity/Assets/Resources/Excavation.json"
"$unity" -batchmode -nographics -quit -projectPath "$root/unity" -buildTarget "$build_target" \
  -executeMethod "ComparisonBuild.$method" -logFile "$root/build/unity/$target.log"
