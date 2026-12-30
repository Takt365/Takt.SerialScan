// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetScannerInValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetScannerIn 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetScannerIn验证器。
/// </summary>
public sealed class TaktDtassetScannerInCreateValidator : AbstractValidator<TaktDtassetScannerInCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetScannerInCreateValidator()
    {
        RuleFor(x => x.In001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.In002)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.In003)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.In004)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.In005)
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundexpansionfieldcontainsspecial.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostipcontainsspecialcharacte.invalid");
        RuleFor(x => x.InHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostmaccontainsspecialcharact.invalid");
        RuleFor(x => x.InUser)
            .MaximumLength(20).WithMessage("ui.text.n2013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundusercontainsspecialcharacters.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetScannerIn验证器。
/// </summary>
public sealed class TaktDtassetScannerInUpdateValidator : AbstractValidator<TaktDtassetScannerInUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetScannerInUpdateValidator()
    {
        RuleFor(x => x.In001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.In002)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.In003)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.In004)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.In005)
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundexpansionfieldcontainsspecial.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostipcontainsspecialcharacte.invalid");
        RuleFor(x => x.InHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostmaccontainsspecialcharact.invalid");
        RuleFor(x => x.InUser)
            .MaximumLength(20).WithMessage("ui.text.n2013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundusercontainsspecialcharacters.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
        RuleFor(x => x.OriginalIn002)
            .NotEmpty().WithMessage("ui.text.originalinboundserialnocannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalinboundserialnocontainsspecialch.invalid");
        RuleFor(x => x.OriginalIn004)
            .NotEmpty().WithMessage("ui.text.originalintermediateserialnocannotbeempt.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalintermediateserialnocontainsspec.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetScannerIn验证器。
/// </summary>
public sealed class TaktDtassetScannerInImportValidator : AbstractValidator<TaktDtassetScannerInImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetScannerInImportValidator()
    {
        RuleFor(x => x.In001)
            .NotEmpty().WithMessage("ui.text.inbounddatecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.In002)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.In003)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.In004)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.In005)
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundexpansionfieldcontainsspecial.invalid");
        RuleFor(x => x.InSysUid)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundsystemidentificationcontainss.invalid");
        RuleFor(x => x.InHostName)
            .MaximumLength(20).WithMessage("ui.text.n2014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostnamecontainsspecialcharac.invalid");
        RuleFor(x => x.InHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostipcontainsspecialcharacte.invalid");
        RuleFor(x => x.InHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundhostmaccontainsspecialcharact.invalid");
        RuleFor(x => x.InUser)
            .MaximumLength(20).WithMessage("ui.text.n2013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inboundusercontainsspecialcharacters.invalid");
        RuleFor(x => x.InDateTime)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.storagetimecontainsspecialcharacters.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
    }
}
