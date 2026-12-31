// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Constants
// 文件名称：TaktUiCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：界面文案四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 界面文案种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// 启动时写入翻译表，界面只按键取值。
/// </remarks>
public static class TaktUiCatalog
{
    /// <summary>
    /// 界面翻译种子行。
    /// </summary>
    private static readonly TaktUiText[] Texts =
    [
        new("en-US", "ui.text.loginlog.title", "Login Log"),
        new("ja-JP", "ui.text.loginlog.title", "ログインログ"),
        new("zh-CN", "ui.text.loginlog.title", "登录日志"),
        new("zh-HK", "ui.text.loginlog.title", "登入日誌"),

        new("en-US", "ui.text.loginlog.hint", "View login logs"),
        new("ja-JP", "ui.text.loginlog.hint", "ログインログを表示"),
        new("zh-CN", "ui.text.loginlog.hint", "查看登录日志"),
        new("zh-HK", "ui.text.loginlog.hint", "查看登入日誌"),

        new("en-US", "ui.text.loginlogquerying.status", "Querying login logs."),
        new("ja-JP", "ui.text.loginlogquerying.status", "ログインログを検索しています。"),
        new("zh-CN", "ui.text.loginlogquerying.status", "正在查询登录日志。"),
        new("zh-HK", "ui.text.loginlogquerying.status", "正在查詢登入日誌。"),

        new("en-US", "ui.text.operlog.title", "Operation Log"),
        new("ja-JP", "ui.text.operlog.title", "操作ログ"),
        new("zh-CN", "ui.text.operlog.title", "操作日志"),
        new("zh-HK", "ui.text.operlog.title", "操作日誌"),

        new("en-US", "ui.text.operlog.hint", "View operation logs"),
        new("ja-JP", "ui.text.operlog.hint", "操作ログを表示"),
        new("zh-CN", "ui.text.operlog.hint", "查看操作日志"),
        new("zh-HK", "ui.text.operlog.hint", "查看操作日誌"),

        new("en-US", "ui.text.operlogquerying.status", "Querying operation logs."),
        new("ja-JP", "ui.text.operlogquerying.status", "操作ログを検索しています。"),
        new("zh-CN", "ui.text.operlogquerying.status", "正在查询操作日志。"),
        new("zh-HK", "ui.text.operlogquerying.status", "正在查詢操作日誌。"),

        new("en-US", "ui.text.verifylog.title", "Verify Log"),
        new("ja-JP", "ui.text.verifylog.title", "検証ログ"),
        new("zh-CN", "ui.text.verifylog.title", "验证日志"),
        new("zh-HK", "ui.text.verifylog.title", "驗證日誌"),

        new("en-US", "ui.text.verifylog.hint", "View verify logs"),
        new("ja-JP", "ui.text.verifylog.hint", "検証ログを表示"),
        new("zh-CN", "ui.text.verifylog.hint", "查看验证日志"),
        new("zh-HK", "ui.text.verifylog.hint", "查看驗證日誌"),

        new("en-US", "ui.text.verifylogquerying.status", "Querying verify logs."),
        new("ja-JP", "ui.text.verifylogquerying.status", "検証ログを検索しています。"),
        new("zh-CN", "ui.text.verifylogquerying.status", "正在查询验证日志。"),
        new("zh-HK", "ui.text.verifylogquerying.status", "正在查詢驗證日誌。"),

        new("en-US", "ui.text.runlog.title", "Run Log"),
        new("ja-JP", "ui.text.runlog.title", "実行ログ"),
        new("zh-CN", "ui.text.runlog.title", "执行日志"),
        new("zh-HK", "ui.text.runlog.title", "執行日誌"),

        new("en-US", "ui.text.runlog.hint", "View run logs"),
        new("ja-JP", "ui.text.runlog.hint", "実行ログを表示"),
        new("zh-CN", "ui.text.runlog.hint", "查看执行日志"),
        new("zh-HK", "ui.text.runlog.hint", "查看執行日誌"),

        new("en-US", "ui.text.runlogquerying.status", "Querying run logs."),
        new("ja-JP", "ui.text.runlogquerying.status", "実行ログを検索しています。"),
        new("zh-CN", "ui.text.runlogquerying.status", "正在查询执行日志。"),
        new("zh-HK", "ui.text.runlogquerying.status", "正在查詢執行日誌。"),

        new("en-US", "ui.text.logquerycompleted.status", "System log query completed: {name} {count} rows."),
        new("ja-JP", "ui.text.logquerycompleted.status", "システムログ検索完了：{name} {count} 行。"),
        new("zh-CN", "ui.text.logquerycompleted.status", "系统日志查询完成：{name} {count} 行。"),
        new("zh-HK", "ui.text.logquerycompleted.status", "系統日誌查詢完成：{name} {count} 行。"),

        new("en-US", "ui.text.logqueryallcompleted.status", "System log query completed (rows): Login Log {login}, Operation Log {oper}, Verify Log {verify}, Run Log {run}."),
        new("ja-JP", "ui.text.logqueryallcompleted.status", "システムログ検索完了（行）：ログインログ {login}、操作ログ {oper}、検証ログ {verify}、実行ログ {run}。"),
        new("zh-CN", "ui.text.logqueryallcompleted.status", "系统日志查询完成（行）：登录日志 {login}，操作日志 {oper}，验证日志 {verify}，执行日志 {run}。"),
        new("zh-HK", "ui.text.logqueryallcompleted.status", "系統日誌查詢完成（行）：登入日誌 {login}，操作日誌 {oper}，驗證日誌 {verify}，執行日誌 {run}。"),

        new("en-US", "ui.text.deletelog7.label", "Delete >7d"),
        new("ja-JP", "ui.text.deletelog7.label", "7日前削除"),
        new("zh-CN", "ui.text.deletelog7.label", "删除7天前"),
        new("zh-HK", "ui.text.deletelog7.label", "刪除7天前"),

        new("en-US", "ui.text.deletelog7.hint", "Delete logs older than 7 days"),
        new("ja-JP", "ui.text.deletelog7.hint", "7日より前のログを削除"),
        new("zh-CN", "ui.text.deletelog7.hint", "删除7天前的日志"),
        new("zh-HK", "ui.text.deletelog7.hint", "刪除7天前的日誌"),

        new("en-US", "ui.text.deletelog30.label", "Delete >30d"),
        new("ja-JP", "ui.text.deletelog30.label", "30日前削除"),
        new("zh-CN", "ui.text.deletelog30.label", "删除30天前"),
        new("zh-HK", "ui.text.deletelog30.label", "刪除30天前"),

        new("en-US", "ui.text.deletelog30.hint", "Delete logs older than 30 days"),
        new("ja-JP", "ui.text.deletelog30.hint", "30日より前のログを削除"),
        new("zh-CN", "ui.text.deletelog30.hint", "删除30天前的日志"),
        new("zh-HK", "ui.text.deletelog30.hint", "刪除30天前的日誌"),

        new("en-US", "ui.text.deletelogall.label", "Delete all"),
        new("ja-JP", "ui.text.deletelogall.label", "すべて削除"),
        new("zh-CN", "ui.text.deletelogall.label", "全部删除"),
        new("zh-HK", "ui.text.deletelogall.label", "全部刪除"),

        new("en-US", "ui.text.deletelogall.hint", "Delete all logs of this type"),
        new("ja-JP", "ui.text.deletelogall.hint", "この種類のログをすべて削除"),
        new("zh-CN", "ui.text.deletelogall.hint", "删除当前类型的全部日志"),
        new("zh-HK", "ui.text.deletelogall.hint", "刪除目前類型的全部日誌"),

        new("en-US", "ui.text.deletelogbefore.confirm", "Delete {count} {name} records older than {days} days?"),
        new("ja-JP", "ui.text.deletelogbefore.confirm", "{days}日より前の{name}{count}件を削除しますか？"),
        new("zh-CN", "ui.text.deletelogbefore.confirm", "确定删除{days}天前的{count}条{name}吗？"),
        new("zh-HK", "ui.text.deletelogbefore.confirm", "確定刪除{days}天前的{count}條{name}嗎？"),

        new("en-US", "ui.text.deletelogall.confirm", "Delete all {count} {name} records?"),
        new("ja-JP", "ui.text.deletelogall.confirm", "{name}{count}件をすべて削除しますか？"),
        new("zh-CN", "ui.text.deletelogall.confirm", "确定删除全部{count}条{name}吗？"),
        new("zh-HK", "ui.text.deletelogall.confirm", "確定刪除全部{count}條{name}嗎？"),

        new("en-US", "ui.text.deletelog.empty", "No logs to delete in this range."),
        new("ja-JP", "ui.text.deletelog.empty", "この範囲に削除するログはありません。"),
        new("zh-CN", "ui.text.deletelog.empty", "该范围内没有可删除的日志。"),
        new("zh-HK", "ui.text.deletelog.empty", "該範圍內沒有可刪除的日誌。"),

        new("en-US", "ui.text.deletelog.success", "Deleted {count} log records."),
        new("ja-JP", "ui.text.deletelog.success", "ログを{count}件削除しました。"),
        new("zh-CN", "ui.text.deletelog.success", "已删除{count}条日志。"),
        new("zh-HK", "ui.text.deletelog.success", "已刪除{count}條日誌。"),

        new("en-US", "ui.text.deletelog.error", "Failed to delete logs"),
        new("ja-JP", "ui.text.deletelog.error", "ログの削除に失敗しました"),
        new("zh-CN", "ui.text.deletelog.error", "删除日志失败"),
        new("zh-HK", "ui.text.deletelog.error", "刪除日誌失敗"),

        new("en-US", "ui.text.deletelogunlock.message", "Cannot be undone. Unused unlock passwords in them become invalid."),
        new("ja-JP", "ui.text.deletelogunlock.message", "元に戻せません。未使用の解除パスワードも無効になります。"),
        new("zh-CN", "ui.text.deletelogunlock.message", "删除后不可恢复，其中未使用的解锁密码将失效。"),
        new("zh-HK", "ui.text.deletelogunlock.message", "刪除後不可恢復，其中未使用的解鎖密碼將失效。"),

        new("en-US", "ui.text.loginsucceeded.success", "Login succeeded"),
        new("ja-JP", "ui.text.loginsucceeded.success", "ログインに成功しました"),
        new("zh-CN", "ui.text.loginsucceeded.success", "登录成功"),
        new("zh-HK", "ui.text.loginsucceeded.success", "登入成功"),

        new("en-US", "ui.text.logtype.login.label", "Login"),
        new("ja-JP", "ui.text.logtype.login.label", "ログイン"),
        new("zh-CN", "ui.text.logtype.login.label", "登录"),
        new("zh-HK", "ui.text.logtype.login.label", "登入"),

        new("en-US", "ui.text.logtype.cancel.label", "Cancel login"),
        new("ja-JP", "ui.text.logtype.cancel.label", "ログイン取消"),
        new("zh-CN", "ui.text.logtype.cancel.label", "取消登录"),
        new("zh-HK", "ui.text.logtype.cancel.label", "取消登入"),

        new("en-US", "ui.text.logtype.abort.label", "Close login window"),
        new("ja-JP", "ui.text.logtype.abort.label", "ログイン画面を閉じる"),
        new("zh-CN", "ui.text.logtype.abort.label", "关闭登录窗口"),
        new("zh-HK", "ui.text.logtype.abort.label", "關閉登入視窗"),

        new("en-US", "ui.text.logtype.logout.label", "Logout"),
        new("ja-JP", "ui.text.logtype.logout.label", "ログアウト"),
        new("zh-CN", "ui.text.logtype.logout.label", "退出登录"),
        new("zh-HK", "ui.text.logtype.logout.label", "登出"),

        new("en-US", "ui.text.logtype.required", "Login type is required."),
        new("ja-JP", "ui.text.logtype.required", "ログイン種別は必須です。"),
        new("zh-CN", "ui.text.logtype.required", "登录类型不能为空。"),
        new("zh-HK", "ui.text.logtype.required", "登入類型不能為空。"),

        new("en-US", "ui.text.logfield.invalid", "Log field contains invalid characters."),
        new("ja-JP", "ui.text.logfield.invalid", "ログ項目に不正な文字が含まれています。"),
        new("zh-CN", "ui.text.logfield.invalid", "日志字段包含特殊字符。"),
        new("zh-HK", "ui.text.logfield.invalid", "日誌欄位包含特殊字元。"),

        new("en-US", "ui.text.logfieldlength.invalid", "Log field exceeds the allowed length."),
        new("ja-JP", "ui.text.logfieldlength.invalid", "ログ項目が許容長を超えています。"),
        new("zh-CN", "ui.text.logfieldlength.invalid", "日志字段超出允许长度。"),
        new("zh-HK", "ui.text.logfieldlength.invalid", "日誌欄位超出允許長度。"),

        new("en-US", "ui.text.logstatus.invalid", "Log status must be 0 or 1."),
        new("ja-JP", "ui.text.logstatus.invalid", "ログ状態は0または1です。"),
        new("zh-CN", "ui.text.logstatus.invalid", "日志状态只能为 0 或 1。"),
        new("zh-HK", "ui.text.logstatus.invalid", "日誌狀態只能為 0 或 1。"),

        new("en-US", "ui.text.logoutcompleted.success", "Logged out"),
        new("ja-JP", "ui.text.logoutcompleted.success", "ログアウトしました"),
        new("zh-CN", "ui.text.logoutcompleted.success", "已退出登录"),
        new("zh-HK", "ui.text.logoutcompleted.success", "已登出"),

        new("en-US", "ui.text.logfield.usercode.label", "Login user"),
        new("ja-JP", "ui.text.logfield.usercode.label", "ログインユーザー"),
        new("zh-CN", "ui.text.logfield.usercode.label", "登录用户"),
        new("zh-HK", "ui.text.logfield.usercode.label", "登入用戶"),

        new("en-US", "ui.text.logfield.systemuser.label", "System user"),
        new("ja-JP", "ui.text.logfield.systemuser.label", "システムユーザー"),
        new("zh-CN", "ui.text.logfield.systemuser.label", "系统用户"),
        new("zh-HK", "ui.text.logfield.systemuser.label", "系統用戶"),

        new("en-US", "ui.text.logfield.logintype.label", "Login type"),
        new("ja-JP", "ui.text.logfield.logintype.label", "ログイン種別"),
        new("zh-CN", "ui.text.logfield.logintype.label", "登录类型"),
        new("zh-HK", "ui.text.logfield.logintype.label", "登入類型"),

        new("en-US", "ui.text.logfield.loginstatus.label", "Login result"),
        new("ja-JP", "ui.text.logfield.loginstatus.label", "ログイン結果"),
        new("zh-CN", "ui.text.logfield.loginstatus.label", "登录结果"),
        new("zh-HK", "ui.text.logfield.loginstatus.label", "登入結果"),

        new("en-US", "ui.text.logfield.loginmessage.label", "Login message"),
        new("ja-JP", "ui.text.logfield.loginmessage.label", "ログインメッセージ"),
        new("zh-CN", "ui.text.logfield.loginmessage.label", "登录消息"),
        new("zh-HK", "ui.text.logfield.loginmessage.label", "登入訊息"),

        new("en-US", "ui.text.logfield.loginip.label", "Login IP"),
        new("ja-JP", "ui.text.logfield.loginip.label", "ログインIP"),
        new("zh-CN", "ui.text.logfield.loginip.label", "登录 IP"),
        new("zh-HK", "ui.text.logfield.loginip.label", "登入 IP"),

        new("en-US", "ui.text.logfield.loginat.label", "Login time"),
        new("ja-JP", "ui.text.logfield.loginat.label", "ログイン日時"),
        new("zh-CN", "ui.text.logfield.loginat.label", "登录时间"),
        new("zh-HK", "ui.text.logfield.loginat.label", "登入時間"),

        new("en-US", "ui.text.logfield.logoutat.label", "Logout time"),
        new("ja-JP", "ui.text.logfield.logoutat.label", "ログアウト日時"),
        new("zh-CN", "ui.text.logfield.logoutat.label", "退出时间"),
        new("zh-HK", "ui.text.logfield.logoutat.label", "登出時間"),

        new("en-US", "ui.text.logfield.sessionid.label", "Session ID"),
        new("ja-JP", "ui.text.logfield.sessionid.label", "セッションID"),
        new("zh-CN", "ui.text.logfield.sessionid.label", "会话标识"),
        new("zh-HK", "ui.text.logfield.sessionid.label", "會話標識"),

        new("en-US", "ui.text.logfield.elapsedms.label", "Elapsed milliseconds"),
        new("ja-JP", "ui.text.logfield.elapsedms.label", "所要時間（ミリ秒）"),
        new("zh-CN", "ui.text.logfield.elapsedms.label", "耗时毫秒"),
        new("zh-HK", "ui.text.logfield.elapsedms.label", "耗時毫秒"),

        new("en-US", "ui.text.logfield.hostname.label", "Host name"),
        new("ja-JP", "ui.text.logfield.hostname.label", "ホスト名"),
        new("zh-CN", "ui.text.logfield.hostname.label", "主机名"),
        new("zh-HK", "ui.text.logfield.hostname.label", "主機名"),

        new("en-US", "ui.text.logfield.macaddr.label", "MAC address"),
        new("ja-JP", "ui.text.logfield.macaddr.label", "MACアドレス"),
        new("zh-CN", "ui.text.logfield.macaddr.label", "MAC 地址"),
        new("zh-HK", "ui.text.logfield.macaddr.label", "MAC 地址"),

        new("en-US", "ui.text.logfield.cpuid.label", "CPUID"),
        new("ja-JP", "ui.text.logfield.cpuid.label", "CPUID"),
        new("zh-CN", "ui.text.logfield.cpuid.label", "CPUID"),
        new("zh-HK", "ui.text.logfield.cpuid.label", "CPUID"),

        new("en-US", "ui.text.logfield.machinename.label", "Machine name"),
        new("ja-JP", "ui.text.logfield.machinename.label", "マシン名"),
        new("zh-CN", "ui.text.logfield.machinename.label", "机器名"),
        new("zh-HK", "ui.text.logfield.machinename.label", "機器名"),

        new("en-US", "ui.text.logfield.systeminfo.label", "Operating system"),
        new("ja-JP", "ui.text.logfield.systeminfo.label", "オペレーティングシステム"),
        new("zh-CN", "ui.text.logfield.systeminfo.label", "操作系统"),
        new("zh-HK", "ui.text.logfield.systeminfo.label", "作業系統"),

        new("en-US", "ui.text.logfield.osuiculture.label", "System language"),
        new("ja-JP", "ui.text.logfield.osuiculture.label", "システム言語"),
        new("zh-CN", "ui.text.logfield.osuiculture.label", "系统语言"),
        new("zh-HK", "ui.text.logfield.osuiculture.label", "系統語言"),

        new("en-US", "ui.text.logfield.framework.label", "Framework"),
        new("ja-JP", "ui.text.logfield.framework.label", "フレームワーク"),
        new("zh-CN", "ui.text.logfield.framework.label", "运行框架"),
        new("zh-HK", "ui.text.logfield.framework.label", "執行框架"),

        new("en-US", "ui.text.logfield.appversion.label", "App version"),
        new("ja-JP", "ui.text.logfield.appversion.label", "アプリバージョン"),
        new("zh-CN", "ui.text.logfield.appversion.label", "程序版本"),
        new("zh-HK", "ui.text.logfield.appversion.label", "程式版本"),

        new("en-US", "ui.text.logfield.loggedat.label", "Log time"),
        new("ja-JP", "ui.text.logfield.loggedat.label", "ログ日時"),
        new("zh-CN", "ui.text.logfield.loggedat.label", "日志时间"),
        new("zh-HK", "ui.text.logfield.loggedat.label", "日誌時間"),

        new("en-US", "ui.text.logfield.loglevel.label", "Log level"),
        new("ja-JP", "ui.text.logfield.loglevel.label", "ログレベル"),
        new("zh-CN", "ui.text.logfield.loglevel.label", "日志级别"),
        new("zh-HK", "ui.text.logfield.loglevel.label", "日誌級別"),

        new("en-US", "ui.text.logfield.logsource.label", "Log source"),
        new("ja-JP", "ui.text.logfield.logsource.label", "ログ出力元"),
        new("zh-CN", "ui.text.logfield.logsource.label", "日志来源"),
        new("zh-HK", "ui.text.logfield.logsource.label", "日誌來源"),

        new("en-US", "ui.text.logfield.logmessage.label", "Log content"),
        new("ja-JP", "ui.text.logfield.logmessage.label", "ログ内容"),
        new("zh-CN", "ui.text.logfield.logmessage.label", "日志内容"),
        new("zh-HK", "ui.text.logfield.logmessage.label", "日誌內容"),

        new("en-US", "ui.text.logfield.exceptiontext.label", "Exception"),
        new("ja-JP", "ui.text.logfield.exceptiontext.label", "例外情報"),
        new("zh-CN", "ui.text.logfield.exceptiontext.label", "异常信息"),
        new("zh-HK", "ui.text.logfield.exceptiontext.label", "異常資訊"),

        new("en-US", "ui.text.logfield.processid.label", "Process ID"),
        new("ja-JP", "ui.text.logfield.processid.label", "プロセスID"),
        new("zh-CN", "ui.text.logfield.processid.label", "进程 ID"),
        new("zh-HK", "ui.text.logfield.processid.label", "處理程序 ID"),

        new("en-US", "ui.text.logfield.threadid.label", "Thread ID"),
        new("ja-JP", "ui.text.logfield.threadid.label", "スレッドID"),
        new("zh-CN", "ui.text.logfield.threadid.label", "线程 ID"),
        new("zh-HK", "ui.text.logfield.threadid.label", "執行緒 ID"),

        new("en-US", "ui.text.logfield.logip.label", "Local IP"),
        new("ja-JP", "ui.text.logfield.logip.label", "ローカルIP"),
        new("zh-CN", "ui.text.logfield.logip.label", "本机 IP"),
        new("zh-HK", "ui.text.logfield.logip.label", "本機 IP"),

        new("en-US", "ui.text.logfield.opermodule.label", "Operation module"),
        new("ja-JP", "ui.text.logfield.opermodule.label", "操作モジュール"),
        new("zh-CN", "ui.text.logfield.opermodule.label", "操作模块"),
        new("zh-HK", "ui.text.logfield.opermodule.label", "操作模組"),

        new("en-US", "ui.text.logfield.operuser.label", "Operator"),
        new("ja-JP", "ui.text.logfield.operuser.label", "操作ユーザー"),
        new("zh-CN", "ui.text.logfield.operuser.label", "操作用户"),
        new("zh-HK", "ui.text.logfield.operuser.label", "操作用戶"),

        new("en-US", "ui.text.logfield.operip.label", "Operation IP"),
        new("ja-JP", "ui.text.logfield.operip.label", "操作IP"),
        new("zh-CN", "ui.text.logfield.operip.label", "操作 IP"),
        new("zh-HK", "ui.text.logfield.operip.label", "操作 IP"),

        new("en-US", "ui.text.logfield.opertime.label", "Operation time"),
        new("ja-JP", "ui.text.logfield.opertime.label", "操作日時"),
        new("zh-CN", "ui.text.logfield.opertime.label", "操作时间"),
        new("zh-HK", "ui.text.logfield.opertime.label", "操作時間"),

        new("en-US", "ui.text.logfield.id.label", "ID"),
        new("ja-JP", "ui.text.logfield.id.label", "ID"),
        new("zh-CN", "ui.text.logfield.id.label", "主键 Id"),
        new("zh-HK", "ui.text.logfield.id.label", "主鍵 Id"),

        new("en-US", "ui.text.i18nkey.label", "Translation key"),
        new("ja-JP", "ui.text.i18nkey.label", "多言語キー"),
        new("zh-CN", "ui.text.i18nkey.label", "多语言键"),
        new("zh-HK", "ui.text.i18nkey.label", "多語言鍵"),

        new("en-US", "ui.text.menuicon.label", "Icon"),
        new("ja-JP", "ui.text.menuicon.label", "アイコン"),
        new("zh-CN", "ui.text.menuicon.label", "图标"),
        new("zh-HK", "ui.text.menuicon.label", "圖示"),

        new("en-US", "ui.text.menulevel.label", "Menu level"),
        new("ja-JP", "ui.text.menulevel.label", "メニュー階層"),
        new("zh-CN", "ui.text.menulevel.label", "菜单层级"),
        new("zh-HK", "ui.text.menulevel.label", "選單層級"),

        new("en-US", "ui.text.menupath.label", "Menu path"),
        new("ja-JP", "ui.text.menupath.label", "メニューパス"),
        new("zh-CN", "ui.text.menupath.label", "菜单路径"),
        new("zh-HK", "ui.text.menupath.label", "選單路徑"),

        new("en-US", "ui.text.isleaf.label", "Is leaf"),
        new("ja-JP", "ui.text.isleaf.label", "葉ノード"),
        new("zh-CN", "ui.text.isleaf.label", "是否叶子"),
        new("zh-HK", "ui.text.isleaf.label", "是否葉子"),

        new("en-US", "ui.text.routepath.label", "Route path"),
        new("ja-JP", "ui.text.routepath.label", "ルートパス"),
        new("zh-CN", "ui.text.routepath.label", "路由路径"),
        new("zh-HK", "ui.text.routepath.label", "路由路徑"),

        new("en-US", "ui.text.isvisible.label", "Visible"),
        new("ja-JP", "ui.text.isvisible.label", "表示"),
        new("zh-CN", "ui.text.isvisible.label", "是否可见"),
        new("zh-HK", "ui.text.isvisible.label", "是否可見"),

        new("en-US", "ui.text.i18nkey.invalid", "Translation key is invalid."),
        new("ja-JP", "ui.text.i18nkey.invalid", "多言語キーが正しくありません。"),
        new("zh-CN", "ui.text.i18nkey.invalid", "多语言键不正确。"),
        new("zh-HK", "ui.text.i18nkey.invalid", "多語言鍵不正確。"),

        new("en-US", "ui.text.menuicon.invalid", "Icon is invalid."),
        new("ja-JP", "ui.text.menuicon.invalid", "アイコンが正しくありません。"),
        new("zh-CN", "ui.text.menuicon.invalid", "图标不正确。"),
        new("zh-HK", "ui.text.menuicon.invalid", "圖示不正確。"),

        new("en-US", "ui.text.routepath.invalid", "Route path is invalid."),
        new("ja-JP", "ui.text.routepath.invalid", "ルートパスが正しくありません。"),
        new("zh-CN", "ui.text.routepath.invalid", "路由路径不正确。"),
        new("zh-HK", "ui.text.routepath.invalid", "路由路徑不正確。"),

        new("en-US", "ui.text.isvisible.invalid", "Visible must be 0 or 1."),
        new("ja-JP", "ui.text.isvisible.invalid", "表示は 0 または 1 のみです。"),
        new("zh-CN", "ui.text.isvisible.invalid", "是否可见只能是 0 或 1。"),
        new("zh-HK", "ui.text.isvisible.invalid", "是否可見只能是 0 或 1。"),

        new("en-US", "ui.text.sortorder.invalid", "Sort order is invalid."),
        new("ja-JP", "ui.text.sortorder.invalid", "並び順が正しくありません。"),
        new("zh-CN", "ui.text.sortorder.invalid", "排序号不正确。"),
        new("zh-HK", "ui.text.sortorder.invalid", "排序號不正確。"),

        new("en-US", "ui.text.module.invalid", "Module is not in the dictionary."),
        new("ja-JP", "ui.text.module.invalid", "モジュールが辞書にありません。"),
        new("zh-CN", "ui.text.module.invalid", "模块不在字典内。"),
        new("zh-HK", "ui.text.module.invalid", "模組不在字典內。"),

        new("en-US", "ui.text.formpage.label", "Page {page}"),
        new("ja-JP", "ui.text.formpage.label", "{page} ページ"),
        new("zh-CN", "ui.text.formpage.label", "第 {page} 页"),
        new("zh-HK", "ui.text.formpage.label", "第 {page} 頁"),

        new("en-US", "ui.text.formpage.hint", "Switch to the fields on page {page}"),
        new("ja-JP", "ui.text.formpage.hint", "{page} ページの項目に切り替える"),
        new("zh-CN", "ui.text.formpage.hint", "切换到第 {page} 页的字段"),
        new("zh-HK", "ui.text.formpage.hint", "切換到第 {page} 頁的欄位"),

        new("en-US", "ui.text.msgimportstepdownload.message", "Download the template first."),
        new("ja-JP", "ui.text.msgimportstepdownload.message", "まずテンプレートをダウンロードしてください。"),
        new("zh-CN", "ui.text.msgimportstepdownload.message", "请先下载模板。"),
        new("zh-HK", "ui.text.msgimportstepdownload.message", "請先下載模板。"),

        new("en-US", "ui.text.msgimportstepfill.message", "Fill it in by header, then upload Excel."),
        new("ja-JP", "ui.text.msgimportstepfill.message", "ヘッダーに従って入力後、Excelをアップロードしてください。"),
        new("zh-CN", "ui.text.msgimportstepfill.message", "按表头填写后再上传 Excel。"),
        new("zh-HK", "ui.text.msgimportstepfill.message", "按表頭填寫後再上傳 Excel。"),

        new("en-US", "ui.text.msgconnectivitytestedonly.message", "Only connectivity was tested."),
        new("ja-JP", "ui.text.msgconnectivitytestedonly.message", "接続テストのみ実行しました。"),
        new("zh-CN", "ui.text.msgconnectivitytestedonly.message", "本次仅测试连通性。"),
        new("zh-HK", "ui.text.msgconnectivitytestedonly.message", "本次僅測試連通性。"),

        new("en-US", "ui.text.msgdbnotinitialized.message", "The database was not initialized."),
        new("ja-JP", "ui.text.msgdbnotinitialized.message", "データベースの初期化は行っていません。"),
        new("zh-CN", "ui.text.msgdbnotinitialized.message", "未执行数据库初始化。"),
        new("zh-HK", "ui.text.msgdbnotinitialized.message", "未執行資料庫初始化。"),

        new("en-US", "ui.text.msgimportfailedcount.message", "{count} record(s) failed to import."),
        new("ja-JP", "ui.text.msgimportfailedcount.message", "{count} 件のレコードのインポートに失敗しました。"),
        new("zh-CN", "ui.text.msgimportfailedcount.message", "有 {count} 条记录导入失败。"),
        new("zh-HK", "ui.text.msgimportfailedcount.message", "有 {count} 筆記錄匯入失敗。"),

        new("en-US", "ui.text.msgimportfixandretry.message", "Fix the errors above and import again."),
        new("ja-JP", "ui.text.msgimportfixandretry.message", "上記のエラーを修正して再度インポートしてください。"),
        new("zh-CN", "ui.text.msgimportfixandretry.message", "请按上述错误修正后重新导入。"),
        new("zh-HK", "ui.text.msgimportfixandretry.message", "請按上述錯誤修正後重新匯入。"),

        new("en-US", "ui.text.msgdayresultsoverwritten.message", "That day's results will be overwritten."),
        new("ja-JP", "ui.text.msgdayresultsoverwritten.message", "その日の既存結果は上書きされます。"),
        new("zh-CN", "ui.text.msgdayresultsoverwritten.message", "该日已有处理结果会被覆盖。"),
        new("zh-HK", "ui.text.msgdayresultsoverwritten.message", "該日已有處理結果會被覆蓋。"),

        new("en-US", "ui.text.msgsettingsapplyafterrestart.message", "Settings apply after program restart."),
        new("ja-JP", "ui.text.msgsettingsapplyafterrestart.message", "設定はプログラムの再起動後に有効になります。"),
        new("zh-CN", "ui.text.msgsettingsapplyafterrestart.message", "配置将在重启程序后生效。"),
        new("zh-HK", "ui.text.msgsettingsapplyafterrestart.message", "設定將在重新啟動程式後生效。"),

        new("en-US", "ui.text.dialogimportsummary.message", "Import finished: {total} total, {inserted} added, {updated} updated, {errors} failed."),
        new("ja-JP", "ui.text.dialogimportsummary.message", "インポート完了：合計 {total} 件、追加 {inserted} 件、更新 {updated} 件、エラー {errors} 件。"),
        new("zh-CN", "ui.text.dialogimportsummary.message", "导入完成：共有 {total} 记录，新增 {inserted} 记录，更新 {updated} 记录，错误 {errors} 记录。"),
        new("zh-HK", "ui.text.dialogimportsummary.message", "匯入完成：共有 {total} 記錄，新增 {inserted} 記錄，更新 {updated} 記錄，錯誤 {errors} 記錄。"),

        new("en-US", "ui.text.dialogadvancedquery.title", "Advanced Query"),
        new("ja-JP", "ui.text.dialogadvancedquery.title", "詳細検索"),
        new("zh-CN", "ui.text.dialogadvancedquery.title", "高级查询"),
        new("zh-HK", "ui.text.dialogadvancedquery.title", "進階查詢"),

        new("en-US", "ui.text.dialogimportdone.success", "Import completed"),
        new("ja-JP", "ui.text.dialogimportdone.success", "インポートが完了しました"),
        new("zh-CN", "ui.text.dialogimportdone.success", "导入完成"),
        new("zh-HK", "ui.text.dialogimportdone.success", "匯入完成"),

        new("en-US", "ui.text.dialogimportpartial.error", "Import completed with errors"),
        new("ja-JP", "ui.text.dialogimportpartial.error", "インポートが完了しましたが、エラーがあります"),
        new("zh-CN", "ui.text.dialogimportpartial.error", "导入完成，部分记录导入失败"),
        new("zh-HK", "ui.text.dialogimportpartial.error", "匯入完成，部分記錄匯入失敗"),

        new("en-US", "ui.text.dialogimportnone.error", "Import failed. No records were imported."),
        new("ja-JP", "ui.text.dialogimportnone.error", "インポートに失敗しました。取り込まれたレコードはありません。"),
        new("zh-CN", "ui.text.dialogimportnone.error", "导入失败，没有记录导入成功"),
        new("zh-HK", "ui.text.dialogimportnone.error", "匯入失敗，沒有記錄匯入成功"),

        new("en-US", "ui.text.dialogimporttotal.label", "Total"),
        new("ja-JP", "ui.text.dialogimporttotal.label", "合計"),
        new("zh-CN", "ui.text.dialogimporttotal.label", "共有"),
        new("zh-HK", "ui.text.dialogimporttotal.label", "共有"),

        new("en-US", "ui.text.dialogimporterrors.label", "Error details"),
        new("ja-JP", "ui.text.dialogimporterrors.label", "エラー詳細"),
        new("zh-CN", "ui.text.dialogimporterrors.label", "错误明细"),
        new("zh-HK", "ui.text.dialogimporterrors.label", "錯誤明細"),

        new("en-US", "ui.text.dialogimporterrorslimit.message", "Only the first {count} errors are shown."),
        new("ja-JP", "ui.text.dialogimporterrorslimit.message", "エラーは先頭の {count} 件のみ表示しています。"),
        new("zh-CN", "ui.text.dialogimporterrorslimit.message", "仅显示前 {count} 条错误。"),
        new("zh-HK", "ui.text.dialogimporterrorslimit.message", "僅顯示前 {count} 條錯誤。"),

        new("en-US", "ui.text.importrowerror.fragment", "Row {row}: "),
        new("ja-JP", "ui.text.importrowerror.fragment", "{row} 行目："),
        new("zh-CN", "ui.text.importrowerror.fragment", "第 {row} 行："),
        new("zh-HK", "ui.text.importrowerror.fragment", "第 {row} 行："),

        new("en-US", "ui.text.importrowcolumnsshort.invalid", "Row {row} does not have enough columns."),
        new("ja-JP", "ui.text.importrowcolumnsshort.invalid", "{row} 行目の列数が不足しています。"),
        new("zh-CN", "ui.text.importrowcolumnsshort.invalid", "第 {row} 行列数不足。"),
        new("zh-HK", "ui.text.importrowcolumnsshort.invalid", "第 {row} 行列數不足。"),

        new("en-US", "ui.text.enterusercode.required", "Please enter a valid user code."),
        new("ja-JP", "ui.text.enterusercode.required", "正しいユーザーコードを入力してください。"),
        new("zh-CN", "ui.text.enterusercode.required", "请输入正确的用户编码。"),
        new("zh-HK", "ui.text.enterusercode.required", "請輸入正確的用戶編碼。"),

        new("en-US", "ui.text.usercodeempty.required", "User code cannot be empty."),
        new("ja-JP", "ui.text.usercodeempty.required", "ユーザーコードは空にできません。"),
        new("zh-CN", "ui.text.usercodeempty.required", "用户编码不能为空。"),
        new("zh-HK", "ui.text.usercodeempty.required", "用戶編碼不能為空。"),

        new("en-US", "ui.text.usercodeandrolecodeempty.required", "User code and role code cannot be empty."),
        new("ja-JP", "ui.text.usercodeandrolecodeempty.required", "ユーザーコードとロールコードは空にできません。"),
        new("zh-CN", "ui.text.usercodeandrolecodeempty.required", "用户编码和角色编码不能为空。"),
        new("zh-HK", "ui.text.usercodeandrolecodeempty.required", "用戶編碼和角色編碼不能為空。"),

        new("en-US", "ui.text.usercodespecialchars.invalid", "User code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usercodespecialchars.invalid", "ユーザーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usercodespecialchars.invalid", "用户编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usercodespecialchars.invalid", "用戶編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.selectyesorno.required", "Please select Yes or No."),
        new("ja-JP", "ui.text.selectyesorno.required", "「はい」または「いいえ」を選択してください。"),
        new("zh-CN", "ui.text.selectyesorno.required", "请先选择是或否。"),
        new("zh-HK", "ui.text.selectyesorno.required", "請先選擇是或否。"),

        new("en-US", "ui.text.menutypeallowed.invalid", "Menu type must be Directory, Menu, or Button."),
        new("ja-JP", "ui.text.menutypeallowed.invalid", "メニューの種類はディレクトリ、メニュー、ボタンのいずれかにしてください。"),
        new("zh-CN", "ui.text.menutypeallowed.invalid", "菜单类型必须是目录、菜单或按钮。"),
        new("zh-HK", "ui.text.menutypeallowed.invalid", "選單類型必須是目錄、選單或按鈕。"),

        new("en-US", "ui.text.excelheadermismatch.invalid", "The Excel header does not match the import template."),
        new("ja-JP", "ui.text.excelheadermismatch.invalid", "Excel のヘッダーがインポートテンプレートと一致しません。"),
        new("zh-CN", "ui.text.excelheadermismatch.invalid", "Excel 表头与导入模板不一致。"),
        new("zh-HK", "ui.text.excelheadermismatch.invalid", "Excel 表頭與匯入範本不一致。"),

        new("en-US", "ui.text.databasepasswordempty.required", "Database password cannot be empty."),
        new("ja-JP", "ui.text.databasepasswordempty.required", "データベースのパスワードは空にできません。"),
        new("zh-CN", "ui.text.databasepasswordempty.required", "数据库密码不能为空。"),
        new("zh-HK", "ui.text.databasepasswordempty.required", "資料庫密碼不能為空。"),

        new("en-US", "ui.text.inputtoolong.invalid", "{field} cannot exceed {limit} characters."),
        new("ja-JP", "ui.text.inputtoolong.invalid", "{field}は{limit}文字を超えることはできません。"),
        new("zh-CN", "ui.text.inputtoolong.invalid", "{field}长度不能超过 {limit}。"),
        new("zh-HK", "ui.text.inputtoolong.invalid", "{field}長度不能超過 {limit}。"),

        new("en-US", "ui.text.inputuimarkup.invalid", "{field} contains markup that is not allowed."),
        new("ja-JP", "ui.text.inputuimarkup.invalid", "{field}に許可されていないマークアップが含まれています。"),
        new("zh-CN", "ui.text.inputuimarkup.invalid", "{field}包含不允许的界面标记。"),
        new("zh-HK", "ui.text.inputuimarkup.invalid", "{field}包含不允許的介面標記。"),

        new("en-US", "ui.text.inputempty.required", "{field} cannot be empty."),
        new("ja-JP", "ui.text.inputempty.required", "{field}は空にできません。"),
        new("zh-CN", "ui.text.inputempty.required", "{field}不能为空。"),
        new("zh-HK", "ui.text.inputempty.required", "{field}不能為空。"),

        new("en-US", "ui.text.inputcommand.invalid", "{field} contains a command fragment that is not allowed."),
        new("ja-JP", "ui.text.inputcommand.invalid", "{field}に許可されていないコマンド断片が含まれています。"),
        new("zh-CN", "ui.text.inputcommand.invalid", "{field}包含不允许的命令片段。"),
        new("zh-HK", "ui.text.inputcommand.invalid", "{field}包含不允許的命令片段。"),

        new("en-US", "ui.text.dialoguploaddone.success", "Upload completed"),
        new("ja-JP", "ui.text.dialoguploaddone.success", "アップロードが完了しました"),
        new("zh-CN", "ui.text.dialoguploaddone.success", "上传完成"),
        new("zh-HK", "ui.text.dialoguploaddone.success", "上傳完成"),

        new("en-US", "ui.text.dialoguploadpartial.error", "Upload completed with errors"),
        new("ja-JP", "ui.text.dialoguploadpartial.error", "アップロードが完了しましたが、エラーがあります"),
        new("zh-CN", "ui.text.dialoguploadpartial.error", "上传完成，部分记录上传失败"),
        new("zh-HK", "ui.text.dialoguploadpartial.error", "上傳完成，部分記錄上傳失敗"),

        new("en-US", "ui.text.dialoguploadnone.error", "Upload failed. No records were uploaded."),
        new("ja-JP", "ui.text.dialoguploadnone.error", "アップロードに失敗しました。取り込まれたレコードはありません。"),
        new("zh-CN", "ui.text.dialoguploadnone.error", "上传失败，没有记录上传成功"),
        new("zh-HK", "ui.text.dialoguploadnone.error", "上傳失敗，沒有記錄上傳成功"),

        new("en-US", "ui.text.rememberloginuserchecked.message", "User code will auto-fill on next startup"),
        new("ja-JP", "ui.text.rememberloginuserchecked.message", "次回起動時にユーザーコードを自動入力します"),
        new("zh-CN", "ui.text.rememberloginuserchecked.message", "下次启动将自动填入用户编码"),
        new("zh-HK", "ui.text.rememberloginuserchecked.message", "下次啟動將自動填入用戶編碼"),

        new("en-US", "ui.text.rememberloginusercancelled.message", "Must re-enter user code on next startup"),
        new("ja-JP", "ui.text.rememberloginusercancelled.message", "次回起動時にユーザーコードを再入力する必要があります"),
        new("zh-CN", "ui.text.rememberloginusercancelled.message", "下次启动需要重新输入用户编码"),
        new("zh-HK", "ui.text.rememberloginusercancelled.message", "下次啟動需要重新輸入用戶編碼"),

        new("en-US", "ui.text.dialogrebuildinbound.confirm", "Rebuild and summarize inbound serial numbers for {day}. Continue?"),
        new("ja-JP", "ui.text.dialogrebuildinbound.confirm", "{day} の入庫番号を再展開して集計します。続行しますか？"),
        new("zh-CN", "ui.text.dialogrebuildinbound.confirm", "将按 {day} 重新展开入库序号并汇总，是否继续？"),
        new("zh-HK", "ui.text.dialogrebuildinbound.confirm", "將按 {day} 重新展開入庫序號並匯總，是否繼續？"),

        new("en-US", "ui.text.dialogrebuildoutbound.confirm", "Rebuild and summarize outbound serial numbers for {day}. Continue?"),
        new("ja-JP", "ui.text.dialogrebuildoutbound.confirm", "{day} の出庫番号を再展開して集計します。続行しますか？"),
        new("zh-CN", "ui.text.dialogrebuildoutbound.confirm", "将按 {day} 重新展开出库序号并汇总，是否继续？"),
        new("zh-HK", "ui.text.dialogrebuildoutbound.confirm", "將按 {day} 重新展開出庫序號並匯總，是否繼續？"),

        new("en-US", "ui.text.dialoginfo.title", "Information"),
        new("ja-JP", "ui.text.dialoginfo.title", "お知らせ"),
        new("zh-CN", "ui.text.dialoginfo.title", "提示"),
        new("zh-HK", "ui.text.dialoginfo.title", "提示"),

        new("en-US", "ui.text.dialognotice.title", "Notice"),
        new("ja-JP", "ui.text.dialognotice.title", "注意"),
        new("zh-CN", "ui.text.dialognotice.title", "注意"),
        new("zh-HK", "ui.text.dialognotice.title", "注意"),

        new("en-US", "ui.text.dialogwarning.title", "Warning"),
        new("ja-JP", "ui.text.dialogwarning.title", "警告"),
        new("zh-CN", "ui.text.dialogwarning.title", "警告"),
        new("zh-HK", "ui.text.dialogwarning.title", "警告"),

        new("en-US", "ui.text.dialogcreate.title", "Add"),
        new("ja-JP", "ui.text.dialogcreate.title", "新規追加"),
        new("zh-CN", "ui.text.dialogcreate.title", "新增"),
        new("zh-HK", "ui.text.dialogcreate.title", "新增"),

        new("en-US", "ui.text.dialogedit.title", "Edit"),
        new("ja-JP", "ui.text.dialogedit.title", "編集"),
        new("zh-CN", "ui.text.dialogedit.title", "编辑"),
        new("zh-HK", "ui.text.dialogedit.title", "編輯"),

        new("en-US", "ui.text.dialogdelete.title", "Delete"),
        new("ja-JP", "ui.text.dialogdelete.title", "削除"),
        new("zh-CN", "ui.text.dialogdelete.title", "删除"),
        new("zh-HK", "ui.text.dialogdelete.title", "刪除"),

        new("en-US", "ui.text.dialogassign.title", "Assign"),
        new("ja-JP", "ui.text.dialogassign.title", "割り当て"),
        new("zh-CN", "ui.text.dialogassign.title", "分配"),
        new("zh-HK", "ui.text.dialogassign.title", "分配"),

        new("en-US", "ui.text.dialogimport.title", "Import"),
        new("ja-JP", "ui.text.dialogimport.title", "インポート"),
        new("zh-CN", "ui.text.dialogimport.title", "导入"),
        new("zh-HK", "ui.text.dialogimport.title", "匯入"),

        new("en-US", "ui.text.dialogexport.title", "Export"),
        new("ja-JP", "ui.text.dialogexport.title", "エクスポート"),
        new("zh-CN", "ui.text.dialogexport.title", "导出"),
        new("zh-HK", "ui.text.dialogexport.title", "匯出"),

        new("en-US", "ui.text.dialogdownload.title", "Download"),
        new("ja-JP", "ui.text.dialogdownload.title", "ダウンロード"),
        new("zh-CN", "ui.text.dialogdownload.title", "下载"),
        new("zh-HK", "ui.text.dialogdownload.title", "下載"),

        new("en-US", "ui.text.dialogsync.title", "Sync"),
        new("ja-JP", "ui.text.dialogsync.title", "同期"),
        new("zh-CN", "ui.text.dialogsync.title", "同步"),
        new("zh-HK", "ui.text.dialogsync.title", "同步"),

        new("en-US", "ui.text.dialoglicense.title", "License"),
        new("ja-JP", "ui.text.dialoglicense.title", "ライセンス"),
        new("zh-CN", "ui.text.dialoglicense.title", "许可"),
        new("zh-HK", "ui.text.dialoglicense.title", "許可"),

        new("en-US", "ui.text.dialogterms.title", "Terms"),
        new("ja-JP", "ui.text.dialogterms.title", "利用規約"),
        new("zh-CN", "ui.text.dialogterms.title", "条款"),
        new("zh-HK", "ui.text.dialogterms.title", "條款"),

        new("en-US", "ui.text.dialogdeleteirreversible.message", "Deleted data cannot be recovered."),
        new("ja-JP", "ui.text.dialogdeleteirreversible.message", "削除後は復元できません。"),
        new("zh-CN", "ui.text.dialogdeleteirreversible.message", "删除后不可恢复。"),
        new("zh-HK", "ui.text.dialogdeleteirreversible.message", "刪除後不可恢復。"),

        new("en-US", "ui.text.dialogrowcount.label", "Records"),
        new("ja-JP", "ui.text.dialogrowcount.label", "件数"),
        new("zh-CN", "ui.text.dialogrowcount.label", "笔数"),
        new("zh-HK", "ui.text.dialogrowcount.label", "筆數"),

        new("en-US", "ui.text.dialogfilepath.label", "File path"),
        new("ja-JP", "ui.text.dialogfilepath.label", "ファイルパス"),
        new("zh-CN", "ui.text.dialogfilepath.label", "文件路径"),
        new("zh-HK", "ui.text.dialogfilepath.label", "檔案路徑"),

        new("en-US", "ui.text.dialogversion.label", "Version"),
        new("ja-JP", "ui.text.dialogversion.label", "バージョン"),
        new("zh-CN", "ui.text.dialogversion.label", "版本"),
        new("zh-HK", "ui.text.dialogversion.label", "版本"),

        new("en-US", "ui.text.dialogconfigsaved.success", "Database settings saved"),
        new("ja-JP", "ui.text.dialogconfigsaved.success", "データベース設定を保存しました"),
        new("zh-CN", "ui.text.dialogconfigsaved.success", "数据库配置已保存"),
        new("zh-HK", "ui.text.dialogconfigsaved.success", "資料庫設定已儲存"),

        new("en-US", "ui.text.dialogdbpasswordupdated.success", "Database password updated"),
        new("ja-JP", "ui.text.dialogdbpasswordupdated.success", "データベースパスワードを更新しました"),
        new("zh-CN", "ui.text.dialogdbpasswordupdated.success", "数据库密码已更新"),
        new("zh-HK", "ui.text.dialogdbpasswordupdated.success", "資料庫密碼已更新"),

        new("en-US", "ui.text.abnormaldelivery.message", "Abnormal delivery"),
        new("ja-JP", "ui.text.abnormaldelivery.message", "異常分娩"),
        new("zh-CN", "ui.text.abnormaldelivery.message", "出库异常"),
        new("zh-HK", "ui.text.abnormaldelivery.message", "出庫異常"),

        new("en-US", "ui.text.about.hint", "View information about this program"),
        new("ja-JP", "ui.text.about.hint", "このプログラムの情報を表示"),
        new("zh-CN", "ui.text.about.hint", "查看关于本程序的信息"),
        new("zh-HK", "ui.text.about.hint", "查看關於本程式的資訊"),
        new("en-US", "ui.text.about.message", "About"),
        new("ja-JP", "ui.text.about.message", "概要"),
        new("zh-CN", "ui.text.about.message", "关于"),
        new("zh-HK", "ui.text.about.message", "關於"),

        new("en-US", "ui.text.abouttheprogram.message", "About this program"),
        new("ja-JP", "ui.text.abouttheprogram.message", "プログラムについて"),
        new("zh-CN", "ui.text.abouttheprogram.message", "关于程序"),
        new("zh-HK", "ui.text.abouttheprogram.message", "關於程式"),

        new("en-US", "ui.text.aboutthissoftware.message", "About this software"),
        new("ja-JP", "ui.text.aboutthissoftware.message", "このソフトウェアについて"),
        new("zh-CN", "ui.text.aboutthissoftware.message", "关于本软件"),
        new("zh-HK", "ui.text.aboutthissoftware.message", "關於本軟件"),

        new("en-US", "ui.text.add.message", "Add"),
        new("ja-JP", "ui.text.add.message", "追加"),
        new("zh-CN", "ui.text.add.message", "移入"),
        new("zh-HK", "ui.text.add.message", "移入"),

        new("en-US", "ui.text.addingmaterialhasbeencancelled.message", "Adding material has been cancelled."),
        new("ja-JP", "ui.text.addingmaterialhasbeencancelled.message", "資材の追加をキャンセルしました。"),
        new("zh-CN", "ui.text.addingmaterialhasbeencancelled.message", "已取消新增物料。"),
        new("zh-HK", "ui.text.addingmaterialhasbeencancelled.message", "已取消新增物料。"),

        new("en-US", "ui.text.addnewdestination.message", "Add new transportation method"),
        new("ja-JP", "ui.text.addnewdestination.message", "輸送手段を追加"),
        new("zh-CN", "ui.text.addnewdestination.message", "新增运输方式"),
        new("zh-HK", "ui.text.addnewdestination.message", "新增運輸方式"),

        new("en-US", "ui.text.addnewmaterial.message", "Add new material"),
        new("ja-JP", "ui.text.addnewmaterial.message", "新規部品"),
        new("zh-CN", "ui.text.addnewmaterial.message", "新增物料"),
        new("zh-HK", "ui.text.addnewmaterial.message", "新增物料"),

        new("en-US", "ui.text.addnewperms.message", "Add Menu"),
        new("ja-JP", "ui.text.addnewperms.message", "メニュー新規作成"),
        new("zh-CN", "ui.text.addnewperms.message", "新增系统菜单"),
        new("zh-HK", "ui.text.addnewperms.message", "新增系統選單"),

        new("en-US", "ui.text.addnewrole.message", "Add role"),
        new("ja-JP", "ui.text.addnewrole.message", "ロール新規作成"),
        new("zh-CN", "ui.text.addnewrole.message", "新增角色"),
        new("zh-HK", "ui.text.addnewrole.message", "新增角色"),

        new("en-US", "ui.text.addnewuser.message", "Add user"),
        new("ja-JP", "ui.text.addnewuser.message", "ユーザ新規作成"),
        new("zh-CN", "ui.text.addnewuser.message", "新增用户"),
        new("zh-HK", "ui.text.addnewuser.message", "新增用戶"),

        new("en-US", "ui.text.addnewuserrole.message", "Add user Roles"),
        new("ja-JP", "ui.text.addnewuserrole.message", "ユーザーロール新規作成"),
        new("zh-CN", "ui.text.addnewuserrole.message", "新增角色用户"),
        new("zh-HK", "ui.text.addnewuserrole.message", "新增角色用戶"),

        new("en-US", "ui.text.addroleperms.message", "Add Role Menuss"),
        new("ja-JP", "ui.text.addroleperms.message", "ロールメニュー新規作成"),
        new("zh-CN", "ui.text.addroleperms.message", "新增角色菜单"),
        new("zh-HK", "ui.text.addroleperms.message", "新增角色選單"),

        new("en-US", "ui.text.admincannotbedeleted.message", "Admin cannot be deleted."),
        new("ja-JP", "ui.text.admincannotbedeleted.message", "adminは削除できません。"),
        new("zh-CN", "ui.text.admincannotbedeleted.message", "admin 不能删除。"),
        new("zh-HK", "ui.text.admincannotbedeleted.message", "admin 不能刪除。"),

        new("en-US", "ui.text.admincannotbedisabled.message", "Admin cannot be disabled."),
        new("ja-JP", "ui.text.admincannotbedisabled.message", "adminは無効にできません。"),
        new("zh-CN", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),
        new("zh-HK", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),

        new("en-US", "ui.text.administrator.message", "Administrator"),
        new("ja-JP", "ui.text.administrator.message", "管理者"),
        new("zh-CN", "ui.text.administrator.message", "管理员"),
        new("zh-HK", "ui.text.administrator.message", "管理員"),

        new("en-US", "ui.text.adminmustmaintainthesuperuserrole.message", "Admin must maintain the superUser Roles."),
        new("ja-JP", "ui.text.adminmustmaintainthesuperuserrole.message", "adminはスーパーユーザーの役割を維持する必要があります。"),
        new("zh-CN", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必须保持超级角色用户。"),
        new("zh-HK", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必須保持超級角色用戶。"),

        new("en-US", "ui.text.advancedquery.hint", "Open advanced query conditions"),
        new("ja-JP", "ui.text.advancedquery.hint", "詳細検索条件を開く"),
        new("zh-CN", "ui.text.advancedquery.hint", "打开高级查询条件"),
        new("zh-HK", "ui.text.advancedquery.hint", "開啟進階查詢條件"),

        new("en-US", "ui.text.afterlogginginloadsystemuserssystemroles.message", "After logging in, load system users, system roles, system menus, User Roless and Role Menuss."),
        new("ja-JP", "ui.text.afterlogginginloadsystemuserssystemroles.message", "ログイン後、システムユーザー、システムロール、システムメニュー、ユーザーロール、およびロールメニューを読み込みます。"),
        new("zh-CN", "ui.text.afterlogginginloadsystemuserssystemroles.message", "登录后加载系统用户、系统角色、系统菜单、用户角色与角色菜单。"),
        new("zh-HK", "ui.text.afterlogginginloadsystemuserssystemroles.message", "登入後載入系統用戶、系統角色、系統選單、用戶角色與角色選單。"),

        new("en-US", "ui.text.all.hint", "Export all records"),
        new("ja-JP", "ui.text.all.hint", "すべてのレコードをエクスポート"),
        new("zh-CN", "ui.text.all.hint", "导出全部记录"),
        new("zh-HK", "ui.text.all.hint", "匯出全部記錄"),

        new("en-US", "ui.text.all.message", "All"),
        new("ja-JP", "ui.text.all.message", "すべて"),
        new("zh-CN", "ui.text.all.message", "全部"),
        new("zh-HK", "ui.text.all.message", "全部"),

        new("en-US", "ui.text.all2.message", "All("),
        new("ja-JP", "ui.text.all2.message", "すべて("),
        new("zh-CN", "ui.text.all2.message", "全部("),
        new("zh-HK", "ui.text.all2.message", "全部("),

        new("en-US", "ui.text.allocate.label", "Allocate"),
        new("ja-JP", "ui.text.allocate.label", "割当"),
        new("zh-CN", "ui.text.allocate.label", "分配"),
        new("zh-HK", "ui.text.allocate.label", "分配"),
        new("en-US", "ui.text.allocate.message", "Allocate"),
        new("ja-JP", "ui.text.allocate.message", "割当"),
        new("zh-CN", "ui.text.allocate.message", "分配"),
        new("zh-HK", "ui.text.allocate.message", "分配"),

        new("en-US", "ui.text.allow.label", "Allow"),
        new("ja-JP", "ui.text.allow.label", "許可"),
        new("zh-CN", "ui.text.allow.label", "允许"),
        new("zh-HK", "ui.text.allow.label", "允許"),

        new("en-US", "ui.text.allperms.message", "All menus"),
        new("ja-JP", "ui.text.allperms.message", "すべてのメニュー"),
        new("zh-CN", "ui.text.allperms.message", "全部菜单"),
        new("zh-HK", "ui.text.allperms.message", "全部選單"),

        new("en-US", "ui.text.allpermscannotbedeleted.message", "All menus cannot be deleted."),
        new("ja-JP", "ui.text.allpermscannotbedeleted.message", "すべてのメニューは削除できません。"),
        new("zh-CN", "ui.text.allpermscannotbedeleted.message", "全部菜单不能删除。"),
        new("zh-HK", "ui.text.allpermscannotbedeleted.message", "全部選單不能刪除。"),

        new("en-US", "ui.text.applicationinfo.label", "Application"),
        new("ja-JP", "ui.text.applicationinfo.label", "アプリケーション"),
        new("zh-CN", "ui.text.applicationinfo.label", "程序信息"),
        new("zh-HK", "ui.text.applicationinfo.label", "程式資訊"),

        new("en-US", "ui.text.applicationusernameforpermissionassignment.hint", "Application user code for permission assignment"),
        new("ja-JP", "ui.text.applicationusernameforpermissionassignment.hint", "権限割当に使用するアプリケーションユーザーコード"),
        new("zh-CN", "ui.text.applicationusernameforpermissionassignment.hint", "应用用户编码，用于权限分配"),
        new("zh-HK", "ui.text.applicationusernameforpermissionassignment.hint", "應用用戶編碼，用於權限分配"),

        new("en-US", "ui.text.architecture.label", "Architecture"),
        new("ja-JP", "ui.text.architecture.label", "構造"),
        new("zh-CN", "ui.text.architecture.label", "架构"),
        new("zh-HK", "ui.text.architecture.label", "架構"),
        new("en-US", "ui.text.article.fragment", " records."),
        new("ja-JP", "ui.text.article.fragment", " 件。"),
        new("zh-CN", "ui.text.article.fragment", " 条。"),
        new("zh-HK", "ui.text.article.fragment", " 條。"),

        new("en-US", "ui.text.article2.fragment", " records:"),
        new("ja-JP", "ui.text.article2.fragment", " 件："),
        new("zh-CN", "ui.text.article2.fragment", " 条："),
        new("zh-HK", "ui.text.article2.fragment", " 條："),

        new("en-US", "ui.text.articleauthority.fragment", " records, system menus "),
        new("ja-JP", "ui.text.articleauthority.fragment", " 件、システムメニュー "),
        new("zh-CN", "ui.text.articleauthority.fragment", " 条，系统菜单 "),
        new("zh-HK", "ui.text.articleauthority.fragment", " 條，系統選單 "),

        new("en-US", "ui.text.articleroleperms.fragment", " records, Role Menuss "),
        new("ja-JP", "ui.text.articleroleperms.fragment", " 件、ロールメニュー "),
        new("zh-CN", "ui.text.articleroleperms.fragment", " 条，角色菜单 "),
        new("zh-HK", "ui.text.articleroleperms.fragment", " 條，角色選單 "),

        new("en-US", "ui.text.assignedperms.message", "Assigned system menus:"),
        new("ja-JP", "ui.text.assignedperms.message", "割当済みシステムメニュー："),
        new("zh-CN", "ui.text.assignedperms.message", "已分配系统菜单："),
        new("zh-HK", "ui.text.assignedperms.message", "已分配系統選單："),

        new("en-US", "ui.text.assignedroleperms.message", "Assigned Role Menuss:"),
        new("ja-JP", "ui.text.assignedroleperms.message", "割当済みロールメニュー："),
        new("zh-CN", "ui.text.assignedroleperms.message", "已分配角色菜单："),
        new("zh-HK", "ui.text.assignedroleperms.message", "已分配角色選單："),

        new("en-US", "ui.text.assignedroles.message", "Assigned roles:"),
        new("ja-JP", "ui.text.assignedroles.message", "割当済みロール："),
        new("zh-CN", "ui.text.assignedroles.message", "已分配角色："),
        new("zh-HK", "ui.text.assignedroles.message", "已分配角色："),

        new("en-US", "ui.text.assignedusers.message", "Assigned users:"),
        new("ja-JP", "ui.text.assignedusers.message", "割当済みユーザー："),
        new("zh-CN", "ui.text.assignedusers.message", "已分配用户："),
        new("zh-HK", "ui.text.assignedusers.message", "已分配用戶："),

        new("en-US", "ui.text.assignperms.hint", "Assign system menus to the selected role"),
        new("ja-JP", "ui.text.assignperms.hint", "選択したロールにシステムメニューを割り当て"),
        new("zh-CN", "ui.text.assignperms.hint", "为所选角色分配系统菜单"),
        new("zh-HK", "ui.text.assignperms.hint", "為所選角色分配系統選單"),

        new("en-US", "ui.text.assignperms.message", "Assign system menus"),
        new("ja-JP", "ui.text.assignperms.message", "システムメニュー割当"),
        new("zh-CN", "ui.text.assignperms.message", "分配系统菜单"),
        new("zh-HK", "ui.text.assignperms.message", "分配系統選單"),

        new("en-US", "ui.text.assignroleperms.message", "Assign Role Menuss"),
        new("ja-JP", "ui.text.assignroleperms.message", "ロールメニュー割当"),
        new("zh-CN", "ui.text.assignroleperms.message", "分配角色菜单"),
        new("zh-HK", "ui.text.assignroleperms.message", "分配角色選單"),

        new("en-US", "ui.text.assignroles.hint", "Assign roles to the selected user"),
        new("ja-JP", "ui.text.assignroles.hint", "選択したユーザーにロールを割り当て"),
        new("zh-CN", "ui.text.assignroles.hint", "为所选用户分配角色"),
        new("zh-HK", "ui.text.assignroles.hint", "為所選用戶分配角色"),

        new("en-US", "ui.text.assignroles.message", "Assign roles"),
        new("ja-JP", "ui.text.assignroles.message", "役割割当"),
        new("zh-CN", "ui.text.assignroles.message", "分配角色"),
        new("zh-HK", "ui.text.assignroles.message", "分配角色"),

        new("en-US", "ui.text.assignusers.hint", "Assign users to the selected role"),
        new("ja-JP", "ui.text.assignusers.hint", "選択したロールにユーザーを割り当て"),
        new("zh-CN", "ui.text.assignusers.hint", "为所选角色分配用户"),
        new("zh-HK", "ui.text.assignusers.hint", "為所選角色分配用戶"),

        new("en-US", "ui.text.assignusers.message", "Assign users"),
        new("ja-JP", "ui.text.assignusers.message", "ユーザー割当"),
        new("zh-CN", "ui.text.assignusers.message", "分配用户"),
        new("zh-HK", "ui.text.assignusers.message", "分配用戶"),

        new("en-US", "ui.text.authorize.message", "Authorize"),
        new("ja-JP", "ui.text.authorize.message", "権限付与"),
        new("zh-CN", "ui.text.authorize.message", "授权"),
        new("zh-HK", "ui.text.authorize.message", "授權"),

        new("en-US", "ui.text.avatar.label", "Avatar"),
        new("ja-JP", "ui.text.avatar.label", "アバター"),
        new("zh-CN", "ui.text.avatar.label", "头像"),
        new("zh-HK", "ui.text.avatar.label", "頭像"),

        new("en-US", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "Avatar contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "アバターに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "头像包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "頭像包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.avatarfiledoesnotexist.message", "Avatar file does not exist."),
        new("ja-JP", "ui.text.avatarfiledoesnotexist.message", "アバターファイルが存在しません。"),
        new("zh-CN", "ui.text.avatarfiledoesnotexist.message", "头像文件不存在。"),
        new("zh-HK", "ui.text.avatarfiledoesnotexist.message", "頭像檔案不存在。"),

        new("en-US", "ui.text.avataronlysupportssvggifpngandjpg.message", "Avatar only supports svg, gif, png, and jpg."),
        new("ja-JP", "ui.text.avataronlysupportssvggifpngandjpg.message", "アバターは svg、gif、png、jpg のみ対応しています。"),
        new("zh-CN", "ui.text.avataronlysupportssvggifpngandjpg.message", "头像只支持 svg、gif、png、jpg。"),
        new("zh-HK", "ui.text.avataronlysupportssvggifpngandjpg.message", "頭像只支援 svg、gif、png、jpg。"),

        new("en-US", "ui.text.barcode.fragment", "Barcode:"),
        new("ja-JP", "ui.text.barcode.fragment", "バーコード:"),
        new("zh-CN", "ui.text.barcode.fragment", " 条码："),
        new("zh-HK", "ui.text.barcode.fragment", " 條碼："),

        new("en-US", "ui.text.barcode2.label", "Barcode"),
        new("ja-JP", "ui.text.barcode2.label", "バーコード"),
        new("zh-CN", "ui.text.barcode2.label", "条码"),
        new("zh-HK", "ui.text.barcode2.label", "條碼"),

        new("en-US", "ui.text.barcode3.message", "Barcode:"),
        new("ja-JP", "ui.text.barcode3.message", "バーコード："),
        new("zh-CN", "ui.text.barcode3.message", "条码："),
        new("zh-HK", "ui.text.barcode3.message", "條碼："),

        new("en-US", "ui.text.barcodequantityparsingfailedpleaseunlock.error", "Barcode quantity parsing failed, please unlock."),
        new("ja-JP", "ui.text.barcodequantityparsingfailedpleaseunlock.error", "バーコード数の解析に失敗しました。ロックを解除してください。"),
        new("zh-CN", "ui.text.barcodequantityparsingfailedpleaseunlock.error", "条码数量解析失败，请解锁。"),
        new("zh-HK", "ui.text.barcodequantityparsingfailedpleaseunlock.error", "條碼數量解析失敗，請解鎖。"),

        new("en-US", "ui.text.barcodeserialnumber.message", "Barcode serial number"),
        new("ja-JP", "ui.text.barcodeserialnumber.message", "バーコード番号"),
        new("zh-CN", "ui.text.barcodeserialnumber.message", "条码序号"),
        new("zh-HK", "ui.text.barcodeserialnumber.message", "條碼序號"),

        new("en-US", "ui.text.barcodeserialnumbercontainsspecialch.invalid", "Barcode serial number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.barcodeserialnumbercontainsspecialch.invalid", "バーコード番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.barcodeserialnumbercontainsspecialch.invalid", "条码序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.barcodeserialnumbercontainsspecialch.invalid", "條碼序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.baruserrole.fragment", " records, User Roless "),
        new("ja-JP", "ui.text.baruserrole.fragment", " 件、ユーザーロール "),
        new("zh-CN", "ui.text.baruserrole.fragment", " 条，角色用户 "),
        new("zh-HK", "ui.text.baruserrole.fragment", " 條，角色用戶 "),

        new("en-US", "ui.text.basicdata.hint", "Open master data maintenance"),
        new("ja-JP", "ui.text.basicdata.hint", "基本データの保守を開く"),
        new("zh-CN", "ui.text.basicdata.hint", "打开基础数据维护"),
        new("zh-HK", "ui.text.basicdata.hint", "開啟基礎資料維護"),

        new("en-US", "ui.text.basicdata.menu", "Master"),
        new("ja-JP", "ui.text.basicdata.menu", "マスター"),
        new("zh-CN", "ui.text.basicdata.menu", "基础数据"),
        new("zh-HK", "ui.text.basicdata.menu", "基礎資料"),

        new("en-US", "ui.text.basicdataactionfailedtabtab.error", "Basic data {Action} failed Tab={Tab}"),
        new("ja-JP", "ui.text.basicdataactionfailedtabtab.error", "基本データ {Action} が失敗しました Tab={Tab}"),
        new("zh-CN", "ui.text.basicdataactionfailedtabtab.error", "基础数据{Action}失败 Tab={Tab}"),
        new("zh-HK", "ui.text.basicdataactionfailedtabtab.error", "基礎資料{Action}失敗 Tab={Tab}"),

        new("en-US", "ui.text.basicdatadeletion.message", "Basic data deletion"),
        new("ja-JP", "ui.text.basicdatadeletion.message", "基礎データの削除"),
        new("zh-CN", "ui.text.basicdatadeletion.message", "基础数据删除"),
        new("zh-HK", "ui.text.basicdatadeletion.message", "基礎資料刪除"),

        new("en-US", "ui.text.basicdatadownload.message", "Basic data download"),
        new("ja-JP", "ui.text.basicdatadownload.message", "基礎データのダウンロード"),
        new("zh-CN", "ui.text.basicdatadownload.message", "基础数据下载"),
        new("zh-HK", "ui.text.basicdatadownload.message", "基礎資料下載"),

        new("en-US", "ui.text.basicdatadownloadcompletedpathpathtabtabrowsrows.success", "Basic data download completed Path={Path} Tab={Tab} Rows={Rows}"),
        new("ja-JP", "ui.text.basicdatadownloadcompletedpathpathtabtabrowsrows.success", "基礎データのダウンロードが完了しました　Path={Path} Tab={Tab} Rows={Rows}"),
        new("zh-CN", "ui.text.basicdatadownloadcompletedpathpathtabtabrowsrows.success", "基础数据下载完成 Path={Path} Tab={Tab} Rows={Rows}"),
        new("zh-HK", "ui.text.basicdatadownloadcompletedpathpathtabtabrowsrows.success", "基礎資料下載完成 Path={Path} Tab={Tab} Rows={Rows}"),

        new("en-US", "ui.text.basicdatadownloadedsuccessfully.success", "Basic data downloaded successfully"),
        new("ja-JP", "ui.text.basicdatadownloadedsuccessfully.success", "基礎データのダウンロードに成功しました"),
        new("zh-CN", "ui.text.basicdatadownloadedsuccessfully.success", "基础数据下载成功"),
        new("zh-HK", "ui.text.basicdatadownloadedsuccessfully.success", "基礎資料下載成功"),

        new("en-US", "ui.text.basicdatadownloadfailed.error", "Basic data download failed"),
        new("ja-JP", "ui.text.basicdatadownloadfailed.error", "基礎データのダウンロードに失敗しました"),
        new("zh-CN", "ui.text.basicdatadownloadfailed.error", "基础数据下载失败"),
        new("zh-HK", "ui.text.basicdatadownloadfailed.error", "基礎資料下載失敗"),

        new("en-US", "ui.text.basicdataexport.message", "Basic data export"),
        new("ja-JP", "ui.text.basicdataexport.message", "基本データのエクスポート"),
        new("zh-CN", "ui.text.basicdataexport.message", "基础数据导出"),
        new("zh-HK", "ui.text.basicdataexport.message", "基礎資料匯出"),

        new("en-US", "ui.text.basicdataexportcompletedpathpathtabtabrowsrows.success", "Basic data export completed Path={Path} Tab={Tab} Rows={Rows}"),
        new("ja-JP", "ui.text.basicdataexportcompletedpathpathtabtabrowsrows.success", "基本データのエクスポートが完了しました Path={Path} Tab={Tab} Rows={Rows}"),
        new("zh-CN", "ui.text.basicdataexportcompletedpathpathtabtabrowsrows.success", "基础数据导出完成 Path={Path} Tab={Tab} Rows={Rows}"),
        new("zh-HK", "ui.text.basicdataexportcompletedpathpathtabtabrowsrows.success", "基礎資料匯出完成 Path={Path} Tab={Tab} Rows={Rows}"),

        new("en-US", "ui.text.basicdataexportedsuccessfully.success", "Basic data exported successfully"),
        new("ja-JP", "ui.text.basicdataexportedsuccessfully.success", "基本データは正常にエクスポートされました"),
        new("zh-CN", "ui.text.basicdataexportedsuccessfully.success", "基础数据导出成功"),
        new("zh-HK", "ui.text.basicdataexportedsuccessfully.success", "基礎資料匯出成功"),

        new("en-US", "ui.text.basicdataexportfailed.error", "Basic data export failed"),
        new("ja-JP", "ui.text.basicdataexportfailed.error", "基本データのエクスポートに失敗しました"),
        new("zh-CN", "ui.text.basicdataexportfailed.error", "基础数据导出失败"),
        new("zh-HK", "ui.text.basicdataexportfailed.error", "基礎資料匯出失敗"),

        new("en-US", "ui.text.basicdatahasbeenrefreshed.message", "Basic data has been refreshed"),
        new("ja-JP", "ui.text.basicdatahasbeenrefreshed.message", "基礎データが更新されました"),
        new("zh-CN", "ui.text.basicdatahasbeenrefreshed.message", "基础数据已刷新"),
        new("zh-HK", "ui.text.basicdatahasbeenrefreshed.message", "基礎資料已重新整理"),

        new("en-US", "ui.text.basicdataimport.message", "Basic data import"),
        new("ja-JP", "ui.text.basicdataimport.message", "基本的なデータのインポート"),
        new("zh-CN", "ui.text.basicdataimport.message", "基础数据导入"),
        new("zh-HK", "ui.text.basicdataimport.message", "基礎資料匯入"),

        new("en-US", "ui.text.basicdataimportedsuccessfully.success", "Basic data imported successfully"),
        new("ja-JP", "ui.text.basicdataimportedsuccessfully.success", "基本データは正常にインポートされました"),
        new("zh-CN", "ui.text.basicdataimportedsuccessfully.success", "基础数据导入成功"),
        new("zh-HK", "ui.text.basicdataimportedsuccessfully.success", "基礎資料匯入成功"),

        new("en-US", "ui.text.basicdataimportfailed.error", "Basic data import failed"),
        new("ja-JP", "ui.text.basicdataimportfailed.error", "基本データのインポートに失敗しました"),
        new("zh-CN", "ui.text.basicdataimportfailed.error", "基础数据导入失败"),
        new("zh-HK", "ui.text.basicdataimportfailed.error", "基礎資料匯入失敗"),

        new("en-US", "ui.text.basicdataquery.message", "Basic data query"),
        new("ja-JP", "ui.text.basicdataquery.message", "基本的なデータクエリ"),
        new("zh-CN", "ui.text.basicdataquery.message", "基础数据查询"),
        new("zh-HK", "ui.text.basicdataquery.message", "基礎資料查詢"),

        new("en-US", "ui.text.basicdatarefresh.message", "Basic data refresh"),
        new("ja-JP", "ui.text.basicdatarefresh.message", "基礎データの更新"),
        new("zh-CN", "ui.text.basicdatarefresh.message", "基础数据刷新"),
        new("zh-HK", "ui.text.basicdatarefresh.message", "基礎資料重新整理"),

        new("en-US", "ui.text.basicdatarefreshfailed.error", "Basic data refresh failed"),
        new("ja-JP", "ui.text.basicdatarefreshfailed.error", "基礎データの更新に失敗しました"),
        new("zh-CN", "ui.text.basicdatarefreshfailed.error", "基础数据刷新失败"),
        new("zh-HK", "ui.text.basicdatarefreshfailed.error", "基礎資料重新整理失敗"),

        new("en-US", "ui.text.basicdatastorage.message", "Basic data storage"),
        new("ja-JP", "ui.text.basicdatastorage.message", "基本的なデータストレージ"),
        new("zh-CN", "ui.text.basicdatastorage.message", "基础数据保存"),
        new("zh-HK", "ui.text.basicdatastorage.message", "基礎資料儲存"),

        new("en-US", "ui.text.basicdatatemplatedownloadedsuccessfully.success", "Basic data template downloaded successfully"),
        new("ja-JP", "ui.text.basicdatatemplatedownloadedsuccessfully.success", "基本データ テンプレートが正常にダウンロードされました"),
        new("zh-CN", "ui.text.basicdatatemplatedownloadedsuccessfully.success", "基础数据模板下载成功"),
        new("zh-HK", "ui.text.basicdatatemplatedownloadedsuccessfully.success", "基礎資料模板下載成功"),

        new("en-US", "ui.text.basicdatatemplatedownloadfailed.error", "Basic data template download failed"),
        new("ja-JP", "ui.text.basicdatatemplatedownloadfailed.error", "基本データテンプレートのダウンロードに失敗しました"),
        new("zh-CN", "ui.text.basicdatatemplatedownloadfailed.error", "基础数据模板下载失败"),
        new("zh-HK", "ui.text.basicdatatemplatedownloadfailed.error", "基礎資料模板下載失敗"),

        new("en-US", "ui.text.basicdataupdate.message", "Basic data update"),
        new("ja-JP", "ui.text.basicdataupdate.message", "基本データ更新"),
        new("zh-CN", "ui.text.basicdataupdate.message", "基础数据更新"),
        new("zh-HK", "ui.text.basicdataupdate.message", "基礎資料更新"),

        new("en-US", "ui.text.basicdataupload.message", "Basic data upload"),
        new("ja-JP", "ui.text.basicdataupload.message", "基礎データのアップロード"),
        new("zh-CN", "ui.text.basicdataupload.message", "基础数据上传"),
        new("zh-HK", "ui.text.basicdataupload.message", "基礎資料上傳"),

        new("en-US", "ui.text.basicdatauploadedsuccessfully.success", "Basic data uploaded successfully"),
        new("ja-JP", "ui.text.basicdatauploadedsuccessfully.success", "基礎データのアップロードに成功しました"),
        new("zh-CN", "ui.text.basicdatauploadedsuccessfully.success", "基础数据上传成功"),
        new("zh-HK", "ui.text.basicdatauploadedsuccessfully.success", "基礎資料上傳成功"),

        new("en-US", "ui.text.basicdatauploadfailed.error", "Basic data upload failed"),
        new("ja-JP", "ui.text.basicdatauploadfailed.error", "基礎データのアップロードに失敗しました"),
        new("zh-CN", "ui.text.basicdatauploadfailed.error", "基础数据上传失败"),
        new("zh-HK", "ui.text.basicdatauploadfailed.error", "基礎資料上傳失敗"),

        new("en-US", "ui.text.beattechnologycoltd.message", "Takt Technologies Co., Ltd."),
        new("ja-JP", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),
        new("zh-CN", "ui.text.beattechnologycoltd.message", "节拍科技有限公司"),
        new("zh-HK", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),

        new("en-US", "ui.text.bindlocalpasswords.hint", "Enter every password that the current Windows user cannot decrypt"),
        new("ja-JP", "ui.text.bindlocalpasswords.hint", "現在の Windows ユーザーが復号できないパスワードをすべて入力"),
        new("zh-CN", "ui.text.bindlocalpasswords.hint", "一次输入当前 Windows 用户无法解密的全部密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.hint", "一次輸入目前 Windows 用戶無法解密的全部密碼"),

        new("en-US", "ui.text.bindlocalpasswordscancelled.error", "Password re-encryption was cancelled. The current Windows user cannot decrypt the packaged secrets."),
        new("ja-JP", "ui.text.bindlocalpasswordscancelled.error", "パスワードの再暗号化がキャンセルされました。現在の Windows ユーザーではパッケージ内の暗号文を復号できません。"),
        new("zh-CN", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密码，当前 Windows 用户无法解密安装包中的密文。"),
        new("zh-HK", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密碼，目前 Windows 用戶無法解密安裝包中的密文。"),

        new("en-US", "ui.text.bindlocalpasswords.title", "Bind local passwords"),
        new("ja-JP", "ui.text.bindlocalpasswords.title", "本機パスワードを登録"),
        new("zh-CN", "ui.text.bindlocalpasswords.title", "绑定本机密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.title", "綁定本機密碼"),

        new("en-US", "ui.text.bindlocalpasswords.message", "Passwords in the installer were encrypted under another computer's Windows user, so the current user cannot decrypt them. Enter all required passwords in this dialog. The program will re-encrypt them with the current Windows user and write them back to the configuration. After success, reopen the program."),
        new("ja-JP", "ui.text.bindlocalpasswords.message", "インストールパッケージ内のパスワードは別のコンピューターの Windows ユーザーで暗号化されているため、現在のユーザーでは復号できません。必要なパスワードをこの画面で一度に入力してください。プログラムは現在の Windows ユーザーで再暗号化して設定に書き戻します。成功したらプログラムを再度開いてください。"),
        new("zh-CN", "ui.text.bindlocalpasswords.message", "安装包中的密码是在另一台电脑的 Windows 用户下加密的，当前用户无法解密。请在此一次输入需要的密码，程序会用当前 Windows 用户重新加密并写回配置。成功后请重新打开程序。"),
        new("zh-HK", "ui.text.bindlocalpasswords.message", "安裝包中的密碼是在另一台電腦的 Windows 用戶下加密的，目前用戶無法解密。請在此一次輸入需要的密碼，程式會用目前 Windows 用戶重新加密並寫回設定。成功後請重新開啟程式。"),
        new("en-US", "ui.text.biz.message", "Biz validation DTO is not configured:"),
        new("ja-JP", "ui.text.biz.message", "Biz 検証転送オブジェクトが設定されていません："),
        new("zh-CN", "ui.text.biz.message", "未配置 Biz 校验传输对象："),
        new("zh-HK", "ui.text.biz.message", "未設定 Biz 校驗傳輸對象："),

        new("en-US", "ui.text.brandslogan.label", "Takt · Balance · Stability"),
        new("ja-JP", "ui.text.brandslogan.label", "タクト · バランス · 安定稼働"),
        new("zh-CN", "ui.text.brandslogan.label", "算节拍 · 调平衡 · 稳产线"),
        new("zh-HK", "ui.text.brandslogan.label", "算節拍 · 調平衡 · 穩產線"),
        new("en-US", "ui.text.builtin.label", "Built-in"),
        new("ja-JP", "ui.text.builtin.label", "組み込みかどうか"),
        new("zh-CN", "ui.text.builtin.label", "是否内置"),
        new("zh-HK", "ui.text.builtin.label", "是否內置"),

        new("en-US", "ui.text.builtinrolescannotbeadded.message", "Built-in roles cannot be added:"),
        new("ja-JP", "ui.text.builtinrolescannotbeadded.message", "組み込みの役割は追加できません："),
        new("zh-CN", "ui.text.builtinrolescannotbeadded.message", "内置角色不能新增："),
        new("zh-HK", "ui.text.builtinrolescannotbeadded.message", "內置角色不能新增："),

        new("en-US", "ui.text.builtinrolescannotbedeleted.message", "Built-in roles cannot be deleted:"),
        new("ja-JP", "ui.text.builtinrolescannotbedeleted.message", "組み込みの役割は削除できません："),
        new("zh-CN", "ui.text.builtinrolescannotbedeleted.message", "内置角色不能删除："),
        new("zh-HK", "ui.text.builtinrolescannotbedeleted.message", "內置角色不能刪除："),

        new("en-US", "ui.text.button.message", "Button"),
        new("ja-JP", "ui.text.button.message", "ボタン"),
        new("zh-CN", "ui.text.button.message", "按钮"),
        new("zh-HK", "ui.text.button.message", "按鈕"),

        new("en-US", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "Button style `{key}` not found. Please confirm that TaktApp.xaml has been merged with TaktButtonStyles.xaml."),
        new("ja-JP", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "ボタンのスタイル「{key}」が見つかりません。TaktApp.xamlがTaktButtonStyles.xamlにマージされていることを確認してください。"),
        new("zh-CN", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "未找到按钮样式 `{key}`。请确认 TaktApp.xaml 已合并 TaktButtonStyles.xaml。"),
        new("zh-HK", "ui.text.buttonstylenotfoundpleaseconfirmthattakt.message", "未找到按鈕樣式 `{key}`。請確認 TaktApp.xaml 已合並 TaktButtonStyles.xaml。"),

        new("en-US", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "By using this software, you agree to abide by the following terms of service:"),
        new("ja-JP", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "本ソフトウェアを使用することにより、以下のサービス利用規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "使用本软件即表示您同意遵守以下服务条款："),
        new("zh-HK", "ui.text.byusingthissoftwareyouagreetoabidebythef.message", "使用本軟件即表示您同意遵守以下服務條款："),

        new("en-US", "ui.text.cache.label", "Cache "),
        new("ja-JP", "ui.text.cache.label", "キャッシュ "),
        new("zh-CN", "ui.text.cache.label", "缓存 "),
        new("zh-HK", "ui.text.cache.label", "緩存 "),

        new("en-US", "ui.text.calendar.hint", "Calendar used by this culture"),
        new("ja-JP", "ui.text.calendar.hint", "このカルチャで使う暦法"),
        new("zh-CN", "ui.text.calendar.hint", "该 Culture 使用的历法"),
        new("zh-HK", "ui.text.calendar.hint", "該 Culture 使用的曆法"),
        new("en-US", "ui.text.calendar.invalid", "Calendar is invalid."),
        new("ja-JP", "ui.text.calendar.invalid", "暦法が正しくありません。"),
        new("zh-CN", "ui.text.calendar.invalid", "历法不正确。"),
        new("zh-HK", "ui.text.calendar.invalid", "曆法不正確。"),
        new("en-US", "ui.text.calendar.label", "Calendar"),
        new("ja-JP", "ui.text.calendar.label", "暦法"),
        new("zh-CN", "ui.text.calendar.label", "历法"),
        new("zh-HK", "ui.text.calendar.label", "曆法"),
        new("en-US", "ui.text.calendar.placeholder", "Calendar"),
        new("ja-JP", "ui.text.calendar.placeholder", "暦法"),
        new("zh-CN", "ui.text.calendar.placeholder", "历法"),
        new("zh-HK", "ui.text.calendar.placeholder", "曆法"),
        new("en-US", "ui.text.calendar.required", "Calendar is required."),
        new("ja-JP", "ui.text.calendar.required", "暦法は必須です。"),
        new("zh-CN", "ui.text.calendar.required", "历法不能为空。"),
        new("zh-HK", "ui.text.calendar.required", "曆法不能為空。"),
        new("en-US", "ui.text.calendarcontainsspecialcharacter.invalid", "Calendar contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.calendarcontainsspecialcharacter.invalid", "暦法に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.calendarcontainsspecialcharacter.invalid", "历法包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.calendarcontainsspecialcharacter.invalid", "曆法包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cancel.label", "Cancel"),
        new("ja-JP", "ui.text.cancel.label", "キャンセル"),
        new("zh-CN", "ui.text.cancel.label", "取消"),
        new("zh-HK", "ui.text.cancel.label", "取消"),

        new("en-US", "ui.text.cancel.hint", "Discard the current action and close"),
        new("ja-JP", "ui.text.cancel.hint", "現在の操作を破棄して閉じる"),
        new("zh-CN", "ui.text.cancel.hint", "放弃当前操作并关闭"),
        new("zh-HK", "ui.text.cancel.hint", "放棄目前操作並關閉"),

        new("en-US", "ui.text.cancellogin.hint", "Discard sign-in and close"),
        new("ja-JP", "ui.text.cancellogin.hint", "ログインを破棄して閉じる"),
        new("zh-CN", "ui.text.cancellogin.hint", "放弃登录并关闭"),
        new("zh-HK", "ui.text.cancellogin.hint", "放棄登入並關閉"),

        new("en-US", "ui.text.create.fragment", "the new record"),
        new("ja-JP", "ui.text.create.fragment", "新規作成"),
        new("zh-CN", "ui.text.create.fragment", "新增"),
        new("zh-HK", "ui.text.create.fragment", "新增"),

        new("en-US", "ui.text.changes.fragment", "the changes"),
        new("ja-JP", "ui.text.changes.fragment", "変更"),
        new("zh-CN", "ui.text.changes.fragment", "更改"),
        new("zh-HK", "ui.text.changes.fragment", "變更"),

        new("en-US", "ui.text.discardandclose.hint", "Discard {Action} and close"),
        new("ja-JP", "ui.text.discardandclose.hint", "{Action}を破棄して閉じる"),
        new("zh-CN", "ui.text.discardandclose.hint", "放弃{Action}并关闭"),
        new("zh-HK", "ui.text.discardandclose.hint", "放棄{Action}並關閉"),

        new("en-US", "ui.text.cancelandclose.hint", "Cancel {Action} and close"),
        new("ja-JP", "ui.text.cancelandclose.hint", "{Action}をキャンセルして閉じる"),
        new("zh-CN", "ui.text.cancelandclose.hint", "取消{Action}并关闭"),
        new("zh-HK", "ui.text.cancelandclose.hint", "取消{Action}並關閉"),
        new("en-US", "ui.text.cannotbeblank.required", "Cannot be blank."),
        new("ja-JP", "ui.text.cannotbeblank.required", "空白にすることはできません。"),
        new("zh-CN", "ui.text.cannotbeblank.required", "不可空白。"),
        new("zh-HK", "ui.text.cannotbeblank.required", "不可空白。"),

        new("en-US", "ui.text.canonlyhandleitforoneday.placeholder", "Can only handle it for one day"),
        new("ja-JP", "ui.text.canonlyhandleitforoneday.placeholder", "1日のみ処理可能"),
        new("zh-CN", "ui.text.canonlyhandleitforoneday.placeholder", "只能处理一天"),
        new("zh-HK", "ui.text.canonlyhandleitforoneday.placeholder", "只能處理一天"),

        new("en-US", "ui.text.careercode.message", "Shipping destination code"),
        new("ja-JP", "ui.text.careercode.message", "仕向コード"),
        new("zh-CN", "ui.text.careercode.message", "仕向代码"),
        new("zh-HK", "ui.text.careercode.message", "仕向代碼"),

        new("en-US", "ui.text.careercodecontainsspecialcharactersp.invalid", "Shipping destination code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.careercodecontainsspecialcharactersp.invalid", "仕向コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.careercodecontainsspecialcharactersp.invalid", "仕向代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.careercodecontainsspecialcharactersp.invalid", "仕向代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.charactername.label", "Role name"),
        new("ja-JP", "ui.text.charactername.label", "ロール名"),
        new("zh-CN", "ui.text.charactername.label", "角色名称"),
        new("zh-HK", "ui.text.charactername.label", "角色名稱"),

        new("en-US", "ui.text.chinesename.label", "Chinese name"),
        new("ja-JP", "ui.text.chinesename.label", "中国語名"),
        new("zh-CN", "ui.text.chinesename.label", "中文名"),
        new("zh-HK", "ui.text.chinesename.label", "中文名"),

        new("en-US", "ui.text.chooseanydaywithinthemonth.placeholder", "Choose any day within the month"),
        new("ja-JP", "ui.text.chooseanydaywithinthemonth.placeholder", "その月の任意の日を選択"),
        new("zh-CN", "ui.text.chooseanydaywithinthemonth.placeholder", "任选该月内一天"),
        new("zh-HK", "ui.text.chooseanydaywithinthemonth.placeholder", "任選該月內一天"),

        new("en-US", "ui.text.chooseavatar.message", "Choose avatar"),
        new("ja-JP", "ui.text.chooseavatar.message", "アバターを選択"),
        new("zh-CN", "ui.text.chooseavatar.message", "选择头像"),
        new("zh-HK", "ui.text.chooseavatar.message", "選擇頭像"),

        new("en-US", "ui.text.clearavatar.message", "Clear avatar"),
        new("ja-JP", "ui.text.clearavatar.message", "アバターをクリア"),
        new("zh-CN", "ui.text.clearavatar.message", "清除头像"),
        new("zh-HK", "ui.text.clearavatar.message", "清除頭像"),

        new("en-US", "ui.text.collectiontime.label", "Collection time"),
        new("ja-JP", "ui.text.collectiontime.label", "収集時間"),
        new("zh-CN", "ui.text.collectiontime.label", "采集时间"),
        new("zh-HK", "ui.text.collectiontime.label", "采集時間"),

        new("en-US", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "Closing the login window cancels login."),
        new("ja-JP", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "ログイン画面を閉じるとログインは完了しません。"),
        new("zh-CN", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "关闭登录窗，未完成登录。"),
        new("zh-HK", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "關閉登入窗，未完成登入。"),

        new("en-US", "ui.text.close.message", "Close"),
        new("ja-JP", "ui.text.close.message", "閉じる"),
        new("zh-CN", "ui.text.close.message", "关闭"),
        new("zh-HK", "ui.text.close.message", "關閉"),
        new("en-US", "ui.text.column.label", "Column"),
        new("ja-JP", "ui.text.column.label", "列"),
        new("zh-CN", "ui.text.column.label", "列"),
        new("zh-HK", "ui.text.column.label", "列"),

        new("en-US", "ui.text.columnshouldbe.fragment", "Column should be"),
        new("ja-JP", "ui.text.columnshouldbe.fragment", "列は次のようにする必要があります"),
        new("zh-CN", "ui.text.columnshouldbe.fragment", " 列应为 "),
        new("zh-HK", "ui.text.columnshouldbe.fragment", " 列應為 "),

        new("en-US", "ui.text.columnvisibilitysettings.hint", "Show or hide table columns"),
        new("ja-JP", "ui.text.columnvisibilitysettings.hint", "テーブル列の表示/非表示を設定"),
        new("zh-CN", "ui.text.columnvisibilitysettings.hint", "设置表格列显示或隐藏"),
        new("zh-HK", "ui.text.columnvisibilitysettings.hint", "設定表格欄顯示或隱藏"),

        new("en-US", "ui.text.compression.message", "Compression"),
        new("ja-JP", "ui.text.compression.message", "圧縮"),
        new("zh-CN", "ui.text.compression.message", "压缩"),
        new("zh-HK", "ui.text.compression.message", "壓縮"),

        new("en-US", "ui.text.computername.label", "Computer Name"),
        new("ja-JP", "ui.text.computername.label", "コンピュータ名"),
        new("zh-CN", "ui.text.computername.label", "计算机名"),
        new("zh-HK", "ui.text.computername.label", "計算機名"),
        new("en-US", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "Configuration error: SMTP Server is not configured."),
        new("ja-JP", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "設定エラー：SMTPサーバーが設定されていません。"),
        new("zh-CN", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "配置错误：SMTP Server 未配置。"),
        new("zh-HK", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "設定錯誤：SMTP Server 未設定。"),

        new("en-US", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "Configuration error: SMTP user is not configured."),
        new("ja-JP", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "設定エラー：SMTPユーザーが設定されていません。"),
        new("zh-CN", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "配置错误：SMTP 用户未配置。"),
        new("zh-HK", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "設定錯誤：SMTP 用戶未設定。"),

        new("en-US", "ui.text.confirm.confirm", "Confirm"),
        new("ja-JP", "ui.text.confirm.confirm", "確認"),
        new("zh-CN", "ui.text.confirm.confirm", "确认"),
        new("zh-HK", "ui.text.confirm.confirm", "確認"),

        new("en-US", "ui.text.confirm.hint", "Confirm and continue this action"),
        new("ja-JP", "ui.text.confirm.hint", "確認してこの操作を続行"),
        new("zh-CN", "ui.text.confirm.hint", "确认并继续本次操作"),
        new("zh-HK", "ui.text.confirm.hint", "確認並繼續本次操作"),

        new("en-US", "ui.text.confirmationdialogfailedtodisplaytitle.error", "Confirmation dialog failed to display: {Title}"),
        new("ja-JP", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認ダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.confirmationdialogfailedtodisplaytitle.error", "确认对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.confirmdeletepermission.confirm", "Confirm delete system menu"),
        new("ja-JP", "ui.text.confirmdeletepermission.confirm", "システムメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletepermission.confirm", "确认删除系统菜单 "),
        new("zh-HK", "ui.text.confirmdeletepermission.confirm", "確認刪除系統選單 "),

        new("en-US", "ui.text.confirmdeleteselected.confirm", "Confirm deletion of the selected "),
        new("ja-JP", "ui.text.confirmdeleteselected.confirm", "選択した "),
        new("zh-CN", "ui.text.confirmdeleteselected.confirm", "确认删除选中的 "),
        new("zh-HK", "ui.text.confirmdeleteselected.confirm", "確認刪除選中的 "),

        new("en-US", "ui.text.confirmdeletion.confirm", "Confirm deletion"),
        new("ja-JP", "ui.text.confirmdeletion.confirm", "削除を確定する"),
        new("zh-CN", "ui.text.confirmdeletion.confirm", "确认删除"),
        new("zh-HK", "ui.text.confirmdeletion.confirm", "確認刪除"),

        new("en-US", "ui.text.confirmdeletionculture.confirm", "Confirm deletionCulture "),
        new("ja-JP", "ui.text.confirmdeletionculture.confirm", "言語の削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletionculture.confirm", "确认删除语言 "),
        new("zh-HK", "ui.text.confirmdeletionculture.confirm", "確認刪除語言 "),

        new("en-US", "ui.text.confirmdeletionofuserrole.confirm", "Confirm deletion of User Roles"),
        new("ja-JP", "ui.text.confirmdeletionofuserrole.confirm", "ユーザーロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletionofuserrole.confirm", "确认删除角色用户 "),
        new("zh-HK", "ui.text.confirmdeletionofuserrole.confirm", "確認刪除角色用戶 "),

        new("en-US", "ui.text.confirmdeletiontranslationkey.confirm", "Confirm deletiontranslation key "),
        new("ja-JP", "ui.text.confirmdeletiontranslationkey.confirm", "翻訳キーの削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletiontranslationkey.confirm", "确认删除翻译键 "),
        new("zh-HK", "ui.text.confirmdeletiontranslationkey.confirm", "確認刪除翻譯鍵 "),

        new("en-US", "ui.text.confirmimport.confirm", "Confirm import"),
        new("ja-JP", "ui.text.confirmimport.confirm", "インポートを確認"),
        new("zh-CN", "ui.text.confirmimport.confirm", "确认导入"),
        new("zh-HK", "ui.text.confirmimport.confirm", "確認匯入"),

        new("en-US", "ui.text.confirmroledeletion.confirm", "Confirm role deletion"),
        new("ja-JP", "ui.text.confirmroledeletion.confirm", "ロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmroledeletion.confirm", "确认删除角色 "),
        new("zh-HK", "ui.text.confirmroledeletion.confirm", "確認刪除角色 "),

        new("en-US", "ui.text.confirmtodeleteroleperms.confirm", "Confirm to delete Role Menuss"),
        new("ja-JP", "ui.text.confirmtodeleteroleperms.confirm", "ロールメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmtodeleteroleperms.confirm", "确认删除角色菜单 "),
        new("zh-HK", "ui.text.confirmtodeleteroleperms.confirm", "確認刪除角色選單 "),

        new("en-US", "ui.text.confirmuserdeletion.confirm", "Confirm user deletion"),
        new("ja-JP", "ui.text.confirmuserdeletion.confirm", "ユーザーの削除を確認する"),
        new("zh-CN", "ui.text.confirmuserdeletion.confirm", "确认删除用户 "),
        new("zh-HK", "ui.text.confirmuserdeletion.confirm", "確認刪除用戶 "),

        new("en-US", "ui.text.connecting.status", "Connecting"),
        new("ja-JP", "ui.text.connecting.status", "接続中"),
        new("zh-CN", "ui.text.connecting.status", "正在连接"),
        new("zh-HK", "ui.text.connecting.status", "正在連線"),

        new("en-US", "ui.text.connectingserverdatabase.status", "Connecting: {Server} / {Database}"),
        new("ja-JP", "ui.text.connectingserverdatabase.status", "接続中：{Server} / {Database}"),
        new("zh-CN", "ui.text.connectingserverdatabase.status", "正在连接：{Server} / {Database}"),
        new("zh-HK", "ui.text.connectingserverdatabase.status", "正在連線：{Server} / {Database}"),

        new("en-US", "ui.text.connectionfailed.error", "Connection failed"),
        new("ja-JP", "ui.text.connectionfailed.error", "接続に失敗しました"),
        new("zh-CN", "ui.text.connectionfailed.error", "连接失败"),
        new("zh-HK", "ui.text.connectionfailed.error", "連線失敗"),

        new("en-US", "ui.text.connectionfailed2.error", "Connection failed:"),
        new("ja-JP", "ui.text.connectionfailed2.error", "接続に失敗しました："),
        new("zh-CN", "ui.text.connectionfailed2.error", "连接失败："),
        new("zh-HK", "ui.text.connectionfailed2.error", "連線失敗："),

        new("en-US", "ui.text.connectioninformation.message", "Connection information"),
        new("ja-JP", "ui.text.connectioninformation.message", "接続情報"),
        new("zh-CN", "ui.text.connectioninformation.message", "连接信息"),
        new("zh-HK", "ui.text.connectioninformation.message", "連線資訊"),

        new("en-US", "ui.text.connectionresults.message", "Connection results"),
        new("ja-JP", "ui.text.connectionresults.message", "接続結果"),
        new("zh-CN", "ui.text.connectionresults.message", "连接结果"),
        new("zh-HK", "ui.text.connectionresults.message", "連線結果"),

        new("en-US", "ui.text.connectionsuccessful.success", "Connection successful"),
        new("ja-JP", "ui.text.connectionsuccessful.success", "接続に成功しました"),
        new("zh-CN", "ui.text.connectionsuccessful.success", "连接成功"),
        new("zh-HK", "ui.text.connectionsuccessful.success", "連線成功"),

        new("en-US", "ui.text.containsspecialcharactersretry.invalid", "Contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.containsspecialcharactersretry.invalid", "に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.copy.hint", "Copy system information"),
        new("ja-JP", "ui.text.copy.hint", "システム情報をコピー"),
        new("zh-CN", "ui.text.copy.hint", "复制系统信息"),
        new("zh-HK", "ui.text.copy.hint", "複製系統資訊"),

        new("en-US", "ui.text.copy.label", "Copy"),
        new("ja-JP", "ui.text.copy.label", "コピー"),
        new("zh-CN", "ui.text.copy.label", "复制"),
        new("zh-HK", "ui.text.copy.label", "複製"),

        new("en-US", "ui.text.cpuid.label", "CPU ID"),
        new("ja-JP", "ui.text.cpuid.label", "CPU ID"),
        new("zh-CN", "ui.text.cpuid.label", "CPU ID"),
        new("zh-HK", "ui.text.cpuid.label", "CPU ID"),

        new("en-US", "ui.text.cpu.label", "CPU"),
        new("ja-JP", "ui.text.cpu.label", "CPU"),
        new("zh-CN", "ui.text.cpu.label", "CPU"),
        new("zh-HK", "ui.text.cpu.label", "CPU"),

        new("en-US", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} Takt Technologies Co., Ltd. All rights reserved."),
        new("ja-JP", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。All rights reserved."),
        new("zh-CN", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 节拍科技有限公司。保留所有权利。"),
        new("zh-HK", "ui.text.copyright.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。保留所有權利。"),
        new("en-US", "ui.text.cpuid200.invalid", "CPU ID cannot exceed 200 characters"),
        new("ja-JP", "ui.text.cpuid200.invalid", "CPU IDは200文字を超えることはできません"),
        new("zh-CN", "ui.text.cpuid200.invalid", "CPU ID长度不能超过200个字符"),
        new("zh-HK", "ui.text.cpuid200.invalid", "CPU ID長度不能超過200個字元"),

        new("en-US", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU IDに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cpuusage.label", "CPU usage"),
        new("ja-JP", "ui.text.cpuusage.label", "CPU 使用率"),
        new("zh-CN", "ui.text.cpuusage.label", "CPU使用率"),
        new("zh-HK", "ui.text.cpuusage.label", "CPU使用率"),

        new("en-US", "ui.text.createdat.label", "Created at"),
        new("ja-JP", "ui.text.createdat.label", "作成日時"),
        new("zh-CN", "ui.text.createdat.label", "创建时间"),
        new("zh-HK", "ui.text.createdat.label", "建立時間"),

        new("en-US", "ui.text.createdby.label", "Created by"),
        new("ja-JP", "ui.text.createdby.label", "作成者"),
        new("zh-CN", "ui.text.createdby.label", "创建人"),
        new("zh-HK", "ui.text.createdby.label", "建立人"),

        new("en-US", "ui.text.createdipaddr.label", "Created IP"),
        new("ja-JP", "ui.text.createdipaddr.label", "作成IP"),
        new("zh-CN", "ui.text.createdipaddr.label", "创建 IP"),
        new("zh-HK", "ui.text.createdipaddr.label", "建立 IP"),

        new("en-US", "ui.text.createip.message", "Created IP"),
        new("ja-JP", "ui.text.createip.message", "作成IP"),
        new("zh-CN", "ui.text.createip.message", "创建 IP"),
        new("zh-HK", "ui.text.createip.message", "建立 IP"),

        new("en-US", "ui.text.creationtime.message", "Creation time"),
        new("ja-JP", "ui.text.creationtime.message", "作成時間"),
        new("zh-CN", "ui.text.creationtime.message", "创建时间"),
        new("zh-HK", "ui.text.creationtime.message", "建立時間"),

        new("en-US", "ui.text.creator.message", "Creator"),
        new("ja-JP", "ui.text.creator.message", "作成者"),
        new("zh-CN", "ui.text.creator.message", "创建人"),
        new("zh-HK", "ui.text.creator.message", "建立人"),

        new("en-US", "ui.text.creatorcontainsspecialcharactersplea.invalid", "Creator contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.creatorcontainsspecialcharactersplea.invalid", "作成者に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.creatorcontainsspecialcharactersplea.invalid", "创建人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.creatorcontainsspecialcharactersplea.invalid", "建立人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.csvfile.message", "CSV file"),
        new("ja-JP", "ui.text.csvfile.message", "CSV ファイル"),
        new("zh-CN", "ui.text.csvfile.message", "CSV 文件"),
        new("zh-HK", "ui.text.csvfile.message", "CSV 檔案"),

        new("en-US", "ui.text.culturesloaded.success", "Languages loaded"),
        new("ja-JP", "ui.text.culturesloaded.success", "言語の読み込みが完了しました"),
        new("zh-CN", "ui.text.culturesloaded.success", "语言加载完成"),
        new("zh-HK", "ui.text.culturesloaded.success", "語言載入完成"),

        new("en-US", "ui.text.culture.label", "Language"),
        new("ja-JP", "ui.text.culture.label", "言語"),
        new("zh-CN", "ui.text.culture.label", "语言"),
        new("zh-HK", "ui.text.culture.label", "語言"),

        new("en-US", "ui.text.culture.hint", "Choose the interface language"),
        new("ja-JP", "ui.text.culture.hint", "画面の表示言語を選択"),
        new("zh-CN", "ui.text.culture.hint", "选择界面显示语言"),
        new("zh-HK", "ui.text.culture.hint", "選擇介面顯示語言"),
        new("en-US", "ui.text.cumulative.label", "Total"),
        new("ja-JP", "ui.text.cumulative.label", "累積"),
        new("zh-CN", "ui.text.cumulative.label", "累计"),
        new("zh-HK", "ui.text.cumulative.label", "累計"),

        new("en-US", "ui.text.current.hint", "Export records on the current page"),
        new("ja-JP", "ui.text.current.hint", "現在のページのレコードをエクスポート"),
        new("zh-CN", "ui.text.current.hint", "导出当前页记录"),
        new("zh-HK", "ui.text.current.hint", "匯出目前頁記錄"),

        new("en-US", "ui.text.currencycode.hint", "ISO 4217 currency code"),
        new("ja-JP", "ui.text.currencycode.hint", "ISO 4217 通貨コード"),
        new("zh-CN", "ui.text.currencycode.hint", "ISO 4217 货币代码"),
        new("zh-HK", "ui.text.currencycode.hint", "ISO 4217 貨幣代碼"),
        new("en-US", "ui.text.currencycode.invalid", "Currency code is invalid."),
        new("ja-JP", "ui.text.currencycode.invalid", "通貨コードが正しくありません。"),
        new("zh-CN", "ui.text.currencycode.invalid", "货币代码不正确。"),
        new("zh-HK", "ui.text.currencycode.invalid", "貨幣代碼不正確。"),
        new("en-US", "ui.text.currencycode.label", "Currency"),
        new("ja-JP", "ui.text.currencycode.label", "通貨"),
        new("zh-CN", "ui.text.currencycode.label", "货币"),
        new("zh-HK", "ui.text.currencycode.label", "貨幣"),
        new("en-US", "ui.text.currencycode.placeholder", "Currency"),
        new("ja-JP", "ui.text.currencycode.placeholder", "通貨"),
        new("zh-CN", "ui.text.currencycode.placeholder", "货币"),
        new("zh-HK", "ui.text.currencycode.placeholder", "貨幣"),
        new("en-US", "ui.text.currencycode.required", "Currency is required."),
        new("ja-JP", "ui.text.currencycode.required", "通貨は必須です。"),
        new("zh-CN", "ui.text.currencycode.required", "货币不能为空。"),
        new("zh-HK", "ui.text.currencycode.required", "貨幣不能為空。"),
        new("en-US", "ui.text.currencycodecontainsspecialcharacter.invalid", "Currency contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.currencycodecontainsspecialcharacter.invalid", "通貨に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.currencycodecontainsspecialcharacter.invalid", "货币包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.currencycodecontainsspecialcharacter.invalid", "貨幣包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.current.message", "Current ("),
        new("ja-JP", "ui.text.current.message", "現在("),
        new("zh-CN", "ui.text.current.message", "当前("),
        new("zh-HK", "ui.text.current.message", "目前("),

        new("en-US", "ui.text.currentinternallibraries.label", "Current internal database:"),
        new("ja-JP", "ui.text.currentinternallibraries.label", "現在の内部データベース："),
        new("zh-CN", "ui.text.currentinternallibraries.label", "当前内部数据库："),
        new("zh-HK", "ui.text.currentinternallibraries.label", "目前內部資料庫："),

        new("en-US", "ui.text.currentloggedinuserandmachineinformation.hint", "Current logged in user and machine information"),
        new("ja-JP", "ui.text.currentloggedinuserandmachineinformation.hint", "現在ログインしているユーザーとマシンの情報"),
        new("zh-CN", "ui.text.currentloggedinuserandmachineinformation.hint", "当前登录用户与本机信息"),
        new("zh-HK", "ui.text.currentloggedinuserandmachineinformation.hint", "目前登入用戶與本機資訊"),

        new("en-US", "ui.text.dailynewspaper.hint", "View the daily scan report"),
        new("ja-JP", "ui.text.dailynewspaper.hint", "日次スキャンレポートを表示"),
        new("zh-CN", "ui.text.dailynewspaper.hint", "查看扫描日报"),
        new("zh-HK", "ui.text.dailynewspaper.hint", "查看掃描日報"),

        new("en-US", "ui.text.dailynewspaper.title", "Daily"),
        new("ja-JP", "ui.text.dailynewspaper.title", "日報"),
        new("zh-CN", "ui.text.dailynewspaper.title", "日报"),
        new("zh-HK", "ui.text.dailynewspaper.title", "日報"),

        new("en-US", "ui.text.dark.message", "Dark"),
        new("ja-JP", "ui.text.dark.message", "ダーク"),
        new("zh-CN", "ui.text.dark.message", "暗黑"),
        new("zh-HK", "ui.text.dark.message", "暗黑"),
        new("en-US", "ui.text.database.message", "Database"),
        new("ja-JP", "ui.text.database.message", "データベース"),
        new("zh-CN", "ui.text.database.message", "数据库"),
        new("zh-HK", "ui.text.database.message", "資料庫"),

        new("en-US", "ui.text.databasepassword.required", "Enter the database password."),
        new("ja-JP", "ui.text.databasepassword.required", "データベースパスワードを入力してください。"),
        new("zh-CN", "ui.text.databasepassword.required", "请输入数据库密码。"),
        new("zh-HK", "ui.text.databasepassword.required", "請輸入資料庫密碼。"),

        new("en-US", "ui.text.databasepassword.placeholder", "Enter the database password"),
        new("ja-JP", "ui.text.databasepassword.placeholder", "データベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.placeholder", "请输入数据库密码"),
        new("zh-HK", "ui.text.databasepassword.placeholder", "請輸入資料庫密碼"),

        new("en-US", "ui.text.databasepassword.label", "Database password"),
        new("ja-JP", "ui.text.databasepassword.label", "データベースパスワード"),
        new("zh-CN", "ui.text.databasepassword.label", "数据库密码"),
        new("zh-HK", "ui.text.databasepassword.label", "資料庫密碼"),

        new("en-US", "ui.text.databasepassword.hint", "Enter the database password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.databasepassword.hint", "現在の Windows ユーザーで再暗号化するデータベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.hint", "输入要用当前 Windows 用户重新加密的数据库密码"),
        new("zh-HK", "ui.text.databasepassword.hint", "輸入要用目前 Windows 用戶重新加密的資料庫密碼"),

        new("en-US", "ui.text.databaseinitializationfailed.error", "Database initialization failed."),
        new("ja-JP", "ui.text.databaseinitializationfailed.error", "データベースの初期化に失敗しました"),
        new("zh-CN", "ui.text.databaseinitializationfailed.error", "数据库初始化失败"),
        new("zh-HK", "ui.text.databaseinitializationfailed.error", "資料庫初始化失敗"),

        new("en-US", "ui.text.databaseconnectionfailed.error", "Database connection failed."),
        new("ja-JP", "ui.text.databaseconnectionfailed.error", "データベースへの接続に失敗しました。"),
        new("zh-CN", "ui.text.databaseconnectionfailed.error", "数据库连接失败。"),
        new("zh-HK", "ui.text.databaseconnectionfailed.error", "資料庫連線失敗。"),
        new("en-US", "ui.text.dateformat.hint", "Date format used by this culture"),
        new("ja-JP", "ui.text.dateformat.hint", "このカルチャで使う日付形式"),
        new("zh-CN", "ui.text.dateformat.hint", "该 Culture 使用的日期格式"),
        new("zh-HK", "ui.text.dateformat.hint", "該 Culture 使用的日期格式"),
        new("en-US", "ui.text.dateformat.invalid", "Date format is invalid."),
        new("ja-JP", "ui.text.dateformat.invalid", "日付形式が正しくありません。"),
        new("zh-CN", "ui.text.dateformat.invalid", "日期格式不正确。"),
        new("zh-HK", "ui.text.dateformat.invalid", "日期格式不正確。"),
        new("en-US", "ui.text.dateformat.label", "Date format"),
        new("ja-JP", "ui.text.dateformat.label", "日付形式"),
        new("zh-CN", "ui.text.dateformat.label", "日期格式"),
        new("zh-HK", "ui.text.dateformat.label", "日期格式"),
        new("en-US", "ui.text.dateformat.placeholder", "Date format"),
        new("ja-JP", "ui.text.dateformat.placeholder", "日付形式"),
        new("zh-CN", "ui.text.dateformat.placeholder", "日期格式"),
        new("zh-HK", "ui.text.dateformat.placeholder", "日期格式"),
        new("en-US", "ui.text.dateformat.required", "Date format is required."),
        new("ja-JP", "ui.text.dateformat.required", "日付形式は必須です。"),
        new("zh-CN", "ui.text.dateformat.required", "日期格式不能为空。"),
        new("zh-HK", "ui.text.dateformat.required", "日期格式不能為空。"),
        new("en-US", "ui.text.dateformatcontainsspecialcharacter.invalid", "Date format contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.dateformatcontainsspecialcharacter.invalid", "日付形式に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.dateformatcontainsspecialcharacter.invalid", "日期格式包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.dateformatcontainsspecialcharacter.invalid", "日期格式包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.databaseconfig.label", "Database settings"),
        new("ja-JP", "ui.text.databaseconfig.label", "データベース設定"),
        new("zh-CN", "ui.text.databaseconfig.label", "数据库配置"),
        new("zh-HK", "ui.text.databaseconfig.label", "資料庫設定"),

        new("en-US", "ui.text.databaseconfigsaved.success", "Database settings saved."),
        new("ja-JP", "ui.text.databaseconfigsaved.success", "データベース設定を保存しました。"),
        new("zh-CN", "ui.text.databaseconfigsaved.success", "数据库配置已保存。"),
        new("zh-HK", "ui.text.databaseconfigsaved.success", "資料庫設定已儲存。"),

        new("en-US", "ui.text.databaseconnectivityprobefailed.error", "Database connectivity probe failed"),
        new("ja-JP", "ui.text.databaseconnectivityprobefailed.error", "データベースの接続性検出に失敗しました"),
        new("zh-CN", "ui.text.databaseconnectivityprobefailed.error", "数据库连通性探测失败"),
        new("zh-HK", "ui.text.databaseconnectivityprobefailed.error", "資料庫連通性探測失敗"),

        new("en-US", "ui.text.databasedatabase.message", "Database: {database}"),
        new("ja-JP", "ui.text.databasedatabase.message", "データベース：{database}"),
        new("zh-CN", "ui.text.databasedatabase.message", "数据库：{database}"),
        new("zh-HK", "ui.text.databasedatabase.message", "資料庫：{database}"),

        new("en-US", "ui.text.databasepasswordupdated.success", "Database password updated."),
        new("ja-JP", "ui.text.databasepasswordupdated.success", "データベースパスワードを更新しました。"),
        new("zh-CN", "ui.text.databasepasswordupdated.success", "数据库密码已更新。"),
        new("zh-HK", "ui.text.databasepasswordupdated.success", "資料庫密碼已更新。"),

        new("en-US", "ui.text.databasetype.hint", "Select the database type"),
        new("ja-JP", "ui.text.databasetype.hint", "データベースの種類を選択"),
        new("zh-CN", "ui.text.databasetype.hint", "选择数据库类型"),
        new("zh-HK", "ui.text.databasetype.hint", "選擇資料庫類型"),

        new("en-US", "ui.text.databasetype.label", "Database type"),
        new("ja-JP", "ui.text.databasetype.label", "データベースの種類"),
        new("zh-CN", "ui.text.databasetype.label", "数据库类型"),
        new("zh-HK", "ui.text.databasetype.label", "資料庫類型"),

        new("en-US", "ui.text.date.label", "Date"),
        new("ja-JP", "ui.text.date.label", "日付"),
        new("zh-CN", "ui.text.date.label", "日期"),
        new("zh-HK", "ui.text.date.label", "日期"),

        new("en-US", "ui.text.default.label", "Default"),
        new("ja-JP", "ui.text.default.label", "既定かどうか"),
        new("zh-CN", "ui.text.default.label", "是否默认"),
        new("zh-HK", "ui.text.default.label", "是否預設"),

        new("en-US", "ui.text.defaulticon.message", "Default icon"),
        new("ja-JP", "ui.text.defaulticon.message", "既定アイコン"),
        new("zh-CN", "ui.text.defaulticon.message", "默认图标"),
        new("zh-HK", "ui.text.defaulticon.message", "預設圖示"),

        new("en-US", "ui.text.defaultprinter.label", "Default printer"),
        new("ja-JP", "ui.text.defaultprinter.label", "既定のプリンター"),
        new("zh-CN", "ui.text.defaultprinter.label", "默认打印机"),
        new("zh-HK", "ui.text.defaultprinter.label", "預設印表機"),

        new("en-US", "ui.text.dekudaily.message", "Outbound daily"),
        new("ja-JP", "ui.text.dekudaily.message", "デクデイリー"),
        new("zh-CN", "ui.text.dekudaily.message", "出库日报"),
        new("zh-HK", "ui.text.dekudaily.message", "出庫日報"),

        new("en-US", "ui.text.delete.hint", "Delete the selected records"),
        new("ja-JP", "ui.text.delete.hint", "選択したレコードを削除"),
        new("zh-CN", "ui.text.delete.hint", "删除所选记录"),
        new("zh-HK", "ui.text.delete.hint", "刪除所選記錄"),

        new("en-US", "ui.text.delete.label", "Delete"),
        new("ja-JP", "ui.text.delete.label", "削除"),
        new("zh-CN", "ui.text.delete.label", "删除"),
        new("zh-HK", "ui.text.delete.label", "刪除"),

        new("en-US", "ui.text.deletedat.label", "Deleted at"),
        new("ja-JP", "ui.text.deletedat.label", "削除日時"),
        new("zh-CN", "ui.text.deletedat.label", "删除时间"),
        new("zh-HK", "ui.text.deletedat.label", "刪除時間"),

        new("en-US", "ui.text.deletedby.label", "Deleted by"),
        new("ja-JP", "ui.text.deletedby.label", "削除者"),
        new("zh-CN", "ui.text.deletedby.label", "删除人"),
        new("zh-HK", "ui.text.deletedby.label", "刪除人"),

        new("en-US", "ui.text.deletedipaddr.label", "Deleted IP"),
        new("ja-JP", "ui.text.deletedipaddr.label", "削除IP"),
        new("zh-CN", "ui.text.deletedipaddr.label", "删除 IP"),
        new("zh-HK", "ui.text.deletedipaddr.label", "刪除 IP"),

        new("en-US", "ui.text.deleted.confirm", "Deleted"),
        new("ja-JP", "ui.text.deleted.confirm", "削除済み"),
        new("zh-CN", "ui.text.deleted.confirm", "是否删除"),
        new("zh-HK", "ui.text.deleted.confirm", "是否刪除"),

        new("en-US", "ui.text.deletedrecords.message", "Deleted "),
        new("ja-JP", "ui.text.deletedrecords.message", "削除しました "),
        new("zh-CN", "ui.text.deletedrecords.message", "已删除 "),
        new("zh-HK", "ui.text.deletedrecords.message", "已刪除 "),

        new("en-US", "ui.text.deletedrole.message", "Deleted role:"),
        new("ja-JP", "ui.text.deletedrole.message", "削除されたロール："),
        new("zh-CN", "ui.text.deletedrole.message", "已删除角色："),
        new("zh-HK", "ui.text.deletedrole.message", "已刪除角色："),

        new("en-US", "ui.text.deleteduser.message", "Deleted user:"),
        new("ja-JP", "ui.text.deleteduser.message", "削除されたユーザー："),
        new("zh-CN", "ui.text.deleteduser.message", "已删除用户："),
        new("zh-HK", "ui.text.deleteduser.message", "已刪除用戶："),

        new("en-US", "ui.text.deletefailed.error", "Delete failed"),
        new("ja-JP", "ui.text.deletefailed.error", "削除に失敗しました"),
        new("zh-CN", "ui.text.deletefailed.error", "删除失败"),
        new("zh-HK", "ui.text.deletefailed.error", "刪除失敗"),

        new("en-US", "ui.text.deleteip.message", "Delete IP"),
        new("ja-JP", "ui.text.deleteip.message", "IPを削除する"),
        new("zh-CN", "ui.text.deleteip.message", "删除IP"),
        new("zh-HK", "ui.text.deleteip.message", "刪除IP"),

        new("en-US", "ui.text.deleteculture.label", "DeleteCulture"),
        new("ja-JP", "ui.text.deleteculture.label", "言語を削除"),
        new("zh-CN", "ui.text.deleteculture.label", "删除语言"),
        new("zh-HK", "ui.text.deleteculture.label", "刪除語言"),

        new("en-US", "ui.text.deleteculturefailed.error", "DeleteCulturefailed"),
        new("ja-JP", "ui.text.deleteculturefailed.error", "言語の削除に失敗しました"),
        new("zh-CN", "ui.text.deleteculturefailed.error", "删除语言失败"),
        new("zh-HK", "ui.text.deleteculturefailed.error", "刪除語言失敗"),

        new("en-US", "ui.text.deleteperms.message", "Delete system menus"),
        new("ja-JP", "ui.text.deleteperms.message", "システムメニューを削除する"),
        new("zh-CN", "ui.text.deleteperms.message", "删除系统菜单"),
        new("zh-HK", "ui.text.deleteperms.message", "刪除系統選單"),

        new("en-US", "ui.text.deleteperson.message", "Deleted by"),
        new("ja-JP", "ui.text.deleteperson.message", "削除者"),
        new("zh-CN", "ui.text.deleteperson.message", "删除人"),
        new("zh-HK", "ui.text.deleteperson.message", "刪除人"),

        new("en-US", "ui.text.deleterole.message", "Delete role"),
        new("ja-JP", "ui.text.deleterole.message", "ロールを削除"),
        new("zh-CN", "ui.text.deleterole.message", "删除角色"),
        new("zh-HK", "ui.text.deleterole.message", "刪除角色"),

        new("en-US", "ui.text.deletesuccessfully.success", "Delete successfully"),
        new("ja-JP", "ui.text.deletesuccessfully.success", "削除に成功しました"),
        new("zh-CN", "ui.text.deletesuccessfully.success", "删除成功"),
        new("zh-HK", "ui.text.deletesuccessfully.success", "刪除成功"),

        new("en-US", "ui.text.deletetime.message", "Delete time"),
        new("ja-JP", "ui.text.deletetime.message", "削除日時"),
        new("zh-CN", "ui.text.deletetime.message", "删除时间"),
        new("zh-HK", "ui.text.deletetime.message", "刪除時間"),

        new("en-US", "ui.text.deletetranslation.label", "DeleteTranslation"),
        new("ja-JP", "ui.text.deletetranslation.label", "翻訳を削除"),
        new("zh-CN", "ui.text.deletetranslation.label", "删除翻译"),
        new("zh-HK", "ui.text.deletetranslation.label", "刪除翻譯"),

        new("en-US", "ui.text.deletetranslationfailed.error", "DeleteTranslationfailed"),
        new("ja-JP", "ui.text.deletetranslationfailed.error", "翻訳の削除に失敗しました"),
        new("zh-CN", "ui.text.deletetranslationfailed.error", "删除翻译失败"),
        new("zh-HK", "ui.text.deletetranslationfailed.error", "刪除翻譯失敗"),

        new("en-US", "ui.text.deleteuser.message", "Delete user"),
        new("ja-JP", "ui.text.deleteuser.message", "ユーザーを削除"),
        new("zh-CN", "ui.text.deleteuser.message", "删除用户"),
        new("zh-HK", "ui.text.deleteuser.message", "刪除用戶"),

        new("en-US", "ui.text.deleteuserrole.message", "Delete User Roles"),
        new("ja-JP", "ui.text.deleteuserrole.message", "ユーザーの役割を削除"),
        new("zh-CN", "ui.text.deleteuserrole.message", "删除角色用户"),
        new("zh-HK", "ui.text.deleteuserrole.message", "刪除角色用戶"),

        new("en-US", "ui.text.deliverytime.message", "Delivery time"),
        new("ja-JP", "ui.text.deliverytime.message", "出庫時刻"),
        new("zh-CN", "ui.text.deliverytime.message", "出库时间"),
        new("zh-HK", "ui.text.deliverytime.message", "出庫時間"),

        new("en-US", "ui.text.deliverytimecontainsspecialcharacter.invalid", "Delivery time contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.deliverytimecontainsspecialcharacter.invalid", "出庫時刻に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.deliverytimecontainsspecialcharacter.invalid", "出库时间包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.deliverytimecontainsspecialcharacter.invalid", "出庫時間包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.departuredate.label", "Outbound date"),
        new("ja-JP", "ui.text.departuredate.label", "出庫日"),
        new("zh-CN", "ui.text.departuredate.label", "出库日"),
        new("zh-HK", "ui.text.departuredate.label", "出庫日"),

        new("en-US", "ui.text.departurefailed.error", "Departure failed"),
        new("ja-JP", "ui.text.departurefailed.error", "出発失敗"),
        new("zh-CN", "ui.text.departurefailed.error", "出库失败"),
        new("zh-HK", "ui.text.departurefailed.error", "出庫失敗"),

        new("en-US", "ui.text.description.label", "Description"),
        new("ja-JP", "ui.text.description.label", "説明"),
        new("zh-CN", "ui.text.description.label", "说明"),
        new("zh-HK", "ui.text.description.label", "說明"),

        new("en-US", "ui.text.descriptioncontainsspecialcharacters.invalid", "Description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.descriptioncontainsspecialcharacters.invalid", "説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.descriptioncontainsspecialcharacters.invalid", "说明包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.descriptioncontainsspecialcharacters.invalid", "說明包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.destination.label", "Transportation method"),
        new("ja-JP", "ui.text.destination.label", "輸送方法"),
        new("zh-CN", "ui.text.destination.label", "运输方式"),
        new("zh-HK", "ui.text.destination.label", "運輸方式"),

        new("en-US", "ui.text.destinationcode.message", "Transportation method code"),
        new("ja-JP", "ui.text.destinationcode.message", "輸送方法コード"),
        new("zh-CN", "ui.text.destinationcode.message", "运输方式代码"),
        new("zh-HK", "ui.text.destinationcode.message", "運輸方式代碼"),

        new("en-US", "ui.text.destinationcontainsspecialcharacters.invalid", "Destination contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.destinationcontainsspecialcharacters.invalid", "仕向地に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.destinationcontainsspecialcharacters.invalid", "仕向地包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.destinationcontainsspecialcharacters.invalid", "仕向地包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.destinationfieldistoolong.message", "Transportation method field is too long:"),
        new("ja-JP", "ui.text.destinationfieldistoolong.message", "輸送手段フィールドが長すぎます："),
        new("zh-CN", "ui.text.destinationfieldistoolong.message", "运输方式字段超长："),
        new("zh-HK", "ui.text.destinationfieldistoolong.message", "運輸方式字段超長："),

        new("en-US", "ui.text.destinationinformation.hint", "View destination and shipping method"),
        new("ja-JP", "ui.text.destinationinformation.hint", "仕向と輸送方法を表示"),
        new("zh-CN", "ui.text.destinationinformation.hint", "查看仕向与运输方式"),
        new("zh-HK", "ui.text.destinationinformation.hint", "查看仕向與運輸方式"),

        new("en-US", "ui.text.destinationinformation.title", "Transportation method"),
        new("ja-JP", "ui.text.destinationinformation.title", "輸送方法"),
        new("zh-CN", "ui.text.destinationinformation.title", "运输方式"),
        new("zh-HK", "ui.text.destinationinformation.title", "運輸方式"),

        new("en-US", "ui.text.destinationinformationimporttemplate.message", "Transportation method import template"),
        new("ja-JP", "ui.text.destinationinformationimporttemplate.message", "輸送手段インポートテンプレート"),
        new("zh-CN", "ui.text.destinationinformationimporttemplate.message", "运输方式导入模板"),
        new("zh-HK", "ui.text.destinationinformationimporttemplate.message", "運輸方式匯入模板"),

        new("en-US", "ui.text.destinationlist.message", "Transportation method list"),
        new("ja-JP", "ui.text.destinationlist.message", "輸送手段表"),
        new("zh-CN", "ui.text.destinationlist.message", "运输方式表"),
        new("zh-HK", "ui.text.destinationlist.message", "運輸方式表"),

        new("en-US", "ui.text.destinationname.message", "Transportation method name"),
        new("ja-JP", "ui.text.destinationname.message", "輸送方法名"),
        new("zh-CN", "ui.text.destinationname.message", "运输方式名称"),
        new("zh-HK", "ui.text.destinationname.message", "運輸方式名稱"),

        new("en-US", "ui.text.destinationrecords.fragment", " destination records."),
        new("ja-JP", "ui.text.destinationrecords.fragment", " 件の輸送方式。"),
        new("zh-CN", "ui.text.destinationrecords.fragment", " 条运输方式。"),
        new("zh-HK", "ui.text.destinationrecords.fragment", " 條運輸方式。"),

        new("en-US", "ui.text.destinationrecordsirreversible.fragment", " destination records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.destinationrecordsirreversible.fragment", " 件の輸送方式を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.destinationrecordsirreversible.fragment", " 条运输方式？删除后不可恢复。"),
        new("zh-HK", "ui.text.destinationrecordsirreversible.fragment", " 條運輸方式？刪除後不可恢復。"),

        new("en-US", "ui.text.destinationsavedsuccessfully.success", "Transportation method saved successfully"),
        new("ja-JP", "ui.text.destinationsavedsuccessfully.success", "輸送手段が正常に保存されました"),
        new("zh-CN", "ui.text.destinationsavedsuccessfully.success", "运输方式保存成功"),
        new("zh-HK", "ui.text.destinationsavedsuccessfully.success", "運輸方式儲存成功"),

        new("en-US", "ui.text.details.hint", "View details of the selected record"),
        new("ja-JP", "ui.text.details.hint", "選択したレコードの明細を表示"),
        new("zh-CN", "ui.text.details.hint", "查看所选记录明细"),
        new("zh-HK", "ui.text.details.hint", "查看所選記錄明細"),

        new("en-US", "ui.text.details.label", "Details"),
        new("ja-JP", "ui.text.details.label", "明細"),
        new("zh-CN", "ui.text.details.label", "明细"),
        new("zh-HK", "ui.text.details.label", "明細"),
        new("en-US", "ui.text.detailtable.label", "Line"),
        new("ja-JP", "ui.text.detailtable.label", "明細行"),
        new("zh-CN", "ui.text.detailtable.label", "子表"),
        new("zh-HK", "ui.text.detailtable.label", "子表"),

        new("en-US", "ui.text.developer.message", "Developer:"),
        new("ja-JP", "ui.text.developer.message", "開発者："),
        new("zh-CN", "ui.text.developer.message", "开发者："),
        new("zh-HK", "ui.text.developer.message", "開發者："),

        new("en-US", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. Developers may update these terms when necessary; continued use shall be deemed acceptance of the updated terms."),
        new("ja-JP", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 開発者は必要に応じてこれらの規約を更新できます。継続して使用すると、更新された規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 开发者可在必要时更新本条款；继续使用即视为接受更新后的条款。"),
        new("zh-HK", "ui.text.n5developersmayupdatethesetermswhenneces.message", "5. 開發者可在必要時更新本條款；繼續使用即視為接受更新後的條款。"),

        new("en-US", "ui.text.disk.label", "Disk "),
        new("ja-JP", "ui.text.disk.label", "ディスク "),
        new("zh-CN", "ui.text.disk.label", "硬盘 "),
        new("zh-HK", "ui.text.disk.label", "硬盤 "),

        new("en-US", "ui.text.diskinfo.label", "Disk information"),
        new("ja-JP", "ui.text.diskinfo.label", "ディスク情報"),
        new("zh-CN", "ui.text.diskinfo.label", "硬盘信息"),
        new("zh-HK", "ui.text.diskinfo.label", "硬盤資訊"),

        new("en-US", "ui.text.diskusage.label", "Disk usage"),
        new("ja-JP", "ui.text.diskusage.label", "ディスク使用率"),
        new("zh-CN", "ui.text.diskusage.label", "硬盘使用率"),
        new("zh-HK", "ui.text.diskusage.label", "硬盤使用率"),

        new("en-US", "ui.text.displayname.invalid", "Display name format is invalid."),
        new("ja-JP", "ui.text.displayname.invalid", "表示名の形式が正しくありません。"),
        new("zh-CN", "ui.text.displayname.invalid", "显示名称格式不正确。"),
        new("zh-HK", "ui.text.displayname.invalid", "顯示名稱格式不正確。"),

        new("en-US", "ui.text.displayname.label", "Display name"),
        new("ja-JP", "ui.text.displayname.label", "表示名"),
        new("zh-CN", "ui.text.displayname.label", "显示名称"),
        new("zh-HK", "ui.text.displayname.label", "顯示名稱"),

        new("en-US", "ui.text.displaynamecannotbeempty.required", "Display name cannot be empty."),
        new("ja-JP", "ui.text.displaynamecannotbeempty.required", "表示名は空にできません。"),
        new("zh-CN", "ui.text.displaynamecannotbeempty.required", "显示名称不能为空。"),
        new("zh-HK", "ui.text.displaynamecannotbeempty.required", "顯示名稱不能為空。"),

        new("en-US", "ui.text.displaynamecontainsspecialcharacters.invalid", "Display name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.displaynamecontainsspecialcharacters.invalid", "表示名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.displaynamecontainsspecialcharacters.invalid", "显示名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.displaynamecontainsspecialcharacters.invalid", "顯示名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.dm.label", "Dm"),
        new("ja-JP", "ui.text.dm.label", "Dm"),
        new("zh-CN", "ui.text.dm.label", "Dm"),
        new("zh-HK", "ui.text.dm.label", "Dm"),
        new("en-US", "ui.text.download.hint", "Download the master data import template"),
        new("ja-JP", "ui.text.download.hint", "基本データ取込テンプレートをダウンロード"),
        new("zh-CN", "ui.text.download.hint", "下载基础数据导入模板"),
        new("zh-HK", "ui.text.download.hint", "下載基礎資料匯入模板"),

        new("en-US", "ui.text.download.label", "Download"),
        new("ja-JP", "ui.text.download.label", "ダウンロード"),
        new("zh-CN", "ui.text.download.label", "下载"),
        new("zh-HK", "ui.text.download.label", "下載"),

        new("en-US", "ui.text.download2.message", "Download."),
        new("ja-JP", "ui.text.download2.message", "ダウンロード。"),
        new("zh-CN", "ui.text.download2.message", "下载。"),
        new("zh-HK", "ui.text.download2.message", "下載。"),

        new("en-US", "ui.text.downloadcanceled.message", "Download canceled."),
        new("ja-JP", "ui.text.downloadcanceled.message", "ダウンロードがキャンセルされました。"),
        new("zh-CN", "ui.text.downloadcanceled.message", "已取消下载。"),
        new("zh-HK", "ui.text.downloadcanceled.message", "已取消下載。"),

        new("en-US", "ui.text.downloadfailed.error", "Download failed"),
        new("ja-JP", "ui.text.downloadfailed.error", "ダウンロードに失敗しました"),
        new("zh-CN", "ui.text.downloadfailed.error", "下载失败"),
        new("zh-HK", "ui.text.downloadfailed.error", "下載失敗"),

        new("en-US", "ui.text.downloadfailed2.error", "Download failed:"),
        new("ja-JP", "ui.text.downloadfailed2.error", "ダウンロードに失敗しました："),
        new("zh-CN", "ui.text.downloadfailed2.error", "下载失败："),
        new("zh-HK", "ui.text.downloadfailed2.error", "下載失敗："),

        new("en-US", "ui.text.downloadresults.message", "Download results"),
        new("ja-JP", "ui.text.downloadresults.message", "ダウンロード結果"),
        new("zh-CN", "ui.text.downloadresults.message", "下载结果"),
        new("zh-HK", "ui.text.downloadresults.message", "下載結果"),

        new("en-US", "ui.text.downloadsuccessful.success", "Download successful:"),
        new("ja-JP", "ui.text.downloadsuccessful.success", "ダウンロードに成功しました："),
        new("zh-CN", "ui.text.downloadsuccessful.success", "下载成功："),
        new("zh-HK", "ui.text.downloadsuccessful.success", "下載成功："),

        new("en-US", "ui.text.driveletter.label", "Drive"),
        new("ja-JP", "ui.text.driveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.driveletter.label", "盘符"),
        new("zh-HK", "ui.text.driveletter.label", "盤符"),

        new("en-US", "ui.text.drivername.label", "Driver"),
        new("ja-JP", "ui.text.drivername.label", "ドライバー"),
        new("zh-CN", "ui.text.drivername.label", "驱动"),
        new("zh-HK", "ui.text.drivername.label", "驅動"),

        new("en-US", "ui.text.driverversion.label", "Driver version"),
        new("ja-JP", "ui.text.driverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.driverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.driverversion.label", "驅動版本"),

        new("en-US", "ui.text.dtaitdepartmentserialnumberscan.message", "DTA IT Department - Serial Scan"),
        new("ja-JP", "ui.text.dtaitdepartmentserialnumberscan.message", "DTA IT部 - シリアルスキャン"),
        new("zh-CN", "ui.text.dtaitdepartmentserialnumberscan.message", "DTA IT部 - 序号扫描"),
        new("zh-HK", "ui.text.dtaitdepartmentserialnumberscan.message", "DTA IT部 - 序號掃描"),

        new("en-US", "ui.text.edit.hint", "Edit the selected record"),
        new("ja-JP", "ui.text.edit.hint", "選択したレコードを編集"),
        new("zh-CN", "ui.text.edit.hint", "编辑所选记录"),
        new("zh-HK", "ui.text.edit.hint", "編輯所選記錄"),

        new("en-US", "ui.text.edit.label", "Edit"),
        new("ja-JP", "ui.text.edit.label", "編集"),
        new("zh-CN", "ui.text.edit.label", "编辑"),
        new("zh-HK", "ui.text.edit.label", "編輯"),

        new("en-US", "ui.text.editdestination.message", "Edit transportation method"),
        new("ja-JP", "ui.text.editdestination.message", "輸送手段を編集する"),
        new("zh-CN", "ui.text.editdestination.message", "编辑运输方式"),
        new("zh-HK", "ui.text.editdestination.message", "編輯運輸方式"),

        new("en-US", "ui.text.editingofdestinationhasbeencancelled.message", "Editing of transportation method has been cancelled."),
        new("ja-JP", "ui.text.editingofdestinationhasbeencancelled.message", "輸送手段の編集をキャンセルしました。"),
        new("zh-CN", "ui.text.editingofdestinationhasbeencancelled.message", "已取消编辑运输方式。"),
        new("zh-HK", "ui.text.editingofdestinationhasbeencancelled.message", "已取消編輯運輸方式。"),

        new("en-US", "ui.text.editingofmodelhasbeencancelled.message", "Editing of shipping destination has been cancelled."),
        new("ja-JP", "ui.text.editingofmodelhasbeencancelled.message", "仕向の編集をキャンセルしました。"),
        new("zh-CN", "ui.text.editingofmodelhasbeencancelled.message", "已取消编辑仕向。"),
        new("zh-HK", "ui.text.editingofmodelhasbeencancelled.message", "已取消編輯仕向。"),

        new("en-US", "ui.text.editingofthematerialhasbeencancelled.message", "Editing of the material has been cancelled."),
        new("ja-JP", "ui.text.editingofthematerialhasbeencancelled.message", "資材の編集をキャンセルしました。"),
        new("zh-CN", "ui.text.editingofthematerialhasbeencancelled.message", "已取消编辑物料。"),
        new("zh-HK", "ui.text.editingofthematerialhasbeencancelled.message", "已取消編輯物料。"),

        new("en-US", "ui.text.editculture.label", "Edit Culture"),
        new("ja-JP", "ui.text.editculture.label", "言語編集"),
        new("zh-CN", "ui.text.editculture.label", "编辑语言"),
        new("zh-HK", "ui.text.editculture.label", "編輯語言"),

        new("en-US", "ui.text.editmaterial.message", "Edit material"),
        new("ja-JP", "ui.text.editmaterial.message", "素材を編集する"),
        new("zh-CN", "ui.text.editmaterial.message", "编辑物料"),
        new("zh-HK", "ui.text.editmaterial.message", "編輯物料"),

        new("en-US", "ui.text.editmodel.message", "Edit shipping destination"),
        new("ja-JP", "ui.text.editmodel.message", "仕向の編集"),
        new("zh-CN", "ui.text.editmodel.message", "编辑仕向"),
        new("zh-HK", "ui.text.editmodel.message", "編輯仕向"),

        new("en-US", "ui.text.editperms.message", "Edit Menus"),
        new("ja-JP", "ui.text.editperms.message", "メニュー編集"),
        new("zh-CN", "ui.text.editperms.message", "编辑系统菜单"),
        new("zh-HK", "ui.text.editperms.message", "編輯系統選單"),

        new("en-US", "ui.text.editrole.message", "Edit role"),
        new("ja-JP", "ui.text.editrole.message", "役割編集"),
        new("zh-CN", "ui.text.editrole.message", "编辑角色"),
        new("zh-HK", "ui.text.editrole.message", "編輯角色"),

        new("en-US", "ui.text.editroleperms.message", "Edit Role Menuss"),
        new("ja-JP", "ui.text.editroleperms.message", "ロールメニュー編集"),
        new("zh-CN", "ui.text.editroleperms.message", "编辑角色菜单"),
        new("zh-HK", "ui.text.editroleperms.message", "編輯角色選單"),

        new("en-US", "ui.text.edittranslation.label", "Edit Translation"),
        new("ja-JP", "ui.text.edittranslation.label", "翻訳編集"),
        new("zh-CN", "ui.text.edittranslation.label", "编辑翻译"),
        new("zh-HK", "ui.text.edittranslation.label", "編輯翻譯"),

        new("en-US", "ui.text.edituser.message", "Edit user"),
        new("ja-JP", "ui.text.edituser.message", "ユーザーの編集"),
        new("zh-CN", "ui.text.edituser.message", "编辑用户"),
        new("zh-HK", "ui.text.edituser.message", "編輯用戶"),

        new("en-US", "ui.text.edituserrole.message", "Edit User Roles"),
        new("ja-JP", "ui.text.edituserrole.message", "ユーザー役割編集"),
        new("zh-CN", "ui.text.edituserrole.message", "编辑角色用户"),
        new("zh-HK", "ui.text.edituserrole.message", "編輯角色用戶"),

        new("en-US", "ui.text.emailsendingfailed.error", "Email sending failed:"),
        new("ja-JP", "ui.text.emailsendingfailed.error", "メールの送信に失敗しました："),
        new("zh-CN", "ui.text.emailsendingfailed.error", "邮件发送失败："),
        new("zh-HK", "ui.text.emailsendingfailed.error", "郵件發送失敗："),

        new("en-US", "ui.text.emailsendingtypekindresultfailed.error", "Email sending: Type={Kind} Result=Failed"),
        new("ja-JP", "ui.text.emailsendingtypekindresultfailed.error", "メール送信：タイプ={Kind} 結果=失敗"),
        new("zh-CN", "ui.text.emailsendingtypekindresultfailed.error", "邮件发送: 类型={Kind} 结果=失败"),
        new("zh-HK", "ui.text.emailsendingtypekindresultfailed.error", "郵件發送: 類型={Kind} 結果=失敗"),

        new("en-US", "ui.text.emailsendingtypekindresultfailedreason.error", "Email sending: Type={Kind} Result=Failed {Reason}"),
        new("ja-JP", "ui.text.emailsendingtypekindresultfailedreason.error", "メール送信：タイプ={Kind} 結果=失敗 {Reason}"),
        new("zh-CN", "ui.text.emailsendingtypekindresultfailedreason.error", "邮件发送: 类型={Kind} 结果=失败 {Reason}"),
        new("zh-HK", "ui.text.emailsendingtypekindresultfailedreason.error", "郵件發送: 類型={Kind} 結果=失敗 {Reason}"),

        new("en-US", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "Email sending: Type={Kind} Result=Successful Recipient={To}"),
        new("ja-JP", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "メール送信：タイプ={Kind} 結果=成功 宛先={To}"),
        new("zh-CN", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "邮件发送: 类型={Kind} 结果=成功 收件人={To}"),
        new("zh-HK", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "郵件發送: 類型={Kind} 結果=成功 收件人={To}"),

        new("en-US", "ui.text.enabled.label", "Enabled"),
        new("ja-JP", "ui.text.enabled.label", "有効かどうか"),
        new("zh-CN", "ui.text.enabled.label", "是否启用"),
        new("zh-HK", "ui.text.enabled.label", "是否啟用"),

        new("en-US", "ui.text.ipv4.label", "IPv4"),
        new("ja-JP", "ui.text.ipv4.label", "IPv4"),
        new("zh-CN", "ui.text.ipv4.label", "IPv4"),
        new("zh-HK", "ui.text.ipv4.label", "IPv4"),

        new("en-US", "ui.text.hostphysicalcores.label", "Physical cores"),
        new("ja-JP", "ui.text.hostphysicalcores.label", "物理コア"),
        new("zh-CN", "ui.text.hostphysicalcores.label", "物理核心"),
        new("zh-HK", "ui.text.hostphysicalcores.label", "實體核心"),

        new("en-US", "ui.text.hostpackages.label", "CPU packages"),
        new("ja-JP", "ui.text.hostpackages.label", "CPU ソケット数"),
        new("zh-CN", "ui.text.hostpackages.label", "CPU 颗数"),
        new("zh-HK", "ui.text.hostpackages.label", "CPU 顆數"),

        new("en-US", "ui.text.hostname.label", "Hostname"),
        new("ja-JP", "ui.text.hostname.label", "ホスト名"),
        new("zh-CN", "ui.text.hostname.label", "主机名"),
        new("zh-HK", "ui.text.hostname.label", "主機名"),

        new("en-US", "ui.text.hostlogicalprocessors.label", "Logical processors"),
        new("ja-JP", "ui.text.hostlogicalprocessors.label", "論理プロセッサ"),
        new("zh-CN", "ui.text.hostlogicalprocessors.label", "逻辑处理器"),
        new("zh-HK", "ui.text.hostlogicalprocessors.label", "邏輯處理器"),

        new("en-US", "ui.text.error.error", "Error"),
        new("ja-JP", "ui.text.error.error", "エラー"),
        new("zh-CN", "ui.text.error.error", "错误"),
        new("zh-HK", "ui.text.error.error", "錯誤"),
        new("en-US", "ui.text.isdeleted.label", "Deleted"),
        new("ja-JP", "ui.text.isdeleted.label", "削除済み"),
        new("zh-CN", "ui.text.isdeleted.label", "是否删除"),
        new("zh-HK", "ui.text.isdeleted.label", "是否刪除"),

        new("en-US", "ui.text.enddate.placeholder", "End date"),
        new("ja-JP", "ui.text.enddate.placeholder", "終了日"),
        new("zh-CN", "ui.text.enddate.placeholder", "结束日期"),
        new("zh-HK", "ui.text.enddate.placeholder", "結束日期"),

        new("en-US", "ui.text.endtime.placeholder", "End time"),
        new("ja-JP", "ui.text.endtime.placeholder", "終了時刻"),
        new("zh-CN", "ui.text.endtime.placeholder", "结束时间"),
        new("zh-HK", "ui.text.endtime.placeholder", "結束時間"),

        new("en-US", "ui.text.enduser.message", "End user"),
        new("ja-JP", "ui.text.enduser.message", "エンドユーザー"),
        new("zh-CN", "ui.text.enduser.message", "终端用户"),
        new("zh-HK", "ui.text.enduser.message", "終端用戶"),

        new("en-US", "ui.text.engineering.message", "Engineering:"),
        new("ja-JP", "ui.text.engineering.message", "エンジニアリング:"),
        new("zh-CN", "ui.text.engineering.message", "工程："),
        new("zh-HK", "ui.text.engineering.message", "工程："),

        new("en-US", "ui.text.englishcode.label", "English code"),
        new("ja-JP", "ui.text.englishcode.label", "英語コード"),
        new("zh-CN", "ui.text.englishcode.label", "英文代码"),
        new("zh-HK", "ui.text.englishcode.label", "英文代碼"),

        new("en-US", "ui.text.englishcodechinesename.placeholder", "English code/Chinese name"),
        new("ja-JP", "ui.text.englishcodechinesename.placeholder", "英語コード / 中国語名"),
        new("zh-CN", "ui.text.englishcodechinesename.placeholder", "英文代码 / 中文名"),
        new("zh-HK", "ui.text.englishcodechinesename.placeholder", "英文代碼 / 中文名"),

        new("en-US", "ui.text.enter.message", "Enter"),
        new("ja-JP", "ui.text.enter.message", "入力"),
        new("zh-CN", "ui.text.enter.message", "录入"),
        new("zh-HK", "ui.text.enter.message", "錄入"),

        new("en-US", "ui.text.enterthepagenumberandpressenterorclickjump.message", "Enter the page number and press Enter or click Jump"),
        new("ja-JP", "ui.text.enterthepagenumberandpressenterorclickjump.message", "ページ番号を入力してからEnterキーを押すか、ジャンプをクリックしてください"),
        new("zh-CN", "ui.text.enterthepagenumberandpressenterorclickjump.message", "输入页码后回车或点跳转"),
        new("zh-HK", "ui.text.enterthepagenumberandpressenterorclickjump.message", "輸入頁碼後回車或點跳轉"),

        new("en-US", "ui.text.entertheunlockpasswordintheemailandpressenter.placeholder", "Enter the unlock password in the email and press Enter"),
        new("ja-JP", "ui.text.entertheunlockpasswordintheemailandpressenter.placeholder", "メールに記載されているロック解除パスワードを入力してからEnterキーを押してください"),
        new("zh-CN", "ui.text.entertheunlockpasswordintheemailandpressenter.placeholder", "输入邮件中的解锁密码后回车"),
        new("zh-HK", "ui.text.entertheunlockpasswordintheemailandpressenter.placeholder", "輸入郵件中的解鎖密碼後回車"),

        new("en-US", "ui.text.errorcode.error", "Error code"),
        new("ja-JP", "ui.text.errorcode.error", "エラーコード"),
        new("zh-CN", "ui.text.errorcode.error", "错误代码"),
        new("zh-HK", "ui.text.errorcode.error", "錯誤代碼"),

        new("en-US", "ui.text.errorcodecontainsspecialcharacterspl.invalid", "Error code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.errorcodecontainsspecialcharacterspl.invalid", "エラーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.errorcodecontainsspecialcharacterspl.invalid", "错误代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.errorcodecontainsspecialcharacterspl.invalid", "錯誤代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.errormessage.error", "Error message"),
        new("ja-JP", "ui.text.errormessage.error", "エラーメッセージ"),
        new("zh-CN", "ui.text.errormessage.error", "错误消息"),
        new("zh-HK", "ui.text.errormessage.error", "錯誤消息"),

        new("en-US", "ui.text.excel.message", "The Excel file is empty."),
        new("ja-JP", "ui.text.excel.message", "Excel ファイルが空です。"),
        new("zh-CN", "ui.text.excel.message", "Excel 文件为空。"),
        new("zh-HK", "ui.text.excel.message", "Excel 檔案為空。"),

        new("en-US", "ui.text.excelworkbook.message", "Excel workbook"),
        new("ja-JP", "ui.text.excelworkbook.message", "Excel ブック"),
        new("zh-CN", "ui.text.excelworkbook.message", "Excel 工作簿"),
        new("zh-HK", "ui.text.excelworkbook.message", "Excel 工作簿"),

        new("en-US", "ui.text.exceptioncaughtsourcesource.message", "Exception caught Source={Source}"),
        new("ja-JP", "ui.text.exceptioncaughtsourcesource.message", "例外がキャッチされました Source={Source}"),
        new("zh-CN", "ui.text.exceptioncaughtsourcesource.message", "异常已捕获 Source={Source}"),
        new("zh-HK", "ui.text.exceptioncaughtsourcesource.message", "異常已捕獲 Source={Source}"),

        new("en-US", "ui.text.exceptioninwarehousingprocessing.message", "Exception in warehousing processing"),
        new("ja-JP", "ui.text.exceptioninwarehousingprocessing.message", "入庫処理の異常"),
        new("zh-CN", "ui.text.exceptioninwarehousingprocessing.message", "入库处理异常"),
        new("zh-HK", "ui.text.exceptioninwarehousingprocessing.message", "入庫處理異常"),

        new("en-US", "ui.text.execute.message", "Execute"),
        new("ja-JP", "ui.text.execute.message", "実行"),
        new("zh-CN", "ui.text.execute.message", "执行"),
        new("zh-HK", "ui.text.execute.message", "執行"),

        new("en-US", "ui.text.executeoutboundprocessingafterselectinga.message", "Execute outbound processing after selecting a date (one day only)."),
        new("ja-JP", "ui.text.executeoutboundprocessingafterselectinga.message", "日付を選択した後、出庫処理を実行します（1日のみ）。"),
        new("zh-CN", "ui.text.executeoutboundprocessingafterselectinga.message", "选择日期后执行出库处理（仅一天）。"),
        new("zh-HK", "ui.text.executeoutboundprocessingafterselectinga.message", "選擇日期後執行出庫處理（僅一天）。"),

        new("en-US", "ui.text.executewarehousingprocessingafterselecti.message", "Execute warehousing processing after selecting a date (one day only)."),
        new("ja-JP", "ui.text.executewarehousingprocessingafterselecti.message", "日付を選択した後、入庫処理を実行します（1日のみ）。"),
        new("zh-CN", "ui.text.executewarehousingprocessingafterselecti.message", "选择日期后执行入库处理（仅一天）。"),
        new("zh-HK", "ui.text.executewarehousingprocessingafterselecti.message", "選擇日期後執行入庫處理（僅一天）。"),

        new("en-US", "ui.text.exitfailed.error", "Exit failed:"),
        new("ja-JP", "ui.text.exitfailed.error", "終了に失敗しました:"),
        new("zh-CN", "ui.text.exitfailed.error", "出库失败："),
        new("zh-HK", "ui.text.exitfailed.error", "出庫失敗："),

        new("en-US", "ui.text.exitprogram.hint", "Exit the current program"),
        new("ja-JP", "ui.text.exitprogram.hint", "現在のプログラムを終了"),
        new("zh-CN", "ui.text.exitprogram.hint", "退出当前程序"),
        new("zh-HK", "ui.text.exitprogram.hint", "退出目前程式"),

        new("en-US", "ui.text.expandedmiddlesequencenumber.message", "Expanded middle sequence number"),
        new("ja-JP", "ui.text.expandedmiddlesequencenumber.message", "展開後の中間番号"),
        new("zh-CN", "ui.text.expandedmiddlesequencenumber.message", "展开后的中间序号"),
        new("zh-HK", "ui.text.expandedmiddlesequencenumber.message", "展開後的中間序號"),

        new("en-US", "ui.text.expandedmiddlesequencenumbercontains.invalid", "Expanded middle sequence number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.expandedmiddlesequencenumbercontains.invalid", "展開後の中間番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.expandedmiddlesequencenumbercontains.invalid", "展开后的中间序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.expandedmiddlesequencenumbercontains.invalid", "展開後的中間序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.expandthedetailsfromthecurrentdaysoutbou.label", "Expand the details from the current day's outbound scan to DTASSET_SCANNER_OUT and summarize it to DTASSET_SCANNER_OUT_SUB. Only the selected day will be processed, overwriting old results for that day."),
        new("ja-JP", "ui.text.expandthedetailsfromthecurrentdaysoutbou.label", "当日のアウトバウンド スキャンの詳細を DTASSET_SCANNER_OUT に展開し、DTASSET_SCANNER_OUT_SUB に要約します。選択した日のみが処理され、その日の古い結果が上書きされます。"),
        new("zh-CN", "ui.text.expandthedetailsfromthecurrentdaysoutbou.label", "从当日出库扫描展开明细到 DTASSET_SCANNER_OUT，并汇总到 DTASSET_SCANNER_OUT_SUB。仅处理所选一天，会覆盖该日旧结果。"),
        new("zh-HK", "ui.text.expandthedetailsfromthecurrentdaysoutbou.label", "從當日出庫掃描展開明細到 DTASSET_SCANNER_OUT，並匯總到 DTASSET_SCANNER_OUT_SUB。僅處理所選一天，會覆蓋該日舊結果。"),

        new("en-US", "ui.text.expandthedetailsfromthedaysinboundscanto.label", "Expand the details from the day's inbound scan to DTASSET_SCANNER_IN and summarize it to DTASSET_SCANNER_IN_SUB. Only the selected day will be processed, overwriting old results for that day."),
        new("ja-JP", "ui.text.expandthedetailsfromthedaysinboundscanto.label", "その日の受信スキャンの詳細を DTASSET_SCANNER_IN に展開し、DTASSET_SCANNER_IN_SUB に要約します。選択した日のみが処理され、その日の古い結果が上書きされます。"),
        new("zh-CN", "ui.text.expandthedetailsfromthedaysinboundscanto.label", "从当日入库扫描展开明细到 DTASSET_SCANNER_IN，并汇总到 DTASSET_SCANNER_IN_SUB。仅处理所选一天，会覆盖该日旧结果。"),
        new("zh-HK", "ui.text.expandthedetailsfromthedaysinboundscanto.label", "從當日入庫掃描展開明細到 DTASSET_SCANNER_IN，並匯總到 DTASSET_SCANNER_IN_SUB。僅處理所選一天，會覆蓋該日舊結果。"),

        new("en-US", "ui.text.export.hint", "Export the current list"),
        new("ja-JP", "ui.text.export.hint", "現在の一覧をエクスポート"),
        new("zh-CN", "ui.text.export.hint", "导出当前列表"),
        new("zh-HK", "ui.text.export.hint", "匯出目前清單"),

        new("en-US", "ui.text.export.label", "Export"),
        new("ja-JP", "ui.text.export.label", "エクスポート"),
        new("zh-CN", "ui.text.export.label", "导出"),
        new("zh-HK", "ui.text.export.label", "匯出"),

        new("en-US", "ui.text.extfield.label", "Extra field"),
        new("ja-JP", "ui.text.extfield.label", "拡張フィールド"),
        new("zh-CN", "ui.text.extfield.label", "扩展字段"),
        new("zh-HK", "ui.text.extfield.label", "擴展欄位"),

        new("en-US", "ui.text.export2.message", "Export."),
        new("ja-JP", "ui.text.export2.message", "エクスポートします。"),
        new("zh-CN", "ui.text.export2.message", "导出。"),
        new("zh-HK", "ui.text.export2.message", "匯出。"),

        new("en-US", "ui.text.exportcanceled.message", "Export canceled"),
        new("ja-JP", "ui.text.exportcanceled.message", "エクスポートがキャンセルされました"),
        new("zh-CN", "ui.text.exportcanceled.message", "已取消导出"),
        new("zh-HK", "ui.text.exportcanceled.message", "已取消匯出"),

        new("en-US", "ui.text.exportcanceled2.message", "Export canceled."),
        new("ja-JP", "ui.text.exportcanceled2.message", "エクスポートがキャンセルされました。"),
        new("zh-CN", "ui.text.exportcanceled2.message", "已取消导出。"),
        new("zh-HK", "ui.text.exportcanceled2.message", "已取消匯出。"),

        new("en-US", "ui.text.exportcanceledlabel.message", "Export canceled {label}."),
        new("ja-JP", "ui.text.exportcanceledlabel.message", "{label}のエクスポートがキャンセルされました。"),
        new("zh-CN", "ui.text.exportcanceledlabel.message", "已取消导出{label}。"),
        new("zh-HK", "ui.text.exportcanceledlabel.message", "已取消匯出{label}。"),

        new("en-US", "ui.text.exportcanceledculture.success", "Export canceledCulture。"),
        new("ja-JP", "ui.text.exportcanceledculture.success", "言語のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledculture.success", "已取消导出语言。"),
        new("zh-HK", "ui.text.exportcanceledculture.success", "已取消匯出語言。"),

        new("en-US", "ui.text.exportcanceledtranslation.success", "Export canceledTranslation。"),
        new("ja-JP", "ui.text.exportcanceledtranslation.success", "翻訳のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledtranslation.success", "已取消导出翻译。"),
        new("zh-HK", "ui.text.exportcanceledtranslation.success", "已取消匯出翻譯。"),

        new("en-US", "ui.text.exportdialogshowsfailedtitle.error", "Export dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.exportdialogshowsfailedtitle.error", "エクスポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.exportdialogshowsfailedtitle.error", "导出对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.exportdialogshowsfailedtitle.error", "匯出對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.exportfailed.error", "Export failed"),
        new("ja-JP", "ui.text.exportfailed.error", "エクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportfailed.error", "导出失败"),
        new("zh-HK", "ui.text.exportfailed.error", "匯出失敗"),

        new("en-US", "ui.text.exportfailed2.error", "Export failed:"),
        new("ja-JP", "ui.text.exportfailed2.error", "エクスポートに失敗しました:"),
        new("zh-CN", "ui.text.exportfailed2.error", "导出失败："),
        new("zh-HK", "ui.text.exportfailed2.error", "匯出失敗："),

        new("en-US", "ui.text.exportculturefailed.error", "ExportCulturefailed"),
        new("ja-JP", "ui.text.exportculturefailed.error", "言語のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportculturefailed.error", "导出语言失败"),
        new("zh-HK", "ui.text.exportculturefailed.error", "匯出語言失敗"),

        new("en-US", "ui.text.exportresults.message", "Export results"),
        new("ja-JP", "ui.text.exportresults.message", "結果のエクスポート"),
        new("zh-CN", "ui.text.exportresults.message", "导出结果"),
        new("zh-HK", "ui.text.exportresults.message", "匯出結果"),

        new("en-US", "ui.text.exportsuccessful.success", "Export successful:"),
        new("ja-JP", "ui.text.exportsuccessful.success", "エクスポートが成功しました:"),
        new("zh-CN", "ui.text.exportsuccessful.success", "导出成功："),
        new("zh-HK", "ui.text.exportsuccessful.success", "匯出成功："),

        new("en-US", "ui.text.exporttranslationfailed.error", "ExportTranslationfailed"),
        new("ja-JP", "ui.text.exporttranslationfailed.error", "翻訳のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exporttranslationfailed.error", "导出翻译失败"),
        new("zh-HK", "ui.text.exporttranslationfailed.error", "匯出翻譯失敗"),

        new("en-US", "ui.text.extendedcharacter.message", "Extended character 1"),
        new("ja-JP", "ui.text.extendedcharacter.message", "拡張文字1"),
        new("zh-CN", "ui.text.extendedcharacter.message", "扩展字符1"),
        new("zh-HK", "ui.text.extendedcharacter.message", "擴展字元1"),

        new("en-US", "ui.text.extendedcharacter1containsspecialcha.invalid", "Extended character 1 contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extendedcharacter1containsspecialcha.invalid", "拡張文字1に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extendedcharacter1containsspecialcha.invalid", "扩展字符1包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extendedcharacter1containsspecialcha.invalid", "擴展字元1包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.extendedcharacter2.message", "Extended character 2"),
        new("ja-JP", "ui.text.extendedcharacter2.message", "拡張文字2"),
        new("zh-CN", "ui.text.extendedcharacter2.message", "扩展字符2"),
        new("zh-HK", "ui.text.extendedcharacter2.message", "擴展字元2"),

        new("en-US", "ui.text.extendedcharacter2containsspecialcha.invalid", "Extended character 2 contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extendedcharacter2containsspecialcha.invalid", "拡張文字2に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extendedcharacter2containsspecialcha.invalid", "扩展字符2包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extendedcharacter2containsspecialcha.invalid", "擴展字元2包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.extendedcharacter3.message", "Extended character 3"),
        new("ja-JP", "ui.text.extendedcharacter3.message", "拡張文字3"),
        new("zh-CN", "ui.text.extendedcharacter3.message", "扩展字符3"),
        new("zh-HK", "ui.text.extendedcharacter3.message", "擴展字元3"),

        new("en-US", "ui.text.extendedcharacter3containsspecialcha.invalid", "Extended character 3 contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extendedcharacter3containsspecialcha.invalid", "拡張文字3に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extendedcharacter3containsspecialcha.invalid", "扩展字符3包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extendedcharacter3containsspecialcha.invalid", "擴展字元3包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.extendedcharacter4.message", "Extended character 4"),
        new("ja-JP", "ui.text.extendedcharacter4.message", "拡張文字4"),
        new("zh-CN", "ui.text.extendedcharacter4.message", "扩展字符4"),
        new("zh-HK", "ui.text.extendedcharacter4.message", "擴展字元4"),

        new("en-US", "ui.text.extendedcharacter4containsspecialcha.invalid", "Extended character 4 contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extendedcharacter4containsspecialcha.invalid", "拡張文字4に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extendedcharacter4containsspecialcha.invalid", "扩展字符4包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extendedcharacter4containsspecialcha.invalid", "擴展字元4包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.extendedinteger.message", "Extended integer 1"),
        new("ja-JP", "ui.text.extendedinteger.message", "拡張整数1"),
        new("zh-CN", "ui.text.extendedinteger.message", "扩展整数1"),
        new("zh-HK", "ui.text.extendedinteger.message", "擴展整數1"),

        new("en-US", "ui.text.extendedinteger2.message", "Extended integer 2"),
        new("ja-JP", "ui.text.extendedinteger2.message", "拡張整数2"),
        new("zh-CN", "ui.text.extendedinteger2.message", "扩展整数2"),
        new("zh-HK", "ui.text.extendedinteger2.message", "擴展整數2"),

        new("en-US", "ui.text.extendedinteger3.message", "Extended integer 3"),
        new("ja-JP", "ui.text.extendedinteger3.message", "拡張整数3"),
        new("zh-CN", "ui.text.extendedinteger3.message", "扩展整数3"),
        new("zh-HK", "ui.text.extendedinteger3.message", "擴展整數3"),

        new("en-US", "ui.text.extendedinteger4.message", "Extended integer 4"),
        new("ja-JP", "ui.text.extendedinteger4.message", "拡張整数4"),
        new("zh-CN", "ui.text.extendedinteger4.message", "扩展整数4"),
        new("zh-HK", "ui.text.extendedinteger4.message", "擴展整數4"),

        new("en-US", "ui.text.failed.error", "Failed"),
        new("ja-JP", "ui.text.failed.error", "失敗"),
        new("zh-CN", "ui.text.failed.error", "失败"),
        new("zh-HK", "ui.text.failed.error", "失敗"),

        new("en-US", "ui.text.failedtoaddcharacter.error", "Failed to add character"),
        new("ja-JP", "ui.text.failedtoaddcharacter.error", "ロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddcharacter.error", "新增角色失败"),
        new("zh-HK", "ui.text.failedtoaddcharacter.error", "新增角色失敗"),

        new("en-US", "ui.text.failedtoaddpermission.error", "Failed to Add Menu"),
        new("ja-JP", "ui.text.failedtoaddpermission.error", "システムメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddpermission.error", "新增系统菜单失败"),
        new("zh-HK", "ui.text.failedtoaddpermission.error", "新增系統選單失敗"),

        new("en-US", "ui.text.failedtoaddroleperms.error", "Failed to add Role Menuss"),
        new("ja-JP", "ui.text.failedtoaddroleperms.error", "ロールメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddroleperms.error", "新增角色菜单失败"),
        new("zh-HK", "ui.text.failedtoaddroleperms.error", "新增角色選單失敗"),

        new("en-US", "ui.text.failedtoadduser.error", "Failed to add user"),
        new("ja-JP", "ui.text.failedtoadduser.error", "ユーザーの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduser.error", "新增用户失败"),
        new("zh-HK", "ui.text.failedtoadduser.error", "新增用戶失敗"),

        new("en-US", "ui.text.failedtoadduserrole.error", "Failed to Add user Roles"),
        new("ja-JP", "ui.text.failedtoadduserrole.error", "ユーザーロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduserrole.error", "新增角色用户失败"),
        new("zh-HK", "ui.text.failedtoadduserrole.error", "新增角色用戶失敗"),

        new("en-US", "ui.text.failedtoapplythemethemetheme.error", "Failed to apply theme Theme={Theme}"),
        new("ja-JP", "ui.text.failedtoapplythemethemetheme.error", "テーマの適用に失敗しました Theme={Theme}"),
        new("zh-CN", "ui.text.failedtoapplythemethemetheme.error", "套用主题失败 Theme={Theme}"),
        new("zh-HK", "ui.text.failedtoapplythemethemetheme.error", "套用主題失敗 Theme={Theme}"),

        new("en-US", "ui.text.failedtoapplythemetohelppagemodemode.error", "Failed to apply theme to help page Mode={Mode}"),
        new("ja-JP", "ui.text.failedtoapplythemetohelppagemodemode.error", "テーマをヘルプ ページに適用できませんでした Mode={Mode}"),
        new("zh-CN", "ui.text.failedtoapplythemetohelppagemodemode.error", "帮助页套用主题失败 Mode={Mode}"),
        new("zh-HK", "ui.text.failedtoapplythemetohelppagemodemode.error", "幫助頁套用主題失敗 Mode={Mode}"),

        new("en-US", "ui.text.failedtoassignperms.error", "Failed to assign system menus"),
        new("ja-JP", "ui.text.failedtoassignperms.error", "システムメニューの割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignperms.error", "分配系统菜单失败"),
        new("zh-HK", "ui.text.failedtoassignperms.error", "分配系統選單失敗"),

        new("en-US", "ui.text.failedtoassignrole.error", "Failed to assign role"),
        new("ja-JP", "ui.text.failedtoassignrole.error", "役割の割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignrole.error", "分配角色失败"),
        new("zh-HK", "ui.text.failedtoassignrole.error", "分配角色失敗"),

        new("en-US", "ui.text.failedtoassignroleperms.error", "Failed to assign Role Menuss"),
        new("ja-JP", "ui.text.failedtoassignroleperms.error", "ロールメニューの割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignroleperms.error", "分配角色菜单失败"),
        new("zh-HK", "ui.text.failedtoassignroleperms.error", "分配角色選單失敗"),

        new("en-US", "ui.text.failedtoassignuser.error", "Failed to assign user"),
        new("ja-JP", "ui.text.failedtoassignuser.error", "ユーザー割当に失敗しました"),
        new("zh-CN", "ui.text.failedtoassignuser.error", "分配用户失败"),
        new("zh-HK", "ui.text.failedtoassignuser.error", "分配用戶失敗"),

        new("en-US", "ui.text.failedtodeletedestination.error", "Failed to delete transportation method:"),
        new("ja-JP", "ui.text.failedtodeletedestination.error", "輸送手段の削除に失敗しました："),
        new("zh-CN", "ui.text.failedtodeletedestination.error", "删除运输方式失败："),
        new("zh-HK", "ui.text.failedtodeletedestination.error", "刪除運輸方式失敗："),

        new("en-US", "ui.text.failedtodeletedestinationcodecode.error", "Failed to delete transportation method Code={Code}"),
        new("ja-JP", "ui.text.failedtodeletedestinationcodecode.error", "輸送手段の削除に失敗しました Code={Code}"),
        new("zh-CN", "ui.text.failedtodeletedestinationcodecode.error", "删除运输方式失败 Code={Code}"),
        new("zh-HK", "ui.text.failedtodeletedestinationcodecode.error", "刪除運輸方式失敗 Code={Code}"),

        new("en-US", "ui.text.failedtodeletematerial.error", "Failed to delete material:"),
        new("ja-JP", "ui.text.failedtodeletematerial.error", "部品の削除に失敗しました："),
        new("zh-CN", "ui.text.failedtodeletematerial.error", "删除物料失败："),
        new("zh-HK", "ui.text.failedtodeletematerial.error", "刪除物料失敗："),

        new("en-US", "ui.text.failedtodeletematerialpartnopartno.error", "Failed to delete material PartNo={PartNo}"),
        new("ja-JP", "ui.text.failedtodeletematerialpartnopartno.error", "部品の削除に失敗しました PartNo={PartNo}"),
        new("zh-CN", "ui.text.failedtodeletematerialpartnopartno.error", "删除物料失败 PartNo={PartNo}"),
        new("zh-HK", "ui.text.failedtodeletematerialpartnopartno.error", "刪除物料失敗 PartNo={PartNo}"),

        new("en-US", "ui.text.failedtodeletemodel.error", "Failed to delete shipping destination:"),
        new("ja-JP", "ui.text.failedtodeletemodel.error", "仕向の削除に失敗しました："),
        new("zh-CN", "ui.text.failedtodeletemodel.error", "删除仕向失败："),
        new("zh-HK", "ui.text.failedtodeletemodel.error", "刪除仕向失敗："),

        new("en-US", "ui.text.failedtodeletemodeloriginorigin.error", "Failed to delete shipping destination Origin={Origin}"),
        new("ja-JP", "ui.text.failedtodeletemodeloriginorigin.error", "仕向の削除に失敗しました Origin={Origin}"),
        new("zh-CN", "ui.text.failedtodeletemodeloriginorigin.error", "删除仕向失败 Origin={Origin}"),
        new("zh-HK", "ui.text.failedtodeletemodeloriginorigin.error", "刪除仕向失敗 Origin={Origin}"),

        new("en-US", "ui.text.failedtodeletepermission.error", "Failed to delete system menu"),
        new("ja-JP", "ui.text.failedtodeletepermission.error", "システムメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeletepermission.error", "删除系统菜单失败"),
        new("zh-HK", "ui.text.failedtodeletepermission.error", "刪除系統選單失敗"),

        new("en-US", "ui.text.failedtodeleterole.error", "Failed to delete role"),
        new("ja-JP", "ui.text.failedtodeleterole.error", "ロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleterole.error", "删除角色失败"),
        new("zh-HK", "ui.text.failedtodeleterole.error", "刪除角色失敗"),

        new("en-US", "ui.text.failedtodeleteroleperms.error", "Failed to delete Role Menuss"),
        new("ja-JP", "ui.text.failedtodeleteroleperms.error", "ロールメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteroleperms.error", "删除角色菜单失败"),
        new("zh-HK", "ui.text.failedtodeleteroleperms.error", "刪除角色選單失敗"),

        new("en-US", "ui.text.failedtodeleteuser.error", "Failed to delete user"),
        new("ja-JP", "ui.text.failedtodeleteuser.error", "ユーザーの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuser.error", "删除用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuser.error", "刪除用戶失敗"),

        new("en-US", "ui.text.failedtodeleteuserrole.error", "Failed to delete User Roles"),
        new("ja-JP", "ui.text.failedtodeleteuserrole.error", "ユーザーロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuserrole.error", "删除角色用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuserrole.error", "刪除角色用戶失敗"),

        new("en-US", "ui.text.failedtoexportmasterdata.error", "Failed to export master data"),
        new("ja-JP", "ui.text.failedtoexportmasterdata.error", "マスターデータのエクスポートに失敗しました"),
        new("zh-CN", "ui.text.failedtoexportmasterdata.error", "出库主数据失败"),
        new("zh-HK", "ui.text.failedtoexportmasterdata.error", "出庫主資料失敗"),

        new("en-US", "ui.text.failedtoloadhelppathpath.error", "Failed to load help Path={Path}"),
        new("ja-JP", "ui.text.failedtoloadhelppathpath.error", "ヘルプの読み込みに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoloadhelppathpath.error", "加载帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoloadhelppathpath.error", "載入幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoloadmasterdata.error", "Failed to load master data:"),
        new("ja-JP", "ui.text.failedtoloadmasterdata.error", "マスターデータの読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadmasterdata.error", "加载主数据失败："),
        new("zh-HK", "ui.text.failedtoloadmasterdata.error", "載入主資料失敗："),

        new("en-US", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "Failed to load multiple cultures after logging in"),
        new("ja-JP", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "ログイン後に複数の言語をロードできませんでした"),
        new("zh-CN", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "登录后加载多语言失败"),
        new("zh-HK", "ui.text.failedtoloadmultipleculturesafterloggingin.error", "登入後載入多語言失敗"),

        new("en-US", "ui.text.failedtoloadperms.error", "Failed to load system menus:"),
        new("ja-JP", "ui.text.failedtoloadperms.error", "システムメニューの読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadperms.error", "加载系统菜单失败："),
        new("zh-HK", "ui.text.failedtoloadperms.error", "載入系統選單失敗："),

        new("en-US", "ui.text.failedtoopenhelp.error", "Failed to open help:"),
        new("ja-JP", "ui.text.failedtoopenhelp.error", "ヘルプを開けませんでした:"),
        new("zh-CN", "ui.text.failedtoopenhelp.error", "打开帮助失败："),
        new("zh-HK", "ui.text.failedtoopenhelp.error", "開啟幫助失敗："),

        new("en-US", "ui.text.failedtoopenhelppathpath.error", "Failed to open help Path={Path}"),
        new("ja-JP", "ui.text.failedtoopenhelppathpath.error", "ヘルプ パス={Path}を開けませんでした"),
        new("zh-CN", "ui.text.failedtoopenhelppathpath.error", "打开帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoopenhelppathpath.error", "開啟幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "Failed to read email recipient Path={Path} XPath={XPath}"),
        new("ja-JP", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "電子メール受信者の読み取りに失敗しました Path={Path} XPath={XPath}"),
        new("zh-CN", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "读取邮件收件人失败 Path={Path} XPath={XPath}"),
        new("zh-HK", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "讀取郵件收件人失敗 Path={Path} XPath={XPath}"),

        new("en-US", "ui.text.failedtoreadculturepathpath.error", "Failed to read culture Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadculturepathpath.error", "言語の読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadculturepathpath.error", "读取语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadculturepathpath.error", "讀取語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadtopicpathpath.error", "Failed to read topic Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadtopicpathpath.error", "テーマの読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadtopicpathpath.error", "读取主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadtopicpathpath.error", "讀取主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "Failed to read XML Path={Path} Node={Node} Attr={Attr}"),
        new("ja-JP", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "XML パス={Path} ノード={Node} 属性={Attr} の読み取りに失敗しました"),
        new("zh-CN", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "读取 XML 失败 Path={Path} Node={Node} Attr={Attr}"),
        new("zh-HK", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "讀取 XML 失敗 Path={Path} Node={Node} Attr={Attr}"),

        new("en-US", "ui.text.failedtosavecharacter.error", "Failed to save character"),
        new("ja-JP", "ui.text.failedtosavecharacter.error", "キャラクターの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavecharacter.error", "保存角色失败"),
        new("zh-HK", "ui.text.failedtosavecharacter.error", "儲存角色失敗"),

        new("en-US", "ui.text.failedtosavedestination.error", "Failed to save transportation method:"),
        new("ja-JP", "ui.text.failedtosavedestination.error", "輸送手段を保存できませんでした:"),
        new("zh-CN", "ui.text.failedtosavedestination.error", "保存运输方式失败："),
        new("zh-HK", "ui.text.failedtosavedestination.error", "儲存運輸方式失敗："),

        new("en-US", "ui.text.failedtosavedestination2.error", "Failed to save transportation method"),
        new("ja-JP", "ui.text.failedtosavedestination2.error", "輸送手段の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavedestination2.error", "运输方式保存失败"),
        new("zh-HK", "ui.text.failedtosavedestination2.error", "運輸方式儲存失敗"),

        new("en-US", "ui.text.failedtosavedestinationcodecode.error", "Failed to save transportation method Code={Code}"),
        new("ja-JP", "ui.text.failedtosavedestinationcodecode.error", "輸送手段コード={Code}の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavedestinationcodecode.error", "保存运输方式失败 Code={Code}"),
        new("zh-HK", "ui.text.failedtosavedestinationcodecode.error", "儲存運輸方式失敗 Code={Code}"),

        new("en-US", "ui.text.failedtosaveculturepathpath.error", "Failed to save culture Path={Path}"),
        new("ja-JP", "ui.text.failedtosaveculturepathpath.error", "言語パス={Path}の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveculturepathpath.error", "保存语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosaveculturepathpath.error", "儲存語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosavematerial.error", "Failed to save material:"),
        new("ja-JP", "ui.text.failedtosavematerial.error", "マテリアルの保存に失敗しました:"),
        new("zh-CN", "ui.text.failedtosavematerial.error", "保存物料失败："),
        new("zh-HK", "ui.text.failedtosavematerial.error", "儲存物料失敗："),

        new("en-US", "ui.text.failedtosavematerialpartnopartno.error", "Failed to save material PartNo={PartNo}"),
        new("ja-JP", "ui.text.failedtosavematerialpartnopartno.error", "素材PartNo={PartNo}の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavematerialpartnopartno.error", "保存物料失败 PartNo={PartNo}"),
        new("zh-HK", "ui.text.failedtosavematerialpartnopartno.error", "儲存物料失敗 PartNo={PartNo}"),

        new("en-US", "ui.text.failedtosavemodel.error", "Failed to save shipping destination:"),
        new("ja-JP", "ui.text.failedtosavemodel.error", "仕向の保存に失敗しました:"),
        new("zh-CN", "ui.text.failedtosavemodel.error", "保存仕向失败："),
        new("zh-HK", "ui.text.failedtosavemodel.error", "儲存仕向失敗："),

        new("en-US", "ui.text.failedtosavemodeloriginorigin.error", "Failed to save shipping destination Origin={Origin}"),
        new("ja-JP", "ui.text.failedtosavemodeloriginorigin.error", "仕向の保存に失敗しました Origin={Origin}"),
        new("zh-CN", "ui.text.failedtosavemodeloriginorigin.error", "保存仕向失败 Origin={Origin}"),
        new("zh-HK", "ui.text.failedtosavemodeloriginorigin.error", "儲存仕向失敗 Origin={Origin}"),

        new("en-US", "ui.text.failedtosaveperms.error", "Failed to save system menus"),
        new("ja-JP", "ui.text.failedtosaveperms.error", "システムメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosaveperms.error", "保存系统菜单失败"),
        new("zh-HK", "ui.text.failedtosaveperms.error", "儲存系統選單失敗"),

        new("en-US", "ui.text.failedtosaveroleperms.error", "Failed to save Role Menuss"),
        new("ja-JP", "ui.text.failedtosaveroleperms.error", "ロールメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosaveroleperms.error", "保存角色菜单失败"),
        new("zh-HK", "ui.text.failedtosaveroleperms.error", "儲存角色選單失敗"),

        new("en-US", "ui.text.failedtosavetopicpathpath.error", "Failed to save topic Path={Path}"),
        new("ja-JP", "ui.text.failedtosavetopicpathpath.error", "トピックのパス={Path}を保存できませんでした"),
        new("zh-CN", "ui.text.failedtosavetopicpathpath.error", "保存主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosavetopicpathpath.error", "儲存主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosaveuser.error", "Failed to save user"),
        new("ja-JP", "ui.text.failedtosaveuser.error", "ユーザーの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuser.error", "保存用户失败"),
        new("zh-HK", "ui.text.failedtosaveuser.error", "儲存用戶失敗"),

        new("en-US", "ui.text.failedtosaveuserrole.error", "Failed to save User Roles"),
        new("ja-JP", "ui.text.failedtosaveuserrole.error", "ユーザー役割の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuserrole.error", "保存角色用户失败"),
        new("zh-HK", "ui.text.failedtosaveuserrole.error", "儲存角色用戶失敗"),

        new("en-US", "ui.text.failedtoswitchculturecodecode.error", "Failed to switch culture Code={Code}"),
        new("ja-JP", "ui.text.failedtoswitchculturecodecode.error", "言語の切り替えに失敗しました Code={Code}"),
        new("zh-CN", "ui.text.failedtoswitchculturecodecode.error", "切换语言失败 Code={Code}"),
        new("zh-HK", "ui.text.failedtoswitchculturecodecode.error", "切換語言失敗 Code={Code}"),

        new("en-US", "ui.text.failure.error", "Failure:"),
        new("ja-JP", "ui.text.failure.error", "失敗："),
        new("zh-CN", "ui.text.failure.error", "失败："),
        new("zh-HK", "ui.text.failure.error", "失敗："),

        new("en-US", "ui.text.failureheadermustbe.error", "Failure: header must be"),
        new("ja-JP", "ui.text.failureheadermustbe.error", "失敗：ヘッダーは次のとおりでなければなりません："),
        new("zh-CN", "ui.text.failureheadermustbe.error", "失败：表头必须是 "),
        new("zh-HK", "ui.text.failureheadermustbe.error", "失敗：表頭必須是 "),

        new("en-US", "ui.text.failurenodatarows.error", "Failure: No data rows."),
        new("ja-JP", "ui.text.failurenodatarows.error", "失敗：データ行がありません。"),
        new("zh-CN", "ui.text.failurenodatarows.error", "失败：没有数据行。"),
        new("zh-HK", "ui.text.failurenodatarows.error", "失敗：沒有資料行。"),

        new("en-US", "ui.text.fielddialogdisplayfailedtitle.error", "Field dialog display failed: {Title}"),
        new("ja-JP", "ui.text.fielddialogdisplayfailedtitle.error", "フィールドダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.fielddialogdisplayfailedtitle.error", "字段对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.fielddialogdisplayfailedtitle.error", "字段對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName} contains illegal characters (; ' \" and control characters are prohibited)."),
        new("ja-JP", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName} には不正な文字が含まれています (; ' \" および制御文字は禁止されています)。"),
        new("zh-CN", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName}含非法字符（禁止 ; ' \" 与控制符）。"),
        new("zh-HK", "ui.text.containsillegalcharactersandcontrolchara.message", "{fieldName}含非法字元（禁止 ; ' \" 與控制符）。"),

        new("en-US", "ui.text.fieldcontainssqldsnippet.error", "{field} contains a disallowed database statement fragment: {snippet} ({codes}). Context: {context}"),
        new("ja-JP", "ui.text.fieldcontainssqldsnippet.error", "{field}に許可されていないデータベース文の断片が含まれています：{snippet}（{codes}）。前後：{context}"),
        new("zh-CN", "ui.text.fieldcontainssqldsnippet.error", "{field}包含不允许的数据库语句片段：{snippet}（{codes}）。上下文：{context}"),
        new("zh-HK", "ui.text.fieldcontainssqldsnippet.error", "{field}包含不允許的資料庫語句片段：{snippet}（{codes}）。上下文：{context}"),

        new("en-US", "ui.text.filedoesnotexist.message", "File does not exist."),
        new("ja-JP", "ui.text.filedoesnotexist.message", "ファイルが存在しません。"),
        new("zh-CN", "ui.text.filedoesnotexist.message", "文件不存在。"),
        new("zh-HK", "ui.text.filedoesnotexist.message", "檔案不存在。"),

        new("en-US", "ui.text.filesystem.label", "File system"),
        new("ja-JP", "ui.text.filesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.filesystem.label", "文件系统"),
        new("zh-HK", "ui.text.filesystem.label", "檔案系統"),

        new("en-US", "ui.text.filter.message", "Filter"),
        new("ja-JP", "ui.text.filter.message", "絞り込み"),
        new("zh-CN", "ui.text.filter.message", "筛选"),
        new("zh-HK", "ui.text.filter.message", "篩選"),

        new("en-US", "ui.text.firstpage.hint", "Go to the first page"),
        new("ja-JP", "ui.text.firstpage.hint", "最初のページへ移動"),
        new("zh-CN", "ui.text.firstpage.hint", "转到第一页"),
        new("zh-HK", "ui.text.firstpage.hint", "轉到第一頁"),

        new("en-US", "ui.text.format.invalid", "Is not in the correct format."),
        new("ja-JP", "ui.text.format.invalid", "の形式が正しくありません。"),
        new("zh-CN", "ui.text.format.invalid", "格式不正确。"),
        new("zh-HK", "ui.text.format.invalid", "格式不正確。"),

        new("en-US", "ui.text.freecapacity.label", "Free"),
        new("ja-JP", "ui.text.freecapacity.label", "空き"),
        new("zh-CN", "ui.text.freecapacity.label", "可用"),
        new("zh-HK", "ui.text.freecapacity.label", "可用"),

        new("en-US", "ui.text.gotopage.label", "Go to"),
        new("ja-JP", "ui.text.gotopage.label", "移動"),
        new("zh-CN", "ui.text.gotopage.label", "前往"),
        new("zh-HK", "ui.text.gotopage.label", "前往"),

        new("en-US", "ui.text.gpuinfo.label", "Graphics information"),
        new("ja-JP", "ui.text.gpuinfo.label", "グラフィックス情報"),
        new("zh-CN", "ui.text.gpuinfo.label", "显卡信息"),
        new("zh-HK", "ui.text.gpuinfo.label", "顯卡資訊"),

        new("en-US", "ui.text.grantrecords.fragment", " Role Menus records."),
        new("ja-JP", "ui.text.grantrecords.fragment", " 件のロールメニュー。"),
        new("zh-CN", "ui.text.grantrecords.fragment", " 条角色菜单。"),
        new("zh-HK", "ui.text.grantrecords.fragment", " 條角色選單。"),

        new("en-US", "ui.text.grantrecordsirreversible.fragment", " Role Menus records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.grantrecordsirreversible.fragment", " 件のロールメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.grantrecordsirreversible.fragment", " 条角色菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.grantrecordsirreversible.fragment", " 條角色選單？刪除後不可恢復。"),

        new("en-US", "ui.text.guestuser.message", "Guest user"),
        new("ja-JP", "ui.text.guestuser.message", "ゲストユーザー"),
        new("zh-CN", "ui.text.guestuser.message", "来宾用户"),
        new("zh-HK", "ui.text.guestuser.message", "來賓用戶"),

        new("en-US", "ui.text.help.hint", "View help"),
        new("ja-JP", "ui.text.help.hint", "ヘルプを表示"),
        new("zh-CN", "ui.text.help.hint", "查看系统帮助"),
        new("zh-HK", "ui.text.help.hint", "查看系統幫助"),

        new("en-US", "ui.text.help.menu", "Help"),
        new("ja-JP", "ui.text.help.menu", "ヘルプ"),
        new("zh-CN", "ui.text.help.menu", "系统帮助"),
        new("zh-HK", "ui.text.help.menu", "系統幫助"),

        new("en-US", "ui.text.help.title", "Help"),
        new("ja-JP", "ui.text.help.title", "ヘルプ"),
        new("zh-CN", "ui.text.help.title", "帮助"),
        new("zh-HK", "ui.text.help.title", "幫助"),

        new("en-US", "ui.text.helpfilenotfound.message", "Help file not found:"),
        new("ja-JP", "ui.text.helpfilenotfound.message", "ヘルプファイルが見つかりません："),
        new("zh-CN", "ui.text.helpfilenotfound.message", "未找到帮助文件："),
        new("zh-HK", "ui.text.helpfilenotfound.message", "未找到幫助檔案："),

        new("en-US", "ui.text.helptaktbrandproductname.message", "Help — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.helptaktbrandproductname.message", "ヘルプ — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.helptaktbrandproductname.message", "帮助 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.helptaktbrandproductname.message", "幫助 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.home.hint", "Open home"),
        new("ja-JP", "ui.text.home.hint", "ホームを開く"),
        new("zh-CN", "ui.text.home.hint", "打开主页"),
        new("zh-HK", "ui.text.home.hint", "開啟主頁"),

        new("en-US", "ui.text.home.menu", "Home"),
        new("ja-JP", "ui.text.home.menu", "ホーム"),
        new("zh-CN", "ui.text.home.menu", "主页"),
        new("zh-HK", "ui.text.home.menu", "主頁"),

        new("en-US", "ui.text.homeauth.message", "Manage system users, system roles, and system menus."),
        new("ja-JP", "ui.text.homeauth.message", "システムユーザー、システムロール、システムメニューを管理します。"),
        new("zh-CN", "ui.text.homeauth.message", "管理系统用户、系统角色与系统菜单"),
        new("zh-HK", "ui.text.homeauth.message", "管理系統用戶、系統角色與系統選單"),

        new("en-US", "ui.text.homelocalization.message", "Maintain cultures and UI translations."),
        new("ja-JP", "ui.text.homelocalization.message", "言語と画面の翻訳を管理します。"),
        new("zh-CN", "ui.text.homelocalization.message", "维护语言与界面翻译"),
        new("zh-HK", "ui.text.homelocalization.message", "維護語言與界面翻譯"),

        new("en-US", "ui.text.homelog.message", "View sign-in and operation logs."),
        new("ja-JP", "ui.text.homelog.message", "ログインと操作のログを確認します。"),
        new("zh-CN", "ui.text.homelog.message", "查看登录与操作日志"),
        new("zh-HK", "ui.text.homelog.message", "查看登入與操作日誌"),

        new("en-US", "ui.text.homemanual.message", "Read the user manual."),
        new("ja-JP", "ui.text.homemanual.message", "ユーザーマニュアルを確認します。"),
        new("zh-CN", "ui.text.homemanual.message", "查看系统使用手册"),
        new("zh-HK", "ui.text.homemanual.message", "查看系統使用手冊"),

        new("en-US", "ui.text.homemaster.message", "Maintain the master data used for scanning."),
        new("ja-JP", "ui.text.homemaster.message", "スキャンに使う基本データを管理します。"),
        new("zh-CN", "ui.text.homemaster.message", "维护扫描所需的基础资料"),
        new("zh-HK", "ui.text.homemaster.message", "維護掃描所需的基礎資料"),

        new("en-US", "ui.text.homescanin.message", "Scan product serial numbers and record warehousing."),
        new("ja-JP", "ui.text.homescanin.message", "製品シリアルをスキャンして入庫を登録します。"),
        new("zh-CN", "ui.text.homescanin.message", "扫描产品序号，登记入库"),
        new("zh-HK", "ui.text.homescanin.message", "掃描產品序號，登記入庫"),

        new("en-US", "ui.text.homescanout.message", "Scan product serial numbers and record shipping."),
        new("ja-JP", "ui.text.homescanout.message", "製品シリアルをスキャンして出庫を登録します。"),
        new("zh-CN", "ui.text.homescanout.message", "扫描产品序号，登记出库"),
        new("zh-HK", "ui.text.homescanout.message", "掃描產品序號，登記出庫"),

        new("en-US", "ui.text.hostaccount.label", "User accounts"),
        new("ja-JP", "ui.text.hostaccount.label", "ユーザーアカウント"),
        new("zh-CN", "ui.text.hostaccount.label", "用户账户"),
        new("zh-HK", "ui.text.hostaccount.label", "用戶賬戶"),

        new("en-US", "ui.text.hostaccountname.label", "Account"),
        new("ja-JP", "ui.text.hostaccountname.label", "アカウント"),
        new("zh-CN", "ui.text.hostaccountname.label", "账户"),
        new("zh-HK", "ui.text.hostaccountname.label", "賬戶"),

        new("en-US", "ui.text.hostactivated.label", "Activated"),
        new("ja-JP", "ui.text.hostactivated.label", "有効化済み"),
        new("zh-CN", "ui.text.hostactivated.label", "已激活"),
        new("zh-HK", "ui.text.hostactivated.label", "已激活"),

        new("en-US", "ui.text.hostaddresswidth.label", "Address width"),
        new("ja-JP", "ui.text.hostaddresswidth.label", "アドレス幅"),
        new("zh-CN", "ui.text.hostaddresswidth.label", "地址宽度"),
        new("zh-HK", "ui.text.hostaddresswidth.label", "地址寬度"),

        new("en-US", "ui.text.hostasset.label", "Asset tag"),
        new("ja-JP", "ui.text.hostasset.label", "資産タグ"),
        new("zh-CN", "ui.text.hostasset.label", "资产标签"),
        new("zh-HK", "ui.text.hostasset.label", "資產標簽"),

        new("en-US", "ui.text.hostbattery.label", "Battery"),
        new("ja-JP", "ui.text.hostbattery.label", "バッテリー"),
        new("zh-CN", "ui.text.hostbattery.label", "电池"),
        new("zh-HK", "ui.text.hostbattery.label", "電池"),

        new("en-US", "ui.text.hostbatterystatus.label", "Battery status"),
        new("ja-JP", "ui.text.hostbatterystatus.label", "バッテリー状態"),
        new("zh-CN", "ui.text.hostbatterystatus.label", "电池状态"),
        new("zh-HK", "ui.text.hostbatterystatus.label", "電池狀態"),

        new("en-US", "ui.text.hostbiosmanufacturer.label", "BIOS manufacturer"),
        new("ja-JP", "ui.text.hostbiosmanufacturer.label", "BIOS メーカー"),
        new("zh-CN", "ui.text.hostbiosmanufacturer.label", "BIOS 制造商"),
        new("zh-HK", "ui.text.hostbiosmanufacturer.label", "BIOS 製造商"),

        new("en-US", "ui.text.hostbiosserial.label", "BIOS serial number"),
        new("ja-JP", "ui.text.hostbiosserial.label", "BIOS シリアル番号"),
        new("zh-CN", "ui.text.hostbiosserial.label", "BIOS 序列号"),
        new("zh-HK", "ui.text.hostbiosserial.label", "BIOS 序列號"),

        new("en-US", "ui.text.hostbiosversion.label", "BIOS version"),
        new("ja-JP", "ui.text.hostbiosversion.label", "BIOS バージョン"),
        new("zh-CN", "ui.text.hostbiosversion.label", "BIOS 版本"),
        new("zh-HK", "ui.text.hostbiosversion.label", "BIOS 版本"),

        new("en-US", "ui.text.hostboard.label", "Motherboard"),
        new("ja-JP", "ui.text.hostboard.label", "マザーボード"),
        new("zh-CN", "ui.text.hostboard.label", "主板"),
        new("zh-HK", "ui.text.hostboard.label", "主板"),

        new("en-US", "ui.text.hostboardmanufacturer.label", "Motherboard manufacturer"),
        new("ja-JP", "ui.text.hostboardmanufacturer.label", "マザーボードメーカー"),
        new("zh-CN", "ui.text.hostboardmanufacturer.label", "主板制造商"),
        new("zh-HK", "ui.text.hostboardmanufacturer.label", "主板製造商"),

        new("en-US", "ui.text.hostboardmodel.label", "Motherboard model"),
        new("ja-JP", "ui.text.hostboardmodel.label", "マザーボードモデル"),
        new("zh-CN", "ui.text.hostboardmodel.label", "主板型号"),
        new("zh-HK", "ui.text.hostboardmodel.label", "主板型號"),

        new("en-US", "ui.text.hostboardnumber.label", "Motherboard number"),
        new("ja-JP", "ui.text.hostboardnumber.label", "マザーボード番号"),
        new("zh-CN", "ui.text.hostboardnumber.label", "主板编号"),
        new("zh-HK", "ui.text.hostboardnumber.label", "主板編號"),

        new("en-US", "ui.text.hostboardserial.label", "Board number"),
        new("ja-JP", "ui.text.hostboardserial.label", "ボード番号"),
        new("zh-CN", "ui.text.hostboardserial.label", "编号"),
        new("zh-HK", "ui.text.hostboardserial.label", "編號"),

        new("en-US", "ui.text.hostbootable.label", "Bootable"),
        new("ja-JP", "ui.text.hostbootable.label", "起動可能"),
        new("zh-CN", "ui.text.hostbootable.label", "可启动"),
        new("zh-HK", "ui.text.hostbootable.label", "可啟動"),

        new("en-US", "ui.text.hostbuild.label", "Build"),
        new("ja-JP", "ui.text.hostbuild.label", "ビルド"),
        new("zh-CN", "ui.text.hostbuild.label", "内部版本"),
        new("zh-HK", "ui.text.hostbuild.label", "內部版本"),

        new("en-US", "ui.text.hostbus.label", "Bus"),
        new("ja-JP", "ui.text.hostbus.label", "バス"),
        new("zh-CN", "ui.text.hostbus.label", "总线"),
        new("zh-HK", "ui.text.hostbus.label", "總線"),

        new("en-US", "ui.text.hostcache.label", "Cache"),
        new("ja-JP", "ui.text.hostcache.label", "キャッシュ"),
        new("zh-CN", "ui.text.hostcache.label", "缓存"),
        new("zh-HK", "ui.text.hostcache.label", "緩存"),

        new("en-US", "ui.text.hostcapacity.label", "Capacity"),
        new("ja-JP", "ui.text.hostcapacity.label", "容量"),
        new("zh-CN", "ui.text.hostcapacity.label", "容量"),
        new("zh-HK", "ui.text.hostcapacity.label", "容量"),

        new("en-US", "ui.text.hostcaption.label", "Description"),
        new("ja-JP", "ui.text.hostcaption.label", "説明"),
        new("zh-CN", "ui.text.hostcaption.label", "说明"),
        new("zh-HK", "ui.text.hostcaption.label", "說明"),

        new("en-US", "ui.text.hostcd.label", "CD-ROM"),
        new("ja-JP", "ui.text.hostcd.label", "光学ディスク"),
        new("zh-CN", "ui.text.hostcd.label", "光盘"),
        new("zh-HK", "ui.text.hostcd.label", "光盤"),

        new("en-US", "ui.text.hostcharge.label", "Charge"),
        new("ja-JP", "ui.text.hostcharge.label", "残量"),
        new("zh-CN", "ui.text.hostcharge.label", "电量"),
        new("zh-HK", "ui.text.hostcharge.label", "電量"),

        new("en-US", "ui.text.hostchassis.label", "Chassis"),
        new("ja-JP", "ui.text.hostchassis.label", "シャーシ"),
        new("zh-CN", "ui.text.hostchassis.label", "机箱"),
        new("zh-HK", "ui.text.hostchassis.label", "機箱"),

        new("en-US", "ui.text.hostchassislock.label", "Chassis lock"),
        new("ja-JP", "ui.text.hostchassislock.label", "シャーシロック"),
        new("zh-CN", "ui.text.hostchassislock.label", "机箱锁"),
        new("zh-HK", "ui.text.hostchassislock.label", "機箱鎖"),

        new("en-US", "ui.text.hostchassistype.label", "Chassis type"),
        new("ja-JP", "ui.text.hostchassistype.label", "シャーシタイプ"),
        new("zh-CN", "ui.text.hostchassistype.label", "机箱类型"),
        new("zh-HK", "ui.text.hostchassistype.label", "機箱類型"),

        new("en-US", "ui.text.hostcodec.label", "Codec"),
        new("ja-JP", "ui.text.hostcodec.label", "コーデック"),
        new("zh-CN", "ui.text.hostcodec.label", "编解码器"),
        new("zh-HK", "ui.text.hostcodec.label", "編解碼器"),

        new("en-US", "ui.text.hostcomputer.label", "Computer"),
        new("ja-JP", "ui.text.hostcomputer.label", "コンピューター"),
        new("zh-CN", "ui.text.hostcomputer.label", "计算机"),
        new("zh-HK", "ui.text.hostcomputer.label", "計算機"),

        new("en-US", "ui.text.hostconfiguredclock.label", "Configured clock"),
        new("ja-JP", "ui.text.hostconfiguredclock.label", "設定クロック"),
        new("zh-CN", "ui.text.hostconfiguredclock.label", "配置频率"),
        new("zh-HK", "ui.text.hostconfiguredclock.label", "設定頻率"),

        new("en-US", "ui.text.hostcontroller.label", "Controller"),
        new("ja-JP", "ui.text.hostcontroller.label", "コントローラー"),
        new("zh-CN", "ui.text.hostcontroller.label", "控制器"),
        new("zh-HK", "ui.text.hostcontroller.label", "控制器"),

        new("en-US", "ui.text.hostcores.label", "Cores"),
        new("ja-JP", "ui.text.hostcores.label", "コア数"),
        new("zh-CN", "ui.text.hostcores.label", "核心数"),
        new("zh-HK", "ui.text.hostcores.label", "核心數"),

        new("en-US", "ui.text.hostperformancecores.label", "Performance cores"),
        new("ja-JP", "ui.text.hostperformancecores.label", "高性能コア"),
        new("zh-CN", "ui.text.hostperformancecores.label", "性能核心"),
        new("zh-HK", "ui.text.hostperformancecores.label", "性能核心"),

        new("en-US", "ui.text.hostefficiencycores.label", "Efficiency cores"),
        new("ja-JP", "ui.text.hostefficiencycores.label", "高効率コア"),
        new("zh-CN", "ui.text.hostefficiencycores.label", "能效核心"),
        new("zh-HK", "ui.text.hostefficiencycores.label", "能效核心"),

        new("en-US", "ui.text.hostthreadspercore.label", "Threads per core"),
        new("ja-JP", "ui.text.hostthreadspercore.label", "コアあたりスレッド"),
        new("zh-CN", "ui.text.hostthreadspercore.label", "每核线程"),
        new("zh-HK", "ui.text.hostthreadspercore.label", "每核線程"),

        new("en-US", "ui.text.hostcpucache.label", "Processor cache"),
        new("ja-JP", "ui.text.hostcpucache.label", "プロセッサキャッシュ"),
        new("zh-CN", "ui.text.hostcpucache.label", "处理器缓存"),
        new("zh-HK", "ui.text.hostcpucache.label", "處理器緩存"),

        new("en-US", "ui.text.hostcpumanufacturer.label", "CPU manufacturer"),
        new("ja-JP", "ui.text.hostcpumanufacturer.label", "CPU メーカー"),
        new("zh-CN", "ui.text.hostcpumanufacturer.label", "CPU 制造商"),
        new("zh-HK", "ui.text.hostcpumanufacturer.label", "CPU 製造商"),

        new("en-US", "ui.text.hostcpuserial.label", "CPU serial number"),
        new("ja-JP", "ui.text.hostcpuserial.label", "CPU シリアル番号"),
        new("zh-CN", "ui.text.hostcpuserial.label", "CPU 序列号"),
        new("zh-HK", "ui.text.hostcpuserial.label", "CPU 序列號"),

        new("en-US", "ui.text.hostcurrentclock.label", "Current clock"),
        new("ja-JP", "ui.text.hostcurrentclock.label", "現在のクロック"),
        new("zh-CN", "ui.text.hostcurrentclock.label", "当前频率"),
        new("zh-HK", "ui.text.hostcurrentclock.label", "目前頻率"),

        new("en-US", "ui.text.hostcurrentculture.label", "Current culture"),
        new("ja-JP", "ui.text.hostcurrentculture.label", "現在の言語"),
        new("zh-CN", "ui.text.hostcurrentculture.label", "当前语言"),
        new("zh-HK", "ui.text.hostcurrentculture.label", "目前語言"),

        new("en-US", "ui.text.hostdesignvoltage.label", "Design voltage"),
        new("ja-JP", "ui.text.hostdesignvoltage.label", "設計電圧"),
        new("zh-CN", "ui.text.hostdesignvoltage.label", "设计电压"),
        new("zh-HK", "ui.text.hostdesignvoltage.label", "設計電壓"),

        new("en-US", "ui.text.hostdesktop.label", "Desktop"),
        new("ja-JP", "ui.text.hostdesktop.label", "デスクトップ"),
        new("zh-CN", "ui.text.hostdesktop.label", "台式机"),
        new("zh-HK", "ui.text.hostdesktop.label", "臺式機"),

        new("en-US", "ui.text.hostdevice.label", "Device"),
        new("ja-JP", "ui.text.hostdevice.label", "デバイス"),
        new("zh-CN", "ui.text.hostdevice.label", "设备"),
        new("zh-HK", "ui.text.hostdevice.label", "設備"),

        new("en-US", "ui.text.hostdeviceid.label", "Device ID"),
        new("ja-JP", "ui.text.hostdeviceid.label", "デバイス ID"),
        new("zh-CN", "ui.text.hostdeviceid.label", "设备 ID"),
        new("zh-HK", "ui.text.hostdeviceid.label", "設備 ID"),

        new("en-US", "ui.text.hostdisk.label", "Disk"),
        new("ja-JP", "ui.text.hostdisk.label", "ディスク"),
        new("zh-CN", "ui.text.hostdisk.label", "硬盘"),
        new("zh-HK", "ui.text.hostdisk.label", "硬盤"),

        new("en-US", "ui.text.hostdiskcount.label", "Disk count"),
        new("ja-JP", "ui.text.hostdiskcount.label", "ディスク数"),
        new("zh-CN", "ui.text.hostdiskcount.label", "硬盘数量"),
        new("zh-HK", "ui.text.hostdiskcount.label", "硬盤數量"),

        new("en-US", "ui.text.hostdiskname.label", "Disk name"),
        new("ja-JP", "ui.text.hostdiskname.label", "ディスク名"),
        new("zh-CN", "ui.text.hostdiskname.label", "硬盘名称"),
        new("zh-HK", "ui.text.hostdiskname.label", "硬盤名稱"),

        new("en-US", "ui.text.hostdiskserial.label", "Disk serial number"),
        new("ja-JP", "ui.text.hostdiskserial.label", "ディスクシリアル番号"),
        new("zh-CN", "ui.text.hostdiskserial.label", "硬盘序列号"),
        new("zh-HK", "ui.text.hostdiskserial.label", "硬盤序列號"),

        new("en-US", "ui.text.hostdomain.label", "Domain"),
        new("ja-JP", "ui.text.hostdomain.label", "ドメイン"),
        new("zh-CN", "ui.text.hostdomain.label", "域"),
        new("zh-HK", "ui.text.hostdomain.label", "域"),

        new("en-US", "ui.text.hostdriveletter.label", "Drive"),
        new("ja-JP", "ui.text.hostdriveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.hostdriveletter.label", "盘符"),
        new("zh-HK", "ui.text.hostdriveletter.label", "盤符"),

        new("en-US", "ui.text.hostdriverdate.label", "Driver date"),
        new("ja-JP", "ui.text.hostdriverdate.label", "ドライバー日付"),
        new("zh-CN", "ui.text.hostdriverdate.label", "驱动日期"),
        new("zh-HK", "ui.text.hostdriverdate.label", "驅動日期"),

        new("en-US", "ui.text.hostdriverversion.label", "Driver version"),
        new("ja-JP", "ui.text.hostdriverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.hostdriverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.hostdriverversion.label", "驅動版本"),

        new("en-US", "ui.text.hostdrivetype.label", "Drive type"),
        new("ja-JP", "ui.text.hostdrivetype.label", "ドライブ種類"),
        new("zh-CN", "ui.text.hostdrivetype.label", "驱动器类型"),
        new("zh-HK", "ui.text.hostdrivetype.label", "驅動器類型"),

        new("en-US", "ui.text.hostenabled.label", "Enabled"),
        new("ja-JP", "ui.text.hostenabled.label", "有効"),
        new("zh-CN", "ui.text.hostenabled.label", "已启用"),
        new("zh-HK", "ui.text.hostenabled.label", "已啟用"),

        new("en-US", "ui.text.hostenv.label", "Environment variables"),
        new("ja-JP", "ui.text.hostenv.label", "環境変数"),
        new("zh-CN", "ui.text.hostenv.label", "环境变量"),
        new("zh-HK", "ui.text.hostenv.label", "環境變量"),

        new("en-US", "ui.text.hostenvprocessors.label", "Environment processors"),
        new("ja-JP", "ui.text.hostenvprocessors.label", "環境プロセッサ数"),
        new("zh-CN", "ui.text.hostenvprocessors.label", "环境处理器数"),
        new("zh-HK", "ui.text.hostenvprocessors.label", "環境處理器數"),

        new("en-US", "ui.text.hostfan.label", "Fan"),
        new("ja-JP", "ui.text.hostfan.label", "ファン"),
        new("zh-CN", "ui.text.hostfan.label", "风扇"),
        new("zh-HK", "ui.text.hostfan.label", "風扇"),

        new("en-US", "ui.text.hostfilesystem.label", "File system"),
        new("ja-JP", "ui.text.hostfilesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.hostfilesystem.label", "文件系统"),
        new("zh-HK", "ui.text.hostfilesystem.label", "檔案系統"),

        new("en-US", "ui.text.hostfirmware.label", "Firmware"),
        new("ja-JP", "ui.text.hostfirmware.label", "ファームウェア"),
        new("zh-CN", "ui.text.hostfirmware.label", "固件"),
        new("zh-HK", "ui.text.hostfirmware.label", "固件"),

        new("en-US", "ui.text.hostformfactor.label", "Form factor"),
        new("ja-JP", "ui.text.hostformfactor.label", "フォームファクター"),
        new("zh-CN", "ui.text.hostformfactor.label", "形态"),
        new("zh-HK", "ui.text.hostformfactor.label", "形態"),

        new("en-US", "ui.text.hostfreememory.label", "Available physical memory"),
        new("ja-JP", "ui.text.hostfreememory.label", "空き物理メモリ"),
        new("zh-CN", "ui.text.hostfreememory.label", "可用物理内存"),
        new("zh-HK", "ui.text.hostfreememory.label", "可用物理記憶體"),

        new("en-US", "ui.text.hostfreespace.label", "Free space"),
        new("ja-JP", "ui.text.hostfreespace.label", "空き容量"),
        new("zh-CN", "ui.text.hostfreespace.label", "可用空间"),
        new("zh-HK", "ui.text.hostfreespace.label", "可用空間"),

        new("en-US", "ui.text.hostgateway.label", "Gateway"),
        new("ja-JP", "ui.text.hostgateway.label", "ゲートウェイ"),
        new("zh-CN", "ui.text.hostgateway.label", "网关"),
        new("zh-HK", "ui.text.hostgateway.label", "網關"),

        new("en-US", "ui.text.hostgpu.label", "Graphics card"),
        new("ja-JP", "ui.text.hostgpu.label", "グラフィックカード"),
        new("zh-CN", "ui.text.hostgpu.label", "显卡"),
        new("zh-HK", "ui.text.hostgpu.label", "顯卡"),

        new("en-US", "ui.text.hostgpucount.label", "GPU count"),
        new("ja-JP", "ui.text.hostgpucount.label", "GPU 数"),
        new("zh-CN", "ui.text.hostgpucount.label", "GPU 数量"),
        new("zh-HK", "ui.text.hostgpucount.label", "GPU 數量"),

        new("en-US", "ui.text.hostgpumodel.label", "GPU model"),
        new("ja-JP", "ui.text.hostgpumodel.label", "GPU モデル"),
        new("zh-CN", "ui.text.hostgpumodel.label", "GPU 型号"),
        new("zh-HK", "ui.text.hostgpumodel.label", "GPU 型號"),

        new("en-US", "ui.text.hosthealth.label", "Health"),
        new("ja-JP", "ui.text.hosthealth.label", "正常性"),
        new("zh-CN", "ui.text.hosthealth.label", "健康状态"),
        new("zh-HK", "ui.text.hosthealth.label", "健康狀態"),

        new("en-US", "ui.text.hosthealthy.label", "Healthy"),
        new("ja-JP", "ui.text.hosthealthy.label", "正常"),
        new("zh-CN", "ui.text.hosthealthy.label", "正常"),
        new("zh-HK", "ui.text.hosthealthy.label", "正常"),

        new("en-US", "ui.text.hosthotfix.label", "System updates"),
        new("ja-JP", "ui.text.hosthotfix.label", "システム更新"),
        new("zh-CN", "ui.text.hosthotfix.label", "系统补丁"),
        new("zh-HK", "ui.text.hosthotfix.label", "系統補丁"),

        new("en-US", "ui.text.hosthotfixcount.label", "Update count"),
        new("ja-JP", "ui.text.hosthotfixcount.label", "更新数"),
        new("zh-CN", "ui.text.hosthotfixcount.label", "补丁数量"),
        new("zh-HK", "ui.text.hosthotfixcount.label", "補丁數量"),

        new("en-US", "ui.text.hosthub.label", "Hub"),
        new("ja-JP", "ui.text.hosthub.label", "ハブ"),
        new("zh-CN", "ui.text.hosthub.label", "集线器"),
        new("zh-HK", "ui.text.hosthub.label", "集線器"),

        new("en-US", "ui.text.hosthypervisor.label", "Hypervisor"),
        new("ja-JP", "ui.text.hosthypervisor.label", "ハイパーバイザー"),
        new("zh-CN", "ui.text.hosthypervisor.label", "虚拟机监控程序"),
        new("zh-HK", "ui.text.hosthypervisor.label", "虛擬機監控程式"),

        new("en-US", "ui.text.hostinfo.label", "Host"),
        new("ja-JP", "ui.text.hostinfo.label", "ホスト"),
        new("zh-CN", "ui.text.hostinfo.label", "主机信息"),
        new("zh-HK", "ui.text.hostinfo.label", "主機資訊"),

        new("en-US", "ui.text.hostinput.label", "Input devices"),
        new("ja-JP", "ui.text.hostinput.label", "入力デバイス"),
        new("zh-CN", "ui.text.hostinput.label", "输入设备"),
        new("zh-HK", "ui.text.hostinput.label", "輸入設備"),

        new("en-US", "ui.text.hostinstalldate.label", "Install date"),
        new("ja-JP", "ui.text.hostinstalldate.label", "インストール日時"),
        new("zh-CN", "ui.text.hostinstalldate.label", "安装时间"),
        new("zh-HK", "ui.text.hostinstalldate.label", "安裝時間"),

        new("en-US", "ui.text.hostinterface.label", "Interface"),
        new("ja-JP", "ui.text.hostinterface.label", "インターフェース"),
        new("zh-CN", "ui.text.hostinterface.label", "接口"),
        new("zh-HK", "ui.text.hostinterface.label", "接口"),

        new("en-US", "ui.text.hostkeyboard.label", "Keyboard"),
        new("ja-JP", "ui.text.hostkeyboard.label", "キーボード"),
        new("zh-CN", "ui.text.hostkeyboard.label", "键盘"),
        new("zh-HK", "ui.text.hostkeyboard.label", "鍵盤"),

        new("en-US", "ui.text.hostl2.label", "L2 cache"),
        new("ja-JP", "ui.text.hostl2.label", "L2 キャッシュ"),
        new("zh-CN", "ui.text.hostl2.label", "二级缓存"),
        new("zh-HK", "ui.text.hostl2.label", "二級緩存"),

        new("en-US", "ui.text.hostl3.label", "L3 cache"),
        new("ja-JP", "ui.text.hostl3.label", "L3 キャッシュ"),
        new("zh-CN", "ui.text.hostl3.label", "三级缓存"),
        new("zh-HK", "ui.text.hostl3.label", "三級緩存"),

        new("en-US", "ui.text.hostlaptop.label", "Notebook"),
        new("ja-JP", "ui.text.hostlaptop.label", "ノートブック"),
        new("zh-CN", "ui.text.hostlaptop.label", "笔记本"),
        new("zh-HK", "ui.text.hostlaptop.label", "筆記本"),

        new("en-US", "ui.text.hostlastboot.label", "Last boot"),
        new("ja-JP", "ui.text.hostlastboot.label", "前回起動"),
        new("zh-CN", "ui.text.hostlastboot.label", "上次启动"),
        new("zh-HK", "ui.text.hostlastboot.label", "上次啟動"),

        new("en-US", "ui.text.hostlevel.label", "Level"),
        new("ja-JP", "ui.text.hostlevel.label", "レベル"),
        new("zh-CN", "ui.text.hostlevel.label", "级别"),
        new("zh-HK", "ui.text.hostlevel.label", "級別"),

        new("en-US", "ui.text.hostlinkstatus.label", "Connection status"),
        new("ja-JP", "ui.text.hostlinkstatus.label", "接続状態"),
        new("zh-CN", "ui.text.hostlinkstatus.label", "连接状态"),
        new("zh-HK", "ui.text.hostlinkstatus.label", "連線狀態"),

        new("en-US", "ui.text.hostlocaldisk.label", "Local disk"),
        new("ja-JP", "ui.text.hostlocaldisk.label", "ローカルディスク"),
        new("zh-CN", "ui.text.hostlocaldisk.label", "本地磁盘"),
        new("zh-HK", "ui.text.hostlocaldisk.label", "本機磁碟"),

        new("en-US", "ui.text.hostlogicaldisk.label", "Logical disk"),
        new("ja-JP", "ui.text.hostlogicaldisk.label", "論理ディスク"),
        new("zh-CN", "ui.text.hostlogicaldisk.label", "逻辑磁盘"),
        new("zh-HK", "ui.text.hostlogicaldisk.label", "邏輯磁碟"),

        new("en-US", "ui.text.hostlogicalprocessorcount.label", "Logical processor count"),
        new("ja-JP", "ui.text.hostlogicalprocessorcount.label", "論理プロセッサ数"),
        new("zh-CN", "ui.text.hostlogicalprocessorcount.label", "逻辑处理器数量"),
        new("zh-HK", "ui.text.hostlogicalprocessorcount.label", "邏輯處理器數量"),

        new("en-US", "ui.text.hostmanufacturer.label", "Manufacturer"),
        new("ja-JP", "ui.text.hostmanufacturer.label", "メーカー"),
        new("zh-CN", "ui.text.hostmanufacturer.label", "制造商"),
        new("zh-HK", "ui.text.hostmanufacturer.label", "製造商"),

        new("en-US", "ui.text.hostmanufacturerversion.label", "Manufacturer version"),
        new("ja-JP", "ui.text.hostmanufacturerversion.label", "メーカーバージョン"),
        new("zh-CN", "ui.text.hostmanufacturerversion.label", "制造商版本"),
        new("zh-HK", "ui.text.hostmanufacturerversion.label", "製造商版本"),

        new("en-US", "ui.text.hostmaxcapacity.label", "Max capacity"),
        new("ja-JP", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-CN", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-HK", "ui.text.hostmaxcapacity.label", "最大容量"),

        new("en-US", "ui.text.hostmaxclock.label", "Max clock"),
        new("ja-JP", "ui.text.hostmaxclock.label", "最大クロック"),
        new("zh-CN", "ui.text.hostmaxclock.label", "最大频率"),
        new("zh-HK", "ui.text.hostmaxclock.label", "最大頻率"),

        new("en-US", "ui.text.hostmedia.label", "Media"),
        new("ja-JP", "ui.text.hostmedia.label", "メディア"),
        new("zh-CN", "ui.text.hostmedia.label", "介质"),
        new("zh-HK", "ui.text.hostmedia.label", "介質"),

        new("en-US", "ui.text.hostmedialoaded.label", "Media loaded"),
        new("ja-JP", "ui.text.hostmedialoaded.label", "メディア装着"),
        new("zh-CN", "ui.text.hostmedialoaded.label", "已装载介质"),
        new("zh-HK", "ui.text.hostmedialoaded.label", "已裝載介質"),

        new("en-US", "ui.text.hostmemory.label", "Memory"),
        new("ja-JP", "ui.text.hostmemory.label", "メモリ"),
        new("zh-CN", "ui.text.hostmemory.label", "内存"),
        new("zh-HK", "ui.text.hostmemory.label", "記憶體"),

        new("en-US", "ui.text.hostmemorycount.label", "Memory module count"),
        new("ja-JP", "ui.text.hostmemorycount.label", "メモリ枚数"),
        new("zh-CN", "ui.text.hostmemorycount.label", "内存条数量"),
        new("zh-HK", "ui.text.hostmemorycount.label", "記憶體條數量"),

        new("en-US", "ui.text.hostmemorymodule.label", "Memory module"),
        new("ja-JP", "ui.text.hostmemorymodule.label", "メモリモジュール"),
        new("zh-CN", "ui.text.hostmemorymodule.label", "内存条"),
        new("zh-HK", "ui.text.hostmemorymodule.label", "記憶體條"),

        new("en-US", "ui.text.hostmemoryslots.label", "Memory slots"),
        new("ja-JP", "ui.text.hostmemoryslots.label", "メモリスロット数"),
        new("zh-CN", "ui.text.hostmemoryslots.label", "内存插槽数"),
        new("zh-HK", "ui.text.hostmemoryslots.label", "記憶體插槽數"),

        new("en-US", "ui.text.hostmodel.label", "Model"),
        new("ja-JP", "ui.text.hostmodel.label", "モデル"),
        new("zh-CN", "ui.text.hostmodel.label", "型号"),
        new("zh-HK", "ui.text.hostmodel.label", "型號"),

        new("en-US", "ui.text.hostmonitor.label", "Monitor"),
        new("ja-JP", "ui.text.hostmonitor.label", "モニター"),
        new("zh-CN", "ui.text.hostmonitor.label", "显示器"),
        new("zh-HK", "ui.text.hostmonitor.label", "顯示器"),

        new("en-US", "ui.text.hostmonitormanufacturer.label", "Monitor manufacturer"),
        new("ja-JP", "ui.text.hostmonitormanufacturer.label", "モニターメーカー"),
        new("zh-CN", "ui.text.hostmonitormanufacturer.label", "显示器制造商"),
        new("zh-HK", "ui.text.hostmonitormanufacturer.label", "顯示器製造商"),

        new("en-US", "ui.text.hostmonitorname.label", "Monitor name"),
        new("ja-JP", "ui.text.hostmonitorname.label", "モニター名"),
        new("zh-CN", "ui.text.hostmonitorname.label", "显示器名称"),
        new("zh-HK", "ui.text.hostmonitorname.label", "顯示器名稱"),

        new("en-US", "ui.text.hostmonitorserial.label", "Monitor serial"),
        new("ja-JP", "ui.text.hostmonitorserial.label", "モニターシリアル"),
        new("zh-CN", "ui.text.hostmonitorserial.label", "显示器序列号"),
        new("zh-HK", "ui.text.hostmonitorserial.label", "顯示器序列號"),

        new("en-US", "ui.text.hostmouse.label", "Mouse"),
        new("ja-JP", "ui.text.hostmouse.label", "マウス"),
        new("zh-CN", "ui.text.hostmouse.label", "鼠标"),
        new("zh-HK", "ui.text.hostmouse.label", "滑鼠"),

        new("en-US", "ui.text.hostnamefield.label", "Name"),
        new("ja-JP", "ui.text.hostnamefield.label", "名前"),
        new("zh-CN", "ui.text.hostnamefield.label", "名称"),
        new("zh-HK", "ui.text.hostnamefield.label", "名稱"),

        new("en-US", "ui.text.hostnetwork.label", "Network"),
        new("ja-JP", "ui.text.hostnetwork.label", "ネットワーク"),
        new("zh-CN", "ui.text.hostnetwork.label", "网络"),
        new("zh-HK", "ui.text.hostnetwork.label", "網絡"),

        new("en-US", "ui.text.hostnic.label", "Network adapter"),
        new("ja-JP", "ui.text.hostnic.label", "ネットワークアダプター"),
        new("zh-CN", "ui.text.hostnic.label", "网卡"),
        new("zh-HK", "ui.text.hostnic.label", "網卡"),

        new("en-US", "ui.text.hostoptical.label", "Optical drive"),
        new("ja-JP", "ui.text.hostoptical.label", "光学ドライブ"),
        new("zh-CN", "ui.text.hostoptical.label", "光驱"),
        new("zh-HK", "ui.text.hostoptical.label", "光驅"),

        new("en-US", "ui.text.hostorganization.label", "Organization"),
        new("ja-JP", "ui.text.hostorganization.label", "組織"),
        new("zh-CN", "ui.text.hostorganization.label", "组织"),
        new("zh-HK", "ui.text.hostorganization.label", "組織"),

        new("en-US", "ui.text.hostos.label", "Operating system"),
        new("ja-JP", "ui.text.hostos.label", "オペレーティングシステム"),
        new("zh-CN", "ui.text.hostos.label", "操作系统"),
        new("zh-HK", "ui.text.hostos.label", "操作系統"),

        new("en-US", "ui.text.hostowner.label", "Owner"),
        new("ja-JP", "ui.text.hostowner.label", "所有者"),
        new("zh-CN", "ui.text.hostowner.label", "所有者"),
        new("zh-HK", "ui.text.hostowner.label", "所有者"),

        new("en-US", "ui.text.hostpagefile.label", "Page file"),
        new("ja-JP", "ui.text.hostpagefile.label", "ページファイル"),
        new("zh-CN", "ui.text.hostpagefile.label", "页面文件"),
        new("zh-HK", "ui.text.hostpagefile.label", "頁面檔案"),

        new("en-US", "ui.text.hostpagefilepeak.label", "Page file peak"),
        new("ja-JP", "ui.text.hostpagefilepeak.label", "ページファイル最大"),
        new("zh-CN", "ui.text.hostpagefilepeak.label", "页面文件峰值"),
        new("zh-HK", "ui.text.hostpagefilepeak.label", "頁面檔案峰值"),

        new("en-US", "ui.text.hostpagefilesize.label", "Page file size"),
        new("ja-JP", "ui.text.hostpagefilesize.label", "ページファイルサイズ"),
        new("zh-CN", "ui.text.hostpagefilesize.label", "页面文件大小"),
        new("zh-HK", "ui.text.hostpagefilesize.label", "頁面檔案大小"),

        new("en-US", "ui.text.hostpagefileused.label", "Page file in use"),
        new("ja-JP", "ui.text.hostpagefileused.label", "ページファイル使用量"),
        new("zh-CN", "ui.text.hostpagefileused.label", "页面文件当前使用"),
        new("zh-HK", "ui.text.hostpagefileused.label", "頁面檔案目前使用"),

        new("en-US", "ui.text.hostparallelport.label", "Parallel port"),
        new("ja-JP", "ui.text.hostparallelport.label", "パラレルポート"),
        new("zh-CN", "ui.text.hostparallelport.label", "并口"),
        new("zh-HK", "ui.text.hostparallelport.label", "並口"),

        new("en-US", "ui.text.hostpartition.label", "Disk partition"),
        new("ja-JP", "ui.text.hostpartition.label", "ディスクパーティション"),
        new("zh-CN", "ui.text.hostpartition.label", "磁盘分区"),
        new("zh-HK", "ui.text.hostpartition.label", "磁碟分割區"),

        new("en-US", "ui.text.hostpartitioncount.label", "Partition count"),
        new("ja-JP", "ui.text.hostpartitioncount.label", "パーティション数"),
        new("zh-CN", "ui.text.hostpartitioncount.label", "分区数"),
        new("zh-HK", "ui.text.hostpartitioncount.label", "分區數"),

        new("en-US", "ui.text.hostpartnumber.label", "Part number"),
        new("ja-JP", "ui.text.hostpartnumber.label", "部品番号"),
        new("zh-CN", "ui.text.hostpartnumber.label", "料号"),
        new("zh-HK", "ui.text.hostpartnumber.label", "料號"),

        new("en-US", "ui.text.hostpartofdomain.label", "Domain joined"),
        new("ja-JP", "ui.text.hostpartofdomain.label", "ドメイン参加"),
        new("zh-CN", "ui.text.hostpartofdomain.label", "已加入域"),
        new("zh-HK", "ui.text.hostpartofdomain.label", "已加入域"),

        new("en-US", "ui.text.hostphysicaldisk.label", "Physical disk"),
        new("ja-JP", "ui.text.hostphysicaldisk.label", "物理ディスク"),
        new("zh-CN", "ui.text.hostphysicaldisk.label", "物理磁盘"),
        new("zh-HK", "ui.text.hostphysicaldisk.label", "物理磁碟"),

        new("en-US", "ui.text.hostphysicalmemory.label", "Physical memory"),
        new("ja-JP", "ui.text.hostphysicalmemory.label", "物理メモリ"),
        new("zh-CN", "ui.text.hostphysicalmemory.label", "物理内存"),
        new("zh-HK", "ui.text.hostphysicalmemory.label", "物理記憶體"),

        new("en-US", "ui.text.hostphysicalnic.label", "Physical adapter"),
        new("ja-JP", "ui.text.hostphysicalnic.label", "物理アダプター"),
        new("zh-CN", "ui.text.hostphysicalnic.label", "物理网卡"),
        new("zh-HK", "ui.text.hostphysicalnic.label", "物理網卡"),

        new("en-US", "ui.text.hostpnp.label", "Plug and play devices"),
        new("ja-JP", "ui.text.hostpnp.label", "プラグアンドプレイデバイス"),
        new("zh-CN", "ui.text.hostpnp.label", "即插即用设备"),
        new("zh-HK", "ui.text.hostpnp.label", "即插即用設備"),

        new("en-US", "ui.text.hostport.label", "Port"),
        new("ja-JP", "ui.text.hostport.label", "ポート"),
        new("zh-CN", "ui.text.hostport.label", "端口"),
        new("zh-HK", "ui.text.hostport.label", "端口"),

        new("en-US", "ui.text.hostportable.label", "Portable"),
        new("ja-JP", "ui.text.hostportable.label", "ポータブル"),
        new("zh-CN", "ui.text.hostportable.label", "便携机"),
        new("zh-HK", "ui.text.hostportable.label", "便攜機"),

        new("en-US", "ui.text.hostports.label", "Ports and slots"),
        new("ja-JP", "ui.text.hostports.label", "ポートとスロット"),
        new("zh-CN", "ui.text.hostports.label", "端口与插槽"),
        new("zh-HK", "ui.text.hostports.label", "端口與插槽"),

        new("en-US", "ui.text.hostprimarypartition.label", "Primary partition"),
        new("ja-JP", "ui.text.hostprimarypartition.label", "プライマリパーティション"),
        new("zh-CN", "ui.text.hostprimarypartition.label", "主分区"),
        new("zh-HK", "ui.text.hostprimarypartition.label", "主分區"),

        new("en-US", "ui.text.hostprocess.label", "Processes"),
        new("ja-JP", "ui.text.hostprocess.label", "プロセス"),
        new("zh-CN", "ui.text.hostprocess.label", "进程"),
        new("zh-HK", "ui.text.hostprocess.label", "進程"),

        new("en-US", "ui.text.hostprocesscount.label", "Process count"),
        new("ja-JP", "ui.text.hostprocesscount.label", "プロセス数"),
        new("zh-CN", "ui.text.hostprocesscount.label", "进程数量"),
        new("zh-HK", "ui.text.hostprocesscount.label", "進程數量"),

        new("en-US", "ui.text.hostprocessor.label", "Processor"),
        new("ja-JP", "ui.text.hostprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.hostprocessor.label", "处理器"),
        new("zh-HK", "ui.text.hostprocessor.label", "處理器"),

        new("en-US", "ui.text.hostprocessorcount.label", "Processor count"),
        new("ja-JP", "ui.text.hostprocessorcount.label", "プロセッサ数"),
        new("zh-CN", "ui.text.hostprocessorcount.label", "处理器数量"),
        new("zh-HK", "ui.text.hostprocessorcount.label", "處理器數量"),

        new("en-US", "ui.text.hostprocessorid.label", "Processor ID"),
        new("ja-JP", "ui.text.hostprocessorid.label", "プロセッサ ID"),
        new("zh-CN", "ui.text.hostprocessorid.label", "处理器 ID"),
        new("zh-HK", "ui.text.hostprocessorid.label", "處理器 ID"),

        new("en-US", "ui.text.hostprogram.label", "Program"),
        new("ja-JP", "ui.text.hostprogram.label", "プログラム"),
        new("zh-CN", "ui.text.hostprogram.label", "程序"),
        new("zh-HK", "ui.text.hostprogram.label", "程式"),

        new("en-US", "ui.text.hostprogramcount.label", "Program count"),
        new("ja-JP", "ui.text.hostprogramcount.label", "プログラム数"),
        new("zh-CN", "ui.text.hostprogramcount.label", "程序数量"),
        new("zh-HK", "ui.text.hostprogramcount.label", "程式數量"),

        new("en-US", "ui.text.hostprograms.label", "Installed programs"),
        new("ja-JP", "ui.text.hostprograms.label", "インストール済みプログラム"),
        new("zh-CN", "ui.text.hostprograms.label", "已安装程序"),
        new("zh-HK", "ui.text.hostprograms.label", "已安裝程式"),

        new("en-US", "ui.text.hostprovider.label", "Provider"),
        new("ja-JP", "ui.text.hostprovider.label", "プロバイダー"),
        new("zh-CN", "ui.text.hostprovider.label", "提供程序"),
        new("zh-HK", "ui.text.hostprovider.label", "提供者"),

        new("en-US", "ui.text.hostpurpose.label", "Purpose"),
        new("ja-JP", "ui.text.hostpurpose.label", "用途"),
        new("zh-CN", "ui.text.hostpurpose.label", "用途"),
        new("zh-HK", "ui.text.hostpurpose.label", "用途"),

        new("en-US", "ui.text.hostramdisk.label", "RAM disk"),
        new("ja-JP", "ui.text.hostramdisk.label", "RAM ディスク"),
        new("zh-CN", "ui.text.hostramdisk.label", "内存盘"),
        new("zh-HK", "ui.text.hostramdisk.label", "記憶體盤"),

        new("en-US", "ui.text.hostrate.label", "Rate"),
        new("ja-JP", "ui.text.hostrate.label", "速度"),
        new("zh-CN", "ui.text.hostrate.label", "速率"),
        new("zh-HK", "ui.text.hostrate.label", "速率"),

        new("en-US", "ui.text.hostrefresh.label", "Refresh rate"),
        new("ja-JP", "ui.text.hostrefresh.label", "リフレッシュレート"),
        new("zh-CN", "ui.text.hostrefresh.label", "刷新率"),
        new("zh-HK", "ui.text.hostrefresh.label", "刷新率"),

        new("en-US", "ui.text.hostregistereduser.label", "Registered user"),
        new("ja-JP", "ui.text.hostregistereduser.label", "登録ユーザー"),
        new("zh-CN", "ui.text.hostregistereduser.label", "注册用户"),
        new("zh-HK", "ui.text.hostregistereduser.label", "註冊用戶"),

        new("en-US", "ui.text.hostreleasedate.label", "Release date"),
        new("ja-JP", "ui.text.hostreleasedate.label", "リリース日"),
        new("zh-CN", "ui.text.hostreleasedate.label", "发布日期"),
        new("zh-HK", "ui.text.hostreleasedate.label", "發布日期"),

        new("en-US", "ui.text.hostremovable.label", "Removable"),
        new("ja-JP", "ui.text.hostremovable.label", "リムーバブル"),
        new("zh-CN", "ui.text.hostremovable.label", "可移动"),
        new("zh-HK", "ui.text.hostremovable.label", "可移動"),

        new("en-US", "ui.text.hostresolution.label", "Resolution"),
        new("ja-JP", "ui.text.hostresolution.label", "解像度"),
        new("zh-CN", "ui.text.hostresolution.label", "分辨率"),
        new("zh-HK", "ui.text.hostresolution.label", "分辨率"),

        new("en-US", "ui.text.hostsensor.label", "Sensors"),
        new("ja-JP", "ui.text.hostsensor.label", "センサー"),
        new("zh-CN", "ui.text.hostsensor.label", "传感器"),
        new("zh-HK", "ui.text.hostsensor.label", "傳感器"),

        new("en-US", "ui.text.hostserial.label", "Serial Number"),
        new("ja-JP", "ui.text.hostserial.label", "シリアル番号"),
        new("zh-CN", "ui.text.hostserial.label", "序列号"),
        new("zh-HK", "ui.text.hostserial.label", "序列號"),

        new("en-US", "ui.text.hostserialport.label", "Serial port"),
        new("ja-JP", "ui.text.hostserialport.label", "シリアルポート"),
        new("zh-CN", "ui.text.hostserialport.label", "串口"),
        new("zh-HK", "ui.text.hostserialport.label", "串口"),

        new("en-US", "ui.text.hostservices.label", "System services"),
        new("ja-JP", "ui.text.hostservices.label", "システムサービス"),
        new("zh-CN", "ui.text.hostservices.label", "系统服务"),
        new("zh-HK", "ui.text.hostservices.label", "系統服務"),

        new("en-US", "ui.text.hostshare.label", "Shares"),
        new("ja-JP", "ui.text.hostshare.label", "共有"),
        new("zh-CN", "ui.text.hostshare.label", "共享"),
        new("zh-HK", "ui.text.hostshare.label", "共享"),

        new("en-US", "ui.text.hostsmbios.label", "SMBIOS version"),
        new("ja-JP", "ui.text.hostsmbios.label", "SMBIOS バージョン"),
        new("zh-CN", "ui.text.hostsmbios.label", "SMBIOS 版本"),
        new("zh-HK", "ui.text.hostsmbios.label", "SMBIOS 版本"),

        new("en-US", "ui.text.hostsmbiosmajor.label", "SMBIOS major version"),
        new("ja-JP", "ui.text.hostsmbiosmajor.label", "SMBIOS メジャー"),
        new("zh-CN", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),
        new("zh-HK", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),

        new("en-US", "ui.text.hostsmbiosminor.label", "SMBIOS minor version"),
        new("ja-JP", "ui.text.hostsmbiosminor.label", "SMBIOS マイナー"),
        new("zh-CN", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),
        new("zh-HK", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),

        new("en-US", "ui.text.hostsocket.label", "Socket"),
        new("ja-JP", "ui.text.hostsocket.label", "ソケット"),
        new("zh-CN", "ui.text.hostsocket.label", "插槽"),
        new("zh-HK", "ui.text.hostsocket.label", "插槽"),

        new("en-US", "ui.text.hostsound.label", "Sound card"),
        new("ja-JP", "ui.text.hostsound.label", "サウンドカード"),
        new("zh-CN", "ui.text.hostsound.label", "声卡"),
        new("zh-HK", "ui.text.hostsound.label", "聲卡"),

        new("en-US", "ui.text.hostspec.label", "Specification"),
        new("ja-JP", "ui.text.hostspec.label", "仕様"),
        new("zh-CN", "ui.text.hostspec.label", "规格"),
        new("zh-HK", "ui.text.hostspec.label", "規格"),

        new("en-US", "ui.text.hostspeed.label", "Speed"),
        new("ja-JP", "ui.text.hostspeed.label", "速度"),
        new("zh-CN", "ui.text.hostspeed.label", "速度"),
        new("zh-HK", "ui.text.hostspeed.label", "速度"),

        new("en-US", "ui.text.hoststartup.label", "Startup items"),
        new("ja-JP", "ui.text.hoststartup.label", "スタートアップ"),
        new("zh-CN", "ui.text.hoststartup.label", "启动项"),
        new("zh-HK", "ui.text.hoststartup.label", "啟動項"),

        new("en-US", "ui.text.hoststatus.label", "Status"),
        new("ja-JP", "ui.text.hoststatus.label", "状態"),
        new("zh-CN", "ui.text.hoststatus.label", "状态"),
        new("zh-HK", "ui.text.hoststatus.label", "狀態"),

        new("en-US", "ui.text.hoststorage.label", "Storage media"),
        new("ja-JP", "ui.text.hoststorage.label", "ストレージメディア"),
        new("zh-CN", "ui.text.hoststorage.label", "存储介质"),
        new("zh-HK", "ui.text.hoststorage.label", "存儲介質"),

        new("en-US", "ui.text.hostsystemdir.label", "System directory"),
        new("ja-JP", "ui.text.hostsystemdir.label", "システムディレクトリ"),
        new("zh-CN", "ui.text.hostsystemdir.label", "系统目录"),
        new("zh-HK", "ui.text.hostsystemdir.label", "系統目錄"),

        new("en-US", "ui.text.hostsystemfamily.label", "System family"),
        new("ja-JP", "ui.text.hostsystemfamily.label", "システムファミリ"),
        new("zh-CN", "ui.text.hostsystemfamily.label", "系统系列"),
        new("zh-HK", "ui.text.hostsystemfamily.label", "系統系列"),

        new("en-US", "ui.text.hostsystemid.label", "System identifier"),
        new("ja-JP", "ui.text.hostsystemid.label", "システム識別番号"),
        new("zh-CN", "ui.text.hostsystemid.label", "系统识别号"),
        new("zh-HK", "ui.text.hostsystemid.label", "系統識別號"),

        new("en-US", "ui.text.hostsystemname.label", "System name"),
        new("ja-JP", "ui.text.hostsystemname.label", "システム名"),
        new("zh-CN", "ui.text.hostsystemname.label", "系统名称"),
        new("zh-HK", "ui.text.hostsystemname.label", "系統名稱"),

        new("en-US", "ui.text.hostsystemtype.label", "System type"),
        new("ja-JP", "ui.text.hostsystemtype.label", "システムタイプ"),
        new("zh-CN", "ui.text.hostsystemtype.label", "系统类型"),
        new("zh-HK", "ui.text.hostsystemtype.label", "系統類型"),

        new("en-US", "ui.text.hostsystemvendor.label", "System vendor"),
        new("ja-JP", "ui.text.hostsystemvendor.label", "システムベンダー"),
        new("zh-CN", "ui.text.hostsystemvendor.label", "系统厂商"),
        new("zh-HK", "ui.text.hostsystemvendor.label", "系統廠商"),

        new("en-US", "ui.text.hostsystemversion.label", "System version"),
        new("ja-JP", "ui.text.hostsystemversion.label", "システムバージョン"),
        new("zh-CN", "ui.text.hostsystemversion.label", "系统版本"),
        new("zh-HK", "ui.text.hostsystemversion.label", "系統版本"),

        new("en-US", "ui.text.hosttag.label", "Tag"),
        new("ja-JP", "ui.text.hosttag.label", "タグ"),
        new("zh-CN", "ui.text.hosttag.label", "标记"),
        new("zh-HK", "ui.text.hosttag.label", "標記"),

        new("en-US", "ui.text.hosttemperature.label", "Temperature"),
        new("ja-JP", "ui.text.hosttemperature.label", "温度"),
        new("zh-CN", "ui.text.hosttemperature.label", "温度"),
        new("zh-HK", "ui.text.hosttemperature.label", "溫度"),

        new("en-US", "ui.text.hosttempprobe.label", "Temperature probe"),
        new("ja-JP", "ui.text.hosttempprobe.label", "温度プローブ"),
        new("zh-CN", "ui.text.hosttempprobe.label", "温度探头"),
        new("zh-HK", "ui.text.hosttempprobe.label", "溫度探頭"),

        new("en-US", "ui.text.hosttimezone.label", "Time zone"),
        new("ja-JP", "ui.text.hosttimezone.label", "タイムゾーン"),
        new("zh-CN", "ui.text.hosttimezone.label", "时区"),
        new("zh-HK", "ui.text.hosttimezone.label", "時區"),

        new("en-US", "ui.text.hosttimezoneid.label", "Time zone ID"),
        new("ja-JP", "ui.text.hosttimezoneid.label", "タイムゾーン ID"),
        new("zh-CN", "ui.text.hosttimezoneid.label", "时区 ID"),
        new("zh-HK", "ui.text.hosttimezoneid.label", "時區 ID"),

        new("en-US", "ui.text.hosttype.label", "Type"),
        new("ja-JP", "ui.text.hosttype.label", "タイプ"),
        new("zh-CN", "ui.text.hosttype.label", "类型"),
        new("zh-HK", "ui.text.hosttype.label", "類型"),

        new("en-US", "ui.text.hostuilanguage.label", "UI culture"),
        new("ja-JP", "ui.text.hostuilanguage.label", "UI 言語"),
        new("zh-CN", "ui.text.hostuilanguage.label", "界面语言"),
        new("zh-HK", "ui.text.hostuilanguage.label", "界面語言"),

        new("en-US", "ui.text.hostunhealthy.label", "Unhealthy"),
        new("ja-JP", "ui.text.hostunhealthy.label", "異常"),
        new("zh-CN", "ui.text.hostunhealthy.label", "不健康"),
        new("zh-HK", "ui.text.hostunhealthy.label", "不健康"),

        new("en-US", "ui.text.hostuptime.label", "Uptime"),
        new("ja-JP", "ui.text.hostuptime.label", "稼働時間"),
        new("zh-CN", "ui.text.hostuptime.label", "运行时间"),
        new("zh-HK", "ui.text.hostuptime.label", "運行時間"),

        new("en-US", "ui.text.hostusercount.label", "User count"),
        new("ja-JP", "ui.text.hostusercount.label", "ユーザー数"),
        new("zh-CN", "ui.text.hostusercount.label", "用户数"),
        new("zh-HK", "ui.text.hostusercount.label", "用戶數"),

        new("en-US", "ui.text.hostuuid.label", "System UUID"),
        new("ja-JP", "ui.text.hostuuid.label", "システム UUID"),
        new("zh-CN", "ui.text.hostuuid.label", "系统 UUID"),
        new("zh-HK", "ui.text.hostuuid.label", "系統 UUID"),

        new("en-US", "ui.text.hostversion.label", "Version"),
        new("ja-JP", "ui.text.hostversion.label", "バージョン"),
        new("zh-CN", "ui.text.hostversion.label", "版本"),
        new("zh-HK", "ui.text.hostversion.label", "版本"),

        new("en-US", "ui.text.hostvirtualfree.label", "Available virtual memory"),
        new("ja-JP", "ui.text.hostvirtualfree.label", "空き仮想メモリ"),
        new("zh-CN", "ui.text.hostvirtualfree.label", "可用虚拟内存"),
        new("zh-HK", "ui.text.hostvirtualfree.label", "可用虛擬記憶體"),

        new("en-US", "ui.text.hostvirtualization.label", "Virtualization firmware"),
        new("ja-JP", "ui.text.hostvirtualization.label", "仮想化ファームウェア"),
        new("zh-CN", "ui.text.hostvirtualization.label", "虚拟化固件"),
        new("zh-HK", "ui.text.hostvirtualization.label", "虛擬化固件"),

        new("en-US", "ui.text.hostvirtualtotal.label", "Total virtual memory"),
        new("ja-JP", "ui.text.hostvirtualtotal.label", "仮想メモリ合計"),
        new("zh-CN", "ui.text.hostvirtualtotal.label", "虚拟内存总量"),
        new("zh-HK", "ui.text.hostvirtualtotal.label", "虛擬記憶體總量"),

        new("en-US", "ui.text.hostvoltageprobe.label", "Voltage probe"),
        new("ja-JP", "ui.text.hostvoltageprobe.label", "電圧プローブ"),
        new("zh-CN", "ui.text.hostvoltageprobe.label", "电压探头"),
        new("zh-HK", "ui.text.hostvoltageprobe.label", "電壓探頭"),

        new("en-US", "ui.text.hostvolume.label", "Volume label"),
        new("ja-JP", "ui.text.hostvolume.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.hostvolume.label", "卷标"),
        new("zh-HK", "ui.text.hostvolume.label", "卷標"),

        new("en-US", "ui.text.hostvolumeserial.label", "Volume serial"),
        new("ja-JP", "ui.text.hostvolumeserial.label", "ボリュームシリアル"),
        new("zh-CN", "ui.text.hostvolumeserial.label", "卷序列号"),
        new("zh-HK", "ui.text.hostvolumeserial.label", "卷序列號"),

        new("en-US", "ui.text.hostvram.label", "Video memory"),
        new("ja-JP", "ui.text.hostvram.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.hostvram.label", "显存"),
        new("zh-HK", "ui.text.hostvram.label", "顯存"),

        new("en-US", "ui.text.hostwarning.label", "Warning"),
        new("ja-JP", "ui.text.hostwarning.label", "警告"),
        new("zh-CN", "ui.text.hostwarning.label", "警告"),
        new("zh-HK", "ui.text.hostwarning.label", "警告"),

        new("en-US", "ui.text.hostwindowsdir.label", "Windows directory"),
        new("ja-JP", "ui.text.hostwindowsdir.label", "Windows ディレクトリ"),
        new("zh-CN", "ui.text.hostwindowsdir.label", "Windows 目录"),
        new("zh-HK", "ui.text.hostwindowsdir.label", "Windows 目錄"),

        new("en-US", "ui.text.hostworkgroup.label", "Workgroup"),
        new("ja-JP", "ui.text.hostworkgroup.label", "ワークグループ"),
        new("zh-CN", "ui.text.hostworkgroup.label", "工作组"),
        new("zh-HK", "ui.text.hostworkgroup.label", "工作組"),

        new("en-US", "ui.text.hostyear.label", "Year of manufacture"),
        new("ja-JP", "ui.text.hostyear.label", "製造年"),
        new("zh-CN", "ui.text.hostyear.label", "制造年份"),
        new("zh-HK", "ui.text.hostyear.label", "製造年份"),

        new("en-US", "ui.text.hours.label", " hours "),
        new("ja-JP", "ui.text.hours.label", " 時間 "),
        new("zh-CN", "ui.text.hours.label", " 小时 "),
        new("zh-HK", "ui.text.hours.label", " 小時 "),

        new("en-US", "ui.text.howtooperate.message", "How to operate"),
        new("ja-JP", "ui.text.howtooperate.message", "操作方法"),
        new("zh-CN", "ui.text.howtooperate.message", "操作方法"),
        new("zh-HK", "ui.text.howtooperate.message", "操作方法"),

        new("en-US", "ui.text.howtooperatecontainsspecialcharacter.invalid", "How to operate contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.id.label", "Primary key Id is invalid"),
        new("ja-JP", "ui.text.id.label", "主キー Id が無効です"),
        new("zh-CN", "ui.text.id.label", "主键 Id无效"),
        new("zh-HK", "ui.text.id.label", "主鍵 Id無效"),

        new("en-US", "ui.text.ignorewhenclosingprobeconnection.message", "Ignore when closing probe connection"),
        new("ja-JP", "ui.text.ignorewhenclosingprobeconnection.message", "プローブ接続を閉じるときに無視します"),
        new("zh-CN", "ui.text.ignorewhenclosingprobeconnection.message", "关闭探测连接时忽略"),
        new("zh-HK", "ui.text.ignorewhenclosingprobeconnection.message", "關閉探測連線時忽略"),

        new("en-US", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "Ignore when closing window: target may be closed"),
        new("ja-JP", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "ウィンドウを閉じるときに無視します: ターゲットが閉じられている可能性があります"),
        new("zh-CN", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "关闭窗口时忽略：目标可能已关闭"),
        new("zh-HK", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "關閉視窗時忽略：目標可能已關閉"),

        new("en-US", "ui.text.import.hint", "Import records from a file"),
        new("ja-JP", "ui.text.import.hint", "ファイルからレコードをインポート"),
        new("zh-CN", "ui.text.import.hint", "从文件导入记录"),
        new("zh-HK", "ui.text.import.hint", "從檔案匯入記錄"),

        new("en-US", "ui.text.import.label", "Import"),
        new("ja-JP", "ui.text.import.label", "インポート"),
        new("zh-CN", "ui.text.import.label", "导入"),
        new("zh-HK", "ui.text.import.label", "匯入"),

        new("en-US", "ui.text.importcanceled.message", "Import canceled"),
        new("ja-JP", "ui.text.importcanceled.message", "インポートがキャンセルされました"),
        new("zh-CN", "ui.text.importcanceled.message", "已取消导入"),
        new("zh-HK", "ui.text.importcanceled.message", "已取消匯入"),

        new("en-US", "ui.text.importcanceled2.message", "Import canceled."),
        new("ja-JP", "ui.text.importcanceled2.message", "インポートがキャンセルされました。"),
        new("zh-CN", "ui.text.importcanceled2.message", "已取消导入。"),
        new("zh-HK", "ui.text.importcanceled2.message", "已取消匯入。"),

        new("en-US", "ui.text.importcanceledculture.success", "Import canceledCulture。"),
        new("ja-JP", "ui.text.importcanceledculture.success", "言語のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledculture.success", "已取消导入语言。"),
        new("zh-HK", "ui.text.importcanceledculture.success", "已取消匯入語言。"),

        new("en-US", "ui.text.importcanceledtranslation.success", "Import canceledTranslation。"),
        new("ja-JP", "ui.text.importcanceledtranslation.success", "翻訳のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledtranslation.success", "已取消导入翻译。"),
        new("zh-HK", "ui.text.importcanceledtranslation.success", "已取消匯入翻譯。"),

        new("en-US", "ui.text.importdialogshowsfailedtitle.error", "Import dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.importdialogshowsfailedtitle.error", "インポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.importdialogshowsfailedtitle.error", "导入对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.importdialogshowsfailedtitle.error", "匯入對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.imported.message", "Imported"),
        new("ja-JP", "ui.text.imported.message", "インポート済み"),
        new("zh-CN", "ui.text.imported.message", "已导入"),
        new("zh-HK", "ui.text.imported.message", "已匯入"),

        new("en-US", "ui.text.importfailed.error", "Import failed"),
        new("ja-JP", "ui.text.importfailed.error", "インポートに失敗しました"),
        new("zh-CN", "ui.text.importfailed.error", "导入失败"),
        new("zh-HK", "ui.text.importfailed.error", "匯入失敗"),

        new("en-US", "ui.text.importfailed2.error", "Import failed:"),
        new("ja-JP", "ui.text.importfailed2.error", "インポートに失敗しました:"),
        new("zh-CN", "ui.text.importfailed2.error", "导入失败："),
        new("zh-HK", "ui.text.importfailed2.error", "匯入失敗："),

        new("en-US", "ui.text.importculture.label", "ImportCulture"),
        new("ja-JP", "ui.text.importculture.label", "言語をインポート"),
        new("zh-CN", "ui.text.importculture.label", "导入语言"),
        new("zh-HK", "ui.text.importculture.label", "匯入語言"),

        new("en-US", "ui.text.importculturefailed.error", "ImportCulturefailed"),
        new("ja-JP", "ui.text.importculturefailed.error", "言語のインポートに失敗しました"),
        new("zh-CN", "ui.text.importculturefailed.error", "导入语言失败"),
        new("zh-HK", "ui.text.importculturefailed.error", "匯入語言失敗"),

        new("en-US", "ui.text.importrecord.message", "Records"),
        new("ja-JP", "ui.text.importrecord.message", "件"),
        new("zh-CN", "ui.text.importrecord.message", "记录"),
        new("zh-HK", "ui.text.importrecord.message", "記錄"),

        new("en-US", "ui.text.importresults.message", "Import results"),
        new("ja-JP", "ui.text.importresults.message", "インポート結果"),
        new("zh-CN", "ui.text.importresults.message", "导入结果"),
        new("zh-HK", "ui.text.importresults.message", "匯入結果"),

        new("en-US", "ui.text.importtableheader.message", "Import table header"),
        new("ja-JP", "ui.text.importtableheader.message", "インポートテーブルヘッダー"),
        new("zh-CN", "ui.text.importtableheader.message", "导入表头第 "),
        new("zh-HK", "ui.text.importtableheader.message", "匯入表頭第 "),

        new("en-US", "ui.text.importtemplate.message", "Import template"),
        new("ja-JP", "ui.text.importtemplate.message", "テンプレートをインポートする"),
        new("zh-CN", "ui.text.importtemplate.message", "导入模板"),
        new("zh-HK", "ui.text.importtemplate.message", "匯入模板"),

        new("en-US", "ui.text.importtranslation.label", "ImportTranslation"),
        new("ja-JP", "ui.text.importtranslation.label", "翻訳をインポート"),
        new("zh-CN", "ui.text.importtranslation.label", "导入翻译"),
        new("zh-HK", "ui.text.importtranslation.label", "匯入翻譯"),

        new("en-US", "ui.text.importtranslationfailed.error", "ImportTranslationfailed"),
        new("ja-JP", "ui.text.importtranslationfailed.error", "翻訳のインポートに失敗しました"),
        new("zh-CN", "ui.text.importtranslationfailed.error", "导入翻译失败"),
        new("zh-HK", "ui.text.importtranslationfailed.error", "匯入翻譯失敗"),

        new("en-US", "ui.text.inboundcompletedsourcerecordsexpandedrec.success", "Inbound completed: source {sources.Count} records, expanded {rows.Count} records."),
        new("ja-JP", "ui.text.inboundcompletedsourcerecordsexpandedrec.success", "入庫処理完了：元 {sources.Count} 件、展開 {rows.Count} 件。"),
        new("zh-CN", "ui.text.inboundcompletedsourcerecordsexpandedrec.success", "入库处理完成：源 {sources.Count} 笔，展开 {rows.Count} 笔。"),
        new("zh-HK", "ui.text.inboundcompletedsourcerecordsexpandedrec.success", "入庫處理完成：源 {sources.Count} 筆，展開 {rows.Count} 筆。"),

        new("en-US", "ui.text.inbounddailyreport.message", "Inbound daily report"),
        new("ja-JP", "ui.text.inbounddailyreport.message", "入庫日報"),
        new("zh-CN", "ui.text.inbounddailyreport.message", "入库日报"),
        new("zh-HK", "ui.text.inbounddailyreport.message", "入庫日報"),

        new("en-US", "ui.text.inbounddatecontainsspecialcharacters.invalid", "Inbound date contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inbounddatecontainsspecialcharacters.invalid", "入庫日に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inbounddatecontainsspecialcharacters.invalid", "入库日期包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inbounddatecontainsspecialcharacters.invalid", "入庫日期包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inboundexpansionfield.message", "Inbound expansion field"),
        new("ja-JP", "ui.text.inboundexpansionfield.message", "入庫展開フィールド"),
        new("zh-CN", "ui.text.inboundexpansionfield.message", "入库展开字段"),
        new("zh-HK", "ui.text.inboundexpansionfield.message", "入庫展開字段"),

        new("en-US", "ui.text.inboundexpansionfieldcontainsspecial.invalid", "Inbound expansion field contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundexpansionfieldcontainsspecial.invalid", "入庫展開フィールドに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundexpansionfieldcontainsspecial.invalid", "入库展开字段包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundexpansionfieldcontainsspecial.invalid", "入庫展開字段包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inboundhostip.message", "Inbound host IP"),
        new("ja-JP", "ui.text.inboundhostip.message", "入庫ホスト IP"),
        new("zh-CN", "ui.text.inboundhostip.message", "入库主机 IP"),
        new("zh-HK", "ui.text.inboundhostip.message", "入庫主機 IP"),

        new("en-US", "ui.text.inboundhostipcontainsspecialcharacte.invalid", "Inbound host IP contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundhostipcontainsspecialcharacte.invalid", "入庫ホスト IPに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundhostipcontainsspecialcharacte.invalid", "入库主机 IP包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundhostipcontainsspecialcharacte.invalid", "入庫主機 IP包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inboundhostmac.message", "Inbound host MAC"),
        new("ja-JP", "ui.text.inboundhostmac.message", "入庫ホスト MAC"),
        new("zh-CN", "ui.text.inboundhostmac.message", "入库主机 MAC"),
        new("zh-HK", "ui.text.inboundhostmac.message", "入庫主機 MAC"),

        new("en-US", "ui.text.inboundhostmaccontainsspecialcharact.invalid", "Inbound host MAC contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundhostmaccontainsspecialcharact.invalid", "入庫ホスト MACに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundhostmaccontainsspecialcharact.invalid", "入库主机 MAC包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundhostmaccontainsspecialcharact.invalid", "入庫主機 MAC包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inboundhostname.message", "Inbound host name"),
        new("ja-JP", "ui.text.inboundhostname.message", "入庫ホスト名"),
        new("zh-CN", "ui.text.inboundhostname.message", "入库主机名"),
        new("zh-HK", "ui.text.inboundhostname.message", "入庫主機名"),

        new("en-US", "ui.text.inboundhostnamecontainsspecialcharac.invalid", "Inbound host name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundhostnamecontainsspecialcharac.invalid", "入庫ホスト名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundhostnamecontainsspecialcharac.invalid", "入库主机名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundhostnamecontainsspecialcharac.invalid", "入庫主機名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inboundlock.message", "Inbound lock"),
        new("ja-JP", "ui.text.inboundlock.message", "入庫ロック"),
        new("zh-CN", "ui.text.inboundlock.message", "入库锁定"),
        new("zh-HK", "ui.text.inboundlock.message", "入庫鎖定"),

        new("en-US", "ui.text.inboundprocessingfailed.error", "Inbound processing failed"),
        new("ja-JP", "ui.text.inboundprocessingfailed.error", "入庫処理に失敗しました"),
        new("zh-CN", "ui.text.inboundprocessingfailed.error", "入库处理失败"),
        new("zh-HK", "ui.text.inboundprocessingfailed.error", "入庫處理失敗"),

        new("en-US", "ui.text.inboundprocessingfailed2.error", "Inbound processing failed:"),
        new("ja-JP", "ui.text.inboundprocessingfailed2.error", "入庫処理に失敗しました："),
        new("zh-CN", "ui.text.inboundprocessingfailed2.error", "入库处理失败："),
        new("zh-HK", "ui.text.inboundprocessingfailed2.error", "入庫處理失敗："),

        new("en-US", "ui.text.inboundquantity.message", "Inbound quantity"),
        new("ja-JP", "ui.text.inboundquantity.message", "入庫数量"),
        new("zh-CN", "ui.text.inboundquantity.message", "入库数量"),
        new("zh-HK", "ui.text.inboundquantity.message", "入庫數量"),

        new("en-US", "ui.text.inboundscanandsubmit.message", "Inbound scan and submit"),
        new("ja-JP", "ui.text.inboundscanandsubmit.message", "入庫スキャンの送信"),
        new("zh-CN", "ui.text.inboundscanandsubmit.message", "入库扫描提交"),
        new("zh-HK", "ui.text.inboundscanandsubmit.message", "入庫掃描提交"),

        new("en-US", "ui.text.inboundseriallist.message", "Inbound serial list"),
        new("ja-JP", "ui.text.inboundseriallist.message", "入庫シリアル一覧"),
        new("zh-CN", "ui.text.inboundseriallist.message", "入库序号清单"),
        new("zh-HK", "ui.text.inboundseriallist.message", "入庫序號清單"),

        new("en-US", "ui.text.inboundserialnumberprocessing.message", "Inbound serial number processing"),
        new("ja-JP", "ui.text.inboundserialnumberprocessing.message", "入庫番号の処理"),
        new("zh-CN", "ui.text.inboundserialnumberprocessing.message", "入库序号处理"),
        new("zh-HK", "ui.text.inboundserialnumberprocessing.message", "入庫序號處理"),

        new("en-US", "ui.text.inboundsystemidentification.message", "Inbound system identification"),
        new("ja-JP", "ui.text.inboundsystemidentification.message", "入庫システム識別"),
        new("zh-CN", "ui.text.inboundsystemidentification.message", "入库系统标识"),
        new("zh-HK", "ui.text.inboundsystemidentification.message", "入庫系統標識"),

        new("en-US", "ui.text.inboundsystemidentificationcontainss.invalid", "Inbound system identification contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundsystemidentificationcontainss.invalid", "入庫システム識別に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundsystemidentificationcontainss.invalid", "入库系统标识包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundsystemidentificationcontainss.invalid", "入庫系統標識包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inbounduser.message", "Inbound user"),
        new("ja-JP", "ui.text.inbounduser.message", "入庫ユーザー"),
        new("zh-CN", "ui.text.inbounduser.message", "入库用户"),
        new("zh-HK", "ui.text.inbounduser.message", "入庫用戶"),

        new("en-US", "ui.text.inboundusercontainsspecialcharacters.invalid", "Inbound user contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inboundusercontainsspecialcharacters.invalid", "入庫ユーザーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inboundusercontainsspecialcharacters.invalid", "入库用户包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inboundusercontainsspecialcharacters.invalid", "入庫用戶包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.initialization.message", "Initialization"),
        new("ja-JP", "ui.text.initialization.message", "初期化"),
        new("zh-CN", "ui.text.initialization.message", "初始化"),
        new("zh-HK", "ui.text.initialization.message", "初始化"),

        new("en-US", "ui.text.initializedatabase.hint", "Choose whether to initialize the database on startup"),
        new("ja-JP", "ui.text.initializedatabase.hint", "起動時にデータベースを初期化するかを選択"),
        new("zh-CN", "ui.text.initializedatabase.hint", "选择启动时是否初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.hint", "選擇啟動時是否初始化資料庫"),

        new("en-US", "ui.text.initializedatabase.label", "Initialize database"),
        new("ja-JP", "ui.text.initializedatabase.label", "データベースを初期化"),
        new("zh-CN", "ui.text.initializedatabase.label", "初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.label", "初始化資料庫"),

        new("en-US", "ui.text.installlocation.message", "Install location"),
        new("ja-JP", "ui.text.installlocation.message", "インストール場所"),
        new("zh-CN", "ui.text.installlocation.message", "安装位置"),
        new("zh-HK", "ui.text.installlocation.message", "安裝位置"),

        new("en-US", "ui.text.insufficientmemoryavailablepreflightrequ.message", "Insufficient memory available (preflight requires ~{megabytes} MiB), aborted to prevent memory overflow."),
        new("ja-JP", "ui.text.insufficientmemoryavailablepreflightrequ.message", "使用可能なメモリが不足しています（プレチェックには約{megabytes} MiBが必要です）。メモリオーバーフローを防ぐために中止されました。"),
        new("zh-CN", "ui.text.insufficientmemoryavailablepreflightrequ.message", "可用内存不足（预检需要约 {megabytes} MiB），已中止以防内存溢出。"),
        new("zh-HK", "ui.text.insufficientmemoryavailablepreflightrequ.message", "可用記憶體不足（預檢需要約 {megabytes} MiB），已中止以防記憶體溢出。"),

        new("en-US", "ui.text.insufficientmemoryoperationabortedplease.message", "Insufficient memory, operation aborted. Please close other programs and try again, or reduce the amount of TXT data before operating again."),
        new("ja-JP", "ui.text.insufficientmemoryoperationabortedplease.message", "メモリ不足のため、操作が中止されました。他のプログラムを終了してからもう一度お試しいただくか、TXTデータの量を減らしてから操作してください。"),
        new("zh-CN", "ui.text.insufficientmemoryoperationabortedplease.message", "内存不足，操作已中止。请关闭其他程序后重试，或减少 TXT 数据量后再操作。"),
        new("zh-HK", "ui.text.insufficientmemoryoperationabortedplease.message", "記憶體不足，操作已中止。請關閉其他程式後重試，或減少 TXT 資料量後再操作。"),

        new("en-US", "ui.text.insufficientnumberofrowsandcolumns.fragment", "Insufficient number of rows and columns."),
        new("ja-JP", "ui.text.insufficientnumberofrowsandcolumns.fragment", "行と列の数が不十分です。"),
        new("zh-CN", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列数不足。"),
        new("zh-HK", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列數不足。"),

        new("en-US", "ui.text.insufficientperms.message", "Insufficient Perms"),
        new("ja-JP", "ui.text.insufficientperms.message", "権限が不足しています"),
        new("zh-CN", "ui.text.insufficientperms.message", "权限不足"),
        new("zh-HK", "ui.text.insufficientperms.message", "權限不足"),

        new("en-US", "ui.text.interfacenotcaptured.message", "Interface not captured"),
        new("ja-JP", "ui.text.interfacenotcaptured.message", "画面がキャプチャされていません"),
        new("zh-CN", "ui.text.interfacenotcaptured.message", "界面未捕获"),
        new("zh-HK", "ui.text.interfacenotcaptured.message", "界面未捕獲"),

        new("en-US", "ui.text.intotal.message", "Total"),
        new("ja-JP", "ui.text.intotal.message", "合計"),
        new("zh-CN", "ui.text.intotal.message", "共有"),
        new("zh-HK", "ui.text.intotal.message", "共有"),

        new("en-US", "ui.text.ip.invalid", "Created IP contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ip.invalid", "作成 IPに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ip.invalid", "创建 IP包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ip.invalid", "建立 IP包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ip20.invalid", "Outbound host IP cannot exceed 20 characters"),
        new("ja-JP", "ui.text.ip20.invalid", "出庫ホスト IPは20文字を超えることはできません"),
        new("zh-CN", "ui.text.ip20.invalid", "出库主机 IP长度不能超过20个字符"),
        new("zh-HK", "ui.text.ip20.invalid", "出庫主機 IP長度不能超過20個字元"),

        new("en-US", "ui.text.ip200.invalid", "Created IP cannot exceed 200 characters"),
        new("ja-JP", "ui.text.ip200.invalid", "作成 IPは200文字を超えることはできません"),
        new("zh-CN", "ui.text.ip200.invalid", "创建 IP长度不能超过200个字符"),
        new("zh-HK", "ui.text.ip200.invalid", "建立 IP長度不能超過200個字元"),

        new("en-US", "ui.text.ip202.invalid", "Inbound host IP cannot exceed 20 characters"),
        new("ja-JP", "ui.text.ip202.invalid", "入庫ホスト IPは20文字を超えることはできません"),
        new("zh-CN", "ui.text.ip202.invalid", "入库主机 IP长度不能超过20个字符"),
        new("zh-HK", "ui.text.ip202.invalid", "入庫主機 IP長度不能超過20個字元"),

        new("en-US", "ui.text.itcannotberecoveredafterdeletion.fragment", "? It cannot be recovered after deletion."),
        new("ja-JP", "ui.text.itcannotberecoveredafterdeletion.fragment", "?削除後は復元できません。"),
        new("zh-CN", "ui.text.itcannotberecoveredafterdeletion.fragment", " ？删除后不可恢复。"),
        new("zh-HK", "ui.text.itcannotberecoveredafterdeletion.fragment", " ？刪除後不可恢復。"),

        new("en-US", "ui.text.thisitemhasalreadybeenshippedoutunlockth.error", "This item has already been shipped out. Unlock the error first."),
        new("ja-JP", "ui.text.thisitemhasalreadybeenshippedoutunlockth.error", "既に倉庫から出荷されています。エラーを解除する必要があります。"),
        new("zh-CN", "ui.text.thisitemhasalreadybeenshippedoutunlockth.error", "已经出库，错误需解锁。"),
        new("zh-HK", "ui.text.thisitemhasalreadybeenshippedoutunlockth.error", "已經出庫，錯誤需解鎖。"),

        new("en-US", "ui.text.japanese.message", "Japanese"),
        new("ja-JP", "ui.text.japanese.message", "日本語"),
        new("zh-CN", "ui.text.japanese.message", "日语"),
        new("zh-HK", "ui.text.japanese.message", "日語"),

        new("en-US", "ui.text.jump.message", "Jump"),
        new("ja-JP", "ui.text.jump.message", "ジャンプ"),
        new("zh-CN", "ui.text.jump.message", "跳转"),
        new("zh-HK", "ui.text.jump.message", "跳轉"),

        new("en-US", "ui.text.jumptospecifiedpage.message", "Jump to specified page"),
        new("ja-JP", "ui.text.jumptospecifiedpage.message", "指定されたページにジャンプする"),
        new("zh-CN", "ui.text.jumptospecifiedpage.message", "跳转到指定页"),
        new("zh-HK", "ui.text.jumptospecifiedpage.message", "跳轉到指定頁"),

        new("en-US", "ui.text.keywords.message", "Keywords"),
        new("ja-JP", "ui.text.keywords.message", "キーワード"),
        new("zh-CN", "ui.text.keywords.message", "关键字"),
        new("zh-HK", "ui.text.keywords.message", "關鍵字"),

        new("en-US", "ui.text.labelexportedrowscountrecordsfilepath.success", "{label} exported: {rows.Count} records → {file.Path}"),
        new("ja-JP", "ui.text.labelexportedrowscountrecordsfilepath.success", "{label}のエクスポート成功：{rows.Count} 件 → {file.Path}"),
        new("zh-CN", "ui.text.labelexportedrowscountrecordsfilepath.success", "{label}导出成功：{rows.Count} 笔 → {file.Path}"),
        new("zh-HK", "ui.text.labelexportedrowscountrecordsfilepath.success", "{label}匯出成功：{rows.Count} 筆 → {file.Path}"),

        new("en-US", "ui.text.labelexportfailed.error", "{label}Export failed"),
        new("ja-JP", "ui.text.labelexportfailed.error", "{label}エクスポートに失敗しました"),
        new("zh-CN", "ui.text.labelexportfailed.error", "{label}导出失败"),
        new("zh-HK", "ui.text.labelexportfailed.error", "{label}匯出失敗"),

        new("en-US", "ui.text.labelexportfailed2.error", "{label}Export failed:"),
        new("ja-JP", "ui.text.labelexportfailed2.error", "{label}エクスポートに失敗しました:"),
        new("zh-CN", "ui.text.labelexportfailed2.error", "{label}导出失败："),
        new("zh-HK", "ui.text.labelexportfailed2.error", "{label}匯出失敗："),

        new("en-US", "ui.text.labelexportsuccessful.success", "{label}Export successful"),
        new("ja-JP", "ui.text.labelexportsuccessful.success", "{label}エクスポートに成功しました"),
        new("zh-CN", "ui.text.labelexportsuccessful.success", "{label}导出成功"),
        new("zh-HK", "ui.text.labelexportsuccessful.success", "{label}匯出成功"),

        new("en-US", "ui.text.labelperiodtexttargetcountrecords.message", "{label} {periodText}: {target.Count} records."),
        new("ja-JP", "ui.text.labelperiodtexttargetcountrecords.message", "{label} {periodText}：{target.Count} 件。"),
        new("zh-CN", "ui.text.labelperiodtexttargetcountrecords.message", "{label} {periodText}：{target.Count} 笔。"),
        new("zh-HK", "ui.text.labelperiodtexttargetcountrecords.message", "{label} {periodText}：{target.Count} 筆。"),

        new("en-US", "ui.text.labelskipnotfoundfile.message", "{Label}Skip: Not found {File}"),
        new("ja-JP", "ui.text.labelskipnotfoundfile.message", "{Label}スキップ: 見つかりません {File}"),
        new("zh-CN", "ui.text.labelskipnotfoundfile.message", "{Label}跳过：未找到 {File}"),
        new("zh-HK", "ui.text.labelskipnotfoundfile.message", "{Label}跳過：未找到 {File}"),

        new("en-US", "ui.text.culture.title", "Localization culture"),
        new("ja-JP", "ui.text.culture.title", "ローカライズ言語"),
        new("zh-CN", "ui.text.culture.title", "本地化语言"),
        new("zh-HK", "ui.text.culture.title", "本地化語言"),

        new("en-US", "ui.text.culture2.message", "Culture:"),
        new("ja-JP", "ui.text.culture2.message", "言語："),
        new("zh-CN", "ui.text.culture2.message", "语言："),
        new("zh-HK", "ui.text.culture2.message", "語言："),

        new("en-US", "ui.text.cultureandtranslation.hint", "Open localization and translation"),
        new("ja-JP", "ui.text.cultureandtranslation.hint", "ローカライズと言語翻訳を開く"),
        new("zh-CN", "ui.text.cultureandtranslation.hint", "打开本地化与翻译"),
        new("zh-HK", "ui.text.cultureandtranslation.hint", "開啟本地化與翻譯"),

        new("en-US", "ui.text.cultureandtranslation.menu", "Localization"),
        new("ja-JP", "ui.text.cultureandtranslation.menu", "ローカライズ"),
        new("zh-CN", "ui.text.cultureandtranslation.menu", "本地化"),
        new("zh-HK", "ui.text.cultureandtranslation.menu", "本地化"),

        new("en-US", "ui.text.culturecode.invalid", "Culture code format is invalid."),
        new("ja-JP", "ui.text.culturecode.invalid", "言語コードの形式が正しくありません。"),
        new("zh-CN", "ui.text.culturecode.invalid", "语言代码格式不正确。"),
        new("zh-HK", "ui.text.culturecode.invalid", "語言代碼格式不正確。"),

        new("en-US", "ui.text.culturecode.label", "Culture Code"),
        new("ja-JP", "ui.text.culturecode.label", "言語コード"),
        new("zh-CN", "ui.text.culturecode.label", "语言代码"),
        new("zh-HK", "ui.text.culturecode.label", "語言代碼"),

        new("en-US", "ui.text.culturecode.placeholder", "Culture code"),
        new("ja-JP", "ui.text.culturecode.placeholder", "言語コード"),
        new("zh-CN", "ui.text.culturecode.placeholder", "语言代码"),
        new("zh-HK", "ui.text.culturecode.placeholder", "語言代碼"),

        new("en-US", "ui.text.culturecodeandnamecannotbeempty.required", "Culture code and name cannot be empty."),
        new("ja-JP", "ui.text.culturecodeandnamecannotbeempty.required", "言語コードと名称は空にできません。"),
        new("zh-CN", "ui.text.culturecodeandnamecannotbeempty.required", "语言代码和名称不能为空。"),
        new("zh-HK", "ui.text.culturecodeandnamecannotbeempty.required", "語言代碼和名稱不能為空。"),

        new("en-US", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "Culture code and translation key cannot be empty."),
        new("ja-JP", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "言語コードと翻訳キーは空にできません。"),
        new("zh-CN", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "语言代码和翻译键不能为空。"),
        new("zh-HK", "ui.text.culturecodeandtranslationkeycannotbeempty.required", "語言代碼和翻譯鍵不能為空。"),

        new("en-US", "ui.text.culturecodecontainsspecialcharacter.invalid", "Culture code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.culturecodecontainsspecialcharacter.invalid", "言語コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.culturecodecontainsspecialcharacter.invalid", "语言代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.culturecodecontainsspecialcharacter.invalid", "語言代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureicon.label", "Culture Icon"),
        new("ja-JP", "ui.text.cultureicon.label", "言語アイコン"),
        new("zh-CN", "ui.text.cultureicon.label", "语言图标"),
        new("zh-HK", "ui.text.cultureicon.label", "語言圖示"),

        new("en-US", "ui.text.cultureiconcontainsspecialcharacter.invalid", "Culture icon contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.cultureiconcontainsspecialcharacter.invalid", "言語アイコンに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.cultureiconcontainsspecialcharacter.invalid", "语言图标包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.cultureiconcontainsspecialcharacter.invalid", "語言圖示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureinformationtable.message", "Culture information table"),
        new("ja-JP", "ui.text.cultureinformationtable.message", "言語情報表"),
        new("zh-CN", "ui.text.cultureinformationtable.message", "语言信息表"),
        new("zh-HK", "ui.text.cultureinformationtable.message", "語言資訊表"),

        new("en-US", "ui.text.culturename.invalid", "Culture name format is invalid."),
        new("ja-JP", "ui.text.culturename.invalid", "言語名の形式が正しくありません。"),
        new("zh-CN", "ui.text.culturename.invalid", "语言名称格式不正确。"),
        new("zh-HK", "ui.text.culturename.invalid", "語言名稱格式不正確。"),

        new("en-US", "ui.text.culturename.label", "Culture name"),
        new("ja-JP", "ui.text.culturename.label", "言語名"),
        new("zh-CN", "ui.text.culturename.label", "语言名称"),
        new("zh-HK", "ui.text.culturename.label", "語言名稱"),

        new("en-US", "ui.text.culturenamecontainsspecialcharacter.invalid", "Culture name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.culturenamecontainsspecialcharacter.invalid", "言語名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.culturenamecontainsspecialcharacter.invalid", "语言名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.culturenamecontainsspecialcharacter.invalid", "語言名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.culturenotavailable.message", "Culture not available:"),
        new("ja-JP", "ui.text.culturenotavailable.message", "利用できない言語："),
        new("zh-CN", "ui.text.culturenotavailable.message", "语言不可用："),
        new("zh-HK", "ui.text.culturenotavailable.message", "語言不可用："),

        new("en-US", "ui.text.culturerecords.fragment", " culture records."),
        new("ja-JP", "ui.text.culturerecords.fragment", " 件の言語。"),
        new("zh-CN", "ui.text.culturerecords.fragment", " 条语言。"),
        new("zh-HK", "ui.text.culturerecords.fragment", " 條語言。"),

        new("en-US", "ui.text.culturerecordsirreversible.fragment", " culture records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.culturerecordsirreversible.fragment", " 件の言語を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.culturerecordsirreversible.fragment", " 条语言？删除后不可恢复。"),
        new("zh-HK", "ui.text.culturerecordsirreversible.fragment", " 條語言？刪除後不可恢復。"),

        new("en-US", "ui.text.culturetemplate.message", "Culture template"),
        new("ja-JP", "ui.text.culturetemplate.message", "言語テンプレート"),
        new("zh-CN", "ui.text.culturetemplate.message", "语言模板"),
        new("zh-HK", "ui.text.culturetemplate.message", "語言模板"),

        new("en-US", "ui.text.lastpage.hint", "Go to the last page"),
        new("ja-JP", "ui.text.lastpage.hint", "最後のページへ移動"),
        new("zh-CN", "ui.text.lastpage.hint", "转到最后一页"),
        new("zh-HK", "ui.text.lastpage.hint", "轉到最後一頁"),

        new("en-US", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "Keep the production line on the customer's takt."),
        new("ja-JP", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "生産ラインを顧客のタクトに合わせる。"),
        new("zh-CN", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "让产线，踩准客户的节拍。"),
        new("zh-HK", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "讓產線，踩準客戶的節拍。"),
        new("en-US", "ui.text.licensestatus.hint", "View the current license status"),
        new("ja-JP", "ui.text.licensestatus.hint", "現在のライセンス状態を表示"),
        new("zh-CN", "ui.text.licensestatus.hint", "查看当前许可状态"),
        new("zh-HK", "ui.text.licensestatus.hint", "查看目前許可狀態"),

        new("en-US", "ui.text.licensestatus.message", "License status"),
        new("ja-JP", "ui.text.licensestatus.message", "ライセンス状態"),
        new("zh-CN", "ui.text.licensestatus.message", "许可状态"),
        new("zh-HK", "ui.text.licensestatus.message", "許可狀態"),

        new("en-US", "ui.text.licensestatusauthorizedforlocalinstallat.message", "License status: Authorized (for local installation and use)"),
        new("ja-JP", "ui.text.licensestatusauthorizedforlocalinstallat.message", "ライセンス状態：ライセンス供与済み（本機にインストールして使用）"),
        new("zh-CN", "ui.text.licensestatusauthorizedforlocalinstallat.message", "许可状态：已授权（本机安装使用）"),
        new("zh-HK", "ui.text.licensestatusauthorizedforlocalinstallat.message", "許可狀態：已授權（本機安裝使用）"),

        new("en-US", "ui.text.licensetypeproprietarylicense.message", "License Type: Proprietary License"),
        new("ja-JP", "ui.text.licensetypeproprietarylicense.message", "ライセンスの種類：独占的ライセンス"),
        new("zh-CN", "ui.text.licensetypeproprietarylicense.message", "许可类型：专有许可"),
        new("zh-HK", "ui.text.licensetypeproprietarylicense.message", "許可類型：專有許可"),

        new("en-US", "ui.text.light.message", "Light"),
        new("ja-JP", "ui.text.light.message", "ライト"),
        new("zh-CN", "ui.text.light.message", "明亮"),
        new("zh-HK", "ui.text.light.message", "明亮"),
        new("en-US", "ui.text.linenumber.message", "Row"),
        new("ja-JP", "ui.text.linenumber.message", "Row"),
        new("zh-CN", "ui.text.linenumber.message", "行号"),
        new("zh-HK", "ui.text.linenumber.message", "行號"),

        new("en-US", "ui.text.listofwarehousingserialnumbersxlsx.message", "_List of warehousing serial numbers.xlsx"),
        new("ja-JP", "ui.text.listofwarehousingserialnumbersxlsx.message", "_倉庫連番一覧.xlsx"),
        new("zh-CN", "ui.text.listofwarehousingserialnumbersxlsx.message", "_入库序号清单.xlsx"),
        new("zh-HK", "ui.text.listofwarehousingserialnumbersxlsx.message", "_入庫序號清單.xlsx"),

        new("en-US", "ui.text.loadedroleperms.message", "Loaded Role Menuss:"),
        new("ja-JP", "ui.text.loadedroleperms.message", "ロールメニューが読み込まれました："),
        new("zh-CN", "ui.text.loadedroleperms.message", "已载入角色菜单："),
        new("zh-HK", "ui.text.loadedroleperms.message", "已載入角色選單："),

        new("en-US", "ui.text.loaddatabaseconfigfailed.error", "Failed to load database settings"),
        new("ja-JP", "ui.text.loaddatabaseconfigfailed.error", "データベース設定の読み込みに失敗しました"),
        new("zh-CN", "ui.text.loaddatabaseconfigfailed.error", "读取数据库配置失败"),
        new("zh-HK", "ui.text.loaddatabaseconfigfailed.error", "讀取資料庫設定失敗"),

        new("en-US", "ui.text.loading.status", "Loading"),
        new("ja-JP", "ui.text.loading.status", "読み込み中"),
        new("zh-CN", "ui.text.loading.status", "正在加载"),
        new("zh-HK", "ui.text.loading.status", "正在載入"),

        new("en-US", "ui.text.localname.label", "Local name"),
        new("ja-JP", "ui.text.localname.label", "ローカル名"),
        new("zh-CN", "ui.text.localname.label", "本地名称"),
        new("zh-HK", "ui.text.localname.label", "本地名稱"),

        new("en-US", "ui.text.localnamecontainsspecialcharacterspl.invalid", "Local name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.localnamecontainsspecialcharacterspl.invalid", "ローカル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.logcontent.label", "Log content"),
        new("ja-JP", "ui.text.logcontent.label", "ログ内容"),
        new("zh-CN", "ui.text.logcontent.label", "日志内容"),
        new("zh-HK", "ui.text.logcontent.label", "日誌內容"),

        new("en-US", "ui.text.logfile.label", "Log file"),
        new("ja-JP", "ui.text.logfile.label", "ログファイル"),
        new("zh-CN", "ui.text.logfile.label", "日志文件"),
        new("zh-HK", "ui.text.logfile.label", "日誌檔案"),

        new("en-US", "ui.text.loginfailed.error", "Login failed"),
        new("ja-JP", "ui.text.loginfailed.error", "ログインに失敗しました"),
        new("zh-CN", "ui.text.loginfailed.error", "登录失败"),
        new("zh-HK", "ui.text.loginfailed.error", "登入失敗"),

        new("en-US", "ui.text.loginpagecanceled.message", "Login page canceled"),
        new("ja-JP", "ui.text.loginpagecanceled.message", "ログインページがキャンセルされました"),
        new("zh-CN", "ui.text.loginpagecanceled.message", "登录页取消"),
        new("zh-HK", "ui.text.loginpagecanceled.message", "登入頁取消"),

        new("en-US", "ui.text.loginpagelogin.message", "Login page login"),
        new("ja-JP", "ui.text.loginpagelogin.message", "ログインページへのログイン"),
        new("zh-CN", "ui.text.loginpagelogin.message", "登录页登录"),
        new("zh-HK", "ui.text.loginpagelogin.message", "登入頁登入"),

        new("en-US", "ui.text.loginpagesystemuser.message", "Login page system user"),
        new("ja-JP", "ui.text.loginpagesystemuser.message", "ログインページのシステムユーザー"),
        new("zh-CN", "ui.text.loginpagesystemuser.message", "登录页系统用户"),
        new("zh-HK", "ui.text.loginpagesystemuser.message", "登入頁系統用戶"),

        new("en-US", "ui.text.loginpagesystemuserprompts.message", "Login page system user prompts"),
        new("ja-JP", "ui.text.loginpagesystemuserprompts.message", "ログインページのシステムユーザープロンプト"),
        new("zh-CN", "ui.text.loginpagesystemuserprompts.message", "登录页系统用户提示"),
        new("zh-HK", "ui.text.loginpagesystemuserprompts.message", "登入頁系統用戶提示"),

        new("en-US", "ui.text.loginpageusername.message", "Login page user code"),
        new("ja-JP", "ui.text.loginpageusername.message", "ログインページのユーザーコード"),
        new("zh-CN", "ui.text.loginpageusername.message", "登录页用户编码"),
        new("zh-HK", "ui.text.loginpageusername.message", "登入頁用戶編碼"),

        new("en-US", "ui.text.loginpageusernameplaceholder.message", "Login page user code placeholder"),
        new("ja-JP", "ui.text.loginpageusernameplaceholder.message", "ログインページのユーザーコードのプレースホルダー"),
        new("zh-CN", "ui.text.loginpageusernameplaceholder.message", "登录页用户编码占位"),
        new("zh-HK", "ui.text.loginpageusernameplaceholder.message", "登入頁用戶編碼佔位"),

        new("en-US", "ui.text.loginpageusernameprompt.message", "Login page user code prompt"),
        new("ja-JP", "ui.text.loginpageusernameprompt.message", "ログインページのユーザーコードプロンプト"),
        new("zh-CN", "ui.text.loginpageusernameprompt.message", "登录页用户编码提示"),
        new("zh-HK", "ui.text.loginpageusernameprompt.message", "登入頁用戶編碼提示"),

        new("en-US", "ui.text.loginpagewelcome.message", "Login page welcome"),
        new("ja-JP", "ui.text.loginpagewelcome.message", "ログインページへようこそ"),
        new("zh-CN", "ui.text.loginpagewelcome.message", "登录页欢迎"),
        new("zh-HK", "ui.text.loginpagewelcome.message", "登入頁歡迎"),

        new("en-US", "ui.text.loginsuccessful.success", "Login successful"),
        new("ja-JP", "ui.text.loginsuccessful.success", "ログイン成功"),
        new("zh-CN", "ui.text.loginsuccessful.success", "登录成功"),
        new("zh-HK", "ui.text.loginsuccessful.success", "登入成功"),

        new("en-US", "ui.text.logintaktbrandproductname.message", "Login — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.logintaktbrandproductname.message", "ログイン — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.logintaktbrandproductname.message", "登录 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.logintaktbrandproductname.message", "登入 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.loginwindowtitle.message", "Login window title"),
        new("ja-JP", "ui.text.loginwindowtitle.message", "ログインウィンドウのタイトル"),
        new("zh-CN", "ui.text.loginwindowtitle.message", "登录窗标题"),
        new("zh-HK", "ui.text.loginwindowtitle.message", "登入窗標題"),

        new("en-US", "ui.text.logkeyword.placeholder", "Log keyword"),
        new("ja-JP", "ui.text.logkeyword.placeholder", "ログキーワード"),
        new("zh-CN", "ui.text.logkeyword.placeholder", "日志关键字"),
        new("zh-HK", "ui.text.logkeyword.placeholder", "日誌關鍵字"),

        new("en-US", "ui.text.loglevel.label", "Log level"),
        new("ja-JP", "ui.text.loglevel.label", "ログレベル"),
        new("zh-CN", "ui.text.loglevel.label", "日志级别"),
        new("zh-HK", "ui.text.loglevel.label", "日誌級別"),

        new("en-US", "ui.text.loglevelcontainsspecialcharactersple.invalid", "Log level contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.loglevelcontainsspecialcharactersple.invalid", "ログレベルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日志级别包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日誌級別包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.logsqueryfailed.error", "Logs query failed："),
        new("ja-JP", "ui.text.logsqueryfailed.error", "システムログの検索に失敗しました："),
        new("zh-CN", "ui.text.logsqueryfailed.error", "系统日志查询失败："),
        new("zh-HK", "ui.text.logsqueryfailed.error", "系統日誌查詢失敗："),

        new("en-US", "ui.text.mac.invalid", "Active NIC MAC contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.mac.invalid", "現在の有効 NIC MACに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.mac.invalid", "当前激活网卡 MAC包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.mac.invalid", "目前激活網卡 MAC包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mac.label", "MAC"),
        new("ja-JP", "ui.text.mac.label", "MAC"),
        new("zh-CN", "ui.text.mac.label", "MAC"),
        new("zh-HK", "ui.text.mac.label", "MAC"),
        new("en-US", "ui.text.mac100.invalid", "Active NIC MAC cannot exceed 100 characters"),
        new("ja-JP", "ui.text.mac100.invalid", "現在の有効 NIC MACは100文字を超えることはできません"),
        new("zh-CN", "ui.text.mac100.invalid", "当前激活网卡 MAC长度不能超过100个字符"),
        new("zh-HK", "ui.text.mac100.invalid", "目前激活網卡 MAC長度不能超過100個字元"),

        new("en-US", "ui.text.mac20.invalid", "Outbound host MAC cannot exceed 20 characters"),
        new("ja-JP", "ui.text.mac20.invalid", "出庫ホスト MACは20文字を超えることはできません"),
        new("zh-CN", "ui.text.mac20.invalid", "出库主机 MAC长度不能超过20个字符"),
        new("zh-HK", "ui.text.mac20.invalid", "出庫主機 MAC長度不能超過20個字元"),

        new("en-US", "ui.text.mac202.invalid", "Inbound host MAC cannot exceed 20 characters"),
        new("ja-JP", "ui.text.mac202.invalid", "入庫ホスト MACは20文字を超えることはできません"),
        new("zh-CN", "ui.text.mac202.invalid", "入库主机 MAC长度不能超过20个字符"),
        new("zh-HK", "ui.text.mac202.invalid", "入庫主機 MAC長度不能超過20個字元"),

        new("en-US", "ui.text.macaddress.message", "MAC address"),
        new("ja-JP", "ui.text.macaddress.message", "MACアドレス"),
        new("zh-CN", "ui.text.macaddress.message", "MAC地址"),
        new("zh-HK", "ui.text.macaddress.message", "MAC地址"),

        new("en-US", "ui.text.machine.message", "Machine:"),
        new("ja-JP", "ui.text.machine.message", "マシン:"),
        new("zh-CN", "ui.text.machine.message", "机器："),
        new("zh-HK", "ui.text.machine.message", "機器："),

        new("en-US", "ui.text.machinename.message", "Machine name"),
        new("ja-JP", "ui.text.machinename.message", "マシン名"),
        new("zh-CN", "ui.text.machinename.message", "机器名"),
        new("zh-HK", "ui.text.machinename.message", "機器名"),

        new("en-US", "ui.text.machinenamecontainsspecialcharacters.invalid", "Machine name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.machinenamecontainsspecialcharacters.invalid", "マシン名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.machinenamecontainsspecialcharacters.invalid", "机器名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.machinenamecontainsspecialcharacters.invalid", "機器名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mailpassword.required", "Enter the mail password."),
        new("ja-JP", "ui.text.mailpassword.required", "メールパスワードを入力してください。"),
        new("zh-CN", "ui.text.mailpassword.required", "请输入邮件密码。"),
        new("zh-HK", "ui.text.mailpassword.required", "請輸入郵件密碼。"),

        new("en-US", "ui.text.mailpassword.placeholder", "Enter the mail password"),
        new("ja-JP", "ui.text.mailpassword.placeholder", "メールパスワードを入力"),
        new("zh-CN", "ui.text.mailpassword.placeholder", "请输入邮件密码"),
        new("zh-HK", "ui.text.mailpassword.placeholder", "請輸入郵件密碼"),

        new("en-US", "ui.text.mailpassword.label", "Mail password"),
        new("ja-JP", "ui.text.mailpassword.label", "メールパスワード"),
        new("zh-CN", "ui.text.mailpassword.label", "邮件密码"),
        new("zh-HK", "ui.text.mailpassword.label", "郵件密碼"),

        new("en-US", "ui.text.mailpassword.hint", "Enter the mail password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.mailpassword.hint", "現在の Windows ユーザーで再暗号化するメールパスワードを入力"),
        new("zh-CN", "ui.text.mailpassword.hint", "输入要用当前 Windows 用户重新加密的邮件密码"),
        new("zh-HK", "ui.text.mailpassword.hint", "輸入要用目前 Windows 用戶重新加密的郵件密碼"),
        new("en-US", "ui.text.mailpasswordupdated.success", "Mail password updated."),
        new("ja-JP", "ui.text.mailpasswordupdated.success", "メールパスワードを更新しました。"),
        new("zh-CN", "ui.text.mailpasswordupdated.success", "邮件密码已更新。"),
        new("zh-HK", "ui.text.mailpasswordupdated.success", "郵件密碼已更新。"),

        new("en-US", "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message", "Master has been loaded, please scan the barcode."),
        new("ja-JP", "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message", "マスターデータが読み込まれました。バーコードをスキャンしてください。"),
        new("zh-CN", "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message", "主数据已加载，请扫描条码。"),
        new("zh-HK", "ui.text.masterdatahasbeenloadedpleasescanthebarcode.message", "主資料已載入，請掃描條碼。"),

        new("en-US", "ui.text.masterdataloaded.success", "Master loaded"),
        new("ja-JP", "ui.text.masterdataloaded.success", "マスターデータの読み込みが完了しました"),
        new("zh-CN", "ui.text.masterdataloaded.success", "主数据加载完成"),
        new("zh-HK", "ui.text.masterdataloaded.success", "主資料載入完成"),
        new("en-US", "ui.text.mastertable.label", "Header"),
        new("ja-JP", "ui.text.mastertable.label", "ヘッダ"),
        new("zh-CN", "ui.text.mastertable.label", "主表"),
        new("zh-HK", "ui.text.mastertable.label", "主表"),

        new("en-US", "ui.text.material.message", "Material"),
        new("ja-JP", "ui.text.material.message", "品目"),
        new("zh-CN", "ui.text.material.message", "物料"),
        new("zh-HK", "ui.text.material.message", "物料"),

        new("en-US", "ui.text.materialcode.message", "Material code"),
        new("ja-JP", "ui.text.materialcode.message", "品目コード"),
        new("zh-CN", "ui.text.materialcode.message", "物料编码"),
        new("zh-HK", "ui.text.materialcode.message", "物料編碼"),

        new("en-US", "ui.text.materialfieldistoolong.message", "Material field is too long:"),
        new("ja-JP", "ui.text.materialfieldistoolong.message", "アイテムフィールドが長すぎます："),
        new("zh-CN", "ui.text.materialfieldistoolong.message", "物料字段超长："),
        new("zh-HK", "ui.text.materialfieldistoolong.message", "物料字段超長："),

        new("en-US", "ui.text.materialinformation.hint", "View material master data"),
        new("ja-JP", "ui.text.materialinformation.hint", "品目マスターを表示"),
        new("zh-CN", "ui.text.materialinformation.hint", "查看物料主数据"),
        new("zh-HK", "ui.text.materialinformation.hint", "查看物料主資料"),

        new("en-US", "ui.text.materialinformation.title", "Material information"),
        new("ja-JP", "ui.text.materialinformation.title", "資材情報"),
        new("zh-CN", "ui.text.materialinformation.title", "物料信息"),
        new("zh-HK", "ui.text.materialinformation.title", "物料資訊"),

        new("en-US", "ui.text.materialinformationimporttemplate.message", "Material information import template"),
        new("ja-JP", "ui.text.materialinformationimporttemplate.message", "資材情報インポートテンプレート"),
        new("zh-CN", "ui.text.materialinformationimporttemplate.message", "物料信息导入模板"),
        new("zh-HK", "ui.text.materialinformationimporttemplate.message", "物料資訊匯入模板"),

        new("en-US", "ui.text.materialrecords.fragment", " material records."),
        new("ja-JP", "ui.text.materialrecords.fragment", " 件の物料。"),
        new("zh-CN", "ui.text.materialrecords.fragment", " 条物料。"),
        new("zh-HK", "ui.text.materialrecords.fragment", " 條物料。"),

        new("en-US", "ui.text.materialrecordsirreversible.fragment", " material records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.materialrecordsirreversible.fragment", " 件の物料を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.materialrecordsirreversible.fragment", " 条物料？删除后不可恢复。"),
        new("zh-HK", "ui.text.materialrecordsirreversible.fragment", " 條物料？刪除後不可恢復。"),

        new("en-US", "ui.text.materialsavedsuccessfully.success", "Material saved successfully"),
        new("ja-JP", "ui.text.materialsavedsuccessfully.success", "資材の保存に成功しました"),
        new("zh-CN", "ui.text.materialsavedsuccessfully.success", "物料保存成功"),
        new("zh-HK", "ui.text.materialsavedsuccessfully.success", "物料儲存成功"),

        new("en-US", "ui.text.materialsavingfailed.error", "Material saving failed"),
        new("ja-JP", "ui.text.materialsavingfailed.error", "資材の保存に失敗しました"),
        new("zh-CN", "ui.text.materialsavingfailed.error", "物料保存失败"),
        new("zh-HK", "ui.text.materialsavingfailed.error", "物料儲存失敗"),

        new("en-US", "ui.text.materialselected.message", "Material selected:"),
        new("ja-JP", "ui.text.materialselected.message", "選択済みの資材："),
        new("zh-CN", "ui.text.materialselected.message", "已选择物料："),
        new("zh-HK", "ui.text.materialselected.message", "已選擇物料："),

        new("en-US", "ui.text.materialtable.message", "Material table"),
        new("ja-JP", "ui.text.materialtable.message", "資材表"),
        new("zh-CN", "ui.text.materialtable.message", "物料表"),
        new("zh-HK", "ui.text.materialtable.message", "物料表"),

        new("en-US", "ui.text.memorymodule.label", "Memory module "),
        new("ja-JP", "ui.text.memorymodule.label", "メモリモジュール "),
        new("zh-CN", "ui.text.memorymodule.label", "内存条 "),
        new("zh-HK", "ui.text.memorymodule.label", "記憶體條 "),

        new("en-US", "ui.text.memoryusage.label", "Memory usage"),
        new("ja-JP", "ui.text.memoryusage.label", "メモリ使用率"),
        new("zh-CN", "ui.text.memoryusage.label", "内存使用率"),
        new("zh-HK", "ui.text.memoryusage.label", "記憶體使用率"),

        new("en-US", "ui.text.menu.message", "Menu"),
        new("ja-JP", "ui.text.menu.message", "メニュー"),
        new("zh-CN", "ui.text.menu.message", "菜单"),
        new("zh-HK", "ui.text.menu.message", "選單"),

        new("en-US", "ui.text.millisecondstaken.message", "Elapsed milliseconds"),
        new("ja-JP", "ui.text.millisecondstaken.message", "所要時間（ミリ秒）"),
        new("zh-CN", "ui.text.millisecondstaken.message", "耗时毫秒"),
        new("zh-HK", "ui.text.millisecondstaken.message", "耗時毫秒"),

        new("en-US", "ui.text.minimizedtotray.message", "The program is still running. Click the notification area icon to restore the window."),
        new("ja-JP", "ui.text.minimizedtotray.message", "プログラムは実行中です。通知領域のアイコンをクリックしてウィンドウを再表示してください。"),
        new("zh-CN", "ui.text.minimizedtotray.message", "程序仍在运行。请点击系统托盘中的图标唤醒程序。"),
        new("zh-HK", "ui.text.minimizedtotray.message", "程式仍在執行。請點擊系統匣中的圖示喚醒程式。"),

        new("en-US", "ui.text.minimizedtotray.title", "Minimized to the notification area"),
        new("ja-JP", "ui.text.minimizedtotray.title", "通知領域に最小化しました"),
        new("zh-CN", "ui.text.minimizedtotray.title", "已最小化到通知区域"),
        new("zh-HK", "ui.text.minimizedtotray.title", "已最小化到通知區域"),

        new("en-US", "ui.text.model.message", "Shipping destination"),
        new("ja-JP", "ui.text.model.message", "仕向"),
        new("zh-CN", "ui.text.model.message", "仕向"),
        new("zh-HK", "ui.text.model.message", "仕向"),

        new("en-US", "ui.text.modelinformation.hint", "View model and destination data"),
        new("ja-JP", "ui.text.modelinformation.hint", "機種と仕向データを表示"),
        new("zh-CN", "ui.text.modelinformation.hint", "查看机种与仕向数据"),
        new("zh-HK", "ui.text.modelinformation.hint", "查看機種與仕向資料"),

        new("en-US", "ui.text.modelinformation.title", "Shipping destination information"),
        new("ja-JP", "ui.text.modelinformation.title", "仕向情報"),
        new("zh-CN", "ui.text.modelinformation.title", "仕向信息"),
        new("zh-HK", "ui.text.modelinformation.title", "仕向資訊"),

        new("en-US", "ui.text.modelinformationimporttemplate.message", "Shipping destination information import template"),
        new("ja-JP", "ui.text.modelinformationimporttemplate.message", "仕向情報インポートテンプレート"),
        new("zh-CN", "ui.text.modelinformationimporttemplate.message", "仕向信息导入模板"),
        new("zh-HK", "ui.text.modelinformationimporttemplate.message", "仕向資訊匯入模板"),

        new("en-US", "ui.text.modelrecords.fragment", " model records."),
        new("ja-JP", "ui.text.modelrecords.fragment", " 件の仕向。"),
        new("zh-CN", "ui.text.modelrecords.fragment", " 条仕向。"),
        new("zh-HK", "ui.text.modelrecords.fragment", " 條仕向。"),

        new("en-US", "ui.text.modelrecordsirreversible.fragment", " model records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.modelrecordsirreversible.fragment", " 件の仕向を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.modelrecordsirreversible.fragment", " 条仕向？删除后不可恢复。"),
        new("zh-HK", "ui.text.modelrecordsirreversible.fragment", " 條仕向？刪除後不可恢復。"),

        new("en-US", "ui.text.modelsavedsuccessfully.success", "Shipping destination saved successfully"),
        new("ja-JP", "ui.text.modelsavedsuccessfully.success", "仕向は正常に保存されました"),
        new("zh-CN", "ui.text.modelsavedsuccessfully.success", "仕向保存成功"),
        new("zh-HK", "ui.text.modelsavedsuccessfully.success", "仕向儲存成功"),

        new("en-US", "ui.text.modelsavingfailed.error", "Shipping destination saving failed"),
        new("ja-JP", "ui.text.modelsavingfailed.error", "仕向の保存に失敗しました"),
        new("zh-CN", "ui.text.modelsavingfailed.error", "仕向保存失败"),
        new("zh-HK", "ui.text.modelsavingfailed.error", "仕向儲存失敗"),

        new("en-US", "ui.text.modeltable.message", "Shipping destination table"),
        new("ja-JP", "ui.text.modeltable.message", "仕向テーブル"),
        new("zh-CN", "ui.text.modeltable.message", "仕向表"),
        new("zh-HK", "ui.text.modeltable.message", "仕向表"),

        new("en-US", "ui.text.module.label", "Module"),
        new("ja-JP", "ui.text.module.label", "モジュール"),
        new("zh-CN", "ui.text.module.label", "模块"),
        new("zh-HK", "ui.text.module.label", "模組"),

        new("en-US", "ui.text.modulecontainsspecialcharacterspleas.invalid", "Module contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.modulecontainsspecialcharacterspleas.invalid", "モジュールに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模块包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模組包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.monitor.label", "Monitor "),
        new("ja-JP", "ui.text.monitor.label", "モニター "),
        new("zh-CN", "ui.text.monitor.label", "显示器 "),
        new("zh-HK", "ui.text.monitor.label", "顯示器 "),

        new("en-US", "ui.text.month.label", "Month"),
        new("ja-JP", "ui.text.month.label", "月"),
        new("zh-CN", "ui.text.month.label", "月份"),
        new("zh-HK", "ui.text.month.label", "月份"),

        new("en-US", "ui.text.monthlyreport.hint", "View the monthly scan report"),
        new("ja-JP", "ui.text.monthlyreport.hint", "月次スキャンレポートを表示"),
        new("zh-CN", "ui.text.monthlyreport.hint", "查看扫描月报"),
        new("zh-HK", "ui.text.monthlyreport.hint", "查看掃描月報"),

        new("en-US", "ui.text.monthlyreport.title", "Monthly Report"),
        new("ja-JP", "ui.text.monthlyreport.title", "月次報告書"),
        new("zh-CN", "ui.text.monthlyreport.title", "月报"),
        new("zh-HK", "ui.text.monthlyreport.title", "月報"),

        new("en-US", "ui.text.monthlywarehousingreport.message", "Monthly warehousing report"),
        new("ja-JP", "ui.text.monthlywarehousingreport.message", "入庫月次報告書"),
        new("zh-CN", "ui.text.monthlywarehousingreport.message", "入库月报"),
        new("zh-HK", "ui.text.monthlywarehousingreport.message", "入庫月報"),

        new("en-US", "ui.text.mysql.label", "MySql"),
        new("ja-JP", "ui.text.mysql.label", "MySql"),
        new("zh-CN", "ui.text.mysql.label", "MySql"),
        new("zh-HK", "ui.text.mysql.label", "MySql"),
        new("en-US", "ui.text.n0.label", "Quantity cannot be less than 0"),
        new("ja-JP", "ui.text.n0.label", "数量は 0 未満にできません"),
        new("zh-CN", "ui.text.n0.label", "数量不能小于0"),
        new("zh-HK", "ui.text.n0.label", "數量不能小於0"),

        new("en-US", "ui.text.n0.message", "Outbound quantity cannot be less than 0"),
        new("ja-JP", "ui.text.n0.message", "出庫数量は 0 未満にできません"),
        new("zh-CN", "ui.text.n0.message", "出库数量不能小于 0"),
        new("zh-HK", "ui.text.n0.message", "出庫數量不能小於 0"),

        new("en-US", "ui.text.n01.invalid", "Operation status must be 0 or 1"),
        new("ja-JP", "ui.text.n01.invalid", "操作状態は 0 または 1 のみです"),
        new("zh-CN", "ui.text.n01.invalid", "操作状态只能是 0 或 1"),
        new("zh-HK", "ui.text.n01.invalid", "操作狀態只能是 0 或 1"),

        new("en-US", "ui.text.n012.invalid", "Is default must be 0 or 1"),
        new("ja-JP", "ui.text.n012.invalid", "既定かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n012.invalid", "是否默认只能是 0 或 1"),
        new("zh-HK", "ui.text.n012.invalid", "是否預設只能是 0 或 1"),

        new("en-US", "ui.text.n013.invalid", "Is built-in must be 0 or 1"),
        new("ja-JP", "ui.text.n013.invalid", "組み込みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n013.invalid", "是否内置只能是 0 或 1"),
        new("zh-HK", "ui.text.n013.invalid", "是否內置只能是 0 或 1"),

        new("en-US", "ui.text.n014.invalid", "Is enabled must be 0 or 1"),
        new("ja-JP", "ui.text.n014.invalid", "有効かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n014.invalid", "是否启用只能是 0 或 1"),
        new("zh-HK", "ui.text.n014.invalid", "是否啟用只能是 0 或 1"),

        new("en-US", "ui.text.n015.invalid", "Is granted must be 0 or 1"),
        new("ja-JP", "ui.text.n015.invalid", "付与済みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),
        new("zh-HK", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),

        new("en-US", "ui.text.n02.message", "Sort order cannot be less than 0"),
        new("ja-JP", "ui.text.n02.message", "並び順は 0 未満にできません"),
        new("zh-CN", "ui.text.n02.message", "排序号不能小于 0"),
        new("zh-HK", "ui.text.n02.message", "排序號不能小於 0"),

        new("en-US", "ui.text.n03.message", "Inbound quantity cannot be less than 0"),
        new("ja-JP", "ui.text.n03.message", "入庫数量は 0 未満にできません"),
        new("zh-CN", "ui.text.n03.message", "入库数量不能小于 0"),
        new("zh-HK", "ui.text.n03.message", "入庫數量不能小於 0"),

        new("en-US", "ui.text.n10.invalid", "Log level cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n10.invalid", "ログレベルは10文字を超えることはできません"),
        new("zh-CN", "ui.text.n10.invalid", "日志级别长度不能超过10个字符"),
        new("zh-HK", "ui.text.n10.invalid", "日誌級別長度不能超過10個字元"),

        new("en-US", "ui.text.n100.invalid", "Machine name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n100.invalid", "マシン名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n100.invalid", "机器名长度不能超过100个字符"),
        new("zh-HK", "ui.text.n100.invalid", "機器名長度不能超過100個字元"),

        new("en-US", "ui.text.n1002.invalid", "Menu name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1002.invalid", "メニュー名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1002.invalid", "菜单名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1002.invalid", "選單名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1003.invalid", "Barcode serial no. cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1003.invalid", "バーコード番号は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1003.invalid", "条码序号长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1003.invalid", "條碼序號長度不能超過100個字元"),

        new("en-US", "ui.text.n1004.invalid", "Display name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1004.invalid", "表示名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1004.invalid", "显示名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1004.invalid", "顯示名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1005.invalid", "User code cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1005.invalid", "ユーザーコードは100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1005.invalid", "用户编码长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1005.invalid", "用戶編碼長度不能超過100個字元"),

        new("en-US", "ui.text.n102.invalid", "Scan direction cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n102.invalid", "スキャン方向は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n102.invalid", "扫描方向长度不能超过10个字符"),
        new("zh-HK", "ui.text.n102.invalid", "掃描方向長度不能超過10個字元"),

        new("en-US", "ui.text.n120.invalid", "Summary serial range cannot exceed 120 characters"),
        new("ja-JP", "ui.text.n120.invalid", "集計番号範囲は120文字を超えることはできません"),
        new("zh-CN", "ui.text.n120.invalid", "汇总序号区间长度不能超过120个字符"),
        new("zh-HK", "ui.text.n120.invalid", "匯總序號區間長度不能超過120個字元"),

        new("en-US", "ui.text.n1202.invalid", "Extra text 1 cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n1202.invalid", "拡張文字1は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n1202.invalid", "扩展字符1长度不能超过20个字符"),
        new("zh-HK", "ui.text.n1202.invalid", "擴展字元1長度不能超過20個字元"),

        new("en-US", "ui.text.n20.invalid", "Outbound date cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n20.invalid", "出庫日は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n20.invalid", "出库日期长度不能超过20个字符"),
        new("zh-HK", "ui.text.n20.invalid", "出庫日期長度不能超過20個字元"),

        new("en-US", "ui.text.n200.invalid", "Operation method cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n200.invalid", "操作方法は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n200.invalid", "操作方法长度不能超过200个字符"),
        new("zh-HK", "ui.text.n200.invalid", "操作方法長度不能超過200個字元"),

        new("en-US", "ui.text.n2000.invalid", "Translation value cannot exceed 2000 characters"),
        new("ja-JP", "ui.text.n2000.invalid", "翻訳値は2000文字を超えることはできません"),
        new("zh-CN", "ui.text.n2000.invalid", "翻译值长度不能超过2000个字符"),
        new("zh-HK", "ui.text.n2000.invalid", "翻譯值長度不能超過2000個字元"),

        new("en-US", "ui.text.n2002.invalid", "Created by cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2002.invalid", "作成者は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2002.invalid", "创建人长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2002.invalid", "建立人長度不能超過200個字元"),

        new("en-US", "ui.text.n2003.invalid", "Password hash cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2003.invalid", "パスワードハッシュは200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2003.invalid", "密码哈希长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2003.invalid", "密碼雜湊長度不能超過200個字元"),

        new("en-US", "ui.text.n2004.invalid", "System information cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2004.invalid", "システム情報は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2004.invalid", "系统信息长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2004.invalid", "系統資訊長度不能超過200個字元"),

        new("en-US", "ui.text.n2010.invalid", "Inbound date cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2010.invalid", "入庫日は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2010.invalid", "入库日期长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2010.invalid", "入庫日期長度不能超過20個字元"),

        new("en-US", "ui.text.n2011.invalid", "Inbound time cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2011.invalid", "入庫時刻は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2011.invalid", "入库时间长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2011.invalid", "入庫時間長度不能超過20個字元"),

        new("en-US", "ui.text.n2012.invalid", "Inbound system id cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2012.invalid", "入庫システム識別は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2012.invalid", "入库系统标识长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2012.invalid", "入庫系統標識長度不能超過20個字元"),

        new("en-US", "ui.text.n2013.invalid", "Inbound user cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2013.invalid", "入庫ユーザーは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2013.invalid", "入库用户长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2013.invalid", "入庫用戶長度不能超過20個字元"),

        new("en-US", "ui.text.n2014.invalid", "Inbound host name cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2014.invalid", "入庫ホスト名は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2014.invalid", "入库主机名长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2014.invalid", "入庫主機名長度不能超過20個字元"),

        new("en-US", "ui.text.n2015.invalid", "Destination code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2015.invalid", "仕向コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2015.invalid", "仕向代码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2015.invalid", "仕向代碼長度不能超過20個字元"),

        new("en-US", "ui.text.n2016.invalid", "Destination cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2016.invalid", "仕向地は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2016.invalid", "仕向地长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2016.invalid", "仕向地長度不能超過20個字元"),

        new("en-US", "ui.text.n2017.invalid", "User type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2017.invalid", "ユーザータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2017.invalid", "用户类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2017.invalid", "用戶類型長度不能超過20個字元"),

        new("en-US", "ui.text.n2018.invalid", "Culture code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2018.invalid", "言語コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2018.invalid", "语言代码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2018.invalid", "語言代碼長度不能超過20個字元"),

        new("en-US", "ui.text.n2019.invalid", "Culture icon cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2019.invalid", "言語アイコンは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2019.invalid", "语言图标长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2019.invalid", "語言圖示長度不能超過20個字元"),

        new("en-US", "ui.text.n202.invalid", "Outbound time cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n202.invalid", "出庫時刻は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n202.invalid", "出库时间长度不能超过20个字符"),
        new("zh-HK", "ui.text.n202.invalid", "出庫時間長度不能超過20個字元"),

        new("en-US", "ui.text.n2020.invalid", "Transport mode code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2020.invalid", "輸送方法コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2020.invalid", "运输方式代码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2020.invalid", "運輸方式代碼長度不能超過20個字元"),

        new("en-US", "ui.text.n2021.invalid", "Transport mode name cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2021.invalid", "輸送方法名は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2021.invalid", "运输方式名称长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2021.invalid", "運輸方式名稱長度不能超過20個字元"),

        new("en-US", "ui.text.n203.invalid", "Outbound system id cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n203.invalid", "出庫システム識別は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n203.invalid", "出库系统标识长度不能超过20个字符"),
        new("zh-HK", "ui.text.n203.invalid", "出庫系統標識長度不能超過20個字元"),

        new("en-US", "ui.text.n204.invalid", "Outbound user cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n204.invalid", "出庫ユーザーは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n204.invalid", "出库用户长度不能超过20个字符"),
        new("zh-HK", "ui.text.n204.invalid", "出庫用戶長度不能超過20個字元"),

        new("en-US", "ui.text.n205.invalid", "Outbound host name cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n205.invalid", "出庫ホスト名は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n205.invalid", "出库主机名长度不能超过20个字符"),
        new("zh-HK", "ui.text.n205.invalid", "出庫主機名長度不能超過20個字元"),

        new("en-US", "ui.text.n206.invalid", "Role code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n206.invalid", "ロールコードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n206.invalid", "角色编码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n206.invalid", "角色編碼長度不能超過20個字元"),

        new("en-US", "ui.text.n207.invalid", "Item no. cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n207.invalid", "品番は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n207.invalid", "品号长度不能超过20个字符"),
        new("zh-HK", "ui.text.n207.invalid", "品號長度不能超過20個字元"),

        new("en-US", "ui.text.n208.invalid", "Last two digits of item no. cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n208.invalid", "品番の下2桁は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n208.invalid", "品号最后两位长度不能超过20个字符"),
        new("zh-HK", "ui.text.n208.invalid", "品號最後兩位長度不能超過20個字元"),

        new("en-US", "ui.text.n209.invalid", "Menu type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n209.invalid", "メニュータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n209.invalid", "菜单类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n209.invalid", "選單類型長度不能超過20個字元"),

        new("en-US", "ui.text.n220.invalid", "Extra text 2 cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n220.invalid", "拡張文字2は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n220.invalid", "扩展字符2长度不能超过20个字符"),
        new("zh-HK", "ui.text.n220.invalid", "擴展字元2長度不能超過20個字元"),

        new("en-US", "ui.text.n320.invalid", "Extra text 3 cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n320.invalid", "拡張文字3は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n320.invalid", "扩展字符3长度不能超过20个字符"),
        new("zh-HK", "ui.text.n320.invalid", "擴展字元3長度不能超過20個字元"),

        new("en-US", "ui.text.n4.invalid", "Attribute cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n4.invalid", "属性は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n4.invalid", "属性长度不能超过4个字符"),
        new("zh-HK", "ui.text.n4.invalid", "屬性長度不能超過4個字元"),

        new("en-US", "ui.text.n40.invalid", "Operation type cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n40.invalid", "操作タイプは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n40.invalid", "操作类型长度不能超过40个字符"),
        new("zh-HK", "ui.text.n40.invalid", "操作類型長度不能超過40個字元"),

        new("en-US", "ui.text.n4000.invalid", "Log content cannot exceed 4000 characters"),
        new("ja-JP", "ui.text.n4000.invalid", "ログ内容は4000文字を超えることはできません"),
        new("zh-CN", "ui.text.n4000.invalid", "日志内容长度不能超过4000个字符"),
        new("zh-HK", "ui.text.n4000.invalid", "日誌內容長度不能超過4000個字元"),

        new("en-US", "ui.text.n402.invalid", "Error code cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n402.invalid", "エラーコードは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n402.invalid", "错误代码长度不能超过40个字符"),
        new("zh-HK", "ui.text.n402.invalid", "錯誤代碼長度不能超過40個字元"),

        new("en-US", "ui.text.n403.invalid", "Unlock password cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n403.invalid", "解除パスワードは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n403.invalid", "解锁密码长度不能超过40个字符"),
        new("zh-HK", "ui.text.n403.invalid", "解鎖密碼長度不能超過40個字元"),

        new("en-US", "ui.text.n404.invalid", "Item name cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n404.invalid", "品名は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n404.invalid", "品名长度不能超过40个字符"),
        new("zh-HK", "ui.text.n404.invalid", "品名長度不能超過40個字元"),

        new("en-US", "ui.text.n420.invalid", "Extra text 4 cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n420.invalid", "拡張文字4は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n420.invalid", "扩展字符4长度不能超过20个字符"),
        new("zh-HK", "ui.text.n420.invalid", "擴展字元4長度不能超過20個字元"),

        new("en-US", "ui.text.n50.invalid", "Local name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n50.invalid", "ローカル名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n50.invalid", "本地名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n50.invalid", "本地名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n500.invalid", "Remark cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n500.invalid", "備考は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n500.invalid", "备注长度不能超过500个字符"),
        new("zh-HK", "ui.text.n500.invalid", "備註長度不能超過500個字元"),

        new("en-US", "ui.text.n5002.invalid", "Translation key cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5002.invalid", "翻訳キーは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5002.invalid", "翻译键长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5002.invalid", "翻譯鍵長度不能超過500個字元"),

        new("en-US", "ui.text.n5003.invalid", "Unlock email recipient cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5003.invalid", "解除メール宛先は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5003.invalid", "解锁邮件收件人长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5003.invalid", "解鎖郵件收件人長度不能超過500個字元"),

        new("en-US", "ui.text.n5004.invalid", "Unlock email status cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5004.invalid", "解除メール状態は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5004.invalid", "解锁邮件状态长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5004.invalid", "解鎖郵件狀態長度不能超過500個字元"),

        new("en-US", "ui.text.n5005.invalid", "Description cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5005.invalid", "説明は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5005.invalid", "说明长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5005.invalid", "說明長度不能超過500個字元"),

        new("en-US", "ui.text.n5006.invalid", "Avatar cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5006.invalid", "アバターは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5006.invalid", "头像长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5006.invalid", "頭像長度不能超過500個字元"),

        new("en-US", "ui.text.n5007.invalid", "Source log path cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5007.invalid", "ソースログパスは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5007.invalid", "源日志路径长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5007.invalid", "源日誌路徑長度不能超過500個字元"),

        new("en-US", "ui.text.n5010.invalid", "Destination cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n5010.invalid", "仕向地は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n5010.invalid", "仕向地长度不能超过50个字符"),
        new("zh-HK", "ui.text.n5010.invalid", "仕向地長度不能超過50個字元"),

        new("en-US", "ui.text.n5011.invalid", "Culture name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n5011.invalid", "言語名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n5011.invalid", "语言名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n5011.invalid", "語言名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n5012.invalid", "Expanded intermediate serial no. cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n5012.invalid", "展開後の中間番号は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n5012.invalid", "展开后的中间序号长度不能超过50个字符"),
        new("zh-HK", "ui.text.n5012.invalid", "展開後的中間序號長度不能超過50個字元"),

        new("en-US", "ui.text.n502.invalid", "Delivery note no. cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n502.invalid", "出荷伝票番号は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n502.invalid", "出货单号长度不能超过50个字符"),
        new("zh-HK", "ui.text.n502.invalid", "出貨單號長度不能超過50個字元"),

        new("en-US", "ui.text.n503.invalid", "Outbound serial no. cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n503.invalid", "出庫番号は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n503.invalid", "出库序号长度不能超过50个字符"),
        new("zh-HK", "ui.text.n503.invalid", "出庫序號長度不能超過50個字元"),

        new("en-US", "ui.text.n504.invalid", "Outbound transport mode code cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n504.invalid", "出庫輸送方法コードは50文字を超えることはできません"),
        new("zh-CN", "ui.text.n504.invalid", "出库运输方式代码长度不能超过50个字符"),
        new("zh-HK", "ui.text.n504.invalid", "出庫運輸方式代碼長度不能超過50個字元"),

        new("en-US", "ui.text.n505.invalid", "Role name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n505.invalid", "ロール名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n505.invalid", "角色名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n505.invalid", "角色名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n506.invalid", "Module cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n506.invalid", "モジュールは50文字を超えることはできません"),
        new("zh-CN", "ui.text.n506.invalid", "模块长度不能超过50个字符"),
        new("zh-HK", "ui.text.n506.invalid", "模組長度不能超過50個字元"),

        new("en-US", "ui.text.n507.invalid", "Item no. cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n507.invalid", "品番は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n507.invalid", "品号长度不能超过50个字符"),
        new("zh-HK", "ui.text.n507.invalid", "品號長度不能超過50個字元"),

        new("en-US", "ui.text.n508.invalid", "Inbound serial no. cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n508.invalid", "入庫番号は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n508.invalid", "入库序号长度不能超过50个字符"),
        new("zh-HK", "ui.text.n508.invalid", "入庫序號長度不能超過50個字元"),

        new("en-US", "ui.text.n509.invalid", "Inbound expansion field cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n509.invalid", "入庫展開フィールドは50文字を超えることはできません"),
        new("zh-CN", "ui.text.n509.invalid", "入库展开字段长度不能超过50个字符"),
        new("zh-HK", "ui.text.n509.invalid", "入庫展開字段長度不能超過50個字元"),

        new("en-US", "ui.text.n80.invalid", "Parent menu code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n80.invalid", "親メニューコードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n80.invalid", "父菜单编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n80.invalid", "父選單編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n802.invalid", "Permission code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n802.invalid", "権限コードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n802.invalid", "权限编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n802.invalid", "權限編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n803.invalid", "Permission code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n803.invalid", "権限コードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n803.invalid", "权限编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n803.invalid", "權限編碼長度不能超過80個字元"),

        new("en-US", "ui.text.name.label", "Name"),
        new("ja-JP", "ui.text.name.label", "名前"),
        new("zh-CN", "ui.text.name.label", "名称"),
        new("zh-HK", "ui.text.name.label", "名稱"),

        new("en-US", "ui.text.networkadapter.label", "Network adapter "),
        new("ja-JP", "ui.text.networkadapter.label", "ネットワークアダプター "),
        new("zh-CN", "ui.text.networkadapter.label", "网卡 "),
        new("zh-HK", "ui.text.networkadapter.label", "網卡 "),

        new("en-US", "ui.text.new.hint", "Create a new record"),
        new("ja-JP", "ui.text.new.hint", "新しいレコードを作成"),
        new("zh-CN", "ui.text.new.hint", "新建一条记录"),
        new("zh-HK", "ui.text.new.hint", "新建一條記錄"),

        new("en-US", "ui.text.new.label", "New"),
        new("ja-JP", "ui.text.new.label", "新規作成"),
        new("zh-CN", "ui.text.new.label", "新建"),
        new("zh-HK", "ui.text.new.label", "新建"),

        new("en-US", "ui.text.newculture.label", "NewCulture"),
        new("ja-JP", "ui.text.newculture.label", "言語を追加"),
        new("zh-CN", "ui.text.newculture.label", "新增语言"),
        new("zh-HK", "ui.text.newculture.label", "新增語言"),

        new("en-US", "ui.text.newmodel.message", "New shipping destination"),
        new("ja-JP", "ui.text.newmodel.message", "仕向を追加"),
        new("zh-CN", "ui.text.newmodel.message", "新增仕向"),
        new("zh-HK", "ui.text.newmodel.message", "新增仕向"),

        new("en-US", "ui.text.newrolepermshavebeenadded.message", "New Role Menuss have been added:"),
        new("ja-JP", "ui.text.newrolepermshavebeenadded.message", "ロールメニューが追加されました："),
        new("zh-CN", "ui.text.newrolepermshavebeenadded.message", "已新增角色菜单："),
        new("zh-HK", "ui.text.newrolepermshavebeenadded.message", "已新增角色選單："),

        new("en-US", "ui.text.newroleshavebeenadded.message", "New roles have been added:"),
        new("ja-JP", "ui.text.newroleshavebeenadded.message", "追加されたロール："),
        new("zh-CN", "ui.text.newroleshavebeenadded.message", "已新增角色："),
        new("zh-HK", "ui.text.newroleshavebeenadded.message", "已新增角色："),

        new("en-US", "ui.text.newtranslation.label", "NewTranslation"),
        new("ja-JP", "ui.text.newtranslation.label", "翻訳を追加"),
        new("zh-CN", "ui.text.newtranslation.label", "新增翻译"),
        new("zh-HK", "ui.text.newtranslation.label", "新增翻譯"),

        new("en-US", "ui.text.newuserroleshavebeenadded.message", "New User Roless have been added:"),
        new("ja-JP", "ui.text.newuserroleshavebeenadded.message", "ユーザーの役割が追加されました："),
        new("zh-CN", "ui.text.newuserroleshavebeenadded.message", "已新增角色用户："),
        new("zh-HK", "ui.text.newuserroleshavebeenadded.message", "已新增角色用戶："),

        new("en-US", "ui.text.newusershavebeenadded.message", "New users have been added:"),
        new("ja-JP", "ui.text.newusershavebeenadded.message", "ユーザーが追加されました："),
        new("zh-CN", "ui.text.newusershavebeenadded.message", "已新增用户："),
        new("zh-HK", "ui.text.newusershavebeenadded.message", "已新增用戶："),

        new("en-US", "ui.text.nextpage.hint", "Go to the next page"),
        new("ja-JP", "ui.text.nextpage.hint", "次のページへ移動"),
        new("zh-CN", "ui.text.nextpage.hint", "转到下一页"),
        new("zh-HK", "ui.text.nextpage.hint", "轉到下一頁"),

        new("en-US", "ui.text.no.label", "No"),
        new("ja-JP", "ui.text.no.label", "いいえ"),
        new("zh-CN", "ui.text.no.label", "否"),
        new("zh-HK", "ui.text.no.label", "否"),

        new("en-US", "ui.text.no.message", "No."),
        new("ja-JP", "ui.text.no.message", "いいえ。"),
        new("zh-CN", "ui.text.no.message", "第 "),
        new("zh-HK", "ui.text.no.message", "第 "),

        new("en-US", "ui.text.no2.message", "No"),
        new("ja-JP", "ui.text.no2.message", "いいえ"),
        new("zh-CN", "ui.text.no2.message", "否"),
        new("zh-HK", "ui.text.no2.message", "否"),

        new("en-US", "ui.text.nodata.empty", "No data"),
        new("ja-JP", "ui.text.nodata.empty", "データなし"),
        new("zh-CN", "ui.text.nodata.empty", "无数据"),
        new("zh-HK", "ui.text.nodata.empty", "無資料"),

        new("en-US", "ui.text.nodiskdetected.label", "No disk detected"),
        new("ja-JP", "ui.text.nodiskdetected.label", "ディスクが検出されません"),
        new("zh-CN", "ui.text.nodiskdetected.label", "未检测到硬盘"),
        new("zh-HK", "ui.text.nodiskdetected.label", "未檢測到硬盤"),

        new("en-US", "ui.text.nogpudetected.label", "No graphics adapter detected"),
        new("ja-JP", "ui.text.nogpudetected.label", "グラフィックスが検出されません"),
        new("zh-CN", "ui.text.nogpudetected.label", "未检测到显卡"),
        new("zh-HK", "ui.text.nogpudetected.label", "未檢測到顯卡"),

        new("en-US", "ui.text.none.label", "None"),
        new("ja-JP", "ui.text.none.label", "なし"),
        new("zh-CN", "ui.text.none.label", "无"),
        new("zh-HK", "ui.text.none.label", "無"),
        new("en-US", "ui.text.none.message", "(none)"),
        new("ja-JP", "ui.text.none.message", "(なし)"),
        new("zh-CN", "ui.text.none.message", "(无)"),
        new("zh-HK", "ui.text.none.message", "(無)"),

        new("en-US", "ui.text.noprinterdetected.label", "No printer detected"),
        new("ja-JP", "ui.text.noprinterdetected.label", "プリンターが検出されません"),
        new("zh-CN", "ui.text.noprinterdetected.label", "未检测到打印机"),
        new("zh-HK", "ui.text.noprinterdetected.label", "未檢測到印表機"),

        new("en-US", "ui.text.notinitialized.message", "Not initialized"),
        new("ja-JP", "ui.text.notinitialized.message", "初期化されていません"),
        new("zh-CN", "ui.text.notinitialized.message", "不初始化"),
        new("zh-HK", "ui.text.notinitialized.message", "不初始化"),

        new("en-US", "ui.text.nounassignedusers.empty", "There are no users without assigned roles."),
        new("ja-JP", "ui.text.nounassignedusers.empty", "ロールが未割当のユーザーはいません。"),
        new("zh-CN", "ui.text.nounassignedusers.empty", "没有未分配角色的用户。"),
        new("zh-HK", "ui.text.nounassignedusers.empty", "沒有未分配角色的用戶。"),

        new("en-US", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. No unauthorized copying, modification, distribution, reverse engineering or other use is allowed."),
        new("ja-JP", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 許可なく複製、改変、配布、リバースエンジニアリング、その他の使用を行うことはできません。"),
        new("zh-CN", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 未经授权不得复制、修改、分发、反向工程或用于其他用途。"),
        new("zh-HK", "ui.text.n2nounauthorizedcopyingmodificationdistr.message", "2. 未經授權不得複製、修改、分發、反向工程或用於其他用途。"),

        new("en-US", "ui.text.officialcareer.label", "Shipping destination"),
        new("ja-JP", "ui.text.officialcareer.label", "仕向"),
        new("zh-CN", "ui.text.officialcareer.label", "仕向"),
        new("zh-HK", "ui.text.officialcareer.label", "仕向"),

        new("en-US", "ui.text.officialposition.label", "Shipping destination"),
        new("ja-JP", "ui.text.officialposition.label", "仕向地"),
        new("zh-CN", "ui.text.officialposition.label", "仕向地"),
        new("zh-HK", "ui.text.officialposition.label", "仕向地"),

        new("en-US", "ui.text.officialpositionlasttwodigitsofproductnumber.placeholder", "Official position / last two digits of product number"),
        new("ja-JP", "ui.text.officialpositionlasttwodigitsofproductnumber.placeholder", "出荷先／品番の下2桁"),
        new("zh-CN", "ui.text.officialpositionlasttwodigitsofproductnumber.placeholder", "仕向 / 品号最后两位"),
        new("zh-HK", "ui.text.officialpositionlasttwodigitsofproductnumber.placeholder", "仕向 / 品號最後兩位"),

        new("en-US", "ui.text.offline.message", "Offline"),
        new("ja-JP", "ui.text.offline.message", "オフライン"),
        new("zh-CN", "ui.text.offline.message", "离线"),
        new("zh-HK", "ui.text.offline.message", "離線"),

        new("en-US", "ui.text.ok.message", "OK"),
        new("ja-JP", "ui.text.ok.message", "確定"),
        new("zh-CN", "ui.text.ok.message", "确定"),
        new("zh-HK", "ui.text.ok.message", "確定"),

        new("en-US", "ui.text.ok.hint", "Confirm and close this dialog"),
        new("ja-JP", "ui.text.ok.hint", "確認してこのダイアログを閉じる"),
        new("zh-CN", "ui.text.ok.hint", "确认并关闭当前对话框"),
        new("zh-HK", "ui.text.ok.hint", "確認並關閉目前對話方塊"),
        new("en-US", "ui.text.ok2.message", "OK."),
        new("ja-JP", "ui.text.ok2.message", "わかりました。"),
        new("zh-CN", "ui.text.ok2.message", " 行。"),
        new("zh-HK", "ui.text.ok2.message", " 行。"),

        new("en-US", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "Only connectivity is tested, InitDb is not executed"),
        new("ja-JP", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "接続性のみをテストし、InitDbは実行されませんでした"),
        new("zh-CN", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "仅测试连通性，未执行 InitDb"),
        new("zh-HK", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "僅測試連通性，未執行 InitDb"),

        new("en-US", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. Only for business and environment use within the authorized scope."),
        new("ja-JP", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 許可された範囲内でのビジネスおよび環境での使用のみ。"),
        new("zh-CN", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 仅限授权范围内的业务与环境使用。"),
        new("zh-HK", "ui.text.n3onlyforbusinessandenvironmentusewithin.message", "3. 僅限授權范圍內的業務與環境使用。"),

        new("en-US", "ui.text.onlyorcanbeentered.message", "Only 1 or 0 can be entered."),
        new("ja-JP", "ui.text.onlyorcanbeentered.message", "1または0のみ入力できます。"),
        new("zh-CN", "ui.text.onlyorcanbeentered.message", "只能填写 1 或 0。"),
        new("zh-HK", "ui.text.onlyorcanbeentered.message", "只能填寫 1 或 0。"),

        new("en-US", "ui.text.openandclosenavigation.hint", "Expand or collapse the left navigation"),
        new("ja-JP", "ui.text.openandclosenavigation.hint", "左側ナビゲーションを開閉"),
        new("zh-CN", "ui.text.openandclosenavigation.hint", "展开或收起左侧导航"),
        new("zh-HK", "ui.text.openandclosenavigation.hint", "展開或收起左側導航"),

        new("en-US", "ui.text.operatingstatus.message", "Operating status"),
        new("ja-JP", "ui.text.operatingstatus.message", "操作状態"),
        new("zh-CN", "ui.text.operatingstatus.message", "操作状态"),
        new("zh-HK", "ui.text.operatingstatus.message", "操作狀態"),

        new("en-US", "ui.text.operation.message", "Operation"),
        new("ja-JP", "ui.text.operation.message", "操作"),
        new("zh-CN", "ui.text.operation.message", "操作"),
        new("zh-HK", "ui.text.operation.message", "操作"),

        new("en-US", "ui.text.operationfailed.error", "Operation failed"),
        new("ja-JP", "ui.text.operationfailed.error", "操作が失敗しました"),
        new("zh-CN", "ui.text.operationfailed.error", "操作失败"),
        new("zh-HK", "ui.text.operationfailed.error", "操作失敗"),

        new("en-US", "ui.text.operationtype.message", "Operation type"),
        new("ja-JP", "ui.text.operationtype.message", "操作タイプ"),
        new("zh-CN", "ui.text.operationtype.message", "操作类型"),
        new("zh-HK", "ui.text.operationtype.message", "操作類型"),

        new("en-US", "ui.text.operationtypecontainsspecialcharacte.invalid", "Operation type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作タイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.opticaldrive.label", "Optical drive "),
        new("ja-JP", "ui.text.opticaldrive.label", "光学ドライブ "),
        new("zh-CN", "ui.text.opticaldrive.label", "光驱 "),
        new("zh-HK", "ui.text.opticaldrive.label", "光驅 "),

        new("en-US", "ui.text.oracle.label", "Oracle"),
        new("ja-JP", "ui.text.oracle.label", "Oracle"),
        new("zh-CN", "ui.text.oracle.label", "Oracle"),
        new("zh-HK", "ui.text.oracle.label", "Oracle"),
        new("en-US", "ui.text.orscanmenuinlistorbtnscanin.placeholder", "MENU_SCAN_IN"),
        new("ja-JP", "ui.text.orscanmenuinlistorbtnscanin.placeholder", "MENU_SCAN_IN"),
        new("zh-CN", "ui.text.orscanmenuinlistorbtnscanin.placeholder", "MENU_SCAN_IN"),
        new("zh-HK", "ui.text.orscanmenuinlistorbtnscanin.placeholder", "MENU_SCAN_IN"),

        new("en-US", "ui.text.osandprocessarchitecture.message", "{Os} / process {Process}"),
        new("ja-JP", "ui.text.osandprocessarchitecture.message", "{Os} / プロセス {Process}"),
        new("zh-CN", "ui.text.osandprocessarchitecture.message", "{Os} / 进程 {Process}"),
        new("zh-HK", "ui.text.osandprocessarchitecture.message", "{Os} / 進程 {Process}"),
        new("en-US", "ui.text.outboundcompletedsourcerecordsexpandedre.success", "Outbound completed: source {sources.Count} records, expanded {rows.Count} records."),
        new("ja-JP", "ui.text.outboundcompletedsourcerecordsexpandedre.success", "出庫処理完了：元 {sources.Count} 件、展開 {rows.Count} 件。"),
        new("zh-CN", "ui.text.outboundcompletedsourcerecordsexpandedre.success", "出库处理完成：源 {sources.Count} 笔，展开 {rows.Count} 笔。"),
        new("zh-HK", "ui.text.outboundcompletedsourcerecordsexpandedre.success", "出庫處理完成：源 {sources.Count} 筆，展開 {rows.Count} 筆。"),

        new("en-US", "ui.text.outbounddestinationcode.message", "Outbound transportation method code"),
        new("ja-JP", "ui.text.outbounddestinationcode.message", "出庫輸送方法コード"),
        new("zh-CN", "ui.text.outbounddestinationcode.message", "出库运输方式代码"),
        new("zh-HK", "ui.text.outbounddestinationcode.message", "出庫運輸方式代碼"),

        new("en-US", "ui.text.outboundexception.message", "Outbound exception:"),
        new("ja-JP", "ui.text.outboundexception.message", "アウトバウンド例外:"),
        new("zh-CN", "ui.text.outboundexception.message", "出库异常："),
        new("zh-HK", "ui.text.outboundexception.message", "出庫異常："),

        new("en-US", "ui.text.outboundhostip.message", "Outbound host IP"),
        new("ja-JP", "ui.text.outboundhostip.message", "出庫ホスト IP"),
        new("zh-CN", "ui.text.outboundhostip.message", "出库主机 IP"),
        new("zh-HK", "ui.text.outboundhostip.message", "出庫主機 IP"),

        new("en-US", "ui.text.outboundhostipcontainsspecialcharact.invalid", "Outbound host IP contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundhostipcontainsspecialcharact.invalid", "出庫ホスト IPに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundhostipcontainsspecialcharact.invalid", "出库主机 IP包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundhostipcontainsspecialcharact.invalid", "出庫主機 IP包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundhostmac.message", "Outbound host MAC"),
        new("ja-JP", "ui.text.outboundhostmac.message", "出庫ホスト MAC"),
        new("zh-CN", "ui.text.outboundhostmac.message", "出库主机 MAC"),
        new("zh-HK", "ui.text.outboundhostmac.message", "出庫主機 MAC"),

        new("en-US", "ui.text.outboundhostmaccontainsspecialcharac.invalid", "Outbound host MAC contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundhostmaccontainsspecialcharac.invalid", "出庫ホスト MACに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundhostmaccontainsspecialcharac.invalid", "出库主机 MAC包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundhostmaccontainsspecialcharac.invalid", "出庫主機 MAC包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundhostname.message", "Outbound host name"),
        new("ja-JP", "ui.text.outboundhostname.message", "出庫ホスト名"),
        new("zh-CN", "ui.text.outboundhostname.message", "出库主机名"),
        new("zh-HK", "ui.text.outboundhostname.message", "出庫主機名"),

        new("en-US", "ui.text.outboundhostnamecontainsspecialchara.invalid", "Outbound host name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundhostnamecontainsspecialchara.invalid", "出庫ホスト名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundhostnamecontainsspecialchara.invalid", "出库主机名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundhostnamecontainsspecialchara.invalid", "出庫主機名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundlock.message", "Outbound lock"),
        new("ja-JP", "ui.text.outboundlock.message", "アウトバウンドロック"),
        new("zh-CN", "ui.text.outboundlock.message", "出库锁定"),
        new("zh-HK", "ui.text.outboundlock.message", "出庫鎖定"),

        new("en-US", "ui.text.outboundmonthlyreport.message", "Outbound monthly report"),
        new("ja-JP", "ui.text.outboundmonthlyreport.message", "アウトバウンド月次レポート"),
        new("zh-CN", "ui.text.outboundmonthlyreport.message", "出库月报"),
        new("zh-HK", "ui.text.outboundmonthlyreport.message", "出庫月報"),

        new("en-US", "ui.text.outboundprocessing.hint", "Open outbound scan processing"),
        new("ja-JP", "ui.text.outboundprocessing.hint", "出庫スキャン処理を開く"),
        new("zh-CN", "ui.text.outboundprocessing.hint", "打开出库扫描处理"),
        new("zh-HK", "ui.text.outboundprocessing.hint", "開啟出庫掃描處理"),

        new("en-US", "ui.text.outboundprocessing.title", "Outbound processing"),
        new("ja-JP", "ui.text.outboundprocessing.title", "出庫処理"),
        new("zh-CN", "ui.text.outboundprocessing.title", "出库处理"),
        new("zh-HK", "ui.text.outboundprocessing.title", "出庫處理"),

        new("en-US", "ui.text.outboundprocessingcompleted.success", "Outbound processing completed"),
        new("ja-JP", "ui.text.outboundprocessingcompleted.success", "送信処理が完了しました"),
        new("zh-CN", "ui.text.outboundprocessingcompleted.success", "出库处理完成"),
        new("zh-HK", "ui.text.outboundprocessingcompleted.success", "出庫處理完成"),

        new("en-US", "ui.text.outboundprocessingexception.message", "Outbound processing exception"),
        new("ja-JP", "ui.text.outboundprocessingexception.message", "出庫処理例外"),
        new("zh-CN", "ui.text.outboundprocessingexception.message", "出库处理异常"),
        new("zh-HK", "ui.text.outboundprocessingexception.message", "出庫處理異常"),

        new("en-US", "ui.text.outboundprocessingexception2.message", "Outbound processing exception:"),
        new("ja-JP", "ui.text.outboundprocessingexception2.message", "出庫処理例外:"),
        new("zh-CN", "ui.text.outboundprocessingexception2.message", "出库处理异常："),
        new("zh-HK", "ui.text.outboundprocessingexception2.message", "出庫處理異常："),

        new("en-US", "ui.text.outboundprocessingfailed.error", "Outbound processing failed"),
        new("ja-JP", "ui.text.outboundprocessingfailed.error", "送信処理に失敗しました"),
        new("zh-CN", "ui.text.outboundprocessingfailed.error", "出库处理失败"),
        new("zh-HK", "ui.text.outboundprocessingfailed.error", "出庫處理失敗"),

        new("en-US", "ui.text.outboundprocessingfailed2.error", "Outbound processing failed:"),
        new("ja-JP", "ui.text.outboundprocessingfailed2.error", "出庫処理が失敗しました:"),
        new("zh-CN", "ui.text.outboundprocessingfailed2.error", "出库处理失败："),
        new("zh-HK", "ui.text.outboundprocessingfailed2.error", "出庫處理失敗："),

        new("en-US", "ui.text.outboundprocessingfaileddayday.error", "Outbound processing failed Day={Day}"),
        new("ja-JP", "ui.text.outboundprocessingfaileddayday.error", "出庫処理が失敗しました Day={Day}"),
        new("zh-CN", "ui.text.outboundprocessingfaileddayday.error", "出库处理失败 Day={Day}"),
        new("zh-HK", "ui.text.outboundprocessingfaileddayday.error", "出庫處理失敗 Day={Day}"),

        new("en-US", "ui.text.outboundquantity.message", "Outbound quantity"),
        new("ja-JP", "ui.text.outboundquantity.message", "出庫数量"),
        new("zh-CN", "ui.text.outboundquantity.message", "出库数量"),
        new("zh-HK", "ui.text.outboundquantity.message", "出庫數量"),

        new("en-US", "ui.text.outboundscansubmission.message", "Outbound scan submission"),
        new("ja-JP", "ui.text.outboundscansubmission.message", "アウトバウンドスキャン送信"),
        new("zh-CN", "ui.text.outboundscansubmission.message", "出库扫描提交"),
        new("zh-HK", "ui.text.outboundscansubmission.message", "出庫掃描提交"),

        new("en-US", "ui.text.outboundseriallist.message", "Outbound serial list"),
        new("ja-JP", "ui.text.outboundseriallist.message", "出荷シリアル一覧"),
        new("zh-CN", "ui.text.outboundseriallist.message", "出货序号清单"),
        new("zh-HK", "ui.text.outboundseriallist.message", "出貨序號清單"),

        new("en-US", "ui.text.outboundserialnumber.message", "Outbound serial number"),
        new("ja-JP", "ui.text.outboundserialnumber.message", "出庫番号"),
        new("zh-CN", "ui.text.outboundserialnumber.message", "出库序号"),
        new("zh-HK", "ui.text.outboundserialnumber.message", "出庫序號"),

        new("en-US", "ui.text.outboundserialnumbercontainsspecialc.invalid", "Outbound serial number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundserialnumbercontainsspecialc.invalid", "出庫番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundserialnumbercontainsspecialc.invalid", "出库序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundserialnumbercontainsspecialc.invalid", "出庫序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundserialnumberprocessing.message", "Outbound serial number processing"),
        new("ja-JP", "ui.text.outboundserialnumberprocessing.message", "送信シリアル番号の処理"),
        new("zh-CN", "ui.text.outboundserialnumberprocessing.message", "出库序号处理"),
        new("zh-HK", "ui.text.outboundserialnumberprocessing.message", "出庫序號處理"),

        new("en-US", "ui.text.outboundsystemidentification.message", "Outbound system identification"),
        new("ja-JP", "ui.text.outboundsystemidentification.message", "出庫システム識別"),
        new("zh-CN", "ui.text.outboundsystemidentification.message", "出库系统标识"),
        new("zh-HK", "ui.text.outboundsystemidentification.message", "出庫系統標識"),

        new("en-US", "ui.text.outboundsystemidentificationcontains.invalid", "Outbound system identification contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundsystemidentificationcontains.invalid", "出庫システム識別に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundsystemidentificationcontains.invalid", "出库系统标识包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundsystemidentificationcontains.invalid", "出庫系統標識包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundtransportationmethodcodecont.invalid", "Outbound transportation method code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundtransportationmethodcodecont.invalid", "出庫輸送方法コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundtransportationmethodcodecont.invalid", "出库运输方式代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundtransportationmethodcodecont.invalid", "出庫運輸方式代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundunlocking.message", "Outbound unlocking"),
        new("ja-JP", "ui.text.outboundunlocking.message", "アウトバウンドのロック解除"),
        new("zh-CN", "ui.text.outboundunlocking.message", "出库解锁"),
        new("zh-HK", "ui.text.outboundunlocking.message", "出庫解鎖"),

        new("en-US", "ui.text.outbounduser.message", "Outbound user"),
        new("ja-JP", "ui.text.outbounduser.message", "出庫ユーザー"),
        new("zh-CN", "ui.text.outbounduser.message", "出库用户"),
        new("zh-HK", "ui.text.outbounduser.message", "出庫用戶"),

        new("en-US", "ui.text.outboundusercontainsspecialcharacter.invalid", "Outbound user contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.outboundusercontainsspecialcharacter.invalid", "出庫ユーザーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.outboundusercontainsspecialcharacter.invalid", "出库用户包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.outboundusercontainsspecialcharacter.invalid", "出庫用戶包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.outboundwarehouseexpansiondetailslist.message", "Outbound warehouse expansion details list"),
        new("ja-JP", "ui.text.outboundwarehouseexpansiondetailslist.message", "アウトバウンド倉庫拡張詳細リスト"),
        new("zh-CN", "ui.text.outboundwarehouseexpansiondetailslist.message", "出库展开明细表"),
        new("zh-HK", "ui.text.outboundwarehouseexpansiondetailslist.message", "出庫展開明細表"),

        new("en-US", "ui.text.outofmemory.message", "Out of memory"),
        new("ja-JP", "ui.text.outofmemory.message", "メモリ不足"),
        new("zh-CN", "ui.text.outofmemory.message", "内存不足"),
        new("zh-HK", "ui.text.outofmemory.message", "記憶體不足"),

        new("en-US", "ui.text.outofwarehouse.hint", "View outbound scan records"),
        new("ja-JP", "ui.text.outofwarehouse.hint", "出庫スキャン記録を表示"),
        new("zh-CN", "ui.text.outofwarehouse.hint", "查看出库扫描记录"),
        new("zh-HK", "ui.text.outofwarehouse.hint", "查看出庫掃描記錄"),

        new("en-US", "ui.text.outofwarehouse.title", "Outbound"),
        new("ja-JP", "ui.text.outofwarehouse.title", "出庫"),
        new("zh-CN", "ui.text.outofwarehouse.title", "出库"),
        new("zh-HK", "ui.text.outofwarehouse.title", "出庫"),

        new("en-US", "ui.text.pagenumber.hint", "Enter a page number to jump"),
        new("ja-JP", "ui.text.pagenumber.hint", "移動するページ番号を入力"),
        new("zh-CN", "ui.text.pagenumber.hint", "输入要跳转的页码"),
        new("zh-HK", "ui.text.pagenumber.hint", "輸入要跳轉的頁碼"),

        new("en-US", "ui.text.pagepageindexpagecount.message", "Page {PageIndex} / {PageCount}"),
        new("ja-JP", "ui.text.pagepageindexpagecount.message", "ページ {PageIndex} / {PageCount}"),
        new("zh-CN", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 页"),
        new("zh-HK", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 頁"),

        new("en-US", "ui.text.pagerprefix.fragment", "Page"),
        new("ja-JP", "ui.text.pagerprefix.fragment", "ページ"),
        new("zh-CN", "ui.text.pagerprefix.fragment", "第"),
        new("zh-HK", "ui.text.pagerprefix.fragment", "第"),

        new("en-US", "ui.text.pagersuffix.fragment", "of {PageCount}"),
        new("ja-JP", "ui.text.pagersuffix.fragment", "/ {PageCount}"),
        new("zh-CN", "ui.text.pagersuffix.fragment", "页，共 {PageCount} 页"),
        new("zh-HK", "ui.text.pagersuffix.fragment", "頁，共 {PageCount} 頁"),

        new("en-US", "ui.text.pagesize.hint", "Choose how many rows to show per page"),
        new("ja-JP", "ui.text.pagesize.hint", "1ページに表示する件数を選択"),
        new("zh-CN", "ui.text.pagesize.hint", "选择每页显示条数"),
        new("zh-HK", "ui.text.pagesize.hint", "選擇每頁顯示條數"),

        new("en-US", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} / page"),
        new("ja-JP", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} 件/ページ"),
        new("zh-CN", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}条/页"),
        new("zh-HK", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}條/頁"),

        new("en-US", "ui.text.pageunit.label", "Page"),
        new("ja-JP", "ui.text.pageunit.label", "ページ"),
        new("zh-CN", "ui.text.pageunit.label", "页"),
        new("zh-HK", "ui.text.pageunit.label", "頁"),

        new("en-US", "ui.text.parentid.label", "Parent Id"),
        new("ja-JP", "ui.text.parentid.label", "親 Id"),
        new("zh-CN", "ui.text.parentid.label", "父 Id"),
        new("zh-HK", "ui.text.parentid.label", "父 Id"),

        new("en-US", "ui.text.parentid.invalid", "Parent menu Id is invalid."),
        new("ja-JP", "ui.text.parentid.invalid", "親メニュー Id が正しくありません。"),
        new("zh-CN", "ui.text.parentid.invalid", "父菜单 Id 不正确。"),
        new("zh-HK", "ui.text.parentid.invalid", "父選單 Id 不正確。"),

        new("en-US", "ui.text.parentpermissioncode.message", "Parent menu code"),
        new("ja-JP", "ui.text.parentpermissioncode.message", "親メニューコード"),
        new("zh-CN", "ui.text.parentpermissioncode.message", "父菜单编码"),
        new("zh-HK", "ui.text.parentpermissioncode.message", "父選單編碼"),

        new("en-US", "ui.text.parentpermissioncodecontainsspecialc.invalid", "Parent menu code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.parentpermissioncodecontainsspecialc.invalid", "親メニューコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父菜单编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父選單編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.passwordhash.message", "Password hash"),
        new("ja-JP", "ui.text.passwordhash.message", "パスワードハッシュ"),
        new("zh-CN", "ui.text.passwordhash.message", "密码哈希"),
        new("zh-HK", "ui.text.passwordhash.message", "密碼雜湊"),

        new("en-US", "ui.text.passwordinput.title", "Password input"),
        new("ja-JP", "ui.text.passwordinput.title", "パスワード入力"),
        new("zh-CN", "ui.text.passwordinput.title", "密码输入"),
        new("zh-HK", "ui.text.passwordinput.title", "密碼輸入"),
        new("en-US", "ui.text.passwordmanagement.hint", "Update database and mail passwords"),
        new("ja-JP", "ui.text.passwordmanagement.hint", "データベースとメールのパスワードを更新"),
        new("zh-CN", "ui.text.passwordmanagement.hint", "更新数据库与邮件密码"),
        new("zh-HK", "ui.text.passwordmanagement.hint", "更新資料庫與郵件密碼"),

        new("en-US", "ui.text.passwordmanagement.menu", "Password management"),
        new("ja-JP", "ui.text.passwordmanagement.menu", "パスワード管理"),
        new("zh-CN", "ui.text.passwordmanagement.menu", "密码管理"),
        new("zh-HK", "ui.text.passwordmanagement.menu", "密碼管理"),

        new("en-US", "ui.text.paused.message", "Paused"),
        new("ja-JP", "ui.text.paused.message", "一時停止"),
        new("zh-CN", "ui.text.paused.message", "暂停"),
        new("zh-HK", "ui.text.paused.message", "暫停"),

        new("en-US", "ui.text.permission.hint", "View system menus and buttons"),
        new("ja-JP", "ui.text.permission.hint", "システムメニューとボタンを表示"),
        new("zh-CN", "ui.text.permission.hint", "查看系统菜单与按钮"),
        new("zh-HK", "ui.text.permission.hint", "查看系統選單與按鈕"),

        new("en-US", "ui.text.permission.title", "Menu"),
        new("ja-JP", "ui.text.permission.title", "メニュー"),
        new("zh-CN", "ui.text.permission.title", "系统菜单"),
        new("zh-HK", "ui.text.permission.title", "系統選單"),

        new("en-US", "ui.text.permission2.message", "License"),
        new("ja-JP", "ui.text.permission2.message", "ライセンス"),
        new("zh-CN", "ui.text.permission2.message", "许可"),
        new("zh-HK", "ui.text.permission2.message", "許可"),

        new("en-US", "ui.text.permissionalreadyexists.message", "System menu already exists:"),
        new("ja-JP", "ui.text.permissionalreadyexists.message", "システムメニューは既に存在します："),
        new("zh-CN", "ui.text.permissionalreadyexists.message", "系统菜单已存在："),
        new("zh-HK", "ui.text.permissionalreadyexists.message", "系統選單已存在："),

        new("en-US", "ui.text.menucode.label", "Menu code"),
        new("ja-JP", "ui.text.menucode.label", "メニューコード"),
        new("zh-CN", "ui.text.menucode.label", "菜单编码"),
        new("zh-HK", "ui.text.menucode.label", "選單編碼"),

        new("en-US", "ui.text.menucode.hint", "Enter the menu code"),
        new("ja-JP", "ui.text.menucode.hint", "メニューコードを入力"),
        new("zh-CN", "ui.text.menucode.hint", "输入菜单编码"),
        new("zh-HK", "ui.text.menucode.hint", "輸入選單編碼"),

        new("en-US", "ui.text.menucode.invalid", "Menu code format is invalid."),
        new("ja-JP", "ui.text.menucode.invalid", "メニューコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.menucode.invalid", "菜单编码格式不正确。"),
        new("zh-HK", "ui.text.menucode.invalid", "選單編碼格式不正確。"),

        new("en-US", "ui.text.menuname.label", "Menu name"),
        new("ja-JP", "ui.text.menuname.label", "メニュー名"),
        new("zh-CN", "ui.text.menuname.label", "菜单名称"),
        new("zh-HK", "ui.text.menuname.label", "選單名稱"),

        new("en-US", "ui.text.menutype.label", "Menu type"),
        new("ja-JP", "ui.text.menutype.label", "メニュータイプ"),
        new("zh-CN", "ui.text.menutype.label", "菜单类型"),
        new("zh-HK", "ui.text.menutype.label", "選單類型"),

        new("en-US", "ui.text.permissionencoding.label", "Permission code"),
        new("ja-JP", "ui.text.permissionencoding.label", "権限コード"),
        new("zh-CN", "ui.text.permissionencoding.label", "权限编码"),
        new("zh-HK", "ui.text.permissionencoding.label", "權限編碼"),

        new("en-US", "ui.text.permissioncode.label", "Permission code"),
        new("ja-JP", "ui.text.permissioncode.label", "権限コード"),
        new("zh-CN", "ui.text.permissioncode.label", "权限编码"),
        new("zh-HK", "ui.text.permissioncode.label", "權限編碼"),

        new("en-US", "ui.text.permissioncodecontainsspecialcharact.invalid", "Permission code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissioncodecontainsspecialcharact.invalid", "権限コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissioncodecontainsspecialcharact.invalid", "权限编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissioncodecontainsspecialcharact.invalid", "權限編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissioncodenameandtypecannotbeempty.required", "Permission code, name and type cannot be empty."),
        new("ja-JP", "ui.text.permissioncodenameandtypecannotbeempty.required", "権限コード、名称、タイプは空にできません。"),
        new("zh-CN", "ui.text.permissioncodenameandtypecannotbeempty.required", "权限编码、名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissioncodenameandtypecannotbeempty.required", "權限編碼、名稱和類型不能為空。"),

        new("en-US", "ui.text.permissioncodenametype.placeholder", "Menu code / name / type / permission code"),
        new("ja-JP", "ui.text.permissioncodenametype.placeholder", "メニューコード / 名前 / タイプ / 権限コード"),
        new("zh-CN", "ui.text.permissioncodenametype.placeholder", "菜单编码 / 名称 / 类型 / 权限编码"),
        new("zh-HK", "ui.text.permissioncodenametype.placeholder", "選單編碼 / 名稱 / 類型 / 權限編碼"),

        new("en-US", "ui.text.permissioncodeselected.message", "Permission code selected:"),
        new("ja-JP", "ui.text.permissioncodeselected.message", "選択済みの権限コード："),
        new("zh-CN", "ui.text.permissioncodeselected.message", "已选用权限编码："),
        new("zh-HK", "ui.text.permissioncodeselected.message", "已選用權限編碼："),

        new("en-US", "ui.text.permissiondoesnotexist.message", "System menu does not exist."),
        new("ja-JP", "ui.text.permissiondoesnotexist.message", "システムメニューが存在しません。"),
        new("zh-CN", "ui.text.permissiondoesnotexist.message", "系统菜单不存在。"),
        new("zh-HK", "ui.text.permissiondoesnotexist.message", "系統選單不存在。"),

        new("en-US", "ui.text.permissioninformationtable.message", "System menu table"),
        new("ja-JP", "ui.text.permissioninformationtable.message", "システムメニュー表"),
        new("zh-CN", "ui.text.permissioninformationtable.message", "系统菜单表"),
        new("zh-HK", "ui.text.permissioninformationtable.message", "系統選單表"),

        new("en-US", "ui.text.permissionmanagement.hint", "Open identity and permission management"),
        new("ja-JP", "ui.text.permissionmanagement.hint", "ユーザー認証と権限管理を開く"),
        new("zh-CN", "ui.text.permissionmanagement.hint", "打开身份认证与权限管理"),
        new("zh-HK", "ui.text.permissionmanagement.hint", "開啟身份認證與權限管理"),

        new("en-US", "ui.text.permissionmanagement.menu", "Identity"),
        new("ja-JP", "ui.text.permissionmanagement.menu", "ユーザー認証"),
        new("zh-CN", "ui.text.permissionmanagement.menu", "身份认证"),
        new("zh-HK", "ui.text.permissionmanagement.menu", "身份認證"),

        new("en-US", "ui.text.permissionname.message", "Menu name"),
        new("ja-JP", "ui.text.permissionname.message", "メニュー名"),
        new("zh-CN", "ui.text.permissionname.message", "菜单名称"),
        new("zh-HK", "ui.text.permissionname.message", "選單名稱"),

        new("en-US", "ui.text.permissionnameandtypecannotbeempty.required", "Menu name and type cannot be empty."),
        new("ja-JP", "ui.text.permissionnameandtypecannotbeempty.required", "メニュー名とタイプは空にできません。"),
        new("zh-CN", "ui.text.permissionnameandtypecannotbeempty.required", "菜单名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissionnameandtypecannotbeempty.required", "選單名稱和類型不能為空。"),

        new("en-US", "ui.text.permissionnamecontainsspecialcharact.invalid", "Menu name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissionnamecontainsspecialcharact.invalid", "メニュー名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissionnamecontainsspecialcharact.invalid", "菜单名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissionnamecontainsspecialcharact.invalid", "選單名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissionquery.message", "Query system menus"),
        new("ja-JP", "ui.text.permissionquery.message", "システムメニューの照会"),
        new("zh-CN", "ui.text.permissionquery.message", "系统菜单查询"),
        new("zh-HK", "ui.text.permissionquery.message", "系統選單查詢"),

        new("en-US", "ui.text.permshavebeenadded.message", "System menus have been added:"),
        new("ja-JP", "ui.text.permshavebeenadded.message", "システムメニューが追加されました："),
        new("zh-CN", "ui.text.permshavebeenadded.message", "已新增系统菜单："),
        new("zh-HK", "ui.text.permshavebeenadded.message", "已新增系統選單："),

        new("en-US", "ui.text.permshavebeenrefreshed.message", "System menus have been refreshed"),
        new("ja-JP", "ui.text.permshavebeenrefreshed.message", "システムメニューが更新されました"),
        new("zh-CN", "ui.text.permshavebeenrefreshed.message", "系统菜单已刷新"),
        new("zh-HK", "ui.text.permshavebeenrefreshed.message", "系統選單已重新整理"),

        new("en-US", "ui.text.permsloaded.success", "System menus loaded"),
        new("ja-JP", "ui.text.permsloaded.success", "システムメニューの読み込みが完了しました"),
        new("zh-CN", "ui.text.permsloaded.success", "系统菜单加载完成"),
        new("zh-HK", "ui.text.permsloaded.success", "系統選單載入完成"),
        new("en-US", "ui.text.permsrefresh.message", "Refresh system menus"),
        new("ja-JP", "ui.text.permsrefresh.message", "システムメニューの更新"),
        new("zh-CN", "ui.text.permsrefresh.message", "系统菜单刷新"),
        new("zh-HK", "ui.text.permsrefresh.message", "系統選單重新整理"),

        new("en-US", "ui.text.permsremoved.message", "System menus removed:"),
        new("ja-JP", "ui.text.permsremoved.message", "システムメニューが削除されました："),
        new("zh-CN", "ui.text.permsremoved.message", "已删除系统菜单："),
        new("zh-HK", "ui.text.permsremoved.message", "已刪除系統選單："),

        new("en-US", "ui.text.permissiontype.message", "Menu type"),
        new("ja-JP", "ui.text.permissiontype.message", "メニュータイプ"),
        new("zh-CN", "ui.text.permissiontype.message", "菜单类型"),
        new("zh-HK", "ui.text.permissiontype.message", "選單類型"),

        new("en-US", "ui.text.permissiontypecontainsspecialcharact.invalid", "Menu type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissiontypecontainsspecialcharact.invalid", "メニュータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissiontypecontainsspecialcharact.invalid", "菜单类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissiontypecontainsspecialcharact.invalid", "選單類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissiontypemustbeallmenuorbutton.message", "Menu type must be All, Menu, or Button."),
        new("ja-JP", "ui.text.permissiontypemustbeallmenuorbutton.message", "メニュータイプは、すべて、メニュー、またはボタンのいずれかでなければなりません。"),
        new("zh-CN", "ui.text.permissiontypemustbeallmenuorbutton.message", "菜单类型必须是全部、菜单或按钮。"),
        new("zh-HK", "ui.text.permissiontypemustbeallmenuorbutton.message", "選單類型必須是全部、選單或按鈕。"),

        new("en-US", "ui.text.permname.invalid", "Menu name format is invalid."),
        new("ja-JP", "ui.text.permname.invalid", "メニュー名の形式が正しくありません。"),
        new("zh-CN", "ui.text.permname.invalid", "菜单名称格式不正确。"),
        new("zh-HK", "ui.text.permname.invalid", "選單名稱格式不正確。"),

        new("en-US", "ui.text.permrecords.fragment", " system menu records."),
        new("ja-JP", "ui.text.permrecords.fragment", " 件のシステムメニュー。"),
        new("zh-CN", "ui.text.permrecords.fragment", " 条系统菜单。"),
        new("zh-HK", "ui.text.permrecords.fragment", " 條系統選單。"),

        new("en-US", "ui.text.permrecordsirreversible.fragment", " system menu records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.permrecordsirreversible.fragment", " 件のシステムメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.permrecordsirreversible.fragment", " 条系统菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.permrecordsirreversible.fragment", " 條系統選單？刪除後不可恢復。"),

        new("en-US", "ui.text.perpage.message", "Per page"),
        new("ja-JP", "ui.text.perpage.message", "1ページあたり"),
        new("zh-CN", "ui.text.perpage.message", "每页"),
        new("zh-HK", "ui.text.perpage.message", "每頁"),

        new("en-US", "ui.text.physicaldisk.label", "Physical disk "),
        new("ja-JP", "ui.text.physicaldisk.label", "物理ディスク "),
        new("zh-CN", "ui.text.physicaldisk.label", "物理磁盘 "),
        new("zh-HK", "ui.text.physicaldisk.label", "物理磁碟 "),

        new("en-US", "ui.text.pleaseenter.placeholder", "Enter {Name}"),
        new("ja-JP", "ui.text.pleaseenter.placeholder", "{Name}を入力してください"),
        new("zh-CN", "ui.text.pleaseenter.placeholder", "请输入{Name}"),
        new("zh-HK", "ui.text.pleaseenter.placeholder", "請輸入{Name}"),

        new("en-US", "ui.text.pleaseenterausername.required", "Please enter a user code."),
        new("ja-JP", "ui.text.pleaseenterausername.required", "ユーザーコードを入力してください。"),
        new("zh-CN", "ui.text.pleaseenterausername.required", "请输入用户编码。"),
        new("zh-HK", "ui.text.pleaseenterausername.required", "請輸入用戶編碼。"),
        new("en-US", "ui.text.pleaseenterkeywordquery.message", "Please enter a keyword to query"),
        new("ja-JP", "ui.text.pleaseenterkeywordquery.message", "キーワードを入力して検索してください"),
        new("zh-CN", "ui.text.pleaseenterkeywordquery.message", "请输入关键字查询"),
        new("zh-HK", "ui.text.pleaseenterkeywordquery.message", "請輸入關鍵字查詢"),

        new("en-US", "ui.text.pleaseenterthekeyword.message", "Please enter the keyword ("),
        new("ja-JP", "ui.text.pleaseenterthekeyword.message", "キーワードを入力してください（"),
        new("zh-CN", "ui.text.pleaseenterthekeyword.message", "请输入关键字（"),
        new("zh-HK", "ui.text.pleaseenterthekeyword.message", "請輸入關鍵字（"),

        new("en-US", "ui.text.pleaseentertheunlockpasswordintheemail.required", "Please enter the unlock password in the email."),
        new("ja-JP", "ui.text.pleaseentertheunlockpasswordintheemail.required", "メールに記載されているロック解除パスワードを入力してください。"),
        new("zh-CN", "ui.text.pleaseentertheunlockpasswordintheemail.required", "请输入邮件中的解锁密码。"),
        new("zh-HK", "ui.text.pleaseentertheunlockpasswordintheemail.required", "請輸入郵件中的解鎖密碼。"),

        new("en-US", "ui.text.pleaseenteruser.placeholder", "Please enter a user code"),
        new("ja-JP", "ui.text.pleaseenteruser.placeholder", "ユーザーコードを入力してください"),
        new("zh-CN", "ui.text.pleaseenteruser.placeholder", "请输入用户编码"),
        new("zh-HK", "ui.text.pleaseenteruser.placeholder", "請輸入用戶編碼"),

        new("en-US", "ui.text.pleasefillinthedatabase.required", "Please fill in the database."),
        new("ja-JP", "ui.text.pleasefillinthedatabase.required", "データベースを入力してください。"),
        new("zh-CN", "ui.text.pleasefillinthedatabase.required", "请填写数据库。"),
        new("zh-HK", "ui.text.pleasefillinthedatabase.required", "請填寫資料庫。"),

        new("en-US", "ui.text.pleasefillintheserver.required", "Please fill in the server."),
        new("ja-JP", "ui.text.pleasefillintheserver.required", "サーバーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheserver.required", "请填写服务器。"),
        new("zh-HK", "ui.text.pleasefillintheserver.required", "請填寫伺服器。"),

        new("en-US", "ui.text.pleasefillintheshippingordernumber.required", "Please fill in the shipping order number."),
        new("ja-JP", "ui.text.pleasefillintheshippingordernumber.required", "出荷伝票番号を入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheshippingordernumber.required", "请填写出货单号。"),
        new("zh-HK", "ui.text.pleasefillintheshippingordernumber.required", "請填寫出貨單號。"),

        new("en-US", "ui.text.pleasefillintheshippingordernumberandsel.required", "Please fill in the shipping order number and select the shipping destination/transportation method and scan the barcode."),
        new("ja-JP", "ui.text.pleasefillintheshippingordernumberandsel.required", "出荷伝票番号を入力し、仕向/輸送手段を選択してからバーコードをスキャンしてください。"),
        new("zh-CN", "ui.text.pleasefillintheshippingordernumberandsel.required", "请填写出货单号并选择仕向/运输方式后扫描条码。"),
        new("zh-HK", "ui.text.pleasefillintheshippingordernumberandsel.required", "請填寫出貨單號並選擇仕向/運輸方式後掃描條碼。"),

        new("en-US", "ui.text.pleasefillintheuser.required", "Please fill in the database user."),
        new("ja-JP", "ui.text.pleasefillintheuser.required", "データベースユーザーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheuser.required", "请填写数据库用户。"),
        new("zh-HK", "ui.text.pleasefillintheuser.required", "請填寫資料庫用戶。"),

        new("en-US", "ui.text.receivetheitemintothewarehousebeforeship.error", "Receive the item into the warehouse before shipping it out. Unlock the error first."),
        new("ja-JP", "ui.text.receivetheitemintothewarehousebeforeship.error", "まず入庫してから出庫してください。エラーの場合はロックを解除する必要があります。"),
        new("zh-CN", "ui.text.receivetheitemintothewarehousebeforeship.error", "请先入库再出库，错误需解锁。"),
        new("zh-HK", "ui.text.receivetheitemintothewarehousebeforeship.error", "請先入庫再出庫，錯誤需解鎖。"),

        new("en-US", "ui.text.pleasequerythedatafirstandthen.message", "Please query the data first and then"),
        new("ja-JP", "ui.text.pleasequerythedatafirstandthen.message", "まずデータを検索してから"),
        new("zh-CN", "ui.text.pleasequerythedatafirstandthen.message", "请先查询出数据再"),
        new("zh-HK", "ui.text.pleasequerythedatafirstandthen.message", "請先查詢出資料再"),

        new("en-US", "ui.text.pleasequerythedatafirstandthenexportit.message", "Please query the data first and then export it."),
        new("ja-JP", "ui.text.pleasequerythedatafirstandthenexportit.message", "データをエクスポートする前に、まずデータを検索してください。"),
        new("zh-CN", "ui.text.pleasequerythedatafirstandthenexportit.message", "请先查询出数据再导出。"),
        new("zh-HK", "ui.text.pleasequerythedatafirstandthenexportit.message", "請先查詢出資料再匯出。"),

        new("en-US", "ui.text.pleaseselect.placeholder", "Select {Name}"),
        new("ja-JP", "ui.text.pleaseselect.placeholder", "{Name}を選択してください"),
        new("zh-CN", "ui.text.pleaseselect.placeholder", "请选择{Name}"),
        new("zh-HK", "ui.text.pleaseselect.placeholder", "請選擇{Name}"),

        new("en-US", "ui.text.pleaseselectadateormonthtoquery.required", "Please select a date or month to query."),
        new("ja-JP", "ui.text.pleaseselectadateormonthtoquery.required", "日付または月を選択してから検索してください。"),
        new("zh-CN", "ui.text.pleaseselectadateormonthtoquery.required", "请选择日期或月份后查询。"),
        new("zh-HK", "ui.text.pleaseselectadateormonthtoquery.required", "請選擇日期或月份後查詢。"),

        new("en-US", "ui.text.pleaseselectadestinationtodelete.required", "Please select a transportation method to delete."),
        new("ja-JP", "ui.text.pleaseselectadestinationtodelete.required", "削除する輸送手段を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectadestinationtodelete.required", "请选择要删除的运输方式。"),
        new("zh-HK", "ui.text.pleaseselectadestinationtodelete.required", "請選擇要刪除的運輸方式。"),

        new("en-US", "ui.text.pleaseselectthedestinationtoupdatefirst.message", "Please select the transportation method to update first."),
        new("ja-JP", "ui.text.pleaseselectthedestinationtoupdatefirst.message", "まず、更新する輸送手段を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthedestinationtoupdatefirst.message", "请先选择要更新的运输方式。"),
        new("zh-HK", "ui.text.pleaseselectthedestinationtoupdatefirst.message", "請先選擇要更新的運輸方式。"),

        new("en-US", "ui.text.pleaseselecttheexportscope.required", "Please select the export scope."),
        new("ja-JP", "ui.text.pleaseselecttheexportscope.required", "エクスポート範囲を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheexportscope.required", "请选择导出范围。"),
        new("zh-HK", "ui.text.pleaseselecttheexportscope.required", "請選擇匯出范圍。"),

        new("en-US", "ui.text.pleaseselecttheitemstobedeleted.required", "Please select the items to be deleted."),
        new("ja-JP", "ui.text.pleaseselecttheitemstobedeleted.required", "削除する部品を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheitemstobedeleted.required", "请选择要删除的物料。"),
        new("zh-HK", "ui.text.pleaseselecttheitemstobedeleted.required", "請選擇要刪除的物料。"),

        new("en-US", "ui.text.pleaseselectthematerialtobeupdatedfirst.message", "Please select the material to be updated first."),
        new("ja-JP", "ui.text.pleaseselectthematerialtobeupdatedfirst.message", "まず、更新する資材を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthematerialtobeupdatedfirst.message", "请先选择要更新的物料。"),
        new("zh-HK", "ui.text.pleaseselectthematerialtobeupdatedfirst.message", "請先選擇要更新的物料。"),

        new("en-US", "ui.text.pleaseselectthemodelyouwanttodelete.required", "Please select the shipping destination you want to delete."),
        new("ja-JP", "ui.text.pleaseselectthemodelyouwanttodelete.required", "削除する仕向を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthemodelyouwanttodelete.required", "请选择要删除的仕向。"),
        new("zh-HK", "ui.text.pleaseselectthemodelyouwanttodelete.required", "請選擇要刪除的仕向。"),

        new("en-US", "ui.text.pleaseselectthemodelyouwanttoupdatefirst.message", "Please select the shipping destination you want to update first."),
        new("ja-JP", "ui.text.pleaseselectthemodelyouwanttoupdatefirst.message", "まず、更新する仕向を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthemodelyouwanttoupdatefirst.message", "请先选择要更新的仕向。"),
        new("zh-HK", "ui.text.pleaseselectthemodelyouwanttoupdatefirst.message", "請先選擇要更新的仕向。"),

        new("en-US", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "Please select the system menus you want to delete first."),
        new("ja-JP", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "まず、削除するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "请先选择要删除的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermsyouwanttodeletefirst.message", "請先選擇要刪除的系統選單。"),

        new("en-US", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "Please select the system menus you want to edit first."),
        new("ja-JP", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "まず、編集するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "请先选择要编辑的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermsyouwanttoeditfirst.message", "請先選擇要編輯的系統選單。"),

        new("en-US", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "Please select the Role Menuss you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "まず、削除するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "请先选择要删除的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolemenusyouwanttodeletef.message", "請先選擇要刪除的角色選單。"),

        new("en-US", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "Please select the Role Menuss you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "まず、編集するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "请先选择要编辑的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message", "請先選擇要編輯的角色選單。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "Please select the role you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "まず、削除するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "请先选择要删除的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "請先選擇要刪除的角色。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "Please select the role you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "まず、編集するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "请先选择要编辑的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "請先選擇要編輯的角色。"),

        new("en-US", "ui.text.pleaseselecttheuserroletodeletefirst.message", "Please select the User Roles to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroletodeletefirst.message", "まず、削除するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroletodeletefirst.message", "请先选择要删除的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroletodeletefirst.message", "請先選擇要刪除的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "Please select the User Roles you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "まず、編集するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "请先选择要编辑的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "請先選擇要編輯的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertodeletefirst.message", "Please select the user to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheusertodeletefirst.message", "まず、削除するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertodeletefirst.message", "请先选择要删除的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertodeletefirst.message", "請先選擇要刪除的用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertoeditfirst.message", "Please select the user to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheusertoeditfirst.message", "まず、編集するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertoeditfirst.message", "请先选择要编辑的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertoeditfirst.message", "請先選擇要編輯的用戶。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst.message", "Please select what you want to delete first"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst.message", "まず、削除するものを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst.message", "请先选择要删除的"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst.message", "請先選擇要刪除的"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "Please select what you want to delete firstTranslation。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "削除する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "请先选择要删除的翻译。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "請先選擇要刪除的翻譯。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "Please select what you want to delete firstCulture。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "削除する言語を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "请先选择要删除的语言。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "請先選擇要刪除的語言。"),

        new("en-US", "ui.text.points.label", " points"),
        new("ja-JP", "ui.text.points.label", " 分"),
        new("zh-CN", "ui.text.points.label", " 分"),
        new("zh-HK", "ui.text.points.label", " 分"),

        new("en-US", "ui.text.port.label", "Port"),
        new("ja-JP", "ui.text.port.label", "ポート"),
        new("zh-CN", "ui.text.port.label", "端口"),
        new("zh-HK", "ui.text.port.label", "端口"),

        new("en-US", "ui.text.postgresql.label", "PostgreSQL"),
        new("ja-JP", "ui.text.postgresql.label", "PostgreSQL"),
        new("zh-CN", "ui.text.postgresql.label", "PostgreSQL"),
        new("zh-HK", "ui.text.postgresql.label", "PostgreSQL"),
        new("en-US", "ui.text.press.message", "Press"),
        new("ja-JP", "ui.text.press.message", "次で並べ替えます："),
        new("zh-CN", "ui.text.press.message", "将按 "),
        new("zh-HK", "ui.text.press.message", "將按 "),

        new("en-US", "ui.text.previouspage.hint", "Go to the previous page"),
        new("ja-JP", "ui.text.previouspage.hint", "前のページへ移動"),
        new("zh-CN", "ui.text.previouspage.hint", "转到上一页"),
        new("zh-HK", "ui.text.previouspage.hint", "轉到上一頁"),

        new("en-US", "ui.text.primarykeyguid.label", "Primary key GUID"),
        new("ja-JP", "ui.text.primarykeyguid.label", "主キーGUID"),
        new("zh-CN", "ui.text.primarykeyguid.label", "主键 GUID"),
        new("zh-HK", "ui.text.primarykeyguid.label", "主鍵 GUID"),

        new("en-US", "ui.text.primarykeyid.label", "Primary key ID"),
        new("ja-JP", "ui.text.primarykeyid.label", "主キーID"),
        new("zh-CN", "ui.text.primarykeyid.label", "主键 Id"),
        new("zh-HK", "ui.text.primarykeyid.label", "主鍵 Id"),

        new("en-US", "ui.text.primarykeyid.message", "Primary key ID"),
        new("ja-JP", "ui.text.primarykeyid.message", "主キーID"),
        new("zh-CN", "ui.text.primarykeyid.message", "主键 Id"),
        new("zh-HK", "ui.text.primarykeyid.message", "主鍵 Id"),

        new("en-US", "ui.text.printerinfo.label", "Printer information"),
        new("ja-JP", "ui.text.printerinfo.label", "プリンター情報"),
        new("zh-CN", "ui.text.printerinfo.label", "打印机信息"),
        new("zh-HK", "ui.text.printerinfo.label", "印表機資訊"),

        new("en-US", "ui.text.printing.status", "Printing"),
        new("ja-JP", "ui.text.printing.status", "印刷中"),
        new("zh-CN", "ui.text.printing.status", "正在打印"),
        new("zh-HK", "ui.text.printing.status", "正在列印"),

        new("en-US", "ui.text.process.message", "Process"),
        new("ja-JP", "ui.text.process.message", "プロセス"),
        new("zh-CN", "ui.text.process.message", "处理"),
        new("zh-HK", "ui.text.process.message", "處理"),

        new("en-US", "ui.text.processing.status", "Processing"),
        new("ja-JP", "ui.text.processing.status", "処理中"),
        new("zh-CN", "ui.text.processing.status", "正在处理"),
        new("zh-HK", "ui.text.processing.status", "正在處理"),

        new("en-US", "ui.text.product.message", "Product"),
        new("ja-JP", "ui.text.product.message", "製品"),
        new("zh-CN", "ui.text.product.message", "产品"),
        new("zh-HK", "ui.text.product.message", "產品"),

        new("en-US", "ui.text.productname.label", "Product name"),
        new("ja-JP", "ui.text.productname.label", "品名"),
        new("zh-CN", "ui.text.productname.label", "品名"),
        new("zh-HK", "ui.text.productname.label", "品名"),

        new("en-US", "ui.text.productnamecontainsspecialcharacters.invalid", "Product name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.productnamecontainsspecialcharacters.invalid", "品名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.productnamecontainsspecialcharacters.invalid", "品名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.productnamecontainsspecialcharacters.invalid", "品名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.productnumber.label", "Product number"),
        new("ja-JP", "ui.text.productnumber.label", "品番"),
        new("zh-CN", "ui.text.productnumber.label", "品号"),
        new("zh-HK", "ui.text.productnumber.label", "品號"),

        new("en-US", "ui.text.productnumbercontainsspecialcharacte.invalid", "Product number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.productnumbercontainsspecialcharacte.invalid", "品番に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.productnumbercontainsspecialcharacte.invalid", "品号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.productnumbercontainsspecialcharacte.invalid", "品號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.productnumberproductnameattributes.placeholder", "Product number/product name/attributes"),
        new("ja-JP", "ui.text.productnumberproductnameattributes.placeholder", "品番/品名/属性"),
        new("zh-CN", "ui.text.productnumberproductnameattributes.placeholder", "品号 / 品名 / 属性"),
        new("zh-HK", "ui.text.productnumberproductnameattributes.placeholder", "品號 / 品名 / 屬性"),

        new("en-US", "ui.text.products.message", "Products:"),
        new("ja-JP", "ui.text.products.message", "製品:"),
        new("zh-CN", "ui.text.products.message", "产品："),
        new("zh-HK", "ui.text.products.message", "產品："),

        new("en-US", "ui.text.programpath.message", "Program path"),
        new("ja-JP", "ui.text.programpath.message", "プログラムパス"),
        new("zh-CN", "ui.text.programpath.message", "程序路径"),
        new("zh-HK", "ui.text.programpath.message", "程式路徑"),

        new("en-US", "ui.text.properties.label", "Properties"),
        new("ja-JP", "ui.text.properties.label", "属性"),
        new("zh-CN", "ui.text.properties.label", "属性"),
        new("zh-HK", "ui.text.properties.label", "屬性"),

        new("en-US", "ui.text.propertiescontainsspecialcharactersp.invalid", "Properties contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.propertiescontainsspecialcharactersp.invalid", "属性に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.propertiescontainsspecialcharactersp.invalid", "属性包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.propertiescontainsspecialcharactersp.invalid", "屬性包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "Proprietary software. Unauthorized copying, modification, distribution or other use is prohibited."),
        new("ja-JP", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "専用ソフトウェア。許可なく複製、改変、配布、またはその他の目的で使用することはできません。"),
        new("zh-CN", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "专有软件。未经授权不得复制、修改、分发或用于其他用途。"),
        new("zh-HK", "ui.text.proprietarysoftwareunauthorizedcopyingmo.message", "專有軟件。未經授權不得複製、修改、分發或用於其他用途。"),

        new("en-US", "ui.text.quantity.label", "Quantity"),
        new("ja-JP", "ui.text.quantity.label", "数量"),
        new("zh-CN", "ui.text.quantity.label", "数量"),
        new("zh-HK", "ui.text.quantity.label", "數量"),

        new("en-US", "ui.text.query.fragment", ") to query"),
        new("ja-JP", "ui.text.query.fragment", "）で検索"),
        new("zh-CN", "ui.text.query.fragment", "）查询"),
        new("zh-HK", "ui.text.query.fragment", "）查詢"),

        new("en-US", "ui.text.query2.hint", "Query with the current conditions"),
        new("ja-JP", "ui.text.query2.hint", "現在の条件で検索"),
        new("zh-CN", "ui.text.query2.hint", "按当前条件查询"),
        new("zh-HK", "ui.text.query2.hint", "按目前條件查詢"),

        new("en-US", "ui.text.query2.label", "Query"),
        new("ja-JP", "ui.text.query2.label", "検索"),
        new("zh-CN", "ui.text.query2.label", "查询"),
        new("zh-HK", "ui.text.query2.label", "查詢"),

        new("en-US", "ui.text.querycompleted.success", "Query completed"),
        new("ja-JP", "ui.text.querycompleted.success", "クエリが完了しました"),
        new("zh-CN", "ui.text.querycompleted.success", "查询完成"),
        new("zh-HK", "ui.text.querycompleted.success", "查詢完成"),

        new("en-US", "ui.text.queryfailed.error", "Query failed"),
        new("ja-JP", "ui.text.queryfailed.error", "クエリが失敗しました"),
        new("zh-CN", "ui.text.queryfailed.error", "查询失败"),
        new("zh-HK", "ui.text.queryfailed.error", "查詢失敗"),

        new("en-US", "ui.text.queryfailed2.error", "Query failed:"),
        new("ja-JP", "ui.text.queryfailed2.error", "クエリが失敗しました:"),
        new("zh-CN", "ui.text.queryfailed2.error", "查询失败："),
        new("zh-HK", "ui.text.queryfailed2.error", "查詢失敗："),

        new("en-US", "ui.text.querying.status", "Querying"),
        new("ja-JP", "ui.text.querying.status", "照会中"),
        new("zh-CN", "ui.text.querying.status", "正在查询"),
        new("zh-HK", "ui.text.querying.status", "正在查詢"),

        new("en-US", "ui.text.queryinglogs.status", "Querying logs。"),
        new("ja-JP", "ui.text.queryinglogs.status", "システムログを検索しています。"),
        new("zh-CN", "ui.text.queryinglogs.status", "正在查询系统日志。"),
        new("zh-HK", "ui.text.queryinglogs.status", "正在查詢系統日誌。"),

        new("en-US", "ui.text.queryingsystemlog.status", "Querying logs"),
        new("ja-JP", "ui.text.queryingsystemlog.status", "システムログを照会中"),
        new("zh-CN", "ui.text.queryingsystemlog.status", "正在查询系统日志"),
        new("zh-HK", "ui.text.queryingsystemlog.status", "正在查詢系統日誌"),

        new("en-US", "ui.text.querysystemlog.message", "Query logs"),
        new("ja-JP", "ui.text.querysystemlog.message", "ログを照会"),
        new("zh-CN", "ui.text.querysystemlog.message", "查询系统日志"),
        new("zh-HK", "ui.text.querysystemlog.message", "查詢系統日誌"),

        new("en-US", "ui.text.readonly.message", "Read only"),
        new("ja-JP", "ui.text.readonly.message", "読み取り専用"),
        new("zh-CN", "ui.text.readonly.message", "只读"),
        new("zh-HK", "ui.text.readonly.message", "只讀"),

        new("en-US", "ui.text.remark.label", "Remark"),
        new("ja-JP", "ui.text.remark.label", "備考"),
        new("zh-CN", "ui.text.remark.label", "备注"),
        new("zh-HK", "ui.text.remark.label", "備註"),

        new("en-US", "ui.text.ready.message", "Ready"),
        new("ja-JP", "ui.text.ready.message", "準備完了"),
        new("zh-CN", "ui.text.ready.message", "就绪"),
        new("zh-HK", "ui.text.ready.message", "就緒"),

        new("en-US", "ui.text.readypleasescanthebarcodeandpressenter.message", "Ready, please scan the barcode and press Enter."),
        new("ja-JP", "ui.text.readypleasescanthebarcodeandpressenter.message", "準備完了。バーコードをスキャンしてからEnterキーを押してください。"),
        new("zh-CN", "ui.text.readypleasescanthebarcodeandpressenter.message", "就绪，请扫描条码后回车。"),
        new("zh-HK", "ui.text.readypleasescanthebarcodeandpressenter.message", "就緒，請掃描條碼後回車。"),

        new("en-US", "ui.text.readyselectrowstoupdateordelete.message", "Ready. Select rows to update or delete."),
        new("ja-JP", "ui.text.readyselectrowstoupdateordelete.message", "準備完了。行を選択して更新または削除できます。"),
        new("zh-CN", "ui.text.readyselectrowstoupdateordelete.message", "就绪。选择行可更新或删除。"),
        new("zh-HK", "ui.text.readyselectrowstoupdateordelete.message", "就緒。選擇行可更新或刪除。"),

        new("en-US", "ui.text.recipient.message", "Recipient"),
        new("ja-JP", "ui.text.recipient.message", "受信者"),
        new("zh-CN", "ui.text.recipient.message", "收件人"),
        new("zh-HK", "ui.text.recipient.message", "收件人"),

        new("en-US", "ui.text.recipientemail.message", "Recipient email"),
        new("ja-JP", "ui.text.recipientemail.message", "受信者のメールアドレス"),
        new("zh-CN", "ui.text.recipientemail.message", "收件人邮箱"),
        new("zh-HK", "ui.text.recipientemail.message", "收件人郵箱"),

        new("en-US", "ui.text.records.fragment", " records → "),
        new("ja-JP", "ui.text.records.fragment", " 件 → "),
        new("zh-CN", "ui.text.records.fragment", " 笔 → "),
        new("zh-HK", "ui.text.records.fragment", " 筆 → "),

        new("en-US", "ui.text.refresh.hint", "Reload the current list"),
        new("ja-JP", "ui.text.refresh.hint", "現在の一覧を再読み込み"),
        new("zh-CN", "ui.text.refresh.hint", "重新加载当前列表"),
        new("zh-HK", "ui.text.refresh.hint", "重新載入目前清單"),

        new("en-US", "ui.text.refresh.label", "Refresh"),
        new("ja-JP", "ui.text.refresh.label", "更新"),
        new("zh-CN", "ui.text.refresh.label", "刷新"),
        new("zh-HK", "ui.text.refresh.label", "重新整理"),

        new("en-US", "ui.text.refreshedselectrowstoupdateordelete.message", "Refreshed. Select rows to update or delete."),
        new("ja-JP", "ui.text.refreshedselectrowstoupdateordelete.message", "更新されました。行を選択すると、更新または削除できます。"),
        new("zh-CN", "ui.text.refreshedselectrowstoupdateordelete.message", "已刷新。选择行可更新或删除。"),
        new("zh-HK", "ui.text.refreshedselectrowstoupdateordelete.message", "已重新整理。選擇行可更新或刪除。"),

        new("en-US", "ui.text.refreshfailed.error", "Refresh failed:"),
        new("ja-JP", "ui.text.refreshfailed.error", "更新に失敗しました："),
        new("zh-CN", "ui.text.refreshfailed.error", "刷新失败："),
        new("zh-HK", "ui.text.refreshfailed.error", "重新整理失敗："),

        new("en-US", "ui.text.refreshmasterdata.hint", "Reload master data used by scanning"),
        new("ja-JP", "ui.text.refreshmasterdata.hint", "スキャンに使う基本データを再読み込み"),
        new("zh-CN", "ui.text.refreshmasterdata.hint", "重新加载扫描所需主数据"),
        new("zh-HK", "ui.text.refreshmasterdata.hint", "重新載入掃描所需主資料"),

        new("en-US", "ui.text.refreshmasterdata.label", "Refresh"),
        new("ja-JP", "ui.text.refreshmasterdata.label", "更新"),
        new("zh-CN", "ui.text.refreshmasterdata.label", "刷新"),
        new("zh-HK", "ui.text.refreshmasterdata.label", "重新整理"),

        new("en-US", "ui.text.refreshmasterdatawhenoutbound.message", "Refresh master data when outbound"),
        new("ja-JP", "ui.text.refreshmasterdatawhenoutbound.message", "アウトバウンド時にマスターデータを更新する"),
        new("zh-CN", "ui.text.refreshmasterdatawhenoutbound.message", "出库刷新主数据"),
        new("zh-HK", "ui.text.refreshmasterdatawhenoutbound.message", "出庫重新整理主資料"),

        new("en-US", "ui.text.reject.message", "Reject"),
        new("ja-JP", "ui.text.reject.message", "拒否"),
        new("zh-CN", "ui.text.reject.message", "拒绝"),
        new("zh-HK", "ui.text.reject.message", "拒絕"),

        new("en-US", "ui.text.rememberloginuser.label", "Remember Me"),
        new("ja-JP", "ui.text.rememberloginuser.label", "ユーザーを記憶する"),
        new("zh-CN", "ui.text.rememberloginuser.label", "记住我"),
        new("zh-HK", "ui.text.rememberloginuser.label", "記住我"),

        new("en-US", "ui.text.rememberloginuser.hint", "Fill in this user code automatically next time"),
        new("ja-JP", "ui.text.rememberloginuser.hint", "次回起動時にこのユーザーコードを自動入力"),
        new("zh-CN", "ui.text.rememberloginuser.hint", "下次启动时自动填入当前用户编码"),
        new("zh-HK", "ui.text.rememberloginuser.hint", "下次啟動時自動填入目前用戶編碼"),
        new("en-US", "ui.text.remove.message", "Remove"),
        new("ja-JP", "ui.text.remove.message", "解除"),
        new("zh-CN", "ui.text.remove.message", "移出"),
        new("zh-HK", "ui.text.remove.message", "移出"),

        new("en-US", "ui.text.removeroleperms.message", "Remove Role Menuss"),
        new("ja-JP", "ui.text.removeroleperms.message", "ロールメニューを削除する"),
        new("zh-CN", "ui.text.removeroleperms.message", "删除角色菜单"),
        new("zh-HK", "ui.text.removeroleperms.message", "刪除角色選單"),

        new("en-US", "ui.text.reopenafterlocalpasswords.message", "All passwords passed verification. Click OK, then reopen the program"),
        new("ja-JP", "ui.text.reopenafterlocalpasswords.message", "すべてのパスワードの検証に成功しました。確定をクリックしてからプログラムを再度開いてください"),
        new("zh-CN", "ui.text.reopenafterlocalpasswords.message", "所有密码都验证通过，请点击确定后重新打开程序"),
        new("zh-HK", "ui.text.reopenafterlocalpasswords.message", "所有密碼都驗證通過，請點擊確定後重新開啟程式"),
        new("en-US", "ui.text.repeatedstoragepleaseunlock.message", "Repeated storage, please unlock."),
        new("ja-JP", "ui.text.repeatedstoragepleaseunlock.message", "重複入庫です。ロックを解除してください。"),
        new("zh-CN", "ui.text.repeatedstoragepleaseunlock.message", "重复入库，请解锁。"),
        new("zh-HK", "ui.text.repeatedstoragepleaseunlock.message", "重複入庫，請解鎖。"),

        new("en-US", "ui.text.reportexport.message", "Report export"),
        new("ja-JP", "ui.text.reportexport.message", "レポートのエクスポート"),
        new("zh-CN", "ui.text.reportexport.message", "报表导出"),
        new("zh-HK", "ui.text.reportexport.message", "報表匯出"),

        new("en-US", "ui.text.reportquery.hint", "Open scan report query"),
        new("ja-JP", "ui.text.reportquery.hint", "スキャンレポート検索を開く"),
        new("zh-CN", "ui.text.reportquery.hint", "打开扫描报表查询"),
        new("zh-HK", "ui.text.reportquery.hint", "開啟掃描報表查詢"),

        new("en-US", "ui.text.reportquery.menu", "Reports"),
        new("ja-JP", "ui.text.reportquery.menu", "レポート"),
        new("zh-CN", "ui.text.reportquery.menu", "报表查询"),
        new("zh-HK", "ui.text.reportquery.menu", "報表查詢"),

        new("en-US", "ui.text.requestparameters.message", "Request parameters"),
        new("ja-JP", "ui.text.requestparameters.message", "リクエストパラメータ"),
        new("zh-CN", "ui.text.requestparameters.message", "请求参数"),
        new("zh-HK", "ui.text.requestparameters.message", "請求參數"),

        new("en-US", "ui.text.required.placeholder", "Required"),
        new("ja-JP", "ui.text.required.placeholder", "必須"),
        new("zh-CN", "ui.text.required.placeholder", "必填"),
        new("zh-HK", "ui.text.required.placeholder", "必填"),

        new("en-US", "ui.text.reset.hint", "Clear the current query conditions"),
        new("ja-JP", "ui.text.reset.hint", "現在の検索条件をクリア"),
        new("zh-CN", "ui.text.reset.hint", "清空当前查询条件"),
        new("zh-HK", "ui.text.reset.hint", "清空目前查詢條件"),

        new("en-US", "ui.text.reset.label", "Reset"),
        new("ja-JP", "ui.text.reset.label", "リセット"),
        new("zh-CN", "ui.text.reset.label", "重置"),
        new("zh-HK", "ui.text.reset.label", "重設"),

        new("en-US", "ui.text.restartafterdatabaseconfig.message", "Restart the application for the new database settings to take effect."),
        new("ja-JP", "ui.text.restartafterdatabaseconfig.message", "新しいデータベース設定を有効にするには、アプリケーションを再起動してください。"),
        new("zh-CN", "ui.text.restartafterdatabaseconfig.message", "请重新启动程序后，新的数据库配置才会生效。"),
        new("zh-HK", "ui.text.restartafterdatabaseconfig.message", "請重新啟動程式後，新的資料庫設定才會生效。"),

        new("en-US", "ui.text.resolution.label", "Resolution"),
        new("ja-JP", "ui.text.resolution.label", "解像度"),
        new("zh-CN", "ui.text.resolution.label", "分辨率"),
        new("zh-HK", "ui.text.resolution.label", "分辨率"),

        new("en-US", "ui.text.result.label", "Result"),
        new("ja-JP", "ui.text.result.label", "結果"),
        new("zh-CN", "ui.text.result.label", "结果"),
        new("zh-HK", "ui.text.result.label", "結果"),

        new("en-US", "ui.text.resultmessageresultqtycumulativetotalqty.message", "{result.Message} (+{result.Qty}, cumulative {TotalQty})"),
        new("ja-JP", "ui.text.resultmessageresultqtycumulativetotalqty.message", "{result.Message} (+{result.Qty}、累積 {TotalQty})"),
        new("zh-CN", "ui.text.resultmessageresultqtycumulativetotalqty.message", "{result.Message}（+{result.Qty}，累计 {TotalQty}）"),
        new("zh-HK", "ui.text.resultmessageresultqtycumulativetotalqty.message", "{result.Message}（+{result.Qty}，累計 {TotalQty}）"),

        new("en-US", "ui.text.returnresults.message", "Return results"),
        new("ja-JP", "ui.text.returnresults.message", "結果を返す"),
        new("zh-CN", "ui.text.returnresults.message", "返回结果"),
        new("zh-HK", "ui.text.returnresults.message", "返回結果"),

        new("en-US", "ui.text.rn.confirm", " Rebuild outbound serial numbers and summarize.\\r\\nExisting results for that day will be overwritten. Continue?"),
        new("ja-JP", "ui.text.rn.confirm", " 出庫番号を再展開して集計します。\\r\\nその日の既存結果は上書きされます。続行しますか？"),
        new("zh-CN", "ui.text.rn.confirm", " 重新展开出库序号并汇总。\\r\\n该日已有处理结果会被覆盖。是否继续？"),
        new("zh-HK", "ui.text.rn.confirm", " 重新展開出庫序號並匯總。\\r\\n該日已有處理結果會被覆蓋。是否繼續？"),

        new("en-US", "ui.text.rn2.confirm", " Rebuild inbound serial numbers and summarize.\\r\\nExisting results for that day will be overwritten. Continue?"),
        new("ja-JP", "ui.text.rn2.confirm", " 入庫番号を再展開して集計します。\\r\\nその日の既存結果は上書きされます。続行しますか？"),
        new("zh-CN", "ui.text.rn2.confirm", " 重新展开入库序号并汇总。\\r\\n该日已有处理结果会被覆盖。是否继续？"),
        new("zh-HK", "ui.text.rn2.confirm", " 重新展開入庫序號並匯總。\\r\\n該日已有處理結果會被覆蓋。是否繼續？"),

        new("en-US", "ui.text.role.hint", "View system roles"),
        new("ja-JP", "ui.text.role.hint", "システムロールを表示"),
        new("zh-CN", "ui.text.role.hint", "查看系统角色"),
        new("zh-HK", "ui.text.role.hint", "查看系統角色"),

        new("en-US", "ui.text.role.label", "System role"),
        new("ja-JP", "ui.text.role.label", "システムロール"),
        new("zh-CN", "ui.text.role.label", "系统角色"),
        new("zh-HK", "ui.text.role.label", "系統角色"),

        new("en-US", "ui.text.role.title", "Role"),
        new("ja-JP", "ui.text.role.title", "ロール"),
        new("zh-CN", "ui.text.role.title", "系统角色"),
        new("zh-HK", "ui.text.role.title", "系統角色"),

        new("en-US", "ui.text.rolealreadyexists.message", "Role already exists:"),
        new("ja-JP", "ui.text.rolealreadyexists.message", "ロールは既に存在します："),
        new("zh-CN", "ui.text.rolealreadyexists.message", "角色已存在："),
        new("zh-HK", "ui.text.rolealreadyexists.message", "角色已存在："),

        new("en-US", "ui.text.rolecode.invalid", "Role code format is invalid."),
        new("ja-JP", "ui.text.rolecode.invalid", "ロールコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.rolecode.invalid", "角色编码格式不正确。"),
        new("zh-HK", "ui.text.rolecode.invalid", "角色編碼格式不正確。"),

        new("en-US", "ui.text.rolecode.label", "Role Code"),
        new("ja-JP", "ui.text.rolecode.label", "ロールコード"),
        new("zh-CN", "ui.text.rolecode.label", "角色编码"),
        new("zh-HK", "ui.text.rolecode.label", "角色編碼"),

        new("en-US", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "Role code and menu code cannot be empty."),
        new("ja-JP", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "ロールコードとメニューコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色编码和菜单编码不能为空。"),
        new("zh-HK", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色編碼和選單編碼不能為空。"),

        new("en-US", "ui.text.rolecodecannotbeempty.required", "Role code cannot be empty."),
        new("ja-JP", "ui.text.rolecodecannotbeempty.required", "ロールコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodecannotbeempty.required", "角色编码不能为空。"),
        new("zh-HK", "ui.text.rolecodecannotbeempty.required", "角色編碼不能為空。"),

        new("en-US", "ui.text.rolecodecontainsspecialcharactersple.invalid", "Role code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolecodecontainsspecialcharactersple.invalid", "ロールコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rolecodename.placeholder", "Role code/name"),
        new("ja-JP", "ui.text.rolecodename.placeholder", "ロールコード/名前"),
        new("zh-CN", "ui.text.rolecodename.placeholder", "角色编码 / 名称"),
        new("zh-HK", "ui.text.rolecodename.placeholder", "角色編碼 / 名稱"),

        new("en-US", "ui.text.roledoesnotexist.message", "Role does not exist:"),
        new("ja-JP", "ui.text.roledoesnotexist.message", "ロールが存在しません："),
        new("zh-CN", "ui.text.roledoesnotexist.message", "角色不存在："),
        new("zh-HK", "ui.text.roledoesnotexist.message", "角色不存在："),

        new("en-US", "ui.text.rolehasbeendeactivated.message", "Role has been deactivated:"),
        new("ja-JP", "ui.text.rolehasbeendeactivated.message", "ロールが無効化されています："),
        new("zh-CN", "ui.text.rolehasbeendeactivated.message", "角色已停用："),
        new("zh-HK", "ui.text.rolehasbeendeactivated.message", "角色已停用："),

        new("en-US", "ui.text.roleinformationtable.message", "Role information table"),
        new("ja-JP", "ui.text.roleinformationtable.message", "ロール情報テーブル"),
        new("zh-CN", "ui.text.roleinformationtable.message", "系统角色表"),
        new("zh-HK", "ui.text.roleinformationtable.message", "系統角色表"),

        new("en-US", "ui.text.rolename.invalid", "Role name format is invalid."),
        new("ja-JP", "ui.text.rolename.invalid", "ロール名の形式が正しくありません。"),
        new("zh-CN", "ui.text.rolename.invalid", "角色名称格式不正确。"),
        new("zh-HK", "ui.text.rolename.invalid", "角色名稱格式不正確。"),

        new("en-US", "ui.text.rolenamecannotbeempty.required", "Role name cannot be empty."),
        new("ja-JP", "ui.text.rolenamecannotbeempty.required", "ロール名は空にできません。"),
        new("zh-CN", "ui.text.rolenamecannotbeempty.required", "角色名称不能为空。"),
        new("zh-HK", "ui.text.rolenamecannotbeempty.required", "角色名稱不能為空。"),

        new("en-US", "ui.text.rolenamecontainsspecialcharactersple.invalid", "Role name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolenamecontainsspecialcharactersple.invalid", "ロール名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.roleperms.hint", "View menus granted to the role"),
        new("ja-JP", "ui.text.roleperms.hint", "ロールに付与されたメニューを表示"),
        new("zh-CN", "ui.text.roleperms.hint", "查看角色已授予的菜单"),
        new("zh-HK", "ui.text.roleperms.hint", "查看角色已授予的選單"),

        new("en-US", "ui.text.roleperms.title", "Role Menus"),
        new("ja-JP", "ui.text.roleperms.title", "ロールメニュー"),
        new("zh-CN", "ui.text.roleperms.title", "角色菜单"),
        new("zh-HK", "ui.text.roleperms.title", "角色選單"),

        new("en-US", "ui.text.rolepermsdonotexist.message", "Role Menuss do not exist."),
        new("ja-JP", "ui.text.rolepermsdonotexist.message", "ロールメニューが存在しません。"),
        new("zh-CN", "ui.text.rolepermsdonotexist.message", "角色菜单不存在。"),
        new("zh-HK", "ui.text.rolepermsdonotexist.message", "角色選單不存在。"),

        new("en-US", "ui.text.rolepermsremoved.message", "Role Menuss removed:"),
        new("ja-JP", "ui.text.rolepermsremoved.message", "ロールメニューが削除されました："),
        new("zh-CN", "ui.text.rolepermsremoved.message", "已删除角色菜单："),
        new("zh-HK", "ui.text.rolepermsremoved.message", "已刪除角色選單："),

        new("en-US", "ui.text.rolepermissiontable.message", "Role Menus table"),
        new("ja-JP", "ui.text.rolepermissiontable.message", "ロールメニュー表"),
        new("zh-CN", "ui.text.rolepermissiontable.message", "角色菜单表"),
        new("zh-HK", "ui.text.rolepermissiontable.message", "角色選單表"),

        new("en-US", "ui.text.rolerecords.fragment", " role records."),
        new("ja-JP", "ui.text.rolerecords.fragment", " 件のロール。"),
        new("zh-CN", "ui.text.rolerecords.fragment", " 条角色。"),
        new("zh-HK", "ui.text.rolerecords.fragment", " 條角色。"),

        new("en-US", "ui.text.rolerecordsirreversible.fragment", " role records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.rolerecordsirreversible.fragment", " 件のロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.rolerecordsirreversible.fragment", " 条角色？删除后不可恢复。"),
        new("zh-HK", "ui.text.rolerecordsirreversible.fragment", " 條角色？刪除後不可恢復。"),

        new("en-US", "ui.text.runtime.label", "Runtime"),
        new("ja-JP", "ui.text.runtime.label", "ランタイム"),
        new("zh-CN", "ui.text.runtime.label", "运行时"),
        new("zh-HK", "ui.text.runtime.label", "運行時"),

        new("en-US", "ui.text.rolesloaded.success", "Roles loaded"),
        new("ja-JP", "ui.text.rolesloaded.success", "ロールの読み込みが完了しました"),
        new("zh-CN", "ui.text.rolesloaded.success", "角色加载完成"),
        new("zh-HK", "ui.text.rolesloaded.success", "角色載入完成"),

        new("en-US", "ui.text.save.hint", "Save the current changes"),
        new("ja-JP", "ui.text.save.hint", "現在の変更を保存"),
        new("zh-CN", "ui.text.save.hint", "保存当前更改"),
        new("zh-HK", "ui.text.save.hint", "儲存目前變更"),

        new("en-US", "ui.text.save.label", "Save"),
        new("ja-JP", "ui.text.save.label", "保存"),
        new("zh-CN", "ui.text.save.label", "保存"),
        new("zh-HK", "ui.text.save.label", "儲存"),

        new("en-US", "ui.text.save.message", "Save"),
        new("ja-JP", "ui.text.save.message", "保存"),
        new("zh-CN", "ui.text.save.message", "保存"),
        new("zh-HK", "ui.text.save.message", "儲存"),

        new("en-US", "ui.text.savedcharacters.message", "Saved characters:"),
        new("ja-JP", "ui.text.savedcharacters.message", "保存されたロール："),
        new("zh-CN", "ui.text.savedcharacters.message", "已保存角色："),
        new("zh-HK", "ui.text.savedcharacters.message", "已儲存角色："),

        new("en-US", "ui.text.savedperms.message", "Saved system menus:"),
        new("ja-JP", "ui.text.savedperms.message", "保存済みのシステムメニュー："),
        new("zh-CN", "ui.text.savedperms.message", "已保存系统菜单："),
        new("zh-HK", "ui.text.savedperms.message", "已儲存系統選單："),

        new("en-US", "ui.text.savedroleperms.message", "Saved Role Menuss:"),
        new("ja-JP", "ui.text.savedroleperms.message", "保存済みのロールメニュー："),
        new("zh-CN", "ui.text.savedroleperms.message", "已保存角色菜单："),
        new("zh-HK", "ui.text.savedroleperms.message", "已儲存角色選單："),

        new("en-US", "ui.text.saveduserrole.message", "Saved User Roles:"),
        new("ja-JP", "ui.text.saveduserrole.message", "保存済みのユーザーロール："),
        new("zh-CN", "ui.text.saveduserrole.message", "已保存角色用户："),
        new("zh-HK", "ui.text.saveduserrole.message", "已儲存角色用戶："),

        new("en-US", "ui.text.savedusers.message", "Saved users:"),
        new("ja-JP", "ui.text.savedusers.message", "保存済みのユーザー："),
        new("zh-CN", "ui.text.savedusers.message", "已保存用户："),
        new("zh-HK", "ui.text.savedusers.message", "已儲存用戶："),

        new("en-US", "ui.text.savedatabaseconfigfailed.error", "Failed to save database settings"),
        new("ja-JP", "ui.text.savedatabaseconfigfailed.error", "データベース設定の保存に失敗しました"),
        new("zh-CN", "ui.text.savedatabaseconfigfailed.error", "保存数据库配置失败"),
        new("zh-HK", "ui.text.savedatabaseconfigfailed.error", "儲存資料庫設定失敗"),

        new("en-US", "ui.text.saveculturefailed.error", "SaveCulturefailed"),
        new("ja-JP", "ui.text.saveculturefailed.error", "言語の保存に失敗しました"),
        new("zh-CN", "ui.text.saveculturefailed.error", "保存语言失败"),
        new("zh-HK", "ui.text.saveculturefailed.error", "儲存語言失敗"),

        new("en-US", "ui.text.savepermissiongranted.message", "Save system menu grant"),
        new("ja-JP", "ui.text.savepermissiongranted.message", "システムメニューの付与を保存"),
        new("zh-CN", "ui.text.savepermissiongranted.message", "保存系统菜单授予"),
        new("zh-HK", "ui.text.savepermissiongranted.message", "儲存系統選單授予"),

        new("en-US", "ui.text.savetranslationfailed.error", "SaveTranslationfailed"),
        new("ja-JP", "ui.text.savetranslationfailed.error", "翻訳の保存に失敗しました"),
        new("zh-CN", "ui.text.savetranslationfailed.error", "保存翻译失败"),
        new("zh-HK", "ui.text.savetranslationfailed.error", "儲存翻譯失敗"),

        new("en-US", "ui.text.scandirection.message", "Scan direction"),
        new("ja-JP", "ui.text.scandirection.message", "スキャン方向"),
        new("zh-CN", "ui.text.scandirection.message", "扫描方向"),
        new("zh-HK", "ui.text.scandirection.message", "掃描方向"),

        new("en-US", "ui.text.scandirectioncontainsspecialcharacte.invalid", "Scan direction contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.scandirectioncontainsspecialcharacte.invalid", "スキャン方向に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.scandirectioncontainsspecialcharacte.invalid", "扫描方向包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.scandirectioncontainsspecialcharacte.invalid", "掃描方向包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.scanhelpabout.menu", "About serial scan"),
        new("ja-JP", "ui.text.scanhelpabout.menu", "シリアルスキャンについて"),
        new("zh-CN", "ui.text.scanhelpabout.menu", "关于序号扫描"),
        new("zh-HK", "ui.text.scanhelpabout.menu", "關於序號掃描"),
        new("en-US", "ui.text.scanintowarehouse.hint", "Open inbound scanning"),
        new("ja-JP", "ui.text.scanintowarehouse.hint", "入庫スキャンを開く"),
        new("zh-CN", "ui.text.scanintowarehouse.hint", "打开扫描入库"),
        new("zh-HK", "ui.text.scanintowarehouse.hint", "開啟掃描入庫"),

        new("en-US", "ui.text.scanintowarehouse.menu", "Scan in"),
        new("ja-JP", "ui.text.scanintowarehouse.menu", "スキャン入庫"),
        new("zh-CN", "ui.text.scanintowarehouse.menu", "扫描入库"),
        new("zh-HK", "ui.text.scanintowarehouse.menu", "掃描入庫"),

        new("en-US", "ui.text.scanningintothewarehousefailedserialserial.error", "Scanning into the warehouse failed Serial={Serial}"),
        new("ja-JP", "ui.text.scanningintothewarehousefailedserialserial.error", "入庫スキャンに失敗しました シリアル={Serial}"),
        new("zh-CN", "ui.text.scanningintothewarehousefailedserialserial.error", "扫描入库失败 Serial={Serial}"),
        new("zh-HK", "ui.text.scanningintothewarehousefailedserialserial.error", "掃描入庫失敗 Serial={Serial}"),

        new("en-US", "ui.text.scanningoutofthelibraryfailedserialserial.error", "Scan out failed Serial={Serial}"),
        new("ja-JP", "ui.text.scanningoutofthelibraryfailedserialserial.error", "出庫スキャンに失敗しました　シリアル={Serial}"),
        new("zh-CN", "ui.text.scanningoutofthelibraryfailedserialserial.error", "扫描出库失败 Serial={Serial}"),
        new("zh-HK", "ui.text.scanningoutofthelibraryfailedserialserial.error", "掃描出庫失敗 Serial={Serial}"),

        new("en-US", "ui.text.scanorentertheserialnumberandpressenter.placeholder", "Scan or enter the serial number and press Enter"),
        new("ja-JP", "ui.text.scanorentertheserialnumberandpressenter.placeholder", "番号をスキャンまたは入力してからEnterキーを押す"),
        new("zh-CN", "ui.text.scanorentertheserialnumberandpressenter.placeholder", "扫描或输入序号后回车"),
        new("zh-HK", "ui.text.scanorentertheserialnumberandpressenter.placeholder", "掃描或輸入序號後回車"),

        new("en-US", "ui.text.scanoutofwarehouse.hint", "Open outbound scanning"),
        new("ja-JP", "ui.text.scanoutofwarehouse.hint", "出庫スキャンを開く"),
        new("zh-CN", "ui.text.scanoutofwarehouse.hint", "打开扫描出库"),
        new("zh-HK", "ui.text.scanoutofwarehouse.hint", "開啟掃描出庫"),

        new("en-US", "ui.text.scanoutofwarehouse.menu", "Scan out"),
        new("ja-JP", "ui.text.scanoutofwarehouse.menu", "スキャン出庫"),
        new("zh-CN", "ui.text.scanoutofwarehouse.menu", "扫描出库"),
        new("zh-HK", "ui.text.scanoutofwarehouse.menu", "掃描出庫"),
        new("en-US", "ui.text.scantheinboundandoutboundmastertable.message", "Scan the inbound and outbound Header"),
        new("ja-JP", "ui.text.scantheinboundandoutboundmastertable.message", "入出庫ヘッダをスキャンする"),
        new("zh-CN", "ui.text.scantheinboundandoutboundmastertable.message", "扫描出入库主表"),
        new("zh-HK", "ui.text.scantheinboundandoutboundmastertable.message", "掃描出入庫主表"),

        new("en-US", "ui.text.scantime.label", "Scan time"),
        new("ja-JP", "ui.text.scantime.label", "スキャン時間"),
        new("zh-CN", "ui.text.scantime.label", "扫描时间"),
        new("zh-HK", "ui.text.scantime.label", "掃描時間"),

        new("en-US", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "Second failure when catching exception Source={Source}"),
        new("ja-JP", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "例外をキャッチするときの 2 番目の失敗 Source={Source}"),
        new("zh-CN", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕获异常时二次失败 Source={Source}"),
        new("zh-HK", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕獲異常時二次失敗 Source={Source}"),

        new("en-US", "ui.text.seeddata.hint", "Choose whether to write seed data"),
        new("ja-JP", "ui.text.seeddata.hint", "シードデータを書き込むかを選択"),
        new("zh-CN", "ui.text.seeddata.hint", "选择是否写入种子数据"),
        new("zh-HK", "ui.text.seeddata.hint", "選擇是否寫入種子資料"),

        new("en-US", "ui.text.seeddata.label", "Seed data"),
        new("ja-JP", "ui.text.seeddata.label", "シードデータ"),
        new("zh-CN", "ui.text.seeddata.label", "种子数据"),
        new("zh-HK", "ui.text.seeddata.label", "種子資料"),

        new("en-US", "ui.text.select.hint", "Select this record"),
        new("ja-JP", "ui.text.select.hint", "このレコードを選択"),
        new("zh-CN", "ui.text.select.hint", "选用当前记录"),
        new("zh-HK", "ui.text.select.hint", "選用目前記錄"),

        new("en-US", "ui.text.selectallinvertselection.message", "Select all/invert selection"),
        new("ja-JP", "ui.text.selectallinvertselection.message", "すべて選択/選択解除"),
        new("zh-CN", "ui.text.selectallinvertselection.message", "全选/反选"),
        new("zh-HK", "ui.text.selectallinvertselection.message", "全選/反選"),

        new("en-US", "ui.text.selectatleastonerole.message", "Select at least one role."),
        new("ja-JP", "ui.text.selectatleastonerole.message", "ロールを少なくとも1つ選択してください。"),
        new("zh-CN", "ui.text.selectatleastonerole.message", "至少选择一个角色。"),
        new("zh-HK", "ui.text.selectatleastonerole.message", "至少選擇一個角色。"),

        new("en-US", "ui.text.selectatleastoneuser.message", "Select at least one user."),
        new("ja-JP", "ui.text.selectatleastoneuser.message", "ユーザーを少なくとも1人選択してください。"),
        new("zh-CN", "ui.text.selectatleastoneuser.message", "请至少选择一个用户。"),
        new("zh-HK", "ui.text.selectatleastoneuser.message", "請至少選擇一個用戶。"),

        new("en-US", "ui.text.selectdate.placeholder", "Select date"),
        new("ja-JP", "ui.text.selectdate.placeholder", "日付を選択"),
        new("zh-CN", "ui.text.selectdate.placeholder", "选择日期"),
        new("zh-HK", "ui.text.selectdate.placeholder", "選擇日期"),

        new("en-US", "ui.text.selected.message", "Selected"),
        new("ja-JP", "ui.text.selected.message", "選択済み"),
        new("zh-CN", "ui.text.selected.message", "已选中"),
        new("zh-HK", "ui.text.selected.message", "已選中"),

        new("en-US", "ui.text.selecteddestination.message", "Selected transportation method:"),
        new("ja-JP", "ui.text.selecteddestination.message", "選択済みの輸送手段："),
        new("zh-CN", "ui.text.selecteddestination.message", "已选择运输方式："),
        new("zh-HK", "ui.text.selecteddestination.message", "已選擇運輸方式："),

        new("en-US", "ui.text.selectedmodel.message", "Selected shipping destination:"),
        new("ja-JP", "ui.text.selectedmodel.message", "選択済みの仕向："),
        new("zh-CN", "ui.text.selectedmodel.message", "已选择仕向："),
        new("zh-HK", "ui.text.selectedmodel.message", "已選擇仕向："),

        new("en-US", "ui.text.selectedrole.message", "Selected role:"),
        new("ja-JP", "ui.text.selectedrole.message", "選択済みのロール："),
        new("zh-CN", "ui.text.selectedrole.message", "已选用角色："),
        new("zh-HK", "ui.text.selectedrole.message", "已選用角色："),

        new("en-US", "ui.text.selectedusers.message", "Selected users:"),
        new("ja-JP", "ui.text.selectedusers.message", "選択済みのユーザー："),
        new("zh-CN", "ui.text.selectedusers.message", "已选用用户："),
        new("zh-HK", "ui.text.selectedusers.message", "已選用用戶："),

        new("en-US", "ui.text.sendunlockemailtodatabase.message", "Send unlock email to database"),
        new("ja-JP", "ui.text.sendunlockemailtodatabase.message", "入庫時にロック解除メールを送信"),
        new("zh-CN", "ui.text.sendunlockemailtodatabase.message", "入库发送解锁邮件"),
        new("zh-HK", "ui.text.sendunlockemailtodatabase.message", "入庫發送解鎖郵件"),

        new("en-US", "ui.text.sendunlockingemailoutofwarehouse.message", "Send unlocking email out of warehouse"),
        new("ja-JP", "ui.text.sendunlockingemailoutofwarehouse.message", "ロック解除メールを倉庫から送信する"),
        new("zh-CN", "ui.text.sendunlockingemailoutofwarehouse.message", "出库发送解锁邮件"),
        new("zh-HK", "ui.text.sendunlockingemailoutofwarehouse.message", "出庫發送解鎖郵件"),

        new("en-US", "ui.text.sequencenumber.label", "Sort order"),
        new("ja-JP", "ui.text.sequencenumber.label", "並び順"),
        new("zh-CN", "ui.text.sequencenumber.label", "排序号"),
        new("zh-HK", "ui.text.sequencenumber.label", "排序號"),

        new("en-US", "ui.text.serialnumber.label", "Serial number"),
        new("ja-JP", "ui.text.serialnumber.label", "シリアル番号"),
        new("zh-CN", "ui.text.serialnumber.label", "序号"),
        new("zh-HK", "ui.text.serialnumber.label", "序號"),

        new("en-US", "ui.text.serialnumberprocessing.hint", "Open serial number processing"),
        new("ja-JP", "ui.text.serialnumberprocessing.hint", "シリアル番号処理を開く"),
        new("zh-CN", "ui.text.serialnumberprocessing.hint", "打开序号处理"),
        new("zh-HK", "ui.text.serialnumberprocessing.hint", "開啟序號處理"),

        new("en-US", "ui.text.serialnumberprocessing.menu", "Serials"),
        new("ja-JP", "ui.text.serialnumberprocessing.menu", "シリアル"),
        new("zh-CN", "ui.text.serialnumberprocessing.menu", "序号处理"),
        new("zh-HK", "ui.text.serialnumberprocessing.menu", "序號處理"),

        new("en-US", "ui.text.serialnumberreport.message", "Serial number report"),
        new("ja-JP", "ui.text.serialnumberreport.message", "通番レポート"),
        new("zh-CN", "ui.text.serialnumberreport.message", "序号报表"),
        new("zh-HK", "ui.text.serialnumberreport.message", "序號報表"),

        new("en-US", "ui.text.serialnumberscanning.label", "Serial Scan"),
        new("ja-JP", "ui.text.serialnumberscanning.label", "シリアルスキャン"),
        new("zh-CN", "ui.text.serialnumberscanning.label", "序号扫描"),
        new("zh-HK", "ui.text.serialnumberscanning.label", "序號掃描"),
        new("en-US", "ui.text.serialnumberscanoccurs.message", "Serial number scan occurs"),
        new("ja-JP", "ui.text.serialnumberscanoccurs.message", "シリアル番号のスキャンが発生しました"),
        new("zh-CN", "ui.text.serialnumberscanoccurs.message", "序号扫描发生"),
        new("zh-HK", "ui.text.serialnumberscanoccurs.message", "序號掃描發生"),

        new("en-US", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog started | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("ja-JP", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 起動 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("zh-CN", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已启动 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),
        new("zh-HK", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已啟動 | Machine={Machine} | User={User} | IpAddr={IpAddr}"),

        new("en-US", "ui.text.server.message", "Server"),
        new("ja-JP", "ui.text.server.message", "サーバー"),
        new("zh-CN", "ui.text.server.message", "服务器"),
        new("zh-HK", "ui.text.server.message", "伺服器"),

        new("en-US", "ui.text.serverdatabaseuser.message", "Server *** Database *** User ***"),
        new("ja-JP", "ui.text.serverdatabaseuser.message", "サーバー *** データベース *** ユーザー ***"),
        new("zh-CN", "ui.text.serverdatabaseuser.message", "服务器 ***  数据库 ***  用户 ***"),
        new("zh-HK", "ui.text.serverdatabaseuser.message", "伺服器 ***  資料庫 ***  用戶 ***"),

        new("en-US", "ui.text.serverserver.message", "Server: {server}"),
        new("ja-JP", "ui.text.serverserver.message", "サーバー: {server}"),
        new("zh-CN", "ui.text.serverserver.message", "服务器：{server}"),
        new("zh-HK", "ui.text.serverserver.message", "伺服器：{server}"),

        new("en-US", "ui.text.shippingdate.label", "Shipping date"),
        new("ja-JP", "ui.text.shippingdate.label", "発送日"),
        new("zh-CN", "ui.text.shippingdate.label", "出货日期"),
        new("zh-HK", "ui.text.shippingdate.label", "出貨日期"),

        new("en-US", "ui.text.shippingdate2.message", "Shipping date"),
        new("ja-JP", "ui.text.shippingdate2.message", "出庫日"),
        new("zh-CN", "ui.text.shippingdate2.message", "出库日期"),
        new("zh-HK", "ui.text.shippingdate2.message", "出庫日期"),

        new("en-US", "ui.text.shippingdatecontainsspecialcharacter.invalid", "Shipping date contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.shippingdatecontainsspecialcharacter.invalid", "出庫日に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.shippingdatecontainsspecialcharacter.invalid", "出库日期包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.shippingdatecontainsspecialcharacter.invalid", "出庫日期包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.shippingordernumber.label", "Shipping order number"),
        new("ja-JP", "ui.text.shippingordernumber.label", "出荷伝票番号"),
        new("zh-CN", "ui.text.shippingordernumber.label", "出货单号"),
        new("zh-HK", "ui.text.shippingordernumber.label", "出貨單號"),

        new("en-US", "ui.text.shippingordernumbercontainsspecialch.invalid", "Shipping order number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.shippingordernumbercontainsspecialch.invalid", "出荷伝票番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.shippingordernumbercontainsspecialch.invalid", "出货单号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.shippingordernumbercontainsspecialch.invalid", "出貨單號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.shippingserialnumberlistxlsx.message", "_Shipping serial number list.xlsx"),
        new("ja-JP", "ui.text.shippingserialnumberlistxlsx.message", "_出荷シリアル番号一覧.xlsx"),
        new("zh-CN", "ui.text.shippingserialnumberlistxlsx.message", "_出货序号清单.xlsx"),
        new("zh-HK", "ui.text.shippingserialnumberlistxlsx.message", "_出貨序號清單.xlsx"),

        new("en-US", "ui.text.signing.status", "Signing in"),
        new("ja-JP", "ui.text.signing.status", "ログイン中"),
        new("zh-CN", "ui.text.signing.status", "正在登录"),
        new("zh-HK", "ui.text.signing.status", "正在登入"),

        new("en-US", "ui.text.signin.title", "Sign in"),
        new("ja-JP", "ui.text.signin.title", "ログイン"),
        new("zh-CN", "ui.text.signin.title", "登录"),
        new("zh-HK", "ui.text.signin.title", "登入"),

        new("en-US", "ui.text.signin.label", "Sign in"),
        new("ja-JP", "ui.text.signin.label", "ログイン"),
        new("zh-CN", "ui.text.signin.label", "登录"),
        new("zh-HK", "ui.text.signin.label", "登入"),

        new("en-US", "ui.text.signin.hint", "Sign in with the current user code"),
        new("ja-JP", "ui.text.signin.hint", "現在のユーザーコードでログイン"),
        new("zh-CN", "ui.text.signin.hint", "使用当前用户编码登录"),
        new("zh-HK", "ui.text.signin.hint", "使用目前用戶編碼登入"),
        new("en-US", "ui.text.simplifiedchinese.message", "Simplified Chinese"),
        new("ja-JP", "ui.text.simplifiedchinese.message", "簡体字中国語"),
        new("zh-CN", "ui.text.simplifiedchinese.message", "简体中文"),
        new("zh-HK", "ui.text.simplifiedchinese.message", "簡體中文"),

        new("en-US", "ui.text.skippedunlocknotfullyconfigured.message", "Skipped:Unlock Not fully configured"),
        new("ja-JP", "ui.text.skippedunlocknotfullyconfigured.message", "Skipped:Unlock の設定が不完全です"),
        new("zh-CN", "ui.text.skippedunlocknotfullyconfigured.message", "Skipped:Unlock 未配置完整"),
        new("zh-HK", "ui.text.skippedunlocknotfullyconfigured.message", "Skipped:Unlock 未設定完整"),

        new("en-US", "ui.text.smtp.invalid", "SMTP password decryption status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.smtp.invalid", "SMTP パスワード復号状態に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.smtp.invalid", "SMTP 密码解密状态包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.smtp.invalid", "SMTP 密碼解密狀態包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.smtp40.invalid", "SMTP password decryption status cannot exceed 40 characters"),
        new("ja-JP", "ui.text.smtp40.invalid", "SMTP パスワード復号状態は40文字を超えることはできません"),
        new("zh-CN", "ui.text.smtp40.invalid", "SMTP 密码解密状态长度不能超过40个字符"),
        new("zh-HK", "ui.text.smtp40.invalid", "SMTP 密碼解密狀態長度不能超過40個字元"),

        new("en-US", "ui.text.smtppassworddecryptionstatus.message", "SMTP password decryption status"),
        new("ja-JP", "ui.text.smtppassworddecryptionstatus.message", "SMTPパスワード復号状態"),
        new("zh-CN", "ui.text.smtppassworddecryptionstatus.message", "SMTP密码解密状态"),
        new("zh-HK", "ui.text.smtppassworddecryptionstatus.message", "SMTP密碼解密狀態"),

        new("en-US", "ui.text.sqlserver.label", "SqlServer"),
        new("ja-JP", "ui.text.sqlserver.label", "SqlServer"),
        new("zh-CN", "ui.text.sqlserver.label", "SqlServer"),
        new("zh-HK", "ui.text.sqlserver.label", "SqlServer"),
        new("en-US", "ui.text.stackexhausted.message", "Stack exhausted"),
        new("ja-JP", "ui.text.stackexhausted.message", "スタックが枯渇した"),
        new("zh-CN", "ui.text.stackexhausted.message", "堆栈耗尽"),
        new("zh-HK", "ui.text.stackexhausted.message", "堆棧耗盡"),

        new("en-US", "ui.text.startdate.placeholder", "Start date"),
        new("ja-JP", "ui.text.startdate.placeholder", "開始日"),
        new("zh-CN", "ui.text.startdate.placeholder", "开始日期"),
        new("zh-HK", "ui.text.startdate.placeholder", "開始日期"),

        new("en-US", "ui.text.startprocessing.hint", "Start processing the current scan batch"),
        new("ja-JP", "ui.text.startprocessing.hint", "現在のスキャンロットの処理を開始"),
        new("zh-CN", "ui.text.startprocessing.hint", "开始处理当前扫描批次"),
        new("zh-HK", "ui.text.startprocessing.hint", "開始處理目前掃描批次"),

        new("en-US", "ui.text.startprocessing.label", "Start processing"),
        new("ja-JP", "ui.text.startprocessing.label", "処理を開始する"),
        new("zh-CN", "ui.text.startprocessing.label", "开始处理"),
        new("zh-HK", "ui.text.startprocessing.label", "開始處理"),

        new("en-US", "ui.text.starttime.placeholder", "Start time"),
        new("ja-JP", "ui.text.starttime.placeholder", "開始時刻"),
        new("zh-CN", "ui.text.starttime.placeholder", "开始时间"),
        new("zh-HK", "ui.text.starttime.placeholder", "開始時間"),

        new("en-US", "ui.text.startupfailed.error", "Startup failed"),
        new("ja-JP", "ui.text.startupfailed.error", "起動に失敗しました"),
        new("zh-CN", "ui.text.startupfailed.error", "启动失败"),
        new("zh-HK", "ui.text.startupfailed.error", "啟動失敗"),
        new("en-US", "ui.text.status.label", "Status"),
        new("ja-JP", "ui.text.status.label", "状態"),
        new("zh-CN", "ui.text.status.label", "状态"),
        new("zh-HK", "ui.text.status.label", "狀態"),

        new("en-US", "ui.text.statusstatusdetailsstatusdetail.message", "Status: {Status}; Details: {StatusDetail}"),
        new("ja-JP", "ui.text.statusstatusdetailsstatusdetail.message", "ステータス：{Status}；詳細：{StatusDetail}"),
        new("zh-CN", "ui.text.statusstatusdetailsstatusdetail.message", "状态：{Status}；详情：{StatusDetail}"),
        new("zh-HK", "ui.text.statusstatusdetailsstatusdetail.message", "狀態：{Status}；詳情：{StatusDetail}"),

        new("en-US", "ui.text.storagedate.label", "Inbound date"),
        new("ja-JP", "ui.text.storagedate.label", "入庫日"),
        new("zh-CN", "ui.text.storagedate.label", "入库日期"),
        new("zh-HK", "ui.text.storagedate.label", "入庫日期"),

        new("en-US", "ui.text.storageexception.message", "Storage exception"),
        new("ja-JP", "ui.text.storageexception.message", "入庫異常"),
        new("zh-CN", "ui.text.storageexception.message", "入库异常"),
        new("zh-HK", "ui.text.storageexception.message", "入庫異常"),

        new("en-US", "ui.text.storageexception2.message", "Storage exception:"),
        new("ja-JP", "ui.text.storageexception2.message", "入庫異常："),
        new("zh-CN", "ui.text.storageexception2.message", "入库异常："),
        new("zh-HK", "ui.text.storageexception2.message", "入庫異常："),

        new("en-US", "ui.text.storagefailed.error", "Storage failed"),
        new("ja-JP", "ui.text.storagefailed.error", "入庫に失敗しました"),
        new("zh-CN", "ui.text.storagefailed.error", "入库失败"),
        new("zh-HK", "ui.text.storagefailed.error", "入庫失敗"),

        new("en-US", "ui.text.storagefailed2.error", "Storage failed:"),
        new("ja-JP", "ui.text.storagefailed2.error", "入庫に失敗しました："),
        new("zh-CN", "ui.text.storagefailed2.error", "入库失败："),
        new("zh-HK", "ui.text.storagefailed2.error", "入庫失敗："),

        new("en-US", "ui.text.storageprocessingexception.message", "Storage processing exception:"),
        new("ja-JP", "ui.text.storageprocessingexception.message", "入庫処理の異常："),
        new("zh-CN", "ui.text.storageprocessingexception.message", "入库处理异常："),
        new("zh-HK", "ui.text.storageprocessingexception.message", "入庫處理異常："),

        new("en-US", "ui.text.storageprocessingfaileddayday.error", "Storage processing failed Day={Day}"),
        new("ja-JP", "ui.text.storageprocessingfaileddayday.error", "入庫処理に失敗しました　Day={Day}"),
        new("zh-CN", "ui.text.storageprocessingfaileddayday.error", "入库处理失败 Day={Day}"),
        new("zh-HK", "ui.text.storageprocessingfaileddayday.error", "入庫處理失敗 Day={Day}"),

        new("en-US", "ui.text.storagesuccessful.success", "Storage successful"),
        new("ja-JP", "ui.text.storagesuccessful.success", "入庫成功"),
        new("zh-CN", "ui.text.storagesuccessful.success", "入库成功"),
        new("zh-HK", "ui.text.storagesuccessful.success", "入庫成功"),

        new("en-US", "ui.text.storagetime.message", "Storage time"),
        new("ja-JP", "ui.text.storagetime.message", "入庫時刻"),
        new("zh-CN", "ui.text.storagetime.message", "入库时间"),
        new("zh-HK", "ui.text.storagetime.message", "入庫時間"),

        new("en-US", "ui.text.storagetimecontainsspecialcharacters.invalid", "Storage time contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.storagetimecontainsspecialcharacters.invalid", "入庫時刻に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.storagetimecontainsspecialcharacters.invalid", "入库时间包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.storagetimecontainsspecialcharacters.invalid", "入庫時間包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.striprole.fragment", " records, roles "),
        new("ja-JP", "ui.text.striprole.fragment", " 件、ロール "),
        new("zh-CN", "ui.text.striprole.fragment", " 条，角色 "),
        new("zh-HK", "ui.text.striprole.fragment", " 條，角色 "),

        new("en-US", "ui.text.success.success", "Success"),
        new("ja-JP", "ui.text.success.success", "成功"),
        new("zh-CN", "ui.text.success.success", "成功"),
        new("zh-HK", "ui.text.success.success", "成功"),
        new("en-US", "ui.text.successfullyshippedoutofthewarehouse.success", "Shipped out successfully"),
        new("ja-JP", "ui.text.successfullyshippedoutofthewarehouse.success", "出庫に成功しました"),
        new("zh-CN", "ui.text.successfullyshippedoutofthewarehouse.success", "出库成功"),
        new("zh-HK", "ui.text.successfullyshippedoutofthewarehouse.success", "出庫成功"),

        new("en-US", "ui.text.superuser.message", "Super user"),
        new("ja-JP", "ui.text.superuser.message", "スーパーユーザー"),
        new("zh-CN", "ui.text.superuser.message", "超级用户"),
        new("zh-HK", "ui.text.superuser.message", "超級用戶"),

        new("en-US", "ui.text.sync.message", "Sync"),
        new("ja-JP", "ui.text.sync.message", "同期"),
        new("zh-CN", "ui.text.sync.message", "同步"),
        new("zh-HK", "ui.text.sync.message", "同步"),

        new("en-US", "ui.text.system.label", "System"),
        new("ja-JP", "ui.text.system.label", "システム"),
        new("zh-CN", "ui.text.system.label", "系统"),
        new("zh-HK", "ui.text.system.label", "系統"),
        new("en-US", "ui.text.systemhelp.message", "Help"),
        new("ja-JP", "ui.text.systemhelp.message", "ヘルプ"),
        new("zh-CN", "ui.text.systemhelp.message", "系统帮助"),
        new("zh-HK", "ui.text.systemhelp.message", "系統幫助"),

        new("en-US", "ui.text.systeminfocontainsspecialcharactersp.invalid", "System info contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systeminfocontainsspecialcharactersp.invalid", "システム情報に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系统信息包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系統資訊包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systeminfocopied.success", "System information copied."),
        new("ja-JP", "ui.text.systeminfocopied.success", "システム情報をコピーしました。"),
        new("zh-CN", "ui.text.systeminfocopied.success", "系统信息已复制。"),
        new("zh-HK", "ui.text.systeminfocopied.success", "系統資訊已複製。"),

        new("en-US", "ui.text.systeminfocopyfailed.error", "Failed to copy system information."),
        new("ja-JP", "ui.text.systeminfocopyfailed.error", "システム情報のコピーに失敗しました。"),
        new("zh-CN", "ui.text.systeminfocopyfailed.error", "复制系统信息失败。"),
        new("zh-HK", "ui.text.systeminfocopyfailed.error", "複製系統資訊失敗。"),

        new("en-US", "ui.text.systeminformation.hint", "View this computer and program information"),
        new("ja-JP", "ui.text.systeminformation.hint", "このコンピューターとプログラム情報を表示"),
        new("zh-CN", "ui.text.systeminformation.hint", "查看本机与程序信息"),
        new("zh-HK", "ui.text.systeminformation.hint", "查看本機與程式資訊"),

        new("en-US", "ui.text.systeminformation.menu", "System Info"),
        new("ja-JP", "ui.text.systeminformation.menu", "システム情報"),
        new("zh-CN", "ui.text.systeminformation.menu", "系统信息"),
        new("zh-HK", "ui.text.systeminformation.menu", "系統資訊"),

        new("en-US", "ui.text.systemlog.hint", "View logs"),
        new("ja-JP", "ui.text.systemlog.hint", "ログを表示"),
        new("zh-CN", "ui.text.systemlog.hint", "查看系统日志"),
        new("zh-HK", "ui.text.systemlog.hint", "查看系統日誌"),

        new("en-US", "ui.text.systemlog.menu", "Logs"),
        new("ja-JP", "ui.text.systemlog.menu", "ログ"),
        new("zh-CN", "ui.text.systemlog.menu", "系统日志"),
        new("zh-HK", "ui.text.systemlog.menu", "系統日誌"),

        new("en-US", "ui.text.systemlog.title", "Logs"),
        new("ja-JP", "ui.text.systemlog.title", "ログ"),
        new("zh-CN", "ui.text.systemlog.title", "系统日志"),
        new("zh-HK", "ui.text.systemlog.title", "系統日誌"),

        new("en-US", "ui.text.systemlogquery.hint", "Query system logs with the current conditions"),
        new("ja-JP", "ui.text.systemlogquery.hint", "現在の条件でシステムログを検索"),
        new("zh-CN", "ui.text.systemlogquery.hint", "按当前条件查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.hint", "按目前條件查詢系統日誌"),

        new("en-US", "ui.text.systemlogquery.label", "Query logs"),
        new("ja-JP", "ui.text.systemlogquery.label", "ログを照会"),
        new("zh-CN", "ui.text.systemlogquery.label", "查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.label", "查詢系統日誌"),

        new("en-US", "ui.text.systemlogquerycompleted.success", "Logs query completed"),
        new("ja-JP", "ui.text.systemlogquerycompleted.success", "システムログ照会完了"),
        new("zh-CN", "ui.text.systemlogquerycompleted.success", "系统日志查询完成"),
        new("zh-HK", "ui.text.systemlogquerycompleted.success", "系統日誌查詢完成"),

        new("en-US", "ui.text.systemlogqueryfailed.error", "Logs query failed"),
        new("ja-JP", "ui.text.systemlogqueryfailed.error", "システムログ照会失敗"),
        new("zh-CN", "ui.text.systemlogqueryfailed.error", "系统日志查询失败"),
        new("zh-HK", "ui.text.systemlogqueryfailed.error", "系統日誌查詢失敗"),

        new("en-US", "ui.text.systemparameters.hint", "Open system parameter settings"),
        new("ja-JP", "ui.text.systemparameters.hint", "システムパラメータ設定を開く"),
        new("zh-CN", "ui.text.systemparameters.hint", "打开系统参数设置"),
        new("zh-HK", "ui.text.systemparameters.hint", "開啟系統參數設定"),

        new("en-US", "ui.text.systemparameters.menu", "Configs"),
        new("ja-JP", "ui.text.systemparameters.menu", "構成"),
        new("zh-CN", "ui.text.systemparameters.menu", "系统参数"),
        new("zh-HK", "ui.text.systemparameters.menu", "系統參數"),

        new("en-US", "ui.text.systemsettings.hint", "View settings"),
        new("ja-JP", "ui.text.systemsettings.hint", "設定を表示"),
        new("zh-CN", "ui.text.systemsettings.hint", "查看系统设置"),
        new("zh-HK", "ui.text.systemsettings.hint", "查看系統設定"),

        new("en-US", "ui.text.systemsettings.menu", "Settings"),
        new("ja-JP", "ui.text.systemsettings.menu", "設定"),
        new("zh-CN", "ui.text.systemsettings.menu", "系统设置"),
        new("zh-HK", "ui.text.systemsettings.menu", "系統設定"),

        new("en-US", "ui.text.systemuilanguagecontainsspecialchara.invalid", "System UI Culture contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systemuilanguagecontainsspecialchara.invalid", "システム UI 言語に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系统 UI 语言包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系統 UI 語言包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systemuser.label", "User"),
        new("ja-JP", "ui.text.systemuser.label", "ユーザー"),
        new("zh-CN", "ui.text.systemuser.label", "系统用户"),
        new("zh-HK", "ui.text.systemuser.label", "系統用戶"),
        new("en-US", "ui.text.taktdatatableconstructedinnergridhasgrid.message", "TaktDataTable constructed InnerGrid={HasGrid}"),
        new("ja-JP", "ui.text.taktdatatableconstructedinnergridhasgrid.message", "TaktDataTable 構築済み InnerGrid={HasGrid}"),
        new("zh-CN", "ui.text.taktdatatableconstructedinnergridhasgrid.message", "TaktDataTable 已构造 InnerGrid={HasGrid}"),
        new("zh-HK", "ui.text.taktdatatableconstructedinnergridhasgrid.message", "TaktDataTable 已構造 InnerGrid={HasGrid}"),

        new("en-US", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable Pagination PageSize={PageSize} PageItems={PageItems} Display={Shown}"),
        new("ja-JP", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable ページング PageSize={PageSize} PageItems={PageItems} 表示={Shown}"),
        new("zh-CN", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable 分页 PageSize={PageSize} PageItems={PageItems} 显示={Shown}"),
        new("zh-HK", "ui.text.taktdatatablepaginationpagesizepageitems.message", "TaktDataTable 分頁 PageSize={PageSize} PageItems={PageItems} 顯示={Shown}"),

        new("en-US", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure recycling failed"),
        new("ja-JP", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure の回収に失敗しました"),
        new("zh-CN", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失败"),
        new("zh-HK", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失敗"),

        new("en-US", "ui.text.templatedownload.hint", "Download the import template"),
        new("ja-JP", "ui.text.templatedownload.hint", "インポートテンプレートをダウンロード"),
        new("zh-CN", "ui.text.templatedownload.hint", "下载导入模板"),
        new("zh-HK", "ui.text.templatedownload.hint", "下載匯入模板"),

        new("en-US", "ui.text.templatedownload.label", "Template"),
        new("ja-JP", "ui.text.templatedownload.label", "テンプレート"),
        new("zh-CN", "ui.text.templatedownload.label", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.label", "模板下載"),

        new("en-US", "ui.text.templatedownload.message", "Template download"),
        new("ja-JP", "ui.text.templatedownload.message", "テンプレートのダウンロード"),
        new("zh-CN", "ui.text.templatedownload.message", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.message", "模板下載"),

        new("en-US", "ui.text.templatedownloadcanceled.message", "Template download canceled."),
        new("ja-JP", "ui.text.templatedownloadcanceled.message", "テンプレートのダウンロードがキャンセルされました。"),
        new("zh-CN", "ui.text.templatedownloadcanceled.message", "已取消模板下载。"),
        new("zh-HK", "ui.text.templatedownloadcanceled.message", "已取消模板下載。"),

        new("en-US", "ui.text.templatedownloadfailed.error", "Template download failed"),
        new("ja-JP", "ui.text.templatedownloadfailed.error", "テンプレートのダウンロードに失敗しました"),
        new("zh-CN", "ui.text.templatedownloadfailed.error", "模板下载失败"),
        new("zh-HK", "ui.text.templatedownloadfailed.error", "模板下載失敗"),

        new("en-US", "ui.text.templatedownloadfailed2.error", "Template download failed:"),
        new("ja-JP", "ui.text.templatedownloadfailed2.error", "テンプレートのダウンロードに失敗しました："),
        new("zh-CN", "ui.text.templatedownloadfailed2.error", "模板下载失败："),
        new("zh-HK", "ui.text.templatedownloadfailed2.error", "模板下載失敗："),

        new("en-US", "ui.text.templatedownloadsuccessful.success", "Template download successful:"),
        new("ja-JP", "ui.text.templatedownloadsuccessful.success", "テンプレートのダウンロードに成功しました："),
        new("zh-CN", "ui.text.templatedownloadsuccessful.success", "模板下载成功："),
        new("zh-HK", "ui.text.templatedownloadsuccessful.success", "模板下載成功："),

        new("en-US", "ui.text.termsofservice.hint", "View the terms of service"),
        new("ja-JP", "ui.text.termsofservice.hint", "利用規約を表示"),
        new("zh-CN", "ui.text.termsofservice.hint", "查看服务条款"),
        new("zh-HK", "ui.text.termsofservice.hint", "查看服務條款"),

        new("en-US", "ui.text.termsofservice.message", "Terms of Service"),
        new("ja-JP", "ui.text.termsofservice.message", "利用規約"),
        new("zh-CN", "ui.text.termsofservice.message", "服务条款"),
        new("zh-HK", "ui.text.termsofservice.message", "服務條款"),

        new("en-US", "ui.text.testdatabaseconnection.hint", "Test whether the current database connection works"),
        new("ja-JP", "ui.text.testdatabaseconnection.hint", "現在のデータベース接続が使えるか確認"),
        new("zh-CN", "ui.text.testdatabaseconnection.hint", "测试当前数据库连接是否可用"),
        new("zh-HK", "ui.text.testdatabaseconnection.hint", "測試目前資料庫連線是否可用"),

        new("en-US", "ui.text.testdatabaseconnection.label", "Test"),
        new("ja-JP", "ui.text.testdatabaseconnection.label", "テスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.label", "测试"),
        new("zh-HK", "ui.text.testdatabaseconnection.label", "測試"),

        new("en-US", "ui.text.testdatabaseconnection.message", "Test database connection"),
        new("ja-JP", "ui.text.testdatabaseconnection.message", "データベース接続のテスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.message", "测试数据库连接"),
        new("zh-HK", "ui.text.testdatabaseconnection.message", "測試資料庫連線"),

        new("en-US", "ui.text.translationstransposed.success", "Translations transposed"),
        new("ja-JP", "ui.text.translationstransposed.success", "翻訳を転置しました"),
        new("zh-CN", "ui.text.translationstransposed.success", "翻译已转置"),
        new("zh-HK", "ui.text.translationstransposed.success", "翻譯已轉置"),

        new("en-US", "ui.text.rolenamecannotbeempty2.required", "Role name cannot be empty"),
        new("ja-JP", "ui.text.rolenamecannotbeempty2.required", "ロール名は空にできません"),
        new("zh-CN", "ui.text.rolenamecannotbeempty2.required", "角色名称不能为空"),
        new("zh-HK", "ui.text.rolenamecannotbeempty2.required", "角色名稱不能為空"),

        new("en-US", "ui.text.culturedoesnotexist.message", "Culture does not exist:"),
        new("ja-JP", "ui.text.culturedoesnotexist.message", "言語が存在しません："),
        new("zh-CN", "ui.text.culturedoesnotexist.message", "语言不存在："),
        new("zh-HK", "ui.text.culturedoesnotexist.message", "語言不存在："),

        new("en-US", "ui.text.rolenameformatisinvalid.invalid", "Role name format is invalid"),
        new("ja-JP", "ui.text.rolenameformatisinvalid.invalid", "ロール名の形式が正しくありません"),
        new("zh-CN", "ui.text.rolenameformatisinvalid.invalid", "角色名称格式不正确"),
        new("zh-HK", "ui.text.rolenameformatisinvalid.invalid", "角色名稱格式不正確"),

        new("en-US", "ui.text.translationkeydeleted.success", "Translation key deleted:"),
        new("ja-JP", "ui.text.translationkeydeleted.success", "翻訳キーを削除しました："),
        new("zh-CN", "ui.text.translationkeydeleted.success", "已删除翻译键："),
        new("zh-HK", "ui.text.translationkeydeleted.success", "已刪除翻譯鍵："),

        new("en-US", "ui.text.translationvaluesforallcultures.confirm", " translation values for all cultures?"),
        new("ja-JP", "ui.text.translationvaluesforallcultures.confirm", " のすべての言語の翻訳値ですか？"),
        new("zh-CN", "ui.text.translationvaluesforallcultures.confirm", " 的全部语言翻译值？"),
        new("zh-HK", "ui.text.translationvaluesforallcultures.confirm", " 的全部語言翻譯值？"),

        new("en-US", "ui.text.loadculturesafterlogin.message", "Load cultures after login."),
        new("ja-JP", "ui.text.loadculturesafterlogin.message", "ログイン後に言語を読み込みます。"),
        new("zh-CN", "ui.text.loadculturesafterlogin.message", "登录后加载语言。"),
        new("zh-HK", "ui.text.loadculturesafterlogin.message", "登入後載入語言。"),

        new("en-US", "ui.text.rolecodeformatisinvalid.invalid", "Role code format is invalid"),
        new("ja-JP", "ui.text.rolecodeformatisinvalid.invalid", "ロールコードの形式が正しくありません"),
        new("zh-CN", "ui.text.rolecodeformatisinvalid.invalid", "角色编码格式不正确"),
        new("zh-HK", "ui.text.rolecodeformatisinvalid.invalid", "角色編碼格式不正確"),

        new("en-US", "ui.text.culturedoesnotexist2.message", "Culture does not exist."),
        new("ja-JP", "ui.text.culturedoesnotexist2.message", "言語が存在しません。"),
        new("zh-CN", "ui.text.culturedoesnotexist2.message", "语言不存在。"),
        new("zh-HK", "ui.text.culturedoesnotexist2.message", "語言不存在。"),

        new("en-US", "ui.text.deliverynotenocannotbeempty.required", "Delivery note no. cannot be empty"),
        new("ja-JP", "ui.text.deliverynotenocannotbeempty.required", "出荷伝票番号は空にできません"),
        new("zh-CN", "ui.text.deliverynotenocannotbeempty.required", "出货单号不能为空"),
        new("zh-HK", "ui.text.deliverynotenocannotbeempty.required", "出貨單號不能為空"),

        new("en-US", "ui.text.outboundserialnocannotbeempty.required", "Outbound serial no. cannot be empty"),
        new("ja-JP", "ui.text.outboundserialnocannotbeempty.required", "出庫番号は空にできません"),
        new("zh-CN", "ui.text.outboundserialnocannotbeempty.required", "出库序号不能为空"),
        new("zh-HK", "ui.text.outboundserialnocannotbeempty.required", "出庫序號不能為空"),

        new("en-US", "ui.text.inboundserialnocannotbeempty.required", "Inbound serial no. cannot be empty"),
        new("ja-JP", "ui.text.inboundserialnocannotbeempty.required", "入庫番号は空にできません"),
        new("zh-CN", "ui.text.inboundserialnocannotbeempty.required", "入库序号不能为空"),
        new("zh-HK", "ui.text.inboundserialnocannotbeempty.required", "入庫序號不能為空"),

        new("en-US", "ui.text.originaldestinationcontainsspecialcharac.invalid", "Original destination contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originaldestinationcontainsspecialcharac.invalid", "元仕向に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originaldestinationcontainsspecialcharac.invalid", "原仕向包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originaldestinationcontainsspecialcharac.invalid", "原仕向包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.culturenamecannotbeempty.required", "Culture name cannot be empty"),
        new("ja-JP", "ui.text.culturenamecannotbeempty.required", "言語名は空にできません"),
        new("zh-CN", "ui.text.culturenamecannotbeempty.required", "语言名称不能为空"),
        new("zh-HK", "ui.text.culturenamecannotbeempty.required", "語言名稱不能為空"),

        new("en-US", "ui.text.exported.success", "Exported"),
        new("ja-JP", "ui.text.exported.success", "エクスポート済み"),
        new("zh-CN", "ui.text.exported.success", "已导出"),
        new("zh-HK", "ui.text.exported.success", "已匯出"),

        new("en-US", "ui.text.originalinboundserialnocannotbeempty.required", "Original inbound serial no. cannot be empty"),
        new("ja-JP", "ui.text.originalinboundserialnocannotbeempty.required", "元入庫番号は空にできません"),
        new("zh-CN", "ui.text.originalinboundserialnocannotbeempty.required", "原入库序号不能为空"),
        new("zh-HK", "ui.text.originalinboundserialnocannotbeempty.required", "原入庫序號不能為空"),

        new("en-US", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "Import file does not have enough rows or columns."),
        new("ja-JP", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "インポートの行数または列数が不足しています。"),
        new("zh-CN", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "导入行列数不足。"),
        new("zh-HK", "ui.text.importfiledoesnothaveenoughrowsorcolumns.message", "匯入行列數不足。"),

        new("en-US", "ui.text.rows.label", " rows"),
        new("ja-JP", "ui.text.rows.label", " 行"),
        new("zh-CN", "ui.text.rows.label", " 行"),
        new("zh-HK", "ui.text.rows.label", " 行"),

        new("en-US", "ui.text.rows.message", " rows:"),
        new("ja-JP", "ui.text.rows.message", " 行："),
        new("zh-CN", "ui.text.rows.message", " 行："),
        new("zh-HK", "ui.text.rows.message", " 行："),

        new("en-US", "ui.text.rolecodecannotbeempty2.required", "Role code cannot be empty"),
        new("ja-JP", "ui.text.rolecodecannotbeempty2.required", "ロールコードは空にできません"),
        new("zh-CN", "ui.text.rolecodecannotbeempty2.required", "角色编码不能为空"),
        new("zh-HK", "ui.text.rolecodecannotbeempty2.required", "角色編碼不能為空"),

        new("en-US", "ui.text.other.label", "Other"),
        new("ja-JP", "ui.text.other.label", "その他"),
        new("zh-CN", "ui.text.other.label", "其他"),
        new("zh-HK", "ui.text.other.label", "其他"),

        new("en-US", "ui.text.originalitemnocontainsspecialcharactersp.invalid", "Original item no. contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originalitemnocontainsspecialcharactersp.invalid", "元品番に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originalitemnocontainsspecialcharactersp.invalid", "原品号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originalitemnocontainsspecialcharactersp.invalid", "原品號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.keepatleastoneenabledculture.message", "Keep at least one enabled culture."),
        new("ja-JP", "ui.text.keepatleastoneenabledculture.message", "有効な言語を少なくとも 1 つ残してください。"),
        new("zh-CN", "ui.text.keepatleastoneenabledculture.message", "至少保留一种启用语言。"),
        new("zh-HK", "ui.text.keepatleastoneenabledculture.message", "至少保留一種啟用語言。"),

        new("en-US", "ui.text.expandedintermediateserialnocannotbeempt.required", "Expanded intermediate serial no. cannot be empty"),
        new("ja-JP", "ui.text.expandedintermediateserialnocannotbeempt.required", "展開後の中間番号は空にできません"),
        new("zh-CN", "ui.text.expandedintermediateserialnocannotbeempt.required", "展开后的中间序号不能为空"),
        new("zh-HK", "ui.text.expandedintermediateserialnocannotbeempt.required", "展開後的中間序號不能為空"),

        new("en-US", "ui.text.originalcodecannotbeempty.required", "Original code cannot be empty"),
        new("ja-JP", "ui.text.originalcodecannotbeempty.required", "元コードは空にできません"),
        new("zh-CN", "ui.text.originalcodecannotbeempty.required", "原编码不能为空"),
        new("zh-HK", "ui.text.originalcodecannotbeempty.required", "原編碼不能為空"),

        new("en-US", "ui.text.translationkeymustbelowercaseenglishwith.message", "Translation key must be lowercase English with at least three segments."),
        new("ja-JP", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻訳キーは少なくとも 3 区分の小文字英字である必要があります。"),
        new("zh-CN", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻译键必须是至少三段的全小写英文。"),
        new("zh-HK", "ui.text.translationkeymustbelowercaseenglishwith.message", "翻譯鍵必須是至少三段的全小寫英文。"),

        new("en-US", "ui.text.culturesrefreshed.label", "Cultures refreshed"),
        new("ja-JP", "ui.text.culturesrefreshed.label", "言語を更新しました"),
        new("zh-CN", "ui.text.culturesrefreshed.label", "语言已刷新"),
        new("zh-HK", "ui.text.culturesrefreshed.label", "語言已重新整理"),

        new("en-US", "ui.text.culturesexported.success", "Cultures exported"),
        new("ja-JP", "ui.text.culturesexported.success", "言語をエクスポートしました"),
        new("zh-CN", "ui.text.culturesexported.success", "语言已导出"),
        new("zh-HK", "ui.text.culturesexported.success", "語言已匯出"),

        new("en-US", "ui.text.permissioncodeformatisinvalid.invalid", "Permission code format is invalid"),
        new("ja-JP", "ui.text.permissioncodeformatisinvalid.invalid", "権限コードの形式が正しくありません"),
        new("zh-CN", "ui.text.permissioncodeformatisinvalid.invalid", "权限编码格式不正确"),
        new("zh-HK", "ui.text.permissioncodeformatisinvalid.invalid", "權限編碼格式不正確"),

        new("en-US", "ui.text.records.label", " records"),
        new("ja-JP", "ui.text.records.label", " 件"),
        new("zh-CN", "ui.text.records.label", " 条"),
        new("zh-HK", "ui.text.records.label", " 條"),

        new("en-US", "ui.text.deleted.success", "Deleted."),
        new("ja-JP", "ui.text.deleted.success", "削除しました。"),
        new("zh-CN", "ui.text.deleted.success", "已删除。"),
        new("zh-HK", "ui.text.deleted.success", "已刪除。"),

        new("en-US", "ui.text.itemnocannotbeempty.required", "Item no. cannot be empty"),
        new("ja-JP", "ui.text.itemnocannotbeempty.required", "品番は空にできません"),
        new("zh-CN", "ui.text.itemnocannotbeempty.required", "品号不能为空"),
        new("zh-HK", "ui.text.itemnocannotbeempty.required", "品號不能為空"),

        new("en-US", "ui.text.close.label", "Close"),
        new("ja-JP", "ui.text.close.label", "閉じる"),
        new("zh-CN", "ui.text.close.label", "关闭"),
        new("zh-HK", "ui.text.close.label", "關閉"),

        new("en-US", "ui.text.culturesfound.label", "Cultures found "),
        new("ja-JP", "ui.text.culturesfound.label", "言語の検索結果 "),
        new("zh-CN", "ui.text.culturesfound.label", "查询到语言 "),
        new("zh-HK", "ui.text.culturesfound.label", "查詢到語言 "),

        new("en-US", "ui.text.menunamecannotbeempty.required", "Menu name cannot be empty"),
        new("ja-JP", "ui.text.menunamecannotbeempty.required", "メニュー名は空にできません"),
        new("zh-CN", "ui.text.menunamecannotbeempty.required", "菜单名称不能为空"),
        new("zh-HK", "ui.text.menunamecannotbeempty.required", "選單名稱不能為空"),

        new("en-US", "ui.text.originalinboundserialnocontainsspecialch.invalid", "Original inbound serial no. contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originalinboundserialnocontainsspecialch.invalid", "元入庫番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originalinboundserialnocontainsspecialch.invalid", "原入库序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originalinboundserialnocontainsspecialch.invalid", "原入庫序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.culturecodecannotbeempty.required", "Culture code cannot be empty."),
        new("ja-JP", "ui.text.culturecodecannotbeempty.required", "言語コードは空にできません。"),
        new("zh-CN", "ui.text.culturecodecannotbeempty.required", "语言代码不能为空。"),
        new("zh-HK", "ui.text.culturecodecannotbeempty.required", "語言代碼不能為空。"),

        new("en-US", "ui.text.displaynamecannotbeempty2.required", "Display name cannot be empty"),
        new("ja-JP", "ui.text.displaynamecannotbeempty2.required", "表示名は空にできません"),
        new("zh-CN", "ui.text.displaynamecannotbeempty2.required", "显示名称不能为空"),
        new("zh-HK", "ui.text.displaynamecannotbeempty2.required", "顯示名稱不能為空"),

        new("en-US", "ui.text.translationvaluecannotbeempty.required", " translation value cannot be empty."),
        new("ja-JP", "ui.text.translationvaluecannotbeempty.required", " の翻訳値は空にできません。"),
        new("zh-CN", "ui.text.translationvaluecannotbeempty.required", " 的翻译值不能为空。"),
        new("zh-HK", "ui.text.translationvaluecannotbeempty.required", " 的翻譯值不能為空。"),

        new("en-US", "ui.text.originaloutboundserialnocannotbeempty.required", "Original outbound serial no. cannot be empty"),
        new("ja-JP", "ui.text.originaloutboundserialnocannotbeempty.required", "元出庫番号は空にできません"),
        new("zh-CN", "ui.text.originaloutboundserialnocannotbeempty.required", "原出库序号不能为空"),
        new("zh-HK", "ui.text.originaloutboundserialnocannotbeempty.required", "原出庫序號不能為空"),

        new("en-US", "ui.text.cultureadded.success", "Culture added:"),
        new("ja-JP", "ui.text.cultureadded.success", "言語を追加しました："),
        new("zh-CN", "ui.text.cultureadded.success", "已新增语言："),
        new("zh-HK", "ui.text.cultureadded.success", "已新增語言："),

        new("en-US", "ui.text.translationdoesnotexist.message", "Translation does not exist:"),
        new("ja-JP", "ui.text.translationdoesnotexist.message", "翻訳が存在しません："),
        new("zh-CN", "ui.text.translationdoesnotexist.message", "翻译不存在："),
        new("zh-HK", "ui.text.translationdoesnotexist.message", "翻譯不存在："),

        new("en-US", "ui.text.days.label", " days "),
        new("ja-JP", "ui.text.days.label", " 日 "),
        new("zh-CN", "ui.text.days.label", " 天 "),
        new("zh-HK", "ui.text.days.label", " 天 "),

        new("en-US", "ui.text.recorddoesnotexist.message", "Record does not exist."),
        new("ja-JP", "ui.text.recorddoesnotexist.message", "レコードが存在しません。"),
        new("zh-CN", "ui.text.recorddoesnotexist.message", "记录不存在。"),
        new("zh-HK", "ui.text.recorddoesnotexist.message", "記錄不存在。"),

        new("en-US", "ui.text.systemmenudoesnotexist.message", "System menu does not exist:"),
        new("ja-JP", "ui.text.systemmenudoesnotexist.message", "システムメニューが存在しません："),
        new("zh-CN", "ui.text.systemmenudoesnotexist.message", "系统菜单不存在："),
        new("zh-HK", "ui.text.systemmenudoesnotexist.message", "系統選單不存在："),

        new("en-US", "ui.text.selecttheculturetoeditfirst.status", "Select the culture to edit first."),
        new("ja-JP", "ui.text.selecttheculturetoeditfirst.status", "編集する言語を先に選択してください。"),
        new("zh-CN", "ui.text.selecttheculturetoeditfirst.status", "请先选择要编辑的语言。"),
        new("zh-HK", "ui.text.selecttheculturetoeditfirst.status", "請先選擇要編輯的語言。"),

        new("en-US", "ui.text.originaldatecontainsspecialcharactersple.invalid", "Original date contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originaldatecontainsspecialcharactersple.invalid", "元日付に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originaldatecontainsspecialcharactersple.invalid", "原日期包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originaldatecontainsspecialcharactersple.invalid", "原日期包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.menunameformatisinvalid.invalid", "Menu name format is invalid"),
        new("ja-JP", "ui.text.menunameformatisinvalid.invalid", "メニュー名の形式が正しくありません"),
        new("zh-CN", "ui.text.menunameformatisinvalid.invalid", "菜单名称格式不正确"),
        new("zh-HK", "ui.text.menunameformatisinvalid.invalid", "選單名稱格式不正確"),

        new("en-US", "ui.text.culturedeleted.success", "Culture deleted:"),
        new("ja-JP", "ui.text.culturedeleted.success", "言語を削除しました："),
        new("zh-CN", "ui.text.culturedeleted.success", "已删除语言："),
        new("zh-HK", "ui.text.culturedeleted.success", "已刪除語言："),

        new("en-US", "ui.text.importfileheaderisincorrectexpected.invalid", "Import file header is incorrect. Expected:"),
        new("ja-JP", "ui.text.importfileheaderisincorrectexpected.invalid", "インポートファイルのヘッダーが正しくありません。期待値："),
        new("zh-CN", "ui.text.importfileheaderisincorrectexpected.invalid", "导入文件表头不正确，期望："),
        new("zh-HK", "ui.text.importfileheaderisincorrectexpected.invalid", "匯入檔案表頭不正確，期望："),

        new("en-US", "ui.text.translationkeyupdated.success", "Translation key updated:"),
        new("ja-JP", "ui.text.translationkeyupdated.success", "翻訳キーを更新しました："),
        new("zh-CN", "ui.text.translationkeyupdated.success", "已更新翻译键："),
        new("zh-HK", "ui.text.translationkeyupdated.success", "已更新翻譯鍵："),

        new("en-US", "ui.text.usercodecannotbeempty.required", "User code cannot be empty"),
        new("ja-JP", "ui.text.usercodecannotbeempty.required", "ユーザーコードは空にできません"),
        new("zh-CN", "ui.text.usercodecannotbeempty.required", "用户编码不能为空"),
        new("zh-HK", "ui.text.usercodecannotbeempty.required", "用戶編碼不能為空"),

        new("en-US", "ui.text.translationdoesnotexist2.message", "Translation does not exist."),
        new("ja-JP", "ui.text.translationdoesnotexist2.message", "翻訳が存在しません。"),
        new("zh-CN", "ui.text.translationdoesnotexist2.message", "翻译不存在。"),
        new("zh-HK", "ui.text.translationdoesnotexist2.message", "翻譯不存在。"),

        new("en-US", "ui.text.originaldestinationcannotbeempty.required", "Original destination cannot be empty"),
        new("ja-JP", "ui.text.originaldestinationcannotbeempty.required", "元仕向は空にできません"),
        new("zh-CN", "ui.text.originaldestinationcannotbeempty.required", "原仕向不能为空"),
        new("zh-HK", "ui.text.originaldestinationcannotbeempty.required", "原仕向不能為空"),

        new("en-US", "ui.text.loadtranslationsafterlogin.message", "Load translations after login."),
        new("ja-JP", "ui.text.loadtranslationsafterlogin.message", "ログイン後に翻訳を読み込みます。"),
        new("zh-CN", "ui.text.loadtranslationsafterlogin.message", "登录后加载翻译。"),
        new("zh-HK", "ui.text.loadtranslationsafterlogin.message", "登入後載入翻譯。"),

        new("en-US", "ui.text.permissioncodecannotbeempty.required", "Permission code cannot be empty"),
        new("ja-JP", "ui.text.permissioncodecannotbeempty.required", "権限コードは空にできません"),
        new("zh-CN", "ui.text.permissioncodecannotbeempty.required", "权限编码不能为空"),
        new("zh-HK", "ui.text.permissioncodecannotbeempty.required", "權限編碼不能為空"),

        new("en-US", "ui.text.selectthetranslationtoeditfirst.status", "Select the translation to edit first."),
        new("ja-JP", "ui.text.selectthetranslationtoeditfirst.status", "編集する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.selectthetranslationtoeditfirst.status", "请先选择要编辑的翻译。"),
        new("zh-HK", "ui.text.selectthetranslationtoeditfirst.status", "請先選擇要編輯的翻譯。"),

        new("en-US", "ui.text.culturecodecannotbeempty2.required", "Culture code cannot be empty"),
        new("ja-JP", "ui.text.culturecodecannotbeempty2.required", "言語コードは空にできません"),
        new("zh-CN", "ui.text.culturecodecannotbeempty2.required", "语言代码不能为空"),
        new("zh-HK", "ui.text.culturecodecannotbeempty2.required", "語言代碼不能為空"),

        new("en-US", "ui.text.menutypecannotbeempty.required", "Menu type cannot be empty"),
        new("ja-JP", "ui.text.menutypecannotbeempty.required", "メニュータイプは空にできません"),
        new("zh-CN", "ui.text.menutypecannotbeempty.required", "菜单类型不能为空"),
        new("zh-HK", "ui.text.menutypecannotbeempty.required", "選單類型不能為空"),

        new("en-US", "ui.text.culturesexported2.success", "Cultures exported "),
        new("ja-JP", "ui.text.culturesexported2.success", "言語をエクスポートしました "),
        new("zh-CN", "ui.text.culturesexported2.success", "已导出语言 "),
        new("zh-HK", "ui.text.culturesexported2.success", "已匯出語言 "),

        new("en-US", "ui.text.outbounddatecannotbeempty.required", "Outbound date cannot be empty"),
        new("ja-JP", "ui.text.outbounddatecannotbeempty.required", "出庫日は空にできません"),
        new("zh-CN", "ui.text.outbounddatecannotbeempty.required", "出库日期不能为空"),
        new("zh-HK", "ui.text.outbounddatecannotbeempty.required", "出庫日期不能為空"),

        new("en-US", "ui.text.inbounddatecannotbeempty.required", "Inbound date cannot be empty"),
        new("ja-JP", "ui.text.inbounddatecannotbeempty.required", "入庫日は空にできません"),
        new("zh-CN", "ui.text.inbounddatecannotbeempty.required", "入库日期不能为空"),
        new("zh-HK", "ui.text.inbounddatecannotbeempty.required", "入庫日期不能為空"),

        new("en-US", "ui.text.usertypecannotbeempty.required", "User type cannot be empty"),
        new("ja-JP", "ui.text.usertypecannotbeempty.required", "ユーザータイプは空にできません"),
        new("zh-CN", "ui.text.usertypecannotbeempty.required", "用户类型不能为空"),
        new("zh-HK", "ui.text.usertypecannotbeempty.required", "用戶類型不能為空"),

        new("en-US", "ui.text.submitteddatacannotbeempty.required", "Submitted data cannot be empty."),
        new("ja-JP", "ui.text.submitteddatacannotbeempty.required", "送信データは空にできません。"),
        new("zh-CN", "ui.text.submitteddatacannotbeempty.required", "提交的数据不能为空。"),
        new("zh-HK", "ui.text.submitteddatacannotbeempty.required", "提交的資料不能為空。"),

        new("en-US", "ui.text.printer.label", "Printer"),
        new("ja-JP", "ui.text.printer.label", "プリンター"),
        new("zh-CN", "ui.text.printer.label", "打印机"),
        new("zh-HK", "ui.text.printer.label", "印表機"),

        new("en-US", "ui.text.displaynameformatisinvalid.invalid", "Display name format is invalid"),
        new("ja-JP", "ui.text.displaynameformatisinvalid.invalid", "表示名の形式が正しくありません"),
        new("zh-CN", "ui.text.displaynameformatisinvalid.invalid", "显示名称格式不正确"),
        new("zh-HK", "ui.text.displaynameformatisinvalid.invalid", "顯示名稱格式不正確"),

        new("en-US", "ui.text.culturequeryreset.success", "Culture query reset."),
        new("ja-JP", "ui.text.culturequeryreset.success", "言語検索をリセットしました。"),
        new("zh-CN", "ui.text.culturequeryreset.success", "已重置语言查询。"),
        new("zh-HK", "ui.text.culturequeryreset.success", "已重設語言查詢。"),

        new("en-US", "ui.text.failedtoloadtranslations.error", "Failed to load translations:"),
        new("ja-JP", "ui.text.failedtoloadtranslations.error", "翻訳の読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadtranslations.error", "加载翻译失败："),
        new("zh-HK", "ui.text.failedtoloadtranslations.error", "載入翻譯失敗："),

        new("en-US", "ui.text.translationkeysfound.label", "Translation keys found "),
        new("ja-JP", "ui.text.translationkeysfound.label", "翻訳キーの検索結果 "),
        new("zh-CN", "ui.text.translationkeysfound.label", "查询到翻译键 "),
        new("zh-HK", "ui.text.translationkeysfound.label", "查詢到翻譯鍵 "),

        new("en-US", "ui.text.cultureupdated.success", "Culture updated:"),
        new("ja-JP", "ui.text.cultureupdated.success", "言語を更新しました："),
        new("zh-CN", "ui.text.cultureupdated.success", "已更新语言："),
        new("zh-HK", "ui.text.cultureupdated.success", "已更新語言："),

        new("en-US", "ui.text.translationkeysloaded.success", "Translation keys loaded "),
        new("ja-JP", "ui.text.translationkeysloaded.success", "翻訳キーを読み込みました "),
        new("zh-CN", "ui.text.translationkeysloaded.success", "已加载翻译键 "),
        new("zh-HK", "ui.text.translationkeysloaded.success", "已載入翻譯鍵 "),

        new("en-US", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "Log file name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "ログファイル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "日志文件名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.logfilenamecontainsspecialcharactersplea.invalid", "日誌檔案名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cultureimporttemplatedownloaded.success", "Culture import template downloaded."),
        new("ja-JP", "ui.text.cultureimporttemplatedownloaded.success", "言語インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.cultureimporttemplatedownloaded.success", "已下载语言导入模板。"),
        new("zh-HK", "ui.text.cultureimporttemplatedownloaded.success", "已下載語言匯入模板。"),

        new("en-US", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "An asynchronous operation did not start correctly"),
        new("ja-JP", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "非同期操作が正常に開始されませんでした"),
        new("zh-CN", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "某个异步操作没有正常启动"),
        new("zh-HK", "ui.text.anasynchronousoperationdidnotstartcorrec.message", "某個異步操作沒有正常啟動"),

        new("en-US", "ui.text.originaldatecannotbeempty.required", "Original date cannot be empty"),
        new("ja-JP", "ui.text.originaldatecannotbeempty.required", "元日付は空にできません"),
        new("zh-CN", "ui.text.originaldatecannotbeempty.required", "原日期不能为空"),
        new("zh-HK", "ui.text.originaldatecannotbeempty.required", "原日期不能為空"),

        new("en-US", "ui.text.translationsexported.success", "Translations exported"),
        new("ja-JP", "ui.text.translationsexported.success", "翻訳をエクスポートしました"),
        new("zh-CN", "ui.text.translationsexported.success", "翻译已导出"),
        new("zh-HK", "ui.text.translationsexported.success", "翻譯已匯出"),

        new("en-US", "ui.text.thiscannotberecoveredafterdeletion.message", "? This cannot be recovered after deletion."),
        new("ja-JP", "ui.text.thiscannotberecoveredafterdeletion.message", "？削除後は復元できません。"),
        new("zh-CN", "ui.text.thiscannotberecoveredafterdeletion.message", "？删除后不可恢复。"),
        new("zh-HK", "ui.text.thiscannotberecoveredafterdeletion.message", "？刪除後不可恢復。"),

        new("en-US", "ui.text.originalcodecontainsspecialcharactersple.invalid", "Original code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originalcodecontainsspecialcharactersple.invalid", "元コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originalcodecontainsspecialcharactersple.invalid", "原编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originalcodecontainsspecialcharactersple.invalid", "原編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationkeyformatisinvalid.invalid", "Translation key format is invalid"),
        new("ja-JP", "ui.text.translationkeyformatisinvalid.invalid", "翻訳キーの形式が正しくありません"),
        new("zh-CN", "ui.text.translationkeyformatisinvalid.invalid", "翻译键格式不正确"),
        new("zh-HK", "ui.text.translationkeyformatisinvalid.invalid", "翻譯鍵格式不正確"),

        new("en-US", "ui.text.translationvalueformatisinvalid.invalid", "Translation value format is invalid"),
        new("ja-JP", "ui.text.translationvalueformatisinvalid.invalid", "翻訳値の形式が正しくありません"),
        new("zh-CN", "ui.text.translationvalueformatisinvalid.invalid", "翻译值格式不正确"),
        new("zh-HK", "ui.text.translationvalueformatisinvalid.invalid", "翻譯值格式不正確"),

        new("en-US", "ui.text.sourcelogpathcontainsillegalcharacters.message", "Source log path contains illegal characters"),
        new("ja-JP", "ui.text.sourcelogpathcontainsillegalcharacters.message", "ソースログパスに不正な文字が含まれています"),
        new("zh-CN", "ui.text.sourcelogpathcontainsillegalcharacters.message", "源日志路径包含非法字符"),
        new("zh-HK", "ui.text.sourcelogpathcontainsillegalcharacters.message", "源日誌路徑包含非法字元"),

        new("en-US", "ui.text.translationkeycannotbeempty.required", "Translation key cannot be empty"),
        new("ja-JP", "ui.text.translationkeycannotbeempty.required", "翻訳キーは空にできません"),
        new("zh-CN", "ui.text.translationkeycannotbeempty.required", "翻译键不能为空"),
        new("zh-HK", "ui.text.translationkeycannotbeempty.required", "翻譯鍵不能為空"),

        new("en-US", "ui.text.translationkeyalreadyexists.message", "Translation key already exists:"),
        new("ja-JP", "ui.text.translationkeyalreadyexists.message", "翻訳キーは既に存在します："),
        new("zh-CN", "ui.text.translationkeyalreadyexists.message", "翻译键已存在："),
        new("zh-HK", "ui.text.translationkeyalreadyexists.message", "翻譯鍵已存在："),

        new("en-US", "ui.text.translationqueryreset.success", "Translation query reset."),
        new("ja-JP", "ui.text.translationqueryreset.success", "翻訳検索をリセットしました。"),
        new("zh-CN", "ui.text.translationqueryreset.success", "已重置翻译查询。"),
        new("zh-HK", "ui.text.translationqueryreset.success", "已重設翻譯查詢。"),

        new("en-US", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "Extra field contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "拡張フィールドに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "扩展字段包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.extrafieldcontainsspecialcharacterspleas.invalid", "擴展欄位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "Remark contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "備考に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "备注包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.remarkcontainsspecialcharacterspleaserev.invalid", "備註包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.hasnosortorder.message", " has no sort order."),
        new("ja-JP", "ui.text.hasnosortorder.message", " に並び順がありません。"),
        new("zh-CN", "ui.text.hasnosortorder.message", " 没有排序号。"),
        new("zh-HK", "ui.text.hasnosortorder.message", " 沒有排序號。"),

        new("en-US", "ui.text.culturesloaded2.success", "Cultures loaded "),
        new("ja-JP", "ui.text.culturesloaded2.success", "言語を読み込みました "),
        new("zh-CN", "ui.text.culturesloaded2.success", "已加载语言 "),
        new("zh-HK", "ui.text.culturesloaded2.success", "已載入語言 "),

        new("en-US", "ui.text.builtinculturescannotbedeleted.message", "Built-in cultures cannot be deleted."),
        new("ja-JP", "ui.text.builtinculturescannotbedeleted.message", "組み込み言語は削除できません。"),
        new("zh-CN", "ui.text.builtinculturescannotbedeleted.message", "内置语言不能删除。"),
        new("zh-HK", "ui.text.builtinculturescannotbedeleted.message", "內置語言不能刪除。"),

        new("en-US", "ui.text.transportmodecodecannotbeempty.required", "Transport mode code cannot be empty"),
        new("ja-JP", "ui.text.transportmodecodecannotbeempty.required", "輸送方法コードは空にできません"),
        new("zh-CN", "ui.text.transportmodecodecannotbeempty.required", "运输方式代码不能为空"),
        new("zh-HK", "ui.text.transportmodecodecannotbeempty.required", "運輸方式代碼不能為空"),

        new("en-US", "ui.text.culturecodeformatisinvalid.invalid", "Culture code format is invalid"),
        new("ja-JP", "ui.text.culturecodeformatisinvalid.invalid", "言語コードの形式が正しくありません"),
        new("zh-CN", "ui.text.culturecodeformatisinvalid.invalid", "语言代码格式不正确"),
        new("zh-HK", "ui.text.culturecodeformatisinvalid.invalid", "語言代碼格式不正確"),

        new("en-US", "ui.text.itemnamecannotbeempty.required", "Item name cannot be empty"),
        new("ja-JP", "ui.text.itemnamecannotbeempty.required", "品名は空にできません"),
        new("zh-CN", "ui.text.itemnamecannotbeempty.required", "品名不能为空"),
        new("zh-HK", "ui.text.itemnamecannotbeempty.required", "品名不能為空"),

        new("en-US", "ui.text.operationtypecannotbeempty.required", "Operation type cannot be empty"),
        new("ja-JP", "ui.text.operationtypecannotbeempty.required", "操作タイプは空にできません"),
        new("zh-CN", "ui.text.operationtypecannotbeempty.required", "操作类型不能为空"),
        new("zh-HK", "ui.text.operationtypecannotbeempty.required", "操作類型不能為空"),

        new("en-US", "ui.text.transportmodenamecannotbeempty.required", "Transport mode name cannot be empty"),
        new("ja-JP", "ui.text.transportmodenamecannotbeempty.required", "輸送方法名は空にできません"),
        new("zh-CN", "ui.text.transportmodenamecannotbeempty.required", "运输方式名称不能为空"),
        new("zh-HK", "ui.text.transportmodenamecannotbeempty.required", "運輸方式名稱不能為空"),

        new("en-US", "ui.text.lasttwodigitsofitemnocannotbeempty.required", "Last two digits of item no. cannot be empty"),
        new("ja-JP", "ui.text.lasttwodigitsofitemnocannotbeempty.required", "品番の下2桁は空にできません"),
        new("zh-CN", "ui.text.lasttwodigitsofitemnocannotbeempty.required", "品号最后两位不能为空"),
        new("zh-HK", "ui.text.lasttwodigitsofitemnocannotbeempty.required", "品號最後兩位不能為空"),

        new("en-US", "ui.text.validatorisnotconfigured.message", "Validator is not configured:"),
        new("ja-JP", "ui.text.validatorisnotconfigured.message", "バリデーターが設定されていません："),
        new("zh-CN", "ui.text.validatorisnotconfigured.message", "未配置验证器："),
        new("zh-HK", "ui.text.validatorisnotconfigured.message", "未設定驗證器："),

        new("en-US", "ui.text.exportedsuccessfullyrnrowsrnpath.success", "{label} exported successfully.\\r\\nRows: {rows.Count}\\r\\nPath: {file.Path}"),
        new("ja-JP", "ui.text.exportedsuccessfullyrnrowsrnpath.success", "{label} のエクスポートに成功しました。\\r\\n件数：{rows.Count}\\r\\nパス：{file.Path}"),
        new("zh-CN", "ui.text.exportedsuccessfullyrnrowsrnpath.success", "{label}导出成功。\\r\\n笔数：{rows.Count}\\r\\n路径：{file.Path}"),
        new("zh-HK", "ui.text.exportedsuccessfullyrnrowsrnpath.success", "{label}匯出成功。\\r\\n筆數：{rows.Count}\\r\\n路徑：{file.Path}"),

        new("en-US", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "Source log path contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "ソースログパスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "源日志路径包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.sourcelogpathcontainsspecialcharacterspl.invalid", "源日誌路徑包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationimporttemplatedownloaded.success", "Translation import template downloaded."),
        new("ja-JP", "ui.text.translationimporttemplatedownloaded.success", "翻訳インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.translationimporttemplatedownloaded.success", "已下载翻译导入模板。"),
        new("zh-HK", "ui.text.translationimporttemplatedownloaded.success", "已下載翻譯匯入模板。"),

        new("en-US", "ui.text.loglevelcannotbeempty.required", "Log level cannot be empty"),
        new("ja-JP", "ui.text.loglevelcannotbeempty.required", "ログレベルは空にできません"),
        new("zh-CN", "ui.text.loglevelcannotbeempty.required", "日志级别不能为空"),
        new("zh-HK", "ui.text.loglevelcannotbeempty.required", "日誌級別不能為空"),

        new("en-US", "ui.text.maintainculturesfirst.status", "Maintain cultures first."),
        new("ja-JP", "ui.text.maintainculturesfirst.status", "先に言語を登録してください。"),
        new("zh-CN", "ui.text.maintainculturesfirst.status", "请先维护语言。"),
        new("zh-HK", "ui.text.maintainculturesfirst.status", "請先維護語言。"),

        new("en-US", "ui.text.translationkeyadded.success", "Translation key added:"),
        new("ja-JP", "ui.text.translationkeyadded.success", "翻訳キーを追加しました："),
        new("zh-CN", "ui.text.translationkeyadded.success", "已新增翻译键："),
        new("zh-HK", "ui.text.translationkeyadded.success", "已新增翻譯鍵："),

        new("en-US", "ui.text.usercodeformatisinvalid.invalid", "User code format is invalid"),
        new("ja-JP", "ui.text.usercodeformatisinvalid.invalid", "ユーザーコードの形式が正しくありません"),
        new("zh-CN", "ui.text.usercodeformatisinvalid.invalid", "用户编码格式不正确"),
        new("zh-HK", "ui.text.usercodeformatisinvalid.invalid", "用戶編碼格式不正確"),

        new("en-US", "ui.text.restoredtoanormaltable.success", "Restored to a normal table."),
        new("ja-JP", "ui.text.restoredtoanormaltable.success", "通常の表に戻しました。"),
        new("zh-CN", "ui.text.restoredtoanormaltable.success", "已恢复为普通表。"),
        new("zh-HK", "ui.text.restoredtoanormaltable.success", "已恢復為普通表。"),

        new("en-US", "ui.text.transposedtotranslationkeyrowsandculture.success", "Transposed to translation-key rows and culture columns "),
        new("ja-JP", "ui.text.transposedtotranslationkeyrowsandculture.success", "翻訳キー行と言語列に転置しました "),
        new("zh-CN", "ui.text.transposedtotranslationkeyrowsandculture.success", "已转置为翻译键行，语言列 "),
        new("zh-HK", "ui.text.transposedtotranslationkeyrowsandculture.success", "已轉置為翻譯鍵行，語言列 "),

        new("en-US", "ui.text.importfileheaderisincorrect.invalid", "Import file header is incorrect."),
        new("ja-JP", "ui.text.importfileheaderisincorrect.invalid", "インポートファイルのヘッダーが正しくありません。"),
        new("zh-CN", "ui.text.importfileheaderisincorrect.invalid", "导入文件表头不正确。"),
        new("zh-HK", "ui.text.importfileheaderisincorrect.invalid", "匯入檔案表頭不正確。"),

        new("en-US", "ui.text.destinationcodecannotbeempty.required", "Destination code cannot be empty"),
        new("ja-JP", "ui.text.destinationcodecannotbeempty.required", "仕向コードは空にできません"),
        new("zh-CN", "ui.text.destinationcodecannotbeempty.required", "仕向代码不能为空"),
        new("zh-HK", "ui.text.destinationcodecannotbeempty.required", "仕向代碼不能為空"),

        new("en-US", "ui.text.summaryserialrangecontainsspecialcharact.invalid", "Summary serial range contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.summaryserialrangecontainsspecialcharact.invalid", "集計番号範囲に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.summaryserialrangecontainsspecialcharact.invalid", "汇总序号区间包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.summaryserialrangecontainsspecialcharact.invalid", "匯總序號區間包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.originalintermediateserialnocontainsspec.invalid", "Original intermediate serial no. contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originalintermediateserialnocontainsspec.invalid", "元中間番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originalintermediateserialnocontainsspec.invalid", "原中间序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originalintermediateserialnocontainsspec.invalid", "原中間序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.failedtoloadcultures.error", "Failed to load cultures:"),
        new("ja-JP", "ui.text.failedtoloadcultures.error", "言語の読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadcultures.error", "加载语言失败："),
        new("zh-HK", "ui.text.failedtoloadcultures.error", "載入語言失敗："),

        new("en-US", "ui.text.failedtoloadsystemmenus.error", "Failed to load system menus"),
        new("ja-JP", "ui.text.failedtoloadsystemmenus.error", "システムメニューの読み込みに失敗しました"),
        new("zh-CN", "ui.text.failedtoloadsystemmenus.error", "系统菜单加载失败"),
        new("zh-HK", "ui.text.failedtoloadsystemmenus.error", "系統選單載入失敗"),

        new("en-US", "ui.text.translationsexported2.success", "Translations exported "),
        new("ja-JP", "ui.text.translationsexported2.success", "翻訳をエクスポートしました "),
        new("zh-CN", "ui.text.translationsexported2.success", "已导出翻译 "),
        new("zh-HK", "ui.text.translationsexported2.success", "已匯出翻譯 "),

        new("en-US", "ui.text.translationsrefreshed.label", "Translations refreshed"),
        new("ja-JP", "ui.text.translationsrefreshed.label", "翻訳を更新しました"),
        new("zh-CN", "ui.text.translationsrefreshed.label", "翻译已刷新"),
        new("zh-HK", "ui.text.translationsrefreshed.label", "翻譯已重新整理"),

        new("en-US", "ui.text.originalintermediateserialnocannotbeempt.required", "Original intermediate serial no. cannot be empty"),
        new("ja-JP", "ui.text.originalintermediateserialnocannotbeempt.required", "元中間番号は空にできません"),
        new("zh-CN", "ui.text.originalintermediateserialnocannotbeempt.required", "原中间序号不能为空"),
        new("zh-HK", "ui.text.originalintermediateserialnocannotbeempt.required", "原中間序號不能為空"),

        new("en-US", "ui.text.originalitemnocannotbeempty.required", "Original item no. cannot be empty"),
        new("ja-JP", "ui.text.originalitemnocannotbeempty.required", "元品番は空にできません"),
        new("zh-CN", "ui.text.originalitemnocannotbeempty.required", "原品号不能为空"),
        new("zh-HK", "ui.text.originalitemnocannotbeempty.required", "原品號不能為空"),

        new("en-US", "ui.text.originaloutboundserialnocontainsspecialc.invalid", "Original outbound serial no. contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.originaloutboundserialnocontainsspecialc.invalid", "元出庫番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.originaloutboundserialnocontainsspecialc.invalid", "原出库序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.originaloutboundserialnocontainsspecialc.invalid", "原出庫序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.culturenameformatisinvalid.invalid", "Culture name format is invalid"),
        new("ja-JP", "ui.text.culturenameformatisinvalid.invalid", "言語名の形式が正しくありません"),
        new("zh-CN", "ui.text.culturenameformatisinvalid.invalid", "语言名称格式不正确"),
        new("zh-HK", "ui.text.culturenameformatisinvalid.invalid", "語言名稱格式不正確"),

        new("en-US", "ui.text.thebarcodeforthedaysdeparturefromtheware.message", "The barcode for the day's departure from the warehouse cannot be expanded."),
        new("ja-JP", "ui.text.thebarcodeforthedaysdeparturefromtheware.message", "その日の倉庫からの出発のバーコードは展開できません。"),
        new("zh-CN", "ui.text.thebarcodeforthedaysdeparturefromtheware.message", "该日出库条码无法展开。"),
        new("zh-HK", "ui.text.thebarcodeforthedaysdeparturefromtheware.message", "該日出庫條碼無法展開。"),

        new("en-US", "ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", "The barcode is invalid (not long enough), please unlock it."),
        new("ja-JP", "ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", "バーコードが無効です（長さが足りません）。ロックを解除してください。"),
        new("zh-CN", "ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", "条码无效（长度不足），请解锁。"),
        new("zh-HK", "ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", "條碼無效（長度不足），請解鎖。"),

        new("en-US", "ui.text.thebarcodeisinvalidortheshippingdestinat.invalid", "The barcode is invalid or the shipping destination/transportation method is not selected, please unlock it."),
        new("ja-JP", "ui.text.thebarcodeisinvalidortheshippingdestinat.invalid", "バーコードが無効であるか、仕向/輸送手段が選択されていません。ロックを解除してください。"),
        new("zh-CN", "ui.text.thebarcodeisinvalidortheshippingdestinat.invalid", "条码无效或未选择仕向/运输方式，请解锁。"),
        new("zh-HK", "ui.text.thebarcodeisinvalidortheshippingdestinat.invalid", "條碼無效或未選擇仕向/運輸方式，請解鎖。"),

        new("en-US", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "The call stack was exhausted and the operation was aborted. Please reduce the amount of data and try again."),
        new("ja-JP", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "呼び出しスタックが枯渇したため、操作が中止されました。データ量を減らして再度お試しください。"),
        new("zh-CN", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "调用堆栈耗尽，操作已中止。请减少数据量后重试。"),
        new("zh-HK", "ui.text.thecallstackwasexhaustedandtheoperationw.message", "調用堆棧耗盡，操作已中止。請減少資料量後重試。"),

        new("en-US", "ui.text.thecharactercodelengthcannotexceed.message", "The character code length cannot exceed 20."),
        new("ja-JP", "ui.text.thecharactercodelengthcannotexceed.message", "ロールコードの長さは20文字を超えてはなりません。"),
        new("zh-CN", "ui.text.thecharactercodelengthcannotexceed.message", "角色编码长度不能超过 20。"),
        new("zh-HK", "ui.text.thecharactercodelengthcannotexceed.message", "角色編碼長度不能超過 20。"),

        new("en-US", "ui.text.thecharacterdoesntexist.message", "The character doesn't exist."),
        new("ja-JP", "ui.text.thecharacterdoesntexist.message", "ロールが存在しません。"),
        new("zh-CN", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),
        new("zh-HK", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),

        new("en-US", "ui.text.thecsvfileisempty.message", "The CSV file is empty."),
        new("ja-JP", "ui.text.thecsvfileisempty.message", "CSV ファイルが空です。"),
        new("zh-CN", "ui.text.thecsvfileisempty.message", "CSV 文件为空。"),
        new("zh-HK", "ui.text.thecsvfileisempty.message", "CSV 檔案為空。"),

        new("en-US", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "The currently logged in user cannot be deleted."),
        new("ja-JP", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "現在ログインしているユーザーは削除できません。"),
        new("zh-CN", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能删除当前登录用户。"),
        new("zh-HK", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能刪除目前登入用戶。"),

        new("en-US", "ui.text.thecurrentuserdoesnothavepermission.message", "The current user does not have permission:"),
        new("ja-JP", "ui.text.thecurrentuserdoesnothavepermission.message", "現在のユーザーには権限がありません:"),
        new("zh-CN", "ui.text.thecurrentuserdoesnothavepermission.message", "当前用户没有权限："),
        new("zh-HK", "ui.text.thecurrentuserdoesnothavepermission.message", "目前用戶沒有權限："),

        new("en-US", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "The database connection string cannot be empty."),
        new("ja-JP", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "データベース接続文字列は空にできません。"),
        new("zh-CN", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "数据库连接字符串不能为空。"),
        new("zh-HK", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "資料庫連線字元串不能為空。"),

        new("en-US", "ui.text.thetransportationmethodcodealreadyexists.message", "The transportation method code already exists, please modify it instead."),
        new("ja-JP", "ui.text.thetransportationmethodcodealreadyexists.message", "輸送手段コードは既に存在します。代わりに変更を使用してください。"),
        new("zh-CN", "ui.text.thetransportationmethodcodealreadyexists.message", "运输方式代码已存在，请改用修改。"),
        new("zh-HK", "ui.text.thetransportationmethodcodealreadyexists.message", "運輸方式代碼已存在，請改用修改。"),

        new("en-US", "ui.text.thedestinationcodeandnamecannotbeblank.required", "The transportation method code and name cannot be blank."),
        new("ja-JP", "ui.text.thedestinationcodeandnamecannotbeblank.required", "輸送手段コードと輸送手段名は空白にできません。"),
        new("zh-CN", "ui.text.thedestinationcodeandnamecannotbeblank.required", "运输方式代码与名称不可空白。"),
        new("zh-HK", "ui.text.thedestinationcodeandnamecannotbeblank.required", "運輸方式代碼與名稱不可空白。"),

        new("en-US", "ui.text.thetransportationmethodcodecannotbechang.message", "The transportation method code cannot be changed during modification."),
        new("ja-JP", "ui.text.thetransportationmethodcodecannotbechang.message", "変更時に輸送手段コードを変更することはできません。"),
        new("zh-CN", "ui.text.thetransportationmethodcodecannotbechang.message", "修改时运输方式代码不可更改。"),
        new("zh-HK", "ui.text.thetransportationmethodcodecannotbechang.message", "修改時運輸方式代碼不可更改。"),

        new("en-US", "ui.text.thedestinationhasbeenadded.message", "The transportation method has been added."),
        new("ja-JP", "ui.text.thedestinationhasbeenadded.message", "輸送手段が追加されました。"),
        new("zh-CN", "ui.text.thedestinationhasbeenadded.message", "运输方式已新增。"),
        new("zh-HK", "ui.text.thedestinationhasbeenadded.message", "運輸方式已新增。"),

        new("en-US", "ui.text.thedestinationhasbeendeleted.message", "The transportation method has been deleted."),
        new("ja-JP", "ui.text.thedestinationhasbeendeleted.message", "輸送手段が削除されました。"),
        new("zh-CN", "ui.text.thedestinationhasbeendeleted.message", "运输方式已删除。"),
        new("zh-HK", "ui.text.thedestinationhasbeendeleted.message", "運輸方式已刪除。"),

        new("en-US", "ui.text.thedestinationhasbeenmodified.message", "The transportation method has been modified."),
        new("ja-JP", "ui.text.thedestinationhasbeenmodified.message", "輸送手段が変更されました。"),
        new("zh-CN", "ui.text.thedestinationhasbeenmodified.message", "运输方式已修改。"),
        new("zh-HK", "ui.text.thedestinationhasbeenmodified.message", "運輸方式已修改。"),

        new("en-US", "ui.text.thedestinationtobemodifiedwasnotfound.message", "The transportation method to be modified was not found."),
        new("ja-JP", "ui.text.thedestinationtobemodifiedwasnotfound.message", "変更する輸送手段が見つかりません。"),
        new("zh-CN", "ui.text.thedestinationtobemodifiedwasnotfound.message", "未找到要修改的运输方式。"),
        new("zh-HK", "ui.text.thedestinationtobemodifiedwasnotfound.message", "未找到要修改的運輸方式。"),

        new("en-US", "ui.text.thedestinationtodeletewasnotfound.message", "The transportation method to delete was not found."),
        new("ja-JP", "ui.text.thedestinationtodeletewasnotfound.message", "削除する輸送手段が見つかりません。"),
        new("zh-CN", "ui.text.thedestinationtodeletewasnotfound.message", "未找到要删除的运输方式。"),
        new("zh-HK", "ui.text.thedestinationtodeletewasnotfound.message", "未找到要刪除的運輸方式。"),

        new("en-US", "ui.text.theexportpathcannotbeempty.required", "The export path cannot be empty."),
        new("ja-JP", "ui.text.theexportpathcannotbeempty.required", "エクスポートパスは空にできません。"),
        new("zh-CN", "ui.text.theexportpathcannotbeempty.required", "导出路径不能为空。"),
        new("zh-HK", "ui.text.theexportpathcannotbeempty.required", "匯出路徑不能為空。"),

        new("en-US", "ui.text.theexportpathisinvalid.invalid", "The export path is invalid."),
        new("ja-JP", "ui.text.theexportpathisinvalid.invalid", "エクスポート パスが無効です。"),
        new("zh-CN", "ui.text.theexportpathisinvalid.invalid", "导出路径无效。"),
        new("zh-HK", "ui.text.theexportpathisinvalid.invalid", "匯出路徑無效。"),

        new("en-US", "ui.text.thefileextensionmustbe.message", "The file extension must be"),
        new("ja-JP", "ui.text.thefileextensionmustbe.message", "ファイル拡張子は次のいずれかでなければなりません："),
        new("zh-CN", "ui.text.thefileextensionmustbe.message", "文件扩展名必须是 "),
        new("zh-HK", "ui.text.thefileextensionmustbe.message", "檔案擴展名必須是 "),

        new("en-US", "ui.text.thefilepathcannotbeempty.required", "The file path cannot be empty."),
        new("ja-JP", "ui.text.thefilepathcannotbeempty.required", "ファイルパスは空にできません。"),
        new("zh-CN", "ui.text.thefilepathcannotbeempty.required", "文件路径不能为空。"),
        new("zh-HK", "ui.text.thefilepathcannotbeempty.required", "檔案路徑不能為空。"),

        new("en-US", "ui.text.thefilepathisinvalid.invalid", "The file path is invalid."),
        new("ja-JP", "ui.text.thefilepathisinvalid.invalid", "ファイルパスが無効です。"),
        new("zh-CN", "ui.text.thefilepathisinvalid.invalid", "文件路径无效。"),
        new("zh-HK", "ui.text.thefilepathisinvalid.invalid", "檔案路徑無效。"),

        new("en-US", "ui.text.theimportfiledoesnotexist.message", "The import file does not exist."),
        new("ja-JP", "ui.text.theimportfiledoesnotexist.message", "インポートファイルが存在しません。"),
        new("zh-CN", "ui.text.theimportfiledoesnotexist.message", "导入文件不存在。"),
        new("zh-HK", "ui.text.theimportfiledoesnotexist.message", "匯入檔案不存在。"),

        new("en-US", "ui.text.theimportfilehasnodata.message", "The import file has no data."),
        new("ja-JP", "ui.text.theimportfilehasnodata.message", "インポート ファイルにはデータがありません。"),
        new("zh-CN", "ui.text.theimportfilehasnodata.message", "导入文件没有数据。"),
        new("zh-HK", "ui.text.theimportfilehasnodata.message", "匯入檔案沒有資料。"),

        new("en-US", "ui.text.theitemhasbeendeleted.message", "The item has been deleted."),
        new("ja-JP", "ui.text.theitemhasbeendeleted.message", "アイテムが削除されました。"),
        new("zh-CN", "ui.text.theitemhasbeendeleted.message", "物料已删除。"),
        new("zh-HK", "ui.text.theitemhasbeendeleted.message", "物料已刪除。"),

        new("en-US", "ui.text.theitemtobedeletedwasnotfound.message", "The item to be deleted was not found."),
        new("ja-JP", "ui.text.theitemtobedeletedwasnotfound.message", "削除する資材が見つかりません。"),
        new("zh-CN", "ui.text.theitemtobedeletedwasnotfound.message", "未找到要删除的物料。"),
        new("zh-HK", "ui.text.theitemtobedeletedwasnotfound.message", "未找到要刪除的物料。"),

        new("en-US", "ui.text.thelasttwodigitsofshippingdestinationand.message", "The last two digits of shipping destination and product number cannot be left blank."),
        new("ja-JP", "ui.text.thelasttwodigitsofshippingdestinationand.message", "出荷先と品番の最後の2桁は空白にできません。"),
        new("zh-CN", "ui.text.thelasttwodigitsofshippingdestinationand.message", "仕向与品号最后两位不可空白。"),
        new("zh-HK", "ui.text.thelasttwodigitsofshippingdestinationand.message", "仕向與品號最後兩位不可空白。"),

        new("en-US", "ui.text.thelasttwodigitsoftheitemnumber.label", "The last two digits of the item number"),
        new("ja-JP", "ui.text.thelasttwodigitsoftheitemnumber.label", "品番の下2桁"),
        new("zh-CN", "ui.text.thelasttwodigitsoftheitemnumber.label", "品号最后两位"),
        new("zh-HK", "ui.text.thelasttwodigitsoftheitemnumber.label", "品號最後兩位"),

        new("en-US", "ui.text.thelasttwodigitsoftheitemnumberconta.invalid", "The last two digits of the item number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.thelasttwodigitsoftheitemnumberconta.invalid", "品番の下2桁に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.thelasttwodigitsoftheitemnumberconta.invalid", "品号最后两位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.thelasttwodigitsoftheitemnumberconta.invalid", "品號最後兩位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.thematerialhasbeenadded.message", "The material has been added."),
        new("ja-JP", "ui.text.thematerialhasbeenadded.message", "アイテムが追加されました。"),
        new("zh-CN", "ui.text.thematerialhasbeenadded.message", "物料已新增。"),
        new("zh-HK", "ui.text.thematerialhasbeenadded.message", "物料已新增。"),

        new("en-US", "ui.text.thematerialhasbeenmodified.message", "The material has been modified."),
        new("ja-JP", "ui.text.thematerialhasbeenmodified.message", "アイテムが変更されました。"),
        new("zh-CN", "ui.text.thematerialhasbeenmodified.message", "物料已修改。"),
        new("zh-HK", "ui.text.thematerialhasbeenmodified.message", "物料已修改。"),

        new("en-US", "ui.text.thematerialtobemodifiedwasnotfound.message", "The material to be modified was not found."),
        new("ja-JP", "ui.text.thematerialtobemodifiedwasnotfound.message", "変更する資材が見つかりません。"),
        new("zh-CN", "ui.text.thematerialtobemodifiedwasnotfound.message", "未找到要修改的物料。"),
        new("zh-HK", "ui.text.thematerialtobemodifiedwasnotfound.message", "未找到要修改的物料。"),

        new("en-US", "ui.text.themeloaded.success", "Theme loaded"),
        new("ja-JP", "ui.text.themeloaded.success", "テーマの読み込みが完了しました"),
        new("zh-CN", "ui.text.themeloaded.success", "主题加载完成"),
        new("zh-HK", "ui.text.themeloaded.success", "主題載入完成"),

        new("en-US", "ui.text.themedark.message", "Theme: Dark"),
        new("ja-JP", "ui.text.themedark.message", "テーマ：ダーク"),
        new("zh-CN", "ui.text.themedark.message", "主题：暗黑"),
        new("zh-HK", "ui.text.themedark.message", "主題：暗黑"),

        new("en-US", "ui.text.themebright.message", "Theme: bright"),
        new("ja-JP", "ui.text.themebright.message", "テーマ：明るい"),
        new("zh-CN", "ui.text.themebright.message", "主题：明亮"),
        new("zh-HK", "ui.text.themebright.message", "主題：明亮"),

        new("en-US", "ui.text.theme.hint", "Switch between light and dark themes"),
        new("ja-JP", "ui.text.theme.hint", "ライトテーマとダークテーマを切り替え"),
        new("zh-CN", "ui.text.theme.hint", "切换明亮或暗黑主题"),
        new("zh-HK", "ui.text.theme.hint", "切換明亮或暗黑主題"),
        new("en-US", "ui.text.themessagewindowdisplaysfailuretitle.error", "The message window displays failure: {Title}"),
        new("ja-JP", "ui.text.themessagewindowdisplaysfailuretitle.error", "メッセージウィンドウの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.themessagewindowdisplaysfailuretitle.error", "消息窗显示失败：{Title}"),
        new("zh-HK", "ui.text.themessagewindowdisplaysfailuretitle.error", "消息窗顯示失敗：{Title}"),

        new("en-US", "ui.text.themodelfieldistoolong.message", "The shipping destination field is too long:"),
        new("ja-JP", "ui.text.themodelfieldistoolong.message", "仕向フィールドが長すぎます:"),
        new("zh-CN", "ui.text.themodelfieldistoolong.message", "仕向字段超长："),
        new("zh-HK", "ui.text.themodelfieldistoolong.message", "仕向字段超長："),

        new("en-US", "ui.text.themodelhasbeenadded.message", "The shipping destination has been added."),
        new("ja-JP", "ui.text.themodelhasbeenadded.message", "仕向が追加されました。"),
        new("zh-CN", "ui.text.themodelhasbeenadded.message", "仕向已新增。"),
        new("zh-HK", "ui.text.themodelhasbeenadded.message", "仕向已新增。"),

        new("en-US", "ui.text.themodelhasbeendeleted.message", "The shipping destination has been deleted."),
        new("ja-JP", "ui.text.themodelhasbeendeleted.message", "仕向は削除されました。"),
        new("zh-CN", "ui.text.themodelhasbeendeleted.message", "仕向已删除。"),
        new("zh-HK", "ui.text.themodelhasbeendeleted.message", "仕向已刪除。"),

        new("en-US", "ui.text.themodelhasbeenmodified.message", "The shipping destination has been modified."),
        new("ja-JP", "ui.text.themodelhasbeenmodified.message", "仕向が変更されました。"),
        new("zh-CN", "ui.text.themodelhasbeenmodified.message", "仕向已修改。"),
        new("zh-HK", "ui.text.themodelhasbeenmodified.message", "仕向已修改。"),

        new("en-US", "ui.text.themodeltobedeletedwasnotfound.message", "The shipping destination to be deleted was not found."),
        new("ja-JP", "ui.text.themodeltobedeletedwasnotfound.message", "削除する仕向が見つかりません。"),
        new("zh-CN", "ui.text.themodeltobedeletedwasnotfound.message", "未找到要删除的仕向。"),
        new("zh-HK", "ui.text.themodeltobedeletedwasnotfound.message", "未找到要刪除的仕向。"),

        new("en-US", "ui.text.themodeltobemodifiedwasnotfound.message", "The shipping destination to be modified was not found."),
        new("ja-JP", "ui.text.themodeltobemodifiedwasnotfound.message", "変更する仕向が見つかりません。"),
        new("zh-CN", "ui.text.themodeltobemodifiedwasnotfound.message", "未找到要修改的仕向。"),
        new("zh-HK", "ui.text.themodeltobemodifiedwasnotfound.message", "未找到要修改的仕向。"),

        new("en-US", "ui.text.thenewdestinationhasbeencancelled.message", "The new transportation method has been cancelled."),
        new("ja-JP", "ui.text.thenewdestinationhasbeencancelled.message", "新規輸送手段の追加がキャンセルされました。"),
        new("zh-CN", "ui.text.thenewdestinationhasbeencancelled.message", "已取消新增运输方式。"),
        new("zh-HK", "ui.text.thenewdestinationhasbeencancelled.message", "已取消新增運輸方式。"),

        new("en-US", "ui.text.thenewmodelhasbeencancelled.message", "The new shipping destination has been cancelled."),
        new("ja-JP", "ui.text.thenewmodelhasbeencancelled.message", "仕向の追加をキャンセルしました。"),
        new("zh-CN", "ui.text.thenewmodelhasbeencancelled.message", "已取消新增仕向。"),
        new("zh-HK", "ui.text.thenewmodelhasbeencancelled.message", "已取消新增仕向。"),

        new("en-US", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "The number of imported header columns is insufficient."),
        new("ja-JP", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "インポートされたヘッダー列の数が不十分です。"),
        new("zh-CN", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "导入表头列数不足。"),
        new("zh-HK", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "匯入表頭列數不足。"),

        new("en-US", "ui.text.shippingdestinationcannotbechangedduring.message", "Shipping destination cannot be changed during modification."),
        new("ja-JP", "ui.text.shippingdestinationcannotbechangedduring.message", "変更時に仕向先を変更することはできません。"),
        new("zh-CN", "ui.text.shippingdestinationcannotbechangedduring.message", "修改时仕向不可更改。"),
        new("zh-HK", "ui.text.shippingdestinationcannotbechangedduring.message", "修改時仕向不可更改。"),

        new("en-US", "ui.text.theoutboundupdatedidnottakeeffect.message", "The outbound update did not take effect."),
        new("ja-JP", "ui.text.theoutboundupdatedidnottakeeffect.message", "送信更新は有効になりませんでした。"),
        new("zh-CN", "ui.text.theoutboundupdatedidnottakeeffect.message", "出库更新未生效。"),
        new("zh-HK", "ui.text.theoutboundupdatedidnottakeeffect.message", "出庫更新未生效。"),

        new("en-US", "ui.text.thepermissioncodemustbealllowercaseandha.message", "The permission code must be all lowercase and have at least three paragraphs, such as scan:system:list or scan:in:create."),
        new("ja-JP", "ui.text.thepermissioncodemustbealllowercaseandha.message", "権限コードはすべて小文字で、少なくとも3つのセクションで構成されている必要があります。例：scan:system:listまたはscan:in:create。"),
        new("zh-CN", "ui.text.thepermissioncodemustbealllowercaseandha.message", "权限编码必须全部小写且最少三段，例如 scan:system:list 或 scan:in:create。"),
        new("zh-HK", "ui.text.thepermissioncodemustbealllowercaseandha.message", "權限編碼必須全部小寫且最少三段，例如 scan:system:list 或 scan:in:create。"),

        new("en-US", "ui.text.thepositionalreadyexistspleasemodifyitinstead.message", "The position already exists, please modify it instead."),
        new("ja-JP", "ui.text.thepositionalreadyexistspleasemodifyitinstead.message", "出荷先は既に存在します。変更してください。"),
        new("zh-CN", "ui.text.thepositionalreadyexistspleasemodifyitinstead.message", "仕向已存在，请改用修改。"),
        new("zh-HK", "ui.text.thepositionalreadyexistspleasemodifyitinstead.message", "仕向已存在，請改用修改。"),

        new("en-US", "ui.text.theproductnumberalreadyexistspleasemodif.message", "The product number already exists, please modify it instead."),
        new("ja-JP", "ui.text.theproductnumberalreadyexistspleasemodif.message", "品番は既に存在します。変更してください。"),
        new("zh-CN", "ui.text.theproductnumberalreadyexistspleasemodif.message", "品号已存在，请改用修改。"),
        new("zh-HK", "ui.text.theproductnumberalreadyexistspleasemodif.message", "品號已存在，請改用修改。"),

        new("en-US", "ui.text.theproductnumberandproductnamecannotbeleftblank.message", "The product number and product name cannot be left blank."),
        new("ja-JP", "ui.text.theproductnumberandproductnamecannotbeleftblank.message", "品番と品名は空白にできません。"),
        new("zh-CN", "ui.text.theproductnumberandproductnamecannotbeleftblank.message", "品号与品名不可空白。"),
        new("zh-HK", "ui.text.theproductnumberandproductnamecannotbeleftblank.message", "品號與品名不可空白。"),

        new("en-US", "ui.text.theproductnumbercannotbechangedwhenmodifying.message", "The product number cannot be changed when modifying."),
        new("ja-JP", "ui.text.theproductnumbercannotbechangedwhenmodifying.message", "変更時に品番を変更することはできません。"),
        new("zh-CN", "ui.text.theproductnumbercannotbechangedwhenmodifying.message", "修改时品号不可更改。"),
        new("zh-HK", "ui.text.theproductnumbercannotbechangedwhenmodifying.message", "修改時品號不可更改。"),

        new("en-US", "ui.text.theproductnumberdoesnotexistpleaseunlockit.message", "The product number does not exist, please unlock it."),
        new("ja-JP", "ui.text.theproductnumberdoesnotexistpleaseunlockit.message", "品番が存在しません。ロックを解除してください。"),
        new("zh-CN", "ui.text.theproductnumberdoesnotexistpleaseunlockit.message", "品号不存在，请解锁。"),
        new("zh-HK", "ui.text.theproductnumberdoesnotexistpleaseunlockit.message", "品號不存在，請解鎖。"),

        new("en-US", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "There are no exportable records for the current page."),
        new("ja-JP", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "現在のページにはエクスポート可能なレコードがありません。"),
        new("zh-CN", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "当前页没有可导出的记录。"),
        new("zh-HK", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "目前頁沒有可匯出的記錄。"),

        new("en-US", "ui.text.therearenoworksheetsavailableinexceltoimport.message", "There are no worksheets available in Excel to import."),
        new("ja-JP", "ui.text.therearenoworksheetsavailableinexceltoimport.message", "Excel にインポート可能なシートがありません。"),
        new("zh-CN", "ui.text.therearenoworksheetsavailableinexceltoimport.message", "Excel 中没有可导入的工作表。"),
        new("zh-HK", "ui.text.therearenoworksheetsavailableinexceltoimport.message", "Excel 中沒有可匯入的工作表。"),

        new("en-US", "ui.text.thereisnodatatoexport.empty", "There is no data to export."),
        new("ja-JP", "ui.text.thereisnodatatoexport.empty", "エクスポートできるデータがありません。"),
        new("zh-CN", "ui.text.thereisnodatatoexport.empty", "没有可导出的数据。"),
        new("zh-HK", "ui.text.thereisnodatatoexport.empty", "沒有可匯出的資料。"),

        new("en-US", "ui.text.thereisnooutboundscandataonthatday.message", "There is no outbound scan data on that day."),
        new("ja-JP", "ui.text.thereisnooutboundscandataonthatday.message", "その日には送信スキャン データはありません。"),
        new("zh-CN", "ui.text.thereisnooutboundscandataonthatday.message", "该日无出库扫描数据。"),
        new("zh-HK", "ui.text.thereisnooutboundscandataonthatday.message", "該日無出庫掃描資料。"),

        new("en-US", "ui.text.thereisnowarehousingscandataonthatday.message", "There is no warehousing scan data on that day."),
        new("ja-JP", "ui.text.thereisnowarehousingscandataonthatday.message", "その日の入庫スキャンデータはありません。"),
        new("zh-CN", "ui.text.thereisnowarehousingscandataonthatday.message", "该日无入库扫描数据。"),
        new("zh-HK", "ui.text.thereisnowarehousingscandataonthatday.message", "該日無入庫掃描資料。"),

        new("en-US", "ui.text.thesuperuserrolecannotbedeactivated.message", "The superUser Roles cannot be deactivated."),
        new("ja-JP", "ui.text.thesuperuserrolecannotbedeactivated.message", "スーパーユーザーの役割を非アクティブ化することはできません。"),
        new("zh-CN", "ui.text.thesuperuserrolecannotbedeactivated.message", "超级角色用户不能停用。"),
        new("zh-HK", "ui.text.thesuperuserrolecannotbedeactivated.message", "超級角色用戶不能停用。"),

        new("en-US", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "The system user cannot be identified and cannot log in."),
        new("ja-JP", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "システムユーザーを認識できないため、ログインできません。"),
        new("zh-CN", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "无法识别系统用户，不能登录。"),
        new("zh-HK", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "無法識別系統用戶，不能登入。"),

        new("en-US", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. The user shall bear the consequences caused by improper use, unauthorized modification or unauthorized deployment."),
        new("ja-JP", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. ユーザーは、不適切な使用、不正な改造、または不正な展開によって引き起こされる結果を負担するものとします。"),
        new("zh-CN", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. 因不当使用、擅自改动或越权部署造成的后果，由使用者自行承担。"),
        new("zh-HK", "ui.text.n4theusershallbeartheconsequencescausedb.message", "4. 因不當使用、擅自改動或越權部署造成的後果，由使用者自行承擔。"),

        new("en-US", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "The user type must be Super User, Guest User, or End User."),
        new("ja-JP", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "ユーザータイプは、スーパーユーザー、ゲストユーザー、またはエンドユーザーである必要があります。"),
        new("zh-CN", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用户类型必须是超级用户、来宾用户或终端用户。"),
        new("zh-HK", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用戶類型必須是超級用戶、來賓用戶或終端用戶。"),

        new("en-US", "ui.text.thewarehousingbarcodecannotbeexpandedonthatday.message", "The warehousing barcode cannot be expanded on that day."),
        new("ja-JP", "ui.text.thewarehousingbarcodecannotbeexpandedonthatday.message", "当日の入庫バーコード展開はできません。"),
        new("zh-CN", "ui.text.thewarehousingbarcodecannotbeexpandedonthatday.message", "该日入库条码无法展开。"),
        new("zh-HK", "ui.text.thewarehousingbarcodecannotbeexpandedonthatday.message", "該日入庫條碼無法展開。"),

        new("en-US", "ui.text.thisscansessionrecords.message", "This scan session records"),
        new("ja-JP", "ui.text.thisscansessionrecords.message", "今回のスキャン記録"),
        new("zh-CN", "ui.text.thisscansessionrecords.message", "本次扫描记录"),
        new("zh-HK", "ui.text.thisscansessionrecords.message", "本次掃描記錄"),

        new("en-US", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. This software is proprietary software and the copyright belongs to the developer."),
        new("ja-JP", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. このソフトウェアは独自のソフトウェアであり、著作権は開発者に属します。"),
        new("zh-CN", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. 本软件为专有软件，著作权归开发者所有。"),
        new("zh-HK", "ui.text.n1thissoftwareisproprietarysoftwareandth.message", "1. 本軟件為專有軟件，著作權歸開發者所有。"),

        new("en-US", "ui.text.tips.label", "Tips"),
        new("ja-JP", "ui.text.tips.label", "ヒント"),
        new("zh-CN", "ui.text.tips.label", "提示"),
        new("zh-HK", "ui.text.tips.label", "提示"),

        new("en-US", "ui.text.tips.title", "Tips"),
        new("ja-JP", "ui.text.tips.title", "ヒント"),
        new("zh-CN", "ui.text.tips.title", "提示"),
        new("zh-HK", "ui.text.tips.title", "提示"),

        new("en-US", "ui.text.total.message", "Total"),
        new("ja-JP", "ui.text.total.message", "合計"),
        new("zh-CN", "ui.text.total.message", "合计"),
        new("zh-HK", "ui.text.total.message", "合計"),

        new("en-US", "ui.text.totalcapacity.label", "Total"),
        new("ja-JP", "ui.text.totalcapacity.label", "合計"),
        new("zh-CN", "ui.text.totalcapacity.label", "总量"),
        new("zh-HK", "ui.text.totalcapacity.label", "總量"),

        new("en-US", "ui.text.totaltotalcountitems.message", "Total {TotalCount}"),
        new("ja-JP", "ui.text.totaltotalcountitems.message", "全{TotalCount}件"),
        new("zh-CN", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 条"),
        new("zh-HK", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 條"),

        new("en-US", "ui.text.traditionalchinese.message", "Traditional Chinese"),
        new("ja-JP", "ui.text.traditionalchinese.message", "繁体字中国語"),
        new("zh-CN", "ui.text.traditionalchinese.message", "繁體中文"),
        new("zh-HK", "ui.text.traditionalchinese.message", "繁體中文"),

        new("en-US", "ui.text.transactionrollback.message", "Transaction rollback."),
        new("ja-JP", "ui.text.transactionrollback.message", "トランザクションのロールバック。"),
        new("zh-CN", "ui.text.transactionrollback.message", "事务回滚。"),
        new("zh-HK", "ui.text.transactionrollback.message", "事務回滾。"),

        new("en-US", "ui.text.translation.hint", "Maintain localization translations"),
        new("ja-JP", "ui.text.translation.hint", "ローカライズ翻訳を保守"),
        new("zh-CN", "ui.text.translation.hint", "维护本地化翻译"),
        new("zh-HK", "ui.text.translation.hint", "維護本地化翻譯"),

        new("en-US", "ui.text.translation.title", "Localization translation"),
        new("ja-JP", "ui.text.translation.title", "ローカライズ翻訳"),
        new("zh-CN", "ui.text.translation.title", "本地化翻译"),
        new("zh-HK", "ui.text.translation.title", "本地化翻譯"),

        new("en-US", "ui.text.translationinformationtable.message", "Translation information table"),
        new("ja-JP", "ui.text.translationinformationtable.message", "翻訳情報テーブル"),
        new("zh-CN", "ui.text.translationinformationtable.message", "翻译信息表"),
        new("zh-HK", "ui.text.translationinformationtable.message", "翻譯資訊表"),

        new("en-US", "ui.text.translationkey.label", "Translation Key"),
        new("ja-JP", "ui.text.translationkey.label", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.label", "翻译键"),
        new("zh-HK", "ui.text.translationkey.label", "翻譯鍵"),

        new("en-US", "ui.text.translationkey.placeholder", "Translation key"),
        new("ja-JP", "ui.text.translationkey.placeholder", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.placeholder", "翻译键"),
        new("zh-HK", "ui.text.translationkey.placeholder", "翻譯鍵"),

        new("en-US", "ui.text.translationkeycontainsspecialcharact.invalid", "Translation key contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationkeycontainsspecialcharact.invalid", "翻訳キーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationkeycontainsspecialcharact.invalid", "翻译键包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationkeycontainsspecialcharact.invalid", "翻譯鍵包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationrecords.fragment", " translation records."),
        new("ja-JP", "ui.text.translationrecords.fragment", " 件の翻訳。"),
        new("zh-CN", "ui.text.translationrecords.fragment", " 条翻译。"),
        new("zh-HK", "ui.text.translationrecords.fragment", " 條翻譯。"),

        new("en-US", "ui.text.translationrecordsirreversible.fragment", " translation records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.translationrecordsirreversible.fragment", " 件の翻訳を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.translationrecordsirreversible.fragment", " 条翻译？删除后不可恢复。"),
        new("zh-HK", "ui.text.translationrecordsirreversible.fragment", " 條翻譯？刪除後不可恢復。"),

        new("en-US", "ui.text.translationsloaded.success", "Translations loaded"),
        new("ja-JP", "ui.text.translationsloaded.success", "翻訳の読み込みが完了しました"),
        new("zh-CN", "ui.text.translationsloaded.success", "翻译加载完成"),
        new("zh-HK", "ui.text.translationsloaded.success", "翻譯載入完成"),
        new("en-US", "ui.text.translationtemplate.message", "Translation template"),
        new("ja-JP", "ui.text.translationtemplate.message", "翻訳テンプレート"),
        new("zh-CN", "ui.text.translationtemplate.message", "翻译模板"),
        new("zh-HK", "ui.text.translationtemplate.message", "翻譯模板"),

        new("en-US", "ui.text.translationvalue.label", "Translation Value"),
        new("ja-JP", "ui.text.translationvalue.label", "翻訳値"),
        new("zh-CN", "ui.text.translationvalue.label", "翻译值"),
        new("zh-HK", "ui.text.translationvalue.label", "翻譯值"),

        new("en-US", "ui.text.translationvaluecontainsspecialchara.invalid", "Translation value contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationvaluecontainsspecialchara.invalid", "翻訳値に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationvaluecontainsspecialchara.invalid", "翻译值包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationvaluecontainsspecialchara.invalid", "翻譯值包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.transportationmethodcodecontainsspec.invalid", "Transportation method code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.transportationmethodcodecontainsspec.invalid", "輸送方法コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.transportationmethodcodecontainsspec.invalid", "运输方式代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.transportationmethodcodecontainsspec.invalid", "運輸方式代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.transportationmethodnamecontainsspec.invalid", "Transportation method name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.transportationmethodnamecontainsspec.invalid", "輸送方法名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.transportationmethodnamecontainsspec.invalid", "运输方式名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.transportationmethodnamecontainsspec.invalid", "運輸方式名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.transpose.hint", "Transpose rows and columns"),
        new("ja-JP", "ui.text.transpose.hint", "行と列を転置"),
        new("zh-CN", "ui.text.transpose.hint", "转置当前表格的行列"),
        new("zh-HK", "ui.text.transpose.hint", "轉置目前表格的行列"),

        new("en-US", "ui.text.transvalue.invalid", "Translation value format is invalid."),
        new("ja-JP", "ui.text.transvalue.invalid", "翻訳値の形式が正しくありません。"),
        new("zh-CN", "ui.text.transvalue.invalid", "翻译值格式不正确。"),
        new("zh-HK", "ui.text.transvalue.invalid", "翻譯值格式不正確。"),

        new("en-US", "ui.text.trayexit.hint", "Exit the program from the tray icon"),
        new("ja-JP", "ui.text.trayexit.hint", "トレイアイコンからプログラムを終了"),
        new("zh-CN", "ui.text.trayexit.hint", "从托盘图标退出程序"),
        new("zh-HK", "ui.text.trayexit.hint", "從系統匣圖示退出程式"),

        new("en-US", "ui.text.trayexit.label", "Exit"),
        new("ja-JP", "ui.text.trayexit.label", "終了"),
        new("zh-CN", "ui.text.trayexit.label", "退出"),
        new("zh-HK", "ui.text.trayexit.label", "結束"),

        new("en-US", "ui.text.trayicon.hint", "Click to restore the window"),
        new("ja-JP", "ui.text.trayicon.hint", "クリックしてウィンドウを再表示"),
        new("zh-CN", "ui.text.trayicon.hint", "点击唤醒程序"),
        new("zh-HK", "ui.text.trayicon.hint", "點擊喚醒程式"),

        new("en-US", "ui.text.trayrestore.hint", "Open the main window"),
        new("ja-JP", "ui.text.trayrestore.hint", "メインウィンドウを開く"),
        new("zh-CN", "ui.text.trayrestore.hint", "打开主窗口"),
        new("zh-HK", "ui.text.trayrestore.hint", "開啟主視窗"),

        new("en-US", "ui.text.trayrestore.label", "Open"),
        new("ja-JP", "ui.text.trayrestore.label", "開く"),
        new("zh-CN", "ui.text.trayrestore.label", "打开"),
        new("zh-HK", "ui.text.trayrestore.label", "開啟"),

        new("en-US", "ui.text.type.label", "Type"),
        new("ja-JP", "ui.text.type.label", "タイプ"),
        new("zh-CN", "ui.text.type.label", "类型"),
        new("zh-HK", "ui.text.type.label", "類型"),

        new("en-US", "ui.text.ui20.invalid", "System UI culture cannot exceed 20 characters"),
        new("ja-JP", "ui.text.ui20.invalid", "システム UI 言語は20文字を超えることはできません"),
        new("zh-CN", "ui.text.ui20.invalid", "系统 UI 语言长度不能超过20个字符"),
        new("zh-HK", "ui.text.ui20.invalid", "系統 UI 語言長度不能超過20個字元"),

        new("en-US", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "Unable to identify system user (domain\\user is empty)."),
        new("ja-JP", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "システムユーザーを認識できません（ドメイン\\ユーザーが空です）。"),
        new("zh-CN", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "无法识别系统用户（域\\用户为空）。"),
        new("zh-HK", "ui.text.unabletoidentifysystemuserdomainuserisempty.message", "無法識別系統用戶（域\\用戶為空）。"),
        new("en-US", "ui.text.unabletoopenhelpinwindow.message", "Unable to open help in window:"),
        new("ja-JP", "ui.text.unabletoopenhelpinwindow.message", "ウィンドウでヘルプを開くことができません："),
        new("zh-CN", "ui.text.unabletoopenhelpinwindow.message", "无法在窗口中打开帮助："),
        new("zh-HK", "ui.text.unabletoopenhelpinwindow.message", "無法在視窗中開啟幫助："),

        new("en-US", "ui.text.unassignedusers.message", "Unassigned users"),
        new("ja-JP", "ui.text.unassignedusers.message", "未割当のユーザー"),
        new("zh-CN", "ui.text.unassignedusers.message", "未分配用户"),
        new("zh-HK", "ui.text.unassignedusers.message", "未分配用戶"),

        new("en-US", "ui.text.undelete.message", "Undelete"),
        new("ja-JP", "ui.text.undelete.message", "削除をキャンセルしました"),
        new("zh-CN", "ui.text.undelete.message", "已取消删除"),
        new("zh-HK", "ui.text.undelete.message", "已取消刪除"),

        new("en-US", "ui.text.unknown.message", "Unknown"),
        new("ja-JP", "ui.text.unknown.message", "不明"),
        new("zh-CN", "ui.text.unknown.message", "未知"),
        new("zh-HK", "ui.text.unknown.message", "未知"),

        new("en-US", "ui.text.unknownbasicdatatab.message", "Unknown basic data tab."),
        new("ja-JP", "ui.text.unknownbasicdatatab.message", "不明な基礎データタブ。"),
        new("zh-CN", "ui.text.unknownbasicdatatab.message", "未知的基础数据页签。"),
        new("zh-HK", "ui.text.unknownbasicdatatab.message", "未知的基礎資料頁簽。"),

        new("en-US", "ui.text.unlock.label", "Unlock"),
        new("ja-JP", "ui.text.unlock.label", "ロック解除"),
        new("zh-CN", "ui.text.unlock.label", "解锁"),
        new("zh-HK", "ui.text.unlock.label", "解鎖"),

        new("en-US", "ui.text.unlocked.message", "Unlocked"),
        new("ja-JP", "ui.text.unlocked.message", "ロック解除済み"),
        new("zh-CN", "ui.text.unlocked.message", "已解锁"),
        new("zh-HK", "ui.text.unlocked.message", "已解鎖"),

        new("en-US", "ui.text.unlockedpleasecontinuescanning.message", "Unlocked, please continue scanning."),
        new("ja-JP", "ui.text.unlockedpleasecontinuescanning.message", "ロックが解除されました。スキャンを続行してください。"),
        new("zh-CN", "ui.text.unlockedpleasecontinuescanning.message", "已解锁，请继续扫描。"),
        new("zh-HK", "ui.text.unlockedpleasecontinuescanning.message", "已解鎖，請繼續掃描。"),

        new("en-US", "ui.text.unlockemailrecipients.message", "Unlock email recipients"),
        new("ja-JP", "ui.text.unlockemailrecipients.message", "解除メール宛先"),
        new("zh-CN", "ui.text.unlockemailrecipients.message", "解锁邮件收件人"),
        new("zh-HK", "ui.text.unlockemailrecipients.message", "解鎖郵件收件人"),

        new("en-US", "ui.text.unlockemailrecipientscontainsspecial.invalid", "Unlock email recipients contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.unlockemailrecipientscontainsspecial.invalid", "解除メール宛先に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.unlockemailrecipientscontainsspecial.invalid", "解锁邮件收件人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.unlockemailrecipientscontainsspecial.invalid", "解鎖郵件收件人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.unlockemailstatus.message", "Unlock email status"),
        new("ja-JP", "ui.text.unlockemailstatus.message", "解除メール状態"),
        new("zh-CN", "ui.text.unlockemailstatus.message", "解锁邮件状态"),
        new("zh-HK", "ui.text.unlockemailstatus.message", "解鎖郵件狀態"),

        new("en-US", "ui.text.unlockemailstatuscontainsspecialchar.invalid", "Unlock email status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.unlockemailstatuscontainsspecialchar.invalid", "解除メール状態に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.unlockemailstatuscontainsspecialchar.invalid", "解锁邮件状态包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.unlockemailstatuscontainsspecialchar.invalid", "解鎖郵件狀態包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.unlockexpirationtime.message", "Unlock expiration time"),
        new("ja-JP", "ui.text.unlockexpirationtime.message", "ロック解除の有効期限"),
        new("zh-CN", "ui.text.unlockexpirationtime.message", "解锁过期时间"),
        new("zh-HK", "ui.text.unlockexpirationtime.message", "解鎖過期時間"),

        new("en-US", "ui.text.unlockfailed.error", "Unlock failed"),
        new("ja-JP", "ui.text.unlockfailed.error", "ロック解除に失敗しました"),
        new("zh-CN", "ui.text.unlockfailed.error", "解锁失败"),
        new("zh-HK", "ui.text.unlockfailed.error", "解鎖失敗"),

        new("en-US", "ui.text.unlockfailed2.error", "Unlock failed:"),
        new("ja-JP", "ui.text.unlockfailed2.error", "ロック解除に失敗しました："),
        new("zh-CN", "ui.text.unlockfailed2.error", "解锁失败："),
        new("zh-HK", "ui.text.unlockfailed2.error", "解鎖失敗："),

        new("en-US", "ui.text.unlockfailedpasswordisinvalidorexpiredva.invalid", "Unlock failed: Password is invalid or expired (valid for 5 minutes)."),
        new("ja-JP", "ui.text.unlockfailedpasswordisinvalidorexpiredva.invalid", "ロック解除に失敗しました：パスワードが無効か、期限が切れています（有効期限は5分です）。"),
        new("zh-CN", "ui.text.unlockfailedpasswordisinvalidorexpiredva.invalid", "解锁失败：密码无效或已过期（有效期 5 分钟）。"),
        new("zh-HK", "ui.text.unlockfailedpasswordisinvalidorexpiredva.invalid", "解鎖失敗：密碼無效或已過期（有效期 5 分鐘）。"),

        new("en-US", "ui.text.unlockpassword.message", "Unlock password"),
        new("ja-JP", "ui.text.unlockpassword.message", "解除パスワード"),
        new("zh-CN", "ui.text.unlockpassword.message", "解锁密码"),
        new("zh-HK", "ui.text.unlockpassword.message", "解鎖密碼"),

        new("en-US", "ui.text.unlockpassword2.message", "Unlock password:"),
        new("ja-JP", "ui.text.unlockpassword2.message", "ロック解除パスワード："),
        new("zh-CN", "ui.text.unlockpassword2.message", "解锁密码："),
        new("zh-HK", "ui.text.unlockpassword2.message", "解鎖密碼："),

        new("en-US", "ui.text.unlockpasswordcontainsspecialcharact.invalid", "Unlock password contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.unlockpasswordcontainsspecialcharact.invalid", "解除パスワードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.unlockpasswordcontainsspecialcharact.invalid", "解锁密码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.unlockpasswordcontainsspecialcharact.invalid", "解鎖密碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.unlockpasswordemail.message", "Unlock password email"),
        new("ja-JP", "ui.text.unlockpasswordemail.message", "ロック解除パスワードのメール"),
        new("zh-CN", "ui.text.unlockpasswordemail.message", "解锁密码邮件"),
        new("zh-HK", "ui.text.unlockpasswordemail.message", "解鎖密碼郵件"),

        new("en-US", "ui.text.unlockpasswordemailfailedtobesent.fragment", "Unlock password email failed to be sent:"),
        new("ja-JP", "ui.text.unlockpasswordemailfailedtobesent.fragment", "ロック解除パスワード電子メールの送信に失敗しました:"),
        new("zh-CN", "ui.text.unlockpasswordemailfailedtobesent.fragment", " 解锁密码邮件发送失败："),
        new("zh-HK", "ui.text.unlockpasswordemailfailedtobesent.fragment", " 解鎖密碼郵件發送失敗："),

        new("en-US", "ui.text.unlockpasswordemailhasbeensentto.fragment", "Unlock password email has been sent to"),
        new("ja-JP", "ui.text.unlockpasswordemailhasbeensentto.fragment", "ロック解除パスワードのメールが送信されました"),
        new("zh-CN", "ui.text.unlockpasswordemailhasbeensentto.fragment", " 解锁密码邮件已发送到 "),
        new("zh-HK", "ui.text.unlockpasswordemailhasbeensentto.fragment", " 解鎖密碼郵件已發送到 "),

        new("en-US", "ui.text.unlockpasswordemailnotsent.fragment", "Unlock password email not sent:"),
        new("ja-JP", "ui.text.unlockpasswordemailnotsent.fragment", "ロック解除パスワードのメールが送信されませんでした:"),
        new("zh-CN", "ui.text.unlockpasswordemailnotsent.fragment", " 解锁密码邮件未发送："),
        new("zh-HK", "ui.text.unlockpasswordemailnotsent.fragment", " 解鎖密碼郵件未發送："),

        new("en-US", "ui.text.unlockpasswordnotification.message", "Unlock password notification"),
        new("ja-JP", "ui.text.unlockpasswordnotification.message", "ロック解除パスワードの通知"),
        new("zh-CN", "ui.text.unlockpasswordnotification.message", "解锁密码通知"),
        new("zh-HK", "ui.text.unlockpasswordnotification.message", "解鎖密碼通知"),

        new("en-US", "ui.text.unlockpasswordverificationfailed.error", "Unlock password verification failed"),
        new("ja-JP", "ui.text.unlockpasswordverificationfailed.error", "ロック解除パスワードの検証に失敗しました"),
        new("zh-CN", "ui.text.unlockpasswordverificationfailed.error", "校验解锁密码失败"),
        new("zh-HK", "ui.text.unlockpasswordverificationfailed.error", "校驗解鎖密碼失敗"),

        new("en-US", "ui.text.unlockusagetime.message", "Unlock usage time"),
        new("ja-JP", "ui.text.unlockusagetime.message", "ロック解除の使用時間"),
        new("zh-CN", "ui.text.unlockusagetime.message", "解锁使用时间"),
        new("zh-HK", "ui.text.unlockusagetime.message", "解鎖使用時間"),

        new("en-US", "ui.text.unselected.message", "Unselected"),
        new("ja-JP", "ui.text.unselected.message", "未選択"),
        new("zh-CN", "ui.text.unselected.message", "未选中"),
        new("zh-HK", "ui.text.unselected.message", "未選中"),

        new("en-US", "ui.text.updated.message", "Updated"),
        new("ja-JP", "ui.text.updated.message", "更新"),
        new("zh-CN", "ui.text.updated.message", "更新"),
        new("zh-HK", "ui.text.updated.message", "更新"),

        new("en-US", "ui.text.updatedat.label", "Updated at"),
        new("ja-JP", "ui.text.updatedat.label", "更新日時"),
        new("zh-CN", "ui.text.updatedat.label", "更新时间"),
        new("zh-HK", "ui.text.updatedat.label", "更新時間"),

        new("en-US", "ui.text.updatedby.label", "Updated by"),
        new("ja-JP", "ui.text.updatedby.label", "更新者"),
        new("zh-CN", "ui.text.updatedby.label", "更新人"),
        new("zh-HK", "ui.text.updatedby.label", "更新人"),

        new("en-US", "ui.text.updatedipaddr.label", "Updated IP"),
        new("ja-JP", "ui.text.updatedipaddr.label", "更新IP"),
        new("zh-CN", "ui.text.updatedipaddr.label", "更新 IP"),
        new("zh-HK", "ui.text.updatedipaddr.label", "更新 IP"),

        new("en-US", "ui.text.updatedatabasepassword.hint", "Re-encrypt and save the database password with the current Windows user"),
        new("ja-JP", "ui.text.updatedatabasepassword.hint", "現在の Windows ユーザーでデータベースパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updatedatabasepassword.hint", "用当前 Windows 用户重新加密并保存数据库密码"),
        new("zh-HK", "ui.text.updatedatabasepassword.hint", "用目前 Windows 用戶重新加密並儲存資料庫密碼"),

        new("en-US", "ui.text.updatedatabasepassword.label", "Update"),
        new("ja-JP", "ui.text.updatedatabasepassword.label", "更新"),
        new("zh-CN", "ui.text.updatedatabasepassword.label", "更新"),
        new("zh-HK", "ui.text.updatedatabasepassword.label", "更新"),

        new("en-US", "ui.text.updatedatabasepasswordfailed.error", "Failed to update the database password."),
        new("ja-JP", "ui.text.updatedatabasepasswordfailed.error", "データベースパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updatedatabasepasswordfailed.error", "更新数据库密码失败。"),
        new("zh-HK", "ui.text.updatedatabasepasswordfailed.error", "更新資料庫密碼失敗。"),

        new("en-US", "ui.text.updatemailpassword.hint", "Re-encrypt and save the mail password with the current Windows user"),
        new("ja-JP", "ui.text.updatemailpassword.hint", "現在の Windows ユーザーでメールパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updatemailpassword.hint", "用当前 Windows 用户重新加密并保存邮件密码"),
        new("zh-HK", "ui.text.updatemailpassword.hint", "用目前 Windows 用戶重新加密並儲存郵件密碼"),

        new("en-US", "ui.text.updatemailpassword.label", "Update"),
        new("ja-JP", "ui.text.updatemailpassword.label", "更新"),
        new("zh-CN", "ui.text.updatemailpassword.label", "更新"),
        new("zh-HK", "ui.text.updatemailpassword.label", "更新"),

        new("en-US", "ui.text.updatemailpasswordfailed.error", "Failed to update the mail password."),
        new("ja-JP", "ui.text.updatemailpasswordfailed.error", "メールパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updatemailpasswordfailed.error", "更新邮件密码失败。"),
        new("zh-HK", "ui.text.updatemailpasswordfailed.error", "更新郵件密碼失敗。"),

        new("en-US", "ui.text.updateip.message", "Update IP"),
        new("ja-JP", "ui.text.updateip.message", "IPの更新"),
        new("zh-CN", "ui.text.updateip.message", "更新IP"),
        new("zh-HK", "ui.text.updateip.message", "更新IP"),

        new("en-US", "ui.text.updater.message", "Updater"),
        new("ja-JP", "ui.text.updater.message", "更新者"),
        new("zh-CN", "ui.text.updater.message", "更新人"),
        new("zh-HK", "ui.text.updater.message", "更新人"),

        new("en-US", "ui.text.updatetime.message", "Update time"),
        new("ja-JP", "ui.text.updatetime.message", "更新時間"),
        new("zh-CN", "ui.text.updatetime.message", "更新时间"),
        new("zh-HK", "ui.text.updatetime.message", "更新時間"),

        new("en-US", "ui.text.upload.hint", "Choose a master data file and upload it"),
        new("ja-JP", "ui.text.upload.hint", "基本データファイルを選択してアップロード"),
        new("zh-CN", "ui.text.upload.hint", "选择基础数据文件并上传"),
        new("zh-HK", "ui.text.upload.hint", "選擇基礎資料檔案並上傳"),

        new("en-US", "ui.text.upload.label", "Upload"),
        new("ja-JP", "ui.text.upload.label", "アップロード"),
        new("zh-CN", "ui.text.upload.label", "上传"),
        new("zh-HK", "ui.text.upload.label", "上傳"),

        new("en-US", "ui.text.uploadcanceled.message", "Upload canceled."),
        new("ja-JP", "ui.text.uploadcanceled.message", "アップロードをキャンセルしました。"),
        new("zh-CN", "ui.text.uploadcanceled.message", "已取消上传。"),
        new("zh-HK", "ui.text.uploadcanceled.message", "已取消上傳。"),

        new("en-US", "ui.text.uploadfailed.error", "Upload failed"),
        new("ja-JP", "ui.text.uploadfailed.error", "アップロードに失敗しました"),
        new("zh-CN", "ui.text.uploadfailed.error", "上传失败"),
        new("zh-HK", "ui.text.uploadfailed.error", "上傳失敗"),

        new("en-US", "ui.text.uploadfailed2.error", "Upload failed:"),
        new("ja-JP", "ui.text.uploadfailed2.error", "アップロードに失敗しました："),
        new("zh-CN", "ui.text.uploadfailed2.error", "上传失败："),
        new("zh-HK", "ui.text.uploadfailed2.error", "上傳失敗："),

        new("en-US", "ui.text.uploadresults.message", "Upload results"),
        new("ja-JP", "ui.text.uploadresults.message", "アップロード結果"),
        new("zh-CN", "ui.text.uploadresults.message", "上传结果"),
        new("zh-HK", "ui.text.uploadresults.message", "上傳結果"),

        new("en-US", "ui.text.user.hint", "View system users"),
        new("ja-JP", "ui.text.user.hint", "システムユーザーを表示"),
        new("zh-CN", "ui.text.user.hint", "查看系统用户"),
        new("zh-HK", "ui.text.user.hint", "查看系統用戶"),

        new("en-US", "ui.text.user.title", "User"),
        new("ja-JP", "ui.text.user.title", "ユーザー"),
        new("zh-CN", "ui.text.user.title", "系统用户"),
        new("zh-HK", "ui.text.user.title", "系統用戶"),

        new("en-US", "ui.text.user2.label", "User"),
        new("ja-JP", "ui.text.user2.label", "ユーザー"),
        new("zh-CN", "ui.text.user2.label", "用户"),
        new("zh-HK", "ui.text.user2.label", "用戶"),

        new("en-US", "ui.text.useralreadyexists.message", "User already exists:"),
        new("ja-JP", "ui.text.useralreadyexists.message", "ユーザーは既に存在します："),
        new("zh-CN", "ui.text.useralreadyexists.message", "用户已存在："),
        new("zh-HK", "ui.text.useralreadyexists.message", "用戶已存在："),

        new("en-US", "ui.text.usercode.placeholder", "Please enter a user code"),
        new("ja-JP", "ui.text.usercode.placeholder", "ユーザーコードを入力してください"),
        new("zh-CN", "ui.text.usercode.placeholder", "请输入用户编码"),
        new("zh-HK", "ui.text.usercode.placeholder", "請輸入用戶編碼"),

        new("en-US", "ui.text.usercode.label", "User Code"),
        new("ja-JP", "ui.text.usercode.label", "ユーザーコード"),
        new("zh-CN", "ui.text.usercode.label", "用户编码"),
        new("zh-HK", "ui.text.usercode.label", "用戶編碼"),

        new("en-US", "ui.text.usercode.hint", "Enter the user code used to sign in"),
        new("ja-JP", "ui.text.usercode.hint", "ログインに使うユーザーコードを入力"),
        new("zh-CN", "ui.text.usercode.hint", "输入用于登录的用户编码"),
        new("zh-HK", "ui.text.usercode.hint", "輸入用於登入的用戶編碼"),

        new("en-US", "ui.text.usercancelslogin.message", "User cancels login."),
        new("ja-JP", "ui.text.usercancelslogin.message", "ユーザーがログインをキャンセルしました。"),
        new("zh-CN", "ui.text.usercancelslogin.message", "用户取消登录。"),
        new("zh-HK", "ui.text.usercancelslogin.message", "用戶取消登入。"),
        new("en-US", "ui.text.userdeactivated.message", "User deactivated:"),
        new("ja-JP", "ui.text.userdeactivated.message", "ユーザーは無効化されています："),
        new("zh-CN", "ui.text.userdeactivated.message", "用户已停用："),
        new("zh-HK", "ui.text.userdeactivated.message", "用戶已停用："),

        new("en-US", "ui.text.userdisplayname.message", "User display name"),
        new("ja-JP", "ui.text.userdisplayname.message", "ユーザーの表示名"),
        new("zh-CN", "ui.text.userdisplayname.message", "用户显示名称"),
        new("zh-HK", "ui.text.userdisplayname.message", "用戶顯示名稱"),

        new("en-US", "ui.text.userdoesnotexist.message", "User does not exist."),
        new("ja-JP", "ui.text.userdoesnotexist.message", "ユーザーが存在しません。"),
        new("zh-CN", "ui.text.userdoesnotexist.message", "用户不存在。"),
        new("zh-HK", "ui.text.userdoesnotexist.message", "用戶不存在。"),

        new("en-US", "ui.text.userdoesnotexist2.message", "User does not exist:"),
        new("ja-JP", "ui.text.userdoesnotexist2.message", "ユーザーが存在しません："),
        new("zh-CN", "ui.text.userdoesnotexist2.message", "用户不存在："),
        new("zh-HK", "ui.text.userdoesnotexist2.message", "用戶不存在："),

        new("en-US", "ui.text.userinformation.title", "User information"),
        new("ja-JP", "ui.text.userinformation.title", "ユーザー情報"),
        new("zh-CN", "ui.text.userinformation.title", "用户信息"),
        new("zh-HK", "ui.text.userinformation.title", "用戶資訊"),
        new("en-US", "ui.text.userinformationtable.message", "User information table"),
        new("ja-JP", "ui.text.userinformationtable.message", "ユーザー情報表"),
        new("zh-CN", "ui.text.userinformationtable.message", "系统用户表"),
        new("zh-HK", "ui.text.userinformationtable.message", "系統用戶表"),

        new("en-US", "ui.text.userloaded.message", "User loaded"),
        new("ja-JP", "ui.text.userloaded.message", "ユーザーが読み込まれました"),
        new("zh-CN", "ui.text.userloaded.message", "已加载用户 "),
        new("zh-HK", "ui.text.userloaded.message", "已載入用戶 "),

        new("en-US", "ui.text.nickname.label", "Nick Name"),
        new("ja-JP", "ui.text.nickname.label", "ニックネーム"),
        new("zh-CN", "ui.text.nickname.label", "昵称"),
        new("zh-HK", "ui.text.nickname.label", "暱稱"),

        new("en-US", "ui.text.nickname.hint", "Enter the nickname"),
        new("ja-JP", "ui.text.nickname.hint", "ニックネームを入力"),
        new("zh-CN", "ui.text.nickname.hint", "输入昵称"),
        new("zh-HK", "ui.text.nickname.hint", "輸入暱稱"),

        new("en-US", "ui.text.nickname.invalid", "Nick name format is invalid."),
        new("ja-JP", "ui.text.nickname.invalid", "ニックネームの形式が正しくありません。"),
        new("zh-CN", "ui.text.nickname.invalid", "昵称格式不正确。"),
        new("zh-HK", "ui.text.nickname.invalid", "暱稱格式不正確。"),

        new("en-US", "ui.text.nicknamecannotbeempty.required", "Nick name cannot be empty."),
        new("ja-JP", "ui.text.nicknamecannotbeempty.required", "ニックネームは空にできません。"),
        new("zh-CN", "ui.text.nicknamecannotbeempty.required", "昵称不能为空。"),
        new("zh-HK", "ui.text.nicknamecannotbeempty.required", "暱稱不能為空。"),

        new("en-US", "ui.text.nicknamecannotexceed.invalid", "Nick name cannot exceed 40 characters"),
        new("ja-JP", "ui.text.nicknamecannotexceed.invalid", "ニックネームは40文字を超えることはできません"),
        new("zh-CN", "ui.text.nicknamecannotexceed.invalid", "昵称长度不能超过40个字符"),
        new("zh-HK", "ui.text.nicknamecannotexceed.invalid", "暱稱長度不能超過40個字元"),

        new("en-US", "ui.text.nicknamecontainsspecialcharacters.invalid", "Nick name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.nicknamecontainsspecialcharacters.invalid", "ニックネームに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.nicknamecontainsspecialcharacters.invalid", "昵称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.nicknamecontainsspecialcharacters.invalid", "暱稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.email.label", "Email"),
        new("ja-JP", "ui.text.email.label", "メールアドレス"),
        new("zh-CN", "ui.text.email.label", "邮件地址"),
        new("zh-HK", "ui.text.email.label", "郵件地址"),

        new("en-US", "ui.text.email.hint", "Enter the email address"),
        new("ja-JP", "ui.text.email.hint", "メールアドレスを入力"),
        new("zh-CN", "ui.text.email.hint", "输入邮件地址"),
        new("zh-HK", "ui.text.email.hint", "輸入郵件地址"),

        new("en-US", "ui.text.email.invalid", "Email format is invalid."),
        new("ja-JP", "ui.text.email.invalid", "メールアドレスの形式が正しくありません。"),
        new("zh-CN", "ui.text.email.invalid", "邮件地址格式不正确。"),
        new("zh-HK", "ui.text.email.invalid", "郵件地址格式不正確。"),

        new("en-US", "ui.text.emailcannotbeempty.required", "Email cannot be empty."),
        new("ja-JP", "ui.text.emailcannotbeempty.required", "メールアドレスは空にできません。"),
        new("zh-CN", "ui.text.emailcannotbeempty.required", "邮件地址不能为空。"),
        new("zh-HK", "ui.text.emailcannotbeempty.required", "郵件地址不能為空。"),

        new("en-US", "ui.text.emailcontainsspecialcharacters.invalid", "Email contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.emailcontainsspecialcharacters.invalid", "メールアドレスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.emailcontainsspecialcharacters.invalid", "邮件地址包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.emailcontainsspecialcharacters.invalid", "郵件地址包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.usercode.invalid", "User code format is invalid."),
        new("ja-JP", "ui.text.usercode.invalid", "ユーザーコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.usercode.invalid", "用户编码格式不正确。"),
        new("zh-HK", "ui.text.usercode.invalid", "用戶編碼格式不正確。"),

        new("en-US", "ui.text.username.invalid", "User name format is invalid."),
        new("ja-JP", "ui.text.username.invalid", "ユーザー名の形式が正しくありません。"),
        new("zh-CN", "ui.text.username.invalid", "用户名称格式不正确。"),
        new("zh-HK", "ui.text.username.invalid", "用戶名稱格式不正確。"),
        new("en-US", "ui.text.username.label", "User Name"),
        new("ja-JP", "ui.text.username.label", "ユーザー名"),
        new("zh-CN", "ui.text.username.label", "用户名称"),
        new("zh-HK", "ui.text.username.label", "用戶名稱"),

        new("en-US", "ui.text.usernameandrolecodecannotbeempty.required", "User code and role code cannot be empty."),
        new("ja-JP", "ui.text.usernameandrolecodecannotbeempty.required", "ユーザーコードとロールコードは空にできません。"),
        new("zh-CN", "ui.text.usernameandrolecodecannotbeempty.required", "用户编码和角色编码不能为空。"),
        new("zh-HK", "ui.text.usernameandrolecodecannotbeempty.required", "用戶編碼和角色編碼不能為空。"),

        new("en-US", "ui.text.usernamecannotbeempty.required", "User code cannot be empty."),
        new("ja-JP", "ui.text.usernamecannotbeempty.required", "ユーザーコードは空にできません。"),
        new("zh-CN", "ui.text.usernamecannotbeempty.required", "用户编码不能为空。"),
        new("zh-HK", "ui.text.usernamecannotbeempty.required", "用戶編碼不能為空。"),

        new("en-US", "ui.text.usernamecontainsspecialcharactersple.invalid", "User code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usernamecontainsspecialcharactersple.invalid", "ユーザーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usernamecontainsspecialcharactersple.invalid", "用户编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usernamecontainsspecialcharactersple.invalid", "用戶編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.usernamedisplayname.placeholder", "User code / display name"),
        new("ja-JP", "ui.text.usernamedisplayname.placeholder", "ユーザーコード/表示名"),
        new("zh-CN", "ui.text.usernamedisplayname.placeholder", "用户编码 / 显示名称"),
        new("zh-HK", "ui.text.usernamedisplayname.placeholder", "用戶編碼 / 顯示名稱"),

        new("en-US", "ui.text.usernamerolecoderolename.placeholder", "User code/role code/role name"),
        new("ja-JP", "ui.text.usernamerolecoderolename.placeholder", "ユーザーコード/ロールコード/ロール名"),
        new("zh-CN", "ui.text.usernamerolecoderolename.placeholder", "用户编码 / 角色编码 / 角色名称"),
        new("zh-HK", "ui.text.usernamerolecoderolename.placeholder", "用戶編碼 / 角色編碼 / 角色名稱"),

        new("en-US", "ui.text.userrecords.fragment", " user records."),
        new("ja-JP", "ui.text.userrecords.fragment", " 件のユーザー。"),
        new("zh-CN", "ui.text.userrecords.fragment", " 条用户。"),
        new("zh-HK", "ui.text.userrecords.fragment", " 條用戶。"),

        new("en-US", "ui.text.userrecordsirreversible.fragment", " user records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrecordsirreversible.fragment", " 件のユーザーを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrecordsirreversible.fragment", " 条用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrecordsirreversible.fragment", " 條用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userrole.hint", "View user-role assignments"),
        new("ja-JP", "ui.text.userrole.hint", "ユーザーとロールの割当を表示"),
        new("zh-CN", "ui.text.userrole.hint", "查看用户角色分配"),
        new("zh-HK", "ui.text.userrole.hint", "查看用戶角色分配"),

        new("en-US", "ui.text.userrole.title", "User Roles"),
        new("ja-JP", "ui.text.userrole.title", "ユーザーロール"),
        new("zh-CN", "ui.text.userrole.title", "用户角色"),
        new("zh-HK", "ui.text.userrole.title", "用戶角色"),

        new("en-US", "ui.text.userroledeleted.message", "User Roles deleted:"),
        new("ja-JP", "ui.text.userroledeleted.message", "削除されたユーザーロール："),
        new("zh-CN", "ui.text.userroledeleted.message", "已删除角色用户："),
        new("zh-HK", "ui.text.userroledeleted.message", "已刪除角色用戶："),

        new("en-US", "ui.text.userroledoesnotexist.message", "User Roles does not exist."),
        new("ja-JP", "ui.text.userroledoesnotexist.message", "ユーザーロールが存在しません。"),
        new("zh-CN", "ui.text.userroledoesnotexist.message", "角色用户不存在。"),
        new("zh-HK", "ui.text.userroledoesnotexist.message", "角色用戶不存在。"),

        new("en-US", "ui.text.userrolerecords.fragment", " User Roles records."),
        new("ja-JP", "ui.text.userrolerecords.fragment", " 件のユーザーロール。"),
        new("zh-CN", "ui.text.userrolerecords.fragment", " 条角色用户。"),
        new("zh-HK", "ui.text.userrolerecords.fragment", " 條角色用戶。"),

        new("en-US", "ui.text.userrolerecordsirreversible.fragment", " User Roles records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrolerecordsirreversible.fragment", " 件のユーザーロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrolerecordsirreversible.fragment", " 条角色用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrolerecordsirreversible.fragment", " 條角色用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userroleselected.message", "User Roles selected:"),
        new("ja-JP", "ui.text.userroleselected.message", "選択済みのユーザーロール："),
        new("zh-CN", "ui.text.userroleselected.message", "已选用角色用户："),
        new("zh-HK", "ui.text.userroleselected.message", "已選用角色用戶："),

        new("en-US", "ui.text.userroletable.message", "User Roles table"),
        new("ja-JP", "ui.text.userroletable.message", "ユーザーロールテーブル"),
        new("zh-CN", "ui.text.userroletable.message", "角色用户表"),
        new("zh-HK", "ui.text.userroletable.message", "角色用戶表"),

        new("en-US", "ui.text.usertype.label", "User type"),
        new("ja-JP", "ui.text.usertype.label", "ユーザータイプ"),
        new("zh-CN", "ui.text.usertype.label", "用户类型"),
        new("zh-HK", "ui.text.usertype.label", "用戶類型"),

        new("en-US", "ui.text.usertypecontainsspecialcharactersple.invalid", "User type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usertypecontainsspecialcharactersple.invalid", "ユーザータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usertypecontainsspecialcharactersple.invalid", "用户类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usertypecontainsspecialcharactersple.invalid", "用戶類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.userverifiedsigninuser.message", "User verified Sign inUser"),
        new("ja-JP", "ui.text.userverifiedsigninuser.message", "ユーザー情報の検証が完了しました ログインユーザー"),
        new("zh-CN", "ui.text.userverifiedsigninuser.message", "用户信息验证完成 登录用户"),
        new("zh-HK", "ui.text.userverifiedsigninuser.message", "用戶資訊驗證完成 登入用戶"),

        new("en-US", "ui.text.userverified.success", "User verified"),
        new("ja-JP", "ui.text.userverified.success", "ユーザー情報の検証が完了しました"),
        new("zh-CN", "ui.text.userverified.success", "用户信息验证完成"),
        new("zh-HK", "ui.text.userverified.success", "用戶資訊驗證完成"),
        new("en-US", "ui.text.validuntil.message", "Valid until:"),
        new("ja-JP", "ui.text.validuntil.message", "有効期限："),
        new("zh-CN", "ui.text.validuntil.message", "有效期至："),
        new("zh-HK", "ui.text.validuntil.message", "有效期至："),

        new("en-US", "ui.text.validwithinminutes.fragment", ", valid within 5 minutes."),
        new("ja-JP", "ui.text.validwithinminutes.fragment", "、5分以内有効です。"),
        new("zh-CN", "ui.text.validwithinminutes.fragment", "，5 分钟内有效。"),
        new("zh-HK", "ui.text.validwithinminutes.fragment", "，5 分鐘內有效。"),

        new("en-US", "ui.text.version.message", "Version"),
        new("ja-JP", "ui.text.version.message", "バージョン"),
        new("zh-CN", "ui.text.version.message", "版本"),
        new("zh-HK", "ui.text.version.message", "版本"),

        new("en-US", "ui.text.versionversion.message", "Version {Version}"),
        new("ja-JP", "ui.text.versionversion.message", "バージョン {Version}"),
        new("zh-CN", "ui.text.versionversion.message", "版本 {Version}"),
        new("zh-HK", "ui.text.versionversion.message", "版本 {Version}"),
        new("en-US", "ui.text.videomemory.label", "Video memory"),
        new("ja-JP", "ui.text.videomemory.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.videomemory.label", "显存"),
        new("zh-HK", "ui.text.videomemory.label", "顯存"),

        new("en-US", "ui.text.videoprocessor.label", "Processor"),
        new("ja-JP", "ui.text.videoprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.videoprocessor.label", "处理器"),
        new("zh-HK", "ui.text.videoprocessor.label", "處理器"),

        new("en-US", "ui.text.viewdocumentation.menu", "Docs"),
        new("ja-JP", "ui.text.viewdocumentation.menu", "ドキュメント"),
        new("zh-CN", "ui.text.viewdocumentation.menu", "文档"),
        new("zh-HK", "ui.text.viewdocumentation.menu", "文件"),

        new("en-US", "ui.text.viewhelpdocumentation.hint", "Open the user manual"),
        new("ja-JP", "ui.text.viewhelpdocumentation.hint", "ユーザーマニュアルを開く"),
        new("zh-CN", "ui.text.viewhelpdocumentation.hint", "打开使用文档"),
        new("zh-HK", "ui.text.viewhelpdocumentation.hint", "開啟使用文件"),

        new("en-US", "ui.text.viewlicense.hint", "View the software license"),
        new("ja-JP", "ui.text.viewlicense.hint", "ソフトウェアライセンスを表示"),
        new("zh-CN", "ui.text.viewlicense.hint", "查看软件许可"),
        new("zh-HK", "ui.text.viewlicense.hint", "查看軟體許可"),

        new("en-US", "ui.text.viewlicense.menu", "License"),
        new("ja-JP", "ui.text.viewlicense.menu", "ライセンス"),
        new("zh-CN", "ui.text.viewlicense.menu", "许可"),
        new("zh-HK", "ui.text.viewlicense.menu", "許可"),

        new("en-US", "ui.text.volumelabel.label", "Volume label"),
        new("ja-JP", "ui.text.volumelabel.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.volumelabel.label", "卷标"),
        new("zh-HK", "ui.text.volumelabel.label", "卷標"),

        new("en-US", "ui.text.warehouse.hint", "View inbound scan records"),
        new("ja-JP", "ui.text.warehouse.hint", "入庫スキャン記録を表示"),
        new("zh-CN", "ui.text.warehouse.hint", "查看入库扫描记录"),
        new("zh-HK", "ui.text.warehouse.hint", "查看入庫掃描記錄"),

        new("en-US", "ui.text.warehouse.title", "Inbound"),
        new("ja-JP", "ui.text.warehouse.title", "入庫"),
        new("zh-CN", "ui.text.warehouse.title", "入库"),
        new("zh-HK", "ui.text.warehouse.title", "入庫"),

        new("en-US", "ui.text.warehouseprocessingcompleted.success", "Warehouse processing completed"),
        new("ja-JP", "ui.text.warehouseprocessingcompleted.success", "入庫処理完了"),
        new("zh-CN", "ui.text.warehouseprocessingcompleted.success", "入库处理完成"),
        new("zh-HK", "ui.text.warehouseprocessingcompleted.success", "入庫處理完成"),

        new("en-US", "ui.text.warehouseunlock.message", "Warehouse unlock"),
        new("ja-JP", "ui.text.warehouseunlock.message", "入庫のロック解除"),
        new("zh-CN", "ui.text.warehouseunlock.message", "入库解锁"),
        new("zh-HK", "ui.text.warehouseunlock.message", "入庫解鎖"),

        new("en-US", "ui.text.warehousing.hint", "Open inbound scan processing"),
        new("ja-JP", "ui.text.warehousing.hint", "入庫スキャン処理を開く"),
        new("zh-CN", "ui.text.warehousing.hint", "打开入库扫描处理"),
        new("zh-HK", "ui.text.warehousing.hint", "開啟入庫掃描處理"),

        new("en-US", "ui.text.warehousing.title", "Inbound processing"),
        new("ja-JP", "ui.text.warehousing.title", "入庫処理"),
        new("zh-CN", "ui.text.warehousing.title", "入库处理"),
        new("zh-HK", "ui.text.warehousing.title", "入庫處理"),

        new("en-US", "ui.text.warehousingexpansiondetailstable.message", "Warehousing expansion details table"),
        new("ja-JP", "ui.text.warehousingexpansiondetailstable.message", "入庫展開明細表"),
        new("zh-CN", "ui.text.warehousingexpansiondetailstable.message", "入库展开明细表"),
        new("zh-HK", "ui.text.warehousingexpansiondetailstable.message", "入庫展開明細表"),

        new("en-US", "ui.text.warehousingserialnumber.message", "Warehousing serial number"),
        new("ja-JP", "ui.text.warehousingserialnumber.message", "入庫番号"),
        new("zh-CN", "ui.text.warehousingserialnumber.message", "入库序号"),
        new("zh-HK", "ui.text.warehousingserialnumber.message", "入庫序號"),

        new("en-US", "ui.text.warehousingserialnumbercontainsspeci.invalid", "Warehousing serial number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.warehousingserialnumbercontainsspeci.invalid", "入庫番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.warehousingserialnumbercontainsspeci.invalid", "入库序号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.warehousingserialnumbercontainsspeci.invalid", "入庫序號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.welcome.label", "Welcome"),
        new("ja-JP", "ui.text.welcome.label", "ようこそ"),
        new("zh-CN", "ui.text.welcome.label", "欢迎"),
        new("zh-HK", "ui.text.welcome.label", "歡迎"),
        new("en-US", "ui.text.whethertogrant.confirm", "Granted"),
        new("ja-JP", "ui.text.whethertogrant.confirm", "付与済みかどうか"),
        new("zh-CN", "ui.text.whethertogrant.confirm", "是否授予"),
        new("zh-HK", "ui.text.whethertogrant.confirm", "是否授予"),

        new("en-US", "ui.text.wideningtablecolumnnotcompleted.error", "Widening {Table}.{Column} Not completed"),
        new("ja-JP", "ui.text.wideningtablecolumnnotcompleted.error", "{Table}.{Column}の幅広げが未完了"),
        new("zh-CN", "ui.text.wideningtablecolumnnotcompleted.error", "加宽 {Table}.{Column} 未完成"),
        new("zh-HK", "ui.text.wideningtablecolumnnotcompleted.error", "加寬 {Table}.{Column} 未完成"),

        new("en-US", "ui.text.widthandheightmustbepositive.message", "Width and height must be positive."),
        new("ja-JP", "ui.text.widthandheightmustbepositive.message", "幅と高さは正の値でなければなりません。"),
        new("zh-CN", "ui.text.widthandheightmustbepositive.message", "宽高必须为正。"),
        new("zh-HK", "ui.text.widthandheightmustbepositive.message", "寬高必須為正。"),

        new("en-US", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows currently logged in user (domain\\user), read-only"),
        new("ja-JP", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows の現在のログオンユーザー（ドメイン\\ユーザー）、読み取り専用"),
        new("zh-CN", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows 当前登录用户（域\\用户），只读"),
        new("zh-HK", "ui.text.windowscurrentlyloggedinuserdomainuserreadonly.hint", "Windows 目前登入用戶（域\\用戶），只讀"),
        new("en-US", "ui.text.workingmodemodename.message", "Working mode: {modeName}"),
        new("ja-JP", "ui.text.workingmodemodename.message", "動作モード: {modeName}"),
        new("zh-CN", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),
        new("zh-HK", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),

        new("en-US", "ui.text.writingtotaktwpfserialscanoperlogfailed.error", "Writing to Takt_Wpf_SerialScan_OperLog failed"),
        new("ja-JP", "ui.text.writingtotaktwpfserialscanoperlogfailed.error", "Takt_Wpf_SerialScan_OperLogへの書き込みに失敗しました"),
        new("zh-CN", "ui.text.writingtotaktwpfserialscanoperlogfailed.error", "写入 Takt_Wpf_SerialScan_OperLog 失败"),
        new("zh-HK", "ui.text.writingtotaktwpfserialscanoperlogfailed.error", "寫入 Takt_Wpf_SerialScan_OperLog 失敗"),

        new("en-US", "ui.text.wrongdirectionpleaseunlockcorrectcareerdirection.error", "Wrong shipping destination, please unlock. Correct shipping destination:'"),
        new("ja-JP", "ui.text.wrongdirectionpleaseunlockcorrectcareerdirection.error", "出荷先が間違っています。ロックを解除してください。正しい出荷先：'"),
        new("zh-CN", "ui.text.wrongdirectionpleaseunlockcorrectcareerdirection.error", "仕向错误，请解锁。正确仕向:'"),
        new("zh-HK", "ui.text.wrongdirectionpleaseunlockcorrectcareerdirection.error", "仕向錯誤，請解鎖。正確仕向:'"),

        new("en-US", "ui.text.xlsx.message", "Only xlsx files can be imported."),
        new("ja-JP", "ui.text.xlsx.message", "xlsx ファイルのみインポートできます。"),
        new("zh-CN", "ui.text.xlsx.message", "只支持导入 xlsx 文件。"),
        new("zh-HK", "ui.text.xlsx.message", "只支援匯入 xlsx 檔案。"),

        new("en-US", "ui.text.yes.label", "Yes"),
        new("ja-JP", "ui.text.yes.label", "はい"),
        new("zh-CN", "ui.text.yes.label", "是"),
        new("zh-HK", "ui.text.yes.label", "是"),

        new("en-US", "ui.text.yes.message", "Yes"),
        new("ja-JP", "ui.text.yes.message", "はい"),
        new("zh-CN", "ui.text.yes.message", "是"),
        new("zh-HK", "ui.text.yes.message", "是"),

        new("en-US", "ui.text.submit.label", "Submit"),
        new("ja-JP", "ui.text.submit.label", "提出"),
        new("zh-CN", "ui.text.submit.label", "提交"),
        new("zh-HK", "ui.text.submit.label", "提交"),
        new("en-US", "ui.text.send.label", "Send"),
        new("ja-JP", "ui.text.send.label", "送信"),
        new("zh-CN", "ui.text.send.label", "发送"),
        new("zh-HK", "ui.text.send.label", "發送"),
    ];

    /// <summary>
    /// 生成界面翻译种子。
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
            rows.Add(Row(item.CultureCode, item.Key, item.Value, sort++));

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
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktScanTranslation Row(string cultureCode, string transKey, string transValue, int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = "Ui",
            Description = "界面文案",
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条界面翻译种子。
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
internal readonly record struct TaktUiText(string CultureCode, string Key, string Value);
