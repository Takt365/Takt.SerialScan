// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktScanOutView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描出库页：主数据加载、条码/解锁回车。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using Takt.Models.Common;
using Takt.Models.Helpers;
using Takt.Scan.ViewModels;

namespace Takt.Scan.Views;

/// <summary>
/// 扫描出库页。
/// </summary>
public sealed partial class TaktScanOutView : UserControl
{
    private bool _sanitizing;

    /// <summary>
    /// 页面 ViewModel。
    /// </summary>
    public TaktScanOutViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktScanOutView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>
    /// 绑定 ViewModel。
    /// </summary>
    public void Attach(TaktScanOutViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(TaktScanOutViewModel.IsLocked)
                or nameof(TaktScanOutViewModel.IsBusy)
                or nameof(TaktScanOutViewModel.IsSerialEnabled))
            {
                DispatcherQueue.TryEnqueue(FocusActiveInput);
            }
        };
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Takt.Scan.Controls.TaktWaitOverlay.Attach(btnReloadLookups, () => ViewModel?.ReloadLookupsCommand, "ui.text.loading.status");
        Takt.Scan.Controls.TaktWaitOverlay.DeferLoad(this, () => ViewModel?.LoadLookupsAsync() ?? Task.CompletedTask);
        FocusActiveInput();
    }

    private void OnSerialKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter)
            return;
        e.Handled = true;
        if (ViewModel.SubmitSerialCommand.CanExecute(null))
            ViewModel.SubmitSerialCommand.Execute(null);
        FocusActiveInput();
    }

    private void OnUnlockKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter)
            return;
        e.Handled = true;
        if (ViewModel.SubmitUnlockCommand.CanExecute(null))
            ViewModel.SubmitUnlockCommand.Execute(null);
        FocusActiveInput();
    }

    private void OnSerialTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_sanitizing || sender is not TextBox box)
            return;

        var normalized = TaktSerialQtyParser.Normalize(box.Text);
        if (string.Equals(box.Text, normalized, StringComparison.Ordinal))
            return;

        _sanitizing = true;
        try
        {
            var caret = TaktStringHelper.GetLength(normalized);
            box.Text = normalized;
            box.SelectionStart = caret;
            if (ViewModel is not null)
                ViewModel.SerialText = normalized;
        }
        finally
        {
            _sanitizing = false;
        }
    }

    private void FocusActiveInput()
    {
        if (ViewModel is null)
            return;

        if (ViewModel.IsLocked)
            txtUnlock.Focus(FocusState.Programmatic);
        else if (ViewModel.IsSerialEnabled)
            txtSerial.Focus(FocusState.Programmatic);
    }
}
