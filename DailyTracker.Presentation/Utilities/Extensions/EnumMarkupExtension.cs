using Avalonia.Metadata;

namespace DailyTracker;

public class EnumMarkupExtension : MarkupExtension
{
    public EnumMarkupExtension(Type enumType)
    {
        EnumType = enumType;
    }
    public EnumMarkupExtension()
    {

    }

    [Content]
    public Type EnumType { get;set; }
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        if (EnumType is null)
        {
            return null;
        }

        if (EnumType.IsEnum)
        {
            return Enum.GetValues(EnumType);
        }

        var _underlyingType = Nullable.GetUnderlyingType(EnumType);
        if (_underlyingType.IsEnum)
        {
            return Enum.GetValues(_underlyingType);
        }

        return null;
    }
}
