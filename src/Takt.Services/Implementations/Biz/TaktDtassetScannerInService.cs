// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetScannerInService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：入库展开明细 服务实现。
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
/// 入库展开明细 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetScannerInDtos。
/// </remarks>
public sealed class TaktDtassetScannerInService : ITaktDtassetScannerInService
{
    private readonly ITaktRepository<TaktDtassetScannerIn> _dtassetScannerInRepository;

    /// <summary>
    /// 构造入库展开明细 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktDtassetScannerInService(ITaktRepository<TaktDtassetScannerIn> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dtassetScannerInRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询入库展开明细。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetScannerInDto>> GetDtassetScannerInListAsync(TaktDtassetScannerInQueryDto? query)
    {
        query ??= new TaktDtassetScannerInQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetScannerInRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetScannerInDto>
        {
            Items = data.Adapt<List<TaktDtassetScannerInDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条入库展开明细。
    /// </summary>
    /// <param name="in002">
    /// 入库序号。
    /// </param>
    /// <param name="in004">
    /// 展开后的中间序号。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetScannerInDto?> GetDtassetScannerInByIdAsync(string in002, string in004)
    {
        var entity = await _dtassetScannerInRepository.FirstAsync(x => x.In002 == in002 && x.In004 == in004).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetScannerInDto>();
    }

    /// <summary>
    /// 新增入库展开明细。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktDtassetScannerInDto> CreateDtassetScannerInAsync(TaktDtassetScannerInCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktDtassetScannerIn>();
        entity = await _dtassetScannerInRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktDtassetScannerInDto>();
    }

    /// <summary>
    /// 更新入库展开明细。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktDtassetScannerInDto> UpdateDtassetScannerInAsync(TaktDtassetScannerInUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var originalIn002 = TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalIn002) ? dto.In002 : dto.OriginalIn002;
        var originalIn004 = TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalIn004) ? dto.In004 : dto.OriginalIn004;
        var entity = await _dtassetScannerInRepository.FirstAsync(x => x.In002 == originalIn002 && x.In004 == originalIn004).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        dto.Adapt(entity);
        await _dtassetScannerInRepository.DeletePhysicallyAsync(x => x.In002 == originalIn002 && x.In004 == originalIn004).ConfigureAwait(false);
        entity = await _dtassetScannerInRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktDtassetScannerInDto>();
    }

    /// <summary>
    /// 删除入库展开明细。
    /// </summary>
    /// <param name="in002">
    /// 入库序号。
    /// </param>
    /// <param name="in004">
    /// 展开后的中间序号。
    /// </param>
    public async Task DeleteDtassetScannerInAsync(string in002, string in004)
    {
        await _dtassetScannerInRepository.DeleteAsync(x => x.In002 == in002 && x.In004 == in004).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetDtassetScannerInTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetScannerInImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportDtassetScannerInAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetScannerInImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetScannerInRepository.CreateAsync(row.Adapt<TaktDtassetScannerIn>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetScannerInAsync(TaktDtassetScannerInQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetScannerInRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetScannerInExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktDtassetScannerIn, bool>> QueryExpression(TaktDtassetScannerInQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetScannerInQueryDto();
        var exp = Expressionable.Create<TaktDtassetScannerIn>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.In001 != null && x.In001.Contains(keyword)) ||
                (x.In002 != null && x.In002.Contains(keyword)) ||
                (x.In003 != null && x.In003.Contains(keyword)) ||
                (x.In004 != null && x.In004.Contains(keyword)) ||
                (x.In005 != null && x.In005.Contains(keyword)) ||
                (x.InSysUid != null && x.InSysUid.Contains(keyword)) ||
                (x.InHostName != null && x.InHostName.Contains(keyword)) ||
                (x.InHostIp != null && x.InHostIp.Contains(keyword)) ||
                (x.InHostMac != null && x.InHostMac.Contains(keyword)) ||
                (x.InUser != null && x.InUser.Contains(keyword)) ||
                (x.InDateTime != null && x.InDateTime.Contains(keyword)) ||
                (x.StudfChar1 != null && x.StudfChar1.Contains(keyword)) ||
                (x.StudfChar2 != null && x.StudfChar2.Contains(keyword)) ||
                (x.StudfChar3 != null && x.StudfChar3.Contains(keyword)) ||
                (x.StudfChar4 != null && x.StudfChar4.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.In001Start))
            exp = exp.And(x => x.In001 != null && string.Compare(x.In001, queryDto.In001Start.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.In001End))
            exp = exp.And(x => x.In001 != null && string.Compare(x.In001, queryDto.In001End.Trim()) <= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.In002))
            exp = exp.And(x => x.In002 != null && x.In002.Contains(queryDto.In002.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.In003))
            exp = exp.And(x => x.In003 != null && x.In003.Contains(queryDto.In003.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.In004))
            exp = exp.And(x => x.In004 != null && x.In004.Contains(queryDto.In004.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.In005))
            exp = exp.And(x => x.In005 != null && x.In005.Contains(queryDto.In005.Trim()));

        if (queryDto.In006 is not null)
            exp = exp.And(x => x.In006 == queryDto.In006.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.InSysUid))
            exp = exp.And(x => x.InSysUid != null && x.InSysUid.Contains(queryDto.InSysUid.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.InHostName))
            exp = exp.And(x => x.InHostName != null && x.InHostName.Contains(queryDto.InHostName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.InHostIp))
            exp = exp.And(x => x.InHostIp != null && x.InHostIp.Contains(queryDto.InHostIp.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.InHostMac))
            exp = exp.And(x => x.InHostMac != null && x.InHostMac.Contains(queryDto.InHostMac.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.InUser))
            exp = exp.And(x => x.InUser != null && x.InUser.Contains(queryDto.InUser.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.InDateTimeStart))
            exp = exp.And(x => x.InDateTime != null && string.Compare(x.InDateTime, queryDto.InDateTimeStart.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.InDateTimeEnd))
            exp = exp.And(x => x.InDateTime != null && string.Compare(x.InDateTime, queryDto.InDateTimeEnd.Trim()) <= 0);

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