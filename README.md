# 序号扫描

<p align="center">
  <img src="src/Takt.Wpf/Assets/takt-scan.png" alt="序号扫描" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

扫描成品序列号写入数据库，分**入库**与**出库**两条业务。  
Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布 · 同时支持 .NET 8 / 9 / 10

工程名：**Takt.SerialScan**　版本：**0.1.0.0**　开发者：**Takt365**

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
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
登录、退出与关键操作写入 `Takt_Wpf_SerialScan_OperLog` 与本地 Serilog；连接串脱敏。

### 自包含部署
`publish.bat` / GitHub Actions 按 .NET 8/9/10 产出 win-x86 / win-x64 / win-arm64。安装程序会核对本机 .NET Desktop Runtime 8.0 或更高，以及 Visual C++ 可再发行组件。

---

## 安装

1. 运行 `Takt.SerialScan-{版本}-win-x86_64.exe` 或 `Takt.SerialScan-{版本}-win-arm64.exe`，或解压 `artifacts\publish\{tfm}\win-x86` / `win-x64` / `win-arm64` 后运行 `Takt.Wpf.exe`。
2. 确认安装目录已有 `appsettings.json`（连接串；仓库只提交 `appsettings.example.json`）。
3. 确认安装目录已有 `SerialScanMail.xml`（解锁邮件 SMTP；仓库只提交 `SerialScanMail.example.xml`）。

目标安装版本：Windows 10.0.17763 或更高。安装程序先核对该机器已安装的 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件；不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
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
| 序号处理 | 入库处理 / 出库处理（仅一天） |
| 报表查询 | 序号报表：日报/月报 → 入库/出库，EPPlus 导出 |
| 系统帮助 | 文档 / 许可 / 关于 |
| 退出 | 页眉主题开关右侧；点退出或关窗均写退出操作日志 |

页脚：执行状态（≤40 字）| 版权 | 版本；左下角用户图标查看本机 / 登录用户信息。

---

## 业务规则

**核心**

- 业务对象：成品序列号。
- 流向：扫描 → 校验 → 写入 MSSQL；入库与出库分菜单、分页面。

**库表**

- `Database:InitDb=true` 时 CodeFirst 建 `Takt_Wpf_SerialScan_OperLog`（操作日志）。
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
| `SerialScanMail.xml` | SMTP + `/Root/Unlock` 解锁密码邮件（5 分钟有效） |
| `SerialScanMail.example.xml` | 邮件配置模板（复制为 `SerialScanMail.xml` 后填 DPAPI 密文） |

---

## 工程结构

```
Takt.SerialScan.slnx
src/
├── Takt.Models
├── Takt.Infrastructure
├── Takt.Services
└── Takt.Wpf          ← 启动项目（WinUI 3）
    └── Docs
        ├── Images/{语言}/     ← README 与手册共用截图
        └── Guides/{语言}/index.html ← 应用内手册
```

依赖方向：`Wpf → Services → Infrastructure → Models`  
目标框架：`net8.0` / `net9.0` / `net10.0`（WinUI：`*-windows10.0.26100.0`）

---

## 开发与打包

开发机需：Windows 10.0.17763 或更高、**.NET 8/9/10 SDK**（至少能编目标 TFM）、**MSVC 生成工具**（WinUI XAML）。  
目标安装版本：Windows 10.0.17763 或更高。  
打包另需 **Inno Setup 7**。

| 脚本 | 作用 |
|------|------|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布 .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先 publish，再打出 `-win-x86_64` 与 `-win-arm64` 两个安装包，支持 .NET 8 及以上 |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序并更新 `src\Takt.Wpf\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialScan-{版本}-win-arm64.exe
```

win-x86_64 安装程序按本机位数安装 win-x86 或 win-x64 程序。GitHub Actions：推送 `main`/`master` 或手动触发 `Publish` 工作流，上传含 `Takt.Wpf.exe` 的 Artifact。

打包前请关闭正在运行的本程序，避免 DLL 锁定。  
图标：`src\Takt.Wpf\Assets\takt-scan.ico`（须与 `setup\Takt.SerialScan.iss` 中 `SetupIconFile` 一致）。

---

## 帮助

左侧「系统帮助」展开后：

- **查看手册**：应用内手册窗，加载 `Docs\Guides\{语言}\index.html`
- **查看许可**：专有许可与版权说明
- **关于程序**：产品名、版本、开发者

合栏时下级以图标按钮弹出（Tooltip 为文案）。

---

## 截图

应用内手册按当前语言加载 `src/Takt.Wpf/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Wpf/Docs/Images/{语言}/`，手册与 README 共用这一份。其余语言目录内容相同、界面语言不同。

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/scan-in.png" alt="扫描入库" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/scan-out.png" alt="扫描出库" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/master.png" alt="基础数据" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/process.png" alt="序号处理" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/report.png" alt="报表查询" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/language.png" alt="本地化" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/help.png" alt="查看文档" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/license.png" alt="查看许可" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

| 文件 | 说明 |
|------|------|
| `src/Takt.Wpf/Assets/takt-scan.png` | 产品图标 |
| `src/Takt.Wpf/Docs/Images/{语言}/login.png` | 登录窗口 |
| `src/Takt.Wpf/Docs/Images/{语言}/main.png` | 主界面 |
| `src/Takt.Wpf/Docs/Images/{语言}/system.png` | 系统信息 |
| `src/Takt.Wpf/Docs/Images/{语言}/scan-in.png` | 扫描入库 |
| `src/Takt.Wpf/Docs/Images/{语言}/scan-out.png` | 扫描出库 |
| `src/Takt.Wpf/Docs/Images/{语言}/master.png` | 基础数据 |
| `src/Takt.Wpf/Docs/Images/{语言}/process.png` | 序号处理 |
| `src/Takt.Wpf/Docs/Images/{语言}/report.png` | 报表查询 |
| `src/Takt.Wpf/Docs/Images/{语言}/perm.png` | 身份认证 |
| `src/Takt.Wpf/Docs/Images/{语言}/language.png` | 本地化 |
| `src/Takt.Wpf/Docs/Images/{语言}/help.png` | 查看文档 |
| `src/Takt.Wpf/Docs/Images/{语言}/license.png` | 查看许可 |
| `src/Takt.Wpf/Docs/Images/{语言}/about.png` | 关于 |

语言目录：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

---

## 许可与致谢

| 项 | 内容 |
|----|------|
| 项目名称 | Takt.SerialScan |
| 产品名称 | 序号扫描 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

口号：让产线，踩准客户的节拍。
