# 序号扫描

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Scan/Assets/takt-scan.png" alt="序号扫描" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

扫描成品序列号写入数据库，分**入库**与**出库**两条业务。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布 · 同时支持 .NET 8 / 9 / 10

> [!NOTE]
> 工程 **Takt.SerialScan** · 版本 **0.1.0.0** · 开发者 **Takt365**。
> 仓库只提交 `appsettings.example.json` 与 `SerialScanMail.example.xml`。不要提交真实连接串或邮件密码。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>主界面。左侧：主页、系统设置、扫描入库、扫描出库、基础数据、序号处理、报表查询、身份认证、本地化、系统日志、系统帮助。</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[业务规则](#业务规则) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发](#开发) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可](#许可)

---

## 要点

### 入库 / 出库分栏
「扫描入库」「扫描出库」各自独立页面。扫描成品序号后，分别完成入库、出库落库。

### 可追溯
登录、退出与关键操作写入 `Takt_Wpf_SerialScan_OperLog` 与本地 Serilog。连接串脱敏。

### 自包含部署
`publish.bat` / GitHub Actions 按 .NET 8/9/10 产出 win-x86 / win-x64 / win-arm64。安装程序会核对本机 .NET Desktop Runtime 8.0 或更高，以及 Visual C++ 可再发行组件。

---

## 安装

1. 运行 `Takt.SerialScan-{版本}-win-x86_64.exe` 或 `Takt.SerialScan-{版本}-win-arm64.exe`。也可以解压 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 后运行 `Takt.Scan.exe`。
2. 确认安装目录已有 `appsettings.json`（连接串）。
3. 确认安装目录已有 `SerialScanMail.xml`（解锁邮件 SMTP）。

安装程序先核对本机 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件。不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：当前域用户，取消 / 登录。</em></p>

1. 启动程序并登录。窗口显示当前 `域\用户`，与写入库的 `CreatedBy` 一致。
2. 进入主界面，默认打开「主页」。扫描入库在左侧菜单。

---

## 日常使用

| 菜单 | 作用 |
|---|---|
| 主页 | 常用任务入口。 |
| 系统设置 | 分页：系统参数、密码管理。系统参数显示当前内部库摘要与连接测试。 |
| 扫描入库 | 扫描成品序号并完成**入库**。 |
| 扫描出库 | 扫描成品序号并完成**出库**。 |
| 基础数据 | 主数据维护。 |
| 序号处理 | 入库处理 / 出库处理（仅一天）。 |
| 报表查询 | 序号报表：日报/月报 → 入库/出库。EPPlus 导出。 |
| 系统帮助 | 分页：文档、许可、关于、系统信息。 |
| 退出 | 页眉主题开关右侧。点退出或关窗均写退出操作日志。 |

页脚：执行状态（≤40 字）| 版权 | 版本。左下角用户图标查看本机 / 登录用户信息。

---

## 业务规则

**核心**

- 业务对象：成品序列号。
- 流向：扫描 → 校验 → 写入 MSSQL。入库与出库分菜单、分页面。

**库表**

- `Database:InitDb=true` 时 CodeFirst 建 `Takt_Wpf_SerialScan_OperLog`（操作日志）。
- 入库 / 出库业务表随功能落地扩展。当前入库 / 出库页为占位（功能开发中）。

**审计**

- 登录成功、取消、关窗中止、主窗退出（`Exit` / `Close`）均写 OperLog。
- 禁止另建 `UserName`。计算机名仅 `MachineName`（操作日志）。

---

## 配置

| 文件 / 节点 | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → MSSQL；`Database:InitDb` |
| `appsettings.example.json` | 仓库模板。复制后改本地。勿提交真实连接串。 |
| `SerialScanMail.xml` | SMTP + `/Root/Unlock` 解锁密码邮件（5 分钟有效） |
| `SerialScanMail.example.xml` | 邮件配置模板。复制为 `SerialScanMail.xml` 后填 DPAPI 密文。 |

版本与版权以根目录 `Directory.Build.props` 为准。

---

## 工程结构

```
Takt.SerialScan.slnx
src/
├── Takt.Models          ← 贫血实体（SqlSugar 特性）+ Dto/常量与种子/枚举/分页与通用工具；仓储与端口接口、RBAC、配置选项
├── Takt.Infrastructure  ← SqlSugar 上下文与建表、通用仓储 TaktRepository<T>（含事务）、配置、Serilog 日志、DPAPI 加密、Mail 访问
├── Takt.Services        ← 业务用例与接口：Auth/Biz 服务接口与实现、FluentValidation 校验、Mapster 映射；注入 ITaktRepository<T> 协调仓储，不持数据库连接
└── Takt.Scan          ← 启动项目（WinUI 3）：窗口/页面/控件、ViewModel(MVVM)、命令/绑定/导航、本地化；业务走 Services，连接测试/密码重加密/配置读写直达 Infrastructure
    └── Docs
        ├── Images/{语言}/              ← README 与手册共用截图
        └── Guides/{语言}/index.html    ← 应用内手册
```

依赖方向：`Takt.Scan → Takt.Services → Takt.Models`、`Takt.Scan → Takt.Infrastructure → Takt.Models`（UI 同时引用 Services 与 Infrastructure）。  
目标框架：`net8.0` / `net9.0` / `net10.0`（WinUI：`*-windows10.0.26100.0`）。

---

## 开发

开发机：Windows 10.0.17763 或更高、**.NET 8/9/10 SDK**（至少能编目标 TFM）、**MSVC 生成工具**（WinUI XAML）。  
目标安装版本：Windows 10.0.17763 或更高。  
打包另需 **Inno Setup 7**。

| 脚本 | 作用 |
|---|---|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先发布，再打出 `-win-x86_64` 与 `-win-arm64` 两个安装包。支持 .NET 8 及以上。 |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序，更新 `src\Takt.Scan\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialScan-{版本}-win-arm64.exe
```

win-x86_64 安装程序按本机位数安装 win-x86 或 win-x64 程序。GitHub Actions：推送 `main`/`master` 或手动触发 `Publish` 工作流，上传含 `Takt.Scan.exe` 的 Artifact。

打包前请关闭正在运行的本程序，避免 DLL 锁定。  
图标：`src\Takt.Scan\Assets\takt-scan.ico`（须与 `setup\Takt.SerialScan.iss` 中 `SetupIconFile` 一致）。

---

## 帮助

打开左侧「系统帮助」：

- **文档**：应用内手册，加载 `Docs\Guides\{语言}\index.html`。
- **许可**：专有许可与版权说明。
- **关于**：产品名、版本、开发者。
- **系统信息**：当前内部库摘要。

合栏时菜单以图标显示。Tooltip 为文案。

---

## 截图

应用内手册按当前语言加载 `src/Takt.Scan/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Scan/Docs/Images/{语言}/`，手册与本 README 共用这一份。其余语言目录内容相同、界面语言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center"><em>系统帮助 → 系统信息</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/scan-in.png" alt="扫描入库" width="860" />
</p>

<p align="center"><em>扫描入库</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/scan-out.png" alt="扫描出库" width="860" />
</p>

<p align="center"><em>扫描出库</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/master.png" alt="基础数据" width="860" />
</p>

<p align="center"><em>基础数据</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/process.png" alt="序号处理" width="860" />
</p>

<p align="center"><em>序号处理</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/report.png" alt="报表查询" width="860" />
</p>

<p align="center"><em>报表查询</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center"><em>身份认证</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/help.png" alt="文档" width="860" />
</p>

<p align="center"><em>文档</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/license.png" alt="许可" width="860" />
</p>

<p align="center"><em>许可</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

<p align="center"><em>关于</em></p>

更新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## 许可

| 项 | 内容 |
|---|---|
| 项目名称 | Takt.SerialScan |
| 产品名称 | 序号扫描 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

让产线，踩准客户的节拍。
