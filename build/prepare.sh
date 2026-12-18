#!/usr/bin/env bash
# Adds managed libraries the ripped project needs but AssetRipper didn't copy.
set -e
P="$1"
D=$(mktemp -d)
unzip -q -o source/v1_0_Granny.apk 'assets/bin/Data/Managed/*' -d "$D"
for n in Boo.Lang UnityScript.Lang UnityEngine.Purchasing; do
  [ -f "$P/Assets/Plugins/$n.dll" ] || cp "$D/assets/bin/Data/Managed/$n.dll" "$P/Assets/Plugins/"
done
ls "$P/Assets/Plugins"
