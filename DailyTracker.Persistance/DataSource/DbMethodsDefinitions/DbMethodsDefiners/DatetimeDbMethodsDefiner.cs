namespace DailyTracker.Persistance.DataSource;
internal class DatetimeDbMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineDateDiffMethod(modelBuilder);

        DefineDateDiffDaysMethod(modelBuilder);

        DefineJulianDayMethod(modelBuilder);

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
            new SqlBinaryExpression(
                ExpressionType.Divide,

                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)),

                new SqlConstantExpression(
                    Expression.Constant(7),
                    new IntTypeMapping("int",
                    DbType.Int32)),

                typeof(int),
                new IntTypeMapping("int", DbType.Int32))
            );
    }
    
    private void DefineJulianDayMethod(ModelBuilder modelBuilder)
    {
        var JulianDayMethod = typeof(Extensions)
           .GetMethod(nameof(Extensions.SQLiteJulianDay),
           BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
           new[] { typeof(DateTime) });

        modelBuilder
            .HasDbFunction(JulianDayMethod)
            .HasTranslation(args =>
                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double))
                );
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
            new SqlBinaryExpression(

                ExpressionType.Subtract,

                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)),

                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { args.Skip(1).First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)),

                typeof(double),

                new DoubleTypeMapping("double", DbType.Double)
                )
            );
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
            new SqlBinaryExpression(

                ExpressionType.Subtract,

                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { new SqlConstantExpression(Expression.Constant("now"), new StringTypeMapping("string", DbType.String)) },
                    nullable: true,
                    argumentsPropagateNullability: new[] { false },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)),

                new SqlFunctionExpression(
                    "julianday",
                    new SqlExpression[] { args.First() },
                    nullable: true,
                    argumentsPropagateNullability: new[] { true },
                    typeof(double),
                    new DoubleTypeMapping("double", DbType.Double)),

                typeof(double),

                new DoubleTypeMapping("double", DbType.Double)
                )
            );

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
                    "strftime",
                    new SqlExpression[]
                    {
                        args.Skip(1).First(),
                        args.First()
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
                    "strftime",
                    new SqlExpression[]
                    {
                        args.Skip(1).First(),
                        args.First()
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
                    "strftime",
                    new SqlExpression[]
                    {
                        new CaseExpression(
                        new[]
                        {
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Exact),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d %H%M"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Hour),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d %H"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Day),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%d"),new StringTypeMapping("string",DbType.String))),
                            new CaseWhenClause(new SqlConstantExpression(Expression.Constant(DateTimePercision.Week),new IntTypeMapping("int",DbType.Int32)),new SqlConstantExpression(Expression.Constant("%Y%m%W"),new StringTypeMapping("string",DbType.String))),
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
