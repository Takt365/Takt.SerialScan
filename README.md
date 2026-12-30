# Serial Scan

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Scan/Assets/takt-scan.png" alt="Serial Scan" width="96" />
</p>

<p align="center"><strong>Calculate takt · Balance the line · Stabilize production</strong></p>

Scan finished-goods serial numbers into the database, with separate **inbound** and **outbound** flows.

Windows 10.0.17763 or later · WinUI 3 · Self-contained · .NET 8 / 9 / 10

> [!NOTE]
> Project **Takt.SerialScan** · Version **0.1.0.0** · Developer **Takt365**.
> The repo commits only `appsettings.example.json` and `SerialScanMail.example.xml`. Do not commit a real connection string or mail password.

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/main.png" alt="Main window" width="860" />
</p>

<p align="center"><em>Main window. Left pane: Home, Settings, Scan in, Scan out, Master, Serials, Reports, Identity, Localization, Logs, and Help.</em></p>

[Highlights](#highlights) ·
[Install](#install) ·
[First run](#first-run) ·
[Daily use](#daily-use) ·
[Business rules](#business-rules) ·
[Configuration](#configuration) ·
[Project layout](#project-layout) ·
[Development](#development) ·
[Help](#help) ·
[Screenshots](#screenshots) ·
[License](#license)

---

## Highlights

### Separate inbound and outbound pages
Scan in and Scan out each have their own page. After scanning a finished-goods serial number, inbound or outbound is written to the database.

### Traceable
Sign-in, sign-out, and key actions write `Takt_Wpf_SerialScan_OperLog` and local Serilog. Connection strings are masked.

### Self-contained deploy
`publish.bat` and GitHub Actions produce win-x86 / win-x64 / win-arm64 for .NET 8/9/10. Setup checks .NET Desktop Runtime 8.0 or later and the Visual C++ redistributable.

---

## Install

1. Run `Takt.SerialScan-{version}-win-x86_64.exe` or `Takt.SerialScan-{version}-win-arm64.exe`. You can also extract `artifacts\publish\{tfm}\win-x86`, `win-x64`, or `win-arm64` and run `Takt.Scan.exe`.
2. Confirm the install folder contains `appsettings.json` (connection string).
3. Confirm the install folder contains `SerialScanMail.xml` (unlock-mail SMTP).

Setup first checks the installed OS, architecture, .NET Desktop Runtime 8.0 or later, and the Visual C++ redistributable. If they do not match, it reports the current version, the required version, and how to install or upgrade.

---

## First run

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/login.png" alt="Sign-in window" width="640" />
</p>

<p align="center"><em>Sign-in window: current domain user, Cancel / Sign in.</em></p>

1. Start the app and sign in. The window shows the current `domain\user`, matching `CreatedBy` written to the database.
2. Open the main window. Home opens by default. Scan in is on the left pane.

---

## Daily use

| Menu | What it does |
|---|---|
| Home | Shortcuts to the main tasks. |
| Settings | Tabs: Configs and Passwords. Configs shows the current internal database and connection test. |
| Scan in | Scan a finished-goods serial number and complete **inbound**. |
| Scan out | Scan a finished-goods serial number and complete **outbound**. |
| Master | Master data maintenance. |
| Serials | Inbound processing / outbound processing (one day only). |
| Reports | Serial reports: daily/monthly → inbound/outbound. EPPlus export. |
| Help | Tabs: Docs, License, About, and System Info. |
| Exit | To the right of the title-bar theme switch. Exit or closing the window both write an exit operation log. |

Footer: run status (≤40 characters) | copyright | version. The user icon at the lower left shows machine and signed-in user info.

---

## Business rules

**Core**

- Business object: finished-goods serial number.
- Flow: scan → validate → write MSSQL. Inbound and outbound use separate menus and pages.

**Tables**

- When `Database:InitDb=true`, CodeFirst creates `Takt_Wpf_SerialScan_OperLog` (operation log).
- Inbound / outbound business tables expand as features land. The current inbound / outbound pages are placeholders (feature in development).

**Audit**

- Successful sign-in, cancel, close-window abort, and main-window exit (`Exit` / `Close`) all write OperLog.
- Do not add a separate `UserName`. The computer name is only `MachineName` (operation log).

---

## Configuration

| File / node | Purpose |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → MSSQL; `Database:InitDb` |
| `appsettings.example.json` | Repo template. Copy, then edit locally. Do not commit a real connection string. |
| `SerialScanMail.xml` | SMTP + `/Root/Unlock` unlock-password mail (valid 5 minutes) |
| `SerialScanMail.example.xml` | Mail template. Copy to `SerialScanMail.xml`, then fill DPAPI ciphertext. |

Version and copyright come from `Directory.Build.props` in the repo root.

---

## Project layout

```
Takt.SerialScan.slnx
src/
├── Takt.Models          ← anemic entities (SqlSugar attributes) + DTOs/constants & seeds/enums/paging & utilities; repository & port interfaces, RBAC, config options
├── Takt.Infrastructure  ← SqlSugar context & schema, generic repository TaktRepository<T> (with transactions), config, Serilog logging, DPAPI crypto, Mail access
├── Takt.Services        ← use cases & interfaces: Auth/Biz service interfaces & implementations, FluentValidation, Mapster; coordinates ITaktRepository<T> without owning a DB connection
└── Takt.Scan          ← startup project (WinUI 3): windows/pages/controls, ViewModels (MVVM), commands/binding/navigation, localization; business via Services, connection test/password re-encrypt/config read-write reach Infrastructure directly
    └── Docs
        ├── Images/{language}/              ← screenshots shared by README and the guide
        └── Guides/{language}/index.html    ← in-app guide
```

Dependency direction: `Takt.Scan → Takt.Services → Takt.Models` and `Takt.Scan → Takt.Infrastructure → Takt.Models` (UI references both Services and Infrastructure).  
Target frameworks: `net8.0` / `net9.0` / `net10.0` (WinUI: `*-windows10.0.26100.0`).

---

## Development

Development machine: Windows 10.0.17763 or later, **.NET 8/9/10 SDK** (at least able to build the target TFM), **MSVC build tools** (WinUI XAML).  
Target install version: Windows 10.0.17763 or later.  
Packaging also needs **Inno Setup 7**.

| Script | Purpose |
|---|---|
| `build.bat` | Check SDK / MSVC, then build |
| `startup.bat` | Run for development |
| `publish.bat` | Self-contained publish: .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | Publish first, then build `-win-x86_64` and `-win-arm64` installers. Supports .NET 8 or later. |
| `tools\Capture-DocsScreenshots.ps1` | Start the app, refresh screenshots under `src\Takt.Scan\Docs\Images\{language}`, and sync them to output `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-{version}-win-x86_64.exe
→ artifacts\setup\Takt.SerialScan-{version}-win-arm64.exe
```

The win-x86_64 installer installs the win-x86 or win-x64 app for the machine bitness. GitHub Actions: push `main`/`master` or run the `Publish` workflow manually to upload an Artifact that contains `Takt.Scan.exe`.

Close this app before packaging so DLLs are not locked.  
Icon: `src\Takt.Scan\Assets\takt-scan.ico` (must match `SetupIconFile` in `setup\Takt.SerialScan.iss`).

---

## Help

Open Help on the left pane:

- **Docs**: in-app guide. Loads `Docs\Guides\{language}\index.html`.
- **License**: proprietary license and copyright.
- **About**: product name, version, and developer.
- **System Info**: current internal database summary.

When the pane is collapsed, menu items show as icons. The tooltip shows the label.

---

## Screenshots

The in-app guide loads `src/Takt.Scan/Docs/Guides/{language}/index.html` for the current language. Screenshots live only in `src/Takt.Scan/Docs/Images/{language}/` and are shared by the guide and this README. Other language folders show the same pages with a different UI language: `zh-CN`, `en-US`, `ja-JP`, `zh-HK`.

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/system.png" alt="Help → System Info" width="860" />
</p>

<p align="center"><em>Help → System Info</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/scan-in.png" alt="Scan in" width="860" />
</p>

<p align="center"><em>Scan in</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/scan-out.png" alt="Scan out" width="860" />
</p>

<p align="center"><em>Scan out</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/master.png" alt="Master" width="860" />
</p>

<p align="center"><em>Master</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/process.png" alt="Serials" width="860" />
</p>

<p align="center"><em>Serials</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/report.png" alt="Reports" width="860" />
</p>

<p align="center"><em>Reports</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/perm.png" alt="Authentication" width="860" />
</p>

<p align="center"><em>Authentication</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/culture.png" alt="Localization" width="860" />
</p>

<p align="center"><em>Localization</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/help.png" alt="Docs" width="860" />
</p>

<p align="center"><em>Docs</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/license.png" alt="License" width="860" />
</p>

<p align="center"><em>License</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/en-US/about.png" alt="About" width="860" />
</p>

<p align="center"><em>About</em></p>

Refresh screenshots:

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## License

| Item | Content |
|---|---|
| Project | Takt.SerialScan |
| Product | Serial Scan |
| Developer | Takt365 |
| Version | 0.1.0.0 |
| License | Proprietary software. Copying, modification, distribution, or other use without authorization is not allowed. |
| Copyright | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

Keep the line on the customer's takt.
