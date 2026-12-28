// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktMainViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏与子页引用。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using Takt.Wpf.Services;
using Takt.Wpf.Composition;
using Takt.Wpf.Localization;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 主窗口 ViewModel。
/// </summary>
public partial class TaktMainViewModel : ObservableObject
{
    /// <summary>
    /// 壳层（连接摘要、帮助状态）。
    /// </summary>
    public TaktShellViewModel Shell { get; }

    /// <summary>
    /// 扫描入库。
    /// </summary>
    public TaktScanInViewModel ScanIn { get; }

    /// <summary>
    /// 扫描出库。
    /// </summary>
    public TaktScanOutViewModel ScanOut { get; }

    /// <summary>
    /// 基础数据。
    /// </summary>
    public TaktMasterDataViewModel MasterData { get; }

    /// <summary>
    /// 报表查询。
    /// </summary>
    public TaktReportViewModel Report { get; }

    /// <summary>
    /// 系统日志。
    /// </summary>
    public TaktSystemLogViewModel Log { get; }

    /// <summary>
    /// 序号处理。
    /// </summary>
    public TaktSerialProcessViewModel Process { get; }

    /// <summary>
    /// 权限管理。
    /// </summary>
    public TaktPermViewModel Perm { get; }

    /// <summary>
    /// 语言管理。
    /// </summary>
    public TaktLanguageManageViewModel Language { get; }

    /// <summary>
    /// 翻译管理。
    /// </summary>
    public TaktTranslationManageViewModel Translation { get; }

    /// <summary>
    /// 状态栏左侧执行状态（最多 40 字）。
    /// </summary>
    [ObservableProperty]
    public partial string ExecutionStatusText { get; set; } = "ui.text.ready.message";

    /// <summary>
    /// 完整状态文案（悬停提示）。
    /// </summary>
    [ObservableProperty]
    public partial string ExecutionStatusDetailText { get; set; } = "ui.text.ready.message";

    /// <summary>
    /// 状态栏中间版权文案。
    /// </summary>
    public string CopyrightText => TaktAppCopyright.Text;

    /// <summary>
    /// 状态栏右侧版本文案。
    /// </summary>
    public string VersionText => TaktAppCopyright.VersionText;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktMainViewModel(
        TaktShellViewModel shell,
        TaktScanInViewModel scanIn,
        TaktScanOutViewModel scanOut,
        TaktMasterDataViewModel masterData,
        TaktReportViewModel report,
        TaktSystemLogViewModel log,
        TaktSerialProcessViewModel process,
        TaktPermViewModel perm,
        TaktLanguageManageViewModel language,
        TaktTranslationManageViewModel translation,
        ITaktAppStatusService appStatus)
    {
        Shell = shell;
        ScanIn = scanIn;
        ScanOut = scanOut;
        MasterData = masterData;
        Report = report;
        Log = log;
        Process = process;
        Perm = perm;
        Language = language;
        Translation = translation;
        _appStatus = appStatus;
        appStatus.Changed += (_, _) => ApplyStatus(appStatus);
        TaktLocalizer.Changed += (_, _) => ApplyStatus(_appStatus);
        appStatus.Set("ui.text.ready.message");
        ApplyStatus(appStatus);
    }

    /// <summary>
    /// 状态栏服务。
    /// </summary>
    private readonly ITaktAppStatusService _appStatus;

    /// <summary>
    /// 按当前语言刷新状态栏短文案与完整说明。
    /// </summary>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    private void ApplyStatus(ITaktAppStatusService appStatus)
    {
        ExecutionStatusText = TaktAppStatusService.TruncateForStatusBar(TaktLocalizer.T(appStatus.Message));
        ExecutionStatusDetailText = TaktLocalizer.T(appStatus.DetailMessage);
        OnPropertyChanged(nameof(CopyrightText));
        OnPropertyChanged(nameof(VersionText));
    }
}

