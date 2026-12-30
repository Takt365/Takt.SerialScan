// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetScannerInSubValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetScannerInSub 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetScannerInSub验证器。
/// </summary>
public sealed class TaktDtassetScannerInSubCreateValidator : AbstractValidator<TaktDtassetScannerInSubCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetScannerInSubCreateValidator()
    {
        RuleFor(x => x.Ins001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins002)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins003)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Ins004)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Ins005)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetScannerInSub验证器。
/// </summary>
public sealed class TaktDtassetScannerInSubUpdateValidator : AbstractValidator<TaktDtassetScannerInSubUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetScannerInSubUpdateValidator()
    {
        RuleFor(x => x.Ins001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins002)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins003)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Ins004)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Ins005)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
        RuleFor(x => x.OriginalIns001)
            .NotEmpty().WithMessage("ui.text.originaldatecannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originaldatecontainsspecialcharactersple.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetScannerInSub验证器。
/// </summary>
public sealed class TaktDtassetScannerInSubImportValidator : AbstractValidator<TaktDtassetScannerInSubImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetScannerInSubImportValidator()
    {
        RuleFor(x => x.Ins001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins002)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Ins003)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Ins004)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Ins005)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
    }
}
