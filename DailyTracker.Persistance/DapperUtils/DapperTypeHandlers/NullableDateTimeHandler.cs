using Dapper;

namespace DailyTracker.Persistance.DapperHelpers;

public sealed class NullableDateTimeHandler : SqlMapper.TypeHandler<DateTime?>
{
    public NullableDateTimeHandler()
    {
    }

    public override DateTime? Parse(object value)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            if (DateTime.TryParseExact(value.ToString(), Extensions.genericDateTimeDBStringFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime dateTime))
                return dateTime;

            return Convert.ToDateTime(value);
        }
        catch (Exception) { throw new Exception("custom datetime? dapper string parser error"); }
    }

    public override void SetValue(IDbDataParameter parameter, DateTime? value)
    {
        if (value.HasValue)
            parameter.Value = value.Value.ToString(Extensions.genericDateTimeDBStringFormat);

        parameter.Value = DBNull.Value;
    }
}
