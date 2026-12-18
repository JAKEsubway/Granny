#!/usr/bin/env bash
# Step 2: after signing in to Unity Hub, store the license as repo secrets.
# Your email/password are typed here by you and go straight to GitHub secrets.
set -e
REPO=JAKEsubway/Granny
ULF=""
for f in ~/.local/share/unity3d/Unity/Unity_lic.ulf /root/.local/share/unity3d/Unity/Unity_lic.ulf \
         ~/.config/unity3d/Unity/licenses/UnityEntitlementLicense.xml; do
  [ -f "$f" ] && ULF="$f" && break
done
if [ -z "$ULF" ]; then
  echo "還找不到授權檔。請確認 Unity Hub 已登入；若左邊 Licenses 是空的，按 Add license > Get a free personal license，再重跑這個腳本。"
  find ~ -iname "*lic*.ulf" -o -iname "UnityEntitlementLicense*.xml" 2>/dev/null
  exit 1
fi
echo "找到授權檔：$ULF"
unset GITHUB_TOKEN
if ! gh auth status >/dev/null 2>&1 || ! gh secret list -R "$REPO" >/dev/null 2>&1; then
  echo "需要授權 gh 寫入 repo secrets：照下面顯示的代碼到 github.com/login/device 輸入"
  gh auth login -h github.com -p https -s repo -w
fi
gh secret set UNITY_LICENSE -R "$REPO" < "$ULF"
read -rp "Unity 帳號 Email: " EM
printf '%s' "$EM" | gh secret set UNITY_EMAIL -R "$REPO"
read -rsp "Unity 密碼（輸入時不會顯示）: " PW; echo
printf '%s' "$PW" | gh secret set UNITY_PASSWORD -R "$REPO"
unset PW
echo "完成！三個 secrets 已存到 $REPO。可以關掉這個 Codespace 了（記得在 github.com/codespaces 刪掉它省時數）。"
