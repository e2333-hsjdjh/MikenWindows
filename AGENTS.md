# 项目协作规则

## 项目目标

维护完全离线、原生运行的 Windows 桌面宠物 Mikan。

## 约束

- 使用 C#、.NET 8 与 Windows Forms；不引入第三方运行时依赖。
- 不连接 Codex、网络服务、账号系统或遥测。
- 精灵单元格固定为 192×208；图集为 8×11。
- 修改后在 Windows 上运行 `dotnet build .\MikanWindows.csproj -c Release`；发布时运行 `./scripts/build-win-x64.ps1`。
- 保留用户已有修改；不修改相邻的 macOS 或其他项目。

## 完成标准

- 行为符合 `SPEC.md`。
- 发布包包含 `MikanWindows.exe` 与 `assets/mikan-spritesheet.png`。
- 相关构建检查通过，且文档与实现一致。
