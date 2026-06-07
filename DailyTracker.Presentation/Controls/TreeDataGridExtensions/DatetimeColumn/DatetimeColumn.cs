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