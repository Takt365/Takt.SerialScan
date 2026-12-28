// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktScanProcessLog.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：处理日志表 Takt_Wpf_SerialScan_ProcessLog（CodeFirst；替代 LeanSerial.DTASSET_ERROR）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 处理日志表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialScan_ProcessLog。与 <see cref="TaktScanOperLog"/> 同库（LeanSerial），仅本应用读写。
/// 本机上下文字段与 ScanOperLog 一致：MachineName / SystemInfo / OsUiLanguage / CpuId / MacAddr。
/// CreatedIpAddr 写当前激活网卡 IPv4。
/// DTASSET_* 业务表不参与 CodeFirst。
/// </remarks>
[SugarTable("Takt_Wpf_SerialScan_ProcessLog", "处理日志表")]
public class TaktScanProcessLog : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 扫描方向。
    /// </summary>
    /// <remarks>
    /// In=入库，Out=出库。
    /// </remarks>
    [SugarColumn(ColumnName = "ScanDirection", ColumnDescription = "扫描方向", Length = 10, ColumnDataType = "varchar", IsNullable = false)]
    public string ScanDirection { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码。
    /// </summary>
    /// <remarks>
    /// 如 BarcodeInvalid、DuplicateIn、OriginMismatch。
    /// </remarks>
    [SugarColumn(ColumnName = "ErrorCode", ColumnDescription = "错误代码", Length = 40, ColumnDataType = "varchar", IsNullable = false)]
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 扫描条码/序号。
    /// </summary>
    [SugarColumn(ColumnName = "SerialNo", ColumnDescription = "条码序号", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    [SugarColumn(ColumnName = "ErrorMsg", ColumnDescription = "错误消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 邮件下发的解锁密码（明文，供校验；有效期内一次性）。
    /// </summary>
    [SugarColumn(ColumnName = "UnlockPassword", ColumnDescription = "解锁密码", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UnlockPassword { get; set; } = string.Empty;

    /// <summary>
    /// 解锁密码过期时间。
    /// </summary>
    [SugarColumn(ColumnName = "UnlockExpireAt", ColumnDescription = "解锁过期时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UnlockExpireAt { get; set; }

    /// <summary>
    /// 解锁密码收件人。
    /// </summary>
    [SugarColumn(ColumnName = "UnlockMailTo", ColumnDescription = "解锁邮件收件人", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UnlockMailTo { get; set; } = string.Empty;

    /// <summary>
    /// 解锁邮件发送结果。
    /// </summary>
    /// <remarks>
    /// 如 Ok、Skipped、Fail:…。
    /// </remarks>
    [SugarColumn(ColumnName = "UnlockMailStatus", ColumnDescription = "解锁邮件状态", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UnlockMailStatus { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 密码 DPAPI 解密状态（不落库 SMTP 明文）。
    /// </summary>
    /// <remarks>
    /// 如 Ok、MissingCipher、DecryptFailed。
    /// </remarks>
    [SugarColumn(ColumnName = "SmtpPasswordLoadStatus", ColumnDescription = "SMTP密码解密状态", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SmtpPasswordLoadStatus { get; set; } = string.Empty;

    /// <summary>
    /// 解锁密码使用时间；空表示未使用。
    /// </summary>
    [SugarColumn(ColumnName = "UnlockUsedAt", ColumnDescription = "解锁使用时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UnlockUsedAt { get; set; }

    /// <summary>
    /// 机器名。
    /// </summary>
    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息（产品名 + 显示版本）。
    /// </summary>
    [SugarColumn(ColumnName = "SystemInfo", ColumnDescription = "系统", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统 UI 语言（如 zh-CN）。
    /// </summary>
    [SugarColumn(ColumnName = "OsUiLanguage", ColumnDescription = "语言", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OsUiLanguage { get; set; } = string.Empty;

    /// <summary>
    /// CPU ID（WMI ProcessorId）。
    /// </summary>
    [SugarColumn(ColumnName = "CpuId", ColumnDescription = "CPUID", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    [SugarColumn(ColumnName = "MacAddr", ColumnDescription = "MAC地址", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址（当前激活网卡 IPv4）。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

}
