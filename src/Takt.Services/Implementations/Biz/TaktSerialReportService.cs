// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSerialReportService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号入库/出库日报月报查询与 EPPlus 导出。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using OfficeOpenXml;
using Serilog;
using SqlSugar;
using Takt.Models.Enums;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 序号报表服务。
/// </summary>
public sealed class TaktSerialReportService : ITaktSerialReportService
{
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktRepository<TaktDtassetScannerAll> _scannerAllRepository;
    private readonly ITaktRepository<TaktDtassetInvMb> _invMbRepository;

    /// <summary>
    /// 构造序号报表服务。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="scannerAllRepository">
    /// 扫描记录仓储。
    /// </param>
    /// <param name="invMbRepository">
    /// 品号仓储。
    /// </param>
    public TaktSerialReportService(
        TaktDbOptions dbOptions,
        ITaktRepository<TaktDtassetScannerAll> scannerAllRepository,
        ITaktRepository<TaktDtassetInvMb> invMbRepository)
    {
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _scannerAllRepository = scannerAllRepository ?? throw new ArgumentNullException(nameof(scannerAllRepository));
        _invMbRepository = invMbRepository ?? throw new ArgumentNullException(nameof(invMbRepository));
    }

    private static readonly string[] InHeaders =
    [
        "ui.text.storagedate.label",
        "ui.text.productnumber.label",
        "ui.text.productname.label",
        "ui.text.serialnumber.label",
        "ui.text.quantity.label"
    ];

    private static readonly string[] OutHeaders =
    [
        "ui.text.shippingdate.label",
        "ui.text.shippingordernumber.label",
        "ui.text.productnumber.label",
        "ui.text.productname.label",
        "ui.text.serialnumber.label",
        "ui.text.quantity.label",
        "ui.text.destination.label",
        "ui.text.officialcareer.label"
    ];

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
    public IReadOnlyList<TaktSerialReportDto> Query(
        TaktSerialReportDirection direction,
        DateTime period,
        bool monthly)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var key = monthly ? TaktDateHelper.FormatCompactMonth(period) : TaktDateHelper.FormatCompactDate(period);
        return direction == TaktSerialReportDirection.In
            ? QueryIn(_dbOptions.DbType, key, monthly)
            : QueryOut(_dbOptions.DbType, key, monthly);
    }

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
    public void ExportExcel(
        IReadOnlyList<TaktSerialReportDto> rows,
        TaktSerialReportDirection direction,
        string filePath,
        string sheetName,
        Func<string, string>? localize = null)
    {
        if (rows is null || rows.Count == 0)
            throw new InvalidOperationException("ui.text.thereisnodatatoexport.empty");
        if (TaktStringHelper.IsNullOrWhiteSpace(filePath))
            throw new InvalidOperationException("ui.text.theexportpathcannotbeempty.required");

        var fullPath = Takt.Models.Security.TaktPathGuard.RequireLocalPath(filePath);
        var dir = Path.GetDirectoryName(fullPath);
        if (TaktStringHelper.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException("ui.text.theexportpathisinvalid.invalid");
        Directory.CreateDirectory(dir);

        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage();
        var textForSheet = localize ?? (static value => value);
        var sheet = package.Workbook.Worksheets.Add(
            TaktStringHelper.IsNullOrWhiteSpace(sheetName) ? textForSheet("ui.text.serialnumberreport.message") : sheetName.Trim());

        var headers = direction == TaktSerialReportDirection.In ? InHeaders : OutHeaders;
        var text = localize ?? (static value => value);
        for (var i = 0; i < headers.Length; i++)
            sheet.Cells[1, i + 1].Value = text(headers[i]);
        using (var header = sheet.Cells[1, 1, 1, headers.Length])
            header.Style.Font.Bold = true;

        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var excelRow = r + 2;
            if (direction == TaktSerialReportDirection.In)
            {
                sheet.Cells[excelRow, 1].Value = row.BizDate;
                sheet.Cells[excelRow, 2].Value = row.PartNo;
                sheet.Cells[excelRow, 3].Value = row.PartName;
                sheet.Cells[excelRow, 4].Value = row.SerialNo;
                sheet.Cells[excelRow, 5].Value = row.Qty;
            }
            else
            {
                sheet.Cells[excelRow, 1].Value = row.BizDate;
                sheet.Cells[excelRow, 2].Value = row.InvoiceNo;
                sheet.Cells[excelRow, 3].Value = row.PartNo;
                sheet.Cells[excelRow, 4].Value = row.PartName;
                sheet.Cells[excelRow, 5].Value = row.SerialNo;
                sheet.Cells[excelRow, 6].Value = row.Qty;
                sheet.Cells[excelRow, 7].Value = row.Destination;
                sheet.Cells[excelRow, 8].Value = row.Origin;
            }
        }

        sheet.Cells[1, 1, rows.Count + 1, headers.Length].AutoFitColumns();
        package.SaveAs(new FileInfo(fullPath));
        Log.Information("序号报表导出完成 Path={Path} Rows={Rows} Direction={Direction}", fullPath, rows.Count, direction);
    }

    /// <summary>
    /// 查询入库日报或月报。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型，来自 Database:DbType。
    /// </param>
    /// <param name="key">
    /// 日报 yyyyMMdd 或月报 yyyyMM。
    /// </param>
    /// <param name="monthly">
    /// true=月报，false=日报。
    /// </param>
    /// <returns>
    /// 入库报表行。
    /// </returns>
    private IReadOnlyList<TaktSerialReportDto> QueryIn(DbType dbType, string key, bool monthly)
    {
        var scans = (monthly
                ? _scannerAllRepository.GetListAsync(x => x.InDate != null && x.InDate != string.Empty && x.InDate.StartsWith(key))
                : _scannerAllRepository.GetListAsync(x => x.InDate != null && x.InDate != string.Empty && x.InDate == key))
            .GetAwaiter().GetResult()
            .OrderBy(x => x.InDate)
            .ThenBy(x => x.InSerial)
            .ToList();
        var names = LoadPartNames(scans.Select(x => TaktSerialQtyParser.ResolvePartNo(x.InSerial)));

        var rows = new List<TaktSerialReportDto>(scans.Count);
        foreach (var scan in scans)
        {
            var partNo = TaktSerialQtyParser.ResolvePartNo(scan.InSerial);
            names.TryGetValue(partNo, out var partName);
            rows.Add(new TaktSerialReportDto
            {
                Id = rows.Count + 1,
                BizDate = (scan.InDate ?? string.Empty).Trim(),
                PartNo = partNo,
                PartName = partName ?? string.Empty,
                SerialNo = (scan.InSerial ?? string.Empty).Trim(),
                Qty = scan.InQty ?? 0
            });
        }

        return rows;
    }

    /// <summary>
    /// 查询出库日报或月报。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型，来自 Database:DbType。
    /// </param>
    /// <param name="key">
    /// 日报 yyyyMMdd 或月报 yyyyMM。
    /// </param>
    /// <param name="monthly">
    /// true=月报，false=日报。
    /// </param>
    /// <returns>
    /// 出库报表行。
    /// </returns>
    private IReadOnlyList<TaktSerialReportDto> QueryOut(DbType dbType, string key, bool monthly)
    {
        var scans = (monthly
                ? _scannerAllRepository.GetListAsync(x => x.OutDate != null && x.OutDate != string.Empty && x.OutDate.StartsWith(key))
                : _scannerAllRepository.GetListAsync(x => x.OutDate != null && x.OutDate != string.Empty && x.OutDate == key))
            .GetAwaiter().GetResult()
            .OrderBy(x => x.OutDate)
            .ThenBy(x => x.OutSerial)
            .ToList();
        var names = LoadPartNames(scans.Select(x => TaktSerialQtyParser.ResolvePartNo(x.InSerial)));

        var rows = new List<TaktSerialReportDto>(scans.Count);
        foreach (var scan in scans)
        {
            var serial = TaktStringHelper.IsNullOrWhiteSpace(scan.OutSerial) ? scan.InSerial : scan.OutSerial!;
            var partNo = TaktSerialQtyParser.ResolvePartNo(scan.InSerial);
            names.TryGetValue(partNo, out var partName);
            rows.Add(new TaktSerialReportDto
            {
                Id = rows.Count + 1,
                BizDate = (scan.OutDate ?? string.Empty).Trim(),
                InvoiceNo = (scan.OutInvoice ?? string.Empty).Trim(),
                PartNo = partNo,
                PartName = partName ?? string.Empty,
                SerialNo = (serial ?? string.Empty).Trim(),
                Qty = scan.OutQty ?? 0,
                Destination = (scan.OutDesc ?? string.Empty).Trim(),
                Origin = (scan.Ogion ?? string.Empty).Trim()
            });
        }

        return rows;
    }

    /// <summary>
    /// 按品号批量读取品名。
    /// </summary>
    /// <param name="partNos">
    /// 品号列表。
    /// </param>
    /// <returns>
    /// 品号到品名的对照。
    /// </returns>
    private Dictionary<string, string> LoadPartNames(IEnumerable<string> partNos)
    {
        var keys = partNos.Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (keys.Count == 0)
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        return _invMbRepository.GetListAsync(x => keys.Contains(x.Mb001)).GetAwaiter().GetResult()
            .ToDictionary(
                x => x.Mb001,
                x => (x.Mb002 ?? string.Empty).Trim(),
                StringComparer.OrdinalIgnoreCase);
    }
}
