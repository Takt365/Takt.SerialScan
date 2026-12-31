// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktLogMaintenanceService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志定时入库，并清除超过一个月的数据库日志与本地日志文件。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using Takt.Models.Common;
using Takt.Models.Entities.Auth;
using Takt.Models.Enums;
using Takt.Models.Repositories;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 日志维护服务实现。
/// </summary>
/// <remarks>
/// 清理范围：TaktScanLoginLog、TaktScanRunLog、TaktScanOperLog、TaktScanVerifyLog 以及 Logs 目录下的本地日志文件。
/// 保留期为一个月，启动时清理一次，之后每 6 小时清理一次。
/// </remarks>
public sealed class TaktLogMaintenanceService : ITaktLogMaintenanceService, IDisposable
{
    /// <summary>
    /// 执行日志入库间隔。
    /// </summary>
    private static readonly TimeSpan FlushInterval = TimeSpan.FromSeconds(5);

    /// <summary>
    /// 退出时等待入库完成的最长时间。
    /// </summary>
    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(5);

    private readonly ITaktScanRunLogService _runLogs;
    private readonly ITaktRepository<TaktScanLoginLog> _scanLoginLogRepository;
    private readonly ITaktRepository<TaktScanRunLog> _scanRunLogRepository;
    private readonly ITaktRepository<TaktScanOperLog> _scanOperLogRepository;
    private readonly ITaktRepository<TaktScanVerifyLog> _scanVerifyLogRepository;
    private readonly CancellationTokenSource _stop = new();
    private Task? _loop;

    /// <summary>
    /// 创建日志维护服务。
    /// </summary>
    /// <param name="runLogs">
    /// 执行日志服务。
    /// </param>
    /// <param name="scanLoginLogRepository">
    /// TaktScanLoginLog 仓储。
    /// </param>
    /// <param name="scanRunLogRepository">
    /// TaktScanRunLog 仓储。
    /// </param>
    /// <param name="scanOperLogRepository">
    /// TaktScanOperLog 仓储。
    /// </param>
    /// <param name="scanVerifyLogRepository">
    /// TaktScanVerifyLog 仓储。
    /// </param>
    public TaktLogMaintenanceService(
        ITaktScanRunLogService runLogs,
        ITaktRepository<TaktScanLoginLog> scanLoginLogRepository,
        ITaktRepository<TaktScanRunLog> scanRunLogRepository,
        ITaktRepository<TaktScanOperLog> scanOperLogRepository,
        ITaktRepository<TaktScanVerifyLog> scanVerifyLogRepository)
    {
        _runLogs = runLogs ?? throw new ArgumentNullException(nameof(runLogs));
        _scanLoginLogRepository = scanLoginLogRepository ?? throw new ArgumentNullException(nameof(scanLoginLogRepository));
        _scanRunLogRepository = scanRunLogRepository ?? throw new ArgumentNullException(nameof(scanRunLogRepository));
        _scanOperLogRepository = scanOperLogRepository ?? throw new ArgumentNullException(nameof(scanOperLogRepository));
        _scanVerifyLogRepository = scanVerifyLogRepository ?? throw new ArgumentNullException(nameof(scanVerifyLogRepository));
    }

    /// <summary>
    /// 启动执行日志入库与过期日志清理。
    /// </summary>
    public void Start()
    {
        _loop ??= Task.Run(() => RunAsync(_stop.Token));
    }

    /// <summary>
    /// 停止后台循环并写入剩余执行日志。
    /// </summary>
    public void Dispose()
    {
        if (_loop is null)
            return;
        _stop.Cancel();
        Task.Run(async () =>
        {
            await _loop.ConfigureAwait(false);
            await TryFlushAsync().ConfigureAwait(false);
        }).Wait(StopTimeout);
        _loop = null;
    }

    /// <summary>
    /// 后台循环。
    /// </summary>
    /// <param name="token">
    /// 停止标记。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private async Task RunAsync(CancellationToken token)
    {
        var nextCleanup = DateTime.MinValue;
        using var timer = new PeriodicTimer(FlushInterval);
        try
        {
            do
            {
                if (DateTime.Now >= nextCleanup)
                {
                    nextCleanup = DateTime.Now + TaktLogRetention.CleanupInterval;
                    await CleanupAsync().ConfigureAwait(false);
                }

                await TryFlushAsync().ConfigureAwait(false);
            }
            while (await timer.WaitForNextTickAsync(token).ConfigureAwait(false));
        }
        catch (OperationCanceledException)
        {
        }
    }

    /// <summary>
    /// 写入缓冲中的执行日志。
    /// </summary>
    /// <returns>
    /// 写入成功为 true。
    /// </returns>
    private async Task<bool> TryFlushAsync()
    {
        try
        {
            await _runLogs.FlushAsync().ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_Wpf_SerialScan_RunLog 失败");
            TaktRunLogBuffer.Clear();
            return false;
        }
    }

    /// <summary>
    /// 清除超过保留期的全部日志。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private async Task CleanupAsync()
    {
        var now = DateTime.Now;
        var cutoff = TaktLogRetention.GetCutoff(now);
        await PurgeAsync("Logs", () => Task.FromResult(TaktLogRetention.DeleteExpiredFiles(now))).ConfigureAwait(false);
        await PurgeAsync(nameof(TaktScanLoginLog), () => _scanLoginLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < cutoff)).ConfigureAwait(false);
        await PurgeAsync(nameof(TaktScanRunLog), () => _scanRunLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < cutoff)).ConfigureAwait(false);
        await PurgeAsync(nameof(TaktScanOperLog), () => _scanOperLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < cutoff)).ConfigureAwait(false);
        await PurgeAsync(nameof(TaktScanVerifyLog), () => _scanVerifyLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < cutoff)).ConfigureAwait(false);
    }

    /// <summary>
    /// 清理一类日志。
    /// </summary>
    /// <param name="name">
    /// 日志名称。
    /// </param>
    /// <param name="purge">
    /// 清理操作。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private static async Task PurgeAsync(string name, Func<Task<int>> purge)
    {
        try
        {
            var count = await purge().ConfigureAwait(false);
            if (count > 0)
                Log.Information("已清除过期日志 Target={Target} Count={Count}", name, count);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "清除过期日志失败 Target={Target}", name);
        }
    }

    /// <summary>
    /// 统计待删除的日志条数。
    /// </summary>
    /// <param name="kind">
    /// 日志类别。
    /// </param>
    /// <param name="cutoff">
    /// 截止时间，只处理早于该时间的日志；为空时处理全部日志。
    /// </param>
    /// <returns>
    /// 日志条数。
    /// </returns>
    /// <remarks>
    /// 按 CreatedAt 判断，与自动清理口径一致，不受查询关键字影响。
    /// </remarks>
    public async Task<int> CountLogsAsync(TaktLogKind kind, DateTime? cutoff)
    {
        if (kind == TaktLogKind.Run)
            await _runLogs.FlushAsync().ConfigureAwait(false);
        var count = kind switch
        {
            TaktLogKind.Login => await (cutoff is { } limit
                ? _scanLoginLogRepository.CountAsync(x => x.CreatedAt < limit)
                : _scanLoginLogRepository.CountAsync()).ConfigureAwait(false),
            TaktLogKind.Run => await (cutoff is { } limit
                ? _scanRunLogRepository.CountAsync(x => x.CreatedAt < limit)
                : _scanRunLogRepository.CountAsync()).ConfigureAwait(false),
            TaktLogKind.Oper => await (cutoff is { } limit
                ? _scanOperLogRepository.CountAsync(x => x.CreatedAt < limit)
                : _scanOperLogRepository.CountAsync()).ConfigureAwait(false),
            TaktLogKind.Verify => await (cutoff is { } limit
                ? _scanVerifyLogRepository.CountAsync(x => x.CreatedAt < limit)
                : _scanVerifyLogRepository.CountAsync()).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        return count;
    }

    /// <summary>
    /// 物理删除指定范围的日志。
    /// </summary>
    /// <param name="kind">
    /// 日志类别。
    /// </param>
    /// <param name="cutoff">
    /// 截止时间，只处理早于该时间的日志；为空时处理全部日志。
    /// </param>
    /// <returns>
    /// 删除条数。
    /// </returns>
    /// <remarks>
    /// 按 CreatedAt 判断，与自动清理口径一致，不受查询关键字影响。
    /// </remarks>
    public async Task<int> DeleteLogsAsync(TaktLogKind kind, DateTime? cutoff)
    {
        if (kind == TaktLogKind.Run)
            await _runLogs.FlushAsync().ConfigureAwait(false);
        var count = kind switch
        {
            TaktLogKind.Login => await (cutoff is { } limit
                ? _scanLoginLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < limit)
                : _scanLoginLogRepository.DeletePhysicallyAsync(x => x.Id > 0)).ConfigureAwait(false),
            TaktLogKind.Run => await (cutoff is { } limit
                ? _scanRunLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < limit)
                : _scanRunLogRepository.DeletePhysicallyAsync(x => x.Id > 0)).ConfigureAwait(false),
            TaktLogKind.Oper => await (cutoff is { } limit
                ? _scanOperLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < limit)
                : _scanOperLogRepository.DeletePhysicallyAsync(x => x.Id > 0)).ConfigureAwait(false),
            TaktLogKind.Verify => await (cutoff is { } limit
                ? _scanVerifyLogRepository.DeletePhysicallyAsync(x => x.CreatedAt < limit)
                : _scanVerifyLogRepository.DeletePhysicallyAsync(x => x.Id > 0)).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        Log.Warning("手动删除日志 Target={Target} Cutoff={Cutoff} Count={Count} User={User}", kind, cutoff, count, TaktActor.Current);
        return count;
    }
}
