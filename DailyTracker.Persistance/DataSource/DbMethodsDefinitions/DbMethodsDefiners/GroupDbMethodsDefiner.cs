namespace DailyTracker.Persistance.DataSource;
internal class GroupDbMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineGroupCountMethod(modelBuilder);

        DefineGroupSumMethod(modelBuilder);
    }

    private void DefineGroupSumMethod(ModelBuilder modelBuilder)
    {
        var AggregateGroupSumMethod = typeof(Extensions)
           .GetMethod(nameof(Extensions.DbAggregateGroupSumFunc),
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
           new[] { typeof(double) });

        modelBuilder
          .HasDbFunction(AggregateGroupSumMethod)
          .HasTranslation(args =>
           new SqlFunctionExpression(
                   "Sum",
                   new SqlExpression[] { args.First() },
                   nullable: true,
                   argumentsPropagateNullability: new[] { true },
                   typeof(double),
                   new DoubleTypeMapping("double", DbType.Double))
               );
    }

    private void DefineGroupCountMethod(ModelBuilder modelBuilder)
    {
        var AggregateGroupCountMethod = typeof(Extensions)
          .GetMethod(nameof(Extensions.DbAggregateGroupCountFunc),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(string) });


        modelBuilder
            .HasDbFunction(AggregateGroupCountMethod)
            .HasTranslation(args =>
             new SqlFunctionExpression(
                    "Count",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(int),
                    new IntTypeMapping("int", DbType.Int32))
                );
    }
}
