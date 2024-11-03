using Avalonia.Controls.Selection;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Presentation.Utilities.Extensions;

namespace DailyTracker.Views;

public sealed partial class NotificationDataGridList : UserControl
{
    public NotificationDataGridList()
    {
        this.InitializeComponent();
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

    private WeakEventListener<NotificationDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>? _weakListGridSelectionChangedEventListener;

    private WeakEventListener<NotificationDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>
        WeakListGridSelectionChangedEventListener => _weakListGridSelectionChangedEventListener ??= new(this)
    {
        OnEventAction = (instance, _, _) =>
        {
            instance.dataGridListSection.SelectedItems = instance.listGrid.RowSelection.SelectedItems.AsList();
            (instance.DataContext as ListViewModelBase).SelectedItem = instance.listGrid.RowSelection.SelectedItem;
            (instance.DataContext as ListViewModelBase)?.SelectionChangedCommand.TryExecute();
        }
    };

    public static readonly FuncMultiValueConverter<object, Brush> CompletionStateToBackgroundBrushConverter = new(
        state =>
        {
            var paramArray = state.AsArray();
            if (paramArray.Length < 2 ||
                paramArray[0] is not CompletionState completionState ||
                paramArray[1] is not int index)
            {
                return default;
            }

            var result = GetBackground();

            if (index % 2 == 0)
            {
                result = ColorExtensions.GetColorFromHSL2(
                    result.GetHue(),
                    Math.Clamp(result.GetSaturation() + 0.02, 0, 1),
                    Math.Clamp(result.GetBrightness() - 0.02, 0, 1));
            }

            return new SolidColorBrush(Color.FromArgb(result.A, result.R, result.G, result.B));

            System.Drawing.Color GetBackground()
            {
                //done
                if (completionState == CompletionState.CompletedDone)
                {
                    return System.Drawing.Color.FromArgb(0xFF, 57, 83, 57);
                }

                //notRequired
                if (completionState == CompletionState.NotCompletedDone)
                {
                    return System.Drawing.Color.LightGreen;
                }

                //notDone
                return System.Drawing.Color.PaleVioletRed;
            }
        });

    public static readonly FuncValueConverter<CompletionState, Brush> CompletionStateToForegroundBrushConverter = new(
        completionState =>
        {
            var color = completionState switch
            {
                _ when Equals(completionState, CompletionState.CompletedDone) => Colors.DarkGreen,
                _ when Equals(completionState, CompletionState.NotCompletedDone) => Colors.Wheat,
                _ => Colors.DarkRed,
            };

            return new SolidColorBrush(color);
        });

}