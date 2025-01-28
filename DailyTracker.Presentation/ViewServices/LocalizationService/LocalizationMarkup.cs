using Avalonia.Data;
using Avalonia.Metadata;

namespace DailyTracker;

public class LocalizeExtension : MarkupExtension
{
    public LocalizeExtension()
    {
        
    }
    
    [Content]
    public string Key { get; set; } = string.Empty;

    public LocalizeExtension(string _key) => Key = _key;

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var _binding = new Binding
        {
            Mode = BindingMode.OneWay,
            Path = $"[{Key}]",
            Source = LocalizationManager.Instance,
        };

        return _binding;
    }
}

public class RedirectExtension : MarkupExtension
{
    public RedirectExtension()
    {
    }

    [Content] public Binding Binding { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider) => Binding;
}