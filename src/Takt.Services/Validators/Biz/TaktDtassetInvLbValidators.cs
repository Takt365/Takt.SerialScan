// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetInvLbValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetInvLb 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetInvLb验证器。
/// </summary>
public sealed class TaktDtassetInvLbCreateValidator : AbstractValidator<TaktDtassetInvLbCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetInvLbCreateValidator()
    {
        RuleFor(x => x.Lb001)
            .NotEmpty().WithMessage("ui.text.transportmodecodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcodecontainsspec.invalid");
        RuleFor(x => x.Lb002)
            .NotEmpty().WithMessage("ui.text.transportmodenamecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodnamecontainsspec.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetInvLb验证器。
/// </summary>
public sealed class TaktDtassetInvLbUpdateValidator : AbstractValidator<TaktDtassetInvLbUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetInvLbUpdateValidator()
    {
        RuleFor(x => x.Lb001)
            .NotEmpty().WithMessage("ui.text.transportmodecodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcodecontainsspec.invalid");
        RuleFor(x => x.Lb002)
            .NotEmpty().WithMessage("ui.text.transportmodenamecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodnamecontainsspec.invalid");
        RuleFor(x => x.OriginalLb001)
            .NotEmpty().WithMessage("ui.text.originalcodecannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalcodecontainsspecialcharactersple.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetInvLb验证器。
/// </summary>
public sealed class TaktDtassetInvLbImportValidator : AbstractValidator<TaktDtassetInvLbImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetInvLbImportValidator()
    {
        RuleFor(x => x.Lb001)
            .NotEmpty().WithMessage("ui.text.transportmodecodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcodecontainsspec.invalid");
        RuleFor(x => x.Lb002)
            .NotEmpty().WithMessage("ui.text.transportmodenamecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodnamecontainsspec.invalid");
    }
}
