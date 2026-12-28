// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetInvLbService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：运输方式数据 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using Serilog;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 运输方式数据 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetInvLbDtos。
/// </remarks>
public sealed class TaktDtassetInvLbService : ITaktDtassetInvLbService
{
    private readonly ITaktRepository<TaktDtassetInvLb> _dtassetInvLbRepository;
    private readonly TaktTabularFileHelper _files;

    /// <summary>
    /// 构造运输方式数据 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="files">
    /// Excel 与 CSV 表格文件读写。
    /// </param>
    public TaktDtassetInvLbService(ITaktRepository<TaktDtassetInvLb> repository, TaktTabularFileHelper files)
    {
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dtassetInvLbRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询运输方式数据。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetInvLbDto>> GetDtassetInvLbListAsync(TaktDtassetInvLbQueryDto? query)
    {
        query ??= new TaktDtassetInvLbQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetInvLbRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetInvLbDto>
        {
            Items = data.Adapt<List<TaktDtassetInvLbDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条运输方式数据。
    /// </summary>
    /// <param name="lb001">
    /// 主键 Lb001。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetInvLbDto?> GetDtassetInvLbByIdAsync(string lb001)
    {
        var entity = await _dtassetInvLbRepository.GetByIdAsync(lb001).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetInvLbDto>();
    }

    /// <summary>
    /// 新增运输方式数据。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktDtassetInvLbDto> CreateDtassetInvLbAsync(TaktDtassetInvLbCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveDestination(string.Empty, dto.Lb001, dto.Lb002);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvLbRepository.GetByIdAsync(dto.Lb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvLbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 更新运输方式数据。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktDtassetInvLbDto> UpdateDtassetInvLbAsync(TaktDtassetInvLbUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveDestination(TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalLb001) ? dto.Lb001 : dto.OriginalLb001, dto.Lb001, dto.Lb002);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvLbRepository.GetByIdAsync(dto.Lb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvLbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 删除运输方式数据。
    /// </summary>
    /// <param name="lb001">
    /// 主键 Lb001。
    /// </param>
    public Task DeleteDtassetInvLbAsync(string lb001)
        => Task.Run(() =>
        {
            var result = DeleteDestination(lb001);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] content)> GetDtassetInvLbTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetInvLbImportDto), sheetName, fileName));

    /// <summary>
    /// 从 Excel 导入。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public Task<(int success, int fail, List<string> errors)> ImportDtassetInvLbAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetInvLbImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetInvLbRepository.CreateAsync(row.Adapt<TaktDtassetInvLb>()).GetAwaiter().GetResult()));

    /// <summary>
    /// 导出 Excel。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetInvLbAsync(TaktDtassetInvLbQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetInvLbRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetInvLbExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 新增或修改运输方式。
    /// </summary>
    /// <param name="originalCode">
    /// 原编码；空表示新增。
    /// </param>
    /// <param name="code">
    /// 运输方式编码。
    /// </param>
    /// <param name="name">
    /// 运输方式名称。
    /// </param>
    /// <returns>
    /// 保存结果。
    /// </returns>
    private (bool Success, string Message) SaveDestination(string originalCode, string code, string name)
    {
        var key = (code ?? string.Empty).Trim();
        var display = (name ?? string.Empty).Trim();
        var original = (originalCode ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key) || TaktStringHelper.IsNullOrWhiteSpace(display))
            return (false, "ui.text.thedestinationcodeandnamecannotbeblank.required");
        try
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(original))
            {
                if (_dtassetInvLbRepository.ExistsAsync(x => x.Lb001 == key).GetAwaiter().GetResult())
                    return (false, "ui.text.thedestinationcodealreadyexistspleasemod5e0956.message");
                _dtassetInvLbRepository.CreateAsync(new TaktDtassetInvLb { Lb001 = key, Lb002 = display }).GetAwaiter().GetResult();
                return (true, "ui.text.thedestinationhasbeenadded.message");
            }
            if (!string.Equals(original, key, StringComparison.Ordinal))
                return (false, "ui.text.thedestinationcodecannotbechangedduringmca0662.message");
            var rows = _dtassetInvLbRepository.UpdateAsync(x => x.Lb001 == original, x => new TaktDtassetInvLb { Lb002 = display }).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.thedestinationtobemodifiedwasnotfound.message");
            return (true, "ui.text.thedestinationhasbeenmodified.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "保存运输方式失败 Code={Code}", key);
            return (false, "ui.text.failedtosavedestination.error" + ex.Message);
        }
    }

    /// <summary>
    /// 按编码删除运输方式。
    /// </summary>
    /// <param name="code">
    /// 运输方式编码。
    /// </param>
    /// <returns>
    /// 删除结果。
    /// </returns>
    private (bool Success, string Message) DeleteDestination(string code)
    {
        var key = (code ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return (false, "ui.text.pleaseselectadestinationtodelete.required");
        try
        {
            var rows = _dtassetInvLbRepository.DeleteAsync(x => x.Lb001 == key).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.thedestinationtodeletewasnotfound.message");
            return (true, "ui.text.thedestinationhasbeendeleted.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "删除运输方式失败 Code={Code}", key);
            return (false, "ui.text.failedtodeletedestination.error" + ex.Message);
        }
    }

    /// <summary>
    /// 导出运输方式 Excel。
    /// </summary>
    /// <param name="filePath">
    /// 目标 xlsx 路径。
    /// </param>
    /// <param name="rows">
    /// 运输方式行。
    /// </param>
    /// <param name="localize">
    /// 表头翻译。
    /// </param>
    public Task ExportDtassetInvLbExcelAsync(string filePath, IReadOnlyList<TaktDtassetInvLbDto> rows, Func<string, string>? localize = null)
        => Task.Run(() => _files.WriteExcel(filePath, "ui.text.destination.label", Headers, ToCells(rows), localize));

    /// <summary>
    /// 导入运输方式 Excel。
    /// </summary>
    /// <param name="filePath">
    /// 源 xlsx 路径。
    /// </param>
    /// <param name="localize">
    /// 表头翻译。
    /// </param>
    /// <returns>
    /// 导入结果。
    /// </returns>
    public Task<(bool Success, string Message)> ImportDtassetInvLbExcelAsync(string filePath, Func<string, string>? localize = null)
        => _files.ReadExcelAsync(filePath, Headers, localize, UpsertImportedRowAsync);

    /// <summary>
    /// 运输方式表头。
    /// </summary>
    private static readonly string[] Headers = ["ui.text.englishcode.label", "ui.text.chinesename.label"];

    /// <summary>
    /// 转成表格单元格。
    /// </summary>
    /// <param name="rows">
    /// 运输方式行。
    /// </param>
    /// <returns>
    /// 单元格。
    /// </returns>
    private static List<string[]> ToCells(IReadOnlyList<TaktDtassetInvLbDto> rows)
        => rows.Select(x => new[] { x.Lb001 ?? string.Empty, x.Lb002 ?? string.Empty }).ToList();

    /// <summary>
    /// 导入一行运输方式。
    /// </summary>
    /// <param name="row">
    /// 当前行。
    /// </param>
    /// <returns>
    /// 写入结果。
    /// </returns>
    private async Task<(bool Success, string Message)> UpsertImportedRowAsync(string[] row)
    {
        var destKey = TaktTabularFileHelper.Cell(row, 0);
        var destName = TaktTabularFileHelper.Cell(row, 1);
        try
        {
            TaktDtoValidator.EnsureValid(new TaktDtassetInvLbImportDto { Lb001 = destKey, Lb002 = destName });
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }
        if (await _dtassetInvLbRepository.ExistsAsync(x => x.Lb001 == destKey).ConfigureAwait(false))
        {
            await _dtassetInvLbRepository.UpdateAsync(x => x.Lb001 == destKey, x => new TaktDtassetInvLb { Lb002 = destName }).ConfigureAwait(false);
            return (true, "ui.text.thedestinationhasbeenmodified.message");
        }
        await _dtassetInvLbRepository.CreateAsync(new TaktDtassetInvLb { Lb001 = destKey, Lb002 = destName }).ConfigureAwait(false);
        return (true, "ui.text.thedestinationhasbeenadded.message");
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配字符串字段。日期条件使用 Start、End 后缀。未指定删除标记时排除已删除行。
    /// </remarks>
    private static Expression<Func<TaktDtassetInvLb, bool>> QueryExpression(TaktDtassetInvLbQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetInvLbQueryDto();
        var exp = Expressionable.Create<TaktDtassetInvLb>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.Lb001 != null && x.Lb001.Contains(keyword)) ||
                (x.Lb002 != null && x.Lb002.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Lb002))
            exp = exp.And(x => x.Lb002 != null && x.Lb002.Contains(queryDto.Lb002.Trim()));

        return exp.ToExpression();
    }
}