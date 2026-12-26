# Source with Bash. No shell startup files or global SDK settings are modified.
cd "$(dirname "${BASH_SOURCE[0]}")/.." || return 1
KIT_ROOT="${INDIE_TOOLS:-}"
if [ -z "$KIT_ROOT" ]; then
  for parent in .. ../.. ../../..; do
    if [ -d "$parent/.indie-tools" ]; then KIT_ROOT="$(cd "$parent/.indie-tools" && pwd)"; break; fi
  done
fi
if [ -n "$KIT_ROOT" ]; then
  export DOTNET_ROOT="$KIT_ROOT/dotnet" PATH="$KIT_ROOT/dotnet:$PATH"
  export GODOT="${GODOT:-$KIT_ROOT/godot/Godot_mono.app/Contents/MacOS/Godot}"
else
  export GODOT="${GODOT:-godot}"
fi
export DOTNET_CLI_HOME="$PWD/.work/cli" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 NUGET_PACKAGES="$PWD/.work/packages"
mkdir -p .work/cli Builds
touch .work/.gdignore Builds/.gdignore
feed="$(dirname "$GODOT")/../Resources/GodotSharp/Tools/nupkgs"
if [ -d "$feed" ]; then export RestoreSources="$(cd "$feed" && pwd)"; fi
export NuGetAudit=false
export INDIE_FEED="${INDIE_FEED:-${KIT_ROOT:-$PWD/.work}/feed}"
if [ -n "${RestoreSources:-}" ]; then
  mkdir -p "$DOTNET_CLI_HOME/.nuget/NuGet" "$INDIE_FEED"
  python3 Tools/offline.py
  export RestoreSources="$RestoreSources;$INDIE_FEED"
fi
