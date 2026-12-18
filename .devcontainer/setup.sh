#!/usr/bin/env bash
# Installs Unity Hub + Firefox inside the Codespace desktop.
set -e
sudo apt-get update
sudo apt-get install -y wget gpg firefox-esr xdg-utils libgbm1 libasound2 libsecret-1-0
wget -qO - https://hub.unity3d.com/linux/keys/public | gpg --dearmor | sudo tee /usr/share/keyrings/Unity_Technologies_ApS.gpg >/dev/null
echo "deb [signed-by=/usr/share/keyrings/Unity_Technologies_ApS.gpg] https://hub.unity3d.com/linux/repos/deb stable main" | sudo tee /etc/apt/sources.list.d/unityhub.list
sudo apt-get update
sudo apt-get install -y unityhub
# Let the browser hand the login back to Unity Hub (unityhub:// links)
mkdir -p ~/.local/share/applications
cat > ~/.local/share/applications/unityhub-nosandbox.desktop <<'EOF'
[Desktop Entry]
Name=Unity Hub
Exec=/opt/unityhub/unityhub --no-sandbox %U
Type=Application
MimeType=x-scheme-handler/unityhub;
EOF
xdg-mime default unityhub-nosandbox.desktop x-scheme-handler/unityhub
update-desktop-database ~/.local/share/applications 2>/dev/null || true
xdg-settings set default-web-browser firefox-esr.desktop 2>/dev/null || true
echo "SETUP DONE"
