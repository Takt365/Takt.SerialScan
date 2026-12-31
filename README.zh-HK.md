# 序號掃描

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Scan/Assets/takt-scan.png" alt="序號掃描" width="96" />
</p>

<p align="center"><strong>算節拍 · 調平衡 · 穩產線</strong></p>

掃描成品序列號寫入資料庫，分**入庫**與**出庫**兩條業務。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含發佈 · 同時支援 .NET 8 / 9 / 10

> [!NOTE]
> 工程 **Takt.SerialScan** · 版本 **0.1.0.1** · 開發者 **Takt365**。
> 倉庫只提交 `appsettings.example.json` 與 `SerialScanMail.example.xml`。不要提交真實連接串或郵件密碼。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/main.png" alt="主介面" width="860" />
</p>

<p align="center"><em>主介面。左側：主頁、系統設定、掃描入庫、掃描出庫、基礎資料、序號處理、報表查詢、身份認證、本地化、系統日誌、系統幫助。</em></p>

[要點](#要點) ·
[安裝](#安裝) ·
[首次執行](#首次執行) ·
[日常使用](#日常使用) ·
[業務規則](#業務規則) ·
[設定](#設定) ·
[工程結構](#工程結構) ·
[開發](#開發) ·
[幫助](#幫助) ·
[截圖](#截圖) ·
[許可](#許可)

---

## 要點

### 入庫 / 出庫分欄
「掃描入庫」「掃描出庫」各自獨立頁面。掃描成品序號後，分別完成入庫、出庫落庫。

### 可追溯
登入、退出與關鍵操作寫入 `Takt_Wpf_SerialScan_OperLog` 與本機 Serilog。連接串脫敏。

### 自包含部署
`publish.bat` / GitHub Actions 按 .NET 8/9/10 產出 win-x86 / win-x64 / win-arm64。安裝程式會核對本機 .NET Desktop Runtime 8.0 或更高，以及 Visual C++ 可再發行元件。

---

## 安裝

1. 執行 `Takt.SerialScan-{版本}-win-x86_64.exe` 或 `Takt.SerialScan-{版本}-win-arm64.exe`。也可以解壓 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 後執行 `Takt.Scan.exe`。
2. 確認安裝目錄已有 `appsettings.json`（連接串）。
3. 確認安裝目錄已有 `SerialScanMail.xml`（解鎖郵件 SMTP）。

安裝程式先核對本機 OS、架構、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再發行元件。不匹配時提示目前版本、需要版本，以及如何安裝和升級。

---

## 首次執行

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/login.png" alt="登入視窗" width="640" />
</p>

<p align="center"><em>登入窗：目前網域使用者，取消 / 登入。</em></p>

1. 啟動程式並登入。視窗顯示目前 `網域\使用者`，與寫入庫的 `CreatedBy` 一致。
2. 進入主介面，預設打開「主頁」。掃描入庫在左側選單。

---

## 日常使用

| 選單 | 作用 |
|---|---|
| 主頁 | 常用任務入口。 |
| 系統設定 | 分頁：系統參數、密碼管理。系統參數顯示目前內部資料庫摘要與連線測試。 |
| 掃描入庫 | 掃描成品序號並完成**入庫**。 |
| 掃描出庫 | 掃描成品序號並完成**出庫**。 |
| 基礎資料 | 主資料維護。 |
| 序號處理 | 入庫處理 / 出庫處理（僅一天）。 |
| 報表查詢 | 序號報表：日報/月報 → 入庫/出庫。EPPlus 匯出。 |
| 系統幫助 | 分頁：文件、許可、關於、系統資訊。 |
| 退出 | 頁眉主題開關右側。點退出或關窗均寫退出操作日誌。 |

頁腳：執行狀態（≤40 字）| 版權 | 版本。左下角使用者圖示查看本機 / 登入使用者資訊。

---

## 業務規則

**核心**

- 業務對象：成品序列號。
- 流向：掃描 → 校驗 → 寫入 MSSQL。入庫與出庫分選單、分頁面。

**資料庫表**

- `Database:InitDb=true` 時 CodeFirst 建 `Takt_Wpf_SerialScan_OperLog`（操作日誌）。
- 入庫 / 出庫業務表隨功能落地擴展。目前入庫 / 出庫頁為佔位（功能開發中）。

**審計**

- 登入成功、取消、關窗中止、主窗退出（`Exit` / `Close`）均寫 OperLog。
- 禁止另建 `UserName`。電腦名僅 `MachineName`（操作日誌）。

---

## 設定

| 檔案 / 節點 | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → MSSQL；`Database:InitDb` |
| `appsettings.example.json` | 倉庫範本。複製後改本機。勿提交真實連接串。 |
| `SerialScanMail.xml` | SMTP + `/Root/Unlock` 解鎖密碼郵件（5 分鐘有效） |
| `SerialScanMail.example.xml` | 郵件設定範本。複製為 `SerialScanMail.xml` 後填 DPAPI 密文。 |

版本與版權以根目錄 `Directory.Build.props` 為準。

---

## 工程結構

```
Takt.SerialScan.slnx
src/
├── Takt.Models          ← 貧血實體（SqlSugar 特性）+ Dto/常數與種子/列舉/分頁與通用工具；倉儲與連接埠介面、RBAC、設定選項
├── Takt.Infrastructure  ← SqlSugar 內容與建表、通用倉儲 TaktRepository<T>（含事務）、設定、Serilog 記錄、DPAPI 加密、Mail 存取
├── Takt.Services        ← 業務用例與介面：Auth/Biz 服務介面與實作、FluentValidation 驗證、Mapster 對應；注入 ITaktRepository<T> 協調倉儲，不持資料庫連線
└── Takt.Scan          ← 啟動專案（WinUI 3）：視窗/頁面/控制項、ViewModel(MVVM)、命令/繫結/導覽、本地化；業務走 Services，連線測試/密碼重加密/設定讀寫直達 Infrastructure
    └── Docs
        ├── Images/{語言}/              ← README 與手冊共用截圖
        └── Guides/{語言}/index.html    ← 應用內手冊
```

依賴方向：`Takt.Scan → Takt.Services → Takt.Models`、`Takt.Scan → Takt.Infrastructure → Takt.Models`（UI 同時引用 Services 與 Infrastructure）。  
目標框架：`net8.0` / `net9.0` / `net10.0`（WinUI：`*-windows10.0.26100.0`）。

---

## 開發

開發機：Windows 10.0.17763 或更高、**.NET 8/9/10 SDK**（至少能編目標 TFM）、**MSVC 產生工具**（WinUI XAML）。  
目標安裝版本：Windows 10.0.17763 或更高。  
打包另需 **Inno Setup 7**。

| 指令碼 | 作用 |
|---|---|
| `build.bat` | 檢查 SDK / MSVC 後編譯 |
| `startup.bat` | 開發執行 |
| `publish.bat` | 自包含發佈：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先發佈，再打出 `-win-x86_64` 與 `-win-arm64` 兩個安裝包。支援 .NET 8 及以上。 |
| `tools\Capture-DocsScreenshots.ps1` | 啟動程式，更新 `src\Takt.Scan\Docs\Images\{語言}` 下各頁截圖，並同步到輸出目錄 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialScan-{版本}-win-arm64.exe
```

win-x86_64 安裝程式按本機位數安裝 win-x86 或 win-x64 程式。GitHub Actions：推送 `main`/`master` 或手動觸發 `Publish` 工作流，上傳含 `Takt.Scan.exe` 的 Artifact。

打包前請關閉正在執行的本程式，避免 DLL 鎖定。  
圖示：`src\Takt.Scan\Assets\takt-scan.ico`（須與 `setup\Takt.SerialScan.iss` 中 `SetupIconFile` 一致）。

---

## 幫助

打開左側「系統幫助」：

- **文件**：應用內手冊，載入 `Docs\Guides\{語言}\index.html`。
- **許可**：專有許可與版權說明。
- **關於**：產品名、版本、開發者。
- **系統資訊**：目前內部資料庫摘要。

合欄時選單以圖示顯示。Tooltip 為文案。

---

## 截圖

應用內手冊按目前語言載入 `src/Takt.Scan/Docs/Guides/{語言}/index.html`。截圖只放在 `src/Takt.Scan/Docs/Images/{語言}/`，手冊與本 README 共用這一份。其餘語言目錄內容相同、介面語言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/system.png" alt="系統資訊" width="860" />
</p>

<p align="center"><em>系統幫助 → 系統資訊</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/scan-in.png" alt="掃描入庫" width="860" />
</p>

<p align="center"><em>掃描入庫</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/scan-out.png" alt="掃描出庫" width="860" />
</p>

<p align="center"><em>掃描出庫</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/master.png" alt="基礎資料" width="860" />
</p>

<p align="center"><em>基礎資料</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/process.png" alt="序號處理" width="860" />
</p>

<p align="center"><em>序號處理</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/report.png" alt="報表查詢" width="860" />
</p>

<p align="center"><em>報表查詢</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/perm.png" alt="身份認證" width="860" />
</p>

<p align="center"><em>身份認證</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/help.png" alt="文件" width="860" />
</p>

<p align="center"><em>文件</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/license.png" alt="許可" width="860" />
</p>

<p align="center"><em>許可</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/zh-HK/about.png" alt="關於" width="860" />
</p>

<p align="center"><em>關於</em></p>

更新截圖：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## 許可

| 項 | 內容 |
|---|---|
| 專案名稱 | Takt.SerialScan |
| 產品名稱 | 序號掃描 |
| 開發者 | Takt365 |
| 版本號 | 0.1.0.1 |
| 許可 | 專有軟體。未經授權不得複製、修改、分發或用於其他用途。 |
| 版權 | Copyright (c) 2025-2026 節拍科技有限公司。保留所有權利。 |

讓產線，踩準客戶的節拍。
