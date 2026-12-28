// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Common
// 文件名称：TaktOperLogPayload.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志 JsonResult / ErrorMsg 构造。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Takt.Models.Security;

namespace Takt.Models.Common;

/// <summary>
/// 通用操作日志载荷构造。
/// </summary>
public static class TaktOperLogPayload
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        StringEscapeHandling = StringEscapeHandling.Default
    };

    /// <summary>
    /// 构造失败结果 JSON（消息）。
    /// </summary>
    public static string BuildFailure(string errorMessage)
        => SafeSerialize(new { error = TaktSecretSanitizer.Mask(errorMessage) });

    /// <summary>
    /// 构造失败结果 JSON（异常）。
    /// </summary>
    public static string BuildFailure(Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);
        return SafeSerialize(new
        {
            error = TaktSecretSanitizer.Mask(ex.Message),
            exceptionType = ex.GetType().FullName,
            detail = TaktSecretSanitizer.Mask(ex.ToString())
        });
    }

    /// <summary>
    /// 失败 ErrorMsg 字段：完整异常文本，已脱敏。
    /// </summary>
    public static string FormatErrorMsg(Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);
        return TaktSecretSanitizer.Mask(ex.ToString());
    }

    private static string SafeSerialize(object value)
    {
        try
        {
            return JsonConvert.SerializeObject(value, JsonOptions);
        }
        catch (Exception ex)
        {
            return JsonConvert.SerializeObject(new { serializeError = ex.Message }, JsonOptions);
        }
    }
}