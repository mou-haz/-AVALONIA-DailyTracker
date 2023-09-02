using Dapper;

namespace DailyTracker.Persistance.DapperHelpers;

public sealed class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
    public DateTimeHandler()
    {

    }

    public override DateTime Parse(object value)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(value.ToString()))
                return DateTime.Now;

            if (DateTime.TryParseExact(value.ToString(), Extensions.genericDateTimeDBStringFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime dateTime))
                return dateTime;

            return Convert.ToDateTime(value);
        }
        catch (Exception) { throw new Exception("custom datetime dapper string parser error"); }
    }

    public override void SetValue(IDbDataParameter parameter, DateTime value)
    {
        parameter.Value = value.ToString(Extensions.genericDateTimeDBStringFormat);
    }
}
