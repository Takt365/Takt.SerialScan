// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktSerialQtyParser.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：从条码末位解析入库/出库数量（对齐 LeanSerial：末 2 位为 0 则取末 3 位）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 条码数量与清洗工具。
/// </summary>
/// <remarks>
/// 品号取条码前 10 位；数量取条码末位。清洗后仅保留字母数字与下划线。
/// </remarks>
public static class TaktSerialQtyParser
{
    /// <summary>
    /// 条码最短有效长度（与 LeanSerial 一致）。
    /// </summary>
    /// <remarks>
    /// 取值：19。
    /// </remarks>
    public const int MinSerialLength = 19;

    /// <summary>
    /// 解锁密码有效分钟数。
    /// </summary>
    /// <remarks>
    /// 取值：5。
    /// </remarks>
    public const int UnlockExpireMinutes = 5;

    /// <summary>
    /// 清洗条码：转半角，仅保留 \w，并转大写。
    /// </summary>
    /// <param name="raw">
    /// 原始输入。
    /// </param>
    /// <returns>
    /// 清洗后的条码；空输入返回空串。
    /// </returns>
    public static string Normalize(string? raw)
        => TaktStringHelper.NormalizeScan(raw);

    /// <summary>
    /// 从条码截取品号。
    /// </summary>
    /// <remarks>
    /// 品号为去空白后的前 10 位。空值返回空串；不足 10 位返回原文。
    /// </remarks>
    /// <param name="serial">
    /// 原始条码。
    /// </param>
    /// <returns>
    /// 品号。
    /// </returns>
    public static string ResolvePartNo(string? serial)
    {
        return TaktStringHelper.Left(TaktStringHelper.TrimAll(serial), 10);
    }

    /// <summary>
    /// 解析数量：末 2 位为 0 取末 3 位，否则取末 2 位。
    /// </summary>
    /// <param name="serial">
    /// 已清洗条码。
    /// </param>
    /// <param name="qty">
    /// 解析出的数量。
    /// </param>
    /// <returns>
    /// 解析成功为 true。
    /// </returns>
    public static bool TryParseQty(string serial, out int qty)
    {
        qty = 0;
        if (TaktStringHelper.IsNullOrWhiteSpace(serial) || serial.Length < 3)
            return false;

        try
        {
            var tail2 = TaktStringHelper.Right(serial, 2);
            var qtyText = int.Parse(tail2) == 0
                ? TaktStringHelper.Right(serial, 3)
                : tail2;
            return int.TryParse(qtyText, out qty);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 从仕向展示名截取写入 OGION 的值（对齐 LeanSerial：Trim 后去掉末 3 字符）。
    /// </summary>
    /// <param name="originDisplay">
    /// 仕向展示名。
    /// </param>
    /// <returns>
    /// 写入 OGION 的值。
    /// </returns>
    public static string ToOgionValue(string? originDisplay)
    {
        return TaktStringHelper.TrimEndLength(TaktStringHelper.TrimAll(originDisplay), 3);
    }
}
