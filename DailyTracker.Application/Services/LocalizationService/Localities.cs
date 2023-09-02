using Ardalis.SmartEnum;

namespace DailyTracker.Application.Services;

public sealed class Localities : SmartEnum<Localities,string>
{
    public static readonly Localities ArabicLocality = new("العربية", "ar-EG");
    public static readonly Localities EnglishLocality = new("English (US)", "en-US");

    public Localities(string name, string value) : base(name, value)
    {
    }
}