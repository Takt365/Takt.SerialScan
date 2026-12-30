// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.ViewModels
// 文件名称：TaktShellViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：壳层 ViewModel：数据库连接摘要与帮助状态提示。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Scan.Localization;
using Takt.Scan.Services;

namespace Takt.Scan.ViewModels;

/// <summary>
/// 应用壳层：连接摘要、状态栏联动。
/// </summary>
public sealed class TaktShellViewModel
{
    /// <summary>
    /// 共享数据库连接。
    /// </summary>
    public TaktDbConnectionViewModel Connection { get; }

    /// <summary>
    /// 系统信息页：当前内部库摘要。
    /// </summary>
    public string EnvironmentDbText { get; }

    private readonly ITaktAppStatusService _appStatus;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktShellViewModel(
        TaktDbConnectionViewModel connection,
        ITaktAppStatusService appStatus)
    {
        Connection = connection;
        _appStatus = appStatus;
        EnvironmentDbText = TaktDocsScreenshotMode.Enabled
            ? TaktLocalizer.T(TaktDocsScreenshotMode.MaskDb)
            : BuildEnvironmentDbText();
    }

    /// <summary>
    /// 帮助菜单失败时写入状态栏。
    /// </summary>
    public void ShowStatusMessage(string message) => _appStatus.Set("ui.text.tips.label", message);

    /// <summary>
    /// 拼当前内部库摘要。
    /// </summary>
    /// <returns>
    /// 服务器、数据库与工作模式。
    /// </returns>
    private string BuildEnvironmentDbText()
    {
        var mode = TaktLocalizer.T(TaktDbWorkModeHelper.GetDisplayName(Connection.WorkMode));
        return Connection.Server + " / " + Connection.Database + "（" + mode + "）";
    }
}