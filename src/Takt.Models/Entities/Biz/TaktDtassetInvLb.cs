// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetInvLb.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：运输方式表实体，对应 DTASSET_INVLB（既有库表，非 CodeFirst）。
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
/// 运输方式表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_INVLB。既有库表，禁止 CodeFirst 建表。
/// 库表无主键约束；LB001 为业务键。
/// </remarks>
[SugarTable("DTASSET_INVLB", "运输方式表")]
public class TaktDtassetInvLb
{
    /// <summary>
    /// 运输方式代码。
    /// </summary>
    /// <remarks>
    /// 界面列名：英文代码。写入 SCANNER_ALL.OUTDESC。
    /// 库列 LB001 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "LB001", ColumnDescription = "运输方式代码", Length = 20, ColumnDataType = "nvarchar", IsPrimaryKey = true, IsNullable = false)]
    public string Lb001 { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    /// <remarks>
    /// 界面列名：中文名。
    /// 库列 LB002 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "LB002", ColumnDescription = "运输方式名称", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Lb002 { get; set; }
}
