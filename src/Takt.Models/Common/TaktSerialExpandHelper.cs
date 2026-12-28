// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktSerialExpandHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：将扫描条码按数量展开为明细序号段（对齐 LeanSerial fmProcess）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 条码展开工具。
/// </summary>
public static class TaktSerialExpandHelper
{
    /// <summary>
    /// 展开条码中间序号段（写入 IN004 / OUTS006 的值列表）。
    /// </summary>
    public static IReadOnlyList<string> ExpandMiddleParts(string serial)
    {
        var sn = TaktStringHelper.TrimAll(serial);
        if (sn.Length < TaktSerialQtyParser.MinSerialLength)
            return [];

        var fs = sn.Length;
        var tail2 = int.Parse(TaktStringHelper.Right(sn, 2), CultureInfo.InvariantCulture);
        var qtyLen = tail2 == 0 ? 3 : 2;
        var qty = int.Parse(TaktStringHelper.Right(sn, qtyLen), CultureInfo.InvariantCulture);
        if (qty <= 0)
            return [];

        var mid = TaktStringHelper.Mid(sn, 10, fs - 10 - qtyLen);
        var list = new List<string>(qty);
        if (TaktStringHelper.IsDigits(mid))
        {
            var start = int.Parse(mid, CultureInfo.InvariantCulture);
            for (var i = 0; i < qty; i++)
                list.Add(TaktStringHelper.PadDigits(start + i, 7));

            return list;
        }

        var lastLetter = mid.Last(c => (c is >= 'a' and <= 'z') || (c is >= 'A' and <= 'Z'));
        var index = mid.LastIndexOf(lastLetter) + 1;
        var prefix = TaktStringHelper.Left(mid, index);
        var numText = TaktStringHelper.Mid(mid, index, mid.Length - index);
        var startNum = long.Parse(numText, CultureInfo.InvariantCulture);
        var width = numText.Length;
        for (var i = 0; i < qty; i++)
            list.Add(prefix + TaktStringHelper.PadDigits(startNum + i, width));

        return list;
    }
}
