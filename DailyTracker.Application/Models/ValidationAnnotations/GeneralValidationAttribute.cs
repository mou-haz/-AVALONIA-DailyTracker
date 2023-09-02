namespace DailyTracker.Application.Models;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
internal class GeneralValidationAttribute : ValidationAttribute
{
    public string DisplayNameResourceName { get; set; }

    public bool ShouldNotBeNull { get; set; }
    public bool ShouldNotBeEmpty { get; set; }
    public int StringLength { get; set; }

    public override bool IsValid(object value)
    {
        return (value is not null || !ShouldNotBeNull)
            && (string.IsNullOrWhiteSpace(value.ToString()) || !ShouldNotBeEmpty)
            && (value is not null || !ShouldNotBeEmpty);
    }

    public override string FormatErrorMessage(string name)
    {
        var propDisplayName = ErrorMessageResourceType
            .GetProperty(DisplayNameResourceName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .GetValue(null,null) as string;

        return base.FormatErrorMessage(propDisplayName);
    }
}