namespace DailyTracker.Controls;

public abstract class TypedCell<T>(
    string propertyPath,
    string? displayFormat,
    bool isReadOnly = false,
    bool allowNullInput = false) : BaseCellWithPropertyPath(propertyPath, displayFormat, isReadOnly, allowNullInput)
{
    public T? ValueImpl { get; set; }

    public override object? Value => ValueImpl;
}