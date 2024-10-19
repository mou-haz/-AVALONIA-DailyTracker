using Avalonia.Controls.Selection;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class TodoDataGridList : UserControl
{
    public TodoDataGridList()
    {
        InitializeComponent();
    }
    
    protected override void OnDataContextEndUpdate()
    {
        if (DataContext is null)
        {
            return;
        }
        
        if (listGrid.RowSelection is not null)
        {
            listGrid.RowSelection.SelectionChanged += WeakListGridSelectionChangedEventListener.OnEvent;
        }
    }

    private WeakEventListener<TodoDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>? _weakListGridSelectionChangedEventListener;

    private WeakEventListener<TodoDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>
        WeakListGridSelectionChangedEventListener => _weakListGridSelectionChangedEventListener ??= new(this)
    {
        OnEventAction = (instance, _, _) =>
        {
            instance.dataGridListSection.SelectedItems = instance.listGrid.RowSelection.SelectedItems.AsList();
            (instance.DataContext as ListViewModelBase).SelectedItem = instance.listGrid.RowSelection.SelectedItem;
            (instance.DataContext as ListViewModelBase)?.SelectionChangedCommand.TryExecute();
        }
    };
    
    public static readonly FuncMultiValueConverter<bool, Brush> TodoModelToBackgroundBrushConverter = new(
        state =>
        {
            var paramArray = state.AsArray();

            //done
            if (paramArray[0])
            {
                return new SolidColorBrush(Color.FromRgb(57, 83, 57));
            }

            //notRequired
            if (paramArray[1])
            {
                return new SolidColorBrush(Colors.LightYellow);
            }

            //notRequired
            return paramArray[2] ? new SolidColorBrush(Colors.PaleVioletRed) : new SolidColorBrush(Colors.Transparent);
        });

    public static readonly FuncMultiValueConverter<bool, Brush> TodoModelToForegroundBrushConverter = new(
        state =>
        {
            var paramArray = state.AsArray();

            if (paramArray[0])
            {
                return new SolidColorBrush(Colors.White);
            }

            //notRequired
            if (paramArray[1])
            {
                return new SolidColorBrush(Colors.Yellow);
            }

            //required
            return paramArray[2] ? new SolidColorBrush(Colors.DarkRed) : new SolidColorBrush(Colors.White);
        });
}