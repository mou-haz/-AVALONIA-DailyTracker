using DailyTracker.Application.Common.CommonViewModels.ListViewModels;

namespace DailyTracker.Controls;

public sealed class DataGridListControl : ContentControl
{
    public const string ListItemKey = "animationListContentGrid";

    #region ViewModel
    public ListViewModelBase ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<ListViewModelBase> ViewModelProperty = AvaloniaProperty.Register<DataGridListControl,ListViewModelBase>(nameof(ViewModel));
    #endregion

    #region SelectedItems
    public IList SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }
    public static readonly StyledProperty<IList> SelectedItemsProperty = AvaloniaProperty.Register<DataGridListControl,IList>(nameof(SelectedItems));
    #endregion

    #region SearchString
    public string SearchString
    {
        get => GetValue(SearchStringProperty);
        set => SetValue(SearchStringProperty, value);
    }

    public static readonly StyledProperty<string> SearchStringProperty =
        AvaloniaProperty.Register<DataGridListControl, string>(nameof(SearchString), string.Empty);

    #endregion
}