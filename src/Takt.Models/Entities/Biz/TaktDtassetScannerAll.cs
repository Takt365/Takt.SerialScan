// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetScannerAll.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描出入库主表实体，对应 DTASSET_SCANNER_ALL（既有库表，非 CodeFirst）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// 扫描出入库主表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_SCANNER_ALL。既有库表，禁止 CodeFirst 建表。
/// 库主键：INSERIAL。ID 为 identity，当前实体未映射。
/// </remarks>
[SugarTable("DTASSET_SCANNER_ALL", "扫描出入库主表")]
public class TaktDtassetScannerAll
{
    /// <summary>
    /// 入库序号（业务主键）。
    /// </summary>
    /// <remarks>
    /// 库列 INSERIAL nvarchar(50) NOT NULL，主键。
    /// </remarks>
    [SugarColumn(ColumnName = "INSERIAL", ColumnDescription = "入库序号", Length = 50, ColumnDataType = "nvarchar", IsPrimaryKey = true, IsNullable = false)]
    public string InSerial { get; set; } = string.Empty;

    /// <summary>
    /// 入库日期。
    /// </summary>
    /// <remarks>
    /// 格式 yyyyMMdd。
    /// 库列 INDATE nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INDATE", ColumnDescription = "入库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InDate { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    /// <remarks>
    /// 库列 INQTY int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INQTY", ColumnDescription = "入库数量", ColumnDataType = "int", IsNullable = true)]
    public int? InQty { get; set; } = null;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// 列名 OutInvoice，库列 OUTINVOICE。
    /// 库列 OUTINVOICE nvarchar(50) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTINVOICE", ColumnDescription = "出货单号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    /// <remarks>
    /// 对应 DTASSET_INVLB.LB001。
    /// 库列 OUTDESC nvarchar(50) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTDESC", ColumnDescription = "出库运输方式代码", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    /// <remarks>
    /// 库列 OUTSERIAL nvarchar(50) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTSERIAL", ColumnDescription = "出库序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// 格式 yyyyMMdd。
    /// 库列 OUTDATE nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTDATE", ColumnDescription = "出库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutDate { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    /// <remarks>
    /// 库列 OUTQTY int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTQTY", ColumnDescription = "出库数量", ColumnDataType = "int", IsNullable = true)]
    public int? OutQty { get; set; } = null;

    /// <summary>
    /// 仕向地。
    /// </summary>
    /// <remarks>
    /// 展示名截断后写入。
    /// 库列 OGION nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OGION", ColumnDescription = "仕向地", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    /// <remarks>
    /// 库列 INSYSUID nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INSYSUID", ColumnDescription = "入库系统标识", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    /// <remarks>
    /// 库列 INHNAME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INHNAME", ColumnDescription = "入库主机名", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    /// <remarks>
    /// 库列 INHIP nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INHIP", ColumnDescription = "入库主机 IP", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    /// <remarks>
    /// 库列 INHMAC nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INHMAC", ColumnDescription = "入库主机 MAC", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    /// <remarks>
    /// 库列 INUSER nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INUSER", ColumnDescription = "入库用户", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    /// <remarks>
    /// 格式 yyyyMMddHHmmss。
    /// 库列 INDTIME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "INDTIME", ColumnDescription = "入库时间", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? InDateTime { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    /// <remarks>
    /// 库列 OUTSYSUID nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTSYSUID", ColumnDescription = "出库系统标识", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHNAME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHNAME", ColumnDescription = "出库主机名", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHIP nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHIP", ColumnDescription = "出库主机 IP", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHMAC nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHMAC", ColumnDescription = "出库主机 MAC", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    /// <remarks>
    /// 库列 OUTUSER nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTUSER", ColumnDescription = "出库用户", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    /// <remarks>
    /// 格式 yyyyMMddHHmmss。
    /// 库列 OUTDTIME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTDTIME", ColumnDescription = "出库时间", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar1 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar1", ColumnDescription = "扩展字符1", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar2 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar2", ColumnDescription = "扩展字符2", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar3 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar3", ColumnDescription = "扩展字符3", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar4 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar4", ColumnDescription = "扩展字符4", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    /// <remarks>
    /// 库列 studfint1 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint1", ColumnDescription = "扩展整数1", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt1 { get; set; } = null;

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    /// <remarks>
    /// 库列 studfint2 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint2", ColumnDescription = "扩展整数2", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt2 { get; set; } = null;

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    /// <remarks>
    /// 库列 studfint3 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint3", ColumnDescription = "扩展整数3", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt3 { get; set; } = null;

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    /// <remarks>
    /// 库列 studfint4 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint4", ColumnDescription = "扩展整数4", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt4 { get; set; } = null;
}
