// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetInvMbService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：物料数据 服务实现。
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
/// 物料数据 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetInvMbDtos。
/// </remarks>
public sealed class TaktDtassetInvMbService : ITaktDtassetInvMbService
{
    private readonly ITaktRepository<TaktDtassetInvMb> _dtassetInvMbRepository;
    private readonly TaktTabularFileHelper _files;

    /// <summary>
    /// 构造物料数据 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="files">
    /// Excel 与 CSV 表格文件读写。
    /// </param>
    public TaktDtassetInvMbService(ITaktRepository<TaktDtassetInvMb> repository, TaktTabularFileHelper files)
    {
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dtassetInvMbRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询物料数据。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetInvMbDto>> GetDtassetInvMbListAsync(TaktDtassetInvMbQueryDto? query)
    {
        query ??= new TaktDtassetInvMbQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetInvMbRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetInvMbDto>
        {
            Items = data.Adapt<List<TaktDtassetInvMbDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条物料数据。
    /// </summary>
    /// <param name="mb001">
    /// 主键 Mb001。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetInvMbDto?> GetDtassetInvMbByIdAsync(string mb001)
    {
        var entity = await _dtassetInvMbRepository.GetByIdAsync(mb001).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetInvMbDto>();
    }

    /// <summary>
    /// 新增物料数据。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktDtassetInvMbDto> CreateDtassetInvMbAsync(TaktDtassetInvMbCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveMaterial(string.Empty, dto.Mb001, dto.Mb002, dto.Mb004);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvMbRepository.GetByIdAsync(dto.Mb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvMbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 更新物料数据。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktDtassetInvMbDto> UpdateDtassetInvMbAsync(TaktDtassetInvMbUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var result = SaveMaterial(TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalMb001) ? dto.Mb001 : dto.OriginalMb001, dto.Mb001, dto.Mb002, dto.Mb004);
            if (!result.Success)
                throw new InvalidOperationException(result.Message);
            return _dtassetInvMbRepository.GetByIdAsync(dto.Mb001.Trim()).GetAwaiter().GetResult()?.Adapt<TaktDtassetInvMbDto>() ?? throw new InvalidOperationException(result.Message);
        });

    /// <summary>
    /// 删除物料数据。
    /// </summary>
    /// <param name="mb001">
    /// 主键 Mb001。
    /// </param>
    public Task DeleteDtassetInvMbAsync(string mb001)
        => Task.Run(() =>
        {
            var result = DeleteMaterial(mb001);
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
    public Task<(string fileName, byte[] content)> GetDtassetInvMbTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetInvMbImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportDtassetInvMbAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetInvMbImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetInvMbRepository.CreateAsync(row.Adapt<TaktDtassetInvMb>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetInvMbAsync(TaktDtassetInvMbQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetInvMbRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetInvMbExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 新增或修改物料。
    /// </summary>
    /// <param name="originalPartNo">
    /// 原品号；空表示新增。
    /// </param>
    /// <param name="partNo">
    /// 品号。
    /// </param>
    /// <param name="partName">
    /// 品名。
    /// </param>
    /// <param name="attribute">
    /// 属性。
    /// </param>
    /// <returns>
    /// 保存结果。
    /// </returns>
    private (bool Success, string Message) SaveMaterial(string originalPartNo, string partNo, string partName, string attribute)
    {
        var key = (partNo ?? string.Empty).Trim();
        var name = (partName ?? string.Empty).Trim();
        var attr = (attribute ?? string.Empty).Trim();
        var original = (originalPartNo ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key) || TaktStringHelper.IsNullOrWhiteSpace(name))
            return (false, "ui.text.theproductnumberandproductnamecannotbeleftblank.message");
        try
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(original))
            {
                if (_dtassetInvMbRepository.ExistsAsync(x => x.Mb001 == key).GetAwaiter().GetResult())
                    return (false, "ui.text.theproductnumberalreadyexistspleasemodif4aae18.message");
                _dtassetInvMbRepository.CreateAsync(new TaktDtassetInvMb { Mb001 = key, Mb002 = name, Mb004 = attr }).GetAwaiter().GetResult();
                return (true, "ui.text.thematerialhasbeenadded.message");
            }
            if (!string.Equals(original, key, StringComparison.Ordinal))
                return (false, "ui.text.theproductnumbercannotbechangedwhenmodifying.message");
            var rows = _dtassetInvMbRepository.UpdateAsync(x => x.Mb001 == original, x => new TaktDtassetInvMb { Mb002 = name, Mb004 = attr }).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.thematerialtobemodifiedwasnotfound.message");
            return (true, "ui.text.thematerialhasbeenmodified.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "保存物料失败 PartNo={PartNo}", key);
            return (false, "ui.text.failedtosavematerial.error" + ex.Message);
        }
    }

    /// <summary>
    /// 按品号删除物料。
    /// </summary>
    /// <param name="partNo">
    /// 品号。
    /// </param>
    /// <returns>
    /// 删除结果。
    /// </returns>
    private (bool Success, string Message) DeleteMaterial(string partNo)
    {
        var key = (partNo ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return (false, "ui.text.pleaseselecttheitemstobedeleted.required");
        try
        {
            var rows = _dtassetInvMbRepository.DeleteAsync(x => x.Mb001 == key).GetAwaiter().GetResult();
            if (rows <= 0)
                return (false, "ui.text.theitemtobedeletedwasnotfound.message");
            return (true, "ui.text.theitemhasbeendeleted.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "删除物料失败 PartNo={PartNo}", key);
            return (false, "ui.text.failedtodeletematerial.error" + ex.Message);
        }
    }

    /// <summary>
    /// 导出物料 Excel。
    /// </summary>
    /// <param name="filePath">
    /// 目标 xlsx 路径。
    /// </param>
    /// <param name="rows">
    /// 物料行。
    /// </param>
    /// <param name="localize">
    /// 表头翻译。
    /// </param>
    public Task ExportDtassetInvMbExcelAsync(string filePath, IReadOnlyList<TaktDtassetInvMbDto> rows, Func<string, string>? localize = null)
        => Task.Run(() => _files.WriteExcel(filePath, "ui.text.materialinformation.title", Headers, ToCells(rows), localize));

    /// <summary>
    /// 导入物料 Excel。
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
    public Task<(bool Success, string Message)> ImportDtassetInvMbExcelAsync(string filePath, Func<string, string>? localize = null)
        => _files.ReadExcelAsync(filePath, Headers, localize, UpsertImportedRowAsync);

    /// <summary>
    /// 物料表头。
    /// </summary>
    private static readonly string[] Headers = ["ui.text.productnumber.label", "ui.text.productname.label", "ui.text.properties.label"];

    /// <summary>
    /// 转成表格单元格。
    /// </summary>
    /// <param name="rows">
    /// 物料行。
    /// </param>
    /// <returns>
    /// 单元格。
    /// </returns>
    private static List<string[]> ToCells(IReadOnlyList<TaktDtassetInvMbDto> rows)
        => rows.Select(x => new[] { x.Mb001 ?? string.Empty, x.Mb002 ?? string.Empty, x.Mb004 ?? string.Empty }).ToList();

    /// <summary>
    /// 导入一行物料。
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
        var name = TaktTabularFileHelper.Cell(row, 1);
        var attr = TaktTabularFileHelper.Cell(row, 2);
        try
        {
            TaktDtoValidator.EnsureValid(new TaktDtassetInvMbImportDto { Mb001 = key, Mb002 = name, Mb004 = attr });
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }
        if (await _dtassetInvMbRepository.ExistsAsync(x => x.Mb001 == key).ConfigureAwait(false))
        {
            await _dtassetInvMbRepository.UpdateAsync(x => x.Mb001 == key, x => new TaktDtassetInvMb { Mb002 = name, Mb004 = attr }).ConfigureAwait(false);
            return (true, "ui.text.thematerialhasbeenmodified.message");
        }
        await _dtassetInvMbRepository.CreateAsync(new TaktDtassetInvMb { Mb001 = key, Mb002 = name, Mb004 = attr }).ConfigureAwait(false);
        return (true, "ui.text.thematerialhasbeenadded.message");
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
    private static Expression<Func<TaktDtassetInvMb, bool>> QueryExpression(TaktDtassetInvMbQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetInvMbQueryDto();
        var exp = Expressionable.Create<TaktDtassetInvMb>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.Mb001 != null && x.Mb001.Contains(keyword)) ||
                (x.Mb002 != null && x.Mb002.Contains(keyword)) ||
                (x.Mb004 != null && x.Mb004.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Mb002))
            exp = exp.And(x => x.Mb002 != null && x.Mb002.Contains(queryDto.Mb002.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Mb004))
            exp = exp.And(x => x.Mb004 != null && x.Mb004.Contains(queryDto.Mb004.Trim()));

        return exp.ToExpression();
    }
}