using DailyTracker.Application.Notifications.ViewModel.ListViewModels;
using DailyTracker.Presentation.Utilities.Extensions;

namespace DailyTracker.Views;

public sealed partial class NotificationDataGridListView : UserControl, IPageWithViewModel<NotificationDataGridListViewModel>
{
    public NotificationDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(NotificationDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public NotificationDataGridListViewModel PageViewModelImpl => DataContext as NotificationDataGridListViewModel;
    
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
                _ when Equals(completionState, CompletionState.NotCompletedDone) => Colors.Black,
                _ => Colors.DarkRed,
            };

            return new SolidColorBrush(color);
        });
}
