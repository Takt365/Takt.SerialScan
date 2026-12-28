// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetInvMbDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：物料数据 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 物料数据。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetInvMb，表 DTASSET_INVMB。
/// Mb001 为品号业务键。
/// </remarks>
public sealed class TaktDtassetInvMbDto
{
    /// <summary>
    /// 品号。
    /// </summary>
    public string Mb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    public string Mb002 { get; set; } = string.Empty;

    /// <summary>
    /// 属性。
    /// </summary>
    public string Mb004 { get; set; } = string.Empty;
}

/// <summary>
/// 物料查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// </remarks>
public sealed class TaktDtassetInvMbQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 品名。
    /// </summary>
    public string Mb002 { get; set; } = string.Empty;

    /// <summary>
    /// 属性。
    /// </summary>
    public string Mb004 { get; set; } = string.Empty;
}

/// <summary>
/// 物料新增。
/// </summary>
public class TaktDtassetInvMbCreateDto
{
    /// <summary>
    /// 品号。
    /// </summary>
    public string Mb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    public string Mb002 { get; set; } = string.Empty;

    /// <summary>
    /// 属性。
    /// </summary>
    public string Mb004 { get; set; } = string.Empty;
}

/// <summary>
/// 物料更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalMb001 为原品号；修改时品号不可更改。
/// </remarks>
public sealed class TaktDtassetInvMbUpdateDto : TaktDtassetInvMbCreateDto
{
    /// <summary>
    /// 原品号。
    /// </summary>
    public string OriginalMb001 { get; set; } = string.Empty;
}

/// <summary>
/// 物料导入。
/// </summary>
public sealed class TaktDtassetInvMbImportDto
{
    /// <summary>
    /// 品号。
    /// </summary>
    public string Mb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    public string Mb002 { get; set; } = string.Empty;

    /// <summary>
    /// 属性。
    /// </summary>
    public string Mb004 { get; set; } = string.Empty;
}

/// <summary>
/// 物料导出。
/// </summary>
public sealed class TaktDtassetInvMbExportDto
{
    /// <summary>
    /// 品号。
    /// </summary>
    public string Mb001 { get; set; } = string.Empty;

    /// <summary>
    /// 品名。
    /// </summary>
    public string Mb002 { get; set; } = string.Empty;

    /// <summary>
    /// 属性。
    /// </summary>
    public string Mb004 { get; set; } = string.Empty;
}
