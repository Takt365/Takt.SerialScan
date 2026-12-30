// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktMainWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Diagnostics;
using Newtonsoft.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Scan.Services;
using Takt.Scan.ViewModels;
using Takt.Scan.Composition;
using Takt.Scan.Controls;
using Takt.Scan.Localization;

namespace Takt.Scan.Views;

/// <summary>
/// 主窗口。
/// </summary>
public sealed partial class TaktMainWindow : Window
{
    /// <summary>
    /// 导航栏展开宽度。
    /// </summary>
    private const double PaneOpenWidth = 240;

    /// <summary>
    /// 导航栏收窄宽度。
    /// </summary>
    private const double PaneCompactWidth = 72;

    /// <summary>
    /// 退出日志 JSON 序列化选项。
    /// </summary>
    private static readonly JsonSerializerSettings ExitLogJsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    /// <summary>
    /// 上一次窗口呈现状态。
    /// </summary>
    private OverlappedPresenterState? _lastPresenterState;

    /// <summary>
    /// 正在把还原后的窗口重新居中。
    /// </summary>
    private bool _isCentering;
    private readonly TaktTrayIconService _tray;
    private bool _hidingToTray;

    /// <summary>
    /// 主窗体已关闭。
    /// </summary>
    /// <remarks>
    /// Closed 之后 AppWindow.Changed 与 SizeChanged 仍可能进入页眉同步。
    /// </remarks>
    private bool _windowClosed;

    /// <summary>
    /// 正在同步页眉。
    /// </summary>
    /// <remarks>
    /// 同步过程中改 Padding 会再次触发 SizeChanged，必须挡住重入。
    /// </remarks>
    private bool _syncingHeaderChrome;

    /// <summary>
    /// 登录信息。
    /// </summary>
    private readonly TaktLoginViewModel _loginViewModel;

    /// <summary>
    /// 操作日志。
    /// </summary>
    private readonly ITaktScanOperLogService _operLogService;

    /// <summary>
    /// 权限服务。
    /// </summary>
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 语言服务。
    /// </summary>
    private readonly ITaktScanCultureService _culture;

    /// <summary>
    /// 本次登录会话计时。
    /// </summary>
    private readonly Stopwatch _sessionWatch = Stopwatch.StartNew();

    /// <summary>
    /// 当前用户与本机信息窗。
    /// </summary>
    private TaktHostInfoWindow? _userInfo;

    /// <summary>
    /// 导航栏是否展开。
    /// </summary>
    private bool _paneOpen = true;

    /// <summary>
    /// 退出日志是否已写。
    /// </summary>
    private bool _exitLogged;

    /// <summary>
    /// 退出方式。
    /// </summary>
    /// <remarks>
    /// Close=关闭窗口，Exit=退出按钮。
    /// </remarks>
    private string _exitMethod = "Close";

    /// <summary>
    /// 当前页面标记。
    /// </summary>
    private string _currentPageTag = "Home";

    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktMainViewModel ViewModel { get; }

    /// <summary>
    /// 构造主窗口。
    /// </summary>
    /// <param name="viewModel">
    /// 主窗体 ViewModel。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="loginViewModel">
    /// 登录信息。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    public TaktMainWindow(
        TaktMainViewModel viewModel,
        ITaktDialogService dialogs,
        TaktLoginViewModel loginViewModel,
        ITaktScanOperLogService operLogService,
        ITaktRbacService rbac,
        ITaktScanCultureService culture)
    {
        ViewModel = viewModel;
        _loginViewModel = loginViewModel;
        _operLogService = operLogService;
        _rbac = rbac;
        _culture = culture;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        Title = TaktLocalizer.T(TaktBrand.ProductName);
        tbAppTitle.Text = TaktLocalizer.T(TaktBrand.ProductName);
        ApplyUserNavToolTip();
        RefreshUserAvatar();
        _rbac.CurrentAvatarChanged += OnCurrentAvatarChanged;
        Activated += (_, _) => RefreshUserAvatar();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(grdAppTitleBar);
        TaktTitleBarHelper.ApplyTallCaption(this);
        if (Content is FrameworkElement root)
        {
            root.Loaded += (_, _) =>
            {
                Serilog.Log.Information(
                    "主窗体根布局已加载 Size={Width}x{Height} Visibility={Visibility}",
                    root.ActualWidth,
                    root.ActualHeight,
                    root.Visibility);
                SyncHeaderChrome();
                RestoreCurrentPageSelection();
            };
            root.SizeChanged += (_, _) => SyncHeaderChrome();
        }

        grdAppTitleBar.SizeChanged += (_, _) => SyncHeaderChrome();
        grdHeaderBar.SizeChanged += (_, _) => SyncHeaderChrome();
        TaktChromePickerHelper.AttachCulture(btnCulture, flyCulture, _culture);
        TaktUiLocalizer.Attach(this);
        ApplyAboutMenu();
        TaktLocalizer.Changed += OnAboutCultureChanged;
        TaktChromePickerHelper.AttachTheme(btnTheme, icoTheme, flyTheme, mfiThemeLight, mfiThemeDark, null);
        tbAppTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
        SyncPaneColumn();
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-scan.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);

        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Panel rootPanel)
                rootPanel.Background = new SolidColorBrush(Microsoft.UI.Colors.White);
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(
            AppWindow,
            TaktDocsScreenshotMode.Enabled ? 0.62 : 0.9);
        if (AppWindow.Presenter is OverlappedPresenter startup)
        {
            _lastPresenterState = startup.State;
            if (!TaktDocsScreenshotMode.Enabled)
            {
                startup.Maximize();
                _lastPresenterState = OverlappedPresenterState.Maximized;
            }
        }

        AppWindow.Changed += OnAppWindowChanged;
        _tray = new TaktTrayIconService(this, "Assets/takt-scan.ico");

        ucLog.Attach(ViewModel.Log, _rbac);
        ucSettings.Attach(ViewModel.Shell, _rbac);
        ucHelp.Attach(_rbac);
        ucScanIn.Attach(ViewModel.ScanIn);
        ucScanOut.Attach(ViewModel.ScanOut);
        ucMaster.Attach(ViewModel.MasterData, _rbac);
        ucProcess.Attach(ViewModel.Process, _rbac);
        ucReport.Attach(ViewModel.Report, _rbac);
        ucPerm.Attach(ViewModel.Perm, _rbac);
        ucLocale.Attach(ViewModel.Culture, ViewModel.Translation, _rbac);
        ucHelp.ApplyAboutTab();
        dialogs.Attach(this);
        ucHome.TileInvoked += OnHomeTileInvoked;
        ApplyMenuPerms();
        ShowPage("Home");
        DispatcherQueue.TryEnqueue(RestoreCurrentPageSelection);
        Closed += (_, _) =>
        {
            _windowClosed = true;
            AppWindow.Changed -= OnAppWindowChanged;
            _tray.Dispose();
            ViewModel.ScanIn.ClearSessionTotals();
            ViewModel.ScanOut.ClearSessionTotals();
            ucSettings.SetActive(false);
            ucHelp.SetActive(false);
            EnsureExitLogged(_exitMethod);
            TaktLocalizer.Changed -= OnAboutCultureChanged;
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            _rbac.CurrentAvatarChanged -= OnCurrentAvatarChanged;
            TaktWindowCloseHelper.TryClose(_userInfo);
            _userInfo = null;
        };
    }

    /// <summary>
    /// 退出程序。
    /// </summary>
    /// <param name="sender">
    /// 退出按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnExitClick(object sender, RoutedEventArgs e)
    {
        _exitMethod = "Exit";
        EnsureExitLogged("Exit");
        Close();
    }

    /// <summary>
    /// 写入退出操作日志，同一会话只写一次。
    /// </summary>
    /// <param name="operMethod">
    /// 退出方式，Close 或 Exit。
    /// </param>
    private void EnsureExitLogged(string operMethod)
    {
        if (_exitLogged)
            return;
        _exitLogged = true;

        var initDb = true;
        string maskedConnection = string.Empty;
        try
        {
            initDb = ViewModel.Shell.Connection.InitDb;
            maskedConnection = ViewModel.Shell.Connection.MaskedConnectionString();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "退出操作日志：获取连接信息失败");
        }

        var requestParam = JsonConvert.SerializeObject(new
        {
            source = operMethod,
            userDisplayName = _loginViewModel.UserDisplayName,
            machineName = _loginViewModel.MachineName,
            hostName = _loginViewModel.HostName,
            localIpv4Addresses = _loginViewModel.LocalIpv4Addresses,
            macAddr = _loginViewModel.MacAddr,
            systemInfo = _loginViewModel.SystemInfo,
            osCulture = _loginViewModel.OsCulture,
            cpuName = _loginViewModel.CpuName,
            cpuId = _loginViewModel.CpuId,
            architecture = _loginViewModel.Architecture,
            frameworkDescription = _loginViewModel.FrameworkDescription,
            capturedAt = _loginViewModel.CapturedAtText,
            connection = maskedConnection
        }, ExitLogJsonOptions);

        _operLogService.Write("exit", operMethod, requestParam, """{"outcome":"success","message":"ui.text.exitprogram.hint"}""", string.Empty, true, (int)_sessionWatch.ElapsedMilliseconds, true, initDb);
    }

    /// <summary>
    /// 展开或收窄左侧导航栏。
    /// </summary>
    /// <param name="sender">
    /// 导航栏开关按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnPaneToggleClick(object sender, RoutedEventArgs e)
    {
        _paneOpen = !_paneOpen;
        SyncPaneColumn();
    }

    /// <summary>
    /// 刷新标题栏系统按钮留白与页眉按钮可点击区域。
    /// </summary>
    /// <remarks>
    /// 最上方标题靠左，系统最小化、最大化、关闭靠右。语言、主题、退出在主窗体页眉。
    /// </remarks>
    private void SyncHeaderChrome()
    {
        if (_windowClosed || _syncingHeaderChrome)
            return;

        _syncingHeaderChrome = true;
        try
        {
            TaktTitleBarHelper.SyncTitleBar(this, grdAppTitleBar);
            TaktTitleBarHelper.SyncHeader(this, grdHeaderBar, btnPaneToggle, btnCulture, btnTheme, btnExit);
        }
        finally
        {
            _syncingHeaderChrome = false;
        }
    }

    /// <summary>
    /// 按展开状态同步导航栏宽度与底栏对齐。
    /// </summary>
    /// <remarks>
    /// 不关 IsPaneOpen：左栏 NavigationView 合上会丢图标；改为缩窄 OpenPaneLength。
    /// </remarks>
    private void SyncPaneColumn()
    {
        var width = _paneOpen ? PaneOpenWidth : PaneCompactWidth;
        colPane.Width = new GridLength(width);
        SyncHeaderChrome();
        navRoot.IsPaneOpen = true;
        navRoot.OpenPaneLength = width;
        navRoot.CompactPaneLength = PaneCompactWidth;
        btnPaneToggle.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        btnPaneToggle.Padding = _paneOpen
            ? new Thickness(12, 0, 0, 0)
            : new Thickness(0);
        btnUserNav.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        btnUserNav.Padding = _paneOpen
            ? new Thickness(12, 10, 0, 10)
            : new Thickness(0, 10, 0, 10);
    }

    /// <summary>
    /// 打开当前用户与本机信息。
    /// </summary>
    /// <param name="sender">
    /// 底栏用户按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnUserFooterClick(object sender, RoutedEventArgs e)
    {
        RestoreCurrentPageSelection();
        ShowUserInfo();
    }

    /// <summary>
    /// 主题变更后刷新主题图标下拉与标题色。
    /// </summary>
    /// <param name="_">
    /// 当前主题。
    /// </param>
    private void OnThemeChanged(ElementTheme _)
    {
        TaktChromePickerHelper.SyncTheme(btnTheme, icoTheme, mfiThemeLight, mfiThemeDark);
        tbAppTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
        tbPageTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
    }

    /// <summary>
    /// 左侧菜单点击后校验权限并切页。
    /// </summary>
    /// <param name="sender">
    /// 导航栏。
    /// </param>
    /// <param name="args">
    /// 点击的菜单项。
    /// </param>
    private void OnNavigationItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer is not NavigationViewItem { Tag: string tag })
            return;

        if (tag == "Culture")
        {
            if (!HasLocaleAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuLocale);
                return;
            }
        }
        else if (tag == "Settings")
        {
            if (!HasSettingsAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuSettings);
                return;
            }
        }
        else if (tag == "Master")
        {
            if (!HasMasterAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuMaster);
                return;
            }
        }
        else if (tag == "Process")
        {
            if (!HasProcessAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuProcess);
                return;
            }
        }
        else if (tag == "Report")
        {
            if (!HasReportAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuReport);
                return;
            }
        }
        else if (tag == "Perm")
        {
            if (!HasIdentityAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuPerm);
                return;
            }
        }
        else if (tag == "Log")
        {
            if (!HasLogAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuLog);
                return;
            }
        }
        else
        {
            var menuCode = TaktPermCodes.MenuCodeForTag(tag);
            if (menuCode is not null && !_rbac.Has(menuCode))
            {
                RestoreCurrentPageSelection();
                ViewModel.Shell.ShowStatusMessage("ui.text.thecurrentuserdoesnothavepermission.message" + menuCode);
                return;
            }
        }

        ShowPage(tag);
    }

    /// <summary>
    /// 系统设置菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有系统设置或系统参数、密码管理菜单权限时为 true。
    /// </returns>
    private bool HasSettingsAccess()
        => _rbac.Has(TaktPermCodes.MenuSettings)
            || _rbac.Has(TaktPermCodes.MenuParams)
            || _rbac.Has(TaktPermCodes.MenuPasswords);

    /// <summary>
    /// 本地化菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有本地化、语言或翻译菜单权限时为 true。
    /// </returns>
    private bool HasLocaleAccess()
        => _rbac.Has(TaktPermCodes.MenuLocale)
            || _rbac.Has(TaktPermCodes.MenuCulture)
            || _rbac.Has(TaktPermCodes.MenuTranslation);

    /// <summary>
    /// 身份认证菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有身份认证或其子菜单权限时为 true。
    /// </returns>
    private bool HasIdentityAccess()
        => _rbac.Has(TaktPermCodes.MenuPerm)
            || _rbac.Has(TaktPermCodes.MenuUser)
            || _rbac.Has(TaktPermCodes.MenuCatalog)
            || _rbac.Has(TaktPermCodes.MenuRole)
            || _rbac.Has(TaktPermCodes.MenuUserRole)
            || _rbac.Has(TaktPermCodes.MenuRoleMenu);

    /// <summary>
    /// 系统日志菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有系统日志或其子菜单权限时为 true。
    /// </returns>
    private bool HasLogAccess()
        => _rbac.Has(TaktPermCodes.MenuLog)
            || _rbac.Has(TaktPermCodes.MenuLogOper)
            || _rbac.Has(TaktPermCodes.MenuLogProcess)
            || _rbac.Has(TaktPermCodes.MenuLogRun);

    /// <summary>
    /// 基础数据菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有基础数据或其子菜单权限时为 true。
    /// </returns>
    private bool HasMasterAccess()
        => _rbac.Has(TaktPermCodes.MenuMaster)
            || _rbac.Has(TaktPermCodes.MenuMaterial)
            || _rbac.Has(TaktPermCodes.MenuModel)
            || _rbac.Has(TaktPermCodes.MenuDest);

    /// <summary>
    /// 序号处理菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有序号处理或其子菜单权限时为 true。
    /// </returns>
    private bool HasProcessAccess()
        => _rbac.Has(TaktPermCodes.MenuProcess)
            || _rbac.Has(TaktPermCodes.MenuProcessIn)
            || _rbac.Has(TaktPermCodes.MenuProcessOut);

    /// <summary>
    /// 报表查询菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有报表查询或其子菜单权限时为 true。
    /// </returns>
    private bool HasReportAccess()
        => _rbac.Has(TaktPermCodes.MenuReport)
            || _rbac.Has(TaktPermCodes.MenuReportDaily)
            || _rbac.Has(TaktPermCodes.MenuReportDailyIn)
            || _rbac.Has(TaktPermCodes.MenuReportDailyOut)
            || _rbac.Has(TaktPermCodes.MenuReportMonthly)
            || _rbac.Has(TaktPermCodes.MenuReportMonthlyIn)
            || _rbac.Has(TaktPermCodes.MenuReportMonthlyOut);

    /// <summary>
    /// 按当前用户权限显示或隐藏菜单。
    /// </summary>
    private void ApplyMenuPerms()
    {
        nviSettings.Visibility = HasSettingsAccess() ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.ApplyTabPerms();
        ucHelp.ApplyTabPerms();
        ucLog.ApplyTabPerms();
        ucPerm.ApplyTabPerms();
        nviLog.Visibility = HasLogAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviScanIn.Visibility = _rbac.Has(TaktPermCodes.MenuScanIn) ? Visibility.Visible : Visibility.Collapsed;
        nviScanOut.Visibility = _rbac.Has(TaktPermCodes.MenuScanOut) ? Visibility.Visible : Visibility.Collapsed;
        nviMaster.Visibility = HasMasterAccess() ? Visibility.Visible : Visibility.Collapsed;
        ucMaster.ApplyTabPerms();
        nviProcess.Visibility = HasProcessAccess() ? Visibility.Visible : Visibility.Collapsed;
        ucProcess.ApplyTabPerms();
        nviReport.Visibility = HasReportAccess() ? Visibility.Visible : Visibility.Collapsed;
        ucReport.ApplyTabPerms();
        nviPerm.Visibility = HasIdentityAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviCulture.Visibility = HasLocaleAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviHelp.Visibility = Visibility.Visible;
        nviHome.Visibility = Visibility.Visible;
        RefreshHomeTiles();
    }

    /// <summary>
    /// 主页快捷入口：菜单标记与卡片说明原文。
    /// </summary>
    /// <remarks>
    /// 固定三个，按此顺序排列。说明为翻译键，显示时按当前语言翻译。
    /// </remarks>
    private static readonly (string Tag, string Description)[] HomeQuickTiles =
    [
        ("ScanIn", "ui.text.homescanin.message"),
        ("ScanOut", "ui.text.homescanout.message"),
        ("Master", "ui.text.homemaster.message")
    ];

    /// <summary>
    /// 主页横幅卡片：菜单标记与卡片说明原文。
    /// </summary>
    /// <remarks>
    /// 固定四个：身份认证、本地化、系统日志、系统帮助，按此顺序排列。说明为翻译键，显示时按当前语言翻译。
    /// </remarks>
    private static readonly (string Tag, string Description)[] HomeHeaderTiles =
    [
        ("Perm", "ui.text.homeauth.message"),
        ("Culture", "ui.text.homelocalization.message"),
        ("Log", "ui.text.homelog.message"),
        ("Help", "ui.text.homemanual.message")
    ];

    /// <summary>
    /// 重建主页横幅卡片与快捷入口卡片。
    /// </summary>
    /// <remarks>
    /// 无权限而隐藏的菜单不出现在主页。
    /// </remarks>
    private void RefreshHomeTiles()
    {
        ucHome.SetHeaderTiles(ResolveHomeTiles(HomeHeaderTiles));
        ucHome.SetTiles(ResolveHomeTiles(HomeQuickTiles));
    }

    /// <summary>
    /// 把菜单标记换成可见菜单项与翻译后的说明。
    /// </summary>
    /// <param name="tiles">
    /// 菜单标记与说明原文。
    /// </param>
    /// <returns>
    /// 可见菜单项与说明。
    /// </returns>
    private List<(NavigationViewItem Item, string Description)> ResolveHomeTiles(IEnumerable<(string Tag, string Description)> tiles)
        => [.. tiles
            .Select(tile => (Item: FindMenuItem(tile.Tag), Description: TaktLocalizer.T(tile.Description)))
            .Where(tile => tile.Item is { Visibility: Visibility.Visible })
            .Select(tile => (tile.Item!, tile.Description))];

    /// <summary>
    /// 主页卡片点击后切到对应页并同步左侧选中。
    /// </summary>
    /// <param name="sender">
    /// 主页。
    /// </param>
    /// <param name="tag">
    /// 目标页面标记。
    /// </param>
    private void OnHomeTileInvoked(object? sender, string tag)
    {
        var item = FindMenuItem(tag);
        if (item is null)
            return;
        navRoot.SelectedItem = item;
        ShowPage(tag);
    }

    /// <summary>
    /// 当前头像变更后刷新底栏。
    /// </summary>
    /// <param name="sender">
    /// 权限服务。
    /// </param>
    /// <param name="args">
    /// 事件参数。
    /// </param>
    private void OnCurrentAvatarChanged(object? sender, EventArgs args)
        => RefreshUserAvatar();

    /// <summary>
    /// 用当前用户头像刷新底栏。空路径显示默认图标。
    /// </summary>
    private void RefreshUserAvatar()
        => ucUserAvatar.Avatar = _rbac.CurrentAvatar ?? string.Empty;

    /// <summary>
    /// 显示当前用户与本机信息窗。
    /// </summary>
    private void ShowUserInfo()
    {
        if (_userInfo is null)
        {
            _userInfo = new TaktHostInfoWindow(_loginViewModel);
            _userInfo.Closed += (_, _) => _userInfo = null;
        }

        TaktWindowPlacementHelper.ShowAboveOwner(_userInfo, this);
    }

    /// <summary>
    /// 切换到指定页面并刷新页眉标题。
    /// </summary>
    /// <param name="tag">
    /// 页面标记，例如 ScanIn、Settings。
    /// </param>
    private void ShowPage(string tag)
    {
        if (_currentPageTag == "ScanIn" && tag != "ScanIn")
            ViewModel.ScanIn.ClearSessionTotals();
        if (_currentPageTag == "ScanOut" && tag != "ScanOut")
            ViewModel.ScanOut.ClearSessionTotals();

        ucHome.Visibility = tag == "Home" ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.Visibility = tag == "Settings" ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.SetActive(tag == "Settings");
        ucHelp.Visibility = tag == "Help" ? Visibility.Visible : Visibility.Collapsed;
        ucHelp.SetActive(tag == "Help");
        ucLog.Visibility = tag == "Log" ? Visibility.Visible : Visibility.Collapsed;
        ucScanIn.Visibility = tag == "ScanIn" ? Visibility.Visible : Visibility.Collapsed;
        ucScanOut.Visibility = tag == "ScanOut" ? Visibility.Visible : Visibility.Collapsed;
        ucMaster.Visibility = tag == "Master" ? Visibility.Visible : Visibility.Collapsed;
        ucProcess.Visibility = tag == "Process" ? Visibility.Visible : Visibility.Collapsed;
        ucReport.Visibility = tag == "Report" ? Visibility.Visible : Visibility.Collapsed;
        ucPerm.Visibility = tag == "Perm" ? Visibility.Visible : Visibility.Collapsed;
        ucLocale.Visibility = tag == "Culture" ? Visibility.Visible : Visibility.Collapsed;

        if (tag == "ScanOut")
            _ = ViewModel.ScanOut.LoadLookupsAsync();
        if (tag == "Master")
            Takt.Scan.Controls.TaktWaitOverlay.DeferLoad(ucMaster, ViewModel.MasterData.EnsureLoaded);
        if (tag == "Log")
            Takt.Scan.Controls.TaktWaitOverlay.DeferLoad(ucLog, () => ViewModel.Log.EnsureLoadedAsync());
        if (tag == "Perm")
            Takt.Scan.Controls.TaktWaitOverlay.DeferLoad(ucPerm, () => ViewModel.Perm.EnsureLoadedAsync());
        if (tag == "Culture")
            Takt.Scan.Controls.TaktWaitOverlay.DeferLoad(ucLocale, ucLocale.EnsureLoaded);

        _currentPageTag = tag;
        ApplyPageHeaderTitle(tag);
        SelectMenuItem(tag);
    }

    /// <summary>
    /// 按页面标记选中左侧对应菜单项。
    /// </summary>
    /// <param name="tag">
    /// 页面标记，例如 Home、ScanIn。
    /// </param>
    /// <remarks>
    /// 找不到菜单项时保持当前选中。登录后与切页后都把选中落到菜单项。
    /// </remarks>
    private void SelectMenuItem(string tag)
    {
        var item = FindMenuItem(tag);
        if (item is null)
            return;
        navRoot.SelectedItem = item;
        item.IsSelected = true;
    }

    /// <summary>
    /// 把主窗体页眉左侧标题写成当前选中菜单文案。
    /// </summary>
    /// <param name="tag">
    /// 当前页面标记，例如 ScanIn、Settings。
    /// </param>
    /// <remarks>
    /// 标题取对应 NavigationViewItem 的 Content，语言切换后随菜单文案刷新。
    /// </remarks>
    private void ApplyPageHeaderTitle(string tag)
    {
        tbPageTitle.Text = FindMenuItem(tag)?.Content?.ToString() ?? string.Empty;
        tbPageTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
    }

    /// <summary>
    /// 按页面标记查找菜单项，包含帮助下级。
    /// </summary>
    /// <param name="tag">
    /// 页面或帮助菜单标记。
    /// </param>
    /// <returns>
    /// 匹配的菜单项；没有则为 null。
    /// </returns>
    private NavigationViewItem? FindMenuItem(string tag)
    {
        foreach (var entry in navRoot.MenuItems)
        {
            if (entry is not NavigationViewItem item)
                continue;
            if (item.Tag as string == tag)
                return item;
            foreach (var child in item.MenuItems)
            {
                if (child is NavigationViewItem childItem && childItem.Tag as string == tag)
                    return childItem;
            }
        }

        return null;
    }

    /// <summary>
    /// 无权限时把左侧选中恢复到当前页。
    /// </summary>
    private void RestoreCurrentPageSelection()
    {
        if (ucSettings.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviSettings;
        else if (ucLog.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviLog;
        else if (ucScanOut.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviScanOut;
        else if (ucMaster.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviMaster;
        else if (ucProcess.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviProcess;
        else if (ucReport.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviReport;
        else if (ucPerm.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviPerm;
        else if (ucLocale.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviCulture;
        else if (ucHelp.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviHelp;
        else if (ucScanIn.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviScanIn;
        else
            navRoot.SelectedItem = nviHome;
    }

    /// <summary>
    /// 窗体尺寸或最大化状态变化后刷新页眉，并在还原时重新居中。
    /// </summary>
    /// <param name="sender">
    /// 应用窗体。
    /// </param>
    /// <param name="args">
    /// 变化参数。
    /// </param>
    private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (_windowClosed)
            return;

        if (args.DidSizeChange || args.DidPositionChange || args.DidPresenterChange || args.DidVisibilityChange)
            SyncHeaderChrome();
        if (sender.Presenter is not OverlappedPresenter presenter)
            return;

        var state = presenter.State;
        if (!_hidingToTray
            && !_tray.IsHiddenToTray
            && !TaktDocsScreenshotMode.Enabled
            && state == OverlappedPresenterState.Minimized)
        {
            HideMainWindowToTray();
            return;
        }

        var leftMaximized = _lastPresenterState == OverlappedPresenterState.Maximized
                            && state == OverlappedPresenterState.Restored;
        _lastPresenterState = state;
        if (!leftMaximized || _isCentering)
            return;

        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
        {
            if (_isCentering || _windowClosed)
                return;
            if (AppWindow.Presenter is not OverlappedPresenter current
                || current.State != OverlappedPresenterState.Restored)
                return;
            _isCentering = true;
            try
            {
                TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.9);
            }
            finally
            {
                _isCentering = false;
            }
        });
    }

    /// <summary>
    /// 按当前语言写入「关于」页签文案。
    /// </summary>
    /// <remarks>
    /// 文案为关于加 Directory.Build.props 的 Product，不走 ui.text.about。
    /// </remarks>
    private void ApplyAboutMenu()
        => ucHelp.ApplyAboutTab();

    /// <summary>
    /// 语言切换后刷新关于页签、页眉标题与主页卡片。
    /// </summary>
    /// <remarks>
    /// 主页卡片取菜单文案，排到低优先级等菜单文案先刷新。
    /// </remarks>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnAboutCultureChanged(object? sender, EventArgs e)
    {
        ApplyAboutMenu();
        ApplyPageHeaderTitle(_currentPageTag);
        ApplyUserNavToolTip();
        Title = TaktLocalizer.T(TaktBrand.ProductName);
        tbAppTitle.Text = TaktLocalizer.T(TaktBrand.ProductName);
        _tray.RefreshTip();
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () =>
        {
            if (!_windowClosed)
                RefreshHomeTiles();
        });
    }

    /// <summary>
    /// 最小化后隐藏主窗口并放入通知区域。
    /// </summary>
    private void HideMainWindowToTray()
    {
        _hidingToTray = true;
        try
        {
            _tray.HideToTray(_lastPresenterState == OverlappedPresenterState.Maximized);
        }
        finally
        {
            _hidingToTray = false;
        }
    }

    /// <summary>
    /// 按当前语言刷新底栏用户按钮提示。
    /// </summary>
    /// <remarks>
    /// 没有显示名称时绑定 ui.text.currentloggedinuserandmachineinformation.hint。
    /// </remarks>
    private void ApplyUserNavToolTip()
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_loginViewModel.UserDisplayName))
        {
            TaktCultureDictionary.Bind(
                btnUserNav,
                ToolTipService.ToolTipProperty,
                "ui.text.currentloggedinuserandmachineinformation.hint");
            return;
        }

        ToolTipService.SetToolTip(
            btnUserNav,
            _loginViewModel.UserDisplayName + " / " + _loginViewModel.SystemUserName);
    }
}
