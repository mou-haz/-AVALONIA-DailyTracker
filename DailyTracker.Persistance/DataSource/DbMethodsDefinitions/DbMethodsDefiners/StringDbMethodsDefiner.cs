namespace DailyTracker.Persistance.DataSource;

internal class StringDbMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineStringGreaterThanMethod(modelBuilder);

        DefineStringLessThanMethod(modelBuilder);
    }

    private void DefineStringGreaterThanMethod(ModelBuilder modelBuilder)
    {
        var GreaterThanMethod = typeof(Extensions)
            .GetMethod(nameof(Extensions.GreaterThan),
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
            new[] { typeof(string), typeof(string) });

        modelBuilder
               .HasDbFunction(GreaterThanMethod)
               .HasTranslation(args =>
               new SqlBinaryExpression(
               ExpressionType.GreaterThan,
               args.First(),
               args.Skip(1).First(),
               typeof(byte),
               new ByteTypeMapping("byte", DbType.Byte)));
    }

    private void DefineStringLessThanMethod(ModelBuilder modelBuilder)
    {
        var LessThanMethod = typeof(Extensions)
           .GetMethod(nameof(Extensions.LessThan),
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
           new[] { typeof(string), typeof(string) });

        modelBuilder
            .HasDbFunction(LessThanMethod)
            .HasTranslation(args =>
            new SqlBinaryExpression(
            ExpressionType.LessThan,
            args.First(),
            args.Skip(1).First(),
            typeof(byte),
            new ByteTypeMapping("byte", DbType.Byte)));
    }

}
