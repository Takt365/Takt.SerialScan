// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.ViewModels
// 文件名称：TaktReportViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表（日报/月报 × 入库/出库）查询、分页与 EPPlus 导出。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Scan.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Scan.Localization;
using Takt.Scan.Controls;
using Takt.Models.Helpers;

namespace Takt.Scan.ViewModels;

/// <summary>
/// 报表查询。
/// </summary>
/// <remarks>
/// 日报按日期查询，月报按月份查询。导出可选择全部或当前页。
/// </remarks>
public partial class TaktReportViewModel : ObservableObject
{
    private readonly ITaktSerialReportService _report;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 入库日报分页。
    /// </summary>
    public TaktPagedSource<TaktSerialReportDto> DailyIn { get; } = new();

    /// <summary>
    /// 出库日报分页。
    /// </summary>
    public TaktPagedSource<TaktSerialReportDto> DailyOut { get; } = new();

    /// <summary>
    /// 入库月报分页。
    /// </summary>
    public TaktPagedSource<TaktSerialReportDto> MonthlyIn { get; } = new();

    /// <summary>
    /// 出库月报分页。
    /// </summary>
    public TaktPagedSource<TaktSerialReportDto> MonthlyOut { get; } = new();

    /// <summary>
    /// 日报查询日期。
    /// </summary>
    [ObservableProperty]
    public partial DateTimeOffset? DailyDate { get; set; } = DateTimeOffset.Now;

    /// <summary>
    /// 月报查询月份。
    /// </summary>
    [ObservableProperty]
    public partial DateTimeOffset? MonthDate { get; set; } = DateTimeOffset.Now;

    /// <summary>
    /// 页内状态文字。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.pleaseselectadateormonthtoquery.required";

    /// <summary>
    /// 查询或导出进行中。
    /// </summary>
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 创建报表查询视图模型。
    /// </summary>
    /// <param name="report">
    /// 序号报表服务。
    /// </param>
    /// <param name="appStatus">
    /// 主窗状态栏。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public TaktReportViewModel(
        ITaktSerialReportService report,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac)
    {
        _report = report;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
    }

    /// <summary>
    /// 查询入库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryDailyIn))]
    private void QueryDailyIn()
        => Query(TaktSerialReportDirection.In, monthly: false, DailyDate, DailyIn, "ui.text.inbounddailyreport.message", TaktPermCodes.ActionReportDailyInQuery);

    /// <summary>
    /// 查询出库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryDailyOut))]
    private void QueryDailyOut()
        => Query(TaktSerialReportDirection.Out, monthly: false, DailyDate, DailyOut, "ui.text.dekudaily.message", TaktPermCodes.ActionReportDailyOutQuery);

    /// <summary>
    /// 查询入库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryMonthlyIn))]
    private void QueryMonthlyIn()
        => Query(TaktSerialReportDirection.In, monthly: true, MonthDate, MonthlyIn, "ui.text.monthlywarehousingreport.message", TaktPermCodes.ActionReportMonthlyInQuery);

    /// <summary>
    /// 查询出库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryMonthlyOut))]
    private void QueryMonthlyOut()
        => Query(TaktSerialReportDirection.Out, monthly: true, MonthDate, MonthlyOut, "ui.text.outboundmonthlyreport.message", TaktPermCodes.ActionReportMonthlyOutQuery);

    /// <summary>
    /// 将日报日期恢复为当天并重新查询入库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetDailyIn))]
    private void ResetDailyIn()
    {
        if (!TryDemandReset(TaktPermCodes.ActionReportDailyInReset))
            return;
        DailyDate = DateTimeOffset.Now;
        Query(TaktSerialReportDirection.In, monthly: false, DailyDate, DailyIn, "ui.text.inbounddailyreport.message", TaktPermCodes.ActionReportDailyInQuery, demandQuery: false);
    }

    /// <summary>
    /// 将日报日期恢复为当天并重新查询出库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetDailyOut))]
    private void ResetDailyOut()
    {
        if (!TryDemandReset(TaktPermCodes.ActionReportDailyOutReset))
            return;
        DailyDate = DateTimeOffset.Now;
        Query(TaktSerialReportDirection.Out, monthly: false, DailyDate, DailyOut, "ui.text.dekudaily.message", TaktPermCodes.ActionReportDailyOutQuery, demandQuery: false);
    }

    /// <summary>
    /// 将月报月份恢复为当月并重新查询入库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetMonthlyIn))]
    private void ResetMonthlyIn()
    {
        if (!TryDemandReset(TaktPermCodes.ActionReportMonthlyInReset))
            return;
        MonthDate = DateTimeOffset.Now;
        Query(TaktSerialReportDirection.In, monthly: true, MonthDate, MonthlyIn, "ui.text.monthlywarehousingreport.message", TaktPermCodes.ActionReportMonthlyInQuery, demandQuery: false);
    }

    /// <summary>
    /// 将月报月份恢复为当月并重新查询出库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetMonthlyOut))]
    private void ResetMonthlyOut()
    {
        if (!TryDemandReset(TaktPermCodes.ActionReportMonthlyOutReset))
            return;
        MonthDate = DateTimeOffset.Now;
        Query(TaktSerialReportDirection.Out, monthly: true, MonthDate, MonthlyOut, "ui.text.outboundmonthlyreport.message", TaktPermCodes.ActionReportMonthlyOutQuery, demandQuery: false);
    }

    /// <summary>
    /// 刷新入库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadDailyIn))]
    private void ReloadDailyIn()
    {
        if (!TryDemandReload(TaktPermCodes.ActionReportDailyInReload))
            return;
        Query(TaktSerialReportDirection.In, monthly: false, DailyDate, DailyIn, "ui.text.inbounddailyreport.message", TaktPermCodes.ActionReportDailyInQuery, demandQuery: false);
    }

    /// <summary>
    /// 刷新出库日报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadDailyOut))]
    private void ReloadDailyOut()
    {
        if (!TryDemandReload(TaktPermCodes.ActionReportDailyOutReload))
            return;
        Query(TaktSerialReportDirection.Out, monthly: false, DailyDate, DailyOut, "ui.text.dekudaily.message", TaktPermCodes.ActionReportDailyOutQuery, demandQuery: false);
    }

    /// <summary>
    /// 刷新入库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadMonthlyIn))]
    private void ReloadMonthlyIn()
    {
        if (!TryDemandReload(TaktPermCodes.ActionReportMonthlyInReload))
            return;
        Query(TaktSerialReportDirection.In, monthly: true, MonthDate, MonthlyIn, "ui.text.monthlywarehousingreport.message", TaktPermCodes.ActionReportMonthlyInQuery, demandQuery: false);
    }

    /// <summary>
    /// 刷新出库月报。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadMonthlyOut))]
    private void ReloadMonthlyOut()
    {
        if (!TryDemandReload(TaktPermCodes.ActionReportMonthlyOutReload))
            return;
        Query(TaktSerialReportDirection.Out, monthly: true, MonthDate, MonthlyOut, "ui.text.outboundmonthlyreport.message", TaktPermCodes.ActionReportMonthlyOutQuery, demandQuery: false);
    }

    /// <summary>
    /// 是否可查询入库日报。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQueryDailyIn() => _rbac.Has(TaktPermCodes.ActionReportDailyInQuery);

    /// <summary>
    /// 是否可查询出库日报。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQueryDailyOut() => _rbac.Has(TaktPermCodes.ActionReportDailyOutQuery);

    /// <summary>
    /// 是否可查询入库月报。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQueryMonthlyIn() => _rbac.Has(TaktPermCodes.ActionReportMonthlyInQuery);

    /// <summary>
    /// 是否可查询出库月报。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQueryMonthlyOut() => _rbac.Has(TaktPermCodes.ActionReportMonthlyOutQuery);

    /// <summary>
    /// 是否可重置入库日报。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanResetDailyIn() => _rbac.Has(TaktPermCodes.ActionReportDailyInReset);

    /// <summary>
    /// 是否可重置出库日报。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanResetDailyOut() => _rbac.Has(TaktPermCodes.ActionReportDailyOutReset);

    /// <summary>
    /// 是否可重置入库月报。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanResetMonthlyIn() => _rbac.Has(TaktPermCodes.ActionReportMonthlyInReset);

    /// <summary>
    /// 是否可重置出库月报。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanResetMonthlyOut() => _rbac.Has(TaktPermCodes.ActionReportMonthlyOutReset);

    /// <summary>
    /// 是否可刷新入库日报。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadDailyIn() => _rbac.Has(TaktPermCodes.ActionReportDailyInReload);

    /// <summary>
    /// 是否可刷新出库日报。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadDailyOut() => _rbac.Has(TaktPermCodes.ActionReportDailyOutReload);

    /// <summary>
    /// 是否可刷新入库月报。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadMonthlyIn() => _rbac.Has(TaktPermCodes.ActionReportMonthlyInReload);

    /// <summary>
    /// 是否可刷新出库月报。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadMonthlyOut() => _rbac.Has(TaktPermCodes.ActionReportMonthlyOutReload);

    /// <summary>
    /// 是否可导出当前报表。
    /// </summary>
    /// <param name="permCode">
    /// 导出权限标识。
    /// </param>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExport(string permCode) => _rbac.Has(permCode);

    /// <summary>
    /// 是否可导出日报入库。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExportDailyIn() => CanExport(TaktPermCodes.ActionReportDailyInExport);

    /// <summary>
    /// 是否可导出日报出库。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExportDailyOut() => CanExport(TaktPermCodes.ActionReportDailyOutExport);

    /// <summary>
    /// 是否可导出月报入库。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExportMonthlyIn() => CanExport(TaktPermCodes.ActionReportMonthlyInExport);

    /// <summary>
    /// 是否可导出月报出库。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExportMonthlyOut() => CanExport(TaktPermCodes.ActionReportMonthlyOutExport);

    /// <summary>
    /// 校验报表重置。
    /// </summary>
    /// <param name="permCode">
    /// 重置权限标识。
    /// </param>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool TryDemandReset(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        StatusText = deny;
        _appStatus.Set("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 校验报表刷新。
    /// </summary>
    /// <param name="permCode">
    /// 刷新权限标识。
    /// </param>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool TryDemandReload(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        StatusText = deny;
        _appStatus.Set("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 导出入库日报。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanExportDailyIn))]
    private Task ExportDailyInAsync()
        => ExportAsync(
            DailyIn,
            TaktSerialReportDirection.In,
            TaktDateHelper.FormatDate((DailyDate ?? DateTimeOffset.Now)) + "_" + TaktDownloadName.Text("ui.text.inboundseriallist.message") + ".xlsx",
            "ui.text.inbounddailyreport.message",
            "ui.text.inbounddailyreport.message",
            TaktPermCodes.ActionReportDailyInExport);

    /// <summary>
    /// 导出出库日报。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanExportDailyOut))]
    private Task ExportDailyOutAsync()
        => ExportAsync(
            DailyOut,
            TaktSerialReportDirection.Out,
            TaktDateHelper.FormatDate((DailyDate ?? DateTimeOffset.Now)) + "_" + TaktDownloadName.Text("ui.text.outboundseriallist.message") + ".xlsx",
            "ui.text.dekudaily.message",
            "ui.text.dekudaily.message",
            TaktPermCodes.ActionReportDailyOutExport);

    /// <summary>
    /// 导出入库月报。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanExportMonthlyIn))]
    private Task ExportMonthlyInAsync()
        => ExportAsync(
            MonthlyIn,
            TaktSerialReportDirection.In,
            TaktDateHelper.FormatMonth((MonthDate ?? DateTimeOffset.Now)) + "_" + TaktDownloadName.Text("ui.text.inboundseriallist.message") + ".xlsx",
            "ui.text.monthlywarehousingreport.message",
            "ui.text.monthlywarehousingreport.message",
            TaktPermCodes.ActionReportMonthlyInExport);

    /// <summary>
    /// 导出出库月报。
    /// </summary>
    /// <returns>
    /// 导出任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanExportMonthlyOut))]
    private Task ExportMonthlyOutAsync()
        => ExportAsync(
            MonthlyOut,
            TaktSerialReportDirection.Out,
            TaktDateHelper.FormatMonth((MonthDate ?? DateTimeOffset.Now)) + "_" + TaktDownloadName.Text("ui.text.outboundseriallist.message") + ".xlsx",
            "ui.text.outboundmonthlyreport.message",
            "ui.text.outboundmonthlyreport.message",
            TaktPermCodes.ActionReportMonthlyOutExport);

    /// <summary>
    /// 按方向与周期查询并写入目标分页源。
    /// </summary>
    /// <param name="direction">
    /// 入库或出库。
    /// </param>
    /// <param name="monthly">
    /// true=月报，false=日报。
    /// </param>
    /// <param name="period">
    /// 日期或月份。
    /// </param>
    /// <param name="target">
    /// 写入的分页源。
    /// </param>
    /// <param name="label">
    /// 状态栏与提示中的报表名称。
    /// </param>
    /// <param name="permCode">
    /// 查询权限标识。
    /// </param>
    /// <param name="demandQuery">
    /// 为 true 时校验报表查询权限；重置与刷新已各自校验后传入 false。
    /// </param>
    private void Query(
        TaktSerialReportDirection direction,
        bool monthly,
        DateTimeOffset? period,
        TaktPagedSource<TaktSerialReportDto> target,
        string label,
        string permCode,
        bool demandQuery = true)
    {
        if (IsBusy || period is null)
            return;
        if (demandQuery && !_rbac.TryDemand(permCode, out var denyQuery))
        {
            StatusText = denyQuery;
            _appStatus.Set("ui.text.insufficientperms.message", denyQuery);
            return;
        }

        IsBusy = true;
        try
        {
            var rows = _report.Query(direction, period.Value.DateTime, monthly);
            target.SetItems(rows);

            var periodText = monthly
                ? TaktDateHelper.FormatMonth(period.Value)
                : TaktDateHelper.FormatDate(period.Value);
            StatusText = TaktLocalizer.Fill(
                "ui.text.labelperiodtexttargetcountrecords.message",
                ("label", TaktLocalizer.T(label)),
                ("periodText", periodText),
                ("target.Count", target.Count.ToString()));
            _appStatus.Set(TaktLocalizer.T(label) + TaktLocalizer.T("ui.text.querycompleted.success"), StatusText);
        }
        catch (Exception ex)
        {
            StatusText = TaktLocalizer.T(label) + TaktLocalizer.T("ui.text.queryfailed2.error") + ex.Message;
            _appStatus.Set(TaktLocalizer.T(label) + TaktLocalizer.T("ui.text.queryfailed.error"), StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 弹出导出范围窗后导出当前报表 Excel。
    /// </summary>
    /// <param name="source">
    /// 当前报表分页源。
    /// </param>
    /// <param name="direction">
    /// 入库或出库。
    /// </param>
    /// <param name="defaultFileName">
    /// 建议文件名。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="label">
    /// 状态栏与提示中的报表名称。
    /// </param>
    /// <param name="permCode">
    /// 导出权限标识。
    /// </param>
    /// <remarks>
    /// 全部写出当前查询全量，当前写出本页。建议文件名为原文件名去扩展名后追加 _yyyyMMddHHmmss。
    /// </remarks>
    private async Task ExportAsync(
        TaktPagedSource<TaktSerialReportDto> source,
        TaktSerialReportDirection direction,
        string defaultFileName,
        string sheetName,
        string label,
        string permCode)
    {
        if (IsBusy || source.Count == 0)
        {
            StatusText = "ui.text.pleasequerythedatafirstandthenexportit.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        if (!_rbac.TryDemand(permCode, out var denyExport))
        {
            StatusText = denyExport;
            _appStatus.Set("ui.text.insufficientperms.message", denyExport);
            return;
        }

        var choice = await _dialogs.ShowExportAsync(
            "ui.text.export.label",
            "ui.text.pleaseselecttheexportscope.required",
            source.Count,
            source.PageItems.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            StatusText = TaktLocalizer.Fill("ui.text.exportcanceledlabel.message", ("label", TaktLocalizer.T(label)));
            return;
        }

        var rows = choice == TaktExportDialogChoice.Current
            ? [.. source.PageItems]
            : source.AllItems;
        if (rows.Count == 0)
        {
            StatusText = "ui.text.therearenoexportablerecordsforthecurrentpage.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = Path.GetFileNameWithoutExtension(defaultFileName)
                + "_" + TaktDateHelper.FormatStamp(DateTime.Now)
                + Path.GetExtension(defaultFileName),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = TaktLocalizer.Fill("ui.text.exportcanceledlabel.message", ("label", TaktLocalizer.T(label)));
            return;
        }

        IsBusy = true;
        try
        {
            _report.ExportExcel(rows, direction, file.Path, TaktDownloadName.Text(sheetName), TaktDownloadName.Text);
            StatusText = TaktLocalizer.Fill(
                "ui.text.labelexportedrowscountrecordsfilepath.success",
                ("label", TaktLocalizer.T(label)),
                ("rows.Count", rows.Count.ToString()),
                ("file.Path", file.Path));
            _appStatus.Set(
                TaktLocalizer.Fill("ui.text.labelexportsuccessful.success", ("label", TaktLocalizer.T(label))),
                StatusText);
            await _dialogs.ShowInfoAsync(
                "ui.text.exportresults.message",
                TaktLocalizer.Fill(
                    "ui.text.exportedsuccessfullyrnrowsrnpath.success",
                    ("label", TaktLocalizer.T(label)),
                    ("rows.Count", rows.Count.ToString()),
                    ("file.Path", file.Path)));
        }
        catch (Exception ex)
        {
            StatusText = TaktLocalizer.Fill("ui.text.labelexportfailed2.error", ("label", TaktLocalizer.T(label))) + ex.Message;
            _appStatus.Set(
                TaktLocalizer.Fill("ui.text.labelexportfailed.error", ("label", TaktLocalizer.T(label))),
                StatusText);
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}

