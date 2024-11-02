using Avalonia.Controls.Selection;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Presentation.Utilities.Extensions;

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

    private WeakEventListener<TodoDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>?
        _weakListGridSelectionChangedEventListener;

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

    public static readonly FuncMultiValueConverter<object, Brush> TodoModelToBackgroundBrushConverter = new(
        state =>
        {
            var paramArray = state.AsArray();
            if (paramArray.Length < 4 ||
                paramArray[0] is not bool done ||
                paramArray[1] is not bool notRequired ||
                paramArray[2] is not bool required ||
                paramArray[3] is not int index)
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
                if (done)
                {
                    return System.Drawing.Color.FromArgb(0xFF, 57, 83, 57);
                }

                //notRequired
                if (notRequired)
                {
                    return System.Drawing.Color.LightYellow;
                }

                //notRequired
                return required ? System.Drawing.Color.PaleVioletRed : System.Drawing.Color.Transparent;
            }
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

    public static readonly FuncMultiValueConverter<object, string> DurationConverter = new(
        state =>
        {
            var paramArray = state.AsArray();

            if (paramArray.Length < 2 || paramArray[0] is not bool isLoading ||
                paramArray[1] is not double duration)
            {
                return string.Empty;
            }

            return isLoading 
                ? Application.Localization.Resources.Loading 
                : TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(duration));
        });
}