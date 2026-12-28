// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Wpf.Converters
// 文件名称：TaktBoolToVisibilityConverter.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：bool → Visibility 转换。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace Takt.Wpf.Converters;

/// <summary>
/// true → Visible，false → Collapsed。
/// </summary>
public sealed class TaktBoolToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// 将 bool 转为 Visibility。
    /// </summary>
    /// <param name="value">
    /// 绑定值。
    /// </param>
    /// <param name="targetType">
    /// 目标类型。
    /// </param>
    /// <param name="parameter">
    /// 为 Invert 时取反。
    /// </param>
    /// <param name="language">
    /// 语言。
    /// </param>
    /// <returns>
    /// Visible 或 Collapsed。
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var flag = value is true;
        if (parameter is string s && s.Equals("Invert", StringComparison.OrdinalIgnoreCase))
            flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 将 Visibility 转回 bool。
    /// </summary>
    /// <param name="value">
    /// 可见性。
    /// </param>
    /// <param name="targetType">
    /// 目标类型。
    /// </param>
    /// <param name="parameter">
    /// 转换参数。
    /// </param>
    /// <param name="language">
    /// 语言。
    /// </param>
    /// <returns>
    /// Visible 时为 true。
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => value is Visibility.Visible;
}
