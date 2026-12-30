// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktDtassetScannerAllService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描出入库主表 服务实现。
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
/// 扫描出入库主表 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetScannerAllDtos。
/// </remarks>
public sealed class TaktDtassetScannerAllService : ITaktDtassetScannerAllService
{
    private readonly ITaktRepository<TaktDtassetScannerAll> _dtassetScannerAllRepository;

    /// <summary>
    /// 构造扫描出入库主表 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktDtassetScannerAllService(ITaktRepository<TaktDtassetScannerAll> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dtassetScannerAllRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询扫描出入库主表。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDtassetScannerAllDto>> GetDtassetScannerAllListAsync(TaktDtassetScannerAllQueryDto? query)
    {
        query ??= new TaktDtassetScannerAllQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _dtassetScannerAllRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDtassetScannerAllDto>
        {
            Items = data.Adapt<List<TaktDtassetScannerAllDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条扫描出入库主表。
    /// </summary>
    /// <param name="inSerial">
    /// 主键 InSerial。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDtassetScannerAllDto?> GetDtassetScannerAllByIdAsync(string inSerial)
    {
        var entity = await _dtassetScannerAllRepository.GetByIdAsync(inSerial).ConfigureAwait(false);
        return entity?.Adapt<TaktDtassetScannerAllDto>();
    }

    /// <summary>
    /// 新增扫描出入库主表。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktDtassetScannerAllDto> CreateDtassetScannerAllAsync(TaktDtassetScannerAllCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktDtassetScannerAll>();
        entity = await _dtassetScannerAllRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktDtassetScannerAllDto>();
    }

    /// <summary>
    /// 更新扫描出入库主表。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktDtassetScannerAllDto> UpdateDtassetScannerAllAsync(TaktDtassetScannerAllUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var original = TaktStringHelper.IsNullOrWhiteSpace(dto.OriginalInSerial) ? dto.InSerial : dto.OriginalInSerial;
        var entity = await _dtassetScannerAllRepository.GetByIdAsync(original).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        dto.Adapt(entity);
        if (!string.Equals(original, entity.InSerial, StringComparison.Ordinal))
        {
            await _dtassetScannerAllRepository.DeletePhysicallyAsync(x => x.InSerial == original).ConfigureAwait(false);
            entity = await _dtassetScannerAllRepository.CreateAsync(entity).ConfigureAwait(false);
        }
        else
        {
            await _dtassetScannerAllRepository.UpdateAsync(entity).ConfigureAwait(false);
        }

        return entity.Adapt<TaktDtassetScannerAllDto>();
    }

    /// <summary>
    /// 删除扫描出入库主表。
    /// </summary>
    /// <param name="inSerial">
    /// 主键 InSerial。
    /// </param>
    public async Task DeleteDtassetScannerAllAsync(string inSerial)
    {
        await _dtassetScannerAllRepository.DeleteAsync(inSerial).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetDtassetScannerAllTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktDtassetScannerAllImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportDtassetScannerAllAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktDtassetScannerAllImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _dtassetScannerAllRepository.CreateAsync(row.Adapt<TaktDtassetScannerAll>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportDtassetScannerAllAsync(TaktDtassetScannerAllQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _dtassetScannerAllRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktDtassetScannerAllExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktDtassetScannerAll, bool>> QueryExpression(TaktDtassetScannerAllQueryDto? queryDto)
    {
        queryDto ??= new TaktDtassetScannerAllQueryDto();
        var exp = Expressionable.Create<TaktDtassetScannerAll>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.InSerial != null && x.InSerial.Contains(keyword)) ||
                (x.InDate != null && x.InDate.Contains(keyword)) ||
                (x.OutInvoice != null && x.OutInvoice.Contains(keyword)) ||
                (x.OutDesc != null && x.OutDesc.Contains(keyword)) ||
                (x.OutSerial != null && x.OutSerial.Contains(keyword)) ||
                (x.OutDate != null && x.OutDate.Contains(keyword)) ||
                (x.Ogion != null && x.Ogion.Contains(keyword)) ||
                (x.InSysUid != null && x.InSysUid.Contains(keyword)) ||
                (x.InHostName != null && x.InHostName.Contains(keyword)) ||
                (x.InHostIp != null && x.InHostIp.Contains(keyword)) ||
                (x.InHostMac != null && x.InHostMac.Contains(keyword)) ||
                (x.InUser != null && x.InUser.Contains(keyword)) ||
                (x.InDateTime != null && x.InDateTime.Contains(keyword)) ||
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

        if (!string.IsNullOrWhiteSpace(queryDto.InDateStart))
            exp = exp.And(x => x.InDate != null && string.Compare(x.InDate, queryDto.InDateStart.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.InDateEnd))
            exp = exp.And(x => x.InDate != null && string.Compare(x.InDate, queryDto.InDateEnd.Trim()) <= 0);

        if (queryDto.InQty is not null)
            exp = exp.And(x => x.InQty == queryDto.InQty.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.OutInvoice))
            exp = exp.And(x => x.OutInvoice != null && x.OutInvoice.Contains(queryDto.OutInvoice.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutDesc))
            exp = exp.And(x => x.OutDesc != null && x.OutDesc.Contains(queryDto.OutDesc.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutSerial))
            exp = exp.And(x => x.OutSerial != null && x.OutSerial.Contains(queryDto.OutSerial.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OutDateStart))
            exp = exp.And(x => x.OutDate != null && string.Compare(x.OutDate, queryDto.OutDateStart.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.OutDateEnd))
            exp = exp.And(x => x.OutDate != null && string.Compare(x.OutDate, queryDto.OutDateEnd.Trim()) <= 0);

        if (queryDto.OutQty is not null)
            exp = exp.And(x => x.OutQty == queryDto.OutQty.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.Ogion))
            exp = exp.And(x => x.Ogion != null && x.Ogion.Contains(queryDto.Ogion.Trim()));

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