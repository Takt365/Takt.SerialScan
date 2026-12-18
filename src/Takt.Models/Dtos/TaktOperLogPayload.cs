// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Dtos
// 文件名称：TaktOperLogPayload.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志 JsonResult / ErrorMsg 构造。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.Encodings.Web;
using System.Text.Json;
using Takt.Models.Security;

namespace Takt.Models.Dtos;

/// <summary>
/// 通用操作日志载荷构造。
/// </summary>
public static class TaktOperLogPayload
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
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
            return JsonSerializer.Serialize(value, JsonOptions);
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { serializeError = ex.Message }, JsonOptions);
        }
    }
}