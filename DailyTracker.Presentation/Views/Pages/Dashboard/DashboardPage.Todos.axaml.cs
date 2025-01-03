using DailyTracker.Application.Dashboard.TodosDashboard;

namespace DailyTracker.Views;

public sealed partial class TodosDashboardPage : UserControl, IPageWithViewModel
{
    public TodosDashboardPage()
    {
        InitializeComponent();
    }

    public bool IsMini
    {
        get => GetValue(IsMiniProperty);
        set => SetValue(IsMiniProperty, value);
    }

    public static readonly StyledProperty<bool> IsMiniProperty = AvaloniaProperty.Register<TodosDashboardPage, bool>(
        nameof(IsMini));

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsMiniProperty)
        {
            var isMini = change.NewValue is true;
            mainGrid.ColumnDefinitions = ColumnDefinitions.Parse(isMini ? "*,*" : "3*,5*");
        }
        
        base.OnPropertyChanged(change);
    }

    public object PageViewModel => DataContext;

    public Task SetViewModel(object viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModel(viewModel), DispatcherPriority.Send);
        }

        if (viewModel is not TodosDashboardViewModel _TodosDashboardViewModel)
        {
            return Task.CompletedTask;
        }

        DataContext = _TodosDashboardViewModel;
        return Task.CompletedTask;
    }
}