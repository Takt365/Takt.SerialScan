// ========================================
// 项目名称：节拍·Takt.SerialScan
// 命名空间：Takt.Scan.ViewModels
// 文件名称：TaktMasterDataViewModel.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：基础数据三页签（物料/仕向/运输方式）增删改、导入导出与上传下载 ViewModel。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Scan.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Scan.Localization;
using Takt.Scan.Controls;

namespace Takt.Scan.ViewModels;

/// <summary>
/// 基础数据。
/// </summary>
/// <remarks>
/// 新增与更新在对话框中录入；更新写入已选中行。导入、导出、上传、下载和模板都只使用 Excel。
/// </remarks>
public partial class TaktMasterDataViewModel : ObservableObject
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktDtassetInvMbService _materials;
    private readonly ITaktDtassetInvXbService _models;
    private readonly ITaktDtassetInvLbService _destinations;
    private readonly TaktDbConnectionViewModel _connection;
    private readonly ITaktAppStatusService _appStatus;
    private readonly TaktScanOutViewModel _scanOut;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktScanOperLogService _operLog;
    private bool _loaded;

    /// <summary>
    /// 物料分页。
    /// </summary>
    public TaktPagedSource<TaktDtassetInvMbDto> Materials { get; } = new();

    /// <summary>
    /// 仕向分页。
    /// </summary>
    public TaktPagedSource<TaktDtassetInvXbDto> Models { get; } = new();

    /// <summary>
    /// 运输方式分页。
    /// </summary>
    public TaktPagedSource<TaktDtassetInvLbDto> Destinations { get; } = new();

    private List<TaktDtassetInvMbDto> _materialsAll = [];
    private List<TaktDtassetInvXbDto> _modelsAll = [];
    private List<TaktDtassetInvLbDto> _destinationsAll = [];

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string QueryKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 选中物料。
    /// </summary>
    [ObservableProperty]
    public partial TaktDtassetInvMbDto? SelectedMaterial { get; set; }

    /// <summary>
    /// 物料表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateMaterialCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteMaterialCommand))]
    public partial int MaterialSelectedCount { get; set; }

    /// <summary>
    /// 物料表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedMaterials { get; set; } = new List<object>();

    /// <summary>
    /// 选中仕向。
    /// </summary>
    [ObservableProperty]
    public partial TaktDtassetInvXbDto? SelectedModel { get; set; }

    /// <summary>
    /// 仕向表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateModelCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteModelCommand))]
    public partial int ModelSelectedCount { get; set; }

    /// <summary>
    /// 仕向表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedModels { get; set; } = new List<object>();

    /// <summary>
    /// 选中运输方式。
    /// </summary>
    [ObservableProperty]
    public partial TaktDtassetInvLbDto? SelectedDestination { get; set; }

    /// <summary>
    /// 运输方式表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateDestinationCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteDestinationCommand))]
    public partial int DestinationSelectedCount { get; set; }

    /// <summary>
    /// 运输方式表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedDestinations { get; set; } = new List<object>();

    /// <summary>
    /// 物料原主键。
    /// </summary>
    /// <remarks>
    /// 空表示新增。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateMaterialCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteMaterialCommand))]
    public partial string MaterialOriginalKey { get; set; } = string.Empty;

    /// <summary>
    /// 物料品号。
    /// </summary>
    [ObservableProperty]
    public partial string MaterialPartNo { get; set; } = string.Empty;

    /// <summary>
    /// 物料品名。
    /// </summary>
    [ObservableProperty]
    public partial string MaterialPartName { get; set; } = string.Empty;

    /// <summary>
    /// 物料属性。
    /// </summary>
    [ObservableProperty]
    public partial string MaterialAttribute { get; set; } = string.Empty;

    /// <summary>
    /// 仕向原主键。
    /// </summary>
    /// <remarks>
    /// 空表示新增。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateModelCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteModelCommand))]
    public partial string ModelOriginalKey { get; set; } = string.Empty;

    /// <summary>
    /// 仕向。
    /// </summary>
    [ObservableProperty]
    public partial string ModelOrigin { get; set; } = string.Empty;

    /// <summary>
    /// 仕向品号最后两位。
    /// </summary>
    [ObservableProperty]
    public partial string ModelSuffix { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式原主键。
    /// </summary>
    /// <remarks>
    /// 空表示新增。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateDestinationCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteDestinationCommand))]
    public partial string DestinationOriginalKey { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式代码。
    /// </summary>
    [ObservableProperty]
    public partial string DestinationCode { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式名称。
    /// </summary>
    [ObservableProperty]
    public partial string DestinationName { get; set; } = string.Empty;

    /// <summary>
    /// 页内状态。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.readyselectrowstoupdateordelete.message";

    /// <summary>
    /// 当前页签。
    /// </summary>
    /// <remarks>
    /// 0=物料信息，1=仕向信息，2=运输方式。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(QueryCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetQueryCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    [NotifyCanExecuteChangedFor(nameof(UploadCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    public partial int SelectedTabIndex { get; set; }

    /// <summary>
    /// 忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NewMaterialCommand))]
    [NotifyCanExecuteChangedFor(nameof(NewModelCommand))]
    [NotifyCanExecuteChangedFor(nameof(NewDestinationCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateMaterialCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateModelCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateDestinationCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteMaterialCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteModelCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteDestinationCommand))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    [NotifyCanExecuteChangedFor(nameof(UploadCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 构造基础数据 ViewModel。
    /// </summary>
    /// <param name="materials">
    /// 物料服务。
    /// </param>
    /// <param name="models">
    /// 仕向服务。
    /// </param>
    /// <param name="destinations">
    /// 运输方式服务。
    /// </param>
    /// <param name="connection">
    /// 数据库连接。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏。
    /// </param>
    /// <param name="scanOut">
    /// 出库页，保存后失效下拉。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="operLog">
    /// 操作日志。
    /// </param>
    public TaktMasterDataViewModel(
        ITaktDtassetInvMbService materials,
        ITaktDtassetInvXbService models,
        ITaktDtassetInvLbService destinations,
        TaktDbConnectionViewModel connection,
        ITaktAppStatusService appStatus,
        TaktScanOutViewModel scanOut,
        ITaktRbacService rbac,
        ITaktDialogService dialogs,
        ITaktScanOperLogService operLog)
    {
        _materials = materials;
        _models = models;
        _destinations = destinations;
        _connection = connection;
        _appStatus = appStatus;
        _scanOut = scanOut;
        _rbac = rbac;
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _operLog = operLog ?? throw new ArgumentNullException(nameof(operLog));
    }

    /// <summary>
    /// 首次进入时刷新。
    /// </summary>
    public void EnsureLoaded()
    {
        if (_loaded || IsBusy)
            return;
        ReloadCore();
    }

    /// <summary>
    /// 刷新三张基础数据表。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadPerm))]
    private void Reload()
    {
        if (IsBusy)
            return;
        if (!_rbac.TryDemand(CurrentReloadPerm(), out var denyReload))
        {
            StatusText = denyReload;
            _appStatus.Set("ui.text.insufficientperms.message", denyReload);
            return;
        }

        ReloadCore();
    }

    /// <summary>
    /// 刷新三张基础数据表，不校验刷新按钮权限。
    /// </summary>
    /// <remarks>
    /// 首次进入页面由菜单权限打开后加载数据；刷新按钮仍单独校验当前页签刷新权限。
    /// </remarks>
    private void ReloadCore()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            RefreshAll(setStatus: true);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.refreshfailed.error" + ex.Message;
            _appStatus.Set("ui.text.basicdatarefreshfailed.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 从数据库重载并套用当前查询。
    /// </summary>
    /// <param name="setStatus">
    /// 为 true 时更新状态栏。
    /// </param>
    private void RefreshAll(bool setStatus)
    {
        _materialsAll = [.. _materials.GetDtassetInvMbListAsync(new TaktDtassetInvMbQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items.OrderBy(x => x.Mb001)];
        _modelsAll = [.. _models.GetDtassetInvXbListAsync(new TaktDtassetInvXbQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items.OrderBy(x => x.Xb001)];
        _destinationsAll = [.. _destinations.GetDtassetInvLbListAsync(new TaktDtassetInvLbQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items.OrderBy(x => x.Lb001)];
        ApplyQueryFilter();

        ClearMaterialForm();
        ClearModelForm();
        ClearDestinationForm();
        _loaded = true;
        if (!setStatus)
            return;

        StatusText = "ui.text.refreshedselectrowstoupdateordelete.message";
        _appStatus.Set("ui.text.basicdatahasbeenrefreshed.message", StatusText);
    }

    /// <summary>
    /// 按关键字查询基础数据。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQuery))]
    private void Query()
    {
        if (!_rbac.TryDemand(CurrentQueryPerm(), out var denyQuery))
        {
            StatusText = denyQuery;
            _appStatus.Set("ui.text.insufficientperms.message", denyQuery);
            return;
        }

        ApplyQueryFilter();
    }

    /// <summary>
    /// 清空关键字并重新查询基础数据。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReset))]
    private void ResetQuery()
    {
        if (!_rbac.TryDemand(CurrentResetPerm(), out var denyReset))
        {
            StatusText = denyReset;
            _appStatus.Set("ui.text.insufficientperms.message", denyReset);
            return;
        }

        QueryKeyword = string.Empty;
        ApplyQueryFilter();
    }

    /// <summary>
    /// 按关键字过滤三张表。
    /// </summary>
    private void ApplyQueryFilter()
    {
        var keyword = TaktKeyword.Canonical(QueryKeyword);
        if (!string.Equals(QueryKeyword, keyword, StringComparison.Ordinal))
            QueryKeyword = keyword;
        Materials.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _materialsAll
            : _materialsAll.Where(x =>
                Contains(x.Mb001, keyword) || Contains(x.Mb002, keyword) || Contains(x.Mb004, keyword)));
        Models.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _modelsAll
            : _modelsAll.Where(x =>
                Contains(x.Xb001, keyword) || Contains(x.Xb002, keyword)));
        Destinations.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _destinationsAll
            : _destinationsAll.Where(x =>
                Contains(x.Lb001, keyword) || Contains(x.Lb002, keyword)));
    }

    /// <summary>
    /// 忽略大小写包含。
    /// </summary>
    /// <param name="value">
    /// 原值。
    /// </param>
    /// <param name="keyword">
    /// 关键字。
    /// </param>
    /// <returns>
    /// 包含时为 true。
    /// </returns>
    private static bool Contains(string? value, string keyword)
        => TaktKeyword.Contains(value, keyword);

    /// <summary>
    /// 物料新增：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanNewMaterial))]
    private async Task NewMaterialAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionMaterialCreate, out var denyNew))
        {
            StatusText = denyNew;
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addnewmaterial.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.productnumber.label", string.Empty, isRequired: true),
                new TaktDialogField("ui.text.productname.label", string.Empty, isRequired: true),
                new TaktDialogField("ui.text.properties.label", "FERT", isReadOnly: true, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.addingmaterialhasbeencancelled.message";
            return;
        }

        ClearMaterialForm();
        MaterialPartNo = values[0];
        MaterialPartName = values[1];
        MaterialAttribute = "FERT";
        SaveMaterial();
    }

    /// <summary>
    /// 仕向新增：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanNewModel))]
    private async Task NewModelAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionModelCreate, out var denyNew))
        {
            StatusText = denyNew;
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.newmodel.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.officialcareer.label", string.Empty, isRequired: true),
                new TaktDialogField("ui.text.thelasttwodigitsoftheitemnumber.label", string.Empty, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.thenewmodelhasbeencancelled.message";
            return;
        }

        ClearModelForm();
        ModelOrigin = values[0];
        ModelSuffix = values[1];
        SaveModel();
    }

    /// <summary>
    /// 运输方式新增：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanNewDestination))]
    private async Task NewDestinationAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionDestCreate, out var denyNew))
        {
            StatusText = denyNew;
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addnewdestination.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.englishcode.label", string.Empty, isRequired: true),
                new TaktDialogField("ui.text.chinesename.label", string.Empty, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.thenewdestinationhasbeencancelled.message";
            return;
        }

        ClearDestinationForm();
        DestinationCode = values[0];
        DestinationName = values[1];
        SaveDestination();
    }

    /// <summary>
    /// 更新当前物料：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanUpdateMaterial))]
    private async Task UpdateMaterialAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionMaterialUpdate, out var denyUpdate))
        {
            StatusText = denyUpdate;
            _appStatus.Set("ui.text.insufficientperms.message", denyUpdate);
            return;
        }

        if (!CanUpdateMaterial() || TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey))
        {
            StatusText = "ui.text.pleaseselectthematerialtobeupdatedfirst.message";
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editmaterial.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.materialcode.message", MaterialOriginalKey, isReadOnly: true, isRequired: true),
                new TaktDialogField("ui.text.productname.label", MaterialPartName, isRequired: true),
                new TaktDialogField("ui.text.properties.label", "FERT", isReadOnly: true, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.editingofthematerialhasbeencancelled.message";
            return;
        }

        MaterialPartNo = MaterialOriginalKey;
        MaterialPartName = values[1];
        MaterialAttribute = "FERT";
        SaveMaterial();
    }

    /// <summary>
    /// 更新当前仕向：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanUpdateModel))]
    private async Task UpdateModelAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionModelUpdate, out var denyUpdate))
        {
            StatusText = denyUpdate;
            _appStatus.Set("ui.text.insufficientperms.message", denyUpdate);
            return;
        }

        if (!CanUpdateModel() || TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey))
        {
            StatusText = "ui.text.pleaseselectthemodelyouwanttoupdatefirst.message";
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editmodel.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.officialcareer.label", ModelOrigin, isReadOnly: true, isRequired: true),
                new TaktDialogField("ui.text.thelasttwodigitsoftheitemnumber.label", ModelSuffix, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.editingofmodelhasbeencancelled.message";
            return;
        }

        ModelOrigin = ModelOriginalKey;
        ModelSuffix = values[1];
        SaveModel();
    }

    /// <summary>
    /// 更新当前运输方式：对话框录入后写入数据库。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanUpdateDestination))]
    private async Task UpdateDestinationAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionDestUpdate, out var denyUpdate))
        {
            StatusText = denyUpdate;
            _appStatus.Set("ui.text.insufficientperms.message", denyUpdate);
            return;
        }

        if (!CanUpdateDestination() || TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey))
        {
            StatusText = "ui.text.pleaseselectthedestinationtoupdatefirst.message";
            return;
        }

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editdestination.message",
            new TaktDialogField[]
            {
                new TaktDialogField("ui.text.englishcode.label", DestinationCode, isReadOnly: true, isRequired: true),
                new TaktDialogField("ui.text.chinesename.label", DestinationName, isRequired: true)
            });
        if (values is null)
        {
            StatusText = "ui.text.editingofdestinationhasbeencancelled.message";
            return;
        }

        DestinationCode = DestinationOriginalKey;
        DestinationName = values[1];
        SaveDestination();
    }

    /// <summary>
    /// 删除当前物料。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteMaterial))]
    private async Task DeleteMaterialAsync()
    {
        var keys = TaktSelectedRows.OfType<TaktDtassetInvMbDto>(SelectedMaterials)
            .Select(x => (x.Mb001 ?? string.Empty).Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (keys.Count == 0 && !TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey))
            keys.Add(MaterialOriginalKey.Trim());

        await DeleteCurrentAsync(
            TaktPermCodes.ActionMaterialDelete,
            keys,
            "ui.text.material.message",
            MaterialPartNo,
            key => TryDelete(() => _materials.DeleteDtassetInvMbAsync(key).GetAwaiter().GetResult(), "ui.text.theitemhasbeendeleted.message"));
    }

    /// <summary>
    /// 删除当前仕向。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteModel))]
    private async Task DeleteModelAsync()
    {
        var keys = TaktSelectedRows.OfType<TaktDtassetInvXbDto>(SelectedModels)
            .Select(x => (x.Xb001 ?? string.Empty).Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (keys.Count == 0 && !TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey))
            keys.Add(ModelOriginalKey.Trim());

        await DeleteCurrentAsync(
            TaktPermCodes.ActionModelDelete,
            keys,
            "ui.text.officialcareer.label",
            ModelOrigin,
            key => TryDelete(() => _models.DeleteDtassetInvXbAsync(key).GetAwaiter().GetResult(), "ui.text.themodelhasbeendeleted.message"));
    }

    /// <summary>
    /// 删除当前运输方式。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteDestination))]
    private async Task DeleteDestinationAsync()
    {
        var keys = TaktSelectedRows.OfType<TaktDtassetInvLbDto>(SelectedDestinations)
            .Select(x => (x.Lb001 ?? string.Empty).Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (keys.Count == 0 && !TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey))
            keys.Add(DestinationOriginalKey.Trim());

        await DeleteCurrentAsync(
            TaktPermCodes.ActionDestDelete,
            keys,
            "ui.text.destination.label",
            DestinationCode,
            key => TryDelete(() => _destinations.DeleteDtassetInvLbAsync(key).GetAwaiter().GetResult(), "ui.text.thedestinationhasbeendeleted.message"));
    }

    /// <summary>
    /// 导入当前页签 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
        => await ImportOrUploadAsync(isUpload: false);

    /// <summary>
    /// 导出当前页签 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportAsync()
        => await ExportOrDownloadAsync(isDownload: false);

    /// <summary>
    /// 上传当前页签 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanUpload))]
    private async Task UploadAsync()
        => await ImportOrUploadAsync(isUpload: true);

    /// <summary>
    /// 下载当前页签 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadAsync()
        => await ExportOrDownloadAsync(isDownload: true);

    /// <summary>
    /// 保存物料。
    /// </summary>
    /// <remarks>
    /// 空主键校验新增权限，非空主键校验更新权限。
    /// </remarks>
    private void SaveMaterial()
    {
        if (IsBusy)
            return;
        var saveCode = TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey)
            ? TaktPermCodes.ActionMaterialCreate
            : TaktPermCodes.ActionMaterialUpdate;
        if (!_rbac.TryDemand(saveCode, out var denySave))
        {
            StatusText = denySave;
            _appStatus.Set("ui.text.insufficientperms.message", denySave);
            return;
        }

        IsBusy = true;
        var sw = Stopwatch.StartNew();
        var method = TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey) ? "NewMaterial" : "UpdateMaterial";
        var request = new
        {
            originalKey = MaterialOriginalKey,
            partNo = MaterialPartNo,
            partName = MaterialPartName,
            attribute = MaterialAttribute
        };
        try
        {
            var result = TrySave(() =>
            {
                if (TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey))
                    _materials.CreateDtassetInvMbAsync(new TaktDtassetInvMbCreateDto { Mb001 = MaterialPartNo, Mb002 = MaterialPartName, Mb004 = MaterialAttribute }).GetAwaiter().GetResult();
                else
                    _materials.UpdateDtassetInvMbAsync(new TaktDtassetInvMbUpdateDto { OriginalMb001 = MaterialOriginalKey, Mb001 = MaterialPartNo, Mb002 = MaterialPartName, Mb004 = MaterialAttribute }).GetAwaiter().GetResult();
            }, TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey) ? "ui.text.thematerialhasbeenadded.message" : "ui.text.thematerialhasbeenmodified.message");
            WriteMasterLog(method, request, result.Success, result.Message, (int)sw.ElapsedMilliseconds);
            StatusText = result.Message;
            _appStatus.Set(result.Success ? "ui.text.materialsavedsuccessfully.success" : "ui.text.materialsavingfailed.error", result.Message);
            if (!result.Success)
                return;

            RefreshAll(setStatus: false);
            StatusText = result.Message;
            _scanOut.InvalidateLookups();
        }
        catch (Exception ex)
        {
            WriteMasterLog(method, request, false, "ui.text.failedtosavematerial.error" + ex.Message, (int)sw.ElapsedMilliseconds, ex);
            StatusText = "ui.text.failedtosavematerial.error" + ex.Message;
            _appStatus.Set("ui.text.materialsavingfailed.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 保存仕向。
    /// </summary>
    /// <remarks>
    /// 空主键校验新增权限，非空主键校验更新权限。
    /// </remarks>
    private void SaveModel()
    {
        if (IsBusy)
            return;
        var saveCode = TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey)
            ? TaktPermCodes.ActionModelCreate
            : TaktPermCodes.ActionModelUpdate;
        if (!_rbac.TryDemand(saveCode, out var denySave))
        {
            StatusText = denySave;
            _appStatus.Set("ui.text.insufficientperms.message", denySave);
            return;
        }

        IsBusy = true;
        var sw = Stopwatch.StartNew();
        var method = TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey) ? "NewModel" : "UpdateModel";
        var request = new
        {
            originalKey = ModelOriginalKey,
            origin = ModelOrigin,
            suffix = ModelSuffix
        };
        try
        {
            var result = TrySave(() =>
            {
                if (TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey))
                    _models.CreateDtassetInvXbAsync(new TaktDtassetInvXbCreateDto { Xb001 = ModelOrigin, Xb002 = ModelSuffix }).GetAwaiter().GetResult();
                else
                    _models.UpdateDtassetInvXbAsync(new TaktDtassetInvXbUpdateDto { OriginalXb001 = ModelOriginalKey, Xb001 = ModelOrigin, Xb002 = ModelSuffix }).GetAwaiter().GetResult();
            }, TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey) ? "ui.text.themodelhasbeenadded.message" : "ui.text.themodelhasbeenmodified.message");
            WriteMasterLog(method, request, result.Success, result.Message, (int)sw.ElapsedMilliseconds);
            StatusText = result.Message;
            _appStatus.Set(result.Success ? "ui.text.modelsavedsuccessfully.success" : "ui.text.modelsavingfailed.error", result.Message);
            if (!result.Success)
                return;

            RefreshAll(setStatus: false);
            StatusText = result.Message;
            _scanOut.InvalidateLookups();
        }
        catch (Exception ex)
        {
            WriteMasterLog(method, request, false, "ui.text.failedtosavemodel.error" + ex.Message, (int)sw.ElapsedMilliseconds, ex);
            StatusText = "ui.text.failedtosavemodel.error" + ex.Message;
            _appStatus.Set("ui.text.modelsavingfailed.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 保存运输方式。
    /// </summary>
    /// <remarks>
    /// 空主键校验新增权限，非空主键校验更新权限。
    /// </remarks>
    private void SaveDestination()
    {
        if (IsBusy)
            return;
        var saveCode = TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey)
            ? TaktPermCodes.ActionDestCreate
            : TaktPermCodes.ActionDestUpdate;
        if (!_rbac.TryDemand(saveCode, out var denySave))
        {
            StatusText = denySave;
            _appStatus.Set("ui.text.insufficientperms.message", denySave);
            return;
        }

        IsBusy = true;
        var sw = Stopwatch.StartNew();
        var method = TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey) ? "NewDestination" : "UpdateDestination";
        var request = new
        {
            originalKey = DestinationOriginalKey,
            code = DestinationCode,
            name = DestinationName
        };
        try
        {
            var result = TrySave(() =>
            {
                if (TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey))
                    _destinations.CreateDtassetInvLbAsync(new TaktDtassetInvLbCreateDto { Lb001 = DestinationCode, Lb002 = DestinationName }).GetAwaiter().GetResult();
                else
                    _destinations.UpdateDtassetInvLbAsync(new TaktDtassetInvLbUpdateDto { OriginalLb001 = DestinationOriginalKey, Lb001 = DestinationCode, Lb002 = DestinationName }).GetAwaiter().GetResult();
            }, TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey) ? "ui.text.thedestinationhasbeenadded.message" : "ui.text.thedestinationhasbeenmodified.message");
            WriteMasterLog(method, request, result.Success, result.Message, (int)sw.ElapsedMilliseconds);
            StatusText = result.Message;
            _appStatus.Set(result.Success ? "ui.text.destinationsavedsuccessfully.success" : "ui.text.failedtosavedestination2.error", result.Message);
            if (!result.Success)
                return;

            RefreshAll(setStatus: false);
            StatusText = result.Message;
            _scanOut.InvalidateLookups();
        }
        catch (Exception ex)
        {
            WriteMasterLog(method, request, false, "ui.text.failedtosavedestination.error" + ex.Message, (int)sw.ElapsedMilliseconds, ex);
            StatusText = "ui.text.failedtosavedestination.error" + ex.Message;
            _appStatus.Set("ui.text.failedtosavedestination2.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 确认后删除当前页签选中行。
    /// </summary>
    /// <param name="permCode">
    /// 删除权限编码。
    /// </param>
    /// <param name="keys">
    /// 待删除主键。
    /// </param>
    /// <param name="label">
    /// 物料、仕向或运输方式。
    /// </param>
    /// <param name="displayKey">
    /// 提示用业务键。
    /// </param>
    /// <param name="delete">
    /// 删除委托。
    /// </param>
    private async Task DeleteCurrentAsync(
        string permCode,
        IReadOnlyList<string> keys,
        string label,
        string displayKey,
        Func<string, (bool Success, string Message)> delete)
    {
        if (IsBusy)
            return;
        if (!_rbac.TryDemand(permCode, out var denyDelete))
        {
            StatusText = denyDelete;
            _appStatus.Set("ui.text.insufficientperms.message", denyDelete);
            return;
        }

        if (keys.Count == 0)
        {
            StatusText = "ui.text.pleaseselectwhatyouwanttodeletefirst.message" + label + "。";
            return;
        }

        var confirm = keys.Count == 1
            ? "ui.text.confirmdeletion.confirm" + label + " " + (TaktStringHelper.IsNullOrWhiteSpace(displayKey) ? keys[0] : displayKey) + "ui.text.itcannotberecoveredafterdeletion.fragment"
            : "ui.text.confirmdeleteselected.confirm" + keys.Count + "ui.text.records.label" + label + "ui.text.thiscannotberecoveredafterdeletion.message";
        var ok = await _dialogs.ConfirmAsync(
            "ui.text.delete.label" + label,
            confirm,
            "ui.text.delete.label",
            "ui.text.cancel.label");
        if (!ok)
        {
            StatusText = "ui.text.undelete.message" + label + "。";
            return;
        }

        IsBusy = true;
        var sw = Stopwatch.StartNew();
        var method = label switch
        {
            "ui.text.officialcareer.label" => "DeleteModel",
            "ui.text.destination.label" => "DeleteDestination",
            _ => "DeleteMaterial"
        };
        var request = new { keys, label, displayKey };
        try
        {
            var deleted = 0;
            foreach (var key in keys)
            {
                var result = delete(key);
                if (!result.Success)
                {
                    WriteMasterLog(method, request, false, result.Message, (int)sw.ElapsedMilliseconds);
                    StatusText = result.Message;
                    _appStatus.Set(label + "ui.text.deletefailed.error", result.Message);
                    if (deleted > 0)
                        RefreshAll(setStatus: false);
                    return;
                }

                deleted++;
            }

            var message = keys.Count == 1 ? label + "ui.text.deleted.success" : "ui.text.deletedrecords.message" + keys.Count + "ui.text.records.label" + label + "。";
            WriteMasterLog(method, request, true, message, (int)sw.ElapsedMilliseconds);
            StatusText = message;
            _appStatus.Set(label + "ui.text.deletesuccessfully.success", message);
            RefreshAll(setStatus: false);
            StatusText = message;
            _scanOut.InvalidateLookups();
        }
        catch (Exception ex)
        {
            WriteMasterLog(method, request, false, "ui.text.delete.label" + label + "ui.text.failure.error" + ex.Message, (int)sw.ElapsedMilliseconds, ex);
            StatusText = "ui.text.delete.label" + label + "ui.text.failure.error" + ex.Message;
            _appStatus.Set(label + "ui.text.deletefailed.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 选择文件后导入或上传 Excel。
    /// </summary>
    /// <param name="isUpload">
    /// true=上传 Excel，false=导入 Excel。
    /// </param>
    /// <remarks>
    /// 导入 Excel 前先弹出导入窗，可下载模板或上传文件。
    /// </remarks>
    private async Task ImportOrUploadAsync(bool isUpload)
    {
        if (IsBusy)
            return;
        var permCode = isUpload ? CurrentUploadPerm() : CurrentImportPerm();
        if (!_rbac.TryDemand(permCode, out var deny))
        {
            StatusText = deny;
            _appStatus.Set("ui.text.insufficientperms.message", deny);
            return;
        }

        if (!isUpload && !await ShowMasterImportDialogAsync())
            return;

        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add(".xlsx");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSingleFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = isUpload ? "ui.text.uploadcanceled.message" : "ui.text.importcanceled2.message";
            return;
        }

        IsBusy = true;
        var sw = Stopwatch.StartNew();
        var method = isUpload ? "Upload" : "Import";
        var request = new { tab = SelectedTabIndex, path = file.Path, isUpload };
        try
        {
            var tab = CurrentTab();
            var result = tab switch
            {
                TaktMasterTab.Model => _models.ImportDtassetInvXbExcelAsync(file.Path, TaktDownloadName.Text).GetAwaiter().GetResult(),
                TaktMasterTab.Destination => _destinations.ImportDtassetInvLbExcelAsync(file.Path, TaktDownloadName.Text).GetAwaiter().GetResult(),
                _ => _materials.ImportDtassetInvMbExcelAsync(file.Path, TaktDownloadName.Text).GetAwaiter().GetResult()
            };
            WriteMasterLog(method, request, result.Success, result.Message, (int)sw.ElapsedMilliseconds);
            StatusText = result.Message;
            _appStatus.Set(result.Success ? (isUpload ? "ui.text.basicdatauploadedsuccessfully.success" : "ui.text.basicdataimportedsuccessfully.success") : (isUpload ? "ui.text.basicdatauploadfailed.error" : "ui.text.basicdataimportfailed.error"), result.Message);
            TaktImportSummary? summary = null;
            if (Takt.Models.Helpers.TaktTabularFileHelper.TryParseImportResult(result.Message, out var inserted, out var updated, out var errors, out var errorLines))
            {
                summary = new TaktImportSummary { Total = inserted + updated + errors, Inserted = inserted, Updated = updated, Errors = errors };
                summary.ErrorLines.AddRange(errorLines);
            }

            if (!result.Success)
            {
                if (summary is not null)
                {
                    await summary.ShowAsync(_dialogs, isUpload);
                    return;
                }

                await _dialogs.ShowErrorAsync(isUpload ? "ui.text.uploadfailed.error" : "ui.text.importfailed.error", result.Message);
                return;
            }

            RefreshAll(setStatus: false);
            StatusText = result.Message;
            _scanOut.InvalidateLookups();
            if (summary is not null)
                await summary.ShowAsync(_dialogs, isUpload);
            else
                await _dialogs.ShowInfoAsync(isUpload ? "ui.text.uploadresults.message" : "ui.text.importresults.message", result.Message);
        }
        catch (Exception ex)
        {
            WriteMasterLog(method, request, false, (isUpload ? "ui.text.uploadfailed2.error" : "ui.text.importfailed2.error") + ex.Message, (int)sw.ElapsedMilliseconds, ex);
            StatusText = (isUpload ? "ui.text.uploadfailed2.error" : "ui.text.importfailed2.error") + ex.Message;
            _appStatus.Set(isUpload ? "ui.text.basicdatauploadfailed.error" : "ui.text.basicdataimportfailed.error", StatusText);
            await _dialogs.ShowErrorAsync(isUpload ? "ui.text.uploadfailed.error" : "ui.text.importfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 弹出导入窗，处理模板下载；上传时返回 true。
    /// </summary>
    /// <returns>
    /// 用户点上传则为 true；取消则为 false。
    /// </returns>
    private async Task<bool> ShowMasterImportDialogAsync()
    {
        var tabName = CurrentTab() switch
        {
            TaktMasterTab.Material => "ui.text.material.message",
            TaktMasterTab.Model => "ui.text.officialcareer.label",
            _ => "ui.text.destination.label"
        };

        while (true)
        {
            var choice = await _dialogs.ShowImportAsync(
                "ui.text.import.label" + tabName,
                "ui.text.msgimportstepdownload.message\nui.text.msgimportstepfill.message");
            if (choice == TaktImportDialogChoice.DownloadTemplate)
            {
                await DownloadMasterImportTemplateAsync();
                continue;
            }

            if (choice == TaktImportDialogChoice.Upload)
                return true;

            StatusText = "ui.text.importcanceled2.message";
            return false;
        }
    }

    /// <summary>
    /// 下载当前页签的 Excel 导入模板。
    /// </summary>
    /// <remarks>
    /// 模板只含表头，不含数据行。空表也可下载。
    /// </remarks>
    private async Task DownloadMasterImportTemplateAsync()
    {
        var tab = CurrentTab();
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = tab switch
            {
                TaktMasterTab.Material => TaktDownloadName.Template("ui.text.materialinformation.title"),
                TaktMasterTab.Model => TaktDownloadName.Template("ui.text.modelinformation.title"),
                _ => TaktDownloadName.Template("ui.text.destination.label")
            },
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.templatedownloadcanceled.message";
            return;
        }

        try
        {
            switch (tab)
            {
                case TaktMasterTab.Model:
                    _models.ExportDtassetInvXbExcelAsync(file.Path, [], TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
                case TaktMasterTab.Destination:
                    _destinations.ExportDtassetInvLbExcelAsync(file.Path, [], TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
                default:
                    _materials.ExportDtassetInvMbExcelAsync(file.Path, [], TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
            }
            StatusText = "ui.text.templatedownloadsuccessful.success" + file.Path;
            _appStatus.Set("ui.text.basicdatatemplatedownloadedsuccessfully.success", StatusText);
            await _dialogs.ShowInfoAsync("ui.text.templatedownload.message", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.templatedownloadfailed2.error" + ex.Message;
            _appStatus.Set("ui.text.basicdatatemplatedownloadfailed.error", StatusText);
            await _dialogs.ShowErrorAsync("ui.text.templatedownloadfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 选择路径后导出或下载 Excel。
    /// </summary>
    /// <param name="isDownload">
    /// true=下载 Excel，false=导出 Excel。
    /// </param>
    /// <remarks>
    /// 导出先弹出全部(行数)、当前(行数)、取消。全部写出当前查询全量，当前写出本页。下载写出当前查询全量 Excel。建议文件名为页签名_yyyyMMddHHmmss。
    /// </remarks>
    private async Task ExportOrDownloadAsync(bool isDownload)
    {
        if (IsBusy)
            return;
        var permCode = isDownload ? CurrentDownloadPerm() : CurrentExportPerm();
        if (!_rbac.TryDemand(permCode, out var deny))
        {
            StatusText = deny;
            _appStatus.Set("ui.text.insufficientperms.message", deny);
            return;
        }

        var tab = CurrentTab();
        var count = tab switch
        {
            TaktMasterTab.Material => Materials.Count,
            TaktMasterTab.Model => Models.Count,
            _ => Destinations.Count
        };
        if (count == 0)
        {
            StatusText = "ui.text.pleasequerythedatafirstandthen.message" + (isDownload ? "ui.text.download2.message" : "ui.text.export2.message");
            await _dialogs.ShowInfoAsync(isDownload ? "ui.text.download.label" : "ui.text.export.label", StatusText);
            return;
        }

        var exportCurrent = false;
        if (!isDownload)
        {
            var currentCount = tab switch
            {
                TaktMasterTab.Material => Materials.PageItems.Count,
                TaktMasterTab.Model => Models.PageItems.Count,
                _ => Destinations.PageItems.Count
            };
            var choice = await _dialogs.ShowExportAsync(
                "ui.text.export.label",
                "ui.text.pleaseselecttheexportscope.required",
                count,
                currentCount);
            if (choice == TaktExportDialogChoice.Cancel)
            {
                StatusText = "ui.text.exportcanceled2.message";
                return;
            }

            exportCurrent = choice == TaktExportDialogChoice.Current;
            if (exportCurrent)
                count = currentCount;
            if (count == 0)
            {
                StatusText = "ui.text.therearenoexportablerecordsforthecurrentpage.message";
                await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
                return;
            }
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = tab switch
            {
                TaktMasterTab.Material => TaktDownloadName.Stamp("ui.text.materialinformation.title"),
                TaktMasterTab.Model => TaktDownloadName.Stamp("ui.text.modelinformation.title"),
                _ => TaktDownloadName.Stamp("ui.text.destination.label")
            },
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = isDownload ? "ui.text.downloadcanceled.message" : "ui.text.exportcanceled2.message";
            return;
        }

        IsBusy = true;
        try
        {
            switch (tab)
            {
                case TaktMasterTab.Model:
                    _models.ExportDtassetInvXbExcelAsync(
                        file.Path,
                        isDownload || !exportCurrent ? Models.AllItems : [.. Models.PageItems],
                        TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
                case TaktMasterTab.Destination:
                    _destinations.ExportDtassetInvLbExcelAsync(
                        file.Path,
                        isDownload || !exportCurrent ? Destinations.AllItems : [.. Destinations.PageItems],
                        TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
                default:
                    _materials.ExportDtassetInvMbExcelAsync(
                        file.Path,
                        isDownload || !exportCurrent ? Materials.AllItems : [.. Materials.PageItems],
                        TaktDownloadName.Text).GetAwaiter().GetResult();
                    break;
            }

            StatusText = (isDownload ? "ui.text.downloadsuccessful.success" : "ui.text.exportsuccessful.success") + count + "ui.text.records.fragment" + file.Path;
            _appStatus.Set(isDownload ? "ui.text.basicdatadownloadedsuccessfully.success" : "ui.text.basicdataexportedsuccessfully.success", StatusText);
            await _dialogs.ShowInfoAsync(
                isDownload ? "ui.text.downloadresults.message" : "ui.text.exportresults.message",
                StatusText);
        }
        catch (Exception ex)
        {
            StatusText = (isDownload ? "ui.text.downloadfailed2.error" : "ui.text.exportfailed2.error") + ex.Message;
            _appStatus.Set(isDownload ? "ui.text.basicdatadownloadfailed.error" : "ui.text.basicdataexportfailed.error", StatusText);
            await _dialogs.ShowErrorAsync(isDownload ? "ui.text.downloadfailed.error" : "ui.text.exportfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 当前页签。
    /// </summary>
    /// <returns>
    /// 物料、仕向或运输方式。
    /// </returns>
    private TaktMasterTab CurrentTab()
        => SelectedTabIndex switch
        {
            1 => TaktMasterTab.Model,
            2 => TaktMasterTab.Destination,
            _ => TaktMasterTab.Material
        };

    /// <summary>
    /// 当前页签查询权限。
    /// </summary>
    /// <returns>
    /// 当前页签查询权限标识。
    /// </returns>
    private string CurrentQueryPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelQuery,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestQuery,
            _ => TaktPermCodes.ActionMaterialQuery
        };

    /// <summary>
    /// 当前页签重置权限。
    /// </summary>
    /// <returns>
    /// 当前页签重置权限标识。
    /// </returns>
    private string CurrentResetPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelReset,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestReset,
            _ => TaktPermCodes.ActionMaterialReset
        };

    /// <summary>
    /// 当前页签刷新权限。
    /// </summary>
    /// <returns>
    /// 当前页签刷新权限标识。
    /// </returns>
    private string CurrentReloadPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelReload,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestReload,
            _ => TaktPermCodes.ActionMaterialReload
        };

    /// <summary>
    /// 当前页签更新权限。
    /// </summary>
    /// <returns>
    /// 当前页签更新权限标识。
    /// </returns>
    private string CurrentUpdatePerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelUpdate,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestUpdate,
            _ => TaktPermCodes.ActionMaterialUpdate
        };

    /// <summary>
    /// 当前页签导入权限。
    /// </summary>
    /// <returns>
    /// 当前页签导入权限标识。
    /// </returns>
    private string CurrentImportPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelImport,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestImport,
            _ => TaktPermCodes.ActionMaterialImport
        };

    /// <summary>
    /// 当前页签导出权限。
    /// </summary>
    /// <returns>
    /// 当前页签导出权限标识。
    /// </returns>
    private string CurrentExportPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelExport,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestExport,
            _ => TaktPermCodes.ActionMaterialExport
        };

    /// <summary>
    /// 当前页签上传权限。
    /// </summary>
    /// <returns>
    /// 当前页签上传权限标识。
    /// </returns>
    private string CurrentUploadPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelUpload,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestUpload,
            _ => TaktPermCodes.ActionMaterialUpload
        };

    /// <summary>
    /// 当前页签下载权限。
    /// </summary>
    /// <returns>
    /// 当前页签下载权限标识。
    /// </returns>
    private string CurrentDownloadPerm()
        => CurrentTab() switch
        {
            TaktMasterTab.Model => TaktPermCodes.ActionModelDownload,
            TaktMasterTab.Destination => TaktPermCodes.ActionDestDownload,
            _ => TaktPermCodes.ActionMaterialDownload
        };

    /// <summary>
    /// 选中物料后记录当前行。
    /// </summary>
    /// <param name="value">
    /// 选中行。
    /// </param>
    partial void OnSelectedMaterialChanged(TaktDtassetInvMbDto? value)
    {
        if (value is null)
            return;

        MaterialOriginalKey = value.Mb001 ?? string.Empty;
        MaterialPartNo = value.Mb001 ?? string.Empty;
        MaterialPartName = value.Mb002 ?? string.Empty;
        MaterialAttribute = value.Mb004 ?? string.Empty;
        StatusText = "ui.text.materialselected.message" + MaterialPartNo;
    }

    /// <summary>
    /// 选中仕向后记录当前行。
    /// </summary>
    /// <param name="value">
    /// 选中行。
    /// </param>
    partial void OnSelectedModelChanged(TaktDtassetInvXbDto? value)
    {
        if (value is null)
            return;

        ModelOriginalKey = value.Xb001 ?? string.Empty;
        ModelOrigin = value.Xb001 ?? string.Empty;
        ModelSuffix = value.Xb002 ?? string.Empty;
        StatusText = "ui.text.selectedmodel.message" + ModelOrigin;
    }

    /// <summary>
    /// 选中运输方式后记录当前行。
    /// </summary>
    /// <param name="value">
    /// 选中行。
    /// </param>
    partial void OnSelectedDestinationChanged(TaktDtassetInvLbDto? value)
    {
        if (value is null)
            return;

        DestinationOriginalKey = value.Lb001 ?? string.Empty;
        DestinationCode = value.Lb001 ?? string.Empty;
        DestinationName = value.Lb002 ?? string.Empty;
        StatusText = "ui.text.selecteddestination.message" + DestinationCode;
    }

    /// <summary>
    /// 清空物料当前行。
    /// </summary>
    private void ClearMaterialForm()
    {
        SelectedMaterial = null;
        MaterialOriginalKey = string.Empty;
        MaterialPartNo = string.Empty;
        MaterialPartName = string.Empty;
        MaterialAttribute = string.Empty;
    }

    /// <summary>
    /// 清空仕向当前行。
    /// </summary>
    private void ClearModelForm()
    {
        SelectedModel = null;
        ModelOriginalKey = string.Empty;
        ModelOrigin = string.Empty;
        ModelSuffix = string.Empty;
    }

    /// <summary>
    /// 清空运输方式当前行。
    /// </summary>
    private void ClearDestinationForm()
    {
        SelectedDestination = null;
        DestinationOriginalKey = string.Empty;
        DestinationCode = string.Empty;
        DestinationName = string.Empty;
    }

    /// <summary>
    /// 操作列编辑：需要更新权限。
    /// </summary>
    /// <returns>
    /// 具备更新权限时为 true。
    /// </returns>
    public bool CanEditRow()
    {
        if (_rbac.TryDemand(CurrentUpdatePerm(), out var deny))
            return true;
        StatusText = deny;
        _appStatus.Set("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 是否可导入。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备导入权限时为 true。
    /// </returns>
    private bool CanImport() => !IsBusy && _rbac.Has(CurrentImportPerm());

    /// <summary>
    /// 是否可导出。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备导出权限时为 true。
    /// </returns>
    private bool CanExport() => !IsBusy && _rbac.Has(CurrentExportPerm());

    /// <summary>
    /// 是否可上传。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备上传权限时为 true。
    /// </returns>
    private bool CanUpload() => !IsBusy && _rbac.Has(CurrentUploadPerm());

    /// <summary>
    /// 是否可下载。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备下载权限时为 true。
    /// </returns>
    private bool CanDownload() => !IsBusy && _rbac.Has(CurrentDownloadPerm());

    /// <summary>
    /// 是否可查询。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQuery() => _rbac.Has(CurrentQueryPerm());

    /// <summary>
    /// 是否可重置。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanReset() => _rbac.Has(CurrentResetPerm());

    /// <summary>
    /// 是否可按权限刷新。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadPerm() => _rbac.Has(CurrentReloadPerm());

    /// <summary>
    /// 是否可新增物料。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备新增权限时为 true。
    /// </returns>
    private bool CanNewMaterial()
        => !IsBusy && _rbac.Has(TaktPermCodes.ActionMaterialCreate);

    /// <summary>
    /// 是否可新增仕向。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备新增权限时为 true。
    /// </returns>
    private bool CanNewModel()
        => !IsBusy && _rbac.Has(TaktPermCodes.ActionModelCreate);

    /// <summary>
    /// 是否可新增运输方式。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备新增权限时为 true。
    /// </returns>
    private bool CanNewDestination()
        => !IsBusy && _rbac.Has(TaktPermCodes.ActionDestCreate);

    /// <summary>
    /// 是否可更新物料。
    /// </summary>
    /// <returns>
    /// 恰好选中 1 行物料、非忙碌且具备更新权限时为 true。
    /// </returns>
    private bool CanUpdateMaterial()
        => !IsBusy && MaterialSelectedCount == 1 && !TaktStringHelper.IsNullOrWhiteSpace(MaterialOriginalKey) && _rbac.Has(TaktPermCodes.ActionMaterialUpdate);

    /// <summary>
    /// 是否可更新仕向。
    /// </summary>
    /// <returns>
    /// 恰好选中 1 行仕向、非忙碌且具备更新权限时为 true。
    /// </returns>
    private bool CanUpdateModel()
        => !IsBusy && ModelSelectedCount == 1 && !TaktStringHelper.IsNullOrWhiteSpace(ModelOriginalKey) && _rbac.Has(TaktPermCodes.ActionModelUpdate);

    /// <summary>
    /// 是否可更新运输方式。
    /// </summary>
    /// <returns>
    /// 恰好选中 1 行运输方式、非忙碌且具备更新权限时为 true。
    /// </returns>
    private bool CanUpdateDestination()
        => !IsBusy && DestinationSelectedCount == 1 && !TaktStringHelper.IsNullOrWhiteSpace(DestinationOriginalKey) && _rbac.Has(TaktPermCodes.ActionDestUpdate);

    /// <summary>
    /// 是否可删除物料。
    /// </summary>
    /// <returns>
    /// 已选中物料、非忙碌且具备删除权限时为 true。
    /// </returns>
    private bool CanDeleteMaterial()
        => !IsBusy && MaterialSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionMaterialDelete);

    /// <summary>
    /// 是否可删除仕向。
    /// </summary>
    /// <returns>
    /// 已选中仕向、非忙碌且具备删除权限时为 true。
    /// </returns>
    private bool CanDeleteModel()
        => !IsBusy && ModelSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionModelDelete);

    /// <summary>
    /// 是否可删除运输方式。
    /// </summary>
    /// <returns>
    /// 已选中运输方式、非忙碌且具备删除权限时为 true。
    /// </returns>
    private bool CanDeleteDestination()
        => !IsBusy && DestinationSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionDestDelete);

    /// <summary>
    /// 写入基础数据新增、编辑、导入或上传的完整操作日志。
    /// </summary>
    /// <param name="method">
    /// 操作方法名。
    /// </param>
    /// <param name="request">
    /// 入参对象。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="message">
    /// 结果文案。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="exception">
    /// 失败异常。
    /// </param>
    private void WriteMasterLog(
        string method,
        object request,
        bool success,
        string message,
        int elapsedMs,
        Exception? exception = null)
    {
        _operLog.Write("master", method, JsonConvert.SerializeObject(request, JsonOptions), JsonConvert.SerializeObject(new { success, message }, JsonOptions), success ? string.Empty : message, success, elapsedMs, true, _connection.InitDb, exception);
    }

    /// <summary>
    /// 执行保存并转成结果。
    /// </summary>
    /// <param name="save">
    /// 保存动作。
    /// </param>
    /// <param name="message">
    /// 成功消息。
    /// </param>
    /// <returns>
    /// 保存结果。
    /// </returns>
    private static (bool Success, string Message) TrySave(Action save, string message)
    {
        try
        {
            save();
            return (true, message);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// 执行删除并转成结果。
    /// </summary>
    /// <param name="delete">
    /// 删除动作。
    /// </param>
    /// <param name="message">
    /// 成功消息。
    /// </param>
    /// <returns>
    /// 删除结果。
    /// </returns>
    private static (bool Success, string Message) TryDelete(Action delete, string message)
    {
        try
        {
            delete();
            return (true, message);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}

