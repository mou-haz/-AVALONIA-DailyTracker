namespace DailyTracker.Persistance.EFHelpers;

public sealed class DateTimeConverter : ValueConverter<DateTime, string>
{
    public DateTimeConverter()
        : base(
              modelValue => modelValue.ToString(Extensions.genericDateTimeDBStringFormat),
              providerValue => string.IsNullOrWhiteSpace(providerValue.ToString())
              ? DateTime.Now
              : (DateTime.ParseExact(providerValue.ToString().Split('.',StringSplitOptions.None).First(), Extensions.genericDateTimeDBStringFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal))
              )
    {
    }
}

public sealed class NullableDateTimeConverter : ValueConverter<DateTime?, string>
{
    public NullableDateTimeConverter()
        : base(
              modelValue => modelValue.HasValue ? modelValue.Value.ToString(Extensions.genericDateTimeDBStringFormat) : null,
              providerValue => string.IsNullOrWhiteSpace(providerValue.ToString())
              ? null
              : (DateTime.ParseExact(providerValue.ToString().Split('.', StringSplitOptions.None).First(), Extensions.genericDateTimeDBStringFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal))
              )
    {
    }
}
