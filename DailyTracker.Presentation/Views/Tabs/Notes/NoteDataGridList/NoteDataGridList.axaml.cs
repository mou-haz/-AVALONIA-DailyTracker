using DailyTracker.Application.Notes.ViewModels.NoteListViewModel;

namespace DailyTracker.Views;

public sealed partial class NoteDataGridList : UserControl
{
    public NoteDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public NoteDataGridListViewModel ViewModel
    {
        get => (NoteDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(NoteDataGridListViewModel), typeof(NoteDataGridList), new PropertyMetadata(null));
    #endregion

}
