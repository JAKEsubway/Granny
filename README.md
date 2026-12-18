# Granny 1.0 → Android arm64 重建

原版 Granny 1.0 APK 是 Unity 5.6.3 Mono（只有 armv7/x86）。這個分支把它重建成新版 Unity IL2CPP，編出能在只支援 arm64 的手機上原生安裝的 APK。

## 一次性：用手機拿 Unity 授權（約 15 分鐘）

1. 手機瀏覽器開 https://github.com/JAKEsubway/Granny ，切到分支 `granny10-arm64`。
2. 按綠色 **Code** → **Codespaces** → **Create codespace on granny10-arm64**。等它裝完（終端機出現 `SETUP DONE`，約 5 分鐘）。
3. 在下面終端機輸入：`bash .devcontainer/start-hub.sh`
4. 打開 **PORTS** 分頁 → 6080 那行按地球圖示 → 開 `vnc.html` → Connect。會看到 Unity Hub。
5. 在 Unity Hub 按 **Sign in**，Firefox 會開登入頁；登入後如果問要不要用 Unity Hub 開啟，選允許。
6. Hub 左邊 **Licenses** 若沒東西：**Add license → Get a free personal license**。
7. 回到 VS Code 終端機輸入：`bash .devcontainer/save-license.sh`，照提示操作（會請你到 github.com/login/device 輸入代碼，再輸入 Unity 的 Email 和密碼，這些直接存成 repo secrets）。
8. 完成後到 https://github.com/codespaces 把這個 Codespace 刪掉。

做完告訴 Claude，就會開始在 GitHub Actions 編 arm64 APK。
