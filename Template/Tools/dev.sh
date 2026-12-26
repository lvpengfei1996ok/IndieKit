#!/bin/bash
set -euo pipefail
source "$(dirname "$0")/env.sh"
mode="${1:-check}"
case "$mode" in
  doctor|build|test|check|full|run|editor|proof|export) ;;
  *) echo '用法  bash Tools/dev.sh doctor|build|test|check|full|run|editor|proof|export'; exit 2 ;;
esac
name=BeaconDemo
engine="$("$GODOT" --version)"
sdk="$(dotnet --version)"
echo "Godot $engine  /  .NET $sdk"
[[ "$engine" == 4.8.stable.mono.* && "$sdk" == 10.0.405 ]] || { echo '工具版本错误，请查看 README.md'; exit 1; }
for file in Main.tscn Content/level.json "$name.csproj" Tests/.gdignore packages.lock.json Tests/packages.lock.json; do
  test -f "$file" || { echo "缺少 $file"; exit 1; }
done
if [ "$mode" = doctor ]; then exit 0; fi
log="$(mktemp -d "$PWD/.work/$mode.XXXXXXXX")"
echo "日志  $log"
step() {
  local dest="$log/$1.log"
  shift
  if ! python3 Tools/timed.py 180 "$@" >"$dest" 2>&1 || grep -Eq '^(SCRIPT ERROR:|ERROR:|Unhandled exception)' "$dest"; then
    tail -12 "$dest" >&2; exit 1
  fi
}
if [[ "$mode" != test ]]; then
  step build dotnet build "$name.csproj" -p:RestoreLockedMode=true
  tail -5 "$log/build.log"
  mkdir -p "$log/home"
  step import env HOME="$log/home" "$GODOT" --headless --language en --path . --editor --import
fi
case "$mode" in
  build) exit 0 ;;
  editor) exec "$GODOT" --language en --path . --editor ;;
  run) exec "$GODOT" --path . ;;
esac
step rules-build dotnet build Tests/Rules.csproj -p:RestoreLockedMode=true
step rules dotnet Tests/bin/Debug/net10.0/Rules.dll
grep '^INDIE_RULES_OK ' "$log/rules.log"
if [ "$mode" = test ]; then exit 0; fi
verify() {
  local tag="$1"; shift
  step "$tag" env HOME="$log/home" INDIE_CAPTURE="$log" "$GODOT" --path . "$@" --quit-after 240 -- --verify
  grep '^INDIE_SCENE_OK' "$log/$tag.log" || { tail -30 "$log/$tag.log"; exit 1; }
}
verify scene --headless --audio-driver Dummy
if [ "$mode" = proof ]; then
  verify window --audio-driver Dummy
  test -s "$log/start.png" && test -s "$log/complete.png"
fi
if [ "$mode" = full ] || [ "$mode" = export ]; then
  step stress dotnet Tests/bin/Debug/net10.0/Rules.dll --stress
  grep '^INDIE_STRESS_OK' "$log/stress.log"
fi
if [ "$mode" = export ]; then
  template="$KIT_ROOT/export/templates/macos.zip"
  test -f "$template" || { echo '请先运行框架的 python3 setup.py --export'; exit 1; }
  tdir="$log/home/Library/Application Support/Godot/export_templates/4.8.stable.mono"
  mkdir -p "$tdir"; ln -s "$template" "$tdir/macos.zip"
  dest="$(mktemp -d "$PWD/Builds/macOS.XXXXXXXX")"
  step export env HOME="$log/home" "$GODOT" --headless --language en --path . --export-release macOS "$dest/$name.app"
  exe=$(/usr/libexec/PlistBuddy -c "Print :CFBundleExecutable" "$dest/$name.app/Contents/Info.plist")
  test -x "$dest/$name.app/Contents/MacOS/$exe"
  step smoke env -u DOTNET_ROOT -u DOTNET_CLI_HOME HOME="$log/home" "$dest/$name.app/Contents/MacOS/$exe" --headless --audio-driver Dummy --quit-after 15
  grep '^INDIE_READY Profiles' "$log/smoke.log"
  step rebuild dotnet build "$name.csproj" -p:RestoreLockedMode=true
  echo "$dest/$name.app"
fi
echo "通过  $mode"
