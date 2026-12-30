// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktMasterDataView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：基础数据页：挂载 ViewModel，操作列编辑与删除。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Scan.ViewModels;

namespace Takt.Scan.Views;

/// <summary>
/// 基础数据页。
/// </summary>
public sealed partial class TaktMasterDataView : UserControl
{
    /// <summary>
    /// 当前 ViewModel。
    /// </summary>
    public TaktMasterDataViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktMasterDataView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定 ViewModel 与权限服务，并按菜单权限显示页签。
    /// </summary>
    /// <param name="viewModel">
    /// 基础数据 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktMasterDataViewModel viewModel, ITaktRbacService rbac)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按菜单权限显示物料信息、仕向信息、运输方式页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiSelector1.Visibility = _rbac.Has(TaktPermCodes.MenuMaterial) ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector2.Visibility = _rbac.Has(TaktPermCodes.MenuModel) ? Visibility.Visible : Visibility.Collapsed;
        tbiSelector3.Visibility = _rbac.Has(TaktPermCodes.MenuDest) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 操作列编辑物料。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditMaterialClick(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanEditRow())
            return;
        if (sender is FrameworkElement { DataContext: TaktDtassetInvMbDto row })
            ViewModel.SelectedMaterial = row;
        if (ViewModel.UpdateMaterialCommand.CanExecute(null))
            await ViewModel.UpdateMaterialCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// 操作列编辑仕向。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditModelClick(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanEditRow())
            return;
        if (sender is FrameworkElement { DataContext: TaktDtassetInvXbDto row })
            ViewModel.SelectedModel = row;
        if (ViewModel.UpdateModelCommand.CanExecute(null))
            await ViewModel.UpdateModelCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// 操作列编辑运输方式。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditDestinationClick(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanEditRow())
            return;
        if (sender is FrameworkElement { DataContext: TaktDtassetInvLbDto row })
            ViewModel.SelectedDestination = row;
        if (ViewModel.UpdateDestinationCommand.CanExecute(null))
            await ViewModel.UpdateDestinationCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// 操作列删除物料。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteMaterialClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.MaterialSelectedCount <= 1 && sender is FrameworkElement { DataContext: TaktDtassetInvMbDto row })
            ViewModel.SelectedMaterial = row;
        if (ViewModel.DeleteMaterialCommand.CanExecute(null))
            await ViewModel.DeleteMaterialCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// 操作列删除仕向。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteModelClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.ModelSelectedCount <= 1 && sender is FrameworkElement { DataContext: TaktDtassetInvXbDto row })
            ViewModel.SelectedModel = row;
        if (ViewModel.DeleteModelCommand.CanExecute(null))
            await ViewModel.DeleteModelCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// 操作列删除运输方式。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteDestinationClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.DestinationSelectedCount <= 1 && sender is FrameworkElement { DataContext: TaktDtassetInvLbDto row })
            ViewModel.SelectedDestination = row;
        if (ViewModel.DeleteDestinationCommand.CanExecute(null))
            await ViewModel.DeleteDestinationCommand.ExecuteAsync(null);
    }
}
