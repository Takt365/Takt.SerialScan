// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Constants
// 文件名称：TaktPermCodes.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialScan 权限编码与菜单编码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// SerialScan 权限编码。
/// </summary>
/// <remarks>
/// 权限标识全部小写，最少四段。
/// 目录：dir:scan:{业务}:list。
/// 菜单：menu:scan:{业务}:list。
/// 按钮：btn:scan:{业务}:{动作}。
/// 菜单编码：目录 DIR_，菜单 MENU_，按钮 BTN_。
/// </remarks>
public static class TaktPermCodes
{
    /// <summary>
    /// 种子超级用户用户编码。
    /// </summary>
    public const string UserAdmin = "admin";

    /// <summary>
    /// 种子普通用户编码 100313。
    /// </summary>
    public const string UserEndUser100313 = "100313";

    /// <summary>
    /// 种子普通用户编码 100315。
    /// </summary>
    public const string UserEndUser100315 = "100315";

    /// <summary>
    /// 种子终端用户。
    /// </summary>
    /// <remarks>
    /// 角色编码为 enduser，显示名称为终端用户。
    /// </remarks>
    public static readonly string[] EndUsers = [UserEndUser100313, UserEndUser100315];

    /// <summary>
    /// 种子来宾用户编码。
    /// </summary>
    /// <remarks>
    /// 角色编码为 guest，显示名称为来宾用户。
    /// </remarks>
    public const string UserGuest = "guest";

    /// <summary>
    /// 顶级菜单父 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单如主页、系统设置的 ParentId 统一为 1。
    /// </remarks>
    public const long RootParentId = 1;

    /// <summary>
    /// 业务领域。
    /// </summary>
    public const string Domain = "scan";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:scan:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:scan:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_SCAN_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_SCAN_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_SCAN_HOME";

    /// <summary>
    /// 主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:scan:home:list。
    /// </remarks>
    public const string MenuHome = "menu:scan:home:list";

    /// <summary>
    /// 系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:scan:settings:list。
    /// 页面内系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:scan:settings:list";

    /// <summary>
    /// 系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:scan:params:list。
    /// </remarks>
    public const string MenuParams = "menu:scan:params:list";

    /// <summary>
    /// 密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:scan:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:scan:passwords:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    /// <remarks>
    /// 值为 btn:scan:system:test。挂在系统参数菜单下。
    /// </remarks>
    public const string ActionSystemTest = "btn:scan:system:test";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:scan:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:scan:passwords:database";

    /// <summary>
    /// 更新邮件密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:scan:passwords:mail。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsMail = "btn:scan:passwords:mail";

    /// <summary>
    /// 系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:scan:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:scan:system:list";

    /// <summary>
    /// 系统日志。
    /// </summary>
    public const string MenuLog = "dir:scan:log:list";

    /// <summary>
    /// 登录日志菜单。
    /// </summary>
    /// <remarks>
    /// 权限码：menu:scan:loglogin:list。
    /// </remarks>
    public const string MenuLogLogin = "menu:scan:loglogin:list";

    /// <summary>
    /// 操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:scan:logoper:list";

    /// <summary>
    /// 验证日志。
    /// </summary>
    public const string MenuLogVerify = "menu:scan:logverify:list";

    /// <summary>
    /// 执行日志。
    /// </summary>
    public const string MenuLogRun = "menu:scan:logrun:list";

    /// <summary>
    /// 扫描入库。
    /// </summary>
    public const string MenuScanIn = "menu:scan:in:list";

    /// <summary>
    /// 扫描出库。
    /// </summary>
    public const string MenuScanOut = "menu:scan:out:list";

    /// <summary>
    /// 基础数据。
    /// </summary>
    /// <remarks>
    /// 值为 dir:scan:master:list。
    /// 页面内物料信息、仕向信息、运输方式使用对应菜单权限。
    /// </remarks>
    public const string MenuMaster = "dir:scan:master:list";

    /// <summary>
    /// 物料信息。
    /// </summary>
    public const string MenuMaterial = "menu:scan:material:list";

    /// <summary>
    /// 仕向信息。
    /// </summary>
    public const string MenuModel = "menu:scan:model:list";

    /// <summary>
    /// 运输方式。
    /// </summary>
    public const string MenuDest = "menu:scan:dest:list";

    /// <summary>
    /// 序号处理。
    /// </summary>
    /// <remarks>
    /// 值为 dir:scan:process:list。
    /// 页面内入库处理、出库处理使用对应菜单权限。
    /// </remarks>
    public const string MenuProcess = "dir:scan:process:list";

    /// <summary>
    /// 入库处理。
    /// </summary>
    public const string MenuProcessIn = "menu:scan:processin:list";

    /// <summary>
    /// 出库处理。
    /// </summary>
    public const string MenuProcessOut = "menu:scan:processout:list";

    /// <summary>
    /// 报表查询。
    /// </summary>
    /// <remarks>
    /// 值为 dir:scan:report:list。
    /// 页面内日报、月报及其入库、出库使用对应菜单权限。
    /// </remarks>
    public const string MenuReport = "dir:scan:report:list";

    /// <summary>
    /// 日报。
    /// </summary>
    public const string MenuReportDaily = "dir:scan:reportdaily:list";

    /// <summary>
    /// 日报入库。
    /// </summary>
    public const string MenuReportDailyIn = "menu:scan:reportdailyin:list";

    /// <summary>
    /// 日报出库。
    /// </summary>
    public const string MenuReportDailyOut = "menu:scan:reportdailyout:list";

    /// <summary>
    /// 月报。
    /// </summary>
    public const string MenuReportMonthly = "dir:scan:reportmonthly:list";

    /// <summary>
    /// 月报入库。
    /// </summary>
    public const string MenuReportMonthlyIn = "menu:scan:reportmonthlyin:list";

    /// <summary>
    /// 月报出库。
    /// </summary>
    public const string MenuReportMonthlyOut = "menu:scan:reportmonthlyout:list";

    /// <summary>
    /// 身份认证。
    /// </summary>
    public const string MenuPerm = "dir:scan:perm:list";

    /// <summary>
    /// 系统用户。
    /// </summary>
    public const string MenuUser = "menu:scan:user:list";

    /// <summary>
    /// 系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:scan:menu:list";

    /// <summary>
    /// 系统角色。
    /// </summary>
    public const string MenuRole = "menu:scan:role:list";

    /// <summary>
    /// 用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:scan:userrole:list";

    /// <summary>
    /// 角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:scan:rolemenu:list";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_SCAN_LOCALE";

    /// <summary>
    /// 本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:scan:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:scan:locale:list";

    /// <summary>
    /// 本地化语言。
    /// </summary>
    public const string MenuCulture = "menu:scan:culture:list";

    /// <summary>
    /// 本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:scan:translation:list";

    /// <summary>
    /// 系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:scan:help:list";

    /// <summary>
    /// 查看文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:scan:helpdoc:list";

    /// <summary>
    /// 查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:scan:helplicense:list";

    /// <summary>
    /// 关于序号扫描。
    /// </summary>
    public const string MenuHelpAbout = "menu:scan:helpabout:list";

    /// <summary>
    /// 入库扫描提交。
    /// </summary>
    public const string ActionScanInSubmit = "btn:scan:in:submit";

    /// <summary>
    /// 入库解锁。
    /// </summary>
    public const string ActionScanInUnlock = "btn:scan:in:unlock";

    /// <summary>
    /// 出库扫描提交。
    /// </summary>
    public const string ActionScanOutSubmit = "btn:scan:out:submit";

    /// <summary>
    /// 出库解锁。
    /// </summary>
    public const string ActionScanOutUnlock = "btn:scan:out:unlock";

    /// <summary>
    /// 出库刷新主数据。
    /// </summary>
    public const string ActionScanOutRefresh = "btn:scan:out:refresh";

    /// <summary>
    /// 物料信息查询。
    /// </summary>
    public const string ActionMaterialQuery = "btn:scan:material:query";

    /// <summary>
    /// 物料信息重置。
    /// </summary>
    public const string ActionMaterialReset = "btn:scan:material:reset";

    /// <summary>
    /// 物料信息刷新。
    /// </summary>
    public const string ActionMaterialReload = "btn:scan:material:reload";

    /// <summary>
    /// 物料信息新增。
    /// </summary>
    public const string ActionMaterialCreate = "btn:scan:material:create";

    /// <summary>
    /// 物料信息更新。
    /// </summary>
    public const string ActionMaterialUpdate = "btn:scan:material:update";

    /// <summary>
    /// 物料信息删除。
    /// </summary>
    public const string ActionMaterialDelete = "btn:scan:material:delete";

    /// <summary>
    /// 物料信息导入。
    /// </summary>
    public const string ActionMaterialImport = "btn:scan:material:import";

    /// <summary>
    /// 物料信息导出。
    /// </summary>
    public const string ActionMaterialExport = "btn:scan:material:export";

    /// <summary>
    /// 物料信息上传。
    /// </summary>
    public const string ActionMaterialUpload = "btn:scan:material:upload";

    /// <summary>
    /// 物料信息下载。
    /// </summary>
    public const string ActionMaterialDownload = "btn:scan:material:download";

    /// <summary>
    /// 仕向信息查询。
    /// </summary>
    public const string ActionModelQuery = "btn:scan:model:query";

    /// <summary>
    /// 仕向信息重置。
    /// </summary>
    public const string ActionModelReset = "btn:scan:model:reset";

    /// <summary>
    /// 仕向信息刷新。
    /// </summary>
    public const string ActionModelReload = "btn:scan:model:reload";

    /// <summary>
    /// 仕向信息新增。
    /// </summary>
    public const string ActionModelCreate = "btn:scan:model:create";

    /// <summary>
    /// 仕向信息更新。
    /// </summary>
    public const string ActionModelUpdate = "btn:scan:model:update";

    /// <summary>
    /// 仕向信息删除。
    /// </summary>
    public const string ActionModelDelete = "btn:scan:model:delete";

    /// <summary>
    /// 仕向信息导入。
    /// </summary>
    public const string ActionModelImport = "btn:scan:model:import";

    /// <summary>
    /// 仕向信息导出。
    /// </summary>
    public const string ActionModelExport = "btn:scan:model:export";

    /// <summary>
    /// 仕向信息上传。
    /// </summary>
    public const string ActionModelUpload = "btn:scan:model:upload";

    /// <summary>
    /// 仕向信息下载。
    /// </summary>
    public const string ActionModelDownload = "btn:scan:model:download";

    /// <summary>
    /// 运输方式查询。
    /// </summary>
    public const string ActionDestQuery = "btn:scan:dest:query";

    /// <summary>
    /// 运输方式重置。
    /// </summary>
    public const string ActionDestReset = "btn:scan:dest:reset";

    /// <summary>
    /// 运输方式刷新。
    /// </summary>
    public const string ActionDestReload = "btn:scan:dest:reload";

    /// <summary>
    /// 运输方式新增。
    /// </summary>
    public const string ActionDestCreate = "btn:scan:dest:create";

    /// <summary>
    /// 运输方式更新。
    /// </summary>
    public const string ActionDestUpdate = "btn:scan:dest:update";

    /// <summary>
    /// 运输方式删除。
    /// </summary>
    public const string ActionDestDelete = "btn:scan:dest:delete";

    /// <summary>
    /// 运输方式导入。
    /// </summary>
    public const string ActionDestImport = "btn:scan:dest:import";

    /// <summary>
    /// 运输方式导出。
    /// </summary>
    public const string ActionDestExport = "btn:scan:dest:export";

    /// <summary>
    /// 运输方式上传。
    /// </summary>
    public const string ActionDestUpload = "btn:scan:dest:upload";

    /// <summary>
    /// 运输方式下载。
    /// </summary>
    public const string ActionDestDownload = "btn:scan:dest:download";

    /// <summary>
    /// 入库处理执行。
    /// </summary>
    public const string ActionProcessIn = "btn:scan:processin:run";

    /// <summary>
    /// 出库处理执行。
    /// </summary>
    public const string ActionProcessOut = "btn:scan:processout:run";

    /// <summary>
    /// 日报入库查询。
    /// </summary>
    public const string ActionReportDailyInQuery = "btn:scan:reportdailyin:query";

    /// <summary>
    /// 日报入库重置。
    /// </summary>
    public const string ActionReportDailyInReset = "btn:scan:reportdailyin:reset";

    /// <summary>
    /// 日报入库刷新。
    /// </summary>
    public const string ActionReportDailyInReload = "btn:scan:reportdailyin:reload";

    /// <summary>
    /// 日报入库导出。
    /// </summary>
    public const string ActionReportDailyInExport = "btn:scan:reportdailyin:export";

    /// <summary>
    /// 日报出库查询。
    /// </summary>
    public const string ActionReportDailyOutQuery = "btn:scan:reportdailyout:query";

    /// <summary>
    /// 日报出库重置。
    /// </summary>
    public const string ActionReportDailyOutReset = "btn:scan:reportdailyout:reset";

    /// <summary>
    /// 日报出库刷新。
    /// </summary>
    public const string ActionReportDailyOutReload = "btn:scan:reportdailyout:reload";

    /// <summary>
    /// 日报出库导出。
    /// </summary>
    public const string ActionReportDailyOutExport = "btn:scan:reportdailyout:export";

    /// <summary>
    /// 月报入库查询。
    /// </summary>
    public const string ActionReportMonthlyInQuery = "btn:scan:reportmonthlyin:query";

    /// <summary>
    /// 月报入库重置。
    /// </summary>
    public const string ActionReportMonthlyInReset = "btn:scan:reportmonthlyin:reset";

    /// <summary>
    /// 月报入库刷新。
    /// </summary>
    public const string ActionReportMonthlyInReload = "btn:scan:reportmonthlyin:reload";

    /// <summary>
    /// 月报入库导出。
    /// </summary>
    public const string ActionReportMonthlyInExport = "btn:scan:reportmonthlyin:export";

    /// <summary>
    /// 月报出库查询。
    /// </summary>
    public const string ActionReportMonthlyOutQuery = "btn:scan:reportmonthlyout:query";

    /// <summary>
    /// 月报出库重置。
    /// </summary>
    public const string ActionReportMonthlyOutReset = "btn:scan:reportmonthlyout:reset";

    /// <summary>
    /// 月报出库刷新。
    /// </summary>
    public const string ActionReportMonthlyOutReload = "btn:scan:reportmonthlyout:reload";

    /// <summary>
    /// 月报出库导出。
    /// </summary>
    public const string ActionReportMonthlyOutExport = "btn:scan:reportmonthlyout:export";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:scan:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:scan:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:scan:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:scan:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:scan:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:scan:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:scan:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:scan:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:scan:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:scan:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:scan:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:scan:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:scan:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:scan:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:scan:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:scan:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:scan:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:scan:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:scan:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:scan:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:scan:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:scan:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:scan:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:scan:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:scan:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:scan:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:scan:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:scan:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:scan:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:scan:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:scan:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:scan:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:scan:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:scan:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:scan:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:scan:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:scan:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:scan:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:scan:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:scan:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:scan:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:scan:rolemenu:grant";


    /// <summary>
    /// 入库解锁密码邮件发送。
    /// </summary>
    public const string ActionScanInSend = "btn:scan:in:send";

    /// <summary>
    /// 出库解锁密码邮件发送。
    /// </summary>
    public const string ActionScanOutSend = "btn:scan:out:send";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionCultureQuery = "btn:scan:culture:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionCultureReload = "btn:scan:culture:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionCultureCreate = "btn:scan:culture:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionCultureUpdate = "btn:scan:culture:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionCultureDelete = "btn:scan:culture:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionCultureImport = "btn:scan:culture:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionCultureExport = "btn:scan:culture:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:scan:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:scan:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:scan:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:scan:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:scan:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:scan:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:scan:translation:export";

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:loglogin:query。
    /// </remarks>
    public const string ActionLogLoginQuery = "btn:scan:loglogin:query";

    /// <summary>
    /// 重置登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:loglogin:reset。
    /// </remarks>
    public const string ActionLogLoginReset = "btn:scan:loglogin:reset";

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:loglogin:reload。
    /// </remarks>
    public const string ActionLogLoginReload = "btn:scan:loglogin:reload";

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:loglogin:export。
    /// </remarks>
    public const string ActionLogLoginExport = "btn:scan:loglogin:export";

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:loglogin:delete。
    /// </remarks>
    public const string ActionLogLoginDelete = "btn:scan:loglogin:delete";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:scan:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:scan:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:scan:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:scan:logoper:export";

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:logoper:delete。
    /// </remarks>
    public const string ActionLogOperDelete = "btn:scan:logoper:delete";

    /// <summary>
    /// 验证日志查询。
    /// </summary>
    public const string ActionLogVerifyQuery = "btn:scan:logverify:query";

    /// <summary>
    /// 验证日志重置。
    /// </summary>
    public const string ActionLogVerifyReset = "btn:scan:logverify:reset";

    /// <summary>
    /// 验证日志刷新。
    /// </summary>
    public const string ActionLogVerifyReload = "btn:scan:logverify:reload";

    /// <summary>
    /// 验证日志导出。
    /// </summary>
    public const string ActionLogVerifyExport = "btn:scan:logverify:export";

    /// <summary>
    /// 删除验证日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:logverify:delete。
    /// </remarks>
    public const string ActionLogVerifyDelete = "btn:scan:logverify:delete";

    /// <summary>
    /// 执行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:scan:logrun:query";

    /// <summary>
    /// 执行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:scan:logrun:reset";

    /// <summary>
    /// 执行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:scan:logrun:reload";

    /// <summary>
    /// 执行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:scan:logrun:export";

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:scan:logrun:delete。
    /// </remarks>
    public const string ActionLogRunDelete = "btn:scan:logrun:delete";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionCultureReset = "btn:scan:culture:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:scan:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:scan:system:reload";

    /// <summary>
    /// 入库扫描记录刷新。
    /// </summary>
    public const string ActionScanInReload = "btn:scan:in:reload";

    /// <summary>
    /// 出库扫描记录刷新。
    /// </summary>
    public const string ActionScanOutReload = "btn:scan:out:reload";

    /// <summary>
    /// 菜单 Tag 对应权限编码。
    /// </summary>
    /// <param name="tag">
    /// 导航 Tag。
    /// </param>
    /// <returns>
    /// 权限编码；无对应菜单时为 null。
    /// </returns>
    public static string? MenuCodeForTag(string tag) => tag switch
    {
        "Home" => MenuHome,
        "Settings" => MenuSettings,
        "System" => MenuSystem,
        "Log" => MenuLog,
        "LoginLog" => MenuLogLogin,
        "OperLog" => MenuLogOper,
        "VerifyLog" => MenuLogVerify,
        "RunLog" => MenuLogRun,
        "ScanIn" => MenuScanIn,
        "ScanOut" => MenuScanOut,
        "Master" => MenuMaster,
        "Material" => MenuMaterial,
        "Model" => MenuModel,
        "Dest" => MenuDest,
        "Process" => MenuProcess,
        "ProcessIn" => MenuProcessIn,
        "ProcessOut" => MenuProcessOut,
        "Report" => MenuReport,
        "ReportDaily" => MenuReportDaily,
        "ReportDailyIn" => MenuReportDailyIn,
        "ReportDailyOut" => MenuReportDailyOut,
        "ReportMonthly" => MenuReportMonthly,
        "ReportMonthlyIn" => MenuReportMonthlyIn,
        "ReportMonthlyOut" => MenuReportMonthlyOut,
        "Perm" => MenuPerm,
        "User" => MenuUser,
        "Menu" => MenuCatalog,
        "Role" => MenuRole,
        "UserRole" => MenuUserRole,
        "RoleMenu" => MenuRoleMenu,
        "Culture" => MenuLocale,
        "Translation" => MenuTranslation,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "Params" => MenuParams,
        "Passwords" => MenuPasswords,
        _ => null
    };
}
