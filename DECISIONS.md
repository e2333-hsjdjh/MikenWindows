# 技术与产品决策

## 2026-07-21：采用 Windows Forms + .NET 8

### 状态

已采用。

### 决定

使用 C#、.NET 8 和 Windows Forms 创建独立 Windows 桌面宠物，并以 PowerShell 打包为 `win-x64` 自包含应用。

### 原因

Windows Forms 可原生提供无边框置顶窗口、鼠标交互和通知区域图标，无需网页或第三方运行时。

### 约束

- 当前开发机未安装 .NET SDK，最终 Windows 编译与视觉交互验收需在 Windows 环境执行。
- 图集由已有 WebP 转换为 PNG，以使用 Windows 自带的 `System.Drawing` 解码能力。
