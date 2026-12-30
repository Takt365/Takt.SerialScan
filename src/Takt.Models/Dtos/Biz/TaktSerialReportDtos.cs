// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktSerialReportDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表明细行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 序号报表明细行。
/// </summary>
public sealed class TaktSerialReportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// 列表主键。
    /// </remarks>
    public long Id { get; set; } = 0;


    /// <summary>
    /// 业务日期（入库日或出货日）yyyyMMdd。
    /// </summary>
    public string BizDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号（仅出库）。
    /// </summary>
    public string InvoiceNo { get; set; } = string.Empty;

    /// <summary>
    /// 品号。
    /// </summary>
    public string PartNo { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    public string PartName { get; set; } = string.Empty;

    /// <summary>
    /// 序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 数量。
    /// </summary>
    public int Qty { get; set; } = 0;

    /// <summary>
    /// 运输方式（仅出库）。
    /// </summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// 仕向（仅出库）。
    /// </summary>
    public string Origin { get; set; } = string.Empty;
}
