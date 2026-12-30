// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetInvMbValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetInvMb 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetInvMb验证器。
/// </summary>
public sealed class TaktDtassetInvMbCreateValidator : AbstractValidator<TaktDtassetInvMbCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetInvMbCreateValidator()
    {
        RuleFor(x => x.Mb001)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Mb002)
            .NotEmpty().WithMessage("ui.text.itemnamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n404.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnamecontainsspecialcharacters.invalid");
        RuleFor(x => x.Mb004)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.propertiescontainsspecialcharactersp.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetInvMb验证器。
/// </summary>
public sealed class TaktDtassetInvMbUpdateValidator : AbstractValidator<TaktDtassetInvMbUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetInvMbUpdateValidator()
    {
        RuleFor(x => x.Mb001)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Mb002)
            .NotEmpty().WithMessage("ui.text.itemnamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n404.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnamecontainsspecialcharacters.invalid");
        RuleFor(x => x.Mb004)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.propertiescontainsspecialcharactersp.invalid");
        RuleFor(x => x.OriginalMb001)
            .NotEmpty().WithMessage("ui.text.originalitemnocannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalitemnocontainsspecialcharactersp.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetInvMb验证器。
/// </summary>
public sealed class TaktDtassetInvMbImportValidator : AbstractValidator<TaktDtassetInvMbImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetInvMbImportValidator()
    {
        RuleFor(x => x.Mb001)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Mb002)
            .NotEmpty().WithMessage("ui.text.itemnamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n404.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnamecontainsspecialcharacters.invalid");
        RuleFor(x => x.Mb004)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.propertiescontainsspecialcharactersp.invalid");
    }
}
