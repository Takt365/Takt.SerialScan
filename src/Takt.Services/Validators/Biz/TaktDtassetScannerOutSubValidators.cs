// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetScannerOutSubValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetScannerOutSub 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetScannerOutSub验证器。
/// </summary>
public sealed class TaktDtassetScannerOutSubCreateValidator : AbstractValidator<TaktDtassetScannerOutSubCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetScannerOutSubCreateValidator()
    {
        RuleFor(x => x.Outs001)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs005)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Outs006)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs008)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetScannerOutSub验证器。
/// </summary>
public sealed class TaktDtassetScannerOutSubUpdateValidator : AbstractValidator<TaktDtassetScannerOutSubUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetScannerOutSubUpdateValidator()
    {
        RuleFor(x => x.Outs001)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs005)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Outs006)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs008)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
        RuleFor(x => x.OriginalOuts001)
            .NotEmpty().WithMessage("ui.text.originaldatecannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originaldatecontainsspecialcharactersple.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetScannerOutSub验证器。
/// </summary>
public sealed class TaktDtassetScannerOutSubImportValidator : AbstractValidator<TaktDtassetScannerOutSubImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetScannerOutSubImportValidator()
    {
        RuleFor(x => x.Outs001)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs005)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.summaryserialrangecontainsspecialcharact.invalid");
        RuleFor(x => x.Outs006)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.label");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs008)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
    }
}
