namespace DailyTracker.Base.Application;

public sealed class StringPropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions
    {
        get
        {
            var _equalFunction = new MethodWithDisplayName("يساوي", new EqualsMethod());
            var _startsWith = new MethodWithDisplayName("تبدأ ب", Extensions.GetStringMethod(nameof(string.StartsWith)));
            var _endsWith = new MethodWithDisplayName("تنتهي ب", Extensions.GetStringMethod(nameof(string.EndsWith)));
            var _contains = new MethodWithDisplayName("تحتوي علي", Extensions.GetStringMethod(nameof(string.Contains)));

            return new() { _equalFunction, _startsWith, _endsWith, _contains };
        }
    }
}