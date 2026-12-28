// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktScanOutViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描出库页 ViewModel。本次扫描记录降序显示，最近的在上方。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.Localization;
using Takt.Wpf.Controls;
using Takt.Models.Helpers;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 扫描出库。
/// </summary>
public partial class TaktScanOutViewModel : ObservableObject
{
    private readonly ITaktScanStockService _scanStock;
    private readonly ITaktScanOperLogService _operLog;
    private readonly TaktDbConnectionViewModel _connection;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktRbacService _rbac;
    private bool _lookupsLoaded;
    private readonly List<TaktScanSessionDto> _sessionRows = [];
    private int _sessionSeq;

    /// <summary>
    /// 条码输入。
    /// </summary>
    [ObservableProperty]
    public partial string SerialText { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号（必填；落库 OutInvoice）。
    /// </summary>
    [ObservableProperty]
    public partial string InvoiceText { get; set; } = string.Empty;

    /// <summary>
    /// 出库日期。
    /// </summary>
    [ObservableProperty]
    public partial DateTimeOffset? OutDate { get; set; } = DateTimeOffset.Now;

    /// <summary>
    /// 仕向列表。
    /// </summary>
    public ObservableCollection<TaktSelectOption> Origins { get; } = [];

    /// <summary>
    /// 运输方式列表。
    /// </summary>
    public ObservableCollection<TaktSelectOption> Destinations { get; } = [];

    /// <summary>
    /// 选中仕向。
    /// </summary>
    [ObservableProperty]
    public partial TaktSelectOption? SelectedOrigin { get; set; }

    /// <summary>
    /// 选中运输方式。
    /// </summary>
    [ObservableProperty]
    public partial TaktSelectOption? SelectedDestination { get; set; }

    /// <summary>
    /// 解锁口令。
    /// </summary>
    [ObservableProperty]
    public partial string UnlockText { get; set; } = string.Empty;

    /// <summary>
    /// 是否锁定。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSerialEnabled))]
    [NotifyPropertyChangedFor(nameof(IsUnlockVisible))]
    public partial bool IsLocked { get; set; }

    /// <summary>
    /// 累计数量。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReadyHintVisible))]
    [NotifyPropertyChangedFor(nameof(IsTotalQtyVisible))]
    [NotifyPropertyChangedFor(nameof(IsResultBannerVisible))]
    public partial int TotalQty { get; set; } = 0;

    /// <summary>
    /// 最近结果。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReadyHintVisible))]
    [NotifyPropertyChangedFor(nameof(IsTotalQtyVisible))]
    [NotifyPropertyChangedFor(nameof(IsResultBannerVisible))]
    public partial string LastResultText { get; set; } = "ui.text.pleasefillintheshippingordernumberandselc30405.required";

    /// <summary>
    /// 最近结果是否错误（红色显示）。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReadyHintVisible))]
    [NotifyPropertyChangedFor(nameof(IsTotalQtyVisible))]
    [NotifyPropertyChangedFor(nameof(IsResultBannerVisible))]
    public partial bool IsLastResultError { get; set; }

    /// <summary>
    /// 累计栏是否显示待扫描提示。
    /// </summary>
    /// <remarks>
    /// 累计为 0、结果不是错误，且文案仍是出库就绪提示时为 true。此时累计栏显示提示，结果条隐藏，避免重复。
    /// </remarks>
    public bool IsReadyHintVisible =>
        TotalQty == 0
        && !IsLastResultError
        && IsIdleHint(LastResultText);

    /// <summary>
    /// 累计栏是否显示数量。
    /// </summary>
    /// <remarks>
    /// 待扫描提示可见时隐藏数量，避免累计栏同时出现 0 与提示。
    /// </remarks>
    public bool IsTotalQtyVisible => !IsReadyHintVisible;

    /// <summary>
    /// 结果条是否显示。
    /// </summary>
    /// <remarks>
    /// 待扫描提示已写在累计栏时隐藏结果条。
    /// </remarks>
    public bool IsResultBannerVisible => !IsReadyHintVisible;

    /// <summary>
    /// 忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitSerialCommand))]
    [NotifyCanExecuteChangedFor(nameof(SubmitUnlockCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 条码框可用。
    /// </summary>
    public bool IsSerialEnabled => !IsLocked && !IsBusy;

    /// <summary>
    /// 解锁框可见。
    /// </summary>
    public bool IsUnlockVisible => IsLocked;

    /// <summary>
    /// 本次扫描记录。
    /// </summary>
    /// <remarks>
    /// 按扫描时间降序，最近一条在上方。
    /// </remarks>
    public TaktPagedSource<TaktScanSessionDto> ScanRows { get; } = new();

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="scanStock">
    /// 扫描出库服务。
    /// </param>
    /// <param name="operLog">
    /// 操作日志服务。
    /// </param>
    /// <param name="connection">
    /// 共享数据库连接。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public TaktScanOutViewModel(
        ITaktScanStockService scanStock,
        ITaktScanOperLogService operLog,
        TaktDbConnectionViewModel connection,
        ITaktAppStatusService appStatus,
        ITaktRbacService rbac)
    {
        _scanStock = scanStock;
        _operLog = operLog;
        _connection = connection;
        _appStatus = appStatus;
        _rbac = rbac;
        TaktLocalizer.Changed += OnLookupLanguageChanged;
    }

    /// <summary>
    /// 仕向/运输方式是否已加载。
    /// </summary>
    /// <remarks>
    /// true=登录前置资源或出库页已成功取得仕向地与运输方式。
    /// </remarks>
    public bool HasLoadedLookups => _lookupsLoaded;

    /// <summary>
    /// 加载仕向/运输方式（登录前置资源或首次进入页时调用）。
    /// </summary>
    /// <returns>
    /// 加载完成任务。
    /// </returns>
    /// <remarks>
    /// 数据库读取在后台线程执行，结果回到界面线程写入下拉集合。
    /// 同时登记高级查询字典：Origin 为仕向地，Destination 为运输方式。
    /// </remarks>
    public async Task LoadLookupsAsync()
    {
        if (_lookupsLoaded)
            return;

        try
        {
            IsBusy = true;
            var (origins, destinations) = await Task.Run(() => (_scanStock.LoadOrigins(), _scanStock.LoadDestinations())).ConfigureAwait(true);

            Origins.Clear();
            foreach (var item in origins)
                Origins.Add(LocalizePlaceholder(item, "ui.text.officialposition.label"));

            Destinations.Clear();
            foreach (var item in destinations)
                Destinations.Add(LocalizePlaceholder(item, "ui.text.destination.label"));

            SelectedOrigin = Origins.FirstOrDefault();
            SelectedDestination = Destinations.FirstOrDefault();
            _lookupsLoaded = true;
            IsLastResultError = false;
            LastResultText = "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message";
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "出库主数据加载失败");
            IsLastResultError = true;
            LastResultText = "ui.text.failedtoloadmasterdata.error" + ex.Message;
            _appStatus.Set("ui.text.failedtoexportmasterdata.error", LastResultText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 条码回车提交。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitSerial))]
    private void SubmitSerial()
    {
        if (IsLocked || IsBusy)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanOutSubmit, out var denySubmit))
        {
            LastResultText = denySubmit;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientpermissions.message", denySubmit);
            return;
        }

        var sn = TaktSerialQtyParser.Normalize(SerialText);
        SerialText = sn;
        if (sn.Length == 0)
            return;

        var origin = SelectedOrigin;
        var dest = SelectedDestination;
        var sw = Stopwatch.StartNew();
        IsBusy = true;
        try
        {
            var result = _scanStock.ProcessOut(
                sn,
                InvoiceText ?? string.Empty,
                origin is null || origin.IsPlaceholder
                    ? "ui.text.officialposition.label"
                    : origin.Label,
                dest?.Value?.ToString() ?? "Desc",
                (OutDate ?? DateTimeOffset.Now).DateTime);

            sw.Stop();

            if (result.Success)
            {
                TotalQty += result.Qty;
                SerialText = string.Empty;
                IsLastResultError = false;
                LastResultText = TaktLocalizer.Fill(
                    "ui.text.resultmessageresultqtycumulativetotalqty.message",
                    ("result.Message", result.Message),
                    ("result.Qty", result.Qty.ToString()),
                    ("TotalQty", TotalQty.ToString()));
                AppendSessionRow(
                    sn,
                    result.Qty,
                    success: true,
                    result.Message,
                    InvoiceText ?? string.Empty,
                    origin is null || origin.IsPlaceholder
                        ? TaktLocalizer.T("ui.text.officialposition.label")
                        : origin.Label,
                    dest is null || dest.IsPlaceholder
                        ? TaktLocalizer.T("ui.text.destination.label")
                        : dest.Label ?? dest.Value?.ToString() ?? string.Empty);
                _appStatus.Set("ui.text.successfullyshippedoutofthewarehouse.success", LastResultText);
                TaktScanSoundHelper.PlayOk();
                _operLog.Write("scan-out", nameof(SubmitSerial), sn, LastResultText, string.Empty, true, (int)sw.ElapsedMilliseconds, true, _connection.InitDb);
                return;
            }

            TaktScanSoundHelper.PlayError();
            IsLastResultError = true;
            AppendSessionRow(
                sn,
                0,
                success: false,
                result.Message,
                InvoiceText ?? string.Empty,
                origin?.Label ?? string.Empty,
                dest?.Label ?? dest?.Value?.ToString() ?? string.Empty);
            if (result.RequireUnlock)
            {
                IsLocked = true;
                UnlockText = string.Empty;
                SerialText = string.Empty;
                LastResultText = result.Message;
                _appStatus.Set("ui.text.outboundlock.message", result.Message);
            }
            else
            {
                LastResultText = result.Message;
                _appStatus.Set("ui.text.departurefailed.error", result.Message);
            }

            _operLog.Write("scan-out", nameof(SubmitSerial), sn, result.Message, result.Message, false, (int)sw.ElapsedMilliseconds, true, _connection.InitDb);
        }
        catch (Exception ex)
        {
            sw.Stop();
            TaktScanSoundHelper.PlayError();
            IsLastResultError = true;
            LastResultText = "ui.text.outboundexception.message" + ex.Message;
            AppendSessionRow(
                sn,
                0,
                success: false,
                LastResultText,
                InvoiceText ?? string.Empty,
                origin?.Label ?? string.Empty,
                dest?.Label ?? dest?.Value?.ToString() ?? string.Empty);
            _appStatus.Set("ui.text.abnormaldelivery.message", LastResultText);
            _operLog.Write("scan-out", nameof(SubmitSerial), sn, TaktOperLogPayload.BuildFailure(ex), TaktOperLogPayload.FormatErrorMsg(ex), false, (int)sw.ElapsedMilliseconds, true, _connection.InitDb, ex);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsSerialEnabled));
        }
    }

    /// <summary>
    /// 解锁。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitUnlock))]
    private void SubmitUnlock()
    {
        if (!IsLocked || IsBusy)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanOutUnlock, out var denyUnlock))
        {
            LastResultText = denyUnlock;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientpermissions.message", denyUnlock);
            return;
        }

        IsBusy = true;
        try
        {
            var result = _scanStock.TryUnlock(UnlockText);
            if (!result.Success)
            {
                TaktScanSoundHelper.PlayError();
                IsLastResultError = true;
                LastResultText = result.Message;
                _appStatus.Set("ui.text.unlockfailed.error", result.Message);
                return;
            }

            IsLocked = false;
            UnlockText = string.Empty;
            SerialText = string.Empty;
            IsLastResultError = false;
            LastResultText = result.Message;
            _appStatus.Set("ui.text.unlocked.message", LastResultText);
            OnPropertyChanged(nameof(IsSerialEnabled));
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 离开本页或关闭窗口时清零累计和本次扫描记录（无界面清零按钮）。
    /// </summary>
    public void ClearSessionTotals()
    {
        TotalQty = 0;
        _sessionSeq = 0;
        _sessionRows.Clear();
        ScanRows.Clear();
        IsLastResultError = false;
        LastResultText = _lookupsLoaded
            ? "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message"
            : "ui.text.pleasefillintheshippingordernumberandselc30405.required";
    }

    /// <summary>
    /// 判断是否为出库页待扫描提示。
    /// </summary>
    /// <param name="text">
    /// 当前结果文案。
    /// </param>
    /// <returns>
    /// 仍是就绪提示时为 true。
    /// </returns>
    private static bool IsIdleHint(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return false;
        return MatchesHint(text, "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message")
            || MatchesHint(text, "ui.text.pleasefillintheshippingordernumberandselc30405.required");
    }

    /// <summary>
    /// 语言切换后刷新下拉占位项译文。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnLookupLanguageChanged(object? sender, EventArgs e)
    {
        RefreshPlaceholder(Origins, "ui.text.officialposition.label", SelectedOrigin, option => SelectedOrigin = option);
        RefreshPlaceholder(Destinations, "ui.text.destination.label", SelectedDestination, option => SelectedDestination = option);
    }

    /// <summary>
    /// 把占位项标签换成当前语言译文。
    /// </summary>
    /// <param name="item">
    /// 下拉项。
    /// </param>
    /// <param name="key">
    /// 占位翻译键。
    /// </param>
    /// <returns>
    /// 占位项返回译文标签；其余项原样返回。
    /// </returns>
    private static TaktSelectOption LocalizePlaceholder(TaktSelectOption item, string key)
    {
        if (!item.IsPlaceholder)
            return item;

        return new TaktSelectOption
        {
            Label = TaktLocalizer.T(key),
            Value = item.Value,
            IsPlaceholder = true
        };
    }

    /// <summary>
    /// 刷新集合中的占位项，并保持当前选中值。
    /// </summary>
    /// <param name="items">
    /// 下拉集合。
    /// </param>
    /// <param name="key">
    /// 占位翻译键。
    /// </param>
    /// <param name="selected">
    /// 当前选中项。
    /// </param>
    /// <param name="assign">
    /// 写回选中项。
    /// </param>
    private static void RefreshPlaceholder(
        ObservableCollection<TaktSelectOption> items,
        string key,
        TaktSelectOption? selected,
        Action<TaktSelectOption?> assign)
    {
        if (items.Count == 0 || !items[0].IsPlaceholder)
            return;

        var selectedValue = selected?.Value;
        items[0] = LocalizePlaceholder(items[0], key);
        assign(items.FirstOrDefault(item => Equals(item.Value, selectedValue)) ?? items[0]);
    }

    /// <summary>
    /// 判断文案是否等于指定提示的原文或当前语言译文。
    /// </summary>
    /// <param name="text">
    /// 当前结果文案。
    /// </param>
    /// <param name="source">
    /// 简体原文。
    /// </param>
    /// <returns>
    /// 原文或译文一致时为 true。
    /// </returns>
    private static bool MatchesHint(string text, string source) =>
        string.Equals(text, source, StringComparison.Ordinal)
        || string.Equals(text, TaktLocalizer.T(source), StringComparison.Ordinal);

    /// <summary>
    /// 把本次扫描写入记录表，最近一条插到最上方。
    /// </summary>
    /// <param name="serial">
    /// 扫描序号。
    /// </param>
    /// <param name="qty">
    /// 本次数量。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="message">
    /// 结果说明。
    /// </param>
    /// <param name="invoice">
    /// 出货单号。
    /// </param>
    /// <param name="origin">
    /// 仕向。
    /// </param>
    /// <param name="destination">
    /// 运输方式。
    /// </param>
    private void AppendSessionRow(
        string serial,
        int qty,
        bool success,
        string message,
        string invoice,
        string origin,
        string destination)
    {
        _sessionSeq++;
        _sessionRows.Insert(0, new TaktScanSessionDto
        {
            SeqNo = _sessionSeq,
            ScanTime = TaktDateHelper.FormatDateTime(DateTime.Now),
            Serial = serial,
            PartNo = TaktSerialQtyParser.ResolvePartNo(serial),
            Qty = qty,
            ResultText = TaktLocalizer.T(TaktResultDict.DisplayName(success)),
            Message = TaktLocalizer.T(message),
            InvoiceNo = invoice,
            Origin = origin,
            Destination = destination
        });
        ScanRows.SetItems(_sessionRows.ToList());
    }

    /// <summary>
    /// 基础数据变更后使出库下拉失效，下次进入时重载。
    /// </summary>
    public void InvalidateLookups()
    {
        _lookupsLoaded = false;
    }

    /// <summary>
    /// 刷新本次出库扫描记录。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadRows))]
    private void ReloadRows()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanOutReload, out var deny))
        {
            LastResultText = deny;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientpermissions.message", deny);
            return;
        }

        ScanRows.SetItems(_sessionRows.ToList());
    }

    /// <summary>
    /// 是否可刷新扫描记录。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadRows() => _rbac.Has(TaktPermCodes.ActionScanOutReload);

    /// <summary>
    /// 重新加载主数据。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadLookups))]
    private void ReloadLookups()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanOutRefresh, out var deny))
        {
            LastResultText = deny;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientpermissions.message", deny);
            return;
        }

        _lookupsLoaded = false;
        _ = LoadLookupsAsync();
    }

    /// <summary>
    /// 是否可提交条码。
    /// </summary>
    /// <returns>
    /// 未锁定、空闲且具备出库提交权限时为 true。
    /// </returns>
    private bool CanSubmitSerial() => !IsLocked && !IsBusy && _rbac.Has(TaktPermCodes.ActionScanOutSubmit);

    /// <summary>
    /// 是否可提交解锁口令。
    /// </summary>
    /// <returns>
    /// 已锁定、空闲且具备出库解锁权限时为 true。
    /// </returns>
    private bool CanSubmitUnlock() => IsLocked && !IsBusy && _rbac.Has(TaktPermCodes.ActionScanOutUnlock);

    /// <summary>
    /// 是否可刷新出库主数据。
    /// </summary>
    /// <returns>
    /// 具备出库刷新主数据权限时为 true。
    /// </returns>
    private bool CanReloadLookups() => _rbac.Has(TaktPermCodes.ActionScanOutRefresh);

    /// <summary>
    /// 忙碌变更后刷新条码可用与提交命令。
    /// </summary>
    /// <param name="value">
    /// 新的忙碌状态。
    /// </param>
    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsSerialEnabled));
        SubmitSerialCommand.NotifyCanExecuteChanged();
        SubmitUnlockCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 锁定变更后刷新提交命令。
    /// </summary>
    /// <param name="value">
    /// 新的锁定状态。
    /// </param>
    partial void OnIsLockedChanged(bool value)
    {
        SubmitSerialCommand.NotifyCanExecuteChanged();
        SubmitUnlockCommand.NotifyCanExecuteChanged();
    }
}

