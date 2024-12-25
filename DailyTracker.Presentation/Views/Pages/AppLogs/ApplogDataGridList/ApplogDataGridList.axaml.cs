using DailyTracker.Application.Applogs;
using DailyTracker.Presentation.Utilities.Extensions;

namespace DailyTracker.Views;

public sealed partial class ApplogDataGridList : UserControl
{
    public ApplogDataGridList()
    {
        InitializeComponent();
    }

    public static readonly FuncMultiValueConverter<object, Brush> ApplogModelToBackgroundBrushConverter = new(
        state =>
        {
            var paramArray = state.AsArray();
            if (paramArray.Length < 4 ||
                paramArray[0] is not LogType logType ||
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

            System.Drawing.Color GetBackground() => logType switch
            {
                LogType.Error => System.Drawing.Color.PaleVioletRed,
                LogType.Warning => System.Drawing.Color.LightYellow,
                LogType.Information => System.Drawing.Color.Transparent,
            };
        });

    public static readonly FuncValueConverter<LogType, Brush> ApplogModelToForegroundBrushConverter = new(
        logType =>
        {
            return new SolidColorBrush(logType switch
            {
                LogType.Error => Colors.DarkRed,
                LogType.Warning => Colors.Yellow,
                LogType.Information => Colors.White,
            });
        });
}