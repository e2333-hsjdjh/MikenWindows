# 产品规格

## 用户与问题

- 目标用户：希望在 Windows 桌面使用其猫咪 Mikan 的用户。
- 核心问题：提供不依赖网页、Codex 或任何网络服务的轻量桌面宠物。

## MVP 范围

- 透明、无边框、置顶的 Windows Forms 宠物窗口和系统托盘入口。
- 8×11 图集的标准动画、16 向视线、低频眨眼。
- 单击挥爪；拖拽时原地跑，松开后待机；右键动作菜单。
- 在 `%LocalAppData%\Mikan\settings.json` 保存位置与自动小动作偏好。

## 暂不实现

- 网页、Electron、Codex、网络 API、账号、遥测、开机启动、自动更新和商店发布。
- macOS、Linux 或 Windows 以外的平台支持。

## 验收标准

- [ ] Windows 10/11 上 `dotnet build .\MikanWindows.csproj -c Release` 成功。
- [ ] `./scripts/build-win-x64.ps1` 产出 `outputs\win-x64\MikanWindows.exe` 与图集资源。
- [ ] 应用可显示透明宠物窗口和托盘入口。
- [ ] 点击、拖拽原地跑、右键菜单和位置保存可用。
- [ ] 源码不包含网络调用、密钥或遥测。
