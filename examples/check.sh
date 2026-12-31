#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
source Template/Tools/env.sh
cd ../examples/gameplay
dotnet run --project Gameplay.csproj
cd ../voice
python3 -B voice.py lines.json
python3 -B -m unittest -v test_voice.py
