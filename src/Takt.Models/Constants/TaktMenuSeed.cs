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
        Row(TaktPermCodes.MenuCodeHome, "主页", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuHome, 1, "ui.text.home.menu", "Home", 0),
        Row("DIR_SCAN_SETTINGS", "系统设置", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuSettings, 10, "ui.text.systemsettings.menu", "Settings", 0),
        Row("MENU_SCAN_PARAMS", "系统参数", TaktMenuTypes.Menu, "DIR_SCAN_SETTINGS", 2, TaktPermCodes.MenuParams, 11, "ui.text.systemparameters.menu", "Params", 0),
        Row("BTN_SCAN_PARAMS_TEST", "测试", TaktMenuTypes.Button, "MENU_SCAN_PARAMS", 3, TaktPermCodes.ActionSystemTest, 12, "ui.text.testdatabaseconnection.label", null, 1),
        Row("MENU_SCAN_PASSWORDS", "密码管理", TaktMenuTypes.Menu, "DIR_SCAN_SETTINGS", 2, TaktPermCodes.MenuPasswords, 13, "ui.text.passwordmanagement.menu", "Passwords", 0),
        Row("BTN_SCAN_PASSWORDS_DATABASE", "更新", TaktMenuTypes.Button, "MENU_SCAN_PASSWORDS", 3, TaktPermCodes.ActionPasswordsDatabase, 14, "ui.text.updatedatabasepassword.label", null, 1),
        Row("BTN_SCAN_PASSWORDS_MAIL", "更新", TaktMenuTypes.Button, "MENU_SCAN_PASSWORDS", 3, TaktPermCodes.ActionPasswordsMail, 15, "ui.text.updatedatabasepassword.label", null, 1),
        Row("MENU_SCAN_IN", "扫描入库", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuScanIn, 20, "ui.text.scanintowarehouse.menu", "ScanIn", 0),
        Row("BTN_SCAN_IN_SUBMIT", "提交", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInSubmit, 21, "ui.text.submit.label", null, 1),
        Row("BTN_SCAN_IN_UNLOCK", "解锁", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInUnlock, 22, "ui.text.unlock.label", null, 1),
        Row("BTN_SCAN_IN_SEND", "发送", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInSend, 23, "ui.text.send.label", null, 1),
        Row("BTN_SCAN_IN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IN", 2, TaktPermCodes.ActionScanInReload, 24, "ui.text.refresh.label", null, 1),
        Row("MENU_SCAN_OUT", "扫描出库", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuScanOut, 30, "ui.text.scanoutofwarehouse.menu", "ScanOut", 0),
        Row("BTN_SCAN_OUT_SUBMIT", "提交", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutSubmit, 31, "ui.text.submit.label", null, 1),
        Row("BTN_SCAN_OUT_UNLOCK", "解锁", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutUnlock, 32, "ui.text.unlock.label", null, 1),
        Row("BTN_SCAN_OUT_REFRESH", "刷新", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutRefresh, 33, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_OUT_SEND", "发送", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutSend, 34, "ui.text.send.label", null, 1),
        Row("BTN_SCAN_OUT_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_OUT", 2, TaktPermCodes.ActionScanOutReload, 35, "ui.text.refresh.label", null, 1),
        Row("DIR_SCAN_MASTER", "基础数据", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuMaster, 40, "ui.text.basicdata.menu", "Master", 0),
        Row("MENU_SCAN_MASTER_MATERIAL", "物料信息", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuMaterial, 41, "ui.text.materialinformation.title", "Material", 0),
        Row("BTN_SCAN_MASTER_MATERIAL_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialQuery, 42, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialReset, 43, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialReload, 44, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialCreate, 45, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialUpdate, 46, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialDelete, 47, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialImport, 48, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialExport, 49, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_UPLOAD", "上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialUpload, 50, "ui.text.upload.label", null, 1),
        Row("BTN_SCAN_MASTER_MATERIAL_DOWNLOAD", "下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MATERIAL", 3, TaktPermCodes.ActionMaterialDownload, 51, "ui.text.download.label", null, 1),
        Row("MENU_SCAN_MASTER_MODEL", "仕向信息", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuModel, 52, "ui.text.modelinformation.title", "Model", 0),
        Row("BTN_SCAN_MASTER_MODEL_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelQuery, 53, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelReset, 54, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelReload, 55, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelCreate, 56, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelUpdate, 57, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelDelete, 58, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelImport, 59, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelExport, 60, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_UPLOAD", "上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelUpload, 61, "ui.text.upload.label", null, 1),
        Row("BTN_SCAN_MASTER_MODEL_DOWNLOAD", "下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_MODEL", 3, TaktPermCodes.ActionModelDownload, 62, "ui.text.download.label", null, 1),
        Row("MENU_SCAN_MASTER_DEST", "运输方式", TaktMenuTypes.Menu, "DIR_SCAN_MASTER", 2, TaktPermCodes.MenuDest, 63, "ui.text.destinationinformation.title", "Dest", 0),
        Row("BTN_SCAN_MASTER_DEST_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestQuery, 64, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestReset, 65, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestReload, 66, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestCreate, 67, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestUpdate, 68, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestDelete, 69, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestImport, 70, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestExport, 71, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_UPLOAD", "上传", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestUpload, 72, "ui.text.upload.label", null, 1),
        Row("BTN_SCAN_MASTER_DEST_DOWNLOAD", "下载", TaktMenuTypes.Button, "MENU_SCAN_MASTER_DEST", 3, TaktPermCodes.ActionDestDownload, 73, "ui.text.download.label", null, 1),
        Row("DIR_SCAN_PROCESS", "序号处理", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuProcess, 80, "ui.text.serialnumberprocessing.menu", "Process", 0),
        Row("MENU_SCAN_PROCESS_IN", "入库处理", TaktMenuTypes.Menu, "DIR_SCAN_PROCESS", 2, TaktPermCodes.MenuProcessIn, 81, "ui.text.warehousing.title", "ProcessIn", 0),
        Row("BTN_SCAN_PROCESS_IN_RUN", "开始处理", TaktMenuTypes.Button, "MENU_SCAN_PROCESS_IN", 3, TaktPermCodes.ActionProcessIn, 82, "ui.text.startprocessing.label", null, 1),
        Row("MENU_SCAN_PROCESS_OUT", "出库处理", TaktMenuTypes.Menu, "DIR_SCAN_PROCESS", 2, TaktPermCodes.MenuProcessOut, 83, "ui.text.outboundprocessing.title", "ProcessOut", 0),
        Row("BTN_SCAN_PROCESS_OUT_RUN", "开始处理", TaktMenuTypes.Button, "MENU_SCAN_PROCESS_OUT", 3, TaktPermCodes.ActionProcessOut, 84, "ui.text.startprocessing.label", null, 1),
        Row("DIR_SCAN_REPORT", "报表查询", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuReport, 90, "ui.text.reportquery.menu", "Report", 0),
        Row("DIR_SCAN_REPORT_DAILY", "日报", TaktMenuTypes.Directory, "DIR_SCAN_REPORT", 2, TaktPermCodes.MenuReportDaily, 91, "ui.text.dailynewspaper.title", "ReportDaily", 0),
        Row("MENU_SCAN_REPORT_DAILY_IN", "入库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_DAILY", 3, TaktPermCodes.MenuReportDailyIn, 92, "ui.text.warehouse.title", "ReportDailyIn", 0),
        Row("BTN_SCAN_REPORT_DAILY_IN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInQuery, 93, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInReset, 94, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInReload, 95, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_IN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_IN", 4, TaktPermCodes.ActionReportDailyInExport, 96, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_REPORT_DAILY_OUT", "出库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_DAILY", 3, TaktPermCodes.MenuReportDailyOut, 97, "ui.text.outofwarehouse.title", "ReportDailyOut", 0),
        Row("BTN_SCAN_REPORT_DAILY_OUT_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutQuery, 98, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutReset, 99, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutReload, 100, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_REPORT_DAILY_OUT_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_DAILY_OUT", 4, TaktPermCodes.ActionReportDailyOutExport, 101, "ui.text.export.label", null, 1),
        Row("DIR_SCAN_REPORT_MONTHLY", "月报", TaktMenuTypes.Directory, "DIR_SCAN_REPORT", 2, TaktPermCodes.MenuReportMonthly, 102, "ui.text.monthlyreport.title", "ReportMonthly", 0),
        Row("MENU_SCAN_REPORT_MONTHLY_IN", "入库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_MONTHLY", 3, TaktPermCodes.MenuReportMonthlyIn, 103, "ui.text.warehouse.title", "ReportMonthlyIn", 0),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInQuery, 104, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInReset, 105, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInReload, 106, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_IN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_IN", 4, TaktPermCodes.ActionReportMonthlyInExport, 107, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_REPORT_MONTHLY_OUT", "出库", TaktMenuTypes.Menu, "DIR_SCAN_REPORT_MONTHLY", 3, TaktPermCodes.MenuReportMonthlyOut, 108, "ui.text.outofwarehouse.title", "ReportMonthlyOut", 0),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutQuery, 109, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutReset, 110, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutReload, 111, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_REPORT_MONTHLY_OUT_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_REPORT_MONTHLY_OUT", 4, TaktPermCodes.ActionReportMonthlyOutExport, 112, "ui.text.export.label", null, 1),
        Row(TaktPermCodes.MenuCodeIdentity, "身份认证", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuPerm, 120, "ui.text.permissionmanagement.menu", "Perm", 0),
        Row("MENU_SCAN_IDENTITY_USER", "系统用户", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUser, 121, "ui.text.user.title", "User", 0),
        Row("BTN_SCAN_IDENTITY_USER_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserQuery, 122, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserReset, 123, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserReload, 124, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserCreate, 125, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserUpdate, 126, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserDelete, 127, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserImport, 128, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USER_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USER", 3, TaktPermCodes.ActionUserExport, 129, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_IDENTITY_MENU", "系统菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuCatalog, 130, "ui.text.permission.title", "Menu", 0),
        Row("BTN_SCAN_IDENTITY_MENU_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuQuery, 131, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReset, 132, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReload, 133, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuCreate, 134, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuUpdate, 135, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuDelete, 136, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuImport, 137, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_IDENTITY_MENU_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuExport, 138, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_IDENTITY_ROLE", "系统角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRole, 139, "ui.text.role.title", "Role", 0),
        Row("BTN_SCAN_IDENTITY_ROLE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleQuery, 140, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReset, 141, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReload, 142, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleCreate, 143, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleUpdate, 144, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleDelete, 145, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleImport, 146, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleExport, 147, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_IDENTITY_USERROLE", "用户角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUserRole, 148, "ui.text.userrole.title", "UserRole", 0),
        Row("BTN_SCAN_IDENTITY_USERROLE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleQuery, 149, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReset, 150, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReload, 151, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleCreate, 152, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleUpdate, 153, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleDelete, 154, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleImport, 155, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleExport, 156, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_IDENTITY_USERROLE_ASSIGN", "分配", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleAssign, 157, "ui.text.allocate.label", null, 1),
        Row("MENU_SCAN_IDENTITY_ROLEMENU", "角色菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRoleMenu, 158, "ui.text.roleperms.title", "RoleMenu", 0),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuQuery, 159, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReset, 160, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReload, 161, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuCreate, 162, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuUpdate, 163, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuDelete, 164, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuImport, 165, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuExport, 166, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_IDENTITY_ROLEMENU_GRANT", "分配", TaktMenuTypes.Button, "MENU_SCAN_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuGrant, 167, "ui.text.allocate.label", null, 1),
        Row(TaktPermCodes.MenuCodeLocale, "本地化", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLocale, 170, "ui.text.cultureandtranslation.menu", "Culture", 0),
        Row("MENU_SCAN_CULTURE", "本地化语言", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuCulture, 171, "ui.text.culture.title", "Culture", 0),
        Row("BTN_SCAN_CULTURE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureReload, 172, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_CULTURE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureQuery, 173, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_CULTURE_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureReset, 174, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_CULTURE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureCreate, 175, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_CULTURE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureUpdate, 176, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_CULTURE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureDelete, 177, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_CULTURE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureImport, 178, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_CULTURE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_CULTURE", 3, TaktPermCodes.ActionCultureExport, 179, "ui.text.export.label", null, 1),
        Row("MENU_SCAN_TRANSLATION", "本地化翻译", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuTranslation, 180, "ui.text.translation.title", "Translation", 0),
        Row("BTN_SCAN_TRANSLATION_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationReload, 181, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationQuery, 182, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationReset, 183, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_CREATE", "新建", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationCreate, 184, "ui.text.new.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationUpdate, 185, "ui.text.edit.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationDelete, 186, "ui.text.delete.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationImport, 187, "ui.text.import.label", null, 1),
        Row("BTN_SCAN_TRANSLATION_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_TRANSLATION", 3, TaktPermCodes.ActionTranslationExport, 188, "ui.text.export.label", null, 1),
        Row("DIR_SCAN_LOG", "系统日志", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLog, 190, "ui.text.systemlog.menu", "Log", 0),
        Row("MENU_SCAN_LOG_LOGIN", "登录日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogLogin, 191, "ui.text.loginlog.title", "LoginLog", 0),
        Row("BTN_SCAN_LOG_LOGIN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginQuery, 192, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_LOG_LOGIN_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginReset, 193, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_LOG_LOGIN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginReload, 194, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_LOG_LOGIN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginExport, 195, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_LOG_LOGIN_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginDelete, 196, "ui.text.delete.label", null, 1),
        Row("MENU_SCAN_LOG_OPER", "操作日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogOper, 196, "ui.text.operlog.title", "OperLog", 0),
        Row("BTN_SCAN_LOG_OPER_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperQuery, 197, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_LOG_OPER_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperReset, 198, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_LOG_OPER_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperReload, 199, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_LOG_OPER_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperExport, 200, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_LOG_OPER_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_LOG_OPER", 3, TaktPermCodes.ActionLogOperDelete, 201, "ui.text.delete.label", null, 1),
        Row("MENU_SCAN_LOG_VERIFY", "验证日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogVerify, 201, "ui.text.verifylog.title", "VerifyLog", 0),
        Row("BTN_SCAN_LOG_VERIFY_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_VERIFY", 3, TaktPermCodes.ActionLogVerifyQuery, 202, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_LOG_VERIFY_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_VERIFY", 3, TaktPermCodes.ActionLogVerifyReset, 203, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_LOG_VERIFY_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_VERIFY", 3, TaktPermCodes.ActionLogVerifyReload, 204, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_LOG_VERIFY_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_VERIFY", 3, TaktPermCodes.ActionLogVerifyExport, 205, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_LOG_VERIFY_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_LOG_VERIFY", 3, TaktPermCodes.ActionLogVerifyDelete, 206, "ui.text.delete.label", null, 1),
        Row("MENU_SCAN_LOG_RUN", "执行日志", TaktMenuTypes.Menu, "DIR_SCAN_LOG", 2, TaktPermCodes.MenuLogRun, 206, "ui.text.runlog.title", "RunLog", 0),
        Row("BTN_SCAN_LOG_RUN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunQuery, 207, "ui.text.query2.label", null, 1),
        Row("BTN_SCAN_LOG_RUN_RESET", "重置", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunReset, 208, "ui.text.reset.label", null, 1),
        Row("BTN_SCAN_LOG_RUN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunReload, 209, "ui.text.refresh.label", null, 1),
        Row("BTN_SCAN_LOG_RUN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunExport, 210, "ui.text.export.label", null, 1),
        Row("BTN_SCAN_LOG_RUN_DELETE", "删除", TaktMenuTypes.Button, "MENU_SCAN_LOG_RUN", 3, TaktPermCodes.ActionLogRunDelete, 211, "ui.text.delete.label", null, 1),
        Row(TaktPermCodes.MenuCodeHelp, "系统帮助", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuHelp, 215, "ui.text.help.menu", "Help", 0),
        Row("MENU_SCAN_HELP_DOC", "文档", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpDoc, 211, "ui.text.viewdocumentation.menu", "HelpView", 0),
        Row("MENU_SCAN_HELP_LICENSE", "许可", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpLicense, 212, "ui.text.viewlicense.menu", "HelpLicense", 0),
        Row("MENU_SCAN_HELP_ABOUT", "关于序号扫描", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpAbout, 213, "ui.text.scanhelpabout.menu", "HelpAbout", 0),
        Row("MENU_SCAN_SYSTEM", "系统信息", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuSystem, 214, "ui.text.systeminformation.menu", "System", 0),
        Row("BTN_SCAN_SYSTEM_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SCAN_SYSTEM", 3, TaktPermCodes.ActionSystemReload, 220, "ui.text.refresh.label", null, 1)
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

        var path = item.MenuPath!;
        var parentCode = path[..path.LastIndexOf('/')];
        return idByCode[parentCode];
    }
}
