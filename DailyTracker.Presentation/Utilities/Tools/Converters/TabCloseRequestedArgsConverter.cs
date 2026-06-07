using FluentAvalonia.UI.Controls;

namespace DailyTracker;

internal sealed class TabCloseRequestedArgsConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not TabViewTabCloseRequestedEventArgs { Tab.DataContext: { } cotext }
            ? null
            : cotext;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}