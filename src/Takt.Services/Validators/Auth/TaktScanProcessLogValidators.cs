// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktScanProcessLogValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktScanProcessLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktScanProcessLog验证器。
/// </summary>
public sealed class TaktScanProcessLogCreateValidator : AbstractValidator<TaktScanProcessLogCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktScanProcessLogCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n500.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.ScanDirection)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.scandirectioncontainsspecialcharacte.invalid");
        RuleFor(x => x.ErrorCode)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.errorcodecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SerialNo)
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.barcodeserialnumbercontainsspecialch.invalid");
        RuleFor(x => x.UnlockPassword)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockpasswordcontainsspecialcharact.invalid");
        RuleFor(x => x.UnlockMailTo)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockemailrecipientscontainsspecial.invalid");
        RuleFor(x => x.UnlockMailStatus)
            .MaximumLength(500).WithMessage("ui.text.n5004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockemailstatuscontainsspecialchar.invalid");
        RuleFor(x => x.SmtpPasswordLoadStatus)
            .MaximumLength(40).WithMessage("ui.text.smtp40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.smtp.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.n2004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systeminfocontainsspecialcharactersp.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.ui20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systemuilanguagecontainsspecialchara.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.cpuid200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cpuidcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.MacAddr)
            .MaximumLength(100).WithMessage("ui.text.mac100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mac.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}

/// <summary>
/// 更新TaktScanProcessLog验证器。
/// </summary>
public sealed class TaktScanProcessLogUpdateValidator : AbstractValidator<TaktScanProcessLogUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktScanProcessLogUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n500.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.ScanDirection)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.scandirectioncontainsspecialcharacte.invalid");
        RuleFor(x => x.ErrorCode)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.errorcodecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SerialNo)
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.barcodeserialnumbercontainsspecialch.invalid");
        RuleFor(x => x.UnlockPassword)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockpasswordcontainsspecialcharact.invalid");
        RuleFor(x => x.UnlockMailTo)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockemailrecipientscontainsspecial.invalid");
        RuleFor(x => x.UnlockMailStatus)
            .MaximumLength(500).WithMessage("ui.text.n5004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unlockemailstatuscontainsspecialchar.invalid");
        RuleFor(x => x.SmtpPasswordLoadStatus)
            .MaximumLength(40).WithMessage("ui.text.smtp40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.smtp.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.n2004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systeminfocontainsspecialcharactersp.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.ui20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systemuilanguagecontainsspecialchara.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.cpuid200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cpuidcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.MacAddr)
            .MaximumLength(100).WithMessage("ui.text.mac100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mac.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktScanProcessLog验证器。
/// </summary>
public sealed class TaktScanProcessLogImportValidator : AbstractValidator<TaktScanProcessLogImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktScanProcessLogImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n500.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.ScanDirection)
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.scandirectioncontainsspecialcharacte.invalid");
        RuleFor(x => x.ErrorCode)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.errorcodecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.SerialNo)
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.barcodeserialnumbercontainsspecialch.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
