# シリアルスキャン

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Scan/Assets/takt-scan.png" alt="シリアルスキャン" width="96" />
</p>

<p align="center"><strong>タクトを算出 · バランスを調整 · 生産ラインを安定化</strong></p>

完成品シリアル番号を読み取り、データベースへ書き込みます。業務は**入庫**と**出庫**の 2 系統です。

Windows 10.0.17763 以降 · WinUI 3 · 自己完結発行 · .NET 8 / 9 / 10 対応

> [!NOTE]
> プロジェクト **Takt.SerialScan** · バージョン **0.1.0.0** · 開発者 **Takt365**。
> リポジトリは `appsettings.example.json` と `SerialScanMail.example.xml` だけを提出します。実接続文字列やメールパスワードは提出しないでください。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/main.png" alt="メイン画面" width="860" />
</p>

<p align="center"><em>メイン画面。左側：ホーム、設定、スキャン入庫、スキャン出庫、マスター、シリアル、レポート、ユーザー認証、ローカライズ、ログ、ヘルプ。</em></p>

[要点](#要点) ·
[インストール](#インストール) ·
[初回起動](#初回起動) ·
[日常操作](#日常操作) ·
[業務ルール](#業務ルール) ·
[設定](#設定) ·
[プロジェクト構成](#プロジェクト構成) ·
[開発](#開発) ·
[ヘルプ](#ヘルプ) ·
[スクリーンショット](#スクリーンショット) ·
[ライセンス](#ライセンス)

---

## 要点

### 入庫 / 出庫を分ける
「スキャン入庫」「スキャン出庫」はそれぞれ独立した画面です。完成品番号を読み取ったあと、入庫または出庫をデータベースへ書き込みます。

### 追跡できる
ログイン、終了、主要な操作は `Takt_Wpf_SerialScan_OperLog` とローカル Serilog に書き込みます。接続文字列はマスクします。

### 自己完結デプロイ
`publish.bat` / GitHub Actions は .NET 8/9/10 で win-x86 / win-x64 / win-arm64 を出します。セットアップは本機の .NET Desktop Runtime 8.0 以降と Visual C++ 再頒布可能パッケージを確認します。

---

## インストール

1. `Takt.SerialScan-{バージョン}-win-x86_64.exe` または `Takt.SerialScan-{バージョン}-win-arm64.exe` を実行します。`artifacts\publish\{tfm}\win-x86`、`win-x64`、`win-arm64` を展開して `Takt.Scan.exe` を実行することもできます。
2. インストールフォルダーに `appsettings.json`（接続文字列）があることを確認します。
3. インストールフォルダーに `SerialScanMail.xml`（解除メール SMTP）があることを確認します。

セットアップは先に、本機の OS、アーキテクチャ、.NET Desktop Runtime 8.0 以降、Visual C++ 再頒布可能パッケージを確認します。一致しない場合は、現在のバージョン、必要なバージョン、インストールとアップグレード方法を表示します。

---

## 初回起動

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/login.png" alt="ログイン画面" width="640" />
</p>

<p align="center"><em>ログイン画面：現在のドメインユーザー、キャンセル / ログイン。</em></p>

1. アプリを起動してログインします。画面は現在の `ドメイン\ユーザー` を表示し、データベースへ書く `CreatedBy` と一致します。
2. メイン画面に入ります。既定で「ホーム」が開きます。スキャン入庫は左メニューにあります。

---

## 日常操作

| メニュー | 役割 |
|---|---|
| ホーム | よく使う作業への入口。 |
| 設定 | タブ：構成、パスワード。構成は現在の内部データベース要約と接続テストを表示します。 |
| スキャン入庫 | 完成品番号を読み取り、**入庫**を完了します。 |
| スキャン出庫 | 完成品番号を読み取り、**出庫**を完了します。 |
| マスター | マスターデータ保守。 |
| シリアル | 入庫処理 / 出庫処理（1 日分のみ）。 |
| レポート | 番号レポート：日報/月報 → 入庫/出庫。EPPlus 出力。 |
| ヘルプ | タブ：ドキュメント、ライセンス、バージョン情報、システム情報。 |
| 終了 | タイトルバーのテーマ切替の右側。終了またはウィンドウを閉じると終了操作ログを書きます。 |

フッター：実行状態（40 文字以内）| 著作権 | バージョン。左下のユーザーアイコンで本機 / ログインユーザー情報を見ます。

---

## 業務ルール

**中核**

- 業務対象：完成品シリアル番号。
- 流れ：スキャン → 検証 → MSSQL へ書き込み。入庫と出庫はメニューも画面も分けます。

**テーブル**

- `Database:InitDb=true` のとき CodeFirst で `Takt_Wpf_SerialScan_OperLog`（操作ログ）を作成します。
- 入庫 / 出庫の業務テーブルは機能の実装に合わせて拡張します。現在の入庫 / 出庫画面はプレースホルダーです（機能開発中）。

**監査**

- ログイン成功、キャンセル、ウィンドウを閉じて中止、メイン画面終了（`Exit` / `Close`）はいずれも OperLog に書きます。
- `UserName` を別に作らないでください。コンピューター名は `MachineName` だけです（操作ログ）。

---

## 設定

| ファイル / ノード | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → MSSQL。`Database:InitDb` |
| `appsettings.example.json` | リポジトリ雛形。コピーしてローカルで変更。実接続文字列は提出しない。 |
| `SerialScanMail.xml` | SMTP + `/Root/Unlock` 解除パスワードメール（5 分有効） |
| `SerialScanMail.example.xml` | メール設定雛形。`SerialScanMail.xml` にコピーして DPAPI 暗号文を記入。 |

バージョンと著作権はルートの `Directory.Build.props` に従います。

---

## プロジェクト構成

```
Takt.SerialScan.slnx
src/
├── Takt.Models          ← 貧血エンティティ（SqlSugar 属性）+ Dto/定数とシード/列挙/ページングと共通ユーティリティ；リポジトリとポートインターフェース、RBAC、設定オプション
├── Takt.Infrastructure  ← SqlSugar コンテキストとテーブル作成、汎用リポジトリ TaktRepository<T>（トランザクション含む）、設定、Serilog ログ、DPAPI 暗号化、Mail アクセス
├── Takt.Services        ← 業務ユースケースとインターフェース：Auth/Biz サービスインターフェースと実装、FluentValidation、Mapster；ITaktRepository<T> を注入してリポジトリを調整（DB 接続は持たない）
└── Takt.Scan          ← 起動プロジェクト（WinUI 3）：ウィンドウ/ページ/コントロール、ViewModel(MVVM)、コマンド/バインディング/ナビゲーション、ローカライズ；業務は Services 経由、接続テスト/パスワード再暗号化/設定読書きは Infrastructure を直接使用
    └── Docs
        ├── Images/{言語}/              ← README とマニュアル共用のスクリーンショット
        └── Guides/{言語}/index.html    ← アプリ内マニュアル
```

依存方向：`Takt.Scan → Takt.Services → Takt.Models`、`Takt.Scan → Takt.Infrastructure → Takt.Models`（UI は Services と Infrastructure の両方を参照）。  
対象フレームワーク：`net8.0` / `net9.0` / `net10.0`（WinUI：`*-windows10.0.26100.0`）。

---

## 開発

開発機：Windows 10.0.17763 以降、**.NET 8/9/10 SDK**（少なくとも対象 TFM をビルドできること）、**MSVC ビルドツール**（WinUI XAML）。  
対象インストールバージョン：Windows 10.0.17763 以降。  
パッケージには **Inno Setup 7** も必要です。

| スクリプト | 役割 |
|---|---|
| `build.bat` | SDK / MSVC を確認してコンパイル |
| `startup.bat` | 開発実行 |
| `publish.bat` | 自己完結発行：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先に発行し、`-win-x86_64` と `-win-arm64` の 2 つのインストーラーを作成。.NET 8 以降対応。 |
| `tools\Capture-DocsScreenshots.ps1` | アプリを起動し、`src\Takt.Scan\Docs\Images\{言語}` の各画面を更新して出力先 `Docs\Images` へ同期 |

```text
.\package.bat
→ artifacts\setup\Takt.SerialScan-{バージョン}-win-x86_64.exe
→ artifacts\setup\Takt.SerialScan-{バージョン}-win-arm64.exe
```

win-x86_64 インストーラーは本機のビット数に合わせて win-x86 または win-x64 を入れます。GitHub Actions：`main`/`master` へ push、または `Publish` ワークフローを手動実行すると、`Takt.Scan.exe` を含む Artifact をアップロードします。

パッケージ前に実行中の本アプリを終了し、DLL ロックを避けてください。  
アイコン：`src\Takt.Scan\Assets\takt-scan.ico`（`setup\Takt.SerialScan.iss` の `SetupIconFile` と一致させる）。

---

## ヘルプ

左側の「ヘルプ」を開きます。

- **ドキュメント**：アプリ内マニュアル。`Docs\Guides\{言語}\index.html` を読み込みます。
- **ライセンス**：専有ライセンスと著作権の説明。
- **バージョン情報**：製品名、バージョン、開発者。
- **システム情報**：現在の内部データベース要約。

欄を畳んだときは、メニューがアイコンで表示されます。Tooltip が文言です。

---

## スクリーンショット

アプリ内マニュアルは現在の言語で `src/Takt.Scan/Docs/Guides/{言語}/index.html` を読み込みます。スクリーンショットは `src/Takt.Scan/Docs/Images/{言語}/` だけに置き、マニュアルと本 README で共用します。他言語フォルダーは内容が同じで、画面言語だけが異なります：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/system.png" alt="システム情報" width="860" />
</p>

<p align="center"><em>ヘルプ → システム情報</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/scan-in.png" alt="スキャン入庫" width="860" />
</p>

<p align="center"><em>スキャン入庫</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/scan-out.png" alt="スキャン出庫" width="860" />
</p>

<p align="center"><em>スキャン出庫</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/master.png" alt="マスターデータ" width="860" />
</p>

<p align="center"><em>マスター</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/process.png" alt="番号処理" width="860" />
</p>

<p align="center"><em>シリアル</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/report.png" alt="レポート照会" width="860" />
</p>

<p align="center"><em>レポート</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/perm.png" alt="認証" width="860" />
</p>

<p align="center"><em>認証</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/culture.png" alt="ローカライズ" width="860" />
</p>

<p align="center"><em>ローカライズ</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/help.png" alt="ドキュメント" width="860" />
</p>

<p align="center"><em>ドキュメント</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/license.png" alt="ライセンス" width="860" />
</p>

<p align="center"><em>ライセンス</em></p>

<p align="center">
  <img src="src/Takt.Scan/Docs/Images/ja-JP/about.png" alt="バージョン情報" width="860" />
</p>

<p align="center"><em>バージョン情報</em></p>

スクリーンショット更新：

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## ライセンス

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Takt.SerialScan |
| 製品名 | シリアルスキャン |
| 開発者 | Takt365 |
| バージョン | 0.1.0.0 |
| ライセンス | 専有ソフトウェア。許可なく複製、改変、配布、その他の利用はできません。 |
| 著作権 | Copyright (c) 2025-2026 節拍科技有限公司。無断転載を禁じます。 |

生産ラインを、顧客のタクトに合わせる。
