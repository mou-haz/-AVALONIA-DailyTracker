// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

using DailyTracker.Application.Notes.ViewModels.NoteListViewModel;

namespace DailyTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class NoteList : UserControl
{
    public NoteList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public NoteGridListViewModel ViewModel
    {
        get => (NoteGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(NoteGridListViewModel), typeof(NoteList), new PropertyMetadata(null));
    #endregion

}
