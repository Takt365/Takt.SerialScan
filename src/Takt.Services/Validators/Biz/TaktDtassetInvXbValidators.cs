// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetInvXbValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetInvXb 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetInvXb验证器。
/// </summary>
public sealed class TaktDtassetInvXbCreateValidator : AbstractValidator<TaktDtassetInvXbCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetInvXbCreateValidator()
    {
        RuleFor(x => x.Xb001)
            .NotEmpty().WithMessage("ui.text.destinationcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.careercodecontainsspecialcharactersp.invalid");
        RuleFor(x => x.Xb002)
            .NotEmpty().WithMessage("ui.text.lasttwodigitsofitemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.thelasttwodigitsoftheitemnumberconta.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetInvXb验证器。
/// </summary>
public sealed class TaktDtassetInvXbUpdateValidator : AbstractValidator<TaktDtassetInvXbUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetInvXbUpdateValidator()
    {
        RuleFor(x => x.Xb001)
            .NotEmpty().WithMessage("ui.text.destinationcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.careercodecontainsspecialcharactersp.invalid");
        RuleFor(x => x.Xb002)
            .NotEmpty().WithMessage("ui.text.lasttwodigitsofitemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.thelasttwodigitsoftheitemnumberconta.invalid");
        RuleFor(x => x.OriginalXb001)
            .NotEmpty().WithMessage("ui.text.originaldestinationcannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originaldestinationcontainsspecialcharac.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetInvXb验证器。
/// </summary>
public sealed class TaktDtassetInvXbImportValidator : AbstractValidator<TaktDtassetInvXbImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetInvXbImportValidator()
    {
        RuleFor(x => x.Xb001)
            .NotEmpty().WithMessage("ui.text.destinationcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.careercodecontainsspecialcharactersp.invalid");
        RuleFor(x => x.Xb002)
            .NotEmpty().WithMessage("ui.text.lasttwodigitsofitemnocannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.thelasttwodigitsoftheitemnumberconta.invalid");
    }
}
