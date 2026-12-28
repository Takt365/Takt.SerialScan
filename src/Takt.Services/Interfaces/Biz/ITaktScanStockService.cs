// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktScanStockService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描入库/出库与主数据下拉契约。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 扫描入库/出库服务。
/// </summary>
public interface ITaktScanStockService
{
    /// <summary>
    /// 加载仕向地下拉。
    /// </summary>
    /// <returns>
    /// 仕向地下拉项，含占位「仕向地」。
    /// </returns>
    IReadOnlyList<TaktSelectOption> LoadOrigins();

    /// <summary>
    /// 加载运输方式下拉。
    /// </summary>
    /// <returns>
    /// 运输方式下拉项，含占位「运输方式」。
    /// </returns>
    IReadOnlyList<TaktSelectOption> LoadDestinations();

    /// <summary>
    /// 处理一次入库扫描。
    /// </summary>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <returns>
    /// 入库处理结果。
    /// </returns>
    TaktScanStockResult ProcessIn(string serial);

    /// <summary>
    /// 处理一次出库扫描。
    /// </summary>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <param name="invoice">
    /// 出货单号（必填）。
    /// </param>
    /// <param name="originDisplay">
    /// 仕向展示串（与下拉 Label 一致）。
    /// </param>
    /// <param name="destinationCode">
    /// 运输方式 LB001。
    /// </param>
    /// <param name="outDate">
    /// 出库日期。
    /// </param>
    /// <returns>
    /// 出库处理结果。
    /// </returns>
    TaktScanStockResult ProcessOut(
        string serial,
        string invoice,
        string originDisplay,
        string destinationCode,
        DateTime outDate);

    /// <summary>
    /// 校验邮件下发的临时解锁密码。
    /// </summary>
    /// <param name="unlockPassword">
    /// 解锁密码。
    /// </param>
    /// <returns>
    /// 解锁结果。
    /// </returns>
    /// <remarks>
    /// 有效期 5 分钟，一次性。
    /// </remarks>
    TaktScanStockResult TryUnlock(string unlockPassword);
}
