// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Enums
// 文件名称：TaktSerialReportDirection.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表方向：入库或出库。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 报表方向。
/// </summary>
/// <remarks>
/// In=0 入库，Out=1 出库。
/// </remarks>
public enum TaktSerialReportDirection
{
    /// <summary>
    /// 入库。
    /// </summary>
    In = 0,

    /// <summary>
    /// 出库。
    /// </summary>
    Out = 1
}
