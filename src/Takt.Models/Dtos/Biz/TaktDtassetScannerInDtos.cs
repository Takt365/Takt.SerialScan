// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetScannerInDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：入库展开明细 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 入库展开明细。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerIn，表 DTASSET_SCANNER_IN。
/// In002 为入库序号。
/// </remarks>
public sealed class TaktDtassetScannerInDto
{
    /// <summary>
    /// 主键。
    /// </summary>
    /// <remarks>
    /// 外部表自增主键。
    /// </remarks>
    public int Id { get; set; }


    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? In001 { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段。
    /// </summary>
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? In006 { get; set; }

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
/// 入库展开明细查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktDtassetScannerInQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 入库日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? In001Start { get; set; }

    /// <summary>
    /// 入库日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? In001End { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段。
    /// </summary>
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? In006 { get; set; }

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
/// 入库展开明细新增。
/// </summary>
public class TaktDtassetScannerInCreateDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? In001 { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段。
    /// </summary>
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? In006 { get; set; }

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
/// 入库展开明细更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalIn002 为原入库序号，OriginalIn004 为原中间序号。
/// </remarks>
public sealed class TaktDtassetScannerInUpdateDto : TaktDtassetScannerInCreateDto
{
    /// <summary>
    /// 原入库序号。
    /// </summary>
    public string OriginalIn002 { get; set; } = string.Empty;

    /// <summary>
    /// 原中间序号。
    /// </summary>
    public string OriginalIn004 { get; set; } = string.Empty;
}

/// <summary>
/// 入库展开明细导入。
/// </summary>
public sealed class TaktDtassetScannerInImportDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? In001 { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段。
    /// </summary>
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? In006 { get; set; }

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
/// 入库展开明细导出。
/// </summary>
public sealed class TaktDtassetScannerInExportDto
{
    /// <summary>
    /// 入库日期。
    /// </summary>
    public string? In001 { get; set; }

    /// <summary>
    /// 入库序号。
    /// </summary>
    public string? In002 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? In003 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? In004 { get; set; }

    /// <summary>
    /// 入库展开字段。
    /// </summary>
    public string? In005 { get; set; }

    /// <summary>
    /// 入库数量。
    /// </summary>
    public int? In006 { get; set; }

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
