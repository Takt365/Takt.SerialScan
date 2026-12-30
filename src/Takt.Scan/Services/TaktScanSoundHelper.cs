// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.Services
// 文件名称：TaktScanSoundHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描成功/失败提示音（Assets/Sounds）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Windows.Media.Core;
using Windows.Media.Playback;

namespace Takt.Scan.Services;

/// <summary>
/// 扫描提示音。
/// </summary>
public static class TaktScanSoundHelper
{
    private static MediaPlayer? _player;

    /// <summary>
    /// 播放成功音。
    /// </summary>
    public static void PlayOk() => Play("Assets\\Sounds\\ok.wav");

    /// <summary>
    /// 播放错误音。
    /// </summary>
    public static void PlayError() => Play("Assets\\Sounds\\error.wav");

    private static void Play(string relativePath)
    {
        try
        {
            var full = Path.Combine(AppContext.BaseDirectory, relativePath);
            if (!File.Exists(full))
                return;

            _player ??= new MediaPlayer();
            _player.Source = MediaSource.CreateFromUri(new Uri(full));
            _player.Play();
        }
        catch
        {
            // 提示音失败不影响业务
        }
    }
}
