// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktSerialProcessView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号处理页：挂载 ViewModel。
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
/// 序号处理页。
/// </summary>
public sealed partial class TaktSerialProcessView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktSerialProcessViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造序号处理页。
    /// </summary>
    public TaktSerialProcessView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定 ViewModel 与权限服务，并按菜单权限显示页签。
    /// </summary>
    /// <param name="viewModel">
    /// 序号处理 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktSerialProcessViewModel viewModel, ITaktRbacService rbac)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按菜单权限显示入库处理、出库处理页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiSelector1.Visibility = _rbac.Has(TaktPermCodes.MenuProcessIn) ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector2.Visibility = _rbac.Has(TaktPermCodes.MenuProcessOut) ? Visibility.Visible : Visibility.Collapsed;
    }
}
