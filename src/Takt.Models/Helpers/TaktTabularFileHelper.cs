// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Helpers
// 文件名称：TaktTabularFileHelper.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：Excel 与 CSV 表格文件读写。不绑定具体实体。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using OfficeOpenXml;
using System.Text.RegularExpressions;
using Serilog;
using Takt.Models.Common;

namespace Takt.Models.Helpers;

/// <summary>
/// 表格文件读写。
/// </summary>
/// <remarks>
/// 只处理 Excel、CSV 的行列。具体实体的列含义由对应服务提供。
/// </remarks>
public sealed class TaktTabularFileHelper
{
    /// <summary>
    /// 写出 Excel。
    /// </summary>
    /// <param name="filePath">
    /// 目标 xlsx 路径。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="headers">
    /// 表头。
    /// </param>
    /// <param name="rows">
    /// 数据行。
    /// </param>
    /// <param name="localize">
    /// 表头与工作表名的当前语言翻译；为空时写出原文。
    /// </param>
    public void WriteExcel(string filePath, string sheetName, string[] headers, IReadOnlyList<string[]> rows, Func<string, string>? localize)
    {
        var fullPath = RequireWritablePath(filePath, ".xlsx");
        var text = localize ?? (static value => value);
        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add(text(sheetName));
        for (var i = 0; i < headers.Length; i++)
            sheet.Cells[1, i + 1].Value = text(headers[i]);
        using (var header = sheet.Cells[1, 1, 1, headers.Length])
            header.Style.Font.Bold = true;

        for (var r = 0; r < rows.Count; r++)
        {
            for (var c = 0; c < rows[r].Length; c++)
                sheet.Cells[r + 2, c + 1].Value = rows[r][c];
        }

        sheet.Cells[1, 1, Math.Max(1, rows.Count + 1), headers.Length].AutoFitColumns();
        package.SaveAs(new FileInfo(fullPath));
        Log.Information("表格导出完成 Path={Path} Sheet={Sheet} Rows={Rows}", fullPath, sheetName, rows.Count);
    }

    /// <summary>
    /// 读取 Excel 并按行写入。
    /// </summary>
    /// <param name="filePath">
    /// 源 xlsx 路径。
    /// </param>
    /// <param name="expected">
    /// 期望表头。
    /// </param>
    /// <param name="localize">
    /// 表头当前语言翻译。
    /// </param>
    /// <param name="upsert">
    /// 写入一行。
    /// </param>
    /// <returns>
    /// 导入结果。
    /// </returns>
    public async Task<(bool Success, string Message)> ReadExcelAsync(
        string filePath,
        string[] expected,
        Func<string, string>? localize,
        Func<string[], Task<(bool Success, string Message)>> upsert)
    {
        var fullPath = RequireReadablePath(filePath, ".xlsx");
        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage(new FileInfo(fullPath));
        var sheet = package.Workbook.Worksheets.FirstOrDefault();
        if (sheet?.Dimension is null)
            return (false, "Excel 中没有可导入的工作表。");

        var headers = ReadExcelRow(sheet, 1, expected.Length);
        var rows = new List<string[]>();
        for (var r = 2; r <= sheet.Dimension.End.Row; r++)
        {
            var values = ReadExcelRow(sheet, r, expected.Length);
            if (values.All(string.IsNullOrWhiteSpace))
                continue;
            rows.Add(values);
        }

        return await ImportRowsAsync(expected, headers, rows, localize, upsert);
    }

    /// <summary>
    /// 取导入行指定列。
    /// </summary>
    /// <param name="row">
    /// 当前行。
    /// </param>
    /// <param name="index">
    /// 从 0 起的列号。
    /// </param>
    /// <returns>
    /// 去空白后的文本。
    /// </returns>
    public static string Cell(string[] row, int index)
        => index < row.Length ? (row[index] ?? string.Empty).Trim() : string.Empty;

    /// <summary>
    /// 导入汇总模板键。
    /// </summary>
    /// <remarks>
    /// 占位符依次为 total、inserted、updated、errors。
    /// </remarks>
    private const string ImportSummaryKey = "ui.text.dialogimportsummary.message";

    /// <summary>
    /// 从导入结果中取回汇总数字与错误明细。
    /// </summary>
    /// <param name="message">
    /// ReadExcelAsync 返回的结果文本。
    /// </param>
    /// <param name="inserted">
    /// 新增行数。
    /// </param>
    /// <param name="updated">
    /// 更新行数。
    /// </param>
    /// <param name="errors">
    /// 错误行数。
    /// </param>
    /// <param name="errorLines">
    /// 错误明细。
    /// </param>
    /// <returns>
    /// 结果文本是导入汇总时为 true；表头不符等未进入逐行导入的情况为 false。
    /// </returns>
    public static bool TryParseImportResult(string? message, out int inserted, out int updated, out int errors, out List<string> errorLines)
    {
        inserted = 0;
        updated = 0;
        errors = 0;
        errorLines = [];
        if (string.IsNullOrWhiteSpace(message))
            return false;

        var lines = message.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        var pattern = Regex.Replace(Regex.Escape(TaktUiRuntime.T(ImportSummaryKey)), @"\\\{(\w+)}", "(?<$1>\\d+)");
        var match = Regex.Match(lines[0], "^" + pattern + "$");
        if (!match.Success)
            return false;

        inserted = int.Parse(match.Groups["inserted"].Value);
        updated = int.Parse(match.Groups["updated"].Value);
        errors = int.Parse(match.Groups["errors"].Value);
        errorLines = lines.Skip(1).ToList();
        return true;
    }

    /// <summary>
    /// 校验表头后按行写入数据库。
    /// </summary>
    /// <param name="expected">
    /// 期望表头。
    /// </param>
    /// <param name="headers">
    /// 文件表头。
    /// </param>
    /// <param name="rows">
    /// 数据行。
    /// </param>
    /// <param name="localize">
    /// 表头当前语言翻译。
    /// </param>
    /// <param name="upsert">
    /// 写入一行。
    /// </param>
    /// <returns>
    /// 写入结果。
    /// </returns>
    private static async Task<(bool Success, string Message)> ImportRowsAsync(
        string[] expected,
        IReadOnlyList<string> headers,
        IReadOnlyList<string[]> rows,
        Func<string, string>? localize,
        Func<string[], Task<(bool Success, string Message)>> upsert)
    {
        if (headers.Count < expected.Length
            || expected.Where((name, index) => !MatchesHeader(headers[index], name, localize)).Any())
        {
            var shown = localize is null ? expected : expected.Select(localize).ToArray();
            return (false, "ui.text.importfileheaderisincorrectexpected.invalid" + string.Join("、", shown));
        }

        if (rows.Count == 0)
            return (false, "ui.text.excel.message");

        try
        {
            var inserted = 0;
            var updated = 0;
            var errors = 0;
            var errorLines = new List<string>();
            for (var i = 0; i < rows.Count; i++)
            {
                try
                {
                    var result = await upsert(rows[i]);
                    if (!result.Success)
                        throw new InvalidOperationException(result.Message);
                    if (result.Message.EndsWith("hasbeenadded.message", StringComparison.Ordinal))
                        inserted++;
                    else
                        updated++;
                }
                catch (Exception ex)
                {
                    errors++;
                    if (errorLines.Count < 20)
                        errorLines.Add(TaktUiRuntime.Fill("ui.text.importrowerror.fragment", ("row", (i + 2).ToString())) + ex.Message.ReplaceLineEndings(" "));
                }
            }

            var message = TaktUiRuntime.Fill(
                ImportSummaryKey,
                ("total", rows.Count.ToString()),
                ("inserted", inserted.ToString()),
                ("updated", updated.ToString()),
                ("errors", errors.ToString()));
            if (errorLines.Count > 0)
                message += Environment.NewLine + string.Join(Environment.NewLine, errorLines);
            return errors > 0 && inserted + updated == 0
                ? (false, message)
                : (true, message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "表格导入失败");
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// 判断导入表头是否对应期望列名。
    /// </summary>
    /// <param name="actual">
    /// 文件中的表头。
    /// </param>
    /// <param name="expectedZh">
    /// 简体中文期望列名。
    /// </param>
    /// <param name="localize">
    /// 当前语言翻译。
    /// </param>
    /// <returns>
    /// 匹配时为 true。
    /// </returns>
    private static bool MatchesHeader(string? actual, string expectedZh, Func<string, string>? localize)
    {
        var header = (actual ?? string.Empty).Trim();
        var expected = (expectedZh ?? string.Empty).Trim();
        if (string.Equals(header, expected, StringComparison.Ordinal))
            return true;
        if (localize is null)
            return false;

        var localized = localize(expected);
        if (string.Equals(header, localized, StringComparison.Ordinal))
            return true;

        return string.Equals(localize(header), localized, StringComparison.Ordinal);
    }

    /// <summary>
    /// 读取 Excel 一行文本。
    /// </summary>
    /// <param name="sheet">
    /// 工作表。
    /// </param>
    /// <param name="row">
    /// 行号，从 1 起。
    /// </param>
    /// <param name="columns">
    /// 列数。
    /// </param>
    /// <returns>
    /// 单元格文本。
    /// </returns>
    private static string[] ReadExcelRow(ExcelWorksheet sheet, int row, int columns)
    {
        var values = new string[columns];
        for (var c = 1; c <= columns; c++)
            values[c - 1] = (sheet.Cells[row, c].Text ?? string.Empty).Trim();
        return values;
    }

    /// <summary>
    /// 校验导出路径并创建目录。
    /// </summary>
    /// <param name="filePath">
    /// 目标路径。
    /// </param>
    /// <param name="extension">
    /// 要求的扩展名。
    /// </param>
    /// <returns>
    /// 完整路径。
    /// </returns>
    private static string RequireWritablePath(string filePath, string extension)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(filePath))
            throw new InvalidOperationException("ui.text.thefilepathcannotbeempty.required");
        var fullPath = Takt.Models.Security.TaktPathGuard.RequireLocalPath(filePath);
        if (!fullPath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.thefileextensionmustbe.message" + extension);
        var dir = Path.GetDirectoryName(fullPath);
        if (TaktStringHelper.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException("ui.text.thefilepathisinvalid.invalid");
        Directory.CreateDirectory(dir);
        return fullPath;
    }

    /// <summary>
    /// 校验导入路径存在且扩展名正确。
    /// </summary>
    /// <param name="filePath">
    /// 源路径。
    /// </param>
    /// <param name="extension">
    /// 要求的扩展名。
    /// </param>
    /// <returns>
    /// 完整路径。
    /// </returns>
    private static string RequireReadablePath(string filePath, string extension)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(filePath))
            throw new InvalidOperationException("ui.text.thefilepathcannotbeempty.required");
        var fullPath = Takt.Models.Security.TaktPathGuard.RequireLocalPath(filePath);
        if (!fullPath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.thefileextensionmustbe.message" + extension);
        if (!File.Exists(fullPath))
            throw new InvalidOperationException("ui.text.filedoesnotexist.message");
        return fullPath;
    }

}
