// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktSerialProcessResult.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：入库/出库按日处理结果。不是实体传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 入库/出库按日处理结果。
/// </summary>
/// <remarks>
/// 仅用于处理页回传成功与提示，不对应库表。
/// </remarks>
public sealed class TaktSerialProcessResult
{
    /// <summary>
    /// 是否处理成功。
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// 结果说明。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 源表行数。
    /// </summary>
    public int SourceCount { get; init; } = 0;

    /// <summary>
    /// 展开后行数。
    /// </summary>
    public int ExpandedCount { get; init; } = 0;
}
