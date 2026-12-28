// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Enums
// 文件名称：TaktMasterTab.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：基础数据页签：物料、仕向、运输方式。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 基础数据页签。
/// </summary>
/// <remarks>
/// 取值与界面 TabView 顺序一致：0=物料信息，1=仕向信息，2=运输方式。
/// </remarks>
public enum TaktMasterTab
{
    /// <summary>
    /// 物料信息，对应 DTASSET_INVMB。
    /// </summary>
    Material = 0,

    /// <summary>
    /// 仕向信息，对应 DTASSET_INVXB。
    /// </summary>
    Model = 1,

    /// <summary>
    /// 运输方式，对应 DTASSET_INVLB。
    /// </summary>
    Destination = 2
}
