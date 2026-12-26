#!/bin/bash
cd "$(dirname "$0")/Template" || exit 1
exec bash Tools/dev.sh run
