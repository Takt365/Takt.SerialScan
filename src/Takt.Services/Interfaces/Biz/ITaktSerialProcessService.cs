// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktSerialProcessService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：序号按日处理（入库/出库展开 + 汇总）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 序号处理：仅处理一天。
/// </summary>
public interface ITaktSerialProcessService
{
    /// <summary>
    /// 处理指定日期的入库展开与汇总。
    /// </summary>
    /// <param name="day">
    /// 处理日期。
    /// </param>
    /// <returns>
    /// 处理结果。
    /// </returns>
    TaktSerialProcessResult ProcessInDay(DateTime day);

    /// <summary>
    /// 处理指定日期的出库展开与汇总。
    /// </summary>
    /// <param name="day">
    /// 处理日期。
    /// </param>
    /// <returns>
    /// 处理结果。
    /// </returns>
    TaktSerialProcessResult ProcessOutDay(DateTime day);
}
