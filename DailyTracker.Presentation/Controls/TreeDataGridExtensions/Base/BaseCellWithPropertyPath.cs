using Avalonia.Controls.Models;
using Avalonia.Controls.Models.TreeDataGrid;

namespace DailyTracker.Controls;

public abstract class BaseCellWithPropertyPath(
    string propertyPath,
    string? displayFormat,
    bool isReadOnly = false,
    bool allowNullInput = false)
    : NotifyingBase, ICell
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