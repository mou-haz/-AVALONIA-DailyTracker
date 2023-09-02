using Avalonia.Data;
using Avalonia.Metadata;

namespace DailyTracker;

public class LocalizationExtension : MarkupExtension
{
    [Content]
    public string Key { get; set; } = string.Empty;

    public override object ProvideValue(IServiceProvider serviceProvider) => new Binding
    {
        Mode = BindingMode.OneWay,
        Path = $"[{Key}]",
        Source = LocalizationManager.Instance,
    };
}