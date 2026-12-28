// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Infrastructure.Mail
// 文件名称：TaktMailClient.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：MailKit 发送扫描解锁临时密码邮件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Serilog;
using Takt.Infrastructure.Config;
using Takt.Models.Options;
using Takt.Models.Ports;
using Takt.Models.Security;
using Takt.Models.Helpers;

namespace Takt.Infrastructure.Mail;

/// <summary>
/// 解锁密码邮件客户端。SMTP 每次从 SerialScanMail.xml 重读。
/// </summary>
public sealed class TaktMailClient : ITaktMailClient
{
    private const string MailBrand = "DTA IT部 - 序号扫描";

    /// <summary>
    /// 发送解锁临时密码。返回空串表示成功；非空为失败原因。
    /// </summary>
    public string SendUnlockPassword(
        string direction,
        string serialNo,
        string unlockPassword,
        DateTime expireAt,
        out string mailTo,
        out string passwordLoadStatus)
    {
        mailTo = string.Empty;
        var endpoint = TaktXmlConfig.LoadUnlockMail();
        passwordLoadStatus = endpoint.PasswordLoadStatus;
        mailTo = endpoint.ToAddress;

        if (!endpoint.IsConfigured)
        {
            Log.Information("解锁密码邮件跳过：SerialScanMail.xml 的 /Root/Unlock 未配置完整");
            return "Skipped:Unlock 未配置完整";
        }

        var sentAt = DateTime.Now;
        var dirText = string.Equals(direction, "Out", StringComparison.OrdinalIgnoreCase) ? "出库" : "入库";
        var body = endpoint.FormatToGreeting() + "\r\n"
            + "您好\r\n"
            + "\r\n"
            + "序号扫描发生" + dirText + "错误，需要临时密码解锁。\r\n"
            + "条码：" + (serialNo ?? string.Empty) + "\r\n"
            + "解锁密码：" + unlockPassword + "\r\n"
            + "有效期至：" + TaktDateHelper.FormatDateTime(expireAt, CultureInfo.InvariantCulture) + "（5 分钟）\r\n"
            + "机器：" + Environment.MachineName + "\r\n"
            + "\r\n"
            + "请将密码告知现场操作员，在扫描界面解锁框输入后回车。\r\n"
            + "\r\n"
            + "如有疑问，请联系。\r\n"
            + "邮件地址：DTA IT部 - 数据库管理员 [ itsup@teac.com.cn ]\r\n"
            + "内线：696\r\n"
            + "\r\n"
            + "此邮件由系统自动发送，请勿直接回复。\r\n"
            + "Copyright (c) " + sentAt.Year.ToString(CultureInfo.InvariantCulture) + " Takt\r\n"
            + TaktDateHelper.FormatDateTime(sentAt, CultureInfo.InvariantCulture) + "\r\n";

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + MailBrand + "] "
            + TaktDateHelper.FormatDateMinute(sentAt, CultureInfo.InvariantCulture)
            + " "
            + dirText
            + "解锁密码";
        message.Body = new TextPart("plain")
        {
            Text = body,
            ContentTransferEncoding = ContentEncoding.Base64
        };
        message.Body.ContentType.Charset = Encoding.UTF8.WebName;

        return Send(endpoint, message, "解锁密码通知");
    }

    private static string Send(TaktSmtpEndpoint endpoint, MimeMessage message, string kind)
    {
        var host = (endpoint.Host ?? string.Empty).Trim();
        var user = TaktStringHelper.IsNullOrWhiteSpace(endpoint.UserName)
            ? (endpoint.FromAddress ?? string.Empty).Trim()
            : endpoint.UserName.Trim();
        var password = endpoint.Password ?? string.Empty;
        var security = ParseSecurity(endpoint.Security, endpoint.Port);
        var pwdStatus = TaktStringHelper.IsNullOrWhiteSpace(endpoint.PasswordLoadStatus)
            ? (password.Length > 0 ? "Ok" : "Unknown")
            : endpoint.PasswordLoadStatus;

        Log.Information(
            "邮件发送诊断: 类型={Kind} SMTP={Smtp}:{Port} Security={Security} From={From} 用户{User} PasswordLoad={PwdStatus} 密文长度={CipherLen} 明文长度={PwdLen} 收件人={To}",
            kind,
            host,
            endpoint.Port,
            security,
            endpoint.FromAddress,
            user,
            pwdStatus,
            endpoint.PasswordCipherLength,
            password.Length,
            endpoint.ToAddress);

        if (TaktStringHelper.IsNullOrWhiteSpace(host))
            return Fail(kind, "配置错误：SMTP Server 未配置。");
        if (TaktStringHelper.IsNullOrWhiteSpace(user))
            return Fail(kind, "配置错误：SMTP 用户未配置。");

        if (pwdStatus is "MissingCipher" or "InvalidCipher" or "DecryptFailed" or "EmptyPlain"
            || password.Length == 0)
        {
            var reason = pwdStatus switch
            {
                "MissingCipher" => "本地密码错误：SerialScanMail.xml 未配置 PasswordEncrypted。",
                "InvalidCipher" => "本地密码错误：PasswordEncrypted 不是合法 DPAPI Base64。",
                "DecryptFailed" => "本地密码错误：DPAPI 解密失败。请用运行本程序的同一 Windows 用户重写密文。",
                "EmptyPlain" => "本地密码错误：DPAPI 解密成功但明文为空。",
                _ => "本地密码错误：解密后密码为空。"
            };
            Log.Error("邮件发送诊断: 结论={Reason} PasswordLoad={PwdStatus}", reason, pwdStatus);
            return Fail(kind, reason);
        }

        using var client = new SmtpClient();
        try
        {
            client.Timeout = Math.Max(1, endpoint.TimeoutSeconds) * 1000;
            client.CheckCertificateRevocation = false;
            client.Connect(host, endpoint.Port, security);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            client.AuthenticationMechanisms.Remove("NTLM");
            client.AuthenticationMechanisms.Remove("GSSAPI");
            if (!client.IsAuthenticated)
                client.Authenticate(user, password);
            client.Send(message);
            Log.Information("邮件发送: 类型={Kind} 结果=成功 收件人={To}", kind, endpoint.ToAddress);
            return string.Empty;
        }
        catch (Exception ex)
        {
            var reason = TaktSecretSanitizer.Mask(ex.Message);
            Log.Error(ex, "邮件发送: 类型={Kind} 结果=失败", kind);
            return Fail(kind, reason);
        }
        finally
        {
            if (client.IsConnected)
                client.Disconnect(true);
        }
    }

    private static string Fail(string kind, string reason)
    {
        Log.Error("邮件发送: 类型={Kind} 结果=失败 {Reason}", kind, reason);
        return kind + "邮件发送失败：" + reason;
    }

    private static SecureSocketOptions ParseSecurity(string? raw, int port)
    {
        var value = (raw ?? string.Empty).Trim();
        if (value.Equals("None", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.None;
        if (value.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.Auto;
        if (value.Equals("SslOnConnect", StringComparison.OrdinalIgnoreCase)
            || value.Equals("SSL", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.SslOnConnect;
        if (value.Equals("StartTls", StringComparison.OrdinalIgnoreCase)
            || value.Equals("TLS", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.StartTls;
        return port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
    }

    private static MailboxAddress CreateMailbox(string address, string? name)
    {
        var addr = (address ?? string.Empty).Trim();
        var display = (name ?? string.Empty).Trim();
        return TaktStringHelper.IsNullOrWhiteSpace(display)
            ? MailboxAddress.Parse(addr)
            : new MailboxAddress(display, addr);
    }
}
