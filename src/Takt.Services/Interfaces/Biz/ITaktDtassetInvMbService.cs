// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktDtassetInvMbService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：物料数据 服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 物料数据 服务。
/// </summary>
/// <remarks>
/// 对应 TaktDtassetInvMbDtos。查询、新增、更新、导入、导出均使用该文件中的传输对象。
/// </remarks>
public interface ITaktDtassetInvMbService
{
    /// <summary>
    /// 分页查询物料数据。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktDtassetInvMbDto>> GetDtassetInvMbListAsync(TaktDtassetInvMbQueryDto? query);

    /// <summary>
    /// 读取一条物料数据。
    /// </summary>
    /// <param name="mb001">
    /// 主键 Mb001。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktDtassetInvMbDto?> GetDtassetInvMbByIdAsync(string mb001);

    /// <summary>
    /// 新增物料数据。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktDtassetInvMbDto> CreateDtassetInvMbAsync(TaktDtassetInvMbCreateDto dto);

    /// <summary>
    /// 更新物料数据。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktDtassetInvMbDto> UpdateDtassetInvMbAsync(TaktDtassetInvMbUpdateDto dto);

    /// <summary>
    /// 删除物料数据。
    /// </summary>
    /// <param name="mb001">
    /// 主键 Mb001。
    /// </param>
    Task DeleteDtassetInvMbAsync(string mb001);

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
    Task<(string fileName, byte[] content)> GetDtassetInvMbTemplateAsync(string? sheetName = null, string? fileName = null);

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
    Task<(int success, int fail, List<string> errors)> ImportDtassetInvMbAsync(Stream fileStream, string? sheetName = null);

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
    Task<(string fileName, byte[] fileContent)> ExportDtassetInvMbAsync(TaktDtassetInvMbQueryDto? query = null, string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 按业务表头导出 Excel 文件。
    /// </summary>
    /// <param name="filePath">
    /// 目标 xlsx 路径。
    /// </param>
    /// <param name="rows">
    /// 导出行。
    /// </param>
    /// <param name="localize">
    /// 表头翻译。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task ExportDtassetInvMbExcelAsync(string filePath, IReadOnlyList<TaktDtassetInvMbDto> rows, Func<string, string>? localize = null);

    /// <summary>
    /// 按业务表头导入 Excel 文件。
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
    Task<(bool Success, string Message)> ImportDtassetInvMbExcelAsync(string filePath, Func<string, string>? localize = null);
}