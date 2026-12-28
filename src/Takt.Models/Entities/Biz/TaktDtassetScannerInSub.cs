// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetScannerInSub.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：入库汇总表实体，对应 DTASSET_SCANNER_IN_SUB（既有库表，非 CodeFirst）。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// 入库汇总表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_SCANNER_IN_SUB。既有库表，禁止 CodeFirst 建表。
/// </remarks>
[SugarTable("DTASSET_SCANNER_IN_SUB", "入库汇总表")]
public class TaktDtassetScannerInSub
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    /// <remarks>
    /// 列 INS001。
    /// </remarks>
    [SugarColumn(ColumnName = "INS001", ColumnDescription = "入库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Ins001 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    /// <remarks>
    /// 列 INS002。
    /// </remarks>
    [SugarColumn(ColumnName = "INS002", ColumnDescription = "仕向地", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    /// <remarks>
    /// 列 INS003。
    /// </remarks>
    [SugarColumn(ColumnName = "INS003", ColumnDescription = "汇总序号区间", Length = 120, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    /// <remarks>
    /// 列 INS004。
    /// </remarks>
    [SugarColumn(ColumnName = "INS004", ColumnDescription = "数量", ColumnDataType = "int", IsNullable = true)]
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 列 INS005。
    /// </remarks>
    [SugarColumn(ColumnName = "INS005", ColumnDescription = "品号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    /// <remarks>
    /// 列 INSYSUID。
    /// </remarks>
    [SugarColumn(ColumnName = "INSYSUID", ColumnDescription = "入库系统标识", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    /// <remarks>
    /// 列 INHNAME。
    /// </remarks>
    [SugarColumn(ColumnName = "INHNAME", ColumnDescription = "入库主机名", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    /// <remarks>
    /// 列 INDTIME。
    /// </remarks>
    [SugarColumn(ColumnName = "INDTIME", ColumnDescription = "入库时间", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InDateTime { get; set; }
}
