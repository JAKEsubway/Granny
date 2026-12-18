#!/usr/bin/env bash
# Step 1: open Unity Hub on the cloud desktop (see it on port 6080).
export DISPLAY=:1
export BROWSER=firefox-esr
nohup /opt/unityhub/unityhub --no-sandbox >/tmp/unityhub.log 2>&1 &
echo "Unity Hub 已啟動。去 PORTS 分頁打開 6080（Desktop），在桌面上按 Sign in 登入。"
