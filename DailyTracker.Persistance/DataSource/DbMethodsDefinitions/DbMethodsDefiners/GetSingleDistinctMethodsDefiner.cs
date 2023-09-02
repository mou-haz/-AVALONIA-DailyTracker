namespace DailyTracker.Persistance.DataSource;
internal class GetSingleDistinctMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineGetSingleStringDistinctMethod(modelBuilder);

        DefineGetSingleIntDistinctMethod(modelBuilder);
        
        DefineGetSingleNullableIntDistinctMethod(modelBuilder);

        DefineGetSingleDoubleDistinctMethod(modelBuilder);

        DefineGetSingleLongDistinctMethod(modelBuilder);

        DefineGetSingleNullableLongDistinctMethod(modelBuilder);

        DefineGetSingleDatetimeDistinctMethod(modelBuilder);

        DefineGetSingleBoolDistinctMethod(modelBuilder);
        
        DefineGetSingleFinanceTypeDistinctMethod(modelBuilder);
        
        DefineGetSingleNotifFrequencyDistinctMethod(modelBuilder);
        
        DefineGetSingleNotifRepeatDistinctMethod(modelBuilder);

        DefineGetSingleProcessOutputDistinctMethod(modelBuilder);
    }

    private void DefineGetSingleStringDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleStringDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(string));

        modelBuilder
               .HasDbFunction(GetSingleStringDistinct)
               .HasTranslation(GetSingleDistinctExpression(""));
    }

    private void DefineGetSingleIntDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleIntDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(int));

        modelBuilder
                .HasDbFunction(GetSingleIntDistinct)
                .HasTranslation(GetSingleDistinctExpression(0));
    }

    private void DefineGetSingleNullableIntDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleNullableIntDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(int?));

        modelBuilder
                .HasDbFunction(GetSingleNullableIntDistinct)
                .HasTranslation(GetSingleDistinctExpression<int?>(null));
    }

    private void DefineGetSingleDoubleDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleDoubleDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(double));

        modelBuilder
          .HasDbFunction(GetSingleDoubleDistinct)
          .HasTranslation(GetSingleDistinctExpression(0d));
    }

    private void DefineGetSingleLongDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleLongDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(long));

        modelBuilder
          .HasDbFunction(GetSingleLongDistinct)
          .HasTranslation(GetSingleDistinctExpression(0L));
    }

    private void DefineGetSingleNullableLongDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleNullableLongDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(long?));

        modelBuilder
          .HasDbFunction(GetSingleNullableLongDistinct)
          .HasTranslation(GetSingleDistinctExpression((long?)null));
    }

    private void DefineGetSingleDatetimeDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleDatetimeDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(DateTime));

        modelBuilder
                .HasDbFunction(GetSingleDatetimeDistinct)
                .HasTranslation(GetSingleDistinctExpression(DateTime.Now));

    }

    private void DefineGetSingleBoolDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleBoolDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(bool));
        modelBuilder
                   .HasDbFunction(GetSingleBoolDistinct)
                   .HasTranslation(GetSingleDistinctExpression(false));


    }

    private void DefineGetSingleFinanceTypeDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleFinanceTypeDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(FinanceType));

        modelBuilder
               .HasDbFunction(GetSingleFinanceTypeDistinct)
               .HasTranslation(GetSingleDistinctExpression<FinanceType>(null));

    }

    private void DefineGetSingleNotifFrequencyDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleNotifFrequencyDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(NotificationFrequency));

        modelBuilder
               .HasDbFunction(GetSingleNotifFrequencyDistinct)
               .HasTranslation(GetSingleDistinctExpression<NotificationFrequency>(null));
    }

    private void DefineGetSingleNotifRepeatDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleNotifRepeatDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(NotificationRepeat));

        modelBuilder
           .HasDbFunction(GetSingleNotifRepeatDistinct)
           .HasTranslation(GetSingleDistinctExpression<NotificationRepeat>(null));
    }

    private void DefineGetSingleProcessOutputDistinctMethod(ModelBuilder modelBuilder)
    {
        var GetSingleProcessOutputDistinct = Base.Domain.DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(ProcessOutput));

        modelBuilder
          .HasDbFunction(GetSingleProcessOutputDistinct)
          .HasTranslation(GetSingleDistinctExpression<ProcessOutput>(null));
    }

    private Func<IReadOnlyList<SqlExpression>, SqlExpression> GetSingleDistinctExpression<T>(T defaultValue)
    {
        return args => new CaseExpression(
                new[]
                {
                    new CaseWhenClause(
                        new SqlBinaryExpression(
                            ExpressionType.Equal,

                            new SqlFunctionExpression(
                                "count",
                                new SqlExpression[] {new DistinctExpression(args[0]) },
                                nullable: false,
                                argumentsPropagateNullability:new[] { false },
                                typeof(int),
                                new IntTypeMapping("int",DbType.Int32)),

                            new SqlConstantExpression(
                                Expression.Constant(1),
                               new IntTypeMapping("int",DbType.Int32)),

                            typeof(bool),

                            new BoolTypeMapping("bool",DbType.Boolean)),

                        args[0])
                },
                new SqlConstantExpression(
                    Expression.Constant(
                        (args.Skip(1).FirstOrDefault() as SqlConstantExpression)?.Value ?? defaultValue,
                        typeof(T)),
                    args[0].TypeMapping));
    }

    //private Func<IReadOnlyList<SqlExpression>, SqlExpression> GetSingleDistinctExpression(object defaultValue)
    //{
    //    return args => new CaseExpression(
    //            new[]
    //            {
    //                new CaseWhenClause(
    //                    new SqlBinaryExpression(
    //                        ExpressionType.Equal,

    //                        new SqlFunctionExpression(
    //                            "count",
    //                            new SqlExpression[] {new DistinctExpression(args.First()) },
    //                            nullable: false,
    //                            argumentsPropagateNullability:new[] { false },
    //                            typeof(int),
    //                            new IntTypeMapping("int",DbType.Int32)),

    //                        new SqlConstantExpression(
    //                            Expression.Constant(1),
    //                           new IntTypeMapping("int",DbType.Int32)),

    //                        typeof(bool),

    //                        new BoolTypeMapping("bool",DbType.Boolean)),

    //                    args.First())
    //            },
    //            new SqlConstantExpression(
    //                Expression.Constant(
    //                    (args.Skip(1).FirstOrDefault() as SqlConstantExpression)?.Value ?? defaultValue,
    //                    defaultValue?.GetType() ?? args.First().TypeMapping.ClrType),
    //                args.First().TypeMapping));
    //}
}