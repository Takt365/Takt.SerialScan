// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetScannerAllDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描出入库主表 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 扫描出入库主表。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerAll，表 DTASSET_SCANNER_ALL。
/// InSerial 为入库序号业务键。
/// </remarks>
public sealed class TaktDtassetScannerAllDto
{
    /// <summary>
    /// 入库序号。
    /// </summary>
    public string InSerial { get; set; } = string.Empty;

    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? InDate { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? InQty { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? OutDate { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? OutQty { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 扫描出入库主表查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktDtassetScannerAllQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 入库日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? InDateStart { get; set; }

    /// <summary>
    /// 入库日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? InDateEnd { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? InQty { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? OutDateStart { get; set; }

    /// <summary>
    /// 出库日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? OutDateEnd { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? OutQty { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? InDateTimeStart { get; set; }

    /// <summary>
    /// 入库时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? InDateTimeEnd { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? OutDateTimeStart { get; set; }

    /// <summary>
    /// 出库时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? OutDateTimeEnd { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 扫描出入库主表新增。
/// </summary>
public class TaktDtassetScannerAllCreateDto
{
    /// <summary>
    /// 入库序号。
    /// </summary>
    public string InSerial { get; set; } = string.Empty;

    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? InDate { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? InQty { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? OutDate { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? OutQty { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 扫描出入库主表更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalInSerial 为原入库序号。
/// </remarks>
public sealed class TaktDtassetScannerAllUpdateDto : TaktDtassetScannerAllCreateDto
{
    /// <summary>
    /// 原入库序号。
    /// </summary>
    public string OriginalInSerial { get; set; } = string.Empty;
}

/// <summary>
/// 扫描出入库主表导入。
/// </summary>
public sealed class TaktDtassetScannerAllImportDto
{
    /// <summary>
    /// 入库序号。
    /// </summary>
    public string InSerial { get; set; } = string.Empty;

    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? InDate { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? InQty { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? OutDate { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? OutQty { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 扫描出入库主表导出。
/// </summary>
public sealed class TaktDtassetScannerAllExportDto
{
    /// <summary>
    /// 入库序号。
    /// </summary>
    public string InSerial { get; set; } = string.Empty;

    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? InDate { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? InQty { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? OutInvoice { get; set; }

    /// <summary>
    /// 出库运输方式代码。
    /// </summary>
    public string? OutDesc { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? OutSerial { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? OutDate { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? OutQty { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Ogion { get; set; }

    /// <summary>
    /// 入库系统标识。
    /// </summary>
    public string? InSysUid { get; set; }

    /// <summary>
    /// 入库主机名。
    /// </summary>
    public string? InHostName { get; set; }

    /// <summary>
    /// 入库主机 IP。
    /// </summary>
    public string? InHostIp { get; set; }

    /// <summary>
    /// 入库主机 MAC。
    /// </summary>
    public string? InHostMac { get; set; }

    /// <summary>
    /// 入库用户。
    /// </summary>
    public string? InUser { get; set; }

    /// <summary>
    /// 入库时间。
    /// </summary>
    public string? InDateTime { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}
