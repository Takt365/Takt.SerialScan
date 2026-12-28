// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktScanStockResult.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描入库/出库处理结果。不是实体传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 扫描入库/出库处理结果。
/// </summary>
/// <remarks>
/// 仅用于扫描页回传成功、锁定与提示，不对应库表。
/// </remarks>
public sealed class TaktScanStockResult
{
    /// <summary>
    /// 是否业务成功。
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// 是否进入解锁态。
    /// </summary>
    /// <remarks>
    /// 失败且需口令时为 true。
    /// </remarks>
    public bool RequireUnlock { get; init; }

    /// <summary>
    /// 界面提示文案。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 本次解析数量。
    /// </summary>
    /// <remarks>
    /// 成功时累加；失败不扣减。
    /// </remarks>
    public int Qty { get; init; } = 0;

    /// <summary>
    /// 成功结果。
    /// </summary>
    /// <param name="message">
    /// 界面提示文案。
    /// </param>
    /// <param name="qty">
    /// 本次解析数量。
    /// </param>
    /// <returns>
    /// Success 为 true 的扫描结果。
    /// </returns>
    public static TaktScanStockResult Ok(string message, int qty) => new()
    {
        Success = true,
        RequireUnlock = false,
        Message = message,
        Qty = qty
    };

    /// <summary>
    /// 失败并锁定。
    /// </summary>
    /// <param name="message">
    /// 界面提示文案。
    /// </param>
    /// <returns>
    /// RequireUnlock 为 true 的扫描结果。
    /// </returns>
    public static TaktScanStockResult Locked(string message) => new()
    {
        Success = false,
        RequireUnlock = true,
        Message = message,
        Qty = 0
    };

    /// <summary>
    /// 失败但不锁定。
    /// </summary>
    /// <remarks>
    /// 如异常、参数不全。
    /// </remarks>
    /// <param name="message">
    /// 界面提示文案。
    /// </param>
    /// <returns>
    /// Success 与 RequireUnlock 均为 false 的扫描结果。
    /// </returns>
    public static TaktScanStockResult Fail(string message) => new()
    {
        Success = false,
        RequireUnlock = false,
        Message = message,
        Qty = 0
    };
}
