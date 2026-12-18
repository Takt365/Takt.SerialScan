// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Infrastructure.DependencyInjection
// 文件名称：TaktInfrastructureServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Infrastructure 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;

namespace Takt.Infrastructure.DependencyInjection;

/// <summary>
/// Infrastructure 服务注册扩展。
/// </summary>
public static class TaktInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// 注册基础设施单例（当前无额外仓储）。
    /// </summary>
    public static IServiceCollection AddTaktInfrastructure(this IServiceCollection services) => services;
}