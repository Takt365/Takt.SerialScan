// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.DependencyInjection
// 文件名称：TaktServicesServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Services 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Services.Interfaces;

namespace Takt.Services.DependencyInjection;

/// <summary>
/// 业务服务注册扩展。
/// </summary>
public static class TaktServicesServiceCollectionExtensions
{
    /// <summary>
    /// 注册本机信息与操作日志等业务单例。
    /// </summary>
    public static IServiceCollection AddTaktServices(this IServiceCollection services)
    {
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktOperLogService, TaktOperLogService>();
        return services;
    }
}