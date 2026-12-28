// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktMailClient.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：解锁密码邮件发送契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Ports;

/// <summary>
/// 解锁密码邮件客户端。
/// </summary>
public interface ITaktMailClient
{
    /// <summary>
    /// 发送解锁临时密码。
    /// </summary>
    /// <param name="direction">
    /// 扫描方向。Out 为出库，其余为入库。
    /// </param>
    /// <param name="serialNo">
    /// 条码。
    /// </param>
    /// <param name="unlockPassword">
    /// 临时解锁密码。
    /// </param>
    /// <param name="expireAt">
    /// 密码过期时间。
    /// </param>
    /// <param name="mailTo">
    /// 收件地址。
    /// </param>
    /// <param name="passwordLoadStatus">
    /// SMTP 密码加载状态。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendUnlockPassword(
        string direction,
        string serialNo,
        string unlockPassword,
        DateTime expireAt,
        out string mailTo,
        out string passwordLoadStatus);
}
