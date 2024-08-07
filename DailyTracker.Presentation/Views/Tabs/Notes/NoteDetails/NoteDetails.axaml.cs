using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notes.ViewModels;
using DailyTracker.Domain;

namespace DailyTracker.Views;

public sealed partial class NoteDetails : UserControl
{
    public NoteDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NoteDetailsViewModel ViewModel
    {
        get => (NoteDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NoteDetailsViewModel), typeof(NoteDetails), new PropertyMetadata(null));
    #endregion

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement button)
        {
            auxillaryFlyout ??= new Flyout()
            {
                Content = new AuxillayPanel()
                {
                    ViewModel = await GetViewModelAsync()
                }
            };

            auxillaryFlyout.ShowAt(button, new FlyoutShowOptions()
            {
                Placement = FlyoutPlacementMode.LeftEdgeAlignedTop,
            });
        }
    }

    private Flyout auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<NoteModel, NoteEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<NoteModel, NoteEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<NoteModel, NoteEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(ViewModel.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}