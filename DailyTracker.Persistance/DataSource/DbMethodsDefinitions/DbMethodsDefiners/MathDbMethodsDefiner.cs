namespace DailyTracker.Persistance.DataSource;
internal class MathDbMethodsDefiner
{
    public void Handle(ModelBuilder modelBuilder)
    {
        DefineCeilMethod(modelBuilder);

        DefineFloorMethod(modelBuilder);
    }

    private void DefineCeilMethod(ModelBuilder modelBuilder)
    {
        var CeilMethod = typeof(Math)
          .GetMethod(nameof(Math.Ceiling),
          BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
          new[] { typeof(double) });

        modelBuilder
               .HasDbFunction(CeilMethod)
               .HasTranslation(args =>
                new SqlBinaryExpression(
                    ExpressionType.Add,
                    new SqlUnaryExpression(ExpressionType.Convert, args.First(), typeof(int), new IntTypeMapping("int", DbType.Int32)),
                    new SqlBinaryExpression(
                        ExpressionType.GreaterThan,
                        args.First(),
                        new SqlUnaryExpression(ExpressionType.Convert, args.First(), typeof(int), new IntTypeMapping("int", DbType.Int32)),
                        typeof(int),
                       new IntTypeMapping("int", DbType.Int32)),
                    typeof(int),
                    new IntTypeMapping("int", DbType.Int32)
                   ));
    }
    
    private void DefineFloorMethod(ModelBuilder modelBuilder)
    {
        var FloorMethod = typeof(Math)
         .GetMethod(nameof(Math.Floor),
         BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
         new[] { typeof(double) });


        modelBuilder
            .HasDbFunction(FloorMethod)
            .HasTranslation(args =>
             new SqlBinaryExpression(
                 ExpressionType.Subtract,
                 new SqlUnaryExpression(ExpressionType.Convert, args.First(), typeof(int), new IntTypeMapping("int", DbType.Int32)),
                 new SqlBinaryExpression(
                     ExpressionType.LessThan,
                     args.First(),
                     new SqlUnaryExpression(ExpressionType.Convert, args.First(), typeof(int), new IntTypeMapping("int", DbType.Int32)),
                     typeof(int),
                    new IntTypeMapping("int", DbType.Int32)),
                 typeof(int),
                 new IntTypeMapping("int", DbType.Int32)
                ));
    }
}
