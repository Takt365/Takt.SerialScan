// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetScannerOutSub.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：出库汇总表实体，对应 DTASSET_SCANNER_OUT_SUB（既有库表，非 CodeFirst）。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// 出库汇总表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_SCANNER_OUT_SUB。既有库表，禁止 CodeFirst 建表。
/// </remarks>
[SugarTable("DTASSET_SCANNER_OUT_SUB", "出库汇总表")]
public class TaktDtassetScannerOutSub
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// 列 OUTS001。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS001", ColumnDescription = "出库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS002。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS002", ColumnDescription = "出货单号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    /// <remarks>
    /// 列 OUTS003。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS003", ColumnDescription = "仕向地", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS004。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS004", ColumnDescription = "品号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    /// <remarks>
    /// 列 OUTS005。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS005", ColumnDescription = "汇总序号区间", Length = 120, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    /// <remarks>
    /// 列 OUTS006。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS006", ColumnDescription = "数量", ColumnDataType = "int", IsNullable = true)]
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS007。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS007", ColumnDescription = "出库序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    /// <remarks>
    /// 列 OUTS008。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS008", ColumnDescription = "出库运输方式代码", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    /// <remarks>
    /// 列 OUTSYSUID。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTSYSUID", ColumnDescription = "出库系统标识", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    /// <remarks>
    /// 列 OUTHNAME。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHNAME", ColumnDescription = "出库主机名", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    /// <remarks>
    /// 列 OUTDTIME。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTDTIME", ColumnDescription = "出库时间", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutDateTime { get; set; }
}
