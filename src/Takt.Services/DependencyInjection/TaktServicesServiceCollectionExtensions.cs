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

using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Services.Validators;
using Takt.Models.Ports;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Services.Implementations.Auth;
using Takt.Services.Implementations.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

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
        TypeAdapterConfig<TaktScanOperLog, TaktScanOperLogDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        TypeAdapterConfig<TaktScanOperLog, TaktScanOperLogExportDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        services.AddSingleton<ITaktScanRunLogService, TaktScanRunLogService>();
        services.AddSingleton<ITaktScanLoginLogService, TaktScanLoginLogService>();
        services.AddSingleton<ITaktLogMaintenanceService, TaktLogMaintenanceService>();
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktScanOperLogService, TaktScanOperLogService>();
        services.AddSingleton<ITaktSeedService, TaktSeedService>();
        services.AddSingleton<ITaktBizEntityValidator, TaktBizEntityValidator>();
        services.AddSingleton<ITaktRbacService, TaktRbacService>();
        services.AddSingleton<TaktScanMenuService>();
        services.AddSingleton<ITaktScanMenuService>(sp => sp.GetRequiredService<TaktScanMenuService>());
        services.AddSingleton<ITaktScanCultureService, TaktScanCultureService>();
        services.AddSingleton<ITaktScanTranslationService, TaktScanTranslationService>();
        services.AddSingleton<ITaktScanStockService, TaktScanStockService>();
        services.AddSingleton<ITaktSerialReportService, TaktSerialReportService>();
        services.AddSingleton<ITaktSerialProcessService, TaktSerialProcessService>();
        services.AddSingleton<ITaktDtassetInvLbService, TaktDtassetInvLbService>();
        services.AddSingleton<ITaktDtassetInvMbService, TaktDtassetInvMbService>();
        services.AddSingleton<ITaktDtassetInvXbService, TaktDtassetInvXbService>();
        services.AddSingleton<ITaktDtassetScannerAllService, TaktDtassetScannerAllService>();
        services.AddSingleton<ITaktDtassetScannerInService, TaktDtassetScannerInService>();
        services.AddSingleton<ITaktDtassetScannerOutService, TaktDtassetScannerOutService>();
        services.AddSingleton<ITaktScanVerifyLogService, TaktScanVerifyLogService>();
        services.AddSingleton<ITaktScanRoleMenuService, TaktScanRoleMenuService>();
        services.AddSingleton<ITaktScanRoleService, TaktScanRoleService>();
        services.AddSingleton<ITaktScanUserRoleService, TaktScanUserRoleService>();
        services.AddSingleton<ITaktScanUserService, TaktScanUserService>();
        services.AddSingleton<TaktTabularFileHelper>();
        return services;
    }
}