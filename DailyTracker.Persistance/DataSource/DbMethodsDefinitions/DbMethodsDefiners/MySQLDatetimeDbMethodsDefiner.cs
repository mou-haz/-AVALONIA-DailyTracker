namespace DailyTracker.Persistance.DataSource;

internal class MySQLDatetimeDbMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineDateDiffMethod(modelBuilder);

        DefineDateDiffDaysMethod(modelBuilder);

        //DefineJulianDayMethod(modelBuilder);

        DefineDatetimeWeekMethod(modelBuilder);

        DefineDatetimeSegmentMethod(modelBuilder);

        DefineDatetimePercisionMethod(modelBuilder);
    }

    private void DefineDatetimeWeekMethod(ModelBuilder modelBuilder)
    {
        var DatetimeWeekMethod = typeof(Extensions)
           .GetMethod(nameof(Extensions.DateWeek),
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
           new[] { typeof(DateTime) });

        modelBuilder
            .HasDbFunction(DatetimeWeekMethod)
            .HasTranslation(args =>
                new SqlFunctionExpression(
                    "YEARWEEK",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)));
    }

    private void DefineDateDiffMethod(ModelBuilder modelBuilder)
    {
        var DateDiffDays = typeof(Extensions)
          .GetMethod(nameof(Extensions.DatesDifferenceInDays),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(DateTime), typeof(DateTime) });

        modelBuilder
            .HasDbFunction(DateDiffDays)
            .HasTranslation(args =>
                new SqlFunctionExpression(
                    "ABS",
                    new SqlExpression[] 
                    { 
                        new SqlFunctionExpression(
                            "DATEDIFF",
                            new SqlExpression[] { args[0], args[1] },
                            nullable: true,
                            argumentsPropagateNullability: new[] { true },
                            typeof(double),
                            new DoubleTypeMapping("double", DbType.Double)) 
                    },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)));
    }

    private void DefineDateDiffDaysMethod(ModelBuilder modelBuilder)
    {
        var DateDiffDaysFromNow = typeof(Extensions)
           .GetMethod(nameof(Extensions.DateDifferenceInDaysFromNow),
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
           new[] { typeof(DateTime) });

        modelBuilder
            .HasDbFunction(DateDiffDaysFromNow)
            .HasTranslation(args =>
            new SqlFunctionExpression(
                    "ABS",
                    new SqlExpression[]
                    {
                        new SqlFunctionExpression(
                            "DATEDIFF",
                            new SqlExpression[] {
                                args[0],
                                new SqlConstantExpression(Expression.Constant(DateTime.Now),new DateTimeTypeMapping("DATETIME",DbType.DateTime)) },
                            nullable: true,
                            argumentsPropagateNullability: new[] { true },
                            typeof(double),
                            new DoubleTypeMapping("double", DbType.Double))
                    },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)));
    }

    private void DefineDatetimeSegmentMethod(ModelBuilder modelBuilder)
    {
        var DatetimeSegmentMethod = typeof(Extensions)
          .GetMethod(nameof(Extensions.DbDatetimeSegmentFromFormat),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(DateTime), typeof(string) });

        var NullableDatetimeSegmentMethod = typeof(Extensions)
          .GetMethod(nameof(Extensions.NullableDbDatetimeSegmentFromFormat),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(DateTime?), typeof(string) });

        modelBuilder
            .HasDbFunction(DatetimeSegmentMethod)
            .HasTranslation(args =>
             new SqlFunctionExpression(
                    "DATE_FORMAT",
                    new SqlExpression[]
                    {
                        args.First(),
                        args.Skip(1).First()
                    },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(string),
                    new StringTypeMapping("string", DbType.String))
                );

        modelBuilder
            .HasDbFunction(NullableDatetimeSegmentMethod)
            .HasTranslation(args =>
             new SqlFunctionExpression(
                    "DATE_FORMAT",
                    new SqlExpression[]
                    {
                        args.First(),
                        args.Skip(1).First()
                    },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(string),
                    new StringTypeMapping("string", DbType.String))
                );
    }

    private void DefineDatetimePercisionMethod(ModelBuilder modelBuilder)
    {
        var DatetimePercisionMethod = typeof(Extensions)
          .GetMethod(nameof(Extensions.DbDatetimePercisionFunc),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(DateTime), typeof(DateTimePercision) });

        modelBuilder
            .HasDbFunction(DatetimePercisionMethod)
            .HasTranslation(args =>
             new SqlFunctionExpression(
                    "DATE_FORMAT",
                    new SqlExpression[]
                    {
                        new CaseExpression(
                        new[]
                        {
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Exact),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d %H%M"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Hour),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d %H"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Day),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Week),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%U"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Month),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Year),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y"),new StringTypeMapping("string",DbType.String))),
                        }),
                        args.First()
                    },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(string),
                    new StringTypeMapping("string", DbType.String))
                );
    }
}
