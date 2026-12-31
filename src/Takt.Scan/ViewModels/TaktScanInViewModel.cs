// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.ViewModels
// 文件名称：TaktScanInViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描入库页 ViewModel。本次扫描记录降序显示，最近的在上方。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Scan.Services;
using Takt.Scan.Localization;
using Takt.Scan.Controls;
using Takt.Models.Helpers;

namespace Takt.Scan.ViewModels;

/// <summary>
/// 扫描入库。
/// </summary>
public partial class TaktScanInViewModel : ObservableObject
{
    private readonly ITaktScanStockService _scanStock;
    private readonly ITaktScanOperLogService _operLog;
    private readonly TaktDbConnectionViewModel _connection;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktRbacService _rbac;
    private readonly List<TaktScanSessionDto> _sessionRows = [];
    private int _sessionSeq;

    /// <summary>
    /// 条码输入。
    /// </summary>
    [ObservableProperty]
    public partial string SerialText { get; set; } = string.Empty;

    /// <summary>
    /// 解锁口令输入。
    /// </summary>
    [ObservableProperty]
    public partial string UnlockText { get; set; } = string.Empty;

    /// <summary>
    /// 是否锁定（需输入邮件下发的临时密码）。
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
    /// 最近一次结果摘要。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReadyHintVisible))]
    [NotifyPropertyChangedFor(nameof(IsTotalQtyVisible))]
    [NotifyPropertyChangedFor(nameof(IsResultBannerVisible))]
    public partial string LastResultText { get; set; } = "ui.text.readypleasescanthebarcodeandpressenter.message";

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
    /// 累计为 0、结果不是错误，且文案仍是入库就绪提示时为 true。此时累计栏显示提示，结果条隐藏，避免重复。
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
    /// 扫描入库服务。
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
    public TaktScanInViewModel(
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
    }

    /// <summary>
    /// 刷新本次入库扫描记录。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private void Reload()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanInReload, out var deny))
        {
            LastResultText = deny;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientperms.message", deny);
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
    private bool CanReload() => _rbac.Has(TaktPermCodes.ActionScanInReload);

    /// <summary>
    /// 条码回车提交。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitSerial))]
    private void SubmitSerial()
    {
        if (IsLocked || IsBusy)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanInSubmit, out var denySubmit))
        {
            LastResultText = denySubmit;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientperms.message", denySubmit);
            return;
        }

        var sn = TaktSerialQtyParser.Normalize(SerialText);
        SerialText = sn;
        if (sn.Length == 0)
            return;

        var sw = Stopwatch.StartNew();
        IsBusy = true;
        try
        {
            var result = _scanStock.ProcessIn(sn);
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
                AppendSessionRow(sn, result.Qty, success: true, result.Message);
                _appStatus.Set("ui.text.storagesuccessful.success", LastResultText);
                TaktScanSoundHelper.PlayOk();
                _operLog.Write("scan-in", nameof(SubmitSerial), sn, LastResultText, string.Empty, true, (int)sw.ElapsedMilliseconds, true, _connection.InitDb);
                return;
            }

            TaktScanSoundHelper.PlayError();
            IsLastResultError = true;
            AppendSessionRow(sn, 0, success: false, result.Message);
            if (result.RequireUnlock)
            {
                IsLocked = true;
                UnlockText = string.Empty;
                SerialText = string.Empty;
                LastResultText = result.Message;
                _appStatus.Set("ui.text.inboundlock.message", result.Message);
            }
            else
            {
                LastResultText = result.Message;
                _appStatus.Set("ui.text.storagefailed.error", result.Message);
            }

            _operLog.Write("scan-in", nameof(SubmitSerial), sn, result.Message, result.Message, false, (int)sw.ElapsedMilliseconds, true, _connection.InitDb);
        }
        catch (Exception ex)
        {
            sw.Stop();
            TaktScanSoundHelper.PlayError();
            IsLastResultError = true;
            LastResultText = "ui.text.storageexception2.message" + ex.Message;
            AppendSessionRow(sn, 0, success: false, LastResultText);
            _appStatus.Set("ui.text.storageexception.message", LastResultText);
            _operLog.Write("scan-in", nameof(SubmitSerial), sn, TaktOperLogPayload.BuildFailure(ex), TaktOperLogPayload.FormatErrorMsg(ex), false, (int)sw.ElapsedMilliseconds, true, _connection.InitDb, ex);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsSerialEnabled));
        }
    }

    /// <summary>
    /// 解锁口令回车。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmitUnlock))]
    private void SubmitUnlock()
    {
        if (!IsLocked || IsBusy)
            return;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScanInUnlock, out var denyUnlock))
        {
            LastResultText = denyUnlock;
            IsLastResultError = true;
            _appStatus.Set("ui.text.insufficientperms.message", denyUnlock);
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
        LastResultText = "ui.text.readypleasescanthebarcodeandpressenter.message";
    }

    /// <summary>
    /// 判断是否为入库页待扫描提示。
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
        return string.Equals(text, "ui.text.readypleasescanthebarcodeandpressenter.message", StringComparison.Ordinal)
            || string.Equals(text, TaktLocalizer.T("ui.text.readypleasescanthebarcodeandpressenter.message"), StringComparison.Ordinal);
    }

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
    private void AppendSessionRow(string serial, int qty, bool success, string message)
    {
        _sessionSeq++;
        _sessionRows.Insert(0, new TaktScanSessionDto
        {
            Id = _sessionSeq,
            SeqNo = _sessionSeq,
            ScanTime = TaktDateHelper.FormatDateTime(DateTime.Now),
            Serial = serial,
            PartNo = TaktSerialQtyParser.ResolvePartNo(serial),
            Qty = qty,
            ResultText = TaktLocalizer.T(TaktResultDict.DisplayName(success)),
            Message = TaktLocalizer.T(message)
        });
        ScanRows.SetItems(_sessionRows.ToList());
    }

    /// <summary>
    /// 是否可提交条码。
    /// </summary>
    /// <returns>
    /// 未锁定、空闲且具备入库提交权限时为 true。
    /// </returns>
    private bool CanSubmitSerial() => !IsLocked && !IsBusy && _rbac.Has(TaktPermCodes.ActionScanInSubmit);

    /// <summary>
    /// 是否可提交解锁口令。
    /// </summary>
    /// <returns>
    /// 已锁定、空闲且具备入库解锁权限时为 true。
    /// </returns>
    private bool CanSubmitUnlock() => IsLocked && !IsBusy && _rbac.Has(TaktPermCodes.ActionScanInUnlock);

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

