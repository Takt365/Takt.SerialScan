// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktScanStockService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描入库/出库业务（对齐 LeanSerial fmInstock/fmOutstock，参数化 SqlSugar）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using Takt.Models.Dtos.Biz;
using Takt.Services.Validators;
using Takt.Models.Constants;
using Takt.Models.Ports;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 扫描入库/出库实现。
/// </summary>
public sealed class TaktScanStockService : ITaktScanStockService
{
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly ITaktMailClient _mailClient;
    private readonly ITaktRbacService _rbac;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktDtassetInvXb> _invXbRepository;
    private readonly ITaktRepository<TaktDtassetInvLb> _invLbRepository;
    private readonly ITaktRepository<TaktDtassetInvMb> _invMbRepository;
    private readonly ITaktRepository<TaktDtassetScannerAll> _scannerAllRepository;
    private readonly ITaktRepository<TaktScanProcessLog> _processLogRepository;

    /// <summary>
    /// 构造扫描出入库服务。
    /// </summary>
    /// <param name="hostInfoService">
    /// 本机信息。
    /// </param>
    /// <param name="mailClient">
    /// 解锁邮件。
    /// </param>
    /// <param name="rbac">
    /// 当前用户权限。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="invXbRepository">
    /// 仕向地仓储。
    /// </param>
    /// <param name="invLbRepository">
    /// 运输方式仓储。
    /// </param>
    /// <param name="invMbRepository">
    /// 品号仓储。
    /// </param>
    /// <param name="scannerAllRepository">
    /// 扫描记录仓储。
    /// </param>
    /// <param name="processLogRepository">
    /// 处理日志仓储。
    /// </param>
    public TaktScanStockService(
        ITaktHostInfoService hostInfoService,
        ITaktMailClient mailClient,
        ITaktRbacService rbac,
        TaktDbOptions dbOptions,
        ITaktDbContext dbContext,
        ITaktRepository<TaktDtassetInvXb> invXbRepository,
        ITaktRepository<TaktDtassetInvLb> invLbRepository,
        ITaktRepository<TaktDtassetInvMb> invMbRepository,
        ITaktRepository<TaktDtassetScannerAll> scannerAllRepository,
        ITaktRepository<TaktScanProcessLog> processLogRepository)
    {
        _hostInfoService = hostInfoService ?? throw new ArgumentNullException(nameof(hostInfoService));
        _mailClient = mailClient ?? throw new ArgumentNullException(nameof(mailClient));
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _invXbRepository = invXbRepository ?? throw new ArgumentNullException(nameof(invXbRepository));
        _invLbRepository = invLbRepository ?? throw new ArgumentNullException(nameof(invLbRepository));
        _invMbRepository = invMbRepository ?? throw new ArgumentNullException(nameof(invMbRepository));
        _scannerAllRepository = scannerAllRepository ?? throw new ArgumentNullException(nameof(scannerAllRepository));
        _processLogRepository = processLogRepository ?? throw new ArgumentNullException(nameof(processLogRepository));
    }

    /// <summary>
    /// 加载仕向地下拉。
    /// </summary>
    /// <returns>
    /// 仕向地下拉项，含占位「仕向地」。
    /// </returns>
    public IReadOnlyList<TaktSelectOption> LoadOrigins()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);

        var rows = _invXbRepository.GetAllAsync().GetAwaiter().GetResult();

        var items = new List<TaktSelectOption>
        {
            new()
            {
                Label = "ui.text.officialposition.label",
                Value = "ui.text.officialposition.label",
                IsPlaceholder = true
            }
        };

        foreach (var row in rows
                     .Select(r => string.Concat(
                         TaktStringHelper.RemoveWhitespace(r.Xb001),
                         "-",
                         TaktStringHelper.RemoveWhitespace(r.Xb002)))
                     .Where(s => !TaktStringHelper.IsNullOrWhiteSpace(s) && s != "-")
                     .Distinct(StringComparer.OrdinalIgnoreCase)
                     .OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
        {
            items.Add(new TaktSelectOption
            {
                Label = row,
                Value = row,
                IsPlaceholder = false
            });
        }

        return items;
    }

    /// <summary>
    /// 加载运输方式下拉。
    /// </summary>
    /// <returns>
    /// 运输方式下拉项，含占位「运输方式」。
    /// </returns>
    public IReadOnlyList<TaktSelectOption> LoadDestinations()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);

        var rows = _invLbRepository.GetAllAsync().GetAwaiter().GetResult();

        var items = new List<TaktSelectOption>
        {
            new()
            {
                Label = "ui.text.destination.label",
                Value = "Desc",
                IsPlaceholder = true
            }
        };

        foreach (var row in rows
                     .Select(r => new
                     {
                         Value = TaktStringHelper.RemoveWhitespace(r.Lb001),
                         Label = TaktStringHelper.RemoveWhitespace(r.Lb002)
                     })
                     .Where(r => !TaktStringHelper.IsNullOrWhiteSpace(r.Value))
                     .GroupBy(r => r.Value, StringComparer.OrdinalIgnoreCase)
                     .Select(g => g.First())
                     .OrderBy(r => r.Label, StringComparer.OrdinalIgnoreCase))
        {
            items.Add(new TaktSelectOption
            {
                Label = TaktStringHelper.IsNullOrWhiteSpace(row.Label) ? row.Value : row.Label,
                Value = row.Value,
                IsPlaceholder = false
            });
        }

        return items;
    }

    /// <summary>
    /// 处理一次入库扫描。
    /// </summary>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <returns>
    /// 入库结果。出错时锁定并尝试发送解锁邮件。
    /// </returns>
    public TaktScanStockResult ProcessIn(string serial)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var sn = TaktSerialQtyParser.Normalize(serial);
        var host = _hostInfoService.GetCurrent();

        try
        {
            _dbContext.EnsureAppTables();

            if (TaktStringHelper.GetLength(sn) < TaktSerialQtyParser.MinSerialLength)
            {
                var msg = FormatLockMessage("ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", sn);
                return TaktScanStockResult.Locked(WriteError(host, "In", "BarcodeInvalid", sn, msg));
            }

            var partNo = TaktSerialQtyParser.ResolvePartNo(sn);
            var mbExists = _invMbRepository.ExistsAsync(x => x.Mb001 == partNo).GetAwaiter().GetResult();
            if (!mbExists)
            {
                var msg = FormatLockMessage("ui.text.theproductnumberdoesnotexistpleaseunlockit.message", sn);
                return TaktScanStockResult.Locked(WriteError(host, "In", "PartNotFound", sn, msg));
            }

            var exists = _scannerAllRepository.ExistsAsync(x => x.InSerial == sn).GetAwaiter().GetResult();
            if (exists)
            {
                var msg = FormatLockMessage("ui.text.repeatedstoragepleaseunlock.message", sn);
                return TaktScanStockResult.Locked(WriteError(host, "In", "DuplicateIn", sn, msg));
            }

            if (!TaktSerialQtyParser.TryParseQty(sn, out var qty))
            {
                var msg = FormatLockMessage("ui.text.barcodequantityparsingfailedpleaseunlock.error", sn);
                return TaktScanStockResult.Locked(WriteError(host, "In", "QtyParseFailed", sn, msg));
            }

            var now = DateTime.Now;
            var entity = new TaktDtassetScannerAll
            {
                InSerial = sn,
                InDate = TaktDateHelper.FormatCompactDate(now),
                InQty = qty,
                OutInvoice = string.Empty,
                OutDesc = string.Empty,
                OutSerial = string.Empty,
                OutDate = string.Empty,
                OutQty = 0,
                Ogion = string.Empty,
                InSysUid = "InStock",
                InHostName = host.MachineName,
                InHostIp = host.PrimaryIpv4,
                InHostMac = host.MacAddress,
                InUser = host.UserDisplayName,
                InDateTime = TaktDateHelper.FormatStamp(now),
                OutSysUid = string.Empty,
                OutHostName = string.Empty,
                OutHostIp = string.Empty,
                OutHostMac = string.Empty,
                OutUser = string.Empty,
                OutDateTime = string.Empty,
                StudfChar1 = string.Empty,
                StudfChar2 = string.Empty,
                StudfChar3 = string.Empty,
                StudfChar4 = string.Empty,
                StudfInt1 = 0,
                StudfInt2 = 0,
                StudfInt3 = 0,
                StudfInt4 = 0
            };

            TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerAllCreateDto>(entity);
            _scannerAllRepository.CreateAsync(entity).GetAwaiter().GetResult();
            return TaktScanStockResult.Ok("ui.text.storagesuccessful.success", qty);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "扫描入库失败 Serial={Serial}", sn);
            return TaktScanStockResult.Fail("ui.text.storagefailed2.error" + ex.Message);
        }
    }

    /// <summary>
    /// 处理一次出库扫描。
    /// </summary>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <param name="invoice">
    /// 出货单号，必填。
    /// </param>
    /// <param name="originDisplay">
    /// 仕向展示串，与下拉 Display 一致。
    /// </param>
    /// <param name="destinationCode">
    /// 运输方式 LB001。
    /// </param>
    /// <param name="outDate">
    /// 出库日期。
    /// </param>
    /// <returns>
    /// 出库结果。出错时锁定并尝试发送解锁邮件。
    /// </returns>
    public TaktScanStockResult ProcessOut(
        string serial,
        string invoice,
        string originDisplay,
        string destinationCode,
        DateTime outDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var sn = TaktSerialQtyParser.Normalize(serial);
        var host = _hostInfoService.GetCurrent();
        var origin = (originDisplay ?? string.Empty).Trim();
        var destCode = (destinationCode ?? string.Empty).Trim();
        var invoiceNo = (invoice ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(invoiceNo))
            return TaktScanStockResult.Fail("ui.text.pleasefillintheshippingordernumber.required");

        try
        {
            _dbContext.EnsureAppTables();

            if (TaktStringHelper.GetLength(sn) < TaktSerialQtyParser.MinSerialLength
                || string.Equals(origin, "ui.text.officialposition.label", StringComparison.Ordinal)
                || TaktStringHelper.IsNullOrWhiteSpace(destCode)
                || string.Equals(destCode, "Desc", StringComparison.OrdinalIgnoreCase))
            {
                var msg = FormatLockMessage("ui.text.thebarcodeisinvalidorthedirectiondestina16c39e.invalid", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "BarcodeOrLookupInvalid", sn, msg));
            }

            if (TaktStringHelper.GetLength(sn) < 10)
            {
                var msg = FormatLockMessage("ui.text.thebarcodeisinvalidnotlongenoughpleaseunlockit.invalid", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "BarcodeInvalid", sn, msg));
            }

            var xbSuffix = TaktStringHelper.Substring(sn, 8, 2);
            var matchedOrigin = _invXbRepository.GetAllAsync().GetAwaiter().GetResult()
                .Select(x => new
                {
                    Display = string.Concat(
                        TaktStringHelper.RemoveWhitespace(x.Xb001),
                        "-",
                        TaktStringHelper.RemoveWhitespace(x.Xb002)),
                    Suffix = TaktStringHelper.RemoveWhitespace(x.Xb002)
                })
                .FirstOrDefault(x => string.Equals(x.Suffix, xbSuffix, StringComparison.Ordinal))
                ?.Display;

            if (TaktStringHelper.IsNullOrWhiteSpace(matchedOrigin)
                || !string.Equals(matchedOrigin, origin, StringComparison.Ordinal))
            {
                var hint = TaktStringHelper.IsNullOrWhiteSpace(matchedOrigin) ? "ui.text.none.message" : matchedOrigin.Trim();
                var msg = FormatLockMessage("ui.text.wrongdirectionpleaseunlockcorrectcareerdirection.error" + hint + "'。", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "OriginMismatch", sn, msg));
            }

            var inExists = _scannerAllRepository.ExistsAsync(x => x.InSerial == sn).GetAwaiter().GetResult();
            if (!inExists)
            {
                var msg = FormatLockMessage("ui.text.pleaseputinthewarehousefirstandthenoutof0c7ba3.error", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "NotInStock", sn, msg));
            }

            var outExists = _scannerAllRepository.ExistsAsync(x => x.OutSerial == sn).GetAwaiter().GetResult();
            if (outExists)
            {
                var msg = FormatLockMessage("ui.text.ithasbeenshippedoutofthewarehouseandtheeac313b.error", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "AlreadyOut", sn, msg));
            }

            if (!TaktSerialQtyParser.TryParseQty(sn, out var qty))
            {
                var msg = FormatLockMessage("ui.text.barcodequantityparsingfailedpleaseunlock.error", sn);
                return TaktScanStockResult.Locked(WriteError(host, "Out", "QtyParseFailed", sn, msg));
            }

            var now = DateTime.Now;
            var outDateText = TaktDateHelper.FormatCompactDate(outDate);
            var ogion = TaktSerialQtyParser.ToOgionValue(origin);
            var outDateTime = TaktDateHelper.FormatStamp(now);
            var hostName = host.MachineName;
            var hostIp = host.PrimaryIpv4;
            var hostMac = host.MacAddress;
            var hostUser = host.UserDisplayName;
            TaktDtoValidator.EnsureValid(new TaktDtassetScannerAllUpdateDto
            {
                OriginalInSerial = sn,
                InSerial = sn,
                OutInvoice = invoiceNo,
                OutDesc = destCode,
                OutSerial = sn,
                OutDate = outDateText,
                OutQty = qty,
                Ogion = ogion,
                OutSysUid = "OutStock",
                OutHostName = hostName,
                OutHostIp = hostIp,
                OutHostMac = hostMac,
                OutUser = hostUser,
                OutDateTime = outDateTime
            });
            var rows = _scannerAllRepository.UpdateAsync(
                x => x.InSerial == sn,
                x => new TaktDtassetScannerAll
                {
                    OutInvoice = invoiceNo,
                    OutDesc = destCode,
                    OutSerial = sn,
                    OutDate = outDateText,
                    OutQty = qty,
                    Ogion = ogion,
                    OutSysUid = "OutStock",
                    OutHostName = hostName,
                    OutHostIp = hostIp,
                    OutHostMac = hostMac,
                    OutUser = hostUser,
                    OutDateTime = outDateTime
                }).GetAwaiter().GetResult();

            if (rows <= 0)
                return TaktScanStockResult.Fail("ui.text.theoutboundupdatedidnottakeeffect.message");

            return TaktScanStockResult.Ok("ui.text.successfullyshippedoutofthewarehouse.success", qty);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "扫描出库失败 Serial={Serial}", sn);
            return TaktScanStockResult.Fail("ui.text.exitfailed.error" + ex.Message);
        }
    }

    /// <summary>
    /// 校验邮件下发的临时解锁密码。
    /// </summary>
    /// <remarks>
    /// 有效期 5 分钟，一次性使用。
    /// </remarks>
    /// <param name="unlockPassword">
    /// 解锁密码。
    /// </param>
    /// <returns>
    /// 解锁结果。
    /// </returns>
    public TaktScanStockResult TryUnlock(string unlockPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var pwd = (unlockPassword ?? string.Empty).Trim();
        if (TaktStringHelper.GetLength(pwd) == 0)
            return TaktScanStockResult.Fail("ui.text.pleaseentertheunlockpasswordintheemail.required");

        try
        {
            _dbContext.EnsureAppTables();
            var now = DateTime.Now;
            var row = _processLogRepository.GetListAsync(
                x => x.IsDeleted == 0
                     && x.UnlockUsedAt == null
                     && x.UnlockPassword == pwd
                     && x.UnlockExpireAt != null
                     && x.UnlockExpireAt > now,
                x => x.Id,
                true).GetAwaiter().GetResult().FirstOrDefault();

            if (row is null || row.Id <= 0)
                return TaktScanStockResult.Fail("ui.text.unlockfailedpasswordisinvalidorexpiredvaed2cdf.invalid");

            var host = _hostInfoService.GetCurrent();
            row.UnlockUsedAt = now;
            row.UpdatedBy = TaktActor.Current;
            row.UpdatedIpAddr = host.PrimaryIpv4;
            row.UpdatedAt = now;
            _processLogRepository.UpdateAsync(row).GetAwaiter().GetResult();

            return TaktScanStockResult.Ok("ui.text.unlockedpleasecontinuescanning.message", 0);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "校验解锁密码失败");
            return TaktScanStockResult.Fail("ui.text.unlockfailed2.error" + ex.Message);
        }
    }

    /// <summary>
    /// 写入处理日志：生成解锁密码、按发送权限下发邮件、记录解密状态与过期时间。
    /// </summary>
    /// <remarks>
    /// direction：In=入库，Out=出库。
    /// 入库发送权限为 scan:in:send，出库发送权限为 scan:out:send。
    /// 无发送权限时仍锁定并写日志，不发送邮件。
    /// </remarks>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <param name="direction">
    /// 扫描方向。
    /// </param>
    /// <param name="errorCode">
    /// 错误代码。
    /// </param>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <param name="message">
    /// 错误消息。
    /// </param>
    /// <returns>
    /// 面向操作员的锁定说明。
    /// </returns>
    private string WriteError(
        TaktHostInfo host,
        string direction,
        string errorCode,
        string serial,
        string message)
    {
        var unlockPassword = GenerateUnlockPassword();
        var expireAt = DateTime.Now.AddMinutes(TaktSerialQtyParser.UnlockExpireMinutes);
        var sendCode = string.Equals(direction, "Out", StringComparison.OrdinalIgnoreCase)
            ? TaktPermCodes.ActionScanOutSend
            : TaktPermCodes.ActionScanInSend;
        string mailFail;
        string mailTo;
        string passwordLoadStatus;
        if (!_rbac.Has(sendCode))
        {
            mailFail = "ui.text.thecurrentuserdoesnothavepermission.message" + sendCode;
            mailTo = string.Empty;
            passwordLoadStatus = string.Empty;
        }
        else
        {
            mailFail = _mailClient.SendUnlockPassword(
                direction,
                serial ?? string.Empty,
                unlockPassword,
                expireAt,
                out mailTo,
                out passwordLoadStatus);
        }

        var mailStatus = TaktStringHelper.IsNullOrEmpty(mailFail) ? "Ok" : mailFail;
        try
        {
            _processLogRepository.CreateAsync(new TaktScanProcessLog
            {
                ScanDirection = direction,
                ErrorCode = errorCode,
                SerialNo = serial ?? string.Empty,
                ErrorMsg = message ?? string.Empty,
                UnlockPassword = unlockPassword,
                UnlockExpireAt = expireAt,
                UnlockMailTo = mailTo ?? string.Empty,
                UnlockMailStatus = mailStatus,
                SmtpPasswordLoadStatus = TaktStringHelper.IsNullOrWhiteSpace(passwordLoadStatus) ? string.Empty : passwordLoadStatus,
                MachineName = host.MachineName,
                SystemInfo = host.SystemInfo,
                OsUiLanguage = host.OsUiLanguage,
                CpuId = host.CpuId,
                MacAddr = host.MacAddress,
                CreatedBy = TaktActor.Current,
                CreatedIpAddr = host.PrimaryIpv4,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            }).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "写入 Takt_Wpf_SerialScan_ProcessLog 失败 Serial={Serial} Code={Code}", serial, errorCode);
        }

        if (TaktStringHelper.IsNullOrEmpty(mailFail))
        {
            var toText = TaktStringHelper.IsNullOrWhiteSpace(mailTo) ? "ui.text.recipientemail.message" : mailTo.Trim();
            return message + "ui.text.unlockpasswordemailhasbeensentto.fragment" + toText + "ui.text.validwithinminutes.fragment";
        }

        if (!_rbac.Has(sendCode))
            return message + "ui.text.unlockpasswordemailnotsent.fragment" + mailFail;

        return message + "ui.text.unlockpasswordemailfailedtobesent.fragment" + mailFail;
    }

    /// <summary>
    /// 拼接锁定提示与条码。
    /// </summary>
    /// <param name="reason">
    /// 锁定原因。
    /// </param>
    /// <param name="serial">
    /// 条码。
    /// </param>
    /// <returns>
    /// 带条码的锁定提示。
    /// </returns>
    private static string FormatLockMessage(string reason, string serial)
        => reason + "ui.text.barcode.fragment" + (serial ?? string.Empty);

    /// <summary>
    /// 生成 6 位数字解锁密码。
    /// </summary>
    /// <returns>
    /// 六位数字密码。
    /// </returns>
    private static string GenerateUnlockPassword()
    {
        var bytes = new byte[4];
        System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
        var value = BitConverter.ToUInt32(bytes) % 1_000_000;
        return value.ToString("D6");
    }
}
