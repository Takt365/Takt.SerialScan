// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetInvXb.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：仕向表实体，对应 DTASSET_INVXB（既有库表，非 CodeFirst）。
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
/// 仕向表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_INVXB。既有库表，禁止 CodeFirst 建表。
/// 库表无主键约束；XB001 为业务键。
/// </remarks>
[SugarTable("DTASSET_INVXB", "仕向表")]
public class TaktDtassetInvXb
{
    /// <summary>
    /// 仕向代码。
    /// </summary>
    /// <remarks>
    /// 库列 XB001 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "XB001", ColumnDescription = "仕向代码", Length = 20, ColumnDataType = "nvarchar", IsPrimaryKey = true, IsNullable = false)]
    public string Xb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品号最后两位。
    /// </summary>
    /// <remarks>
    /// 与条码第 9–10 位比对。
    /// 库列 XB002 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "XB002", ColumnDescription = "品号最后两位", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Xb002 { get; set; }
}
