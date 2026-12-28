// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Options
// 文件名称：TaktMailOptions.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialScanMail.xml 解锁邮件 SMTP 端点模型。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Options;

/// <summary>
/// 一个 SMTP 发信端点（解锁密码邮件）。
/// </summary>
public sealed class TaktSmtpEndpoint
{
    /// <summary>
    /// SMTP 主机。
    /// </summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 端口。
    /// </summary>
    /// <remarks>
    /// 默认 587。
    /// </remarks>
    public int Port { get; set; } = 587;

    /// <summary>
    /// SMTP 加密方式。
    /// </summary>
    /// <remarks>
    /// None / Auto / StartTls / SslOnConnect。
    /// </remarks>
    public string Security { get; set; } = "StartTls";

    /// <summary>
    /// 连接超时秒数。
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// 发件人地址。
    /// </summary>
    public string FromAddress { get; set; } = string.Empty;

    /// <summary>
    /// 发件人显示名。
    /// </summary>
    public string FromName { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 认证用户。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 认证密码（解密后明文）。
    /// </summary>
    /// <remarks>
    /// 来自 Sender/@PasswordEncrypted 的 Windows DPAPI（CurrentUser）解密结果。
    /// </remarks>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 密码加载结论。
    /// </summary>
    /// <remarks>
    /// Ok / MissingCipher / InvalidCipher / DecryptFailed / EmptyPlain。
    /// </remarks>
    public string PasswordLoadStatus { get; set; } = string.Empty;

    /// <summary>
    /// PasswordEncrypted 密文长度。
    /// </summary>
    public int PasswordCipherLength { get; set; } = 0;

    /// <summary>
    /// 收件人。
    /// </summary>
    public List<TaktMailAddress> ToRecipients { get; set; } = [];

    /// <summary>
    /// 日志用 To 拼接。
    /// </summary>
    public string ToAddress
        => string.Join(",", ToRecipients.Select(x => x.Address).Where(x => !string.IsNullOrWhiteSpace(x)));

    /// <summary>
    /// 正文称呼：To 的 Name（空则用 Address），多个用顿号连接。
    /// </summary>
    /// <returns>
    /// 称呼文本。
    /// </returns>
    public string FormatToGreeting()
    {
        var greeting = string.Join(
            "、",
            ToRecipients
                .Where(x => !string.IsNullOrWhiteSpace(x.Address))
                .Select(x => string.IsNullOrWhiteSpace(x.Name) ? x.Address.Trim() : x.Name.Trim()));
        return TaktStringHelper.IsNullOrWhiteSpace(greeting) ? "收件人" : greeting;
    }

    /// <summary>
    /// 是否具备发信最小配置。
    /// </summary>
    public bool IsConfigured
        => !TaktStringHelper.IsNullOrWhiteSpace(Host)
           && !TaktStringHelper.IsNullOrWhiteSpace(FromAddress)
           && ToRecipients.Any(x => !string.IsNullOrWhiteSpace(x.Address));
}

/// <summary>
/// 邮件地址项。
/// </summary>
public sealed class TaktMailAddress
{
    /// <summary>
    /// 邮件地址。
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// 显示名。
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
