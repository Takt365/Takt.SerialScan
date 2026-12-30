// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetScannerAllValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetScannerAll 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetScannerAll验证器。
/// </summary>
public sealed class TaktDtassetScannerAllCreateValidator : AbstractValidator<TaktDtassetScannerAllCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetScannerAllCreateValidator()
    {
        RuleFor(x => x.InSerial)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.InDate)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.InQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.OutInvoice)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.OutDesc)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSerial)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.OutDate)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OutQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.Ogion)
            .MaximumLength(20).WithMessage("ui.text.n2016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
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
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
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
/// 更新TaktDtassetScannerAll验证器。
/// </summary>
public sealed class TaktDtassetScannerAllUpdateValidator : AbstractValidator<TaktDtassetScannerAllUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetScannerAllUpdateValidator()
    {
        RuleFor(x => x.InSerial)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.InDate)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.InQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.OutInvoice)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.OutDesc)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSerial)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.OutDate)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OutQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.Ogion)
            .MaximumLength(20).WithMessage("ui.text.n2016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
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
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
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
        RuleFor(x => x.OriginalInSerial)
            .NotEmpty().WithMessage("ui.text.originalinboundserialnocannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalinboundserialnocontainsspecialch.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetScannerAll验证器。
/// </summary>
public sealed class TaktDtassetScannerAllImportValidator : AbstractValidator<TaktDtassetScannerAllImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetScannerAllImportValidator()
    {
        RuleFor(x => x.InSerial)
            .NotEmpty().WithMessage("ui.text.inboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.warehousingserialnumbercontainsspeci.invalid");
        RuleFor(x => x.InDate)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inbounddatecontainsspecialcharacters.invalid");
        RuleFor(x => x.InQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n03.message");
        RuleFor(x => x.OutInvoice)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.OutDesc)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundtransportationmethodcodecont.invalid");
        RuleFor(x => x.OutSerial)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.OutDate)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OutQty)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.Ogion)
            .MaximumLength(20).WithMessage("ui.text.n2016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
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
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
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
