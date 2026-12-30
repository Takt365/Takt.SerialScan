// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktScanProcessLogDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：处理日志 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 处理日志。
/// </summary>
/// <remarks>
/// 对应实体 TaktScanProcessLog，表 Takt_Wpf_SerialScan_ProcessLog。
/// 解锁密码不进入列表、查询、导出传输对象。
/// </remarks>
public sealed class TaktScanProcessLogDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 扫描方向。
    /// </summary>
    /// <remarks>
    /// In=入库，Out=出库。
    /// </remarks>
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 条码序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 解锁邮件状态。
    /// </summary>
    public string UnlockMailStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 CreatedBy。nvarchar(200)，不可空。
    /// </remarks>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新人。
    /// </summary>
    /// <remarks>
    /// 更新时写入操作用户。nvarchar(200)，可空。
    /// </remarks>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 UpdatedBy。nvarchar(200)，可空。
    /// </remarks>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    /// <remarks>
    /// datetime，可空。
    /// </remarks>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 DeletedBy。软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

}

/// <summary>
/// 处理日志查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段，不含解锁密码。空值表示该字段不过滤。
/// ScanDirection：空=全部，In=入库，Out=出库。
/// IsDeleted：空=全部，0=未删除，1=已删除。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktScanProcessLogQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 扫描方向。
    /// </summary>
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 条码序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 解锁过期时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? UnlockExpireAtStart { get; set; }

    /// <summary>
    /// 解锁过期时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? UnlockExpireAtEnd { get; set; }

    /// <summary>
    /// 解锁邮件收件人。
    /// </summary>
    public string UnlockMailTo { get; set; } = string.Empty;

    /// <summary>
    /// 解锁邮件状态。
    /// </summary>
    public string UnlockMailStatus { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 密码解密状态。
    /// </summary>
    public string SmtpPasswordLoadStatus { get; set; } = string.Empty;

    /// <summary>
    /// 解锁使用时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? UnlockUsedAtStart { get; set; }

    /// <summary>
    /// 解锁使用时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? UnlockUsedAtEnd { get; set; }

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统 UI 语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// CPU ID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? UpdatedAtStart { get; set; }

    /// <summary>
    /// 更新时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? UpdatedAtEnd { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    public int? IsDeleted { get; set; }

    /// <summary>
    /// 删除人。
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP。
    /// </summary>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? DeletedAtStart { get; set; }

    /// <summary>
    /// 删除时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? DeletedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 处理日志新增。
/// </summary>
/// <remarks>
/// 解锁密码只用于写入，不进入列表与导出。
/// </remarks>
public class TaktScanProcessLogCreateDto
{
    /// <summary>
    /// 扫描方向。
    /// </summary>
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 条码序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 解锁密码。
    /// </summary>
    public string UnlockPassword { get; set; } = string.Empty;

    /// <summary>
    /// 解锁过期时间。
    /// </summary>
    public DateTime? UnlockExpireAt { get; set; }

    /// <summary>
    /// 解锁邮件收件人。
    /// </summary>
    public string UnlockMailTo { get; set; } = string.Empty;

    /// <summary>
    /// 解锁邮件状态。
    /// </summary>
    public string UnlockMailStatus { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 密码解密状态。
    /// </summary>
    public string SmtpPasswordLoadStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统 UI 语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// CPU ID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 处理日志更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。解锁密码只用于写入，不进入列表与导出。
/// </remarks>
public sealed class TaktScanProcessLogUpdateDto : TaktScanProcessLogCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 解锁使用时间。
    /// </summary>
    public DateTime? UnlockUsedAt { get; set; }
}

/// <summary>
/// 处理日志导入。
/// </summary>
/// <remarks>
/// 导入不含解锁密码。
/// </remarks>
public sealed class TaktScanProcessLogImportDto
{
    /// <summary>
    /// 扫描方向。
    /// </summary>
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 条码序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 处理日志导出。
/// </summary>
/// <remarks>
/// 导出不含解锁密码。
/// </remarks>
public sealed class TaktScanProcessLogExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 扫描方向。
    /// </summary>
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 条码序号。
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 解锁邮件状态。
    /// </summary>
    public string UnlockMailStatus { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}
