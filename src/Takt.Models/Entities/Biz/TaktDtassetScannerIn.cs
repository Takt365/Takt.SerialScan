// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetScannerIn.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：入库展开明细表实体，对应 DTASSET_SCANNER_IN（既有库表，非 CodeFirst）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Common;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// 入库展开明细表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_SCANNER_IN。既有库表，禁止 CodeFirst 建表。
/// 按日处理时由 DTASSET_SCANNER_ALL 入库行展开写入。
/// 库主键：ID identity。
/// </remarks>
[SugarTable("DTASSET_SCANNER_IN", "入库展开明细表")]
public class TaktDtassetScannerIn
{
    /// <summary>
    /// 主键。
    /// </summary>
    /// <remarks>
    /// 列 ID。外部表自增主键。
    /// </remarks>
    [SugarColumn(ColumnName = "ID", ColumnDescription = "主键", IsPrimaryKey = true, IsIdentity = true)]
    public int Id { get; set; }

    /// <summary>
    /// 入库日期。
    /// </summary>
    /// <remarks>
    /// 列 IN001。按日处理写入 SCANNER_ALL.INDATE，格式 yyyyMMdd。
    /// 库列 IN001 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "IN001", ColumnDescription = "入库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? In001 { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    /// <remarks>
    /// 列 IN002。按日处理写入 SCANNER_ALL.INSERIAL。
    /// 库列 IN002 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "IN002", ColumnDescription = "入库序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 列 IN003。按日处理取入库序号前 10 位；不足 10 位则取整段序号。
    /// 库列 IN003 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "IN003", ColumnDescription = "品号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    /// <remarks>
    /// 列 IN004。按日处理由 TaktSerialExpandHelper.ExpandMiddleParts 展开。
    /// 库列 IN004 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "IN004", ColumnDescription = "展开后的中间序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段 IN005。
    /// </summary>
    /// <remarks>
    /// 按日处理写入空字符串。
    /// 库列 IN005 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "IN005", ColumnDescription = "入库展开字段", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    /// <remarks>
    /// 列 IN006。按日处理写入 1。
    /// 库列 IN006 int NULL，默认 0。
    /// </remarks>
    [SugarColumn(ColumnName = "IN006", ColumnDescription = "入库数量", ColumnDataType = "int", IsNullable = true, DefaultValue = "0")]
    public int? In006 { get; set; } = null;

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    /// <remarks>
    /// 按日处理写入 InStock。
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
