using System.Threading;

namespace DailyTracker.Application.ViewModels;

public sealed partial class NoteDetailsViewModel : GenericDetailsViewModel<NotesModel, NoteEntity>
{
    public override string ViewName => Resources.Notes;

    public NoteDetailsViewModel(ICommonServices commonServices) : base(commonServices)
    {
    }

    protected async override Task<NoteEntity> GetEntityById(long Id, CancellationToken cancellationToken)
    {
        return await _mediator.CreateStream(
            new GetEntitiesStreamQuery<NoteEntity>(
                new BaseRequestConfig<NoteEntity>(
                    Where: _ => _.Id == Id,
                    Take: 1,
                    AdditionalConfig: new NoteAdditionalConfig(IncludeNotepoints: true))),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    #region NotepointsCommands

    [RelayCommand]
    private void OnInitNotepoint()
    {
        EditableItem.Notepoints.Add(new()
        {
            NoteId = EditableItem.Id,
            Datetime = DateTime.Now,
            Value = 0
        });
    }

    [RelayCommand(CanExecute = nameof(CanDeleteCheckpoints))]
    private void OnDeleteNotepoint(IList<object> selectedNotepoints)
    {
        EditableItem.Notepoints = EditableItem.Notepoints.Except(selectedNotepoints.Cast<NotePointModel>()).AsObservableCollection();
        DeleteNotepointCommand.NotifyCanExecuteChanged();
    }

    private bool CanDeleteCheckpoints(IList<object> selectedNotepoints) =>
        !selectedNotepoints.IsNullOrEmptyAs<NotePointModel>();

    [RelayCommand]
    private void OnSelectionChanged()
    {
        DeleteNotepointCommand.NotifyCanExecuteChanged();
    }

    #endregion

    #region EncryptionDecryption Methods
    private async Task<byte[]> GetValidCipherKey()
    {
        var Key = await GetCipherKey().ConfigureAwait(false);

        if (Key.Length < 20 || Key.Length > 32)
        {
            var EncryptRequest = await _dialogService.ShowAsync(
                Resources.NotificationTitle,
                Resources.EncryptSelectPasswordInvalidKeyMessage,
                Resources.ConfirmPosResponse,
                Resources.ConfirmNegResponse).ConfigureAwait(false);

            if (!EncryptRequest.IsOk || !EncryptRequest.Value)
            {
                throw new OperationCanceledException(Resources.CancelledByUser);
            }

            return await GetValidCipherKey().ConfigureAwait(false);
        }
        return Key;
    }

    private async Task<byte[]> GetCipherKey()
    {
        var tempKeyRequest = await _dialogService.InputStringDialogAsync(
                    Resources.NotificationTitle,
                    Resources.EncryptSelectPasswordMessage,
                    "",
                    Resources.ConfirmPosResponse,
                    Resources.ConfirmNegResponse).ConfigureAwait(false);

        if (!tempKeyRequest.IsOk)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        return Encoding.UTF8.GetBytes(tempKeyRequest.Value);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task Encrypt(CancellationToken cancellationToken)
    {
        await DecorateTask(
            ExecuteNoteEncryption(cancellationToken),
            Resources.EncryptNotesOperation,
            EncryptCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteNoteEncryption(CancellationToken cancellationToken)
    {
        var Key = await GetValidCipherKey().ConfigureAwait(false);

        var _encryptedNote = Convert.ToBase64String(
            await HelperMethods.TopEncrypt(
                $@"{EditableItem.Note}",
                new KeyIVPair(Key, Key.Reverse().ToArray()))
            .ConfigureAwait(false));

        await DispatcherService.InvokeAsync(() => EditableItem.Note = _encryptedNote)
            .ConfigureAwait(false);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task Decrypt(CancellationToken cancellationToken)
    {
        await DecorateTask(
            ExecuteNoteDecryption(cancellationToken),
            Resources.DecryptNotesOperation,
            DecryptCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteNoteDecryption(CancellationToken cancellationToken)
    {
        var Key = await GetValidCipherKey().ConfigureAwait(false);

        var _decryptedNote = await HelperMethods.Decrypt(
                Convert.FromBase64String($@"{EditableItem.Note}"),
                new Tuple<byte[], byte[]>(Key, Key.Reverse().ToArray()))
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => EditableItem.Note = _decryptedNote)
            .ConfigureAwait(false);
    }
    #endregion

    public async override Task CancelItemSelection()
    {
        await base.CancelItemSelection().ConfigureAwait(false);

        foreach (var notePoint in Item.Notepoints)
        {
            notePoint.UpdateId();
        }
    }

    protected async override Task<IEnumerable<string>> GetSuggested(string propertyName, string propertyCurrentValue)
    {
        return propertyName switch
        {
            var e when e == nameof(NotepointEntity.Description) =>
            await _mediator.CreateStream(new GetEntitiesAsStreamQuery<NotepointEntity, string>(
                new SelectorRequestConfig<NotepointEntity, string>(
                    Where: _ => _.Description.ToLower().Contains(propertyCurrentValue.ToLower()),
                    Select: _ => _.Description),
                false))
            .ToListAsync()
            .ConfigureAwait(false),

            _ => await base.GetSuggested(propertyName, propertyCurrentValue).ConfigureAwait(false)
        };
    }
}