using DailyTracker.Application.Shortcut.Shortcuts.ShortcutListViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutDataGridList : UserControl
{
    public ShortcutDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public ShortcutDataGridListViewModel ViewModel
    {
        get => (ShortcutDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(ShortcutDataGridListViewModel), typeof(ShortcutDataGridList), new PropertyMetadata(null));
    #endregion

}
