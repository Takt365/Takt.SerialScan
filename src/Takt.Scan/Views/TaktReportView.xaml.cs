// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktReportView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表页：挂载 ViewModel。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Scan.ViewModels;

namespace Takt.Scan.Views;

/// <summary>
/// 报表查询页。
/// </summary>
public sealed partial class TaktReportView : UserControl
{
    /// <summary>
    /// 当前 ViewModel。
    /// </summary>
    public TaktReportViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktReportView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定 ViewModel 与权限服务，并按菜单权限显示页签。
    /// </summary>
    /// <param name="viewModel">
    /// 报表查询 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktReportViewModel viewModel, ITaktRbacService rbac)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按菜单权限显示日报、月报及其入库、出库页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        var showDailyIn = _rbac.Has(TaktPermCodes.MenuReportDailyIn);
        var showDailyOut = _rbac.Has(TaktPermCodes.MenuReportDailyOut);
        var showMonthlyIn = _rbac.Has(TaktPermCodes.MenuReportMonthlyIn);
        var showMonthlyOut = _rbac.Has(TaktPermCodes.MenuReportMonthlyOut);
        tbiSelector2.Visibility = showDailyIn ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector3.Visibility = showDailyOut ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector5.Visibility = showMonthlyIn ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector6.Visibility = showMonthlyOut ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector1.Visibility = showDailyIn || showDailyOut || _rbac.Has(TaktPermCodes.MenuReportDaily)
            ? Visibility.Visible
            : Visibility.Collapsed;
        tbiSelector4.Visibility = showMonthlyIn || showMonthlyOut || _rbac.Has(TaktPermCodes.MenuReportMonthly)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }
}
