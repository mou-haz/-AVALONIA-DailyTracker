using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Controls;

public sealed partial class DataGridListControl : ContentControl
{
    public const string ListItemKey = "animationListContentGrid";
    
    private TreeDataGrid dataGrid;
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        dataGrid = e.NameScope.Find<TreeDataGrid>("dataGrid");

        if (dataGrid is null)
        {
            return;
        }
        
        dataGrid.PropertyChanged += (_, args) =>
        {
            if (args.Property.Name != nameof(TreeDataGrid.Source) || dataGrid.RowSelection is null)
            {
                return;
            }

            dataGrid.RowSelection.PropertyChanged += (_, eventArgs) =>
            {
                if (eventArgs.PropertyName != nameof(dataGrid.RowSelection.SelectedItem))
                {
                    return;
                }

                SelectedItems = dataGrid?.RowSelection?.SelectedItems?.AsList();

                if (ViewModel is not null)
                {
                    ViewModel.SelectedItem = dataGrid?.RowSelection?.SelectedItem;
                    ViewModel.SelectionChangedCommand.TryExecute();
                }
            };
        };
    }
    
    #region ViewModel
    public ListViewModelBase? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<ListViewModelBase?> ViewModelProperty =
        AvaloniaProperty.Register<DataGridListControl, ListViewModelBase?>(nameof(ViewModel));
    #endregion
    
    #region CountLabel
    public string CountLabel
    {
        get => GetValue(CountLabelProperty);
        set => SetValue(CountLabelProperty, value);
    }
    
    public static readonly StyledProperty<string> CountLabelProperty =
        AvaloniaProperty.Register<DataGridListControl, string>(
            nameof(CountLabel),
            string.Empty);
    #endregion

    #region HeaderFoot
    public object HeaderFoot
    {
        get => GetValue(HeaderFootProperty);
        set => SetValue(HeaderFootProperty, value);
    }
    
    public static readonly StyledProperty<object> HeaderFootProperty =
        AvaloniaProperty.Register<DataGridListControl, object>(
            nameof(HeaderFoot));
    #endregion

    #region Summaries
    //TODO: don't use default value here, as it seems to be used for all controls ?!
    public CustomUIElementCollection Summaries
    {
        get => GetValue(SummariesProperty);
        set => SetValue(SummariesProperty, value);
    }

    public static readonly StyledProperty<CustomUIElementCollection> SummariesProperty =
        AvaloniaProperty.Register<DataGridListControl, CustomUIElementCollection>(
            nameof(Summaries));
    #endregion

    #region SelectedItems
    public IList SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }
    public static readonly StyledProperty<IList> SelectedItemsProperty =
        AvaloniaProperty.Register<DataGridListControl,IList>(nameof(SelectedItems));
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

    [RelayCommand]
    private void OnSelectionChanged()
    {
        if (dataGrid is null)
        {
            return;
        }

        var viewModel = ViewModel;
        if (viewModel is not null)
        {
            viewModel.SelectionChangedCommand?.TryExecute();
            viewModel.SelectedItem = dataGrid.RowSelection.SelectedItem;
        }

        SelectedItems = dataGrid.RowSelection.SelectedItems.AsList();
    }
}

public sealed class CustomUIElementCollection : List<Control>;