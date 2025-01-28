using Avalonia.Controls.Models.TreeDataGrid;

namespace DailyTracker.Controls;

public abstract class BaseColumnWithPropertyPath<TModel, TReturn> : ColumnBase<TModel, TReturn>
    where TModel : class
{
    protected BaseColumnWithPropertyPath(object? header,
        Func<TModel, TReturn?> getter,
        string propertyPath,
        string displayFormat,
        bool allowNullInput = false,
        GridLength? width = null,
        TextColumnOptions<TModel>? options = null) : base(header, getter, null, width, options ?? new())
    {
        IsReadOnly = false;
        PropertyPath = propertyPath;
        AllowNullInput = allowNullInput;
        DisplayFormat = displayFormat;
    }
    
    protected BaseColumnWithPropertyPath(object? header,
        string displayFormat,
        Expression<Func<TModel, TReturn?>> getter,
        Action<TModel, TReturn?>? setter = null,
        GridLength? width = null,
        bool allowNullInput = false,
        TextColumnOptions<TModel>? options = null) : base(header, getter, setter, width, options ?? new())
    {
        IsReadOnly = setter is null;
        AllowNullInput = allowNullInput;
        DisplayFormat = displayFormat;
    }

    protected string? PropertyPath { get; }

    public bool AllowNullInput { get; }
    public bool IsReadOnly { get; }
    public string? DisplayFormat { get; }

    public new TextColumnOptions<TModel> Options => (TextColumnOptions<TModel>)base.Options;
}