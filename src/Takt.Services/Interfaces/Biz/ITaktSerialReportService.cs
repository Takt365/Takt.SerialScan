// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktSerialReportService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表查询与 EPPlus 导出。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Enums;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 序号报表：入库/出库 × 日报/月报。
/// </summary>
public interface ITaktSerialReportService
{
    /// <summary>
    /// 查询入库或出库的日报/月报。
    /// </summary>
    /// <param name="direction">
    /// 入库或出库。
    /// </param>
    /// <param name="period">
    /// 报表日期；月报取年月。
    /// </param>
    /// <param name="monthly">
    /// true=月报，false=日报。
    /// </param>
    /// <returns>
    /// 报表行。
    /// </returns>
    IReadOnlyList<TaktSerialReportDto> Query(
        TaktSerialReportDirection direction,
        DateTime period,
        bool monthly);

    /// <summary>
    /// 将报表行导出为 Excel。
    /// </summary>
    /// <param name="rows">
    /// 报表行。
    /// </param>
    /// <param name="direction">
    /// 入库或出库。
    /// </param>
    /// <param name="filePath">
    /// 导出文件路径。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="localize">
    /// 表头当前语言翻译；为空时写出简体原文。
    /// </param>
    void ExportExcel(
        IReadOnlyList<TaktSerialReportDto> rows,
        TaktSerialReportDirection direction,
        string filePath,
        string sheetName,
        Func<string, string>? localize = null);
}
