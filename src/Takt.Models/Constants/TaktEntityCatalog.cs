// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEntityCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：实体表、字段与字典四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 实体翻译种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
        new("en-US", "entity.table.takt_wpf_serialscan_loginlog", "Login log table", "Entity", "TaktScanLoginLog"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_loginlog", "ログインログテーブル", "Entity", "TaktScanLoginLog"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_loginlog", "登录日志表", "Entity", "TaktScanLoginLog"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_loginlog", "登入日誌表", "Entity", "TaktScanLoginLog"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.usercode", "Login user", "Entity", "TaktScanLoginLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.usercode", "ログインユーザー", "Entity", "TaktScanLoginLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.usercode", "登录用户", "Entity", "TaktScanLoginLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.usercode", "登入用戶", "Entity", "TaktScanLoginLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.systemuser", "System user", "Entity", "TaktScanLoginLog.SystemUser"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.systemuser", "システムユーザー", "Entity", "TaktScanLoginLog.SystemUser"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.systemuser", "系统用户", "Entity", "TaktScanLoginLog.SystemUser"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.systemuser", "系統用戶", "Entity", "TaktScanLoginLog.SystemUser"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.logintype", "Login type", "Entity", "TaktScanLoginLog.LoginType"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.logintype", "ログイン種別", "Entity", "TaktScanLoginLog.LoginType"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.logintype", "登录类型", "Entity", "TaktScanLoginLog.LoginType"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.logintype", "登入類型", "Entity", "TaktScanLoginLog.LoginType"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.loginstatus", "Login result", "Entity", "TaktScanLoginLog.LoginStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.loginstatus", "ログイン結果", "Entity", "TaktScanLoginLog.LoginStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.loginstatus", "登录结果", "Entity", "TaktScanLoginLog.LoginStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.loginstatus", "登入結果", "Entity", "TaktScanLoginLog.LoginStatus"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.loginmessage", "Login message", "Entity", "TaktScanLoginLog.LoginMessage"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.loginmessage", "ログインメッセージ", "Entity", "TaktScanLoginLog.LoginMessage"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.loginmessage", "登录消息", "Entity", "TaktScanLoginLog.LoginMessage"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.loginmessage", "登入訊息", "Entity", "TaktScanLoginLog.LoginMessage"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.loginip", "Login IP", "Entity", "TaktScanLoginLog.LoginIp"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.loginip", "ログインIP", "Entity", "TaktScanLoginLog.LoginIp"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.loginip", "登录 IP", "Entity", "TaktScanLoginLog.LoginIp"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.loginip", "登入 IP", "Entity", "TaktScanLoginLog.LoginIp"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.loginat", "Login time", "Entity", "TaktScanLoginLog.LoginAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.loginat", "ログイン日時", "Entity", "TaktScanLoginLog.LoginAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.loginat", "登录时间", "Entity", "TaktScanLoginLog.LoginAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.loginat", "登入時間", "Entity", "TaktScanLoginLog.LoginAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.logoutat", "Logout time", "Entity", "TaktScanLoginLog.LogoutAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.logoutat", "ログアウト日時", "Entity", "TaktScanLoginLog.LogoutAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.logoutat", "退出时间", "Entity", "TaktScanLoginLog.LogoutAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.logoutat", "登出時間", "Entity", "TaktScanLoginLog.LogoutAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.sessionid", "Session ID", "Entity", "TaktScanLoginLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.sessionid", "セッションID", "Entity", "TaktScanLoginLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.sessionid", "会话标识", "Entity", "TaktScanLoginLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.sessionid", "會話標識", "Entity", "TaktScanLoginLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktScanLoginLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktScanLoginLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.elapsedms", "耗时毫秒", "Entity", "TaktScanLoginLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.elapsedms", "耗時毫秒", "Entity", "TaktScanLoginLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.hostname", "Host name", "Entity", "TaktScanLoginLog.HostName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.hostname", "ホスト名", "Entity", "TaktScanLoginLog.HostName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.hostname", "主机名", "Entity", "TaktScanLoginLog.HostName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.hostname", "主機名", "Entity", "TaktScanLoginLog.HostName"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.macaddr", "MAC address", "Entity", "TaktScanLoginLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.macaddr", "MACアドレス", "Entity", "TaktScanLoginLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.macaddr", "MAC 地址", "Entity", "TaktScanLoginLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.macaddr", "MAC 地址", "Entity", "TaktScanLoginLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.cpuid", "CPUID", "Entity", "TaktScanLoginLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.cpuid", "CPUID", "Entity", "TaktScanLoginLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.cpuid", "CPUID", "Entity", "TaktScanLoginLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.cpuid", "CPUID", "Entity", "TaktScanLoginLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.machinename", "Machine name", "Entity", "TaktScanLoginLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.machinename", "マシン名", "Entity", "TaktScanLoginLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.machinename", "机器名", "Entity", "TaktScanLoginLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.machinename", "機器名", "Entity", "TaktScanLoginLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.systeminfo", "Operating system", "Entity", "TaktScanLoginLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.systeminfo", "オペレーティングシステム", "Entity", "TaktScanLoginLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.systeminfo", "操作系统", "Entity", "TaktScanLoginLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.systeminfo", "作業系統", "Entity", "TaktScanLoginLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.osuiculture", "System language", "Entity", "TaktScanLoginLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.osuiculture", "システム言語", "Entity", "TaktScanLoginLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.osuiculture", "系统语言", "Entity", "TaktScanLoginLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.osuiculture", "系統語言", "Entity", "TaktScanLoginLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.framework", "Framework", "Entity", "TaktScanLoginLog.Framework"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.framework", "フレームワーク", "Entity", "TaktScanLoginLog.Framework"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.framework", "运行框架", "Entity", "TaktScanLoginLog.Framework"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.framework", "執行框架", "Entity", "TaktScanLoginLog.Framework"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.appversion", "App version", "Entity", "TaktScanLoginLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.appversion", "アプリバージョン", "Entity", "TaktScanLoginLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.appversion", "程序版本", "Entity", "TaktScanLoginLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.appversion", "程式版本", "Entity", "TaktScanLoginLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.id", "Primary key ID", "Entity", "TaktScanLoginLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.id", "主キーID", "Entity", "TaktScanLoginLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.id", "主键 Id", "Entity", "TaktScanLoginLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.id", "主鍵 Id", "Entity", "TaktScanLoginLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.extfield", "Extra field", "Entity", "TaktScanLoginLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.extfield", "拡張フィールド", "Entity", "TaktScanLoginLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.extfield", "扩展字段", "Entity", "TaktScanLoginLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.extfield", "擴展欄位", "Entity", "TaktScanLoginLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.remark", "Remark", "Entity", "TaktScanLoginLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.remark", "備考", "Entity", "TaktScanLoginLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.remark", "备注", "Entity", "TaktScanLoginLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.remark", "備註", "Entity", "TaktScanLoginLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.createdby", "Creator", "Entity", "TaktScanLoginLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.createdby", "作成者", "Entity", "TaktScanLoginLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.createdby", "创建人", "Entity", "TaktScanLoginLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.createdby", "建立人", "Entity", "TaktScanLoginLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.createdipaddr", "Created IP", "Entity", "TaktScanLoginLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.createdipaddr", "作成IP", "Entity", "TaktScanLoginLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.createdipaddr", "创建 IP", "Entity", "TaktScanLoginLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.createdipaddr", "建立 IP", "Entity", "TaktScanLoginLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.createdat", "Creation Time", "Entity", "TaktScanLoginLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.createdat", "作成時間", "Entity", "TaktScanLoginLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.createdat", "创建时间", "Entity", "TaktScanLoginLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.createdat", "建立時間", "Entity", "TaktScanLoginLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.updatedby", "Updater", "Entity", "TaktScanLoginLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.updatedby", "更新者", "Entity", "TaktScanLoginLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.updatedby", "更新人", "Entity", "TaktScanLoginLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.updatedby", "更新人", "Entity", "TaktScanLoginLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.updatedipaddr", "Update IP", "Entity", "TaktScanLoginLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.updatedipaddr", "IPの更新", "Entity", "TaktScanLoginLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.updatedipaddr", "更新IP", "Entity", "TaktScanLoginLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.updatedipaddr", "更新IP", "Entity", "TaktScanLoginLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.updatedat", "Update time", "Entity", "TaktScanLoginLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.updatedat", "更新時間", "Entity", "TaktScanLoginLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.updatedat", "更新时间", "Entity", "TaktScanLoginLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.updatedat", "更新時間", "Entity", "TaktScanLoginLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.isdeleted", "Deleted", "Entity", "TaktScanLoginLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.isdeleted", "削除済み", "Entity", "TaktScanLoginLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.isdeleted", "是否删除", "Entity", "TaktScanLoginLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.isdeleted", "是否刪除", "Entity", "TaktScanLoginLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.deletedby", "Deleted by", "Entity", "TaktScanLoginLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.deletedby", "削除者", "Entity", "TaktScanLoginLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.deletedby", "删除人", "Entity", "TaktScanLoginLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.deletedby", "刪除人", "Entity", "TaktScanLoginLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.deletedipaddr", "Delete IP", "Entity", "TaktScanLoginLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.deletedipaddr", "IPを削除する", "Entity", "TaktScanLoginLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.deletedipaddr", "删除IP", "Entity", "TaktScanLoginLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.deletedipaddr", "刪除IP", "Entity", "TaktScanLoginLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_loginlog.deletedat", "Delete time", "Entity", "TaktScanLoginLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_loginlog.deletedat", "削除日時", "Entity", "TaktScanLoginLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_loginlog.deletedat", "删除时间", "Entity", "TaktScanLoginLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_loginlog.deletedat", "刪除時間", "Entity", "TaktScanLoginLog.DeletedAt"),

        new("en-US", "entity.table.takt_wpf_serialscan_runlog", "Run log table", "Entity", "TaktScanRunLog"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_runlog", "実行ログテーブル", "Entity", "TaktScanRunLog"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_runlog", "执行日志表", "Entity", "TaktScanRunLog"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_runlog", "執行日誌表", "Entity", "TaktScanRunLog"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.loggedat", "Log time", "Entity", "TaktScanRunLog.LoggedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.loggedat", "ログ日時", "Entity", "TaktScanRunLog.LoggedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.loggedat", "日志时间", "Entity", "TaktScanRunLog.LoggedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.loggedat", "日誌時間", "Entity", "TaktScanRunLog.LoggedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.loglevel", "Log level", "Entity", "TaktScanRunLog.LogLevel"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.loglevel", "ログレベル", "Entity", "TaktScanRunLog.LogLevel"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.loglevel", "日志级别", "Entity", "TaktScanRunLog.LogLevel"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.loglevel", "日誌級別", "Entity", "TaktScanRunLog.LogLevel"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.logsource", "Log source", "Entity", "TaktScanRunLog.LogSource"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.logsource", "ログ出力元", "Entity", "TaktScanRunLog.LogSource"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.logsource", "日志来源", "Entity", "TaktScanRunLog.LogSource"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.logsource", "日誌來源", "Entity", "TaktScanRunLog.LogSource"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.logmessage", "Log content", "Entity", "TaktScanRunLog.LogMessage"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.logmessage", "ログ内容", "Entity", "TaktScanRunLog.LogMessage"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.logmessage", "日志内容", "Entity", "TaktScanRunLog.LogMessage"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.logmessage", "日誌內容", "Entity", "TaktScanRunLog.LogMessage"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.exceptiontext", "Exception", "Entity", "TaktScanRunLog.ExceptionText"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.exceptiontext", "例外情報", "Entity", "TaktScanRunLog.ExceptionText"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.exceptiontext", "异常信息", "Entity", "TaktScanRunLog.ExceptionText"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.exceptiontext", "異常資訊", "Entity", "TaktScanRunLog.ExceptionText"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.usercode", "Login user", "Entity", "TaktScanRunLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.usercode", "ログインユーザー", "Entity", "TaktScanRunLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.usercode", "登录用户", "Entity", "TaktScanRunLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.usercode", "登入用戶", "Entity", "TaktScanRunLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.sessionid", "Session ID", "Entity", "TaktScanRunLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.sessionid", "セッションID", "Entity", "TaktScanRunLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.sessionid", "会话标识", "Entity", "TaktScanRunLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.sessionid", "會話標識", "Entity", "TaktScanRunLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.processid", "Process ID", "Entity", "TaktScanRunLog.ProcessId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.processid", "プロセスID", "Entity", "TaktScanRunLog.ProcessId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.processid", "进程 ID", "Entity", "TaktScanRunLog.ProcessId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.processid", "處理程序 ID", "Entity", "TaktScanRunLog.ProcessId"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.threadid", "Thread ID", "Entity", "TaktScanRunLog.ThreadId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.threadid", "スレッドID", "Entity", "TaktScanRunLog.ThreadId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.threadid", "线程 ID", "Entity", "TaktScanRunLog.ThreadId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.threadid", "執行緒 ID", "Entity", "TaktScanRunLog.ThreadId"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.logip", "Local IP", "Entity", "TaktScanRunLog.LogIp"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.logip", "ローカルIP", "Entity", "TaktScanRunLog.LogIp"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.logip", "本机 IP", "Entity", "TaktScanRunLog.LogIp"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.logip", "本機 IP", "Entity", "TaktScanRunLog.LogIp"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.machinename", "Machine name", "Entity", "TaktScanRunLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.machinename", "マシン名", "Entity", "TaktScanRunLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.machinename", "机器名", "Entity", "TaktScanRunLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.machinename", "機器名", "Entity", "TaktScanRunLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.appversion", "App version", "Entity", "TaktScanRunLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.appversion", "アプリバージョン", "Entity", "TaktScanRunLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.appversion", "程序版本", "Entity", "TaktScanRunLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.appversion", "程式版本", "Entity", "TaktScanRunLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.id", "Primary key ID", "Entity", "TaktScanRunLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.id", "主キーID", "Entity", "TaktScanRunLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.id", "主键 Id", "Entity", "TaktScanRunLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.id", "主鍵 Id", "Entity", "TaktScanRunLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.extfield", "Extra field", "Entity", "TaktScanRunLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.extfield", "拡張フィールド", "Entity", "TaktScanRunLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.extfield", "扩展字段", "Entity", "TaktScanRunLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.extfield", "擴展欄位", "Entity", "TaktScanRunLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.remark", "Remark", "Entity", "TaktScanRunLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.remark", "備考", "Entity", "TaktScanRunLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.remark", "备注", "Entity", "TaktScanRunLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.remark", "備註", "Entity", "TaktScanRunLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.createdby", "Creator", "Entity", "TaktScanRunLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.createdby", "作成者", "Entity", "TaktScanRunLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.createdby", "创建人", "Entity", "TaktScanRunLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.createdby", "建立人", "Entity", "TaktScanRunLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.createdipaddr", "Created IP", "Entity", "TaktScanRunLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.createdipaddr", "作成IP", "Entity", "TaktScanRunLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.createdipaddr", "创建 IP", "Entity", "TaktScanRunLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.createdipaddr", "建立 IP", "Entity", "TaktScanRunLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.createdat", "Creation Time", "Entity", "TaktScanRunLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.createdat", "作成時間", "Entity", "TaktScanRunLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.createdat", "创建时间", "Entity", "TaktScanRunLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.createdat", "建立時間", "Entity", "TaktScanRunLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.updatedby", "Updater", "Entity", "TaktScanRunLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.updatedby", "更新者", "Entity", "TaktScanRunLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.updatedby", "更新人", "Entity", "TaktScanRunLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.updatedby", "更新人", "Entity", "TaktScanRunLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.updatedipaddr", "Update IP", "Entity", "TaktScanRunLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.updatedipaddr", "IPの更新", "Entity", "TaktScanRunLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.updatedipaddr", "更新IP", "Entity", "TaktScanRunLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.updatedipaddr", "更新IP", "Entity", "TaktScanRunLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.updatedat", "Update time", "Entity", "TaktScanRunLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.updatedat", "更新時間", "Entity", "TaktScanRunLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.updatedat", "更新时间", "Entity", "TaktScanRunLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.updatedat", "更新時間", "Entity", "TaktScanRunLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.isdeleted", "Deleted", "Entity", "TaktScanRunLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.isdeleted", "削除済み", "Entity", "TaktScanRunLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.isdeleted", "是否删除", "Entity", "TaktScanRunLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.isdeleted", "是否刪除", "Entity", "TaktScanRunLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.deletedby", "Deleted by", "Entity", "TaktScanRunLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.deletedby", "削除者", "Entity", "TaktScanRunLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.deletedby", "删除人", "Entity", "TaktScanRunLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.deletedby", "刪除人", "Entity", "TaktScanRunLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.deletedipaddr", "Delete IP", "Entity", "TaktScanRunLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.deletedipaddr", "IPを削除する", "Entity", "TaktScanRunLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.deletedipaddr", "删除IP", "Entity", "TaktScanRunLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.deletedipaddr", "刪除IP", "Entity", "TaktScanRunLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_runlog.deletedat", "Delete time", "Entity", "TaktScanRunLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_runlog.deletedat", "削除日時", "Entity", "TaktScanRunLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_runlog.deletedat", "删除时间", "Entity", "TaktScanRunLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_runlog.deletedat", "刪除時間", "Entity", "TaktScanRunLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.opermodule", "Operation module", "Entity", "TaktScanOperLog.OperModule"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.opermodule", "操作モジュール", "Entity", "TaktScanOperLog.OperModule"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.opermodule", "操作模块", "Entity", "TaktScanOperLog.OperModule"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.opermodule", "操作模組", "Entity", "TaktScanOperLog.OperModule"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.operuser", "Operator", "Entity", "TaktScanOperLog.OperUser"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.operuser", "操作ユーザー", "Entity", "TaktScanOperLog.OperUser"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.operuser", "操作用户", "Entity", "TaktScanOperLog.OperUser"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.operuser", "操作用戶", "Entity", "TaktScanOperLog.OperUser"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.operip", "Operation IP", "Entity", "TaktScanOperLog.OperIp"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.operip", "操作IP", "Entity", "TaktScanOperLog.OperIp"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.operip", "操作 IP", "Entity", "TaktScanOperLog.OperIp"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.operip", "操作 IP", "Entity", "TaktScanOperLog.OperIp"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.opertime", "Operation time", "Entity", "TaktScanOperLog.OperTime"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.opertime", "操作日時", "Entity", "TaktScanOperLog.OperTime"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.opertime", "操作时间", "Entity", "TaktScanOperLog.OperTime"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.opertime", "操作時間", "Entity", "TaktScanOperLog.OperTime"),

        new("en-US", "dict.menutype.dir", "Directory", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.dir", "ディレクトリ", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.dir", "目录", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.dir", "目錄", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.btn", "Button", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.btn", "ボタン", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.btn", "按钮", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.btn", "按鈕", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.menu", "Menu", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.menu", "メニュー", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.menu", "菜单", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.menu", "選單", "Dict", "菜单类型"),

        new("en-US", "dict.usertype.enduser", "End user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.enduser", "エンドユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.enduser", "终端用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.enduser", "終端用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.guest", "Guest user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.guest", "ゲストユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.guest", "来宾用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.guest", "來賓用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.super", "Super user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.super", "スーパーユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.super", "超级用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.super", "超級用戶", "Dict", "用户类型"),

        new("en-US", "entity.field.dtasset_invlb.lb001", "Transportation Method Code", "Entity", "TaktDtassetInvLb.Lb001"),
        new("ja-JP", "entity.field.dtasset_invlb.lb001", "輸送方法コード", "Entity", "TaktDtassetInvLb.Lb001"),
        new("zh-CN", "entity.field.dtasset_invlb.lb001", "运输方式代码", "Entity", "TaktDtassetInvLb.Lb001"),
        new("zh-HK", "entity.field.dtasset_invlb.lb001", "運輸方式代碼", "Entity", "TaktDtassetInvLb.Lb001"),

        new("en-US", "entity.field.dtasset_invlb.lb002", "Transportation Method Name", "Entity", "TaktDtassetInvLb.Lb002"),
        new("ja-JP", "entity.field.dtasset_invlb.lb002", "輸送方法名", "Entity", "TaktDtassetInvLb.Lb002"),
        new("zh-CN", "entity.field.dtasset_invlb.lb002", "运输方式名称", "Entity", "TaktDtassetInvLb.Lb002"),
        new("zh-HK", "entity.field.dtasset_invlb.lb002", "運輸方式名稱", "Entity", "TaktDtassetInvLb.Lb002"),

        new("en-US", "entity.field.dtasset_invmb.mb001", "Product number", "Entity", "TaktDtassetInvMb.Mb001"),
        new("ja-JP", "entity.field.dtasset_invmb.mb001", "品番", "Entity", "TaktDtassetInvMb.Mb001"),
        new("zh-CN", "entity.field.dtasset_invmb.mb001", "品号", "Entity", "TaktDtassetInvMb.Mb001"),
        new("zh-HK", "entity.field.dtasset_invmb.mb001", "品號", "Entity", "TaktDtassetInvMb.Mb001"),

        new("en-US", "entity.field.dtasset_invmb.mb002", "Product name", "Entity", "TaktDtassetInvMb.Mb002"),
        new("ja-JP", "entity.field.dtasset_invmb.mb002", "品名", "Entity", "TaktDtassetInvMb.Mb002"),
        new("zh-CN", "entity.field.dtasset_invmb.mb002", "品名", "Entity", "TaktDtassetInvMb.Mb002"),
        new("zh-HK", "entity.field.dtasset_invmb.mb002", "品名", "Entity", "TaktDtassetInvMb.Mb002"),

        new("en-US", "entity.field.dtasset_invmb.mb004", "Properties", "Entity", "TaktDtassetInvMb.Mb004"),
        new("ja-JP", "entity.field.dtasset_invmb.mb004", "属性", "Entity", "TaktDtassetInvMb.Mb004"),
        new("zh-CN", "entity.field.dtasset_invmb.mb004", "属性", "Entity", "TaktDtassetInvMb.Mb004"),
        new("zh-HK", "entity.field.dtasset_invmb.mb004", "屬性", "Entity", "TaktDtassetInvMb.Mb004"),

        new("en-US", "entity.field.dtasset_invxb.xb001", "Shipping destination code", "Entity", "TaktDtassetInvXb.Xb001"),
        new("ja-JP", "entity.field.dtasset_invxb.xb001", "仕向コード", "Entity", "TaktDtassetInvXb.Xb001"),
        new("zh-CN", "entity.field.dtasset_invxb.xb001", "仕向代码", "Entity", "TaktDtassetInvXb.Xb001"),
        new("zh-HK", "entity.field.dtasset_invxb.xb001", "仕向代碼", "Entity", "TaktDtassetInvXb.Xb001"),

        new("en-US", "entity.field.dtasset_invxb.xb002", "The last two digits of the item number", "Entity", "TaktDtassetInvXb.Xb002"),
        new("ja-JP", "entity.field.dtasset_invxb.xb002", "品番の下2桁", "Entity", "TaktDtassetInvXb.Xb002"),
        new("zh-CN", "entity.field.dtasset_invxb.xb002", "品号最后两位", "Entity", "TaktDtassetInvXb.Xb002"),
        new("zh-HK", "entity.field.dtasset_invxb.xb002", "品號最後兩位", "Entity", "TaktDtassetInvXb.Xb002"),

        new("en-US", "entity.field.dtasset_scanner_all.indate", "Inbound date", "Entity", "TaktDtassetScannerAll.InDate"),
        new("ja-JP", "entity.field.dtasset_scanner_all.indate", "入庫日", "Entity", "TaktDtassetScannerAll.InDate"),
        new("zh-CN", "entity.field.dtasset_scanner_all.indate", "入库日期", "Entity", "TaktDtassetScannerAll.InDate"),
        new("zh-HK", "entity.field.dtasset_scanner_all.indate", "入庫日期", "Entity", "TaktDtassetScannerAll.InDate"),

        new("en-US", "entity.field.dtasset_scanner_all.indtime", "Storage time", "Entity", "TaktDtassetScannerAll.InDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_all.indtime", "入庫時刻", "Entity", "TaktDtassetScannerAll.InDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_all.indtime", "入库时间", "Entity", "TaktDtassetScannerAll.InDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_all.indtime", "入庫時間", "Entity", "TaktDtassetScannerAll.InDateTime"),

        new("en-US", "entity.field.dtasset_scanner_all.inhip", "Inbound host IP", "Entity", "TaktDtassetScannerAll.InHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inhip", "入庫ホスト IP", "Entity", "TaktDtassetScannerAll.InHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inhip", "入库主机 IP", "Entity", "TaktDtassetScannerAll.InHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inhip", "入庫主機 IP", "Entity", "TaktDtassetScannerAll.InHostIp"),

        new("en-US", "entity.field.dtasset_scanner_all.inhmac", "Inbound host MAC", "Entity", "TaktDtassetScannerAll.InHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inhmac", "入庫ホスト MAC", "Entity", "TaktDtassetScannerAll.InHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inhmac", "入库主机 MAC", "Entity", "TaktDtassetScannerAll.InHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inhmac", "入庫主機 MAC", "Entity", "TaktDtassetScannerAll.InHostMac"),

        new("en-US", "entity.field.dtasset_scanner_all.inhname", "Inbound host name", "Entity", "TaktDtassetScannerAll.InHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inhname", "入庫ホスト名", "Entity", "TaktDtassetScannerAll.InHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inhname", "入库主机名", "Entity", "TaktDtassetScannerAll.InHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inhname", "入庫主機名", "Entity", "TaktDtassetScannerAll.InHostName"),

        new("en-US", "entity.field.dtasset_scanner_all.inqty", "Inbound quantity", "Entity", "TaktDtassetScannerAll.InQty"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inqty", "入庫数量", "Entity", "TaktDtassetScannerAll.InQty"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inqty", "入库数量", "Entity", "TaktDtassetScannerAll.InQty"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inqty", "入庫數量", "Entity", "TaktDtassetScannerAll.InQty"),

        new("en-US", "entity.field.dtasset_scanner_all.inserial", "Warehousing serial number", "Entity", "TaktDtassetScannerAll.InSerial"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inserial", "入庫番号", "Entity", "TaktDtassetScannerAll.InSerial"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inserial", "入库序号", "Entity", "TaktDtassetScannerAll.InSerial"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inserial", "入庫序號", "Entity", "TaktDtassetScannerAll.InSerial"),

        new("en-US", "entity.field.dtasset_scanner_all.insysuid", "Inbound system identification", "Entity", "TaktDtassetScannerAll.InSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_all.insysuid", "入庫システム識別", "Entity", "TaktDtassetScannerAll.InSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_all.insysuid", "入库系统标识", "Entity", "TaktDtassetScannerAll.InSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_all.insysuid", "入庫系統標識", "Entity", "TaktDtassetScannerAll.InSysUid"),

        new("en-US", "entity.field.dtasset_scanner_all.inuser", "Inbound user", "Entity", "TaktDtassetScannerAll.InUser"),
        new("ja-JP", "entity.field.dtasset_scanner_all.inuser", "入庫ユーザー", "Entity", "TaktDtassetScannerAll.InUser"),
        new("zh-CN", "entity.field.dtasset_scanner_all.inuser", "入库用户", "Entity", "TaktDtassetScannerAll.InUser"),
        new("zh-HK", "entity.field.dtasset_scanner_all.inuser", "入庫用戶", "Entity", "TaktDtassetScannerAll.InUser"),

        new("en-US", "entity.field.dtasset_scanner_all.ogion", "Destination", "Entity", "TaktDtassetScannerAll.Ogion"),
        new("ja-JP", "entity.field.dtasset_scanner_all.ogion", "仕向地", "Entity", "TaktDtassetScannerAll.Ogion"),
        new("zh-CN", "entity.field.dtasset_scanner_all.ogion", "仕向地", "Entity", "TaktDtassetScannerAll.Ogion"),
        new("zh-HK", "entity.field.dtasset_scanner_all.ogion", "仕向地", "Entity", "TaktDtassetScannerAll.Ogion"),

        new("en-US", "entity.field.dtasset_scanner_all.outdate", "Shipping date", "Entity", "TaktDtassetScannerAll.OutDate"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outdate", "出庫日", "Entity", "TaktDtassetScannerAll.OutDate"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outdate", "出库日期", "Entity", "TaktDtassetScannerAll.OutDate"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outdate", "出庫日期", "Entity", "TaktDtassetScannerAll.OutDate"),

        new("en-US", "entity.field.dtasset_scanner_all.outdesc", "Outbound transportation method code", "Entity", "TaktDtassetScannerAll.OutDesc"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outdesc", "出庫輸送方法コード", "Entity", "TaktDtassetScannerAll.OutDesc"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outdesc", "出库运输方式代码", "Entity", "TaktDtassetScannerAll.OutDesc"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outdesc", "出庫運輸方式代碼", "Entity", "TaktDtassetScannerAll.OutDesc"),

        new("en-US", "entity.field.dtasset_scanner_all.outdtime", "Delivery time", "Entity", "TaktDtassetScannerAll.OutDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outdtime", "出庫時刻", "Entity", "TaktDtassetScannerAll.OutDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outdtime", "出库时间", "Entity", "TaktDtassetScannerAll.OutDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outdtime", "出庫時間", "Entity", "TaktDtassetScannerAll.OutDateTime"),

        new("en-US", "entity.field.dtasset_scanner_all.outhip", "Outbound host IP", "Entity", "TaktDtassetScannerAll.OutHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outhip", "出庫ホスト IP", "Entity", "TaktDtassetScannerAll.OutHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outhip", "出库主机 IP", "Entity", "TaktDtassetScannerAll.OutHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outhip", "出庫主機 IP", "Entity", "TaktDtassetScannerAll.OutHostIp"),

        new("en-US", "entity.field.dtasset_scanner_all.outhmac", "Outbound host MAC", "Entity", "TaktDtassetScannerAll.OutHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outhmac", "出庫ホスト MAC", "Entity", "TaktDtassetScannerAll.OutHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outhmac", "出库主机 MAC", "Entity", "TaktDtassetScannerAll.OutHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outhmac", "出庫主機 MAC", "Entity", "TaktDtassetScannerAll.OutHostMac"),

        new("en-US", "entity.field.dtasset_scanner_all.outhname", "Outbound host name", "Entity", "TaktDtassetScannerAll.OutHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outhname", "出庫ホスト名", "Entity", "TaktDtassetScannerAll.OutHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outhname", "出库主机名", "Entity", "TaktDtassetScannerAll.OutHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outhname", "出庫主機名", "Entity", "TaktDtassetScannerAll.OutHostName"),

        new("en-US", "entity.field.dtasset_scanner_all.outinvoice", "Shipping order number", "Entity", "TaktDtassetScannerAll.OutInvoice"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outinvoice", "出荷伝票番号", "Entity", "TaktDtassetScannerAll.OutInvoice"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outinvoice", "出货单号", "Entity", "TaktDtassetScannerAll.OutInvoice"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outinvoice", "出貨單號", "Entity", "TaktDtassetScannerAll.OutInvoice"),

        new("en-US", "entity.field.dtasset_scanner_all.outqty", "Outbound quantity", "Entity", "TaktDtassetScannerAll.OutQty"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outqty", "出庫数量", "Entity", "TaktDtassetScannerAll.OutQty"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outqty", "出库数量", "Entity", "TaktDtassetScannerAll.OutQty"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outqty", "出庫數量", "Entity", "TaktDtassetScannerAll.OutQty"),

        new("en-US", "entity.field.dtasset_scanner_all.outserial", "Outbound serial number", "Entity", "TaktDtassetScannerAll.OutSerial"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outserial", "出庫番号", "Entity", "TaktDtassetScannerAll.OutSerial"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outserial", "出库序号", "Entity", "TaktDtassetScannerAll.OutSerial"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outserial", "出庫序號", "Entity", "TaktDtassetScannerAll.OutSerial"),

        new("en-US", "entity.field.dtasset_scanner_all.outsysuid", "Outbound system identification", "Entity", "TaktDtassetScannerAll.OutSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outsysuid", "出庫システム識別", "Entity", "TaktDtassetScannerAll.OutSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outsysuid", "出库系统标识", "Entity", "TaktDtassetScannerAll.OutSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outsysuid", "出庫系統標識", "Entity", "TaktDtassetScannerAll.OutSysUid"),

        new("en-US", "entity.field.dtasset_scanner_all.outuser", "Outbound user", "Entity", "TaktDtassetScannerAll.OutUser"),
        new("ja-JP", "entity.field.dtasset_scanner_all.outuser", "出庫ユーザー", "Entity", "TaktDtassetScannerAll.OutUser"),
        new("zh-CN", "entity.field.dtasset_scanner_all.outuser", "出库用户", "Entity", "TaktDtassetScannerAll.OutUser"),
        new("zh-HK", "entity.field.dtasset_scanner_all.outuser", "出庫用戶", "Entity", "TaktDtassetScannerAll.OutUser"),

        new("en-US", "entity.field.dtasset_scanner_all.studfchar1", "Extended Character 1", "Entity", "TaktDtassetScannerAll.StudfChar1"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfchar1", "拡張文字1", "Entity", "TaktDtassetScannerAll.StudfChar1"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfchar1", "扩展字符1", "Entity", "TaktDtassetScannerAll.StudfChar1"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfchar1", "擴展字元1", "Entity", "TaktDtassetScannerAll.StudfChar1"),

        new("en-US", "entity.field.dtasset_scanner_all.studfchar2", "Extended Character 2", "Entity", "TaktDtassetScannerAll.StudfChar2"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfchar2", "拡張文字2", "Entity", "TaktDtassetScannerAll.StudfChar2"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfchar2", "扩展字符2", "Entity", "TaktDtassetScannerAll.StudfChar2"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfchar2", "擴展字元2", "Entity", "TaktDtassetScannerAll.StudfChar2"),

        new("en-US", "entity.field.dtasset_scanner_all.studfchar3", "Extended Character 3", "Entity", "TaktDtassetScannerAll.StudfChar3"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfchar3", "拡張文字3", "Entity", "TaktDtassetScannerAll.StudfChar3"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfchar3", "扩展字符3", "Entity", "TaktDtassetScannerAll.StudfChar3"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfchar3", "擴展字元3", "Entity", "TaktDtassetScannerAll.StudfChar3"),

        new("en-US", "entity.field.dtasset_scanner_all.studfchar4", "Extended Character 4", "Entity", "TaktDtassetScannerAll.StudfChar4"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfchar4", "拡張文字4", "Entity", "TaktDtassetScannerAll.StudfChar4"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfchar4", "扩展字符4", "Entity", "TaktDtassetScannerAll.StudfChar4"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfchar4", "擴展字元4", "Entity", "TaktDtassetScannerAll.StudfChar4"),

        new("en-US", "entity.field.dtasset_scanner_all.studfint1", "Extended integer 1", "Entity", "TaktDtassetScannerAll.StudfInt1"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfint1", "拡張整数1", "Entity", "TaktDtassetScannerAll.StudfInt1"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfint1", "扩展整数1", "Entity", "TaktDtassetScannerAll.StudfInt1"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfint1", "擴展整數1", "Entity", "TaktDtassetScannerAll.StudfInt1"),

        new("en-US", "entity.field.dtasset_scanner_all.studfint2", "Extended integer 2", "Entity", "TaktDtassetScannerAll.StudfInt2"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfint2", "拡張整数2", "Entity", "TaktDtassetScannerAll.StudfInt2"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfint2", "扩展整数2", "Entity", "TaktDtassetScannerAll.StudfInt2"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfint2", "擴展整數2", "Entity", "TaktDtassetScannerAll.StudfInt2"),

        new("en-US", "entity.field.dtasset_scanner_all.studfint3", "Extended integer 3", "Entity", "TaktDtassetScannerAll.StudfInt3"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfint3", "拡張整数3", "Entity", "TaktDtassetScannerAll.StudfInt3"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfint3", "扩展整数3", "Entity", "TaktDtassetScannerAll.StudfInt3"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfint3", "擴展整數3", "Entity", "TaktDtassetScannerAll.StudfInt3"),

        new("en-US", "entity.field.dtasset_scanner_all.studfint4", "Extended integer 4", "Entity", "TaktDtassetScannerAll.StudfInt4"),
        new("ja-JP", "entity.field.dtasset_scanner_all.studfint4", "拡張整数4", "Entity", "TaktDtassetScannerAll.StudfInt4"),
        new("zh-CN", "entity.field.dtasset_scanner_all.studfint4", "扩展整数4", "Entity", "TaktDtassetScannerAll.StudfInt4"),
        new("zh-HK", "entity.field.dtasset_scanner_all.studfint4", "擴展整數4", "Entity", "TaktDtassetScannerAll.StudfInt4"),

        new("en-US", "entity.field.dtasset_scanner_in.in001", "Inbound date", "Entity", "TaktDtassetScannerIn.In001"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in001", "入庫日", "Entity", "TaktDtassetScannerIn.In001"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in001", "入库日期", "Entity", "TaktDtassetScannerIn.In001"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in001", "入庫日期", "Entity", "TaktDtassetScannerIn.In001"),

        new("en-US", "entity.field.dtasset_scanner_in.in002", "Warehousing serial number", "Entity", "TaktDtassetScannerIn.In002"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in002", "入庫番号", "Entity", "TaktDtassetScannerIn.In002"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in002", "入库序号", "Entity", "TaktDtassetScannerIn.In002"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in002", "入庫序號", "Entity", "TaktDtassetScannerIn.In002"),

        new("en-US", "entity.field.dtasset_scanner_in.in003", "Product number", "Entity", "TaktDtassetScannerIn.In003"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in003", "品番", "Entity", "TaktDtassetScannerIn.In003"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in003", "品号", "Entity", "TaktDtassetScannerIn.In003"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in003", "品號", "Entity", "TaktDtassetScannerIn.In003"),

        new("en-US", "entity.field.dtasset_scanner_in.in004", "Expanded middle sequence number", "Entity", "TaktDtassetScannerIn.In004"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in004", "展開後の中間番号", "Entity", "TaktDtassetScannerIn.In004"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in004", "展开后的中间序号", "Entity", "TaktDtassetScannerIn.In004"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in004", "展開後的中間序號", "Entity", "TaktDtassetScannerIn.In004"),

        new("en-US", "entity.field.dtasset_scanner_in.in005", "Inbound expansion field", "Entity", "TaktDtassetScannerIn.In005"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in005", "入庫展開フィールド", "Entity", "TaktDtassetScannerIn.In005"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in005", "入库展开字段", "Entity", "TaktDtassetScannerIn.In005"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in005", "入庫展開字段", "Entity", "TaktDtassetScannerIn.In005"),

        new("en-US", "entity.field.dtasset_scanner_in.in006", "Inbound quantity", "Entity", "TaktDtassetScannerIn.In006"),
        new("ja-JP", "entity.field.dtasset_scanner_in.in006", "入庫数量", "Entity", "TaktDtassetScannerIn.In006"),
        new("zh-CN", "entity.field.dtasset_scanner_in.in006", "入库数量", "Entity", "TaktDtassetScannerIn.In006"),
        new("zh-HK", "entity.field.dtasset_scanner_in.in006", "入庫數量", "Entity", "TaktDtassetScannerIn.In006"),

        new("en-US", "entity.field.dtasset_scanner_in.indtime", "Storage time", "Entity", "TaktDtassetScannerIn.InDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_in.indtime", "入庫時刻", "Entity", "TaktDtassetScannerIn.InDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_in.indtime", "入库时间", "Entity", "TaktDtassetScannerIn.InDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_in.indtime", "入庫時間", "Entity", "TaktDtassetScannerIn.InDateTime"),

        new("en-US", "entity.field.dtasset_scanner_in.inhip", "Inbound host IP", "Entity", "TaktDtassetScannerIn.InHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_in.inhip", "入庫ホスト IP", "Entity", "TaktDtassetScannerIn.InHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_in.inhip", "入库主机 IP", "Entity", "TaktDtassetScannerIn.InHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_in.inhip", "入庫主機 IP", "Entity", "TaktDtassetScannerIn.InHostIp"),

        new("en-US", "entity.field.dtasset_scanner_in.inhmac", "Inbound host MAC", "Entity", "TaktDtassetScannerIn.InHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_in.inhmac", "入庫ホスト MAC", "Entity", "TaktDtassetScannerIn.InHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_in.inhmac", "入库主机 MAC", "Entity", "TaktDtassetScannerIn.InHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_in.inhmac", "入庫主機 MAC", "Entity", "TaktDtassetScannerIn.InHostMac"),

        new("en-US", "entity.field.dtasset_scanner_in.inhname", "Inbound host name", "Entity", "TaktDtassetScannerIn.InHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_in.inhname", "入庫ホスト名", "Entity", "TaktDtassetScannerIn.InHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_in.inhname", "入库主机名", "Entity", "TaktDtassetScannerIn.InHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_in.inhname", "入庫主機名", "Entity", "TaktDtassetScannerIn.InHostName"),

        new("en-US", "entity.field.dtasset_scanner_in.insysuid", "Inbound system identification", "Entity", "TaktDtassetScannerIn.InSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_in.insysuid", "入庫システム識別", "Entity", "TaktDtassetScannerIn.InSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_in.insysuid", "入库系统标识", "Entity", "TaktDtassetScannerIn.InSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_in.insysuid", "入庫系統標識", "Entity", "TaktDtassetScannerIn.InSysUid"),

        new("en-US", "entity.field.dtasset_scanner_in.inuser", "Inbound user", "Entity", "TaktDtassetScannerIn.InUser"),
        new("ja-JP", "entity.field.dtasset_scanner_in.inuser", "入庫ユーザー", "Entity", "TaktDtassetScannerIn.InUser"),
        new("zh-CN", "entity.field.dtasset_scanner_in.inuser", "入库用户", "Entity", "TaktDtassetScannerIn.InUser"),
        new("zh-HK", "entity.field.dtasset_scanner_in.inuser", "入庫用戶", "Entity", "TaktDtassetScannerIn.InUser"),

        new("en-US", "entity.field.dtasset_scanner_in.studfchar1", "Extended Character 1", "Entity", "TaktDtassetScannerIn.StudfChar1"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfchar1", "拡張文字1", "Entity", "TaktDtassetScannerIn.StudfChar1"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfchar1", "扩展字符1", "Entity", "TaktDtassetScannerIn.StudfChar1"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfchar1", "擴展字元1", "Entity", "TaktDtassetScannerIn.StudfChar1"),

        new("en-US", "entity.field.dtasset_scanner_in.studfchar2", "Extended Character 2", "Entity", "TaktDtassetScannerIn.StudfChar2"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfchar2", "拡張文字2", "Entity", "TaktDtassetScannerIn.StudfChar2"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfchar2", "扩展字符2", "Entity", "TaktDtassetScannerIn.StudfChar2"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfchar2", "擴展字元2", "Entity", "TaktDtassetScannerIn.StudfChar2"),

        new("en-US", "entity.field.dtasset_scanner_in.studfchar3", "Extended Character 3", "Entity", "TaktDtassetScannerIn.StudfChar3"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfchar3", "拡張文字3", "Entity", "TaktDtassetScannerIn.StudfChar3"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfchar3", "扩展字符3", "Entity", "TaktDtassetScannerIn.StudfChar3"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfchar3", "擴展字元3", "Entity", "TaktDtassetScannerIn.StudfChar3"),

        new("en-US", "entity.field.dtasset_scanner_in.studfchar4", "Extended Character 4", "Entity", "TaktDtassetScannerIn.StudfChar4"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfchar4", "拡張文字4", "Entity", "TaktDtassetScannerIn.StudfChar4"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfchar4", "扩展字符4", "Entity", "TaktDtassetScannerIn.StudfChar4"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfchar4", "擴展字元4", "Entity", "TaktDtassetScannerIn.StudfChar4"),

        new("en-US", "entity.field.dtasset_scanner_in.studfint1", "Extended integer 1", "Entity", "TaktDtassetScannerIn.StudfInt1"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfint1", "拡張整数1", "Entity", "TaktDtassetScannerIn.StudfInt1"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfint1", "扩展整数1", "Entity", "TaktDtassetScannerIn.StudfInt1"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfint1", "擴展整數1", "Entity", "TaktDtassetScannerIn.StudfInt1"),

        new("en-US", "entity.field.dtasset_scanner_in.studfint2", "Extended integer 2", "Entity", "TaktDtassetScannerIn.StudfInt2"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfint2", "拡張整数2", "Entity", "TaktDtassetScannerIn.StudfInt2"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfint2", "扩展整数2", "Entity", "TaktDtassetScannerIn.StudfInt2"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfint2", "擴展整數2", "Entity", "TaktDtassetScannerIn.StudfInt2"),

        new("en-US", "entity.field.dtasset_scanner_in.studfint3", "Extended integer 3", "Entity", "TaktDtassetScannerIn.StudfInt3"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfint3", "拡張整数3", "Entity", "TaktDtassetScannerIn.StudfInt3"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfint3", "扩展整数3", "Entity", "TaktDtassetScannerIn.StudfInt3"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfint3", "擴展整數3", "Entity", "TaktDtassetScannerIn.StudfInt3"),

        new("en-US", "entity.field.dtasset_scanner_in.studfint4", "Extended integer 4", "Entity", "TaktDtassetScannerIn.StudfInt4"),
        new("ja-JP", "entity.field.dtasset_scanner_in.studfint4", "拡張整数4", "Entity", "TaktDtassetScannerIn.StudfInt4"),
        new("zh-CN", "entity.field.dtasset_scanner_in.studfint4", "扩展整数4", "Entity", "TaktDtassetScannerIn.StudfInt4"),
        new("zh-HK", "entity.field.dtasset_scanner_in.studfint4", "擴展整數4", "Entity", "TaktDtassetScannerIn.StudfInt4"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.indtime", "Storage time", "Entity", "TaktDtassetScannerInSub.InDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.indtime", "入庫時刻", "Entity", "TaktDtassetScannerInSub.InDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.indtime", "入库时间", "Entity", "TaktDtassetScannerInSub.InDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.indtime", "入庫時間", "Entity", "TaktDtassetScannerInSub.InDateTime"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.inhname", "Inbound host name", "Entity", "TaktDtassetScannerInSub.InHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.inhname", "入庫ホスト名", "Entity", "TaktDtassetScannerInSub.InHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.inhname", "入库主机名", "Entity", "TaktDtassetScannerInSub.InHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.inhname", "入庫主機名", "Entity", "TaktDtassetScannerInSub.InHostName"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.ins001", "Inbound date", "Entity", "TaktDtassetScannerInSub.Ins001"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.ins001", "入庫日", "Entity", "TaktDtassetScannerInSub.Ins001"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.ins001", "入库日期", "Entity", "TaktDtassetScannerInSub.Ins001"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.ins001", "入庫日期", "Entity", "TaktDtassetScannerInSub.Ins001"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.ins002", "Destination", "Entity", "TaktDtassetScannerInSub.Ins002"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.ins002", "仕向地", "Entity", "TaktDtassetScannerInSub.Ins002"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.ins002", "仕向地", "Entity", "TaktDtassetScannerInSub.Ins002"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.ins002", "仕向地", "Entity", "TaktDtassetScannerInSub.Ins002"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.ins003", "Summary serial range", "Entity", "TaktDtassetScannerInSub.Ins003"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.ins003", "集計番号範囲", "Entity", "TaktDtassetScannerInSub.Ins003"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.ins003", "汇总序号区间", "Entity", "TaktDtassetScannerInSub.Ins003"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.ins003", "匯總序號區間", "Entity", "TaktDtassetScannerInSub.Ins003"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.ins004", "Quantity", "Entity", "TaktDtassetScannerInSub.Ins004"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.ins004", "数量", "Entity", "TaktDtassetScannerInSub.Ins004"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.ins004", "数量", "Entity", "TaktDtassetScannerInSub.Ins004"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.ins004", "數量", "Entity", "TaktDtassetScannerInSub.Ins004"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.ins005", "Product number", "Entity", "TaktDtassetScannerInSub.Ins005"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.ins005", "品番", "Entity", "TaktDtassetScannerInSub.Ins005"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.ins005", "品号", "Entity", "TaktDtassetScannerInSub.Ins005"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.ins005", "品號", "Entity", "TaktDtassetScannerInSub.Ins005"),

        new("en-US", "entity.field.dtasset_scanner_in_sub.insysuid", "Inbound system identification", "Entity", "TaktDtassetScannerInSub.InSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_in_sub.insysuid", "入庫システム識別", "Entity", "TaktDtassetScannerInSub.InSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_in_sub.insysuid", "入库系统标识", "Entity", "TaktDtassetScannerInSub.InSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_in_sub.insysuid", "入庫系統標識", "Entity", "TaktDtassetScannerInSub.InSysUid"),

        new("en-US", "entity.field.dtasset_scanner_out.outdtime", "Delivery time", "Entity", "TaktDtassetScannerOut.OutDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outdtime", "出庫時刻", "Entity", "TaktDtassetScannerOut.OutDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outdtime", "出库时间", "Entity", "TaktDtassetScannerOut.OutDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outdtime", "出庫時間", "Entity", "TaktDtassetScannerOut.OutDateTime"),

        new("en-US", "entity.field.dtasset_scanner_out.outhip", "Outbound host IP", "Entity", "TaktDtassetScannerOut.OutHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outhip", "出庫ホスト IP", "Entity", "TaktDtassetScannerOut.OutHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outhip", "出库主机 IP", "Entity", "TaktDtassetScannerOut.OutHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outhip", "出庫主機 IP", "Entity", "TaktDtassetScannerOut.OutHostIp"),

        new("en-US", "entity.field.dtasset_scanner_out.outhmac", "Outbound host MAC", "Entity", "TaktDtassetScannerOut.OutHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outhmac", "出庫ホスト MAC", "Entity", "TaktDtassetScannerOut.OutHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outhmac", "出库主机 MAC", "Entity", "TaktDtassetScannerOut.OutHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outhmac", "出庫主機 MAC", "Entity", "TaktDtassetScannerOut.OutHostMac"),

        new("en-US", "entity.field.dtasset_scanner_out.outhname", "Outbound host name", "Entity", "TaktDtassetScannerOut.OutHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outhname", "出庫ホスト名", "Entity", "TaktDtassetScannerOut.OutHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outhname", "出库主机名", "Entity", "TaktDtassetScannerOut.OutHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outhname", "出庫主機名", "Entity", "TaktDtassetScannerOut.OutHostName"),

        new("en-US", "entity.field.dtasset_scanner_out.outs001", "Shipping date", "Entity", "TaktDtassetScannerOut.Outs001"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs001", "出庫日", "Entity", "TaktDtassetScannerOut.Outs001"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs001", "出库日期", "Entity", "TaktDtassetScannerOut.Outs001"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs001", "出庫日期", "Entity", "TaktDtassetScannerOut.Outs001"),

        new("en-US", "entity.field.dtasset_scanner_out.outs002", "Shipping order number", "Entity", "TaktDtassetScannerOut.Outs002"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs002", "出荷伝票番号", "Entity", "TaktDtassetScannerOut.Outs002"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs002", "出货单号", "Entity", "TaktDtassetScannerOut.Outs002"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs002", "出貨單號", "Entity", "TaktDtassetScannerOut.Outs002"),

        new("en-US", "entity.field.dtasset_scanner_out.outs003", "Destination", "Entity", "TaktDtassetScannerOut.Outs003"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs003", "仕向地", "Entity", "TaktDtassetScannerOut.Outs003"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs003", "仕向地", "Entity", "TaktDtassetScannerOut.Outs003"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs003", "仕向地", "Entity", "TaktDtassetScannerOut.Outs003"),

        new("en-US", "entity.field.dtasset_scanner_out.outs004", "Outbound serial number", "Entity", "TaktDtassetScannerOut.Outs004"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs004", "出庫番号", "Entity", "TaktDtassetScannerOut.Outs004"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs004", "出库序号", "Entity", "TaktDtassetScannerOut.Outs004"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs004", "出庫序號", "Entity", "TaktDtassetScannerOut.Outs004"),

        new("en-US", "entity.field.dtasset_scanner_out.outs005", "Product number", "Entity", "TaktDtassetScannerOut.Outs005"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs005", "品番", "Entity", "TaktDtassetScannerOut.Outs005"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs005", "品号", "Entity", "TaktDtassetScannerOut.Outs005"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs005", "品號", "Entity", "TaktDtassetScannerOut.Outs005"),

        new("en-US", "entity.field.dtasset_scanner_out.outs006", "Expanded middle sequence number", "Entity", "TaktDtassetScannerOut.Outs006"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs006", "展開後の中間番号", "Entity", "TaktDtassetScannerOut.Outs006"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs006", "展开后的中间序号", "Entity", "TaktDtassetScannerOut.Outs006"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs006", "展開後的中間序號", "Entity", "TaktDtassetScannerOut.Outs006"),

        new("en-US", "entity.field.dtasset_scanner_out.outs007", "Outbound transportation method code", "Entity", "TaktDtassetScannerOut.Outs007"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs007", "出庫輸送方法コード", "Entity", "TaktDtassetScannerOut.Outs007"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs007", "出库运输方式代码", "Entity", "TaktDtassetScannerOut.Outs007"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs007", "出庫運輸方式代碼", "Entity", "TaktDtassetScannerOut.Outs007"),

        new("en-US", "entity.field.dtasset_scanner_out.outs008", "Outbound quantity", "Entity", "TaktDtassetScannerOut.Outs008"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outs008", "出庫数量", "Entity", "TaktDtassetScannerOut.Outs008"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outs008", "出库数量", "Entity", "TaktDtassetScannerOut.Outs008"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outs008", "出庫數量", "Entity", "TaktDtassetScannerOut.Outs008"),

        new("en-US", "entity.field.dtasset_scanner_out.outsysuid", "Outbound system identification", "Entity", "TaktDtassetScannerOut.OutSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outsysuid", "出庫システム識別", "Entity", "TaktDtassetScannerOut.OutSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outsysuid", "出库系统标识", "Entity", "TaktDtassetScannerOut.OutSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outsysuid", "出庫系統標識", "Entity", "TaktDtassetScannerOut.OutSysUid"),

        new("en-US", "entity.field.dtasset_scanner_out.outuser", "Outbound user", "Entity", "TaktDtassetScannerOut.OutUser"),
        new("ja-JP", "entity.field.dtasset_scanner_out.outuser", "出庫ユーザー", "Entity", "TaktDtassetScannerOut.OutUser"),
        new("zh-CN", "entity.field.dtasset_scanner_out.outuser", "出库用户", "Entity", "TaktDtassetScannerOut.OutUser"),
        new("zh-HK", "entity.field.dtasset_scanner_out.outuser", "出庫用戶", "Entity", "TaktDtassetScannerOut.OutUser"),

        new("en-US", "entity.field.dtasset_scanner_out.studfchar1", "Extended Character 1", "Entity", "TaktDtassetScannerOut.StudfChar1"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfchar1", "拡張文字1", "Entity", "TaktDtassetScannerOut.StudfChar1"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfchar1", "扩展字符1", "Entity", "TaktDtassetScannerOut.StudfChar1"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfchar1", "擴展字元1", "Entity", "TaktDtassetScannerOut.StudfChar1"),

        new("en-US", "entity.field.dtasset_scanner_out.studfchar2", "Extended Character 2", "Entity", "TaktDtassetScannerOut.StudfChar2"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfchar2", "拡張文字2", "Entity", "TaktDtassetScannerOut.StudfChar2"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfchar2", "扩展字符2", "Entity", "TaktDtassetScannerOut.StudfChar2"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfchar2", "擴展字元2", "Entity", "TaktDtassetScannerOut.StudfChar2"),

        new("en-US", "entity.field.dtasset_scanner_out.studfchar3", "Extended Character 3", "Entity", "TaktDtassetScannerOut.StudfChar3"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfchar3", "拡張文字3", "Entity", "TaktDtassetScannerOut.StudfChar3"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfchar3", "扩展字符3", "Entity", "TaktDtassetScannerOut.StudfChar3"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfchar3", "擴展字元3", "Entity", "TaktDtassetScannerOut.StudfChar3"),

        new("en-US", "entity.field.dtasset_scanner_out.studfchar4", "Extended Character 4", "Entity", "TaktDtassetScannerOut.StudfChar4"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfchar4", "拡張文字4", "Entity", "TaktDtassetScannerOut.StudfChar4"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfchar4", "扩展字符4", "Entity", "TaktDtassetScannerOut.StudfChar4"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfchar4", "擴展字元4", "Entity", "TaktDtassetScannerOut.StudfChar4"),

        new("en-US", "entity.field.dtasset_scanner_out.studfint1", "Extended integer 1", "Entity", "TaktDtassetScannerOut.StudfInt1"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfint1", "拡張整数1", "Entity", "TaktDtassetScannerOut.StudfInt1"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfint1", "扩展整数1", "Entity", "TaktDtassetScannerOut.StudfInt1"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfint1", "擴展整數1", "Entity", "TaktDtassetScannerOut.StudfInt1"),

        new("en-US", "entity.field.dtasset_scanner_out.studfint2", "Extended integer 2", "Entity", "TaktDtassetScannerOut.StudfInt2"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfint2", "拡張整数2", "Entity", "TaktDtassetScannerOut.StudfInt2"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfint2", "扩展整数2", "Entity", "TaktDtassetScannerOut.StudfInt2"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfint2", "擴展整數2", "Entity", "TaktDtassetScannerOut.StudfInt2"),

        new("en-US", "entity.field.dtasset_scanner_out.studfint3", "Extended integer 3", "Entity", "TaktDtassetScannerOut.StudfInt3"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfint3", "拡張整数3", "Entity", "TaktDtassetScannerOut.StudfInt3"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfint3", "扩展整数3", "Entity", "TaktDtassetScannerOut.StudfInt3"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfint3", "擴展整數3", "Entity", "TaktDtassetScannerOut.StudfInt3"),

        new("en-US", "entity.field.dtasset_scanner_out.studfint4", "Extended integer 4", "Entity", "TaktDtassetScannerOut.StudfInt4"),
        new("ja-JP", "entity.field.dtasset_scanner_out.studfint4", "拡張整数4", "Entity", "TaktDtassetScannerOut.StudfInt4"),
        new("zh-CN", "entity.field.dtasset_scanner_out.studfint4", "扩展整数4", "Entity", "TaktDtassetScannerOut.StudfInt4"),
        new("zh-HK", "entity.field.dtasset_scanner_out.studfint4", "擴展整數4", "Entity", "TaktDtassetScannerOut.StudfInt4"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outdtime", "Delivery time", "Entity", "TaktDtassetScannerOutSub.OutDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outdtime", "出庫時刻", "Entity", "TaktDtassetScannerOutSub.OutDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outdtime", "出库时间", "Entity", "TaktDtassetScannerOutSub.OutDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outdtime", "出庫時間", "Entity", "TaktDtassetScannerOutSub.OutDateTime"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outhname", "Outbound host name", "Entity", "TaktDtassetScannerOutSub.OutHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outhname", "出庫ホスト名", "Entity", "TaktDtassetScannerOutSub.OutHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outhname", "出库主机名", "Entity", "TaktDtassetScannerOutSub.OutHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outhname", "出庫主機名", "Entity", "TaktDtassetScannerOutSub.OutHostName"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs001", "Shipping date", "Entity", "TaktDtassetScannerOutSub.Outs001"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs001", "出庫日", "Entity", "TaktDtassetScannerOutSub.Outs001"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs001", "出库日期", "Entity", "TaktDtassetScannerOutSub.Outs001"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs001", "出庫日期", "Entity", "TaktDtassetScannerOutSub.Outs001"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs002", "Shipping order number", "Entity", "TaktDtassetScannerOutSub.Outs002"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs002", "出荷伝票番号", "Entity", "TaktDtassetScannerOutSub.Outs002"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs002", "出货单号", "Entity", "TaktDtassetScannerOutSub.Outs002"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs002", "出貨單號", "Entity", "TaktDtassetScannerOutSub.Outs002"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs003", "Destination", "Entity", "TaktDtassetScannerOutSub.Outs003"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs003", "仕向地", "Entity", "TaktDtassetScannerOutSub.Outs003"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs003", "仕向地", "Entity", "TaktDtassetScannerOutSub.Outs003"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs003", "仕向地", "Entity", "TaktDtassetScannerOutSub.Outs003"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs004", "Product number", "Entity", "TaktDtassetScannerOutSub.Outs004"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs004", "品番", "Entity", "TaktDtassetScannerOutSub.Outs004"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs004", "品号", "Entity", "TaktDtassetScannerOutSub.Outs004"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs004", "品號", "Entity", "TaktDtassetScannerOutSub.Outs004"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs005", "Summary serial range", "Entity", "TaktDtassetScannerOutSub.Outs005"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs005", "集計番号範囲", "Entity", "TaktDtassetScannerOutSub.Outs005"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs005", "汇总序号区间", "Entity", "TaktDtassetScannerOutSub.Outs005"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs005", "匯總序號區間", "Entity", "TaktDtassetScannerOutSub.Outs005"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs006", "Quantity", "Entity", "TaktDtassetScannerOutSub.Outs006"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs006", "数量", "Entity", "TaktDtassetScannerOutSub.Outs006"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs006", "数量", "Entity", "TaktDtassetScannerOutSub.Outs006"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs006", "數量", "Entity", "TaktDtassetScannerOutSub.Outs006"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs007", "Outbound serial number", "Entity", "TaktDtassetScannerOutSub.Outs007"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs007", "出庫番号", "Entity", "TaktDtassetScannerOutSub.Outs007"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs007", "出库序号", "Entity", "TaktDtassetScannerOutSub.Outs007"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs007", "出庫序號", "Entity", "TaktDtassetScannerOutSub.Outs007"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outs008", "Outbound transportation method code", "Entity", "TaktDtassetScannerOutSub.Outs008"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outs008", "出庫輸送方法コード", "Entity", "TaktDtassetScannerOutSub.Outs008"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outs008", "出库运输方式代码", "Entity", "TaktDtassetScannerOutSub.Outs008"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outs008", "出庫運輸方式代碼", "Entity", "TaktDtassetScannerOutSub.Outs008"),

        new("en-US", "entity.field.dtasset_scanner_out_sub.outsysuid", "Outbound system identification", "Entity", "TaktDtassetScannerOutSub.OutSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_out_sub.outsysuid", "出庫システム識別", "Entity", "TaktDtassetScannerOutSub.OutSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_out_sub.outsysuid", "出库系统标识", "Entity", "TaktDtassetScannerOutSub.OutSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_out_sub.outsysuid", "出庫系統標識", "Entity", "TaktDtassetScannerOutSub.OutSysUid"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.createdat", "Creation Time", "Entity", "TaktScanCulture.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.createdat", "作成時間", "Entity", "TaktScanCulture.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.createdat", "创建时间", "Entity", "TaktScanCulture.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.createdat", "建立時間", "Entity", "TaktScanCulture.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.createdby", "Creator", "Entity", "TaktScanCulture.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.createdby", "作成者", "Entity", "TaktScanCulture.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.createdby", "创建人", "Entity", "TaktScanCulture.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.createdby", "建立人", "Entity", "TaktScanCulture.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.createdipaddr", "Created IP", "Entity", "TaktScanCulture.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.createdipaddr", "作成IP", "Entity", "TaktScanCulture.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.createdipaddr", "创建 IP", "Entity", "TaktScanCulture.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.createdipaddr", "建立 IP", "Entity", "TaktScanCulture.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.deletedat", "Delete time", "Entity", "TaktScanCulture.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.deletedat", "削除日時", "Entity", "TaktScanCulture.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.deletedat", "删除时间", "Entity", "TaktScanCulture.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.deletedat", "刪除時間", "Entity", "TaktScanCulture.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.deletedby", "Deleted by", "Entity", "TaktScanCulture.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.deletedby", "削除者", "Entity", "TaktScanCulture.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.deletedby", "删除人", "Entity", "TaktScanCulture.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.deletedby", "刪除人", "Entity", "TaktScanCulture.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.deletedipaddr", "Delete IP", "Entity", "TaktScanCulture.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.deletedipaddr", "IPを削除する", "Entity", "TaktScanCulture.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.deletedipaddr", "删除IP", "Entity", "TaktScanCulture.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.deletedipaddr", "刪除IP", "Entity", "TaktScanCulture.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.extfield", "Extra field", "Entity", "TaktScanCulture.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.extfield", "拡張フィールド", "Entity", "TaktScanCulture.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.extfield", "扩展字段", "Entity", "TaktScanCulture.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.extfield", "擴展欄位", "Entity", "TaktScanCulture.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.id", "Primary key ID", "Entity", "TaktScanCulture.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.id", "主キーID", "Entity", "TaktScanCulture.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.id", "主键 Id", "Entity", "TaktScanCulture.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.id", "主鍵 Id", "Entity", "TaktScanCulture.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.isbuiltin", "Built-in", "Entity", "TaktScanCulture.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.isbuiltin", "組み込みかどうか", "Entity", "TaktScanCulture.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.isbuiltin", "是否内置", "Entity", "TaktScanCulture.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.isbuiltin", "是否內置", "Entity", "TaktScanCulture.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.isdefault", "Default", "Entity", "TaktScanCulture.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.isdefault", "既定かどうか", "Entity", "TaktScanCulture.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.isdefault", "是否默认", "Entity", "TaktScanCulture.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.isdefault", "是否預設", "Entity", "TaktScanCulture.IsDefault"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.isdeleted", "Deleted", "Entity", "TaktScanCulture.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.isdeleted", "削除済み", "Entity", "TaktScanCulture.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.isdeleted", "是否删除", "Entity", "TaktScanCulture.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.isdeleted", "是否刪除", "Entity", "TaktScanCulture.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.isenabled", "Enabled", "Entity", "TaktScanCulture.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.isenabled", "有効かどうか", "Entity", "TaktScanCulture.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.isenabled", "是否启用", "Entity", "TaktScanCulture.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.isenabled", "是否啟用", "Entity", "TaktScanCulture.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.culturecode", "Culture Code", "Entity", "TaktScanCulture.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.culturecode", "言語コード", "Entity", "TaktScanCulture.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.culturecode", "语言代码", "Entity", "TaktScanCulture.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.culturecode", "語言代碼", "Entity", "TaktScanCulture.CultureCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.cultureicon", "Culture Icon", "Entity", "TaktScanCulture.CultureIcon"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.cultureicon", "言語アイコン", "Entity", "TaktScanCulture.CultureIcon"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.cultureicon", "语言图标", "Entity", "TaktScanCulture.CultureIcon"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.cultureicon", "語言圖示", "Entity", "TaktScanCulture.CultureIcon"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.dateformat", "Date format", "Entity", "TaktScanCulture.DateFormat"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.dateformat", "日付形式", "Entity", "TaktScanCulture.DateFormat"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.dateformat", "日期格式", "Entity", "TaktScanCulture.DateFormat"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.dateformat", "日期格式", "Entity", "TaktScanCulture.DateFormat"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.currencycode", "Currency", "Entity", "TaktScanCulture.CurrencyCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.currencycode", "通貨", "Entity", "TaktScanCulture.CurrencyCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.currencycode", "货币", "Entity", "TaktScanCulture.CurrencyCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.currencycode", "貨幣", "Entity", "TaktScanCulture.CurrencyCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.calendar", "Calendar", "Entity", "TaktScanCulture.Calendar"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.calendar", "暦法", "Entity", "TaktScanCulture.Calendar"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.calendar", "历法", "Entity", "TaktScanCulture.Calendar"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.calendar", "曆法", "Entity", "TaktScanCulture.Calendar"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.culturename", "Culture name", "Entity", "TaktScanCulture.CultureName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.culturename", "言語名", "Entity", "TaktScanCulture.CultureName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.culturename", "语言名称", "Entity", "TaktScanCulture.CultureName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.culturename", "語言名稱", "Entity", "TaktScanCulture.CultureName"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.nativename", "Local name", "Entity", "TaktScanCulture.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.nativename", "ローカル名", "Entity", "TaktScanCulture.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.nativename", "本地名称", "Entity", "TaktScanCulture.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.nativename", "本地名稱", "Entity", "TaktScanCulture.NativeName"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.remark", "Remark", "Entity", "TaktScanCulture.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.remark", "備考", "Entity", "TaktScanCulture.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.remark", "备注", "Entity", "TaktScanCulture.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.remark", "備註", "Entity", "TaktScanCulture.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.sortorder", "Sort order", "Entity", "TaktScanCulture.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.sortorder", "並び順", "Entity", "TaktScanCulture.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.sortorder", "排序号", "Entity", "TaktScanCulture.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.sortorder", "排序號", "Entity", "TaktScanCulture.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.updatedat", "Update time", "Entity", "TaktScanCulture.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.updatedat", "更新時間", "Entity", "TaktScanCulture.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.updatedat", "更新时间", "Entity", "TaktScanCulture.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.updatedat", "更新時間", "Entity", "TaktScanCulture.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.updatedby", "Updater", "Entity", "TaktScanCulture.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.updatedby", "更新者", "Entity", "TaktScanCulture.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.updatedby", "更新人", "Entity", "TaktScanCulture.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.updatedby", "更新人", "Entity", "TaktScanCulture.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_culture.updatedipaddr", "Update IP", "Entity", "TaktScanCulture.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_culture.updatedipaddr", "IPの更新", "Entity", "TaktScanCulture.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_culture.updatedipaddr", "更新IP", "Entity", "TaktScanCulture.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_culture.updatedipaddr", "更新IP", "Entity", "TaktScanCulture.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.cpuid", "CPUID", "Entity", "TaktScanOperLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.cpuid", "CPUID", "Entity", "TaktScanOperLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.cpuid", "CPUID", "Entity", "TaktScanOperLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.cpuid", "CPUID", "Entity", "TaktScanOperLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.createdat", "Creation Time", "Entity", "TaktScanOperLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.createdat", "作成時間", "Entity", "TaktScanOperLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.createdat", "创建时间", "Entity", "TaktScanOperLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.createdat", "建立時間", "Entity", "TaktScanOperLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.createdby", "Creator", "Entity", "TaktScanOperLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.createdby", "作成者", "Entity", "TaktScanOperLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.createdby", "创建人", "Entity", "TaktScanOperLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.createdby", "建立人", "Entity", "TaktScanOperLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.createdipaddr", "Created IP", "Entity", "TaktScanOperLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.createdipaddr", "作成IP", "Entity", "TaktScanOperLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.createdipaddr", "创建 IP", "Entity", "TaktScanOperLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.createdipaddr", "建立 IP", "Entity", "TaktScanOperLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.deletedat", "Delete time", "Entity", "TaktScanOperLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.deletedat", "削除日時", "Entity", "TaktScanOperLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.deletedat", "删除时间", "Entity", "TaktScanOperLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.deletedat", "刪除時間", "Entity", "TaktScanOperLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.deletedby", "Deleted by", "Entity", "TaktScanOperLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.deletedby", "削除者", "Entity", "TaktScanOperLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.deletedby", "删除人", "Entity", "TaktScanOperLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.deletedby", "刪除人", "Entity", "TaktScanOperLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.deletedipaddr", "Delete IP", "Entity", "TaktScanOperLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.deletedipaddr", "IPを削除する", "Entity", "TaktScanOperLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.deletedipaddr", "删除IP", "Entity", "TaktScanOperLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.deletedipaddr", "刪除IP", "Entity", "TaktScanOperLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktScanOperLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktScanOperLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.elapsedms", "耗时毫秒", "Entity", "TaktScanOperLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.elapsedms", "耗時毫秒", "Entity", "TaktScanOperLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.errormsg", "Error Message", "Entity", "TaktScanOperLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.errormsg", "エラーメッセージ", "Entity", "TaktScanOperLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.errormsg", "错误消息", "Entity", "TaktScanOperLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.errormsg", "錯誤消息", "Entity", "TaktScanOperLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.extfield", "Extra field", "Entity", "TaktScanOperLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.extfield", "拡張フィールド", "Entity", "TaktScanOperLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.extfield", "扩展字段", "Entity", "TaktScanOperLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.extfield", "擴展欄位", "Entity", "TaktScanOperLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.id", "Primary key ID", "Entity", "TaktScanOperLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.id", "主キーID", "Entity", "TaktScanOperLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.id", "主键 Id", "Entity", "TaktScanOperLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.id", "主鍵 Id", "Entity", "TaktScanOperLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.isdeleted", "Deleted", "Entity", "TaktScanOperLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.isdeleted", "削除済み", "Entity", "TaktScanOperLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.isdeleted", "是否删除", "Entity", "TaktScanOperLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.isdeleted", "是否刪除", "Entity", "TaktScanOperLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.jsonresult", "Return results", "Entity", "TaktScanOperLog.JsonResult"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.jsonresult", "結果を返す", "Entity", "TaktScanOperLog.JsonResult"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.jsonresult", "返回结果", "Entity", "TaktScanOperLog.JsonResult"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.jsonresult", "返回結果", "Entity", "TaktScanOperLog.JsonResult"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.macaddr", "MAC address", "Entity", "TaktScanOperLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.macaddr", "MACアドレス", "Entity", "TaktScanOperLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.macaddr", "MAC地址", "Entity", "TaktScanOperLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.macaddr", "MAC地址", "Entity", "TaktScanOperLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.machinename", "Machine name", "Entity", "TaktScanOperLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.machinename", "マシン名", "Entity", "TaktScanOperLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.machinename", "机器名", "Entity", "TaktScanOperLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.machinename", "機器名", "Entity", "TaktScanOperLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.opermethod", "How to operate", "Entity", "TaktScanOperLog.OperMethod"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.opermethod", "操作方法", "Entity", "TaktScanOperLog.OperMethod"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.opermethod", "操作方法", "Entity", "TaktScanOperLog.OperMethod"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.opermethod", "操作方法", "Entity", "TaktScanOperLog.OperMethod"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.operstatus", "Operating Status", "Entity", "TaktScanOperLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.operstatus", "操作状態", "Entity", "TaktScanOperLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.operstatus", "操作状态", "Entity", "TaktScanOperLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.operstatus", "操作狀態", "Entity", "TaktScanOperLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.opertype", "Operation type", "Entity", "TaktScanOperLog.OperType"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.opertype", "操作タイプ", "Entity", "TaktScanOperLog.OperType"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.opertype", "操作类型", "Entity", "TaktScanOperLog.OperType"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.opertype", "操作類型", "Entity", "TaktScanOperLog.OperType"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.osuiculture", "Culture", "Entity", "TaktScanOperLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.osuiculture", "言語", "Entity", "TaktScanOperLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.osuiculture", "语言", "Entity", "TaktScanOperLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.osuiculture", "語言", "Entity", "TaktScanOperLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.remark", "Remark", "Entity", "TaktScanOperLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.remark", "備考", "Entity", "TaktScanOperLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.remark", "备注", "Entity", "TaktScanOperLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.remark", "備註", "Entity", "TaktScanOperLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.requestparam", "Request parameters", "Entity", "TaktScanOperLog.RequestParam"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.requestparam", "リクエストパラメータ", "Entity", "TaktScanOperLog.RequestParam"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.requestparam", "请求参数", "Entity", "TaktScanOperLog.RequestParam"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.requestparam", "請求參數", "Entity", "TaktScanOperLog.RequestParam"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.systeminfo", "System", "Entity", "TaktScanOperLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.systeminfo", "システム", "Entity", "TaktScanOperLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.systeminfo", "系统", "Entity", "TaktScanOperLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.systeminfo", "系統", "Entity", "TaktScanOperLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.updatedat", "Update time", "Entity", "TaktScanOperLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.updatedat", "更新時間", "Entity", "TaktScanOperLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.updatedat", "更新时间", "Entity", "TaktScanOperLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.updatedat", "更新時間", "Entity", "TaktScanOperLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.updatedby", "Updater", "Entity", "TaktScanOperLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.updatedby", "更新者", "Entity", "TaktScanOperLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.updatedby", "更新人", "Entity", "TaktScanOperLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.updatedby", "更新人", "Entity", "TaktScanOperLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_operlog.updatedipaddr", "Update IP", "Entity", "TaktScanOperLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_operlog.updatedipaddr", "IPの更新", "Entity", "TaktScanOperLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_operlog.updatedipaddr", "更新IP", "Entity", "TaktScanOperLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_operlog.updatedipaddr", "更新IP", "Entity", "TaktScanOperLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.createdat", "Creation Time", "Entity", "TaktScanMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.createdat", "作成時間", "Entity", "TaktScanMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.createdat", "创建时间", "Entity", "TaktScanMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.createdat", "建立時間", "Entity", "TaktScanMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.createdby", "Creator", "Entity", "TaktScanMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.createdby", "作成者", "Entity", "TaktScanMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.createdby", "创建人", "Entity", "TaktScanMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.createdby", "建立人", "Entity", "TaktScanMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.createdipaddr", "Created IP", "Entity", "TaktScanMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.createdipaddr", "作成IP", "Entity", "TaktScanMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.createdipaddr", "创建 IP", "Entity", "TaktScanMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.createdipaddr", "建立 IP", "Entity", "TaktScanMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.deletedat", "Delete time", "Entity", "TaktScanMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.deletedat", "削除日時", "Entity", "TaktScanMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.deletedat", "删除时间", "Entity", "TaktScanMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.deletedat", "刪除時間", "Entity", "TaktScanMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.deletedby", "Deleted by", "Entity", "TaktScanMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.deletedby", "削除者", "Entity", "TaktScanMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.deletedby", "删除人", "Entity", "TaktScanMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.deletedby", "刪除人", "Entity", "TaktScanMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.deletedipaddr", "Delete IP", "Entity", "TaktScanMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.deletedipaddr", "IPを削除する", "Entity", "TaktScanMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.deletedipaddr", "删除IP", "Entity", "TaktScanMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.deletedipaddr", "刪除IP", "Entity", "TaktScanMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.extfield", "Extra field", "Entity", "TaktScanMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.extfield", "拡張フィールド", "Entity", "TaktScanMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.extfield", "扩展字段", "Entity", "TaktScanMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.extfield", "擴展欄位", "Entity", "TaktScanMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.id", "Primary key ID", "Entity", "TaktScanMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.id", "主キーID", "Entity", "TaktScanMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.id", "主键 Id", "Entity", "TaktScanMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.id", "主鍵 Id", "Entity", "TaktScanMenu.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.isdeleted", "Deleted", "Entity", "TaktScanMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.isdeleted", "削除済み", "Entity", "TaktScanMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.isdeleted", "是否删除", "Entity", "TaktScanMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.isdeleted", "是否刪除", "Entity", "TaktScanMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.isenabled", "Enabled", "Entity", "TaktScanMenu.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.isenabled", "有効かどうか", "Entity", "TaktScanMenu.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.isenabled", "是否启用", "Entity", "TaktScanMenu.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.isenabled", "是否啟用", "Entity", "TaktScanMenu.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.parentid", "Parent menu Id", "Entity", "TaktScanMenu.ParentId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.parentid", "親メニュー Id", "Entity", "TaktScanMenu.ParentId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.parentid", "父菜单 Id", "Entity", "TaktScanMenu.ParentId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.parentid", "父選單 Id", "Entity", "TaktScanMenu.ParentId"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.menucode", "Menu code", "Entity", "TaktScanMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.menucode", "メニューコード", "Entity", "TaktScanMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.menucode", "菜单编码", "Entity", "TaktScanMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.menucode", "選單編碼", "Entity", "TaktScanMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.menuname", "Menu name", "Entity", "TaktScanMenu.MenuName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.menuname", "メニュー名", "Entity", "TaktScanMenu.MenuName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.menuname", "菜单名称", "Entity", "TaktScanMenu.MenuName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.menuname", "選單名稱", "Entity", "TaktScanMenu.MenuName"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.menutype", "Menu type", "Entity", "TaktScanMenu.MenuType"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.menutype", "メニュータイプ", "Entity", "TaktScanMenu.MenuType"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.menutype", "菜单类型", "Entity", "TaktScanMenu.MenuType"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.menutype", "選單類型", "Entity", "TaktScanMenu.MenuType"),
        new("en-US", "entity.field.takt_wpf_serialscan_menu.permission", "Permission code", "Entity", "TaktScanMenu.Permission"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.permission", "権限コード", "Entity", "TaktScanMenu.Permission"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.permission", "权限编码", "Entity", "TaktScanMenu.Permission"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.permission", "權限編碼", "Entity", "TaktScanMenu.Permission"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.i18nkey", "Translation key", "Entity", "TaktScanMenu.I18nKey"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.i18nkey", "多言語キー", "Entity", "TaktScanMenu.I18nKey"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.i18nkey", "多语言键", "Entity", "TaktScanMenu.I18nKey"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.i18nkey", "多語言鍵", "Entity", "TaktScanMenu.I18nKey"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.icon", "Icon", "Entity", "TaktScanMenu.Icon"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.icon", "アイコン", "Entity", "TaktScanMenu.Icon"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.icon", "图标", "Entity", "TaktScanMenu.Icon"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.icon", "圖示", "Entity", "TaktScanMenu.Icon"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.menulevel", "Menu level", "Entity", "TaktScanMenu.MenuLevel"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.menulevel", "メニュー階層", "Entity", "TaktScanMenu.MenuLevel"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.menulevel", "菜单层级", "Entity", "TaktScanMenu.MenuLevel"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.menulevel", "選單層級", "Entity", "TaktScanMenu.MenuLevel"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.menupath", "Menu path", "Entity", "TaktScanMenu.MenuPath"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.menupath", "メニューパス", "Entity", "TaktScanMenu.MenuPath"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.menupath", "菜单路径", "Entity", "TaktScanMenu.MenuPath"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.menupath", "選單路徑", "Entity", "TaktScanMenu.MenuPath"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.isleaf", "Is leaf", "Entity", "TaktScanMenu.IsLeaf"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.isleaf", "葉ノード", "Entity", "TaktScanMenu.IsLeaf"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.isleaf", "是否叶子", "Entity", "TaktScanMenu.IsLeaf"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.isleaf", "是否葉子", "Entity", "TaktScanMenu.IsLeaf"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.routepath", "Route path", "Entity", "TaktScanMenu.RoutePath"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.routepath", "ルートパス", "Entity", "TaktScanMenu.RoutePath"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.routepath", "路由路径", "Entity", "TaktScanMenu.RoutePath"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.routepath", "路由路徑", "Entity", "TaktScanMenu.RoutePath"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.isvisible", "Visible", "Entity", "TaktScanMenu.IsVisible"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.isvisible", "表示", "Entity", "TaktScanMenu.IsVisible"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.isvisible", "是否可见", "Entity", "TaktScanMenu.IsVisible"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.isvisible", "是否可見", "Entity", "TaktScanMenu.IsVisible"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.isbuiltin", "Built-in", "Entity", "TaktScanMenu.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.isbuiltin", "組み込み", "Entity", "TaktScanMenu.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.isbuiltin", "是否内置", "Entity", "TaktScanMenu.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.isbuiltin", "是否內置", "Entity", "TaktScanMenu.IsBuiltin"),


        new("en-US", "entity.field.takt_wpf_serialscan_menu.remark", "Remark", "Entity", "TaktScanMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.remark", "備考", "Entity", "TaktScanMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.remark", "备注", "Entity", "TaktScanMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.remark", "備註", "Entity", "TaktScanMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.sortorder", "Sort order", "Entity", "TaktScanMenu.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.sortorder", "並び順", "Entity", "TaktScanMenu.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.sortorder", "排序号", "Entity", "TaktScanMenu.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.sortorder", "排序號", "Entity", "TaktScanMenu.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.updatedat", "Update time", "Entity", "TaktScanMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.updatedat", "更新時間", "Entity", "TaktScanMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.updatedat", "更新时间", "Entity", "TaktScanMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.updatedat", "更新時間", "Entity", "TaktScanMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.updatedby", "Updater", "Entity", "TaktScanMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.updatedby", "更新者", "Entity", "TaktScanMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.updatedby", "更新人", "Entity", "TaktScanMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.updatedby", "更新人", "Entity", "TaktScanMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_menu.updatedipaddr", "Update IP", "Entity", "TaktScanMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_menu.updatedipaddr", "IPの更新", "Entity", "TaktScanMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_menu.updatedipaddr", "更新IP", "Entity", "TaktScanMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_menu.updatedipaddr", "更新IP", "Entity", "TaktScanMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.cpuid", "CPUID", "Entity", "TaktScanVerifyLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.cpuid", "CPUID", "Entity", "TaktScanVerifyLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.cpuid", "CPUID", "Entity", "TaktScanVerifyLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.cpuid", "CPUID", "Entity", "TaktScanVerifyLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.createdat", "Creation Time", "Entity", "TaktScanVerifyLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.createdat", "作成時間", "Entity", "TaktScanVerifyLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.createdat", "创建时间", "Entity", "TaktScanVerifyLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.createdat", "建立時間", "Entity", "TaktScanVerifyLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.createdby", "Creator", "Entity", "TaktScanVerifyLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.createdby", "作成者", "Entity", "TaktScanVerifyLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.createdby", "创建人", "Entity", "TaktScanVerifyLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.createdby", "建立人", "Entity", "TaktScanVerifyLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.createdipaddr", "Created IP", "Entity", "TaktScanVerifyLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.createdipaddr", "作成IP", "Entity", "TaktScanVerifyLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.createdipaddr", "创建 IP", "Entity", "TaktScanVerifyLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.createdipaddr", "建立 IP", "Entity", "TaktScanVerifyLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.deletedat", "Delete time", "Entity", "TaktScanVerifyLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.deletedat", "削除日時", "Entity", "TaktScanVerifyLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.deletedat", "删除时间", "Entity", "TaktScanVerifyLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.deletedat", "刪除時間", "Entity", "TaktScanVerifyLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.deletedby", "Deleted by", "Entity", "TaktScanVerifyLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.deletedby", "削除者", "Entity", "TaktScanVerifyLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.deletedby", "删除人", "Entity", "TaktScanVerifyLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.deletedby", "刪除人", "Entity", "TaktScanVerifyLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.deletedipaddr", "Delete IP", "Entity", "TaktScanVerifyLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.deletedipaddr", "IPを削除する", "Entity", "TaktScanVerifyLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.deletedipaddr", "删除IP", "Entity", "TaktScanVerifyLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.deletedipaddr", "刪除IP", "Entity", "TaktScanVerifyLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.errorcode", "Error Code", "Entity", "TaktScanVerifyLog.ErrorCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.errorcode", "エラーコード", "Entity", "TaktScanVerifyLog.ErrorCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.errorcode", "错误代码", "Entity", "TaktScanVerifyLog.ErrorCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.errorcode", "錯誤代碼", "Entity", "TaktScanVerifyLog.ErrorCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.errormsg", "Error Message", "Entity", "TaktScanVerifyLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.errormsg", "エラーメッセージ", "Entity", "TaktScanVerifyLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.errormsg", "错误消息", "Entity", "TaktScanVerifyLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.errormsg", "錯誤消息", "Entity", "TaktScanVerifyLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.extfield", "Extra field", "Entity", "TaktScanVerifyLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.extfield", "拡張フィールド", "Entity", "TaktScanVerifyLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.extfield", "扩展字段", "Entity", "TaktScanVerifyLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.extfield", "擴展欄位", "Entity", "TaktScanVerifyLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.id", "Primary key ID", "Entity", "TaktScanVerifyLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.id", "主キーID", "Entity", "TaktScanVerifyLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.id", "主键 Id", "Entity", "TaktScanVerifyLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.id", "主鍵 Id", "Entity", "TaktScanVerifyLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.isdeleted", "Deleted", "Entity", "TaktScanVerifyLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.isdeleted", "削除済み", "Entity", "TaktScanVerifyLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.isdeleted", "是否删除", "Entity", "TaktScanVerifyLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.isdeleted", "是否刪除", "Entity", "TaktScanVerifyLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.macaddr", "MAC address", "Entity", "TaktScanVerifyLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.macaddr", "MACアドレス", "Entity", "TaktScanVerifyLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.macaddr", "MAC地址", "Entity", "TaktScanVerifyLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.macaddr", "MAC地址", "Entity", "TaktScanVerifyLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.machinename", "Machine name", "Entity", "TaktScanVerifyLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.machinename", "マシン名", "Entity", "TaktScanVerifyLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.machinename", "机器名", "Entity", "TaktScanVerifyLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.machinename", "機器名", "Entity", "TaktScanVerifyLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.osuiculture", "Culture", "Entity", "TaktScanVerifyLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.osuiculture", "言語", "Entity", "TaktScanVerifyLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.osuiculture", "语言", "Entity", "TaktScanVerifyLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.osuiculture", "語言", "Entity", "TaktScanVerifyLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.remark", "Remark", "Entity", "TaktScanVerifyLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.remark", "備考", "Entity", "TaktScanVerifyLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.remark", "备注", "Entity", "TaktScanVerifyLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.remark", "備註", "Entity", "TaktScanVerifyLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.scandirection", "Scan direction", "Entity", "TaktScanVerifyLog.ScanDirection"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.scandirection", "スキャン方向", "Entity", "TaktScanVerifyLog.ScanDirection"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.scandirection", "扫描方向", "Entity", "TaktScanVerifyLog.ScanDirection"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.scandirection", "掃描方向", "Entity", "TaktScanVerifyLog.ScanDirection"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.serialno", "Barcode serial number", "Entity", "TaktScanVerifyLog.SerialNo"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.serialno", "バーコード番号", "Entity", "TaktScanVerifyLog.SerialNo"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.serialno", "条码序号", "Entity", "TaktScanVerifyLog.SerialNo"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.serialno", "條碼序號", "Entity", "TaktScanVerifyLog.SerialNo"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.smtppasswordloadstatus", "SMTP password decryption status", "Entity", "TaktScanVerifyLog.SmtpPasswordLoadStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.smtppasswordloadstatus", "SMTPパスワード復号状態", "Entity", "TaktScanVerifyLog.SmtpPasswordLoadStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.smtppasswordloadstatus", "SMTP密码解密状态", "Entity", "TaktScanVerifyLog.SmtpPasswordLoadStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.smtppasswordloadstatus", "SMTP密碼解密狀態", "Entity", "TaktScanVerifyLog.SmtpPasswordLoadStatus"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.systeminfo", "System", "Entity", "TaktScanVerifyLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.systeminfo", "システム", "Entity", "TaktScanVerifyLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.systeminfo", "系统", "Entity", "TaktScanVerifyLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.systeminfo", "系統", "Entity", "TaktScanVerifyLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.unlockexpireat", "Unlock expiration time", "Entity", "TaktScanVerifyLog.UnlockExpireAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.unlockexpireat", "ロック解除の有効期限", "Entity", "TaktScanVerifyLog.UnlockExpireAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.unlockexpireat", "解锁过期时间", "Entity", "TaktScanVerifyLog.UnlockExpireAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.unlockexpireat", "解鎖過期時間", "Entity", "TaktScanVerifyLog.UnlockExpireAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.unlockmailstatus", "Unlock email status", "Entity", "TaktScanVerifyLog.UnlockMailStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.unlockmailstatus", "解除メール状態", "Entity", "TaktScanVerifyLog.UnlockMailStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.unlockmailstatus", "解锁邮件状态", "Entity", "TaktScanVerifyLog.UnlockMailStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.unlockmailstatus", "解鎖郵件狀態", "Entity", "TaktScanVerifyLog.UnlockMailStatus"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.unlockmailto", "Unlock email recipients", "Entity", "TaktScanVerifyLog.UnlockMailTo"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.unlockmailto", "解除メール宛先", "Entity", "TaktScanVerifyLog.UnlockMailTo"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.unlockmailto", "解锁邮件收件人", "Entity", "TaktScanVerifyLog.UnlockMailTo"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.unlockmailto", "解鎖郵件收件人", "Entity", "TaktScanVerifyLog.UnlockMailTo"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.unlockpassword", "Unlock password", "Entity", "TaktScanVerifyLog.UnlockPassword"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.unlockpassword", "解除パスワード", "Entity", "TaktScanVerifyLog.UnlockPassword"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.unlockpassword", "解锁密码", "Entity", "TaktScanVerifyLog.UnlockPassword"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.unlockpassword", "解鎖密碼", "Entity", "TaktScanVerifyLog.UnlockPassword"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.unlockusedat", "Unlock usage time", "Entity", "TaktScanVerifyLog.UnlockUsedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.unlockusedat", "ロック解除の使用時間", "Entity", "TaktScanVerifyLog.UnlockUsedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.unlockusedat", "解锁使用时间", "Entity", "TaktScanVerifyLog.UnlockUsedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.unlockusedat", "解鎖使用時間", "Entity", "TaktScanVerifyLog.UnlockUsedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.updatedat", "Update time", "Entity", "TaktScanVerifyLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.updatedat", "更新時間", "Entity", "TaktScanVerifyLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.updatedat", "更新时间", "Entity", "TaktScanVerifyLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.updatedat", "更新時間", "Entity", "TaktScanVerifyLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.updatedby", "Updater", "Entity", "TaktScanVerifyLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.updatedby", "更新者", "Entity", "TaktScanVerifyLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.updatedby", "更新人", "Entity", "TaktScanVerifyLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.updatedby", "更新人", "Entity", "TaktScanVerifyLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_verifylog.updatedipaddr", "Update IP", "Entity", "TaktScanVerifyLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_verifylog.updatedipaddr", "IPの更新", "Entity", "TaktScanVerifyLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_verifylog.updatedipaddr", "更新IP", "Entity", "TaktScanVerifyLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_verifylog.updatedipaddr", "更新IP", "Entity", "TaktScanVerifyLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.createdat", "Creation Time", "Entity", "TaktScanRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.createdat", "作成時間", "Entity", "TaktScanRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.createdat", "创建时间", "Entity", "TaktScanRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.createdat", "建立時間", "Entity", "TaktScanRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.createdby", "Creator", "Entity", "TaktScanRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.createdby", "作成者", "Entity", "TaktScanRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.createdby", "创建人", "Entity", "TaktScanRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.createdby", "建立人", "Entity", "TaktScanRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.createdipaddr", "Created IP", "Entity", "TaktScanRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.createdipaddr", "作成IP", "Entity", "TaktScanRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.createdipaddr", "创建 IP", "Entity", "TaktScanRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.createdipaddr", "建立 IP", "Entity", "TaktScanRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.deletedat", "Delete time", "Entity", "TaktScanRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.deletedat", "削除日時", "Entity", "TaktScanRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.deletedat", "删除时间", "Entity", "TaktScanRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.deletedat", "刪除時間", "Entity", "TaktScanRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.deletedby", "Deleted by", "Entity", "TaktScanRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.deletedby", "削除者", "Entity", "TaktScanRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.deletedby", "删除人", "Entity", "TaktScanRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.deletedby", "刪除人", "Entity", "TaktScanRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.deletedipaddr", "Delete IP", "Entity", "TaktScanRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.deletedipaddr", "IPを削除する", "Entity", "TaktScanRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.deletedipaddr", "删除IP", "Entity", "TaktScanRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.deletedipaddr", "刪除IP", "Entity", "TaktScanRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.extfield", "Extra field", "Entity", "TaktScanRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.extfield", "拡張フィールド", "Entity", "TaktScanRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.extfield", "扩展字段", "Entity", "TaktScanRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.extfield", "擴展欄位", "Entity", "TaktScanRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.id", "Primary key ID", "Entity", "TaktScanRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.id", "主キーID", "Entity", "TaktScanRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.id", "主键 Id", "Entity", "TaktScanRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.id", "主鍵 Id", "Entity", "TaktScanRole.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.isbuiltin", "Built-in", "Entity", "TaktScanRole.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.isbuiltin", "組み込みかどうか", "Entity", "TaktScanRole.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.isbuiltin", "是否内置", "Entity", "TaktScanRole.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.isbuiltin", "是否內置", "Entity", "TaktScanRole.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.isdeleted", "Deleted", "Entity", "TaktScanRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.isdeleted", "削除済み", "Entity", "TaktScanRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.isdeleted", "是否删除", "Entity", "TaktScanRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.isdeleted", "是否刪除", "Entity", "TaktScanRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.isenabled", "Enabled", "Entity", "TaktScanRole.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.isenabled", "有効かどうか", "Entity", "TaktScanRole.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.isenabled", "是否启用", "Entity", "TaktScanRole.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.isenabled", "是否啟用", "Entity", "TaktScanRole.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.remark", "Remark", "Entity", "TaktScanRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.remark", "備考", "Entity", "TaktScanRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.remark", "备注", "Entity", "TaktScanRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.remark", "備註", "Entity", "TaktScanRole.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.rolecode", "Role Code", "Entity", "TaktScanRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.rolecode", "ロールコード", "Entity", "TaktScanRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.rolecode", "角色编码", "Entity", "TaktScanRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.rolecode", "角色編碼", "Entity", "TaktScanRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.rolename", "Role name", "Entity", "TaktScanRole.RoleName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.rolename", "ロール名", "Entity", "TaktScanRole.RoleName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.rolename", "角色名称", "Entity", "TaktScanRole.RoleName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.rolename", "角色名稱", "Entity", "TaktScanRole.RoleName"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.sortorder", "Sort order", "Entity", "TaktScanRole.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.sortorder", "並び順", "Entity", "TaktScanRole.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.sortorder", "排序号", "Entity", "TaktScanRole.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.sortorder", "排序號", "Entity", "TaktScanRole.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.updatedat", "Update time", "Entity", "TaktScanRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.updatedat", "更新時間", "Entity", "TaktScanRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.updatedat", "更新时间", "Entity", "TaktScanRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.updatedat", "更新時間", "Entity", "TaktScanRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.updatedby", "Updater", "Entity", "TaktScanRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.updatedby", "更新者", "Entity", "TaktScanRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.updatedby", "更新人", "Entity", "TaktScanRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.updatedby", "更新人", "Entity", "TaktScanRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_role.updatedipaddr", "Update IP", "Entity", "TaktScanRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_role.updatedipaddr", "IPの更新", "Entity", "TaktScanRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_role.updatedipaddr", "更新IP", "Entity", "TaktScanRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_role.updatedipaddr", "更新IP", "Entity", "TaktScanRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.createdat", "Creation Time", "Entity", "TaktScanRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.createdat", "作成時間", "Entity", "TaktScanRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.createdat", "创建时间", "Entity", "TaktScanRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.createdat", "建立時間", "Entity", "TaktScanRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.createdby", "Creator", "Entity", "TaktScanRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.createdby", "作成者", "Entity", "TaktScanRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.createdby", "创建人", "Entity", "TaktScanRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.createdby", "建立人", "Entity", "TaktScanRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.createdipaddr", "Created IP", "Entity", "TaktScanRoleMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.createdipaddr", "作成IP", "Entity", "TaktScanRoleMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.createdipaddr", "创建 IP", "Entity", "TaktScanRoleMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.createdipaddr", "建立 IP", "Entity", "TaktScanRoleMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.deletedat", "Delete time", "Entity", "TaktScanRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.deletedat", "削除日時", "Entity", "TaktScanRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.deletedat", "删除时间", "Entity", "TaktScanRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.deletedat", "刪除時間", "Entity", "TaktScanRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.deletedby", "Deleted by", "Entity", "TaktScanRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.deletedby", "削除者", "Entity", "TaktScanRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.deletedby", "删除人", "Entity", "TaktScanRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.deletedby", "刪除人", "Entity", "TaktScanRoleMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.deletedipaddr", "Delete IP", "Entity", "TaktScanRoleMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.deletedipaddr", "IPを削除する", "Entity", "TaktScanRoleMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.deletedipaddr", "删除IP", "Entity", "TaktScanRoleMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.deletedipaddr", "刪除IP", "Entity", "TaktScanRoleMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.extfield", "Extra field", "Entity", "TaktScanRoleMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.extfield", "拡張フィールド", "Entity", "TaktScanRoleMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.extfield", "扩展字段", "Entity", "TaktScanRoleMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.extfield", "擴展欄位", "Entity", "TaktScanRoleMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.id", "Primary key ID", "Entity", "TaktScanRoleMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.id", "主キーID", "Entity", "TaktScanRoleMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.id", "主键 Id", "Entity", "TaktScanRoleMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.id", "主鍵 Id", "Entity", "TaktScanRoleMenu.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.isdeleted", "Deleted", "Entity", "TaktScanRoleMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.isdeleted", "削除済み", "Entity", "TaktScanRoleMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.isdeleted", "是否删除", "Entity", "TaktScanRoleMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.isdeleted", "是否刪除", "Entity", "TaktScanRoleMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.isgranted", "Granted", "Entity", "TaktScanRoleMenu.IsGranted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.isgranted", "付与済みかどうか", "Entity", "TaktScanRoleMenu.IsGranted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.isgranted", "是否授予", "Entity", "TaktScanRoleMenu.IsGranted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.isgranted", "是否授予", "Entity", "TaktScanRoleMenu.IsGranted"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.menucode", "Menu code", "Entity", "TaktScanRoleMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.menucode", "メニューコード", "Entity", "TaktScanRoleMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.menucode", "菜单编码", "Entity", "TaktScanRoleMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.menucode", "選單編碼", "Entity", "TaktScanRoleMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.remark", "Remark", "Entity", "TaktScanRoleMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.remark", "備考", "Entity", "TaktScanRoleMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.remark", "备注", "Entity", "TaktScanRoleMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.remark", "備註", "Entity", "TaktScanRoleMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.rolecode", "Role Code", "Entity", "TaktScanRoleMenu.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.rolecode", "ロールコード", "Entity", "TaktScanRoleMenu.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.rolecode", "角色编码", "Entity", "TaktScanRoleMenu.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.rolecode", "角色編碼", "Entity", "TaktScanRoleMenu.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.updatedat", "Update time", "Entity", "TaktScanRoleMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.updatedat", "更新時間", "Entity", "TaktScanRoleMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.updatedat", "更新时间", "Entity", "TaktScanRoleMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.updatedat", "更新時間", "Entity", "TaktScanRoleMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.updatedby", "Updater", "Entity", "TaktScanRoleMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.updatedby", "更新者", "Entity", "TaktScanRoleMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.updatedby", "更新人", "Entity", "TaktScanRoleMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.updatedby", "更新人", "Entity", "TaktScanRoleMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_rolemenu.updatedipaddr", "Update IP", "Entity", "TaktScanRoleMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_rolemenu.updatedipaddr", "IPの更新", "Entity", "TaktScanRoleMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktScanRoleMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktScanRoleMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.createdat", "Creation Time", "Entity", "TaktScanTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.createdat", "作成時間", "Entity", "TaktScanTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.createdat", "创建时间", "Entity", "TaktScanTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.createdat", "建立時間", "Entity", "TaktScanTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.createdby", "Creator", "Entity", "TaktScanTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.createdby", "作成者", "Entity", "TaktScanTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.createdby", "创建人", "Entity", "TaktScanTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.createdby", "建立人", "Entity", "TaktScanTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.createdipaddr", "Created IP", "Entity", "TaktScanTranslation.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.createdipaddr", "作成IP", "Entity", "TaktScanTranslation.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.createdipaddr", "创建 IP", "Entity", "TaktScanTranslation.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.createdipaddr", "建立 IP", "Entity", "TaktScanTranslation.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.deletedat", "Delete time", "Entity", "TaktScanTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.deletedat", "削除日時", "Entity", "TaktScanTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.deletedat", "删除时间", "Entity", "TaktScanTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.deletedat", "刪除時間", "Entity", "TaktScanTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.deletedby", "Deleted by", "Entity", "TaktScanTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.deletedby", "削除者", "Entity", "TaktScanTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.deletedby", "删除人", "Entity", "TaktScanTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.deletedby", "刪除人", "Entity", "TaktScanTranslation.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.deletedipaddr", "Delete IP", "Entity", "TaktScanTranslation.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.deletedipaddr", "IPを削除する", "Entity", "TaktScanTranslation.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.deletedipaddr", "删除IP", "Entity", "TaktScanTranslation.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.deletedipaddr", "刪除IP", "Entity", "TaktScanTranslation.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.description", "Description", "Entity", "TaktScanTranslation.Description"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.description", "説明", "Entity", "TaktScanTranslation.Description"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.description", "说明", "Entity", "TaktScanTranslation.Description"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.description", "說明", "Entity", "TaktScanTranslation.Description"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.extfield", "Extra field", "Entity", "TaktScanTranslation.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.extfield", "拡張フィールド", "Entity", "TaktScanTranslation.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.extfield", "扩展字段", "Entity", "TaktScanTranslation.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.extfield", "擴展欄位", "Entity", "TaktScanTranslation.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.id", "Primary key ID", "Entity", "TaktScanTranslation.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.id", "主キーID", "Entity", "TaktScanTranslation.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.id", "主键 Id", "Entity", "TaktScanTranslation.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.id", "主鍵 Id", "Entity", "TaktScanTranslation.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.isdeleted", "Deleted", "Entity", "TaktScanTranslation.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.isdeleted", "削除済み", "Entity", "TaktScanTranslation.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.isdeleted", "是否删除", "Entity", "TaktScanTranslation.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.isdeleted", "是否刪除", "Entity", "TaktScanTranslation.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.culturecode", "Culture Code", "Entity", "TaktScanTranslation.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.culturecode", "言語コード", "Entity", "TaktScanTranslation.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.culturecode", "语言代码", "Entity", "TaktScanTranslation.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.culturecode", "語言代碼", "Entity", "TaktScanTranslation.CultureCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.module", "Module", "Entity", "TaktScanTranslation.Module"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.module", "モジュール", "Entity", "TaktScanTranslation.Module"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.module", "模块", "Entity", "TaktScanTranslation.Module"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.module", "模組", "Entity", "TaktScanTranslation.Module"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.remark", "Remark", "Entity", "TaktScanTranslation.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.remark", "備考", "Entity", "TaktScanTranslation.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.remark", "备注", "Entity", "TaktScanTranslation.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.remark", "備註", "Entity", "TaktScanTranslation.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.sortorder", "Sort order", "Entity", "TaktScanTranslation.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.sortorder", "並び順", "Entity", "TaktScanTranslation.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.sortorder", "排序号", "Entity", "TaktScanTranslation.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.sortorder", "排序號", "Entity", "TaktScanTranslation.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.transkey", "Translation Key", "Entity", "TaktScanTranslation.TransKey"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.transkey", "翻訳キー", "Entity", "TaktScanTranslation.TransKey"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.transkey", "翻译键", "Entity", "TaktScanTranslation.TransKey"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.transkey", "翻譯鍵", "Entity", "TaktScanTranslation.TransKey"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.transvalue", "Translation Value", "Entity", "TaktScanTranslation.TransValue"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.transvalue", "翻訳値", "Entity", "TaktScanTranslation.TransValue"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.transvalue", "翻译值", "Entity", "TaktScanTranslation.TransValue"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.transvalue", "翻譯值", "Entity", "TaktScanTranslation.TransValue"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.updatedat", "Update time", "Entity", "TaktScanTranslation.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.updatedat", "更新時間", "Entity", "TaktScanTranslation.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.updatedat", "更新时间", "Entity", "TaktScanTranslation.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.updatedat", "更新時間", "Entity", "TaktScanTranslation.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.updatedby", "Updater", "Entity", "TaktScanTranslation.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.updatedby", "更新者", "Entity", "TaktScanTranslation.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.updatedby", "更新人", "Entity", "TaktScanTranslation.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.updatedby", "更新人", "Entity", "TaktScanTranslation.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_translation.updatedipaddr", "Update IP", "Entity", "TaktScanTranslation.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_translation.updatedipaddr", "IPの更新", "Entity", "TaktScanTranslation.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_translation.updatedipaddr", "更新IP", "Entity", "TaktScanTranslation.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_translation.updatedipaddr", "更新IP", "Entity", "TaktScanTranslation.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.avatar", "Avatar", "Entity", "TaktScanUser.Avatar"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.avatar", "アバター", "Entity", "TaktScanUser.Avatar"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.avatar", "头像", "Entity", "TaktScanUser.Avatar"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.avatar", "頭像", "Entity", "TaktScanUser.Avatar"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.createdat", "Creation Time", "Entity", "TaktScanUser.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.createdat", "作成時間", "Entity", "TaktScanUser.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.createdat", "创建时间", "Entity", "TaktScanUser.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.createdat", "建立時間", "Entity", "TaktScanUser.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.createdby", "Creator", "Entity", "TaktScanUser.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.createdby", "作成者", "Entity", "TaktScanUser.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.createdby", "创建人", "Entity", "TaktScanUser.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.createdby", "建立人", "Entity", "TaktScanUser.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.createdipaddr", "Created IP", "Entity", "TaktScanUser.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.createdipaddr", "作成IP", "Entity", "TaktScanUser.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.createdipaddr", "创建 IP", "Entity", "TaktScanUser.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.createdipaddr", "建立 IP", "Entity", "TaktScanUser.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.deletedat", "Delete time", "Entity", "TaktScanUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.deletedat", "削除日時", "Entity", "TaktScanUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.deletedat", "删除时间", "Entity", "TaktScanUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.deletedat", "刪除時間", "Entity", "TaktScanUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.deletedby", "Deleted by", "Entity", "TaktScanUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.deletedby", "削除者", "Entity", "TaktScanUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.deletedby", "删除人", "Entity", "TaktScanUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.deletedby", "刪除人", "Entity", "TaktScanUser.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.deletedipaddr", "Delete IP", "Entity", "TaktScanUser.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.deletedipaddr", "IPを削除する", "Entity", "TaktScanUser.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.deletedipaddr", "删除IP", "Entity", "TaktScanUser.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.deletedipaddr", "刪除IP", "Entity", "TaktScanUser.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.email", "Email address", "Entity", "TaktScanUser.Email"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.email", "メールアドレス", "Entity", "TaktScanUser.Email"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.email", "邮件地址", "Entity", "TaktScanUser.Email"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.email", "郵件地址", "Entity", "TaktScanUser.Email"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.displayname", "Display name", "Entity", "TaktScanUser.DisplayName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.displayname", "表示名", "Entity", "TaktScanUser.DisplayName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.displayname", "显示名称", "Entity", "TaktScanUser.DisplayName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.displayname", "顯示名稱", "Entity", "TaktScanUser.DisplayName"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.extfield", "Extra field", "Entity", "TaktScanUser.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.extfield", "拡張フィールド", "Entity", "TaktScanUser.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.extfield", "扩展字段", "Entity", "TaktScanUser.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.extfield", "擴展欄位", "Entity", "TaktScanUser.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.id", "Primary key ID", "Entity", "TaktScanUser.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.id", "主キーID", "Entity", "TaktScanUser.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.id", "主键 Id", "Entity", "TaktScanUser.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.id", "主鍵 Id", "Entity", "TaktScanUser.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.isbuiltin", "Built-in", "Entity", "TaktScanUser.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.isbuiltin", "組み込みかどうか", "Entity", "TaktScanUser.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.isbuiltin", "是否内置", "Entity", "TaktScanUser.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.isbuiltin", "是否內置", "Entity", "TaktScanUser.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.isdeleted", "Deleted", "Entity", "TaktScanUser.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.isdeleted", "削除済み", "Entity", "TaktScanUser.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.isdeleted", "是否删除", "Entity", "TaktScanUser.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.isdeleted", "是否刪除", "Entity", "TaktScanUser.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.isenabled", "Enabled", "Entity", "TaktScanUser.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.isenabled", "有効かどうか", "Entity", "TaktScanUser.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.isenabled", "是否启用", "Entity", "TaktScanUser.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.isenabled", "是否啟用", "Entity", "TaktScanUser.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.passwordhash", "Password hash", "Entity", "TaktScanUser.PasswordHash"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.passwordhash", "パスワードハッシュ", "Entity", "TaktScanUser.PasswordHash"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.passwordhash", "密码哈希", "Entity", "TaktScanUser.PasswordHash"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.passwordhash", "密碼雜湊", "Entity", "TaktScanUser.PasswordHash"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.remark", "Remark", "Entity", "TaktScanUser.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.remark", "備考", "Entity", "TaktScanUser.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.remark", "备注", "Entity", "TaktScanUser.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.remark", "備註", "Entity", "TaktScanUser.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.sortorder", "Sort order", "Entity", "TaktScanUser.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.sortorder", "並び順", "Entity", "TaktScanUser.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.sortorder", "排序号", "Entity", "TaktScanUser.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.sortorder", "排序號", "Entity", "TaktScanUser.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.updatedat", "Update time", "Entity", "TaktScanUser.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.updatedat", "更新時間", "Entity", "TaktScanUser.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.updatedat", "更新时间", "Entity", "TaktScanUser.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.updatedat", "更新時間", "Entity", "TaktScanUser.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.updatedby", "Updater", "Entity", "TaktScanUser.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.updatedby", "更新者", "Entity", "TaktScanUser.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.updatedby", "更新人", "Entity", "TaktScanUser.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.updatedby", "更新人", "Entity", "TaktScanUser.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.updatedipaddr", "Update IP", "Entity", "TaktScanUser.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.updatedipaddr", "IPの更新", "Entity", "TaktScanUser.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.updatedipaddr", "更新IP", "Entity", "TaktScanUser.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.updatedipaddr", "更新IP", "Entity", "TaktScanUser.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.username", "User code", "Entity", "TaktScanUser.UserName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.username", "ユーザーコード", "Entity", "TaktScanUser.UserName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.username", "用户编码", "Entity", "TaktScanUser.UserName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.username", "用戶編碼", "Entity", "TaktScanUser.UserName"),

        new("en-US", "entity.field.takt_wpf_serialscan_user.usertype", "User type", "Entity", "TaktScanUser.UserType"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_user.usertype", "ユーザータイプ", "Entity", "TaktScanUser.UserType"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_user.usertype", "用户类型", "Entity", "TaktScanUser.UserType"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_user.usertype", "用戶類型", "Entity", "TaktScanUser.UserType"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.createdat", "Creation Time", "Entity", "TaktScanUserRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.createdat", "作成時間", "Entity", "TaktScanUserRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.createdat", "创建时间", "Entity", "TaktScanUserRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.createdat", "建立時間", "Entity", "TaktScanUserRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.createdby", "Creator", "Entity", "TaktScanUserRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.createdby", "作成者", "Entity", "TaktScanUserRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.createdby", "创建人", "Entity", "TaktScanUserRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.createdby", "建立人", "Entity", "TaktScanUserRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.createdipaddr", "Created IP", "Entity", "TaktScanUserRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.createdipaddr", "作成IP", "Entity", "TaktScanUserRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.createdipaddr", "创建 IP", "Entity", "TaktScanUserRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.createdipaddr", "建立 IP", "Entity", "TaktScanUserRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.deletedat", "Delete time", "Entity", "TaktScanUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.deletedat", "削除日時", "Entity", "TaktScanUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.deletedat", "删除时间", "Entity", "TaktScanUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.deletedat", "刪除時間", "Entity", "TaktScanUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.deletedby", "Deleted by", "Entity", "TaktScanUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.deletedby", "削除者", "Entity", "TaktScanUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.deletedby", "删除人", "Entity", "TaktScanUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.deletedby", "刪除人", "Entity", "TaktScanUserRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.deletedipaddr", "Delete IP", "Entity", "TaktScanUserRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.deletedipaddr", "IPを削除する", "Entity", "TaktScanUserRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.deletedipaddr", "删除IP", "Entity", "TaktScanUserRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.deletedipaddr", "刪除IP", "Entity", "TaktScanUserRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.extfield", "Extra field", "Entity", "TaktScanUserRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.extfield", "拡張フィールド", "Entity", "TaktScanUserRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.extfield", "扩展字段", "Entity", "TaktScanUserRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.extfield", "擴展欄位", "Entity", "TaktScanUserRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.id", "Primary key ID", "Entity", "TaktScanUserRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.id", "主キーID", "Entity", "TaktScanUserRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.id", "主键 Id", "Entity", "TaktScanUserRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.id", "主鍵 Id", "Entity", "TaktScanUserRole.Id"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.isdeleted", "Deleted", "Entity", "TaktScanUserRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.isdeleted", "削除済み", "Entity", "TaktScanUserRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.isdeleted", "是否删除", "Entity", "TaktScanUserRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.isdeleted", "是否刪除", "Entity", "TaktScanUserRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.remark", "Remark", "Entity", "TaktScanUserRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.remark", "備考", "Entity", "TaktScanUserRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.remark", "备注", "Entity", "TaktScanUserRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.remark", "備註", "Entity", "TaktScanUserRole.Remark"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.rolecode", "Role Code", "Entity", "TaktScanUserRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.rolecode", "ロールコード", "Entity", "TaktScanUserRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.rolecode", "角色编码", "Entity", "TaktScanUserRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.rolecode", "角色編碼", "Entity", "TaktScanUserRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.updatedat", "Update time", "Entity", "TaktScanUserRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.updatedat", "更新時間", "Entity", "TaktScanUserRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.updatedat", "更新时间", "Entity", "TaktScanUserRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.updatedat", "更新時間", "Entity", "TaktScanUserRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.updatedby", "Updater", "Entity", "TaktScanUserRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.updatedby", "更新者", "Entity", "TaktScanUserRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.updatedby", "更新人", "Entity", "TaktScanUserRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.updatedby", "更新人", "Entity", "TaktScanUserRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.updatedipaddr", "Update IP", "Entity", "TaktScanUserRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.updatedipaddr", "IPの更新", "Entity", "TaktScanUserRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.updatedipaddr", "更新IP", "Entity", "TaktScanUserRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.updatedipaddr", "更新IP", "Entity", "TaktScanUserRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialscan_userrole.username", "User code", "Entity", "TaktScanUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_serialscan_userrole.username", "ユーザーコード", "Entity", "TaktScanUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_serialscan_userrole.username", "用户编码", "Entity", "TaktScanUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_serialscan_userrole.username", "用戶編碼", "Entity", "TaktScanUserRole.UserName"),


        new("en-US", "entity.role.enduser", "End user", "User", "角色用户"),
        new("ja-JP", "entity.role.enduser", "エンドユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.enduser", "终端用户", "User", "角色用户"),
        new("zh-HK", "entity.role.enduser", "終端用戶", "User", "角色用户"),

        new("en-US", "entity.role.guest", "Guest user", "User", "角色用户"),
        new("ja-JP", "entity.role.guest", "ゲストユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.guest", "来宾用户", "User", "角色用户"),
        new("zh-HK", "entity.role.guest", "來賓用戶", "User", "角色用户"),

        new("en-US", "entity.role.super", "Super user", "User", "角色用户"),
        new("ja-JP", "entity.role.super", "スーパーユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.super", "超级用户", "User", "角色用户"),
        new("zh-HK", "entity.role.super", "超級用戶", "User", "角色用户"),

        new("en-US", "entity.table.dtasset_invlb", "Transportation Method List", "Entity", "TaktDtassetInvLb"),
        new("ja-JP", "entity.table.dtasset_invlb", "輸送手段表", "Entity", "TaktDtassetInvLb"),
        new("zh-CN", "entity.table.dtasset_invlb", "运输方式表", "Entity", "TaktDtassetInvLb"),
        new("zh-HK", "entity.table.dtasset_invlb", "運輸方式表", "Entity", "TaktDtassetInvLb"),

        new("en-US", "entity.table.dtasset_invmb", "Material table", "Entity", "TaktDtassetInvMb"),
        new("ja-JP", "entity.table.dtasset_invmb", "資材表", "Entity", "TaktDtassetInvMb"),
        new("zh-CN", "entity.table.dtasset_invmb", "物料表", "Entity", "TaktDtassetInvMb"),
        new("zh-HK", "entity.table.dtasset_invmb", "物料表", "Entity", "TaktDtassetInvMb"),

        new("en-US", "entity.table.dtasset_invxb", "Shipping destination table", "Entity", "TaktDtassetInvXb"),
        new("ja-JP", "entity.table.dtasset_invxb", "仕向テーブル", "Entity", "TaktDtassetInvXb"),
        new("zh-CN", "entity.table.dtasset_invxb", "仕向表", "Entity", "TaktDtassetInvXb"),
        new("zh-HK", "entity.table.dtasset_invxb", "仕向表", "Entity", "TaktDtassetInvXb"),

        new("en-US", "entity.table.dtasset_scanner_all", "Scan the inbound and outbound Header", "Entity", "TaktDtassetScannerAll"),
        new("ja-JP", "entity.table.dtasset_scanner_all", "入出庫ヘッダをスキャンする", "Entity", "TaktDtassetScannerAll"),
        new("zh-CN", "entity.table.dtasset_scanner_all", "扫描出入库主表", "Entity", "TaktDtassetScannerAll"),
        new("zh-HK", "entity.table.dtasset_scanner_all", "掃描出入庫主表", "Entity", "TaktDtassetScannerAll"),

        new("en-US", "entity.table.dtasset_scanner_in", "Warehousing expansion details table", "Entity", "TaktDtassetScannerIn"),
        new("ja-JP", "entity.table.dtasset_scanner_in", "入庫展開明細表", "Entity", "TaktDtassetScannerIn"),
        new("zh-CN", "entity.table.dtasset_scanner_in", "入库展开明细表", "Entity", "TaktDtassetScannerIn"),
        new("zh-HK", "entity.table.dtasset_scanner_in", "入庫展開明細表", "Entity", "TaktDtassetScannerIn"),

        new("en-US", "entity.table.dtasset_scanner_in_sub", "Inbound summary", "Entity", "TaktDtassetScannerInSub"),
        new("ja-JP", "entity.table.dtasset_scanner_in_sub", "入庫集計表", "Entity", "TaktDtassetScannerInSub"),
        new("zh-CN", "entity.table.dtasset_scanner_in_sub", "入库汇总表", "Entity", "TaktDtassetScannerInSub"),
        new("zh-HK", "entity.table.dtasset_scanner_in_sub", "入庫匯總表", "Entity", "TaktDtassetScannerInSub"),

        new("en-US", "entity.table.dtasset_scanner_out", "Outbound warehouse expansion details list", "Entity", "TaktDtassetScannerOut"),
        new("ja-JP", "entity.table.dtasset_scanner_out", "アウトバウンド倉庫拡張詳細リスト", "Entity", "TaktDtassetScannerOut"),
        new("zh-CN", "entity.table.dtasset_scanner_out", "出库展开明细表", "Entity", "TaktDtassetScannerOut"),
        new("zh-HK", "entity.table.dtasset_scanner_out", "出庫展開明細表", "Entity", "TaktDtassetScannerOut"),

        new("en-US", "entity.table.dtasset_scanner_out_sub", "Outbound summary", "Entity", "TaktDtassetScannerOutSub"),
        new("ja-JP", "entity.table.dtasset_scanner_out_sub", "出庫集計表", "Entity", "TaktDtassetScannerOutSub"),
        new("zh-CN", "entity.table.dtasset_scanner_out_sub", "出库汇总表", "Entity", "TaktDtassetScannerOutSub"),
        new("zh-HK", "entity.table.dtasset_scanner_out_sub", "出庫匯總表", "Entity", "TaktDtassetScannerOutSub"),

        new("en-US", "entity.table.takt_wpf_serialscan_culture", "Culture Information Table", "Entity", "TaktScanCulture"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_culture", "言語情報表", "Entity", "TaktScanCulture"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_culture", "语言信息表", "Entity", "TaktScanCulture"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_culture", "語言資訊表", "Entity", "TaktScanCulture"),

        new("en-US", "entity.table.takt_wpf_serialscan_operlog", "Operation log table", "Entity", "TaktScanOperLog"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_operlog", "操作ログテーブル", "Entity", "TaktScanOperLog"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_operlog", "操作日志表", "Entity", "TaktScanOperLog"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_operlog", "操作日誌表", "Entity", "TaktScanOperLog"),

        new("en-US", "entity.table.takt_wpf_serialscan_menu", "Menu information table", "Entity", "TaktScanMenu"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_menu", "メニュー情報表", "Entity", "TaktScanMenu"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_menu", "系统菜单表", "Entity", "TaktScanMenu"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_menu", "系統選單表", "Entity", "TaktScanMenu"),

        new("en-US", "entity.table.takt_wpf_serialscan_verifylog", "Process log table", "Entity", "TaktScanVerifyLog"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_verifylog", "検証ログテーブル", "Entity", "TaktScanVerifyLog"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_verifylog", "验证日志表", "Entity", "TaktScanVerifyLog"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_verifylog", "驗證日誌表", "Entity", "TaktScanVerifyLog"),

        new("en-US", "entity.table.takt_wpf_serialscan_role", "Role information table", "Entity", "TaktScanRole"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_role", "ロール情報テーブル", "Entity", "TaktScanRole"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_role", "系统角色表", "Entity", "TaktScanRole"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_role", "系統角色表", "Entity", "TaktScanRole"),

        new("en-US", "entity.table.takt_wpf_serialscan_rolemenu", "Role Menus table", "Entity", "TaktScanRoleMenu"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_rolemenu", "ロールメニュー表", "Entity", "TaktScanRoleMenu"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_rolemenu", "角色菜单表", "Entity", "TaktScanRoleMenu"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_rolemenu", "角色選單表", "Entity", "TaktScanRoleMenu"),

        new("en-US", "entity.table.takt_wpf_serialscan_translation", "Translation information table", "Entity", "TaktScanTranslation"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_translation", "翻訳情報テーブル", "Entity", "TaktScanTranslation"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_translation", "翻译信息表", "Entity", "TaktScanTranslation"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_translation", "翻譯資訊表", "Entity", "TaktScanTranslation"),

        new("en-US", "entity.table.takt_wpf_serialscan_user", "User information table", "Entity", "TaktScanUser"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_user", "ユーザー情報表", "Entity", "TaktScanUser"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_user", "系统用户表", "Entity", "TaktScanUser"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_user", "系統用戶表", "Entity", "TaktScanUser"),

        new("en-US", "entity.table.takt_wpf_serialscan_userrole", "User Roles table", "Entity", "TaktScanUserRole"),
        new("ja-JP", "entity.table.takt_wpf_serialscan_userrole", "ユーザーロールテーブル", "Entity", "TaktScanUserRole"),
        new("zh-CN", "entity.table.takt_wpf_serialscan_userrole", "角色用户表", "Entity", "TaktScanUserRole"),
        new("zh-HK", "entity.table.takt_wpf_serialscan_userrole", "角色用戶表", "Entity", "TaktScanUserRole"),

        new("en-US", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100313", "100313", "User", "用户显示名称"),

        new("en-US", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100315", "100315", "User", "用户显示名称"),

        new("en-US", "entity.user.admin", "Administrator", "User", "用户显示名称"),
        new("ja-JP", "entity.user.admin", "管理者", "User", "用户显示名称"),
        new("zh-CN", "entity.user.admin", "管理员", "User", "用户显示名称"),
        new("zh-HK", "entity.user.admin", "管理員", "User", "用户显示名称"),

        new("en-US", "entity.user.guest", "Guest user", "User", "用户显示名称"),
        new("ja-JP", "entity.user.guest", "ゲストユーザー", "User", "用户显示名称"),
        new("zh-CN", "entity.user.guest", "来宾用户", "User", "用户显示名称"),
        new("zh-HK", "entity.user.guest", "來賓用戶", "User", "用户显示名称"),

        new("en-US", "culture.name.en_us", "English", "Culture", "语言名称"),
        new("ja-JP", "culture.name.en_us", "英語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.en_us", "英语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.en_us", "英語", "Culture", "语言名称"),

        new("en-US", "culture.name.ja_jp", "Japanese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.ja_jp", "日本語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.ja_jp", "日语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.ja_jp", "日語", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_cn", "Simplified Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_cn", "簡体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_cn", "简体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_cn", "簡體中文", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_hk", "Traditional Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_hk", "繁体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_hk", "繁体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_hk", "繁體中文", "Culture", "语言名称"),


        new("en-US", "dict.currency.usd", "USD - US dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.usd", "USD - 米ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.usd", "USD - 美元", "Dict", "货币"),
        new("zh-HK", "dict.currency.usd", "USD - 美元", "Dict", "货币"),

        new("en-US", "dict.currency.cny", "CNY - Chinese yuan", "Dict", "货币"),
        new("ja-JP", "dict.currency.cny", "CNY - 人民元", "Dict", "货币"),
        new("zh-CN", "dict.currency.cny", "CNY - 人民币", "Dict", "货币"),
        new("zh-HK", "dict.currency.cny", "CNY - 人民幣", "Dict", "货币"),

        new("en-US", "dict.currency.jpy", "JPY - Japanese yen", "Dict", "货币"),
        new("ja-JP", "dict.currency.jpy", "JPY - 日本円", "Dict", "货币"),
        new("zh-CN", "dict.currency.jpy", "JPY - 日元", "Dict", "货币"),
        new("zh-HK", "dict.currency.jpy", "JPY - 日圓", "Dict", "货币"),

        new("en-US", "dict.currency.hkd", "HKD - Hong Kong dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.hkd", "HKD - 香港ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),
        new("zh-HK", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),

        new("en-US", "dict.currency.eur", "EUR - Euro", "Dict", "货币"),
        new("ja-JP", "dict.currency.eur", "EUR - ユーロ", "Dict", "货币"),
        new("zh-CN", "dict.currency.eur", "EUR - 欧元", "Dict", "货币"),
        new("zh-HK", "dict.currency.eur", "EUR - 歐元", "Dict", "货币"),

        new("en-US", "dict.currency.gbp", "GBP - British pound", "Dict", "货币"),
        new("ja-JP", "dict.currency.gbp", "GBP - 英ポンド", "Dict", "货币"),
        new("zh-CN", "dict.currency.gbp", "GBP - 英镑", "Dict", "货币"),
        new("zh-HK", "dict.currency.gbp", "GBP - 英鎊", "Dict", "货币"),

        new("en-US", "dict.currency.twd", "TWD - New Taiwan dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.twd", "TWD - 新台湾ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.twd", "TWD - 新台币", "Dict", "货币"),
        new("zh-HK", "dict.currency.twd", "TWD - 新台幣", "Dict", "货币"),

        new("en-US", "dict.currency.mop", "MOP - Macanese pataca", "Dict", "货币"),
        new("ja-JP", "dict.currency.mop", "MOP - マカオ・パタカ", "Dict", "货币"),
        new("zh-CN", "dict.currency.mop", "MOP - 澳门元", "Dict", "货币"),
        new("zh-HK", "dict.currency.mop", "MOP - 澳門元", "Dict", "货币"),

        new("en-US", "dict.currency.krw", "KRW - South Korean won", "Dict", "货币"),
        new("ja-JP", "dict.currency.krw", "KRW - 韓国ウォン", "Dict", "货币"),
        new("zh-CN", "dict.currency.krw", "KRW - 韩元", "Dict", "货币"),
        new("zh-HK", "dict.currency.krw", "KRW - 韓圜", "Dict", "货币"),

        new("en-US", "dict.currency.sgd", "SGD - Singapore dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.sgd", "SGD - シンガポールドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),
        new("zh-HK", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),

        new("en-US", "dict.currency.thb", "THB - Thai baht", "Dict", "货币"),
        new("ja-JP", "dict.currency.thb", "THB - タイバーツ", "Dict", "货币"),
        new("zh-CN", "dict.currency.thb", "THB - 泰铢", "Dict", "货币"),
        new("zh-HK", "dict.currency.thb", "THB - 泰銖", "Dict", "货币"),

        new("en-US", "dict.currency.myr", "MYR - Malaysian ringgit", "Dict", "货币"),
        new("ja-JP", "dict.currency.myr", "MYR - マレーシアリンギット", "Dict", "货币"),
        new("zh-CN", "dict.currency.myr", "MYR - 马来西亚林吉特", "Dict", "货币"),
        new("zh-HK", "dict.currency.myr", "MYR - 馬來西亞令吉", "Dict", "货币"),

        new("en-US", "dict.currency.vnd", "VND - Vietnamese dong", "Dict", "货币"),
        new("ja-JP", "dict.currency.vnd", "VND - ベトナムドン", "Dict", "货币"),
        new("zh-CN", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),

        new("en-US", "dict.currency.idr", "IDR - Indonesian rupiah", "Dict", "货币"),
        new("ja-JP", "dict.currency.idr", "IDR - インドネシアルピア", "Dict", "货币"),
        new("zh-CN", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),

        new("en-US", "dict.currency.php", "PHP - Philippine peso", "Dict", "货币"),
        new("ja-JP", "dict.currency.php", "PHP - フィリピンペソ", "Dict", "货币"),
        new("zh-CN", "dict.currency.php", "PHP - 菲律宾比索", "Dict", "货币"),
        new("zh-HK", "dict.currency.php", "PHP - 菲律賓披索", "Dict", "货币"),

        new("en-US", "dict.currency.inr", "INR - Indian rupee", "Dict", "货币"),
        new("ja-JP", "dict.currency.inr", "INR - インドルピー", "Dict", "货币"),
        new("zh-CN", "dict.currency.inr", "INR - 印度卢比", "Dict", "货币"),
        new("zh-HK", "dict.currency.inr", "INR - 印度盧比", "Dict", "货币"),

        new("en-US", "dict.currency.aud", "AUD - Australian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.aud", "AUD - 豪ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),
        new("zh-HK", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),

        new("en-US", "dict.currency.cad", "CAD - Canadian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.cad", "CAD - カナダドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),
        new("zh-HK", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),

        new("en-US", "dict.currency.chf", "CHF - Swiss franc", "Dict", "货币"),
        new("ja-JP", "dict.currency.chf", "CHF - スイスフラン", "Dict", "货币"),
        new("zh-CN", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),
        new("zh-HK", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),

        new("en-US", "dict.calendar.gregorian", "Gregorian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.gregorian", "グレゴリオ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.gregorian", "公历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.gregorian", "公曆", "Dict", "历法"),

        new("en-US", "dict.calendar.japanese", "Japanese calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.japanese", "和暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.japanese", "日本和历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.japanese", "日本和曆", "Dict", "历法"),

        new("en-US", "dict.calendar.korean", "Korean calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.korean", "檀君紀元", "Dict", "历法"),
        new("zh-CN", "dict.calendar.korean", "韩国檀君纪年", "Dict", "历法"),
        new("zh-HK", "dict.calendar.korean", "韓國檀君紀年", "Dict", "历法"),

        new("en-US", "dict.calendar.thaibuddhist", "Thai Buddhist calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.thaibuddhist", "タイ仏暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.thaibuddhist", "泰国佛历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.thaibuddhist", "泰國佛曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hijri", "Hijri calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hijri", "ヒジュラ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hijri", "伊斯兰历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hijri", "伊斯蘭曆", "Dict", "历法"),

        new("en-US", "dict.calendar.umalqura", "Umm al-Qura calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.umalqura", "ウンム・アル＝クラー暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.umalqura", "乌姆库拉历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.umalqura", "烏姆庫拉曆", "Dict", "历法"),

        new("en-US", "dict.calendar.persian", "Persian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.persian", "ペルシャ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.persian", "波斯历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.persian", "波斯曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hebrew", "Hebrew calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hebrew", "ヘブライ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hebrew", "希伯来历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hebrew", "希伯來曆", "Dict", "历法"),

        new("en-US", "dict.transmodule.frontend", "Frontend - Frontend", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.frontend", "Frontend - フロントエンド", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.ui", "Ui - UI text", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.ui", "Ui - 画面文言", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.ui", "Ui - 界面文案", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.ui", "Ui - 介面文案", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.entity", "Entity - Entities and fields", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.entity", "Entity - エンティティと項目", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.entity", "Entity - 实体与字段", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.entity", "Entity - 實體與欄位", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.dict", "Dict - Dictionary data", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.dict", "Dict - 辞書データ", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.dict", "Dict - 字典数据", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.dict", "Dict - 字典資料", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.user", "User - Roles and users", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.user", "User - ロールとユーザー", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.user", "User - 角色与用户", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.user", "User - 角色與用戶", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.culture", "Culture - Culture names", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.culture", "Culture - 言語名", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.culture", "Culture - 语言名称", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.culture", "Culture - 語言名稱", "Dict", "翻译模块"),

    ];

    /// <summary>
    /// 生成实体翻译种子。
    /// </summary>
    /// <param name="startSort">
    /// 起始排序号。
    /// </param>
    /// <returns>
    /// 四语言翻译行。
    /// </returns>
    public static IReadOnlyList<TaktScanTranslation> Rows(int startSort)
    {
        var rows = new List<TaktScanTranslation>();
        var sort = startSort;
        foreach (var item in Texts)
            rows.Add(Row(item.CultureCode, item.Key, item.Value, item.Module, item.Description, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktScanTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条实体翻译种子。
/// </summary>
/// <param name="CultureCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
/// <param name="Module">
/// 模块。
/// </param>
/// <param name="Description">
/// 说明。
/// </param>
internal readonly record struct TaktEntityText(string CultureCode, string Key, string Value, string Module, string Description);

