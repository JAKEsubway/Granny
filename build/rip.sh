#!/usr/bin/env bash
# Runs on GitHub Actions. Everything is logged to /tmp/run.log, which is pushed back.
set -x
W=$GITHUB_WORKSPACE
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
gh release download -R AssetRipper/AssetRipper -p '*linux_x64*' -D /tmp/ar
cd /tmp/ar && for f in ./*; do case "$f" in *.zip) unzip -q -o "$f";; *.tar.*) tar xf "$f";; esac; done; ls -laR /tmp/ar | head -40
EXE=$(find /tmp/ar -type f -name 'AssetRipper.GUI.Free' | head -1)
chmod +x "$EXE"
cd "$(dirname "$EXE")"
nohup "$EXE" --port 8999 --headless > /tmp/ar.log 2>&1 &
UP=0
for i in $(seq 90); do curl -s -o /dev/null http://127.0.0.1:8999/ && UP=1 && break; sleep 2; done
echo "server up=$UP"; cat /tmp/ar.log | head -50
B=http://127.0.0.1:8999
curl -s -X POST $B/Settings/Update -d ScriptExportMode=DllExportWithRenaming -d EnableStaticMeshSeparation=on -d PreferOriginalTextureExtension=on -o /dev/null -w "settings %{http_code}\n"
curl -s -X POST $B/LoadFile --data-urlencode Path=$W/source/v1_0_Granny.apk -o /dev/null -w "load %{http_code}\n" --max-time 3000
mkdir -p /tmp/out
curl -s -X POST $B/Export/UnityProject --data-urlencode Path=/tmp/out -o /dev/null -w "export %{http_code}\n" --max-time 5000
find /tmp/out -maxdepth 3 | head -30; du -sh /tmp/out

dotnet tool install -g ilspycmd
export PATH="$PATH:$HOME/.dotnet/tools"
mkdir -p /tmp/ref /tmp/apk
unzip -q -o $W/source/v1_0_Granny.apk 'assets/bin/Data/Managed/*' -d /tmp/apk
for d in Assembly-UnityScript Assembly-CSharp Assembly-CSharp-firstpass Assembly-UnityScript-firstpass; do
  ilspycmd -p -o /tmp/ref/$d /tmp/apk/assets/bin/Data/Managed/$d.dll -r /tmp/apk/assets/bin/Data/Managed
done

mkdir /tmp/rip && cd /tmp/rip && git init -q -b granny10-arm64-rip
P=$(find /tmp/out -maxdepth 3 -type d -name ExportedProject | head -1)
[ -n "$P" ] && cp -r "$P" Project
cp -r /tmp/ref DecompiledReference
cp /tmp/ar.log . ; find /tmp/ar -name '*.log' -exec cp {} . \;
find . -type f -size +95M -print -delete
