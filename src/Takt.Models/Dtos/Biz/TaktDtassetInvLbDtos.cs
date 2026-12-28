// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetInvLbDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：运输方式数据 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 运输方式数据。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetInvLb，表 DTASSET_INVLB。
/// Lb001 为运输方式业务键。
/// </remarks>
public sealed class TaktDtassetInvLbDto
{
    /// <summary>
    /// 运输方式代码。
    /// </summary>
    public string Lb001 { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    public string Lb002 { get; set; } = string.Empty;
}

/// <summary>
/// 运输方式查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// </remarks>
public sealed class TaktDtassetInvLbQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 运输方式名称。
    /// </summary>
    public string Lb002 { get; set; } = string.Empty;
}

/// <summary>
/// 运输方式新增。
/// </summary>
public class TaktDtassetInvLbCreateDto
{
    /// <summary>
    /// 运输方式代码。
    /// </summary>
    public string Lb001 { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    public string Lb002 { get; set; } = string.Empty;
}

/// <summary>
/// 运输方式更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalLb001 为原编码；修改时运输方式代码不可更改。
/// </remarks>
public sealed class TaktDtassetInvLbUpdateDto : TaktDtassetInvLbCreateDto
{
    /// <summary>
    /// 原编码。
    /// </summary>
    public string OriginalLb001 { get; set; } = string.Empty;
}

/// <summary>
/// 运输方式导入。
/// </summary>
public sealed class TaktDtassetInvLbImportDto
{
    /// <summary>
    /// 运输方式代码。
    /// </summary>
    public string Lb001 { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    public string Lb002 { get; set; } = string.Empty;
}

/// <summary>
/// 运输方式导出。
/// </summary>
public sealed class TaktDtassetInvLbExportDto
{
    /// <summary>
    /// 运输方式代码。
    /// </summary>
    public string Lb001 { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    public string Lb002 { get; set; } = string.Empty;
}
