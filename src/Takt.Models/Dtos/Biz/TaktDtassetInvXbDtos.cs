// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetInvXbDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：仕向数据 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 仕向数据。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetInvXb，表 DTASSET_INVXB。
/// Xb001 为仕向业务键。
/// </remarks>
public sealed class TaktDtassetInvXbDto
{
    /// <summary>
    /// 仕向代码。
    /// </summary>
    public string Xb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品号最后两位。
    /// </summary>
    public string Xb002 { get; set; } = string.Empty;
}

/// <summary>
/// 仕向查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// </remarks>
public sealed class TaktDtassetInvXbQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 品号最后两位。
    /// </summary>
    public string Xb002 { get; set; } = string.Empty;
}

/// <summary>
/// 仕向新增。
/// </summary>
public class TaktDtassetInvXbCreateDto
{
    /// <summary>
    /// 仕向代码。
    /// </summary>
    public string Xb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品号最后两位。
    /// </summary>
    public string Xb002 { get; set; } = string.Empty;
}

/// <summary>
/// 仕向更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalXb001 为原仕向；修改时仕向不可更改。
/// </remarks>
public sealed class TaktDtassetInvXbUpdateDto : TaktDtassetInvXbCreateDto
{
    /// <summary>
    /// 原仕向。
    /// </summary>
    public string OriginalXb001 { get; set; } = string.Empty;
}

/// <summary>
/// 仕向导入。
/// </summary>
public sealed class TaktDtassetInvXbImportDto
{
    /// <summary>
    /// 仕向代码。
    /// </summary>
    public string Xb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品号最后两位。
    /// </summary>
    public string Xb002 { get; set; } = string.Empty;
}

/// <summary>
/// 仕向导出。
/// </summary>
public sealed class TaktDtassetInvXbExportDto
{
    /// <summary>
    /// 仕向代码。
    /// </summary>
    public string Xb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品号最后两位。
    /// </summary>
    public string Xb002 { get; set; } = string.Empty;
}
