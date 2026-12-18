# 序号扫描

<p align="center">
  <img src="docs/images/icon.png" alt="序号扫描" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

扫描成品序列号写入数据库，分**入库**与**出库**两条业务。  
Windows 10 19041+ · WinUI 3 · 自包含发布 · 同时支持 .NET 8 / 9 / 10

工程名：**Takt.SerialScan**　版本：**0.1.0.0**　开发者：**节拍科技有限公司**

<p align="center">
  <img src="docs/images/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>左侧：系统信息 / 扫描入库 / 扫描出库 / 基础数据 / 报表查询；帮助在栏底</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[业务规则](#业务规则) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发与打包](#开发与打包) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可与致谢](#许可与致谢)

---

## 要点

### 入库 / 出库分栏
主菜单「扫描入库」「扫描出库」各自独立页面：扫描成品序号后分别完成入库、出库落库。

### 可追溯
登录、退出与关键操作写入 `Takt_SerialScan_OperLog` 与本地 Serilog；连接串脱敏。

### 自包含部署
`publish.bat` / GitHub Actions 产出 win-x86 / win-x64 / win-arm64（另含 `windows-x86_64` 别名），无需目标机另装 .NET / Windows App SDK。

---

## 安装

1. 运行 `Takt.SerialScan-Setup-{版本}.exe`，或解压 `artifacts\publish\win-x64`（或 `windows-x86_64`）后运行 `Takt.Wpf.exe`。
2. 确认安装目录已有 `appsettings.json`（连接串；仓库只提交 `appsettings.example.json`）。

系统要求：Windows 10 19041+。自包含发布一般无需另装 .NET。

---

## 首次运行

<p align="center">
  <img src="docs/images/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：域用户、取消 / 登录</em></p>

1. 启动 → 登录（显示当前域\用户，与写入库 `CreatedBy` 一致）。
2. 进入主界面，默认打开「扫描入库」。

---

## 日常使用

| 菜单 | 作用 |
|------|------|
| 系统信息 | 当前内部库摘要、连接测试 |
| 扫描入库 | 扫描成品序号并完成**入库** |
| 扫描出库 | 扫描成品序号并完成**出库** |
| 基础数据 | 主数据维护 |
| 报表查询 | 入库 / 出库流水与库存查询 |
| 系统帮助 | 文档 / 许可 / 关于 |
| 退出 | 页眉主题开关右侧；点退出或关窗均写退出操作日志 |

页脚：执行状态（≤40 字）| 版权 | 版本；左下角用户图标查看本机 / 登录用户信息。

---

## 业务规则

**核心**

- 业务对象：成品序列号。
- 流向：扫描 → 校验 → 写入 MSSQL；入库与出库分菜单、分页面。

**库表**

- `Database:InitDb=true` 时 CodeFirst 建 `Takt_SerialScan_OperLog`（操作日志）。
- 入库 / 出库业务表随功能落地扩展；当前入库 / 出库页为占位（功能开发中）。

**审计**

- 登录成功 / 取消 / 关窗中止、主窗退出（`Exit` / `Close`）均写 OperLog。
- 禁止另建 `UserName`；计算机名仅 `MachineName`（操作日志）。

---

## 配置

| 文件 / 节点 | 用途 |
|-------------|------|
| `appsettings.json` | `ConnectionStrings:Default` → MSSQL；`Database:InitDb` |
| `appsettings.example.json` | 仓库模板（复制后改本地，勿提交真实连接串） |

---

## 工程结构

```
Takt.SerialScan.slnx
src/
├── Takt.Models
├── Takt.Infrastructure
├── Takt.Services
└── Takt.Wpf          ← 启动项目（WinUI 3）
docs/
└── images/           ← README 截图
```

依赖方向：`Wpf → Services → Infrastructure → Models`  
目标框架：`net8.0` / `net9.0` / `net10.0`（WinUI：`*-windows10.0.26100.0`）

---

## 开发与打包

开发机需：Windows 10 19041+、**.NET 8/9/10 SDK**（至少能编目标 TFM）、**MSVC 生成工具**（WinUI XAML）。  
打包另需 **Inno Setup 7**。

| 脚本 | 作用 |
|------|------|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布 win-x86 / x64 / arm64 → `artifacts\publish` |
| `package.bat` | 先 publish，再 Inno Setup 7 打出 Setup |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-Setup-{版本}.exe
```

GitHub Actions：推送 `main`/`master` 或手动触发 `Publish` 工作流，上传含 `Takt.Wpf.exe` 的 Artifact（含 `windows-x86_64`）。

打包前请关闭正在运行的本程序，避免 DLL 锁定。  
图标：`src\Takt.Wpf\Assets\takt-scan.ico`（须与 `setup\Takt.SerialScan.iss` 中 `SetupIconFile` 一致）。

---

## 帮助

左侧「系统帮助」展开后：

- **查看文档**：应用内帮助窗，加载 `Help\help.html`
- **查看许可**：专有许可与版权说明
- **关于程序**：产品名、版本、开发者

合栏时下级以图标按钮弹出（Tooltip 为文案）。

---

## 截图

| 文件 | 说明 |
|------|------|
| `docs/images/icon.png` | 产品图标 |
| `docs/images/login.png` | 登录窗口 |
| `docs/images/main.png` | 主界面 |

---

## 许可与致谢

| 项 | 内容 |
|----|------|
| 项目名称 | Takt.SerialScan |
| 产品名称 | 序号扫描 |
| 开发者 | 节拍科技有限公司 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

口号：让产线，踩准客户的节拍。
