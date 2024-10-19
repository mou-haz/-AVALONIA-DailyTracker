using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Experimental.Data;

namespace DailyTracker.Controls;

public class NumericColumn<TModel> : ColumnBase<TModel, double?>/*, ITextSearchableColumn<TModel>*/
    where TModel : class
{
    public NumericColumn(
        object? header,
        Expression<Func<TModel, double>> getter,
        Action<TModel, double>? setter = null,
        GridLength? width = null,
        string displayFormat = "F",
        TextColumnOptions<TModel>? options = null)
        : base(header, ToNullable(getter), ToNullable(getter, setter), width, options)
    {
        DisplayFormat = displayFormat;
    }

    public NumericColumn(
        object? header,
        Expression<Func<TModel, double?>> getter,
        Action<TModel, double?>? setter = null,
        GridLength? width = null,
        string displayFormat = "F",
        TextColumnOptions<TModel>? options = null)
        : base(header, getter, setter, width, options ?? new())
    {
        AllowNullInput = true;
        DisplayFormat = displayFormat;
    }

    public bool AllowNullInput { get; }
    
    [StringSyntax("NumericFormat")]
    public string? DisplayFormat { get; }

    public override ICell CreateCell(IRow<TModel> row)
    {
        return new NumericCell(CreateBindingExpression(row.Model), false, false, DisplayFormat);
    }

    public new TextColumnOptions<TModel> Options => (TextColumnOptions<TModel>)base.Options;
    //bool ITextSearchableColumn<TModel>.IsTextSearchEnabled => Options?.IsTextSearchEnabled ?? false;

    public string? SelectValue(TModel model)
    {
        return ValueSelector(model)?.ToString(DisplayFormat);
    }

    private static Func<TModel, Double?> ToNullable(Expression<Func<TModel, Double>> getter)
    {
        var c = getter.Compile();
        return x => c(x);
    }

    private static TypedBinding<TModel, Double?> ToNullable(
        Expression<Func<TModel, Double>> getter,
        Action<TModel, Double>? setter)
    {
        var g = Expression.Lambda<Func<TModel, Double?>>(
            Expression.Convert(getter.Body, typeof(Double?)),
            getter.Parameters);

        return setter is null
            ? TypedBinding<TModel>.OneWay(g)
            : TypedBinding<TModel>.TwoWay(g, (m, v) => setter(m, v ?? default));
    }
}