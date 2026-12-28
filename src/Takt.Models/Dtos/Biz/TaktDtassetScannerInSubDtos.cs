// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetScannerInSubDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：入库汇总 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 入库汇总。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public sealed class TaktDtassetScannerInSubDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? Ins001 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }
}

/// <summary>
/// 入库汇总查询。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public sealed class TaktDtassetScannerInSubQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 入库日期期间开始。
    /// </summary>
    public string? Ins001Start { get; set; }

    /// <summary>
    /// 入库日期期间结束。
    /// </summary>
    public string? Ins001End { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间期间开始。
    /// </summary>
    public string? InDateTimeStart { get; set; }

    /// <summary>
    /// 入库时间期间结束。
    /// </summary>
    public string? InDateTimeEnd { get; set; }
}

/// <summary>
/// 入库汇总新增。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public class TaktDtassetScannerInSubCreateDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? Ins001 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }
}

/// <summary>
/// 入库汇总更新。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public sealed class TaktDtassetScannerInSubUpdateDto : TaktDtassetScannerInSubCreateDto
{
    /// <summary>
    /// 原日期。
    /// </summary>
    public string? OriginalIns001 { get; set; }
}

/// <summary>
/// 入库汇总导入。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public sealed class TaktDtassetScannerInSubImportDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? Ins001 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }
}

/// <summary>
/// 入库汇总导出。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerInSub，表 DTASSET_SCANNER_IN_SUB。
/// </remarks>
public sealed class TaktDtassetScannerInSubExportDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? Ins001 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ins002 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Ins003 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Ins004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Ins005 { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }
}
