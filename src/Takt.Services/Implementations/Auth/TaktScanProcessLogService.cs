// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktScanProcessLogService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：处理日志 服务实现。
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

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 处理日志 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktScanProcessLogDtos。
/// </remarks>
public sealed class TaktScanProcessLogService : ITaktScanProcessLogService
{
    private readonly ITaktRepository<TaktScanProcessLog> _scanProcessLogRepository;

    /// <summary>
    /// 构造处理日志 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktScanProcessLogService(ITaktRepository<TaktScanProcessLog> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _scanProcessLogRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询处理日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktScanProcessLogDto>> GetScanProcessLogListAsync(TaktScanProcessLogQueryDto? query)
    {
        query ??= new TaktScanProcessLogQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _scanProcessLogRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktScanProcessLogDto>
        {
            Items = data.Adapt<List<TaktScanProcessLogDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条处理日志。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktScanProcessLogDto?> GetScanProcessLogByIdAsync(long id)
    {
        var entity = await _scanProcessLogRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktScanProcessLogDto>();
    }

    /// <summary>
    /// 新增处理日志。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktScanProcessLogDto> CreateScanProcessLogAsync(TaktScanProcessLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktScanProcessLog>();
        entity = await _scanProcessLogRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktScanProcessLogDto>();
    }

    /// <summary>
    /// 更新处理日志。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktScanProcessLogDto> UpdateScanProcessLogAsync(TaktScanProcessLogUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _scanProcessLogRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _scanProcessLogRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktScanProcessLogDto>();
    }

    /// <summary>
    /// 删除处理日志。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteScanProcessLogAsync(long id)
    {
        await _scanProcessLogRepository.DeleteAsync(id).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetScanProcessLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktScanProcessLogImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportScanProcessLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktScanProcessLogImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _scanProcessLogRepository.CreateAsync(row.Adapt<TaktScanProcessLog>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportScanProcessLogAsync(TaktScanProcessLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _scanProcessLogRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktScanProcessLogExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktScanProcessLog, bool>> QueryExpression(TaktScanProcessLogQueryDto? queryDto)
    {
        queryDto ??= new TaktScanProcessLogQueryDto();
        var exp = Expressionable.Create<TaktScanProcessLog>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.ScanDirection != null && x.ScanDirection.Contains(keyword)) ||
                (x.ErrorCode != null && x.ErrorCode.Contains(keyword)) ||
                (x.SerialNo != null && x.SerialNo.Contains(keyword)) ||
                (x.ErrorMsg != null && x.ErrorMsg.Contains(keyword)) ||
                (x.UnlockMailTo != null && x.UnlockMailTo.Contains(keyword)) ||
                (x.UnlockMailStatus != null && x.UnlockMailStatus.Contains(keyword)) ||
                (x.SmtpPasswordLoadStatus != null && x.SmtpPasswordLoadStatus.Contains(keyword)) ||
                (x.MachineName != null && x.MachineName.Contains(keyword)) ||
                (x.SystemInfo != null && x.SystemInfo.Contains(keyword)) ||
                (x.OsUiCulture != null && x.OsUiCulture.Contains(keyword)) ||
                (x.CpuId != null && x.CpuId.Contains(keyword)) ||
                (x.MacAddr != null && x.MacAddr.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ScanDirection))
            exp = exp.And(x => x.ScanDirection != null && x.ScanDirection.Contains(queryDto.ScanDirection.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.ErrorCode))
            exp = exp.And(x => x.ErrorCode != null && x.ErrorCode.Contains(queryDto.ErrorCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SerialNo))
            exp = exp.And(x => x.SerialNo != null && x.SerialNo.Contains(queryDto.SerialNo.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.ErrorMsg))
            exp = exp.And(x => x.ErrorMsg != null && x.ErrorMsg.Contains(queryDto.ErrorMsg.Trim()));

        if (queryDto.UnlockExpireAtStart is not null)
            exp = exp.And(x => x.UnlockExpireAt >= queryDto.UnlockExpireAtStart.Value);

        if (queryDto.UnlockExpireAtEnd is not null)
        {
            var unlockExpireAtEnd = queryDto.UnlockExpireAtEnd.Value;
            if (unlockExpireAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var unlockExpireAtNext = unlockExpireAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UnlockExpireAt < unlockExpireAtNext);
            }
            else
            {
                exp = exp.And(x => x.UnlockExpireAt <= unlockExpireAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UnlockMailTo))
            exp = exp.And(x => x.UnlockMailTo != null && x.UnlockMailTo.Contains(queryDto.UnlockMailTo.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.UnlockMailStatus))
            exp = exp.And(x => x.UnlockMailStatus != null && x.UnlockMailStatus.Contains(queryDto.UnlockMailStatus.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SmtpPasswordLoadStatus))
            exp = exp.And(x => x.SmtpPasswordLoadStatus != null && x.SmtpPasswordLoadStatus.Contains(queryDto.SmtpPasswordLoadStatus.Trim()));

        if (queryDto.UnlockUsedAtStart is not null)
            exp = exp.And(x => x.UnlockUsedAt >= queryDto.UnlockUsedAtStart.Value);

        if (queryDto.UnlockUsedAtEnd is not null)
        {
            var unlockUsedAtEnd = queryDto.UnlockUsedAtEnd.Value;
            if (unlockUsedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var unlockUsedAtNext = unlockUsedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UnlockUsedAt < unlockUsedAtNext);
            }
            else
            {
                exp = exp.And(x => x.UnlockUsedAt <= unlockUsedAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.MachineName))
            exp = exp.And(x => x.MachineName != null && x.MachineName.Contains(queryDto.MachineName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SystemInfo))
            exp = exp.And(x => x.SystemInfo != null && x.SystemInfo.Contains(queryDto.SystemInfo.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.OsUiCulture))
            exp = exp.And(x => x.OsUiCulture != null && x.OsUiCulture.Contains(queryDto.OsUiCulture.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CpuId))
            exp = exp.And(x => x.CpuId != null && x.CpuId.Contains(queryDto.CpuId.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MacAddr))
            exp = exp.And(x => x.MacAddr != null && x.MacAddr.Contains(queryDto.MacAddr.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(queryDto.CreatedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedIpAddr))
            exp = exp.And(x => x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(queryDto.CreatedIpAddr.Trim()));

        if (queryDto.CreatedAtStart is not null)
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart.Value);

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtNext = createdAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedBy))
            exp = exp.And(x => x.UpdatedBy != null && x.UpdatedBy.Contains(queryDto.UpdatedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedIpAddr))
            exp = exp.And(x => x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(queryDto.UpdatedIpAddr.Trim()));

        if (queryDto.UpdatedAtStart is not null)
            exp = exp.And(x => x.UpdatedAt >= queryDto.UpdatedAtStart.Value);

        if (queryDto.UpdatedAtEnd is not null)
        {
            var updatedAtEnd = queryDto.UpdatedAtEnd.Value;
            if (updatedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var updatedAtNext = updatedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UpdatedAt < updatedAtNext);
            }
            else
            {
                exp = exp.And(x => x.UpdatedAt <= updatedAtEnd);
            }
        }

        if (queryDto.IsDeleted is not null)
            exp = exp.And(x => x.IsDeleted == queryDto.IsDeleted.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedBy))
            exp = exp.And(x => x.DeletedBy != null && x.DeletedBy.Contains(queryDto.DeletedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedIpAddr))
            exp = exp.And(x => x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(queryDto.DeletedIpAddr.Trim()));

        if (queryDto.DeletedAtStart is not null)
            exp = exp.And(x => x.DeletedAt >= queryDto.DeletedAtStart.Value);

        if (queryDto.DeletedAtEnd is not null)
        {
            var deletedAtEnd = queryDto.DeletedAtEnd.Value;
            if (deletedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var deletedAtNext = deletedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.DeletedAt < deletedAtNext);
            }
            else
            {
                exp = exp.And(x => x.DeletedAt <= deletedAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        return exp.ToExpression();
    }
}