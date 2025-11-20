using System.Diagnostics.CodeAnalysis;
using DailyTracker.Base.Domain.Common.Extensions.Expressions;

namespace DailyTracker.Controls;

public class NumericColumn<TModel> : BaseColumnWithPropertyPath<TModel, double?> where TModel : class
{
    public NumericColumn(
        object? header,
        Expression<Func<TModel, double>> getter,
        Action<TModel, double>? setter = null,
        GridLength? width = null,
        [StringSyntax("NumericFormat")] string displayFormat = "F",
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
            }, width, false, options)
    {
    }

    public NumericColumn(
        object? header,
        Expression<Func<TModel, double?>> getter,
        Action<TModel, double?>? setter = null,
        GridLength? width = null,
        [StringSyntax("NumericFormat")] string displayFormat = "F",
        TextColumnOptions<TModel>? options = null)
        : base(header,
            displayFormat,
            getter,
            setter,
            width,
            true,
            options)
    {
    }

    public NumericColumn(object? header,
        Expression<Func<TModel, double?>> getter,
        string propertyPath,
        [StringSyntax("NumericFormat")] string displayFormat,
        bool allowNullInput = false,
        GridLength? width = null,
        TextColumnOptions<TModel>? options = null)
        : base(header, getter, propertyPath, displayFormat, allowNullInput,
            width, options)
    {
    }

    public override ICell CreateCell(IRow<TModel> row)
    {
        var bindingExpression = CreateBindingExpression(row.Model);
        
        return !string.IsNullOrWhiteSpace(PropertyPath)
            ? new NumericCell(PropertyPath, DisplayFormat, IsReadOnly, AllowNullInput)
            : new NumericCell(
                bindingExpression,
                IsReadOnly,
                false,
                DisplayFormat);
    }
}