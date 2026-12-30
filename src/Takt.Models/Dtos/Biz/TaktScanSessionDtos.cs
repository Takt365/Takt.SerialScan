// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktScanSessionDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：本次扫描记录行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 本次扫描记录行。
/// </summary>
/// <remarks>
/// 仅保存在当前页会话内。离开本页后清空。
/// 列表按扫描时间降序，最近一条在上方。
/// </remarks>
public sealed class TaktScanSessionDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// 列表主键。
    /// </remarks>
    public long Id { get; set; } = 0;


    /// <summary>
    /// 本次会话内的扫描序号，从 1 递增。
    /// </summary>
    public int SeqNo { get; init; }

    /// <summary>
    /// 扫描时间。
    /// </summary>
    /// <remarks>
    /// 格式 yyyy-MM-dd HH:mm:ss。
    /// </remarks>
    public string ScanTime { get; init; } = string.Empty;

    /// <summary>
    /// 扫描序号。
    /// </summary>
    public string Serial { get; init; } = string.Empty;

    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 序号满 10 位时取前 10 位，否则取整段序号。
    /// </remarks>
    public string PartNo { get; init; } = string.Empty;

    /// <summary>
    /// 数量。
    /// </summary>
    /// <remarks>
    /// 成功时为本次解析数量；失败时为 0。
    /// </remarks>
    public int Qty { get; init; }

    /// <summary>
    /// 结果。
    /// </summary>
    /// <remarks>
    /// 成功或失败。
    /// </remarks>
    public string ResultText { get; init; } = string.Empty;

    /// <summary>
    /// 说明。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// 仅出库填写。
    /// </remarks>
    public string InvoiceNo { get; init; } = string.Empty;

    /// <summary>
    /// 仕向。
    /// </summary>
    /// <remarks>
    /// 仅出库填写。
    /// </remarks>
    public string Origin { get; init; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// 仅出库填写。
    /// </remarks>
    public string Destination { get; init; } = string.Empty;
}
