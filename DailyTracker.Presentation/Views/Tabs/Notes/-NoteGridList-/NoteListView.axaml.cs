using DailyTracker.Application.Notes.ViewModels.NoteListViewModel;

namespace DailyTracker.Views;

public sealed partial class NoteListView : Page, IPageWithViewModel
{
    public NoteListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NoteGridListViewModel ViewModel
    {
        get => (NoteGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NoteGridListViewModel), typeof(NoteListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        ViewModel ??= Ioc.Default.GetService<NoteGridListViewModel>();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        ViewModel.Unload();
    }
    public object PageViewModel => ViewModel;

}
