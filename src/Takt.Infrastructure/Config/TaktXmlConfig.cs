// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktXmlConfig.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：读取 SerialScanMail.xml（解锁密码邮件）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Xml;
using Serilog;
using Takt.Infrastructure.Security;
using Takt.Models.Options;
using Takt.Models.Security;

namespace Takt.Infrastructure.Config;

/// <summary>
/// 从程序目录读取 SerialScanMail.xml。每次调用重新加载。
/// </summary>
public static class TaktXmlConfig
{
    /// <summary>
    /// 邮件配置文件名。
    /// </summary>
    /// <remarks>
    /// 取值：SerialScanMail.xml。
    /// </remarks>
    public const string MailFileName = "SerialScanMail.xml";

    /// <summary>
    /// SerialScanMail.xml 绝对路径。
    /// </summary>
    public static string MailPath
        => Path.Combine(AppContext.BaseDirectory, MailFileName);

    /// <summary>
    /// 读取解锁邮件端点（/Root/Unlock）。
    /// </summary>
    /// <returns>
    /// 解锁邮件 SMTP 端点。
    /// </returns>
    public static TaktSmtpEndpoint LoadUnlockMail()
        => LoadMailEndpoint("/Root/Unlock", "解锁密码邮件");

    /// <summary>
    /// 读取指定邮件节点并解密 PasswordEncrypted。
    /// </summary>
    /// <param name="rootNode">
    /// 邮件根节点路径。
    /// </param>
    /// <param name="logLabel">
    /// 日志标签。
    /// </param>
    /// <returns>
    /// SMTP 端点。
    /// </returns>
    private static TaktSmtpEndpoint LoadMailEndpoint(string rootNode, string logLabel)
    {
        var path = MailPath;
        if (!File.Exists(path))
        {
            Log.Information("{Label}跳过：未找到 {File}", logLabel, path);
            return new TaktSmtpEndpoint();
        }

        const string smtpNode = "/Root/Smtp";
        var senderNode = rootNode + "/Sender";
        var portText = Read(path, smtpNode, "Port");
        var port = 587;
        if (!TaktStringHelper.IsNullOrWhiteSpace(portText) && int.TryParse(portText.Trim(), out var parsedPort) && parsedPort is > 0 and <= 65535)
            port = parsedPort;

        var timeoutText = Read(path, smtpNode, "TimeoutSeconds");
        var timeout = 30;
        if (!TaktStringHelper.IsNullOrWhiteSpace(timeoutText) && int.TryParse(timeoutText.Trim(), out var parsedTimeout) && parsedTimeout > 0)
            timeout = parsedTimeout;

        var cipher = Read(path, senderNode, "PasswordEncrypted");
        var pwd = TaktDpapi.UnprotectDetailed(cipher);
        Log.Information(
            "{Label} 读取密码 File={File} Node={Node} PasswordLoad={Status} 密文长度={CipherLen} 明文长度={PlainLen}",
            logLabel,
            path,
            senderNode,
            pwd.Status,
            pwd.CipherLength,
            pwd.PlainLength);

        return new TaktSmtpEndpoint
        {
            Host = Read(path, smtpNode, "Server"),
            Port = port,
            Security = NormalizeSmtpSecurity(Read(path, smtpNode, "Encryption")),
            TimeoutSeconds = timeout,
            FromAddress = Read(path, senderNode, "Address"),
            FromName = Read(path, senderNode, "Name"),
            UserName = Read(path, senderNode, "UserName"),
            Password = pwd.PlainText,
            PasswordLoadStatus = pwd.Status,
            PasswordCipherLength = pwd.CipherLength,
            ToRecipients = ReadMailAddresses(path, rootNode + "/Recipients/To/Add")
        };
    }

    /// <summary>
    /// 规范化 SMTP 加密方式。
    /// </summary>
    /// <param name="raw">
    /// XML Encryption 原文。
    /// </param>
    /// <returns>
    /// None / Auto / StartTls / SslOnConnect 或原文。
    /// </returns>
    private static string NormalizeSmtpSecurity(string raw)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(raw))
            return "StartTls";

        var value = raw.Trim();
        if (value.Equals("None", StringComparison.OrdinalIgnoreCase))
            return "None";
        if (value.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            return "Auto";
        if (value.Equals("StartTls", StringComparison.OrdinalIgnoreCase)
            || value.Equals("TLS", StringComparison.OrdinalIgnoreCase))
            return "StartTls";
        if (value.Equals("SslOnConnect", StringComparison.OrdinalIgnoreCase)
            || value.Equals("SSL", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Ssl", StringComparison.OrdinalIgnoreCase))
            return "SslOnConnect";

        return value;
    }

    /// <summary>
    /// 读取邮件地址列表。
    /// </summary>
    /// <param name="path">
    /// XML 文件路径。
    /// </param>
    /// <param name="xpath">
    /// 地址节点 XPath。
    /// </param>
    /// <returns>
    /// 地址列表。
    /// </returns>
    private static List<TaktMailAddress> ReadMailAddresses(string path, string xpath)
    {
        var list = new List<TaktMailAddress>();
        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var nodes = doc.SelectNodes(xpath);
            if (nodes is null)
                return list;

            foreach (XmlNode node in nodes)
            {
                var address = node.Attributes?["Address"]?.Value?.Trim() ?? string.Empty;
                if (TaktStringHelper.IsNullOrWhiteSpace(address))
                    continue;
                list.Add(new TaktMailAddress
                {
                    Address = address,
                    Name = node.Attributes?["Name"]?.Value?.Trim() ?? string.Empty
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "读取邮件收件人失败 Path={Path} XPath={XPath}", path, xpath);
        }

        return list;
    }

    /// <summary>
    /// 列出邮件配置中的 PasswordEncrypted。
    /// </summary>
    /// <returns>
    /// 已存在文件中的密码节点。
    /// </returns>
    public static IReadOnlyList<TaktXmlPasswordSlot> ListPasswordSlots()
    {
        var slots = new List<TaktXmlPasswordSlot>();
        AddSlot(slots, MailPath, "/Root/Unlock/Sender", "邮件");
        return slots;
    }

    /// <summary>
    /// 把指定节点的 PasswordEncrypted 写成当前 Windows 用户密文。
    /// </summary>
    /// <param name="path">
    /// XML 文件路径。
    /// </param>
    /// <param name="nodePath">
    /// 含 PasswordEncrypted 的节点路径。
    /// </param>
    /// <param name="cipher">
    /// 当前用户 DPAPI Base64 密文。
    /// </param>
    public static void SavePasswordEncrypted(string path, string nodePath, string cipher)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(cipher))
            throw new InvalidOperationException("PasswordEncrypted 不能为空。");

        var doc = TaktConfigGuard.LoadXml(path);
        var node = doc.SelectSingleNode(nodePath) as XmlElement
            ?? throw new InvalidOperationException("未找到密码节点 " + nodePath + "。");
        node.SetAttribute("PasswordEncrypted", cipher.Trim());
        doc.Save(path);
        Log.Information(
            "PasswordEncrypted 已按当前 Windows 用户重新加密 File={File} Node={Node} CipherLen={Len}",
            path,
            nodePath,
            cipher.Trim().Length);
    }

    /// <summary>
    /// 文件和节点都存在时加入密码槽。
    /// </summary>
    /// <param name="slots">
    /// 结果列表。
    /// </param>
    /// <param name="path">
    /// XML 文件路径。
    /// </param>
    /// <param name="nodePath">
    /// 节点路径。
    /// </param>
    /// <param name="kind">
    /// 密码用途。
    /// </param>
    private static void AddSlot(List<TaktXmlPasswordSlot> slots, string path, string nodePath, string kind)
    {
        if (!File.Exists(path))
            return;

        var cipher = Read(path, nodePath, "PasswordEncrypted");
        var account = Read(path, nodePath, "UserName");
        if (TaktStringHelper.IsNullOrWhiteSpace(cipher) && TaktStringHelper.IsNullOrWhiteSpace(account))
            return;

        slots.Add(new TaktXmlPasswordSlot
        {
            FilePath = path,
            NodePath = nodePath,
            Kind = kind,
            Account = account,
            Cipher = cipher
        });
    }

    /// <summary>
    /// 读取 XML 节点属性或文本。
    /// </summary>
    /// <param name="path">
    /// XML 文件路径。
    /// </param>
    /// <param name="nodePath">
    /// 节点路径。
    /// </param>
    /// <param name="attribute">
    /// 属性名；空则读 InnerText。
    /// </param>
    /// <returns>
    /// 读取结果；失败为空串。
    /// </returns>
    private static string Read(string path, string nodePath, string attribute)
    {
        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var node = doc.SelectSingleNode(nodePath);
            if (node is null)
                return string.Empty;
            if (TaktStringHelper.IsNullOrEmpty(attribute))
                return node.InnerText?.Trim() ?? string.Empty;
            return node.Attributes?[attribute]?.Value?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "读取 XML 失败 Path={Path} Node={Node} Attr={Attr}", path, nodePath, attribute);
            return string.Empty;
        }
    }
}

/// <summary>
/// XML 中一处 PasswordEncrypted。
/// </summary>
/// <remarks>
/// Kind 为邮件。Cipher 为 Windows DPAPI（CurrentUser）Base64。
/// </remarks>
public sealed class TaktXmlPasswordSlot
{
    /// <summary>
    /// 配置文件绝对路径。
    /// </summary>
    public string FilePath { get; init; } = string.Empty;

    /// <summary>
    /// 含 PasswordEncrypted 的节点路径。
    /// </summary>
    public string NodePath { get; init; } = string.Empty;

    /// <summary>
    /// 密码用途。
    /// </summary>
    /// <remarks>
    /// 取值：邮件。
    /// </remarks>
    public string Kind { get; init; } = string.Empty;

    /// <summary>
    /// 账号。
    /// </summary>
    public string Account { get; init; } = string.Empty;

    /// <summary>
    /// PasswordEncrypted 密文。
    /// </summary>
    public string Cipher { get; init; } = string.Empty;
}
