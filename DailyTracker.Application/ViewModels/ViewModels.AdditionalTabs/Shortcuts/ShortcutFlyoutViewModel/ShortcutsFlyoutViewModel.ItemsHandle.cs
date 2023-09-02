using FileAttributes = System.IO.FileAttributes;

namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutFlyoutViewModel
{
    [RelayCommand(CanExecute = nameof(CanGetChildrenCommand),IncludeCancelCommand =true)]
    private async Task OnGetChildren(ShortcutModel ItemModel, CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            ExecuteAddChildrenToTree(ItemModel, cancellationToken),
            "تحميل الاختصارات الفرعية",
            GetChildrenCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteAddChildrenToTree(ShortcutModel ItemModel, CancellationToken cancellationToken)
    {
        var items = await _mediator.CreateStream(
            new GetShortcutChildrenStreamQuery<ShortcutModel>(ItemModel.Id, _ => new ShortcutModel(_) { HasHiddenChildren = _.Shortcuts.Any() }), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => ItemModel.Shortcuts = new(items))
            .ConfigureAwait(false);
    }

    private bool CanGetChildrenCommand(ShortcutModel ItemModel)
    {
        return ItemModel.HasHiddenChildren;
    }

    [RelayCommand(CanExecute = nameof(CanDeleteSelectionCommand), IncludeCancelCommand = true)]
    private async Task OnDeleteSelection(IList<object> _selectedItems, CancellationToken token = default)
    {
        var selectedItems = _selectedItems?.Cast<ShortcutModel>();
        if (selectedItems.IsNullOrEmpty())
        {
            return;
        }

        await DecorateTask(ExecuteItemsDeletion(selectedItems, token),
            $"{Resources.DeletingMsg} {selectedItems.Count()} اختصارات",
            DeleteSelectionCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteItemsDeletion(IEnumerable<ShortcutModel> selectedItems, CancellationToken cancellationToken)
    {
        var titleSummary = string.Join('\n', selectedItems.Select(model => model.Name));
        var _toDelete = selectedItems.Select(_ => _.GetBaseEntity()).ToArray();

        var ConfirmDelete = await _dialogService.ShowAsync(Resources.ConfirmDeleteTitle,
            $"{Resources.ConfirmDeleteMsg} \r\n {titleSummary}",
            Resources.ConfirmPosResponse,
            Resources.ConfirmNegResponse).ConfigureAwait(false);

        if (!ConfirmDelete.Value)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        await _mediator.Send(
            new DeleteEntitiesCommand<ShortcutEntity>(_toDelete),
            cancellationToken).ConfigureAwait(false);
    }

    private bool CanDeleteSelectionCommand(IList<object> SelectedItems)
    {
        return !SelectedItems.IsNullOrEmpty();
    }

    [RelayCommand(CanExecute = nameof(CanOpenShortcut), IncludeCancelCommand = true)]
    private async Task OnOpenShortcut(ShortcutModel shortcut, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RunShortcutCommand(shortcut.Id), cancellationToken).ConfigureAwait(false);
    }

    private bool CanOpenShortcut(ShortcutModel shortcut)
    {
        return shortcut.ProcessId != 0;
    }

    private bool CanExtractShortcut(IList<object> selectedShortcuts)
    {
        return selectedShortcuts.SafeCount() <= 1;
    }

    [RelayCommand(CanExecute = nameof(CanExtractShortcut), IncludeCancelCommand = true)]
    private async Task OnExtractShortcuts(IList<object> selectedShortcuts, CancellationToken cancellationToken)
    {
        await DecorateTask(
            ExecuteShortcutsExtraction(selectedShortcuts, cancellationToken),
            "استخراج الاختصارات من المجلد",
            ExtractShortcutsCancelCommand).ConfigureAwait(false);
    }

    private async Task<ShortcutModel> ExecuteShortcutsExtraction(IList<object> selectedShortcuts, CancellationToken cancellationToken)
    {
        var getHidden = await GetHiddenRequest().ConfigureAwait(false);
        var folderBrowser = await FileFolderPickerService.PickFolderAsync().ConfigureAwait(false);
        var depthLevel = await GetDepthLevel().ConfigureAwait(false);

        var selected = selectedShortcuts?.Cast<ShortcutModel>().FirstOrDefault();
        var parent_id = selected?.Id ?? null;
        var process = selected?.ProcessId ?? null;

        var toInsert = await MapPathAsync(folderBrowser.Path, getHidden, Convert.ToInt32(depthLevel), parent_id, process,cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(
            new InsertEntityCommand<ShortcutEntity>(toInsert.GetBaseEntity()), cancellationToken)
            .ConfigureAwait(false);

        return toInsert;
    }

    private async Task<bool> GetHiddenRequest()
    {
        var getHiddenRequest = await _dialogService.ShowAsync(Resources.NotificationTitle,
            Resources.HiddenFolderAddQuery,
            Resources.ConfirmPosResponse,
            Resources.ConfirmNegResponse)
            .ConfigureAwait(false);

        if (!getHiddenRequest.IsOk)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        return getHiddenRequest.Value;
    }

    private async Task<double> GetDepthLevel()
    {
        var levelRequest = await _dialogService.InputDigitDialogAsync(
             Resources.ToAddFolderLevelsQuery,
             "",
             1,
             Resources.ConfirmPosResponse,
             Resources.ConfirmNegResponse)
            .ConfigureAwait(false);

        if (!levelRequest.IsOk)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        return levelRequest.Value;
    }

    private ShortcutModel MapPath(string path, bool hidden, int level, long? parent_id, long? process_id)
    {
        var tempDirectory = new DirectoryInfo(path);

        if (!tempDirectory.Exists)
        {
            return null;
        }

        var Parent = new ShortcutModel()
        {
            Name = tempDirectory.Name,
            Info = tempDirectory.FullName,
            ParentId = parent_id,
            ProcessId = process_id,
        };

        if (level > 0)
        {
            DirectoryInfo[] subDirs = null;

            subDirs = tempDirectory.GetDirectories()
                .Where(s => s.Attributes.HasFlag(FileAttributes.Hidden) == hidden)
                .Where(s => s.Attributes.HasFlag(FileAttributes.Directory))
                .Where(s => !s.Attributes.HasFlag(FileAttributes.System))
                .Where(s => !s.Attributes.HasFlag(FileAttributes.ReadOnly)).ToArray();

            Parent.Shortcuts ??= new ObservableCollection<ShortcutModel>();

            foreach (var subDir in subDirs)
            {
                Parent.Shortcuts.Add(MapPath(subDir.FullName, hidden, level - 1, Parent.Id, Parent.ProcessId));
            }
        }
        return Parent;
    }

    private async Task<ShortcutModel> MapPathAsync(string path, bool hidden, int level, long? parent_id, long? process_id,CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var tempDirectory = new DirectoryInfo(path);

        if (!tempDirectory.Exists)
        {
            return null;
        }

        var Parent = new ShortcutModel()
        {
            Name = tempDirectory.Name,
            Info = tempDirectory.FullName,
            ParentId = parent_id,
            ProcessId = process_id,
        };

        if (level <= 0)
        {
            return Parent;
        }

        var subDirs = tempDirectory.GetDirectories()
            .Where(s => s.Attributes.HasFlag(FileAttributes.Hidden) == hidden)
            .Where(s => s.Attributes.HasFlag(FileAttributes.Directory))
            .Where(s => !s.Attributes.HasFlag(FileAttributes.System))
            .Where(s => !s.Attributes.HasFlag(FileAttributes.ReadOnly));

        Parent.Shortcuts ??= new ObservableCollection<ShortcutModel>();

        foreach (var subDir in subDirs)
        {
            Parent.Shortcuts.Add(
                await MapPathAsync(subDir.FullName, hidden, level - 1, Parent.Id, Parent.ProcessId, cancellationToken)
                .ConfigureAwait(false));
        }
        return Parent;
    }

    public int GetShortcutChildrenCount(ShortcutModel model)
    {
        var children = model.Shortcuts.Select(GetShortcutChildrenCount).Sum();

        return children > 0 ? children : model.Shortcuts.SafeCount();
    }
}