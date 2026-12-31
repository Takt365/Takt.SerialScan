// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.ViewModels
// 文件名称：TaktSerialProcessViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号处理（入库/出库，仅一天）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Scan.Services;
using Takt.Models.Helpers;

namespace Takt.Scan.ViewModels;

/// <summary>
/// 序号处理。
/// </summary>
public partial class TaktSerialProcessViewModel : ObservableObject
{
    private readonly ITaktSerialProcessService _process;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktRbacService _rbac;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ProcessInCommand))]
    public partial DateTimeOffset? InDay { get; set; } = DateTimeOffset.Now;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ProcessOutCommand))]
    public partial DateTimeOffset? OutDay { get; set; } = DateTimeOffset.Now;

    [ObservableProperty]
    public partial string InStatusText { get; set; } = "ui.text.executewarehousingprocessingafterselecti.message";

    [ObservableProperty]
    public partial string OutStatusText { get; set; } = "ui.text.executeoutboundprocessingafterselectinga.message";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ProcessInCommand))]
    [NotifyCanExecuteChangedFor(nameof(ProcessOutCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="process">
    /// 序号处理服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public TaktSerialProcessViewModel(
        ITaktSerialProcessService process,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac)
    {
        _process = process;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
    }

    [RelayCommand(CanExecute = nameof(CanProcessIn))]
    private async Task ProcessInAsync()
    {
        if (IsBusy || InDay is null)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionProcessIn, out var denyIn))
        {
            InStatusText = denyIn;
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyIn);
            return;
        }

        var day = InDay.Value.Date;
        var ok = await _dialogs.ConfirmAsync(
            "ui.text.warehousing.title",
            Takt.Scan.Localization.TaktLocalizer.Fill("ui.text.dialogrebuildinbound.confirm", ("day", TaktDateHelper.FormatDate(day))),
            "ui.text.startprocessing.label",
            "ui.text.cancel.label",
            "ui.text.msgdayresultsoverwritten.message");
        if (!ok)
            return;

        IsBusy = true;
        try
        {
            var result = await Task.Run(() => _process.ProcessInDay(day));
            InStatusText = result.Message;
            _appStatus.Set(result.Success ? "ui.text.warehouseprocessingcompleted.success" : "ui.text.inboundprocessingfailed.error", result.Message);
            if (result.Success)
                await _dialogs.ShowInfoAsync("ui.text.warehousing.title", result.Message);
            else
                await _dialogs.ShowErrorAsync("ui.text.inboundprocessingfailed.error", result.Message);
        }
        catch (Exception ex)
        {
            InStatusText = "ui.text.storageprocessingexception.message" + ex.Message;
            _appStatus.Set("ui.text.exceptioninwarehousingprocessing.message", InStatusText);
            await _dialogs.ShowErrorAsync("ui.text.inboundprocessingfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanProcessOut))]
    private async Task ProcessOutAsync()
    {
        if (IsBusy || OutDay is null)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionProcessOut, out var denyOut))
        {
            OutStatusText = denyOut;
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyOut);
            return;
        }

        var day = OutDay.Value.Date;
        var ok = await _dialogs.ConfirmAsync(
            "ui.text.outboundprocessing.title",
            Takt.Scan.Localization.TaktLocalizer.Fill("ui.text.dialogrebuildoutbound.confirm", ("day", TaktDateHelper.FormatDate(day))),
            "ui.text.startprocessing.label",
            "ui.text.cancel.label",
            "ui.text.msgdayresultsoverwritten.message");
        if (!ok)
            return;

        IsBusy = true;
        try
        {
            var result = await Task.Run(() => _process.ProcessOutDay(day));
            OutStatusText = result.Message;
            _appStatus.Set(result.Success ? "ui.text.outboundprocessingcompleted.success" : "ui.text.outboundprocessingfailed.error", result.Message);
            if (result.Success)
                await _dialogs.ShowInfoAsync("ui.text.outboundprocessing.title", result.Message);
            else
                await _dialogs.ShowErrorAsync("ui.text.outboundprocessingfailed.error", result.Message);
        }
        catch (Exception ex)
        {
            OutStatusText = "ui.text.outboundprocessingexception2.message" + ex.Message;
            _appStatus.Set("ui.text.outboundprocessingexception.message", OutStatusText);
            await _dialogs.ShowErrorAsync("ui.text.outboundprocessingfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 是否可执行入库处理。
    /// </summary>
    /// <returns>
    /// 已选日期、空闲且具备入库处理权限时为 true。
    /// </returns>
    private bool CanProcessIn() => !IsBusy && InDay is not null && _rbac.Has(TaktPermCodes.ActionProcessIn);

    /// <summary>
    /// 是否可执行出库处理。
    /// </summary>
    /// <returns>
    /// 已选日期、空闲且具备出库处理权限时为 true。
    /// </returns>
    private bool CanProcessOut() => !IsBusy && OutDay is not null && _rbac.Has(TaktPermCodes.ActionProcessOut);
}

