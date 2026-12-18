// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Infrastructure
// 文件名称：TaktDbContext.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL SqlSugar 连接管理与 CodeFirst。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using SqlSugar;
using Takt.Models.Entities;
using Takt.Models.Options;

namespace Takt.Infrastructure.Db;

/// <summary>
/// 数据库上下文。
/// </summary>
/// <remarks>
/// CodeFirst 仅针对 <c>Takt_SerialScan_OperLog</c>（操作日志）。
/// </remarks>
public sealed class TaktDbContext : IDisposable
{
    private static readonly Type[] CodeFirstEntityTypes = [typeof(TaktOperLog)];

    private readonly SqlSugarScope _db;

    /// <summary>
    /// 当前连接串。
    /// </summary>
    public string ConnectionString { get; }

    /// <summary>
    /// SqlSugar 客户端。
    /// </summary>
    public ISqlSugarClient Client => _db;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="connectionString">MSSQL 连接串。</param>
    public TaktDbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        ConnectionString = connectionString;
        _db = TaktSqlSugarFactory.Create(connectionString);
    }

    /// <summary>
    /// SqlSugar CodeFirst：创建数据库（若不存在）并按实体建表/补列。
    /// </summary>
    public TaktInitDbResult InitDb(bool enabled = true)
    {
        if (!enabled)
            return TaktInitDbResult.SkippedDisabled;

        _db.DbMaintenance.CreateDatabase();

        _db.CodeFirst
            .SetStringDefaultLength(200)
            .InitTables(CodeFirstEntityTypes);
        return TaktInitDbResult.Executed;
    }

    /// <summary>
    /// 测试连接。
    /// </summary>
    public bool TestConnection()
    {
        return _db.Ado.Connection.State == System.Data.ConnectionState.Open
               || OpenQuiet();
    }

    private bool OpenQuiet()
    {
        try
        {
            _db.Ado.Open();
            return true;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "数据库连通性探测失败");
            return false;
        }
        finally
        {
            try
            {
                _db.Ado.Close();
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "关闭探测连接时忽略");
            }
        }
    }

    /// <summary>
    /// 释放 SqlSugar 客户端。
    /// </summary>
    public void Dispose() => _db.Dispose();
}