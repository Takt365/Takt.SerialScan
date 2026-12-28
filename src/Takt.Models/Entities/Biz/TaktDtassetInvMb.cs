// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetInvMb.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：物料表实体，对应 DTASSET_INVMB（既有库表，非 CodeFirst）。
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
/// 物料表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_INVMB。既有库表，禁止 CodeFirst 建表。
/// 库表无主键约束；MB001 为业务键。
/// </remarks>
[SugarTable("DTASSET_INVMB", "物料表")]
public class TaktDtassetInvMb
{
    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 库列 MB001 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "MB001", ColumnDescription = "品号", Length = 20, ColumnDataType = "nvarchar", IsPrimaryKey = true, IsNullable = false)]
    public string Mb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    /// <remarks>
    /// 库列 MB002 nvarchar(40) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "MB002", ColumnDescription = "品名", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Mb002 { get; set; }

    /// <summary>
    /// 属性。
    /// </summary>
    /// <remarks>
    /// 库列 MB004 nvarchar(4) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "MB004", ColumnDescription = "属性", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Mb004 { get; set; }
}
