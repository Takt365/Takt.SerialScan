// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetScannerOutSubDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：出库汇总 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 出库汇总。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public sealed class TaktDtassetScannerOutSubDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }
}

/// <summary>
/// 出库汇总查询。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public sealed class TaktDtassetScannerOutSubQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 出库日期期间开始。
    /// </summary>
    public string? Outs001Start { get; set; }

    /// <summary>
    /// 出库日期期间结束。
    /// </summary>
    public string? Outs001End { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间期间开始。
    /// </summary>
    public string? OutDateTimeStart { get; set; }

    /// <summary>
    /// 出库时间期间结束。
    /// </summary>
    public string? OutDateTimeEnd { get; set; }
}

/// <summary>
/// 出库汇总新增。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public class TaktDtassetScannerOutSubCreateDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }
}

/// <summary>
/// 出库汇总更新。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public sealed class TaktDtassetScannerOutSubUpdateDto : TaktDtassetScannerOutSubCreateDto
{
    /// <summary>
    /// 原日期。
    /// </summary>
    public string? OriginalOuts001 { get; set; }
}

/// <summary>
/// 出库汇总导入。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public sealed class TaktDtassetScannerOutSubImportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }
}

/// <summary>
/// 出库汇总导出。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerOutSub，表 DTASSET_SCANNER_OUT_SUB。
/// </remarks>
public sealed class TaktDtassetScannerOutSubExportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 汇总序号区间。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    public int? Outs006 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }
}
