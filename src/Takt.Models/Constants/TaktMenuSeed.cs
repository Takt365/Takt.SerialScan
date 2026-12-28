// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Constants
// 文件名称：TaktMenuSeed.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：菜单信息初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// SerialScan 菜单信息初始化种子。
/// </summary>
/// <remarks>
/// MenuType 种子值：dir、menu、btn。
/// 顶级菜单 ParentId 为 1、MenuLevel 为 1：主页、系统设置、扫描入库、扫描出库、基础数据、序号处理、报表查询、身份认证、本地化、系统日志、系统帮助。
/// 基础数据下挂物料信息、仕向信息、运输方式。序号处理下挂入库处理、出库处理。报表查询下挂日报、月报，日报与月报再挂入库、出库。
/// 按钮行挂在所属菜单下，Permission 是该菜单需要的权限标识。
/// 菜单编码、翻译键、权限标识分别使用 DIR_/dir:、MENU_/menu:、BTN_/btn: 前缀。
/// </remarks>
public static class TaktMenuSeed
{
    /// <summary>
    /// 菜单信息种子。
    /// </summary>
    public static readonly TaktScanMenu[] Catalog =
    [
        Row(TaktPermCodes.MenuCodeHome, "主页", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuHome, 1, "entity.menu.scan_home", "Home", 0),
        Row("DIR_SCAN_SETTINGS", "系统设置", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuSettings, 10, "entity.dir.scan_settings", "Settings", 0),
        Row("MENU_SCAN_PARAMS", "系统参数", TaktMenuTypes.Menu, "DIR_SCAN_SETTINGS", 2, TaktPermCodes.MenuParams, 11, "entity.menu.scan_params", "Params", 0),
        Row("BTN_SCAN_PARAMS_TEST", "测试数据库连接", TaktMenuTypes.Button, "MENU_SCAN_PARAMS", 3, TaktPermCodes.ActionSystemTest, 12, "entity.btn.scan_params_test", null, 1),
        Row("MENU_SCAN_PASSWORDS", "密码管理", TaktMenuTypes.Menu, "DIR_SCAN_SETTINGS", 2, TaktPermCodes.MenuPasswords, 13, "entity.menu.scan_passwords", "Passwords", 0),
        Row("BTN_SCAN_PASSWORDS_DATABASE", "更新数据库密码", TaktMenuTypes.Button, "MENU_SCAN_PASSWORDS", 3, TaktPermCodes.ActionPasswordsDatabase, 14, "entity.btn.scan_passwords_database", null, 1),
        Row("BTN_SCAN_PASSWORDS_MAIL", "更新邮件密码", TaktMenuTypes.Button, "MENU_SCAN_PASSWORDS", 3, TaktPermCodes.ActionPasswordsMail, 15, "entity.btn.scan_passwords_mail", null, 1),
        Row("MENU_SCAN_IN", "扫描入库", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuScanIn, 20, "entity.menu.scan_in", "ScanIn", 0),
        Row("BTN_SCAN_IN_SUBMIT", "入库扫描提交", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInSubmit, 21, "entity.btn.scan_in_submit", null, 1),
        Row("BTN_SCAN_IN_UNLOCK", "入库解锁", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInUnlock, 22, "entity.btn.scan_in_unlock", null, 1),
        Row("BTN_SCAN_IN_SEND", "入库发送解锁邮件", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInSend, 23, "entity.btn.scan_in_send", null, 1),
        Row("BTN_SCAN_IN_RELOAD", "入库扫描记录刷新", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInReload, 24, "entity.btn.scan_in_reload", null, 1),
        Row("MENU_SCAN_OUT", "扫描出库", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuScanOut, 30, "entity.menu.scan_out", "ScanOut", 0),
        Row("BTN_SCAN_OUT_SUBMIT", "出库扫描提交", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutSubmit, 31, "entity.btn.scan_out_submit", null, 1),
        Row("BTN_SCAN_OUT_UNLOCK", "出库解锁", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutUnlock, 32, "entity.btn.scan_out_unlock", null, 1),
        Row("BTN_SCAN_OUT_REFRESH", "出库刷新主数据", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutRefresh, 33, "entity.btn.scan_out_refresh", null, 1),
        Row("BTN_SCAN_OUT_SEND", "出库发送解锁邮件", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutSend, 34, "entity.btn.scan_out_send", null, 1),
        Row("BTN_SCAN_OUT_RELOAD", "出库扫描记录刷新", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutReload, 35, "entity.btn.scan_out_reload", null, 1),
        Row("DIR_SCAN_MASTER", "基础数据", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuMaster, 40, "entity.dir.scan_master", "Master", 0),
        Row("MENU_SCAN_MASTER_MATERIAL", "物料信息", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuMaterial, 41, "entity.menu.scan_master_material", "Material", 0),
        Row("BTN_SCAN_MASTER_MATERIAL_QUERY", "物料信息查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialQuery, 42, "entity.btn.scan_master_material_query", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_RESET", "物料信息重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialReset, 43, "entity.btn.scan_master_material_reset", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_RELOAD", "物料信息刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialReload, 44, "entity.btn.scan_master_material_reload", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_CREATE", "物料信息新增", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialCreate, 45, "entity.btn.scan_master_material_create", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_UPDATE", "物料信息更新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialUpdate, 46, "entity.btn.scan_master_material_update", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_DELETE", "物料信息删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialDelete, 47, "entity.btn.scan_master_material_delete", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_IMPORT", "物料信息导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialImport, 48, "entity.btn.scan_master_material_import", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_EXPORT", "物料信息导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialExport, 49, "entity.btn.scan_master_material_export", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_UPLOAD", "物料信息上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialUpload, 50, "entity.btn.scan_master_material_upload", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_DOWNLOAD", "物料信息下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialDownload, 51, "entity.btn.scan_master_material_download", null, 1),
        Row("MENU_SCAN_MASTER_MODEL", "仕向信息", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuModel, 52, "entity.menu.scan_master_model", "Model", 0),
        Row("BTN_SCAN_MASTER_MODEL_QUERY", "仕向信息查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelQuery, 53, "entity.btn.scan_master_model_query", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_RESET", "仕向信息重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelReset, 54, "entity.btn.scan_master_model_reset", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_RELOAD", "仕向信息刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelReload, 55, "entity.btn.scan_master_model_reload", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_CREATE", "仕向信息新增", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelCreate, 56, "entity.btn.scan_master_model_create", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_UPDATE", "仕向信息更新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelUpdate, 57, "entity.btn.scan_master_model_update", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_DELETE", "仕向信息删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelDelete, 58, "entity.btn.scan_master_model_delete", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_IMPORT", "仕向信息导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelImport, 59, "entity.btn.scan_master_model_import", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_EXPORT", "仕向信息导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelExport, 60, "entity.btn.scan_master_model_export", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_UPLOAD", "仕向信息上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelUpload, 61, "entity.btn.scan_master_model_upload", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_DOWNLOAD", "仕向信息下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelDownload, 62, "entity.btn.scan_master_model_download", null, 1),
        Row("MENU_SCAN_MASTER_DEST", "运输方式", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuDest, 63, "entity.menu.scan_master_dest", "Dest", 0),
        Row("BTN_SCAN_MASTER_DEST_QUERY", "运输方式查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestQuery, 64, "entity.btn.scan_master_dest_query", null, 1),
        Row("BTN_SCAN_MASTER_DEST_RESET", "运输方式重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestReset, 65, "entity.btn.scan_master_dest_reset", null, 1),
        Row("BTN_SCAN_MASTER_DEST_RELOAD", "运输方式刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestReload, 66, "entity.btn.scan_master_dest_reload", null, 1),
        Row("BTN_SCAN_MASTER_DEST_CREATE", "运输方式新增", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestCreate, 67, "entity.btn.scan_master_dest_create", null, 1),
        Row("BTN_SCAN_MASTER_DEST_UPDATE", "运输方式更新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestUpdate, 68, "entity.btn.scan_master_dest_update", null, 1),
        Row("BTN_SCAN_MASTER_DEST_DELETE", "运输方式删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestDelete, 69, "entity.btn.scan_master_dest_delete", null, 1),
        Row("BTN_SCAN_MASTER_DEST_IMPORT", "运输方式导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestImport, 70, "entity.btn.scan_master_dest_import", null, 1),
        Row("BTN_SCAN_MASTER_DEST_EXPORT", "运输方式导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestExport, 71, "entity.btn.scan_master_dest_export", null, 1),
        Row("BTN_SCAN_MASTER_DEST_UPLOAD", "运输方式上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestUpload, 72, "entity.btn.scan_master_dest_upload", null, 1),
        Row("BTN_SCAN_MASTER_DEST_DOWNLOAD", "运输方式下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestDownload, 73, "entity.btn.scan_master_dest_download", null, 1),
        Row("DIR_SCAN_PROCESS", "序号处理", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuProcess, 80, "entity.dir.scan_process", "Process", 0),
        Row("MENU_SCAN_PROCESS_IN", "入库处理", TaktMenuTypes.Menu, "DIR_SCAN_PROCESS", 2, TaktPermCodes.MenuProcessIn, 81, "entity.menu.scan_process_in", "ProcessIn", 0),
        Row("BTN_SCAN_PROCESS_IN_RUN", "入库处理执行", TaktMenuTypes.Button, "MENU_SCAN_PROCESS_IN", 3, TaktPermCodes.ActionProcessIn, 82, "entity.btn.scan_process_in_run", null, 1),
        Row("MENU_SCAN_PROCESS_OUT", "出库处理", TaktMenuTypes.Menu, "DIR_SCAN_PROCESS", 2, TaktPermCodes.MenuProcessOut, 83, "entity.menu.scan_process_out", "ProcessOut", 0),
        Row("BTN_SCAN_PROCESS_OUT_RUN", "出库处理执行", TaktMenuTypes.Button, "MENU_SCAN_PROCESS_OUT", 3, TaktPermCodes.ActionProcessOut, 84, "entity.btn.scan_process_out_run", null, 1),
        Row("DIR_SCAN_REPORT", "报表查询", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuReport, 90, "entity.dir.scan_report", "Report", 0),
        Row("DIR_SCAN_REPORT_DAILY", "日报", TaktMenuTypes.Directory, "DIR_SCAN_REPORT", 2, TaktPermCodes.MenuReportDaily, 91, "entity.dir.scan_report_daily", "ReportDaily", 0),
        Row("MENU_SCAN_REPORT_DAILY_IN", "入库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_DAILY", 3, TaktPermCodes.MenuReportDailyIn, 92, "entity.menu.scan_report_daily_in", "ReportDailyIn", 0),
        Row("BTN_SCAN_REPORT_DAILY_IN_QUERY", "日报入库查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInQuery, 93, "entity.btn.scan_report_daily_in_query", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_RESET", "日报入库重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInReset, 94, "entity.btn.scan_report_daily_in_reset", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_RELOAD", "日报入库刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInReload, 95, "entity.btn.scan_report_daily_in_reload", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_EXPORT", "日报入库导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInExport, 96, "entity.btn.scan_report_daily_in_export", null, 1),
        Row("MENU_SCAN_REPORT_DAILY_OUT", "出库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_DAILY", 3, TaktPermCodes.MenuReportDailyOut, 97, "entity.menu.scan_report_daily_out", "ReportDailyOut", 0),
        Row("BTN_SCAN_REPORT_DAILY_OUT_QUERY", "日报出库查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutQuery, 98, "entity.btn.scan_report_daily_out_query", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_RESET", "日报出库重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutReset, 99, "entity.btn.scan_report_daily_out_reset", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_RELOAD", "日报出库刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutReload, 100, "entity.btn.scan_report_daily_out_reload", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_EXPORT", "日报出库导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutExport, 101, "entity.btn.scan_report_daily_out_export", null, 1),
        Row("DIR_SCAN_REPORT_MONTHLY", "月报", TaktMenuTypes.Directory, "DIR_SCAN_REPORT", 2, TaktPermCodes.MenuReportMonthly, 102, "entity.dir.scan_report_monthly", "ReportMonthly", 0),
        Row("MENU_SCAN_REPORT_MONTHLY_IN", "入库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_MONTHLY", 3, TaktPermCodes.MenuReportMonthlyIn, 103, "entity.menu.scan_report_monthly_in", "ReportMonthlyIn", 0),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_QUERY", "月报入库查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInQuery, 104, "entity.btn.scan_report_monthly_in_query", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_RESET", "月报入库重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInReset, 105, "entity.btn.scan_report_monthly_in_reset", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_RELOAD", "月报入库刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInReload, 106, "entity.btn.scan_report_monthly_in_reload", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_EXPORT", "月报入库导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInExport, 107, "entity.btn.scan_report_monthly_in_export", null, 1),
        Row("MENU_SCAN_REPORT_MONTHLY_OUT", "出库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_MONTHLY", 3, TaktPermCodes.MenuReportMonthlyOut, 108, "entity.menu.scan_report_monthly_out", "ReportMonthlyOut", 0),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_QUERY", "月报出库查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutQuery, 109, "entity.btn.scan_report_monthly_out_query", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_RESET", "月报出库重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutReset, 110, "entity.btn.scan_report_monthly_out_reset", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_RELOAD", "月报出库刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutReload, 111, "entity.btn.scan_report_monthly_out_reload", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_EXPORT", "月报出库导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutExport, 112, "entity.btn.scan_report_monthly_out_export", null, 1),
        Row(TaktPermCodes.MenuCodeIdentity, "身份认证", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuPerm, 120, "entity.dir.scan_perm", "Perm", 0),
        Row("MENU_SCAN_IDENTITY_USER", "系统用户", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUser, 121, "entity.menu.scan_user", "User", 0),
        Row("BTN_SCAN_IDENTITY_USER_QUERY", "系统用户查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserQuery, 122, "entity.btn.scan_user_query", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_RESET", "系统用户重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserReset, 123, "entity.btn.scan_user_reset", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_RELOAD", "系统用户刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserReload, 124, "entity.btn.scan_user_reload", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_CREATE", "系统用户新增", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserCreate, 125, "entity.btn.scan_user_create", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_UPDATE", "系统用户更新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserUpdate, 126, "entity.btn.scan_user_update", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_DELETE", "系统用户删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserDelete, 127, "entity.btn.scan_user_delete", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_IMPORT", "系统用户导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserImport, 128, "entity.btn.scan_user_import", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_EXPORT", "系统用户导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserExport, 129, "entity.btn.scan_user_export", null, 1),
        Row("MENU_SCAN_IDENTITY_MENU", "系统菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuCatalog, 130, "entity.menu.scan_menu", "Menu", 0),
        Row("BTN_SCAN_IDENTITY_MENU_QUERY", "系统菜单查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuQuery, 131, "entity.btn.scan_menu_query", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_RESET", "系统菜单重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReset, 132, "entity.btn.scan_menu_reset", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_RELOAD", "系统菜单刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReload, 133, "entity.btn.scan_menu_reload", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_CREATE", "系统菜单新增", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuCreate, 134, "entity.btn.scan_menu_create", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_UPDATE", "系统菜单更新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuUpdate, 135, "entity.btn.scan_menu_update", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_DELETE", "系统菜单删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuDelete, 136, "entity.btn.scan_menu_delete", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_IMPORT", "系统菜单导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuImport, 137, "entity.btn.scan_menu_import", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_EXPORT", "系统菜单导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuExport, 138, "entity.btn.scan_menu_export", null, 1),
        Row("MENU_SCAN_IDENTITY_ROLE", "系统角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRole, 139, "entity.menu.scan_role", "Role", 0),
        Row("BTN_SCAN_IDENTITY_ROLE_QUERY", "系统角色查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleQuery, 140, "entity.btn.scan_role_query", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_RESET", "系统角色重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReset, 141, "entity.btn.scan_role_reset", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_RELOAD", "系统角色刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReload, 142, "entity.btn.scan_role_reload", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_CREATE", "系统角色新增", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleCreate, 143, "entity.btn.scan_role_create", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_UPDATE", "系统角色更新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleUpdate, 144, "entity.btn.scan_role_update", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_DELETE", "系统角色删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleDelete, 145, "entity.btn.scan_role_delete", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_IMPORT", "系统角色导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleImport, 146, "entity.btn.scan_role_import", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_EXPORT", "系统角色导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleExport, 147, "entity.btn.scan_role_export", null, 1),
        Row("MENU_SCAN_IDENTITY_USERROLE", "用户角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUserRole, 148, "entity.menu.scan_userrole", "UserRole", 0),
        Row("BTN_SCAN_IDENTITY_USERROLE_QUERY", "用户角色查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleQuery, 149, "entity.btn.scan_userrole_query", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_RESET", "用户角色重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReset, 150, "entity.btn.scan_userrole_reset", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_RELOAD", "用户角色刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReload, 151, "entity.btn.scan_userrole_reload", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_CREATE", "用户角色新增", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleCreate, 152, "entity.btn.scan_userrole_create", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_UPDATE", "用户角色更新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleUpdate, 153, "entity.btn.scan_userrole_update", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_DELETE", "用户角色删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleDelete, 154, "entity.btn.scan_userrole_delete", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_IMPORT", "用户角色导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleImport, 155, "entity.btn.scan_userrole_import", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_EXPORT", "用户角色导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleExport, 156, "entity.btn.scan_userrole_export", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_ASSIGN", "用户角色分配", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleAssign, 157, "entity.btn.scan_userrole_assign", null, 1),
        Row("MENU_SCAN_IDENTITY_ROLEMENU", "角色菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRoleMenu, 158, "entity.menu.scan_rolemenu", "RoleMenu", 0),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_QUERY", "角色菜单查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuQuery, 159, "entity.btn.scan_rolemenu_query", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_RESET", "角色菜单重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReset, 160, "entity.btn.scan_rolemenu_reset", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_RELOAD", "角色菜单刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReload, 161, "entity.btn.scan_rolemenu_reload", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_CREATE", "角色菜单新增", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuCreate, 162, "entity.btn.scan_rolemenu_create", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_UPDATE", "角色菜单更新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuUpdate, 163, "entity.btn.scan_rolemenu_update", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_DELETE", "角色菜单删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuDelete, 164, "entity.btn.scan_rolemenu_delete", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_IMPORT", "角色菜单导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuImport, 165, "entity.btn.scan_rolemenu_import", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_EXPORT", "角色菜单导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuExport, 166, "entity.btn.scan_rolemenu_export", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_GRANT", "角色菜单授权", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuGrant, 167, "entity.btn.scan_rolemenu_grant", null, 1),
        Row(TaktPermCodes.MenuCodeLocale, "本地化", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLocale, 170, "entity.dir.scan_locale", "Language", 0),
        Row("MENU_SCAN_LANGUAGE", "本地化语言", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuLanguage, 171, "entity.menu.scan_language", "Language", 0),
        Row("BTN_SCAN_LANGUAGE_RELOAD", "本地化语言刷新", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageReload, 172, "entity.btn.scan_language_reload", null, 1),
        Row("BTN_SCAN_LANGUAGE_QUERY", "本地化语言查询", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageQuery, 173, "entity.btn.scan_language_query", null, 1),
        Row("BTN_SCAN_LANGUAGE_RESET", "本地化语言重置", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageReset, 174, "entity.btn.scan_language_reset", null, 1),
        Row("BTN_SCAN_LANGUAGE_CREATE", "本地化语言新增", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageCreate, 175, "entity.btn.scan_language_create", null, 1),
        Row("BTN_SCAN_LANGUAGE_UPDATE", "本地化语言更新", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageUpdate, 176, "entity.btn.scan_language_update", null, 1),
        Row("BTN_SCAN_LANGUAGE_DELETE", "本地化语言删除", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageDelete, 177, "entity.btn.scan_language_delete", null, 1),
        Row("BTN_SCAN_LANGUAGE_IMPORT", "本地化语言导入", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageImport, 178, "entity.btn.scan_language_import", null, 1),
        Row("BTN_SCAN_LANGUAGE_EXPORT", "本地化语言导出", TaktMenuTypes.Button, "MENU_SCAN_LANGUAGE", 3, TaktPermCodes.ActionLanguageExport, 179, "entity.btn.scan_language_export", null, 1),
        Row("MENU_SCAN_TRANSLATION", "本地化翻译", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuTranslation, 180, "entity.menu.scan_translation", "Translation", 0),
        Row("BTN_SCAN_TRANSLATION_RELOAD", "本地化翻译刷新", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationReload, 181, "entity.btn.scan_translation_reload", null, 1),
        Row("BTN_SCAN_TRANSLATION_QUERY", "本地化翻译查询", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationQuery, 182, "entity.btn.scan_translation_query", null, 1),
        Row("BTN_SCAN_TRANSLATION_RESET", "本地化翻译重置", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationReset, 183, "entity.btn.scan_translation_reset", null, 1),
        Row("BTN_SCAN_TRANSLATION_CREATE", "本地化翻译新增", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationCreate, 184, "entity.btn.scan_translation_create", null, 1),
        Row("BTN_SCAN_TRANSLATION_UPDATE", "本地化翻译更新", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationUpdate, 185, "entity.btn.scan_translation_update", null, 1),
        Row("BTN_SCAN_TRANSLATION_DELETE", "本地化翻译删除", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationDelete, 186, "entity.btn.scan_translation_delete", null, 1),
        Row("BTN_SCAN_TRANSLATION_IMPORT", "本地化翻译导入", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationImport, 187, "entity.btn.scan_translation_import", null, 1),
        Row("BTN_SCAN_TRANSLATION_EXPORT", "本地化翻译导出", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationExport, 188, "entity.btn.scan_translation_export", null, 1),
        Row("DIR_SCAN_LOG", "系统日志", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLog, 190, "entity.dir.scan_log", "Log", 0),
        Row("MENU_SCAN_LOG_OPER", "操作日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogOper, 191, "entity.menu.scan_log_oper", "OperLog", 0),
        Row("BTN_SCAN_LOG_OPER_QUERY", "操作日志查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperQuery, 192, "entity.btn.scan_log_oper_query", null, 1),
        Row("BTN_SCAN_LOG_OPER_RESET", "操作日志重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperReset, 193, "entity.btn.scan_log_oper_reset", null, 1),
        Row("BTN_SCAN_LOG_OPER_RELOAD", "操作日志刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperReload, 194, "entity.btn.scan_log_oper_reload", null, 1),
        Row("BTN_SCAN_LOG_OPER_EXPORT", "操作日志导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperExport, 195, "entity.btn.scan_log_oper_export", null, 1),
        Row("MENU_SCAN_LOG_PROCESS", "处理日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogProcess, 196, "entity.menu.scan_log_process", "ProcessLog", 0),
        Row("BTN_SCAN_LOG_PROCESS_QUERY", "处理日志查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessQuery, 197, "entity.btn.scan_log_process_query", null, 1),
        Row("BTN_SCAN_LOG_PROCESS_RESET", "处理日志重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessReset, 198, "entity.btn.scan_log_process_reset", null, 1),
        Row("BTN_SCAN_LOG_PROCESS_RELOAD", "处理日志刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessReload, 199, "entity.btn.scan_log_process_reload", null, 1),
        Row("BTN_SCAN_LOG_PROCESS_EXPORT", "处理日志导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessExport, 200, "entity.btn.scan_log_process_export", null, 1),
        Row("MENU_SCAN_LOG_RUN", "运行日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogRun, 201, "entity.menu.scan_log_run", "RuntimeLog", 0),
        Row("BTN_SCAN_LOG_RUN_QUERY", "运行日志查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunQuery, 202, "entity.btn.scan_log_run_query", null, 1),
        Row("BTN_SCAN_LOG_RUN_RESET", "运行日志重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunReset, 203, "entity.btn.scan_log_run_reset", null, 1),
        Row("BTN_SCAN_LOG_RUN_RELOAD", "运行日志刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunReload, 204, "entity.btn.scan_log_run_reload", null, 1),
        Row("BTN_SCAN_LOG_RUN_EXPORT", "运行日志导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunExport, 205, "entity.btn.scan_log_run_export", null, 1),
        Row(TaktPermCodes.MenuCodeHelp, "系统帮助", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuHelp, 210, "entity.dir.scan_help", "Help", 0),
        Row("MENU_SCAN_HELP_DOC", "查看文档", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpDoc, 211, "entity.menu.scan_help_doc", "HelpView", 0),
        Row("MENU_SCAN_HELP_LICENSE", "查看许可", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpLicense, 212, "entity.menu.scan_help_license", "HelpLicense", 0),
        Row("MENU_SCAN_HELP_ABOUT", "关于序号扫描", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpAbout, 213, "entity.menu.scan_help_about", "HelpAbout", 0),
        Row("MENU_SCAN_SYSTEM", "系统信息", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuSystem, 214, "entity.menu.scan_system", "System", 0),
        Row("BTN_SCAN_SYSTEM_RELOAD", "系统信息刷新", TaktMenuTypes.Button, "MENU_SCAN_SYSTEM", 3, TaktPermCodes.ActionSystemReload, 215, "entity.btn.scan_system_reload", null, 1)
    ];

    /// <summary>
    /// 构造一条菜单种子。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="menuName">
    /// 菜单名称。
    /// </param>
    /// <param name="menuType">
    /// 菜单类型编码。
    /// </param>
    /// <param name="parentCode">
    /// 父菜单编码，仅用于拼 MenuPath。顶级菜单为空，ParentId 写 1。
    /// </param>
    /// <param name="menuLevel">
    /// 菜单层级。
    /// </param>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <param name="i18nKey">
    /// 多语言键。
    /// </param>
    /// <param name="routePath">
    /// 路由路径。
    /// </param>
    /// <param name="isLeaf">
    /// 1=叶子，0=非叶子。
    /// </param>
    /// <param name="isVisible">
    /// 1=可见，0=隐藏。
    /// </param>
    /// <returns>
    /// 菜单种子行。
    /// </returns>
    private static TaktScanMenu Row(
        string menuCode,
        string menuName,
        string menuType,
        string? parentCode,
        int menuLevel,
        string permission,
        int sortOrder,
        string i18nKey,
        string? routePath,
        int isLeaf,
        int isVisible = 1) => new()
    {
        MenuCode = menuCode,
        MenuName = menuName,
        I18nKey = i18nKey,
        ParentId = TaktPermCodes.RootParentId,
        MenuLevel = menuLevel,
        MenuPath = parentCode is null ? menuCode : parentCode + "/" + menuCode,
        IsLeaf = isLeaf,
        MenuType = menuType,
        Permission = permission,
        RoutePath = routePath,
        IsVisible = isVisible,
        IsBuiltin = 1,
        SortOrder = sortOrder,
        IsEnabled = 1
    };

    /// <summary>
    /// 按种子层级与已写入行解析父菜单 Id。
    /// </summary>
    /// <param name="item">
    /// 菜单种子行。
    /// </param>
    /// <param name="idByCode">
    /// 菜单编码到主键 Id。
    /// </param>
    /// <returns>
    /// 父菜单 Id。顶级菜单为 1。
    /// </returns>
    public static long ResolveParentId(TaktScanMenu item, IReadOnlyDictionary<string, long> idByCode)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(idByCode);
        if (item.MenuLevel <= 1)
            return TaktPermCodes.RootParentId;

        var path = item.MenuPath ?? string.Empty;
        var slash = path.LastIndexOf('/');
        if (slash <= 0)
            return TaktPermCodes.RootParentId;

        var parentCode = path[..slash];
        return idByCode.TryGetValue(parentCode, out var parentId) && parentId > 0
            ? parentId
            : TaktPermCodes.RootParentId;
    }
}
