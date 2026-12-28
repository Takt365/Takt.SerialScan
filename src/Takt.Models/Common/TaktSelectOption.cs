// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktSelectOption.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用下拉选项，支持扁平列表与树结构。不是实体传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 通用下拉选项。
/// </summary>
/// <remarks>
/// Label 为标签，Value 为值。
/// ExtraLabel 为扩展标签，ExtraValue 为扩展值。
/// Value、ExtraValue、ParentValue 类型为 object。
/// Value 同时作为树节点键。
/// ParentValue 为父节点值，空表示根节点。
/// Children 为子节点，空表示叶子。
/// IsPlaceholder 为 true 时该项不可提交。
/// </remarks>
public sealed class TaktSelectOption
{
    /// <summary>
    /// 标签。
    /// </summary>
    /// <remarks>
    /// 界面显示文本。
    /// </remarks>
    public string Label { get; init; } = string.Empty;

    /// <summary>
    /// 值。
    /// </summary>
    /// <remarks>
    /// 写入值，类型为 object。同时作为树节点键，对应树表 KeyMember。
    /// </remarks>
    public object? Value { get; init; }

    /// <summary>
    /// 扩展标签。
    /// </summary>
    public string ExtraLabel { get; init; } = string.Empty;

    /// <summary>
    /// 扩展值。
    /// </summary>
    /// <remarks>
    /// 类型为 object。
    /// </remarks>
    public object? ExtraValue { get; init; }

    /// <summary>
    /// 父节点值。
    /// </summary>
    /// <remarks>
    /// 类型为 object。空表示根节点。对应树表 ParentKeyMember。
    /// </remarks>
    public object? ParentValue { get; init; }

    /// <summary>
    /// 是否为占位提示项。
    /// </summary>
    /// <remarks>
    /// true 时不可提交。
    /// </remarks>
    public bool IsPlaceholder { get; init; }

    /// <summary>
    /// 子节点。
    /// </summary>
    /// <remarks>
    /// 空集合表示叶子节点。
    /// </remarks>
    public IReadOnlyList<TaktSelectOption> Children { get; init; } = [];
}
