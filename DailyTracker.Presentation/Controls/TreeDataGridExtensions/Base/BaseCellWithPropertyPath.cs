using Avalonia.Controls.Models;

namespace DailyTracker.Controls;

public abstract class BaseCellWithPropertyPath(
    string propertyPath,
    string? displayFormat,
    bool isReadOnly = false,
    bool allowNullInput = false)
#pragma warning disable TDG001
    : NotifyingBase, ICell
#pragma warning restore TDG001
{
    public string? PropertyPath { get; } = propertyPath;

    public abstract object? Value { get; }

    public bool CanEdit => false;

    public BeginEditGestures EditGestures => BeginEditGestures.None;
    
    public bool SingleTapEdit => false;
    public bool IsReadOnly { get; } = isReadOnly;
    public bool AllowNullInput { get; } = allowNullInput;
    public string? DisplayFormat { get; } = displayFormat;
}