// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetScannerOutService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：出库展开明细 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 出库展开明细 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetScannerOutDtos。
/// </remarks>
public sealed class TaktDtassetScannerOutService : ITaktDtassetScannerOutService
{
    private readonly ITaktRepository<TaktDtassetScannerOut> _dtassetScannerOutRepository;

    /// <summary>
    /// 构造出库展开明细 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktDtassetScannerOutService(ITaktRepository<TaktDtassetScannerOut> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dtassetScannerOutRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询出库展开明细。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetScannerOutDto>> GetDtassetScannerOutListAsync(TaktDtassetScannerOutQueryDto? query)
    {
        query ??= new TaktDtassetScannerOutQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetScannerOutRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetScannerOutDto>
        {
            Items = data.Adapt<List<TaktDtassetScannerOutDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条出库展开明细。
    /// </summary>
    /// <param name="outs004">
    /// 出库序号。
    /// </param>
    /// <param name="outs006">
    /// 展开后的中间序号。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetScannerOutDto?> GetDtassetScannerOutByIdAsync(string outs004, string outs006)
    {
        var entity = await _dtassetScannerOutRepository.FirstAsync(x => x.Outs004 == outs004 && x.Outs006 == outs006).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetScannerOutDto>();
    }

    /// <summary>
    /// 新增出库展开明细。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktDtassetScannerOutDto> CreateDtassetScannerOutAsync(TaktDtassetScannerOutCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktDtassetScannerOut>();
        entity = await _dtassetScannerOutRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktDtassetScannerOutDto>();
    }

    /// <summary>
    /// 更新出库展开明细。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktDtassetScannerOutDto> UpdateDtassetScannerOutAsync(TaktDtassetScannerOutUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var originalOuts004 = TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalOuts004) ? dto.Outs004 : dto.OriginalOuts004;
        var originalOuts006 = TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalOuts006) ? dto.Outs006 : dto.OriginalOuts006;
        var entity = await _dtassetScannerOutRepository.FirstAsync(x => x.Outs004 == originalOuts004 && x.Outs006 == originalOuts006).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        dto.Adapt(entity);
        await _dtassetScannerOutRepository.DeletePhysicallyAsync(x => x.Outs004 == originalOuts004 && x.Outs006 == originalOuts006).ConfigureAwait(false);
        entity = await _dtassetScannerOutRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktDtassetScannerOutDto>();
    }

    /// <summary>
    /// 删除出库展开明细。
    /// </summary>
    /// <param name="outs004">
    /// 出库序号。
    /// </param>
    /// <param name="outs006">
    /// 展开后的中间序号。
    /// </param>
    public async Task DeleteDtassetScannerOutAsync(string outs004, string outs006)
    {
        await _dtassetScannerOutRepository.DeleteAsync(x => x.Outs004 == outs004 && x.Outs006 == outs006).ConfigureAwait(false);
    }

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
    public Task<(string fileName, byte[] content)> GetDtassetScannerOutTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetScannerOutImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportDtassetScannerOutAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetScannerOutImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetScannerOutRepository.CreateAsync(row.Adapt<TaktDtassetScannerOut>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetScannerOutAsync(TaktDtassetScannerOutQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetScannerOutRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetScannerOutExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktDtassetScannerOut, bool>> QueryExpression(TaktDtassetScannerOutQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetScannerOutQueryDto();
        var exp = Expressionable.Create<TaktDtassetScannerOut>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.Outs001 != null && x.Outs001.Contains(keyword)) ||
                (x.Outs002 != null && x.Outs002.Contains(keyword)) ||
                (x.Outs003 != null && x.Outs003.Contains(keyword)) ||
                (x.Outs004 != null && x.Outs004.Contains(keyword)) ||
                (x.Outs005 != null && x.Outs005.Contains(keyword)) ||
                (x.Outs006 != null && x.Outs006.Contains(keyword)) ||
                (x.Outs007 != null && x.Outs007.Contains(keyword)) ||
                (x.OutSysUid != null && x.OutSysUid.Contains(keyword)) ||
                (x.OutHostName != null && x.OutHostName.Contains(keyword)) ||
                (x.OutHostIp != null && x.OutHostIp.Contains(keyword)) ||
                (x.OutHostMac != null && x.OutHostMac.Contains(keyword)) ||
                (x.OutUser != null && x.OutUser.Contains(keyword)) ||
                (x.OutDateTime != null && x.OutDateTime.Contains(keyword)) ||
                (x.StudfChar1 != null && x.StudfChar1.Contains(keyword)) ||
                (x.StudfChar2 != null && x.StudfChar2.Contains(keyword)) ||
                (x.StudfChar3 != null && x.StudfChar3.Contains(keyword)) ||
                (x.StudfChar4 != null && x.StudfChar4.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Outs001Start))
            exp = exp.And(x => x.Outs001 != null && string.Compare(x.Outs001, queryDto.Outs001Start.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.Outs001End))
            exp = exp.And(x => x.Outs001 != null && string.Compare(x.Outs001, queryDto.Outs001End.Trim()) <= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.Outs002))
            exp = exp.And(x => x.Outs002 != null && x.Outs002.Contains(queryDto.Outs002.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Outs003))
            exp = exp.And(x => x.Outs003 != null && x.Outs003.Contains(queryDto.Outs003.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Outs004))
            exp = exp.And(x => x.Outs004 != null && x.Outs004.Contains(queryDto.Outs004.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Outs005))
            exp = exp.And(x => x.Outs005 != null && x.Outs005.Contains(queryDto.Outs005.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Outs006))
            exp = exp.And(x => x.Outs006 != null && x.Outs006.Contains(queryDto.Outs006.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Outs007))
            exp = exp.And(x => x.Outs007 != null && x.Outs007.Contains(queryDto.Outs007.Trim()));

        if (queryDto.Outs008 is not null)
            exp = exp.And(x => x.Outs008 == queryDto.Outs008.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.OutSysUid))
            exp = exp.And(x => x.OutSysUid != null && x.OutSysUid.Contains(queryDto.OutSysUid.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutHostName))
            exp = exp.And(x => x.OutHostName != null && x.OutHostName.Contains(queryDto.OutHostName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutHostIp))
            exp = exp.And(x => x.OutHostIp != null && x.OutHostIp.Contains(queryDto.OutHostIp.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutHostMac))
            exp = exp.And(x => x.OutHostMac != null && x.OutHostMac.Contains(queryDto.OutHostMac.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutUser))
            exp = exp.And(x => x.OutUser != null && x.OutUser.Contains(queryDto.OutUser.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutDateTimeStart))
            exp = exp.And(x => x.OutDateTime != null && string.Compare(x.OutDateTime, queryDto.OutDateTimeStart.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.OutDateTimeEnd))
            exp = exp.And(x => x.OutDateTime != null && string.Compare(x.OutDateTime, queryDto.OutDateTimeEnd.Trim()) <= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.StudfChar1))
            exp = exp.And(x => x.StudfChar1 != null && x.StudfChar1.Contains(queryDto.StudfChar1.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.StudfChar2))
            exp = exp.And(x => x.StudfChar2 != null && x.StudfChar2.Contains(queryDto.StudfChar2.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.StudfChar3))
            exp = exp.And(x => x.StudfChar3 != null && x.StudfChar3.Contains(queryDto.StudfChar3.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.StudfChar4))
            exp = exp.And(x => x.StudfChar4 != null && x.StudfChar4.Contains(queryDto.StudfChar4.Trim()));

        if (queryDto.StudfInt1 is not null)
            exp = exp.And(x => x.StudfInt1 == queryDto.StudfInt1.Value);

        if (queryDto.StudfInt2 is not null)
            exp = exp.And(x => x.StudfInt2 == queryDto.StudfInt2.Value);

        if (queryDto.StudfInt3 is not null)
            exp = exp.And(x => x.StudfInt3 == queryDto.StudfInt3.Value);

        if (queryDto.StudfInt4 is not null)
            exp = exp.And(x => x.StudfInt4 == queryDto.StudfInt4.Value);

        return exp.ToExpression();
    }
}