namespace DailyTracker.Base.Domain.Enums;

public enum DataProviderType
{
    SQLite,
    SQLServer,
    MySQL
}

//public sealed class DataProviderType : SmartEnum<DataProviderType,int>
//{
//    public static readonly DataProviderType SQLite = new(nameof(SQLite), 0);
//    public static readonly DataProviderType SQLServer = new(nameof(SQLServer), 1);
//    public static readonly DataProviderType MySQL = new(nameof(MySQL), 2);
//    public DataProviderType(string name, int value) : base(name, value)
//    {
//    }
//}