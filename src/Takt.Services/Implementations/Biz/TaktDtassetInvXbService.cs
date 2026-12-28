// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetInvXbService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：仕向数据 服务实现。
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
/// 仕向数据 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetInvXbDtos。
/// </remarks>
public sealed class TaktDtassetInvXbService : ITaktDtassetInvXbService
{
    private readonly ITaktRepository<TaktDtassetInvXb> _dtassetInvXbRepository;
    private readonly TaktTabularFileHelper _files;

    /// <summary>
    /// 构造仕向数据 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="files">
    /// Excel 与 CSV 表格文件读写。
    /// </param>
    public TaktDtassetInvXbService(ITaktRepository<TaktDtassetInvXb> repository, TaktTabularFileHelper files)
    {
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dtassetInvXbRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询仕向数据。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetInvXbDto>> GetDtassetInvXbListAsync(TaktDtassetInvXbQueryDto? query)
    {
        query ??= new TaktDtassetInvXbQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetInvXbRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetInvXbDto>
        {
            Items = data.Adapt<List<TaktDtassetInvXbDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条仕向数据。
    /// </summary>
    /// <param name="xb001">
    /// 主键 Xb001。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetInvXbDto?> GetDtassetInvXbByIdAsync(string xb001)
    {
        var entity = await _dtassetInvXbRepository.GetByIdAsync(xb001).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetInvXbDto>();
    }

    /// <summary>
    /// 新增仕向数据。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktDtassetInvXbDto> CreateDtassetInvXbAsync(TaktDtassetInvXbCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveModel(string.Empty, dto.Xb001, dto.Xb002);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvXbRepository.GetByIdAsync(dto.Xb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvXbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 更新仕向数据。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktDtassetInvXbDto> UpdateDtassetInvXbAsync(TaktDtassetInvXbUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveModel(TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalXb001) ? dto.Xb001 : dto.OriginalXb001, dto.Xb001, dto.Xb002);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvXbRepository.GetByIdAsync(dto.Xb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvXbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 删除仕向数据。
    /// </summary>
    /// <param name="xb001">
    /// 主键 Xb001。
    /// </param>
    public Task DeleteDtassetInvXbAsync(string xb001)
        => Task.Run(() =>
        {
            var result = DeleteModel(xb001);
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
    public Task<(string fileName, byte[] content)> GetDtassetInvXbTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetInvXbImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportDtassetInvXbAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetInvXbImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetInvXbRepository.CreateAsync(row.Adapt<TaktDtassetInvXb>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetInvXbAsync(TaktDtassetInvXbQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetInvXbRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetInvXbExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 新增或修改仕向。
    /// </summary>
    /// <param name="originalOrigin">
    /// 原仕向；空表示新增。
    /// </param>
    /// <param name="origin">
    /// 仕向。
    /// </param>
    /// <param name="serialSuffix">
    /// 品号最后两位。
    /// </param>
    /// <returns>
    /// 保存结果。
    /// </returns>
    private (bool Success, string Message) SaveModel(string originalOrigin, string origin, string serialSuffix)
    {
        var key = (origin ?? string.Empty).Trim();
        var suffix = (serialSuffix ?? string.Empty).Trim();
        var original = (originalOrigin ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key) || TaktStringHelper.IsNullOrWhiteSpace(suffix))
            return (false, "ui.text.thelasttwodigitsofcareerdirectionandprode4a990.message");
        try
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(original))
            {
                if (_dtassetInvXbRepository.ExistsAsync(x => x.Xb001 == key).GetAwaiter().GetResult())
                    return (false, "ui.text.thepositionalreadyexistspleasemodifyitinstead.message");
                _dtassetInvXbRepository.CreateAsync(new TaktDtassetInvXb { Xb001 = key, Xb002 = suffix }).GetAwaiter().GetResult();
                return (true, "ui.text.themodelhasbeenadded.message");
            }
            if (!string.Equals(original, key, StringComparison.Ordinal))
                return (false, "ui.text.theofficialpositioncannotbechangedduringe2adaa.message");
            var rows = _dtassetInvXbRepository.UpdateAsync(x => x.Xb001 == original, x => new TaktDtassetInvXb { Xb002 = suffix }).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.themodeltobemodifiedwasnotfound.message");
            return (true, "ui.text.themodelhasbeenmodified.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "保存仕向失败 Origin={Origin}", key);
            return (false, "ui.text.failedtosavemodel.error" + ex.Message);
        }
    }

    /// <summary>
    /// 按仕向删除仕向。
    /// </summary>
    /// <param name="origin">
    /// 仕向。
    /// </param>
    /// <returns>
    /// 删除结果。
    /// </returns>
    private (bool Success, string Message) DeleteModel(string origin)
    {
        var key = (origin ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return (false, "ui.text.pleaseselectthemodelyouwanttodelete.required");
        try
        {
            var rows = _dtassetInvXbRepository.DeleteAsync(x => x.Xb001 == key).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.themodeltobedeletedwasnotfound.message");
            return (true, "ui.text.themodelhasbeendeleted.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "删除仕向失败 Origin={Origin}", key);
            return (false, "ui.text.failedtodeletemodel.error" + ex.Message);
        }
    }

    /// <summary>
    /// 导出仕向 Excel。
    /// </summary>
    /// <param name="filePath">
    /// 目标 xlsx 路径。
    /// </param>
    /// <param name="rows">
    /// 仕向行。
    /// </param>
    /// <param name="localize">
    /// 表头翻译。
    /// </param>
    public Task ExportDtassetInvXbExcelAsync(string filePath, IReadOnlyList<TaktDtassetInvXbDto> rows, Func<string, string>? localize = null)
        => Task.Run(() => _files.WriteExcel(filePath, "ui.text.modelinformation.title", Headers, ToCells(rows), localize));

    /// <summary>
    /// 导入仕向 Excel。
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
    public Task<(bool Success, string Message)> ImportDtassetInvXbExcelAsync(string filePath, Func<string, string>? localize = null)
        => _files.ReadExcelAsync(filePath, Headers, localize, UpsertImportedRowAsync);

    /// <summary>
    /// 仕向表头。
    /// </summary>
    private static readonly string[] Headers = ["ui.text.officialcareer.label", "ui.text.thelasttwodigitsoftheitemnumber.label"];

    /// <summary>
    /// 转成表格单元格。
    /// </summary>
    /// <param name="rows">
    /// 仕向行。
    /// </param>
    /// <returns>
    /// 单元格。
    /// </returns>
    private static List<string[]> ToCells(IReadOnlyList<TaktDtassetInvXbDto> rows)
        => rows.Select(x => new[] { x.Xb001 ?? string.Empty, x.Xb002 ?? string.Empty }).ToList();

    /// <summary>
    /// 导入一行仕向。
    /// </summary>
    /// <param name="row">
    /// 当前行。
    /// </param>
    /// <returns>
    /// 写入结果。
    /// </returns>
    private async Task<(bool Success, string Message)> UpsertImportedRowAsync(string[] row)
    {
        var key = TaktTabularFileHelper.Cell(row, 0);
        var suffix = TaktTabularFileHelper.Cell(row, 1);
        try
        {
            TaktDtoValidator.EnsureValid(new TaktDtassetInvXbImportDto { Xb001 = key, Xb002 = suffix });
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }
        if (await _dtassetInvXbRepository.ExistsAsync(x => x.Xb001 == key).ConfigureAwait(false))
        {
            await _dtassetInvXbRepository.UpdateAsync(x => x.Xb001 == key, x => new TaktDtassetInvXb { Xb002 = suffix }).ConfigureAwait(false);
            return (true, "ui.text.themodelhasbeenmodified.message");
        }
        await _dtassetInvXbRepository.CreateAsync(new TaktDtassetInvXb { Xb001 = key, Xb002 = suffix }).ConfigureAwait(false);
        return (true, "ui.text.themodelhasbeenadded.message");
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
    private static Expression<Func<TaktDtassetInvXb, bool>> QueryExpression(TaktDtassetInvXbQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetInvXbQueryDto();
        var exp = Expressionable.Create<TaktDtassetInvXb>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.Xb001 != null && x.Xb001.Contains(keyword)) ||
                (x.Xb002 != null && x.Xb002.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Xb002))
            exp = exp.And(x => x.Xb002 != null && x.Xb002.Contains(queryDto.Xb002.Trim()));

        return exp.ToExpression();
    }
}