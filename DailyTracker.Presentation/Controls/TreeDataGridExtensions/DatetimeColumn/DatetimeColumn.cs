using System.Diagnostics.CodeAnalysis;
using DailyTracker.Base.Domain.Common.Extensions.Expressions;

namespace DailyTracker.Controls;

public sealed class DatetimeColumn<TModel> : BaseColumnWithPropertyPath<TModel, DateTime?> where TModel : class
{
    public DatetimeColumn(
        object? header,
        Expression<Func<TModel, DateTime>> getter,
        Action<TModel, DateTime>? setter = null,
        GridLength? width = null,
        [StringSyntax("DateTimeFormat")] string displayFormat = "yyyy-MM-dd hh:mm tt",
        string nullText = "",
        TextColumnOptions<TModel>? options = null)
        : base(header,
            displayFormat,
            getter.ToNullableReturn(),
            setter is null ? null : (model, newVal) =>
            {
                if (newVal is null)
                {
                    return;
                }

                setter.Invoke(model, newVal.Value);
            },
            width, 
            false,
            options)
    {
        NullText = nullText;
    }

    public DatetimeColumn(
        object? header,
        Expression<Func<TModel, DateTime?>> getter,
        Action<TModel, DateTime?>? setter = null,
        GridLength? width = null,
        [StringSyntax("DateTimeFormat")] string displayFormat = "yyyy-MM-dd hh:mm tt",
        string nullText = "",
        TextColumnOptions<TModel>? options = null)
        : base(header,
            displayFormat,
            getter,
            setter,
            width,
            true,
            options)
    {
        NullText = nullText;
    }

    public DatetimeColumn(object? header,
        Expression<Func<TModel, DateTime?>> getter,
        string propertyPath,
        [StringSyntax("DateTimeFormat")] string displayFormat= "yyyy-MM-dd hh:mm tt",
        string nullText = "",
        bool allowNullInput = false,
        GridLength? width = null,
        TextColumnOptions<TModel>? options = null)
        : base(header, getter, propertyPath, displayFormat, allowNullInput,
            width, options)
    {
        NullText = nullText;
    }
    
    public string? NullText { get; }

    public override ICell CreateCell(IRow<TModel> row) => !string.IsNullOrWhiteSpace(PropertyPath)
        ? new DateTimeCell(PropertyPath, DisplayFormat, NullText, IsReadOnly , AllowNullInput)
        : new DateTimeCell(
            CreateBindingExpression(row.Model),
            NullText,
            IsReadOnly, 
            false, 
            DisplayFormat);
}

/*
public class DatetimeColumn<TModel> : ColumnBase<TModel, DateTime?>
    where TModel : class
{
    public DatetimeColumn(
        object? header,
        Expression<Func<TModel, DateTime>> getter,
        Action<TModel, DateTime>? setter = null,
        GridLength? width = null,
        string displayFormat = "yyyy-MM-dd hh:mm tt",
        TextColumnOptions<TModel>? options = null)
        : base(header, ToNullable(getter), ToNullable(getter, setter), width, options)
    {
        DisplayFormat = displayFormat;
    }

    public DatetimeColumn(
        object? header,
        Expression<Func<TModel, DateTime?>> getter,
        Action<TModel, DateTime?>? setter = null,
        GridLength? width = null,
        string displayFormat = "yyyy-MM-dd hh:mm tt",
        string nullText = "",
        TextColumnOptions<TModel>? options = null)
        : base(header, getter, setter, width, options ?? new())
    {
        AllowNullInput = true;
        DisplayFormat = displayFormat;
        NullText = nullText;
    }

    public bool AllowNullInput { get; }
    public string? NullText { get; }
    [StringSyntax("DateTimeFormat")] public string? DisplayFormat { get; }

    public override ICell CreateCell(IRow<TModel> row)
    {
        return new DateTimeCell(CreateBindingExpression(row.Model), Binding.Write is null, false, DisplayFormat,
            NullText);
    }

    public new TextColumnOptions<TModel> Options => (TextColumnOptions<TModel>)base.Options;
    //bool ITextSearchableColumn<TModel>.IsTextSearchEnabled => Options?.IsTextSearchEnabled ?? false;

    public string? SelectValue(TModel model)
    {
        return ValueSelector(model)?.ToString();
    }

    private static Func<TModel, DateTime?> ToNullable(Expression<Func<TModel, DateTime>> getter)
    {
        var c = getter.Compile();
        return x => c(x);
    }

    private static TypedBinding<TModel, DateTime?> ToNullable(
        Expression<Func<TModel, DateTime>> getter,
        Action<TModel, DateTime>? setter)
    {
        var g = Expression.Lambda<Func<TModel, DateTime?>>(
            Expression.Convert(getter.Body, typeof(DateTime?)),
            getter.Parameters);

        return setter is null
            ? TypedBinding<TModel>.OneWay(g)
            : TypedBinding<TModel>.TwoWay(g, (m, v) => setter(m, v ?? default));
    }
}*/