using DailyTracker.Application.Process.ViewModel.ProcessDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessDetails : UserControl
{
    public ProcessDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ProcessDetailsViewModel ViewModel
    {
        get => (ProcessDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ProcessDetailsViewModel), typeof(ProcessDetails), new PropertyMetadata(null));
    #endregion

}