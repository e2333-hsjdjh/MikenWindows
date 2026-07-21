# Mikan for Windows

完全离线的 Windows 原生桌面宠物。它复用 Mikan 的 8×11 精灵图，不连接网页、Codex、账号、遥测或网络服务。

## 功能

- 透明、无边框、置顶的宠物窗口与系统托盘菜单。
- 低频随机眨眼；指针停留时看向指针。
- 单击挥爪；拖拽窗口时在自身窗口内循环原地跑，松开后待机。
- 右键动作菜单、自动小动作开关及本地位置保存。

## 在 Windows 上构建

需要 Windows 10/11 和 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)。在 PowerShell 中运行：

```powershell
.\scripts\build-win-x64.ps1
```

发布后的独立可执行文件位于 `outputs\win-x64\MikanWindows.exe`。将该目录整体复制到 Windows 电脑后双击运行。

## 开发运行

```powershell
dotnet run --project .\MikanWindows.csproj
```

## 操作

- 移动鼠标到 Mikan 本体：短暂朝指针方向看。
- 单击：挥爪。
- 按住拖动：窗口跟随鼠标，Mikan 在窗口内原地跑；左右拖动切换朝向。
- 右键或托盘图标：显示、隐藏、动作、自动小动作与退出。

## 当前状态

工程与资源已就绪。当前 macOS 环境未安装 .NET SDK，需在 Windows 上运行上述构建命令完成 Windows 运行时编译。
