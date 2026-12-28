// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSerialProcessService.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：按日从 SCANNER_ALL 展开到 IN/OUT，再汇总到 IN_SUB/OUT_SUB（对齐 LeanSerial，范围改为单日）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Serilog;
using Takt.Models.Dtos.Biz;
using Takt.Services.Validators;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 序号按日处理。
/// </summary>
public sealed class TaktSerialProcessService : ITaktSerialProcessService
{
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktRepository<TaktDtassetScannerAll> _scannerAllRepository;
    private readonly ITaktRepository<TaktDtassetScannerIn> _scannerInRepository;
    private readonly ITaktRepository<TaktDtassetScannerOut> _scannerOutRepository;

    /// <summary>
    /// 构造序号按日处理服务。
    /// </summary>
    /// <param name="hostInfoService">
    /// 本机信息。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="scannerAllRepository">
    /// 扫描汇总仓储。
    /// </param>
    /// <param name="scannerInRepository">
    /// 入库展开仓储。
    /// </param>
    /// <param name="scannerOutRepository">
    /// 出库展开仓储。
    /// </param>
    public TaktSerialProcessService(
        ITaktHostInfoService hostInfoService,
        TaktDbOptions dbOptions,
        ITaktRepository<TaktDtassetScannerAll> scannerAllRepository,
        ITaktRepository<TaktDtassetScannerIn> scannerInRepository,
        ITaktRepository<TaktDtassetScannerOut> scannerOutRepository)
    {
        _hostInfoService = hostInfoService;
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _scannerAllRepository = scannerAllRepository ?? throw new ArgumentNullException(nameof(scannerAllRepository));
        _scannerInRepository = scannerInRepository ?? throw new ArgumentNullException(nameof(scannerInRepository));
        _scannerOutRepository = scannerOutRepository ?? throw new ArgumentNullException(nameof(scannerOutRepository));
    }

    /// <summary>
    /// 处理指定日期的入库展开与汇总。
    /// </summary>
    /// <param name="day">
    /// 处理日期。
    /// </param>
    /// <returns>
    /// 处理结果。
    /// </returns>
    public TaktSerialProcessResult ProcessInDay(DateTime day)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var dayKey = TaktDateHelper.FormatCompactDate(day, CultureInfo.InvariantCulture);
        var host = _hostInfoService.GetCurrent();
        var nowStamp = TaktDateHelper.FormatStamp(DateTime.Now, CultureInfo.InvariantCulture);

        try
        {
            _scannerInRepository.DeletePhysicallyAsync(x => x.In001 == dayKey).GetAwaiter().GetResult();

            var sources = _scannerAllRepository.GetListAsync(x => x.InDate == dayKey).GetAwaiter().GetResult();
            if (sources.Count == 0)
                return new TaktSerialProcessResult
                {
                    Success = false,
                    Message = "ui.text.thereisnowarehousingscandataonthatday.message"
                };

            var rows = new List<TaktDtassetScannerIn>();
            foreach (var src in sources)
            {
                var serial = (src.InSerial ?? string.Empty).Trim();
                if (serial.Length == 0)
                    continue;

                var parts = TaktSerialExpandHelper.ExpandMiddleParts(serial);
                var partNo = TaktSerialQtyParser.ResolvePartNo(serial);
                foreach (var mid in parts)
                {
                    rows.Add(new TaktDtassetScannerIn
                    {
                        In001 = (src.InDate ?? dayKey).Trim(),
                        In002 = serial,
                        In003 = partNo,
                        In004 = mid,
                        In005 = string.Empty,
                        In006 = 1,
                        InSysUid = "InStock",
                        InHostName = host.MachineName,
                        InHostIp = host.PrimaryIpv4,
                        InHostMac = host.MacAddress,
                        InUser = host.UserDisplayName,
                        InDateTime = nowStamp,
                        StudfChar1 = string.Empty,
                        StudfChar2 = string.Empty,
                        StudfChar3 = string.Empty,
                        StudfChar4 = string.Empty,
                        StudfInt1 = 0,
                        StudfInt2 = 0,
                        StudfInt3 = 0,
                        StudfInt4 = 0
                    });
                }
            }

            if (rows.Count == 0)
                return new TaktSerialProcessResult
                {
                    Success = false,
                    Message = "ui.text.thewarehousingbarcodecannotbeexpandedonthatday.message"
                };

            foreach (var row in rows)
                TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerInCreateDto>(row);
            _scannerInRepository.CreateRangeAsync(rows).GetAwaiter().GetResult();
            AggregateInSub(dayKey, host, nowStamp);

            return new TaktSerialProcessResult
            {
                Success = true,
                Message = TaktUiRuntime.Fill(
                    "ui.text.inboundcompletedsourcesourcescountrecord7e8b28.success",
                    ("sources.Count", sources.Count.ToString()),
                    ("rows.Count", rows.Count.ToString())),
                SourceCount = sources.Count,
                ExpandedCount = rows.Count
            };
        }
        catch (Exception ex)
        {
            Log.Error(ex, "入库处理失败 Day={Day}", dayKey);
            return new TaktSerialProcessResult
            {
                Success = false,
                Message = "ui.text.inboundprocessingfailed2.error" + ex.Message
            };
        }
    }

    /// <summary>
    /// 处理指定日期的出库展开与汇总。
    /// </summary>
    /// <param name="day">
    /// 处理日期。
    /// </param>
    /// <returns>
    /// 处理结果。
    /// </returns>
    public TaktSerialProcessResult ProcessOutDay(DateTime day)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_dbOptions.ConnectionString);
        var dayKey = TaktDateHelper.FormatCompactDate(day, CultureInfo.InvariantCulture);
        var host = _hostInfoService.GetCurrent();
        var nowStamp = TaktDateHelper.FormatStamp(DateTime.Now, CultureInfo.InvariantCulture);

        try
        {
            _scannerOutRepository.DeletePhysicallyAsync(x => x.Outs001 == dayKey).GetAwaiter().GetResult();

            var sources = _scannerAllRepository.GetListAsync(x => x.OutDate == dayKey).GetAwaiter().GetResult();
            if (sources.Count == 0)
                return new TaktSerialProcessResult
                {
                    Success = false,
                    Message = "ui.text.thereisnooutboundscandataonthatday.message"
                };

            var rows = new List<TaktDtassetScannerOut>();
            foreach (var src in sources)
            {
                var serial = TaktStringHelper.IsNullOrWhiteSpace(src.OutSerial)
                    ? (src.InSerial ?? string.Empty).Trim()
                    : src.OutSerial!.Trim();
                if (serial.Length == 0)
                    continue;

                var parts = TaktSerialExpandHelper.ExpandMiddleParts(serial);
                var partNo = TaktSerialQtyParser.ResolvePartNo(serial);
                foreach (var mid in parts)
                {
                    rows.Add(new TaktDtassetScannerOut
                    {
                        Outs001 = (src.OutDate ?? dayKey).Trim(),
                        Outs002 = (src.OutInvoice ?? string.Empty).Trim(),
                        Outs003 = (src.Ogion ?? string.Empty).Trim(),
                        Outs004 = serial,
                        Outs005 = partNo,
                        Outs006 = mid,
                        Outs007 = (src.OutDesc ?? string.Empty).Trim(),
                        Outs008 = 1,
                        OutSysUid = "OutStock",
                        OutHostName = host.MachineName,
                        OutHostIp = host.PrimaryIpv4,
                        OutHostMac = host.MacAddress,
                        OutUser = host.UserDisplayName,
                        OutDateTime = nowStamp,
                        StudfChar1 = string.Empty,
                        StudfChar2 = string.Empty,
                        StudfChar3 = string.Empty,
                        StudfChar4 = string.Empty,
                        StudfInt1 = 0,
                        StudfInt2 = 0,
                        StudfInt3 = 0,
                        StudfInt4 = 0
                    });
                }
            }

            if (rows.Count == 0)
                return new TaktSerialProcessResult
                {
                    Success = false,
                    Message = "ui.text.thebarcodeforthedaysdeparturefromthewareea355e.message"
                };

            foreach (var row in rows)
                TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerOutCreateDto>(row);
            _scannerOutRepository.CreateRangeAsync(rows).GetAwaiter().GetResult();
            AggregateOutSub(dayKey, host, nowStamp);

            return new TaktSerialProcessResult
            {
                Success = true,
                Message = TaktUiRuntime.Fill(
                    "ui.text.outboundcompletedsourcesourcescountrecorf3283b.success",
                    ("sources.Count", sources.Count.ToString()),
                    ("rows.Count", rows.Count.ToString())),
                SourceCount = sources.Count,
                ExpandedCount = rows.Count
            };
        }
        catch (Exception ex)
        {
            Log.Error(ex, "出库处理失败 Day={Day}", dayKey);
            return new TaktSerialProcessResult
            {
                Success = false,
                Message = "ui.text.outboundprocessingfailed2.error" + ex.Message
            };
        }
    }

    /// <summary>
    /// 汇总入库展开结果到 DTASSET_SCANNER_IN_SUB。
    /// </summary>
    /// <param name="dayKey">
    /// 处理日期 yyyyMMdd。
    /// </param>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <param name="nowStamp">
    /// 写入时间 yyyyMMddHHmmss。
    /// </param>
    private void AggregateInSub(string dayKey, TaktHostInfo host, string nowStamp)
    {
        EnsureInSubValid(new TaktDtassetScannerInSub
        {
            Ins001 = dayKey,
            InSysUid = "InReport",
            InHostName = host.MachineName,
            InDateTime = nowStamp
        });
        foreach (var source in _scannerInRepository.GetListAsync(x => x.In001 == dayKey).GetAwaiter().GetResult())
            TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerInCreateDto>(source);

        if (_scannerInRepository.DatabaseType != SqlSugar.DbType.SqlServer)
        {
            AggregateInSubPortable(dayKey, host, nowStamp);
            return;
        }

        var prefixCase = BuildPrefixCase("IN004", "lIN004");
        var sql =
            "DELETE [dbo].[DTASSET_SCANNER_IN_SUB] WHERE INS001=@day; " +
            "INSERT [dbo].[DTASSET_SCANNER_IN_SUB]([INS001],[INS002],[INS003],[INS004],[INS005],[INSYSUID],[INHNAME],[INDTIME]) " +
            "SELECT IN001, IN003 AS IN002, " +
            "lIN004+RIGHT(CAST(POWER(10,4) AS varchar)+MIN(CONVERT(int, IN004)),4)+'~'+lIN004+RIGHT(CAST(POWER(10,4) AS varchar)+MAX(CONVERT(int, IN004)),4) AS IN003, " +
            "MAX(CONVERT(int, IN004))-MIN(CONVERT(int, IN004))+1 AS IN004, IN002 AS INS005, " +
            "'InReport' AS [INSYSUID], @host AS [INHNAME], @stamp AS [INDTIME] " +
            "FROM ( " +
            "SELECT ROW_NUMBER() OVER(ORDER BY IN004) AS rid, LEFT(IN001,8) AS IN001, IN003, RIGHT(IN004,4) AS IN004, " +
            prefixCase + ", IN002 " +
            "FROM [dbo].[DTASSET_SCANNER_IN] WHERE LEN(IN004)>=7 AND IN001=@day " +
            ") SHIP GROUP BY IN001, IN002, lIN004, IN003, CONVERT(int, IN004)-CONVERT(int, rid) HAVING(COUNT(1)>0);";

        _scannerInRepository.ExecuteSqlAsync(sql, new
        {
            day = dayKey,
            host = host.MachineName,
            stamp = nowStamp
        }).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 汇总出库展开结果到 DTASSET_SCANNER_OUT_SUB。
    /// </summary>
    /// <param name="dayKey">
    /// 处理日期 yyyyMMdd。
    /// </param>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <param name="nowStamp">
    /// 写入时间 yyyyMMddHHmmss。
    /// </param>
    private void AggregateOutSub(string dayKey, TaktHostInfo host, string nowStamp)
    {
        EnsureOutSubValid(new TaktDtassetScannerOutSub
        {
            Outs001 = dayKey,
            OutSysUid = "OutReport",
            OutHostName = host.MachineName,
            OutDateTime = nowStamp
        });
        foreach (var source in _scannerOutRepository.GetListAsync(x => x.Outs001 == dayKey).GetAwaiter().GetResult())
            TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerOutCreateDto>(source);

        if (_scannerOutRepository.DatabaseType != SqlSugar.DbType.SqlServer)
        {
            AggregateOutSubPortable(dayKey, host, nowStamp);
            return;
        }

        var prefixCase = BuildPrefixCase("OUTS006", "lOUTS006");
        var sql =
            "DELETE [dbo].[DTASSET_SCANNER_OUT_SUB] WHERE OUTS001=@day; " +
            "INSERT [dbo].[DTASSET_SCANNER_OUT_SUB](OUTS001,OUTS002,OUTS003,OUTS004,OUTS005,OUTS006,OUTS007,OUTS008,[OUTSYSUID],[OUTHNAME],[OUTDTIME]) " +
            "SELECT OUTS001, OUTS002, OUTS003, OUTS005 AS OUTS004, " +
            "lOUTS006+RIGHT(CAST(POWER(10,4) AS varchar)+MIN(CONVERT(int, OUTS006)),4)+'~'+lOUTS006+RIGHT(CAST(POWER(10,4) AS varchar)+MAX(CONVERT(int, OUTS006)),4) AS OUTS005, " +
            "MAX(CONVERT(int, OUTS006))-MIN(CONVERT(int, OUTS006))+1 AS OUTS006, OUTS004 AS OUTS007, OUTS007 AS OUTS008, " +
            "'OutReport' AS [OUTSYSUID], @host AS [OUTHNAME], @stamp AS [OUTDTIME] " +
            "FROM ( " +
            "SELECT ROW_NUMBER() OVER(ORDER BY OUTS004) AS rid, LEFT(OUTS001,8) AS OUTS001, OUTS002, OUTS003, OUTS005, RIGHT(OUTS006,4) AS OUTS006, " +
            prefixCase + ", OUTS004, OUTS007 " +
            "FROM [dbo].[DTASSET_SCANNER_OUT] WHERE LEN(OUTS006)>=7 AND OUTS001=@day " +
            ") SHIP GROUP BY OUTS001, OUTS004, OUTS007, OUTS002, OUTS003, OUTS005, lOUTS006, CONVERT(int, OUTS006)-CONVERT(int, rid) HAVING(COUNT(1)>0);";

        _scannerOutRepository.ExecuteSqlAsync(sql, new
        {
            day = dayKey,
            host = host.MachineName,
            stamp = nowStamp
        }).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 校验入库汇总写入。
    /// </summary>
    /// <param name="entity">
    /// 待写入的入库汇总。
    /// </param>
    private static void EnsureInSubValid(TaktDtassetScannerInSub entity)
        => TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerInSubCreateDto>(entity);

    /// <summary>
    /// 校验出库汇总写入。
    /// </summary>
    /// <param name="entity">
    /// 待写入的出库汇总。
    /// </param>
    private static void EnsureOutSubValid(TaktDtassetScannerOutSub entity)
        => TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerOutSubCreateDto>(entity);

    /// <summary>
    /// 生成序号前缀 SQL 片段。
    /// </summary>
    /// <param name="column">
    /// 序号列名。
    /// </param>
    /// <param name="alias">
    /// 前缀别名。
    /// </param>
    /// <returns>
    /// CASE 表达式。
    /// </returns>
    private static string BuildPrefixCase(string column, string alias)
    {
        var parts = new List<string>();
        for (var len = 50; len >= 7; len--)
        {
            var left = len - 4;
            parts.Add($"WHEN LEN({column})={len} THEN LEFT({column},{left})");
        }

        return "CASE " + string.Join(" ", parts) + $" ELSE LEFT({column},4) END AS {alias}";
    }

    /// <summary>
    /// 非 SqlServer 时按原汇总规则写入 DTASSET_SCANNER_IN_SUB。
    /// </summary>
    /// <param name="dayKey">
    /// 处理日期 yyyyMMdd。
    /// </param>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <param name="nowStamp">
    /// 写入时间 yyyyMMddHHmmss。
    /// </param>
    private void AggregateInSubPortable(string dayKey, TaktHostInfo host, string nowStamp)
    {
        var q = (string name) => _scannerInRepository.QuoteIdentifier(name);
        _scannerInRepository.ExecuteSqlAsync(
            "DELETE FROM " + q("DTASSET_SCANNER_IN_SUB") + " WHERE " + q("INS001") + "=@day",
            new { day = dayKey }).GetAwaiter().GetResult();

        var rows = _scannerInRepository.GetListAsync(x => x.In001 == dayKey).GetAwaiter().GetResult()
            .Where(x => (x.In004 ?? string.Empty).Length >= 7)
            .OrderBy(x => x.In004, StringComparer.Ordinal)
            .ToList();
        var groups = new Dictionary<string, SubAgg>(StringComparer.Ordinal);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var serial = row.In004 ?? string.Empty;
            var number = int.Parse(serial, CultureInfo.InvariantCulture);
            var prefix = Prefix(serial);
            var key = Left(row.In001 ?? string.Empty, 8) + "\n" + (row.In002 ?? string.Empty) + "\n"
                + prefix + "\n" + (row.In003 ?? string.Empty) + "\n" + (number - (i + 1));
            if (!groups.TryGetValue(key, out var agg))
            {
                agg = new SubAgg
                {
                    Key1 = Left(row.In001 ?? string.Empty, 8),
                    Key2 = row.In003 ?? string.Empty,
                    Prefix = prefix,
                    Extra = row.In002 ?? string.Empty
                };
                groups[key] = agg;
            }

            var suffix = int.Parse(Right(serial, 4), CultureInfo.InvariantCulture);
            agg.Min = agg.Count == 0 ? suffix : Math.Min(agg.Min, suffix);
            agg.Max = agg.Count == 0 ? suffix : Math.Max(agg.Max, suffix);
            agg.Count++;
        }

        var insert =
            "INSERT INTO " + q("DTASSET_SCANNER_IN_SUB") + " ("
            + q("INS001") + "," + q("INS002") + "," + q("INS003") + "," + q("INS004") + ","
            + q("INS005") + "," + q("INSYSUID") + "," + q("INHNAME") + "," + q("INDTIME")
            + ") VALUES (@ins001,@ins002,@ins003,@ins004,@ins005,@uid,@host,@stamp)";
        foreach (var agg in groups.Values)
        {
            if (agg.Count <= 0)
                continue;
            var ins003 = agg.Prefix + agg.Min.ToString("D4", CultureInfo.InvariantCulture)
                + "~" + agg.Prefix + agg.Max.ToString("D4", CultureInfo.InvariantCulture);
            EnsureInSubValid(new TaktDtassetScannerInSub
            {
                Ins001 = agg.Key1,
                Ins002 = agg.Key2,
                Ins003 = ins003,
                Ins004 = agg.Max - agg.Min + 1,
                Ins005 = agg.Extra,
                InSysUid = "InReport",
                InHostName = host.MachineName,
                InDateTime = nowStamp
            });
            _scannerInRepository.ExecuteSqlAsync(insert, new
            {
                ins001 = agg.Key1,
                ins002 = agg.Key2,
                ins003 = ins003,
                ins004 = agg.Max - agg.Min + 1,
                ins005 = agg.Extra,
                uid = "InReport",
                host = host.MachineName,
                stamp = nowStamp
            }).GetAwaiter().GetResult();
        }
    }

    /// <summary>
    /// 非 SqlServer 时按原汇总规则写入 DTASSET_SCANNER_OUT_SUB。
    /// </summary>
    /// <param name="dayKey">
    /// 处理日期 yyyyMMdd。
    /// </param>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <param name="nowStamp">
    /// 写入时间 yyyyMMddHHmmss。
    /// </param>
    private void AggregateOutSubPortable(string dayKey, TaktHostInfo host, string nowStamp)
    {
        var q = (string name) => _scannerOutRepository.QuoteIdentifier(name);
        _scannerOutRepository.ExecuteSqlAsync(
            "DELETE FROM " + q("DTASSET_SCANNER_OUT_SUB") + " WHERE " + q("OUTS001") + "=@day",
            new { day = dayKey }).GetAwaiter().GetResult();

        var rows = _scannerOutRepository.GetListAsync(x => x.Outs001 == dayKey).GetAwaiter().GetResult()
            .Where(x => (x.Outs006 ?? string.Empty).Length >= 7)
            .OrderBy(x => x.Outs004, StringComparer.Ordinal)
            .ToList();
        var groups = new Dictionary<string, OutSubAgg>(StringComparer.Ordinal);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var serial = row.Outs006 ?? string.Empty;
            var number = int.Parse(serial, CultureInfo.InvariantCulture);
            var prefix = Prefix(serial);
            var key = Left(row.Outs001 ?? string.Empty, 8) + "\n" + (row.Outs004 ?? string.Empty) + "\n"
                + (row.Outs007 ?? string.Empty) + "\n" + (row.Outs002 ?? string.Empty) + "\n"
                + (row.Outs003 ?? string.Empty) + "\n" + (row.Outs005 ?? string.Empty) + "\n"
                + prefix + "\n" + (number - (i + 1));
            if (!groups.TryGetValue(key, out var agg))
            {
                agg = new OutSubAgg
                {
                    Outs001 = Left(row.Outs001 ?? string.Empty, 8),
                    Outs002 = row.Outs002 ?? string.Empty,
                    Outs003 = row.Outs003 ?? string.Empty,
                    Outs004 = row.Outs005 ?? string.Empty,
                    Outs007 = row.Outs004 ?? string.Empty,
                    Outs008 = row.Outs007 ?? string.Empty,
                    Prefix = prefix
                };
                groups[key] = agg;
            }

            var suffix = int.Parse(Right(serial, 4), CultureInfo.InvariantCulture);
            agg.Min = agg.Count == 0 ? suffix : Math.Min(agg.Min, suffix);
            agg.Max = agg.Count == 0 ? suffix : Math.Max(agg.Max, suffix);
            agg.Count++;
        }

        var insert =
            "INSERT INTO " + q("DTASSET_SCANNER_OUT_SUB") + " ("
            + q("OUTS001") + "," + q("OUTS002") + "," + q("OUTS003") + "," + q("OUTS004") + ","
            + q("OUTS005") + "," + q("OUTS006") + "," + q("OUTS007") + "," + q("OUTS008") + ","
            + q("OUTSYSUID") + "," + q("OUTHNAME") + "," + q("OUTDTIME")
            + ") VALUES (@outs001,@outs002,@outs003,@outs004,@outs005,@outs006,@outs007,@outs008,@uid,@host,@stamp)";
        foreach (var agg in groups.Values)
        {
            if (agg.Count <= 0)
                continue;
            var outs005 = agg.Prefix + agg.Min.ToString("D4", CultureInfo.InvariantCulture)
                + "~" + agg.Prefix + agg.Max.ToString("D4", CultureInfo.InvariantCulture);
            EnsureOutSubValid(new TaktDtassetScannerOutSub
            {
                Outs001 = agg.Outs001,
                Outs002 = agg.Outs002,
                Outs003 = agg.Outs003,
                Outs004 = agg.Outs004,
                Outs005 = outs005,
                Outs006 = agg.Max - agg.Min + 1,
                Outs007 = agg.Outs007,
                Outs008 = agg.Outs008,
                OutSysUid = "OutReport",
                OutHostName = host.MachineName,
                OutDateTime = nowStamp
            });
            _scannerOutRepository.ExecuteSqlAsync(insert, new
            {
                outs001 = agg.Outs001,
                outs002 = agg.Outs002,
                outs003 = agg.Outs003,
                outs004 = agg.Outs004,
                outs005 = outs005,
                outs006 = agg.Max - agg.Min + 1,
                outs007 = agg.Outs007,
                outs008 = agg.Outs008,
                uid = "OutReport",
                host = host.MachineName,
                stamp = nowStamp
            }).GetAwaiter().GetResult();
        }
    }

    /// <summary>
    /// 取序号前缀：长度不少于 7 时去掉右侧 4 位。
    /// </summary>
    /// <param name="serial">
    /// 展开后序号。
    /// </param>
    /// <returns>
    /// 前缀。
    /// </returns>
    private static string Prefix(string serial)
    {
        return serial.Length >= 7 ? TaktStringHelper.TrimEndLength(serial, 4) : Left(serial, 4);
    }

    /// <summary>
    /// 取左侧文本。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 左侧文本。
    /// </returns>
    private static string Left(string value, int length)
    {
        return TaktStringHelper.Left(value, length);
    }

    /// <summary>
    /// 取右侧文本。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 右侧文本。
    /// </returns>
    private static string Right(string value, int length)
    {
        return TaktStringHelper.Right(value, length);
    }

    /// <summary>
    /// 入库汇总中间结果。
    /// </summary>
    private sealed class SubAgg
    {
        /// <summary>
        /// 日期。
        /// </summary>
        public string Key1 { get; set; } = string.Empty;

        /// <summary>
        /// 品号。
        /// </summary>
        public string Key2 { get; set; } = string.Empty;

        /// <summary>
        /// 序号前缀。
        /// </summary>
        public string Prefix { get; set; } = string.Empty;

        /// <summary>
        /// 完整入库序号。
        /// </summary>
        public string Extra { get; set; } = string.Empty;

        /// <summary>
        /// 组内最小后四位。
        /// </summary>
        public int Min { get; set; }

        /// <summary>
        /// 组内最大后四位。
        /// </summary>
        public int Max { get; set; }

        /// <summary>
        /// 组内行数。
        /// </summary>
        public int Count { get; set; }
    }

    /// <summary>
    /// 出库汇总中间结果。
    /// </summary>
    private sealed class OutSubAgg
    {
        /// <summary>
        /// 出库日期。
        /// </summary>
        public string Outs001 { get; set; } = string.Empty;

        /// <summary>
        /// 出货单号。
        /// </summary>
        public string Outs002 { get; set; } = string.Empty;

        /// <summary>
        /// 仕向。
        /// </summary>
        public string Outs003 { get; set; } = string.Empty;

        /// <summary>
        /// 品号。
        /// </summary>
        public string Outs004 { get; set; } = string.Empty;

        /// <summary>
        /// 完整出库序号。
        /// </summary>
        public string Outs007 { get; set; } = string.Empty;

        /// <summary>
        /// 运输方式。
        /// </summary>
        public string Outs008 { get; set; } = string.Empty;

        /// <summary>
        /// 序号前缀。
        /// </summary>
        public string Prefix { get; set; } = string.Empty;

        /// <summary>
        /// 组内最小后四位。
        /// </summary>
        public int Min { get; set; }

        /// <summary>
        /// 组内最大后四位。
        /// </summary>
        public int Max { get; set; }

        /// <summary>
        /// 组内行数。
        /// </summary>
        public int Count { get; set; }
    }
}
