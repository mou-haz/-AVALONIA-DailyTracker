using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Todos.Models.TodoModel;
using DailyTracker.Application.Todos.ViewModels.TodoDetailsViewModel;
using DailyTracker.Domain;

namespace DailyTracker.Views;

public sealed partial class TodoDetails : UserControl
{
    public TodoDetails()
    {
        //tags section at bottom
        //vertical timeline (similar to compablepoints source? )
        //todo home
        //datetime control (respond to changes by keyboard or even have an overly input)
        InitializeComponent();
    }

    #region ViewModel
    public TodoDetailsViewModel ViewModel
    {
        get => (TodoDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoDetailsViewModel), typeof(TodoDetails), new PropertyMetadata(null));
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

            auxillaryFlyout.ShowAt(button,new FlyoutShowOptions()
            {
                Placement = FlyoutPlacementMode.LeftEdgeAlignedTop,
            });
        }
    }

    private Flyout auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<TodoModel, TodoEntity> auxillaryViewModel;
    
    async Task<GenericAuxillaryViewModel<TodoModel, TodoEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<TodoModel, TodoEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(ViewModel.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}