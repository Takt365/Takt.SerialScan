// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Services
// 文件名称：TaktDialogMessage.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：弹窗正文分段排版（标题 + 缩进行，段间空行）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text;
using Takt.Scan.Localization;

namespace Takt.Scan.Services;

/// <summary>
/// 弹窗可读正文构造：分段、缩进，避免单行堆砌。
/// </summary>
public static class TaktDialogMessage
{
    /// <summary>
    /// 一段：标题行 + 缩进明细行。
    /// </summary>
    public static string Section(string title, params string?[] lines)
    {
        var sb = new StringBuilder();
        sb.Append(title.Trim());
        foreach (var line in lines)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(line))
                continue;
            sb.AppendLine();
            sb.Append("  ");
            sb.Append(line.Trim());
        }

        return sb.ToString();
    }

    /// <summary>
    /// 多段用空行拼接。
    /// </summary>
    public static string JoinSections(params string?[] sections)
    {
        var parts = sections
            .Where(s => !TaktStringHelper.IsNullOrWhiteSpace(s))
            .Select(s => s!.Trim())
            .ToArray();
        return string.Join(Environment.NewLine + Environment.NewLine, parts);
    }

    /// <summary>
    /// 连接/初始化成功正文。
    /// </summary>
    public static string ConnectionSuccess(
        string title,
        string server,
        string database,
        string modeName,
        string? extra = null)
    {
        var lines = new List<string?>
        {
            TaktLocalizer.Fill("ui.text.serverserver.message", ("server", server)),
            TaktLocalizer.Fill("ui.text.databasedatabase.message", ("database", database)),
            TaktLocalizer.Fill("ui.text.workingmodemodename.message", ("modeName", modeName))
        };
        if (!TaktStringHelper.IsNullOrWhiteSpace(extra))
            lines.Add(extra.Trim());

        return JoinSections(title.Trim(), Section("ui.text.connectioninformation.message", lines.ToArray()));
    }
}