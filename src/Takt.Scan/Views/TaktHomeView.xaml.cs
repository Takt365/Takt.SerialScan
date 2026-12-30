// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Views
// 文件名称：TaktHomeView.xaml.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：主页：横幅不透明度蒙版、右上角 logo、下半区 logo 平铺背景、横幅卡片与快捷入口卡片，点击卡片跳转对应页。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Numerics;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

namespace Takt.Scan.Views;

/// <summary>
/// 主页。
/// </summary>
/// <remarks>
/// 布局照 WinUI Gallery HomePageHeader：背景渐变上铺 takt-header.png，整块按 HomeHeroMaskBrush 渐隐。
/// 上半区右上角放应用 logo；下半区以应用 logo 平铺为背景，不透明度 0.05。
/// 横幅卡片照 Gallery Tile：232×172，亚克力底，内边距 24，上方彩色图标，其下标题与说明，右下角前往字形。
/// 快捷入口照 Gallery 示例卡片：左侧彩色图标块，右侧标题与两行说明。
/// 图标与标题取自左侧菜单项，说明由主窗体传入，图标颜色取 HomeTile{Tag}Brush。
/// </remarks>
public sealed partial class TaktHomeView : UserControl
{
    /// <summary>
    /// 卡片缺图标时使用的字形。
    /// </summary>
    private const string FallbackGlyph = "\uE8A5";

    /// <summary>
    /// 横幅卡片右下角的前往字形。
    /// </summary>
    private const string GoGlyph = "\uE76C";

    /// <summary>
    /// 下半区平铺 logo 的边长。
    /// </summary>
    /// <remarks>
    /// 单位为设备无关像素。
    /// </remarks>
    private const double LogoTileSize = 96;

    /// <summary>
    /// 下半区平铺所用的应用 logo。
    /// </summary>
    private const string AppLogoUri = "ms-appx:///Assets/takt-scan.png";

    /// <summary>
    /// 上次平铺所用的下半区宽度。
    /// </summary>
    private double _homeTileWidth;

    /// <summary>
    /// 上次平铺所用的下半区高度。
    /// </summary>
    private double _homeTileHeight;

    /// <summary>
    /// 正在重铺下半区 logo。
    /// </summary>
    /// <remarks>
    /// true 时忽略重复的 RebuildHomeLogoTiles，避免清空子元素造成布局循环。
    /// </remarks>
    private bool _rebuildingHomeTiles;

    /// <summary>
    /// 最近一次传入的横幅卡片。
    /// </summary>
    private List<(NavigationViewItem Item, string Description)> _headerTiles = [];

    /// <summary>
    /// 最近一次传入的快捷入口。
    /// </summary>
    private List<(NavigationViewItem Item, string Description)> _quickTiles = [];

    /// <summary>
    /// 点击卡片。
    /// </summary>
    /// <remarks>
    /// 参数为目标菜单项的 Tag。
    /// </remarks>
    public event EventHandler<string>? TileInvoked;

    /// <summary>
    /// 构造主页。
    /// </summary>
    /// <remarks>
    /// 构造时挂横幅不透明度蒙版；主题切换后按新主题颜色重建卡片。
    /// </remarks>
    public TaktHomeView()
    {
        InitializeComponent();
        ApplyHeroMask();
        ActualThemeChanged += (_, _) => RebuildTiles();
    }

    /// <summary>
    /// 按横幅卡片重建上半区卡片。
    /// </summary>
    /// <param name="tiles">
    /// 菜单项与卡片说明。
    /// </param>
    /// <remarks>
    /// 身份认证、本地化、系统日志、系统帮助，卡片底边与上半区底边平齐。
    /// </remarks>
    public void SetHeaderTiles(IEnumerable<(NavigationViewItem Item, string Description)> tiles)
    {
        _headerTiles = [.. tiles];
        RebuildTiles();
    }

    /// <summary>
    /// 按快捷入口重建下半区卡片。
    /// </summary>
    /// <param name="tiles">
    /// 菜单项与卡片说明。
    /// </param>
    public void SetTiles(IEnumerable<(NavigationViewItem Item, string Description)> tiles)
    {
        _quickTiles = [.. tiles];
        RebuildTiles();
    }

    /// <summary>
    /// 下半区尺寸变化后重铺 logo 背景。
    /// </summary>
    /// <param name="sender">
    /// 下半区网格。
    /// </param>
    /// <param name="e">
    /// 尺寸变化参数。
    /// </param>
    private void OnHomeLowerSizeChanged(object sender, SizeChangedEventArgs e)
    {
        RebuildHomeLogoTiles();
    }

    /// <summary>
    /// 按下半区尺寸平铺应用 logo。
    /// </summary>
    /// <remarks>
    /// 平铺层不透明度由 XAML 设为 0.05。超出下半区的格子裁掉。
    /// </remarks>
    private void RebuildHomeLogoTiles()
    {
        if (_rebuildingHomeTiles)
            return;

        var width = grdHomeLower.ActualWidth;
        var height = grdHomeLower.ActualHeight;
        if (width > 0 && height > 0
            && Math.Abs(width - _homeTileWidth) < 0.5
            && Math.Abs(height - _homeTileHeight) < 0.5
            && grdHomeLogoTiles.Children.Count > 0)
            return;

        _rebuildingHomeTiles = true;
        try
        {
            _homeTileWidth = width;
            _homeTileHeight = height;
            if (grdHomeLower.Clip is not RectangleGeometry clip
                || Math.Abs(clip.Rect.Width - width) >= 0.5
                || Math.Abs(clip.Rect.Height - height) >= 0.5)
                grdHomeLower.Clip = new RectangleGeometry { Rect = new Rect(0, 0, width, height) };
            grdHomeLogoTiles.Children.Clear();
            if (width <= 0 || height <= 0)
                return;

            var columns = (int)Math.Ceiling(width / LogoTileSize);
            var rows = (int)Math.Ceiling(height / LogoTileSize);
            var source = new BitmapImage(new Uri(AppLogoUri));
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    var image = new Image
                    {
                        Source = source,
                        Width = LogoTileSize,
                        Height = LogoTileSize,
                        Stretch = Stretch.Uniform,
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(image, column * LogoTileSize);
                    Canvas.SetTop(image, row * LogoTileSize);
                    grdHomeLogoTiles.Children.Add(image);
                }
            }
        }
        finally
        {
            _rebuildingHomeTiles = false;
        }
    }

    /// <summary>
    /// 按最近传入的数据重建两组卡片。
    /// </summary>
    private void RebuildTiles()
    {
        pnlHeaderTiles.Children.Clear();
        foreach (var (item, description) in _headerTiles)
            pnlHeaderTiles.Children.Add(CreateHeaderTile(item, description));

        pnlTiles.Children.Clear();
        foreach (var (item, description) in _quickTiles)
            pnlTiles.Children.Add(CreateTile(item, description));
    }

    /// <summary>
    /// 给横幅内容挂不透明度蒙版。
    /// </summary>
    /// <remarks>
    /// 照 Gallery OpacityMaskView：内容与蒙版各取可视面画刷，用 CompositionMaskBrush 合成后挂到根网格。
    /// 蒙版为 HomeHeroMaskBrush：0～75% 不透明，85% 起透明。
    /// </remarks>
    private void ApplyHeroMask()
    {
        var compositor = ElementCompositionPreview.GetElementVisual(grdHeroMaskRoot).Compositor;
        var maskBrush = compositor.CreateMaskBrush();
        maskBrush.Source = CreateVisualBrush(grdHeroContent);
        maskBrush.Mask = CreateVisualBrush(brdHeroMask);

        var redirect = compositor.CreateSpriteVisual();
        redirect.RelativeSizeAdjustment = Vector2.One;
        redirect.Brush = maskBrush;
        ElementCompositionPreview.SetElementChildVisual(grdHeroMaskRoot, redirect);
    }

    /// <summary>
    /// 取元素的可视面画刷，并隐藏元素本身。
    /// </summary>
    /// <param name="element">
    /// 源元素。
    /// </param>
    /// <returns>
    /// 跟随元素尺寸的可视面画刷。
    /// </returns>
    private static CompositionBrush CreateVisualBrush(UIElement element)
    {
        var visual = ElementCompositionPreview.GetElementVisual(element);
        var compositor = visual.Compositor;
        var surface = compositor.CreateVisualSurface();
        surface.SourceVisual = visual;
        var sizeAnimation = compositor.CreateExpressionAnimation("visual.Size");
        sizeAnimation.SetReferenceParameter("visual", visual);
        surface.StartAnimation(nameof(surface.SourceSize), sizeAnimation);
        var brush = compositor.CreateSurfaceBrush(surface);
        visual.Opacity = 0;
        return brush;
    }

    /// <summary>
    /// 取入口图标颜色。
    /// </summary>
    /// <param name="tag">
    /// 菜单项 Tag。
    /// </param>
    /// <returns>
    /// 当前主题下的 HomeTile{Tag}Brush；未定义时取强调色。
    /// </returns>
    private Brush ResolveTileBrush(string tag)
    {
        var themeKey = ActualTheme == ElementTheme.Dark ? "Dark" : "Light";
        if (Resources.ThemeDictionaries.TryGetValue(themeKey, out var themeObj)
            && themeObj is ResourceDictionary theme
            && theme.TryGetValue("HomeTile" + tag + "Brush", out var brushObj)
            && brushObj is Brush brush)
            return brush;

        return (Brush)Application.Current.Resources["AccentFillColorDefaultBrush"];
    }

    /// <summary>
    /// 生成一张横幅卡片。
    /// </summary>
    /// <param name="item">
    /// 来源菜单项。
    /// </param>
    /// <param name="description">
    /// 卡片说明。
    /// </param>
    /// <returns>
    /// 卡片。
    /// </returns>
    /// <remarks>
    /// 照 Gallery Tile：外层亚克力网格，内层超链接按钮；内边距 24，图标行高 36，行距 16，右下角前往字形。
    /// </remarks>
    private Grid CreateHeaderTile(NavigationViewItem item, string description)
    {
        var tag = item.Tag as string ?? string.Empty;
        var title = item.Content as string ?? string.Empty;
        var hint = ToolTipService.GetToolTip(item) as string ?? title;
        var glyph = (item.Icon as FontIcon)?.Glyph ?? FallbackGlyph;

        var text = new StackPanel { Spacing = 4 };
        text.Children.Add(new TextBlock { Text = title, Style = (Style)Resources["HomeHeaderTileTitleStyle"] });
        text.Children.Add(new TextBlock { Text = description, Style = (Style)Resources["HomeHeaderTileHintStyle"] });
        Grid.SetRow(text, 1);

        var go = new FontIcon { Glyph = GoGlyph, Style = (Style)Resources["HomeHeaderTileGoStyle"] };
        Grid.SetRowSpan(go, 2);

        var content = new Grid { Padding = new Thickness(24), RowSpacing = 16 };
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        content.Children.Add(go);
        content.Children.Add(new FontIcon
        {
            Glyph = glyph,
            Style = (Style)Resources["HomeHeaderTileIconStyle"],
            Foreground = ResolveTileBrush(tag)
        });
        content.Children.Add(text);

        var link = new HyperlinkButton
        {
            Name = "btnHomeHeader" + tag,
            Content = content,
            Style = (Style)Resources["HomeHeaderTileButtonStyle"]
        };
        ToolTipService.SetToolTip(link, hint);
        link.Click += (_, _) => TileInvoked?.Invoke(this, tag);

        var tile = new Grid { Style = (Style)Resources["HomeHeaderTileStyle"] };
        tile.Children.Add(link);
        return tile;
    }

    /// <summary>
    /// 生成一张快捷入口卡片。
    /// </summary>
    /// <param name="item">
    /// 来源菜单项。
    /// </param>
    /// <param name="description">
    /// 卡片说明。
    /// </param>
    /// <returns>
    /// 卡片按钮。
    /// </returns>
    private Button CreateTile(NavigationViewItem item, string description)
    {
        var tag = item.Tag as string ?? string.Empty;
        var title = item.Content as string ?? string.Empty;
        var hint = ToolTipService.GetToolTip(item) as string ?? title;
        var glyph = (item.Icon as FontIcon)?.Glyph ?? FallbackGlyph;

        var iconBox = new Border
        {
            Style = (Style)Resources["HomeTileIconBoxStyle"],
            Background = ResolveTileBrush(tag),
            Child = new FontIcon { Glyph = glyph, Style = (Style)Resources["HomeTileIconStyle"] }
        };

        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = title, Style = (Style)Resources["HomeTileTitleStyle"] });
        text.Children.Add(new TextBlock { Text = description, Style = (Style)Resources["HomeTileHintStyle"] });
        Grid.SetColumn(text, 1);

        var content = new Grid { ColumnSpacing = 16 };
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        content.Children.Add(iconBox);
        content.Children.Add(text);

        var tile = new Button
        {
            Name = "btnHome" + tag,
            Content = content,
            Style = (Style)Resources["HomeTileButtonStyle"]
        };
        ToolTipService.SetToolTip(tile, hint);
        tile.Click += (_, _) => TileInvoked?.Invoke(this, tag);
        return tile;
    }
}
