namespace DailyTracker.Persistance.DataSource;
internal static class ModelbuilderExtensions
{
    public static void ConfigureSqliteCustomDbMethods(this ModelBuilder modelBuilder)
    {
        new DatetimeDbMethodsDefiner().Handle(modelBuilder);

        new StringDbMethodsDefiner().Handle(modelBuilder);

        new MathDbMethodsDefiner().Handle(modelBuilder);

        new GroupDbMethodsDefiner().Handle(modelBuilder);

        new GetSingleDistinctMethodsDefiner().Handle(modelBuilder);
    }

    public static void ConfigureMySQLCustomDbMethods(this ModelBuilder modelBuilder)
    {
        new MySQLDatetimeDbMethodsDefiner().Handle(modelBuilder);

        new StringDbMethodsDefiner().Handle(modelBuilder);

        new MathDbMethodsDefiner().Handle(modelBuilder);

        new GroupDbMethodsDefiner().Handle(modelBuilder);

        new GetSingleDistinctMethodsDefiner().Handle(modelBuilder);
    }

    public static void ConfigureSQLServerCustomDbMethods(this ModelBuilder modelBuilder)
    {
        new MySQLDatetimeDbMethodsDefiner().Handle(modelBuilder);

        new StringDbMethodsDefiner().Handle(modelBuilder);

        new MathDbMethodsDefiner().Handle(modelBuilder);

        new GroupDbMethodsDefiner().Handle(modelBuilder);

        new GetSingleDistinctMethodsDefiner().Handle(modelBuilder);
    }
}
