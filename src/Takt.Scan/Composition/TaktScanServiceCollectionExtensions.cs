// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Composition
// 文件名称：TaktScanServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：WinUI 层 MS.DI 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Scan.Services;
using Takt.Scan.ViewModels;
using Takt.Scan.Views;

namespace Takt.Scan.Composition;

/// <summary>
/// WinUI 服务注册扩展。
/// </summary>
public static class TaktScanServiceCollectionExtensions
{
    /// <summary>
    /// 注册状态栏、对话框、数据库会话与各页 ViewModel、窗口。
    /// </summary>
    public static IServiceCollection AddTaktScan(this IServiceCollection services)
    {
        services.AddSingleton<ITaktAppStatusService, TaktAppStatusService>();
        services.AddSingleton<ITaktDialogService, TaktDialogService>();
        services.AddSingleton<TaktDbConnectionViewModel>();
        services.AddSingleton<TaktShellViewModel>();
        services.AddSingleton<TaktScanInViewModel>();
        services.AddSingleton<TaktScanOutViewModel>();
        services.AddSingleton<TaktMasterDataViewModel>();
        services.AddSingleton<TaktReportViewModel>();
        services.AddSingleton<TaktSerialProcessViewModel>();
        services.AddSingleton<TaktPermViewModel>();
        services.AddSingleton<TaktCultureManageViewModel>();
        services.AddSingleton<TaktTranslationManageViewModel>();
        services.AddTransient<TaktLoginViewModel>();
        services.AddTransient<TaktLoginWindow>();
        services.AddSingleton<TaktSystemLogViewModel>();
        services.AddSingleton<TaktMainViewModel>();
        services.AddTransient<TaktMainWindow>();
        return services;
    }
}